// See https://svelte.dev/docs/kit/types#app.d.ts
// for information about these interfaces
import { api } from '$lib/api';

declare global {
	namespace App {
		// interface Error {}
		interface Locals {
			client: typeof api;
		}
		// interface PageData {}
		// interface PageState {}
		// interface Platform {}
	}
}

export {};
