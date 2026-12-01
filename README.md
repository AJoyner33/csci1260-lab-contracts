# CSCI 1260 Lab: Built-In Interfaces

**Name:** (your name)
**Section:** 002
**Track:** A, The Shop (River City Supply), continuing the Shop lab from the inheritance assignment
**Language:** C#

## How to run

```
dotnet run
```

The program writes `count-log.txt` into the folder it runs from. That generated file is committed on purpose as evidence.

## The one question

Record 5 has the same key as record 1 but a different measurement, and this lab calls them equal. That is the right call when a record stands for a physical slot, such as when two clerks count the same slot and the shop only wants one count per slot. It would be a bug if every measurement mattered, such as an audit trail where each clerk's number must be kept, because the set would silently throw the second one away. To switch, I would add `ValueOnHand` to `Equals`, `GetHashCode`, and `CompareTo` together so all three still agree.

## What I did not finish

(Write "Nothing" if the console output matches the expected output.)
