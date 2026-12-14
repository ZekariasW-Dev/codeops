# Exercise 4 — Write an HTTP Request to Create an Order

```http
POST /api/v1/orders HTTP/1.1
Host: api.addiseats.et
Content-Type: application/json
Accept: application/json
Authorization: Bearer <access-token>

{
    "restaurantId": 14,
    "area": "Bole",
    "items": [
        {
            "menuItemId": 7,
            "qty": 2
        }
    ],
    "paymentMethod": "TeleBirr"
}
```

## Explanation

- `POST` creates a new order.
- `/api/v1/orders` identifies the orders resource.
- `Host` identifies the API server.
- `Content-Type` says the request body is JSON.
- `Accept` says the client wants a JSON response.
- `Authorization` carries the user's access token.
- `restaurantId` identifies restaurant 14.
- `area` is Bole.
- `menuItemId` identifies menu item 7.
- `qty` requests two portions.
- `paymentMethod` specifies TeleBirr.
