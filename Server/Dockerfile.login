FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
COPY Shared/ContinentOfCY.Shared/ContinentOfCY.Shared.csproj Shared/ContinentOfCY.Shared/
COPY Server/ContinentOfCY.Persistence/ContinentOfCY.Persistence.csproj Server/ContinentOfCY.Persistence/
COPY Server/ContinentOfCY.Login/ContinentOfCY.Login.csproj Server/ContinentOfCY.Login/
RUN dotnet restore Server/ContinentOfCY.Login/ContinentOfCY.Login.csproj
COPY Shared/ Shared/
COPY Server/ Server/
RUN dotnet publish Server/ContinentOfCY.Login/ContinentOfCY.Login.csproj -c Release -o /out

FROM mcr.microsoft.com/dotnet/runtime:8.0
WORKDIR /app
COPY --from=build /out .
ENTRYPOINT ["dotnet", "ContinentOfCY.Login.dll"]
