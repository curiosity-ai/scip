CLASS zcl_shape_user DEFINITION PUBLIC CREATE PUBLIC.
  PUBLIC SECTION.
    METHODS total IMPORTING io_shape TYPE REF TO zif_shape RETURNING VALUE(rv_total) TYPE f.
    METHODS square_area IMPORTING io_square TYPE REF TO zcl_square RETURNING VALUE(rv_area) TYPE f.
ENDCLASS.

CLASS zcl_shape_user IMPLEMENTATION.
  METHOD total.
    rv_total = io_shape->area( ).
  ENDMETHOD.

  METHOD square_area.
    rv_area = io_square->get_area( ).
  ENDMETHOD.
ENDCLASS.
