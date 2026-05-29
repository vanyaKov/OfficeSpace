FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
COPY ["Office_space.sln", "./"]
COPY ["src/OfficeSpace.Domain/OfficeSpace.Domain.csproj", "src/OfficeSpace.Domain/"]
COPY ["src/OfficeSpace.Application/OfficeSpace.Application.csproj", "src/OfficeSpace.Application/"]
COPY ["src/OfficeSpace.Infrastructure/OfficeSpace.Infrastructure.csproj", "src/OfficeSpace.Infrastructure/"]
COPY ["src/OfficeSpace.Api/OfficeSpace.Api.csproj", "src/OfficeSpace.Api/"]
RUN dotnet restore "src/OfficeSpace.Api/OfficeSpace.Api.csproj"
COPY src/ src/
RUN dotnet publish "src/OfficeSpace.Api/OfficeSpace.Api.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:10.0
WORKDIR /app
COPY --from=build /app/publish .
EXPOSE 8080
ENTRYPOINT ["dotnet", "OfficeSpace.Api.dll"]
