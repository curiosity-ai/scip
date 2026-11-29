  
  
  ////////////////////////////////////////////////////////////////////////////
  //
  // Note: this is designed for the OrdersService being co-located with
  // bookshop. It does not work if OrdersService is run as a separate
  //  process, and is not intended to do so.
  //
  ////////////////////////////////////////////////////////////////////////////
  
  
  
  using { OrdersService } from '../srv/orders-service';
//        ^^^^^^^^^^^^^ reference scip-cap npm @capire/orders 1.0.0 OrdersService/
  
  
  @odata.draft.enabled
  annotate OrdersService.Orders with @(
//         ^^^^^^^^^^^^^ reference scip-cap npm @capire/orders 1.0.0 OrdersService/
//                       ^^^^^^ reference scip-cap npm @capire/orders 1.0.0 OrdersService/Orders#
   UI: {
    SelectionFields: [ createdBy ],
//                     ^^^^^^^^^ reference scip-cap npm @sap/cds . managed#createdBy.
    LineItem: [
     {Value: OrderNo, Label:'{i18n>OrderNo}'},
//           ^^^^^^^ reference scip-cap npm @capire/orders 1.0.0 sap/capire/orders/Orders#OrderNo.
     {Value: buyer, Label:'{i18n>Customer}'},
//           ^^^^^ reference scip-cap npm @capire/orders 1.0.0 sap/capire/orders/Orders#buyer.
     {Value: currency.symbol, Label:'{i18n>Currency}'},
//           ^^^^^^^^ reference scip-cap npm @capire/orders 1.0.0 sap/capire/orders/Orders#currency.
//                    ^^^^^^ reference scip-cap npm @sap/cds . sap/common/Currencies#symbol.
//                                         ^^^^^^^^ reference scip-cap npm @capire/bookstore 1.0.0 i18n:Currency.
     {Value: createdAt, Label:'{i18n>Date}'},
//           ^^^^^^^^^ reference scip-cap npm @sap/cds . managed#createdAt.
//                                   ^^^^ reference scip-cap npm @capire/reviews 1.0.0 i18n:Date.
    ],
    HeaderInfo: {
     TypeName: '{i18n>Order}', TypeNamePlural: '{i18n>Orders}',
//                    ^^^^^ reference scip-cap npm @capire/orders 1.0.0 i18n:Order.
//                                                    ^^^^^^ reference scip-cap npm @capire/orders 1.0.0 i18n:Orders.
     Title: {
      Label: '{i18n>OrderNo}', //A label is possible but it is not considered on the ObjectPage yet
      Value: OrderNo
//           ^^^^^^^ reference scip-cap npm @capire/orders 1.0.0 sap/capire/orders/Orders#OrderNo.
     },
     Description: {Value: createdBy}
//                        ^^^^^^^^^ reference scip-cap npm @sap/cds . managed#createdBy.
    },
    Identification: [ //Is the main field group
     {Value: createdBy, Label:'{i18n>Customer}'},
//           ^^^^^^^^^ reference scip-cap npm @sap/cds . managed#createdBy.
     {Value: createdAt, Label:'{i18n>Date}'},
//           ^^^^^^^^^ reference scip-cap npm @sap/cds . managed#createdAt.
//                                   ^^^^ reference scip-cap npm @capire/reviews 1.0.0 i18n:Date.
     {Value: OrderNo },
//           ^^^^^^^ reference scip-cap npm @capire/orders 1.0.0 sap/capire/orders/Orders#OrderNo.
    ],
    HeaderFacets: [
     {$Type: 'UI.ReferenceFacet', Label: '{i18n>Created}', Target: '@UI.FieldGroup#Created'},
     {$Type: 'UI.ReferenceFacet', Label: '{i18n>Modified}', Target: '@UI.FieldGroup#Modified'},
    ],
    Facets: [
     {$Type: 'UI.ReferenceFacet', Label: '{i18n>Details}', Target: '@UI.FieldGroup#Details'},
     {$Type: 'UI.ReferenceFacet', Label: '{i18n>OrderItems}', Target: 'Items/@UI.LineItem'},
    ],
    FieldGroup#Details: {
     Data: [
      {Value: currency.code, Label:'{i18n>Currency}'}
//            ^^^^^^^^ reference scip-cap npm @capire/orders 1.0.0 sap/capire/orders/Orders#currency.
//                     ^^^^ reference scip-cap npm @sap/cds . sap/common/Currencies#code.
//                                        ^^^^^^^^ reference scip-cap npm @capire/bookstore 1.0.0 i18n:Currency.
     ]
    },
    FieldGroup#Created: {
     Data: [
      {Value: createdBy},
//            ^^^^^^^^^ reference scip-cap npm @sap/cds . managed#createdBy.
      {Value: createdAt},
//            ^^^^^^^^^ reference scip-cap npm @sap/cds . managed#createdAt.
     ]
    },
    FieldGroup#Modified: {
     Data: [
      {Value: modifiedBy},
//            ^^^^^^^^^^ reference scip-cap npm @sap/cds . managed#modifiedBy.
      {Value: modifiedAt},
//            ^^^^^^^^^^ reference scip-cap npm @sap/cds . managed#modifiedAt.
     ]
    },
   },
  ) {
   createdAt @UI.HiddenFilter:false;
// ^^^^^^^^^ reference scip-cap npm @sap/cds . managed#createdAt.
   createdBy @UI.HiddenFilter:false;
// ^^^^^^^^^ reference scip-cap npm @sap/cds . managed#createdBy.
          ID        @UI.Hidden;
//        ^^ reference scip-cap npm @sap/cds . cuid#ID.
  };
  
  
  
  annotate OrdersService.Orders.Items with @(
//         ^^^^^^^^^^^^^ reference scip-cap npm @capire/orders 1.0.0 OrdersService/
//                       ^^^^^^ reference scip-cap npm @capire/orders 1.0.0 OrdersService/Orders#
//                              ^^^^^ reference scip-cap npm @capire/orders 1.0.0 sap/capire/orders/Orders#Items.
   UI: {
    LineItem: [
     {Value: product_ID, Label:'{i18n>ProductID}'},
//           ^^^^^^^ reference scip-cap npm @capire/orders 1.0.0 sap/capire/orders/Orders#Items.product.
//                   ^^ reference scip-cap npm @capire/orders 1.0.0 sap/capire/orders/Products#ID.
     {Value: title, Label:'{i18n>ProductTitle}'},
//           ^^^^^ reference scip-cap npm @capire/orders 1.0.0 sap/capire/orders/Orders#Items.title.
     {Value: price, Label:'{i18n>UnitPrice}'},
//           ^^^^^ reference scip-cap npm @capire/orders 1.0.0 sap/capire/orders/Orders#Items.price.
     {Value: quantity, Label:'{i18n>Quantity}'},
//           ^^^^^^^^ reference scip-cap npm @capire/orders 1.0.0 sap/capire/orders/Orders#Items.quantity.
    ],
    Identification: [ //Is the main field group
     {Value: quantity, Label:'{i18n>Quantity}'},
//           ^^^^^^^^ reference scip-cap npm @capire/orders 1.0.0 sap/capire/orders/Orders#Items.quantity.
     {Value: title, Label:'{i18n>Product}'},
//           ^^^^^ reference scip-cap npm @capire/orders 1.0.0 sap/capire/orders/Orders#Items.title.
     {Value: price, Label:'{i18n>UnitPrice}'},
//           ^^^^^ reference scip-cap npm @capire/orders 1.0.0 sap/capire/orders/Orders#Items.price.
    ],
    Facets: [
     {$Type: 'UI.ReferenceFacet', Label: '{i18n>OrderItems}', Target: '@UI.Identification'},
    ],
   },
  ) {
   quantity @(
// ^^^^^^^^ reference scip-cap npm @capire/orders 1.0.0 sap/capire/orders/Orders#Items.quantity.
    Common.FieldControl: #Mandatory
   );
          ID       @UI.Hidden;
//        ^^ reference scip-cap npm @capire/orders 1.0.0 sap/capire/orders/Orders#Items.ID.
          up_      @UI.Hidden;
//        ^^^ reference scip-cap npm @capire/orders 1.0.0 sap/capire/orders/Orders#Items.up_.
  
  };
  
