# syntax=docker/dockerfile:1

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

COPY ["SIJEK.Api/SIJEK.Api.csproj", "SIJEK.Api/"]
RUN dotnet restore "SIJEK.Api/SIJEK.Api.csproj"

COPY . .
WORKDIR /src/SIJEK.Api
RUN dotnet publish "SIJEK.Api.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
WORKDIR /app

COPY --from=build /app/publish .

ENV ASPNETCORE_URLS=http://+:8080
EXPOSE 8080

ENTRYPOINT ["dotnet", "SIJEK.Api.dll"]
