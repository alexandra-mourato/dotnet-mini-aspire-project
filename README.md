# Mini Aspire Shop

Distributed application built with .NET Aspire, Minimal APIs, Redis and Kafka.

---

## Architecture

```text
Client
   |
   v
Order API
   |
   +----> Catalog API
   |
   +----> Redis Cache
   |
   +----> Kafka ---> Consumers
```

---

## Tech Stack

- .NET 9
- .NET Aspire
- Minimal APIs
- Redis
- Apache Kafka
- Docker
- Swagger / OpenAPI

---

## Solution Structure

```text
src/
├── MiniAspire.AppHost
├── MiniAspire.ServiceDefaults
├── MiniAspire.CatalogApi
├── MiniAspire.OrderApi
```

---

## Features

### Catalog API

- Product catalog
- Product lookup
- Redis distributed cache

### Order API

- Create orders
- Calls Catalog API
- Publishes Kafka events

### Kafka

- OrderCreated events
- Kafka UI integration

---

## Running the project

### Requirements

- .NET 9 SDK
- Docker Desktop

### Run

```bash
dotnet run --project src/MiniAspire.AppHost
```

Open Aspire Dashboard:

```text
http://localhost:15030
```

---

## Swagger Endpoints

### Catalog API

- `GET /products`
- `GET /products/{id}`
- `GET /products/available`

### Order API

- `POST /orders`
- `GET /orders`
- `GET /catalog`

---

## Kafka

Messages are published to:

```text
Topic: orders
```

Kafka UI is available from the Aspire dashboard.

---

## Example Order Request

```json
{
  "productId": 1,
  "quantity": 2
}
```

---

## Example Kafka Event

```json
{
  "eventType": "OrderCreated",
  "productId": 1,
  "quantity": 2
}
```

---

## What I Learned

- Building distributed applications with .NET Aspire
- Service-to-service communication
- Redis distributed caching
- Kafka event publishing
- Minimal API organization
- Container orchestration with Aspire