*⌄ enclosing_range_start scip-abap abap rap . ZCE_RAP_FLIGHTS#
 @EndUserText.label: 'Flights (custom entity)'
 @ObjectModel.query.implementedBy: 'ABAP:ZCL_RAP_FLIGHT_QUERY'
 define custom entity ZCE_RAP_Flights
*                     ^^^^^^^^^^^^^^^ definition scip-abap abap rap . ZCE_RAP_FLIGHTS#
*                                     kind Struct
*                                     display_name ZCE_RAP_Flights
*                                     documentation
*                                     > ```cds
*                                     > define custom entity ZCE_RAP_Flights
*                                     > ```
*                                     documentation
*                                     > Flights (custom entity)
 {
   key CarrierID  : /dmo/carrier_id;
*      ^^^^^^^^^ definition scip-abap abap rap . ZCE_RAP_FLIGHTS#CARRIERID.
*                kind Field
*                display_name CarrierID
*                documentation
*                > ```cds
*                > key CarrierID : /dmo/carrier_id
*                > ```
*                   ^^^^^^^^^^^^^^^ reference scip-abap abap . . `/DMO/CARRIER_ID`#
   key ConnectionID : abap.numc(4);
*      ^^^^^^^^^^^^ definition scip-abap abap rap . ZCE_RAP_FLIGHTS#CONNECTIONID.
*                   kind Field
*                   display_name ConnectionID
*                   documentation
*                   > ```cds
*                   > key ConnectionID : abap.numc(4)
*                   > ```
       Price      : abap.curr(16,2);
*      ^^^^^ definition scip-abap abap rap . ZCE_RAP_FLIGHTS#PRICE.
*            kind Field
*            display_name Price
*            documentation
*            > ```cds
*            > Price : abap.curr(16,2)
*            > ```
       _Travel    : association to ZI_RAP_Travel on _Travel.TravelID = $projection.CarrierID;
*      ^^^^^^^ definition scip-abap abap rap . ZCE_RAP_FLIGHTS#_TRAVEL.
*              kind Property
*              display_name _Travel
*              documentation
*              > ```cds
*              > association to ZI_RAP_Travel on _Travel.TravelID = $projection.CarrierID
*              > ```
*                                  ^^^^^^^^^^^^^ reference scip-abap abap rap . ZI_RAP_TRAVEL#
*                                                   ^^^^^^^ reference scip-abap abap rap . ZCE_RAP_FLIGHTS#_TRAVEL.
*                                                           ^^^^^^^^ reference scip-abap abap rap . ZI_RAP_TRAVEL#TRAVELID.
*                                                                                  ^^^^^^^^^ reference scip-abap abap rap . ZCE_RAP_FLIGHTS#CARRIERID.
 }
*⌃ enclosing_range_end scip-abap abap rap . ZCE_RAP_FLIGHTS#
 
