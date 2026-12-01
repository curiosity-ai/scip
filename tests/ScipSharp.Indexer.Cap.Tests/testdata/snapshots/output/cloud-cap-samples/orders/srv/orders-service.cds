  using { sap.capire.orders as my } from '../db/schema';
//        ^^^ reference scip-cap npm @capire/orders 1.0.0 sap/
//            ^^^^^^ reference scip-cap npm @capire/orders 1.0.0 sap/capire/
//                   ^^^^^^ reference scip-cap npm @capire/orders 1.0.0 sap/capire/orders/
//                             ^^ reference scip-cap npm @capire/orders 1.0.0 sap/capire/orders/
  
//⌄ enclosing_range_start scip-cap npm @capire/orders 1.0.0 OrdersService/
  service OrdersService {
//        ^^^^^^^^^^^^^ definition scip-cap npm @capire/orders 1.0.0 OrdersService/
//                      kind Interface
//                      display_name OrdersService
//                      signature_documentation
//                      > service OrdersService
//  ⌄ enclosing_range_start scip-cap npm @capire/orders 1.0.0 OrdersService/Orders#
    entity Orders as projection on my.Orders;
//         ^^^^^^ definition scip-cap npm @capire/orders 1.0.0 OrdersService/Orders#
//                kind Class
//                display_name Orders
//                signature_documentation
//                > entity Orders as projection on my.Orders
//                enclosing_symbol scip-cap npm @capire/orders 1.0.0 OrdersService/
//                relationship scip-cap npm @capire/orders 1.0.0 sap/capire/orders/Orders# reference
//                relationship scip-odata odata OrdersService . EntityContainer#Orders. reference
//                relationship scip-odata odata OrdersService . Orders# reference
//                                 ^^ reference scip-cap npm @capire/orders 1.0.0 sap/capire/orders/
//                                    ^^^^^^ reference scip-cap npm @capire/orders 1.0.0 sap/capire/orders/Orders#
//                                          ⌃ enclosing_range_end scip-cap npm @capire/orders 1.0.0 OrdersService/Orders#
  
//  ⌄ enclosing_range_start scip-cap npm @capire/orders 1.0.0 OrdersService/OrdersNoDraft#
    @odata.draft.bypass
    @(requires: 'system-user')
    entity OrdersNoDraft as projection on my.Orders;
//         ^^^^^^^^^^^^^ definition scip-cap npm @capire/orders 1.0.0 OrdersService/OrdersNoDraft#
//                       kind Class
//                       display_name OrdersNoDraft
//                       signature_documentation
//                       > entity OrdersNoDraft as projection on my.Orders
//                       enclosing_symbol scip-cap npm @capire/orders 1.0.0 OrdersService/
//                       relationship scip-cap npm @capire/orders 1.0.0 sap/capire/orders/Orders# reference
//                       relationship scip-odata odata OrdersService . EntityContainer#OrdersNoDraft. reference
//                       relationship scip-odata odata OrdersService . OrdersNoDraft# reference
//                                        ^^ reference scip-cap npm @capire/orders 1.0.0 sap/capire/orders/
//                                           ^^^^^^ reference scip-cap npm @capire/orders 1.0.0 sap/capire/orders/Orders#
//                                                 ⌃ enclosing_range_end scip-cap npm @capire/orders 1.0.0 OrdersService/OrdersNoDraft#
  
//  ⌄ enclosing_range_start scip-cap npm @capire/orders 1.0.0 OrdersService/OrderChanged#
    event OrderChanged {
//        ^^^^^^^^^^^^ definition scip-cap npm @capire/orders 1.0.0 OrdersService/OrderChanged#
//                     kind Event
//                     display_name OrderChanged
//                     signature_documentation
//                     > event OrderChanged
//                     enclosing_symbol scip-cap npm @capire/orders 1.0.0 OrdersService/
//    ⌄ enclosing_range_start scip-cap npm @capire/orders 1.0.0 OrdersService/OrderChanged#product.
      product: String;
//    ^^^^^^^ definition scip-cap npm @capire/orders 1.0.0 OrdersService/OrderChanged#product.
//            kind Field
//            display_name product
//            signature_documentation
//            > product: String
//            enclosing_symbol scip-cap npm @capire/orders 1.0.0 OrdersService/OrderChanged#
//            relationship scip-cap npm @sap/cds . cds/String# type_definition
//             ^^^^^^ reference scip-cap npm @sap/cds . cds/String#
//                  ⌃ enclosing_range_end scip-cap npm @capire/orders 1.0.0 OrdersService/OrderChanged#product.
//    ⌄ enclosing_range_start scip-cap npm @capire/orders 1.0.0 OrdersService/OrderChanged#deltaQuantity.
      deltaQuantity: Integer;
//    ^^^^^^^^^^^^^ definition scip-cap npm @capire/orders 1.0.0 OrdersService/OrderChanged#deltaQuantity.
//                  kind Field
//                  display_name deltaQuantity
//                  signature_documentation
//                  > deltaQuantity: Integer
//                  enclosing_symbol scip-cap npm @capire/orders 1.0.0 OrdersService/OrderChanged#
//                  relationship scip-cap npm @sap/cds . cds/Integer# type_definition
//                   ^^^^^^^ reference scip-cap npm @sap/cds . cds/Integer#
//                         ⌃ enclosing_range_end scip-cap npm @capire/orders 1.0.0 OrdersService/OrderChanged#deltaQuantity.
    }
//  ⌃ enclosing_range_end scip-cap npm @capire/orders 1.0.0 OrdersService/OrderChanged#
  
  }
//⌃ enclosing_range_end scip-cap npm @capire/orders 1.0.0 OrdersService/
  
