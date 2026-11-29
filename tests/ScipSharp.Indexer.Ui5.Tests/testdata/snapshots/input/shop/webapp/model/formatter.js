sap.ui.define([], function () {
	"use strict";

	return {
		statusText: function (sStatus) {
			return sStatus === "Available" ? "In stock" : "Sold out";
		},

		icon: function (sStatus) {
			return sStatus === "Available" ? "sap-icon://accept" : "sap-icon://decline";
		}
	};
});
