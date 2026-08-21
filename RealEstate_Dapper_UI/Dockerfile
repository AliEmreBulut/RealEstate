FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

COPY RealEstate_Dapper_UI/RealEstate_Dapper_UI.csproj RealEstate_Dapper_UI/
RUN dotnet restore RealEstate_Dapper_UI/RealEstate_Dapper_UI.csproj

COPY RealEstate_Dapper_UI/ RealEstate_Dapper_UI/
RUN dotnet publish RealEstate_Dapper_UI/RealEstate_Dapper_UI.csproj \
    -c Release \
    -o /app/publish \
    /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
WORKDIR /app
COPY --from=build /app/publish .

ENV ASPNETCORE_URLS=http://+:8080
EXPOSE 8080
ENTRYPOINT ["dotnet", "RealEstate_Dapper_UI.dll"]
