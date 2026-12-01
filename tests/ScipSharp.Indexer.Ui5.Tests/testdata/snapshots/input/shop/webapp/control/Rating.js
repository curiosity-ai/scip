sap.ui.define([
	"sap/ui/core/Control",
	"sap/ui/core/Icon"
], function (Control, Icon) {
	"use strict";

	// A custom control: its metadata members are what XML views can set.
	return Control.extend("demo.shop.control.Rating", {
		metadata: {
			properties: {
				value: { type: "float", defaultValue: 0 },
				maxValue: "int"
			},
			events: {
				change: {}
			},
			aggregations: {
				icons: { type: "sap.ui.core.Icon", multiple: true }
			},
			defaultAggregation: "icons"
		},

		renderer: function (oRm, oControl) {
			oRm.openStart("div", oControl).openEnd().close("div");
		}
	});
});
