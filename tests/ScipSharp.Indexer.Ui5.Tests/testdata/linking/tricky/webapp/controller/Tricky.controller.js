sap.ui.define(["sap/ui/core/mvc/Controller", "sap/ui/model/json/JSONModel"], function (Controller, JSONModel) {
	"use strict";

	var helpers = { onSave: function () {}, label: "x" };
	var re = /{onSave:/g;
	var tpl = `${ "{" } onSave: ${ { onSave: 1 }.onSave }`;
	var { onSave: alias } = helpers;
	var cb = ({ onSave }) => onSave;
	var flag = helpers ? helpers.label : { label: "y" };

	return Controller.extend("my.app.controller.Tricky", {
		onInit: function () {
			this.getView().setModel(new JSONModel({ onSave: false }));
			if (re.test(tpl)) { alias(); cb({}); }
		},
		onSave: function () {},
		onCancel: (e) => { switch (e) { case 1: { break; } default: { flag = { onCancel: 2 }; } } },
		onDelete: async function () {},
		onShorthand() {},
		"onQuoted": function () {},
		formatter: helpers
	});
});
