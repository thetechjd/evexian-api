using api.DTO;

namespace api.Services
{


    public interface IUserService
    {
        void AddBalance(string userId, decimal amount);
    void TransferBalance(string fromUserId, string toUserId, decimal amount);

    Task<WalletDetailsDTO> GetWalletDetailsByEmailAsync(string email);
    }

}

    


