using System;
using System.Linq;
using dnlib.DotNet;
using dnlib.DotNet.Emit;

internal static class InspectV87
{
    private static int Main(string[] args)
    {
        var module = ModuleDefMD.Load(args[0]);
        Console.WriteLine("Module: " + module.FullName);
        Console.WriteLine("EntryPoint: " + (module.EntryPoint == null ? "null" : module.EntryPoint.FullName));
        var decryptors = module.GlobalType.Methods.Where(m => m.IsStatic && m.GenericParameters.Count == 1 && m.MethodSig != null && m.MethodSig.Params.Count == 1 && m.MethodSig.Params[0].ElementType == ElementType.I4 && m.MethodSig.RetType.ElementType == ElementType.MVar).ToList();
        Console.WriteLine("Generic string decryptors: " + decryptors.Count);
        foreach (var m in decryptors)
            Console.WriteLine("  " + m.MDToken + " " + m.Name);
        Console.WriteLine("Resources:");
        foreach (var r in module.Resources)
            Console.WriteLine("  " + r.Name + " " + r.ResourceType);
        Console.WriteLine("Types: " + module.Types.Count);
        foreach (var t in module.Types)
            if (t.Name != "<Module>")
                Console.WriteLine("  " + t.FullName);
        return 0;
    }
}
