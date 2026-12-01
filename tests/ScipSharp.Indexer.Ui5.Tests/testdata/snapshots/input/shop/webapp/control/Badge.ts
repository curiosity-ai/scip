import Control from "sap/ui/core/Control";
import type { MetadataOptions } from "sap/ui/core/Element";
import type RenderManager from "sap/ui/core/RenderManager";

/**
 * @namespace demo.shop.control
 */
export default class Badge extends Control {
	static readonly metadata: MetadataOptions = {
		properties: {
			text: "string",
			highlighted: { type: "boolean", defaultValue: false }
		},
		events: {
			press: {}
		}
	};

	static renderer = {
		apiVersion: 2,
		render(rm: RenderManager, control: Badge): void {
			rm.openStart("span", control).openEnd().close("span");
		}
	};
}
