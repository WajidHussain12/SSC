# Post-Go-Live Monitoring

## First 2 Hours
- Watch API startup and runtime logs.
- Watch Web startup and runtime logs.
- Confirm successful Admin login.
- Confirm database connection stability.
- Confirm upload path write access.
- Review failed login spikes.
- Review API 500 errors.
- Review disk space for uploads and logs.

## First Day
- Review dashboard/report query performance.
- Review lab report upload/download behavior.
- Review notification logs for failed or skipped sends.
- Review unauthorized access attempts.
- Confirm backup job completed.
- Triage client-reported issues.

## First Week
- Review slow reports and tracking searches.
- Review recurring validation or workflow errors.
- Review storage growth.
- Review backup restore readiness.
- Review open bug trends and prioritization.

## Escalation
Critical issues should be escalated immediately to the project owner, technical lead, and deployment owner. Use the rollback plan when a critical issue blocks login, workflow completion, database access, or upload/download.
