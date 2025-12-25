#See https://aka.ms/containerfastmode to understand how Visual Studio uses this Dockerfile to build your images for faster debugging.

FROM mcr.microsoft.com/dotnet/core/aspnet:3.1-buster-slim AS base
WORKDIR /app
EXPOSE 80
EXPOSE 443

FROM mcr.microsoft.com/dotnet/core/sdk:3.1-buster AS build
WORKDIR /src
COPY ["CIFService.API/CIFService.API.csproj", "CIFService.API/"]
COPY ["CIFService.Repositories/CIFService.Repositories.csproj", "CIFService.Repositories/"]
COPY ["CIFService.Common/CIFService.Common.csproj", "CIFService.Common/"]
COPY ["CIFService.Entities/CIFService.Entities.csproj", "CIFService.Entities/"]
COPY ["CIFService.Business/CIFService.Business.csproj", "CIFService.Business/"]
RUN dotnet restore "CIFService.API/CIFService.API.csproj"
COPY . .
WORKDIR "/src/CIFService.API"
RUN dotnet build "CIFService.API.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "CIFService.API.csproj" -c Release -o /app/publish

FROM base AS final
WORKDIR /app
ENV TZ=Asia/Ho_Chi_Minh
RUN ln -snf /usr/share/zoneinfo/$TZ /etc/localtime && echo $TZ > /etc/timezone
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "CIFService.API.dll"]