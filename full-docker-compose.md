services:
  api:
    build:
      context: .
      dockerfile: src/UrlShortener.Api/Dockerfile
    image: ${API_IMAGE}
    container_name: ${API_CONTAINER_NAME}
    env_file:
      - .env
    ports:
      - "${API_HOST_PORT}:8080"
    environment:
      ASPNETCORE_URLS: http://+:8080
      ASPNETCORE_ENVIRONMENT: ${ASPNETCORE_ENVIRONMENT}
      ConnectionStrings__SqlServer: Server=sqlserver,1433;Database=${SQLSERVER_DB};User Id=${SQLSERVER_USER};Password=${SQLSERVER_PASSWORD};TrustServerCertificate=True;MultipleActiveResultSets=True
      ConnectionStrings__Redis: redis:6379
      Shortener__BaseUrl: ${SHORTENER_BASE_URL}
      Database__ApplyMigrationsOnStartup: ${DATABASE_APPLY_MIGRATIONS}
    depends_on:
      sqlserver:
        condition: service_healthy
      redis:
        condition: service_healthy
    restart: unless-stopped
    networks:
      - urlshortener-net

  sqlserver:
    image: ${SQLSERVER_IMAGE}
    container_name: ${SQLSERVER_CONTAINER_NAME}
    env_file:
      - .env
    environment:
      ACCEPT_EULA: ${SQLSERVER_ACCEPT_EULA}
      MSSQL_SA_PASSWORD: ${SQLSERVER_PASSWORD}
      MSSQL_PID: ${SQLSERVER_PID}
    ports:
      - "${SQLSERVER_HOST_PORT}:1433"
    volumes:
      - sqlserver_data:/var/opt/mssql
    healthcheck:
      test: ["CMD", "/opt/mssql-tools18/bin/sqlcmd", "-C", "-S", "localhost", "-U", "${SQLSERVER_USER}", "-P", "${SQLSERVER_PASSWORD}", "-Q", "SELECT 1"]
      interval: 10s
      timeout: 5s
      retries: 15
      start_period: 30s
    restart: unless-stopped
    networks:
      - urlshortener-net

  redis:
    image: ${REDIS_IMAGE}
    container_name: ${REDIS_CONTAINER_NAME}
    ports:
      - "${REDIS_HOST_PORT}:6379"
    command: ["redis-server", "--appendonly", "yes"]
    volumes:
      - redis_data:/data
    healthcheck:
      test: ["CMD", "redis-cli", "ping"]
      interval: 10s
      timeout: 3s
      retries: 10
    restart: unless-stopped
    networks:
      - urlshortener-net

networks:
  urlshortener-net:
    driver: bridge

volumes:
  sqlserver_data:
  redis_data:
