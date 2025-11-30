using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ExampleWPF.Helpers;
using ExampleWPF.Repositories;
using ExampleWPF.Views.Controls;
using Microsoft.Extensions.DependencyInjection;
using System.Windows;
using System.Windows.Controls;

namespace ExampleWPF.Models.ViewModels
{
    public partial class AppViewModel : ObservableRecipient
    {
        [ObservableProperty]
        public UserControl currentView;
        [ObservableProperty]
        public Visibility isBackButtonActive = Visibility.Collapsed;

        private Stack<UserControl> viewHistory = new Stack<UserControl>();
        private readonly LibrosRepository _librosRepository;
        public AppViewModel()
        {
            CurrentView = new StartMenu();
            ViewModelCommunication.ChangeViewEvent = ChangeView;
            if (_librosRepository == null)
            {
                _librosRepository = App.ServiceProvider.GetRequiredService<LibrosRepository>();
            }
        }

        [RelayCommand]
        private void BackButtonAction()
        {
            if (viewHistory.Count > 0)
            {
                CurrentView = viewHistory.Pop();
            }
            if (CurrentView is StartMenu)
            {
                IsBackButtonActive = Visibility.Collapsed;
            }
        }
        private void ActivateBackButton()
        {
            if (IsBackButtonActive == Visibility.Collapsed)
            {
                IsBackButtonActive = Visibility.Visible;
            }
        }

        private void ChangeView(UserControl newView)
        {
            if (CurrentView != null)
            {
                viewHistory.Push(CurrentView);
            }
            CurrentView = newView;
            ActivateBackButton();
        }
    }
}
