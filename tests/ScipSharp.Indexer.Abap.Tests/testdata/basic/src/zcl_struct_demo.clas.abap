CLASS zcl_struct_demo DEFINITION PUBLIC CREATE PUBLIC.
  PUBLIC SECTION.
    TYPES: BEGIN OF ty_point,
             x TYPE i,
             y TYPE i,
           END OF ty_point.
    "! A row with a nested structure
    TYPES: BEGIN OF ty_row,
             "! The key
             id   TYPE i,
             name TYPE string,
             BEGIN OF pos,
               x TYPE i,
               y TYPE i,
             END OF pos,
           END OF ty_row.
    TYPES tt_rows TYPE STANDARD TABLE OF ty_row WITH DEFAULT KEY.
    TYPES BEGIN OF ty_ext.
    INCLUDE TYPE ty_point.
    TYPES label TYPE string.
    TYPES END OF ty_ext.
    DATA ms_last TYPE ty_row.
    DATA mt_rows TYPE tt_rows.
    METHODS run.
    METHODS first RETURNING VALUE(rs_row) TYPE ty_row.
ENDCLASS.

CLASS zcl_struct_demo IMPLEMENTATION.
  METHOD run.
    TYPES: BEGIN OF lty_local,
             flag TYPE abap_bool,
           END OF lty_local.
    DATA ls_local TYPE lty_local.
    DATA ls_row TYPE ty_row.
    DATA ls_ext TYPE ty_ext.
    DATA ls_db TYPE zshape_row.
    DATA lr_row TYPE REF TO ty_row.
    FIELD-SYMBOLS <ls_row> TYPE ty_row.

    ls_local-flag = abap_true.
    ls_row-id = 1.
    ls_row-pos-x = ls_row-pos-y.
    ls_ext-x = 1.
    ls_ext-label = `ext`.
    ls_db-name = `circle`.
    me->ms_last-name = ls_row-name.
    APPEND ls_row TO mt_rows.
    LOOP AT mt_rows INTO DATA(ls_loop) WHERE id > 0.
      ls_loop-name = ls_db-name.
    ENDLOOP.
    LOOP AT mt_rows ASSIGNING <ls_row>.
      <ls_row>-id = 2.
    ENDLOOP.
    READ TABLE mt_rows INTO ls_row WITH KEY id = 1.
    SORT mt_rows BY name id.
    DELETE mt_rows WHERE name IS INITIAL.
    MODIFY mt_rows FROM ls_row TRANSPORTING name WHERE id = 1.
    DELETE ADJACENT DUPLICATES FROM mt_rows COMPARING id.
    GET REFERENCE OF ls_row INTO lr_row.
    lr_row->name = `ref`.
    ls_row = VALUE #( id = 3 name = `v` pos = VALUE #( x = 1 ) ).
    mt_rows = VALUE #( ( id = 4 ) ( id = 5 name = `w` ) ).
    DATA(lv_name) = mt_rows[ id = 4 ]-name.
    ls_row = CORRESPONDING #( ls_ext MAPPING id = x EXCEPT name ).
    DATA(lv_first) = first( )-id.
    MOVE-CORRESPONDING ls_row TO ls_ext.
  ENDMETHOD.

  METHOD first.
    rs_row-id = lines( mt_rows ).
  ENDMETHOD.
ENDCLASS.
