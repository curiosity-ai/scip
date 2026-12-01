  using { Currency, User, managed, cuid } from '@sap/cds/common';
//        ^^^^^^^^ reference scip-cap npm @sap/cds . Currency#
//                  ^^^^ reference scip-cap npm @sap/cds . User#
//                        ^^^^^^^ reference scip-cap npm @sap/cds . managed#
//                                 ^^^^ reference scip-cap npm @sap/cds . cuid#
//⌄ enclosing_range_start scip-cap npm @capire/orders 1.0.0 sap/capire/orders/
  namespace sap.capire.orders;
//          ^^^^^^^^^^^^^^^^^ definition scip-cap npm @capire/orders 1.0.0 sap/capire/orders/
//                            kind Namespace
//                            display_name orders
//                           ⌃ enclosing_range_end scip-cap npm @capire/orders 1.0.0 sap/capire/orders/
  
//⌄ enclosing_range_start scip-cap npm @capire/orders 1.0.0 sap/capire/orders/Orders#
  entity Orders : cuid, managed {
//       ^^^^^^ definition scip-cap npm @capire/orders 1.0.0 sap/capire/orders/Orders#
//              kind Class
//              display_name Orders
//              signature_documentation
//              > entity Orders : cuid, managed
//              relationship scip-cap npm @sap/cds . cuid# implementation
//              relationship scip-cap npm @sap/cds . managed# implementation
//                ^^^^ reference scip-cap npm @sap/cds . cuid#
//                      ^^^^^^^ reference scip-cap npm @sap/cds . managed#
//  ⌄ enclosing_range_start scip-cap npm @capire/orders 1.0.0 sap/capire/orders/Orders#OrderNo.
    OrderNo  : String(44) @title:'Order Number'; //> readable key
//  ^^^^^^^ definition scip-cap npm @capire/orders 1.0.0 sap/capire/orders/Orders#OrderNo.
//          kind Field
//          display_name OrderNo
//          signature_documentation
//          > OrderNo : String(44)
//          enclosing_symbol scip-cap npm @capire/orders 1.0.0 sap/capire/orders/Orders#
//          documentation
//          > @title: Order Number
//          relationship scip-cap npm @sap/cds . cds/String# type_definition
//             ^^^^^^ reference scip-cap npm @sap/cds . cds/String#
//                         ^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . Label.
//                                            ⌃ enclosing_range_end scip-cap npm @capire/orders 1.0.0 sap/capire/orders/Orders#OrderNo.
//  ⌄ enclosing_range_start scip-cap npm @capire/orders 1.0.0 sap/capire/orders/Orders#Items.
    Items    : Composition of many {
//  ^^^^^ definition scip-cap npm @capire/orders 1.0.0 sap/capire/orders/Orders#Items.
//        kind Field
//        display_name Items
//        signature_documentation
//        > Items : Composition of many { key ID : UUID; product : Association to Products; quantity : Integer; title : String; price : Double; }
//        enclosing_symbol scip-cap npm @capire/orders 1.0.0 sap/capire/orders/Orders#
//    ⌄ enclosing_range_start scip-cap npm @capire/orders 1.0.0 sap/capire/orders/Orders#Items.ID.
      key ID    : UUID;
//        ^^ definition scip-cap npm @capire/orders 1.0.0 sap/capire/orders/Orders#Items.ID.
//           kind Field
//           display_name ID
//           signature_documentation
//           > ID : UUID
//           enclosing_symbol scip-cap npm @capire/orders 1.0.0 sap/capire/orders/Orders#Items.
//           relationship scip-cap npm @sap/cds . cds/UUID# type_definition
//                ^^^^ reference scip-cap npm @sap/cds . cds/UUID#
//                   ⌃ enclosing_range_end scip-cap npm @capire/orders 1.0.0 sap/capire/orders/Orders#Items.ID.
//    ⌄ enclosing_range_start scip-cap npm @capire/orders 1.0.0 sap/capire/orders/Orders#Items.product.
      product   : Association to Products;
//    ^^^^^^^ definition scip-cap npm @capire/orders 1.0.0 sap/capire/orders/Orders#Items.product.
//            kind Field
//            display_name product
//            signature_documentation
//            > product : Association to Products
//            enclosing_symbol scip-cap npm @capire/orders 1.0.0 sap/capire/orders/Orders#Items.
//            relationship scip-cap npm @capire/orders 1.0.0 sap/capire/orders/Products# type_definition
//                               ^^^^^^^^ reference scip-cap npm @capire/orders 1.0.0 sap/capire/orders/Products#
//                                      ⌃ enclosing_range_end scip-cap npm @capire/orders 1.0.0 sap/capire/orders/Orders#Items.product.
//    ⌄ enclosing_range_start scip-cap npm @capire/orders 1.0.0 sap/capire/orders/Orders#Items.quantity.
      quantity  : Integer;
//    ^^^^^^^^ definition scip-cap npm @capire/orders 1.0.0 sap/capire/orders/Orders#Items.quantity.
//             kind Field
//             display_name quantity
//             signature_documentation
//             > quantity : Integer
//             enclosing_symbol scip-cap npm @capire/orders 1.0.0 sap/capire/orders/Orders#Items.
//             relationship scip-cap npm @sap/cds . cds/Integer# type_definition
//                ^^^^^^^ reference scip-cap npm @sap/cds . cds/Integer#
//                      ⌃ enclosing_range_end scip-cap npm @capire/orders 1.0.0 sap/capire/orders/Orders#Items.quantity.
//    ⌄ enclosing_range_start scip-cap npm @capire/orders 1.0.0 sap/capire/orders/Orders#Items.title.
      title     : String; //> intentionally replicated as snapshot from product.title
//    ^^^^^ definition scip-cap npm @capire/orders 1.0.0 sap/capire/orders/Orders#Items.title.
//          kind Field
//          display_name title
//          signature_documentation
//          > title : String
//          enclosing_symbol scip-cap npm @capire/orders 1.0.0 sap/capire/orders/Orders#Items.
//          relationship scip-cap npm @sap/cds . cds/String# type_definition
//                ^^^^^^ reference scip-cap npm @sap/cds . cds/String#
//                     ⌃ enclosing_range_end scip-cap npm @capire/orders 1.0.0 sap/capire/orders/Orders#Items.title.
//    ⌄ enclosing_range_start scip-cap npm @capire/orders 1.0.0 sap/capire/orders/Orders#Items.price.
      price     : Double; //> materialized calculated field
//    ^^^^^ definition scip-cap npm @capire/orders 1.0.0 sap/capire/orders/Orders#Items.price.
//          kind Field
//          display_name price
//          signature_documentation
//          > price : Double
//          enclosing_symbol scip-cap npm @capire/orders 1.0.0 sap/capire/orders/Orders#Items.
//          relationship scip-cap npm @sap/cds . cds/Double# type_definition
//                ^^^^^^ reference scip-cap npm @sap/cds . cds/Double#
//                     ⌃ enclosing_range_end scip-cap npm @capire/orders 1.0.0 sap/capire/orders/Orders#Items.price.
    };
//  ⌃ enclosing_range_end scip-cap npm @capire/orders 1.0.0 sap/capire/orders/Orders#Items.
//  ⌄ enclosing_range_start scip-cap npm @capire/orders 1.0.0 sap/capire/orders/Orders#buyer.
    buyer    : User;
//  ^^^^^ definition scip-cap npm @capire/orders 1.0.0 sap/capire/orders/Orders#buyer.
//        kind Field
//        display_name buyer
//        signature_documentation
//        > buyer : User
//        enclosing_symbol scip-cap npm @capire/orders 1.0.0 sap/capire/orders/Orders#
//        relationship scip-cap npm @sap/cds . User# type_definition
//             ^^^^ reference scip-cap npm @sap/cds . User#
//                ⌃ enclosing_range_end scip-cap npm @capire/orders 1.0.0 sap/capire/orders/Orders#buyer.
//  ⌄ enclosing_range_start scip-cap npm @capire/orders 1.0.0 sap/capire/orders/Orders#currency.
    currency : Currency;
//  ^^^^^^^^ definition scip-cap npm @capire/orders 1.0.0 sap/capire/orders/Orders#currency.
//           kind Field
//           display_name currency
//           signature_documentation
//           > currency : Currency
//           enclosing_symbol scip-cap npm @capire/orders 1.0.0 sap/capire/orders/Orders#
//           relationship scip-cap npm @sap/cds . Currency# type_definition
//             ^^^^^^^^ reference scip-cap npm @sap/cds . Currency#
//                    ⌃ enclosing_range_end scip-cap npm @capire/orders 1.0.0 sap/capire/orders/Orders#currency.
  }
//⌃ enclosing_range_end scip-cap npm @capire/orders 1.0.0 sap/capire/orders/Orders#
  
  /** This is a stand-in for arbitrary ordered Products */
//⌄ enclosing_range_start scip-cap npm @capire/orders 1.0.0 sap/capire/orders/Products#
  entity Products @(cds.persistence.skip:'always') {
//       ^^^^^^^^ definition scip-cap npm @capire/orders 1.0.0 sap/capire/orders/Products#
//                kind Class
//                display_name Products
//                signature_documentation
//                > entity Products @(cds.persistence.skip:'always')
//                documentation
//                > This is a stand-in for arbitrary ordered Products
//  ⌄ enclosing_range_start scip-cap npm @capire/orders 1.0.0 sap/capire/orders/Products#ID.
    key ID : String;
//      ^^ definition scip-cap npm @capire/orders 1.0.0 sap/capire/orders/Products#ID.
//         kind Field
//         display_name ID
//         signature_documentation
//         > ID : String
//         enclosing_symbol scip-cap npm @capire/orders 1.0.0 sap/capire/orders/Products#
//         relationship scip-cap npm @sap/cds . cds/String# type_definition
//           ^^^^^^ reference scip-cap npm @sap/cds . cds/String#
//                ⌃ enclosing_range_end scip-cap npm @capire/orders 1.0.0 sap/capire/orders/Products#ID.
  }
//⌃ enclosing_range_end scip-cap npm @capire/orders 1.0.0 sap/capire/orders/Products#
  
  
  // this is to ensure we have filled-in currencies
  using from '@capire/common';
  
