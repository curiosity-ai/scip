  sap.ui.define([
   "sap/ui/core/Control",
//  ^^^^^^^^^^^^^^^^^^^ reference scip-ui5 ui5 sap.ui.core . sap/ui/core/Control#
   "sap/ui/core/Icon"
//  ^^^^^^^^^^^^^^^^ reference scip-ui5 ui5 sap.ui.core . sap/ui/core/Icon#
  ], function (Control, Icon) {
   "use strict";
  
   // A custom control: its metadata members are what XML views can set.
   return Control.extend("demo.shop.control.Rating", {
//                        ^^^^^^^^^^^^^^^^^^^^^^^^ definition scip-ui5 ui5 demo.shop 1.2.0 demo/shop/control/Rating#
//                                                 kind Class
//                                                 display_name Rating
//                                                 documentation
//                                                 > Module demo.shop.control.Rating
    metadata: {
//  ^^^^^^^^ definition scip-typescript npm demo-shop 1.0.0 webapp/control/`Rating.js`/metadata0:
//           kind Property
//           display_name metadata
//           documentation
//           > Member metadata of demo.shop.control.Rating
     properties: {
      value: { type: "float", defaultValue: 0 },
//    ^^^^^ definition scip-ui5 ui5 demo.shop 1.2.0 demo/shop/control/Rating#value.
//          kind Property
//          display_name value
//          documentation
//          > ```
//          > (property) demo.shop.control.Rating#value: float
//          > ```
      maxValue: "int"
//    ^^^^^^^^ definition scip-ui5 ui5 demo.shop 1.2.0 demo/shop/control/Rating#maxValue.
//             kind Property
//             display_name maxValue
//             documentation
//             > ```
//             > (property) demo.shop.control.Rating#maxValue: int
//             > ```
     },
     events: {
      change: {}
//    ^^^^^^ definition scip-ui5 ui5 demo.shop 1.2.0 demo/shop/control/Rating#change.
//           kind Event
//           display_name change
//           documentation
//           > ```
//           > (event) demo.shop.control.Rating#change
//           > ```
     },
     aggregations: {
      icons: { type: "sap.ui.core.Icon", multiple: true }
//    ^^^^^ definition scip-ui5 ui5 demo.shop 1.2.0 demo/shop/control/Rating#icons.
//          kind Field
//          display_name icons
//          documentation
//          > ```
//          > (aggregation) demo.shop.control.Rating#icons: sap.ui.core.Icon[]
//          > ```
     },
     defaultAggregation: "icons"
    },
  
    renderer: function (oRm, oControl) {
//  ^^^^^^^^ definition scip-typescript npm demo-shop 1.0.0 webapp/control/`Rating.js`/renderer0:
//           kind Method
//           display_name renderer
//           documentation
//           > Method renderer of demo.shop.control.Rating
     oRm.openStart("div", oControl).openEnd().close("div");
    }
   });
  });
  
