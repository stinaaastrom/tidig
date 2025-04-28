using backend.src.Models;

namespace backend.Tests.src.Services
{
	public class SessionContextTest
	{
		[Fact]
		public void Test1()
		{
			SessionContext session = new()
			{
				UserId = Guid.NewGuid(),
				LiuId = "test",
				Role = Role.Admin,
			};

			Assert.Equal("test", session.LiuId);
		}
	}
}
