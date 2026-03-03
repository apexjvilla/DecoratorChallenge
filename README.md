# Decorator Pattern Implementation

## Problem

You are given an IDataRepository interface that simply gets data. 

You have a "real" implementation, SlowDataRepository, which simulates a slow database call. 

Your task is to implement the Decorator Pattern to add caching functionality. 

Create a CachingDataRepository decorator that wraps an IDataRepository. 

This decorator should cache the results of GetData in memory (a simple Dictionary is fine) and return the cached data on subsequent calls for the same ID. 
 
## Starter Code: 

```C#

public interface IDataRepository 
{ 
    Task<string> GetDataAsync(int id); 
} 
 
// This simulates a slow database call 
public class SlowDataRepository : IDataRepository 
{ 
    public async Task<string> GetDataAsync(int id) 
    { 
        await Task.Delay(1000); // Simulate network latency 
        return $"Data for {id}"; 
    } 
} 
 
 ```

