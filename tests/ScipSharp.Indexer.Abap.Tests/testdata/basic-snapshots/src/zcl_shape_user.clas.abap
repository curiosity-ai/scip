 CLASS zcl_shape_user DEFINITION PUBLIC CREATE PUBLIC.
*      ^^^^^^^^^^^^^^ definition scip-abap abap basic . ZCL_SHAPE_USER#
*                     kind Class
*                     display_name zcl_shape_user
*                     documentation
*                     > ```abap
*                     > CLASS zcl_shape_user DEFINITION PUBLIC CREATE PUBLIC.
*                     > ```
   PUBLIC SECTION.
     METHODS total IMPORTING io_shape TYPE REF TO zif_shape RETURNING VALUE(rv_total) TYPE f.
*            ^^^^^ definition scip-abap abap basic . ZCL_SHAPE_USER#TOTAL().
*                  kind Method
*                  display_name total
*                  documentation
*                  > ```abap
*                  > METHODS total IMPORTING io_shape TYPE REF TO zif_shape RETURNING VALUE(rv_total) TYPE f.
*                  > ```
*                            ^^^^^^^^ definition scip-abap abap basic . ZCL_SHAPE_USER#TOTAL().(IO_SHAPE)
*                                     kind Parameter
*                                     display_name io_shape
*                                     documentation
*                                     > ```abap
*                                     > METHODS total IMPORTING io_shape TYPE REF TO zif_shape RETURNING VALUE(rv_total) TYPE f.
*                                     > ```
*                                                 ^^^^^^^^^ reference scip-abap abap basic . ZIF_SHAPE#
*                                                                           ^^^^^^^^ definition scip-abap abap basic . ZCL_SHAPE_USER#TOTAL().(RV_TOTAL)
*                                                                                    kind Parameter
*                                                                                    display_name rv_total
*                                                                                    documentation
*                                                                                    > ```abap
*                                                                                    > METHODS total IMPORTING io_shape TYPE REF TO zif_shape RETURNING VALUE(rv_total) TYPE f.
*                                                                                    > ```
     METHODS square_area IMPORTING io_square TYPE REF TO zcl_square RETURNING VALUE(rv_area) TYPE f.
*            ^^^^^^^^^^^ definition scip-abap abap basic . ZCL_SHAPE_USER#SQUARE_AREA().
*                        kind Method
*                        display_name square_area
*                        documentation
*                        > ```abap
*                        > METHODS square_area IMPORTING io_square TYPE REF TO zcl_square RETURNING VALUE(rv_area) TYPE f.
*                        > ```
*                                  ^^^^^^^^^ definition scip-abap abap basic . ZCL_SHAPE_USER#SQUARE_AREA().(IO_SQUARE)
*                                            kind Parameter
*                                            display_name io_square
*                                            documentation
*                                            > ```abap
*                                            > METHODS square_area IMPORTING io_square TYPE REF TO zcl_square RETURNING VALUE(rv_area) TYPE f.
*                                            > ```
*                                                        ^^^^^^^^^^ reference scip-abap abap basic . ZCL_SQUARE#
*                                                                                   ^^^^^^^ definition scip-abap abap basic . ZCL_SHAPE_USER#SQUARE_AREA().(RV_AREA)
*                                                                                           kind Parameter
*                                                                                           display_name rv_area
*                                                                                           documentation
*                                                                                           > ```abap
*                                                                                           > METHODS square_area IMPORTING io_square TYPE REF TO zcl_square RETURNING VALUE(rv_area) TYPE f.
*                                                                                           > ```
 ENDCLASS.
 
 CLASS zcl_shape_user IMPLEMENTATION.
*      ^^^^^^^^^^^^^^ reference scip-abap abap basic . ZCL_SHAPE_USER#
*  ⌄ enclosing_range_start scip-abap abap basic . ZCL_SHAPE_USER#TOTAL().
   METHOD total.
*         ^^^^^ definition scip-abap abap basic . ZCL_SHAPE_USER#TOTAL().
*               kind Method
*               display_name total
*               documentation
*               > ```abap
*               > METHODS total IMPORTING io_shape TYPE REF TO zif_shape RETURNING VALUE(rv_total) TYPE f.
*               > ```
     rv_total = io_shape->area( ).
*    ^^^^^^^^ reference scip-abap abap basic . ZCL_SHAPE_USER#TOTAL().(RV_TOTAL)
*               ^^^^^^^^ reference scip-abap abap basic . ZCL_SHAPE_USER#TOTAL().(IO_SHAPE)
*                         ^^^^ reference scip-abap abap basic . ZIF_SHAPE#AREA().
   ENDMETHOD.
*           ⌃ enclosing_range_end scip-abap abap basic . ZCL_SHAPE_USER#TOTAL().
 
*  ⌄ enclosing_range_start scip-abap abap basic . ZCL_SHAPE_USER#SQUARE_AREA().
   METHOD square_area.
*         ^^^^^^^^^^^ definition scip-abap abap basic . ZCL_SHAPE_USER#SQUARE_AREA().
*                     kind Method
*                     display_name square_area
*                     documentation
*                     > ```abap
*                     > METHODS square_area IMPORTING io_square TYPE REF TO zcl_square RETURNING VALUE(rv_area) TYPE f.
*                     > ```
     rv_area = io_square->get_area( ).
*    ^^^^^^^ reference scip-abap abap basic . ZCL_SHAPE_USER#SQUARE_AREA().(RV_AREA)
*              ^^^^^^^^^ reference scip-abap abap basic . ZCL_SHAPE_USER#SQUARE_AREA().(IO_SQUARE)
*                         ^^^^^^^^ reference scip-abap abap basic . ZIF_SHAPE#AREA().
   ENDMETHOD.
*           ⌃ enclosing_range_end scip-abap abap basic . ZCL_SHAPE_USER#SQUARE_AREA().
 ENDCLASS.
 
