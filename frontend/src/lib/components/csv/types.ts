export type TaskRow = {
	taskId: string;
	times: {
		date: string;
		minutes: string;
	}[];
};

export type RowError = {
	row: number;
	message: string;
};

