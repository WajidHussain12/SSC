using SSC.Web.Services;

namespace SSC.Web.Areas.Admin.Controllers
{
    public sealed class BmuStaffController : AdminUserManagementControllerBase
    {
        public BmuStaffController(ISscApiClient apiClient)
            : base(
                apiClient,
                "api/admin/users/bmu-staff",
                "api/admin/users/bmu-staff",
                "BMU Staff Registration",
                "Create BMU staff accounts for patient registration and barcode scanning.")
        {
        }

        protected override bool RequiresBmu => true;
    }
}
