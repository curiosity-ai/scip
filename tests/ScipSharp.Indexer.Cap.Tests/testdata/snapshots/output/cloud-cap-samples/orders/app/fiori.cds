  
  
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
// ^^^^^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . DraftRoot.
  annotate OrdersService.Orders with @(
//         ^^^^^^^^^^^^^ reference scip-cap npm @capire/orders 1.0.0 OrdersService/
//                       ^^^^^^ reference scip-cap npm @capire/orders 1.0.0 OrdersService/Orders#
   UI: {
//  ⌄ enclosing_range_start scip-cap npm @capire/orders 1.0.0 OrdersService/Orders#`@com.sap.vocabularies.UI.v1.SelectionFields`.
    SelectionFields: [ createdBy ],
//  ^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . SelectionFields.
//  ^^^^^^^^^^^^^^^ definition scip-cap npm @capire/orders 1.0.0 OrdersService/Orders#`@com.sap.vocabularies.UI.v1.SelectionFields`.
//                  kind Property
//                  display_name @SelectionFields
//                  enclosing_symbol scip-cap npm @capire/orders 1.0.0 OrdersService/Orders#
//                  documentation
//                  > Annotation `@com.sap.vocabularies.UI.v1.SelectionFields`
//                  relationship scip-odata odata OrdersService . Orders#`@com.sap.vocabularies.UI.v1.SelectionFields`. reference
//                  relationship scip-odata odata com.sap.vocabularies.UI.v1 . SelectionFields. reference
//                     ^^^^^^^^^ reference scip-cap npm @sap/cds . managed#createdBy.
//                               ⌃ enclosing_range_end scip-cap npm @capire/orders 1.0.0 OrdersService/Orders#`@com.sap.vocabularies.UI.v1.SelectionFields`.
//  ⌄ enclosing_range_start scip-cap npm @capire/orders 1.0.0 OrdersService/Orders#`@com.sap.vocabularies.UI.v1.LineItem`.
    LineItem: [
//  ^^^^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . LineItem.
//  ^^^^^^^^ definition scip-cap npm @capire/orders 1.0.0 OrdersService/Orders#`@com.sap.vocabularies.UI.v1.LineItem`.
//           kind Property
//           display_name @LineItem
//           enclosing_symbol scip-cap npm @capire/orders 1.0.0 OrdersService/Orders#
//           documentation
//           > Annotation `@com.sap.vocabularies.UI.v1.LineItem`
//           relationship scip-odata odata OrdersService . Orders#`@com.sap.vocabularies.UI.v1.LineItem`. reference
//           relationship scip-odata odata com.sap.vocabularies.UI.v1 . LineItem. reference
     {Value: OrderNo, Label:'{i18n>OrderNo}'},
//    ^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . DataField#Value.
//           ^^^^^^^ reference scip-cap npm @capire/orders 1.0.0 sap/capire/orders/Orders#OrderNo.
//                    ^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . DataField#Label.
     {Value: buyer, Label:'{i18n>Customer}'},
//    ^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . DataField#Value.
//           ^^^^^ reference scip-cap npm @capire/orders 1.0.0 sap/capire/orders/Orders#buyer.
//                  ^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . DataField#Label.
     {Value: currency.symbol, Label:'{i18n>Currency}'},
//    ^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . DataField#Value.
//           ^^^^^^^^ reference scip-cap npm @capire/orders 1.0.0 sap/capire/orders/Orders#currency.
//                    ^^^^^^ reference scip-cap npm @sap/cds . sap/common/Currencies#symbol.
//                            ^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . DataField#Label.
//                                         ^^^^^^^^ reference scip-cap npm @capire/bookstore 1.0.0 i18n:Currency.
     {Value: createdAt, Label:'{i18n>Date}'},
//    ^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . DataField#Value.
//           ^^^^^^^^^ reference scip-cap npm @sap/cds . managed#createdAt.
//                      ^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . DataField#Label.
//                                   ^^^^ reference scip-cap npm @capire/reviews 1.0.0 i18n:Date.
    ],
//  ⌃ enclosing_range_end scip-cap npm @capire/orders 1.0.0 OrdersService/Orders#`@com.sap.vocabularies.UI.v1.LineItem`.
//  ⌄ enclosing_range_start scip-cap npm @capire/orders 1.0.0 OrdersService/Orders#`@com.sap.vocabularies.UI.v1.HeaderInfo`.
    HeaderInfo: {
//  ^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . HeaderInfo.
//  ^^^^^^^^^^ definition scip-cap npm @capire/orders 1.0.0 OrdersService/Orders#`@com.sap.vocabularies.UI.v1.HeaderInfo`.
//             kind Property
//             display_name @HeaderInfo
//             enclosing_symbol scip-cap npm @capire/orders 1.0.0 OrdersService/Orders#
//             documentation
//             > Annotation `@com.sap.vocabularies.UI.v1.HeaderInfo`
//             relationship scip-odata odata OrdersService . Orders#`@com.sap.vocabularies.UI.v1.HeaderInfo`. reference
//             relationship scip-odata odata com.sap.vocabularies.UI.v1 . HeaderInfo. reference
     TypeName: '{i18n>Order}', TypeNamePlural: '{i18n>Orders}',
//   ^^^^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . HeaderInfoType#TypeName.
//                    ^^^^^ reference scip-cap npm @capire/orders 1.0.0 i18n:Order.
//                             ^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . HeaderInfoType#TypeNamePlural.
//                                                    ^^^^^^ reference scip-cap npm @capire/orders 1.0.0 i18n:Orders.
     Title: {
//   ^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . HeaderInfoType#Title.
      Label: '{i18n>OrderNo}', //A label is possible but it is not considered on the ObjectPage yet
//    ^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . DataField#Label.
      Value: OrderNo
//    ^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . DataField#Value.
//           ^^^^^^^ reference scip-cap npm @capire/orders 1.0.0 sap/capire/orders/Orders#OrderNo.
     },
     Description: {Value: createdBy}
//   ^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . HeaderInfoType#Description.
//                 ^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . DataField#Value.
//                        ^^^^^^^^^ reference scip-cap npm @sap/cds . managed#createdBy.
    },
//  ⌃ enclosing_range_end scip-cap npm @capire/orders 1.0.0 OrdersService/Orders#`@com.sap.vocabularies.UI.v1.HeaderInfo`.
//  ⌄ enclosing_range_start scip-cap npm @capire/orders 1.0.0 OrdersService/Orders#`@com.sap.vocabularies.UI.v1.Identification`.
    Identification: [ //Is the main field group
//  ^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . Identification.
//  ^^^^^^^^^^^^^^ definition scip-cap npm @capire/orders 1.0.0 OrdersService/Orders#`@com.sap.vocabularies.UI.v1.Identification`.
//                 kind Property
//                 display_name @Identification
//                 enclosing_symbol scip-cap npm @capire/orders 1.0.0 OrdersService/Orders#
//                 documentation
//                 > Annotation `@com.sap.vocabularies.UI.v1.Identification`
//                 relationship scip-odata odata OrdersService . Orders#`@com.sap.vocabularies.UI.v1.Identification`. reference
//                 relationship scip-odata odata com.sap.vocabularies.UI.v1 . Identification. reference
     {Value: createdBy, Label:'{i18n>Customer}'},
//    ^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . DataField#Value.
//           ^^^^^^^^^ reference scip-cap npm @sap/cds . managed#createdBy.
//                      ^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . DataField#Label.
     {Value: createdAt, Label:'{i18n>Date}'},
//    ^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . DataField#Value.
//           ^^^^^^^^^ reference scip-cap npm @sap/cds . managed#createdAt.
//                      ^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . DataField#Label.
//                                   ^^^^ reference scip-cap npm @capire/reviews 1.0.0 i18n:Date.
     {Value: OrderNo },
//    ^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . DataField#Value.
//           ^^^^^^^ reference scip-cap npm @capire/orders 1.0.0 sap/capire/orders/Orders#OrderNo.
    ],
//  ⌃ enclosing_range_end scip-cap npm @capire/orders 1.0.0 OrdersService/Orders#`@com.sap.vocabularies.UI.v1.Identification`.
//  ⌄ enclosing_range_start scip-cap npm @capire/orders 1.0.0 OrdersService/Orders#`@com.sap.vocabularies.UI.v1.HeaderFacets`.
    HeaderFacets: [
//  ^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . HeaderFacets.
//  ^^^^^^^^^^^^ definition scip-cap npm @capire/orders 1.0.0 OrdersService/Orders#`@com.sap.vocabularies.UI.v1.HeaderFacets`.
//               kind Property
//               display_name @HeaderFacets
//               enclosing_symbol scip-cap npm @capire/orders 1.0.0 OrdersService/Orders#
//               documentation
//               > Annotation `@com.sap.vocabularies.UI.v1.HeaderFacets`
//               relationship scip-odata odata OrdersService . Orders#`@com.sap.vocabularies.UI.v1.HeaderFacets`. reference
//               relationship scip-odata odata com.sap.vocabularies.UI.v1 . HeaderFacets. reference
     {$Type: 'UI.ReferenceFacet', Label: '{i18n>Created}', Target: '@UI.FieldGroup#Created'},
//            ^^^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . ReferenceFacet#
//                                ^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . ReferenceFacet#Label.
//                                                         ^^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . ReferenceFacet#Target.
//                                                                  ^^^^^^^^^^^^^^^^^^^^^^ reference scip-cap npm @capire/orders 1.0.0 OrdersService/Orders#`@com.sap.vocabularies.UI.v1.FieldGroup#Created`.
//                                                                   ^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . FieldGroup.
     {$Type: 'UI.ReferenceFacet', Label: '{i18n>Modified}', Target: '@UI.FieldGroup#Modified'},
//            ^^^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . ReferenceFacet#
//                                ^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . ReferenceFacet#Label.
//                                                          ^^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . ReferenceFacet#Target.
//                                                                   ^^^^^^^^^^^^^^^^^^^^^^^ reference scip-cap npm @capire/orders 1.0.0 OrdersService/Orders#`@com.sap.vocabularies.UI.v1.FieldGroup#Modified`.
//                                                                    ^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . FieldGroup.
    ],
//  ⌃ enclosing_range_end scip-cap npm @capire/orders 1.0.0 OrdersService/Orders#`@com.sap.vocabularies.UI.v1.HeaderFacets`.
//  ⌄ enclosing_range_start scip-cap npm @capire/orders 1.0.0 OrdersService/Orders#`@com.sap.vocabularies.UI.v1.Facets`.
    Facets: [
//  ^^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . Facets.
//  ^^^^^^ definition scip-cap npm @capire/orders 1.0.0 OrdersService/Orders#`@com.sap.vocabularies.UI.v1.Facets`.
//         kind Property
//         display_name @Facets
//         enclosing_symbol scip-cap npm @capire/orders 1.0.0 OrdersService/Orders#
//         documentation
//         > Annotation `@com.sap.vocabularies.UI.v1.Facets`
//         relationship scip-odata odata OrdersService . Orders#`@com.sap.vocabularies.UI.v1.Facets`. reference
//         relationship scip-odata odata com.sap.vocabularies.UI.v1 . Facets. reference
     {$Type: 'UI.ReferenceFacet', Label: '{i18n>Details}', Target: '@UI.FieldGroup#Details'},
//            ^^^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . ReferenceFacet#
//                                ^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . ReferenceFacet#Label.
//                                                         ^^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . ReferenceFacet#Target.
//                                                                  ^^^^^^^^^^^^^^^^^^^^^^ reference scip-cap npm @capire/orders 1.0.0 OrdersService/Orders#`@com.sap.vocabularies.UI.v1.FieldGroup#Details`.
//                                                                   ^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . FieldGroup.
     {$Type: 'UI.ReferenceFacet', Label: '{i18n>OrderItems}', Target: 'Items/@UI.LineItem'},
//            ^^^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . ReferenceFacet#
//                                ^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . ReferenceFacet#Label.
//                                                            ^^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . ReferenceFacet#Target.
//                                                                     ^^^^^ reference scip-cap npm @capire/orders 1.0.0 sap/capire/orders/Orders#Items.
//                                                                           ^^^^^^^^^^^^ reference scip-cap npm @capire/orders 1.0.0 sap/capire/orders/Orders#Items.`@com.sap.vocabularies.UI.v1.LineItem`.
//                                                                            ^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . LineItem.
    ],
//  ⌃ enclosing_range_end scip-cap npm @capire/orders 1.0.0 OrdersService/Orders#`@com.sap.vocabularies.UI.v1.Facets`.
//  ⌄ enclosing_range_start scip-cap npm @capire/orders 1.0.0 OrdersService/Orders#`@com.sap.vocabularies.UI.v1.FieldGroup#Details`.
    FieldGroup#Details: {
//  ^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . FieldGroup.
//  ^^^^^^^^^^ definition scip-cap npm @capire/orders 1.0.0 OrdersService/Orders#`@com.sap.vocabularies.UI.v1.FieldGroup#Details`.
//             kind Property
//             display_name @FieldGroup#Details
//             enclosing_symbol scip-cap npm @capire/orders 1.0.0 OrdersService/Orders#
//             documentation
//             > Annotation `@com.sap.vocabularies.UI.v1.FieldGroup#Details`
//             relationship scip-odata odata OrdersService . Orders#`@com.sap.vocabularies.UI.v1.FieldGroup#Details`. reference
//             relationship scip-odata odata com.sap.vocabularies.UI.v1 . FieldGroup. reference
     Data: [
//   ^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . FieldGroupType#Data.
      {Value: currency.code, Label:'{i18n>Currency}'}
//     ^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . DataField#Value.
//            ^^^^^^^^ reference scip-cap npm @capire/orders 1.0.0 sap/capire/orders/Orders#currency.
//                     ^^^^ reference scip-cap npm @sap/cds . sap/common/Currencies#code.
//                           ^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . DataField#Label.
//                                        ^^^^^^^^ reference scip-cap npm @capire/bookstore 1.0.0 i18n:Currency.
     ]
    },
//  ⌃ enclosing_range_end scip-cap npm @capire/orders 1.0.0 OrdersService/Orders#`@com.sap.vocabularies.UI.v1.FieldGroup#Details`.
//  ⌄ enclosing_range_start scip-cap npm @capire/orders 1.0.0 OrdersService/Orders#`@com.sap.vocabularies.UI.v1.FieldGroup#Created`.
    FieldGroup#Created: {
//  ^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . FieldGroup.
//  ^^^^^^^^^^ definition scip-cap npm @capire/orders 1.0.0 OrdersService/Orders#`@com.sap.vocabularies.UI.v1.FieldGroup#Created`.
//             kind Property
//             display_name @FieldGroup#Created
//             enclosing_symbol scip-cap npm @capire/orders 1.0.0 OrdersService/Orders#
//             documentation
//             > Annotation `@com.sap.vocabularies.UI.v1.FieldGroup#Created`
//             relationship scip-odata odata OrdersService . Orders#`@com.sap.vocabularies.UI.v1.FieldGroup#Created`. reference
//             relationship scip-odata odata com.sap.vocabularies.UI.v1 . FieldGroup. reference
     Data: [
//   ^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . FieldGroupType#Data.
      {Value: createdBy},
//     ^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . DataField#Value.
//            ^^^^^^^^^ reference scip-cap npm @sap/cds . managed#createdBy.
      {Value: createdAt},
//     ^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . DataField#Value.
//            ^^^^^^^^^ reference scip-cap npm @sap/cds . managed#createdAt.
     ]
    },
//  ⌃ enclosing_range_end scip-cap npm @capire/orders 1.0.0 OrdersService/Orders#`@com.sap.vocabularies.UI.v1.FieldGroup#Created`.
//  ⌄ enclosing_range_start scip-cap npm @capire/orders 1.0.0 OrdersService/Orders#`@com.sap.vocabularies.UI.v1.FieldGroup#Modified`.
    FieldGroup#Modified: {
//  ^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . FieldGroup.
//  ^^^^^^^^^^ definition scip-cap npm @capire/orders 1.0.0 OrdersService/Orders#`@com.sap.vocabularies.UI.v1.FieldGroup#Modified`.
//             kind Property
//             display_name @FieldGroup#Modified
//             enclosing_symbol scip-cap npm @capire/orders 1.0.0 OrdersService/Orders#
//             documentation
//             > Annotation `@com.sap.vocabularies.UI.v1.FieldGroup#Modified`
//             relationship scip-odata odata OrdersService . Orders#`@com.sap.vocabularies.UI.v1.FieldGroup#Modified`. reference
//             relationship scip-odata odata com.sap.vocabularies.UI.v1 . FieldGroup. reference
     Data: [
//   ^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . FieldGroupType#Data.
      {Value: modifiedBy},
//     ^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . DataField#Value.
//            ^^^^^^^^^^ reference scip-cap npm @sap/cds . managed#modifiedBy.
      {Value: modifiedAt},
//     ^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . DataField#Value.
//            ^^^^^^^^^^ reference scip-cap npm @sap/cds . managed#modifiedAt.
     ]
    },
//  ⌃ enclosing_range_end scip-cap npm @capire/orders 1.0.0 OrdersService/Orders#`@com.sap.vocabularies.UI.v1.FieldGroup#Modified`.
   },
  ) {
//           ⌄ enclosing_range_start scip-cap npm @sap/cds . managed#createdAt.`@com.sap.vocabularies.UI.v1.HiddenFilter`.
   createdAt @UI.HiddenFilter:false;
// ^^^^^^^^^ reference scip-cap npm @sap/cds . managed#createdAt.
//            ^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . HiddenFilter.
//            ^^^^^^^^^^^^^^^ definition scip-cap npm @sap/cds . managed#createdAt.`@com.sap.vocabularies.UI.v1.HiddenFilter`.
//                            kind Property
//                            display_name @HiddenFilter
//                            enclosing_symbol scip-cap npm @sap/cds . managed#createdAt.
//                            documentation
//                            > Annotation `@com.sap.vocabularies.UI.v1.HiddenFilter`
//                            relationship scip-odata odata com.sap.vocabularies.UI.v1 . HiddenFilter. reference
//                                ⌃ enclosing_range_end scip-cap npm @sap/cds . managed#createdAt.`@com.sap.vocabularies.UI.v1.HiddenFilter`.
//           ⌄ enclosing_range_start scip-cap npm @sap/cds . managed#createdBy.`@com.sap.vocabularies.UI.v1.HiddenFilter`.
   createdBy @UI.HiddenFilter:false;
// ^^^^^^^^^ reference scip-cap npm @sap/cds . managed#createdBy.
//            ^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . HiddenFilter.
//            ^^^^^^^^^^^^^^^ definition scip-cap npm @sap/cds . managed#createdBy.`@com.sap.vocabularies.UI.v1.HiddenFilter`.
//                            kind Property
//                            display_name @HiddenFilter
//                            enclosing_symbol scip-cap npm @sap/cds . managed#createdBy.
//                            documentation
//                            > Annotation `@com.sap.vocabularies.UI.v1.HiddenFilter`
//                            relationship scip-odata odata com.sap.vocabularies.UI.v1 . HiddenFilter. reference
//                                ⌃ enclosing_range_end scip-cap npm @sap/cds . managed#createdBy.`@com.sap.vocabularies.UI.v1.HiddenFilter`.
//                  ⌄ enclosing_range_start scip-cap npm @sap/cds . cuid#ID.`@com.sap.vocabularies.UI.v1.Hidden`.
          ID        @UI.Hidden;
//        ^^ reference scip-cap npm @sap/cds . cuid#ID.
//                   ^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . Hidden.
//                   ^^^^^^^^^ definition scip-cap npm @sap/cds . cuid#ID.`@com.sap.vocabularies.UI.v1.Hidden`.
//                             kind Property
//                             display_name @Hidden
//                             enclosing_symbol scip-cap npm @sap/cds . cuid#ID.
//                             documentation
//                             > Annotation `@com.sap.vocabularies.UI.v1.Hidden`
//                             relationship scip-odata odata com.sap.vocabularies.UI.v1 . Hidden. reference
//                           ⌃ enclosing_range_end scip-cap npm @sap/cds . cuid#ID.`@com.sap.vocabularies.UI.v1.Hidden`.
  };
  
  
  
  annotate OrdersService.Orders.Items with @(
//         ^^^^^^^^^^^^^ reference scip-cap npm @capire/orders 1.0.0 OrdersService/
//                       ^^^^^^ reference scip-cap npm @capire/orders 1.0.0 OrdersService/Orders#
//                              ^^^^^ reference scip-cap npm @capire/orders 1.0.0 sap/capire/orders/Orders#Items.
   UI: {
//  ⌄ enclosing_range_start scip-cap npm @capire/orders 1.0.0 sap/capire/orders/Orders#Items.`@com.sap.vocabularies.UI.v1.LineItem`.
    LineItem: [
//  ^^^^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . LineItem.
//  ^^^^^^^^ definition scip-cap npm @capire/orders 1.0.0 sap/capire/orders/Orders#Items.`@com.sap.vocabularies.UI.v1.LineItem`.
//           kind Property
//           display_name @LineItem
//           enclosing_symbol scip-cap npm @capire/orders 1.0.0 sap/capire/orders/Orders#Items.
//           documentation
//           > Annotation `@com.sap.vocabularies.UI.v1.LineItem`
//           relationship scip-odata odata com.sap.vocabularies.UI.v1 . LineItem. reference
     {Value: product_ID, Label:'{i18n>ProductID}'},
//    ^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . DataField#Value.
//           ^^^^^^^ reference scip-cap npm @capire/orders 1.0.0 sap/capire/orders/Orders#Items.product.
//                   ^^ reference scip-cap npm @capire/orders 1.0.0 sap/capire/orders/Products#ID.
//                       ^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . DataField#Label.
     {Value: title, Label:'{i18n>ProductTitle}'},
//    ^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . DataField#Value.
//           ^^^^^ reference scip-cap npm @capire/orders 1.0.0 sap/capire/orders/Orders#Items.title.
//                  ^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . DataField#Label.
     {Value: price, Label:'{i18n>UnitPrice}'},
//    ^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . DataField#Value.
//           ^^^^^ reference scip-cap npm @capire/orders 1.0.0 sap/capire/orders/Orders#Items.price.
//                  ^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . DataField#Label.
     {Value: quantity, Label:'{i18n>Quantity}'},
//    ^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . DataField#Value.
//           ^^^^^^^^ reference scip-cap npm @capire/orders 1.0.0 sap/capire/orders/Orders#Items.quantity.
//                     ^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . DataField#Label.
    ],
//  ⌃ enclosing_range_end scip-cap npm @capire/orders 1.0.0 sap/capire/orders/Orders#Items.`@com.sap.vocabularies.UI.v1.LineItem`.
//  ⌄ enclosing_range_start scip-cap npm @capire/orders 1.0.0 sap/capire/orders/Orders#Items.`@com.sap.vocabularies.UI.v1.Identification`.
    Identification: [ //Is the main field group
//  ^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . Identification.
//  ^^^^^^^^^^^^^^ definition scip-cap npm @capire/orders 1.0.0 sap/capire/orders/Orders#Items.`@com.sap.vocabularies.UI.v1.Identification`.
//                 kind Property
//                 display_name @Identification
//                 enclosing_symbol scip-cap npm @capire/orders 1.0.0 sap/capire/orders/Orders#Items.
//                 documentation
//                 > Annotation `@com.sap.vocabularies.UI.v1.Identification`
//                 relationship scip-odata odata com.sap.vocabularies.UI.v1 . Identification. reference
     {Value: quantity, Label:'{i18n>Quantity}'},
//    ^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . DataField#Value.
//           ^^^^^^^^ reference scip-cap npm @capire/orders 1.0.0 sap/capire/orders/Orders#Items.quantity.
//                     ^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . DataField#Label.
     {Value: title, Label:'{i18n>Product}'},
//    ^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . DataField#Value.
//           ^^^^^ reference scip-cap npm @capire/orders 1.0.0 sap/capire/orders/Orders#Items.title.
//                  ^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . DataField#Label.
     {Value: price, Label:'{i18n>UnitPrice}'},
//    ^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . DataField#Value.
//           ^^^^^ reference scip-cap npm @capire/orders 1.0.0 sap/capire/orders/Orders#Items.price.
//                  ^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . DataField#Label.
    ],
//  ⌃ enclosing_range_end scip-cap npm @capire/orders 1.0.0 sap/capire/orders/Orders#Items.`@com.sap.vocabularies.UI.v1.Identification`.
//  ⌄ enclosing_range_start scip-cap npm @capire/orders 1.0.0 sap/capire/orders/Orders#Items.`@com.sap.vocabularies.UI.v1.Facets`.
    Facets: [
//  ^^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . Facets.
//  ^^^^^^ definition scip-cap npm @capire/orders 1.0.0 sap/capire/orders/Orders#Items.`@com.sap.vocabularies.UI.v1.Facets`.
//         kind Property
//         display_name @Facets
//         enclosing_symbol scip-cap npm @capire/orders 1.0.0 sap/capire/orders/Orders#Items.
//         documentation
//         > Annotation `@com.sap.vocabularies.UI.v1.Facets`
//         relationship scip-odata odata com.sap.vocabularies.UI.v1 . Facets. reference
     {$Type: 'UI.ReferenceFacet', Label: '{i18n>OrderItems}', Target: '@UI.Identification'},
//            ^^^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . ReferenceFacet#
//                                ^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . ReferenceFacet#Label.
//                                                            ^^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . ReferenceFacet#Target.
//                                                                     ^^^^^^^^^^^^^^^^^^ reference scip-cap npm @capire/orders 1.0.0 sap/capire/orders/Orders#Items.`@com.sap.vocabularies.UI.v1.Identification`.
//                                                                      ^^^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . Identification.
    ],
//  ⌃ enclosing_range_end scip-cap npm @capire/orders 1.0.0 sap/capire/orders/Orders#Items.`@com.sap.vocabularies.UI.v1.Facets`.
   },
  ) {
   quantity @(
// ^^^^^^^^ reference scip-cap npm @capire/orders 1.0.0 sap/capire/orders/Orders#Items.quantity.
//  ⌄ enclosing_range_start scip-cap npm @capire/orders 1.0.0 sap/capire/orders/Orders#Items.quantity.`@com.sap.vocabularies.Common.v1.FieldControl`.
    Common.FieldControl: #Mandatory
//  ^^^^^^^^^^^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . FieldControl.
//  ^^^^^^^^^^^^^^^^^^^ definition scip-cap npm @capire/orders 1.0.0 sap/capire/orders/Orders#Items.quantity.`@com.sap.vocabularies.Common.v1.FieldControl`.
//                      kind Property
//                      display_name @FieldControl
//                      enclosing_symbol scip-cap npm @capire/orders 1.0.0 sap/capire/orders/Orders#Items.quantity.
//                      documentation
//                      > Annotation `@com.sap.vocabularies.Common.v1.FieldControl`
//                      relationship scip-odata odata com.sap.vocabularies.Common.v1 . FieldControl. reference
//                        ^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.Common.v1 . FieldControlType#Mandatory.
//                                ⌃ enclosing_range_end scip-cap npm @capire/orders 1.0.0 sap/capire/orders/Orders#Items.quantity.`@com.sap.vocabularies.Common.v1.FieldControl`.
   );
//                 ⌄ enclosing_range_start scip-cap npm @capire/orders 1.0.0 sap/capire/orders/Orders#Items.ID.`@com.sap.vocabularies.UI.v1.Hidden`.
          ID       @UI.Hidden;
//        ^^ reference scip-cap npm @capire/orders 1.0.0 sap/capire/orders/Orders#Items.ID.
//                  ^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . Hidden.
//                  ^^^^^^^^^ definition scip-cap npm @capire/orders 1.0.0 sap/capire/orders/Orders#Items.ID.`@com.sap.vocabularies.UI.v1.Hidden`.
//                            kind Property
//                            display_name @Hidden
//                            enclosing_symbol scip-cap npm @capire/orders 1.0.0 sap/capire/orders/Orders#Items.ID.
//                            documentation
//                            > Annotation `@com.sap.vocabularies.UI.v1.Hidden`
//                            relationship scip-odata odata com.sap.vocabularies.UI.v1 . Hidden. reference
//                          ⌃ enclosing_range_end scip-cap npm @capire/orders 1.0.0 sap/capire/orders/Orders#Items.ID.`@com.sap.vocabularies.UI.v1.Hidden`.
//                 ⌄ enclosing_range_start scip-cap npm @capire/orders 1.0.0 sap/capire/orders/Orders#Items.up_.`@com.sap.vocabularies.UI.v1.Hidden`.
          up_      @UI.Hidden;
//        ^^^ reference scip-cap npm @capire/orders 1.0.0 sap/capire/orders/Orders#Items.up_.
//                  ^^^^^^^^^ reference scip-odata odata com.sap.vocabularies.UI.v1 . Hidden.
//                  ^^^^^^^^^ definition scip-cap npm @capire/orders 1.0.0 sap/capire/orders/Orders#Items.up_.`@com.sap.vocabularies.UI.v1.Hidden`.
//                            kind Property
//                            display_name @Hidden
//                            enclosing_symbol scip-cap npm @capire/orders 1.0.0 sap/capire/orders/Orders#Items.up_.
//                            documentation
//                            > Annotation `@com.sap.vocabularies.UI.v1.Hidden`
//                            relationship scip-odata odata com.sap.vocabularies.UI.v1 . Hidden. reference
//                          ⌃ enclosing_range_end scip-cap npm @capire/orders 1.0.0 sap/capire/orders/Orders#Items.up_.`@com.sap.vocabularies.UI.v1.Hidden`.
  
  };
  
