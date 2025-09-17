namespace GymLog.ExerciseCatalog;

using System.Text.Json.Serialization;

public class ExerciseCatalogEntry
{
    public Guid Id { get; }
    public string Name { get; set; }

    public ExerciseCatalogEntry()
    {
        Id = Guid.NewGuid();
        Name = "";
    }

    [JsonConstructor]
    public ExerciseCatalogEntry(Guid id, string name)
    {
        Id = id;
        Name = name;
    }
}