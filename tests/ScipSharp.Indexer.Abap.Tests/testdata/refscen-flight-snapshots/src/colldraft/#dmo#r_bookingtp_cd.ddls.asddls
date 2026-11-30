*⌄ enclosing_range_start scip-abap abap refscen-flight . `/DMO/R_BOOKINGTP_CD`#
 @AccessControl.authorizationCheck: #MANDATORY
 
 @EndUserText.label: 'Booking View Entity Coll. Draft RefScen'
 
 @Metadata.ignorePropagatedAnnotations: true
 
 define view entity /DMO/R_BookingTP_CD
*                   ^^^^^^^^^^^^^^^^^^^ definition scip-abap abap refscen-flight . `/DMO/R_BOOKINGTP_CD`#
*                                       kind Struct
*                                       display_name /DMO/R_BookingTP_CD
*                                       documentation
*                                       > ```cds
*                                       > define view entity /DMO/R_BookingTP_CD
*                                       > ```
*                                       documentation
*                                       > Booking View Entity Coll. Draft RefScen
   as select from /dmo/a_book_cd
*                 ^^^^^^^^^^^^^^ reference scip-abap abap refscen-flight . `/DMO/A_BOOK_CD`#
 
   association to parent /DMO/R_TravelTP_CD as _Travel on $projection.TravelUuid = _Travel.TravelUuid
*                        ^^^^^^^^^^^^^^^^^^ reference scip-abap abap refscen-flight . `/DMO/R_TRAVELTP_CD`#
*                                              ^^^^^^^ definition scip-abap abap refscen-flight . `/DMO/R_BOOKINGTP_CD`#_TRAVEL.
*                                                      kind Property
*                                                      display_name _Travel
*                                                      documentation
*                                                      > ```cds
*                                                      > association to parent /DMO/R_TravelTP_CD as _Travel on $projection.TravelUuid = _Travel.TravelUuid
*                                                      > ```
*                                                                     ^^^^^^^^^^ reference scip-abap abap refscen-flight . `/DMO/R_BOOKINGTP_CD`#TRAVELUUID.
*                                                                                  ^^^^^^^ reference scip-abap abap refscen-flight . `/DMO/R_BOOKINGTP_CD`#_TRAVEL.
*                                                                                          ^^^^^^^^^^ reference scip-abap abap refscen-flight . `/DMO/R_TRAVELTP_CD`#TRAVELUUID.
 
 {
   key booking_uuid  as BookingUuid,
*      ^^^^^^^^^^^^ reference scip-abap abap refscen-flight . `/DMO/A_BOOK_CD`#BOOKING_UUID.
*                       ^^^^^^^^^^^ definition scip-abap abap refscen-flight . `/DMO/R_BOOKINGTP_CD`#BOOKINGUUID.
*                                   kind Field
*                                   display_name BookingUuid
*                                   documentation
*                                   > ```cds
*                                   > key booking_uuid as BookingUuid
*                                   > ```
*                                   relationship scip-abap abap refscen-flight . `/DMO/A_BOOK_CD`#BOOKING_UUID. reference
 
       parent_uuid   as TravelUuid,
*      ^^^^^^^^^^^ reference scip-abap abap refscen-flight . `/DMO/A_BOOK_CD`#PARENT_UUID.
*                       ^^^^^^^^^^ definition scip-abap abap refscen-flight . `/DMO/R_BOOKINGTP_CD`#TRAVELUUID.
*                                  kind Field
*                                  display_name TravelUuid
*                                  documentation
*                                  > ```cds
*                                  > parent_uuid as TravelUuid
*                                  > ```
*                                  relationship scip-abap abap refscen-flight . `/DMO/A_BOOK_CD`#PARENT_UUID. reference
       booking_id    as BookingId,
*      ^^^^^^^^^^ reference scip-abap abap refscen-flight . `/DMO/A_BOOK_CD`#BOOKING_ID.
*                       ^^^^^^^^^ definition scip-abap abap refscen-flight . `/DMO/R_BOOKINGTP_CD`#BOOKINGID.
*                                 kind Field
*                                 display_name BookingId
*                                 documentation
*                                 > ```cds
*                                 > booking_id as BookingId
*                                 > ```
*                                 relationship scip-abap abap refscen-flight . `/DMO/A_BOOK_CD`#BOOKING_ID. reference
       booking_date  as BookingDate,
*      ^^^^^^^^^^^^ reference scip-abap abap refscen-flight . `/DMO/A_BOOK_CD`#BOOKING_DATE.
*                       ^^^^^^^^^^^ definition scip-abap abap refscen-flight . `/DMO/R_BOOKINGTP_CD`#BOOKINGDATE.
*                                   kind Field
*                                   display_name BookingDate
*                                   documentation
*                                   > ```cds
*                                   > booking_date as BookingDate
*                                   > ```
*                                   relationship scip-abap abap refscen-flight . `/DMO/A_BOOK_CD`#BOOKING_DATE. reference
       flight_date   as FlightDate,
*      ^^^^^^^^^^^ reference scip-abap abap refscen-flight . `/DMO/A_BOOK_CD`#FLIGHT_DATE.
*                       ^^^^^^^^^^ definition scip-abap abap refscen-flight . `/DMO/R_BOOKINGTP_CD`#FLIGHTDATE.
*                                  kind Field
*                                  display_name FlightDate
*                                  documentation
*                                  > ```cds
*                                  > flight_date as FlightDate
*                                  > ```
*                                  relationship scip-abap abap refscen-flight . `/DMO/A_BOOK_CD`#FLIGHT_DATE. reference
 
       @Semantics.amount.currencyCode: 'CurrencyCode'
*                                       ^^^^^^^^^^^^ reference scip-abap abap refscen-flight . `/DMO/R_BOOKINGTP_CD`#CURRENCYCODE.
       flight_price  as FlightPrice,
*      ^^^^^^^^^^^^ reference scip-abap abap refscen-flight . `/DMO/A_BOOK_CD`#FLIGHT_PRICE.
*                       ^^^^^^^^^^^ definition scip-abap abap refscen-flight . `/DMO/R_BOOKINGTP_CD`#FLIGHTPRICE.
*                                   kind Field
*                                   display_name FlightPrice
*                                   documentation
*                                   > ```cds
*                                   > flight_price as FlightPrice
*                                   > ```
*                                   relationship scip-abap abap refscen-flight . `/DMO/A_BOOK_CD`#FLIGHT_PRICE. reference
 
       currency_code as CurrencyCode,
*      ^^^^^^^^^^^^^ reference scip-abap abap refscen-flight . `/DMO/A_BOOK_CD`#CURRENCY_CODE.
*                       ^^^^^^^^^^^^ definition scip-abap abap refscen-flight . `/DMO/R_BOOKINGTP_CD`#CURRENCYCODE.
*                                    kind Field
*                                    display_name CurrencyCode
*                                    documentation
*                                    > ```cds
*                                    > currency_code as CurrencyCode
*                                    > ```
*                                    relationship scip-abap abap refscen-flight . `/DMO/A_BOOK_CD`#CURRENCY_CODE. reference
 
       /* Associations */
       _Travel
*      ^^^^^^^ reference scip-abap abap refscen-flight . `/DMO/R_BOOKINGTP_CD`#_TRAVEL.
 }
*⌃ enclosing_range_end scip-abap abap refscen-flight . `/DMO/R_BOOKINGTP_CD`#
 
