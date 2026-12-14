# ScipSharp.Indexer.Abap

A SCIP indexer for ABAP. It reads a folder of abapGit sources and needs no SAP system and no external tool.

```
scip index abap --project-root <dir> --output index.scip [--release=v740sp08] [--config=abaplint.json]
                [--project-name=<name>] [--project-version=<v>] [--root-package=<name>] [--trace] [--watchdog=<seconds>]
```

The folder holds abapGit files: `zcl_foo.clas.abap`, `zcl_foo.clas.locals_imp.abap`, `zif_bar.intf.abap`,
`zprog.prog.abap`, `zfg.fugr.*.abap` and their `.xml` files, plus dictionary objects (`ztable.tabl.xml`, `zdtel.dtel.xml`, …)
and the CDS and RAP sources: data definitions (`zi_travel.ddls.asddls`), metadata extensions (`.ddlx.asddlxs`), access
controls (`.dcls.asdcls`), behavior definitions (`.bdef.asbdef`), service definitions (`.srvd.srvdsrv`) and bindings
(`.srvb.xml`).
If the root has an `abaplint.json`, its syntax settings (release, error namespace, …) are used. If it has an `.abapgit.xml`,
only the objects below its `STARTING_FOLDER` are read (the table contents in `data/` too), the files its `IGNORE` lists are
skipped, and its `FOLDER_LOGIC` names the packages, see [abapGit objects](#abapgit-objects-that-are-not-code).

### Tracing a slow or hanging run

Tracing is off by default. `--watchdog=<seconds>` (or `SCIP_ABAP_WATCHDOG`) reports any step that runs longer than that,
with the phase, object, file and source row it is on, again each time its run time doubles (`STILL` when it has not moved
on to another row). `--trace` (or `SCIP_ABAP_TRACE=1`) also logs every phase, object and file, and watches with 10 seconds
unless `--watchdog` says otherwise. Steps are logged at `Debug`, slow steps at `Warning`.

Hosts embedding the indexer pass their own `ILogger` in `IndexerOptions.Logger` and turn tracing on with `--trace` /
`--watchdog=<seconds>` among `IndexerOptions.Arguments`; all diagnostics then go to that logger instead of stderr.

## How it works

| Layer | Where |
|---|---|
| Lexer, statement parser (all 317 statements, macros), structures, file information | `Language/Lexer`, `Language/Statements`, `Language/Structures`, `Language/FileInformation` |
| Objects and their abapGit XML readers (CLAS, INTF, PROG, FUGR, TYPE, TABL, DTEL, DOMA, TTYP, VIEW, …), registry, DDIC | `Language/Objects`, `Language/Registry.cs`, `Language/DDIC.cs` |
| Syntax check: types, scopes, declarations and resolved references | `Language/Syntax`, `Language/Types` |
| CDS lexer and parser (view entities, views, projections, abstract/custom/external/table entities, table functions, hierarchies, extensions, annotations), CDS types | `Language/Cds`, `Language/Objects/DataDefinition.cs`, `CDSMetadataExtension.cs` |
| BDEF parser | `Language/Bdef`, `Language/Objects/BehaviorDefinition.cs` |
| SCIP emission | `AbapProjectIndexer.cs`, `AbapSymbols.cs`, `AbapIndexer.cs` |
| Components of structures (`ls-field`, `VALUE #( field = … )`, `%tky-TravelID`) | `AbapProjectIndexer.Components.cs` |
| Dynamic ABAP whose names are known statically (`CREATE OBJECT x TYPE ('ZCL_X')`, `PERFORM … IN PROGRAM`, …) | `AbapProjectIndexer.Dynamic.cs` |
| Dynamic operands read from database columns, and the table contents in the repository (`data/*.tabu.json`, BC Sets) | `AbapProjectIndexer.Provenance.cs`, `AbapProjectIndexer.TableContents.cs` |
| Methods of classes outside the sources | `AbapProjectIndexer.ExternalMethods.cs` |
| Messages, screens and modules, transactions, authorizations, transformations, names in object XML | `AbapProjectIndexer.Objects.cs` |
| `.abapgit.xml` and packages | `AbapProjectIndexer.Packages.cs` |
| CDS and RAP: what the sources declare and reference, readers for DCLS, SRVD and SRVB (no abaplint counterpart) | `Rap/` |

The `Language/` folder is a C# port of the abaplint core (`packages/core` of https://github.com/abaplint/abaplint, MIT;
see `THIRD-PARTY-NOTICES.md`). It was verified to match `@abaplint/core` 2.120.80 in tokens, statements, structures and
syntax-check issues on 360 abapGit repositories. It stays close to the TypeScript original, so the strict analyzers of
this repository are turned off for it in `Language/.editorconfig`.

The indexer:

1. parses every file and runs the syntax check once per object (class, interface, program, function group, type pool);
2. records every declaration under its file, position and name: classes and interfaces (global or local), methods,
   their parameters, attributes, constants, types, events, aliases, forms with their parameters, function-module
   parameters, program-level data and types, and local variables;
3. maps each reference the syntax check resolved (method calls, data reads and writes, type and class usages,
   `PERFORM`) to the declaration it points to;
   the name in `METHOD x.` is a second definition of the method, and the bodies of methods (`METHOD … ENDMETHOD`),
   forms (`FORM … ENDFORM`) and function modules (`FUNCTION … ENDFUNCTION`) are the enclosing ranges of their definitions, so a consumer
   can attribute every call, `NEW`, `CALL METHOD`, `obj->meth( )`, `cls=>meth( )` and EML statement inside a body to the procedure that makes it;
   the same holds for a CDS entity (the whole `define … ;`), an action, function, determination or validation of a behavior definition (its statement) and a
   service definition (`define service … { … }`): what they select from, expose or reference is what they use;
4. adds what the syntax check resolves without recording a reference: `CALL FUNCTION 'NAME'`, `INCLUDE`, `SUBMIT`,
   `CLASS … IMPLEMENTATION`, and dictionary types and tables (`TYPE ztable`, `FROM ztable`);
5. links the components of structures, and the names of dynamic ABAP that are known statically, see below;
6. adds hover text (the declaring statement and its ABAP Doc `"!` comment) and relationships (super class,
   implemented interfaces, redefined methods);
7. indexes the CDS and RAP sources and the ABAP that uses them, see below.

## abapGit objects that are not code

Every object with an XML file is a symbol defined at its name there. A table, view, data element or table type is `NAME#`,
the name `TYPE ztable` uses; every other object is `TYPE/NAME#` (`DOMA/ZSTATUS#`, `MSAG/ZMSG#`, `TRAN/ZTX#`, `ENHO/…#`), so a
domain and the data element of the same name stay two symbols. Objects outside the sources are external symbols of the same
shape (`TRAN/VA01#`, `AUTH/ACTVT#`).

| Object | Defined | Referenced from |
|---|---|---|
| Message `MSAG/ZMSG#001.` | `<MSGNR>` of the `.msag.xml`, the text as hover | `MESSAGE e001(zmsg)`, `MESSAGE e001` (the program's `MESSAGE-ID`, or the `MSG_ID` of a global class's `.clas.xml`), `MESSAGE ID 'ZMSG' TYPE … NUMBER '001'` and `RAISE … MESSAGE …` with literals or constants, T100 keys (`CONSTANTS BEGIN OF … msgid … VALUE 'ZMSG', msgno … VALUE '001'`) |
| Screen `ZPROG/0100#` | `<SCREEN>` of the dynpros in `.prog.xml` / `.fugr.xml` (`SAPLZFG/0100#`), the description as hover | `CALL SCREEN 100`, `SET SCREEN`, `LEAVE TO SCREEN` (number literal or constant; never 0), `<NEXTSCREEN>` |
| Module `ZPROG/STATUS_0100(module).` | `MODULE status_0100 OUTPUT.`, enclosing up to `ENDMODULE` | `MODULE x` and `FIELD f MODULE x` in the flow logic of the program's screens (an include belongs to the one program that includes it) |
| Transaction `TRAN/ZTX#` | `.tran.xml` | `CALL TRANSACTION 'ZTX'`, `LEAVE TO TRANSACTION`; its `<PGMNA>` references the program |
| Authorization object `SUSO/Z_OBJ#`, field `AUTH/F#` | `.suso.xml`, `.auth.xml` | `AUTHORITY-CHECK OBJECT 'Z_OBJ' ID 'F'`, the fields `<FIEL1…10>` of the object |
| Transformation `XSLT/ZX#` | `.xslt.xml` | `CALL TRANSFORMATION zx`, `CALL TRANSFORMATION ('ZX')` |
| Package `DEVC/ZROOT_SUB#` | the `<CTEXT>` of `package.devc.xml`, kind `Package` | — |

Names one object's XML gives another are references: a data element's `DOMNAME` (domain), `SHLPNAME` (search help) and
`MEMORYID` (parameter); a domain's value table; a table's or view's field types (`ROLLNAME`), `.INCLUDE`s (`PRECFIELD`) and check
tables, a view's tables; a table type's row type; a lock object's tables; a search help's selection method, text table and exit
function module; an authorization field's data element and check table; a class's message class; a transaction's program; an ICF
node's handler classes; a classic BAdI implementation's class and definition (`SXCI`); an enhancement implementation's class and
spot (`ENHO`); a number range object's domain.

abapGit does not store the root package of a repository (it is chosen when the repository is linked), so a package's name is
known when `--root-package` gives it (`PREFIX`: `ZROOT_SUB_SUBSUB`; `MIXED`: a folder named like a package of the root is that
package), or with `FULL` below the starting folder (the folder is the package, `#` for `/`). Otherwise the package is
`DEVC/` and its folder (`` DEVC/`SRC/SUB`# ``).

Not linked: hook implementations of `ENHO` (their source is inside the XML), the fields of a screen and the dynpro elements
other than modules (`CALL SUBSCREEN`, `LOOP AT SCREEN`), GUI statuses and titles, selection screens, parameter transactions, the
programs of OO transactions, number ranges used by `NUMBER_GET_NEXT`, `.apack-manifest.xml` dependencies.

## Components of structures

The syntax check records only the first name of a chain (`ls_row` in `ls_row-pos-x`). The rest is resolved with the types it
computed: the structure types the chain goes through, the row type of a table, the type behind a data reference
(`lr_row->name`, `lr->*-id`), the result of a functional method (`get( )-id`), and the row of a table expression
(`lt[ id = 1 ]-name`, whose `id` is a component of the row too). A component is a definition where a structure declares it
(`TYPES`/`DATA`/`CLASS-DATA`/`STATICS`/`CONSTANTS BEGIN OF … END OF`, nested `BEGIN OF`) and a reference wherever it is used,
with write access where it is assigned. The abaplint types were extended to remember where a component comes from (its
declaration and declaring structure, or the dictionary table or CDS entity it is a field of), so a component reached through
`INCLUDE TYPE`, `.INCLUDE` or a type of another object is the component that declares it (`ZADDRESS#CITY.` in a `ZSTRUCT`
that includes `ZADDRESS`).

| Where | The component names are components of |
|---|---|
| `a-b-c`, `<fs>-comp`, `ref->comp`, `ref->*-comp`, `obj->attr-comp`, `cls=>attr-comp`, `meth( )-comp`, `itab[ … ]-comp` | the type of what is before them |
| `TYPE ztable-field`, `TYPE ty_row-comp`, `VALUE ztable-field( )` | the type named |
| `VALUE #( comp = … ( comp = … ) )`, `VALUE ty( … )`, nested `VALUE #( )` for a component | the structure, or the row of the table, of the type named or of the target (`x = VALUE #( … )`, `APPEND VALUE #( … ) TO itab`, `INSERT … INTO TABLE`, `MODIFY itab FROM`, EML `WITH`/`FROM`) |
| `CORRESPONDING #( src MAPPING target_comp = source_comp EXCEPT comp )` | the target (left, `EXCEPT`) and the source (right) |
| `LOOP AT itab … WHERE comp …`, `READ TABLE itab WITH [TABLE] KEY comp = … TRANSPORTING comp COMPARING comp`, `SORT itab BY comp`, `DELETE itab WHERE comp … / COMPARING comp`, `MODIFY itab … TRANSPORTING comp WHERE comp …`, `FOR x IN itab WHERE ( comp … )` | the row of the table |

RAP derived types are void to the syntax check, so they are typed here with the entity they are derived from (aliases of the
behavior definition resolved): declarations (`TYPE TABLE FOR CREATE zi_travel`, `TYPE STRUCTURE FOR READ RESULT x`,
`TYPE RESPONSE FOR FAILED x`, types declared so and data typed with them), the parameters of handler methods (`keys`,
`entities`, `result`, `requested_features`, and the implicit `failed`, `mapped`, `reported`), the inline results of EML
(`RESULT DATA(x)`, `FAILED DATA(x)`, …) and the rows of all of these (`LOOP AT keys INTO DATA(key)`, `FOR key IN keys`).
Their ordinary components are the elements of the entity (`ZI_TRAVEL#TRAVELID.`); best effort for the `%` components:
`%tky`, `%key`, `%pky`, `%data`, `%control`, `%element` and `%field` are groups of the entity's elements (`key-%tky-TravelID`
is the element; the group itself has no symbol), `%target` holds rows of the association's target (`CREATE BY \_Booking`),
`%action-x` and `%assoc-x` are the actions and associations of the entity, the components of `failed`, `mapped` and
`reported` are the entities by alias (`failed-travel` references `ZI_TRAVEL#`, its rows are rows of the entity); `%cid`,
`%pid`, `%is_draft`, `%msg`, `%param`, `%fail`, `%global`, … are not linked. Rows of `READ … BY \_assoc … RESULT` are rows
of the association's target. Only entities in the sources are typed this way.


## Dynamic ABAP

A dynamic name (`(name)`, `ASSIGN COMPONENT name OF …`, the argument of `describe_by_name`) is linked when its value is known
statically, and then exactly as the static form would be: classes, methods, attributes and types through `ResolveOo` and the super
classes, dictionary objects, CDS entities, programs, forms and function modules of the sources, and external symbols in the empty
package otherwise (a member of a class outside the sources is external, one that a class in the sources lacks is not linked). A
value is known when the operand is

- a literal, `'ZCL_X'` or `` `zcl_x` `` (case and surrounding spaces do not matter): each name inside the quotes gets a reference,
  without the quotes; `'ZCL_X=>TY_ROW'` gives two, `'ZCL_X=>TY_ROW-SUB-X'` four;
- a constant of any scope (`CONSTANTS x … VALUE 'lit'` in a method, form, program, class or interface, `zif_x=>c`, a component of
  `CONSTANTS BEGIN OF`: `lc-name`, `zif_x=>names-cls`);
- a local of a method, form or function module, or a global of a program that is a single file, declared with `VALUE 'lit'`, or
  `DATA(x) = 'lit'.`, or assigned `x = 'lit'.` once before its use, and otherwise only read where it cannot change: never written
  again, passed to `CHANGING`/`IMPORTING`/`TABLES`, a form's `USING`, `ASSIGN x TO <fs>`, `GET REFERENCE OF x`, `REF #( x )`, and
  never spelled where the syntax check recorded no reference (a macro, an unknown statement). This is per procedure and conservative.

An identifier keeps its read reference and gets one more, to what its value names (only when the whole name resolves); the
literal in the constant's own `VALUE` is not linked. Names that are not plain names (concatenations `'A' & 'B'`, `&&`, spaces,
`'ZCL_X=>'`, escaped quotes, longer than 256 characters or with more than 16 parts) are skipped, never guessed.

| Statement | What is linked |
|---|---|
| `CREATE OBJECT x TYPE ('ZCL_X')`, `TYPE ('\CLASS=ZCL_X')`, `('LCL_X')` (a local class of the program) | the class |
| `CALL METHOD ('ZCL_X')=>('METH')`, `zcl_x=>('METH')`, `('ZCL_X')=>meth`, `obj->('METH')` (the static type of `obj`, a class or an interface), `obj->('ZIF_X~METH')`, `('METH')` (the class it is called in) | the class and the method, also inherited (`ZCL_BASE#METH().`) and of interfaces (`ZIF_X#METH().`) |
| `CREATE DATA r TYPE / TYPE TABLE OF / TYPE REF TO / TYPE LINE OF … ('T')`, `ASSIGN … CASTING TYPE ('T')` | a local or program type, a type of a class or interface (`'ZCL_X=>TY'`), a dictionary type or table, a CDS entity, a class, an external type (`BAPIRET2#`); components after `-`; `\TYPE=T`, `\PROGRAM=P\CLASS=C`, `\CLASS=C\TYPE=T`, `\CLASS=C\METHOD=M` (best effort); built-in types have no symbol |
| `CREATE DATA r LIKE ('X')`, `ASSIGN ('X') TO <fs>`, `ASSIGN ('ZCL_X=>ATTR-COMP') TO`, `ASSIGN ('(ZPROG)GV') TO` | the variable in scope, the attribute (also inherited) and its components, the program and its global |
| `ASSIGN ('ZCL_X')=>('ATTR')`, `ASSIGN zcl_x=>('ATTR')`, `ASSIGN obj->('ATTR')`, `s-('COMP')`, `obj->('ATTR')` in a chain | the class and the attribute; the component of the type of `s` |
| `ASSIGN COMPONENT 'COMP' OF STRUCTURE s TO <fs>` | the component of the static type of `s` (as `s-comp` would be) |
| `SELECT … FROM ('T')` (also in joins), `UPDATE/INSERT/MODIFY/DELETE ('T')` | the table, view or CDS entity |
| `SELECT ('FIELD') FROM t`, `ORDER BY ('FIELD')`, `GROUP BY ('FIELD')` with a single table in the sources | the field, when the list is a single name |
| `SUBMIT ('ZPROG')` | the program (`import`, like `SUBMIT zprog`) |
| `PERFORM form IN PROGRAM zprog`, `PERFORM form(zprog)`, `PERFORM ('FORM') IN PROGRAM ('ZPROG')`, `PERFORM (lv) IN PROGRAM zprog`, `PERFORM ('FORM')` | the program (`import`), the form when both are known (`ZPROG/FORM().`, `SAPLZFG/FORM().` with the forms of the includes; `ZEXT/FORM().` external), and the read of the variable, which the syntax check does not record here |
| `CALL FUNCTION lc_fm` (a constant or a variable assigned once) | the function module (the literal was linked already) |
| `cl_abap_typedescr=>describe_by_name( 'T' )`, `describe_by_name( p_name = 'T' )` of `CL_ABAP_TYPEDESCR`/`DATADESCR`/`ELEMDESCR`/`STRUCTDESCR`/`TABLEDESCR`/`REFDESCR`/`COMPLEXDESCR` | the type, as `CREATE DATA … TYPE ('T')` (the method is the external `CL_ABAP_TYPEDESCR#DESCRIBE_BY_NAME().`, as every method of a class outside the sources) |
| `cl_abap_classdescr=>describe_by_name( 'C' )` (also `INTFDESCR`, `OBJECTDESCR`) | the class or interface |

Not linked: names known only at run time (computed, parameters, class attributes, globals of function groups and of programs
with includes; read from a table, see below), dynamic `WHERE`/`SET`/field lists of more than one name, `CALL TRANSACTION` and
`CALL SCREEN` (no symbols), `CALL METHOD cl_abap_typedescr=>describe_by_name EXPORTING p_name = … RECEIVING …`.

### Names read from database tables

Dynamic code often takes its names from a customizing table (`SELECT SINGLE handler_class FROM zdispatch … INTO @lv`,
`CREATE OBJECT lo TYPE (lv)`). When the operand of any of the dynamic positions above certainly holds a value of a database
column, it gets a **reference to the column**: `ZDISPATCH#HANDLER_CLASS.` for a table of the sources, the element
`ZI_X#HANDLERCLASS.` for a CDS entity, `scip-abap abap . . T000#MTEXT.` for a table outside the sources. So *find references* on
a column (or on `<FIELDNAME>` in the table's `.tabl.xml`) lists the dynamic calls, instantiations, `SUBMIT`s, … that it drives.
The flows followed, within one method, form or function module (`AbapProjectIndexer.Provenance.cs`):

| Flow | The operand … is the column |
|---|---|
| `SELECT SINGLE col FROM tab … INTO @lv` / `INTO @DATA(lv)` / `INTO lv` (old syntax) / `SELECT … ENDSELECT` | `lv` → `TAB#COL.` |
| `SELECT SINGLE a, b FROM tab INTO (@lv1, @lv2)` | `lv1` → `TAB#A.`, `lv2` → `TAB#B.` (by position) |
| `SELECT SINGLE * FROM tab INTO @ls`, `SELECT a, b … INTO @ls` (by position into the components), `INTO CORRESPONDING FIELDS OF @ls`, `INTO @DATA(ls)` (by the field's name or `AS` alias) | `ls-col` |
| `SELECT … INTO TABLE @lt` / `@DATA(lt)` / `APPENDING TABLE`, then `LOOP AT lt INTO ls` / `ASSIGNING <fs>` / `REFERENCE INTO lr`, `READ TABLE lt INTO ls` / `ASSIGNING <fs>`, `lt[ … ]-col`, `VALUE #( lt[ … ]-col OPTIONAL )` | `ls-col`, `<fs>-col`, `lr->col`, `lt[ … ]-col` |
| `SELECT … FROM zi_cds_entity`, joins with `tab~col` / `alias~col` and `AS` aliases | the CDS element, the column of the table named by the prefix |
| `lv = ls-col.`, `DATA(lv) = <fs>-col.`, `lv = other.` (copies, at most 8 deep) | what the source holds |

A variable is followed like a variable assigned a literal once: a local of the procedure (or a global of a single-file program),
never passed where it can change, never spelled where the syntax check recorded nothing; every write to it must be one of the
flows above (`CLEAR`, `FREE`, `REFRESH`, `SORT` and `DELETE` of a table add no value and are allowed), and no field symbol or
reference bound to the rows of a table (`LOOP AT lt ASSIGNING <fs>`) may write to them. Several such writes before the operand
(`IF … SELECT … INTO @lv. ELSE. SELECT … INTO @lv. ENDIF.`) give a reference to each column. Anything else gives no link: a
value passed through a method parameter or returned, a class attribute, `CONCATENATE` or a string template, `CASE`, a literal
assigned too, a computed field (`upper( col )`), `SELECT *` from a join, a dynamic `FROM`. SCIP occurrences carry no text of
their own, so the link is a plain reference (no hover note).

**Possible targets from the table contents.** abapGit's data feature (`zcl_abapgit_data_serializer`, `zcl_abapgit_data_utils`,
`zif_abapgit_data_config`) writes the rows of a table to `/data/<table>.tabu.json` at the root of the repository (the name in
lower case, `/` of a namespace as `#`, e.g. `data/#dmo#flight.tabu.json`): a JSON array with one object per row whose keys are the
lower-case field names (`[ { "mandt": "000", "event": "ORDER", "handler_class": "ZCL_ORDER_HANDLER" } ]`); its settings are in
`data/<table>.conf.json`. Every `*.tabu.json` of the project (outside hidden folders) is read, and the rows of BC Sets
(`.scp1.xml`, `SCPRVALS`/`SCPRVALL` entries: table, record number, field, value) are read too. When an operand comes from a column
whose table has contents, each distinct value of the column is resolved as the dynamic position resolves a literal (a class or
interface for `CREATE OBJECT`/`CALL METHOD`, a method of the resolved class, a program for `SUBMIT`/`PERFORM … IN PROGRAM`, a form,
a function module for `CALL FUNCTION`, a table or entity for `FROM (…)`, a type for `CREATE DATA`, …); a value that resolves to
something in the sources gets a reference on the operand, values that do not resolve (or name something outside the sources)
are skipped. These are *possible* targets: SCIP has no role for that, so they are ordinary references next to the column's.
Only the rows a `WHERE` certainly selects are used: the literal (or constant) equalities on key fields among the conditions
joined by `AND` (`WHERE event = 'ORDER' AND …`, case-insensitive, numbers by value); with `OR`/`NOT` at the top, conditions on
other fields, or a table expression's key, all rows. The `.tabu.json` files are indexed as `json` documents: the field names of
the first row are references to the columns, and each value that resolved for some operand is a reference to its target; in a
BC Set, the table and field names and the resolved values are.

Limits: at most 50 values per operand (the first distinct values in row order), 20 occurrences per value in the data
documents, 10,000 rows per table, data files of at most 16 MB (larger ones are skipped and logged), JSON nested at most 16 deep;
malformed JSON or XML (and XML with a DTD) is skipped without an error. Copies are followed 8 steps, a variable with more than
64 writes is not followed, and at most 4,096 writes are analysed for one operand.

## CDS and RAP

The CDS parser is the one of abaplint (ported from @abaplint/core 2.120.126, its 347 parser and 19 BDEF parser test cases
pass), so a data definition parses exactly when abaplint parses it. Its elements give the entity a structure type for the
syntax check (`DATA ls TYPE zi_travel`, `zi_travel-travelid`, `SELECT FROM zi_travel`), with the types of the selected
table fields, data elements, parameters and session variables, as abaplint does. Not in abaplint: the elements of a
projection take the types of the entity projected (abaplint leaves them void), an entity that selects from itself is void
instead of recursing, and the RAP framework super classes of behavior pools (`cl_abap_behavior_handler`,
`cl_abap_behavior_saver`) do not stop the syntax check of the handler classes.

| Source | Definitions | References |
|---|---|---|
| DDLS `define [root] view entity`, `define view` (SQL view name), projections, abstract/custom/external/table entities, table functions, hierarchies | the entity, its elements (keys, aliases, virtual and typed elements), parameters, associations and compositions | data sources and join partners (tables, views, entities), association targets, `redirected to`, the names in element paths (`Travel.travel_id`, `_Agency.Name`, `$projection.x`, `$parameters.p`), ON/WHERE/GROUP BY conditions, data element types, `implemented by method`, annotation values naming an element or an entity (`@Semantics.amount.currencyCode: 'CurrencyCode'`, `@ObjectModel.text.element`, `@Consumption.valueHelpDefinition: [{ entity: { name: 'X', element: 'Y' } }]`, …) |
| DDLS `extend view [entity]`, `extend custom/abstract entity` | the added elements, as elements of the extended entity | the extended entity, as above |
| DDLX `annotate entity X with { … }` | — | the entity, its elements, annotation values |
| DCLS `define role R { grant select on X where …; }` | the role | the entity, the element paths in the conditions, `inheriting conditions from entity` |
| BDEF `managed`/`unmanaged`/`projection`/`interface`/`abstract` | actions, functions, determinations, validations, determine actions and events of each entity (also `use action` of a projection) | `implementation in class`, the entities and their aliases, `persistent`/`draft table`, `lock`/`etag`/`authorization` fields and associations, `field ( … )` lists, triggers, `mapping for table { Element = field; }`, associations, action parameters and results, `validation x;` in determine actions, side effects |
| SRVD `define service S { expose X as Y; }` | the service and its exposed names | the entities, `@ObjectModel.leadingEntity.name` |
| SRVB (`.srvb.xml`) | the binding (hover: binding type, version, service definition) | the service definitions |
| TABL (`.tabl.xml`) | the fields (`<FIELDNAME>`) | — |
| ABAP | — | the components of derived types and EML structures (see "Components of structures"); `READ`/`MODIFY ENTITIES OF X`, `ENTITY alias`, `EXECUTE action`, `BY \_assoc`, `FIELDS ( … )`, `COMMIT ENTITIES RESPONSE OF`, `SET LOCKS`, `GET PERMISSIONS`; derived types (`TYPE TABLE FOR CREATE x\_assoc`, `TYPE STRUCTURE FOR …`, aliases of the behavior definition), `FOR BEHAVIOR OF x`, handler methods (`FOR ACTION Travel~accept`, `FOR DETERMINE … FOR Travel~set`, `FOR CREATE Travel\_Booking`, …); the field names of ABAP SQL on tables and entities in the sources (`SELECT travelid FROM zi_travel`, `t~field`) |

Relationships: an element that passes on an element of its source (a projection element, `travel_id as TravelID`)
references it (`is_reference`); a handler method implements its action, determination or validation (`is_implementation`
and `is_reference`); `use action` of a projection implements the base's action; an exposed name of a service has the
entity as its type definition; a binding references its service definition.

Hover text: the definition as written (```` ```cds ````/```` ```bdef ````), `@EndUserText.label`, and for elements the type the
syntax check determines (`Type: c LENGTH 10`, with the data element when it is in the sources).

## Symbols

`scip-abap abap <project-name> <project-version> <descriptors>`; names are upper-case because ABAP is case-insensitive.
CDS and BDEF names are case-insensitive too, but written in mixed case: the symbols are upper-case (so that `zi_travel-travelid`
in ABAP and `TravelID` in CDS meet), the display name keeps the spelling of the definition. Access controls, service
definitions and bindings are qualified by their object type, as they are often named like the entity they are for.

| ABAP | Descriptors |
|---|---|
| global class / interface | `ZCL_FOO#` |
| method, attribute, type, event of a class | `ZCL_FOO#BAR().`, `ZCL_FOO#MV_X.`, `ZCL_FOO#TY_X#`, `ZCL_FOO#EV.` |
| method parameter | `ZCL_FOO#BAR().(IV_X)` |
| `METHODS zif_bar~meth REDEFINITION` | the interface's method `ZIF_BAR#METH().` |
| `METHOD zif_bar~meth.` (or an alias of it) in class `ZCL_FOO` | a definition of the class's own symbol ``ZCL_FOO#`ZIF_BAR~METH`().`` enclosing METHOD..ENDMETHOD, with an implementation relationship to `ZIF_BAR#METH().` (and to the inherited implementation it redefines); calls through the interface stay references to `ZIF_BAR#METH().` |
| `ALIASES a FOR zif_bar~meth` | `ZCL_FOO#A.`, with a reference relationship to the class's implementation (or the interface method when the class has none) |
| local class of an object | `ZPROG/LCL_FOO#` (`ZCL_FOO/LCL_HELPER#` for class-local types) |
| program or include, its global data, types, forms | `ZPROG/`, `ZPROG/GV_X.`, `ZPROG/TY_X#`, `ZPROG/MY_FORM().` |
| function group (its main program) | `SAPLZFG/`; global data `SAPLZFG/GT_X.` |
| function module and its parameters | `Z_FM().`, `Z_FM().(IV_X)` (FM names are unique in a system) |
| dictionary object | `ZTABLE#`, `ZDTEL#` |
| table field | `ZTABLE#FIELD.` |
| component of a structure declared in the sources | `ZCL_FOO#TY_ROW#FIELD.`, `ZPROG/TY_ROW#FIELD.`, `ZPROG/GS_CFG.LEVEL.`, `ZCL_FOO#MS_DATA.FIELD.`, nested `ZCL_FOO#TY_ROW#POS.X.`; in a method, form or function module `local N` |
| component of a dictionary structure, table or CDS entity | the field or element: `ZTABLE#FIELD.`, `ZI_TRAVEL#TRAVELID.`; outside the sources `scip-abap abap . . BAPIRET2#MESSAGE.` |
| CDS entity (DDLS, also found by its SQL view name) | `ZI_TRAVEL#` |
| element, association or composition of an entity | `ZI_TRAVEL#TRAVELID.`, `ZI_TRAVEL#_BOOKING.` |
| parameter of an entity | `ZI_TRAVEL#(P_DATE)` |
| action, function, determination, validation of a behavior definition | `ZI_TRAVEL#ACCEPTTRAVEL().` (on the entity it is defined for) |
| event of a behavior definition | `ZI_TRAVEL#TRAVELCREATED.` |
| access control role, service definition and its exposed names, service binding | `DCLS/ZI_TRAVEL_ROLE#`, `SRVD/ZUI_TRAVEL#`, `SRVD/ZUI_TRAVEL#TRAVEL.`, `SRVB/ZUI_TRAVEL_O4#` |
| locals of methods, forms, function modules | `local N` |

Names that are not declared in the sources (SAP standard classes, tables, types, function modules) are emitted as
external symbols in the empty package: `scip-abap abap . . CL_SALV_TABLE#`, `scip-abap abap . . MARA#`.

A method of a class or interface outside the sources is an external symbol too (`scip-abap abap . . CL_SALV_TABLE#FACTORY().`,
with its `SymbolInformation` among the external symbols). The syntax check records such a call without a target, only with the
name of the class it looked the method up in, and it keeps that class for whatever follows a call it cannot type. So a call is
linked only when the class is certainly the receiver's: `cls=>meth( )`, `obj->meth( )` where `obj` (a variable, attribute,
parameter or field symbol, also `me->attr->meth( )`) is declared `TYPE REF TO cls` or `DATA(obj) = NEW cls( )`, and
`obj->zif_x~meth( )` (`ZIF_X#METH().`). Not linked: calls on the result of another external call (`cls=>get( )->run( )`), on
variables declared from one (`DATA(o) = cls=>create( ). o->run( ).`), on components of structures, and `CALL METHOD` of an
external class (the syntax check records nothing there).

## Occurrence roles

Besides `Definition`, `Import`, `ReadAccess` and `WriteAccess`, occurrences carry the ScipSharp
[`OccurrenceRole`](../../ScipSharp/OccurrenceRoleExtensions.cs)s in `Occurrence.occurrence_roles` (see the [root README](../../../README.md#occurrence-roles-beyond-upstream-scip)),
which upstream consumers ignore. They are added to occurrences the other passes record; no occurrence is added for them
(AbapProjectIndexer.Roles.cs, and where the statements are linked).

| Role | On | From |
|---|---|---|
| `Call` | the method of `x->m( )`, `zcl=>m( )`, `CALL METHOD`, also of a class outside the sources; the form of `PERFORM`; the function module of `CALL FUNCTION`; the statically known dynamic forms (`CALL METHOD ('CLS')=>('M')` on the method, `PERFORM ('F') IN PROGRAM …`, `CALL FUNCTION lc_fm`) | the syntax check's method and form references, the statement otherwise |
| `Instantiation` | the class of `NEW zcl( )` and `CREATE OBJECT … TYPE zcl` / `TYPE ('ZCL')` | the syntax check's constructor references, and the statements |
| `Raise` | the class of `RAISE [RESUMABLE] EXCEPTION TYPE zcx` / `NEW zcx( )` and `RAISE SHORTDUMP TYPE zcx` / `NEW zcx( )` (with `NEW`, also `Instantiation`) | the statement |
| `Catch` | each class of `CATCH zcx_a zcx_b` | the statement |
| `Submit` | the program of `SUBMIT prog`, `SUBMIT ('PROG')`, `SUBMIT (lc_prog)` (with `Import`) | the statement |
| `Include` | the program of `INCLUDE zinc` (with `Import`) | the statement |

Not marked: declarations and implementations (`METHODS`, `METHOD`, `REDEFINITION`, `ALIASES`, `FORM`), the handler of
`SET HANDLER` (registered, not called), the class of a static call (`zcl` in `zcl=>m( )`), `TYPE REF TO zcl`, `NEW` of a data type
(`NEW ty_row( )`), the `RAISING` clause of a signature, `RAISE EXCEPTION lx` (an object raised again) and the variable of
`CATCH … INTO`. Where the indexer records no occurrence of the class there is nothing to mark: `CREATE OBJECT x` without `TYPE`
and `NEW #( )`, `THROW zcx( )` (the syntax check records nothing for it), and `NEW zcx( )` of a class whose super class is outside
the sources (the syntax check does not find such a class, see below). Macros are not linked, so their calls are not marked either.

Database tables also carry the upstream access roles (a change from earlier versions, where every table occurrence had role 0):
the table, view or CDS entity an Open SQL statement names gets `ReadAccess` in `SELECT`, `SELECT … ENDSELECT`, `OPEN CURSOR` and
`WITH`, and `WriteAccess` in `INSERT`, `UPDATE`, `MODIFY` and `DELETE` on a database table: on the table the statement changes
(the first it names), while the tables of a subquery there are read. Static and statically known dynamic names (`FROM ('ZTAB')`)
are both marked. A type use (`DATA ls TYPE ztab`, `TABLE OF ztab`) and the internal-table forms (`MODIFY itab`, `DELETE itab`,
`INSERT … INTO TABLE itab`) have no access role on a table.

EML gets the same: the entity named after `ENTITY` in `MODIFY ENTITIES OF … ENTITY x` / `MODIFY ENTITY [IN LOCAL MODE] x` is
written, in `READ ENTITIES OF … ENTITY x` / `READ ENTITY x` read (also `x\_assoc` there, on `x`; with `BY \_assoc` the read or
created rows are the association target's, but the role stays on `x`). The root after `ENTITIES OF` names the behavior definition
and has no access role. So a table, view or CDS entity has an access role only from Open SQL and EML. The components of the RAP
responses (`failed-travel`, `reported-travel`, `mapped-travel`, also of `FAILED DATA(x)` and other response-typed data) still
refer to the entity, without an access role: they access the response, not the entity (earlier versions marked them read or
written).

## Known gaps

- Components: not linked are those of built-in structures (`sy-subrc`, `screen-name`), of dynamic accesses whose name is not
  known statically (see "Dynamic ABAP"), behind generic types (`TYPE any`, `TYPE REF TO data` before a `CAST`), the
  names in a `VALUE #( … )` or `CORRESPONDING #( … )` whose `#` stands for a type not inferred here (inside `COND`/`SWITCH`/`REDUCE`,
  as a method call parameter: `meth( is_x = VALUE #( comp = … ) )`), `GROUP BY` keys and `MOVE-CORRESPONDING`'s implicit matches; a component of a structure outside the sources is external, one
  level deep; a chain is followed at most 64 steps and the components of nested structures 16 levels deep (both far beyond
  real code).
- CDS: names in path filters (`_Assoc[ field = 'x' ]`) and in the parameters passed to a source are not linked; an
  element selected from several sources without a prefix is linked only if a source in the sources has it, or the
  view has a single source; annotation values are linked only for the keys listed above; elements of entities outside
  the sources are external symbols (`scip-abap abap . . I_CURRENCY#CURRENCY.`).
- RAP: `%param`, `%cid` and the other framework components have no symbol; derived types of entities outside the sources
  (released APIs used through EML) and the saver's `create`/`update`/`delete` parameters are not typed; `FIELDS ( … )` after
  `BY \_assoc` uses the association's target only when it is in the sources; actions added by `extend behavior for X` become
  members of `X`.
- DCLS conditions and SRVD sources are read by hand-written readers (abaplint has no parser for them): unusual syntax
  (`aspect` other than `pfcg_auth`/`user`, `replacing { … }`) is skipped.
- Dynpros, GUI statuses, messages (`MESSAGE e001(zmsg)`) and text symbols are not linked.
- A method called on a class outside the sources is linked only where the class is certain (see "Symbols"): not on the result
  of an external call, on a variable declared from one, or in `CALL METHOD cls=>meth`. abaplint reports a call of a method that a
  class of the sources inherits from a super class outside them as an error, so those calls (and the rest of the block) are missing.
- Names read from tables (see "Names read from database tables") are followed only within one procedure and only through the
  flows listed there: not through method parameters, returning values, class attributes, `MOVE-CORRESPONDING`, `ls2 = ls`
  (structure copies), `CONV`/`COND`/string templates, `LOOP AT … GROUP BY`, `FOR` expressions, `SELECT … INTO TABLE` of elementary
  rows, or `SELECT *` from joins; the key conditions of `LOOP AT … WHERE`, `READ TABLE … WITH KEY` and table expressions do not
  narrow the rows; only abapGit's `.tabu.json` and BC Sets are read as table contents (not `.tdat`/view maintenance data or
  other serializers).
- Function-module parameters have no definition occurrence (they are declared in the XML).
- Where the syntax check meets an error (an unknown `Z` object, say), it skips the rest of the enclosing block, as
  abaplint does; references after the error in that block are missing.
