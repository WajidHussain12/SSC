# File Storage Setup

## Purpose
Lab report uploads are stored as files with database metadata. Binary files are not stored in database columns by default.

## Recommended Structure
- `<upload-root>/lab-reports`
- `<log-root>`

Use an upload root outside the source repository and outside the publish folder when possible.

## Required Configuration
- `FileStorageSettings__RootPath`
- `FileStorageSettings__LabReportsPath`
- `FileStorageSettings__MaxFileSizeMb`

## Permissions
- API app pool identity needs read/write permission to the upload root.
- Web app pool does not need direct write access unless future Web-side upload handling is added.

## Security Notes
- Allowed extensions: `.pdf`, `.jpg`, `.jpeg`, `.png`.
- Executable uploads must not be allowed.
- Do not expose raw physical file paths to users.
- Download endpoints must enforce authorization.
- Do not place uploads in a public static file folder.

## Backup And Restore
- Include upload root in backup schedule.
- Restore database and uploads together for report consistency.
- Record restore timestamp during incident recovery.
