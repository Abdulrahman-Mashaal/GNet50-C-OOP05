# Assignment 05 – Theoretical Questions

## Q1. Object Copying

**a) What happens when you assign one object variable to another object variable?**

When you assign one object variable to another in C#, the reference to the object is copied, not the actual object. As a result, both variables refer to the same object in memory.

**b) Does assigning one object to another create a new object? Explain.**

No, assigning one object variable to another does not create a new object. It only copies the reference to the existing object. Therefore, modifying the object through either variable affects the same underlying object.

**c) What is the difference between copying an object and copying its reference?**

- **Copying a reference:** Both variables point to the same object in memory. Changes made through one variable are visible through the other.
- **Copying an object:** A new independent object is created with copied data. Changes to the new object do not necessarily affect the original object, depending on the copying strategy used.

## Q2. Shallow Copy vs Deep Copy

**a) What is a Shallow Copy?**

A Shallow Copy creates a new object and copies all value-type fields. However, for reference-type fields, it copies only the references, meaning that both the original and copied objects share the same referenced objects.

**b) What is a Deep Copy?**

A Deep Copy creates a completely independent copy of an object, including new instances of its nested reference-type objects. Changes made to the copied object do not affect the original object.

**c) What happens to reference-type members when a Shallow Copy is created?**

The references are copied rather than the actual referenced objects. Therefore, both the original and copied objects point to the same nested objects. Any modifications to those shared objects will be reflected in both copies.

**d) What happens to reference-type members when a Deep Copy is created?**

New instances of the referenced objects are created and assigned to the copied object. This ensures that the original and copied objects have independent references and can be modified separately.

**e) Give one situation where Deep Copy would be safer than Shallow Copy.**

Deep Copy is safer when an object contains mutable reference-type members that must be modified independently.

For example, in a delivery management system, a Shipment object contains a DeliveryAddress object. If we create a copy of a shipment and want to change its delivery address without affecting the original shipment, Deep Copy is the appropriate approach.

## Q3. Static Members

**a) What is a static field, and how is it different from an instance field?**

A static field belongs to the class itself rather than to individual objects. It is shared among all instances of that class, meaning that all objects access and modify the same field.

In contrast, an instance field belongs to a specific object, and each object maintains its own separate copy of that field.

**b) What is a static method? Can a static method directly access instance members?**

A static method is a method that belongs to the class rather than to a specific object. It can be called directly using the class name without creating an instance.

A static method cannot directly access instance members because instance members require an object reference. However, it can access static members directly.

**c) What is a static constructor, and when is it executed?**

A static constructor is a special constructor used to initialize static fields or perform other one-time initialization tasks for a class.

It is executed automatically by the runtime before the class is first used, either when the first instance is created or when a static member is accessed, whichever happens first.

A static constructor cannot be called manually and is executed only once during the application's lifetime for that type.

**d) What is a static class? Can you create an object from a static class?**

A static class is a class declared using the `static` keyword. It is designed to contain only static members and provides functionality that does not depend on creating individual objects.

No, you cannot create an instance of a static class. Its members are accessed directly through the class name.

Static classes are commonly used to group related utility or helper methods.

## Q4. Extension Methods

**a) What is an Extension Method?**

An Extension Method is a special static method that allows developers to add new functionality to an existing type without modifying its original source code or creating a derived class.

It can be called using instance-method syntax, making the code more readable and convenient.

**b) What keyword must be used in the first parameter of an extension method?**

The `this` keyword must be used in the first parameter to specify the type that the extension method extends.

For example:

```csharp
public static string GetSummary(this Shipment shipment)
{
    return shipment.TrackingCode;
}
```

**c) Where must an extension method be declared?**

An extension method must be declared inside a non-nested, non-generic static class, and the extension method itself must be static.

**d) Can an extension method access private members of the class it extends?**

No, an extension method cannot directly access private or protected members of the extended class because it is defined outside that class.

It can access public members and other members that are accessible within its declaration context.

## Q5. Partial Classes and Partial Methods

**a) What is a Partial Class?**

A Partial Class is a class whose definition can be split across multiple files. Each part is declared using the `partial` keyword, and the compiler combines all parts into a single class during compilation.

This allows developers to organize large classes into separate files while maintaining the same class functionality.

**b) Why would a developer split one class into multiple files?**

Developers split a class into multiple files to improve code organization, readability, and maintainability.

It is especially useful when a class contains multiple responsibilities or when different developers need to work on separate parts of the same class.

For example, in a delivery management system, the `Shipment` class can be divided into:
- `Shipment.cs`: Contains the main properties, constructor, and shipment-related functionality.
- `Shipment.Tracking.cs`: Contains tracking-related properties and methods.

**c) What is a Partial Method?**

A Partial Method is a method declared in one part of a partial class and implemented in another part of the same class.

It allows developers to define optional method behavior while keeping the class organized across multiple files.

For example:

```csharp
// Declaration
partial void OnTrackingStatusChanged(string newStatus);

// Implementation
partial void OnTrackingStatusChanged(string newStatus)
{
    Console.WriteLine($"Tracking status changed to: {newStatus}");
}
```

**d) What happens if a declared partial method has no implementation?**

For the traditional partial method form used in this assignment (returning `void` with no explicit accessibility modifier), the implementation is optional.

If no implementation is provided, the compiler removes the method declaration and all calls to it during compilation. Therefore, no runtime execution occurs and no error is generated.