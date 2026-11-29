  using { AdminService } from '@capire/bookstore';
//        ^^^^^^^^^^^^ reference scip-cap npm @capire/bookshop 1.0.0 AdminService/
  using from '../common'; // to help UI linter get the complete annotations
  
  
  
  ////////////////////////////////////////////////////////////////////////////
  //
  // Books Object Page
  //
  
  annotate AdminService.Books with @(
//         ^^^^^^^^^^^^ reference scip-cap npm @capire/bookshop 1.0.0 AdminService/
//                      ^^^^^ reference scip-cap npm @capire/bookshop 1.0.0 AdminService/Books#
   UI: {
    Facets: [
     {$Type: 'UI.ReferenceFacet', Label: '{i18n>General}', Target: '@UI.FieldGroup#General'},
     {$Type: 'UI.ReferenceFacet', Label: '{i18n>Translations}', Target:  'texts/@UI.LineItem'},
     {$Type: 'UI.ReferenceFacet', Label: '{i18n>Details}', Target: '@UI.FieldGroup#Details'},
     {$Type: 'UI.ReferenceFacet', Label: '{i18n>Admin}', Target: '@UI.FieldGroup#Admin'},
    ],
    FieldGroup#General: {
     Data: [
      {Value: title},
//            ^^^^^ reference scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Books#title.
      {Value: author_ID},
//            ^^^^^^ reference scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Books#author.
//                   ^^ reference scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Authors#ID.
      {Value: genre_ID},
//            ^^^^^ reference scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Books#genre.
//                  ^^ reference scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Genres#ID.
      {Value: descr},
//            ^^^^^ reference scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Books#descr.
     ]
    },
    FieldGroup#Details: {
     Data: [
      {Value: stock},
//            ^^^^^ reference scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Books#stock.
      {Value: price},
//            ^^^^^ reference scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Books#price.
      {Value: currency_code, Label: '{i18n>Currency}'},
//            ^^^^^^^^ reference scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Books#currency.
//                     ^^^^ reference scip-cap npm @sap/cds . sap/common/Currencies#code.
//                                         ^^^^^^^^ reference scip-cap npm @capire/bookstore 1.0.0 i18n:Currency.
     ]
    },
    FieldGroup#Admin: {
     Data: [
      {Value: createdBy},
//            ^^^^^^^^^ reference scip-cap npm @sap/cds . managed#createdBy.
      {Value: createdAt},
//            ^^^^^^^^^ reference scip-cap npm @sap/cds . managed#createdAt.
      {Value: modifiedBy},
//            ^^^^^^^^^^ reference scip-cap npm @sap/cds . managed#modifiedBy.
      {Value: modifiedAt}
//            ^^^^^^^^^^ reference scip-cap npm @sap/cds . managed#modifiedAt.
     ]
    }
   }
  );
  
  ////////////////////////////////////////////////////////////////////////////
  //
  // Value Help for Tree Table
  //
  annotate AdminService.Books with {
//         ^^^^^^^^^^^^ reference scip-cap npm @capire/bookshop 1.0.0 AdminService/
//                      ^^^^^ reference scip-cap npm @capire/bookshop 1.0.0 AdminService/Books#
      genre @(Common: {
//    ^^^^^ reference scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Books#genre.
          Label    : 'Genre',
          ValueList: {
              CollectionPath              : 'Genres',
              Parameters                  : [
              {
                  $Type            : 'Common.ValueListParameterDisplayOnly',
                  ValueListProperty: 'name',
              },
              {
                  $Type            : 'Common.ValueListParameterInOut',
                  LocalDataProperty: genre_ID,
//                                   ^^^^^ reference scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Books#genre.
//                                         ^^ reference scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Genres#ID.
                  ValueListProperty: 'ID',
              }
              ],
          }
      });
  }
  
  // Hide ID because of the ValueHelp
  annotate AdminService.Genres with {
//         ^^^^^^^^^^^^ reference scip-cap npm @capire/bookshop 1.0.0 AdminService/
//                      ^^^^^^ reference scip-cap npm @capire/bookshop 1.0.0 AdminService/Genres#
    ID @UI.Hidden;
//  ^^ reference scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Genres#ID.
  };
  
  ////////////////////////////////////////////////////////////
  //
  //  Draft for Localized Data
  //
  
  annotate sap.capire.bookshop.Books with @fiori.draft.enabled;
//         ^^^ reference scip-cap npm @capire/bookshop 1.0.0 sap/
//             ^^^^^^ reference scip-cap npm @capire/bookshop 1.0.0 sap/capire/
//                    ^^^^^^^^ reference scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/
//                             ^^^^^ reference scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Books#
  annotate AdminService.Books with @odata.draft.enabled;
//         ^^^^^^^^^^^^ reference scip-cap npm @capire/bookshop 1.0.0 AdminService/
//                      ^^^^^ reference scip-cap npm @capire/bookshop 1.0.0 AdminService/Books#
  
  annotate AdminService.Books.texts with @(
//         ^^^^^^^^^^^^ reference scip-cap npm @capire/bookshop 1.0.0 AdminService/
//                      ^^^^^ reference scip-cap npm @capire/bookshop 1.0.0 AdminService/Books#
//                            ^^^^^ reference scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Books#texts.
   UI: {
    Identification: [{Value:title}],
//                          ^^^^^ reference scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Books#title.
    SelectionFields: [ locale, title ],
//                     ^^^^^^ reference scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Books#texts#locale.
//                             ^^^^^ reference scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Books#title.
    LineItem: [
     {Value: locale, Label: 'Locale'},
//           ^^^^^^ reference scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Books#texts#locale.
     {Value: title, Label: 'Title'},
//           ^^^^^ reference scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Books#title.
     {Value: descr, Label: 'Description'},
//           ^^^^^ reference scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Books#descr.
    ]
   }
  );
  
  annotate AdminService.Books.texts with {
//         ^^^^^^^^^^^^ reference scip-cap npm @capire/bookshop 1.0.0 AdminService/
//                      ^^^^^ reference scip-cap npm @capire/bookshop 1.0.0 AdminService/Books#
//                            ^^^^^ reference scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Books#texts.
      ID       @UI.Hidden;
//    ^^ reference scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Books#ID.
      ID_texts @UI.Hidden;
  };
  
  // Add Value Help for Locales
  annotate AdminService.Books.texts {
//         ^^^^^^^^^^^^ reference scip-cap npm @capire/bookshop 1.0.0 AdminService/
//                      ^^^^^ reference scip-cap npm @capire/bookshop 1.0.0 AdminService/Books#
//                            ^^^^^ reference scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Books#texts.
   locale @(
// ^^^^^^ reference scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Books#texts#locale.
    ValueList.entity:'Languages', Common.ValueListWithFixedValues, //show as drop down, not a dialog
   )
  }
  // In addition we need to expose Languages through AdminService as a target for ValueList
  using { sap } from '@sap/cds/common';
//        ^^^ reference scip-cap npm @sap/cds . sap/
  extend service AdminService {
//               ^^^^^^^^^^^^ reference scip-cap npm @capire/bookshop 1.0.0 AdminService/
// ⌄ enclosing_range_start scip-cap npm @capire/bookstore 1.0.0 AdminService/Languages#
   @readonly entity Languages as projection on sap.common.Languages;
//                  ^^^^^^^^^ definition scip-cap npm @capire/bookstore 1.0.0 AdminService/Languages#
//                            kind Class
//                            display_name Languages
//                            signature_documentation
//                            > entity Languages as projection on sap.common.Languages
//                            enclosing_symbol scip-cap npm @capire/bookshop 1.0.0 AdminService/
//                            relationship scip-cap npm @sap/cds . sap/common/Languages# reference
//                                             ^^^ reference scip-cap npm @sap/cds . sap/
//                                                 ^^^^^^ reference scip-cap npm @sap/cds . sap/common/
//                                                        ^^^^^^^^^ reference scip-cap npm @sap/cds . sap/common/Languages#
//                                                                 ⌃ enclosing_range_end scip-cap npm @capire/bookstore 1.0.0 AdminService/Languages#
  }
  
  // Workaround for Fiori popup for asking user to enter a new UUID on Create
  annotate AdminService.Books with { ID @Core.Computed; }
//         ^^^^^^^^^^^^ reference scip-cap npm @capire/bookshop 1.0.0 AdminService/
//                      ^^^^^ reference scip-cap npm @capire/bookshop 1.0.0 AdminService/Books#
//                                   ^^ reference scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Books#ID.
  
