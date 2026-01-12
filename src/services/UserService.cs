using Dinge.Models;
using Dinge.Repositories;

namespace Dinge.Services
{
    public class UserService
    {
        private readonly UserRepository _repository;

        public UserService(UserRepository repository)
        {
            _repository = repository;
        }

        public async Task<User> CreateUserAsync(User user)
        {
            if (string.IsNullOrWhiteSpace(user.Name))
                throw new ArgumentException("Name is required");

            if (string.IsNullOrWhiteSpace(user.SkillLevel))
                throw new ArgumentException("Skill level is required");

            return await _repository.CreateAsync(user);
        }

        public async Task<User?> GetUserAsync(string id)
        {
            return await _repository.GetByIdAsync(id);
        }

        public async Task<List<User>> GetAllUsersAsync()
        {
            return await _repository.GetAllAsync();
        }
    }
}
