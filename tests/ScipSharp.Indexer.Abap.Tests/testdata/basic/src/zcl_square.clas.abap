CLASS zcl_square DEFINITION PUBLIC CREATE PUBLIC.
  PUBLIC SECTION.
    INTERFACES zif_shape.
    ALIASES get_area FOR zif_shape~area.
    METHODS constructor IMPORTING iv_side TYPE f.
  PRIVATE SECTION.
    DATA mv_side TYPE f.
    METHODS side_squared RETURNING VALUE(rv_result) TYPE f.
ENDCLASS.

CLASS zcl_square IMPLEMENTATION.
  METHOD constructor.
    mv_side = iv_side.
  ENDMETHOD.

  METHOD zif_shape~area.
    rv_area = side_squared( ).
  ENDMETHOD.

  METHOD side_squared.
    rv_result = mv_side * mv_side.
  ENDMETHOD.
ENDCLASS.
