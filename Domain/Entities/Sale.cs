using Domain.Abstractions;

namespace Domain.Entities
{
    public class Sale: IEntity
    {
        public int Id { get; set; }
        public Employee Employee { get; set; }
        public Customer Customer { get; set; }
        public Product Product { get; set; }
        public DateTime Date { get; set; }
    }
}
