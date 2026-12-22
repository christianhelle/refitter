using System;
using System.Text.Json;
using GeneratedCode;

if (JsonSerializer.IsReflectionEnabledByDefault)
{
    Console.Error.WriteLine("Reflection-backed JSON serialization is still enabled.");
    Environment.Exit(10);
}

const string json = "{\"type\":\"Dog\",\"name\":\"Fido\",\"breed\":\"Collie\"}";

var animal = JsonSerializer.Deserialize(json, AnimalsApiSerializerContext.Default.Animal);
var dog = animal as Dog;
if (dog is null)
{
    Console.Error.WriteLine($"Expected Dog but got {animal?.GetType().FullName ?? "null"}.");
    Environment.Exit(11);
}

if (dog.Name != "Fido" || dog.Breed != "Collie")
{
    Console.Error.WriteLine($"Unexpected values after deserialize: {dog.Name}|{dog.Breed}");
    Environment.Exit(12);
}

var roundTrip = JsonSerializer.Serialize<Animal>(dog, AnimalsApiSerializerContext.Default.Animal);
if (!roundTrip.Contains("\"type\":\"Dog\"", StringComparison.Ordinal) ||
    !roundTrip.Contains("\"breed\":\"Collie\"", StringComparison.Ordinal))
{
    Console.Error.WriteLine($"Round-trip JSON lost derived data: {roundTrip}");
    Environment.Exit(13);
}

var clone = JsonSerializer.Deserialize(roundTrip, AnimalsApiSerializerContext.Default.Animal);
var clonedDog = clone as Dog;
if (clonedDog is null || clonedDog.Breed != "Collie")
{
    Console.Error.WriteLine($"Round-trip deserialize failed: {clone?.GetType().FullName ?? "null"}.");
    Environment.Exit(14);
}