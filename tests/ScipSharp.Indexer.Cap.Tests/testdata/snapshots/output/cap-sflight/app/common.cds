  using { Currency } from '../db/common';
//        ^^^^^^^^ reference scip-cap npm @sap/cds . Currency#
  
  
  // Workarounds for overly strict OData libs and clients
//                       ⌄ enclosing_range_start scip-cap npm @sap/cds . cds/UUID#`@com.sap.vocabularies.UI.v1.Hidden`.
  annotate cds.UUID with @UI.Hidden  @odata.Type : 'Edm.String';
//         ^^^ reference scip-cap npm @sap/cds . cds/
//             ^^^^ reference scip-cap npm @sap/cds . cds/UUID#
//                        ^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . Hidden.
//                        ^^^^^^^^^ definition scip-cap npm @sap/cds . cds/UUID#`@com.sap.vocabularies.UI.v1.Hidden`.
//                                  kind Property
//                                  display_name @Hidden
//                                  enclosing_symbol scip-cap npm @sap/cds . cds/UUID#
//                                  documentation
//                                  > Annotation `@com.sap.vocabularies.UI.v1.Hidden`
//                                  relationship scip-odata odata com.sap.vocabularies.UI.v1 . Hidden. reference
//                                ⌃ enclosing_range_end scip-cap npm @sap/cds . cds/UUID#`@com.sap.vocabularies.UI.v1.Hidden`.
  
//                       ⌄ enclosing_range_start scip-cap npm @sap/cds . Currency#`@com.sap.vocabularies.Common.v1.UnitSpecificScale`.
  annotate Currency with @Common.UnitSpecificScale : 'Decimals';
//         ^^^^^^^^ reference scip-cap npm @sap/cds . Currency#
//                        ^^^^^^^^^^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . UnitSpecificScale.
//                        ^^^^^^^^^^^^^^^^^^^^^^^^ definition scip-cap npm @sap/cds . Currency#`@com.sap.vocabularies.Common.v1.UnitSpecificScale`.
//                                                 kind Property
//                                                 display_name @UnitSpecificScale
//                                                 enclosing_symbol scip-cap npm @sap/cds . Currency#
//                                                 documentation
//                                                 > Annotation `@com.sap.vocabularies.Common.v1.UnitSpecificScale`
//                                                 relationship scip-odata odata com.sap.vocabularies.Common.v1 . UnitSpecificScale. reference
//                                                            ⌃ enclosing_range_end scip-cap npm @sap/cds . Currency#`@com.sap.vocabularies.Common.v1.UnitSpecificScale`.
  
