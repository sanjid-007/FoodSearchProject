# 1. Build stage
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

# Copy csproj and restore dependencies
COPY ["FoodSearchApi.csproj", "./"]
RUN dotnet restore "FoodSearchApi.csproj"

# Copy the rest of the project
COPY . .
RUN dotnet build "FoodSearchApi.csproj" -c Release -o /app/build

# 2. Publish stage
FROM build AS publish
RUN dotnet publish "FoodSearchApi.csproj" -c Release -o /app/publish /p:UseAppHost=false

# 3. Runtime stage
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
WORKDIR /app
EXPOSE 7015
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "FoodSearchApi.dll"]
