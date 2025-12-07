FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS base
WORKDIR /app
EXPOSE 8080 

FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /src

COPY Frutas.Presentation/Frutas.Presentation.csproj Frutas.Presentation/
COPY Frutas.Application/Frutas.Application.csproj Frutas.Application/
COPY Frutas.Domain/Frutas.Domain.csproj Frutas.Domain/
COPY Frutas.Infrastructure/Frutas.Infrastructure.csproj Frutas.Infrastructure/

# 4. RESTAURAR DEPENDENCIAS (Esta etapa ahora sí restaurará Microsoft.OpenApi)
RUN dotnet restore Frutas.Presentation/Frutas.Presentation.csproj

# 3. Copiar TODO el código fuente restante para la compilación.
COPY . .

# 4. CONSTRUIR (Build)
RUN dotnet build Frutas.Presentation/Frutas.Presentation.csproj -c Release -o /app/build

FROM build AS publish
RUN dotnet publish Frutas.Presentation/Frutas.Presentation.csproj -c Release -o /app/publish

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "Frutas.Presentation.dll"]