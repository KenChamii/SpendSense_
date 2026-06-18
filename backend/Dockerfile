# Use Microsoft's official .NET runtime base image for .NET 10
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS base
WORKDIR /app
EXPOSE 8080

# Use SDK image for .NET 10 to build the application
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

# Copy both project files for restoring
COPY ["SpendSense.API/SpendSense.API.csproj", "SpendSense.API/"]
COPY ["SpendSense.App/SpendSense.App.csproj", "SpendSense.App/"]
RUN dotnet restore "SpendSense.API/SpendSense.API.csproj"

# Copy the rest of the backend files
COPY . .
WORKDIR "/src/SpendSense.API"
RUN dotnet build "SpendSense.API.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "SpendSense.API.csproj" -c Release -o /app/publish

# Final stage: run the app
FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "SpendSense.API.dll"]