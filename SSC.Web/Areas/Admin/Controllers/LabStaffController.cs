using SSC.Web.Services;

namespace SSC.Web.Areas.Admin.Controllers
{
    public sealed class LabStaffController : AdminUserManagementControllerBase
    {
        public LabStaffController(ISscApiClient apiClient)
            : base(
                apiClient,
                "api/admin/users/lab-staff",
                "api/admin/users/lab-staff",
                "Lab Staff Registration",
                "Create laboratory users for receipt, POD, and report upload.")
        {
        }

        protected override bool RequiresLaboratory => true;
    }
}
