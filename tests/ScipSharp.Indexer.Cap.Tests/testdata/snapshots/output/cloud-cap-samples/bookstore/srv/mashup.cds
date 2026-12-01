  ////////////////////////////////////////////////////////////////////////////
  //
  //    Enhancing bookshop with Reviews and Orders provided through
  //    respective reuse packages and services
  //
  
  
  //
  //  Extend Books with access to Reviews and average ratings
  //
  using { sap.capire.bookshop.Books } from '@capire/bookshop';
//        ^^^ reference scip-cap npm @capire/bookshop 1.0.0 sap/
//            ^^^^^^ reference scip-cap npm @capire/bookshop 1.0.0 sap/capire/
//                   ^^^^^^^^ reference scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/
//                            ^^^^^ reference scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Books#
  using { ReviewsService.Reviews } from '@capire/reviews';
//        ^^^^^^^^^^^^^^ reference scip-cap npm @capire/reviews 1.0.0 ReviewsService/
//                       ^^^^^^^ reference scip-cap npm @capire/reviews 1.0.0 ReviewsService/Reviews#
  extend Books with {
//       ^^^^^ reference scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Books#
//  ⌄ enclosing_range_start scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Books#reviews.
    reviews : Composition of many Reviews on reviews.subject = $self.ID;
//  ^^^^^^^ definition scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Books#reviews.
//          kind Field
//          display_name reviews
//          signature_documentation
//          > reviews : Composition of many Reviews on reviews.subject = $self.ID
//          enclosing_symbol scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Books#
//          relationship scip-cap npm @capire/reviews 1.0.0 ReviewsService/Reviews# type_definition
//                                ^^^^^^^ reference scip-cap npm @capire/reviews 1.0.0 ReviewsService/Reviews#
//                                           ^^^^^^^ reference scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Books#reviews.
//                                                   ^^^^^^^ reference scip-cap npm @capire/reviews 1.0.0 sap/capire/reviews/Reviews#subject.
//                                                                   ^^ reference scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Books#ID.
//                                                                    ⌃ enclosing_range_end scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Books#reviews.
//  ⌄ enclosing_range_start scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Books#rating.
    rating  : type of Reviews:rating; // average rating
//  ^^^^^^ definition scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Books#rating.
//         kind Field
//         display_name rating
//         signature_documentation
//         > rating : type of Reviews:rating
//         enclosing_symbol scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Books#
//                    ^^^^^^^ reference scip-cap npm @capire/reviews 1.0.0 ReviewsService/Reviews#
//                            ^^^^^^ reference scip-cap npm @capire/reviews 1.0.0 sap/capire/reviews/Reviews#rating.
//                                 ⌃ enclosing_range_end scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Books#rating.
//  ⌄ enclosing_range_start scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Books#numberOfReviews.
    numberOfReviews : Integer @title : '{i18n>NumberOfReviews}';
//  ^^^^^^^^^^^^^^^ definition scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Books#numberOfReviews.
//                  kind Field
//                  display_name numberOfReviews
//                  signature_documentation
//                  > numberOfReviews : Integer
//                  enclosing_symbol scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Books#
//                  documentation
//                  > @title: Anzahl der Reviews
//                  relationship scip-cap npm @sap/cds . cds/Integer# type_definition
//                    ^^^^^^^ reference scip-cap npm @sap/cds . cds/Integer#
//                             ^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . Label.
//                                            ^^^^^^^^^^^^^^^ reference scip-cap npm @capire/reviews 1.0.0 i18n:NumberOfReviews.
//                                                            ⌃ enclosing_range_end scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Books#numberOfReviews.
  }
  
  
  //
  //  Extend Orders with Books as Products
  //
  using { sap.capire.orders.Orders } from '@capire/orders';
//        ^^^ reference scip-cap npm @capire/orders 1.0.0 sap/
//            ^^^^^^ reference scip-cap npm @capire/orders 1.0.0 sap/capire/
//                   ^^^^^^ reference scip-cap npm @capire/orders 1.0.0 sap/capire/orders/
//                          ^^^^^^ reference scip-cap npm @capire/orders 1.0.0 sap/capire/orders/Orders#
  extend Orders:Items with {
//       ^^^^^^ reference scip-cap npm @capire/orders 1.0.0 sap/capire/orders/Orders#
//              ^^^^^ reference scip-cap npm @capire/orders 1.0.0 sap/capire/orders/Orders#Items.
//  ⌄ enclosing_range_start scip-cap npm @capire/orders 1.0.0 sap/capire/orders/Orders#Items.book.
    book : Association to Books on product.ID = book.ID
//  ^^^^ definition scip-cap npm @capire/orders 1.0.0 sap/capire/orders/Orders#Items.book.
//       kind Field
//       display_name book
//       signature_documentation
//       > book : Association to Books on product.ID = book.ID
//       enclosing_symbol scip-cap npm @capire/orders 1.0.0 sap/capire/orders/Orders#Items.
//       relationship scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Books# type_definition
//                        ^^^^^ reference scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Books#
//                                 ^^^^^^^ reference scip-cap npm @capire/orders 1.0.0 sap/capire/orders/Orders#Items.product.
//                                         ^^ reference scip-cap npm @capire/orders 1.0.0 sap/capire/orders/Products#ID.
//                                              ^^^^ reference scip-cap npm @capire/orders 1.0.0 sap/capire/orders/Orders#Items.book.
//                                                   ^^ reference scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Books#ID.
//                                                    ⌃ enclosing_range_end scip-cap npm @capire/orders 1.0.0 sap/capire/orders/Orders#Items.book.
  }
  
  // Ensure models from all imported packages are loaded
  using from '@capire/orders/app/fiori';
  using from '@capire/data-viewer';
  using from '@capire/common';
  
