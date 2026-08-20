# Legacy SQL scripts (do not run)

These scripts predate the numbered migration chain under `migrations/` and target an older schema. They reference removed or renamed objects (`Employee`, `EmployeeID`, `UserRole`, `ProductCategory`, `Adress`, and similar) and can fail or corrupt data if executed against the current database.

| File | Why it is obsolete |
|------|--------------------|
| `update_db.sql` | One-off ALTER/CREATE from before `001_unify_appuser.sql`; duplicates work now covered by migrations. |
| `update_refactor.sql` | Partial refactor script with hard-coded passwords and `Employee` → `AppUser` migration logic superseded by `001` and later migrations. |
| `insert_sample_data.sql` | Seed script that deletes live tables and inserts into legacy `Employee` / old category model. |
| `mock_data.sql` | Bulk mock insert using `EmployeeID`, `Employee` table, and pre-normalization column layout. |

**Do not run these files on production or development databases.**

For a fresh environment, apply `migrations/001` through the latest migration in order (see root [README.md](../../README.md)). For automated tests, use [000_baseline_schema.sql](../000_baseline_schema.sql) via `scripts/setup-test-database.ps1` instead.

These files are kept only as historical reference.
