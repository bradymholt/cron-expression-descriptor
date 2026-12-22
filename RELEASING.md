
# Releasing

## Publishing library to NuGet

The `.github/workflows/publish.yml` GitHub Actions Workflow handles publishing new releases.  It packs and pushes the package to NuGet, commits the version bump to `master`, tags the release, and creates the GitHub Release.

It runs automatically after the Build workflow succeeds on `master`, so merging a PR publishes a minor release (subject to the cooldown below).  The release is skipped when nothing has changed since the last release tag outside of docs, the demo, tests, scripts, and repo config (dependency bumps that only touch tests or the demo don't release).  For a major or patch release, run the workflow manually and pick the version type.  Manual runs skip the change, cooldown and build checks.

Automatic releases are at least 48 hours apart.  Changes merged during that cooldown are picked up by a daily scheduled run, which only releases if the Build workflow passed for the latest commit on `master`.

The release tag is only created after the version bump commit lands on `master`, so a tag always points at a commit reachable from `master`.  The workflow shares a `master-push` concurrency group with the demo site workflow so the two cannot push to `master` at the same time, and it rebases and retries if `master` moves anyway.

If a run fails after the NuGet push, just re-run it: `master` still holds the old version so the same version number is recomputed, and `dotnet nuget push --skip-duplicate` makes re-publishing a no-op.

The workflow authenticates with [NuGet Trusted Publishing](https://learn.microsoft.com/en-us/nuget/nuget-org/trusted-publishing), so there is no API key to store or renew.  The `NuGet/login` step exchanges the workflow's GitHub OIDC token for a short-lived key.  If that step fails, check that the [trusted publishing policy](https://www.nuget.org/account/trustedpublishing) on NuGet still matches this repository and the `publish.yml` workflow file name.


## Deploying the Demo site

The demo site is automatically built and deployed using the `.github/workflows/demo_site.yml` GitHub Actions workflow.  The demo site is hosted on GitHub Pages.

