# Rollback Plan

## Rollback Triggers
- API or Web fails to start.
- Login is broken.
- Critical workflow is blocked.
- Database connection is broken.
- Upload/download is broken.
- Severe security issue is found.

## App File Rollback
1. Stop the affected site.
2. Restore the previous publish folder.
3. Restore previous environment variable values if changed.
4. Restart the site.
5. Verify login and dashboard.

## Database Rollback
- No migration is expected for this release.
- If database changes were made in a future release, prefer restore from backup.
- Do not run destructive SQL without DBA/project owner approval.

## Config Rollback
- Restore previous environment variables.
- Restore previous upload/log folder settings.
- Verify secrets are not copied into source files.

## Post-Rollback Verification
- Web root redirects to login.
- Admin login works.
- Dashboard loads.
- Logs show no credential leakage.
