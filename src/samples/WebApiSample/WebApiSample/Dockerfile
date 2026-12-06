ARG DOTNET_VERSION=10.0
ARG TARGET_FRAMEWORK=net10.0

FROM mcr.microsoft.com/dotnet/aspnet:${DOTNET_VERSION} AS base
WORKDIR /app
EXPOSE 80

FROM mcr.microsoft.com/dotnet/sdk:${DOTNET_VERSION} AS build
ARG TARGET_FRAMEWORK
WORKDIR /src
COPY WebApiSample/WebApiSample.csproj WebApiSample/
COPY . .
WORKDIR /src/WebApiSample
RUN dotnet publish WebApiSample.csproj -c Release -f ${TARGET_FRAMEWORK} -o /app

FROM base AS final
WORKDIR /app
COPY --from=build /app .
ENTRYPOINT ["dotnet", "WebApiSample.dll"]
