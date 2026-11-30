*⌄ enclosing_range_start scip-abap abap refscen-flight . `/DMO/C_TRAVELTP_CD`#
 @AccessControl.authorizationCheck: #MANDATORY
 
 @EndUserText.label: 'Travel Projection View with CollDraft'
 
 @Metadata.allowExtensions: true
 @Metadata.ignorePropagatedAnnotations: true
 
 @ObjectModel.semanticKey: [ 'TravelId' ]
*                             ^^^^^^^^ reference scip-abap abap refscen-flight . `/DMO/C_TRAVELTP_CD`#TRAVELID.
 
 @Search.searchable: true
 
 define root view entity /DMO/C_TravelTP_CD
*                        ^^^^^^^^^^^^^^^^^^ definition scip-abap abap refscen-flight . `/DMO/C_TRAVELTP_CD`#
*                                           kind Struct
*                                           display_name /DMO/C_TravelTP_CD
*                                           documentation
*                                           > ```cds
*                                           > define root view entity /DMO/C_TravelTP_CD
*                                           > ```
*                                           documentation
*                                           > Travel Projection View with CollDraft
   provider contract transactional_query
   as projection on /DMO/R_TravelTP_CD
*                   ^^^^^^^^^^^^^^^^^^ reference scip-abap abap refscen-flight . `/DMO/R_TRAVELTP_CD`#
 
 {
   key TravelUuid,
*      ^^^^^^^^^^ definition scip-abap abap refscen-flight . `/DMO/C_TRAVELTP_CD`#TRAVELUUID.
*                 kind Field
*                 display_name TravelUuid
*                 documentation
*                 > ```cds
*                 > key TravelUuid
*                 > ```
*                 relationship scip-abap abap refscen-flight . `/DMO/R_TRAVELTP_CD`#TRAVELUUID. reference
*      ^^^^^^^^^^ reference scip-abap abap refscen-flight . `/DMO/R_TRAVELTP_CD`#TRAVELUUID.
 
       @Search.defaultSearchElement: true
       TravelId,
*      ^^^^^^^^ definition scip-abap abap refscen-flight . `/DMO/C_TRAVELTP_CD`#TRAVELID.
*               kind Field
*               display_name TravelId
*               documentation
*               > ```cds
*               > TravelId
*               > ```
*               relationship scip-abap abap refscen-flight . `/DMO/R_TRAVELTP_CD`#TRAVELID. reference
*      ^^^^^^^^ reference scip-abap abap refscen-flight . `/DMO/R_TRAVELTP_CD`#TRAVELID.
 
       BeginDate,
*      ^^^^^^^^^ definition scip-abap abap refscen-flight . `/DMO/C_TRAVELTP_CD`#BEGINDATE.
*                kind Field
*                display_name BeginDate
*                documentation
*                > ```cds
*                > BeginDate
*                > ```
*                relationship scip-abap abap refscen-flight . `/DMO/R_TRAVELTP_CD`#BEGINDATE. reference
*      ^^^^^^^^^ reference scip-abap abap refscen-flight . `/DMO/R_TRAVELTP_CD`#BEGINDATE.
       EndDate,
*      ^^^^^^^ definition scip-abap abap refscen-flight . `/DMO/C_TRAVELTP_CD`#ENDDATE.
*              kind Field
*              display_name EndDate
*              documentation
*              > ```cds
*              > EndDate
*              > ```
*              relationship scip-abap abap refscen-flight . `/DMO/R_TRAVELTP_CD`#ENDDATE. reference
*      ^^^^^^^ reference scip-abap abap refscen-flight . `/DMO/R_TRAVELTP_CD`#ENDDATE.
 
       @Semantics.amount.currencyCode: 'CurrencyCode'
*                                       ^^^^^^^^^^^^ reference scip-abap abap refscen-flight . `/DMO/C_TRAVELTP_CD`#CURRENCYCODE.
       BookingFee,
*      ^^^^^^^^^^ definition scip-abap abap refscen-flight . `/DMO/C_TRAVELTP_CD`#BOOKINGFEE.
*                 kind Field
*                 display_name BookingFee
*                 documentation
*                 > ```cds
*                 > BookingFee
*                 > ```
*                 relationship scip-abap abap refscen-flight . `/DMO/R_TRAVELTP_CD`#BOOKINGFEE. reference
*      ^^^^^^^^^^ reference scip-abap abap refscen-flight . `/DMO/R_TRAVELTP_CD`#BOOKINGFEE.
 
       @Consumption.valueHelpDefinition: [ { entity: { name: 'I_CurrencyStdVH', element: 'Currency' },
*                                                             ^^^^^^^^^^^^^^^ reference scip-abap abap . . I_CURRENCYSTDVH#
*                                                                                         ^^^^^^^^ reference scip-abap abap . . I_CURRENCYSTDVH#CURRENCY.
                                             useForValidation: true } ]
       CurrencyCode,
*      ^^^^^^^^^^^^ definition scip-abap abap refscen-flight . `/DMO/C_TRAVELTP_CD`#CURRENCYCODE.
*                   kind Field
*                   display_name CurrencyCode
*                   documentation
*                   > ```cds
*                   > CurrencyCode
*                   > ```
*                   relationship scip-abap abap refscen-flight . `/DMO/R_TRAVELTP_CD`#CURRENCYCODE. reference
*      ^^^^^^^^^^^^ reference scip-abap abap refscen-flight . `/DMO/R_TRAVELTP_CD`#CURRENCYCODE.
 
       Description,
*      ^^^^^^^^^^^ definition scip-abap abap refscen-flight . `/DMO/C_TRAVELTP_CD`#DESCRIPTION.
*                  kind Field
*                  display_name Description
*                  documentation
*                  > ```cds
*                  > Description
*                  > ```
*                  relationship scip-abap abap refscen-flight . `/DMO/R_TRAVELTP_CD`#DESCRIPTION. reference
*      ^^^^^^^^^^^ reference scip-abap abap refscen-flight . `/DMO/R_TRAVELTP_CD`#DESCRIPTION.
       OverallStatus,
*      ^^^^^^^^^^^^^ definition scip-abap abap refscen-flight . `/DMO/C_TRAVELTP_CD`#OVERALLSTATUS.
*                    kind Field
*                    display_name OverallStatus
*                    documentation
*                    > ```cds
*                    > OverallStatus
*                    > ```
*                    relationship scip-abap abap refscen-flight . `/DMO/R_TRAVELTP_CD`#OVERALLSTATUS. reference
*      ^^^^^^^^^^^^^ reference scip-abap abap refscen-flight . `/DMO/R_TRAVELTP_CD`#OVERALLSTATUS.
 
       @Semantics.systemDateTime.localInstanceLastChangedAt: true
       LocalLastChangedAt,
*      ^^^^^^^^^^^^^^^^^^ definition scip-abap abap refscen-flight . `/DMO/C_TRAVELTP_CD`#LOCALLASTCHANGEDAT.
*                         kind Field
*                         display_name LocalLastChangedAt
*                         documentation
*                         > ```cds
*                         > LocalLastChangedAt
*                         > ```
*                         relationship scip-abap abap refscen-flight . `/DMO/R_TRAVELTP_CD`#LOCALLASTCHANGEDAT. reference
*      ^^^^^^^^^^^^^^^^^^ reference scip-abap abap refscen-flight . `/DMO/R_TRAVELTP_CD`#LOCALLASTCHANGEDAT.
 
       /* Associations */
       _Booking : redirected to composition child /DMO/C_BookingTP_CD
*      ^^^^^^^^ definition scip-abap abap refscen-flight . `/DMO/C_TRAVELTP_CD`#_BOOKING.
*               kind Property
*               display_name _Booking
*               documentation
*               > ```cds
*               > _Booking : redirected to composition child /DMO/C_BookingTP_CD
*               > ```
*               relationship scip-abap abap refscen-flight . `/DMO/R_TRAVELTP_CD`#_BOOKING. reference
*      ^^^^^^^^ reference scip-abap abap refscen-flight . `/DMO/R_TRAVELTP_CD`#_BOOKING.
*                                                 ^^^^^^^^^^^^^^^^^^^ reference scip-abap abap refscen-flight . `/DMO/C_BOOKINGTP_CD`#
 }
*⌃ enclosing_range_end scip-abap abap refscen-flight . `/DMO/C_TRAVELTP_CD`#
 
