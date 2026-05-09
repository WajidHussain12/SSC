using SSC.Web.Services;

namespace SSC.Web.Areas.Admin.Controllers
{
    public sealed class ProjectManagersController : AdminUserManagementControllerBase
    {
        public ProjectManagersController(ISscApiClient apiClient)
            : base(
                apiClient,
                "api/admin/users/project-managers",
                "api/admin/users/project-managers",
                "Project Manager Registration",
                "Create project managers for network assignment and monitoring access.")
        {
        }
    }
}
