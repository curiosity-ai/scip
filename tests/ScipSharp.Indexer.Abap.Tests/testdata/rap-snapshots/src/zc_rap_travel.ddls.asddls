*⌄ enclosing_range_start scip-abap abap rap . ZC_RAP_TRAVEL#
 @EndUserText.label: 'Travel projection'
 @Metadata.allowExtensions: true
 @ObjectModel.semanticKey: ['TravelID']
*                            ^^^^^^^^ reference scip-abap abap rap . ZC_RAP_TRAVEL#TRAVELID.
 define root view entity ZC_RAP_Travel
*                        ^^^^^^^^^^^^^ definition scip-abap abap rap . ZC_RAP_TRAVEL#
*                                      kind Struct
*                                      display_name ZC_RAP_Travel
*                                      documentation
*                                      > ```cds
*                                      > define root view entity ZC_RAP_Travel
*                                      > ```
*                                      documentation
*                                      > Travel projection
   provider contract transactional_query
   as projection on ZI_RAP_Travel
*                   ^^^^^^^^^^^^^ reference scip-abap abap rap . ZI_RAP_TRAVEL#
 {
   key TravelID,
*      ^^^^^^^^ definition scip-abap abap rap . ZC_RAP_TRAVEL#TRAVELID.
*               kind Field
*               display_name TravelID
*               documentation
*               > ```cds
*               > key TravelID
*               > ```
*               documentation
*               > Type: n LENGTH 8
*               relationship scip-abap abap rap . ZI_RAP_TRAVEL#TRAVELID. reference
*      ^^^^^^^^ reference scip-abap abap rap . ZI_RAP_TRAVEL#TRAVELID.
       @ObjectModel.text.element: ['AgencyName']
*                                   ^^^^^^^^^^ reference scip-abap abap rap . ZC_RAP_TRAVEL#AGENCYNAME.
       @Consumption.valueHelpDefinition: [{ entity: { name: 'ZI_RAP_Agency', element: 'AgencyID' } }]
*                                                            ^^^^^^^^^^^^^ reference scip-abap abap rap . ZI_RAP_AGENCY#
*                                                                                      ^^^^^^^^ reference scip-abap abap rap . ZI_RAP_AGENCY#AGENCYID.
       AgencyID,
*      ^^^^^^^^ definition scip-abap abap rap . ZC_RAP_TRAVEL#AGENCYID.
*               kind Field
*               display_name AgencyID
*               documentation
*               > ```cds
*               > AgencyID
*               > ```
*               relationship scip-abap abap rap . ZI_RAP_TRAVEL#AGENCYID. reference
*      ^^^^^^^^ reference scip-abap abap rap . ZI_RAP_TRAVEL#AGENCYID.
       _Agency.Name as AgencyName,
*      ^^^^^^^ reference scip-abap abap rap . ZI_RAP_TRAVEL#_AGENCY.
*              ^^^^ reference scip-abap abap rap . ZI_RAP_AGENCY#NAME.
*                      ^^^^^^^^^^ definition scip-abap abap rap . ZC_RAP_TRAVEL#AGENCYNAME.
*                                 kind Field
*                                 display_name AgencyName
*                                 documentation
*                                 > ```cds
*                                 > _Agency.Name as AgencyName
*                                 > ```
*                                 relationship scip-abap abap rap . ZI_RAP_AGENCY#NAME. reference
       CustomerID,
*      ^^^^^^^^^^ definition scip-abap abap rap . ZC_RAP_TRAVEL#CUSTOMERID.
*                 kind Field
*                 display_name CustomerID
*                 documentation
*                 > ```cds
*                 > CustomerID
*                 > ```
*                 relationship scip-abap abap rap . ZI_RAP_TRAVEL#CUSTOMERID. reference
*      ^^^^^^^^^^ reference scip-abap abap rap . ZI_RAP_TRAVEL#CUSTOMERID.
       BeginDate,
*      ^^^^^^^^^ definition scip-abap abap rap . ZC_RAP_TRAVEL#BEGINDATE.
*                kind Field
*                display_name BeginDate
*                documentation
*                > ```cds
*                > BeginDate
*                > ```
*                documentation
*                > Type: d
*                relationship scip-abap abap rap . ZI_RAP_TRAVEL#BEGINDATE. reference
*      ^^^^^^^^^ reference scip-abap abap rap . ZI_RAP_TRAVEL#BEGINDATE.
       EndDate,
*      ^^^^^^^ definition scip-abap abap rap . ZC_RAP_TRAVEL#ENDDATE.
*              kind Field
*              display_name EndDate
*              documentation
*              > ```cds
*              > EndDate
*              > ```
*              documentation
*              > Type: d
*              relationship scip-abap abap rap . ZI_RAP_TRAVEL#ENDDATE. reference
*      ^^^^^^^ reference scip-abap abap rap . ZI_RAP_TRAVEL#ENDDATE.
       TotalPrice,
*      ^^^^^^^^^^ definition scip-abap abap rap . ZC_RAP_TRAVEL#TOTALPRICE.
*                 kind Field
*                 display_name TotalPrice
*                 documentation
*                 > ```cds
*                 > TotalPrice
*                 > ```
*                 documentation
*                 > Type: p LENGTH 9 DECIMALS 0
*                 relationship scip-abap abap rap . ZI_RAP_TRAVEL#TOTALPRICE. reference
*      ^^^^^^^^^^ reference scip-abap abap rap . ZI_RAP_TRAVEL#TOTALPRICE.
       CurrencyCode,
*      ^^^^^^^^^^^^ definition scip-abap abap rap . ZC_RAP_TRAVEL#CURRENCYCODE.
*                   kind Field
*                   display_name CurrencyCode
*                   documentation
*                   > ```cds
*                   > CurrencyCode
*                   > ```
*                   documentation
*                   > Type: c LENGTH 5
*                   relationship scip-abap abap rap . ZI_RAP_TRAVEL#CURRENCYCODE. reference
*      ^^^^^^^^^^^^ reference scip-abap abap rap . ZI_RAP_TRAVEL#CURRENCYCODE.
       Description,
*      ^^^^^^^^^^^ definition scip-abap abap rap . ZC_RAP_TRAVEL#DESCRIPTION.
*                  kind Field
*                  display_name Description
*                  documentation
*                  > ```cds
*                  > Description
*                  > ```
*                  documentation
*                  > Type: c LENGTH 256
*                  relationship scip-abap abap rap . ZI_RAP_TRAVEL#DESCRIPTION. reference
*      ^^^^^^^^^^^ reference scip-abap abap rap . ZI_RAP_TRAVEL#DESCRIPTION.
       OverallStatus,
*      ^^^^^^^^^^^^^ definition scip-abap abap rap . ZC_RAP_TRAVEL#OVERALLSTATUS.
*                    kind Field
*                    display_name OverallStatus
*                    documentation
*                    > ```cds
*                    > OverallStatus
*                    > ```
*                    documentation
*                    > Type: c LENGTH 1
*                    relationship scip-abap abap rap . ZI_RAP_TRAVEL#OVERALLSTATUS. reference
*      ^^^^^^^^^^^^^ reference scip-abap abap rap . ZI_RAP_TRAVEL#OVERALLSTATUS.
       LastChangedAt,
*      ^^^^^^^^^^^^^ definition scip-abap abap rap . ZC_RAP_TRAVEL#LASTCHANGEDAT.
*                    kind Field
*                    display_name LastChangedAt
*                    documentation
*                    > ```cds
*                    > LastChangedAt
*                    > ```
*                    documentation
*                    > Type: p LENGTH 11 DECIMALS 0
*                    relationship scip-abap abap rap . ZI_RAP_TRAVEL#LASTCHANGEDAT. reference
*      ^^^^^^^^^^^^^ reference scip-abap abap rap . ZI_RAP_TRAVEL#LASTCHANGEDAT.
       _Booking : redirected to composition child ZC_RAP_Booking,
*      ^^^^^^^^ definition scip-abap abap rap . ZC_RAP_TRAVEL#_BOOKING.
*               kind Property
*               display_name _Booking
*               documentation
*               > ```cds
*               > _Booking : redirected to composition child ZC_RAP_Booking
*               > ```
*               relationship scip-abap abap rap . ZI_RAP_TRAVEL#_BOOKING. reference
*      ^^^^^^^^ reference scip-abap abap rap . ZI_RAP_TRAVEL#_BOOKING.
*                                                 ^^^^^^^^^^^^^^ reference scip-abap abap rap . ZC_RAP_BOOKING#
       _Agency
*      ^^^^^^^ definition scip-abap abap rap . ZC_RAP_TRAVEL#_AGENCY.
*              kind Property
*              display_name _Agency
*              documentation
*              > ```cds
*              > _Agency
*              > ```
*              relationship scip-abap abap rap . ZI_RAP_TRAVEL#_AGENCY. reference
*      ^^^^^^^ reference scip-abap abap rap . ZI_RAP_TRAVEL#_AGENCY.
 }
*⌃ enclosing_range_end scip-abap abap rap . ZC_RAP_TRAVEL#
 
