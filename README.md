# Banking Kata

A simple bank account application developed in C# 

## Features

• Deposits increase the account balance. 
• Withdrawals decrease the account balance. 
• Every transaction must be recorded with its date and amount. 
• The statement must include the balance after each transaction. 
• Transactions must appear from newest to oldest. 
• Persistence is not required; an in-memory implementation is sufficient.

## Example Statement

DATE | AMOUNT | BALANCE  
14/01/2026 | -500 | 2500  
13/01/2026 | 2000 | 3000  
10/01/2026 | 1000 | 1000  

## Technical Approach

The solution was developed incrementally:

1. Write Interface
2. Implement the code required and test unitaire (TDD)
3. Refactor when necessary

Several concepts have been highlighted:

- Dependency injection
- The principle of encapsulation to reduce coupling between projects
- Separation of responsibilities (Single Responsibility Principle)

## Technologies

- C#
- .NET
- xUnit
- Moq

## Running the Tests

Run the following command from the solution directory:
dotnet test

## Check Coverage Code
using "Fine Code Coverage" to see Code Coverage
