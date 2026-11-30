*⌄ enclosing_range_start scip-abap abap rap100 . ZRAP100_C_TRAVELTP_SOL#
 @AccessControl.authorizationCheck: #CHECK
 @Metadata.allowExtensions: true
 @EndUserText.label: '##GENERATED Travel App (SOL)'
 
 @Search.searchable: true
 @ObjectModel.semanticKey: ['TravelID'] //case-sensitive
*                            ^^^^^^^^ reference scip-abap abap rap100 . ZRAP100_C_TRAVELTP_SOL#TRAVELID.
 define root view entity ZRAP100_C_TRAVELTP_SOL
*                        ^^^^^^^^^^^^^^^^^^^^^^ definition scip-abap abap rap100 . ZRAP100_C_TRAVELTP_SOL#
*                                               kind Struct
*                                               display_name ZRAP100_C_TRAVELTP_SOL
*                                               documentation
*                                               > ```cds
*                                               > define root view entity ZRAP100_C_TRAVELTP_SOL
*                                               > ```
*                                               documentation
*                                               > ##GENERATED Travel App (SOL)
   provider contract transactional_query
   as projection on ZRAP100_R_TRAVELTP_SOL
*                   ^^^^^^^^^^^^^^^^^^^^^^ reference scip-abap abap rap100 . ZRAP100_R_TRAVELTP_SOL#
 {
       @Search.defaultSearchElement: true
       @Search.fuzzinessThreshold: 0.90
   key TravelID,
*      ^^^^^^^^ definition scip-abap abap rap100 . ZRAP100_C_TRAVELTP_SOL#TRAVELID.
*               kind Field
*               display_name TravelID
*               documentation
*               > ```cds
*               > key TravelID
*               > ```
*               relationship scip-abap abap rap100 . ZRAP100_R_TRAVELTP_SOL#TRAVELID. reference
*      ^^^^^^^^ reference scip-abap abap rap100 . ZRAP100_R_TRAVELTP_SOL#TRAVELID.
   
       @Search.defaultSearchElement: true
       @ObjectModel.text.element: ['AgencyName'] //case-sensitive
*                                   ^^^^^^^^^^ reference scip-abap abap rap100 . ZRAP100_C_TRAVELTP_SOL#AGENCYNAME.
       @Consumption.valueHelpDefinition: [{ entity : {name: '/DMO/I_Agency_StdVH', element: 'AgencyID' }, useForValidation: true }]
*                                                            ^^^^^^^^^^^^^^^^^^^ reference scip-abap abap . . `/DMO/I_AGENCY_STDVH`#
*                                                                                            ^^^^^^^^ reference scip-abap abap . . `/DMO/I_AGENCY_STDVH`#AGENCYID.
       AgencyID,
*      ^^^^^^^^ definition scip-abap abap rap100 . ZRAP100_C_TRAVELTP_SOL#AGENCYID.
*               kind Field
*               display_name AgencyID
*               documentation
*               > ```cds
*               > AgencyID
*               > ```
*               relationship scip-abap abap rap100 . ZRAP100_R_TRAVELTP_SOL#AGENCYID. reference
*      ^^^^^^^^ reference scip-abap abap rap100 . ZRAP100_R_TRAVELTP_SOL#AGENCYID.
       _Agency.Name              as AgencyName,
*      ^^^^^^^ reference scip-abap abap rap100 . ZRAP100_R_TRAVELTP_SOL#_AGENCY.
*              ^^^^ reference scip-abap abap . . `/DMO/I_AGENCY`#NAME.
*                                   ^^^^^^^^^^ definition scip-abap abap rap100 . ZRAP100_C_TRAVELTP_SOL#AGENCYNAME.
*                                              kind Field
*                                              display_name AgencyName
*                                              documentation
*                                              > ```cds
*                                              > _Agency.Name as AgencyName
*                                              > ```
*                                              relationship scip-abap abap . . `/DMO/I_AGENCY`#NAME. reference
 
       @Search.defaultSearchElement: true
       @ObjectModel.text.element: ['CustomerName'] //case-sensitive
*                                   ^^^^^^^^^^^^ reference scip-abap abap rap100 . ZRAP100_C_TRAVELTP_SOL#CUSTOMERNAME.
       @Consumption.valueHelpDefinition: [{ entity : {name: '/DMO/I_Customer_StdVH', element: 'CustomerID' }, useForValidation: true }]
*                                                            ^^^^^^^^^^^^^^^^^^^^^ reference scip-abap abap . . `/DMO/I_CUSTOMER_STDVH`#
*                                                                                              ^^^^^^^^^^ reference scip-abap abap . . `/DMO/I_CUSTOMER_STDVH`#CUSTOMERID.
       CustomerID,
*      ^^^^^^^^^^ definition scip-abap abap rap100 . ZRAP100_C_TRAVELTP_SOL#CUSTOMERID.
*                 kind Field
*                 display_name CustomerID
*                 documentation
*                 > ```cds
*                 > CustomerID
*                 > ```
*                 relationship scip-abap abap rap100 . ZRAP100_R_TRAVELTP_SOL#CUSTOMERID. reference
*      ^^^^^^^^^^ reference scip-abap abap rap100 . ZRAP100_R_TRAVELTP_SOL#CUSTOMERID.
       _Customer.LastName        as CustomerName,
*      ^^^^^^^^^ reference scip-abap abap rap100 . ZRAP100_R_TRAVELTP_SOL#_CUSTOMER.
*                ^^^^^^^^ reference scip-abap abap . . `/DMO/I_CUSTOMER`#LASTNAME.
*                                   ^^^^^^^^^^^^ definition scip-abap abap rap100 . ZRAP100_C_TRAVELTP_SOL#CUSTOMERNAME.
*                                                kind Field
*                                                display_name CustomerName
*                                                documentation
*                                                > ```cds
*                                                > _Customer.LastName as CustomerName
*                                                > ```
*                                                relationship scip-abap abap . . `/DMO/I_CUSTOMER`#LASTNAME. reference
   
       BeginDate,
*      ^^^^^^^^^ definition scip-abap abap rap100 . ZRAP100_C_TRAVELTP_SOL#BEGINDATE.
*                kind Field
*                display_name BeginDate
*                documentation
*                > ```cds
*                > BeginDate
*                > ```
*                relationship scip-abap abap rap100 . ZRAP100_R_TRAVELTP_SOL#BEGINDATE. reference
*      ^^^^^^^^^ reference scip-abap abap rap100 . ZRAP100_R_TRAVELTP_SOL#BEGINDATE.
       EndDate,
*      ^^^^^^^ definition scip-abap abap rap100 . ZRAP100_C_TRAVELTP_SOL#ENDDATE.
*              kind Field
*              display_name EndDate
*              documentation
*              > ```cds
*              > EndDate
*              > ```
*              relationship scip-abap abap rap100 . ZRAP100_R_TRAVELTP_SOL#ENDDATE. reference
*      ^^^^^^^ reference scip-abap abap rap100 . ZRAP100_R_TRAVELTP_SOL#ENDDATE.
       BookingFee,
*      ^^^^^^^^^^ definition scip-abap abap rap100 . ZRAP100_C_TRAVELTP_SOL#BOOKINGFEE.
*                 kind Field
*                 display_name BookingFee
*                 documentation
*                 > ```cds
*                 > BookingFee
*                 > ```
*                 relationship scip-abap abap rap100 . ZRAP100_R_TRAVELTP_SOL#BOOKINGFEE. reference
*      ^^^^^^^^^^ reference scip-abap abap rap100 . ZRAP100_R_TRAVELTP_SOL#BOOKINGFEE.
       TotalPrice,
*      ^^^^^^^^^^ definition scip-abap abap rap100 . ZRAP100_C_TRAVELTP_SOL#TOTALPRICE.
*                 kind Field
*                 display_name TotalPrice
*                 documentation
*                 > ```cds
*                 > TotalPrice
*                 > ```
*                 relationship scip-abap abap rap100 . ZRAP100_R_TRAVELTP_SOL#TOTALPRICE. reference
*      ^^^^^^^^^^ reference scip-abap abap rap100 . ZRAP100_R_TRAVELTP_SOL#TOTALPRICE.
       
       @Consumption.valueHelpDefinition: [{ entity: {name: 'I_CurrencyStdVH', element: 'Currency' }, useForValidation: true }]
*                                                           ^^^^^^^^^^^^^^^ reference scip-abap abap . . I_CURRENCYSTDVH#
*                                                                                       ^^^^^^^^ reference scip-abap abap . . I_CURRENCYSTDVH#CURRENCY.
       CurrencyCode,
*      ^^^^^^^^^^^^ definition scip-abap abap rap100 . ZRAP100_C_TRAVELTP_SOL#CURRENCYCODE.
*                   kind Field
*                   display_name CurrencyCode
*                   documentation
*                   > ```cds
*                   > CurrencyCode
*                   > ```
*                   relationship scip-abap abap rap100 . ZRAP100_R_TRAVELTP_SOL#CURRENCYCODE. reference
*      ^^^^^^^^^^^^ reference scip-abap abap rap100 . ZRAP100_R_TRAVELTP_SOL#CURRENCYCODE.
       Description,
*      ^^^^^^^^^^^ definition scip-abap abap rap100 . ZRAP100_C_TRAVELTP_SOL#DESCRIPTION.
*                  kind Field
*                  display_name Description
*                  documentation
*                  > ```cds
*                  > Description
*                  > ```
*                  relationship scip-abap abap rap100 . ZRAP100_R_TRAVELTP_SOL#DESCRIPTION. reference
*      ^^^^^^^^^^^ reference scip-abap abap rap100 . ZRAP100_R_TRAVELTP_SOL#DESCRIPTION.
       
       @ObjectModel.text.element: ['OverallStatusText'] //case-sensitive
*                                   ^^^^^^^^^^^^^^^^^ reference scip-abap abap rap100 . ZRAP100_C_TRAVELTP_SOL#OVERALLSTATUSTEXT.
       @Consumption.valueHelpDefinition: [{ entity: {name: '/DMO/I_Overall_Status_VH', element: 'OverallStatus' }, useForValidation: true }]
*                                                           ^^^^^^^^^^^^^^^^^^^^^^^^ reference scip-abap abap . . `/DMO/I_OVERALL_STATUS_VH`#
*                                                                                                ^^^^^^^^^^^^^ reference scip-abap abap . . `/DMO/I_OVERALL_STATUS_VH`#OVERALLSTATUS.
       OverallStatus,
*      ^^^^^^^^^^^^^ definition scip-abap abap rap100 . ZRAP100_C_TRAVELTP_SOL#OVERALLSTATUS.
*                    kind Field
*                    display_name OverallStatus
*                    documentation
*                    > ```cds
*                    > OverallStatus
*                    > ```
*                    relationship scip-abap abap rap100 . ZRAP100_R_TRAVELTP_SOL#OVERALLSTATUS. reference
*      ^^^^^^^^^^^^^ reference scip-abap abap rap100 . ZRAP100_R_TRAVELTP_SOL#OVERALLSTATUS.
       _OverallStatus._Text.Text as OverallStatusText : localized,
*      ^^^^^^^^^^^^^^ reference scip-abap abap rap100 . ZRAP100_R_TRAVELTP_SOL#_OVERALLSTATUS.
*                     ^^^^^ reference scip-abap abap . . `/DMO/I_OVERALL_STATUS_VH`#_TEXT.
*                                   ^^^^^^^^^^^^^^^^^ definition scip-abap abap rap100 . ZRAP100_C_TRAVELTP_SOL#OVERALLSTATUSTEXT.
*                                                     kind Field
*                                                     display_name OverallStatusText
*                                                     documentation
*                                                     > ```cds
*                                                     > _OverallStatus._Text.Text as OverallStatusText : localized
*                                                     > ```
*                                                     relationship scip-abap abap . . `/DMO/I_OVERALL_STATUS_VH`#_TEXT. reference
       
       Attachment,
*      ^^^^^^^^^^ definition scip-abap abap rap100 . ZRAP100_C_TRAVELTP_SOL#ATTACHMENT.
*                 kind Field
*                 display_name Attachment
*                 documentation
*                 > ```cds
*                 > Attachment
*                 > ```
*                 relationship scip-abap abap rap100 . ZRAP100_R_TRAVELTP_SOL#ATTACHMENT. reference
*      ^^^^^^^^^^ reference scip-abap abap rap100 . ZRAP100_R_TRAVELTP_SOL#ATTACHMENT.
       MimeType,
*      ^^^^^^^^ definition scip-abap abap rap100 . ZRAP100_C_TRAVELTP_SOL#MIMETYPE.
*               kind Field
*               display_name MimeType
*               documentation
*               > ```cds
*               > MimeType
*               > ```
*               relationship scip-abap abap rap100 . ZRAP100_R_TRAVELTP_SOL#MIMETYPE. reference
*      ^^^^^^^^ reference scip-abap abap rap100 . ZRAP100_R_TRAVELTP_SOL#MIMETYPE.
       FileName,
*      ^^^^^^^^ definition scip-abap abap rap100 . ZRAP100_C_TRAVELTP_SOL#FILENAME.
*               kind Field
*               display_name FileName
*               documentation
*               > ```cds
*               > FileName
*               > ```
*               relationship scip-abap abap rap100 . ZRAP100_R_TRAVELTP_SOL#FILENAME. reference
*      ^^^^^^^^ reference scip-abap abap rap100 . ZRAP100_R_TRAVELTP_SOL#FILENAME.
       LocalLastChangedAt
*      ^^^^^^^^^^^^^^^^^^ definition scip-abap abap rap100 . ZRAP100_C_TRAVELTP_SOL#LOCALLASTCHANGEDAT.
*                         kind Field
*                         display_name LocalLastChangedAt
*                         documentation
*                         > ```cds
*                         > LocalLastChangedAt
*                         > ```
*                         relationship scip-abap abap rap100 . ZRAP100_R_TRAVELTP_SOL#LOCALLASTCHANGEDAT. reference
*      ^^^^^^^^^^^^^^^^^^ reference scip-abap abap rap100 . ZRAP100_R_TRAVELTP_SOL#LOCALLASTCHANGEDAT.
 }
*⌃ enclosing_range_end scip-abap abap rap100 . ZRAP100_C_TRAVELTP_SOL#
 
