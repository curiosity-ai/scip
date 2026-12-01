  using { CatalogService } from '../srv/catalog-service';
//        ^^^^^^^^^^^^^^ reference scip-cap npm @test/features 1.2.3 CatalogService/
  using { test.library.Books } from '../db/schema';
//        ^^^^ reference scip-cap npm @test/features 1.2.3 test/
//             ^^^^^^^ reference scip-cap npm @test/features 1.2.3 test/library/
//                     ^^^^^ reference scip-cap npm @test/features 1.2.3 test/library/Books#
  
  annotate CatalogService.Books with @(
//         ^^^^^^^^^^^^^^ reference scip-cap npm @test/features 1.2.3 CatalogService/
//                        ^^^^^ reference scip-cap npm @test/features 1.2.3 CatalogService/Books#
    UI: {
//    ⌄ enclosing_range_start scip-cap npm @test/features 1.2.3 CatalogService/Books#`@com.sap.vocabularies.UI.v1.HeaderInfo`.
      HeaderInfo: { TypeName: '{i18n>Book}', Title: { Value: title } },
//    ^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . HeaderInfo.
//    ^^^^^^^^^^ definition scip-cap npm @test/features 1.2.3 CatalogService/Books#`@com.sap.vocabularies.UI.v1.HeaderInfo`.
//               kind Property
//               display_name @HeaderInfo
//               enclosing_symbol scip-cap npm @test/features 1.2.3 CatalogService/Books#
//               documentation
//               > Annotation `@com.sap.vocabularies.UI.v1.HeaderInfo`
//               relationship scip-odata odata CatalogService . Books#`@com.sap.vocabularies.UI.v1.HeaderInfo`. reference
//               relationship scip-odata odata com.sap.vocabularies.UI.v1 . HeaderInfo. reference
//                  ^^^^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . HeaderInfoType#TypeName.
//                                   ^^^^ reference scip-cap npm @test/features 1.2.3 i18n:Book.
//                                           ^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . HeaderInfoType#Title.
//                                                    ^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . DataField#Value.
//                                                           ^^^^^ reference scip-cap npm @test/features 1.2.3 test/library/Books#title.
//                                                                   ⌃ enclosing_range_end scip-cap npm @test/features 1.2.3 CatalogService/Books#`@com.sap.vocabularies.UI.v1.HeaderInfo`.
//    ⌄ enclosing_range_start scip-cap npm @test/features 1.2.3 CatalogService/Books#`@com.sap.vocabularies.UI.v1.LineItem`.
      LineItem: [
//    ^^^^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . LineItem.
//    ^^^^^^^^ definition scip-cap npm @test/features 1.2.3 CatalogService/Books#`@com.sap.vocabularies.UI.v1.LineItem`.
//             kind Property
//             display_name @LineItem
//             enclosing_symbol scip-cap npm @test/features 1.2.3 CatalogService/Books#
//             documentation
//             > Annotation `@com.sap.vocabularies.UI.v1.LineItem`
//             relationship scip-odata odata CatalogService . Books#`@com.sap.vocabularies.UI.v1.LineItem`. reference
//             relationship scip-odata odata com.sap.vocabularies.UI.v1 . LineItem. reference
        { Value: title, Label: '{i18n>Title}' },
//        ^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . DataField#Value.
//               ^^^^^ reference scip-cap npm @test/features 1.2.3 test/library/Books#title.
//                      ^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . DataField#Label.
//                                    ^^^^^ reference scip-cap npm @test/features 1.2.3 i18n:Title.
        { Value: authorName },
//        ^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . DataField#Value.
//               ^^^^^^^^^^ reference scip-cap npm @test/features 1.2.3 CatalogService/Books#authorName.
        { Value: author_ID },
//        ^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . DataField#Value.
//               ^^^^^^ reference scip-cap npm @test/features 1.2.3 test/library/Books#author.
//                      ^^ reference scip-cap npm @sap/cds . cuid#ID.
        { Value: genre.name },
//        ^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . DataField#Value.
//               ^^^^^ reference scip-cap npm @test/features 1.2.3 CatalogService/Books#genre.
//                     ^^^^ reference scip-cap npm @sap/cds . sap/common/CodeList#name.
      ],
//    ⌃ enclosing_range_end scip-cap npm @test/features 1.2.3 CatalogService/Books#`@com.sap.vocabularies.UI.v1.LineItem`.
//    ⌄ enclosing_range_start scip-cap npm @test/features 1.2.3 CatalogService/Books#`@com.sap.vocabularies.UI.v1.SelectionFields`.
      SelectionFields: [ title, currency_code ],
//    ^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . SelectionFields.
//    ^^^^^^^^^^^^^^^ definition scip-cap npm @test/features 1.2.3 CatalogService/Books#`@com.sap.vocabularies.UI.v1.SelectionFields`.
//                    kind Property
//                    display_name @SelectionFields
//                    enclosing_symbol scip-cap npm @test/features 1.2.3 CatalogService/Books#
//                    documentation
//                    > Annotation `@com.sap.vocabularies.UI.v1.SelectionFields`
//                    relationship scip-odata odata CatalogService . Books#`@com.sap.vocabularies.UI.v1.SelectionFields`. reference
//                    relationship scip-odata odata com.sap.vocabularies.UI.v1 . SelectionFields. reference
//                       ^^^^^ reference scip-cap npm @test/features 1.2.3 test/library/Books#title.
//                              ^^^^^^^^ reference scip-cap npm @test/features 1.2.3 test/library/Books#currency.
//                                       ^^^^ reference scip-cap npm @sap/cds . sap/common/Currencies#code.
//                                            ⌃ enclosing_range_end scip-cap npm @test/features 1.2.3 CatalogService/Books#`@com.sap.vocabularies.UI.v1.SelectionFields`.
    },
//  ⌄ enclosing_range_start scip-cap npm @test/features 1.2.3 CatalogService/Books#`@com.sap.vocabularies.Common.v1.SideEffects`.
    Common.SideEffects: { SourceProperties: [stock], TargetEntities: [pages] }
//  ^^^^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . SideEffects.
//  ^^^^^^^^^^^^^^^^^^ definition scip-cap npm @test/features 1.2.3 CatalogService/Books#`@com.sap.vocabularies.Common.v1.SideEffects`.
//                     kind Property
//                     display_name @SideEffects
//                     enclosing_symbol scip-cap npm @test/features 1.2.3 CatalogService/Books#
//                     documentation
//                     > Annotation `@com.sap.vocabularies.Common.v1.SideEffects`
//                     relationship scip-odata odata CatalogService . Books#`@com.sap.vocabularies.Common.v1.SideEffects`. reference
//                     relationship scip-odata odata com.sap.vocabularies.Common.v1 . SideEffects. reference
//                        ^^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . SideEffectsType#SourceProperties.
//                                           ^^^^^ reference scip-cap npm @test/features 1.2.3 test/library/Books#stock.
//                                                   ^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . SideEffectsType#TargetEntities.
//                                                                    ^^^^^ reference scip-cap npm @test/features 1.2.3 test/library/Books#pages.
//                                                                           ⌃ enclosing_range_end scip-cap npm @test/features 1.2.3 CatalogService/Books#`@com.sap.vocabularies.Common.v1.SideEffects`.
  ) {
//         ⌄ enclosing_range_start scip-cap npm @test/features 1.2.3 test/library/Books#title.`@com.sap.vocabularies.Common.v1.Label`.
    title  @Common.Label: '{i18n>Title}';
//  ^^^^^ reference scip-cap npm @test/features 1.2.3 test/library/Books#title.
//          ^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . Label.
//          ^^^^^^^^^^^^ definition scip-cap npm @test/features 1.2.3 test/library/Books#title.`@com.sap.vocabularies.Common.v1.Label`.
//                       kind Property
//                       display_name @Label
//                       enclosing_symbol scip-cap npm @test/features 1.2.3 test/library/Books#title.
//                       documentation
//                       > Annotation `@com.sap.vocabularies.Common.v1.Label`
//                       relationship scip-odata odata com.sap.vocabularies.Common.v1 . Label. reference
//                               ^^^^^ reference scip-cap npm @test/features 1.2.3 i18n:Title.
//                                     ⌃ enclosing_range_end scip-cap npm @test/features 1.2.3 test/library/Books#title.`@com.sap.vocabularies.Common.v1.Label`.
//         ⌄ enclosing_range_start scip-cap npm @test/features 1.2.3 test/library/Books#author.`@com.sap.vocabularies.Common.v1.Text`.
    author @Common.Text: { $value: author.name, ![@UI.TextArrangement]: #TextOnly };
//  ^^^^^^ reference scip-cap npm @test/features 1.2.3 test/library/Books#author.
//          ^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . Text.
//          ^^^^^^^^^^^ definition scip-cap npm @test/features 1.2.3 test/library/Books#author.`@com.sap.vocabularies.Common.v1.Text`.
//                      kind Property
//                      display_name @Text
//                      enclosing_symbol scip-cap npm @test/features 1.2.3 test/library/Books#author.
//                      documentation
//                      > Annotation `@com.sap.vocabularies.Common.v1.Text`
//                      relationship scip-odata odata com.sap.vocabularies.Common.v1 . Text. reference
//                                 ^^^^^^ reference scip-cap npm @test/features 1.2.3 test/library/Books#author.
//                                        ^^^^ reference scip-cap npm @test/features 1.2.3 test/library/Authors#name.
//                                                 ^^^^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . TextArrangement.
//                                                                       ^^^^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . TextArrangementType#TextOnly.
//                                                                                ⌃ enclosing_range_end scip-cap npm @test/features 1.2.3 test/library/Books#author.`@com.sap.vocabularies.Common.v1.Text`.
    dimensions {
//  ^^^^^^^^^^ reference scip-cap npm @test/features 1.2.3 test/library/Measured#dimensions.
//           ⌄ enclosing_range_start scip-cap npm @test/features 1.2.3 test/library/Dimensions#height.`@Org.OData.Measures.V1.Unit`.
      height @Measures.Unit: dimensions.unit;
//    ^^^^^^ reference scip-cap npm @test/features 1.2.3 test/library/Dimensions#height.
//            ^^^^^^^^^^^^^ reference scip-odata odata Org.OData.Measures.V1 . Unit.
//            ^^^^^^^^^^^^^ definition scip-cap npm @test/features 1.2.3 test/library/Dimensions#height.`@Org.OData.Measures.V1.Unit`.
//                          kind Property
//                          display_name @Unit
//                          enclosing_symbol scip-cap npm @test/features 1.2.3 test/library/Dimensions#height.
//                          documentation
//                          > Annotation `@Org.OData.Measures.V1.Unit`
//                          relationship scip-odata odata Org.OData.Measures.V1 . Unit. reference
//                           ^^^^^^^^^^ reference scip-cap npm @test/features 1.2.3 test/library/Measured#dimensions.
//                                      ^^^^ reference scip-cap npm @test/features 1.2.3 test/library/Dimensions#unit.
//                                         ⌃ enclosing_range_end scip-cap npm @test/features 1.2.3 test/library/Dimensions#height.`@Org.OData.Measures.V1.Unit`.
    }
  } actions {
//              ⌄ enclosing_range_start scip-cap npm @test/features 1.2.3 CatalogService/Books#addToCart().`@Org.OData.Core.V1.OperationAvailable`.
    addToCart @(Core.OperationAvailable: ($self.stock > 0)) (quantity @title: '{i18n>Quantity}');
//  ^^^^^^^^^ reference scip-cap npm @test/features 1.2.3 CatalogService/Books#addToCart().
//              ^^^^^^^^^^^^^^^^^^^^^^^ reference scip-odata odata Org.OData.Core.V1 . OperationAvailable.
//              ^^^^^^^^^^^^^^^^^^^^^^^ definition scip-cap npm @test/features 1.2.3 CatalogService/Books#addToCart().`@Org.OData.Core.V1.OperationAvailable`.
//                                      kind Property
//                                      display_name @OperationAvailable
//                                      enclosing_symbol scip-cap npm @test/features 1.2.3 CatalogService/Books#addToCart().
//                                      documentation
//                                      > Annotation `@Org.OData.Core.V1.OperationAvailable`
//                                      relationship scip-odata odata CatalogService . addToCart().`@Org.OData.Core.V1.OperationAvailable`. reference
//                                      relationship scip-odata odata Org.OData.Core.V1 . OperationAvailable. reference
//                                              ^^^^^ reference scip-cap npm @test/features 1.2.3 test/library/Books#stock.
//                                                           ^^^^^^^^ reference scip-cap npm @test/features 1.2.3 CatalogService/Books#addToCart().(quantity)
//                                                                     ^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . Label.
//                                                                                   ^^^^^^^^ reference scip-cap npm @test/features 1.2.3 i18n:Quantity.
//                                                       ⌃ enclosing_range_end scip-cap npm @test/features 1.2.3 CatalogService/Books#addToCart().`@Org.OData.Core.V1.OperationAvailable`.
  };
  
  annotate CatalogService.Books.texts with {
//         ^^^^^^^^^^^^^^ reference scip-cap npm @test/features 1.2.3 CatalogService/
//                        ^^^^^ reference scip-cap npm @test/features 1.2.3 CatalogService/Books#
//                              ^^^^^ reference scip-cap npm @test/features 1.2.3 test/library/Books#texts.
    locale @title: 'Language';
//  ^^^^^^ reference scip-cap npm @test/features 1.2.3 test/library/Books#texts#locale.
//          ^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . Label.
  };
  
//                          ⌄ enclosing_range_start scip-cap npm @test/features 1.2.3 test/library/Books#price.`@Org.OData.Measures.V1.ISOCurrency`.
  annotate Books:price with @Measures.ISOCurrency: currency_code;
//         ^^^^^ reference scip-cap npm @test/features 1.2.3 test/library/Books#
//               ^^^^^ reference scip-cap npm @test/features 1.2.3 test/library/Books#price.
//                           ^^^^^^^^^^^^^^^^^^^^ reference scip-odata odata Org.OData.Measures.V1 . ISOCurrency.
//                           ^^^^^^^^^^^^^^^^^^^^ definition scip-cap npm @test/features 1.2.3 test/library/Books#price.`@Org.OData.Measures.V1.ISOCurrency`.
//                                                kind Property
//                                                display_name @ISOCurrency
//                                                enclosing_symbol scip-cap npm @test/features 1.2.3 test/library/Books#price.
//                                                documentation
//                                                > Annotation `@Org.OData.Measures.V1.ISOCurrency`
//                                                relationship scip-odata odata Org.OData.Measures.V1 . ISOCurrency. reference
//                                                 ^^^^^^^^ reference scip-cap npm @test/features 1.2.3 test/library/Books#currency.
//                                                          ^^^^ reference scip-cap npm @sap/cds . sap/common/Currencies#code.
//                                                             ⌃ enclosing_range_end scip-cap npm @test/features 1.2.3 test/library/Books#price.`@Org.OData.Measures.V1.ISOCurrency`.
  
//                                            ⌄ enclosing_range_start scip-cap npm @test/features 1.2.3 test/library/Books#chapters.`@com.sap.vocabularies.UI.v1.LineItem`.
  annotate CatalogService.Books.chapters with @UI.LineItem: [{ Value: title }, { Value: up_.title }];
//         ^^^^^^^^^^^^^^ reference scip-cap npm @test/features 1.2.3 CatalogService/
//                        ^^^^^ reference scip-cap npm @test/features 1.2.3 CatalogService/Books#
//                              ^^^^^^^^ reference scip-cap npm @test/features 1.2.3 test/library/Books#chapters.
//                                             ^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . LineItem.
//                                             ^^^^^^^^^^^ definition scip-cap npm @test/features 1.2.3 test/library/Books#chapters.`@com.sap.vocabularies.UI.v1.LineItem`.
//                                                         kind Property
//                                                         display_name @LineItem
//                                                         enclosing_symbol scip-cap npm @test/features 1.2.3 test/library/Books#chapters.
//                                                         documentation
//                                                         > Annotation `@com.sap.vocabularies.UI.v1.LineItem`
//                                                         relationship scip-odata odata com.sap.vocabularies.UI.v1 . LineItem. reference
//                                                             ^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . DataField#Value.
//                                                                    ^^^^^ reference scip-cap npm @test/features 1.2.3 test/library/Books#chapters.title.
//                                                                               ^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . DataField#Value.
//                                                                                      ^^^ reference scip-cap npm @test/features 1.2.3 test/library/Books#chapters.up_.
//                                                                                          ^^^^^ reference scip-cap npm @test/features 1.2.3 test/library/Books#title.
//                                                                                                 ⌃ enclosing_range_end scip-cap npm @test/features 1.2.3 test/library/Books#chapters.`@com.sap.vocabularies.UI.v1.LineItem`.
  
