  sap.ui.define([
   "sap/ui/core/mvc/Controller",
//  ^^^^^^^^^^^^^^^^^^^^^^^^^^ reference scip-ui5 ui5 sap.ui.core . sap/ui/core/mvc/Controller#
   "sap/m/MessageToast",
//  ^^^^^^^^^^^^^^^^^^ reference scip-ui5 ui5 sap.m . sap/m/MessageToast#
   "demo/shop/model/formatter"
//  ^^^^^^^^^^^^^^^^^^^^^^^^^ reference scip-ui5 ui5 demo.shop 1.2.0 demo/shop/model/formatter#
  ], function (Controller, MessageToast, formatter) {
   "use strict";
  
   return Controller.extend("demo.shop.controller.ProductList", {
//                           ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^ definition scip-ui5 ui5 demo.shop 1.2.0 demo/shop/controller/ProductList#
//                                                            kind Class
//                                                            display_name ProductList
//                                                            documentation
//                                                            > Controller demo.shop.controller.ProductList
    formatter: formatter,
//  ^^^^^^^^^ definition scip-typescript npm demo-shop 1.0.0 webapp/controller/`ProductList.controller.js`/formatter0:
//            kind Property
//            display_name formatter
//            documentation
//            > Member formatter of demo.shop.controller.ProductList
  
    onInit: function () {
//  ^^^^^^ definition scip-typescript npm demo-shop 1.0.0 webapp/controller/`ProductList.controller.js`/onInit0:
//         kind Method
//         display_name onInit
//         documentation
//         > Method onInit of demo.shop.controller.ProductList
     this.getView().setModel(this.getOwnerComponent().getModel("i18n"), "texts");
//                                                              ^^^^ reference scip-ui5 ui5 demo.shop 1.2.0 demo/shop/Component#models.i18n.
    },
  
    onSearch: function (oEvent) {
//  ^^^^^^^^ definition scip-typescript npm demo-shop 1.0.0 webapp/controller/`ProductList.controller.js`/onSearch0:
//           kind Method
//           display_name onSearch
//           documentation
//           > Method onSearch of demo.shop.controller.ProductList
     var oTable = this.byId("productTable");
//                           ^^^^^^^^^^^^ reference scip-ui5 ui5 demo.shop 1.2.0 demo/shop/view/`ProductList.view`#productTable.
     oTable.getBinding("items").filter([]);
    },
  
    onPress: function (oEvent, sId) {
//  ^^^^^^^ definition scip-typescript npm demo-shop 1.0.0 webapp/controller/`ProductList.controller.js`/onPress0:
//          kind Method
//          display_name onPress
//          documentation
//          > Method onPress of demo.shop.controller.ProductList
     this.getOwnerComponent().getRouter().navTo("detail", { id: sId });
//                                               ^^^^^^ reference scip-ui5 ui5 demo.shop 1.2.0 demo/shop/Component#routes.detail.
    },
  
    onDataReceived() {
//  ^^^^^^^^^^^^^^ definition scip-ui5 ui5 demo.shop 1.2.0 demo/shop/controller/ProductList#onDataReceived().
//                 kind Method
//                 display_name onDataReceived
//                 documentation
//                 > Method onDataReceived of demo.shop.controller.ProductList
     var sText = this.getView().getModel("i18n").getResourceBundle().getText("productCount");
//                                        ^^^^ reference scip-ui5 ui5 demo.shop 1.2.0 demo/shop/Component#models.i18n.
//                                                                            ^^^^^^^^^^^^ reference scip-ui5 ui5 demo.shop 1.2.0 demo/shop/i18n/i18n#productCount.
     MessageToast.show(sText);
    },
  
    onOpenDialog: async function () {
//  ^^^^^^^^^^^^ definition scip-typescript npm demo-shop 1.0.0 webapp/controller/`ProductList.controller.js`/onOpenDialog0:
//               kind Method
//               display_name onOpenDialog
//               documentation
//               > Method onOpenDialog of demo.shop.controller.ProductList
     this.oDialog ??= await this.loadFragment({ name: "demo.shop.view.HelloDialog" });
//                                                     ^^^^^^^^^^^^^^^^^^^^^^^^^^ reference scip-ui5 ui5 demo.shop 1.2.0 demo/shop/view/`HelloDialog.fragment`#
     this.oDialog.open();
    },
  
    onCloseDialog: function () {
//  ^^^^^^^^^^^^^ definition scip-typescript npm demo-shop 1.0.0 webapp/controller/`ProductList.controller.js`/onCloseDialog0:
//                kind Method
//                display_name onCloseDialog
//                documentation
//                > Method onCloseDialog of demo.shop.controller.ProductList
     this.byId("helloDialog").close();
//              ^^^^^^^^^^^ reference scip-ui5 ui5 demo.shop 1.2.0 demo/shop/view/`HelloDialog.fragment`#helloDialog.
    }
   });
  });
  
