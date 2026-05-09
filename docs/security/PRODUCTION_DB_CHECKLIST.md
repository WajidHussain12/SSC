# Production Database Checklist

## Before Deployment
1. Take a full database backup.
2. Verify the backup can be restored in a safe non-production environment.
3. Confirm `__EFMigrationsHistory` contains `20260501120504_InitialCreate`.
4. Confirm there are no pending migrations.
5. Confirm database charset/collation is `utf8mb4` compatible.
6. Confirm expected table count for the current release.

## Access And Privileges
1. Use least privilege for the runtime application user.
2. Prefer a separate migration/admin database user for schema changes.
3. Runtime user should not need `DROP` or broad schema privileges after migration.
4. Confirm remote MySQL firewall/IP whitelist allows only approved app servers.
5. Rotate the runtime database password before UAT/production use.

## Runtime Safety
1. Confirm application connection strings are provided through deployment secrets.
2. Confirm logs do not print full connection strings.
3. Confirm upload file metadata is backed up along with uploaded files.
4. Confirm database backup schedule and retention.
5. Confirm restore ownership and escalation contacts.

## Release Checks
1. Backup completed.
2. Migration state verified.
3. App user privileges reviewed.
4. Uploads backup strategy confirmed.
5. Logs retention confirmed.
6. Password rotation completed.

