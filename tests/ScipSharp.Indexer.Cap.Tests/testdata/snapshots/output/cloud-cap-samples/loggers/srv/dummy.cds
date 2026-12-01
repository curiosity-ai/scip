//⌄ enclosing_range_start scip-cap npm @capire/loggers 1.0.0 Sue/
  service Sue {
//        ^^^ definition scip-cap npm @capire/loggers 1.0.0 Sue/
//            kind Interface
//            display_name Sue
//            signature_documentation
//            > service Sue
//  ⌄ enclosing_range_start scip-cap npm @capire/loggers 1.0.0 Sue/Dummy#
//                 ⌄ enclosing_range_start scip-cap npm @capire/loggers 1.0.0 Sue/Dummy#ID.
//                               ⌄ enclosing_range_start scip-cap npm @capire/loggers 1.0.0 Sue/Dummy#title.
    entity Dummy { key ID: UUID; title: String; }
//         ^^^^^ definition scip-cap npm @capire/loggers 1.0.0 Sue/Dummy#
//               kind Class
//               display_name Dummy
//               signature_documentation
//               > entity Dummy
//               enclosing_symbol scip-cap npm @capire/loggers 1.0.0 Sue/
//               relationship scip-odata odata Sue . Dummy# reference
//               relationship scip-odata odata Sue . EntityContainer#Dummy. reference
//                     ^^ definition scip-cap npm @capire/loggers 1.0.0 Sue/Dummy#ID.
//                        kind Field
//                        display_name ID
//                        signature_documentation
//                        > ID: UUID
//                        enclosing_symbol scip-cap npm @capire/loggers 1.0.0 Sue/Dummy#
//                        relationship scip-cap npm @sap/cds . cds/UUID# type_definition
//                        relationship scip-odata odata Sue . Dummy#ID. reference
//                         ^^^^ reference scip-cap npm @sap/cds . cds/UUID#
//                               ^^^^^ definition scip-cap npm @capire/loggers 1.0.0 Sue/Dummy#title.
//                                     kind Field
//                                     display_name title
//                                     signature_documentation
//                                     > title: String
//                                     enclosing_symbol scip-cap npm @capire/loggers 1.0.0 Sue/Dummy#
//                                     relationship scip-cap npm @sap/cds . cds/String# type_definition
//                                     relationship scip-odata odata Sue . Dummy#title. reference
//                                      ^^^^^^ reference scip-cap npm @sap/cds . cds/String#
//                            ⌃ enclosing_range_end scip-cap npm @capire/loggers 1.0.0 Sue/Dummy#ID.
//                                           ⌃ enclosing_range_end scip-cap npm @capire/loggers 1.0.0 Sue/Dummy#title.
//                                              ⌃ enclosing_range_end scip-cap npm @capire/loggers 1.0.0 Sue/Dummy#
  }
//⌃ enclosing_range_end scip-cap npm @capire/loggers 1.0.0 Sue/
  
