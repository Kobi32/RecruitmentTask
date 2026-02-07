# Order Processing System

A .NET 10 console application that demonstrates asynchronous order processing

## Project Overview
**Processes multiple orders asynchronously**

### Architecture Components
- **Services**: OrderService - handles business logic for order processing
- **Repositories**: OrderRepository - data access layer for order retrieval
- **Logging**: ConsoleLogger with LogLevel configuration
- **Configuration**: AppSettings with JSON-based configuration support
- **Dependency Injection**: DIServiceContainer for centralized service registration

## How to Run

### Prerequisites
- .NET 10 SDK installed

### Setup & Execution

1. **Navigate to project directory:**
2. **Restore dependencies:**
3. **Run the application:**

## Configuration

The application uses `appsettings.json` for configuration:


### Bonus Task completed:
1. Asynchronous Processing
4. Unit Tests
5. Configuration via appsettings.json