# 🎬 Cinema Ticket Booking System (C# Console App)

A simple Object-Oriented Programming (OOP) project built using **C# and .NET**.  
This console application simulates a cinema ticket booking system with ticket management, searching, statistics, and discount calculation.

---

## 📌 Features

- 🎟 Create multiple tickets dynamically using `List<T>`
- 🔎 Search ticket by movie name (Indexer overloading)
- 📊 Track total tickets sold (Static members)
- 💰 Apply group discount logic
- 🧮 Calculate price after tax (Computed property)
- 🏷 Generate booking references
- 🪑 Seat management using `struct`
- 🧱 Clean OOP principles (Encapsulation, Constructors, Indexers, Static Members)

---

## 🏗 Project Structure

```
CinemaApp
│
├── CinemaItems
│   ├── Cinema.cs
│   └── BookHelper.cs
│
├── TicketsItems
│   ├── Ticket.cs
│   ├── Seat.cs
│   └── TicketType.cs
│
└── Program.cs
```

---

## 🧠 OOP Concepts Used

### ✅ Encapsulation

```csharp
public decimal Price
{
    get { return _price; }
    set
    {
        if (value > 0)
            _price = value;
    }
}
```

---

### ✅ Indexers (Overloading)

Search by index:

```csharp
cinema[0];
```

Search by movie name:

```csharp
cinema["Inception"];
```

---

### ✅ Static Members

Track total tickets:

```csharp
Ticket.GetTotalTicketsSold();
```

Generate booking reference:

```csharp
BookHelper.GenerateBookingReference();
```

---

### ✅ Computed Property

```csharp
public decimal PriceAfterTax => Price + (Price * 0.14m);
```

---

### ✅ Struct Usage

```csharp
public struct Seat
{
    public char row { get; set; }
    public int chair { get; set; }
}
```

---

## 💰 Discount Logic

If number of tickets ≥ 5 → 10% discount applied:

```csharp
BookHelper.CalcGroupDiscount(numberOfTickets, pricePerTicket);
```

---

## ▶️ How to Run

1. Clone the repository  
2. Open in Visual Studio  
3. Build and run the project  
4. Enter ticket details via console  

---

## 📊 Example Output

```
========== Ticket Booking ==========
Enter Movie Name: Inception
Enter Ticket Type (0 = Standard, 1 = VIP, 2 = IMAX): 2
Enter Seat Row (A-Z): B
Enter Seat Number: 5
Enter Price: 100

-> Ticket Added Successfully :)

========== All Tickets ==========
Ticket #1 | Inception | IMAX | Seat: B-5 | Price: 100 EGP | After Tax: 114 EGP
```

---

## 🚀 Future Improvements

- Separate UI layer from business logic (Single Responsibility Principle)
- Add RemoveTicket() functionality
- Add revenue statistics
- Convert to ASP.NET Core Web API
- Add database support (SQL Server)
- Implement Repository Pattern

---

## 🧑‍💻 Author

**Osama Hamdy**  
Aspiring Backend Developer  
Focused on OOP, Data Structures, and .NET Development.

---

## 📈 Why This Project Matters

This project demonstrates:

- Strong understanding of Object-Oriented Programming
- Proper use of collections instead of fixed arrays
- Clean coding practices
- Backend-oriented design thinking
