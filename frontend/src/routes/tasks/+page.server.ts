import { db } from '$lib/db';
import { type TaskWithUsers } from '$lib/db/schema';
import { asc } from 'drizzle-orm';

export const load = async ({ url }) => {
    const limit = Number(url.searchParams.get('limit')) || 10;
    const skip = Number(url.searchParams.get('skip')) || 0;
    const filter = url.searchParams.get('sort') || 'name';
    
    const allTasks = (await db.query.tasksTable.findMany({
        with: {
            members: {
                with: {
                    user: true
                }
            }
        }
    })) as TaskWithUsers[];
    
    const totalItems = allTasks.length;
    const totalPages = Math.ceil(totalItems / limit);
    const currentPage = Math.floor(skip / limit) + 1;
    
    let tasks: TaskWithUsers[];
    
    if (filter === 'members') {
        const allTasksWithMembers = allTasks.map(task => ({
            ...task,
            memberCount: task.members ? task.members.length : 0
        }));
        
        const sortedTasks = allTasksWithMembers.sort((a, b) => a.memberCount - b.memberCount);
        
        tasks = sortedTasks.slice(skip, skip + limit);
    } else {
        tasks = (await db.query.tasksTable.findMany({
            with: {
                members: {
                    with: {
                        user: true
                    }
                }
            },
            orderBy: (tasks) => {
                if (filter && filter in tasks) {
                    return filter in tasks ? [asc(tasks[filter as keyof typeof tasks])] : [asc(tasks.name)];
                } else {
                    return [asc(tasks.name)];
                }
            },
            limit: limit,
            offset: skip
        })) as TaskWithUsers[];
    }
    

    
    return {
        tasks,
        pagination: {
            totalItems,
            totalPages,
            currentPage,
            limit
        }
    };
};