using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Lab7.Data;
using Lab7.Models;

namespace Lab7.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BK2Controller : ControllerBase
    {
        private readonly Lab7Context _context;

        public BK2Controller(Lab7Context context)
        {
            _context = context;
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<IEnumerable<MyBook>>> Getbooks(int id)
        {
            var li = await _context.book.FromSqlRaw("select * from book where category = '" + id + "'").Select(b => new MyBook { title = b.title }).ToListAsync();
            return li;
        }
    }
}
