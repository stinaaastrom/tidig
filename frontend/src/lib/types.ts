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

export type Route = {
	href: string;
	label: string;
	hidden?: boolean;
	disabled?: boolean;
};
