using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Domain.Models;
using Framework.Services;
using MedicineManagement.Commands;

namespace MedicineManagement.ViewModels
{
    public class AddMedicineViewModel : BaseViewModel
    {
        private readonly IMedicineService _service;
        private readonly MainViewModel _main;

        public string MedicineId { get; set; }
        public string MedicineCode { get; set; }
        public string MedicineTitle { get; set; }
        public double MedicineCredit { get; set; }

        public RelayCommand SaveCommand { get; }
        public RelayCommand BackCommand { get; }

        public AddMedicineViewModel(IMedicineService service, MainViewModel main)
        {
            _service = service;
            _main = main;

            SaveCommand = new RelayCommand(_ => Save());
            BackCommand = new RelayCommand(_ => _main.OpenHomeCommand.Execute(null));
        }

        private void Save()
        {
            var medicine = new Medicine
            {
                MedicineId = MedicineId,
                MedicineCode = MedicineCode,
                MedicineTitle = MedicineTitle,
                MedicineCredit = MedicineCredit
            };

            _service.CreateMedicine(medicine);
            _main.OpenHomeCommand.Execute(null);
        }
    }
}