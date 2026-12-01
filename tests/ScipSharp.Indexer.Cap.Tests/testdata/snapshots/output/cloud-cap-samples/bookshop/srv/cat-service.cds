  using { sap.capire.bookshop as my } from '../db/schema';
//        ^^^ reference scip-cap npm @capire/bookshop 1.0.0 sap/
//            ^^^^^^ reference scip-cap npm @capire/bookshop 1.0.0 sap/capire/
//                   ^^^^^^^^ reference scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/
//                               ^^ reference scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/
//⌄ enclosing_range_start scip-cap npm @capire/bookshop 1.0.0 CatalogService/
  service CatalogService @(path:'/browse') {
//        ^^^^^^^^^^^^^^ definition scip-cap npm @capire/bookshop 1.0.0 CatalogService/
//                       kind Interface
//                       display_name CatalogService
//                       signature_documentation
//                       > service CatalogService @(path:'/browse')
  
    /** For displaying lists of Books */
//  ⌄ enclosing_range_start scip-cap npm @capire/bookshop 1.0.0 CatalogService/ListOfBooks#
    @readonly entity ListOfBooks as projection on Books
//   ^^^^^^^^ reference scip-odata odata Org.OData.Capabilities.V1 . InsertRestrictions.
//   ^^^^^^^^ reference scip-odata odata Org.OData.Capabilities.V1 . UpdateRestrictions.
//   ^^^^^^^^ reference scip-odata odata Org.OData.Capabilities.V1 . DeleteRestrictions.
//                   ^^^^^^^^^^^ definition scip-cap npm @capire/bookshop 1.0.0 CatalogService/ListOfBooks#
//                               kind Class
//                               display_name ListOfBooks
//                               signature_documentation
//                               > entity ListOfBooks as projection on Books excluding { descr }
//                               enclosing_symbol scip-cap npm @capire/bookshop 1.0.0 CatalogService/
//                               documentation
//                               > For displaying lists of Books
//                               relationship scip-cap npm @capire/bookshop 1.0.0 CatalogService/Books# reference
//                               relationship scip-odata odata CatalogService . EntityContainer#ListOfBooks. reference
//                               relationship scip-odata odata CatalogService . ListOfBooks# reference
//                                                ^^^^^ reference scip-cap npm @capire/bookshop 1.0.0 CatalogService/Books#
    excluding { descr };
//              ^^^^^ reference scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Books#descr.
//                     ⌃ enclosing_range_end scip-cap npm @capire/bookshop 1.0.0 CatalogService/ListOfBooks#
  
    /** For display in details pages */
//  ⌄ enclosing_range_start scip-cap npm @capire/bookshop 1.0.0 CatalogService/Books#
    @readonly entity Books as projection on my.Books { *,
//   ^^^^^^^^ reference scip-odata odata Org.OData.Capabilities.V1 . InsertRestrictions.
//   ^^^^^^^^ reference scip-odata odata Org.OData.Capabilities.V1 . UpdateRestrictions.
//   ^^^^^^^^ reference scip-odata odata Org.OData.Capabilities.V1 . DeleteRestrictions.
//                   ^^^^^ definition scip-cap npm @capire/bookshop 1.0.0 CatalogService/Books#
//                         kind Class
//                         display_name Books
//                         signature_documentation
//                         > entity Books as projection on my.Books { *, author.name as author } excluding { createdBy, modifiedBy }
//                         enclosing_symbol scip-cap npm @capire/bookshop 1.0.0 CatalogService/
//                         documentation
//                         > For display in details pages
//                         relationship scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Books# reference
//                         relationship scip-odata odata CatalogService . Books# reference
//                         relationship scip-odata odata CatalogService . EntityContainer#Books. reference
//                                          ^^ reference scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/
//                                             ^^^^^ reference scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Books#
//    ⌄ enclosing_range_start scip-cap npm @capire/bookshop 1.0.0 CatalogService/Books#author.
      author.name as author
//    ^^^^^^ reference scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Books#author.
//           ^^^^ reference scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Authors#name.
//                   ^^^^^^ definition scip-cap npm @capire/bookshop 1.0.0 CatalogService/Books#author.
//                          kind Field
//                          display_name author
//                          signature_documentation
//                          > author.name as author
//                          enclosing_symbol scip-cap npm @capire/bookshop 1.0.0 CatalogService/Books#
//                          relationship scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Authors#name. reference
//                          relationship scip-odata odata CatalogService . Books#author. reference
//                        ⌃ enclosing_range_end scip-cap npm @capire/bookshop 1.0.0 CatalogService/Books#author.
    } excluding { createdBy, modifiedBy };
//                ^^^^^^^^^ reference scip-cap npm @sap/cds . managed#createdBy.
//                           ^^^^^^^^^^ reference scip-cap npm @sap/cds . managed#modifiedBy.
//                                       ⌃ enclosing_range_end scip-cap npm @capire/bookshop 1.0.0 CatalogService/Books#
  
//  ⌄ enclosing_range_start scip-cap npm @capire/bookshop 1.0.0 CatalogService/submitOrder().
    @requires: 'authenticated-user'
//                       ⌄ enclosing_range_start scip-cap npm @capire/bookshop 1.0.0 CatalogService/submitOrder().(book)
//                                       ⌄ enclosing_range_start scip-cap npm @capire/bookshop 1.0.0 CatalogService/submitOrder().(quantity)
//                                                                     ⌄ enclosing_range_start scip-cap npm @capire/bookshop 1.0.0 CatalogService/submitOrder().stock.
    action submitOrder ( book: Books:ID, quantity: Integer ) returns { stock: Integer };
//         ^^^^^^^^^^^ definition scip-cap npm @capire/bookshop 1.0.0 CatalogService/submitOrder().
//                     kind Method
//                     display_name submitOrder
//                     signature_documentation
//                     > action submitOrder ( book: Books:ID, quantity: Integer ) returns { stock: Integer }
//                     enclosing_symbol scip-cap npm @capire/bookshop 1.0.0 CatalogService/
//                     relationship scip-odata odata CatalogService . submitOrder(). reference
//                       ^^^^ definition scip-cap npm @capire/bookshop 1.0.0 CatalogService/submitOrder().(book)
//                            kind Parameter
//                            display_name book
//                            signature_documentation
//                            > book: Books:ID
//                            enclosing_symbol scip-cap npm @capire/bookshop 1.0.0 CatalogService/submitOrder().
//                             ^^^^^ reference scip-cap npm @capire/bookshop 1.0.0 CatalogService/Books#
//                                   ^^ reference scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Books#ID.
//                                       ^^^^^^^^ definition scip-cap npm @capire/bookshop 1.0.0 CatalogService/submitOrder().(quantity)
//                                                kind Parameter
//                                                display_name quantity
//                                                signature_documentation
//                                                > quantity: Integer
//                                                enclosing_symbol scip-cap npm @capire/bookshop 1.0.0 CatalogService/submitOrder().
//                                                relationship scip-cap npm @sap/cds . cds/Integer# type_definition
//                                                 ^^^^^^^ reference scip-cap npm @sap/cds . cds/Integer#
//                                                                     ^^^^^ definition scip-cap npm @capire/bookshop 1.0.0 CatalogService/submitOrder().stock.
//                                                                           kind Field
//                                                                           display_name stock
//                                                                           signature_documentation
//                                                                           > stock: Integer
//                                                                           enclosing_symbol scip-cap npm @capire/bookshop 1.0.0 CatalogService/submitOrder().
//                                                                           relationship scip-cap npm @sap/cds . cds/Integer# type_definition
//                                                                            ^^^^^^^ reference scip-cap npm @sap/cds . cds/Integer#
//                                    ⌃ enclosing_range_end scip-cap npm @capire/bookshop 1.0.0 CatalogService/submitOrder().(book)
//                                                       ⌃ enclosing_range_end scip-cap npm @capire/bookshop 1.0.0 CatalogService/submitOrder().(quantity)
//                                                                                  ⌃ enclosing_range_end scip-cap npm @capire/bookshop 1.0.0 CatalogService/submitOrder().stock.
//                                                                                     ⌃ enclosing_range_end scip-cap npm @capire/bookshop 1.0.0 CatalogService/submitOrder().
//  ⌄ enclosing_range_start scip-cap npm @capire/bookshop 1.0.0 CatalogService/OrderedBook#
//                        ⌄ enclosing_range_start scip-cap npm @capire/bookshop 1.0.0 CatalogService/OrderedBook#book.
//                                        ⌄ enclosing_range_start scip-cap npm @capire/bookshop 1.0.0 CatalogService/OrderedBook#quantity.
//                                                           ⌄ enclosing_range_start scip-cap npm @capire/bookshop 1.0.0 CatalogService/OrderedBook#buyer.
    event OrderedBook : { book: Books:ID; quantity: Integer; buyer: String };
//        ^^^^^^^^^^^ definition scip-cap npm @capire/bookshop 1.0.0 CatalogService/OrderedBook#
//                    kind Event
//                    display_name OrderedBook
//                    signature_documentation
//                    > event OrderedBook : { book: Books:ID; quantity: Integer; buyer: String }
//                    enclosing_symbol scip-cap npm @capire/bookshop 1.0.0 CatalogService/
//                        ^^^^ definition scip-cap npm @capire/bookshop 1.0.0 CatalogService/OrderedBook#book.
//                             kind Field
//                             display_name book
//                             signature_documentation
//                             > book: Books:ID
//                             enclosing_symbol scip-cap npm @capire/bookshop 1.0.0 CatalogService/OrderedBook#
//                              ^^^^^ reference scip-cap npm @capire/bookshop 1.0.0 CatalogService/Books#
//                                    ^^ reference scip-cap npm @capire/bookshop 1.0.0 sap/capire/bookshop/Books#ID.
//                                        ^^^^^^^^ definition scip-cap npm @capire/bookshop 1.0.0 CatalogService/OrderedBook#quantity.
//                                                 kind Field
//                                                 display_name quantity
//                                                 signature_documentation
//                                                 > quantity: Integer
//                                                 enclosing_symbol scip-cap npm @capire/bookshop 1.0.0 CatalogService/OrderedBook#
//                                                 relationship scip-cap npm @sap/cds . cds/Integer# type_definition
//                                                  ^^^^^^^ reference scip-cap npm @sap/cds . cds/Integer#
//                                                           ^^^^^ definition scip-cap npm @capire/bookshop 1.0.0 CatalogService/OrderedBook#buyer.
//                                                                 kind Field
//                                                                 display_name buyer
//                                                                 signature_documentation
//                                                                 > buyer: String
//                                                                 enclosing_symbol scip-cap npm @capire/bookshop 1.0.0 CatalogService/OrderedBook#
//                                                                 relationship scip-cap npm @sap/cds . cds/String# type_definition
//                                                                  ^^^^^^ reference scip-cap npm @sap/cds . cds/String#
//                                     ⌃ enclosing_range_end scip-cap npm @capire/bookshop 1.0.0 CatalogService/OrderedBook#book.
//                                                        ⌃ enclosing_range_end scip-cap npm @capire/bookshop 1.0.0 CatalogService/OrderedBook#quantity.
//                                                                       ⌃ enclosing_range_end scip-cap npm @capire/bookshop 1.0.0 CatalogService/OrderedBook#buyer.
//                                                                          ⌃ enclosing_range_end scip-cap npm @capire/bookshop 1.0.0 CatalogService/OrderedBook#
  }
//⌃ enclosing_range_end scip-cap npm @capire/bookshop 1.0.0 CatalogService/
  
