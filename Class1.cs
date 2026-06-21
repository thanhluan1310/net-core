namespace MyCSharpLib;
using System.Runtime.InteropServices;

public class MyClass {
    [UnmanagedCallersOnly(EntryPoint = "Hello1")]
    public static void AddNumbersCSharp(int a, int b) {
        Console.WriteLine ("Start small. Ship something.");
        // return a + b;?
    }
}
