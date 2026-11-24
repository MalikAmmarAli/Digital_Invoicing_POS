using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Point_of_Sale.Model
{
    public class Sales
    {
        public Nullable<int> ProdQuantity { get; set; }

        public string InvoiceId { get; set; }
        public string SaleID { get; set; }
        public string ProdDescription { get; set; }
        public Nullable<decimal> PriceWithoutST { get; set; }
        public Nullable<decimal> STRate { get; set; }
        public Nullable<decimal> TotalST { get; set; }
        public Nullable<decimal> PriceWithST { get; set; }
        public Nullable<decimal> FurtherTax { get; set; }
        public Nullable<decimal> ExtraTax { get; set; }
        public string UOM { get; set; }

        public int? Per_Item_Rate { get; set; }
        public bool? IsExisting { get; set; }

    }
}
