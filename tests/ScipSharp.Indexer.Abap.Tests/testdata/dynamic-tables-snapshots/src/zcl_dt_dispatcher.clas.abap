 "! Dispatches events through the table ZDISPATCH: the names in its rows drive dynamic calls.
 CLASS zcl_dt_dispatcher DEFINITION PUBLIC CREATE PUBLIC.
*      ^^^^^^^^^^^^^^^^^ definition scip-abap abap dynamic-tables . ZCL_DT_DISPATCHER#
*                        kind Class
*                        display_name zcl_dt_dispatcher
*                        documentation
*                        > ```abap
*                        > "! Dispatches events through the table ZDISPATCH: the names in its rows drive dynamic calls.
*                        > CLASS zcl_dt_dispatcher DEFINITION PUBLIC CREATE PUBLIC.
*                        > ```
   PUBLIC SECTION.
     TYPES: BEGIN OF ty_fm,
*                    ^^^^^ definition scip-abap abap dynamic-tables . ZCL_DT_DISPATCHER#TY_FM#
*                          kind Type
*                          display_name ty_fm
*                          documentation
*                          > ```abap
*                          > TYPES BEGIN OF ty_fm,
*                          > ```
              fm TYPE c LENGTH 30,
*             ^^ definition scip-abap abap dynamic-tables . ZCL_DT_DISPATCHER#TY_FM#FM.
*                kind Field
*                display_name fm
*                documentation
*                > ```abap
*                > TYPES fm TYPE c LENGTH 30,
*                > ```
            END OF ty_fm.
     METHODS single_field.
*            ^^^^^^^^^^^^ definition scip-abap abap dynamic-tables . ZCL_DT_DISPATCHER#SINGLE_FIELD().
*                         kind Method
*                         display_name single_field
*                         documentation
*                         > ```abap
*                         > METHODS single_field.
*                         > ```
     METHODS into_list.
*            ^^^^^^^^^ definition scip-abap abap dynamic-tables . ZCL_DT_DISPATCHER#INTO_LIST().
*                      kind Method
*                      display_name into_list
*                      documentation
*                      > ```abap
*                      > METHODS into_list.
*                      > ```
     METHODS single_star.
*            ^^^^^^^^^^^ definition scip-abap abap dynamic-tables . ZCL_DT_DISPATCHER#SINGLE_STAR().
*                        kind Method
*                        display_name single_star
*                        documentation
*                        > ```abap
*                        > METHODS single_star.
*                        > ```
     METHODS corresponding.
*            ^^^^^^^^^^^^^ definition scip-abap abap dynamic-tables . ZCL_DT_DISPATCHER#CORRESPONDING().
*                          kind Method
*                          display_name corresponding
*                          documentation
*                          > ```abap
*                          > METHODS corresponding.
*                          > ```
     METHODS table_rows.
*            ^^^^^^^^^^ definition scip-abap abap dynamic-tables . ZCL_DT_DISPATCHER#TABLE_ROWS().
*                       kind Method
*                       display_name table_rows
*                       documentation
*                       > ```abap
*                       > METHODS table_rows.
*                       > ```
     METHODS copied.
*            ^^^^^^ definition scip-abap abap dynamic-tables . ZCL_DT_DISPATCHER#COPIED().
*                   kind Method
*                   display_name copied
*                   documentation
*                   > ```abap
*                   > METHODS copied.
*                   > ```
     METHODS from_cds.
*            ^^^^^^^^ definition scip-abap abap dynamic-tables . ZCL_DT_DISPATCHER#FROM_CDS().
*                     kind Method
*                     display_name from_cds
*                     documentation
*                     > ```abap
*                     > METHODS from_cds.
*                     > ```
     METHODS joined.
*            ^^^^^^ definition scip-abap abap dynamic-tables . ZCL_DT_DISPATCHER#JOINED().
*                   kind Method
*                   display_name joined
*                   documentation
*                   > ```abap
*                   > METHODS joined.
*                   > ```
     METHODS two_sources IMPORTING iv_flag TYPE abap_bool.
*            ^^^^^^^^^^^ definition scip-abap abap dynamic-tables . ZCL_DT_DISPATCHER#TWO_SOURCES().
*                        kind Method
*                        display_name two_sources
*                        documentation
*                        > ```abap
*                        > METHODS two_sources IMPORTING iv_flag TYPE abap_bool.
*                        > ```
*                                  ^^^^^^^ definition scip-abap abap dynamic-tables . ZCL_DT_DISPATCHER#TWO_SOURCES().(IV_FLAG)
*                                          kind Parameter
*                                          display_name iv_flag
*                                          documentation
*                                          > ```abap
*                                          > METHODS two_sources IMPORTING iv_flag TYPE abap_bool.
*                                          > ```
     METHODS without_contents.
*            ^^^^^^^^^^^^^^^^ definition scip-abap abap dynamic-tables . ZCL_DT_DISPATCHER#WITHOUT_CONTENTS().
*                             kind Method
*                             display_name without_contents
*                             documentation
*                             > ```abap
*                             > METHODS without_contents.
*                             > ```
     METHODS external_table.
*            ^^^^^^^^^^^^^^ definition scip-abap abap dynamic-tables . ZCL_DT_DISPATCHER#EXTERNAL_TABLE().
*                           kind Method
*                           display_name external_table
*                           documentation
*                           > ```abap
*                           > METHODS external_table.
*                           > ```
     METHODS from_bc_set.
*            ^^^^^^^^^^^ definition scip-abap abap dynamic-tables . ZCL_DT_DISPATCHER#FROM_BC_SET().
*                        kind Method
*                        display_name from_bc_set
*                        documentation
*                        > ```abap
*                        > METHODS from_bc_set.
*                        > ```
     METHODS old_syntax.
*            ^^^^^^^^^^ definition scip-abap abap dynamic-tables . ZCL_DT_DISPATCHER#OLD_SYNTAX().
*                       kind Method
*                       display_name old_syntax
*                       documentation
*                       > ```abap
*                       > METHODS old_syntax.
*                       > ```
     " negative cases
     METHODS parameter IMPORTING iv_class TYPE string.
*            ^^^^^^^^^ definition scip-abap abap dynamic-tables . ZCL_DT_DISPATCHER#PARAMETER().
*                      kind Method
*                      display_name parameter
*                      documentation
*                      > ```abap
*                      > METHODS parameter IMPORTING iv_class TYPE string.
*                      > ```
*                                ^^^^^^^^ definition scip-abap abap dynamic-tables . ZCL_DT_DISPATCHER#PARAMETER().(IV_CLASS)
*                                         kind Parameter
*                                         display_name iv_class
*                                         documentation
*                                         > ```abap
*                                         > METHODS parameter IMPORTING iv_class TYPE string.
*                                         > ```
     METHODS concatenated.
*            ^^^^^^^^^^^^ definition scip-abap abap dynamic-tables . ZCL_DT_DISPATCHER#CONCATENATED().
*                         kind Method
*                         display_name concatenated
*                         documentation
*                         > ```abap
*                         > METHODS concatenated.
*                         > ```
     METHODS reassigned.
*            ^^^^^^^^^^ definition scip-abap abap dynamic-tables . ZCL_DT_DISPATCHER#REASSIGNED().
*                       kind Method
*                       display_name reassigned
*                       documentation
*                       > ```abap
*                       > METHODS reassigned.
*                       > ```
     METHODS attribute.
*            ^^^^^^^^^ definition scip-abap abap dynamic-tables . ZCL_DT_DISPATCHER#ATTRIBUTE().
*                      kind Method
*                      display_name attribute
*                      documentation
*                      > ```abap
*                      > METHODS attribute.
*                      > ```
     METHODS written_through_alias.
*            ^^^^^^^^^^^^^^^^^^^^^ definition scip-abap abap dynamic-tables . ZCL_DT_DISPATCHER#WRITTEN_THROUGH_ALIAS().
*                                  kind Method
*                                  display_name written_through_alias
*                                  documentation
*                                  > ```abap
*                                  > METHODS written_through_alias.
*                                  > ```
     METHODS any_event IMPORTING iv_event TYPE string.
*            ^^^^^^^^^ definition scip-abap abap dynamic-tables . ZCL_DT_DISPATCHER#ANY_EVENT().
*                      kind Method
*                      display_name any_event
*                      documentation
*                      > ```abap
*                      > METHODS any_event IMPORTING iv_event TYPE string.
*                      > ```
*                                ^^^^^^^^ definition scip-abap abap dynamic-tables . ZCL_DT_DISPATCHER#ANY_EVENT().(IV_EVENT)
*                                         kind Parameter
*                                         display_name iv_event
*                                         documentation
*                                         > ```abap
*                                         > METHODS any_event IMPORTING iv_event TYPE string.
*                                         > ```
   PRIVATE SECTION.
     DATA mv_class TYPE string.
*         ^^^^^^^^ definition scip-abap abap dynamic-tables . ZCL_DT_DISPATCHER#MV_CLASS.
*                  kind Field
*                  display_name mv_class
*                  documentation
*                  > ```abap
*                  > DATA mv_class TYPE string.
*                  > ```
 ENDCLASS.
 
 CLASS zcl_dt_dispatcher IMPLEMENTATION.
*      ^^^^^^^^^^^^^^^^^ reference scip-abap abap dynamic-tables . ZCL_DT_DISPATCHER#
*  ⌄ enclosing_range_start scip-abap abap dynamic-tables . ZCL_DT_DISPATCHER#SINGLE_FIELD().
   METHOD single_field.
*         ^^^^^^^^^^^^ definition scip-abap abap dynamic-tables . ZCL_DT_DISPATCHER#SINGLE_FIELD().
*                      kind Method
*                      display_name single_field
*                      documentation
*                      > ```abap
*                      > METHODS single_field.
*                      > ```
     DATA lo TYPE REF TO zif_dt_handler.
*         ^^ definition local 0
*            kind Variable
*            display_name lo
*            documentation
*            > ```abap
*            > DATA lo TYPE REF TO zif_dt_handler.
*            > ```
*                        ^^^^^^^^^^^^^^ reference scip-abap abap dynamic-tables . ZIF_DT_HANDLER#
     SELECT SINGLE handler_class FROM zdispatch WHERE event = 'ORDER' INTO @DATA(lv_class).
*                  ^^^^^^^^^^^^^ reference scip-abap abap dynamic-tables . ZDISPATCH#HANDLER_CLASS.
*                                     ^^^^^^^^^ reference scip-abap abap dynamic-tables . ZDISPATCH#
*                                                     ^^^^^ reference scip-abap abap dynamic-tables . ZDISPATCH#EVENT.
*                                                                                ^^^^^^^^ definition local 1
*                                                                                         kind Variable
*                                                                                         display_name lv_class
*                                                                                         documentation
*                                                                                         > ```abap
*                                                                                         > SELECT SINGLE handler_class FROM zdispatch WHERE event = 'ORDER' INTO @DATA(lv_class).
*                                                                                         > ```
     CREATE OBJECT lo TYPE (lv_class).
*                  ^^ reference local 0
*                           ^^^^^^^^ reference local 1
*                           ^^^^^^^^ reference scip-abap abap dynamic-tables . ZDISPATCH#HANDLER_CLASS.
*                           ^^^^^^^^ reference scip-abap abap dynamic-tables . ZCL_DT_HANDLER_A#
   ENDMETHOD.
*           ⌃ enclosing_range_end scip-abap abap dynamic-tables . ZCL_DT_DISPATCHER#SINGLE_FIELD().
 
*  ⌄ enclosing_range_start scip-abap abap dynamic-tables . ZCL_DT_DISPATCHER#INTO_LIST().
   METHOD into_list.
*         ^^^^^^^^^ definition scip-abap abap dynamic-tables . ZCL_DT_DISPATCHER#INTO_LIST().
*                   kind Method
*                   display_name into_list
*                   documentation
*                   > ```abap
*                   > METHODS into_list.
*                   > ```
     DATA lv_class TYPE string.
*         ^^^^^^^^ definition local 2
*                  kind Variable
*                  display_name lv_class
*                  documentation
*                  > ```abap
*                  > DATA lv_class TYPE string.
*                  > ```
     DATA lv_method TYPE string.
*         ^^^^^^^^^ definition local 3
*                   kind Variable
*                   display_name lv_method
*                   documentation
*                   > ```abap
*                   > DATA lv_method TYPE string.
*                   > ```
     SELECT SINGLE handler_class, method_name FROM zdispatch WHERE event = 'PRINT' INTO (@lv_class, @lv_method).
*                  ^^^^^^^^^^^^^ reference scip-abap abap dynamic-tables . ZDISPATCH#HANDLER_CLASS.
*                                 ^^^^^^^^^^^ reference scip-abap abap dynamic-tables . ZDISPATCH#METHOD_NAME.
*                                                  ^^^^^^^^^ reference scip-abap abap dynamic-tables . ZDISPATCH#
*                                                                  ^^^^^ reference scip-abap abap dynamic-tables . ZDISPATCH#EVENT.
*                                                                                         ^^^^^^^^ reference local 2
*                                                                                                    ^^^^^^^^^ reference local 3
     CALL METHOD (lv_class)=>(lv_method).
*                 ^^^^^^^^ reference local 2
*                 ^^^^^^^^ reference scip-abap abap dynamic-tables . ZDISPATCH#HANDLER_CLASS.
*                 ^^^^^^^^ reference scip-abap abap dynamic-tables . ZCL_DT_HANDLER_B#
*                             ^^^^^^^^^ reference local 3
*                             ^^^^^^^^^ reference scip-abap abap dynamic-tables . ZDISPATCH#METHOD_NAME.
*                             ^^^^^^^^^ reference scip-abap abap dynamic-tables . ZCL_DT_HANDLER_B#RUN().
   ENDMETHOD.
*           ⌃ enclosing_range_end scip-abap abap dynamic-tables . ZCL_DT_DISPATCHER#INTO_LIST().
 
*  ⌄ enclosing_range_start scip-abap abap dynamic-tables . ZCL_DT_DISPATCHER#SINGLE_STAR().
   METHOD single_star.
*         ^^^^^^^^^^^ definition scip-abap abap dynamic-tables . ZCL_DT_DISPATCHER#SINGLE_STAR().
*                     kind Method
*                     display_name single_star
*                     documentation
*                     > ```abap
*                     > METHODS single_star.
*                     > ```
     SELECT SINGLE * FROM zdispatch WHERE event = 'ORDER' INTO @DATA(ls_row).
*                         ^^^^^^^^^ reference scip-abap abap dynamic-tables . ZDISPATCH#
*                                         ^^^^^ reference scip-abap abap dynamic-tables . ZDISPATCH#EVENT.
*                                                                    ^^^^^^ definition local 4
*                                                                           kind Variable
*                                                                           display_name ls_row
*                                                                           documentation
*                                                                           > ```abap
*                                                                           > SELECT SINGLE * FROM zdispatch WHERE event = 'ORDER' INTO @DATA(ls_row).
*                                                                           > ```
     SUBMIT (ls_row-program) AND RETURN.
*            ^^^^^^ reference local 4
*                   ^^^^^^^ reference scip-abap abap dynamic-tables . ZDISPATCH#PROGRAM.
*                   ^^^^^^^ reference scip-abap abap dynamic-tables . ZDT_TARGET/
     PERFORM (ls_row-form_name) IN PROGRAM (ls_row-program) IF FOUND.
*             ^^^^^^ reference local 4
*                    ^^^^^^^^^ reference scip-abap abap dynamic-tables . ZDISPATCH#FORM_NAME.
*                    ^^^^^^^^^ reference scip-abap abap dynamic-tables . ZDT_TARGET/DO_IT().
*                                                  ^^^^^^^ reference scip-abap abap dynamic-tables . ZDISPATCH#PROGRAM.
*                                                  ^^^^^^^ reference scip-abap abap dynamic-tables . ZDT_TARGET/
     SELECT COUNT(*) FROM (ls_row-table_name).
*                          ^^^^^^ reference local 4
*                                 ^^^^^^^^^^ reference scip-abap abap dynamic-tables . ZDISPATCH#TABLE_NAME.
*                                 ^^^^^^^^^^ reference scip-abap abap dynamic-tables . ZDT_LOG#
   ENDMETHOD.
*           ⌃ enclosing_range_end scip-abap abap dynamic-tables . ZCL_DT_DISPATCHER#SINGLE_STAR().
 
*  ⌄ enclosing_range_start scip-abap abap dynamic-tables . ZCL_DT_DISPATCHER#CORRESPONDING().
   METHOD corresponding.
*         ^^^^^^^^^^^^^ definition scip-abap abap dynamic-tables . ZCL_DT_DISPATCHER#CORRESPONDING().
*                       kind Method
*                       display_name corresponding
*                       documentation
*                       > ```abap
*                       > METHODS corresponding.
*                       > ```
     DATA ls_fm TYPE ty_fm.
*         ^^^^^ definition local 5
*               kind Variable
*               display_name ls_fm
*               documentation
*               > ```abap
*               > DATA ls_fm TYPE ty_fm.
*               > ```
*                    ^^^^^ reference scip-abap abap dynamic-tables . ZCL_DT_DISPATCHER#TY_FM#
     SELECT SINGLE function_name AS fm FROM zdispatch WHERE event = 'ORDER' INTO CORRESPONDING FIELDS OF @ls_fm.
*                  ^^^^^^^^^^^^^ reference scip-abap abap dynamic-tables . ZDISPATCH#FUNCTION_NAME.
*                                           ^^^^^^^^^ reference scip-abap abap dynamic-tables . ZDISPATCH#
*                                                           ^^^^^ reference scip-abap abap dynamic-tables . ZDISPATCH#EVENT.
*                                                                                                         ^^^^^ reference local 5
     CALL FUNCTION ls_fm-fm.
*                  ^^^^^ reference local 5
*                        ^^ reference scip-abap abap dynamic-tables . ZCL_DT_DISPATCHER#TY_FM#FM.
*                        ^^ reference scip-abap abap dynamic-tables . ZDISPATCH#FUNCTION_NAME.
*                        ^^ reference scip-abap abap dynamic-tables . Z_DT_HANDLE().
   ENDMETHOD.
*           ⌃ enclosing_range_end scip-abap abap dynamic-tables . ZCL_DT_DISPATCHER#CORRESPONDING().
 
*  ⌄ enclosing_range_start scip-abap abap dynamic-tables . ZCL_DT_DISPATCHER#TABLE_ROWS().
   METHOD table_rows.
*         ^^^^^^^^^^ definition scip-abap abap dynamic-tables . ZCL_DT_DISPATCHER#TABLE_ROWS().
*                    kind Method
*                    display_name table_rows
*                    documentation
*                    > ```abap
*                    > METHODS table_rows.
*                    > ```
     DATA lo TYPE REF TO zif_dt_handler.
*         ^^ definition local 6
*            kind Variable
*            display_name lo
*            documentation
*            > ```abap
*            > DATA lo TYPE REF TO zif_dt_handler.
*            > ```
*                        ^^^^^^^^^^^^^^ reference scip-abap abap dynamic-tables . ZIF_DT_HANDLER#
     DATA ls_read TYPE zdispatch.
*         ^^^^^^^ definition local 7
*                 kind Variable
*                 display_name ls_read
*                 documentation
*                 > ```abap
*                 > DATA ls_read TYPE zdispatch.
*                 > ```
*                      ^^^^^^^^^ reference scip-abap abap dynamic-tables . ZDISPATCH#
     SELECT * FROM zdispatch INTO TABLE @DATA(lt_rows).
*                  ^^^^^^^^^ reference scip-abap abap dynamic-tables . ZDISPATCH#
*                                             ^^^^^^^ definition local 8
*                                                     kind Variable
*                                                     display_name lt_rows
*                                                     documentation
*                                                     > ```abap
*                                                     > SELECT * FROM zdispatch INTO TABLE @DATA(lt_rows).
*                                                     > ```
     LOOP AT lt_rows INTO DATA(ls_loop).
*            ^^^^^^^ reference local 8
*                              ^^^^^^^ definition local 9
*                                      kind Variable
*                                      display_name ls_loop
*                                      documentation
*                                      > ```abap
*                                      > LOOP AT lt_rows INTO DATA(ls_loop).
*                                      > ```
       CREATE OBJECT lo TYPE (ls_loop-handler_class).
*                    ^^ reference local 6
*                             ^^^^^^^ reference local 9
*                                     ^^^^^^^^^^^^^ reference scip-abap abap dynamic-tables . ZDISPATCH#HANDLER_CLASS.
*                                     ^^^^^^^^^^^^^ reference scip-abap abap dynamic-tables . ZCL_DT_HANDLER_A#
*                                     ^^^^^^^^^^^^^ reference scip-abap abap dynamic-tables . ZCL_DT_HANDLER_B#
     ENDLOOP.
     LOOP AT lt_rows ASSIGNING FIELD-SYMBOL(<ls_row>).
*            ^^^^^^^ reference local 8
*                                           ^^^^^^^^ definition local 10
*                                                    kind Variable
*                                                    display_name <ls_row>
*                                                    documentation
*                                                    > ```abap
*                                                    > LOOP AT lt_rows ASSIGNING FIELD-SYMBOL(<ls_row>).
*                                                    > ```
       CALL FUNCTION <ls_row>-function_name.
*                    ^^^^^^^^ reference local 10
*                             ^^^^^^^^^^^^^ reference scip-abap abap dynamic-tables . ZDISPATCH#FUNCTION_NAME.
*                             ^^^^^^^^^^^^^ reference scip-abap abap dynamic-tables . Z_DT_HANDLE().
     ENDLOOP.
     LOOP AT lt_rows REFERENCE INTO DATA(lr_row).
*            ^^^^^^^ reference local 8
*                                        ^^^^^^ definition local 11
*                                               kind Variable
*                                               display_name lr_row
*                                               documentation
*                                               > ```abap
*                                               > LOOP AT lt_rows REFERENCE INTO DATA(lr_row).
*                                               > ```
       SUBMIT (lr_row->program) AND RETURN.
*              ^^^^^^ reference local 11
*                      ^^^^^^^ reference scip-abap abap dynamic-tables . ZDISPATCH#PROGRAM.
*                      ^^^^^^^ reference scip-abap abap dynamic-tables . ZDT_TARGET/
     ENDLOOP.
     READ TABLE lt_rows INTO ls_read INDEX 1.
*               ^^^^^^^ reference local 8
*                            ^^^^^^^ reference local 7
     CREATE OBJECT lo TYPE (ls_read-handler_class).
*                  ^^ reference local 6
*                           ^^^^^^^ reference local 7
*                                   ^^^^^^^^^^^^^ reference scip-abap abap dynamic-tables . ZDISPATCH#HANDLER_CLASS.
*                                   ^^^^^^^^^^^^^ reference scip-abap abap dynamic-tables . ZCL_DT_HANDLER_A#
*                                   ^^^^^^^^^^^^^ reference scip-abap abap dynamic-tables . ZCL_DT_HANDLER_B#
     CREATE OBJECT lo TYPE (lt_rows[ 1 ]-handler_class).
*                  ^^ reference local 6
*                           ^^^^^^^ reference local 8
*                                        ^^^^^^^^^^^^^ reference scip-abap abap dynamic-tables . ZDISPATCH#HANDLER_CLASS.
*                                        ^^^^^^^^^^^^^ reference scip-abap abap dynamic-tables . ZCL_DT_HANDLER_A#
*                                        ^^^^^^^^^^^^^ reference scip-abap abap dynamic-tables . ZCL_DT_HANDLER_B#
     DATA(lv_optional) = VALUE #( lt_rows[ event = 'PRINT' ]-handler_class OPTIONAL ).
*         ^^^^^^^^^^^ definition local 12
*                     kind Variable
*                     display_name lv_optional
*                     documentation
*                     > ```abap
*                     > DATA(lv_optional) = VALUE #( lt_rows[ event = 'PRINT' ]-handler_class OPTIONAL ).
*                     > ```
*                                 ^^^^^^^ reference local 8
*                                          ^^^^^ reference scip-abap abap dynamic-tables . ZDISPATCH#EVENT.
*                                                            ^^^^^^^^^^^^^ reference scip-abap abap dynamic-tables . ZDISPATCH#HANDLER_CLASS.
     CREATE OBJECT lo TYPE (lv_optional).
*                  ^^ reference local 6
*                           ^^^^^^^^^^^ reference local 12
*                           ^^^^^^^^^^^ reference scip-abap abap dynamic-tables . ZDISPATCH#HANDLER_CLASS.
*                           ^^^^^^^^^^^ reference scip-abap abap dynamic-tables . ZCL_DT_HANDLER_A#
*                           ^^^^^^^^^^^ reference scip-abap abap dynamic-tables . ZCL_DT_HANDLER_B#
   ENDMETHOD.
*           ⌃ enclosing_range_end scip-abap abap dynamic-tables . ZCL_DT_DISPATCHER#TABLE_ROWS().
 
*  ⌄ enclosing_range_start scip-abap abap dynamic-tables . ZCL_DT_DISPATCHER#COPIED().
   METHOD copied.
*         ^^^^^^ definition scip-abap abap dynamic-tables . ZCL_DT_DISPATCHER#COPIED().
*                kind Method
*                display_name copied
*                documentation
*                > ```abap
*                > METHODS copied.
*                > ```
     DATA lo TYPE REF TO zif_dt_handler.
*         ^^ definition local 13
*            kind Variable
*            display_name lo
*            documentation
*            > ```abap
*            > DATA lo TYPE REF TO zif_dt_handler.
*            > ```
*                        ^^^^^^^^^^^^^^ reference scip-abap abap dynamic-tables . ZIF_DT_HANDLER#
     DATA lv_class TYPE string.
*         ^^^^^^^^ definition local 14
*                  kind Variable
*                  display_name lv_class
*                  documentation
*                  > ```abap
*                  > DATA lv_class TYPE string.
*                  > ```
     SELECT SINGLE * FROM zdispatch WHERE event = 'PRINT' INTO @DATA(ls_row).
*                         ^^^^^^^^^ reference scip-abap abap dynamic-tables . ZDISPATCH#
*                                         ^^^^^ reference scip-abap abap dynamic-tables . ZDISPATCH#EVENT.
*                                                                    ^^^^^^ definition local 15
*                                                                           kind Variable
*                                                                           display_name ls_row
*                                                                           documentation
*                                                                           > ```abap
*                                                                           > SELECT SINGLE * FROM zdispatch WHERE event = 'PRINT' INTO @DATA(ls_row).
*                                                                           > ```
     lv_class = ls_row-handler_class.
*    ^^^^^^^^ reference local 14
*               ^^^^^^ reference local 15
*                      ^^^^^^^^^^^^^ reference scip-abap abap dynamic-tables . ZDISPATCH#HANDLER_CLASS.
     CREATE OBJECT lo TYPE (lv_class).
*                  ^^ reference local 13
*                           ^^^^^^^^ reference local 14
*                           ^^^^^^^^ reference scip-abap abap dynamic-tables . ZDISPATCH#HANDLER_CLASS.
*                           ^^^^^^^^ reference scip-abap abap dynamic-tables . ZCL_DT_HANDLER_B#
   ENDMETHOD.
*           ⌃ enclosing_range_end scip-abap abap dynamic-tables . ZCL_DT_DISPATCHER#COPIED().
 
*  ⌄ enclosing_range_start scip-abap abap dynamic-tables . ZCL_DT_DISPATCHER#FROM_CDS().
   METHOD from_cds.
*         ^^^^^^^^ definition scip-abap abap dynamic-tables . ZCL_DT_DISPATCHER#FROM_CDS().
*                  kind Method
*                  display_name from_cds
*                  documentation
*                  > ```abap
*                  > METHODS from_cds.
*                  > ```
     DATA lo TYPE REF TO zif_dt_handler.
*         ^^ definition local 16
*            kind Variable
*            display_name lo
*            documentation
*            > ```abap
*            > DATA lo TYPE REF TO zif_dt_handler.
*            > ```
*                        ^^^^^^^^^^^^^^ reference scip-abap abap dynamic-tables . ZIF_DT_HANDLER#
     SELECT SINGLE handlerclass FROM zi_dt_dispatch WHERE event = 'ORDER' INTO @DATA(lv_class).
*                  ^^^^^^^^^^^^ reference scip-abap abap dynamic-tables . ZI_DT_DISPATCH#HANDLERCLASS.
*                                    ^^^^^^^^^^^^^^ reference scip-abap abap dynamic-tables . ZI_DT_DISPATCH#
*                                                         ^^^^^ reference scip-abap abap dynamic-tables . ZI_DT_DISPATCH#EVENT.
*                                                                                    ^^^^^^^^ definition local 17
*                                                                                             kind Variable
*                                                                                             display_name lv_class
*                                                                                             documentation
*                                                                                             > ```abap
*                                                                                             > SELECT SINGLE handlerclass FROM zi_dt_dispatch WHERE event = 'ORDER' INTO @DATA(lv_class).
*                                                                                             > ```
     CREATE OBJECT lo TYPE (lv_class).
*                  ^^ reference local 16
*                           ^^^^^^^^ reference local 17
*                           ^^^^^^^^ reference scip-abap abap dynamic-tables . ZI_DT_DISPATCH#HANDLERCLASS.
   ENDMETHOD.
*           ⌃ enclosing_range_end scip-abap abap dynamic-tables . ZCL_DT_DISPATCHER#FROM_CDS().
 
*  ⌄ enclosing_range_start scip-abap abap dynamic-tables . ZCL_DT_DISPATCHER#JOINED().
   METHOD joined.
*         ^^^^^^ definition scip-abap abap dynamic-tables . ZCL_DT_DISPATCHER#JOINED().
*                kind Method
*                display_name joined
*                documentation
*                > ```abap
*                > METHODS joined.
*                > ```
     DATA lo TYPE REF TO zif_dt_handler.
*         ^^ definition local 18
*            kind Variable
*            display_name lo
*            documentation
*            > ```abap
*            > DATA lo TYPE REF TO zif_dt_handler.
*            > ```
*                        ^^^^^^^^^^^^^^ reference scip-abap abap dynamic-tables . ZIF_DT_HANDLER#
     SELECT d~handler_class AS handler, c~class_name AS fallback
*             ^^^^^^^^^^^^^ reference scip-abap abap dynamic-tables . ZDISPATCH#HANDLER_CLASS.
*                                         ^^^^^^^^^^ reference scip-abap abap dynamic-tables . ZDISPATCH_CFG#CLASS_NAME.
       FROM zdispatch AS d INNER JOIN zdispatch_cfg AS c ON d~event = c~id
*           ^^^^^^^^^ reference scip-abap abap dynamic-tables . ZDISPATCH#
*                                     ^^^^^^^^^^^^^ reference scip-abap abap dynamic-tables . ZDISPATCH_CFG#
       INTO TABLE @DATA(lt_joined).
*                       ^^^^^^^^^ definition local 19
*                                 kind Variable
*                                 display_name lt_joined
*                                 documentation
*                                 > ```abap
*                                 > SELECT d~handler_class AS handler, c~class_name AS fallback FROM zdispatch AS d INNER JOIN zdispatch_cfg AS c ON d~event = c~id INTO TABLE @DATA(lt_joined).
*                                 > ```
     LOOP AT lt_joined INTO DATA(ls_joined).
*            ^^^^^^^^^ reference local 19
*                                ^^^^^^^^^ definition local 20
*                                          kind Variable
*                                          display_name ls_joined
*                                          documentation
*                                          > ```abap
*                                          > LOOP AT lt_joined INTO DATA(ls_joined).
*                                          > ```
       CREATE OBJECT lo TYPE (ls_joined-handler).
*                    ^^ reference local 18
*                             ^^^^^^^^^ reference local 20
*                                       ^^^^^^^ reference scip-abap abap dynamic-tables . ZDISPATCH#HANDLER_CLASS.
*                                       ^^^^^^^ reference scip-abap abap dynamic-tables . ZCL_DT_HANDLER_A#
*                                       ^^^^^^^ reference scip-abap abap dynamic-tables . ZCL_DT_HANDLER_B#
       CREATE OBJECT lo TYPE (ls_joined-fallback).
*                    ^^ reference local 18
*                             ^^^^^^^^^ reference local 20
*                                       ^^^^^^^^ reference scip-abap abap dynamic-tables . ZDISPATCH_CFG#CLASS_NAME.
     ENDLOOP.
   ENDMETHOD.
*           ⌃ enclosing_range_end scip-abap abap dynamic-tables . ZCL_DT_DISPATCHER#JOINED().
 
*  ⌄ enclosing_range_start scip-abap abap dynamic-tables . ZCL_DT_DISPATCHER#TWO_SOURCES().
   METHOD two_sources.
*         ^^^^^^^^^^^ definition scip-abap abap dynamic-tables . ZCL_DT_DISPATCHER#TWO_SOURCES().
*                     kind Method
*                     display_name two_sources
*                     documentation
*                     > ```abap
*                     > METHODS two_sources IMPORTING iv_flag TYPE abap_bool.
*                     > ```
     DATA lo TYPE REF TO zif_dt_handler.
*         ^^ definition local 21
*            kind Variable
*            display_name lo
*            documentation
*            > ```abap
*            > DATA lo TYPE REF TO zif_dt_handler.
*            > ```
*                        ^^^^^^^^^^^^^^ reference scip-abap abap dynamic-tables . ZIF_DT_HANDLER#
     DATA lv_class TYPE string.
*         ^^^^^^^^ definition local 22
*                  kind Variable
*                  display_name lv_class
*                  documentation
*                  > ```abap
*                  > DATA lv_class TYPE string.
*                  > ```
     IF iv_flag = abap_true.
*       ^^^^^^^ reference scip-abap abap dynamic-tables . ZCL_DT_DISPATCHER#TWO_SOURCES().(IV_FLAG)
       SELECT SINGLE handler_class FROM zdispatch WHERE event = 'ORDER' INTO @lv_class.
*                    ^^^^^^^^^^^^^ reference scip-abap abap dynamic-tables . ZDISPATCH#HANDLER_CLASS.
*                                       ^^^^^^^^^ reference scip-abap abap dynamic-tables . ZDISPATCH#
*                                                       ^^^^^ reference scip-abap abap dynamic-tables . ZDISPATCH#EVENT.
*                                                                             ^^^^^^^^ reference local 22
     ELSE.
       SELECT SINGLE target_class FROM zdt_route WHERE route = 'MAIL' INTO @lv_class.
*                    ^^^^^^^^^^^^ reference scip-abap abap dynamic-tables . ZDT_ROUTE#TARGET_CLASS.
*                                      ^^^^^^^^^ reference scip-abap abap dynamic-tables . ZDT_ROUTE#
*                                                      ^^^^^ reference scip-abap abap dynamic-tables . ZDT_ROUTE#ROUTE.
*                                                                           ^^^^^^^^ reference local 22
     ENDIF.
     CREATE OBJECT lo TYPE (lv_class).
*                  ^^ reference local 21
*                           ^^^^^^^^ reference local 22
*                           ^^^^^^^^ reference scip-abap abap dynamic-tables . ZDISPATCH#HANDLER_CLASS.
*                           ^^^^^^^^ reference scip-abap abap dynamic-tables . ZDT_ROUTE#TARGET_CLASS.
*                           ^^^^^^^^ reference scip-abap abap dynamic-tables . ZCL_DT_HANDLER_A#
*                           ^^^^^^^^ reference scip-abap abap dynamic-tables . ZCL_DT_HANDLER_B#
   ENDMETHOD.
*           ⌃ enclosing_range_end scip-abap abap dynamic-tables . ZCL_DT_DISPATCHER#TWO_SOURCES().
 
*  ⌄ enclosing_range_start scip-abap abap dynamic-tables . ZCL_DT_DISPATCHER#WITHOUT_CONTENTS().
   METHOD without_contents.
*         ^^^^^^^^^^^^^^^^ definition scip-abap abap dynamic-tables . ZCL_DT_DISPATCHER#WITHOUT_CONTENTS().
*                          kind Method
*                          display_name without_contents
*                          documentation
*                          > ```abap
*                          > METHODS without_contents.
*                          > ```
     DATA lo TYPE REF TO zif_dt_handler.
*         ^^ definition local 23
*            kind Variable
*            display_name lo
*            documentation
*            > ```abap
*            > DATA lo TYPE REF TO zif_dt_handler.
*            > ```
*                        ^^^^^^^^^^^^^^ reference scip-abap abap dynamic-tables . ZIF_DT_HANDLER#
     SELECT SINGLE class_name FROM zdispatch_cfg INTO @DATA(lv_class).
*                  ^^^^^^^^^^ reference scip-abap abap dynamic-tables . ZDISPATCH_CFG#CLASS_NAME.
*                                  ^^^^^^^^^^^^^ reference scip-abap abap dynamic-tables . ZDISPATCH_CFG#
*                                                           ^^^^^^^^ definition local 24
*                                                                    kind Variable
*                                                                    display_name lv_class
*                                                                    documentation
*                                                                    > ```abap
*                                                                    > SELECT SINGLE class_name FROM zdispatch_cfg INTO @DATA(lv_class).
*                                                                    > ```
     CREATE OBJECT lo TYPE (lv_class).
*                  ^^ reference local 23
*                           ^^^^^^^^ reference local 24
*                           ^^^^^^^^ reference scip-abap abap dynamic-tables . ZDISPATCH_CFG#CLASS_NAME.
   ENDMETHOD.
*           ⌃ enclosing_range_end scip-abap abap dynamic-tables . ZCL_DT_DISPATCHER#WITHOUT_CONTENTS().
 
*  ⌄ enclosing_range_start scip-abap abap dynamic-tables . ZCL_DT_DISPATCHER#EXTERNAL_TABLE().
   METHOD external_table.
*         ^^^^^^^^^^^^^^ definition scip-abap abap dynamic-tables . ZCL_DT_DISPATCHER#EXTERNAL_TABLE().
*                        kind Method
*                        display_name external_table
*                        documentation
*                        > ```abap
*                        > METHODS external_table.
*                        > ```
     DATA lo TYPE REF TO zif_dt_handler.
*         ^^ definition local 25
*            kind Variable
*            display_name lo
*            documentation
*            > ```abap
*            > DATA lo TYPE REF TO zif_dt_handler.
*            > ```
*                        ^^^^^^^^^^^^^^ reference scip-abap abap dynamic-tables . ZIF_DT_HANDLER#
     SELECT SINGLE mtext FROM t000 WHERE mandt = '000' INTO @DATA(lv_class).
*                             ^^^^ reference scip-abap abap . . T000#
*                                                                 ^^^^^^^^ definition local 26
*                                                                          kind Variable
*                                                                          display_name lv_class
*                                                                          documentation
*                                                                          > ```abap
*                                                                          > SELECT SINGLE mtext FROM t000 WHERE mandt = '000' INTO @DATA(lv_class).
*                                                                          > ```
     CREATE OBJECT lo TYPE (lv_class).
*                  ^^ reference local 25
*                           ^^^^^^^^ reference local 26
*                           ^^^^^^^^ reference scip-abap abap . . T000#MTEXT.
   ENDMETHOD.
*           ⌃ enclosing_range_end scip-abap abap dynamic-tables . ZCL_DT_DISPATCHER#EXTERNAL_TABLE().
 
*  ⌄ enclosing_range_start scip-abap abap dynamic-tables . ZCL_DT_DISPATCHER#FROM_BC_SET().
   METHOD from_bc_set.
*         ^^^^^^^^^^^ definition scip-abap abap dynamic-tables . ZCL_DT_DISPATCHER#FROM_BC_SET().
*                     kind Method
*                     display_name from_bc_set
*                     documentation
*                     > ```abap
*                     > METHODS from_bc_set.
*                     > ```
     DATA lo TYPE REF TO zif_dt_handler.
*         ^^ definition local 27
*            kind Variable
*            display_name lo
*            documentation
*            > ```abap
*            > DATA lo TYPE REF TO zif_dt_handler.
*            > ```
*                        ^^^^^^^^^^^^^^ reference scip-abap abap dynamic-tables . ZIF_DT_HANDLER#
     SELECT SINGLE target_class FROM zdt_route WHERE route = 'MAIL' INTO @DATA(lv_class).
*                  ^^^^^^^^^^^^ reference scip-abap abap dynamic-tables . ZDT_ROUTE#TARGET_CLASS.
*                                    ^^^^^^^^^ reference scip-abap abap dynamic-tables . ZDT_ROUTE#
*                                                    ^^^^^ reference scip-abap abap dynamic-tables . ZDT_ROUTE#ROUTE.
*                                                                              ^^^^^^^^ definition local 28
*                                                                                       kind Variable
*                                                                                       display_name lv_class
*                                                                                       documentation
*                                                                                       > ```abap
*                                                                                       > SELECT SINGLE target_class FROM zdt_route WHERE route = 'MAIL' INTO @DATA(lv_class).
*                                                                                       > ```
     CREATE OBJECT lo TYPE (lv_class).
*                  ^^ reference local 27
*                           ^^^^^^^^ reference local 28
*                           ^^^^^^^^ reference scip-abap abap dynamic-tables . ZDT_ROUTE#TARGET_CLASS.
*                           ^^^^^^^^ reference scip-abap abap dynamic-tables . ZCL_DT_HANDLER_B#
   ENDMETHOD.
*           ⌃ enclosing_range_end scip-abap abap dynamic-tables . ZCL_DT_DISPATCHER#FROM_BC_SET().
 
*  ⌄ enclosing_range_start scip-abap abap dynamic-tables . ZCL_DT_DISPATCHER#OLD_SYNTAX().
   METHOD old_syntax.
*         ^^^^^^^^^^ definition scip-abap abap dynamic-tables . ZCL_DT_DISPATCHER#OLD_SYNTAX().
*                    kind Method
*                    display_name old_syntax
*                    documentation
*                    > ```abap
*                    > METHODS old_syntax.
*                    > ```
     DATA lv_program TYPE c LENGTH 30.
*         ^^^^^^^^^^ definition local 29
*                    kind Variable
*                    display_name lv_program
*                    documentation
*                    > ```abap
*                    > DATA lv_program TYPE c LENGTH 30.
*                    > ```
     SELECT SINGLE program INTO lv_program FROM zdispatch WHERE event = 'ORDER'.
*                  ^^^^^^^ reference scip-abap abap dynamic-tables . ZDISPATCH#PROGRAM.
*                               ^^^^^^^^^^ reference local 29
*                                               ^^^^^^^^^ reference scip-abap abap dynamic-tables . ZDISPATCH#
*                                                               ^^^^^ reference scip-abap abap dynamic-tables . ZDISPATCH#EVENT.
     SUBMIT (lv_program) AND RETURN.
*            ^^^^^^^^^^ reference local 29
*            ^^^^^^^^^^ reference scip-abap abap dynamic-tables . ZDISPATCH#PROGRAM.
*            ^^^^^^^^^^ reference scip-abap abap dynamic-tables . ZDT_TARGET/
   ENDMETHOD.
*           ⌃ enclosing_range_end scip-abap abap dynamic-tables . ZCL_DT_DISPATCHER#OLD_SYNTAX().
 
*  ⌄ enclosing_range_start scip-abap abap dynamic-tables . ZCL_DT_DISPATCHER#PARAMETER().
   METHOD parameter.
*         ^^^^^^^^^ definition scip-abap abap dynamic-tables . ZCL_DT_DISPATCHER#PARAMETER().
*                   kind Method
*                   display_name parameter
*                   documentation
*                   > ```abap
*                   > METHODS parameter IMPORTING iv_class TYPE string.
*                   > ```
     DATA lo TYPE REF TO zif_dt_handler.
*         ^^ definition local 30
*            kind Variable
*            display_name lo
*            documentation
*            > ```abap
*            > DATA lo TYPE REF TO zif_dt_handler.
*            > ```
*                        ^^^^^^^^^^^^^^ reference scip-abap abap dynamic-tables . ZIF_DT_HANDLER#
     CREATE OBJECT lo TYPE (iv_class).
*                  ^^ reference local 30
*                           ^^^^^^^^ reference scip-abap abap dynamic-tables . ZCL_DT_DISPATCHER#PARAMETER().(IV_CLASS)
   ENDMETHOD.
*           ⌃ enclosing_range_end scip-abap abap dynamic-tables . ZCL_DT_DISPATCHER#PARAMETER().
 
*  ⌄ enclosing_range_start scip-abap abap dynamic-tables . ZCL_DT_DISPATCHER#CONCATENATED().
   METHOD concatenated.
*         ^^^^^^^^^^^^ definition scip-abap abap dynamic-tables . ZCL_DT_DISPATCHER#CONCATENATED().
*                      kind Method
*                      display_name concatenated
*                      documentation
*                      > ```abap
*                      > METHODS concatenated.
*                      > ```
     DATA lo TYPE REF TO zif_dt_handler.
*         ^^ definition local 31
*            kind Variable
*            display_name lo
*            documentation
*            > ```abap
*            > DATA lo TYPE REF TO zif_dt_handler.
*            > ```
*                        ^^^^^^^^^^^^^^ reference scip-abap abap dynamic-tables . ZIF_DT_HANDLER#
     DATA lv_class TYPE string.
*         ^^^^^^^^ definition local 32
*                  kind Variable
*                  display_name lv_class
*                  documentation
*                  > ```abap
*                  > DATA lv_class TYPE string.
*                  > ```
     SELECT SINGLE handler_class FROM zdispatch WHERE event = 'ORDER' INTO @lv_class.
*                  ^^^^^^^^^^^^^ reference scip-abap abap dynamic-tables . ZDISPATCH#HANDLER_CLASS.
*                                     ^^^^^^^^^ reference scip-abap abap dynamic-tables . ZDISPATCH#
*                                                     ^^^^^ reference scip-abap abap dynamic-tables . ZDISPATCH#EVENT.
*                                                                           ^^^^^^^^ reference local 32
     CONCATENATE lv_class '_X' INTO lv_class.
*                ^^^^^^^^ reference local 32
*                                   ^^^^^^^^ reference local 32
     CREATE OBJECT lo TYPE (lv_class).
*                  ^^ reference local 31
*                           ^^^^^^^^ reference local 32
   ENDMETHOD.
*           ⌃ enclosing_range_end scip-abap abap dynamic-tables . ZCL_DT_DISPATCHER#CONCATENATED().
 
*  ⌄ enclosing_range_start scip-abap abap dynamic-tables . ZCL_DT_DISPATCHER#REASSIGNED().
   METHOD reassigned.
*         ^^^^^^^^^^ definition scip-abap abap dynamic-tables . ZCL_DT_DISPATCHER#REASSIGNED().
*                    kind Method
*                    display_name reassigned
*                    documentation
*                    > ```abap
*                    > METHODS reassigned.
*                    > ```
     DATA lo TYPE REF TO zif_dt_handler.
*         ^^ definition local 33
*            kind Variable
*            display_name lo
*            documentation
*            > ```abap
*            > DATA lo TYPE REF TO zif_dt_handler.
*            > ```
*                        ^^^^^^^^^^^^^^ reference scip-abap abap dynamic-tables . ZIF_DT_HANDLER#
     DATA lv_class TYPE string.
*         ^^^^^^^^ definition local 34
*                  kind Variable
*                  display_name lv_class
*                  documentation
*                  > ```abap
*                  > DATA lv_class TYPE string.
*                  > ```
     SELECT SINGLE handler_class FROM zdispatch WHERE event = 'ORDER' INTO @lv_class.
*                  ^^^^^^^^^^^^^ reference scip-abap abap dynamic-tables . ZDISPATCH#HANDLER_CLASS.
*                                     ^^^^^^^^^ reference scip-abap abap dynamic-tables . ZDISPATCH#
*                                                     ^^^^^ reference scip-abap abap dynamic-tables . ZDISPATCH#EVENT.
*                                                                           ^^^^^^^^ reference local 34
     lv_class = 'ZCL_DT_HANDLER_B'.
*    ^^^^^^^^ reference local 34
     CREATE OBJECT lo TYPE (lv_class).
*                  ^^ reference local 33
*                           ^^^^^^^^ reference local 34
   ENDMETHOD.
*           ⌃ enclosing_range_end scip-abap abap dynamic-tables . ZCL_DT_DISPATCHER#REASSIGNED().
 
*  ⌄ enclosing_range_start scip-abap abap dynamic-tables . ZCL_DT_DISPATCHER#ATTRIBUTE().
   METHOD attribute.
*         ^^^^^^^^^ definition scip-abap abap dynamic-tables . ZCL_DT_DISPATCHER#ATTRIBUTE().
*                   kind Method
*                   display_name attribute
*                   documentation
*                   > ```abap
*                   > METHODS attribute.
*                   > ```
     DATA lo TYPE REF TO zif_dt_handler.
*         ^^ definition local 35
*            kind Variable
*            display_name lo
*            documentation
*            > ```abap
*            > DATA lo TYPE REF TO zif_dt_handler.
*            > ```
*                        ^^^^^^^^^^^^^^ reference scip-abap abap dynamic-tables . ZIF_DT_HANDLER#
     SELECT SINGLE handler_class FROM zdispatch WHERE event = 'ORDER' INTO @mv_class.
*                  ^^^^^^^^^^^^^ reference scip-abap abap dynamic-tables . ZDISPATCH#HANDLER_CLASS.
*                                     ^^^^^^^^^ reference scip-abap abap dynamic-tables . ZDISPATCH#
*                                                     ^^^^^ reference scip-abap abap dynamic-tables . ZDISPATCH#EVENT.
*                                                                           ^^^^^^^^ reference scip-abap abap dynamic-tables . ZCL_DT_DISPATCHER#MV_CLASS.
     CREATE OBJECT lo TYPE (mv_class).
*                  ^^ reference local 35
*                           ^^^^^^^^ reference scip-abap abap dynamic-tables . ZCL_DT_DISPATCHER#MV_CLASS.
   ENDMETHOD.
*           ⌃ enclosing_range_end scip-abap abap dynamic-tables . ZCL_DT_DISPATCHER#ATTRIBUTE().
 
*  ⌄ enclosing_range_start scip-abap abap dynamic-tables . ZCL_DT_DISPATCHER#WRITTEN_THROUGH_ALIAS().
   METHOD written_through_alias.
*         ^^^^^^^^^^^^^^^^^^^^^ definition scip-abap abap dynamic-tables . ZCL_DT_DISPATCHER#WRITTEN_THROUGH_ALIAS().
*                               kind Method
*                               display_name written_through_alias
*                               documentation
*                               > ```abap
*                               > METHODS written_through_alias.
*                               > ```
     DATA lo TYPE REF TO zif_dt_handler.
*         ^^ definition local 36
*            kind Variable
*            display_name lo
*            documentation
*            > ```abap
*            > DATA lo TYPE REF TO zif_dt_handler.
*            > ```
*                        ^^^^^^^^^^^^^^ reference scip-abap abap dynamic-tables . ZIF_DT_HANDLER#
     SELECT * FROM zdispatch INTO TABLE @DATA(lt_rows).
*                  ^^^^^^^^^ reference scip-abap abap dynamic-tables . ZDISPATCH#
*                                             ^^^^^^^ definition local 37
*                                                     kind Variable
*                                                     display_name lt_rows
*                                                     documentation
*                                                     > ```abap
*                                                     > SELECT * FROM zdispatch INTO TABLE @DATA(lt_rows).
*                                                     > ```
     LOOP AT lt_rows ASSIGNING FIELD-SYMBOL(<ls_row>).
*            ^^^^^^^ reference local 37
*                                           ^^^^^^^^ definition local 38
*                                                    kind Variable
*                                                    display_name <ls_row>
*                                                    documentation
*                                                    > ```abap
*                                                    > LOOP AT lt_rows ASSIGNING FIELD-SYMBOL(<ls_row>).
*                                                    > ```
       <ls_row>-handler_class = 'ZCL_DT_HANDLER_B'.
*      ^^^^^^^^ reference local 38
*               ^^^^^^^^^^^^^ reference scip-abap abap dynamic-tables . ZDISPATCH#HANDLER_CLASS.
     ENDLOOP.
     LOOP AT lt_rows INTO DATA(ls_row).
*            ^^^^^^^ reference local 37
*                              ^^^^^^ definition local 39
*                                     kind Variable
*                                     display_name ls_row
*                                     documentation
*                                     > ```abap
*                                     > LOOP AT lt_rows INTO DATA(ls_row).
*                                     > ```
       CREATE OBJECT lo TYPE (ls_row-handler_class).
*                    ^^ reference local 36
*                             ^^^^^^ reference local 39
*                                    ^^^^^^^^^^^^^ reference scip-abap abap dynamic-tables . ZDISPATCH#HANDLER_CLASS.
     ENDLOOP.
   ENDMETHOD.
*           ⌃ enclosing_range_end scip-abap abap dynamic-tables . ZCL_DT_DISPATCHER#WRITTEN_THROUGH_ALIAS().
 
*  ⌄ enclosing_range_start scip-abap abap dynamic-tables . ZCL_DT_DISPATCHER#ANY_EVENT().
   METHOD any_event.
*         ^^^^^^^^^ definition scip-abap abap dynamic-tables . ZCL_DT_DISPATCHER#ANY_EVENT().
*                   kind Method
*                   display_name any_event
*                   documentation
*                   > ```abap
*                   > METHODS any_event IMPORTING iv_event TYPE string.
*                   > ```
     DATA lo TYPE REF TO zif_dt_handler.
*         ^^ definition local 40
*            kind Variable
*            display_name lo
*            documentation
*            > ```abap
*            > DATA lo TYPE REF TO zif_dt_handler.
*            > ```
*                        ^^^^^^^^^^^^^^ reference scip-abap abap dynamic-tables . ZIF_DT_HANDLER#
     SELECT SINGLE handler_class FROM zdispatch WHERE event = @iv_event INTO @DATA(lv_class).
*                  ^^^^^^^^^^^^^ reference scip-abap abap dynamic-tables . ZDISPATCH#HANDLER_CLASS.
*                                     ^^^^^^^^^ reference scip-abap abap dynamic-tables . ZDISPATCH#
*                                                     ^^^^^ reference scip-abap abap dynamic-tables . ZDISPATCH#EVENT.
*                                                              ^^^^^^^^ reference scip-abap abap dynamic-tables . ZCL_DT_DISPATCHER#ANY_EVENT().(IV_EVENT)
*                                                                                  ^^^^^^^^ definition local 41
*                                                                                           kind Variable
*                                                                                           display_name lv_class
*                                                                                           documentation
*                                                                                           > ```abap
*                                                                                           > SELECT SINGLE handler_class FROM zdispatch WHERE event = @iv_event INTO @DATA(lv_class).
*                                                                                           > ```
     CREATE OBJECT lo TYPE (lv_class).
*                  ^^ reference local 40
*                           ^^^^^^^^ reference local 41
*                           ^^^^^^^^ reference scip-abap abap dynamic-tables . ZDISPATCH#HANDLER_CLASS.
*                           ^^^^^^^^ reference scip-abap abap dynamic-tables . ZCL_DT_HANDLER_A#
*                           ^^^^^^^^ reference scip-abap abap dynamic-tables . ZCL_DT_HANDLER_B#
   ENDMETHOD.
*           ⌃ enclosing_range_end scip-abap abap dynamic-tables . ZCL_DT_DISPATCHER#ANY_EVENT().
 ENDCLASS.
 
