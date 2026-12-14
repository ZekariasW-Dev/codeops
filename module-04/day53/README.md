# Module 04 — Day 53

Day 53 contains eight C# exercises and the Addis Eats Order Book mini-project.

## Structure

```text
day53/
├── README.md
├── exercises/
│   └── AddisEats.Exercises/
│       ├── AddisEats.Exercises.csproj
│       ├── Program.cs
│       └── Catalog/
│           ├── Exercise01DeliveryFee.cs
│           ├── Exercise02DescribeOverloads.cs
│           ├── Restaurant.cs
│           ├── CustomerRecord.cs
│           ├── CustomerClass.cs
│           ├── Order.cs
│           ├── Exercise05LinqQueries.cs
│           ├── IDiscountPolicy.cs
│           ├── DiscountPolicies.cs
│           ├── DiscountCalculator.cs
│           └── Exercise07ExceptionHandling.cs
└── mini-projects/
    └── AddisEats.OrderBook/
        ├── AddisEats.OrderBook.csproj
        ├── Program.cs
        ├── Models/
        ├── Services/
        └── README.md
```

## Run the exercises

```powershell
cd exercises/AddisEats.Exercises
dotnet run
```

## Run the mini-project

```powershell
cd mini-projects/AddisEats.OrderBook
dotnet run
```

Exercise 2 documents the compiler error from an overload that differs only by return type. That invalid declaration is kept out of the compiled project so the remaining exercises can build.
