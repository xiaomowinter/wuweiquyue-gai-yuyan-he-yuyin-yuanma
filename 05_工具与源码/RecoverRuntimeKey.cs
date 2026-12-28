using System;
using System.IO;
using System.Reflection;
using System.Security.Cryptography;
using System.Text;

internal static class RecoverRuntimeKey
{
    private static int Main(string[] args)
    {
        if (args.Length != 4)
        {
            Console.Error.WriteLine("usage: RecoverRuntimeKey <v87-assembly> <response.json> <token.txt> <output-key.bin>");
            return 2;
        }
        try
        {
            var asm = Assembly.Load(File.ReadAllBytes(args[0]));
            var type = asm.GetType("_dj", true);
            var flags = BindingFlags.Static | BindingFlags.NonPublic | BindingFlags.Public;
            var response = File.ReadAllText(args[1], Encoding.UTF8);
            var token = File.ReadAllText(args[2], Encoding.UTF8).Trim();
            var ic = type.GetMethod("_Ic", flags, null, new[] { typeof(string), typeof(string) }, null);
            if (ic == null) throw new MissingMethodException("_dj._Ic(string,string)");
            ic.Invoke(null, new object[] { response, token });
            var field = type.GetField("_5I", flags);
            var key = field == null ? null : field.GetValue(null) as byte[];
            if (key == null || key.Length != 32) throw new InvalidOperationException("Runtime key was not recovered (length=" + (key == null ? "null" : key.Length.ToString()) + ").");
            File.WriteAllBytes(args[3], key);
            File.WriteAllText(args[3] + ".b64", Convert.ToBase64String(key), Encoding.ASCII);
            using (var sha = SHA256.Create())
            {
                var fp = BitConverter.ToString(sha.ComputeHash(key)).Replace("-", "").ToLowerInvariant();
                Console.WriteLine("runtime_key_length=" + key.Length);
                Console.WriteLine("runtime_key_fingerprint_sha256=" + fp);
            }
            return 0;
        }
        catch (Exception ex)
        {
            if (ex is TargetInvocationException && ex.InnerException != null) Console.Error.WriteLine(ex.InnerException.GetType().FullName + ": " + ex.InnerException.Message);
            else Console.Error.WriteLine(ex.GetType().FullName + ": " + ex.Message);
            return 1;
        }
    }
}
