# Task 4 — Dockerfile and CI/CD

## Scope and application mapping

The repository does not currently contain an implemented Order ASP.NET Core service. The closest runnable ASP.NET Core application is the .NET 8 minimal API at `PartA/DistributedCacheSample`; therefore, the Dockerfile targets that existing project rather than pretending that the Task 3 discount class library is a web service. The image can be built from the repository root:

```bash
docker build -f Task4/Dockerfile -t order-service:local .
```

The `.NET 8` target is kept to match the existing project. .NET 8 reached end of support in November 2026; before a production deployment, retarget and test the application on a supported .NET release (for example .NET 10 LTS), then update both SDK and ASP.NET runtime image tags together.

## CI/CD pipeline

On every pull request, the pipeline should restore dependencies, build in Release mode, run the automated test suite (including the Task 3 unit tests), and fail fast if any step fails; after merge to the protected main branch it should build the multi-stage container image, tag it with the immutable commit SHA plus a release version (never rely on `latest` as the deployment identifier), generate an SBOM, scan OS and NuGet dependencies for known vulnerabilities, and publish the image only if policy checks pass. Use minimal official runtime images, pin base images by digest in a production lock/update process, run as a non-root user, keep secrets out of build arguments and image layers, and sign the published image/attestation; deploy the exact image digest to staging, run health/smoke tests, then promote that same digest to production behind an approval/rollback strategy. GitHub Actions should be pinned to full commit SHAs, and deployment credentials should use short-lived OIDC federation where supported.

## Validation status

The Dockerfile is a source deliverable only, as requested by the exercise; no Docker build or deployment has been run in this environment. Validate locally from the repository root with the build command above. The repository currently has no dedicated integration/deployment workflow, so the pipeline paragraph is a proposed design, not a claim that CI/CD is already configured.
