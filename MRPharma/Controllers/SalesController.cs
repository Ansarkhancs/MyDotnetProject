using BAL.Interfaces;
using DAL.Enities;
using iTextSharp.text.pdf;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using MRPharma.Models;
using iTextSharp.text;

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
            SalesMainModel model = new SalesMainModel();                         
            model.SalesDetails.Add(new SalesDetail() { Id = Guid.NewGuid() });

            var products = _productService.GetAllProduct();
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
            



            byte[] pdfBytes = GeneratePdfInvoice(sales);


            return File(pdfBytes, "application/pdf", "Invoice.pdf");
        }


        private byte[] GeneratePdfInvoice(SalesMainModel sales)
        {
            using (MemoryStream ms = new MemoryStream())
            {
                Document document = new Document();
                PdfWriter writer = PdfWriter.GetInstance(document, ms);
                writer.PageEvent = new PdfFooter();
                document.Open();
                PdfPTable headerTable = new PdfPTable(2);
                headerTable.WidthPercentage = 100;

                

                PdfPCell imageCell = new PdfPCell();
                string imagePath = Path.Combine(_webHostEnvironment.WebRootPath, "img", "icons", "icon-48x48.png");
                Image logo = Image.GetInstance(imagePath);
                logo.ScaleToFit(100f, 100f); 
                imageCell.AddElement(logo);
                imageCell.Border = PdfPCell.NO_BORDER;
                imageCell.HorizontalAlignment = Element.ALIGN_RIGHT; 
                imageCell.PaddingBottom = 15f;
                headerTable.AddCell(imageCell);

                


                PdfPCell saleNoCell = new PdfPCell();
                Phrase saleNoPhrase = new Phrase("Sale No: #" + sales.SaleNO, FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 12, BaseColor.BLACK));
                saleNoCell.AddElement(saleNoPhrase);
                saleNoCell.Border = PdfPCell.NO_BORDER;
                saleNoCell.HorizontalAlignment = Element.ALIGN_RIGHT;
                saleNoCell.PaddingLeft = 150f;
                headerTable.AddCell(saleNoCell);
                document.Add(headerTable);




                Paragraph customerNameParagraph = new Paragraph();
                customerNameParagraph.Alignment = Element.ALIGN_LEFT;
                customerNameParagraph.Add(new Phrase("Customer Name: ", FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 12, BaseColor.BLACK)));
                customerNameParagraph.Add(new Phrase(GetCustomerName(sales.CustomerId), FontFactory.GetFont(FontFactory.HELVETICA, 12, BaseColor.BLACK)));
                document.Add(customerNameParagraph);


                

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




                PdfPTable table = new PdfPTable(5);
                table.WidthPercentage = 100f;
                float[] columnWidths = { 20f, 30f, 15f, 15f, 15f };
                table.SetWidths(columnWidths);
                Font boldFont = FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 12, BaseColor.WHITE);

                PdfPCell cell1 = new PdfPCell(new Phrase("Product", boldFont));
                cell1.BackgroundColor = BaseColor.DARK_GRAY;
                table.AddCell(cell1);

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


                Chunk spaceBetweenTables = new Chunk("\n");
                document.Add(spaceBetweenTables);




                PdfPTable totalSalePriceTable = new PdfPTable(2);
                totalSalePriceTable.WidthPercentage = 100;
                totalSalePriceTable.HorizontalAlignment = Element.ALIGN_RIGHT; 
                totalSalePriceTable.SetWidths(new float[] { 40f, 7f });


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


        private class PdfFooter : PdfPageEventHelper
        {
            public override void OnEndPage(PdfWriter writer, Document document)
            {
                base.OnEndPage(writer, document);
               
                Font footerFont = FontFactory.GetFont(FontFactory.HELVETICA, 10, BaseColor.BLACK);

                Paragraph footer = new Paragraph();

                footer.Add(new Chunk("All Rights Reserved by @ ", footerFont));

                Font boldFont = FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 10, BaseColor.BLACK);

                footer.Add(new Chunk("2024 MRPharma", boldFont));

                footer.Alignment = Element.ALIGN_CENTER;

                PdfPTable footerTable = new PdfPTable(1);

                footerTable.TotalWidth = document.PageSize.Width;

                PdfPCell cell = new PdfPCell(footer);

                cell.Border = PdfPCell.NO_BORDER;
                cell.HorizontalAlignment = Element.ALIGN_CENTER;

                footerTable.AddCell(cell);

                float footerPosition = document.Bottom - 8;

                footerTable.WriteSelectedRows(0, -1, 0, footerPosition, writer.DirectContent);
            }
        }


    }
}