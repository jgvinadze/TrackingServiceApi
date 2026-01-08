# Stage 1: Build the application with the SDK image
FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /src
COPY ["TrackingServiceApi.csproj", "./"]
RUN dotnet restore "./TrackingServiceApi.csproj"
COPY . .
RUN dotnet build "./TrackingServiceApi.csproj" -c Release -o /app/build /p:UseAppHost=false

# Stage 2: Publish the application
FROM build AS publish
RUN dotnet publish "./TrackingServiceApi.csproj" -c Release -o /app/publish /p:UseAppHost=false

# Stage 3: Create the final runtime image
FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "TrackingServiceApi.dll"]