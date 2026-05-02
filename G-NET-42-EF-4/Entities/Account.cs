using G_NET_42_EF_4.Entities.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Transactions;

namespace G_NET_42_EF_4.Entities
{
    public class Account
    {
        [Key]
        [MaxLength(20)]
        public string AccountNumber { get; set; }

        public AccountType AccountType { get; set; }

        public DateTime OpeningDate { get; set; }

        public decimal CurrentBalance { get; set; }

        [MaxLength(20)]
        public string BranchCode { get; set; }
        public Branch Branch { get; set; }
        public ICollection<CustomerAccount> CustomerAccounts { get; set; } = new List<CustomerAccount>();
        public ICollection<Transaction> Transactions { get; set; } = new List<Transaction>();
    }
}
