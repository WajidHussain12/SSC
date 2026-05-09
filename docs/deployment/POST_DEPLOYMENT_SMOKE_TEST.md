# Post-Deployment Smoke Test

1. Open Web root `/`.
2. Confirm it redirects to `/Auth/Login`.
3. Login as Admin using approved UAT credentials.
4. Confirm `/Admin/Dashboard` loads.
5. Confirm sidebar/menu renders.
6. Confirm API `/api/auth/me` works with an authenticated session/token.
7. Confirm unauthenticated API access returns 401.
8. Confirm Dashboard APIs return data or empty results safely.
9. Confirm Reports pages load.
10. Confirm Tracking page loads.
11. Confirm report upload without file fails validation.
12. Confirm unsupported report upload extension fails validation.
13. Confirm logout works.
14. Confirm protected pages after logout redirect to login.
15. Confirm no stack traces are shown to users.
16. Confirm logs do not reveal passwords, JWTs, full connection strings, or provider keys.
