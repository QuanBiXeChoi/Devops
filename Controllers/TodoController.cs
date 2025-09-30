using System;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;

namespace TodoApi.Controllers
{
	[ApiController]
	[Route("api/[controller]")]
	public class TodoController : ControllerBase
	{
		private static List<string> _todos = new List<string>
		{
			"Học DevOps",
			"Làm project ASP.NET Core",
			"Dockerize ứng dụng"
		};

		[HttpGet]
		public ActionResult<IEnumerable<string>> GetAll()
		{
			return Ok(_todos);
		}

		[HttpGet("{id}")]
		public ActionResult<string> GetById(int id) 
		{
			if (id < 0 || id >= _todos.Count)
				return NotFound("Không tìm thấy công việc");
			return Ok(_todos[id]);
		}

		[HttpPost]
		public ActionResult Add([FromBody] string task)
		{
			_todos.Add(task);
			return Ok("Thêm công việc thành công!");
		}

		[HttpDelete("{id}")]
		public ActionResult Delete(int id) 
		{
			if (id < 0 || id >= _todos.Count)
				return NotFound("Không tìm thấy công việc");
			_todos.RemoveAt(id);
			return Ok("Xóa công việc thành công!");
		}
	}
}
