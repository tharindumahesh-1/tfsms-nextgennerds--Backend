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

        [StringLength(50)]
        public string BankAccount { get; set; }

        [StringLength(20)]
        public string Contact { get; set; }

        [StringLength(50)]
        public string Area { get; set; }

        public DateTime JoinDate { get; set; } = DateTime.Now;

        public bool IsActive { get; set; } = true;

        public DateTime CreatedDate { get; set; } = DateTime.Now;

        [StringLength(100)]
        public string CreatedBy { get; set; } = "System";

        // Navigation properties
        public virtual ICollection<Payment> Payments { get; set; }
        public virtual ICollection<GreenLeafData> GreenLeafData { get; set; }
        public virtual ICollection<Incentive> Incentives { get; set; }
    }
}
