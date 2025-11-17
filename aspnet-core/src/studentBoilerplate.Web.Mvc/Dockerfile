FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build

RUN dotnet tool install -g Microsoft.Web.LibraryManager.Cli
RUN ln -s ~/.dotnet/tools/libman /usr/local/bin/libman

WORKDIR /src
COPY ["src/studentBoilerplate.Web.Mvc/studentBoilerplate.Web.Mvc.csproj", "src/studentBoilerplate.Web.Mvc/"]
COPY ["src/studentBoilerplate.Web.Core/studentBoilerplate.Web.Core.csproj", "src/studentBoilerplate.Web.Core/"]
COPY ["src/studentBoilerplate.Application/studentBoilerplate.Application.csproj", "src/studentBoilerplate.Application/"]
COPY ["src/studentBoilerplate.Core/studentBoilerplate.Core.csproj", "src/studentBoilerplate.Core/"]
COPY ["src/studentBoilerplate.EntityFrameworkCore/studentBoilerplate.EntityFrameworkCore.csproj", "src/studentBoilerplate.EntityFrameworkCore/"]
WORKDIR "/src/src/studentBoilerplate.Web.Mvc"
RUN dotnet restore 

WORKDIR /src
COPY ["src/studentBoilerplate.Web.Mvc", "src/studentBoilerplate.Web.Mvc"]
COPY ["src/studentBoilerplate.Web.Core", "src/studentBoilerplate.Web.Core"]
COPY ["src/studentBoilerplate.Application", "src/studentBoilerplate.Application"]
COPY ["src/studentBoilerplate.Core", "src/studentBoilerplate.Core"]
COPY ["src/studentBoilerplate.EntityFrameworkCore", "src/studentBoilerplate.EntityFrameworkCore"]
WORKDIR "/src/src/studentBoilerplate.Web.Mvc"
RUN libman restore
RUN dotnet publish -c Release -o /publish --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:8.0
EXPOSE 80
WORKDIR /app
COPY --from=build /publish .
ENTRYPOINT ["dotnet", "studentBoilerplate.Web.Mvc.dll"]
