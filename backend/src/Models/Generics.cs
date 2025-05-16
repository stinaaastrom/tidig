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

	public class EntityReport<TItem, TEntity>
	{
		[Required]
		public required TItem Entity { get; set; }

		[Required]
		public required List<ReportRow<TEntity>> Rows { get; set; }
	}

	// Add methods to filter and sort List<ReportRow<T>>
	// (cant add methods to List<ReportRow<T>> directly because it is not a class)
	public static class ReportRowExtensions
	{
		// Filter out empty rows
		public static List<ReportRow<T>> FilterEmpty<T>(this List<ReportRow<T>> rows)
		{
			return [.. rows.Where(row => row.Values.Any(v => v.Minutes != 0))];
		}

		// Sort rows by name
		public static List<ReportRow<T>> SortByName<T>(this List<ReportRow<T>> rows)
		{
			return [.. rows.OrderBy(row => row.Name)];
		}
	}

	// Add methods to filter and sort List<EntityReport<TItem, TEntity>>
	// (cant add methods to List<EntityReport<TItem, TEntity>> directly because it is not a class)
	public static class EntityReportExtensions
	{
		// Filter out empty rows and empty reports
		public static List<EntityReport<TItem, TEntity>> FilterEmpty<TItem, TEntity>(
			this List<EntityReport<TItem, TEntity>> reports
		)
		{
			return
			[
				.. reports
					.Where(row => row.Rows.Any(r => r.Values.Any(v => v.Minutes != 0)))
					.Select(row => new EntityReport<TItem, TEntity>
					{
						Entity = row.Entity,
						Rows = row.Rows.FilterEmpty(),
					}),
			];
		}

		// Sort rows by name
		public static List<EntityReport<TItem, TEntity>> SortByName<TItem, TEntity>(
			this List<EntityReport<TItem, TEntity>> reports,
			Func<TItem, string> nameSelector
		)
		{
			return
			[
				.. reports
					.OrderBy(r => nameSelector(r.Entity))
					.Select(r => new EntityReport<TItem, TEntity>
					{
						Entity = r.Entity,
						Rows = r.Rows.SortByName(),
					}),
			];
		}
	}
}
