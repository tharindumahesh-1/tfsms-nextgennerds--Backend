using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace paymentManager.Models
{
    public class Supplier
    {
        [Key]
        public int SupplierId { get; set; }

        [Required]
        [StringLength(100)]
        public string Name { get; set; }

        [StringLength(20)]
        public string Contact { get; set; }

        [StringLength(100)]
        public string Email { get; set; }

        [StringLength(200)]
        public string Area { get; set; }

        public DateTime JoinDate { get; set; } = DateTime.Now;

        public bool IsActive { get; set; } = true;

        [StringLength(50)] // New: Bank Account Number
        public string BankAccount { get; set; }

        // Navigation properties
        public ICollection<Payment> Payments { get; set; }
        //public ICollection<Advance> Advances { get; set; }
        //public ICollection<Debt> Debts { get; set; }
        public ICollection<Incentive> Incentives { get; set; }
        public ICollection<GreenLeafData> GreenLeafData { get; set; } // Ensure this is here
    }
}
