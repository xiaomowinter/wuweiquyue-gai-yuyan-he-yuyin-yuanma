using System.Runtime.CompilerServices;

internal static class _z
{
	public const string _Ti = "自动检测";

	public static readonly string[] _8m;

	public static readonly string[] _xB;

	public static string _rd(int P_0)
	{
		return _xB[P_0];
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static string _Cm(string P_0)
	{
		int num = _6L(P_0);
		while (true)
		{
			int num2 = 1805975707;
			while (true)
			{
				uint num3;
				int num4;
				switch ((num3 = (uint)(num2 ^ 0x22C79FE)) % 4)
				{
				case 0u:
					break;
				case 1u:
				{
					int num5;
					if (num < 0)
					{
						num4 = 1537152345;
						num5 = num4;
					}
					else
					{
						num4 = 1673674436;
						num5 = num4;
					}
					goto IL_003f;
				}
				case 3u:
					return _xB[num];
				default:
					return P_0 ?? "?";
				}
				break;
				IL_003f:
				num2 = num4 ^ ((int)num3 * -1228668691);
			}
		}
	}

	public static int _6L(string P_0)
	{
		int num = 0;
		while (true)
		{
			int num2 = -1968175401;
			while (true)
			{
				uint num3;
				switch ((num3 = (uint)(num2 ^ -1886191426)) % 7)
				{
				case 4u:
					break;
				case 1u:
					num2 = ((int)num3 * -1080917616) ^ 0x57ADD6AD;
					continue;
				case 6u:
					return num;
				case 2u:
				{
					int num5;
					if (_8m[num] == P_0)
					{
						num2 = -1465260023;
						num5 = num2;
					}
					else
					{
						num2 = -1559924548;
						num5 = num2;
					}
					continue;
				}
				case 5u:
				{
					int num4;
					if (num < _8m.Length)
					{
						num2 = -1148358756;
						num4 = num2;
					}
					else
					{
						num2 = -423421025;
						num4 = num2;
					}
					continue;
				}
				case 3u:
					num++;
					num2 = -545434947;
					continue;
				default:
					return -1;
				}
				break;
			}
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	static _z()
	{
		string[] array = new string[14]
		{
			"zh_CN", "en_US", "ar_AE", null, null, null, null, null, null, null,
			null, null, null, null
		};
		string[] array2 = default;
		while (true)
		{
			int num = 1148690742;
			while (true)
			{
				uint num2;
				switch ((num2 = (uint)(num ^ 0x85833E5)) % 20)
				{
				case 2u:
					break;
				default:
					return;
				case 11u:
					array2[7] = "意大利语";
					array2[8] = "日语";
					num = 1977991403;
					continue;
				case 14u:
					array2[3] = "德语";
					num = 828591987;
					continue;
				case 0u:
					array[8] = "ja_JP";
					array[9] = "ko_KR";
					array[10] = "pl_PL";
					num = 239596441;
					continue;
				case 6u:
					array2[9] = "韩语";
					num = 1339496084;
					continue;
				case 8u:
					array[11] = "pt_BR";
					num = 407737255;
					continue;
				case 19u:
					array[7] = "it_IT";
					num = 1916336429;
					continue;
				case 4u:
					array[4] = "es_ES";
					num = 1757903496;
					continue;
				case 3u:
					array2[5] = "西班牙语（拉美）";
					array2[6] = "法语";
					num = 1819785574;
					continue;
				case 18u:
					array[12] = "ru_RU";
					num = 990641284;
					continue;
				case 16u:
					array2[13] = "土耳其语";
					num = 261653424;
					continue;
				case 10u:
					array2[4] = "西班牙语（西班牙）";
					num = 437240622;
					continue;
				case 17u:
					array[5] = "es_MX";
					array[6] = "fr_FR";
					num = 871048558;
					continue;
				case 9u:
					array2[10] = "波兰语";
					num = 135002768;
					continue;
				case 1u:
					array2[11] = "葡萄牙语";
					num = 39920477;
					continue;
				case 5u:
					_xB = array2;
					num = (int)((num2 * 773401388) ^ 0x762218CE);
					continue;
				case 15u:
					array[3] = "de_DE";
					num = 1820142625;
					continue;
				case 12u:
					array2[12] = "俄语";
					num = 720009577;
					continue;
				case 13u:
					array[13] = "tr_TR";
					_8m = array;
					array2 = new string[14]
					{
						"简体中文", "英语", "阿拉伯语", null, null, null, null, null, null, null,
						null, null, null, null
					};
					num = 1372704887;
					continue;
				case 7u:
					return;
				}
				break;
			}
		}
	}

	static bool _206F_200D_202A_200B_202D_200B_206F_202D_202E_202D_200D_206C_206B_206E_202E_202D_200F_206B_200F_206F_202E_206A_200F_206E_202E_206B_200B_202C_200E_200D_202C_206E_202E_202A_202D_206C_202B_206A_200E_202D_202E(string P_0, string P_1)
	{
		return P_0 == P_1;
	}
}
