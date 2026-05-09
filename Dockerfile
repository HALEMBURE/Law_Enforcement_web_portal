FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

COPY ["LawEnforcementWebPortal/LawEnforcementWebPortal.csproj", "LawEnforcementWebPortal/"]
RUN dotnet restore "LawEnforcementWebPortal/LawEnforcementWebPortal.csproj"

COPY . .
WORKDIR "/src/LawEnforcementWebPortal"
RUN dotnet build "LawEnforcementWebPortal.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "LawEnforcementWebPortal.csproj" -c Release -o /app/publish

FROM mcr.microsoft.com/dotnet/aspnet:8.0
WORKDIR /app
COPY --from=publish /app/publish .

EXPOSE 80
EXPOSE 443

ENTRYPOINT ["dotnet", "LawEnforcementWebPortal.dll"]
