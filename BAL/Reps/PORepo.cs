using BAL.Interfaces;
using DAL;
using DAL.Enities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BAL.Reps
{
    public class PORepo : IPO
    {
        private readonly MRContext _context;
        public PORepo(MRContext context) 
        {
            _context = context;
        }

        public bool AddPO(POMain pomain)
        {
            try
            {
                _context.POMains.Add(pomain);
                _context.SaveChanges();
                return true;
            }
            catch (Exception)
            {
                throw;
            }
        }

        public void DeletePo(Guid id)
        {
            try
            {
                var Po = _context.POMains.FirstOrDefault(x => x.Id == id);
                if (Po != null)
                {
                    _context.POMains.Remove(Po);
                    _context.SaveChanges();
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        public IEnumerable<POMain> GetAllPO()
        {
            var allPos = _context.POMains.Include(p => p.PODetails).ToList();
            return allPos;
        }



        public POMain GetPOById(Guid id)
        {
            var poId = _context.POMains.Include(t => t.PODetails).Where(e => e.Id == id).FirstOrDefault();
            
            return poId;
        }

   
        public bool UpdatePO(POMain po)
        {
            try
            {
                var existingPO = _context.POMains.Include(t => t.PODetails).FirstOrDefault(e => e.Id == po.Id);

                if (existingPO != null)
                {
                    existingPO.PONumber = po.PONumber;
                    existingPO.VendorId = po.VendorId;
                    existingPO.PODate = po.PODate;
                    existingPO.Note = po.Note;
                    existingPO.TotalPOPrice = po.TotalPOPrice;
                    existingPO.PODetails = po.PODetails;

                    _context.SaveChanges();
                    return true;
                }
                else
                {
                    throw new ArgumentException("POMain entity not found.");
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        public string GetNewPONUmber()
		{
			string ponumber = "";

			var LastPONumber = _context.POMains.Max(cd => cd.PONumber);

			if (string.IsNullOrEmpty(LastPONumber))
			{
				ponumber = "PO00001";
			}
			else
			{
				int lastdigit = 1;
				int startIndex = 2;
				int length = Math.Min(5, LastPONumber.Length - startIndex); 
				if (length > 0)
				{
					int.TryParse(LastPONumber.Substring(startIndex, length), out lastdigit);
				}
				ponumber = "PO" + (lastdigit + 1).ToString().PadLeft(5, '0');
			}
			return ponumber;
		}

	}
}
