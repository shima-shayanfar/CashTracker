# Security notes

The public envelope reference is generated with a cryptographic random suffix and never derives from a badge. Badge values are masked in general staff views. Server-side services enforce state changes; SQLite unique indexes enforce daily generation and reference uniqueness. Important operations write safe audit descriptions without barcode, badge, name, or secrets. Identity cookies, antiforgery, protected components, role policies, generic production errors, and optimistic concurrency are enabled.

Before production: complete threat modelling, penetration/accessibility testing, durable rate limiting, secret rotation, centralized privacy-safe logging, audit tamper protection, retention/deletion policies, CSP/security headers, dependency scanning, account governance, MFA/Entra ID, and disaster-recovery exercises.
