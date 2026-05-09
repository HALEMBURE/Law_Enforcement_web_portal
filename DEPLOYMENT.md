# Deployment Guide

## Prerequisites
- Docker and Docker Compose installed
- .NET 8 SDK (for local development)
- SQL Server 2022 or LocalDB

## Local Development Setup

### 1. Configure Database Connection
Update `appsettings.Development.json`:
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=(localdb)\\mssqllocaldb;Database=LawEnforcementDB;Trusted_Connection=true;"
  }
}
```

### 2. Install Dependencies
```bash
cd LawEnforcementWebPortal
dotnet restore
```

### 3. Apply Migrations
```bash
dotnet ef database update
```

### 4. Run Application
```bash
dotnet run
```

Visit: https://localhost:7001

## Docker Deployment

### 1. Build and Run with Docker Compose
```bash
docker-compose up -d
```

This will:
- Create and start SQL Server container
- Build and start the web application
- Set up networking between containers

### 2. Access Application
- Web: http://localhost or https://localhost:443
- Database: localhost:1433

### 3. Stop Services
```bash
docker-compose down
```

### 4. View Logs
```bash
docker-compose logs -f webapp
docker-compose logs -f sqlserver
```

## Environment Variables

For production deployment, set:
```
ASPNETCORE_ENVIRONMENT=Production
ASPNETCORE_URLS=https://+:443;http://+:80
ConnectionStrings__DefaultConnection=<your-connection-string>
```

## Security Recommendations

1. **HTTPS**: Always use HTTPS in production
2. **Database**: Change default SA password in docker-compose.yml
3. **Secrets**: Use Azure Key Vault or AWS Secrets Manager for sensitive data
4. **Backups**: Implement regular database backups
5. **Monitoring**: Set up application logging and monitoring

## Azure App Service Deployment

### 1. Create App Service Plan
```bash
az appservice plan create --name lawportal-plan --resource-group mygroup --sku B1
```

### 2. Create Web App
```bash
az webapp create --resource-group mygroup --plan lawportal-plan --name lawportal-app --runtime "DOTNET|8.0"
```

### 3. Deploy Code
```bash
az webapp deployment source config-zip --resource-group mygroup --name lawportal-app --src publish.zip
```

### 4. Configure Application Settings
```bash
az webapp config appsettings set --resource-group mygroup --name lawportal-app --settings ASPNETCORE_ENVIRONMENT=Production
```

## AWS Deployment

### Option 1: Elastic Beanstalk
1. Package application: `dotnet publish -c Release -o publish`
2. Create .ebextensions configuration
3. Deploy: `eb create lawportal-env`

### Option 2: ECS (Elastic Container Service)
1. Push Docker image to ECR
2. Create ECS task definition
3. Create ECS service

## Kubernetes Deployment

Example manifests:

```yaml
apiVersion: apps/v1
kind: Deployment
metadata:
  name: lawportal
spec:
  replicas: 3
  selector:
    matchLabels:
      app: lawportal
  template:
    metadata:
      labels:
        app: lawportal
    spec:
      containers:
      - name: lawportal
        image: lawportal:latest
        ports:
        - containerPort: 80
        - containerPort: 443
        env:
        - name: ConnectionStrings__DefaultConnection
          valueFrom:
            secretKeyRef:
              name: db-credentials
              key: connection-string
```

## Monitoring & Logging

### Application Insights (Azure)
```csharp
builder.Services.AddApplicationInsightsTelemetry();
```

### Serilog Configuration
```csharp
Log.Logger = new LoggerConfiguration()
    .MinimumLevel.Information()
    .WriteTo.File("logs/app-.txt", rollingInterval: RollingInterval.Day)
    .CreateLogger();
```

## Scaling & Performance

1. **Database Connection Pooling**: Configure in connection string
2. **Caching**: Implement distributed caching with Redis
3. **CDN**: Use CDN for static assets
4. **Load Balancing**: Use load balancer for multiple instances

## Troubleshooting

### Database Connection Issues
- Verify connection string
- Check SQL Server is running
- Ensure correct firewall rules

### Migration Failures
```bash
dotnet ef database update --verbose
```

### Application Logs
```bash
dotnet logs --tail=100
```

## Support & Documentation

For more information:
- [ASP.NET Core Deployment](https://docs.microsoft.com/en-us/aspnet/core/host-and-deploy/)
- [Docker Compose Documentation](https://docs.docker.com/compose/)
- [Entity Framework Core Migrations](https://docs.microsoft.com/en-us/ef/core/managing-schemas/migrations/)
