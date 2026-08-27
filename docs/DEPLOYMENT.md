# Production deployment

The production application is built and deployed by `.github/workflows/deploy-production.yml` whenever a commit reaches `master`. The workflow restores dependencies, builds the solution in Release mode, runs the tests, publishes the web project, and deploys only the published artifact to Azure App Service.

## One-time Azure and GitHub setup

The workflow uses OpenID Connect (OIDC), so no publish profile or long-lived Azure password is stored in GitHub.

1. In Microsoft Entra ID, create an app registration or user-assigned managed identity for GitHub Actions.
2. Add a federated credential for this repository, using the GitHub environment subject:

   `repo:shimashayanf/CashTracker:environment:production`

3. Grant that identity the `Website Contributor` role on the `EnvelopeTracker` App Service, or on the `Prototyping` resource group if the workflow must manage the app settings.
4. In GitHub, open **Settings → Environments → New environment** and create `production`.
5. Add these environment variables to `production`:

   - `AZURE_CLIENT_ID`
   - `AZURE_TENANT_ID`
   - `AZURE_SUBSCRIPTION_ID`

6. Recommended: protect the `production` environment with required reviewers and limit deployment branches to `master`.

## Persistent production data

The deployed ZIP does not contain the development SQLite database or data-protection keys. Production stores both under `D:\home\data\EnvelopeTracker`, which is persistent App Service storage. Database migrations run when the application starts.

SQLite is suitable for this single-instance prototype. Before enabling multiple App Service instances, move the application to a managed database such as Azure SQL or PostgreSQL.

## Deployment flow

1. A change is pushed to `master`.
2. GitHub builds and tests the complete solution.
3. GitHub creates a Release publish artifact containing the runnable application.
4. The `production` environment approval runs, if configured.
5. GitHub authenticates to Azure using a short-lived OIDC token.
6. Only the publish artifact is deployed to `EnvelopeTracker`.

The workflow can also be started manually from **GitHub → Actions → Deploy production → Run workflow**.
