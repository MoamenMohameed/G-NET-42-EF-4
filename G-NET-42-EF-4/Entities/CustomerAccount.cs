using G_NET_42_EF_4.Entities.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace G_NET_42_EF_4.Entities
{
    public class CustomerAccount
    {
        public int CustomerId { get; set; }

        [MaxLength(20)]
        public string AccountNumber { get; set; }

        public OwnershipType OwnershipType { get; set; }

        public DateTime OwnershipStartDate { get; set; }

        public AccountStatus AccountStatus { get; set; }

        public Customer Customer { get; set; }
        public Account Account { get; set; }
    }
}
