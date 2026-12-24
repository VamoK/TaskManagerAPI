# See https://aka.ms/customizecontainer to learn how to customize your debug container and how Visual Studio uses this Dockerfile to build your images for faster debugging.

# This stage is used when running from VS in fast mode (Default for Debug configuration)
# This stage is used when running from VS in fast mode and as the base of the final image
FROM mcr.microsoft.com/dotnet/aspnet:11.0 AS base
WORKDIR /app

# A folder for Serilog's log files that the non-root user can write to
RUN mkdir -p /app/logs && chown $APP_UID /app/logs

USER $APP_UID
EXPOSE 8080
EXPOSE 8081


# This stage is used to build the service project
FROM mcr.microsoft.com/dotnet/sdk:11.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src
COPY ["TaskManagerAPI/TaskManagerAPI.csproj","TaskManagerAPI/"]
RUN dotnet restore "./TaskManagerAPI/TaskManagerAPI.csproj"
COPY . .
WORKDIR "/src/TaskManagerAPI"
RUN dotnet build "./TaskManagerAPI.csproj" -c $BUILD_CONFIGURATION -o /app/build

# This stage is used to publish the service project to be copied to the final stage
FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "./TaskManagerAPI.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

# This stage is used in production or when running from VS in regular mode (Default when not using the Debug configuration)
FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "TaskManagerAPI.dll"]