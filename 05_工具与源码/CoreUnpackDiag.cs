using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Security.Cryptography;
using System.Text;

internal static class CoreUnpack
{
    private static readonly string AuthKeyB64 = "Fgv+VYwOIta09bD8wB8erOAsP+u2/8T3yzixZxgTuU4=";
    private static readonly string CoreKeyB64 = "rHWXgPWYqKdGH97f/KhzKHlCIGlHDnPK7TnYQepK1Tw=";
    private static readonly string RuntimeKeyB64 = "uF2/X6owB9lHq9m3h6hqG0aE0pY9m0mD4lBqf7Cz8sI=";

    private static byte[] Concat(byte[] a, byte[] b)
    {
        var r = new byte[a.Length + b.Length];
        Buffer.BlockCopy(a, 0, r, 0, a.Length);
        Buffer.BlockCopy(b, 0, r, a.Length, b.Length);
        return r;
    }

    private static byte[] Sha256(byte[] data)
    {
        using (var sha = SHA256.Create())
            return sha.ComputeHash(data);
    }

    private static byte[] Derive(byte[] key, string label)
    {
        return Sha256(Concat(key, Encoding.UTF8.GetBytes("ACLOS|Voice|v71|" + label)));
    }

    private static byte[] AesDecrypt(byte[] key, byte[] iv, byte[] data)
    {
        using (var aes = Aes.Create())
        {
            aes.KeySize = 256;
            aes.BlockSize = 128;
            aes.Mode = CipherMode.CBC;
            aes.Padding = PaddingMode.PKCS7;
            aes.Key = key;
            aes.IV = iv;
            using (var transform = aes.CreateDecryptor())
                return transform.TransformFinalBlock(data, 0, data.Length);
        }
    }

    private static byte[] AesEncrypt(byte[] key, byte[] iv, byte[] data)
    {
        using (var aes = Aes.Create())
        {
            aes.KeySize = 256;
            aes.BlockSize = 128;
            aes.Mode = CipherMode.CBC;
            aes.Padding = PaddingMode.PKCS7;
            aes.Key = key;
            aes.IV = iv;
            using (var transform = aes.CreateEncryptor())
                return transform.TransformFinalBlock(data, 0, data.Length);
        }
    }

    private static string Hex(byte[] data)
    {
        return BitConverter.ToString(data).Replace("-", "").ToLowerInvariant();
    }

    private static int Main(string[] args)
    {
        try
        {
            return RunImpl(args);
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine(ex.GetType().FullName + ": " + ex.Message);
            return 1;
        }
    }

    private static int RunImpl(string[] args)
    {
        if (args.Length < 2)
        {
            Console.WriteLine("usage: CoreUnpack <core.dat> <output-dir> [runtime-key-base64]");
            return 2;
        }

        byte[] outer = File.ReadAllBytes(args[0]);
        string outDir = args[1];
        byte[] runtimeKey = Convert.FromBase64String(args.Length >= 3 ? args[2] : RuntimeKeyB64);
        if (runtimeKey.Length != 32)
            throw new InvalidOperationException("Runtime key must be 32 bytes.");
        Directory.CreateDirectory(outDir);

        if (outer.Length < 4 + 4 + 16 + 32 + 4 || Encoding.ASCII.GetString(outer, 0, 4) != "VCR2")
            throw new InvalidOperationException("Not a VCR2 container.");
        int pos = 8;
        byte[] iv = new byte[16];
        Buffer.BlockCopy(outer, pos, iv, 0, iv.Length); pos += iv.Length;
        byte[] mac = new byte[32];
        Buffer.BlockCopy(outer, pos, mac, 0, mac.Length); pos += mac.Length;
        int cipherLen = BitConverter.ToInt32(outer, pos); pos += 4;
        byte[] cipher = new byte[cipherLen];
        Buffer.BlockCopy(outer, pos, cipher, 0, cipherLen);

        byte[] coreKey = Convert.FromBase64String(CoreKeyB64);
        byte[] authKey = Convert.FromBase64String(AuthKeyB64);
        using (var hmac = new HMACSHA256(authKey))
        {
            byte[] check = hmac.ComputeHash(Concat(iv, cipher));
            if (!Equal(check, mac))
                throw new InvalidOperationException("Outer HMAC mismatch.");
        }
        byte[] inner = AesDecrypt(coreKey, iv, cipher);
        if (inner.Length < 8 || Encoding.ASCII.GetString(inner, 0, 4) != "VCR2")
            throw new InvalidOperationException("Not an inner VCR2 package.");

        int offset = 4;
        int count = BitConverter.ToInt32(inner, offset); offset += 4;
        byte[] encKey = Derive(runtimeKey, "inner");
        byte[] macKey = Derive(runtimeKey, "imac");
        var listing = new StringBuilder();
        for (int i = 0; i < count; i++)
        {
            int nameLen = BitConverter.ToUInt16(inner, offset); offset += 2;
            string name = Encoding.UTF8.GetString(inner, offset, nameLen); offset += nameLen;
            byte type = inner[offset++];
            int len = BitConverter.ToInt32(inner, offset); offset += 4;
            byte[] data = new byte[len];
            Buffer.BlockCopy(inner, offset, data, 0, len); offset += len;

            byte[] plain = data;
            if (type == 1)
            {
                if (data.Length < 4 + 16 + 32 || Encoding.ASCII.GetString(data, 0, 4) != "VKR1")
                    throw new InvalidOperationException("Bad VKR1 entry: " + name);
                byte[] entryIv = new byte[16];
                Buffer.BlockCopy(data, 4, entryIv, 0, 16);
                byte[] entryMac = new byte[32];
                Buffer.BlockCopy(data, 20, entryMac, 0, 32);
                byte[] entryCipher = new byte[data.Length - 52];
                Buffer.BlockCopy(data, 52, entryCipher, 0, entryCipher.Length);
                using (var hmac = new HMACSHA256(macKey))
                {
                    byte[] check = hmac.ComputeHash(Concat(entryIv, entryCipher));
                    if (!Equal(check, entryMac))
                        throw new InvalidOperationException("Inner HMAC mismatch: " + name);
                }
                plain = AesDecrypt(encKey, entryIv, entryCipher);
            }

            string safe = name.Replace('/', Path.DirectorySeparatorChar).Replace('\\', Path.DirectorySeparatorChar);
            string target = Path.Combine(outDir, safe);
            Directory.CreateDirectory(Path.GetDirectoryName(target));
            File.WriteAllBytes(target, plain);
            listing.AppendLine(name + "\t" + type + "\t" + plain.Length + "\t" + Hex(Sha256(plain)));

            if (name == "locres")
                ExtractLcrs(plain, Path.Combine(outDir, "locres_entries"));
        }

        File.WriteAllText(Path.Combine(outDir, "manifest.tsv"), listing.ToString(), Encoding.UTF8);
        Console.WriteLine("Decrypted " + count + " entries to " + outDir);
        return 0;
    }

    private static void ExtractLcrs(byte[] lcrs, string outDir)
    {
        if (Encoding.ASCII.GetString(lcrs, 0, 4) != "LCRS")
            throw new InvalidOperationException("Not an LCRS container.");
        int offset = 8;
        int count = BitConverter.ToInt32(lcrs, offset); offset += 4;
        for (int i = 0; i < count; i++)
        {
            int keyLen = BitConverter.ToUInt16(lcrs, offset); offset += 2;
            string key = Encoding.UTF8.GetString(lcrs, offset, keyLen); offset += keyLen;
            int len = BitConverter.ToInt32(lcrs, offset); offset += 4;
            byte[] value = new byte[len];
            Buffer.BlockCopy(lcrs, offset, value, 0, len); offset += len;
            string safe = key.Replace('/', '_').Replace('\\', '_');
            Directory.CreateDirectory(outDir);
            string raw = Path.Combine(outDir, safe + ".gz");
            File.WriteAllBytes(raw, value);
            try
            {
                using (var input = new MemoryStream(value))
                using (var gzip = new GZipStream(input, CompressionMode.Decompress))
                using (var output = new MemoryStream())
                {
                    gzip.CopyTo(output);
                    File.WriteAllBytes(Path.Combine(outDir, safe), output.ToArray());
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("  LCRS entry gzip failed (" + key + "): " + ex.Message);
            }
        }
    }

    private static bool Equal(byte[] a, byte[] b)
    {
        if (a == null || b == null || a.Length != b.Length)
            return false;
        int diff = 0;
        for (int i = 0; i < a.Length; i++)
            diff |= a[i] ^ b[i];
        return diff == 0;
    }
}
