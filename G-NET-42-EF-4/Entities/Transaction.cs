using G_NET_42_EF_4.Entities.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace G_NET_42_EF_4.Entities
{
    public class Transaction
    {
        [Key]
        [MaxLength(20)]
        public string TransactionNumber { get; set; }

        public DateTime TransactionDate { get; set; }

        public decimal Amount { get; set; }

        public TransactionType TransactionType { get; set; }

        [MaxLength(500)]
        public string? Note { get; set; }

        [MaxLength(20)]
        public string AccountNumber { get; set; }

        public Account Account { get; set; }
    }
}
