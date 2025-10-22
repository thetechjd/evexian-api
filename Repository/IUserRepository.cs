using api.Models;
using api.DTO;


namespace api.Repository
{
    public interface IUserRepository : IRepository<User>
    {
         void UpdateBalance(string userId, decimal amount);
    void TransferBalance(string fromUserId, string toUserId, decimal amount);

    User GetByWalletAddressOrEmail(string identifier);

   WalletDetailsDTO GetWalletDetailsByEmail(string email);

    }
}