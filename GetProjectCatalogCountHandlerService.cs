using Crowe.Ignite.Portal.ApplicationCore.Interfaces.UnitOfWork;
using Crowe.Ignite.Portal.ApplicationCore.Models.API.RequestModels.Projects;
using Crowe.Ignite.Portal.Infrastructure.Services.Base;
using MediatR;

namespace Crowe.Ignite.Portal.Infrastructure.Services.API.GetHandlers.Projects;

public class GetProjectCatalogCountHandlerService(IUnitOfWork uow) : IRequestHandler<GetProjectCatalogCountRequestModel, int>
{

    public async Task<int> Handle(GetProjectCatalogCountRequestModel request, CancellationToken ct)
    {
        if (!request.IsUserSpecificProject) return await uow.ProjectCatalogs.CountActiveProjectsBySearchTerm(request.SearchString);
        
        var projectNumbers = await uow.Projects.GetUserProjects(request.SearchString);

        return projectNumbers.Distinct().Count();
    }
}