namespace ExpenseTracker.API.Entities
{
    public class VendorEntity
    {
        public Guid Id { get; set; }

        public ICollection<ExpenseEntity> Expenses { get; } = new List<ExpenseEntity>();
        public string Name { get; set; } = string.Empty;
        public AddressEntity Address { get; set; }
    }
}
