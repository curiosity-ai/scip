  using { sap.capire.incidents as my } from '../db/schema';
//        ^^^ reference scip-cap npm @capire/incidents 1.0.0 sap/
//            ^^^^^^ reference scip-cap npm @capire/incidents 1.0.0 sap/capire/
//                   ^^^^^^^^^ reference scip-cap npm @capire/incidents 1.0.0 sap/capire/incidents/
//                                ^^ reference scip-cap npm @capire/incidents 1.0.0 sap/capire/incidents/
  
//⌄ enclosing_range_start scip-cap npm @capire/incidents 1.0.0 AdminService/
  service AdminService @(requires: 'admin') {
//        ^^^^^^^^^^^^ definition scip-cap npm @capire/incidents 1.0.0 AdminService/
//                     kind Interface
//                     display_name AdminService
//                     signature_documentation
//                     > service AdminService @(requires: 'admin')
//  ⌄ enclosing_range_start scip-cap npm @capire/incidents 1.0.0 AdminService/Customers#
    entity Customers as projection on my.Customers;
//         ^^^^^^^^^ definition scip-cap npm @capire/incidents 1.0.0 AdminService/Customers#
//                   kind Class
//                   display_name Customers
//                   signature_documentation
//                   > entity Customers as projection on my.Customers
//                   enclosing_symbol scip-cap npm @capire/incidents 1.0.0 AdminService/
//                   relationship scip-cap npm @capire/incidents 1.0.0 sap/capire/incidents/Customers# reference
//                   relationship scip-odata odata AdminService . Customers# reference
//                   relationship scip-odata odata AdminService . EntityContainer#Customers. reference
//                                    ^^ reference scip-cap npm @capire/incidents 1.0.0 sap/capire/incidents/
//                                       ^^^^^^^^^ reference scip-cap npm @capire/incidents 1.0.0 sap/capire/incidents/Customers#
//                                                ⌃ enclosing_range_end scip-cap npm @capire/incidents 1.0.0 AdminService/Customers#
  }
//⌃ enclosing_range_end scip-cap npm @capire/incidents 1.0.0 AdminService/
  
