FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
COPY Shared/ContinentOfCY.Shared/ContinentOfCY.Shared.csproj Shared/ContinentOfCY.Shared/
COPY Tools/HeadlessClient/HeadlessClient.csproj Tools/HeadlessClient/
RUN dotnet restore Tools/HeadlessClient/HeadlessClient.csproj
COPY Shared/ Shared/
COPY Tools/HeadlessClient/ Tools/HeadlessClient/
RUN dotnet publish Tools/HeadlessClient/HeadlessClient.csproj -c Release -o /out

FROM mcr.microsoft.com/dotnet/runtime:8.0
WORKDIR /app
COPY --from=build /out .
ENTRYPOINT ["dotnet", "HeadlessClient.dll"]
