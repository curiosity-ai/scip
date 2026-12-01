"! Dispatches events through the table ZDISPATCH: the names in its rows drive dynamic calls.
CLASS zcl_dt_dispatcher DEFINITION PUBLIC CREATE PUBLIC.
  PUBLIC SECTION.
    TYPES: BEGIN OF ty_fm,
             fm TYPE c LENGTH 30,
           END OF ty_fm.
    METHODS single_field.
    METHODS into_list.
    METHODS single_star.
    METHODS corresponding.
    METHODS table_rows.
    METHODS copied.
    METHODS from_cds.
    METHODS joined.
    METHODS two_sources IMPORTING iv_flag TYPE abap_bool.
    METHODS without_contents.
    METHODS external_table.
    METHODS from_bc_set.
    METHODS old_syntax.
    " negative cases
    METHODS parameter IMPORTING iv_class TYPE string.
    METHODS concatenated.
    METHODS reassigned.
    METHODS attribute.
    METHODS written_through_alias.
    METHODS any_event IMPORTING iv_event TYPE string.
  PRIVATE SECTION.
    DATA mv_class TYPE string.
ENDCLASS.

CLASS zcl_dt_dispatcher IMPLEMENTATION.
  METHOD single_field.
    DATA lo TYPE REF TO zif_dt_handler.
    SELECT SINGLE handler_class FROM zdispatch WHERE event = 'ORDER' INTO @DATA(lv_class).
    CREATE OBJECT lo TYPE (lv_class).
  ENDMETHOD.

  METHOD into_list.
    DATA lv_class TYPE string.
    DATA lv_method TYPE string.
    SELECT SINGLE handler_class, method_name FROM zdispatch WHERE event = 'PRINT' INTO (@lv_class, @lv_method).
    CALL METHOD (lv_class)=>(lv_method).
  ENDMETHOD.

  METHOD single_star.
    SELECT SINGLE * FROM zdispatch WHERE event = 'ORDER' INTO @DATA(ls_row).
    SUBMIT (ls_row-program) AND RETURN.
    PERFORM (ls_row-form_name) IN PROGRAM (ls_row-program) IF FOUND.
    SELECT COUNT(*) FROM (ls_row-table_name).
  ENDMETHOD.

  METHOD corresponding.
    DATA ls_fm TYPE ty_fm.
    SELECT SINGLE function_name AS fm FROM zdispatch WHERE event = 'ORDER' INTO CORRESPONDING FIELDS OF @ls_fm.
    CALL FUNCTION ls_fm-fm.
  ENDMETHOD.

  METHOD table_rows.
    DATA lo TYPE REF TO zif_dt_handler.
    DATA ls_read TYPE zdispatch.
    SELECT * FROM zdispatch INTO TABLE @DATA(lt_rows).
    LOOP AT lt_rows INTO DATA(ls_loop).
      CREATE OBJECT lo TYPE (ls_loop-handler_class).
    ENDLOOP.
    LOOP AT lt_rows ASSIGNING FIELD-SYMBOL(<ls_row>).
      CALL FUNCTION <ls_row>-function_name.
    ENDLOOP.
    LOOP AT lt_rows REFERENCE INTO DATA(lr_row).
      SUBMIT (lr_row->program) AND RETURN.
    ENDLOOP.
    READ TABLE lt_rows INTO ls_read INDEX 1.
    CREATE OBJECT lo TYPE (ls_read-handler_class).
    CREATE OBJECT lo TYPE (lt_rows[ 1 ]-handler_class).
    DATA(lv_optional) = VALUE #( lt_rows[ event = 'PRINT' ]-handler_class OPTIONAL ).
    CREATE OBJECT lo TYPE (lv_optional).
  ENDMETHOD.

  METHOD copied.
    DATA lo TYPE REF TO zif_dt_handler.
    DATA lv_class TYPE string.
    SELECT SINGLE * FROM zdispatch WHERE event = 'PRINT' INTO @DATA(ls_row).
    lv_class = ls_row-handler_class.
    CREATE OBJECT lo TYPE (lv_class).
  ENDMETHOD.

  METHOD from_cds.
    DATA lo TYPE REF TO zif_dt_handler.
    SELECT SINGLE handlerclass FROM zi_dt_dispatch WHERE event = 'ORDER' INTO @DATA(lv_class).
    CREATE OBJECT lo TYPE (lv_class).
  ENDMETHOD.

  METHOD joined.
    DATA lo TYPE REF TO zif_dt_handler.
    SELECT d~handler_class AS handler, c~class_name AS fallback
      FROM zdispatch AS d INNER JOIN zdispatch_cfg AS c ON d~event = c~id
      INTO TABLE @DATA(lt_joined).
    LOOP AT lt_joined INTO DATA(ls_joined).
      CREATE OBJECT lo TYPE (ls_joined-handler).
      CREATE OBJECT lo TYPE (ls_joined-fallback).
    ENDLOOP.
  ENDMETHOD.

  METHOD two_sources.
    DATA lo TYPE REF TO zif_dt_handler.
    DATA lv_class TYPE string.
    IF iv_flag = abap_true.
      SELECT SINGLE handler_class FROM zdispatch WHERE event = 'ORDER' INTO @lv_class.
    ELSE.
      SELECT SINGLE target_class FROM zdt_route WHERE route = 'MAIL' INTO @lv_class.
    ENDIF.
    CREATE OBJECT lo TYPE (lv_class).
  ENDMETHOD.

  METHOD without_contents.
    DATA lo TYPE REF TO zif_dt_handler.
    SELECT SINGLE class_name FROM zdispatch_cfg INTO @DATA(lv_class).
    CREATE OBJECT lo TYPE (lv_class).
  ENDMETHOD.

  METHOD external_table.
    DATA lo TYPE REF TO zif_dt_handler.
    SELECT SINGLE mtext FROM t000 WHERE mandt = '000' INTO @DATA(lv_class).
    CREATE OBJECT lo TYPE (lv_class).
  ENDMETHOD.

  METHOD from_bc_set.
    DATA lo TYPE REF TO zif_dt_handler.
    SELECT SINGLE target_class FROM zdt_route WHERE route = 'MAIL' INTO @DATA(lv_class).
    CREATE OBJECT lo TYPE (lv_class).
  ENDMETHOD.

  METHOD old_syntax.
    DATA lv_program TYPE c LENGTH 30.
    SELECT SINGLE program INTO lv_program FROM zdispatch WHERE event = 'ORDER'.
    SUBMIT (lv_program) AND RETURN.
  ENDMETHOD.

  METHOD parameter.
    DATA lo TYPE REF TO zif_dt_handler.
    CREATE OBJECT lo TYPE (iv_class).
  ENDMETHOD.

  METHOD concatenated.
    DATA lo TYPE REF TO zif_dt_handler.
    DATA lv_class TYPE string.
    SELECT SINGLE handler_class FROM zdispatch WHERE event = 'ORDER' INTO @lv_class.
    CONCATENATE lv_class '_X' INTO lv_class.
    CREATE OBJECT lo TYPE (lv_class).
  ENDMETHOD.

  METHOD reassigned.
    DATA lo TYPE REF TO zif_dt_handler.
    DATA lv_class TYPE string.
    SELECT SINGLE handler_class FROM zdispatch WHERE event = 'ORDER' INTO @lv_class.
    lv_class = 'ZCL_DT_HANDLER_B'.
    CREATE OBJECT lo TYPE (lv_class).
  ENDMETHOD.

  METHOD attribute.
    DATA lo TYPE REF TO zif_dt_handler.
    SELECT SINGLE handler_class FROM zdispatch WHERE event = 'ORDER' INTO @mv_class.
    CREATE OBJECT lo TYPE (mv_class).
  ENDMETHOD.

  METHOD written_through_alias.
    DATA lo TYPE REF TO zif_dt_handler.
    SELECT * FROM zdispatch INTO TABLE @DATA(lt_rows).
    LOOP AT lt_rows ASSIGNING FIELD-SYMBOL(<ls_row>).
      <ls_row>-handler_class = 'ZCL_DT_HANDLER_B'.
    ENDLOOP.
    LOOP AT lt_rows INTO DATA(ls_row).
      CREATE OBJECT lo TYPE (ls_row-handler_class).
    ENDLOOP.
  ENDMETHOD.

  METHOD any_event.
    DATA lo TYPE REF TO zif_dt_handler.
    SELECT SINGLE handler_class FROM zdispatch WHERE event = @iv_event INTO @DATA(lv_class).
    CREATE OBJECT lo TYPE (lv_class).
  ENDMETHOD.
ENDCLASS.
