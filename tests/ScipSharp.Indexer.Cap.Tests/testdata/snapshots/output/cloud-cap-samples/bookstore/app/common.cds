  /*
   Common Annotations shared by all apps
  */
  
  using { sap.capire.bookshop as my } from '@capire/bookstore';
//        ^^^ reference scip-cap npm @capire/bookstore 1.0.0 sap/
//            ^^^^^^ reference scip-cap npm @capire/bookstore 1.0.0 sap/capire/
//                   ^^^^^^^^ reference scip-cap npm @capire/bookstore 1.0.0 sap/capire/bookshop/
//                               ^^ reference scip-cap npm @capire/bookstore 1.0.0 sap/capire/bookshop/
  using { sap.common } from '@capire/common';
//        ^^^ reference scip-cap npm @sap/cds . sap/
//            ^^^^^^ reference scip-cap npm @sap/cds . sap/common/
  
  ////////////////////////////////////////////////////////////////////////////
  //
  // Books Lists
  //
  annotate my.Books with @(
//         ^^ reference scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/
//            ^^^^^ reference scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Books#
//  ⌄ enclosing_range_start scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Books#`@com.sap.vocabularies.Common.v1.SemanticKey`.
    Common.SemanticKey : [ID],
//  ^^^^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . SemanticKey.
//  ^^^^^^^^^^^^^^^^^^ definition scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Books#`@com.sap.vocabularies.Common.v1.SemanticKey`.
//                     kind Property
//                     display_name @SemanticKey
//                     enclosing_symbol scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Books#
//                     documentation
//                     > Annotation `@com.sap.vocabularies.Common.v1.SemanticKey`
//                     relationship scip-odata odata com.sap.vocabularies.Common.v1 . SemanticKey. reference
//                        ^^ reference scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Books#ID.
//                          ⌃ enclosing_range_end scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Books#`@com.sap.vocabularies.Common.v1.SemanticKey`.
    UI                 : {
//    ⌄ enclosing_range_start scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Books#`@com.sap.vocabularies.UI.v1.Identification`.
      Identification  : [{ Value: title }],
//    ^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . Identification.
//    ^^^^^^^^^^^^^^ definition scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Books#`@com.sap.vocabularies.UI.v1.Identification`.
//                   kind Property
//                   display_name @Identification
//                   enclosing_symbol scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Books#
//                   documentation
//                   > Annotation `@com.sap.vocabularies.UI.v1.Identification`
//                   relationship scip-odata odata com.sap.vocabularies.UI.v1 . Identification. reference
//                         ^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . DataField#Value.
//                                ^^^^^ reference scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Books#title.
//                                       ⌃ enclosing_range_end scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Books#`@com.sap.vocabularies.UI.v1.Identification`.
//    ⌄ enclosing_range_start scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Books#`@com.sap.vocabularies.UI.v1.SelectionFields`.
      SelectionFields : [
//    ^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . SelectionFields.
//    ^^^^^^^^^^^^^^^ definition scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Books#`@com.sap.vocabularies.UI.v1.SelectionFields`.
//                    kind Property
//                    display_name @SelectionFields
//                    enclosing_symbol scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Books#
//                    documentation
//                    > Annotation `@com.sap.vocabularies.UI.v1.SelectionFields`
//                    relationship scip-odata odata com.sap.vocabularies.UI.v1 . SelectionFields. reference
        ID,
//      ^^ reference scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Books#ID.
        author_ID,
//      ^^^^^^ reference scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Books#author.
//             ^^ reference scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Authors#ID.
        price,
//      ^^^^^ reference scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Books#price.
        currency_code
//      ^^^^^^^^ reference scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Books#currency.
//               ^^^^ reference scip-cap npm @sap/cds . sap/common/Currencies#code.
      ],
//    ⌃ enclosing_range_end scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Books#`@com.sap.vocabularies.UI.v1.SelectionFields`.
//    ⌄ enclosing_range_start scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Books#`@com.sap.vocabularies.UI.v1.LineItem`.
      LineItem        : [
//    ^^^^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . LineItem.
//    ^^^^^^^^ definition scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Books#`@com.sap.vocabularies.UI.v1.LineItem`.
//             kind Property
//             display_name @LineItem
//             enclosing_symbol scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Books#
//             documentation
//             > Annotation `@com.sap.vocabularies.UI.v1.LineItem`
//             relationship scip-odata odata com.sap.vocabularies.UI.v1 . LineItem. reference
        { Value: ID, Label: '{i18n>Title}' },
//        ^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . DataField#Value.
//               ^^ reference scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Books#ID.
//                   ^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . DataField#Label.
//                                 ^^^^^ reference scip-cap npm @capire/bookstore 1.0.0 i18n:Title.
        { Value: author.ID, Label: '{i18n>Author}' },
//        ^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . DataField#Value.
//               ^^^^^^ reference scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Books#author.
//                      ^^ reference scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Authors#ID.
//                          ^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . DataField#Label.
//                                        ^^^^^^ reference scip-cap npm @capire/bookstore 1.0.0 i18n:Author.
        { Value: genre.name },
//        ^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . DataField#Value.
//               ^^^^^ reference scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Books#genre.
//                     ^^^^ reference scip-cap npm @sap/cds . sap/common/CodeList#name.
        { Value: stock },
//        ^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . DataField#Value.
//               ^^^^^ reference scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Books#stock.
        { Value: price },
//        ^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . DataField#Value.
//               ^^^^^ reference scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Books#price.
        { Value: currency.symbol },
//        ^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . DataField#Value.
//               ^^^^^^^^ reference scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Books#currency.
//                        ^^^^^^ reference scip-cap npm @sap/cds . sap/common/Currencies#symbol.
      ]
//    ⌃ enclosing_range_end scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Books#`@com.sap.vocabularies.UI.v1.LineItem`.
    }
  ) {
    ID  @Common: {
//  ^^ reference scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Books#ID.
//    ⌄ enclosing_range_start scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Books#ID.`@com.sap.vocabularies.Common.v1.SemanticObject`.
      SemanticObject : 'Books',
//    ^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . SemanticObject.
//    ^^^^^^^^^^^^^^ definition scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Books#ID.`@com.sap.vocabularies.Common.v1.SemanticObject`.
//                   kind Property
//                   display_name @SemanticObject
//                   enclosing_symbol scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Books#ID.
//                   documentation
//                   > Annotation `@com.sap.vocabularies.Common.v1.SemanticObject`
//                   relationship scip-odata odata com.sap.vocabularies.Common.v1 . SemanticObject. reference
//                           ⌃ enclosing_range_end scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Books#ID.`@com.sap.vocabularies.Common.v1.SemanticObject`.
//    ⌄ enclosing_range_start scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Books#ID.`@com.sap.vocabularies.Common.v1.Text`.
      Text: title,
//    ^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . Text.
//    ^^^^ definition scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Books#ID.`@com.sap.vocabularies.Common.v1.Text`.
//         kind Property
//         display_name @Text
//         enclosing_symbol scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Books#ID.
//         documentation
//         > Annotation `@com.sap.vocabularies.Common.v1.Text`
//         relationship scip-odata odata com.sap.vocabularies.Common.v1 . Text. reference
//          ^^^^^ reference scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Books#title.
//              ⌃ enclosing_range_end scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Books#ID.`@com.sap.vocabularies.Common.v1.Text`.
      TextArrangement : #TextOnly
    };
    author @ValueList.entity      : 'Authors';
//  ^^^^^^ reference scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Books#author.
  };
  
  annotate common.Currencies with {
//         ^^^^^^ reference scip-cap npm @sap/cds . sap/common/
//                ^^^^^^^^^^ reference scip-cap npm @sap/cds . sap/common/Currencies#
//         ⌄ enclosing_range_start scip-cap npm @sap/cds . sap/common/Currencies#symbol.`@com.sap.vocabularies.Common.v1.Label`.
    symbol @Common.Label : '{i18n>Currency}';
//  ^^^^^^ reference scip-cap npm @sap/cds . sap/common/Currencies#symbol.
//          ^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . Label.
//          ^^^^^^^^^^^^ definition scip-cap npm @sap/cds . sap/common/Currencies#symbol.`@com.sap.vocabularies.Common.v1.Label`.
//                       kind Property
//                       display_name @Label
//                       enclosing_symbol scip-cap npm @sap/cds . sap/common/Currencies#symbol.
//                       documentation
//                       > Annotation `@com.sap.vocabularies.Common.v1.Label`
//                       relationship scip-odata odata com.sap.vocabularies.Common.v1 . Label. reference
//                                ^^^^^^^^ reference scip-cap npm @capire/bookstore 1.0.0 i18n:Currency.
//                                         ⌃ enclosing_range_end scip-cap npm @sap/cds . sap/common/Currencies#symbol.`@com.sap.vocabularies.Common.v1.Label`.
  }
  
  ////////////////////////////////////////////////////////////////////////////
  //
  // Books Details
  //
//                               ⌄ enclosing_range_start scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Books#`@com.sap.vocabularies.UI.v1.HeaderInfo`.
  annotate my.Books with @(UI : {HeaderInfo : {
//         ^^ reference scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/
//            ^^^^^ reference scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Books#
//                               ^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . HeaderInfo.
//                               ^^^^^^^^^^ definition scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Books#`@com.sap.vocabularies.UI.v1.HeaderInfo`.
//                                          kind Property
//                                          display_name @HeaderInfo
//                                          enclosing_symbol scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Books#
//                                          documentation
//                                          > Annotation `@com.sap.vocabularies.UI.v1.HeaderInfo`
//                                          relationship scip-odata odata com.sap.vocabularies.UI.v1 . HeaderInfo. reference
    TypeName       : '{i18n>Book}',
//  ^^^^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . HeaderInfoType#TypeName.
//                          ^^^^ reference scip-cap npm @capire/bookstore 1.0.0 i18n:Book.
    TypeNamePlural : '{i18n>Books}',
//  ^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . HeaderInfoType#TypeNamePlural.
//                          ^^^^^ reference scip-cap npm @capire/bookstore 1.0.0 i18n:Books.
    Title          : { Value: title },
//  ^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . HeaderInfoType#Title.
//                     ^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . DataField#Value.
//                            ^^^^^ reference scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Books#title.
    Description    : { Value: author.name }
//  ^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . HeaderInfoType#Description.
//                     ^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . DataField#Value.
//                            ^^^^^^ reference scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Books#author.
//                                   ^^^^ reference scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Authors#name.
  }, });
//⌃ enclosing_range_end scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Books#`@com.sap.vocabularies.UI.v1.HeaderInfo`.
  
  
  ////////////////////////////////////////////////////////////////////////////
  //
  // Books Elements
  //
  annotate my.Books with {
//         ^^ reference scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/
//            ^^^^^ reference scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Books#
    ID     @title: '{i18n>ID}';
//  ^^ reference scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Books#ID.
//          ^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . Label.
    title  @title: '{i18n>Title}';
//  ^^^^^ reference scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Books#title.
//          ^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . Label.
//                        ^^^^^ reference scip-cap npm @capire/bookstore 1.0.0 i18n:Title.
//                                             ⌄ enclosing_range_start scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Books#genre.`@com.sap.vocabularies.Common.v1.Text`.
    genre  @title: '{i18n>Genre}'   @Common: { Text: genre.name, TextArrangement: #TextOnly };
//  ^^^^^ reference scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Books#genre.
//          ^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . Label.
//                                             ^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . Text.
//                                             ^^^^ definition scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Books#genre.`@com.sap.vocabularies.Common.v1.Text`.
//                                                  kind Property
//                                                  display_name @Text
//                                                  enclosing_symbol scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Books#genre.
//                                                  documentation
//                                                  > Annotation `@com.sap.vocabularies.Common.v1.Text`
//                                                  relationship scip-odata odata com.sap.vocabularies.Common.v1 . Text. reference
//                                                   ^^^^^ reference scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Books#genre.
//                                                         ^^^^ reference scip-cap npm @sap/cds . sap/common/CodeList#name.
//                                                            ⌃ enclosing_range_end scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Books#genre.`@com.sap.vocabularies.Common.v1.Text`.
//                                             ⌄ enclosing_range_start scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Books#author.`@com.sap.vocabularies.Common.v1.Text`.
    author @title: '{i18n>Author}'  @Common: { Text: author.name, TextArrangement: #TextOnly };
//  ^^^^^^ reference scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Books#author.
//          ^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . Label.
//                        ^^^^^^ reference scip-cap npm @capire/bookstore 1.0.0 i18n:Author.
//                                             ^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . Text.
//                                             ^^^^ definition scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Books#author.`@com.sap.vocabularies.Common.v1.Text`.
//                                                  kind Property
//                                                  display_name @Text
//                                                  enclosing_symbol scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Books#author.
//                                                  documentation
//                                                  > Annotation `@com.sap.vocabularies.Common.v1.Text`
//                                                  relationship scip-odata odata com.sap.vocabularies.Common.v1 . Text. reference
//                                                   ^^^^^^ reference scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Books#author.
//                                                          ^^^^ reference scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Authors#name.
//                                                             ⌃ enclosing_range_end scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Books#author.`@com.sap.vocabularies.Common.v1.Text`.
//                                  ⌄ enclosing_range_start scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Books#price.`@Org.OData.Measures.V1.ISOCurrency`.
    price  @title: '{i18n>Price}'   @Measures.ISOCurrency : currency_code;
//  ^^^^^ reference scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Books#price.
//          ^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . Label.
//                        ^^^^^ reference scip-cap npm @capire/bookstore 1.0.0 i18n:Price.
//                                   ^^^^^^^^^^^^^^^^^^^^ reference scip-odata odata Org.OData.Measures.V1 . ISOCurrency.
//                                   ^^^^^^^^^^^^^^^^^^^^ definition scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Books#price.`@Org.OData.Measures.V1.ISOCurrency`.
//                                                        kind Property
//                                                        display_name @ISOCurrency
//                                                        enclosing_symbol scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Books#price.
//                                                        documentation
//                                                        > Annotation `@Org.OData.Measures.V1.ISOCurrency`
//                                                        relationship scip-odata odata Org.OData.Measures.V1 . ISOCurrency. reference
//                                                          ^^^^^^^^ reference scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Books#currency.
//                                                                   ^^^^ reference scip-cap npm @sap/cds . sap/common/Currencies#code.
//                                                                      ⌃ enclosing_range_end scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Books#price.`@Org.OData.Measures.V1.ISOCurrency`.
    stock  @title: '{i18n>Stock}';
//  ^^^^^ reference scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Books#stock.
//          ^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . Label.
//                        ^^^^^ reference scip-cap npm @capire/bookstore 1.0.0 i18n:Stock.
//                                       ⌄ enclosing_range_start scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Books#descr.`@com.sap.vocabularies.UI.v1.MultiLineText`.
    descr  @title: '{i18n>Description}'  @UI.MultiLineText;
//  ^^^^^ reference scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Books#descr.
//          ^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . Label.
//                        ^^^^^^^^^^^ reference scip-cap npm @capire/bookstore 1.0.0 i18n:Description.
//                                        ^^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . MultiLineText.
//                                        ^^^^^^^^^^^^^^^^ definition scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Books#descr.`@com.sap.vocabularies.UI.v1.MultiLineText`.
//                                                         kind Property
//                                                         display_name @MultiLineText
//                                                         enclosing_symbol scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Books#descr.
//                                                         documentation
//                                                         > Annotation `@com.sap.vocabularies.UI.v1.MultiLineText`
//                                                         relationship scip-odata odata com.sap.vocabularies.UI.v1 . MultiLineText. reference
//                                                       ⌃ enclosing_range_end scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Books#descr.`@com.sap.vocabularies.UI.v1.MultiLineText`.
    image  @title: '{i18n>Image}';
//  ^^^^^ reference scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Books#image.
//          ^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . Label.
//                        ^^^^^ reference scip-cap npm @capire/bookstore 1.0.0 i18n:Image.
  }
  
  ////////////////////////////////////////////////////////////////////////////
  //
  // Authors List
  //
  annotate my.Authors with @(
//         ^^ reference scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/
//            ^^^^^^^ reference scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Authors#
//  ⌄ enclosing_range_start scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Authors#`@com.sap.vocabularies.Common.v1.SemanticKey`.
    Common.SemanticKey : [ID],
//  ^^^^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . SemanticKey.
//  ^^^^^^^^^^^^^^^^^^ definition scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Authors#`@com.sap.vocabularies.Common.v1.SemanticKey`.
//                     kind Property
//                     display_name @SemanticKey
//                     enclosing_symbol scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Authors#
//                     documentation
//                     > Annotation `@com.sap.vocabularies.Common.v1.SemanticKey`
//                     relationship scip-odata odata com.sap.vocabularies.Common.v1 . SemanticKey. reference
//                        ^^ reference scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Authors#ID.
//                          ⌃ enclosing_range_end scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Authors#`@com.sap.vocabularies.Common.v1.SemanticKey`.
    UI                 : {
//    ⌄ enclosing_range_start scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Authors#`@com.sap.vocabularies.UI.v1.Identification`.
      Identification  : [{ Value: name}],
//    ^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . Identification.
//    ^^^^^^^^^^^^^^ definition scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Authors#`@com.sap.vocabularies.UI.v1.Identification`.
//                   kind Property
//                   display_name @Identification
//                   enclosing_symbol scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Authors#
//                   documentation
//                   > Annotation `@com.sap.vocabularies.UI.v1.Identification`
//                   relationship scip-odata odata com.sap.vocabularies.UI.v1 . Identification. reference
//                         ^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . DataField#Value.
//                                ^^^^ reference scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Authors#name.
//                                     ⌃ enclosing_range_end scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Authors#`@com.sap.vocabularies.UI.v1.Identification`.
//    ⌄ enclosing_range_start scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Authors#`@com.sap.vocabularies.UI.v1.SelectionFields`.
      SelectionFields : [name],
//    ^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . SelectionFields.
//    ^^^^^^^^^^^^^^^ definition scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Authors#`@com.sap.vocabularies.UI.v1.SelectionFields`.
//                    kind Property
//                    display_name @SelectionFields
//                    enclosing_symbol scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Authors#
//                    documentation
//                    > Annotation `@com.sap.vocabularies.UI.v1.SelectionFields`
//                    relationship scip-odata odata com.sap.vocabularies.UI.v1 . SelectionFields. reference
//                       ^^^^ reference scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Authors#name.
//                           ⌃ enclosing_range_end scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Authors#`@com.sap.vocabularies.UI.v1.SelectionFields`.
//    ⌄ enclosing_range_start scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Authors#`@com.sap.vocabularies.UI.v1.LineItem`.
      LineItem        : [
//    ^^^^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . LineItem.
//    ^^^^^^^^ definition scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Authors#`@com.sap.vocabularies.UI.v1.LineItem`.
//             kind Property
//             display_name @LineItem
//             enclosing_symbol scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Authors#
//             documentation
//             > Annotation `@com.sap.vocabularies.UI.v1.LineItem`
//             relationship scip-odata odata com.sap.vocabularies.UI.v1 . LineItem. reference
        { Value: ID },
//        ^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . DataField#Value.
//               ^^ reference scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Authors#ID.
        { Value: dateOfBirth },
//        ^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . DataField#Value.
//               ^^^^^^^^^^^ reference scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Authors#dateOfBirth.
        { Value: dateOfDeath },
//        ^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . DataField#Value.
//               ^^^^^^^^^^^ reference scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Authors#dateOfDeath.
        { Value: placeOfBirth },
//        ^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . DataField#Value.
//               ^^^^^^^^^^^^ reference scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Authors#placeOfBirth.
        { Value: placeOfDeath },
//        ^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . DataField#Value.
//               ^^^^^^^^^^^^ reference scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Authors#placeOfDeath.
      ],
//    ⌃ enclosing_range_end scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Authors#`@com.sap.vocabularies.UI.v1.LineItem`.
    }
  ) {
    ID  @Common: {
//  ^^ reference scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Authors#ID.
//    ⌄ enclosing_range_start scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Authors#ID.`@com.sap.vocabularies.Common.v1.SemanticObject`.
      SemanticObject : 'Authors',
//    ^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . SemanticObject.
//    ^^^^^^^^^^^^^^ definition scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Authors#ID.`@com.sap.vocabularies.Common.v1.SemanticObject`.
//                   kind Property
//                   display_name @SemanticObject
//                   enclosing_symbol scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Authors#ID.
//                   documentation
//                   > Annotation `@com.sap.vocabularies.Common.v1.SemanticObject`
//                   relationship scip-odata odata com.sap.vocabularies.Common.v1 . SemanticObject. reference
//                             ⌃ enclosing_range_end scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Authors#ID.`@com.sap.vocabularies.Common.v1.SemanticObject`.
//    ⌄ enclosing_range_start scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Authors#ID.`@com.sap.vocabularies.Common.v1.Text`.
      Text: name,
//    ^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . Text.
//    ^^^^ definition scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Authors#ID.`@com.sap.vocabularies.Common.v1.Text`.
//         kind Property
//         display_name @Text
//         enclosing_symbol scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Authors#ID.
//         documentation
//         > Annotation `@com.sap.vocabularies.Common.v1.Text`
//         relationship scip-odata odata com.sap.vocabularies.Common.v1 . Text. reference
//          ^^^^ reference scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Authors#name.
//             ⌃ enclosing_range_end scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Authors#ID.`@com.sap.vocabularies.Common.v1.Text`.
      TextArrangement : #TextOnly,
    };
  };
  
  ////////////////////////////////////////////////////////////////////////////
  //
  // Author Details
  //
  annotate my.Authors with @(UI : {
//         ^^ reference scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/
//            ^^^^^^^ reference scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Authors#
//  ⌄ enclosing_range_start scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Authors#`@com.sap.vocabularies.UI.v1.HeaderInfo`.
    HeaderInfo : {
//  ^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . HeaderInfo.
//  ^^^^^^^^^^ definition scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Authors#`@com.sap.vocabularies.UI.v1.HeaderInfo`.
//             kind Property
//             display_name @HeaderInfo
//             enclosing_symbol scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Authors#
//             documentation
//             > Annotation `@com.sap.vocabularies.UI.v1.HeaderInfo`
//             relationship scip-odata odata com.sap.vocabularies.UI.v1 . HeaderInfo. reference
      TypeName       : '{i18n>Author}',
//    ^^^^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . HeaderInfoType#TypeName.
//                            ^^^^^^ reference scip-cap npm @capire/bookstore 1.0.0 i18n:Author.
      TypeNamePlural : '{i18n>Authors}',
//    ^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . HeaderInfoType#TypeNamePlural.
//                            ^^^^^^^ reference scip-cap npm @capire/bookstore 1.0.0 i18n:Authors.
      Title          : { Value: name },
//    ^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . HeaderInfoType#Title.
//                       ^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . DataField#Value.
//                              ^^^^ reference scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Authors#name.
      Description    : { Value: dateOfBirth }
//    ^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . HeaderInfoType#Description.
//                       ^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . DataField#Value.
//                              ^^^^^^^^^^^ reference scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Authors#dateOfBirth.
    },
//  ⌃ enclosing_range_end scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Authors#`@com.sap.vocabularies.UI.v1.HeaderInfo`.
//  ⌄ enclosing_range_start scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Authors#`@com.sap.vocabularies.UI.v1.Facets`.
    Facets     : [{
//  ^^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . Facets.
//  ^^^^^^ definition scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Authors#`@com.sap.vocabularies.UI.v1.Facets`.
//         kind Property
//         display_name @Facets
//         enclosing_symbol scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Authors#
//         documentation
//         > Annotation `@com.sap.vocabularies.UI.v1.Facets`
//         relationship scip-odata odata com.sap.vocabularies.UI.v1 . Facets. reference
      $Type  : 'UI.ReferenceFacet',
//              ^^^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . ReferenceFacet#
      Target : 'books/@UI.LineItem'
//    ^^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . ReferenceFacet#Target.
//              ^^^^^ reference scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Authors#books.
//                    ^^^^^^^^^^^^ reference scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Books#`@com.sap.vocabularies.UI.v1.LineItem`.
//                     ^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . LineItem.
    }, ],
//     ⌃ enclosing_range_end scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Authors#`@com.sap.vocabularies.UI.v1.Facets`.
  });
  
  
  ////////////////////////////////////////////////////////////////////////////
  //
  // Authors Elements
  //
  annotate my.Authors with {
//         ^^ reference scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/
//            ^^^^^^^ reference scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Authors#
    ID           @title: '{i18n>ID}';
//  ^^ reference scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Authors#ID.
//                ^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . Label.
    name         @title: '{i18n>Name}';
//  ^^^^ reference scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Authors#name.
//                ^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . Label.
    dateOfBirth  @title: '{i18n>DateOfBirth}';
//  ^^^^^^^^^^^ reference scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Authors#dateOfBirth.
//                ^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . Label.
    dateOfDeath  @title: '{i18n>DateOfDeath}';
//  ^^^^^^^^^^^ reference scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Authors#dateOfDeath.
//                ^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . Label.
    placeOfBirth @title: '{i18n>PlaceOfBirth}';
//  ^^^^^^^^^^^^ reference scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Authors#placeOfBirth.
//                ^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . Label.
    placeOfDeath @title: '{i18n>PlaceOfDeath}';
//  ^^^^^^^^^^^^ reference scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Authors#placeOfDeath.
//                ^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . Label.
  }
  
  ////////////////////////////////////////////////////////////////////////////
  //
  // Languages List
  //
  annotate common.Languages with @(
//         ^^^^^^ reference scip-cap npm @sap/cds . sap/common/
//                ^^^^^^^^^ reference scip-cap npm @sap/cds . sap/common/Languages#
//  ⌄ enclosing_range_start scip-cap npm @sap/cds . sap/common/Languages#`@com.sap.vocabularies.Common.v1.SemanticKey`.
    Common.SemanticKey : [code],
//  ^^^^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . SemanticKey.
//  ^^^^^^^^^^^^^^^^^^ definition scip-cap npm @sap/cds . sap/common/Languages#`@com.sap.vocabularies.Common.v1.SemanticKey`.
//                     kind Property
//                     display_name @SemanticKey
//                     enclosing_symbol scip-cap npm @sap/cds . sap/common/Languages#
//                     documentation
//                     > Annotation `@com.sap.vocabularies.Common.v1.SemanticKey`
//                     relationship scip-odata odata com.sap.vocabularies.Common.v1 . SemanticKey. reference
//                        ^^^^ reference scip-cap npm @sap/cds . sap/common/Languages#code.
//                            ⌃ enclosing_range_end scip-cap npm @sap/cds . sap/common/Languages#`@com.sap.vocabularies.Common.v1.SemanticKey`.
    Identification     : [{ Value: code}],
//                                 ^^^^ reference scip-cap npm @sap/cds . sap/common/Languages#code.
    UI                 : {
//    ⌄ enclosing_range_start scip-cap npm @sap/cds . sap/common/Languages#`@com.sap.vocabularies.UI.v1.SelectionFields`.
      SelectionFields : [
//    ^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . SelectionFields.
//    ^^^^^^^^^^^^^^^ definition scip-cap npm @sap/cds . sap/common/Languages#`@com.sap.vocabularies.UI.v1.SelectionFields`.
//                    kind Property
//                    display_name @SelectionFields
//                    enclosing_symbol scip-cap npm @sap/cds . sap/common/Languages#
//                    documentation
//                    > Annotation `@com.sap.vocabularies.UI.v1.SelectionFields`
//                    relationship scip-odata odata com.sap.vocabularies.UI.v1 . SelectionFields. reference
        name,
//      ^^^^ reference scip-cap npm @sap/cds . sap/common/CodeList#name.
        descr
//      ^^^^^ reference scip-cap npm @sap/cds . sap/common/CodeList#descr.
      ],
//    ⌃ enclosing_range_end scip-cap npm @sap/cds . sap/common/Languages#`@com.sap.vocabularies.UI.v1.SelectionFields`.
//    ⌄ enclosing_range_start scip-cap npm @sap/cds . sap/common/Languages#`@com.sap.vocabularies.UI.v1.LineItem`.
      LineItem        : [
//    ^^^^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . LineItem.
//    ^^^^^^^^ definition scip-cap npm @sap/cds . sap/common/Languages#`@com.sap.vocabularies.UI.v1.LineItem`.
//             kind Property
//             display_name @LineItem
//             enclosing_symbol scip-cap npm @sap/cds . sap/common/Languages#
//             documentation
//             > Annotation `@com.sap.vocabularies.UI.v1.LineItem`
//             relationship scip-odata odata com.sap.vocabularies.UI.v1 . LineItem. reference
        { Value: code },
//        ^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . DataField#Value.
//               ^^^^ reference scip-cap npm @sap/cds . sap/common/Languages#code.
        { Value: name },
//        ^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . DataField#Value.
//               ^^^^ reference scip-cap npm @sap/cds . sap/common/CodeList#name.
      ],
//    ⌃ enclosing_range_end scip-cap npm @sap/cds . sap/common/Languages#`@com.sap.vocabularies.UI.v1.LineItem`.
    }
  );
  
  ////////////////////////////////////////////////////////////////////////////
  //
  // Language Details
  //
  annotate common.Languages with @(UI : {
//         ^^^^^^ reference scip-cap npm @sap/cds . sap/common/
//                ^^^^^^^^^ reference scip-cap npm @sap/cds . sap/common/Languages#
//  ⌄ enclosing_range_start scip-cap npm @sap/cds . sap/common/Languages#`@com.sap.vocabularies.UI.v1.HeaderInfo`.
    HeaderInfo          : {
//  ^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . HeaderInfo.
//  ^^^^^^^^^^ definition scip-cap npm @sap/cds . sap/common/Languages#`@com.sap.vocabularies.UI.v1.HeaderInfo`.
//             kind Property
//             display_name @HeaderInfo
//             enclosing_symbol scip-cap npm @sap/cds . sap/common/Languages#
//             documentation
//             > Annotation `@com.sap.vocabularies.UI.v1.HeaderInfo`
//             relationship scip-odata odata com.sap.vocabularies.UI.v1 . HeaderInfo. reference
      TypeName       : '{i18n>Language}',
//    ^^^^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . HeaderInfoType#TypeName.
      TypeNamePlural : '{i18n>Languages}',
//    ^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . HeaderInfoType#TypeNamePlural.
      Title          : { Value: name },
//    ^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . HeaderInfoType#Title.
//                       ^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . DataField#Value.
//                              ^^^^ reference scip-cap npm @sap/cds . sap/common/CodeList#name.
      Description    : { Value: descr }
//    ^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . HeaderInfoType#Description.
//                       ^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . DataField#Value.
//                              ^^^^^ reference scip-cap npm @sap/cds . sap/common/CodeList#descr.
    },
//  ⌃ enclosing_range_end scip-cap npm @sap/cds . sap/common/Languages#`@com.sap.vocabularies.UI.v1.HeaderInfo`.
//  ⌄ enclosing_range_start scip-cap npm @sap/cds . sap/common/Languages#`@com.sap.vocabularies.UI.v1.Facets`.
    Facets              : [{
//  ^^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . Facets.
//  ^^^^^^ definition scip-cap npm @sap/cds . sap/common/Languages#`@com.sap.vocabularies.UI.v1.Facets`.
//         kind Property
//         display_name @Facets
//         enclosing_symbol scip-cap npm @sap/cds . sap/common/Languages#
//         documentation
//         > Annotation `@com.sap.vocabularies.UI.v1.Facets`
//         relationship scip-odata odata com.sap.vocabularies.UI.v1 . Facets. reference
      $Type  : 'UI.ReferenceFacet',
//              ^^^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . ReferenceFacet#
      Label  : '{i18n>Details}',
//    ^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . ReferenceFacet#Label.
      Target : '@UI.FieldGroup#Details'
//    ^^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . ReferenceFacet#Target.
//              ^^^^^^^^^^^^^^^^^^^^^^ reference scip-cap npm @sap/cds . sap/common/Languages#`@com.sap.vocabularies.UI.v1.FieldGroup#Details`.
//               ^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . FieldGroup.
    }, ],
//     ⌃ enclosing_range_end scip-cap npm @sap/cds . sap/common/Languages#`@com.sap.vocabularies.UI.v1.Facets`.
//  ⌄ enclosing_range_start scip-cap npm @sap/cds . sap/common/Languages#`@com.sap.vocabularies.UI.v1.FieldGroup#Details`.
    FieldGroup #Details : {Data : [
//  ^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . FieldGroup.
//  ^^^^^^^^^^ definition scip-cap npm @sap/cds . sap/common/Languages#`@com.sap.vocabularies.UI.v1.FieldGroup#Details`.
//             kind Property
//             display_name @FieldGroup#Details
//             enclosing_symbol scip-cap npm @sap/cds . sap/common/Languages#
//             documentation
//             > Annotation `@com.sap.vocabularies.UI.v1.FieldGroup#Details`
//             relationship scip-odata odata com.sap.vocabularies.UI.v1 . FieldGroup. reference
//                         ^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . FieldGroupType#Data.
      { Value: code },
//      ^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . DataField#Value.
//             ^^^^ reference scip-cap npm @sap/cds . sap/common/Languages#code.
      { Value: name },
//      ^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . DataField#Value.
//             ^^^^ reference scip-cap npm @sap/cds . sap/common/CodeList#name.
      { Value: descr }
//      ^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . DataField#Value.
//             ^^^^^ reference scip-cap npm @sap/cds . sap/common/CodeList#descr.
    ]},
//   ⌃ enclosing_range_end scip-cap npm @sap/cds . sap/common/Languages#`@com.sap.vocabularies.UI.v1.FieldGroup#Details`.
  });
  
  ////////////////////////////////////////////////////////////////////////////
  //
  // Currencies List
  //
  annotate common.Currencies with @(
//         ^^^^^^ reference scip-cap npm @sap/cds . sap/common/
//                ^^^^^^^^^^ reference scip-cap npm @sap/cds . sap/common/Currencies#
//  ⌄ enclosing_range_start scip-cap npm @sap/cds . sap/common/Currencies#`@com.sap.vocabularies.Common.v1.SemanticKey`.
    Common.SemanticKey : [code],
//  ^^^^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . SemanticKey.
//  ^^^^^^^^^^^^^^^^^^ definition scip-cap npm @sap/cds . sap/common/Currencies#`@com.sap.vocabularies.Common.v1.SemanticKey`.
//                     kind Property
//                     display_name @SemanticKey
//                     enclosing_symbol scip-cap npm @sap/cds . sap/common/Currencies#
//                     documentation
//                     > Annotation `@com.sap.vocabularies.Common.v1.SemanticKey`
//                     relationship scip-odata odata com.sap.vocabularies.Common.v1 . SemanticKey. reference
//                        ^^^^ reference scip-cap npm @sap/cds . sap/common/Currencies#code.
//                            ⌃ enclosing_range_end scip-cap npm @sap/cds . sap/common/Currencies#`@com.sap.vocabularies.Common.v1.SemanticKey`.
    Identification     : [{ Value: code}],
//                                 ^^^^ reference scip-cap npm @sap/cds . sap/common/Currencies#code.
    UI                 : {
//    ⌄ enclosing_range_start scip-cap npm @sap/cds . sap/common/Currencies#`@com.sap.vocabularies.UI.v1.SelectionFields`.
      SelectionFields : [
//    ^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . SelectionFields.
//    ^^^^^^^^^^^^^^^ definition scip-cap npm @sap/cds . sap/common/Currencies#`@com.sap.vocabularies.UI.v1.SelectionFields`.
//                    kind Property
//                    display_name @SelectionFields
//                    enclosing_symbol scip-cap npm @sap/cds . sap/common/Currencies#
//                    documentation
//                    > Annotation `@com.sap.vocabularies.UI.v1.SelectionFields`
//                    relationship scip-odata odata com.sap.vocabularies.UI.v1 . SelectionFields. reference
        name,
//      ^^^^ reference scip-cap npm @sap/cds . sap/common/CodeList#name.
        descr
//      ^^^^^ reference scip-cap npm @sap/cds . sap/common/CodeList#descr.
      ],
//    ⌃ enclosing_range_end scip-cap npm @sap/cds . sap/common/Currencies#`@com.sap.vocabularies.UI.v1.SelectionFields`.
//    ⌄ enclosing_range_start scip-cap npm @sap/cds . sap/common/Currencies#`@com.sap.vocabularies.UI.v1.LineItem`.
      LineItem        : [
//    ^^^^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . LineItem.
//    ^^^^^^^^ definition scip-cap npm @sap/cds . sap/common/Currencies#`@com.sap.vocabularies.UI.v1.LineItem`.
//             kind Property
//             display_name @LineItem
//             enclosing_symbol scip-cap npm @sap/cds . sap/common/Currencies#
//             documentation
//             > Annotation `@com.sap.vocabularies.UI.v1.LineItem`
//             relationship scip-odata odata com.sap.vocabularies.UI.v1 . LineItem. reference
        { Value: descr },
//        ^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . DataField#Value.
//               ^^^^^ reference scip-cap npm @sap/cds . sap/common/CodeList#descr.
        { Value: symbol },
//        ^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . DataField#Value.
//               ^^^^^^ reference scip-cap npm @sap/cds . sap/common/Currencies#symbol.
        { Value: code },
//        ^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . DataField#Value.
//               ^^^^ reference scip-cap npm @sap/cds . sap/common/Currencies#code.
      ],
//    ⌃ enclosing_range_end scip-cap npm @sap/cds . sap/common/Currencies#`@com.sap.vocabularies.UI.v1.LineItem`.
    }
  );
  
  ////////////////////////////////////////////////////////////////////////////
  //
  // Currency Details
  //
  annotate common.Currencies with @(UI : {
//         ^^^^^^ reference scip-cap npm @sap/cds . sap/common/
//                ^^^^^^^^^^ reference scip-cap npm @sap/cds . sap/common/Currencies#
//  ⌄ enclosing_range_start scip-cap npm @sap/cds . sap/common/Currencies#`@com.sap.vocabularies.UI.v1.HeaderInfo`.
    HeaderInfo           : {
//  ^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . HeaderInfo.
//  ^^^^^^^^^^ definition scip-cap npm @sap/cds . sap/common/Currencies#`@com.sap.vocabularies.UI.v1.HeaderInfo`.
//             kind Property
//             display_name @HeaderInfo
//             enclosing_symbol scip-cap npm @sap/cds . sap/common/Currencies#
//             documentation
//             > Annotation `@com.sap.vocabularies.UI.v1.HeaderInfo`
//             relationship scip-odata odata com.sap.vocabularies.UI.v1 . HeaderInfo. reference
      TypeName       : '{i18n>Currency}',
//    ^^^^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . HeaderInfoType#TypeName.
//                            ^^^^^^^^ reference scip-cap npm @capire/bookstore 1.0.0 i18n:Currency.
      TypeNamePlural : '{i18n>Currencies}',
//    ^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . HeaderInfoType#TypeNamePlural.
      Title          : { Value: descr },
//    ^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . HeaderInfoType#Title.
//                       ^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . DataField#Value.
//                              ^^^^^ reference scip-cap npm @sap/cds . sap/common/CodeList#descr.
      Description    : { Value: code }
//    ^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . HeaderInfoType#Description.
//                       ^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . DataField#Value.
//                              ^^^^ reference scip-cap npm @sap/cds . sap/common/Currencies#code.
    },
//  ⌃ enclosing_range_end scip-cap npm @sap/cds . sap/common/Currencies#`@com.sap.vocabularies.UI.v1.HeaderInfo`.
//  ⌄ enclosing_range_start scip-cap npm @sap/cds . sap/common/Currencies#`@com.sap.vocabularies.UI.v1.Facets`.
    Facets               : [
//  ^^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . Facets.
//  ^^^^^^ definition scip-cap npm @sap/cds . sap/common/Currencies#`@com.sap.vocabularies.UI.v1.Facets`.
//         kind Property
//         display_name @Facets
//         enclosing_symbol scip-cap npm @sap/cds . sap/common/Currencies#
//         documentation
//         > Annotation `@com.sap.vocabularies.UI.v1.Facets`
//         relationship scip-odata odata com.sap.vocabularies.UI.v1 . Facets. reference
      {
        $Type  : 'UI.ReferenceFacet',
//                ^^^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . ReferenceFacet#
        Label  : '{i18n>Details}',
//      ^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . ReferenceFacet#Label.
        Target : '@UI.FieldGroup#Details'
//      ^^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . ReferenceFacet#Target.
//                ^^^^^^^^^^^^^^^^^^^^^^ reference scip-cap npm @sap/cds . sap/common/Currencies#`@com.sap.vocabularies.UI.v1.FieldGroup#Details`.
//                 ^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . FieldGroup.
      },
      {
        $Type  : 'UI.ReferenceFacet',
//                ^^^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . ReferenceFacet#
        Label  : '{i18n>Extended}',
//      ^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . ReferenceFacet#Label.
        Target : '@UI.FieldGroup#Extended'
//      ^^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . ReferenceFacet#Target.
//                ^^^^^^^^^^^^^^^^^^^^^^^ reference scip-cap npm @sap/cds . sap/common/Currencies#`@com.sap.vocabularies.UI.v1.FieldGroup#Extended`.
//                 ^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . FieldGroup.
      },
    ],
//  ⌃ enclosing_range_end scip-cap npm @sap/cds . sap/common/Currencies#`@com.sap.vocabularies.UI.v1.Facets`.
//  ⌄ enclosing_range_start scip-cap npm @sap/cds . sap/common/Currencies#`@com.sap.vocabularies.UI.v1.FieldGroup#Details`.
    FieldGroup #Details  : {Data : [
//  ^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . FieldGroup.
//  ^^^^^^^^^^ definition scip-cap npm @sap/cds . sap/common/Currencies#`@com.sap.vocabularies.UI.v1.FieldGroup#Details`.
//             kind Property
//             display_name @FieldGroup#Details
//             enclosing_symbol scip-cap npm @sap/cds . sap/common/Currencies#
//             documentation
//             > Annotation `@com.sap.vocabularies.UI.v1.FieldGroup#Details`
//             relationship scip-odata odata com.sap.vocabularies.UI.v1 . FieldGroup. reference
//                          ^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . FieldGroupType#Data.
      { Value: name },
//      ^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . DataField#Value.
//             ^^^^ reference scip-cap npm @sap/cds . sap/common/CodeList#name.
      { Value: symbol },
//      ^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . DataField#Value.
//             ^^^^^^ reference scip-cap npm @sap/cds . sap/common/Currencies#symbol.
      { Value: code },
//      ^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . DataField#Value.
//             ^^^^ reference scip-cap npm @sap/cds . sap/common/Currencies#code.
      { Value: descr }
//      ^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . DataField#Value.
//             ^^^^^ reference scip-cap npm @sap/cds . sap/common/CodeList#descr.
    ]},
//   ⌃ enclosing_range_end scip-cap npm @sap/cds . sap/common/Currencies#`@com.sap.vocabularies.UI.v1.FieldGroup#Details`.
//  ⌄ enclosing_range_start scip-cap npm @sap/cds . sap/common/Currencies#`@com.sap.vocabularies.UI.v1.FieldGroup#Extended`.
    FieldGroup #Extended : {Data : [
//  ^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . FieldGroup.
//  ^^^^^^^^^^ definition scip-cap npm @sap/cds . sap/common/Currencies#`@com.sap.vocabularies.UI.v1.FieldGroup#Extended`.
//             kind Property
//             display_name @FieldGroup#Extended
//             enclosing_symbol scip-cap npm @sap/cds . sap/common/Currencies#
//             documentation
//             > Annotation `@com.sap.vocabularies.UI.v1.FieldGroup#Extended`
//             relationship scip-odata odata com.sap.vocabularies.UI.v1 . FieldGroup. reference
//                          ^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . FieldGroupType#Data.
      { Value: numcode },
//      ^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . DataField#Value.
//             ^^^^^^^ reference scip-cap npm @sap/cds . sap/common/Currencies#numcode.
      { Value: minor },
//      ^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . DataField#Value.
//             ^^^^^ reference scip-cap npm @sap/cds . sap/common/Currencies#minor.
      { Value: exponent }
//      ^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . DataField#Value.
//             ^^^^^^^^ reference scip-cap npm @sap/cds . sap/common/Currencies#exponent.
    ]},
//   ⌃ enclosing_range_end scip-cap npm @sap/cds . sap/common/Currencies#`@com.sap.vocabularies.UI.v1.FieldGroup#Extended`.
  });
  
  ////////////////////////////////////////////////////////////////////////////
  //
  // Currencies Elements
  //
  annotate common.Currencies with {
//         ^^^^^^ reference scip-cap npm @sap/cds . sap/common/
//                ^^^^^^^^^^ reference scip-cap npm @sap/cds . sap/common/Currencies#
    numcode  @title: '{i18n>NumCode}';
//  ^^^^^^^ reference scip-cap npm @sap/cds . sap/common/Currencies#numcode.
//            ^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . Label.
    minor    @title: '{i18n>MinorUnit}';
//  ^^^^^ reference scip-cap npm @sap/cds . sap/common/Currencies#minor.
//            ^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . Label.
    exponent @title: '{i18n>Exponent}';
//  ^^^^^^^^ reference scip-cap npm @sap/cds . sap/common/Currencies#exponent.
//            ^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . Label.
  }
  
