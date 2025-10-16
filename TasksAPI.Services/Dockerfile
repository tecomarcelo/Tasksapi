# Acesse https://aka.ms/customizecontainer para saber como personalizar seu contêiner de depuração e como o Visual Studio usa este Dockerfile para criar suas imagens para uma depuração mais rápida.

# Esta fase é usada durante a execução no VS no modo rápido (Padrão para a configuração de Depuração)
FROM mcr.microsoft.com/dotnet/aspnet:7.0 AS base
WORKDIR /app
EXPOSE 80


# Esta fase é usada para compilar o projeto de serviço
FROM mcr.microsoft.com/dotnet/sdk:7.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src
COPY ["TasksAPI.Services/TasksAPI.Services.csproj", "TasksAPI.Services/"]
COPY ["TasksAPI.Application/TasksAPI.Application.csproj", "TasksAPI.Application/"]
COPY ["TasksAPI.Domain/TasksAPI.Domain.csproj", "TasksAPI.Domain/"]
COPY ["TasksAPI.Data/TasksAPI.Data.csproj", "TasksAPI.Data/"]
COPY ["TasksAPI.Messages/TasksAPI.Messages.csproj", "TasksAPI.Messages/"]
RUN dotnet restore "./TasksAPI.Services/TasksAPI.Services.csproj"
COPY . .
WORKDIR "/src/TasksAPI.Services"
RUN dotnet build "./TasksAPI.Services.csproj" -c $BUILD_CONFIGURATION -o /app/build

# Esta fase é usada para publicar o projeto de serviço a ser copiado para a fase final
FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "./TasksAPI.Services.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

# Esta fase é usada na produção ou quando executada no VS no modo normal (padrão quando não está usando a configuração de Depuração)
FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "TasksAPI.Services.dll"]