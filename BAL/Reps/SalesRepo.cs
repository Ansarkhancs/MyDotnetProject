using BAL.Interfaces;
using DAL;
using DAL.Enities;
using DAL.Migrations;
using Microsoft.EntityFrameworkCore;

namespace BAL.Reps
{
    public class SalesRepo : ISales
    {
        private readonly MRContext _context;
        public SalesRepo(MRContext context)
        {
            _context = context;
        }
        public bool AddSale(SalesMain salesmain)
        {
            try
            {
                _context.SalesMains.Add(salesmain);
                _context.SaveChanges();
                return true;
            }
            catch (Exception)
            {
                throw;
            }
        }

        public void DeleteSale(Guid id)
        {
            try
            {
                var sales = _context.SalesMains.FirstOrDefault(x => x.Id == id);
                if (sales != null)
                {
                    _context.SalesMains.Remove(sales);
                    _context.SaveChanges();
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        public IEnumerable<SalesMain> GetAllSales()
        {
            var AllSale = _context.SalesMains.Include(p => p.SalesDetails).ToList();
            return AllSale;
        }

        public SalesMain GetSaleById(Guid id)
        {
            var saleById = _context.SalesMains.Include(t => t.SalesDetails).Where(e => e.Id == id).FirstOrDefault();

            return saleById;
        }

        public bool UpdateSale(SalesMain sale)
        {
            try
            {
                var existingSale = _context.SalesMains.Include(t => t.SalesDetails).FirstOrDefault(e => e.Id == sale.Id);

                if (existingSale != null)
                {
                    existingSale.SaleNO = sale.SaleNO;
                    existingSale.CustomerId = sale.CustomerId;
                    existingSale.SaleDate = sale.SaleDate;
                    existingSale.Note = sale.Note;
                    existingSale.TotalSalePrice = sale.TotalSalePrice;
                    existingSale.SalesDetails = sale.SalesDetails;

                    _context.SaveChanges();
                    return true;
                }
                else
                {
                    throw new ArgumentException("SaleMain entity not found.");
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        public string GetNewSaleNUmber()
        {
            string ponumber = "";

            var LastPONumber = _context.SalesMains.Max(cd => cd.SaleNO);

            if (string.IsNullOrEmpty(LastPONumber))
            {
                ponumber = "SO00001";
            }
            else
            {
                int lastNumber;
                if (int.TryParse(LastPONumber.Replace("SO", ""), out lastNumber))
                {
                    ponumber = "SO" + (lastNumber + 1).ToString().PadLeft(5, '0');
                }
                else
                {
                    throw new InvalidOperationException("Unable to parse the last sales number.");
                }
            }
            return ponumber;
        }

    }
}
