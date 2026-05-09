# Database Release Checklist

## Before Release
- Backup the database.
- Verify `lcs_ssc` exists.
- Verify `__EFMigrationsHistory` contains `20260501120504_InitialCreate`.
- Verify no pending migrations are expected for this release.
- Verify the application server can connect to MySQL.
- Verify charset and collation are `utf8mb4` compatible.

## Privileges
- Runtime user should have only required runtime privileges.
- Runtime user should not need `DROP` after initial migration.
- Prefer a separate migration/admin user for future schema changes.
- Do not alter database users automatically during deployment.

## Safety
- Do not run destructive SQL without DBA/project owner approval.
- Confirm test/UAT data policy before client testing.
- Confirm backup restore process before deployment.
- Confirm uploads backup strategy, because report PDFs are stored outside the database.

## Verification
- Table count matches expected deployment state.
- Seed roles and permissions exist.
- Admin login works after environment variable configuration.
- Application logs show no credential leaks.
