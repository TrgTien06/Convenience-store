FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
WORKDIR /app
EXPOSE 80

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
COPY ["ConvenienceStore.API/ConvenienceStore.API.csproj", "ConvenienceStore.API/"]
COPY ["ConvenienceStore.Application/ConvenienceStore.Application.csproj", "ConvenienceStore.Application/"]
COPY ["ConvenienceStore.Domain/ConvenienceStore.Domain.csproj", "ConvenienceStore.Domain/"]
COPY ["ConvenienceStore.Infrastructure/ConvenienceStore.Infrastructure.csproj", "ConvenienceStore.Infrastructure/"]
RUN dotnet restore "ConvenienceStore.API/ConvenienceStore.API.csproj"
COPY . .
WORKDIR "/src/ConvenienceStore.API"
RUN dotnet build -c Release -o /app/build

FROM build AS publish
RUN dotnet publish -c Release -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "ConvenienceStore.API.dll"]
