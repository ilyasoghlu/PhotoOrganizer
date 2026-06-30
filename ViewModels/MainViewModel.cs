using PhotoOrganizer.Core;

namespace PhotoOrganizer.ViewModels;

public class MainViewModel : ObservableObject
{
    private string _selectedFolder = "No folder selected.";

    public string SelectedFolder
    {
        get => _selectedFolder;

        set
        {
            _selectedFolder = value;
            OnPropertyChanged();
        }
    }
}