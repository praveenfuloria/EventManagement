# Dockerfile for Event Management API

FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /src

# Copy the solution and project files
COPY ["EventManagementAPI.sln", "."]
COPY ["src/EventManagementAPI/EventManagementAPI.csproj", "src/EventManagementAPI/"]

# Restore dependencies
RUN dotnet restore "EventManagementAPI.sln"

# Copy the entire source code
COPY . .

# Build the project
RUN dotnet build "EventManagementAPI.sln" -c Release -o /app/build

# Publish the project
FROM build AS publish
RUN dotnet publish "src/EventManagementAPI/EventManagementAPI.csproj" -c Release -o /app/publish

# Final stage
FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS final
WORKDIR /app
COPY --from=publish /app/publish .

# Expose ports
EXPOSE 5000
EXPOSE 5001

# Health check
HEALTHCHECK --interval=30s --timeout=3s --start-period=5s --retries=3 \
    CMD dotnet /app/EventManagementAPI.dll || exit 1

# Run the application
ENTRYPOINT ["dotnet", "EventManagementAPI.dll"]
