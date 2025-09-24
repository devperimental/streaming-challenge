# c6
Channel 6 Coding Challenge

# Shelf Service for Streaming App

A .NET Core 8 Web API that powers a Netflix-style streaming application by delivering shelf-based content layouts, integrating with downstream services to fetch and enrich show data for seamless frontend rendering across web, mobile, and TV platforms.

## Table of Contents
- [Overview](#overview)
- [Application Design](#application-design)
- [Infrastructure Design](#infrastructure-design)
- [Testing](#testing)
- [Observability and Monitoring](#observability-and-monitoring)
- [Security](#security)
- [DevOps](#devops)
- [Performance Monitoring](#performance-monitoring)
- [Getting Started](#getting-started)
- [Contributing](#contributing)
- [License](#license)

## Overview

The Shelf Service is a .NET Core 8 Web API designed to deliver dynamic, shelf-based content layouts for a streaming application. It supports:

1. **Fetching Layout Configuration**: Retrieves shelf configurations from the Layout Service.
2. **Data Retrieval**: Pulls data from downstream services (Recommendations Engine, User History) based on the shelf's `DataSourceType` (TrendingNow or ContinuePlaying).
3. **Metadata Enrichment**: Enriches show IDs with metadata (title, genre, duration, rating, description, thumbnail, year) from the Video Library Service.
4. **Complete Shelf Data**: Provides fully enriched shelf data for frontend rendering.

### Service Dependencies
- **Layout Service**: Provides shelf configurations, including Header Shelfs (displays the first item) and Show Shelfs (lists show tiles with configurable `maxItems`).
- **User History Service**: Returns user watch history with progress tracking.
- **Recommendations Engine Service**: Supplies trending show lists.
- **Video Library Service**: Provides show metadata.

## Application Design

### Key Considerations
- **High Availability**: Implement retries with exponential backoff and circuit breakers (using Polly) for downstream service calls to handle transient failures.
- **Low Latency**: Cache frequently accessed data (e.g., shelf configurations, metadata) using in-memory caching (Redis) with a TTL to reduce downstream calls.
- **Resilience**: Use fault isolation by processing each shelf independently to prevent a single failure from affecting the entire response.
- **Multi-Platform Support**: Design RESTful endpoints with JSON responses optimized for web, mobile, and TV clients. Support pagination and lightweight payloads for low-bandwidth devices.
- **Service Discovery**: Use AWS Service Discovery (Cloud Map) to decouple the Shelf Service from downstream services. Register services dynamically and resolve endpoints via DNS or API calls, enabling scalability and fault tolerance.

### Architecture
- **Microservices**: Each service (Layout, User History, Recommendations Engine, Video Library) is independent, communicating via HTTP/REST or gRPC for performance.
- **Asynchronous Processing**: Use async/await in .NET Core 8 to handle concurrent downstream requests efficiently.
- **Extensibility**: Allow content editors to add/remove shelves via a configuration API, dynamically linking to data sources.

## Infrastructure Design

### AWS-Based Infrastructure
- **VPC**: Deploy services in a Virtual Private Cloud (VPC) with private subnets for services and public subnets for load balancers. Use NAT Gateways for outbound traffic.
- **Compute**: Use AWS Lambda for serverless execution of the Shelf Service, with API Gateway as the entry point for HTTP requests.
- **Database/Cache**: Use Amazon ElastiCache (Redis) for caching shelf configurations and metadata. Store persistent data (if needed) in Amazon RDS or DynamoDB.
- **Networking**: Use Application Load Balancer (ALB) for routing traffic to Lambda functions. Enable AWS Cloud Map for service discovery.
- **Deployment**: Use AWS Cloud Development Kit (CDK) to define infrastructure as code, enabling repeatable and version-controlled deployments.

### Example CDK Stack
```typescript
import * as cdk from 'aws-cdk-lib';
import * as lambda from 'aws-cdk-lib/aws-lambda';
import * as apigateway from 'aws-cdk-lib/aws-apigateway';
import * as cloudmap from 'aws-cdk-lib/aws-servicediscovery';

export class ShelfServiceStack extends cdk.Stack {
  constructor(scope: cdk.App, id: string, props?: cdk.StackProps) {
    super(scope, id, props);

    // Lambda function for Shelf Service
    const shelfServiceLambda = new lambda.Function(this, 'ShelfServiceHandler', {
      runtime: lambda.Runtime.DOTNET_8, // Updated to .NET 8
      code: lambda.Code.fromAsset('src/ShelfService'),
      handler: 'ShelfService::ShelfService.Function::FunctionHandler',
      timeout: cdk.Duration.seconds(30),
    });

    // API Gateway
    const api = new apigateway.LambdaRestApi(this, 'ShelfServiceApi', {
      handler: shelfServiceLambda,
      proxy: false,
    });

    // Service Discovery with Cloud Map
    const namespace = new cloudmap.HttpNamespace(this, 'ServiceNamespace', {
      name: 'shelf-service-namespace',
    });
    namespace.createService('ShelfService', { name: 'shelf-service' });
  }
}
```

## Testing

### Unit Tests
- **Framework**: NUnit for unit testing .NET Core 8 components.
- **Scope**: Test individual components (e.g., shelf data retrieval, metadata enrichment) with mocked downstream services using Moq.
- **Example**: Test shelf configuration parsing and data source routing logic.

### Integration Tests
- **Framework**: Playwright for end-to-end testing of API endpoints.
- **Scope**: Validate full request lifecycle, including downstream service interactions, using a test environment with mocked or sandboxed services.

### Load Testing
- **Tool**: k6 for simulating high traffic and measuring API performance.
- **Scope**: Test response times and throughput under peak load (e.g., 10,000 concurrent users). Focus on shelf data retrieval and rendering.

### Penetration Testing
- **Tools**: OWASP ZAP and Burp Suite for automated and manual security testing.
- **Scope**: Test for vulnerabilities like SQL injection, XSS, and insecure API endpoints. Validate authentication/authorization mechanisms.

## Observability and Monitoring

- **Structured Logging**: Use Serilog with JSON formatting to log requests, errors, and performance metrics. Integrate with AWS CloudWatch Logs for centralized logging.
- **Metrics**: Use CloudWatch Metrics to track API response times, error rates, and downstream service latency.
- **Alarms**: Set up CloudWatch Alarms for high error rates (e.g., 5xx errors > 1%) or latency exceeding 500ms.
- **Tracing**: Use AWS X-Ray to trace requests across services, identifying bottlenecks or failures.
- **IT Operations**: Provide dashboards in CloudWatch for real-time monitoring of service health and performance.

## Security

- **Confidentiality**: Enforce HTTPS for all API communications. Use AWS Secrets Manager to store sensitive data (e.g., API keys, database credentials).
- **Integrity**: Implement request validation and schema checks to prevent malformed data. Use HMAC signatures for downstream service calls if supported.
- **Availability**: Mitigate DDoS attacks using AWS Shield and rate limiting in API Gateway. Configure auto-scaling for Lambda to handle traffic spikes.
- **Authentication/Authorization**: Use JWT tokens validated via AWS Cognito for user authentication. Implement role-based access control (RBAC) for content editors.

## DevOps

- **CI/CD Pipeline**: Use GitHub Actions for continuous integration and deployment with trunk-based development.
- **Workflow**:
  1. **Build**: Compile .NET Core 8 code and run unit tests on push to the `main` branch.
  2. **Deploy**: Use CDK to deploy infrastructure and Lambda functions to AWS.
  3. **Validate**: Run integration tests post-deployment using Playwright.
- **Example GitHub Action**:
```yaml
name: CI/CD Pipeline
on:
  push:
    branches: [ main ]
jobs:
  build-and-deploy:
    runs-on: ubuntu-latest
    steps:
      - uses: actions/checkout@v3
      - name: Setup .NET
        uses: actions/setup-dotnet@v3
        with: { dotnet-version: '8.0.x' } # Updated to .NET 8
      - name: Build and Test
        run: dotnet build && dotnet test
      - name: Deploy to AWS
        uses: aws-actions/aws-cdk@v1
        with:
          cdk_subcommand: 'deploy'
          cdk_stack: 'ShelfServiceStack'
        env:
          AWS_ACCESS_KEY_ID: ${{ secrets.AWS_ACCESS_KEY_ID }}
          AWS_SECRET_ACCESS_KEY: ${{ secrets.AWS_SECRET_ACCESS_KEY }}
```

## Performance Monitoring

- **Metrics**: Monitor API response times, error rates, and throughput using CloudWatch Metrics.
- **Thresholds**: Set alerts for:
  - Latency > 500ms (P95).
  - Error rate > 1% (5xx errors).
  - Cache hit rate < 80% in ElastiCache.
- **Strategies**:
  - Use CloudWatch Alarms to notify via SNS when thresholds are breached.
  - Implement auto-scaling policies for Lambda based on request volume.
  - Analyze slow queries or downstream service bottlenecks using X-Ray traces.
  - Schedule regular k6 load tests to benchmark performance under stress.

## Getting Started

1. **Prerequisites**:
   - .NET 8 SDK
   - AWS CLI and CDK
   - Node.js (for CDK)
   - Docker (for local testing)

2. **Setup**:
   ```bash
   git clone https://github.com/your-org/shelf-service.git
   cd shelf-service
   dotnet restore
   cdk bootstrap
   cdk deploy
   ```

3. **Run Locally**:
   ```bash
   dotnet run --project src/ShelfService
   ```

## Contributing

Contributions are welcome! Please follow these steps:
1. Fork the repository.
2. Create a feature branch (`git checkout -b feature/your-feature`).
3. Commit changes (`git commit -m 'Add your feature'`).
4. Push to the branch (`git push origin feature/your-feature`).
5. Open a pull request.

## License

This project is licensed under the MIT License. See the [LICENSE](LICENSE) file for details.
```