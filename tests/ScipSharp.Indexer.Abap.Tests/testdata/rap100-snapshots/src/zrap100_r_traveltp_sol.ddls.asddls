*⌄ enclosing_range_start scip-abap abap rap100 . ZRAP100_R_TRAVELTP_SOL#
 @AccessControl.authorizationCheck: #CHECK
 @EndUserText.label: '##GENERATED ZRAP100_ATRAVSOL'
 define root view entity ZRAP100_R_TRAVELTP_SOL
*                        ^^^^^^^^^^^^^^^^^^^^^^ definition scip-abap abap rap100 . ZRAP100_R_TRAVELTP_SOL#
*                                               kind Struct
*                                               display_name ZRAP100_R_TRAVELTP_SOL
*                                               documentation
*                                               > ```cds
*                                               > define root view entity ZRAP100_R_TRAVELTP_SOL
*                                               > ```
*                                               documentation
*                                               > ##GENERATED ZRAP100_ATRAVSOL
   as select from zrap100_atravsol as Travel
*                 ^^^^^^^^^^^^^^^^ reference scip-abap abap rap100 . ZRAP100_ATRAVSOL#
   association [0..1] to /DMO/I_Agency            as _Agency        on $projection.AgencyID = _Agency.AgencyID
*                        ^^^^^^^^^^^^^ reference scip-abap abap . . `/DMO/I_AGENCY`#
*                                                    ^^^^^^^ definition scip-abap abap rap100 . ZRAP100_R_TRAVELTP_SOL#_AGENCY.
*                                                            kind Property
*                                                            display_name _Agency
*                                                            documentation
*                                                            > ```cds
*                                                            > association [0..1] to /DMO/I_Agency as _Agency on $projection.AgencyID = _Agency.AgencyID
*                                                            > ```
*                                                                                  ^^^^^^^^ reference scip-abap abap rap100 . ZRAP100_R_TRAVELTP_SOL#AGENCYID.
*                                                                                             ^^^^^^^ reference scip-abap abap rap100 . ZRAP100_R_TRAVELTP_SOL#_AGENCY.
*                                                                                                     ^^^^^^^^ reference scip-abap abap . . `/DMO/I_AGENCY`#AGENCYID.
 association [0..1] to /DMO/I_Customer          as _Customer      on $projection.CustomerID = _Customer.CustomerID
*                      ^^^^^^^^^^^^^^^ reference scip-abap abap . . `/DMO/I_CUSTOMER`#
*                                                  ^^^^^^^^^ definition scip-abap abap rap100 . ZRAP100_R_TRAVELTP_SOL#_CUSTOMER.
*                                                            kind Property
*                                                            display_name _Customer
*                                                            documentation
*                                                            > ```cds
*                                                            > association [0..1] to /DMO/I_Customer as _Customer on $projection.CustomerID = _Customer.CustomerID
*                                                            > ```
*                                                                                ^^^^^^^^^^ reference scip-abap abap rap100 . ZRAP100_R_TRAVELTP_SOL#CUSTOMERID.
*                                                                                             ^^^^^^^^^ reference scip-abap abap rap100 . ZRAP100_R_TRAVELTP_SOL#_CUSTOMER.
*                                                                                                       ^^^^^^^^^^ reference scip-abap abap . . `/DMO/I_CUSTOMER`#CUSTOMERID.
 association [1..1] to /DMO/I_Overall_Status_VH as _OverallStatus on $projection.OverallStatus = _OverallStatus.OverallStatus
*                      ^^^^^^^^^^^^^^^^^^^^^^^^ reference scip-abap abap . . `/DMO/I_OVERALL_STATUS_VH`#
*                                                  ^^^^^^^^^^^^^^ definition scip-abap abap rap100 . ZRAP100_R_TRAVELTP_SOL#_OVERALLSTATUS.
*                                                                 kind Property
*                                                                 display_name _OverallStatus
*                                                                 documentation
*                                                                 > ```cds
*                                                                 > association [1..1] to /DMO/I_Overall_Status_VH as _OverallStatus on $projection.OverallStatus = _OverallStatus.OverallStatus
*                                                                 > ```
*                                                                                ^^^^^^^^^^^^^ reference scip-abap abap rap100 . ZRAP100_R_TRAVELTP_SOL#OVERALLSTATUS.
*                                                                                                ^^^^^^^^^^^^^^ reference scip-abap abap rap100 . ZRAP100_R_TRAVELTP_SOL#_OVERALLSTATUS.
*                                                                                                               ^^^^^^^^^^^^^ reference scip-abap abap . . `/DMO/I_OVERALL_STATUS_VH`#OVERALLSTATUS.
 association [0..1] to I_Currency               as _Currency      on $projection.CurrencyCode = _Currency.Currency
*                      ^^^^^^^^^^ reference scip-abap abap . . I_CURRENCY#
*                                                  ^^^^^^^^^ definition scip-abap abap rap100 . ZRAP100_R_TRAVELTP_SOL#_CURRENCY.
*                                                            kind Property
*                                                            display_name _Currency
*                                                            documentation
*                                                            > ```cds
*                                                            > association [0..1] to I_Currency as _Currency on $projection.CurrencyCode = _Currency.Currency
*                                                            > ```
*                                                                                ^^^^^^^^^^^^ reference scip-abap abap rap100 . ZRAP100_R_TRAVELTP_SOL#CURRENCYCODE.
*                                                                                               ^^^^^^^^^ reference scip-abap abap rap100 . ZRAP100_R_TRAVELTP_SOL#_CURRENCY.
*                                                                                                         ^^^^^^^^ reference scip-abap abap . . I_CURRENCY#CURRENCY.
   
 {
   key travel_id as TravelID,
*      ^^^^^^^^^ reference scip-abap abap rap100 . ZRAP100_ATRAVSOL#TRAVEL_ID.
*                   ^^^^^^^^ definition scip-abap abap rap100 . ZRAP100_R_TRAVELTP_SOL#TRAVELID.
*                            kind Field
*                            display_name TravelID
*                            documentation
*                            > ```cds
*                            > key travel_id as TravelID
*                            > ```
*                            relationship scip-abap abap rap100 . ZRAP100_ATRAVSOL#TRAVEL_ID. reference
   agency_id as AgencyID,
*  ^^^^^^^^^ reference scip-abap abap rap100 . ZRAP100_ATRAVSOL#AGENCY_ID.
*               ^^^^^^^^ definition scip-abap abap rap100 . ZRAP100_R_TRAVELTP_SOL#AGENCYID.
*                        kind Field
*                        display_name AgencyID
*                        documentation
*                        > ```cds
*                        > agency_id as AgencyID
*                        > ```
*                        relationship scip-abap abap rap100 . ZRAP100_ATRAVSOL#AGENCY_ID. reference
   customer_id as CustomerID,
*  ^^^^^^^^^^^ reference scip-abap abap rap100 . ZRAP100_ATRAVSOL#CUSTOMER_ID.
*                 ^^^^^^^^^^ definition scip-abap abap rap100 . ZRAP100_R_TRAVELTP_SOL#CUSTOMERID.
*                            kind Field
*                            display_name CustomerID
*                            documentation
*                            > ```cds
*                            > customer_id as CustomerID
*                            > ```
*                            relationship scip-abap abap rap100 . ZRAP100_ATRAVSOL#CUSTOMER_ID. reference
   begin_date as BeginDate,
*  ^^^^^^^^^^ reference scip-abap abap rap100 . ZRAP100_ATRAVSOL#BEGIN_DATE.
*                ^^^^^^^^^ definition scip-abap abap rap100 . ZRAP100_R_TRAVELTP_SOL#BEGINDATE.
*                          kind Field
*                          display_name BeginDate
*                          documentation
*                          > ```cds
*                          > begin_date as BeginDate
*                          > ```
*                          relationship scip-abap abap rap100 . ZRAP100_ATRAVSOL#BEGIN_DATE. reference
   end_date as EndDate,
*  ^^^^^^^^ reference scip-abap abap rap100 . ZRAP100_ATRAVSOL#END_DATE.
*              ^^^^^^^ definition scip-abap abap rap100 . ZRAP100_R_TRAVELTP_SOL#ENDDATE.
*                      kind Field
*                      display_name EndDate
*                      documentation
*                      > ```cds
*                      > end_date as EndDate
*                      > ```
*                      relationship scip-abap abap rap100 . ZRAP100_ATRAVSOL#END_DATE. reference
   @Semantics.amount.currencyCode: 'CurrencyCode'
*                                   ^^^^^^^^^^^^ reference scip-abap abap rap100 . ZRAP100_R_TRAVELTP_SOL#CURRENCYCODE.
   booking_fee as BookingFee,
*  ^^^^^^^^^^^ reference scip-abap abap rap100 . ZRAP100_ATRAVSOL#BOOKING_FEE.
*                 ^^^^^^^^^^ definition scip-abap abap rap100 . ZRAP100_R_TRAVELTP_SOL#BOOKINGFEE.
*                            kind Field
*                            display_name BookingFee
*                            documentation
*                            > ```cds
*                            > booking_fee as BookingFee
*                            > ```
*                            relationship scip-abap abap rap100 . ZRAP100_ATRAVSOL#BOOKING_FEE. reference
   @Semantics.amount.currencyCode: 'CurrencyCode'
*                                   ^^^^^^^^^^^^ reference scip-abap abap rap100 . ZRAP100_R_TRAVELTP_SOL#CURRENCYCODE.
   total_price as TotalPrice,
*  ^^^^^^^^^^^ reference scip-abap abap rap100 . ZRAP100_ATRAVSOL#TOTAL_PRICE.
*                 ^^^^^^^^^^ definition scip-abap abap rap100 . ZRAP100_R_TRAVELTP_SOL#TOTALPRICE.
*                            kind Field
*                            display_name TotalPrice
*                            documentation
*                            > ```cds
*                            > total_price as TotalPrice
*                            > ```
*                            relationship scip-abap abap rap100 . ZRAP100_ATRAVSOL#TOTAL_PRICE. reference
   currency_code as CurrencyCode,
*  ^^^^^^^^^^^^^ reference scip-abap abap rap100 . ZRAP100_ATRAVSOL#CURRENCY_CODE.
*                   ^^^^^^^^^^^^ definition scip-abap abap rap100 . ZRAP100_R_TRAVELTP_SOL#CURRENCYCODE.
*                                kind Field
*                                display_name CurrencyCode
*                                documentation
*                                > ```cds
*                                > currency_code as CurrencyCode
*                                > ```
*                                relationship scip-abap abap rap100 . ZRAP100_ATRAVSOL#CURRENCY_CODE. reference
   description as Description,
*  ^^^^^^^^^^^ reference scip-abap abap rap100 . ZRAP100_ATRAVSOL#DESCRIPTION.
*                 ^^^^^^^^^^^ definition scip-abap abap rap100 . ZRAP100_R_TRAVELTP_SOL#DESCRIPTION.
*                             kind Field
*                             display_name Description
*                             documentation
*                             > ```cds
*                             > description as Description
*                             > ```
*                             relationship scip-abap abap rap100 . ZRAP100_ATRAVSOL#DESCRIPTION. reference
   overall_status as OverallStatus,
*  ^^^^^^^^^^^^^^ reference scip-abap abap rap100 . ZRAP100_ATRAVSOL#OVERALL_STATUS.
*                    ^^^^^^^^^^^^^ definition scip-abap abap rap100 . ZRAP100_R_TRAVELTP_SOL#OVERALLSTATUS.
*                                  kind Field
*                                  display_name OverallStatus
*                                  documentation
*                                  > ```cds
*                                  > overall_status as OverallStatus
*                                  > ```
*                                  relationship scip-abap abap rap100 . ZRAP100_ATRAVSOL#OVERALL_STATUS. reference
   @Semantics.largeObject: { mimeType: 'MimeType',   //case-sensitive
*                                       ^^^^^^^^ reference scip-abap abap rap100 . ZRAP100_R_TRAVELTP_SOL#MIMETYPE.
                        fileName: 'FileName',   //case-sensitive
*                                  ^^^^^^^^ reference scip-abap abap rap100 . ZRAP100_R_TRAVELTP_SOL#FILENAME.
                        acceptableMimeTypes: ['image/png', 'image/jpeg'],
                        contentDispositionPreference: #ATTACHMENT }
   attachment as Attachment,
*  ^^^^^^^^^^ reference scip-abap abap rap100 . ZRAP100_ATRAVSOL#ATTACHMENT.
*                ^^^^^^^^^^ definition scip-abap abap rap100 . ZRAP100_R_TRAVELTP_SOL#ATTACHMENT.
*                           kind Field
*                           display_name Attachment
*                           documentation
*                           > ```cds
*                           > attachment as Attachment
*                           > ```
*                           relationship scip-abap abap rap100 . ZRAP100_ATRAVSOL#ATTACHMENT. reference
   @Semantics.mimeType: true
   mime_type as MimeType,
*  ^^^^^^^^^ reference scip-abap abap rap100 . ZRAP100_ATRAVSOL#MIME_TYPE.
*               ^^^^^^^^ definition scip-abap abap rap100 . ZRAP100_R_TRAVELTP_SOL#MIMETYPE.
*                        kind Field
*                        display_name MimeType
*                        documentation
*                        > ```cds
*                        > mime_type as MimeType
*                        > ```
*                        relationship scip-abap abap rap100 . ZRAP100_ATRAVSOL#MIME_TYPE. reference
   file_name as FileName,
*  ^^^^^^^^^ reference scip-abap abap rap100 . ZRAP100_ATRAVSOL#FILE_NAME.
*               ^^^^^^^^ definition scip-abap abap rap100 . ZRAP100_R_TRAVELTP_SOL#FILENAME.
*                        kind Field
*                        display_name FileName
*                        documentation
*                        > ```cds
*                        > file_name as FileName
*                        > ```
*                        relationship scip-abap abap rap100 . ZRAP100_ATRAVSOL#FILE_NAME. reference
   @Semantics.user.createdBy: true
   created_by as CreatedBy,
*  ^^^^^^^^^^ reference scip-abap abap rap100 . ZRAP100_ATRAVSOL#CREATED_BY.
*                ^^^^^^^^^ definition scip-abap abap rap100 . ZRAP100_R_TRAVELTP_SOL#CREATEDBY.
*                          kind Field
*                          display_name CreatedBy
*                          documentation
*                          > ```cds
*                          > created_by as CreatedBy
*                          > ```
*                          relationship scip-abap abap rap100 . ZRAP100_ATRAVSOL#CREATED_BY. reference
   @Semantics.systemDateTime.createdAt: true
   created_at as CreatedAt,
*  ^^^^^^^^^^ reference scip-abap abap rap100 . ZRAP100_ATRAVSOL#CREATED_AT.
*                ^^^^^^^^^ definition scip-abap abap rap100 . ZRAP100_R_TRAVELTP_SOL#CREATEDAT.
*                          kind Field
*                          display_name CreatedAt
*                          documentation
*                          > ```cds
*                          > created_at as CreatedAt
*                          > ```
*                          relationship scip-abap abap rap100 . ZRAP100_ATRAVSOL#CREATED_AT. reference
   @Semantics.user.localInstanceLastChangedBy: true
   local_last_changed_by as LocalLastChangedBy,
*  ^^^^^^^^^^^^^^^^^^^^^ reference scip-abap abap rap100 . ZRAP100_ATRAVSOL#LOCAL_LAST_CHANGED_BY.
*                           ^^^^^^^^^^^^^^^^^^ definition scip-abap abap rap100 . ZRAP100_R_TRAVELTP_SOL#LOCALLASTCHANGEDBY.
*                                              kind Field
*                                              display_name LocalLastChangedBy
*                                              documentation
*                                              > ```cds
*                                              > local_last_changed_by as LocalLastChangedBy
*                                              > ```
*                                              relationship scip-abap abap rap100 . ZRAP100_ATRAVSOL#LOCAL_LAST_CHANGED_BY. reference
   @Semantics.systemDateTime.localInstanceLastChangedAt: true
   local_last_changed_at as LocalLastChangedAt,
*  ^^^^^^^^^^^^^^^^^^^^^ reference scip-abap abap rap100 . ZRAP100_ATRAVSOL#LOCAL_LAST_CHANGED_AT.
*                           ^^^^^^^^^^^^^^^^^^ definition scip-abap abap rap100 . ZRAP100_R_TRAVELTP_SOL#LOCALLASTCHANGEDAT.
*                                              kind Field
*                                              display_name LocalLastChangedAt
*                                              documentation
*                                              > ```cds
*                                              > local_last_changed_at as LocalLastChangedAt
*                                              > ```
*                                              relationship scip-abap abap rap100 . ZRAP100_ATRAVSOL#LOCAL_LAST_CHANGED_AT. reference
   @Semantics.systemDateTime.lastChangedAt: true
   last_changed_at as LastChangedAt,
*  ^^^^^^^^^^^^^^^ reference scip-abap abap rap100 . ZRAP100_ATRAVSOL#LAST_CHANGED_AT.
*                     ^^^^^^^^^^^^^ definition scip-abap abap rap100 . ZRAP100_R_TRAVELTP_SOL#LASTCHANGEDAT.
*                                   kind Field
*                                   display_name LastChangedAt
*                                   documentation
*                                   > ```cds
*                                   > last_changed_at as LastChangedAt
*                                   > ```
*                                   relationship scip-abap abap rap100 . ZRAP100_ATRAVSOL#LAST_CHANGED_AT. reference
 //public associations
 _Customer,
*^^^^^^^^^ reference scip-abap abap rap100 . ZRAP100_R_TRAVELTP_SOL#_CUSTOMER.
 _Agency,
*^^^^^^^ reference scip-abap abap rap100 . ZRAP100_R_TRAVELTP_SOL#_AGENCY.
 _OverallStatus,
*^^^^^^^^^^^^^^ reference scip-abap abap rap100 . ZRAP100_R_TRAVELTP_SOL#_OVERALLSTATUS.
 _Currency
*^^^^^^^^^ reference scip-abap abap rap100 . ZRAP100_R_TRAVELTP_SOL#_CURRENCY.
   
   
 }
*⌃ enclosing_range_end scip-abap abap rap100 . ZRAP100_R_TRAVELTP_SOL#
 
