*⌄ enclosing_range_start scip-abap abap rap . ZI_RAP_BOOKING#
 @EndUserText.label: 'Booking'
 define view entity ZI_RAP_Booking
*                   ^^^^^^^^^^^^^^ definition scip-abap abap rap . ZI_RAP_BOOKING#
*                                  kind Struct
*                                  display_name ZI_RAP_Booking
*                                  documentation
*                                  > ```cds
*                                  > define view entity ZI_RAP_Booking
*                                  > ```
*                                  documentation
*                                  > Booking
   as select from zrap_abooking
*                 ^^^^^^^^^^^^^ reference scip-abap abap rap . ZRAP_ABOOKING#
   association to parent ZI_RAP_Travel as _Travel on $projection.TravelID = _Travel.TravelID
*                        ^^^^^^^^^^^^^ reference scip-abap abap rap . ZI_RAP_TRAVEL#
*                                         ^^^^^^^ definition scip-abap abap rap . ZI_RAP_BOOKING#_TRAVEL.
*                                                 kind Property
*                                                 display_name _Travel
*                                                 documentation
*                                                 > ```cds
*                                                 > association to parent ZI_RAP_Travel as _Travel on $projection.TravelID = _Travel.TravelID
*                                                 > ```
*                                                                ^^^^^^^^ reference scip-abap abap rap . ZI_RAP_BOOKING#TRAVELID.
*                                                                           ^^^^^^^ reference scip-abap abap rap . ZI_RAP_BOOKING#_TRAVEL.
*                                                                                   ^^^^^^^^ reference scip-abap abap rap . ZI_RAP_TRAVEL#TRAVELID.
 {
   key travel_id as TravelID,
*      ^^^^^^^^^ reference scip-abap abap rap . ZRAP_ABOOKING#TRAVEL_ID.
*                   ^^^^^^^^ definition scip-abap abap rap . ZI_RAP_BOOKING#TRAVELID.
*                            kind Field
*                            display_name TravelID
*                            documentation
*                            > ```cds
*                            > key travel_id as TravelID
*                            > ```
*                            documentation
*                            > Type: n LENGTH 8
*                            relationship scip-abap abap rap . ZRAP_ABOOKING#TRAVEL_ID. reference
   key booking_id as BookingID,
*      ^^^^^^^^^^ reference scip-abap abap rap . ZRAP_ABOOKING#BOOKING_ID.
*                    ^^^^^^^^^ definition scip-abap abap rap . ZI_RAP_BOOKING#BOOKINGID.
*                              kind Field
*                              display_name BookingID
*                              documentation
*                              > ```cds
*                              > key booking_id as BookingID
*                              > ```
*                              documentation
*                              > Type: n LENGTH 4
*                              relationship scip-abap abap rap . ZRAP_ABOOKING#BOOKING_ID. reference
       booking_date as BookingDate,
*      ^^^^^^^^^^^^ reference scip-abap abap rap . ZRAP_ABOOKING#BOOKING_DATE.
*                      ^^^^^^^^^^^ definition scip-abap abap rap . ZI_RAP_BOOKING#BOOKINGDATE.
*                                  kind Field
*                                  display_name BookingDate
*                                  documentation
*                                  > ```cds
*                                  > booking_date as BookingDate
*                                  > ```
*                                  documentation
*                                  > Type: d
*                                  relationship scip-abap abap rap . ZRAP_ABOOKING#BOOKING_DATE. reference
       carrier_id as CarrierID,
*      ^^^^^^^^^^ reference scip-abap abap rap . ZRAP_ABOOKING#CARRIER_ID.
*                    ^^^^^^^^^ definition scip-abap abap rap . ZI_RAP_BOOKING#CARRIERID.
*                              kind Field
*                              display_name CarrierID
*                              documentation
*                              > ```cds
*                              > carrier_id as CarrierID
*                              > ```
*                              relationship scip-abap abap rap . ZRAP_ABOOKING#CARRIER_ID. reference
       @Semantics.amount.currencyCode: 'CurrencyCode'
*                                       ^^^^^^^^^^^^ reference scip-abap abap rap . ZI_RAP_BOOKING#CURRENCYCODE.
       flight_price as FlightPrice,
*      ^^^^^^^^^^^^ reference scip-abap abap rap . ZRAP_ABOOKING#FLIGHT_PRICE.
*                      ^^^^^^^^^^^ definition scip-abap abap rap . ZI_RAP_BOOKING#FLIGHTPRICE.
*                                  kind Field
*                                  display_name FlightPrice
*                                  documentation
*                                  > ```cds
*                                  > flight_price as FlightPrice
*                                  > ```
*                                  documentation
*                                  > Type: p LENGTH 9 DECIMALS 0
*                                  relationship scip-abap abap rap . ZRAP_ABOOKING#FLIGHT_PRICE. reference
       currency_code as CurrencyCode,
*      ^^^^^^^^^^^^^ reference scip-abap abap rap . ZRAP_ABOOKING#CURRENCY_CODE.
*                       ^^^^^^^^^^^^ definition scip-abap abap rap . ZI_RAP_BOOKING#CURRENCYCODE.
*                                    kind Field
*                                    display_name CurrencyCode
*                                    documentation
*                                    > ```cds
*                                    > currency_code as CurrencyCode
*                                    > ```
*                                    documentation
*                                    > Type: c LENGTH 5
*                                    relationship scip-abap abap rap . ZRAP_ABOOKING#CURRENCY_CODE. reference
       _Travel
*      ^^^^^^^ reference scip-abap abap rap . ZI_RAP_BOOKING#_TRAVEL.
 }
*⌃ enclosing_range_end scip-abap abap rap . ZI_RAP_BOOKING#
 
