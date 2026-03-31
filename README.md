# ❤️ Heart Rate Calculator (C#)

![.NET](https://img.shields.io/badge/.NET-ConsoleApp-blue)
![Language](https://img.shields.io/badge/C%23-Programming-green)
![Status](https://img.shields.io/badge/Status-Complete-brightgreen)

A C# console application that calculates a user's **age**, **maximum heart rate**, and **target heart rate range** based on their birth year.

---

## 📸 Example Output

![Heart Rate Output](Images/heartrate-output.png)

---

## 📌 Features

- 🧑 Accepts user input (name and birth year)
- ❤️ Calculates age using the current year
- 🧮 Computes:
  - Maximum heart rate
  - Minimum target heart rate (50%)
  - Maximum target heart rate (85%)
- 🖥️ Clean console-based user interaction
- 🧱 Demonstrates core C# fundamentals:
  - Classes and objects (OOP)
  - Methods and encapsulation
  - Input parsing and arithmetic operations

---

## 🧠 Algorithm Overview

This application follows a structured, object-oriented approach to calculate heart rate metrics based on the user’s birth year.

- The user inputs their name and birth year.
- The program creates a `HeartRate` object using the birth year.
- Age is calculated using the current system year.
- Maximum heart rate is computed using the formula `220 - age`.
- Target heart rate range is calculated as 50%–85% of the maximum heart rate.
- Results are formatted and displayed to the user.

---

## ▶️ Getting Started

### Prerequisites

* .NET SDK installed
* Visual Studio or compatible IDE

### Run the App

```bash
dotnet build
dotnet run
```

Or in Visual Studio:

* Open the `.sln` file
* Press `F5` to run

---

## 💻 Example Run

```text
========== Target Heart-Rate Calculator ==========

Answer the following questions to determine
your safe heart rate for exercising.

What is your name? John
What is your birth year? 2000

Heart Rate Information for John:
Age: 26 years old.
Maximum heart rate: 194 beats/minute.
Minimum target heart rate: 97 beats/minute.
Maximum target heart rate: 164 beats/minute.

==================================================
```

---

## 📁 Project Structure

```text
HeartRateCalculator/
│
├── HeartRateCalculator.sln
├── HeartRateCalculator/
│   ├── HeartRateTest.cs
│   ├── HeartRate.cs
│   ├── HeartRateCalculator.csproj
│   
├── Images/
│   └── heartrate-output.png
```

---

## ⚠️ Limitations

* Assumes valid numeric input
* No input validation implemented

---

## 🚀 Future Improvements

* [ ] Add input validation
* [ ] Loop for multiple calculations
* [ ] Convert to GUI (WinForms or WPF)
* [ ] Add unit testing

---

## 🔗 Repository

https://github.com/Austin-J-Phillips/HeartRateCalculator

---

## 📜 License

This project is open-source and available for educational use.

---

## 👤 Author

Austin Phillips
C# Developer (Learning & Building Projects)