  using { sap.capire.incidents as my } from '../db/schema';
//        ^^^ reference scip-cap npm @capire/incidents 1.0.0 sap/
//            ^^^^^^ reference scip-cap npm @capire/incidents 1.0.0 sap/capire/
//                   ^^^^^^^^^ reference scip-cap npm @capire/incidents 1.0.0 sap/capire/incidents/
//                                ^^ reference scip-cap npm @capire/incidents 1.0.0 sap/capire/incidents/
  
//⌄ enclosing_range_start scip-cap npm @capire/incidents 1.0.0 ProcessorService/
  service ProcessorService {
//        ^^^^^^^^^^^^^^^^ definition scip-cap npm @capire/incidents 1.0.0 ProcessorService/
//                         kind Interface
//                         display_name ProcessorService
//                         signature_documentation
//                         > service ProcessorService
//  ⌄ enclosing_range_start scip-cap npm @capire/incidents 1.0.0 ProcessorService/Incidents#
    entity Incidents as projection on my.Incidents;
//         ^^^^^^^^^ definition scip-cap npm @capire/incidents 1.0.0 ProcessorService/Incidents#
//                   kind Class
//                   display_name Incidents
//                   signature_documentation
//                   > entity Incidents as projection on my.Incidents
//                   enclosing_symbol scip-cap npm @capire/incidents 1.0.0 ProcessorService/
//                   relationship scip-cap npm @capire/incidents 1.0.0 sap/capire/incidents/Incidents# reference
//                   relationship scip-odata odata ProcessorService . EntityContainer#Incidents. reference
//                   relationship scip-odata odata ProcessorService . Incidents# reference
//                                    ^^ reference scip-cap npm @capire/incidents 1.0.0 sap/capire/incidents/
//                                       ^^^^^^^^^ reference scip-cap npm @capire/incidents 1.0.0 sap/capire/incidents/Incidents#
//                                                ⌃ enclosing_range_end scip-cap npm @capire/incidents 1.0.0 ProcessorService/Incidents#
    annotate my.Customers with @cds.autoexpose;
//           ^^ reference scip-cap npm @capire/incidents 1.0.0 sap/capire/incidents/
//              ^^^^^^^^^ reference scip-cap npm @capire/incidents 1.0.0 sap/capire/incidents/Customers#
  }
//⌃ enclosing_range_end scip-cap npm @capire/incidents 1.0.0 ProcessorService/
  
