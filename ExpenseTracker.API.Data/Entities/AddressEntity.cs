namespace ExpenseTracker.API.Entities
{
    public class AddressEntity
    {
        public Guid Id { get; set; }
        public Guid VendorId { get; set; }
        public VendorEntity Vendor { get; set; }
        public string StreetName { get; set; } = string.Empty;
        public int StreetNumber { get; set; }
        public int PostalCode { get; set; }
        public string Town { get; set; }  = string.Empty;
        public string Province { get; set; }  = string.Empty;
        public string Country { get; set; } = string.Empty;
    }
}
