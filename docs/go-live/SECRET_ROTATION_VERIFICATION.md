# Secret Rotation Verification

## Checklist
- [ ] MySQL password for the application database user has been rotated.
- [ ] JWT signing key has been rotated.
- [ ] Default/Admin password has been reset.
- [ ] SMS provider keys have been rotated if configured.
- [ ] WhatsApp provider keys have been rotated if configured.
- [ ] Server environment variables have been updated after rotation.
- [ ] API site has been restarted after secret updates.
- [ ] Web site has been restarted after secret updates.
- [ ] Admin login works with the new password.
- [ ] Old database password is rejected.
- [ ] Old JWT tokens are invalid after rotation.
- [ ] `appsettings.json` remains placeholder-only.
- [ ] No secret values are pasted into docs, tickets, screenshots, email, or chat.

## Notes
Do not record the new values in this checklist. Store production/UAT values only in the approved hosting secret mechanism.
