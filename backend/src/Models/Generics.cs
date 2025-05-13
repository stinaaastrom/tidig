using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace backend.src.Models
{
	public class Paginated<T>
	{
		[Required]
		public required List<T> Items { get; set; }

		[Required]
		public required int TotalPages { get; set; }
	}

	public enum TaskStatus
	{
		Active,
		Archived,
	}

	public enum TaskFilteredBy
	{
		All,
		Active,
		Archived,
	}

	public enum TaskSortedBy
	{
		NameAsc,
		NameDesc,
		ActivityAsc,
		ActivityDesc,
		StartDateAsc,
		StartDateDesc,
		StatusAsc,
		StatusDesc,
		FavouriteAsc,
		UsersAsc,
		UsersDesc,
	}

	public enum Month
	{
		January,
		February,
		March,
		April,
		May,
		June,
		July,
		August,
		September,
		October,
		November,
		December,
	}

	public enum Role
	{
		User,
		Admin,
	}

	public class MonthValue
	{
		[Required]
		public required Month Month { get; set; }

		[Required]
		public required int Minutes { get; set; }
	}

	public class ReportRow<T>
	{
		[Required]
		public required T Item { get; set; }

		[Required]
		public required string Name { get; set; }

		[Required]
		public required List<MonthValue> Values { get; set; }
	}
}
