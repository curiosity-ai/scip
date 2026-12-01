  using { cuid, managed, Currency, sap.common.CodeList as CodeList } from '@sap/cds/common';
//        ^^^^ reference scip-cap npm @sap/cds . cuid#
//              ^^^^^^^ reference scip-cap npm @sap/cds . managed#
//                       ^^^^^^^^ reference scip-cap npm @sap/cds . Currency#
//                                 ^^^ reference scip-cap npm @sap/cds . sap/
//                                     ^^^^^^ reference scip-cap npm @sap/cds . sap/common/
//                                            ^^^^^^^^ reference scip-cap npm @sap/cds . sap/common/CodeList#
//                                                        ^^^^^^^^ reference scip-cap npm @sap/cds . sap/common/CodeList#
  using { acme.reuse.Address } from '@acme/reuse';
//        ^^^^ reference scip-cap npm @acme/reuse 2.0.0 acme/
//             ^^^^^ reference scip-cap npm @acme/reuse 2.0.0 acme/reuse/
//                   ^^^^^^^ reference scip-cap npm @acme/reuse 2.0.0 acme/reuse/Address#
  
//⌄ enclosing_range_start scip-cap npm @test/features 1.2.3 test/library/
  namespace test.library;
//          ^^^^^^^^^^^^ definition scip-cap npm @test/features 1.2.3 test/library/
//                       kind Namespace
//                       display_name library
//                      ⌃ enclosing_range_end scip-cap npm @test/features 1.2.3 test/library/
  
  /** A book in the library. */
//⌄ enclosing_range_start scip-cap npm @test/features 1.2.3 test/library/Books#
  @title: '{i18n>Book}'
// ^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . Label.
//               ^^^^ reference scip-cap npm @test/features 1.2.3 i18n:Book.
  entity Books : cuid, managed {
//       ^^^^^ definition scip-cap npm @test/features 1.2.3 test/library/Books#
//             kind Class
//             display_name Books
//             signature_documentation
//             > entity Books : cuid, managed
//             documentation
//             > A book in the library.
//             documentation
//             > @title: Book
//             relationship scip-cap npm @sap/cds . cuid# implementation
//             relationship scip-cap npm @sap/cds . managed# implementation
//             relationship scip-cap npm @test/features 1.2.3 test/library/Measured# implementation
//               ^^^^ reference scip-cap npm @sap/cds . cuid#
//                     ^^^^^^^ reference scip-cap npm @sap/cds . managed#
//  ⌄ enclosing_range_start scip-cap npm @test/features 1.2.3 test/library/Books#title.
    title    : localized String(111) @mandatory;
//  ^^^^^ definition scip-cap npm @test/features 1.2.3 test/library/Books#title.
//        kind Field
//        display_name title
//        signature_documentation
//        > title : localized String(111)
//        enclosing_symbol scip-cap npm @test/features 1.2.3 test/library/Books#
//        relationship scip-cap npm @sap/cds . cds/String# type_definition
//                       ^^^^^^ reference scip-cap npm @sap/cds . cds/String#
//                                    ^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . FieldControl.
//                                            ⌃ enclosing_range_end scip-cap npm @test/features 1.2.3 test/library/Books#title.
//  ⌄ enclosing_range_start scip-cap npm @test/features 1.2.3 test/library/Books#descr.
    descr    : localized String(1111);
//  ^^^^^ definition scip-cap npm @test/features 1.2.3 test/library/Books#descr.
//        kind Field
//        display_name descr
//        signature_documentation
//        > descr : localized String(1111)
//        enclosing_symbol scip-cap npm @test/features 1.2.3 test/library/Books#
//        relationship scip-cap npm @sap/cds . cds/String# type_definition
//                       ^^^^^^ reference scip-cap npm @sap/cds . cds/String#
//                                  ⌃ enclosing_range_end scip-cap npm @test/features 1.2.3 test/library/Books#descr.
//  ⌄ enclosing_range_start scip-cap npm @test/features 1.2.3 test/library/Books#author.
    author   : Association to Authors;
//  ^^^^^^ definition scip-cap npm @test/features 1.2.3 test/library/Books#author.
//         kind Field
//         display_name author
//         signature_documentation
//         > author : Association to Authors
//         enclosing_symbol scip-cap npm @test/features 1.2.3 test/library/Books#
//         relationship scip-cap npm @test/features 1.2.3 test/library/Authors# type_definition
//                            ^^^^^^^ reference scip-cap npm @test/features 1.2.3 test/library/Authors#
//                                  ⌃ enclosing_range_end scip-cap npm @test/features 1.2.3 test/library/Books#author.
//  ⌄ enclosing_range_start scip-cap npm @test/features 1.2.3 test/library/Books#genre.
    genre    : Association to Genres;
//  ^^^^^ definition scip-cap npm @test/features 1.2.3 test/library/Books#genre.
//        kind Field
//        display_name genre
//        signature_documentation
//        > genre : Association to Genres
//        enclosing_symbol scip-cap npm @test/features 1.2.3 test/library/Books#
//        relationship scip-cap npm @test/features 1.2.3 test/library/Genres# type_definition
//                            ^^^^^^ reference scip-cap npm @test/features 1.2.3 test/library/Genres#
//                                 ⌃ enclosing_range_end scip-cap npm @test/features 1.2.3 test/library/Books#genre.
//  ⌄ enclosing_range_start scip-cap npm @test/features 1.2.3 test/library/Books#stock.
    stock    : Integer default 0;
//  ^^^^^ definition scip-cap npm @test/features 1.2.3 test/library/Books#stock.
//        kind Field
//        display_name stock
//        signature_documentation
//        > stock : Integer
//        enclosing_symbol scip-cap npm @test/features 1.2.3 test/library/Books#
//        relationship scip-cap npm @sap/cds . cds/Integer# type_definition
//             ^^^^^^^ reference scip-cap npm @sap/cds . cds/Integer#
//                             ⌃ enclosing_range_end scip-cap npm @test/features 1.2.3 test/library/Books#stock.
//  ⌄ enclosing_range_start scip-cap npm @test/features 1.2.3 test/library/Books#price.
    price    : Price;
//  ^^^^^ definition scip-cap npm @test/features 1.2.3 test/library/Books#price.
//        kind Field
//        display_name price
//        signature_documentation
//        > price : Price
//        enclosing_symbol scip-cap npm @test/features 1.2.3 test/library/Books#
//        relationship scip-cap npm @test/features 1.2.3 test/library/Price# type_definition
//             ^^^^^ reference scip-cap npm @test/features 1.2.3 test/library/Price#
//                 ⌃ enclosing_range_end scip-cap npm @test/features 1.2.3 test/library/Books#price.
//  ⌄ enclosing_range_start scip-cap npm @test/features 1.2.3 test/library/Books#currency.
    currency : Currency;
//  ^^^^^^^^ definition scip-cap npm @test/features 1.2.3 test/library/Books#currency.
//           kind Field
//           display_name currency
//           signature_documentation
//           > currency : Currency
//           enclosing_symbol scip-cap npm @test/features 1.2.3 test/library/Books#
//           relationship scip-cap npm @sap/cds . Currency# type_definition
//             ^^^^^^^^ reference scip-cap npm @sap/cds . Currency#
//                    ⌃ enclosing_range_end scip-cap npm @test/features 1.2.3 test/library/Books#currency.
//  ⌄ enclosing_range_start scip-cap npm @test/features 1.2.3 test/library/Books#status.
    status   : BookStatus default #available;
//  ^^^^^^ definition scip-cap npm @test/features 1.2.3 test/library/Books#status.
//         kind Field
//         display_name status
//         signature_documentation
//         > status : BookStatus
//         enclosing_symbol scip-cap npm @test/features 1.2.3 test/library/Books#
//         relationship scip-cap npm @test/features 1.2.3 test/library/BookStatus# type_definition
//             ^^^^^^^^^^ reference scip-cap npm @test/features 1.2.3 test/library/BookStatus#
//                                 ^^^^^^^^^ reference scip-cap npm @test/features 1.2.3 test/library/BookStatus#available.
//                                         ⌃ enclosing_range_end scip-cap npm @test/features 1.2.3 test/library/Books#status.
//  ⌄ enclosing_range_start scip-cap npm @test/features 1.2.3 test/library/Books#tags.
    tags     : many String;
//  ^^^^ definition scip-cap npm @test/features 1.2.3 test/library/Books#tags.
//       kind Field
//       display_name tags
//       signature_documentation
//       > tags : many String
//       enclosing_symbol scip-cap npm @test/features 1.2.3 test/library/Books#
//       relationship scip-cap npm @sap/cds . cds/String# type_definition
//                  ^^^^^^ reference scip-cap npm @sap/cds . cds/String#
//                       ⌃ enclosing_range_end scip-cap npm @test/features 1.2.3 test/library/Books#tags.
//  ⌄ enclosing_range_start scip-cap npm @test/features 1.2.3 test/library/Books#pages.
    pages    : Composition of many Pages on pages.book = $self;
//  ^^^^^ definition scip-cap npm @test/features 1.2.3 test/library/Books#pages.
//        kind Field
//        display_name pages
//        signature_documentation
//        > pages : Composition of many Pages on pages.book = $self
//        enclosing_symbol scip-cap npm @test/features 1.2.3 test/library/Books#
//        relationship scip-cap npm @test/features 1.2.3 test/library/Pages# type_definition
//                                 ^^^^^ reference scip-cap npm @test/features 1.2.3 test/library/Pages#
//                                          ^^^^^ reference scip-cap npm @test/features 1.2.3 test/library/Books#pages.
//                                                ^^^^ reference scip-cap npm @test/features 1.2.3 test/library/Pages#book.
//                                                           ⌃ enclosing_range_end scip-cap npm @test/features 1.2.3 test/library/Books#pages.
//  ⌄ enclosing_range_start scip-cap npm @test/features 1.2.3 test/library/Books#chapters.
    chapters : Composition of many {
//  ^^^^^^^^ definition scip-cap npm @test/features 1.2.3 test/library/Books#chapters.
//           kind Field
//           display_name chapters
//           signature_documentation
//           > chapters : Composition of many { key no : Integer; title : String; }
//           enclosing_symbol scip-cap npm @test/features 1.2.3 test/library/Books#
//    ⌄ enclosing_range_start scip-cap npm @test/features 1.2.3 test/library/Books#chapters.no.
      key no : Integer;
//        ^^ definition scip-cap npm @test/features 1.2.3 test/library/Books#chapters.no.
//           kind Field
//           display_name no
//           signature_documentation
//           > no : Integer
//           enclosing_symbol scip-cap npm @test/features 1.2.3 test/library/Books#chapters.
//           relationship scip-cap npm @sap/cds . cds/Integer# type_definition
//             ^^^^^^^ reference scip-cap npm @sap/cds . cds/Integer#
//                   ⌃ enclosing_range_end scip-cap npm @test/features 1.2.3 test/library/Books#chapters.no.
//    ⌄ enclosing_range_start scip-cap npm @test/features 1.2.3 test/library/Books#chapters.title.
      title  : String;
//    ^^^^^ definition scip-cap npm @test/features 1.2.3 test/library/Books#chapters.title.
//          kind Field
//          display_name title
//          signature_documentation
//          > title : String
//          enclosing_symbol scip-cap npm @test/features 1.2.3 test/library/Books#chapters.
//          relationship scip-cap npm @sap/cds . cds/String# type_definition
//             ^^^^^^ reference scip-cap npm @sap/cds . cds/String#
//                  ⌃ enclosing_range_end scip-cap npm @test/features 1.2.3 test/library/Books#chapters.title.
    };
//  ⌃ enclosing_range_end scip-cap npm @test/features 1.2.3 test/library/Books#chapters.
//  ⌄ enclosing_range_start scip-cap npm @test/features 1.2.3 test/library/Books#isLow.
    isLow    : Boolean = stock < 10;
//  ^^^^^ definition scip-cap npm @test/features 1.2.3 test/library/Books#isLow.
//        kind Field
//        display_name isLow
//        signature_documentation
//        > isLow : Boolean
//        enclosing_symbol scip-cap npm @test/features 1.2.3 test/library/Books#
//        relationship scip-cap npm @sap/cds . cds/Boolean# type_definition
//             ^^^^^^^ reference scip-cap npm @sap/cds . cds/Boolean#
//                       ^^^^^ reference scip-cap npm @test/features 1.2.3 test/library/Books#stock.
//                                ⌃ enclosing_range_end scip-cap npm @test/features 1.2.3 test/library/Books#isLow.
//  ⌄ enclosing_range_start scip-cap npm @test/features 1.2.3 test/library/Books#select.
    ![select] : String; // a delimited identifier
//  ^^^^^^^^^ definition scip-cap npm @test/features 1.2.3 test/library/Books#select.
//            kind Field
//            display_name select
//            signature_documentation
//            > ![select] : String
//            enclosing_symbol scip-cap npm @test/features 1.2.3 test/library/Books#
//            relationship scip-cap npm @sap/cds . cds/String# type_definition
//              ^^^^^^ reference scip-cap npm @sap/cds . cds/String#
//                   ⌃ enclosing_range_end scip-cap npm @test/features 1.2.3 test/library/Books#select.
  }
//⌃ enclosing_range_end scip-cap npm @test/features 1.2.3 test/library/Books#
  
//⌄ enclosing_range_start scip-cap npm @test/features 1.2.3 test/library/Authors#
  entity Authors : cuid {
//       ^^^^^^^ definition scip-cap npm @test/features 1.2.3 test/library/Authors#
//               kind Class
//               display_name Authors
//               signature_documentation
//               > entity Authors : cuid
//               relationship scip-cap npm @sap/cds . cuid# implementation
//                 ^^^^ reference scip-cap npm @sap/cds . cuid#
//  ⌄ enclosing_range_start scip-cap npm @test/features 1.2.3 test/library/Authors#name.
    name    : String(111);
//  ^^^^ definition scip-cap npm @test/features 1.2.3 test/library/Authors#name.
//       kind Field
//       display_name name
//       signature_documentation
//       > name : String(111)
//       enclosing_symbol scip-cap npm @test/features 1.2.3 test/library/Authors#
//       relationship scip-cap npm @sap/cds . cds/String# type_definition
//            ^^^^^^ reference scip-cap npm @sap/cds . cds/String#
//                      ⌃ enclosing_range_end scip-cap npm @test/features 1.2.3 test/library/Authors#name.
//  ⌄ enclosing_range_start scip-cap npm @test/features 1.2.3 test/library/Authors#address.
    address : Address;
//  ^^^^^^^ definition scip-cap npm @test/features 1.2.3 test/library/Authors#address.
//          kind Field
//          display_name address
//          signature_documentation
//          > address : Address
//          enclosing_symbol scip-cap npm @test/features 1.2.3 test/library/Authors#
//          relationship scip-cap npm @acme/reuse 2.0.0 acme/reuse/Address# type_definition
//            ^^^^^^^ reference scip-cap npm @acme/reuse 2.0.0 acme/reuse/Address#
//                  ⌃ enclosing_range_end scip-cap npm @test/features 1.2.3 test/library/Authors#address.
//  ⌄ enclosing_range_start scip-cap npm @test/features 1.2.3 test/library/Authors#born.
    born    : Date;
//  ^^^^ definition scip-cap npm @test/features 1.2.3 test/library/Authors#born.
//       kind Field
//       display_name born
//       signature_documentation
//       > born : Date
//       enclosing_symbol scip-cap npm @test/features 1.2.3 test/library/Authors#
//       relationship scip-cap npm @sap/cds . cds/Date# type_definition
//            ^^^^ reference scip-cap npm @sap/cds . cds/Date#
//               ⌃ enclosing_range_end scip-cap npm @test/features 1.2.3 test/library/Authors#born.
//  ⌄ enclosing_range_start scip-cap npm @test/features 1.2.3 test/library/Authors#books.
    books   : Association to many Books on books.author = $self;
//  ^^^^^ definition scip-cap npm @test/features 1.2.3 test/library/Authors#books.
//        kind Field
//        display_name books
//        signature_documentation
//        > books : Association to many Books on books.author = $self
//        enclosing_symbol scip-cap npm @test/features 1.2.3 test/library/Authors#
//        relationship scip-cap npm @test/features 1.2.3 test/library/Books# type_definition
//                                ^^^^^ reference scip-cap npm @test/features 1.2.3 test/library/Books#
//                                         ^^^^^ reference scip-cap npm @test/features 1.2.3 test/library/Authors#books.
//                                               ^^^^^^ reference scip-cap npm @test/features 1.2.3 test/library/Books#author.
//                                                            ⌃ enclosing_range_end scip-cap npm @test/features 1.2.3 test/library/Authors#books.
    /** Number of books in stock, computed. */
//  ⌄ enclosing_range_start scip-cap npm @test/features 1.2.3 test/library/Authors#bookCount.
    bookCount : Integer = (select count(*) from Books where author.ID = $self.ID);
//  ^^^^^^^^^ definition scip-cap npm @test/features 1.2.3 test/library/Authors#bookCount.
//            kind Field
//            display_name bookCount
//            signature_documentation
//            > bookCount : Integer
//            enclosing_symbol scip-cap npm @test/features 1.2.3 test/library/Authors#
//            documentation
//            > Number of books in stock, computed.
//            relationship scip-cap npm @sap/cds . cds/Integer# type_definition
//              ^^^^^^^ reference scip-cap npm @sap/cds . cds/Integer#
//                                              ^^^^^ reference scip-cap npm @test/features 1.2.3 test/library/Books#
//                                                          ^^^^^^ reference scip-cap npm @test/features 1.2.3 test/library/Books#author.
//                                                                 ^^ reference scip-cap npm @sap/cds . cuid#ID.
//                                                                              ⌃ enclosing_range_end scip-cap npm @test/features 1.2.3 test/library/Authors#bookCount.
  }
//⌃ enclosing_range_end scip-cap npm @test/features 1.2.3 test/library/Authors#
  
//⌄ enclosing_range_start scip-cap npm @test/features 1.2.3 test/library/Pages#
  entity Pages {
//       ^^^^^ definition scip-cap npm @test/features 1.2.3 test/library/Pages#
//             kind Class
//             display_name Pages
//             signature_documentation
//             > entity Pages
//  ⌄ enclosing_range_start scip-cap npm @test/features 1.2.3 test/library/Pages#book.
    key book : Association to Books;
//      ^^^^ definition scip-cap npm @test/features 1.2.3 test/library/Pages#book.
//           kind Field
//           display_name book
//           signature_documentation
//           > book : Association to Books
//           enclosing_symbol scip-cap npm @test/features 1.2.3 test/library/Pages#
//           relationship scip-cap npm @test/features 1.2.3 test/library/Books# type_definition
//                            ^^^^^ reference scip-cap npm @test/features 1.2.3 test/library/Books#
//                                ⌃ enclosing_range_end scip-cap npm @test/features 1.2.3 test/library/Pages#book.
//  ⌄ enclosing_range_start scip-cap npm @test/features 1.2.3 test/library/Pages#no.
    key no   : Integer;
//      ^^ definition scip-cap npm @test/features 1.2.3 test/library/Pages#no.
//         kind Field
//         display_name no
//         signature_documentation
//         > no : Integer
//         enclosing_symbol scip-cap npm @test/features 1.2.3 test/library/Pages#
//         relationship scip-cap npm @sap/cds . cds/Integer# type_definition
//             ^^^^^^^ reference scip-cap npm @sap/cds . cds/Integer#
//                   ⌃ enclosing_range_end scip-cap npm @test/features 1.2.3 test/library/Pages#no.
//  ⌄ enclosing_range_start scip-cap npm @test/features 1.2.3 test/library/Pages#text.
    text     : LargeString;
//  ^^^^ definition scip-cap npm @test/features 1.2.3 test/library/Pages#text.
//       kind Field
//       display_name text
//       signature_documentation
//       > text : LargeString
//       enclosing_symbol scip-cap npm @test/features 1.2.3 test/library/Pages#
//       relationship scip-cap npm @sap/cds . cds/LargeString# type_definition
//             ^^^^^^^^^^^ reference scip-cap npm @sap/cds . cds/LargeString#
//                       ⌃ enclosing_range_end scip-cap npm @test/features 1.2.3 test/library/Pages#text.
  }
//⌃ enclosing_range_end scip-cap npm @test/features 1.2.3 test/library/Pages#
  
//⌄ enclosing_range_start scip-cap npm @test/features 1.2.3 test/library/Genres#
  entity Genres : CodeList {
//       ^^^^^^ definition scip-cap npm @test/features 1.2.3 test/library/Genres#
//              kind Class
//              display_name Genres
//              signature_documentation
//              > entity Genres : CodeList
//              relationship scip-cap npm @sap/cds . sap/common/CodeList# implementation
//                ^^^^^^^^ reference scip-cap npm @sap/cds . sap/common/CodeList#
//  ⌄ enclosing_range_start scip-cap npm @test/features 1.2.3 test/library/Genres#ID.
    key ID   : Integer;
//      ^^ definition scip-cap npm @test/features 1.2.3 test/library/Genres#ID.
//         kind Field
//         display_name ID
//         signature_documentation
//         > ID : Integer
//         enclosing_symbol scip-cap npm @test/features 1.2.3 test/library/Genres#
//         relationship scip-cap npm @sap/cds . cds/Integer# type_definition
//             ^^^^^^^ reference scip-cap npm @sap/cds . cds/Integer#
//                   ⌃ enclosing_range_end scip-cap npm @test/features 1.2.3 test/library/Genres#ID.
//  ⌄ enclosing_range_start scip-cap npm @test/features 1.2.3 test/library/Genres#parent.
    parent   : Association to Genres;
//  ^^^^^^ definition scip-cap npm @test/features 1.2.3 test/library/Genres#parent.
//         kind Field
//         display_name parent
//         signature_documentation
//         > parent : Association to Genres
//         enclosing_symbol scip-cap npm @test/features 1.2.3 test/library/Genres#
//         relationship scip-cap npm @test/features 1.2.3 test/library/Genres# type_definition
//                            ^^^^^^ reference scip-cap npm @test/features 1.2.3 test/library/Genres#
//                                 ⌃ enclosing_range_end scip-cap npm @test/features 1.2.3 test/library/Genres#parent.
//  ⌄ enclosing_range_start scip-cap npm @test/features 1.2.3 test/library/Genres#children.
    children : Composition of many Genres on children.parent = $self;
//  ^^^^^^^^ definition scip-cap npm @test/features 1.2.3 test/library/Genres#children.
//           kind Field
//           display_name children
//           signature_documentation
//           > children : Composition of many Genres on children.parent = $self
//           enclosing_symbol scip-cap npm @test/features 1.2.3 test/library/Genres#
//           relationship scip-cap npm @test/features 1.2.3 test/library/Genres# type_definition
//                                 ^^^^^^ reference scip-cap npm @test/features 1.2.3 test/library/Genres#
//                                           ^^^^^^^^ reference scip-cap npm @test/features 1.2.3 test/library/Genres#children.
//                                                    ^^^^^^ reference scip-cap npm @test/features 1.2.3 test/library/Genres#parent.
//                                                                 ⌃ enclosing_range_end scip-cap npm @test/features 1.2.3 test/library/Genres#children.
  }
//⌃ enclosing_range_end scip-cap npm @test/features 1.2.3 test/library/Genres#
  
//⌄ enclosing_range_start scip-cap npm @test/features 1.2.3 test/library/Price#
  type Price : Decimal(9, 2);
//     ^^^^^ definition scip-cap npm @test/features 1.2.3 test/library/Price#
//           kind TypeAlias
//           display_name Price
//           signature_documentation
//           > type Price : Decimal(9, 2)
//           relationship scip-cap npm @sap/cds . cds/Decimal# type_definition
//             ^^^^^^^ reference scip-cap npm @sap/cds . cds/Decimal#
//                          ⌃ enclosing_range_end scip-cap npm @test/features 1.2.3 test/library/Price#
  
//⌄ enclosing_range_start scip-cap npm @test/features 1.2.3 test/library/BookStatus#
  type BookStatus : String enum {
//     ^^^^^^^^^^ definition scip-cap npm @test/features 1.2.3 test/library/BookStatus#
//                kind Enum
//                display_name BookStatus
//                signature_documentation
//                > type BookStatus : String enum { available = 'A'; /** Lent to someone. */ lent = 'L'; lost; }
//                relationship scip-cap npm @sap/cds . cds/String# type_definition
//                  ^^^^^^ reference scip-cap npm @sap/cds . cds/String#
//  ⌄ enclosing_range_start scip-cap npm @test/features 1.2.3 test/library/BookStatus#available.
    available = 'A';
//  ^^^^^^^^^ definition scip-cap npm @test/features 1.2.3 test/library/BookStatus#available.
//            kind EnumMember
//            display_name available
//            signature_documentation
//            > available = 'A'
//            enclosing_symbol scip-cap npm @test/features 1.2.3 test/library/BookStatus#
//                ⌃ enclosing_range_end scip-cap npm @test/features 1.2.3 test/library/BookStatus#available.
    /** Lent to someone. */
//  ⌄ enclosing_range_start scip-cap npm @test/features 1.2.3 test/library/BookStatus#lent.
    lent      = 'L';
//  ^^^^ definition scip-cap npm @test/features 1.2.3 test/library/BookStatus#lent.
//       kind EnumMember
//       display_name lent
//       signature_documentation
//       > lent = 'L'
//       enclosing_symbol scip-cap npm @test/features 1.2.3 test/library/BookStatus#
//       documentation
//       > Lent to someone.
//                ⌃ enclosing_range_end scip-cap npm @test/features 1.2.3 test/library/BookStatus#lent.
    lost;
//  ^^^^ definition scip-cap npm @test/features 1.2.3 test/library/BookStatus#lost.
//       kind EnumMember
//       display_name lost
//       signature_documentation
//       > lost
//       enclosing_symbol scip-cap npm @test/features 1.2.3 test/library/BookStatus#
  }
//⌃ enclosing_range_end scip-cap npm @test/features 1.2.3 test/library/BookStatus#
  
//⌄ enclosing_range_start scip-cap npm @test/features 1.2.3 test/library/Dimensions#
  type Dimensions {
//     ^^^^^^^^^^ definition scip-cap npm @test/features 1.2.3 test/library/Dimensions#
//                kind Struct
//                display_name Dimensions
//                signature_documentation
//                > type Dimensions
//  ⌄ enclosing_range_start scip-cap npm @test/features 1.2.3 test/library/Dimensions#height.
    height : Decimal;
//  ^^^^^^ definition scip-cap npm @test/features 1.2.3 test/library/Dimensions#height.
//         kind Field
//         display_name height
//         signature_documentation
//         > height : Decimal
//         enclosing_symbol scip-cap npm @test/features 1.2.3 test/library/Dimensions#
//         relationship scip-cap npm @sap/cds . cds/Decimal# type_definition
//           ^^^^^^^ reference scip-cap npm @sap/cds . cds/Decimal#
//                 ⌃ enclosing_range_end scip-cap npm @test/features 1.2.3 test/library/Dimensions#height.
//  ⌄ enclosing_range_start scip-cap npm @test/features 1.2.3 test/library/Dimensions#width.
    width  : Decimal;
//  ^^^^^ definition scip-cap npm @test/features 1.2.3 test/library/Dimensions#width.
//        kind Field
//        display_name width
//        signature_documentation
//        > width : Decimal
//        enclosing_symbol scip-cap npm @test/features 1.2.3 test/library/Dimensions#
//        relationship scip-cap npm @sap/cds . cds/Decimal# type_definition
//           ^^^^^^^ reference scip-cap npm @sap/cds . cds/Decimal#
//                 ⌃ enclosing_range_end scip-cap npm @test/features 1.2.3 test/library/Dimensions#width.
//  ⌄ enclosing_range_start scip-cap npm @test/features 1.2.3 test/library/Dimensions#unit.
    unit   : String(3);
//  ^^^^ definition scip-cap npm @test/features 1.2.3 test/library/Dimensions#unit.
//       kind Field
//       display_name unit
//       signature_documentation
//       > unit : String(3)
//       enclosing_symbol scip-cap npm @test/features 1.2.3 test/library/Dimensions#
//       relationship scip-cap npm @sap/cds . cds/String# type_definition
//           ^^^^^^ reference scip-cap npm @sap/cds . cds/String#
//                   ⌃ enclosing_range_end scip-cap npm @test/features 1.2.3 test/library/Dimensions#unit.
  }
//⌃ enclosing_range_end scip-cap npm @test/features 1.2.3 test/library/Dimensions#
  
//⌄ enclosing_range_start scip-cap npm @test/features 1.2.3 test/library/Measured#
  aspect Measured {
//       ^^^^^^^^ definition scip-cap npm @test/features 1.2.3 test/library/Measured#
//                kind Mixin
//                display_name Measured
//                signature_documentation
//                > aspect Measured
//  ⌄ enclosing_range_start scip-cap npm @test/features 1.2.3 test/library/Measured#dimensions.
    dimensions : Dimensions;
//  ^^^^^^^^^^ definition scip-cap npm @test/features 1.2.3 test/library/Measured#dimensions.
//             kind Field
//             display_name dimensions
//             signature_documentation
//             > dimensions : Dimensions
//             enclosing_symbol scip-cap npm @test/features 1.2.3 test/library/Measured#
//             relationship scip-cap npm @test/features 1.2.3 test/library/Dimensions# type_definition
//               ^^^^^^^^^^ reference scip-cap npm @test/features 1.2.3 test/library/Dimensions#
//                        ⌃ enclosing_range_end scip-cap npm @test/features 1.2.3 test/library/Measured#dimensions.
//  ⌄ enclosing_range_start scip-cap npm @test/features 1.2.3 test/library/Measured#weight.
    weight     : type of Dimensions:height;
//  ^^^^^^ definition scip-cap npm @test/features 1.2.3 test/library/Measured#weight.
//         kind Field
//         display_name weight
//         signature_documentation
//         > weight : type of Dimensions:height
//         enclosing_symbol scip-cap npm @test/features 1.2.3 test/library/Measured#
//                       ^^^^^^^^^^ reference scip-cap npm @test/features 1.2.3 test/library/Dimensions#
//                                  ^^^^^^ reference scip-cap npm @test/features 1.2.3 test/library/Dimensions#height.
//                                       ⌃ enclosing_range_end scip-cap npm @test/features 1.2.3 test/library/Measured#weight.
  }
//⌃ enclosing_range_end scip-cap npm @test/features 1.2.3 test/library/Measured#
  
  extend Books with Measured;
//       ^^^^^ reference scip-cap npm @test/features 1.2.3 test/library/Books#
//                  ^^^^^^^^ reference scip-cap npm @test/features 1.2.3 test/library/Measured#
  
  extend Authors with {
//       ^^^^^^^ reference scip-cap npm @test/features 1.2.3 test/library/Authors#
//  ⌄ enclosing_range_start scip-cap npm @test/features 1.2.3 test/library/Authors#nickname.
    @title: '{i18n>Nickname}'
//   ^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . Label.
//                 ^^^^^^^^ reference scip-cap npm @test/features 1.2.3 i18n:Nickname.
    nickname : String;
//  ^^^^^^^^ definition scip-cap npm @test/features 1.2.3 test/library/Authors#nickname.
//           kind Field
//           display_name nickname
//           signature_documentation
//           > nickname : String
//           enclosing_symbol scip-cap npm @test/features 1.2.3 test/library/Authors#
//           documentation
//           > @title: Nickname
//           relationship scip-cap npm @sap/cds . cds/String# type_definition
//             ^^^^^^ reference scip-cap npm @sap/cds . cds/String#
//                  ⌃ enclosing_range_end scip-cap npm @test/features 1.2.3 test/library/Authors#nickname.
  }
  
//⌄ enclosing_range_start scip-cap npm @test/features 1.2.3 test/library/library/views/
  context library.views {
//        ^^^^^^^ reference scip-cap npm @test/features 1.2.3 test/library/library/
//                ^^^^^ definition scip-cap npm @test/features 1.2.3 test/library/library/views/
//                      kind Namespace
//                      display_name views
//                      signature_documentation
//                      > context library.views
//  ⌄ enclosing_range_start scip-cap npm @test/features 1.2.3 test/library/library/views/AuthorsByYear#
    @cds.persistence.exists
//                       ⌄ enclosing_range_start scip-cap npm @test/features 1.2.3 test/library/library/views/AuthorsByYear#(year)
    entity AuthorsByYear(year : Integer) as select from Authors {
//         ^^^^^^^^^^^^^ definition scip-cap npm @test/features 1.2.3 test/library/library/views/AuthorsByYear#
//                       kind Class
//                       display_name AuthorsByYear
//                       signature_documentation
//                       > entity AuthorsByYear(year : Integer) as select from Authors { key ID, name, born } where born > :year
//                       enclosing_symbol scip-cap npm @test/features 1.2.3 test/library/library/views/
//                       relationship scip-cap npm @test/features 1.2.3 test/library/Authors# reference
//                       ^^^^ definition scip-cap npm @test/features 1.2.3 test/library/library/views/AuthorsByYear#(year)
//                            kind Parameter
//                            display_name year
//                            signature_documentation
//                            > year : Integer
//                            enclosing_symbol scip-cap npm @test/features 1.2.3 test/library/library/views/AuthorsByYear#
//                            relationship scip-cap npm @sap/cds . cds/Integer# type_definition
//                              ^^^^^^^ reference scip-cap npm @sap/cds . cds/Integer#
//                                                      ^^^^^^^ reference scip-cap npm @test/features 1.2.3 test/library/Authors#
//                                    ⌃ enclosing_range_end scip-cap npm @test/features 1.2.3 test/library/library/views/AuthorsByYear#(year)
      key ID, name, born
//        ^^ reference scip-cap npm @sap/cds . cuid#ID.
//            ^^^^ reference scip-cap npm @test/features 1.2.3 test/library/Authors#name.
//                  ^^^^ reference scip-cap npm @test/features 1.2.3 test/library/Authors#born.
    } where born > :year;
//          ^^^^ reference scip-cap npm @test/features 1.2.3 test/library/Authors#born.
//                  ^^^^ reference scip-cap npm @test/features 1.2.3 test/library/library/views/AuthorsByYear#(year)
//                      ⌃ enclosing_range_end scip-cap npm @test/features 1.2.3 test/library/library/views/AuthorsByYear#
  
//  ⌄ enclosing_range_start scip-cap npm @test/features 1.2.3 test/library/library/views/BooksWithAuthors#
    view BooksWithAuthors as select from Books as b
//       ^^^^^^^^^^^^^^^^ definition scip-cap npm @test/features 1.2.3 test/library/library/views/BooksWithAuthors#
//                        kind Class
//                        display_name BooksWithAuthors
//                        signature_documentation
//                        > view BooksWithAuthors as select from Books as b left join Authors as a on b.author.ID = a.ID { key b.ID, b.title, a.name as authorName, b.author_ID, b.stock * 2 as doubled : Integer, case when b.stock > 100 then 'many' else 'few' end as amount : String } where exists b.pages[no > 1] and b.genre.name like '%novel%' order by authorName
//                        enclosing_symbol scip-cap npm @test/features 1.2.3 test/library/library/views/
//                        relationship scip-cap npm @test/features 1.2.3 test/library/Books# reference
//                                       ^^^^^ reference scip-cap npm @test/features 1.2.3 test/library/Books#
//                                                ^ reference scip-cap npm @test/features 1.2.3 test/library/Books#
      left join Authors as a on b.author.ID = a.ID
//              ^^^^^^^ reference scip-cap npm @test/features 1.2.3 test/library/Authors#
//                         ^ reference scip-cap npm @test/features 1.2.3 test/library/Authors#
//                              ^ reference scip-cap npm @test/features 1.2.3 test/library/Books#
//                                ^^^^^^ reference scip-cap npm @test/features 1.2.3 test/library/Books#author.
//                                       ^^ reference scip-cap npm @sap/cds . cuid#ID.
//                                            ^ reference scip-cap npm @test/features 1.2.3 test/library/Authors#
//                                              ^^ reference scip-cap npm @sap/cds . cuid#ID.
    {
//    ⌄ enclosing_range_start scip-cap npm @test/features 1.2.3 test/library/library/views/BooksWithAuthors#ID.
      key b.ID,
//        ^ reference scip-cap npm @test/features 1.2.3 test/library/Books#
//          ^^ reference scip-cap npm @sap/cds . cuid#ID.
//          ^^ definition scip-cap npm @test/features 1.2.3 test/library/library/views/BooksWithAuthors#ID.
//             kind Field
//             display_name ID
//             signature_documentation
//             > key b.ID
//             enclosing_symbol scip-cap npm @test/features 1.2.3 test/library/library/views/BooksWithAuthors#
//             relationship scip-cap npm @sap/cds . cuid#ID. reference
//           ⌃ enclosing_range_end scip-cap npm @test/features 1.2.3 test/library/library/views/BooksWithAuthors#ID.
//    ⌄ enclosing_range_start scip-cap npm @test/features 1.2.3 test/library/library/views/BooksWithAuthors#title.
      b.title,
//    ^ reference scip-cap npm @test/features 1.2.3 test/library/Books#
//      ^^^^^ reference scip-cap npm @test/features 1.2.3 test/library/Books#title.
//      ^^^^^ definition scip-cap npm @test/features 1.2.3 test/library/library/views/BooksWithAuthors#title.
//            kind Field
//            display_name title
//            signature_documentation
//            > b.title
//            enclosing_symbol scip-cap npm @test/features 1.2.3 test/library/library/views/BooksWithAuthors#
//            relationship scip-cap npm @test/features 1.2.3 test/library/Books#title. reference
//          ⌃ enclosing_range_end scip-cap npm @test/features 1.2.3 test/library/library/views/BooksWithAuthors#title.
//    ⌄ enclosing_range_start scip-cap npm @test/features 1.2.3 test/library/library/views/BooksWithAuthors#authorName.
      a.name as authorName,
//    ^ reference scip-cap npm @test/features 1.2.3 test/library/Authors#
//      ^^^^ reference scip-cap npm @test/features 1.2.3 test/library/Authors#name.
//              ^^^^^^^^^^ definition scip-cap npm @test/features 1.2.3 test/library/library/views/BooksWithAuthors#authorName.
//                         kind Field
//                         display_name authorName
//                         signature_documentation
//                         > a.name as authorName
//                         enclosing_symbol scip-cap npm @test/features 1.2.3 test/library/library/views/BooksWithAuthors#
//                         relationship scip-cap npm @test/features 1.2.3 test/library/Authors#name. reference
//                       ⌃ enclosing_range_end scip-cap npm @test/features 1.2.3 test/library/library/views/BooksWithAuthors#authorName.
//    ⌄ enclosing_range_start scip-cap npm @test/features 1.2.3 test/library/library/views/BooksWithAuthors#author_ID.
      b.author_ID,
//    ^ reference scip-cap npm @test/features 1.2.3 test/library/Books#
//      ^^^^^^ reference scip-cap npm @test/features 1.2.3 test/library/Books#author.
//      ^^^^^^^^^ definition scip-cap npm @test/features 1.2.3 test/library/library/views/BooksWithAuthors#author_ID.
//                kind Field
//                display_name author_ID
//                signature_documentation
//                > b.author_ID
//                enclosing_symbol scip-cap npm @test/features 1.2.3 test/library/library/views/BooksWithAuthors#
//                relationship scip-cap npm @sap/cds . cuid#ID. reference
//             ^^ reference scip-cap npm @sap/cds . cuid#ID.
//              ⌃ enclosing_range_end scip-cap npm @test/features 1.2.3 test/library/library/views/BooksWithAuthors#author_ID.
//    ⌄ enclosing_range_start scip-cap npm @test/features 1.2.3 test/library/library/views/BooksWithAuthors#doubled.
      b.stock * 2 as doubled : Integer,
//    ^ reference scip-cap npm @test/features 1.2.3 test/library/Books#
//      ^^^^^ reference scip-cap npm @test/features 1.2.3 test/library/Books#stock.
//                   ^^^^^^^ definition scip-cap npm @test/features 1.2.3 test/library/library/views/BooksWithAuthors#doubled.
//                           kind Field
//                           display_name doubled
//                           signature_documentation
//                           > b.stock * 2 as doubled
//                           enclosing_symbol scip-cap npm @test/features 1.2.3 test/library/library/views/BooksWithAuthors#
//                           relationship scip-cap npm @sap/cds . cds/Integer# type_definition
//                             ^^^^^^^ reference scip-cap npm @sap/cds . cds/Integer#
//                         ⌃ enclosing_range_end scip-cap npm @test/features 1.2.3 test/library/library/views/BooksWithAuthors#doubled.
//    ⌄ enclosing_range_start scip-cap npm @test/features 1.2.3 test/library/library/views/BooksWithAuthors#amount.
      case when b.stock > 100 then 'many' else 'few' end as amount : String
//              ^ reference scip-cap npm @test/features 1.2.3 test/library/Books#
//                ^^^^^ reference scip-cap npm @test/features 1.2.3 test/library/Books#stock.
//                                                          ^^^^^^ definition scip-cap npm @test/features 1.2.3 test/library/library/views/BooksWithAuthors#amount.
//                                                                 kind Field
//                                                                 display_name amount
//                                                                 signature_documentation
//                                                                 > case when b.stock > 100 then 'many' else 'few' end as amount
//                                                                 enclosing_symbol scip-cap npm @test/features 1.2.3 test/library/library/views/BooksWithAuthors#
//                                                                 relationship scip-cap npm @sap/cds . cds/String# type_definition
//                                                                   ^^^^^^ reference scip-cap npm @sap/cds . cds/String#
//                                                               ⌃ enclosing_range_end scip-cap npm @test/features 1.2.3 test/library/library/views/BooksWithAuthors#amount.
    } where exists b.pages[no > 1] and b.genre.name like '%novel%'
//                 ^ reference scip-cap npm @test/features 1.2.3 test/library/Books#
//                   ^^^^^ reference scip-cap npm @test/features 1.2.3 test/library/Books#pages.
//                         ^^ reference scip-cap npm @test/features 1.2.3 test/library/Pages#no.
//                                     ^ reference scip-cap npm @test/features 1.2.3 test/library/Books#
//                                       ^^^^^ reference scip-cap npm @test/features 1.2.3 test/library/Books#genre.
//                                             ^^^^ reference scip-cap npm @sap/cds . sap/common/CodeList#name.
      order by authorName;
//             ^^^^^^^^^^ reference scip-cap npm @test/features 1.2.3 test/library/library/views/BooksWithAuthors#authorName.
//                       ⌃ enclosing_range_end scip-cap npm @test/features 1.2.3 test/library/library/views/BooksWithAuthors#
  }
//⌃ enclosing_range_end scip-cap npm @test/features 1.2.3 test/library/library/views/
  
