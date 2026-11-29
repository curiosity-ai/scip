  import Controller from "sap/ui/core/mvc/Controller";
//                        ^^^^^^^^^^^^^^^^^^^^^^^^^^ reference scip-ui5 ui5 sap.ui.core . sap/ui/core/mvc/Controller#
  import History from "sap/ui/core/routing/History";
//                     ^^^^^^^^^^^^^^^^^^^^^^^^^^^ reference scip-ui5 ui5 sap.ui.core . sap/ui/core/routing/History#
  
  /**
   * @namespace demo.shop.controller
   */
  export default class ProductDetail extends Controller {
//                     ^^^^^^^^^^^^^ definition scip-ui5 ui5 demo.shop 1.2.0 demo/shop/controller/ProductDetail#
//                                   kind Class
//                                   display_name ProductDetail
//                                   documentation
//                                   > Controller demo.shop.controller.ProductDetail
   public onInit(): void {
//        ^^^^^^ definition scip-ui5 ui5 demo.shop 1.2.0 demo/shop/controller/ProductDetail#onInit().
//               kind Method
//               display_name onInit
//               documentation
//               > Method onInit of demo.shop.controller.ProductDetail
    this.getOwnerComponent().getRouter().getRoute("detail").attachPatternMatched(this.onMatched, this);
//                                                 ^^^^^^ reference scip-ui5 ui5 demo.shop 1.2.0 demo/shop/Component#routes.detail.
   }
  
   private onMatched = (event: unknown): void => {
//         ^^^^^^^^^ definition scip-ui5 ui5 demo.shop 1.2.0 demo/shop/controller/ProductDetail#onMatched().
//                   kind Method
//                   display_name onMatched
//                   documentation
//                   > Method onMatched of demo.shop.controller.ProductDetail
    this.byId("detailPage");
//             ^^^^^^^^^^ reference scip-ui5 ui5 demo.shop 1.2.0 demo/shop/view/`ProductDetail.view`#detailPage.
   };
  
   public onNavBack(): void {
//        ^^^^^^^^^ definition scip-ui5 ui5 demo.shop 1.2.0 demo/shop/controller/ProductDetail#onNavBack().
//                  kind Method
//                  display_name onNavBack
//                  documentation
//                  > Method onNavBack of demo.shop.controller.ProductDetail
    if (History.getInstance().getPreviousHash() !== undefined) {
     window.history.go(-1);
    } else {
     this.getOwnerComponent().getRouter().navTo("list", {}, true);
//                                               ^^^^ reference scip-ui5 ui5 demo.shop 1.2.0 demo/shop/Component#routes.list.
    }
   }
  }
  
