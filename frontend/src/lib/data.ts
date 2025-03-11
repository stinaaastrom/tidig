import type { Task, TaskTimes, User } from "./types";

const users: User[] = [
    { id: '1', name: 'Alice' },
    { id: '2', name: 'Bob' },
    { id: '3', name: 'Charlie' },
    { id: '4', name: 'David' },
    { id: '5', name: 'Eve' },
    { id: '6', name: 'Frank' },
    { id: '7', name: 'Grace' },
    { id: '8', name: 'Hannah' },
    { id: '9', name: 'Ivy' },
    { id: '10', name: 'Jack' },
    { id: '11', name: 'Kara' },
    { id: '12', name: 'Liam' },
    { id: '13', name: 'Mia' },
    { id: '14', name: 'Nina' },
    { id: '15', name: 'Oscar' },
    { id: '16', name: 'Paul' },
    { id: '17', name: 'Quinn' },
    { id: '18', name: 'Rita' },
    { id: '19', name: 'Sam' },
    { id: '20', name: 'Tom' },
];

const tasks: Task[] = [
    {
        name: 'Design New Website',
        members: [users[0], users[1], users[2]],
        activity: Math.random().toString().slice(2, 12),
        status: 'active',
        created: new Date('2025-03-01'),
    },
    {
        name: 'Write API Documentation',
        members: [users[3], users[4], users[5]],
        activity: Math.random().toString().slice(2, 12),
        status: 'active',
        created: new Date('2025-03-02'),
    },
    {
        name: 'Develop Login Feature',
        members: [users[6], users[7], users[8]],
        activity: Math.random().toString().slice(2, 12),
        status: 'active',
        created: new Date('2025-03-03'),
    },
    {
        name: 'Database Optimization',
        members: [users[9], users[10]],
        activity: Math.random().toString().slice(2, 12),
        status: 'active',
        created: new Date('2025-03-04'),
    },
    {
        name: 'Create Marketing Plan',
        members: [users[11], users[12]],
        activity: Math.random().toString().slice(2, 12),
        status: 'archived',
        created: new Date('2025-02-01'),
    },
    {
        name: 'Client Meeting Preparation',
        members: [users[13], users[14], users[15]],
        activity: Math.random().toString().slice(2, 12),
        status: 'archived',
        created: new Date('2025-01-20'),
    },
    {
        name: 'Bug Fixing Sprint',
        members: [users[16], users[17]],
        activity: Math.random().toString().slice(2, 12),
        status: 'active',
        created: new Date('2025-03-05'),
    },
    {
        name: 'Code Review',
        members: [users[18], users[19]],
        activity: Math.random().toString().slice(2, 12),
        status: 'active',
        created: new Date('2025-03-06'),
    },
    {
        name: 'Release Notes Writing',
        members: [users[0], users[3]],
        activity: Math.random().toString().slice(2, 12),
        status: 'archived',
        created: new Date('2025-02-10'),
    },
    {
        name: 'Sprint Planning',
        members: [users[1], users[4], users[6]],
        activity: Math.random().toString().slice(2, 12),
        status: 'archived',
        created: new Date('2025-02-15'),
    },
];

const taskTimes: TaskTimes[] = [
    {
        month: 3,
        year: 2025,
        task: tasks[0],
        reportedTime: Array.from({ length: 30 }, (_, i) => ({
            date: new Date(2025, 2, i + 1),
            time: Math.floor(Math.random() * 3600), // Random time between 0 and 3600 seconds (1 hour)
        })),
    },
    {
        month: 3,
        year: 2025,
        task: tasks[1],
        reportedTime: Array.from({ length: 30 }, (_, i) => ({
            date: new Date(2025, 2, i + 1),
            time: Math.floor(Math.random() * 3600),
        })),
    },
];

export { users, tasks, taskTimes };
