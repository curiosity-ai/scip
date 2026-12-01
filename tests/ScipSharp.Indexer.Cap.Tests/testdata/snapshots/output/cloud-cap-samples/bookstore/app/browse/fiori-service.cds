  using CatalogService from '@capire/bookstore';
//      ^^^^^^^^^^^^^^ reference scip-cap npm @capire/bookshop 1.0.0 CatalogService/
  
  ////////////////////////////////////////////////////////////////////////////
  //
  // Books Object Page
  //
  annotate CatalogService.Books with @(UI : {
//         ^^^^^^^^^^^^^^ reference scip-cap npm @capire/bookshop 1.0.0 CatalogService/
//                        ^^^^^ reference scip-cap npm @capire/bookshop 1.0.0 CatalogService/Books#
//    ⌄ enclosing_range_start scip-cap npm @capire/bookshop 1.0.0 CatalogService/Books#`@com.sap.vocabularies.UI.v1.HeaderInfo`.
      HeaderInfo        : {
//    ^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . HeaderInfo.
//    ^^^^^^^^^^ definition scip-cap npm @capire/bookshop 1.0.0 CatalogService/Books#`@com.sap.vocabularies.UI.v1.HeaderInfo`.
//               kind Property
//               display_name @HeaderInfo
//               enclosing_symbol scip-cap npm @capire/bookshop 1.0.0 CatalogService/Books#
//               documentation
//               > Annotation `@com.sap.vocabularies.UI.v1.HeaderInfo`
//               relationship scip-odata odata CatalogService . Books#`@com.sap.vocabularies.UI.v1.HeaderInfo`. reference
//               relationship scip-odata odata com.sap.vocabularies.UI.v1 . HeaderInfo. reference
          TypeName       : '{i18n>Book}',
//        ^^^^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . HeaderInfoType#TypeName.
//                                ^^^^ reference scip-cap npm @capire/bookstore 1.0.0 i18n:Book.
          TypeNamePlural : '{i18n>Books}',
//        ^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . HeaderInfoType#TypeNamePlural.
//                                ^^^^^ reference scip-cap npm @capire/bookstore 1.0.0 i18n:Books.
          Description    : {Value : author}
//        ^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . HeaderInfoType#Description.
//                          ^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . DataField#Value.
//                                  ^^^^^^ reference scip-cap npm @capire/bookshop 1.0.0 CatalogService/Books#author.
      },
//    ⌃ enclosing_range_end scip-cap npm @capire/bookshop 1.0.0 CatalogService/Books#`@com.sap.vocabularies.UI.v1.HeaderInfo`.
//    ⌄ enclosing_range_start scip-cap npm @capire/bookshop 1.0.0 CatalogService/Books#`@com.sap.vocabularies.UI.v1.HeaderFacets`.
      HeaderFacets      : [{
//    ^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . HeaderFacets.
//    ^^^^^^^^^^^^ definition scip-cap npm @capire/bookshop 1.0.0 CatalogService/Books#`@com.sap.vocabularies.UI.v1.HeaderFacets`.
//                 kind Property
//                 display_name @HeaderFacets
//                 enclosing_symbol scip-cap npm @capire/bookshop 1.0.0 CatalogService/Books#
//                 documentation
//                 > Annotation `@com.sap.vocabularies.UI.v1.HeaderFacets`
//                 relationship scip-odata odata CatalogService . Books#`@com.sap.vocabularies.UI.v1.HeaderFacets`. reference
//                 relationship scip-odata odata com.sap.vocabularies.UI.v1 . HeaderFacets. reference
          $Type  : 'UI.ReferenceFacet',
//                  ^^^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . ReferenceFacet#
          Label  : '{i18n>Description}',
//        ^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . ReferenceFacet#Label.
//                        ^^^^^^^^^^^ reference scip-cap npm @capire/bookstore 1.0.0 i18n:Description.
          Target : '@UI.FieldGroup#Descr'
//        ^^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . ReferenceFacet#Target.
//                  ^^^^^^^^^^^^^^^^^^^^ reference scip-cap npm @capire/bookshop 1.0.0 CatalogService/Books#`@com.sap.vocabularies.UI.v1.FieldGroup#Descr`.
//                   ^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . FieldGroup.
      }, ],
//       ⌃ enclosing_range_end scip-cap npm @capire/bookshop 1.0.0 CatalogService/Books#`@com.sap.vocabularies.UI.v1.HeaderFacets`.
//    ⌄ enclosing_range_start scip-cap npm @capire/bookshop 1.0.0 CatalogService/Books#`@com.sap.vocabularies.UI.v1.Facets`.
      Facets            : [{
//    ^^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . Facets.
//    ^^^^^^ definition scip-cap npm @capire/bookshop 1.0.0 CatalogService/Books#`@com.sap.vocabularies.UI.v1.Facets`.
//           kind Property
//           display_name @Facets
//           enclosing_symbol scip-cap npm @capire/bookshop 1.0.0 CatalogService/Books#
//           documentation
//           > Annotation `@com.sap.vocabularies.UI.v1.Facets`
//           relationship scip-odata odata CatalogService . Books#`@com.sap.vocabularies.UI.v1.Facets`. reference
//           relationship scip-odata odata com.sap.vocabularies.UI.v1 . Facets. reference
          $Type  : 'UI.ReferenceFacet',
//                  ^^^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . ReferenceFacet#
          Label  : '{i18n>Details}',
//        ^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . ReferenceFacet#Label.
          Target : '@UI.FieldGroup#Price'
//        ^^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . ReferenceFacet#Target.
//                  ^^^^^^^^^^^^^^^^^^^^ reference scip-cap npm @capire/bookshop 1.0.0 CatalogService/Books#`@com.sap.vocabularies.UI.v1.FieldGroup#Price`.
//                   ^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . FieldGroup.
      }, ],
//       ⌃ enclosing_range_end scip-cap npm @capire/bookshop 1.0.0 CatalogService/Books#`@com.sap.vocabularies.UI.v1.Facets`.
//    ⌄ enclosing_range_start scip-cap npm @capire/bookshop 1.0.0 CatalogService/Books#`@com.sap.vocabularies.UI.v1.FieldGroup#Descr`.
      FieldGroup #Descr : {Data : [{Value : descr}, ]},
//    ^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . FieldGroup.
//    ^^^^^^^^^^ definition scip-cap npm @capire/bookshop 1.0.0 CatalogService/Books#`@com.sap.vocabularies.UI.v1.FieldGroup#Descr`.
//               kind Property
//               display_name @FieldGroup#Descr
//               enclosing_symbol scip-cap npm @capire/bookshop 1.0.0 CatalogService/Books#
//               documentation
//               > Annotation `@com.sap.vocabularies.UI.v1.FieldGroup#Descr`
//               relationship scip-odata odata CatalogService . Books#`@com.sap.vocabularies.UI.v1.FieldGroup#Descr`. reference
//               relationship scip-odata odata com.sap.vocabularies.UI.v1 . FieldGroup. reference
//                         ^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . FieldGroupType#Data.
//                                  ^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . DataField#Value.
//                                          ^^^^^ reference scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Books#descr.
//                                                   ⌃ enclosing_range_end scip-cap npm @capire/bookshop 1.0.0 CatalogService/Books#`@com.sap.vocabularies.UI.v1.FieldGroup#Descr`.
//    ⌄ enclosing_range_start scip-cap npm @capire/bookshop 1.0.0 CatalogService/Books#`@com.sap.vocabularies.UI.v1.FieldGroup#Price`.
      FieldGroup #Price : {Data : [
//    ^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . FieldGroup.
//    ^^^^^^^^^^ definition scip-cap npm @capire/bookshop 1.0.0 CatalogService/Books#`@com.sap.vocabularies.UI.v1.FieldGroup#Price`.
//               kind Property
//               display_name @FieldGroup#Price
//               enclosing_symbol scip-cap npm @capire/bookshop 1.0.0 CatalogService/Books#
//               documentation
//               > Annotation `@com.sap.vocabularies.UI.v1.FieldGroup#Price`
//               relationship scip-odata odata CatalogService . Books#`@com.sap.vocabularies.UI.v1.FieldGroup#Price`. reference
//               relationship scip-odata odata com.sap.vocabularies.UI.v1 . FieldGroup. reference
//                         ^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . FieldGroupType#Data.
          {Value : price},
//         ^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . DataField#Value.
//                 ^^^^^ reference scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Books#price.
          {
              Value : currency.symbol,
//            ^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . DataField#Value.
//                    ^^^^^^^^ reference scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Books#currency.
//                             ^^^^^^ reference scip-cap npm @sap/cds . sap/common/Currencies#symbol.
              Label : '{i18n>Currency}'
//            ^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . DataField#Label.
//                           ^^^^^^^^ reference scip-cap npm @capire/bookstore 1.0.0 i18n:Currency.
          },
      ]},
//     ⌃ enclosing_range_end scip-cap npm @capire/bookshop 1.0.0 CatalogService/Books#`@com.sap.vocabularies.UI.v1.FieldGroup#Price`.
  });
  
  
  ////////////////////////////////////////////////////////////////////////////
  //
  // Books List Page
  //
  annotate CatalogService.Books with @(UI : {
//         ^^^^^^^^^^^^^^ reference scip-cap npm @capire/bookshop 1.0.0 CatalogService/
//                        ^^^^^ reference scip-cap npm @capire/bookshop 1.0.0 CatalogService/Books#
//    ⌄ enclosing_range_start scip-cap npm @capire/bookshop 1.0.0 CatalogService/Books#`@com.sap.vocabularies.UI.v1.SelectionFields`.
      SelectionFields : [
//    ^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . SelectionFields.
//    ^^^^^^^^^^^^^^^ definition scip-cap npm @capire/bookshop 1.0.0 CatalogService/Books#`@com.sap.vocabularies.UI.v1.SelectionFields`.
//                    kind Property
//                    display_name @SelectionFields
//                    enclosing_symbol scip-cap npm @capire/bookshop 1.0.0 CatalogService/Books#
//                    documentation
//                    > Annotation `@com.sap.vocabularies.UI.v1.SelectionFields`
//                    relationship scip-odata odata CatalogService . Books#`@com.sap.vocabularies.UI.v1.SelectionFields`. reference
//                    relationship scip-odata odata com.sap.vocabularies.UI.v1 . SelectionFields. reference
          ID,
//        ^^ reference scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Books#ID.
          price,
//        ^^^^^ reference scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Books#price.
          currency_code
//        ^^^^^^^^ reference scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Books#currency.
//                 ^^^^ reference scip-cap npm @sap/cds . sap/common/Currencies#code.
      ],
//    ⌃ enclosing_range_end scip-cap npm @capire/bookshop 1.0.0 CatalogService/Books#`@com.sap.vocabularies.UI.v1.SelectionFields`.
//    ⌄ enclosing_range_start scip-cap npm @capire/bookshop 1.0.0 CatalogService/Books#`@com.sap.vocabularies.UI.v1.LineItem`.
      LineItem        : [
//    ^^^^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . LineItem.
//    ^^^^^^^^ definition scip-cap npm @capire/bookshop 1.0.0 CatalogService/Books#`@com.sap.vocabularies.UI.v1.LineItem`.
//             kind Property
//             display_name @LineItem
//             enclosing_symbol scip-cap npm @capire/bookshop 1.0.0 CatalogService/Books#
//             documentation
//             > Annotation `@com.sap.vocabularies.UI.v1.LineItem`
//             relationship scip-odata odata CatalogService . Books#`@com.sap.vocabularies.UI.v1.LineItem`. reference
//             relationship scip-odata odata com.sap.vocabularies.UI.v1 . LineItem. reference
          {
              Value : ID,
//            ^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . DataField#Value.
//                    ^^ reference scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Books#ID.
              Label : '{i18n>Title}'
//            ^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . DataField#Label.
//                           ^^^^^ reference scip-cap npm @capire/bookstore 1.0.0 i18n:Title.
          },
          {
              Value : author,
//            ^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . DataField#Value.
//                    ^^^^^^ reference scip-cap npm @capire/bookshop 1.0.0 CatalogService/Books#author.
              Label : '{i18n>Author}'
//            ^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . DataField#Label.
//                           ^^^^^^ reference scip-cap npm @capire/bookstore 1.0.0 i18n:Author.
          },
          {Value : genre.name},
//         ^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . DataField#Value.
//                 ^^^^^ reference scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Books#genre.
//                       ^^^^ reference scip-cap npm @sap/cds . sap/common/CodeList#name.
          {Value : price},
//         ^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . DataField#Value.
//                 ^^^^^ reference scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Books#price.
          {Value : currency.symbol},
//         ^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . DataField#Value.
//                 ^^^^^^^^ reference scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Books#currency.
//                          ^^^^^^ reference scip-cap npm @sap/cds . sap/common/Currencies#symbol.
      ]
//    ⌃ enclosing_range_end scip-cap npm @capire/bookshop 1.0.0 CatalogService/Books#`@com.sap.vocabularies.UI.v1.LineItem`.
  }, );
  
