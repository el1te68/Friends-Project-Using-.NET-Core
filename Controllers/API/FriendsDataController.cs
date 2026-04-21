using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Project06.Data;
using Project06.Models;
using Project06.Services;

namespace Project06.Controllers.API
{
    [Route("api/friends")]
    [ApiController]
    public class FriendsDataController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly IFriendService _service;

        public FriendsDataController(AppDbContext context, IFriendService service)
        {
            _context = context;
            _service = service;
        }

        // GET: api/FriendApi
        [HttpGet]
        public async Task<ActionResult<IEnumerable<FriendModel>>> GetFriends()
        {
            return await _service.GetFriendsAsync();
            //return await _context.Friends.ToListAsync();
        }

        // GET: api/FriendApi/5
        [HttpGet("{id}")]
        public async Task<ActionResult<FriendModel>> GetFriendModel(int id)
        {
            var friendModel = await _service.GetFriendWithIdAsync(id);

            if (friendModel == null)
            {
                return NotFound();
            }

            return friendModel;
        }

        // PUT: api/FriendApi/5
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPut("{id}")]
        public async Task<IActionResult> PutFriendModel(int id, FriendModel friendModel)
        {
            if (id != friendModel.Id)
            {
                return BadRequest();
            }

            _context.Entry(friendModel).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!FriendModelExists(id))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }

            return NoContent();
        }

        // POST: api/FriendApi
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPost]
        public async Task<ActionResult<FriendModel>> PostFriendModel([FromBody] FriendModel friendModel)
        {
            await _service.AddFriendAsync(friendModel);

            return CreatedAtAction("GetFriendModel", new { id = friendModel.Id }, friendModel);
        }

        // DELETE: api/FriendApi/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteFriendModel(int id)
        {
            var friendModel = await _service.GetFriendWithIdAsync(id);
            if (friendModel == null)
            {
                return NotFound();
            }

            await _service.RemoveFriendAsync(friendModel);

            return NoContent();
        }

        private bool FriendModelExists(int id)
        {
            return _service.GetFriendWithId(id) != null;
        }
    }
}
