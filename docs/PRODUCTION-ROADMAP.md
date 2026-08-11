# Production roadmap

1. Validate operating policy, privacy impact, retention, accessibility, threat model, and official data ownership.
2. Move persistence to SQL Server or PostgreSQL with centralized hosting, monitored backups, point-in-time recovery, encryption, and migration rehearsals.
3. Replace seeded Identity with Entra ID, group-managed roles, MFA, conditional access, and lifecycle governance.
4. Integrate the official employee/driver source through a privacy-reviewed interface; never put employee data in references.
5. Pilot Zebra/ZPL printing with managed queues, stock calibration, failure/retry telemetry, and auditable printer acknowledgements.
6. Define offline requirements, conflict rules, local encryption, sync recovery, and kiosk device management.
7. Add observability, alerting, support runbooks, capacity tests, security testing, dependency/SBOM controls, deployment hardening, environment separation, and rollback plans.
