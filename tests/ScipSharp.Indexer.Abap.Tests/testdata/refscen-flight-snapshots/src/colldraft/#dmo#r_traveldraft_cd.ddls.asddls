*⌄ enclosing_range_start scip-abap abap refscen-flight . `/DMO/R_TRAVELDRAFT_CD`#
 @AccessControl.authorizationCheck: #MANDATORY
 
 @EndUserText.label: 'Draft Query View for /DMO/D_TRAVEL_CD'
 
 @Metadata.allowExtensions: true
 @Metadata.ignorePropagatedAnnotations: true
 
 define root view entity /DMO/R_TravelDraft_CD
*                        ^^^^^^^^^^^^^^^^^^^^^ definition scip-abap abap refscen-flight . `/DMO/R_TRAVELDRAFT_CD`#
*                                              kind Struct
*                                              display_name /DMO/R_TravelDraft_CD
*                                              documentation
*                                              > ```cds
*                                              > define root view entity /DMO/R_TravelDraft_CD
*                                              > ```
*                                              documentation
*                                              > Draft Query View for /DMO/D_TRAVEL_CD
   as select from /dmo/d_travel_cd
*                 ^^^^^^^^^^^^^^^^ reference scip-abap abap refscen-flight . `/DMO/D_TRAVEL_CD`#
 
 {
   key traveluuid                    as TravelUuid,
*      ^^^^^^^^^^ reference scip-abap abap refscen-flight . `/DMO/D_TRAVEL_CD`#TRAVELUUID.
*                                       ^^^^^^^^^^ definition scip-abap abap refscen-flight . `/DMO/R_TRAVELDRAFT_CD`#TRAVELUUID.
*                                                  kind Field
*                                                  display_name TravelUuid
*                                                  documentation
*                                                  > ```cds
*                                                  > key traveluuid as TravelUuid
*                                                  > ```
*                                                  relationship scip-abap abap refscen-flight . `/DMO/D_TRAVEL_CD`#TRAVELUUID. reference
 
       travelid                      as TravelId,
*      ^^^^^^^^ reference scip-abap abap refscen-flight . `/DMO/D_TRAVEL_CD`#TRAVELID.
*                                       ^^^^^^^^ definition scip-abap abap refscen-flight . `/DMO/R_TRAVELDRAFT_CD`#TRAVELID.
*                                                kind Field
*                                                display_name TravelId
*                                                documentation
*                                                > ```cds
*                                                > travelid as TravelId
*                                                > ```
*                                                relationship scip-abap abap refscen-flight . `/DMO/D_TRAVEL_CD`#TRAVELID. reference
       begindate                     as BeginDate,
*      ^^^^^^^^^ reference scip-abap abap refscen-flight . `/DMO/D_TRAVEL_CD`#BEGINDATE.
*                                       ^^^^^^^^^ definition scip-abap abap refscen-flight . `/DMO/R_TRAVELDRAFT_CD`#BEGINDATE.
*                                                 kind Field
*                                                 display_name BeginDate
*                                                 documentation
*                                                 > ```cds
*                                                 > begindate as BeginDate
*                                                 > ```
*                                                 relationship scip-abap abap refscen-flight . `/DMO/D_TRAVEL_CD`#BEGINDATE. reference
       enddate                       as EndDate,
*      ^^^^^^^ reference scip-abap abap refscen-flight . `/DMO/D_TRAVEL_CD`#ENDDATE.
*                                       ^^^^^^^ definition scip-abap abap refscen-flight . `/DMO/R_TRAVELDRAFT_CD`#ENDDATE.
*                                               kind Field
*                                               display_name EndDate
*                                               documentation
*                                               > ```cds
*                                               > enddate as EndDate
*                                               > ```
*                                               relationship scip-abap abap refscen-flight . `/DMO/D_TRAVEL_CD`#ENDDATE. reference
       @Semantics.amount.currencyCode: 'CurrencyCode'
*                                       ^^^^^^^^^^^^ reference scip-abap abap refscen-flight . `/DMO/R_TRAVELDRAFT_CD`#CURRENCYCODE.
       bookingfee                    as BookingFee,
*      ^^^^^^^^^^ reference scip-abap abap refscen-flight . `/DMO/D_TRAVEL_CD`#BOOKINGFEE.
*                                       ^^^^^^^^^^ definition scip-abap abap refscen-flight . `/DMO/R_TRAVELDRAFT_CD`#BOOKINGFEE.
*                                                  kind Field
*                                                  display_name BookingFee
*                                                  documentation
*                                                  > ```cds
*                                                  > bookingfee as BookingFee
*                                                  > ```
*                                                  relationship scip-abap abap refscen-flight . `/DMO/D_TRAVEL_CD`#BOOKINGFEE. reference
       currencycode                  as CurrencyCode,
*      ^^^^^^^^^^^^ reference scip-abap abap refscen-flight . `/DMO/D_TRAVEL_CD`#CURRENCYCODE.
*                                       ^^^^^^^^^^^^ definition scip-abap abap refscen-flight . `/DMO/R_TRAVELDRAFT_CD`#CURRENCYCODE.
*                                                    kind Field
*                                                    display_name CurrencyCode
*                                                    documentation
*                                                    > ```cds
*                                                    > currencycode as CurrencyCode
*                                                    > ```
*                                                    relationship scip-abap abap refscen-flight . `/DMO/D_TRAVEL_CD`#CURRENCYCODE. reference
       description                   as Description,
*      ^^^^^^^^^^^ reference scip-abap abap refscen-flight . `/DMO/D_TRAVEL_CD`#DESCRIPTION.
*                                       ^^^^^^^^^^^ definition scip-abap abap refscen-flight . `/DMO/R_TRAVELDRAFT_CD`#DESCRIPTION.
*                                                   kind Field
*                                                   display_name Description
*                                                   documentation
*                                                   > ```cds
*                                                   > description as Description
*                                                   > ```
*                                                   relationship scip-abap abap refscen-flight . `/DMO/D_TRAVEL_CD`#DESCRIPTION. reference
       overallstatus                 as OverallStatus,
*      ^^^^^^^^^^^^^ reference scip-abap abap refscen-flight . `/DMO/D_TRAVEL_CD`#OVERALLSTATUS.
*                                       ^^^^^^^^^^^^^ definition scip-abap abap refscen-flight . `/DMO/R_TRAVELDRAFT_CD`#OVERALLSTATUS.
*                                                     kind Field
*                                                     display_name OverallStatus
*                                                     documentation
*                                                     > ```cds
*                                                     > overallstatus as OverallStatus
*                                                     > ```
*                                                     relationship scip-abap abap refscen-flight . `/DMO/D_TRAVEL_CD`#OVERALLSTATUS. reference
       localcreatedby                as LocalCreatedBy,
*      ^^^^^^^^^^^^^^ reference scip-abap abap refscen-flight . `/DMO/D_TRAVEL_CD`#LOCALCREATEDBY.
*                                       ^^^^^^^^^^^^^^ definition scip-abap abap refscen-flight . `/DMO/R_TRAVELDRAFT_CD`#LOCALCREATEDBY.
*                                                      kind Field
*                                                      display_name LocalCreatedBy
*                                                      documentation
*                                                      > ```cds
*                                                      > localcreatedby as LocalCreatedBy
*                                                      > ```
*                                                      relationship scip-abap abap refscen-flight . `/DMO/D_TRAVEL_CD`#LOCALCREATEDBY. reference
       localcreatedat                as LocalCreatedAt,
*      ^^^^^^^^^^^^^^ reference scip-abap abap refscen-flight . `/DMO/D_TRAVEL_CD`#LOCALCREATEDAT.
*                                       ^^^^^^^^^^^^^^ definition scip-abap abap refscen-flight . `/DMO/R_TRAVELDRAFT_CD`#LOCALCREATEDAT.
*                                                      kind Field
*                                                      display_name LocalCreatedAt
*                                                      documentation
*                                                      > ```cds
*                                                      > localcreatedat as LocalCreatedAt
*                                                      > ```
*                                                      relationship scip-abap abap refscen-flight . `/DMO/D_TRAVEL_CD`#LOCALCREATEDAT. reference
       locallastchangedby            as LocalLastChangedBy,
*      ^^^^^^^^^^^^^^^^^^ reference scip-abap abap refscen-flight . `/DMO/D_TRAVEL_CD`#LOCALLASTCHANGEDBY.
*                                       ^^^^^^^^^^^^^^^^^^ definition scip-abap abap refscen-flight . `/DMO/R_TRAVELDRAFT_CD`#LOCALLASTCHANGEDBY.
*                                                          kind Field
*                                                          display_name LocalLastChangedBy
*                                                          documentation
*                                                          > ```cds
*                                                          > locallastchangedby as LocalLastChangedBy
*                                                          > ```
*                                                          relationship scip-abap abap refscen-flight . `/DMO/D_TRAVEL_CD`#LOCALLASTCHANGEDBY. reference
       locallastchangedat            as LocalLastChangedAt,
*      ^^^^^^^^^^^^^^^^^^ reference scip-abap abap refscen-flight . `/DMO/D_TRAVEL_CD`#LOCALLASTCHANGEDAT.
*                                       ^^^^^^^^^^^^^^^^^^ definition scip-abap abap refscen-flight . `/DMO/R_TRAVELDRAFT_CD`#LOCALLASTCHANGEDAT.
*                                                          kind Field
*                                                          display_name LocalLastChangedAt
*                                                          documentation
*                                                          > ```cds
*                                                          > locallastchangedat as LocalLastChangedAt
*                                                          > ```
*                                                          relationship scip-abap abap refscen-flight . `/DMO/D_TRAVEL_CD`#LOCALLASTCHANGEDAT. reference
       lastchangedat                 as LastChangedAt,
*      ^^^^^^^^^^^^^ reference scip-abap abap refscen-flight . `/DMO/D_TRAVEL_CD`#LASTCHANGEDAT.
*                                       ^^^^^^^^^^^^^ definition scip-abap abap refscen-flight . `/DMO/R_TRAVELDRAFT_CD`#LASTCHANGEDAT.
*                                                     kind Field
*                                                     display_name LastChangedAt
*                                                     documentation
*                                                     > ```cds
*                                                     > lastchangedat as LastChangedAt
*                                                     > ```
*                                                     relationship scip-abap abap refscen-flight . `/DMO/D_TRAVEL_CD`#LASTCHANGEDAT. reference
       draftentitycreationdatetime   as draftentitycreationdatetime,
*                                       ^^^^^^^^^^^^^^^^^^^^^^^^^^^ definition scip-abap abap refscen-flight . `/DMO/R_TRAVELDRAFT_CD`#DRAFTENTITYCREATIONDATETIME.
*                                                                   kind Field
*                                                                   display_name draftentitycreationdatetime
*                                                                   documentation
*                                                                   > ```cds
*                                                                   > draftentitycreationdatetime as draftentitycreationdatetime
*                                                                   > ```
       draftentitylastchangedatetime as draftentitylastchangedatetime,
*                                       ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^ definition scip-abap abap refscen-flight . `/DMO/R_TRAVELDRAFT_CD`#DRAFTENTITYLASTCHANGEDATETIME.
*                                                                     kind Field
*                                                                     display_name draftentitylastchangedatetime
*                                                                     documentation
*                                                                     > ```cds
*                                                                     > draftentitylastchangedatetime as draftentitylastchangedatetime
*                                                                     > ```
       draftadministrativedatauuid   as draftadministrativedatauuid,
*                                       ^^^^^^^^^^^^^^^^^^^^^^^^^^^ definition scip-abap abap refscen-flight . `/DMO/R_TRAVELDRAFT_CD`#DRAFTADMINISTRATIVEDATAUUID.
*                                                                   kind Field
*                                                                   display_name draftadministrativedatauuid
*                                                                   documentation
*                                                                   > ```cds
*                                                                   > draftadministrativedatauuid as draftadministrativedatauuid
*                                                                   > ```
       draftentityoperationcode      as draftentityoperationcode,
*                                       ^^^^^^^^^^^^^^^^^^^^^^^^ definition scip-abap abap refscen-flight . `/DMO/R_TRAVELDRAFT_CD`#DRAFTENTITYOPERATIONCODE.
*                                                                kind Field
*                                                                display_name draftentityoperationcode
*                                                                documentation
*                                                                > ```cds
*                                                                > draftentityoperationcode as draftentityoperationcode
*                                                                > ```
       hasactiveentity               as hasactiveentity,
*                                       ^^^^^^^^^^^^^^^ definition scip-abap abap refscen-flight . `/DMO/R_TRAVELDRAFT_CD`#HASACTIVEENTITY.
*                                                       kind Field
*                                                       display_name hasactiveentity
*                                                       documentation
*                                                       > ```cds
*                                                       > hasactiveentity as hasactiveentity
*                                                       > ```
       draftfieldchanges             as draftfieldchanges
*                                       ^^^^^^^^^^^^^^^^^ definition scip-abap abap refscen-flight . `/DMO/R_TRAVELDRAFT_CD`#DRAFTFIELDCHANGES.
*                                                         kind Field
*                                                         display_name draftfieldchanges
*                                                         documentation
*                                                         > ```cds
*                                                         > draftfieldchanges as draftfieldchanges
*                                                         > ```
 }
*⌃ enclosing_range_end scip-abap abap refscen-flight . `/DMO/R_TRAVELDRAFT_CD`#
 
