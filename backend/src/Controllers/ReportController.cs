using Microsoft.AspNetCore.Mvc;

namespace backend.src.Controllers
{
    using backend.src.Services;
    using Microsoft.EntityFrameworkCore;
    using Models;

    [ApiController]
    public class ReportController(TrsDbContext db, SessionContext session) : ControllerBase
    {
        //-----------------Users/month view-----------------//

        /// <summary>
        /// Get reports for all users, all tasks.
        /// </summary>
        /// <param name="excludeEmpty">Whether to remove empty entries from the report.</param>
        [HttpGet("report/users")]
        public async Task<ActionResult<List<ReportRow<UserView>>>> GetUsersReport(
            [FromQuery] int? year,
            [FromQuery] bool? excludeEmpty = false
        )
        {
            // Default to the current year
            year ??= DateTime.Now.Year;

            // Get all users with their time entries for the specified year in a single query
            var users = await db
                .Users.Include(u => u.Times.Where(t => t.Date.Year == year))
                .ToListAsync();

            // Process the data in memory to create the report rows
            var reportRows = users
                .Select(user => new ReportRow<UserView>
                {
                    Item = user.ToUserView(),
                    Name = user.LiuId, // Using LiuId as the display name
                    Values =
                    [
                        .. Enum.GetValues<Month>()
                            .Select(month => new MonthValue
                            {
                                Month = month,
                                Minutes = user
                                    .Times.Where(t =>
                                        t.Date.Month == (int)month + 1 && t.Date.Year == year
                                    )
                                    .Sum(t => t.Minutes),
                            }),
                    ],
                })
                .ToList();

            // Filter out empty report rows if requested
            if (excludeEmpty == true)
            {
                reportRows = reportRows.FilterEmpty();
            }

            return Ok(reportRows.SortByName());
        }

        //-----------------Total for task/month view-----------------//
        //TODO: Skapa sortering, ex att sortera efter namn, sortera efter mest-till-minst tid
        // och sortera så att tasks med tid/ingen tid kommer först

        /// <summary>
        /// Get reports matching given <paramref name="search"/>
        /// </summary>
        /// <param name="excludeEmpty">Whether to remove empty entries from the report.</param>
        [HttpGet("report/task")]
        public async Task<ActionResult<List<ReportRow<TaskView>>>> GetTasksReport(
            [FromQuery] int? year,
            [FromQuery] TaskSortedBy sortedBy = TaskSortedBy.StartDateDesc,
            [FromQuery] string search = "",
            [FromQuery] bool? excludeEmpty = false
        )
        {
            // Default to the current year
            year ??= DateTime.Now.Year;

            search = $"%{search}%";

            // Get all tasks with their time entries for the specified year in a single query
            IQueryable<Task> tasksQuery = db
                .Tasks.Where(task =>
                    (task.StartDate.Year <= year)
                    && (
                        EF.Functions.Like(task.Name, search)
                        || EF.Functions.Like(task.Activity, search)
                    )
                    // if the current user is not an admin, only include tasks that the user is a member of
                    && (
                        session.Role == Role.Admin
                        || task.Times.Any(tm => tm.UserId == session.UserId && tm.Date.Year == year)
                        || task.TaskMembers.Any(tm => tm.UserId == session.UserId)
                    )
                )
                .Include(task => task.Times.Where(t => t.Date.Year == year));

            switch (sortedBy)
            {
                case TaskSortedBy.NameAsc:
                    tasksQuery = tasksQuery.OrderBy(task => task.Name);
                    break;
                case TaskSortedBy.NameDesc:
                    tasksQuery = tasksQuery.OrderByDescending(task => task.Name);
                    break;
                case TaskSortedBy.ActivityAsc:
                    tasksQuery = tasksQuery.OrderBy(task => task.Activity);
                    break;
                case TaskSortedBy.ActivityDesc:
                    tasksQuery = tasksQuery.OrderByDescending(task => task.Activity);
                    break;
                case TaskSortedBy.StartDateAsc:
                    tasksQuery = tasksQuery.OrderBy(task => task.StartDate);
                    break;
                case TaskSortedBy.StartDateDesc:
                    tasksQuery = tasksQuery.OrderByDescending(task => task.StartDate);
                    break;
                case TaskSortedBy.StatusAsc:
                    tasksQuery = tasksQuery.OrderBy(task => task.EndDate);
                    break;
                case TaskSortedBy.StatusDesc:
                    tasksQuery = tasksQuery.OrderByDescending(task => task.EndDate);
                    break;
                case TaskSortedBy.FavouriteAsc:
                    tasksQuery = tasksQuery.OrderByDescending(task =>
                        task.Favourites.Any(fav => fav.UserId == session.UserId)
                    );
                    break;
                case TaskSortedBy.UsersAsc:
                    tasksQuery = tasksQuery.OrderBy(task => task.TaskMembers.Count());
                    break;
                case TaskSortedBy.UsersDesc:
                    tasksQuery = tasksQuery.OrderByDescending(task => task.TaskMembers.Count());
                    break;
                default:
                    return BadRequest();
            }
            var tasks = await tasksQuery.ToListAsync();

            // Process the data in memory to create the report rows
            var reportRows = tasks
                .Select(task => new ReportRow<TaskView>
                {
                    Item = task.ToTaskView(),
                    Name = task.Name, // Using Task name as the display name
                    Values =
                    [
                        .. Enum.GetValues<Month>()
                            .Select(month => new MonthValue
                            {
                                Month = month,
                                Minutes = task
                                    .Times.Where(t =>
                                        t.Date.Month == (int)month + 1 && t.Date.Year == year
                                    )
                                    .Sum(t => t.Minutes),
                            }),
                    ],
                })
                .ToList();

            // Filter out empty report rows if requested
            if (excludeEmpty == true)
            {
                reportRows = reportRows.FilterEmpty();
            }

            return Ok(reportRows.SortByName());
        }

        //-----------------Users/task [multiple] view-----------------//

        /// <summary>
        /// Get reports for specific users
        /// </summary>
        /// <param name="userIds">Which users to include in reports</param>
        /// <param name="excludeEmpty">Whether to remove empty entries from the report.</param>
        [HttpPost("report/users-task")]
        public async Task<ActionResult<List<EntityReport<UserView, TaskView>>>> GetUsersTaskReport(
            [FromQuery] int? year,
            [FromBody] List<Guid> userIds,
            [FromQuery] bool? excludeEmpty = false
        )
        {
            // Default to the current year
            year ??= DateTime.Now.Year;

            // Query 1: Get all users with the provided IDs
            var users = await db
                .Users.Where(user => userIds.Count == 0 || userIds.Contains(user.Id))
                .ToListAsync();

            if (users.Count == 0)
            {
                return NotFound("No users found with the provided IDs");
            }

            var foundUserIds = users.Select(u => u.Id).ToList();

            // Query 2: Get all time entries for these users and tasks in this year
            var times = await db
                .Times.Where(time => foundUserIds.Contains(time.UserId) && time.Date.Year == year)
                .Include(time => time.Task)
                .Include(time => time.User)
                .ToListAsync();

            // Query 3: Get all task memberships for these users
            var taskMembers = await db
                .TaskMembers.Where(tm => foundUserIds.Contains(tm.UserId))
                .Include(tm => tm.Task)
                .Include(tm => tm.User)
                .ToListAsync();

            var tasksFromMembership = taskMembers.Select(tm => tm.Task).Distinct().ToList();

            // Combine tasks from time entries and task memberships. To get report for tasks the user has reported time for and/or is a member of.
            var tasks = times.Select(t => t.Task).Concat(tasksFromMembership).Distinct().ToList();

            var allMonths = Enum.GetValues<Month>().Cast<Month>().ToList();
            var userReports = new List<EntityReport<UserView, TaskView>>();

            foreach (var user in users)
            {
                var userTasks = tasks
                    .Where(task =>
                        taskMembers.Any(tm => tm.UserId == user.Id && tm.TaskId == task.Id)
                        || times.Any(t => t.UserId == user.Id && t.TaskId == task.Id)
                    )
                    .ToList();

                var taskReports = new List<ReportRow<TaskView>>();

                foreach (var task in userTasks)
                {
                    var taskTimes = times
                        .Where(time => time.TaskId == task.Id && time.UserId == user.Id)
                        .ToList();

                    var monthValues = allMonths
                        .Select(month =>
                        {
                            int monthNumber = (int)month + 1;
                            int totalMins = taskTimes
                                .Where(time => time.Date.Month == monthNumber)
                                .Sum(time => time.Minutes);

                            return new MonthValue { Month = month, Minutes = totalMins };
                        })
                        .ToList();

                    taskReports.Add(
                        new ReportRow<TaskView>
                        {
                            Item = task.ToTaskView(),
                            Name = task.Name,
                            Values = monthValues,
                        }
                    );
                }

                userReports.Add(
                    new EntityReport<UserView, TaskView>
                    {
                        Entity = user.ToUserView(),
                        Rows = taskReports,
                    }
                );
            }

            if (excludeEmpty == true)
            {
                userReports = userReports.FilterEmpty();
            }

            return Ok(userReports.SortByName((user) => user.Name));
        }

        //-----------------Task/User [multiple] view-----------------//

        /// <summary>
        /// Get reports from given <paramref name="taskIds"/>.
        /// </summary>
        /// <param name="taskIds">Which tasks to make reports of.</param>
        /// <param name="excludeEmpty">Whether to remove empty entries from the report.</param>
        [HttpPost("report/tasks-user")]
        public async Task<ActionResult<List<EntityReport<TaskView, UserView>>>> GetTasksUserReport(
            [FromQuery] int? year,
            [FromBody] List<Guid> taskIds,
            [FromQuery] bool? excludeEmpty = false
        )
        {
            year ??= DateTime.Now.Year;

            // Query 1: Get all tasks with the provided IDs
            var tasks = await db
                .Tasks.Where(task => taskIds.Count == 0 || taskIds.Contains(task.Id))
                .ToListAsync();

            if (tasks.Count == 0)
            {
                return NotFound("No tasks found with the provided IDs");
            }

            var foundTaskIds = tasks.Select(t => t.Id).ToList();

            // Query 2: Get all time entries for these tasks in this year, including User
            var times = await db
                .Times.Where(time => foundTaskIds.Contains(time.TaskId) && time.Date.Year == year)
                .Include(time => time.User)
                .ToListAsync();

            // Query 3: Get user-task memberships
            var taskMembers = await db
                .TaskMembers.Where(tm => foundTaskIds.Contains(tm.TaskId))
                .ToListAsync();

            // Query 4: Get users involved (from times or task memberships)
            var usersFromMembership = taskMembers.Select(tm => tm.User).Distinct().ToList();

            // Combine users from time entries and task memberships. To get report for users who reported time for and/or are members of the task.
            var users = times.Select(t => t.User).Concat(usersFromMembership).Distinct().ToList();

            var allMonths = Enum.GetValues<Month>().Cast<Month>().ToList();
            var taskReports = new List<EntityReport<TaskView, UserView>>();

            foreach (var task in tasks)
            {
                var taskUsers = users
                    .Where(user =>
                        taskMembers.Any(tm => tm.UserId == user.Id && tm.TaskId == task.Id)
                        || times.Any(t => t.UserId == user.Id && t.TaskId == task.Id)
                    )
                    .ToList();

                var userReports = new List<ReportRow<UserView>>();

                foreach (var user in taskUsers)
                {
                    var userTimeEntries = times
                        .Where(time => time.TaskId == task.Id && time.UserId == user.Id)
                        .ToList();

                    var monthValues = allMonths
                        .Select(month =>
                        {
                            int monthNumber = (int)month + 1;
                            int totalMins = userTimeEntries
                                .Where(time => time.Date.Month == monthNumber)
                                .Sum(time => time.Minutes);

                            return new MonthValue { Month = month, Minutes = totalMins };
                        })
                        .ToList();

                    userReports.Add(
                        new ReportRow<UserView>
                        {
                            Item = user.ToUserView(),
                            Name = user.LiuId,
                            Values = monthValues,
                        }
                    );
                }

                taskReports.Add(
                    new EntityReport<TaskView, UserView>
                    {
                        Entity = task.ToTaskView(),
                        Rows = userReports,
                    }
                );
            }

            if (excludeEmpty == true)
            {
                taskReports = taskReports.FilterEmpty();
            }

            return Ok(taskReports.SortByName(task => task.Name));
        }
    }
}
