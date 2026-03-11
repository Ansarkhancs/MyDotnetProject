using BAL.Interfaces;
using DAL.Enities;
using iTextSharp.text.pdf;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using MRPharma.Models;
using iTextSharp.text;
using Humanizer;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace MRPharma.Controllers
{
    public class SalesController : Controller
    {
        private readonly ISales _saleService;
        private readonly ICustomer _customerService;
        private readonly IProduct _productService;
        private readonly IWebHostEnvironment _webHostEnvironment;
        private readonly IProductQuantity _quantityService;
        private readonly ICustomerKata _customerKata;
		private readonly IDeletedRecord _deletedRecord;
		private readonly ISalesReport _salesReport;
		private readonly IVendor _vendor;

		public SalesController(ISales saleService, ICustomer customerService, IProduct productService, IWebHostEnvironment webHostEnvironment, IProductQuantity quantityService, ICustomerKata customerKata,IDeletedRecord deletedRecord,ISalesReport salesReport,IVendor vendor)
        {
            _customerService = customerService;
            _saleService = saleService;
            _productService = productService;
            _webHostEnvironment = webHostEnvironment;
            _quantityService = quantityService;
            _customerKata = customerKata;
			_deletedRecord = deletedRecord;
			_salesReport = salesReport;
			_vendor = vendor;
		}

        [HttpGet]
        public IActionResult AllSalesList()
        {
            try
            {
                var saleListModel = new List<SalesMainModel>();
                var allsales = _saleService.GetAllSales();            //_saleService represent Isale interface and GetAllSales is a method in it.
                if (allsales != null)
                {
                    foreach (var sale in allsales)
                    {
                        //This line retrieves the name of the customer (or vendor) associated with a specific CustomerId from a sale object. 
                        var vendorName = _customerService.GetCustomerById(sale.CustomerId)?.Name;   //_customerService represent ICustomer Interface.
                        var model = new SalesMainModel()
                        {
                            SaleNO = sale.SaleNO,
                            SaleDate = sale.SaleDate,
                            CustomerName = vendorName,
                            Id = sale.Id,
                            Note = sale.Note,
                            TotalSalePrice = sale.TotalSalePrice,
                            SalesDetails = sale.SalesDetails,
                        };
                        saleListModel.Add(model);
                    }
                }
                return View(saleListModel);
            }
            catch (Exception)
            {
                throw;
            }
        }

        public ActionResult Create()
        {
            SalesMainModel model = new SalesMainModel(); // create new object for SalesMainModel class.                    
            model.SalesDetails.Add(new SalesDetail() { Id = Guid.NewGuid() });
            

            // It gets all the products from the database, creates a dropdown list (SelectList) of those products
            // with their name and ID, and sends it to the view using ViewBag.

            var products = _productService.GetAllProduct();

            // ViewBag is a dynamic object used to pass data from the controller to the view.
            //SelectListItem is a class used in ASP.NET MVC to represent an item in a dropdown list (or a list box).
            ViewBag.Product = products.Select(product => new SelectListItem
            {
                Value = product.Id.ToString(),
                Text = product.Name
            }).ToList();

            var customers = _customerService.GetAllCustomer();
            ViewBag.Customer = customers.Select(customer => new SelectListItem
            {
                Value = customer.Id.ToString(),
                Text = customer.Name
            }).ToList();

            model.SaleNO = _saleService.GetNewSaleNUmber();

            return View(model);
        }

		[HttpPost]
		public async Task<ActionResult> Create(SalesMainModel saleModel, CustomerKataModel Kata)
		{

			if (saleModel.Id == Guid.Empty)
			{
				saleModel.Id = Guid.NewGuid();  // Set a new Id if it's not set already
			}


			try
			{

				foreach (var detail in saleModel.SalesDetails)
				{
					var availableQuantity = await _quantityService.GetAvailableQuantity(detail.ProductId);
					if (availableQuantity < int.Parse(detail.Quantity))
					{
						TempData["ErrorMessage"] = "Not enough quantity available for sale.";
						return RedirectToAction("Create");
					}
				}

                

				var customerkata = new CustomerKata
                {
                    Id = Guid.NewGuid(),
                    CustomerId = saleModel.CustomerId,
                    OrderDate = DateTime.Now,
                    OrderAmount = Kata.OrderAmount,
					TotalSalePrice=decimal.Parse(saleModel.TotalSalePrice), 
					RemaningAmount = Kata.RemaningAmount,
					

                    
				};
                _customerKata.AddCustomerKata(customerkata);

                var saleEntity = new SalesMain    // passing data from model to entity. SalesMain is entity. salemodel represent Model.
				{
                    Id=saleModel.Id,
					SaleNO = saleModel.SaleNO,
					CustomerId = saleModel.CustomerId,
					SaleDate = saleModel.SaleDate,
					TotalSalePrice = saleModel.TotalSalePrice,
					Note = saleModel.Note,
                  
            
				};

				foreach (var detail in saleModel.SalesDetails)
				{
					await _quantityService.UpdateInventoryOnSale(detail.ProductId, int.Parse(detail.Quantity));
				}
				_saleService.AddSale(saleEntity);

				var customer = _customerService.GetCustomerById(saleModel.CustomerId);
				var customerName = customer != null ? customer.Name : "Unknown Customer";

				var records = new SalesReport
                {
                    Date = DateTime.Now,
                    Vender = customerName,
                    Note = saleModel.SaleNO,
                    Price = (int)Math.Floor(decimal.Parse(saleModel.TotalSalePrice))

                };
                _salesReport.AddSales(records);
                TempData["SuccessMessage"] = "Sale has been added successfully!";
                return RedirectToAction("AllSalesList");

				
			}
			catch (Exception)
			{
				throw;
			}
		}



		[HttpGet]
        public IActionResult Edit(Guid id)
        {
            try
            {
                var saleById = _saleService.GetSaleById(id);
                if (saleById == null)
                {
                    return NotFound();
                }


                var model = new SalesMainModel
                {
                    Id = saleById.Id,
                    SaleNO = saleById.SaleNO,
                    SaleDate = saleById.SaleDate,
                    CustomerId = saleById.CustomerId,
                    Note = saleById.Note,
                    TotalSalePrice = saleById.TotalSalePrice,
                    SalesDetails = saleById.SalesDetails,
                    Products = (List<Product>)_productService.GetAllProduct(),
                };

                var products = _productService.GetAllProduct();
                ViewBag.Product = products.Select(product => new SelectListItem
                {
                    Value = product.Id.ToString(),
                    Text = product.Name
                }).ToList();

                var customers = _customerService.GetAllCustomer();
                ViewBag.Vendor = customers.Select(customer => new SelectListItem
                {
                    Value = customer.Id.ToString(),
                    Text = customer.Name
                }).ToList();

                return View(model);
            }
            catch (Exception)
            {
                throw;
            }
        }


        [HttpPost]
        public IActionResult Edit(SalesMainModel saleModel)
        {
            try
            {
                var saleEntity = new SalesMain
                {
                    Id = saleModel.Id,
                    SaleNO = saleModel.SaleNO,
                    CustomerId = saleModel.CustomerId,
                    SaleDate = saleModel.SaleDate,
                    TotalSalePrice = saleModel.TotalSalePrice,
                    Note = saleModel.Note,
                    SalesDetails = saleModel.SalesDetails
                };

                _saleService.UpdateSale(saleEntity);

                return RedirectToAction("AllSalesList");
            }
            catch (Exception)
            {
                throw;
            }
        }

        [HttpGet]
        public async Task<IActionResult> Delete(Guid id)
        {
            var sale=_saleService.GetSaleById(id);
            if (sale == null)
            {
                return NotFound();
            }

            var deletedRecords = new DeletedRecord
            {
                ModuleType="Sales",
                ModuleId=sale.Id,
                DeletedAt=DateTime.Now,
                DeletedBy=User.Identity.Name,
            };
            _deletedRecord.AddDeletedRecord(deletedRecords);
            _saleService.DeleteSale(id);
            return RedirectToAction(nameof(AllSalesList));
        }

        public IActionResult Details(Guid id)
        {
            var sales = _saleService.GetSaleById(id);
            if (sales == null)
            {
                return NotFound();
            }

            var model = new SalesMainModel
            {
                Id = sales.Id,
                SaleNO = sales.SaleNO,
                SaleDate = sales.SaleDate,
                CustomerId = sales.CustomerId,
                Note = sales.Note,
                TotalSalePrice = sales.TotalSalePrice,
                SalesDetails = sales.SalesDetails
            };


            model.Products = _productService.GetAllProduct().ToList();

            return View(model);
        }

        public IActionResult GeneratePdf(Guid id, SalesMainModel sales)
        {

            if (sales == null)
            {
                return NotFound();
            }

            sales.Products = _productService.GetAllProduct().ToList();

            var customerName = _customerService.GetCustomerById(sales.CustomerId)?.Name;
            if (customerName == null)
            {

                customerName = "Customer Not Found";
            }
            
            byte[] pdfBytes = GeneratePdfInvoice(sales);                //Declares a byte array to store the generated PDF.


            return File(pdfBytes, "application/pdf", "Invoice.pdf");
        }


        private byte[] GeneratePdfInvoice(SalesMainModel sales)          //The method returns a byte array, which will contain the PDF file in binary format.
        {
            using (MemoryStream ms = new MemoryStream())                 //A MemoryStream is created to store the PDF in memory. This avoids writing the file to disk
            {
                Document document = new Document();                      // Creates a new empty PDF document.
                PdfWriter writer = PdfWriter.GetInstance(document, ms);  //Links the document to the memory stream — this writer will output the PDF data to ms.
                writer.PageEvent = new PdfFooter();                      //Hooks a footer (defined below) to appear on each page.
                document.Open();                                         //Starts writing content to the document.

                PdfPTable headerTable = new PdfPTable(2);    //A table with columns for layout, 2-column table (for logo + sale number).
                headerTable.WidthPercentage = 100;           //Table spans the full width of the page.

                PdfPCell imageCell = new PdfPCell();         //PdfPCell imageCell = new PdfPCell();: Creates a table cell.
                string imagePath = Path.Combine(_webHostEnvironment.WebRootPath, "img", "icons", "icon-48x48.png"); //Path.Combine(...): Combines parts of the path to get the full image path.
                Image logo = Image.GetInstance(imagePath);   //Image.GetInstance(...): Loads the image into the PDF.
                logo.ScaleToFit(100f, 100f);                 //ScaleToFit(...): Resizes the image to max 100x100.
                imageCell.AddElement(logo);                  //AddElement(logo): Adds image to the cell.
                imageCell.Border = PdfPCell.NO_BORDER;       //NO_BORDER: No border around the cell.
                imageCell.HorizontalAlignment = Element.ALIGN_RIGHT;  //ALIGN_RIGHT: Aligns image to the right inside the cell.
                imageCell.PaddingBottom = 15f;                        //PaddingBottom: Adds spacing below the image.
                headerTable.AddCell(imageCell);                       //AddCell(...): Adds the image cell to the header table.

                //About the below code........

                //Create an empty cell.
                //Create styled text (sale number).
                //Put the text into the cell.
                //Style the cell (no border, right align, padding).
                //Put the cell into a table.
                //Add the table to the PDF.

                PdfPCell saleNoCell = new PdfPCell();              //PdfPCell: This creates a cell to place inside a table (PdfPTable),  new PdfPCell(): We’re creating an empty cell for now — we will add content to it next.
                Phrase saleNoPhrase = new Phrase("Sale No: #" + sales.SaleNO, FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 12, BaseColor.BLACK));   //Phrase: Creates a line of text, "Sale No: #" + sales.SaleNO: Joins the label with the actual sale number, like: "Sale No: #12345", FontFactory.GetFont(...): Defines how the text will look.
                saleNoCell.AddElement(saleNoPhrase);       //Takes the text we created (saleNoPhrase) and puts it into the empty cell (saleNoCell).
                saleNoCell.Border = PdfPCell.NO_BORDER;    // NO_BORDER: No border around the cell.
                saleNoCell.HorizontalAlignment = Element.ALIGN_RIGHT; //Aligns the text inside the cell to the right side.
                saleNoCell.PaddingLeft = 150f;   //Adds 150 points of empty space from the left side of the cell.This pushes the content even more to the right.
                headerTable.AddCell(saleNoCell);  //Takes this customized cell (with sale number inside) and adds it to a table (headerTable).
                document.Add(headerTable);        //Takes the whole table (headerTable), which now includes this sale number cell, and adds it to the PDF document.




                Paragraph customerNameParagraph = new Paragraph();  //Creates a paragraph container — a space where you can add lines of text.  Think of it like a blank line in Word where you’ll write something like: “Customer Name: John Doe”.
                customerNameParagraph.Alignment = Element.ALIGN_LEFT;  //Tells the paragraph to align all text to the left side.
                customerNameParagraph.Add(new Phrase("Customer Name: ", FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 12, BaseColor.BLACK)));  //Adds a label inside the paragraph: "Customer Name: ",  It's like writing a bold label before the customer's actual name.
                customerNameParagraph.Add(new Phrase(GetCustomerName(sales.CustomerId), FontFactory.GetFont(FontFactory.HELVETICA, 12, BaseColor.BLACK)));  //Adds the actual customer name right after the label,  Calls a function to get the name based on the customer ID.
                document.Add(customerNameParagraph);     //Adds this paragraph (with the label + name) to the PDF document.




                Paragraph phoneNoParagraph = new Paragraph();
                phoneNoParagraph.Alignment = Element.ALIGN_LEFT;
                phoneNoParagraph.Add(new Phrase("Phone No: ", FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 12, BaseColor.BLACK)));
                phoneNoParagraph.Add(new Phrase(GetCustomerPhoneNo(sales.CustomerId), FontFactory.GetFont(FontFactory.HELVETICA, 12, BaseColor.BLACK)));
                document.Add(phoneNoParagraph);




                Paragraph addressParagraph = new Paragraph();
                addressParagraph.Alignment = Element.ALIGN_LEFT;
                addressParagraph.Add(new Phrase("Address: ", FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 12, BaseColor.BLACK)));
                addressParagraph.Add(new Phrase(GetCustomerAdress(sales.CustomerId), FontFactory.GetFont(FontFactory.HELVETICA, 12, BaseColor.BLACK)));
                document.Add(addressParagraph);




                Paragraph dateParagraph = new Paragraph();
                dateParagraph.Alignment = Element.ALIGN_LEFT;
                dateParagraph.Add(new Phrase("Date: ", FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 12, BaseColor.BLACK)));
                dateParagraph.Add(new Phrase(sales.SaleDate.ToShortDateString(), FontFactory.GetFont(FontFactory.HELVETICA, 12, BaseColor.BLACK)));
                document.Add(dateParagraph);


                Chunk space = new Chunk("\n");
                document.Add(space);




                PdfPTable table = new PdfPTable(5);  //Creates a table with 5 columns
                table.WidthPercentage = 100f;        //Makes the table take up 100% of the page width
                float[] columnWidths = { 20f, 30f, 15f, 15f, 15f };  //Creates an array that defines the width of each column in the table.
                table.SetWidths(columnWidths);  //Applies the custom widths you defined above to the table.
                Font boldFont = FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 12, BaseColor.WHITE); //Creates a bold, white-colored font of size 12.This font will be used for the table headers.

                PdfPCell cell1 = new PdfPCell(new Phrase("Product", boldFont));  //Creates a new table cell (cell1) and puts the text "Product" inside it.
                cell1.BackgroundColor = BaseColor.DARK_GRAY;   //Sets the background color of the "Product" cell to dark gray.
                table.AddCell(cell1);                          //Adds the "Product" cell into the table as the first header cell.

                PdfPCell cell2 = new PdfPCell(new Phrase("Description", boldFont));
                cell2.BackgroundColor = BaseColor.DARK_GRAY;
                table.AddCell(cell2);

                PdfPCell cell3 = new PdfPCell(new Phrase("Quantity", boldFont));
                cell3.BackgroundColor = BaseColor.DARK_GRAY;
                table.AddCell(cell3);

                PdfPCell cell4 = new PdfPCell(new Phrase("Sale Price", boldFont));
                cell4.BackgroundColor = BaseColor.DARK_GRAY;
                table.AddCell(cell4);

                PdfPCell cell5 = new PdfPCell(new Phrase("Amount", boldFont));
                cell5.BackgroundColor = BaseColor.DARK_GRAY;
                table.AddCell(cell5);



                foreach (var detail in sales.SalesDetails)
                {
                    table.AddCell(sales.ProductName(detail.ProductId));
                    table.AddCell(sales.ProductDescription(detail.ProductId));
                    table.AddCell(detail.Quantity.ToString());
                    table.AddCell(detail.SalePrice.ToString());
                    table.AddCell(detail.TotalPrice.ToString());
                }
                document.Add(table);

                //This inserts a blank line in the PDF — giving some breathing room between different parts, like between two tables or sections.
                Chunk spaceBetweenTables = new Chunk("\n");  //Creates a small piece of text called a Chunk, which is the smallest element in iTextSharp for adding text, The "\n" part is a newline character — it means “go to the next line.” , Basically, this creates an empty line or blank space to separate two sections in the PDF.
                document.Add(spaceBetweenTables);         //Adds that newline chunk to the PDF document.




                PdfPTable totalSalePriceTable = new PdfPTable(2);
                totalSalePriceTable.WidthPercentage = 100;
                totalSalePriceTable.HorizontalAlignment = Element.ALIGN_RIGHT; 
                totalSalePriceTable.SetWidths(new float[] { 40f, 7f });  // The new float[] { 40f, 7f } is an array that sets the widths of the two columns in the table, The first column will take 40% of the table’s total width , The second column will take 7% of the table’s total width.


                PdfPCell totalSalePriceLabelCell = new PdfPCell(new Phrase("Sub Total:", FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 12, BaseColor.BLACK)));
                totalSalePriceLabelCell.Border = PdfPCell.NO_BORDER;
                totalSalePriceLabelCell.HorizontalAlignment = Element.ALIGN_RIGHT;
                totalSalePriceTable.AddCell(totalSalePriceLabelCell);


                PdfPCell totalSalePriceValueCell = new PdfPCell(new Phrase(sales.TotalSalePrice.ToString()));
                totalSalePriceValueCell.Border = PdfPCell.NO_BORDER;
                totalSalePriceValueCell.HorizontalAlignment = Element.ALIGN_RIGHT;
                totalSalePriceTable.AddCell(totalSalePriceValueCell);

                document.Add(totalSalePriceTable);




                PdfPTable noteTable = new PdfPTable(2);
                noteTable.WidthPercentage = 65;
                noteTable.HorizontalAlignment = Element.ALIGN_LEFT;


                PdfPCell noteLabelCell = new PdfPCell(new Phrase("Note:", FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 12, BaseColor.BLACK)));
                noteLabelCell.Border = PdfPCell.NO_BORDER;
                noteLabelCell.HorizontalAlignment = Element.ALIGN_LEFT;
                noteTable.AddCell(noteLabelCell);


                PdfPCell noteValueCell = new PdfPCell(new Phrase(sales.Note ?? "N/A", FontFactory.GetFont(FontFactory.HELVETICA, 12, BaseColor.BLACK)));
                noteValueCell.Border = PdfPCell.NO_BORDER;
                noteValueCell.HorizontalAlignment = Element.ALIGN_LEFT;
                noteValueCell.PaddingLeft = -135;
                noteTable.AddCell(noteValueCell);

                
                document.Add(noteTable);


                //PdfPTable signatureTable = new PdfPTable(1);
                //signatureTable.WidthPercentage = 100;
                //signatureTable.HorizontalAlignment = Element.ALIGN_RIGHT; 

                
                //PdfPCell signatureCell = new PdfPCell(new Phrase("Signature", FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 12, BaseColor.BLACK)));
                //signatureCell.Border = PdfPCell.NO_BORDER;
                //signatureCell.HorizontalAlignment = Element.ALIGN_RIGHT;
                //signatureCell.PaddingTop = 410;
                //signatureCell.PaddingRight = 40;
                //signatureTable.AddCell(signatureCell);

               
                //document.Add(signatureTable);


                document.Close();
                return ms.ToArray();
            }
        }


        private string GetCustomerName(Guid customerId)
        {
            var customer = _customerService.GetCustomerById(customerId);
            return customer != null ? customer.Name : "Customer Not Found";
        }



        private string GetCustomerPhoneNo(Guid customerId)
        {
            var customer = _customerService.GetCustomerById(customerId);
            return customer != null ? customer.PhoneNo : "Customer Phone No. Not Found";
        }



        private string GetCustomerAdress(Guid customerId)
        {
            var customer = _customerService.GetCustomerById(customerId);
            return customer != null ? customer.Address : "Customer Phone No. Not Found";
        }


        //This below class PdfFooter defines a footer that will appear on each page of the PDF. It adds a centered
        //message at the bottom of the page, which includes "All Rights Reserved by @ 2024 MRPharma".
        //The footer is positioned slightly above the very bottom of the page using a table to help with alignment.

        private class PdfFooter : PdfPageEventHelper //PdfPageEventHelper, which is a special helper class in iTextSharp that allows you to add custom events to a PDF. In this case, it's for adding a footer to each page.
        {
            public override void OnEndPage(PdfWriter writer, Document document) //This is an override of the OnEndPage method from the PdfPageEventHelper class, OnEndPage is a method that gets called when each page finishes (i.e., when the content of a page is complete and the PDF page is about to be finalized).writer: The PdfWriter object that is responsible for writing content to the PDF file.document: The Document object which holds the content of the PDF.This method is used to add the footer to each page when it finishes rendering.
            {
                base.OnEndPage(writer, document);  //This calls the OnEndPage method of the base class (PdfPageEventHelper), which ensures any default actions are performed before adding custom content (in this case, the footer).

                Font footerFont = FontFactory.GetFont(FontFactory.HELVETICA, 10, BaseColor.BLACK);

                Paragraph footer = new Paragraph(); // You are essentially setting up a space where you'll add text (the footer message).

                footer.Add(new Chunk("All Rights Reserved by @ ", footerFont)); //This line adds text ("All Rights Reserved by @ ") to the footer paragraph.

                Font boldFont = FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 10, BaseColor.BLACK);  //The boldFont is created using Helvetica Bold with the same size and color.

                footer.Add(new Chunk("2024 MRPharma", boldFont));  //The text "2024 MRPharma" is then added to the footer paragraph using the bold font.

                footer.Alignment = Element.ALIGN_CENTER;  //This sets the alignment of the footer paragraph to be centered.

                PdfPTable footerTable = new PdfPTable(1);  //create new table

                footerTable.TotalWidth = document.PageSize.Width;  //This sets the total width of the footerTable to match the full width of the page.

                //A new cell is created to hold the footer paragraph inside the table (footerTable).

                PdfPCell cell = new PdfPCell(footer);

                cell.Border = PdfPCell.NO_BORDER;
                cell.HorizontalAlignment = Element.ALIGN_CENTER;

                footerTable.AddCell(cell);

                float footerPosition = document.Bottom - 8;  //document.Bottom gives the bottom position of the page, and subtracting 8 gives a small offset from the bottom.

                //This places the footer on the page at the calculated position near the bottom of the page.
                footerTable.WriteSelectedRows(0, -1, 0, footerPosition, writer.DirectContent); //This writes the footerTable to the PDF at the specified position, 0, -1 means it writes all rows in the table, 0 is the x-coordinate (horizontal position) where the table will start (in this case, it starts at the leftmost side), footerPosition is the y-coordinate (vertical position) where the footer will be placed.writer.DirectContent tells iTextSharp to write directly to the content stream of the PDF (which is where the actual content goes).
            }
        }


    }
}