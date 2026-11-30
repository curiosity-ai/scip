*⌄ enclosing_range_start scip-abap abap refscen-flight . `/DMO/C_BOOKINGTP_CD`#
 @AccessControl.authorizationCheck: #MANDATORY
 
 @EndUserText.label: 'Booking Projection View with CollDraft'
 
 @Metadata.allowExtensions: true
 @Metadata.ignorePropagatedAnnotations: true
 
 @ObjectModel.semanticKey: [ 'BookingId' ]
*                             ^^^^^^^^^ reference scip-abap abap refscen-flight . `/DMO/C_BOOKINGTP_CD`#BOOKINGID.
 
 @Search.searchable: true
 
 define view entity /DMO/C_BookingTP_CD
*                   ^^^^^^^^^^^^^^^^^^^ definition scip-abap abap refscen-flight . `/DMO/C_BOOKINGTP_CD`#
*                                       kind Struct
*                                       display_name /DMO/C_BookingTP_CD
*                                       documentation
*                                       > ```cds
*                                       > define view entity /DMO/C_BookingTP_CD
*                                       > ```
*                                       documentation
*                                       > Booking Projection View with CollDraft
   as projection on /DMO/R_BookingTP_CD
*                   ^^^^^^^^^^^^^^^^^^^ reference scip-abap abap refscen-flight . `/DMO/R_BOOKINGTP_CD`#
 
 {
   key BookingUuid,
*      ^^^^^^^^^^^ definition scip-abap abap refscen-flight . `/DMO/C_BOOKINGTP_CD`#BOOKINGUUID.
*                  kind Field
*                  display_name BookingUuid
*                  documentation
*                  > ```cds
*                  > key BookingUuid
*                  > ```
*                  relationship scip-abap abap refscen-flight . `/DMO/R_BOOKINGTP_CD`#BOOKINGUUID. reference
*      ^^^^^^^^^^^ reference scip-abap abap refscen-flight . `/DMO/R_BOOKINGTP_CD`#BOOKINGUUID.
 
       TravelUuid,
*      ^^^^^^^^^^ definition scip-abap abap refscen-flight . `/DMO/C_BOOKINGTP_CD`#TRAVELUUID.
*                 kind Field
*                 display_name TravelUuid
*                 documentation
*                 > ```cds
*                 > TravelUuid
*                 > ```
*                 relationship scip-abap abap refscen-flight . `/DMO/R_BOOKINGTP_CD`#TRAVELUUID. reference
*      ^^^^^^^^^^ reference scip-abap abap refscen-flight . `/DMO/R_BOOKINGTP_CD`#TRAVELUUID.
 
       @Search.defaultSearchElement: true
       BookingId,
*      ^^^^^^^^^ definition scip-abap abap refscen-flight . `/DMO/C_BOOKINGTP_CD`#BOOKINGID.
*                kind Field
*                display_name BookingId
*                documentation
*                > ```cds
*                > BookingId
*                > ```
*                relationship scip-abap abap refscen-flight . `/DMO/R_BOOKINGTP_CD`#BOOKINGID. reference
*      ^^^^^^^^^ reference scip-abap abap refscen-flight . `/DMO/R_BOOKINGTP_CD`#BOOKINGID.
 
       BookingDate,
*      ^^^^^^^^^^^ definition scip-abap abap refscen-flight . `/DMO/C_BOOKINGTP_CD`#BOOKINGDATE.
*                  kind Field
*                  display_name BookingDate
*                  documentation
*                  > ```cds
*                  > BookingDate
*                  > ```
*                  relationship scip-abap abap refscen-flight . `/DMO/R_BOOKINGTP_CD`#BOOKINGDATE. reference
*      ^^^^^^^^^^^ reference scip-abap abap refscen-flight . `/DMO/R_BOOKINGTP_CD`#BOOKINGDATE.
       FlightDate,
*      ^^^^^^^^^^ definition scip-abap abap refscen-flight . `/DMO/C_BOOKINGTP_CD`#FLIGHTDATE.
*                 kind Field
*                 display_name FlightDate
*                 documentation
*                 > ```cds
*                 > FlightDate
*                 > ```
*                 relationship scip-abap abap refscen-flight . `/DMO/R_BOOKINGTP_CD`#FLIGHTDATE. reference
*      ^^^^^^^^^^ reference scip-abap abap refscen-flight . `/DMO/R_BOOKINGTP_CD`#FLIGHTDATE.
 
       @Semantics.amount.currencyCode: 'CurrencyCode'
*                                       ^^^^^^^^^^^^ reference scip-abap abap refscen-flight . `/DMO/C_BOOKINGTP_CD`#CURRENCYCODE.
       FlightPrice,
*      ^^^^^^^^^^^ definition scip-abap abap refscen-flight . `/DMO/C_BOOKINGTP_CD`#FLIGHTPRICE.
*                  kind Field
*                  display_name FlightPrice
*                  documentation
*                  > ```cds
*                  > FlightPrice
*                  > ```
*                  relationship scip-abap abap refscen-flight . `/DMO/R_BOOKINGTP_CD`#FLIGHTPRICE. reference
*      ^^^^^^^^^^^ reference scip-abap abap refscen-flight . `/DMO/R_BOOKINGTP_CD`#FLIGHTPRICE.
 
       @Consumption.valueHelpDefinition: [ { entity: { name: 'I_CurrencyStdVH', element: 'Currency' },
*                                                             ^^^^^^^^^^^^^^^ reference scip-abap abap . . I_CURRENCYSTDVH#
*                                                                                         ^^^^^^^^ reference scip-abap abap . . I_CURRENCYSTDVH#CURRENCY.
                                             useForValidation: true } ]
       CurrencyCode,
*      ^^^^^^^^^^^^ definition scip-abap abap refscen-flight . `/DMO/C_BOOKINGTP_CD`#CURRENCYCODE.
*                   kind Field
*                   display_name CurrencyCode
*                   documentation
*                   > ```cds
*                   > CurrencyCode
*                   > ```
*                   relationship scip-abap abap refscen-flight . `/DMO/R_BOOKINGTP_CD`#CURRENCYCODE. reference
*      ^^^^^^^^^^^^ reference scip-abap abap refscen-flight . `/DMO/R_BOOKINGTP_CD`#CURRENCYCODE.
 
       /* Associations */
       _Travel : redirected to parent /DMO/C_TravelTP_CD
*      ^^^^^^^ definition scip-abap abap refscen-flight . `/DMO/C_BOOKINGTP_CD`#_TRAVEL.
*              kind Property
*              display_name _Travel
*              documentation
*              > ```cds
*              > _Travel : redirected to parent /DMO/C_TravelTP_CD
*              > ```
*              relationship scip-abap abap refscen-flight . `/DMO/R_BOOKINGTP_CD`#_TRAVEL. reference
*      ^^^^^^^ reference scip-abap abap refscen-flight . `/DMO/R_BOOKINGTP_CD`#_TRAVEL.
*                                     ^^^^^^^^^^^^^^^^^^ reference scip-abap abap refscen-flight . `/DMO/C_TRAVELTP_CD`#
 }
*⌃ enclosing_range_end scip-abap abap refscen-flight . `/DMO/C_BOOKINGTP_CD`#
 
