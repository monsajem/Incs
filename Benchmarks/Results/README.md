# Benchmark results

This folder stores generated performance reports for the repository's benchmark projects.

- Database provider results are written to [DataBase/latest.md](DataBase/latest.md) and [DataBase/latest.csv](DataBase/latest.csv).
- The database benchmark workflow is manual-only. It runs one sequential suite on one runner and never starts on pushes, pull requests, or a schedule.
- One measured table is prepared for each provider/count pair; four operation stages run on that table without refilling.
- Raw per-provider/count JSON, the Markdown report, and the CSV summary are retained together as a GitHub Actions artifact.

Read each report's workload, statistics, and runner details before comparing values.
