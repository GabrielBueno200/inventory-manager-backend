FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

# Copy everything and restore/publish the WebAPI project (project references use relative paths)
COPY . .
RUN dotnet restore ./src/WebAPI/InventoryManager.WebAPI.csproj
RUN dotnet publish ./src/WebAPI/InventoryManager.WebAPI.csproj -c Release -o /app/publish

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS runtime
WORKDIR /app

# Listen on port 80 inside the container
ENV ASPNETCORE_URLS=http://+:80

COPY --from=build /app/publish .
EXPOSE 80
ENTRYPOINT ["dotnet", "InventoryManager.WebAPI.dll"]
