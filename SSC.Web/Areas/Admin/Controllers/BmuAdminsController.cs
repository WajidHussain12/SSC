using SSC.Web.Services;

namespace SSC.Web.Areas.Admin.Controllers
{
    public sealed class BmuAdminsController : AdminUserManagementControllerBase
    {
        public BmuAdminsController(ISscApiClient apiClient)
            : base(
                apiClient,
                "api/admin/users/bmu-admins",
                "api/admin/users/bmu-admins",
                "BMU Admin Registration",
                "Create BMU administrators who can manage staff for their own BMU.")
        {
        }

        protected override bool RequiresBmu => true;
    }
}
