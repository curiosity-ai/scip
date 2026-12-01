  using { test.library as lib } from '../db/schema';
//        ^^^^ reference scip-cap npm @test/features 1.2.3 test/
//             ^^^^^^^ reference scip-cap npm @test/features 1.2.3 test/library/
//                        ^^^ reference scip-cap npm @test/features 1.2.3 test/library/
  
//⌄ enclosing_range_start scip-cap npm @test/features 1.2.3 CatalogService/
  @path: '/catalog'
  service CatalogService {
//        ^^^^^^^^^^^^^^ definition scip-cap npm @test/features 1.2.3 CatalogService/
//                       kind Interface
//                       display_name CatalogService
//                       signature_documentation
//                       > service CatalogService
    /** Books for browsing. */
//  ⌄ enclosing_range_start scip-cap npm @test/features 1.2.3 CatalogService/Books#
    @readonly entity Books as projection on lib.Books {
//   ^^^^^^^^ reference scip-odata odata Org.OData.Capabilities.V1 . InsertRestrictions.
//   ^^^^^^^^ reference scip-odata odata Org.OData.Capabilities.V1 . UpdateRestrictions.
//   ^^^^^^^^ reference scip-odata odata Org.OData.Capabilities.V1 . DeleteRestrictions.
//                   ^^^^^ definition scip-cap npm @test/features 1.2.3 CatalogService/Books#
//                         kind Class
//                         display_name Books
//                         signature_documentation
//                         > entity Books as projection on lib.Books { *, author.name as authorName, genre : redirected to Genres, author as writer { name, born } } excluding { descr, createdBy }
//                         enclosing_symbol scip-cap npm @test/features 1.2.3 CatalogService/
//                         documentation
//                         > Books for browsing.
//                         relationship scip-cap npm @test/features 1.2.3 test/library/Books# reference
//                         relationship scip-odata odata CatalogService . Books# reference
//                         relationship scip-odata odata CatalogService . EntityContainer#Books. reference
//                                          ^^^ reference scip-cap npm @test/features 1.2.3 test/library/
//                                              ^^^^^ reference scip-cap npm @test/features 1.2.3 test/library/Books#
      *,
//    ⌄ enclosing_range_start scip-cap npm @test/features 1.2.3 CatalogService/Books#authorName.
      author.name as authorName,
//    ^^^^^^ reference scip-cap npm @test/features 1.2.3 test/library/Books#author.
//           ^^^^ reference scip-cap npm @test/features 1.2.3 test/library/Authors#name.
//                   ^^^^^^^^^^ definition scip-cap npm @test/features 1.2.3 CatalogService/Books#authorName.
//                              kind Field
//                              display_name authorName
//                              signature_documentation
//                              > author.name as authorName
//                              enclosing_symbol scip-cap npm @test/features 1.2.3 CatalogService/Books#
//                              relationship scip-cap npm @test/features 1.2.3 test/library/Authors#name. reference
//                              relationship scip-odata odata CatalogService . Books#authorName. reference
//                            ⌃ enclosing_range_end scip-cap npm @test/features 1.2.3 CatalogService/Books#authorName.
      genre : redirected to Genres,
//    ^^^^^ reference scip-cap npm @test/features 1.2.3 test/library/Books#genre.
//    ^^^^^ definition scip-cap npm @test/features 1.2.3 CatalogService/Books#genre.
//          kind Field
//          display_name genre
//          signature_documentation
//          > genre
//          enclosing_symbol scip-cap npm @test/features 1.2.3 CatalogService/Books#
//          relationship scip-cap npm @test/features 1.2.3 CatalogService/Genres# type_definition
//          relationship scip-cap npm @test/features 1.2.3 test/library/Books#genre. reference
//          relationship scip-odata odata CatalogService . Books#genre. reference
//                          ^^^^^^ reference scip-cap npm @test/features 1.2.3 CatalogService/Genres#
//    ⌄ enclosing_range_start scip-cap npm @test/features 1.2.3 CatalogService/Books#writer.
      author as writer { name, born }
//    ^^^^^^ reference scip-cap npm @test/features 1.2.3 test/library/Books#author.
//              ^^^^^^ definition scip-cap npm @test/features 1.2.3 CatalogService/Books#writer.
//                     kind Field
//                     display_name writer
//                     signature_documentation
//                     > author as writer { name, born }
//                     enclosing_symbol scip-cap npm @test/features 1.2.3 CatalogService/Books#
//                     relationship scip-cap npm @test/features 1.2.3 test/library/Books#author. reference
//                     relationship scip-odata odata CatalogService . Books#writer. reference
//                       ^^^^ reference scip-cap npm @test/features 1.2.3 test/library/Authors#name.
//                             ^^^^ reference scip-cap npm @test/features 1.2.3 test/library/Authors#born.
//                                  ⌃ enclosing_range_end scip-cap npm @test/features 1.2.3 CatalogService/Books#writer.
    } excluding { descr, createdBy } actions {
//                ^^^^^ reference scip-cap npm @test/features 1.2.3 test/library/Books#descr.
//                       ^^^^^^^^^ reference scip-cap npm @sap/cds . managed#createdBy.
//    ⌄ enclosing_range_start scip-cap npm @test/features 1.2.3 CatalogService/Books#addToCart().
//                     ⌄ enclosing_range_start scip-cap npm @test/features 1.2.3 CatalogService/Books#addToCart().(quantity)
      action addToCart(quantity : Integer @assert.range: [1, 10]) returns Cart;
//           ^^^^^^^^^ definition scip-cap npm @test/features 1.2.3 CatalogService/Books#addToCart().
//                     kind Method
//                     display_name addToCart
//                     signature_documentation
//                     > action addToCart(quantity : Integer @assert.range: [1, 10]) returns Cart
//                     enclosing_symbol scip-cap npm @test/features 1.2.3 CatalogService/Books#
//                     relationship scip-odata odata CatalogService . addToCart(). reference
//                     ^^^^^^^^ definition scip-cap npm @test/features 1.2.3 CatalogService/Books#addToCart().(quantity)
//                              kind Parameter
//                              display_name quantity
//                              signature_documentation
//                              > quantity : Integer
//                              enclosing_symbol scip-cap npm @test/features 1.2.3 CatalogService/Books#addToCart().
//                              relationship scip-cap npm @sap/cds . cds/Integer# type_definition
//                                ^^^^^^^ reference scip-cap npm @sap/cds . cds/Integer#
//                                         ^^^^^^^^^^^^ reference scip-odata odata Org.OData.Validation.V1 . Minimum.
//                                         ^^^^^^^^^^^^ reference scip-odata odata Org.OData.Validation.V1 . Maximum.
//                                                                        ^^^^ reference scip-cap npm @test/features 1.2.3 CatalogService/Cart#
//                                                             ⌃ enclosing_range_end scip-cap npm @test/features 1.2.3 CatalogService/Books#addToCart().(quantity)
//                                                                           ⌃ enclosing_range_end scip-cap npm @test/features 1.2.3 CatalogService/Books#addToCart().
//    ⌄ enclosing_range_start scip-cap npm @test/features 1.2.3 CatalogService/Books#stockLevel().
      function stockLevel() returns Integer;
//             ^^^^^^^^^^ definition scip-cap npm @test/features 1.2.3 CatalogService/Books#stockLevel().
//                        kind Method
//                        display_name stockLevel
//                        signature_documentation
//                        > function stockLevel() returns Integer
//                        enclosing_symbol scip-cap npm @test/features 1.2.3 CatalogService/Books#
//                        relationship scip-odata odata CatalogService . stockLevel(). reference
//                                  ^^^^^^^ reference scip-cap npm @sap/cds . cds/Integer#
//                                        ⌃ enclosing_range_end scip-cap npm @test/features 1.2.3 CatalogService/Books#stockLevel().
    };
//   ⌃ enclosing_range_end scip-cap npm @test/features 1.2.3 CatalogService/Books#
  
//  ⌄ enclosing_range_start scip-cap npm @test/features 1.2.3 CatalogService/Authors#
    entity Authors as projection on lib.Authors;
//         ^^^^^^^ definition scip-cap npm @test/features 1.2.3 CatalogService/Authors#
//                 kind Class
//                 display_name Authors
//                 signature_documentation
//                 > entity Authors as projection on lib.Authors
//                 enclosing_symbol scip-cap npm @test/features 1.2.3 CatalogService/
//                 relationship scip-cap npm @test/features 1.2.3 test/library/Authors# reference
//                 relationship scip-odata odata CatalogService . Authors# reference
//                 relationship scip-odata odata CatalogService . EntityContainer#Authors. reference
//                                  ^^^ reference scip-cap npm @test/features 1.2.3 test/library/
//                                      ^^^^^^^ reference scip-cap npm @test/features 1.2.3 test/library/Authors#
//                                             ⌃ enclosing_range_end scip-cap npm @test/features 1.2.3 CatalogService/Authors#
  
//  ⌄ enclosing_range_start scip-cap npm @test/features 1.2.3 CatalogService/Genres#
    entity Genres as projection on lib.Genres;
//         ^^^^^^ definition scip-cap npm @test/features 1.2.3 CatalogService/Genres#
//                kind Class
//                display_name Genres
//                signature_documentation
//                > entity Genres as projection on lib.Genres
//                enclosing_symbol scip-cap npm @test/features 1.2.3 CatalogService/
//                relationship scip-cap npm @test/features 1.2.3 test/library/Genres# reference
//                relationship scip-odata odata CatalogService . EntityContainer#Genres. reference
//                relationship scip-odata odata CatalogService . Genres# reference
//                                 ^^^ reference scip-cap npm @test/features 1.2.3 test/library/
//                                     ^^^^^^ reference scip-cap npm @test/features 1.2.3 test/library/Genres#
//                                           ⌃ enclosing_range_end scip-cap npm @test/features 1.2.3 CatalogService/Genres#
  
//  ⌄ enclosing_range_start scip-cap npm @test/features 1.2.3 CatalogService/Cart#
    type Cart {
//       ^^^^ definition scip-cap npm @test/features 1.2.3 CatalogService/Cart#
//            kind Struct
//            display_name Cart
//            signature_documentation
//            > type Cart
//            enclosing_symbol scip-cap npm @test/features 1.2.3 CatalogService/
//            relationship scip-odata odata CatalogService . Cart# reference
//    ⌄ enclosing_range_start scip-cap npm @test/features 1.2.3 CatalogService/Cart#items.
      items : many {
//    ^^^^^ definition scip-cap npm @test/features 1.2.3 CatalogService/Cart#items.
//          kind Field
//          display_name items
//          signature_documentation
//          > items : many { book : Association to Books; quantity : Integer; }
//          enclosing_symbol scip-cap npm @test/features 1.2.3 CatalogService/Cart#
//      ⌄ enclosing_range_start scip-cap npm @test/features 1.2.3 CatalogService/Cart#items.book.
        book     : Association to Books;
//      ^^^^ definition scip-cap npm @test/features 1.2.3 CatalogService/Cart#items.book.
//           kind Field
//           display_name book
//           signature_documentation
//           > book : Association to Books
//           enclosing_symbol scip-cap npm @test/features 1.2.3 CatalogService/Cart#items.
//           relationship scip-cap npm @test/features 1.2.3 CatalogService/Books# type_definition
//                                ^^^^^ reference scip-cap npm @test/features 1.2.3 CatalogService/Books#
//                                    ⌃ enclosing_range_end scip-cap npm @test/features 1.2.3 CatalogService/Cart#items.book.
//      ⌄ enclosing_range_start scip-cap npm @test/features 1.2.3 CatalogService/Cart#items.quantity.
        quantity : Integer;
//      ^^^^^^^^ definition scip-cap npm @test/features 1.2.3 CatalogService/Cart#items.quantity.
//               kind Field
//               display_name quantity
//               signature_documentation
//               > quantity : Integer
//               enclosing_symbol scip-cap npm @test/features 1.2.3 CatalogService/Cart#items.
//               relationship scip-cap npm @sap/cds . cds/Integer# type_definition
//                 ^^^^^^^ reference scip-cap npm @sap/cds . cds/Integer#
//                       ⌃ enclosing_range_end scip-cap npm @test/features 1.2.3 CatalogService/Cart#items.quantity.
      };
//    ⌃ enclosing_range_end scip-cap npm @test/features 1.2.3 CatalogService/Cart#items.
    }
//  ⌃ enclosing_range_end scip-cap npm @test/features 1.2.3 CatalogService/Cart#
  
//  ⌄ enclosing_range_start scip-cap npm @test/features 1.2.3 CatalogService/submitOrder().
//                     ⌄ enclosing_range_start scip-cap npm @test/features 1.2.3 CatalogService/submitOrder().(book)
//                                      ⌄ enclosing_range_start scip-cap npm @test/features 1.2.3 CatalogService/submitOrder().(quantity)
    action submitOrder(book : Books:ID, quantity : Integer) returns {
//         ^^^^^^^^^^^ definition scip-cap npm @test/features 1.2.3 CatalogService/submitOrder().
//                     kind Method
//                     display_name submitOrder
//                     signature_documentation
//                     > action submitOrder(book : Books:ID, quantity : Integer) returns { orderID : UUID; }
//                     enclosing_symbol scip-cap npm @test/features 1.2.3 CatalogService/
//                     relationship scip-odata odata CatalogService . submitOrder(). reference
//                     ^^^^ definition scip-cap npm @test/features 1.2.3 CatalogService/submitOrder().(book)
//                          kind Parameter
//                          display_name book
//                          signature_documentation
//                          > book : Books:ID
//                          enclosing_symbol scip-cap npm @test/features 1.2.3 CatalogService/submitOrder().
//                            ^^^^^ reference scip-cap npm @test/features 1.2.3 CatalogService/Books#
//                                  ^^ reference scip-cap npm @sap/cds . cuid#ID.
//                                      ^^^^^^^^ definition scip-cap npm @test/features 1.2.3 CatalogService/submitOrder().(quantity)
//                                               kind Parameter
//                                               display_name quantity
//                                               signature_documentation
//                                               > quantity : Integer
//                                               enclosing_symbol scip-cap npm @test/features 1.2.3 CatalogService/submitOrder().
//                                               relationship scip-cap npm @sap/cds . cds/Integer# type_definition
//                                                 ^^^^^^^ reference scip-cap npm @sap/cds . cds/Integer#
//                                   ⌃ enclosing_range_end scip-cap npm @test/features 1.2.3 CatalogService/submitOrder().(book)
//                                                       ⌃ enclosing_range_end scip-cap npm @test/features 1.2.3 CatalogService/submitOrder().(quantity)
//    ⌄ enclosing_range_start scip-cap npm @test/features 1.2.3 CatalogService/submitOrder().orderID.
      orderID : UUID;
//    ^^^^^^^ definition scip-cap npm @test/features 1.2.3 CatalogService/submitOrder().orderID.
//            kind Field
//            display_name orderID
//            signature_documentation
//            > orderID : UUID
//            enclosing_symbol scip-cap npm @test/features 1.2.3 CatalogService/submitOrder().
//            relationship scip-cap npm @sap/cds . cds/UUID# type_definition
//              ^^^^ reference scip-cap npm @sap/cds . cds/UUID#
//                 ⌃ enclosing_range_end scip-cap npm @test/features 1.2.3 CatalogService/submitOrder().orderID.
    };
//   ⌃ enclosing_range_end scip-cap npm @test/features 1.2.3 CatalogService/submitOrder().
  
//  ⌄ enclosing_range_start scip-cap npm @test/features 1.2.3 CatalogService/OrderSubmitted#
    event OrderSubmitted : {
//        ^^^^^^^^^^^^^^ definition scip-cap npm @test/features 1.2.3 CatalogService/OrderSubmitted#
//                       kind Event
//                       display_name OrderSubmitted
//                       signature_documentation
//                       > event OrderSubmitted : { book : Books:ID; quantity : Integer; }
//                       enclosing_symbol scip-cap npm @test/features 1.2.3 CatalogService/
//    ⌄ enclosing_range_start scip-cap npm @test/features 1.2.3 CatalogService/OrderSubmitted#book.
      book     : Books:ID;
//    ^^^^ definition scip-cap npm @test/features 1.2.3 CatalogService/OrderSubmitted#book.
//         kind Field
//         display_name book
//         signature_documentation
//         > book : Books:ID
//         enclosing_symbol scip-cap npm @test/features 1.2.3 CatalogService/OrderSubmitted#
//               ^^^^^ reference scip-cap npm @test/features 1.2.3 CatalogService/Books#
//                     ^^ reference scip-cap npm @sap/cds . cuid#ID.
//                      ⌃ enclosing_range_end scip-cap npm @test/features 1.2.3 CatalogService/OrderSubmitted#book.
//    ⌄ enclosing_range_start scip-cap npm @test/features 1.2.3 CatalogService/OrderSubmitted#quantity.
      quantity : Integer;
//    ^^^^^^^^ definition scip-cap npm @test/features 1.2.3 CatalogService/OrderSubmitted#quantity.
//             kind Field
//             display_name quantity
//             signature_documentation
//             > quantity : Integer
//             enclosing_symbol scip-cap npm @test/features 1.2.3 CatalogService/OrderSubmitted#
//             relationship scip-cap npm @sap/cds . cds/Integer# type_definition
//               ^^^^^^^ reference scip-cap npm @sap/cds . cds/Integer#
//                     ⌃ enclosing_range_end scip-cap npm @test/features 1.2.3 CatalogService/OrderSubmitted#quantity.
    }
//  ⌃ enclosing_range_end scip-cap npm @test/features 1.2.3 CatalogService/OrderSubmitted#
  }
//⌃ enclosing_range_end scip-cap npm @test/features 1.2.3 CatalogService/
  
  extend service CatalogService with {
//               ^^^^^^^^^^^^^^ reference scip-cap npm @test/features 1.2.3 CatalogService/
//  ⌄ enclosing_range_start scip-cap npm @test/features 1.2.3 CatalogService/Popular#
    entity Popular as select from lib.Books mixin {
//         ^^^^^^^ definition scip-cap npm @test/features 1.2.3 CatalogService/Popular#
//                 kind Class
//                 display_name Popular
//                 signature_documentation
//                 > entity Popular as select from lib.Books mixin { toAuthor : Association to Authors on toAuthor.ID = $projection.authorID; } into { ID, title, author.ID as authorID, toAuthor } where stock > 0
//                 enclosing_symbol scip-cap npm @test/features 1.2.3 CatalogService/
//                 relationship scip-cap npm @test/features 1.2.3 test/library/Books# reference
//                 relationship scip-odata odata CatalogService . EntityContainer#Popular. reference
//                 relationship scip-odata odata CatalogService . Popular# reference
//                                ^^^ reference scip-cap npm @test/features 1.2.3 test/library/
//                                    ^^^^^ reference scip-cap npm @test/features 1.2.3 test/library/Books#
//    ⌄ enclosing_range_start scip-cap npm @test/features 1.2.3 CatalogService/Popular#toAuthor.
      toAuthor : Association to Authors on toAuthor.ID = $projection.authorID;
//    ^^^^^^^^ definition scip-cap npm @test/features 1.2.3 CatalogService/Popular#toAuthor.
//             kind Field
//             display_name toAuthor
//             signature_documentation
//             > toAuthor : Association to Authors on toAuthor.ID = $projection.authorID
//             enclosing_symbol scip-cap npm @test/features 1.2.3 CatalogService/Popular#
//             relationship scip-cap npm @test/features 1.2.3 CatalogService/Authors# type_definition
//             relationship scip-odata odata CatalogService . Popular#toAuthor. reference
//                              ^^^^^^^ reference scip-cap npm @test/features 1.2.3 CatalogService/Authors#
//                                         ^^^^^^^^ reference scip-cap npm @test/features 1.2.3 CatalogService/Popular#toAuthor.
//                                                  ^^ reference scip-cap npm @sap/cds . cuid#ID.
//                                                                   ^^^^^^^^ reference scip-cap npm @test/features 1.2.3 CatalogService/Popular#authorID.
//                                                                          ⌃ enclosing_range_end scip-cap npm @test/features 1.2.3 CatalogService/Popular#toAuthor.
    } into {
      ID,
//    ^^ reference scip-cap npm @sap/cds . cuid#ID.
      title,
//    ^^^^^ reference scip-cap npm @test/features 1.2.3 test/library/Books#title.
//    ⌄ enclosing_range_start scip-cap npm @test/features 1.2.3 CatalogService/Popular#authorID.
      author.ID as authorID,
//    ^^^^^^ reference scip-cap npm @test/features 1.2.3 test/library/Books#author.
//           ^^ reference scip-cap npm @sap/cds . cuid#ID.
//                 ^^^^^^^^ definition scip-cap npm @test/features 1.2.3 CatalogService/Popular#authorID.
//                          kind Field
//                          display_name authorID
//                          signature_documentation
//                          > author.ID as authorID
//                          enclosing_symbol scip-cap npm @test/features 1.2.3 CatalogService/Popular#
//                          relationship scip-cap npm @sap/cds . cuid#ID. reference
//                          relationship scip-odata odata CatalogService . Popular#authorID. reference
//                        ⌃ enclosing_range_end scip-cap npm @test/features 1.2.3 CatalogService/Popular#authorID.
      toAuthor
//    ^^^^^^^^ reference scip-cap npm @test/features 1.2.3 CatalogService/Popular#toAuthor.
    } where stock > 0;
//          ^^^^^ reference scip-cap npm @test/features 1.2.3 test/library/Books#stock.
//                   ⌃ enclosing_range_end scip-cap npm @test/features 1.2.3 CatalogService/Popular#
  }
  
  extend projection CatalogService.Authors with columns {
//                  ^^^^^^^^^^^^^^ reference scip-cap npm @test/features 1.2.3 CatalogService/
//                                 ^^^^^^^ reference scip-cap npm @test/features 1.2.3 CatalogService/Authors#
//  ⌄ enclosing_range_start scip-cap npm @test/features 1.2.3 CatalogService/Authors#label.
    name || ' (' || born || ')' as label : String
//  ^^^^ reference scip-cap npm @test/features 1.2.3 test/library/Authors#name.
//                  ^^^^ reference scip-cap npm @test/features 1.2.3 test/library/Authors#born.
//                                 ^^^^^ definition scip-cap npm @test/features 1.2.3 CatalogService/Authors#label.
//                                       kind Field
//                                       display_name label
//                                       signature_documentation
//                                       > name || ' (' || born || ')' as label
//                                       enclosing_symbol scip-cap npm @test/features 1.2.3 CatalogService/Authors#
//                                       relationship scip-cap npm @sap/cds . cds/String# type_definition
//                                       relationship scip-odata odata CatalogService . Authors#label. reference
//                                         ^^^^^^ reference scip-cap npm @sap/cds . cds/String#
//                                     ⌃ enclosing_range_end scip-cap npm @test/features 1.2.3 CatalogService/Authors#label.
  }
  
