FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
WORKDIR /app
EXPOSE 6001

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
COPY ["ProducingAPI.csproj", "./"]
RUN dotnet restore "./ProducingAPI.csproj"
COPY . .
WORKDIR "/src"
RUN dotnet build "./ProducingAPI.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "./ProducingAPI.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "ProducingAPI.dll"]