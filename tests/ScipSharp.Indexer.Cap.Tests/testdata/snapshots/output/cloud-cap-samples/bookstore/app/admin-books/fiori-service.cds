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
//  ⌄ enclosing_range_start scip-cap npm @capire/bookshop 1.0.0 AdminService/Books#`@com.sap.vocabularies.UI.v1.Facets`.
    Facets: [
//  ^^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . Facets.
//  ^^^^^^ definition scip-cap npm @capire/bookshop 1.0.0 AdminService/Books#`@com.sap.vocabularies.UI.v1.Facets`.
//         kind Property
//         display_name @Facets
//         enclosing_symbol scip-cap npm @capire/bookshop 1.0.0 AdminService/Books#
//         documentation
//         > Annotation `@com.sap.vocabularies.UI.v1.Facets`
//         relationship scip-odata odata AdminService . Books#`@com.sap.vocabularies.UI.v1.Facets`. reference
//         relationship scip-odata odata com.sap.vocabularies.UI.v1 . Facets. reference
     {$Type: 'UI.ReferenceFacet', Label: '{i18n>General}', Target: '@UI.FieldGroup#General'},
//            ^^^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . ReferenceFacet#
//                                ^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . ReferenceFacet#Label.
//                                                         ^^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . ReferenceFacet#Target.
//                                                                  ^^^^^^^^^^^^^^^^^^^^^^ reference scip-cap npm @capire/bookshop 1.0.0 AdminService/Books#`@com.sap.vocabularies.UI.v1.FieldGroup#General`.
//                                                                   ^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . FieldGroup.
     {$Type: 'UI.ReferenceFacet', Label: '{i18n>Translations}', Target:  'texts/@UI.LineItem'},
//            ^^^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . ReferenceFacet#
//                                ^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . ReferenceFacet#Label.
//                                                              ^^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . ReferenceFacet#Target.
//                                                                        ^^^^^ reference scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Books#texts.
//                                                                              ^^^^^^^^^^^^ reference scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Books#texts#`@com.sap.vocabularies.UI.v1.LineItem`.
//                                                                               ^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . LineItem.
     {$Type: 'UI.ReferenceFacet', Label: '{i18n>Details}', Target: '@UI.FieldGroup#Details'},
//            ^^^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . ReferenceFacet#
//                                ^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . ReferenceFacet#Label.
//                                                         ^^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . ReferenceFacet#Target.
//                                                                  ^^^^^^^^^^^^^^^^^^^^^^ reference scip-cap npm @capire/bookshop 1.0.0 AdminService/Books#`@com.sap.vocabularies.UI.v1.FieldGroup#Details`.
//                                                                   ^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . FieldGroup.
     {$Type: 'UI.ReferenceFacet', Label: '{i18n>Admin}', Target: '@UI.FieldGroup#Admin'},
//            ^^^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . ReferenceFacet#
//                                ^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . ReferenceFacet#Label.
//                                                       ^^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . ReferenceFacet#Target.
//                                                                ^^^^^^^^^^^^^^^^^^^^ reference scip-cap npm @capire/bookshop 1.0.0 AdminService/Books#`@com.sap.vocabularies.UI.v1.FieldGroup#Admin`.
//                                                                 ^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . FieldGroup.
    ],
//  ⌃ enclosing_range_end scip-cap npm @capire/bookshop 1.0.0 AdminService/Books#`@com.sap.vocabularies.UI.v1.Facets`.
//  ⌄ enclosing_range_start scip-cap npm @capire/bookshop 1.0.0 AdminService/Books#`@com.sap.vocabularies.UI.v1.FieldGroup#General`.
    FieldGroup#General: {
//  ^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . FieldGroup.
//  ^^^^^^^^^^ definition scip-cap npm @capire/bookshop 1.0.0 AdminService/Books#`@com.sap.vocabularies.UI.v1.FieldGroup#General`.
//             kind Property
//             display_name @FieldGroup#General
//             enclosing_symbol scip-cap npm @capire/bookshop 1.0.0 AdminService/Books#
//             documentation
//             > Annotation `@com.sap.vocabularies.UI.v1.FieldGroup#General`
//             relationship scip-odata odata AdminService . Books#`@com.sap.vocabularies.UI.v1.FieldGroup#General`. reference
//             relationship scip-odata odata com.sap.vocabularies.UI.v1 . FieldGroup. reference
     Data: [
//   ^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . FieldGroupType#Data.
      {Value: title},
//     ^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . DataField#Value.
//            ^^^^^ reference scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Books#title.
      {Value: author_ID},
//     ^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . DataField#Value.
//            ^^^^^^ reference scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Books#author.
//                   ^^ reference scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Authors#ID.
      {Value: genre_ID},
//     ^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . DataField#Value.
//            ^^^^^ reference scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Books#genre.
//                  ^^ reference scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Genres#ID.
      {Value: descr},
//     ^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . DataField#Value.
//            ^^^^^ reference scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Books#descr.
     ]
    },
//  ⌃ enclosing_range_end scip-cap npm @capire/bookshop 1.0.0 AdminService/Books#`@com.sap.vocabularies.UI.v1.FieldGroup#General`.
//  ⌄ enclosing_range_start scip-cap npm @capire/bookshop 1.0.0 AdminService/Books#`@com.sap.vocabularies.UI.v1.FieldGroup#Details`.
    FieldGroup#Details: {
//  ^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . FieldGroup.
//  ^^^^^^^^^^ definition scip-cap npm @capire/bookshop 1.0.0 AdminService/Books#`@com.sap.vocabularies.UI.v1.FieldGroup#Details`.
//             kind Property
//             display_name @FieldGroup#Details
//             enclosing_symbol scip-cap npm @capire/bookshop 1.0.0 AdminService/Books#
//             documentation
//             > Annotation `@com.sap.vocabularies.UI.v1.FieldGroup#Details`
//             relationship scip-odata odata AdminService . Books#`@com.sap.vocabularies.UI.v1.FieldGroup#Details`. reference
//             relationship scip-odata odata com.sap.vocabularies.UI.v1 . FieldGroup. reference
     Data: [
//   ^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . FieldGroupType#Data.
      {Value: stock},
//     ^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . DataField#Value.
//            ^^^^^ reference scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Books#stock.
      {Value: price},
//     ^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . DataField#Value.
//            ^^^^^ reference scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Books#price.
      {Value: currency_code, Label: '{i18n>Currency}'},
//     ^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . DataField#Value.
//            ^^^^^^^^ reference scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Books#currency.
//                     ^^^^ reference scip-cap npm @sap/cds . sap/common/Currencies#code.
//                           ^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . DataField#Label.
//                                         ^^^^^^^^ reference scip-cap npm @capire/bookstore 1.0.0 i18n:Currency.
     ]
    },
//  ⌃ enclosing_range_end scip-cap npm @capire/bookshop 1.0.0 AdminService/Books#`@com.sap.vocabularies.UI.v1.FieldGroup#Details`.
//  ⌄ enclosing_range_start scip-cap npm @capire/bookshop 1.0.0 AdminService/Books#`@com.sap.vocabularies.UI.v1.FieldGroup#Admin`.
    FieldGroup#Admin: {
//  ^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . FieldGroup.
//  ^^^^^^^^^^ definition scip-cap npm @capire/bookshop 1.0.0 AdminService/Books#`@com.sap.vocabularies.UI.v1.FieldGroup#Admin`.
//             kind Property
//             display_name @FieldGroup#Admin
//             enclosing_symbol scip-cap npm @capire/bookshop 1.0.0 AdminService/Books#
//             documentation
//             > Annotation `@com.sap.vocabularies.UI.v1.FieldGroup#Admin`
//             relationship scip-odata odata AdminService . Books#`@com.sap.vocabularies.UI.v1.FieldGroup#Admin`. reference
//             relationship scip-odata odata com.sap.vocabularies.UI.v1 . FieldGroup. reference
     Data: [
//   ^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . FieldGroupType#Data.
      {Value: createdBy},
//     ^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . DataField#Value.
//            ^^^^^^^^^ reference scip-cap npm @sap/cds . managed#createdBy.
      {Value: createdAt},
//     ^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . DataField#Value.
//            ^^^^^^^^^ reference scip-cap npm @sap/cds . managed#createdAt.
      {Value: modifiedBy},
//     ^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . DataField#Value.
//            ^^^^^^^^^^ reference scip-cap npm @sap/cds . managed#modifiedBy.
      {Value: modifiedAt}
//     ^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . DataField#Value.
//            ^^^^^^^^^^ reference scip-cap npm @sap/cds . managed#modifiedAt.
     ]
    }
//  ⌃ enclosing_range_end scip-cap npm @capire/bookshop 1.0.0 AdminService/Books#`@com.sap.vocabularies.UI.v1.FieldGroup#Admin`.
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
//        ⌄ enclosing_range_start scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Books#genre.`@com.sap.vocabularies.Common.v1.Label`.
          Label    : 'Genre',
//        ^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . Label.
//        ^^^^^ definition scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Books#genre.`@com.sap.vocabularies.Common.v1.Label`.
//              kind Property
//              display_name @Label
//              enclosing_symbol scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Books#genre.
//              documentation
//              > Annotation `@com.sap.vocabularies.Common.v1.Label`
//              relationship scip-odata odata com.sap.vocabularies.Common.v1 . Label. reference
//                         ⌃ enclosing_range_end scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Books#genre.`@com.sap.vocabularies.Common.v1.Label`.
//        ⌄ enclosing_range_start scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Books#genre.`@com.sap.vocabularies.Common.v1.ValueList`.
          ValueList: {
//        ^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . ValueList.
//        ^^^^^^^^^ definition scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Books#genre.`@com.sap.vocabularies.Common.v1.ValueList`.
//                  kind Property
//                  display_name @ValueList
//                  enclosing_symbol scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Books#genre.
//                  documentation
//                  > Annotation `@com.sap.vocabularies.Common.v1.ValueList`
//                  relationship scip-odata odata com.sap.vocabularies.Common.v1 . ValueList. reference
              CollectionPath              : 'Genres',
//            ^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . ValueListType#CollectionPath.
              Parameters                  : [
//            ^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . ValueListType#Parameters.
              {
                  $Type            : 'Common.ValueListParameterDisplayOnly',
//                                    ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . ValueListParameterDisplayOnly#
                  ValueListProperty: 'name',
//                ^^^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . ValueListParameterDisplayOnly#ValueListProperty.
              },
              {
                  $Type            : 'Common.ValueListParameterInOut',
//                                    ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . ValueListParameterInOut#
                  LocalDataProperty: genre_ID,
//                ^^^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . ValueListParameterInOut#LocalDataProperty.
//                                   ^^^^^ reference scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Books#genre.
//                                         ^^ reference scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Genres#ID.
                  ValueListProperty: 'ID',
//                ^^^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . ValueListParameterInOut#ValueListProperty.
              }
              ],
          }
//        ⌃ enclosing_range_end scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Books#genre.`@com.sap.vocabularies.Common.v1.ValueList`.
      });
  }
  
  // Hide ID because of the ValueHelp
  annotate AdminService.Genres with {
//         ^^^^^^^^^^^^ reference scip-cap npm @capire/bookshop 1.0.0 AdminService/
//                      ^^^^^^ reference scip-cap npm @capire/bookshop 1.0.0 AdminService/Genres#
//     ⌄ enclosing_range_start scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Genres#ID.`@com.sap.vocabularies.UI.v1.Hidden`.
    ID @UI.Hidden;
//  ^^ reference scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Genres#ID.
//      ^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . Hidden.
//      ^^^^^^^^^ definition scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Genres#ID.`@com.sap.vocabularies.UI.v1.Hidden`.
//                kind Property
//                display_name @Hidden
//                enclosing_symbol scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Genres#ID.
//                documentation
//                > Annotation `@com.sap.vocabularies.UI.v1.Hidden`
//                relationship scip-odata odata com.sap.vocabularies.UI.v1 . Hidden. reference
//              ⌃ enclosing_range_end scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Genres#ID.`@com.sap.vocabularies.UI.v1.Hidden`.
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
//                                  ^^^^^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . DraftRoot.
  
  annotate AdminService.Books.texts with @(
//         ^^^^^^^^^^^^ reference scip-cap npm @capire/bookshop 1.0.0 AdminService/
//                      ^^^^^ reference scip-cap npm @capire/bookshop 1.0.0 AdminService/Books#
//                            ^^^^^ reference scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Books#texts.
   UI: {
//  ⌄ enclosing_range_start scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Books#texts#`@com.sap.vocabularies.UI.v1.Identification`.
    Identification: [{Value:title}],
//  ^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . Identification.
//  ^^^^^^^^^^^^^^ definition scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Books#texts#`@com.sap.vocabularies.UI.v1.Identification`.
//                 kind Property
//                 display_name @Identification
//                 enclosing_symbol scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Books#texts#
//                 documentation
//                 > Annotation `@com.sap.vocabularies.UI.v1.Identification`
//                 relationship scip-odata odata com.sap.vocabularies.UI.v1 . Identification. reference
//                    ^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . DataField#Value.
//                          ^^^^^ reference scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Books#title.
//                                ⌃ enclosing_range_end scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Books#texts#`@com.sap.vocabularies.UI.v1.Identification`.
//  ⌄ enclosing_range_start scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Books#texts#`@com.sap.vocabularies.UI.v1.SelectionFields`.
    SelectionFields: [ locale, title ],
//  ^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . SelectionFields.
//  ^^^^^^^^^^^^^^^ definition scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Books#texts#`@com.sap.vocabularies.UI.v1.SelectionFields`.
//                  kind Property
//                  display_name @SelectionFields
//                  enclosing_symbol scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Books#texts#
//                  documentation
//                  > Annotation `@com.sap.vocabularies.UI.v1.SelectionFields`
//                  relationship scip-odata odata com.sap.vocabularies.UI.v1 . SelectionFields. reference
//                     ^^^^^^ reference scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Books#texts#locale.
//                             ^^^^^ reference scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Books#title.
//                                   ⌃ enclosing_range_end scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Books#texts#`@com.sap.vocabularies.UI.v1.SelectionFields`.
//  ⌄ enclosing_range_start scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Books#texts#`@com.sap.vocabularies.UI.v1.LineItem`.
    LineItem: [
//  ^^^^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . LineItem.
//  ^^^^^^^^ definition scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Books#texts#`@com.sap.vocabularies.UI.v1.LineItem`.
//           kind Property
//           display_name @LineItem
//           enclosing_symbol scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Books#texts#
//           documentation
//           > Annotation `@com.sap.vocabularies.UI.v1.LineItem`
//           relationship scip-odata odata com.sap.vocabularies.UI.v1 . LineItem. reference
     {Value: locale, Label: 'Locale'},
//    ^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . DataField#Value.
//           ^^^^^^ reference scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Books#texts#locale.
//                   ^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . DataField#Label.
     {Value: title, Label: 'Title'},
//    ^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . DataField#Value.
//           ^^^^^ reference scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Books#title.
//                  ^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . DataField#Label.
     {Value: descr, Label: 'Description'},
//    ^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . DataField#Value.
//           ^^^^^ reference scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Books#descr.
//                  ^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . DataField#Label.
    ]
//  ⌃ enclosing_range_end scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Books#texts#`@com.sap.vocabularies.UI.v1.LineItem`.
   }
  );
  
  annotate AdminService.Books.texts with {
//         ^^^^^^^^^^^^ reference scip-cap npm @capire/bookshop 1.0.0 AdminService/
//                      ^^^^^ reference scip-cap npm @capire/bookshop 1.0.0 AdminService/Books#
//                            ^^^^^ reference scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Books#texts.
//             ⌄ enclosing_range_start scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Books#ID.`@com.sap.vocabularies.UI.v1.Hidden`.
      ID       @UI.Hidden;
//    ^^ reference scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Books#ID.
//              ^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . Hidden.
//              ^^^^^^^^^ definition scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Books#ID.`@com.sap.vocabularies.UI.v1.Hidden`.
//                        kind Property
//                        display_name @Hidden
//                        enclosing_symbol scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Books#ID.
//                        documentation
//                        > Annotation `@com.sap.vocabularies.UI.v1.Hidden`
//                        relationship scip-odata odata com.sap.vocabularies.UI.v1 . Hidden. reference
//                      ⌃ enclosing_range_end scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Books#ID.`@com.sap.vocabularies.UI.v1.Hidden`.
//             ⌄ enclosing_range_start scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Books#texts#ID_texts.`@com.sap.vocabularies.UI.v1.Hidden`.
      ID_texts @UI.Hidden;
//    ^^^^^^^^ reference scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Books#texts#ID_texts.
//              ^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . Hidden.
//              ^^^^^^^^^ definition scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Books#texts#ID_texts.`@com.sap.vocabularies.UI.v1.Hidden`.
//                        kind Property
//                        display_name @Hidden
//                        enclosing_symbol scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Books#texts#ID_texts.
//                        documentation
//                        > Annotation `@com.sap.vocabularies.UI.v1.Hidden`
//                        relationship scip-odata odata com.sap.vocabularies.UI.v1 . Hidden. reference
//                      ⌃ enclosing_range_end scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Books#texts#ID_texts.`@com.sap.vocabularies.UI.v1.Hidden`.
  };
  
  // Add Value Help for Locales
  annotate AdminService.Books.texts {
//         ^^^^^^^^^^^^ reference scip-cap npm @capire/bookshop 1.0.0 AdminService/
//                      ^^^^^ reference scip-cap npm @capire/bookshop 1.0.0 AdminService/Books#
//                            ^^^^^ reference scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Books#texts.
   locale @(
// ^^^^^^ reference scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Books#texts#locale.
    ValueList.entity:'Languages', Common.ValueListWithFixedValues, //show as drop down, not a dialog
//                                ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . ValueListWithFixedValues.
//                                ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^ definition scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Books#texts#locale.`@com.sap.vocabularies.Common.v1.ValueListWithFixedValues`.
//                                                                kind Property
//                                                                display_name @ValueListWithFixedValues
//                                                                enclosing_symbol scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Books#texts#locale.
//                                                                documentation
//                                                                > Annotation `@com.sap.vocabularies.Common.v1.ValueListWithFixedValues`
//                                                                relationship scip-odata odata com.sap.vocabularies.Common.v1 . ValueListWithFixedValues. reference
   )
  }
  // In addition we need to expose Languages through AdminService as a target for ValueList
  using { sap } from '@sap/cds/common';
//        ^^^ reference scip-cap npm @sap/cds . sap/
  extend service AdminService {
//               ^^^^^^^^^^^^ reference scip-cap npm @capire/bookshop 1.0.0 AdminService/
// ⌄ enclosing_range_start scip-cap npm @capire/bookstore 1.0.0 AdminService/Languages#
   @readonly entity Languages as projection on sap.common.Languages;
//  ^^^^^^^^ reference scip-odata odata Org.OData.Capabilities.V1 . InsertRestrictions.
//  ^^^^^^^^ reference scip-odata odata Org.OData.Capabilities.V1 . UpdateRestrictions.
//  ^^^^^^^^ reference scip-odata odata Org.OData.Capabilities.V1 . DeleteRestrictions.
//                  ^^^^^^^^^ definition scip-cap npm @capire/bookstore 1.0.0 AdminService/Languages#
//                            kind Class
//                            display_name Languages
//                            signature_documentation
//                            > entity Languages as projection on sap.common.Languages
//                            enclosing_symbol scip-cap npm @capire/bookshop 1.0.0 AdminService/
//                            relationship scip-cap npm @sap/cds . sap/common/Languages# reference
//                            relationship scip-odata odata AdminService . EntityContainer#Languages. reference
//                            relationship scip-odata odata AdminService . Languages# reference
//                                             ^^^ reference scip-cap npm @sap/cds . sap/
//                                                 ^^^^^^ reference scip-cap npm @sap/cds . sap/common/
//                                                        ^^^^^^^^^ reference scip-cap npm @sap/cds . sap/common/Languages#
//                                                                 ⌃ enclosing_range_end scip-cap npm @capire/bookstore 1.0.0 AdminService/Languages#
  }
  
  // Workaround for Fiori popup for asking user to enter a new UUID on Create
//                                      ⌄ enclosing_range_start scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Books#ID.`@Org.OData.Core.V1.Computed`.
  annotate AdminService.Books with { ID @Core.Computed; }
//         ^^^^^^^^^^^^ reference scip-cap npm @capire/bookshop 1.0.0 AdminService/
//                      ^^^^^ reference scip-cap npm @capire/bookshop 1.0.0 AdminService/Books#
//                                   ^^ reference scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Books#ID.
//                                       ^^^^^^^^^^^^^ reference scip-odata odata Org.OData.Core.V1 . Computed.
//                                       ^^^^^^^^^^^^^ definition scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Books#ID.`@Org.OData.Core.V1.Computed`.
//                                                     kind Property
//                                                     display_name @Computed
//                                                     enclosing_symbol scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Books#ID.
//                                                     documentation
//                                                     > Annotation `@Org.OData.Core.V1.Computed`
//                                                     relationship scip-odata odata Org.OData.Core.V1 . Computed. reference
//                                                   ⌃ enclosing_range_end scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Books#ID.`@Org.OData.Core.V1.Computed`.
  
