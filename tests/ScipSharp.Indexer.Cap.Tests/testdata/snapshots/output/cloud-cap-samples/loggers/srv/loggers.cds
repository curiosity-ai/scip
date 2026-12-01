//⌄ enclosing_range_start scip-cap npm @capire/loggers 1.0.0 LogService/
  @rest service LogService {
//              ^^^^^^^^^^ definition scip-cap npm @capire/loggers 1.0.0 LogService/
//                         kind Interface
//                         display_name LogService
//                         signature_documentation
//                         > service LogService
  
//  ⌄ enclosing_range_start scip-cap npm @capire/loggers 1.0.0 LogService/Loggers#
    @readonly entity Loggers : Logger {};
//   ^^^^^^^^ reference scip-odata odata Org.OData.Capabilities.V1 . InsertRestrictions.
//   ^^^^^^^^ reference scip-odata odata Org.OData.Capabilities.V1 . UpdateRestrictions.
//   ^^^^^^^^ reference scip-odata odata Org.OData.Capabilities.V1 . DeleteRestrictions.
//                   ^^^^^^^ definition scip-cap npm @capire/loggers 1.0.0 LogService/Loggers#
//                           kind Class
//                           display_name Loggers
//                           signature_documentation
//                           > entity Loggers : Logger
//                           enclosing_symbol scip-cap npm @capire/loggers 1.0.0 LogService/
//                           relationship scip-cap npm @capire/loggers 1.0.0 LogService/Logger# implementation
//                           relationship scip-odata odata LogService . EntityContainer#Loggers. reference
//                           relationship scip-odata odata LogService . Loggers# reference
//                             ^^^^^^ reference scip-cap npm @capire/loggers 1.0.0 LogService/Logger#
//                                      ⌃ enclosing_range_end scip-cap npm @capire/loggers 1.0.0 LogService/Loggers#
//  ⌄ enclosing_range_start scip-cap npm @capire/loggers 1.0.0 LogService/Logger#
    entity Logger {
//         ^^^^^^ definition scip-cap npm @capire/loggers 1.0.0 LogService/Logger#
//                kind Class
//                display_name Logger
//                signature_documentation
//                > entity Logger
//                enclosing_symbol scip-cap npm @capire/loggers 1.0.0 LogService/
//                relationship scip-odata odata LogService . EntityContainer#Logger. reference
//                relationship scip-odata odata LogService . Logger# reference
//    ⌄ enclosing_range_start scip-cap npm @capire/loggers 1.0.0 LogService/Logger#id.
      key id : String;
//        ^^ definition scip-cap npm @capire/loggers 1.0.0 LogService/Logger#id.
//           kind Field
//           display_name id
//           signature_documentation
//           > id : String
//           enclosing_symbol scip-cap npm @capire/loggers 1.0.0 LogService/Logger#
//           relationship scip-cap npm @sap/cds . cds/String# type_definition
//           relationship scip-odata odata LogService . Logger#id. reference
//             ^^^^^^ reference scip-cap npm @sap/cds . cds/String#
//                  ⌃ enclosing_range_end scip-cap npm @capire/loggers 1.0.0 LogService/Logger#id.
//    ⌄ enclosing_range_start scip-cap npm @capire/loggers 1.0.0 LogService/Logger#level.
      level  : String;
//    ^^^^^ definition scip-cap npm @capire/loggers 1.0.0 LogService/Logger#level.
//          kind Field
//          display_name level
//          signature_documentation
//          > level : String
//          enclosing_symbol scip-cap npm @capire/loggers 1.0.0 LogService/Logger#
//          relationship scip-cap npm @sap/cds . cds/String# type_definition
//          relationship scip-odata odata LogService . Logger#level. reference
//             ^^^^^^ reference scip-cap npm @sap/cds . cds/String#
//                  ⌃ enclosing_range_end scip-cap npm @capire/loggers 1.0.0 LogService/Logger#level.
    }
//  ⌃ enclosing_range_end scip-cap npm @capire/loggers 1.0.0 LogService/Logger#
  
//  ⌄ enclosing_range_start scip-cap npm @capire/loggers 1.0.0 LogService/format().
    action format (
//         ^^^^^^ definition scip-cap npm @capire/loggers 1.0.0 LogService/format().
//                kind Method
//                display_name format
//                signature_documentation
//                > action format ( timestamp : Boolean, level : Boolean, tenant : Boolean, reqid : Boolean, id : Boolean, )
//                enclosing_symbol scip-cap npm @capire/loggers 1.0.0 LogService/
//                relationship scip-odata odata LogService . format(). reference
//    ⌄ enclosing_range_start scip-cap npm @capire/loggers 1.0.0 LogService/format().(timestamp)
      timestamp : Boolean,
//    ^^^^^^^^^ definition scip-cap npm @capire/loggers 1.0.0 LogService/format().(timestamp)
//              kind Parameter
//              display_name timestamp
//              signature_documentation
//              > timestamp : Boolean
//              enclosing_symbol scip-cap npm @capire/loggers 1.0.0 LogService/format().
//              relationship scip-cap npm @sap/cds . cds/Boolean# type_definition
//                ^^^^^^^ reference scip-cap npm @sap/cds . cds/Boolean#
//                      ⌃ enclosing_range_end scip-cap npm @capire/loggers 1.0.0 LogService/format().(timestamp)
//    ⌄ enclosing_range_start scip-cap npm @capire/loggers 1.0.0 LogService/format().(level)
      level     : Boolean,
//    ^^^^^ definition scip-cap npm @capire/loggers 1.0.0 LogService/format().(level)
//          kind Parameter
//          display_name level
//          signature_documentation
//          > level : Boolean
//          enclosing_symbol scip-cap npm @capire/loggers 1.0.0 LogService/format().
//          relationship scip-cap npm @sap/cds . cds/Boolean# type_definition
//                ^^^^^^^ reference scip-cap npm @sap/cds . cds/Boolean#
//                      ⌃ enclosing_range_end scip-cap npm @capire/loggers 1.0.0 LogService/format().(level)
//    ⌄ enclosing_range_start scip-cap npm @capire/loggers 1.0.0 LogService/format().(tenant)
      tenant    : Boolean,
//    ^^^^^^ definition scip-cap npm @capire/loggers 1.0.0 LogService/format().(tenant)
//           kind Parameter
//           display_name tenant
//           signature_documentation
//           > tenant : Boolean
//           enclosing_symbol scip-cap npm @capire/loggers 1.0.0 LogService/format().
//           relationship scip-cap npm @sap/cds . cds/Boolean# type_definition
//                ^^^^^^^ reference scip-cap npm @sap/cds . cds/Boolean#
//                      ⌃ enclosing_range_end scip-cap npm @capire/loggers 1.0.0 LogService/format().(tenant)
//    ⌄ enclosing_range_start scip-cap npm @capire/loggers 1.0.0 LogService/format().(reqid)
      reqid     : Boolean,
//    ^^^^^ definition scip-cap npm @capire/loggers 1.0.0 LogService/format().(reqid)
//          kind Parameter
//          display_name reqid
//          signature_documentation
//          > reqid : Boolean
//          enclosing_symbol scip-cap npm @capire/loggers 1.0.0 LogService/format().
//          relationship scip-cap npm @sap/cds . cds/Boolean# type_definition
//                ^^^^^^^ reference scip-cap npm @sap/cds . cds/Boolean#
//                      ⌃ enclosing_range_end scip-cap npm @capire/loggers 1.0.0 LogService/format().(reqid)
//    ⌄ enclosing_range_start scip-cap npm @capire/loggers 1.0.0 LogService/format().(id)
      id        : Boolean,
//    ^^ definition scip-cap npm @capire/loggers 1.0.0 LogService/format().(id)
//       kind Parameter
//       display_name id
//       signature_documentation
//       > id : Boolean
//       enclosing_symbol scip-cap npm @capire/loggers 1.0.0 LogService/format().
//       relationship scip-cap npm @sap/cds . cds/Boolean# type_definition
//                ^^^^^^^ reference scip-cap npm @sap/cds . cds/Boolean#
//                      ⌃ enclosing_range_end scip-cap npm @capire/loggers 1.0.0 LogService/format().(id)
    );
//   ⌃ enclosing_range_end scip-cap npm @capire/loggers 1.0.0 LogService/format().
  
//  ⌄ enclosing_range_start scip-cap npm @capire/loggers 1.0.0 LogService/debug().
//                ⌄ enclosing_range_start scip-cap npm @capire/loggers 1.0.0 LogService/debug().(logger)
    action debug (logger : String) returns Logger;
//         ^^^^^ definition scip-cap npm @capire/loggers 1.0.0 LogService/debug().
//               kind Method
//               display_name debug
//               signature_documentation
//               > action debug (logger : String) returns Logger
//               enclosing_symbol scip-cap npm @capire/loggers 1.0.0 LogService/
//               relationship scip-odata odata LogService . debug(). reference
//                ^^^^^^ definition scip-cap npm @capire/loggers 1.0.0 LogService/debug().(logger)
//                       kind Parameter
//                       display_name logger
//                       signature_documentation
//                       > logger : String
//                       enclosing_symbol scip-cap npm @capire/loggers 1.0.0 LogService/debug().
//                       relationship scip-cap npm @sap/cds . cds/String# type_definition
//                         ^^^^^^ reference scip-cap npm @sap/cds . cds/String#
//                                         ^^^^^^ reference scip-cap npm @capire/loggers 1.0.0 LogService/Logger#
//                              ⌃ enclosing_range_end scip-cap npm @capire/loggers 1.0.0 LogService/debug().(logger)
//                                               ⌃ enclosing_range_end scip-cap npm @capire/loggers 1.0.0 LogService/debug().
//  ⌄ enclosing_range_start scip-cap npm @capire/loggers 1.0.0 LogService/reset().
//                ⌄ enclosing_range_start scip-cap npm @capire/loggers 1.0.0 LogService/reset().(logger)
    action reset (logger : String) returns Logger;
//         ^^^^^ definition scip-cap npm @capire/loggers 1.0.0 LogService/reset().
//               kind Method
//               display_name reset
//               signature_documentation
//               > action reset (logger : String) returns Logger
//               enclosing_symbol scip-cap npm @capire/loggers 1.0.0 LogService/
//               relationship scip-odata odata LogService . reset(). reference
//                ^^^^^^ definition scip-cap npm @capire/loggers 1.0.0 LogService/reset().(logger)
//                       kind Parameter
//                       display_name logger
//                       signature_documentation
//                       > logger : String
//                       enclosing_symbol scip-cap npm @capire/loggers 1.0.0 LogService/reset().
//                       relationship scip-cap npm @sap/cds . cds/String# type_definition
//                         ^^^^^^ reference scip-cap npm @sap/cds . cds/String#
//                                         ^^^^^^ reference scip-cap npm @capire/loggers 1.0.0 LogService/Logger#
//                              ⌃ enclosing_range_end scip-cap npm @capire/loggers 1.0.0 LogService/reset().(logger)
//                                               ⌃ enclosing_range_end scip-cap npm @capire/loggers 1.0.0 LogService/reset().
  
  }
//⌃ enclosing_range_end scip-cap npm @capire/loggers 1.0.0 LogService/
  
