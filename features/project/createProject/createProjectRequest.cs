using System.ComponentModel.DataAnnotations;

namespace PortfolioBackend.Features.Projects.CreateProject;
public sealed class CreateProjectRequest
{

    public CreateProjectRequest(string title, string description, string gitLink, string category)
    {
        Title = title;
        Description = description;
        GitLink = gitLink;
        Category = category;
    }

    [Required, StringLength(50, MinimumLength = 3)]
    public string Title {get; init;} = string.Empty;

    [Required, StringLength(255, MinimumLength = 10)]
    public string Description {get; init;} = string.Empty;

    [Required, StringLength(255, MinimumLength = 10)]
    public string GitLink {get; init;} = string.Empty;

    [Required, StringLength(50, MinimumLength = 1)]
    public string Category {get; init;} = string.Empty;
}