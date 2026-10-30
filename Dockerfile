FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

COPY ["E-CommerceWebApp/E-CommerceWebApp.csproj", "E-CommerceWebApp/"]
RUN dotnet restore "E-CommerceWebApp/E-CommerceWebApp.csproj"

COPY . .
WORKDIR "/src/E-CommerceWebApp"
RUN dotnet publish "E-CommerceWebApp.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
WORKDIR /app
EXPOSE 8080

COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "E-CommerceWebApp.dll"]

