  using { sap.fe.cap.travel as schema } from '../db/schema';
//        ^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/
//            ^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/
//               ^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/
//                   ^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/
//                             ^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/
  
  //
  // annotations that control rendering of fields and labels
  //
  
  annotate schema.Travel with @title: '{i18n>Travel}' {
//         ^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/
//                ^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Travel#
//                             ^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . Label.
//                                           ^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 i18n:Travel.
//               ⌄ enclosing_range_start scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Travel#TravelUUID.`@com.sap.vocabularies.UI.v1.Hidden`.
    TravelUUID   @UI.Hidden;
//  ^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Travel#TravelUUID.
//                ^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . Hidden.
//                ^^^^^^^^^ definition scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Travel#TravelUUID.`@com.sap.vocabularies.UI.v1.Hidden`.
//                          kind Property
//                          display_name @Hidden
//                          enclosing_symbol scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Travel#TravelUUID.
//                          documentation
//                          > Annotation `@com.sap.vocabularies.UI.v1.Hidden`
//                          relationship scip-odata odata com.sap.vocabularies.UI.v1 . Hidden. reference
//                        ⌃ enclosing_range_end scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Travel#TravelUUID.`@com.sap.vocabularies.UI.v1.Hidden`.
//                                              ⌄ enclosing_range_start scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Travel#TravelID.`@com.sap.vocabularies.Common.v1.Text`.
    TravelID     @title: '{i18n>TravelID}'      @Common.Text: Description;
//  ^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Travel#TravelID.
//                ^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . Label.
//                              ^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 i18n:TravelID.
//                                               ^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . Text.
//                                               ^^^^^^^^^^^ definition scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Travel#TravelID.`@com.sap.vocabularies.Common.v1.Text`.
//                                                           kind Property
//                                                           display_name @Text
//                                                           enclosing_symbol scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Travel#TravelID.
//                                                           documentation
//                                                           > Annotation `@com.sap.vocabularies.Common.v1.Text`
//                                                           relationship scip-odata odata com.sap.vocabularies.Common.v1 . Text. reference
//                                                            ^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Travel#Description.
//                                                                      ⌃ enclosing_range_end scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Travel#TravelID.`@com.sap.vocabularies.Common.v1.Text`.
    BeginDate    @title: '{i18n>BeginDate}';
//  ^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Travel#BeginDate.
//                ^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . Label.
//                              ^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 i18n:BeginDate.
    EndDate      @title: '{i18n>EndDate}';
//  ^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Travel#EndDate.
//                ^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . Label.
//                              ^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 i18n:EndDate.
    Description  @title: '{i18n>Description}';
//  ^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Travel#Description.
//                ^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . Label.
//                              ^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 i18n:Description.
//                                              ⌄ enclosing_range_start scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Travel#BookingFee.`@Org.OData.Measures.V1.ISOCurrency`.
    BookingFee   @title: '{i18n>BookingFee}'    @Measures.ISOCurrency: (CurrencyCode.code);
//  ^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Travel#BookingFee.
//                ^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . Label.
//                              ^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 i18n:BookingFee.
//                                               ^^^^^^^^^^^^^^^^^^^^ reference scip-odata odata Org.OData.Measures.V1 . ISOCurrency.
//                                               ^^^^^^^^^^^^^^^^^^^^ definition scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Travel#BookingFee.`@Org.OData.Measures.V1.ISOCurrency`.
//                                                                    kind Property
//                                                                    display_name @ISOCurrency
//                                                                    enclosing_symbol scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Travel#BookingFee.
//                                                                    documentation
//                                                                    > Annotation `@Org.OData.Measures.V1.ISOCurrency`
//                                                                    relationship scip-odata odata Org.OData.Measures.V1 . ISOCurrency. reference
//                                                                      ^^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Travel#CurrencyCode.
//                                                                                   ^^^^ reference scip-cap npm @sap/cds . sap/common/Currencies#code.
//                                                                                       ⌃ enclosing_range_end scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Travel#BookingFee.`@Org.OData.Measures.V1.ISOCurrency`.
//                                              ⌄ enclosing_range_start scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Travel#TotalPrice.`@Org.OData.Measures.V1.ISOCurrency`.
    TotalPrice   @title: '{i18n>TotalPrice}'    @Measures.ISOCurrency: (CurrencyCode.code);
//  ^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Travel#TotalPrice.
//                ^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . Label.
//                              ^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 i18n:TotalPrice.
//                                               ^^^^^^^^^^^^^^^^^^^^ reference scip-odata odata Org.OData.Measures.V1 . ISOCurrency.
//                                               ^^^^^^^^^^^^^^^^^^^^ definition scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Travel#TotalPrice.`@Org.OData.Measures.V1.ISOCurrency`.
//                                                                    kind Property
//                                                                    display_name @ISOCurrency
//                                                                    enclosing_symbol scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Travel#TotalPrice.
//                                                                    documentation
//                                                                    > Annotation `@Org.OData.Measures.V1.ISOCurrency`
//                                                                    relationship scip-odata odata Org.OData.Measures.V1 . ISOCurrency. reference
//                                                                      ^^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Travel#CurrencyCode.
//                                                                                   ^^^^ reference scip-cap npm @sap/cds . sap/common/Currencies#code.
//                                                                                       ⌃ enclosing_range_end scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Travel#TotalPrice.`@Org.OData.Measures.V1.ISOCurrency`.
    GoGreen      @title: '{i18n>GoGreen}';  
//  ^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Travel#GoGreen.
//                ^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . Label.
//                              ^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 i18n:GoGreen.
//                                              ⌄ enclosing_range_start scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Travel#GreenFee.`@Org.OData.Measures.V1.ISOCurrency`.
    GreenFee     @title: '{i18n>GreenFee}'      @Measures.ISOCurrency: (CurrencyCode.code);
//  ^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Travel#GreenFee.
//                ^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . Label.
//                              ^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 i18n:GreenFee.
//                                               ^^^^^^^^^^^^^^^^^^^^ reference scip-odata odata Org.OData.Measures.V1 . ISOCurrency.
//                                               ^^^^^^^^^^^^^^^^^^^^ definition scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Travel#GreenFee.`@Org.OData.Measures.V1.ISOCurrency`.
//                                                                    kind Property
//                                                                    display_name @ISOCurrency
//                                                                    enclosing_symbol scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Travel#GreenFee.
//                                                                    documentation
//                                                                    > Annotation `@Org.OData.Measures.V1.ISOCurrency`
//                                                                    relationship scip-odata odata Org.OData.Measures.V1 . ISOCurrency. reference
//                                                                      ^^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Travel#CurrencyCode.
//                                                                                   ^^^^ reference scip-cap npm @sap/cds . sap/common/Currencies#code.
//                                                                                       ⌃ enclosing_range_end scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Travel#GreenFee.`@Org.OData.Measures.V1.ISOCurrency`.
    TreesPlanted @title: '{i18n>TreesPlanted}'; 
//  ^^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Travel#TreesPlanted.
//                ^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . Label.
//                              ^^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 i18n:TreesPlanted.
//                                              ⌄ enclosing_range_start scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Travel#TravelStatus.`@com.sap.vocabularies.Common.v1.Text`.
    TravelStatus @title: '{i18n>TravelStatus}'  @Common.Text: TravelStatus.name     @Common.TextArrangement: #TextOnly;
//  ^^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Travel#TravelStatus.
//                ^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . Label.
//                              ^^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 i18n:TravelStatus.
//                                               ^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . Text.
//                                               ^^^^^^^^^^^ definition scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Travel#TravelStatus.`@com.sap.vocabularies.Common.v1.Text`.
//                                                           kind Property
//                                                           display_name @Text
//                                                           enclosing_symbol scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Travel#TravelStatus.
//                                                           documentation
//                                                           > Annotation `@com.sap.vocabularies.Common.v1.Text`
//                                                           relationship scip-odata odata com.sap.vocabularies.Common.v1 . Text. reference
//                                                            ^^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Travel#TravelStatus.
//                                                                         ^^^^ reference scip-cap npm @sap/cds . sap/common/CodeList#name.
//                                                                            ⌃ enclosing_range_end scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Travel#TravelStatus.`@com.sap.vocabularies.Common.v1.Text`.
//                                              ⌄ enclosing_range_start scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Travel#to_Customer.`@com.sap.vocabularies.Common.v1.Text`.
    to_Customer  @title: '{i18n>CustomerID}'    @Common.Text: to_Customer.LastName;
//  ^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Travel#to_Customer.
//                ^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . Label.
//                              ^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 i18n:CustomerID.
//                                               ^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . Text.
//                                               ^^^^^^^^^^^ definition scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Travel#to_Customer.`@com.sap.vocabularies.Common.v1.Text`.
//                                                           kind Property
//                                                           display_name @Text
//                                                           enclosing_symbol scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Travel#to_Customer.
//                                                           documentation
//                                                           > Annotation `@com.sap.vocabularies.Common.v1.Text`
//                                                           relationship scip-odata odata com.sap.vocabularies.Common.v1 . Text. reference
//                                                            ^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Travel#to_Customer.
//                                                                        ^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Passenger#LastName.
//                                                                               ⌃ enclosing_range_end scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Travel#to_Customer.`@com.sap.vocabularies.Common.v1.Text`.
//                                              ⌄ enclosing_range_start scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Travel#to_Agency.`@com.sap.vocabularies.Common.v1.Text`.
    to_Agency    @title: '{i18n>AgencyID}'      @Common.Text: to_Agency.Name;
//  ^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Travel#to_Agency.
//                ^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . Label.
//                              ^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 i18n:AgencyID.
//                                               ^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . Text.
//                                               ^^^^^^^^^^^ definition scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Travel#to_Agency.`@com.sap.vocabularies.Common.v1.Text`.
//                                                           kind Property
//                                                           display_name @Text
//                                                           enclosing_symbol scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Travel#to_Agency.
//                                                           documentation
//                                                           > Annotation `@com.sap.vocabularies.Common.v1.Text`
//                                                           relationship scip-odata odata com.sap.vocabularies.Common.v1 . Text. reference
//                                                            ^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Travel#to_Agency.
//                                                                      ^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/TravelAgency#Name.
//                                                                         ⌃ enclosing_range_end scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Travel#to_Agency.`@com.sap.vocabularies.Common.v1.Text`.
  }
  
  annotate schema.TravelStatus with {
//         ^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/
//                ^^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/TravelStatus#
//       ⌄ enclosing_range_start scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/TravelStatus#code.`@com.sap.vocabularies.Common.v1.Text`.
    code @Common.Text: name @Common.TextArrangement: #TextOnly
//  ^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/TravelStatus#code.
//        ^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . Text.
//        ^^^^^^^^^^^ definition scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/TravelStatus#code.`@com.sap.vocabularies.Common.v1.Text`.
//                    kind Property
//                    display_name @Text
//                    enclosing_symbol scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/TravelStatus#code.
//                    documentation
//                    > Annotation `@com.sap.vocabularies.Common.v1.Text`
//                    relationship scip-odata odata com.sap.vocabularies.Common.v1 . Text. reference
//                     ^^^^ reference scip-cap npm @sap/cds . sap/common/CodeList#name.
//                        ⌃ enclosing_range_end scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/TravelStatus#code.`@com.sap.vocabularies.Common.v1.Text`.
  }
  
  annotate schema.Booking with @title: '{i18n>Booking}' {
//         ^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/
//                ^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Booking#
//                              ^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . Label.
//                                            ^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 i18n:Booking.
//                ⌄ enclosing_range_start scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Booking#BookingUUID.`@com.sap.vocabularies.UI.v1.Hidden`.
    BookingUUID   @UI.Hidden;
//  ^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Booking#BookingUUID.
//                 ^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . Hidden.
//                 ^^^^^^^^^ definition scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Booking#BookingUUID.`@com.sap.vocabularies.UI.v1.Hidden`.
//                           kind Property
//                           display_name @Hidden
//                           enclosing_symbol scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Booking#BookingUUID.
//                           documentation
//                           > Annotation `@com.sap.vocabularies.UI.v1.Hidden`
//                           relationship scip-odata odata com.sap.vocabularies.UI.v1 . Hidden. reference
//                         ⌃ enclosing_range_end scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Booking#BookingUUID.`@com.sap.vocabularies.UI.v1.Hidden`.
//                ⌄ enclosing_range_start scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Booking#to_Travel.`@com.sap.vocabularies.UI.v1.Hidden`.
    to_Travel     @UI.Hidden;
//  ^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Booking#to_Travel.
//                 ^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . Hidden.
//                 ^^^^^^^^^ definition scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Booking#to_Travel.`@com.sap.vocabularies.UI.v1.Hidden`.
//                           kind Property
//                           display_name @Hidden
//                           enclosing_symbol scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Booking#to_Travel.
//                           documentation
//                           > Annotation `@com.sap.vocabularies.UI.v1.Hidden`
//                           relationship scip-odata odata com.sap.vocabularies.UI.v1 . Hidden. reference
//                         ⌃ enclosing_range_end scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Booking#to_Travel.`@com.sap.vocabularies.UI.v1.Hidden`.
    BookingID     @title: '{i18n>BookingID}';
//  ^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Booking#BookingID.
//                 ^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . Label.
//                               ^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 i18n:BookingID.
    BookingDate   @title: '{i18n>BookingDate}';
//  ^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Booking#BookingDate.
//                 ^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . Label.
//                               ^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 i18n:BookingDate.
    ConnectionID  @title: '{i18n>ConnectionID}';
//  ^^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Booking#ConnectionID.
//                 ^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . Label.
//                               ^^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 i18n:ConnectionID.
    CurrencyCode  @title: '{i18n>CurrencyCode}';
//  ^^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Booking#CurrencyCode.
//                 ^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . Label.
//                               ^^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 i18n:CurrencyCode.
    FlightDate    @title: '{i18n>FlightDate}';
//  ^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Booking#FlightDate.
//                 ^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . Label.
//                               ^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 i18n:FlightDate.
//                                                ⌄ enclosing_range_start scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Booking#FlightPrice.`@Org.OData.Measures.V1.ISOCurrency`.
    FlightPrice   @title: '{i18n>FlightPrice}'    @Measures.ISOCurrency: (CurrencyCode.code);
//  ^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Booking#FlightPrice.
//                 ^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . Label.
//                               ^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 i18n:FlightPrice.
//                                                 ^^^^^^^^^^^^^^^^^^^^ reference scip-odata odata Org.OData.Measures.V1 . ISOCurrency.
//                                                 ^^^^^^^^^^^^^^^^^^^^ definition scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Booking#FlightPrice.`@Org.OData.Measures.V1.ISOCurrency`.
//                                                                      kind Property
//                                                                      display_name @ISOCurrency
//                                                                      enclosing_symbol scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Booking#FlightPrice.
//                                                                      documentation
//                                                                      > Annotation `@Org.OData.Measures.V1.ISOCurrency`
//                                                                      relationship scip-odata odata Org.OData.Measures.V1 . ISOCurrency. reference
//                                                                        ^^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Booking#CurrencyCode.
//                                                                                     ^^^^ reference scip-cap npm @sap/cds . sap/common/Currencies#code.
//                                                                                         ⌃ enclosing_range_end scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Booking#FlightPrice.`@Org.OData.Measures.V1.ISOCurrency`.
//                                                ⌄ enclosing_range_start scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Booking#BookingStatus.`@com.sap.vocabularies.Common.v1.Text`.
    BookingStatus @title: '{i18n>BookingStatus}'  @Common.Text: BookingStatus.name    @Common.TextArrangement: #TextOnly;
//  ^^^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Booking#BookingStatus.
//                 ^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . Label.
//                               ^^^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 i18n:BookingStatus.
//                                                 ^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . Text.
//                                                 ^^^^^^^^^^^ definition scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Booking#BookingStatus.`@com.sap.vocabularies.Common.v1.Text`.
//                                                             kind Property
//                                                             display_name @Text
//                                                             enclosing_symbol scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Booking#BookingStatus.
//                                                             documentation
//                                                             > Annotation `@com.sap.vocabularies.Common.v1.Text`
//                                                             relationship scip-odata odata com.sap.vocabularies.Common.v1 . Text. reference
//                                                              ^^^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Booking#BookingStatus.
//                                                                            ^^^^ reference scip-cap npm @sap/cds . sap/common/CodeList#name.
//                                                                               ⌃ enclosing_range_end scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Booking#BookingStatus.`@com.sap.vocabularies.Common.v1.Text`.
//                                                ⌄ enclosing_range_start scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Booking#to_Carrier.`@com.sap.vocabularies.Common.v1.Text`.
    to_Carrier    @title: '{i18n>AirlineID}'      @Common.Text: to_Carrier.Name;
//  ^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Booking#to_Carrier.
//                 ^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . Label.
//                               ^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 i18n:AirlineID.
//                                                 ^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . Text.
//                                                 ^^^^^^^^^^^ definition scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Booking#to_Carrier.`@com.sap.vocabularies.Common.v1.Text`.
//                                                             kind Property
//                                                             display_name @Text
//                                                             enclosing_symbol scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Booking#to_Carrier.
//                                                             documentation
//                                                             > Annotation `@com.sap.vocabularies.Common.v1.Text`
//                                                             relationship scip-odata odata com.sap.vocabularies.Common.v1 . Text. reference
//                                                              ^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Booking#to_Carrier.
//                                                                         ^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Airline#Name.
//                                                                            ⌃ enclosing_range_end scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Booking#to_Carrier.`@com.sap.vocabularies.Common.v1.Text`.
//                                                ⌄ enclosing_range_start scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Booking#to_Customer.`@com.sap.vocabularies.Common.v1.Text`.
    to_Customer   @title: '{i18n>CustomerID}'     @Common.Text: to_Customer.LastName;
//  ^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Booking#to_Customer.
//                 ^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . Label.
//                               ^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 i18n:CustomerID.
//                                                 ^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . Text.
//                                                 ^^^^^^^^^^^ definition scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Booking#to_Customer.`@com.sap.vocabularies.Common.v1.Text`.
//                                                             kind Property
//                                                             display_name @Text
//                                                             enclosing_symbol scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Booking#to_Customer.
//                                                             documentation
//                                                             > Annotation `@com.sap.vocabularies.Common.v1.Text`
//                                                             relationship scip-odata odata com.sap.vocabularies.Common.v1 . Text. reference
//                                                              ^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Booking#to_Customer.
//                                                                          ^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Passenger#LastName.
//                                                                                 ⌃ enclosing_range_end scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Booking#to_Customer.`@com.sap.vocabularies.Common.v1.Text`.
  }
  
  annotate schema.BookingStatus with {
//         ^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/
//                ^^^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/BookingStatus#
//       ⌄ enclosing_range_start scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/BookingStatus#code.`@com.sap.vocabularies.Common.v1.Text`.
    code @Common.Text : name @Common.TextArrangement: #TextOnly
//  ^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/BookingStatus#code.
//        ^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . Text.
//        ^^^^^^^^^^^ definition scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/BookingStatus#code.`@com.sap.vocabularies.Common.v1.Text`.
//                    kind Property
//                    display_name @Text
//                    enclosing_symbol scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/BookingStatus#code.
//                    documentation
//                    > Annotation `@com.sap.vocabularies.Common.v1.Text`
//                    relationship scip-odata odata com.sap.vocabularies.Common.v1 . Text. reference
//                      ^^^^ reference scip-cap npm @sap/cds . sap/common/CodeList#name.
//                         ⌃ enclosing_range_end scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/BookingStatus#code.`@com.sap.vocabularies.Common.v1.Text`.
  }
  
  annotate schema.BookingSupplement with @title: '{i18n>BookingSupplement}' {
//         ^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/
//                ^^^^^^^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/BookingSupplement#
//                                        ^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . Label.
//                                                      ^^^^^^^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 i18n:BookingSupplement.
//                       ⌄ enclosing_range_start scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/BookingSupplement#BookSupplUUID.`@com.sap.vocabularies.UI.v1.Hidden`.
    BookSupplUUID        @UI.Hidden;
//  ^^^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/BookingSupplement#BookSupplUUID.
//                        ^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . Hidden.
//                        ^^^^^^^^^ definition scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/BookingSupplement#BookSupplUUID.`@com.sap.vocabularies.UI.v1.Hidden`.
//                                  kind Property
//                                  display_name @Hidden
//                                  enclosing_symbol scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/BookingSupplement#BookSupplUUID.
//                                  documentation
//                                  > Annotation `@com.sap.vocabularies.UI.v1.Hidden`
//                                  relationship scip-odata odata com.sap.vocabularies.UI.v1 . Hidden. reference
//                                ⌃ enclosing_range_end scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/BookingSupplement#BookSupplUUID.`@com.sap.vocabularies.UI.v1.Hidden`.
//                       ⌄ enclosing_range_start scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/BookingSupplement#to_Booking.`@com.sap.vocabularies.UI.v1.Hidden`.
    to_Booking           @UI.Hidden;
//  ^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/BookingSupplement#to_Booking.
//                        ^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . Hidden.
//                        ^^^^^^^^^ definition scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/BookingSupplement#to_Booking.`@com.sap.vocabularies.UI.v1.Hidden`.
//                                  kind Property
//                                  display_name @Hidden
//                                  enclosing_symbol scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/BookingSupplement#to_Booking.
//                                  documentation
//                                  > Annotation `@com.sap.vocabularies.UI.v1.Hidden`
//                                  relationship scip-odata odata com.sap.vocabularies.UI.v1 . Hidden. reference
//                                ⌃ enclosing_range_end scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/BookingSupplement#to_Booking.`@com.sap.vocabularies.UI.v1.Hidden`.
//                       ⌄ enclosing_range_start scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/BookingSupplement#to_Travel.`@com.sap.vocabularies.UI.v1.Hidden`.
    to_Travel            @UI.Hidden;
//  ^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/BookingSupplement#to_Travel.
//                        ^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . Hidden.
//                        ^^^^^^^^^ definition scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/BookingSupplement#to_Travel.`@com.sap.vocabularies.UI.v1.Hidden`.
//                                  kind Property
//                                  display_name @Hidden
//                                  enclosing_symbol scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/BookingSupplement#to_Travel.
//                                  documentation
//                                  > Annotation `@com.sap.vocabularies.UI.v1.Hidden`
//                                  relationship scip-odata odata com.sap.vocabularies.UI.v1 . Hidden. reference
//                                ⌃ enclosing_range_end scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/BookingSupplement#to_Travel.`@com.sap.vocabularies.UI.v1.Hidden`.
//                                                      ⌄ enclosing_range_start scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/BookingSupplement#to_Supplement.`@com.sap.vocabularies.Common.v1.Text`.
    to_Supplement        @title: '{i18n>SupplementID}'  @Common.Text: to_Supplement.Description;
//  ^^^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/BookingSupplement#to_Supplement.
//                        ^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . Label.
//                                      ^^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 i18n:SupplementID.
//                                                       ^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . Text.
//                                                       ^^^^^^^^^^^ definition scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/BookingSupplement#to_Supplement.`@com.sap.vocabularies.Common.v1.Text`.
//                                                                   kind Property
//                                                                   display_name @Text
//                                                                   enclosing_symbol scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/BookingSupplement#to_Supplement.
//                                                                   documentation
//                                                                   > Annotation `@com.sap.vocabularies.Common.v1.Text`
//                                                                   relationship scip-odata odata com.sap.vocabularies.Common.v1 . Text. reference
//                                                                    ^^^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/BookingSupplement#to_Supplement.
//                                                                                  ^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Supplement#Description.
//                                                                                            ⌃ enclosing_range_end scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/BookingSupplement#to_Supplement.`@com.sap.vocabularies.Common.v1.Text`.
//                                                      ⌄ enclosing_range_start scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/BookingSupplement#Price.`@Org.OData.Measures.V1.ISOCurrency`.
    Price                @title: '{i18n>Price}'         @Measures.ISOCurrency: (CurrencyCode.code);
//  ^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/BookingSupplement#Price.
//                        ^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . Label.
//                                      ^^^^^ reference scip-cap npm @capire/sflight 1.0.0 i18n:Price.
//                                                       ^^^^^^^^^^^^^^^^^^^^ reference scip-odata odata Org.OData.Measures.V1 . ISOCurrency.
//                                                       ^^^^^^^^^^^^^^^^^^^^ definition scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/BookingSupplement#Price.`@Org.OData.Measures.V1.ISOCurrency`.
//                                                                            kind Property
//                                                                            display_name @ISOCurrency
//                                                                            enclosing_symbol scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/BookingSupplement#Price.
//                                                                            documentation
//                                                                            > Annotation `@Org.OData.Measures.V1.ISOCurrency`
//                                                                            relationship scip-odata odata Org.OData.Measures.V1 . ISOCurrency. reference
//                                                                              ^^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/BookingSupplement#CurrencyCode.
//                                                                                           ^^^^ reference scip-cap npm @sap/cds . sap/common/Currencies#code.
//                                                                                               ⌃ enclosing_range_end scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/BookingSupplement#Price.`@Org.OData.Measures.V1.ISOCurrency`.
    BookingSupplementID  @title: '{i18n>BookingSupplementID}';
//  ^^^^^^^^^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/BookingSupplement#BookingSupplementID.
//                        ^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . Label.
//                                      ^^^^^^^^^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 i18n:BookingSupplementID.
    CurrencyCode         @title: '{i18n>CurrencyCode}';
//  ^^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/BookingSupplement#CurrencyCode.
//                        ^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . Label.
//                                      ^^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 i18n:CurrencyCode.
  }
  
  annotate schema.TravelAgency with @title: '{i18n>TravelAgency}' {
//         ^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/
//                ^^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/TravelAgency#
//                                   ^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . Label.
//                                                 ^^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 i18n:TravelAgency.
//                                              ⌄ enclosing_range_start scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/TravelAgency#AgencyID.`@com.sap.vocabularies.Common.v1.Text`.
    AgencyID     @title: '{i18n>AgencyID}'      @Common.Text: Name;
//  ^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/TravelAgency#AgencyID.
//                ^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . Label.
//                              ^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 i18n:AgencyID.
//                                               ^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . Text.
//                                               ^^^^^^^^^^^ definition scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/TravelAgency#AgencyID.`@com.sap.vocabularies.Common.v1.Text`.
//                                                           kind Property
//                                                           display_name @Text
//                                                           enclosing_symbol scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/TravelAgency#AgencyID.
//                                                           documentation
//                                                           > Annotation `@com.sap.vocabularies.Common.v1.Text`
//                                                           relationship scip-odata odata com.sap.vocabularies.Common.v1 . Text. reference
//                                                            ^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/TravelAgency#Name.
//                                                               ⌃ enclosing_range_end scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/TravelAgency#AgencyID.`@com.sap.vocabularies.Common.v1.Text`.
    Name         @title: '{i18n>AgencyName}';
//  ^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/TravelAgency#Name.
//                ^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . Label.
//                              ^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 i18n:AgencyName.
    Street       @title: '{i18n>Street}';
//  ^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/TravelAgency#Street.
//                ^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . Label.
//                              ^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 i18n:Street.
    PostalCode   @title: '{i18n>PostalCode}';
//  ^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/TravelAgency#PostalCode.
//                ^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . Label.
//                              ^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 i18n:PostalCode.
    City         @title: '{i18n>City}';
//  ^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/TravelAgency#City.
//                ^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . Label.
//                              ^^^^ reference scip-cap npm @capire/sflight 1.0.0 i18n:City.
    CountryCode  @title: '{i18n>CountryCode}';
//  ^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/TravelAgency#CountryCode.
//                ^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . Label.
//                              ^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 i18n:CountryCode.
    PhoneNumber  @title: '{i18n>PhoneNumber}';
//  ^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/TravelAgency#PhoneNumber.
//                ^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . Label.
//                              ^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 i18n:PhoneNumber.
    EMailAddress @title: '{i18n>EMailAddress}';
//  ^^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/TravelAgency#EMailAddress.
//                ^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . Label.
//                              ^^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 i18n:EMailAddress.
    WebAddress   @title: '{i18n>WebAddress}';
//  ^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/TravelAgency#WebAddress.
//                ^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . Label.
//                              ^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 i18n:WebAddress.
  }
  
  annotate schema.Passenger with @title: '{i18n>Passenger}' {
//         ^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/
//                ^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Passenger#
//                                ^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . Label.
//                                              ^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 i18n:Passenger.
//                                              ⌄ enclosing_range_start scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Passenger#CustomerID.`@com.sap.vocabularies.Common.v1.Text`.
    CustomerID   @title: '{i18n>CustomerID}'    @Common.Text: LastName;
//  ^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Passenger#CustomerID.
//                ^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . Label.
//                              ^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 i18n:CustomerID.
//                                               ^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . Text.
//                                               ^^^^^^^^^^^ definition scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Passenger#CustomerID.`@com.sap.vocabularies.Common.v1.Text`.
//                                                           kind Property
//                                                           display_name @Text
//                                                           enclosing_symbol scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Passenger#CustomerID.
//                                                           documentation
//                                                           > Annotation `@com.sap.vocabularies.Common.v1.Text`
//                                                           relationship scip-odata odata com.sap.vocabularies.Common.v1 . Text. reference
//                                                            ^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Passenger#LastName.
//                                                                   ⌃ enclosing_range_end scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Passenger#CustomerID.`@com.sap.vocabularies.Common.v1.Text`.
    FirstName    @title: '{i18n>FirstName}';
//  ^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Passenger#FirstName.
//                ^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . Label.
//                              ^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 i18n:FirstName.
    LastName     @title: '{i18n>LastName}';
//  ^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Passenger#LastName.
//                ^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . Label.
//                              ^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 i18n:LastName.
    Title        @title: '{i18n>Title}';
//  ^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Passenger#Title.
//                ^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . Label.
//                              ^^^^^ reference scip-cap npm @capire/sflight 1.0.0 i18n:Title.
    Street       @title: '{i18n>Street}';
//  ^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Passenger#Street.
//                ^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . Label.
//                              ^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 i18n:Street.
    PostalCode   @title: '{i18n>PostalCode}';
//  ^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Passenger#PostalCode.
//                ^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . Label.
//                              ^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 i18n:PostalCode.
    City         @title: '{i18n>City}';
//  ^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Passenger#City.
//                ^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . Label.
//                              ^^^^ reference scip-cap npm @capire/sflight 1.0.0 i18n:City.
    CountryCode  @title: '{i18n>CountryCode}';
//  ^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Passenger#CountryCode.
//                ^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . Label.
//                              ^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 i18n:CountryCode.
    PhoneNumber  @title: '{i18n>PhoneNumber}';
//  ^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Passenger#PhoneNumber.
//                ^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . Label.
//                              ^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 i18n:PhoneNumber.
    EMailAddress @title: '{i18n>EMailAddress}';
//  ^^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Passenger#EMailAddress.
//                ^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . Label.
//                              ^^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 i18n:EMailAddress.
  }
  
  annotate schema.Airline with @title: '{i18n>Airline}' {
//         ^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/
//                ^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Airline#
//                              ^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . Label.
//                                            ^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 i18n:Airline.
//                                              ⌄ enclosing_range_start scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Airline#AirlineID.`@com.sap.vocabularies.Common.v1.Text`.
    AirlineID    @title: '{i18n>AirlineID}'     @Common.Text: Name;
//  ^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Airline#AirlineID.
//                ^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . Label.
//                              ^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 i18n:AirlineID.
//                                               ^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . Text.
//                                               ^^^^^^^^^^^ definition scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Airline#AirlineID.`@com.sap.vocabularies.Common.v1.Text`.
//                                                           kind Property
//                                                           display_name @Text
//                                                           enclosing_symbol scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Airline#AirlineID.
//                                                           documentation
//                                                           > Annotation `@com.sap.vocabularies.Common.v1.Text`
//                                                           relationship scip-odata odata com.sap.vocabularies.Common.v1 . Text. reference
//                                                            ^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Airline#Name.
//                                                               ⌃ enclosing_range_end scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Airline#AirlineID.`@com.sap.vocabularies.Common.v1.Text`.
    Name         @title: '{i18n>Name}';
//  ^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Airline#Name.
//                ^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . Label.
//                              ^^^^ reference scip-cap npm @capire/sflight 1.0.0 i18n:Name.
    CurrencyCode @title: '{i18n>CurrencyCode}';
//  ^^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Airline#CurrencyCode.
//                ^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . Label.
//                              ^^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 i18n:CurrencyCode.
  }
  
  annotate schema.Flight with @title: '{i18n>Flight}' {
//         ^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/
//                ^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Flight#
//                             ^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . Label.
//                                           ^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 i18n:Flight.
    AirlineID     @title: '{i18n>AirlineID}';
//  ^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Flight#AirlineID.
//                 ^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . Label.
//                               ^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 i18n:AirlineID.
    FlightDate    @title: '{i18n>FlightDate}';
//  ^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Flight#FlightDate.
//                 ^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . Label.
//                               ^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 i18n:FlightDate.
    ConnectionID  @title: '{i18n>ConnectionID}';
//  ^^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Flight#ConnectionID.
//                 ^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . Label.
//                               ^^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 i18n:ConnectionID.
    CurrencyCode  @title: '{i18n>CurrencyCode}';
//  ^^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Flight#CurrencyCode.
//                 ^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . Label.
//                               ^^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 i18n:CurrencyCode.
//                                              ⌄ enclosing_range_start scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Flight#Price.`@Org.OData.Measures.V1.ISOCurrency`.
    Price         @title: '{i18n>Price}'        @Measures.ISOCurrency: (CurrencyCode.code);
//  ^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Flight#Price.
//                 ^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . Label.
//                               ^^^^^ reference scip-cap npm @capire/sflight 1.0.0 i18n:Price.
//                                               ^^^^^^^^^^^^^^^^^^^^ reference scip-odata odata Org.OData.Measures.V1 . ISOCurrency.
//                                               ^^^^^^^^^^^^^^^^^^^^ definition scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Flight#Price.`@Org.OData.Measures.V1.ISOCurrency`.
//                                                                    kind Property
//                                                                    display_name @ISOCurrency
//                                                                    enclosing_symbol scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Flight#Price.
//                                                                    documentation
//                                                                    > Annotation `@Org.OData.Measures.V1.ISOCurrency`
//                                                                    relationship scip-odata odata Org.OData.Measures.V1 . ISOCurrency. reference
//                                                                      ^^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Flight#CurrencyCode.
//                                                                                   ^^^^ reference scip-cap npm @sap/cds . sap/common/Currencies#code.
//                                                                                       ⌃ enclosing_range_end scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Flight#Price.`@Org.OData.Measures.V1.ISOCurrency`.
    PlaneType     @title: '{i18n>PlaneType}';
//  ^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Flight#PlaneType.
//                 ^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . Label.
//                               ^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 i18n:PlaneType.
    MaximumSeats  @title: '{i18n>MaximumSeats}';
//  ^^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Flight#MaximumSeats.
//                 ^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . Label.
//                               ^^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 i18n:MaximumSeats.
    OccupiedSeats @title: '{i18n>OccupiedSeats}';
//  ^^^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Flight#OccupiedSeats.
//                 ^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . Label.
//                               ^^^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 i18n:OccupiedSeats.
  }
  
  annotate schema.Supplement with @title: '{i18n>Supplement}' {
//         ^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/
//                ^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Supplement#
//                                 ^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . Label.
//                                               ^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 i18n:Supplement.
//                                              ⌄ enclosing_range_start scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Supplement#SupplementID.`@com.sap.vocabularies.Common.v1.Text`.
    SupplementID @title: '{i18n>SupplementID}'  @Common.Text: Description;
//  ^^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Supplement#SupplementID.
//                ^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . Label.
//                              ^^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 i18n:SupplementID.
//                                               ^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . Text.
//                                               ^^^^^^^^^^^ definition scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Supplement#SupplementID.`@com.sap.vocabularies.Common.v1.Text`.
//                                                           kind Property
//                                                           display_name @Text
//                                                           enclosing_symbol scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Supplement#SupplementID.
//                                                           documentation
//                                                           > Annotation `@com.sap.vocabularies.Common.v1.Text`
//                                                           relationship scip-odata odata com.sap.vocabularies.Common.v1 . Text. reference
//                                                            ^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Supplement#Description.
//                                                                      ⌃ enclosing_range_end scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Supplement#SupplementID.`@com.sap.vocabularies.Common.v1.Text`.
//                                              ⌄ enclosing_range_start scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Supplement#Price.`@Org.OData.Measures.V1.ISOCurrency`.
    Price        @title: '{i18n>Price}'         @Measures.ISOCurrency: (CurrencyCode.code);
//  ^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Supplement#Price.
//                ^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . Label.
//                              ^^^^^ reference scip-cap npm @capire/sflight 1.0.0 i18n:Price.
//                                               ^^^^^^^^^^^^^^^^^^^^ reference scip-odata odata Org.OData.Measures.V1 . ISOCurrency.
//                                               ^^^^^^^^^^^^^^^^^^^^ definition scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Supplement#Price.`@Org.OData.Measures.V1.ISOCurrency`.
//                                                                    kind Property
//                                                                    display_name @ISOCurrency
//                                                                    enclosing_symbol scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Supplement#Price.
//                                                                    documentation
//                                                                    > Annotation `@Org.OData.Measures.V1.ISOCurrency`
//                                                                    relationship scip-odata odata Org.OData.Measures.V1 . ISOCurrency. reference
//                                                                      ^^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Supplement#CurrencyCode.
//                                                                                   ^^^^ reference scip-cap npm @sap/cds . sap/common/Currencies#code.
//                                                                                       ⌃ enclosing_range_end scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Supplement#Price.`@Org.OData.Measures.V1.ISOCurrency`.
    CurrencyCode @title: '{i18n>CurrencyCode}';
//  ^^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Supplement#CurrencyCode.
//                ^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . Label.
//                              ^^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 i18n:CurrencyCode.
    Description  @title: '{i18n>Description}';
//  ^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Supplement#Description.
//                ^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . Label.
//                              ^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 i18n:Description.
  }
  
