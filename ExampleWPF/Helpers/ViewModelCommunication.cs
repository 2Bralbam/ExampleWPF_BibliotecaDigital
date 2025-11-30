using System.Windows.Controls;

namespace ExampleWPF.Helpers
{
    public static class ViewModelCommunication
    {
        public static Action<UserControl>? ChangeViewEvent;
        public static void ChangeView(UserControl newView)
        {
            ChangeViewEvent?.Invoke(newView);
        }
    }
}
