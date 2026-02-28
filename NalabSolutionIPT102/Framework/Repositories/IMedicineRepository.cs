using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Domain.Models;
using System.Collections.Generic;

namespace Framework.Repositories
{
    public interface IMedicineRepository
    {
        IEnumerable<Medicine> GetAll();
        IEnumerable<Medicine> Search(string keyword);
        void Add(Medicine medicine);
        void Update(Medicine medicine);
        void Delete(string id);
    }
}