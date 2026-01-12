using Google.Cloud.Firestore;
using Dinge.Models;

namespace Dinge.Repositories
{
    public class UserRepository
    {
        private readonly FirestoreDb _firestore;
        private const string Collection = "users";

        public UserRepository(FirestoreDb firestore)
        {
            _firestore = firestore;
        }

        public async Task<User> CreateAsync(User user)
        {
            var doc = _firestore.Collection(Collection).Document();
            user.Id = doc.Id;
            user.CreatedAt = DateTime.UtcNow;

            await doc.SetAsync(user);
            return user;
        }

        public async Task<User?> GetByIdAsync(string id)
        {
            var doc = await _firestore.Collection(Collection)
                                      .Document(id)
                                      .GetSnapshotAsync();

            return doc.Exists ? doc.ConvertTo<User>() : null;
        }

        public async Task<List<User>> GetAllAsync()
        {
            var snapshot = await _firestore.Collection(Collection).GetSnapshotAsync();
            return snapshot.Documents.Select(d => d.ConvertTo<User>()).ToList();
        }
    }
}
