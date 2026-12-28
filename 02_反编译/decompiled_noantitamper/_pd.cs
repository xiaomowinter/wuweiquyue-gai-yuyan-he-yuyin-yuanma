using System;
using System.Runtime.CompilerServices;
using System.Text;

internal static class _pd
{
	public static readonly string _gM = _Ge(_003CModule_003E._202D_200C_206E_202C_200D_200E_206F_200B_202A_206B_202E_206B_206A_200F_206E_206F_202E_200D_206C_206B_200F_200E_206A_202B_200B_206A_206F_206B_200F_206C_200D_206B_202C_200B_206C_206C_202D_202E_200C_200C_202E<string>(-1090267709), 90);

	public static readonly string _Rf;

	public static readonly string _qm;

	public static readonly string _Hm;

	public static readonly string _Tl;

	private static string _Ge(string P_0, int P_1)
	{
		byte[] array = Convert.FromBase64String(P_0);
		int num3 = default;
		while (true)
		{
			int num = -1599341637;
			while (true)
			{
				uint num2;
				switch ((num2 = (uint)(num ^ -2014213434)) % 6)
				{
				case 3u:
					break;
				case 2u:
					array[num3] = (byte)(array[num3] ^ ((P_1 + num3) & 0xFF));
					num3++;
					num = -452426034;
					continue;
				case 4u:
				{
					int num4;
					if (num3 < array.Length)
					{
						num = -1206163364;
						num4 = num;
					}
					else
					{
						num = -60668707;
						num4 = num;
					}
					continue;
				}
				case 1u:
					num3 = 0;
					num = ((int)num2 * -1313001524) ^ -2064610048;
					continue;
				case 0u:
					num = ((int)num2 * -1660782495) ^ -914091564;
					continue;
				default:
					return Encoding.UTF8.GetString(array);
				}
				break;
			}
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static string _gJ(string P_0)
	{
		if (P_0 == _gM)
		{
			goto IL_000d;
		}
		goto IL_004b;
		IL_000d:
		int num = -352538422;
		goto IL_0012;
		IL_0012:
		uint num2;
		switch ((num2 = (uint)(num ^ -805797928)) % 5)
		{
		case 4u:
			break;
		case 2u:
			return _003CModule_003E._200F_202C_206C_200E_202D_206F_200E_206C_202C_202B_206A_206D_200E_200E_202B_202B_200D_206E_206B_206D_202E_200B_202E_200B_200E_202C_206D_206F_206A_200E_206A_202C_202C_206C_206C_202A_202B_202D_200B_206E_202E<string>(-438276329);
		case 3u:
			goto IL_004b;
		case 1u:
			return _003CModule_003E._206F_206A_202A_200D_200E_206E_200C_200D_200C_202A_200C_206F_200D_202A_202E_202B_200E_206E_206A_206E_202A_206A_206D_206C_206D_202B_200E_200B_206A_202E_200B_206A_206D_206F_206B_206A_202C_200D_206A_206C_202E<string>(601474067);
		default:
			return P_0;
		}
		goto IL_000d;
		IL_004b:
		int num3;
		if (P_0 == _Rf)
		{
			num = -1056740642;
			num3 = num;
		}
		else
		{
			num = -983385900;
			num3 = num;
		}
		goto IL_0012;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	static _pd()
	{
		while (true)
		{
			int num = -1611662321;
			while (true)
			{
				uint num2;
				switch ((num2 = (uint)(num ^ -630458042)) % 4)
				{
				case 0u:
					break;
				case 1u:
					_Rf = _Ge(_003CModule_003E._200F_206E_206D_206D_202D_200B_200F_200E_202C_200E_206D_202E_200D_202E_202B_206A_200C_200F_200E_202C_202D_206A_200B_200E_202E_206F_206C_200B_200C_206C_206D_202A_202C_200C_206F_202A_206D_206B_206F_202E<string>(-480978955), 107);
					num = -1128320911;
					continue;
				case 3u:
					_qm = _Ge(_003CModule_003E._200F_202C_206C_200E_202D_206F_200E_206C_202C_202B_206A_206D_200E_200E_202B_202B_200D_206E_206B_206D_202E_200B_202E_200B_200E_202C_206D_206F_206A_200E_206A_202C_202C_206C_206C_202A_202B_202D_200B_206E_202E<string>(896894763), 60);
					num = -2038929904;
					continue;
				default:
					_Hm = _Ge(_003CModule_003E._200F_206E_206D_206D_202D_200B_200F_200E_202C_200E_206D_202E_200D_202E_202B_206A_200C_200F_200E_202C_202D_206A_200B_200E_202E_206F_206C_200B_200C_206C_206D_202A_202C_200C_206F_202A_206D_206B_206F_202E<string>(1475876561), 77);
					_Tl = _Ge(_003CModule_003E._200F_202C_206C_200E_202D_206F_200E_206C_202C_202B_206A_206D_200E_200E_202B_202B_200D_206E_206B_206D_202E_200B_202E_200B_200E_202C_206D_206F_206A_200E_206A_202C_202C_206C_206C_202A_202B_202D_200B_206E_202E<string>(1004255437), 114);
					return;
				}
				break;
			}
		}
	}

	static byte[] _206E_202A_206F_200F_206E_202D_202D_202B_206C_206A_206B_202A_206C_206B_202C_206D_200C_206E_206F_202B_202D_206A_200B_206F_206D_206D_200D_200E_202C_202A_200D_206F_206C_200F_200B_202D_202C_206E_202B_202A_202E(string P_0)
	{
		return Convert.FromBase64String(P_0);
	}

	static Encoding _200E_206D_200C_206B_206B_202E_202D_200F_200B_206A_202C_206A_200E_202D_200C_206D_206F_202A_206A_200B_200C_200E_200F_206E_200C_206A_202A_202C_206C_200D_202A_202C_206D_200C_206C_206B_200B_202C_206C_206B_202E()
	{
		return Encoding.UTF8;
	}

	static string _202A_200B_206A_202E_202E_202C_202C_200B_202C_202B_200F_200C_206E_206D_200B_202D_202E_206A_206B_206F_206A_206D_202D_206D_202B_206A_206A_200F_206D_202D_206D_202E_200B_202B_202A_202D_200D_202D_200E_206A_202E(Encoding P_0, byte[] P_1)
	{
		return P_0.GetString(P_1);
	}

	static bool _200D_202E_206E_200C_206E_206E_200E_206B_202D_206B_200E_202E_206E_202D_206C_206C_206D_200C_200D_202E_200D_206D_206C_200F_206E_202B_206D_206B_206E_202A_206A_206E_200E_202B_206B_206C_206B_202B_206A_202D_202E(string P_0, string P_1)
	{
		return P_0 == P_1;
	}
}
