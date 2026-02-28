using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Domain.Models;
using System.Collections.Generic;

namespace Framework.Services
{
    public interface IMedicineService
    {
        IEnumerable<Medicine> GetMedicines();
        IEnumerable<Medicine> SearchMedicines(string keyword);
        void CreateMedicine(Medicine medicine);
        void EditMedicine(Medicine medicine);
        void RemoveMedicine(string id);
    }
}
