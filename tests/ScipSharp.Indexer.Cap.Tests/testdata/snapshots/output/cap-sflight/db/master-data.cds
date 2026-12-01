  using { Currency, Country, custom.managed, sap } from './common';
//        ^^^^^^^^ reference scip-cap npm @sap/cds . Currency#
//                  ^^^^^^^ reference scip-cap npm @sap/cds . Country#
//                           ^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 custom/
//                                  ^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 custom/managed#
//                                           ^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/
//⌄ enclosing_range_start scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/
  namespace sap.fe.cap.travel;
//          ^^^^^^^^^^^^^^^^^ definition scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/
//                            kind Namespace
//                            display_name travel
//                           ⌃ enclosing_range_end scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/
  
  // ensure all masterdata entities are available to clients
//⌄ enclosing_range_start scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/MasterData#
  @cds.autoexpose @readonly
//                 ^^^^^^^^ reference scip-odata odata Org.OData.Capabilities.V1 . InsertRestrictions.
//                 ^^^^^^^^ reference scip-odata odata Org.OData.Capabilities.V1 . UpdateRestrictions.
//                 ^^^^^^^^ reference scip-odata odata Org.OData.Capabilities.V1 . DeleteRestrictions.
  aspect MasterData {}
//       ^^^^^^^^^^ definition scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/MasterData#
//                  kind Mixin
//                  display_name MasterData
//                  signature_documentation
//                  > aspect MasterData
//                   ⌃ enclosing_range_end scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/MasterData#
  
  
//⌄ enclosing_range_start scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Airline#
  entity Airline : MasterData {
//       ^^^^^^^ definition scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Airline#
//               kind Class
//               display_name Airline
//               signature_documentation
//               > entity Airline : MasterData
//               relationship scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/MasterData# implementation
//                 ^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/MasterData#
//  ⌄ enclosing_range_start scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Airline#AirlineID.
    key AirlineID : String(3);
//      ^^^^^^^^^ definition scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Airline#AirlineID.
//                kind Field
//                display_name AirlineID
//                signature_documentation
//                > AirlineID : String(3)
//                enclosing_symbol scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Airline#
//                relationship scip-cap npm @sap/cds . cds/String# type_definition
//                  ^^^^^^ reference scip-cap npm @sap/cds . cds/String#
//                          ⌃ enclosing_range_end scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Airline#AirlineID.
//  ⌄ enclosing_range_start scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Airline#Name.
    Name          : String(40);
//  ^^^^ definition scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Airline#Name.
//       kind Field
//       display_name Name
//       signature_documentation
//       > Name : String(40)
//       enclosing_symbol scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Airline#
//       relationship scip-cap npm @sap/cds . cds/String# type_definition
//                  ^^^^^^ reference scip-cap npm @sap/cds . cds/String#
//                           ⌃ enclosing_range_end scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Airline#Name.
//  ⌄ enclosing_range_start scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Airline#CurrencyCode.
    CurrencyCode  : Currency;
//  ^^^^^^^^^^^^ definition scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Airline#CurrencyCode.
//               kind Field
//               display_name CurrencyCode
//               signature_documentation
//               > CurrencyCode : Currency
//               enclosing_symbol scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Airline#
//               relationship scip-cap npm @sap/cds . Currency# type_definition
//                  ^^^^^^^^ reference scip-cap npm @sap/cds . Currency#
//                         ⌃ enclosing_range_end scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Airline#CurrencyCode.
//  ⌄ enclosing_range_start scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Airline#AirlinePicURL.
//                                     ⌄ enclosing_range_start scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Airline#AirlinePicURL.`@com.sap.vocabularies.UI.v1.IsImageURL`.
    AirlinePicURL : String      @UI : {IsImageURL : true};
//  ^^^^^^^^^^^^^ definition scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Airline#AirlinePicURL.
//                kind Field
//                display_name AirlinePicURL
//                signature_documentation
//                > AirlinePicURL : String
//                enclosing_symbol scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Airline#
//                relationship scip-cap npm @sap/cds . cds/String# type_definition
//                  ^^^^^^ reference scip-cap npm @sap/cds . cds/String#
//                                     ^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . IsImageURL.
//                                     ^^^^^^^^^^ definition scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Airline#AirlinePicURL.`@com.sap.vocabularies.UI.v1.IsImageURL`.
//                                                kind Property
//                                                display_name @IsImageURL
//                                                enclosing_symbol scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Airline#AirlinePicURL.
//                                                documentation
//                                                > Annotation `@com.sap.vocabularies.UI.v1.IsImageURL`
//                                                relationship scip-odata odata com.sap.vocabularies.UI.v1 . IsImageURL. reference
//                                                     ⌃ enclosing_range_end scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Airline#AirlinePicURL.`@com.sap.vocabularies.UI.v1.IsImageURL`.
//                                                      ⌃ enclosing_range_end scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Airline#AirlinePicURL.
  
  };
// ⌃ enclosing_range_end scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Airline#
  
//⌄ enclosing_range_start scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Airport#
  entity Airport : MasterData {
//       ^^^^^^^ definition scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Airport#
//               kind Class
//               display_name Airport
//               signature_documentation
//               > entity Airport : MasterData
//               relationship scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/MasterData# implementation
//                 ^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/MasterData#
//  ⌄ enclosing_range_start scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Airport#AirportID.
    key AirportID : String(3);
//      ^^^^^^^^^ definition scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Airport#AirportID.
//                kind Field
//                display_name AirportID
//                signature_documentation
//                > AirportID : String(3)
//                enclosing_symbol scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Airport#
//                relationship scip-cap npm @sap/cds . cds/String# type_definition
//                  ^^^^^^ reference scip-cap npm @sap/cds . cds/String#
//                          ⌃ enclosing_range_end scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Airport#AirportID.
//  ⌄ enclosing_range_start scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Airport#Name.
    Name          : String(40);
//  ^^^^ definition scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Airport#Name.
//       kind Field
//       display_name Name
//       signature_documentation
//       > Name : String(40)
//       enclosing_symbol scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Airport#
//       relationship scip-cap npm @sap/cds . cds/String# type_definition
//                  ^^^^^^ reference scip-cap npm @sap/cds . cds/String#
//                           ⌃ enclosing_range_end scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Airport#Name.
//  ⌄ enclosing_range_start scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Airport#City.
    City          : String(40);
//  ^^^^ definition scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Airport#City.
//       kind Field
//       display_name City
//       signature_documentation
//       > City : String(40)
//       enclosing_symbol scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Airport#
//       relationship scip-cap npm @sap/cds . cds/String# type_definition
//                  ^^^^^^ reference scip-cap npm @sap/cds . cds/String#
//                           ⌃ enclosing_range_end scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Airport#City.
//  ⌄ enclosing_range_start scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Airport#CountryCode.
    CountryCode   : Country;
//  ^^^^^^^^^^^ definition scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Airport#CountryCode.
//              kind Field
//              display_name CountryCode
//              signature_documentation
//              > CountryCode : Country
//              enclosing_symbol scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Airport#
//              relationship scip-cap npm @sap/cds . Country# type_definition
//                  ^^^^^^^ reference scip-cap npm @sap/cds . Country#
//                        ⌃ enclosing_range_end scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Airport#CountryCode.
  };
// ⌃ enclosing_range_end scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Airport#
  
  
//⌄ enclosing_range_start scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Supplement#
  entity Supplement : managed, MasterData {
//       ^^^^^^^^^^ definition scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Supplement#
//                  kind Class
//                  display_name Supplement
//                  signature_documentation
//                  > entity Supplement : managed, MasterData
//                  relationship scip-cap npm @capire/sflight 1.0.0 custom/managed# implementation
//                  relationship scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/MasterData# implementation
//                    ^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 custom/managed#
//                             ^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/MasterData#
//  ⌄ enclosing_range_start scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Supplement#SupplementID.
    key SupplementID : String(10);
//      ^^^^^^^^^^^^ definition scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Supplement#SupplementID.
//                   kind Field
//                   display_name SupplementID
//                   signature_documentation
//                   > SupplementID : String(10)
//                   enclosing_symbol scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Supplement#
//                   relationship scip-cap npm @sap/cds . cds/String# type_definition
//                     ^^^^^^ reference scip-cap npm @sap/cds . cds/String#
//                              ⌃ enclosing_range_end scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Supplement#SupplementID.
//  ⌄ enclosing_range_start scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Supplement#Price.
    Price            : Decimal(16, 3);
//  ^^^^^ definition scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Supplement#Price.
//        kind Field
//        display_name Price
//        signature_documentation
//        > Price : Decimal(16, 3)
//        enclosing_symbol scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Supplement#
//        relationship scip-cap npm @sap/cds . cds/Decimal# type_definition
//                     ^^^^^^^ reference scip-cap npm @sap/cds . cds/Decimal#
//                                  ⌃ enclosing_range_end scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Supplement#Price.
//  ⌄ enclosing_range_start scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Supplement#Type.
    Type             : Association to SupplementType;
//  ^^^^ definition scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Supplement#Type.
//       kind Field
//       display_name Type
//       signature_documentation
//       > Type : Association to SupplementType
//       enclosing_symbol scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Supplement#
//       relationship scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/SupplementType# type_definition
//                                    ^^^^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/SupplementType#
//                                                 ⌃ enclosing_range_end scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Supplement#Type.
//  ⌄ enclosing_range_start scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Supplement#Description.
    Description      : localized String(1024);
//  ^^^^^^^^^^^ definition scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Supplement#Description.
//              kind Field
//              display_name Description
//              signature_documentation
//              > Description : localized String(1024)
//              enclosing_symbol scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Supplement#
//              relationship scip-cap npm @sap/cds . cds/String# type_definition
//                               ^^^^^^ reference scip-cap npm @sap/cds . cds/String#
//                                          ⌃ enclosing_range_end scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Supplement#Description.
//  ⌄ enclosing_range_start scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Supplement#CurrencyCode.
    CurrencyCode     : Currency;
//  ^^^^^^^^^^^^ definition scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Supplement#CurrencyCode.
//               kind Field
//               display_name CurrencyCode
//               signature_documentation
//               > CurrencyCode : Currency
//               enclosing_symbol scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Supplement#
//               relationship scip-cap npm @sap/cds . Currency# type_definition
//                     ^^^^^^^^ reference scip-cap npm @sap/cds . Currency#
//                            ⌃ enclosing_range_end scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Supplement#CurrencyCode.
  };
// ⌃ enclosing_range_end scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Supplement#
  
//⌄ enclosing_range_start scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Flight#
  entity Flight : MasterData {
//       ^^^^^^ definition scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Flight#
//              kind Class
//              display_name Flight
//              signature_documentation
//              > entity Flight : MasterData
//              relationship scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/MasterData# implementation
//                ^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/MasterData#
    // TODO:
    // when cuid is added, the to_Airline & to_Connection can be made managed association,
    // furthermore the AirlineID and ConnectionID can be removed,
    // they will be replaced by the generate FKs for to_Airline & to_Connection
//  ⌄ enclosing_range_start scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Flight#AirlineID.
    key AirlineID    : String(3);
//      ^^^^^^^^^ definition scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Flight#AirlineID.
//                kind Field
//                display_name AirlineID
//                signature_documentation
//                > AirlineID : String(3)
//                enclosing_symbol scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Flight#
//                relationship scip-cap npm @sap/cds . cds/String# type_definition
//                     ^^^^^^ reference scip-cap npm @sap/cds . cds/String#
//                             ⌃ enclosing_range_end scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Flight#AirlineID.
//  ⌄ enclosing_range_start scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Flight#FlightDate.
    key FlightDate   : Date;
//      ^^^^^^^^^^ definition scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Flight#FlightDate.
//                 kind Field
//                 display_name FlightDate
//                 signature_documentation
//                 > FlightDate : Date
//                 enclosing_symbol scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Flight#
//                 relationship scip-cap npm @sap/cds . cds/Date# type_definition
//                     ^^^^ reference scip-cap npm @sap/cds . cds/Date#
//                        ⌃ enclosing_range_end scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Flight#FlightDate.
//  ⌄ enclosing_range_start scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Flight#ConnectionID.
    key ConnectionID : String(4);
//      ^^^^^^^^^^^^ definition scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Flight#ConnectionID.
//                   kind Field
//                   display_name ConnectionID
//                   signature_documentation
//                   > ConnectionID : String(4)
//                   enclosing_symbol scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Flight#
//                   relationship scip-cap npm @sap/cds . cds/String# type_definition
//                     ^^^^^^ reference scip-cap npm @sap/cds . cds/String#
//                             ⌃ enclosing_range_end scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Flight#ConnectionID.
  
//  ⌄ enclosing_range_start scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Flight#Price.
    Price            : Decimal(16, 3);
//  ^^^^^ definition scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Flight#Price.
//        kind Field
//        display_name Price
//        signature_documentation
//        > Price : Decimal(16, 3)
//        enclosing_symbol scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Flight#
//        relationship scip-cap npm @sap/cds . cds/Decimal# type_definition
//                     ^^^^^^^ reference scip-cap npm @sap/cds . cds/Decimal#
//                                  ⌃ enclosing_range_end scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Flight#Price.
//  ⌄ enclosing_range_start scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Flight#CurrencyCode.
    CurrencyCode     : Currency;
//  ^^^^^^^^^^^^ definition scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Flight#CurrencyCode.
//               kind Field
//               display_name CurrencyCode
//               signature_documentation
//               > CurrencyCode : Currency
//               enclosing_symbol scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Flight#
//               relationship scip-cap npm @sap/cds . Currency# type_definition
//                     ^^^^^^^^ reference scip-cap npm @sap/cds . Currency#
//                            ⌃ enclosing_range_end scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Flight#CurrencyCode.
//  ⌄ enclosing_range_start scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Flight#PlaneType.
    PlaneType        : String(10);
//  ^^^^^^^^^ definition scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Flight#PlaneType.
//            kind Field
//            display_name PlaneType
//            signature_documentation
//            > PlaneType : String(10)
//            enclosing_symbol scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Flight#
//            relationship scip-cap npm @sap/cds . cds/String# type_definition
//                     ^^^^^^ reference scip-cap npm @sap/cds . cds/String#
//                              ⌃ enclosing_range_end scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Flight#PlaneType.
//  ⌄ enclosing_range_start scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Flight#MaximumSeats.
    MaximumSeats     : Integer;
//  ^^^^^^^^^^^^ definition scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Flight#MaximumSeats.
//               kind Field
//               display_name MaximumSeats
//               signature_documentation
//               > MaximumSeats : Integer
//               enclosing_symbol scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Flight#
//               relationship scip-cap npm @sap/cds . cds/Integer# type_definition
//                     ^^^^^^^ reference scip-cap npm @sap/cds . cds/Integer#
//                           ⌃ enclosing_range_end scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Flight#MaximumSeats.
//  ⌄ enclosing_range_start scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Flight#OccupiedSeats.
    OccupiedSeats    : Integer;
//  ^^^^^^^^^^^^^ definition scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Flight#OccupiedSeats.
//                kind Field
//                display_name OccupiedSeats
//                signature_documentation
//                > OccupiedSeats : Integer
//                enclosing_symbol scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Flight#
//                relationship scip-cap npm @sap/cds . cds/Integer# type_definition
//                     ^^^^^^^ reference scip-cap npm @sap/cds . cds/Integer#
//                           ⌃ enclosing_range_end scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Flight#OccupiedSeats.
  
//  ⌄ enclosing_range_start scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Flight#to_Airline.
    to_Airline       : Association to Airline on to_Airline.AirlineID = AirlineID;
//  ^^^^^^^^^^ definition scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Flight#to_Airline.
//             kind Field
//             display_name to_Airline
//             signature_documentation
//             > to_Airline : Association to Airline on to_Airline.AirlineID = AirlineID
//             enclosing_symbol scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Flight#
//             relationship scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Airline# type_definition
//                                    ^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Airline#
//                                               ^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Flight#to_Airline.
//                                                          ^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Airline#AirlineID.
//                                                                      ^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Flight#AirlineID.
//                                                                              ⌃ enclosing_range_end scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Flight#to_Airline.
//  ⌄ enclosing_range_start scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Flight#to_Connection.
    to_Connection    : Association to FlightConnection on to_Connection.AirlineID = AirlineID
//  ^^^^^^^^^^^^^ definition scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Flight#to_Connection.
//                kind Field
//                display_name to_Connection
//                signature_documentation
//                > to_Connection : Association to FlightConnection on to_Connection.AirlineID = AirlineID and to_Connection.ConnectionID = ConnectionID
//                enclosing_symbol scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Flight#
//                relationship scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/FlightConnection# type_definition
//                                    ^^^^^^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/FlightConnection#
//                                                        ^^^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Flight#to_Connection.
//                                                                      ^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/FlightConnection#AirlineID.
//                                                                                  ^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Flight#AirlineID.
                         and to_Connection.ConnectionID = ConnectionID;
//                           ^^^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Flight#to_Connection.
//                                         ^^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/FlightConnection#ConnectionID.
//                                                        ^^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Flight#ConnectionID.
//                                                                   ⌃ enclosing_range_end scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Flight#to_Connection.
  };
// ⌃ enclosing_range_end scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Flight#
  
//⌄ enclosing_range_start scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/FlightConnection#
  entity FlightConnection : MasterData {
//       ^^^^^^^^^^^^^^^^ definition scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/FlightConnection#
//                        kind Class
//                        display_name FlightConnection
//                        signature_documentation
//                        > entity FlightConnection : MasterData
//                        relationship scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/MasterData# implementation
//                          ^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/MasterData#
    // TODO:
    // once the TODO in Flight is done, similar change can be applied here
    // to_Airline can be managed association and AirlineID can be removed
    // and will be replaced with the generated FK
//  ⌄ enclosing_range_start scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/FlightConnection#ConnectionID.
    key ConnectionID   : String(4);
//      ^^^^^^^^^^^^ definition scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/FlightConnection#ConnectionID.
//                   kind Field
//                   display_name ConnectionID
//                   signature_documentation
//                   > ConnectionID : String(4)
//                   enclosing_symbol scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/FlightConnection#
//                   relationship scip-cap npm @sap/cds . cds/String# type_definition
//                       ^^^^^^ reference scip-cap npm @sap/cds . cds/String#
//                               ⌃ enclosing_range_end scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/FlightConnection#ConnectionID.
//  ⌄ enclosing_range_start scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/FlightConnection#AirlineID.
    key AirlineID      : String(3);
//      ^^^^^^^^^ definition scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/FlightConnection#AirlineID.
//                kind Field
//                display_name AirlineID
//                signature_documentation
//                > AirlineID : String(3)
//                enclosing_symbol scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/FlightConnection#
//                relationship scip-cap npm @sap/cds . cds/String# type_definition
//                       ^^^^^^ reference scip-cap npm @sap/cds . cds/String#
//                               ⌃ enclosing_range_end scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/FlightConnection#AirlineID.
//  ⌄ enclosing_range_start scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/FlightConnection#DepartureAirport.
    DepartureAirport   : Association to Airport;
//  ^^^^^^^^^^^^^^^^ definition scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/FlightConnection#DepartureAirport.
//                   kind Field
//                   display_name DepartureAirport
//                   signature_documentation
//                   > DepartureAirport : Association to Airport
//                   enclosing_symbol scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/FlightConnection#
//                   relationship scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Airport# type_definition
//                                      ^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Airport#
//                                            ⌃ enclosing_range_end scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/FlightConnection#DepartureAirport.
//  ⌄ enclosing_range_start scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/FlightConnection#DestinationAirport.
    DestinationAirport : Association to Airport;
//  ^^^^^^^^^^^^^^^^^^ definition scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/FlightConnection#DestinationAirport.
//                     kind Field
//                     display_name DestinationAirport
//                     signature_documentation
//                     > DestinationAirport : Association to Airport
//                     enclosing_symbol scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/FlightConnection#
//                     relationship scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Airport# type_definition
//                                      ^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Airport#
//                                            ⌃ enclosing_range_end scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/FlightConnection#DestinationAirport.
//  ⌄ enclosing_range_start scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/FlightConnection#DepartureTime.
    DepartureTime      : Time;
//  ^^^^^^^^^^^^^ definition scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/FlightConnection#DepartureTime.
//                kind Field
//                display_name DepartureTime
//                signature_documentation
//                > DepartureTime : Time
//                enclosing_symbol scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/FlightConnection#
//                relationship scip-cap npm @sap/cds . cds/Time# type_definition
//                       ^^^^ reference scip-cap npm @sap/cds . cds/Time#
//                          ⌃ enclosing_range_end scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/FlightConnection#DepartureTime.
//  ⌄ enclosing_range_start scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/FlightConnection#ArrivalTime.
    ArrivalTime        : Time;
//  ^^^^^^^^^^^ definition scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/FlightConnection#ArrivalTime.
//              kind Field
//              display_name ArrivalTime
//              signature_documentation
//              > ArrivalTime : Time
//              enclosing_symbol scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/FlightConnection#
//              relationship scip-cap npm @sap/cds . cds/Time# type_definition
//                       ^^^^ reference scip-cap npm @sap/cds . cds/Time#
//                          ⌃ enclosing_range_end scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/FlightConnection#ArrivalTime.
//  ⌄ enclosing_range_start scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/FlightConnection#Distance.
    Distance           : Integer;
//  ^^^^^^^^ definition scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/FlightConnection#Distance.
//           kind Field
//           display_name Distance
//           signature_documentation
//           > Distance : Integer
//           enclosing_symbol scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/FlightConnection#
//           relationship scip-cap npm @sap/cds . cds/Integer# type_definition
//                       ^^^^^^^ reference scip-cap npm @sap/cds . cds/Integer#
//                             ⌃ enclosing_range_end scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/FlightConnection#Distance.
//  ⌄ enclosing_range_start scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/FlightConnection#DistanceUnit.
    DistanceUnit       : String(3);
//  ^^^^^^^^^^^^ definition scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/FlightConnection#DistanceUnit.
//               kind Field
//               display_name DistanceUnit
//               signature_documentation
//               > DistanceUnit : String(3)
//               enclosing_symbol scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/FlightConnection#
//               relationship scip-cap npm @sap/cds . cds/String# type_definition
//                       ^^^^^^ reference scip-cap npm @sap/cds . cds/String#
//                               ⌃ enclosing_range_end scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/FlightConnection#DistanceUnit.
  
//  ⌄ enclosing_range_start scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/FlightConnection#to_Airline.
    to_Airline         : Association to Airline
//  ^^^^^^^^^^ definition scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/FlightConnection#to_Airline.
//             kind Field
//             display_name to_Airline
//             signature_documentation
//             > to_Airline : Association to Airline on to_Airline.AirlineID = AirlineID
//             enclosing_symbol scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/FlightConnection#
//             relationship scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Airline# type_definition
//                                      ^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Airline#
                           on to_Airline.AirlineID = AirlineID;
//                            ^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/FlightConnection#to_Airline.
//                                       ^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Airline#AirlineID.
//                                                   ^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/FlightConnection#AirlineID.
//                                                           ⌃ enclosing_range_end scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/FlightConnection#to_Airline.
  };
// ⌃ enclosing_range_end scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/FlightConnection#
  
  // showcasing unique constrains ??
  // @assert.unique.email: [EMailAddress]
//⌄ enclosing_range_start scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Passenger#
  entity Passenger : managed, MasterData {
//       ^^^^^^^^^ definition scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Passenger#
//                 kind Class
//                 display_name Passenger
//                 signature_documentation
//                 > entity Passenger : managed, MasterData
//                 relationship scip-cap npm @capire/sflight 1.0.0 custom/managed# implementation
//                 relationship scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/MasterData# implementation
//                   ^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 custom/managed#
//                            ^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/MasterData#
//  ⌄ enclosing_range_start scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Passenger#CustomerID.
    key CustomerID : String(6);
//      ^^^^^^^^^^ definition scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Passenger#CustomerID.
//                 kind Field
//                 display_name CustomerID
//                 signature_documentation
//                 > CustomerID : String(6)
//                 enclosing_symbol scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Passenger#
//                 relationship scip-cap npm @sap/cds . cds/String# type_definition
//                   ^^^^^^ reference scip-cap npm @sap/cds . cds/String#
//                           ⌃ enclosing_range_end scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Passenger#CustomerID.
//  ⌄ enclosing_range_start scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Passenger#FirstName.
    FirstName      : String(40);
//  ^^^^^^^^^ definition scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Passenger#FirstName.
//            kind Field
//            display_name FirstName
//            signature_documentation
//            > FirstName : String(40)
//            enclosing_symbol scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Passenger#
//            relationship scip-cap npm @sap/cds . cds/String# type_definition
//                   ^^^^^^ reference scip-cap npm @sap/cds . cds/String#
//                            ⌃ enclosing_range_end scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Passenger#FirstName.
//  ⌄ enclosing_range_start scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Passenger#LastName.
    LastName       : String(40);
//  ^^^^^^^^ definition scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Passenger#LastName.
//           kind Field
//           display_name LastName
//           signature_documentation
//           > LastName : String(40)
//           enclosing_symbol scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Passenger#
//           relationship scip-cap npm @sap/cds . cds/String# type_definition
//                   ^^^^^^ reference scip-cap npm @sap/cds . cds/String#
//                            ⌃ enclosing_range_end scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Passenger#LastName.
//  ⌄ enclosing_range_start scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Passenger#Title.
    Title          : String(10);
//  ^^^^^ definition scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Passenger#Title.
//        kind Field
//        display_name Title
//        signature_documentation
//        > Title : String(10)
//        enclosing_symbol scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Passenger#
//        relationship scip-cap npm @sap/cds . cds/String# type_definition
//                   ^^^^^^ reference scip-cap npm @sap/cds . cds/String#
//                            ⌃ enclosing_range_end scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Passenger#Title.
//  ⌄ enclosing_range_start scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Passenger#Street.
    Street         : String(60);
//  ^^^^^^ definition scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Passenger#Street.
//         kind Field
//         display_name Street
//         signature_documentation
//         > Street : String(60)
//         enclosing_symbol scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Passenger#
//         relationship scip-cap npm @sap/cds . cds/String# type_definition
//                   ^^^^^^ reference scip-cap npm @sap/cds . cds/String#
//                            ⌃ enclosing_range_end scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Passenger#Street.
//  ⌄ enclosing_range_start scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Passenger#PostalCode.
    PostalCode     : String(10);
//  ^^^^^^^^^^ definition scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Passenger#PostalCode.
//             kind Field
//             display_name PostalCode
//             signature_documentation
//             > PostalCode : String(10)
//             enclosing_symbol scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Passenger#
//             relationship scip-cap npm @sap/cds . cds/String# type_definition
//                   ^^^^^^ reference scip-cap npm @sap/cds . cds/String#
//                            ⌃ enclosing_range_end scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Passenger#PostalCode.
//  ⌄ enclosing_range_start scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Passenger#City.
    City           : String(40);
//  ^^^^ definition scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Passenger#City.
//       kind Field
//       display_name City
//       signature_documentation
//       > City : String(40)
//       enclosing_symbol scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Passenger#
//       relationship scip-cap npm @sap/cds . cds/String# type_definition
//                   ^^^^^^ reference scip-cap npm @sap/cds . cds/String#
//                            ⌃ enclosing_range_end scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Passenger#City.
//  ⌄ enclosing_range_start scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Passenger#CountryCode.
    CountryCode    : Country;
//  ^^^^^^^^^^^ definition scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Passenger#CountryCode.
//              kind Field
//              display_name CountryCode
//              signature_documentation
//              > CountryCode : Country
//              enclosing_symbol scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Passenger#
//              relationship scip-cap npm @sap/cds . Country# type_definition
//                   ^^^^^^^ reference scip-cap npm @sap/cds . Country#
//                         ⌃ enclosing_range_end scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Passenger#CountryCode.
//  ⌄ enclosing_range_start scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Passenger#PhoneNumber.
    PhoneNumber    : String(30);
//  ^^^^^^^^^^^ definition scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Passenger#PhoneNumber.
//              kind Field
//              display_name PhoneNumber
//              signature_documentation
//              > PhoneNumber : String(30)
//              enclosing_symbol scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Passenger#
//              relationship scip-cap npm @sap/cds . cds/String# type_definition
//                   ^^^^^^ reference scip-cap npm @sap/cds . cds/String#
//                            ⌃ enclosing_range_end scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Passenger#PhoneNumber.
//  ⌄ enclosing_range_start scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Passenger#EMailAddress.
    EMailAddress   : String(256);
//  ^^^^^^^^^^^^ definition scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Passenger#EMailAddress.
//               kind Field
//               display_name EMailAddress
//               signature_documentation
//               > EMailAddress : String(256)
//               enclosing_symbol scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Passenger#
//               relationship scip-cap npm @sap/cds . cds/String# type_definition
//                   ^^^^^^ reference scip-cap npm @sap/cds . cds/String#
//                             ⌃ enclosing_range_end scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Passenger#EMailAddress.
  };
// ⌃ enclosing_range_end scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Passenger#
  
//⌄ enclosing_range_start scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/TravelAgency#
  entity TravelAgency : MasterData {
//       ^^^^^^^^^^^^ definition scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/TravelAgency#
//                    kind Class
//                    display_name TravelAgency
//                    signature_documentation
//                    > entity TravelAgency : MasterData
//                    relationship scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/MasterData# implementation
//                      ^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/MasterData#
//  ⌄ enclosing_range_start scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/TravelAgency#AgencyID.
    key AgencyID : String(6);
//      ^^^^^^^^ definition scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/TravelAgency#AgencyID.
//               kind Field
//               display_name AgencyID
//               signature_documentation
//               > AgencyID : String(6)
//               enclosing_symbol scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/TravelAgency#
//               relationship scip-cap npm @sap/cds . cds/String# type_definition
//                 ^^^^^^ reference scip-cap npm @sap/cds . cds/String#
//                         ⌃ enclosing_range_end scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/TravelAgency#AgencyID.
//  ⌄ enclosing_range_start scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/TravelAgency#Name.
    Name         : String(80);
//  ^^^^ definition scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/TravelAgency#Name.
//       kind Field
//       display_name Name
//       signature_documentation
//       > Name : String(80)
//       enclosing_symbol scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/TravelAgency#
//       relationship scip-cap npm @sap/cds . cds/String# type_definition
//                 ^^^^^^ reference scip-cap npm @sap/cds . cds/String#
//                          ⌃ enclosing_range_end scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/TravelAgency#Name.
//  ⌄ enclosing_range_start scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/TravelAgency#Street.
    Street       : String(60);
//  ^^^^^^ definition scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/TravelAgency#Street.
//         kind Field
//         display_name Street
//         signature_documentation
//         > Street : String(60)
//         enclosing_symbol scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/TravelAgency#
//         relationship scip-cap npm @sap/cds . cds/String# type_definition
//                 ^^^^^^ reference scip-cap npm @sap/cds . cds/String#
//                          ⌃ enclosing_range_end scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/TravelAgency#Street.
//  ⌄ enclosing_range_start scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/TravelAgency#PostalCode.
    PostalCode   : String(10);
//  ^^^^^^^^^^ definition scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/TravelAgency#PostalCode.
//             kind Field
//             display_name PostalCode
//             signature_documentation
//             > PostalCode : String(10)
//             enclosing_symbol scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/TravelAgency#
//             relationship scip-cap npm @sap/cds . cds/String# type_definition
//                 ^^^^^^ reference scip-cap npm @sap/cds . cds/String#
//                          ⌃ enclosing_range_end scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/TravelAgency#PostalCode.
//  ⌄ enclosing_range_start scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/TravelAgency#City.
    City         : String(40);
//  ^^^^ definition scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/TravelAgency#City.
//       kind Field
//       display_name City
//       signature_documentation
//       > City : String(40)
//       enclosing_symbol scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/TravelAgency#
//       relationship scip-cap npm @sap/cds . cds/String# type_definition
//                 ^^^^^^ reference scip-cap npm @sap/cds . cds/String#
//                          ⌃ enclosing_range_end scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/TravelAgency#City.
//  ⌄ enclosing_range_start scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/TravelAgency#CountryCode.
    CountryCode  : Country;
//  ^^^^^^^^^^^ definition scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/TravelAgency#CountryCode.
//              kind Field
//              display_name CountryCode
//              signature_documentation
//              > CountryCode : Country
//              enclosing_symbol scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/TravelAgency#
//              relationship scip-cap npm @sap/cds . Country# type_definition
//                 ^^^^^^^ reference scip-cap npm @sap/cds . Country#
//                       ⌃ enclosing_range_end scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/TravelAgency#CountryCode.
//  ⌄ enclosing_range_start scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/TravelAgency#PhoneNumber.
    PhoneNumber  : String(30);
//  ^^^^^^^^^^^ definition scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/TravelAgency#PhoneNumber.
//              kind Field
//              display_name PhoneNumber
//              signature_documentation
//              > PhoneNumber : String(30)
//              enclosing_symbol scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/TravelAgency#
//              relationship scip-cap npm @sap/cds . cds/String# type_definition
//                 ^^^^^^ reference scip-cap npm @sap/cds . cds/String#
//                          ⌃ enclosing_range_end scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/TravelAgency#PhoneNumber.
//  ⌄ enclosing_range_start scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/TravelAgency#EMailAddress.
    EMailAddress : String(256);
//  ^^^^^^^^^^^^ definition scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/TravelAgency#EMailAddress.
//               kind Field
//               display_name EMailAddress
//               signature_documentation
//               > EMailAddress : String(256)
//               enclosing_symbol scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/TravelAgency#
//               relationship scip-cap npm @sap/cds . cds/String# type_definition
//                 ^^^^^^ reference scip-cap npm @sap/cds . cds/String#
//                           ⌃ enclosing_range_end scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/TravelAgency#EMailAddress.
//  ⌄ enclosing_range_start scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/TravelAgency#WebAddress.
    WebAddress   : String(256);
//  ^^^^^^^^^^ definition scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/TravelAgency#WebAddress.
//             kind Field
//             display_name WebAddress
//             signature_documentation
//             > WebAddress : String(256)
//             enclosing_symbol scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/TravelAgency#
//             relationship scip-cap npm @sap/cds . cds/String# type_definition
//                 ^^^^^^ reference scip-cap npm @sap/cds . cds/String#
//                           ⌃ enclosing_range_end scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/TravelAgency#WebAddress.
  };
// ⌃ enclosing_range_end scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/TravelAgency#
  
  
  //
  // Code Lists
  //
  
//⌄ enclosing_range_start scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/SupplementType#
  entity SupplementType : sap.common.CodeList {
//       ^^^^^^^^^^^^^^ definition scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/SupplementType#
//                      kind Class
//                      display_name SupplementType
//                      signature_documentation
//                      > entity SupplementType : sap.common.CodeList
//                      relationship scip-cap npm @sap/cds . sap/common/CodeList# implementation
//                        ^^^ reference scip-cap npm @sap/cds . sap/
//                            ^^^^^^ reference scip-cap npm @sap/cds . sap/common/
//                                   ^^^^^^^^ reference scip-cap npm @sap/cds . sap/common/CodeList#
//  ⌄ enclosing_range_start scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/SupplementType#code.
    key code : String(2) enum {
//      ^^^^ definition scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/SupplementType#code.
//           kind Field
//           display_name code
//           signature_documentation
//           > code : String(2)
//           enclosing_symbol scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/SupplementType#
//           relationship scip-cap npm @sap/cds . cds/String# type_definition
//             ^^^^^^ reference scip-cap npm @sap/cds . cds/String#
//    ⌄ enclosing_range_start scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/SupplementType#code.Beverage.
      Beverage = 'BV';
//    ^^^^^^^^ definition scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/SupplementType#code.Beverage.
//             kind EnumMember
//             display_name Beverage
//             signature_documentation
//             > Beverage = 'BV'
//             enclosing_symbol scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/SupplementType#code.
//                  ⌃ enclosing_range_end scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/SupplementType#code.Beverage.
//    ⌄ enclosing_range_start scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/SupplementType#code.Meal.
      Meal     = 'ML';
//    ^^^^ definition scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/SupplementType#code.Meal.
//         kind EnumMember
//         display_name Meal
//         signature_documentation
//         > Meal = 'ML'
//         enclosing_symbol scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/SupplementType#code.
//                  ⌃ enclosing_range_end scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/SupplementType#code.Meal.
//    ⌄ enclosing_range_start scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/SupplementType#code.Luggage.
      Luggage  = 'LU';
//    ^^^^^^^ definition scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/SupplementType#code.Luggage.
//            kind EnumMember
//            display_name Luggage
//            signature_documentation
//            > Luggage = 'LU'
//            enclosing_symbol scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/SupplementType#code.
//                  ⌃ enclosing_range_end scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/SupplementType#code.Luggage.
//    ⌄ enclosing_range_start scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/SupplementType#code.Extra.
      Extra    = 'EX';
//    ^^^^^ definition scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/SupplementType#code.Extra.
//          kind EnumMember
//          display_name Extra
//          signature_documentation
//          > Extra = 'EX'
//          enclosing_symbol scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/SupplementType#code.
//                  ⌃ enclosing_range_end scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/SupplementType#code.Extra.
    };
//  ⌃ enclosing_range_end scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/SupplementType#code.
  }
//⌃ enclosing_range_end scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/SupplementType#
  
