import { makeApi, Zodios, type ZodiosOptions } from "@zodios/core";
import { z } from "zod";



export type SessionData = {
    liuId: string;
    role: Role;
};;
export type Role = "User" | "Admin";;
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
export type TaskStatus = "Active" | "Archived";;
export type PaginatedOfTaskView = {
    items: Array<TaskView>;
    totalPages: number;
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

const LoginData = z.object({ sessionId: z.string().min(1) });
const Role = z.enum(["User", "Admin"]);
const SessionData: z.ZodType<SessionData> = z.object({ liuId: z.string().min(1), role: Role });
const TaskEdit = z.object({ taskId: z.string().min(1), activity: z.string().nullish(), name: z.string().nullish(), startDate: z.string().nullish(), endDate: z.string().nullish() });
const TaskCreation = z.object({ activity: z.string().min(1), name: z.string().min(1), startDate: z.string().nullish(), liuIds: z.array(z.string()).nullish() });
const UserView: z.ZodType<UserView> = z.object({ id: z.string().min(1), liuId: z.string().min(1) });
const TaskStatus = z.enum(["Active", "Archived"]);
const TaskView: z.ZodType<TaskView> = z.object({ id: z.string().min(1), activity: z.string().min(1), name: z.string().min(1), users: z.array(UserView), startDate: z.string().min(1), status: TaskStatus, isFavourite: z.boolean() });
const TaskMemberCreation = z.object({ taskId: z.string(), liuId: z.string() }).partial();
const TaskSortedBy = z.enum(["NameAsc", "NameDesc", "ActivityAsc", "ActivityDesc", "StartDateAsc", "StartDateDesc", "StatusAsc", "StatusDesc", "FavouriteAsc", "UsersAsc", "UsersDesc"]);
const sortedBy = TaskSortedBy.optional().default("FavouriteAsc");
const PaginatedOfTaskView: z.ZodType<PaginatedOfTaskView> = z.object({ items: z.array(TaskView), totalPages: z.number().int() });
const sortedBy__2 = TaskSortedBy.optional().default("StartDateDesc");
const TaskMonthRequest = z.object({ taskId: z.string().min(1), year: z.number().int(), month: z.number().int() });
const TaskMonthMapping = z.object({ taskId: z.string().min(1), userId: z.string().min(1), month: z.number().int(), year: z.number().int() });
const CopyMonthRequest = z.object({ year: z.number().int(), month: z.number().int() });
const TimeView: z.ZodType<TimeView> = z.object({ userId: z.string().min(1), taskId: z.string().min(1), date: z.string().min(1).datetime({ offset: true }), minutes: z.string().min(1) });
const TaskMonthView: z.ZodType<TaskMonthView> = z.object({ id: z.string().min(1), activity: z.string().min(1), name: z.string().min(1), times: z.array(TimeView), startDate: z.string().min(1), status: TaskStatus });
const TimeDataMonth = z.object({ userId: z.string().min(1), taskId: z.string().nullish(), totalTimeHours: z.number().int(), totalTimeMinutes: z.number().int(), year: z.number().int(), month: z.number().int() });
const FavouriteCreation = z.object({ taskId: z.string() }).partial();

export const schemas = {
	LoginData,
	Role,
	SessionData,
	TaskEdit,
	TaskCreation,
	UserView,
	TaskStatus,
	TaskView,
	TaskMemberCreation,
	TaskSortedBy,
	sortedBy,
	PaginatedOfTaskView,
	sortedBy__2,
	TaskMonthRequest,
	TaskMonthMapping,
	CopyMonthRequest,
	TimeView,
	TaskMonthView,
	TimeDataMonth,
	FavouriteCreation,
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
		response: PaginatedOfTaskView,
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
				schema: z.enum(["User", "Admin"]).optional()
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
		method: "post",
		path: "/task/copyMonths",
		alias: "Task_CopyTaskMonths",
		requestFormat: "json",
		parameters: [
			{
				name: "body",
				type: "Body",
				schema: CopyMonthRequest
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
		method: "post",
		path: "/task/month",
		alias: "Task_AddTaskMonth",
		requestFormat: "json",
		parameters: [
			{
				name: "body",
				type: "Body",
				schema: TaskMonthRequest
			},
		],
		response: z.void(),
	},
	{
		method: "delete",
		path: "/task/month",
		alias: "Task_DeleteTaskMonth",
		requestFormat: "json",
		parameters: [
			{
				name: "body",
				type: "Body",
				schema: TaskMonthMapping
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
		response: PaginatedOfTaskView,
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
		path: "/times/:year",
		alias: "Time_GetTimeDataYear",
		requestFormat: "json",
		parameters: [
			{
				name: "year",
				type: "Path",
				schema: z.string()
			},
		],
		response: z.array(TimeDataMonth),
	},
	{
		method: "get",
		path: "/times/:year/:taskId",
		alias: "Time_GetTimeDataYearTask",
		requestFormat: "json",
		parameters: [
			{
				name: "year",
				type: "Path",
				schema: z.string()
			},
			{
				name: "taskId",
				type: "Path",
				schema: z.string()
			},
		],
		response: z.array(TimeDataMonth),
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
