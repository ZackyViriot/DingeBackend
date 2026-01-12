using Google.Cloud.Firestore;

namespace Dinge.Models
{
    [FirestoreData]
    public class User
    {
        [FirestoreProperty]
        public string Id { get; set; }
        
        [FirestoreProperty]
        public string Name { get; set; }
        
        [FirestoreProperty]
        public string Email { get; set; }
        
        [FirestoreProperty]
        public string SkillLevel { get; set; } // Beginner, Intermediate, Advanced, Pro
        
        [FirestoreProperty]
        public string Location { get; set; }
        
        [FirestoreProperty]
        public string Bio { get; set; }
        
        [FirestoreProperty]
        public List<string> PlayStyles { get; set; } // Singles, Doubles, Mixed
        
        [FirestoreProperty]
        public DateTime CreatedAt { get; set; }
        
        [FirestoreProperty]
        public DateTime? UpdatedAt { get; set; }
    }
}