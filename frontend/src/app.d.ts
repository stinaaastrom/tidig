// See https://svelte.dev/docs/kit/types#app.d.ts
// for information about these interfaces
import { api, SessionData, type TaskMonthView, type TaskView } from '$lib/api';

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
		// interface PageData {}
		interface PageState {
			csvDialogOpen?: boolean;
			removeTaskDialog?: TaskView | TaskMonthView;
		}
		// interface Platform {}
	}
}

export {};
