FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY Bookly.Sql/Bookly.Sql.csproj Bookly.Sql/
RUN dotnet restore Bookly.Sql/Bookly.Sql.csproj

COPY Bookly.Sql/ Bookly.Sql/
RUN dotnet publish Bookly.Sql/Bookly.Sql.csproj -c Release -o /app/publish

FROM mcr.microsoft.com/dotnet/runtime:10.0
WORKDIR /app
COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "Bookly.Sql.dll"]
