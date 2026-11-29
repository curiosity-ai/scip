  // Value help with Tree View
  using from '../admin-books/fiori-service';
  annotate AdminService.Books:genre with @Common.ValueList.PresentationVariantQualifier: 'VH';
//         ^^^^^^^^^^^^ reference scip-cap npm @capire/bookshop 1.0.0 AdminService/
//                      ^^^^^ reference scip-cap npm @capire/bookshop 1.0.0 AdminService/Books#
//                            ^^^^^ reference scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Books#genre.
  annotate AdminService.Genres with @UI.PresentationVariant #VH: {
//         ^^^^^^^^^^^^ reference scip-cap npm @capire/bookshop 1.0.0 AdminService/
//                      ^^^^^^ reference scip-cap npm @capire/bookshop 1.0.0 AdminService/Genres#
    RecursiveHierarchyQualifier : 'GenresHierarchy',
  };
  
