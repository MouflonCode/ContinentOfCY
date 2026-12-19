FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
COPY ContinentOfCY.Shared/ContinentOfCY.Shared.csproj ContinentOfCY.Shared/
RUN dotnet restore ContinentOfCY.Shared/ContinentOfCY.Shared.csproj
COPY ContinentOfCY.Shared/ ContinentOfCY.Shared/
RUN dotnet build ContinentOfCY.Shared/ContinentOfCY.Shared.csproj -c Release -o /out

FROM mcr.microsoft.com/dotnet/sdk:8.0
WORKDIR /out
COPY --from=build /out .
CMD ["dotnet", "ContinentOfCY.Shared.dll"]
