using POS.Models;
using POS.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;

namespace POS.Controllers
{
    public class InvoiceController : ApiController
    {
        POSEntities1 db = new POSEntities1();

        [HttpGet]
        public HttpResponseMessage GetInvoiceRk()
        {
            db.Configuration.ProxyCreationEnabled = false;
            db.Configuration.LazyLoadingEnabled = false;
            var latestInvoice = db.Invoices.OrderByDescending(i => i.InvoiceRk).FirstOrDefault();

            return Request.CreateResponse(HttpStatusCode.OK, latestInvoice.InvoiceRk);

        }

        [HttpGet]
        public HttpResponseMessage Allinvoices()
        {
            try
            {

                db.Configuration.ProxyCreationEnabled = false;
                db.Configuration.LazyLoadingEnabled = false;

                List<Invoice> inv = db.Invoices.OrderBy(b => b.InvoiceID).ToList();
                return Request.CreateResponse(HttpStatusCode.OK, inv);
            }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.InternalServerError, ex.Message);
            }
        }


        [HttpPost]
        public HttpResponseMessage AddInvoice(Invoice inv)
        {
            try
            {
                db.Invoices.Add(inv);
                db.SaveChanges();
                return Request.CreateResponse(HttpStatusCode.OK, inv.InvoiceID);
            }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.InternalServerError, ex.Message);
            }
        }
        [HttpGet]
        public HttpResponseMessage SearchInvoice(String InvoiceID)
        {
            try
            {
                db.Configuration.ProxyCreationEnabled = false;
                db.Configuration.LazyLoadingEnabled = false;
                var inv = db.Invoices.Where(b => b.InvoiceID == InvoiceID).OrderBy(b => b.InvoiceID).ToList();
                return Request.CreateResponse(HttpStatusCode.OK, inv);
            }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.InternalServerError, ex.Message);
            }
        }

        [HttpDelete]
        public HttpResponseMessage DeleteInvoice(string InvoiceID)
        {
            try
            {
                db.Configuration.ProxyCreationEnabled = false;
                db.Configuration.LazyLoadingEnabled = false;

                // Find the invoice
                var invoice = db.Invoices.FirstOrDefault(b => b.InvoiceID == InvoiceID);

                if (invoice == null)
                {
                    return Request.CreateResponse(HttpStatusCode.NotFound, "Invoice not found");
                }

                // Remove the invoice from the database
                db.Invoices.Remove(invoice);
                db.SaveChanges();

                return Request.CreateResponse(HttpStatusCode.OK, "Invoice deleted successfully");
            }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.InternalServerError, ex.Message);
            }
        }

        [HttpPut]
        public HttpResponseMessage UpdateInvoice(Invoice updatedInvoice)
        {
            try
            {
                db.Configuration.ProxyCreationEnabled = false;
                db.Configuration.LazyLoadingEnabled = false;

                // Find the existing invoice by ID
                var existingInvoice = db.Invoices.FirstOrDefault(b => b.InvoiceID == updatedInvoice.InvoiceID);

                if (existingInvoice == null)
                {
                    return Request.CreateResponse(HttpStatusCode.NotFound, "Invoice not found");
                }

                // Update the fields you want to allow editing
                existingInvoice.InvoiceDate = updatedInvoice.InvoiceDate;
                existingInvoice.SupplierName = updatedInvoice.SupplierName;
                existingInvoice.SupPhone = updatedInvoice.SupPhone;
                existingInvoice.SupNatTaxNo = updatedInvoice.SupNatTaxNo;
                existingInvoice.SupAddress = updatedInvoice.SupAddress;
                existingInvoice.BuyerName = updatedInvoice.BuyerName;
                existingInvoice.BuyPhone = updatedInvoice.BuyPhone;
                existingInvoice.BuyNatTaxNo = updatedInvoice.BuyNatTaxNo;
                existingInvoice.BuyAddress = updatedInvoice.BuyAddress;
                existingInvoice.FBRInvoice = updatedInvoice.FBRInvoice;
                existingInvoice.PaymentType = updatedInvoice.PaymentType;
                existingInvoice.Posted_to_FBR = updatedInvoice.Posted_to_FBR;
                existingInvoice.Address = updatedInvoice.Address;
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

        [HttpPut]
        public HttpResponseMessage PostToFbr(string InvoiceID, String FBRInvoiceNo)
        {
            try
            {
                db.Configuration.ProxyCreationEnabled = false;
                db.Configuration.LazyLoadingEnabled = false;

                // Find the existing invoice by ID
                var existingInvoice = db.Invoices.FirstOrDefault(b => b.InvoiceID == InvoiceID);

                if (existingInvoice == null)
                {
                    return Request.CreateResponse(HttpStatusCode.NotFound, "Invoice not found");
                }

                // Update the fields you want to allow editing
                
                existingInvoice.FBRInvoice = FBRInvoiceNo;
                existingInvoice.Posted_to_FBR = true;
                // ... add more fields as needed ...

                // Save the changes
                db.SaveChanges();

                return Request.CreateResponse(HttpStatusCode.OK, "Invoice Updated Successfully");
            }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.InternalServerError, ex.Message);
            }
        }






    }
}
