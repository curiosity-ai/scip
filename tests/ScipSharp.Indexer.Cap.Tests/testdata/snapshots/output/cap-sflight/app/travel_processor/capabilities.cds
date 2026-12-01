  using TravelService from '../../srv/travel-service';
//      ^^^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 TravelService/
  
  annotate TravelService.Travel with @odata.draft.enabled;
//         ^^^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 TravelService/
//                       ^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 TravelService/Travel#
//                                    ^^^^^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . DraftRoot.
//                                   ⌄ enclosing_range_start scip-cap npm @capire/sflight 1.0.0 TravelService/Travel#`@com.sap.vocabularies.Common.v1.SemanticKey`.
  annotate TravelService.Travel with @Common.SemanticKey: [TravelID];
//         ^^^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 TravelService/
//                       ^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 TravelService/Travel#
//                                    ^^^^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . SemanticKey.
//                                    ^^^^^^^^^^^^^^^^^^ definition scip-cap npm @capire/sflight 1.0.0 TravelService/Travel#`@com.sap.vocabularies.Common.v1.SemanticKey`.
//                                                       kind Property
//                                                       display_name @SemanticKey
//                                                       enclosing_symbol scip-cap npm @capire/sflight 1.0.0 TravelService/Travel#
//                                                       documentation
//                                                       > Annotation `@com.sap.vocabularies.Common.v1.SemanticKey`
//                                                       relationship scip-odata odata TravelService . Travel#`@com.sap.vocabularies.Common.v1.SemanticKey`. reference
//                                                       relationship scip-odata odata com.sap.vocabularies.Common.v1 . SemanticKey. reference
//                                                         ^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Travel#TravelID.
//                                                                 ⌃ enclosing_range_end scip-cap npm @capire/sflight 1.0.0 TravelService/Travel#`@com.sap.vocabularies.Common.v1.SemanticKey`.
//                                    ⌄ enclosing_range_start scip-cap npm @capire/sflight 1.0.0 TravelService/Booking#`@com.sap.vocabularies.Common.v1.SemanticKey`.
  annotate TravelService.Booking with @Common.SemanticKey: [BookingID];
//         ^^^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 TravelService/
//                       ^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 TravelService/Booking#
//                                     ^^^^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . SemanticKey.
//                                     ^^^^^^^^^^^^^^^^^^ definition scip-cap npm @capire/sflight 1.0.0 TravelService/Booking#`@com.sap.vocabularies.Common.v1.SemanticKey`.
//                                                        kind Property
//                                                        display_name @SemanticKey
//                                                        enclosing_symbol scip-cap npm @capire/sflight 1.0.0 TravelService/Booking#
//                                                        documentation
//                                                        > Annotation `@com.sap.vocabularies.Common.v1.SemanticKey`
//                                                        relationship scip-odata odata TravelService . Booking#`@com.sap.vocabularies.Common.v1.SemanticKey`. reference
//                                                        relationship scip-odata odata com.sap.vocabularies.Common.v1 . SemanticKey. reference
//                                                          ^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Booking#BookingID.
//                                                                   ⌃ enclosing_range_end scip-cap npm @capire/sflight 1.0.0 TravelService/Booking#`@com.sap.vocabularies.Common.v1.SemanticKey`.
//                                              ⌄ enclosing_range_start scip-cap npm @capire/sflight 1.0.0 TravelService/BookingSupplement#`@com.sap.vocabularies.Common.v1.SemanticKey`.
  annotate TravelService.BookingSupplement with @Common.SemanticKey: [BookingSupplementID];
//         ^^^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 TravelService/
//                       ^^^^^^^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 TravelService/BookingSupplement#
//                                               ^^^^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . SemanticKey.
//                                               ^^^^^^^^^^^^^^^^^^ definition scip-cap npm @capire/sflight 1.0.0 TravelService/BookingSupplement#`@com.sap.vocabularies.Common.v1.SemanticKey`.
//                                                                  kind Property
//                                                                  display_name @SemanticKey
//                                                                  enclosing_symbol scip-cap npm @capire/sflight 1.0.0 TravelService/BookingSupplement#
//                                                                  documentation
//                                                                  > Annotation `@com.sap.vocabularies.Common.v1.SemanticKey`
//                                                                  relationship scip-odata odata TravelService . BookingSupplement#`@com.sap.vocabularies.Common.v1.SemanticKey`. reference
//                                                                  relationship scip-odata odata com.sap.vocabularies.Common.v1 . SemanticKey. reference
//                                                                    ^^^^^^^^^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/BookingSupplement#BookingSupplementID.
//                                                                                       ⌃ enclosing_range_end scip-cap npm @capire/sflight 1.0.0 TravelService/BookingSupplement#`@com.sap.vocabularies.Common.v1.SemanticKey`.
  
