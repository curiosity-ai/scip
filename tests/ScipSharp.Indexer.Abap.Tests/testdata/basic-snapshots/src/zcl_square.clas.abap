 CLASS zcl_square DEFINITION PUBLIC CREATE PUBLIC.
*      ^^^^^^^^^^ definition scip-abap abap basic . ZCL_SQUARE#
*                 kind Class
*                 display_name zcl_square
*                 documentation
*                 > ```abap
*                 > CLASS zcl_square DEFINITION PUBLIC CREATE PUBLIC.
*                 > ```
*                 relationship scip-abap abap basic . ZIF_SHAPE# implementation reference
   PUBLIC SECTION.
     INTERFACES zif_shape.
*               ^^^^^^^^^ reference scip-abap abap basic . ZIF_SHAPE#
     ALIASES get_area FOR zif_shape~area.
*            ^^^^^^^^ definition scip-abap abap basic . ZCL_SQUARE#GET_AREA.
*                     kind Method
*                     display_name get_area
*                     documentation
*                     > ```abap
*                     > ALIASES get_area FOR zif_shape~area.
*                     > ```
*                     relationship scip-abap abap basic . ZCL_SQUARE#`ZIF_SHAPE~AREA`(). reference
*                         ^^^^^^^^^ reference scip-abap abap basic . ZIF_SHAPE#
     METHODS constructor IMPORTING iv_side TYPE f.
*            ^^^^^^^^^^^ definition scip-abap abap basic . ZCL_SQUARE#CONSTRUCTOR().
*                        kind Constructor
*                        display_name constructor
*                        documentation
*                        > ```abap
*                        > METHODS constructor IMPORTING iv_side TYPE f.
*                        > ```
*                                  ^^^^^^^ definition scip-abap abap basic . ZCL_SQUARE#CONSTRUCTOR().(IV_SIDE)
*                                          kind Parameter
*                                          display_name iv_side
*                                          documentation
*                                          > ```abap
*                                          > METHODS constructor IMPORTING iv_side TYPE f.
*                                          > ```
   PRIVATE SECTION.
     DATA mv_side TYPE f.
*         ^^^^^^^ definition scip-abap abap basic . ZCL_SQUARE#MV_SIDE.
*                 kind Field
*                 display_name mv_side
*                 documentation
*                 > ```abap
*                 > DATA mv_side TYPE f.
*                 > ```
     METHODS side_squared RETURNING VALUE(rv_result) TYPE f.
*            ^^^^^^^^^^^^ definition scip-abap abap basic . ZCL_SQUARE#SIDE_SQUARED().
*                         kind Method
*                         display_name side_squared
*                         documentation
*                         > ```abap
*                         > METHODS side_squared RETURNING VALUE(rv_result) TYPE f.
*                         > ```
*                                         ^^^^^^^^^ definition scip-abap abap basic . ZCL_SQUARE#SIDE_SQUARED().(RV_RESULT)
*                                                   kind Parameter
*                                                   display_name rv_result
*                                                   documentation
*                                                   > ```abap
*                                                   > METHODS side_squared RETURNING VALUE(rv_result) TYPE f.
*                                                   > ```
 ENDCLASS.
 
 CLASS zcl_square IMPLEMENTATION.
*      ^^^^^^^^^^ reference scip-abap abap basic . ZCL_SQUARE#
*  ⌄ enclosing_range_start scip-abap abap basic . ZCL_SQUARE#CONSTRUCTOR().
   METHOD constructor.
*         ^^^^^^^^^^^ definition scip-abap abap basic . ZCL_SQUARE#CONSTRUCTOR().
*                     kind Constructor
*                     display_name constructor
*                     documentation
*                     > ```abap
*                     > METHODS constructor IMPORTING iv_side TYPE f.
*                     > ```
     mv_side = iv_side.
*    ^^^^^^^ reference scip-abap abap basic . ZCL_SQUARE#MV_SIDE.
*              ^^^^^^^ reference scip-abap abap basic . ZCL_SQUARE#CONSTRUCTOR().(IV_SIDE)
   ENDMETHOD.
*           ⌃ enclosing_range_end scip-abap abap basic . ZCL_SQUARE#CONSTRUCTOR().
 
*  ⌄ enclosing_range_start scip-abap abap basic . ZCL_SQUARE#`ZIF_SHAPE~AREA`().
   METHOD zif_shape~area.
*         ^^^^^^^^^ reference scip-abap abap basic . ZIF_SHAPE#
*                   ^^^^ definition scip-abap abap basic . ZCL_SQUARE#`ZIF_SHAPE~AREA`().
*                        kind Method
*                        display_name zif_shape~area
*                        relationship scip-abap abap basic . ZIF_SHAPE#AREA(). implementation reference
     rv_area = side_squared( ).
*    ^^^^^^^ reference scip-abap abap basic . ZIF_SHAPE#AREA().(RV_AREA)
*              ^^^^^^^^^^^^ reference scip-abap abap basic . ZCL_SQUARE#SIDE_SQUARED().
   ENDMETHOD.
*           ⌃ enclosing_range_end scip-abap abap basic . ZCL_SQUARE#`ZIF_SHAPE~AREA`().
 
*  ⌄ enclosing_range_start scip-abap abap basic . ZCL_SQUARE#SIDE_SQUARED().
   METHOD side_squared.
*         ^^^^^^^^^^^^ definition scip-abap abap basic . ZCL_SQUARE#SIDE_SQUARED().
*                      kind Method
*                      display_name side_squared
*                      documentation
*                      > ```abap
*                      > METHODS side_squared RETURNING VALUE(rv_result) TYPE f.
*                      > ```
     rv_result = mv_side * mv_side.
*    ^^^^^^^^^ reference scip-abap abap basic . ZCL_SQUARE#SIDE_SQUARED().(RV_RESULT)
*                ^^^^^^^ reference scip-abap abap basic . ZCL_SQUARE#MV_SIDE.
*                          ^^^^^^^ reference scip-abap abap basic . ZCL_SQUARE#MV_SIDE.
   ENDMETHOD.
*           ⌃ enclosing_range_end scip-abap abap basic . ZCL_SQUARE#SIDE_SQUARED().
 ENDCLASS.
 
