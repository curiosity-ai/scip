 CLASS zcl_dt_handler_a DEFINITION PUBLIC CREATE PUBLIC.
*      ^^^^^^^^^^^^^^^^ definition scip-abap abap dynamic-tables . ZCL_DT_HANDLER_A#
*                       kind Class
*                       display_name zcl_dt_handler_a
*                       documentation
*                       > ```abap
*                       > CLASS zcl_dt_handler_a DEFINITION PUBLIC CREATE PUBLIC.
*                       > ```
*                       relationship scip-abap abap dynamic-tables . ZIF_DT_HANDLER# implementation reference
   PUBLIC SECTION.
     INTERFACES zif_dt_handler.
*               ^^^^^^^^^^^^^^ reference scip-abap abap dynamic-tables . ZIF_DT_HANDLER#
     CLASS-METHODS run.
*                  ^^^ definition scip-abap abap dynamic-tables . ZCL_DT_HANDLER_A#RUN().
*                      kind StaticMethod
*                      display_name run
*                      documentation
*                      > ```abap
*                      > CLASS-METHODS run.
*                      > ```
 ENDCLASS.
 
 CLASS zcl_dt_handler_a IMPLEMENTATION.
*      ^^^^^^^^^^^^^^^^ reference scip-abap abap dynamic-tables . ZCL_DT_HANDLER_A#
*  ⌄ enclosing_range_start scip-abap abap dynamic-tables . ZCL_DT_HANDLER_A#`ZIF_DT_HANDLER~HANDLE`().
   METHOD zif_dt_handler~handle.
*         ^^^^^^^^^^^^^^ reference scip-abap abap dynamic-tables . ZIF_DT_HANDLER#
*                        ^^^^^^ definition scip-abap abap dynamic-tables . ZCL_DT_HANDLER_A#`ZIF_DT_HANDLER~HANDLE`().
*                               kind Method
*                               display_name zif_dt_handler~handle
*                               relationship scip-abap abap dynamic-tables . ZIF_DT_HANDLER#HANDLE(). implementation reference
   ENDMETHOD.
*           ⌃ enclosing_range_end scip-abap abap dynamic-tables . ZCL_DT_HANDLER_A#`ZIF_DT_HANDLER~HANDLE`().
 
*  ⌄ enclosing_range_start scip-abap abap dynamic-tables . ZCL_DT_HANDLER_A#RUN().
   METHOD run.
*         ^^^ definition scip-abap abap dynamic-tables . ZCL_DT_HANDLER_A#RUN().
*             kind StaticMethod
*             display_name run
*             documentation
*             > ```abap
*             > CLASS-METHODS run.
*             > ```
   ENDMETHOD.
*           ⌃ enclosing_range_end scip-abap abap dynamic-tables . ZCL_DT_HANDLER_A#RUN().
 ENDCLASS.
 
