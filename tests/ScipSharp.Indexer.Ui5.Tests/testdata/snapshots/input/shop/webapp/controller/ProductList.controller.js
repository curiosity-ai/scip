sap.ui.define([
	"sap/ui/core/mvc/Controller",
	"sap/m/MessageToast",
	"demo/shop/model/formatter"
], function (Controller, MessageToast, formatter) {
	"use strict";

	return Controller.extend("demo.shop.controller.ProductList", {
		formatter: formatter,

		onInit: function () {
			this.getView().setModel(this.getOwnerComponent().getModel("i18n"), "texts");
		},

		onSearch: function (oEvent) {
			var oTable = this.byId("productTable");
			oTable.getBinding("items").filter([]);
		},

		onPress: function (oEvent, sId) {
			this.getOwnerComponent().getRouter().navTo("detail", { id: sId });
		},

		onDataReceived() {
			var sText = this.getView().getModel("i18n").getResourceBundle().getText("productCount");
			MessageToast.show(sText);
		},

		onOpenDialog: async function () {
			this.oDialog ??= await this.loadFragment({ name: "demo.shop.view.HelloDialog" });
			this.oDialog.open();
		},

		onCloseDialog: function () {
			this.byId("helloDialog").close();
		}
	});
});
