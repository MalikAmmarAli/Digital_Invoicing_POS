using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace Point_of_Sale.Model
{
    public class Invoice
    {

        public string InvoiceID { get; set; }

        public DateTime? InvoiceDate { get; set; } = DateTime.Now;

        public string SupplierName { get; set; }

        public string SupPhone { get; set; }

        public string SupNatTaxNo { get; set; }

        public string SupAddress { get; set; }

        public string BuyerName { get; set; }

        public string BuyPhone { get; set; }

        public string BuyNatTaxNo { get; set; }

        public string BuyAddress { get; set; }

        public string FBRInvoice { get; set; }

        public string PaymentType { get; set; }

        public bool? Posted_to_FBR { get; set; }

        public string Address { get; set; }

        public string RegistrationType { get; set; }
    }
}
