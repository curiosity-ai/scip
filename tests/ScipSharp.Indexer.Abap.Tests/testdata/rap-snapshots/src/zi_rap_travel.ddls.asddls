*⌄ enclosing_range_start scip-abap abap rap . ZI_RAP_TRAVEL#
 @AccessControl.authorizationCheck: #CHECK
 @EndUserText.label: 'Travel'
 define root view entity ZI_RAP_Travel
*                        ^^^^^^^^^^^^^ definition scip-abap abap rap . ZI_RAP_TRAVEL#
*                                      kind Struct
*                                      display_name ZI_RAP_Travel
*                                      documentation
*                                      > ```cds
*                                      > define root view entity ZI_RAP_Travel
*                                      > ```
*                                      documentation
*                                      > Travel
   as select from zrap_atravel as Travel
*                 ^^^^^^^^^^^^ reference scip-abap abap rap . ZRAP_ATRAVEL#
   composition [0..*] of ZI_RAP_Booking as _Booking
*                        ^^^^^^^^^^^^^^ reference scip-abap abap rap . ZI_RAP_BOOKING#
*                                          ^^^^^^^^ definition scip-abap abap rap . ZI_RAP_TRAVEL#_BOOKING.
*                                                   kind Property
*                                                   display_name _Booking
*                                                   documentation
*                                                   > ```cds
*                                                   > composition [0..*] of ZI_RAP_Booking as _Booking
*                                                   > ```
   association [0..1] to ZI_RAP_Agency as _Agency on $projection.AgencyID = _Agency.AgencyID
*                        ^^^^^^^^^^^^^ reference scip-abap abap rap . ZI_RAP_AGENCY#
*                                         ^^^^^^^ definition scip-abap abap rap . ZI_RAP_TRAVEL#_AGENCY.
*                                                 kind Property
*                                                 display_name _Agency
*                                                 documentation
*                                                 > ```cds
*                                                 > association [0..1] to ZI_RAP_Agency as _Agency on $projection.AgencyID = _Agency.AgencyID
*                                                 > ```
*                                                                ^^^^^^^^ reference scip-abap abap rap . ZI_RAP_TRAVEL#AGENCYID.
*                                                                           ^^^^^^^ reference scip-abap abap rap . ZI_RAP_TRAVEL#_AGENCY.
*                                                                                   ^^^^^^^^ reference scip-abap abap rap . ZI_RAP_AGENCY#AGENCYID.
   association [0..1] to I_Currency as _Currency on $projection.CurrencyCode = _Currency.Currency
*                        ^^^^^^^^^^ reference scip-abap abap . . I_CURRENCY#
*                                      ^^^^^^^^^ definition scip-abap abap rap . ZI_RAP_TRAVEL#_CURRENCY.
*                                                kind Property
*                                                display_name _Currency
*                                                documentation
*                                                > ```cds
*                                                > association [0..1] to I_Currency as _Currency on $projection.CurrencyCode = _Currency.Currency
*                                                > ```
*                                                               ^^^^^^^^^^^^ reference scip-abap abap rap . ZI_RAP_TRAVEL#CURRENCYCODE.
*                                                                              ^^^^^^^^^ reference scip-abap abap rap . ZI_RAP_TRAVEL#_CURRENCY.
*                                                                                        ^^^^^^^^ reference scip-abap abap . . I_CURRENCY#CURRENCY.
 {
   key travel_id as TravelID,
*      ^^^^^^^^^ reference scip-abap abap rap . ZRAP_ATRAVEL#TRAVEL_ID.
*                   ^^^^^^^^ definition scip-abap abap rap . ZI_RAP_TRAVEL#TRAVELID.
*                            kind Field
*                            display_name TravelID
*                            documentation
*                            > ```cds
*                            > key travel_id as TravelID
*                            > ```
*                            documentation
*                            > Type: n LENGTH 8
*                            relationship scip-abap abap rap . ZRAP_ATRAVEL#TRAVEL_ID. reference
       agency_id as AgencyID,
*      ^^^^^^^^^ reference scip-abap abap rap . ZRAP_ATRAVEL#AGENCY_ID.
*                   ^^^^^^^^ definition scip-abap abap rap . ZI_RAP_TRAVEL#AGENCYID.
*                            kind Field
*                            display_name AgencyID
*                            documentation
*                            > ```cds
*                            > agency_id as AgencyID
*                            > ```
*                            relationship scip-abap abap rap . ZRAP_ATRAVEL#AGENCY_ID. reference
       customer_id as CustomerID,
*      ^^^^^^^^^^^ reference scip-abap abap rap . ZRAP_ATRAVEL#CUSTOMER_ID.
*                     ^^^^^^^^^^ definition scip-abap abap rap . ZI_RAP_TRAVEL#CUSTOMERID.
*                                kind Field
*                                display_name CustomerID
*                                documentation
*                                > ```cds
*                                > customer_id as CustomerID
*                                > ```
*                                relationship scip-abap abap rap . ZRAP_ATRAVEL#CUSTOMER_ID. reference
       begin_date as BeginDate,
*      ^^^^^^^^^^ reference scip-abap abap rap . ZRAP_ATRAVEL#BEGIN_DATE.
*                    ^^^^^^^^^ definition scip-abap abap rap . ZI_RAP_TRAVEL#BEGINDATE.
*                              kind Field
*                              display_name BeginDate
*                              documentation
*                              > ```cds
*                              > begin_date as BeginDate
*                              > ```
*                              documentation
*                              > Type: d
*                              relationship scip-abap abap rap . ZRAP_ATRAVEL#BEGIN_DATE. reference
       end_date as EndDate,
*      ^^^^^^^^ reference scip-abap abap rap . ZRAP_ATRAVEL#END_DATE.
*                  ^^^^^^^ definition scip-abap abap rap . ZI_RAP_TRAVEL#ENDDATE.
*                          kind Field
*                          display_name EndDate
*                          documentation
*                          > ```cds
*                          > end_date as EndDate
*                          > ```
*                          documentation
*                          > Type: d
*                          relationship scip-abap abap rap . ZRAP_ATRAVEL#END_DATE. reference
       @Semantics.amount.currencyCode: 'CurrencyCode'
*                                       ^^^^^^^^^^^^ reference scip-abap abap rap . ZI_RAP_TRAVEL#CURRENCYCODE.
       total_price as TotalPrice,
*      ^^^^^^^^^^^ reference scip-abap abap rap . ZRAP_ATRAVEL#TOTAL_PRICE.
*                     ^^^^^^^^^^ definition scip-abap abap rap . ZI_RAP_TRAVEL#TOTALPRICE.
*                                kind Field
*                                display_name TotalPrice
*                                documentation
*                                > ```cds
*                                > total_price as TotalPrice
*                                > ```
*                                documentation
*                                > Type: p LENGTH 9 DECIMALS 0
*                                relationship scip-abap abap rap . ZRAP_ATRAVEL#TOTAL_PRICE. reference
       currency_code as CurrencyCode,
*      ^^^^^^^^^^^^^ reference scip-abap abap rap . ZRAP_ATRAVEL#CURRENCY_CODE.
*                       ^^^^^^^^^^^^ definition scip-abap abap rap . ZI_RAP_TRAVEL#CURRENCYCODE.
*                                    kind Field
*                                    display_name CurrencyCode
*                                    documentation
*                                    > ```cds
*                                    > currency_code as CurrencyCode
*                                    > ```
*                                    documentation
*                                    > Type: c LENGTH 5
*                                    relationship scip-abap abap rap . ZRAP_ATRAVEL#CURRENCY_CODE. reference
       @EndUserText.label: 'Travel description'
       description as Description,
*      ^^^^^^^^^^^ reference scip-abap abap rap . ZRAP_ATRAVEL#DESCRIPTION.
*                     ^^^^^^^^^^^ definition scip-abap abap rap . ZI_RAP_TRAVEL#DESCRIPTION.
*                                 kind Field
*                                 display_name Description
*                                 documentation
*                                 > ```cds
*                                 > description as Description
*                                 > ```
*                                 documentation
*                                 > Travel description
*                                 > 
*                                 > Type: c LENGTH 256
*                                 relationship scip-abap abap rap . ZRAP_ATRAVEL#DESCRIPTION. reference
       overall_status as OverallStatus,
*      ^^^^^^^^^^^^^^ reference scip-abap abap rap . ZRAP_ATRAVEL#OVERALL_STATUS.
*                        ^^^^^^^^^^^^^ definition scip-abap abap rap . ZI_RAP_TRAVEL#OVERALLSTATUS.
*                                      kind Field
*                                      display_name OverallStatus
*                                      documentation
*                                      > ```cds
*                                      > overall_status as OverallStatus
*                                      > ```
*                                      documentation
*                                      > Type: c LENGTH 1
*                                      relationship scip-abap abap rap . ZRAP_ATRAVEL#OVERALL_STATUS. reference
       @Semantics.systemDateTime.localInstanceLastChangedAt: true
       Travel.last_changed_at as LastChangedAt,
*             ^^^^^^^^^^^^^^^ reference scip-abap abap rap . ZRAP_ATRAVEL#LAST_CHANGED_AT.
*                                ^^^^^^^^^^^^^ definition scip-abap abap rap . ZI_RAP_TRAVEL#LASTCHANGEDAT.
*                                              kind Field
*                                              display_name LastChangedAt
*                                              documentation
*                                              > ```cds
*                                              > Travel.last_changed_at as LastChangedAt
*                                              > ```
*                                              documentation
*                                              > Type: p LENGTH 11 DECIMALS 0
*                                              relationship scip-abap abap rap . ZRAP_ATRAVEL#LAST_CHANGED_AT. reference
       case overall_status when 'A' then 3 when 'X' then 1 else 2 end as StatusCriticality,
*           ^^^^^^^^^^^^^^ reference scip-abap abap rap . ZRAP_ATRAVEL#OVERALL_STATUS.
*                                                                        ^^^^^^^^^^^^^^^^^ definition scip-abap abap rap . ZI_RAP_TRAVEL#STATUSCRITICALITY.
*                                                                                          kind Field
*                                                                                          display_name StatusCriticality
*                                                                                          documentation
*                                                                                          > ```cds
*                                                                                          > case overall_status when 'A' then 3 when 'X' then 1 else 2 end as StatusCriticality
*                                                                                          > ```
       /* associations */
       _Booking,
*      ^^^^^^^^ reference scip-abap abap rap . ZI_RAP_TRAVEL#_BOOKING.
       _Agency,
*      ^^^^^^^ reference scip-abap abap rap . ZI_RAP_TRAVEL#_AGENCY.
       _Currency
*      ^^^^^^^^^ reference scip-abap abap rap . ZI_RAP_TRAVEL#_CURRENCY.
 }
*⌃ enclosing_range_end scip-abap abap rap . ZI_RAP_TRAVEL#
 
