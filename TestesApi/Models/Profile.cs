using System.ComponentModel.DataAnnotations;

namespace TestesApi.Models
{
    public class Profile
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public User User { get; set; }
    }
}
