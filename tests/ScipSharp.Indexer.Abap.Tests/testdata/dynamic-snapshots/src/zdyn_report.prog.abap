 REPORT zdyn_report.
*       ^^^^^^^^^^^ definition scip-abap abap dynamic . ZDYN_REPORT/
*                   kind Namespace
*                   display_name ZDYN_REPORT
 
 CONSTANTS gc_form TYPE string VALUE 'SHOW'.
*          ^^^^^^^ definition scip-abap abap dynamic . ZDYN_REPORT/GC_FORM.
*                  kind Constant
*                  display_name gc_form
*                  documentation
*                  > ```abap
*                  > CONSTANTS gc_form TYPE string VALUE 'SHOW'.
*                  > ```
 CONSTANTS: BEGIN OF gc_prog,
*                    ^^^^^^^ definition scip-abap abap dynamic . ZDYN_REPORT/GC_PROG.
*                            kind Constant
*                            display_name gc_prog
*                            documentation
*                            > ```abap
*                            > CONSTANTS BEGIN OF gc_prog,
*                            > ```
              name  TYPE string VALUE 'ZDYN_REPORT',
*             ^^^^ definition scip-abap abap dynamic . ZDYN_REPORT/GC_PROG.NAME.
*                  kind Constant
*                  display_name name
*                  documentation
*                  > ```abap
*                  > CONSTANTS name TYPE string VALUE 'ZDYN_REPORT',
*                  > ```
              group TYPE string VALUE 'SAPLZDYN_FG',
*             ^^^^^ definition scip-abap abap dynamic . ZDYN_REPORT/GC_PROG.GROUP.
*                   kind Constant
*                   display_name group
*                   documentation
*                   > ```abap
*                   > CONSTANTS group TYPE string VALUE 'SAPLZDYN_FG',
*                   > ```
            END OF gc_prog.
 DATA gv_counter TYPE i.
*     ^^^^^^^^^^ definition scip-abap abap dynamic . ZDYN_REPORT/GV_COUNTER.
*                kind Variable
*                display_name gv_counter
*                documentation
*                > ```abap
*                > DATA gv_counter TYPE i.
*                > ```
 DATA gv_form TYPE string VALUE 'FG_FORM'.
*     ^^^^^^^ definition scip-abap abap dynamic . ZDYN_REPORT/GV_FORM.
*             kind Variable
*             display_name gv_form
*             documentation
*             > ```abap
*             > DATA gv_form TYPE string VALUE 'FG_FORM'.
*             > ```
 DATA gv_name TYPE string.
*     ^^^^^^^ definition scip-abap abap dynamic . ZDYN_REPORT/GV_NAME.
*             kind Variable
*             display_name gv_name
*             documentation
*             > ```abap
*             > DATA gv_name TYPE string.
*             > ```
 TYPES: BEGIN OF ty_local,
*                ^^^^^^^^ definition scip-abap abap dynamic . ZDYN_REPORT/TY_LOCAL#
*                         kind Type
*                         display_name ty_local
*                         documentation
*                         > ```abap
*                         > TYPES BEGIN OF ty_local,
*                         > ```
          id TYPE i,
*         ^^ definition scip-abap abap dynamic . ZDYN_REPORT/TY_LOCAL#ID.
*            kind Field
*            display_name id
*            documentation
*            > ```abap
*            > TYPES id TYPE i,
*            > ```
        END OF ty_local.
 
 CLASS lcl_local DEFINITION.
*      ^^^^^^^^^ definition scip-abap abap dynamic . ZDYN_REPORT/LCL_LOCAL#
*                kind Class
*                display_name lcl_local
*                documentation
*                > ```abap
*                > CLASS lcl_local DEFINITION.
*                > ```
   PUBLIC SECTION.
     CLASS-METHODS hello.
*                  ^^^^^ definition scip-abap abap dynamic . ZDYN_REPORT/LCL_LOCAL#HELLO().
*                        kind StaticMethod
*                        display_name hello
*                        documentation
*                        > ```abap
*                        > CLASS-METHODS hello.
*                        > ```
 ENDCLASS.
 
 CLASS lcl_local IMPLEMENTATION.
*      ^^^^^^^^^ reference scip-abap abap dynamic . ZDYN_REPORT/LCL_LOCAL#
*  ⌄ enclosing_range_start scip-abap abap dynamic . ZDYN_REPORT/LCL_LOCAL#HELLO().
   METHOD hello.
*         ^^^^^ definition scip-abap abap dynamic . ZDYN_REPORT/LCL_LOCAL#HELLO().
*               kind StaticMethod
*               display_name hello
*               documentation
*               > ```abap
*               > CLASS-METHODS hello.
*               > ```
   ENDMETHOD.
*           ⌃ enclosing_range_end scip-abap abap dynamic . ZDYN_REPORT/LCL_LOCAL#HELLO().
 ENDCLASS.
 
 START-OF-SELECTION.
   DATA lo TYPE REF TO object.
*       ^^ definition scip-abap abap dynamic . ZDYN_REPORT/LO.
*          kind Variable
*          display_name lo
*          documentation
*          > ```abap
*          > DATA lo TYPE REF TO object.
*          > ```
   DATA lr TYPE REF TO data.
*       ^^ definition scip-abap abap dynamic . ZDYN_REPORT/LR.
*          kind Variable
*          display_name lr
*          documentation
*          > ```abap
*          > DATA lr TYPE REF TO data.
*          > ```
   FIELD-SYMBOLS <fs> TYPE any.
*                ^^^^ definition scip-abap abap dynamic . ZDYN_REPORT/`<FS>`.
*                     kind Variable
*                     display_name <fs>
*                     documentation
*                     > ```abap
*                     > FIELD-SYMBOLS <fs> TYPE any.
*                     > ```
 
   " local classes and types of the program
   CREATE OBJECT lo TYPE ('LCL_LOCAL').
*                ^^ reference scip-abap abap dynamic . ZDYN_REPORT/LO.
*                          ^^^^^^^^^ reference scip-abap abap dynamic . ZDYN_REPORT/LCL_LOCAL#
   CALL METHOD ('LCL_LOCAL')=>('HELLO').
*                ^^^^^^^^^ reference scip-abap abap dynamic . ZDYN_REPORT/LCL_LOCAL#
*                               ^^^^^ reference scip-abap abap dynamic . ZDYN_REPORT/LCL_LOCAL#HELLO().
   CREATE DATA lr TYPE ('TY_LOCAL-ID').
*              ^^ reference scip-abap abap dynamic . ZDYN_REPORT/LR.
*                        ^^^^^^^^ reference scip-abap abap dynamic . ZDYN_REPORT/TY_LOCAL#
*                                 ^^ reference scip-abap abap dynamic . ZDYN_REPORT/TY_LOCAL#ID.
   CREATE DATA lr TYPE REF TO ('\PROGRAM=ZDYN_REPORT\CLASS=LCL_LOCAL').
*              ^^ reference scip-abap abap dynamic . ZDYN_REPORT/LR.
*                                        ^^^^^^^^^^^ reference scip-abap abap dynamic . ZDYN_REPORT/
*                                                          ^^^^^^^^^ reference scip-abap abap dynamic . ZDYN_REPORT/LCL_LOCAL#
   ASSIGN ('GV_COUNTER') TO <fs>.
*           ^^^^^^^^^^ reference scip-abap abap dynamic . ZDYN_REPORT/GV_COUNTER.
*                           ^^^^ reference scip-abap abap dynamic . ZDYN_REPORT/`<FS>`.
 
   " forms of this and of other programs
   PERFORM ('SHOW').
*            ^^^^ reference scip-abap abap dynamic . ZDYN_REPORT/SHOW().
   PERFORM (gc_form).
*           ^^^^^^^ reference scip-abap abap dynamic . ZDYN_REPORT/GC_FORM.
*           ^^^^^^^ reference scip-abap abap dynamic . ZDYN_REPORT/SHOW().
   PERFORM show IN PROGRAM zdyn_report.
*          ^^^^ reference scip-abap abap dynamic . ZDYN_REPORT/SHOW().
*                          ^^^^^^^^^^^ reference scip-abap abap dynamic . ZDYN_REPORT/
   PERFORM (gv_form) IN PROGRAM saplzdyn_fg IF FOUND.
*           ^^^^^^^ reference scip-abap abap dynamic . ZDYN_REPORT/GV_FORM.
*           ^^^^^^^ reference scip-abap abap dynamic . SAPLZDYN_FG/FG_FORM().
*                               ^^^^^^^^^^^ reference scip-abap abap dynamic . SAPLZDYN_FG/
   PERFORM fg_form IN PROGRAM (gc_prog-group).
*          ^^^^^^^ reference scip-abap abap dynamic . SAPLZDYN_FG/FG_FORM().
*                              ^^^^^^^ reference scip-abap abap dynamic . ZDYN_REPORT/GC_PROG.
*                                      ^^^^^ reference scip-abap abap dynamic . ZDYN_REPORT/GC_PROG.GROUP.
*                                      ^^^^^ reference scip-abap abap dynamic . SAPLZDYN_FG/
   PERFORM fg_form(saplzdyn_fg).
*          ^^^^^^^ reference scip-abap abap dynamic . SAPLZDYN_FG/FG_FORM().
*                  ^^^^^^^^^^^ reference scip-abap abap dynamic . SAPLZDYN_FG/
   PERFORM ('FG_FORM') IN PROGRAM ('SAPLZDYN_FG').
*            ^^^^^^^ reference scip-abap abap dynamic . SAPLZDYN_FG/FG_FORM().
*                                   ^^^^^^^^^^^ reference scip-abap abap dynamic . SAPLZDYN_FG/
   PERFORM ext_form IN PROGRAM zext_prog IF FOUND.
*          ^^^^^^^^ reference scip-abap abap . . ZEXT_PROG/EXT_FORM().
*                              ^^^^^^^^^ reference scip-abap abap . . ZEXT_PROG/
   PERFORM (gv_name) IN PROGRAM (gv_name) IF FOUND.
*           ^^^^^^^ reference scip-abap abap dynamic . ZDYN_REPORT/GV_NAME.
*                                ^^^^^^^ reference scip-abap abap dynamic . ZDYN_REPORT/GV_NAME.
   SUBMIT (gc_prog-name) AND RETURN.
*          ^^^^^^^ reference scip-abap abap dynamic . ZDYN_REPORT/GC_PROG.
*                  ^^^^ reference scip-abap abap dynamic . ZDYN_REPORT/GC_PROG.NAME.
*                  ^^^^ reference scip-abap abap dynamic . ZDYN_REPORT/
   CALL FUNCTION 'Z_DYN_FM'.
*                 ^^^^^^^^ reference scip-abap abap dynamic . Z_DYN_FM().
 
   " assigned twice: not known
   gv_name = 'SHOW'.
*  ^^^^^^^ reference scip-abap abap dynamic . ZDYN_REPORT/GV_NAME.
   gv_name = 'FG_FORM'.
*  ^^^^^^^ reference scip-abap abap dynamic . ZDYN_REPORT/GV_NAME.
 
*⌄ enclosing_range_start scip-abap abap dynamic . ZDYN_REPORT/SHOW().
 FORM show.
*     ^^^^ definition scip-abap abap dynamic . ZDYN_REPORT/SHOW().
*          kind Function
*          display_name show
*          documentation
*          > ```abap
*          > FORM show.
*          > ```
 ENDFORM.
*       ⌃ enclosing_range_end scip-abap abap dynamic . ZDYN_REPORT/SHOW().
 
