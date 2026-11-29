  using { sap.common } from '@sap/cds/common';
//        ^^^ reference scip-cap npm @sap/cds . sap/
//            ^^^^^^ reference scip-cap npm @sap/cds . sap/common/
//⌄ enclosing_range_start scip-cap npm @capire/common 1.0.0 sap/common/countries/
  namespace sap.common.countries;
//          ^^^^^^^^^^^^^^^^^^^^ definition scip-cap npm @capire/common 1.0.0 sap/common/countries/
//                               kind Namespace
//                               display_name countries
//                              ⌃ enclosing_range_end scip-cap npm @capire/common 1.0.0 sap/common/countries/
  
  extend common.Countries {
//       ^^^^^^ reference scip-cap npm @sap/cds . sap/common/
//              ^^^^^^^^^ reference scip-cap npm @sap/cds . sap/common/Countries#
//  ⌄ enclosing_range_start scip-cap npm @sap/cds . sap/common/Countries#regions.
    regions   : Composition of many Regions on regions._parent = $self.code;
//  ^^^^^^^ definition scip-cap npm @sap/cds . sap/common/Countries#regions.
//          kind Field
//          display_name regions
//          signature_documentation
//          > regions : Composition of many Regions on regions._parent = $self.code
//          enclosing_symbol scip-cap npm @sap/cds . sap/common/Countries#
//          relationship scip-cap npm @capire/common 1.0.0 sap/common/countries/Regions# type_definition
//                                  ^^^^^^^ reference scip-cap npm @capire/common 1.0.0 sap/common/countries/Regions#
//                                             ^^^^^^^ reference scip-cap npm @sap/cds . sap/common/Countries#regions.
//                                                     ^^^^^^^ reference scip-cap npm @capire/common 1.0.0 sap/common/countries/Regions#_parent.
//                                                                     ^^^^ reference scip-cap npm @sap/cds . sap/common/Countries#code.
//                                                                        ⌃ enclosing_range_end scip-cap npm @sap/cds . sap/common/Countries#regions.
  }
  
//⌄ enclosing_range_start scip-cap npm @capire/common 1.0.0 sap/common/countries/Regions#
  entity Regions : common.CodeList {
//       ^^^^^^^ definition scip-cap npm @capire/common 1.0.0 sap/common/countries/Regions#
//               kind Class
//               display_name Regions
//               signature_documentation
//               > entity Regions : common.CodeList
//               relationship scip-cap npm @sap/cds . sap/common/CodeList# implementation
//                 ^^^^^^ reference scip-cap npm @sap/cds . sap/common/
//                        ^^^^^^^^ reference scip-cap npm @sap/cds . sap/common/CodeList#
//  ⌄ enclosing_range_start scip-cap npm @capire/common 1.0.0 sap/common/countries/Regions#code.
    key code : String(5); // ISO 3166-2 alpha5 codes, e.g. DE-BW
//      ^^^^ definition scip-cap npm @capire/common 1.0.0 sap/common/countries/Regions#code.
//           kind Field
//           display_name code
//           signature_documentation
//           > code : String(5)
//           enclosing_symbol scip-cap npm @capire/common 1.0.0 sap/common/countries/Regions#
//           relationship scip-cap npm @sap/cds . cds/String# type_definition
//             ^^^^^^ reference scip-cap npm @sap/cds . cds/String#
//                     ⌃ enclosing_range_end scip-cap npm @capire/common 1.0.0 sap/common/countries/Regions#code.
//  ⌄ enclosing_range_start scip-cap npm @capire/common 1.0.0 sap/common/countries/Regions#children.
    children  : Composition of many Regions on children._parent = $self.code;
//  ^^^^^^^^ definition scip-cap npm @capire/common 1.0.0 sap/common/countries/Regions#children.
//           kind Field
//           display_name children
//           signature_documentation
//           > children : Composition of many Regions on children._parent = $self.code
//           enclosing_symbol scip-cap npm @capire/common 1.0.0 sap/common/countries/Regions#
//           relationship scip-cap npm @capire/common 1.0.0 sap/common/countries/Regions# type_definition
//                                  ^^^^^^^ reference scip-cap npm @capire/common 1.0.0 sap/common/countries/Regions#
//                                             ^^^^^^^^ reference scip-cap npm @capire/common 1.0.0 sap/common/countries/Regions#children.
//                                                      ^^^^^^^ reference scip-cap npm @capire/common 1.0.0 sap/common/countries/Regions#_parent.
//                                                                      ^^^^ reference scip-cap npm @capire/common 1.0.0 sap/common/countries/Regions#code.
//                                                                         ⌃ enclosing_range_end scip-cap npm @capire/common 1.0.0 sap/common/countries/Regions#children.
//  ⌄ enclosing_range_start scip-cap npm @capire/common 1.0.0 sap/common/countries/Regions#cities.
    cities    : Composition of many Cities on cities.region = $self;
//  ^^^^^^ definition scip-cap npm @capire/common 1.0.0 sap/common/countries/Regions#cities.
//         kind Field
//         display_name cities
//         signature_documentation
//         > cities : Composition of many Cities on cities.region = $self
//         enclosing_symbol scip-cap npm @capire/common 1.0.0 sap/common/countries/Regions#
//         relationship scip-cap npm @capire/common 1.0.0 sap/common/countries/Cities# type_definition
//                                  ^^^^^^ reference scip-cap npm @capire/common 1.0.0 sap/common/countries/Cities#
//                                            ^^^^^^ reference scip-cap npm @capire/common 1.0.0 sap/common/countries/Regions#cities.
//                                                   ^^^^^^ reference scip-cap npm @capire/common 1.0.0 sap/common/countries/Cities#region.
//                                                                ⌃ enclosing_range_end scip-cap npm @capire/common 1.0.0 sap/common/countries/Regions#cities.
//  ⌄ enclosing_range_start scip-cap npm @capire/common 1.0.0 sap/common/countries/Regions#_parent.
    _parent   : String(11);
//  ^^^^^^^ definition scip-cap npm @capire/common 1.0.0 sap/common/countries/Regions#_parent.
//          kind Field
//          display_name _parent
//          signature_documentation
//          > _parent : String(11)
//          enclosing_symbol scip-cap npm @capire/common 1.0.0 sap/common/countries/Regions#
//          relationship scip-cap npm @sap/cds . cds/String# type_definition
//              ^^^^^^ reference scip-cap npm @sap/cds . cds/String#
//                       ⌃ enclosing_range_end scip-cap npm @capire/common 1.0.0 sap/common/countries/Regions#_parent.
  }
//⌃ enclosing_range_end scip-cap npm @capire/common 1.0.0 sap/common/countries/Regions#
//⌄ enclosing_range_start scip-cap npm @capire/common 1.0.0 sap/common/countries/Cities#
  entity Cities : common.CodeList {
//       ^^^^^^ definition scip-cap npm @capire/common 1.0.0 sap/common/countries/Cities#
//              kind Class
//              display_name Cities
//              signature_documentation
//              > entity Cities : common.CodeList
//              relationship scip-cap npm @sap/cds . sap/common/CodeList# implementation
//                ^^^^^^ reference scip-cap npm @sap/cds . sap/common/
//                       ^^^^^^^^ reference scip-cap npm @sap/cds . sap/common/CodeList#
//  ⌄ enclosing_range_start scip-cap npm @capire/common 1.0.0 sap/common/countries/Cities#code.
    key code  : String(11);
//      ^^^^ definition scip-cap npm @capire/common 1.0.0 sap/common/countries/Cities#code.
//           kind Field
//           display_name code
//           signature_documentation
//           > code : String(11)
//           enclosing_symbol scip-cap npm @capire/common 1.0.0 sap/common/countries/Cities#
//           relationship scip-cap npm @sap/cds . cds/String# type_definition
//              ^^^^^^ reference scip-cap npm @sap/cds . cds/String#
//                       ⌃ enclosing_range_end scip-cap npm @capire/common 1.0.0 sap/common/countries/Cities#code.
//  ⌄ enclosing_range_start scip-cap npm @capire/common 1.0.0 sap/common/countries/Cities#region.
    region    : Association to Regions;
//  ^^^^^^ definition scip-cap npm @capire/common 1.0.0 sap/common/countries/Cities#region.
//         kind Field
//         display_name region
//         signature_documentation
//         > region : Association to Regions
//         enclosing_symbol scip-cap npm @capire/common 1.0.0 sap/common/countries/Cities#
//         relationship scip-cap npm @capire/common 1.0.0 sap/common/countries/Regions# type_definition
//                             ^^^^^^^ reference scip-cap npm @capire/common 1.0.0 sap/common/countries/Regions#
//                                   ⌃ enclosing_range_end scip-cap npm @capire/common 1.0.0 sap/common/countries/Cities#region.
//  ⌄ enclosing_range_start scip-cap npm @capire/common 1.0.0 sap/common/countries/Cities#districts.
    districts : Composition of many Districts on districts.city = $self;
//  ^^^^^^^^^ definition scip-cap npm @capire/common 1.0.0 sap/common/countries/Cities#districts.
//            kind Field
//            display_name districts
//            signature_documentation
//            > districts : Composition of many Districts on districts.city = $self
//            enclosing_symbol scip-cap npm @capire/common 1.0.0 sap/common/countries/Cities#
//            relationship scip-cap npm @capire/common 1.0.0 sap/common/countries/Districts# type_definition
//                                  ^^^^^^^^^ reference scip-cap npm @capire/common 1.0.0 sap/common/countries/Districts#
//                                               ^^^^^^^^^ reference scip-cap npm @capire/common 1.0.0 sap/common/countries/Cities#districts.
//                                                         ^^^^ reference scip-cap npm @capire/common 1.0.0 sap/common/countries/Districts#city.
//                                                                    ⌃ enclosing_range_end scip-cap npm @capire/common 1.0.0 sap/common/countries/Cities#districts.
  }
//⌃ enclosing_range_end scip-cap npm @capire/common 1.0.0 sap/common/countries/Cities#
//⌄ enclosing_range_start scip-cap npm @capire/common 1.0.0 sap/common/countries/Districts#
  entity Districts : common.CodeList {
//       ^^^^^^^^^ definition scip-cap npm @capire/common 1.0.0 sap/common/countries/Districts#
//                 kind Class
//                 display_name Districts
//                 signature_documentation
//                 > entity Districts : common.CodeList
//                 relationship scip-cap npm @sap/cds . sap/common/CodeList# implementation
//                   ^^^^^^ reference scip-cap npm @sap/cds . sap/common/
//                          ^^^^^^^^ reference scip-cap npm @sap/cds . sap/common/CodeList#
//  ⌄ enclosing_range_start scip-cap npm @capire/common 1.0.0 sap/common/countries/Districts#code.
    key code  : String(11);
//      ^^^^ definition scip-cap npm @capire/common 1.0.0 sap/common/countries/Districts#code.
//           kind Field
//           display_name code
//           signature_documentation
//           > code : String(11)
//           enclosing_symbol scip-cap npm @capire/common 1.0.0 sap/common/countries/Districts#
//           relationship scip-cap npm @sap/cds . cds/String# type_definition
//              ^^^^^^ reference scip-cap npm @sap/cds . cds/String#
//                       ⌃ enclosing_range_end scip-cap npm @capire/common 1.0.0 sap/common/countries/Districts#code.
//  ⌄ enclosing_range_start scip-cap npm @capire/common 1.0.0 sap/common/countries/Districts#city.
    city      : Association to Cities;
//  ^^^^ definition scip-cap npm @capire/common 1.0.0 sap/common/countries/Districts#city.
//       kind Field
//       display_name city
//       signature_documentation
//       > city : Association to Cities
//       enclosing_symbol scip-cap npm @capire/common 1.0.0 sap/common/countries/Districts#
//       relationship scip-cap npm @capire/common 1.0.0 sap/common/countries/Cities# type_definition
//                             ^^^^^^ reference scip-cap npm @capire/common 1.0.0 sap/common/countries/Cities#
//                                  ⌃ enclosing_range_end scip-cap npm @capire/common 1.0.0 sap/common/countries/Districts#city.
  }
//⌃ enclosing_range_end scip-cap npm @capire/common 1.0.0 sap/common/countries/Districts#
  
