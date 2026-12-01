import Controller from "sap/ui/core/mvc/Controller";

type Options = { onPress: number; nested: { onLoad: string } };

interface Shape {
	onPress(): void;
}

/**
 * @namespace my.app.controller
 */
export default class Main extends Controller {
	private counter = 0;
	private readonly options: Options = { onPress: 1, nested: { onLoad: "x" } };

	public static helper(): void {}

	onInit(): void {
		const o = { onPress: this.counter };
		void o;
	}

	onPress = (): void => {
		this.counter++;
	};

	async onLoad(): Promise<void> {
		await Promise.resolve();
	}

	protected onOverload(a: string): void;
	protected onOverload(a: unknown): void {
		void a;
	}

	get value(): number {
		return 1;
	}

	onTyped: (x: { a: string }) => void = () => {};
}

export const shape: Shape = { onPress() {} };
