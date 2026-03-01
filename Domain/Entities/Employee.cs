using Domain.Abstractions;

namespace Domain.Entities
{
    public class Employee : IEntity
    {
        public int Id { get; set; }
        public string Name { get; set; }
    }
}
