FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build

WORKDIR /src
COPY ["src/studentBoilerplate.Web.Host/studentBoilerplate.Web.Host.csproj", "src/studentBoilerplate.Web.Host/"]
COPY ["src/studentBoilerplate.Web.Core/studentBoilerplate.Web.Core.csproj", "src/studentBoilerplate.Web.Core/"]
COPY ["src/studentBoilerplate.Application/studentBoilerplate.Application.csproj", "src/studentBoilerplate.Application/"]
COPY ["src/studentBoilerplate.Core/studentBoilerplate.Core.csproj", "src/studentBoilerplate.Core/"]
COPY ["src/studentBoilerplate.EntityFrameworkCore/studentBoilerplate.EntityFrameworkCore.csproj", "src/studentBoilerplate.EntityFrameworkCore/"]
WORKDIR "/src/src/studentBoilerplate.Web.Host"
RUN dotnet restore 

WORKDIR /src
COPY ["src/studentBoilerplate.Web.Host", "src/studentBoilerplate.Web.Host"]
COPY ["src/studentBoilerplate.Web.Core", "src/studentBoilerplate.Web.Core"]
COPY ["src/studentBoilerplate.Application", "src/studentBoilerplate.Application"]
COPY ["src/studentBoilerplate.Core", "src/studentBoilerplate.Core"]
COPY ["src/studentBoilerplate.EntityFrameworkCore", "src/studentBoilerplate.EntityFrameworkCore"]
WORKDIR "/src/src/studentBoilerplate.Web.Host"
RUN dotnet publish -c Release -o /publish --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:8.0
EXPOSE 80
WORKDIR /app
COPY --from=build /publish .
ENTRYPOINT ["dotnet", "studentBoilerplate.Web.Host.dll"]
