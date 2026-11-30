*⌄ enclosing_range_start scip-abap abap rap . ZC_RAP_BOOKING#
 @EndUserText.label: 'Booking projection'
 define view entity ZC_RAP_Booking
*                   ^^^^^^^^^^^^^^ definition scip-abap abap rap . ZC_RAP_BOOKING#
*                                  kind Struct
*                                  display_name ZC_RAP_Booking
*                                  documentation
*                                  > ```cds
*                                  > define view entity ZC_RAP_Booking
*                                  > ```
*                                  documentation
*                                  > Booking projection
   as projection on ZI_RAP_Booking
*                   ^^^^^^^^^^^^^^ reference scip-abap abap rap . ZI_RAP_BOOKING#
 {
   key TravelID,
*      ^^^^^^^^ definition scip-abap abap rap . ZC_RAP_BOOKING#TRAVELID.
*               kind Field
*               display_name TravelID
*               documentation
*               > ```cds
*               > key TravelID
*               > ```
*               documentation
*               > Type: n LENGTH 8
*               relationship scip-abap abap rap . ZI_RAP_BOOKING#TRAVELID. reference
*      ^^^^^^^^ reference scip-abap abap rap . ZI_RAP_BOOKING#TRAVELID.
   key BookingID,
*      ^^^^^^^^^ definition scip-abap abap rap . ZC_RAP_BOOKING#BOOKINGID.
*                kind Field
*                display_name BookingID
*                documentation
*                > ```cds
*                > key BookingID
*                > ```
*                documentation
*                > Type: n LENGTH 4
*                relationship scip-abap abap rap . ZI_RAP_BOOKING#BOOKINGID. reference
*      ^^^^^^^^^ reference scip-abap abap rap . ZI_RAP_BOOKING#BOOKINGID.
       BookingDate,
*      ^^^^^^^^^^^ definition scip-abap abap rap . ZC_RAP_BOOKING#BOOKINGDATE.
*                  kind Field
*                  display_name BookingDate
*                  documentation
*                  > ```cds
*                  > BookingDate
*                  > ```
*                  documentation
*                  > Type: d
*                  relationship scip-abap abap rap . ZI_RAP_BOOKING#BOOKINGDATE. reference
*      ^^^^^^^^^^^ reference scip-abap abap rap . ZI_RAP_BOOKING#BOOKINGDATE.
       CarrierID,
*      ^^^^^^^^^ definition scip-abap abap rap . ZC_RAP_BOOKING#CARRIERID.
*                kind Field
*                display_name CarrierID
*                documentation
*                > ```cds
*                > CarrierID
*                > ```
*                relationship scip-abap abap rap . ZI_RAP_BOOKING#CARRIERID. reference
*      ^^^^^^^^^ reference scip-abap abap rap . ZI_RAP_BOOKING#CARRIERID.
       FlightPrice,
*      ^^^^^^^^^^^ definition scip-abap abap rap . ZC_RAP_BOOKING#FLIGHTPRICE.
*                  kind Field
*                  display_name FlightPrice
*                  documentation
*                  > ```cds
*                  > FlightPrice
*                  > ```
*                  documentation
*                  > Type: p LENGTH 9 DECIMALS 0
*                  relationship scip-abap abap rap . ZI_RAP_BOOKING#FLIGHTPRICE. reference
*      ^^^^^^^^^^^ reference scip-abap abap rap . ZI_RAP_BOOKING#FLIGHTPRICE.
       CurrencyCode,
*      ^^^^^^^^^^^^ definition scip-abap abap rap . ZC_RAP_BOOKING#CURRENCYCODE.
*                   kind Field
*                   display_name CurrencyCode
*                   documentation
*                   > ```cds
*                   > CurrencyCode
*                   > ```
*                   documentation
*                   > Type: c LENGTH 5
*                   relationship scip-abap abap rap . ZI_RAP_BOOKING#CURRENCYCODE. reference
*      ^^^^^^^^^^^^ reference scip-abap abap rap . ZI_RAP_BOOKING#CURRENCYCODE.
       _Travel : redirected to parent ZC_RAP_Travel
*      ^^^^^^^ definition scip-abap abap rap . ZC_RAP_BOOKING#_TRAVEL.
*              kind Property
*              display_name _Travel
*              documentation
*              > ```cds
*              > _Travel : redirected to parent ZC_RAP_Travel
*              > ```
*              relationship scip-abap abap rap . ZI_RAP_BOOKING#_TRAVEL. reference
*      ^^^^^^^ reference scip-abap abap rap . ZI_RAP_BOOKING#_TRAVEL.
*                                     ^^^^^^^^^^^^^ reference scip-abap abap rap . ZC_RAP_TRAVEL#
 }
*⌃ enclosing_range_end scip-abap abap rap . ZC_RAP_BOOKING#
 
