using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Lab7.Data;
using Lab7.Models;

namespace Lab7.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BKController : ControllerBase
    {
        private readonly Lab7Context _context;

        public BKController(Lab7Context context)
        {
            _context = context;
        }

        [HttpPost]
        public async Task<ActionResult<items>> Postitems(items item)
        {
            _context.items.Add(item);
            await _context.SaveChangesAsync();
            return item;
        }

        [HttpGet("{title}")]
        public async Task<ActionResult<items>> Getitems(string title)
        {
            var item = await _context.items.FromSqlRaw("select * from items where title = '" + title + "'").FirstOrDefaultAsync();
            if (item == null)
            {
                return NotFound();
            }
            return item;
        }
    }
}
