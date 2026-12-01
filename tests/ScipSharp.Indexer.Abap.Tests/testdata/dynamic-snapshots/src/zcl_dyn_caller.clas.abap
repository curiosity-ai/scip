 CLASS zcl_dyn_caller DEFINITION PUBLIC CREATE PUBLIC.
*      ^^^^^^^^^^^^^^ definition scip-abap abap dynamic . ZCL_DYN_CALLER#
*                     kind Class
*                     display_name zcl_dyn_caller
*                     documentation
*                     > ```abap
*                     > CLASS zcl_dyn_caller DEFINITION PUBLIC CREATE PUBLIC.
*                     > ```
   PUBLIC SECTION.
     METHODS run.
*            ^^^ definition scip-abap abap dynamic . ZCL_DYN_CALLER#RUN().
*                kind Method
*                display_name run
*                documentation
*                > ```abap
*                > METHODS run.
*                > ```
     METHODS negatives.
*            ^^^^^^^^^ definition scip-abap abap dynamic . ZCL_DYN_CALLER#NEGATIVES().
*                      kind Method
*                      display_name negatives
*                      documentation
*                      > ```abap
*                      > METHODS negatives.
*                      > ```
   PRIVATE SECTION.
     METHODS change CHANGING cv_name TYPE string.
*            ^^^^^^ definition scip-abap abap dynamic . ZCL_DYN_CALLER#CHANGE().
*                   kind Method
*                   display_name change
*                   documentation
*                   > ```abap
*                   > METHODS change CHANGING cv_name TYPE string.
*                   > ```
*                            ^^^^^^^ definition scip-abap abap dynamic . ZCL_DYN_CALLER#CHANGE().(CV_NAME)
*                                    kind Parameter
*                                    display_name cv_name
*                                    documentation
*                                    > ```abap
*                                    > METHODS change CHANGING cv_name TYPE string.
*                                    > ```
 ENDCLASS.
 
 CLASS zcl_dyn_caller IMPLEMENTATION.
*      ^^^^^^^^^^^^^^ reference scip-abap abap dynamic . ZCL_DYN_CALLER#
*  ⌄ enclosing_range_start scip-abap abap dynamic . ZCL_DYN_CALLER#RUN().
   METHOD run.
*         ^^^ definition scip-abap abap dynamic . ZCL_DYN_CALLER#RUN().
*             kind Method
*             display_name run
*             documentation
*             > ```abap
*             > METHODS run.
*             > ```
     CONSTANTS lc_class TYPE string VALUE 'ZCL_DYN_TARGET'.
*              ^^^^^^^^ definition local 0
*                       kind Variable
*                       display_name lc_class
*                       documentation
*                       > ```abap
*                       > CONSTANTS lc_class TYPE string VALUE 'ZCL_DYN_TARGET'.
*                       > ```
     DATA lo TYPE REF TO object.
*         ^^ definition local 1
*            kind Variable
*            display_name lo
*            documentation
*            > ```abap
*            > DATA lo TYPE REF TO object.
*            > ```
     DATA lo_target TYPE REF TO zcl_dyn_target.
*         ^^^^^^^^^ definition local 2
*                   kind Variable
*                   display_name lo_target
*                   documentation
*                   > ```abap
*                   > DATA lo_target TYPE REF TO zcl_dyn_target.
*                   > ```
*                               ^^^^^^^^^^^^^^ reference scip-abap abap dynamic . ZCL_DYN_TARGET#
     DATA lo_api TYPE REF TO zif_dyn_api.
*         ^^^^^^ definition local 3
*                kind Variable
*                display_name lo_api
*                documentation
*                > ```abap
*                > DATA lo_api TYPE REF TO zif_dyn_api.
*                > ```
*                            ^^^^^^^^^^^ reference scip-abap abap dynamic . ZIF_DYN_API#
     DATA lr TYPE REF TO data.
*         ^^ definition local 4
*            kind Variable
*            display_name lr
*            documentation
*            > ```abap
*            > DATA lr TYPE REF TO data.
*            > ```
     DATA ls_row TYPE zcl_dyn_target=>ty_row.
*         ^^^^^^ definition local 5
*                kind Variable
*                display_name ls_row
*                documentation
*                > ```abap
*                > DATA ls_row TYPE zcl_dyn_target=>ty_row.
*                > ```
*                     ^^^^^^^^^^^^^^ reference scip-abap abap dynamic . ZCL_DYN_TARGET#
*                                     ^^^^^^ reference scip-abap abap dynamic . ZCL_DYN_TARGET#TY_ROW#
     DATA ls_db TYPE zdyn_table.
*         ^^^^^ definition local 6
*               kind Variable
*               display_name ls_db
*               documentation
*               > ```abap
*               > DATA ls_db TYPE zdyn_table.
*               > ```
*                    ^^^^^^^^^^ reference scip-abap abap dynamic . ZDYN_TABLE#
     DATA lv_field TYPE i.
*         ^^^^^^^^ definition local 7
*                  kind Variable
*                  display_name lv_field
*                  documentation
*                  > ```abap
*                  > DATA lv_field TYPE i.
*                  > ```
     FIELD-SYMBOLS <fs> TYPE any.
*                  ^^^^ definition local 8
*                       kind Variable
*                       display_name <fs>
*                       documentation
*                       > ```abap
*                       > FIELD-SYMBOLS <fs> TYPE any.
*                       > ```
     DATA(lv_meth) = 'RUN'.
*         ^^^^^^^ definition local 9
*                 kind Variable
*                 display_name lv_meth
*                 documentation
*                 > ```abap
*                 > DATA(lv_meth) = 'RUN'.
*                 > ```
     DATA lv_attr TYPE string VALUE 'MV_VALUE'.
*         ^^^^^^^ definition local 10
*                 kind Variable
*                 display_name lv_attr
*                 documentation
*                 > ```abap
*                 > DATA lv_attr TYPE string VALUE 'MV_VALUE'.
*                 > ```
     DATA lv_type TYPE string.
*         ^^^^^^^ definition local 11
*                 kind Variable
*                 display_name lv_type
*                 documentation
*                 > ```abap
*                 > DATA lv_type TYPE string.
*                 > ```
     lv_type = `ZCL_DYN_TARGET=>TY_ROW`.
*    ^^^^^^^ reference local 11
 
     " classes
     CREATE OBJECT lo TYPE ('ZCL_DYN_TARGET').
*                  ^^ reference local 1
*                            ^^^^^^^^^^^^^^ reference scip-abap abap dynamic . ZCL_DYN_TARGET#
     CREATE OBJECT lo TYPE (lc_class).
*                  ^^ reference local 1
*                           ^^^^^^^^ reference local 0
*                           ^^^^^^^^ reference scip-abap abap dynamic . ZCL_DYN_TARGET#
     CREATE OBJECT lo TYPE (zif_dyn_api=>c_class).
*                  ^^ reference local 1
*                           ^^^^^^^^^^^ reference scip-abap abap dynamic . ZIF_DYN_API#
*                                        ^^^^^^^ reference scip-abap abap dynamic . ZIF_DYN_API#C_CLASS.
*                                        ^^^^^^^ reference scip-abap abap dynamic . ZCL_DYN_TARGET#
     CREATE OBJECT lo TYPE ('\CLASS=ZCL_DYN_TARGET').
*                  ^^ reference local 1
*                                   ^^^^^^^^^^^^^^ reference scip-abap abap dynamic . ZCL_DYN_TARGET#
     CREATE OBJECT lo_target.
*                  ^^^^^^^^^ reference local 2
 
     " methods
     CALL METHOD ('ZCL_DYN_TARGET')=>('MAKE').
*                  ^^^^^^^^^^^^^^ reference scip-abap abap dynamic . ZCL_DYN_TARGET#
*                                      ^^^^ reference scip-abap abap dynamic . ZCL_DYN_TARGET#MAKE().
     CALL METHOD (lc_class)=>(zif_dyn_api=>c_names-method).
*                 ^^^^^^^^ reference local 0
*                 ^^^^^^^^ reference scip-abap abap dynamic . ZCL_DYN_TARGET#
*                             ^^^^^^^^^^^ reference scip-abap abap dynamic . ZIF_DYN_API#
*                                          ^^^^^^^ reference scip-abap abap dynamic . ZIF_DYN_API#C_NAMES.
*                                                  ^^^^^^ reference scip-abap abap dynamic . ZIF_DYN_API#C_NAMES.METHOD.
*                                                  ^^^^^^ reference scip-abap abap dynamic . ZCL_DYN_TARGET#MAKE().
     CALL METHOD zcl_dyn_target=>('make').
*                ^^^^^^^^^^^^^^ reference scip-abap abap dynamic . ZCL_DYN_TARGET#
*                                  ^^^^ reference scip-abap abap dynamic . ZCL_DYN_TARGET#MAKE().
     CALL METHOD lo_target->(lv_meth).
*                ^^^^^^^^^ reference local 2
*                            ^^^^^^^ reference local 9
*                            ^^^^^^^ reference scip-abap abap dynamic . ZCL_DYN_TARGET#RUN().
     CALL METHOD lo_target->('BASE_METH').
*                ^^^^^^^^^ reference local 2
*                             ^^^^^^^^^ reference scip-abap abap dynamic . ZCL_DYN_BASE#BASE_METH().
     CALL METHOD lo_target->('ZIF_DYN_API~DO_IT').
*                ^^^^^^^^^ reference local 2
*                             ^^^^^^^^^^^ reference scip-abap abap dynamic . ZIF_DYN_API#
*                                         ^^^^^ reference scip-abap abap dynamic . ZIF_DYN_API#DO_IT().
     CALL METHOD lo_api->('DO_IT').
*                ^^^^^^ reference local 3
*                          ^^^^^ reference scip-abap abap dynamic . ZIF_DYN_API#DO_IT().
     CALL METHOD ('ZCL_DYN_TARGET')=>make.
*                  ^^^^^^^^^^^^^^ reference scip-abap abap dynamic . ZCL_DYN_TARGET#
*                                    ^^^^ reference scip-abap abap dynamic . ZCL_DYN_TARGET#MAKE().
     CALL METHOD ('CL_GUI_FRONTEND_SERVICES')=>('FILE_OPEN_DIALOG').
*                  ^^^^^^^^^^^^^^^^^^^^^^^^ reference scip-abap abap . . CL_GUI_FRONTEND_SERVICES#
*                                                ^^^^^^^^^^^^^^^^ reference scip-abap abap . . CL_GUI_FRONTEND_SERVICES#FILE_OPEN_DIALOG().
 
     " types
     CREATE DATA lr TYPE ('ZCL_DYN_TARGET=>TY_ROW').
*                ^^ reference local 4
*                          ^^^^^^^^^^^^^^ reference scip-abap abap dynamic . ZCL_DYN_TARGET#
*                                          ^^^^^^ reference scip-abap abap dynamic . ZCL_DYN_TARGET#TY_ROW#
     CREATE DATA lr TYPE (lv_type).
*                ^^ reference local 4
*                         ^^^^^^^ reference local 11
*                         ^^^^^^^ reference scip-abap abap dynamic . ZCL_DYN_TARGET#TY_ROW#
     CREATE DATA lr TYPE TABLE OF ('ZDYN_TABLE').
*                ^^ reference local 4
*                                   ^^^^^^^^^^ reference scip-abap abap dynamic . ZDYN_TABLE#
     CREATE DATA lr TYPE REF TO ('ZCL_DYN_TARGET').
*                ^^ reference local 4
*                                 ^^^^^^^^^^^^^^ reference scip-abap abap dynamic . ZCL_DYN_TARGET#
     CREATE DATA lr TYPE (' zdyn_table-field1 ').
*                ^^ reference local 4
*                           ^^^^^^^^^^ reference scip-abap abap dynamic . ZDYN_TABLE#
*                                      ^^^^^^ reference scip-abap abap dynamic . ZDYN_TABLE#FIELD1.
     CREATE DATA lr TYPE ('\TYPE=ZDYN_TABLE').
*                ^^ reference local 4
*                                ^^^^^^^^^^ reference scip-abap abap dynamic . ZDYN_TABLE#
     CREATE DATA lr TYPE ('ZIF_DYN_API=>TY_ID').
*                ^^ reference local 4
*                          ^^^^^^^^^^^ reference scip-abap abap dynamic . ZIF_DYN_API#
*                                       ^^^^^ reference scip-abap abap dynamic . ZIF_DYN_API#TY_ID#
     CREATE DATA lr TYPE ('ZCL_DYN_TARGET=>TY_ROW-SUB-X').
*                ^^ reference local 4
*                          ^^^^^^^^^^^^^^ reference scip-abap abap dynamic . ZCL_DYN_TARGET#
*                                          ^^^^^^ reference scip-abap abap dynamic . ZCL_DYN_TARGET#TY_ROW#
*                                                 ^^^ reference scip-abap abap dynamic . ZCL_DYN_TARGET#TY_ROW#SUB.
*                                                     ^ reference scip-abap abap dynamic . ZCL_DYN_TARGET#TY_ROW#SUB.X.
     CREATE DATA lr TYPE ('BAPIRET2').
*                ^^ reference local 4
*                          ^^^^^^^^ reference scip-abap abap . . BAPIRET2#
     CREATE DATA lr LIKE ('LS_ROW-SUB-X').
*                ^^ reference local 4
*                          ^^^^^^ reference local 5
*                                 ^^^ reference scip-abap abap dynamic . ZCL_DYN_TARGET#TY_ROW#SUB.
*                                     ^ reference scip-abap abap dynamic . ZCL_DYN_TARGET#TY_ROW#SUB.X.
 
     " data objects and components
     ASSIGN ('ZCL_DYN_TARGET=>GS_ROW-SUB-X') TO <fs>.
*             ^^^^^^^^^^^^^^ reference scip-abap abap dynamic . ZCL_DYN_TARGET#
*                             ^^^^^^ reference scip-abap abap dynamic . ZCL_DYN_TARGET#GS_ROW.
*                                    ^^^ reference scip-abap abap dynamic . ZCL_DYN_TARGET#TY_ROW#SUB.
*                                        ^ reference scip-abap abap dynamic . ZCL_DYN_TARGET#TY_ROW#SUB.X.
*                                               ^^^^ reference local 8
     ASSIGN ('LS_ROW') TO <fs>.
*             ^^^^^^ reference local 5
*                         ^^^^ reference local 8
     ASSIGN lo_target->(lv_attr) TO <fs>.
*           ^^^^^^^^^ reference local 2
*                       ^^^^^^^ reference local 10
*                       ^^^^^^^ reference scip-abap abap dynamic . ZCL_DYN_TARGET#MV_VALUE.
*                                   ^^^^ reference local 8
     ASSIGN ('ZCL_DYN_TARGET')=>('GS_ROW') TO <fs>.
*             ^^^^^^^^^^^^^^ reference scip-abap abap dynamic . ZCL_DYN_TARGET#
*                                 ^^^^^^ reference scip-abap abap dynamic . ZCL_DYN_TARGET#GS_ROW.
*                                             ^^^^ reference local 8
     ASSIGN zcl_dyn_target=>('GS_ROW') TO <fs>.
*           ^^^^^^^^^^^^^^ reference scip-abap abap dynamic . ZCL_DYN_TARGET#
*                             ^^^^^^ reference scip-abap abap dynamic . ZCL_DYN_TARGET#GS_ROW.
*                                         ^^^^ reference local 8
     ASSIGN zcl_dyn_target=>('GV_BASE') TO <fs>.
*           ^^^^^^^^^^^^^^ reference scip-abap abap dynamic . ZCL_DYN_TARGET#
*                             ^^^^^^^ reference scip-abap abap dynamic . ZCL_DYN_BASE#GV_BASE.
*                                          ^^^^ reference local 8
     ASSIGN COMPONENT 'FIELD' OF STRUCTURE ls_row TO <fs>.
*                      ^^^^^ reference scip-abap abap dynamic . ZCL_DYN_TARGET#TY_ROW#FIELD.
*                                          ^^^^^^ reference local 5
*                                                    ^^^^ reference local 8
     ASSIGN COMPONENT `sub` OF STRUCTURE ls_row TO <fs>.
*                      ^^^ reference scip-abap abap dynamic . ZCL_DYN_TARGET#TY_ROW#SUB.
*                                        ^^^^^^ reference local 5
*                                                  ^^^^ reference local 8
     ASSIGN COMPONENT 'FIELD2' OF STRUCTURE ls_db TO <fs>.
*                      ^^^^^^ reference scip-abap abap dynamic . ZDYN_TABLE#FIELD2.
*                                           ^^^^^ reference local 6
*                                                    ^^^^ reference local 8
     ASSIGN ('(ZDYN_REPORT)GV_COUNTER') TO <fs>.
*              ^^^^^^^^^^^ reference scip-abap abap dynamic . ZDYN_REPORT/
*                          ^^^^^^^^^^ reference scip-abap abap dynamic . ZDYN_REPORT/GV_COUNTER.
*                                          ^^^^ reference local 8
 
     " database tables and fields
     SELECT * FROM ('ZDYN_TABLE') INTO TABLE @DATA(lt_rows).
*                    ^^^^^^^^^^ reference scip-abap abap dynamic . ZDYN_TABLE#
*                                                  ^^^^^^^ definition local 12
*                                                          kind Variable
*                                                          display_name lt_rows
*                                                          documentation
*                                                          > ```abap
*                                                          > SELECT * FROM ('ZDYN_TABLE') INTO TABLE @DATA(lt_rows).
*                                                          > ```
     SELECT * FROM ('ZI_DYN_ENTITY') INTO TABLE @lt_rows.
*                    ^^^^^^^^^^^^^ reference scip-abap abap dynamic . ZI_DYN_ENTITY#
*                                                ^^^^^^^ reference local 12
     SELECT SINGLE ('FIELD1') FROM zdyn_table INTO @lv_field.
*                    ^^^^^^ reference scip-abap abap dynamic . ZDYN_TABLE#FIELD1.
*                                  ^^^^^^^^^^ reference scip-abap abap dynamic . ZDYN_TABLE#
*                                                   ^^^^^^^^ reference local 7
     SELECT SINGLE ('Field2') FROM zi_dyn_entity INTO @lv_field.
*                    ^^^^^^ reference scip-abap abap dynamic . ZI_DYN_ENTITY#FIELD2.
*                                  ^^^^^^^^^^^^^ reference scip-abap abap dynamic . ZI_DYN_ENTITY#
*                                                      ^^^^^^^^ reference local 7
     UPDATE (zif_dyn_api=>c_names-table) FROM ls_db.
*            ^^^^^^^^^^^ reference scip-abap abap dynamic . ZIF_DYN_API#
*                         ^^^^^^^ reference scip-abap abap dynamic . ZIF_DYN_API#C_NAMES.
*                                 ^^^^^ reference scip-abap abap dynamic . ZIF_DYN_API#C_NAMES.TABLE.
*                                 ^^^^^ reference scip-abap abap dynamic . ZDYN_TABLE#
*                                             ^^^^^ reference local 6
     INSERT ('ZDYN_TABLE') FROM ls_db.
*             ^^^^^^^^^^ reference scip-abap abap dynamic . ZDYN_TABLE#
*                               ^^^^^ reference local 6
     MODIFY ('ZDYN_TABLE') FROM ls_db.
*             ^^^^^^^^^^ reference scip-abap abap dynamic . ZDYN_TABLE#
*                               ^^^^^ reference local 6
     DELETE FROM ('ZDYN_TABLE') WHERE field1 = 1.
*                  ^^^^^^^^^^ reference scip-abap abap dynamic . ZDYN_TABLE#
     SELECT * FROM ('MARA') INTO TABLE @DATA(lt_mara).
*                    ^^^^ reference scip-abap abap . . MARA#
*                                            ^^^^^^^ definition local 13
*                                                    kind Variable
*                                                    display_name lt_mara
*                                                    documentation
*                                                    > ```abap
*                                                    > SELECT * FROM ('MARA') INTO TABLE @DATA(lt_mara).
*                                                    > ```
 
     " programs and function modules
     CALL FUNCTION 'Z_DYN_FM'.
*                   ^^^^^^^^ reference scip-abap abap dynamic . Z_DYN_FM().
     SUBMIT ('ZDYN_REPORT') AND RETURN.
*             ^^^^^^^^^^^ reference scip-abap abap dynamic . ZDYN_REPORT/
 
     " RTTI by name
     DATA(lo_type) = cl_abap_typedescr=>describe_by_name( 'ZDYN_TABLE' ).
*         ^^^^^^^ definition local 14
*                 kind Variable
*                 display_name lo_type
*                 documentation
*                 > ```abap
*                 > DATA(lo_type) = cl_abap_typedescr=>describe_by_name( 'ZDYN_TABLE' ).
*                 > ```
*                    ^^^^^^^^^^^^^^^^^ reference scip-abap abap . . CL_ABAP_TYPEDESCR#
*                                       ^^^^^^^^^^^^^^^^ reference scip-abap abap . . CL_ABAP_TYPEDESCR#DESCRIBE_BY_NAME().
*                                                          ^^^^^^^^^^ reference scip-abap abap dynamic . ZDYN_TABLE#
     lo_type = cl_abap_structdescr=>describe_by_name( p_name = 'ZCL_DYN_TARGET=>TY_ROW' ).
*    ^^^^^^^ reference local 14
*              ^^^^^^^^^^^^^^^^^^^ reference scip-abap abap . . CL_ABAP_STRUCTDESCR#
*                                   ^^^^^^^^^^^^^^^^ reference scip-abap abap . . CL_ABAP_STRUCTDESCR#DESCRIBE_BY_NAME().
*                                                               ^^^^^^^^^^^^^^ reference scip-abap abap dynamic . ZCL_DYN_TARGET#
*                                                                               ^^^^^^ reference scip-abap abap dynamic . ZCL_DYN_TARGET#TY_ROW#
     lo_type = cl_abap_classdescr=>describe_by_name( lc_class ).
*    ^^^^^^^ reference local 14
*              ^^^^^^^^^^^^^^^^^^ reference scip-abap abap . . CL_ABAP_CLASSDESCR#
*                                  ^^^^^^^^^^^^^^^^ reference scip-abap abap . . CL_ABAP_CLASSDESCR#DESCRIBE_BY_NAME().
*                                                    ^^^^^^^^ reference local 0
*                                                    ^^^^^^^^ reference scip-abap abap dynamic . ZCL_DYN_TARGET#
     lo_type = cl_abap_typedescr=>describe_by_name( 'ZI_DYN_ENTITY' ).
*    ^^^^^^^ reference local 14
*              ^^^^^^^^^^^^^^^^^ reference scip-abap abap . . CL_ABAP_TYPEDESCR#
*                                 ^^^^^^^^^^^^^^^^ reference scip-abap abap . . CL_ABAP_TYPEDESCR#DESCRIBE_BY_NAME().
*                                                    ^^^^^^^^^^^^^ reference scip-abap abap dynamic . ZI_DYN_ENTITY#
     lo_type = cl_abap_typedescr=>describe_by_name( 'MARA' ).
*    ^^^^^^^ reference local 14
*              ^^^^^^^^^^^^^^^^^ reference scip-abap abap . . CL_ABAP_TYPEDESCR#
*                                 ^^^^^^^^^^^^^^^^ reference scip-abap abap . . CL_ABAP_TYPEDESCR#DESCRIBE_BY_NAME().
*                                                    ^^^^ reference scip-abap abap . . MARA#
     lo_type = cl_abap_elemdescr=>describe_by_name( lv_type ).
*    ^^^^^^^ reference local 14
*              ^^^^^^^^^^^^^^^^^ reference scip-abap abap . . CL_ABAP_ELEMDESCR#
*                                 ^^^^^^^^^^^^^^^^ reference scip-abap abap . . CL_ABAP_ELEMDESCR#DESCRIBE_BY_NAME().
*                                                   ^^^^^^^ reference local 11
*                                                   ^^^^^^^ reference scip-abap abap dynamic . ZCL_DYN_TARGET#TY_ROW#
   ENDMETHOD.
*           ⌃ enclosing_range_end scip-abap abap dynamic . ZCL_DYN_CALLER#RUN().
 
*  ⌄ enclosing_range_start scip-abap abap dynamic . ZCL_DYN_CALLER#NEGATIVES().
   METHOD negatives.
*         ^^^^^^^^^ definition scip-abap abap dynamic . ZCL_DYN_CALLER#NEGATIVES().
*                   kind Method
*                   display_name negatives
*                   documentation
*                   > ```abap
*                   > METHODS negatives.
*                   > ```
     DATA lo TYPE REF TO object.
*         ^^ definition local 15
*            kind Variable
*            display_name lo
*            documentation
*            > ```abap
*            > DATA lo TYPE REF TO object.
*            > ```
     DATA lr TYPE REF TO data.
*         ^^ definition local 16
*            kind Variable
*            display_name lr
*            documentation
*            > ```abap
*            > DATA lr TYPE REF TO data.
*            > ```
     DATA ls_row TYPE zcl_dyn_target=>ty_row.
*         ^^^^^^ definition local 17
*                kind Variable
*                display_name ls_row
*                documentation
*                > ```abap
*                > DATA ls_row TYPE zcl_dyn_target=>ty_row.
*                > ```
*                     ^^^^^^^^^^^^^^ reference scip-abap abap dynamic . ZCL_DYN_TARGET#
*                                     ^^^^^^ reference scip-abap abap dynamic . ZCL_DYN_TARGET#TY_ROW#
     DATA lv_reassigned TYPE string VALUE 'ZCL_DYN_TARGET'.
*         ^^^^^^^^^^^^^ definition local 18
*                       kind Variable
*                       display_name lv_reassigned
*                       documentation
*                       > ```abap
*                       > DATA lv_reassigned TYPE string VALUE 'ZCL_DYN_TARGET'.
*                       > ```
     DATA lv_changed TYPE string VALUE 'ZCL_DYN_TARGET'.
*         ^^^^^^^^^^ definition local 19
*                    kind Variable
*                    display_name lv_changed
*                    documentation
*                    > ```abap
*                    > DATA lv_changed TYPE string VALUE 'ZCL_DYN_TARGET'.
*                    > ```
     DATA lv_aliased TYPE string VALUE 'ZCL_DYN_TARGET'.
*         ^^^^^^^^^^ definition local 20
*                    kind Variable
*                    display_name lv_aliased
*                    documentation
*                    > ```abap
*                    > DATA lv_aliased TYPE string VALUE 'ZCL_DYN_TARGET'.
*                    > ```
     DATA lv_referenced TYPE string VALUE 'ZCL_DYN_TARGET'.
*         ^^^^^^^^^^^^^ definition local 21
*                       kind Variable
*                       display_name lv_referenced
*                       documentation
*                       > ```abap
*                       > DATA lv_referenced TYPE string VALUE 'ZCL_DYN_TARGET'.
*                       > ```
     DATA lv_late TYPE string.
*         ^^^^^^^ definition local 22
*                 kind Variable
*                 display_name lv_late
*                 documentation
*                 > ```abap
*                 > DATA lv_late TYPE string.
*                 > ```
     FIELD-SYMBOLS <name> TYPE string.
*                  ^^^^^^ definition local 23
*                         kind Variable
*                         display_name <name>
*                         documentation
*                         > ```abap
*                         > FIELD-SYMBOLS <name> TYPE string.
*                         > ```
     FIELD-SYMBOLS <fs> TYPE any.
*                  ^^^^ definition local 24
*                       kind Variable
*                       display_name <fs>
*                       documentation
*                       > ```abap
*                       > FIELD-SYMBOLS <fs> TYPE any.
*                       > ```
 
     " variables that are not assigned once
     lv_reassigned = 'ZCL_DYN_BASE'.
*    ^^^^^^^^^^^^^ reference local 18
     change( CHANGING cv_name = lv_changed ).
*    ^^^^^^ reference scip-abap abap dynamic . ZCL_DYN_CALLER#CHANGE().
*                               ^^^^^^^^^^ reference local 19
     ASSIGN lv_aliased TO <name>.
*           ^^^^^^^^^^ reference local 20
*                         ^^^^^^ reference local 23
     DATA(lr_name) = REF #( lv_referenced ).
*         ^^^^^^^ definition local 25
*                 kind Variable
*                 display_name lr_name
*                 documentation
*                 > ```abap
*                 > DATA(lr_name) = REF #( lv_referenced ).
*                 > ```
*                           ^^^^^^^^^^^^^ reference local 21
     CREATE OBJECT lo TYPE (lv_reassigned).
*                  ^^ reference local 15
*                           ^^^^^^^^^^^^^ reference local 18
     CREATE OBJECT lo TYPE (lv_changed).
*                  ^^ reference local 15
*                           ^^^^^^^^^^ reference local 19
     CREATE OBJECT lo TYPE (lv_aliased).
*                  ^^ reference local 15
*                           ^^^^^^^^^^ reference local 20
     CREATE OBJECT lo TYPE (lv_referenced).
*                  ^^ reference local 15
*                           ^^^^^^^^^^^^^ reference local 21
     CREATE OBJECT lo TYPE (lv_late).
*                  ^^ reference local 15
*                           ^^^^^^^ reference local 22
     lv_late = 'ZCL_DYN_TARGET'.
*    ^^^^^^^ reference local 22
     CREATE OBJECT lo TYPE (lv_late).
*                  ^^ reference local 15
*                           ^^^^^^^ reference local 22
*                           ^^^^^^^ reference scip-abap abap dynamic . ZCL_DYN_TARGET#
 
     " names that are not plain names, or not found
     CREATE OBJECT lo TYPE ('ZCL_' & 'DYN_TARGET').
*                  ^^ reference local 15
     CREATE OBJECT lo TYPE ('ZCL DYN TARGET').
*                  ^^ reference local 15
     CREATE OBJECT lo TYPE ('ZCL_DYN_TARGET=>').
*                  ^^ reference local 15
     CALL METHOD ('ZCL_DYN_TARGET')=>('NO_SUCH_METHOD').
*                  ^^^^^^^^^^^^^^ reference scip-abap abap dynamic . ZCL_DYN_TARGET#
     CREATE DATA lr TYPE ('ZCL_DYN_TARGET=>NO_SUCH_TYPE').
*                ^^ reference local 16
*                          ^^^^^^^^^^^^^^ reference scip-abap abap dynamic . ZCL_DYN_TARGET#
     ASSIGN COMPONENT 'NO_SUCH_FIELD' OF STRUCTURE ls_row TO <fs>.
*                                                  ^^^^^^ reference local 17
*                                                            ^^^^ reference local 24
     ASSIGN ('NO_SUCH_VARIABLE') TO <fs>.
*                                   ^^^^ reference local 24
     SELECT * FROM ('ZDYN_TABLE AS T') INTO TABLE @DATA(lt_rows).
*                                                       ^^^^^^^ definition local 26
*                                                               kind Variable
*                                                               display_name lt_rows
*                                                               documentation
*                                                               > ```abap
*                                                               > SELECT * FROM ('ZDYN_TABLE AS T') INTO TABLE @DATA(lt_rows).
*                                                               > ```
     SELECT SINGLE ('FIELD1, FIELD2') FROM zdyn_table INTO @DATA(ls_db).
*                                          ^^^^^^^^^^ reference scip-abap abap dynamic . ZDYN_TABLE#
*                                                                ^^^^^ definition local 27
*                                                                      kind Variable
*                                                                      display_name ls_db
*                                                                      documentation
*                                                                      > ```abap
*                                                                      > SELECT SINGLE ('FIELD1, FIELD2') FROM zdyn_table INTO @DATA(ls_db).
*                                                                      > ```
   ENDMETHOD.
*           ⌃ enclosing_range_end scip-abap abap dynamic . ZCL_DYN_CALLER#NEGATIVES().
 
*  ⌄ enclosing_range_start scip-abap abap dynamic . ZCL_DYN_CALLER#CHANGE().
   METHOD change.
*         ^^^^^^ definition scip-abap abap dynamic . ZCL_DYN_CALLER#CHANGE().
*                kind Method
*                display_name change
*                documentation
*                > ```abap
*                > METHODS change CHANGING cv_name TYPE string.
*                > ```
   ENDMETHOD.
*           ⌃ enclosing_range_end scip-abap abap dynamic . ZCL_DYN_CALLER#CHANGE().
 ENDCLASS.
 
