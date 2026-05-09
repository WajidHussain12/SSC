# Release Package Inventory

## Publish Output
- API publish folder: `artifacts/publish/SSC.API`
- Web publish folder: `artifacts/publish/SSC.Web`

## Required Deployment Documents
- `docs/deployment/UAT_RELEASE_GUIDE.md`
- `docs/deployment/IIS_HOSTING_SETUP.md`
- `docs/deployment/DATABASE_RELEASE_CHECKLIST.md`
- `docs/deployment/FILE_STORAGE_SETUP.md`
- `docs/deployment/LOGGING_MONITORING_GUIDE.md`
- `docs/deployment/POST_DEPLOYMENT_SMOKE_TEST.md`
- `docs/deployment/ROLLBACK_PLAN.md`
- `docs/deployment/PRODUCTION_DEPLOYMENT_CONFIG.md`
- `docs/security/SECRET_ROTATION_PLAN.md`
- `docs/security/PRODUCTION_DB_CHECKLIST.md`

## Required Runtime Folders
- Upload root.
- `lab-reports` upload subfolder.
- Logs folder if file logging is enabled.

## Required Checklists
- Environment variables configured.
- Database backup completed.
- Database migration state verified.
- Upload folder permissions verified.
- Post-deployment smoke test completed.
- Rollback plan reviewed.
- UAT handoff package shared.
