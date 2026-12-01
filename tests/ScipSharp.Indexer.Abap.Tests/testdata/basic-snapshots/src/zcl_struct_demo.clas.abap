 CLASS zcl_struct_demo DEFINITION PUBLIC CREATE PUBLIC.
*      ^^^^^^^^^^^^^^^ definition scip-abap abap basic . ZCL_STRUCT_DEMO#
*                      kind Class
*                      display_name zcl_struct_demo
*                      documentation
*                      > ```abap
*                      > CLASS zcl_struct_demo DEFINITION PUBLIC CREATE PUBLIC.
*                      > ```
   PUBLIC SECTION.
     TYPES: BEGIN OF ty_point,
*                    ^^^^^^^^ definition scip-abap abap basic . ZCL_STRUCT_DEMO#TY_POINT#
*                             kind Type
*                             display_name ty_point
*                             documentation
*                             > ```abap
*                             > TYPES BEGIN OF ty_point,
*                             > ```
              x TYPE i,
*             ^ definition scip-abap abap basic . ZCL_STRUCT_DEMO#TY_POINT#X.
*               kind Field
*               display_name x
*               documentation
*               > ```abap
*               > TYPES x TYPE i,
*               > ```
              y TYPE i,
*             ^ definition scip-abap abap basic . ZCL_STRUCT_DEMO#TY_POINT#Y.
*               kind Field
*               display_name y
*               documentation
*               > ```abap
*               > TYPES y TYPE i,
*               > ```
            END OF ty_point.
     "! A row with a nested structure
     TYPES: BEGIN OF ty_row,
*                    ^^^^^^ definition scip-abap abap basic . ZCL_STRUCT_DEMO#TY_ROW#
*                           kind Type
*                           display_name ty_row
*                           documentation
*                           > ```abap
*                           > "! A row with a nested structure
*                           > TYPES BEGIN OF ty_row,
*                           > ```
              "! The key
              id   TYPE i,
*             ^^ definition scip-abap abap basic . ZCL_STRUCT_DEMO#TY_ROW#ID.
*                kind Field
*                display_name id
*                documentation
*                > ```abap
*                > "! The key
*                > TYPES id TYPE i,
*                > ```
              name TYPE string,
*             ^^^^ definition scip-abap abap basic . ZCL_STRUCT_DEMO#TY_ROW#NAME.
*                  kind Field
*                  display_name name
*                  documentation
*                  > ```abap
*                  > TYPES name TYPE string,
*                  > ```
              BEGIN OF pos,
*                      ^^^ definition scip-abap abap basic . ZCL_STRUCT_DEMO#TY_ROW#POS.
*                          kind Field
*                          display_name pos
*                          documentation
*                          > ```abap
*                          > TYPES BEGIN OF pos,
*                          > ```
                x TYPE i,
*               ^ definition scip-abap abap basic . ZCL_STRUCT_DEMO#TY_ROW#POS.X.
*                 kind Field
*                 display_name x
*                 documentation
*                 > ```abap
*                 > TYPES x TYPE i,
*                 > ```
                y TYPE i,
*               ^ definition scip-abap abap basic . ZCL_STRUCT_DEMO#TY_ROW#POS.Y.
*                 kind Field
*                 display_name y
*                 documentation
*                 > ```abap
*                 > TYPES y TYPE i,
*                 > ```
              END OF pos,
            END OF ty_row.
     TYPES tt_rows TYPE STANDARD TABLE OF ty_row WITH DEFAULT KEY.
*          ^^^^^^^ definition scip-abap abap basic . ZCL_STRUCT_DEMO#TT_ROWS#
*                  kind Type
*                  display_name tt_rows
*                  documentation
*                  > ```abap
*                  > TYPES tt_rows TYPE STANDARD TABLE OF ty_row WITH DEFAULT KEY.
*                  > ```
*                                         ^^^^^^ reference scip-abap abap basic . ZCL_STRUCT_DEMO#TY_ROW#
     TYPES BEGIN OF ty_ext.
*                   ^^^^^^ definition scip-abap abap basic . ZCL_STRUCT_DEMO#TY_EXT#
*                          kind Type
*                          display_name ty_ext
*                          documentation
*                          > ```abap
*                          > TYPES BEGIN OF ty_ext.
*                          > ```
     INCLUDE TYPE ty_point.
*                 ^^^^^^^^ reference scip-abap abap basic . ZCL_STRUCT_DEMO#TY_POINT#
     TYPES label TYPE string.
*          ^^^^^ definition scip-abap abap basic . ZCL_STRUCT_DEMO#TY_EXT#LABEL.
*                kind Field
*                display_name label
*                documentation
*                > ```abap
*                > TYPES label TYPE string.
*                > ```
     TYPES END OF ty_ext.
     DATA ms_last TYPE ty_row.
*         ^^^^^^^ definition scip-abap abap basic . ZCL_STRUCT_DEMO#MS_LAST.
*                 kind Field
*                 display_name ms_last
*                 documentation
*                 > ```abap
*                 > DATA ms_last TYPE ty_row.
*                 > ```
*                      ^^^^^^ reference scip-abap abap basic . ZCL_STRUCT_DEMO#TY_ROW#
     DATA mt_rows TYPE tt_rows.
*         ^^^^^^^ definition scip-abap abap basic . ZCL_STRUCT_DEMO#MT_ROWS.
*                 kind Field
*                 display_name mt_rows
*                 documentation
*                 > ```abap
*                 > DATA mt_rows TYPE tt_rows.
*                 > ```
*                      ^^^^^^^ reference scip-abap abap basic . ZCL_STRUCT_DEMO#TT_ROWS#
     METHODS run.
*            ^^^ definition scip-abap abap basic . ZCL_STRUCT_DEMO#RUN().
*                kind Method
*                display_name run
*                documentation
*                > ```abap
*                > METHODS run.
*                > ```
     METHODS first RETURNING VALUE(rs_row) TYPE ty_row.
*            ^^^^^ definition scip-abap abap basic . ZCL_STRUCT_DEMO#FIRST().
*                  kind Method
*                  display_name first
*                  documentation
*                  > ```abap
*                  > METHODS first RETURNING VALUE(rs_row) TYPE ty_row.
*                  > ```
*                                  ^^^^^^ definition scip-abap abap basic . ZCL_STRUCT_DEMO#FIRST().(RS_ROW)
*                                         kind Parameter
*                                         display_name rs_row
*                                         documentation
*                                         > ```abap
*                                         > METHODS first RETURNING VALUE(rs_row) TYPE ty_row.
*                                         > ```
*                                               ^^^^^^ reference scip-abap abap basic . ZCL_STRUCT_DEMO#TY_ROW#
 ENDCLASS.
 
 CLASS zcl_struct_demo IMPLEMENTATION.
*      ^^^^^^^^^^^^^^^ reference scip-abap abap basic . ZCL_STRUCT_DEMO#
*  ⌄ enclosing_range_start scip-abap abap basic . ZCL_STRUCT_DEMO#RUN().
   METHOD run.
*         ^^^ definition scip-abap abap basic . ZCL_STRUCT_DEMO#RUN().
*             kind Method
*             display_name run
*             documentation
*             > ```abap
*             > METHODS run.
*             > ```
     TYPES: BEGIN OF lty_local,
*                    ^^^^^^^^^ definition local 1
*                              kind Type
*                              display_name lty_local
*                              documentation
*                              > ```abap
*                              > TYPES BEGIN OF lty_local,
*                              > ```
              flag TYPE abap_bool,
*             ^^^^ definition local 12
*                  kind Field
*                  display_name flag
*                  documentation
*                  > ```abap
*                  > TYPES flag TYPE abap_bool,
*                  > ```
            END OF lty_local.
     DATA ls_local TYPE lty_local.
*         ^^^^^^^^ definition local 2
*                  kind Variable
*                  display_name ls_local
*                  documentation
*                  > ```abap
*                  > DATA ls_local TYPE lty_local.
*                  > ```
*                       ^^^^^^^^^ reference local 1
     DATA ls_row TYPE ty_row.
*         ^^^^^^ definition local 3
*                kind Variable
*                display_name ls_row
*                documentation
*                > ```abap
*                > DATA ls_row TYPE ty_row.
*                > ```
*                     ^^^^^^ reference scip-abap abap basic . ZCL_STRUCT_DEMO#TY_ROW#
     DATA ls_ext TYPE ty_ext.
*         ^^^^^^ definition local 4
*                kind Variable
*                display_name ls_ext
*                documentation
*                > ```abap
*                > DATA ls_ext TYPE ty_ext.
*                > ```
*                     ^^^^^^ reference scip-abap abap basic . ZCL_STRUCT_DEMO#TY_EXT#
     DATA ls_db TYPE zshape_row.
*         ^^^^^ definition local 5
*               kind Variable
*               display_name ls_db
*               documentation
*               > ```abap
*               > DATA ls_db TYPE zshape_row.
*               > ```
*                    ^^^^^^^^^^ reference scip-abap abap basic . ZSHAPE_ROW#
     DATA lr_row TYPE REF TO ty_row.
*         ^^^^^^ definition local 6
*                kind Variable
*                display_name lr_row
*                documentation
*                > ```abap
*                > DATA lr_row TYPE REF TO ty_row.
*                > ```
*                            ^^^^^^ reference scip-abap abap basic . ZCL_STRUCT_DEMO#TY_ROW#
     FIELD-SYMBOLS <ls_row> TYPE ty_row.
*                  ^^^^^^^^ definition local 7
*                           kind Variable
*                           display_name <ls_row>
*                           documentation
*                           > ```abap
*                           > FIELD-SYMBOLS <ls_row> TYPE ty_row.
*                           > ```
*                                ^^^^^^ reference scip-abap abap basic . ZCL_STRUCT_DEMO#TY_ROW#
 
     ls_local-flag = abap_true.
*    ^^^^^^^^ reference local 2
*             ^^^^ reference local 12
     ls_row-id = 1.
*    ^^^^^^ reference local 3
*           ^^ reference scip-abap abap basic . ZCL_STRUCT_DEMO#TY_ROW#ID.
     ls_row-pos-x = ls_row-pos-y.
*    ^^^^^^ reference local 3
*           ^^^ reference scip-abap abap basic . ZCL_STRUCT_DEMO#TY_ROW#POS.
*               ^ reference scip-abap abap basic . ZCL_STRUCT_DEMO#TY_ROW#POS.X.
*                   ^^^^^^ reference local 3
*                          ^^^ reference scip-abap abap basic . ZCL_STRUCT_DEMO#TY_ROW#POS.
*                              ^ reference scip-abap abap basic . ZCL_STRUCT_DEMO#TY_ROW#POS.Y.
     ls_ext-x = 1.
*    ^^^^^^ reference local 4
*           ^ reference scip-abap abap basic . ZCL_STRUCT_DEMO#TY_POINT#X.
     ls_ext-label = `ext`.
*    ^^^^^^ reference local 4
*           ^^^^^ reference scip-abap abap basic . ZCL_STRUCT_DEMO#TY_EXT#LABEL.
     ls_db-name = `circle`.
*    ^^^^^ reference local 5
*          ^^^^ reference scip-abap abap basic . ZSHAPE_ROW#NAME.
     me->ms_last-name = ls_row-name.
*        ^^^^^^^ reference scip-abap abap basic . ZCL_STRUCT_DEMO#MS_LAST.
*                ^^^^ reference scip-abap abap basic . ZCL_STRUCT_DEMO#TY_ROW#NAME.
*                       ^^^^^^ reference local 3
*                              ^^^^ reference scip-abap abap basic . ZCL_STRUCT_DEMO#TY_ROW#NAME.
     APPEND ls_row TO mt_rows.
*           ^^^^^^ reference local 3
*                     ^^^^^^^ reference scip-abap abap basic . ZCL_STRUCT_DEMO#MT_ROWS.
     LOOP AT mt_rows INTO DATA(ls_loop) WHERE id > 0.
*            ^^^^^^^ reference scip-abap abap basic . ZCL_STRUCT_DEMO#MT_ROWS.
*                              ^^^^^^^ definition local 8
*                                      kind Variable
*                                      display_name ls_loop
*                                      documentation
*                                      > ```abap
*                                      > LOOP AT mt_rows INTO DATA(ls_loop) WHERE id > 0.
*                                      > ```
*                                             ^^ reference scip-abap abap basic . ZCL_STRUCT_DEMO#TY_ROW#ID.
       ls_loop-name = ls_db-name.
*      ^^^^^^^ reference local 8
*              ^^^^ reference scip-abap abap basic . ZCL_STRUCT_DEMO#TY_ROW#NAME.
*                     ^^^^^ reference local 5
*                           ^^^^ reference scip-abap abap basic . ZSHAPE_ROW#NAME.
     ENDLOOP.
     LOOP AT mt_rows ASSIGNING <ls_row>.
*            ^^^^^^^ reference scip-abap abap basic . ZCL_STRUCT_DEMO#MT_ROWS.
*                              ^^^^^^^^ reference local 7
       <ls_row>-id = 2.
*      ^^^^^^^^ reference local 7
*               ^^ reference scip-abap abap basic . ZCL_STRUCT_DEMO#TY_ROW#ID.
     ENDLOOP.
     READ TABLE mt_rows INTO ls_row WITH KEY id = 1.
*               ^^^^^^^ reference scip-abap abap basic . ZCL_STRUCT_DEMO#MT_ROWS.
*                            ^^^^^^ reference local 3
*                                            ^^ reference scip-abap abap basic . ZCL_STRUCT_DEMO#TY_ROW#ID.
     SORT mt_rows BY name id.
*         ^^^^^^^ reference scip-abap abap basic . ZCL_STRUCT_DEMO#MT_ROWS.
*                    ^^^^ reference scip-abap abap basic . ZCL_STRUCT_DEMO#TY_ROW#NAME.
*                         ^^ reference scip-abap abap basic . ZCL_STRUCT_DEMO#TY_ROW#ID.
     DELETE mt_rows WHERE name IS INITIAL.
*           ^^^^^^^ reference scip-abap abap basic . ZCL_STRUCT_DEMO#MT_ROWS.
*                         ^^^^ reference scip-abap abap basic . ZCL_STRUCT_DEMO#TY_ROW#NAME.
     MODIFY mt_rows FROM ls_row TRANSPORTING name WHERE id = 1.
*           ^^^^^^^ reference scip-abap abap basic . ZCL_STRUCT_DEMO#MT_ROWS.
*                        ^^^^^^ reference local 3
*                                            ^^^^ reference scip-abap abap basic . ZCL_STRUCT_DEMO#TY_ROW#NAME.
*                                                       ^^ reference scip-abap abap basic . ZCL_STRUCT_DEMO#TY_ROW#ID.
     DELETE ADJACENT DUPLICATES FROM mt_rows COMPARING id.
*                                    ^^^^^^^ reference scip-abap abap basic . ZCL_STRUCT_DEMO#MT_ROWS.
*                                                      ^^ reference scip-abap abap basic . ZCL_STRUCT_DEMO#TY_ROW#ID.
     GET REFERENCE OF ls_row INTO lr_row.
*                     ^^^^^^ reference local 3
*                                 ^^^^^^ reference local 6
     lr_row->name = `ref`.
*    ^^^^^^ reference local 6
*            ^^^^ reference scip-abap abap basic . ZCL_STRUCT_DEMO#TY_ROW#NAME.
     ls_row = VALUE #( id = 3 name = `v` pos = VALUE #( x = 1 ) ).
*    ^^^^^^ reference local 3
*                      ^^ reference scip-abap abap basic . ZCL_STRUCT_DEMO#TY_ROW#ID.
*                             ^^^^ reference scip-abap abap basic . ZCL_STRUCT_DEMO#TY_ROW#NAME.
*                                        ^^^ reference scip-abap abap basic . ZCL_STRUCT_DEMO#TY_ROW#POS.
*                                                       ^ reference scip-abap abap basic . ZCL_STRUCT_DEMO#TY_ROW#POS.X.
     mt_rows = VALUE #( ( id = 4 ) ( id = 5 name = `w` ) ).
*    ^^^^^^^ reference scip-abap abap basic . ZCL_STRUCT_DEMO#MT_ROWS.
*                         ^^ reference scip-abap abap basic . ZCL_STRUCT_DEMO#TY_ROW#ID.
*                                    ^^ reference scip-abap abap basic . ZCL_STRUCT_DEMO#TY_ROW#ID.
*                                           ^^^^ reference scip-abap abap basic . ZCL_STRUCT_DEMO#TY_ROW#NAME.
     DATA(lv_name) = mt_rows[ id = 4 ]-name.
*         ^^^^^^^ definition local 9
*                 kind Variable
*                 display_name lv_name
*                 documentation
*                 > ```abap
*                 > DATA(lv_name) = mt_rows[ id = 4 ]-name.
*                 > ```
*                    ^^^^^^^ reference scip-abap abap basic . ZCL_STRUCT_DEMO#MT_ROWS.
*                             ^^ reference scip-abap abap basic . ZCL_STRUCT_DEMO#TY_ROW#ID.
*                                      ^^^^ reference scip-abap abap basic . ZCL_STRUCT_DEMO#TY_ROW#NAME.
     ls_row = CORRESPONDING #( ls_ext MAPPING id = x EXCEPT name ).
*    ^^^^^^ reference local 3
*                              ^^^^^^ reference local 4
*                                             ^^ reference scip-abap abap basic . ZCL_STRUCT_DEMO#TY_ROW#ID.
*                                                  ^ reference scip-abap abap basic . ZCL_STRUCT_DEMO#TY_POINT#X.
*                                                           ^^^^ reference scip-abap abap basic . ZCL_STRUCT_DEMO#TY_ROW#NAME.
     DATA(lv_first) = first( )-id.
*         ^^^^^^^^ definition local 10
*                  kind Variable
*                  display_name lv_first
*                  documentation
*                  > ```abap
*                  > DATA(lv_first) = first( )-id.
*                  > ```
*                     ^^^^^ reference scip-abap abap basic . ZCL_STRUCT_DEMO#FIRST().
*                              ^^ reference scip-abap abap basic . ZCL_STRUCT_DEMO#TY_ROW#ID.
     MOVE-CORRESPONDING ls_row TO ls_ext.
*                       ^^^^^^ reference local 3
*                                 ^^^^^^ reference local 4
   ENDMETHOD.
*           ⌃ enclosing_range_end scip-abap abap basic . ZCL_STRUCT_DEMO#RUN().
 
*  ⌄ enclosing_range_start scip-abap abap basic . ZCL_STRUCT_DEMO#FIRST().
   METHOD first.
*         ^^^^^ definition scip-abap abap basic . ZCL_STRUCT_DEMO#FIRST().
*               kind Method
*               display_name first
*               documentation
*               > ```abap
*               > METHODS first RETURNING VALUE(rs_row) TYPE ty_row.
*               > ```
     rs_row-id = lines( mt_rows ).
*    ^^^^^^ reference scip-abap abap basic . ZCL_STRUCT_DEMO#FIRST().(RS_ROW)
*           ^^ reference scip-abap abap basic . ZCL_STRUCT_DEMO#TY_ROW#ID.
*                       ^^^^^^^ reference scip-abap abap basic . ZCL_STRUCT_DEMO#MT_ROWS.
   ENDMETHOD.
*           ⌃ enclosing_range_end scip-abap abap basic . ZCL_STRUCT_DEMO#FIRST().
 ENDCLASS.
 
