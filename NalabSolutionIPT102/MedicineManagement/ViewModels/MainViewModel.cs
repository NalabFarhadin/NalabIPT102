using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MedicineManagement.Commands;
using Framework.Services;
using System.Windows;

namespace MedicineManagement.ViewModels
{
    public class MainViewModel : BaseViewModel
    {
        private BaseViewModel _currentView;
        public BaseViewModel CurrentView
        {
            get => _currentView;
            set { _currentView = value; OnPropertyChanged(); }
        }

        public RelayCommand OpenHomeCommand { get; }
        public RelayCommand OpenAddMedicineCommand { get; }

        private readonly IMedicineService _service;

        public MainViewModel(IMedicineService service)
        {
            _service = service;

            OpenHomeCommand = new RelayCommand(_ => OpenHome());
            OpenAddMedicineCommand = new RelayCommand(_ => OpenAddMedicine());

            OpenHome();
        }

        public MainViewModel(Window mainWindow)
        {
        }

        private void OpenHome()
            => CurrentView = new HomeMedicineViewModel(_service, this);

        private void OpenAddMedicine()
            => CurrentView = new AddMedicineViewModel(_service, this);

        
    }
}