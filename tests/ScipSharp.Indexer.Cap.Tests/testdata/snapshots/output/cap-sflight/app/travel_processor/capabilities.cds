  using TravelService from '../../srv/travel-service';
//      ^^^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 TravelService/
  
  annotate TravelService.Travel with @odata.draft.enabled;
//         ^^^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 TravelService/
//                       ^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 TravelService/Travel#
  annotate TravelService.Travel with @Common.SemanticKey: [TravelID];
//         ^^^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 TravelService/
//                       ^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 TravelService/Travel#
//                                                         ^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Travel#TravelID.
  annotate TravelService.Booking with @Common.SemanticKey: [BookingID];
//         ^^^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 TravelService/
//                       ^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 TravelService/Booking#
//                                                          ^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Booking#BookingID.
  annotate TravelService.BookingSupplement with @Common.SemanticKey: [BookingSupplementID];
//         ^^^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 TravelService/
//                       ^^^^^^^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 TravelService/BookingSupplement#
//                                                                    ^^^^^^^^^^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/BookingSupplement#BookingSupplementID.
  
