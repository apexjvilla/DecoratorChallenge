Decorator Pattern Implementation – Solution
---

Find decorator pattern documentation [here](https://refactoring.guru/es/design-patterns/decorator/csharp/example)


## Overview

This solution applies the Decorator Pattern to extend the behavior of an existing IDataRepository implementation without modifying its original code.

The goal was to add caching functionality to a slow data source while keeping the system open for extension and closed for modification, following the Open/Closed Principle.

## Architecture

The design consists of the following components:

1. IDataRepository   
    Defines the contract for retrieving data asynchronously.

2. SlowDataRepository   
    Concrete implementation that simulates a slow database call.

3. DataRepositoryDecorator (abstract)   
    Base decorator class that implements IDataRepository and wraps another IDataRepository instance.
    This class centralizes delegation logic and allows future decorators to extend behavior without duplicating code.

4. CachingDataRepository   
    Concrete decorator that adds in-memory caching using a Dictionary.
    If the requested ID exists in cache, it returns the cached value.
    Otherwise, it delegates the call to the inner repository and stores the result.

5. LoggingDataRepository   
    Concrete decorator that logs execution flow before and after the data retrieval call.
    This demonstrates how multiple decorators can be layered.

## How It Works

The repository is composed dynamically in Program.cs by wrapping the base implementation with decorators:

LoggingDataRepository
   -> CachingDataRepository
       -> SlowDataRepository

Each decorator adds behavior while preserving the original interface contract.

Benefits of This Approach

- No modification of existing code (Open/Closed Principle).
- Flexible composition of behaviors at runtime.
- Clear separation of responsibilities:
   - SlowDataRepository handles data retrieval.
   - CachingDataRepository handles caching.
   - LoggingDataRepository handles logging.
- Easy extensibility (additional decorators such as metrics, retry, validation can be added without altering existing classes).

Execution Flow Example

First call:
- Logging starts.
- Caching checks the dictionary.
- SlowDataRepository is invoked (simulated delay).
- Result is cached.
- Logging ends.

Second call (same ID):
- Logging starts.
- Caching returns stored value immediately.
- SlowDataRepository is not executed.
- Logging ends.

## Conclusion

This implementation demonstrates how the Decorator Pattern enables clean architectural extension of behavior while maintaining a stable and testable core design.
