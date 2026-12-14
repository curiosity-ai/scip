 CLASS zcl_ring DEFINITION PUBLIC INHERITING FROM zcl_base CREATE PUBLIC.
*      ^^^^^^^^ definition scip-abap abap basic . ZCL_RING#
*               kind Class
*               display_name zcl_ring
*               documentation
*               > ```abap
*               > CLASS zcl_ring DEFINITION PUBLIC INHERITING FROM zcl_base CREATE PUBLIC.
*               > ```
*               relationship scip-abap abap basic . ZCL_BASE# implementation reference
*                                                 ^^^^^^^^ reference scip-abap abap basic . ZCL_BASE#
   PUBLIC SECTION.
     METHODS describe REDEFINITION.
*            ^^^^^^^^ definition scip-abap abap basic . ZCL_RING#DESCRIBE().
*                     kind Method
*                     display_name describe
*                     documentation
*                     > ```abap
*                     > METHODS describe REDEFINITION.
*                     > ```
*                     relationship scip-abap abap basic . ZCL_BASE#DESCRIBE(). implementation reference
     METHODS width RETURNING VALUE(rv_width) TYPE f.
*            ^^^^^ definition scip-abap abap basic . ZCL_RING#WIDTH().
*                  kind Method
*                  display_name width
*                  documentation
*                  > ```abap
*                  > METHODS width RETURNING VALUE(rv_width) TYPE f.
*                  > ```
*                                  ^^^^^^^^ definition scip-abap abap basic . ZCL_RING#WIDTH().(RV_WIDTH)
*                                           kind Parameter
*                                           display_name rv_width
*                                           documentation
*                                           > ```abap
*                                           > METHODS width RETURNING VALUE(rv_width) TYPE f.
*                                           > ```
 ENDCLASS.
 
 CLASS zcl_ring IMPLEMENTATION.
*      ^^^^^^^^ reference scip-abap abap basic . ZCL_RING#
*  ⌄ enclosing_range_start scip-abap abap basic . ZCL_RING#DESCRIBE().
   METHOD describe.
*         ^^^^^^^^ definition scip-abap abap basic . ZCL_RING#DESCRIBE().
*                  kind Method
*                  display_name describe
*                  documentation
*                  > ```abap
*                  > METHODS describe REDEFINITION.
*                  > ```
*                  relationship scip-abap abap basic . ZCL_BASE#DESCRIBE(). implementation reference
     rv_text = |ring { width( ) }|.
*    ^^^^^^^ reference scip-abap abap basic . ZCL_BASE#DESCRIBE().(RV_TEXT)
*                      ^^^^^ reference scip-abap abap basic . ZCL_RING#WIDTH().
   ENDMETHOD.
*           ⌃ enclosing_range_end scip-abap abap basic . ZCL_RING#DESCRIBE().
 
*  ⌄ enclosing_range_start scip-abap abap basic . ZCL_RING#WIDTH().
   METHOD width.
*         ^^^^^ definition scip-abap abap basic . ZCL_RING#WIDTH().
*               kind Method
*               display_name width
*               documentation
*               > ```abap
*               > METHODS width RETURNING VALUE(rv_width) TYPE f.
*               > ```
     rv_width = c_pi.
*    ^^^^^^^^ reference scip-abap abap basic . ZCL_RING#WIDTH().(RV_WIDTH)
*               ^^^^ reference scip-abap abap basic . ZCL_BASE#C_PI.
   ENDMETHOD.
*           ⌃ enclosing_range_end scip-abap abap basic . ZCL_RING#WIDTH().
 ENDCLASS.
 
