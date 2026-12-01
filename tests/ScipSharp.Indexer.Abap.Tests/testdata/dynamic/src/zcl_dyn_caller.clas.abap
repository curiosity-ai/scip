CLASS zcl_dyn_caller DEFINITION PUBLIC CREATE PUBLIC.
  PUBLIC SECTION.
    METHODS run.
    METHODS negatives.
  PRIVATE SECTION.
    METHODS change CHANGING cv_name TYPE string.
ENDCLASS.

CLASS zcl_dyn_caller IMPLEMENTATION.
  METHOD run.
    CONSTANTS lc_class TYPE string VALUE 'ZCL_DYN_TARGET'.
    DATA lo TYPE REF TO object.
    DATA lo_target TYPE REF TO zcl_dyn_target.
    DATA lo_api TYPE REF TO zif_dyn_api.
    DATA lr TYPE REF TO data.
    DATA ls_row TYPE zcl_dyn_target=>ty_row.
    DATA ls_db TYPE zdyn_table.
    DATA lv_field TYPE i.
    FIELD-SYMBOLS <fs> TYPE any.
    DATA(lv_meth) = 'RUN'.
    DATA lv_attr TYPE string VALUE 'MV_VALUE'.
    DATA lv_type TYPE string.
    lv_type = `ZCL_DYN_TARGET=>TY_ROW`.

    " classes
    CREATE OBJECT lo TYPE ('ZCL_DYN_TARGET').
    CREATE OBJECT lo TYPE (lc_class).
    CREATE OBJECT lo TYPE (zif_dyn_api=>c_class).
    CREATE OBJECT lo TYPE ('\CLASS=ZCL_DYN_TARGET').
    CREATE OBJECT lo_target.

    " methods
    CALL METHOD ('ZCL_DYN_TARGET')=>('MAKE').
    CALL METHOD (lc_class)=>(zif_dyn_api=>c_names-method).
    CALL METHOD zcl_dyn_target=>('make').
    CALL METHOD lo_target->(lv_meth).
    CALL METHOD lo_target->('BASE_METH').
    CALL METHOD lo_target->('ZIF_DYN_API~DO_IT').
    CALL METHOD lo_api->('DO_IT').
    CALL METHOD ('ZCL_DYN_TARGET')=>make.
    CALL METHOD ('CL_GUI_FRONTEND_SERVICES')=>('FILE_OPEN_DIALOG').

    " types
    CREATE DATA lr TYPE ('ZCL_DYN_TARGET=>TY_ROW').
    CREATE DATA lr TYPE (lv_type).
    CREATE DATA lr TYPE TABLE OF ('ZDYN_TABLE').
    CREATE DATA lr TYPE REF TO ('ZCL_DYN_TARGET').
    CREATE DATA lr TYPE (' zdyn_table-field1 ').
    CREATE DATA lr TYPE ('\TYPE=ZDYN_TABLE').
    CREATE DATA lr TYPE ('ZIF_DYN_API=>TY_ID').
    CREATE DATA lr TYPE ('ZCL_DYN_TARGET=>TY_ROW-SUB-X').
    CREATE DATA lr TYPE ('BAPIRET2').
    CREATE DATA lr LIKE ('LS_ROW-SUB-X').

    " data objects and components
    ASSIGN ('ZCL_DYN_TARGET=>GS_ROW-SUB-X') TO <fs>.
    ASSIGN ('LS_ROW') TO <fs>.
    ASSIGN lo_target->(lv_attr) TO <fs>.
    ASSIGN ('ZCL_DYN_TARGET')=>('GS_ROW') TO <fs>.
    ASSIGN zcl_dyn_target=>('GS_ROW') TO <fs>.
    ASSIGN zcl_dyn_target=>('GV_BASE') TO <fs>.
    ASSIGN COMPONENT 'FIELD' OF STRUCTURE ls_row TO <fs>.
    ASSIGN COMPONENT `sub` OF STRUCTURE ls_row TO <fs>.
    ASSIGN COMPONENT 'FIELD2' OF STRUCTURE ls_db TO <fs>.
    ASSIGN ('(ZDYN_REPORT)GV_COUNTER') TO <fs>.

    " database tables and fields
    SELECT * FROM ('ZDYN_TABLE') INTO TABLE @DATA(lt_rows).
    SELECT * FROM ('ZI_DYN_ENTITY') INTO TABLE @lt_rows.
    SELECT SINGLE ('FIELD1') FROM zdyn_table INTO @lv_field.
    SELECT SINGLE ('Field2') FROM zi_dyn_entity INTO @lv_field.
    UPDATE (zif_dyn_api=>c_names-table) FROM ls_db.
    INSERT ('ZDYN_TABLE') FROM ls_db.
    MODIFY ('ZDYN_TABLE') FROM ls_db.
    DELETE FROM ('ZDYN_TABLE') WHERE field1 = 1.
    SELECT * FROM ('MARA') INTO TABLE @DATA(lt_mara).

    " programs and function modules
    CALL FUNCTION 'Z_DYN_FM'.
    SUBMIT ('ZDYN_REPORT') AND RETURN.

    " RTTI by name
    DATA(lo_type) = cl_abap_typedescr=>describe_by_name( 'ZDYN_TABLE' ).
    lo_type = cl_abap_structdescr=>describe_by_name( p_name = 'ZCL_DYN_TARGET=>TY_ROW' ).
    lo_type = cl_abap_classdescr=>describe_by_name( lc_class ).
    lo_type = cl_abap_typedescr=>describe_by_name( 'ZI_DYN_ENTITY' ).
    lo_type = cl_abap_typedescr=>describe_by_name( 'MARA' ).
    lo_type = cl_abap_elemdescr=>describe_by_name( lv_type ).
  ENDMETHOD.

  METHOD negatives.
    DATA lo TYPE REF TO object.
    DATA lr TYPE REF TO data.
    DATA ls_row TYPE zcl_dyn_target=>ty_row.
    DATA lv_reassigned TYPE string VALUE 'ZCL_DYN_TARGET'.
    DATA lv_changed TYPE string VALUE 'ZCL_DYN_TARGET'.
    DATA lv_aliased TYPE string VALUE 'ZCL_DYN_TARGET'.
    DATA lv_referenced TYPE string VALUE 'ZCL_DYN_TARGET'.
    DATA lv_late TYPE string.
    FIELD-SYMBOLS <name> TYPE string.
    FIELD-SYMBOLS <fs> TYPE any.

    " variables that are not assigned once
    lv_reassigned = 'ZCL_DYN_BASE'.
    change( CHANGING cv_name = lv_changed ).
    ASSIGN lv_aliased TO <name>.
    DATA(lr_name) = REF #( lv_referenced ).
    CREATE OBJECT lo TYPE (lv_reassigned).
    CREATE OBJECT lo TYPE (lv_changed).
    CREATE OBJECT lo TYPE (lv_aliased).
    CREATE OBJECT lo TYPE (lv_referenced).
    CREATE OBJECT lo TYPE (lv_late).
    lv_late = 'ZCL_DYN_TARGET'.
    CREATE OBJECT lo TYPE (lv_late).

    " names that are not plain names, or not found
    CREATE OBJECT lo TYPE ('ZCL_' & 'DYN_TARGET').
    CREATE OBJECT lo TYPE ('ZCL DYN TARGET').
    CREATE OBJECT lo TYPE ('ZCL_DYN_TARGET=>').
    CALL METHOD ('ZCL_DYN_TARGET')=>('NO_SUCH_METHOD').
    CREATE DATA lr TYPE ('ZCL_DYN_TARGET=>NO_SUCH_TYPE').
    ASSIGN COMPONENT 'NO_SUCH_FIELD' OF STRUCTURE ls_row TO <fs>.
    ASSIGN ('NO_SUCH_VARIABLE') TO <fs>.
    SELECT * FROM ('ZDYN_TABLE AS T') INTO TABLE @DATA(lt_rows).
    SELECT SINGLE ('FIELD1, FIELD2') FROM zdyn_table INTO @DATA(ls_db).
  ENDMETHOD.

  METHOD change.
  ENDMETHOD.
ENDCLASS.
