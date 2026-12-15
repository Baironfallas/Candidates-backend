FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
COPY ApiCandidates/ApiCandidates.csproj ApiCandidates/
COPY Services/Services.csproj Services/
COPY Entities/Entities.csproj Entities/
RUN dotnet restore ApiCandidates/ApiCandidates.csproj
COPY . .
RUN dotnet publish ApiCandidates/ApiCandidates.csproj -c Release -o /app --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:8.0
WORKDIR /app
COPY --from=build /app .
EXPOSE 8080
ENTRYPOINT ["dotnet", "ApiCandidates.dll"]
