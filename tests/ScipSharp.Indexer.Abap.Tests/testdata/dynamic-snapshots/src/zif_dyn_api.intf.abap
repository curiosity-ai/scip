 INTERFACE zif_dyn_api PUBLIC.
*          ^^^^^^^^^^^ definition scip-abap abap dynamic . ZIF_DYN_API#
*                      kind Interface
*                      display_name zif_dyn_api
*                      documentation
*                      > ```abap
*                      > INTERFACE zif_dyn_api PUBLIC.
*                      > ```
   CONSTANTS c_class TYPE string VALUE 'ZCL_DYN_TARGET'.
*            ^^^^^^^ definition scip-abap abap dynamic . ZIF_DYN_API#C_CLASS.
*                    kind Constant
*                    display_name c_class
*                    documentation
*                    > ```abap
*                    > CONSTANTS c_class TYPE string VALUE 'ZCL_DYN_TARGET'.
*                    > ```
   CONSTANTS: BEGIN OF c_names,
*                      ^^^^^^^ definition scip-abap abap dynamic . ZIF_DYN_API#C_NAMES.
*                              kind Constant
*                              display_name c_names
*                              documentation
*                              > ```abap
*                              > CONSTANTS BEGIN OF c_names,
*                              > ```
                method TYPE string VALUE 'MAKE',
*               ^^^^^^ definition scip-abap abap dynamic . ZIF_DYN_API#C_NAMES.METHOD.
*                      kind Constant
*                      display_name method
*                      documentation
*                      > ```abap
*                      > CONSTANTS method TYPE string VALUE 'MAKE',
*                      > ```
                table  TYPE string VALUE 'ZDYN_TABLE',
*               ^^^^^ definition scip-abap abap dynamic . ZIF_DYN_API#C_NAMES.TABLE.
*                     kind Constant
*                     display_name table
*                     documentation
*                     > ```abap
*                     > CONSTANTS table TYPE string VALUE 'ZDYN_TABLE',
*                     > ```
              END OF c_names.
   TYPES ty_id TYPE i.
*        ^^^^^ definition scip-abap abap dynamic . ZIF_DYN_API#TY_ID#
*              kind Type
*              display_name ty_id
*              documentation
*              > ```abap
*              > TYPES ty_id TYPE i.
*              > ```
   METHODS do_it.
*          ^^^^^ definition scip-abap abap dynamic . ZIF_DYN_API#DO_IT().
*                kind Method
*                display_name do_it
*                documentation
*                > ```abap
*                > METHODS do_it.
*                > ```
 ENDINTERFACE.
 
