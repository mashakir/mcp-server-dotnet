# Set the major version of dotnet
ARG DOTNET_VERSION=11.0

# ==============================================
# .NET SDK: Build
# ==============================================
FROM mcr.microsoft.com/dotnet/sdk:${DOTNET_VERSION}-azurelinux3.0 AS build
WORKDIR /build
ARG CI
ENV CI=${CI}

# Copy the application code
COPY ./src/ ./src/

# Build and publish the dotnet solution
RUN dotnet restore ./src/MCP.Server.slnx && \
    dotnet build ./src/MCP.Server.Web --no-restore -c Release && \
    dotnet publish ./src/MCP.Server.Web --no-build -o /app

# ==============================================
# .NET Runtime: Publish
# ==============================================
FROM mcr.microsoft.com/dotnet/aspnet:${DOTNET_VERSION}-azurelinux3.0 AS final
WORKDIR /app
LABEL org.opencontainers.image.description="MCP.Server"

COPY --from=build /app /app
COPY ./scripts/docker-entrypoint.sh /app/docker-entrypoint.sh
RUN sed -i 's/\r//' ./docker-entrypoint.sh && \
    chmod +x ./docker-entrypoint.sh

USER $APP_UID

ENTRYPOINT ["./docker-entrypoint.sh"]
CMD ["dotnet", "MCP.Server.Web.dll"]