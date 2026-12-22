namespace paymentManager.DTOs
{
    public class SupplierDTO
    {
        public int SupplierId { get; set; }
        public string Name { get; set; }
      
        public bool IsActive { get; set; }
        public string BankAccount { get; internal set; }
    }
}
