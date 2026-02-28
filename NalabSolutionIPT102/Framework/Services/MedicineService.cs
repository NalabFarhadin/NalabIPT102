using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Domain.Models;
using Framework.Repositories;
using System.Collections.Generic;

namespace Framework.Services
{
    public class MedicineService : IMedicineService
    {
        private readonly IMedicineRepository _repository;

        public MedicineService(IMedicineRepository repository)
        {
            _repository = repository;
        }

        public IEnumerable<Medicine> GetMedicines()
            => _repository.GetAll();

        public IEnumerable<Medicine> SearchMedicines(string keyword)
            => _repository.Search(keyword);

        public void CreateMedicine(Medicine medicine)
        {
            if (string.IsNullOrWhiteSpace(medicine.MedicineTitle))
                throw new System.Exception("Medicine Title is required");

            _repository.Add(medicine);
        }

        public void EditMedicine(Medicine medicine)
            => _repository.Update(medicine);

        public void RemoveMedicine(string id)
            => _repository.Delete(id);
    }
}
