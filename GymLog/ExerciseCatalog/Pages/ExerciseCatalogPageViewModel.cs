namespace GymLog.ExerciseCatalog.Pages;

using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;

public partial class ExerciseCatalogPageViewModel : ObservableObject
{
    private readonly IExerciseCatalogService exerciseCatalogService;

    public ObservableCollection<ExerciseCatalogDto> CatalogEntries { get; }
    
    public ExerciseCatalogPageViewModel(IExerciseCatalogService exerciseCatalogService)
    {
        this.exerciseCatalogService = exerciseCatalogService;
        CatalogEntries = [];
        exerciseCatalogService.GetAsync().ContinueWith(task =>
        {
            if (!task.IsCompleted) return;
            foreach (var entry in task.Result)
            {
                CatalogEntries.Add(new ExerciseCatalogDto(entry));
            }
        });
    }

    public async void AddCatalogEntry(string name)
    {
        if (name.Length == 0) return;
        
        var entries = await exerciseCatalogService.GetAsync();
        
        if (entries.Any(entry => entry.Name == name)) return;

        var entry = new ExerciseCatalogEntry { Name = name };
        exerciseCatalogService.Add(entry);
        CatalogEntries.Add(new ExerciseCatalogDto(entry));
        await exerciseCatalogService.Save();
        CatalogEntries.Clear();
        FillCatalog(await exerciseCatalogService.GetAsync());
    }

    public async void ChangeCatalogEntry(ExerciseCatalogDto dto, string newName)
    {
        if (newName.Length == 0) return;
        
        var entry = await exerciseCatalogService.GetAsync(dto.Id);
        if (entry is null) return;

        var entries = await exerciseCatalogService.GetAsync();
        if (entries.Any(e => e.Name == newName)) return;

        entry.Name = newName;
        await exerciseCatalogService.Save();
        
        CatalogEntries.Clear();
        FillCatalog(await exerciseCatalogService.GetAsync());
    }

    private void FillCatalog(List<ExerciseCatalogEntry> entries)
    {
        foreach (var entry in entries)
        {
            CatalogEntries.Add(new ExerciseCatalogDto(entry));
        }
    }
}