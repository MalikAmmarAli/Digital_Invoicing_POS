
using Newtonsoft.Json;
using Point_of_Sale.Model;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Printing;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Point_of_Sale
{
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
            ddPaymentMethod.SendToBack();
            txtSupplierName.IsReadOnly = true;
            txtSupplierTaxNo.IsReadOnly = true;
            txtSuppierNumber.IsReadOnly = true;
            txtSupplierAddress.IsReadOnly = true;
            txtSupplierName.Text = "CHAJJIMAR FEEDS";
            txtSupplierTaxNo.Text = "A328495";
            txtSuppierNumber.Text = "03009561975";
            txtSupplierAddress.Text = "Village Chajimaar Jand District Attock";

        }
        List<Sales> saleList = new List<Sales>();
        List<Invoice> InvoiceList = new List<Invoice>();
        Invoice _invoice = new Invoice();
        Sales _sale = new Sales();
        string invoiceRk2, SaleRk2;
        int SaleRk1;
        int invoiceRk1;
        public bool isClosing;

        public async void InvoiceIDPlus()
        {
            var invoicerkUrl = "http://localhost:8080/api/Invoice/GetInvoiceRk";
            string invoiceRk = "0";

            try
            {
                var response = await client.GetAsync(invoicerkUrl);
                if (response.IsSuccessStatusCode)
                {
                    invoiceRk = await response.Content.ReadAsStringAsync();
                }
            }
            catch
            {
                // Agar API fail ho jaye to default value
                invoiceRk = "0";
            }

            if (string.IsNullOrEmpty(invoiceRk) || invoiceRk == "0")
            {
                // Table empty, first invoice
                invoiceRk1 = 1;
            }
            else
            {
                invoiceRk1 = Convert.ToInt32(invoiceRk) + 1;
            }

            invoiceRk2 = "CF-" + invoiceRk1.ToString("D4");
            lblInvoiceId.Text = invoiceRk2;
        }

        private static readonly HttpClient client = new HttpClient();
        private async void btnInvoiceDetail_Click(object sender, EventArgs e)
        {
            //pnlManageInvoice?.Dispose();
            this.Refresh();
            rdposttoFBRTrue.Checked = false;
            rdposttoFBRFalse.Checked = true;
            pnlDetail.Visible = true;
            pnlDetail.Enabled = true;
            pnlDetail.BringToFront();
            pnlManageInvoice.Visible = false;
            pnlManageInvoice.Enabled = false;

            btnPosttoFBR.Visible = false;
            UpdateInvoiceBtn.Visible = false;
            btnSubmit.Visible = true;

            InvoiceIDPlus();

            // New invoice ka date
            lblDate.Text = DateTime.Now.ToString("yyyy-MM-dd");
            siticoneDateTimePicker1.Date = DateTime.Now;

            ddPaymentMethod.SelectedIndex = 1;

        }

        private async Task UpdateFBRData(string invoiceID, string fbrInvoiceNo)
        {
            using (HttpClient client = new HttpClient())
            {
                string url = $"http://localhost:8080/api/Invoice/PostToFbr?InvoiceID={invoiceID}&FBRInvoiceNo={fbrInvoiceNo}";

                HttpResponseMessage response = await client.PutAsync(url, null);

                if (response.IsSuccessStatusCode)
                {
                    MessageBox.Show("Invoice Posted to FBR Successfully \n Invoice No: " + fbrInvoiceNo);
                    Refresh();
                }
                else
                {
                    string error = await response.Content.ReadAsStringAsync();
                    MessageBox.Show(error);
                }
            }
        }

      
        public async Task GetAllInvoices()
        {
            InvoiceList.Clear();
            gvManageInvoice.Rows.Clear();
            string apiUrl = "http://localhost:8080/api/Invoice/Allinvoices";

            using (HttpClient client = new HttpClient())
            {
                HttpResponseMessage response = await client.GetAsync(apiUrl);

                if (response.IsSuccessStatusCode)
                {
                    var result = await response.Content.ReadAsStringAsync();
                    InvoiceList = JsonConvert.DeserializeObject<List<Invoice>>(result);

                    foreach (var dt in InvoiceList)
                    {
                        int _row_index = gvManageInvoice.Rows.Add();
                        DataGridViewRow row = gvManageInvoice.Rows[_row_index];

                        // ✅ Fill invoice table columns
                        row.Cells["Invoice_ID"].Value = dt.InvoiceID;
                        row.Cells["Buyer_Name"].Value = dt.BuyerName;
                        row.Cells["Invoice_Date"].Value = dt.InvoiceDate;
                        row.Cells["Posted_FBR"].Value = dt.Posted_to_FBR;
                        row.Cells["FBRInvoiceNo"].Value = dt.FBRInvoice;

                    }
                }
                else
                {
                    string errorResult = await response.Content.ReadAsStringAsync();
                    MessageBox.Show("Error: " + response.StatusCode + "\nDetails: " + errorResult);
                }
            }
        }
        private void btnProduct_Click(object sender, EventArgs e)
        {
            this.Refresh();
            pnlDetail.SendToBack();
            pnlDetail.Visible = false;
            pnlDetail.Enabled = false;
            pnlManageInvoice.Visible = true;
            pnlManageInvoice.Enabled = true;
            pnlManageInvoice.BringToFront();

            btnSubmit.Visible = false;
            UpdateInvoiceBtn.Visible = true;
            btnPosttoFBR.Visible = true;


            GetAllInvoices();



        }

        private void printDocument_PrintPage(object sender, System.Drawing.Printing.PrintPageEventArgs e)
        {
            Graphics g = e.Graphics;
            Font headerFont = new Font("Arial", 14, FontStyle.Bold);
            Font boldFont = new Font("Arial", 10, FontStyle.Bold);
            Font normalFont = new Font("Arial", 10);
            Pen blackPen = Pens.Black;

            int startX = 40;
            int startY = 40;
            int pageWidth = 750;
            int headX = 300;
            int headY = 40;

            // === HEADER TITLE ===
            g.DrawRectangle(blackPen, headX, headY, 250, 30);
            g.DrawString("SALES TAX INVOICE", headerFont, Brushes.Black, headX + 10, headY + 5);

            // === Invoice Info ===
            g.DrawString("Sales Tax Invoice Number: " + _invoice.InvoiceID, boldFont, Brushes.Black, startX, startY + 50);
            g.DrawString("Invoice Date:" + _invoice.InvoiceDate.ToString(), boldFont, Brushes.Black, startX + 270, startY + 50);
            //g.DrawString("Time of Supply: ____________", boldFont, Brushes.Black, startX + 520, startY + 50);

            // === Supplier & Buyer Boxes ===
            int boxY = startY + 80;
            g.DrawRectangle(blackPen, startX, boxY, pageWidth, 130);

            // Supplier (Left)
            int supplierLabelX = startX + 10;
            int supplierValueX = startX + 160;
            int lineGap = 22;

            g.DrawString("Supplier's Name:", boldFont, Brushes.Black, supplierLabelX, boxY + 10);
            g.DrawString(_invoice.SupplierName, normalFont, Brushes.Black, supplierValueX, boxY + 10);

            g.DrawString("Supplier's Address:", boldFont, Brushes.Black, supplierLabelX, boxY + 10 + lineGap);
            string supplierAddress = _invoice.SupAddress;
            g.DrawString(supplierAddress, normalFont, Brushes.Black,
                new RectangleF(supplierValueX, boxY + 10 + lineGap, 240, 35));

            g.DrawString("Supplier's Telephone No: " + _invoice.SupPhone, boldFont, Brushes.Black, supplierLabelX, boxY + 10 + (lineGap * 3));

            g.DrawString("Supplier's National Tax No: " + _invoice.SupNatTaxNo, boldFont, Brushes.Black, supplierLabelX, boxY + 10 + (lineGap * 4));

            // Buyer (Right)
            int buyerX = startX + 430;
            int buyerLabelX = buyerX;
            int buyerValueX = buyerX + 150;

            g.DrawString("Buyer's Name:", boldFont, Brushes.Black, buyerLabelX, boxY + 10);
            g.DrawString(_invoice.BuyerName, normalFont, Brushes.Black, buyerValueX, boxY + 10);

            g.DrawString("Buyer's Address:", boldFont, Brushes.Black, buyerLabelX, boxY + 10 + lineGap);
            string buyerAddress = _invoice.BuyAddress;
            g.DrawString(buyerAddress, normalFont, Brushes.Black,
                new RectangleF(buyerValueX, boxY + 10 + lineGap, 240, 35));

            g.DrawString("Buyer's Telephone No:" + _invoice.BuyPhone, boldFont, Brushes.Black, buyerLabelX, boxY + 10 + (lineGap * 2));

            g.DrawString("Buyer's National Tax No: " + _invoice.BuyNatTaxNo, boldFont, Brushes.Black, buyerLabelX, boxY + 10 + (lineGap * 3));

            g.DrawString("Posted to FBR: " + _invoice.Posted_to_FBR, boldFont, Brushes.Black, buyerLabelX, boxY + 10 + (lineGap * 4));

            // === Posted to FBR ===
            int termsY = boxY + 130;
            //  g.DrawString("Terms of Sale:" + _invoice.TermsOfSale, boldFont, Brushes.Black, startX, termsY);
            // Line after Terms of Sale
            //    g.DrawLine(blackPen, startX, termsY + 18, startX + pageWidth, termsY + 18);

            // === Table Header ===
            int tableY = termsY + 25;
            int[] colWidths = { 70, 190, 120, 90, 130, 130 };
            string[] headers = { "Quantity", "Description", "Value Excl. Tax", "Rate of Tax", "Sales Tax Payable", "Value Incl. Tax" };

            int currentX = startX;
            for (int i = 0; i < headers.Length; i++)
            {
                g.DrawRectangle(blackPen, currentX, tableY, colWidths[i], 30);
                g.DrawString(headers[i], boldFont, Brushes.Black, currentX + 5, tableY + 8);
                currentX += colWidths[i];
            }

            // === Table Row ===
            int rowY = tableY + 30;
            currentX = startX;
            foreach (var sale in saleList)
            {
                currentX = startX;
                // Convert each sale’s data into string array
                string[] rowData =
                {
                    sale.ProdQuantity.ToString(),
                    sale.ProdDescription,
                    sale.PriceWithoutST.ToString(),
                    sale.STRate.ToString(),
                    sale.TotalST.ToString(),
                    sale.PriceWithST.ToString()
                };

                for (int i = 0; i < rowData.Length; i++)
                {
                    g.DrawRectangle(blackPen, currentX, rowY, colWidths[i], 30);
                    g.DrawString(rowData[i], normalFont, Brushes.Black, currentX + 5, rowY + 8);
                    currentX += colWidths[i];
                }


                // === Total Row ===
                rowY += 30;

            }

            // === TOTAL ROW ===
            g.DrawRectangle(blackPen, startX, rowY, colWidths[0] + colWidths[1], 30);
            g.DrawString("TOTAL", boldFont, Brushes.Black, startX + 10, rowY + 8);

            // calculate grand total (sum of PriceWithST)
            decimal grandTotal = Convert.ToDecimal(saleList.Sum(x => x.PriceWithST));

            currentX = startX + colWidths[0] + colWidths[1];
            for (int i = 0; i < 4; i++) // 4 cells: ValueExcl, Rate, SalesTax, ValueIncl
            {
                g.DrawRectangle(blackPen, currentX, rowY, colWidths[i + 2], 30);

                if (i == 3)
                    g.DrawString(grandTotal.ToString("N1"), boldFont, Brushes.Black, currentX + 5, rowY + 8);

                currentX += colWidths[i + 2];
            }

        }

        int nextSaleNumber;
        private async void btnAddRow_Click(object sender, EventArgs e)
        {
            string newSaleRk = "SL_"; // Default value
            

            // ✅ Generate SaleID like invoice code
            try
            {
                var saleRkUrl = "http://localhost:8080/api/Sales/GetSaleRk";
                var response = await client.GetAsync(saleRkUrl);

                if (response.IsSuccessStatusCode)
                {
                    string lastSaleRk = await response.Content.ReadAsStringAsync();

                    
                    if (string.IsNullOrEmpty(lastSaleRk) || lastSaleRk == "0")
                    {
                        // Table empty, first sale
                        nextSaleNumber = 1;
                    }
                    else
                    {
                        nextSaleNumber = Convert.ToInt32(lastSaleRk) + 1;
                    }

                    newSaleRk = "SL_" + nextSaleNumber;

                    // Optional: display in UI or assign to model
                    _sale.SaleID = newSaleRk;
                }
                else
                {
                    SaleRk1 += 1;
                    newSaleRk = "SL_" + SaleRk1;
                    SaleRk2 = newSaleRk;
                    _sale.SaleID = SaleRk2;
                }
            }
            catch
            {
                newSaleRk = "SL_1";
                _sale.SaleID = newSaleRk;
            }

            // ✅ Check if last row is fully filled
            if (gvProduct.Rows.Count > 0)
            {
                DataGridViewRow lastRow = gvProduct.Rows[gvProduct.Rows.Count - 1];
                foreach (DataGridViewCell cell in lastRow.Cells)
                {
                    if (cell.Value == null || string.IsNullOrWhiteSpace(cell.Value.ToString()))
                    {
                        MessageBox.Show("Please fill all cells in the current row before adding a new one.");
                        SaleRk1--;
                        nextSaleNumber--;
                        return;
                    }
                }
            }

            // ✅ Add new row
            int rowIndex = gvProduct.Rows.Add();
            DataGridViewRow newRow = gvProduct.Rows[rowIndex];
            MakeOnlyRowEditable(rowIndex);

            // Assign SaleID and default STRate
            newRow.Cells["SaleID"].Value = newSaleRk;
            newRow.Cells["rate_SalesTax"].Value = 10;
            newRow.Cells["DescriptionOfGood"].Value = "Dairy Feed";
            newRow.Cells["Rate_Per_Item"].Value = 1;

            // ✅ Add to saleList immediately
            Sales newSale = new Sales
            {
                SaleID = newSaleRk,
                STRate = 10
            };
            saleList.Add(newSale);
        }

        private void btnDeleteRow_Click(object sender, EventArgs e)
        {
            if (gvProduct.SelectedCells.Count > 0)
            {
                string saleID = gvProduct.SelectedRows[0].Cells["SaleID"].Value.ToString();



                int rowIndex = gvProduct.SelectedCells[0].RowIndex;
                gvProduct.Rows.RemoveAt(rowIndex);
                if (saleList.Count > rowIndex)
                    saleList.RemoveAt(rowIndex); // Remove from saleList too
                
            }

            else
            {
                MessageBox.Show("Please select a cell to delete its row.");
            }

        }

        private void gvProduct_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            var row = gvProduct.Rows[e.RowIndex];

            // Check if saleList has object for this row
            while (saleList.Count <= e.RowIndex)
                saleList.Add(new Sales()); // ensure object exists

            var sale = saleList[e.RowIndex];

            sale.ProdQuantity = Convert.ToInt32(row.Cells["colQuantity"].Value ?? 0);
            sale.Per_Item_Rate = Convert.ToInt32(row.Cells["Rate_Per_Item"].Value ?? 0); 
            sale.PriceWithoutST = Convert.ToDecimal(row.Cells["val_ex_salesTax"].Value ?? 0);
            sale.ProdDescription = Convert.ToString(row.Cells["DescriptionOfGood"].Value ?? "");
            if (row.Cells["UOM"] is DataGridViewComboBoxCell uomCell)
                sale.UOM = Convert.ToString(uomCell.Value ?? uomCell.Items[0]); // fallback
            else
                sale.UOM = Convert.ToString(row.Cells["UOM"].Value ?? ""); 
            sale.STRate = Convert.ToDecimal(row.Cells["rate_SalesTax"].Value ?? 0);
            sale.TotalST = (sale.PriceWithoutST * sale.STRate) / 100;
            sale.PriceWithST = sale.PriceWithoutST + sale.TotalST;

            // Update GridView cells for totals
            row.Cells["val_ex_salesTax"].Value = sale.PriceWithoutST;
            row.Cells["total_tax_payable"].Value = sale.TotalST;
            row.Cells["val_inc_salesTax"].Value = sale.PriceWithST;
        }

        private void MakeOnlyRowEditable(int editableRowIndex)
        {
            for (int i = 0; i < gvProduct.Rows.Count; i++)
            {
                DataGridViewRow row = gvProduct.Rows[i];
                row.ReadOnly = (i != editableRowIndex); // sirf selected row editable
            }
        }


        private async void btnSubmit_Click(object sender, EventArgs e)
        {
            // Reset previous error states
            lblDate.ForeColor = Color.Black;
            // ... baki validations ...

            // Assign invoice fields
            _invoice.RegistrationType = ddPaymentMethod.SelectedItem?.ToString();
            _invoice.InvoiceID = lblInvoiceId.Text;
            _invoice.InvoiceDate = siticoneDateTimePicker1.GetDate();
            _invoice.SupplierName = txtSupplierName.Text;
            _invoice.SupPhone = txtSuppierNumber.Text;
            _invoice.SupNatTaxNo = txtSupplierTaxNo.Text;
            _invoice.SupAddress = txtSupplierAddress.Text;
            _invoice.BuyerName = txtBuyerName.Text;
            //_invoice.BuyPhone = txtBuyerNumber.Text;
            _invoice.BuyNatTaxNo = txtBuyerTaxNo.Text;
            _invoice.BuyAddress = txtBuyerAddress.Text;
            _invoice.Posted_to_FBR = rdposttoFBRTrue.Checked;
            _invoice.Address = buyerProvince.SelectedItem?.ToString(); ;
            

            if (gvProduct.IsCurrentCellInEditMode)
                gvProduct.CommitEdit(DataGridViewDataErrorContexts.Commit);

            saleList.Clear();

            // -----------------------------
            // ✅ Populate saleList from DataGridView
            // -----------------------------
            foreach (DataGridViewRow row in gvProduct.Rows)
            {
                if (row.IsNewRow) continue;

                Sales sale = new Sales();
                sale.InvoiceId = _invoice.InvoiceID;
                sale.ProdDescription = Convert.ToString(row.Cells["DescriptionOfGood"].Value);

                if (row.Cells["UOM"] is DataGridViewComboBoxCell uomCell)
                    sale.UOM = Convert.ToString(uomCell.Value ?? "");
                else
                    sale.UOM = Convert.ToString(row.Cells["UOM"].Value ?? "");

                sale.SaleID = Convert.ToString(row.Cells["SaleID"].Value); // important for edit mode

                sale.ProdQuantity = Convert.ToInt32(row.Cells["colQuantity"].Value ?? 0);
                sale.Per_Item_Rate = Convert.ToInt32(row.Cells["Rate_Per_Item"].Value ?? 0);
                sale.STRate = Convert.ToDecimal(row.Cells["rate_SalesTax"].Value ?? 0);
                sale.PriceWithoutST = Convert.ToDecimal(row.Cells["val_ex_salesTax"].Value ?? 0);
                sale.TotalST = Convert.ToDecimal(row.Cells["total_tax_payable"].Value ?? 0);
                sale.PriceWithST = Convert.ToDecimal(row.Cells["val_inc_salesTax"].Value ?? 0);
                sale.FurtherTax = Convert.ToDecimal(row.Cells["FurtherTax"].Value ?? 0);
                sale.ExtraTax = Convert.ToDecimal(row.Cells["ExtraTax"].Value ?? 0);

                saleList.Add(sale);
            }

            bool isEditMode = !string.IsNullOrEmpty(InvoiceId_);

            using (HttpClient client = new HttpClient())
            {
                if (!isEditMode)
                {
                    // -----------------------------
                    // 🟦 ADD MODE
                    // -----------------------------
                    var jsonInvoice = JsonConvert.SerializeObject(_invoice);
                    var contentInvoice = new StringContent(jsonInvoice, Encoding.UTF8, "application/json");
                    HttpResponseMessage responseInvoice = await client.PostAsync("http://localhost:8080/api/Invoice/AddInvoice", contentInvoice);

                    if (!responseInvoice.IsSuccessStatusCode)
                    {
                        MessageBox.Show(await responseInvoice.Content.ReadAsStringAsync());
                        return;
                    }

                    // Insert all rows
                    foreach (var s in saleList)
                    {
                        var jsonSale = JsonConvert.SerializeObject(s);
                        var contentSale = new StringContent(jsonSale, Encoding.UTF8, "application/json");
                        await client.PostAsync("http://localhost:8080/api/Sales/AddSale", contentSale);
                    }

                    MessageBox.Show("Invoice & Sales Added Successfully!");
                    InvoiceIDPlus();
                }
                //else
                //{
                //    // -----------------------------
                //    // 🟩 EDIT MODE
                //    // -----------------------------

                //    // Update Invoice
                //    var jsonInv = JsonConvert.SerializeObject(_invoice);
                //    var contInv = new StringContent(jsonInv, Encoding.UTF8, "application/json");
                //    await client.PutAsync("http://localhost:8080/api/Invoice/UpdateInvoice", contInv);

                //    // Insert or Update Sales
                //    foreach (var s in saleList)
                //    {
                //        var jsonSale = JsonConvert.SerializeObject(s);
                //        var csale = new StringContent(jsonSale, Encoding.UTF8, "application/json");

                //        if (string.IsNullOrWhiteSpace(s.SaleID) || s.SaleID.StartsWith("SL_") && !await SaleExists(s.SaleID))
                //        {
                //            // New row → insert
                //            await client.PostAsync("http://localhost:8080/api/Sales/AddSale", csale);
                //        }
                //        else
                //        { 
                               
                //            // Existing row → update
                //            await client.PutAsync("http://localhost:8080/api/Sales/UpdateSales", csale);
                //        }
                //    }

                //    MessageBox.Show("Invoice & Sales Updated Successfully!");
                //    //InvoiceIDPlus();
                //}

                // Clear grid and refresh
                gvProduct.Rows.Clear();
                Refresh();
            } 
        }

// -----------------------------
// ✅ Helper to check if SaleID exists in DB
// -----------------------------
private async Task<bool> SaleExists(string saleId)
        {
            using (HttpClient client = new HttpClient())
            {
                var resp = await client.GetAsync($"http://localhost:8080/api/Sales/SearchSale?InvoiceID={_invoice.InvoiceID}");
                if (!resp.IsSuccessStatusCode) return false;

                var json = await resp.Content.ReadAsStringAsync();
                var sales = JsonConvert.DeserializeObject<List<Sales>>(json);
                return sales.Any(s => s.SaleID == saleId);
            }
        }

    

        public void PrintInvoice()
        {
            printPreviewDialog.Document = printDocument;
            printPreviewDialog.ShowDialog();
        }
      
        private async void gvManageInvoice_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return; // Header row ignore

            string InvoiceId = gvManageInvoice.Rows[e.RowIndex].Cells["Invoice_ID"].Value.ToString();

            if (!string.IsNullOrEmpty(InvoiceId))
            {
                // Clear previous data
                saleList?.Clear();
                _invoice = null;

                // Fetch Invoice
                string apiUrlInv = "http://localhost:8080/api/Invoice/SearchInvoice?InvoiceID=" + InvoiceId;
                using (HttpClient client = new HttpClient())
                {
                    HttpResponseMessage response = await client.GetAsync(apiUrlInv);
                    if (response.IsSuccessStatusCode)
                    {
                        var InvoicebyID = await response.Content.ReadAsStringAsync();
                        var Invoices = JsonConvert.DeserializeObject<List<Invoice>>(InvoicebyID);
                        _invoice = Invoices.FirstOrDefault();  // Store in class-level variable
                    }
                }

                // Fetch Sales
                string apiUrl = "http://localhost:8080/api/Sales/SearchSale?InvoiceID=" + InvoiceId;
                using (HttpClient client = new HttpClient())
                {
                    HttpResponseMessage response = await client.GetAsync(apiUrl);
                    if (response.IsSuccessStatusCode)
                    {
                        var result = await response.Content.ReadAsStringAsync();
                        var fetchedSales = JsonConvert.DeserializeObject<List<Sales>>(result);

                        // Remove duplicates if any
                        saleList = fetchedSales.GroupBy(s => s.SaleID)  // assuming SaleID is unique key
                                               .Select(g => g.First())
                                               .ToList();
                    }
                }
            }

        }

        public async Task FBR(Invoice Invoice, List<Sales> Sale)
        {
            try
            {
                // 🔹 FBR Sandbox Endpoint (use _sb for testing)
                string apiUrl = "https://gw.fbr.gov.pk/di_data/v1/di/postinvoicedata";

                // 🔹 FBR Access Token (Bearer Token)
                string accessToken = "6a34248e-ab01-3e9b-a8da-c53104c5ec67";

                // 🔹 Prepare Invoice Data
                var fbrInvoice = new
                {
                    invoiceType = "Sale Invoice",
                    invoiceDate = Invoice.InvoiceDate.Value.ToString("yyyy-MM-dd"),
                    sellerNTNCNIC = "A328495",
                    sellerBusinessName = "CHAJJIMAR FEEDS",
                    sellerProvince = "Punjab",
                    sellerAddress = "Village Chajimaar Jand District Attock",
                    buyerNTNCNIC = Invoice.BuyNatTaxNo,
                    buyerBusinessName = Invoice.BuyerName,
                    buyerProvince = Invoice.Address,
                    buyerAddress = Invoice.BuyAddress,
                    buyerRegistrationType = Invoice.RegistrationType,
                    invoiceRefNo = Invoice.InvoiceID,
                    //invoiceRefNo = Invoice.InvoiceID,

                    // 🔸 Items List
                    items = Sale.Select(s => new
                    {
                        hsCode = "2309.1000",
                        productDescription = s.ProdDescription,
                        rate = "10%",
                        uoM = s.UOM,
                        quantity = s.ProdQuantity,
                        totalValues = s.PriceWithoutST,
                        valueSalesExcludingST = s.PriceWithoutST,
                        fixedNotifiedValueOrRetailPrice = 0.00,
                        salesTaxApplicable = s.TotalST,
                        salesTaxWithheldAtSource = 0.00,
                        //extraTax = s.ExtraTax,
                        extraTax = "",
                        furtherTax = s.FurtherTax,
                        sroScheduleNo = "EIGHTH SCHEDULE Table 1",
                        fedPayable = 0.00,
                        discount = 0,
                        saleType = "Goods at Reduced Rate",
                        sroItemSerialNo = "88"
                    }).ToArray()
                };

                // 🔹 Convert Object to JSON
                string jsonBody = JsonConvert.SerializeObject(fbrInvoice, Formatting.Indented);

                using (var client = new HttpClient())
                {
                    client.DefaultRequestHeaders.Accept.Add(
                        new MediaTypeWithQualityHeaderValue("application/json"));

                    client.DefaultRequestHeaders.Authorization =
                        new AuthenticationHeaderValue("Bearer", accessToken);

                    var content = new StringContent(jsonBody, Encoding.UTF8, "application/json");

                    // 🔹 Send POST Request
                    var response = await client.PostAsync(apiUrl, content);
                    string responseContent = await response.Content.ReadAsStringAsync();

                    if (response.IsSuccessStatusCode)
                    {
                        Console.WriteLine("✅ Invoice submitted successfully!");
                        Console.WriteLine(responseContent);

                        string responseBody = response.Content.ReadAsStringAsync().Result;

                        dynamic data = JsonConvert.DeserializeObject(responseBody);

                        string invoiceNumber = data.invoiceNumber;

                        //MessageBox.Show(invoiceNumber);

                        UpdateFBRData(_invoice.InvoiceID, invoiceNumber);
                        Refresh();
                        pnlDetail.Visible = false;
                        pnlDetail.Enabled = false;
                        pnlManageInvoice.Visible = true;
                        pnlManageInvoice.Enabled = true;
                        pnlManageInvoice.BringToFront();

                        GetAllInvoices();  

                        



                    }
                    else
                    {
                        Console.WriteLine("Error: Invoice Not Submitted");
                        Console.WriteLine($"❌ Error: {response.StatusCode}");
                        Console.WriteLine(responseContent);
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("⚠️ Exception occurred while sending invoice to FBR:");
                Console.WriteLine(ex.Message);
            }
        }

        private void btnEditRow_Click(object sender, EventArgs e)
        {
            if (gvProduct.SelectedCells.Count > 0)
            {
                int rowIndex = gvProduct.SelectedCells[0].RowIndex;
                MakeOnlyRowEditable(rowIndex);
            }
            else
            {
                MessageBox.Show("Please select a row to edit.");
            }
        }

       
        private void siticoneAdvancedPanel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private async void btnDeleteInvoice_Click(object sender, EventArgs e)
        {
            if (_invoice == null)
            {
                MessageBox.Show("Please select an invoice first.");
                return;
            }

            // Check if Posted_to_FBR is true
            if (_invoice.Posted_to_FBR == true)
            {
                MessageBox.Show("This invoice is posted to FBR and cannot be deleted.");
                return;
            }

            // Confirm deletion
            var confirm = MessageBox.Show(
                "Are you sure you want to delete this invoice and its sales?",
                "Confirm Delete",
                buttons: MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning
            );

            if (confirm != DialogResult.Yes) return;

            try
            {
                using (HttpClient client = new HttpClient())
                {
                    string apiUrl = "http://localhost:8080/api/Invoice/DeleteInvoice?InvoiceID=" + _invoice.InvoiceID;

                    HttpResponseMessage response = await client.DeleteAsync(apiUrl);

                    if (response.IsSuccessStatusCode)
                    {
                        MessageBox.Show("Invoice and its sales deleted successfully.");

                        // Clear local data
                        saleList.Clear();
                        _invoice = null;

                        // Optionally, refresh DataGridView
                        gvManageInvoice.DataSource = null;
                        // Call your method to reload invoices here
                        // Clear existing rows from grid
                        gvManageInvoice.Rows.Clear(); // <-- Important

                        await GetAllInvoices();
                    }
                    else
                    {
                        var msg = await response.Content.ReadAsStringAsync();
                        MessageBox.Show("Delete failed: " + msg);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }
        private void btnPrint_Click(object sender, EventArgs e)
        {
           
            // Ensure a row is selected
            if (_invoice == null || saleList == null || saleList.Count == 0)
            {
                MessageBox.Show("Please select a row first.");
                return;
            }

            // Call your existing PrintInvoice function
            PrintInvoice();
        }
        string InvoiceId_;
        private async void btnEditInvoice_Click(object sender, EventArgs e)
        {
            
            // Ensure a row is selected
            if (gvManageInvoice.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select an invoice to edit.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Check if Posted_to_FBR is true
            if (_invoice.Posted_to_FBR == true)
            {
                MessageBox.Show("This invoice is posted to FBR and cannot be Edited.");
                return;
            }
            // Get InvoiceID from selected row
            string InvoiceId = gvManageInvoice.SelectedRows[0].Cells["Invoice_ID"].Value.ToString();

            if (string.IsNullOrEmpty(InvoiceId))
            {
                MessageBox.Show("Invalid invoice selection.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            try
            {
                // ✅ Fetch Invoice details
                string apiUrlInv = "http://localhost:8080/api/Invoice/SearchInvoice?InvoiceID=" + InvoiceId;
                using (HttpClient client = new HttpClient())
                {
                    HttpResponseMessage response = await client.GetAsync(apiUrlInv);
                    if (response.IsSuccessStatusCode)
                    {
                        var InvoicebyID = await response.Content.ReadAsStringAsync();
                        var Invoices = JsonConvert.DeserializeObject<List<Invoice>>(InvoicebyID);
                        _invoice = Invoices.FirstOrDefault();
                    }
                }

                // ✅ Fetch Sales for that invoice
                string apiUrlSales = "http://localhost:8080/api/Sales/SearchSale?InvoiceID=" + InvoiceId;
                using (HttpClient client = new HttpClient())
                {
                    HttpResponseMessage response = await client.GetAsync(apiUrlSales);
                    if (response.IsSuccessStatusCode)
                    {
                        var result = await response.Content.ReadAsStringAsync();
                        saleList = JsonConvert.DeserializeObject<List<Sales>>(result);
                    }
                }

                // ✅ Fill TextBoxes from _invoice
                if (_invoice != null)
                {
                    InvoiceId_ = _invoice.InvoiceID;
                    lblInvoiceId.Text = InvoiceId_;
                    txtBuyerName.Text = _invoice.BuyerName;
                    //txtBuyerNumber.Text = _invoice.BuyPhone;
                    txtBuyerTaxNo.Text = _invoice.BuyNatTaxNo;
                    buyerProvince.SelectedItem = _invoice.Address;
                    txtBuyerAddress.Text = _invoice.BuyAddress;
                    lblDate.Text = Convert.ToString(DateTime.Now);
                    siticoneDateTimePicker1.Date = _invoice.InvoiceDate;
                    buyerProvince.Text = _invoice.Address;
                    if (!string.IsNullOrEmpty(_invoice.RegistrationType))
                    {
                        ddPaymentMethod.SelectedItem = _invoice.RegistrationType;
                    }


                    // Radio buttons for Posted_to_FBR
                    if (_invoice.Posted_to_FBR == true)
                        rdposttoFBRTrue.Checked = true;
                    else
                        rdposttoFBRFalse.Checked = true;
                }

                // ✅ Fill DataGridView with saleList
                gvProduct.Rows.Clear();
                if (saleList != null)
                {
                    foreach (var sale in saleList)
                    {
                        gvProduct.Rows.Add(
                            sale.SaleID,
                            sale.ProdQuantity,
                            sale.Per_Item_Rate,
                            sale.ProdDescription,
                            sale.UOM,
                            sale.PriceWithoutST,
                            Convert.ToInt32(sale.STRate),
                            sale.TotalST,
                            sale.PriceWithST,
                            sale.FurtherTax,
                            sale.ExtraTax
                        );
                    }
                }

                // ✅ Show Detail Panel (bring it to front)
                pnlManageInvoice.Visible = false;
                pnlManageInvoice.SendToBack();
                pnlDetail.BringToFront();
                pnlDetail.Visible = true;
                btnPosttoFBR.Visible = true;


            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading invoice: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void MainForm_FormClosing(object sender, FormClosingEventArgs e)
        {

            DialogResult result = MessageBox.Show(
                    "Are you sure you want to exit?",
                    "Confirm Exit",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question
                );

            if (result == DialogResult.No)
            {
                e.Cancel = true;
                return;
            }

            // Agar printDocument ka disposal chahiye
            printDocument?.Dispose();

            // Background task stop karna ho to flag
            isClosing = true;

        }

        private async void txtSearchInvoice_TextContentChanged(object sender, EventArgs e)
        {
            string searchTerm = txtSearchInvoice.Text;

            if (string.IsNullOrEmpty(searchTerm)) return; // ignore empty

            string apiUrl = $"http://localhost:8080/api/Invoice/SearchInvoice?InvoiceID={searchTerm}";

            using (HttpClient client = new HttpClient())
            {
                HttpResponseMessage response = await client.GetAsync(apiUrl);
                if (response.IsSuccessStatusCode)
                {
                    var result = await response.Content.ReadAsStringAsync();
                    var invoices = JsonConvert.DeserializeObject<List<Invoice>>(result);

                    gvManageInvoice.Rows.Clear();
                    foreach (var dt in invoices)
                    {
                        int rowIndex = gvManageInvoice.Rows.Add();
                        DataGridViewRow row = gvManageInvoice.Rows[rowIndex];
                        row.Cells["Invoice_ID"].Value = dt.InvoiceID;
                        row.Cells["Buyer_Name"].Value = dt.BuyerName;
                        row.Cells["Invoice_Date"].Value = dt.InvoiceDate;
                        row.Cells["Posted_FBR"].Value = dt.Posted_to_FBR;
                    }
                }
            }
        }

        private void btnPosttoFBR_Click(object sender, EventArgs e)
        {
            FBR(_invoice, saleList);


        }

        private async void UpdateInvoiceBtn_Click(object sender, EventArgs e)
        {
            
            
            // Reset previous error states
            lblDate.ForeColor = Color.Black;
            // ... baki validations ...

            // Assign invoice fields
            _invoice.RegistrationType = ddPaymentMethod.SelectedItem?.ToString();
            _invoice.InvoiceID = lblInvoiceId.Text;
            _invoice.InvoiceDate = siticoneDateTimePicker1.GetDate();
            _invoice.SupplierName = txtSupplierName.Text;
            _invoice.SupPhone = txtSuppierNumber.Text;
            _invoice.SupNatTaxNo = txtSupplierTaxNo.Text;
            _invoice.SupAddress = txtSupplierAddress.Text;
            _invoice.BuyerName = txtBuyerName.Text;
            //_invoice.BuyPhone = txtBuyerNumber.Text;
            _invoice.BuyNatTaxNo = txtBuyerTaxNo.Text;
            _invoice.BuyAddress = txtBuyerAddress.Text;
            _invoice.Posted_to_FBR = rdposttoFBRTrue.Checked;
            _invoice.Address = buyerProvince.SelectedItem?.ToString(); ;


            if (gvProduct.IsCurrentCellInEditMode)
                gvProduct.CommitEdit(DataGridViewDataErrorContexts.Commit);

            saleList.Clear();

            // -----------------------------
            // ✅ Populate saleList from DataGridView
            // -----------------------------
            foreach (DataGridViewRow row in gvProduct.Rows)
            {
                if (row.IsNewRow) continue;

                Sales sale = new Sales();
                sale.InvoiceId = _invoice.InvoiceID;
                sale.ProdDescription = Convert.ToString(row.Cells["DescriptionOfGood"].Value);

                if (row.Cells["UOM"] is DataGridViewComboBoxCell uomCell)
                    sale.UOM = Convert.ToString(uomCell.Value ?? "");
                else
                    sale.UOM = Convert.ToString(row.Cells["UOM"].Value ?? "");

                sale.SaleID = Convert.ToString(row.Cells["SaleID"].Value); // important for edit mode

                sale.ProdQuantity = Convert.ToInt32(row.Cells["colQuantity"].Value ?? 0);
                sale.Per_Item_Rate = Convert.ToInt32(row.Cells["Rate_Per_Item"].Value ?? 0);
                sale.STRate = Convert.ToDecimal(row.Cells["rate_SalesTax"].Value ?? 0);
                sale.PriceWithoutST = Convert.ToDecimal(row.Cells["val_ex_salesTax"].Value ?? 0);
                sale.TotalST = Convert.ToDecimal(row.Cells["total_tax_payable"].Value ?? 0);
                sale.PriceWithST = Convert.ToDecimal(row.Cells["val_inc_salesTax"].Value ?? 0);
                sale.FurtherTax = Convert.ToDecimal(row.Cells["FurtherTax"].Value ?? 0);
                sale.ExtraTax = Convert.ToDecimal(row.Cells["ExtraTax"].Value ?? 0);

                saleList.Add(sale);
            }

            bool isEditMode = !string.IsNullOrEmpty(InvoiceId_);

            using (HttpClient client = new HttpClient())
            {


                // -----------------------------
                // 🟩 EDIT MODE
                // -----------------------------

                // Update Invoice
                var jsonInv = JsonConvert.SerializeObject(_invoice);
                var contInv = new StringContent(jsonInv, Encoding.UTF8, "application/json");
                await client.PutAsync("http://localhost:8080/api/Invoice/UpdateInvoice", contInv);

                // Insert or Update Sales
                foreach (var s in saleList)
                {
                    var jsonSale = JsonConvert.SerializeObject(s);
                    var csale = new StringContent(jsonSale, Encoding.UTF8, "application/json");

                    if (string.IsNullOrWhiteSpace(s.SaleID) || s.SaleID.StartsWith("SL_") && !await SaleExists(s.SaleID))
                    {
                        // New row → insert
                        await client.PostAsync("http://localhost:8080/api/Sales/AddSale", csale);
                    }
                    else
                    {

                        // Existing row → update
                        await client.PutAsync("http://localhost:8080/api/Sales/UpdateSales", csale);
                    }
                }

                MessageBox.Show("Invoice & Sales Updated Successfully!");
                //InvoiceIDPlus();
            

            // Clear grid and refresh
            gvProduct.Rows.Clear();
                Refresh();
            }
        }

        public void Refresh()
        {
            //ddPaymentMethod.SelectedIndex = -1;

            //lblDate.Text = "";   

            txtSupplierName.Clear();
            txtSuppierNumber.Clear();
            txtSupplierTaxNo.Clear();
            txtSupplierAddress.Clear();
            txtBuyerName.Clear();
            buyerProvince.SelectedIndex = -1;
            //txtBuyerNumber.Clear();
            txtBuyerTaxNo.Clear();
            txtBuyerAddress.Clear();
            gvProduct.Rows.Clear();
           // _invoice.InvoiceID = "";
            lblInvoiceId.Text = "";
            invoiceRk2 ="";
            string InvoiceInc = "CF-"+ invoiceRk1.ToString("D4"); ;
            invoiceRk2=InvoiceInc;
            lblInvoiceId.Text=invoiceRk2;

            lblDate.Text = DateTime.Now.ToString("yyyy-MM-dd");
            siticoneDateTimePicker1.Date = DateTime.Now;

            ddPaymentMethod.SelectedIndex = 1;

            //lblDate.Text = DateTime.Now.ToString();
        }
    
    }
}
