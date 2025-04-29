using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace backend.src.Models
{
	public class Paginated<T>
	{
		public required List<T> Items { get; set; }

		public required int TotalPages { get; set; }
	}
}
