// See https://svelte.dev/docs/kit/types#app.d.ts
// for information about these interfaces
import { api, SessionData } from '$lib/api';

declare global {
	namespace App {
		// interface Error {}
		interface Locals {
			client: typeof api;
			session: SessionData;
		}
		// interface PageData {}
		interface PageState {
			csvDialogOpen?: boolean;
			removeTaskDialog?: {
				taskId: string;
				name: string;
			};
		}
		// interface Platform {}
	}
}

export {};
