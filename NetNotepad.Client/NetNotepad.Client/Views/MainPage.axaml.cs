using Avalonia.Controls;
using NetNotepad.Client.ViewModels;

namespace NetNotepad.Client.Views;

public partial class MainPage : ContentPage
{
    public MainPage()
    {
        DataContext = new MainPageModel();
        InitializeComponent();
    }
}