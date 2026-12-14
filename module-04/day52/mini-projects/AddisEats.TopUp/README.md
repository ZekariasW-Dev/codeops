# AddisEats.TopUp — TeleBirr Top-Up Calculator

A console application that processes five customer top-ups in one run.

## Run

```powershell
dotnet run
```

## Features

- Collects five customer names, networks, and ETB top-up amounts.
- Accepts Ethio Telecom and Safaricom.
- Rejects non-numeric amounts, zero, negative values, and values above 5,000 ETB.
- Applies a 5% Ethio Telecom bonus and a 3% Safaricom bonus using a switch expression.
- Adds another 20 ETB when the top-up is at least 1,000 ETB.
- Prints aligned customer rows and a grand total.

All money calculations use `decimal`.
