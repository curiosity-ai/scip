 CLASS zcl_dyn_target DEFINITION PUBLIC INHERITING FROM zcl_dyn_base CREATE PUBLIC.
*      ^^^^^^^^^^^^^^ definition scip-abap abap dynamic . ZCL_DYN_TARGET#
*                     kind Class
*                     display_name zcl_dyn_target
*                     documentation
*                     > ```abap
*                     > CLASS zcl_dyn_target DEFINITION PUBLIC INHERITING FROM zcl_dyn_base CREATE PUBLIC.
*                     > ```
*                     relationship scip-abap abap dynamic . ZCL_DYN_BASE# implementation reference
*                     relationship scip-abap abap dynamic . ZIF_DYN_API# implementation reference
*                                                       ^^^^^^^^^^^^ reference scip-abap abap dynamic . ZCL_DYN_BASE#
   PUBLIC SECTION.
     INTERFACES zif_dyn_api.
*               ^^^^^^^^^^^ reference scip-abap abap dynamic . ZIF_DYN_API#
     TYPES: BEGIN OF ty_row,
*                    ^^^^^^ definition scip-abap abap dynamic . ZCL_DYN_TARGET#TY_ROW#
*                           kind Type
*                           display_name ty_row
*                           documentation
*                           > ```abap
*                           > TYPES BEGIN OF ty_row,
*                           > ```
              field TYPE i,
*             ^^^^^ definition scip-abap abap dynamic . ZCL_DYN_TARGET#TY_ROW#FIELD.
*                   kind Field
*                   display_name field
*                   documentation
*                   > ```abap
*                   > TYPES field TYPE i,
*                   > ```
              BEGIN OF sub,
*                      ^^^ definition scip-abap abap dynamic . ZCL_DYN_TARGET#TY_ROW#SUB.
*                          kind Field
*                          display_name sub
*                          documentation
*                          > ```abap
*                          > TYPES BEGIN OF sub,
*                          > ```
                x TYPE i,
*               ^ definition scip-abap abap dynamic . ZCL_DYN_TARGET#TY_ROW#SUB.X.
*                 kind Field
*                 display_name x
*                 documentation
*                 > ```abap
*                 > TYPES x TYPE i,
*                 > ```
              END OF sub,
            END OF ty_row.
     CONSTANTS gc_meth TYPE string VALUE 'MAKE'.
*              ^^^^^^^ definition scip-abap abap dynamic . ZCL_DYN_TARGET#GC_METH.
*                      kind Constant
*                      display_name gc_meth
*                      documentation
*                      > ```abap
*                      > CONSTANTS gc_meth TYPE string VALUE 'MAKE'.
*                      > ```
     METHODS run.
*            ^^^ definition scip-abap abap dynamic . ZCL_DYN_TARGET#RUN().
*                kind Method
*                display_name run
*                documentation
*                > ```abap
*                > METHODS run.
*                > ```
     CLASS-METHODS make.
*                  ^^^^ definition scip-abap abap dynamic . ZCL_DYN_TARGET#MAKE().
*                       kind StaticMethod
*                       display_name make
*                       documentation
*                       > ```abap
*                       > CLASS-METHODS make.
*                       > ```
     DATA mv_value TYPE i.
*         ^^^^^^^^ definition scip-abap abap dynamic . ZCL_DYN_TARGET#MV_VALUE.
*                  kind Field
*                  display_name mv_value
*                  documentation
*                  > ```abap
*                  > DATA mv_value TYPE i.
*                  > ```
     CLASS-DATA gs_row TYPE ty_row.
*               ^^^^^^ definition scip-abap abap dynamic . ZCL_DYN_TARGET#GS_ROW.
*                      kind StaticField
*                      display_name gs_row
*                      documentation
*                      > ```abap
*                      > CLASS-DATA gs_row TYPE ty_row.
*                      > ```
*                           ^^^^^^ reference scip-abap abap dynamic . ZCL_DYN_TARGET#TY_ROW#
 ENDCLASS.
 
 CLASS zcl_dyn_target IMPLEMENTATION.
*      ^^^^^^^^^^^^^^ reference scip-abap abap dynamic . ZCL_DYN_TARGET#
*  ⌄ enclosing_range_start scip-abap abap dynamic . ZCL_DYN_TARGET#RUN().
   METHOD run.
*         ^^^ definition scip-abap abap dynamic . ZCL_DYN_TARGET#RUN().
*             kind Method
*             display_name run
*             documentation
*             > ```abap
*             > METHODS run.
*             > ```
     " a method of the class itself, by literal and by constant of the class
     CALL METHOD ('BASE_METH').
*                  ^^^^^^^^^ reference scip-abap abap dynamic . ZCL_DYN_BASE#BASE_METH().
     CALL METHOD (gc_meth).
*                 ^^^^^^^ reference scip-abap abap dynamic . ZCL_DYN_TARGET#GC_METH.
*                 ^^^^^^^ reference scip-abap abap dynamic . ZCL_DYN_TARGET#MAKE().
     CALL METHOD me->('ZIF_DYN_API~DO_IT').
*                      ^^^^^^^^^^^ reference scip-abap abap dynamic . ZIF_DYN_API#
*                                  ^^^^^ reference scip-abap abap dynamic . ZIF_DYN_API#DO_IT().
   ENDMETHOD.
*           ⌃ enclosing_range_end scip-abap abap dynamic . ZCL_DYN_TARGET#RUN().
 
*  ⌄ enclosing_range_start scip-abap abap dynamic . ZCL_DYN_TARGET#MAKE().
   METHOD make.
*         ^^^^ definition scip-abap abap dynamic . ZCL_DYN_TARGET#MAKE().
*              kind StaticMethod
*              display_name make
*              documentation
*              > ```abap
*              > CLASS-METHODS make.
*              > ```
   ENDMETHOD.
*           ⌃ enclosing_range_end scip-abap abap dynamic . ZCL_DYN_TARGET#MAKE().
 
*  ⌄ enclosing_range_start scip-abap abap dynamic . ZCL_DYN_TARGET#`ZIF_DYN_API~DO_IT`().
   METHOD zif_dyn_api~do_it.
*         ^^^^^^^^^^^ reference scip-abap abap dynamic . ZIF_DYN_API#
*                     ^^^^^ definition scip-abap abap dynamic . ZCL_DYN_TARGET#`ZIF_DYN_API~DO_IT`().
*                           kind Method
*                           display_name zif_dyn_api~do_it
*                           relationship scip-abap abap dynamic . ZIF_DYN_API#DO_IT(). implementation reference
   ENDMETHOD.
*           ⌃ enclosing_range_end scip-abap abap dynamic . ZCL_DYN_TARGET#`ZIF_DYN_API~DO_IT`().
 ENDCLASS.
 
