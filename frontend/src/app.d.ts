// See https://svelte.dev/docs/kit/types#app.d.ts
// for information about these interfaces
import { api, SessionData } from '$lib/api';
import type { ThemeController } from '$lib/state.svelte';

declare global {
	namespace App {
		interface Error {
			message: string;
			json?: string;
			// status: number;
			// stack?: string;
		}
		interface Locals {
			client: typeof api;
			session: SessionData;
		}
		interface PageData {
			session: SessionData;
			theme: ThemeController;
		}
		// interface Platform {}
	}
}

export {};
