using MediatR;

namespace Dalim.Graphite.Portal.ApplicationCore.Models.API.RequestModels.Projects;

public class GetProjectCatalogCountRequestModel : IRequest<int>
{
    public string SearchString { get; set; }

    public bool IsUserSpecificProject { get; set; }


    public GetProjectCatalogCountRequestModel(string searchString, bool isUserSpecificProject)
    {
        SearchString = searchString;
        IsUserSpecificProject = isUserSpecificProject;
    }
}
