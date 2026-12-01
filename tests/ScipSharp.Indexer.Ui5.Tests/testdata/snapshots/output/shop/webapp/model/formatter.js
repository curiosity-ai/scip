  sap.ui.define([], function () {
//       ^^^^^^ definition scip-ui5 ui5 demo.shop 1.2.0 demo/shop/model/formatter#
//              kind Class
//              display_name formatter
//              documentation
//              > Module demo.shop.model.formatter
   "use strict";
  
   return {
    statusText: function (sStatus) {
//  ^^^^^^^^^^ definition scip-typescript npm demo-shop 1.0.0 webapp/model/`formatter.js`/statusText0:
//             kind Method
//             display_name statusText
//             documentation
//             > Method statusText of demo.shop.model.formatter
     return sStatus === "Available" ? "In stock" : "Sold out";
    },
  
    icon: function (sStatus) {
//  ^^^^ definition scip-typescript npm demo-shop 1.0.0 webapp/model/`formatter.js`/icon0:
//       kind Method
//       display_name icon
//       documentation
//       > Method icon of demo.shop.model.formatter
     return sStatus === "Available" ? "sap-icon://accept" : "sap-icon://decline";
    }
   };
  });
  
