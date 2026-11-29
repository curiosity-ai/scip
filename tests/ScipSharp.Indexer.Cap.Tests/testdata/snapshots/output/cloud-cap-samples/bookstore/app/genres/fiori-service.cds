  using { sap.capire.bookshop.Genres } from '@capire/bookstore';
//        ^^^ reference scip-cap npm @capire/bookshop 1.0.0 sap/
//            ^^^^^^ reference scip-cap npm @capire/bookshop 1.0.0 sap/capire/
//                   ^^^^^^^^ reference scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/
//                            ^^^^^^ reference scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Genres#
  
  annotate Genres with @cds.search: {name};
//         ^^^^^^ reference scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Genres#
  annotate Genres with @readonly;
//         ^^^^^^ reference scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Genres#
  annotate Genres with {
//         ^^^^^^ reference scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Genres#
    name @title: '{i18n>Genre}';
//  ^^^^ reference scip-cap npm @sap/cds . sap/common/CodeList#name.
  }
  
  // Lists
  annotate Genres with @(
//         ^^^^^^ reference scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Genres#
    Common.SemanticKey : [name],
//                        ^^^^ reference scip-cap npm @sap/cds . sap/common/CodeList#name.
    UI.SelectionFields : [name],
//                        ^^^^ reference scip-cap npm @sap/cds . sap/common/CodeList#name.
    UI.LineItem : [
     { Value: name, Label: '{i18n>Name}' },
//            ^^^^ reference scip-cap npm @sap/cds . sap/common/CodeList#name.
    ],
  );
  
  // Details
  annotate Genres with @(UI : {
//         ^^^^^^ reference scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Genres#
    Identification : [{ Value: name }],
//                             ^^^^ reference scip-cap npm @sap/cds . sap/common/CodeList#name.
    HeaderInfo     : {
      TypeName       : '{i18n>Genre}',
      TypeNamePlural : '{i18n>Genres}',
      Title          : { Value: name },
//                              ^^^^ reference scip-cap npm @sap/cds . sap/common/CodeList#name.
      Description    : { Value: ID }
//                              ^^ reference scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Genres#ID.
    }
  });
  
  
  // Tree Views
  // annotate AdminService.Genres with @hierarchy; // upcomming simplification
  using from './tree-view';
  using from './value-help';
  
