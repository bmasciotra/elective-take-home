FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS base
USER $APP_UID
WORKDIR /app
EXPOSE 8080

FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src
# Copy project files first so restore is cached independently of source changes
COPY ["api/EL.API/EL.API.csproj", "api/EL.API/"]
COPY ["business-interfaces/EL.BusinessInterfaces/EL.BusinessInterfaces.csproj", "business-interfaces/EL.BusinessInterfaces/"]
COPY ["business-logic/EL.BusinessLogic/EL.BusinessLogic.csproj", "business-logic/EL.BusinessLogic/"]
RUN dotnet restore "api/EL.API/EL.API.csproj"
COPY . .
WORKDIR "/src/api/EL.API"
RUN dotnet build "./EL.API.csproj" -c $BUILD_CONFIGURATION -o /app/build

FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "./EL.API.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "EL.API.dll"]
