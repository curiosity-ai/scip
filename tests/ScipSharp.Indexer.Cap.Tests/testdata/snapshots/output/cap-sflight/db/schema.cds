  using { Currency, custom.managed, sap.common.CodeList } from './common';
//        ^^^^^^^^ reference scip-cap npm @sap/cds . Currency#
//                  ^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 custom/
//                         ^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 custom/managed#
//                                  ^^^ reference scip-cap npm @sap/cds . sap/
//                                      ^^^^^^ reference scip-cap npm @sap/cds . sap/common/
//                                             ^^^^^^^^ reference scip-cap npm @sap/cds . sap/common/CodeList#
  using {
    sap.fe.cap.travel.Airline,
//  ^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/
//      ^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/
//         ^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/
//             ^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/
//                    ^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Airline#
    sap.fe.cap.travel.Passenger,
//  ^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/
//      ^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/
//         ^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/
//             ^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/
//                    ^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Passenger#
    sap.fe.cap.travel.TravelAgency,
//  ^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/
//      ^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/
//         ^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/
//             ^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/
//                    ^^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/TravelAgency#
    sap.fe.cap.travel.Supplement,
//  ^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/
//      ^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/
//         ^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/
//             ^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/
//                    ^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Supplement#
    sap.fe.cap.travel.Flight
//  ^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/
//      ^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/
//         ^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/
//             ^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/
//                    ^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Flight#
   } from './master-data';
  
//⌄ enclosing_range_start scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/
  namespace sap.fe.cap.travel;
//          ^^^^^^^^^^^^^^^^^ definition scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/
//                           ⌃ enclosing_range_end scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/
  
//⌄ enclosing_range_start scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Travel#
  entity Travel : managed {
//       ^^^^^^ definition scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Travel#
//              kind Class
//              display_name Travel
//              signature_documentation
//              > entity Travel : managed
//              relationship scip-cap npm @capire/sflight 1.0.0 custom/managed# implementation
//                ^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 custom/managed#
//  ⌄ enclosing_range_start scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Travel#TravelUUID.
    key TravelUUID : UUID;
//      ^^^^^^^^^^ definition scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Travel#TravelUUID.
//                 kind Field
//                 display_name TravelUUID
//                 signature_documentation
//                 > TravelUUID : UUID
//                 enclosing_symbol scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Travel#
//                 relationship scip-cap npm @sap/cds . cds/UUID# type_definition
//                   ^^^^ reference scip-cap npm @sap/cds . cds/UUID#
//                      ⌃ enclosing_range_end scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Travel#TravelUUID.
//  ⌄ enclosing_range_start scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Travel#TravelID.
    TravelID       : Integer default 0 @readonly;
//  ^^^^^^^^ definition scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Travel#TravelID.
//           kind Field
//           display_name TravelID
//           signature_documentation
//           > TravelID : Integer
//           enclosing_symbol scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Travel#
//           relationship scip-cap npm @sap/cds . cds/Integer# type_definition
//                   ^^^^^^^ reference scip-cap npm @sap/cds . cds/Integer#
//                                      ^^^^^^^^ reference scip-odata odata Org.OData.Core.V1 . Computed.
//                                             ⌃ enclosing_range_end scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Travel#TravelID.
//  ⌄ enclosing_range_start scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Travel#BeginDate.
    BeginDate      : Date @mandatory;
//  ^^^^^^^^^ definition scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Travel#BeginDate.
//            kind Field
//            display_name BeginDate
//            signature_documentation
//            > BeginDate : Date
//            enclosing_symbol scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Travel#
//            relationship scip-cap npm @sap/cds . cds/Date# type_definition
//                   ^^^^ reference scip-cap npm @sap/cds . cds/Date#
//                         ^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . FieldControl.
//                                 ⌃ enclosing_range_end scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Travel#BeginDate.
//  ⌄ enclosing_range_start scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Travel#EndDate.
    EndDate        : Date @mandatory;
//  ^^^^^^^ definition scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Travel#EndDate.
//          kind Field
//          display_name EndDate
//          signature_documentation
//          > EndDate : Date
//          enclosing_symbol scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Travel#
//          relationship scip-cap npm @sap/cds . cds/Date# type_definition
//                   ^^^^ reference scip-cap npm @sap/cds . cds/Date#
//                         ^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . FieldControl.
//                                 ⌃ enclosing_range_end scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Travel#EndDate.
//  ⌄ enclosing_range_start scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Travel#BookingFee.
    BookingFee     : Decimal(16,3) default 0;
//  ^^^^^^^^^^ definition scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Travel#BookingFee.
//             kind Field
//             display_name BookingFee
//             signature_documentation
//             > BookingFee : Decimal(16,3)
//             enclosing_symbol scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Travel#
//             relationship scip-cap npm @sap/cds . cds/Decimal# type_definition
//                   ^^^^^^^ reference scip-cap npm @sap/cds . cds/Decimal#
//                                         ⌃ enclosing_range_end scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Travel#BookingFee.
//  ⌄ enclosing_range_start scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Travel#TotalPrice.
    TotalPrice     : Decimal(16,3) @readonly;
//  ^^^^^^^^^^ definition scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Travel#TotalPrice.
//             kind Field
//             display_name TotalPrice
//             signature_documentation
//             > TotalPrice : Decimal(16,3)
//             enclosing_symbol scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Travel#
//             relationship scip-cap npm @sap/cds . cds/Decimal# type_definition
//                   ^^^^^^^ reference scip-cap npm @sap/cds . cds/Decimal#
//                                  ^^^^^^^^ reference scip-odata odata Org.OData.Core.V1 . Computed.
//                                         ⌃ enclosing_range_end scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Travel#TotalPrice.
//  ⌄ enclosing_range_start scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Travel#CurrencyCode.
    CurrencyCode   : Currency default 'EUR';
//  ^^^^^^^^^^^^ definition scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Travel#CurrencyCode.
//               kind Field
//               display_name CurrencyCode
//               signature_documentation
//               > CurrencyCode : Currency
//               enclosing_symbol scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Travel#
//               relationship scip-cap npm @sap/cds . Currency# type_definition
//                   ^^^^^^^^ reference scip-cap npm @sap/cds . Currency#
//                                        ⌃ enclosing_range_end scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Travel#CurrencyCode.
//  ⌄ enclosing_range_start scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Travel#Description.
    Description    : String(1024);
//  ^^^^^^^^^^^ definition scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Travel#Description.
//              kind Field
//              display_name Description
//              signature_documentation
//              > Description : String(1024)
//              enclosing_symbol scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Travel#
//              relationship scip-cap npm @sap/cds . cds/String# type_definition
//                   ^^^^^^ reference scip-cap npm @sap/cds . cds/String#
//                              ⌃ enclosing_range_end scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Travel#Description.
//  ⌄ enclosing_range_start scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Travel#TravelStatus.
    TravelStatus   : Association to TravelStatus default 'O' @readonly;
//  ^^^^^^^^^^^^ definition scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Travel#TravelStatus.
//               kind Field
//               display_name TravelStatus
//               signature_documentation
//               > TravelStatus : Association to TravelStatus
//               enclosing_symbol scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Travel#
//               relationship scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/TravelStatus# type_definition
//                                  ^^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/TravelStatus#
//                                                            ^^^^^^^^ reference scip-odata odata Org.OData.Core.V1 . Computed.
//                                                                   ⌃ enclosing_range_end scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Travel#TravelStatus.
//  ⌄ enclosing_range_start scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Travel#to_Agency.
    to_Agency      : Association to TravelAgency @mandatory;
//  ^^^^^^^^^ definition scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Travel#to_Agency.
//            kind Field
//            display_name to_Agency
//            signature_documentation
//            > to_Agency : Association to TravelAgency
//            enclosing_symbol scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Travel#
//            relationship scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/TravelAgency# type_definition
//                                  ^^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/TravelAgency#
//                                                ^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . FieldControl.
//                                                        ⌃ enclosing_range_end scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Travel#to_Agency.
//  ⌄ enclosing_range_start scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Travel#to_Customer.
    to_Customer    : Association to Passenger @mandatory;
//  ^^^^^^^^^^^ definition scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Travel#to_Customer.
//              kind Field
//              display_name to_Customer
//              signature_documentation
//              > to_Customer : Association to Passenger
//              enclosing_symbol scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Travel#
//              relationship scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Passenger# type_definition
//                                  ^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Passenger#
//                                             ^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . FieldControl.
//                                                     ⌃ enclosing_range_end scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Travel#to_Customer.
//  ⌄ enclosing_range_start scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Travel#to_Booking.
    to_Booking     : Composition of many Booking on to_Booking.to_Travel = $self;
//  ^^^^^^^^^^ definition scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Travel#to_Booking.
//             kind Field
//             display_name to_Booking
//             signature_documentation
//             > to_Booking : Composition of many Booking on to_Booking.to_Travel = $self
//             enclosing_symbol scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Travel#
//             relationship scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Booking# type_definition
//                                       ^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Booking#
//                                                  ^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Travel#to_Booking.
//                                                             ^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Booking#to_Travel.
//                                                                             ⌃ enclosing_range_end scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Travel#to_Booking.
  };
// ⌃ enclosing_range_end scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Travel#
  
//                     ⌄ enclosing_range_start scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Travel#`@Org.OData.Capabilities.V1.FilterRestrictions`.
  annotate Travel with @Capabilities.FilterRestrictions.FilterExpressionRestrictions: [
//         ^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Travel#
//                      ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^ reference scip-odata odata Org.OData.Capabilities.V1 . FilterRestrictions.
//                      ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^ definition scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Travel#`@Org.OData.Capabilities.V1.FilterRestrictions`.
//                                                      kind Property
//                                                      display_name @FilterRestrictions
//                                                      enclosing_symbol scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Travel#
//                                                      documentation
//                                                      > Annotation `@Org.OData.Capabilities.V1.FilterRestrictions`
//                                                      relationship scip-odata odata Org.OData.Capabilities.V1 . FilterRestrictions. reference
//                                                      ^^^^^^^^^^^^^^^^^^^^^^^^^^^^ reference scip-odata odata Org.OData.Capabilities.V1 . FilterRestrictionsType#FilterExpressionRestrictions.
    { Property: 'BeginDate', AllowedExpressions : 'SingleRange' },
//    ^^^^^^^^ reference scip-odata odata Org.OData.Capabilities.V1 . FilterExpressionRestrictionType#Property.
//               ^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Travel#BeginDate.
//                           ^^^^^^^^^^^^^^^^^^ reference scip-odata odata Org.OData.Capabilities.V1 . FilterExpressionRestrictionType#AllowedExpressions.
    { Property: 'EndDate', AllowedExpressions : 'SingleRange' }
//    ^^^^^^^^ reference scip-odata odata Org.OData.Capabilities.V1 . FilterExpressionRestrictionType#Property.
//               ^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Travel#EndDate.
//                         ^^^^^^^^^^^^^^^^^^ reference scip-odata odata Org.OData.Capabilities.V1 . FilterExpressionRestrictionType#AllowedExpressions.
  ];
//⌃ enclosing_range_end scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Travel#`@Org.OData.Capabilities.V1.FilterRestrictions`.
  
  
//⌄ enclosing_range_start scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Booking#
  entity Booking : managed {
//       ^^^^^^^ definition scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Booking#
//               kind Class
//               display_name Booking
//               signature_documentation
//               > entity Booking : managed
//               relationship scip-cap npm @capire/sflight 1.0.0 custom/managed# implementation
//                 ^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 custom/managed#
//  ⌄ enclosing_range_start scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Booking#BookingUUID.
    key BookingUUID   : UUID;
//      ^^^^^^^^^^^ definition scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Booking#BookingUUID.
//                  kind Field
//                  display_name BookingUUID
//                  signature_documentation
//                  > BookingUUID : UUID
//                  enclosing_symbol scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Booking#
//                  relationship scip-cap npm @sap/cds . cds/UUID# type_definition
//                      ^^^^ reference scip-cap npm @sap/cds . cds/UUID#
//                         ⌃ enclosing_range_end scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Booking#BookingUUID.
//  ⌄ enclosing_range_start scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Booking#BookingID.
//                              ⌄ enclosing_range_start scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Booking#BookingID.`@Org.OData.Core.V1.Computed`.
    BookingID         : Integer @Core.Computed;
//  ^^^^^^^^^ definition scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Booking#BookingID.
//            kind Field
//            display_name BookingID
//            signature_documentation
//            > BookingID : Integer
//            enclosing_symbol scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Booking#
//            relationship scip-cap npm @sap/cds . cds/Integer# type_definition
//                      ^^^^^^^ reference scip-cap npm @sap/cds . cds/Integer#
//                               ^^^^^^^^^^^^^ reference scip-odata odata Org.OData.Core.V1 . Computed.
//                               ^^^^^^^^^^^^^ definition scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Booking#BookingID.`@Org.OData.Core.V1.Computed`.
//                                             kind Property
//                                             display_name @Computed
//                                             enclosing_symbol scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Booking#BookingID.
//                                             documentation
//                                             > Annotation `@Org.OData.Core.V1.Computed`
//                                             relationship scip-odata odata Org.OData.Core.V1 . Computed. reference
//                                           ⌃ enclosing_range_end scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Booking#BookingID.
//                                           ⌃ enclosing_range_end scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Booking#BookingID.`@Org.OData.Core.V1.Computed`.
//  ⌄ enclosing_range_start scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Booking#BookingDate.
    BookingDate       : Date;
//  ^^^^^^^^^^^ definition scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Booking#BookingDate.
//              kind Field
//              display_name BookingDate
//              signature_documentation
//              > BookingDate : Date
//              enclosing_symbol scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Booking#
//              relationship scip-cap npm @sap/cds . cds/Date# type_definition
//                      ^^^^ reference scip-cap npm @sap/cds . cds/Date#
//                         ⌃ enclosing_range_end scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Booking#BookingDate.
//  ⌄ enclosing_range_start scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Booking#ConnectionID.
    ConnectionID      : String(4) @mandatory;
//  ^^^^^^^^^^^^ definition scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Booking#ConnectionID.
//               kind Field
//               display_name ConnectionID
//               signature_documentation
//               > ConnectionID : String(4)
//               enclosing_symbol scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Booking#
//               relationship scip-cap npm @sap/cds . cds/String# type_definition
//                      ^^^^^^ reference scip-cap npm @sap/cds . cds/String#
//                                 ^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . FieldControl.
//                                         ⌃ enclosing_range_end scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Booking#ConnectionID.
//  ⌄ enclosing_range_start scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Booking#FlightDate.
    FlightDate        : Date @mandatory;
//  ^^^^^^^^^^ definition scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Booking#FlightDate.
//             kind Field
//             display_name FlightDate
//             signature_documentation
//             > FlightDate : Date
//             enclosing_symbol scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Booking#
//             relationship scip-cap npm @sap/cds . cds/Date# type_definition
//                      ^^^^ reference scip-cap npm @sap/cds . cds/Date#
//                            ^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . FieldControl.
//                                    ⌃ enclosing_range_end scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Booking#FlightDate.
//  ⌄ enclosing_range_start scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Booking#FlightPrice.
    FlightPrice       : Decimal(16,3) @mandatory;
//  ^^^^^^^^^^^ definition scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Booking#FlightPrice.
//              kind Field
//              display_name FlightPrice
//              signature_documentation
//              > FlightPrice : Decimal(16,3)
//              enclosing_symbol scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Booking#
//              relationship scip-cap npm @sap/cds . cds/Decimal# type_definition
//                      ^^^^^^^ reference scip-cap npm @sap/cds . cds/Decimal#
//                                     ^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . FieldControl.
//                                             ⌃ enclosing_range_end scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Booking#FlightPrice.
//  ⌄ enclosing_range_start scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Booking#CurrencyCode.
    CurrencyCode      : Currency;
//  ^^^^^^^^^^^^ definition scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Booking#CurrencyCode.
//               kind Field
//               display_name CurrencyCode
//               signature_documentation
//               > CurrencyCode : Currency
//               enclosing_symbol scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Booking#
//               relationship scip-cap npm @sap/cds . Currency# type_definition
//                      ^^^^^^^^ reference scip-cap npm @sap/cds . Currency#
//                             ⌃ enclosing_range_end scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Booking#CurrencyCode.
//  ⌄ enclosing_range_start scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Booking#BookingStatus.
    BookingStatus     : Association to BookingStatus default 'N' @mandatory;
//  ^^^^^^^^^^^^^ definition scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Booking#BookingStatus.
//                kind Field
//                display_name BookingStatus
//                signature_documentation
//                > BookingStatus : Association to BookingStatus
//                enclosing_symbol scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Booking#
//                relationship scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/BookingStatus# type_definition
//                                     ^^^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/BookingStatus#
//                                                                ^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . FieldControl.
//                                                                        ⌃ enclosing_range_end scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Booking#BookingStatus.
//  ⌄ enclosing_range_start scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Booking#to_BookSupplement.
    to_BookSupplement : Composition of many BookingSupplement on to_BookSupplement.to_Booking = $self;
//  ^^^^^^^^^^^^^^^^^ definition scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Booking#to_BookSupplement.
//                    kind Field
//                    display_name to_BookSupplement
//                    signature_documentation
//                    > to_BookSupplement : Composition of many BookingSupplement on to_BookSupplement.to_Booking = $self
//                    enclosing_symbol scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Booking#
//                    relationship scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/BookingSupplement# type_definition
//                                          ^^^^^^^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/BookingSupplement#
//                                                               ^^^^^^^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Booking#to_BookSupplement.
//                                                                                 ^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/BookingSupplement#to_Booking.
//                                                                                                  ⌃ enclosing_range_end scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Booking#to_BookSupplement.
//  ⌄ enclosing_range_start scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Booking#to_Carrier.
    to_Carrier        : Association to Airline @mandatory;
//  ^^^^^^^^^^ definition scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Booking#to_Carrier.
//             kind Field
//             display_name to_Carrier
//             signature_documentation
//             > to_Carrier : Association to Airline
//             enclosing_symbol scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Booking#
//             relationship scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Airline# type_definition
//                                     ^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Airline#
//                                              ^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . FieldControl.
//                                                      ⌃ enclosing_range_end scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Booking#to_Carrier.
//  ⌄ enclosing_range_start scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Booking#to_Customer.
    to_Customer       : Association to Passenger @mandatory;
//  ^^^^^^^^^^^ definition scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Booking#to_Customer.
//              kind Field
//              display_name to_Customer
//              signature_documentation
//              > to_Customer : Association to Passenger
//              enclosing_symbol scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Booking#
//              relationship scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Passenger# type_definition
//                                     ^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Passenger#
//                                                ^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . FieldControl.
//                                                        ⌃ enclosing_range_end scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Booking#to_Customer.
//  ⌄ enclosing_range_start scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Booking#to_Travel.
    to_Travel         : Association to Travel;
//  ^^^^^^^^^ definition scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Booking#to_Travel.
//            kind Field
//            display_name to_Travel
//            signature_documentation
//            > to_Travel : Association to Travel
//            enclosing_symbol scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Booking#
//            relationship scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Travel# type_definition
//                                     ^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Travel#
//                                          ⌃ enclosing_range_end scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Booking#to_Travel.
//  ⌄ enclosing_range_start scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Booking#to_Flight.
    to_Flight         : Association to Flight on  to_Flight.AirlineID = to_Carrier.AirlineID
//  ^^^^^^^^^ definition scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Booking#to_Flight.
//            kind Field
//            display_name to_Flight
//            signature_documentation
//            > to_Flight : Association to Flight on to_Flight.AirlineID = to_Carrier.AirlineID and to_Flight.FlightDate = FlightDate and to_Flight.ConnectionID = ConnectionID
//            enclosing_symbol scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Booking#
//            relationship scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Flight# type_definition
//                                     ^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Flight#
//                                                ^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Booking#to_Flight.
//                                                          ^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Flight#AirlineID.
//                                                                      ^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Booking#to_Carrier.
//                                                                                 ^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Airline#AirlineID.
                                              and to_Flight.FlightDate = FlightDate
//                                                ^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Booking#to_Flight.
//                                                          ^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Flight#FlightDate.
//                                                                       ^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Booking#FlightDate.
                                              and to_Flight.ConnectionID = ConnectionID;
//                                                ^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Booking#to_Flight.
//                                                          ^^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Flight#ConnectionID.
//                                                                         ^^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Booking#ConnectionID.
//                                                                                    ⌃ enclosing_range_end scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Booking#to_Flight.
  };
// ⌃ enclosing_range_end scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Booking#
  
//⌄ enclosing_range_start scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/BookingSupplement#
  entity BookingSupplement : managed {
//       ^^^^^^^^^^^^^^^^^ definition scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/BookingSupplement#
//                         kind Class
//                         display_name BookingSupplement
//                         signature_documentation
//                         > entity BookingSupplement : managed
//                         relationship scip-cap npm @capire/sflight 1.0.0 custom/managed# implementation
//                           ^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 custom/managed#
//  ⌄ enclosing_range_start scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/BookingSupplement#BookSupplUUID.
    key BookSupplUUID   : UUID;
//      ^^^^^^^^^^^^^ definition scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/BookingSupplement#BookSupplUUID.
//                    kind Field
//                    display_name BookSupplUUID
//                    signature_documentation
//                    > BookSupplUUID : UUID
//                    enclosing_symbol scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/BookingSupplement#
//                    relationship scip-cap npm @sap/cds . cds/UUID# type_definition
//                        ^^^^ reference scip-cap npm @sap/cds . cds/UUID#
//                           ⌃ enclosing_range_end scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/BookingSupplement#BookSupplUUID.
//  ⌄ enclosing_range_start scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/BookingSupplement#BookingSupplementID.
//                                ⌄ enclosing_range_start scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/BookingSupplement#BookingSupplementID.`@Org.OData.Core.V1.Computed`.
    BookingSupplementID : Integer @Core.Computed;
//  ^^^^^^^^^^^^^^^^^^^ definition scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/BookingSupplement#BookingSupplementID.
//                      kind Field
//                      display_name BookingSupplementID
//                      signature_documentation
//                      > BookingSupplementID : Integer
//                      enclosing_symbol scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/BookingSupplement#
//                      relationship scip-cap npm @sap/cds . cds/Integer# type_definition
//                        ^^^^^^^ reference scip-cap npm @sap/cds . cds/Integer#
//                                 ^^^^^^^^^^^^^ reference scip-odata odata Org.OData.Core.V1 . Computed.
//                                 ^^^^^^^^^^^^^ definition scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/BookingSupplement#BookingSupplementID.`@Org.OData.Core.V1.Computed`.
//                                               kind Property
//                                               display_name @Computed
//                                               enclosing_symbol scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/BookingSupplement#BookingSupplementID.
//                                               documentation
//                                               > Annotation `@Org.OData.Core.V1.Computed`
//                                               relationship scip-odata odata Org.OData.Core.V1 . Computed. reference
//                                             ⌃ enclosing_range_end scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/BookingSupplement#BookingSupplementID.
//                                             ⌃ enclosing_range_end scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/BookingSupplement#BookingSupplementID.`@Org.OData.Core.V1.Computed`.
//  ⌄ enclosing_range_start scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/BookingSupplement#Price.
    Price               : Decimal(16,3) @mandatory;
//  ^^^^^ definition scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/BookingSupplement#Price.
//        kind Field
//        display_name Price
//        signature_documentation
//        > Price : Decimal(16,3)
//        enclosing_symbol scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/BookingSupplement#
//        relationship scip-cap npm @sap/cds . cds/Decimal# type_definition
//                        ^^^^^^^ reference scip-cap npm @sap/cds . cds/Decimal#
//                                       ^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . FieldControl.
//                                               ⌃ enclosing_range_end scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/BookingSupplement#Price.
//  ⌄ enclosing_range_start scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/BookingSupplement#CurrencyCode.
    CurrencyCode        : Currency;
//  ^^^^^^^^^^^^ definition scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/BookingSupplement#CurrencyCode.
//               kind Field
//               display_name CurrencyCode
//               signature_documentation
//               > CurrencyCode : Currency
//               enclosing_symbol scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/BookingSupplement#
//               relationship scip-cap npm @sap/cds . Currency# type_definition
//                        ^^^^^^^^ reference scip-cap npm @sap/cds . Currency#
//                               ⌃ enclosing_range_end scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/BookingSupplement#CurrencyCode.
//  ⌄ enclosing_range_start scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/BookingSupplement#to_Booking.
    to_Booking          : Association to Booking;
//  ^^^^^^^^^^ definition scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/BookingSupplement#to_Booking.
//             kind Field
//             display_name to_Booking
//             signature_documentation
//             > to_Booking : Association to Booking
//             enclosing_symbol scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/BookingSupplement#
//             relationship scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Booking# type_definition
//                                       ^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Booking#
//                                             ⌃ enclosing_range_end scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/BookingSupplement#to_Booking.
//  ⌄ enclosing_range_start scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/BookingSupplement#to_Travel.
    to_Travel           : Association to Travel;
//  ^^^^^^^^^ definition scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/BookingSupplement#to_Travel.
//            kind Field
//            display_name to_Travel
//            signature_documentation
//            > to_Travel : Association to Travel
//            enclosing_symbol scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/BookingSupplement#
//            relationship scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Travel# type_definition
//                                       ^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Travel#
//                                            ⌃ enclosing_range_end scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/BookingSupplement#to_Travel.
//  ⌄ enclosing_range_start scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/BookingSupplement#to_Supplement.
    to_Supplement       : Association to Supplement @mandatory;
//  ^^^^^^^^^^^^^ definition scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/BookingSupplement#to_Supplement.
//                kind Field
//                display_name to_Supplement
//                signature_documentation
//                > to_Supplement : Association to Supplement
//                enclosing_symbol scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/BookingSupplement#
//                relationship scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Supplement# type_definition
//                                       ^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Supplement#
//                                                   ^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . FieldControl.
//                                                           ⌃ enclosing_range_end scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/BookingSupplement#to_Supplement.
  };
// ⌃ enclosing_range_end scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/BookingSupplement#
  
  
  //
  //  Code Lists
  //
  
//⌄ enclosing_range_start scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/BookingStatusCode#
  type BookingStatusCode : String(1) enum {
//     ^^^^^^^^^^^^^^^^^ definition scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/BookingStatusCode#
//                       kind Enum
//                       display_name BookingStatusCode
//                       signature_documentation
//                       > type BookingStatusCode : String(1) enum { New = 'N'; Booked = 'B'; Canceled = 'X'; }
//                       relationship scip-cap npm @sap/cds . cds/String# type_definition
//                         ^^^^^^ reference scip-cap npm @sap/cds . cds/String#
//  ⌄ enclosing_range_start scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/BookingStatusCode#New.
    New      = 'N';
//  ^^^ definition scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/BookingStatusCode#New.
//      kind EnumMember
//      display_name New
//      signature_documentation
//      > New = 'N'
//      enclosing_symbol scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/BookingStatusCode#
//               ⌃ enclosing_range_end scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/BookingStatusCode#New.
//  ⌄ enclosing_range_start scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/BookingStatusCode#Booked.
    Booked   = 'B';
//  ^^^^^^ definition scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/BookingStatusCode#Booked.
//         kind EnumMember
//         display_name Booked
//         signature_documentation
//         > Booked = 'B'
//         enclosing_symbol scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/BookingStatusCode#
//               ⌃ enclosing_range_end scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/BookingStatusCode#Booked.
//  ⌄ enclosing_range_start scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/BookingStatusCode#Canceled.
    Canceled = 'X';
//  ^^^^^^^^ definition scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/BookingStatusCode#Canceled.
//           kind EnumMember
//           display_name Canceled
//           signature_documentation
//           > Canceled = 'X'
//           enclosing_symbol scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/BookingStatusCode#
//               ⌃ enclosing_range_end scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/BookingStatusCode#Canceled.
  };
// ⌃ enclosing_range_end scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/BookingStatusCode#
  
//⌄ enclosing_range_start scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/BookingStatus#
  entity BookingStatus : CodeList {
//       ^^^^^^^^^^^^^ definition scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/BookingStatus#
//                     kind Class
//                     display_name BookingStatus
//                     signature_documentation
//                     > entity BookingStatus : CodeList
//                     relationship scip-cap npm @sap/cds . sap/common/CodeList# implementation
//                       ^^^^^^^^ reference scip-cap npm @sap/cds . sap/common/CodeList#
//  ⌄ enclosing_range_start scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/BookingStatus#code.
    key code : BookingStatusCode
//      ^^^^ definition scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/BookingStatus#code.
//           kind Field
//           display_name code
//           signature_documentation
//           > code : BookingStatusCode
//           enclosing_symbol scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/BookingStatus#
//           relationship scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/BookingStatusCode# type_definition
//             ^^^^^^^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/BookingStatusCode#
//                             ⌃ enclosing_range_end scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/BookingStatus#code.
  };
// ⌃ enclosing_range_end scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/BookingStatus#
  
//⌄ enclosing_range_start scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/TravelStatusCode#
  type TravelStatusCode : String(1) enum {
//     ^^^^^^^^^^^^^^^^ definition scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/TravelStatusCode#
//                      kind Enum
//                      display_name TravelStatusCode
//                      signature_documentation
//                      > type TravelStatusCode : String(1) enum { Open = 'O'; Accepted = 'A'; Canceled = 'X'; }
//                      relationship scip-cap npm @sap/cds . cds/String# type_definition
//                        ^^^^^^ reference scip-cap npm @sap/cds . cds/String#
//  ⌄ enclosing_range_start scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/TravelStatusCode#Open.
    Open     = 'O';
//  ^^^^ definition scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/TravelStatusCode#Open.
//       kind EnumMember
//       display_name Open
//       signature_documentation
//       > Open = 'O'
//       enclosing_symbol scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/TravelStatusCode#
//               ⌃ enclosing_range_end scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/TravelStatusCode#Open.
//  ⌄ enclosing_range_start scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/TravelStatusCode#Accepted.
    Accepted = 'A';
//  ^^^^^^^^ definition scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/TravelStatusCode#Accepted.
//           kind EnumMember
//           display_name Accepted
//           signature_documentation
//           > Accepted = 'A'
//           enclosing_symbol scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/TravelStatusCode#
//               ⌃ enclosing_range_end scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/TravelStatusCode#Accepted.
//  ⌄ enclosing_range_start scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/TravelStatusCode#Canceled.
    Canceled = 'X';
//  ^^^^^^^^ definition scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/TravelStatusCode#Canceled.
//           kind EnumMember
//           display_name Canceled
//           signature_documentation
//           > Canceled = 'X'
//           enclosing_symbol scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/TravelStatusCode#
//               ⌃ enclosing_range_end scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/TravelStatusCode#Canceled.
  };
// ⌃ enclosing_range_end scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/TravelStatusCode#
  
//⌄ enclosing_range_start scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/TravelStatus#
  entity TravelStatus : CodeList {
//       ^^^^^^^^^^^^ definition scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/TravelStatus#
//                    kind Class
//                    display_name TravelStatus
//                    signature_documentation
//                    > entity TravelStatus : CodeList
//                    relationship scip-cap npm @sap/cds . sap/common/CodeList# implementation
//                      ^^^^^^^^ reference scip-cap npm @sap/cds . sap/common/CodeList#
//  ⌄ enclosing_range_start scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/TravelStatus#code.
    key code : TravelStatusCode;
//      ^^^^ definition scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/TravelStatus#code.
//           kind Field
//           display_name code
//           signature_documentation
//           > code : TravelStatusCode
//           enclosing_symbol scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/TravelStatus#
//           relationship scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/TravelStatusCode# type_definition
//             ^^^^^^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/TravelStatusCode#
//                            ⌃ enclosing_range_end scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/TravelStatus#code.
  }
//⌃ enclosing_range_end scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/TravelStatus#
  
  extend entity Travel with {
//              ^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Travel#
//  ⌄ enclosing_range_start scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Travel#GoGreen.
    GoGreen        : Boolean default false;
//  ^^^^^^^ definition scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Travel#GoGreen.
//          kind Field
//          display_name GoGreen
//          signature_documentation
//          > GoGreen : Boolean
//          enclosing_symbol scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Travel#
//          relationship scip-cap npm @sap/cds . cds/Boolean# type_definition
//                   ^^^^^^^ reference scip-cap npm @sap/cds . cds/Boolean#
//                                       ⌃ enclosing_range_end scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Travel#GoGreen.
//  ⌄ enclosing_range_start scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Travel#GreenFee.
//                                  ⌄ enclosing_range_start scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Travel#GreenFee.`@Org.OData.Core.V1.Computed`.
    GreenFee       : Decimal(16, 3) @Core.Computed @readonly;
//  ^^^^^^^^ definition scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Travel#GreenFee.
//           kind Field
//           display_name GreenFee
//           signature_documentation
//           > GreenFee : Decimal(16, 3)
//           enclosing_symbol scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Travel#
//           relationship scip-cap npm @sap/cds . cds/Decimal# type_definition
//                   ^^^^^^^ reference scip-cap npm @sap/cds . cds/Decimal#
//                                   ^^^^^^^^^^^^^ reference scip-odata odata Org.OData.Core.V1 . Computed.
//                                   ^^^^^^^^^^^^^ definition scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Travel#GreenFee.`@Org.OData.Core.V1.Computed`.
//                                                 kind Property
//                                                 display_name @Computed
//                                                 enclosing_symbol scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Travel#GreenFee.
//                                                 documentation
//                                                 > Annotation `@Org.OData.Core.V1.Computed`
//                                                 relationship scip-odata odata Org.OData.Core.V1 . Computed. reference
//                                                  ^^^^^^^^ reference scip-odata odata Org.OData.Core.V1 . Computed.
//                                               ⌃ enclosing_range_end scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Travel#GreenFee.`@Org.OData.Core.V1.Computed`.
//                                                         ⌃ enclosing_range_end scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Travel#GreenFee.
//  ⌄ enclosing_range_start scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Travel#TreesPlanted.
//                           ⌄ enclosing_range_start scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Travel#TreesPlanted.`@Org.OData.Core.V1.Computed`.
    TreesPlanted   : Integer @Core.Computed @readonly;  
//  ^^^^^^^^^^^^ definition scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Travel#TreesPlanted.
//               kind Field
//               display_name TreesPlanted
//               signature_documentation
//               > TreesPlanted : Integer
//               enclosing_symbol scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Travel#
//               relationship scip-cap npm @sap/cds . cds/Integer# type_definition
//                   ^^^^^^^ reference scip-cap npm @sap/cds . cds/Integer#
//                            ^^^^^^^^^^^^^ reference scip-odata odata Org.OData.Core.V1 . Computed.
//                            ^^^^^^^^^^^^^ definition scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Travel#TreesPlanted.`@Org.OData.Core.V1.Computed`.
//                                          kind Property
//                                          display_name @Computed
//                                          enclosing_symbol scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Travel#TreesPlanted.
//                                          documentation
//                                          > Annotation `@Org.OData.Core.V1.Computed`
//                                          relationship scip-odata odata Org.OData.Core.V1 . Computed. reference
//                                           ^^^^^^^^ reference scip-odata odata Org.OData.Core.V1 . Computed.
//                                        ⌃ enclosing_range_end scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Travel#TreesPlanted.`@Org.OData.Core.V1.Computed`.
//                                                  ⌃ enclosing_range_end scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Travel#TreesPlanted.
  };
  
