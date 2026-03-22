# Introduction
The Register Allocator is a module that can be use as the basis for a custom
register allocator module. Note that register allocation is an NP complete
problem and therefore this module is only designed to offer a solution but not
the best solution.

The module expect you to provide a random number generator and based on this it
will generate a valid solution. This allows the user to add their own metaheuristic
on the top of the allocator

# Multiple set of registers
If the target CPU has multiple sets of registers with different purposes (for
instance FP / INT dedicated registers) each set needs to go through their own
allocator.

# Register spilling
This module does not perform register spilling. We recomand that you first use this
module to shrink the number of register used and then use spilling for any extra register
used.

# Usage

The following code shows how the register allocator is intended to be used:
``` csharp
Runic.Algorithms.RegisterAllocator allocator = new MyRegisterAllocator();
// Source program:
// I1 = I2 + I3
// I1 = I1 + I2
// I4 = I1 + I3
// I4 = I4 + I1
allocator.AddInterference(2, 3);
allocator.AddInterference(1, 2);
allocator.AddInterference(1, 3);
allocator.AddInterference(4, 1);
// Result (depends on your random and seed):
// I2 = R0
// I3 = R1
// I1 = R2
// I4 = R0
var result = allocator.AllocateRegisters();

foreach (var kv in result)
{
    Console.WriteLine($"r{kv.Key} = r{kv.Value}");
}

class MyRegisterAllocator : Runic.Algorithms.RegisterAllocator
{
    Random _random = new Random();
    public override uint NextRandomValue()
    {
        return (uint)_random.Next();
    }
}
```
