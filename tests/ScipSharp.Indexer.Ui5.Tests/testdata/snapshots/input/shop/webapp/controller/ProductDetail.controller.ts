import Controller from "sap/ui/core/mvc/Controller";
import History from "sap/ui/core/routing/History";

/**
 * @namespace demo.shop.controller
 */
export default class ProductDetail extends Controller {
	public onInit(): void {
		this.getOwnerComponent().getRouter().getRoute("detail").attachPatternMatched(this.onMatched, this);
	}

	private onMatched = (event: unknown): void => {
		this.byId("detailPage");
	};

	public onRatingChange(): void {
		this.byId("detailPage");
	}

	public onNavBack(): void {
		if (History.getInstance().getPreviousHash() !== undefined) {
			window.history.go(-1);
		} else {
			this.getOwnerComponent().getRouter().navTo("list", {}, true);
		}
	}
}
