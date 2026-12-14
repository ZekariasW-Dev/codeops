# Exercise 5 — Choose the Correct HTTP Status Codes

| Situation | Status code | Justification |
|---|---:|---|
| (a) A list of restaurants is returned | **200 OK** | The read request succeeded and returned data. |
| (b) An order is created | **201 Created** | A new order resource was created. |
| (c) An order is cancelled and nothing is returned | **204 No Content** | The operation succeeded and has no response body. |
| (d) The `qty` field arrives as `"two"` | **400 Bad Request** | The request contains an incorrectly formatted value. |
| (e) The authentication token has expired | **401 Unauthorized** | The credentials are no longer valid. |
| (f) A courier attempts to edit a menu | **403 Forbidden** | The caller is authenticated but lacks permission. |
| (g) Order 99999 does not exist | **404 Not Found** | The requested resource does not exist. |
| (h) The server code throws an unhandled exception | **500 Internal Server Error** | The server encountered an unexpected error. |

## Important distinctions

- `401`: authentication is missing or invalid.
- `403`: authentication is valid, but permission is insufficient.
- `400`: the request is malformed.
- `422`: the request is well-formed but its values fail semantic or business validation.
- `500`: an unexpected server-side failure occurred.
