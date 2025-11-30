using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ExampleWPF.Helpers;
using ExampleWPF.Views.Controls;

namespace ExampleWPF.Models.ViewModels
{
    public partial class StartMenuViewModel : ObservableRecipient
    {
        [RelayCommand]
        public void ShowBuscadorMenu()
        {
            ViewModelCommunication.ChangeView(new BuscadorControl());
        }
        public StartMenuViewModel()
        {

        }
    }
}
