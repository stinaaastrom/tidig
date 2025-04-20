import { makeApi, Zodios, type ZodiosOptions } from "@zodios/core";
import { z } from "zod";



export type TaskView = {
    id: string;
    activity: string;
    name: string;
    users: Array<UserView>;
    startDate: string;
    status: TaskStatus;
    isFavourite: boolean;
};;
export type UserView = {
    id: string;
    liuId: string;
};;
export type TaskStatus = 0 | 1;;
export type TaskMonthMapping = {
    taskId: string;
    userId: string;
    month: number;
    year: number;
    task?: Task | undefined;
    user?: User | undefined;
};;
export type Task = Partial<{
    id: string;
    activity: string;
    name: string;
    startDate: string;
    endDate: string | null;
    taskMembers: Array<TaskMember>;
    favourites: Array<Favourite>;
    times: Array<Time>;
}>;;
export type TaskMember = {
    taskId: string;
    task?: Task | undefined;
    userId?: string | undefined;
    user?: User | undefined;
};;
export type User = Partial<{
    id: string;
    liuId: string;
    taskMembers: Array<TaskMember>;
    favourites: Array<Favourite>;
    times: Array<Time>;
}>;;
export type Favourite = Partial<{
    userId: string;
    user: User;
    taskId: string;
    task: Task;
}>;;
export type Time = {
    userId: string;
    taskId: string;
    date: string;
    minutes: number;
    user?: User | undefined;
    task?: Task | undefined;
};;
export type TaskMonthView = {
    id: string;
    activity: string;
    name: string;
    times: Array<TimeView>;
    startDate: string;
    status: TaskStatus;
};;
export type TimeView = {
    userId: string;
    taskId: string;
    date: string;
    minutes: string;
};;

// Specifically for statistics view
export type TimeDataMonthView = {
	userId: string;
	taskId?: string | null; // ? means can be ommited
	totalTimeHours: number;
	totalTimeMinutes: number;
	year: number; // Unclear if it is a number or string
	month: number;	
};;

const LoginData = z.object({ sessionId: z.string().min(1) });
const SessionData = z.object({ liuId: z.string().min(1), role: z.string().min(1) });
const TaskEdit = z.object({ taskId: z.string().min(1), activity: z.string().nullish(), name: z.string().nullish(), startDate: z.string().nullish(), endDate: z.string().nullish() });
const TaskCreation = z.object({ activity: z.string().min(1), name: z.string().min(1), startDate: z.string().nullish(), liuIds: z.array(z.string()).nullish() });
const UserView: z.ZodType<UserView> = z.object({ id: z.string().min(1), liuId: z.string().min(1) });
const TaskStatus = z.union([z.literal(0), z.literal(1)]);
const TaskView: z.ZodType<TaskView> = z.object({ id: z.string().min(1), activity: z.string().min(1), name: z.string().min(1), users: z.array(UserView), startDate: z.string().min(1), status: TaskStatus, isFavourite: z.boolean() });
const TaskMemberCreation = z.object({ taskId: z.string(), liuId: z.string() }).partial();
const TaskSortedBy = z.union([z.literal(0), z.literal(1), z.literal(2), z.literal(3), z.literal(4), z.literal(5), z.literal(6), z.literal(7), z.literal(8), z.literal(9), z.literal(10)]);
const sortedBy = TaskSortedBy.optional().default(8);
const sortedBy__2 = TaskSortedBy.optional().default(5);
const Favourite: z.ZodType<Favourite> = z.lazy(() => z.object({ userId: z.string(), user: User, taskId: z.string(), task: Task }).partial());
const Time: z.ZodType<Time> = z.lazy(() => z.object({ userId: z.string().min(1), taskId: z.string().min(1), date: z.string().min(1).datetime({ offset: true }), minutes: z.number().int(), user: User.optional(), task: Task.optional() }));
const User: z.ZodType<User> = z.lazy(() => z.object({ id: z.string(), liuId: z.string(), taskMembers: z.array(TaskMember), favourites: z.array(Favourite), times: z.array(Time) }).partial());
const TaskMember: z.ZodType<TaskMember> = z.lazy(() => z.object({ taskId: z.string().min(1), task: Task.optional(), userId: z.string().optional(), user: User.optional() }));
const Task: z.ZodType<Task> = z.lazy(() => z.object({ id: z.string(), activity: z.string(), name: z.string(), startDate: z.string().datetime({ offset: true }), endDate: z.string().datetime({ offset: true }).nullable(), taskMembers: z.array(TaskMember), favourites: z.array(Favourite), times: z.array(Time) }).partial());
const TaskMonthMapping: z.ZodType<TaskMonthMapping> = z.object({ taskId: z.string().min(1), userId: z.string().min(1), month: z.number().int(), year: z.number().int(), task: Task.optional(), user: User.optional() });
const TimeView: z.ZodType<TimeView> = z.object({ userId: z.string().min(1), taskId: z.string().min(1), date: z.string().min(1).datetime({ offset: true }), minutes: z.string().min(1) });
const TaskMonthView: z.ZodType<TaskMonthView> = z.object({ id: z.string().min(1), activity: z.string().min(1), name: z.string().min(1), times: z.array(TimeView), startDate: z.string().min(1), status: TaskStatus });
const FavouriteCreation = z.object({ taskId: z.string() }).partial();
const Role = z.union([z.literal(0), z.literal(1)]);

const TimeDataMonthView: z.ZodType<TimeDataMonthView> = z.object({
	userId: z.string(),
	taskId: z.string().nullable(), // hotfix for TimeController which sets taskId=null when requesting time for months for ALL tasks
	totalTimeHours: z.number(),
	totalTimeMinutes: z.number(),
	year: z.number(),   // assume year is a number
	month: z.number()
  });

export const schemas = {
	LoginData,
	SessionData,
	TaskEdit,
	TaskCreation,
	UserView,
	TaskStatus,
	TaskView,
	TaskMemberCreation,
	TaskSortedBy,
	sortedBy,
	sortedBy__2,
	Favourite,
	Time,
	User,
	TaskMember,
	Task,
	TaskMonthMapping,
	TimeView,
	TaskMonthView,
	FavouriteCreation,
	Role,
	TimeDataMonthView,
};

const endpoints = makeApi([
	{
		method: "get",
		path: "/admin/tasks",
		alias: "Task_GetAdminTaskList",
		requestFormat: "json",
		parameters: [
			{
				name: "page",
				type: "Query",
				schema: z.number().int().optional().default(1)
			},
			{
				name: "pageSize",
				type: "Query",
				schema: z.number().int().optional().default(10)
			},
			{
				name: "sortedBy",
				type: "Query",
				schema: sortedBy__2
			},
			{
				name: "search",
				type: "Query",
				schema: z.string().optional().default("")
			},
		],
		response: z.array(TaskView),
	},
	{
		method: "post",
		path: "/favourite",
		alias: "User_AddFavourite",
		requestFormat: "json",
		parameters: [
			{
				name: "body",
				type: "Body",
				schema: z.object({ taskId: z.string() }).partial()
			},
		],
		response: z.void(),
	},
	{
		method: "delete",
		path: "/favourite",
		alias: "User_RemoveFavourite",
		requestFormat: "json",
		parameters: [
			{
				name: "body",
				type: "Body",
				schema: z.object({ taskId: z.string() }).partial()
			},
		],
		response: z.void(),
	},
	{
		method: "get",
		path: "/login",
		alias: "Auth_Login",
		requestFormat: "json",
		parameters: [
			{
				name: "liuid",
				type: "Query",
				schema: z.string().optional()
			},
			{
				name: "role",
				type: "Query",
				schema: z.union([z.literal(0), z.literal(1)]).optional()
			},
		],
		response: z.object({ sessionId: z.string().min(1) }),
	},
	{
		method: "get",
		path: "/seed",
		alias: "Debug_Seed",
		requestFormat: "json",
		response: z.void(),
	},
	{
		method: "get",
		path: "/session",
		alias: "Auth_GetSession",
		requestFormat: "json",
		response: SessionData,
	},
	{
		method: "put",
		path: "/task",
		alias: "Task_UpdateTask",
		requestFormat: "json",
		parameters: [
			{
				name: "body",
				type: "Body",
				schema: TaskEdit
			},
		],
		response: z.void(),
	},
	{
		method: "post",
		path: "/task",
		alias: "Task_CreateTask",
		requestFormat: "json",
		parameters: [
			{
				name: "body",
				type: "Body",
				schema: TaskCreation
			},
		],
		response: TaskView,
	},
	{
		method: "get",
		path: "/task/:id_string",
		alias: "Task_GetTask",
		requestFormat: "json",
		parameters: [
			{
				name: "id_string",
				type: "Path",
				schema: z.string()
			},
		],
		response: TaskView,
	},
	{
		method: "get",
		path: "/times/:year/:taskId",
		alias: "Time_GetTaskStatistics",
		requestFormat: "json",
		parameters: [
			{
				name: "year",
				type: "Path",
				schema: z.string()
			},
			{
				name: "taskId", // Must be exact same name as in the path
				type: "Path",
				schema: z.string()
			}
		],
		response: z.array(TimeDataMonthView),
	},
	
	{
		method: "get",
		path: "/times/:year",
		alias: "Time_GetStatistics",
		requestFormat: "json",
		parameters: [
			{ name: "year", type: "Path", schema: z.string() }
		],
		response: z.array(TimeDataMonthView),
	},
	
	
	
	{
		method: "post",
		path: "/task/:id/month",
		alias: "Task_GetTaskMonth",
		requestFormat: "json",
		parameters: [
			{
				name: "body",
				type: "Body",
				schema: TaskMonthMapping
			},
			{
				name: "id",
				type: "Path",
				schema: z.string()
			},
		],
		response: z.void(),
	},
	{
		method: "delete",
		path: "/task/:id/month",
		alias: "Task_DeleteTaskMonth",
		requestFormat: "json",
		parameters: [
			{
				name: "body",
				type: "Body",
				schema: TaskMonthMapping
			},
			{
				name: "id",
				type: "Path",
				schema: z.string()
			},
		],
		response: z.void(),
	},
	{
		method: "post",
		path: "/task/member",
		alias: "Task_AddTaskMemebers",
		requestFormat: "json",
		parameters: [
			{
				name: "body",
				type: "Body",
				schema: TaskMemberCreation
			},
		],
		response: z.void(),
	},
	{
		method: "delete",
		path: "/task/member",
		alias: "Task_RemoveTaskMemebers",
		requestFormat: "json",
		parameters: [
			{
				name: "body",
				type: "Body",
				schema: TaskMemberCreation
			},
		],
		response: z.void(),
	},
	{
		method: "get",
		path: "/tasks",
		alias: "Task_GetTaskList",
		requestFormat: "json",
		parameters: [
			{
				name: "page",
				type: "Query",
				schema: z.number().int().optional().default(1)
			},
			{
				name: "pageSize",
				type: "Query",
				schema: z.number().int().optional().default(10)
			},
			{
				name: "sortedBy",
				type: "Query",
				schema: sortedBy
			},
			{
				name: "search",
				type: "Query",
				schema: z.string().optional().default("")
			},
		],
		response: z.array(TaskView),
	},
	{
		method: "get",
		path: "/times",
		alias: "Time_GetMonthTimes",
		requestFormat: "json",
		parameters: [
			{
				name: "year",
				type: "Query",
				schema: z.number().int().optional().default(0)
			},
			{
				name: "month",
				type: "Query",
				schema: z.number().int().optional().default(0)
			},
		],
		response: z.array(TaskMonthView),
	},
	{
		method: "post",
		path: "/times",
		alias: "Time_SaveMonthTimes",
		requestFormat: "json",
		parameters: [
			{
				name: "body",
				type: "Body",
				schema: z.array(TaskMonthView)
			},
		],
		response: z.array(TaskMonthView),
	},
	{
		method: "get",
		path: "/users",
		alias: "User_GetUserList",
		requestFormat: "json",
		parameters: [
			{
				name: "count",
				type: "Query",
				schema: z.number().int().optional().default(10)
			},
			{
				name: "search",
				type: "Query",
				schema: z.string().optional().default("")
			},
		],
		response: z.array(UserView),
	},
]);

export const api = new Zodios(endpoints);

export function createApiClient(baseUrl: string, options?: ZodiosOptions) {
    return new Zodios(baseUrl, endpoints, options);
}
