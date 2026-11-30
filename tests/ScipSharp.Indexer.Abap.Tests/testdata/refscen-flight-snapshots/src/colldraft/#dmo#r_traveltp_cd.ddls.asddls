*⌄ enclosing_range_start scip-abap abap refscen-flight . `/DMO/R_TRAVELTP_CD`#
 @AccessControl.authorizationCheck: #MANDATORY
 
 @EndUserText.label: 'Travel View Entity Coll. Draft RefScen'
 
 @Metadata.ignorePropagatedAnnotations: true
 
 define root view entity /DMO/R_TravelTP_CD
*                        ^^^^^^^^^^^^^^^^^^ definition scip-abap abap refscen-flight . `/DMO/R_TRAVELTP_CD`#
*                                           kind Struct
*                                           display_name /DMO/R_TravelTP_CD
*                                           documentation
*                                           > ```cds
*                                           > define root view entity /DMO/R_TravelTP_CD
*                                           > ```
*                                           documentation
*                                           > Travel View Entity Coll. Draft RefScen
   as select from /dmo/a_travel_cd
*                 ^^^^^^^^^^^^^^^^ reference scip-abap abap refscen-flight . `/DMO/A_TRAVEL_CD`#
 
   composition of exact one to many /DMO/R_BookingTP_CD as _Booking
*                                   ^^^^^^^^^^^^^^^^^^^ reference scip-abap abap refscen-flight . `/DMO/R_BOOKINGTP_CD`#
*                                                          ^^^^^^^^ definition scip-abap abap refscen-flight . `/DMO/R_TRAVELTP_CD`#_BOOKING.
*                                                                   kind Property
*                                                                   display_name _Booking
*                                                                   documentation
*                                                                   > ```cds
*                                                                   > composition of exact one to many /DMO/R_BookingTP_CD as _Booking
*                                                                   > ```
 
 {
   key travel_uuid           as TravelUuid,
*      ^^^^^^^^^^^ reference scip-abap abap refscen-flight . `/DMO/A_TRAVEL_CD`#TRAVEL_UUID.
*                               ^^^^^^^^^^ definition scip-abap abap refscen-flight . `/DMO/R_TRAVELTP_CD`#TRAVELUUID.
*                                          kind Field
*                                          display_name TravelUuid
*                                          documentation
*                                          > ```cds
*                                          > key travel_uuid as TravelUuid
*                                          > ```
*                                          relationship scip-abap abap refscen-flight . `/DMO/A_TRAVEL_CD`#TRAVEL_UUID. reference
 
       travel_id             as TravelId,
*      ^^^^^^^^^ reference scip-abap abap refscen-flight . `/DMO/A_TRAVEL_CD`#TRAVEL_ID.
*                               ^^^^^^^^ definition scip-abap abap refscen-flight . `/DMO/R_TRAVELTP_CD`#TRAVELID.
*                                        kind Field
*                                        display_name TravelId
*                                        documentation
*                                        > ```cds
*                                        > travel_id as TravelId
*                                        > ```
*                                        relationship scip-abap abap refscen-flight . `/DMO/A_TRAVEL_CD`#TRAVEL_ID. reference
       begin_date            as BeginDate,
*      ^^^^^^^^^^ reference scip-abap abap refscen-flight . `/DMO/A_TRAVEL_CD`#BEGIN_DATE.
*                               ^^^^^^^^^ definition scip-abap abap refscen-flight . `/DMO/R_TRAVELTP_CD`#BEGINDATE.
*                                         kind Field
*                                         display_name BeginDate
*                                         documentation
*                                         > ```cds
*                                         > begin_date as BeginDate
*                                         > ```
*                                         relationship scip-abap abap refscen-flight . `/DMO/A_TRAVEL_CD`#BEGIN_DATE. reference
       end_date              as EndDate,
*      ^^^^^^^^ reference scip-abap abap refscen-flight . `/DMO/A_TRAVEL_CD`#END_DATE.
*                               ^^^^^^^ definition scip-abap abap refscen-flight . `/DMO/R_TRAVELTP_CD`#ENDDATE.
*                                       kind Field
*                                       display_name EndDate
*                                       documentation
*                                       > ```cds
*                                       > end_date as EndDate
*                                       > ```
*                                       relationship scip-abap abap refscen-flight . `/DMO/A_TRAVEL_CD`#END_DATE. reference
 
       @Semantics.amount.currencyCode: 'CurrencyCode'
*                                       ^^^^^^^^^^^^ reference scip-abap abap refscen-flight . `/DMO/R_TRAVELTP_CD`#CURRENCYCODE.
       booking_fee           as BookingFee,
*      ^^^^^^^^^^^ reference scip-abap abap refscen-flight . `/DMO/A_TRAVEL_CD`#BOOKING_FEE.
*                               ^^^^^^^^^^ definition scip-abap abap refscen-flight . `/DMO/R_TRAVELTP_CD`#BOOKINGFEE.
*                                          kind Field
*                                          display_name BookingFee
*                                          documentation
*                                          > ```cds
*                                          > booking_fee as BookingFee
*                                          > ```
*                                          relationship scip-abap abap refscen-flight . `/DMO/A_TRAVEL_CD`#BOOKING_FEE. reference
 
       currency_code         as CurrencyCode,
*      ^^^^^^^^^^^^^ reference scip-abap abap refscen-flight . `/DMO/A_TRAVEL_CD`#CURRENCY_CODE.
*                               ^^^^^^^^^^^^ definition scip-abap abap refscen-flight . `/DMO/R_TRAVELTP_CD`#CURRENCYCODE.
*                                            kind Field
*                                            display_name CurrencyCode
*                                            documentation
*                                            > ```cds
*                                            > currency_code as CurrencyCode
*                                            > ```
*                                            relationship scip-abap abap refscen-flight . `/DMO/A_TRAVEL_CD`#CURRENCY_CODE. reference
       description           as Description,
*      ^^^^^^^^^^^ reference scip-abap abap refscen-flight . `/DMO/A_TRAVEL_CD`#DESCRIPTION.
*                               ^^^^^^^^^^^ definition scip-abap abap refscen-flight . `/DMO/R_TRAVELTP_CD`#DESCRIPTION.
*                                           kind Field
*                                           display_name Description
*                                           documentation
*                                           > ```cds
*                                           > description as Description
*                                           > ```
*                                           relationship scip-abap abap refscen-flight . `/DMO/A_TRAVEL_CD`#DESCRIPTION. reference
       overall_status        as OverallStatus,
*      ^^^^^^^^^^^^^^ reference scip-abap abap refscen-flight . `/DMO/A_TRAVEL_CD`#OVERALL_STATUS.
*                               ^^^^^^^^^^^^^ definition scip-abap abap refscen-flight . `/DMO/R_TRAVELTP_CD`#OVERALLSTATUS.
*                                             kind Field
*                                             display_name OverallStatus
*                                             documentation
*                                             > ```cds
*                                             > overall_status as OverallStatus
*                                             > ```
*                                             relationship scip-abap abap refscen-flight . `/DMO/A_TRAVEL_CD`#OVERALL_STATUS. reference
 
       @Semantics.user.createdBy: true
       local_created_by      as LocalCreatedBy,
*      ^^^^^^^^^^^^^^^^ reference scip-abap abap refscen-flight . `/DMO/A_TRAVEL_CD`#LOCAL_CREATED_BY.
*                               ^^^^^^^^^^^^^^ definition scip-abap abap refscen-flight . `/DMO/R_TRAVELTP_CD`#LOCALCREATEDBY.
*                                              kind Field
*                                              display_name LocalCreatedBy
*                                              documentation
*                                              > ```cds
*                                              > local_created_by as LocalCreatedBy
*                                              > ```
*                                              relationship scip-abap abap refscen-flight . `/DMO/A_TRAVEL_CD`#LOCAL_CREATED_BY. reference
 
       @Semantics.systemDateTime.createdAt: true
       local_created_at      as LocalCreatedAt,
*      ^^^^^^^^^^^^^^^^ reference scip-abap abap refscen-flight . `/DMO/A_TRAVEL_CD`#LOCAL_CREATED_AT.
*                               ^^^^^^^^^^^^^^ definition scip-abap abap refscen-flight . `/DMO/R_TRAVELTP_CD`#LOCALCREATEDAT.
*                                              kind Field
*                                              display_name LocalCreatedAt
*                                              documentation
*                                              > ```cds
*                                              > local_created_at as LocalCreatedAt
*                                              > ```
*                                              relationship scip-abap abap refscen-flight . `/DMO/A_TRAVEL_CD`#LOCAL_CREATED_AT. reference
 
       @Semantics.user.localInstanceLastChangedBy: true
       local_last_changed_by as LocalLastChangedBy,
*      ^^^^^^^^^^^^^^^^^^^^^ reference scip-abap abap refscen-flight . `/DMO/A_TRAVEL_CD`#LOCAL_LAST_CHANGED_BY.
*                               ^^^^^^^^^^^^^^^^^^ definition scip-abap abap refscen-flight . `/DMO/R_TRAVELTP_CD`#LOCALLASTCHANGEDBY.
*                                                  kind Field
*                                                  display_name LocalLastChangedBy
*                                                  documentation
*                                                  > ```cds
*                                                  > local_last_changed_by as LocalLastChangedBy
*                                                  > ```
*                                                  relationship scip-abap abap refscen-flight . `/DMO/A_TRAVEL_CD`#LOCAL_LAST_CHANGED_BY. reference
 
       @Semantics.systemDateTime.localInstanceLastChangedAt: true
       local_last_changed_at as LocalLastChangedAt,
*      ^^^^^^^^^^^^^^^^^^^^^ reference scip-abap abap refscen-flight . `/DMO/A_TRAVEL_CD`#LOCAL_LAST_CHANGED_AT.
*                               ^^^^^^^^^^^^^^^^^^ definition scip-abap abap refscen-flight . `/DMO/R_TRAVELTP_CD`#LOCALLASTCHANGEDAT.
*                                                  kind Field
*                                                  display_name LocalLastChangedAt
*                                                  documentation
*                                                  > ```cds
*                                                  > local_last_changed_at as LocalLastChangedAt
*                                                  > ```
*                                                  relationship scip-abap abap refscen-flight . `/DMO/A_TRAVEL_CD`#LOCAL_LAST_CHANGED_AT. reference
 
       @Semantics.systemDateTime.lastChangedAt: true
       last_changed_at       as LastChangedAt,
*      ^^^^^^^^^^^^^^^ reference scip-abap abap refscen-flight . `/DMO/A_TRAVEL_CD`#LAST_CHANGED_AT.
*                               ^^^^^^^^^^^^^ definition scip-abap abap refscen-flight . `/DMO/R_TRAVELTP_CD`#LASTCHANGEDAT.
*                                             kind Field
*                                             display_name LastChangedAt
*                                             documentation
*                                             > ```cds
*                                             > last_changed_at as LastChangedAt
*                                             > ```
*                                             relationship scip-abap abap refscen-flight . `/DMO/A_TRAVEL_CD`#LAST_CHANGED_AT. reference
 
       /* Associations */
       _Booking
*      ^^^^^^^^ reference scip-abap abap refscen-flight . `/DMO/R_TRAVELTP_CD`#_BOOKING.
 }
*⌃ enclosing_range_end scip-abap abap refscen-flight . `/DMO/R_TRAVELTP_CD`#
 
