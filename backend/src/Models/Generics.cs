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
}
