using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Domain.Models;
using Framework.Services;
using MedicineManagement.Commands;
using System.Collections.ObjectModel;

namespace MedicineManagement.ViewModels
{
    public class HomeMedicineViewModel : BaseViewModel
    {
        private readonly IMedicineService _service;
        private readonly MainViewModel _main;

        public ObservableCollection<Medicine> Medicines { get; set; }

        public Medicine SelectedMedicine { get; set; }

        public string SearchText { get; set; }

        public RelayCommand SearchCommand { get; }
        public RelayCommand DeleteCommand { get; }
        public RelayCommand UpdateCommand { get; }
        public RelayCommand OpenAddMedicineCommand { get; }

        public HomeMedicineViewModel(IMedicineService service, MainViewModel main)
        {
            _service = service;
            _main = main;

            Medicines = new ObservableCollection<Medicine>(_service.GetMedicines());

            SearchCommand = new RelayCommand(_ => Search());
            DeleteCommand = new RelayCommand(_ => Delete());
            UpdateCommand = new RelayCommand(_ => Update());
            OpenAddMedicineCommand = new RelayCommand(_ => _main.OpenAddMedicineCommand.Execute(null));
        }

        private void Search()
        {
            var result = _service.SearchMedicines(SearchText);
            Medicines.Clear();
            foreach (var item in result)
                Medicines.Add(item);
        }

        private void Delete()
        {
            if (SelectedMedicine == null) return;

            _service.RemoveMedicine(SelectedMedicine.MedicineId);
            Medicines.Remove(SelectedMedicine);
        }

        private void Update()
        {
            if (SelectedMedicine == null) return;
            _service.EditMedicine(SelectedMedicine);
        }
    }
}