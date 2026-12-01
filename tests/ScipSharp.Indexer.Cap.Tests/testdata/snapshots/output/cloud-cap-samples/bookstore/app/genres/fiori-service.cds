  using { sap.capire.bookshop.Genres } from '@capire/bookstore';
//        ^^^ reference scip-cap npm @capire/bookshop 1.0.0 sap/
//            ^^^^^^ reference scip-cap npm @capire/bookshop 1.0.0 sap/capire/
//                   ^^^^^^^^ reference scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/
//                            ^^^^^^ reference scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Genres#
  
  annotate Genres with @cds.search: {name};
//         ^^^^^^ reference scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Genres#
  annotate Genres with @readonly;
//         ^^^^^^ reference scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Genres#
//                      ^^^^^^^^ reference scip-odata odata Org.OData.Capabilities.V1 . InsertRestrictions.
//                      ^^^^^^^^ reference scip-odata odata Org.OData.Capabilities.V1 . UpdateRestrictions.
//                      ^^^^^^^^ reference scip-odata odata Org.OData.Capabilities.V1 . DeleteRestrictions.
  annotate Genres with {
//         ^^^^^^ reference scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Genres#
    name @title: '{i18n>Genre}';
//  ^^^^ reference scip-cap npm @sap/cds . sap/common/CodeList#name.
//        ^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . Label.
  }
  
  // Lists
  annotate Genres with @(
//         ^^^^^^ reference scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Genres#
//  ⌄ enclosing_range_start scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Genres#`@com.sap.vocabularies.Common.v1.SemanticKey`.
    Common.SemanticKey : [name],
//  ^^^^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . SemanticKey.
//  ^^^^^^^^^^^^^^^^^^ definition scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Genres#`@com.sap.vocabularies.Common.v1.SemanticKey`.
//                     kind Property
//                     display_name @SemanticKey
//                     enclosing_symbol scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Genres#
//                     documentation
//                     > Annotation `@com.sap.vocabularies.Common.v1.SemanticKey`
//                     relationship scip-odata odata com.sap.vocabularies.Common.v1 . SemanticKey. reference
//                        ^^^^ reference scip-cap npm @sap/cds . sap/common/CodeList#name.
//                            ⌃ enclosing_range_end scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Genres#`@com.sap.vocabularies.Common.v1.SemanticKey`.
//  ⌄ enclosing_range_start scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Genres#`@com.sap.vocabularies.UI.v1.SelectionFields`.
    UI.SelectionFields : [name],
//  ^^^^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . SelectionFields.
//  ^^^^^^^^^^^^^^^^^^ definition scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Genres#`@com.sap.vocabularies.UI.v1.SelectionFields`.
//                     kind Property
//                     display_name @SelectionFields
//                     enclosing_symbol scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Genres#
//                     documentation
//                     > Annotation `@com.sap.vocabularies.UI.v1.SelectionFields`
//                     relationship scip-odata odata com.sap.vocabularies.UI.v1 . SelectionFields. reference
//                        ^^^^ reference scip-cap npm @sap/cds . sap/common/CodeList#name.
//                            ⌃ enclosing_range_end scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Genres#`@com.sap.vocabularies.UI.v1.SelectionFields`.
//  ⌄ enclosing_range_start scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Genres#`@com.sap.vocabularies.UI.v1.LineItem`.
    UI.LineItem : [
//  ^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . LineItem.
//  ^^^^^^^^^^^ definition scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Genres#`@com.sap.vocabularies.UI.v1.LineItem`.
//              kind Property
//              display_name @LineItem
//              enclosing_symbol scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Genres#
//              documentation
//              > Annotation `@com.sap.vocabularies.UI.v1.LineItem`
//              relationship scip-odata odata com.sap.vocabularies.UI.v1 . LineItem. reference
     { Value: name, Label: '{i18n>Name}' },
//     ^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . DataField#Value.
//            ^^^^ reference scip-cap npm @sap/cds . sap/common/CodeList#name.
//                  ^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . DataField#Label.
    ],
//  ⌃ enclosing_range_end scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Genres#`@com.sap.vocabularies.UI.v1.LineItem`.
  );
  
  // Details
  annotate Genres with @(UI : {
//         ^^^^^^ reference scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Genres#
//  ⌄ enclosing_range_start scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Genres#`@com.sap.vocabularies.UI.v1.Identification`.
    Identification : [{ Value: name }],
//  ^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . Identification.
//  ^^^^^^^^^^^^^^ definition scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Genres#`@com.sap.vocabularies.UI.v1.Identification`.
//                 kind Property
//                 display_name @Identification
//                 enclosing_symbol scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Genres#
//                 documentation
//                 > Annotation `@com.sap.vocabularies.UI.v1.Identification`
//                 relationship scip-odata odata com.sap.vocabularies.UI.v1 . Identification. reference
//                      ^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . DataField#Value.
//                             ^^^^ reference scip-cap npm @sap/cds . sap/common/CodeList#name.
//                                   ⌃ enclosing_range_end scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Genres#`@com.sap.vocabularies.UI.v1.Identification`.
//  ⌄ enclosing_range_start scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Genres#`@com.sap.vocabularies.UI.v1.HeaderInfo`.
    HeaderInfo     : {
//  ^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . HeaderInfo.
//  ^^^^^^^^^^ definition scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Genres#`@com.sap.vocabularies.UI.v1.HeaderInfo`.
//             kind Property
//             display_name @HeaderInfo
//             enclosing_symbol scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Genres#
//             documentation
//             > Annotation `@com.sap.vocabularies.UI.v1.HeaderInfo`
//             relationship scip-odata odata com.sap.vocabularies.UI.v1 . HeaderInfo. reference
      TypeName       : '{i18n>Genre}',
//    ^^^^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . HeaderInfoType#TypeName.
      TypeNamePlural : '{i18n>Genres}',
//    ^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . HeaderInfoType#TypeNamePlural.
      Title          : { Value: name },
//    ^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . HeaderInfoType#Title.
//                       ^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . DataField#Value.
//                              ^^^^ reference scip-cap npm @sap/cds . sap/common/CodeList#name.
      Description    : { Value: ID }
//    ^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . HeaderInfoType#Description.
//                       ^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . DataField#Value.
//                              ^^ reference scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Genres#ID.
    }
//  ⌃ enclosing_range_end scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Genres#`@com.sap.vocabularies.UI.v1.HeaderInfo`.
  });
  
  
  // Tree Views
  // annotate AdminService.Genres with @hierarchy; // upcomming simplification
  using from './tree-view';
  using from './value-help';
  
