#See https://aka.ms/customizecontainer to learn how to customize your debug container and how Visual Studio uses this Dockerfile to build your images for faster debugging.

FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
USER app
WORKDIR /app
EXPOSE 5000
#EXPOSE 7000

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src
COPY ["OnlineStore.Gateway.Api/OnlineStore.Gateway.Api.csproj", "OnlineStore.Gateway.Api/"]
COPY NuGet.config .
RUN dotnet restore "./app/OnlineStore.Gateway.Api/OnlineStore.Gateway.Api.csproj"
COPY . .
WORKDIR "/src/OnlineStore.Gateway.Api"
RUN dotnet build "./OnlineStore.Gateway.Api.csproj" -c $BUILD_CONFIGURATION -o /app/build

FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "./OnlineStore.Gateway.Api.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "OnlineStore.Gateway.Api.dll"]