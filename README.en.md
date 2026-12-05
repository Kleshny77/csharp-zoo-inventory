# Zoo Animal and Inventory Management

[Русский](README.md) · **English**

A C# console application for keeping track of animals and equipment at Moscow Zoo. It checks animal health on admission, calculates feed consumption, and lists animals eligible for the petting zoo. This is mini-assignment No. 1 for a software design course.

## Structure

- Animals: `Monkey`, `Rabbit`, `Tiger`, and `Wolf` in the `Animal` → `Herbo`/`Predator` hierarchy
- Assets: `Table` and `Computer` in the `Thing` hierarchy
- Interfaces: `IAlive` with the `Food` property, and `IInventory` with the `Number` property
- Veterinary clinic: `VetClinic`
- Zoo management service: `ZooService`

## SOLID

- S: Each class has one responsibility. For example, `VetClinic` handles health checks.
- O: Add a new kind of animal by introducing a class without editing existing code.
- L: Every subclass of `Animal` can stand in for the base class.
- I: `IAlive` and `IInventory` represent distinct responsibilities.
- D: The DI container injects `VetClinic` into the `ZooService` constructor.

## Dependency Injection

The project uses Microsoft.Extensions.DependencyInjection.

## Run

1. Install the .NET 8 SDK.
2. Run this command in a terminal:

   ```
   dotnet run
   ```

3. Follow the prompts in the console.

## Features

- Admit animals with a health check
- Track feed consumption
- List animals eligible for the petting zoo
- Generate animal reports
