  import Control from "sap/ui/core/Control";
//                     ^^^^^^^^^^^^^^^^^^^ reference scip-ui5 ui5 sap.ui.core . sap/ui/core/Control#
  import type { MetadataOptions } from "sap/ui/core/Element";
//                                      ^^^^^^^^^^^^^^^^^^^ reference scip-ui5 ui5 sap.ui.core . sap/ui/core/Element#
  import type RenderManager from "sap/ui/core/RenderManager";
//                                ^^^^^^^^^^^^^^^^^^^^^^^^^ reference scip-ui5 ui5 sap.ui.core . sap/ui/core/RenderManager#
  
  /**
   * @namespace demo.shop.control
   */
  export default class Badge extends Control {
//                     ^^^^^ definition scip-ui5 ui5 demo.shop 1.2.0 demo/shop/control/Badge#
//                           kind Class
//                           display_name Badge
//                           documentation
//                           > Module demo.shop.control.Badge
//                           relationship scip-typescript npm demo-shop 1.0.0 webapp/control/`Badge.ts`/Badge# reference definition
//                     ^^^^^ definition scip-typescript npm demo-shop 1.0.0 webapp/control/`Badge.ts`/Badge#
//                           kind Class
//                           display_name Badge
//                           documentation
//                           > Class Badge (webapp/control/Badge.ts)
//                     _____ synthetic_definition scip-ui5 ui5 demo.shop 1.2.0 demo/shop/control/Badge#
//                           kind Class
//                           display_name Badge
//                           documentation
//                           > Module demo.shop.control.Badge
//                           relationship scip-typescript npm demo-shop 1.0.0 webapp/control/`Badge.ts`/Badge# reference definition
   static readonly metadata: MetadataOptions = {
//                 ^^^^^^^^ definition scip-typescript npm demo-shop 1.0.0 webapp/control/`Badge.ts`/Badge#metadata.
//                          kind Property
//                          display_name metadata
//                          documentation
//                          > Member metadata of demo.shop.control.Badge
    properties: {
     text: "string",
//   ^^^^ definition scip-ui5 ui5 demo.shop 1.2.0 demo/shop/control/Badge#text.
//        kind Property
//        display_name text
//        documentation
//        > ```
//        > (property) demo.shop.control.Badge#text: string
//        > ```
     highlighted: { type: "boolean", defaultValue: false }
//   ^^^^^^^^^^^ definition scip-ui5 ui5 demo.shop 1.2.0 demo/shop/control/Badge#highlighted.
//               kind Property
//               display_name highlighted
//               documentation
//               > ```
//               > (property) demo.shop.control.Badge#highlighted: boolean
//               > ```
    },
    events: {
     press: {}
//   ^^^^^ definition scip-ui5 ui5 demo.shop 1.2.0 demo/shop/control/Badge#press.
//         kind Event
//         display_name press
//         documentation
//         > ```
//         > (event) demo.shop.control.Badge#press
//         > ```
    }
   };
  
   static renderer = {
//        ^^^^^^^^ definition scip-typescript npm demo-shop 1.0.0 webapp/control/`Badge.ts`/Badge#renderer.
//                 kind Property
//                 display_name renderer
//                 documentation
//                 > Member renderer of demo.shop.control.Badge
    apiVersion: 2,
    render(rm: RenderManager, control: Badge): void {
     rm.openStart("span", control).openEnd().close("span");
    }
   };
  }
  
