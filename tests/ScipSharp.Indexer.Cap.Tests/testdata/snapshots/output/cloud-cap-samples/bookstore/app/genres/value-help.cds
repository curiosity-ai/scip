  // Value help with Tree View
  using from '../admin-books/fiori-service';
//                                       ⌄ enclosing_range_start scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Books#genre.`@com.sap.vocabularies.Common.v1.ValueList`.
  annotate AdminService.Books:genre with @Common.ValueList.PresentationVariantQualifier: 'VH';
//         ^^^^^^^^^^^^ reference scip-cap npm @capire/bookshop 1.0.0 AdminService/
//                      ^^^^^ reference scip-cap npm @capire/bookshop 1.0.0 AdminService/Books#
//                            ^^^^^ reference scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Books#genre.
//                                        ^^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . ValueList.
//                                        ^^^^^^^^^^^^^^^^ definition scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Books#genre.`@com.sap.vocabularies.Common.v1.ValueList`.
//                                                         ^^^^^^^^^^^^^^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . ValueListType#PresentationVariantQualifier.
//                                                                                          ⌃ enclosing_range_end scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Books#genre.`@com.sap.vocabularies.Common.v1.ValueList`.
//                                  ⌄ enclosing_range_start scip-cap npm @capire/bookshop 1.0.0 AdminService/Genres#`@com.sap.vocabularies.UI.v1.PresentationVariant#VH`.
  annotate AdminService.Genres with @UI.PresentationVariant #VH: {
//         ^^^^^^^^^^^^ reference scip-cap npm @capire/bookshop 1.0.0 AdminService/
//                      ^^^^^^ reference scip-cap npm @capire/bookshop 1.0.0 AdminService/Genres#
//                                   ^^^^^^^^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . PresentationVariant.
//                                   ^^^^^^^^^^^^^^^^^^^^^^ definition scip-cap npm @capire/bookshop 1.0.0 AdminService/Genres#`@com.sap.vocabularies.UI.v1.PresentationVariant#VH`.
//                                                          kind Property
//                                                          display_name @PresentationVariant#VH
//                                                          enclosing_symbol scip-cap npm @capire/bookshop 1.0.0 AdminService/Genres#
//                                                          documentation
//                                                          > Annotation `@com.sap.vocabularies.UI.v1.PresentationVariant#VH`
//                                                          relationship scip-odata odata AdminService . Genres#`@com.sap.vocabularies.UI.v1.PresentationVariant#VH`. reference
//                                                          relationship scip-odata odata com.sap.vocabularies.UI.v1 . PresentationVariant. reference
    RecursiveHierarchyQualifier : 'GenresHierarchy',
//  ^^^^^^^^^^^^^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . PresentationVariantType#RecursiveHierarchyQualifier.
  };
//⌃ enclosing_range_end scip-cap npm @capire/bookshop 1.0.0 AdminService/Genres#`@com.sap.vocabularies.UI.v1.PresentationVariant#VH`.
  
