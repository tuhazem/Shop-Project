# 📖 ShopApp API Technical Specification & Contract Guide

This document defines the complete API contracts, request/response models, outcome envelopes, and authentication flows for frontend integration (Angular, React, Mobile).

---

## 🌐 1. Base URL & Protocol Standards

- **Base URL**: `https://localhost:7147/api` (or `http://localhost:5000/api`)
- **Real-Time SignalR Hub**: `https://localhost:7147/r/stockHub`
- **Data Format**: `application/json`
- **Authentication**: `Bearer <JWT_ACCESS_TOKEN>` in `Authorization` header

---

## 📦 2. Standardized Outcome Envelopes

### Universal Response Envelope (`Result<T>`)
```json
{
  "isSuccess": true,
  "statusCode": 200,
  "message": "Operation completed successfully.",
  "data": { ... },
  "errors": []
}
```

### Standardized Paged Envelope (`PagedResult<T>`)
```json
{
  "isSuccess": true,
  "statusCode": 200,
  "message": null,
  "data": {
    "items": [ ... ],
    "pageIndex": 1,
    "pageSize": 10,
    "totalCount": 42,
    "totalPages": 5,
    "hasPreviousPage": false,
    "hasNextPage": true
  },
  "errors": []
}
```

### RFC 7807 Error Response (Problem Details)
Returned on validation errors, out-of-stock scenarios, not found resources, or concurrency conflicts:
```json
{
  "type": "about:blank",
  "title": "Validation Error",
  "status": 400,
  "detail": "One or more validation failures occurred.",
  "instance": "/api/order",
  "errors": [
    "CustomerId: Valid CustomerId is required.",
    "Items: Order must contain at least one item."
  ]
}
```

---

## 🔐 3. Authentication (`/api/auth`)

### 3.1 Register User
- **Method**: `POST /api/auth/register`
- **Auth**: Public
- **Request Body**:
```json
{
  "fullName": "Hazem Mohamed",
  "username": "hazem",
  "email": "hazem@example.com",
  "password": "Password@123"
}
```
- **Response (201 Created)**:
```json
{
  "isSuccess": true,
  "statusCode": 201,
  "message": "User registered successfully.",
  "data": {
    "isAuthenticated": true,
    "username": "hazem",
    "email": "hazem@example.com",
    "roles": ["User"],
    "token": "eyJhbGciOiJIUzI1Ni...",
    "expiresOn": "2026-09-02T10:00:00Z",
    "refreshToken": "q9f8Vw01a...",
    "refreshTokenExpiration": "2026-09-09T10:00:00Z"
  },
  "errors": []
}
```

### 3.2 Login
- **Method**: `POST /api/auth/login`
- **Auth**: Public
- **Request Body**:
```json
{
  "email": "admin@shop.com",
  "password": "Admin@123"
}
```
- **Response (200 OK)**: Same structure as Register response.

### 3.3 Refresh Token Rotation
- **Method**: `POST /api/auth/refresh-token`
- **Auth**: Public
- **Request Body**:
```json
{
  "refreshToken": "q9f8Vw01a..."
}
```
- **Response (200 OK)**: Returns new rotated Access Token and new Refresh Token.

### 3.4 Revoke Token
- **Method**: `POST /api/auth/revoke-token`
- **Auth**: `Bearer <token>`
- **Request Body**:
```json
{
  "token": "q9f8Vw01a..."
}
```

---

## 📦 4. Products (`/api/product`)

### 4.1 Get Paginated Products
- **Method**: `GET /api/product`
- **Query Parameters**:
  - `pageNumber` (`int`, default: 1)
  - `pageSize` (`int`, default: 10)
  - `searchTerm` (`string`, optional — filters by Name, Description, Barcode)
  - `categoryId` (`int`, optional)
  - `minPrice` (`decimal`, optional)
  - `maxPrice` (`decimal`, optional)
  - `inStockOnly` (`bool`, optional)
  - `sortBy` (`string`, optional — `name`, `price`, `stock`, `id`)
  - `sortDescending` (`bool`, default: false)
- **Response (200 OK)**:
```json
{
  "isSuccess": true,
  "statusCode": 200,
  "data": {
    "items": [
      {
        "id": 1,
        "name": "Mechanical Keyboard",
        "description": "RGB backlit mechanical keyboard",
        "price": 120.00,
        "categoryId": 1,
        "categoryName": "Peripherals",
        "stock": 15,
        "barcode": "890123456789"
      }
    ],
    "pageIndex": 1,
    "pageSize": 10,
    "totalCount": 1,
    "totalPages": 1,
    "hasPreviousPage": false,
    "hasNextPage": false
  }
}
```

### 4.2 Create Product
- **Method**: `POST /api/product`
- **Auth**: `Admin` role
- **Request Body**:
```json
{
  "name": "Wireless Mouse",
  "description": "Ergonomic 2.4GHz wireless mouse",
  "price": 45.00,
  "categoryId": 1,
  "stock": 100,
  "barcode": "987654321001"
}
```

---

## 🛒 5. Orders & Idempotent Checkout (`/api/order`)

### 5.1 Place Order
- **Method**: `POST /api/order`
- **Auth**: `Bearer <token>`
- **Headers**: `Idempotency-Key: <unique-uuid-v4>` (Optional but highly recommended)
- **Request Body**:
```json
{
  "customerId": 1,
  "discountCode": "PROMO10",
  "idempotencyKey": "9b1deb4d-3b7d-4bad-9bdd-2b0d7b3dcb6d",
  "items": [
    {
      "productId": 1,
      "quantity": 2
    }
  ]
}
```
- **Response (201 Created)**:
```json
{
  "isSuccess": true,
  "statusCode": 201,
  "message": "Order created successfully.",
  "data": 105,
  "errors": []
}
```

---

## ⚡ 6. Real-Time SignalR (`/r/stockHub`)

### Angular Client Integration Example
```typescript
import { Injectable } from '@angular/core';
import * as signalR from '@microsoft/signalr';

@Injectable({ providedIn: 'root' })
export class StockHubService {
  private hubConnection!: signalR.HubConnection;

  public startConnection(): void {
    this.hubConnection = new signalR.HubConnectionBuilder()
      .withUrl('https://localhost:7147/r/stockHub', {
        accessTokenFactory: () => localStorage.getItem('token') || ''
      })
      .withAutomaticReconnect()
      .build();

    this.hubConnection
      .start()
      .then(() => console.log('SignalR StockHub connected.'))
      .catch(err => console.error('Error connecting to SignalR:', err));

    this.hubConnection.on('ReceiveStockUpdate', (productId: number, productName: string, newStock: number) => {
      console.log(`Live Stock Update: ${productName} (ID: ${productId}) -> ${newStock}`);
    });
  }

  public joinProduct(productId: number): void {
    this.hubConnection.invoke('JoinProductGroup', productId);
  }
}
```
