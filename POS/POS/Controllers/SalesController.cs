using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using POS.Models;

namespace POS.Controllers
{
    public class SalesController : ApiController
    {
        POSEntities1 db = new POSEntities1();

        [HttpGet]
        public HttpResponseMessage GetSaleRk()
        {
            db.Configuration.ProxyCreationEnabled = false;
            db.Configuration.LazyLoadingEnabled = false;
            var latestSale = db.Sales.OrderByDescending(i => i.SaleRk).FirstOrDefault();

            return Request.CreateResponse(HttpStatusCode.OK, latestSale.SaleRk);

        }

        [HttpGet]
        public HttpResponseMessage AllSales()
        {
            try
            {
                db.Configuration.ProxyCreationEnabled = false;
                db.Configuration.LazyLoadingEnabled = false;
                List<Sale> obj = db.Sales.OrderBy(b => b.SaleID).ToList();
                return Request.CreateResponse(HttpStatusCode.OK, obj);
            }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.InternalServerError, ex.Message);
            }
        }


        [HttpPost]
        public HttpResponseMessage AddSale(Sale sal)
        {
            try
            {
                db.Sales.Add(sal);
                db.SaveChanges();
                return Request.CreateResponse(HttpStatusCode.OK, sal.SaleID);
            }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.InternalServerError, ex.Message);
            }
        }


        [HttpGet]
        public HttpResponseMessage SearchSale(String InvoiceID)
        {
            try
            {
                db.Configuration.ProxyCreationEnabled = false;
                db.Configuration.LazyLoadingEnabled = false;
                var sal = db.Sales.Where(b => b.InvoiceId == InvoiceID).OrderBy(b => b.InvoiceId).ToList();
                return Request.CreateResponse(HttpStatusCode.OK, sal);
            }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.InternalServerError, ex.Message);
            }
        }

        //[HttpDelete]
        //public HttpResponseMessage DeleteInvoice(string InvoiceID)
        //{
        //    try
        //    {
        //        db.Configuration.ProxyCreationEnabled = false;
        //        db.Configuration.LazyLoadingEnabled = false;

        //        // Find the invoice
        //        var invoice = db.Sales.FirstOrDefault(b => b.InvoiceId == InvoiceID);

        //        if (invoice == null)
        //        {
        //            return Request.CreateResponse(HttpStatusCode.NotFound, "Sales not found");
        //        }

        //        // Remove the invoice from the database
        //        db.Sales.Remove(invoice);
        //        db.SaveChanges();

        //        return Request.CreateResponse(HttpStatusCode.OK, "Sale deleted successfully");
        //    }
        //    catch (Exception ex)
        //    {
        //        return Request.CreateResponse(HttpStatusCode.InternalServerError, ex.Message);
        //    }
        //}

        [HttpDelete]
        public HttpResponseMessage DeleteInvoice(string InvoiceID)
        {
            try
            {
                db.Configuration.ProxyCreationEnabled = false;
                db.Configuration.LazyLoadingEnabled = false;

                var sales = db.Sales.Where(s => s.InvoiceId == InvoiceID).ToList();

                if (sales.Count == 0)
                {
                    return Request.CreateResponse(HttpStatusCode.NotFound, "No sales found.");
                }

                foreach (var sale in sales)
                {
                    db.Sales.Remove(sale);
                }

                db.SaveChanges();

                return Request.CreateResponse(HttpStatusCode.OK, "Sales deleted successfully.");
            }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.InternalServerError, ex.Message);
            }
        }

        [HttpPut]
        public HttpResponseMessage UpdateSales(Sale updatedSale)
        {
            try
            {
                db.Configuration.ProxyCreationEnabled = false;
                db.Configuration.LazyLoadingEnabled = false;

                // Find the existing invoice by ID
                var existingSale = db.Sales.FirstOrDefault(b => b.SaleID == updatedSale.SaleID);

                if (existingSale == null)
                {
                    return Request.CreateResponse(HttpStatusCode.NotFound, "Sales not found");
                }

                // Update the fields you want to allow editing
                existingSale.ProdQuantity = updatedSale.ProdQuantity;
                existingSale.InvoiceId = updatedSale.InvoiceId;
                existingSale.ProdDescription = updatedSale.ProdDescription;
                existingSale.STRate = updatedSale.STRate;
                existingSale.TotalST = updatedSale.TotalST;
                existingSale.PriceWithST = updatedSale.PriceWithST;
                existingSale.Per_Item_Rate = updatedSale.Per_Item_Rate;
                existingSale.UOM = updatedSale.UOM;
                existingSale.PriceWithoutST = updatedSale.PriceWithoutST;
                existingSale.FurtherTax = updatedSale.FurtherTax;
                existingSale.ExtraTax = updatedSale.ExtraTax;
                // ... add more fields as needed ...

                // Save the changes
                db.SaveChanges();

                return Request.CreateResponse(HttpStatusCode.OK, "Invoice updated successfully");
            }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.InternalServerError, ex.Message);
            }
        }














    }
}