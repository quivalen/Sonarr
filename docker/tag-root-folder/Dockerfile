FROM node:24-bookworm-slim AS frontend
WORKDIR /source
COPY package.json yarn.lock .yarnrc ./
RUN yarn install --frozen-lockfile --network-timeout 120000
COPY . .
RUN yarn build --env production

FROM mcr.microsoft.com/dotnet/sdk:6.0.405 AS backend
ENV DOTNET_CLI_TELEMETRY_OPTOUT=1
WORKDIR /source
COPY . .
RUN dotnet test src/NzbDrone.Core.Test/Sonarr.Core.Test.csproj \
      -p:SolutionDir=/source/src/ -p:RuntimeIdentifiers=linux-x64 \
      --filter 'FullyQualifiedName~RootFolderTests|FullyQualifiedName~AutoTagging|FullyQualifiedName~CleanupUnusedTagsFixture'
RUN dotnet publish src/NzbDrone.Console/Sonarr.Console.csproj \
      -c Release -f net6.0 -r linux-musl-x64 --self-contained true -o /publish \
      -p:SolutionDir=/source/src/ -p:RuntimeIdentifiers=linux-musl-x64 \
      -p:RuntimeFrameworkVersion=6.0.36 -p:AssemblyVersion=4.0.20.3014 \
      -p:SentryUploadSymbols=false

# Keep LinuxServer's container entry point, PUID/PGID handling, and OS dependencies.
FROM linuxserver/sonarr@sha256:c7d1df25e428da6c9ace05daea0d34e59522978a3843ea1944812f855af4086c
RUN rm -rf /app/sonarr/bin
COPY --from=backend /publish/ /app/sonarr/bin/
COPY --from=frontend /source/_output/UI/ /app/sonarr/bin/UI/
