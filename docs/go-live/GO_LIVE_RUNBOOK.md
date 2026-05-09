# Go-Live Runbook

## Steps
1. Confirm approval to release.
2. Confirm maintenance or deployment window.
3. Confirm latest database backup is available and restorable.
4. Confirm publish artifacts are ready.
5. Confirm environment variables and secrets are configured on the target server.
6. Stop existing API/Web sites if applicable.
7. Deploy API publish output.
8. Deploy Web publish output.
9. Configure API environment variables.
10. Configure Web API base URL.
11. Configure upload and log folders.
12. Configure folder permissions for the app pool identities.
13. Start API site.
14. Start Web site.
15. Run post-deployment smoke test.
16. Validate Admin login.
17. Validate Admin dashboard.
18. Validate one controlled workflow if approved.
19. Monitor logs.
20. Confirm client sign-off.
21. Roll back if a critical issue occurs.

## Rollback Reference
Use `docs/deployment/ROLLBACK_PLAN.md` if login, database connectivity, upload/download, or a core workflow is broken.
