# Sonarr with tag-based root folders

In **Settings → Tags**, open `virtual` and set **Required Root Folder** to
`/virtual/tv`. Add shows using the `virtual` tag to select that root automatically.
API clients still provide their own root or path; Sonarr rejects a conflicting
choice. The rule does not move existing files or change download client routing.
To assign a rule, first resolve any already-tagged shows outside the chosen folder.

The Linux/amd64 image builds the fork's Core assembly, API assembly, and frontend
from Sonarr `4.0.20.3014`. It uses the matching LinuxServer runtime image and
keeps its `/config`, `PUID`, and `PGID` behavior.

```sh
docker build --platform linux/amd64 -f docker/tag-root-folder/Dockerfile \
  -t sonarr:tag-root-folder .
```

The fork's image workflow publishes `ghcr.io/quivalen/sonarr:tag-root-folder`
and a `sha-<commit>` tag after the build and smoke test pass. Substitute the
image in Compose and keep the existing mounts and ports. If the package is
private, authenticate to GHCR before pulling. Back up `/config` before switching:
the fork adds migration 218. Restore the pre-fork backup when switching back to
an official image rather than reusing the migrated database.

For `PUT /api/v3/tag/{id}`, send `requiredRootFolderId` with the configured root's
ID, send `0` to clear the rule, or omit the field to preserve the current rule.
