using API.Data;
using API.Entities;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace API.Controllers
{
    [Route("api/[controller]")]  // [controller] gets replaced by first part of controller name, so here: localhost:5001/api/members
    [ApiController]
    public class MembersController(AppDbContext context) : ControllerBase  // (inject app DbContext) : derive from ControllerBase class. returns API response, default formatting is JSON format
    {
        [HttpGet] // create endpoints and decorate them (??)   ||  async version: this is where OG request comes in, on the "main" controller thread

        // public ActionResult<IReadOnlyList<AppUser>> GetMembers() // create a method that returns HTTP response. <> = type
        public async Task<ActionResult<IReadOnlyList<AppUser>>> GetMembers()  // async version: will hand request over to another thread to free up the main one
        {
            // var members = context.Users.ToList();
            var members = await context.Users.ToListAsync();

            return members;
        }

        [HttpGet("{id}")] // {curly brackets = route parameter}        localhost:5001/api/members/bob-id
        public async Task<ActionResult<AppUser>> GetMember(string id) 
        {
            var member = await context.Users.FindAsync(id);

            if (member == null) return NotFound();

            return member;
        }
    }
}


// 1. our dotnet application receives an HTTP request
// 2. it checks the route, and forwards the request to the appropriate controller
// so if localhost:5001/api/members receives a request, it will get forwarded to this current controller
// 3. dotnet instantiates a NEW INSTANCE of this controller
// 4. looks at the constructor (AppDbContext context) and then also create a new instance of the app DbContext
// 5. this creates a session with our database, which works bc DbContext is registered in Program.cs
