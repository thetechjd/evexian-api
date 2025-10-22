using api.Models;
using api.Repository;
using api.DTO;
using Microsoft.EntityFrameworkCore;

namespace Repository
{
    public class UserRepository : IUserRepository
    {
       private readonly ApplicationDbContext _context;

       public UserRepository(ApplicationDbContext context)
       {
        _context = context;
       }

       public User Save(User user)
       {
        _context.Add(user);
        _context.SaveChanges();
        return user;
       }

       public User Update(User user)
       {
        _context.Entry(user).State = EntityState.Modified;
        _context.SaveChanges();
        return user;
       }

       public List<User> List()
       {
        return _context.Users
        .Include(u => u.Receipts)
        .ToList();
       }

       public void Delete(User user)
       {
        _context.Users.Remove(user);
        _context.SaveChanges();
       }

       public User GetById(string Id)
       {
        return _context.Users.Find(Id);
       }

        public User GetByWalletAddressOrEmail(string identifier)
{
    return _context.Users
        .FirstOrDefault(u => u.WalletAddress == identifier || u.Email == identifier);
}

      public WalletDetailsDTO GetWalletDetailsByEmail(string email)
{
    var user = _context.Users
        .Where(u => u.Email == email)
        .Select(u => new WalletDetailsDTO
        {
            Email = u.Email,
            WalletAddress = u.WalletAddress,
            Balance = u.Balance
        })
        .FirstOrDefault();

    if (user == null)
        throw new KeyNotFoundException("User not found.");

    return user;
}
    public void UpdateBalance(string userId, decimal amount)
    {
        var user = _context.Users.FirstOrDefault(u => u.Id == userId.ToString());
        if (user == null)
            throw new Exception("User not found");

        user.Balance += amount;
        _context.SaveChanges();
    }

    public void TransferBalance(string fromUserId, string toUserId, decimal amount)
    {
        var fromUser = _context.Users.FirstOrDefault(u => u.Id == fromUserId.ToString());
        var toUser = _context.Users.FirstOrDefault(u => u.Id == toUserId.ToString());

        if (fromUser == null || toUser == null)
            throw new Exception("User not found");

        if (fromUser.Balance < amount)
            throw new Exception("Insufficient balance");

        fromUser.Balance -= amount;
        toUser.Balance += amount;

        _context.SaveChanges();
    }

    }
}