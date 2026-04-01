FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY Bookly.Entity/Bookly.Entity.csproj Bookly.Entity/
COPY Bookly/Bookly.csproj Bookly/
RUN dotnet restore Bookly/Bookly.csproj

COPY Bookly.Entity/ Bookly.Entity/
COPY Bookly/ Bookly/
RUN dotnet publish Bookly/Bookly.csproj -c Release -o /app/publish

FROM mcr.microsoft.com/dotnet/aspnet:10.0
WORKDIR /app
COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "Bookly.dll"]
