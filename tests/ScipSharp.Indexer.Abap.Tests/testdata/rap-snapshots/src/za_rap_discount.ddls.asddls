*⌄ enclosing_range_start scip-abap abap rap . ZA_RAP_DISCOUNT#
 @EndUserText.label: 'Discount parameter'
 define abstract entity ZA_RAP_Discount
*                       ^^^^^^^^^^^^^^^ definition scip-abap abap rap . ZA_RAP_DISCOUNT#
*                                       kind Struct
*                                       display_name ZA_RAP_Discount
*                                       documentation
*                                       > ```cds
*                                       > define abstract entity ZA_RAP_Discount
*                                       > ```
*                                       documentation
*                                       > Discount parameter
 {
   discount_percent : abap.int1;
*  ^^^^^^^^^^^^^^^^ definition scip-abap abap rap . ZA_RAP_DISCOUNT#DISCOUNT_PERCENT.
*                   kind Field
*                   display_name discount_percent
*                   documentation
*                   > ```cds
*                   > discount_percent : abap.int1
*                   > ```
   reason           : abap.char(40);
*  ^^^^^^ definition scip-abap abap rap . ZA_RAP_DISCOUNT#REASON.
*         kind Field
*         display_name reason
*         documentation
*         > ```cds
*         > reason : abap.char(40)
*         > ```
 }
*⌃ enclosing_range_end scip-abap abap rap . ZA_RAP_DISCOUNT#
 
