FROM node:24-bookworm-slim@sha256:873f586f3794f52281bd039bf02c048a0be08fde619338f9941bad1eb6b34530 AS frontend
WORKDIR /source
COPY package.json yarn.lock .yarnrc ./
RUN yarn install --frozen-lockfile --network-timeout 120000
COPY tsconfig.json ./
COPY frontend/ frontend/
RUN yarn build --env production

FROM mcr.microsoft.com/dotnet/sdk:6.0-bookworm-slim@sha256:43b7b0469f4565201bc18bae6a8bb49a0336181c7dee7d7747b86ffe0fa63986 AS backend
ENV DOTNET_CLI_TELEMETRY_OPTOUT=1
WORKDIR /source
RUN apt-get update && apt-get install -y --no-install-recommends libsqlite3-0 \
    && rm -rf /var/lib/apt/lists/*
COPY global.json .editorconfig ./
COPY Logo/ Logo/
COPY src/ src/
RUN dotnet test src/NzbDrone.Core.Test/Sonarr.Core.Test.csproj \
      -p:SolutionDir=/source/src/ -p:RuntimeIdentifiers=linux-x64 \
      --filter 'FullyQualifiedName~RootFolderTests|FullyQualifiedName~AutoTagging|FullyQualifiedName~CleanupUnusedTagsFixture|FullyQualifiedName~ImportListSyncServiceFixture'
# The console loads the Posix assembly dynamically, outside its project references.
RUN set -e; for project in Mono Console; do \
      dotnet publish "src/NzbDrone.${project}/Sonarr.${project}.csproj" \
        -c Release -f net6.0 -r linux-musl-x64 --self-contained true -o /publish \
        -p:SolutionDir=/source/src/ -p:RuntimeIdentifiers=linux-musl-x64 \
        -p:RuntimeFrameworkVersion=6.0.36 -p:AssemblyVersion=4.0.20.3014 \
        -p:SentryUploadSymbols=false; \
    done

# Keep LinuxServer's container entry point, PUID/PGID handling, and OS dependencies.
FROM linuxserver/sonarr@sha256:c7d1df25e428da6c9ace05daea0d34e59522978a3843ea1944812f855af4086c
RUN rm -rf /app/sonarr/bin \
    && printf '%s\n' 'UpdateMethod=docker' 'Branch=main' \
       'PackageVersion=4.0.20.3014-tag-root-folder' \
       'PackageAuthor=[quivalen/Sonarr](https://github.com/quivalen/Sonarr)' \
       > /app/sonarr/package_info
COPY --from=backend /publish/ /app/sonarr/bin/
COPY --from=frontend /source/_output/UI/ /app/sonarr/bin/UI/
COPY LICENSE.md /app/sonarr/bin/
