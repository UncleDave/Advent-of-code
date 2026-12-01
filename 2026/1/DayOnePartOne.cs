#!/usr/bin/env dotnet

#:include ../Helpers.cs

const bool useExample = false;
const string inputFile = useExample ? "example.txt" : "input.txt";

var input = await Helpers.ReadLinesFromFileAsync(inputFile);

var output = input
    .Aggregate(new Dictionary<string, uint>(), (acc, next) =>
    {
        acc[next] = acc.TryGetValue(next, out var value) ? value + 1 : 1;
        return acc;
    })
    .OrderByDescending(x => x.Value)
    .Take(3)
    .Select(x => int.Parse(x.Key))
    .Aggregate(1, (acc, next) => acc * next);

Console.WriteLine(output);
