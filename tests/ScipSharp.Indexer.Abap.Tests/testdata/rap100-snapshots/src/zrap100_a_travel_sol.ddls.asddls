*⌄ enclosing_range_start scip-abap abap rap100 . ZRAP100_A_TRAVEL_SOL#
 @EndUserText.label: 'Abtract Entity for Travel'
 define abstract entity ZRAP100_A_TRAVEL_SOL
*                       ^^^^^^^^^^^^^^^^^^^^ definition scip-abap abap rap100 . ZRAP100_A_TRAVEL_SOL#
*                                            kind Struct
*                                            display_name ZRAP100_A_TRAVEL_SOL
*                                            documentation
*                                            > ```cds
*                                            > define abstract entity ZRAP100_A_TRAVEL_SOL
*                                            > ```
*                                            documentation
*                                            > Abtract Entity for Travel
 {
   travel_id      : /dmo/travel_id;
*  ^^^^^^^^^ definition scip-abap abap rap100 . ZRAP100_A_TRAVEL_SOL#TRAVEL_ID.
*            kind Field
*            display_name travel_id
*            documentation
*            > ```cds
*            > travel_id : /dmo/travel_id
*            > ```
*                   ^^^^^^^^^^^^^^ reference scip-abap abap . . `/DMO/TRAVEL_ID`#
   agency_id      : /dmo/agency_id;
*  ^^^^^^^^^ definition scip-abap abap rap100 . ZRAP100_A_TRAVEL_SOL#AGENCY_ID.
*            kind Field
*            display_name agency_id
*            documentation
*            > ```cds
*            > agency_id : /dmo/agency_id
*            > ```
*                   ^^^^^^^^^^^^^^ reference scip-abap abap . . `/DMO/AGENCY_ID`#
   customer_id    : /dmo/customer_id;
*  ^^^^^^^^^^^ definition scip-abap abap rap100 . ZRAP100_A_TRAVEL_SOL#CUSTOMER_ID.
*              kind Field
*              display_name customer_id
*              documentation
*              > ```cds
*              > customer_id : /dmo/customer_id
*              > ```
*                   ^^^^^^^^^^^^^^^^ reference scip-abap abap . . `/DMO/CUSTOMER_ID`#
   overall_status : /dmo/overall_status;
*  ^^^^^^^^^^^^^^ definition scip-abap abap rap100 . ZRAP100_A_TRAVEL_SOL#OVERALL_STATUS.
*                 kind Field
*                 display_name overall_status
*                 documentation
*                 > ```cds
*                 > overall_status : /dmo/overall_status
*                 > ```
*                   ^^^^^^^^^^^^^^^^^^^ reference scip-abap abap . . `/DMO/OVERALL_STATUS`#
   description    : /dmo/description;
*  ^^^^^^^^^^^ definition scip-abap abap rap100 . ZRAP100_A_TRAVEL_SOL#DESCRIPTION.
*              kind Field
*              display_name description
*              documentation
*              > ```cds
*              > description : /dmo/description
*              > ```
*                   ^^^^^^^^^^^^^^^^ reference scip-abap abap . . `/DMO/DESCRIPTION`#
   @Semantics.amount.currencyCode: 'currency_code'
*                                   ^^^^^^^^^^^^^ reference scip-abap abap rap100 . ZRAP100_A_TRAVEL_SOL#CURRENCY_CODE.
   total_price    : /dmo/total_price;
*  ^^^^^^^^^^^ definition scip-abap abap rap100 . ZRAP100_A_TRAVEL_SOL#TOTAL_PRICE.
*              kind Field
*              display_name total_price
*              documentation
*              > ```cds
*              > total_price : /dmo/total_price
*              > ```
*                   ^^^^^^^^^^^^^^^^ reference scip-abap abap . . `/DMO/TOTAL_PRICE`#
   currency_code  : /dmo/currency_code;
*  ^^^^^^^^^^^^^ definition scip-abap abap rap100 . ZRAP100_A_TRAVEL_SOL#CURRENCY_CODE.
*                kind Field
*                display_name currency_code
*                documentation
*                > ```cds
*                > currency_code : /dmo/currency_code
*                > ```
*                   ^^^^^^^^^^^^^^^^^^ reference scip-abap abap . . `/DMO/CURRENCY_CODE`#
   begin_date     : /dmo/begin_date;
*  ^^^^^^^^^^ definition scip-abap abap rap100 . ZRAP100_A_TRAVEL_SOL#BEGIN_DATE.
*             kind Field
*             display_name begin_date
*             documentation
*             > ```cds
*             > begin_date : /dmo/begin_date
*             > ```
*                   ^^^^^^^^^^^^^^^ reference scip-abap abap . . `/DMO/BEGIN_DATE`#
   end_date       : /dmo/end_date;
*  ^^^^^^^^ definition scip-abap abap rap100 . ZRAP100_A_TRAVEL_SOL#END_DATE.
*           kind Field
*           display_name end_date
*           documentation
*           > ```cds
*           > end_date : /dmo/end_date
*           > ```
*                   ^^^^^^^^^^^^^ reference scip-abap abap . . `/DMO/END_DATE`#
   email_address  : /dmo/email_address;
*  ^^^^^^^^^^^^^ definition scip-abap abap rap100 . ZRAP100_A_TRAVEL_SOL#EMAIL_ADDRESS.
*                kind Field
*                display_name email_address
*                documentation
*                > ```cds
*                > email_address : /dmo/email_address
*                > ```
*                   ^^^^^^^^^^^^^^^^^^ reference scip-abap abap . . `/DMO/EMAIL_ADDRESS`#
 }
*⌃ enclosing_range_end scip-abap abap rap100 . ZRAP100_A_TRAVEL_SOL#
 
