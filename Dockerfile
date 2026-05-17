FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

COPY APalavra.Web/APalavra.Web.csproj ./APalavra.Web/
RUN dotnet restore APalavra.Web/APalavra.Web.csproj

COPY . .

WORKDIR /src/APalavra.Web
RUN dotnet publish APalavra.Web.csproj -c Release -o /app/publish

FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS runtime
WORKDIR /app

COPY --from=build /app/publish .

EXPOSE 10000
ENTRYPOINT ["dotnet", "APalavra.Web.dll"]
