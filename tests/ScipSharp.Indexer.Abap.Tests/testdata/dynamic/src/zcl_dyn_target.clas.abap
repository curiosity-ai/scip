CLASS zcl_dyn_target DEFINITION PUBLIC INHERITING FROM zcl_dyn_base CREATE PUBLIC.
  PUBLIC SECTION.
    INTERFACES zif_dyn_api.
    TYPES: BEGIN OF ty_row,
             field TYPE i,
             BEGIN OF sub,
               x TYPE i,
             END OF sub,
           END OF ty_row.
    CONSTANTS gc_meth TYPE string VALUE 'MAKE'.
    METHODS run.
    CLASS-METHODS make.
    DATA mv_value TYPE i.
    CLASS-DATA gs_row TYPE ty_row.
ENDCLASS.

CLASS zcl_dyn_target IMPLEMENTATION.
  METHOD run.
    " a method of the class itself, by literal and by constant of the class
    CALL METHOD ('BASE_METH').
    CALL METHOD (gc_meth).
    CALL METHOD me->('ZIF_DYN_API~DO_IT').
  ENDMETHOD.

  METHOD make.
  ENDMETHOD.

  METHOD zif_dyn_api~do_it.
  ENDMETHOD.
ENDCLASS.
