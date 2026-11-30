 CLASS zcl_rap100_gen_data_sol DEFINITION
*      ^^^^^^^^^^^^^^^^^^^^^^^ definition scip-abap abap rap100 . ZCL_RAP100_GEN_DATA_SOL#
*                              kind Class
*                              display_name zcl_rap100_gen_data_sol
*                              documentation
*                              > ```abap
*                              > CLASS zcl_rap100_gen_data_sol DEFINITION PUBLIC FINAL CREATE PUBLIC .
*                              > ```
*                              relationship scip-abap abap . . IF_OO_ADT_CLASSRUN# implementation reference
 PUBLIC
   FINAL
   CREATE PUBLIC .
 
   PUBLIC SECTION.
 
     INTERFACES if_oo_adt_classrun.
*               ^^^^^^^^^^^^^^^^^^ reference scip-abap abap . . IF_OO_ADT_CLASSRUN#
   PROTECTED SECTION.
   PRIVATE SECTION.
 ENDCLASS.
 
 CLASS zcl_rap100_gen_data_sol IMPLEMENTATION.
*      ^^^^^^^^^^^^^^^^^^^^^^^ reference scip-abap abap rap100 . ZCL_RAP100_GEN_DATA_SOL#
 
*  ⌄ enclosing_range_start scip-abap abap rap100 . ZCL_RAP100_GEN_DATA_SOL#`IF_OO_ADT_CLASSRUN~MAIN`().
   METHOD if_oo_adt_classrun~main.
*                            ^^^^ definition scip-abap abap rap100 . ZCL_RAP100_GEN_DATA_SOL#`IF_OO_ADT_CLASSRUN~MAIN`().
*                                 kind Method
*                                 display_name if_oo_adt_classrun~main
*                                 relationship scip-abap abap . . IF_OO_ADT_CLASSRUN#MAIN(). implementation reference
     DATA:
       group_id   TYPE string VALUE 'sol',
*      ^^^^^^^^ definition local 0
*               kind Variable
*               display_name group_id
*               documentation
*               > ```abap
*               > DATA group_id TYPE string VALUE 'sol',
*               > ```
       attachment TYPE /dmo/attachment,
*      ^^^^^^^^^^ definition local 1
*                 kind Variable
*                 display_name attachment
*                 documentation
*                 > ```abap
*                 > DATA attachment TYPE /dmo/attachment,
*                 > ```
*                      ^^^^^^^^^^^^^^^ reference scip-abap abap . . `/DMO/ATTACHMENT`#
       file_name  TYPE /dmo/filename,
*      ^^^^^^^^^ definition local 2
*                kind Variable
*                display_name file_name
*                documentation
*                > ```abap
*                > DATA file_name TYPE /dmo/filename,
*                > ```
*                      ^^^^^^^^^^^^^ reference scip-abap abap . . `/DMO/FILENAME`#
       mime_type  TYPE /dmo/mime_type.
*      ^^^^^^^^^ definition local 3
*                kind Variable
*                display_name mime_type
*                documentation
*                > ```abap
*                > DATA mime_type TYPE /dmo/mime_type.
*                > ```
*                      ^^^^^^^^^^^^^^ reference scip-abap abap . . `/DMO/MIME_TYPE`#
 
 *   clear data
     DELETE FROM zrap100_atravsol.
*                ^^^^^^^^^^^^^^^^ reference scip-abap abap rap100 . ZRAP100_ATRAVSOL#
 *    DELETE FROM zrap100_dtravsol.
 
     "insert travel demo data
     INSERT zrap100_atravsol  FROM (
*           ^^^^^^^^^^^^^^^^ reference scip-abap abap rap100 . ZRAP100_ATRAVSOL#
         SELECT
           FROM /dmo/travel AS travel
           FIELDS
             travel~travel_id        AS travel_id,
             travel~agency_id        AS agency_id,
             travel~customer_id      AS customer_id,
             travel~begin_date       AS begin_date,
             travel~end_date         AS end_date,
             travel~booking_fee      AS booking_fee,
             travel~total_price      AS total_price,
             travel~currency_code    AS currency_code,
             travel~description      AS description,
             CASE travel~status    "[N(New) | P(Planned) | B(Booked) | X(Cancelled)]
               WHEN 'N' THEN 'O'
               WHEN 'P' THEN 'O'
               WHEN 'B' THEN 'A'
               ELSE 'X'
             END                     AS overall_status,
             @attachment             AS attachment,
             @mime_type              AS mime_type,
             @file_name              AS file_name,
             travel~createdby        AS created_by,
             travel~createdat        AS created_at,
             travel~lastchangedby    AS last_changed_by,
             travel~lastchangedat    AS last_changed_at,
             travel~lastchangedat    AS local_last_changed_at
             ORDER BY travel_id UP TO 10 ROWS
       ).
     COMMIT WORK.
     out->write( |[RAP100] Demo data generated for table ZRAP100_ATRAV{ group_id }. | ).
*                                                                       ^^^^^^^^ reference local 0
   ENDMETHOD.
*           ⌃ enclosing_range_end scip-abap abap rap100 . ZCL_RAP100_GEN_DATA_SOL#`IF_OO_ADT_CLASSRUN~MAIN`().
 ENDCLASS.
 
 
