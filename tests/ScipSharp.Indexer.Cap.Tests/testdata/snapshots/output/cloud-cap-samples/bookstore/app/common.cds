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
    Common.SemanticKey : [ID],
//                        ^^ reference scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Books#ID.
    UI                 : {
      Identification  : [{ Value: title }],
//                                ^^^^^ reference scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Books#title.
      SelectionFields : [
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
      LineItem        : [
        { Value: ID, Label: '{i18n>Title}' },
//               ^^ reference scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Books#ID.
//                                 ^^^^^ reference scip-cap npm @capire/bookstore 1.0.0 i18n:Title.
        { Value: author.ID, Label: '{i18n>Author}' },
//               ^^^^^^ reference scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Books#author.
//                      ^^ reference scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Authors#ID.
//                                        ^^^^^^ reference scip-cap npm @capire/bookstore 1.0.0 i18n:Author.
        { Value: genre.name },
//               ^^^^^ reference scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Books#genre.
//                     ^^^^ reference scip-cap npm @sap/cds . sap/common/CodeList#name.
        { Value: stock },
//               ^^^^^ reference scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Books#stock.
        { Value: price },
//               ^^^^^ reference scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Books#price.
        { Value: currency.symbol },
//               ^^^^^^^^ reference scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Books#currency.
//                        ^^^^^^ reference scip-cap npm @sap/cds . sap/common/Currencies#symbol.
      ]
    }
  ) {
    ID  @Common: {
//  ^^ reference scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Books#ID.
      SemanticObject : 'Books',
      Text: title,
//          ^^^^^ reference scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Books#title.
      TextArrangement : #TextOnly
    };
    author @ValueList.entity      : 'Authors';
//  ^^^^^^ reference scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Books#author.
  };
  
  annotate common.Currencies with {
//         ^^^^^^ reference scip-cap npm @sap/cds . sap/common/
//                ^^^^^^^^^^ reference scip-cap npm @sap/cds . sap/common/Currencies#
    symbol @Common.Label : '{i18n>Currency}';
//  ^^^^^^ reference scip-cap npm @sap/cds . sap/common/Currencies#symbol.
//                                ^^^^^^^^ reference scip-cap npm @capire/bookstore 1.0.0 i18n:Currency.
  }
  
  ////////////////////////////////////////////////////////////////////////////
  //
  // Books Details
  //
  annotate my.Books with @(UI : {HeaderInfo : {
//         ^^ reference scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/
//            ^^^^^ reference scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Books#
    TypeName       : '{i18n>Book}',
//                          ^^^^ reference scip-cap npm @capire/bookstore 1.0.0 i18n:Book.
    TypeNamePlural : '{i18n>Books}',
//                          ^^^^^ reference scip-cap npm @capire/bookstore 1.0.0 i18n:Books.
    Title          : { Value: title },
//                            ^^^^^ reference scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Books#title.
    Description    : { Value: author.name }
//                            ^^^^^^ reference scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Books#author.
//                                   ^^^^ reference scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Authors#name.
  }, });
  
  
  ////////////////////////////////////////////////////////////////////////////
  //
  // Books Elements
  //
  annotate my.Books with {
//         ^^ reference scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/
//            ^^^^^ reference scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Books#
    ID     @title: '{i18n>ID}';
//  ^^ reference scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Books#ID.
    title  @title: '{i18n>Title}';
//  ^^^^^ reference scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Books#title.
//                        ^^^^^ reference scip-cap npm @capire/bookstore 1.0.0 i18n:Title.
    genre  @title: '{i18n>Genre}'   @Common: { Text: genre.name, TextArrangement: #TextOnly };
//  ^^^^^ reference scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Books#genre.
//                                                   ^^^^^ reference scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Books#genre.
//                                                         ^^^^ reference scip-cap npm @sap/cds . sap/common/CodeList#name.
    author @title: '{i18n>Author}'  @Common: { Text: author.name, TextArrangement: #TextOnly };
//  ^^^^^^ reference scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Books#author.
//                        ^^^^^^ reference scip-cap npm @capire/bookstore 1.0.0 i18n:Author.
//                                                   ^^^^^^ reference scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Books#author.
//                                                          ^^^^ reference scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Authors#name.
    price  @title: '{i18n>Price}'   @Measures.ISOCurrency : currency_code;
//  ^^^^^ reference scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Books#price.
//                        ^^^^^ reference scip-cap npm @capire/bookstore 1.0.0 i18n:Price.
//                                                          ^^^^^^^^ reference scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Books#currency.
//                                                                   ^^^^ reference scip-cap npm @sap/cds . sap/common/Currencies#code.
    stock  @title: '{i18n>Stock}';
//  ^^^^^ reference scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Books#stock.
//                        ^^^^^ reference scip-cap npm @capire/bookstore 1.0.0 i18n:Stock.
    descr  @title: '{i18n>Description}'  @UI.MultiLineText;
//  ^^^^^ reference scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Books#descr.
//                        ^^^^^^^^^^^ reference scip-cap npm @capire/bookstore 1.0.0 i18n:Description.
    image  @title: '{i18n>Image}';
//  ^^^^^ reference scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Books#image.
//                        ^^^^^ reference scip-cap npm @capire/bookstore 1.0.0 i18n:Image.
  }
  
  ////////////////////////////////////////////////////////////////////////////
  //
  // Authors List
  //
  annotate my.Authors with @(
//         ^^ reference scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/
//            ^^^^^^^ reference scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Authors#
    Common.SemanticKey : [ID],
//                        ^^ reference scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Authors#ID.
    UI                 : {
      Identification  : [{ Value: name}],
//                                ^^^^ reference scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Authors#name.
      SelectionFields : [name],
//                       ^^^^ reference scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Authors#name.
      LineItem        : [
        { Value: ID },
//               ^^ reference scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Authors#ID.
        { Value: dateOfBirth },
//               ^^^^^^^^^^^ reference scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Authors#dateOfBirth.
        { Value: dateOfDeath },
//               ^^^^^^^^^^^ reference scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Authors#dateOfDeath.
        { Value: placeOfBirth },
//               ^^^^^^^^^^^^ reference scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Authors#placeOfBirth.
        { Value: placeOfDeath },
//               ^^^^^^^^^^^^ reference scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Authors#placeOfDeath.
      ],
    }
  ) {
    ID  @Common: {
//  ^^ reference scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Authors#ID.
      SemanticObject : 'Authors',
      Text: name,
//          ^^^^ reference scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Authors#name.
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
    HeaderInfo : {
      TypeName       : '{i18n>Author}',
//                            ^^^^^^ reference scip-cap npm @capire/bookstore 1.0.0 i18n:Author.
      TypeNamePlural : '{i18n>Authors}',
//                            ^^^^^^^ reference scip-cap npm @capire/bookstore 1.0.0 i18n:Authors.
      Title          : { Value: name },
//                              ^^^^ reference scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Authors#name.
      Description    : { Value: dateOfBirth }
//                              ^^^^^^^^^^^ reference scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Authors#dateOfBirth.
    },
    Facets     : [{
      $Type  : 'UI.ReferenceFacet',
      Target : 'books/@UI.LineItem'
    }, ],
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
    name         @title: '{i18n>Name}';
//  ^^^^ reference scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Authors#name.
    dateOfBirth  @title: '{i18n>DateOfBirth}';
//  ^^^^^^^^^^^ reference scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Authors#dateOfBirth.
    dateOfDeath  @title: '{i18n>DateOfDeath}';
//  ^^^^^^^^^^^ reference scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Authors#dateOfDeath.
    placeOfBirth @title: '{i18n>PlaceOfBirth}';
//  ^^^^^^^^^^^^ reference scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Authors#placeOfBirth.
    placeOfDeath @title: '{i18n>PlaceOfDeath}';
//  ^^^^^^^^^^^^ reference scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Authors#placeOfDeath.
  }
  
  ////////////////////////////////////////////////////////////////////////////
  //
  // Languages List
  //
  annotate common.Languages with @(
//         ^^^^^^ reference scip-cap npm @sap/cds . sap/common/
//                ^^^^^^^^^ reference scip-cap npm @sap/cds . sap/common/Languages#
    Common.SemanticKey : [code],
//                        ^^^^ reference scip-cap npm @sap/cds . sap/common/Languages#code.
    Identification     : [{ Value: code}],
//                                 ^^^^ reference scip-cap npm @sap/cds . sap/common/Languages#code.
    UI                 : {
      SelectionFields : [
        name,
//      ^^^^ reference scip-cap npm @sap/cds . sap/common/CodeList#name.
        descr
//      ^^^^^ reference scip-cap npm @sap/cds . sap/common/CodeList#descr.
      ],
      LineItem        : [
        { Value: code },
//               ^^^^ reference scip-cap npm @sap/cds . sap/common/Languages#code.
        { Value: name },
//               ^^^^ reference scip-cap npm @sap/cds . sap/common/CodeList#name.
      ],
    }
  );
  
  ////////////////////////////////////////////////////////////////////////////
  //
  // Language Details
  //
  annotate common.Languages with @(UI : {
//         ^^^^^^ reference scip-cap npm @sap/cds . sap/common/
//                ^^^^^^^^^ reference scip-cap npm @sap/cds . sap/common/Languages#
    HeaderInfo          : {
      TypeName       : '{i18n>Language}',
      TypeNamePlural : '{i18n>Languages}',
      Title          : { Value: name },
//                              ^^^^ reference scip-cap npm @sap/cds . sap/common/CodeList#name.
      Description    : { Value: descr }
//                              ^^^^^ reference scip-cap npm @sap/cds . sap/common/CodeList#descr.
    },
    Facets              : [{
      $Type  : 'UI.ReferenceFacet',
      Label  : '{i18n>Details}',
      Target : '@UI.FieldGroup#Details'
    }, ],
    FieldGroup #Details : {Data : [
      { Value: code },
//             ^^^^ reference scip-cap npm @sap/cds . sap/common/Languages#code.
      { Value: name },
//             ^^^^ reference scip-cap npm @sap/cds . sap/common/CodeList#name.
      { Value: descr }
//             ^^^^^ reference scip-cap npm @sap/cds . sap/common/CodeList#descr.
    ]},
  });
  
  ////////////////////////////////////////////////////////////////////////////
  //
  // Currencies List
  //
  annotate common.Currencies with @(
//         ^^^^^^ reference scip-cap npm @sap/cds . sap/common/
//                ^^^^^^^^^^ reference scip-cap npm @sap/cds . sap/common/Currencies#
    Common.SemanticKey : [code],
//                        ^^^^ reference scip-cap npm @sap/cds . sap/common/Currencies#code.
    Identification     : [{ Value: code}],
//                                 ^^^^ reference scip-cap npm @sap/cds . sap/common/Currencies#code.
    UI                 : {
      SelectionFields : [
        name,
//      ^^^^ reference scip-cap npm @sap/cds . sap/common/CodeList#name.
        descr
//      ^^^^^ reference scip-cap npm @sap/cds . sap/common/CodeList#descr.
      ],
      LineItem        : [
        { Value: descr },
//               ^^^^^ reference scip-cap npm @sap/cds . sap/common/CodeList#descr.
        { Value: symbol },
//               ^^^^^^ reference scip-cap npm @sap/cds . sap/common/Currencies#symbol.
        { Value: code },
//               ^^^^ reference scip-cap npm @sap/cds . sap/common/Currencies#code.
      ],
    }
  );
  
  ////////////////////////////////////////////////////////////////////////////
  //
  // Currency Details
  //
  annotate common.Currencies with @(UI : {
//         ^^^^^^ reference scip-cap npm @sap/cds . sap/common/
//                ^^^^^^^^^^ reference scip-cap npm @sap/cds . sap/common/Currencies#
    HeaderInfo           : {
      TypeName       : '{i18n>Currency}',
//                            ^^^^^^^^ reference scip-cap npm @capire/bookstore 1.0.0 i18n:Currency.
      TypeNamePlural : '{i18n>Currencies}',
      Title          : { Value: descr },
//                              ^^^^^ reference scip-cap npm @sap/cds . sap/common/CodeList#descr.
      Description    : { Value: code }
//                              ^^^^ reference scip-cap npm @sap/cds . sap/common/Currencies#code.
    },
    Facets               : [
      {
        $Type  : 'UI.ReferenceFacet',
        Label  : '{i18n>Details}',
        Target : '@UI.FieldGroup#Details'
      },
      {
        $Type  : 'UI.ReferenceFacet',
        Label  : '{i18n>Extended}',
        Target : '@UI.FieldGroup#Extended'
      },
    ],
    FieldGroup #Details  : {Data : [
      { Value: name },
//             ^^^^ reference scip-cap npm @sap/cds . sap/common/CodeList#name.
      { Value: symbol },
//             ^^^^^^ reference scip-cap npm @sap/cds . sap/common/Currencies#symbol.
      { Value: code },
//             ^^^^ reference scip-cap npm @sap/cds . sap/common/Currencies#code.
      { Value: descr }
//             ^^^^^ reference scip-cap npm @sap/cds . sap/common/CodeList#descr.
    ]},
    FieldGroup #Extended : {Data : [
      { Value: numcode },
//             ^^^^^^^ reference scip-cap npm @sap/cds . sap/common/Currencies#numcode.
      { Value: minor },
//             ^^^^^ reference scip-cap npm @sap/cds . sap/common/Currencies#minor.
      { Value: exponent }
//             ^^^^^^^^ reference scip-cap npm @sap/cds . sap/common/Currencies#exponent.
    ]},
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
    minor    @title: '{i18n>MinorUnit}';
//  ^^^^^ reference scip-cap npm @sap/cds . sap/common/Currencies#minor.
    exponent @title: '{i18n>Exponent}';
//  ^^^^^^^^ reference scip-cap npm @sap/cds . sap/common/Currencies#exponent.
  }
  
