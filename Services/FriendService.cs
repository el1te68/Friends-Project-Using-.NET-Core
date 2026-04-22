using Microsoft.EntityFrameworkCore;
using Project06.Data;
using Project06.Models;

namespace Project06.Services
{
    public interface IFriendService
    {
        void AddFriend(FriendModel friend);
        FriendModel GetFriendWithId(int id);
        List<FriendModel> GetFriends();
        void RemoveFriend(FriendModel friend);
        void UpdateFriend(FriendModel friend);
        Task RemoveFriendAsync(FriendModel friend);
        Task UpdateFriendAsync(FriendModel friend);
        Task<FriendModel> GetFriendWithIdAsync(int id);
        Task<List<FriendModel>> GetFriendsAsync();
        Task AddFriendAsync(FriendModel friend);
        void NameToUpper();
    }

    public class FriendService : IFriendService
    {
        private readonly AppDbContext _context;
        public FriendService(AppDbContext context)
        {
            _context = context;
        }

        // *** Create ***
        public void AddFriend(FriendModel friend)
        {
            _context.Friends.Add(friend);
            _context.SaveChanges();
        }
        public async Task AddFriendAsync(FriendModel friend)
        {
            _context.Friends.Add(friend);
            await _context.SaveChangesAsync();
        }

        // *** Read ***
        public List<FriendModel> GetFriends()
        {
            return _context.Friends.ToList();
        }
        public async Task<List<FriendModel>> GetFriendsAsync()
        {
            return await _context.Friends.ToListAsync();
        }
        public FriendModel GetFriendWithId(int id)
        {
            return _context.Friends.First(friend => friend.Id == id);
        }
        public async Task<FriendModel> GetFriendWithIdAsync(int id)
        {
            return await _context.Friends.AsNoTracking().FirstOrDefaultAsync(friend => friend.Id == id);
        }

        // *** Update ***
        public void UpdateFriend(FriendModel friend)
        {
            _context.Friends.Update(friend);
            _context.SaveChanges();
        }
        public async Task UpdateFriendAsync(FriendModel friend)
        {
            _context.Friends.Update(friend);
            await _context.SaveChangesAsync();
        }

        // *** Delete ***
        public void RemoveFriend(FriendModel friend)
        {
            _context.Friends.Remove(friend);
            _context.SaveChanges();
        }
        public async Task RemoveFriendAsync(FriendModel friend)
        {
            _context.Friends.Remove(friend);
            await _context.SaveChangesAsync();
        }


        public void NameToUpper()
        {
            List<FriendModel> friends = _context.Friends.ToList();
            foreach (FriendModel friend in friends)
            {
                friend.Name = friend.Name.ToUpper();
                _context.Friends.Update(friend);
            }
            _context.SaveChanges();
        }
    }
}
