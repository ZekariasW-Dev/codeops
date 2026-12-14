# Addis Eats API — Endpoint Design

**API version:** `/api/v1`  
**Development base URL:** `http://localhost:5000`  
**Production example:** `https://api.addiseats.et`

| # | Method | Path | Purpose | Success | Likely failure |
|---:|---|---|---|---:|---:|
| 1 | GET | `/api/v1/restaurants` | List restaurants; support `area`, `page`, and `pageSize` query filters. | 200 OK | 400 Bad Request |
| 2 | GET | `/api/v1/restaurants/{restaurantId}` | Retrieve one restaurant by its identifier. | 200 OK | 404 Not Found |
| 3 | GET | `/api/v1/restaurants/{restaurantId}/menu` | List a restaurant's menu; support `category`, `page`, and `pageSize` query filters. | 200 OK | 404 Not Found |
| 4 | GET | `/api/v1/menu-items/{menuItemId}` | Retrieve details for one menu item. | 200 OK | 404 Not Found |
| 5 | POST | `/api/v1/orders` | Create an order for a restaurant and selected menu items. | 201 Created | 422 Unprocessable Content |
| 6 | GET | `/api/v1/orders` | List the authenticated customer's orders; support `status` and pagination filters. | 200 OK | 401 Unauthorized |
| 7 | GET | `/api/v1/orders/{orderId}` | Retrieve one order belonging to the authenticated customer or authorized staff. | 200 OK | 404 Not Found |
| 8 | PATCH | `/api/v1/orders/{orderId}/status` | Update an order status when authorized and the transition is allowed. | 200 OK | 409 Conflict |
| 9 | DELETE | `/api/v1/orders/{orderId}` | Cancel an order when its current status permits cancellation. | 204 No Content | 409 Conflict |
| 10 | POST | `/api/v1/payments/telebirr` | Start a TeleBirr payment for an existing order. | 201 Created | 422 Unprocessable Content |
| 11 | GET | `/api/v1/payments/{paymentId}` | Retrieve payment details and status. | 200 OK | 404 Not Found |
| 12 | POST | `/api/v1/auth/register` | Create a customer account. | 201 Created | 409 Conflict |
| 13 | POST | `/api/v1/auth/login` | Authenticate a user and return an access token. | 200 OK | 401 Unauthorized |
| 14 | POST | `/api/v1/auth/refresh` | Issue a new access token using a valid refresh token. | 200 OK | 401 Unauthorized |
| 15 | GET | `/api/v1/customers/me` | Retrieve the authenticated customer's profile. | 200 OK | 401 Unauthorized |
| 16 | PATCH | `/api/v1/customers/me` | Update editable fields in the authenticated customer's profile. | 200 OK | 422 Unprocessable Content |

## Contract conventions

- All routes are versioned under `/api/v1`.
- Collection names are plural nouns; HTTP methods express the action.
- Resource identifiers belong in the path; filters and pagination belong in the query string.
- A successful creation returns `201 Created`, not `200 OK`.
- A successful cancellation with no response body returns `204 No Content`.
- Use `401 Unauthorized` for missing or invalid credentials and `403 Forbidden` for an authenticated caller without permission.
- Use `404 Not Found` when the requested resource does not exist or is not visible to the caller.
- Use `409 Conflict` when an operation conflicts with the resource's current state.
- Use `422 Unprocessable Content` when the request is well-formed but its values fail business validation.
- Keep error response bodies consistent, and ensure the HTTP status agrees with the body.

## Example request: create an order

```http
POST /api/v1/orders HTTP/1.1
Host: localhost:5000
Content-Type: application/json
Accept: application/json
Authorization: Bearer <access-token>

{
  "restaurantId": 14,
  "area": "Bole",
  "items": [
    { "menuItemId": 7, "qty": 2 }
  ],
  "paymentMethod": "TeleBirr"
}
```

## Example successful response

```http
HTTP/1.1 201 Created
Content-Type: application/json
Location: /api/v1/orders/91

{
  "id": 91,
  "status": "Placed",
  "totalEtb": 530.50
}
```

> This is an endpoint design proposal based on the Day 51 reading sheet. Confirm business rules, such as who may update order status and which order states can be cancelled, against the full capstone requirements before implementation.
