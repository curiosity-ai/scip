  using { sap.fe.cap.travel as my } from '../db/schema';
//        ^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/
//            ^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/
//               ^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/
//                   ^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/
//                             ^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/
  
//⌄ enclosing_range_start scip-cap npm @capire/sflight 1.0.0 TravelService/
  service TravelService @(path:'/processor') {
//        ^^^^^^^^^^^^^ definition scip-cap npm @capire/sflight 1.0.0 TravelService/
//                      kind Interface
//                      display_name TravelService
//                      signature_documentation
//                      > service TravelService @(path:'/processor')
  
//  ⌄ enclosing_range_start scip-cap npm @capire/sflight 1.0.0 TravelService/Travel#
    @(restrict: [
      { grant: 'READ', to: 'authenticated-user'},
      { grant: ['rejectTravel','acceptTravel','deductDiscount'], to: 'reviewer'},
      { grant: ['*'], to: 'processor'},
      { grant: ['*'], to: 'admin'}
    ])
    entity Travel as projection on my.Travel actions {
//         ^^^^^^ definition scip-cap npm @capire/sflight 1.0.0 TravelService/Travel#
//                kind Class
//                display_name Travel
//                signature_documentation
//                > entity Travel as projection on my.Travel
//                enclosing_symbol scip-cap npm @capire/sflight 1.0.0 TravelService/
//                relationship scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Travel# reference
//                relationship scip-odata odata TravelService . EntityContainer#Travel. reference
//                relationship scip-odata odata TravelService . Travel# reference
//                                 ^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/
//                                    ^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 sap/fe/cap/travel/Travel#
//    ⌄ enclosing_range_start scip-cap npm @capire/sflight 1.0.0 TravelService/Travel#createTravelByTemplate().
      action createTravelByTemplate() returns Travel;
//           ^^^^^^^^^^^^^^^^^^^^^^ definition scip-cap npm @capire/sflight 1.0.0 TravelService/Travel#createTravelByTemplate().
//                                  kind Method
//                                  display_name createTravelByTemplate
//                                  signature_documentation
//                                  > action createTravelByTemplate() returns Travel
//                                  enclosing_symbol scip-cap npm @capire/sflight 1.0.0 TravelService/Travel#
//                                  relationship scip-odata odata TravelService . createTravelByTemplate(). reference
//                                            ^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 TravelService/Travel#
//                                                 ⌃ enclosing_range_end scip-cap npm @capire/sflight 1.0.0 TravelService/Travel#createTravelByTemplate().
//    ⌄ enclosing_range_start scip-cap npm @capire/sflight 1.0.0 TravelService/Travel#rejectTravel().
      action rejectTravel();
//           ^^^^^^^^^^^^ definition scip-cap npm @capire/sflight 1.0.0 TravelService/Travel#rejectTravel().
//                        kind Method
//                        display_name rejectTravel
//                        signature_documentation
//                        > action rejectTravel()
//                        enclosing_symbol scip-cap npm @capire/sflight 1.0.0 TravelService/Travel#
//                        relationship scip-odata odata TravelService . rejectTravel(). reference
//                        ⌃ enclosing_range_end scip-cap npm @capire/sflight 1.0.0 TravelService/Travel#rejectTravel().
//    ⌄ enclosing_range_start scip-cap npm @capire/sflight 1.0.0 TravelService/Travel#acceptTravel().
      action acceptTravel();
//           ^^^^^^^^^^^^ definition scip-cap npm @capire/sflight 1.0.0 TravelService/Travel#acceptTravel().
//                        kind Method
//                        display_name acceptTravel
//                        signature_documentation
//                        > action acceptTravel()
//                        enclosing_symbol scip-cap npm @capire/sflight 1.0.0 TravelService/Travel#
//                        relationship scip-odata odata TravelService . acceptTravel(). reference
//                        ⌃ enclosing_range_end scip-cap npm @capire/sflight 1.0.0 TravelService/Travel#acceptTravel().
//    ⌄ enclosing_range_start scip-cap npm @capire/sflight 1.0.0 TravelService/Travel#deductDiscount().
//                           ⌄ enclosing_range_start scip-cap npm @capire/sflight 1.0.0 TravelService/Travel#deductDiscount().(percent)
      action deductDiscount( percent: Percentage not null ) returns Travel;
//           ^^^^^^^^^^^^^^ definition scip-cap npm @capire/sflight 1.0.0 TravelService/Travel#deductDiscount().
//                          kind Method
//                          display_name deductDiscount
//                          signature_documentation
//                          > action deductDiscount( percent: Percentage not null ) returns Travel
//                          enclosing_symbol scip-cap npm @capire/sflight 1.0.0 TravelService/Travel#
//                          relationship scip-odata odata TravelService . deductDiscount(). reference
//                           ^^^^^^^ definition scip-cap npm @capire/sflight 1.0.0 TravelService/Travel#deductDiscount().(percent)
//                                   kind Parameter
//                                   display_name percent
//                                   signature_documentation
//                                   > percent: Percentage
//                                   enclosing_symbol scip-cap npm @capire/sflight 1.0.0 TravelService/Travel#deductDiscount().
//                                   relationship scip-cap npm @capire/sflight 1.0.0 Percentage# type_definition
//                                    ^^^^^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 Percentage#
//                                                                  ^^^^^^ reference scip-cap npm @capire/sflight 1.0.0 TravelService/Travel#
//                                                      ⌃ enclosing_range_end scip-cap npm @capire/sflight 1.0.0 TravelService/Travel#deductDiscount().(percent)
//                                                                       ⌃ enclosing_range_end scip-cap npm @capire/sflight 1.0.0 TravelService/Travel#deductDiscount().
    };
//   ⌃ enclosing_range_end scip-cap npm @capire/sflight 1.0.0 TravelService/Travel#
  
  }
//⌃ enclosing_range_end scip-cap npm @capire/sflight 1.0.0 TravelService/
  
//⌄ enclosing_range_start scip-cap npm @capire/sflight 1.0.0 Percentage#
  type Percentage : Integer @assert.range: [1,100];
//     ^^^^^^^^^^ definition scip-cap npm @capire/sflight 1.0.0 Percentage#
//                kind TypeAlias
//                display_name Percentage
//                signature_documentation
//                > type Percentage : Integer @assert.range: [1,100]
//                relationship scip-cap npm @sap/cds . cds/Integer# type_definition
//                  ^^^^^^^ reference scip-cap npm @sap/cds . cds/Integer#
//                           ^^^^^^^^^^^^ reference scip-odata odata Org.OData.Validation.V1 . Minimum.
//                           ^^^^^^^^^^^^ reference scip-odata odata Org.OData.Validation.V1 . Maximum.
//                                                ⌃ enclosing_range_end scip-cap npm @capire/sflight 1.0.0 Percentage#
  
