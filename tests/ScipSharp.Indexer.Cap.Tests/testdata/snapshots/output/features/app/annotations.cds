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
      HeaderInfo: { TypeName: '{i18n>Book}', Title: { Value: title } },
//                                   ^^^^ reference scip-cap npm @test/features 1.2.3 i18n:Book.
//                                                           ^^^^^ reference scip-cap npm @test/features 1.2.3 test/library/Books#title.
      LineItem: [
        { Value: title, Label: '{i18n>Title}' },
//               ^^^^^ reference scip-cap npm @test/features 1.2.3 test/library/Books#title.
//                                    ^^^^^ reference scip-cap npm @test/features 1.2.3 i18n:Title.
        { Value: authorName },
//               ^^^^^^^^^^ reference scip-cap npm @test/features 1.2.3 CatalogService/Books#authorName.
        { Value: author_ID },
//               ^^^^^^ reference scip-cap npm @test/features 1.2.3 test/library/Books#author.
//                      ^^ reference scip-cap npm @sap/cds . cuid#ID.
        { Value: genre.name },
//               ^^^^^ reference scip-cap npm @test/features 1.2.3 CatalogService/Books#genre.
//                     ^^^^ reference scip-cap npm @sap/cds . sap/common/CodeList#name.
      ],
      SelectionFields: [ title, currency_code ],
//                       ^^^^^ reference scip-cap npm @test/features 1.2.3 test/library/Books#title.
//                              ^^^^^^^^ reference scip-cap npm @test/features 1.2.3 test/library/Books#currency.
//                                       ^^^^ reference scip-cap npm @sap/cds . sap/common/Currencies#code.
    },
    Common.SideEffects: { SourceProperties: [stock], TargetEntities: [pages] }
//                                           ^^^^^ reference scip-cap npm @test/features 1.2.3 test/library/Books#stock.
//                                                                    ^^^^^ reference scip-cap npm @test/features 1.2.3 test/library/Books#pages.
  ) {
    title  @Common.Label: '{i18n>Title}';
//  ^^^^^ reference scip-cap npm @test/features 1.2.3 test/library/Books#title.
//                               ^^^^^ reference scip-cap npm @test/features 1.2.3 i18n:Title.
    author @Common.Text: { $value: author.name, ![@UI.TextArrangement]: #TextOnly };
//  ^^^^^^ reference scip-cap npm @test/features 1.2.3 test/library/Books#author.
//                                 ^^^^^^ reference scip-cap npm @test/features 1.2.3 test/library/Books#author.
//                                        ^^^^ reference scip-cap npm @test/features 1.2.3 test/library/Authors#name.
    dimensions {
//  ^^^^^^^^^^ reference scip-cap npm @test/features 1.2.3 test/library/Measured#dimensions.
      height @Measures.Unit: dimensions.unit;
//    ^^^^^^ reference scip-cap npm @test/features 1.2.3 test/library/Dimensions#height.
//                           ^^^^^^^^^^ reference scip-cap npm @test/features 1.2.3 test/library/Measured#dimensions.
//                                      ^^^^ reference scip-cap npm @test/features 1.2.3 test/library/Dimensions#unit.
    }
  } actions {
    addToCart @(Core.OperationAvailable: ($self.stock > 0)) (quantity @title: '{i18n>Quantity}');
//  ^^^^^^^^^ reference scip-cap npm @test/features 1.2.3 CatalogService/Books#addToCart().
//                                              ^^^^^ reference scip-cap npm @test/features 1.2.3 test/library/Books#stock.
//                                                           ^^^^^^^^ reference scip-cap npm @test/features 1.2.3 CatalogService/Books#addToCart().(quantity)
//                                                                                   ^^^^^^^^ reference scip-cap npm @test/features 1.2.3 i18n:Quantity.
  };
  
  annotate CatalogService.Books.texts with {
//         ^^^^^^^^^^^^^^ reference scip-cap npm @test/features 1.2.3 CatalogService/
//                        ^^^^^ reference scip-cap npm @test/features 1.2.3 CatalogService/Books#
//                              ^^^^^ reference scip-cap npm @test/features 1.2.3 test/library/Books#texts.
    locale @title: 'Language';
//  ^^^^^^ reference scip-cap npm @test/features 1.2.3 test/library/Books#texts#locale.
  };
  
  annotate Books:price with @Measures.ISOCurrency: currency_code;
//         ^^^^^ reference scip-cap npm @test/features 1.2.3 test/library/Books#
//               ^^^^^ reference scip-cap npm @test/features 1.2.3 test/library/Books#price.
//                                                 ^^^^^^^^ reference scip-cap npm @test/features 1.2.3 test/library/Books#currency.
//                                                          ^^^^ reference scip-cap npm @sap/cds . sap/common/Currencies#code.
  
  annotate CatalogService.Books.chapters with @UI.LineItem: [{ Value: title }, { Value: up_.title }];
//         ^^^^^^^^^^^^^^ reference scip-cap npm @test/features 1.2.3 CatalogService/
//                        ^^^^^ reference scip-cap npm @test/features 1.2.3 CatalogService/Books#
//                              ^^^^^^^^ reference scip-cap npm @test/features 1.2.3 test/library/Books#chapters.
//                                                                    ^^^^^ reference scip-cap npm @test/features 1.2.3 test/library/Books#chapters.title.
//                                                                                      ^^^ reference scip-cap npm @test/features 1.2.3 test/library/Books#chapters.up_.
//                                                                                          ^^^^^ reference scip-cap npm @test/features 1.2.3 test/library/Books#title.
  
