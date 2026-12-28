using System;
using System.Collections;
using System.IO;
using System.Reflection;

internal static class V87RuntimeProbe
{
    private static int Main(string[] args)
    {
        try
        {
            var assembly = Assembly.Load(File.ReadAllBytes(args[0]));
            var flags = BindingFlags.Static | BindingFlags.NonPublic | BindingFlags.Public;
            var license = assembly.GetType("_dj", true);
            var core = assembly.GetType("_pl", true);
            var ui = assembly.GetType("_LA", true);

            Console.WriteLine("_LA._S=" + ui.GetMethod("_S", flags, null, Type.EmptyTypes, null).Invoke(null, null));
            Console.WriteLine("_dj._OF=" + license.GetMethod("_OF", flags, null, new[] { typeof(string) }, null).Invoke(null, new object[] { "update" }));
            Console.WriteLine("_dj._Lk=" + license.GetProperty("_Lk", flags).GetValue(null, null));
            var key = (byte[])license.GetMethod("_Lf", flags, null, Type.EmptyTypes, null).Invoke(null, null);
            if (key == null)
            {
                Console.WriteLine("_dj._Lf=<null>");
            }
            else
            {
                using (var sha = System.Security.Cryptography.SHA256.Create())
                {
                    var fp = BitConverter.ToString(sha.ComputeHash(key)).Replace("-", "").ToLowerInvariant();
                    Console.WriteLine("_dj._Lf.length=" + key.Length + " fingerprint=" + fp);
                }
            }

            var clArgs = new object[] { null };
            Console.WriteLine("_pl._cl=" + core.GetMethod("_cl", flags).Invoke(null, clArgs) + " msg=" + clArgs[0]);
            try
            {
                core.GetMethod("_Rc", flags, null, Type.EmptyTypes, null).Invoke(null, null);
                Console.WriteLine("_pl._Rc=completed");
            }
            catch (Exception ex)
            {
                Console.WriteLine("_pl._Rc exception=" + (ex is TargetInvocationException && ex.InnerException != null ? ex.InnerException.ToString() : ex.ToString()));
            }

            var getCore = core.GetMethod("_cb", flags, null, new[] { typeof(string) }, null);
            foreach (var name in new[] { "upd.js", "updplan", "cfg", "dl.js", "locres" })
            {
                try
                {
                    var data = (byte[])getCore.Invoke(null, new object[] { name });
                    Console.WriteLine("_pl._cb(" + name + ")=" + (data == null ? "<null>" : data.Length.ToString()));
                }
                catch (Exception ex)
                {
                    Console.WriteLine("_pl._cb(" + name + ") exception=" + (ex.InnerException ?? ex).GetType().FullName + ": " + (ex.InnerException ?? ex).Message);
                }
            }

            try
            {
                var recipes = (IEnumerable)core.GetMethod("_WF", flags, null, Type.EmptyTypes, null).Invoke(null, null);
                if (recipes == null)
                {
                    Console.WriteLine("_pl._WF=<null>");
                }
                else
                {
                    int count = 0;
                    foreach (var recipe in recipes)
                    {
                        var pair = (byte[][])recipe;
                        Console.WriteLine("recipe[" + count + "]=" + pair[0].Length + "->" + pair[1].Length);
                        count++;
                    }
                    Console.WriteLine("_pl._WF count=" + count);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("_pl._WF exception=" + (ex.InnerException ?? ex).ToString());
            }

            try
            {
                var gArgs = new object[] { null };
                var generated = (byte[])core.GetMethod("_zD", flags).Invoke(null, gArgs);
                Console.WriteLine("_pl._zD=" + (generated == null ? "<null>" : generated.Length.ToString()) + " msg=" + gArgs[0]);
            }
            catch (Exception ex)
            {
                Console.WriteLine("_pl._zD exception=" + (ex.InnerException ?? ex).ToString());
            }

            try
            {
                var qArgs = new object[] { "zh_CN", "ja_JP", null };
                var ok = core.GetMethod("_Ql", flags).Invoke(null, qArgs);
                Console.WriteLine("_pl._Ql=" + ok + " msg=" + qArgs[2]);
            }
            catch (Exception ex)
            {
                Console.WriteLine("_pl._Ql exception=" + (ex.InnerException ?? ex).ToString());
            }

            try
            {
                var rArgs = new object[] { "en-US", null };
                var ok = core.GetMethod("_Rk", flags).Invoke(null, rArgs);
                Console.WriteLine("_pl._Rk=" + ok + " msg=" + rArgs[1]);
            }
            catch (Exception ex)
            {
                Console.WriteLine("_pl._Rk exception=" + (ex.InnerException ?? ex).ToString());
            }
            return 0;
        }
        catch (Exception ex)
        {
            Console.WriteLine("probe exception=" + ex);
            return 1;
        }
    }
}
