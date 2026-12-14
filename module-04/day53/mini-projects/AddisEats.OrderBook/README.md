# AddisEats.OrderBook — The Addis Eats Order Book

A console application that holds menu items, places orders, and reports on orders using LINQ.

## Run

```powershell
dotnet run
```

## Features

- `MenuItem` and `OrderLine` records.
- `Order` class with customer, delivery area, order lines, and computed total.
- `OrderBook` class backed by `List<Order>`.
- Orders for an area, sorted by total descending.
- Total ETB revenue.
- Busiest category; returns `null` when there are no order lines.
- Paging with five orders per page.
- Rejects non-positive menu prices and order quantities.

All money values use `decimal`. LINQ is used for the order-book queries.
