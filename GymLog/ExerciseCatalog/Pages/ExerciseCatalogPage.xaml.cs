namespace GymLog.ExerciseCatalog.Pages;

using System.Windows.Input;

public partial class ExerciseCatalogPage : ContentPage
{
    private readonly ExerciseCatalogPageViewModel viewModel;
    public ICommand ChangeCatalogEntry { get; }
    public ICommand AddCatalogEntry { get; }
    
    public ExerciseCatalogPage(ExerciseCatalogPageViewModel viewModel)
    {
        AddCatalogEntry = new Command(OnAddCatalogEntry);
        ChangeCatalogEntry = new Command<ExerciseCatalogDto>(OnChangeCatalogEntry);
        InitializeComponent();
        this.viewModel = viewModel;
        BindingContext = viewModel;
    }

    private async void OnAddCatalogEntry()
    {
        // TODO: Change this to a custom popup and move to view model.
        var name = await DisplayPromptAsync("Adding Exercise", "Enter exercise name:");
        if (name is null) return;
        viewModel.AddCatalogEntry(name);
    }

    private async void OnChangeCatalogEntry(ExerciseCatalogDto? dto)
    {
        // TODO: Change this to a custom popup and move to view model.
        if (dto is null) return;
        var name = await DisplayPromptAsync("Change Exercise Name", "Enter new name:");
        if (name is null) return;
        viewModel.ChangeCatalogEntry(dto, name);
    }
}