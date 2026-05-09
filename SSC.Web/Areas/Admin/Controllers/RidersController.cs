using SSC.Web.Services;

namespace SSC.Web.Areas.Admin.Controllers
{
    public sealed class RidersController : AdminUserManagementControllerBase
    {
        public RidersController(ISscApiClient apiClient)
            : base(
                apiClient,
                "api/admin/users/riders",
                "api/admin/users/riders",
                "Rider Registration",
                "Create sample pickup riders for BMU to laboratory movement.")
        {
        }

        protected override bool IsRiderRegistration => true;
    }
}
