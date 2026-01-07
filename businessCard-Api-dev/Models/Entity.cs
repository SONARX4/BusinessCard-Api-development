using System.ComponentModel.DataAnnotations;

namespace BusinessCardAPI.Models
{
    public abstract class Entity 
    {
        [Key]
        public string Id { get; init; } = Guid.NewGuid().ToString();
    }
}
