using DAL.Enities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BAL.Interfaces
{
    public interface IPO
    {
        public bool AddPO(POMain pomain);
        void DeletePo(Guid id);
        IEnumerable<POMain> GetAllPO();
        POMain GetPOById(Guid id);
        bool UpdatePO(POMain po);
        public string GetNewPONUmber();
    }
}
