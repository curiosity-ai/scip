 CLASS zcl_dyn_base DEFINITION PUBLIC CREATE PUBLIC.
*      ^^^^^^^^^^^^ definition scip-abap abap dynamic . ZCL_DYN_BASE#
*                   kind Class
*                   display_name zcl_dyn_base
*                   documentation
*                   > ```abap
*                   > CLASS zcl_dyn_base DEFINITION PUBLIC CREATE PUBLIC.
*                   > ```
   PUBLIC SECTION.
     METHODS base_meth.
*            ^^^^^^^^^ definition scip-abap abap dynamic . ZCL_DYN_BASE#BASE_METH().
*                      kind Method
*                      display_name base_meth
*                      documentation
*                      > ```abap
*                      > METHODS base_meth.
*                      > ```
     CLASS-DATA gv_base TYPE i.
*               ^^^^^^^ definition scip-abap abap dynamic . ZCL_DYN_BASE#GV_BASE.
*                       kind StaticField
*                       display_name gv_base
*                       documentation
*                       > ```abap
*                       > CLASS-DATA gv_base TYPE i.
*                       > ```
 ENDCLASS.
 
 CLASS zcl_dyn_base IMPLEMENTATION.
*      ^^^^^^^^^^^^ reference scip-abap abap dynamic . ZCL_DYN_BASE#
*  ⌄ enclosing_range_start scip-abap abap dynamic . ZCL_DYN_BASE#BASE_METH().
   METHOD base_meth.
*         ^^^^^^^^^ definition scip-abap abap dynamic . ZCL_DYN_BASE#BASE_METH().
*                   kind Method
*                   display_name base_meth
*                   documentation
*                   > ```abap
*                   > METHODS base_meth.
*                   > ```
   ENDMETHOD.
*           ⌃ enclosing_range_end scip-abap abap dynamic . ZCL_DYN_BASE#BASE_METH().
 ENDCLASS.
 
