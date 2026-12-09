# The image of the API (docs/architecture.md, D9, task 5.14), which Railway builds from the repository after the CI of a commit
# (.railway/railway.ts) and docs/operations/deploiement.md describes. The reference data of data/ are embedded in the assembly (D1):
# the image reads no file at run time. The application never migrates its database (D2): the maintainer applies the migrations.

# The SDK of global.json, built with the analyzers of HardSlice on, as the check builds it: the image is the same code.
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /source
# The files that the restore reads first, so that a change of the code alone reuses the restored packages.
COPY global.json Directory.Build.props Directory.Build.targets Directory.HardSlice.props Directory.Packages.props hardslice.json .editorconfig ./
COPY src/OttawaVsGatineau/OttawaVsGatineau.csproj src/OttawaVsGatineau/
COPY src/OttawaVsGatineau.Domain/OttawaVsGatineau.Domain.csproj src/OttawaVsGatineau.Domain/
RUN dotnet restore src/OttawaVsGatineau/OttawaVsGatineau.csproj
COPY src/ src/
COPY data/ data/
RUN dotnet publish src/OttawaVsGatineau/OttawaVsGatineau.csproj --configuration Release --no-restore --output /app

# The runtime of ASP.NET Core, with the time zones that the confidence of the day reads (the day in Ottawa) and ICU, run by its user
# without privileges. Never turn on InvariantGlobalization.
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS runtime
# libgssapi-krb5-2: Npgsql loads it to try the GSS encryption of each connection to PostgreSQL, and without it .NET writes
# "Cannot load library libgssapi_krb5.so.2" in the logs of the container (HardSlice 0.3.0-preview.4). The lists of apt are removed
# with the install.
RUN apt-get update \
    && apt-get install --yes --no-install-recommends libgssapi-krb5-2 \
    && rm -rf /var/lib/apt/lists/*
WORKDIR /app
COPY --from=build /app ./
ENV ASPNETCORE_ENVIRONMENT=Production \
    DOTNET_NOLOGO=true \
    DOTNET_CLI_TELEMETRY_OPTOUT=true
USER $APP_UID
EXPOSE 8080
# The port that Railway gives in PORT, 8080 without it.
ENTRYPOINT ["/bin/sh", "-c", "ASPNETCORE_HTTP_PORTS=\"${PORT:-8080}\" exec dotnet OttawaVsGatineau.dll"]
