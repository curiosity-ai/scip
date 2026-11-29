  using CatalogService from '@capire/bookstore';
//      ^^^^^^^^^^^^^^ reference scip-cap npm @capire/bookshop 1.0.0 CatalogService/
  
  ////////////////////////////////////////////////////////////////////////////
  //
  // Books Object Page
  //
  annotate CatalogService.Books with @(UI : {
//         ^^^^^^^^^^^^^^ reference scip-cap npm @capire/bookshop 1.0.0 CatalogService/
//                        ^^^^^ reference scip-cap npm @capire/bookshop 1.0.0 CatalogService/Books#
      HeaderInfo        : {
          TypeName       : '{i18n>Book}',
//                                ^^^^ reference scip-cap npm @capire/bookstore 1.0.0 i18n:Book.
          TypeNamePlural : '{i18n>Books}',
//                                ^^^^^ reference scip-cap npm @capire/bookstore 1.0.0 i18n:Books.
          Description    : {Value : author}
//                                  ^^^^^^ reference scip-cap npm @capire/bookshop 1.0.0 CatalogService/Books#author.
      },
      HeaderFacets      : [{
          $Type  : 'UI.ReferenceFacet',
          Label  : '{i18n>Description}',
//                        ^^^^^^^^^^^ reference scip-cap npm @capire/bookstore 1.0.0 i18n:Description.
          Target : '@UI.FieldGroup#Descr'
      }, ],
      Facets            : [{
          $Type  : 'UI.ReferenceFacet',
          Label  : '{i18n>Details}',
          Target : '@UI.FieldGroup#Price'
      }, ],
      FieldGroup #Descr : {Data : [{Value : descr}, ]},
//                                          ^^^^^ reference scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Books#descr.
      FieldGroup #Price : {Data : [
          {Value : price},
//                 ^^^^^ reference scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Books#price.
          {
              Value : currency.symbol,
//                    ^^^^^^^^ reference scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Books#currency.
//                             ^^^^^^ reference scip-cap npm @sap/cds . sap/common/Currencies#symbol.
              Label : '{i18n>Currency}'
//                           ^^^^^^^^ reference scip-cap npm @capire/bookstore 1.0.0 i18n:Currency.
          },
      ]},
  });
  
  
  ////////////////////////////////////////////////////////////////////////////
  //
  // Books List Page
  //
  annotate CatalogService.Books with @(UI : {
//         ^^^^^^^^^^^^^^ reference scip-cap npm @capire/bookshop 1.0.0 CatalogService/
//                        ^^^^^ reference scip-cap npm @capire/bookshop 1.0.0 CatalogService/Books#
      SelectionFields : [
          ID,
//        ^^ reference scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Books#ID.
          price,
//        ^^^^^ reference scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Books#price.
          currency_code
//        ^^^^^^^^ reference scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Books#currency.
//                 ^^^^ reference scip-cap npm @sap/cds . sap/common/Currencies#code.
      ],
      LineItem        : [
          {
              Value : ID,
//                    ^^ reference scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Books#ID.
              Label : '{i18n>Title}'
//                           ^^^^^ reference scip-cap npm @capire/bookstore 1.0.0 i18n:Title.
          },
          {
              Value : author,
//                    ^^^^^^ reference scip-cap npm @capire/bookshop 1.0.0 CatalogService/Books#author.
              Label : '{i18n>Author}'
//                           ^^^^^^ reference scip-cap npm @capire/bookstore 1.0.0 i18n:Author.
          },
          {Value : genre.name},
//                 ^^^^^ reference scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Books#genre.
//                       ^^^^ reference scip-cap npm @sap/cds . sap/common/CodeList#name.
          {Value : price},
//                 ^^^^^ reference scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Books#price.
          {Value : currency.symbol},
//                 ^^^^^^^^ reference scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Books#currency.
//                          ^^^^^^ reference scip-cap npm @sap/cds . sap/common/Currencies#symbol.
      ]
  }, );
  
