CLASS zcl_ring DEFINITION PUBLIC INHERITING FROM zcl_base CREATE PUBLIC.
  PUBLIC SECTION.
    METHODS describe REDEFINITION.
    METHODS width RETURNING VALUE(rv_width) TYPE f.
ENDCLASS.

CLASS zcl_ring IMPLEMENTATION.
  METHOD describe.
    rv_text = |ring { width( ) }|.
  ENDMETHOD.

  METHOD width.
    rv_width = c_pi.
  ENDMETHOD.
ENDCLASS.
