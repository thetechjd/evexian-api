using api.Repository;
using api.DTO;


namespace api.Services
{
    public class UserService : IUserService
    {
        private readonly IUserRepository _userRepository;

        public UserService(IUserRepository userRepository)
        {
            _userRepository = userRepository;
        }

        public void AddBalance(string userId, decimal amount)
    {
        if (amount <= 0)
            throw new ArgumentException("Amount must be greater than zero");

        _userRepository.UpdateBalance(userId, amount);
    }

    public void TransferBalance(string fromUserId, string recipient, decimal amount)
    {
        if (amount <= 0)
        throw new ArgumentException("Amount must be greater than zero");

    var fromUser = _userRepository.GetById(fromUserId);
    if (fromUser == null)
        throw new Exception("Sender not found");

    // Lookup recipient by wallet address or email
    var toUser = _userRepository.GetByWalletAddressOrEmail(recipient);
    if (toUser == null)
        throw new Exception("Recipient not found");

    if (fromUser.Balance < amount)
        throw new Exception("Insufficient balance");

    // Adjust balances
    fromUser.Balance -= amount;
    toUser.Balance += amount;

    // Save changes
    _userRepository.Update(fromUser);
    _userRepository.Update(toUser);
    }

    public async Task<WalletDetailsDTO> GetWalletDetailsByEmailAsync(string email)
{
    return await Task.FromResult(_userRepository.GetWalletDetailsByEmail(email));
}
    }

    
}