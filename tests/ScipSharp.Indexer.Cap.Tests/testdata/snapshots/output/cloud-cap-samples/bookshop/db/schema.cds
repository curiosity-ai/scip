  using { Currency, managed, sap } from '@sap/cds/common';
//        ^^^^^^^^ reference scip-cap npm @sap/cds . Currency#
//                  ^^^^^^^ reference scip-cap npm @sap/cds . managed#
//                           ^^^ reference scip-cap npm @sap/cds . sap/
//⌄ enclosing_range_start scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/
  namespace sap.capire.bookshop;
//          ^^^^^^^^^^^^^^^^^^^ definition scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/
//                              kind Namespace
//                              display_name bookshop
//                             ⌃ enclosing_range_end scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/
  
//⌄ enclosing_range_start scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Books#
  entity Books : managed {
//       ^^^^^ definition scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Books#
//             kind Class
//             display_name Books
//             signature_documentation
//             > entity Books : managed
//             relationship scip-cap npm @sap/cds . managed# implementation
//               ^^^^^^^ reference scip-cap npm @sap/cds . managed#
//  ⌄ enclosing_range_start scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Books#ID.
    key ID   : Integer;
//      ^^ definition scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Books#ID.
//         kind Field
//         display_name ID
//         signature_documentation
//         > ID : Integer
//         enclosing_symbol scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Books#
//         relationship scip-cap npm @sap/cds . cds/Integer# type_definition
//             ^^^^^^^ reference scip-cap npm @sap/cds . cds/Integer#
//                   ⌃ enclosing_range_end scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Books#ID.
//  ⌄ enclosing_range_start scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Books#title.
    title    : localized String(111)  @mandatory;
//  ^^^^^ definition scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Books#title.
//        kind Field
//        display_name title
//        signature_documentation
//        > title : localized String(111)
//        enclosing_symbol scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Books#
//        relationship scip-cap npm @sap/cds . cds/String# type_definition
//                       ^^^^^^ reference scip-cap npm @sap/cds . cds/String#
//                                     ^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . FieldControl.
//                                             ⌃ enclosing_range_end scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Books#title.
//  ⌄ enclosing_range_start scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Books#descr.
    descr    : localized String(1111);
//  ^^^^^ definition scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Books#descr.
//        kind Field
//        display_name descr
//        signature_documentation
//        > descr : localized String(1111)
//        enclosing_symbol scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Books#
//        relationship scip-cap npm @sap/cds . cds/String# type_definition
//                       ^^^^^^ reference scip-cap npm @sap/cds . cds/String#
//                                  ⌃ enclosing_range_end scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Books#descr.
//  ⌄ enclosing_range_start scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Books#author.
    author   : Association to Authors @mandatory;
//  ^^^^^^ definition scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Books#author.
//         kind Field
//         display_name author
//         signature_documentation
//         > author : Association to Authors
//         enclosing_symbol scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Books#
//         relationship scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Authors# type_definition
//                            ^^^^^^^ reference scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Authors#
//                                     ^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . FieldControl.
//                                             ⌃ enclosing_range_end scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Books#author.
//  ⌄ enclosing_range_start scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Books#genre.
    genre    : Association to Genres;
//  ^^^^^ definition scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Books#genre.
//        kind Field
//        display_name genre
//        signature_documentation
//        > genre : Association to Genres
//        enclosing_symbol scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Books#
//        relationship scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Genres# type_definition
//                            ^^^^^^ reference scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Genres#
//                                 ⌃ enclosing_range_end scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Books#genre.
//  ⌄ enclosing_range_start scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Books#stock.
    stock    : Integer;
//  ^^^^^ definition scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Books#stock.
//        kind Field
//        display_name stock
//        signature_documentation
//        > stock : Integer
//        enclosing_symbol scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Books#
//        relationship scip-cap npm @sap/cds . cds/Integer# type_definition
//             ^^^^^^^ reference scip-cap npm @sap/cds . cds/Integer#
//                   ⌃ enclosing_range_end scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Books#stock.
//  ⌄ enclosing_range_start scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Books#price.
    price    : Price;
//  ^^^^^ definition scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Books#price.
//        kind Field
//        display_name price
//        signature_documentation
//        > price : Price
//        enclosing_symbol scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Books#
//        relationship scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Price# type_definition
//             ^^^^^ reference scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Price#
//                 ⌃ enclosing_range_end scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Books#price.
//  ⌄ enclosing_range_start scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Books#currency.
    currency : Currency;
//  ^^^^^^^^ definition scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Books#currency.
//           kind Field
//           display_name currency
//           signature_documentation
//           > currency : Currency
//           enclosing_symbol scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Books#
//           relationship scip-cap npm @sap/cds . Currency# type_definition
//             ^^^^^^^^ reference scip-cap npm @sap/cds . Currency#
//                    ⌃ enclosing_range_end scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Books#currency.
//  ⌄ enclosing_range_start scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Books#image.
//                         ⌄ enclosing_range_start scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Books#image.`@Org.OData.Core.V1.MediaType`.
    image    : LargeBinary @Core.MediaType: 'image/png';
//  ^^^^^ definition scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Books#image.
//        kind Field
//        display_name image
//        signature_documentation
//        > image : LargeBinary
//        enclosing_symbol scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Books#
//        relationship scip-cap npm @sap/cds . cds/LargeBinary# type_definition
//             ^^^^^^^^^^^ reference scip-cap npm @sap/cds . cds/LargeBinary#
//                          ^^^^^^^^^^^^^^ reference scip-odata odata Org.OData.Core.V1 . MediaType.
//                          ^^^^^^^^^^^^^^ definition scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Books#image.`@Org.OData.Core.V1.MediaType`.
//                                         kind Property
//                                         display_name @MediaType
//                                         enclosing_symbol scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Books#image.
//                                         documentation
//                                         > Annotation `@Org.OData.Core.V1.MediaType`
//                                         relationship scip-odata odata Org.OData.Core.V1 . MediaType. reference
//                                                    ⌃ enclosing_range_end scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Books#image.
//                                                    ⌃ enclosing_range_end scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Books#image.`@Org.OData.Core.V1.MediaType`.
  }
//⌃ enclosing_range_end scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Books#
  
//⌄ enclosing_range_start scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Authors#
  entity Authors : managed {
//       ^^^^^^^ definition scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Authors#
//               kind Class
//               display_name Authors
//               signature_documentation
//               > entity Authors : managed
//               relationship scip-cap npm @sap/cds . managed# implementation
//                 ^^^^^^^ reference scip-cap npm @sap/cds . managed#
//  ⌄ enclosing_range_start scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Authors#ID.
    key ID       : Integer;
//      ^^ definition scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Authors#ID.
//         kind Field
//         display_name ID
//         signature_documentation
//         > ID : Integer
//         enclosing_symbol scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Authors#
//         relationship scip-cap npm @sap/cds . cds/Integer# type_definition
//                 ^^^^^^^ reference scip-cap npm @sap/cds . cds/Integer#
//                       ⌃ enclosing_range_end scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Authors#ID.
//  ⌄ enclosing_range_start scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Authors#name.
    name         : String(111) @mandatory;
//  ^^^^ definition scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Authors#name.
//       kind Field
//       display_name name
//       signature_documentation
//       > name : String(111)
//       enclosing_symbol scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Authors#
//       relationship scip-cap npm @sap/cds . cds/String# type_definition
//                 ^^^^^^ reference scip-cap npm @sap/cds . cds/String#
//                              ^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . FieldControl.
//                                      ⌃ enclosing_range_end scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Authors#name.
//  ⌄ enclosing_range_start scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Authors#dateOfBirth.
    dateOfBirth  : Date;
//  ^^^^^^^^^^^ definition scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Authors#dateOfBirth.
//              kind Field
//              display_name dateOfBirth
//              signature_documentation
//              > dateOfBirth : Date
//              enclosing_symbol scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Authors#
//              relationship scip-cap npm @sap/cds . cds/Date# type_definition
//                 ^^^^ reference scip-cap npm @sap/cds . cds/Date#
//                    ⌃ enclosing_range_end scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Authors#dateOfBirth.
//  ⌄ enclosing_range_start scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Authors#dateOfDeath.
    dateOfDeath  : Date;
//  ^^^^^^^^^^^ definition scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Authors#dateOfDeath.
//              kind Field
//              display_name dateOfDeath
//              signature_documentation
//              > dateOfDeath : Date
//              enclosing_symbol scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Authors#
//              relationship scip-cap npm @sap/cds . cds/Date# type_definition
//                 ^^^^ reference scip-cap npm @sap/cds . cds/Date#
//                    ⌃ enclosing_range_end scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Authors#dateOfDeath.
//  ⌄ enclosing_range_start scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Authors#placeOfBirth.
    placeOfBirth : String;
//  ^^^^^^^^^^^^ definition scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Authors#placeOfBirth.
//               kind Field
//               display_name placeOfBirth
//               signature_documentation
//               > placeOfBirth : String
//               enclosing_symbol scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Authors#
//               relationship scip-cap npm @sap/cds . cds/String# type_definition
//                 ^^^^^^ reference scip-cap npm @sap/cds . cds/String#
//                      ⌃ enclosing_range_end scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Authors#placeOfBirth.
//  ⌄ enclosing_range_start scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Authors#placeOfDeath.
    placeOfDeath : String;
//  ^^^^^^^^^^^^ definition scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Authors#placeOfDeath.
//               kind Field
//               display_name placeOfDeath
//               signature_documentation
//               > placeOfDeath : String
//               enclosing_symbol scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Authors#
//               relationship scip-cap npm @sap/cds . cds/String# type_definition
//                 ^^^^^^ reference scip-cap npm @sap/cds . cds/String#
//                      ⌃ enclosing_range_end scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Authors#placeOfDeath.
//  ⌄ enclosing_range_start scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Authors#books.
    books        : Association to many Books on books.author = $self;
//  ^^^^^ definition scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Authors#books.
//        kind Field
//        display_name books
//        signature_documentation
//        > books : Association to many Books on books.author = $self
//        enclosing_symbol scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Authors#
//        relationship scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Books# type_definition
//                                     ^^^^^ reference scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Books#
//                                              ^^^^^ reference scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Authors#books.
//                                                    ^^^^^^ reference scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Books#author.
//                                                                 ⌃ enclosing_range_end scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Authors#books.
  }
//⌃ enclosing_range_end scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Authors#
  
  /** Hierarchically organized Code List for Genres */
//⌄ enclosing_range_start scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Genres#
  entity Genres : sap.common.CodeList {
//       ^^^^^^ definition scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Genres#
//              kind Class
//              display_name Genres
//              signature_documentation
//              > entity Genres : sap.common.CodeList
//              documentation
//              > Hierarchically organized Code List for Genres
//              relationship scip-cap npm @sap/cds . sap/common/CodeList# implementation
//                ^^^ reference scip-cap npm @sap/cds . sap/
//                    ^^^^^^ reference scip-cap npm @sap/cds . sap/common/
//                           ^^^^^^^^ reference scip-cap npm @sap/cds . sap/common/CodeList#
//  ⌄ enclosing_range_start scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Genres#ID.
    key ID   : UUID;
//      ^^ definition scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Genres#ID.
//         kind Field
//         display_name ID
//         signature_documentation
//         > ID : UUID
//         enclosing_symbol scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Genres#
//         relationship scip-cap npm @sap/cds . cds/UUID# type_definition
//             ^^^^ reference scip-cap npm @sap/cds . cds/UUID#
//                ⌃ enclosing_range_end scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Genres#ID.
//  ⌄ enclosing_range_start scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Genres#parent.
    parent   : Association to Genres;
//  ^^^^^^ definition scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Genres#parent.
//         kind Field
//         display_name parent
//         signature_documentation
//         > parent : Association to Genres
//         enclosing_symbol scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Genres#
//         relationship scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Genres# type_definition
//                            ^^^^^^ reference scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Genres#
//                                 ⌃ enclosing_range_end scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Genres#parent.
//  ⌄ enclosing_range_start scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Genres#children.
    children : Composition of many Genres on children.parent = $self;
//  ^^^^^^^^ definition scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Genres#children.
//           kind Field
//           display_name children
//           signature_documentation
//           > children : Composition of many Genres on children.parent = $self
//           enclosing_symbol scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Genres#
//           relationship scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Genres# type_definition
//                                 ^^^^^^ reference scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Genres#
//                                           ^^^^^^^^ reference scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Genres#children.
//                                                    ^^^^^^ reference scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Genres#parent.
//                                                                 ⌃ enclosing_range_end scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Genres#children.
  }
//⌃ enclosing_range_end scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Genres#
  
//⌄ enclosing_range_start scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Price#
  type Price : Decimal(9,2);
//     ^^^^^ definition scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Price#
//           kind TypeAlias
//           display_name Price
//           signature_documentation
//           > type Price : Decimal(9,2)
//           relationship scip-cap npm @sap/cds . cds/Decimal# type_definition
//             ^^^^^^^ reference scip-cap npm @sap/cds . cds/Decimal#
//                         ⌃ enclosing_range_end scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Price#
  
  
  // ------------------------------------------------------------------
  // temporary workaround for reuse in fiori sample and hana deployment
  annotate Books with @fiori.draft.enabled;
//         ^^^^^ reference scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Books#
  
