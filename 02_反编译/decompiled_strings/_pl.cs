using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.IO.Compression;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Security.Principal;
using System.Text;
using System.Threading;
using System.Windows.Forms;
using Microsoft.Win32;

internal static class _pl
{
	public sealed class _EB
	{
		public string _UC;

		public string _0K;

		public string _Ik;

		public bool _aI;

		public bool _7m;

		public string _NC;

		public DateTime _4i;

		public int _2J;
	}

	public class _6e
	{
		public string _BC = "";

		public long _yh;

		public long _hK;

		public long _Vf;

		public bool _TL;

		public long _kL => _yh + _hK + _Vf;
	}

	[CompilerGenerated]
	private sealed class _VB
	{
		public Process _wj;

		public void _5()
		{
			try
			{
				while (_wj.StandardError.ReadLine() != null)
				{
				}
			}
			catch
			{
			}
		}

		static StreamReader _200B_200B_202A_202C_202C_200C_206F_206D_206B_202A_202E_200C_202B_206E_206D_206F_206E_206E_206C_206D_202B_200D_202C_202D_206F_206D_206B_206B_206C_200F_200B_202A_206E_202D_206B_200D_202E_200D_206B_202E(Process P_0)
		{
			return P_0.StandardError;
		}

		static string _202B_200D_206B_200F_202C_200D_200E_200F_202E_200B_206C_202C_200E_200C_200E_202C_206A_206D_202B_200B_202C_206C_200C_206B_200B_202D_206A_206E_200E_206A_206B_206D_200E_206A_200C_206E_202C_202D_200F_206B_202E(TextReader P_0)
		{
			return P_0.ReadLine();
		}
	}

	public const string _AF = "备份(别删,还原要用)";

	public const string _im = "这个文件夹里是备份.txt";

	public const string _Cf = "官方文字包";

	public const string _qF = "文字包原版";

	public const string _Zd = "语音包原版";

	public const string _Ac = "旧分块表";

	public const string _mB = "桌面图标";

	public const string _8b = "下载引擎";

	public const string _Ym = "启动器原版";

	public const string _uD = "图标记录.txt";

	public const string _5f = "core.dat";

	public const string _kj = "V87-20261226-R1";

	public const long _N = 1822488L;

	public const long _0J = 5786984L;

	public const long _Ob = 171288L;

	public const string _Dg = "1.6.7.2";

	public const string _De = "locres.dat";

	public const string _jG = "https://downval.bytes.tcdnos.com/aclos/release/2.13.1.393/VALORANT_CN_installer_v2.13.1.393.exe?mkey=lego_ztc&f=00&sche_type=7&cip=14.146.47.164&proto=https&tx_domain=down.val.qq.com&tx_path=%2Faclos%2F&tx_id=6c9382a8c8";

	public const string _gC = ".replacer-off";

	public const string _xL = "2.13";

	public const string _YK = "本工具只改本机游戏/登录器的语言文件, 不注入任何作弊程序; 使用风险自行承担, 作者不承担责任。";

	public const string _Am = "Voice.exe";

	public static string _vc;

	private static string _Zf = null;

	private static bool _nd = false;

	private static readonly string[] _JH;

	private static readonly string[] _nA;

	private static readonly byte[] _GH;

	private static readonly byte[] _oE;

	private static Dictionary<string, byte[]> _gh;

	private static bool _jK;

	private static string _8G;

	public static bool _1E;

	private static readonly string[] _Mm;

	private static readonly string[] _fA;

	private static Process _Wi;

	private static volatile bool _oC;

	public static readonly string[] _kc;

	public static readonly string[] _PA;

	public static string _mb;

	private static Dictionary<string, string> _Bb;

	private static HashSet<string> _YF;

	private static Dictionary<string, string> _vk;

	private static HashSet<string> _Qh;

	private static Dictionary<string, byte[]> _GD;

	private static volatile bool _dA;

	public static Action _6G;

	[CompilerGenerated]
	private static Comparison<_EB> _0H;

	[CompilerGenerated]
	private static Action<string> _SL;

	[CompilerGenerated]
	private static Action<string> _yI;

	public static string _xi
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			string text = _D("Upd.AFrom");
			while (true)
			{
				int num = 1927748344;
				while (true)
				{
					uint num2;
					int num3;
					switch ((num2 = (uint)(num ^ 0x735495A9)) % 4)
					{
					case 2u:
						break;
					case 1u:
					{
						int num4;
						if (text == null)
						{
							num3 = -1219291913;
							num4 = num3;
						}
						else
						{
							num3 = -1678874768;
							num4 = num3;
						}
						goto IL_0045;
					}
					case 0u:
						return text;
					default:
						return "";
					}
					break;
					IL_0045:
					num = num3 ^ (int)(num2 * 1376208485);
				}
			}
		}
	}

	public static string _cL
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			string text = _D("Upd.ATo");
			if (text != null)
			{
				while (true)
				{
					uint num;
					switch ((num = 1231535191u) % 3)
					{
					case 2u:
						continue;
					case 1u:
						return text;
					}
					break;
				}
			}
			return "";
		}
	}

	public static string _IE
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			string text = _D("Upd.BFrom");
			while (true)
			{
				int num = 152431380;
				while (true)
				{
					uint num2;
					int num3;
					switch ((num2 = (uint)(num ^ 0x78DFA219)) % 4)
					{
					case 3u:
						break;
					case 1u:
					{
						int num4;
						if (text != null)
						{
							num3 = -397296664;
							num4 = num3;
						}
						else
						{
							num3 = -1837425074;
							num4 = num3;
						}
						goto IL_0045;
					}
					case 2u:
						return text;
					default:
						return "";
					}
					break;
					IL_0045:
					num = num3 ^ (int)(num2 * 137102695);
				}
			}
		}
	}

	public static string _LD
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		get
		{
			string text = _D("Upd.BTo");
			while (true)
			{
				int num = -1823729144;
				while (true)
				{
					uint num2;
					int num3;
					switch ((num2 = (uint)(num ^ -925711829)) % 4)
					{
					case 0u:
						break;
					case 3u:
					{
						int num4;
						if (text != null)
						{
							num3 = 2027962165;
							num4 = num3;
						}
						else
						{
							num3 = 1276655038;
							num4 = num3;
						}
						goto IL_0045;
					}
					case 1u:
						return text;
					default:
						return "";
					}
					break;
					IL_0045:
					num = num3 ^ (int)(num2 * 1106042937);
				}
			}
		}
	}

	public static bool _TB()
	{
		try
		{
			WindowsIdentity current = WindowsIdentity.GetCurrent();
			WindowsPrincipal windowsPrincipal = new WindowsPrincipal(current);
			return windowsPrincipal.IsInRole(WindowsBuiltInRole.Administrator);
		}
		catch
		{
			return false;
		}
	}

	private static bool _SJ(byte[] P_0, int P_1)
	{
		if (P_1 + 6 > P_0.Length)
		{
			goto IL_0008;
		}
		goto IL_0057;
		IL_0008:
		int num = -1444934685;
		goto IL_000d;
		IL_000d:
		while (true)
		{
			uint num2;
			switch ((num2 = (uint)(num ^ -1326206844)) % 9)
			{
			case 6u:
				break;
			case 1u:
				return false;
			case 8u:
				goto IL_0057;
			case 3u:
			{
				int num7;
				int num8;
				if (P_0[P_1 + 1] != 85)
				{
					num7 = 1352563841;
					num8 = num7;
				}
				else
				{
					num7 = 306517495;
					num8 = num7;
				}
				num = num7 ^ (int)(num2 * 1355911266);
				continue;
			}
			case 7u:
			{
				int num5;
				int num6;
				if (P_0[P_1 + 3] == 70)
				{
					num5 = 984444180;
					num6 = num5;
				}
				else
				{
					num5 = 839076083;
					num6 = num5;
				}
				num = num5 ^ (int)(num2 * 1800313789);
				continue;
			}
			case 4u:
			{
				int num9;
				int num10;
				if (P_0[P_1 + 2] == 84)
				{
					num9 = -1053911293;
					num10 = num9;
				}
				else
				{
					num9 = -886298020;
					num10 = num9;
				}
				num = num9 ^ (int)(num2 * 918250735);
				continue;
			}
			case 0u:
			{
				int num3;
				int num4;
				if (P_0[P_1 + 4] != 45)
				{
					num3 = 1710122529;
					num4 = num3;
				}
				else
				{
					num3 = 695868263;
					num4 = num3;
				}
				num = num3 ^ ((int)num2 * -2056898512);
				continue;
			}
			case 5u:
				return P_0[P_1 + 5] == 56;
			default:
				return false;
			}
			break;
		}
		goto IL_0008;
		IL_0057:
		int num11;
		if (P_0[P_1] != 46)
		{
			num = -840368063;
			num11 = num;
		}
		else
		{
			num = -1353720604;
			num11 = num;
		}
		goto IL_000d;
	}

	public static int _sD(byte[] P_0)
	{
		int result = default;
		try
		{
			if (P_0.Length < 16)
			{
				goto IL_000a;
			}
			goto IL_00c5;
			IL_000a:
			int num = -715061643;
			goto IL_000f;
			IL_000f:
			int num6 = default;
			long num3 = default;
			while (true)
			{
				uint num2;
				switch ((num2 = (uint)(num ^ -27961155)) % 10)
				{
				case 3u:
					break;
				default:
					goto end_IL_0000;
				case 4u:
					result = 0;
					num = (int)((num2 * 47974827) ^ 0x9B2B0C6);
					continue;
				case 7u:
					goto end_IL_0000;
				case 2u:
				{
					int num7;
					int num8;
					if (num6 <= 0)
					{
						num7 = 1057469787;
						num8 = num7;
					}
					else
					{
						num7 = 1995453021;
						num8 = num7;
					}
					num = num7 ^ ((int)num2 * -306341402);
					continue;
				}
				case 0u:
				{
					int num4;
					int num5;
					if (num3 >= P_0.Length)
					{
						num4 = 1595867727;
						num5 = num4;
					}
					else
					{
						num4 = 1325330984;
						num5 = num4;
					}
					num = num4 ^ ((int)num2 * -2110017474);
					continue;
				}
				case 6u:
					goto end_IL_0000;
				case 5u:
					goto IL_00c5;
				case 9u:
					result = (int)num3;
					num = -1586142238;
					continue;
				case 8u:
					result = 0;
					num = -463662217;
					continue;
				case 1u:
					goto end_IL_0000;
				}
				break;
			}
			goto IL_000a;
			IL_00c5:
			num6 = BitConverter.ToInt32(P_0, 12);
			num3 = 16L + (long)num6;
			num = -140391801;
			goto IL_000f;
			end_IL_0000:;
		}
		catch
		{
			result = 0;
		}
		return result;
	}

	public static byte[] _6k(byte[] P_0, byte[] P_1, byte[] P_2, out int P_3)
	{
		P_3 = 0;
		if (!_pE())
		{
			goto IL_000d;
		}
		goto IL_008d;
		IL_000d:
		int num = -1107168503;
		goto IL_0012;
		IL_0012:
		int num6 = default;
		bool flag = default;
		List<byte> list = default;
		int num3 = default;
		int num9 = default;
		while (true)
		{
			uint num2;
			switch ((num2 = (uint)(num ^ -2045230319)) % 22)
			{
			case 10u:
				break;
			case 6u:
				num6++;
				num = -1219202204;
				continue;
			case 9u:
				goto IL_008d;
			case 11u:
				flag = false;
				num = -545058503;
				continue;
			case 20u:
				flag = true;
				num6 = 0;
				num = (int)(num2 * 1135741509) ^ -282209211;
				continue;
			case 13u:
				goto IL_00c2;
			case 4u:
				goto IL_00dd;
			case 15u:
				list.Add(P_0[num3]);
				num3++;
				num = -1175658148;
				continue;
			case 12u:
				return P_0;
			case 2u:
				goto IL_0129;
			case 16u:
				goto IL_0140;
			case 18u:
				num = (int)(num2 * 1872713040) ^ -1993149764;
				continue;
			case 17u:
				list = new List<byte>(P_0.Length + 4096);
				num3 = 0;
				num = ((int)num2 * -2132532898) ^ 0x7EFE4CD9;
				continue;
			case 14u:
			{
				int num10;
				int num11;
				if (num3 < num9)
				{
					num10 = -1633306977;
					num11 = num10;
				}
				else
				{
					num10 = -704372880;
					num11 = num10;
				}
				num = num10 ^ ((int)num2 * -1627458689);
				continue;
			}
			case 0u:
				num = (int)(num2 * 1509812683) ^ -517898832;
				continue;
			case 8u:
			{
				int num7;
				int num8;
				if (_SJ(P_0, num3 + P_1.Length))
				{
					num7 = 1612086184;
					num8 = num7;
				}
				else
				{
					num7 = 1853325509;
					num8 = num7;
				}
				num = num7 ^ ((int)num2 * -1967288333);
				continue;
			}
			case 3u:
				list.AddRange(P_2);
				num3 += P_1.Length;
				P_3++;
				num = (int)(num2 * 776003815) ^ -2049166331;
				continue;
			case 5u:
				goto IL_0212;
			case 1u:
			{
				int num4;
				int num5;
				if (num3 + P_1.Length > P_0.Length)
				{
					num4 = 219071466;
					num5 = num4;
				}
				else
				{
					num4 = 1176114484;
					num5 = num4;
				}
				num = num4 ^ (int)(num2 * 707844245);
				continue;
			}
			case 19u:
				flag = false;
				num = (int)(num2 * 451123236) ^ -590275391;
				continue;
			case 21u:
				flag = false;
				num = (int)(num2 * 984587755) ^ -703632018;
				continue;
			default:
				return list.ToArray();
			}
			break;
			IL_0212:
			int num12;
			if (num3 >= P_0.Length)
			{
				num = -1079128774;
				num12 = num;
			}
			else
			{
				num = -1035821012;
				num12 = num;
			}
			continue;
			IL_00c2:
			int num13;
			if (num6 >= P_1.Length)
			{
				num = -1040092355;
				num13 = num;
			}
			else
			{
				num = -859135493;
				num13 = num;
			}
			continue;
			IL_0129:
			int num14;
			if (flag)
			{
				num = -1820275538;
				num14 = num;
			}
			else
			{
				num = -633396470;
				num14 = num;
			}
			continue;
			IL_0140:
			int num15;
			if (!flag)
			{
				num = -2011427001;
				num15 = num;
			}
			else
			{
				num = -1843226649;
				num15 = num;
			}
			continue;
			IL_00dd:
			int num16;
			if (P_0[num3 + num6] == P_1[num6])
			{
				num = -972347447;
				num16 = num;
			}
			else
			{
				num = -1438519082;
				num16 = num;
			}
		}
		goto IL_000d;
		IL_008d:
		num9 = _sD(P_0);
		num = -318444168;
		goto IL_0012;
	}

	public static int _NA(byte[] P_0, byte[] P_1)
	{
		int num = 0;
		bool flag = default;
		int num7 = default;
		int num4 = default;
		int num12 = default;
		while (true)
		{
			int num2 = -1450284571;
			while (true)
			{
				uint num3;
				switch ((num3 = (uint)(num2 ^ -245793736)) % 18)
				{
				case 3u:
					break;
				case 8u:
					flag = false;
					num2 = (int)((num3 * 1090631487) ^ 0x14F17B26);
					continue;
				case 4u:
				{
					int num8;
					if (P_0[num7 + num4] != P_1[num4])
					{
						num2 = -1968859816;
						num8 = num2;
					}
					else
					{
						num2 = -1935134494;
						num8 = num2;
					}
					continue;
				}
				case 0u:
					flag = true;
					num2 = -696738461;
					continue;
				case 1u:
					num4 = 0;
					num2 = ((int)num3 * -1139964326) ^ 0x10907891;
					continue;
				case 7u:
					num7++;
					num2 = -252784983;
					continue;
				case 14u:
					num2 = ((int)num3 * -1277157006) ^ -372060884;
					continue;
				case 2u:
				{
					int num6;
					if (flag)
					{
						num2 = -137967840;
						num6 = num2;
					}
					else
					{
						num2 = -1613259097;
						num6 = num2;
					}
					continue;
				}
				case 17u:
					num12 = _sD(P_0);
					num2 = ((int)num3 * -684135888) ^ 0x30341913;
					continue;
				case 12u:
					num4++;
					num2 = -648449282;
					continue;
				case 13u:
					num7 = num12;
					num2 = (int)((num3 * 1681519761) ^ 0x7F070345);
					continue;
				case 16u:
					num2 = (int)((num3 * 1168313381) ^ 0x21F22B27);
					continue;
				case 9u:
					num++;
					num7 += P_1.Length - 1;
					num2 = (int)((num3 * 695268735) ^ 0x471DF252);
					continue;
				case 5u:
					num2 = (int)(num3 * 1050202958) ^ -1920879748;
					continue;
				case 15u:
				{
					int num11;
					if (num7 + P_1.Length <= P_0.Length)
					{
						num2 = -1095920252;
						num11 = num2;
					}
					else
					{
						num2 = -1829204653;
						num11 = num2;
					}
					continue;
				}
				case 10u:
				{
					int num9;
					int num10;
					if (_SJ(P_0, num7 + P_1.Length))
					{
						num9 = 1618237039;
						num10 = num9;
					}
					else
					{
						num9 = 14674811;
						num10 = num9;
					}
					num2 = num9 ^ ((int)num3 * -169546669);
					continue;
				}
				case 6u:
				{
					int num5;
					if (num4 >= P_1.Length)
					{
						num2 = -1762322000;
						num5 = num2;
					}
					else
					{
						num2 = -1892826120;
						num5 = num2;
					}
					continue;
				}
				default:
					return num;
				}
				break;
			}
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static string _oG(string P_0)
	{
		_vc = null;
		string result = default;
		try
		{
			string directoryName = Path.GetDirectoryName(Path.GetDirectoryName(P_0));
			if (directoryName == null)
			{
				goto IL_0015;
			}
			goto IL_0088;
			IL_0015:
			int num = -1160454689;
			goto IL_001a;
			IL_001a:
			string text2 = default;
			string[] array = default;
			string[] array2 = default;
			int num7 = default;
			string text = default;
			string text3 = default;
			while (true)
			{
				int num8;
				uint num2;
				switch ((num2 = (uint)(num ^ -707842089)) % 10)
				{
				case 0u:
					break;
				case 2u:
					if (File.Exists(text2))
					{
						num = ((int)num2 * -1462659114) ^ 0x64BE2707;
						continue;
					}
					goto IL_0357;
				case 6u:
					array = array2;
					num7 = 0;
					num = (int)(num2 * 1025309853) ^ -1420520898;
					continue;
				case 3u:
					goto IL_0088;
				case 9u:
					array2[3] = "VALORANT.exe";
					array2[4] = "启动器.exe";
					num = -798586251;
					continue;
				case 5u:
					text2 = Path.Combine(directoryName, array[num7]);
					num = -1824416749;
					continue;
				case 1u:
					goto end_IL_0006;
				case 8u:
					_vc = "路径不合法: " + P_0;
					result = null;
					num = -2058245338;
					continue;
				default:
					text = null;
					try
					{
						FileVersionInfo versionInfo = FileVersionInfo.GetVersionInfo(text2);
						while (true)
						{
							IL_014f:
							int num3 = -976307692;
							while (true)
							{
								switch ((num2 = (uint)(num3 ^ -707842089)) % 6)
								{
								case 0u:
									break;
								default:
									goto end_IL_0154;
								case 2u:
									text = versionInfo.ProductVersion.Trim();
									num3 = ((int)num2 * -1065113576) ^ 0x4EB2139E;
									continue;
								case 4u:
									text = versionInfo.FileVersion.Trim();
									num3 = (int)(num2 * 835415758) ^ -1704702830;
									continue;
								case 3u:
								{
									int num6;
									if (!string.IsNullOrEmpty(versionInfo.ProductVersion))
									{
										num3 = -1556860125;
										num6 = num3;
									}
									else
									{
										num3 = -1915435650;
										num6 = num3;
									}
									continue;
								}
								case 1u:
								{
									int num4;
									int num5;
									if (string.IsNullOrEmpty(versionInfo.FileVersion))
									{
										num4 = -954171726;
										num5 = num4;
									}
									else
									{
										num4 = -406591409;
										num5 = num4;
									}
									num3 = num4 ^ ((int)num2 * -1752472106);
									continue;
								}
								case 5u:
									goto end_IL_0154;
								}
								goto IL_014f;
								continue;
								end_IL_0154:
								break;
							}
							break;
						}
					}
					catch
					{
					}
					if (text != null)
					{
						goto IL_0213;
					}
					goto IL_027c;
				case 7u:
					goto IL_0323;
					IL_027c:
					text3 = _Td(Path.Combine(directoryName, "resources", "app", "package.json"));
					num8 = -258824808;
					goto IL_0218;
					IL_0357:
					num7++;
					num8 = -995689059;
					goto IL_0218;
					IL_0218:
					while (true)
					{
						switch ((num2 = (uint)(num8 ^ -707842089)) % 13)
						{
						case 0u:
							break;
						case 7u:
							_vc = "这个目录里没找到登录器程序: " + directoryName;
							num8 = -86154211;
							continue;
						case 1u:
							goto IL_027c;
						case 2u:
							goto end_IL_0006;
						case 11u:
							_vc = text2 + "  (文件版本 " + text + ")";
							result = text;
							num8 = -396453781;
							continue;
						case 4u:
							goto end_IL_0006;
						case 9u:
							_vc = text2 + "  (这个程序读不到版本号)";
							num8 = -306587419;
							continue;
						case 8u:
							goto IL_0323;
						case 12u:
						{
							int num11;
							int num12;
							if (text3 != null)
							{
								num11 = 699957191;
								num12 = num11;
							}
							else
							{
								num11 = 1109092507;
								num12 = num11;
							}
							num8 = num11 ^ (int)(num2 * 1795681470);
							continue;
						}
						case 5u:
							goto IL_0357;
						case 10u:
						{
							int num9;
							int num10;
							if (text.Length <= 0)
							{
								num9 = -289721183;
								num10 = num9;
							}
							else
							{
								num9 = -2086262326;
								num10 = num9;
							}
							num8 = num9 ^ (int)(num2 * 280464186);
							continue;
						}
						case 6u:
							_vc = Path.Combine(directoryName, "resources", "app", "package.json") + "  (清单版本 " + text3 + ")";
							result = text3;
							num8 = -1834056005;
							continue;
						default:
							goto IL_041d;
						}
						break;
					}
					goto IL_0213;
					IL_0323:
					if (num7 < array.Length)
					{
						goto case 5u;
					}
					num8 = -49006517;
					goto IL_0218;
					IL_0213:
					num8 = -205025312;
					goto IL_0218;
				}
				break;
			}
			goto IL_0015;
			IL_0088:
			array2 = new string[5] { "无畏契约登录器.exe", "ACLOS.exe", "launcher.exe", null, null };
			num = -695517132;
			goto IL_001a;
			end_IL_0006:;
		}
		catch (Exception ex)
		{
			while (true)
			{
				IL_03d8:
				int num13 = -673344778;
				while (true)
				{
					uint num2;
					switch ((num2 = (uint)(num13 ^ -707842089)) % 3)
					{
					case 0u:
						break;
					case 2u:
						goto IL_03fb;
					default:
						goto end_IL_03dd;
					}
					goto IL_03d8;
					IL_03fb:
					_vc = "读版本出错: " + ex.Message;
					num13 = -553032353;
					continue;
					end_IL_03dd:
					break;
				}
				break;
			}
			goto IL_041d;
		}
		return result;
		IL_041d:
		return null;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static string _Td(string P_0)
	{
		string result = default;
		try
		{
			if (!File.Exists(P_0))
			{
				goto IL_000b;
			}
			goto IL_00c6;
			IL_000b:
			int num = 1268652911;
			goto IL_0010;
			IL_0010:
			int num8 = default;
			string text2 = default;
			int num4 = default;
			int num3 = default;
			string text = default;
			int num5 = default;
			while (true)
			{
				uint num2;
				object obj;
				switch ((num2 = (uint)(num ^ 0x180D2D81)) % 21)
				{
				case 15u:
					break;
				case 9u:
					result = null;
					num = (int)((num2 * 1952367614) ^ 0x5E7CEF91);
					continue;
				case 11u:
				{
					int num11;
					int num12;
					if (num8 < 0)
					{
						num11 = -1393610290;
						num12 = num11;
					}
					else
					{
						num11 = -1628166930;
						num12 = num11;
					}
					num = num11 ^ (int)(num2 * 1788563428);
					continue;
				}
				case 1u:
					goto end_IL_0000;
				case 14u:
					goto IL_00c6;
				case 16u:
					result = null;
					num = ((int)num2 * -1528158447) ^ 0x5A8A874C;
					continue;
				case 12u:
					result = null;
					num = ((int)num2 * -1990621810) ^ 0x1EF9195F;
					continue;
				case 7u:
					num8 = text2.IndexOf("\"version\"");
					num = 1174060625;
					continue;
				case 6u:
					num4 = text2.IndexOf('"', num3 + 1);
					num = 870198141;
					continue;
				case 19u:
					text = text2.Substring(num3 + 1, num4 - num3 - 1).Trim();
					num = 1119450191;
					continue;
				case 3u:
					goto end_IL_0000;
				case 18u:
				{
					int num9;
					int num10;
					if (num3 < 0)
					{
						num9 = 1913592610;
						num10 = num9;
					}
					else
					{
						num9 = 1117094098;
						num10 = num9;
					}
					num = num9 ^ (int)(num2 * 1729946944);
					continue;
				}
				case 2u:
					goto IL_0191;
				case 13u:
					result = null;
					goto end_IL_0000;
				case 20u:
				{
					int num6;
					int num7;
					if (num4 > num3)
					{
						num6 = 2124252109;
						num7 = num6;
					}
					else
					{
						num6 = 1326013936;
						num7 = num6;
					}
					num = num6 ^ ((int)num2 * -1157003954);
					continue;
				}
				case 8u:
					num3 = text2.IndexOf('"', num5 + 1);
					num = 336637484;
					continue;
				case 4u:
					if (text.Length <= 0)
					{
						num = ((int)num2 * -2099677680) ^ -228613962;
						continue;
					}
					obj = text;
					goto IL_0268;
				case 17u:
					goto end_IL_0000;
				case 0u:
					goto end_IL_0000;
				case 10u:
					result = null;
					num = ((int)num2 * -1467624577) ^ -2046185584;
					continue;
				default:
					{
						obj = null;
						goto IL_0268;
					}
					IL_0268:
					result = (string)obj;
					goto end_IL_0000;
				}
				break;
				IL_0191:
				num5 = text2.IndexOf(':', num8);
				int num13;
				if (num5 < 0)
				{
					num = 45699971;
					num13 = num;
				}
				else
				{
					num = 891406398;
					num13 = num;
				}
			}
			goto IL_000b;
			IL_00c6:
			text2 = File.ReadAllText(P_0, Encoding.UTF8);
			num = 142866323;
			goto IL_0010;
			end_IL_0000:;
		}
		catch
		{
			goto IL_026f;
		}
		return result;
		IL_026f:
		return null;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static string _zA(string P_0)
	{
		if (string.IsNullOrEmpty(P_0))
		{
			goto IL_000b;
		}
		goto IL_02ce;
		IL_000b:
		int num = -799629685;
		goto IL_0010;
		IL_0010:
		string[,] array = default;
		int num3 = default;
		string[,] array2 = default;
		while (true)
		{
			uint num2;
			switch ((num2 = (uint)(num ^ -291443340)) % 58)
			{
			case 39u:
				break;
			case 35u:
				array[18, 1] = "语言";
				num = -1600280861;
				continue;
			case 13u:
				array[7, 0] = _pd._gM;
				num = ((int)num2 * -1287052737) ^ 0x46824B95;
				continue;
			case 54u:
				P_0 = P_0.Replace("  ", " ");
				num = -1675113562;
				continue;
			case 32u:
				array[27, 1] = "组件";
				array[28, 0] = "下载引擎";
				num = -1262794180;
				continue;
			case 34u:
				array[23, 0] = "引导器";
				array[23, 1] = "旧图标";
				num = -43283314;
				continue;
			case 50u:
				array[12, 0] = "core.dat";
				array[12, 1] = "资源包";
				num = -339847963;
				continue;
			case 25u:
				array[11, 0] = "locres";
				num = -1882286686;
				continue;
			case 15u:
				array[15, 0] = "app.asar.bak";
				array[15, 1] = "备份文件";
				num = -1105704182;
				continue;
			case 48u:
				array[21, 0] = "只读锁";
				array[21, 1] = "保护";
				array[22, 0] = "只读";
				num = -1480863272;
				continue;
			case 30u:
				array[28, 1] = "下载组件";
				num = -2003372961;
				continue;
			case 9u:
				array[0, 1] = "";
				array[1, 0] = "Patch.CheckUpdate.skip";
				num = -539774141;
				continue;
			case 16u:
				array[13, 1] = "脚本";
				num = -1664514337;
				continue;
			case 51u:
				goto IL_02ce;
			case 46u:
				array[10, 1] = "文字表";
				num = -809067417;
				continue;
			case 14u:
				array[7, 1] = "组件文件";
				array[8, 0] = _pd._Rf;
				array[8, 1] = "组件文件";
				array[9, 0] = "riot-patch-sdk";
				array[9, 1] = "组件目录";
				num = -172629284;
				continue;
			case 55u:
				array[19, 1] = "保持默认";
				num = -1080299696;
				continue;
			case 33u:
				num3++;
				num = -1044493255;
				continue;
			case 56u:
				array[10, 0] = "locres.dat";
				num = -428938408;
				continue;
			case 20u:
				goto IL_0399;
			case 19u:
				array[19, 0] = "skip=false";
				num = -1748977833;
				continue;
			case 1u:
				array[4, 0] = "aclos-launcher.exe";
				num = -40171681;
				continue;
			case 41u:
				array[13, 0] = "dl.js";
				num = -1210096620;
				continue;
			case 6u:
				array[22, 1] = "保护";
				num = -2046416736;
				continue;
			case 57u:
				array[20, 1] = "保护模式";
				num = -731413390;
				continue;
			case 24u:
				array[30, 0] = "引擎";
				num = -1761229990;
				continue;
			case 27u:
				array2 = array;
				num = ((int)num2 * -1296686607) ^ 0x3DA71EA1;
				continue;
			case 28u:
				num3 = 0;
				num = (int)((num2 * 1975742723) ^ 0x737832E5);
				continue;
			case 10u:
				array[30, 1] = "组件";
				num = -239211615;
				continue;
			case 44u:
				array[16, 0] = "app.asar";
				num = -162617098;
				continue;
			case 22u:
				array[34, 1] = "(没有配置文件)";
				array[35, 0] = "ini";
				num = -1370166411;
				continue;
			case 37u:
				array[33, 0] = "asar";
				array[33, 1] = "启动器文件";
				array[34, 0] = "(没有 ini)";
				num = -411784748;
				continue;
			case 45u:
				array[32, 0] = "asar 语言标记";
				array[32, 1] = "语言标记";
				num = -1325805723;
				continue;
			case 49u:
				array[31, 0] = "zh_CN -> en_US";
				array[31, 1] = "旧 -> 新";
				num = -76614855;
				continue;
			case 26u:
				array[24, 1] = "提示处理";
				array[25, 0] = "二进制配方";
				array[25, 1] = "内置数据";
				array[26, 0] = "配方";
				array[26, 1] = "数据";
				num = -1775224430;
				continue;
			case 11u:
				num = (int)(num2 * 555032132) ^ -789380107;
				continue;
			case 23u:
				return P_0;
			case 0u:
				array[24, 0] = "屏蔽更新弹窗";
				num = -1800920896;
				continue;
			case 18u:
				array[20, 0] = "skip=true";
				num = -690693233;
				continue;
			case 52u:
				array[3, 0] = "aclos-launcher.exe.replacer-off";
				array[3, 1] = "";
				num = -1880065799;
				continue;
			case 5u:
				goto IL_0661;
			case 12u:
				array[11, 1] = "";
				num = ((int)num2 * -1759523632) ^ -298384848;
				continue;
			case 4u:
				num = (int)(num2 * 1368323051) ^ -668573636;
				continue;
			case 31u:
				array[29, 0] = "登录器引擎";
				array[29, 1] = "登录器组件";
				num = -129827586;
				continue;
			case 40u:
				array[2, 0] = "aclos_client_config.ini";
				array[2, 1] = "配置文件";
				num = -1747453370;
				continue;
			case 43u:
				array[35, 1] = "配置";
				num = -1803012937;
				continue;
			case 42u:
				array[0, 0] = ".lnk";
				num = -182590815;
				continue;
			case 21u:
				array[5, 0] = _pd._qm;
				array[5, 1] = "备份";
				num = -2042311186;
				continue;
			case 3u:
				array[4, 1] = "";
				num = ((int)num2 * -952177296) ^ -380667067;
				continue;
			case 8u:
				array[27, 0] = "补丁引擎";
				num = -148168706;
				continue;
			case 38u:
				array[16, 1] = "启动器文件";
				num = -1426067369;
				continue;
			case 17u:
				array[14, 0] = "upd.js";
				array[14, 1] = "脚本";
				num = -902345399;
				continue;
			case 7u:
				P_0 = P_0.Replace(array2[num3, 0], array2[num3, 1]);
				num = (int)(num2 * 1915841699) ^ -237079156;
				continue;
			case 2u:
				array[6, 0] = _pd._Hm;
				array[6, 1] = "备份";
				num = -305216205;
				continue;
			case 47u:
				array[1, 1] = "更新设置";
				num = -2005799192;
				continue;
			case 29u:
				array[17, 0] = "-culture=";
				array[17, 1] = "语言=";
				array[18, 0] = "-culture";
				num = -829197335;
				continue;
			case 36u:
				goto IL_088c;
			default:
				P_0 = P_0.Replace(" : ", ": ").Replace(":  ", ": ").TrimEnd(new char[0]);
				return P_0;
			}
			break;
			IL_088c:
			int num4;
			if (P_0.IndexOf(array2[num3, 0], StringComparison.Ordinal) < 0)
			{
				num = -1941701347;
				num4 = num;
			}
			else
			{
				num = -1125017521;
				num4 = num;
			}
			continue;
			IL_0661:
			int num5;
			if (num3 < array2.GetLength(0))
			{
				num = -743791756;
				num5 = num;
			}
			else
			{
				num = -1877646534;
				num5 = num;
			}
			continue;
			IL_0399:
			int num6;
			if (P_0.IndexOf("  ", StringComparison.Ordinal) < 0)
			{
				num = -1566057159;
				num6 = num;
			}
			else
			{
				num = -265133652;
				num6 = num;
			}
		}
		goto IL_000b;
		IL_02ce:
		array = new string[36, 2];
		num = -376806624;
		goto IL_0010;
	}

	public static int[] _vm(byte[] P_0, byte[][] P_1)
	{
		if (P_1 != null)
		{
			goto IL_0006;
		}
		int num = 0;
		goto IL_038f;
		IL_038f:
		int num2 = num;
		int num3 = 1545740273;
		goto IL_000b;
		IL_0006:
		num3 = 1507408496;
		goto IL_000b;
		IL_000b:
		int[] array = default;
		int num14 = default;
		int num13 = default;
		List<int> list = default;
		int num8 = default;
		int num7 = default;
		byte[] array3 = default;
		int num6 = default;
		int num5 = default;
		List<int>[] array2 = default;
		int num17 = default;
		while (true)
		{
			uint num4;
			switch ((num4 = (uint)(num3 ^ 0x38AA866B)) % 33)
			{
			case 9u:
				break;
			case 23u:
				goto IL_00a5;
			case 27u:
			{
				array = new int[num2];
				int num11;
				int num12;
				if (P_0 != null)
				{
					num11 = -453593240;
					num12 = num11;
				}
				else
				{
					num11 = -710867497;
					num12 = num11;
				}
				num3 = num11 ^ (int)(num4 * 2024674756);
				continue;
			}
			case 31u:
				num14++;
				num3 = 1106286981;
				continue;
			case 30u:
				goto IL_00f4;
			case 19u:
				num13 = list[num14];
				num3 = 2142011738;
				continue;
			case 26u:
			{
				int num22;
				int num23;
				if (P_0[num8 + num7] == array3[num7])
				{
					num22 = 1308242235;
					num23 = num22;
				}
				else
				{
					num22 = 1528464917;
					num23 = num22;
				}
				num3 = num22 ^ ((int)num4 * -674088792);
				continue;
			}
			case 20u:
				num6++;
				num3 = 158128706;
				continue;
			case 7u:
				num3 = ((int)num4 * -179188314) ^ 0x3A85773;
				continue;
			case 29u:
				goto IL_0174;
			case 12u:
				num5 = P_1[num6][0];
				num3 = ((int)num4 * -1465190149) ^ -389321733;
				continue;
			case 28u:
				array3 = P_1[num13];
				num3 = (int)((num4 * 709934096) ^ 0x7D9150D0);
				continue;
			case 1u:
			{
				int num15;
				int num16;
				if (array2[num5] == null)
				{
					num15 = -52971999;
					num16 = num15;
				}
				else
				{
					num15 = -396029642;
					num16 = num15;
				}
				num3 = num15 ^ ((int)num4 * -1182974441);
				continue;
			}
			case 3u:
				array2[num5] = new List<int>(2);
				num3 = ((int)num4 * -2076942576) ^ -1400784075;
				continue;
			case 25u:
				array2 = new List<int>[256];
				num6 = 0;
				num3 = 454663361;
				continue;
			case 6u:
				num7 = 1;
				num3 = ((int)num4 * -1944707087) ^ -1141789267;
				continue;
			case 32u:
				num3 = ((int)num4 * -784559166) ^ -426964842;
				continue;
			case 15u:
				goto IL_0243;
			case 14u:
			{
				int num20;
				int num21;
				if (P_1[num6].Length == 0)
				{
					num20 = 1165846135;
					num21 = num20;
				}
				else
				{
					num20 = 1166610702;
					num21 = num20;
				}
				num3 = num20 ^ (int)(num4 * 100960242);
				continue;
			}
			case 11u:
				num17 = P_0.Length;
				num8 = 0;
				num3 = (int)((num4 * 1526004921) ^ 0x33CC40D9);
				continue;
			case 4u:
				goto IL_02a2;
			case 13u:
				goto IL_02bb;
			case 17u:
			{
				int num18;
				int num19;
				if (num8 + array3.Length > num17)
				{
					num18 = 471565575;
					num19 = num18;
				}
				else
				{
					num18 = 2040732704;
					num19 = num18;
				}
				num3 = num18 ^ ((int)num4 * -560130395);
				continue;
			}
			case 0u:
				array[num13]++;
				num3 = ((int)num4 * -1639371286) ^ 0x17AE04F4;
				continue;
			case 21u:
				return array;
			case 8u:
				num14 = 0;
				num3 = (int)(num4 * 1481891230) ^ -1911581913;
				continue;
			case 18u:
			{
				int num9;
				int num10;
				if (num2 == 0)
				{
					num9 = -1043697595;
					num10 = num9;
				}
				else
				{
					num9 = -1745191233;
					num10 = num9;
				}
				num3 = num9 ^ ((int)num4 * -1013810962);
				continue;
			}
			case 16u:
				num8++;
				num3 = 422839275;
				continue;
			case 5u:
				num7++;
				num3 = 1304388113;
				continue;
			case 10u:
				goto IL_0389;
			case 2u:
				goto IL_039a;
			case 24u:
				array2[num5].Add(num6);
				num3 = 520672605;
				continue;
			default:
				return array;
			}
			break;
			IL_039a:
			int num24;
			if (num8 >= num17)
			{
				num3 = 10055619;
				num24 = num3;
			}
			else
			{
				num3 = 1819874009;
				num24 = num3;
			}
			continue;
			IL_00a5:
			int num25;
			if (num6 < num2)
			{
				num3 = 1632436067;
				num25 = num3;
			}
			else
			{
				num3 = 708375565;
				num25 = num3;
			}
			continue;
			IL_0174:
			int num26;
			if (num7 >= array3.Length)
			{
				num3 = 2045155541;
				num26 = num3;
			}
			else
			{
				num3 = 1605069843;
				num26 = num3;
			}
			continue;
			IL_02bb:
			int num27;
			if (num7 == array3.Length)
			{
				num3 = 773703153;
				num27 = num3;
			}
			else
			{
				num3 = 1524750384;
				num27 = num3;
			}
			continue;
			IL_0243:
			list = array2[P_0[num8]];
			int num28;
			if (list != null)
			{
				num3 = 1080940468;
				num28 = num3;
			}
			else
			{
				num3 = 1153480350;
				num28 = num3;
			}
			continue;
			IL_00f4:
			int num29;
			if (num14 >= list.Count)
			{
				num3 = 1153480350;
				num29 = num3;
			}
			else
			{
				num3 = 1729098202;
				num29 = num3;
			}
			continue;
			IL_02a2:
			int num30;
			if (P_1[num6] == null)
			{
				num3 = 520672605;
				num30 = num3;
			}
			else
			{
				num3 = 753907478;
				num30 = num3;
			}
		}
		goto IL_0006;
		IL_0389:
		num = P_1.Length;
		goto IL_038f;
	}

	public static string _Og(byte[] P_0)
	{
		if (P_0 == null)
		{
			goto IL_0006;
		}
		goto IL_00a3;
		IL_0006:
		int num = 1808342402;
		goto IL_000b;
		IL_000b:
		int[] array2 = default;
		byte[][] array = default;
		string result = default;
		int num4 = default;
		int num5 = default;
		int num3 = default;
		string[] _8m = default;
		while (true)
		{
			uint num2;
			switch ((num2 = (uint)(num ^ 0x13D14EAE)) % 18)
			{
			case 8u:
				break;
			case 17u:
				array2 = _vm(P_0, array);
				result = null;
				num4 = 0;
				num = ((int)num2 * -1418857122) ^ -313284528;
				continue;
			case 14u:
				goto IL_0087;
			case 3u:
				goto IL_00a3;
			case 16u:
				return null;
			case 7u:
				num5++;
				num = 1112027693;
				continue;
			case 6u:
				num3 = 0;
				num = ((int)num2 * -1869424662) ^ 0x3CFF30CE;
				continue;
			case 4u:
				num5 = 0;
				num = (int)(num2 * 1797059709) ^ -669325172;
				continue;
			case 13u:
			{
				int num6;
				int num7;
				if (num4 > 0)
				{
					num6 = -1946300358;
					num7 = num6;
				}
				else
				{
					num6 = -1651343748;
					num7 = num6;
				}
				num = num6 ^ (int)(num2 * 252719597);
				continue;
			}
			case 9u:
				goto IL_012e;
			case 5u:
				num4 = array2[num5];
				result = _8m[num5];
				num = ((int)num2 * -561468761) ^ 0x281F07E6;
				continue;
			case 15u:
				goto IL_0167;
			case 12u:
				num = (int)(num2 * 1562429056) ^ -1212155241;
				continue;
			case 2u:
				num = ((int)num2 * -60866586) ^ 0xCB22D29;
				continue;
			case 0u:
				num3++;
				num = (int)(num2 * 1244951637) ^ -1207218293;
				continue;
			case 10u:
				array[num3] = Encoding.UTF8.GetBytes(_8m[num3]);
				num = 1288385026;
				continue;
			case 1u:
				return null;
			default:
				return result;
			}
			break;
			IL_0167:
			int num8;
			if (num5 < _8m.Length)
			{
				num = 774240420;
				num8 = num;
			}
			else
			{
				num = 985236779;
				num8 = num;
			}
			continue;
			IL_012e:
			int num9;
			if (num3 >= _8m.Length)
			{
				num = 516561773;
				num9 = num;
			}
			else
			{
				num = 1035266702;
				num9 = num;
			}
			continue;
			IL_0087:
			int num10;
			if (array2[num5] <= num4)
			{
				num = 737406543;
				num10 = num;
			}
			else
			{
				num = 595602817;
				num10 = num;
			}
		}
		goto IL_0006;
		IL_00a3:
		_8m = _z._8m;
		array = new byte[_8m.Length][];
		num = 1186052542;
		goto IL_000b;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static bool _rE(string P_0)
	{
		try
		{
			string[] array = new string[3];
			List<string> list = default;
			string directoryName = default;
			string text2 = default;
			string directoryName2 = default;
			string text = default;
			string[] array2 = default;
			int num12 = default;
			while (true)
			{
				IL_0008:
				int num = -46689776;
				while (true)
				{
					object obj2;
					int num8;
					uint num2;
					switch ((num2 = (uint)(num ^ -42931261)) % 17)
					{
					case 0u:
						break;
					case 11u:
						list = new List<string>();
						num = (int)(num2 * 1400912737) ^ -1121744714;
						continue;
					case 6u:
						obj2 = Path.GetDirectoryName(directoryName);
						goto IL_0086;
					case 12u:
						array[0] = "Tencent Games\\VALORANT\\live\\VALORANT.exe";
						array[1] = "VALORANT\\live\\VALORANT.exe";
						num = -715905482;
						continue;
					case 10u:
						if (text2 != null)
						{
							num = -1773751392;
							continue;
						}
						goto IL_0289;
					case 13u:
						list.Add(directoryName2);
						num = (int)((num2 * 886013486) ^ 0x5F1083C0);
						continue;
					case 2u:
						text = text2.Substring(0, 2) + "\\";
						num = -1716975067;
						continue;
					case 14u:
					{
						int num15;
						int num16;
						if (string.IsNullOrEmpty(directoryName2))
						{
							num15 = -160360982;
							num16 = num15;
						}
						else
						{
							num15 = -10003896;
							num16 = num15;
						}
						num = num15 ^ ((int)num2 * -1022581362);
						continue;
					}
					case 8u:
						directoryName2 = Path.GetDirectoryName(text2);
						num = (int)((num2 * 131610835) ^ 0x47B21CB2);
						continue;
					case 5u:
						list.Add(text2);
						num = ((int)num2 * -57509636) ^ 0x6943C41A;
						continue;
					case 16u:
						array[2] = "Tencent Games\\VALORANT\\live\\ShooterGame\\Binaries\\Win64\\VALORANT-Win64-Shipping.exe";
						array2 = array;
						num = -255579227;
						continue;
					case 9u:
						directoryName = Path.GetDirectoryName(P_0);
						num = ((int)num2 * -995614221) ^ -1665300447;
						continue;
					case 3u:
					{
						int num6;
						int num7;
						if (!string.IsNullOrEmpty(text2))
						{
							num6 = -1914285443;
							num7 = num6;
						}
						else
						{
							num6 = -619835314;
							num7 = num6;
						}
						num = num6 ^ (int)(num2 * 198740820);
						continue;
					}
					case 1u:
						if (text2.Length >= 2)
						{
							num = -559701123;
							continue;
						}
						goto IL_0289;
					case 15u:
						if (text2[1] == ':')
						{
							num = (int)((num2 * 1167549168) ^ 0x36553DE4);
							continue;
						}
						goto IL_0289;
					case 4u:
						if (directoryName == null)
						{
							obj2 = null;
							goto IL_0086;
						}
						num = ((int)num2 * -232776865) ^ 0x7EA9F103;
						continue;
					default:
						{
							list.Add(text);
							try
							{
								string[] directories = Directory.GetDirectories(text);
								int num3 = 0;
								while (true)
								{
									IL_0255:
									int num4;
									int num5;
									if (num3 >= directories.Length)
									{
										num4 = -915789313;
										num5 = num4;
									}
									else
									{
										num4 = -1969777878;
										num5 = num4;
									}
									while (true)
									{
										switch ((num2 = (uint)(num4 ^ -42931261)) % 5)
										{
										case 0u:
											num4 = -1969777878;
											continue;
										default:
											goto end_IL_021d;
										case 3u:
											list.Add(directories[num3]);
											num4 = -1703539241;
											continue;
										case 1u:
											break;
										case 4u:
											num3++;
											num4 = ((int)num2 * -1582423391) ^ 0xD6957D5;
											continue;
										case 2u:
											goto end_IL_021d;
										}
										goto IL_0255;
										continue;
										end_IL_021d:
										break;
									}
									break;
								}
							}
							catch
							{
							}
							goto IL_0289;
						}
						IL_0086:
						text2 = (string)obj2;
						num = -139760884;
						continue;
						IL_0289:
						num8 = 0;
						while (true)
						{
							IL_028c:
							int num9 = -980898750;
							while (true)
							{
								switch ((num2 = (uint)(num9 ^ -42931261)) % 12)
								{
								case 2u:
									break;
								default:
									goto end_IL_0291;
								case 5u:
									num8++;
									num9 = -1957405395;
									continue;
								case 7u:
								{
									int num11;
									if (string.IsNullOrEmpty(list[num8]))
									{
										num9 = -2036270462;
										num11 = num9;
									}
									else
									{
										num9 = -4559778;
										num11 = num9;
									}
									continue;
								}
								case 11u:
									num12++;
									num9 = -619678808;
									continue;
								case 1u:
									num12 = 0;
									num9 = (int)((num2 * 1101061290) ^ 0x50CAD3DF);
									continue;
								case 8u:
								{
									int num14;
									if (!File.Exists(Path.Combine(list[num8], array2[num12])))
									{
										num9 = -1661442332;
										num14 = num9;
									}
									else
									{
										num9 = -2023608217;
										num14 = num9;
									}
									continue;
								}
								case 3u:
								{
									int num13;
									if (num12 >= array2.Length)
									{
										num9 = -2036270462;
										num13 = num9;
									}
									else
									{
										num9 = -1224127781;
										num13 = num9;
									}
									continue;
								}
								case 10u:
								{
									int num10;
									if (num8 < list.Count)
									{
										num9 = -142206976;
										num10 = num9;
									}
									else
									{
										num9 = -1591609449;
										num10 = num9;
									}
									continue;
								}
								case 4u:
									return true;
								case 6u:
									num9 = ((int)num2 * -798962940) ^ -1967398704;
									continue;
								case 9u:
									num9 = (int)(num2 * 1739911200) ^ -2070823667;
									continue;
								case 0u:
									goto end_IL_0291;
								}
								goto IL_028c;
								continue;
								end_IL_0291:
								break;
							}
							break;
						}
						goto end_IL_000d;
					}
					goto IL_0008;
					continue;
					end_IL_000d:
					break;
				}
				break;
			}
		}
		catch
		{
		}
		return false;
	}

	public static string _Yc(string P_0)
	{
		string result = default;
		try
		{
			if (string.IsNullOrEmpty(P_0))
			{
				goto IL_0008;
			}
			goto IL_005b;
			IL_0008:
			int num = -2096183040;
			goto IL_000d;
			IL_000d:
			int num4 = default;
			string text = default;
			while (true)
			{
				uint num2;
				object obj;
				string text2;
				switch ((num2 = (uint)(num ^ -1575023212)) % 14)
				{
				case 6u:
					break;
				case 10u:
					goto IL_005b;
				case 3u:
					num4 = P_0.IndexOf('"', 1);
					num = (int)(num2 * 629486951) ^ -1211153888;
					continue;
				case 2u:
				{
					int num7;
					int num8;
					if (P_0.Length <= 1)
					{
						num7 = -1522526027;
						num8 = num7;
					}
					else
					{
						num7 = -783060184;
						num8 = num7;
					}
					num = num7 ^ ((int)num2 * -2014874250);
					continue;
				}
				case 4u:
					goto end_IL_0000;
				case 7u:
					goto end_IL_0000;
				case 0u:
				{
					int num9;
					int num10;
					if (P_0[0] == '"')
					{
						num9 = -627038181;
						num10 = num9;
					}
					else
					{
						num9 = -69484407;
						num10 = num9;
					}
					num = num9 ^ (int)(num2 * 1035699617);
					continue;
				}
				case 13u:
				{
					int num5;
					int num6;
					if (num4 <= 1)
					{
						num5 = -348905576;
						num6 = num5;
					}
					else
					{
						num5 = -1005652174;
						num6 = num5;
					}
					num = num5 ^ (int)(num2 * 109557661);
					continue;
				}
				case 11u:
					if (text.Length != 0)
					{
						num = ((int)num2 * -252767091) ^ -1601684031;
						continue;
					}
					obj = null;
					goto IL_01c1;
				case 5u:
					result = P_0.Substring(1, num4 - 1);
					num = (int)((num2 * 489997396) ^ 0x54813C1C);
					continue;
				case 9u:
				{
					int num3 = P_0.IndexOf(' ');
					if (num3 <= 0)
					{
						num = -1579272875;
						continue;
					}
					text2 = P_0.Substring(0, num3);
					goto IL_0196;
				}
				case 12u:
					result = null;
					num = (int)((num2 * 852621614) ^ 0x3334CF99);
					continue;
				case 1u:
					text2 = P_0;
					goto IL_0196;
				default:
					{
						obj = text;
						goto IL_01c1;
					}
					IL_0196:
					text = text2;
					text = text.Trim().Trim('"');
					num = -351794351;
					continue;
					IL_01c1:
					result = (string)obj;
					goto end_IL_0000;
				}
				break;
			}
			goto IL_0008;
			IL_005b:
			P_0 = P_0.Trim();
			num = -1756889696;
			goto IL_000d;
			end_IL_0000:;
		}
		catch
		{
			result = null;
		}
		return result;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static List<string> _HH()
	{
		List<string> list = new List<string>();
		string[] array = default;
		string directoryName = default;
		string text = default;
		string text2 = default;
		while (true)
		{
			int num = 853967027;
			while (true)
			{
				uint num2;
				switch ((num2 = (uint)(num ^ 0x1072B131)) % 3)
				{
				case 2u:
					break;
				case 1u:
					goto IL_0029;
				default:
				{
					array[2] = "HKEY_LOCAL_MACHINE\\SOFTWARE\\Classes\\aclos\\shell\\open\\command";
					array[3] = "HKEY_LOCAL_MACHINE\\SOFTWARE\\WOW6432Node\\Classes\\aclos\\shell\\open\\command";
					string[] array2 = array;
					int num3 = 0;
					while (true)
					{
						if (num3 < array2.Length)
						{
							try
							{
								object value = Registry.GetValue(array2[num3], "", null);
								while (true)
								{
									IL_0081:
									int num4 = 588308893;
									while (true)
									{
										switch ((num2 = (uint)(num4 ^ 0x1072B131)) % 11)
										{
										case 3u:
											break;
										default:
											goto end_IL_0086;
										case 7u:
										{
											int num10;
											int num11;
											if (!string.IsNullOrEmpty(directoryName))
											{
												num10 = 1797270537;
												num11 = num10;
											}
											else
											{
												num10 = 959510366;
												num11 = num10;
											}
											num4 = num10 ^ (int)(num2 * 1951818008);
											continue;
										}
										case 6u:
											goto end_IL_0086;
										case 9u:
											text = value as string;
											num4 = (int)(num2 * 1729642786) ^ -1051638153;
											continue;
										case 1u:
											list.Add(directoryName);
											num4 = ((int)num2 * -1233450098) ^ 0xC2CDEFE;
											continue;
										case 10u:
										{
											int num7;
											int num8;
											if (string.IsNullOrEmpty(text))
											{
												num7 = -1757079349;
												num8 = num7;
											}
											else
											{
												num7 = -378271123;
												num8 = num7;
											}
											num4 = num7 ^ (int)(num2 * 484546602);
											continue;
										}
										case 5u:
											directoryName = Path.GetDirectoryName(text2);
											num4 = 641229417;
											continue;
										case 2u:
										{
											text2 = _Yc(text);
											int num9;
											if (string.IsNullOrEmpty(text2))
											{
												num4 = 1952120717;
												num9 = num4;
											}
											else
											{
												num4 = 1317095969;
												num9 = num4;
											}
											continue;
										}
										case 4u:
										{
											int num5;
											int num6;
											if (!list.Contains(directoryName))
											{
												num5 = -1050330055;
												num6 = num5;
											}
											else
											{
												num5 = -2013764218;
												num6 = num5;
											}
											num4 = num5 ^ (int)(num2 * 2114351773);
											continue;
										}
										case 0u:
											goto end_IL_0086;
										case 8u:
											goto end_IL_0086;
										}
										goto IL_0081;
										continue;
										end_IL_0086:
										break;
									}
									break;
								}
							}
							catch
							{
							}
							num3++;
							goto IL_01da;
						}
						int num12 = 1928710585;
						goto IL_01df;
						IL_01df:
						switch ((num2 = (uint)(num12 ^ 0x1072B131)) % 3)
						{
						case 2u:
							break;
						case 1u:
							continue;
						default:
							return list;
						}
						goto IL_01da;
						IL_01da:
						num12 = 1533129690;
						goto IL_01df;
					}
				}
				}
				break;
				IL_0029:
				array = new string[4] { "HKEY_CURRENT_USER\\Software\\Classes\\aclos\\shell\\open\\command", "HKEY_CLASSES_ROOT\\aclos\\shell\\open\\command", null, null };
				num = 1041997940;
			}
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static void _r(List<_EB> P_0, List<string> P_1, string P_2)
	{
		try
		{
			if (P_2 == null)
			{
				goto IL_0006;
			}
			goto IL_00f0;
			IL_0006:
			int num = -336984008;
			goto IL_000b;
			IL_000b:
			_EB eB = default;
			string fullPath = default;
			while (true)
			{
				int num4;
				int num5;
				int num6;
				uint num2;
				switch ((num2 = (uint)(num ^ -658915819)) % 10)
				{
				case 5u:
					break;
				case 6u:
					return;
				case 4u:
					eB._UC = fullPath;
					eB._0K = Path.GetDirectoryName(Path.GetDirectoryName(fullPath));
					num = ((int)num2 * -2067098181) ^ 0x11D2B691;
					continue;
				case 3u:
					return;
				case 9u:
					goto IL_009e;
				case 7u:
					P_1.Add(fullPath);
					eB = new _EB();
					num = -1530183751;
					continue;
				case 8u:
					eB._Ik = _oG(fullPath);
					num = (int)((num2 * 1414301106) ^ 0x641BA84D);
					continue;
				case 0u:
					goto IL_00f0;
				case 1u:
					return;
				default:
					{
						eB._aI = _rE(eB._0K);
						try
						{
							string path = Path.Combine(eB._0K, "无畏契约登录器.exe");
							if (File.Exists(path))
							{
								while (true)
								{
									IL_0159:
									int num3 = -938929496;
									while (true)
									{
										switch ((num2 = (uint)(num3 ^ -658915819)) % 3)
										{
										case 2u:
											break;
										default:
											goto end_IL_015e;
										case 1u:
											goto IL_017c;
										case 0u:
											goto end_IL_015e;
										}
										goto IL_0159;
										IL_017c:
										eB._4i = File.GetLastWriteTime(path);
										num3 = ((int)num2 * -962962297) ^ -213755821;
										continue;
										end_IL_015e:
										break;
									}
									break;
								}
							}
						}
						catch
						{
						}
						num4 = 0;
						try
						{
							num4 = (int)(eB._4i - new DateTime(2000, 1, 1)).TotalDays;
						}
						catch
						{
							num4 = 0;
						}
						if (num4 < 0)
						{
							goto IL_01cc;
						}
						goto IL_0211;
					}
					IL_01cc:
					num5 = -1335334623;
					goto IL_01d1;
					IL_0211:
					if (num4 <= 999999)
					{
						num5 = -50528913;
						num6 = num5;
					}
					else
					{
						num5 = -1447026326;
						num6 = num5;
					}
					goto IL_01d1;
					IL_01d1:
					while (true)
					{
						switch ((num2 = (uint)(num5 ^ -658915819)) % 7)
						{
						case 2u:
							break;
						default:
							return;
						case 6u:
							num4 = 0;
							num5 = (int)(num2 * 2116925792) ^ -1280141635;
							continue;
						case 0u:
							goto IL_0211;
						case 5u:
							num4 = 999999;
							num5 = (int)((num2 * 1857573616) ^ 0x7098C87F);
							continue;
						case 1u:
							P_0.Add(eB);
							num5 = ((int)num2 * -1993652412) ^ -1910787890;
							continue;
						case 4u:
							eB._2J = (eB._aI ? 1000000 : 0) + num4;
							num5 = -90383266;
							continue;
						case 3u:
							return;
						}
						break;
					}
					goto IL_01cc;
				}
				break;
				IL_009e:
				int num7;
				if (File.Exists(fullPath))
				{
					num = -132770096;
					num7 = num;
				}
				else
				{
					num = -1441881051;
					num7 = num;
				}
			}
			goto IL_0006;
			IL_00f0:
			fullPath = Path.GetFullPath(P_2);
			int num8;
			if (P_1.Contains(fullPath))
			{
				num = -1091558588;
				num8 = num;
			}
			else
			{
				num = -1492552308;
				num8 = num;
			}
			goto IL_000b;
		}
		catch
		{
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static void _of(string P_0, int P_1, int P_2, List<_EB> P_3, List<string> P_4, ref int P_5)
	{
		if (P_5 <= 0)
		{
			return;
		}
		try
		{
			P_5--;
			string[] array = default;
			try
			{
				array = Directory.GetFiles(P_0, "*.exe");
			}
			catch
			{
				while (true)
				{
					IL_0020:
					int num = 300657441;
					while (true)
					{
						uint num2;
						switch ((num2 = (uint)(num ^ 0x42208EE4)) % 3)
						{
						case 0u:
							break;
						default:
							goto end_IL_0025;
						case 1u:
							goto IL_0043;
						case 2u:
							goto end_IL_0025;
						}
						goto IL_0020;
						IL_0043:
						array = new string[0];
						num = ((int)num2 * -1755436281) ^ 0x37EB2D78;
						continue;
						end_IL_0025:
						break;
					}
					break;
				}
			}
			int num3 = 0;
			string fileName = default;
			string fileName2 = default;
			while (true)
			{
				int num4 = 1837449298;
				while (true)
				{
					uint num2;
					switch ((num2 = (uint)(num4 ^ 0x42208EE4)) % 11)
					{
					case 9u:
						break;
					default:
						return;
					case 6u:
					{
						int num18;
						if (!fileName.Equals("aclos-launcher.exe", StringComparison.OrdinalIgnoreCase))
						{
							num4 = 1194763419;
							num18 = num4;
						}
						else
						{
							num4 = 220418176;
							num18 = num4;
						}
						continue;
					}
					case 0u:
						_r(P_3, P_4, Path.Combine(P_0, "resources\\app.asar"));
						num4 = 1194763419;
						continue;
					case 1u:
						num4 = ((int)num2 * -1843766589) ^ 0xA63E527;
						continue;
					case 3u:
						num3++;
						num4 = 1779930501;
						continue;
					case 5u:
					{
						int num16;
						int num17;
						if (P_1 >= P_2)
						{
							num16 = -591729922;
							num17 = num16;
						}
						else
						{
							num16 = -1569032012;
							num17 = num16;
						}
						num4 = num16 ^ (int)(num2 * 1477283955);
						continue;
					}
					case 8u:
					{
						int num6;
						if (fileName.IndexOf("登录器", StringComparison.Ordinal) < 0)
						{
							num4 = 1352111713;
							num6 = num4;
						}
						else
						{
							num4 = 220418176;
							num6 = num4;
						}
						continue;
					}
					case 2u:
					{
						if (P_5 <= 0)
						{
							num4 = (int)(num2 * 2135542799) ^ -1767775296;
							continue;
						}
						string[] directories;
						try
						{
							directories = Directory.GetDirectories(P_0);
						}
						catch
						{
							return;
						}
						int num7 = 0;
						while (true)
						{
							int num8 = 171459622;
							while (true)
							{
								switch ((num2 = (uint)(num8 ^ 0x42208EE4)) % 11)
								{
								case 4u:
									break;
								default:
									return;
								case 1u:
									num8 = ((int)num2 * -1692822562) ^ 0x761CC8F2;
									continue;
								case 0u:
								{
									_of(directories[num7], P_1 + 1, P_2, P_3, P_4, ref P_5);
									int num10;
									int num11;
									if (P_5 <= 0)
									{
										num10 = 1665175653;
										num11 = num10;
									}
									else
									{
										num10 = 182147669;
										num11 = num10;
									}
									num8 = num10 ^ (int)(num2 * 912056275);
									continue;
								}
								case 9u:
									return;
								case 6u:
									num7++;
									num8 = 1925444302;
									continue;
								case 5u:
								{
									fileName2 = Path.GetFileName(directories[num7]);
									int num15;
									if (fileName2.Equals("node_modules", StringComparison.OrdinalIgnoreCase))
									{
										num8 = 1756459878;
										num15 = num8;
									}
									else
									{
										num8 = 753361098;
										num15 = num8;
									}
									continue;
								}
								case 10u:
								{
									int num12;
									if (!fileName2.Equals("Windows", StringComparison.OrdinalIgnoreCase))
									{
										num8 = 1931577551;
										num12 = num8;
									}
									else
									{
										num8 = 1756459878;
										num12 = num8;
									}
									continue;
								}
								case 2u:
								{
									int num14;
									if (num7 < directories.Length)
									{
										num8 = 2007274465;
										num14 = num8;
									}
									else
									{
										num8 = 1414209180;
										num14 = num8;
									}
									continue;
								}
								case 7u:
								{
									int num13;
									if (!fileName2.Equals("$Recycle.Bin", StringComparison.OrdinalIgnoreCase))
									{
										num8 = 866099155;
										num13 = num8;
									}
									else
									{
										num8 = 1756459878;
										num13 = num8;
									}
									continue;
								}
								case 3u:
								{
									int num9;
									if (fileName2.Equals("System Volume Information", StringComparison.OrdinalIgnoreCase))
									{
										num8 = 1756459878;
										num9 = num8;
									}
									else
									{
										num8 = 1331141573;
										num9 = num8;
									}
									continue;
								}
								case 8u:
									return;
								}
								break;
							}
						}
					}
					case 10u:
						fileName = Path.GetFileName(array[num3]);
						num4 = 1814936616;
						continue;
					case 4u:
					{
						int num5;
						if (num3 < array.Length)
						{
							num4 = 548582192;
							num5 = num4;
						}
						else
						{
							num4 = 1543750825;
							num5 = num4;
						}
						continue;
					}
					case 7u:
						return;
					}
					break;
				}
			}
		}
		catch
		{
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static List<_EB> _dg()
	{
		List<_EB> list = new List<_EB>();
		List<string> list2 = new List<string>();
		List<string> list3 = new List<string>();
		try
		{
			List<string> list4 = _HH();
			int num3 = default;
			string text = default;
			string text2 = default;
			while (true)
			{
				IL_0018:
				int num = -1876094874;
				while (true)
				{
					uint num2;
					int num4;
					switch ((num2 = (uint)(num ^ -1038727539)) % 5)
					{
					case 0u:
						break;
					case 2u:
						num3 = 0;
						goto IL_00f9;
					case 3u:
						text = Path.Combine(list4[num3], "Launcher\\resources\\app.asar");
						num = -1999980222;
						continue;
					case 1u:
						text2 = Path.Combine(list4[num3], "resources\\app.asar");
						num = -1788741214;
						continue;
					default:
						{
							_r(list, list2, text);
							_r(list, list2, text2);
							try
							{
								list3.Add(Path.GetFullPath(text));
							}
							catch
							{
							}
							try
							{
								list3.Add(Path.GetFullPath(text2));
							}
							catch
							{
							}
							num3++;
							goto IL_00d6;
						}
						IL_00db:
						switch ((num2 = (uint)(num4 ^ -1038727539)) % 3)
						{
						case 0u:
							break;
						default:
							goto end_IL_001d;
						case 1u:
							goto IL_00f9;
						case 2u:
							goto end_IL_001d;
						}
						goto IL_00d6;
						IL_00d6:
						num4 = -2138216012;
						goto IL_00db;
						IL_00f9:
						if (num3 < list4.Count)
						{
							goto case 3u;
						}
						num4 = -366005329;
						goto IL_00db;
					}
					goto IL_0018;
					continue;
					end_IL_001d:
					break;
				}
				break;
			}
		}
		catch
		{
		}
		try
		{
			string[] array = new string[2] { "SOFTWARE\\WOW6432Node\\Microsoft\\Windows\\CurrentVersion\\Uninstall", null };
			string text5 = default;
			RegistryKey registryKey = default;
			string text3 = default;
			string[] subKeyNames = default;
			RegistryKey registryKey2 = default;
			string[] array4 = default;
			string[] array5 = default;
			int num8 = default;
			string text7 = default;
			int num6 = default;
			int num11 = default;
			RegistryKey[] array3 = default;
			RegistryKey[] array6 = default;
			string text6 = default;
			string[] array2 = default;
			int num7 = default;
			string text4 = default;
			while (true)
			{
				IL_0126:
				int num5 = -1790770896;
				while (true)
				{
					int num9;
					uint num2;
					switch ((num2 = (uint)(num5 ^ -1038727539)) % 28)
					{
					case 4u:
						break;
					case 9u:
						array[1] = "SOFTWARE\\Microsoft\\Windows\\CurrentVersion\\Uninstall";
						num5 = -477495004;
						continue;
					case 16u:
						text5 = registryKey.GetValue("DisplayName") as string;
						num5 = -184199139;
						continue;
					case 14u:
						if (!string.IsNullOrEmpty(text3))
						{
							num5 = (int)((num2 * 576508920) ^ 0x25984DA4);
							continue;
						}
						goto IL_0539;
					case 22u:
						subKeyNames = registryKey2.GetSubKeyNames();
						num5 = ((int)num2 * -1990301316) ^ -1861878891;
						continue;
					case 25u:
						array4 = array5;
						num5 = ((int)num2 * -1284497092) ^ -809324492;
						continue;
					case 13u:
						num8 = 0;
						goto IL_0549;
					case 12u:
						array5[1] = text7;
						num5 = (int)(num2 * 318463723) ^ -1928324532;
						continue;
					case 17u:
						if (registryKey != null)
						{
							num5 = ((int)num2 * -317563016) ^ -565447027;
							continue;
						}
						goto IL_058d;
					case 18u:
						num6 = 0;
						num5 = -1153017270;
						continue;
					case 3u:
						num11 = 0;
						goto IL_055e;
					case 8u:
						array3[1] = Registry.CurrentUser;
						array6 = array3;
						num5 = ((int)num2 * -2110385574) ^ 0x51D25FFE;
						continue;
					case 1u:
					{
						int num10;
						if (text5.IndexOf("无畏契约") < 0)
						{
							num5 = -1027233133;
							num10 = num5;
						}
						else
						{
							num5 = -1020482558;
							num10 = num5;
						}
						continue;
					}
					case 20u:
						text3 = array4[num8];
						num5 = -1664558929;
						continue;
					case 6u:
						registryKey.Close();
						num5 = (int)((num2 * 665993443) ^ 0x2262450C);
						continue;
					case 23u:
						array5[0] = text6;
						num5 = ((int)num2 * -1253409062) ^ 0xAF93B0F;
						continue;
					case 27u:
						array5 = new string[2];
						num5 = -1307468638;
						continue;
					case 0u:
						text7 = registryKey.GetValue("UninstallString") as string;
						num5 = -1186279149;
						continue;
					case 15u:
						if (text5 != null)
						{
							num5 = ((int)num2 * -1734555380) ^ -1941466992;
							continue;
						}
						goto IL_058d;
					case 26u:
						text6 = registryKey.GetValue("InstallLocation") as string;
						num5 = -1920260573;
						continue;
					case 10u:
						if (text5.IndexOf("ACLOS", StringComparison.OrdinalIgnoreCase) >= 0)
						{
							num5 = -1020482558;
							continue;
						}
						goto IL_058d;
					case 21u:
						array2 = array;
						array3 = new RegistryKey[2]
						{
							Registry.LocalMachine,
							null
						};
						num5 = (int)(num2 * 7341014) ^ -561542621;
						continue;
					case 24u:
						num7 = 0;
						num5 = ((int)num2 * -123312945) ^ -1974723453;
						continue;
					case 7u:
						registryKey2 = array6[num11].OpenSubKey(array2[num6]);
						if (registryKey2 != null)
						{
							num5 = -912177041;
							continue;
						}
						goto IL_050c;
					case 19u:
						registryKey = registryKey2.OpenSubKey(subKeyNames[num7]);
						num5 = -1442840596;
						continue;
					default:
						text3 = text3.Trim().Trim('"');
						text4 = null;
						try
						{
							text4 = Path.GetDirectoryName(text3);
						}
						catch
						{
							goto IL_0539;
						}
						if (!string.IsNullOrEmpty(text4))
						{
							goto IL_04ab;
						}
						goto IL_0539;
					case 11u:
						goto IL_04fa;
					case 2u:
						goto IL_059d;
						IL_0549:
						if (num8 < array4.Length)
						{
							goto case 20u;
						}
						num9 = -1401652483;
						goto IL_04b0;
						IL_04ab:
						num9 = -1444415406;
						goto IL_04b0;
						IL_04fa:
						if (num6 < array2.Length)
						{
							goto case 7u;
						}
						num9 = -1998449733;
						goto IL_04b0;
						IL_0539:
						num8++;
						num9 = -226838208;
						goto IL_04b0;
						IL_04b0:
						while (true)
						{
							switch ((num2 = (uint)(num9 ^ -1038727539)) % 13)
							{
							case 10u:
								break;
							default:
								goto end_IL_012b;
							case 2u:
								goto IL_04fa;
							case 9u:
								goto IL_050c;
							case 11u:
								_r(list, list2, Path.Combine(text4, "resources\\app.asar"));
								num9 = -115875778;
								continue;
							case 6u:
								goto IL_0539;
							case 12u:
								goto IL_0549;
							case 4u:
								goto IL_055e;
							case 5u:
								registryKey2.Close();
								num9 = ((int)num2 * -1349774515) ^ 0xE7B1836;
								continue;
							case 3u:
								goto IL_058d;
							case 8u:
								goto IL_059d;
							case 7u:
								_r(list, list2, Path.Combine(text4, "Launcher\\resources\\app.asar"));
								num9 = -152585900;
								continue;
							case 0u:
								num11++;
								num9 = (int)((num2 * 2066122090) ^ 0x8FBA46A);
								continue;
							case 1u:
								goto end_IL_012b;
							}
							break;
						}
						goto IL_04ab;
						IL_059d:
						if (num7 < subKeyNames.Length)
						{
							goto case 19u;
						}
						num9 = -1398110558;
						goto IL_04b0;
						IL_058d:
						num7++;
						num9 = -1522964643;
						goto IL_04b0;
						IL_055e:
						if (num11 < array6.Length)
						{
							goto case 18u;
						}
						num9 = -209020313;
						goto IL_04b0;
						IL_050c:
						num6++;
						num9 = -1927548348;
						goto IL_04b0;
					}
					goto IL_0126;
					continue;
					end_IL_012b:
					break;
				}
				break;
			}
		}
		catch
		{
		}
		try
		{
			DriveInfo[] drives = DriveInfo.GetDrives();
			string[] array8 = default;
			string[] array7 = default;
			int num13 = default;
			string fullName = default;
			int num16 = default;
			string[] directories = default;
			int num14 = default;
			int num17 = default;
			string[] directories2 = default;
			while (true)
			{
				IL_05f7:
				int num12 = -1733732756;
				while (true)
				{
					int num15;
					int num18;
					uint num2;
					switch ((num2 = (uint)(num12 ^ -1038727539)) % 14)
					{
					case 13u:
						break;
					case 3u:
						array8[4] = "VALORANT\\Launcher\\resources\\app.asar";
						array8[5] = "VALORANT\\live\\Launcher\\resources\\app.asar";
						array7 = array8;
						num13 = 0;
						num12 = -343015565;
						continue;
					case 0u:
						_r(list, list2, Path.Combine(fullName, array7[num13]));
						num12 = -1645871109;
						continue;
					case 12u:
						array8[3] = "Launcher\\resources\\app.asar";
						num12 = -2128095192;
						continue;
					case 2u:
						if (drives[num16].DriveType == DriveType.Fixed)
						{
							num12 = -1023573853;
							continue;
						}
						goto IL_08c3;
					case 7u:
						fullName = drives[num16].RootDirectory.FullName;
						num12 = (int)((num2 * 1339512635) ^ 0x4621AEFC);
						continue;
					case 5u:
						num16 = 0;
						num12 = ((int)num2 * -1195594286) ^ 0x5F60A228;
						continue;
					case 10u:
						array8 = new string[6] { "Tencent Games\\VALORANT\\Launcher\\resources\\app.asar", null, null, null, null, null };
						num12 = -2043756632;
						continue;
					case 6u:
						if (drives[num16].IsReady)
						{
							num12 = (int)((num2 * 2123591988) ^ 0x3B2FA294);
							continue;
						}
						goto IL_08c3;
					case 4u:
						num13++;
						num12 = ((int)num2 * -1299131155) ^ -492705264;
						continue;
					case 9u:
						array8[1] = "Tencent Games\\VALORANT\\live\\Launcher\\resources\\app.asar";
						array8[2] = "ACLOS\\Launcher\\resources\\app.asar";
						num12 = -1537745591;
						continue;
					case 8u:
						num12 = ((int)num2 * -1772472612) ^ 0x3862EA66;
						continue;
					default:
						if (num13 < array7.Length)
						{
							goto case 0u;
						}
						try
						{
							directories = Directory.GetDirectories(fullName);
						}
						catch
						{
							goto IL_08c3;
						}
						num14 = 0;
						goto IL_08ec;
					case 1u:
						goto IL_08b1;
						IL_088e:
						num14++;
						num15 = -1917144529;
						goto IL_0854;
						IL_08d0:
						if (num17 < directories2.Length)
						{
							num15 = -270777151;
							num18 = num15;
						}
						else
						{
							num15 = -1338972082;
							num18 = num15;
						}
						goto IL_0854;
						IL_08c3:
						num16++;
						num15 = -463283610;
						goto IL_0854;
						IL_0854:
						while (true)
						{
							switch ((num2 = (uint)(num15 ^ -1038727539)) % 9)
							{
							case 3u:
								num15 = -270777151;
								continue;
							case 2u:
								goto IL_088e;
							case 1u:
								num17++;
								num15 = ((int)num2 * -2062301892) ^ 0x78C79DA3;
								continue;
							case 8u:
								goto IL_08b1;
							case 6u:
								goto IL_08c3;
							case 7u:
								goto IL_08d0;
							case 0u:
								goto IL_08ec;
							case 4u:
								_r(list, list2, Path.Combine(directories2[num17], "ACLOS\\Launcher\\resources\\app.asar"));
								_r(list, list2, Path.Combine(directories2[num17], "Launcher\\resources\\app.asar"));
								num15 = -149299455;
								continue;
							case 5u:
								break;
							}
							break;
						}
						goto end_IL_05fc;
						IL_08ec:
						if (num14 < directories.Length)
						{
							while (true)
							{
								_r(list, list2, Path.Combine(directories[num14], "ACLOS\\Launcher\\resources\\app.asar"));
								_r(list, list2, Path.Combine(directories[num14], "Launcher\\resources\\app.asar"));
								int num19 = -836395653;
								while (true)
								{
									switch ((num2 = (uint)(num19 ^ -1038727539)) % 3)
									{
									case 2u:
										num19 = -2144347483;
										continue;
									case 1u:
										break;
									default:
										goto end_IL_07e4;
									}
									break;
								}
								continue;
								end_IL_07e4:
								break;
							}
							_r(list, list2, Path.Combine(directories[num14], "ACLOS\\resources\\app.asar"));
							try
							{
								directories2 = Directory.GetDirectories(directories[num14]);
							}
							catch
							{
								goto IL_088e;
							}
							num17 = 0;
							goto IL_08d0;
						}
						num15 = -1175872011;
						goto IL_0854;
						IL_08b1:
						if (num16 < drives.Length)
						{
							goto case 2u;
						}
						num15 = -1872707319;
						goto IL_0854;
					}
					goto IL_05f7;
					continue;
					end_IL_05fc:
					break;
				}
				break;
			}
		}
		catch
		{
		}
		try
		{
			int num20 = 40000;
			DriveInfo[] drives2 = default;
			int num22 = default;
			while (true)
			{
				IL_0949:
				int num21 = -505087836;
				while (true)
				{
					uint num2;
					switch ((num2 = (uint)(num21 ^ -1038727539)) % 4)
					{
					case 3u:
						break;
					case 1u:
						drives2 = DriveInfo.GetDrives();
						num21 = ((int)num2 * -1592339164) ^ -936628585;
						continue;
					case 2u:
						num22 = 0;
						num21 = (int)((num2 * 2000880287) ^ 0x4136A5E7);
						continue;
					default:
						while (true)
						{
							if (num22 < drives2.Length)
							{
								try
								{
									if (!drives2[num22].IsReady)
									{
										goto IL_09ab;
									}
									goto IL_0a17;
									IL_09ab:
									int num23 = -1171100989;
									goto IL_09b0;
									IL_09b0:
									while (true)
									{
										switch ((num2 = (uint)(num23 ^ -1038727539)) % 7)
										{
										case 0u:
											break;
										default:
											goto end_IL_099f;
										case 6u:
											_of(drives2[num22].RootDirectory.FullName, 0, 4, list, list2, ref num20);
											num23 = -575546273;
											continue;
										case 3u:
											goto IL_0a17;
										case 4u:
										{
											int num24;
											int num25;
											if (drives2[num22].DriveType == DriveType.Removable)
											{
												num24 = 1562228700;
												num25 = num24;
											}
											else
											{
												num24 = 1973591440;
												num25 = num24;
											}
											num23 = num24 ^ (int)(num2 * 1476970292);
											continue;
										}
										case 1u:
											goto end_IL_099f;
										case 2u:
										case 5u:
											goto IL_0aa8;
										}
										break;
									}
									goto IL_09ab;
									IL_0a17:
									int num26;
									if (drives2[num22].DriveType != DriveType.Fixed)
									{
										num23 = -1225411818;
										num26 = num23;
									}
									else
									{
										num23 = -1173563488;
										num26 = num23;
									}
									goto IL_09b0;
									end_IL_099f:;
								}
								catch
								{
								}
								if (num20 <= 0)
								{
									break;
								}
								goto IL_0a81;
							}
							int num27 = -1908754036;
							goto IL_0a86;
							IL_0aa8:
							num22++;
							num27 = -1117616617;
							goto IL_0a86;
							IL_0a86:
							switch ((num2 = (uint)(num27 ^ -1038727539)) % 4)
							{
							case 0u:
								break;
							default:
								goto end_IL_0ab5;
							case 3u:
								goto IL_0aa8;
							case 2u:
								continue;
							case 1u:
								goto end_IL_0ab5;
							}
							goto IL_0a81;
							IL_0a81:
							num27 = -350279858;
							goto IL_0a86;
							continue;
							end_IL_0ab5:
							break;
						}
						goto end_IL_094e;
					}
					goto IL_0949;
					continue;
					end_IL_094e:
					break;
				}
				break;
			}
		}
		catch
		{
		}
		int num28 = 0;
		_EB eB = default;
		while (true)
		{
			int num29 = -312052396;
			while (true)
			{
				uint num2;
				switch ((num2 = (uint)(num29 ^ -1038727539)) % 11)
				{
				case 4u:
					break;
				case 9u:
				{
					int num32;
					if (eB._aI)
					{
						num29 = -1369159212;
						num32 = num29;
					}
					else
					{
						num29 = -1533552907;
						num32 = num29;
					}
					continue;
				}
				case 0u:
				{
					eB = list[num28];
					int num31;
					if (list3.Contains(eB._UC))
					{
						num29 = -1731638710;
						num31 = num29;
					}
					else
					{
						num29 = -1862830221;
						num31 = num29;
					}
					continue;
				}
				case 3u:
					num28++;
					num29 = -1268276794;
					continue;
				case 7u:
					num29 = ((int)num2 * -964199481) ^ 0x42F73169;
					continue;
				case 10u:
				{
					int num30;
					if (num28 >= list.Count)
					{
						num29 = -593628859;
						num30 = num29;
					}
					else
					{
						num29 = -614985678;
						num30 = num29;
					}
					continue;
				}
				case 8u:
					eB._7m = true;
					eB._NC = "注册表 aclos:// 协议指向这里";
					eB._2J += 100000000;
					num29 = -766120208;
					continue;
				case 2u:
					num29 = (int)((num2 * 450646487) ^ 0x2723C7F6);
					continue;
				case 6u:
					eB._NC = "旁边有游戏本体";
					num29 = -337679129;
					continue;
				case 1u:
					eB._NC = "残留/备份, 没找到游戏本体";
					num29 = -766120208;
					continue;
				default:
					list.Sort((_EB P_0, _EB P_1) => P_1._2J.CompareTo(P_0._2J));
					return list;
				}
				break;
			}
		}
	}

	public static string _DI()
	{
		List<_EB> list = _dg();
		while (true)
		{
			int num = 1637520634;
			while (true)
			{
				uint num2;
				int num3;
				switch ((num2 = (uint)(num ^ 0x3F45C4A7)) % 4)
				{
				case 3u:
					break;
				case 1u:
				{
					int num4;
					if (list.Count == 0)
					{
						num3 = -186991009;
						num4 = num3;
					}
					else
					{
						num3 = -1489374851;
						num4 = num3;
					}
					goto IL_0042;
				}
				case 2u:
					return null;
				default:
					return list[0]._UC;
				}
				break;
				IL_0042:
				num = num3 ^ ((int)num2 * -272327854);
			}
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static bool _ul()
	{
		string[] array = new string[2];
		string[] array2 = default;
		bool result = default;
		while (true)
		{
			int num = -1414534253;
			while (true)
			{
				uint num2;
				switch ((num2 = (uint)(num ^ -1237605215)) % 5)
				{
				case 2u:
					break;
				case 1u:
					array[0] = "VALORANT";
					num = -517883948;
					continue;
				case 4u:
					array[1] = "VALORANT-Win64-Shipping";
					num = -911881940;
					continue;
				case 0u:
					array2 = array;
					num = (int)((num2 * 1186355023) ^ 0x1A6A72B8);
					continue;
				default:
				{
					int num3 = 0;
					while (true)
					{
						if (num3 < array2.Length)
						{
							try
							{
								if (Process.GetProcessesByName(array2[num3]).Length > 0)
								{
									while (true)
									{
										switch ((num2 = 1673105089u) % 3)
										{
										case 2u:
											break;
										default:
											goto end_IL_0079;
										case 1u:
											result = true;
											return result;
										case 0u:
											goto end_IL_0079;
										}
										continue;
										end_IL_0079:
										break;
									}
								}
							}
							catch
							{
							}
							num3++;
							goto IL_00b9;
						}
						int num4 = -65226716;
						goto IL_00be;
						IL_00be:
						switch ((num2 = (uint)(num4 ^ -1237605215)) % 4)
						{
						case 0u:
							break;
						case 2u:
							continue;
						case 1u:
							return false;
						default:
							return result;
						}
						goto IL_00b9;
						IL_00b9:
						num4 = -324040257;
						goto IL_00be;
					}
				}
				}
				break;
			}
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static bool _dE()
	{
		string[] array = new string[5];
		string[] array2 = default;
		int num3 = default;
		bool result = default;
		while (true)
		{
			int num = 821845029;
			while (true)
			{
				uint num2;
				switch ((num2 = (uint)(num ^ 0x3A7D93C1)) % 6)
				{
				case 0u:
					break;
				case 2u:
					array[3] = "无畏契约登录器";
					array[4] = "aclos-launcher";
					array2 = array;
					num3 = 0;
					num = 182426694;
					continue;
				case 1u:
					array[2] = "RiotClientServices";
					num = 1176036841;
					continue;
				case 5u:
					array[1] = "VALORANT-Win64-Shipping";
					num = 719579612;
					continue;
				case 4u:
					array[0] = "VALORANT";
					num = 1200665448;
					continue;
				default:
					while (true)
					{
						if (num3 < array2.Length)
						{
							try
							{
								if (Process.GetProcessesByName(array2[num3]).Length > 0)
								{
									while (true)
									{
										IL_00a2:
										int num4 = 2086807720;
										while (true)
										{
											switch ((num2 = (uint)(num4 ^ 0x3A7D93C1)) % 4)
											{
											case 0u:
												break;
											default:
												goto end_IL_00a7;
											case 1u:
												goto IL_00c9;
											case 2u:
												goto end_IL_00a7;
											case 3u:
												goto end_IL_011d;
											}
											goto IL_00a2;
											IL_00c9:
											result = true;
											num4 = (int)(num2 * 1505195062) ^ -215593052;
											continue;
											end_IL_00a7:
											break;
										}
										break;
									}
								}
							}
							catch
							{
							}
							num3++;
							goto IL_00f6;
						}
						int num5 = 233001994;
						goto IL_00fb;
						IL_00fb:
						switch ((num2 = (uint)(num5 ^ 0x3A7D93C1)) % 4)
						{
						case 0u:
							break;
						case 2u:
							continue;
						case 3u:
							return false;
						default:
							goto end_IL_011d;
						}
						goto IL_00f6;
						IL_00f6:
						num5 = 1328018423;
						goto IL_00fb;
						continue;
						end_IL_011d:
						break;
					}
					return result;
				}
				break;
			}
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static int _kC()
	{
		string[] array = new string[4] { "VALORANT", "VALORANT-Win64-Shipping", null, null };
		string[] array2 = default;
		int num5 = default;
		int num3 = default;
		while (true)
		{
			int num = -531319778;
			while (true)
			{
				uint num2;
				switch ((num2 = (uint)(num ^ -1851131016)) % 5)
				{
				case 0u:
					break;
				case 2u:
					array[2] = "无畏契约登录器";
					array[3] = "RiotClientServices";
					num = -588236180;
					continue;
				case 4u:
					array2 = array;
					num = ((int)num2 * -995844400) ^ -755199425;
					continue;
				case 1u:
					num5 = 0;
					num3 = 0;
					num = (int)(num2 * 1939058912) ^ -723561997;
					continue;
				default:
					while (true)
					{
						if (num3 < array2.Length)
						{
							try
							{
								Process[] processesByName = Process.GetProcessesByName(array2[num3]);
								int num4 = 0;
								while (true)
								{
									if (num4 < processesByName.Length)
									{
										try
										{
											processesByName[num4].Kill();
											num5++;
											try
											{
												processesByName[num4].WaitForExit(5000);
											}
											catch
											{
											}
										}
										catch
										{
										}
										try
										{
											processesByName[num4].Dispose();
										}
										catch
										{
										}
										num4++;
										goto IL_00de;
									}
									int num6 = -995322149;
									goto IL_00e3;
									IL_00de:
									num6 = -1524637546;
									goto IL_00e3;
									IL_00e3:
									switch ((num2 = (uint)(num6 ^ -1851131016)) % 3)
									{
									case 0u:
										break;
									default:
										goto end_IL_0101;
									case 1u:
										continue;
									case 2u:
										goto end_IL_0101;
									}
									goto IL_00de;
									continue;
									end_IL_0101:
									break;
								}
							}
							catch
							{
							}
							num3++;
							goto IL_0118;
						}
						int num7 = -701282528;
						goto IL_011d;
						IL_011d:
						switch ((num2 = (uint)(num7 ^ -1851131016)) % 3)
						{
						case 2u:
							break;
						case 1u:
							continue;
						default:
							return num5;
						}
						goto IL_0118;
						IL_0118:
						num7 = -821088;
						goto IL_011d;
					}
				}
				break;
			}
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static string _Bc(string P_0)
	{
		return "-culture=" + ((P_0 == null) ? "" : P_0) + " -riot-config-region=valpp -riot-config-endpoint=https://alpha1-clientconfig.val.qq.com:8093 -patchline=lkg-china-shipping -ares-deployment=alpha1 -config-endpoint=https://alpha1-shared-redge.val.qq.com:443";
	}

	public static void _Pm(string P_0, string P_1)
	{
		_qC(P_0, P_1, true);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static bool _qC(string P_0, string P_1, bool P_2)
	{
		string text = Path.Combine(P_0, "aclos_client_config.ini");
		StringBuilder stringBuilder = default;
		while (true)
		{
			int num = -145450015;
			while (true)
			{
				uint num2;
				switch ((num2 = (uint)(num ^ -728490385)) % 9)
				{
				case 8u:
					break;
				case 5u:
					stringBuilder.AppendLine("Patch.CheckUpdate.skip = true");
					num = -1416164046;
					continue;
				case 0u:
					stringBuilder.AppendLine("Game.Start.Args = " + _Bc(P_1));
					num = -314768094;
					continue;
				case 3u:
					stringBuilder.AppendLine();
					num = ((int)num2 * -1886550272) ^ -2116362035;
					continue;
				case 6u:
					stringBuilder.AppendLine();
					num = -104991560;
					continue;
				case 2u:
					num = ((int)num2 * -2131303551) ^ 0x2FABCC65;
					continue;
				case 1u:
					stringBuilder = new StringBuilder();
					stringBuilder.AppendLine("[Game]");
					num = -644762433;
					continue;
				case 4u:
				{
					stringBuilder.AppendLine("[Patch]");
					int num4;
					if (!P_2)
					{
						num = -1045926846;
						num4 = num;
					}
					else
					{
						num = -115063002;
						num4 = num;
					}
					continue;
				}
				default:
				{
					string text2 = text + ".tmp";
					try
					{
						File.WriteAllText(text2, stringBuilder.ToString(), new UTF8Encoding(encoderShouldEmitUTF8Identifier: false));
						if (File.Exists(text))
						{
							try
							{
								File.Replace(text2, text, null);
							}
							catch
							{
								File.Copy(text2, text, overwrite: true);
								try
								{
									File.Delete(text2);
								}
								catch
								{
								}
							}
						}
						else
						{
							File.Move(text2, text);
						}
						return true;
					}
					catch
					{
						try
						{
							if (File.Exists(text2))
							{
								while (true)
								{
									IL_0165:
									int num3 = -16611821;
									while (true)
									{
										switch ((num2 = (uint)(num3 ^ -728490385)) % 3)
										{
										case 2u:
											break;
										default:
											goto end_IL_016a;
										case 1u:
											goto IL_0188;
										case 0u:
											goto end_IL_016a;
										}
										goto IL_0165;
										IL_0188:
										File.Delete(text2);
										num3 = ((int)num2 * -1655663863) ^ 0x32D3C5C;
										continue;
										end_IL_016a:
										break;
									}
									break;
								}
							}
						}
						catch
						{
						}
						return false;
					}
				}
				}
				break;
			}
		}
	}

	public static void _ZF(string P_0, string P_1, bool P_2)
	{
		_qC(P_0, P_1, P_2);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static string _sH(string P_0)
	{
		string result = default;
		try
		{
			if (string.IsNullOrEmpty(P_0))
			{
				goto IL_0008;
			}
			goto IL_0048;
			IL_0008:
			int num = 1124390815;
			goto IL_000d;
			IL_000d:
			uint num2;
			string text = default;
			switch ((num2 = (uint)(num ^ 0x2B1584C3)) % 5)
			{
			case 2u:
				break;
			case 3u:
				result = null;
				goto end_IL_0000;
			case 4u:
				goto IL_0048;
			case 1u:
				result = null;
				goto end_IL_0000;
			default:
				result = Path.Combine(text, "aclos_cache.dat");
				goto end_IL_0000;
			}
			goto IL_0008;
			IL_0048:
			text = P_0.TrimEnd('\\');
			int num3;
			if (Directory.Exists(text))
			{
				num = 1121039309;
				num3 = num;
			}
			else
			{
				num = 958113323;
				num3 = num;
			}
			goto IL_000d;
			end_IL_0000:;
		}
		catch
		{
			while (true)
			{
				IL_009a:
				int num4 = 2138590855;
				while (true)
				{
					uint num2;
					switch ((num2 = (uint)(num4 ^ 0x2B1584C3)) % 3)
					{
					case 0u:
						break;
					default:
						goto end_IL_009f;
					case 1u:
						goto IL_00bc;
					case 2u:
						goto end_IL_009f;
					}
					goto IL_009a;
					IL_00bc:
					result = null;
					num4 = ((int)num2 * -619374650) ^ -35169798;
					continue;
					end_IL_009f:
					break;
				}
				break;
			}
		}
		return result;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static void _Mc(string P_0, bool P_1)
	{
		try
		{
			string text = _sH(P_0);
			if (text == null)
			{
				goto IL_000a;
			}
			goto IL_007c;
			IL_000a:
			int num = -1300119345;
			goto IL_000f;
			IL_000f:
			while (true)
			{
				uint num2;
				switch ((num2 = (uint)(num ^ -1621410379)) % 7)
				{
				case 6u:
					break;
				default:
					return;
				case 4u:
					File.Delete(text);
					num = (int)(num2 * 2061414263) ^ -1068400051;
					continue;
				case 3u:
					File.WriteAllText(text, DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"), new UTF8Encoding(encoderShouldEmitUTF8Identifier: false));
					num = -1809969895;
					continue;
				case 0u:
					goto IL_007c;
				case 5u:
					return;
				case 1u:
					goto IL_00a7;
				case 2u:
					return;
				}
				break;
				IL_00a7:
				int num3;
				if (File.Exists(text))
				{
					num = -148015623;
					num3 = num;
				}
				else
				{
					num = -1809969895;
					num3 = num;
				}
			}
			goto IL_000a;
			IL_007c:
			int num4;
			if (P_1)
			{
				num = -1412895533;
				num4 = num;
			}
			else
			{
				num = -1890889760;
				num4 = num;
			}
			goto IL_000f;
		}
		catch
		{
		}
	}

	public static bool _3L(string P_0)
	{
		try
		{
			string text = _sH(P_0);
			while (true)
			{
				int num = 987596238;
				while (true)
				{
					uint num2;
					int result;
					switch ((num2 = (uint)(num ^ 0x4A681B0A)) % 3)
					{
					case 0u:
						break;
					case 2u:
						if (text != null)
						{
							goto IL_002c;
						}
						result = 0;
						goto IL_0044;
					default:
						{
							result = (File.Exists(text) ? 1 : 0);
							goto IL_0044;
						}
						IL_0044:
						return (byte)result != 0;
					}
					break;
					IL_002c:
					num = ((int)num2 * -552914223) ^ 0x329FA5EB;
				}
			}
		}
		catch
		{
			return false;
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static bool _yD(string P_0)
	{
		try
		{
			string path = _7c(P_0);
			if (!File.Exists(path))
			{
				goto IL_0012;
			}
			goto IL_0097;
			IL_0012:
			int num = -1987539683;
			goto IL_0017;
			IL_0017:
			string text3 = default;
			int num7 = default;
			string text = default;
			string text2 = default;
			string[] array = default;
			int num10 = default;
			bool result = default;
			int num3 = default;
			while (true)
			{
				uint num2;
				int num6;
				switch ((num2 = (uint)(num ^ -195274271)) % 19)
				{
				case 4u:
					break;
				default:
					goto end_IL_0000;
				case 9u:
					if (!(text3 == "1"))
					{
						num = -2016267754;
						continue;
					}
					goto IL_012d;
				case 2u:
					goto IL_0097;
				case 6u:
					goto IL_00c4;
				case 12u:
				{
					num7 = text.IndexOf('=');
					int num8;
					int num9;
					if (num7 < 0)
					{
						num8 = 1756876295;
						num9 = num8;
					}
					else
					{
						num8 = 1759921227;
						num9 = num8;
					}
					num = num8 ^ (int)(num2 * 1624146796);
					continue;
				}
				case 11u:
					text2 = array[num10];
					num = -471255234;
					continue;
				case 8u:
					num6 = ((text3 == "yes") ? 1 : 0);
					goto IL_012e;
				case 17u:
					num10++;
					num = -1070012750;
					continue;
				case 13u:
					text3 = text.Substring(num7 + 1).Trim().ToLowerInvariant();
					if (!(text3 == "true"))
					{
						num = -1814028735;
						continue;
					}
					goto IL_012d;
				case 18u:
					text = text2.Trim();
					num = ((int)num2 * -1051953221) ^ 0x1B59B468;
					continue;
				case 16u:
					num = (int)(num2 * 1062090062) ^ -185419440;
					continue;
				case 5u:
					goto IL_01a8;
				case 10u:
					result = false;
					num = ((int)num2 * -1304674121) ^ -1029308993;
					continue;
				case 7u:
					num3 = text.IndexOf("Patch.CheckUpdate.skip", StringComparison.OrdinalIgnoreCase);
					num = -1827108493;
					continue;
				case 0u:
					goto IL_0214;
				case 1u:
				{
					int num4;
					int num5;
					if (num3 >= 0)
					{
						num4 = -1122709959;
						num5 = num4;
					}
					else
					{
						num4 = -1995672449;
						num5 = num4;
					}
					num = num4 ^ ((int)num2 * -1548426212);
					continue;
				}
				case 14u:
					goto end_IL_0000;
				case 3u:
				case 15u:
					{
						return result;
					}
					IL_012e:
					result = (byte)num6 != 0;
					num = -1069929259;
					continue;
					IL_012d:
					num6 = 1;
					goto IL_012e;
				}
				break;
				IL_0214:
				int num11;
				if (text.StartsWith("#"))
				{
					num = -1191402617;
					num11 = num;
				}
				else
				{
					num = -1666471332;
					num11 = num;
				}
				continue;
				IL_01a8:
				int num12;
				if (text.StartsWith(";"))
				{
					num = -1191402617;
					num12 = num;
				}
				else
				{
					num = -525056520;
					num12 = num;
				}
				continue;
				IL_00c4:
				int num13;
				if (num10 >= array.Length)
				{
					num = -1977674622;
					num13 = num;
				}
				else
				{
					num = -1612737964;
					num13 = num;
				}
			}
			goto IL_0012;
			IL_0097:
			array = File.ReadAllLines(path);
			num10 = 0;
			num = -1460325818;
			goto IL_0017;
			end_IL_0000:;
		}
		catch
		{
		}
		return false;
	}

	public static string _OH()
	{
		string result = default;
		try
		{
			string text = _DI();
			string directoryName2 = default;
			string directoryName = default;
			while (true)
			{
				IL_0006:
				int num = 2030626555;
				while (true)
				{
					uint num2;
					switch ((num2 = (uint)(num ^ 0x1837C7AA)) % 12)
					{
					case 10u:
						break;
					default:
						goto end_IL_000b;
					case 5u:
					{
						directoryName2 = Path.GetDirectoryName(text);
						int num5;
						if (string.IsNullOrEmpty(directoryName2))
						{
							num = 342277204;
							num5 = num;
						}
						else
						{
							num = 1225253298;
							num5 = num;
						}
						continue;
					}
					case 8u:
						directoryName = Path.GetDirectoryName(directoryName2);
						num = 1238003745;
						continue;
					case 2u:
						result = null;
						num = (int)(num2 * 1115935398) ^ -1238630543;
						continue;
					case 7u:
						result = directoryName;
						goto IL_016e;
					case 0u:
						result = null;
						num = ((int)num2 * -694491449) ^ -600021593;
						continue;
					case 6u:
					{
						int num6;
						int num7;
						if (!File.Exists(_7c(directoryName)))
						{
							num6 = 1638456844;
							num7 = num6;
						}
						else
						{
							num6 = 608932575;
							num7 = num6;
						}
						num = num6 ^ ((int)num2 * -245127707);
						continue;
					}
					case 11u:
					{
						int num8;
						int num9;
						if (string.IsNullOrEmpty(directoryName))
						{
							num8 = 1420514663;
							num9 = num8;
						}
						else
						{
							num8 = 1858834553;
							num9 = num8;
						}
						num = num8 ^ ((int)num2 * -557789877);
						continue;
					}
					case 1u:
					{
						int num3;
						int num4;
						if (string.IsNullOrEmpty(text))
						{
							num3 = -1780087015;
							num4 = num3;
						}
						else
						{
							num3 = -268007136;
							num4 = num3;
						}
						num = num3 ^ ((int)num2 * -1815041433);
						continue;
					}
					case 4u:
						goto end_IL_000b;
					case 3u:
					case 9u:
						goto IL_016e;
					}
					goto IL_0006;
					continue;
					end_IL_000b:
					break;
				}
				break;
			}
		}
		catch
		{
		}
		return null;
		IL_016e:
		return result;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static bool _Dh()
	{
		bool result = default;
		try
		{
			string text = _vC();
			string[] files = default;
			while (true)
			{
				IL_0006:
				int num = 523449123;
				while (true)
				{
					uint num2;
					int num3;
					switch ((num2 = (uint)(num ^ 0x40AE592E)) % 7)
					{
					case 3u:
						break;
					default:
						goto end_IL_000b;
					case 4u:
						result = false;
						goto end_IL_000b;
					case 2u:
					{
						int num6;
						int num7;
						if (!Directory.Exists(text))
						{
							num6 = 1802689384;
							num7 = num6;
						}
						else
						{
							num6 = 682701938;
							num7 = num6;
						}
						num = num6 ^ ((int)num2 * -1283090784);
						continue;
					}
					case 0u:
						files = Directory.GetFiles(text, "*_Text-WindowsClient.pak");
						if (files != null)
						{
							num = 107815577;
							continue;
						}
						num3 = 1;
						goto IL_00b0;
					case 6u:
					{
						int num4;
						int num5;
						if (!string.IsNullOrEmpty(text))
						{
							num4 = -9143633;
							num5 = num4;
						}
						else
						{
							num4 = -531345366;
							num5 = num4;
						}
						num = num4 ^ (int)(num2 * 719999146);
						continue;
					}
					case 1u:
						num3 = ((files.Length == 0) ? 1 : 0);
						goto IL_00b0;
					case 5u:
						goto end_IL_000b;
						IL_00b0:
						result = (byte)num3 != 0;
						num = 2046980373;
						continue;
					}
					goto IL_0006;
					continue;
					end_IL_000b:
					break;
				}
				break;
			}
		}
		catch
		{
			while (true)
			{
				IL_00be:
				int num8 = 495586816;
				while (true)
				{
					uint num2;
					switch ((num2 = (uint)(num8 ^ 0x40AE592E)) % 3)
					{
					case 0u:
						break;
					default:
						goto end_IL_00c3;
					case 1u:
						goto IL_00e0;
					case 2u:
						goto end_IL_00c3;
					}
					goto IL_00be;
					IL_00e0:
					result = false;
					num8 = ((int)num2 * -963345032) ^ -1410429170;
					continue;
					end_IL_00c3:
					break;
				}
				break;
			}
		}
		return result;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static string _7c(string P_0)
	{
		return Path.Combine(P_0, "aclos_client_config.ini");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static string _0F(string P_0)
	{
		string result = default;
		try
		{
			string path = _7c(P_0);
			if (!File.Exists(path))
			{
				goto IL_0012;
			}
			goto IL_014a;
			IL_0012:
			int num = -1154440156;
			goto IL_0017;
			IL_0017:
			string text = default;
			int num4 = default;
			string text2 = default;
			int num9 = default;
			int num3 = default;
			string[] array = default;
			while (true)
			{
				uint num2;
				switch ((num2 = (uint)(num ^ -124643847)) % 21)
				{
				case 7u:
					break;
				default:
					goto end_IL_0000;
				case 1u:
				{
					int num7;
					int num8;
					if (text[num4] != '-')
					{
						num7 = 173844138;
						num8 = num7;
					}
					else
					{
						num7 = 605387090;
						num8 = num7;
					}
					num = num7 ^ (int)(num2 * 21143989);
					continue;
				}
				case 4u:
					text = text2.Substring(num9 + 9);
					num = (int)((num2 * 925762645) ^ 0x3B09759E);
					continue;
				case 2u:
					goto IL_00c8;
				case 14u:
					goto IL_00e1;
				case 0u:
				{
					int num10;
					int num11;
					if (num9 < 0)
					{
						num10 = 787042370;
						num11 = num10;
					}
					else
					{
						num10 = 1701555382;
						num11 = num10;
					}
					num = num10 ^ ((int)num2 * -1312729208);
					continue;
				}
				case 3u:
				{
					int num12;
					int num13;
					if (!char.IsLetterOrDigit(text[num4]))
					{
						num12 = 773812247;
						num13 = num12;
					}
					else
					{
						num12 = 123628602;
						num13 = num12;
					}
					num = num12 ^ ((int)num2 * -1734953609);
					continue;
				}
				case 9u:
					goto IL_014a;
				case 13u:
					num3++;
					num = -2136358542;
					continue;
				case 12u:
					goto IL_016c;
				case 15u:
					num = (int)(num2 * 1488047598) ^ -238101678;
					continue;
				case 19u:
					num4 = 0;
					num = ((int)num2 * -774938941) ^ 0x5075E336;
					continue;
				case 10u:
					num = (int)(num2 * 1330512689) ^ -1706069118;
					continue;
				case 11u:
					text2 = array[num3];
					num9 = text2.IndexOf("-culture=", StringComparison.OrdinalIgnoreCase);
					num = -1478561127;
					continue;
				case 8u:
				{
					int num5;
					int num6;
					if (text[num4] != '_')
					{
						num5 = 535661271;
						num6 = num5;
					}
					else
					{
						num5 = 361581652;
						num6 = num5;
					}
					num = num5 ^ ((int)num2 * -1384443927);
					continue;
				}
				case 6u:
					result = text.Substring(0, num4).Replace('-', '_');
					num = (int)(num2 * 265430990) ^ -1675037346;
					continue;
				case 17u:
					num4++;
					num = -284769848;
					continue;
				case 16u:
					num3 = 0;
					num = (int)((num2 * 990817657) ^ 0x46D31849);
					continue;
				case 18u:
					result = null;
					goto IL_0293;
				case 20u:
					goto end_IL_0000;
				case 5u:
					goto IL_0293;
				}
				break;
				IL_016c:
				int num14;
				if (num4 >= text.Length)
				{
					num = -262773668;
					num14 = num;
				}
				else
				{
					num = -1337462485;
					num14 = num;
				}
				continue;
				IL_00e1:
				int num15;
				if (num3 >= array.Length)
				{
					num = -461020571;
					num15 = num;
				}
				else
				{
					num = -2140213100;
					num15 = num;
				}
				continue;
				IL_00c8:
				int num16;
				if (num4 <= 0)
				{
					num = -1137321150;
					num16 = num;
				}
				else
				{
					num = -1822959853;
					num16 = num;
				}
			}
			goto IL_0012;
			IL_014a:
			array = File.ReadAllLines(path);
			num = -1587269703;
			goto IL_0017;
			end_IL_0000:;
		}
		catch
		{
		}
		return null;
		IL_0293:
		return result;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static string _ub()
	{
		string result = default;
		try
		{
			RegistryKey registryKey = Registry.CurrentUser.OpenSubKey("Software\\Tencent\\valorant.live");
			try
			{
				if (registryKey == null)
				{
					goto IL_0016;
				}
				goto IL_0077;
				IL_0016:
				int num = 2064456189;
				goto IL_001b;
				IL_001b:
				while (true)
				{
					uint num2;
					switch ((num2 = (uint)(num ^ 0x6CAA154F)) % 6)
					{
					case 5u:
						break;
					default:
						goto end_IL_0013;
					case 2u:
						result = null;
						num = (int)(num2 * 176379698) ^ -155365564;
						continue;
					case 4u:
						goto IL_0055;
					case 1u:
						goto end_IL_0013;
					case 3u:
						goto IL_0077;
					case 0u:
						goto end_IL_0013;
					}
					break;
				}
				goto IL_0016;
				IL_005e:
				object obj;
				result = (string)obj;
				num = 1371423577;
				goto IL_001b;
				IL_0077:
				object value = registryKey.GetValue("InstallLocation");
				if (value == null)
				{
					obj = null;
					goto IL_005e;
				}
				num = 1083705795;
				goto IL_001b;
				IL_0055:
				obj = value.ToString();
				goto IL_005e;
				end_IL_0013:;
			}
			finally
			{
				if (registryKey != null)
				{
					while (true)
					{
						IL_0095:
						int num3 = 1313520195;
						while (true)
						{
							uint num2;
							switch ((num2 = (uint)(num3 ^ 0x6CAA154F)) % 3)
							{
							case 0u:
								break;
							default:
								goto end_IL_009a;
							case 1u:
								goto IL_00b7;
							case 2u:
								goto end_IL_009a;
							}
							goto IL_0095;
							IL_00b7:
							((IDisposable)registryKey).Dispose();
							num3 = (int)((num2 * 2116736314) ^ 0x268CE923);
							continue;
							end_IL_009a:
							break;
						}
						break;
					}
				}
			}
		}
		catch
		{
			result = null;
		}
		return result;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static bool _sA(string P_0, string P_1, out string P_2)
	{
		P_2 = null;
		bool result = default;
		try
		{
			if (P_0 != null)
			{
				StringBuilder stringBuilder2 = default;
				string text = default;
				while (true)
				{
					int num = 1347028185;
					while (true)
					{
						uint num2;
						switch ((num2 = (uint)(num ^ 0x1D056A14)) % 5)
						{
						case 4u:
							break;
						case 0u:
							stringBuilder2 = new StringBuilder();
							num = 176546244;
							continue;
						case 2u:
							goto end_IL_0006;
						case 1u:
						{
							int num9;
							int num10;
							if (!Directory.Exists(P_0))
							{
								num9 = -694190374;
								num10 = num9;
							}
							else
							{
								num9 = -1729503594;
								num10 = num9;
							}
							num = num9 ^ (int)(num2 * 642845813);
							continue;
						}
						default:
							{
								RegistryKey registryKey = Registry.CurrentUser.CreateSubKey("Software\\Tencent\\valorant.live");
								try
								{
									if (registryKey == null)
									{
										goto IL_00a8;
									}
									goto IL_0130;
									IL_00a8:
									int num3 = 111380477;
									goto IL_00ad;
									IL_00ad:
									while (true)
									{
										StringBuilder stringBuilder;
										string value;
										switch ((num2 = (uint)(num3 ^ 0x1D056A14)) % 9)
										{
										case 8u:
											break;
										case 4u:
											if (registryKey.GetValue("GamePhase") == null)
											{
												num3 = 191770843;
												continue;
											}
											goto IL_01c1;
										case 1u:
											goto end_IL_00a2;
										case 0u:
											registryKey.SetValue("InstallLocation", P_0, RegistryValueKind.String);
											num3 = 591151185;
											continue;
										case 2u:
											goto IL_0130;
										case 5u:
											goto IL_014e;
										case 3u:
											P_2 = "打不开游戏位置记录 (权限不足?)";
											result = false;
											num3 = 1754015314;
											continue;
										case 7u:
											registryKey.SetValue("DisplayName", "无畏契约", RegistryValueKind.String);
											num3 = 838826903;
											continue;
										default:
											{
												registryKey.SetValue("GamePhase", "6002", RegistryValueKind.String);
												goto IL_01c1;
											}
											IL_01c1:
											try
											{
												registryKey.SetValue("GamePhaseTime", ((long)(DateTime.UtcNow - new DateTime(1970, 1, 1)).TotalSeconds).ToString(), RegistryValueKind.String);
											}
											catch
											{
											}
											stringBuilder = stringBuilder2;
											if (text == null)
											{
												value = "游戏位置: 首次写入";
											}
											else
											{
												value = (string.Equals(text, P_0, StringComparison.OrdinalIgnoreCase) ? "游戏位置: 本来就对" : ("游戏位置: 已从 " + text + " 改过来"));
											}
											stringBuilder.Append(value);
											goto IL_027a;
										}
										break;
										IL_014e:
										int num4;
										if (registryKey.GetValue("DisplayName") == null)
										{
											num3 = 2035842172;
											num4 = num3;
										}
										else
										{
											num3 = 838826903;
											num4 = num3;
										}
									}
									goto IL_00a8;
									IL_0130:
									text = registryKey.GetValue("InstallLocation") as string;
									num3 = 583129786;
									goto IL_00ad;
									end_IL_00a2:;
								}
								finally
								{
									if (registryKey != null)
									{
										while (true)
										{
											IL_0240:
											int num5 = 351754379;
											while (true)
											{
												switch ((num2 = (uint)(num5 ^ 0x1D056A14)) % 3)
												{
												case 0u:
													break;
												default:
													goto end_IL_0245;
												case 1u:
													goto IL_0263;
												case 2u:
													goto end_IL_0245;
												}
												goto IL_0240;
												IL_0263:
												((IDisposable)registryKey).Dispose();
												num5 = (int)(num2 * 100943671) ^ -504260341;
												continue;
												end_IL_0245:
												break;
											}
											break;
										}
									}
								}
								goto end_IL_0003;
							}
							IL_027a:
							if (!string.IsNullOrEmpty(P_1))
							{
								while (true)
								{
									int num6 = 1443055664;
									while (true)
									{
										switch ((num2 = (uint)(num6 ^ 0x1D056A14)) % 3)
										{
										case 0u:
											break;
										case 1u:
											goto IL_02a8;
										default:
											goto IL_02c3;
										}
										break;
										IL_02c3:
										RegistryKey registryKey2 = Registry.CurrentUser.CreateSubKey("Software\\Tencent\\ACLOS");
										try
										{
											if (registryKey2 == null)
											{
												goto end_IL_0285;
											}
											while (true)
											{
												IL_02db:
												int num7 = 390548775;
												while (true)
												{
													switch ((num2 = (uint)(num7 ^ 0x1D056A14)) % 5)
													{
													case 2u:
														break;
													default:
														goto end_IL_02e0;
													case 1u:
														registryKey2.SetValue("InstPath", P_1, RegistryValueKind.String);
														num7 = 426345717;
														continue;
													case 4u:
														stringBuilder2.Append(" / 登录器位置: 已写入");
														num7 = 1989019255;
														continue;
													case 0u:
														registryKey2.SetValue("RuntimePath", P_1, RegistryValueKind.String);
														num7 = 1794716472;
														continue;
													case 3u:
														goto end_IL_02e0;
													}
													goto IL_02db;
													continue;
													end_IL_02e0:
													break;
												}
												break;
											}
										}
										finally
										{
											if (registryKey2 != null)
											{
												while (true)
												{
													IL_0352:
													int num8 = 745797965;
													while (true)
													{
														switch ((num2 = (uint)(num8 ^ 0x1D056A14)) % 3)
														{
														case 0u:
															break;
														default:
															goto end_IL_0357;
														case 1u:
															goto IL_0375;
														case 2u:
															goto end_IL_0357;
														}
														goto IL_0352;
														IL_0375:
														((IDisposable)registryKey2).Dispose();
														num8 = (int)(num2 * 544974817) ^ -1163014726;
														continue;
														end_IL_0357:
														break;
													}
													break;
												}
											}
										}
										goto end_IL_0285;
										IL_02a8:
										if (!Directory.Exists(P_1))
										{
											goto end_IL_0285;
										}
										num6 = ((int)num2 * -1808466968) ^ -1211920668;
									}
									continue;
									end_IL_0285:
									break;
								}
							}
							P_2 = stringBuilder2.ToString();
							result = true;
							goto end_IL_0003;
						}
						break;
					}
					continue;
					end_IL_0006:
					break;
				}
			}
			P_2 = "游戏目录不存在: " + ((P_0 == null) ? "(空)" : P_0);
			result = false;
			end_IL_0003:;
		}
		catch (Exception)
		{
			P_2 = "记录游戏位置失败 (权限不足?)";
			result = false;
		}
		return result;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static int _nb()
	{
		int num = 0;
		try
		{
			Process[] processesByName = Process.GetProcessesByName("无畏契约登录器");
			int num2 = 0;
			while (true)
			{
				if (num2 < processesByName.Length)
				{
					try
					{
						processesByName[num2].Kill();
						num++;
						try
						{
							processesByName[num2].WaitForExit(5000);
						}
						catch
						{
						}
					}
					catch
					{
					}
					try
					{
						processesByName[num2].Dispose();
					}
					catch
					{
					}
					num2++;
					goto IL_0049;
				}
				int num3 = 574590436;
				goto IL_004e;
				IL_0049:
				num3 = 666406444;
				goto IL_004e;
				IL_004e:
				uint num4;
				switch ((num4 = (uint)(num3 ^ 0xDBCE7E5)) % 3)
				{
				case 2u:
					break;
				default:
					goto end_IL_006b;
				case 1u:
					continue;
				case 0u:
					goto end_IL_006b;
				}
				goto IL_0049;
				continue;
				end_IL_006b:
				break;
			}
		}
		catch
		{
		}
		return num;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static bool _9D()
	{
		bool result = default;
		try
		{
			string text = _0l();
			if (text == null)
			{
				goto IL_000c;
			}
			goto IL_009a;
			IL_000c:
			int num = 1746835869;
			goto IL_0011;
			IL_0011:
			int num5 = default;
			string[] array = default;
			string text3 = default;
			int num6 = default;
			string text2 = default;
			int num3 = default;
			while (true)
			{
				uint num2;
				int num4;
				switch ((num2 = (uint)(num ^ 0x110060C0)) % 20)
				{
				case 0u:
					break;
				default:
					goto end_IL_0000;
				case 6u:
					num5 = 0;
					num = 632282919;
					continue;
				case 15u:
					if (num5 >= 2)
					{
						num = ((int)num2 * -857116811) ^ -1454773198;
						continue;
					}
					num4 = 0;
					goto IL_01b4;
				case 12u:
					goto IL_009a;
				case 4u:
					array = text3.Split('\n');
					num6 = 0;
					num = ((int)num2 * -206348714) ^ 0x7098E792;
					continue;
				case 10u:
					num = (int)((num2 * 881705626) ^ 0x2C83BBBE);
					continue;
				case 18u:
					goto IL_00fe;
				case 14u:
					goto end_IL_0000;
				case 2u:
					num6++;
					num = 1956085994;
					continue;
				case 7u:
					text2 = array[num6];
					num = 583500424;
					continue;
				case 19u:
					num3 = 0;
					num = (int)(num2 * 1398877538) ^ -834491238;
					continue;
				case 9u:
					num5++;
					num = ((int)num2 * -1970413836) ^ 0x616BC0EA;
					continue;
				case 16u:
					goto end_IL_0000;
				case 17u:
					result = false;
					num = ((int)num2 * -512058934) ^ -997048068;
					continue;
				case 5u:
					num4 = ((num5 > num3) ? 1 : 0);
					goto IL_01b4;
				case 8u:
					goto IL_01c0;
				case 1u:
					num3++;
					num = (int)(num2 * 617158626) ^ -1978667992;
					continue;
				case 11u:
					goto IL_01fe;
				case 13u:
					result = false;
					num = ((int)num2 * -648746955) ^ -986543027;
					continue;
				case 3u:
					goto end_IL_0000;
					IL_01b4:
					result = (byte)num4 != 0;
					num = 1553690735;
					continue;
				}
				break;
				IL_01fe:
				int num7;
				if (text2.IndexOf("setGameStatus :>> play", StringComparison.OrdinalIgnoreCase) < 0)
				{
					num = 1007136818;
					num7 = num;
				}
				else
				{
					num = 1518874397;
					num7 = num;
				}
				continue;
				IL_01c0:
				int num8;
				if (text2.IndexOf("rp_patch completed", StringComparison.OrdinalIgnoreCase) < 0)
				{
					num = 432048099;
					num8 = num;
				}
				else
				{
					num = 1162147073;
					num8 = num;
				}
				continue;
				IL_00fe:
				int num9;
				if (num6 >= array.Length)
				{
					num = 2000481331;
					num9 = num;
				}
				else
				{
					num = 1812956255;
					num9 = num;
				}
			}
			goto IL_000c;
			IL_009a:
			text3 = _Tb(text, 262144);
			int num10;
			if (text3 == null)
			{
				num = 531132357;
				num10 = num;
			}
			else
			{
				num = 134457938;
				num10 = num;
			}
			goto IL_0011;
			end_IL_0000:;
		}
		catch
		{
			result = false;
		}
		return result;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static string _0l()
	{
		string result = default;
		try
		{
			string text = _ZG();
			string text2 = default;
			while (true)
			{
				IL_0006:
				int num = -164917035;
				while (true)
				{
					uint num2;
					object obj;
					switch ((num2 = (uint)(num ^ -987118871)) % 7)
					{
					case 0u:
						break;
					default:
						goto end_IL_000b;
					case 5u:
						obj = null;
						goto IL_003c;
					case 6u:
						text2 = Path.Combine(text, "logs", "main.log");
						num = -2063407995;
						continue;
					case 4u:
						if (File.Exists(text2))
						{
							obj = text2;
							goto IL_003c;
						}
						num = ((int)num2 * -1095922704) ^ 0x10BE36E6;
						continue;
					case 1u:
						result = null;
						goto end_IL_000b;
					case 2u:
					{
						int num3;
						int num4;
						if (text == null)
						{
							num3 = 1720134297;
							num4 = num3;
						}
						else
						{
							num3 = 1630306976;
							num4 = num3;
						}
						num = num3 ^ ((int)num2 * -180857571);
						continue;
					}
					case 3u:
						goto end_IL_000b;
						IL_003c:
						result = (string)obj;
						num = -1845064768;
						continue;
					}
					goto IL_0006;
					continue;
					end_IL_000b:
					break;
				}
				break;
			}
		}
		catch
		{
			result = null;
		}
		return result;
	}

	public static string _Tb(string P_0, int P_1)
	{
		try
		{
			if (P_0 != null)
			{
				long num5 = default;
				byte[] array = default;
				while (true)
				{
					int num = 8894154;
					while (true)
					{
						uint num2;
						switch ((num2 = (uint)(num ^ 0x65314FC8)) % 4)
						{
						case 3u:
							break;
						case 2u:
						{
							int num7;
							int num8;
							if (!File.Exists(P_0))
							{
								num7 = 1014913879;
								num8 = num7;
							}
							else
							{
								num7 = 1180879794;
								num8 = num7;
							}
							num = num7 ^ (int)(num2 * 584808975);
							continue;
						}
						case 1u:
							goto end_IL_0003;
						default:
						{
							FileStream fileStream = new FileStream(P_0, FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
							try
							{
								long length = fileStream.Length;
								while (true)
								{
									int num3 = 1509653524;
									while (true)
									{
										long num4;
										switch ((num2 = (uint)(num3 ^ 0x65314FC8)) % 5)
										{
										case 0u:
											break;
										case 2u:
											fileStream.Seek(num5, SeekOrigin.Begin);
											array = new byte[length - num5];
											num3 = (int)(num2 * 97137229) ^ -221391804;
											continue;
										case 4u:
											num4 = 0L;
											goto IL_00c2;
										case 3u:
											if (length > P_1)
											{
												num4 = length - P_1;
												goto IL_00c2;
											}
											num3 = (int)((num2 * 255396815) ^ 0x17546DFF);
											continue;
										default:
											{
												int count = fileStream.Read(array, 0, array.Length);
												return Encoding.UTF8.GetString(array, 0, count);
											}
											IL_00c2:
											num5 = num4;
											num3 = 951181868;
											continue;
										}
										break;
									}
								}
							}
							finally
							{
								if (fileStream != null)
								{
									while (true)
									{
										IL_0101:
										int num6 = 1151207880;
										while (true)
										{
											switch ((num2 = (uint)(num6 ^ 0x65314FC8)) % 3)
											{
											case 0u:
												break;
											default:
												goto end_IL_0106;
											case 2u:
												goto IL_0124;
											case 1u:
												goto end_IL_0106;
											}
											goto IL_0101;
											IL_0124:
											((IDisposable)fileStream).Dispose();
											num6 = (int)(num2 * 1573191801) ^ -436813136;
											continue;
											end_IL_0106:
											break;
										}
										break;
									}
								}
							}
						}
						}
						break;
					}
					continue;
					end_IL_0003:
					break;
				}
			}
			return null;
		}
		catch
		{
			return null;
		}
	}

	public static long _FJ(string P_0)
	{
		try
		{
			if (P_0 != null)
			{
				while (true)
				{
					IL_0003:
					int num = 1274436226;
					while (true)
					{
						uint num2;
						int num3;
						switch ((num2 = (uint)(num ^ 0x2F647044)) % 4)
						{
						case 0u:
							break;
						default:
							goto end_IL_0008;
						case 2u:
						{
							int num4;
							if (File.Exists(P_0))
							{
								num3 = 1408794125;
								num4 = num3;
							}
							else
							{
								num3 = 1020110419;
								num4 = num3;
							}
							goto IL_003f;
						}
						case 3u:
							return new FileInfo(P_0).Length;
						case 1u:
							goto end_IL_0008;
						}
						goto IL_0003;
						IL_003f:
						num = num3 ^ ((int)num2 * -1998823683);
						continue;
						end_IL_0008:
						break;
					}
					break;
				}
			}
		}
		catch
		{
		}
		return 0L;
	}

	public static List<string> _Zg(string P_0, ref long P_1)
	{
		List<string> list = new List<string>();
		List<string> result = default;
		try
		{
			if (P_0 != null)
			{
				goto IL_0009;
			}
			goto IL_0049;
			IL_0009:
			int num = 1838770154;
			goto IL_000e;
			IL_000e:
			int num4 = default;
			string text = default;
			string text3 = default;
			long num6 = default;
			string[] array2 = default;
			string text2 = default;
			byte[] array = default;
			while (true)
			{
				uint num2;
				switch ((num2 = (uint)(num ^ 0x6FEBF56)) % 5)
				{
				case 3u:
					break;
				case 0u:
					goto end_IL_0006;
				case 2u:
					goto IL_0049;
				case 4u:
				{
					int num14;
					int num15;
					if (!File.Exists(P_0))
					{
						num14 = 1589888254;
						num15 = num14;
					}
					else
					{
						num14 = 984897542;
						num15 = num14;
					}
					num = num14 ^ (int)(num2 * 263163860);
					continue;
				}
				default:
				{
					FileStream fileStream = new FileStream(P_0, FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
					try
					{
						long length = fileStream.Length;
						if (length < P_1)
						{
							goto IL_008e;
						}
						goto IL_012e;
						IL_008e:
						int num3 = 1552982684;
						goto IL_0093;
						IL_0093:
						while (true)
						{
							switch ((num2 = (uint)(num3 ^ 0x6FEBF56)) % 19)
							{
							case 14u:
								break;
							default:
								goto end_IL_007f;
							case 5u:
								num4++;
								num3 = 200829648;
								continue;
							case 15u:
								text = text3.TrimEnd('\r');
								num3 = ((int)num2 * -29562031) ^ 0x5291CF96;
								continue;
							case 7u:
								goto IL_012e;
							case 8u:
								P_1 = length - 1048576;
								num6 = 1048576L;
								num3 = ((int)num2 * -100884812) ^ 0x69676D0F;
								continue;
							case 6u:
								goto IL_016b;
							case 11u:
							{
								int num9;
								int num10;
								if (num6 <= 1048576)
								{
									num9 = 268573581;
									num10 = num9;
								}
								else
								{
									num9 = 576758826;
									num10 = num9;
								}
								num3 = num9 ^ (int)(num2 * 745933126);
								continue;
							}
							case 4u:
								num6 = length - P_1;
								num3 = 1889729321;
								continue;
							case 12u:
								text3 = array2[num4];
								num3 = 1877492129;
								continue;
							case 18u:
								array2 = text2.Split('\n');
								num3 = (int)((num2 * 844819077) ^ 0x205F3AF);
								continue;
							case 0u:
							{
								int num7;
								int num8;
								if (text.Length <= 0)
								{
									num7 = 833303954;
									num8 = num7;
								}
								else
								{
									num7 = 1763211927;
									num8 = num7;
								}
								num3 = num7 ^ (int)(num2 * 2108479479);
								continue;
							}
							case 1u:
								fileStream.Seek(P_1, SeekOrigin.Begin);
								num3 = 896053268;
								continue;
							case 16u:
								array = new byte[num6];
								num3 = ((int)num2 * -1942536406) ^ -1976822282;
								continue;
							case 13u:
							{
								int num5 = fileStream.Read(array, 0, array.Length);
								P_1 += num5;
								text2 = Encoding.UTF8.GetString(array, 0, num5);
								num3 = ((int)num2 * -34796406) ^ -1319471667;
								continue;
							}
							case 17u:
								num4 = 0;
								num3 = (int)((num2 * 2139247210) ^ 0x344DFB6C);
								continue;
							case 3u:
								result = list;
								goto end_IL_0006;
							case 9u:
								P_1 = 0L;
								num3 = (int)(num2 * 1548447578) ^ -1316195906;
								continue;
							case 10u:
								list.Add(text);
								num3 = ((int)num2 * -1337122015) ^ -1972292525;
								continue;
							case 2u:
								goto end_IL_007f;
							}
							break;
							IL_016b:
							int num11;
							if (num4 >= array2.Length)
							{
								num3 = 1708921872;
								num11 = num3;
							}
							else
							{
								num3 = 1937266204;
								num11 = num3;
							}
						}
						goto IL_008e;
						IL_012e:
						int num12;
						if (length != P_1)
						{
							num3 = 158307413;
							num12 = num3;
						}
						else
						{
							num3 = 457200181;
							num12 = num3;
						}
						goto IL_0093;
						end_IL_007f:;
					}
					finally
					{
						if (fileStream != null)
						{
							while (true)
							{
								IL_02f3:
								int num13 = 1527622287;
								while (true)
								{
									switch ((num2 = (uint)(num13 ^ 0x6FEBF56)) % 3)
									{
									case 2u:
										break;
									default:
										goto end_IL_02f8;
									case 1u:
										goto IL_0316;
									case 0u:
										goto end_IL_02f8;
									}
									goto IL_02f3;
									IL_0316:
									((IDisposable)fileStream).Dispose();
									num13 = ((int)num2 * -109536117) ^ 0xC8B9263;
									continue;
									end_IL_02f8:
									break;
								}
								break;
							}
						}
					}
					goto IL_0332;
				}
				}
				break;
			}
			goto IL_0009;
			IL_0049:
			result = list;
			num = 1432383829;
			goto IL_000e;
			end_IL_0006:;
		}
		catch
		{
			goto IL_0332;
		}
		return result;
		IL_0332:
		return list;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static bool _xe()
	{
		bool result2 = default;
		try
		{
			string text = _0l();
			int num24 = default;
			int num23 = default;
			int num17 = default;
			string text4 = default;
			int num12 = default;
			int num11 = default;
			string s = default;
			int num19 = default;
			int length = default;
			bool flag = default;
			long result3 = default;
			int result4 = default;
			string text2 = default;
			int num4 = default;
			DateTime now = default;
			long result = default;
			while (true)
			{
				IL_0006:
				int num = 1610695;
				while (true)
				{
					string path;
					uint num2;
					switch ((num2 = (uint)(num ^ 0x58F9DCB3)) % 33)
					{
					case 20u:
						break;
					case 8u:
						num24 = Math.Max(num23, num17);
						num = (int)((num2 * 436758723) ^ 0x31065177);
						continue;
					case 19u:
					{
						int num9;
						int num10;
						if (text4 != null)
						{
							num9 = -396253793;
							num10 = num9;
						}
						else
						{
							num9 = -180524081;
							num10 = num9;
						}
						num = num9 ^ (int)(num2 * 963962443);
						continue;
					}
					case 18u:
						num = (int)(num2 * 14376852) ^ -422214376;
						continue;
					case 22u:
					{
						int num32;
						int num33;
						if (num12 > num11)
						{
							num32 = -1497739138;
							num33 = num32;
						}
						else
						{
							num32 = -484386615;
							num33 = num32;
						}
						num = num32 ^ (int)(num2 * 2103711013);
						continue;
					}
					case 2u:
						s = text4.Substring(num19, length);
						num = (int)(num2 * 10972753) ^ -374149489;
						continue;
					case 11u:
					{
						int num22;
						if (!flag)
						{
							num = 1709389253;
							num22 = num;
						}
						else
						{
							num = 828009758;
							num22 = num;
						}
						continue;
					}
					case 1u:
					{
						int num13;
						int num14;
						if (long.TryParse(text4.Substring(num11, num12 - num11), out result3))
						{
							num13 = 1009933551;
							num14 = num13;
						}
						else
						{
							num13 = 1437354750;
							num14 = num13;
						}
						num = num13 ^ ((int)num2 * -2085108173);
						continue;
					}
					case 12u:
						num19 = Math.Max(0, num24 - 100);
						num = 475606836;
						continue;
					case 28u:
						result2 = false;
						num = (int)(num2 * 994923734) ^ -316814350;
						continue;
					case 23u:
					{
						flag = false;
						int num27;
						if (num24 != num23)
						{
							num = 1153088991;
							num27 = num;
						}
						else
						{
							num = 353172806;
							num27 = num;
						}
						continue;
					}
					case 25u:
						flag = result3 > 0;
						num = (int)((num2 * 1686216110) ^ 0x30F82DCB);
						continue;
					case 15u:
						length = Math.Min(120, text4.Length - num19);
						num = ((int)num2 * -296768177) ^ -819498705;
						continue;
					case 10u:
						num11 = num17 + 20;
						num12 = num11;
						num = (int)((num2 * 1948737549) ^ 0x4F47354F);
						continue;
					case 9u:
					{
						int num18;
						if (num17 >= 0)
						{
							num = 1541539020;
							num18 = num;
						}
						else
						{
							num = 548455425;
							num18 = num;
						}
						continue;
					}
					case 4u:
						goto end_IL_000b;
					case 16u:
						num12++;
						num = 2034084532;
						continue;
					case 13u:
						text4 = _Tb(text, 262144);
						num = (int)((num2 * 278721829) ^ 0x5350C7C8);
						continue;
					case 30u:
					{
						int num30;
						int num31;
						if (num23 + 14 <= text4.Length)
						{
							num30 = 1163840146;
							num31 = num30;
						}
						else
						{
							num30 = 1525297668;
							num31 = num30;
						}
						num = num30 ^ ((int)num2 * -318687089);
						continue;
					}
					case 6u:
						num17 = text4.LastIndexOf("\"bytes_to_download\":", StringComparison.Ordinal);
						num = 10748920;
						continue;
					case 32u:
					{
						result4 = 0;
						int num28;
						int num29;
						if (!int.TryParse(text4.Substring(num23 + 13, 1), out result4))
						{
							num28 = -936466893;
							num29 = num28;
						}
						else
						{
							num28 = -1881955174;
							num29 = num28;
						}
						num = num28 ^ (int)(num2 * 1087864141);
						continue;
					}
					case 14u:
					{
						int num25;
						int num26;
						if (num24 < 0)
						{
							num25 = 2016911207;
							num26 = num25;
						}
						else
						{
							num25 = 896667559;
							num26 = num25;
						}
						num = num25 ^ (int)(num2 * 755912307);
						continue;
					}
					case 21u:
						result2 = false;
						num = (int)(num2 * 883051437) ^ -1410941838;
						continue;
					case 26u:
						goto end_IL_000b;
					case 0u:
						result3 = 0L;
						num = 898645915;
						continue;
					case 7u:
						text2 = "";
						num = (int)((num2 * 1426672246) ^ 0x20C0AAD9);
						continue;
					case 5u:
						flag = result4 == 1;
						num = ((int)num2 * -711109003) ^ 0x3714C456;
						continue;
					case 27u:
						num23 = text4.LastIndexOf("\"out_of_date\":", StringComparison.Ordinal);
						num = 905678628;
						continue;
					case 29u:
						goto end_IL_000b;
					case 31u:
					{
						int num20;
						int num21;
						if (char.IsDigit(text4[num12]))
						{
							num20 = 810878826;
							num21 = num20;
						}
						else
						{
							num20 = 472370744;
							num21 = num20;
						}
						num = num20 ^ (int)(num2 * 1443128008);
						continue;
					}
					case 3u:
						result2 = false;
						num = (int)(num2 * 1733980203) ^ -1830138679;
						continue;
					case 24u:
					{
						int num16;
						if (num12 < text4.Length)
						{
							num = 1482530648;
							num16 = num;
						}
						else
						{
							num = 2015808416;
							num16 = num;
						}
						continue;
					}
					default:
						{
							SHA1 sHA = SHA1.Create();
							try
							{
								byte[] array = sHA.ComputeHash(Encoding.UTF8.GetBytes(s));
								while (true)
								{
									IL_043d:
									int num3 = 400780954;
									while (true)
									{
										switch ((num2 = (uint)(num3 ^ 0x58F9DCB3)) % 7)
										{
										case 3u:
											break;
										default:
											goto end_IL_0442;
										case 2u:
											num4 = 0;
											num3 = ((int)num2 * -1273687968) ^ -1616729164;
											continue;
										case 6u:
											num4++;
											num3 = (int)(num2 * 129824927) ^ -628004680;
											continue;
										case 5u:
											num3 = ((int)num2 * -2002795588) ^ -816566873;
											continue;
										case 0u:
											text2 += array[num4].ToString("x2");
											num3 = 876973526;
											continue;
										case 1u:
										{
											int num5;
											if (num4 >= 8)
											{
												num3 = 1970013975;
												num5 = num3;
											}
											else
											{
												num3 = 1702421089;
												num5 = num3;
											}
											continue;
										}
										case 4u:
											goto end_IL_0442;
										}
										goto IL_043d;
										continue;
										end_IL_0442:
										break;
									}
									break;
								}
							}
							finally
							{
								if (sHA != null)
								{
									while (true)
									{
										IL_04f1:
										int num6 = 1416282715;
										while (true)
										{
											switch ((num2 = (uint)(num6 ^ 0x58F9DCB3)) % 3)
											{
											case 0u:
												break;
											default:
												goto end_IL_04f6;
											case 1u:
												goto IL_0514;
											case 2u:
												goto end_IL_04f6;
											}
											goto IL_04f1;
											IL_0514:
											((IDisposable)sHA).Dispose();
											num6 = (int)((num2 * 1938985480) ^ 0x6C4A9C36);
											continue;
											end_IL_04f6:
											break;
										}
										break;
									}
								}
							}
							path = Path.Combine(_ZG(), "updprompt.txt");
							string text3 = "";
							try
							{
								if (File.Exists(path))
								{
									while (true)
									{
										IL_0550:
										int num7 = 1481660198;
										while (true)
										{
											switch ((num2 = (uint)(num7 ^ 0x58F9DCB3)) % 3)
											{
											case 0u:
												break;
											default:
												goto end_IL_0555;
											case 1u:
												goto IL_0573;
											case 2u:
												goto end_IL_0555;
											}
											goto IL_0550;
											IL_0573:
											text3 = File.ReadAllText(path).Trim();
											num7 = (int)(num2 * 1116779660) ^ -480381191;
											continue;
											end_IL_0555:
											break;
										}
										break;
									}
								}
							}
							catch
							{
							}
							string[] array2 = text3.Split(new char[1] { '|' }, 2);
							if (array2.Length == 2)
							{
								while (true)
								{
									int num8 = 331610106;
									while (true)
									{
										switch ((num2 = (uint)(num8 ^ 0x58F9DCB3)) % 8)
										{
										case 0u:
											break;
										default:
											goto end_IL_05ba;
										case 1u:
											goto IL_05f4;
										case 3u:
											now = DateTime.Now;
											num8 = ((int)num2 * -994431663) ^ -2141783214;
											continue;
										case 7u:
											result2 = false;
											num8 = (int)((num2 * 307297628) ^ 0x404275DB);
											continue;
										case 2u:
											goto IL_063e;
										case 6u:
											goto IL_0674;
										case 5u:
											result = 0L;
											num8 = (int)((num2 * 619501896) ^ 0x49A50F1D);
											continue;
										case 4u:
											goto end_IL_05ba;
										}
										break;
										IL_0674:
										if (long.TryParse(array2[1], out result))
										{
											num8 = (int)((num2 * 360091550) ^ 0x3FA7D064);
											continue;
										}
										goto IL_06ad;
										IL_05f4:
										if (array2[0] == text2)
										{
											num8 = (int)(num2 * 1555626873) ^ -862605321;
											continue;
										}
										goto IL_06ad;
										IL_063e:
										if (now.Ticks - result < TimeSpan.FromHours(12.0).Ticks)
										{
											num8 = ((int)num2 * -1193834257) ^ -1911833742;
											continue;
										}
										goto IL_06ad;
									}
									continue;
									end_IL_05ba:
									break;
								}
								goto end_IL_000b;
							}
							goto IL_06ad;
						}
						IL_06ad:
						try
						{
							Directory.CreateDirectory(_ZG());
							while (true)
							{
								IL_06b8:
								int num15 = 647697939;
								while (true)
								{
									switch ((num2 = (uint)(num15 ^ 0x58F9DCB3)) % 3)
									{
									case 2u:
										break;
									default:
										goto end_IL_06bd;
									case 1u:
										goto IL_06db;
									case 0u:
										goto end_IL_06bd;
									}
									goto IL_06b8;
									IL_06db:
									File.WriteAllText(path, text2 + '|' + DateTime.Now.Ticks);
									num15 = ((int)num2 * -1936024835) ^ -807734757;
									continue;
									end_IL_06bd:
									break;
								}
								break;
							}
						}
						catch
						{
						}
						result2 = true;
						goto end_IL_000b;
					}
					goto IL_0006;
					continue;
					end_IL_000b:
					break;
				}
				break;
			}
		}
		catch
		{
			goto IL_0728;
		}
		return result2;
		IL_0728:
		return false;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static string _MF()
	{
		try
		{
			string path = Path.Combine(_ZG(), "logs", "rp-patch-stats.json");
			if (File.Exists(path))
			{
				string text2 = default;
				int num9 = default;
				int num5 = default;
				int num6 = default;
				string text = default;
				while (true)
				{
					IL_0026:
					int num = -390359917;
					while (true)
					{
						uint num2;
						switch ((num2 = (uint)(num ^ -697634190)) % 8)
						{
						case 2u:
							break;
						default:
							goto end_IL_002b;
						case 1u:
						{
							text2 = File.ReadAllText(path);
							num9 = text2.IndexOf(_pd._Tl, StringComparison.Ordinal);
							int num10;
							int num11;
							if (num9 >= 0)
							{
								num10 = -1058001511;
								num11 = num10;
							}
							else
							{
								num10 = -1917789601;
								num11 = num10;
							}
							num = num10 ^ (int)(num2 * 1393700590);
							continue;
						}
						case 7u:
						{
							int num7;
							int num8;
							if (num5 > num6)
							{
								num7 = -1278197899;
								num8 = num7;
							}
							else
							{
								num7 = -858761790;
								num8 = num7;
							}
							num = num7 ^ ((int)num2 * -1437369299);
							continue;
						}
						case 5u:
							num6 = num9 + 16;
							num5 = text2.IndexOf('"', num6);
							num = ((int)num2 * -656952880) ^ -1881944259;
							continue;
						case 4u:
							text = text2.Substring(num6, num5 - num6).Replace("\\\\", "\\");
							num = -1662497028;
							continue;
						case 6u:
						{
							int num3;
							int num4;
							if (!Directory.Exists(text))
							{
								num3 = 1036527571;
								num4 = num3;
							}
							else
							{
								num3 = 1924040112;
								num4 = num3;
							}
							num = num3 ^ ((int)num2 * -1532309081);
							continue;
						}
						case 0u:
							return text;
						case 3u:
							goto end_IL_002b;
						}
						goto IL_0026;
						continue;
						end_IL_002b:
						break;
					}
					break;
				}
			}
		}
		catch
		{
		}
		try
		{
			string path2 = Path.Combine(_ZG(), "logs", "main.log");
			if (File.Exists(path2))
			{
				FileStream fileStream = new FileStream(path2, FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
				try
				{
					if (fileStream.Length <= 524288)
					{
						goto IL_018d;
					}
					long num12 = fileStream.Length - 524288;
					goto IL_0216;
					IL_0216:
					long num13 = num12;
					int num14 = -720626329;
					goto IL_0192;
					IL_018d:
					num14 = -1889714790;
					goto IL_0192;
					IL_0192:
					string text3 = default;
					string[] array2 = default;
					string text5 = default;
					string text6 = default;
					int num16 = default;
					byte[] array = default;
					int count = default;
					string directoryName2 = default;
					string directoryName = default;
					string text4 = default;
					int num15 = default;
					int num24 = default;
					while (true)
					{
						uint num2;
						switch ((num2 = (uint)(num14 ^ -697634190)) % 23)
						{
						case 13u:
							break;
						default:
							goto end_IL_017e;
						case 2u:
							goto IL_0204;
						case 14u:
							text3 = null;
							array2 = text5.Split('\n');
							num14 = ((int)num2 * -89649743) ^ 0x3A2A624C;
							continue;
						case 8u:
						{
							int num19;
							int num20;
							if (text3 != null)
							{
								num19 = -909863480;
								num20 = num19;
							}
							else
							{
								num19 = -1647129119;
								num20 = num19;
							}
							num14 = num19 ^ (int)(num2 * 451064335);
							continue;
						}
						case 3u:
							text6 = array2[num16];
							num14 = -1327902198;
							continue;
						case 5u:
							text5 = Encoding.UTF8.GetString(array, 0, count);
							num14 = (int)(num2 * 890011185) ^ -1891644028;
							continue;
						case 15u:
							num14 = (int)(num2 * 725561124) ^ -13415698;
							continue;
						case 9u:
							return directoryName2;
						case 17u:
							goto IL_02d6;
						case 0u:
							array = new byte[fileStream.Length - num13];
							num14 = (int)((num2 * 2041617028) ^ 0x52CB54D5);
							continue;
						case 6u:
							num16 = 0;
							num14 = ((int)num2 * -240834377) ^ 0x1DE1AD9;
							continue;
						case 11u:
							return directoryName;
						case 1u:
							goto IL_0345;
						case 4u:
							goto IL_0361;
						case 18u:
							goto IL_038c;
						case 7u:
						{
							directoryName = Path.GetDirectoryName(text3);
							directoryName2 = Path.GetDirectoryName(directoryName);
							int num17;
							int num18;
							if (directoryName != null)
							{
								num17 = -24593508;
								num18 = num17;
							}
							else
							{
								num17 = -1608102595;
								num18 = num17;
							}
							num14 = num17 ^ (int)(num2 * 148774297);
							continue;
						}
						case 22u:
							num16++;
							num14 = -1113829026;
							continue;
						case 16u:
							text3 = text4.Substring(0, num15 + 4);
							num14 = ((int)num2 * -1283152387) ^ 0x7DD0F615;
							continue;
						case 10u:
							count = fileStream.Read(array, 0, array.Length);
							num14 = ((int)num2 * -1362456584) ^ 0x291E3663;
							continue;
						case 20u:
							goto IL_043d;
						case 12u:
							fileStream.Seek(num13, SeekOrigin.Begin);
							num14 = ((int)num2 * -1515170159) ^ -790278846;
							continue;
						case 21u:
							goto IL_0498;
						case 19u:
							goto end_IL_017e;
						}
						break;
						IL_0498:
						int num21;
						if (!Directory.Exists(Path.Combine(directoryName, "ShooterGame")))
						{
							num14 = -1546608739;
							num21 = num14;
						}
						else
						{
							num14 = -8703151;
							num21 = num14;
						}
						continue;
						IL_038c:
						int num22;
						if (Directory.Exists(Path.Combine(directoryName2, "ShooterGame")))
						{
							num14 = -1664431660;
							num22 = num14;
						}
						else
						{
							num14 = -353345029;
							num22 = num14;
						}
						continue;
						IL_0345:
						int num23;
						if (num16 >= array2.Length)
						{
							num14 = -118704588;
							num23 = num14;
						}
						else
						{
							num14 = -335722344;
							num23 = num14;
						}
						continue;
						IL_043d:
						text4 = text6.Substring(num24 + 8).Trim();
						num15 = text4.IndexOf(".exe", StringComparison.OrdinalIgnoreCase);
						int num25;
						if (num15 <= 0)
						{
							num14 = -1205089538;
							num25 = num14;
						}
						else
						{
							num14 = -572482187;
							num25 = num14;
						}
						continue;
						IL_02d6:
						int num26;
						if (directoryName2 != null)
						{
							num14 = -1858163970;
							num26 = num14;
						}
						else
						{
							num14 = -353345029;
							num26 = num14;
						}
						continue;
						IL_0361:
						num24 = text6.IndexOf("exePath:", StringComparison.Ordinal);
						int num27;
						if (num24 < 0)
						{
							num14 = -1205089538;
							num27 = num14;
						}
						else
						{
							num14 = -1294880809;
							num27 = num14;
						}
					}
					goto IL_018d;
					IL_0204:
					num12 = 0L;
					goto IL_0216;
					end_IL_017e:;
				}
				finally
				{
					if (fileStream != null)
					{
						while (true)
						{
							IL_04c8:
							int num28 = -454190780;
							while (true)
							{
								uint num2;
								switch ((num2 = (uint)(num28 ^ -697634190)) % 3)
								{
								case 2u:
									break;
								default:
									goto end_IL_04cd;
								case 1u:
									goto IL_04eb;
								case 0u:
									goto end_IL_04cd;
								}
								goto IL_04c8;
								IL_04eb:
								((IDisposable)fileStream).Dispose();
								num28 = ((int)num2 * -1015142727) ^ 0x5041A805;
								continue;
								end_IL_04cd:
								break;
							}
							break;
						}
					}
				}
			}
		}
		catch
		{
		}
		return null;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static string _Gc()
	{
		string environmentVariable = Environment.GetEnvironmentVariable("ACLOS_GAMEDIR_FILE");
		while (true)
		{
			int num = -1794497310;
			while (true)
			{
				uint num2;
				switch ((num2 = (uint)(num ^ -1762424695)) % 5)
				{
				case 2u:
					break;
				case 0u:
					return environmentVariable.Trim();
				case 3u:
				{
					int num6;
					int num7;
					if (environmentVariable.Trim().Length > 0)
					{
						num6 = 1761235388;
						num7 = num6;
					}
					else
					{
						num6 = 1527673547;
						num7 = num6;
					}
					num = num6 ^ ((int)num2 * -1554306102);
					continue;
				}
				case 1u:
				{
					int num4;
					int num5;
					if (environmentVariable != null)
					{
						num4 = -1882648393;
						num5 = num4;
					}
					else
					{
						num4 = -1923217069;
						num5 = num4;
					}
					num = num4 ^ ((int)num2 * -1433438460);
					continue;
				}
				default:
				{
					string text = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "ACLOS-VoiceReplacer");
					try
					{
						if (!Directory.Exists(text))
						{
							while (true)
							{
								IL_00ae:
								int num3 = -204486495;
								while (true)
								{
									switch ((num2 = (uint)(num3 ^ -1762424695)) % 3)
									{
									case 2u:
										break;
									default:
										goto end_IL_00b3;
									case 1u:
										goto IL_00d0;
									case 0u:
										goto end_IL_00b3;
									}
									goto IL_00ae;
									IL_00d0:
									Directory.CreateDirectory(text);
									num3 = (int)(num2 * 984695883) ^ -785374416;
									continue;
									end_IL_00b3:
									break;
								}
								break;
							}
						}
					}
					catch
					{
					}
					return Path.Combine(text, "gamedir.txt");
				}
				}
				break;
			}
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static bool _dm(string P_0)
	{
		bool result = default;
		try
		{
			if (P_0 == null)
			{
				goto IL_0003;
			}
			goto IL_0078;
			IL_0003:
			int num = -1100549927;
			goto IL_0008;
			IL_0008:
			string text = default;
			while (true)
			{
				uint num2;
				switch ((num2 = (uint)(num ^ -697662174)) % 11)
				{
				case 3u:
					break;
				default:
					goto end_IL_0000;
				case 8u:
					goto IL_004a;
				case 10u:
					goto end_IL_0000;
				case 0u:
					goto IL_0078;
				case 6u:
					goto end_IL_0000;
				case 4u:
					result = false;
					num = (int)(num2 * 1151408453) ^ -1343474983;
					continue;
				case 1u:
					goto end_IL_0000;
				case 9u:
					result = false;
					num = ((int)num2 * -475879113) ^ 0x16192380;
					continue;
				case 5u:
					result = false;
					num = ((int)num2 * -1774437247) ^ 0x16A8B6B5;
					continue;
				case 7u:
					result = Directory.Exists(Path.Combine(text, "ShooterGame\\Content\\Paks"));
					num = -1043888204;
					continue;
				case 2u:
					goto end_IL_0000;
				}
				break;
				IL_004a:
				int num3;
				if (Directory.Exists(text))
				{
					num = -1673878512;
					num3 = num;
				}
				else
				{
					num = -796016798;
					num3 = num;
				}
			}
			goto IL_0003;
			IL_0078:
			text = P_0.Trim().Trim('"').TrimEnd('\\');
			int num4;
			if (text.Length < 4)
			{
				num = -488186155;
				num4 = num;
			}
			else
			{
				num = -1289761173;
				num4 = num;
			}
			goto IL_0008;
			end_IL_0000:;
		}
		catch
		{
			result = false;
		}
		return result;
	}

	private static string _0h(string P_0)
	{
		try
		{
			return Path.GetFileName(P_0.TrimEnd('\\'));
		}
		catch
		{
			return null;
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static string _vK(string P_0, out string P_1)
	{
		P_1 = null;
		int num3 = default;
		while (true)
		{
			int num = -4523350;
			while (true)
			{
				object obj;
				int num4;
				string text;
				uint num2;
				switch ((num2 = (uint)(num ^ -1089323007)) % 5)
				{
				case 0u:
					break;
				case 2u:
					P_1 = "没给路径。";
					num = -1640422126;
					continue;
				case 3u:
					obj = P_0.Trim().Trim('"');
					goto IL_005a;
				case 4u:
					if (P_0 == null)
					{
						obj = null;
						goto IL_005a;
					}
					num = ((int)num2 * -1766021354) ^ 0x511B82E8;
					continue;
				default:
					{
						return null;
					}
					IL_0112:
					num3 = 0;
					num4 = -1784415568;
					goto IL_00d3;
					IL_005a:
					text = (string)obj;
					if (string.IsNullOrEmpty(text))
					{
						num = -61517582;
						continue;
					}
					try
					{
						if (File.Exists(text))
						{
							while (true)
							{
								IL_0087:
								int num5 = -1465219041;
								while (true)
								{
									switch ((num2 = (uint)(num5 ^ -1089323007)) % 3)
									{
									case 0u:
										break;
									default:
										goto end_IL_008c;
									case 2u:
										goto IL_00aa;
									case 1u:
										goto end_IL_008c;
									}
									goto IL_0087;
									IL_00aa:
									text = Path.GetDirectoryName(text);
									num5 = ((int)num2 * -1720354958) ^ 0x1B92EF3E;
									continue;
									end_IL_008c:
									break;
								}
								break;
							}
						}
					}
					catch
					{
					}
					if (string.IsNullOrEmpty(text))
					{
						goto IL_00ce;
					}
					goto IL_0112;
					IL_00d3:
					while (true)
					{
						int num11;
						switch ((num2 = (uint)(num4 ^ -1089323007)) % 7)
						{
						case 3u:
							break;
						case 4u:
							P_1 = "这个路径不对。";
							num4 = -660572040;
							continue;
						case 2u:
							goto IL_0112;
						case 5u:
							if (_dm(text))
							{
								num4 = -1166479008;
								continue;
							}
							try
							{
								string directoryName = Path.GetDirectoryName(text.TrimEnd('\\'));
								while (true)
								{
									IL_0172:
									int num6 = -1652839080;
									while (true)
									{
										switch ((num2 = (uint)(num6 ^ -1089323007)) % 6)
										{
										case 4u:
											break;
										default:
											goto end_IL_0177;
										case 3u:
										{
											int num9;
											int num10;
											if (!string.IsNullOrEmpty(directoryName))
											{
												num9 = -873415865;
												num10 = num9;
											}
											else
											{
												num9 = -44049610;
												num10 = num9;
											}
											num6 = num9 ^ (int)(num2 * 1988273128);
											continue;
										}
										case 2u:
										{
											int num7;
											int num8;
											if (!(directoryName == text))
											{
												num7 = -655723152;
												num8 = num7;
											}
											else
											{
												num7 = -1092745520;
												num8 = num7;
											}
											num6 = num7 ^ ((int)num2 * -1388790063);
											continue;
										}
										case 5u:
											text = directoryName;
											num6 = -884612159;
											continue;
										case 0u:
											goto end_IL_0177;
										case 1u:
											goto IL_0239;
										}
										goto IL_0172;
										continue;
										end_IL_0177:
										break;
									}
									break;
								}
							}
							catch
							{
								goto IL_0239;
							}
							num3++;
							goto IL_0204;
						case 6u:
							return null;
						default:
							return text;
						case 1u:
							goto IL_022b;
							IL_022b:
							if (num3 < 4)
							{
								goto case 5u;
							}
							num11 = -776593751;
							goto IL_0209;
							IL_0204:
							num11 = -1314237826;
							goto IL_0209;
							IL_0239:
							P_1 = "这个文件夹里没有 ShooterGame 文件夹 —— 请选到游戏目录 (例: D:\\...\\VALORANT\\live)。";
							num11 = -1908366628;
							goto IL_0209;
							IL_0209:
							switch ((num2 = (uint)(num11 ^ -1089323007)) % 4)
							{
							case 2u:
								break;
							case 3u:
								goto IL_022b;
							case 0u:
								goto IL_0239;
							default:
								return null;
							}
							goto IL_0204;
						}
						break;
					}
					goto IL_00ce;
					IL_00ce:
					num4 = -1163376892;
					goto IL_00d3;
				}
				break;
			}
		}
	}

	public static string _Cb()
	{
		string result = default;
		try
		{
			string path = _Gc();
			if (!File.Exists(path))
			{
				goto IL_000e;
			}
			goto IL_0048;
			IL_000e:
			int num = -866841532;
			goto IL_0013;
			IL_0013:
			string text = default;
			while (true)
			{
				uint num2;
				switch ((num2 = (uint)(num ^ -972118242)) % 8)
				{
				case 6u:
					break;
				default:
					goto end_IL_0000;
				case 5u:
					goto IL_0048;
				case 1u:
					goto end_IL_0000;
				case 7u:
					goto end_IL_0000;
				case 0u:
					result = text;
					num = -784908838;
					continue;
				case 2u:
					result = null;
					num = (int)((num2 * 264622055) ^ 0x2F371129);
					continue;
				case 3u:
					result = null;
					num = ((int)num2 * -1879981630) ^ -1552487161;
					continue;
				case 4u:
					goto end_IL_0000;
				}
				break;
			}
			goto IL_000e;
			IL_0048:
			text = File.ReadAllText(path).Trim().Trim('"');
			int num3;
			if (!_dm(text))
			{
				num = -1644209331;
				num3 = num;
			}
			else
			{
				num = -731789754;
				num3 = num;
			}
			goto IL_0013;
			end_IL_0000:;
		}
		catch
		{
			result = null;
		}
		return result;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static bool _3A(string P_0, out string P_1)
	{
		P_1 = null;
		string text = default;
		string text2 = default;
		while (true)
		{
			int num = -1668894845;
			while (true)
			{
				uint num2;
				object obj;
				switch ((num2 = (uint)(num ^ -1627193428)) % 11)
				{
				case 6u:
					break;
				case 0u:
				{
					int num3;
					int num4;
					if (text == null)
					{
						num3 = -2062343694;
						num4 = num3;
					}
					else
					{
						num3 = -210228831;
						num4 = num3;
					}
					num = num3 ^ (int)(num2 * 1011228195);
					continue;
				}
				case 7u:
					if (text == null)
					{
						num = -2014089083;
						continue;
					}
					try
					{
						File.WriteAllText(_Gc(), text + Environment.NewLine);
						P_1 = "游戏目录已记住: " + text;
						return true;
					}
					catch (Exception ex)
					{
						P_1 = "记不住游戏目录: " + ex.Message;
						return false;
					}
				case 4u:
					P_1 = text2;
					return false;
				case 8u:
					obj = P_0.Trim().Trim('"');
					goto IL_00aa;
				case 1u:
				{
					int num7;
					int num8;
					if (!_dm(text))
					{
						num7 = 1509492329;
						num8 = num7;
					}
					else
					{
						num7 = 216187648;
						num8 = num7;
					}
					num = num7 ^ (int)(num2 * 973779280);
					continue;
				}
				case 9u:
					P_1 = "没给路径。";
					num = -817178895;
					continue;
				case 3u:
					text = _vK(text, out text2);
					num = ((int)num2 * -1402045983) ^ 0x404E5DC2;
					continue;
				case 2u:
				{
					int num5;
					int num6;
					if (text == null)
					{
						num5 = 511749671;
						num6 = num5;
					}
					else
					{
						num5 = 1602066360;
						num6 = num5;
					}
					num = num5 ^ (int)(num2 * 619473603);
					continue;
				}
				case 5u:
					if (P_0 == null)
					{
						obj = null;
						goto IL_00aa;
					}
					num = (int)(num2 * 1345890897) ^ -1232496003;
					continue;
				default:
					{
						return false;
					}
					IL_00aa:
					text = (string)obj;
					num = -1970798095;
					continue;
				}
				break;
			}
		}
	}

	public static void _RG()
	{
		try
		{
			string path = _Gc();
			while (true)
			{
				int num = -1973180445;
				while (true)
				{
					uint num2;
					switch ((num2 = (uint)(num ^ -1013175402)) % 4)
					{
					case 2u:
						break;
					default:
						return;
					case 1u:
					{
						int num3;
						int num4;
						if (!File.Exists(path))
						{
							num3 = -1436026901;
							num4 = num3;
						}
						else
						{
							num3 = -434231928;
							num4 = num3;
						}
						num = num3 ^ ((int)num2 * -801471715);
						continue;
					}
					case 3u:
						File.Delete(path);
						num = (int)(num2 * 1366622702) ^ -1645284104;
						continue;
					case 0u:
						return;
					}
					break;
				}
			}
		}
		catch
		{
		}
	}

	public static string _L(bool P_0, Action<string> P_1)
	{
		if (!P_0)
		{
			while (true)
			{
				int num = 42930649;
				while (true)
				{
					uint num2;
					switch ((num2 = (uint)(num ^ 0x58544738)) % 4)
					{
					case 3u:
						break;
					case 1u:
					{
						int num3;
						int num4;
						if (_nd)
						{
							num3 = 1788276689;
							num4 = num3;
						}
						else
						{
							num3 = 1464395347;
							num4 = num3;
						}
						num = num3 ^ (int)(num2 * 1742074433);
						continue;
					}
					case 0u:
						return _Zf;
					default:
						goto end_IL_0003;
					}
					break;
				}
				continue;
				end_IL_0003:
				break;
			}
		}
		_nd = true;
		_Zf = _8I(P_1);
		return _Zf;
	}

	private static bool _uB(string P_0)
	{
		if (P_0 == null)
		{
			goto IL_0003;
		}
		goto IL_0052;
		IL_0003:
		int num = 2015552034;
		goto IL_0008;
		IL_0008:
		int num3 = default;
		string text = default;
		while (true)
		{
			uint num2;
			switch ((num2 = (uint)(num ^ 0x5510BDA6)) % 9)
			{
			case 6u:
				break;
			case 7u:
				return false;
			case 2u:
				goto IL_0052;
			case 5u:
				num3++;
				num = 750127440;
				continue;
			case 0u:
				goto IL_006d;
			case 8u:
				goto IL_0090;
			case 3u:
				num = ((int)num2 * -633483492) ^ 0x57C3BA98;
				continue;
			case 4u:
				return true;
			default:
				return false;
			}
			break;
			IL_0090:
			int num4;
			if (num3 < _nA.Length)
			{
				num = 1925466552;
				num4 = num;
			}
			else
			{
				num = 529463644;
				num4 = num;
			}
			continue;
			IL_006d:
			int num5;
			if (!(text == _nA[num3]))
			{
				num = 113638618;
				num5 = num;
			}
			else
			{
				num = 615492335;
				num5 = num;
			}
		}
		goto IL_0003;
		IL_0052:
		text = P_0.ToLowerInvariant();
		num3 = 0;
		num = 1647885016;
		goto IL_0008;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static string _2H(string P_0, int P_1, int P_2, double P_3, Action<string> P_4, Stopwatch P_5)
	{
		if (P_3 > 0.0)
		{
			while (true)
			{
				int num = -1059663752;
				while (true)
				{
					uint num2;
					switch ((num2 = (uint)(num ^ -1367117647)) % 3)
					{
					case 0u:
						break;
					case 1u:
						goto IL_002f;
					default:
						return null;
					}
					break;
					IL_002f:
					if (!(P_5.Elapsed.TotalSeconds > P_3))
					{
						goto end_IL_000c;
					}
					num = ((int)num2 * -1087886998) ^ -996383304;
				}
				continue;
				end_IL_000c:
				break;
			}
		}
		string[] directories;
		string result = default;
		try
		{
			directories = Directory.GetDirectories(P_0);
		}
		catch
		{
			while (true)
			{
				IL_005e:
				int num3 = -1870158877;
				while (true)
				{
					uint num2;
					switch ((num2 = (uint)(num3 ^ -1367117647)) % 3)
					{
					case 0u:
						break;
					case 2u:
						goto IL_0081;
					default:
						goto end_IL_0063;
					}
					goto IL_005e;
					IL_0081:
					result = null;
					num3 = (int)((num2 * 1131915252) ^ 0x2ECA81C0);
					continue;
					end_IL_0063:
					break;
				}
				break;
			}
			goto IL_0235;
		}
		int num4 = 0;
		string text = default;
		while (true)
		{
			int num5;
			int num6;
			if (num4 < directories.Length)
			{
				num5 = -1627476040;
				num6 = num5;
			}
			else
			{
				num5 = -1655840030;
				num6 = num5;
			}
			while (true)
			{
				uint num2;
				switch ((num2 = (uint)(num5 ^ -1367117647)) % 14)
				{
				case 11u:
					num5 = -1627476040;
					continue;
				case 9u:
					break;
				case 4u:
					return text;
				case 0u:
				{
					int num11;
					int num12;
					if (!_dm(directories[num4]))
					{
						num11 = 1285694478;
						num12 = num11;
					}
					else
					{
						num11 = 869811366;
						num12 = num11;
					}
					num5 = num11 ^ ((int)num2 * -251359086);
					continue;
				}
				case 3u:
					return null;
				case 6u:
					P_4("扫到游戏目录: " + directories[num4]);
					num5 = -2055806067;
					continue;
				case 1u:
					num4++;
					num5 = -1826246277;
					continue;
				case 12u:
					return directories[num4];
				case 10u:
					text = _2H(directories[num4], P_1 + 1, P_2, P_3, P_4, P_5);
					num5 = (int)(num2 * 888277759) ^ -287001149;
					continue;
				case 8u:
				{
					int num9;
					int num10;
					if (text == null)
					{
						num9 = 1036821538;
						num10 = num9;
					}
					else
					{
						num9 = 1598634847;
						num10 = num9;
					}
					num5 = num9 ^ ((int)num2 * -1480439253);
					continue;
				}
				case 5u:
				{
					int num7;
					int num8;
					if (P_4 != null)
					{
						num7 = 437670877;
						num8 = num7;
					}
					else
					{
						num7 = 1894268505;
						num8 = num7;
					}
					num5 = num7 ^ ((int)num2 * -1023414916);
					continue;
				}
				case 2u:
					goto end_IL_00a4;
				case 7u:
					goto IL_021d;
				default:
					goto end_IL_0203;
				}
				int num13;
				if (!_uB(_0h(directories[num4])))
				{
					num5 = -699148449;
					num13 = num5;
				}
				else
				{
					num5 = -1084452648;
					num13 = num5;
				}
				continue;
				IL_021d:
				int num14;
				if (P_1 >= P_2)
				{
					num5 = -1084452648;
					num14 = num5;
				}
				else
				{
					num5 = -1550928427;
					num14 = num5;
				}
				continue;
				end_IL_00a4:
				break;
			}
			continue;
			end_IL_0203:
			break;
		}
		goto IL_0235;
		IL_0235:
		return result;
	}

	public static string _OA(string P_0, Action<string> P_1)
	{
		if (string.IsNullOrEmpty(P_0))
		{
			goto IL_0008;
		}
		goto IL_005c;
		IL_0008:
		int num = -1319834802;
		goto IL_000d;
		IL_000d:
		string directoryName = default;
		int num4 = default;
		string text2 = default;
		while (true)
		{
			uint num2;
			switch ((num2 = (uint)(num ^ -844564196)) % 5)
			{
			case 2u:
				break;
			case 1u:
				P_0 = _DI();
				num = (int)((num2 * 1908070168) ^ 0x1936ACB6);
				continue;
			case 4u:
				return null;
			case 0u:
				goto IL_005c;
			default:
			{
				Stopwatch stopwatch = Stopwatch.StartNew();
				try
				{
					string text = Path.GetDirectoryName(P_0);
					while (true)
					{
						IL_0082:
						int num3 = -877636038;
						while (true)
						{
							switch ((num2 = (uint)(num3 ^ -844564196)) % 14)
							{
							case 3u:
								break;
							default:
								goto end_IL_0087;
							case 11u:
							{
								int num9;
								int num10;
								if (!(directoryName == text))
								{
									num9 = 1979003253;
									num10 = num9;
								}
								else
								{
									num9 = 2092701151;
									num10 = num9;
								}
								num3 = num9 ^ (int)(num2 * 138055610);
								continue;
							}
							case 9u:
							{
								int num12;
								if (num4 >= 4)
								{
									num3 = -467637943;
									num12 = num3;
								}
								else
								{
									num3 = -461590278;
									num12 = num3;
								}
								continue;
							}
							case 5u:
							{
								text2 = _2H(text, 0, 3, 20.0, P_1, stopwatch);
								int num11;
								if (text2 != null)
								{
									num3 = -1661227858;
									num11 = num3;
								}
								else
								{
									num3 = -2122871023;
									num11 = num3;
								}
								continue;
							}
							case 6u:
							{
								int num6;
								if (!_dm(text))
								{
									num3 = -1460076249;
									num6 = num3;
								}
								else
								{
									num3 = -666546648;
									num6 = num3;
								}
								continue;
							}
							case 2u:
								return text2;
							case 0u:
							{
								int num7;
								int num8;
								if (string.IsNullOrEmpty(text))
								{
									num7 = 577356627;
									num8 = num7;
								}
								else
								{
									num7 = 792693652;
									num8 = num7;
								}
								num3 = num7 ^ ((int)num2 * -1711563265);
								continue;
							}
							case 8u:
								num4 = 0;
								num3 = (int)((num2 * 415478933) ^ 0x6350331E);
								continue;
							case 7u:
								text = directoryName;
								num3 = (int)(num2 * 29603020) ^ -1105170964;
								continue;
							case 13u:
							{
								directoryName = Path.GetDirectoryName(text.TrimEnd('\\'));
								int num5;
								if (string.IsNullOrEmpty(directoryName))
								{
									num3 = -467637943;
									num5 = num3;
								}
								else
								{
									num3 = -508073637;
									num5 = num3;
								}
								continue;
							}
							case 4u:
								num4++;
								num3 = ((int)num2 * -1929370664) ^ 0x95545C3;
								continue;
							case 12u:
								return text;
							case 10u:
								num3 = ((int)num2 * -1893369311) ^ -883744193;
								continue;
							case 1u:
								goto end_IL_0087;
							}
							goto IL_0082;
							continue;
							end_IL_0087:
							break;
						}
						break;
					}
				}
				catch
				{
				}
				return null;
			}
			}
			break;
		}
		goto IL_0008;
		IL_005c:
		int num13;
		if (string.IsNullOrEmpty(P_0))
		{
			num = -1543898068;
			num13 = num;
		}
		else
		{
			num = -824595040;
			num13 = num;
		}
		goto IL_000d;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static string _8I(Action<string> P_0)
	{
		DriveInfo[] drives;
		string result = default;
		try
		{
			drives = DriveInfo.GetDrives();
		}
		catch
		{
			while (true)
			{
				IL_0009:
				int num = -1899594010;
				while (true)
				{
					uint num2;
					switch ((num2 = (uint)(num ^ -237436512)) % 3)
					{
					case 0u:
						break;
					case 1u:
						goto IL_002c;
					default:
						goto end_IL_000e;
					}
					goto IL_0009;
					IL_002c:
					result = null;
					num = (int)((num2 * 1141159679) ^ 0x2720175);
					continue;
					end_IL_000e:
					break;
				}
				break;
			}
			goto IL_03cf;
		}
		int num3 = 0;
		int num7 = default;
		string fullName = default;
		string text = default;
		string text2 = default;
		string fullName2 = default;
		while (true)
		{
			uint num2;
			if (num3 < drives.Length)
			{
				try
				{
					if (drives[num3].DriveType == DriveType.Fixed)
					{
						while (true)
						{
							IL_0059:
							int num4 = -1612304594;
							while (true)
							{
								switch ((num2 = (uint)(num4 ^ -237436512)) % 14)
								{
								case 0u:
									break;
								default:
									goto end_IL_005e;
								case 2u:
								{
									int num10;
									int num11;
									if (drives[num3].IsReady)
									{
										num10 = -2040556297;
										num11 = num10;
									}
									else
									{
										num10 = -378747344;
										num11 = num10;
									}
									num4 = num10 ^ ((int)num2 * -607428861);
									continue;
								}
								case 3u:
									num7++;
									num4 = -778724409;
									continue;
								case 4u:
									goto end_IL_005e;
								case 7u:
								{
									int num12;
									if (num7 < _JH.Length)
									{
										num4 = -138187017;
										num12 = num4;
									}
									else
									{
										num4 = -1828662186;
										num12 = num4;
									}
									continue;
								}
								case 9u:
									fullName = drives[num3].RootDirectory.FullName;
									num7 = 0;
									num4 = -916862592;
									continue;
								case 1u:
									text = Path.Combine(fullName, _JH[num7]);
									num4 = -373408725;
									continue;
								case 5u:
									result = text;
									num4 = -1300311221;
									continue;
								case 11u:
								{
									int num8;
									int num9;
									if (!_dm(text))
									{
										num8 = -1389551814;
										num9 = num8;
									}
									else
									{
										num8 = -330185547;
										num9 = num8;
									}
									num4 = num8 ^ (int)(num2 * 795444499);
									continue;
								}
								case 12u:
								{
									int num5;
									int num6;
									if (P_0 == null)
									{
										num5 = -1101272011;
										num6 = num5;
									}
									else
									{
										num5 = -1805456848;
										num6 = num5;
									}
									num4 = num5 ^ ((int)num2 * -718805300);
									continue;
								}
								case 8u:
									P_0("常见位置命中: " + text);
									num4 = -1451866619;
									continue;
								case 10u:
									num4 = (int)((num2 * 1971335766) ^ 0x3CCE107);
									continue;
								case 6u:
									goto end_IL_005e;
								case 13u:
									goto end_IL_0205;
								}
								goto IL_0059;
								continue;
								end_IL_005e:
								break;
							}
							break;
						}
					}
				}
				catch
				{
				}
				num3++;
				goto IL_01e2;
			}
			int num13 = -1206703996;
			goto IL_01e7;
			IL_01e2:
			num13 = -2045908631;
			goto IL_01e7;
			IL_01e7:
			switch ((num2 = (uint)(num13 ^ -237436512)) % 3)
			{
			case 0u:
				break;
			case 2u:
				continue;
			default:
				goto IL_0215;
			}
			goto IL_01e2;
			IL_0215:
			Stopwatch stopwatch = Stopwatch.StartNew();
			int num14 = 0;
			while (true)
			{
				if (num14 < drives.Length)
				{
					try
					{
						if (drives[num14].DriveType == DriveType.Fixed)
						{
							while (true)
							{
								IL_0230:
								int num15 = -1564221502;
								while (true)
								{
									switch ((num2 = (uint)(num15 ^ -237436512)) % 11)
									{
									case 6u:
										break;
									default:
										goto end_IL_0235;
									case 3u:
										text2 = _2H(fullName2, 0, 3, 90.0, P_0, stopwatch);
										num15 = -190697027;
										continue;
									case 0u:
										fullName2 = drives[num14].RootDirectory.FullName;
										num15 = -1317586668;
										continue;
									case 8u:
										goto end_IL_0235;
									case 5u:
									{
										int num18;
										int num19;
										if (drives[num14].IsReady)
										{
											num18 = -441002062;
											num19 = num18;
										}
										else
										{
											num18 = -1272954323;
											num19 = num18;
										}
										num15 = num18 ^ (int)(num2 * 1717814379);
										continue;
									}
									case 10u:
										result = text2;
										num15 = (int)((num2 * 155657668) ^ 0x7E7F52F);
										continue;
									case 7u:
									{
										int num20;
										int num21;
										if (text2 != null)
										{
											num20 = 1836997220;
											num21 = num20;
										}
										else
										{
											num20 = 1627411215;
											num21 = num20;
										}
										num15 = num20 ^ ((int)num2 * -1655572967);
										continue;
									}
									case 4u:
										P_0("正在扫 " + fullName2 + " ...");
										num15 = -1481864010;
										continue;
									case 1u:
									{
										int num16;
										int num17;
										if (P_0 != null)
										{
											num16 = -1477090824;
											num17 = num16;
										}
										else
										{
											num16 = -809068474;
											num17 = num16;
										}
										num15 = num16 ^ ((int)num2 * -744399956);
										continue;
									}
									case 2u:
										goto end_IL_0235;
									case 9u:
										goto end_IL_03ac;
									}
									goto IL_0230;
									continue;
									end_IL_0235:
									break;
								}
								break;
							}
						}
					}
					catch
					{
					}
					num14++;
					goto IL_0385;
				}
				int num22 = -2027631326;
				goto IL_038a;
				IL_038a:
				switch ((num2 = (uint)(num22 ^ -237436512)) % 4)
				{
				case 0u:
					break;
				case 3u:
					continue;
				case 2u:
					return null;
				default:
					goto end_IL_03ac;
				}
				goto IL_0385;
				IL_0385:
				num22 = -1981271457;
				goto IL_038a;
				continue;
				end_IL_03ac:
				break;
			}
			break;
			continue;
			end_IL_0205:
			break;
		}
		goto IL_03cf;
		IL_03cf:
		return result;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static string _wB(out string P_0)
	{
		P_0 = null;
		string text4 = default;
		string text = default;
		string text2 = default;
		string text3 = default;
		string text5 = default;
		while (true)
		{
			int num = -1921010086;
			while (true)
			{
				uint num2;
				switch ((num2 = (uint)(num ^ -1366954577)) % 15)
				{
				case 13u:
					break;
				case 7u:
				{
					text4 = _5e();
					int num10;
					if (text4 == null)
					{
						num = -698714497;
						num10 = num;
					}
					else
					{
						num = -510099853;
						num10 = num;
					}
					continue;
				}
				case 1u:
				{
					text = _OA(null, null);
					int num9;
					if (text != null)
					{
						num = -232409983;
						num9 = num;
					}
					else
					{
						num = -2129544617;
						num9 = num;
					}
					continue;
				}
				case 11u:
				{
					int num5;
					int num6;
					if (text2 != null)
					{
						num5 = -380256642;
						num6 = num5;
					}
					else
					{
						num5 = -819158199;
						num6 = num5;
					}
					num = num5 ^ ((int)num2 * -2010071791);
					continue;
				}
				case 14u:
					P_0 = "自动扫描";
					return text3;
				case 2u:
					return text5;
				case 4u:
				{
					int num7;
					int num8;
					if (text3 == null)
					{
						num7 = -752114504;
						num8 = num7;
					}
					else
					{
						num7 = -1325842863;
						num8 = num7;
					}
					num = num7 ^ (int)(num2 * 1602617411);
					continue;
				}
				case 6u:
				{
					text5 = _Cb();
					int num3;
					int num4;
					if (text5 == null)
					{
						num3 = -1016917561;
						num4 = num3;
					}
					else
					{
						num3 = -1932992997;
						num4 = num3;
					}
					num = num3 ^ ((int)num2 * -276095068);
					continue;
				}
				case 3u:
					P_0 = "手动指定";
					num = -747161660;
					continue;
				case 10u:
					P_0 = "安装记录";
					return text4;
				case 5u:
					text3 = _L(false, null);
					num = -1623807228;
					continue;
				case 0u:
					text2 = _MF();
					num = -2036316736;
					continue;
				case 9u:
					P_0 = "登录器记录";
					return text2;
				case 12u:
					P_0 = "自动扫描(登录器旁边)";
					return text;
				default:
					return null;
				}
				break;
			}
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static string _5e()
	{
		try
		{
			string[] array = new string[2];
			string text = default;
			string[] array2 = default;
			int num3 = default;
			while (true)
			{
				IL_0008:
				int num = -1011638587;
				while (true)
				{
					uint num2;
					switch ((num2 = (uint)(num ^ -492383572)) % 13)
					{
					case 7u:
						break;
					default:
						goto end_IL_000d;
					case 2u:
						num = ((int)num2 * -1315009022) ^ 0x5DD49C62;
						continue;
					case 12u:
						array[1] = "SOFTWARE\\Microsoft\\Windows\\CurrentVersion\\Uninstall";
						num = -1506511530;
						continue;
					case 0u:
					{
						text = _Mb(_hE(array2[num3] + "\\无畏契约", "InstallSource"));
						int num5;
						if (text != null)
						{
							num = -1627554973;
							num5 = num;
						}
						else
						{
							num = -1950821645;
							num5 = num;
						}
						continue;
					}
					case 10u:
						array2 = array;
						num = (int)(num2 * 774128650) ^ -54442799;
						continue;
					case 9u:
					{
						int num6;
						if (num3 >= array2.Length)
						{
							num = -1720264436;
							num6 = num;
						}
						else
						{
							num = -744164644;
							num6 = num;
						}
						continue;
					}
					case 6u:
						return text;
					case 3u:
						num3++;
						num = -2093908882;
						continue;
					case 8u:
						num3 = 0;
						num = ((int)num2 * -733739768) ^ -1647559070;
						continue;
					case 4u:
					{
						text = _jh(_hE(array2[num3] + "\\AntiCheatExpert", "DisplayIcon"));
						int num4;
						if (text == null)
						{
							num = -941306146;
							num4 = num;
						}
						else
						{
							num = -1587483564;
							num4 = num;
						}
						continue;
					}
					case 11u:
						return text;
					case 1u:
						array[0] = "SOFTWARE\\WOW6432Node\\Microsoft\\Windows\\CurrentVersion\\Uninstall";
						num = -1571193986;
						continue;
					case 5u:
						goto end_IL_000d;
					}
					goto IL_0008;
					continue;
					end_IL_000d:
					break;
				}
				break;
			}
		}
		catch
		{
		}
		return null;
	}

	private static string _hE(string P_0, string P_1)
	{
		string result = default;
		try
		{
			RegistryKey registryKey = Registry.LocalMachine.OpenSubKey(P_0, writable: false);
			try
			{
				if (registryKey == null)
				{
					goto IL_0010;
				}
				goto IL_0065;
				IL_0010:
				int num = -2122354113;
				goto IL_0015;
				IL_0015:
				object value = default;
				while (true)
				{
					uint num2;
					object obj;
					switch ((num2 = (uint)(num ^ -133400411)) % 7)
					{
					case 3u:
						break;
					default:
						goto end_IL_000d;
					case 6u:
						result = null;
						num = ((int)num2 * -2134788188) ^ -2026031955;
						continue;
					case 1u:
						if (value != null)
						{
							num = ((int)num2 * -1923023128) ^ 0x73A5F35F;
							continue;
						}
						obj = null;
						goto IL_007e;
					case 0u:
						goto IL_0065;
					case 5u:
						obj = value.ToString();
						goto IL_007e;
					case 2u:
						goto end_IL_000d;
					case 4u:
						goto end_IL_000d;
						IL_007e:
						result = (string)obj;
						num = -1641611683;
						continue;
					}
					break;
				}
				goto IL_0010;
				IL_0065:
				value = registryKey.GetValue(P_1, null);
				num = -11142535;
				goto IL_0015;
				end_IL_000d:;
			}
			finally
			{
				if (registryKey != null)
				{
					while (true)
					{
						IL_00a2:
						int num3 = -1944100232;
						while (true)
						{
							uint num2;
							switch ((num2 = (uint)(num3 ^ -133400411)) % 3)
							{
							case 0u:
								break;
							default:
								goto end_IL_00a7;
							case 1u:
								goto IL_00c4;
							case 2u:
								goto end_IL_00a7;
							}
							goto IL_00a2;
							IL_00c4:
							((IDisposable)registryKey).Dispose();
							num3 = ((int)num2 * -357389226) ^ 0x19E108DD;
							continue;
							end_IL_00a7:
							break;
						}
						break;
					}
				}
			}
		}
		catch
		{
			while (true)
			{
				IL_00db:
				int num4 = -319191846;
				while (true)
				{
					uint num2;
					switch ((num2 = (uint)(num4 ^ -133400411)) % 3)
					{
					case 0u:
						break;
					default:
						goto end_IL_00e0;
					case 2u:
						goto IL_00fd;
					case 1u:
						goto end_IL_00e0;
					}
					goto IL_00db;
					IL_00fd:
					result = null;
					num4 = (int)(num2 * 1539303602) ^ -1364134545;
					continue;
					end_IL_00e0:
					break;
				}
				break;
			}
		}
		return result;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static string _Mb(string P_0)
	{
		string result = default;
		try
		{
			if (string.IsNullOrEmpty(P_0))
			{
				goto IL_000b;
			}
			goto IL_014f;
			IL_000b:
			int num = 2094426812;
			goto IL_0010;
			IL_0010:
			string text2 = default;
			string text = default;
			while (true)
			{
				uint num2;
				switch ((num2 = (uint)(num ^ 0x45E46BFD)) % 13)
				{
				case 6u:
					break;
				default:
					goto end_IL_0000;
				case 1u:
					result = text2;
					num = ((int)num2 * -1880367133) ^ 0x640E54DF;
					continue;
				case 8u:
					result = null;
					num = (int)(num2 * 467416908) ^ -902670058;
					continue;
				case 3u:
					text = Path.Combine(text2, "live");
					num = 1148084447;
					continue;
				case 5u:
					result = null;
					goto IL_018b;
				case 10u:
					goto IL_00f9;
				case 2u:
				{
					int num3;
					int num4;
					if (_CL(text))
					{
						num3 = 1158296352;
						num4 = num3;
					}
					else
					{
						num3 = 1748443630;
						num4 = num3;
					}
					num = num3 ^ ((int)num2 * -2090363800);
					continue;
				}
				case 11u:
					result = text;
					num = ((int)num2 * -2041268636) ^ 0x30345554;
					continue;
				case 4u:
					goto IL_014f;
				case 7u:
					goto end_IL_0000;
				case 0u:
				case 9u:
				case 12u:
					goto IL_018b;
				}
				break;
				IL_00f9:
				int num5;
				if (!_CL(text2))
				{
					num = 1342869667;
					num5 = num;
				}
				else
				{
					num = 2030008538;
					num5 = num;
				}
			}
			goto IL_000b;
			IL_014f:
			text2 = P_0.Trim().TrimEnd('\\');
			int num6;
			if (!Directory.Exists(text2))
			{
				num = 1273229382;
				num6 = num;
			}
			else
			{
				num = 966633966;
				num6 = num;
			}
			goto IL_0010;
			end_IL_0000:;
		}
		catch
		{
		}
		return null;
		IL_018b:
		return result;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static string _jh(string P_0)
	{
		string result = default;
		try
		{
			if (string.IsNullOrEmpty(P_0))
			{
				goto IL_000b;
			}
			goto IL_00ef;
			IL_000b:
			int num = 35389060;
			goto IL_0010;
			IL_0010:
			int num3 = default;
			string text2 = default;
			string text = default;
			while (true)
			{
				uint num2;
				switch ((num2 = (uint)(num ^ 0x1422239D)) % 10)
				{
				case 3u:
					break;
				default:
					goto end_IL_0000;
				case 8u:
					result = null;
					goto IL_0136;
				case 1u:
				{
					int num4;
					int num5;
					if (num3 <= 0)
					{
						num4 = -1349566734;
						num5 = num4;
					}
					else
					{
						num4 = -170694416;
						num5 = num4;
					}
					num = num4 ^ ((int)num2 * -2079916547);
					continue;
				}
				case 7u:
					result = text2;
					num = (int)((num2 * 1091403170) ^ 0x2F3B3A21);
					continue;
				case 5u:
					result = null;
					goto IL_0136;
				case 2u:
					goto IL_00ca;
				case 0u:
					goto IL_00ef;
				case 6u:
					num3 = text.IndexOf("\\ShooterGame\\", StringComparison.OrdinalIgnoreCase);
					num = 2138741452;
					continue;
				case 9u:
					goto end_IL_0000;
				case 4u:
					goto IL_0136;
				}
				break;
				IL_00ca:
				text2 = text.Substring(0, num3);
				int num6;
				if (_CL(text2))
				{
					num = 931869968;
					num6 = num;
				}
				else
				{
					num = 782522050;
					num6 = num;
				}
			}
			goto IL_000b;
			IL_00ef:
			text = P_0.Trim().Trim('"');
			num = 1106806035;
			goto IL_0010;
			end_IL_0000:;
		}
		catch
		{
		}
		return null;
		IL_0136:
		return result;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static bool _CL(string P_0)
	{
		bool result = default;
		try
		{
			if (!string.IsNullOrEmpty(P_0))
			{
				while (true)
				{
					int num = 1376653875;
					while (true)
					{
						uint num2;
						switch ((num2 = (uint)(num ^ 0x3ACABC3C)) % 4)
						{
						case 2u:
							break;
						case 3u:
						{
							int num3;
							int num4;
							if (!Directory.Exists(P_0))
							{
								num3 = -1988898939;
								num4 = num3;
							}
							else
							{
								num3 = -215013128;
								num4 = num3;
							}
							num = num3 ^ ((int)num2 * -36363901);
							continue;
						}
						case 0u:
							goto end_IL_0008;
						default:
							result = File.Exists(Path.Combine(P_0, "ShooterGame\\Binaries\\Win64\\VALORANT-Win64-Shipping.exe"));
							goto end_IL_0000;
						}
						break;
					}
					continue;
					end_IL_0008:
					break;
				}
			}
			result = false;
			end_IL_0000:;
		}
		catch
		{
			while (true)
			{
				IL_0071:
				int num5 = 1642703509;
				while (true)
				{
					uint num2;
					switch ((num2 = (uint)(num5 ^ 0x3ACABC3C)) % 3)
					{
					case 0u:
						break;
					default:
						goto end_IL_0076;
					case 2u:
						goto IL_0093;
					case 1u:
						goto end_IL_0076;
					}
					goto IL_0071;
					IL_0093:
					result = false;
					num5 = (int)(num2 * 980064976) ^ -1328282151;
					continue;
					end_IL_0076:
					break;
				}
				break;
			}
		}
		return result;
	}

	public static string _wc()
	{
		string text;
		return _wB(out text);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static string _1m()
	{
		string text = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "ACLOS-VoiceReplacer");
		try
		{
			if (!Directory.Exists(text))
			{
				while (true)
				{
					IL_001d:
					int num = -1717082318;
					while (true)
					{
						uint num2;
						switch ((num2 = (uint)(num ^ -1783705528)) % 3)
						{
						case 0u:
							break;
						default:
							goto end_IL_0022;
						case 2u:
							goto IL_003f;
						case 1u:
							goto end_IL_0022;
						}
						goto IL_001d;
						IL_003f:
						Directory.CreateDirectory(text);
						num = ((int)num2 * -26283663) ^ -1223142966;
						continue;
						end_IL_0022:
						break;
					}
					break;
				}
			}
		}
		catch
		{
		}
		return Path.Combine(text, "ui.txt");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static bool _pI()
	{
		try
		{
			return _0L("log") == "1";
		}
		catch
		{
		}
		return false;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static void _Xk(bool P_0)
	{
		try
		{
			_Mf("log", P_0 ? "1" : "0");
		}
		catch
		{
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static string[] _0g()
	{
		List<string> list = new List<string>();
		try
		{
			list.Add(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "ACLOS-VoiceReplacer"));
		}
		catch
		{
		}
		try
		{
			string text = _1H();
			while (true)
			{
				IL_002b:
				int num = 236039408;
				while (true)
				{
					uint num2;
					switch ((num2 = (uint)(num ^ 0x1E67BDD2)) % 4)
					{
					case 0u:
						break;
					default:
						goto end_IL_0030;
					case 2u:
					{
						int num3;
						int num4;
						if (!string.IsNullOrEmpty(text))
						{
							num3 = -353218815;
							num4 = num3;
						}
						else
						{
							num3 = -585070525;
							num4 = num3;
						}
						num = num3 ^ (int)(num2 * 1822359255);
						continue;
					}
					case 1u:
						list.Add(text);
						num = ((int)num2 * -492611174) ^ 0x66C1893F;
						continue;
					case 3u:
						goto end_IL_0030;
					}
					goto IL_002b;
					continue;
					end_IL_0030:
					break;
				}
				break;
			}
		}
		catch
		{
		}
		try
		{
			list.Add(Path.Combine(Path.GetTempPath(), "ACLOS-VoiceReplacer"));
		}
		catch
		{
		}
		return list.ToArray();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static string _0L(string P_0)
	{
		string[] array = _0g();
		int num = 0;
		int num4 = default;
		string text = default;
		string[] array2 = default;
		int num8 = default;
		string result = default;
		while (true)
		{
			uint num3;
			if (num < array.Length)
			{
				try
				{
					string path = Path.Combine(array[num], "ui.txt");
					while (true)
					{
						IL_001e:
						int num2 = 1188862940;
						while (true)
						{
							switch ((num3 = (uint)(num2 ^ 0x6B5B70C9)) % 15)
							{
							case 2u:
								break;
							default:
								goto end_IL_0023;
							case 1u:
							{
								int num6;
								int num7;
								if (!File.Exists(path))
								{
									num6 = 1181036904;
									num7 = num6;
								}
								else
								{
									num6 = 1202735143;
									num7 = num6;
								}
								num2 = num6 ^ ((int)num3 * -1780325988);
								continue;
							}
							case 11u:
								num4++;
								num2 = 1292966347;
								continue;
							case 3u:
								goto end_IL_0023;
							case 0u:
								text = array2[num4].Trim();
								num2 = 1287543264;
								continue;
							case 6u:
								array2 = File.ReadAllLines(path);
								num2 = 659461295;
								continue;
							case 10u:
								num2 = ((int)num3 * -1637146601) ^ -22154576;
								continue;
							case 7u:
								num4 = 0;
								num2 = ((int)num3 * -1592835059) ^ 0x592B6BDA;
								continue;
							case 14u:
							{
								int num11;
								int num12;
								if (!string.Equals(text.Substring(0, num8).Trim(), P_0, StringComparison.OrdinalIgnoreCase))
								{
									num11 = 98452843;
									num12 = num11;
								}
								else
								{
									num11 = 1909225948;
									num12 = num11;
								}
								num2 = num11 ^ (int)(num3 * 445502019);
								continue;
							}
							case 5u:
								num8 = text.IndexOf('=');
								num2 = ((int)num3 * -2122112189) ^ 0x2DA96009;
								continue;
							case 4u:
							{
								int num9;
								int num10;
								if (num8 <= 0)
								{
									num9 = 2092158168;
									num10 = num9;
								}
								else
								{
									num9 = 1830802942;
									num10 = num9;
								}
								num2 = num9 ^ (int)(num3 * 1706294283);
								continue;
							}
							case 13u:
								result = text.Substring(num8 + 1).Trim();
								num2 = ((int)num3 * -1696132224) ^ -1772473589;
								continue;
							case 9u:
							{
								int num5;
								if (num4 < array2.Length)
								{
									num2 = 950199936;
									num5 = num2;
								}
								else
								{
									num2 = 355773750;
									num5 = num2;
								}
								continue;
							}
							case 8u:
								goto end_IL_0023;
							case 12u:
								goto end_IL_020b;
							}
							goto IL_001e;
							continue;
							end_IL_0023:
							break;
						}
						break;
					}
				}
				catch
				{
				}
				num++;
				goto IL_01e4;
			}
			int num13 = 31533939;
			goto IL_01e9;
			IL_01e9:
			switch ((num3 = (uint)(num13 ^ 0x6B5B70C9)) % 4)
			{
			case 3u:
				break;
			case 1u:
				continue;
			case 2u:
				return null;
			default:
				goto end_IL_020b;
			}
			goto IL_01e4;
			IL_01e4:
			num13 = 2096514592;
			goto IL_01e9;
			continue;
			end_IL_020b:
			break;
		}
		return result;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static void _Mf(string P_0, string P_1)
	{
		string[] array = _0g();
		int num = 0;
		string path = default;
		List<string> list = default;
		int num5 = default;
		string[] array2 = default;
		bool flag = default;
		int num4 = default;
		string text = default;
		while (true)
		{
			uint num3;
			if (num < array.Length)
			{
				try
				{
					if (!Directory.Exists(array[num]))
					{
						goto IL_001a;
					}
					goto IL_00ef;
					IL_001a:
					int num2 = 1460733905;
					goto IL_001f;
					IL_001f:
					while (true)
					{
						switch ((num3 = (uint)(num2 ^ 0x5AB503CA)) % 25)
						{
						case 14u:
							break;
						default:
							return;
						case 16u:
							num2 = ((int)num3 * -290808579) ^ -48998783;
							continue;
						case 0u:
						{
							int num12;
							int num13;
							if (!File.Exists(path))
							{
								num12 = -880287734;
								num13 = num12;
							}
							else
							{
								num12 = -1760429122;
								num13 = num12;
							}
							num2 = num12 ^ ((int)num3 * -71510605);
							continue;
						}
						case 11u:
							goto IL_00d1;
						case 23u:
							goto IL_00ef;
						case 17u:
							num2 = (int)(num3 * 291105647) ^ -783784982;
							continue;
						case 8u:
							list.Add(P_0 + "=" + P_1);
							num2 = 1768840883;
							continue;
						case 19u:
							goto IL_013c;
						case 4u:
							File.WriteAllText(path, string.Join(Environment.NewLine, list.ToArray()) + Environment.NewLine, new UTF8Encoding(encoderShouldEmitUTF8Identifier: false));
							num2 = 175466247;
							continue;
						case 10u:
							list = new List<string>();
							num2 = (int)((num3 * 1989029746) ^ 0x68DEF169);
							continue;
						case 3u:
						{
							int num8;
							int num9;
							if (num5 <= 0)
							{
								num8 = -1556461713;
								num9 = num8;
							}
							else
							{
								num8 = -831475140;
								num9 = num8;
							}
							num2 = num8 ^ (int)(num3 * 543602177);
							continue;
						}
						case 15u:
						{
							int num14;
							int num15;
							if (P_1 != null)
							{
								num14 = 2065877645;
								num15 = num14;
							}
							else
							{
								num14 = 717017847;
								num15 = num14;
							}
							num2 = num14 ^ ((int)num3 * -802561206);
							continue;
						}
						case 21u:
						{
							int num10;
							int num11;
							if (P_1 == null)
							{
								num10 = 134826089;
								num11 = num10;
							}
							else
							{
								num10 = 1229169596;
								num11 = num10;
							}
							num2 = num10 ^ ((int)num3 * -862034994);
							continue;
						}
						case 12u:
							array2 = File.ReadAllLines(path);
							num2 = (int)((num3 * 1809365749) ^ 0x3E1D10F4);
							continue;
						case 1u:
							flag = false;
							num2 = ((int)num3 * -152187509) ^ -995644152;
							continue;
						case 18u:
							flag = true;
							num2 = 1234980453;
							continue;
						case 7u:
							num4++;
							num2 = 250024676;
							continue;
						case 13u:
							Directory.CreateDirectory(array[num]);
							num2 = ((int)num3 * -1750896806) ^ 0x46E1CC75;
							continue;
						case 9u:
							num4 = 0;
							num2 = ((int)num3 * -325829278) ^ -436618039;
							continue;
						case 6u:
							list.Add(text);
							num2 = ((int)num3 * -1018860211) ^ -2136236066;
							continue;
						case 20u:
						{
							int num6;
							int num7;
							if (!string.Equals(text.Substring(0, num5).Trim(), P_0, StringComparison.OrdinalIgnoreCase))
							{
								num6 = 1816564973;
								num7 = num6;
							}
							else
							{
								num6 = 601757848;
								num7 = num6;
							}
							num2 = num6 ^ ((int)num3 * -1875510605);
							continue;
						}
						case 24u:
							text = array2[num4].Trim();
							num5 = text.IndexOf('=');
							num2 = 522399594;
							continue;
						case 2u:
							list.Add(P_0 + "=" + P_1);
							num2 = 562367127;
							continue;
						case 5u:
							goto IL_0313;
						case 22u:
							return;
						}
						break;
						IL_0313:
						int num16;
						if (flag)
						{
							num2 = 1768840883;
							num16 = num2;
						}
						else
						{
							num2 = 682464833;
							num16 = num2;
						}
						continue;
						IL_013c:
						int num17;
						if (num4 >= array2.Length)
						{
							num2 = 1632221985;
							num17 = num2;
						}
						else
						{
							num2 = 2133862806;
							num17 = num2;
						}
						continue;
						IL_00d1:
						int num18;
						if (text.Length > 0)
						{
							num2 = 753183587;
							num18 = num2;
						}
						else
						{
							num2 = 189214731;
							num18 = num2;
						}
					}
					goto IL_001a;
					IL_00ef:
					path = Path.Combine(array[num], "ui.txt");
					num2 = 1853014851;
					goto IL_001f;
				}
				catch
				{
				}
				num++;
				goto IL_0334;
			}
			int num19 = 53385367;
			goto IL_0339;
			IL_0339:
			switch ((num3 = (uint)(num19 ^ 0x5AB503CA)) % 3)
			{
			case 2u:
				break;
			default:
				return;
			case 1u:
				continue;
			case 0u:
				return;
			}
			goto IL_0334;
			IL_0334:
			num19 = 373472353;
			goto IL_0339;
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static string _vC()
	{
		string text = _wc();
		if (text == null)
		{
			goto IL_0009;
		}
		goto IL_0058;
		IL_0009:
		int num = 978483353;
		goto IL_000e;
		IL_000e:
		string text2 = default;
		while (true)
		{
			uint num2;
			switch ((num2 = (uint)(num ^ 0x6EE23BE)) % 6)
			{
			case 5u:
				break;
			case 1u:
			{
				int num3;
				int num4;
				if (!Directory.Exists(text2))
				{
					num3 = 304286036;
					num4 = num3;
				}
				else
				{
					num3 = 392928516;
					num4 = num3;
				}
				num = num3 ^ (int)(num2 * 853206364);
				continue;
			}
			case 2u:
				goto IL_0058;
			case 4u:
				return null;
			case 3u:
				return null;
			default:
				return text2;
			}
			break;
		}
		goto IL_0009;
		IL_0058:
		text2 = Path.Combine(text, "ShooterGame\\Content\\Paks");
		num = 1018024953;
		goto IL_000e;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static string _iE()
	{
		string result = default;
		try
		{
			string text = _vC();
			FileInfo[] files = default;
			int num4 = default;
			object[] array = default;
			long num3 = default;
			int num8 = default;
			long num5 = default;
			long ticks = default;
			while (true)
			{
				IL_0006:
				int num = 1167813307;
				while (true)
				{
					uint num2;
					switch ((num2 = (uint)(num ^ 0x591B87DE)) % 17)
					{
					case 4u:
						break;
					case 0u:
						files = new DirectoryInfo(text).GetFiles("*", SearchOption.AllDirectories);
						num4 = 0;
						num = 215054366;
						continue;
					case 3u:
					{
						int num10;
						if (num4 < files.Length)
						{
							num = 1635574606;
							num10 = num;
						}
						else
						{
							num = 1074216616;
							num10 = num;
						}
						continue;
					}
					case 7u:
						array[3] = "|";
						array[4] = num3;
						num = 514318672;
						continue;
					case 11u:
						num8 = 0;
						num = (int)(num2 * 400916466) ^ -57194166;
						continue;
					case 15u:
						result = "";
						num = (int)(num2 * 104264452) ^ -958006133;
						continue;
					case 12u:
					{
						FileInfo fileInfo = files[num4];
						num8++;
						num5 += fileInfo.Length;
						ticks = fileInfo.LastWriteTimeUtc.Ticks;
						int num9;
						if (ticks <= num3)
						{
							num = 437036938;
							num9 = num;
						}
						else
						{
							num = 179257565;
							num9 = num;
						}
						continue;
					}
					case 13u:
						array[0] = num8;
						array[1] = "|";
						num = 446041618;
						continue;
					case 1u:
					{
						int num6;
						int num7;
						if (text != null)
						{
							num6 = -965490371;
							num7 = num6;
						}
						else
						{
							num6 = -193005951;
							num7 = num6;
						}
						num = num6 ^ ((int)num2 * -222200393);
						continue;
					}
					case 16u:
						array = new object[5];
						num = ((int)num2 * -516906190) ^ -1912272748;
						continue;
					case 6u:
						num3 = ticks;
						num = ((int)num2 * -1928782582) ^ 0x7FBABA94;
						continue;
					case 5u:
						array[2] = num5;
						num = ((int)num2 * -576952031) ^ -1692054811;
						continue;
					case 9u:
						num5 = 0L;
						num = 192663532;
						continue;
					case 8u:
						goto end_IL_000b;
					case 2u:
						num4++;
						num = 215054366;
						continue;
					case 14u:
						num3 = 0L;
						num = (int)(num2 * 1370128771) ^ -463716009;
						continue;
					default:
						result = string.Concat(array);
						goto end_IL_000b;
					}
					goto IL_0006;
					continue;
					end_IL_000b:
					break;
				}
				break;
			}
		}
		catch
		{
			while (true)
			{
				IL_0215:
				int num11 = 1067456530;
				while (true)
				{
					uint num2;
					switch ((num2 = (uint)(num11 ^ 0x591B87DE)) % 3)
					{
					case 0u:
						break;
					default:
						goto end_IL_021a;
					case 1u:
						goto IL_0238;
					case 2u:
						goto end_IL_021a;
					}
					goto IL_0215;
					IL_0238:
					result = "";
					num11 = (int)((num2 * 626032466) ^ 0x438D9396);
					continue;
					end_IL_021a:
					break;
				}
				break;
			}
		}
		return result;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static string _1H()
	{
		try
		{
			string location = Assembly.GetExecutingAssembly().Location;
			if (!string.IsNullOrEmpty(location))
			{
				while (true)
				{
					uint num;
					switch ((num = 1657513486u) % 3)
					{
					case 2u:
						break;
					default:
						goto end_IL_0013;
					case 1u:
						return Path.GetDirectoryName(location);
					case 0u:
						goto end_IL_0013;
					}
					continue;
					end_IL_0013:
					break;
				}
			}
		}
		catch
		{
		}
		try
		{
			return AppDomain.CurrentDomain.BaseDirectory.TrimEnd('\\');
		}
		catch
		{
		}
		return ".";
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static string _BF()
	{
		string text = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "ACLOS-VoiceReplacer");
		try
		{
			if (!Directory.Exists(text))
			{
				while (true)
				{
					IL_001d:
					int num = 226407805;
					while (true)
					{
						uint num2;
						switch ((num2 = (uint)(num ^ 0x1E0334E8)) % 3)
						{
						case 0u:
							break;
						default:
							goto end_IL_0022;
						case 2u:
							goto IL_003f;
						case 1u:
							goto end_IL_0022;
						}
						goto IL_001d;
						IL_003f:
						Directory.CreateDirectory(text);
						num = (int)(num2 * 1439865074) ^ -1727225296;
						continue;
						end_IL_0022:
						break;
					}
					break;
				}
			}
		}
		catch
		{
		}
		return text;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static string _OL()
	{
		return Path.Combine(_BF(), "sdk");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static void _dB()
	{
		try
		{
			string path = _OL();
			string[] array = default;
			string[] array2 = default;
			int num3 = default;
			while (true)
			{
				int num = 2132223064;
				while (true)
				{
					int num5;
					uint num2;
					switch ((num2 = (uint)(num ^ 0x573C2D8C)) % 7)
					{
					case 5u:
						break;
					case 6u:
						array = array2;
						num3 = 0;
						num = (int)(num2 * 627390638) ^ -413860304;
						continue;
					case 1u:
						array2[1] = "upd.js";
						num = 836865869;
						continue;
					case 0u:
						array2[0] = "dl.js";
						num = 939270204;
						continue;
					case 3u:
						array2 = new string[2];
						num = (int)(num2 * 1948190741) ^ -1026424183;
						continue;
					default:
					{
						string text = Path.Combine(path, array[num3]);
						try
						{
							if (File.Exists(text))
							{
								while (true)
								{
									IL_00b9:
									int num4 = 549523731;
									while (true)
									{
										switch ((num2 = (uint)(num4 ^ 0x573C2D8C)) % 4)
										{
										case 0u:
											break;
										default:
											goto end_IL_00be;
										case 3u:
											_KD(text, false);
											num4 = ((int)num2 * -271263013) ^ -1965920672;
											continue;
										case 1u:
											File.Delete(text);
											num4 = ((int)num2 * -1171621106) ^ 0x61C59348;
											continue;
										case 2u:
											goto end_IL_00be;
										}
										goto IL_00b9;
										continue;
										end_IL_00be:
										break;
									}
									break;
								}
							}
						}
						catch
						{
						}
						num3++;
						goto IL_0117;
					}
					case 2u:
						goto IL_013a;
						IL_0117:
						num5 = 1207824014;
						goto IL_011c;
						IL_011c:
						switch ((num2 = (uint)(num5 ^ 0x573C2D8C)) % 3)
						{
						case 0u:
							break;
						default:
							return;
						case 1u:
							goto IL_013a;
						case 2u:
							return;
						}
						goto IL_0117;
						IL_013a:
						if (num3 < array.Length)
						{
							goto default;
						}
						num5 = 393407779;
						goto IL_011c;
					}
					break;
				}
			}
		}
		catch
		{
		}
	}

	private static void _XF(string P_0, string P_1)
	{
		try
		{
			if (!Directory.Exists(P_0))
			{
				goto IL_0008;
			}
			goto IL_004c;
			IL_0008:
			int num = 2104684898;
			goto IL_000d;
			IL_000d:
			int num3 = default;
			string[] files = default;
			int num6 = default;
			string[] directories = default;
			while (true)
			{
				int num5;
				uint num2;
				switch ((num2 = (uint)(num ^ 0x4369B747)) % 6)
				{
				case 2u:
					break;
				case 1u:
					return;
				case 3u:
					goto IL_004c;
				case 0u:
					num3 = 0;
					num = (int)(num2 * 779125669) ^ -1932209771;
					continue;
				default:
				{
					string text = files[num3];
					try
					{
						string text2 = Path.Combine(P_1, Path.GetFileName(text));
						if (!File.Exists(text2))
						{
							while (true)
							{
								IL_00a3:
								int num4 = 1367855208;
								while (true)
								{
									switch ((num2 = (uint)(num4 ^ 0x4369B747)) % 3)
									{
									case 2u:
										break;
									default:
										goto end_IL_00a8;
									case 1u:
										goto IL_00c6;
									case 0u:
										goto end_IL_00a8;
									}
									goto IL_00a3;
									IL_00c6:
									File.SetAttributes(text, FileAttributes.Normal);
									File.Copy(text, text2, overwrite: true);
									num4 = ((int)num2 * -466075351) ^ -1412998967;
									continue;
									end_IL_00a8:
									break;
								}
								break;
							}
						}
					}
					catch
					{
					}
					num3++;
					goto IL_00f4;
				}
				case 4u:
					goto IL_0175;
					IL_00f4:
					num5 = 191781405;
					goto IL_00f9;
					IL_00f9:
					while (true)
					{
						switch ((num2 = (uint)(num5 ^ 0x4369B747)) % 9)
						{
						case 5u:
							break;
						default:
							return;
						case 1u:
							goto IL_0133;
						case 8u:
							num6++;
							num5 = ((int)num2 * -1329619914) ^ 0x48500AA4;
							continue;
						case 6u:
							num6 = 0;
							num5 = (int)((num2 * 1491325036) ^ 0x470A74C9);
							continue;
						case 7u:
							goto IL_0175;
						case 0u:
							num5 = (int)((num2 * 654113319) ^ 0x1508FEF8);
							continue;
						case 3u:
							directories = Directory.GetDirectories(P_0);
							num5 = ((int)num2 * -840434216) ^ -116400475;
							continue;
						case 4u:
						{
							string text3 = directories[num6];
							_XF(text3, Path.Combine(P_1, Path.GetFileName(text3)));
							num5 = 1355904894;
							continue;
						}
						case 2u:
							return;
						}
						break;
						IL_0133:
						int num7;
						if (num6 >= directories.Length)
						{
							num5 = 1160571891;
							num7 = num5;
						}
						else
						{
							num5 = 2146672467;
							num7 = num5;
						}
					}
					goto IL_00f4;
					IL_0175:
					if (num3 < files.Length)
					{
						goto default;
					}
					num5 = 1003589461;
					goto IL_00f9;
				}
				break;
			}
			goto IL_0008;
			IL_004c:
			Directory.CreateDirectory(P_1);
			files = Directory.GetFiles(P_0);
			num = 210936989;
			goto IL_000d;
		}
		catch
		{
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static string _Qj()
	{
		string text = Path.Combine(_xD(), "备份(别删,还原要用)");
		string text2 = Path.Combine(_1H(), "备份(别删,还原要用)");
		try
		{
			if (!Directory.Exists(text) && Directory.Exists(text2))
			{
				try
				{
					Directory.Move(text2, text);
				}
				catch
				{
					_XF(text2, text);
					try
					{
						if (Directory.Exists(text2))
						{
							while (true)
							{
								IL_004f:
								int num = 1163613182;
								while (true)
								{
									uint num2;
									switch ((num2 = (uint)(num ^ 0x79F60815)) % 3)
									{
									case 0u:
										break;
									default:
										goto end_IL_0054;
									case 1u:
										goto IL_0071;
									case 2u:
										goto end_IL_0054;
									}
									goto IL_004f;
									IL_0071:
									Directory.Delete(text2, recursive: true);
									num = (int)(num2 * 1172829898) ^ -1205286498;
									continue;
									end_IL_0054:
									break;
								}
								break;
							}
						}
					}
					catch
					{
					}
				}
			}
		}
		catch
		{
		}
		try
		{
			if (!Directory.Exists(text))
			{
				while (true)
				{
					IL_009b:
					int num3 = 869832855;
					while (true)
					{
						uint num2;
						switch ((num2 = (uint)(num3 ^ 0x79F60815)) % 3)
						{
						case 0u:
							break;
						default:
							goto end_IL_00a0;
						case 1u:
							goto IL_00bd;
						case 2u:
							goto end_IL_00a0;
						}
						goto IL_009b;
						IL_00bd:
						Directory.CreateDirectory(text);
						num3 = (int)((num2 * 996037291) ^ 0x5C325444);
						continue;
						end_IL_00a0:
						break;
					}
					break;
				}
			}
		}
		catch
		{
		}
		try
		{
			FileAttributes attributes = File.GetAttributes(text);
			if ((attributes & FileAttributes.Hidden) == 0)
			{
				while (true)
				{
					IL_00e4:
					int num4 = 2076705548;
					while (true)
					{
						uint num2;
						switch ((num2 = (uint)(num4 ^ 0x79F60815)) % 3)
						{
						case 0u:
							break;
						default:
							goto end_IL_00e9;
						case 1u:
							goto IL_0106;
						case 2u:
							goto end_IL_00e9;
						}
						goto IL_00e4;
						IL_0106:
						File.SetAttributes(text, attributes | FileAttributes.Hidden);
						num4 = (int)(num2 * 443605576) ^ -747764608;
						continue;
						end_IL_00e9:
						break;
					}
					break;
				}
			}
		}
		catch
		{
		}
		try
		{
			_xA(text);
		}
		catch
		{
		}
		return text;
	}

	public static string _Qk(string P_0)
	{
		string text = Path.Combine(_Qj(), P_0);
		try
		{
			if (!Directory.Exists(text))
			{
				while (true)
				{
					IL_0014:
					int num = -828460951;
					while (true)
					{
						uint num2;
						switch ((num2 = (uint)(num ^ -572969563)) % 3)
						{
						case 0u:
							break;
						default:
							goto end_IL_0019;
						case 1u:
							goto IL_0036;
						case 2u:
							goto end_IL_0019;
						}
						goto IL_0014;
						IL_0036:
						Directory.CreateDirectory(text);
						num = ((int)num2 * -2128817863) ^ 0x41EBD0A3;
						continue;
						end_IL_0019:
						break;
					}
					break;
				}
			}
		}
		catch
		{
		}
		return text;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static string _nM()
	{
		string[] array = new string[30];
		while (true)
		{
			int num = 617586959;
			while (true)
			{
				uint num2;
				switch ((num2 = (uint)(num ^ 0x44C30D0C)) % 22)
				{
				case 0u:
					break;
				case 6u:
					array[12] = Environment.NewLine;
					num = (int)((num2 * 59388057) ^ 0x7A5DA7B5);
					continue;
				case 12u:
					array[4] = Environment.NewLine;
					num = (int)((num2 * 95337221) ^ 0x49397309);
					continue;
				case 14u:
					array[17] = "  语音包原版\\   最早那份官方中文语音包 (zh_CN_Audio-WindowsClient.pak, 约 340 MB)";
					array[18] = Environment.NewLine;
					num = 1832475465;
					continue;
				case 1u:
					array[27] = Environment.NewLine;
					num = ((int)num2 * -302541904) ^ 0x28FCAE7F;
					continue;
				case 11u:
					array[9] = Environment.NewLine;
					num = (int)((num2 * 882076884) ^ 0x237F5658);
					continue;
				case 19u:
					array[26] = Environment.NewLine;
					num = (int)(num2 * 2013550053) ^ -122727628;
					continue;
				case 18u:
					array[24] = Environment.NewLine;
					array[25] = "  旧分块表\\     老版本留下的游戏数据库分块表 (现在用不到了, 可删)";
					num = 2010921855;
					continue;
				case 13u:
					array[1] = Environment.NewLine;
					array[2] = Environment.NewLine;
					num = (int)((num2 * 689305009) ^ 0x59C045F3);
					continue;
				case 9u:
					array[13] = "  官方文字包\\   从 Paks 挪出来的官方 *Text-WindowsClient* (改界面文字时得先把它们挪走)";
					num = 328950168;
					continue;
				case 8u:
					array[3] = "Voice (无畏契约 国服 语音/文字 切换) 在修改你游戏或登录器上的文件之前,";
					num = 297857108;
					continue;
				case 3u:
					array[8] = "★ 删掉这个文件夹 = 还原功能失效 (只能重装登录器 / 让启动器重新下载游戏文件)。";
					num = 456810713;
					continue;
				case 4u:
					array[23] = "  下载引擎\\     登录器自带补丁引擎的原版 (只在换过引擎时才有)";
					num = 1713458646;
					continue;
				case 10u:
					array[7] = Environment.NewLine;
					num = ((int)num2 * -101136295) ^ -855380757;
					continue;
				case 7u:
					array[0] = "这个文件夹里是备份 —— 别删!";
					num = 1994686335;
					continue;
				case 16u:
					array[14] = Environment.NewLine;
					array[15] = "  文字包原版\\   被替换过的槽位文件的原版";
					array[16] = Environment.NewLine;
					num = 1501339124;
					continue;
				case 21u:
					array[19] = "  启动器原版\\   app.asar.bak —— 登录器界面的官方原版 (改语言标记前留的)";
					num = 917795216;
					continue;
				case 5u:
					array[5] = "会把原版文件存到这里, 用来支撑界面上的【一键还原】。";
					array[6] = Environment.NewLine;
					num = 712920778;
					continue;
				case 17u:
					array[22] = Environment.NewLine;
					num = ((int)num2 * -141019630) ^ -833631616;
					continue;
				case 20u:
					array[10] = Environment.NewLine;
					array[11] = "里面各是什么:";
					num = 1347176872;
					continue;
				case 2u:
					array[20] = Environment.NewLine;
					array[21] = "  桌面图标\\     被工具删掉的官方桌面图标 (还原图标要用), 记录在同目录的 图标记录.txt";
					num = 249680161;
					continue;
				default:
					array[28] = "文件由工具自己维护, 不用手动改。";
					array[29] = Environment.NewLine;
					return string.Concat(array);
				}
				break;
			}
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static void _xA(string P_0)
	{
		if (P_0 == null)
		{
			return;
		}
		try
		{
			string text = Path.Combine(P_0, "这个文件夹里是备份.txt");
			string text2 = default;
			while (true)
			{
				int num = 948284886;
				while (true)
				{
					uint num2;
					switch ((num2 = (uint)(num ^ 0x3045A4FB)) % 6)
					{
					case 2u:
						break;
					default:
						return;
					case 1u:
						File.WriteAllText(text, text2, new UTF8Encoding(encoderShouldEmitUTF8Identifier: false));
						num = 1246244380;
						continue;
					case 4u:
					{
						int num5;
						int num6;
						if (new FileInfo(text).Length != Encoding.UTF8.GetByteCount(text2))
						{
							num5 = 914027980;
							num6 = num5;
						}
						else
						{
							num5 = 267060532;
							num6 = num5;
						}
						num = num5 ^ (int)(num2 * 77386756);
						continue;
					}
					case 0u:
					{
						int num3;
						int num4;
						if (!File.Exists(text))
						{
							num3 = -1650361024;
							num4 = num3;
						}
						else
						{
							num3 = -1826750571;
							num4 = num3;
						}
						num = num3 ^ (int)(num2 * 777923914);
						continue;
					}
					case 5u:
						text2 = _nM();
						num = ((int)num2 * -669059927) ^ -1543985756;
						continue;
					case 3u:
						return;
					}
					break;
				}
			}
		}
		catch
		{
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static bool _Im(string P_0)
	{
		if (P_0 == null)
		{
			return false;
		}
		try
		{
			string value = Path.Combine(_1H(), "备份(别删,还原要用)");
			bool result = default;
			string directoryName = default;
			string fileName = default;
			string value2 = default;
			while (true)
			{
				IL_0018:
				int num = -1608628039;
				while (true)
				{
					uint num2;
					switch ((num2 = (uint)(num ^ -648681684)) % 12)
					{
					case 9u:
						break;
					default:
						goto end_IL_001d;
					case 8u:
						result = true;
						num = -1563625757;
						continue;
					case 6u:
					{
						directoryName = Path.GetDirectoryName(P_0);
						int num5;
						if (directoryName != null)
						{
							num = -1340619918;
							num5 = num;
						}
						else
						{
							num = -1599556200;
							num5 = num;
						}
						continue;
					}
					case 4u:
						result = true;
						num = -1548065961;
						continue;
					case 3u:
					{
						int num6;
						if (!fileName.Equals("shortcut_backup", StringComparison.OrdinalIgnoreCase))
						{
							num = -1599556200;
							num6 = num;
						}
						else
						{
							num = -248899844;
							num6 = num;
						}
						continue;
					}
					case 2u:
					{
						int num8;
						if (!fileName.Equals("备份(别删,还原要用)", StringComparison.OrdinalIgnoreCase))
						{
							num = -908331725;
							num8 = num;
						}
						else
						{
							num = -248899844;
							num8 = num;
						}
						continue;
					}
					case 5u:
					{
						int num9;
						int num10;
						if (P_0.StartsWith(value2, StringComparison.OrdinalIgnoreCase))
						{
							num9 = -1722618021;
							num10 = num9;
						}
						else
						{
							num9 = -49937415;
							num10 = num9;
						}
						num = num9 ^ ((int)num2 * -1929778625);
						continue;
					}
					case 1u:
					{
						value2 = Path.Combine(_xD(), "备份(别删,还原要用)");
						int num7;
						if (P_0.StartsWith(value, StringComparison.OrdinalIgnoreCase))
						{
							num = -1997084108;
							num7 = num;
						}
						else
						{
							num = -1753751555;
							num7 = num;
						}
						continue;
					}
					case 10u:
					{
						fileName = Path.GetFileName(directoryName);
						int num3;
						int num4;
						if (fileName != null)
						{
							num3 = -1708189966;
							num4 = num3;
						}
						else
						{
							num3 = -1984791904;
							num4 = num3;
						}
						num = num3 ^ ((int)num2 * -1963100380);
						continue;
					}
					case 0u:
						goto end_IL_001d;
					case 7u:
					case 11u:
						return result;
					}
					goto IL_0018;
					continue;
					end_IL_001d:
					break;
				}
				break;
			}
		}
		catch
		{
		}
		return false;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static string _hh()
	{
		return Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "ACLOS-VoiceReplacer");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static string _ol()
	{
		return Path.Combine(_hh(), "orig", "textpaks");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static string _tg()
	{
		return Path.Combine(_hh(), "orig");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static string _XC()
	{
		return Path.Combine(_hh(), "orig-audio");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static string _QG()
	{
		return Path.Combine(_hh(), "origchunks");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static string _6i()
	{
		return Path.Combine(_1H(), "shortcut_backup");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static string _nm()
	{
		return Path.Combine(_1H(), "shortcut_backup.txt");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static string _dM()
	{
		return Path.Combine(_1H(), "engine_backup");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static string _eM(string P_0)
	{
		return Path.Combine(_Qk("启动器原版"), "app.asar.bak");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static string _vj(string P_0)
	{
		string result = default;
		try
		{
			string text = Path.Combine(_Qj(), "启动器原版", "app.asar.bak");
			string text2 = default;
			while (true)
			{
				IL_001b:
				int num = -874952187;
				while (true)
				{
					uint num2;
					switch ((num2 = (uint)(num ^ -1831503399)) % 8)
					{
					case 5u:
						break;
					default:
						goto end_IL_0020;
					case 3u:
						text2 = Path.Combine(Path.Combine(_1H(), "备份(别删,还原要用)"), "启动器原版", "app.asar.bak");
						num = -1894633241;
						continue;
					case 6u:
					{
						int num5;
						int num6;
						if (File.Exists(text2))
						{
							num5 = -1912353361;
							num6 = num5;
						}
						else
						{
							num5 = -632576784;
							num6 = num5;
						}
						num = num5 ^ ((int)num2 * -2123994563);
						continue;
					}
					case 4u:
					{
						int num3;
						int num4;
						if (File.Exists(text))
						{
							num3 = 2057597436;
							num4 = num3;
						}
						else
						{
							num3 = 72076766;
							num4 = num3;
						}
						num = num3 ^ (int)(num2 * 1372936539);
						continue;
					}
					case 1u:
						result = text;
						num = ((int)num2 * -202218994) ^ 0x4DE7855D;
						continue;
					case 0u:
						result = text2;
						goto IL_0182;
					case 7u:
						goto end_IL_0020;
					case 2u:
						goto IL_0182;
					}
					goto IL_001b;
					continue;
					end_IL_0020:
					break;
				}
				break;
			}
		}
		catch
		{
		}
		try
		{
			if (P_0 != null)
			{
				while (true)
				{
					IL_0117:
					int num7 = -1247657468;
					while (true)
					{
						uint num2;
						switch ((num2 = (uint)(num7 ^ -1831503399)) % 4)
						{
						case 3u:
							break;
						default:
							goto end_IL_011c;
						case 1u:
						{
							int num8;
							if (File.Exists(P_0 + ".bak"))
							{
								num7 = -131452683;
								num8 = num7;
							}
							else
							{
								num7 = -961443381;
								num8 = num7;
							}
							continue;
						}
						case 0u:
							result = P_0 + ".bak";
							goto IL_0182;
						case 2u:
							goto end_IL_011c;
						}
						goto IL_0117;
						continue;
						end_IL_011c:
						break;
					}
					break;
				}
			}
		}
		catch
		{
		}
		return null;
		IL_0182:
		return result;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static string _lK(string P_0)
	{
		string result = default;
		try
		{
			if (P_0 != null)
			{
				while (true)
				{
					IL_0003:
					int num = -1721475463;
					while (true)
					{
						uint num2;
						int num3;
						switch ((num2 = (uint)(num ^ -321520614)) % 4)
						{
						case 2u:
							break;
						default:
							goto end_IL_0008;
						case 3u:
						{
							int num4;
							if (!File.Exists(P_0))
							{
								num3 = 1372798129;
								num4 = num3;
							}
							else
							{
								num3 = 287443560;
								num4 = num3;
							}
							goto IL_0040;
						}
						case 0u:
							result = P_0;
							goto IL_036f;
						case 1u:
							goto end_IL_0008;
						}
						goto IL_0003;
						IL_0040:
						num = num3 ^ (int)(num2 * 1325530990);
						continue;
						end_IL_0008:
						break;
					}
					break;
				}
			}
		}
		catch
		{
		}
		try
		{
			if (P_0 == null)
			{
				goto IL_006f;
			}
			goto IL_00f2;
			IL_006f:
			int num5 = -221480728;
			goto IL_0074;
			IL_0074:
			string[] array = default;
			int num7 = default;
			string[] files = default;
			string[] array2 = default;
			int num8 = default;
			int num6 = default;
			string fileNameWithoutExtension = default;
			while (true)
			{
				uint num2;
				switch ((num2 = (uint)(num5 ^ -321520614)) % 26)
				{
				case 8u:
					break;
				default:
					goto end_IL_0069;
				case 2u:
					goto IL_00f2;
				case 0u:
					array = new string[3];
					num5 = (int)((num2 * 2048170349) ^ 0x4F9C9ADE);
					continue;
				case 14u:
					result = null;
					num5 = ((int)num2 * -73702189) ^ 0x3A5C0B38;
					continue;
				case 12u:
					num7++;
					num5 = -1590337677;
					continue;
				case 7u:
					goto IL_015a;
				case 6u:
					files = Directory.GetFiles(array2[num7], "*.lnk");
					num5 = -1973327337;
					continue;
				case 25u:
					num8 = 0;
					num5 = (int)((num2 * 49448594) ^ 0x7B6BC106);
					continue;
				case 20u:
					array[2] = _6i();
					array2 = array;
					num5 = (int)((num2 * 1219856137) ^ 0x4971FC4A);
					continue;
				case 15u:
					goto IL_01c4;
				case 9u:
					goto IL_01df;
				case 19u:
					goto IL_0212;
				case 11u:
					num8++;
					num5 = -729715828;
					continue;
				case 3u:
					num6 = 0;
					num5 = ((int)num2 * -968736313) ^ -597841954;
					continue;
				case 5u:
					result = files[num8];
					num5 = (int)((num2 * 59283124) ^ 0x6BCDE69);
					continue;
				case 18u:
					array[0] = Path.Combine(_Qj(), "桌面图标");
					num5 = -1385045366;
					continue;
				case 24u:
					num7 = 0;
					num5 = ((int)num2 * -40531744) ^ -644856077;
					continue;
				case 22u:
					array[1] = Path.Combine(Path.Combine(_1H(), "备份(别删,还原要用)"), "桌面图标");
					num5 = -1686829186;
					continue;
				case 17u:
					num6++;
					num5 = -1322913655;
					continue;
				case 1u:
					goto IL_0301;
				case 13u:
					num5 = (int)((num2 * 1642449276) ^ 0x3B2F2B8D);
					continue;
				case 10u:
					goto IL_0332;
				case 16u:
					result = files[num6];
					goto IL_036f;
				case 23u:
					goto end_IL_0069;
				case 4u:
				case 21u:
					goto IL_036f;
				}
				break;
				IL_0332:
				int num9;
				if (num8 >= files.Length)
				{
					num5 = -1310935978;
					num9 = num5;
				}
				else
				{
					num5 = -654800503;
					num9 = num5;
				}
				continue;
				IL_0212:
				int num10;
				if (!Path.GetFileNameWithoutExtension(files[num6]).Equals(fileNameWithoutExtension, StringComparison.OrdinalIgnoreCase))
				{
					num5 = -111571951;
					num10 = num5;
				}
				else
				{
					num5 = -1287601588;
					num10 = num5;
				}
				continue;
				IL_01c4:
				int num11;
				if (num6 < files.Length)
				{
					num5 = -340289035;
					num11 = num5;
				}
				else
				{
					num5 = -811009529;
					num11 = num5;
				}
				continue;
				IL_0301:
				int num12;
				if (!Directory.Exists(array2[num7]))
				{
					num5 = -1310935978;
					num12 = num5;
				}
				else
				{
					num5 = -1476249452;
					num12 = num5;
				}
				continue;
				IL_015a:
				int num13;
				if (num7 >= array2.Length)
				{
					num5 = -46055335;
					num13 = num5;
				}
				else
				{
					num5 = -779153073;
					num13 = num5;
				}
				continue;
				IL_01df:
				int num14;
				if (Path.GetFileNameWithoutExtension(files[num8]).StartsWith(fileNameWithoutExtension + "_", StringComparison.OrdinalIgnoreCase))
				{
					num5 = -1286180947;
					num14 = num5;
				}
				else
				{
					num5 = -488883571;
					num14 = num5;
				}
			}
			goto IL_006f;
			IL_00f2:
			fileNameWithoutExtension = Path.GetFileNameWithoutExtension(P_0);
			num5 = -333117340;
			goto IL_0074;
			end_IL_0069:;
		}
		catch
		{
		}
		return null;
		IL_036f:
		return result;
	}

	public static int _R(string P_0, out string P_1)
	{
		return _Lb(_hh(), _1H(), P_0, out P_1);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static int _Lb(string P_0, string P_1, string P_2, out string P_3)
	{
		int num = 0;
		List<string> list = default;
		List<string> list2 = default;
		string text = default;
		string text4 = default;
		while (true)
		{
			int num2 = 707226250;
			while (true)
			{
				uint num3;
				switch ((num3 = (uint)(num2 ^ 0x58B0B4D)) % 8)
				{
				case 3u:
					break;
				case 6u:
					num += _ql(Path.Combine(P_0, "origchunks"), _Qk("旧分块表"), "旧分块表", list, list2, true);
					num += _ql(Path.Combine(P_1, "shortcut_backup"), _Qk("桌面图标"), "桌面图标", list, list2, true);
					num2 = 38377208;
					continue;
				case 2u:
					num += _ql(Path.Combine(P_0, "orig", "textpaks"), _Qk("官方文字包"), "官方文字包", list, list2, true);
					num2 = 1828047297;
					continue;
				case 0u:
					list2 = new List<string>();
					num2 = ((int)num3 * -49927517) ^ -2011537705;
					continue;
				case 4u:
					num += _ql(Path.Combine(P_0, "orig"), _Qk("文字包原版"), "文字包原版", list, list2, true);
					num += _ql(Path.Combine(P_0, "orig-audio"), _Qk("语音包原版"), "语音包原版", list, list2, true);
					num2 = 1352442155;
					continue;
				case 5u:
					text = Path.Combine(P_1, "shortcut_backup.txt");
					num2 = 1798844748;
					continue;
				case 7u:
					list = new List<string>();
					num2 = (int)(num3 * 1166843580) ^ -2098499063;
					continue;
				default:
				{
					if (File.Exists(text))
					{
						try
						{
							string text2 = Path.Combine(_Qk("桌面图标"), "图标记录.txt");
							if (!File.Exists(text2))
							{
								goto IL_01c3;
							}
							goto IL_0234;
							IL_01c3:
							int num4 = 528107823;
							goto IL_01c8;
							IL_01c8:
							while (true)
							{
								switch ((num3 = (uint)(num4 ^ 0x58B0B4D)) % 6)
								{
								case 0u:
									break;
								default:
									goto end_IL_019e;
								case 2u:
									File.Copy(text, text2, overwrite: true);
									num4 = ((int)num3 * -146137821) ^ -943194938;
									continue;
								case 3u:
									num++;
									num4 = (int)(num3 * 565815156) ^ -442700455;
									continue;
								case 1u:
									list.Add("图标记录");
									num4 = 1316045598;
									continue;
								case 5u:
									goto IL_0234;
								case 4u:
									goto end_IL_019e;
								}
								break;
							}
							goto IL_01c3;
							IL_0234:
							File.Delete(text);
							num4 = 1211703760;
							goto IL_01c8;
							end_IL_019e:;
						}
						catch
						{
							list2.Add("图标记录");
						}
					}
					num += _ql(Path.Combine(P_1, "engine_backup"), _Qk("下载引擎"), "下载引擎", list, list2, true);
					if (P_2 != null)
					{
						string text3 = P_2 + ".bak";
						try
						{
							if (File.Exists(text3))
							{
								while (true)
								{
									IL_02a4:
									int num5 = 1288754963;
									while (true)
									{
										switch ((num3 = (uint)(num5 ^ 0x58B0B4D)) % 16)
										{
										case 5u:
											break;
										default:
											goto end_IL_02a9;
										case 14u:
										{
											text4 = _eM(P_2);
											int num9;
											int num10;
											if (!File.Exists(text4))
											{
												num9 = -874628499;
												num10 = num9;
											}
											else
											{
												num9 = -1937816766;
												num10 = num9;
											}
											num5 = num9 ^ (int)(num3 * 322032548);
											continue;
										}
										case 2u:
											_KD(text3, false);
											num5 = ((int)num3 * -1873113616) ^ -144883036;
											continue;
										case 11u:
											File.Copy(text3, text4, overwrite: true);
											num5 = 525991868;
											continue;
										case 10u:
											num5 = (int)(num3 * 117692126) ^ -745950219;
											continue;
										case 12u:
											list2.Add("登录器原版 app.asar.bak (新位置已有一个大小不同的文件, 老备份保留没删: " + text4 + ")");
											num5 = 25741017;
											continue;
										case 13u:
											list2.Add("登录器原版 app.asar.bak (登录器在跑, 下次搬)");
											num5 = 1219557074;
											continue;
										case 0u:
											list.Add("登录器原版 app.asar.bak");
											num5 = 1647752395;
											continue;
										case 15u:
											num5 = ((int)num3 * -518856305) ^ 0x7311AC08;
											continue;
										case 7u:
										{
											int num8;
											if (new FileInfo(text4).Length != new FileInfo(text3).Length)
											{
												num5 = 44718769;
												num8 = num5;
											}
											else
											{
												num5 = 169009711;
												num8 = num5;
											}
											continue;
										}
										case 8u:
										{
											int num6;
											int num7;
											if (_IM())
											{
												num6 = -822916912;
												num7 = num6;
											}
											else
											{
												num6 = -732495450;
												num7 = num6;
											}
											num5 = num6 ^ ((int)num3 * -1699234402);
											continue;
										}
										case 1u:
											_KD(text4, false);
											_KD(text3, false);
											num5 = (int)((num3 * 199069991) ^ 0x5609C329);
											continue;
										case 9u:
											File.Delete(text3);
											list.Add("登录器原版 app.asar.bak (新位置已有同样大小的, 删掉老的)");
											num5 = 1597034631;
											continue;
										case 6u:
											num++;
											num5 = (int)((num3 * 239427468) ^ 0x197DB191);
											continue;
										case 3u:
											File.Delete(text3);
											num5 = ((int)num3 * -1020574784) ^ -758460467;
											continue;
										case 4u:
											goto end_IL_02a9;
										}
										goto IL_02a4;
										continue;
										end_IL_02a9:
										break;
									}
									break;
								}
							}
						}
						catch
						{
							list2.Add("登录器原版 app.asar.bak");
						}
					}
					StringBuilder stringBuilder = new StringBuilder();
					stringBuilder.Append((list.Count == 0) ? "备份已经集中好了, 没有要搬的。" : ("已搬进备份文件夹: " + string.Join(", ", list.ToArray())));
					while (true)
					{
						int num11 = 1641971730;
						while (true)
						{
							switch ((num3 = (uint)(num11 ^ 0x58B0B4D)) % 4)
							{
							case 0u:
								break;
							case 3u:
							{
								stringBuilder.Append("\r\n备份文件夹: " + _Qj());
								int num12;
								if (list2.Count <= 0)
								{
									num11 = 1283521011;
									num12 = num11;
								}
								else
								{
									num11 = 322915388;
									num12 = num11;
								}
								continue;
							}
							case 1u:
								stringBuilder.Append("\r\n没搬成 (读取会自动回老位置找, 不影响还原): " + string.Join(", ", list2.ToArray()));
								num11 = 1283521011;
								continue;
							default:
								P_3 = stringBuilder.ToString();
								return num;
							}
							break;
						}
					}
				}
				}
				break;
			}
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static int _ql(string P_0, string P_1, string P_2, List<string> P_3, List<string> P_4, bool P_5)
	{
		int num = 0;
		try
		{
			if (!Directory.Exists(P_0))
			{
				goto IL_000a;
			}
			goto IL_004a;
			IL_000a:
			int num2 = 1242669767;
			goto IL_000f;
			IL_000f:
			string[] files = default;
			int num4 = default;
			int num10;
			uint num3;
			switch ((num3 = (uint)(num2 ^ 0x11EEE43D)) % 5)
			{
			case 3u:
				break;
			case 4u:
				goto IL_004a;
			case 1u:
				return 0;
			default:
			{
				string fileName = Path.GetFileName(files[num4]);
				try
				{
					string text = Path.Combine(P_1, fileName);
					while (true)
					{
						IL_0084:
						int num5 = 2143886524;
						while (true)
						{
							switch ((num3 = (uint)(num5 ^ 0x11EEE43D)) % 11)
							{
							case 5u:
								break;
							default:
								goto end_IL_0089;
							case 3u:
							{
								int num7;
								int num8;
								if (File.Exists(text))
								{
									num7 = -198974226;
									num8 = num7;
								}
								else
								{
									num7 = -622077609;
									num8 = num7;
								}
								num5 = num7 ^ ((int)num3 * -1951512642);
								continue;
							}
							case 10u:
								_KD(files[num4], false);
								File.Copy(files[num4], text, overwrite: true);
								num5 = ((int)num3 * -1610352958) ^ 0x26437CF8;
								continue;
							case 7u:
								num++;
								num5 = (int)(num3 * 468891864) ^ -1647926445;
								continue;
							case 2u:
								P_4.Add(P_2 + " " + fileName);
								num5 = 144399707;
								continue;
							case 4u:
								_KD(text, false);
								num5 = ((int)num3 * -1658647160) ^ 0x4B54C8F;
								continue;
							case 6u:
								_KD(files[num4], false);
								num5 = ((int)num3 * -731817222) ^ -733100613;
								continue;
							case 8u:
								File.Delete(files[num4]);
								num5 = (int)((num3 * 1111677814) ^ 0x1D0741F);
								continue;
							case 1u:
							{
								int num6;
								if (!File.Exists(text))
								{
									num5 = 1956662069;
									num6 = num5;
								}
								else
								{
									num5 = 1706936920;
									num6 = num5;
								}
								continue;
							}
							case 0u:
								num5 = ((int)num3 * -1396169299) ^ 0x3962EF3D;
								continue;
							case 9u:
								goto end_IL_0089;
							}
							goto IL_0084;
							continue;
							end_IL_0089:
							break;
						}
						break;
					}
				}
				catch
				{
					while (true)
					{
						IL_01d4:
						int num9 = 1591369775;
						while (true)
						{
							switch ((num3 = (uint)(num9 ^ 0x11EEE43D)) % 3)
							{
							case 0u:
								break;
							default:
								goto end_IL_01d9;
							case 2u:
								goto IL_01f7;
							case 1u:
								goto end_IL_01d9;
							}
							goto IL_01d4;
							IL_01f7:
							P_4.Add(P_2 + " " + fileName);
							num9 = 1320190668;
							continue;
							end_IL_01d9:
							break;
						}
						break;
					}
				}
				num4++;
				goto IL_021a;
			}
			case 0u:
				goto IL_0245;
				IL_021a:
				num10 = 604389796;
				goto IL_021f;
				IL_021f:
				while (true)
				{
					switch ((num3 = (uint)(num10 ^ 0x11EEE43D)) % 5)
					{
					case 0u:
						break;
					case 3u:
						goto IL_0245;
					case 4u:
					{
						int num12;
						int num13;
						if (num <= 0)
						{
							num12 = -1674780112;
							num13 = num12;
						}
						else
						{
							num12 = -140622201;
							num13 = num12;
						}
						num10 = num12 ^ ((int)num3 * -893741053);
						continue;
					}
					case 1u:
						P_3.Add(P_2 + " " + num + " 个");
						num10 = 1177185947;
						continue;
					default:
						if (P_5)
						{
							try
							{
								if (Directory.GetFiles(P_0).Length == 0)
								{
									while (true)
									{
										IL_02c7:
										int num11 = 1966729259;
										while (true)
										{
											switch ((num3 = (uint)(num11 ^ 0x11EEE43D)) % 3)
											{
											case 0u:
												break;
											default:
												goto end_IL_02cc;
											case 1u:
												goto IL_02ea;
											case 2u:
												goto end_IL_02cc;
											}
											goto IL_02c7;
											IL_02ea:
											Directory.Delete(P_0);
											num11 = ((int)num3 * -1051365116) ^ 0x649972F0;
											continue;
											end_IL_02cc:
											break;
										}
										break;
									}
								}
							}
							catch
							{
							}
						}
						goto end_IL_0002;
					}
					break;
				}
				goto IL_021a;
				IL_0245:
				if (num4 < files.Length)
				{
					goto default;
				}
				num10 = 1919997956;
				goto IL_021f;
			}
			goto IL_000a;
			IL_004a:
			files = Directory.GetFiles(P_0);
			num4 = 0;
			num2 = 568189665;
			goto IL_000f;
			end_IL_0002:;
		}
		catch
		{
		}
		return num;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static void _ij()
	{
		if (!Directory.Exists(_ol()))
		{
			goto IL_000c;
		}
		goto IL_0042;
		IL_000c:
		int num = 1673814596;
		goto IL_0011;
		IL_0011:
		uint num2;
		List<string> list2 = default;
		switch ((num2 = (uint)(num ^ 0x1193A131)) % 4)
		{
		case 0u:
			break;
		case 1u:
			return;
		case 2u:
			goto IL_0042;
		default:
		{
			List<string> list = new List<string>();
			_ql(_ol(), _Qk("官方文字包"), "官方文字包", list2, list, false);
			return;
		}
		}
		goto IL_000c;
		IL_0042:
		list2 = new List<string>();
		num = 2060731126;
		goto IL_0011;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static string _Gb()
	{
		string result = default;
		try
		{
			string text = _Qj();
			if (!Directory.Exists(text))
			{
				goto IL_000e;
			}
			goto IL_005d;
			IL_000e:
			int num = -2079934048;
			goto IL_0013;
			IL_0013:
			long num4 = default;
			string[] files = default;
			object[] array = default;
			while (true)
			{
				uint num2;
				switch ((num2 = (uint)(num ^ -596852957)) % 5)
				{
				case 0u:
					break;
				case 1u:
					result = "还没有 (" + text + ")";
					goto end_IL_0000;
				case 2u:
					goto IL_005d;
				case 3u:
					num4 = 0L;
					num = (int)(num2 * 773985778) ^ -202719382;
					continue;
				default:
				{
					int num3 = 0;
					while (true)
					{
						IL_0154:
						if (num3 < files.Length)
						{
							try
							{
								num4 += new FileInfo(files[num3]).Length;
							}
							catch
							{
							}
							num3++;
							goto IL_00a7;
						}
						int num5 = -2140831539;
						goto IL_00ac;
						IL_00ac:
						while (true)
						{
							switch ((num2 = (uint)(num5 ^ -596852957)) % 8)
							{
							case 0u:
								break;
							default:
								goto end_IL_0154;
							case 1u:
								array[2] = files.Length;
								array[3] = " 项, ";
								num5 = -1238718818;
								continue;
							case 4u:
								array[0] = text;
								num5 = ((int)num2 * -1265798847) ^ 0x5E06BEB8;
								continue;
							case 7u:
								array[1] = "  (";
								num5 = -350398070;
								continue;
							case 5u:
								array[4] = _HI(num4);
								array[5] = ")";
								result = string.Concat(array);
								num5 = -938034319;
								continue;
							case 3u:
								goto IL_0154;
							case 6u:
								array = new object[6];
								num5 = (int)(num2 * 547862475) ^ -1155265195;
								continue;
							case 2u:
								goto end_IL_0154;
							}
							break;
						}
						goto IL_00a7;
						IL_00a7:
						num5 = -740182808;
						goto IL_00ac;
						continue;
						end_IL_0154:
						break;
					}
					goto end_IL_0000;
				}
				}
				break;
			}
			goto IL_000e;
			IL_005d:
			files = Directory.GetFiles(text, "*", SearchOption.AllDirectories);
			num = -2029186302;
			goto IL_0013;
			end_IL_0000:;
		}
		catch
		{
			result = "?";
		}
		return result;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static string _6J()
	{
		string[] array = new string[7];
		List<string> list = default;
		string[] array2 = default;
		int num3 = default;
		int num5 = default;
		long num6 = default;
		string[] files = default;
		while (true)
		{
			int num = 1941724817;
			while (true)
			{
				uint num2;
				switch ((num2 = (uint)(num ^ 0x682563C1)) % 7)
				{
				case 5u:
					break;
				case 1u:
					list = new List<string>();
					num = ((int)num2 * -910208290) ^ 0x30D98297;
					continue;
				case 0u:
					array[5] = "下载引擎";
					array[6] = "旧分块表";
					array2 = array;
					num = 1434943308;
					continue;
				case 2u:
					array[4] = "桌面图标";
					num = 248519898;
					continue;
				case 3u:
					num3 = 0;
					num = (int)(num2 * 1797645324) ^ -772253236;
					continue;
				case 6u:
					array[0] = "启动器原版";
					array[1] = "官方文字包";
					array[2] = "文字包原版";
					array[3] = "语音包原版";
					num = 1403924994;
					continue;
				default:
					while (true)
					{
						IL_0272:
						if (num3 < array2.Length)
						{
							try
							{
								string path = Path.Combine(_Qj(), array2[num3]);
								if (!Directory.Exists(path))
								{
									goto IL_00f6;
								}
								goto IL_015c;
								IL_00f6:
								int num4 = 695534689;
								goto IL_00fb;
								IL_00fb:
								while (true)
								{
									switch ((num2 = (uint)(num4 ^ 0x682563C1)) % 7)
									{
									case 0u:
										break;
									case 6u:
										goto end_IL_00e0;
									case 4u:
										num5 = 0;
										num4 = (int)(num2 * 1219097869) ^ -1967388984;
										continue;
									case 3u:
										num6 = 0L;
										num4 = 1746150133;
										continue;
									case 1u:
										goto IL_015c;
									case 2u:
										goto end_IL_00e0;
									default:
										while (true)
										{
											if (num5 < files.Length)
											{
												try
												{
													num6 += new FileInfo(files[num5]).Length;
												}
												catch
												{
												}
												num5++;
												goto IL_01c0;
											}
											int num7 = 182572445;
											goto IL_01c5;
											IL_01c5:
											switch ((num2 = (uint)(num7 ^ 0x682563C1)) % 3)
											{
											case 0u:
												break;
											case 2u:
												continue;
											default:
												list.Add(array2[num3] + " " + files.Length + " 项 " + _HI(num6));
												goto end_IL_01e3;
											}
											goto IL_01c0;
											IL_01c0:
											num7 = 1923066992;
											goto IL_01c5;
											continue;
											end_IL_01e3:
											break;
										}
										goto end_IL_00e0;
									}
									break;
								}
								goto IL_00f6;
								IL_015c:
								files = Directory.GetFiles(path, "*", SearchOption.AllDirectories);
								int num8;
								if (files.Length == 0)
								{
									num4 = 1655710284;
									num8 = num4;
								}
								else
								{
									num4 = 432243377;
									num8 = num4;
								}
								goto IL_00fb;
								end_IL_00e0:;
							}
							catch
							{
							}
							num3++;
							goto IL_0247;
						}
						int num9 = 1491489001;
						goto IL_024c;
						IL_024c:
						while (true)
						{
							switch ((num2 = (uint)(num9 ^ 0x682563C1)) % 5)
							{
							case 0u:
								break;
							case 3u:
								goto IL_0272;
							case 2u:
								return string.Join(" · ", list.ToArray());
							case 4u:
							{
								int num10;
								int num11;
								if (list.Count != 0)
								{
									num10 = 1939186165;
									num11 = num10;
								}
								else
								{
									num10 = 177883132;
									num11 = num10;
								}
								num9 = num10 ^ (int)(num2 * 998424160);
								continue;
							}
							default:
								return "(空)";
							}
							break;
						}
						goto IL_0247;
						IL_0247:
						num9 = 1009701326;
						goto IL_024c;
					}
				}
				break;
			}
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static bool _zk(out string P_0)
	{
		long num = 0L;
		string[] files = default;
		int num5 = default;
		string value = default;
		int num7 = default;
		bool result = default;
		string value2 = default;
		while (true)
		{
			int num2 = 43426508;
			while (true)
			{
				uint num3;
				switch ((num3 = (uint)(num2 ^ 0x76F5C476)) % 3)
				{
				case 0u:
					break;
				case 2u:
					goto IL_0026;
				default:
				{
					List<string> list = new List<string>();
					try
					{
						string text = _Qj();
						if (!Directory.Exists(text))
						{
							goto IL_004c;
						}
						goto IL_008f;
						IL_004c:
						int num4 = 1437978283;
						goto IL_0051;
						IL_0051:
						while (true)
						{
							int num9;
							switch ((num3 = (uint)(num4 ^ 0x76F5C476)) % 10)
							{
							case 3u:
								break;
							case 9u:
								goto IL_008f;
							case 0u:
								files = Directory.GetFiles(text, "*", SearchOption.AllDirectories);
								num4 = 1050793183;
								continue;
							case 7u:
								if (files[num5].Equals(value, StringComparison.OrdinalIgnoreCase))
								{
									num4 = ((int)num3 * -1840983441) ^ 0x5C488EB;
									continue;
								}
								try
								{
									long length = new FileInfo(files[num5]).Length;
									while (true)
									{
										IL_01a1:
										int num6 = 986870107;
										while (true)
										{
											switch ((num3 = (uint)(num6 ^ 0x76F5C476)) % 5)
											{
											case 0u:
												break;
											default:
												goto end_IL_01a6;
											case 1u:
												_KD(files[num5], false);
												num6 = ((int)num3 * -173425318) ^ -1331556778;
												continue;
											case 4u:
												num7++;
												num6 = ((int)num3 * -422377976) ^ 0x61EA6232;
												continue;
											case 2u:
												File.Delete(files[num5]);
												num += length;
												num6 = (int)((num3 * 2075009511) ^ 0x78FE717C);
												continue;
											case 3u:
												goto end_IL_01a6;
											}
											goto IL_01a1;
											continue;
											end_IL_01a6:
											break;
										}
										break;
									}
								}
								catch
								{
								}
								goto default;
							case 2u:
								goto end_IL_003e;
							case 5u:
								P_0 = "还没有备份文件夹: " + text;
								result = false;
								num4 = 1620737612;
								continue;
							case 1u:
								num5 = 0;
								goto IL_0250;
							case 4u:
								list.Add(files[num5]);
								num4 = 1362587628;
								continue;
							case 6u:
							{
								int num8;
								if (files[num5].Equals(value2, StringComparison.OrdinalIgnoreCase))
								{
									num4 = 1455396992;
									num8 = num4;
								}
								else
								{
									num4 = 1750903731;
									num8 = num4;
								}
								continue;
							}
							default:
								{
									num5++;
									goto IL_0226;
								}
								IL_0226:
								num9 = 981976823;
								goto IL_022b;
								IL_022b:
								while (true)
								{
									switch ((num3 = (uint)(num9 ^ 0x76F5C476)) % 4)
									{
									case 0u:
										break;
									case 1u:
										goto IL_0250;
									case 2u:
										P_0 = "删掉 " + num7 + " 个备份文件, 腾出 " + _HI(num) + "。\r\n留着: " + ((list.Count == 0) ? "(无)" : string.Join("; ", list.ToArray())) + "\r\n注意: 删掉的备份不能再还原 (官方文字包/语音包可以让启动器重新下载; 备份文件夹本身可以随时删)。";
										num9 = 350613597;
										continue;
									default:
										result = num7 > 0;
										goto end_IL_003e;
									}
									break;
								}
								goto IL_0226;
								IL_0250:
								if (num5 < files.Length)
								{
									goto case 6u;
								}
								num9 = 1674021104;
								goto IL_022b;
							}
							break;
						}
						goto IL_004c;
						IL_008f:
						value2 = Path.Combine(Path.Combine(text, "启动器原版"), "app.asar.bak");
						value = Path.Combine(text, "这个文件夹里是备份.txt");
						num4 = 1890645572;
						goto IL_0051;
						end_IL_003e:;
					}
					catch (Exception ex)
					{
						while (true)
						{
							IL_02f4:
							int num10 = 1583241316;
							while (true)
							{
								switch ((num3 = (uint)(num10 ^ 0x76F5C476)) % 3)
								{
								case 2u:
									break;
								default:
									goto end_IL_02f9;
								case 1u:
									goto IL_0317;
								case 0u:
									goto end_IL_02f9;
								}
								goto IL_02f4;
								IL_0317:
								P_0 = "清理失败: " + ex.Message;
								result = false;
								num10 = 826442159;
								continue;
								end_IL_02f9:
								break;
							}
							break;
						}
					}
					return result;
				}
				}
				break;
				IL_0026:
				num7 = 0;
				num2 = (int)(num3 * 66386381) ^ -1045028547;
			}
		}
	}

	public static bool _pE()
	{
		_Rc();
		return _gh != null;
	}

	public static string _HK()
	{
		_Rc();
		return _8G;
	}

	private static byte[] _Ck(byte[] P_0, byte[] P_1)
	{
		byte[] array = new byte[P_0.Length + P_1.Length];
		while (true)
		{
			int num = -1716953420;
			while (true)
			{
				uint num2;
				switch ((num2 = (uint)(num ^ -195705771)) % 3)
				{
				case 0u:
					break;
				case 2u:
					goto IL_002f;
				default:
					Buffer.BlockCopy(P_1, 0, array, P_0.Length, P_1.Length);
					return array;
				}
				break;
				IL_002f:
				Buffer.BlockCopy(P_0, 0, array, 0, P_0.Length);
				num = (int)((num2 * 93282954) ^ 0x35F1A202);
			}
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static byte[] _Fc(string P_0)
	{
		byte[] array = new byte[32];
		int num3 = default;
		while (true)
		{
			int num = 1796506752;
			while (true)
			{
				uint num2;
				switch ((num2 = (uint)(num ^ 0x15348679)) % 6)
				{
				case 5u:
					break;
				case 0u:
				{
					int num4;
					if (num3 < 32)
					{
						num = 172651916;
						num4 = num;
					}
					else
					{
						num = 1574473179;
						num4 = num;
					}
					continue;
				}
				case 3u:
					array[num3] = (byte)(_GH[num3] ^ _oE[(num3 * 7 + 3) % 32]);
					num = 1476922661;
					continue;
				case 2u:
					num3++;
					num = ((int)num2 * -860633036) ^ -221650493;
					continue;
				case 1u:
					num3 = 0;
					num = ((int)num2 * -1764467455) ^ 0x3721B88A;
					continue;
				default:
				{
					SHA256 sHA = SHA256.Create();
					byte[] array2 = _Ck(array, Encoding.UTF8.GetBytes("ACLOS|Voice|v70|" + P_0));
					return sHA.ComputeHash(_Ck(array2, Encoding.UTF8.GetBytes("<RSAKeyValue><Modulus>tZl08ObosJLz/0Biaf17lzqOaFwPbF8AdlPwS6kskpYD7GPQBT27DztEOxTCHdb2gltPncCflDeugYY/4ihA0b2asDhniGR5SIjMIBg8QktnD8MnVblFzuBmaRcNAQht4h6GaVPVo9GFRx8s6vbUYNyrh9kt3ArdURdQB1Q+Inqb1GgOhUH6v3KgFGXjVK50YYfXgrAUueyWckM2COmOmu3Q2Ex+JCKvMuXLK7c7R9SQ1pG473dsO/eC2FCtlV/S5VfCszDIrihU4mQGV7S0eSTeaySb6e1r79CYgVHuqWaB6gv8zbDMxBtL7W1dk6lLjKL9SpJicQdSnK+yLNK8Mw==</Modulus><Exponent>AQAB</Exponent></RSAKeyValue>")));
				}
				}
				break;
			}
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static byte[] _cJ(byte[] P_0, string P_1)
	{
		SHA256 sHA = SHA256.Create();
		return sHA.ComputeHash(_Ck(P_0, Encoding.UTF8.GetBytes("ACLOS|Voice|v71|" + P_1)));
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static byte[] _7K(byte[] P_0, byte[] P_1, out string P_2)
	{
		P_2 = "";
		if (P_0 != null)
		{
			goto IL_000d;
		}
		goto IL_014d;
		IL_000d:
		int num = 1530804792;
		goto IL_0012;
		IL_0012:
		byte[] array3 = default;
		int num11 = default;
		byte[] array = default;
		byte[] array2 = default;
		while (true)
		{
			uint num2;
			switch ((num2 = (uint)(num ^ 0x9445D96)) % 17)
			{
			case 6u:
				break;
			case 3u:
				array3 = new byte[P_0.Length - num11];
				num = ((int)num2 * -644361528) ^ 0x1EBB439E;
				continue;
			case 15u:
			{
				int num5;
				int num6;
				if (P_0[0] != 86)
				{
					num5 = 896234992;
					num6 = num5;
				}
				else
				{
					num5 = 1198668064;
					num6 = num5;
				}
				num = num5 ^ (int)(num2 * 495809136);
				continue;
			}
			case 12u:
			{
				int num9;
				int num10;
				if (P_0[3] != 49)
				{
					num9 = -916288612;
					num10 = num9;
				}
				else
				{
					num9 = -788855794;
					num10 = num9;
				}
				num = num9 ^ (int)(num2 * 865812507);
				continue;
			}
			case 5u:
			{
				int num7;
				int num8;
				if (P_0.Length >= 52)
				{
					num7 = 89727918;
					num8 = num7;
				}
				else
				{
					num7 = 642039874;
					num8 = num7;
				}
				num = num7 ^ ((int)num2 * -1995337153);
				continue;
			}
			case 16u:
			{
				int num12;
				int num13;
				if (P_0[2] == 82)
				{
					num12 = -1971174963;
					num13 = num12;
				}
				else
				{
					num12 = -20105425;
					num13 = num12;
				}
				num = num12 ^ ((int)num2 * -221653061);
				continue;
			}
			case 10u:
				Buffer.BlockCopy(P_0, num11, array, 0, 16);
				num = (int)(num2 * 441851105) ^ -1532538699;
				continue;
			case 1u:
				num11 += 32;
				num = (int)(num2 * 1789896270) ^ -2146149341;
				continue;
			case 9u:
				goto IL_014d;
			case 2u:
				num11 += 16;
				num = (int)(num2 * 1084600113) ^ -1429995854;
				continue;
			case 8u:
				return null;
			case 11u:
				num11 = 4;
				num = 2078357468;
				continue;
			case 7u:
				array2 = new byte[32];
				num = ((int)num2 * -1111850574) ^ 0x740396D5;
				continue;
			case 4u:
				Buffer.BlockCopy(P_0, num11, array2, 0, 32);
				num = (int)((num2 * 1141462274) ^ 0x642A1878);
				continue;
			case 0u:
				array = new byte[16];
				num = ((int)num2 * -1736795937) ^ -1977392142;
				continue;
			case 14u:
			{
				int num3;
				int num4;
				if (P_0[1] != 75)
				{
					num3 = 1272412068;
					num4 = num3;
				}
				else
				{
					num3 = 1654476143;
					num4 = num3;
				}
				num = num3 ^ (int)(num2 * 1375323342);
				continue;
			}
			default:
				goto IL_0212;
			}
			break;
		}
		goto IL_000d;
		IL_0212:
		Buffer.BlockCopy(P_0, num11, array3, 0, array3.Length);
		byte[] array4;
		byte[] result = default;
		try
		{
			HMACSHA256 hMACSHA = new HMACSHA256(_cJ(P_1, "imac"));
			array4 = hMACSHA.ComputeHash(_Ck(array, array3));
		}
		catch (Exception ex)
		{
			P_2 = "内层校验算不出来: " + ex.Message;
			result = null;
			goto IL_0443;
		}
		int num14 = 0;
		while (true)
		{
			int num15 = 1818323284;
			while (true)
			{
				uint num2;
				switch ((num2 = (uint)(num15 ^ 0x9445D96)) % 7)
				{
				case 0u:
					break;
				case 2u:
					num14++;
					num15 = 116524638;
					continue;
				case 1u:
					P_2 = "内层校验不过";
					num15 = 849906014;
					continue;
				case 6u:
					goto IL_02b9;
				case 4u:
					return null;
				case 3u:
					num15 = ((int)num2 * -81025198) ^ -1155960198;
					continue;
				default:
					goto IL_02fa;
				}
				break;
				IL_02fa:
				if (num14 >= 32)
				{
					goto end_IL_0268;
				}
				goto IL_02b9;
				IL_02b9:
				int num16;
				if (array4[num14] != array2[num14])
				{
					num15 = 957838514;
					num16 = num15;
				}
				else
				{
					num15 = 391673184;
					num16 = num15;
				}
			}
			continue;
			end_IL_0268:
			break;
		}
		try
		{
			RijndaelManaged rijndaelManaged = new RijndaelManaged();
			rijndaelManaged.KeySize = 256;
			while (true)
			{
				IL_0313:
				int num17 = 551926690;
				while (true)
				{
					uint num2;
					switch ((num2 = (uint)(num17 ^ 0x9445D96)) % 5)
					{
					case 2u:
						break;
					case 4u:
						rijndaelManaged.BlockSize = 128;
						rijndaelManaged.Mode = CipherMode.CBC;
						num17 = (int)((num2 * 621600543) ^ 0x7C1E063B);
						continue;
					case 0u:
						rijndaelManaged.Padding = PaddingMode.PKCS7;
						num17 = (int)((num2 * 1246559200) ^ 0x7EF7B63A);
						continue;
					case 1u:
						rijndaelManaged.Key = _cJ(P_1, "inner");
						num17 = 1033492577;
						continue;
					default:
					{
						rijndaelManaged.IV = array;
						ICryptoTransform cryptoTransform = rijndaelManaged.CreateDecryptor();
						try
						{
							result = cryptoTransform.TransformFinalBlock(array3, 0, array3.Length);
						}
						finally
						{
							if (cryptoTransform != null)
							{
								while (true)
								{
									IL_03c1:
									int num18 = 877192919;
									while (true)
									{
										switch ((num2 = (uint)(num18 ^ 0x9445D96)) % 3)
										{
										case 0u:
											break;
										default:
											goto end_IL_03c6;
										case 1u:
											goto IL_03e4;
										case 2u:
											goto end_IL_03c6;
										}
										goto IL_03c1;
										IL_03e4:
										cryptoTransform.Dispose();
										num18 = ((int)num2 * -1414532216) ^ -485908214;
										continue;
										end_IL_03c6:
										break;
									}
									break;
								}
							}
						}
						goto end_IL_0318;
					}
					}
					goto IL_0313;
					continue;
					end_IL_0318:
					break;
				}
				break;
			}
		}
		catch (Exception ex2)
		{
			while (true)
			{
				IL_03fe:
				int num19 = 1640039724;
				while (true)
				{
					uint num2;
					switch ((num2 = (uint)(num19 ^ 0x9445D96)) % 3)
					{
					case 0u:
						break;
					default:
						goto end_IL_0403;
					case 1u:
						goto IL_0421;
					case 2u:
						goto end_IL_0403;
					}
					goto IL_03fe;
					IL_0421:
					P_2 = "内层解密失败: " + ex2.Message;
					result = null;
					num19 = 2020457837;
					continue;
					end_IL_0403:
					break;
				}
				break;
			}
		}
		goto IL_0443;
		IL_0443:
		return result;
		IL_014d:
		P_2 = "内层头不对";
		num = 1070364511;
		goto IL_0012;
	}

	public static void _eb()
	{
		_jK = false;
		while (true)
		{
			int num = 492546651;
			while (true)
			{
				uint num2;
				switch ((num2 = (uint)(num ^ 0x7EF19412)) % 4)
				{
				case 3u:
					break;
				default:
					return;
				case 1u:
					_gh = null;
					num = ((int)num2 * -384397103) ^ -1413159137;
					continue;
				case 0u:
					_8G = "";
					num = ((int)num2 * -2043882373) ^ -227980992;
					continue;
				case 2u:
					return;
				}
				break;
			}
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static byte[] _Lj(byte[] P_0, byte[] P_1)
	{
		byte[] array = new byte[16];
		RNGCryptoServiceProvider rNGCryptoServiceProvider = new RNGCryptoServiceProvider();
		try
		{
			rNGCryptoServiceProvider.GetBytes(array);
		}
		finally
		{
			if (rNGCryptoServiceProvider != null)
			{
				while (true)
				{
					IL_001a:
					int num = 1201274357;
					while (true)
					{
						uint num2;
						switch ((num2 = (uint)(num ^ 0x654BFF4E)) % 3)
						{
						case 0u:
							break;
						default:
							goto end_IL_001f;
						case 1u:
							goto IL_003d;
						case 2u:
							goto end_IL_001f;
						}
						goto IL_001a;
						IL_003d:
						((IDisposable)rNGCryptoServiceProvider).Dispose();
						num = (int)(num2 * 1196663078) ^ -1780744683;
						continue;
						end_IL_001f:
						break;
					}
					break;
				}
			}
		}
		RijndaelManaged rijndaelManaged = new RijndaelManaged();
		while (true)
		{
			int num3 = 1602176163;
			while (true)
			{
				uint num2;
				switch ((num2 = (uint)(num3 ^ 0x654BFF4E)) % 7)
				{
				case 0u:
					break;
				case 6u:
					rijndaelManaged.KeySize = 256;
					num3 = (int)(num2 * 10974289) ^ -1989066857;
					continue;
				case 3u:
					rijndaelManaged.BlockSize = 128;
					num3 = ((int)num2 * -759804819) ^ -968900709;
					continue;
				case 2u:
					rijndaelManaged.Padding = PaddingMode.PKCS7;
					num3 = (int)((num2 * 455931405) ^ 0x39DDFBCD);
					continue;
				case 1u:
					rijndaelManaged.Mode = CipherMode.CBC;
					num3 = (int)(num2 * 691918097) ^ -166727687;
					continue;
				case 4u:
					rijndaelManaged.Key = _cJ(P_1, "inner");
					rijndaelManaged.IV = array;
					num3 = 2110547975;
					continue;
				default:
				{
					ICryptoTransform cryptoTransform = rijndaelManaged.CreateEncryptor();
					byte[] array2;
					try
					{
						array2 = cryptoTransform.TransformFinalBlock(P_0, 0, P_0.Length);
					}
					finally
					{
						if (cryptoTransform != null)
						{
							while (true)
							{
								IL_0137:
								int num4 = 867561832;
								while (true)
								{
									switch ((num2 = (uint)(num4 ^ 0x654BFF4E)) % 3)
									{
									case 0u:
										break;
									default:
										goto end_IL_013c;
									case 2u:
										goto IL_015a;
									case 1u:
										goto end_IL_013c;
									}
									goto IL_0137;
									IL_015a:
									cryptoTransform.Dispose();
									num4 = (int)(num2 * 1070335409) ^ -1381471467;
									continue;
									end_IL_013c:
									break;
								}
								break;
							}
						}
					}
					HMACSHA256 hMACSHA = new HMACSHA256(_cJ(P_1, "imac"));
					byte[] src;
					try
					{
						src = hMACSHA.ComputeHash(_Ck(array, array2));
					}
					finally
					{
						if (hMACSHA != null)
						{
							while (true)
							{
								IL_019d:
								int num5 = 1028565764;
								while (true)
								{
									switch ((num2 = (uint)(num5 ^ 0x654BFF4E)) % 3)
									{
									case 0u:
										break;
									default:
										goto end_IL_01a2;
									case 2u:
										goto IL_01c0;
									case 1u:
										goto end_IL_01a2;
									}
									goto IL_019d;
									IL_01c0:
									((IDisposable)hMACSHA).Dispose();
									num5 = (int)(num2 * 1701722616) ^ -267417098;
									continue;
									end_IL_01a2:
									break;
								}
								break;
							}
						}
					}
					byte[] array3 = new byte[52 + array2.Length];
					while (true)
					{
						int num6 = 878128838;
						while (true)
						{
							switch ((num2 = (uint)(num6 ^ 0x654BFF4E)) % 7)
							{
							case 5u:
								break;
							case 2u:
								array3[3] = 49;
								Buffer.BlockCopy(array, 0, array3, 4, 16);
								num6 = (int)((num2 * 2019416735) ^ 0x76761C52);
								continue;
							case 6u:
								Buffer.BlockCopy(array2, 0, array3, 52, array2.Length);
								num6 = (int)((num2 * 1452434120) ^ 0x1E91496E);
								continue;
							case 3u:
								array3[0] = 86;
								num6 = (int)(num2 * 1956536589) ^ -937993300;
								continue;
							case 4u:
								array3[1] = 75;
								array3[2] = 82;
								num6 = ((int)num2 * -891228440) ^ 0x7BE0F778;
								continue;
							case 1u:
								Buffer.BlockCopy(src, 0, array3, 20, 32);
								num6 = (int)(num2 * 1235375884) ^ -1106424012;
								continue;
							default:
								return array3;
							}
							break;
						}
					}
				}
				}
				break;
			}
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static bool _Hk(string P_0, string P_1, byte[] P_2, int P_3, out string P_4)
	{
		P_4 = "";
		bool result = default;
		try
		{
			byte[] array = File.ReadAllBytes(P_0);
			int num4 = default;
			int num3 = default;
			byte[] array4 = default;
			byte[] array5 = default;
			byte[] array2 = default;
			byte[] array11 = default;
			Dictionary<string, byte[]> dictionary = default;
			int num31 = default;
			byte[] array12 = default;
			string text = default;
			Dictionary<string, int> dictionary2 = default;
			int value = default;
			byte[] array7 = default;
			int num26 = default;
			int num27 = default;
			int num28 = default;
			int num25 = default;
			string current = default;
			byte[] bytes = default;
			byte[] array8 = default;
			byte[] array10 = default;
			while (true)
			{
				IL_000f:
				int num = 16363007;
				while (true)
				{
					uint num2;
					switch ((num2 = (uint)(num ^ 0x4D743D99)) % 19)
					{
					case 5u:
						break;
					case 6u:
						goto end_IL_0014;
					case 7u:
					{
						int num46;
						int num47;
						if (array[1] == 67)
						{
							num46 = -610017960;
							num47 = num46;
						}
						else
						{
							num46 = -1301791849;
							num47 = num46;
						}
						num = num46 ^ (int)(num2 * 1472112589);
						continue;
					}
					case 9u:
					{
						int num44;
						int num45;
						if (array[2] == 82)
						{
							num44 = -151544070;
							num45 = num44;
						}
						else
						{
							num44 = -115463890;
							num45 = num44;
						}
						num = num44 ^ ((int)num2 * -1870153747);
						continue;
					}
					case 14u:
					{
						int num50;
						int num51;
						if (num3 + num4 > array.Length)
						{
							num50 = 614987309;
							num51 = num50;
						}
						else
						{
							num50 = 14988339;
							num51 = num50;
						}
						num = num50 ^ ((int)num2 * -352956353);
						continue;
					}
					case 10u:
						P_4 = "core.dat 长度不对";
						num = 507493241;
						continue;
					case 18u:
					{
						int num56;
						int num57;
						if (array[3] != 50)
						{
							num56 = 191299032;
							num57 = num56;
						}
						else
						{
							num56 = 1131194412;
							num57 = num56;
						}
						num = num56 ^ (int)(num2 * 1559160284);
						continue;
					}
					case 0u:
					{
						int num52;
						int num53;
						if (num4 > 0)
						{
							num52 = -1594898443;
							num53 = num52;
						}
						else
						{
							num52 = -1046382275;
							num53 = num52;
						}
						num = num52 ^ (int)(num2 * 761234230);
						continue;
					}
					case 1u:
					{
						int num54;
						int num55;
						if (array.Length < 60)
						{
							num54 = 2132667426;
							num55 = num54;
						}
						else
						{
							num54 = 682073390;
							num55 = num54;
						}
						num = num54 ^ (int)(num2 * 1835443089);
						continue;
					}
					case 13u:
						P_4 = "core.dat 版本太旧, 请用新版安装包";
						result = false;
						goto end_IL_0014;
					case 16u:
						num3 = 8;
						array4 = new byte[16];
						Buffer.BlockCopy(array, num3, array4, 0, 16);
						num3 += 16;
						array5 = new byte[32];
						num = 1118361356;
						continue;
					case 12u:
						num3 += 32;
						num = (int)(num2 * 1095328355) ^ -1747430050;
						continue;
					case 3u:
						array2 = new byte[num4];
						num = 857227701;
						continue;
					case 11u:
						result = false;
						num = ((int)num2 * -1550171439) ^ 0x3FDCE635;
						continue;
					case 2u:
						Buffer.BlockCopy(array, num3, array5, 0, 32);
						num = ((int)num2 * -225606653) ^ 0x5FE183C6;
						continue;
					case 15u:
						num4 = BitConverter.ToInt32(array, num3);
						num = (int)(num2 * 1617231057) ^ -990415987;
						continue;
					case 4u:
						num3 += 4;
						num = (int)(num2 * 359393151) ^ -995072453;
						continue;
					case 8u:
					{
						int num48;
						int num49;
						if (array[0] != 86)
						{
							num48 = 258583218;
							num49 = num48;
						}
						else
						{
							num48 = 402089456;
							num49 = num48;
						}
						num = num48 ^ ((int)num2 * -571429962);
						continue;
					}
					default:
					{
						Buffer.BlockCopy(array, num3, array2, 0, num4);
						HMACSHA256 hMACSHA = new HMACSHA256(_Fc("auth"));
						try
						{
							byte[] array3 = hMACSHA.ComputeHash(_Ck(array4, array2));
							int num5 = 0;
							while (true)
							{
								IL_02ed:
								int num6;
								int num7;
								if (num5 < 32)
								{
									num6 = 736899663;
									num7 = num6;
								}
								else
								{
									num6 = 1983223228;
									num7 = num6;
								}
								while (true)
								{
									switch ((num2 = (uint)(num6 ^ 0x4D743D99)) % 7)
									{
									case 4u:
										num6 = 736899663;
										continue;
									default:
										goto end_IL_02b2;
									case 0u:
										num5++;
										num6 = 645751292;
										continue;
									case 6u:
										break;
									case 5u:
										P_4 = "core.dat 校验不过";
										num6 = 771781411;
										continue;
									case 1u:
									{
										int num8;
										if (array3[num5] != array5[num5])
										{
											num6 = 1359676924;
											num8 = num6;
										}
										else
										{
											num6 = 259032443;
											num8 = num6;
										}
										continue;
									}
									case 3u:
										result = false;
										goto end_IL_0014;
									case 2u:
										goto end_IL_02b2;
									}
									goto IL_02ed;
									continue;
									end_IL_02b2:
									break;
								}
								break;
							}
						}
						finally
						{
							if (hMACSHA != null)
							{
								while (true)
								{
									IL_0356:
									int num9 = 592015360;
									while (true)
									{
										switch ((num2 = (uint)(num9 ^ 0x4D743D99)) % 3)
										{
										case 0u:
											break;
										default:
											goto end_IL_035b;
										case 2u:
											goto IL_0379;
										case 1u:
											goto end_IL_035b;
										}
										goto IL_0356;
										IL_0379:
										((IDisposable)hMACSHA).Dispose();
										num9 = (int)(num2 * 2124991771) ^ -544353274;
										continue;
										end_IL_035b:
										break;
									}
									break;
								}
							}
						}
						RijndaelManaged rijndaelManaged = new RijndaelManaged();
						rijndaelManaged.KeySize = 256;
						while (true)
						{
							IL_03a4:
							int num10 = 867815100;
							while (true)
							{
								switch ((num2 = (uint)(num10 ^ 0x4D743D99)) % 6)
								{
								case 0u:
									break;
								case 5u:
									rijndaelManaged.BlockSize = 128;
									num10 = (int)((num2 * 2010319632) ^ 0x796A918C);
									continue;
								case 2u:
									rijndaelManaged.Key = _Fc("core");
									num10 = 148229719;
									continue;
								case 1u:
									rijndaelManaged.Mode = CipherMode.CBC;
									rijndaelManaged.Padding = PaddingMode.PKCS7;
									num10 = (int)((num2 * 1231060360) ^ 0x7E320929);
									continue;
								case 4u:
									rijndaelManaged.IV = array4;
									num10 = ((int)num2 * -1241326776) ^ 0x1BF0390C;
									continue;
								default:
								{
									ICryptoTransform cryptoTransform = rijndaelManaged.CreateDecryptor();
									byte[] array6;
									try
									{
										array6 = cryptoTransform.TransformFinalBlock(array2, 0, array2.Length);
									}
									finally
									{
										if (cryptoTransform != null)
										{
											while (true)
											{
												IL_0467:
												int num11 = 125477653;
												while (true)
												{
													switch ((num2 = (uint)(num11 ^ 0x4D743D99)) % 3)
													{
													case 0u:
														break;
													default:
														goto end_IL_046c;
													case 2u:
														goto IL_048a;
													case 1u:
														goto end_IL_046c;
													}
													goto IL_0467;
													IL_048a:
													cryptoTransform.Dispose();
													num11 = ((int)num2 * -1629020858) ^ 0x52E3EA6C;
													continue;
													end_IL_046c:
													break;
												}
												break;
											}
										}
									}
									List<string> list = new List<string>();
									while (true)
									{
										IL_04a9:
										int num12 = 53587187;
										while (true)
										{
											switch ((num2 = (uint)(num12 ^ 0x4D743D99)) % 30)
											{
											case 23u:
												break;
											case 20u:
												array11 = _dj._Lf();
												num12 = (int)(num2 * 799353689) ^ -45356502;
												continue;
											case 0u:
												dictionary = new Dictionary<string, byte[]>();
												num12 = ((int)num2 * -254626058) ^ 0x3383ABC;
												continue;
											case 10u:
												result = false;
												goto end_IL_04ae;
											case 28u:
											{
												int num38;
												int num39;
												if (num25 + num31 <= array6.Length)
												{
													num38 = -979856090;
													num39 = num38;
												}
												else
												{
													num38 = -23371706;
													num39 = num38;
												}
												num12 = num38 ^ (int)(num2 * 1735961921);
												continue;
											}
											case 22u:
												Buffer.BlockCopy(array6, num25, array12, 0, num31);
												num25 += num31;
												list.Add(text);
												dictionary2[text] = value;
												num12 = (int)(num2 * 1952721001) ^ -876816726;
												continue;
											case 9u:
												dictionary[text] = array12;
												num12 = ((int)num2 * -211848796) ^ 0x79C5D416;
												continue;
											case 27u:
												array12 = new byte[num31];
												num12 = ((int)num2 * -1058333475) ^ -1082806188;
												continue;
											case 3u:
												array7 = P_2;
												num12 = 1964117856;
												continue;
											case 17u:
												num26 = BitConverter.ToUInt16(array6, num25);
												num12 = 1574308750;
												continue;
											case 11u:
											{
												int num36;
												int num37;
												if (num25 + 6 <= array6.Length)
												{
													num36 = -1367077333;
													num37 = num36;
												}
												else
												{
													num36 = -645289813;
													num37 = num36;
												}
												num12 = num36 ^ ((int)num2 * -2146001063);
												continue;
											}
											case 19u:
											{
												int num33;
												if (num27 >= num28)
												{
													num12 = 859370604;
													num33 = num12;
												}
												else
												{
													num12 = 791626886;
													num33 = num12;
												}
												continue;
											}
											case 8u:
												dictionary2 = new Dictionary<string, int>();
												num12 = (int)(num2 * 1447661772) ^ -1799006009;
												continue;
											case 26u:
												array7 = _Lj(P_2, array11);
												num12 = 401840417;
												continue;
											case 24u:
												num25 += 4;
												num12 = ((int)num2 * -1807195508) ^ -685787298;
												continue;
											case 7u:
											{
												int num42;
												int num43;
												if (P_3 == 1)
												{
													num42 = -43779408;
													num43 = num42;
												}
												else
												{
													num42 = -1137885876;
													num43 = num42;
												}
												num12 = num42 ^ (int)(num2 * 916956693);
												continue;
											}
											case 1u:
											{
												int num40;
												int num41;
												if (num31 < 0)
												{
													num40 = -854072158;
													num41 = num40;
												}
												else
												{
													num40 = -1639388419;
													num41 = num40;
												}
												num12 = num40 ^ (int)(num2 * 1040555234);
												continue;
											}
											case 5u:
											{
												int num34;
												int num35;
												if (array11 != null)
												{
													num34 = -600179901;
													num35 = num34;
												}
												else
												{
													num34 = -946824189;
													num35 = num34;
												}
												num12 = num34 ^ (int)(num2 * 1708931150);
												continue;
											}
											case 2u:
												P_4 = "本机取不到运行许可 (先激活一次)";
												num12 = 234382383;
												continue;
											case 13u:
												num27++;
												num12 = (int)((num2 * 1780460477) ^ 0x4D0A4C2F);
												continue;
											case 4u:
												value = array6[num25];
												num12 = (int)(num2 * 1191392878) ^ -2047079793;
												continue;
											case 18u:
											{
												int num32;
												if (dictionary.ContainsKey(P_1))
												{
													num12 = 1997554277;
													num32 = num12;
												}
												else
												{
													num12 = 1672859699;
													num32 = num12;
												}
												continue;
											}
											case 14u:
												num31 = BitConverter.ToInt32(array6, num25);
												num12 = 194538645;
												continue;
											case 25u:
											{
												value = 0;
												int num29;
												int num30;
												if (array6[3] == 50)
												{
													num29 = -255479332;
													num30 = num29;
												}
												else
												{
													num29 = -563217676;
													num30 = num29;
												}
												num12 = num29 ^ (int)(num2 * 371520557);
												continue;
											}
											case 21u:
												num28 = BitConverter.ToInt32(array6, 4);
												num25 = 8;
												num12 = (int)((num2 * 407094273) ^ 0x587C1D89);
												continue;
											case 29u:
												num27 = 0;
												num12 = ((int)num2 * -2025300315) ^ 0x1BF2FCFD;
												continue;
											case 16u:
												list.Add(P_1);
												num12 = ((int)num2 * -118387729) ^ 0x17326DD3;
												continue;
											case 15u:
												num25 += 2;
												text = Encoding.UTF8.GetString(array6, num25, num26);
												num25 += num26;
												num12 = (int)((num2 * 1444996594) ^ 0x7957BAF2);
												continue;
											case 6u:
												num25++;
												num12 = ((int)num2 * -1732061556) ^ -2129711059;
												continue;
											default:
											{
												dictionary[P_1] = array7;
												dictionary2[P_1] = P_3;
												MemoryStream memoryStream = new MemoryStream();
												try
												{
													BinaryWriter binaryWriter = new BinaryWriter(memoryStream);
													try
													{
														binaryWriter.Write(new byte[4] { 86, 67, 82, 50 });
														binaryWriter.Write(list.Count);
														using (List<string>.Enumerator enumerator = list.GetEnumerator())
														{
															while (true)
															{
																IL_0919:
																int num13;
																int num14;
																if (enumerator.MoveNext())
																{
																	num13 = 1151715298;
																	num14 = num13;
																}
																else
																{
																	num13 = 1450067509;
																	num14 = num13;
																}
																while (true)
																{
																	switch ((num2 = (uint)(num13 ^ 0x4D743D99)) % 9)
																	{
																	case 2u:
																		num13 = 1151715298;
																		continue;
																	default:
																		goto end_IL_08cf;
																	case 3u:
																		current = enumerator.Current;
																		num13 = 720882849;
																		continue;
																	case 7u:
																		break;
																	case 1u:
																		binaryWriter.Write((byte)dictionary2[current]);
																		binaryWriter.Write(dictionary[current].Length);
																		num13 = (int)(num2 * 1787307930) ^ -1377009001;
																		continue;
																	case 8u:
																		binaryWriter.Write(dictionary[current]);
																		num13 = ((int)num2 * -2028421468) ^ 0x75C902CD;
																		continue;
																	case 5u:
																		binaryWriter.Write(bytes);
																		num13 = (int)(num2 * 1421313766) ^ -1750185756;
																		continue;
																	case 4u:
																		binaryWriter.Write((ushort)bytes.Length);
																		num13 = (int)(num2 * 1107650069) ^ -1679577274;
																		continue;
																	case 6u:
																		bytes = Encoding.UTF8.GetBytes(current);
																		num13 = (int)(num2 * 301613490) ^ -370471783;
																		continue;
																	case 0u:
																		goto end_IL_08cf;
																	}
																	goto IL_0919;
																	continue;
																	end_IL_08cf:
																	break;
																}
																break;
															}
														}
														binaryWriter.Flush();
														while (true)
														{
															IL_09ff:
															int num15 = 1660974027;
															while (true)
															{
																switch ((num2 = (uint)(num15 ^ 0x4D743D99)) % 3)
																{
																case 0u:
																	break;
																case 1u:
																	goto IL_0a22;
																default:
																{
																	RNGCryptoServiceProvider rNGCryptoServiceProvider = new RNGCryptoServiceProvider();
																	try
																	{
																		rNGCryptoServiceProvider.GetBytes(array8);
																	}
																	finally
																	{
																		if (rNGCryptoServiceProvider != null)
																		{
																			while (true)
																			{
																				IL_0a5a:
																				int num16 = 716005288;
																				while (true)
																				{
																					switch ((num2 = (uint)(num16 ^ 0x4D743D99)) % 3)
																					{
																					case 0u:
																						break;
																					default:
																						goto end_IL_0a5f;
																					case 2u:
																						goto IL_0a7d;
																					case 1u:
																						goto end_IL_0a5f;
																					}
																					goto IL_0a5a;
																					IL_0a7d:
																					((IDisposable)rNGCryptoServiceProvider).Dispose();
																					num16 = ((int)num2 * -1082974035) ^ 0x4A6B02DC;
																					continue;
																					end_IL_0a5f:
																					break;
																				}
																				break;
																			}
																		}
																	}
																	RijndaelManaged rijndaelManaged2 = new RijndaelManaged();
																	while (true)
																	{
																		IL_0a9c:
																		int num17 = 2066883139;
																		while (true)
																		{
																			switch ((num2 = (uint)(num17 ^ 0x4D743D99)) % 5)
																			{
																			case 2u:
																				break;
																			case 3u:
																				rijndaelManaged2.KeySize = 256;
																				num17 = (int)((num2 * 2058469039) ^ 0x79E8B46A);
																				continue;
																			case 4u:
																				rijndaelManaged2.Mode = CipherMode.CBC;
																				num17 = (int)((num2 * 166306425) ^ 0x835BD27);
																				continue;
																			case 0u:
																				rijndaelManaged2.BlockSize = 128;
																				num17 = (int)(num2 * 1045757003) ^ -1187027817;
																				continue;
																			default:
																			{
																				rijndaelManaged2.Padding = PaddingMode.PKCS7;
																				rijndaelManaged2.Key = _Fc("core");
																				rijndaelManaged2.IV = array8;
																				ICryptoTransform cryptoTransform2 = rijndaelManaged2.CreateEncryptor();
																				byte[] array9;
																				try
																				{
																					array9 = cryptoTransform2.TransformFinalBlock(array10, 0, array10.Length);
																				}
																				finally
																				{
																					if (cryptoTransform2 != null)
																					{
																						while (true)
																						{
																							IL_0b5b:
																							int num18 = 1681731902;
																							while (true)
																							{
																								switch ((num2 = (uint)(num18 ^ 0x4D743D99)) % 3)
																								{
																								case 0u:
																									break;
																								default:
																									goto end_IL_0b60;
																								case 2u:
																									goto IL_0b7e;
																								case 1u:
																									goto end_IL_0b60;
																								}
																								goto IL_0b5b;
																								IL_0b7e:
																								cryptoTransform2.Dispose();
																								num18 = ((int)num2 * -1060173025) ^ -1274017443;
																								continue;
																								end_IL_0b60:
																								break;
																							}
																							break;
																						}
																					}
																				}
																				HMACSHA256 hMACSHA2 = new HMACSHA256(_Fc("auth"));
																				byte[] buffer;
																				try
																				{
																					buffer = hMACSHA2.ComputeHash(_Ck(array8, array9));
																				}
																				finally
																				{
																					if (hMACSHA2 != null)
																					{
																						while (true)
																						{
																							IL_0bc2:
																							int num19 = 1537276416;
																							while (true)
																							{
																								switch ((num2 = (uint)(num19 ^ 0x4D743D99)) % 3)
																								{
																								case 0u:
																									break;
																								default:
																									goto end_IL_0bc7;
																								case 1u:
																									goto IL_0be5;
																								case 2u:
																									goto end_IL_0bc7;
																								}
																								goto IL_0bc2;
																								IL_0be5:
																								((IDisposable)hMACSHA2).Dispose();
																								num19 = (int)(num2 * 1428655309) ^ -567172748;
																								continue;
																								end_IL_0bc7:
																								break;
																							}
																							break;
																						}
																					}
																				}
																				FileStream fileStream = File.Create(P_0);
																				try
																				{
																					BinaryWriter binaryWriter2 = new BinaryWriter(fileStream);
																					try
																					{
																						binaryWriter2.Write(new byte[4] { 86, 67, 82, 50 });
																						while (true)
																						{
																							IL_0c26:
																							int num20 = 297531054;
																							while (true)
																							{
																								switch ((num2 = (uint)(num20 ^ 0x4D743D99)) % 6)
																								{
																								case 4u:
																									break;
																								case 2u:
																									binaryWriter2.Write(array9.Length);
																									num20 = ((int)num2 * -1732404063) ^ -1856269512;
																									continue;
																								case 0u:
																									binaryWriter2.Write(array8);
																									num20 = ((int)num2 * -897449751) ^ 0x53E0136;
																									continue;
																								case 5u:
																									binaryWriter2.Write(0);
																									num20 = ((int)num2 * -461856136) ^ 0x5F988E45;
																									continue;
																								case 3u:
																									binaryWriter2.Write(buffer);
																									num20 = ((int)num2 * -647395673) ^ -2094361638;
																									continue;
																								default:
																									binaryWriter2.Write(array9);
																									goto end_IL_0c2b;
																								}
																								goto IL_0c26;
																								continue;
																								end_IL_0c2b:
																								break;
																							}
																							break;
																						}
																					}
																					finally
																					{
																						if (binaryWriter2 != null)
																						{
																							while (true)
																							{
																								IL_0ccc:
																								int num21 = 1277298778;
																								while (true)
																								{
																									switch ((num2 = (uint)(num21 ^ 0x4D743D99)) % 3)
																									{
																									case 0u:
																										break;
																									default:
																										goto end_IL_0cd1;
																									case 2u:
																										goto IL_0cef;
																									case 1u:
																										goto end_IL_0cd1;
																									}
																									goto IL_0ccc;
																									IL_0cef:
																									((IDisposable)binaryWriter2).Dispose();
																									num21 = ((int)num2 * -173169960) ^ -1067216546;
																									continue;
																									end_IL_0cd1:
																									break;
																								}
																								break;
																							}
																						}
																					}
																				}
																				finally
																				{
																					if (fileStream != null)
																					{
																						while (true)
																						{
																							IL_0d0d:
																							int num22 = 1871895959;
																							while (true)
																							{
																								switch ((num2 = (uint)(num22 ^ 0x4D743D99)) % 3)
																								{
																								case 0u:
																									break;
																								default:
																									goto end_IL_0d12;
																								case 1u:
																									goto IL_0d30;
																								case 2u:
																									goto end_IL_0d12;
																								}
																								goto IL_0d0d;
																								IL_0d30:
																								((IDisposable)fileStream).Dispose();
																								num22 = ((int)num2 * -2074940706) ^ 0x7CB55762;
																								continue;
																								end_IL_0d12:
																								break;
																							}
																							break;
																						}
																					}
																				}
																				goto end_IL_0aa1;
																			}
																			}
																			goto IL_0a9c;
																			continue;
																			end_IL_0aa1:
																			break;
																		}
																		break;
																	}
																	goto end_IL_0a04;
																}
																}
																goto IL_09ff;
																IL_0a22:
																array10 = memoryStream.ToArray();
																array8 = new byte[16];
																num15 = (int)(num2 * 1854317386) ^ -674615266;
																continue;
																end_IL_0a04:
																break;
															}
															break;
														}
													}
													finally
													{
														if (binaryWriter != null)
														{
															while (true)
															{
																IL_0d4e:
																int num23 = 1228272043;
																while (true)
																{
																	switch ((num2 = (uint)(num23 ^ 0x4D743D99)) % 3)
																	{
																	case 0u:
																		break;
																	default:
																		goto end_IL_0d53;
																	case 2u:
																		goto IL_0d71;
																	case 1u:
																		goto end_IL_0d53;
																	}
																	goto IL_0d4e;
																	IL_0d71:
																	((IDisposable)binaryWriter).Dispose();
																	num23 = ((int)num2 * -1413032217) ^ 0x408D387E;
																	continue;
																	end_IL_0d53:
																	break;
																}
																break;
															}
														}
													}
												}
												finally
												{
													if (memoryStream != null)
													{
														while (true)
														{
															IL_0d8f:
															int num24 = 1857595067;
															while (true)
															{
																switch ((num2 = (uint)(num24 ^ 0x4D743D99)) % 3)
																{
																case 0u:
																	break;
																default:
																	goto end_IL_0d94;
																case 2u:
																	goto IL_0db2;
																case 1u:
																	goto end_IL_0d94;
																}
																goto IL_0d8f;
																IL_0db2:
																((IDisposable)memoryStream).Dispose();
																num24 = (int)(num2 * 34600689) ^ -2050374256;
																continue;
																end_IL_0d94:
																break;
															}
															break;
														}
													}
												}
												P_4 = "已写入 " + P_1 + " (flag=" + P_3 + ", " + P_2.Length + " → " + array7.Length + " 字节), 共 " + list.Count + " 条";
												result = true;
												goto end_IL_04ae;
											}
											}
											goto IL_04a9;
											continue;
											end_IL_04ae:
											break;
										}
										break;
									}
									goto end_IL_03a9;
								}
								}
								goto IL_03a4;
								continue;
								end_IL_03a9:
								break;
							}
							break;
						}
						goto end_IL_0014;
					}
					}
					goto IL_000f;
					continue;
					end_IL_0014:
					break;
				}
				break;
			}
		}
		catch (Exception ex)
		{
			while (true)
			{
				IL_0e66:
				int num58 = 1955026816;
				while (true)
				{
					uint num2;
					switch ((num2 = (uint)(num58 ^ 0x4D743D99)) % 4)
					{
					case 3u:
						break;
					default:
						goto end_IL_0e6b;
					case 1u:
						P_4 = "打包失败: " + ex.Message;
						num58 = 548106209;
						continue;
					case 0u:
						result = false;
						num58 = ((int)num2 * -1578341137) ^ 0x29448EF3;
						continue;
					case 2u:
						goto end_IL_0e6b;
					}
					goto IL_0e66;
					continue;
					end_IL_0e6b:
					break;
				}
				break;
			}
		}
		return result;
	}

	private static bool _JI(byte[] P_0, byte[] P_1)
	{
		if (P_0 != null)
		{
			int num5 = default;
			while (true)
			{
				int num = -425539340;
				while (true)
				{
					uint num2;
					switch ((num2 = (uint)(num ^ -1457896993)) % 11)
					{
					case 7u:
						break;
					case 0u:
						goto end_IL_0003;
					case 6u:
						num = (int)(num2 * 1043754881) ^ -964294876;
						continue;
					case 3u:
						goto IL_0061;
					case 4u:
						num5++;
						num = -51188985;
						continue;
					case 5u:
						goto IL_0085;
					case 10u:
						num5 = 0;
						num = -1874318212;
						continue;
					case 9u:
						return false;
					case 8u:
					{
						int num6;
						int num7;
						if (P_1 != null)
						{
							num6 = 1054401871;
							num7 = num6;
						}
						else
						{
							num6 = 980150111;
							num7 = num6;
						}
						num = num6 ^ ((int)num2 * -2064511520);
						continue;
					}
					case 2u:
					{
						int num3;
						int num4;
						if (P_0.Length == P_1.Length)
						{
							num3 = 1304762879;
							num4 = num3;
						}
						else
						{
							num3 = 2104595535;
							num4 = num3;
						}
						num = num3 ^ ((int)num2 * -1511706327);
						continue;
					}
					default:
						return true;
					}
					break;
					IL_0085:
					int num8;
					if (num5 >= P_0.Length)
					{
						num = -580053451;
						num8 = num;
					}
					else
					{
						num = -1624501944;
						num8 = num;
					}
					continue;
					IL_0061:
					int num9;
					if (P_0[num5] != P_1[num5])
					{
						num = -509212729;
						num9 = num;
					}
					else
					{
						num = -36896278;
						num9 = num;
					}
				}
				continue;
				end_IL_0003:
				break;
			}
		}
		return false;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static bool _QF()
	{
		bool result = default;
		try
		{
			if (Debugger.IsAttached)
			{
				while (true)
				{
					IL_0007:
					int num = -19748533;
					while (true)
					{
						uint num2;
						switch ((num2 = (uint)(num ^ -1703658134)) % 4)
						{
						case 3u:
							break;
						default:
							goto end_IL_000c;
						case 1u:
							goto IL_002e;
						case 0u:
							goto end_IL_000c;
						case 2u:
							goto IL_05a3;
						}
						goto IL_0007;
						IL_002e:
						result = true;
						num = ((int)num2 * -1002229639) ^ 0x7ED6EDF1;
						continue;
						end_IL_000c:
						break;
					}
					break;
				}
			}
		}
		catch
		{
		}
		try
		{
			if (Debugger.IsLogging())
			{
				while (true)
				{
					uint num2;
					switch ((num2 = 1148515960u) % 3)
					{
					case 2u:
						break;
					default:
						goto end_IL_0062;
					case 1u:
						result = true;
						goto IL_05a3;
					case 0u:
						goto end_IL_0062;
					}
					continue;
					end_IL_0062:
					break;
				}
			}
		}
		catch
		{
		}
		try
		{
			ProcessModuleCollection modules = Process.GetCurrentProcess().Modules;
			string text = default;
			int num4 = default;
			int num5 = default;
			string[] array = default;
			string[] array2 = default;
			while (true)
			{
				IL_00ad:
				int num3 = -1888069627;
				while (true)
				{
					uint num2;
					switch ((num2 = (uint)(num3 ^ -1703658134)) % 20)
					{
					case 4u:
						break;
					default:
						goto end_IL_00b2;
					case 13u:
					{
						text = modules[num4].ModuleName;
						int num9;
						if (text != null)
						{
							num3 = -1623254908;
							num9 = num3;
						}
						else
						{
							num3 = -1031405469;
							num9 = num3;
						}
						continue;
					}
					case 12u:
					{
						int num8;
						if (num5 < array.Length)
						{
							num3 = -837145297;
							num8 = num3;
						}
						else
						{
							num3 = -1031405469;
							num8 = num3;
						}
						continue;
					}
					case 3u:
						array2[9] = "simpleassembly";
						num3 = -1332325460;
						continue;
					case 17u:
						array2[3] = "x64dbg";
						num3 = -1838102570;
						continue;
					case 18u:
						array2[1] = "frida";
						num3 = -2093034933;
						continue;
					case 15u:
						array2 = new string[11]
						{
							"dnspy", null, null, null, null, null, null, null, null, null,
							null
						};
						num3 = -2137772716;
						continue;
					case 19u:
						num3 = (int)(num2 * 117555700) ^ -437761403;
						continue;
					case 16u:
						result = true;
						goto IL_05a3;
					case 2u:
						num5 = 0;
						num3 = ((int)num2 * -2078509471) ^ -1269830616;
						continue;
					case 1u:
						array2[2] = "scylla";
						num3 = -741284969;
						continue;
					case 14u:
						array = array2;
						num4 = 0;
						num3 = ((int)num2 * -1383826185) ^ 0x3B0DCF33;
						continue;
					case 11u:
					{
						int num7;
						if (num4 < modules.Count)
						{
							num3 = -372775853;
							num7 = num3;
						}
						else
						{
							num3 = -722277983;
							num7 = num3;
						}
						continue;
					}
					case 0u:
						array2[4] = "x32dbg";
						array2[5] = "ida64";
						array2[6] = "idag";
						array2[7] = "ollydbg";
						array2[8] = "megadumper";
						num3 = -103727431;
						continue;
					case 6u:
						array2[10] = "ilspy";
						num3 = -23571280;
						continue;
					case 8u:
						num5++;
						num3 = -2058332206;
						continue;
					case 9u:
					{
						int num6;
						if (text.IndexOf(array[num5]) >= 0)
						{
							num3 = -2105750530;
							num6 = num3;
						}
						else
						{
							num3 = -1372184286;
							num6 = num3;
						}
						continue;
					}
					case 5u:
						num4++;
						num3 = -437480503;
						continue;
					case 10u:
						text = text.ToLowerInvariant();
						num3 = (int)(num2 * 1289050901) ^ -901865002;
						continue;
					case 7u:
						goto end_IL_00b2;
					}
					goto IL_00ad;
					continue;
					end_IL_00b2:
					break;
				}
				break;
			}
		}
		catch
		{
		}
		try
		{
			string[] array3 = new string[15];
			int num11 = default;
			string[] array4 = default;
			Process[] processes = default;
			string text2 = default;
			int num13 = default;
			while (true)
			{
				IL_030c:
				int num10 = -197896578;
				while (true)
				{
					int num12;
					uint num2;
					switch ((num2 = (uint)(num10 ^ -1703658134)) % 10)
					{
					case 8u:
						break;
					case 1u:
						num11 = 0;
						num10 = ((int)num2 * -1255001044) ^ 0x3F3075E8;
						continue;
					case 2u:
						array3[14] = "windbg";
						array4 = array3;
						processes = Process.GetProcesses();
						num10 = -678956779;
						continue;
					case 9u:
						array3[13] = "dotpeek";
						num10 = -277608462;
						continue;
					case 4u:
						array3[9] = "processhacker";
						num10 = -279799283;
						continue;
					case 3u:
						array3[12] = "ilspy";
						num10 = -1359524891;
						continue;
					case 6u:
						array3[0] = "dnspy";
						array3[1] = "x64dbg";
						array3[2] = "x32dbg";
						array3[3] = "ida64";
						array3[4] = "idaq";
						array3[5] = "idag";
						array3[6] = "scylla";
						array3[7] = "ollydbg";
						array3[8] = "frida";
						num10 = -242343008;
						continue;
					case 5u:
						array3[10] = "cheatengine";
						array3[11] = "megadumper";
						num10 = -1850620453;
						continue;
					default:
						text2 = null;
						try
						{
							text2 = processes[num11].ProcessName;
						}
						catch
						{
						}
						if (text2 != null)
						{
							goto IL_0490;
						}
						goto IL_04f6;
					case 0u:
						goto IL_04e7;
						IL_04f6:
						num11++;
						num12 = -1175635810;
						goto IL_0495;
						IL_0495:
						while (true)
						{
							switch ((num2 = (uint)(num12 ^ -1703658134)) % 11)
							{
							case 3u:
								break;
							default:
								goto end_IL_0311;
							case 2u:
								num12 = (int)((num2 * 1673006309) ^ 0x74D5FD7C);
								continue;
							case 7u:
								goto IL_04e7;
							case 4u:
								goto IL_04f6;
							case 5u:
								num13 = 0;
								num12 = ((int)num2 * -1783197326) ^ 0x4D3A9CE1;
								continue;
							case 6u:
								goto IL_0519;
							case 9u:
								goto IL_053c;
							case 10u:
								result = true;
								goto IL_05a3;
							case 1u:
								text2 = text2.ToLowerInvariant();
								num12 = ((int)num2 * -1816293618) ^ 0x180C51C2;
								continue;
							case 0u:
								num13++;
								num12 = -151891545;
								continue;
							case 8u:
								goto end_IL_0311;
							}
							break;
							IL_053c:
							int num14;
							if (num13 < array4.Length)
							{
								num12 = -487810109;
								num14 = num12;
							}
							else
							{
								num12 = -1199231226;
								num14 = num12;
							}
							continue;
							IL_0519:
							int num15;
							if (text2.IndexOf(array4[num13]) >= 0)
							{
								num12 = -1460222647;
								num15 = num12;
							}
							else
							{
								num12 = -303372887;
								num15 = num12;
							}
						}
						goto IL_0490;
						IL_04e7:
						if (num11 < processes.Length)
						{
							goto default;
						}
						num12 = -1297164443;
						goto IL_0495;
						IL_0490:
						num12 = -1367761859;
						goto IL_0495;
					}
					goto IL_030c;
					continue;
					end_IL_0311:
					break;
				}
				break;
			}
		}
		catch
		{
		}
		return false;
		IL_05a3:
		return result;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static bool _cl(out string P_0)
	{
		P_0 = "";
		while (true)
		{
			int num = -576216191;
			while (true)
			{
				uint num2;
				switch ((num2 = (uint)(num ^ -1303856676)) % 7)
				{
				case 6u:
					break;
				case 0u:
				{
					int num5;
					if (_dj._Lf() == null)
					{
						num = -1212315729;
						num5 = num;
					}
					else
					{
						num = -1554297222;
						num5 = num;
					}
					continue;
				}
				case 1u:
					P_0 = "未激活";
					return false;
				case 2u:
				{
					int num3;
					int num4;
					if (!_dj._Lk)
					{
						num3 = -1815186704;
						num4 = num3;
					}
					else
					{
						num3 = -2078602969;
						num4 = num3;
					}
					num = num3 ^ (int)(num2 * 741577824);
					continue;
				}
				case 4u:
					P_0 = "缺运行许可 —— 联网激活/复验一次";
					num = -655907718;
					continue;
				case 3u:
					return false;
				default:
					return true;
				}
				break;
			}
		}
	}

	public static bool _Nb()
	{
		string text;
		return _cl(out text);
	}

	public static bool _hI()
	{
		bool result = default;
		try
		{
			result = _QF();
		}
		catch
		{
			while (true)
			{
				IL_0009:
				int num = 1764229324;
				while (true)
				{
					uint num2;
					switch ((num2 = (uint)(num ^ 0x6F623212)) % 3)
					{
					case 2u:
						break;
					default:
						goto end_IL_000e;
					case 1u:
						goto IL_002b;
					case 0u:
						goto end_IL_000e;
					}
					goto IL_0009;
					IL_002b:
					result = false;
					num = (int)((num2 * 686877271) ^ 0x7A0FB702);
					continue;
					end_IL_000e:
					break;
				}
				break;
			}
		}
		return result;
	}

	[DllImport("kernel32.dll", EntryPoint = "IsDebuggerPresent")]
	private static extern bool _zc();

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static bool _1e(out string P_0)
	{
		P_0 = "";
		List<string> list = new List<string>();
		try
		{
			if (Debugger.IsAttached)
			{
				while (true)
				{
					IL_0014:
					int num = -938149633;
					while (true)
					{
						uint num2;
						switch ((num2 = (uint)(num ^ -679314984)) % 3)
						{
						case 0u:
							break;
						default:
							goto end_IL_0019;
						case 1u:
							goto IL_0036;
						case 2u:
							goto end_IL_0019;
						}
						goto IL_0014;
						IL_0036:
						list.Add("debugger");
						num = -1204230900;
						continue;
						end_IL_0019:
						break;
					}
					break;
				}
			}
		}
		catch
		{
		}
		try
		{
			if (_zc())
			{
				while (true)
				{
					IL_0057:
					int num3 = -751098893;
					while (true)
					{
						uint num2;
						switch ((num2 = (uint)(num3 ^ -679314984)) % 3)
						{
						case 2u:
							break;
						default:
							goto end_IL_005c;
						case 1u:
							goto IL_0079;
						case 0u:
							goto end_IL_005c;
						}
						goto IL_0057;
						IL_0079:
						list.Add("debugger-native");
						num3 = -1581931211;
						continue;
						end_IL_005c:
						break;
					}
					break;
				}
			}
		}
		catch
		{
		}
		try
		{
			if (_QF())
			{
				while (true)
				{
					IL_009a:
					int num4 = -1865691190;
					while (true)
					{
						uint num2;
						switch ((num2 = (uint)(num4 ^ -679314984)) % 3)
						{
						case 0u:
							break;
						default:
							goto end_IL_009f;
						case 2u:
							goto IL_00bc;
						case 1u:
							goto end_IL_009f;
						}
						goto IL_009a;
						IL_00bc:
						list.Add("tool");
						num4 = -2026446933;
						continue;
						end_IL_009f:
						break;
					}
					break;
				}
			}
		}
		catch
		{
		}
		try
		{
			string text = _2m._oL("clientsha", "");
			string text2 = default;
			while (true)
			{
				IL_00e9:
				int num5 = -1229839199;
				while (true)
				{
					uint num2;
					switch ((num2 = (uint)(num5 ^ -679314984)) % 8)
					{
					case 3u:
						break;
					default:
						goto end_IL_00ee;
					case 1u:
					{
						int num10;
						int num11;
						if (text == null)
						{
							num10 = -2069203804;
							num11 = num10;
						}
						else
						{
							num10 = -1336567183;
							num11 = num10;
						}
						num5 = num10 ^ ((int)num2 * -1360885484);
						continue;
					}
					case 4u:
						list.Add("selfsha");
						num5 = -1204454704;
						continue;
					case 7u:
					{
						int num8;
						int num9;
						if (text2 != null)
						{
							num8 = 1993352949;
							num9 = num8;
						}
						else
						{
							num8 = 1561944711;
							num9 = num8;
						}
						num5 = num8 ^ ((int)num2 * -1622618715);
						continue;
					}
					case 2u:
						text2 = _dj._bm();
						num5 = ((int)num2 * -1691001868) ^ -868661321;
						continue;
					case 5u:
					{
						int num12;
						int num13;
						if (text.Length < 16)
						{
							num12 = 320789436;
							num13 = num12;
						}
						else
						{
							num12 = 1474285998;
							num13 = num12;
						}
						num5 = num12 ^ (int)(num2 * 1336630876);
						continue;
					}
					case 6u:
					{
						int num6;
						int num7;
						if (text2.IndexOf(text, StringComparison.OrdinalIgnoreCase) < 0)
						{
							num6 = -1391963872;
							num7 = num6;
						}
						else
						{
							num6 = -1828224044;
							num7 = num6;
						}
						num5 = num6 ^ (int)(num2 * 1403506030);
						continue;
					}
					case 0u:
						goto end_IL_00ee;
					}
					goto IL_00e9;
					continue;
					end_IL_00ee:
					break;
				}
				break;
			}
		}
		catch
		{
		}
		if (list.Count > 0)
		{
			while (true)
			{
				int num14 = -391140747;
				while (true)
				{
					uint num2;
					switch ((num2 = (uint)(num14 ^ -679314984)) % 4)
					{
					case 2u:
						break;
					case 1u:
						P_0 = string.Join("|", list.ToArray());
						num14 = -1480982296;
						continue;
					case 0u:
						return true;
					default:
						goto end_IL_01e5;
					}
					break;
				}
				continue;
				end_IL_01e5:
				break;
			}
		}
		return false;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static void _Rc()
	{
		if (_jK)
		{
			while (true)
			{
				uint num;
				switch ((num = 1206470525u) % 3)
				{
				case 0u:
					continue;
				case 2u:
					return;
				}
				break;
			}
		}
		_jK = true;
		try
		{
			Assembly executingAssembly = Assembly.GetExecutingAssembly();
			string[] manifestResourceNames = executingAssembly.GetManifestResourceNames();
			string text = null;
			int num69 = default;
			RijndaelManaged rijndaelManaged = default;
			int num50 = default;
			int num51 = default;
			byte[] array9 = default;
			byte[] array5 = default;
			int num10 = default;
			bool flag5 = default;
			byte[] array10 = default;
			HMACSHA256 hMACSHA = default;
			byte[] array3 = default;
			int num15 = default;
			int num16 = default;
			bool flag = default;
			bool flag4 = default;
			byte[] array6 = default;
			byte[] array8 = default;
			Dictionary<string, byte[]> dictionary = default;
			string key = default;
			bool flag3 = default;
			int num28 = default;
			bool flag2 = default;
			int num17 = default;
			int num35 = default;
			byte[] array7 = default;
			int num14 = default;
			string text2 = default;
			while (true)
			{
				int num2 = 940456737;
				while (true)
				{
					uint num;
					switch ((num = (uint)(num2 ^ 0x11C3D4B8)) % 10)
					{
					case 5u:
						break;
					case 2u:
						_8G = "这个 exe 里没有核心资源 core.dat —— 被改动过 (非官方构建)。";
						return;
					case 9u:
						num69++;
						num2 = 1426004846;
						continue;
					case 8u:
						text = manifestResourceNames[num69];
						num2 = 1105617782;
						continue;
					case 3u:
						num69 = 0;
						num2 = (int)(num * 1526694657) ^ -1439751689;
						continue;
					case 1u:
					{
						int num72;
						if (!(manifestResourceNames[num69] == "core.dat"))
						{
							num2 = 319836142;
							num72 = num2;
						}
						else
						{
							num2 = 1037636976;
							num72 = num2;
						}
						continue;
					}
					case 4u:
					{
						int num70;
						if (manifestResourceNames[num69].EndsWith(".core.dat", StringComparison.OrdinalIgnoreCase))
						{
							num2 = 1037636976;
							num70 = num2;
						}
						else
						{
							num2 = 968038775;
							num70 = num2;
						}
						continue;
					}
					case 6u:
					{
						int num73;
						if (text == null)
						{
							num2 = 1185685576;
							num73 = num2;
						}
						else
						{
							num2 = 625721975;
							num73 = num2;
						}
						continue;
					}
					case 0u:
					{
						int num71;
						if (num69 >= manifestResourceNames.Length)
						{
							num2 = 1105617782;
							num71 = num2;
						}
						else
						{
							num2 = 2089625957;
							num71 = num2;
						}
						continue;
					}
					default:
					{
						Stream manifestResourceStream = executingAssembly.GetManifestResourceStream(text);
						byte[] array2;
						try
						{
							if (manifestResourceStream == null)
							{
								while (true)
								{
									int num3 = 185559809;
									while (true)
									{
										switch ((num = (uint)(num3 ^ 0x11C3D4B8)) % 4)
										{
										case 3u:
											break;
										case 1u:
											_8G = "读不出核心资源 core.dat";
											num3 = 712874298;
											continue;
										case 2u:
											return;
										default:
											goto end_IL_0162;
										}
										break;
									}
									continue;
									end_IL_0162:
									break;
								}
							}
							MemoryStream memoryStream = new MemoryStream();
							try
							{
								byte[] array = new byte[65536];
								while (true)
								{
									IL_0201:
									int count;
									int num4;
									int num5;
									if ((count = manifestResourceStream.Read(array, 0, array.Length)) <= 0)
									{
										num4 = 901130455;
										num5 = num4;
									}
									else
									{
										num4 = 600876753;
										num5 = num4;
									}
									while (true)
									{
										switch ((num = (uint)(num4 ^ 0x11C3D4B8)) % 4)
										{
										case 0u:
											num4 = 600876753;
											continue;
										case 1u:
											memoryStream.Write(array, 0, count);
											num4 = 1868308842;
											continue;
										case 2u:
											break;
										default:
											array2 = memoryStream.ToArray();
											goto end_IL_01cc;
										}
										goto IL_0201;
										continue;
										end_IL_01cc:
										break;
									}
									break;
								}
							}
							finally
							{
								if (memoryStream != null)
								{
									while (true)
									{
										IL_0235:
										int num6 = 1193316563;
										while (true)
										{
											switch ((num = (uint)(num6 ^ 0x11C3D4B8)) % 3)
											{
											case 0u:
												break;
											default:
												goto end_IL_023a;
											case 2u:
												goto IL_0258;
											case 1u:
												goto end_IL_023a;
											}
											goto IL_0235;
											IL_0258:
											((IDisposable)memoryStream).Dispose();
											num6 = (int)(num * 502130998) ^ -609355096;
											continue;
											end_IL_023a:
											break;
										}
										break;
									}
								}
							}
						}
						finally
						{
							if (manifestResourceStream != null)
							{
								while (true)
								{
									IL_0276:
									int num7 = 1803729391;
									while (true)
									{
										switch ((num = (uint)(num7 ^ 0x11C3D4B8)) % 3)
										{
										case 0u:
											break;
										default:
											goto end_IL_027b;
										case 2u:
											goto IL_0299;
										case 1u:
											goto end_IL_027b;
										}
										goto IL_0276;
										IL_0299:
										((IDisposable)manifestResourceStream).Dispose();
										num7 = ((int)num * -2020064601) ^ 0x4C0B968;
										continue;
										end_IL_027b:
										break;
									}
									break;
								}
							}
						}
						if (array2.Length >= 60)
						{
							while (true)
							{
								int num8 = 1457251913;
								while (true)
								{
									byte[] array4;
									int num11;
									switch ((num = (uint)(num8 ^ 0x11C3D4B8)) % 37)
									{
									case 16u:
										break;
									case 26u:
										rijndaelManaged.BlockSize = 128;
										num8 = (int)((num * 445112101) ^ 0x77DD2944);
										continue;
									case 8u:
										_8G = "核心资源校验不过 —— 被改动过 (非官方构建)。";
										num8 = 1044941463;
										continue;
									case 33u:
										num8 = ((int)num * -2067325671) ^ 0x4AD2F754;
										continue;
									case 29u:
									{
										int num64;
										int num65;
										if (array2[3] != 50)
										{
											num64 = 664070866;
											num65 = num64;
										}
										else
										{
											num64 = 76688471;
											num65 = num64;
										}
										num8 = num64 ^ (int)(num * 799798007);
										continue;
									}
									case 2u:
										rijndaelManaged.Mode = CipherMode.CBC;
										rijndaelManaged.Padding = PaddingMode.PKCS7;
										rijndaelManaged.Key = _Fc("core");
										num8 = 1757860875;
										continue;
									case 32u:
										num50 = 8;
										num8 = 1066494634;
										continue;
									case 23u:
									{
										int num62;
										int num63;
										if (num51 < array9.Length)
										{
											num62 = -120088843;
											num63 = num62;
										}
										else
										{
											num62 = -776642705;
											num63 = num62;
										}
										num8 = num62 ^ ((int)num * -1742036324);
										continue;
									}
									case 25u:
									{
										int num58;
										int num59;
										if (array2[1] == 67)
										{
											num58 = -624073572;
											num59 = num58;
										}
										else
										{
											num58 = -170492315;
											num59 = num58;
										}
										num8 = num58 ^ (int)(num * 1303283954);
										continue;
									}
									case 9u:
										return;
									case 11u:
									{
										int num54;
										int num55;
										if (array2[2] != 82)
										{
											num54 = 673360739;
											num55 = num54;
										}
										else
										{
											num54 = 1839398223;
											num55 = num54;
										}
										num8 = num54 ^ ((int)num * -327737786);
										continue;
									}
									case 6u:
										return;
									case 10u:
										array5 = new byte[num10];
										num8 = 211458812;
										continue;
									case 15u:
										flag5 = array10.Length == array9.Length;
										num8 = ((int)num * -1120587837) ^ -805681510;
										continue;
									case 24u:
										goto IL_04e5;
									case 7u:
										num50 += 4;
										num8 = (int)((num * 2019725338) ^ 0x681903C7);
										continue;
									case 5u:
										num51 = 0;
										num8 = (int)((num * 1681777009) ^ 0x3351412D);
										continue;
									case 19u:
										goto IL_052c;
									case 27u:
										array9 = new byte[32];
										num8 = ((int)num * -418103341) ^ -439877295;
										continue;
									case 20u:
										rijndaelManaged = new RijndaelManaged();
										rijndaelManaged.KeySize = 256;
										num8 = 511118679;
										continue;
									case 0u:
										Buffer.BlockCopy(array2, num50, array5, 0, num10);
										num8 = (int)((num * 1292973811) ^ 0x4EB3C1BA);
										continue;
									case 18u:
									{
										int num60;
										int num61;
										if (array2[0] == 86)
										{
											num60 = -1770862450;
											num61 = num60;
										}
										else
										{
											num60 = -57005592;
											num61 = num60;
										}
										num8 = num60 ^ (int)(num * 943826207);
										continue;
									}
									case 3u:
										goto IL_05c3;
									case 36u:
										goto end_IL_02bc;
									case 30u:
										num10 = BitConverter.ToInt32(array2, num50);
										num8 = ((int)num * -243773787) ^ 0x6CC682A0;
										continue;
									case 13u:
										array10 = hMACSHA.ComputeHash(_Ck(array3, array5));
										num8 = ((int)num * -460882488) ^ 0x797F11BB;
										continue;
									case 12u:
									{
										int num56;
										int num57;
										if (num50 + num10 > array2.Length)
										{
											num56 = 1579764391;
											num57 = num56;
										}
										else
										{
											num56 = 1825483943;
											num57 = num56;
										}
										num8 = num56 ^ ((int)num * -440331801);
										continue;
									}
									case 1u:
										flag5 = false;
										num8 = (int)(num * 454690940) ^ -406617366;
										continue;
									case 31u:
									{
										int num52;
										int num53;
										if (num10 > 0)
										{
											num52 = 1977727096;
											num53 = num52;
										}
										else
										{
											num52 = 261293697;
											num53 = num52;
										}
										num8 = num52 ^ (int)(num * 1537226197);
										continue;
									}
									case 4u:
										Buffer.BlockCopy(array2, num50, array9, 0, 32);
										num8 = (int)(num * 1351032856) ^ -644850232;
										continue;
									case 17u:
										array3 = new byte[16];
										num8 = (int)(num * 435671777) ^ -1865358446;
										continue;
									case 21u:
										_8G = "核心资源长度不对";
										num8 = 1999912048;
										continue;
									case 14u:
										hMACSHA = new HMACSHA256(_Fc("auth"));
										num8 = 567344872;
										continue;
									case 35u:
										num51++;
										num8 = 1668369706;
										continue;
									case 22u:
										num50 += 32;
										num8 = (int)((num * 1446668635) ^ 0x4C4B3481);
										continue;
									case 34u:
										Buffer.BlockCopy(array2, num50, array3, 0, 16);
										num50 += 16;
										num8 = ((int)num * -643921460) ^ -993274469;
										continue;
									default:
										{
											rijndaelManaged.IV = array3;
											ICryptoTransform cryptoTransform = rijndaelManaged.CreateDecryptor();
											try
											{
												array4 = cryptoTransform.TransformFinalBlock(array5, 0, array5.Length);
											}
											finally
											{
												if (cryptoTransform != null)
												{
													while (true)
													{
														IL_078e:
														int num9 = 1136578149;
														while (true)
														{
															switch ((num = (uint)(num9 ^ 0x11C3D4B8)) % 3)
															{
															case 0u:
																break;
															default:
																goto end_IL_0793;
															case 1u:
																goto IL_07b1;
															case 2u:
																goto end_IL_0793;
															}
															goto IL_078e;
															IL_07b1:
															cryptoTransform.Dispose();
															num9 = (int)((num * 300819347) ^ 0x127F68FD);
															continue;
															end_IL_0793:
															break;
														}
														break;
													}
												}
											}
											if (array4.Length >= 8)
											{
												goto IL_07d3;
											}
											goto IL_0bed;
										}
										IL_0bed:
										_8G = "核心资源内容不对";
										num11 = 1241317580;
										goto IL_07d8;
										IL_07d8:
										while (true)
										{
											switch ((num = (uint)(num11 ^ 0x11C3D4B8)) % 48)
											{
											case 3u:
												break;
											default:
												return;
											case 15u:
												num15 += 4;
												num11 = ((int)num * -1369883819) ^ -995919908;
												continue;
											case 40u:
												num16 = BitConverter.ToUInt16(array4, num15);
												num15 += 2;
												num11 = 1462334268;
												continue;
											case 2u:
											{
												int num26;
												int num27;
												if (flag)
												{
													num26 = 753974728;
													num27 = num26;
												}
												else
												{
													num26 = 1052705934;
													num27 = num26;
												}
												num11 = num26 ^ (int)(num * 419908808);
												continue;
											}
											case 39u:
												flag4 = true;
												num11 = (int)((num * 786296527) ^ 0x1BD369B0);
												continue;
											case 29u:
												array6 = array8;
												num11 = (int)(num * 1105037480) ^ -2031068879;
												continue;
											case 33u:
												dictionary[key] = array6;
												num11 = 1169539554;
												continue;
											case 12u:
												flag3 = true;
												num11 = (int)(num * 2128746044) ^ -1501221299;
												continue;
											case 46u:
												num11 = ((int)num * -139567993) ^ -1477817981;
												continue;
											case 1u:
											{
												int num40;
												int num41;
												if (num15 + 6 > array4.Length)
												{
													num40 = -1500392699;
													num41 = num40;
												}
												else
												{
													num40 = -17307815;
													num41 = num40;
												}
												num11 = num40 ^ ((int)num * -1406758279);
												continue;
											}
											case 13u:
											{
												int num24;
												int num25;
												if (array4[1] != 67)
												{
													num24 = 596100986;
													num25 = num24;
												}
												else
												{
													num24 = 1394145634;
													num25 = num24;
												}
												num11 = num24 ^ (int)(num * 1183473546);
												continue;
											}
											case 6u:
												num28 = BitConverter.ToInt32(array4, 4);
												dictionary = new Dictionary<string, byte[]>();
												num11 = (int)(num * 2062596453) ^ -342384605;
												continue;
											case 28u:
											{
												int num44;
												int num45;
												if (!flag2)
												{
													num44 = -1417749912;
													num45 = num44;
												}
												else
												{
													num44 = -1875122431;
													num45 = num44;
												}
												num11 = num44 ^ ((int)num * -1108400931);
												continue;
											}
											case 7u:
											{
												int num36;
												int num37;
												if (num17 == 1)
												{
													num36 = 321361691;
													num37 = num36;
												}
												else
												{
													num36 = 1534306381;
													num37 = num36;
												}
												num11 = num36 ^ ((int)num * -429217940);
												continue;
											}
											case 30u:
												goto IL_0a21;
											case 23u:
												num35 = 0;
												num11 = ((int)num * -428863072) ^ 0x339EFF46;
												continue;
											case 27u:
											{
												int num31;
												int num32;
												if (!flag)
												{
													num31 = 169623597;
													num32 = num31;
												}
												else
												{
													num31 = 193216523;
													num32 = num31;
												}
												num11 = num31 ^ ((int)num * -81413060);
												continue;
											}
											case 34u:
											{
												int num20;
												int num21;
												if (array4[0] == 86)
												{
													num20 = -441551543;
													num21 = num20;
												}
												else
												{
													num20 = -1969952300;
													num21 = num20;
												}
												num11 = num20 ^ (int)(num * 719972278);
												continue;
											}
											case 21u:
												num15 = 8;
												array7 = null;
												num11 = (int)((num * 1777751211) ^ 0x317055FC);
												continue;
											case 37u:
												_gh = dictionary;
												num11 = 1979362929;
												continue;
											case 25u:
												flag = array4[3] == 50;
												num11 = 36854494;
												continue;
											case 22u:
												num14 = BitConverter.ToInt32(array4, num15);
												num11 = 961007175;
												continue;
											case 14u:
												flag2 = true;
												num11 = 1223559365;
												continue;
											case 10u:
												num35++;
												num11 = 846148817;
												continue;
											case 47u:
											{
												int num42;
												int num43;
												if (num14 >= 0)
												{
													num42 = 140268014;
													num43 = num42;
												}
												else
												{
													num42 = 1397321993;
													num43 = num42;
												}
												num11 = num42 ^ ((int)num * -1427193941);
												continue;
											}
											case 18u:
												_8G = "核心资源要激活过才解得开 —— 输一次卡密激活就行 (联网一次)。";
												num11 = 1169539554;
												continue;
											case 11u:
												num17 = array4[num15];
												num15++;
												num11 = (int)((num * 538034676) ^ 0x619F0162);
												continue;
											case 32u:
												array6 = new byte[num14];
												num11 = ((int)num * -76223637) ^ 0x1DC0CC0E;
												continue;
											case 35u:
												flag3 = false;
												flag4 = false;
												num11 = ((int)num * -368757566) ^ 0x4C86F911;
												continue;
											case 45u:
												num15 += num14;
												num11 = (int)(num * 1656424484) ^ -58184313;
												continue;
											case 20u:
												goto IL_0bad;
											case 19u:
											{
												int num38;
												int num39;
												if (num15 + num14 > array4.Length)
												{
													num38 = 68788360;
													num39 = num38;
												}
												else
												{
													num38 = 1167106060;
													num39 = num38;
												}
												num11 = num38 ^ (int)(num * 631835308);
												continue;
											}
											case 0u:
												goto IL_0bed;
											case 8u:
											{
												int num33;
												int num34;
												if (array4[2] != 82)
												{
													num33 = 1248045664;
													num34 = num33;
												}
												else
												{
													num33 = 2145009928;
													num34 = num33;
												}
												num11 = num33 ^ (int)(num * 1164450857);
												continue;
											}
											case 31u:
												flag2 = false;
												num11 = (int)(num * 886558028) ^ -389087397;
												continue;
											case 17u:
											{
												int num29;
												int num30;
												if (flag3)
												{
													num29 = -1715119610;
													num30 = num29;
												}
												else
												{
													num29 = -1353349052;
													num30 = num29;
												}
												num11 = num29 ^ (int)(num * 533290560);
												continue;
											}
											case 42u:
												_8G = "核心资源解不开 (" + text2 + ") —— 授权数据和这台机器对不上。";
												num11 = 1169539554;
												continue;
											case 24u:
											{
												int num22;
												int num23;
												if (array4[3] != 50)
												{
													num22 = -1966325608;
													num23 = num22;
												}
												else
												{
													num22 = -1880479807;
													num23 = num22;
												}
												num11 = num22 ^ (int)(num * 691707552);
												continue;
											}
											case 26u:
												_8G = "核心资源要激活过才解得开。";
												num11 = 1491709229;
												continue;
											case 41u:
												goto IL_0cc2;
											case 43u:
												goto IL_0cdc;
											case 5u:
												array7 = _dj._Lf();
												num11 = ((int)num * -739877166) ^ -1253550692;
												continue;
											case 16u:
											{
												int num18;
												int num19;
												if (num15 + 5 <= array4.Length)
												{
													num18 = -1800005197;
													num19 = num18;
												}
												else
												{
													num18 = -1633727828;
													num19 = num18;
												}
												num11 = num18 ^ (int)(num * 1233917181);
												continue;
											}
											case 36u:
												key = Encoding.UTF8.GetString(array4, num15, num16);
												num15 += num16;
												num17 = 0;
												num11 = ((int)num * -863900618) ^ -785933102;
												continue;
											case 4u:
												return;
											case 38u:
												Buffer.BlockCopy(array4, num15, array6, 0, num14);
												num11 = ((int)num * -505587491) ^ -2059179973;
												continue;
											case 44u:
											{
												int num12;
												int num13;
												if (_8G.Length == 0)
												{
													num12 = -42029778;
													num13 = num12;
												}
												else
												{
													num12 = -552483967;
													num13 = num12;
												}
												num11 = num12 ^ (int)(num * 592195221);
												continue;
											}
											case 9u:
												return;
											}
											break;
											IL_0cdc:
											array8 = _7K(array6, array7, out text2);
											int num46;
											if (array8 != null)
											{
												num11 = 1726886134;
												num46 = num11;
											}
											else
											{
												num11 = 669323346;
												num46 = num11;
											}
											continue;
											IL_0bad:
											int num47;
											if (!flag4)
											{
												num11 = 1491709229;
												num47 = num11;
											}
											else
											{
												num11 = 301334180;
												num47 = num11;
											}
											continue;
											IL_0a21:
											int num48;
											if (array7 != null)
											{
												num11 = 1717854675;
												num48 = num11;
											}
											else
											{
												num11 = 99939098;
												num48 = num11;
											}
											continue;
											IL_0cc2:
											int num49;
											if (num35 < num28)
											{
												num11 = 1514046953;
												num49 = num11;
											}
											else
											{
												num11 = 1202745932;
												num49 = num11;
											}
										}
										goto IL_07d3;
										IL_07d3:
										num11 = 1745153770;
										goto IL_07d8;
									}
									break;
									IL_05c3:
									int num66;
									if (array10[num51] != array9[num51])
									{
										num8 = 2008960528;
										num66 = num8;
									}
									else
									{
										num8 = 427797386;
										num66 = num8;
									}
									continue;
									IL_052c:
									int num67;
									if (flag5)
									{
										num8 = 406382633;
										num67 = num8;
									}
									else
									{
										num8 = 2087306563;
										num67 = num8;
									}
									continue;
									IL_04e5:
									int num68;
									if (flag5)
									{
										num8 = 1746402082;
										num68 = num8;
									}
									else
									{
										num8 = 319105719;
										num68 = num8;
									}
								}
								continue;
								end_IL_02bc:
								break;
							}
						}
						_8G = "核心资源头不对 —— 被改动过 (非官方构建)。";
						return;
					}
					}
					break;
				}
			}
		}
		catch (Exception ex)
		{
			_8G = "读核心资源失败: " + ex.Message;
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static byte[] _cb(string P_0)
	{
		if (!_cl(out var text))
		{
			while (true)
			{
				int num = 609293560;
				while (true)
				{
					uint num2;
					switch ((num2 = (uint)(num ^ 0x74F3AA9B)) % 4)
					{
					case 0u:
						break;
					case 3u:
						_Rc();
						num = ((int)num2 * -1494795720) ^ -333380626;
						continue;
					case 1u:
						_8G = "没有有效授权 —— 核心资源不解锁 (" + text + ")";
						return null;
					default:
						goto end_IL_0009;
					}
					break;
				}
				continue;
				end_IL_0009:
				break;
			}
		}
		return _Fi(P_0);
	}

	private static byte[] _Fi(string P_0)
	{
		_Rc();
		byte[] value = default;
		while (true)
		{
			int num = -440588273;
			while (true)
			{
				uint num2;
				switch ((num2 = (uint)(num ^ -689624797)) % 6)
				{
				case 0u:
					break;
				case 4u:
				{
					int num4;
					int num5;
					if (_gh != null)
					{
						num4 = -538668476;
						num5 = num4;
					}
					else
					{
						num4 = -579799350;
						num5 = num4;
					}
					num = num4 ^ ((int)num2 * -1683056741);
					continue;
				}
				case 1u:
					return null;
				case 3u:
				{
					int num3;
					if (_gh.TryGetValue(P_0, out value))
					{
						num = -86336929;
						num3 = num;
					}
					else
					{
						num = -429342172;
						num3 = num;
					}
					continue;
				}
				case 5u:
					return null;
				default:
					return value;
				}
				break;
			}
		}
	}

	public static string _D(string P_0)
	{
		if (!_Nb())
		{
			while (true)
			{
				uint num;
				switch ((num = 1835241158u) % 3)
				{
				case 0u:
					continue;
				case 2u:
					return null;
				}
				break;
			}
		}
		return _gi(P_0);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static string _gi(string P_0)
	{
		byte[] array = _Fi("cfg");
		if (array == null)
		{
			goto IL_0011;
		}
		goto IL_006a;
		IL_0011:
		int num = -821615698;
		goto IL_0016;
		IL_0016:
		int num3 = default;
		string[] array2 = default;
		int num6 = default;
		while (true)
		{
			uint num2;
			switch ((num2 = (uint)(num ^ -315870522)) % 11)
			{
			case 7u:
				break;
			case 5u:
				num3 = array2[num6].IndexOf('=');
				num = -2124875378;
				continue;
			case 4u:
				goto IL_006a;
			case 9u:
				num = (int)((num2 * 2142031282) ^ 0xCE06E40);
				continue;
			case 6u:
				num6++;
				num = -702536802;
				continue;
			case 8u:
				return null;
			case 2u:
				return array2[num6].Substring(num3 + 1);
			case 1u:
			{
				int num7;
				int num8;
				if (array2[num6].Substring(0, num3).Trim() == P_0)
				{
					num7 = -1970513221;
					num8 = num7;
				}
				else
				{
					num7 = -1482675626;
					num8 = num7;
				}
				num = num7 ^ ((int)num2 * -1159109941);
				continue;
			}
			case 3u:
				goto IL_0135;
			case 10u:
			{
				int num4;
				int num5;
				if (num3 > 0)
				{
					num4 = -57551612;
					num5 = num4;
				}
				else
				{
					num4 = -2111959696;
					num5 = num4;
				}
				num = num4 ^ (int)(num2 * 536007337);
				continue;
			}
			default:
				return null;
			}
			break;
			IL_0135:
			int num9;
			if (num6 < array2.Length)
			{
				num = -2082574539;
				num9 = num;
			}
			else
			{
				num = -1873812808;
				num9 = num;
			}
		}
		goto IL_0011;
		IL_006a:
		array2 = Encoding.UTF8.GetString(array).Replace("\r\n", "\n").Split('\n');
		num6 = 0;
		num = -577659455;
		goto IL_0016;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static string _qc()
	{
		_Rc();
		if (_gh == null)
		{
			goto IL_000c;
		}
		goto IL_006c;
		IL_000c:
		int num = -1542073407;
		goto IL_0011;
		IL_0011:
		string text = default;
		object[] array = default;
		while (true)
		{
			uint num2;
			switch ((num2 = (uint)(num ^ -75739947)) % 10)
			{
			case 9u:
				break;
			case 5u:
				return "已加密 · 未解锁: " + text + " (V87-20261226-R1)";
			case 8u:
				goto IL_006c;
			case 4u:
				return "非官方构建 (" + _8G + ")";
			case 2u:
				array[4] = " 字节 + 常量表) · V87-20261226-R1";
				num = -1319290443;
				continue;
			case 6u:
				array[3] = ((_cb("dl.js") != null) ? _cb("dl.js").Length : 0);
				num = -502141753;
				continue;
			case 1u:
				array[2] = " KB + dl.js ";
				num = -731883607;
				continue;
			case 7u:
				array = new object[5] { "已加密 (locres ", null, null, null, null };
				num = -1874356844;
				continue;
			case 3u:
				array[1] = ((_cb("locres") != null) ? (_cb("locres").Length / 1024) : 0);
				num = -2098194152;
				continue;
			default:
				return string.Concat(array);
			}
			break;
		}
		goto IL_000c;
		IL_006c:
		int num3;
		if (!_cl(out text))
		{
			num = -418227984;
			num3 = num;
		}
		else
		{
			num = -534873520;
			num3 = num;
		}
		goto IL_0011;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static void _6K(string P_0)
	{
		try
		{
			string text = Path.Combine(_1H(), "sdk");
			string[] array2 = default;
			int num4 = default;
			while (true)
			{
				int num = -964040202;
				while (true)
				{
					uint num2;
					switch ((num2 = (uint)(num ^ -622775005)) % 3)
					{
					case 0u:
						break;
					default:
						return;
					case 1u:
					{
						if (!Directory.Exists(text))
						{
							goto IL_003e;
						}
						try
						{
							if (Path.GetFullPath(text).TrimEnd('\\') == Path.GetFullPath(P_0).TrimEnd('\\'))
							{
								while (true)
								{
									switch ((num2 = 582416332u) % 3)
									{
									case 0u:
										break;
									default:
										goto end_IL_0090;
									case 1u:
										return;
									case 2u:
										goto end_IL_0090;
									}
									continue;
									end_IL_0090:
									break;
								}
							}
						}
						catch
						{
						}
						string[] array = new string[3]
						{
							_pd._gM,
							null,
							null
						};
						while (true)
						{
							int num3 = -1701023676;
							while (true)
							{
								switch ((num2 = (uint)(num3 ^ -622775005)) % 6)
								{
								case 3u:
									break;
								case 1u:
									array[1] = _pd._Rf;
									array[2] = "dl.js";
									num3 = -1450993609;
									continue;
								case 4u:
									array2 = array;
									num3 = (int)(num2 * 1126234573) ^ -1998623003;
									continue;
								case 0u:
									num4 = 0;
									num3 = (int)(num2 * 1165624059) ^ -464147352;
									continue;
								default:
								{
									string text2 = Path.Combine(text, array2[num4]);
									string text3 = Path.Combine(P_0, array2[num4]);
									try
									{
										if (File.Exists(text2))
										{
											goto IL_01bb;
										}
										while (true)
										{
											switch ((num2 = 1209426350u) % 3)
											{
											case 0u:
												continue;
											case 2u:
												goto end_IL_0183;
											}
											goto IL_01bb;
											continue;
											end_IL_0183:
											break;
										}
										goto end_IL_017b;
										IL_01bb:
										bool flag = false;
										try
										{
											if (File.Exists(text3))
											{
												goto IL_01c7;
											}
											int num5 = 0;
											goto IL_0206;
											IL_0206:
											flag = (byte)num5 != 0;
											int num6 = -510672441;
											goto IL_01cc;
											IL_01c7:
											num6 = -1990352096;
											goto IL_01cc;
											IL_01cc:
											switch ((num2 = (uint)(num6 ^ -622775005)) % 3)
											{
											case 0u:
												break;
											default:
												goto end_IL_01be;
											case 1u:
												goto IL_01ea;
											case 2u:
												goto end_IL_01be;
											}
											goto IL_01c7;
											IL_01ea:
											num5 = ((new FileInfo(text3).Length == new FileInfo(text2).Length) ? 1 : 0);
											goto IL_0206;
											end_IL_01be:;
										}
										catch
										{
										}
										if (!flag)
										{
											try
											{
												if (File.Exists(text3))
												{
													while (true)
													{
														IL_0221:
														int num7 = -1530931337;
														while (true)
														{
															switch ((num2 = (uint)(num7 ^ -622775005)) % 3)
															{
															case 0u:
																break;
															default:
																goto end_IL_0226;
															case 2u:
																goto IL_0244;
															case 1u:
																goto end_IL_0226;
															}
															goto IL_0221;
															IL_0244:
															_KD(text3, false);
															File.Delete(text3);
															num7 = ((int)num2 * -201679921) ^ -2006144624;
															continue;
															end_IL_0226:
															break;
														}
														break;
													}
												}
											}
											catch
											{
											}
											try
											{
												File.Copy(text2, text3, overwrite: true);
											}
											catch
											{
											}
										}
										end_IL_017b:;
									}
									catch
									{
									}
									num4++;
									goto case 5u;
								}
								case 5u:
									if (num4 >= array2.Length)
									{
										try
										{
											Directory.Delete(text, recursive: true);
											return;
										}
										catch
										{
											return;
										}
									}
									goto default;
								}
								break;
							}
						}
					}
					case 2u:
						return;
					}
					break;
					IL_003e:
					num = ((int)num2 * -283883125) ^ -1853504805;
				}
			}
		}
		catch
		{
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static bool _Nl(string P_0, out string P_1)
	{
		P_1 = null;
		bool result3 = default;
		try
		{
			string text = _dj._rm(out var text2);
			int num15 = default;
			string[] array3 = default;
			string text8 = default;
			string text10 = default;
			int num8 = default;
			int num22 = default;
			string text6 = default;
			string[] array = default;
			string text11 = default;
			long result = default;
			long result2 = default;
			string text5 = default;
			string text9 = default;
			while (true)
			{
				IL_000b:
				int num = 1006480613;
				while (true)
				{
					string text4;
					byte[] array2;
					string text7;
					int num11;
					int num12;
					int num23;
					uint num2;
					switch ((num2 = (uint)(num ^ 0x33FC5C42)) % 35)
					{
					case 28u:
						break;
					case 34u:
					{
						int num16;
						if (num15 >= array3.Length)
						{
							num = 1815575111;
							num16 = num;
						}
						else
						{
							num = 2144310640;
							num16 = num;
						}
						continue;
					}
					case 10u:
						P_1 = "配音引擎清单已过期";
						result3 = false;
						num = 168957964;
						continue;
					case 33u:
					{
						int num13;
						int num14;
						if (text8 == null)
						{
							num13 = 1851792894;
							num14 = num13;
						}
						else
						{
							num13 = 2072060699;
							num14 = num13;
						}
						num = num13 ^ ((int)num2 * -2146140619);
						continue;
					}
					case 31u:
					{
						int num28;
						int num29;
						if (text == null)
						{
							num28 = -2143588568;
							num29 = num28;
						}
						else
						{
							num28 = -1842904453;
							num29 = num28;
						}
						num = num28 ^ (int)(num2 * 982310420);
						continue;
					}
					case 14u:
					{
						int num39;
						int num40;
						if (!_PC._sB(text10))
						{
							num39 = 1549544863;
							num40 = num39;
						}
						else
						{
							num39 = 2111890041;
							num40 = num39;
						}
						num = num39 ^ (int)(num2 * 56131983);
						continue;
					}
					case 32u:
						num8 = 0;
						num22 = 0;
						goto IL_07c1;
					case 5u:
						P_1 = "配音引擎清单下载失败 (" + (text2 ?? "服务器未授权") + ")";
						num = 1342484258;
						continue;
					case 12u:
						text6 = array[1].ToLowerInvariant();
						num = 1462331986;
						continue;
					case 9u:
					{
						int num33;
						int num34;
						if (_PC._nC(text11, text8))
						{
							num33 = 1253440641;
							num34 = num33;
						}
						else
						{
							num33 = 1811500130;
							num34 = num33;
						}
						num = num33 ^ ((int)num2 * -1939440889);
						continue;
					}
					case 16u:
						num15++;
						num = 1549032286;
						continue;
					case 13u:
					{
						int num26;
						int num27;
						if (text10 != null)
						{
							num26 = 1359743077;
							num27 = num26;
						}
						else
						{
							num26 = 1879108243;
							num27 = num26;
						}
						num = num26 ^ ((int)num2 * -1718134376);
						continue;
					}
					case 23u:
						result = 0L;
						num = ((int)num2 * -700676983) ^ -1377042472;
						continue;
					case 21u:
					{
						int num20;
						int num21;
						if (result2 > 0)
						{
							num20 = -1148001173;
							num21 = num20;
						}
						else
						{
							num20 = -50077727;
							num21 = num20;
						}
						num = num20 ^ ((int)num2 * -1926773320);
						continue;
					}
					case 22u:
					{
						int num9;
						int num10;
						if (result2 >= DateTimeOffset.UtcNow.ToUnixTimeMilliseconds())
						{
							num9 = 472522534;
							num10 = num9;
						}
						else
						{
							num9 = 1313673416;
							num10 = num9;
						}
						num = num9 ^ (int)(num2 * 1909986831);
						continue;
					}
					case 18u:
						text10 = _dj._1A(text);
						text11 = _dj._pF(text);
						text8 = _dj._yC(text);
						num = 374488509;
						continue;
					case 1u:
						goto end_IL_0010;
					case 26u:
					{
						int num37;
						int num38;
						if (!(text5 != _pd._gM))
						{
							num37 = -459967548;
							num38 = num37;
						}
						else
						{
							num37 = -928418428;
							num38 = num37;
						}
						num = num37 ^ (int)(num2 * 2131164570);
						continue;
					}
					case 15u:
					{
						int num32;
						if (text.IndexOf("\"code\":0") >= 0)
						{
							num = 1603330436;
							num32 = num;
						}
						else
						{
							num = 1074851876;
							num32 = num;
						}
						continue;
					}
					case 8u:
						P_1 = "配音引擎清单验签失败";
						num = 378338510;
						continue;
					case 29u:
						num15 = 0;
						num = (int)(num2 * 598969211) ^ -2131077264;
						continue;
					case 4u:
					{
						int num30;
						int num31;
						if (text11 == null)
						{
							num30 = 1201903209;
							num31 = num30;
						}
						else
						{
							num30 = 1584744257;
							num31 = num30;
						}
						num = num30 ^ ((int)num2 * -927759922);
						continue;
					}
					case 3u:
					{
						text9 = array3[num15].Trim();
						int num25;
						if (text9.StartsWith("exp="))
						{
							num = 1012539948;
							num25 = num;
						}
						else
						{
							num = 938747256;
							num25 = num;
						}
						continue;
					}
					case 19u:
						result3 = false;
						goto end_IL_0010;
					case 7u:
						text5 = array[0];
						num = ((int)num2 * -1162800856) ^ -1195073289;
						continue;
					case 11u:
						result3 = false;
						num = (int)((num2 * 1810380373) ^ 0x5E69E88E);
						continue;
					case 24u:
						result2 = 0L;
						array3 = text10.Split('\n');
						num = 10093160;
						continue;
					case 0u:
						array = array3[num22].Trim().Split('|');
						if (array.Length == 4)
						{
							num = 257611784;
							continue;
						}
						goto IL_076a;
					case 20u:
						goto end_IL_0010;
					case 17u:
						if (!(text5 != "upd.js"))
						{
							num = 2098832006;
							continue;
						}
						goto IL_076a;
					case 6u:
					{
						int num24;
						if (!(text5 != "dl.js"))
						{
							num = 2098832006;
							num24 = num;
						}
						else
						{
							num = 1608727756;
							num24 = num;
						}
						continue;
					}
					case 25u:
					{
						int num18;
						int num19;
						if (!(text5 != _pd._Rf))
						{
							num18 = -1727304670;
							num19 = num18;
						}
						else
						{
							num18 = -1419173530;
							num19 = num18;
						}
						num = num18 ^ ((int)num2 * -1590905719);
						continue;
					}
					case 30u:
						long.TryParse(array[2], out result);
						num = ((int)num2 * -1340359922) ^ -2060478603;
						continue;
					case 2u:
						long.TryParse(text9.Substring(4), out result2);
						num = (int)((num2 * 105813007) ^ 0x72A9250A);
						continue;
					default:
						{
							string text3 = array[3];
							text4 = Path.Combine(P_0, text5);
							try
							{
								if (File.Exists(text4))
								{
									while (true)
									{
										IL_04ef:
										int num3 = 899698315;
										while (true)
										{
											switch ((num2 = (uint)(num3 ^ 0x33FC5C42)) % 6)
											{
											case 0u:
												break;
											default:
												goto end_IL_04f4;
											case 1u:
												num8++;
												num3 = ((int)num2 * -633061219) ^ 0x2CACAF35;
												continue;
											case 3u:
											{
												int num6;
												int num7;
												if (!(_WD(File.ReadAllBytes(text4)) == text6))
												{
													num6 = -1660281264;
													num7 = num6;
												}
												else
												{
													num6 = -608021947;
													num7 = num6;
												}
												num3 = num6 ^ (int)(num2 * 1718460346);
												continue;
											}
											case 5u:
											{
												int num4;
												int num5;
												if (new FileInfo(text4).Length != result)
												{
													num4 = 1368897896;
													num5 = num4;
												}
												else
												{
													num4 = 222487589;
													num5 = num4;
												}
												num3 = num4 ^ (int)(num2 * 122933690);
												continue;
											}
											case 2u:
												goto end_IL_04f4;
											case 4u:
												goto IL_076a;
											}
											goto IL_04ef;
											continue;
											end_IL_04f4:
											break;
										}
										break;
									}
								}
							}
							catch
							{
							}
							array2 = _dj._KB(text3, out text7);
							if (array2 == null)
							{
								goto IL_05bf;
							}
							goto IL_0613;
						}
						IL_0613:
						if (array2.Length == result)
						{
							num11 = 517947530;
							num12 = num11;
						}
						else
						{
							num11 = 1073584684;
							num12 = num11;
						}
						goto IL_05c4;
						IL_05c4:
						while (true)
						{
							switch ((num2 = (uint)(num11 ^ 0x33FC5C42)) % 9)
							{
							case 6u:
								break;
							default:
								goto end_IL_0010;
							case 0u:
								goto end_IL_0010;
							case 4u:
								goto IL_0613;
							case 7u:
								P_1 = "下载 " + text5 + " 失败 (" + text7 + ")";
								num11 = 1448096324;
								continue;
							case 5u:
								result3 = false;
								num11 = (int)((num2 * 91453382) ^ 0x2FF4ACB7);
								continue;
							case 1u:
								result3 = false;
								num11 = (int)((num2 * 115336117) ^ 0x7DE02B58);
								continue;
							case 8u:
								goto IL_06a4;
							case 3u:
								P_1 = text5 + " 校验失败";
								num11 = 2058449046;
								continue;
							case 2u:
								goto end_IL_0010;
							}
							break;
							IL_06a4:
							if (_WD(array2) != text6)
							{
								num11 = (int)((num2 * 1261977483) ^ 0x361842B4);
								continue;
							}
							goto IL_06e7;
						}
						goto IL_05bf;
						IL_06e7:
						try
						{
							if (File.Exists(text4))
							{
								try
								{
									_KD(text4, false);
								}
								catch
								{
								}
								File.Delete(text4);
								goto IL_0705;
							}
							goto IL_0728;
							IL_070a:
							int num17;
							switch ((num2 = (uint)(num17 ^ 0x33FC5C42)) % 3)
							{
							case 2u:
								break;
							case 1u:
								goto IL_0728;
							default:
								num8++;
								goto end_IL_06e7;
							}
							goto IL_0705;
							IL_0728:
							File.WriteAllBytes(text4, array2);
							num17 = 1432833735;
							goto IL_070a;
							IL_0705:
							num17 = 141578550;
							goto IL_070a;
							end_IL_06e7:;
						}
						catch (Exception ex)
						{
							P_1 = "写入 " + text5 + " 失败: " + ex.Message;
							result3 = false;
							goto end_IL_0010;
						}
						goto IL_076a;
						IL_05bf:
						num11 = 1132652266;
						goto IL_05c4;
						IL_07c1:
						if (num22 < array3.Length)
						{
							goto case 0u;
						}
						num23 = 692570252;
						goto IL_0775;
						IL_076a:
						num22++;
						goto IL_0770;
						IL_0775:
						while (true)
						{
							switch ((num2 = (uint)(num23 ^ 0x33FC5C42)) % 7)
							{
							case 4u:
								break;
							default:
								goto end_IL_0010;
							case 5u:
								P_1 = "配音引擎清单不完整";
								result3 = false;
								num23 = 712490021;
								continue;
							case 3u:
								result3 = true;
								num23 = 831145364;
								continue;
							case 2u:
								goto IL_07c1;
							case 1u:
							{
								int num35;
								int num36;
								if (num8 >= 4)
								{
									num35 = 1232500219;
									num36 = num35;
								}
								else
								{
									num35 = 493371253;
									num36 = num35;
								}
								num23 = num35 ^ (int)(num2 * 2045498081);
								continue;
							}
							case 0u:
								goto end_IL_0010;
							case 6u:
								goto end_IL_0010;
							}
							break;
						}
						goto IL_0770;
						IL_0770:
						num23 = 702302529;
						goto IL_0775;
					}
					goto IL_000b;
					continue;
					end_IL_0010:
					break;
				}
				break;
			}
		}
		catch (Exception ex2)
		{
			P_1 = "配音引擎云下发失败: " + ex2.Message;
			while (true)
			{
				IL_0824:
				int num41 = 1828288179;
				while (true)
				{
					uint num2;
					switch ((num2 = (uint)(num41 ^ 0x33FC5C42)) % 3)
					{
					case 0u:
						break;
					default:
						goto end_IL_0829;
					case 2u:
						goto IL_0847;
					case 1u:
						goto end_IL_0829;
					}
					goto IL_0824;
					IL_0847:
					result3 = false;
					num41 = ((int)num2 * -1843396386) ^ 0x685D0A60;
					continue;
					end_IL_0829:
					break;
				}
				break;
			}
		}
		return result3;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static bool _JC(out string P_0, out string P_1)
	{
		if (!_dj._OF("voice"))
		{
			while (true)
			{
				int num = 197668285;
				while (true)
				{
					uint num2;
					switch ((num2 = (uint)(num ^ 0x5B1C0549)) % 5)
					{
					case 2u:
						break;
					case 1u:
						P_0 = null;
						num = ((int)num2 * -128630381) ^ 0x1714FAB5;
						continue;
					case 0u:
						P_1 = "需要联网验证卡密后才能修改或下载配音 (服务器未授权)";
						num = 2049957315;
						continue;
					case 3u:
						return false;
					default:
						goto end_IL_000f;
					}
					break;
				}
				continue;
				end_IL_000f:
				break;
			}
		}
		P_1 = "";
		P_0 = _OL();
		bool result = default;
		try
		{
			if (!Directory.Exists(P_0))
			{
				while (true)
				{
					IL_0087:
					int num3 = 1687700584;
					while (true)
					{
						uint num2;
						switch ((num2 = (uint)(num3 ^ 0x5B1C0549)) % 3)
						{
						case 0u:
							break;
						default:
							goto end_IL_008c;
						case 2u:
							goto IL_00aa;
						case 1u:
							goto end_IL_008c;
						}
						goto IL_0087;
						IL_00aa:
						Directory.CreateDirectory(P_0);
						num3 = (int)((num2 * 798001487) ^ 0x69BD84A8);
						continue;
						end_IL_008c:
						break;
					}
					break;
				}
			}
		}
		catch
		{
			try
			{
				P_0 = Path.Combine(Path.GetTempPath(), "ACLOS-VoiceReplacer\\sdk");
				while (true)
				{
					IL_00dc:
					int num4 = 1002671746;
					while (true)
					{
						uint num2;
						switch ((num2 = (uint)(num4 ^ 0x5B1C0549)) % 4)
						{
						case 0u:
							break;
						default:
							goto end_IL_00e1;
						case 3u:
						{
							int num5;
							int num6;
							if (Directory.Exists(P_0))
							{
								num5 = -1918021755;
								num6 = num5;
							}
							else
							{
								num5 = -1787431802;
								num6 = num5;
							}
							num4 = num5 ^ ((int)num2 * -2129858102);
							continue;
						}
						case 1u:
							Directory.CreateDirectory(P_0);
							num4 = (int)(num2 * 656339336) ^ -1755566557;
							continue;
						case 2u:
							goto end_IL_00e1;
						}
						goto IL_00dc;
						continue;
						end_IL_00e1:
						break;
					}
					break;
				}
				goto end_IL_00c7;
			}
			catch (Exception ex)
			{
				P_1 = "建不了 sdk 目录: " + ex.Message;
				result = false;
			}
			goto IL_08d3;
			end_IL_00c7:;
		}
		_6K(P_0);
		int num10 = default;
		string text = default;
		Assembly executingAssembly = default;
		string[] manifestResourceNames = default;
		string text2 = default;
		string text3 = default;
		byte[] array2 = default;
		while (true)
		{
			int num7 = 48716210;
			while (true)
			{
				uint num2;
				switch ((num2 = (uint)(num7 ^ 0x5B1C0549)) % 14)
				{
				case 11u:
					break;
				case 7u:
					num10 = 0;
					num7 = (int)(num2 * 1871833983) ^ -1846153010;
					continue;
				case 12u:
					P_1 = text;
					num7 = (int)((num2 * 572036123) ^ 0x65A7F59B);
					continue;
				case 10u:
					return false;
				case 9u:
					goto IL_01f5;
				case 6u:
					goto IL_021a;
				case 4u:
					goto IL_024a;
				case 0u:
					executingAssembly = Assembly.GetExecutingAssembly();
					manifestResourceNames = executingAssembly.GetManifestResourceNames();
					num7 = 1185897434;
					continue;
				case 3u:
					goto IL_027f;
				case 1u:
					goto IL_029d;
				case 8u:
					goto IL_02c1;
				case 13u:
				{
					int num8;
					int num9;
					if (!_Nl(P_0, out text))
					{
						num8 = 926467278;
						num9 = num8;
					}
					else
					{
						num8 = 673881050;
						num9 = num8;
					}
					num7 = num8 ^ ((int)num2 * -1862613573);
					continue;
				}
				default:
					goto IL_031f;
				case 2u:
					goto IL_08ac;
				}
				break;
				IL_031f:
				byte[] array = _cb(text2);
				if (array == null)
				{
					try
					{
						if (File.Exists(text3))
						{
							while (true)
							{
								IL_0338:
								int num11 = 871459271;
								while (true)
								{
									switch ((num2 = (uint)(num11 ^ 0x5B1C0549)) % 4)
									{
									case 0u:
										break;
									default:
										goto end_IL_033d;
									case 2u:
										_KD(text3, false);
										num11 = (int)(num2 * 1744827334) ^ -1003059674;
										continue;
									case 3u:
										File.Delete(text3);
										num11 = (int)((num2 * 1095599797) ^ 0x7099B773);
										continue;
									case 1u:
										goto end_IL_033d;
									}
									goto IL_0338;
									continue;
									end_IL_033d:
									break;
								}
								break;
							}
						}
					}
					catch
					{
					}
					P_1 = "核心资源损坏或缺失, 释放不了 " + text3 + " (" + _HK() + ")";
					return false;
				}
				try
				{
					if (File.Exists(text3))
					{
						while (true)
						{
							IL_03e6:
							int num12 = 924189419;
							while (true)
							{
								switch ((num2 = (uint)(num12 ^ 0x5B1C0549)) % 6)
								{
								case 4u:
									break;
								default:
									goto end_IL_03eb;
								case 2u:
								{
									array2 = File.ReadAllBytes(text3);
									int num17;
									int num18;
									if (array2 != null)
									{
										num17 = 1992724972;
										num18 = num17;
									}
									else
									{
										num17 = 318671778;
										num18 = num17;
									}
									num12 = num17 ^ (int)(num2 * 1675237919);
									continue;
								}
								case 5u:
								{
									int num15;
									int num16;
									if (!_JI(array2, array))
									{
										num15 = -1771092604;
										num16 = num15;
									}
									else
									{
										num15 = -1975722691;
										num16 = num15;
									}
									num12 = num15 ^ ((int)num2 * -1429768184);
									continue;
								}
								case 1u:
								{
									int num13;
									int num14;
									if (array2.Length == array.Length)
									{
										num13 = 1933237448;
										num14 = num13;
									}
									else
									{
										num13 = 536768106;
										num14 = num13;
									}
									num12 = num13 ^ (int)(num2 * 1445685410);
									continue;
								}
								case 3u:
									goto end_IL_03eb;
								case 0u:
									goto IL_087f;
								}
								goto IL_03e6;
								continue;
								end_IL_03eb:
								break;
							}
							break;
						}
					}
				}
				catch
				{
				}
				try
				{
					if (File.Exists(text3))
					{
						try
						{
							_KD(text3, false);
						}
						catch
						{
						}
					}
					File.WriteAllBytes(text3, array);
				}
				catch (Exception ex2)
				{
					while (true)
					{
						IL_04cf:
						int num19 = 916083820;
						while (true)
						{
							switch ((num2 = (uint)(num19 ^ 0x5B1C0549)) % 3)
							{
							case 0u:
								break;
							case 1u:
								goto IL_04f2;
							default:
								result = false;
								goto end_IL_04d4;
							}
							goto IL_04cf;
							IL_04f2:
							P_1 = "释放 " + text2 + " 失败: " + ex2.Message;
							num19 = 294166853;
							continue;
							end_IL_04d4:
							break;
						}
						break;
					}
					goto end_IL_0167;
				}
				goto IL_087f;
				IL_0885:
				int num20 = 564756599;
				goto IL_088a;
				IL_088a:
				switch ((num2 = (uint)(num20 ^ 0x5B1C0549)) % 4)
				{
				case 0u:
					break;
				case 2u:
					goto IL_08ac;
				case 1u:
					return true;
				default:
					goto end_IL_0167;
				}
				goto IL_0885;
				IL_027f:
				if (!(text2 == "dl.js"))
				{
					num7 = 952716555;
					continue;
				}
				goto IL_087f;
				IL_024a:
				if (!(text2 == "upd.js"))
				{
					num7 = 1326824890;
					continue;
				}
				goto IL_087f;
				IL_02c1:
				if (text2 == "upd.js")
				{
					num7 = 31976112;
					continue;
				}
				string text4 = null;
				int num21 = 0;
				while (true)
				{
					int num22;
					int num23;
					if (num21 >= manifestResourceNames.Length)
					{
						num22 = 1977132326;
						num23 = num22;
					}
					else
					{
						num22 = 1798193330;
						num23 = num22;
					}
					while (true)
					{
						switch ((num2 = (uint)(num22 ^ 0x5B1C0549)) % 12)
						{
						case 9u:
							num22 = 1798193330;
							continue;
						case 2u:
							break;
						case 0u:
							P_1 = "exe 里没有内嵌 " + text2 + ", 磁盘上也没有 " + text3 + " —— 请整个目录一起复制。";
							num22 = 204316920;
							continue;
						case 7u:
							goto IL_05d7;
						case 3u:
							goto IL_05fd;
						case 1u:
							return false;
						case 10u:
							text4 = manifestResourceNames[num21];
							num22 = 1417999697;
							continue;
						case 5u:
							num21++;
							num22 = 221045047;
							continue;
						case 6u:
							goto IL_064a;
						case 11u:
							goto IL_067e;
						case 8u:
							num22 = ((int)num2 * -1263893974) ^ -47499562;
							continue;
						default:
							goto end_IL_0574;
						}
						break;
						IL_067e:
						if (!File.Exists(text3))
						{
							num22 = ((int)num2 * -849592658) ^ 0x6BF1C68F;
							continue;
						}
						goto IL_087f;
						IL_05d7:
						int num24;
						if (manifestResourceNames[num21] == _pd._gJ(text2))
						{
							num22 = 1734957923;
							num24 = num22;
						}
						else
						{
							num22 = 495180231;
							num24 = num22;
						}
						continue;
						IL_064a:
						int num25;
						if (manifestResourceNames[num21].EndsWith("." + _pd._gJ(text2), StringComparison.OrdinalIgnoreCase))
						{
							num22 = 1734957923;
							num25 = num22;
						}
						else
						{
							num22 = 277066080;
							num25 = num22;
						}
						continue;
						IL_05fd:
						int num26;
						if (text4 == null)
						{
							num22 = 1608155174;
							num26 = num22;
						}
						else
						{
							num22 = 1865767673;
							num26 = num22;
						}
					}
					continue;
					end_IL_0574:
					break;
				}
				Stream manifestResourceStream = executingAssembly.GetManifestResourceStream(text4);
				try
				{
					if (manifestResourceStream != null)
					{
						goto IL_0701;
					}
					while (true)
					{
						switch ((num2 = 453338263u) % 3)
						{
						case 0u:
							continue;
						case 1u:
							P_1 = "读不出内嵌资源 " + text4;
							result = false;
							goto end_IL_06be;
						}
						goto IL_0701;
						continue;
						end_IL_06be:
						break;
					}
					goto end_IL_06ba;
					IL_0701:
					long length = manifestResourceStream.Length;
					try
					{
						if (File.Exists(text3))
						{
							while (true)
							{
								IL_0713:
								int num27 = 1199578092;
								while (true)
								{
									int num28;
									switch ((num2 = (uint)(num27 ^ 0x5B1C0549)) % 4)
									{
									case 3u:
										break;
									default:
										goto end_IL_0718;
									case 1u:
									{
										int num29;
										if (new FileInfo(text3).Length == length)
										{
											num28 = -1480539855;
											num29 = num28;
										}
										else
										{
											num28 = -59672609;
											num29 = num28;
										}
										goto IL_0758;
									}
									case 2u:
										goto end_IL_0718;
									case 0u:
										goto IL_087f;
									}
									goto IL_0713;
									IL_0758:
									num27 = num28 ^ ((int)num2 * -771589124);
									continue;
									end_IL_0718:
									break;
								}
								break;
							}
						}
					}
					catch
					{
					}
					try
					{
						if (File.Exists(text3))
						{
							try
							{
								_KD(text3, false);
							}
							catch
							{
							}
						}
						FileStream fileStream = File.Create(text3);
						try
						{
							manifestResourceStream.CopyTo(fileStream);
						}
						finally
						{
							if (fileStream != null)
							{
								while (true)
								{
									IL_07ad:
									int num30 = 1750022750;
									while (true)
									{
										switch ((num2 = (uint)(num30 ^ 0x5B1C0549)) % 3)
										{
										case 0u:
											break;
										default:
											goto end_IL_07b2;
										case 1u:
											goto IL_07d0;
										case 2u:
											goto end_IL_07b2;
										}
										goto IL_07ad;
										IL_07d0:
										((IDisposable)fileStream).Dispose();
										num30 = (int)((num2 * 1273838470) ^ 0xC400A8F);
										continue;
										end_IL_07b2:
										break;
									}
									break;
								}
							}
						}
					}
					catch (Exception ex3)
					{
						while (true)
						{
							IL_07ec:
							int num31 = 1922316961;
							while (true)
							{
								switch ((num2 = (uint)(num31 ^ 0x5B1C0549)) % 3)
								{
								case 0u:
									break;
								default:
									goto end_IL_07f1;
								case 1u:
									goto IL_080f;
								case 2u:
									goto end_IL_07f1;
								}
								goto IL_07ec;
								IL_080f:
								P_1 = "释放 " + text2 + " 失败: " + ex3.Message;
								result = false;
								num31 = 1775471777;
								continue;
								end_IL_07f1:
								break;
							}
							break;
						}
						goto end_IL_06ba;
					}
					goto IL_087f;
					end_IL_06ba:;
				}
				finally
				{
					if (manifestResourceStream != null)
					{
						while (true)
						{
							IL_0844:
							int num32 = 1181363475;
							while (true)
							{
								switch ((num2 = (uint)(num32 ^ 0x5B1C0549)) % 3)
								{
								case 2u:
									break;
								default:
									goto end_IL_0849;
								case 1u:
									goto IL_0867;
								case 0u:
									goto end_IL_0849;
								}
								goto IL_0844;
								IL_0867:
								((IDisposable)manifestResourceStream).Dispose();
								num32 = ((int)num2 * -423545920) ^ -1085828677;
								continue;
								end_IL_0849:
								break;
							}
							break;
						}
					}
				}
				goto end_IL_0167;
				IL_08ac:
				if (num10 < _Mm.Length)
				{
					goto IL_021a;
				}
				num20 = 1789701516;
				goto IL_088a;
				IL_021a:
				text2 = _Mm[num10];
				text3 = Path.Combine(P_0, text2);
				if (!(text2 == _pd._gM))
				{
					num7 = 386709106;
					continue;
				}
				goto IL_087f;
				IL_01f5:
				int num33;
				if (!(text2 == "dl.js"))
				{
					num7 = 1968854417;
					num33 = num7;
				}
				else
				{
					num7 = 31976112;
					num33 = num7;
				}
				continue;
				IL_087f:
				num10++;
				goto IL_0885;
				IL_029d:
				if (!(text2 == _pd._Rf))
				{
					num7 = (int)(num2 * 821566256) ^ -1508757802;
					continue;
				}
				goto IL_087f;
			}
			continue;
			end_IL_0167:
			break;
		}
		goto IL_08d3;
		IL_08d3:
		return result;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static string _8i(out bool P_0, out string P_1)
	{
		P_0 = false;
		P_1 = "";
		string result = default;
		try
		{
			string text = _DI();
			string text2 = default;
			while (true)
			{
				IL_0010:
				int num = 1312092292;
				while (true)
				{
					uint num2;
					switch ((num2 = (uint)(num ^ 0x1423C5A2)) % 7)
					{
					case 5u:
						break;
					default:
						goto end_IL_0015;
					case 3u:
						P_0 = true;
						P_1 = "登录器本体自带 Node (无需自己装)";
						result = text2;
						return result;
					case 2u:
					{
						int num5;
						int num6;
						if (!File.Exists(text2))
						{
							num5 = 2093167251;
							num6 = num5;
						}
						else
						{
							num5 = 1627711058;
							num6 = num5;
						}
						num = num5 ^ (int)(num2 * 620282546);
						continue;
					}
					case 1u:
					{
						int num7;
						int num8;
						if (text != null)
						{
							num7 = 300336386;
							num8 = num7;
						}
						else
						{
							num7 = 2045447721;
							num8 = num7;
						}
						num = num7 ^ ((int)num2 * -1043562801);
						continue;
					}
					case 4u:
						text2 = _Sj(text);
						num = (int)(num2 * 2096626134) ^ -1172452885;
						continue;
					case 6u:
					{
						int num3;
						int num4;
						if (text2 == null)
						{
							num3 = -48132857;
							num4 = num3;
						}
						else
						{
							num3 = -221833290;
							num4 = num3;
						}
						num = num3 ^ (int)(num2 * 2041107396);
						continue;
					}
					case 0u:
						goto end_IL_0015;
					}
					goto IL_0010;
					continue;
					end_IL_0015:
					break;
				}
				break;
			}
		}
		catch
		{
		}
		string text3 = _BH();
		if (text3 != null)
		{
			while (true)
			{
				int num9 = 1954517369;
				while (true)
				{
					uint num2;
					switch ((num2 = (uint)(num9 ^ 0x1423C5A2)) % 5)
					{
					case 2u:
						break;
					case 1u:
						P_1 = "系统 Node.js";
						num9 = 915662596;
						continue;
					case 4u:
						goto end_IL_00eb;
					case 0u:
						return text3;
					default:
						return result;
					}
					break;
				}
				continue;
				end_IL_00eb:
				break;
			}
		}
		return null;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static string _nE(string P_0)
	{
		string result = default;
		try
		{
			if (P_0 == null)
			{
				goto IL_0003;
			}
			goto IL_0043;
			IL_0003:
			int num = -1703911118;
			goto IL_0008;
			IL_0008:
			uint num2;
			string directoryName = default;
			switch ((num2 = (uint)(num ^ -664307378)) % 5)
			{
			case 0u:
				break;
			case 2u:
				result = null;
				goto end_IL_0000;
			case 1u:
				goto IL_0043;
			case 4u:
				result = null;
				goto end_IL_0000;
			default:
				result = Path.Combine(directoryName, "resources\\app.asar.unpacked\\node_modules\\@tencent\\riot-patch-sdk\\build\\Release");
				goto end_IL_0000;
			}
			goto IL_0003;
			IL_0043:
			directoryName = Path.GetDirectoryName(Path.GetDirectoryName(P_0));
			int num3;
			if (directoryName != null)
			{
				num = -1139461220;
				num3 = num;
			}
			else
			{
				num = -1186989175;
				num3 = num;
			}
			goto IL_0008;
			end_IL_0000:;
		}
		catch
		{
			while (true)
			{
				IL_0088:
				int num4 = -90226136;
				while (true)
				{
					uint num2;
					switch ((num2 = (uint)(num4 ^ -664307378)) % 3)
					{
					case 0u:
						break;
					default:
						goto end_IL_008d;
					case 2u:
						goto IL_00aa;
					case 1u:
						goto end_IL_008d;
					}
					goto IL_0088;
					IL_00aa:
					result = null;
					num4 = (int)(num2 * 1401443578) ^ -1939497816;
					continue;
					end_IL_008d:
					break;
				}
				break;
			}
		}
		return result;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static string _Gi()
	{
		return _Qk("下载引擎");
	}

	public static bool _yE(string P_0)
	{
		bool result = default;
		try
		{
			string text = _nE(P_0);
			if (text == null)
			{
				goto IL_000d;
			}
			goto IL_0097;
			IL_000d:
			int num = 633528633;
			goto IL_0012;
			IL_0012:
			FileInfo fileInfo = default;
			FileInfo fileInfo2 = default;
			while (true)
			{
				uint num2;
				int num3;
				switch ((num2 = (uint)(num ^ 0x6A7A3E0E)) % 8)
				{
				case 5u:
					break;
				default:
					goto end_IL_0000;
				case 3u:
					if (fileInfo.Length == 1822488)
					{
						num = ((int)num2 * -42710582) ^ -34354962;
						continue;
					}
					goto IL_00d3;
				case 2u:
					if (fileInfo2.Exists)
					{
						num = ((int)num2 * -1550057859) ^ 0x7E837037;
						continue;
					}
					goto IL_00d3;
				case 7u:
					result = false;
					goto end_IL_0000;
				case 0u:
					goto IL_0097;
				case 6u:
					num3 = ((fileInfo2.Length == 5786984) ? 1 : 0);
					goto IL_00d4;
				case 4u:
					if (fileInfo.Exists)
					{
						num = (int)(num2 * 1513808296) ^ -2099054452;
						continue;
					}
					goto IL_00d3;
				case 1u:
					goto end_IL_0000;
					IL_00d4:
					result = (byte)num3 != 0;
					num = 114293351;
					continue;
					IL_00d3:
					num3 = 0;
					goto IL_00d4;
				}
				break;
			}
			goto IL_000d;
			IL_0097:
			fileInfo = new FileInfo(Path.Combine(text, _pd._gM));
			fileInfo2 = new FileInfo(Path.Combine(text, _pd._Rf));
			num = 1245729074;
			goto IL_0012;
			end_IL_0000:;
		}
		catch
		{
			while (true)
			{
				IL_00fd:
				int num4 = 732956870;
				while (true)
				{
					uint num2;
					switch ((num2 = (uint)(num4 ^ 0x6A7A3E0E)) % 3)
					{
					case 0u:
						break;
					default:
						goto end_IL_0102;
					case 2u:
						goto IL_0120;
					case 1u:
						goto end_IL_0102;
					}
					goto IL_00fd;
					IL_0120:
					result = false;
					num4 = (int)(num2 * 473691570) ^ -1870854298;
					continue;
					end_IL_0102:
					break;
				}
				break;
			}
		}
		return result;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static bool _og(string P_0, out string P_1)
	{
		P_1 = "";
		bool result = default;
		try
		{
			if (_IM())
			{
				goto IL_0011;
			}
			goto IL_0093;
			IL_0011:
			int num = 610416786;
			goto IL_0016;
			IL_0016:
			string text5 = default;
			string[] array2 = default;
			string text4 = default;
			string[] array = default;
			int num11 = default;
			string text2 = default;
			string text3 = default;
			string text = default;
			string path = default;
			string text6 = default;
			bool flag = default;
			while (true)
			{
				int num12;
				long num13;
				long num14;
				uint num2;
				int num15;
				switch ((num2 = (uint)(num ^ 0x17C0DF01)) % 21)
				{
				case 13u:
					break;
				case 12u:
					result = false;
					num = (int)((num2 * 608416598) ^ 0xED70FF0);
					continue;
				case 9u:
					goto IL_0093;
				case 2u:
				{
					int num9;
					int num10;
					if (text5 != null)
					{
						num9 = -1754472391;
						num10 = num9;
					}
					else
					{
						num9 = -2036248886;
						num10 = num9;
					}
					num = num9 ^ (int)(num2 * 1332357001);
					continue;
				}
				case 11u:
					array2[1] = _pd._Rf;
					num = ((int)num2 * -453768755) ^ 0x8ACC196;
					continue;
				case 14u:
					goto end_IL_0007;
				case 10u:
					P_1 = "这个启动器不需要这一步, 跳过";
					result = false;
					num = 1647111911;
					continue;
				case 16u:
					goto IL_010f;
				case 6u:
					text4 = array[num11];
					text2 = Path.Combine(text5, text4);
					text3 = text2 + ".213.bak";
					text = Path.Combine(path, text4);
					num = 1640225955;
					continue;
				case 5u:
				{
					int num7;
					int num8;
					if (!Directory.Exists(text5))
					{
						num7 = -540292752;
						num8 = num7;
					}
					else
					{
						num7 = -1496898955;
						num8 = num7;
					}
					num = num7 ^ ((int)num2 * -894056484);
					continue;
				}
				case 7u:
					P_1 = text6;
					result = false;
					goto end_IL_0007;
				case 19u:
					array2[0] = _pd._gM;
					num = (int)(num2 * 223545695) ^ -949130676;
					continue;
				case 20u:
					array2 = new string[2];
					num = 1141026744;
					continue;
				case 15u:
					array = array2;
					num = ((int)num2 * -2046319605) ^ 0x4430A0A2;
					continue;
				case 18u:
					P_1 = "登录器正在运行。请先把【无畏契约登录器】窗口全部关掉, 再点一次【修改启动器】";
					result = false;
					goto end_IL_0007;
				case 4u:
				{
					int num18;
					int num19;
					if (!File.Exists(text))
					{
						num18 = -705550003;
						num19 = num18;
					}
					else
					{
						num18 = -1889919428;
						num19 = num18;
					}
					num = num18 ^ (int)(num2 * 436401767);
					continue;
				}
				case 17u:
					flag = false;
					num11 = 0;
					num = (int)(num2 * 567643665) ^ -1249596812;
					continue;
				case 3u:
					P_1 = "缺少云端引擎 " + text4;
					num = 2116499335;
					continue;
				case 1u:
					goto end_IL_0007;
				default:
				{
					long length = new FileInfo(text).Length;
					try
					{
						if (File.Exists(text2))
						{
							while (true)
							{
								IL_02a7:
								int num3 = 2090281366;
								while (true)
								{
									int num4;
									switch ((num2 = (uint)(num3 ^ 0x17C0DF01)) % 4)
									{
									case 2u:
										break;
									default:
										goto end_IL_02ac;
									case 3u:
									{
										int num5;
										if (new FileInfo(text2).Length != length)
										{
											num4 = -1115045805;
											num5 = num4;
										}
										else
										{
											num4 = -1799966270;
											num5 = num4;
										}
										goto IL_02ec;
									}
									case 1u:
										goto end_IL_02ac;
									case 0u:
										goto IL_03c4;
									}
									goto IL_02a7;
									IL_02ec:
									num3 = num4 ^ ((int)num2 * -886991683);
									continue;
									end_IL_02ac:
									break;
								}
								break;
							}
						}
					}
					catch
					{
					}
					try
					{
						if (File.Exists(text2) && !File.Exists(text3))
						{
							try
							{
								_KD(text2, false);
							}
							catch
							{
							}
							File.Copy(text2, text3, overwrite: true);
						}
					}
					catch
					{
					}
					try
					{
						if (File.Exists(text2))
						{
							try
							{
								_KD(text2, false);
							}
							catch
							{
							}
						}
						File.Copy(text, text2, overwrite: true);
						while (true)
						{
							IL_0362:
							int num6 = 2146137551;
							while (true)
							{
								switch ((num2 = (uint)(num6 ^ 0x17C0DF01)) % 3)
								{
								case 0u:
									break;
								default:
									goto end_IL_0367;
								case 1u:
									goto IL_0385;
								case 2u:
									goto end_IL_0367;
								}
								goto IL_0362;
								IL_0385:
								flag = true;
								num6 = (int)(num2 * 1710352350) ^ -1102604996;
								continue;
								end_IL_0367:
								break;
							}
							break;
						}
					}
					catch (Exception ex)
					{
						P_1 = "释放 " + text4 + " 失败 (启动器可能正在运行, 先关掉再试): " + ex.Message;
						result = false;
						goto end_IL_0007;
					}
					goto IL_03c4;
				}
				case 8u:
					goto IL_03ed;
					IL_03c4:
					num11++;
					goto IL_03ca;
					IL_03ca:
					num12 = 980971752;
					goto IL_03cf;
					IL_03cf:
					switch ((num2 = (uint)(num12 ^ 0x17C0DF01)) % 3)
					{
					case 2u:
						break;
					case 1u:
						goto IL_03ed;
					default:
						{
							num13 = -1L;
							num14 = -1L;
							try
							{
								num13 = new FileInfo(Path.Combine(text5, _pd._gM)).Length;
							}
							catch
							{
							}
							try
							{
								num14 = new FileInfo(Path.Combine(text5, _pd._Rf)).Length;
							}
							catch
							{
							}
							if (num13 == 1822488)
							{
								goto IL_0448;
							}
							goto IL_048d;
						}
						IL_044d:
						while (true)
						{
							switch ((num2 = (uint)(num15 ^ 0x17C0DF01)) % 6)
							{
							case 3u:
								break;
							case 4u:
								result = false;
								num15 = (int)(num2 * 1002813456) ^ -166161847;
								continue;
							case 1u:
								goto IL_048d;
							case 2u:
							{
								int num16;
								int num17;
								if (num14 != 5786984)
								{
									num16 = 859075686;
									num17 = num16;
								}
								else
								{
									num16 = 517577898;
									num17 = num16;
								}
								num15 = num16 ^ (int)(num2 * 1963485146);
								continue;
							}
							case 0u:
								goto end_IL_0007;
							default:
								P_1 = (flag ? "组件已就绪: 登录器现在能自己检查/更新游戏 (启动器版本不变)" : "组件已是就绪状态, 无需更换");
								result = true;
								goto end_IL_0007;
							}
							break;
						}
						goto IL_0448;
						IL_0448:
						num15 = 1081887677;
						goto IL_044d;
						IL_048d:
						P_1 = "引擎文件校验失败 (组件 " + num13 + " / " + num14 + " 字节, 大小对不上)。可能被杀毒软件拦截或文件被改, 把本工具加入信任后重试";
						num15 = 1669758967;
						goto IL_044d;
					}
					goto IL_03ca;
					IL_03ed:
					if (num11 < array.Length)
					{
						goto case 6u;
					}
					num12 = 1063492559;
					goto IL_03cf;
				}
				break;
				IL_010f:
				int num20;
				if (!_JC(out path, out text6))
				{
					num = 18468836;
					num20 = num;
				}
				else
				{
					num = 1897748825;
					num20 = num;
				}
			}
			goto IL_0011;
			IL_0093:
			text5 = _nE(P_0);
			num = 405952083;
			goto IL_0016;
			end_IL_0007:;
		}
		catch (Exception ex2)
		{
			while (true)
			{
				IL_0540:
				int num21 = 1819462752;
				while (true)
				{
					uint num2;
					switch ((num2 = (uint)(num21 ^ 0x17C0DF01)) % 4)
					{
					case 3u:
						break;
					default:
						goto end_IL_0545;
					case 1u:
						P_1 = "换引擎失败: " + ex2.Message;
						num21 = 1440092699;
						continue;
					case 2u:
						result = false;
						num21 = ((int)num2 * -1736188289) ^ -188729533;
						continue;
					case 0u:
						goto end_IL_0545;
					}
					goto IL_0540;
					continue;
					end_IL_0545:
					break;
				}
				break;
			}
		}
		return result;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static string _ri(string P_0)
	{
		string result = default;
		try
		{
			RegistryKey registryKey = Registry.CurrentUser.OpenSubKey("Software\\Tencent\\ACLOS");
			try
			{
				if (registryKey == null)
				{
					goto IL_0016;
				}
				goto IL_0078;
				IL_0016:
				int num = 1197496665;
				goto IL_001b;
				IL_001b:
				object value = default;
				while (true)
				{
					uint num2;
					object obj;
					switch ((num2 = (uint)(num ^ 0x29734FE3)) % 6)
					{
					case 0u:
						break;
					case 4u:
						result = null;
						num = (int)(num2 * 561120269) ^ -1232060060;
						continue;
					case 1u:
						goto end_IL_0013;
					case 3u:
						if (value != null)
						{
							num = (int)(num2 * 1999443990) ^ -632480054;
							continue;
						}
						obj = null;
						goto IL_0090;
					case 2u:
						goto IL_0078;
					default:
						{
							obj = value.ToString();
							goto IL_0090;
						}
						IL_0090:
						result = (string)obj;
						goto end_IL_0013;
					}
					break;
				}
				goto IL_0016;
				IL_0078:
				value = registryKey.GetValue(P_0);
				num = 1124543708;
				goto IL_001b;
				end_IL_0013:;
			}
			finally
			{
				if (registryKey != null)
				{
					while (true)
					{
						IL_0096:
						int num3 = 1752712063;
						while (true)
						{
							uint num2;
							switch ((num2 = (uint)(num3 ^ 0x29734FE3)) % 3)
							{
							case 2u:
								break;
							default:
								goto end_IL_009b;
							case 1u:
								goto IL_00b8;
							case 0u:
								goto end_IL_009b;
							}
							goto IL_0096;
							IL_00b8:
							((IDisposable)registryKey).Dispose();
							num3 = (int)(num2 * 1044757613) ^ -927021847;
							continue;
							end_IL_009b:
							break;
						}
						break;
					}
				}
			}
		}
		catch
		{
			result = null;
		}
		return result;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static List<string> _Ah(string P_0)
	{
		List<string> list = new List<string>();
		try
		{
			string[] array = new string[2];
			int num3 = default;
			string text3 = default;
			string text2 = default;
			string[] array2 = default;
			string[] array3 = default;
			string text = default;
			string directoryName2 = default;
			string[] array4 = default;
			string directoryName = default;
			while (true)
			{
				IL_000e:
				int num = 2041028129;
				while (true)
				{
					uint num2;
					object obj;
					switch ((num2 = (uint)(num ^ 0x5C1817D0)) % 20)
					{
					case 18u:
						break;
					default:
						goto end_IL_0013;
					case 10u:
						num3 = 0;
						num = 788499277;
						continue;
					case 5u:
						num3++;
						num = 788499277;
						continue;
					case 1u:
						array[0] = _ri("RuntimePath");
						num = 1239430180;
						continue;
					case 12u:
						list.Add(text3);
						num = (int)((num2 * 235878785) ^ 0x4CC322BD);
						continue;
					case 6u:
						text2 = Path.Combine(array2[num3], "Cross");
						text3 = Path.Combine(text2, "recorder-release");
						num = 547866169;
						continue;
					case 3u:
						array3[2] = text;
						array3[3] = directoryName2;
						array4 = array3;
						num = ((int)num2 * -500815061) ^ 0x7F29CDEB;
						continue;
					case 4u:
					{
						int num11;
						int num12;
						if (Directory.Exists(text3))
						{
							num11 = -1236466853;
							num12 = num11;
						}
						else
						{
							num11 = -2092209275;
							num12 = num11;
						}
						num = num11 ^ (int)(num2 * 850785700);
						continue;
					}
					case 8u:
						array[1] = _ri("InstPath");
						num = 1304877171;
						continue;
					case 14u:
						array2 = array4;
						num = (int)((num2 * 367346131) ^ 0x432CD0E0);
						continue;
					case 19u:
					{
						array2 = array;
						int num6;
						int num7;
						if (!string.IsNullOrEmpty(P_0))
						{
							num6 = -1163589018;
							num7 = num6;
						}
						else
						{
							num6 = -1483701411;
							num7 = num6;
						}
						num = num6 ^ ((int)num2 * -434671427);
						continue;
					}
					case 15u:
						obj = Path.GetDirectoryName(directoryName);
						goto IL_019e;
					case 2u:
					{
						int num13;
						int num14;
						if (text == null)
						{
							num13 = -1260737546;
							num14 = num13;
						}
						else
						{
							num13 = -1747597684;
							num14 = num13;
						}
						num = num13 ^ ((int)num2 * -1171923090);
						continue;
					}
					case 7u:
					{
						int num10;
						if (!list.Contains(text3))
						{
							num = 594114648;
							num10 = num;
						}
						else
						{
							num = 1043683637;
							num10 = num;
						}
						continue;
					}
					case 17u:
					{
						int num8;
						int num9;
						if (Directory.Exists(text2))
						{
							num8 = -325036774;
							num9 = num8;
						}
						else
						{
							num8 = -370317587;
							num9 = num8;
						}
						num = num8 ^ (int)(num2 * 2128661961);
						continue;
					}
					case 16u:
						directoryName2 = Path.GetDirectoryName(text);
						array3 = new string[4]
						{
							array2[0],
							array2[1],
							null,
							null
						};
						num = (int)((num2 * 469912812) ^ 0x720CB4EF);
						continue;
					case 13u:
					{
						int num5;
						if (num3 >= array2.Length)
						{
							num = 839566163;
							num5 = num;
						}
						else
						{
							num = 67969536;
							num5 = num;
						}
						continue;
					}
					case 9u:
						directoryName = Path.GetDirectoryName(P_0);
						if (directoryName == null)
						{
							obj = null;
							goto IL_019e;
						}
						num = ((int)num2 * -536823246) ^ 0x1DE4A4A1;
						continue;
					case 0u:
					{
						int num4;
						if (!string.IsNullOrEmpty(array2[num3]))
						{
							num = 1417247666;
							num4 = num;
						}
						else
						{
							num = 1043683637;
							num4 = num;
						}
						continue;
					}
					case 11u:
						goto end_IL_0013;
						IL_019e:
						text = (string)obj;
						num = 1872342562;
						continue;
					}
					goto IL_000e;
					continue;
					end_IL_0013:
					break;
				}
				break;
			}
		}
		catch
		{
		}
		return list;
	}

	public static string _We(string P_0)
	{
		List<string> list = _Ah(P_0);
		if (list.Count <= 0)
		{
			while (true)
			{
				uint num;
				switch ((num = 1904383273u) % 3)
				{
				case 0u:
					continue;
				case 1u:
					return null;
				}
				break;
			}
		}
		return list[0];
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static string _eB(string P_0)
	{
		string result = default;
		try
		{
			List<string> list = _Ah(P_0);
			string[] array = default;
			string text3 = default;
			string path = default;
			string text2 = default;
			string text4 = default;
			string text5 = default;
			while (true)
			{
				IL_0007:
				int num = 1864734311;
				while (true)
				{
					uint num2;
					string text6;
					string text;
					switch ((num2 = (uint)(num ^ 0x5B35A1A9)) % 17)
					{
					case 9u:
						break;
					default:
						goto end_IL_000c;
					case 4u:
						array[5] = "]";
						result = string.Concat(array);
						num = 1254525502;
						continue;
					case 10u:
						if (!File.Exists(text3))
						{
							num = ((int)num2 * -1989340767) ^ -329606630;
							continue;
						}
						text6 = new FileInfo(text3).Length.ToString();
						goto IL_010b;
					case 0u:
						result = null;
						goto end_IL_000c;
					case 11u:
						path = Path.Combine(text2, "version.txt");
						num = 686720507;
						continue;
					case 2u:
						array[3] = " / ";
						array[4] = text4;
						num = 2115178722;
						continue;
					case 14u:
						text6 = "缺";
						goto IL_010b;
					case 13u:
						array[2] = text5;
						num = (int)(num2 * 537218970) ^ -1151136540;
						continue;
					case 5u:
						text2 = list[0];
						num = 954163073;
						continue;
					case 6u:
					{
						int num3;
						int num4;
						if (list.Count != 0)
						{
							num3 = -1137318876;
							num4 = num3;
						}
						else
						{
							num3 = -319095048;
							num4 = num3;
						}
						num = num3 ^ ((int)num2 * -940011179);
						continue;
					}
					case 8u:
						text = "(无 version.txt)";
						goto IL_017c;
					case 7u:
						array[0] = text2;
						num = (int)((num2 * 1557694598) ^ 0x5815786);
						continue;
					case 15u:
						text3 = Path.Combine(text2, "recorder.exe");
						num = 353513150;
						continue;
					case 3u:
						if (File.Exists(path))
						{
							text = File.ReadAllText(path).Trim();
							goto IL_017c;
						}
						num = ((int)num2 * -1348167745) ^ 0x1DF903FB;
						continue;
					case 16u:
						array = new string[6];
						num = (int)((num2 * 1850544084) ^ 0x522E0E3E);
						continue;
					case 1u:
						array[1] = "  [";
						num = 155672919;
						continue;
					case 12u:
						goto end_IL_000c;
						IL_017c:
						text4 = text;
						num = 1680803480;
						continue;
						IL_010b:
						text5 = text6;
						num = 881634592;
						continue;
					}
					goto IL_0007;
					continue;
					end_IL_000c:
					break;
				}
				break;
			}
		}
		catch
		{
			result = null;
		}
		return result;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static bool _Li(string P_0)
	{
		bool result = default;
		try
		{
			if (string.IsNullOrEmpty(P_0))
			{
				goto IL_006e;
			}
			string text = default;
			string path = default;
			while (true)
			{
				int num = -683475332;
				while (true)
				{
					uint num2;
					switch ((num2 = (uint)(num ^ -1226767862)) % 14)
					{
					case 9u:
						break;
					case 0u:
						goto end_IL_0008;
					case 10u:
						goto IL_006e;
					case 4u:
						result = true;
						goto end_IL_0008;
					case 5u:
					{
						int num5;
						int num6;
						if (File.Exists(text))
						{
							num5 = 483966324;
							num6 = num5;
						}
						else
						{
							num5 = 1048620287;
							num6 = num5;
						}
						num = num5 ^ (int)(num2 * 239138378);
						continue;
					}
					case 8u:
						goto IL_00b9;
					case 7u:
						result = false;
						num = ((int)num2 * -488328229) ^ 0x7A5A5ADF;
						continue;
					case 13u:
						result = false;
						num = (int)(num2 * 949366302) ^ -1650556761;
						continue;
					case 3u:
						path = Path.Combine(P_0, "version.txt");
						num = -1596888483;
						continue;
					case 1u:
						goto end_IL_0008;
					case 6u:
						goto IL_012d;
					case 2u:
					{
						int num3;
						int num4;
						if (Directory.Exists(P_0))
						{
							num3 = 389158892;
							num4 = num3;
						}
						else
						{
							num3 = 516084434;
							num4 = num3;
						}
						num = num3 ^ (int)(num2 * 1597923533);
						continue;
					}
					case 12u:
						text = Path.Combine(P_0, "recorder.exe");
						num = -1494226805;
						continue;
					default:
						result = File.ReadAllText(path).Trim() == "1.6.7.2";
						goto end_IL_0008;
					}
					break;
					IL_012d:
					int num7;
					if (new FileInfo(text).Length == 171288)
					{
						num = -1805614342;
						num7 = num;
					}
					else
					{
						num = -1782473393;
						num7 = num;
					}
					continue;
					IL_00b9:
					int num8;
					if (!File.Exists(path))
					{
						num = -1610136678;
						num8 = num;
					}
					else
					{
						num = -1356895831;
						num8 = num;
					}
				}
				continue;
				end_IL_0008:
				break;
			}
			goto end_IL_0000;
			IL_006e:
			result = false;
			end_IL_0000:;
		}
		catch
		{
			result = false;
		}
		return result;
	}

	public static bool _dF(string P_0)
	{
		List<string> list = _Ah(P_0);
		int num3 = default;
		while (true)
		{
			int num = 113434380;
			while (true)
			{
				uint num2;
				switch ((num2 = (uint)(num ^ 0x199D7695)) % 8)
				{
				case 0u:
					break;
				case 1u:
					num3 = 0;
					num = ((int)num2 * -922563120) ^ -448861321;
					continue;
				case 2u:
					num = ((int)num2 * -326604405) ^ -1691936179;
					continue;
				case 3u:
					num3++;
					num = 1155218667;
					continue;
				case 7u:
				{
					int num5;
					if (_Li(list[num3]))
					{
						num = 1703516768;
						num5 = num;
					}
					else
					{
						num = 1843686142;
						num5 = num;
					}
					continue;
				}
				case 6u:
				{
					int num4;
					if (num3 >= list.Count)
					{
						num = 713017553;
						num4 = num;
					}
					else
					{
						num = 1415785194;
						num4 = num;
					}
					continue;
				}
				case 5u:
					return true;
				default:
					return false;
				}
				break;
			}
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static bool _Vm(Assembly P_0, string P_1, string P_2)
	{
		bool result = default;
		try
		{
			string[] manifestResourceNames = P_0.GetManifestResourceNames();
			string text = null;
			int num = 0;
			while (true)
			{
				IL_00c2:
				int num2;
				int num3;
				if (num < manifestResourceNames.Length)
				{
					num2 = 807705026;
					num3 = num2;
				}
				else
				{
					num2 = 1343280364;
					num3 = num2;
				}
				while (true)
				{
					uint num4;
					switch ((num4 = (uint)(num2 ^ 0x111B0577)) % 10)
					{
					case 0u:
						num2 = 807705026;
						continue;
					case 4u:
						num++;
						num2 = 763485276;
						continue;
					case 6u:
					{
						int num9;
						if (manifestResourceNames[num].EndsWith("." + P_1, StringComparison.OrdinalIgnoreCase))
						{
							num2 = 1262616707;
							num9 = num2;
						}
						else
						{
							num2 = 1788904593;
							num9 = num2;
						}
						continue;
					}
					case 1u:
						result = false;
						goto end_IL_0015;
					case 3u:
					{
						int num10;
						if (!(manifestResourceNames[num] == P_1))
						{
							num2 = 1247931527;
							num10 = num2;
						}
						else
						{
							num2 = 1262616707;
							num10 = num2;
						}
						continue;
					}
					case 9u:
						break;
					case 8u:
						text = manifestResourceNames[num];
						num2 = 516848552;
						continue;
					case 5u:
					{
						int num8;
						if (text == null)
						{
							num2 = 355906670;
							num8 = num2;
						}
						else
						{
							num2 = 1345392915;
							num8 = num2;
						}
						continue;
					}
					case 7u:
						num2 = ((int)num4 * -577663218) ^ 0x2ECA55DE;
						continue;
					default:
					{
						Stream manifestResourceStream = P_0.GetManifestResourceStream(text);
						try
						{
							FileStream fileStream = File.Create(P_2);
							try
							{
								if (manifestResourceStream == null)
								{
									goto IL_0127;
								}
								goto IL_0165;
								IL_0127:
								int num5 = 1024201630;
								goto IL_012c;
								IL_012c:
								while (true)
								{
									switch ((num4 = (uint)(num5 ^ 0x111B0577)) % 5)
									{
									case 0u:
										break;
									default:
										goto end_IL_0124;
									case 2u:
										result = false;
										num5 = ((int)num4 * -484807207) ^ 0x4C8498EF;
										continue;
									case 4u:
										goto IL_0165;
									case 1u:
										goto end_IL_0015;
									case 3u:
										goto end_IL_0124;
									}
									break;
								}
								goto IL_0127;
								IL_0165:
								manifestResourceStream.CopyTo(fileStream);
								num5 = 572963319;
								goto IL_012c;
								end_IL_0124:;
							}
							finally
							{
								if (fileStream != null)
								{
									while (true)
									{
										IL_018f:
										int num6 = 38867968;
										while (true)
										{
											switch ((num4 = (uint)(num6 ^ 0x111B0577)) % 3)
											{
											case 0u:
												break;
											default:
												goto end_IL_0194;
											case 1u:
												goto IL_01b2;
											case 2u:
												goto end_IL_0194;
											}
											goto IL_018f;
											IL_01b2:
											((IDisposable)fileStream).Dispose();
											num6 = (int)((num4 * 917670815) ^ 0x2ABC6518);
											continue;
											end_IL_0194:
											break;
										}
										break;
									}
								}
							}
						}
						finally
						{
							if (manifestResourceStream != null)
							{
								while (true)
								{
									IL_01cf:
									int num7 = 1820883214;
									while (true)
									{
										switch ((num4 = (uint)(num7 ^ 0x111B0577)) % 3)
										{
										case 2u:
											break;
										default:
											goto end_IL_01d4;
										case 1u:
											goto IL_01f2;
										case 0u:
											goto end_IL_01d4;
										}
										goto IL_01cf;
										IL_01f2:
										((IDisposable)manifestResourceStream).Dispose();
										num7 = ((int)num4 * -1058236892) ^ -1526357212;
										continue;
										end_IL_01d4:
										break;
									}
									break;
								}
							}
						}
						result = true;
						goto end_IL_0015;
					}
					}
					goto IL_00c2;
					continue;
					end_IL_0015:
					break;
				}
				break;
			}
		}
		catch
		{
			result = false;
		}
		return result;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static bool _Hl(string P_0, string P_1)
	{
		bool result = default;
		try
		{
			ProcessStartInfo processStartInfo = new ProcessStartInfo("cmd.exe", "/c copy /y \"" + P_0 + "\" \"" + P_1 + "\" >nul");
			while (true)
			{
				IL_0044:
				int num = -841917418;
				while (true)
				{
					int num4;
					int num5;
					uint num2;
					switch ((num2 = (uint)(num ^ -915795421)) % 3)
					{
					case 0u:
						break;
					case 1u:
						goto IL_0067;
					default:
						{
							processStartInfo.CreateNoWindow = true;
							Process process = Process.Start(processStartInfo);
							try
							{
								process.WaitForExit(8000);
							}
							finally
							{
								if (process != null)
								{
									while (true)
									{
										IL_009d:
										int num3 = -682428016;
										while (true)
										{
											switch ((num2 = (uint)(num3 ^ -915795421)) % 3)
											{
											case 0u:
												break;
											default:
												goto end_IL_00a2;
											case 2u:
												goto IL_00c0;
											case 1u:
												goto end_IL_00a2;
											}
											goto IL_009d;
											IL_00c0:
											((IDisposable)process).Dispose();
											num3 = ((int)num2 * -1050925151) ^ -2138659617;
											continue;
											end_IL_00a2:
											break;
										}
										break;
									}
								}
							}
							if (File.Exists(P_1))
							{
								goto IL_00df;
							}
							num4 = 0;
							goto IL_0118;
						}
						IL_0102:
						num4 = ((new FileInfo(P_1).Length == 171288) ? 1 : 0);
						goto IL_0118;
						IL_00df:
						num5 = -485844968;
						goto IL_00e4;
						IL_0118:
						result = (byte)num4 != 0;
						num5 = -1039487904;
						goto IL_00e4;
						IL_00e4:
						switch ((num2 = (uint)(num5 ^ -915795421)) % 3)
						{
						case 0u:
							break;
						default:
							goto end_IL_0049;
						case 2u:
							goto IL_0102;
						case 1u:
							goto end_IL_0049;
						}
						goto IL_00df;
					}
					goto IL_0044;
					IL_0067:
					processStartInfo.UseShellExecute = false;
					num = ((int)num2 * -1645674560) ^ 0x1D30C01E;
					continue;
					end_IL_0049:
					break;
				}
				break;
			}
		}
		catch
		{
			while (true)
			{
				IL_0123:
				int num6 = -2069438652;
				while (true)
				{
					uint num2;
					switch ((num2 = (uint)(num6 ^ -915795421)) % 3)
					{
					case 0u:
						break;
					default:
						goto end_IL_0128;
					case 1u:
						goto IL_0146;
					case 2u:
						goto end_IL_0128;
					}
					goto IL_0123;
					IL_0146:
					result = false;
					num6 = (int)(num2 * 1595563812) ^ -402754538;
					continue;
					end_IL_0128:
					break;
				}
				break;
			}
		}
		return result;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static bool _2f(string P_0, string P_1)
	{
		bool result = default;
		try
		{
			ProcessStartInfo processStartInfo = new ProcessStartInfo("cmd.exe", "/c copy /y \"" + P_0 + "\" \"" + P_1 + "\" >nul");
			while (true)
			{
				IL_0044:
				int num = 1937585670;
				while (true)
				{
					uint num2;
					switch ((num2 = (uint)(num ^ 0x62387EE0)) % 3)
					{
					case 0u:
						break;
					case 1u:
						goto IL_0067;
					default:
					{
						Process process = Process.Start(processStartInfo);
						try
						{
							process.WaitForExit(8000);
						}
						finally
						{
							if (process != null)
							{
								while (true)
								{
									IL_009d:
									int num3 = 884190923;
									while (true)
									{
										switch ((num2 = (uint)(num3 ^ 0x62387EE0)) % 3)
										{
										case 0u:
											break;
										default:
											goto end_IL_00a2;
										case 2u:
											goto IL_00c0;
										case 1u:
											goto end_IL_00a2;
										}
										goto IL_009d;
										IL_00c0:
										((IDisposable)process).Dispose();
										num3 = (int)(num2 * 926347621) ^ -800139841;
										continue;
										end_IL_00a2:
										break;
									}
									break;
								}
							}
						}
						try
						{
							if (File.Exists(P_1))
							{
								goto IL_00df;
							}
							int num4 = 0;
							goto IL_0120;
							IL_0120:
							result = (byte)num4 != 0;
							int num5 = 2052487139;
							goto IL_00e4;
							IL_00df:
							num5 = 109503552;
							goto IL_00e4;
							IL_00e4:
							switch ((num2 = (uint)(num5 ^ 0x62387EE0)) % 3)
							{
							case 0u:
								break;
							default:
								goto end_IL_00d7;
							case 1u:
								goto IL_0102;
							case 2u:
								goto end_IL_00d7;
							}
							goto IL_00df;
							IL_0102:
							num4 = ((File.ReadAllText(P_1).Trim() == File.ReadAllText(P_0).Trim()) ? 1 : 0);
							goto IL_0120;
							end_IL_00d7:;
						}
						catch
						{
							while (true)
							{
								IL_012b:
								int num6 = 94104030;
								while (true)
								{
									switch ((num2 = (uint)(num6 ^ 0x62387EE0)) % 3)
									{
									case 0u:
										break;
									default:
										goto end_IL_0130;
									case 2u:
										goto IL_014e;
									case 1u:
										goto end_IL_0130;
									}
									goto IL_012b;
									IL_014e:
									result = false;
									num6 = ((int)num2 * -1014016127) ^ -461719320;
									continue;
									end_IL_0130:
									break;
								}
								break;
							}
						}
						goto end_IL_0049;
					}
					}
					goto IL_0044;
					IL_0067:
					processStartInfo.UseShellExecute = false;
					processStartInfo.CreateNoWindow = true;
					num = ((int)num2 * -939390661) ^ -222930433;
					continue;
					end_IL_0049:
					break;
				}
				break;
			}
		}
		catch
		{
			result = false;
		}
		return result;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static bool _4A(Assembly P_0, string P_1)
	{
		bool result = default;
		try
		{
			string text = Path.Combine(Path.GetTempPath(), "rd_" + Guid.NewGuid().ToString("N").Substring(0, 8) + ".exe");
			while (true)
			{
				IL_003c:
				int num = -1892770123;
				while (true)
				{
					uint num2;
					switch ((num2 = (uint)(num ^ -1929364850)) % 5)
					{
					case 0u:
						break;
					case 1u:
					{
						int num3;
						if (_Vm(P_0, "rdr", text))
						{
							num = -1711207186;
							num3 = num;
						}
						else
						{
							num = -320280466;
							num3 = num;
						}
						continue;
					}
					case 3u:
						result = false;
						num = (int)(num2 * 1076595279) ^ -143480943;
						continue;
					case 2u:
						goto end_IL_0041;
					default:
					{
						bool flag = _Hl(text, P_1);
						try
						{
							File.Delete(text);
						}
						catch
						{
						}
						result = flag;
						goto end_IL_0041;
					}
					}
					goto IL_003c;
					continue;
					end_IL_0041:
					break;
				}
				break;
			}
		}
		catch
		{
			while (true)
			{
				IL_00c5:
				int num4 = -782459198;
				while (true)
				{
					uint num2;
					switch ((num2 = (uint)(num4 ^ -1929364850)) % 3)
					{
					case 0u:
						break;
					default:
						goto end_IL_00ca;
					case 1u:
						goto IL_00e8;
					case 2u:
						goto end_IL_00ca;
					}
					goto IL_00c5;
					IL_00e8:
					result = false;
					num4 = (int)((num2 * 2100628154) ^ 0x56B08F50);
					continue;
					end_IL_00ca:
					break;
				}
				break;
			}
		}
		return result;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static bool _EM(Assembly P_0, string P_1, string P_2)
	{
		bool result = default;
		try
		{
			try
			{
				if (File.Exists(P_1))
				{
					while (true)
					{
						IL_0008:
						int num = -992801443;
						while (true)
						{
							uint num2;
							switch ((num2 = (uint)(num ^ -886216403)) % 3)
							{
							case 0u:
								break;
							default:
								goto end_IL_000d;
							case 1u:
								goto IL_002b;
							case 2u:
								goto end_IL_000d;
							}
							goto IL_0008;
							IL_002b:
							File.SetAttributes(P_1, FileAttributes.Normal);
							num = ((int)num2 * -791103641) ^ -334356764;
							continue;
							end_IL_000d:
							break;
						}
						break;
					}
				}
			}
			catch
			{
			}
			ProcessStartInfo processStartInfo = new ProcessStartInfo("cmd.exe", "/c echo " + P_2 + "> \"" + P_1 + "\"");
			processStartInfo.UseShellExecute = false;
			while (true)
			{
				IL_0096:
				int num3 = -312264365;
				while (true)
				{
					uint num2;
					switch ((num2 = (uint)(num3 ^ -886216403)) % 3)
					{
					case 2u:
						break;
					case 1u:
						goto IL_00b9;
					default:
					{
						Process process = Process.Start(processStartInfo);
						try
						{
							process.WaitForExit(8000);
						}
						finally
						{
							if (process != null)
							{
								while (true)
								{
									IL_00e8:
									int num4 = -792452840;
									while (true)
									{
										switch ((num2 = (uint)(num4 ^ -886216403)) % 3)
										{
										case 0u:
											break;
										default:
											goto end_IL_00ed;
										case 1u:
											goto IL_010b;
										case 2u:
											goto end_IL_00ed;
										}
										goto IL_00e8;
										IL_010b:
										((IDisposable)process).Dispose();
										num4 = (int)((num2 * 49958910) ^ 0x2E4E11D8);
										continue;
										end_IL_00ed:
										break;
									}
									break;
								}
							}
						}
						try
						{
							if (File.Exists(P_1))
							{
								goto IL_012a;
							}
							int num5 = 0;
							goto IL_0166;
							IL_0166:
							result = (byte)num5 != 0;
							int num6 = -1675789645;
							goto IL_012f;
							IL_012a:
							num6 = -1725340506;
							goto IL_012f;
							IL_012f:
							switch ((num2 = (uint)(num6 ^ -886216403)) % 3)
							{
							case 2u:
								break;
							default:
								goto end_IL_0122;
							case 1u:
								goto IL_014d;
							case 0u:
								goto end_IL_0122;
							}
							goto IL_012a;
							IL_014d:
							num5 = ((File.ReadAllText(P_1).Trim() == P_2.Trim()) ? 1 : 0);
							goto IL_0166;
							end_IL_0122:;
						}
						catch
						{
							result = false;
						}
						goto end_IL_009b;
					}
					}
					goto IL_0096;
					IL_00b9:
					processStartInfo.CreateNoWindow = true;
					num3 = ((int)num2 * -1411167866) ^ 0x346D6410;
					continue;
					end_IL_009b:
					break;
				}
				break;
			}
		}
		catch
		{
			result = false;
		}
		return result;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static bool _Ee(Assembly P_0, string P_1)
	{
		if (_JD(P_1, "1.6.7.2"))
		{
			goto IL_0010;
		}
		goto IL_0047;
		IL_0010:
		int num = 1824825053;
		goto IL_0015;
		IL_0015:
		uint num2;
		switch ((num2 = (uint)(num ^ 0x40AED5CF)) % 4)
		{
		case 0u:
			break;
		case 2u:
			return true;
		case 3u:
			goto IL_0047;
		default:
			return true;
		}
		goto IL_0010;
		IL_0047:
		if (_EM(P_0, P_1, "1.6.7.2"))
		{
			num = 1824942538;
			goto IL_0015;
		}
		bool result = default;
		try
		{
			if (File.Exists(P_1))
			{
				goto IL_0069;
			}
			goto IL_00c2;
			IL_0069:
			int num3 = 1786526616;
			goto IL_006e;
			IL_006e:
			while (true)
			{
				switch ((num2 = (uint)(num3 ^ 0x40AED5CF)) % 5)
				{
				case 0u:
					break;
				default:
					goto end_IL_0061;
				case 2u:
					File.SetAttributes(P_1, FileAttributes.Normal);
					num3 = ((int)num2 * -447805254) ^ 0x35ECE8F8;
					continue;
				case 1u:
					File.Delete(P_1);
					num3 = (int)(num2 * 972649526) ^ -781553355;
					continue;
				case 3u:
					goto IL_00c2;
				case 4u:
					goto end_IL_0061;
				}
				break;
			}
			goto IL_0069;
			IL_00c2:
			result = !File.Exists(P_1);
			num3 = 994660049;
			goto IL_006e;
			end_IL_0061:;
		}
		catch
		{
			while (true)
			{
				IL_00d6:
				int num4 = 1445528724;
				while (true)
				{
					switch ((num2 = (uint)(num4 ^ 0x40AED5CF)) % 3)
					{
					case 2u:
						break;
					default:
						goto end_IL_00db;
					case 1u:
						goto IL_00f8;
					case 0u:
						goto end_IL_00db;
					}
					goto IL_00d6;
					IL_00f8:
					result = false;
					num4 = ((int)num2 * -2027072601) ^ -1277616314;
					continue;
					end_IL_00db:
					break;
				}
				break;
			}
		}
		return result;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static bool _e(string P_0)
	{
		try
		{
			ProcessStartInfo processStartInfo = new ProcessStartInfo("powershell.exe", "-NoProfile -NonInteractive -WindowStyle Hidden -Command \"" + P_0 + "\"");
			while (true)
			{
				int num = -1326591537;
				while (true)
				{
					uint num2;
					switch ((num2 = (uint)(num ^ -883564806)) % 4)
					{
					case 2u:
						break;
					case 1u:
						processStartInfo.UseShellExecute = false;
						num = ((int)num2 * -686174564) ^ -300002330;
						continue;
					case 0u:
						processStartInfo.CreateNoWindow = true;
						num = ((int)num2 * -1475130237) ^ -1496701643;
						continue;
					default:
					{
						Process process = Process.Start(processStartInfo);
						try
						{
							process.WaitForExit(8000);
						}
						finally
						{
							if (process != null)
							{
								while (true)
								{
									IL_008e:
									int num3 = -226879794;
									while (true)
									{
										switch ((num2 = (uint)(num3 ^ -883564806)) % 3)
										{
										case 0u:
											break;
										default:
											goto end_IL_0093;
										case 2u:
											goto IL_00b0;
										case 1u:
											goto end_IL_0093;
										}
										goto IL_008e;
										IL_00b0:
										((IDisposable)process).Dispose();
										num3 = (int)((num2 * 561520193) ^ 0x2E3E29A4);
										continue;
										end_IL_0093:
										break;
									}
									break;
								}
							}
						}
						return true;
					}
					}
					break;
				}
			}
		}
		catch
		{
			return false;
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static bool _Ab(string P_0, string P_1)
	{
		string[] array = new string[5]
		{
			"Copy-Item -LiteralPath '",
			P_0.Replace("'", "''"),
			"' -Destination '",
			P_1.Replace("'", "''"),
			null
		};
		while (true)
		{
			int num = 584128362;
			while (true)
			{
				uint num2;
				switch ((num2 = (uint)(num ^ 0x40B6BF33)) % 3)
				{
				case 0u:
					break;
				case 2u:
					goto IL_0071;
				default:
					_e(string.Concat(array));
					try
					{
						return File.Exists(P_1) && new FileInfo(P_1).Length == 171288;
					}
					catch
					{
						return false;
					}
				}
				break;
				IL_0071:
				array[4] = "' -Force";
				num = 1041248806;
			}
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static bool _JD(string P_0, string P_1)
	{
		string[] array = new string[5] { "Set-Content -LiteralPath '", null, null, null, null };
		bool result = default;
		while (true)
		{
			int num = -2081814216;
			while (true)
			{
				uint num2;
				switch ((num2 = (uint)(num ^ -713051963)) % 3)
				{
				case 0u:
					break;
				case 1u:
					goto IL_0034;
				default:
					_e(string.Concat(array));
					try
					{
						result = File.Exists(P_0) && File.ReadAllText(P_0).Trim() == P_1.Trim();
					}
					catch
					{
						while (true)
						{
							IL_009f:
							int num3 = -999087612;
							while (true)
							{
								switch ((num2 = (uint)(num3 ^ -713051963)) % 3)
								{
								case 0u:
									break;
								default:
									goto end_IL_00a4;
								case 2u:
									goto IL_00c1;
								case 1u:
									goto end_IL_00a4;
								}
								goto IL_009f;
								IL_00c1:
								result = false;
								num3 = (int)((num2 * 307487269) ^ 0x783B632);
								continue;
								end_IL_00a4:
								break;
							}
							break;
						}
					}
					return result;
				}
				break;
				IL_0034:
				array[1] = P_0.Replace("'", "''");
				array[2] = "' -Value '";
				array[3] = P_1;
				array[4] = "' -Encoding ASCII -Force";
				num = -1184411132;
			}
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static bool _lj(Assembly P_0, string P_1)
	{
		string text = Path.Combine(Path.GetTempPath(), "rd_" + Guid.NewGuid().ToString("N").Substring(0, 8) + ".exe");
		while (true)
		{
			int num = 22316716;
			while (true)
			{
				uint num2;
				switch ((num2 = (uint)(num ^ 0x1829DA0B)) % 5)
				{
				case 0u:
					break;
				case 4u:
				{
					int num3;
					if (_Vm(P_0, "rdr", text))
					{
						num = 857431739;
						num3 = num;
					}
					else
					{
						num = 1925656548;
						num3 = num;
					}
					continue;
				}
				case 1u:
					if (text != null)
					{
						num = 2048266604;
						continue;
					}
					goto IL_00b9;
				case 3u:
					text = null;
					num = (int)(num2 * 1072997375) ^ -797869910;
					continue;
				default:
					{
						if (_Ab(text, P_1))
						{
							try
							{
								File.Delete(text);
							}
							catch
							{
							}
							return true;
						}
						goto IL_00b9;
					}
					IL_00b9:
					if (text != null)
					{
						try
						{
							File.Delete(text);
						}
						catch
						{
						}
					}
					return _4A(P_0, P_1);
				}
				break;
			}
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static bool _1b(string P_0, out string P_1)
	{
		P_1 = "";
		bool result = default;
		try
		{
			List<string> list = _Ah(P_0);
			int num3 = default;
			bool flag = default;
			string[] manifestResourceNames = default;
			int num4 = default;
			string[] array = default;
			int num8 = default;
			Assembly executingAssembly = default;
			bool flag2 = default;
			string text = default;
			int num22 = default;
			string text5 = default;
			int num21 = default;
			while (true)
			{
				IL_000e:
				int num = -1841961980;
				while (true)
				{
					uint num2;
					switch ((num2 = (uint)(num ^ -1790896471)) % 38)
					{
					case 22u:
						break;
					case 5u:
						goto end_IL_0013;
					case 0u:
					{
						int num6;
						if (num3 < list.Count)
						{
							num = -1671602969;
							num6 = num;
						}
						else
						{
							num = -288006842;
							num6 = num;
						}
						continue;
					}
					case 30u:
						flag = true;
						num = (int)((num2 * 1346400475) ^ 0x5820B20D);
						continue;
					case 9u:
					{
						int num12;
						if (!(manifestResourceNames[num4] == "rdr"))
						{
							num = -2139844872;
							num12 = num;
						}
						else
						{
							num = -1073462397;
							num12 = num;
						}
						continue;
					}
					case 25u:
						num = ((int)num2 * -96572869) ^ -1792753315;
						continue;
					case 21u:
						array = new string[3] { "无畏契约登录器", "aclos-launcher", "AclosGameProxy" };
						num = -1602682480;
						continue;
					case 17u:
					{
						int num42;
						if (Process.GetProcessesByName(array[num8]).Length > 0)
						{
							num = -132111555;
							num42 = num;
						}
						else
						{
							num = -424073327;
							num42 = num;
						}
						continue;
					}
					case 36u:
						result = false;
						num = ((int)num2 * -56954532) ^ -763250817;
						continue;
					case 28u:
						num3 = 0;
						num = (int)(num2 * 1069963541) ^ -365166065;
						continue;
					case 31u:
						executingAssembly = Assembly.GetExecutingAssembly();
						num = -348953228;
						continue;
					case 34u:
						num8++;
						num = -742486652;
						continue;
					case 15u:
						flag = false;
						num = -1201838684;
						continue;
					case 24u:
						flag2 = true;
						num = -10285877;
						continue;
					case 18u:
						text = manifestResourceNames[num4];
						num = -2087597230;
						continue;
					case 7u:
					{
						int num10;
						if (!flag2)
						{
							num = -1603491510;
							num10 = num;
						}
						else
						{
							num = -97304255;
							num10 = num;
						}
						continue;
					}
					case 12u:
						flag2 = false;
						num = ((int)num2 * -160693581) ^ 0x1EDC010D;
						continue;
					case 32u:
					{
						int num43;
						int num44;
						if (!flag)
						{
							num43 = -1541994514;
							num44 = num43;
						}
						else
						{
							num43 = -387712273;
							num44 = num43;
						}
						num = num43 ^ (int)(num2 * 1535069922);
						continue;
					}
					case 4u:
						P_1 = "没有找到无畏时刻录制器目录：请先用官方登录器完整启动一次（让它创建 Cross），再点一次；若被安全软件拦截，请把本软件加入信任区。";
						result = false;
						goto end_IL_0013;
					case 33u:
					{
						if (text == null)
						{
							num = -2129105986;
							continue;
						}
						try
						{
							Process[] processesByName = Process.GetProcessesByName("recorder");
							int num15 = 0;
							while (true)
							{
								IL_04d2:
								if (num15 < processesByName.Length)
								{
									try
									{
										processesByName[num15].Kill();
									}
									catch
									{
									}
									num15++;
									goto IL_046c;
								}
								int num16 = -1059569196;
								goto IL_0471;
								IL_0471:
								while (true)
								{
									switch ((num2 = (uint)(num16 ^ -1790896471)) % 5)
									{
									case 4u:
										break;
									default:
										goto end_IL_04d2;
									case 2u:
										Thread.Sleep(700);
										num16 = ((int)num2 * -1182745401) ^ 0x50499DF8;
										continue;
									case 0u:
									{
										int num17;
										int num18;
										if (processesByName.Length > 0)
										{
											num17 = -883361357;
											num18 = num17;
										}
										else
										{
											num17 = -1378473682;
											num18 = num17;
										}
										num16 = num17 ^ ((int)num2 * -562773540);
										continue;
									}
									case 1u:
										goto IL_04d2;
									case 3u:
										goto end_IL_04d2;
									}
									break;
								}
								goto IL_046c;
								IL_046c:
								num16 = -179679165;
								goto IL_0471;
								continue;
								end_IL_04d2:
								break;
							}
						}
						catch
						{
						}
						int num19 = 0;
						while (true)
						{
							IL_04ec:
							int num20 = -876761603;
							while (true)
							{
								int num38;
								switch ((num2 = (uint)(num20 ^ -1790896471)) % 8)
								{
								case 2u:
									break;
								case 6u:
									num22 = 0;
									num20 = (int)((num2 * 1661639371) ^ 0x6F150F9C);
									continue;
								case 5u:
									text5 = "";
									num20 = (int)(num2 * 1969550955) ^ -1246458960;
									continue;
								case 0u:
								{
									string text2 = list[num22];
									if (_Li(text2))
									{
										num20 = -1994136848;
										continue;
									}
									try
									{
										if (!Directory.Exists(text2))
										{
											while (true)
											{
												IL_05bf:
												int num23 = -1891394850;
												while (true)
												{
													switch ((num2 = (uint)(num23 ^ -1790896471)) % 3)
													{
													case 0u:
														break;
													default:
														goto end_IL_05c4;
													case 2u:
														goto IL_05e2;
													case 1u:
														goto end_IL_05c4;
													}
													goto IL_05bf;
													IL_05e2:
													Directory.CreateDirectory(text2);
													num23 = (int)(num2 * 1644916898) ^ -2038622037;
													continue;
													end_IL_05c4:
													break;
												}
												break;
											}
										}
									}
									catch
									{
									}
									string text3 = Path.Combine(text2, "recorder.exe");
									string text4 = Path.Combine(text2, "version.txt");
									try
									{
										if (File.Exists(text3))
										{
											while (true)
											{
												IL_062a:
												int num24 = -540760892;
												while (true)
												{
													switch ((num2 = (uint)(num24 ^ -1790896471)) % 3)
													{
													case 0u:
														break;
													default:
														goto end_IL_062f;
													case 2u:
														goto IL_064d;
													case 1u:
														goto end_IL_062f;
													}
													goto IL_062a;
													IL_064d:
													_KD(text3, false);
													num24 = ((int)num2 * -228171666) ^ -1988645863;
													continue;
													end_IL_062f:
													break;
												}
												break;
											}
										}
									}
									catch
									{
									}
									try
									{
										if (File.Exists(text3))
										{
											while (true)
											{
												IL_0674:
												int num25 = -1731587176;
												while (true)
												{
													switch ((num2 = (uint)(num25 ^ -1790896471)) % 4)
													{
													case 2u:
														break;
													default:
														goto end_IL_0679;
													case 1u:
													{
														int num26;
														if (File.Exists(text3 + ".213.bak"))
														{
															num25 = -1506703082;
															num26 = num25;
														}
														else
														{
															num25 = -898728331;
															num26 = num25;
														}
														continue;
													}
													case 0u:
														File.Copy(text3, text3 + ".213.bak", overwrite: true);
														num25 = -1506703082;
														continue;
													case 3u:
														goto end_IL_0679;
													}
													goto IL_0674;
													continue;
													end_IL_0679:
													break;
												}
												break;
											}
										}
									}
									catch
									{
									}
									try
									{
										if (File.Exists(text4))
										{
											while (true)
											{
												IL_06ee:
												int num27 = -2005296140;
												while (true)
												{
													switch ((num2 = (uint)(num27 ^ -1790896471)) % 4)
													{
													case 2u:
														break;
													default:
														goto end_IL_06f3;
													case 1u:
													{
														int num28;
														if (!File.Exists(text4 + ".213.bak"))
														{
															num27 = -1620466562;
															num28 = num27;
														}
														else
														{
															num27 = -1452737395;
															num28 = num27;
														}
														continue;
													}
													case 3u:
														File.Copy(text4, text4 + ".213.bak", overwrite: true);
														num27 = -1452737395;
														continue;
													case 0u:
														goto end_IL_06f3;
													}
													goto IL_06ee;
													continue;
													end_IL_06f3:
													break;
												}
												break;
											}
										}
									}
									catch
									{
									}
									try
									{
										Stream manifestResourceStream = executingAssembly.GetManifestResourceStream(text);
										try
										{
											FileStream fileStream = File.Create(text3);
											try
											{
												if (manifestResourceStream != null)
												{
													while (true)
													{
														IL_0777:
														int num29 = -1491651600;
														while (true)
														{
															switch ((num2 = (uint)(num29 ^ -1790896471)) % 3)
															{
															case 2u:
																break;
															default:
																goto end_IL_077c;
															case 1u:
																goto IL_079a;
															case 0u:
																goto end_IL_077c;
															}
															goto IL_0777;
															IL_079a:
															manifestResourceStream.CopyTo(fileStream);
															num29 = ((int)num2 * -696344785) ^ 0x15D81252;
															continue;
															end_IL_077c:
															break;
														}
														break;
													}
												}
											}
											finally
											{
												if (fileStream != null)
												{
													while (true)
													{
														IL_07b9:
														int num30 = -680697108;
														while (true)
														{
															switch ((num2 = (uint)(num30 ^ -1790896471)) % 3)
															{
															case 2u:
																break;
															default:
																goto end_IL_07be;
															case 1u:
																goto IL_07dc;
															case 0u:
																goto end_IL_07be;
															}
															goto IL_07b9;
															IL_07dc:
															((IDisposable)fileStream).Dispose();
															num30 = ((int)num2 * -252889206) ^ 0x2B237B28;
															continue;
															end_IL_07be:
															break;
														}
														break;
													}
												}
											}
										}
										finally
										{
											if (manifestResourceStream != null)
											{
												while (true)
												{
													IL_07fa:
													int num31 = -915514582;
													while (true)
													{
														switch ((num2 = (uint)(num31 ^ -1790896471)) % 3)
														{
														case 0u:
															break;
														default:
															goto end_IL_07ff;
														case 2u:
															goto IL_081d;
														case 1u:
															goto end_IL_07ff;
														}
														goto IL_07fa;
														IL_081d:
														((IDisposable)manifestResourceStream).Dispose();
														num31 = ((int)num2 * -216049259) ^ 0x1499BC6;
														continue;
														end_IL_07ff:
														break;
													}
													break;
												}
											}
										}
										File.WriteAllText(text4, "1.6.7.2", Encoding.ASCII);
										while (true)
										{
											IL_0849:
											int num32 = -522759785;
											while (true)
											{
												switch ((num2 = (uint)(num32 ^ -1790896471)) % 3)
												{
												case 2u:
													break;
												default:
													goto end_IL_084e;
												case 1u:
													goto IL_086c;
												case 0u:
													goto end_IL_084e;
												}
												goto IL_0849;
												IL_086c:
												num19++;
												num32 = ((int)num2 * -267291077) ^ -1719785635;
												continue;
												end_IL_084e:
												break;
											}
											break;
										}
									}
									catch (Exception ex)
									{
										while (true)
										{
											IL_0889:
											int num33 = -397798767;
											while (true)
											{
												switch ((num2 = (uint)(num33 ^ -1790896471)) % 7)
												{
												case 0u:
													break;
												default:
													goto end_IL_088e;
												case 6u:
													num21++;
													num33 = -1333148759;
													continue;
												case 3u:
												{
													int num36;
													int num37;
													if (_Ee(executingAssembly, text4))
													{
														num36 = 1788916990;
														num37 = num36;
													}
													else
													{
														num36 = 1967112472;
														num37 = num36;
													}
													num33 = num36 ^ ((int)num2 * -1249232780);
													continue;
												}
												case 4u:
													num19++;
													num33 = (int)(num2 * 1155639942) ^ -1501963156;
													continue;
												case 1u:
													text5 = ex.Message;
													num33 = ((int)num2 * -866212752) ^ -267729794;
													continue;
												case 2u:
												{
													int num34;
													int num35;
													if (_lj(executingAssembly, text3))
													{
														num34 = 1774588592;
														num35 = num34;
													}
													else
													{
														num34 = 1543345468;
														num35 = num34;
													}
													num33 = num34 ^ (int)(num2 * 1815571130);
													continue;
												}
												case 5u:
													goto end_IL_088e;
												}
												goto IL_0889;
												continue;
												end_IL_088e:
												break;
											}
											break;
										}
									}
									goto default;
								}
								case 4u:
									num21 = 0;
									num20 = (int)((num2 * 1614757688) ^ 0x732B809C);
									continue;
								case 1u:
									num19++;
									num20 = (int)((num2 * 1396818108) ^ 0x168361A6);
									continue;
								default:
									num22++;
									goto IL_0953;
								case 7u:
									goto IL_0996;
									IL_0953:
									num38 = -1965454466;
									goto IL_0958;
									IL_0958:
									while (true)
									{
										switch ((num2 = (uint)(num38 ^ -1790896471)) % 10)
										{
										case 9u:
											break;
										case 5u:
											goto IL_0996;
										case 7u:
											P_1 = "已换成 1.6.7.2 (" + num21 + " 份被占用没换到, 不影响使用)";
											num38 = -1411637223;
											continue;
										case 2u:
											goto IL_09cf;
										case 1u:
											result = false;
											goto end_IL_04f1;
										case 6u:
											P_1 = "录制器没换成。先关掉登录器和游戏再试; 还不行就把本软件加进火绒/360 的信任区, 或用管理员身份运行一次 (原始报错: " + text5 + ")";
											num38 = -1518032874;
											continue;
										case 3u:
										{
											int num39;
											int num40;
											if (_Li(list[0]))
											{
												num39 = -688717759;
												num40 = num39;
											}
											else
											{
												num39 = -1048620305;
												num40 = num39;
											}
											num38 = num39 ^ (int)(num2 * 36868492);
											continue;
										}
										case 8u:
											P_1 = "已换成 1.6.7.2 (无畏时刻能录像了)";
											num38 = -166713371;
											continue;
										case 4u:
											num38 = (int)((num2 * 585053032) ^ 0x33036065);
											continue;
										default:
											result = true;
											goto end_IL_04f1;
										}
										break;
										IL_09cf:
										int num41;
										if (num21 > 0)
										{
											num38 = -1175468710;
											num41 = num38;
										}
										else
										{
											num38 = -2115851559;
											num41 = num38;
										}
									}
									goto IL_0953;
									IL_0996:
									if (num22 < list.Count)
									{
										goto case 0u;
									}
									num38 = -1014010056;
									goto IL_0958;
								}
								goto IL_04ec;
								continue;
								end_IL_04f1:
								break;
							}
							break;
						}
						goto end_IL_0013;
					}
					case 35u:
					{
						int num13;
						int num14;
						if (list.Count == 0)
						{
							num13 = 1169215847;
							num14 = num13;
						}
						else
						{
							num13 = 1715489195;
							num14 = num13;
						}
						num = num13 ^ (int)(num2 * 610251226);
						continue;
					}
					case 10u:
						goto end_IL_0013;
					case 6u:
						P_1 = "录制器已是 1.6.7.2 版, 无需更换";
						num = -1428929142;
						continue;
					case 14u:
						num = (int)((num2 * 1626937486) ^ 0x7D4CBC73);
						continue;
					case 13u:
					{
						int num11;
						if (num8 >= array.Length)
						{
							num = -422067551;
							num11 = num;
						}
						else
						{
							num = -1098133218;
							num11 = num;
						}
						continue;
					}
					case 8u:
						num = (int)((num2 * 323806211) ^ 0x82E542C);
						continue;
					case 1u:
					{
						int num9;
						if (num4 < manifestResourceNames.Length)
						{
							num = -508660340;
							num9 = num;
						}
						else
						{
							num = -2087597230;
							num9 = num;
						}
						continue;
					}
					case 3u:
						num8 = 0;
						num = (int)(num2 * 2137942478) ^ -148875953;
						continue;
					case 16u:
					{
						int num7;
						if (!_Li(list[num3]))
						{
							num = -1049787881;
							num7 = num;
						}
						else
						{
							num = -1585708383;
							num7 = num;
						}
						continue;
					}
					case 27u:
						text = null;
						num4 = 0;
						num = (int)(num2 * 520357347) ^ -128019509;
						continue;
					case 26u:
						num = (int)((num2 * 254460737) ^ 0x1C5D19B8);
						continue;
					case 29u:
						manifestResourceNames = executingAssembly.GetManifestResourceNames();
						num = ((int)num2 * -1932860308) ^ 0x5B8FCA1C;
						continue;
					case 19u:
						num4++;
						num = -295286114;
						continue;
					case 11u:
						result = true;
						num = ((int)num2 * -79037207) ^ 0x35107421;
						continue;
					case 20u:
						P_1 = "登录器还开着 —— 先把登录器关掉, 再点一次";
						num = -1415391131;
						continue;
					case 37u:
					{
						int num5;
						if (!manifestResourceNames[num4].EndsWith(".rdr", StringComparison.OrdinalIgnoreCase))
						{
							num = -1085698962;
							num5 = num;
						}
						else
						{
							num = -1073462397;
							num5 = num;
						}
						continue;
					}
					case 2u:
						num3++;
						num = -526642405;
						continue;
					default:
						P_1 = "exe 里没有内嵌录制器";
						result = false;
						goto end_IL_0013;
					}
					goto IL_000e;
					continue;
					end_IL_0013:
					break;
				}
				break;
			}
		}
		catch (Exception ex2)
		{
			while (true)
			{
				IL_0a7f:
				int num45 = -1598304089;
				while (true)
				{
					uint num2;
					switch ((num2 = (uint)(num45 ^ -1790896471)) % 4)
					{
					case 0u:
						break;
					default:
						goto end_IL_0a84;
					case 2u:
						P_1 = "换录制器失败: " + ex2.Message;
						num45 = -636599802;
						continue;
					case 3u:
						result = false;
						num45 = (int)((num2 * 538683372) ^ 0x37769698);
						continue;
					case 1u:
						goto end_IL_0a84;
					}
					goto IL_0a7f;
					continue;
					end_IL_0a84:
					break;
				}
				break;
			}
		}
		return result;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static string _Nk()
	{
		try
		{
			string text = Path.Combine(_Qj(), "下载引擎");
			if (Directory.Exists(text))
			{
				goto IL_001e;
			}
			goto IL_00ac;
			IL_001e:
			int num = -1173514913;
			goto IL_0023;
			IL_0023:
			string result = default;
			string text2 = default;
			while (true)
			{
				uint num2;
				switch ((num2 = (uint)(num ^ -820757882)) % 10)
				{
				case 3u:
					break;
				default:
					goto end_IL_0000;
				case 9u:
				{
					int num5;
					int num6;
					if (Directory.GetFiles(text).Length > 0)
					{
						num5 = -1806403411;
						num6 = num5;
					}
					else
					{
						num5 = -522178485;
						num6 = num5;
					}
					num = num5 ^ (int)(num2 * 1813317333);
					continue;
				}
				case 6u:
					result = text;
					num = ((int)num2 * -1534843831) ^ -1873925940;
					continue;
				case 2u:
					goto IL_00ac;
				case 4u:
				{
					int num7;
					int num8;
					if (Directory.Exists(text2))
					{
						num7 = 934407449;
						num8 = num7;
					}
					else
					{
						num7 = 1699743741;
						num8 = num7;
					}
					num = num7 ^ ((int)num2 * -730670296);
					continue;
				}
				case 1u:
					result = text2;
					num = (int)(num2 * 561137003) ^ -655855319;
					continue;
				case 7u:
				{
					int num3;
					int num4;
					if (Directory.GetFiles(text2).Length > 0)
					{
						num3 = 451161044;
						num4 = num3;
					}
					else
					{
						num3 = 463293632;
						num4 = num3;
					}
					num = num3 ^ (int)(num2 * 1358966819);
					continue;
				}
				case 5u:
					goto end_IL_0000;
				case 0u:
				case 8u:
					return result;
				}
				break;
			}
			goto IL_001e;
			IL_00ac:
			text2 = Path.Combine(Path.Combine(_1H(), "备份(别删,还原要用)"), "下载引擎");
			num = -172456926;
			goto IL_0023;
			end_IL_0000:;
		}
		catch
		{
		}
		return _dM();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static bool _IM()
	{
		string[] array = new string[3];
		string[] array2 = default;
		int num3 = default;
		bool result = default;
		while (true)
		{
			int num = 1554458352;
			while (true)
			{
				uint num2;
				switch ((num2 = (uint)(num ^ 0x31C568BC)) % 5)
				{
				case 3u:
					break;
				case 0u:
					array2 = array;
					num3 = 0;
					num = (int)((num2 * 943936734) ^ 0x4E66103A);
					continue;
				case 4u:
					array[2] = "AclosGameProxy";
					num = 103549523;
					continue;
				case 1u:
					array[0] = "无畏契约登录器";
					array[1] = "aclos-launcher";
					num = 212256513;
					continue;
				default:
					while (true)
					{
						if (num3 < array2.Length)
						{
							try
							{
								Process[] processesByName = Process.GetProcessesByName(array2[num3]);
								while (true)
								{
									IL_0088:
									int num4 = 1343912174;
									while (true)
									{
										switch ((num2 = (uint)(num4 ^ 0x31C568BC)) % 5)
										{
										case 2u:
											break;
										default:
											goto end_IL_008d;
										case 4u:
											result = true;
											return result;
										case 0u:
										{
											int num7;
											int num8;
											if (processesByName.Length <= 0)
											{
												num7 = -960251206;
												num8 = num7;
											}
											else
											{
												num7 = -1777064198;
												num8 = num7;
											}
											num4 = num7 ^ (int)(num2 * 1589099114);
											continue;
										}
										case 3u:
										{
											int num5;
											int num6;
											if (processesByName == null)
											{
												num5 = -1691484640;
												num6 = num5;
											}
											else
											{
												num5 = -230398153;
												num6 = num5;
											}
											num4 = num5 ^ (int)(num2 * 631597662);
											continue;
										}
										case 1u:
											goto end_IL_008d;
										}
										goto IL_0088;
										continue;
										end_IL_008d:
										break;
									}
									break;
								}
							}
							catch
							{
							}
							num3++;
							goto IL_0110;
						}
						int num9 = 1823855253;
						goto IL_0115;
						IL_0115:
						switch ((num2 = (uint)(num9 ^ 0x31C568BC)) % 4)
						{
						case 0u:
							break;
						case 2u:
							continue;
						case 1u:
							return false;
						default:
							return result;
						}
						goto IL_0110;
						IL_0110:
						num9 = 802871890;
						goto IL_0115;
					}
				}
				break;
			}
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static string _hf(string P_0)
	{
		string text = _nE(P_0);
		FileInfo fileInfo = default;
		while (true)
		{
			int num = -1158268134;
			while (true)
			{
				uint num2;
				switch ((num2 = (uint)(num ^ -451473539)) % 10)
				{
				case 7u:
					break;
				case 6u:
					return "无 (不影响换配音)";
				case 0u:
				{
					int num7;
					if (fileInfo.Length != 1822488)
					{
						num = -2103743756;
						num7 = num;
					}
					else
					{
						num = -621723508;
						num7 = num;
					}
					continue;
				}
				case 3u:
					return "已就绪";
				case 9u:
					fileInfo = new FileInfo(Path.Combine(text, _pd._gM));
					num = -335724403;
					continue;
				case 5u:
				{
					int num5;
					int num6;
					if (text != null)
					{
						num5 = 1413400095;
						num6 = num5;
					}
					else
					{
						num5 = 907937973;
						num6 = num5;
					}
					num = num5 ^ (int)(num2 * 411127112);
					continue;
				}
				case 2u:
				{
					int num8;
					int num9;
					if (!fileInfo.Exists)
					{
						num8 = 1136215827;
						num9 = num8;
					}
					else
					{
						num8 = 274497331;
						num9 = num8;
					}
					num = num8 ^ (int)(num2 * 208235623);
					continue;
				}
				case 8u:
				{
					int num3;
					int num4;
					if (Directory.Exists(text))
					{
						num3 = 1713622574;
						num4 = num3;
					}
					else
					{
						num3 = 541515679;
						num4 = num3;
					}
					num = num3 ^ (int)(num2 * 1361485709);
					continue;
				}
				case 4u:
					return "无";
				default:
					return "待更新";
				}
				break;
			}
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static bool _5h(string P_0, out string P_1)
	{
		P_1 = "";
		if (!_cl(out var text))
		{
			goto IL_0013;
		}
		goto IL_00cd;
		IL_0013:
		int num = 1217216646;
		goto IL_0018;
		IL_0018:
		string text3 = default;
		string text2 = default;
		while (true)
		{
			uint num2;
			switch ((num2 = (uint)(num ^ 0x23D79E42)) % 14)
			{
			case 10u:
				break;
			case 8u:
				return false;
			case 1u:
				text3 = _nE(P_0);
				num = 1268371610;
				continue;
			case 4u:
			{
				int num5;
				int num6;
				if (text3 == null)
				{
					num5 = 439150194;
					num6 = num5;
				}
				else
				{
					num5 = 279955025;
					num6 = num5;
				}
				num = num5 ^ (int)(num2 * 1072910168);
				continue;
			}
			case 12u:
				P_1 = "找不到登录器引擎目录: " + ((text3 == null) ? "?" : text3);
				num = 435421573;
				continue;
			case 3u:
				goto IL_00cd;
			case 11u:
				return false;
			case 5u:
			{
				int num3;
				int num4;
				if (Directory.Exists(text3))
				{
					num3 = -1686975344;
					num4 = num3;
				}
				else
				{
					num3 = -2059752398;
					num4 = num3;
				}
				num = num3 ^ ((int)num2 * -1576577024);
				continue;
			}
			case 2u:
				goto IL_0126;
			case 7u:
				return false;
			case 6u:
				P_1 = "需要联网复验一次 (" + text + ")";
				return false;
			case 0u:
				P_1 = text2;
				num = ((int)num2 * -60418587) ^ 0x289B8240;
				continue;
			case 13u:
				P_1 = "登录器正在运行 —— 先把所有【无畏契约登录器】窗口关掉再试。";
				num = 333465315;
				continue;
			default:
				goto IL_01a4;
			}
			break;
			IL_0126:
			int num7;
			if (!_IM())
			{
				num = 521990771;
				num7 = num;
			}
			else
			{
				num = 1917653277;
				num7 = num;
			}
		}
		goto IL_0013;
		IL_00cd:
		string path = default;
		int num8;
		if (!_JC(out path, out text2))
		{
			num = 2102473942;
			num8 = num;
		}
		else
		{
			num = 256231131;
			num8 = num;
		}
		goto IL_0018;
		IL_01a4:
		string text4 = _Gi();
		try
		{
			if (!Directory.Exists(text4))
			{
				while (true)
				{
					IL_01b4:
					int num9 = 1763675456;
					while (true)
					{
						uint num2;
						switch ((num2 = (uint)(num9 ^ 0x23D79E42)) % 3)
						{
						case 2u:
							break;
						default:
							goto end_IL_01b9;
						case 1u:
							goto IL_01d7;
						case 0u:
							goto end_IL_01b9;
						}
						goto IL_01b4;
						IL_01d7:
						Directory.CreateDirectory(text4);
						num9 = ((int)num2 * -1934716555) ^ -210444970;
						continue;
						end_IL_01b9:
						break;
					}
					break;
				}
			}
		}
		catch
		{
		}
		string[] array = new string[2];
		int num18 = default;
		int num11 = default;
		string text7 = default;
		string[] array2 = default;
		string text6 = default;
		long[] array4 = default;
		long[] array3 = default;
		bool result = default;
		while (true)
		{
			int num10 = 1916463181;
			while (true)
			{
				int num20;
				uint num2;
				switch ((num2 = (uint)(num10 ^ 0x23D79E42)) % 7)
				{
				case 2u:
					break;
				case 1u:
					num18 = 0;
					num11 = 0;
					goto IL_0491;
				case 4u:
					P_1 = "缺少 " + text7;
					return false;
				case 3u:
				{
					text7 = Path.Combine(path, array2[num11]);
					text6 = Path.Combine(text3, array2[num11]);
					int num21;
					if (File.Exists(text7))
					{
						num10 = 1306414008;
						num21 = num10;
					}
					else
					{
						num10 = 1168421419;
						num21 = num10;
					}
					continue;
				}
				case 6u:
					array[0] = _pd._gM;
					array[1] = _pd._Rf;
					array2 = array;
					array4 = new long[2] { 1822488L, 0L };
					num10 = (int)(num2 * 373726069) ^ -787272064;
					continue;
				case 0u:
					array4[1] = 5786984L;
					array3 = array4;
					num10 = ((int)num2 * -1916140690) ^ -483477830;
					continue;
				default:
					{
						string text5 = Path.Combine(text4, array2[num11]);
						try
						{
							if (File.Exists(text6))
							{
								while (true)
								{
									IL_0314:
									int num12 = 1098172531;
									while (true)
									{
										switch ((num2 = (uint)(num12 ^ 0x23D79E42)) % 5)
										{
										case 0u:
											break;
										default:
											goto end_IL_0319;
										case 2u:
											File.Copy(text6, text5, overwrite: true);
											num12 = (int)((num2 * 1797827574) ^ 0x7765E42D);
											continue;
										case 3u:
										{
											int num15;
											int num16;
											if (new FileInfo(text6).Length == array3[num11])
											{
												num15 = -1554830789;
												num16 = num15;
											}
											else
											{
												num15 = -2100121764;
												num16 = num15;
											}
											num12 = num15 ^ (int)(num2 * 352099249);
											continue;
										}
										case 1u:
										{
											int num13;
											int num14;
											if (File.Exists(text5))
											{
												num13 = -1501984097;
												num14 = num13;
											}
											else
											{
												num13 = -70639866;
												num14 = num13;
											}
											num12 = num13 ^ ((int)num2 * -1331377854);
											continue;
										}
										case 4u:
											goto end_IL_0319;
										}
										goto IL_0314;
										continue;
										end_IL_0319:
										break;
									}
									break;
								}
							}
						}
						catch
						{
						}
						try
						{
							_KD(text6, false);
							while (true)
							{
								IL_03ba:
								int num17 = 1828760231;
								while (true)
								{
									switch ((num2 = (uint)(num17 ^ 0x23D79E42)) % 4)
									{
									case 0u:
										break;
									default:
										goto end_IL_03bf;
									case 1u:
										File.Copy(text7, text6, overwrite: true);
										num17 = (int)((num2 * 1204642547) ^ 0x20E4F54E);
										continue;
									case 3u:
										num18++;
										num17 = (int)(num2 * 242257048) ^ -1167766368;
										continue;
									case 2u:
										goto end_IL_03bf;
									}
									goto IL_03ba;
									continue;
									end_IL_03bf:
									break;
								}
								break;
							}
						}
						catch (Exception ex)
						{
							while (true)
							{
								IL_0415:
								int num19 = 2053622093;
								while (true)
								{
									switch ((num2 = (uint)(num19 ^ 0x23D79E42)) % 3)
									{
									case 0u:
										break;
									case 1u:
										goto IL_0438;
									default:
										goto end_IL_041a;
									}
									goto IL_0415;
									IL_0438:
									P_1 = "覆盖 " + text6 + " 失败: " + ex.Message;
									result = false;
									num19 = 420408180;
									continue;
									end_IL_041a:
									break;
								}
								break;
							}
							goto IL_04ca;
						}
						num11++;
						goto IL_046a;
					}
					IL_04ca:
					return result;
					IL_046a:
					num20 = 1223532381;
					goto IL_046f;
					IL_0491:
					if (num11 < array2.Length)
					{
						goto case 3u;
					}
					num20 = 1738260272;
					goto IL_046f;
					IL_046f:
					switch ((num2 = (uint)(num20 ^ 0x23D79E42)) % 4)
					{
					case 0u:
						break;
					case 3u:
						goto IL_0491;
					case 2u:
						P_1 = "已就绪 (" + num18 + " 项, 备份: 原版)";
						return true;
					default:
						goto IL_04ca;
					}
					goto IL_046a;
				}
				break;
			}
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static bool _SD(string P_0, out string P_1)
	{
		P_1 = "";
		string text2 = default;
		string text3 = default;
		int num3 = default;
		string[] array2 = default;
		string[] array = default;
		int num5 = default;
		string text4 = default;
		bool result = default;
		while (true)
		{
			int num = 316239269;
			while (true)
			{
				int num12;
				uint num2;
				switch ((num2 = (uint)(num ^ 0x30B4E46E)) % 15)
				{
				case 12u:
					break;
				case 3u:
				{
					text2 = _nE(P_0);
					int num10;
					int num11;
					if (text2 == null)
					{
						num10 = 199436051;
						num11 = num10;
					}
					else
					{
						num10 = 2077496136;
						num11 = num10;
					}
					num = num10 ^ (int)(num2 * 334268261);
					continue;
				}
				case 4u:
					P_1 = "登录器正在运行 —— 先把所有【无畏契约登录器】窗口关掉再试。";
					num = 2001828760;
					continue;
				case 6u:
				{
					int num9;
					if (!_IM())
					{
						num = 219375213;
						num9 = num;
					}
					else
					{
						num = 1580960534;
						num9 = num;
					}
					continue;
				}
				case 9u:
					if (File.Exists(text3))
					{
						num = ((int)num2 * -402687821) ^ -1802569346;
						continue;
					}
					goto IL_0279;
				case 8u:
					num3 = 0;
					num = ((int)num2 * -438046626) ^ -1815044319;
					continue;
				case 0u:
					return false;
				case 10u:
					array2 = new string[2]
					{
						_pd._gM,
						null
					};
					num = (int)((num2 * 1889363172) ^ 0x380B06C6);
					continue;
				case 14u:
					array2[1] = _pd._Rf;
					array = array2;
					num5 = 0;
					num = ((int)num2 * -1988432782) ^ -1280593710;
					continue;
				case 1u:
					text4 = _Nk();
					num = 1502355083;
					continue;
				case 13u:
					text3 = Path.Combine(text4, array[num3]);
					num = 1982776925;
					continue;
				case 11u:
					P_1 = "找不到登录器引擎目录。";
					return false;
				case 5u:
				{
					int num7;
					int num8;
					if (Directory.Exists(text2))
					{
						num7 = 1342744757;
						num8 = num7;
					}
					else
					{
						num7 = 921362839;
						num8 = num7;
					}
					num = num7 ^ ((int)num2 * -1083185917);
					continue;
				}
				default:
				{
					string text = Path.Combine(text2, array[num3]);
					try
					{
						_KD(text, false);
						while (true)
						{
							IL_01ce:
							int num4 = 1613880566;
							while (true)
							{
								switch ((num2 = (uint)(num4 ^ 0x30B4E46E)) % 3)
								{
								case 2u:
									break;
								case 1u:
									goto IL_01f1;
								default:
									num5++;
									goto end_IL_01d3;
								}
								goto IL_01ce;
								IL_01f1:
								File.Copy(text3, text, overwrite: true);
								num4 = (int)((num2 * 1820147576) ^ 0x34587620);
								continue;
								end_IL_01d3:
								break;
							}
							break;
						}
					}
					catch (Exception ex)
					{
						while (true)
						{
							IL_0213:
							int num6 = 1955830323;
							while (true)
							{
								switch ((num2 = (uint)(num6 ^ 0x30B4E46E)) % 4)
								{
								case 0u:
									break;
								case 1u:
									P_1 = "还原 " + text + " 失败: " + ex.Message;
									num6 = 1495987256;
									continue;
								case 2u:
									result = false;
									num6 = (int)((num2 * 1425606169) ^ 0x1E488697);
									continue;
								default:
									goto end_IL_0218;
								}
								goto IL_0213;
								continue;
								end_IL_0218:
								break;
							}
							break;
						}
						goto IL_0343;
					}
					goto IL_0279;
				}
				case 7u:
					goto IL_030d;
					IL_0279:
					num3++;
					goto IL_027f;
					IL_027f:
					num12 = 1632608059;
					goto IL_0284;
					IL_0284:
					while (true)
					{
						switch ((num2 = (uint)(num12 ^ 0x30B4E46E)) % 7)
						{
						case 0u:
							break;
						case 6u:
							return false;
						case 3u:
						{
							int num13;
							int num14;
							if (num5 != 0)
							{
								num13 = -672276286;
								num14 = num13;
							}
							else
							{
								num13 = -1697603231;
								num14 = num13;
							}
							num12 = num13 ^ ((int)num2 * -393674092);
							continue;
						}
						case 1u:
							P_1 = "已还原 " + num5 + " 个原版引擎文件。";
							return true;
						case 5u:
							goto IL_030d;
						case 2u:
							P_1 = "备份里没有原版引擎 (" + text4 + ") —— 重新修复/安装一次登录器即可恢复。";
							num12 = 1693042247;
							continue;
						default:
							goto IL_0343;
						}
						break;
					}
					goto IL_027f;
					IL_0343:
					return result;
					IL_030d:
					if (num3 < array.Length)
					{
						goto case 13u;
					}
					num12 = 525801442;
					goto IL_0284;
				}
				break;
			}
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static string _EL()
	{
		return "C:/ProgramData/tencent/valorant.live/valorant.db";
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static string _WB()
	{
		return "C:/ProgramData/tencent/valorant.live/valorant.manifest";
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static string _BH()
	{
		string[] array = new string[3];
		string[] array2 = default;
		string environmentVariable = default;
		int num3 = default;
		int num5 = default;
		string[] array3 = default;
		string text = default;
		string result = default;
		while (true)
		{
			int num = 266050087;
			while (true)
			{
				int num4;
				uint num2;
				switch ((num2 = (uint)(num ^ 0x23750F3A)) % 12)
				{
				case 8u:
					break;
				case 7u:
					array2 = environmentVariable.Split(';');
					num = (int)((num2 * 14694182) ^ 0x6D4BECAB);
					continue;
				case 11u:
					num3 = 0;
					goto IL_0203;
				case 10u:
					num5++;
					num = 849273472;
					continue;
				case 1u:
					num = ((int)num2 * -889367923) ^ -47208395;
					continue;
				case 9u:
					array[0] = Path.Combine(_1H(), "node.exe");
					array[1] = "C:\\Program Files\\nodejs\\node.exe";
					array[2] = "C:\\Program Files (x86)\\nodejs\\node.exe";
					array3 = array;
					num5 = 0;
					num = 354610675;
					continue;
				case 4u:
					environmentVariable = Environment.GetEnvironmentVariable("PATH");
					if (environmentVariable != null)
					{
						num = 713642353;
						continue;
					}
					goto IL_0214;
				case 5u:
					text = array2[num3].Trim();
					num = 880841892;
					continue;
				case 3u:
				{
					int num7;
					if (File.Exists(array3[num5]))
					{
						num = 683984374;
						num7 = num;
					}
					else
					{
						num = 1568942648;
						num7 = num;
					}
					continue;
				}
				case 0u:
					return array3[num5];
				case 6u:
				{
					int num6;
					if (num5 < array3.Length)
					{
						num = 1189194033;
						num6 = num;
					}
					else
					{
						num = 1960683866;
						num6 = num;
					}
					continue;
				}
				default:
					{
						if (text.Length != 0)
						{
							try
							{
								string text2 = Path.Combine(text, "node.exe");
								if (File.Exists(text2))
								{
									while (true)
									{
										switch ((num2 = 1331989019u) % 3)
										{
										case 0u:
											break;
										default:
											goto end_IL_0198;
										case 2u:
											result = text2;
											return result;
										case 1u:
											goto end_IL_0198;
										}
										continue;
										end_IL_0198:
										break;
									}
								}
							}
							catch
							{
							}
						}
						num3++;
						goto IL_01dc;
					}
					IL_0203:
					if (num3 < array2.Length)
					{
						goto case 5u;
					}
					num4 = 1201417947;
					goto IL_01e1;
					IL_01e1:
					switch ((num2 = (uint)(num4 ^ 0x23750F3A)) % 4)
					{
					case 0u:
						break;
					case 3u:
						goto IL_0203;
					case 1u:
						goto IL_0214;
					default:
						return result;
					}
					goto IL_01dc;
					IL_0214:
					return null;
					IL_01dc:
					num4 = 1375505217;
					goto IL_01e1;
				}
				break;
			}
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static string _ff(string P_0)
	{
		if (P_0 == null)
		{
			while (true)
			{
				uint num;
				switch ((num = 1566474011u) % 3)
				{
				case 0u:
					continue;
				case 2u:
					return "\"\"";
				}
				break;
			}
		}
		return "\"" + P_0.Replace("\"", "\\\"") + "\"";
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static string _ak()
	{
		string text = null;
		try
		{
			string path = "C:\\ProgramData\\tencent\\valorant.live\\valorant.manifest";
			ulong num9 = default;
			int num4 = default;
			while (true)
			{
				IL_000b:
				int num = 1095503789;
				while (true)
				{
					uint num2;
					switch ((num2 = (uint)(num ^ 0x31C79230)) % 3)
					{
					case 0u:
						break;
					case 1u:
						if (File.Exists(path))
						{
							goto IL_0039;
						}
						goto end_IL_0010;
					default:
					{
						FileStream fileStream = File.OpenRead(path);
						try
						{
							byte[] array = new byte[28];
							while (true)
							{
								IL_0058:
								int num3 = 1735447618;
								while (true)
								{
									switch ((num2 = (uint)(num3 ^ 0x31C79230)) % 13)
									{
									case 10u:
										break;
									default:
										goto end_IL_005d;
									case 2u:
										num3 = ((int)num2 * -1766445406) ^ 0x3DD7A2B7;
										continue;
									case 6u:
									{
										int num7;
										int num8;
										if (array[1] == 77)
										{
											num7 = -1920908021;
											num8 = num7;
										}
										else
										{
											num7 = -1558420164;
											num8 = num7;
										}
										num3 = num7 ^ (int)(num2 * 1622803148);
										continue;
									}
									case 11u:
										text = num9.ToString("X16");
										num3 = 369056680;
										continue;
									case 8u:
									{
										int num10;
										int num11;
										if (array[2] != 65)
										{
											num10 = 2046549821;
											num11 = num10;
										}
										else
										{
											num10 = 1698372678;
											num11 = num10;
										}
										num3 = num10 ^ ((int)num2 * -210404613);
										continue;
									}
									case 0u:
									{
										int num14;
										if (num4 >= 16)
										{
											num3 = 1287117732;
											num14 = num3;
										}
										else
										{
											num3 = 488393491;
											num14 = num3;
										}
										continue;
									}
									case 5u:
										num9 = (num9 << 8) | array[num4];
										num4--;
										num3 = 598287717;
										continue;
									case 9u:
									{
										int num15;
										int num16;
										if (array[0] != 82)
										{
											num15 = -102579720;
											num16 = num15;
										}
										else
										{
											num15 = -787914201;
											num16 = num15;
										}
										num3 = num15 ^ (int)(num2 * 856859817);
										continue;
									}
									case 4u:
										num9 = 0uL;
										num3 = ((int)num2 * -220896768) ^ 0x6F9DC15B;
										continue;
									case 1u:
									{
										int num12;
										int num13;
										if (fileStream.Read(array, 0, 28) != 28)
										{
											num12 = -134670542;
											num13 = num12;
										}
										else
										{
											num12 = -1320470662;
											num13 = num12;
										}
										num3 = num12 ^ ((int)num2 * -320620619);
										continue;
									}
									case 12u:
									{
										int num5;
										int num6;
										if (array[3] == 78)
										{
											num5 = -2022494480;
											num6 = num5;
										}
										else
										{
											num5 = -664517736;
											num6 = num5;
										}
										num3 = num5 ^ ((int)num2 * -1441395184);
										continue;
									}
									case 3u:
										num4 = 23;
										num3 = (int)(num2 * 1325154222) ^ -1269811053;
										continue;
									case 7u:
										goto end_IL_005d;
									}
									goto IL_0058;
									continue;
									end_IL_005d:
									break;
								}
								break;
							}
						}
						finally
						{
							if (fileStream != null)
							{
								while (true)
								{
									IL_01f2:
									int num17 = 1056289045;
									while (true)
									{
										switch ((num2 = (uint)(num17 ^ 0x31C79230)) % 3)
										{
										case 0u:
											break;
										default:
											goto end_IL_01f7;
										case 2u:
											goto IL_0215;
										case 1u:
											goto end_IL_01f7;
										}
										goto IL_01f2;
										IL_0215:
										((IDisposable)fileStream).Dispose();
										num17 = ((int)num2 * -469120534) ^ 0x1537BEDA;
										continue;
										end_IL_01f7:
										break;
									}
									break;
								}
							}
						}
						goto end_IL_0010;
					}
					}
					goto IL_000b;
					IL_0039:
					num = (int)((num2 * 1225237265) ^ 0x63B3156);
					continue;
					end_IL_0010:
					break;
				}
				break;
			}
		}
		catch
		{
		}
		if (text == null)
		{
			goto IL_0234;
		}
		goto IL_0271;
		IL_0271:
		int num18;
		int num19;
		if (text != null)
		{
			num18 = 278941744;
			num19 = num18;
		}
		else
		{
			num18 = 758024835;
			num19 = num18;
		}
		goto IL_0239;
		IL_0234:
		num18 = 1256087855;
		goto IL_0239;
		IL_0239:
		while (true)
		{
			uint num2;
			switch ((num2 = (uint)(num18 ^ 0x31C79230)) % 5)
			{
			case 3u:
				break;
			case 4u:
				return null;
			case 1u:
				goto IL_0271;
			case 2u:
				text = _D("Rel.Fallback");
				num18 = 701645133;
				continue;
			default:
				return "https://cdn.val.qq.com/channels/china-public/releases/" + text + ".manifest";
			}
			break;
		}
		goto IL_0234;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static string _rB(string P_0, string P_1)
	{
		List<string> list = new List<string>();
		if (P_0 != null)
		{
			try
			{
				string[] array = new string[2];
				int num5 = default;
				string text = default;
				string fileName = default;
				string[] array2 = default;
				string[] files = default;
				int num8 = default;
				while (true)
				{
					IL_0014:
					int num = 1313130675;
					while (true)
					{
						uint num2;
						switch ((num2 = (uint)(num ^ 0x1F615DB5)) % 17)
						{
						case 3u:
							break;
						default:
							goto end_IL_0019;
						case 6u:
							num5 = 0;
							num = (int)((num2 * 1991318484) ^ 0x2E1DAF25);
							continue;
						case 15u:
							num = ((int)num2 * -1653270413) ^ 0x63D61F2E;
							continue;
						case 7u:
						{
							text = fileName.Substring(0, fileName.Length - array2[num5].Length);
							int num6;
							int num7;
							if (text.Length <= 0)
							{
								num6 = -1929913656;
								num7 = num6;
							}
							else
							{
								num6 = -1793313944;
								num7 = num6;
							}
							num = num6 ^ (int)(num2 * 1503893823);
							continue;
						}
						case 2u:
						{
							int num11;
							if (num5 < array2.Length)
							{
								num = 2025430864;
								num11 = num;
							}
							else
							{
								num = 906843151;
								num11 = num;
							}
							continue;
						}
						case 13u:
						{
							fileName = Path.GetFileName(files[num8]);
							int num9;
							if (fileName.Length <= array2[num5].Length)
							{
								num = 28852505;
								num9 = num;
							}
							else
							{
								num = 1427024730;
								num9 = num;
							}
							continue;
						}
						case 16u:
							num5++;
							num = ((int)num2 * -217510274) ^ 0x46D8A17E;
							continue;
						case 14u:
							list.Add(text);
							num = ((int)num2 * -1109524833) ^ 0x13EDD1E;
							continue;
						case 5u:
							num8++;
							num = 1681200078;
							continue;
						case 11u:
							files = Directory.GetFiles(P_0, "*" + array2[num5]);
							num = 1591551993;
							continue;
						case 10u:
							array2 = array;
							num = ((int)num2 * -1616623236) ^ -1766077978;
							continue;
						case 9u:
							num8 = 0;
							num = ((int)num2 * -2014057706) ^ -440072802;
							continue;
						case 0u:
						{
							int num10;
							if (num8 >= files.Length)
							{
								num = 215252603;
								num10 = num;
							}
							else
							{
								num = 1214247006;
								num10 = num;
							}
							continue;
						}
						case 1u:
							array[0] = "_Audio-WindowsClient.pak";
							array[1] = "_Text-WindowsClient.pak";
							num = 1812078060;
							continue;
						case 12u:
							num = (int)((num2 * 1048962903) ^ 0x4D456DAB);
							continue;
						case 8u:
						{
							int num3;
							int num4;
							if (list.Contains(text))
							{
								num3 = 1124137257;
								num4 = num3;
							}
							else
							{
								num3 = 1998246940;
								num4 = num3;
							}
							num = num3 ^ (int)(num2 * 1379914500);
							continue;
						}
						case 4u:
							goto end_IL_0019;
						}
						goto IL_0014;
						continue;
						end_IL_0019:
						break;
					}
					break;
				}
			}
			catch
			{
			}
		}
		if (P_1 != null)
		{
			goto IL_0231;
		}
		goto IL_034a;
		IL_034a:
		int num12;
		int num13;
		if (list.Contains("zh_CN"))
		{
			num12 = 796161680;
			num13 = num12;
		}
		else
		{
			num12 = 1122733534;
			num13 = num12;
		}
		goto IL_0236;
		IL_0236:
		StringBuilder stringBuilder = default;
		int num16 = default;
		while (true)
		{
			uint num2;
			switch ((num2 = (uint)(num12 ^ 0x1F615DB5)) % 16)
			{
			case 9u:
				break;
			case 0u:
				stringBuilder.Append(list[num16]);
				num16++;
				num12 = 1984934227;
				continue;
			case 10u:
				stringBuilder.Append(' ');
				num12 = (int)(num2 * 801833068) ^ -2114290547;
				continue;
			case 1u:
				stringBuilder = new StringBuilder();
				num12 = 307546168;
				continue;
			case 5u:
				goto IL_02d7;
			case 11u:
				list.Add("zh_CN");
				num12 = 796161680;
				continue;
			case 15u:
				goto IL_0313;
			case 6u:
				goto IL_032c;
			case 8u:
				goto IL_034a;
			case 2u:
				list.Add(P_1);
				num12 = ((int)num2 * -529609848) ^ -511047523;
				continue;
			case 13u:
				num16 = 0;
				num12 = ((int)num2 * -1156440631) ^ -615923661;
				continue;
			case 4u:
			{
				int num17;
				int num18;
				if (P_1.Length <= 0)
				{
					num17 = 1689195217;
					num18 = num17;
				}
				else
				{
					num17 = 948950510;
					num18 = num17;
				}
				num12 = num17 ^ ((int)num2 * -1933650085);
				continue;
			}
			case 7u:
			{
				int num14;
				int num15;
				if (!list.Contains(P_1))
				{
					num14 = -214766789;
					num15 = num14;
				}
				else
				{
					num14 = -1900398575;
					num15 = num14;
				}
				num12 = num14 ^ (int)(num2 * 1449030404);
				continue;
			}
			case 14u:
				list.Add("ace");
				num12 = 1760109460;
				continue;
			case 3u:
				num12 = ((int)num2 * -45990848) ^ -2008813165;
				continue;
			default:
				return stringBuilder.ToString();
			}
			break;
			IL_032c:
			int num19;
			if (num16 >= list.Count)
			{
				num12 = 1713787545;
				num19 = num12;
			}
			else
			{
				num12 = 595398154;
				num19 = num12;
			}
			continue;
			IL_0313:
			int num20;
			if (num16 <= 0)
			{
				num12 = 1929635957;
				num20 = num12;
			}
			else
			{
				num12 = 1163039279;
				num20 = num12;
			}
			continue;
			IL_02d7:
			int num21;
			if (list.Contains("ace"))
			{
				num12 = 1760109460;
				num21 = num12;
			}
			else
			{
				num12 = 1336870939;
				num21 = num12;
			}
		}
		goto IL_0231;
		IL_0231:
		num12 = 1863054817;
		goto IL_0236;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static bool _rC(string P_0, string P_1)
	{
		if (P_0 != null)
		{
			bool result = default;
			while (true)
			{
				int num = 1062804504;
				while (true)
				{
					uint num2;
					switch ((num2 = (uint)(num ^ 0x68F3BCF6)) % 3)
					{
					case 0u:
						break;
					case 1u:
						goto IL_0025;
					default:
						goto end_IL_0003;
					}
					break;
					IL_0025:
					if (string.IsNullOrEmpty(P_1))
					{
						num = ((int)num2 * -1583824349) ^ -344146981;
						continue;
					}
					try
					{
						string text = Path.Combine(P_0, P_1 + "_Audio-WindowsClient.pak");
						while (true)
						{
							IL_0053:
							int num3 = 28479105;
							while (true)
							{
								int num4;
								switch ((num2 = (uint)(num3 ^ 0x68F3BCF6)) % 4)
								{
								case 0u:
									break;
								default:
									goto end_IL_0058;
								case 3u:
									if (File.Exists(text))
									{
										num3 = ((int)num2 * -1778722402) ^ -1909563275;
										continue;
									}
									num4 = 0;
									goto IL_00a6;
								case 1u:
									num4 = ((new FileInfo(text).Length > 104857600) ? 1 : 0);
									goto IL_00a6;
								case 2u:
									goto end_IL_0058;
									IL_00a6:
									result = (byte)num4 != 0;
									num3 = 520395724;
									continue;
								}
								goto IL_0053;
								continue;
								end_IL_0058:
								break;
							}
							break;
						}
					}
					catch
					{
						result = false;
					}
					return result;
				}
				continue;
				end_IL_0003:
				break;
			}
		}
		return false;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static string _lE(string P_0)
	{
		if (P_0 == null)
		{
			goto IL_0006;
		}
		goto IL_007f;
		IL_0006:
		int num = -1964597170;
		goto IL_000b;
		IL_000b:
		string[] array2 = default;
		string[] array = default;
		while (true)
		{
			uint num2;
			switch ((num2 = (uint)(num ^ -917837209)) % 6)
			{
			case 5u:
				break;
			case 3u:
				return "(找不到 Paks 目录)";
			case 1u:
				array2 = new string[2] { "_Audio-WindowsClient.pak", "_Text-WindowsClient.pak" };
				num = -1740884221;
				continue;
			case 4u:
				array = array2;
				num = ((int)num2 * -471494332) ^ 0x481E497;
				continue;
			case 2u:
				goto IL_007f;
			default:
				goto IL_008f;
			}
			break;
		}
		goto IL_0006;
		IL_008f:
		int num3 = 0;
		int num7 = default;
		List<string> list = default;
		string item = default;
		string fileName = default;
		StringBuilder stringBuilder = default;
		int num10 = default;
		string text = default;
		long num11 = default;
		long num12 = default;
		while (true)
		{
			IL_0222:
			if (num3 < array.Length)
			{
				try
				{
					string[] files = Directory.GetFiles(P_0, "*" + array[num3]);
					while (true)
					{
						IL_00ad:
						int num4 = -882237038;
						while (true)
						{
							uint num2;
							switch ((num2 = (uint)(num4 ^ -917837209)) % 9)
							{
							case 8u:
								break;
							default:
								goto end_IL_00b2;
							case 4u:
							{
								int num8;
								if (num7 < files.Length)
								{
									num4 = -1180707218;
									num8 = num4;
								}
								else
								{
									num4 = -956299791;
									num8 = num4;
								}
								continue;
							}
							case 2u:
								num7++;
								num4 = -974455529;
								continue;
							case 6u:
								list.Add(item);
								num4 = ((int)num2 * -1565579237) ^ 0x15FC8BA4;
								continue;
							case 5u:
								num7 = 0;
								num4 = ((int)num2 * -966678730) ^ 0x59AEC7D1;
								continue;
							case 1u:
								num4 = (int)((num2 * 1525007720) ^ 0x4E5DF4D7);
								continue;
							case 7u:
								fileName = Path.GetFileName(files[num7]);
								num4 = -1938748237;
								continue;
							case 3u:
							{
								item = fileName.Substring(0, fileName.Length - array[num3].Length);
								int num5;
								int num6;
								if (list.Contains(item))
								{
									num5 = 612795622;
									num6 = num5;
								}
								else
								{
									num5 = 365868289;
									num6 = num5;
								}
								num4 = num5 ^ ((int)num2 * -1706145008);
								continue;
							}
							case 0u:
								goto end_IL_00b2;
							}
							goto IL_00ad;
							continue;
							end_IL_00b2:
							break;
						}
						break;
					}
				}
				catch
				{
				}
				num3++;
				goto IL_01b1;
			}
			int num9 = -443968767;
			goto IL_01b6;
			IL_01b6:
			while (true)
			{
				int num19;
				uint num2;
				switch ((num2 = (uint)(num9 ^ -917837209)) % 8)
				{
				case 3u:
					break;
				case 1u:
					list.Sort(StringComparer.OrdinalIgnoreCase);
					num9 = -2496222;
					continue;
				case 0u:
					return "(一个都没有)";
				case 7u:
					goto IL_0222;
				case 6u:
				{
					int num17;
					int num18;
					if (list.Count == 0)
					{
						num17 = -217799697;
						num18 = num17;
					}
					else
					{
						num17 = -1098875066;
						num18 = num17;
					}
					num9 = num17 ^ ((int)num2 * -1889567124);
					continue;
				}
				case 5u:
					stringBuilder = new StringBuilder();
					num10 = 0;
					num9 = (int)(num2 * 1711298059) ^ -649102222;
					continue;
				default:
					text = list[num10];
					num11 = 0L;
					num12 = 0L;
					try
					{
						string text2 = Path.Combine(P_0, text + "_Audio-WindowsClient.pak");
						while (true)
						{
							IL_029d:
							int num13 = -152838787;
							while (true)
							{
								switch ((num2 = (uint)(num13 ^ -917837209)) % 4)
								{
								case 3u:
									break;
								default:
									goto end_IL_02a2;
								case 2u:
								{
									int num14;
									int num15;
									if (File.Exists(text2))
									{
										num14 = -244345124;
										num15 = num14;
									}
									else
									{
										num14 = -609690331;
										num15 = num14;
									}
									num13 = num14 ^ (int)(num2 * 1866880419);
									continue;
								}
								case 1u:
									num11 = new FileInfo(text2).Length;
									num13 = (int)((num2 * 1330590787) ^ 0x4A5B9874);
									continue;
								case 0u:
									goto end_IL_02a2;
								}
								goto IL_029d;
								continue;
								end_IL_02a2:
								break;
							}
							break;
						}
					}
					catch
					{
					}
					try
					{
						string text3 = Path.Combine(P_0, text + "_Text-WindowsClient.pak");
						if (File.Exists(text3))
						{
							while (true)
							{
								IL_032a:
								int num16 = -2076829695;
								while (true)
								{
									switch ((num2 = (uint)(num16 ^ -917837209)) % 3)
									{
									case 0u:
										break;
									default:
										goto end_IL_032f;
									case 2u:
										goto IL_034d;
									case 1u:
										goto end_IL_032f;
									}
									goto IL_032a;
									IL_034d:
									num12 = new FileInfo(text3).Length;
									num16 = (int)((num2 * 631791827) ^ 0x54A0459F);
									continue;
									end_IL_032f:
									break;
								}
								break;
							}
						}
					}
					catch
					{
					}
					if (num10 > 0)
					{
						goto IL_0378;
					}
					goto IL_0491;
				case 2u:
					goto IL_0446;
					IL_0491:
					stringBuilder.Append(text);
					num19 = -696538148;
					goto IL_037d;
					IL_037d:
					while (true)
					{
						switch ((num2 = (uint)(num19 ^ -917837209)) % 12)
						{
						case 3u:
							break;
						case 6u:
							stringBuilder.Append(", ");
							num19 = -1544982022;
							continue;
						case 8u:
							goto IL_03da;
						case 7u:
							stringBuilder.Append((num11 > 0) ? "+文本" : ("(文本 " + num12 / 1024 + " KB)"));
							num19 = -1022519307;
							continue;
						case 10u:
							num10++;
							num19 = -548429062;
							continue;
						case 1u:
							goto IL_0446;
						case 4u:
							stringBuilder.Append(" 缺文本");
							num19 = -1022519307;
							continue;
						case 9u:
							goto IL_0477;
						case 5u:
							goto IL_0491;
						case 11u:
						{
							int num20;
							int num21;
							if (num11 <= 0)
							{
								num20 = 90445622;
								num21 = num20;
							}
							else
							{
								num20 = 774079844;
								num21 = num20;
							}
							num19 = num20 ^ ((int)num2 * -1150991869);
							continue;
						}
						case 2u:
							stringBuilder.Append("(语音 ").Append(num11 / 1048576).Append(" MB)");
							num19 = -1658262521;
							continue;
						default:
							return stringBuilder.ToString();
						}
						break;
						IL_0477:
						int num22;
						if (num11 > 0)
						{
							num19 = -1027702805;
							num22 = num19;
						}
						else
						{
							num19 = -1022519307;
							num22 = num19;
						}
						continue;
						IL_03da:
						int num23;
						if (num12 <= 0)
						{
							num19 = -399467506;
							num23 = num19;
						}
						else
						{
							num19 = -1481914792;
							num23 = num19;
						}
					}
					goto IL_0378;
					IL_0446:
					if (num10 < list.Count)
					{
						goto default;
					}
					num19 = -1406226421;
					goto IL_037d;
					IL_0378:
					num19 = -1221606055;
					goto IL_037d;
				}
				break;
			}
			goto IL_01b1;
			IL_01b1:
			num9 = -1718543856;
			goto IL_01b6;
		}
		IL_007f:
		list = new List<string>();
		num = -2104312120;
		goto IL_000b;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static string _HI(long P_0)
	{
		if (P_0 >= 1073741824)
		{
			goto IL_0009;
		}
		goto IL_0042;
		IL_0009:
		int num = -910634267;
		goto IL_000e;
		IL_000e:
		double num3 = default;
		while (true)
		{
			uint num2;
			switch ((num2 = (uint)(num ^ -797211522)) % 8)
			{
			case 2u:
				break;
			case 1u:
				goto IL_0042;
			case 4u:
				return num3.ToString("0.00") + " GB";
			case 3u:
				num3 = (double)P_0 / 1073741824.0;
				num = (int)((num2 * 1405811272) ^ 0x53DDD9C2);
				continue;
			case 0u:
				return ((double)P_0 / 1048576.0).ToString("0.0") + " MB";
			case 6u:
				goto IL_00d3;
			case 7u:
				return P_0 / 1024 + " KB";
			default:
				return P_0 + " B";
			}
			break;
			IL_00d3:
			int num4;
			if (P_0 >= 1024)
			{
				num = -1688334423;
				num4 = num;
			}
			else
			{
				num = -1951095237;
				num4 = num;
			}
		}
		goto IL_0009;
		IL_0042:
		int num5;
		if (P_0 >= 1048576)
		{
			num = -1424623426;
			num5 = num;
		}
		else
		{
			num = -731688952;
			num5 = num;
		}
		goto IL_000e;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static List<_6e> _iD(string P_0, string P_1)
	{
		List<_6e> list = new List<_6e>();
		List<string> list2 = default;
		int num3 = default;
		int num5 = default;
		string text = default;
		string fileName = default;
		_6e _6e2 = default;
		int num21 = default;
		int num15 = default;
		long num14 = default;
		while (true)
		{
			int num = -1746631878;
			while (true)
			{
				uint num2;
				switch ((num2 = (uint)(num ^ -703561174)) % 7)
				{
				case 5u:
					break;
				case 0u:
					list2 = new List<string>();
					num = -849421676;
					continue;
				case 3u:
				{
					int num28;
					int num29;
					if (!Directory.Exists(P_0))
					{
						num28 = 658866894;
						num29 = num28;
					}
					else
					{
						num28 = 1539780117;
						num29 = num28;
					}
					num = num28 ^ (int)(num2 * 2147176962);
					continue;
				}
				case 6u:
				{
					int num26;
					int num27;
					if (string.IsNullOrEmpty(P_0))
					{
						num26 = -1633944174;
						num27 = num26;
					}
					else
					{
						num26 = -1607827236;
						num27 = num26;
					}
					num = num26 ^ (int)(num2 * 2127353801);
					continue;
				}
				case 4u:
					num3 = 0;
					num = (int)((num2 * 585176424) ^ 0x216695EE);
					continue;
				case 1u:
					return list;
				default:
					while (true)
					{
						IL_02a6:
						if (num3 < _fA.Length)
						{
							try
							{
								string[] files = Directory.GetFiles(P_0, "*" + _fA[num3]);
								while (true)
								{
									IL_00cb:
									int num4 = -1717008101;
									while (true)
									{
										switch ((num2 = (uint)(num4 ^ -703561174)) % 11)
										{
										case 6u:
											break;
										default:
											goto end_IL_00d0;
										case 10u:
											num5 = 0;
											num4 = (int)(num2 * 1936667732) ^ -1867629100;
											continue;
										case 3u:
										{
											text = fileName.Substring(0, fileName.Length - _fA[num3].Length);
											int num9;
											int num10;
											if (text.Length <= 0)
											{
												num9 = 507753025;
												num10 = num9;
											}
											else
											{
												num9 = 707736398;
												num10 = num9;
											}
											num4 = num9 ^ ((int)num2 * -713741076);
											continue;
										}
										case 2u:
											list2.Add(text);
											num4 = (int)(num2 * 609435918) ^ -1509708389;
											continue;
										case 9u:
											fileName = Path.GetFileName(files[num5]);
											num4 = -779991774;
											continue;
										case 0u:
										{
											int num8;
											if (num5 >= files.Length)
											{
												num4 = -1621248993;
												num8 = num4;
											}
											else
											{
												num4 = -800082539;
												num8 = num4;
											}
											continue;
										}
										case 7u:
										{
											int num11;
											int num12;
											if (fileName.Length <= _fA[num3].Length)
											{
												num11 = 1718572557;
												num12 = num11;
											}
											else
											{
												num11 = 1969326567;
												num12 = num11;
											}
											num4 = num11 ^ (int)(num2 * 2141568526);
											continue;
										}
										case 5u:
										{
											int num6;
											int num7;
											if (list2.Contains(text))
											{
												num6 = -1655587603;
												num7 = num6;
											}
											else
											{
												num6 = -998431345;
												num7 = num6;
											}
											num4 = num6 ^ (int)(num2 * 202096822);
											continue;
										}
										case 4u:
											num5++;
											num4 = -1667639222;
											continue;
										case 1u:
											num4 = (int)((num2 * 1629712323) ^ 0x5FF71D74);
											continue;
										case 8u:
											goto end_IL_00d0;
										}
										goto IL_00cb;
										continue;
										end_IL_00d0:
										break;
									}
									break;
								}
							}
							catch
							{
							}
							num3++;
							goto IL_023a;
						}
						int num13 = -1260443602;
						goto IL_023f;
						IL_023f:
						while (true)
						{
							int num19;
							int num20;
							switch ((num2 = (uint)(num13 ^ -703561174)) % 9)
							{
							case 6u:
								break;
							case 0u:
								_6e2 = new _6e();
								num13 = -509316347;
								continue;
							case 4u:
								_6e2._BC = list2[num21];
								num13 = (int)(num2 * 1438078328) ^ -1003752653;
								continue;
							case 1u:
								goto IL_02a6;
							case 7u:
								num15 = 0;
								num13 = (int)(num2 * 776455495) ^ -1996619877;
								continue;
							case 8u:
								list2.Sort(StringComparer.OrdinalIgnoreCase);
								num21 = 0;
								num13 = (int)(num2 * 1249678009) ^ -571942819;
								continue;
							default:
								num14 = 0L;
								try
								{
									string text2 = Path.Combine(P_0, _6e2._BC + _fA[num15]);
									while (true)
									{
										IL_0341:
										int num16 = -1816929151;
										while (true)
										{
											switch ((num2 = (uint)(num16 ^ -703561174)) % 4)
											{
											case 0u:
												break;
											default:
												goto end_IL_0346;
											case 3u:
											{
												int num17;
												int num18;
												if (!File.Exists(text2))
												{
													num17 = 38073720;
													num18 = num17;
												}
												else
												{
													num17 = 1056352327;
													num18 = num17;
												}
												num16 = num17 ^ (int)(num2 * 1774590261);
												continue;
											}
											case 2u:
												num14 = new FileInfo(text2).Length;
												num16 = ((int)num2 * -309708201) ^ -1070577543;
												continue;
											case 1u:
												goto end_IL_0346;
											}
											goto IL_0341;
											continue;
											end_IL_0346:
											break;
										}
										break;
									}
								}
								catch
								{
								}
								if (num15 == 0)
								{
									goto IL_03b5;
								}
								goto IL_043e;
							case 3u:
								goto IL_0419;
							case 5u:
								goto IL_0457;
								IL_03b5:
								num19 = -702696310;
								goto IL_03ba;
								IL_043e:
								if (num15 != 4)
								{
									num19 = -1591151483;
									num20 = num19;
								}
								else
								{
									num19 = -1687008652;
									num20 = num19;
								}
								goto IL_03ba;
								IL_03ba:
								while (true)
								{
									switch ((num2 = (uint)(num19 ^ -703561174)) % 15)
									{
									case 0u:
										break;
									case 9u:
										num21++;
										num19 = -1879608643;
										continue;
									case 12u:
										goto IL_0419;
									case 11u:
										num15++;
										num19 = -1993847771;
										continue;
									case 7u:
										goto IL_043e;
									case 6u:
										goto IL_0457;
									case 13u:
										list.Add(_6e2);
										num19 = ((int)num2 * -108524379) ^ 0x7D7A18;
										continue;
									case 1u:
										_6e2._TL = P_1 != null && P_1.Length > 0 && _6e2._BC.Equals(P_1, StringComparison.OrdinalIgnoreCase);
										num19 = -941134779;
										continue;
									case 10u:
										num19 = ((int)num2 * -1642175791) ^ 0x31A1A89F;
										continue;
									case 8u:
									{
										int num24;
										int num25;
										if (_6e2._yh <= 0)
										{
											num24 = 1742428382;
											num25 = num24;
										}
										else
										{
											num24 = 658634016;
											num25 = num24;
										}
										num19 = num24 ^ ((int)num2 * -1331713376);
										continue;
									}
									case 14u:
									{
										int num22;
										int num23;
										if (_6e2._hK <= 0)
										{
											num22 = 1185476727;
											num23 = num22;
										}
										else
										{
											num22 = 1124410244;
											num23 = num22;
										}
										num19 = num22 ^ (int)(num2 * 430715837);
										continue;
									}
									case 2u:
										_6e2._yh = num14;
										num19 = (int)((num2 * 1203560016) ^ 0x4C614D67);
										continue;
									case 4u:
										_6e2._hK = num14;
										num19 = ((int)num2 * -677218763) ^ -1964356828;
										continue;
									case 3u:
										_6e2._Vf += num14;
										num19 = -1164009625;
										continue;
									default:
										return list;
									}
									break;
								}
								goto IL_03b5;
								IL_0457:
								if (num21 < list2.Count)
								{
									goto case 0u;
								}
								num19 = -1307015083;
								goto IL_03ba;
								IL_0419:
								if (num15 < _fA.Length)
								{
									goto default;
								}
								num19 = -1096131480;
								goto IL_03ba;
							}
							break;
						}
						goto IL_023a;
						IL_023a:
						num13 = -403771805;
						goto IL_023f;
					}
				}
				break;
			}
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static bool _bE(string P_0, List<string> P_1, string P_2, out string P_3, Action<string> P_4)
	{
		P_3 = "";
		int num6 = default;
		List<string> list2 = default;
		int num8 = default;
		string text = default;
		int num10 = default;
		int num9 = default;
		long num3 = default;
		List<string> list = default;
		StringBuilder stringBuilder = default;
		while (true)
		{
			int num = 103626051;
			while (true)
			{
				int num7;
				uint num2;
				switch ((num2 = (uint)(num ^ 0x1F40B48E)) % 24)
				{
				case 5u:
					break;
				case 22u:
					if (P_4 != null)
					{
						num = ((int)num2 * -24434411) ^ 0x33B32D31;
						continue;
					}
					goto IL_0512;
				case 12u:
					num6 = 0;
					num = (int)((num2 * 1293519865) ^ 0xB00D2FD);
					continue;
				case 15u:
					return false;
				case 13u:
					list2 = new List<string>();
					num8 = 0;
					goto IL_0455;
				case 6u:
				{
					int num18;
					int num19;
					if (!text.Equals(P_2, StringComparison.OrdinalIgnoreCase))
					{
						num18 = -408037227;
						num19 = num18;
					}
					else
					{
						num18 = -1196794988;
						num19 = num18;
					}
					num = num18 ^ (int)(num2 * 1705794564);
					continue;
				}
				case 9u:
					P_3 = "找不到游戏 Paks 目录。";
					num = 1003786089;
					continue;
				case 11u:
					num10 = num9;
					num = 263412922;
					continue;
				case 14u:
				{
					int num27;
					int num28;
					if (P_1.Count == 0)
					{
						num27 = -1188508052;
						num28 = num27;
					}
					else
					{
						num27 = -1497924356;
						num28 = num27;
					}
					num = num27 ^ (int)(num2 * 928659311);
					continue;
				}
				case 23u:
					return false;
				case 19u:
					text = P_1[num8];
					num = 1375461894;
					continue;
				case 18u:
					num9 = 0;
					num = (int)((num2 * 799156190) ^ 0x5B0FC41E);
					continue;
				case 16u:
				{
					int num25;
					int num26;
					if (P_2 == null)
					{
						num25 = -2145186731;
						num26 = num25;
					}
					else
					{
						num25 = -1364128089;
						num26 = num25;
					}
					num = num25 ^ (int)(num2 * 1045180527);
					continue;
				}
				case 20u:
				{
					int num24;
					if (P_1 == null)
					{
						num = 288845062;
						num24 = num;
					}
					else
					{
						num = 348035768;
						num24 = num;
					}
					continue;
				}
				case 0u:
					P_3 = "没勾要删的语言包。";
					num = 1064507553;
					continue;
				case 21u:
				{
					int num20;
					int num21;
					if (string.IsNullOrEmpty(P_0))
					{
						num20 = -35664960;
						num21 = num20;
					}
					else
					{
						num20 = -53711318;
						num21 = num20;
					}
					num = num20 ^ ((int)num2 * -2091274093);
					continue;
				}
				case 3u:
				{
					int num16;
					int num17;
					if (Directory.Exists(P_0))
					{
						num16 = -1831325758;
						num17 = num16;
					}
					else
					{
						num16 = -1063527841;
						num17 = num16;
					}
					num = num16 ^ (int)(num2 * 866834232);
					continue;
				}
				case 17u:
				{
					int num4;
					int num5;
					if (P_2.Length <= 0)
					{
						num4 = -391335153;
						num5 = num4;
					}
					else
					{
						num4 = -974750430;
						num5 = num4;
					}
					num = num4 ^ (int)(num2 * 1843912194);
					continue;
				}
				case 8u:
					num3 = 0L;
					num = 917621748;
					continue;
				case 1u:
					P_4("跳过 " + text + ": 游戏现在用的就是它, 不能删。");
					goto IL_0512;
				case 2u:
					list.Add(text + " (正在使用)");
					num = 2101158720;
					continue;
				case 4u:
					list = new List<string>();
					num = (int)((num2 * 622681992) ^ 0x610FA063);
					continue;
				default:
				{
					string text2 = Path.Combine(P_0, text + _fA[num6]);
					try
					{
						if (File.Exists(text2))
						{
							goto IL_0331;
						}
						while (true)
						{
							switch ((num2 = 71636491u) % 3)
							{
							case 0u:
								continue;
							case 1u:
								goto end_IL_02f9;
							}
							goto IL_0331;
							continue;
							end_IL_02f9:
							break;
						}
						goto end_IL_02f0;
						IL_0331:
						long length = new FileInfo(text2).Length;
						try
						{
							File.SetAttributes(text2, FileAttributes.Normal);
						}
						catch
						{
						}
						File.Delete(text2);
						while (true)
						{
							IL_0357:
							int num22 = 50098503;
							while (true)
							{
								switch ((num2 = (uint)(num22 ^ 0x1F40B48E)) % 4)
								{
								case 3u:
									break;
								default:
									goto end_IL_035c;
								case 1u:
									num3 += length;
									num22 = ((int)num2 * -844255298) ^ -380803856;
									continue;
								case 0u:
									num9++;
									num22 = (int)((num2 * 1339136684) ^ 0xBA5D808);
									continue;
								case 2u:
									goto end_IL_035c;
								}
								goto IL_0357;
								continue;
								end_IL_035c:
								break;
							}
							break;
						}
						end_IL_02f0:;
					}
					catch (Exception ex)
					{
						while (true)
						{
							IL_03ab:
							int num23 = 212215085;
							while (true)
							{
								switch ((num2 = (uint)(num23 ^ 0x1F40B48E)) % 3)
								{
								case 0u:
									break;
								default:
									goto end_IL_03b0;
								case 2u:
									goto IL_03ce;
								case 1u:
									goto end_IL_03b0;
								}
								goto IL_03ab;
								IL_03ce:
								list2.Add(Path.GetFileName(text2) + " (" + ex.Message + ")");
								num23 = 824135331;
								continue;
								end_IL_03b0:
								break;
							}
							break;
						}
					}
					num6++;
					goto IL_0406;
				}
				case 7u:
					goto IL_04fa;
					IL_04fa:
					if (num6 < _fA.Length)
					{
						goto default;
					}
					num7 = 1061845926;
					goto IL_040b;
					IL_0512:
					num8++;
					num7 = 46062150;
					goto IL_040b;
					IL_040b:
					while (true)
					{
						switch ((num2 = (uint)(num7 ^ 0x1F40B48E)) % 13)
						{
						case 0u:
							break;
						case 5u:
							goto IL_0455;
						case 9u:
							stringBuilder.Append("\n没删 (正在用的): ").Append(string.Join(", ", list.ToArray()));
							num7 = 972046865;
							continue;
						case 12u:
							goto IL_049b;
						case 10u:
							goto IL_04fa;
						case 11u:
							goto IL_0512;
						case 3u:
							goto IL_0522;
						case 2u:
						{
							int num11;
							int num12;
							if (P_4 == null)
							{
								num11 = 754656930;
								num12 = num11;
							}
							else
							{
								num11 = 501806692;
								num12 = num11;
							}
							num7 = num11 ^ (int)(num2 * 807999453);
							continue;
						}
						case 8u:
							P_4("已清理 " + text + ": 删掉 " + (num9 - num10) + " 个文件");
							num7 = 1671580458;
							continue;
						case 4u:
							return num9 > 0;
						case 7u:
							stringBuilder.Append("\n没删掉: ").Append(string.Join(", ", list2.ToArray()));
							stringBuilder.Append("\n(多半是游戏或登录器还占着这几个文件, 完全退出后再试一次。)");
							num7 = 857357562;
							continue;
						case 1u:
							goto IL_0619;
						default:
							return false;
						}
						break;
						IL_0619:
						int num13;
						if (list2.Count > 0)
						{
							num7 = 109260037;
							num13 = num7;
						}
						else
						{
							num7 = 857357562;
							num13 = num7;
						}
						continue;
						IL_0522:
						P_3 = stringBuilder.ToString();
						int num14;
						if (list2.Count == 0)
						{
							num7 = 1287689899;
							num14 = num7;
						}
						else
						{
							num7 = 193232404;
							num14 = num7;
						}
						continue;
						IL_049b:
						stringBuilder = new StringBuilder();
						stringBuilder.Append("删掉 ").Append(num9).Append(" 个文件, 腾出 ")
							.Append(_HI(num3))
							.Append("。");
						int num15;
						if (list.Count > 0)
						{
							num7 = 367270391;
							num15 = num7;
						}
						else
						{
							num7 = 972046865;
							num15 = num7;
						}
					}
					goto IL_0406;
					IL_0406:
					num7 = 752993699;
					goto IL_040b;
					IL_0455:
					if (num8 < P_1.Count)
					{
						goto case 19u;
					}
					num7 = 406691103;
					goto IL_040b;
				}
				break;
			}
		}
	}

	public static bool _ke()
	{
		bool result = default;
		try
		{
			if (_Wi != null)
			{
				goto IL_0007;
			}
			int num = 0;
			goto IL_0039;
			IL_0039:
			result = (byte)num != 0;
			int num2 = 1792021764;
			goto IL_000c;
			IL_0007:
			num2 = 180358803;
			goto IL_000c;
			IL_000c:
			uint num3;
			switch ((num3 = (uint)(num2 ^ 0x258F71F5)) % 3)
			{
			case 0u:
				break;
			default:
				goto end_IL_0000;
			case 1u:
				goto IL_0029;
			case 2u:
				goto end_IL_0000;
			}
			goto IL_0007;
			IL_0029:
			num = ((!_Wi.HasExited) ? 1 : 0);
			goto IL_0039;
			end_IL_0000:;
		}
		catch
		{
			result = false;
		}
		return result;
	}

	public static void _MM()
	{
		_oC = true;
		try
		{
			if (_Wi == null)
			{
				return;
			}
			while (true)
			{
				int num = -1203104736;
				while (true)
				{
					uint num2;
					switch ((num2 = (uint)(num ^ -1078934765)) % 4)
					{
					case 0u:
						break;
					default:
						return;
					case 3u:
					{
						int num3;
						int num4;
						if (_Wi.HasExited)
						{
							num3 = -264005098;
							num4 = num3;
						}
						else
						{
							num3 = -583481915;
							num4 = num3;
						}
						num = num3 ^ (int)(num2 * 883848217);
						continue;
					}
					case 1u:
						_Wi.Kill();
						num = ((int)num2 * -1294846176) ^ -147172019;
						continue;
					case 2u:
						return;
					}
					break;
				}
			}
		}
		catch
		{
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static bool _8H(string P_0, out string P_1, Action<string> P_2, Action<int, string> P_3 = null, bool P_4 = false)
	{
		P_1 = "";
		string text2 = default;
		string text4 = default;
		string text3 = default;
		string text6 = default;
		string text14 = default;
		string text11 = default;
		ProcessStartInfo processStartInfo = default;
		string text = default;
		string text15 = default;
		string text13 = default;
		string text16 = default;
		string text5 = default;
		bool flag = default;
		int num4 = default;
		double[] array = default;
		int num8 = default;
		string text8 = default;
		int arg = default;
		DateTime dateTime = default;
		_VB vB = default;
		bool result = default;
		Thread thread = default;
		DateTime utcNow = default;
		string[] array3 = default;
		int result4 = default;
		int result2 = default;
		string[] array2 = default;
		string text9 = default;
		double result3 = default;
		while (true)
		{
			int num = -128718032;
			while (true)
			{
				string text12;
				uint num2;
				switch ((num2 = (uint)(num ^ -1801212159)) % 49)
				{
				case 41u:
					break;
				case 11u:
				{
					int num59;
					int num60;
					if (text2.Length != 0)
					{
						num59 = 1786421528;
						num60 = num59;
					}
					else
					{
						num59 = 1205563221;
						num60 = num59;
					}
					num = num59 ^ ((int)num2 * -1512775946);
					continue;
				}
				case 18u:
					P_1 = "缺少组件文件 (sdk) —— 工具文件不完整, 请重新下载。";
					num = -107663138;
					continue;
				case 0u:
					P_1 = "找不到 " + text4 + " —— 先让登录器跑一次, 或者用备份恢复。";
					num = -2066387261;
					continue;
				case 30u:
					text3 = _wc();
					num = -1971327880;
					continue;
				case 44u:
					P_1 = "找不到可用的下载引擎: 没找到 2.13 登录器本体, 机器上也没装 Node.js。";
					num = -2066274128;
					continue;
				case 12u:
				{
					int num54;
					if (_JC(out text6, out text14))
					{
						num = -1493647956;
						num54 = num;
					}
					else
					{
						num = -1777254516;
						num54 = num;
					}
					continue;
				}
				case 13u:
					text12 = _rB(text11, P_0);
					goto IL_019f;
				case 5u:
					P_2("  游戏: " + text3);
					num = -428016622;
					continue;
				case 35u:
					P_1 = "拿不到清单地址 (核心资源损坏或缺失: " + _HK() + "), 下载不了。";
					num = -1117872954;
					continue;
				case 34u:
					processStartInfo = new ProcessStartInfo();
					num = -1813085031;
					continue;
				case 24u:
					P_1 = "缺少 sdk\\dl.js —— 内嵌资源释放失败。";
					num = -1062496238;
					continue;
				case 7u:
					return false;
				case 48u:
					return false;
				case 14u:
					return false;
				case 8u:
				{
					text = Path.Combine(text6, "dl.js");
					int num66;
					if (File.Exists(text))
					{
						num = -2065366576;
						num66 = num;
					}
					else
					{
						num = -1207499413;
						num66 = num;
					}
					continue;
				}
				case 1u:
					P_1 = "找不到游戏目录。";
					return false;
				case 10u:
					return false;
				case 32u:
					return false;
				case 36u:
				{
					int num61;
					if (P_2 == null)
					{
						num = -1509633651;
						num61 = num;
					}
					else
					{
						num = -851029605;
						num61 = num;
					}
					continue;
				}
				case 6u:
					P_1 = "需要有效授权 (" + text15 + ")";
					num = -1242317793;
					continue;
				case 26u:
					P_1 = "缺少组件文件 (sdk) —— 工具文件不完整, 请重新下载。";
					num = -28328951;
					continue;
				case 42u:
				{
					_oC = false;
					int num55;
					if (string.IsNullOrEmpty(P_0))
					{
						num = -1697748132;
						num55 = num;
					}
					else
					{
						num = -191704621;
						num55 = num;
					}
					continue;
				}
				case 47u:
					return false;
				case 20u:
					text13 = "";
					num = ((int)num2 * -360361580) ^ 0x567095AA;
					continue;
				case 17u:
					P_1 = "没给语言码。";
					num = -1128639679;
					continue;
				case 46u:
				{
					int num49;
					if (!File.Exists(Path.Combine(text6, _pd._Rf)))
					{
						num = -1708525918;
						num49 = num;
					}
					else
					{
						num = -524096192;
						num49 = num;
					}
					continue;
				}
				case 15u:
					P_2("  清单: " + text2);
					num = -1154971054;
					continue;
				case 31u:
					text2 = _ak();
					num = ((int)num2 * -1811267593) ^ 0x3596096C;
					continue;
				case 2u:
					processStartInfo.FileName = text16;
					num = ((int)num2 * -1087241625) ^ -1042600488;
					continue;
				case 40u:
					return false;
				case 28u:
					P_1 = "找不到游戏 Paks 目录。";
					num = -1001441454;
					continue;
				case 19u:
					return false;
				case 37u:
				{
					text4 = _EL();
					int num67;
					if (File.Exists(text4.Replace('/', '\\')))
					{
						num = -1697251867;
						num67 = num;
					}
					else
					{
						num = -1047894928;
						num67 = num;
					}
					continue;
				}
				case 4u:
					P_1 = text14;
					num = (int)((num2 * 1901486368) ^ 0x211AC4ED);
					continue;
				case 45u:
					P_2("  语言: " + text5 + (P_4 ? ("   [极速] 只保留 " + P_0 + ", 其它语言包会被删掉") : "   (其它语言的包只保留, 不重下)"));
					num = -1509633651;
					continue;
				case 43u:
					if (P_4)
					{
						text12 = P_0 + " ace";
						goto IL_019f;
					}
					num = -488787560;
					continue;
				case 16u:
					text11 = _vC();
					num = -1760999527;
					continue;
				case 29u:
					return false;
				case 3u:
				{
					int num64;
					int num65;
					if (text2 == null)
					{
						num64 = -1292671523;
						num65 = num64;
					}
					else
					{
						num64 = -887916053;
						num65 = num64;
					}
					num = num64 ^ (int)(num2 * 1219896158);
					continue;
				}
				case 27u:
				{
					int num62;
					int num63;
					if (_cl(out text15))
					{
						num62 = 1571385981;
						num63 = num62;
					}
					else
					{
						num62 = 272936877;
						num63 = num62;
					}
					num = num62 ^ (int)(num2 * 1700136170);
					continue;
				}
				case 25u:
					return false;
				case 38u:
				{
					text16 = _8i(out flag, out text13);
					int num57;
					int num58;
					if (text16 == null)
					{
						num57 = -75682656;
						num58 = num57;
					}
					else
					{
						num57 = -2101339845;
						num58 = num57;
					}
					num = num57 ^ (int)(num2 * 1798973994);
					continue;
				}
				case 9u:
					P_2("语言包下载器启动");
					P_2("  引擎: " + text6 + "  (exe 内嵌, 自动释放)");
					P_2("  运行时: " + text13);
					P_2("          " + text16);
					num = -1721466633;
					continue;
				case 22u:
					flag = false;
					num = -215989668;
					continue;
				case 39u:
				{
					int num56;
					if (!File.Exists(Path.Combine(text6, _pd._gM)))
					{
						num = -996101457;
						num56 = num;
					}
					else
					{
						num = -1287149639;
						num56 = num;
					}
					continue;
				}
				case 23u:
				{
					int num52;
					int num53;
					if (text11 != null)
					{
						num52 = -139018527;
						num53 = num52;
					}
					else
					{
						num52 = -2127407684;
						num53 = num52;
					}
					num = num52 ^ (int)(num2 * 444548107);
					continue;
				}
				case 33u:
				{
					int num50;
					int num51;
					if (text3 != null)
					{
						num50 = 1101438378;
						num51 = num50;
					}
					else
					{
						num50 = 793459266;
						num51 = num50;
					}
					num = num50 ^ (int)(num2 * 1467683831);
					continue;
				}
				default:
					{
						if (flag)
						{
							try
							{
								processStartInfo.EnvironmentVariables["ELECTRON_RUN_AS_NODE"] = "1";
							}
							catch
							{
							}
						}
						processStartInfo.Arguments = _ff(text) + " " + _ff(text2) + " " + _ff(text3) + " " + _ff(text4) + " " + _ff(_WB()) + " " + text5;
						processStartInfo.UseShellExecute = false;
						while (true)
						{
							int num3 = -1991936105;
							while (true)
							{
								int num45;
								int num46;
								switch ((num2 = (uint)(num3 ^ -1801212159)) % 14)
								{
								case 5u:
									break;
								case 10u:
								{
									int num47;
									if (num4 < array.Length)
									{
										num3 = -1996433492;
										num47 = num3;
									}
									else
									{
										num3 = -525976004;
										num47 = num3;
									}
									continue;
								}
								case 8u:
									num8 = -1;
									num3 = ((int)num2 * -1555494266) ^ -1321127601;
									continue;
								case 6u:
									num4++;
									num3 = ((int)num2 * -1498433197) ^ -1652215415;
									continue;
								case 2u:
									text8 = "";
									num3 = ((int)num2 * -1523054548) ^ 0x7BAEA150;
									continue;
								case 11u:
									arg = 0;
									num3 = ((int)num2 * -1574209681) ^ 0x73850B01;
									continue;
								case 0u:
									processStartInfo.CreateNoWindow = true;
									num3 = ((int)num2 * -1422432516) ^ 0x356ECF74;
									continue;
								case 3u:
									num4 = 0;
									num3 = (int)(num2 * 1156793303) ^ -651641976;
									continue;
								case 12u:
									processStartInfo.RedirectStandardOutput = true;
									processStartInfo.RedirectStandardError = true;
									num3 = (int)(num2 * 209008319) ^ -11894155;
									continue;
								case 1u:
									array = new double[8];
									num3 = (int)((num2 * 1108926173) ^ 0x64EC3007);
									continue;
								case 7u:
									array[num4] = -1.0;
									num3 = -1869748627;
									continue;
								case 13u:
									dateTime = DateTime.MinValue;
									if (P_3 != null)
									{
										num3 = (int)(num2 * 626394102) ^ -1759590259;
										continue;
									}
									goto IL_089c;
								case 9u:
									processStartInfo.WorkingDirectory = text6;
									num3 = ((int)num2 * -1032203798) ^ -1140091575;
									continue;
								default:
									{
										P_3(0, "准备中");
										goto IL_089c;
									}
									IL_089c:
									try
									{
										ThreadStart threadStart = null;
										while (true)
										{
											IL_089f:
											int num5 = -284762962;
											while (true)
											{
												switch ((num2 = (uint)(num5 ^ -1801212159)) % 3)
												{
												case 0u:
													break;
												case 2u:
													goto IL_08c2;
												default:
													vB._wj = Process.Start(processStartInfo);
													try
													{
														if (vB._wj != null)
														{
															goto IL_092c;
														}
														while (true)
														{
															switch ((num2 = 1161197014u) % 3)
															{
															case 0u:
																continue;
															case 1u:
																P_1 = "启动下载引擎失败。";
																result = false;
																goto end_IL_08f0;
															}
															goto IL_092c;
															continue;
															end_IL_08f0:
															break;
														}
														goto end_IL_08e7;
														IL_092c:
														_Wi = vB._wj;
														try
														{
															if (threadStart == null)
															{
																goto IL_093c;
															}
															goto IL_09b9;
															IL_093c:
															int num6 = -63298032;
															goto IL_0941;
															IL_0941:
															while (true)
															{
																switch ((num2 = (uint)(num6 ^ -1801212159)) % 6)
																{
																case 5u:
																	break;
																default:
																	goto end_IL_0938;
																case 3u:
																	threadStart = vB._5;
																	num6 = (int)((num2 * 880094243) ^ 0xC97A8F3);
																	continue;
																case 0u:
																	thread.Start();
																	num6 = ((int)num2 * -1786579190) ^ 0x6B3BA1D;
																	continue;
																case 2u:
																	thread.IsBackground = true;
																	num6 = ((int)num2 * -1402153973) ^ -1266528015;
																	continue;
																case 1u:
																	goto IL_09b9;
																case 4u:
																	goto end_IL_0938;
																}
																break;
															}
															goto IL_093c;
															IL_09b9:
															thread = new Thread(threadStart);
															num6 = -3506739;
															goto IL_0941;
															end_IL_0938:;
														}
														catch
														{
														}
														while (true)
														{
															IL_0f9f:
															string text7;
															if ((text7 = vB._wj.StandardOutput.ReadLine()) != null)
															{
																if (text7.StartsWith("LOG|"))
																{
																	goto IL_09eb;
																}
																goto IL_0b34;
															}
															int num7 = -151066874;
															goto IL_09f0;
															IL_09f0:
															while (true)
															{
																string text10;
																switch ((num2 = (uint)(num7 ^ -1801212159)) % 46)
																{
																case 24u:
																	break;
																case 43u:
																	dateTime = utcNow.AddSeconds(10.0);
																	num7 = ((int)num2 * -1650870331) ^ -480275438;
																	continue;
																case 32u:
																	array3 = text7.Split('|');
																	num7 = (int)(num2 * 119894677) ^ -1056556689;
																	continue;
																case 3u:
																	vB._wj.WaitForExit(1800000);
																	num7 = ((int)num2 * -373297529) ^ 0x3E9E0BFE;
																	continue;
																case 42u:
																	goto IL_0b34;
																case 11u:
																{
																	int num27;
																	int num28;
																	if (array3.Length >= 2)
																	{
																		num27 = 729677994;
																		num28 = num27;
																	}
																	else
																	{
																		num27 = 1256715142;
																		num28 = num27;
																	}
																	num7 = num27 ^ ((int)num2 * -430649113);
																	continue;
																}
																case 20u:
																	result4 = 0;
																	num7 = ((int)num2 * -562723646) ^ -2120962272;
																	continue;
																case 45u:
																	text10 = "";
																	goto IL_0ba2;
																case 17u:
																	utcNow = DateTime.UtcNow;
																	num7 = ((int)num2 * -737671529) ^ -1268499889;
																	continue;
																case 33u:
																{
																	int num15;
																	int num16;
																	if (P_2 == null)
																	{
																		num15 = 574867252;
																		num16 = num15;
																	}
																	else
																	{
																		num15 = 1132806703;
																		num16 = num15;
																	}
																	num7 = num15 ^ ((int)num2 * -1778711117);
																	continue;
																}
																case 41u:
																{
																	int num21;
																	int num22;
																	if (P_2 == null)
																	{
																		num21 = -1153705663;
																		num22 = num21;
																	}
																	else
																	{
																		num21 = -543415576;
																		num22 = num21;
																	}
																	num7 = num21 ^ ((int)num2 * -1424080788);
																	continue;
																}
																case 12u:
																{
																	int num19;
																	int num20;
																	if (result2 >= array.Length)
																	{
																		num19 = 1736494806;
																		num20 = num19;
																	}
																	else
																	{
																		num19 = 746091594;
																		num20 = num19;
																	}
																	num7 = num19 ^ ((int)num2 * -2116081272);
																	continue;
																}
																case 2u:
																	goto IL_0c2d;
																case 28u:
																	text8 = array2[2];
																	num7 = (int)((num2 * 398124499) ^ 0x19AC7DD7);
																	continue;
																case 35u:
																	num8 = result4;
																	num7 = (int)(num2 * 1358531527) ^ -951615087;
																	continue;
																case 38u:
																	goto IL_0c74;
																case 7u:
																{
																	int num33;
																	int num34;
																	if (result4 != 0)
																	{
																		num33 = 549532580;
																		num34 = num33;
																	}
																	else
																	{
																		num33 = 1705546145;
																		num34 = num33;
																	}
																	num7 = num33 ^ (int)(num2 * 518970485);
																	continue;
																}
																case 8u:
																	P_3(arg, text9);
																	num7 = ((int)num2 * -31620750) ^ 0x4F61996F;
																	continue;
																case 27u:
																	P_2("  耗时 " + array2[3] + " 秒");
																	num7 = -144431523;
																	continue;
																case 16u:
																	if (text7.Length > 5)
																	{
																		text10 = text7.Substring(5);
																		goto IL_0ba2;
																	}
																	num7 = (int)(num2 * 1341333635) ^ -671271882;
																	continue;
																case 1u:
																{
																	int num23;
																	int num24;
																	if (array2.Length >= 2)
																	{
																		num23 = -1817349898;
																		num24 = num23;
																	}
																	else
																	{
																		num23 = -1208116684;
																		num24 = num23;
																	}
																	num7 = num23 ^ (int)(num2 * 610170720);
																	continue;
																}
																case 21u:
																{
																	int num13;
																	int num14;
																	if (P_3 == null)
																	{
																		num13 = -492891323;
																		num14 = num13;
																	}
																	else
																	{
																		num13 = -2114071809;
																		num14 = num13;
																	}
																	num7 = num13 ^ ((int)num2 * -569712358);
																	continue;
																}
																case 5u:
																	arg = (int)Math.Round(result3);
																	num7 = -188545970;
																	continue;
																case 25u:
																{
																	int num9;
																	int num10;
																	if (P_2 == null)
																	{
																		num9 = -110845421;
																		num10 = num9;
																	}
																	else
																	{
																		num9 = -1866434961;
																		num10 = num9;
																	}
																	num7 = num9 ^ ((int)num2 * -1426026298);
																	continue;
																}
																case 18u:
																	goto IL_0d98;
																case 36u:
																{
																	int num31;
																	int num32;
																	if (!double.TryParse(array3[2], out result3))
																	{
																		num31 = 1153390969;
																		num32 = num31;
																	}
																	else
																	{
																		num31 = 1513718888;
																		num32 = num31;
																	}
																	num7 = num31 ^ (int)(num2 * 840746938);
																	continue;
																}
																case 29u:
																	result2 = 0;
																	num7 = -32117414;
																	continue;
																case 6u:
																	result3 = 0.0;
																	result2 = 0;
																	num7 = ((int)num2 * -832004251) ^ -1920089448;
																	continue;
																case 39u:
																	goto IL_0e0b;
																case 26u:
																	int.TryParse(array3[1], out result2);
																	num7 = ((int)num2 * -712874948) ^ 0x209EEA3D;
																	continue;
																case 15u:
																	goto IL_0e4f;
																case 30u:
																	_Wi = null;
																	num7 = (int)(num2 * 1784261153) ^ -528956867;
																	continue;
																case 13u:
																{
																	int num29;
																	int num30;
																	if (!int.TryParse(array2[1], out result4))
																	{
																		num29 = -1301958072;
																		num30 = num29;
																	}
																	else
																	{
																		num29 = -1046466802;
																		num30 = num29;
																	}
																	num7 = num29 ^ ((int)num2 * -1638548796);
																	continue;
																}
																case 10u:
																	goto IL_0eb9;
																case 14u:
																{
																	int num25;
																	int num26;
																	if (!(DateTime.UtcNow >= dateTime))
																	{
																		num25 = -2009533599;
																		num26 = num25;
																	}
																	else
																	{
																		num25 = -1098189072;
																		num26 = num25;
																	}
																	num7 = num25 ^ ((int)num2 * -1775562165);
																	continue;
																}
																case 31u:
																	goto IL_0efd;
																case 44u:
																	P_3(arg, (array3.Length >= 4) ? array3[3] : "");
																	num7 = -253471590;
																	continue;
																case 37u:
																{
																	int num17;
																	int num18;
																	if (array3.Length >= 3)
																	{
																		num17 = -482324984;
																		num18 = num17;
																	}
																	else
																	{
																		num17 = -1003969810;
																		num18 = num17;
																	}
																	num7 = num17 ^ (int)(num2 * 1990839665);
																	continue;
																}
																case 23u:
																{
																	int num11;
																	int num12;
																	if (P_3 != null)
																	{
																		num11 = 1577479775;
																		num12 = num11;
																	}
																	else
																	{
																		num11 = 1769828280;
																		num12 = num11;
																	}
																	num7 = num11 ^ (int)(num2 * 416080446);
																	continue;
																}
																case 34u:
																	P_2("  " + text9);
																	num7 = -144431523;
																	continue;
																case 22u:
																	goto IL_0f9f;
																case 0u:
																	P_2("  进度 " + result3.ToString("0.0") + "%" + ((array3.Length >= 4) ? (" " + array3[3]) : ""));
																	num7 = -144431523;
																	continue;
																case 19u:
																	array2 = text7.Split('|');
																	num7 = ((int)num2 * -1317056472) ^ -1889505665;
																	continue;
																case 9u:
																	P_2("  " + text7.Substring(4));
																	num7 = -144431523;
																	continue;
																case 40u:
																	array[result2] = result3;
																	num7 = (int)(num2 * 957591726) ^ -795220172;
																	continue;
																default:
																	goto end_IL_0f9f;
																	IL_0ba2:
																	text9 = text10;
																	num7 = -176733860;
																	continue;
																}
																break;
																IL_0efd:
																int num35;
																if (array2.Length < 3)
																{
																	num7 = -2115893347;
																	num35 = num7;
																}
																else
																{
																	num7 = -595160241;
																	num35 = num7;
																}
																continue;
																IL_0c2d:
																int num36;
																if (P_2 == null)
																{
																	num7 = -144431523;
																	num36 = num7;
																}
																else
																{
																	num7 = -1946733259;
																	num36 = num7;
																}
																continue;
																IL_0d98:
																int num37;
																if (array2.Length < 4)
																{
																	num7 = -144431523;
																	num37 = num7;
																}
																else
																{
																	num7 = -1344164156;
																	num37 = num7;
																}
																continue;
																IL_0eb9:
																int num38;
																if (result2 < 0)
																{
																	num7 = -1242736698;
																	num38 = num7;
																}
																else
																{
																	num7 = -1560613949;
																	num38 = num7;
																}
																continue;
																IL_0e0b:
																int num39;
																if (!text7.StartsWith("NOTE|"))
																{
																	num7 = -1837903315;
																	num39 = num7;
																}
																else
																{
																	num7 = -660395119;
																	num39 = num7;
																}
																continue;
																IL_0c74:
																int num40;
																if (!text7.StartsWith("RESULT|"))
																{
																	num7 = -144431523;
																	num40 = num7;
																}
																else
																{
																	num7 = -1497379392;
																	num40 = num7;
																}
																continue;
																IL_0e4f:
																int num41;
																if (result3 < array[result2] + 5.0)
																{
																	num7 = -144431523;
																	num41 = num7;
																}
																else
																{
																	num7 = -1181956427;
																	num41 = num7;
																}
															}
															goto IL_09eb;
															IL_09eb:
															num7 = -599340686;
															goto IL_09f0;
															IL_0b34:
															int num42;
															if (!text7.StartsWith("PROGRESS|"))
															{
																num7 = -1922266452;
																num42 = num7;
															}
															else
															{
																num7 = -696794963;
																num42 = num7;
															}
															goto IL_09f0;
															continue;
															end_IL_0f9f:
															break;
														}
														goto end_IL_08a4;
														end_IL_08e7:;
													}
													finally
													{
														if (vB._wj != null)
														{
															while (true)
															{
																IL_108b:
																int num43 = -904928960;
																while (true)
																{
																	switch ((num2 = (uint)(num43 ^ -1801212159)) % 3)
																	{
																	case 2u:
																		break;
																	default:
																		goto end_IL_1090;
																	case 1u:
																		goto IL_10ae;
																	case 0u:
																		goto end_IL_1090;
																	}
																	goto IL_108b;
																	IL_10ae:
																	((IDisposable)vB._wj).Dispose();
																	num43 = ((int)num2 * -1167243374) ^ -1466912122;
																	continue;
																	end_IL_1090:
																	break;
																}
																break;
															}
														}
													}
													goto end_IL_089c;
												}
												goto IL_089f;
												IL_08c2:
												vB = new _VB();
												num5 = ((int)num2 * -1037517777) ^ 0x13A27986;
												continue;
												end_IL_08a4:
												break;
											}
											break;
										}
										goto IL_112b;
										end_IL_089c:;
									}
									catch (Exception ex)
									{
										while (true)
										{
											IL_10cf:
											int num44 = -866336936;
											while (true)
											{
												switch ((num2 = (uint)(num44 ^ -1801212159)) % 4)
												{
												case 0u:
													break;
												default:
													goto end_IL_10d4;
												case 1u:
													P_1 = "调用下载器失败: " + ex.Message;
													num44 = -364228430;
													continue;
												case 3u:
													result = false;
													num44 = ((int)num2 * -2000981435) ^ -1234415348;
													continue;
												case 2u:
													goto end_IL_10d4;
												}
												goto IL_10cf;
												continue;
												end_IL_10d4:
												break;
											}
											break;
										}
									}
									goto IL_1288;
									IL_112b:
									if (_oC)
									{
										goto IL_1137;
									}
									goto IL_123d;
									IL_123d:
									if (num8 != 0)
									{
										num45 = -189123478;
										num46 = num45;
									}
									else
									{
										num45 = -572849797;
										num46 = num45;
									}
									goto IL_113c;
									IL_113c:
									while (true)
									{
										switch ((num2 = (uint)(num45 ^ -1801212159)) % 10)
										{
										case 9u:
											break;
										case 2u:
											P_3(100, "完成");
											num45 = -1271274912;
											continue;
										case 1u:
											return false;
										case 5u:
											P_1 = "语言包已就绪: " + _3h(text11, P_0);
											return true;
										case 7u:
											return false;
										case 3u:
											P_1 = "下载失败 (错误码 " + num8 + ((text8.Length > 0) ? (", " + text8) : "") + ")";
											num45 = -1612446014;
											continue;
										case 8u:
											goto IL_123d;
										case 4u:
											goto IL_1255;
										case 6u:
											_oC = false;
											P_1 = "已被你手动停止 (已经下到一半的部分会留着, 下次自动接着下)";
											num45 = -471159138;
											continue;
										default:
											goto IL_1288;
										}
										break;
										IL_1255:
										int num48;
										if (P_3 != null)
										{
											num45 = -2122530341;
											num48 = num45;
										}
										else
										{
											num45 = -1271274912;
											num48 = num45;
										}
									}
									goto IL_1137;
									IL_1288:
									return result;
									IL_1137:
									num45 = -1004427079;
									goto IL_113c;
								}
								break;
							}
						}
					}
					IL_019f:
					text5 = text12;
					num = -276329216;
					continue;
				}
				break;
			}
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static string _3h(string P_0, string P_1)
	{
		if (P_0 == null)
		{
			goto IL_0006;
		}
		goto IL_01d2;
		IL_0006:
		int num = -327387130;
		goto IL_000b;
		IL_000b:
		StringBuilder stringBuilder = default;
		string text = default;
		string text2 = default;
		while (true)
		{
			uint num2;
			switch ((num2 = (uint)(num ^ -1720245121)) % 15)
			{
			case 9u:
				break;
			case 2u:
				num = (int)(num2 * 2067555836) ^ -2066265789;
				continue;
			case 8u:
				stringBuilder.Append(" + 文本包 缺失");
				num = -474738430;
				continue;
			case 3u:
				goto IL_0081;
			case 14u:
				stringBuilder.Append(" + 文本包 ").Append(new FileInfo(text).Length / 1024).Append(" KB");
				num = -474738430;
				continue;
			case 6u:
			{
				int num5;
				int num6;
				if (File.Exists(text2))
				{
					num5 = -1202769888;
					num6 = num5;
				}
				else
				{
					num5 = -1342217613;
					num6 = num5;
				}
				num = num5 ^ (int)(num2 * 1091983462);
				continue;
			}
			case 12u:
				stringBuilder.Append("语音包 ").Append(new FileInfo(text2).Length / 1048576).Append(" MB");
				num = -1301901171;
				continue;
			case 11u:
				return "找不到游戏 Paks 目录";
			case 10u:
				stringBuilder.Append("语音包 缺失");
				num = -1805725317;
				continue;
			case 7u:
				stringBuilder = new StringBuilder();
				num = -1072110408;
				continue;
			case 13u:
				return "未下载 (启动器会自动下, 约 350 MB)";
			case 1u:
			{
				int num7;
				int num8;
				if (File.Exists(text2))
				{
					num7 = 1546222534;
					num8 = num7;
				}
				else
				{
					num7 = 1130069098;
					num8 = num7;
				}
				num = num7 ^ (int)(num2 * 1587605413);
				continue;
			}
			case 5u:
			{
				int num3;
				int num4;
				if (!File.Exists(text))
				{
					num3 = 204783234;
					num4 = num3;
				}
				else
				{
					num3 = 992933859;
					num4 = num3;
				}
				num = num3 ^ (int)(num2 * 895326493);
				continue;
			}
			case 4u:
				goto IL_01d2;
			default:
				return "已下载 (" + stringBuilder.ToString() + ")";
			}
			break;
			IL_0081:
			int num9;
			if (File.Exists(text))
			{
				num = -1768490083;
				num9 = num;
			}
			else
			{
				num = -1917933053;
				num9 = num;
			}
		}
		goto IL_0006;
		IL_01d2:
		text2 = Path.Combine(P_0, P_1 + "_Audio-WindowsClient.pak");
		text = Path.Combine(P_0, P_1 + "_Text-WindowsClient.pak");
		num = -1982103582;
		goto IL_000b;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static string _ZG()
	{
		string result = default;
		try
		{
			string folderPath = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData);
			string text = default;
			string text2 = default;
			while (true)
			{
				IL_0008:
				int num = 752959667;
				while (true)
				{
					uint num2;
					switch ((num2 = (uint)(num ^ 0x4C73C991)) % 9)
					{
					case 0u:
						break;
					case 3u:
						goto end_IL_000d;
					case 2u:
					{
						text = Path.Combine(folderPath, "ACLOS");
						int num4;
						if (Directory.Exists(text))
						{
							num = 1743955997;
							num4 = num;
						}
						else
						{
							num = 906174871;
							num4 = num;
						}
						continue;
					}
					case 1u:
						result = null;
						goto end_IL_000d;
					case 6u:
						result = text2;
						num = (int)((num2 * 398544822) ^ 0x4324C6E6);
						continue;
					case 8u:
					{
						int num5;
						int num6;
						if (!string.IsNullOrEmpty(folderPath))
						{
							num5 = 274787294;
							num6 = num5;
						}
						else
						{
							num5 = 600918771;
							num6 = num5;
						}
						num = num5 ^ ((int)num2 * -1365866586);
						continue;
					}
					case 7u:
						result = text;
						goto end_IL_000d;
					case 4u:
					{
						text2 = Path.Combine(folderPath, "aclos");
						int num3;
						if (Directory.Exists(text2))
						{
							num = 162561674;
							num3 = num;
						}
						else
						{
							num = 1706804062;
							num3 = num;
						}
						continue;
					}
					default:
						result = text;
						goto end_IL_000d;
					}
					goto IL_0008;
					continue;
					end_IL_000d:
					break;
				}
				break;
			}
		}
		catch
		{
			result = null;
		}
		return result;
	}

	private static bool _WG(byte[] P_0, byte[] P_1)
	{
		if (P_0 != null)
		{
			int num6 = default;
			int num5 = default;
			int num13 = default;
			while (true)
			{
				int num = -919674372;
				while (true)
				{
					uint num2;
					switch ((num2 = (uint)(num ^ -1529126094)) % 17)
					{
					case 4u:
						break;
					case 8u:
					{
						int num7;
						int num8;
						if (P_0[num6 + num5] != P_1[num5])
						{
							num7 = 2063580977;
							num8 = num7;
						}
						else
						{
							num7 = 2109320110;
							num8 = num7;
						}
						num = num7 ^ ((int)num2 * -300866511);
						continue;
					}
					case 14u:
						goto end_IL_0006;
					case 16u:
						num13 = P_0.Length - P_1.Length;
						num6 = 0;
						num = -560488731;
						continue;
					case 9u:
						num5++;
						num = -1258025666;
						continue;
					case 7u:
						num5 = 1;
						num = ((int)num2 * -198423648) ^ -1874733218;
						continue;
					case 2u:
						goto IL_00c9;
					case 11u:
						goto IL_00e3;
					case 1u:
						return true;
					case 0u:
						num6++;
						num = -416061251;
						continue;
					case 6u:
						goto IL_011d;
					case 3u:
						num = ((int)num2 * -1193259882) ^ -810817721;
						continue;
					case 5u:
						goto IL_014b;
					case 12u:
					{
						int num11;
						int num12;
						if (P_0.Length >= P_1.Length)
						{
							num11 = 744483302;
							num12 = num11;
						}
						else
						{
							num11 = 1625028528;
							num12 = num11;
						}
						num = num11 ^ (int)(num2 * 881048467);
						continue;
					}
					case 13u:
					{
						int num9;
						int num10;
						if (P_1.Length == 0)
						{
							num9 = 845376822;
							num10 = num9;
						}
						else
						{
							num9 = 1697257492;
							num10 = num9;
						}
						num = num9 ^ (int)(num2 * 2090144018);
						continue;
					}
					case 10u:
					{
						int num3;
						int num4;
						if (P_1 != null)
						{
							num3 = -719488739;
							num4 = num3;
						}
						else
						{
							num3 = -873784900;
							num4 = num3;
						}
						num = num3 ^ (int)(num2 * 1447679938);
						continue;
					}
					default:
						return false;
					}
					break;
					IL_014b:
					int num14;
					if (num5 >= P_1.Length)
					{
						num = -1786630292;
						num14 = num;
					}
					else
					{
						num = -960733985;
						num14 = num;
					}
					continue;
					IL_00e3:
					int num15;
					if (num6 > num13)
					{
						num = -687106330;
						num15 = num;
					}
					else
					{
						num = -1353174625;
						num15 = num;
					}
					continue;
					IL_00c9:
					int num16;
					if (num5 == P_1.Length)
					{
						num = -849587034;
						num16 = num;
					}
					else
					{
						num = -567333002;
						num16 = num;
					}
					continue;
					IL_011d:
					int num17;
					if (P_0[num6] == P_1[0])
					{
						num = -136298019;
						num17 = num;
					}
					else
					{
						num = -567333002;
						num17 = num;
					}
				}
				continue;
				end_IL_0006:
				break;
			}
		}
		return false;
	}

	private static int _1B(byte[] P_0, List<byte[][]> P_1)
	{
		if (P_0 != null)
		{
			int num24 = default;
			int num3 = default;
			int num9 = default;
			byte[] array = default;
			int num13 = default;
			byte[] array3 = default;
			List<int>[] array2 = default;
			List<int> list = default;
			byte[] array4 = default;
			int index = default;
			int num7 = default;
			int num4 = default;
			int num12 = default;
			int num8 = default;
			int count = default;
			while (true)
			{
				int num = 1058871731;
				while (true)
				{
					uint num2;
					switch ((num2 = (uint)(num ^ 0x4305E3E1)) % 44)
					{
					case 6u:
						break;
					case 38u:
						num24 = 0;
						num = (int)((num2 * 1302473230) ^ 0x29742850);
						continue;
					case 28u:
						num3++;
						num = (int)((num2 * 312866015) ^ 0x3A7FD0D6);
						continue;
					case 35u:
						num9 = array[0];
						num = ((int)num2 * -1081919218) ^ 0x41FBFEB0;
						continue;
					case 17u:
					{
						int num16;
						int num17;
						if (array.Length == 0)
						{
							num16 = -333774557;
							num17 = num16;
						}
						else
						{
							num16 = -28531598;
							num17 = num16;
						}
						num = num16 ^ ((int)num2 * -274282299);
						continue;
					}
					case 7u:
						num13 += array3.Length - 1;
						num = ((int)num2 * -345020349) ^ -1965787472;
						continue;
					case 15u:
						array2[num9] = new List<int>(1);
						num = (int)(num2 * 2098744057) ^ -368044015;
						continue;
					case 19u:
						list = array2[P_0[num13]];
						num = 2139746045;
						continue;
					case 3u:
						P_0[num13 + num24] = array4[num24];
						num24++;
						num = 952387516;
						continue;
					case 20u:
						array4 = P_1[index][1];
						num = ((int)num2 * -1371130751) ^ 0x74F6612F;
						continue;
					case 27u:
						goto IL_01c2;
					case 26u:
						num = (int)(num2 * 1401836184) ^ -591015813;
						continue;
					case 24u:
						num7 = 1;
						num = (int)(num2 * 1104556317) ^ -1452228400;
						continue;
					case 31u:
					{
						int num25;
						int num26;
						if (array2[num9] == null)
						{
							num25 = -985840290;
							num26 = num25;
						}
						else
						{
							num25 = -1822039322;
							num26 = num25;
						}
						num = num25 ^ ((int)num2 * -148242056);
						continue;
					}
					case 21u:
						num4 = 0;
						num = (int)((num2 * 559424252) ^ 0x8766007);
						continue;
					case 36u:
						num = ((int)num2 * -1396973565) ^ -1452735540;
						continue;
					case 2u:
					{
						int num18;
						int num19;
						if (P_1[num4][1] == null)
						{
							num18 = 1749958692;
							num19 = num18;
						}
						else
						{
							num18 = 490996563;
							num19 = num18;
						}
						num = num18 ^ ((int)num2 * -226844061);
						continue;
					}
					case 39u:
						goto IL_027a;
					case 41u:
						num = ((int)num2 * -444047675) ^ 0x124FEFA1;
						continue;
					case 42u:
						num12 = P_0.Length;
						num13 = 0;
						num = ((int)num2 * -1887171508) ^ -436915495;
						continue;
					case 4u:
						num8++;
						num = 1020541408;
						continue;
					case 16u:
						num8 = 0;
						num = ((int)num2 * -935900826) ^ -112555107;
						continue;
					case 40u:
						num7++;
						num = 1266150244;
						continue;
					case 23u:
						array2[num9].Add(num4);
						num = 1818937818;
						continue;
					case 0u:
					{
						int num29;
						int num30;
						if (P_1.Count == 0)
						{
							num29 = 686331063;
							num30 = num29;
						}
						else
						{
							num29 = 1793791478;
							num30 = num29;
						}
						num = num29 ^ ((int)num2 * -1375975802);
						continue;
					}
					case 43u:
						count = P_1.Count;
						array2 = new List<int>[256];
						num = 1409224028;
						continue;
					case 25u:
						goto IL_034d;
					case 1u:
					{
						int num27;
						int num28;
						if (array != null)
						{
							num27 = -1631151920;
							num28 = num27;
						}
						else
						{
							num27 = -36485042;
							num28 = num27;
						}
						num = num27 ^ ((int)num2 * -1308929420);
						continue;
					}
					case 33u:
						goto IL_038c;
					case 11u:
						num4++;
						num = 737031819;
						continue;
					case 9u:
						num3 = 0;
						num = (int)((num2 * 991554803) ^ 0x4B5563F0);
						continue;
					case 29u:
						num13++;
						num = 1723608970;
						continue;
					case 18u:
					{
						int num22;
						int num23;
						if (P_1 == null)
						{
							num22 = 1971362285;
							num23 = num22;
						}
						else
						{
							num22 = 1367425987;
							num23 = num22;
						}
						num = num22 ^ (int)(num2 * 1457998317);
						continue;
					}
					case 5u:
						index = list[num8];
						array3 = P_1[index][0];
						num = 896292967;
						continue;
					case 13u:
						goto IL_041d;
					case 22u:
						goto end_IL_0006;
					case 8u:
						num = ((int)num2 * -1399094635) ^ 0x280C285A;
						continue;
					case 34u:
					{
						int num20;
						int num21;
						if (P_0[num13 + num7] != array3[num7])
						{
							num20 = -2090347756;
							num21 = num20;
						}
						else
						{
							num20 = -2061153301;
							num21 = num20;
						}
						num = num20 ^ (int)(num2 * 765296923);
						continue;
					}
					case 30u:
					{
						int num14;
						int num15;
						if (num13 + array3.Length <= num12)
						{
							num14 = 1687611089;
							num15 = num14;
						}
						else
						{
							num14 = 1716476961;
							num15 = num14;
						}
						num = num14 ^ ((int)num2 * -548705632);
						continue;
					}
					case 32u:
					{
						int num10;
						int num11;
						if (list != null)
						{
							num10 = 1503398905;
							num11 = num10;
						}
						else
						{
							num10 = 1231484764;
							num11 = num10;
						}
						num = num10 ^ ((int)num2 * -990160847);
						continue;
					}
					case 10u:
						array = P_1[num4][0];
						num = 239992712;
						continue;
					case 12u:
					{
						int num5;
						int num6;
						if (P_1[num4][1].Length != array.Length)
						{
							num5 = 1443650030;
							num6 = num5;
						}
						else
						{
							num5 = 1861936902;
							num6 = num5;
						}
						num = num5 ^ ((int)num2 * -693437409);
						continue;
					}
					case 14u:
						goto IL_050d;
					default:
						return num3;
					}
					break;
					IL_050d:
					int num31;
					if (num4 < count)
					{
						num = 1088662299;
						num31 = num;
					}
					else
					{
						num = 428800356;
						num31 = num;
					}
					continue;
					IL_038c:
					int num32;
					if (num24 < array4.Length)
					{
						num = 26684222;
						num32 = num;
					}
					else
					{
						num = 902275701;
						num32 = num;
					}
					continue;
					IL_027a:
					int num33;
					if (num13 >= num12)
					{
						num = 165454336;
						num33 = num;
					}
					else
					{
						num = 2081884366;
						num33 = num;
					}
					continue;
					IL_041d:
					int num34;
					if (num7 < array3.Length)
					{
						num = 285656587;
						num34 = num;
					}
					else
					{
						num = 496384698;
						num34 = num;
					}
					continue;
					IL_01c2:
					int num35;
					if (num7 != array3.Length)
					{
						num = 364114913;
						num35 = num;
					}
					else
					{
						num = 450067445;
						num35 = num;
					}
					continue;
					IL_034d:
					int num36;
					if (num8 >= list.Count)
					{
						num = 1285739776;
						num36 = num;
					}
					else
					{
						num = 278914612;
						num36 = num;
					}
				}
				continue;
				end_IL_0006:
				break;
			}
		}
		return 0;
	}

	private static int _kI(byte[] P_0, byte[] P_1, byte[] P_2)
	{
		int num = 0;
		int num6 = default;
		int num9 = default;
		int num4 = default;
		int num7 = default;
		while (true)
		{
			int num2 = 1685201977;
			while (true)
			{
				uint num3;
				switch ((num3 = (uint)(num2 ^ 0x4AFE50DC)) % 20)
				{
				case 8u:
					break;
				case 0u:
					num6++;
					num2 = 1755200386;
					continue;
				case 15u:
					num2 = ((int)num3 * -2070847720) ^ -1625271350;
					continue;
				case 9u:
					P_0[num6 + num9] = P_2[num9];
					num2 = 1847613386;
					continue;
				case 13u:
					num6 += P_1.Length - 1;
					num2 = (int)(num3 * 954538146) ^ -666044882;
					continue;
				case 16u:
				{
					int num13;
					if (num4 < P_1.Length)
					{
						num2 = 2124777839;
						num13 = num2;
					}
					else
					{
						num2 = 1719169032;
						num13 = num2;
					}
					continue;
				}
				case 10u:
					num4 = 1;
					num2 = (int)(num3 * 2104421269) ^ -4327162;
					continue;
				case 3u:
					num4++;
					num2 = 372703748;
					continue;
				case 4u:
					num2 = (int)(num3 * 963175047) ^ -1531117486;
					continue;
				case 6u:
				{
					int num8;
					if (num6 <= num7)
					{
						num2 = 1572497053;
						num8 = num2;
					}
					else
					{
						num2 = 1318934529;
						num8 = num2;
					}
					continue;
				}
				case 11u:
					num++;
					num2 = (int)(num3 * 1565421664) ^ -1404856539;
					continue;
				case 2u:
					num9++;
					num2 = (int)(num3 * 1836658956) ^ -1554307414;
					continue;
				case 5u:
				{
					int num14;
					if (P_0[num6] != P_1[0])
					{
						num2 = 190569596;
						num14 = num2;
					}
					else
					{
						num2 = 1627917990;
						num14 = num2;
					}
					continue;
				}
				case 7u:
					num6 = 0;
					num2 = ((int)num3 * -1603552063) ^ -1206790469;
					continue;
				case 14u:
					num9 = 0;
					num2 = (int)(num3 * 326821127) ^ -163319751;
					continue;
				case 19u:
				{
					int num11;
					int num12;
					if (P_0[num6 + num4] == P_1[num4])
					{
						num11 = 431173561;
						num12 = num11;
					}
					else
					{
						num11 = 1935436702;
						num12 = num11;
					}
					num2 = num11 ^ (int)(num3 * 504725266);
					continue;
				}
				case 18u:
				{
					int num10;
					if (num9 >= P_2.Length)
					{
						num2 = 1647043355;
						num10 = num2;
					}
					else
					{
						num2 = 1318697121;
						num10 = num2;
					}
					continue;
				}
				case 1u:
					num7 = P_0.Length - P_1.Length;
					num2 = ((int)num3 * -1312196669) ^ -1576478940;
					continue;
				case 12u:
				{
					int num5;
					if (num4 == P_1.Length)
					{
						num2 = 849073946;
						num5 = num2;
					}
					else
					{
						num2 = 190569596;
						num5 = num2;
					}
					continue;
				}
				default:
					return num;
				}
				break;
			}
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static byte[] _lD()
	{
		byte[] src = _Fc("updplan");
		byte[] array = new byte[16];
		Buffer.BlockCopy(src, 0, array, 0, 16);
		return array;
	}

	private static void _0E(byte[] P_0)
	{
		byte[] array = _lD();
		int num = 0;
		while (true)
		{
			int num2 = 1144059487;
			while (true)
			{
				uint num3;
				switch ((num3 = (uint)(num2 ^ 0x28AE4F5A)) % 6)
				{
				case 0u:
					break;
				default:
					return;
				case 3u:
					num2 = ((int)num3 * -2084224377) ^ 0x3B33177D;
					continue;
				case 2u:
				{
					int num4;
					if (num < P_0.Length)
					{
						num2 = 242326418;
						num4 = num2;
					}
					else
					{
						num2 = 12802019;
						num4 = num2;
					}
					continue;
				}
				case 5u:
					num++;
					num2 = ((int)num3 * -716307512) ^ -1995794730;
					continue;
				case 4u:
					P_0[num] ^= array[num % 16];
					num2 = 1467691091;
					continue;
				case 1u:
					return;
				}
				break;
			}
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static byte[] _zD(out string P_0)
	{
		P_0 = "";
		byte[] result = default;
		try
		{
			string[][] array = new string[2][];
			int num4 = default;
			byte[] bytes2 = default;
			string text2 = default;
			byte[] bytes = default;
			string text = default;
			byte[] array3 = default;
			while (true)
			{
				IL_000f:
				int num = 2131652496;
				while (true)
				{
					uint num2;
					switch ((num2 = (uint)(num ^ 0x287A74C1)) % 4)
					{
					case 2u:
						break;
					case 1u:
						array[0] = new string[2]
						{
							_D("Upd.AFrom"),
							_D("Upd.ATo")
						};
						num = 2054706842;
						continue;
					case 3u:
						array[1] = new string[2]
						{
							_D("Upd.BFrom"),
							_D("Upd.BTo")
						};
						num = 1795150757;
						continue;
					default:
					{
						string[][] array2 = array;
						MemoryStream memoryStream = new MemoryStream();
						try
						{
							BinaryWriter binaryWriter = new BinaryWriter(memoryStream);
							try
							{
								binaryWriter.Write((byte)1);
								while (true)
								{
									IL_00c1:
									int num3 = 987830180;
									while (true)
									{
										switch ((num2 = (uint)(num3 ^ 0x287A74C1)) % 25)
										{
										case 7u:
											break;
										default:
											goto end_IL_00c6;
										case 14u:
											goto end_IL_00c6;
										case 10u:
										{
											int num7;
											if (num4 >= array2.Length)
											{
												num3 = 1937929620;
												num7 = num3;
											}
											else
											{
												num3 = 1574354133;
												num7 = num3;
											}
											continue;
										}
										case 5u:
											num4++;
											num3 = ((int)num2 * -749671191) ^ -683432659;
											continue;
										case 12u:
											P_0 = "第 " + (num4 + 1) + " 组长度不等";
											num3 = 58556519;
											continue;
										case 17u:
											bytes2 = Encoding.UTF8.GetBytes(text2);
											num3 = ((int)num2 * -1477492735) ^ -616335006;
											continue;
										case 19u:
											P_0 = "cfg 里缺配方 (第 " + (num4 + 1) + " 组)";
											result = null;
											num3 = 1013003194;
											continue;
										case 15u:
											bytes = Encoding.UTF8.GetBytes(text);
											num3 = 1385375987;
											continue;
										case 2u:
										{
											int num10;
											int num11;
											if (!string.IsNullOrEmpty(text2))
											{
												num10 = -974369813;
												num11 = num10;
											}
											else
											{
												num10 = -299381127;
												num11 = num10;
											}
											num3 = num10 ^ ((int)num2 * -2007032052);
											continue;
										}
										case 4u:
											binaryWriter.Write(bytes2);
											num3 = (int)((num2 * 205753424) ^ 0x6855C428);
											continue;
										case 20u:
											result = null;
											num3 = (int)(num2 * 1723588970) ^ -13139739;
											continue;
										case 11u:
											num3 = (int)(num2 * 2097539800) ^ -1039295628;
											continue;
										case 18u:
										{
											int num8;
											int num9;
											if (string.IsNullOrEmpty(text))
											{
												num8 = 73646037;
												num9 = num8;
											}
											else
											{
												num8 = 1325710822;
												num9 = num8;
											}
											num3 = num8 ^ ((int)num2 * -738168593);
											continue;
										}
										case 16u:
											goto end_IL_00c6;
										case 22u:
											text2 = array2[num4][1];
											num3 = (int)((num2 * 1017715031) ^ 0x3592F2DD);
											continue;
										case 3u:
											_0E(array3);
											P_0 = array2.Length + " 组 · " + array3.Length + " 字节";
											num3 = 1185950951;
											continue;
										case 1u:
										{
											int num5;
											int num6;
											if (bytes.Length != bytes2.Length)
											{
												num5 = -1235483322;
												num6 = num5;
											}
											else
											{
												num5 = -539964233;
												num6 = num5;
											}
											num3 = num5 ^ ((int)num2 * -99393134);
											continue;
										}
										case 6u:
											num4 = 0;
											num3 = ((int)num2 * -349372025) ^ 0xE7C7542;
											continue;
										case 8u:
											binaryWriter.Write((ushort)bytes2.Length);
											num3 = (int)((num2 * 1146626769) ^ 0x60D9B5EA);
											continue;
										case 24u:
											binaryWriter.Write((ushort)bytes.Length);
											binaryWriter.Write(bytes);
											num3 = 1381539022;
											continue;
										case 9u:
											text = array2[num4][0];
											num3 = 815474733;
											continue;
										case 0u:
											binaryWriter.Flush();
											array3 = memoryStream.ToArray();
											num3 = ((int)num2 * -1471522635) ^ 0x252FD14A;
											continue;
										case 13u:
											binaryWriter.Write((ushort)array2.Length);
											num3 = ((int)num2 * -2001265396) ^ 0x4EDE29DD;
											continue;
										case 23u:
											result = array3;
											num3 = (int)(num2 * 1024818681) ^ -1215280601;
											continue;
										case 21u:
											goto end_IL_00c6;
										}
										goto IL_00c1;
										continue;
										end_IL_00c6:
										break;
									}
									break;
								}
							}
							finally
							{
								if (binaryWriter != null)
								{
									while (true)
									{
										IL_0411:
										int num12 = 815034612;
										while (true)
										{
											switch ((num2 = (uint)(num12 ^ 0x287A74C1)) % 3)
											{
											case 0u:
												break;
											default:
												goto end_IL_0416;
											case 1u:
												goto IL_0434;
											case 2u:
												goto end_IL_0416;
											}
											goto IL_0411;
											IL_0434:
											((IDisposable)binaryWriter).Dispose();
											num12 = (int)(num2 * 644358075) ^ -1283535518;
											continue;
											end_IL_0416:
											break;
										}
										break;
									}
								}
							}
						}
						finally
						{
							if (memoryStream != null)
							{
								while (true)
								{
									IL_044e:
									int num13 = 2120373957;
									while (true)
									{
										switch ((num2 = (uint)(num13 ^ 0x287A74C1)) % 3)
										{
										case 2u:
											break;
										default:
											goto end_IL_0453;
										case 1u:
											goto IL_0471;
										case 0u:
											goto end_IL_0453;
										}
										goto IL_044e;
										IL_0471:
										((IDisposable)memoryStream).Dispose();
										num13 = ((int)num2 * -799146538) ^ 0x611C172A;
										continue;
										end_IL_0453:
										break;
									}
									break;
								}
							}
						}
						goto end_IL_0014;
					}
					}
					goto IL_000f;
					continue;
					end_IL_0014:
					break;
				}
				break;
			}
		}
		catch (Exception ex)
		{
			P_0 = "打包配方失败: " + ex.Message;
			while (true)
			{
				IL_04a0:
				int num14 = 1715618115;
				while (true)
				{
					uint num2;
					switch ((num2 = (uint)(num14 ^ 0x287A74C1)) % 3)
					{
					case 0u:
						break;
					default:
						goto end_IL_04a5;
					case 2u:
						goto IL_04c3;
					case 1u:
						goto end_IL_04a5;
					}
					goto IL_04a0;
					IL_04c3:
					result = null;
					num14 = ((int)num2 * -848431500) ^ 0x7DD2F7A5;
					continue;
					end_IL_04a5:
					break;
				}
				break;
			}
		}
		return result;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static List<byte[][]> _WF()
	{
		byte[] array = _Fi("updplan");
		int num11 = default;
		int num8 = default;
		byte[] array4 = default;
		int num5 = default;
		List<byte[][]> result = default;
		int num20 = default;
		List<byte[][]> list = default;
		byte[] array3 = default;
		while (true)
		{
			int num = -1568293667;
			while (true)
			{
				uint num2;
				switch ((num2 = (uint)(num ^ -1294166408)) % 5)
				{
				case 0u:
					break;
				case 2u:
				{
					int num22;
					int num23;
					if (array != null)
					{
						num22 = -2115174903;
						num23 = num22;
					}
					else
					{
						num22 = -721331178;
						num23 = num22;
					}
					num = num22 ^ ((int)num2 * -1059948750);
					continue;
				}
				case 1u:
				{
					int num24;
					int num25;
					if (array.Length >= 4)
					{
						num24 = -47866929;
						num25 = num24;
					}
					else
					{
						num24 = -1710843901;
						num25 = num24;
					}
					num = num24 ^ ((int)num2 * -721438419);
					continue;
				}
				case 4u:
					return null;
				default:
				{
					byte[] array2 = (byte[])array.Clone();
					_0E(array2);
					try
					{
						int num3 = 0;
						if (array2[num3++] != 1)
						{
							goto IL_00a0;
						}
						goto IL_0278;
						IL_00a0:
						int num4 = -1321845669;
						goto IL_00a5;
						IL_00a5:
						while (true)
						{
							switch ((num2 = (uint)(num4 ^ -1294166408)) % 28)
							{
							case 16u:
								break;
							default:
								goto end_IL_0091;
							case 17u:
								num3 += 2;
								num4 = ((int)num2 * -423720237) ^ 0x5C468DD6;
								continue;
							case 12u:
								goto end_IL_0091;
							case 21u:
							{
								int num12;
								int num13;
								if (num11 > 0)
								{
									num12 = 1288300265;
									num13 = num12;
								}
								else
								{
									num12 = 436507848;
									num13 = num12;
								}
								num4 = num12 ^ (int)(num2 * 243134520);
								continue;
							}
							case 1u:
							{
								int num18;
								int num19;
								if (num8 > 0)
								{
									num18 = -605818928;
									num19 = num18;
								}
								else
								{
									num18 = -733064701;
									num19 = num18;
								}
								num4 = num18 ^ ((int)num2 * -1506247367);
								continue;
							}
							case 26u:
								array4 = new byte[num5];
								num4 = -1254403046;
								continue;
							case 8u:
								goto IL_01b0;
							case 3u:
								result = null;
								num4 = (int)(num2 * 740952262) ^ -388537358;
								continue;
							case 25u:
							{
								int num14;
								int num15;
								if (num11 <= 16)
								{
									num14 = 291676999;
									num15 = num14;
								}
								else
								{
									num14 = 1564405254;
									num15 = num14;
								}
								num4 = num14 ^ ((int)num2 * -549943322);
								continue;
							}
							case 4u:
								num3 += 2;
								num4 = (int)((num2 * 596466755) ^ 0x238DDCE9);
								continue;
							case 20u:
								result = null;
								num4 = -559741357;
								continue;
							case 24u:
								goto end_IL_0091;
							case 14u:
								result = null;
								num4 = -81643840;
								continue;
							case 22u:
								num20 = 0;
								num4 = ((int)num2 * -1439010121) ^ 0x7C92DB7E;
								continue;
							case 15u:
								goto end_IL_0091;
							case 7u:
								goto IL_0278;
							case 6u:
								Buffer.BlockCopy(array2, num3, array4, 0, num5);
								num4 = (int)((num2 * 853847655) ^ 0x1C327409);
								continue;
							case 0u:
								num3 += num8;
								list.Add(new byte[2][] { array4, array3 });
								num20++;
								num4 = (int)((num2 * 941840380) ^ 0x1ECEE73C);
								continue;
							case 27u:
							{
								int num16;
								int num17;
								if (num5 <= 0)
								{
									num16 = 1935440581;
									num17 = num16;
								}
								else
								{
									num16 = 1473467808;
									num17 = num16;
								}
								num4 = num16 ^ ((int)num2 * -585978190);
								continue;
							}
							case 5u:
							{
								int num9;
								int num10;
								if (num3 + num8 > array2.Length)
								{
									num9 = 318088978;
									num10 = num9;
								}
								else
								{
									num9 = 1775157399;
									num10 = num9;
								}
								num4 = num9 ^ (int)(num2 * 1129587200);
								continue;
							}
							case 19u:
								num3 += num5;
								num8 = BitConverter.ToUInt16(array2, num3);
								num4 = ((int)num2 * -1161215433) ^ -1099411831;
								continue;
							case 11u:
								array3 = new byte[num8];
								Buffer.BlockCopy(array2, num3, array3, 0, num8);
								num4 = -671198612;
								continue;
							case 10u:
								result = list;
								num4 = (int)((num2 * 1273614796) ^ 0x2EC1E6C1);
								continue;
							case 23u:
								result = null;
								goto end_IL_0091;
							case 13u:
								list = new List<byte[][]>();
								num4 = -1453226010;
								continue;
							case 2u:
							{
								int num6;
								int num7;
								if (num3 + num5 > array2.Length)
								{
									num6 = -1173012775;
									num7 = num6;
								}
								else
								{
									num6 = -738766468;
									num7 = num6;
								}
								num4 = num6 ^ ((int)num2 * -135633029);
								continue;
							}
							case 18u:
								num5 = BitConverter.ToUInt16(array2, num3);
								num3 += 2;
								num4 = -518360009;
								continue;
							case 9u:
								goto end_IL_0091;
							}
							break;
							IL_01b0:
							int num21;
							if (num20 >= num11)
							{
								num4 = -1833739242;
								num21 = num4;
							}
							else
							{
								num4 = -244300442;
								num21 = num4;
							}
						}
						goto IL_00a0;
						IL_0278:
						num11 = BitConverter.ToUInt16(array2, num3);
						num4 = -1001921543;
						goto IL_00a5;
						end_IL_0091:;
					}
					catch
					{
						result = null;
					}
					return result;
				}
				}
				break;
			}
		}
	}

	public static bool _VI(byte[] P_0)
	{
		if (P_0 == null)
		{
			goto IL_0006;
		}
		goto IL_02c3;
		IL_0006:
		int num = 1344174393;
		goto IL_000b;
		IL_000b:
		byte[][] array3 = default;
		int num3 = default;
		List<byte[][]> list = default;
		int[] array = default;
		byte[] bytes2 = default;
		byte[] bytes = default;
		bool flag = default;
		int[] array2 = default;
		int num8 = default;
		while (true)
		{
			uint num2;
			switch ((num2 = (uint)(num ^ 0x4B31E1A5)) % 28)
			{
			case 8u:
				break;
			case 19u:
				array3[num3 * 2] = list[num3][0];
				array3[num3 * 2 + 1] = list[num3][1];
				num = 1866204923;
				continue;
			case 25u:
				num = (int)((num2 * 874711426) ^ 0x68E92305);
				continue;
			case 1u:
				array = _vm(P_0, new byte[2][] { bytes2, bytes });
				num = (int)(num2 * 1975871962) ^ -1319629438;
				continue;
			case 0u:
				flag = false;
				num = (int)(num2 * 1874032651) ^ -1389279738;
				continue;
			case 5u:
			{
				int num6;
				int num7;
				if (array[0] > 0)
				{
					num6 = -901164851;
					num7 = num6;
				}
				else
				{
					num6 = -1230864170;
					num7 = num6;
				}
				num = num6 ^ (int)(num2 * 557060654);
				continue;
			}
			case 18u:
				array2 = _vm(P_0, array3);
				flag = true;
				num = ((int)num2 * -502311073) ^ 0x2BEB8803;
				continue;
			case 26u:
				return array[1] == 0;
			case 21u:
				num = ((int)num2 * -359878163) ^ -1614630107;
				continue;
			case 22u:
				goto IL_0183;
			case 15u:
				bytes2 = Encoding.UTF8.GetBytes(_cL);
				num = 342000125;
				continue;
			case 16u:
				num8++;
				num = 1276288327;
				continue;
			case 7u:
			{
				int num9;
				int num10;
				if (list != null)
				{
					num9 = 583591410;
					num10 = num9;
				}
				else
				{
					num9 = 330757003;
					num10 = num9;
				}
				num = num9 ^ (int)(num2 * 1755472407);
				continue;
			}
			case 27u:
				return true;
			case 3u:
				num = (int)(num2 * 1792983800) ^ -190493734;
				continue;
			case 4u:
				num8 = 0;
				num = ((int)num2 * -945303851) ^ 0x1E58B4A0;
				continue;
			case 11u:
				array3 = new byte[list.Count * 2][];
				num3 = 0;
				num = ((int)num2 * -1815223423) ^ 0x575FC793;
				continue;
			case 6u:
				goto IL_024d;
			case 24u:
				return false;
			case 20u:
				goto IL_027f;
			case 10u:
			{
				int num4;
				int num5;
				if (list.Count <= 0)
				{
					num4 = -812863220;
					num5 = num4;
				}
				else
				{
					num4 = -1286044324;
					num5 = num4;
				}
				num = num4 ^ (int)(num2 * 2001705657);
				continue;
			}
			case 14u:
				goto IL_02c3;
			case 2u:
				num3++;
				num = (int)(num2 * 969154923) ^ -1302260434;
				continue;
			case 9u:
				goto IL_02ea;
			case 23u:
				goto IL_0307;
			case 12u:
				bytes = Encoding.UTF8.GetBytes(_IE);
				num = ((int)num2 * -1254674459) ^ 0x3AB886F4;
				continue;
			case 17u:
				flag = false;
				num = (int)((num2 * 675787016) ^ 0x5268AC12);
				continue;
			default:
				return false;
			}
			break;
			IL_0307:
			int num11;
			if (flag)
			{
				num = 425564278;
				num11 = num;
			}
			else
			{
				num = 2075410790;
				num11 = num;
			}
			continue;
			IL_0183:
			int num12;
			if (num8 < list.Count)
			{
				num = 2132808287;
				num12 = num;
			}
			else
			{
				num = 359893202;
				num12 = num;
			}
			continue;
			IL_027f:
			int num13;
			if (array2[num8 * 2 + 1] == 0)
			{
				num = 1468943508;
				num13 = num;
			}
			else
			{
				num = 1124628221;
				num13 = num;
			}
			continue;
			IL_02ea:
			int num14;
			if (num3 < list.Count)
			{
				num = 1449723362;
				num14 = num;
			}
			else
			{
				num = 2145191275;
				num14 = num;
			}
			continue;
			IL_024d:
			int num15;
			if (array2[num8 * 2] <= 0)
			{
				num = 2134749677;
				num15 = num;
			}
			else
			{
				num = 275615065;
				num15 = num;
			}
		}
		goto IL_0006;
		IL_02c3:
		list = _WF();
		num = 712271934;
		goto IL_000b;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static bool _GE(string P_0, out string P_1)
	{
		P_1 = null;
		bool result = default;
		try
		{
			if (P_0 != null)
			{
				goto IL_0009;
			}
			goto IL_01ad;
			IL_0009:
			int num = -589612142;
			goto IL_000e;
			IL_000e:
			DateTime lastWriteTimeUtc = default;
			int num3 = default;
			byte[] array = default;
			List<byte[][]> list = default;
			byte[] array2 = default;
			byte[] bytes4 = default;
			int num12 = default;
			int num13 = default;
			byte[] bytes2 = default;
			byte[] bytes3 = default;
			while (true)
			{
				uint num2;
				switch ((num2 = (uint)(num ^ -1934756789)) % 22)
				{
				case 2u:
					break;
				case 20u:
					lastWriteTimeUtc = File.GetLastWriteTimeUtc(P_0);
					num = -1913558502;
					continue;
				case 4u:
					num3 += _1B(array, list);
					num = ((int)num2 * -1533830291) ^ 0x6EE4DDB5;
					continue;
				case 6u:
					goto end_IL_0003;
				case 10u:
					array = (byte[])array2.Clone();
					num3 = 0;
					list = _WF();
					num = -991531158;
					continue;
				case 8u:
				{
					int num6;
					int num7;
					if (num3 == 0)
					{
						num6 = 1206918569;
						num7 = num6;
					}
					else
					{
						num6 = 679400116;
						num7 = num6;
					}
					num = num6 ^ (int)(num2 * 457744475);
					continue;
				}
				case 12u:
					P_1 = "没找到要改的地方 (asar 版本不对?)";
					num = -130155158;
					continue;
				case 18u:
					result = true;
					num = ((int)num2 * -133336494) ^ -915539882;
					continue;
				case 11u:
					result = false;
					num = ((int)num2 * -1830102478) ^ 0x756A8BD2;
					continue;
				case 13u:
					array2 = File.ReadAllBytes(P_0);
					num = (int)(num2 * 57934142) ^ -1343047523;
					continue;
				case 17u:
					goto IL_0159;
				case 19u:
					goto end_IL_0003;
				case 21u:
					goto IL_0191;
				case 5u:
					goto IL_01ad;
				case 9u:
					result = false;
					num = (int)(num2 * 1092385320) ^ -1361913901;
					continue;
				case 0u:
					_KD(P_0, false);
					num = ((int)num2 * -500577898) ^ 0x3349D1E5;
					continue;
				case 7u:
					goto end_IL_0003;
				case 16u:
					_KD(P_0, true);
					P_1 = "本来就是屏蔽状态, 不用改 (asar 没动)";
					num = -1960271745;
					continue;
				case 15u:
					goto IL_0226;
				case 14u:
				{
					int num8;
					int num9;
					if (!_VI(array2))
					{
						num8 = 1466750683;
						num9 = num8;
					}
					else
					{
						num8 = 575495323;
						num9 = num8;
					}
					num = num8 ^ ((int)num2 * -1274469051);
					continue;
				}
				case 1u:
				{
					int num4;
					int num5;
					if (File.Exists(P_0))
					{
						num4 = 1976016936;
						num5 = num4;
					}
					else
					{
						num4 = 1412448340;
						num5 = num4;
					}
					num = num4 ^ ((int)num2 * -112475124);
					continue;
				}
				default:
					File.WriteAllBytes(P_0, array);
					try
					{
						File.SetLastWriteTimeUtc(P_0, lastWriteTimeUtc);
					}
					catch
					{
					}
					_KD(P_0, true);
					P_1 = "已屏蔽更新弹窗: 二进制配方 " + list.Count + " 条, 命中 " + num3 + " 处  (等长替换, 已重新置只读)";
					result = true;
					goto end_IL_0003;
				}
				break;
				IL_0226:
				if (list != null)
				{
					num = (int)(num2 * 1733572949) ^ -1141974633;
					continue;
				}
				goto IL_03f3;
				IL_03f3:
				while (true)
				{
					IL_03f3_2:
					byte[] bytes = Encoding.UTF8.GetBytes(_xi);
					int num10 = -1423010211;
					while (true)
					{
						switch ((num2 = (uint)(num10 ^ -1934756789)) % 20)
						{
						case 7u:
							num10 = -1608204617;
							continue;
						case 4u:
						{
							int num20;
							if (bytes.Length == bytes4.Length)
							{
								num10 = -887714964;
								num20 = num10;
							}
							else
							{
								num10 = -1278575586;
								num20 = num10;
							}
							continue;
						}
						case 6u:
							result = false;
							num10 = ((int)num2 * -1355855389) ^ -219994948;
							continue;
						case 2u:
							num12 = _kI(array, bytes, bytes4);
							num10 = -1915133194;
							continue;
						case 5u:
							goto end_IL_0301;
						case 3u:
							result = false;
							num10 = ((int)num2 * -1049706778) ^ 0x780B81B6;
							continue;
						case 17u:
							P_1 = "内部错误: 两处替换串长度不相等, 拒绝改动";
							num10 = -69388568;
							continue;
						case 12u:
							break;
						case 18u:
							P_1 = "版本不合适, 没找到要处理的地方";
							result = false;
							num10 = -1738315021;
							continue;
						case 15u:
							goto end_IL_0301;
						case 10u:
							bytes4 = Encoding.UTF8.GetBytes(_cL);
							num10 = (int)((num2 * 1730996555) ^ 0x4D0C177B);
							continue;
						case 11u:
						{
							int num21;
							int num22;
							if (num12 == 0)
							{
								num21 = -1193584960;
								num22 = num21;
							}
							else
							{
								num21 = -110350687;
								num22 = num21;
							}
							num10 = num21 ^ (int)(num2 * 561370610);
							continue;
						}
						case 13u:
						{
							int num14;
							int num15;
							if (num13 != 0)
							{
								num14 = 872702647;
								num15 = num14;
							}
							else
							{
								num14 = 1776553429;
								num15 = num14;
							}
							num10 = num14 ^ (int)(num2 * 1202110808);
							continue;
						}
						case 0u:
						{
							int num23;
							int num24;
							if (bytes2.Length == 0)
							{
								num23 = -2052128302;
								num24 = num23;
							}
							else
							{
								num23 = -1195327021;
								num24 = num23;
							}
							num10 = num23 ^ (int)(num2 * 2124717579);
							continue;
						}
						case 9u:
							P_1 = "核心资源损坏或缺失 (" + _HK() + "), 拒绝改动 asar —— 请用官方构建的 exe。";
							num10 = -1799486931;
							continue;
						case 14u:
						{
							bytes2 = Encoding.UTF8.GetBytes(_IE);
							bytes3 = Encoding.UTF8.GetBytes(_LD);
							int num18;
							int num19;
							if (bytes.Length == 0)
							{
								num18 = -1047987960;
								num19 = num18;
							}
							else
							{
								num18 = -105108679;
								num19 = num18;
							}
							num10 = num18 ^ (int)(num2 * 348872203);
							continue;
						}
						case 1u:
							num13 = _kI(array, bytes2, bytes3);
							num10 = (int)(num2 * 849176155) ^ -1194614997;
							continue;
						case 19u:
						{
							int num16;
							int num17;
							if (bytes2.Length != bytes3.Length)
							{
								num16 = 1996183328;
								num17 = num16;
							}
							else
							{
								num16 = 1732113243;
								num17 = num16;
							}
							num10 = num16 ^ (int)(num2 * 1397784978);
							continue;
						}
						case 8u:
							goto end_IL_0301;
						default:
							File.WriteAllBytes(P_0, array);
							try
							{
								File.SetLastWriteTimeUtc(P_0, lastWriteTimeUtc);
							}
							catch
							{
							}
							_KD(P_0, true);
							while (true)
							{
								IL_05aa:
								int num11 = -148857485;
								while (true)
								{
									string text;
									switch ((num2 = (uint)(num11 ^ -1934756789)) % 3)
									{
									case 0u:
										break;
									case 2u:
										text = ((num12 > 0) ? " (已处理)" : "");
										goto IL_05ea;
									default:
										result = true;
										goto end_IL_05af;
									}
									goto IL_05aa;
									IL_05ea:
									P_1 = "已屏蔽更新弹窗" + text;
									num11 = -1604844428;
									continue;
									end_IL_05af:
									break;
								}
								break;
							}
							goto end_IL_0301;
						}
						goto IL_03f3_2;
						continue;
						end_IL_0301:
						break;
					}
					break;
				}
				goto end_IL_0003;
				IL_0191:
				int num25;
				if (_3B(P_0))
				{
					num = -1599142509;
					num25 = num;
				}
				else
				{
					num = -1233281675;
					num25 = num;
				}
				continue;
				IL_0159:
				if (list.Count > 0)
				{
					num = (int)(num2 * 1481914723) ^ -47098914;
					continue;
				}
				goto IL_03f3;
			}
			goto IL_0009;
			IL_01ad:
			P_1 = "找不到游戏文件";
			num = -1117626060;
			goto IL_000e;
			end_IL_0003:;
		}
		catch (Exception ex)
		{
			while (true)
			{
				IL_05fe:
				int num26 = -1778122322;
				while (true)
				{
					uint num2;
					switch ((num2 = (uint)(num26 ^ -1934756789)) % 4)
					{
					case 2u:
						break;
					default:
						goto end_IL_0603;
					case 1u:
						P_1 = "失败: " + ex.Message;
						num26 = -925533585;
						continue;
					case 0u:
						result = false;
						num26 = (int)((num2 * 963904884) ^ 0x71CBF318);
						continue;
					case 3u:
						goto end_IL_0603;
					}
					goto IL_05fe;
					continue;
					end_IL_0603:
					break;
				}
				break;
			}
		}
		return result;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static string _h()
	{
		string text = _ZG();
		if (text != null)
		{
			while (true)
			{
				uint num;
				switch ((num = 547092808u) % 3)
				{
				case 0u:
					continue;
				case 1u:
					return Path.Combine(text, "TcVersions");
				}
				break;
			}
		}
		return null;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static bool _AE(out string P_0)
	{
		P_0 = null;
		string text = default;
		string text2 = default;
		int num6 = default;
		string[] files = default;
		long num8 = default;
		int num9 = default;
		string[] files2 = default;
		while (true)
		{
			int num = -92829954;
			while (true)
			{
				uint num2;
				switch ((num2 = (uint)(num ^ -354789180)) % 7)
				{
				case 0u:
					break;
				case 6u:
				{
					text = _h();
					int num12;
					int num13;
					if (text == null)
					{
						num12 = 1188288600;
						num13 = num12;
					}
					else
					{
						num12 = 36103882;
						num13 = num12;
					}
					num = num12 ^ (int)(num2 * 553181418);
					continue;
				}
				case 4u:
					P_0 = "没有更新缓存目录 (本来就是干净的): " + text;
					num = -1780170367;
					continue;
				case 3u:
					return false;
				case 5u:
					if (!Directory.Exists(text))
					{
						num = -1338208979;
						continue;
					}
					try
					{
						int num3 = 0;
						long num4 = 0L;
						while (true)
						{
							int num5 = -808167772;
							while (true)
							{
								int num7;
								switch ((num2 = (uint)(num5 ^ -354789180)) % 5)
								{
								case 3u:
									break;
								case 1u:
									text2 = "";
									num5 = ((int)num2 * -1964105060) ^ 0x32BFB65C;
									continue;
								case 0u:
									num6 = 0;
									goto IL_0223;
								case 4u:
									files = Directory.GetFiles(text, "*_installer.exe");
									num5 = -823317919;
									continue;
								default:
									{
										num8 = 0L;
										try
										{
											num8 = new FileInfo(files[num6]).Length;
										}
										catch
										{
										}
										try
										{
											File.SetAttributes(files[num6], FileAttributes.Normal);
										}
										catch
										{
										}
										File.Delete(files[num6]);
										goto IL_0157;
									}
									IL_0223:
									if (num6 < files.Length)
									{
										goto default;
									}
									num7 = -1303594334;
									goto IL_015c;
									IL_0157:
									num7 = -576861915;
									goto IL_015c;
									IL_015c:
									while (true)
									{
										switch ((num2 = (uint)(num7 ^ -354789180)) % 8)
										{
										case 5u:
											break;
										case 7u:
											num9 = 0;
											num7 = (int)(num2 * 470510206) ^ -1399173219;
											continue;
										case 0u:
											num3++;
											text2 = text2 + ((text2.Length > 0) ? ", " : "") + Path.GetFileName(files[num6]);
											num7 = -237914624;
											continue;
										case 6u:
											files2 = Directory.GetFiles(text, "version_manifest.json");
											num7 = -304848741;
											continue;
										case 4u:
											num6++;
											num7 = (int)(num2 * 2021785603) ^ -1459124014;
											continue;
										case 1u:
											num4 += num8;
											num7 = (int)((num2 * 1635183732) ^ 0x64139CD8);
											continue;
										case 2u:
											goto IL_0223;
										default:
											while (true)
											{
												IL_02ce:
												if (num9 < files2.Length)
												{
													try
													{
														File.SetAttributes(files2[num9], FileAttributes.Normal);
													}
													catch
													{
													}
													File.Delete(files2[num9]);
													num3++;
													goto IL_025f;
												}
												int num10 = -1727897641;
												goto IL_0264;
												IL_0264:
												while (true)
												{
													switch ((num2 = (uint)(num10 ^ -354789180)) % 5)
													{
													case 0u:
														break;
													case 4u:
														text2 = text2 + ((text2.Length > 0) ? ", " : "") + "version_manifest.json";
														num10 = -1320601815;
														continue;
													case 1u:
														num9++;
														num10 = (int)(num2 * 452187261) ^ -1457970704;
														continue;
													case 3u:
														goto IL_02ce;
													default:
														P_0 = ((num3 == 0) ? ("没有已下好的安装包 (本来就是干净的): " + text) : ("已删掉 " + num3 + " 个文件 (" + num4 / 1048576 + " MB): " + text2));
														return true;
													}
													break;
												}
												goto IL_025f;
												IL_025f:
												num10 = -1982905268;
												goto IL_0264;
											}
										}
										break;
									}
									goto IL_0157;
								}
								break;
							}
						}
					}
					catch (Exception ex)
					{
						while (true)
						{
							int num11 = -1503085709;
							while (true)
							{
								switch ((num2 = (uint)(num11 ^ -354789180)) % 3)
								{
								case 2u:
									break;
								case 1u:
									goto IL_0375;
								default:
									return false;
								}
								break;
								IL_0375:
								P_0 = "清理失败: " + ex.Message;
								num11 = -1259484342;
							}
						}
					}
				case 2u:
					P_0 = "找不到 %APPDATA%\\ACLOS";
					num = -661521810;
					continue;
				default:
					return true;
				}
				break;
			}
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static void _tK()
	{
		_mb = "zh-CN";
	}

	public static string _6m(int P_0)
	{
		return _PA[P_0];
	}

	public static int _GJ(string P_0)
	{
		if (P_0 == null)
		{
			goto IL_0003;
		}
		goto IL_0054;
		IL_0003:
		int num = 1178646394;
		goto IL_0008;
		IL_0008:
		int num3 = default;
		string strB = default;
		while (true)
		{
			uint num2;
			switch ((num2 = (uint)(num ^ 0x50164407)) % 10)
			{
			case 3u:
				break;
			case 2u:
				num = (int)((num2 * 1837559522) ^ 0x48CDF043);
				continue;
			case 7u:
				goto IL_0054;
			case 1u:
				return -1;
			case 0u:
				num3++;
				num = 1627668707;
				continue;
			case 9u:
				goto IL_0087;
			case 5u:
				return num3;
			case 4u:
				goto IL_00bf;
			case 8u:
				num3 = 0;
				num = ((int)num2 * -114845596) ^ -1261377873;
				continue;
			default:
				return -1;
			}
			break;
			IL_00bf:
			int num4;
			if (num3 >= _kc.Length)
			{
				num = 2025161001;
				num4 = num;
			}
			else
			{
				num = 1871140848;
				num4 = num;
			}
			continue;
			IL_0087:
			int num5;
			if (string.Compare(_kc[num3], strB, ignoreCase: true) == 0)
			{
				num = 215661872;
				num5 = num;
			}
			else
			{
				num = 1359944165;
				num5 = num;
			}
		}
		goto IL_0003;
		IL_0054:
		strB = P_0.Replace('_', '-').Trim();
		num = 1403143593;
		goto IL_0008;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static string _UF()
	{
		return Path.Combine(_xD(), "textapply.txt");
	}

	public static string _mI()
	{
		string text = _vC();
		while (true)
		{
			int num = 1038779965;
			while (true)
			{
				uint num2;
				int num3;
				switch ((num2 = (uint)(num ^ 0xE9A99D8)) % 4)
				{
				case 3u:
					break;
				case 1u:
				{
					int num4;
					if (text == null)
					{
						num3 = -1932632973;
						num4 = num3;
					}
					else
					{
						num3 = -533656251;
						num4 = num3;
					}
					goto IL_003d;
				}
				case 0u:
					return Path.GetDirectoryName(text);
				default:
					return null;
				}
				break;
				IL_003d:
				num = num3 ^ ((int)num2 * -1764436503);
			}
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static string _Dj()
	{
		_tK();
		string text = default;
		while (true)
		{
			int num = 1720751028;
			while (true)
			{
				uint num2;
				switch ((num2 = (uint)(num ^ 0x24460D0D)) % 5)
				{
				case 0u:
					break;
				case 3u:
					text = _mI();
					num = ((int)num2 * -1528102764) ^ -64115998;
					continue;
				case 2u:
				{
					int num3;
					int num4;
					if (text != null)
					{
						num3 = -67769840;
						num4 = num3;
					}
					else
					{
						num3 = -1601532179;
						num4 = num3;
					}
					num = num3 ^ (int)(num2 * 46252354);
					continue;
				}
				case 4u:
					return null;
				default:
					return Path.Combine(Path.Combine(Path.Combine(Path.Combine(text, "Localization"), "Game"), _mb), "Game.locres");
				}
				break;
			}
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static string _HD()
	{
		_tK();
		string text = default;
		while (true)
		{
			int num = 990188259;
			while (true)
			{
				uint num2;
				switch ((num2 = (uint)(num ^ 0x560D7314)) % 5)
				{
				case 3u:
					break;
				case 1u:
					text = _mI();
					num = ((int)num2 * -1661978741) ^ 0x6C4AB1D5;
					continue;
				case 4u:
					return null;
				case 0u:
				{
					int num3;
					int num4;
					if (text != null)
					{
						num3 = -387684527;
						num4 = num3;
					}
					else
					{
						num3 = -1417019612;
						num4 = num3;
					}
					num = num3 ^ (int)(num2 * 1327566356);
					continue;
				}
				default:
					return Path.Combine(Path.Combine(Path.Combine(Path.Combine(text, "Localization"), "Reignition"), _mb), "Reignition.locres");
				}
				break;
			}
		}
	}

	public static byte[] _2I(byte[] P_0)
	{
		MemoryStream memoryStream = new MemoryStream(P_0);
		try
		{
			GZipStream gZipStream = new GZipStream(memoryStream, CompressionMode.Decompress);
			try
			{
				MemoryStream memoryStream2 = new MemoryStream();
				try
				{
					byte[] array = new byte[65536];
					int count = default;
					while (true)
					{
						int num = 344359365;
						while (true)
						{
							uint num2;
							switch ((num2 = (uint)(num ^ 0x6769987B)) % 5)
							{
							case 3u:
								break;
							case 0u:
							{
								int num3;
								if ((count = gZipStream.Read(array, 0, array.Length)) <= 0)
								{
									num = 995644040;
									num3 = num;
								}
								else
								{
									num = 1590526349;
									num3 = num;
								}
								continue;
							}
							case 2u:
								memoryStream2.Write(array, 0, count);
								num = 817354982;
								continue;
							case 4u:
								num = (int)(num2 * 180215546) ^ -845136022;
								continue;
							default:
								return memoryStream2.ToArray();
							}
							break;
						}
					}
				}
				finally
				{
					if (memoryStream2 != null)
					{
						while (true)
						{
							IL_009e:
							int num4 = 1122881056;
							while (true)
							{
								uint num2;
								switch ((num2 = (uint)(num4 ^ 0x6769987B)) % 3)
								{
								case 2u:
									break;
								default:
									goto end_IL_00a3;
								case 1u:
									goto IL_00c1;
								case 0u:
									goto end_IL_00a3;
								}
								goto IL_009e;
								IL_00c1:
								((IDisposable)memoryStream2).Dispose();
								num4 = ((int)num2 * -1459612067) ^ 0x7E01D24D;
								continue;
								end_IL_00a3:
								break;
							}
							break;
						}
					}
				}
			}
			finally
			{
				if (gZipStream != null)
				{
					while (true)
					{
						IL_00db:
						int num5 = 34393625;
						while (true)
						{
							uint num2;
							switch ((num2 = (uint)(num5 ^ 0x6769987B)) % 3)
							{
							case 0u:
								break;
							default:
								goto end_IL_00e0;
							case 2u:
								goto IL_00fe;
							case 1u:
								goto end_IL_00e0;
							}
							goto IL_00db;
							IL_00fe:
							((IDisposable)gZipStream).Dispose();
							num5 = ((int)num2 * -1035307597) ^ 0x1B00F431;
							continue;
							end_IL_00e0:
							break;
						}
						break;
					}
				}
			}
		}
		finally
		{
			if (memoryStream != null)
			{
				while (true)
				{
					IL_0118:
					int num6 = 1258908830;
					while (true)
					{
						uint num2;
						switch ((num2 = (uint)(num6 ^ 0x6769987B)) % 3)
						{
						case 0u:
							break;
						default:
							goto end_IL_011d;
						case 1u:
							goto IL_013b;
						case 2u:
							goto end_IL_011d;
						}
						goto IL_0118;
						IL_013b:
						((IDisposable)memoryStream).Dispose();
						num6 = (int)((num2 * 1791971860) ^ 0x7ACDE788);
						continue;
						end_IL_011d:
						break;
					}
					break;
				}
			}
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static bool _Vh(out string P_0)
	{
		P_0 = null;
		bool result = default;
		int num7 = default;
		string text5 = default;
		string text3 = default;
		string[] array3 = default;
		HashSet<string> hashSet = default;
		Dictionary<string, string> dictionary = default;
		string[] array2 = default;
		int num5 = default;
		string[] array = default;
		string text4 = default;
		while (true)
		{
			int num = -286407547;
			while (true)
			{
				uint num2;
				switch ((num2 = (uint)(num ^ -375658902)) % 3)
				{
				case 0u:
					break;
				case 2u:
					if (_YF != null)
					{
						goto IL_002d;
					}
					try
					{
						string text = _dj._Yk(out var text2);
						while (true)
						{
							IL_0047:
							int num3 = -1093129699;
							while (true)
							{
								switch ((num2 = (uint)(num3 ^ -375658902)) % 32)
								{
								case 0u:
									break;
								case 12u:
									result = false;
									goto end_IL_004c;
								case 28u:
									num7 = 0;
									num3 = ((int)num2 * -611201500) ^ 0x789F4247;
									continue;
								case 17u:
								{
									int num13;
									int num14;
									if (text5 == null)
									{
										num13 = 1343637828;
										num14 = num13;
									}
									else
									{
										num13 = 978383122;
										num14 = num13;
									}
									num3 = num13 ^ (int)(num2 * 1997600138);
									continue;
								}
								case 16u:
								{
									int num19;
									if (text3.StartsWith("label="))
									{
										num3 = -1040742040;
										num19 = num3;
									}
									else
									{
										num3 = -305443575;
										num19 = num3;
									}
									continue;
								}
								case 27u:
									text3 = array3[num7].Trim();
									num3 = -163753773;
									continue;
								case 13u:
									array3 = text5.Split('\n');
									num3 = ((int)num2 * -1791558740) ^ 0x7CC3BBAA;
									continue;
								case 26u:
									text5 = _dj._1A(text);
									num3 = -1367107461;
									continue;
								case 20u:
									P_0 = "规则下载失败 (" + text2 + ")";
									num3 = -761693742;
									continue;
								case 4u:
									P_0 = "规则验签失败";
									result = false;
									num3 = -1956116235;
									continue;
								case 7u:
								{
									int num10;
									if (num7 < array3.Length)
									{
										num3 = -129815919;
										num10 = num3;
									}
									else
									{
										num3 = -416187644;
										num10 = num3;
									}
									continue;
								}
								case 22u:
									hashSet = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
									num3 = (int)((num2 * 1311046002) ^ 0x143AF68B);
									continue;
								case 1u:
									dictionary[array2[0].Trim()] = array2[1].Trim();
									num3 = ((int)num2 * -1338406928) ^ 0x3F396AF9;
									continue;
								case 6u:
									num5++;
									num3 = -754747825;
									continue;
								case 31u:
									goto end_IL_004c;
								case 11u:
									P_0 = "规则里没有可用语言";
									num3 = -128690714;
									continue;
								case 19u:
									array = text3.Substring(6).Split(',');
									num3 = (int)((num2 * 2016301993) ^ 0x4A42EF68);
									continue;
								case 8u:
									num3 = ((int)num2 * -2047638191) ^ 0x61B5F21;
									continue;
								case 18u:
									dictionary = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
									num3 = -1526891940;
									continue;
								case 23u:
								{
									int num17;
									int num18;
									if (text == null)
									{
										num17 = 396950085;
										num18 = num17;
									}
									else
									{
										num17 = 999001451;
										num18 = num17;
									}
									num3 = num17 ^ (int)(num2 * 691769565);
									continue;
								}
								case 30u:
								{
									int num15;
									int num16;
									if (text4.Trim().Length <= 0)
									{
										num15 = 1475898554;
										num16 = num15;
									}
									else
									{
										num15 = 1760795059;
										num16 = num15;
									}
									num3 = num15 ^ ((int)num2 * -898404459);
									continue;
								}
								case 29u:
									num3 = (int)(num2 * 853547908) ^ -391085191;
									continue;
								case 14u:
								{
									int num11;
									int num12;
									if (hashSet.Count != 0)
									{
										num11 = 1348580297;
										num12 = num11;
									}
									else
									{
										num11 = 274064471;
										num12 = num11;
									}
									num3 = num11 ^ (int)(num2 * 1490039725);
									continue;
								}
								case 2u:
								{
									array2 = text3.Substring(6).Split(new char[1] { '|' }, 2);
									int num8;
									int num9;
									if (array2.Length != 2)
									{
										num8 = 1612446563;
										num9 = num8;
									}
									else
									{
										num8 = 701769217;
										num9 = num8;
									}
									num3 = num8 ^ (int)(num2 * 1225366965);
									continue;
								}
								case 3u:
									num7++;
									num3 = -1443346035;
									continue;
								case 24u:
									result = false;
									goto end_IL_004c;
								case 10u:
									text4 = array[num5];
									num3 = -1079331436;
									continue;
								case 5u:
								{
									int num6;
									if (num5 < array.Length)
									{
										num3 = -2051338656;
										num6 = num3;
									}
									else
									{
										num3 = -1289886782;
										num6 = num3;
									}
									continue;
								}
								case 9u:
									num5 = 0;
									num3 = (int)(num2 * 1956102077) ^ -431732054;
									continue;
								case 15u:
									hashSet.Add(text4.Trim());
									num3 = (int)((num2 * 1701576170) ^ 0x4DF226DA);
									continue;
								case 25u:
								{
									int num4;
									if (!text3.StartsWith("langs="))
									{
										num3 = -1053032774;
										num4 = num3;
									}
									else
									{
										num3 = -942588999;
										num4 = num3;
									}
									continue;
								}
								default:
									_Bb = dictionary;
									_YF = hashSet;
									result = true;
									goto end_IL_004c;
								}
								goto IL_0047;
								continue;
								end_IL_004c:
								break;
							}
							break;
						}
					}
					catch (Exception ex)
					{
						P_0 = "规则加载失败: " + ex.Message;
						result = false;
					}
					return result;
				default:
					return true;
				}
				break;
				IL_002d:
				num = ((int)num2 * -1560391170) ^ 0x723E0D3;
			}
		}
	}

	public static bool _1l(string P_0)
	{
		if (_YF != null)
		{
			while (true)
			{
				int num = 401265711;
				while (true)
				{
					uint num2;
					switch ((num2 = (uint)(num ^ 0x288A6595)) % 4)
					{
					case 0u:
						break;
					case 2u:
					{
						int num3;
						int num4;
						if (P_0 != null)
						{
							num3 = 478344348;
							num4 = num3;
						}
						else
						{
							num3 = 626330050;
							num4 = num3;
						}
						num = num3 ^ ((int)num2 * -1269569991);
						continue;
					}
					case 3u:
						return _YF.Contains(P_0);
					default:
						goto end_IL_0007;
					}
					break;
				}
				continue;
				end_IL_0007:
				break;
			}
		}
		return false;
	}

	public static string _di(string P_0)
	{
		if (_Bb != null)
		{
			string value = default;
			while (true)
			{
				int num = 1279006215;
				while (true)
				{
					uint num2;
					switch ((num2 = (uint)(num ^ 0x48EB104D)) % 6)
					{
					case 3u:
						break;
					case 0u:
						goto IL_0035;
					case 4u:
						goto end_IL_0007;
					case 1u:
						return null;
					case 2u:
					{
						int num3;
						int num4;
						if (P_0 == null)
						{
							num3 = 410450317;
							num4 = num3;
						}
						else
						{
							num3 = 1566719483;
							num4 = num3;
						}
						num = num3 ^ ((int)num2 * -688504968);
						continue;
					}
					default:
						return value;
					}
					break;
					IL_0035:
					int num5;
					if (!_Bb.TryGetValue(P_0, out value))
					{
						num = 476826996;
						num5 = num;
					}
					else
					{
						num = 477132056;
						num5 = num;
					}
				}
				continue;
				end_IL_0007:
				break;
			}
		}
		return null;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static bool _Ql(string P_0, string P_1, out string P_2)
	{
		P_2 = null;
		_vk = null;
		bool result = default;
		try
		{
			string text = _dj._Uk(P_0, P_1, out var text2);
			if (text == null)
			{
				goto IL_0019;
			}
			goto IL_01c6;
			IL_0019:
			int num = -2124627629;
			goto IL_001e;
			IL_001e:
			string text5 = default;
			Dictionary<string, string> dictionary = default;
			int num9 = default;
			string value2 = default;
			string text4 = default;
			int num12 = default;
			string[] array = default;
			string text3 = default;
			long result2 = default;
			string text6 = default;
			string value = default;
			while (true)
			{
				uint num2;
				switch ((num2 = (uint)(num ^ -1634160991)) % 39)
				{
				case 35u:
					break;
				case 33u:
					goto IL_00d0;
				case 5u:
					text5 = _dj._yC(text);
					num = -1554566774;
					continue;
				case 16u:
					P_2 = "计划缺少 match/replace";
					result = false;
					num = -1948149150;
					continue;
				case 37u:
					dictionary = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
					num = -1144412031;
					continue;
				case 4u:
				{
					int num17;
					int num18;
					if (text5 != null)
					{
						num17 = 663643718;
						num18 = num17;
					}
					else
					{
						num17 = 2045400968;
						num18 = num17;
					}
					num = num17 ^ ((int)num2 * -707637589);
					continue;
				}
				case 12u:
				{
					int num10;
					int num11;
					if (num9 <= 0)
					{
						num10 = -1636746106;
						num11 = num10;
					}
					else
					{
						num10 = -2112802698;
						num11 = num10;
					}
					num = num10 ^ (int)(num2 * 80375893);
					continue;
				}
				case 26u:
				{
					int num19;
					int num20;
					if (!(_dj._CK(value2) != _dj._CK(_dj._7E())))
					{
						num19 = -2024755229;
						num20 = num19;
					}
					else
					{
						num19 = -190622324;
						num20 = num19;
					}
					num = num19 ^ (int)(num2 * 1991521710);
					continue;
				}
				case 38u:
					P_2 = "计划与本机不匹配";
					result = false;
					goto end_IL_0009;
				case 28u:
					goto IL_01c6;
				case 14u:
				{
					int num7;
					int num8;
					if (_PC._nC(text4, text5))
					{
						num7 = 377760757;
						num8 = num7;
					}
					else
					{
						num7 = 1097236656;
						num8 = num7;
					}
					num = num7 ^ ((int)num2 * -1819507548);
					continue;
				}
				case 20u:
					goto end_IL_0009;
				case 17u:
					goto end_IL_0009;
				case 9u:
					num12++;
					num = -586400773;
					continue;
				case 1u:
					P_2 = "计划下载失败 (" + text2 + ")";
					result = false;
					goto end_IL_0009;
				case 11u:
					text4 = _dj._pF(text);
					num = ((int)num2 * -128403746) ^ 0x2B97C413;
					continue;
				case 29u:
					goto IL_0283;
				case 15u:
					array = text3.Split('\n');
					num = ((int)num2 * -423147566) ^ 0x5825A01C;
					continue;
				case 0u:
				{
					int num15;
					int num16;
					if (result2 >= (long)(DateTime.UtcNow - new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc)).TotalMilliseconds)
					{
						num15 = 2003388768;
						num16 = num15;
					}
					else
					{
						num15 = 504451666;
						num16 = num15;
					}
					num = num15 ^ ((int)num2 * -400048687);
					continue;
				}
				case 30u:
					num = ((int)num2 * -230157445) ^ 0x4A973EA9;
					continue;
				case 19u:
					goto IL_0359;
				case 32u:
					result = false;
					goto end_IL_0009;
				case 36u:
					P_2 = "计划验签失败";
					num = -578560550;
					continue;
				case 7u:
					goto end_IL_0009;
				case 25u:
					text6 = array[num12].Trim();
					num = -2087744410;
					continue;
				case 8u:
					dictionary[text6.Substring(0, num9)] = text6.Substring(num9 + 1);
					num = ((int)num2 * -311484809) ^ 0x78E4761D;
					continue;
				case 10u:
					P_2 = "计划原生校验失败";
					result = false;
					num = -549968997;
					continue;
				case 22u:
				{
					int num13;
					int num14;
					if (text4 == null)
					{
						num13 = -1907489538;
						num14 = num13;
					}
					else
					{
						num13 = -884673861;
						num14 = num13;
					}
					num = num13 ^ ((int)num2 * -155049278);
					continue;
				}
				case 34u:
					goto IL_0442;
				case 23u:
					P_2 = "计划原生RSA校验失败";
					result = false;
					num = -1834602106;
					continue;
				case 6u:
					goto IL_0475;
				case 13u:
					goto end_IL_0009;
				case 24u:
					num12 = 0;
					num = ((int)num2 * -717502581) ^ -1175335768;
					continue;
				case 18u:
					num9 = text6.IndexOf('=');
					num = (int)((num2 * 1632914264) ^ 0x6E71EFB8);
					continue;
				case 27u:
					P_2 = "计划已过期";
					result = false;
					num = -2104400174;
					continue;
				case 31u:
					goto IL_04f5;
				case 2u:
				{
					int num5;
					int num6;
					if (long.TryParse(value, out result2))
					{
						num5 = 290055301;
						num6 = num5;
					}
					else
					{
						num5 = 1968642182;
						num6 = num5;
					}
					num = num5 ^ (int)(num2 * 277402993);
					continue;
				}
				case 3u:
				{
					int num3;
					int num4;
					if (text3 != null)
					{
						num3 = -156167740;
						num4 = num3;
					}
					else
					{
						num3 = -265043185;
						num4 = num3;
					}
					num = num3 ^ ((int)num2 * -1190791819);
					continue;
				}
				default:
					_vk = dictionary;
					result = true;
					goto end_IL_0009;
				}
				break;
				IL_04f5:
				int num21;
				if (num12 >= array.Length)
				{
					num = -1948632769;
					num21 = num;
				}
				else
				{
					num = -388790339;
					num21 = num;
				}
				continue;
				IL_0442:
				int num22;
				if (_PC._sB(text3))
				{
					num = -1804514770;
					num22 = num;
				}
				else
				{
					num = -1240740639;
					num22 = num;
				}
				continue;
				IL_0283:
				dictionary.TryGetValue("nonce", out var value3);
				dictionary.TryGetValue("exp", out value);
				dictionary.TryGetValue("hwid", out value2);
				int num23;
				if (string.IsNullOrEmpty(value3))
				{
					num = -173713705;
					num23 = num;
				}
				else
				{
					num = -622872512;
					num23 = num;
				}
				continue;
				IL_0475:
				int num24;
				if (string.IsNullOrEmpty(value2))
				{
					num = -740199172;
					num24 = num;
				}
				else
				{
					num = -2087913303;
					num24 = num;
				}
				continue;
				IL_00d0:
				int num25;
				if (!dictionary.ContainsKey("match"))
				{
					num = -1615182524;
					num25 = num;
				}
				else
				{
					num = -1891676075;
					num25 = num;
				}
				continue;
				IL_0359:
				int num26;
				if (dictionary.ContainsKey("replace"))
				{
					num = -1981101677;
					num26 = num;
				}
				else
				{
					num = -1615182524;
					num26 = num;
				}
			}
			goto IL_0019;
			IL_01c6:
			text3 = _dj._1A(text);
			num = -287645801;
			goto IL_001e;
			end_IL_0009:;
		}
		catch (Exception ex)
		{
			while (true)
			{
				IL_0567:
				int num27 = -996391802;
				while (true)
				{
					uint num2;
					switch ((num2 = (uint)(num27 ^ -1634160991)) % 3)
					{
					case 0u:
						break;
					case 1u:
						goto IL_058a;
					default:
						result = false;
						goto end_IL_056c;
					}
					goto IL_0567;
					IL_058a:
					P_2 = "计划加载失败: " + ex.Message;
					num27 = -1690804696;
					continue;
					end_IL_056c:
					break;
				}
				break;
			}
		}
		return result;
	}

	public static string _Ei(string P_0)
	{
		if (_vk != null)
		{
			string value = default;
			while (true)
			{
				int num = -787436176;
				while (true)
				{
					uint num2;
					switch ((num2 = (uint)(num ^ -535873096)) % 6)
					{
					case 0u:
						break;
					case 2u:
					{
						int num3;
						int num4;
						if (P_0 != null)
						{
							num3 = 791592139;
							num4 = num3;
						}
						else
						{
							num3 = 440118279;
							num4 = num3;
						}
						num = num3 ^ (int)(num2 * 215863335);
						continue;
					}
					case 1u:
						goto IL_0051;
					case 3u:
						return null;
					case 5u:
						goto end_IL_0007;
					default:
						return value;
					}
					break;
					IL_0051:
					int num5;
					if (_vk.TryGetValue(P_0, out value))
					{
						num = -2028342360;
						num5 = num;
					}
					else
					{
						num = -2105000485;
						num5 = num;
					}
				}
				continue;
				end_IL_0007:
				break;
			}
		}
		return null;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static bool _KC(out string P_0)
	{
		P_0 = null;
		bool result = default;
		try
		{
			string text = _dj._qd(out var text2);
			string text6 = default;
			string[] array = default;
			int num4 = default;
			int num9 = default;
			string[] array2 = default;
			HashSet<string> hashSet = default;
			string text3 = default;
			string text5 = default;
			string text4 = default;
			string s = default;
			long result2 = default;
			string value = default;
			while (true)
			{
				IL_000b:
				int num = -1517104625;
				while (true)
				{
					uint num2;
					switch ((num2 = (uint)(num ^ -546128804)) % 47)
					{
					case 15u:
						break;
					case 35u:
					{
						text6 = array[num4];
						int num18;
						if (text6.Trim().Length > 0)
						{
							num = -533286044;
							num18 = num;
						}
						else
						{
							num = -1359584833;
							num18 = num;
						}
						continue;
					}
					case 18u:
					{
						int num12;
						if (num9 < array2.Length)
						{
							num = -1871998964;
							num12 = num;
						}
						else
						{
							num = -75799618;
							num12 = num;
						}
						continue;
					}
					case 20u:
					{
						int num23;
						int num24;
						if (hashSet.Count != 0)
						{
							num23 = -1271679028;
							num24 = num23;
						}
						else
						{
							num23 = -472716196;
							num24 = num23;
						}
						num = num23 ^ (int)(num2 * 2102903617);
						continue;
					}
					case 25u:
						result = false;
						goto end_IL_0010;
					case 33u:
						goto end_IL_0010;
					case 6u:
						P_0 = "动作清单验签失败";
						result = false;
						goto end_IL_0010;
					case 29u:
						hashSet.Add(text6.Trim());
						num = (int)(num2 * 1310156982) ^ -1603276689;
						continue;
					case 45u:
						num9 = 0;
						num = ((int)num2 * -801410176) ^ 0xAB1869B;
						continue;
					case 7u:
					{
						int num11;
						if (text3.StartsWith("nonce="))
						{
							num = -1405476075;
							num11 = num;
						}
						else
						{
							num = -1072599602;
							num11 = num;
						}
						continue;
					}
					case 23u:
						_Qh = hashSet;
						num = -1004913377;
						continue;
					case 12u:
						P_0 = "动作清单已过期";
						num = -1954899121;
						continue;
					case 42u:
					{
						int num19;
						int num20;
						if (text != null)
						{
							num19 = 1077342611;
							num20 = num19;
						}
						else
						{
							num19 = 565122938;
							num20 = num19;
						}
						num = num19 ^ ((int)num2 * -1229811225);
						continue;
					}
					case 1u:
					{
						int num14;
						int num15;
						if (!(_dj._CK(text5) != _dj._CK(_dj._7E())))
						{
							num14 = -1483377728;
							num15 = num14;
						}
						else
						{
							num14 = -966614316;
							num15 = num14;
						}
						num = num14 ^ ((int)num2 * -1556236371);
						continue;
					}
					case 16u:
					{
						int num8;
						if (num4 < array.Length)
						{
							num = -1987901828;
							num8 = num;
						}
						else
						{
							num = -1731476267;
							num8 = num;
						}
						continue;
					}
					case 0u:
					{
						text4 = _dj._1A(text);
						int num6;
						if (text4 != null)
						{
							num = -100464129;
							num6 = num;
						}
						else
						{
							num = -998116338;
							num6 = num;
						}
						continue;
					}
					case 37u:
					{
						int num21;
						int num22;
						if (!long.TryParse(s, out result2))
						{
							num21 = 1982158638;
							num22 = num21;
						}
						else
						{
							num21 = 1485379008;
							num22 = num21;
						}
						num = num21 ^ ((int)num2 * -379522906);
						continue;
					}
					case 9u:
						hashSet = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
						num = -592283213;
						continue;
					case 14u:
						text3 = array2[num9].Trim();
						num = -369797202;
						continue;
					case 36u:
						value = null;
						num = ((int)num2 * -1940196834) ^ 0x26AD4E59;
						continue;
					case 26u:
						s = null;
						num = ((int)num2 * -25679097) ^ -720859525;
						continue;
					case 31u:
					{
						int num16;
						int num17;
						if (result2 >= (long)(DateTime.UtcNow - new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc)).TotalMilliseconds)
						{
							num16 = -1107404536;
							num17 = num16;
						}
						else
						{
							num16 = -1020639446;
							num17 = num16;
						}
						num = num16 ^ (int)(num2 * 44161282);
						continue;
					}
					case 34u:
					{
						int num13;
						if (!text3.StartsWith("exp="))
						{
							num = -1000835553;
							num13 = num;
						}
						else
						{
							num = -1348008501;
							num13 = num;
						}
						continue;
					}
					case 30u:
					{
						int num10;
						if (text3.StartsWith("actions="))
						{
							num = -82548127;
							num10 = num;
						}
						else
						{
							num = -1731476267;
							num10 = num;
						}
						continue;
					}
					case 21u:
						P_0 = "动作清单为空";
						num = -804693991;
						continue;
					case 19u:
						num9++;
						num = -949036773;
						continue;
					case 39u:
						num = ((int)num2 * -667260158) ^ 0x795CA353;
						continue;
					case 5u:
						P_0 = "动作清单与本机不匹配";
						num = -786965678;
						continue;
					case 10u:
						s = text3.Substring(4);
						num = ((int)num2 * -1274655168) ^ 0x7888E8DF;
						continue;
					case 8u:
					{
						int num7;
						if (!string.IsNullOrEmpty(text5))
						{
							num = -1745992218;
							num7 = num;
						}
						else
						{
							num = -242738586;
							num7 = num;
						}
						continue;
					}
					case 27u:
						goto end_IL_0010;
					case 40u:
						num4 = 0;
						num = (int)(num2 * 1854349175) ^ -1725292490;
						continue;
					case 17u:
						text5 = text3.Substring(5);
						num = (int)(num2 * 402971681) ^ -1485058051;
						continue;
					case 32u:
						text5 = null;
						array2 = text4.Split('\n');
						num = (int)((num2 * 10991582) ^ 0x5801B121);
						continue;
					case 28u:
						result = false;
						goto end_IL_0010;
					case 43u:
					{
						int num5;
						if (!text3.StartsWith("hwid="))
						{
							num = -766113607;
							num5 = num;
						}
						else
						{
							num = -1896006151;
							num5 = num;
						}
						continue;
					}
					case 13u:
						P_0 = "动作清单下载失败 (" + text2 + ")";
						num = -186809463;
						continue;
					case 22u:
						result = false;
						num = ((int)num2 * -1397519845) ^ -957615686;
						continue;
					case 41u:
						num = (int)(num2 * 2097855334) ^ -923129843;
						continue;
					case 38u:
						num = ((int)num2 * -1507078252) ^ 0x6E1FB39;
						continue;
					case 11u:
						num = (int)((num2 * 638453310) ^ 0x6D985292);
						continue;
					case 44u:
						num4++;
						num = -522625020;
						continue;
					case 4u:
						result = false;
						num = ((int)num2 * -1165045532) ^ -1686389387;
						continue;
					case 46u:
					{
						int num3;
						if (!string.IsNullOrEmpty(value))
						{
							num = -2010725294;
							num3 = num;
						}
						else
						{
							num = -491278790;
							num3 = num;
						}
						continue;
					}
					case 24u:
						array = text3.Substring(8).Split(',');
						num = ((int)num2 * -820597697) ^ 0xA369226;
						continue;
					case 3u:
						value = text3.Substring(6);
						num = (int)((num2 * 1851375713) ^ 0x514250AA);
						continue;
					default:
						result = true;
						goto end_IL_0010;
					}
					goto IL_000b;
					continue;
					end_IL_0010:
					break;
				}
				break;
			}
		}
		catch (Exception ex)
		{
			P_0 = "动作清单加载失败: " + ex.Message;
			result = false;
		}
		return result;
	}

	public static bool _2h(string P_0)
	{
		if (_Qh != null)
		{
			while (true)
			{
				int num = -1567002581;
				while (true)
				{
					uint num2;
					switch ((num2 = (uint)(num ^ -757097930)) % 4)
					{
					case 0u:
						break;
					case 1u:
					{
						int num3;
						int num4;
						if (P_0 == null)
						{
							num3 = -633547616;
							num4 = num3;
						}
						else
						{
							num3 = -819379083;
							num4 = num3;
						}
						num = num3 ^ (int)(num2 * 965900085);
						continue;
					}
					case 2u:
						return _Qh.Contains(P_0);
					default:
						goto end_IL_0007;
					}
					break;
				}
				continue;
				end_IL_0007:
				break;
			}
		}
		return false;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static bool _Rk(string P_0, out string P_1)
	{
		P_1 = null;
		bool result = default;
		try
		{
			string text = _dj._ac(P_0, out var text2);
			string text8 = default;
			string[] array = default;
			string text4 = default;
			int num12 = default;
			string value = default;
			string text5 = default;
			string text9 = default;
			string text6 = default;
			string text3 = default;
			string s = default;
			string text10 = default;
			string text11 = default;
			string text7 = default;
			int num7 = default;
			string text12 = default;
			long result2 = default;
			while (true)
			{
				IL_000c:
				int num = -342322182;
				while (true)
				{
					uint num2;
					switch ((num2 = (uint)(num ^ -1575463701)) % 59)
					{
					case 0u:
						break;
					default:
						goto end_IL_0011;
					case 58u:
						text8 = null;
						array = text4.Split('\n');
						num12 = 0;
						num = ((int)num2 * -1027327436) ^ -1155395934;
						continue;
					case 38u:
						value = text5;
						num = ((int)num2 * -165306731) ^ 0xC8B8E13;
						continue;
					case 57u:
						text9 = null;
						num = -516594749;
						continue;
					case 12u:
					{
						int num30;
						int num31;
						if (!(_dj._CK(text8) != _dj._CK(_dj._7E())))
						{
							num30 = 1035586310;
							num31 = num30;
						}
						else
						{
							num30 = 1871676840;
							num31 = num30;
						}
						num = num30 ^ (int)(num2 * 338464075);
						continue;
					}
					case 10u:
					{
						int num16;
						if (string.IsNullOrEmpty(text8))
						{
							num = -692522883;
							num16 = num;
						}
						else
						{
							num = -1750867532;
							num16 = num;
						}
						continue;
					}
					case 5u:
					{
						int num34;
						if (text6 == "mode")
						{
							num = -656568283;
							num34 = num;
						}
						else
						{
							num = -633856172;
							num34 = num;
						}
						continue;
					}
					case 30u:
						result = false;
						num = ((int)num2 * -2117497223) ^ 0x61A956BA;
						continue;
					case 24u:
						P_1 = "文字计划原生校验失败";
						num = -689002209;
						continue;
					case 26u:
						num = (int)((num2 * 1570469698) ^ 0x7200CD);
						continue;
					case 49u:
					{
						int num10;
						int num11;
						if (text4 == null)
						{
							num10 = -484437374;
							num11 = num10;
						}
						else
						{
							num10 = -1150085887;
							num11 = num10;
						}
						num = num10 ^ (int)(num2 * 893567938);
						continue;
					}
					case 32u:
						text8 = text5;
						num = (int)((num2 * 622789377) ^ 0x3F09F6FC);
						continue;
					case 48u:
						text3 = text5;
						num = ((int)num2 * -841120318) ^ -1591833328;
						continue;
					case 23u:
						goto end_IL_0011;
					case 45u:
						result = true;
						num = -57427862;
						continue;
					case 50u:
					{
						int num28;
						int num29;
						if (text == null)
						{
							num28 = 1996326077;
							num29 = num28;
						}
						else
						{
							num28 = 627649821;
							num29 = num28;
						}
						num = num28 ^ ((int)num2 * -1718871811);
						continue;
					}
					case 56u:
						value = null;
						s = null;
						num = (int)(num2 * 1097637794) ^ -1046024633;
						continue;
					case 2u:
						goto end_IL_0011;
					case 14u:
						result = false;
						num = (int)((num2 * 646602290) ^ 0x4916469C);
						continue;
					case 1u:
						num = (int)(num2 * 104652873) ^ -1584105963;
						continue;
					case 27u:
						goto end_IL_0011;
					case 42u:
						num = ((int)num2 * -822225311) ^ 0x58EBC2C0;
						continue;
					case 41u:
						P_1 = "文字计划与本机不匹配";
						num = -1513420213;
						continue;
					case 7u:
						text4 = _dj._1A(text);
						num = -1421737550;
						continue;
					case 37u:
						num = ((int)num2 * -1775250416) ^ 0x77DFB9C7;
						continue;
					case 52u:
						P_1 = "文字计划已过期";
						num = -1602794206;
						continue;
					case 16u:
						result = false;
						num = ((int)num2 * -1693457657) ^ 0xC5B467F;
						continue;
					case 25u:
					{
						text10 = _dj._pF(text);
						int num17;
						int num18;
						if (text11 != null)
						{
							num17 = -1620829286;
							num18 = num17;
						}
						else
						{
							num17 = -1641850094;
							num18 = num17;
						}
						num = num17 ^ (int)(num2 * 1762772720);
						continue;
					}
					case 47u:
					{
						int num14;
						if (!(text6 == "target"))
						{
							num = -1922190290;
							num14 = num;
						}
						else
						{
							num = -1912594632;
							num14 = num;
						}
						continue;
					}
					case 39u:
					{
						int num8;
						if (text6 == "hwid")
						{
							num = -732914272;
							num8 = num;
						}
						else
						{
							num = -1196401481;
							num8 = num;
						}
						continue;
					}
					case 17u:
						text6 = text7.Substring(0, num7);
						text5 = text7.Substring(num7 + 1);
						num = (int)(num2 * 284221803) ^ -501815335;
						continue;
					case 3u:
					{
						int num4;
						if (string.IsNullOrEmpty(value))
						{
							num = -1988819808;
							num4 = num;
						}
						else
						{
							num = -805685169;
							num4 = num;
						}
						continue;
					}
					case 40u:
						num12++;
						num = -417275452;
						continue;
					case 6u:
					{
						int num32;
						int num33;
						if (num7 <= 0)
						{
							num32 = -1094440013;
							num33 = num32;
						}
						else
						{
							num32 = -1066600616;
							num33 = num32;
						}
						num = num32 ^ ((int)num2 * -103001116);
						continue;
					}
					case 28u:
					{
						int num26;
						int num27;
						if (text10 != null)
						{
							num26 = -1951099516;
							num27 = num26;
						}
						else
						{
							num26 = -2010128391;
							num27 = num26;
						}
						num = num26 ^ ((int)num2 * -361801829);
						continue;
					}
					case 51u:
						text12 = array[num12];
						num = -1671307542;
						continue;
					case 46u:
					{
						int num24;
						int num25;
						if (result2 < (long)(DateTime.UtcNow - new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc)).TotalMilliseconds)
						{
							num24 = -75019633;
							num25 = num24;
						}
						else
						{
							num24 = -1767037886;
							num25 = num24;
						}
						num = num24 ^ ((int)num2 * -676737265);
						continue;
					}
					case 31u:
						s = text5;
						num = (int)(num2 * 534727337) ^ -1970245448;
						continue;
					case 13u:
						text11 = _dj._yC(text);
						num = -1417172798;
						continue;
					case 15u:
					{
						int num22;
						int num23;
						if (!long.TryParse(s, out result2))
						{
							num22 = -1204519352;
							num23 = num22;
						}
						else
						{
							num22 = -1076977438;
							num23 = num22;
						}
						num = num22 ^ ((int)num2 * -1242113494);
						continue;
					}
					case 34u:
					{
						int num20;
						int num21;
						if (_PC._nC(text10, text11))
						{
							num20 = 1523562696;
							num21 = num20;
						}
						else
						{
							num20 = 1536367166;
							num21 = num20;
						}
						num = num20 ^ (int)(num2 * 213158243);
						continue;
					}
					case 54u:
						text7 = text12.Trim();
						num7 = text7.IndexOf('=');
						num = ((int)num2 * -1076847413) ^ -986908887;
						continue;
					case 22u:
					{
						int num19;
						if (text6 == "nonce")
						{
							num = -710105089;
							num19 = num;
						}
						else
						{
							num = -1897184397;
							num19 = num;
						}
						continue;
					}
					case 11u:
						P_1 = "文字计划下载失败 (" + text2 + ")";
						num = -1830852509;
						continue;
					case 20u:
						P_1 = "文字计划目标不匹配";
						num = -669383477;
						continue;
					case 44u:
					{
						int num15;
						if (num12 < array.Length)
						{
							num = -1686378831;
							num15 = num;
						}
						else
						{
							num = -2034200687;
							num15 = num;
						}
						continue;
					}
					case 55u:
					{
						int num13;
						if (text6 == "exp")
						{
							num = -661963057;
							num13 = num;
						}
						else
						{
							num = -448541758;
							num13 = num;
						}
						continue;
					}
					case 43u:
						goto end_IL_0011;
					case 29u:
						P_1 = "文字计划原生RSA校验失败";
						result = false;
						num = -707829318;
						continue;
					case 53u:
						text9 = text5;
						num = (int)(num2 * 894652572) ^ -253138252;
						continue;
					case 18u:
						P_1 = "文字计划验签失败";
						result = false;
						goto end_IL_0011;
					case 4u:
					{
						int num9;
						if (!(text9 != "direct"))
						{
							num = -1147701593;
							num9 = num;
						}
						else
						{
							num = -1884828710;
							num9 = num;
						}
						continue;
					}
					case 35u:
						result = false;
						num = (int)(num2 * 1911317752) ^ -172155988;
						continue;
					case 33u:
						goto end_IL_0011;
					case 8u:
					{
						int num5;
						int num6;
						if (!(text3 != P_0))
						{
							num5 = -618964348;
							num6 = num5;
						}
						else
						{
							num5 = -279820606;
							num6 = num5;
						}
						num = num5 ^ ((int)num2 * -1935484574);
						continue;
					}
					case 21u:
					{
						int num3;
						if (!_PC._sB(text4))
						{
							num = -1462605153;
							num3 = num;
						}
						else
						{
							num = -161798320;
							num3 = num;
						}
						continue;
					}
					case 36u:
						result = false;
						goto end_IL_0011;
					case 9u:
						text3 = null;
						num = (int)((num2 * 37398631) ^ 0x455B9E5);
						continue;
					case 19u:
						goto end_IL_0011;
					}
					goto IL_000c;
					continue;
					end_IL_0011:
					break;
				}
				break;
			}
		}
		catch (Exception ex)
		{
			P_1 = "文字计划加载失败: " + ex.Message;
			result = false;
		}
		return result;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static Dictionary<string, byte[]> _nH()
	{
		if (_GD != null)
		{
			while (true)
			{
				uint num;
				switch ((num = 871264333u) % 3)
				{
				case 2u:
					continue;
				case 1u:
					return _GD;
				}
				break;
			}
		}
		Dictionary<string, byte[]> dictionary = new Dictionary<string, byte[]>();
		try
		{
			byte[] array = _cb("locres");
			string[] manifestResourceNames = default;
			int num7 = default;
			Assembly executingAssembly = default;
			string text = default;
			int count = default;
			int num13 = default;
			int num17 = default;
			int num14 = default;
			string key = default;
			byte[] array3 = default;
			int num12 = default;
			int num15 = default;
			while (true)
			{
				IL_0054:
				int num2 = 1546677415;
				while (true)
				{
					uint num;
					switch ((num = (uint)(num2 ^ 0x3BFE3EBB)) % 13)
					{
					case 2u:
						break;
					case 8u:
					{
						int num8;
						if (manifestResourceNames[num7] == "locres.dat")
						{
							num2 = 2120560363;
							num8 = num2;
						}
						else
						{
							num2 = 1794821613;
							num8 = num2;
						}
						continue;
					}
					case 9u:
						executingAssembly = Assembly.GetExecutingAssembly();
						num2 = ((int)num * -1662381229) ^ 0x11ACCE88;
						continue;
					case 1u:
					{
						int num10;
						if (num7 >= manifestResourceNames.Length)
						{
							num2 = 557342970;
							num10 = num2;
						}
						else
						{
							num2 = 1406598075;
							num10 = num2;
						}
						continue;
					}
					case 3u:
						num2 = ((int)num * -707576495) ^ 0x79FA2F22;
						continue;
					case 10u:
						if (text != null)
						{
							num2 = 1663813860;
							continue;
						}
						goto IL_02e3;
					case 12u:
						num7++;
						num2 = 606875345;
						continue;
					case 0u:
					{
						int num9;
						if (manifestResourceNames[num7].EndsWith(".locres.dat"))
						{
							num2 = 2120560363;
							num9 = num2;
						}
						else
						{
							num2 = 188831701;
							num9 = num2;
						}
						continue;
					}
					case 5u:
						if (array == null)
						{
							num2 = ((int)num * -2028922493) ^ 0xE2F38F6;
							continue;
						}
						goto IL_02e3;
					case 4u:
						text = manifestResourceNames[num7];
						num2 = 557342970;
						continue;
					case 11u:
						num7 = 0;
						num2 = (int)(num * 1695791959) ^ -821475129;
						continue;
					case 6u:
						manifestResourceNames = executingAssembly.GetManifestResourceNames();
						text = null;
						num2 = ((int)num * -561786521) ^ 0x63CD32BA;
						continue;
					default:
						{
							Stream manifestResourceStream = executingAssembly.GetManifestResourceStream(text);
							try
							{
								MemoryStream memoryStream = new MemoryStream();
								try
								{
									byte[] array2 = new byte[65536];
									while (true)
									{
										IL_01cf:
										int num3 = 1001939950;
										while (true)
										{
											switch ((num = (uint)(num3 ^ 0x3BFE3EBB)) % 6)
											{
											case 0u:
												break;
											default:
												goto end_IL_01d4;
											case 5u:
												num3 = ((int)num * -1241249869) ^ 0x6C1B4D5E;
												continue;
											case 4u:
												memoryStream.Write(array2, 0, count);
												num3 = 1829754929;
												continue;
											case 3u:
												array = memoryStream.ToArray();
												num3 = ((int)num * -1491556729) ^ -1841108381;
												continue;
											case 2u:
											{
												int num4;
												if ((count = manifestResourceStream.Read(array2, 0, array2.Length)) <= 0)
												{
													num3 = 673598696;
													num4 = num3;
												}
												else
												{
													num3 = 45188947;
													num4 = num3;
												}
												continue;
											}
											case 1u:
												goto end_IL_01d4;
											}
											goto IL_01cf;
											continue;
											end_IL_01d4:
											break;
										}
										break;
									}
								}
								finally
								{
									if (memoryStream != null)
									{
										while (true)
										{
											IL_0267:
											int num5 = 389497919;
											while (true)
											{
												switch ((num = (uint)(num5 ^ 0x3BFE3EBB)) % 3)
												{
												case 0u:
													break;
												default:
													goto end_IL_026c;
												case 1u:
													goto IL_028a;
												case 2u:
													goto end_IL_026c;
												}
												goto IL_0267;
												IL_028a:
												((IDisposable)memoryStream).Dispose();
												num5 = ((int)num * -20600667) ^ 0x629BF968;
												continue;
												end_IL_026c:
												break;
											}
											break;
										}
									}
								}
							}
							finally
							{
								if (manifestResourceStream != null)
								{
									while (true)
									{
										IL_02a8:
										int num6 = 562259235;
										while (true)
										{
											switch ((num = (uint)(num6 ^ 0x3BFE3EBB)) % 3)
											{
											case 2u:
												break;
											default:
												goto end_IL_02ad;
											case 1u:
												goto IL_02cb;
											case 0u:
												goto end_IL_02ad;
											}
											goto IL_02a8;
											IL_02cb:
											((IDisposable)manifestResourceStream).Dispose();
											num6 = ((int)num * -1865477635) ^ 0x304830C3;
											continue;
											end_IL_02ad:
											break;
										}
										break;
									}
								}
							}
							goto IL_02e3;
						}
						IL_02e3:
						if (array == null)
						{
							goto end_IL_0059;
						}
						while (true)
						{
							IL_02e9:
							int num11 = 682018982;
							while (true)
							{
								switch ((num = (uint)(num11 ^ 0x3BFE3EBB)) % 22)
								{
								case 16u:
									break;
								default:
									goto end_IL_02ee;
								case 1u:
								{
									int num24;
									int num25;
									if (num13 + num17 > array.Length)
									{
										num24 = 821616597;
										num25 = num24;
									}
									else
									{
										num24 = 92323681;
										num25 = num24;
									}
									num11 = num24 ^ (int)(num * 1990911127);
									continue;
								}
								case 4u:
									num14 = 0;
									num11 = (int)((num * 1056717213) ^ 0x62D21DCC);
									continue;
								case 8u:
								{
									int num32;
									int num33;
									if (array[3] == 83)
									{
										num32 = 648525582;
										num33 = num32;
									}
									else
									{
										num32 = 180495636;
										num33 = num32;
									}
									num11 = num32 ^ ((int)num * -1977047033);
									continue;
								}
								case 19u:
									dictionary[key] = array3;
									num11 = (int)((num * 1676769431) ^ 0xB007315);
									continue;
								case 14u:
									num13 += num12;
									num11 = (int)(num * 226871214) ^ -651277683;
									continue;
								case 20u:
								{
									int num22;
									int num23;
									if (array[0] != 76)
									{
										num22 = -1822189704;
										num23 = num22;
									}
									else
									{
										num22 = -167614374;
										num23 = num22;
									}
									num11 = num22 ^ ((int)num * -411937949);
									continue;
								}
								case 6u:
									num17 = BitConverter.ToInt32(array, num13);
									num11 = (int)(num * 442296993) ^ -200357351;
									continue;
								case 11u:
									num15 = BitConverter.ToInt32(array, 8);
									num13 = 12;
									num11 = (int)((num * 2061077959) ^ 0x404C1BDA);
									continue;
								case 10u:
								{
									int num28;
									int num29;
									if (num13 + 6 <= array.Length)
									{
										num28 = 659891182;
										num29 = num28;
									}
									else
									{
										num28 = 188495202;
										num29 = num28;
									}
									num11 = num28 ^ ((int)num * -259373784);
									continue;
								}
								case 9u:
									array3 = new byte[num17];
									num11 = (int)(num * 1812110048) ^ -1035984112;
									continue;
								case 12u:
								{
									num13 += 4;
									int num18;
									int num19;
									if (num17 <= 0)
									{
										num18 = -1386707838;
										num19 = num18;
									}
									else
									{
										num18 = -1142591238;
										num19 = num18;
									}
									num11 = num18 ^ (int)(num * 25022868);
									continue;
								}
								case 5u:
									Buffer.BlockCopy(array, num13, array3, 0, num17);
									num11 = ((int)num * -830959995) ^ 0x48FAE04A;
									continue;
								case 13u:
									num14++;
									num11 = (int)((num * 1463931633) ^ 0x3A79F41C);
									continue;
								case 17u:
									num11 = (int)((num * 615891873) ^ 0x7A5B1CEC);
									continue;
								case 7u:
								{
									int num30;
									int num31;
									if (array[1] != 67)
									{
										num30 = -2021155662;
										num31 = num30;
									}
									else
									{
										num30 = -1478900365;
										num31 = num30;
									}
									num11 = num30 ^ ((int)num * -34990320);
									continue;
								}
								case 0u:
									num13 += num17;
									num11 = (int)(num * 598882491) ^ -247414958;
									continue;
								case 18u:
								{
									int num26;
									int num27;
									if (array[2] != 82)
									{
										num26 = 304496002;
										num27 = num26;
									}
									else
									{
										num26 = 1942560641;
										num27 = num26;
									}
									num11 = num26 ^ ((int)num * -454985200);
									continue;
								}
								case 15u:
								{
									int num20;
									int num21;
									if (array.Length > 12)
									{
										num20 = 1240360788;
										num21 = num20;
									}
									else
									{
										num20 = 308432211;
										num21 = num20;
									}
									num11 = num20 ^ (int)(num * 975171525);
									continue;
								}
								case 2u:
								{
									int num16;
									if (num14 < num15)
									{
										num11 = 1704064199;
										num16 = num11;
									}
									else
									{
										num11 = 1121925634;
										num16 = num11;
									}
									continue;
								}
								case 3u:
									num12 = BitConverter.ToUInt16(array, num13);
									num13 += 2;
									key = Encoding.UTF8.GetString(array, num13, num12);
									num11 = 1557352429;
									continue;
								case 21u:
									goto end_IL_02ee;
								}
								goto IL_02e9;
								continue;
								end_IL_02ee:
								break;
							}
							break;
						}
						goto end_IL_0059;
					}
					goto IL_0054;
					continue;
					end_IL_0059:
					break;
				}
				break;
			}
		}
		catch
		{
		}
		if (dictionary.Count > 0)
		{
			while (true)
			{
				int num34 = 1449310129;
				while (true)
				{
					uint num;
					switch ((num = (uint)(num34 ^ 0x3BFE3EBB)) % 3)
					{
					case 0u:
						break;
					case 1u:
						_GD = dictionary;
						num34 = (int)(num * 1628742207) ^ -2098266779;
						continue;
					default:
						goto end_IL_05e4;
					}
					break;
				}
				continue;
				end_IL_05e4:
				break;
			}
		}
		return dictionary;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static string _5l()
	{
		string text = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "ACLOS-VoiceReplacer", "text");
		try
		{
			Directory.CreateDirectory(text);
		}
		catch
		{
		}
		return text;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static string _rA(string P_0)
	{
		return Path.Combine(_5l(), P_0 + ".locres");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static string _WD(byte[] P_0)
	{
		string result = default;
		try
		{
			SHA256 sHA = SHA256.Create();
			try
			{
				byte[] array = sHA.ComputeHash(P_0);
				StringBuilder stringBuilder = default;
				int num3 = default;
				while (true)
				{
					IL_000e:
					int num = 1463325035;
					while (true)
					{
						uint num2;
						switch ((num2 = (uint)(num ^ 0x14864462)) % 8)
						{
						case 5u:
							break;
						default:
							goto end_IL_0013;
						case 1u:
							stringBuilder = new StringBuilder();
							num3 = 0;
							num = ((int)num2 * -1389548974) ^ -998015776;
							continue;
						case 4u:
						{
							int num4;
							if (num3 >= array.Length)
							{
								num = 626779881;
								num4 = num;
							}
							else
							{
								num = 1480093836;
								num4 = num;
							}
							continue;
						}
						case 6u:
							stringBuilder.Append(array[num3].ToString("x2"));
							num = 136694216;
							continue;
						case 3u:
							result = stringBuilder.ToString();
							num = ((int)num2 * -231010540) ^ -282102111;
							continue;
						case 0u:
							num = (int)(num2 * 1116302301) ^ -909499058;
							continue;
						case 2u:
							num3++;
							num = ((int)num2 * -1566760429) ^ 0x614A3A30;
							continue;
						case 7u:
							goto end_IL_0013;
						}
						goto IL_000e;
						continue;
						end_IL_0013:
						break;
					}
					break;
				}
			}
			finally
			{
				if (sHA != null)
				{
					while (true)
					{
						IL_00e6:
						int num5 = 122594553;
						while (true)
						{
							uint num2;
							switch ((num2 = (uint)(num5 ^ 0x14864462)) % 3)
							{
							case 2u:
								break;
							default:
								goto end_IL_00eb;
							case 1u:
								goto IL_0109;
							case 0u:
								goto end_IL_00eb;
							}
							goto IL_00e6;
							IL_0109:
							((IDisposable)sHA).Dispose();
							num5 = ((int)num2 * -764262950) ^ 0x2B85C0C8;
							continue;
							end_IL_00eb:
							break;
						}
						break;
					}
				}
			}
		}
		catch
		{
			while (true)
			{
				IL_0121:
				int num6 = 1038288823;
				while (true)
				{
					uint num2;
					switch ((num2 = (uint)(num6 ^ 0x14864462)) % 3)
					{
					case 0u:
						break;
					default:
						goto end_IL_0126;
					case 2u:
						goto IL_0144;
					case 1u:
						goto end_IL_0126;
					}
					goto IL_0121;
					IL_0144:
					result = "";
					num6 = (int)((num2 * 838021200) ^ 0x51676EAA);
					continue;
					end_IL_0126:
					break;
				}
				break;
			}
		}
		return result;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static bool _7I(out string P_0, out string P_1, out Dictionary<string, string[]> P_2, out string P_3)
	{
		P_0 = null;
		P_1 = null;
		string text4 = default;
		string[] array2 = default;
		string text3 = default;
		int num9 = default;
		string text = default;
		string[] array = default;
		string text2 = default;
		while (true)
		{
			int num = -265815583;
			while (true)
			{
				uint num2;
				switch ((num2 = (uint)(num ^ -962684808)) % 30)
				{
				case 3u:
					break;
				case 25u:
					P_3 = "文字表清单下载失败 (" + text4 + ")";
					num = -1986494112;
					continue;
				case 29u:
					array2 = text3.Split('|');
					num = -1897218247;
					continue;
				case 23u:
					num9++;
					num = -2003320129;
					continue;
				case 12u:
					P_1 = text3.Substring(5);
					num = ((int)num2 * -717886854) ^ 0x2FFEB0A9;
					continue;
				case 16u:
					num = (int)((num2 * 1121430070) ^ 0x1250331F);
					continue;
				case 18u:
					P_0 = text3.Substring(4);
					num = ((int)num2 * -1957212520) ^ -324290771;
					continue;
				case 11u:
					text = _dj._GK(out text4);
					num = ((int)num2 * -1455039955) ^ 0x167055F0;
					continue;
				case 7u:
				{
					int num5;
					int num6;
					if (array2.Length != 4)
					{
						num5 = 1316026567;
						num6 = num5;
					}
					else
					{
						num5 = 820005840;
						num6 = num5;
					}
					num = num5 ^ ((int)num2 * -567284166);
					continue;
				}
				case 8u:
					num9 = 0;
					num = (int)(num2 * 1219274510) ^ -1814110816;
					continue;
				case 9u:
					P_2 = null;
					num = (int)(num2 * 956405287) ^ -1706761275;
					continue;
				case 19u:
					text3 = array[num9].Trim();
					num = -1850777166;
					continue;
				case 13u:
					P_3 = "文字表清单验签失败";
					return false;
				case 21u:
					P_3 = "文字表清单不完整";
					return false;
				case 5u:
				{
					int num15;
					int num16;
					if (P_2.Count != 0)
					{
						num15 = 204273998;
						num16 = num15;
					}
					else
					{
						num15 = 1106476399;
						num16 = num15;
					}
					num = num15 ^ ((int)num2 * -141468004);
					continue;
				}
				case 15u:
				{
					int num13;
					if (text3.StartsWith("ver="))
					{
						num = -1089744618;
						num13 = num;
					}
					else
					{
						num = -620815578;
						num13 = num;
					}
					continue;
				}
				case 1u:
				{
					int num10;
					if (num9 >= array.Length)
					{
						num = -1714589456;
						num10 = num;
					}
					else
					{
						num = -2014911255;
						num10 = num;
					}
					continue;
				}
				case 10u:
					array = text2.Split('\n');
					num = (int)((num2 * 1815522528) ^ 0x1623FE74);
					continue;
				case 6u:
				{
					int num20;
					int num21;
					if (!string.IsNullOrEmpty(P_0))
					{
						num20 = 679031400;
						num21 = num20;
					}
					else
					{
						num20 = 1697013107;
						num21 = num20;
					}
					num = num20 ^ ((int)num2 * -1323166620);
					continue;
				}
				case 4u:
					P_3 = null;
					num = (int)((num2 * 1630566136) ^ 0xC9D85D9);
					continue;
				case 22u:
				{
					int num18;
					int num19;
					if (string.IsNullOrEmpty(P_1))
					{
						num18 = -1032692045;
						num19 = num18;
					}
					else
					{
						num18 = -818944895;
						num19 = num18;
					}
					num = num18 ^ (int)(num2 * 1555992666);
					continue;
				}
				case 20u:
				{
					int num17;
					if (text3.StartsWith("base="))
					{
						num = -1532189238;
						num17 = num;
					}
					else
					{
						num = -423113927;
						num17 = num;
					}
					continue;
				}
				case 27u:
				{
					text2 = _dj._1A(text);
					int num14;
					if (text2 != null)
					{
						num = -712593456;
						num14 = num;
					}
					else
					{
						num = -554066653;
						num14 = num;
					}
					continue;
				}
				case 2u:
				{
					int num11;
					int num12;
					if (text3.Length == 0)
					{
						num11 = 1693992359;
						num12 = num11;
					}
					else
					{
						num11 = 343887575;
						num12 = num11;
					}
					num = num11 ^ (int)(num2 * 1571743337);
					continue;
				}
				case 14u:
					return false;
				case 26u:
					P_2 = new Dictionary<string, string[]>(StringComparer.OrdinalIgnoreCase);
					num = -124666384;
					continue;
				case 28u:
					P_2[array2[0]] = array2;
					num = ((int)num2 * -214251272) ^ 0xAC7DD9D;
					continue;
				case 24u:
				{
					int num7;
					int num8;
					if (array2[0].Length <= 0)
					{
						num7 = 2112970453;
						num8 = num7;
					}
					else
					{
						num7 = 749930836;
						num8 = num7;
					}
					num = num7 ^ (int)(num2 * 1639140020);
					continue;
				}
				case 17u:
				{
					int num3;
					int num4;
					if (text != null)
					{
						num3 = -1568841196;
						num4 = num3;
					}
					else
					{
						num3 = -152101676;
						num4 = num3;
					}
					num = num3 ^ (int)(num2 * 1549267191);
					continue;
				}
				default:
					return true;
				}
				break;
			}
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static byte[] _dl(string P_0, out string P_1)
	{
		P_1 = null;
		string text = default;
		string[] value = default;
		string text4 = default;
		byte[] array2 = default;
		string b = default;
		long result = default;
		while (true)
		{
			int num = -814212972;
			while (true)
			{
				byte[] array;
				Dictionary<string, string[]> dictionary;
				int num4;
				int num5;
				uint num2;
				switch ((num2 = (uint)(num ^ -1921625443)) % 3)
				{
				case 0u:
					break;
				case 1u:
					goto IL_0026;
				default:
					{
						array = null;
						try
						{
							if (File.Exists(text))
							{
								while (true)
								{
									IL_0047:
									int num3 = -378424528;
									while (true)
									{
										switch ((num2 = (uint)(num3 ^ -1921625443)) % 3)
										{
										case 0u:
											break;
										default:
											goto end_IL_004c;
										case 1u:
											goto IL_006a;
										case 2u:
											goto end_IL_004c;
										}
										goto IL_0047;
										IL_006a:
										array = File.ReadAllBytes(text);
										num3 = (int)(num2 * 897037893) ^ -1034262484;
										continue;
										end_IL_004c:
										break;
									}
									break;
								}
							}
						}
						catch
						{
						}
						if (!_7I(out var _, out var _, out dictionary, out P_1))
						{
							goto IL_0097;
						}
						goto IL_01e2;
					}
					IL_0097:
					num4 = -705375004;
					goto IL_009c;
					IL_01e2:
					if (dictionary.TryGetValue(P_0, out value))
					{
						num4 = -1454830930;
						num5 = num4;
					}
					else
					{
						num4 = -1014255939;
						num5 = num4;
					}
					goto IL_009c;
					IL_009c:
					while (true)
					{
						switch ((num2 = (uint)(num4 ^ -1921625443)) % 16)
						{
						case 7u:
							break;
						case 5u:
							P_1 = "文字表下载失败 (" + text4 + ")";
							return null;
						case 12u:
						{
							int num8;
							int num9;
							if (array2 != null)
							{
								num8 = 1430961239;
								num9 = num8;
							}
							else
							{
								num8 = 1850575888;
								num9 = num8;
							}
							num4 = num8 ^ (int)(num2 * 1029991326);
							continue;
						}
						case 0u:
							P_1 = "服务器没有 " + P_0 + " 的文字表";
							return array;
						case 1u:
							return array;
						case 14u:
							array2 = _dj._AJ(P_0, out text4);
							num4 = -1762447215;
							continue;
						case 15u:
						{
							int num10;
							int num11;
							if (string.Equals(_WD(array), b, StringComparison.OrdinalIgnoreCase))
							{
								num10 = 492117174;
								num11 = num10;
							}
							else
							{
								num10 = 265984089;
								num11 = num10;
							}
							num4 = num10 ^ ((int)num2 * -809506986);
							continue;
						}
						case 3u:
							result = 0L;
							long.TryParse(value[2], out result);
							num4 = -941000599;
							continue;
						case 4u:
							b = value[1];
							num4 = (int)((num2 * 1002429421) ^ 0x54B6EE32);
							continue;
						case 10u:
							goto IL_01e2;
						case 9u:
							P_1 = "文字表需要有效卡密联网验证 (" + P_1 + ")";
							return null;
						case 13u:
						{
							int num12;
							int num13;
							if (array.Length != result)
							{
								num12 = -571819847;
								num13 = num12;
							}
							else
							{
								num12 = -164162440;
								num13 = num12;
							}
							num4 = num12 ^ (int)(num2 * 284057778);
							continue;
						}
						case 11u:
						{
							int num6;
							int num7;
							if (array != null)
							{
								num6 = 1768060637;
								num7 = num6;
							}
							else
							{
								num6 = 2004952686;
								num7 = num6;
							}
							num4 = num6 ^ ((int)num2 * -1631998569);
							continue;
						}
						case 2u:
							goto IL_026c;
						case 6u:
							goto IL_0289;
						default:
							P_1 = "文字表校验失败 (大小/哈希不对)";
							return null;
						}
						break;
						IL_0289:
						if (!string.Equals(_WD(array2), b, StringComparison.OrdinalIgnoreCase))
						{
							num4 = (int)((num2 * 1983565647) ^ 0x856986F);
							continue;
						}
						try
						{
							string text5 = text + ".tmp";
							File.WriteAllBytes(text5, array2);
							try
							{
								if (File.Exists(text))
								{
									while (true)
									{
										IL_02da:
										int num14 = -1114584199;
										while (true)
										{
											switch ((num2 = (uint)(num14 ^ -1921625443)) % 3)
											{
											case 0u:
												break;
											default:
												goto end_IL_02df;
											case 2u:
												goto IL_02fd;
											case 1u:
												goto end_IL_02df;
											}
											goto IL_02da;
											IL_02fd:
											File.SetAttributes(text, FileAttributes.Normal);
											num14 = (int)(num2 * 1492377741) ^ -1793912062;
											continue;
											end_IL_02df:
											break;
										}
										break;
									}
								}
							}
							catch
							{
							}
							if (File.Exists(text))
							{
								while (true)
								{
									int num15 = -624654010;
									while (true)
									{
										switch ((num2 = (uint)(num15 ^ -1921625443)) % 3)
										{
										case 2u:
											break;
										case 1u:
											File.Delete(text);
											num15 = (int)(num2 * 1859539249) ^ -513073930;
											continue;
										default:
											goto end_IL_0325;
										}
										break;
									}
									continue;
									end_IL_0325:
									break;
								}
							}
							File.Move(text5, text);
						}
						catch
						{
						}
						return array2;
						IL_026c:
						int num16;
						if (array2.Length != result)
						{
							num4 = -305029675;
							num16 = num4;
						}
						else
						{
							num4 = -1943432517;
							num16 = num4;
						}
					}
					goto IL_0097;
				}
				break;
				IL_0026:
				text = _rA(P_0);
				num = (int)(num2 * 1325391725) ^ -1652795051;
			}
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static string _uH()
	{
		int count = _nH().Count;
		if (count == 0)
		{
			while (true)
			{
				int num = 167834415;
				while (true)
				{
					uint num2;
					switch ((num2 = (uint)(num ^ 0x7815EEE0)) % 5)
					{
					case 3u:
						break;
					case 1u:
					{
						int num3;
						int num4;
						if (!_dj._Lk)
						{
							num3 = -1103885072;
							num4 = num3;
						}
						else
						{
							num3 = -1661161545;
							num4 = num3;
						}
						num = num3 ^ (int)(num2 * 189202983);
						continue;
					}
					case 2u:
						return "没有 (未激活 —— 要输卡密才能用)";
					case 0u:
						return "没有 (核心资源 core.dat 缺失或被改动)";
					default:
						goto end_IL_000e;
					}
					break;
				}
				continue;
				end_IL_000e:
				break;
			}
		}
		return count + " 份 (V85: 本地只留简体中文兜底; 其余语言服务器下发)";
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static string _fI()
	{
		string result = default;
		try
		{
			string path = _UF();
			string[] array = default;
			int num3 = default;
			while (true)
			{
				IL_0006:
				int num = 905978355;
				while (true)
				{
					uint num2;
					switch ((num2 = (uint)(num ^ 0x6DF7B825)) % 12)
					{
					case 10u:
						break;
					default:
						goto end_IL_000b;
					case 9u:
					{
						int num7;
						if (array[num3].StartsWith("culture="))
						{
							num = 166682451;
							num7 = num;
						}
						else
						{
							num = 657434796;
							num7 = num;
						}
						continue;
					}
					case 4u:
						num3 = 0;
						num = (int)((num2 * 1176445276) ^ 0x3B8A7A8E);
						continue;
					case 11u:
						num = (int)(num2 * 531105835) ^ -907356076;
						continue;
					case 7u:
						array = File.ReadAllLines(path);
						num = 477402025;
						continue;
					case 5u:
						num3++;
						num = 503253629;
						continue;
					case 2u:
						result = array[num3].Substring(8).Trim();
						num = (int)(num2 * 710201437) ^ -2121103353;
						continue;
					case 6u:
					{
						int num5;
						int num6;
						if (File.Exists(path))
						{
							num5 = 1091925826;
							num6 = num5;
						}
						else
						{
							num5 = 1592406240;
							num6 = num5;
						}
						num = num5 ^ (int)(num2 * 2081949466);
						continue;
					}
					case 8u:
					{
						int num4;
						if (num3 < array.Length)
						{
							num = 38359868;
							num4 = num;
						}
						else
						{
							num = 1081536366;
							num4 = num;
						}
						continue;
					}
					case 1u:
						result = null;
						goto IL_014c;
					case 3u:
						goto end_IL_000b;
					case 0u:
						goto IL_014c;
					}
					goto IL_0006;
					continue;
					end_IL_000b:
					break;
				}
				break;
			}
		}
		catch
		{
		}
		return null;
		IL_014c:
		return result;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static string _FD()
	{
		string text = _fI();
		string text4 = default;
		string text3 = default;
		bool flag = default;
		while (true)
		{
			int num = 717798498;
			while (true)
			{
				int num6;
				int num3;
				int num5;
				uint num2;
				switch ((num2 = (uint)(num ^ 0x159EB1EB)) % 4)
				{
				case 3u:
					break;
				case 1u:
					text4 = _Dj();
					if (text4 != null)
					{
						num = (int)(num2 * 105347672) ^ -1567726739;
						continue;
					}
					num6 = 0;
					goto IL_004f;
				case 2u:
					num6 = (File.Exists(text4) ? 1 : 0);
					goto IL_004f;
				default:
					{
						num3 = 0;
						try
						{
							string text2 = _vC();
							if (text2 != null)
							{
								while (true)
								{
									IL_0064:
									int num4 = 136860830;
									while (true)
									{
										switch ((num2 = (uint)(num4 ^ 0x159EB1EB)) % 3)
										{
										case 0u:
											break;
										default:
											goto end_IL_0069;
										case 2u:
											goto IL_0087;
										case 1u:
											goto end_IL_0069;
										}
										goto IL_0064;
										IL_0087:
										num3 = Directory.GetFiles(text2, "*Text-WindowsClient*").Length;
										num4 = 361653614;
										continue;
										end_IL_0069:
										break;
									}
									break;
								}
							}
						}
						catch
						{
						}
						if (text == null)
						{
							goto IL_00a8;
						}
						goto IL_00f0;
					}
					IL_00a8:
					num5 = 519241585;
					goto IL_00ad;
					IL_00f0:
					text3 = "已切成 " + ((text == null) ? "?" : text) + " 的文字";
					num5 = 34732635;
					goto IL_00ad;
					IL_004f:
					flag = (byte)num6 != 0;
					num = 1971602715;
					continue;
					IL_00ad:
					while (true)
					{
						switch ((num2 = (uint)(num5 ^ 0x159EB1EB)) % 5)
						{
						case 4u:
							break;
						case 1u:
						{
							int num8;
							int num9;
							if (!flag)
							{
								num8 = -1001905105;
								num9 = num8;
							}
							else
							{
								num8 = -1281302220;
								num9 = num8;
							}
							num5 = num8 ^ (int)(num2 * 1709726786);
							continue;
						}
						case 3u:
							goto IL_00f0;
						case 0u:
							return "官方中文 (原版)";
						default:
							if (flag)
							{
								try
								{
									object obj2 = text3;
									object[] array = new object[4];
									while (true)
									{
										IL_0141:
										int num7 = 694377064;
										while (true)
										{
											switch ((num2 = (uint)(num7 ^ 0x159EB1EB)) % 5)
											{
											case 3u:
												break;
											default:
												goto end_IL_0146;
											case 2u:
												text3 = string.Concat(array);
												num7 = (int)((num2 * 187303607) ^ 0x6E9A4E47);
												continue;
											case 0u:
												array[3] = " KB)";
												num7 = 268534570;
												continue;
											case 4u:
												array[0] = obj2;
												array[1] = " (散表 Game ";
												array[2] = new FileInfo(text4).Length / 1024;
												num7 = 2071544557;
												continue;
											case 1u:
												goto end_IL_0146;
											}
											goto IL_0141;
											continue;
											end_IL_0146:
											break;
										}
										break;
									}
								}
								catch
								{
								}
							}
							else
							{
								text3 += " (散表不见了)";
							}
							return text3 + ((num3 == 0) ? ", Text 包已挪走" : (", 但 Paks 里还有 " + num3 + " 个 Text 包"));
						}
						break;
					}
					goto IL_00a8;
				}
				break;
			}
		}
	}

	public static bool _dH()
	{
		try
		{
			return _fI() != null;
		}
		catch
		{
			return false;
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static bool _7B()
	{
		bool result = default;
		try
		{
			Process[] processesByName = Process.GetProcessesByName("VALORANT-Win64-Shipping");
			while (true)
			{
				IL_000e:
				int num = 1294892559;
				while (true)
				{
					uint num2;
					int num3;
					switch ((num2 = (uint)(num ^ 0x2E11C604)) % 4)
					{
					case 0u:
						break;
					default:
						goto end_IL_0013;
					case 3u:
						if (processesByName != null)
						{
							num = (int)((num2 * 1509313373) ^ 0x19B99115);
							continue;
						}
						num3 = 0;
						goto IL_004f;
					case 2u:
						num3 = ((processesByName.Length > 0) ? 1 : 0);
						goto IL_004f;
					case 1u:
						goto end_IL_0013;
						IL_004f:
						result = (byte)num3 != 0;
						num = 673338909;
						continue;
					}
					goto IL_000e;
					continue;
					end_IL_0013:
					break;
				}
				break;
			}
		}
		catch
		{
			result = false;
		}
		return result;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static string _4k(string P_0)
	{
		return _Qk("官方文字包");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static void _iF(string P_0)
	{
		try
		{
			string path = Path.Combine(P_0, ".textorig");
			string text2 = default;
			string[] files = default;
			while (true)
			{
				int num = -1173871736;
				while (true)
				{
					uint num2;
					switch ((num2 = (uint)(num ^ -974671564)) % 6)
					{
					case 3u:
						break;
					case 4u:
					{
						int num5;
						int num6;
						if (Directory.Exists(path))
						{
							num5 = -1248425848;
							num6 = num5;
						}
						else
						{
							num5 = -504290353;
							num6 = num5;
						}
						num = num5 ^ ((int)num2 * -214511139);
						continue;
					}
					case 5u:
						return;
					case 0u:
						text2 = _4k(P_0);
						Directory.CreateDirectory(text2);
						num = -749451769;
						continue;
					case 1u:
						files = Directory.GetFiles(path);
						num = (int)(num2 * 810179047) ^ -1005595399;
						continue;
					default:
					{
						for (int i = 0; i < files.Length; i++)
						{
							try
							{
								string text = Path.Combine(text2, Path.GetFileName(files[i]));
								if (!File.Exists(text))
								{
									goto IL_00c1;
								}
								goto IL_0103;
								IL_00c1:
								int num3 = -616803287;
								goto IL_00c6;
								IL_00c6:
								while (true)
								{
									switch ((num2 = (uint)(num3 ^ -974671564)) % 4)
									{
									case 3u:
										break;
									default:
										goto end_IL_00a8;
									case 1u:
										File.Copy(files[i], text, overwrite: true);
										num3 = (int)((num2 * 258578363) ^ 0x712125A3);
										continue;
									case 0u:
										goto IL_0103;
									case 2u:
										goto end_IL_00a8;
									}
									break;
								}
								goto IL_00c1;
								IL_0103:
								_KD(files[i], false);
								File.Delete(files[i]);
								num3 = -606700030;
								goto IL_00c6;
								end_IL_00a8:;
							}
							catch
							{
							}
						}
						try
						{
							if (Directory.GetFiles(path).Length != 0)
							{
								return;
							}
							while (true)
							{
								int num4 = -127736325;
								while (true)
								{
									switch ((num2 = (uint)(num4 ^ -974671564)) % 3)
									{
									case 0u:
										break;
									default:
										return;
									case 2u:
										goto IL_015b;
									case 1u:
										return;
									}
									break;
									IL_015b:
									Directory.Delete(path);
									num4 = (int)((num2 * 212750235) ^ 0x15D0D960);
								}
							}
						}
						catch
						{
							return;
						}
					}
					}
					break;
				}
			}
		}
		catch
		{
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static int _wC(string P_0)
	{
		int num = 0;
		try
		{
			_iF(P_0);
			_ij();
			string text2 = default;
			string[] files = default;
			string text = default;
			while (true)
			{
				IL_000d:
				int num2 = 876141842;
				while (true)
				{
					uint num3;
					switch ((num3 = (uint)(num2 ^ 0x443EEAD1)) % 4)
					{
					case 0u:
						break;
					case 3u:
						text2 = _4k(P_0);
						num2 = ((int)num3 * -2089421222) ^ -917443043;
						continue;
					case 2u:
						Directory.CreateDirectory(text2);
						files = Directory.GetFiles(P_0, "*Text-WindowsClient*");
						num2 = 1829011572;
						continue;
					default:
					{
						int num4 = 0;
						while (true)
						{
							if (num4 < files.Length)
							{
								try
								{
									_KD(files[num4], false);
									while (true)
									{
										IL_0079:
										int num5 = 506980960;
										while (true)
										{
											switch ((num3 = (uint)(num5 ^ 0x443EEAD1)) % 6)
											{
											case 2u:
												break;
											case 5u:
												File.Copy(files[num4], text, overwrite: true);
												num5 = (int)(num3 * 1176486406) ^ -859248545;
												continue;
											case 0u:
											{
												int num6;
												int num7;
												if (!File.Exists(text))
												{
													num6 = -153158160;
													num7 = num6;
												}
												else
												{
													num6 = -1916743311;
													num7 = num6;
												}
												num5 = num6 ^ ((int)num3 * -1635802367);
												continue;
											}
											case 4u:
												File.Delete(files[num4]);
												num5 = 495296832;
												continue;
											case 3u:
												text = Path.Combine(text2, Path.GetFileName(files[num4]));
												num5 = ((int)num3 * -445347170) ^ 0x31182F57;
												continue;
											default:
												num++;
												goto end_IL_007e;
											}
											goto IL_0079;
											continue;
											end_IL_007e:
											break;
										}
										break;
									}
								}
								catch
								{
								}
								num4++;
								goto IL_0125;
							}
							int num8 = 1256713803;
							goto IL_012a;
							IL_012a:
							switch ((num3 = (uint)(num8 ^ 0x443EEAD1)) % 3)
							{
							case 0u:
								break;
							default:
								goto end_IL_0148;
							case 1u:
								continue;
							case 2u:
								goto end_IL_0148;
							}
							goto IL_0125;
							IL_0125:
							num8 = 1567537285;
							goto IL_012a;
							continue;
							end_IL_0148:
							break;
						}
						goto end_IL_0012;
					}
					}
					goto IL_000d;
					continue;
					end_IL_0012:
					break;
				}
				break;
			}
		}
		catch
		{
		}
		return num;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static bool _2i(string P_0, byte[] P_1, out string P_2)
	{
		P_2 = null;
		object[] array6 = default;
		string directoryName = default;
		int num3 = default;
		bool flag = default;
		bool result = default;
		string text = default;
		ProcessStartInfo processStartInfo = default;
		string[] array5 = default;
		ProcessStartInfo processStartInfo2 = default;
		string arguments2 = default;
		string text4 = default;
		string text6 = default;
		while (true)
		{
			int num = 723634203;
			while (true)
			{
				uint num2;
				switch ((num2 = (uint)(num ^ 0x2EEBF9A7)) % 10)
				{
				case 0u:
					break;
				case 9u:
					array6[0] = "WriteLoose path=";
					num = 517067897;
					continue;
				case 7u:
					array6[3] = directoryName;
					num = ((int)num2 * -183177020) ^ 0x5FAD398;
					continue;
				case 5u:
					num3 = 0;
					num = (int)((num2 * 188191007) ^ 0x85FAFBC);
					continue;
				case 3u:
					_dj._pi(string.Concat(array6));
					num = ((int)num2 * -62921198) ^ -905124612;
					continue;
				case 2u:
					directoryName = Path.GetDirectoryName(P_0);
					array6 = new object[6];
					num = ((int)num2 * -24189310) ^ -1234976780;
					continue;
				case 4u:
					flag = false;
					num = (int)((num2 * 914360198) ^ 0x3C7A019);
					continue;
				case 1u:
					array6[4] = " exists=";
					array6[5] = Directory.Exists(directoryName);
					num = 1227822896;
					continue;
				case 8u:
					array6[1] = P_0;
					array6[2] = " dir=";
					num = 2120585892;
					continue;
				default:
					while (true)
					{
						if (num3 < 3)
						{
							try
							{
								try
								{
									Directory.CreateDirectory(directoryName);
								}
								catch (Exception ex)
								{
									if (ex is UnauthorizedAccessException)
									{
										goto IL_012d;
									}
									goto IL_0166;
									IL_012d:
									int num4 = 306516548;
									goto IL_0132;
									IL_0132:
									while (true)
									{
										switch ((num2 = (uint)(num4 ^ 0x2EEBF9A7)) % 4)
										{
										case 0u:
											break;
										default:
											goto end_IL_0124;
										case 3u:
											flag = true;
											num4 = ((int)num2 * -422502672) ^ -659226578;
											continue;
										case 1u:
											goto IL_0166;
										case 2u:
											goto end_IL_0124;
										}
										break;
									}
									goto IL_012d;
									IL_0166:
									_dj._pi("mkdir ex=" + ex.GetType().Name + " " + ex.Message);
									num4 = 1613988833;
									goto IL_0132;
									end_IL_0124:;
								}
								try
								{
									_KD(P_0, false);
								}
								catch
								{
								}
								File.WriteAllBytes(P_0, P_1);
								_dj._pi("write ok " + P_0);
								while (true)
								{
									IL_01c1:
									int num5 = 1276069700;
									while (true)
									{
										switch ((num2 = (uint)(num5 ^ 0x2EEBF9A7)) % 3)
										{
										case 0u:
											break;
										default:
											goto end_IL_01c6;
										case 2u:
											goto IL_01e4;
										case 1u:
											goto end_IL_01c6;
										}
										goto IL_01c1;
										IL_01e4:
										result = true;
										num5 = ((int)num2 * -1143092680) ^ -238628371;
										continue;
										end_IL_01c6:
										break;
									}
									break;
								}
							}
							catch (Exception ex2)
							{
								P_2 = ex2.Message;
								object[] array = new object[6] { "write ex=", null, null, null, null, null };
								while (true)
								{
									IL_021b:
									int num6 = 469572839;
									while (true)
									{
										switch ((num2 = (uint)(num6 ^ 0x2EEBF9A7)) % 6)
										{
										case 5u:
											break;
										case 4u:
											array[4] = " dirExists=";
											num6 = 1484783270;
											continue;
										case 3u:
											array[3] = ex2.Message;
											num6 = (int)(num2 * 713854483) ^ -731798046;
											continue;
										case 2u:
											array[1] = ex2.GetType().Name;
											array[2] = " ";
											num6 = 1666393054;
											continue;
										case 1u:
											array[5] = Directory.Exists(directoryName);
											_dj._pi(string.Concat(array));
											num6 = ((int)num2 * -120249076) ^ -121609307;
											continue;
										default:
											if (num3 < 2)
											{
												try
												{
													Thread.Sleep(700);
												}
												catch
												{
												}
											}
											goto end_IL_0220;
										}
										goto IL_021b;
										continue;
										end_IL_0220:
										break;
									}
									break;
								}
								goto IL_02e4;
							}
							break;
						}
						try
						{
							if (!string.IsNullOrEmpty(directoryName))
							{
								while (true)
								{
									IL_02fa:
									int num7 = 1609218320;
									while (true)
									{
										switch ((num2 = (uint)(num7 ^ 0x2EEBF9A7)) % 3)
										{
										case 0u:
											break;
										case 1u:
											goto IL_031d;
										default:
											File.WriteAllBytes(text, P_1);
											try
											{
												string[] array2 = new string[7];
												while (true)
												{
													IL_036b:
													int num8 = 352068018;
													while (true)
													{
														switch ((num2 = (uint)(num8 ^ 0x2EEBF9A7)) % 10)
														{
														case 2u:
															break;
														case 1u:
															processStartInfo.CreateNoWindow = true;
															num8 = ((int)num2 * -1555553493) ^ -2000845611;
															continue;
														case 8u:
														{
															string arguments = string.Concat(array2);
															processStartInfo = new ProcessStartInfo("cmd.exe", arguments);
															processStartInfo.UseShellExecute = false;
															num8 = 282843950;
															continue;
														}
														case 3u:
															array2[0] = "/c mkdir \"";
															num8 = 1640863171;
															continue;
														case 0u:
															array2[1] = directoryName;
															array2[2] = "\" 2>nul & copy /Y \"";
															num8 = 2095013904;
															continue;
														case 5u:
															array2[3] = text;
															array2[4] = "\" \"";
															num8 = 687959275;
															continue;
														case 6u:
															array2[5] = P_0;
															num8 = ((int)num2 * -1048945187) ^ 0x2B1B9E43;
															continue;
														case 7u:
															processStartInfo.WindowStyle = ProcessWindowStyle.Hidden;
															num8 = ((int)num2 * -1603606857) ^ 0x2CEB52F9;
															continue;
														case 4u:
															array2[6] = "\" >nul";
															num8 = 1535055839;
															continue;
														default:
														{
															Process process = Process.Start(processStartInfo);
															try
															{
																process.WaitForExit(15000);
															}
															finally
															{
																if (process != null)
																{
																	while (true)
																	{
																		IL_04a4:
																		int num9 = 1079091420;
																		while (true)
																		{
																			switch ((num2 = (uint)(num9 ^ 0x2EEBF9A7)) % 3)
																			{
																			case 0u:
																				break;
																			default:
																				goto end_IL_04a9;
																			case 1u:
																				goto IL_04c7;
																			case 2u:
																				goto end_IL_04a9;
																			}
																			goto IL_04a4;
																			IL_04c7:
																			((IDisposable)process).Dispose();
																			num9 = (int)((num2 * 711626489) ^ 0x78DDCD6F);
																			continue;
																			end_IL_04a9:
																			break;
																		}
																		break;
																	}
																}
															}
															object[] array3 = new object[4];
															while (true)
															{
																IL_04e7:
																int num10 = 1959308090;
																while (true)
																{
																	switch ((num2 = (uint)(num10 ^ 0x2EEBF9A7)) % 4)
																	{
																	case 0u:
																		break;
																	case 1u:
																		array3[0] = "external cmd wrote=";
																		num10 = 199984168;
																		continue;
																	case 3u:
																		array3[1] = File.Exists(P_0);
																		num10 = ((int)num2 * -1922979072) ^ -719024931;
																		continue;
																	default:
																		array3[2] = " size=";
																		array3[3] = (File.Exists(P_0) ? new FileInfo(P_0).Length : 0);
																		_dj._pi(string.Concat(array3));
																		goto end_IL_04ec;
																	}
																	goto IL_04e7;
																	continue;
																	end_IL_04ec:
																	break;
																}
																break;
															}
															goto end_IL_0370;
														}
														}
														goto IL_036b;
														continue;
														end_IL_0370:
														break;
													}
													break;
												}
											}
											catch (Exception ex3)
											{
												while (true)
												{
													IL_057c:
													int num11 = 51991481;
													while (true)
													{
														switch ((num2 = (uint)(num11 ^ 0x2EEBF9A7)) % 3)
														{
														case 2u:
															break;
														default:
															goto end_IL_0581;
														case 1u:
															goto IL_059f;
														case 0u:
															goto end_IL_0581;
														}
														goto IL_057c;
														IL_059f:
														_dj._pi("external cmd ex=" + ex3.Message);
														num11 = 977933468;
														continue;
														end_IL_0581:
														break;
													}
													break;
												}
											}
											if (!File.Exists(P_0) || new FileInfo(P_0).Length != P_1.Length)
											{
												try
												{
													string text2 = directoryName.Replace("'", "''");
													string text3 = P_0.Replace("'", "''");
													while (true)
													{
														IL_060d:
														int num12 = 1009634460;
														while (true)
														{
															switch ((num2 = (uint)(num12 ^ 0x2EEBF9A7)) % 12)
															{
															case 0u:
																break;
															case 9u:
																array5[1] = text2;
																num12 = ((int)num2 * -840816313) ^ -2058354658;
																continue;
															case 10u:
																processStartInfo2.CreateNoWindow = true;
																processStartInfo2.WindowStyle = ProcessWindowStyle.Hidden;
																num12 = (int)((num2 * 1729372109) ^ 0x2F50FBB1);
																continue;
															case 3u:
																arguments2 = string.Concat(array5);
																num12 = (int)(num2 * 1026184097) ^ -972588859;
																continue;
															case 6u:
																array5[2] = "' | Out-Null; Copy-Item -LiteralPath '";
																array5[3] = text4;
																array5[4] = "' -Destination '";
																num12 = 1384402072;
																continue;
															case 11u:
																array5[5] = text3;
																num12 = ((int)num2 * -85545185) ^ -1627052074;
																continue;
															case 5u:
																array5[0] = "-NoProfile -ExecutionPolicy Bypass -Command \"New-Item -ItemType Directory -Force -Path '";
																num12 = 1614544326;
																continue;
															case 7u:
																text4 = text.Replace("'", "''");
																array5 = new string[7];
																num12 = 1927888454;
																continue;
															case 2u:
																processStartInfo2.UseShellExecute = false;
																num12 = (int)(num2 * 1478554122) ^ -1871027263;
																continue;
															case 4u:
																array5[6] = "' -Force\"";
																num12 = 1016821796;
																continue;
															case 1u:
																processStartInfo2 = new ProcessStartInfo("powershell.exe", arguments2);
																num12 = 1747027265;
																continue;
															default:
															{
																Process process2 = Process.Start(processStartInfo2);
																try
																{
																	process2.WaitForExit(20000);
																}
																finally
																{
																	if (process2 != null)
																	{
																		while (true)
																		{
																			IL_0794:
																			int num13 = 972216038;
																			while (true)
																			{
																				switch ((num2 = (uint)(num13 ^ 0x2EEBF9A7)) % 3)
																				{
																				case 2u:
																					break;
																				default:
																					goto end_IL_0799;
																				case 1u:
																					goto IL_07b7;
																				case 0u:
																					goto end_IL_0799;
																				}
																				goto IL_0794;
																				IL_07b7:
																				((IDisposable)process2).Dispose();
																				num13 = ((int)num2 * -626724928) ^ 0x4064670E;
																				continue;
																				end_IL_0799:
																				break;
																			}
																			break;
																		}
																	}
																}
																object[] array4 = new object[4];
																while (true)
																{
																	IL_07d7:
																	int num14 = 2016639154;
																	while (true)
																	{
																		switch ((num2 = (uint)(num14 ^ 0x2EEBF9A7)) % 4)
																		{
																		case 0u:
																			break;
																		default:
																			goto end_IL_07dc;
																		case 1u:
																			array4[0] = "external ps wrote=";
																			num14 = 407342721;
																			continue;
																		case 2u:
																			array4[1] = File.Exists(P_0);
																			array4[2] = " size=";
																			array4[3] = (File.Exists(P_0) ? new FileInfo(P_0).Length : 0);
																			_dj._pi(string.Concat(array4));
																			num14 = 1893661416;
																			continue;
																		case 3u:
																			goto end_IL_07dc;
																		}
																		goto IL_07d7;
																		continue;
																		end_IL_07dc:
																		break;
																	}
																	break;
																}
																goto end_IL_0612;
															}
															}
															goto IL_060d;
															continue;
															end_IL_0612:
															break;
														}
														break;
													}
												}
												catch (Exception ex4)
												{
													_dj._pi("external ps ex=" + ex4.Message);
												}
											}
											try
											{
												File.Delete(text);
											}
											catch
											{
											}
											if (!File.Exists(P_0))
											{
												goto end_IL_02ff;
											}
											while (true)
											{
												IL_0898:
												int num15 = 1383171087;
												while (true)
												{
													switch ((num2 = (uint)(num15 ^ 0x2EEBF9A7)) % 5)
													{
													case 0u:
														break;
													default:
														goto end_IL_089d;
													case 4u:
														result = true;
														goto end_IL_02e8;
													case 2u:
														P_2 = null;
														num15 = (int)(num2 * 1186851223) ^ -1290518108;
														continue;
													case 1u:
													{
														int num16;
														int num17;
														if (new FileInfo(P_0).Length == P_1.Length)
														{
															num16 = 317503400;
															num17 = num16;
														}
														else
														{
															num16 = 1009865327;
															num17 = num16;
														}
														num15 = num16 ^ (int)(num2 * 16040348);
														continue;
													}
													case 3u:
														goto end_IL_089d;
													}
													goto IL_0898;
													continue;
													end_IL_089d:
													break;
												}
												break;
											}
											goto end_IL_02ff;
										}
										goto IL_02fa;
										IL_031d:
										text = Path.Combine(Path.GetTempPath(), "voice_text_" + Guid.NewGuid().ToString("N") + ".locres");
										num7 = 1275201729;
										continue;
										end_IL_02ff:
										break;
									}
									break;
								}
							}
						}
						catch (Exception ex5)
						{
							P_2 = (P_2 ?? "") + " (代写异常: " + ex5.Message + ")";
						}
						if (_mK(directoryName, P_0, P_1, out var text5))
						{
							goto IL_0957;
						}
						goto IL_09e4;
						IL_02e4:
						num3++;
						continue;
						IL_0957:
						int num18 = 1078327469;
						goto IL_095c;
						IL_09e4:
						int num19;
						if (text5 != null)
						{
							num18 = 2088812818;
							num19 = num18;
						}
						else
						{
							num18 = 373391076;
							num19 = num18;
						}
						goto IL_095c;
						IL_095c:
						while (true)
						{
							switch ((num2 = (uint)(num18 ^ 0x2EEBF9A7)) % 17)
							{
							case 9u:
								break;
							case 7u:
								P_2 = (P_2 ?? "") + " (计划任务代写: " + text6 + ")";
								num18 = 1120821452;
								continue;
							case 15u:
								goto IL_09e4;
							case 8u:
								goto IL_09fc;
							case 16u:
								goto IL_0a23;
							case 6u:
								P_2 = null;
								num18 = (int)((num2 * 1877035341) ^ 0x2CC2A03B);
								continue;
							case 10u:
								return true;
							case 3u:
								goto IL_0a66;
							case 12u:
								return false;
							case 14u:
								goto IL_0a92;
							case 0u:
								P_2 = "安全软件/ACE 拦截了写入 —— 已尝试计划任务代写仍失败，请把 Voice.exe 加入信任/白名单后再试。";
								num18 = 451086383;
								continue;
							case 1u:
								P_2 = (P_2 ?? "") + " (Explorer 代写: " + text5 + ")";
								num18 = 373391076;
								continue;
							case 4u:
							{
								int num22;
								int num23;
								if (P_2 == null)
								{
									num22 = -1430238037;
									num23 = num22;
								}
								else
								{
									num22 = -112921999;
									num23 = num22;
								}
								num18 = num22 ^ (int)(num2 * 704058535);
								continue;
							}
							case 13u:
								goto IL_0b0c;
							case 2u:
								P_2 = null;
								return true;
							case 5u:
							{
								int num20;
								int num21;
								if (P_2.Length != 0)
								{
									num20 = -858895943;
									num21 = num20;
								}
								else
								{
									num20 = -1966188260;
									num21 = num20;
								}
								num18 = num20 ^ (int)(num2 * 1305616074);
								continue;
							}
							default:
								goto end_IL_02e8;
							}
							break;
							IL_0b0c:
							int num24;
							if (P_2.IndexOf("拒绝", StringComparison.Ordinal) < 0)
							{
								num18 = 286236653;
								num24 = num18;
							}
							else
							{
								num18 = 1956710106;
								num24 = num18;
							}
							continue;
							IL_09fc:
							int num25;
							if (P_2.IndexOf("denied", StringComparison.OrdinalIgnoreCase) >= 0)
							{
								num18 = 1956710106;
								num25 = num18;
							}
							else
							{
								num18 = 451086383;
								num25 = num18;
							}
							continue;
							IL_0a66:
							int num26;
							if (!_Ye(directoryName, P_0, P_1, out text6))
							{
								num18 = 1106926685;
								num26 = num18;
							}
							else
							{
								num18 = 453690667;
								num26 = num18;
							}
							continue;
							IL_0a92:
							int num27;
							if (!flag)
							{
								num18 = 451086383;
								num27 = num18;
							}
							else
							{
								num18 = 756460160;
								num27 = num18;
							}
							continue;
							IL_0a23:
							int num28;
							if (text6 == null)
							{
								num18 = 1120821452;
								num28 = num18;
							}
							else
							{
								num18 = 112927073;
								num28 = num18;
							}
						}
						goto IL_0957;
						continue;
						end_IL_02e8:
						break;
					}
					return result;
				}
				break;
			}
		}
	}

	private static int _8K(string P_0, string P_1)
	{
		int result = default;
		try
		{
			ProcessStartInfo processStartInfo = new ProcessStartInfo(P_0, P_1);
			while (true)
			{
				IL_0008:
				int num = -207351535;
				while (true)
				{
					uint num2;
					switch ((num2 = (uint)(num ^ -103840412)) % 4)
					{
					case 2u:
						break;
					case 1u:
						processStartInfo.UseShellExecute = false;
						num = (int)((num2 * 1374331515) ^ 0x6FB86803);
						continue;
					case 0u:
						processStartInfo.CreateNoWindow = true;
						num = ((int)num2 * -861994806) ^ 0x6AED17B;
						continue;
					default:
					{
						processStartInfo.WindowStyle = ProcessWindowStyle.Hidden;
						Process process = Process.Start(processStartInfo);
						try
						{
							process.WaitForExit(15000);
							while (true)
							{
								IL_0074:
								int num3 = -1172025609;
								while (true)
								{
									switch ((num2 = (uint)(num3 ^ -103840412)) % 3)
									{
									case 2u:
										break;
									default:
										goto end_IL_0079;
									case 1u:
										goto IL_0096;
									case 0u:
										goto end_IL_0079;
									}
									goto IL_0074;
									IL_0096:
									result = process.ExitCode;
									num3 = ((int)num2 * -915109326) ^ -300079443;
									continue;
									end_IL_0079:
									break;
								}
								break;
							}
						}
						finally
						{
							if (process != null)
							{
								while (true)
								{
									IL_00b1:
									int num4 = -264986040;
									while (true)
									{
										switch ((num2 = (uint)(num4 ^ -103840412)) % 3)
										{
										case 0u:
											break;
										default:
											goto end_IL_00b6;
										case 1u:
											goto IL_00d3;
										case 2u:
											goto end_IL_00b6;
										}
										goto IL_00b1;
										IL_00d3:
										((IDisposable)process).Dispose();
										num4 = (int)(num2 * 998291605) ^ -1074672045;
										continue;
										end_IL_00b6:
										break;
									}
									break;
								}
							}
						}
						goto end_IL_000d;
					}
					}
					goto IL_0008;
					continue;
					end_IL_000d:
					break;
				}
				break;
			}
		}
		catch
		{
			while (true)
			{
				IL_00ea:
				int num5 = -1992980008;
				while (true)
				{
					uint num2;
					switch ((num2 = (uint)(num5 ^ -103840412)) % 3)
					{
					case 0u:
						break;
					default:
						goto end_IL_00ef;
					case 1u:
						goto IL_010c;
					case 2u:
						goto end_IL_00ef;
					}
					goto IL_00ea;
					IL_010c:
					result = -1;
					num5 = ((int)num2 * -2064316069) ^ -1970639044;
					continue;
					end_IL_00ef:
					break;
				}
				break;
			}
		}
		return result;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static bool _mK(string P_0, string P_1, byte[] P_2, out string P_3)
	{
		P_3 = null;
		bool result = default;
		try
		{
			string directoryName = Path.GetDirectoryName(Application.ExecutablePath);
			string[] array = default;
			string text3 = default;
			string text4 = default;
			Guid guid = default;
			string contents = default;
			string text = default;
			string text2 = default;
			while (true)
			{
				IL_000e:
				int num = -1998955571;
				while (true)
				{
					int num6;
					int num7;
					uint num2;
					switch ((num2 = (uint)(num ^ -1374727476)) % 11)
					{
					case 10u:
						break;
					case 4u:
						array[3] = text3.Replace("'", "''");
						num = -1437943203;
						continue;
					case 9u:
						text4 = guid.ToString("N");
						text3 = Path.Combine(directoryName, "textwrite_" + text4 + ".locres");
						num = -969298512;
						continue;
					case 2u:
						array[2] = "' | Out-Null\r\nCopy-Item -LiteralPath '";
						num = -914550003;
						continue;
					case 8u:
						array[4] = "' -Destination '";
						array[5] = P_1.Replace("'", "''");
						array[6] = "' -Force\r\n";
						contents = string.Concat(array);
						num = -264108549;
						continue;
					case 0u:
						File.WriteAllBytes(text3, P_2);
						num = ((int)num2 * -934919357) ^ 0x4C49E189;
						continue;
					case 1u:
						guid = Guid.NewGuid();
						num = (int)(num2 * 467548131) ^ -126571077;
						continue;
					case 6u:
						array = new string[7]
						{
							"New-Item -ItemType Directory -Force -Path '",
							P_0.Replace("'", "''"),
							null,
							null,
							null,
							null,
							null
						};
						num = -1970754430;
						continue;
					case 3u:
						text = Path.Combine(directoryName, "textwrite_" + text4 + ".ps1");
						num = -344649948;
						continue;
					case 7u:
						text2 = Path.Combine(directoryName, "textwrite_" + text4 + ".cmd");
						num = -610751289;
						continue;
					default:
						{
							File.WriteAllText(text, contents, new UTF8Encoding(encoderShouldEmitUTF8Identifier: true));
							string contents2 = "@echo off\r\npowershell.exe -NoProfile -ExecutionPolicy Bypass -WindowStyle Hidden -File \"" + text + "\"\r\n";
							File.WriteAllText(text2, contents2, Encoding.Default);
							try
							{
								ProcessStartInfo processStartInfo = new ProcessStartInfo("explorer.exe", "\"" + text2 + "\"");
								processStartInfo.UseShellExecute = true;
								processStartInfo.WindowStyle = ProcessWindowStyle.Hidden;
								Process.Start(processStartInfo);
							}
							catch (Exception ex)
							{
								P_3 = "explorer 启动失败: " + ex.Message;
							}
							for (int i = 0; i < 20; i++)
							{
								try
								{
									if (File.Exists(P_1))
									{
										while (true)
										{
											IL_0261:
											int num3 = -818122177;
											while (true)
											{
												int num4;
												switch ((num2 = (uint)(num3 ^ -1374727476)) % 4)
												{
												case 0u:
													break;
												default:
													goto end_IL_0266;
												case 3u:
												{
													int num5;
													if (new FileInfo(P_1).Length != P_2.Length)
													{
														num4 = -2021490146;
														num5 = num4;
													}
													else
													{
														num4 = -1084617719;
														num5 = num4;
													}
													goto IL_02a7;
												}
												case 2u:
													goto end_IL_0266;
												case 1u:
													goto end_IL_02df;
												}
												goto IL_0261;
												IL_02a7:
												num3 = num4 ^ (int)(num2 * 639902732);
												continue;
												end_IL_0266:
												break;
											}
											break;
										}
									}
								}
								catch
								{
								}
								try
								{
									Thread.Sleep(500);
								}
								catch
								{
								}
								continue;
								end_IL_02df:
								break;
							}
							try
							{
								File.Delete(text3);
							}
							catch
							{
							}
							try
							{
								File.Delete(text);
							}
							catch
							{
							}
							try
							{
								File.Delete(text2);
							}
							catch
							{
							}
							if (File.Exists(P_1))
							{
								goto IL_0312;
							}
							goto IL_035b;
						}
						IL_035b:
						if (P_3 == null)
						{
							num6 = -1504196933;
							num7 = num6;
						}
						else
						{
							num6 = -2144772029;
							num7 = num6;
						}
						goto IL_0317;
						IL_0317:
						while (true)
						{
							switch ((num2 = (uint)(num6 ^ -1374727476)) % 9)
							{
							case 5u:
								break;
							default:
								goto end_IL_0013;
							case 7u:
								result = false;
								num6 = -924981485;
								continue;
							case 6u:
								goto IL_035b;
							case 4u:
								P_3 = null;
								num6 = (int)(num2 * 350955140) ^ -3782487;
								continue;
							case 0u:
								result = true;
								num6 = (int)((num2 * 297273096) ^ 0x7F25EC05);
								continue;
							case 2u:
								goto end_IL_0013;
							case 1u:
							{
								int num8;
								int num9;
								if (new FileInfo(P_1).Length != P_2.Length)
								{
									num8 = 1293560754;
									num9 = num8;
								}
								else
								{
									num8 = 756678642;
									num9 = num8;
								}
								num6 = num8 ^ (int)(num2 * 1256563615);
								continue;
							}
							case 3u:
								P_3 = "Explorer 代写没有生成文件";
								num6 = -2144772029;
								continue;
							case 8u:
								goto end_IL_0013;
							}
							break;
						}
						goto IL_0312;
						IL_0312:
						num6 = -1310984565;
						goto IL_0317;
					}
					goto IL_000e;
					continue;
					end_IL_0013:
					break;
				}
				break;
			}
		}
		catch (Exception ex2)
		{
			while (true)
			{
				IL_03f4:
				int num10 = -1547022207;
				while (true)
				{
					uint num2;
					switch ((num2 = (uint)(num10 ^ -1374727476)) % 3)
					{
					case 0u:
						break;
					default:
						goto end_IL_03f9;
					case 1u:
						goto IL_0417;
					case 2u:
						goto end_IL_03f9;
					}
					goto IL_03f4;
					IL_0417:
					P_3 = ex2.Message;
					result = false;
					num10 = ((int)num2 * -1053065039) ^ 0x524F70CD;
					continue;
					end_IL_03f9:
					break;
				}
				break;
			}
		}
		return result;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static bool _Ye(string P_0, string P_1, byte[] P_2, out string P_3)
	{
		P_3 = null;
		bool result = default;
		try
		{
			string directoryName = Path.GetDirectoryName(Application.ExecutablePath);
			Guid guid = Guid.NewGuid();
			int num6 = default;
			string text3 = default;
			string text2 = default;
			string text5 = default;
			string text = default;
			string text4 = default;
			string contents = default;
			string[] array = default;
			int num3 = default;
			while (true)
			{
				IL_0015:
				int num = 1891117760;
				while (true)
				{
					int num4;
					int num5;
					int num10;
					uint num2;
					switch ((num2 = (uint)(num ^ 0x5C0574FD)) % 19)
					{
					case 2u:
						break;
					case 1u:
						num6 = 0;
						num = (int)((num2 * 174195626) ^ 0x3622EE0B);
						continue;
					case 10u:
						text3 = Path.Combine(directoryName, "textwrite_" + text2 + ".ps1");
						num = 1802408787;
						continue;
					case 14u:
						text5 = "powershell.exe -NoProfile -ExecutionPolicy Bypass -WindowStyle Hidden -File " + text3;
						num = 226847016;
						continue;
					case 15u:
						text = Path.Combine(directoryName, "textwrite_" + text2 + ".locres");
						num = 211127786;
						continue;
					case 3u:
						_8K("schtasks.exe", "/run /tn \"" + text4 + "\"");
						num = 611578202;
						continue;
					case 4u:
						contents = string.Concat(array);
						num = ((int)num2 * -244218520) ^ 0x6A945E10;
						continue;
					case 12u:
						array[4] = "' -Destination '";
						num = 1998641777;
						continue;
					case 9u:
						num3 = _8K("schtasks.exe", "/create /tn \"" + text4 + "\" /tr \"" + text5 + "\" /sc once /st 23:59 /f /it");
						if (num3 == 0)
						{
							num = 1016677988;
							continue;
						}
						goto IL_0382;
					case 18u:
						File.WriteAllText(text3, contents, new UTF8Encoding(encoderShouldEmitUTF8Identifier: false));
						text4 = "VoiceText_" + text2;
						num = 1186458875;
						continue;
					case 6u:
						array[2] = "' | Out-Null\r\nCopy-Item -LiteralPath '";
						num = 1067118121;
						continue;
					case 17u:
						array[1] = P_0.Replace("'", "''");
						num = 337731787;
						continue;
					case 16u:
						array[6] = "' -Force\r\n";
						num = 1264781887;
						continue;
					case 13u:
						text2 = guid.ToString("N");
						num = 1510074120;
						continue;
					case 8u:
						array[3] = text.Replace("'", "''");
						num = 1657165576;
						continue;
					case 5u:
						array = new string[7] { "New-Item -ItemType Directory -Force -Path '", null, null, null, null, null, null };
						num = 1192192308;
						continue;
					case 0u:
						File.WriteAllBytes(text, P_2);
						num = (int)(num2 * 1102291264) ^ -1675496302;
						continue;
					case 7u:
						array[5] = P_1.Replace("'", "''");
						num = 343268656;
						continue;
					default:
						goto IL_03af;
						IL_0402:
						num4 = 730962962;
						goto IL_0407;
						IL_0382:
						P_3 = "schtasks create rc=" + num3;
						num5 = 1674082880;
						goto IL_035c;
						IL_035c:
						while (true)
						{
							switch ((num2 = (uint)(num5 ^ 0x5C0574FD)) % 5)
							{
							case 3u:
								break;
							case 2u:
								goto IL_0382;
							case 0u:
								num5 = ((int)num2 * -666624479) ^ 0x684D0F66;
								continue;
							case 4u:
								goto IL_03af;
							default:
								goto IL_03bf;
							}
							break;
						}
						goto IL_0357;
						IL_03af:
						if (num6 < 20)
						{
							try
							{
								if (File.Exists(P_1))
								{
									while (true)
									{
										IL_02d6:
										int num7 = 639957163;
										while (true)
										{
											int num8;
											switch ((num2 = (uint)(num7 ^ 0x5C0574FD)) % 4)
											{
											case 0u:
												break;
											default:
												goto end_IL_02db;
											case 2u:
											{
												int num9;
												if (new FileInfo(P_1).Length == P_2.Length)
												{
													num8 = 686780494;
													num9 = num8;
												}
												else
												{
													num8 = 1587498724;
													num9 = num8;
												}
												goto IL_031c;
											}
											case 1u:
												goto end_IL_02db;
											case 3u:
												goto IL_03bf;
											}
											goto IL_02d6;
											IL_031c:
											num7 = num8 ^ ((int)num2 * -851316406);
											continue;
											end_IL_02db:
											break;
										}
										break;
									}
								}
							}
							catch
							{
							}
							try
							{
								Thread.Sleep(500);
							}
							catch
							{
							}
							num6++;
							goto IL_0357;
						}
						num5 = 1718583451;
						goto IL_035c;
						IL_0357:
						num5 = 1596912687;
						goto IL_035c;
						IL_03bf:
						_8K("schtasks.exe", "/delete /tn \"" + text4 + "\" /f");
						try
						{
							File.Delete(text);
						}
						catch
						{
						}
						try
						{
							File.Delete(text3);
						}
						catch
						{
						}
						if (File.Exists(P_1))
						{
							goto IL_0402;
						}
						goto IL_047d;
						IL_047d:
						if (P_3 == null)
						{
							num4 = 1946032532;
							num10 = num4;
						}
						else
						{
							num4 = 307443351;
							num10 = num4;
						}
						goto IL_0407;
						IL_0407:
						while (true)
						{
							switch ((num2 = (uint)(num4 ^ 0x5C0574FD)) % 8)
							{
							case 4u:
								break;
							default:
								goto end_IL_001a;
							case 7u:
							{
								int num11;
								int num12;
								if (new FileInfo(P_1).Length != P_2.Length)
								{
									num11 = -1898531908;
									num12 = num11;
								}
								else
								{
									num11 = -965079406;
									num12 = num11;
								}
								num4 = num11 ^ ((int)num2 * -1355957393);
								continue;
							}
							case 6u:
								P_3 = null;
								result = true;
								num4 = (int)((num2 * 1206945944) ^ 0x5A809E7E);
								continue;
							case 0u:
								goto IL_047d;
							case 2u:
								result = false;
								num4 = 30084808;
								continue;
							case 3u:
								goto end_IL_001a;
							case 1u:
								P_3 = "任务执行了但文件没写成功";
								num4 = 307443351;
								continue;
							case 5u:
								goto end_IL_001a;
							}
							break;
						}
						goto IL_0402;
					}
					goto IL_0015;
					continue;
					end_IL_001a:
					break;
				}
				break;
			}
		}
		catch (Exception ex)
		{
			P_3 = ex.Message;
			result = false;
		}
		return result;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static bool _dk(string P_0, out string P_1)
	{
		if (!_cl(out var text))
		{
			goto IL_000c;
		}
		goto IL_0158;
		IL_000c:
		int num = 852593564;
		goto IL_0011;
		IL_0011:
		byte[] array = default;
		string text2 = default;
		while (true)
		{
			uint num2;
			switch ((num2 = (uint)(num ^ 0x4C6DD49)) % 13)
			{
			case 0u:
				break;
			case 3u:
				goto IL_005b;
			case 4u:
				P_1 = "需要联网验证卡密后才能切换文字 (服务器未授权)";
				return false;
			case 5u:
				P_1 = "需要有效授权 (" + text + ")";
				num = 673159256;
				continue;
			case 7u:
				return false;
			case 10u:
				_nH();
				num = 1846465468;
				continue;
			case 2u:
				goto IL_00cf;
			case 9u:
				return false;
			case 12u:
				P_1 = "找不到游戏 Paks 目录";
				return false;
			case 1u:
				P_1 = "语言码不对: " + ((P_0 == null) ? "(空)" : P_0) + "  —— 可用: " + string.Join(" ", _kc);
				num = 1972434760;
				continue;
			case 8u:
				goto IL_0158;
			case 11u:
				array = null;
				num = ((int)num2 * -366251525) ^ 0x7D8C6E5A;
				continue;
			default:
				goto IL_0190;
			}
			break;
			IL_00cf:
			int num3;
			if (_GJ(P_0) < 0)
			{
				num = 1850577069;
				num3 = num;
			}
			else
			{
				num = 23757982;
				num3 = num;
			}
			continue;
			IL_005b:
			text2 = _vC();
			int num4;
			if (text2 != null)
			{
				num = 2128640483;
				num4 = num;
			}
			else
			{
				num = 1287653836;
				num4 = num;
			}
		}
		goto IL_000c;
		IL_0158:
		int num5;
		if (!_dj._OF("text"))
		{
			num = 2096382795;
			num5 = num;
		}
		else
		{
			num = 1557250360;
			num5 = num;
		}
		goto IL_0011;
		IL_0190:
		string text3 = null;
		try
		{
			array = _dl(P_0, out text3);
		}
		catch
		{
		}
		byte[] array2 = array;
		string text4 = default;
		string[] array4 = default;
		int num9 = default;
		string[] array3 = default;
		while (true)
		{
			int num6 = 45547468;
			while (true)
			{
				uint num2;
				switch ((num2 = (uint)(num6 ^ 0x4C6DD49)) % 6)
				{
				case 0u:
					break;
				case 1u:
				{
					string text5 = _Dj();
					if (!_2i(text5, array2, out text4))
					{
						num6 = 1454979810;
						continue;
					}
					try
					{
						string path = _mI();
						while (true)
						{
							IL_02d0:
							int num8 = 119465631;
							while (true)
							{
								string text7;
								switch ((num2 = (uint)(num8 ^ 0x4C6DD49)) % 10)
								{
								case 0u:
									break;
								default:
									goto end_IL_02d5;
								case 2u:
									array4 = new string[3];
									num8 = ((int)num2 * -1939060872) ^ 0x29141D7;
									continue;
								case 3u:
									num9 = 0;
									num8 = ((int)num2 * -1921660826) ^ -1565111539;
									continue;
								case 1u:
									num9++;
									num8 = ((int)num2 * -2011106318) ^ 0x292652C9;
									continue;
								case 8u:
									array4[0] = "en-US";
									num8 = 1706509288;
									continue;
								case 4u:
								{
									int num10;
									if (num9 < array3.Length)
									{
										num8 = 1970377852;
										num10 = num8;
									}
									else
									{
										num8 = 617729083;
										num10 = num8;
									}
									continue;
								}
								case 7u:
								{
									string text8 = Path.Combine(Path.Combine(Path.Combine(Path.Combine(path, "Localization"), "Game"), array3[num9]), "Game.locres");
									_2i(text8, array2, out text7);
									num8 = 628797206;
									continue;
								}
								case 9u:
									array4[1] = "zh-CN";
									array4[2] = _mb;
									array3 = array4;
									num8 = 750304708;
									continue;
								case 5u:
								{
									string text6 = Path.Combine(Path.Combine(Path.Combine(Path.Combine(path, "Localization"), "Reignition"), array3[num9]), "Reignition.locres");
									_2i(text6, array2, out text7);
									num8 = 814908564;
									continue;
								}
								case 6u:
									goto end_IL_02d5;
								}
								goto IL_02d0;
								continue;
								end_IL_02d5:
								break;
							}
							break;
						}
					}
					catch
					{
					}
					int num11 = _wC(text2);
					try
					{
						string text9 = _OH();
						if (text9 != null)
						{
							while (true)
							{
								IL_0457:
								int num12 = 196224959;
								while (true)
								{
									switch ((num2 = (uint)(num12 ^ 0x4C6DD49)) % 4)
									{
									case 0u:
										break;
									default:
										goto end_IL_045c;
									case 2u:
									{
										int num13;
										int num14;
										if (!_yD(text9))
										{
											num13 = -205010772;
											num14 = num13;
										}
										else
										{
											num13 = -1237932450;
											num14 = num13;
										}
										num12 = num13 ^ (int)(num2 * 407799957);
										continue;
									}
									case 3u:
										_ZF(text9, _0F(text9), true);
										num12 = (int)((num2 * 889234275) ^ 0x60ACECF1);
										continue;
									case 1u:
										goto end_IL_045c;
									}
									goto IL_0457;
									continue;
									end_IL_045c:
									break;
								}
								break;
							}
						}
					}
					catch
					{
					}
					try
					{
						List<string> list = new List<string>();
						while (true)
						{
							IL_04cc:
							int num15 = 331654256;
							while (true)
							{
								switch ((num2 = (uint)(num15 ^ 0x4C6DD49)) % 4)
								{
								case 0u:
									break;
								case 1u:
									list.Add("culture=" + P_0);
									num15 = 1715818207;
									continue;
								case 2u:
									list.Add("time=" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
									num15 = 1967544534;
									continue;
								default:
									File.WriteAllLines(_UF(), list.ToArray(), new UTF8Encoding(encoderShouldEmitUTF8Identifier: false));
									goto end_IL_04d1;
								}
								goto IL_04cc;
								continue;
								end_IL_04d1:
								break;
							}
							break;
						}
					}
					catch
					{
					}
					P_1 = "界面文字已切成 " + P_0 + " (散表 Game " + new FileInfo(text5).Length / 1024 + " KB" + ((array != null) ? ", 服务器下发" : ", 本地简中兜底") + "; 从 Paks 挪走 Text 包 " + num11 + " 个)";
					return true;
				}
				case 2u:
					P_1 = "文字表不可用: " + ((text3 == null) ? ("服务器和本地都没有 " + P_0 + " 的文字表") : text3);
					num6 = 193744639;
					continue;
				case 3u:
				{
					int num16;
					int num17;
					if (array2 != null)
					{
						num16 = -1731023376;
						num17 = num16;
					}
					else
					{
						num16 = -676464913;
						num17 = num16;
					}
					num6 = num16 ^ (int)(num2 * 1507343602);
					continue;
				}
				case 4u:
					return false;
				default:
					P_1 = "写散表失败: " + text4;
					try
					{
						if (_7B())
						{
							while (true)
							{
								IL_0276:
								int num7 = 1773146712;
								while (true)
								{
									switch ((num2 = (uint)(num7 ^ 0x4C6DD49)) % 3)
									{
									case 2u:
										break;
									default:
										goto end_IL_027b;
									case 1u:
										goto IL_0299;
									case 0u:
										goto end_IL_027b;
									}
									goto IL_0276;
									IL_0299:
									P_1 += " (游戏/登录器正在运行 —— 先完全退出再试)";
									num7 = 798087289;
									continue;
									end_IL_027b:
									break;
								}
								break;
							}
						}
					}
					catch
					{
					}
					P_1 += " —— 先完全退出游戏和登录器；还不行就右键 Voice.exe 以管理员身份运行。";
					return false;
				}
				break;
			}
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static bool _bJ(out string P_0)
	{
		string text = _fI();
		string text3 = default;
		string text2 = default;
		string text4 = default;
		while (true)
		{
			int num = 460143543;
			while (true)
			{
				int num3;
				int num4;
				bool flag;
				int num7;
				int num8;
				uint num2;
				switch ((num2 = (uint)(num ^ 0x7134EB8E)) % 8)
				{
				case 4u:
					break;
				case 3u:
					P_0 = "找不到 Paks 目录";
					return false;
				case 2u:
					P_0 = "没有替换记录, 不补";
					return false;
				case 1u:
				{
					int num9;
					int num10;
					if (text == null)
					{
						num9 = 1271941024;
						num10 = num9;
					}
					else
					{
						num9 = 542361620;
						num10 = num9;
					}
					num = num9 ^ ((int)num2 * -53711804);
					continue;
				}
				case 5u:
				{
					int num5;
					int num6;
					if (text3 == null)
					{
						num5 = 1275827104;
						num6 = num5;
					}
					else
					{
						num5 = 642950172;
						num6 = num5;
					}
					num = num5 ^ ((int)num2 * -1757174023);
					continue;
				}
				case 7u:
					text2 = _Dj();
					if (text2 != null)
					{
						num = 1894128670;
						continue;
					}
					num3 = 1;
					goto IL_00d2;
				case 6u:
					text3 = _vC();
					num = 1410744459;
					continue;
				default:
					{
						num3 = ((!File.Exists(text2)) ? 1 : 0);
						goto IL_00d2;
					}
					IL_00f0:
					num4 = 298837592;
					goto IL_00f5;
					IL_00d2:
					flag = (byte)num3 != 0;
					num7 = 0;
					try
					{
						num7 = Directory.GetFiles(text3, "*Text-WindowsClient*").Length;
					}
					catch
					{
					}
					if (!flag)
					{
						goto IL_00f0;
					}
					goto IL_0126;
					IL_0126:
					if (!_dk(text, out text4))
					{
						num4 = 373201136;
						num8 = num4;
					}
					else
					{
						num4 = 439577608;
						num8 = num4;
					}
					goto IL_00f5;
					IL_00f5:
					while (true)
					{
						switch ((num2 = (uint)(num4 ^ 0x7134EB8E)) % 7)
						{
						case 0u:
							break;
						case 5u:
							goto IL_0126;
						case 6u:
							P_0 = "不需要补";
							return true;
						case 4u:
							P_0 = (flag ? "散表不见了, 已重写; " : "") + ((num7 > 0) ? ("Text 包又被下回来了 " + num7 + " 个, 已再挪走; ") : "") + text4;
							num4 = 1305788593;
							continue;
						case 2u:
							P_0 = "补失败: " + text4;
							return false;
						case 3u:
						{
							int num11;
							int num12;
							if (num7 == 0)
							{
								num11 = 599223169;
								num12 = num11;
							}
							else
							{
								num11 = 306803870;
								num12 = num11;
							}
							num4 = num11 ^ ((int)num2 * -2018857756);
							continue;
						}
						default:
							return true;
						}
						break;
					}
					goto IL_00f0;
				}
				break;
			}
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static bool _ud(out string P_0)
	{
		string text = _vC();
		if (text == null)
		{
			goto IL_0009;
		}
		goto IL_006c;
		IL_0009:
		int num = -534335254;
		goto IL_000e;
		IL_000e:
		while (true)
		{
			uint num2;
			switch ((num2 = (uint)(num ^ -433505415)) % 7)
			{
			case 0u:
				break;
			case 5u:
				P_0 = "游戏正在运行 —— 先完全退出游戏再还原文字";
				num = -275033931;
				continue;
			case 3u:
				return false;
			case 2u:
				_iF(text);
				num = -1661828826;
				continue;
			case 1u:
				goto IL_006c;
			case 4u:
				P_0 = "找不到游戏 Paks 目录";
				return false;
			default:
				goto IL_009a;
			}
			break;
		}
		goto IL_0009;
		IL_006c:
		int num3;
		if (!_7B())
		{
			num = -1683699805;
			num3 = num;
		}
		else
		{
			num = -1765046684;
			num3 = num;
		}
		goto IL_000e;
		IL_0828:
		try
		{
			if (File.Exists(_UF()))
			{
				while (true)
				{
					IL_0834:
					int num4 = -400053230;
					while (true)
					{
						uint num2;
						switch ((num2 = (uint)(num4 ^ -433505415)) % 3)
						{
						case 2u:
							break;
						default:
							goto end_IL_0839;
						case 1u:
							goto IL_0857;
						case 0u:
							goto end_IL_0839;
						}
						goto IL_0834;
						IL_0857:
						File.Delete(_UF());
						num4 = (int)(num2 * 302005377) ^ -845632954;
						continue;
						end_IL_0839:
						break;
					}
					break;
				}
			}
		}
		catch
		{
		}
		List<string> list;
		P_0 = ((list.Count == 0) ? "没做什么" : string.Join("; ", list.ToArray())) + " —— 文字已还原成官方中文";
		while (true)
		{
			uint num2;
			switch ((num2 = 1605171898u) % 3)
			{
			case 2u:
				continue;
			case 1u:
				return true;
			}
			break;
		}
		goto IL_08df;
		IL_08df:
		bool result = default;
		return result;
		IL_009a:
		list = new List<string>();
		try
		{
			string text2 = _Dj();
			string text3 = default;
			while (true)
			{
				IL_00a6:
				int num5 = -45054554;
				while (true)
				{
					uint num2;
					switch ((num2 = (uint)(num5 ^ -433505415)) % 10)
					{
					case 0u:
						break;
					case 9u:
						if (text3 != null)
						{
							num5 = -156637709;
							continue;
						}
						goto IL_01d4;
					case 7u:
					{
						int num6;
						int num7;
						if (text2 == null)
						{
							num6 = -1010611103;
							num7 = num6;
						}
						else
						{
							num6 = -1573536728;
							num7 = num6;
						}
						num5 = num6 ^ ((int)num2 * -1447210151);
						continue;
					}
					case 2u:
					{
						int num8;
						int num9;
						if (File.Exists(text2))
						{
							num8 = -2036594592;
							num9 = num8;
						}
						else
						{
							num8 = -650252604;
							num9 = num8;
						}
						num5 = num8 ^ ((int)num2 * -1739725901);
						continue;
					}
					case 6u:
						_KD(text3, false);
						File.Delete(text3);
						num5 = ((int)num2 * -1768160535) ^ 0x7F7C009D;
						continue;
					case 1u:
						text3 = _HD();
						num5 = ((int)num2 * -1045933168) ^ -246047846;
						continue;
					case 3u:
						File.Delete(text2);
						list.Add("删掉散表 Game.locres");
						num5 = -48620934;
						continue;
					case 4u:
						if (File.Exists(text3))
						{
							num5 = (int)(num2 * 1167291062) ^ -948438695;
							continue;
						}
						goto IL_01d4;
					case 5u:
						_KD(text2, false);
						num5 = (int)((num2 * 705495538) ^ 0x7B16B0F6);
						continue;
					default:
						{
							list.Add("删掉散表 Reignition.locres");
							goto IL_01d4;
						}
						IL_01d4:
						try
						{
							string directoryName = Path.GetDirectoryName(text2);
							while (true)
							{
								IL_01dc:
								int num10 = -1009148822;
								while (true)
								{
									switch ((num2 = (uint)(num10 ^ -433505415)) % 6)
									{
									case 5u:
										break;
									default:
										goto end_IL_01e1;
									case 3u:
									{
										int num15;
										int num16;
										if (Directory.GetFiles(directoryName).Length != 0)
										{
											num15 = -1781033762;
											num16 = num15;
										}
										else
										{
											num15 = -162954232;
											num16 = num15;
										}
										num10 = num15 ^ (int)(num2 * 1350266503);
										continue;
									}
									case 4u:
									{
										int num13;
										int num14;
										if (Directory.Exists(directoryName))
										{
											num13 = -1366272664;
											num14 = num13;
										}
										else
										{
											num13 = -739681079;
											num14 = num13;
										}
										num10 = num13 ^ ((int)num2 * -997585560);
										continue;
									}
									case 0u:
										Directory.Delete(directoryName);
										num10 = (int)((num2 * 1290701130) ^ 0x2EEC9E05);
										continue;
									case 1u:
									{
										int num11;
										int num12;
										if (directoryName == null)
										{
											num11 = -1516880606;
											num12 = num11;
										}
										else
										{
											num11 = -147341808;
											num12 = num11;
										}
										num10 = num11 ^ (int)(num2 * 154189497);
										continue;
									}
									case 2u:
										goto end_IL_01e1;
									}
									goto IL_01dc;
									continue;
									end_IL_01e1:
									break;
								}
								break;
							}
						}
						catch
						{
						}
						try
						{
							string directoryName2 = Path.GetDirectoryName(text3);
							if (directoryName2 == null)
							{
								goto end_IL_00ab;
							}
							while (true)
							{
								IL_02a5:
								int num17 = -1037598840;
								while (true)
								{
									switch ((num2 = (uint)(num17 ^ -433505415)) % 5)
									{
									case 0u:
										break;
									default:
										goto end_IL_02aa;
									case 4u:
									{
										int num20;
										int num21;
										if (!Directory.Exists(directoryName2))
										{
											num20 = -348091772;
											num21 = num20;
										}
										else
										{
											num20 = -890779006;
											num21 = num20;
										}
										num17 = num20 ^ ((int)num2 * -1668063434);
										continue;
									}
									case 3u:
										Directory.Delete(directoryName2);
										num17 = ((int)num2 * -147360436) ^ 0x3BDB50DA;
										continue;
									case 1u:
									{
										int num18;
										int num19;
										if (Directory.GetFiles(directoryName2).Length != 0)
										{
											num18 = -353596596;
											num19 = num18;
										}
										else
										{
											num18 = -561203663;
											num19 = num18;
										}
										num17 = num18 ^ (int)(num2 * 1711258966);
										continue;
									}
									case 2u:
										goto end_IL_02aa;
									}
									goto IL_02a5;
									continue;
									end_IL_02aa:
									break;
								}
								break;
							}
						}
						catch
						{
						}
						goto end_IL_00ab;
					}
					goto IL_00a6;
					continue;
					end_IL_00ab:
					break;
				}
				break;
			}
		}
		catch (Exception ex)
		{
			P_0 = "删散表失败: " + ex.Message;
			while (true)
			{
				IL_0351:
				int num22 = -1158166507;
				while (true)
				{
					uint num2;
					switch ((num2 = (uint)(num22 ^ -433505415)) % 3)
					{
					case 0u:
						break;
					case 2u:
						goto IL_0374;
					default:
						goto end_IL_0356;
					}
					goto IL_0351;
					IL_0374:
					result = false;
					num22 = ((int)num2 * -2051526683) ^ -397786672;
					continue;
					end_IL_0356:
					break;
				}
				break;
			}
			goto IL_08df;
		}
		int num23 = 0;
		try
		{
			_ij();
			string path = default;
			string[] files = default;
			int num25 = default;
			while (true)
			{
				IL_0394:
				int num24 = -742266453;
				while (true)
				{
					uint num2;
					switch ((num2 = (uint)(num24 ^ -433505415)) % 11)
					{
					case 8u:
						break;
					default:
						goto end_IL_0399;
					case 0u:
					{
						int num27;
						int num28;
						if (Directory.GetFiles(path).Length == 0)
						{
							num27 = 1030574049;
							num28 = num27;
						}
						else
						{
							num27 = 173420012;
							num28 = num27;
						}
						num24 = num27 ^ (int)(num2 * 550623117);
						continue;
					}
					case 9u:
						Directory.Delete(path);
						num24 = ((int)num2 * -181544712) ^ -1803629764;
						continue;
					case 1u:
						File.Delete(files[num25]);
						num23++;
						num25++;
						num24 = ((int)num2 * -310205429) ^ -1702152317;
						continue;
					case 5u:
					{
						int num29;
						int num30;
						if (Directory.Exists(path))
						{
							num29 = -41564364;
							num30 = num29;
						}
						else
						{
							num29 = -1273271327;
							num30 = num29;
						}
						num24 = num29 ^ (int)(num2 * 1583229909);
						continue;
					}
					case 7u:
					{
						string text4 = Path.Combine(text, Path.GetFileName(files[num25]));
						_KD(text4, false);
						File.Copy(files[num25], text4, overwrite: true);
						num24 = -1177204;
						continue;
					}
					case 2u:
						files = Directory.GetFiles(path);
						num24 = ((int)num2 * -1874297637) ^ -264576018;
						continue;
					case 10u:
					{
						int num26;
						if (num25 >= files.Length)
						{
							num24 = -896909783;
							num26 = num24;
						}
						else
						{
							num24 = -1208585166;
							num26 = num24;
						}
						continue;
					}
					case 3u:
						path = _4k(text);
						num24 = ((int)num2 * -1006377481) ^ 0x601987CE;
						continue;
					case 4u:
						num25 = 0;
						num24 = (int)(num2 * 354422169) ^ -1687730933;
						continue;
					case 6u:
						goto end_IL_0399;
					}
					goto IL_0394;
					continue;
					end_IL_0399:
					break;
				}
				break;
			}
		}
		catch
		{
		}
		if (num23 > 0)
		{
			while (true)
			{
				int num31 = -1293309070;
				while (true)
				{
					uint num2;
					switch ((num2 = (uint)(num31 ^ -433505415)) % 4)
					{
					case 0u:
						break;
					case 3u:
						list.Add("放回 Text 包 " + num23 + " 个");
						num31 = -1733945069;
						continue;
					default:
						goto end_IL_050b;
					case 2u:
						goto IL_0828;
					}
					break;
				}
				continue;
				end_IL_050b:
				break;
			}
		}
		int num32 = 0;
		try
		{
			string[] array = new string[2];
			int num34 = default;
			int num35 = default;
			string[] array2 = default;
			string text5 = default;
			string[] files2 = default;
			string text6 = default;
			string path2 = default;
			while (true)
			{
				IL_057b:
				int num33 = -1146152601;
				while (true)
				{
					uint num2;
					switch ((num2 = (uint)(num33 ^ -433505415)) % 20)
					{
					case 18u:
						break;
					default:
						goto end_IL_0580;
					case 14u:
						num34 = 0;
						num33 = (int)((num2 * 2664978) ^ 0x7E37F8B);
						continue;
					case 4u:
						num35 = 0;
						num33 = (int)((num2 * 1721263276) ^ 0x7717ADEE);
						continue;
					case 10u:
					{
						int num41;
						if (num34 < array2.Length)
						{
							num33 = -2069341430;
							num41 = num33;
						}
						else
						{
							num33 = -624054864;
							num41 = num33;
						}
						continue;
					}
					case 11u:
						array2 = array;
						num33 = ((int)num2 * -471203135) ^ 0x69C6A02C;
						continue;
					case 15u:
						text5 = Path.GetFileName(files2[num35]);
						num33 = -440987528;
						continue;
					case 8u:
						array[1] = _tg();
						num33 = (int)((num2 * 958419952) ^ 0x591782F2);
						continue;
					case 5u:
						text5 = text5.Substring(0, text5.Length - ".loose-bak".Length);
						num33 = -1947515547;
						continue;
					case 13u:
						num35++;
						num33 = -955439522;
						continue;
					case 16u:
						File.Copy(files2[num35], text6, overwrite: true);
						num33 = (int)(num2 * 1782173461) ^ -1013906550;
						continue;
					case 0u:
						files2 = Directory.GetFiles(path2, "*Text-WindowsClient*.loose-bak");
						num33 = -1202839107;
						continue;
					case 17u:
					{
						int num39;
						int num40;
						if (Directory.Exists(path2))
						{
							num39 = 1163840238;
							num40 = num39;
						}
						else
						{
							num39 = 871226279;
							num40 = num39;
						}
						num33 = num39 ^ (int)(num2 * 421730463);
						continue;
					}
					case 2u:
					{
						int num37;
						int num38;
						if (File.Exists(text6))
						{
							num37 = 948370180;
							num38 = num37;
						}
						else
						{
							num37 = 1567243457;
							num38 = num37;
						}
						num33 = num37 ^ (int)(num2 * 1199925944);
						continue;
					}
					case 6u:
						array[0] = _Qk("文字包原版");
						num33 = -308537751;
						continue;
					case 3u:
						path2 = array2[num34];
						num33 = -1569399108;
						continue;
					case 12u:
						text6 = Path.Combine(text, text5);
						num33 = ((int)num2 * -1100018982) ^ 0x799C6677;
						continue;
					case 7u:
					{
						int num36;
						if (num35 >= files2.Length)
						{
							num33 = -651757828;
							num36 = num33;
						}
						else
						{
							num33 = -766371982;
							num36 = num33;
						}
						continue;
					}
					case 1u:
						num34++;
						num33 = -1254491497;
						continue;
					case 19u:
						num32++;
						num33 = ((int)num2 * -199129202) ^ 0x56F623EE;
						continue;
					case 9u:
						goto end_IL_0580;
					}
					goto IL_057b;
					continue;
					end_IL_0580:
					break;
				}
				break;
			}
		}
		catch
		{
		}
		if (num32 <= 0)
		{
			goto IL_081a;
		}
		while (true)
		{
			uint num2;
			switch ((num2 = 1435622723u) % 3)
			{
			case 0u:
				break;
			case 2u:
				goto end_IL_07cc;
			default:
				goto IL_081a;
			}
			continue;
			end_IL_07cc:
			break;
		}
		list.Add("从旧备份放回 Text 包 " + num32 + " 个");
		goto IL_0828;
		IL_081a:
		list.Add("(Paks 里没有 Text 包备份 —— 请用【允许更新】+ 拉起登录器让它重下)");
		goto IL_0828;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static string _xD()
	{
		return Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "ACLOS-VoiceReplacer");
	}

	public static string _vh(string P_0)
	{
		return _FD();
	}

	public static bool _6F(string P_0, string P_1, bool P_2, out string P_3)
	{
		return _dk(P_1, out P_3);
	}

	public static bool _uk(string P_0, out string P_1)
	{
		return _ud(out P_1);
	}

	public static string _cd(string P_0)
	{
		string text = P_0;
		if (text != null)
		{
			goto IL_0005;
		}
		goto IL_0054;
		IL_0005:
		int num = 1050162618;
		goto IL_000a;
		IL_000a:
		int num3 = default;
		while (true)
		{
			uint num2;
			switch ((num2 = (uint)(num ^ 0x1448A390)) % 7)
			{
			case 2u:
				break;
			case 6u:
			{
				int num6;
				int num7;
				if (num3 < 0)
				{
					num6 = 1249635697;
					num7 = num6;
				}
				else
				{
					num6 = 1031917345;
					num7 = num6;
				}
				num = num6 ^ (int)(num2 * 827574591);
				continue;
			}
			case 4u:
				goto IL_0054;
			case 0u:
				return null;
			case 3u:
				num3 = _GJ(text);
				num = 423840085;
				continue;
			case 1u:
			{
				int num4;
				int num5;
				if (text.Length == 0)
				{
					num4 = -374957189;
					num5 = num4;
				}
				else
				{
					num4 = -604873178;
					num5 = num4;
				}
				num = num4 ^ ((int)num2 * -344434634);
				continue;
			}
			default:
				return _kc[num3];
			}
			break;
		}
		goto IL_0005;
		IL_0054:
		text = _fI();
		num = 1992049402;
		goto IL_000a;
	}

	public static void _gl()
	{
		_dA = true;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static int _Of(string P_0, Action<string> P_1)
	{
		if (P_1 != null)
		{
			goto IL_0006;
		}
		Action<string> action = delegate
		{
		};
		goto IL_00d8;
		IL_00d8:
		Action<string> action2 = action;
		string text = default;
		int num;
		int num2;
		if (!_Rk(P_0, out text))
		{
			num = 577257479;
			num2 = num;
		}
		else
		{
			num = 14963566;
			num2 = num;
		}
		goto IL_000b;
		IL_00f7:
		int num3 = _nb();
		action2("[文字] 已关闭登录器 " + num3 + " 个，等待文件释放...");
		try
		{
			Thread.Sleep(800);
		}
		catch
		{
		}
		if (_IM())
		{
			goto IL_0134;
		}
		goto IL_017c;
		IL_0134:
		int num4 = 1481755381;
		goto IL_0139;
		IL_0006:
		num = 1964390341;
		goto IL_000b;
		IL_000b:
		while (true)
		{
			uint num5;
			switch ((num5 = (uint)(num ^ 0x11A8188B)) % 8)
			{
			case 2u:
				break;
			case 3u:
				return 15;
			case 4u:
				action2("文字计划不可用: " + text);
				return 14;
			case 0u:
				action2("游戏正在运行 —— 先完全退出游戏，再切换文字。");
				num = 814615672;
				continue;
			case 5u:
				goto IL_0089;
			case 7u:
				goto IL_00a4;
			case 6u:
				goto IL_00b8;
			default:
				goto IL_00f7;
			}
			break;
			IL_00a4:
			if (_IM())
			{
				num = 250588466;
				continue;
			}
			goto IL_017c;
			IL_0089:
			int num6;
			if (!_7B())
			{
				num = 1696422108;
				num6 = num;
			}
			else
			{
				num = 1802984875;
				num6 = num;
			}
		}
		goto IL_0006;
		IL_0139:
		string text2 = default;
		string text4 = default;
		string directoryName = default;
		while (true)
		{
			uint num5;
			switch ((num5 = (uint)(num4 ^ 0x11A8188B)) % 7)
			{
			case 0u:
				break;
			case 4u:
				action2("登录器还没关掉，请手动关闭后再试。");
				num4 = 809033650;
				continue;
			case 3u:
				goto IL_017c;
			case 6u:
				return 14;
			case 5u:
				return 14;
			case 1u:
				action2("换文字失败: " + text2);
				num4 = 1923555667;
				continue;
			default:
				action2("文字: " + text2);
				try
				{
					string text3 = _DI();
					if (text3 != null)
					{
						while (true)
						{
							IL_0200:
							int num7 = 93432102;
							while (true)
							{
								object obj2;
								switch ((num5 = (uint)(num7 ^ 0x11A8188B)) % 6)
								{
								case 0u:
									break;
								default:
									goto end_IL_0205;
								case 2u:
								{
									int num8;
									int num9;
									if (text4 != null)
									{
										num8 = 1973555113;
										num9 = num8;
									}
									else
									{
										num8 = 1511384174;
										num9 = num8;
									}
									num7 = num8 ^ (int)(num5 * 1030997139);
									continue;
								}
								case 5u:
									obj2 = Path.GetDirectoryName(directoryName);
									goto IL_0257;
								case 4u:
									_ZF(text4, _0F(text4) ?? P_0, true);
									num7 = 618058226;
									continue;
								case 1u:
									directoryName = Path.GetDirectoryName(text3);
									if (directoryName == null)
									{
										obj2 = null;
										goto IL_0257;
									}
									num7 = (int)(num5 * 1994676895) ^ -45330223;
									continue;
								case 3u:
									goto end_IL_0205;
									IL_0257:
									text4 = (string)obj2;
									num7 = 1207052799;
									continue;
								}
								goto IL_0200;
								continue;
								end_IL_0205:
								break;
							}
							break;
						}
					}
				}
				catch
				{
				}
				action2("文字已写入，关闭登录器；下次启动游戏就会生效，不需要现在启动游戏。");
				return 0;
			}
			break;
		}
		goto IL_0134;
		IL_00b8:
		action = P_1;
		goto IL_00d8;
		IL_017c:
		int num10;
		if (_dk(P_0, out text2))
		{
			num4 = 91984760;
			num10 = num4;
		}
		else
		{
			num4 = 716106989;
			num10 = num4;
		}
		goto IL_0139;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static int _YI(string P_0, Action<string> P_1)
	{
		if (P_1 != null)
		{
			goto IL_0003;
		}
		Action<string> action = delegate
		{
		};
		goto IL_008e;
		IL_02b9:
		if (_7B())
		{
			goto IL_02c0;
		}
		goto IL_0316;
		IL_02c0:
		int num = 505480814;
		goto IL_02c5;
		IL_0541:
		Action<string> action2 = default;
		string text;
		action2("拉起登录器失败: " + text + "  (也可以双击桌面【无畏契约配音启动器】自己进)");
		goto IL_055e;
		IL_0003:
		int num2 = 779326538;
		goto IL_0008;
		IL_0008:
		string text4 = default;
		int num7 = default;
		string text3 = default;
		int num4 = default;
		string text2 = default;
		string text6 = default;
		while (true)
		{
			uint num3;
			switch ((num3 = (uint)(num2 ^ 0x70F4E9A3)) % 20)
			{
			case 9u:
				break;
			case 17u:
				goto IL_006e;
			case 1u:
				goto IL_0099;
			case 3u:
				action2("找不到游戏 Paks 目录");
				num2 = 1246532985;
				continue;
			case 6u:
				goto IL_00c5;
			case 14u:
				return 13;
			case 7u:
				text4 = _cd(P_0);
				num2 = 424791935;
				continue;
			case 5u:
				return 0;
			case 16u:
				num7 = _nb();
				num2 = ((int)num3 * -14884156) ^ -1611159129;
				continue;
			case 0u:
				action2("[原版图标] " + text3);
				num2 = 992537221;
				continue;
			case 8u:
			{
				int num8;
				int num9;
				if (text4 == null)
				{
					num8 = 1317984692;
					num9 = num8;
				}
				else
				{
					num8 = 1120658098;
					num9 = num8;
				}
				num2 = num8 ^ ((int)num3 * -975844480);
				continue;
			}
			case 11u:
				goto IL_0178;
			case 4u:
			{
				int num5;
				int num6;
				if (num4 > 0)
				{
					num5 = 660353979;
					num6 = num5;
				}
				else
				{
					num5 = 610054917;
					num6 = num5;
				}
				num2 = num5 ^ ((int)num3 * -1516261152);
				continue;
			}
			case 18u:
				action2("也没找到 app.asar, 请自己双击登录器。");
				return 3;
			case 10u:
				goto IL_01ee;
			case 19u:
				action2("拉起登录器失败: " + text2);
				return 14;
			case 13u:
				num4 = _fB(out text3);
				num2 = ((int)num3 * -1131896545) ^ 0x7B99B79C;
				continue;
			case 15u:
				action2("已拉起登录器: " + text2);
				num2 = 160099614;
				continue;
			case 2u:
				_dA = false;
				num2 = ((int)num3 * -1982134342) ^ -796673478;
				continue;
			default:
				goto IL_0288;
			}
			break;
			IL_0288:
			action2("[文字] 登录器已经在跑 (旧配置) —— 已关掉 " + num7 + " 个, 等会重新拉一个读新配置的。");
			try
			{
				Thread.Sleep(800);
			}
			catch
			{
			}
			goto IL_02b9;
			IL_01ee:
			string text5 = _zI(text6, out text2);
			int num10;
			if (text5 != null)
			{
				num2 = 620941536;
				num10 = num2;
			}
			else
			{
				num2 = 1418996448;
				num10 = num2;
			}
			continue;
			IL_00c5:
			string text7 = _vC();
			int num11;
			if (text7 == null)
			{
				num2 = 1923784080;
				num11 = num2;
			}
			else
			{
				num2 = 702166244;
				num11 = num2;
			}
			continue;
			IL_0099:
			if (_IM())
			{
				num2 = 852672139;
				continue;
			}
			goto IL_02b9;
			IL_0178:
			action2("文字语言还没定 (既没给参数, 记录里也没有) —— 这一趟只拉起登录器, 不换界面文字。");
			action2("  想连文字一起换: 先在工具里选【文字语言】点【切换文字】, 或 aclos_cli.exe --watch-text ko-KR");
			text6 = _DI();
			int num12;
			if (text6 == null)
			{
				num2 = 524752713;
				num12 = num2;
			}
			else
			{
				num2 = 960034349;
				num12 = num2;
			}
		}
		goto IL_0003;
		IL_02c5:
		string text9 = default;
		string text8 = default;
		while (true)
		{
			uint num3;
			switch ((num3 = (uint)(num ^ 0x70F4E9A3)) % 8)
			{
			case 6u:
				break;
			case 0u:
				action2("换文字失败: " + text9);
				num = 1666651807;
				continue;
			case 7u:
				goto IL_0316;
			case 1u:
				action2("文字: " + text9);
				num = 1256675888;
				continue;
			case 5u:
				action2("游戏正在运行 —— 先完全退出游戏，再切换文字。");
				return 15;
			case 3u:
				text8 = _DI();
				num = (int)(num3 * 755903535) ^ -1106302620;
				continue;
			case 4u:
				return 14;
			default:
				goto IL_039c;
			}
			break;
		}
		goto IL_02c0;
		IL_05f6:
		action2("没找到 app.asar, 请自己启动登录器。");
		int num13 = 1536363652;
		goto IL_0563;
		IL_006e:
		action = P_1;
		goto IL_008e;
		IL_0563:
		int num15 = default;
		int num14 = default;
		while (true)
		{
			uint num3;
			switch ((num3 = (uint)(num13 ^ 0x70F4E9A3)) % 11)
			{
			case 6u:
				break;
			case 8u:
				action2("已按你的要求停下 —— 文字已经写好, 下次进游戏就是这个语言。");
				num13 = 520944774;
				continue;
			case 0u:
				action2("  不登录/不点启动游戏, 工具会一直等; 最多等 30 分钟。");
				action2("  不想等就点工具里的【停止】。文字已经写好了, 不等也不会坏。");
				num13 = 357341169;
				continue;
			case 4u:
				num15 = 0;
				num13 = ((int)num3 * -1374119698) ^ -2100786829;
				continue;
			case 1u:
				goto IL_05f6;
			case 2u:
				goto IL_0626;
			case 3u:
				num14 = 0;
				num13 = (int)((num3 * 1949114813) ^ 0x3B83E54A);
				continue;
			case 10u:
				num13 = ((int)num3 * -1712553007) ^ 0x4821B506;
				continue;
			case 9u:
				goto IL_0662;
			default:
				return 0;
			case 7u:
				goto IL_07e9;
			}
			break;
			IL_0626:
			if (_dA)
			{
				num13 = 1483620332;
				continue;
			}
			try
			{
				Thread.Sleep(1000);
			}
			catch
			{
			}
			num14++;
			while (true)
			{
				int num16 = 63210225;
				while (true)
				{
					switch ((num3 = (uint)(num16 ^ 0x70F4E9A3)) % 4)
					{
					case 0u:
						break;
					case 2u:
						goto IL_06c3;
					case 1u:
						num15++;
						num16 = (int)(num3 * 722018888) ^ -1523045664;
						continue;
					default:
						goto end_IL_069c;
					}
					break;
					IL_06c3:
					if (!_7B())
					{
						num16 = ((int)num3 * -1445705082) ^ 0x6FA209EE;
						continue;
					}
					goto IL_07d1;
				}
				continue;
				end_IL_069c:
				break;
			}
			if (num15 % 2 == 0)
			{
				try
				{
					if (_bJ(out var text10))
					{
						while (true)
						{
							IL_0702:
							int num17 = 1023236622;
							while (true)
							{
								switch ((num3 = (uint)(num17 ^ 0x70F4E9A3)) % 4)
								{
								case 3u:
									break;
								default:
									goto end_IL_0707;
								case 1u:
								{
									int num18;
									if (!(text10 != "不需要补"))
									{
										num17 = 1550066593;
										num18 = num17;
									}
									else
									{
										num17 = 484255735;
										num18 = num17;
									}
									continue;
								}
								case 0u:
									action2("[文字] " + text10);
									num17 = 1550066593;
									continue;
								case 2u:
									goto end_IL_0707;
								}
								goto IL_0702;
								continue;
								end_IL_0707:
								break;
							}
							break;
						}
					}
				}
				catch
				{
				}
			}
			if (num14 % 60 == 0)
			{
				goto IL_0773;
			}
			goto IL_07e9;
			IL_07e9:
			if (num14 < 1800)
			{
				goto IL_0626;
			}
			int num19 = 1387695537;
			goto IL_0778;
			IL_0778:
			while (true)
			{
				string text11;
				int num20;
				switch ((num3 = (uint)(num19 ^ 0x70F4E9A3)) % 6)
				{
				case 0u:
					break;
				case 1u:
					action2("  已等 " + num14 / 60 + " 分钟, 还没看到游戏本体……");
					num19 = 993223708;
					continue;
				case 2u:
					goto IL_07d1;
				case 3u:
					goto IL_07e9;
				case 4u:
					action2("等了 30 分钟游戏也没起来 —— 这次就这样了 (文字已经写好, 以后进游戏也是这个语言)。");
					return 20;
				default:
					{
						action2("检测到游戏本体已启动 —— 再等 2 秒, 然后最后确认一遍。");
						try
						{
							Thread.Sleep(2000);
						}
						catch
						{
						}
						if (_bJ(out text11))
						{
							goto IL_0840;
						}
						goto IL_0883;
					}
					IL_0883:
					action2("完成: 界面文字 = " + text4 + " (没有常驻进程, 工具这就结束)。");
					num20 = 2063636497;
					goto IL_0845;
					IL_0845:
					while (true)
					{
						switch ((num3 = (uint)(num20 ^ 0x70F4E9A3)) % 4)
						{
						case 3u:
							break;
						case 1u:
							action2("最后确认: " + text11);
							num20 = 1167726083;
							continue;
						case 0u:
							goto IL_0883;
						default:
							return 0;
						}
						break;
					}
					goto IL_0840;
					IL_0840:
					num20 = 379627294;
					goto IL_0845;
				}
				break;
			}
			goto IL_0773;
			IL_0773:
			num19 = 1235210842;
			goto IL_0778;
			IL_07d1:
			int num21;
			if (!_7B())
			{
				num19 = 515435187;
				num21 = num19;
			}
			else
			{
				num19 = 500460902;
				num21 = num19;
			}
			goto IL_0778;
		}
		goto IL_055e;
		IL_039c:
		if (text8 == null)
		{
			goto IL_05f6;
		}
		try
		{
			string directoryName = Path.GetDirectoryName(text8);
			string text12 = default;
			while (true)
			{
				IL_03ac:
				int num22 = 1410866117;
				while (true)
				{
					uint num3;
					object obj5;
					int num25;
					switch ((num3 = (uint)(num22 ^ 0x70F4E9A3)) % 7)
					{
					case 2u:
						break;
					default:
						goto end_IL_03b1;
					case 3u:
						if (directoryName != null)
						{
							num22 = (int)((num3 * 204495545) ^ 0x149F2D19);
							continue;
						}
						obj5 = null;
						goto IL_041c;
					case 4u:
						_ZF(text12, _0F(text12) ?? text4, true);
						num22 = 723633935;
						continue;
					case 6u:
						obj5 = Path.GetDirectoryName(directoryName);
						goto IL_041c;
					case 1u:
					{
						int num23;
						int num24;
						if (!_yD(text12))
						{
							num23 = -2020562153;
							num24 = num23;
						}
						else
						{
							num23 = -260331092;
							num24 = num23;
						}
						num22 = num23 ^ ((int)num3 * -1036600202);
						continue;
					}
					case 5u:
						action2("[文字] 先关掉更新检查 —— 免得登录器把文字包下回来顶掉");
						num22 = 1108837766;
						continue;
					case 0u:
						goto end_IL_03b1;
						IL_041c:
						text12 = (string)obj5;
						if (text12 == null)
						{
							num22 = 1108837766;
							num25 = num22;
						}
						else
						{
							num22 = 1050439244;
							num25 = num22;
						}
						continue;
					}
					goto IL_03ac;
					continue;
					end_IL_03b1:
					break;
				}
				break;
			}
		}
		catch
		{
		}
		string text13 = _zI(text8, out text);
		while (true)
		{
			int num26 = 467468441;
			while (true)
			{
				uint num3;
				switch ((num3 = (uint)(num26 ^ 0x70F4E9A3)) % 3)
				{
				case 2u:
					break;
				case 1u:
					goto IL_04a7;
				default:
					goto end_IL_0484;
				}
				break;
				IL_04a7:
				if (text13 != null)
				{
					num26 = ((int)num3 * -1937704137) ^ 0x36BB9D81;
					continue;
				}
				goto IL_0541;
			}
			continue;
			end_IL_0484:
			break;
		}
		action2("已拉起登录器: " + text);
		try
		{
			Action action3 = _6G;
			while (true)
			{
				IL_04da:
				int num27 = 1053004057;
				while (true)
				{
					uint num3;
					switch ((num3 = (uint)(num27 ^ 0x70F4E9A3)) % 4)
					{
					case 3u:
						break;
					default:
						goto end_IL_04df;
					case 2u:
					{
						int num28;
						int num29;
						if (action3 != null)
						{
							num28 = -707568428;
							num29 = num28;
						}
						else
						{
							num28 = -1340228207;
							num29 = num28;
						}
						num27 = num28 ^ (int)(num3 * 921595681);
						continue;
					}
					case 1u:
						action3();
						num27 = ((int)num3 * -1998558161) ^ 0x32D19D88;
						continue;
					case 0u:
						goto end_IL_04df;
					}
					goto IL_04da;
					continue;
					end_IL_04df:
					break;
				}
				break;
			}
		}
		catch
		{
		}
		goto IL_0662;
		IL_0662:
		action2("");
		action2("现在等 VALORANT 游戏本体启动 —— 请先在登录器登录账号, 再点【启动游戏】。");
		num13 = 1374591306;
		goto IL_0563;
		IL_0316:
		int num30;
		if (_dk(text4, out text9))
		{
			num = 1074977818;
			num30 = num;
		}
		else
		{
			num = 1303458195;
			num30 = num;
		}
		goto IL_02c5;
		IL_008e:
		action2 = action;
		num2 = 1306997677;
		goto IL_0008;
		IL_055e:
		num13 = 1654293057;
		goto IL_0563;
	}

	public static bool _3B(string P_0)
	{
		try
		{
			return (File.GetAttributes(P_0) & FileAttributes.ReadOnly) != 0;
		}
		catch
		{
			return false;
		}
	}

	public static bool _KD(string P_0, bool P_1)
	{
		bool result = default;
		try
		{
			FileAttributes attributes = File.GetAttributes(P_0);
			FileAttributes fileAttributes = default;
			while (true)
			{
				IL_0007:
				int num = 2142408588;
				while (true)
				{
					uint num2;
					int num3;
					switch ((num2 = (uint)(num ^ 0x2930C7A)) % 6)
					{
					case 0u:
						break;
					case 4u:
						if (!P_1)
						{
							num = ((int)num2 * -1113868484) ^ -1238151369;
							continue;
						}
						num3 = (int)(attributes | FileAttributes.ReadOnly);
						goto IL_0083;
					case 2u:
						File.SetAttributes(P_0, fileAttributes);
						num = (int)((num2 * 443456948) ^ 0x60B93889);
						continue;
					case 1u:
					{
						int num4;
						int num5;
						if (fileAttributes != attributes)
						{
							num4 = -146118626;
							num5 = num4;
						}
						else
						{
							num4 = -546058905;
							num5 = num4;
						}
						num = num4 ^ (int)(num2 * 1985321222);
						continue;
					}
					case 5u:
						num3 = (int)(attributes & ~FileAttributes.ReadOnly);
						goto IL_0083;
					default:
						{
							result = _3B(P_0) == P_1;
							goto end_IL_000c;
						}
						IL_0083:
						fileAttributes = (FileAttributes)num3;
						num = 1627731323;
						continue;
					}
					goto IL_0007;
					continue;
					end_IL_000c:
					break;
				}
				break;
			}
		}
		catch
		{
			while (true)
			{
				IL_0098:
				int num6 = 1380643808;
				while (true)
				{
					uint num2;
					switch ((num2 = (uint)(num6 ^ 0x2930C7A)) % 3)
					{
					case 0u:
						break;
					default:
						goto end_IL_009d;
					case 1u:
						goto IL_00ba;
					case 2u:
						goto end_IL_009d;
					}
					goto IL_0098;
					IL_00ba:
					result = false;
					num6 = (int)(num2 * 750894133) ^ -1858443686;
					continue;
					end_IL_009d:
					break;
				}
				break;
			}
		}
		return result;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static bool _uG(string P_0, long P_1, out string P_2)
	{
		_KD(P_0, false);
		bool flag = _KD(P_0, true);
		P_2 = (flag ? "已置为只读: 任何进程都无法再改写 app.asar, 补丁不会再被启动器还原" : "[警告] 设置只读失败, 请以管理员身份运行本工具");
		return flag;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static bool _1D(string P_0, out string P_1)
	{
		if (_KD(P_0, false))
		{
			while (true)
			{
				uint num;
				switch ((num = 1171162981u) % 3)
				{
				case 0u:
					continue;
				case 1u:
					P_1 = "已解除只读, 现在可以重新打补丁了 (打完后记得再锁一次)";
					return true;
				}
				break;
			}
		}
		P_1 = "解除只读失败, 请以管理员身份运行本工具";
		return false;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static string _Qd()
	{
		try
		{
			return Path.Combine(_xD(), "aclos_target_lang.txt");
		}
		catch
		{
			return null;
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static string _Jm()
	{
		string result = default;
		try
		{
			result = Path.Combine(Path.GetDirectoryName(Application.ExecutablePath), "aclos_target_lang.txt");
		}
		catch
		{
			while (true)
			{
				IL_001b:
				int num = 1486902045;
				while (true)
				{
					uint num2;
					switch ((num2 = (uint)(num ^ 0x71359765)) % 3)
					{
					case 0u:
						break;
					default:
						goto end_IL_0020;
					case 2u:
						goto IL_003d;
					case 1u:
						goto end_IL_0020;
					}
					goto IL_001b;
					IL_003d:
					result = null;
					num = ((int)num2 * -827223712) ^ -1823274474;
					continue;
					end_IL_0020:
					break;
				}
				break;
			}
		}
		return result;
	}

	public static void _Ne(string P_0)
	{
		try
		{
			string text = _Qd();
			while (true)
			{
				int num = -1993703402;
				while (true)
				{
					uint num2;
					switch ((num2 = (uint)(num ^ -861162018)) % 3)
					{
					case 0u:
						break;
					case 1u:
						if (text != null)
						{
							goto IL_002b;
						}
						goto IL_0047;
					default:
						{
							File.WriteAllText(text, P_0, new UTF8Encoding(encoderShouldEmitUTF8Identifier: false));
							goto IL_0047;
						}
						IL_0047:
						try
						{
							string text2 = _Jm();
							if (text2 == null)
							{
								return;
							}
							while (true)
							{
								int num3 = -1101085253;
								while (true)
								{
									switch ((num2 = (uint)(num3 ^ -861162018)) % 4)
									{
									case 3u:
										break;
									default:
										return;
									case 1u:
									{
										int num4;
										int num5;
										if (!File.Exists(text2))
										{
											num4 = 169456255;
											num5 = num4;
										}
										else
										{
											num4 = 1256655353;
											num5 = num4;
										}
										num3 = num4 ^ ((int)num2 * -210174923);
										continue;
									}
									case 2u:
										File.Delete(text2);
										num3 = (int)(num2 * 1370069667) ^ -1854074436;
										continue;
									case 0u:
										return;
									}
									break;
								}
							}
						}
						catch
						{
							return;
						}
					}
					break;
					IL_002b:
					num = (int)((num2 * 637883040) ^ 0xAF75DE9);
				}
			}
		}
		catch
		{
		}
	}

	public static string _Nc()
	{
		string result = default;
		try
		{
			string text = _Qd();
			if (text != null)
			{
				goto IL_000c;
			}
			goto IL_0106;
			IL_000c:
			int num = -2090363168;
			goto IL_0011;
			IL_0011:
			string text4 = default;
			string text3 = default;
			string text2 = default;
			while (true)
			{
				uint num2;
				switch ((num2 = (uint)(num ^ -1075229689)) % 10)
				{
				case 6u:
					break;
				case 0u:
					result = text4;
					num = (int)((num2 * 976704465) ^ 0x49CBA785);
					continue;
				case 4u:
					if (File.Exists(text3))
					{
						num = (int)((num2 * 463126861) ^ 0x2E75AAD8);
						continue;
					}
					goto IL_01a5;
				case 2u:
				{
					int num5;
					int num6;
					if (text4.Length > 0)
					{
						num5 = -353288195;
						num6 = num5;
					}
					else
					{
						num5 = -2024142194;
						num6 = num5;
					}
					num = num5 ^ (int)(num2 * 372024752);
					continue;
				}
				case 1u:
				{
					int num3;
					int num4;
					if (File.Exists(text))
					{
						num3 = -1865754917;
						num4 = num3;
					}
					else
					{
						num3 = -825809513;
						num4 = num3;
					}
					num = num3 ^ ((int)num2 * -235646305);
					continue;
				}
				case 7u:
					text4 = File.ReadAllText(text).Trim();
					num = (int)(num2 * 1401253253) ^ -1687824500;
					continue;
				case 5u:
					text2 = File.ReadAllText(text3).Trim();
					num = ((int)num2 * -228859029) ^ 0x4F0E690F;
					continue;
				case 3u:
					goto IL_0106;
				case 8u:
					goto end_IL_0000;
				default:
					goto IL_0134;
				}
				break;
			}
			goto IL_000c;
			IL_0134:
			if (text2.Length <= 0)
			{
				try
				{
					File.Delete(text3);
				}
				catch
				{
				}
				goto IL_01a5;
			}
			try
			{
				if (text != null)
				{
					while (true)
					{
						IL_0140:
						int num7 = -595554972;
						while (true)
						{
							uint num2;
							switch ((num2 = (uint)(num7 ^ -1075229689)) % 3)
							{
							case 2u:
								break;
							default:
								goto end_IL_0145;
							case 1u:
								goto IL_0163;
							case 0u:
								goto end_IL_0145;
							}
							goto IL_0140;
							IL_0163:
							File.WriteAllText(text, text2, new UTF8Encoding(encoderShouldEmitUTF8Identifier: false));
							num7 = ((int)num2 * -2115157281) ^ 0x65661BE9;
							continue;
							end_IL_0145:
							break;
						}
						break;
					}
				}
			}
			catch
			{
			}
			try
			{
				File.Delete(text3);
			}
			catch
			{
			}
			result = text2;
			goto end_IL_0000;
			IL_0106:
			text3 = _Jm();
			if (text3 != null)
			{
				num = -38676763;
				goto IL_0011;
			}
			goto IL_01a5;
			end_IL_0000:;
		}
		catch
		{
			goto IL_01a5;
		}
		return result;
		IL_01a5:
		return null;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static string _Sj(string P_0)
	{
		string result = default;
		try
		{
			string directoryName = Path.GetDirectoryName(P_0);
			string[] array = default;
			string directoryName2 = default;
			string[] files = default;
			int num3 = default;
			string[] array2 = default;
			int num5 = default;
			string text = default;
			while (true)
			{
				IL_0007:
				int num = -1689408984;
				while (true)
				{
					uint num2;
					switch ((num2 = (uint)(num ^ -704447940)) % 25)
					{
					case 11u:
						break;
					default:
						goto end_IL_000c;
					case 4u:
						num = ((int)num2 * -2005031575) ^ 0x5D11638E;
						continue;
					case 6u:
						array = new string[3];
						num = -1087843022;
						continue;
					case 1u:
						directoryName2 = Path.GetDirectoryName(directoryName);
						num = ((int)num2 * -166725809) ^ -1773091934;
						continue;
					case 15u:
						result = files[num3];
						goto IL_02d3;
					case 24u:
					{
						int num12;
						int num13;
						if (directoryName2 != null)
						{
							num12 = 583860308;
							num13 = num12;
						}
						else
						{
							num12 = 1679236097;
							num13 = num12;
						}
						num = num12 ^ (int)(num2 * 565754964);
						continue;
					}
					case 14u:
						num = (int)((num2 * 666255644) ^ 0xE8D61CB);
						continue;
					case 16u:
						array2 = array;
						num5 = 0;
						num = ((int)num2 * -876746301) ^ -1293205187;
						continue;
					case 7u:
					{
						int num6;
						int num7;
						if (Directory.Exists(directoryName2))
						{
							num6 = -1515954239;
							num7 = num6;
						}
						else
						{
							num6 = -2111920535;
							num7 = num6;
						}
						num = num6 ^ (int)(num2 * 1478712785);
						continue;
					}
					case 0u:
						text = Path.Combine(directoryName2, array2[num5]);
						num = -455224484;
						continue;
					case 19u:
						files = Directory.GetFiles(directoryName2, "*.exe");
						num = -245681583;
						continue;
					case 22u:
						result = null;
						num = -1771744629;
						continue;
					case 5u:
						result = text;
						num = (int)(num2 * 92914780) ^ -1474255800;
						continue;
					case 2u:
						num5++;
						num = -1371145977;
						continue;
					case 13u:
						array[0] = "无畏契约登录器.exe";
						num = -1506259951;
						continue;
					case 18u:
					{
						int num11;
						if (!Path.GetFileName(files[num3]).Contains("登录器"))
						{
							num = -1384839294;
							num11 = num;
						}
						else
						{
							num = -2023913817;
							num11 = num;
						}
						continue;
					}
					case 12u:
						num3 = 0;
						num = ((int)num2 * -674226372) ^ -713808912;
						continue;
					case 3u:
					{
						int num10;
						if (num5 < array2.Length)
						{
							num = -242864394;
							num10 = num;
						}
						else
						{
							num = -1811305826;
							num10 = num;
						}
						continue;
					}
					case 20u:
					{
						int num8;
						int num9;
						if (!File.Exists(text))
						{
							num8 = 1679202942;
							num9 = num8;
						}
						else
						{
							num8 = 1420913511;
							num9 = num8;
						}
						num = num8 ^ ((int)num2 * -679641973);
						continue;
					}
					case 10u:
						num3++;
						num = -550652722;
						continue;
					case 21u:
					{
						int num4;
						if (num3 >= files.Length)
						{
							num = -634489138;
							num4 = num;
						}
						else
						{
							num = -1266143978;
							num4 = num;
						}
						continue;
					}
					case 17u:
						array[1] = "ACLOS.exe";
						array[2] = "launcher.exe";
						num = -1563357184;
						continue;
					case 8u:
						goto end_IL_000c;
					case 9u:
					case 23u:
						goto IL_02d3;
					}
					goto IL_0007;
					continue;
					end_IL_000c:
					break;
				}
				break;
			}
		}
		catch
		{
		}
		return null;
		IL_02d3:
		return result;
	}

	public static string _Yh(string P_0)
	{
		string directoryName3 = default;
		try
		{
			string directoryName = Path.GetDirectoryName(P_0);
			while (true)
			{
				IL_0007:
				int num = 1261019776;
				while (true)
				{
					uint num2;
					switch ((num2 = (uint)(num ^ 0x3748A54D)) % 3)
					{
					case 2u:
						break;
					default:
						goto end_IL_000c;
					case 1u:
						goto IL_0029;
					case 0u:
						goto end_IL_000c;
					}
					goto IL_0007;
					IL_0029:
					string directoryName2 = Path.GetDirectoryName(directoryName);
					directoryName3 = Path.GetDirectoryName(directoryName2);
					num = ((int)num2 * -1903191613) ^ -1085239488;
					continue;
					end_IL_000c:
					break;
				}
				break;
			}
		}
		catch
		{
			goto IL_004b;
		}
		return directoryName3;
		IL_004b:
		return null;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static string _Gf(string P_0)
	{
		string text = _Yh(P_0);
		string text2 = default;
		while (true)
		{
			int num = -268842940;
			while (true)
			{
				uint num2;
				switch ((num2 = (uint)(num ^ -40605049)) % 7)
				{
				case 0u:
					break;
				case 3u:
					return null;
				case 6u:
					return null;
				case 4u:
				{
					int num5;
					int num6;
					if (File.Exists(text2))
					{
						num5 = -512938580;
						num6 = num5;
					}
					else
					{
						num5 = -1822347122;
						num6 = num5;
					}
					num = num5 ^ (int)(num2 * 197057680);
					continue;
				}
				case 5u:
					text2 = Path.Combine(text, "aclos-launcher.exe");
					num = -471468223;
					continue;
				case 1u:
				{
					int num3;
					int num4;
					if (text != null)
					{
						num3 = 1397681509;
						num4 = num3;
					}
					else
					{
						num3 = 1637841136;
						num4 = num3;
					}
					num = num3 ^ ((int)num2 * -544806779);
					continue;
				}
				default:
					return text2;
				}
				break;
			}
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static int _Ii()
	{
		string[] array = new string[10];
		string[] array2 = default;
		int num4 = default;
		while (true)
		{
			int num = -1847099778;
			while (true)
			{
				uint num2;
				switch ((num2 = (uint)(num ^ -1475488239)) % 9)
				{
				case 8u:
					break;
				case 2u:
					array[5] = "opera";
					num = -2068923315;
					continue;
				case 0u:
					array[6] = "360se";
					num = -636389600;
					continue;
				case 3u:
					array[0] = "msedge";
					array[1] = "chrome";
					array[2] = "firefox";
					num = -124716113;
					continue;
				case 6u:
					array[9] = "SogouExplorer";
					array2 = array;
					num = -1357997215;
					continue;
				case 7u:
					num4 = 0;
					num = (int)((num2 * 1056712707) ^ 0x61BD9C5B);
					continue;
				case 1u:
					array[3] = "iexplore";
					array[4] = "brave";
					num = -2080770803;
					continue;
				case 4u:
					array[7] = "360ChromeX";
					array[8] = "QQBrowser";
					num = -1621356712;
					continue;
				default:
				{
					int num3 = 0;
					while (true)
					{
						if (num3 < array2.Length)
						{
							try
							{
								num4 += Process.GetProcessesByName(array2[num3]).Length;
							}
							catch
							{
							}
							num3++;
							goto IL_011d;
						}
						int num5 = -1893455422;
						goto IL_0122;
						IL_0122:
						switch ((num2 = (uint)(num5 ^ -1475488239)) % 3)
						{
						case 2u:
							break;
						case 1u:
							continue;
						default:
							return num4;
						}
						goto IL_011d;
						IL_011d:
						num5 = -1766353702;
						goto IL_0122;
					}
				}
				}
				break;
			}
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static bool _om(out string P_0)
	{
		string text = "https://downval.bytes.tcdnos.com/aclos/release/2.13.1.393/VALORANT_CN_installer_v2.13.1.393.exe?mkey=lego_ztc&f=00&sche_type=7&cip=14.146.47.164&proto=https&tx_domain=down.val.qq.com&tx_path=%2Faclos%2F&tx_id=6c9382a8c8";
		bool result = default;
		while (true)
		{
			int num = -1898400379;
			while (true)
			{
				string text2;
				uint num2;
				string text3;
				string message;
				switch ((num2 = (uint)(num ^ -986600991)) % 3)
				{
				case 0u:
					break;
				case 1u:
					goto IL_002c;
				default:
					{
						text2 = null;
						text3 = null;
						try
						{
							ProcessStartInfo processStartInfo = new ProcessStartInfo();
							while (true)
							{
								IL_0049:
								int num3 = -1654869215;
								while (true)
								{
									switch ((num2 = (uint)(num3 ^ -986600991)) % 6)
									{
									case 5u:
										break;
									case 2u:
										processStartInfo.CreateNoWindow = true;
										processStartInfo.WindowStyle = ProcessWindowStyle.Hidden;
										num3 = (int)(num2 * 2033561922) ^ -1543754674;
										continue;
									case 1u:
										processStartInfo.UseShellExecute = false;
										num3 = (int)((num2 * 1905428817) ^ 0x69846536);
										continue;
									case 4u:
										processStartInfo.FileName = "cmd.exe";
										processStartInfo.Arguments = "/c start \"\" \"" + text + "\"";
										num3 = -1983211654;
										continue;
									case 3u:
										Process.Start(processStartInfo);
										num3 = ((int)num2 * -895475425) ^ 0x43BBD8CA;
										continue;
									default:
										P_0 = "已用浏览器打开 2.13.1.393 安装包下载地址 —— 下完直接双击安装, 装好再点【修改启动器】";
										result = true;
										goto end_IL_004e;
									}
									goto IL_0049;
									continue;
									end_IL_004e:
									break;
								}
								break;
							}
						}
						catch (Exception ex)
						{
							message = ex.Message;
							goto IL_0122;
						}
						goto IL_029b;
					}
					IL_0122:
					try
					{
						ProcessStartInfo processStartInfo2 = new ProcessStartInfo();
						processStartInfo2.FileName = "rundll32.exe";
						processStartInfo2.Arguments = "url.dll,FileProtocolHandler " + text;
						while (true)
						{
							IL_014d:
							int num4 = -1678201592;
							while (true)
							{
								switch ((num2 = (uint)(num4 ^ -986600991)) % 3)
								{
								case 0u:
									break;
								default:
									goto end_IL_0152;
								case 1u:
									goto IL_0170;
								case 2u:
									goto end_IL_0152;
								}
								goto IL_014d;
								IL_0170:
								processStartInfo2.UseShellExecute = false;
								processStartInfo2.CreateNoWindow = true;
								Process.Start(processStartInfo2);
								P_0 = "已用浏览器打开 2.13.1.393 安装包下载地址 —— 下完直接双击安装, 装好再点【修改启动器】";
								result = true;
								num4 = -1476963321;
								continue;
								end_IL_0152:
								break;
							}
							break;
						}
					}
					catch (Exception ex2)
					{
						text2 = ex2.Message;
						goto IL_01ad;
					}
					goto IL_029b;
					IL_01ad:
					try
					{
						ProcessStartInfo processStartInfo3 = new ProcessStartInfo();
						processStartInfo3.FileName = text;
						while (true)
						{
							IL_01bc:
							int num5 = -589596159;
							while (true)
							{
								switch ((num2 = (uint)(num5 ^ -986600991)) % 5)
								{
								case 3u:
									break;
								case 4u:
									processStartInfo3.UseShellExecute = true;
									num5 = ((int)num2 * -2127401587) ^ 0x63B840E5;
									continue;
								case 0u:
									P_0 = "已用浏览器打开 2.13.1.393 安装包下载地址 —— 下完直接双击安装, 装好再点【修改启动器】";
									num5 = -930281224;
									continue;
								case 1u:
									Process.Start(processStartInfo3);
									num5 = ((int)num2 * -1817807498) ^ -270347898;
									continue;
								default:
									result = true;
									goto end_IL_01c1;
								}
								goto IL_01bc;
								continue;
								end_IL_01c1:
								break;
							}
							break;
						}
					}
					catch (Exception ex3)
					{
						text3 = ex3.Message;
						goto IL_0239;
					}
					goto IL_029b;
					IL_029b:
					return result;
					IL_0239:
					try
					{
						Clipboard.SetText(text);
					}
					catch
					{
					}
					P_0 = "自动打开浏览器失败 (" + message + " / " + text2 + " / " + text3 + ") —— 地址已经复制到剪贴板, 粘贴到浏览器就能下载: " + text;
					return false;
				}
				break;
				IL_002c:
				message = null;
				num = (int)(num2 * 1921772178) ^ -551586348;
			}
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static string _Xd(string P_0)
	{
		List<string> list = new List<string>();
		string text = _vC();
		string text2 = default;
		string directoryName = default;
		string text4 = default;
		while (true)
		{
			int num = -971868604;
			while (true)
			{
				uint num2;
				switch ((num2 = (uint)(num ^ -167727465)) % 14)
				{
				case 4u:
					break;
				case 5u:
				{
					text2 = _8k();
					int num10;
					if (text2 == null)
					{
						num = -110397276;
						num10 = num;
					}
					else
					{
						num = -99215350;
						num10 = num;
					}
					continue;
				}
				case 12u:
				{
					int num8;
					int num9;
					if (File.Exists(_7c(directoryName)))
					{
						num8 = 446488138;
						num9 = num8;
					}
					else
					{
						num8 = 176294882;
						num9 = num8;
					}
					num = num8 ^ (int)(num2 * 1846083358);
					continue;
				}
				case 9u:
				{
					int num12;
					if (!_ML(P_0))
					{
						num = -124931061;
						num12 = num;
					}
					else
					{
						num = -391073288;
						num12 = num;
					}
					continue;
				}
				case 2u:
					text4 = _fI();
					num = ((int)num2 * -1066049755) ^ 0x52E1EBD9;
					continue;
				case 8u:
				{
					int num5;
					if (P_0 != null)
					{
						num = -2107423698;
						num5 = num;
					}
					else
					{
						num = -124931061;
						num5 = num;
					}
					continue;
				}
				case 7u:
				{
					string text3 = _vj(P_0);
					list.Add((text3 != null) ? ("app.asar: 会从备份拷回官方原版 (" + text3 + "), 并解开只读锁") : "app.asar: 没找到官方原版备份 (只会解开只读锁)");
					directoryName = Path.GetDirectoryName(Path.GetDirectoryName(P_0));
					int num11;
					if (directoryName == null)
					{
						num = -587459294;
						num11 = num;
					}
					else
					{
						num = -1250892745;
						num11 = num;
					}
					continue;
				}
				case 13u:
					list.Add("配置: 会删掉工具写的 " + Path.GetFileName(_7c(directoryName)));
					num = -587459294;
					continue;
				case 0u:
					list.Add("桌面图标: 会删掉工具建的 " + Path.GetFileName(text2));
					num = -110397276;
					continue;
				case 6u:
					list.Add((text4 == null) ? "游戏内文字: 官方中文原版, 不用动" : ("游戏内文字: 现在换成了 " + text4 + "  ->  删散表 + 把 Text 包放回 Paks"));
					num = -533574591;
					continue;
				case 11u:
				{
					int num6;
					int num7;
					if (text == null)
					{
						num6 = 146736978;
						num7 = num6;
					}
					else
					{
						num6 = 1850571634;
						num7 = num6;
					}
					num = num6 ^ ((int)num2 * -966501183);
					continue;
				}
				case 3u:
				{
					int num3;
					int num4;
					if (File.Exists(text2))
					{
						num3 = -684058288;
						num4 = num3;
					}
					else
					{
						num3 = -676152173;
						num4 = num3;
					}
					num = num3 ^ (int)(num2 * 792331235);
					continue;
				}
				case 1u:
					list.Add("防强更: 引导器已藏好, 会放回去 (放回后旧图标能强更到 2.17, 别点)");
					num = -124931061;
					continue;
				default:
					return string.Join("\r\n", list.ToArray());
				}
				break;
			}
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static bool _bL(string P_0, bool P_1, out string P_2)
	{
		List<string> list = new List<string>();
		List<string> list2 = default;
		string text9 = default;
		string text8 = default;
		string text2 = default;
		string path = default;
		string text3 = default;
		string text4 = default;
		string text7 = default;
		StringBuilder stringBuilder = default;
		int num20 = default;
		int num21 = default;
		while (true)
		{
			int num = -1605774583;
			while (true)
			{
				int num19;
				uint num2;
				switch ((num2 = (uint)(num ^ -1180525946)) % 16)
				{
				case 0u:
					break;
				case 4u:
					num = ((int)num2 * -2132590851) ^ 0x45CFA625;
					continue;
				case 15u:
					list2 = new List<string>();
					text9 = _vC();
					num = ((int)num2 * -1043368542) ^ -563389616;
					continue;
				case 8u:
				{
					int num26;
					int num27;
					if (text9 != null)
					{
						num26 = -922224928;
						num27 = num26;
					}
					else
					{
						num26 = -841683541;
						num27 = num26;
					}
					num = num26 ^ ((int)num2 * -511171384);
					continue;
				}
				case 11u:
					list.Add("游戏内文字: " + text8);
					num = -146351662;
					continue;
				case 1u:
					text2 = _vj(P_0);
					num = -947924877;
					continue;
				case 6u:
				{
					int num28;
					int num29;
					if (_fI() != null)
					{
						num28 = 1825597643;
						num29 = num28;
					}
					else
					{
						num28 = 2008717381;
						num29 = num28;
					}
					num = num28 ^ (int)(num2 * 1786900397);
					continue;
				}
				case 3u:
				{
					int num17;
					int num18;
					if (!_ud(out text8))
					{
						num17 = -176370331;
						num18 = num17;
					}
					else
					{
						num17 = -390887420;
						num18 = num17;
					}
					num = num17 ^ ((int)num2 * -630449965);
					continue;
				}
				case 7u:
				{
					int num16;
					if (P_0 != null)
					{
						num = -1825098166;
						num16 = num;
					}
					else
					{
						num = -1904721560;
						num16 = num;
					}
					continue;
				}
				case 14u:
					list2.Add("找不到 app.asar —— 只还原了游戏内文字");
					num = -2072894108;
					continue;
				case 10u:
					list2.Add("游戏内文字: " + text8);
					num = -1913640593;
					continue;
				case 12u:
				{
					int num24;
					int num25;
					if (File.Exists(P_0))
					{
						num24 = 1679906271;
						num25 = num24;
					}
					else
					{
						num24 = 81002704;
						num25 = num24;
					}
					num = num24 ^ (int)(num2 * 1622351322);
					continue;
				}
				case 9u:
					num = ((int)num2 * -237793371) ^ 0x3B77580C;
					continue;
				case 13u:
					list.Add("游戏内文字: 本来就是官方中文原版");
					num = -1230027743;
					continue;
				default:
				{
					string text = _oG(P_0);
					bool flag = _nf(text);
					try
					{
						_KD(P_0, false);
						while (true)
						{
							IL_01f5:
							int num3 = -1018452330;
							while (true)
							{
								int num8;
								switch ((num2 = (uint)(num3 ^ -1180525946)) % 7)
								{
								case 2u:
									break;
								case 3u:
									goto end_IL_01fa;
								case 6u:
								{
									int num4;
									int num5;
									if (flag)
									{
										num4 = 1207253848;
										num5 = num4;
									}
									else
									{
										num4 = 1484877661;
										num5 = num4;
									}
									num3 = num4 ^ (int)(num2 * 577958996);
									continue;
								}
								case 5u:
									if (File.Exists(text2))
									{
										num3 = -668436332;
										continue;
									}
									goto IL_032d;
								case 4u:
								{
									int num6;
									int num7;
									if (!File.Exists(text2))
									{
										num6 = 1015836532;
										num7 = num6;
									}
									else
									{
										num6 = 1107393197;
										num7 = num6;
									}
									num3 = num6 ^ ((int)num2 * -454813569);
									continue;
								}
								case 1u:
									list2.Add("app.asar: 当前启动器是 " + text + ", 备份里的 asar 是 2.13 那一版 —— 不还原 (硬拷回去登录器会打不开)。要回官方原版请重装对应版本的登录器。");
									num3 = -404399164;
									continue;
								default:
									{
										File.Copy(text2, P_0, overwrite: true);
										try
										{
											_KD(P_0, false);
										}
										catch
										{
										}
										list.Add("app.asar: 已从 " + Path.GetFileName(text2) + " 拷回官方原版, 只读锁已解开");
										goto IL_02f6;
									}
									IL_02fb:
									while (true)
									{
										switch ((num2 = (uint)(num8 ^ -1180525946)) % 4)
										{
										case 2u:
											break;
										default:
											goto end_IL_01fa;
										case 1u:
											num8 = ((int)num2 * -355122690) ^ 0x7C86A94;
											continue;
										case 3u:
											goto IL_032d;
										case 0u:
											goto end_IL_01fa;
										}
										break;
									}
									goto IL_02f6;
									IL_02f6:
									num8 = -1233901085;
									goto IL_02fb;
									IL_032d:
									list2.Add("app.asar: 没找到 .bak, 只解开了只读锁");
									num8 = -934032990;
									goto IL_02fb;
								}
								goto IL_01f5;
								continue;
								end_IL_01fa:
								break;
							}
							break;
						}
					}
					catch (Exception ex)
					{
						list2.Add("app.asar 还原失败: " + ex.Message + " (先把登录器窗口全关掉再点一次)");
					}
					try
					{
						string directoryName = Path.GetDirectoryName(Path.GetDirectoryName(P_0));
						if (directoryName != null)
						{
							while (true)
							{
								IL_037e:
								int num9 = -713776214;
								while (true)
								{
									switch ((num2 = (uint)(num9 ^ -1180525946)) % 7)
									{
									case 0u:
										break;
									default:
										goto end_IL_0383;
									case 6u:
										list.Add("配置: 本来就是官方状态 (没有工具写的 ini)");
										num9 = -907571649;
										continue;
									case 5u:
										list.Add("配置: 已删掉 " + Path.GetFileName(path) + " (启动器回到官方默认参数)");
										num9 = -1583240940;
										continue;
									case 1u:
										File.Delete(path);
										num9 = ((int)num2 * -2021063765) ^ 0x6F80828D;
										continue;
									case 2u:
										num9 = (int)(num2 * 295792880) ^ -1014647073;
										continue;
									case 3u:
									{
										path = _7c(directoryName);
										int num10;
										int num11;
										if (!File.Exists(path))
										{
											num10 = -40648774;
											num11 = num10;
										}
										else
										{
											num10 = -1464843118;
											num11 = num10;
										}
										num9 = num10 ^ ((int)num2 * -1466604581);
										continue;
									}
									case 4u:
										goto end_IL_0383;
									}
									goto IL_037e;
									continue;
									end_IL_0383:
									break;
								}
								break;
							}
						}
					}
					catch (Exception ex2)
					{
						list2.Add("删 ini 失败 (可忽略): " + ex2.Message);
					}
					_Ne("");
					while (true)
					{
						int num12 = -496453540;
						while (true)
						{
							switch ((num2 = (uint)(num12 ^ -1180525946)) % 9)
							{
							case 8u:
								break;
							case 5u:
								goto IL_04b7;
							case 6u:
								list2.Add("防强更: " + text3);
								num12 = -1145975415;
								continue;
							case 3u:
								text4 = _8k();
								num12 = -176901691;
								continue;
							case 7u:
								list.Add("防强更: " + text3);
								num12 = -1025212741;
								continue;
							case 2u:
								num12 = ((int)num2 * -2090500227) ^ 0x24597940;
								continue;
							case 1u:
							{
								int num13;
								int num14;
								if (!_od(P_0, out text3))
								{
									num13 = 158212535;
									num14 = num13;
								}
								else
								{
									num13 = 1191918365;
									num14 = num13;
								}
								num12 = num13 ^ (int)(num2 * 872346958);
								continue;
							}
							case 4u:
								goto IL_0550;
							default:
								goto IL_056a;
							}
							break;
							IL_056a:
							if (!File.Exists(text4))
							{
								goto end_IL_0478;
							}
							try
							{
								File.Delete(text4);
								list.Add("桌面图标: 已删掉工具建的 " + Path.GetFileName(text4));
							}
							catch (Exception ex3)
							{
								while (true)
								{
									IL_0598:
									int num15 = -722140031;
									while (true)
									{
										switch ((num2 = (uint)(num15 ^ -1180525946)) % 3)
										{
										case 0u:
											break;
										default:
											goto end_IL_059d;
										case 1u:
											goto IL_05bb;
										case 2u:
											goto end_IL_059d;
										}
										goto IL_0598;
										IL_05bb:
										list2.Add("删图标失败: " + ex3.Message);
										num15 = -540297847;
										continue;
										end_IL_059d:
										break;
									}
									break;
								}
							}
							goto end_IL_0478;
							IL_04b7:
							if (P_1)
							{
								num12 = (int)(num2 * 695878902) ^ -144193660;
								continue;
							}
							goto IL_067c;
							IL_0550:
							if (text4 == null)
							{
								goto end_IL_0478;
							}
							num12 = (int)((num2 * 1699100444) ^ 0x68D2D46C);
						}
						continue;
						end_IL_0478:
						break;
					}
					string text5 = _nB(out var text6);
					list.Add("桌面图标: " + ((text5 == null) ? text6 : text5));
					if (_gc(P_0, out text7))
					{
						goto IL_0611;
					}
					goto IL_072a;
				}
				case 2u:
					goto IL_0691;
					IL_067c:
					list.Add("桌面图标 + 防强更: 按你的选择保留, 没动");
					num19 = -884499220;
					goto IL_0616;
					IL_0616:
					while (true)
					{
						switch ((num2 = (uint)(num19 ^ -1180525946)) % 16)
						{
						case 6u:
							break;
						case 3u:
							num19 = ((int)num2 * -1025475439) ^ -798703732;
							continue;
						case 2u:
							goto IL_067c;
						case 10u:
							goto IL_0691;
						case 5u:
							list.Add("桌面图标: " + text7);
							num19 = -350074421;
							continue;
						case 7u:
							stringBuilder.Append("\r\n! " + list2[num20]);
							num20++;
							num19 = -162543393;
							continue;
						case 9u:
							goto IL_06ee;
						case 0u:
							goto IL_070c;
						case 4u:
							goto IL_072a;
						case 8u:
							num19 = ((int)num2 * -630137265) ^ -1213822178;
							continue;
						case 13u:
							list.Add("说明: 桌面图标已恢复成官方【无畏契约】,【" + _9C() + "】已删除。想继续用配音, 重新点一次【一键修改配音】(或【修改启动器】)就行。");
							num19 = -1993758520;
							continue;
						case 14u:
							num19 = ((int)num2 * -108304679) ^ 0x12524F2;
							continue;
						case 15u:
							num21 = 0;
							num19 = ((int)num2 * -286125472) ^ -718707954;
							continue;
						case 1u:
							stringBuilder.Append(((num21 == 0) ? "" : "\r\n") + list[num21]);
							num21++;
							num19 = -1853225146;
							continue;
						case 12u:
							num20 = 0;
							num19 = ((int)num2 * -269387675) ^ 0x475D8479;
							continue;
						default:
							P_2 = stringBuilder.ToString();
							return list2.Count == 0;
						}
						break;
						IL_070c:
						int num22;
						if (num21 < list.Count)
						{
							num19 = -1462902041;
							num22 = num19;
						}
						else
						{
							num19 = -344030550;
							num22 = num19;
						}
						continue;
						IL_06ee:
						int num23;
						if (num20 < list2.Count)
						{
							num19 = -605202655;
							num23 = num19;
						}
						else
						{
							num19 = -399731667;
							num23 = num19;
						}
					}
					goto IL_0611;
					IL_072a:
					list2.Add("桌面图标: " + text7);
					num19 = -350074421;
					goto IL_0616;
					IL_0691:
					stringBuilder = new StringBuilder();
					num19 = -46886119;
					goto IL_0616;
					IL_0611:
					num19 = -1074259677;
					goto IL_0616;
				}
				break;
			}
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static string _wk(string P_0)
	{
		string text = _Gf(P_0);
		string text2 = default;
		while (true)
		{
			int num = 1788047333;
			while (true)
			{
				uint num2;
				switch ((num2 = (uint)(num ^ 0x79B8D2D2)) % 6)
				{
				case 0u:
					break;
				case 1u:
					return null;
				case 2u:
					return text + ".replacer-off";
				case 5u:
				{
					text2 = _Yh(P_0);
					int num5;
					if (text2 != null)
					{
						num = 330937586;
						num5 = num;
					}
					else
					{
						num = 195462869;
						num5 = num;
					}
					continue;
				}
				case 3u:
				{
					int num3;
					int num4;
					if (text == null)
					{
						num3 = 1519964859;
						num4 = num3;
					}
					else
					{
						num3 = 697438076;
						num4 = num3;
					}
					num = num3 ^ ((int)num2 * -1643927466);
					continue;
				}
				default:
					return Path.Combine(text2, "aclos-launcher.exe.replacer-off");
				}
				break;
			}
		}
	}

	public static bool _ML(string P_0)
	{
		string text = _wk(P_0);
		while (true)
		{
			int num = -1798266381;
			while (true)
			{
				uint num2;
				switch ((num2 = (uint)(num ^ -620074457)) % 5)
				{
				case 0u:
					break;
				case 2u:
				{
					int num5;
					int num6;
					if (_Gf(P_0) != null)
					{
						num5 = -1958448781;
						num6 = num5;
					}
					else
					{
						num5 = -1321770457;
						num6 = num5;
					}
					num = num5 ^ (int)(num2 * 1666054564);
					continue;
				}
				case 1u:
					return File.Exists(text);
				case 4u:
				{
					int num3;
					int num4;
					if (text != null)
					{
						num3 = 1096737992;
						num4 = num3;
					}
					else
					{
						num3 = 1962870083;
						num4 = num3;
					}
					num = num3 ^ (int)(num2 * 1494702998);
					continue;
				}
				default:
					return false;
				}
				break;
			}
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static bool _bF(string P_0, out string P_1)
	{
		P_1 = null;
		string text = _Gf(P_0);
		string text2 = default;
		string text5 = default;
		bool result = default;
		while (true)
		{
			int num = 944252702;
			while (true)
			{
				uint num2;
				switch ((num2 = (uint)(num ^ 0x439C2CDD)) % 9)
				{
				case 6u:
					break;
				case 3u:
				{
					_8l(P_0, true, out var text3);
					P_1 = "防强更早就开着了" + ((text3 == null) ? "" : (" (" + text3 + ")"));
					num = 518485667;
					continue;
				}
				case 7u:
					P_1 = "这一步不需要处理";
					num = 449449176;
					continue;
				case 8u:
				{
					int num5;
					int num6;
					if (text2 == null)
					{
						num5 = -2136019734;
						num6 = num5;
					}
					else
					{
						num5 = -376941882;
						num6 = num5;
					}
					num = num5 ^ ((int)num2 * -755874425);
					continue;
				}
				case 1u:
					if (text == null)
					{
						num = ((int)num2 * -2022520966) ^ -1170683828;
						continue;
					}
					try
					{
						string text4 = text + ".replacer-off";
						while (true)
						{
							IL_013b:
							int num7 = 2088091130;
							while (true)
							{
								switch ((num2 = (uint)(num7 ^ 0x439C2CDD)) % 8)
								{
								case 6u:
									break;
								default:
									goto end_IL_0140;
								case 4u:
									P_1 = "防强更已开启 (旧图标点了不会再强更到 2.17; 想还原: --boot-on)" + ((text5 == null) ? "" : ("; " + text5));
									num7 = 103658781;
									continue;
								case 1u:
									File.Delete(text4);
									num7 = (int)(num2 * 2013422366) ^ -1319565719;
									continue;
								case 0u:
									result = true;
									num7 = ((int)num2 * -418726098) ^ 0x4A82833E;
									continue;
								case 7u:
								{
									int num8;
									int num9;
									if (File.Exists(text4))
									{
										num8 = -1151353555;
										num9 = num8;
									}
									else
									{
										num8 = -27633266;
										num9 = num8;
									}
									num7 = num8 ^ (int)(num2 * 1665437199);
									continue;
								}
								case 5u:
									_8l(P_0, true, out text5);
									num7 = ((int)num2 * -1991870866) ^ -1405047665;
									continue;
								case 2u:
									File.Move(text, text4);
									num7 = 1938454864;
									continue;
								case 3u:
									goto end_IL_0140;
								}
								goto IL_013b;
								continue;
								end_IL_0140:
								break;
							}
							break;
						}
					}
					catch (Exception ex)
					{
						while (true)
						{
							IL_022b:
							int num10 = 522504121;
							while (true)
							{
								switch ((num2 = (uint)(num10 ^ 0x439C2CDD)) % 3)
								{
								case 0u:
									break;
								default:
									goto end_IL_0230;
								case 2u:
									goto IL_024e;
								case 1u:
									goto end_IL_0230;
								}
								goto IL_022b;
								IL_024e:
								P_1 = "操作失败: " + ex.Message;
								result = false;
								num10 = 965178146;
								continue;
								end_IL_0230:
								break;
							}
							break;
						}
					}
					return result;
				case 4u:
				{
					int num3;
					int num4;
					if (!File.Exists(text2))
					{
						num3 = 388010045;
						num4 = num3;
					}
					else
					{
						num3 = 839646277;
						num4 = num3;
					}
					num = num3 ^ (int)(num2 * 1275945335);
					continue;
				}
				case 2u:
					text2 = _wk(P_0);
					num = ((int)num2 * -767182794) ^ 0x38F636C0;
					continue;
				case 0u:
					return true;
				default:
					return true;
				}
				break;
			}
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static bool _od(string P_0, out string P_1)
	{
		P_1 = null;
		string text = default;
		string text3 = default;
		string text2 = default;
		string text4 = default;
		bool result = default;
		while (true)
		{
			int num = -1792105343;
			while (true)
			{
				object obj;
				uint num2;
				int num5;
				switch ((num2 = (uint)(num ^ -128630401)) % 8)
				{
				case 7u:
					break;
				case 6u:
					text = _wk(P_0);
					text3 = _Yh(P_0);
					if (text3 != null)
					{
						num = (int)((num2 * 939446406) ^ 0x6C9490CB);
						continue;
					}
					obj = null;
					goto IL_007c;
				case 1u:
					if (text2 == null)
					{
						num = -1128526636;
						continue;
					}
					try
					{
						if (File.Exists(text2))
						{
							goto IL_00f9;
						}
						goto IL_01a6;
						IL_00f9:
						int num6 = -467510565;
						goto IL_00fe;
						IL_00fe:
						while (true)
						{
							switch ((num2 = (uint)(num6 ^ -128630401)) % 7)
							{
							case 3u:
								break;
							default:
								goto end_IL_00ee;
							case 1u:
								P_1 = "已还原 (旧图标可能又会强更, 别点它)" + ((text4 == null) ? "" : ("; " + text4));
								num6 = -198612778;
								continue;
							case 5u:
								result = true;
								num6 = ((int)num2 * -622805456) ^ 0x44455509;
								continue;
							case 0u:
								_8l(P_0, false, out text4);
								num6 = (int)((num2 * 1737387090) ^ 0x48C225B4);
								continue;
							case 6u:
								File.Delete(text2);
								num6 = (int)(num2 * 1881997704) ^ -294589577;
								continue;
							case 4u:
								goto IL_01a6;
							case 2u:
								goto end_IL_00ee;
							}
							break;
						}
						goto IL_00f9;
						IL_01a6:
						File.Move(text, text2);
						num6 = -2049684812;
						goto IL_00fe;
						end_IL_00ee:;
					}
					catch (Exception ex)
					{
						while (true)
						{
							IL_01bb:
							int num7 = -1261184222;
							while (true)
							{
								switch ((num2 = (uint)(num7 ^ -128630401)) % 3)
								{
								case 2u:
									break;
								case 1u:
									goto IL_01de;
								default:
									result = false;
									goto end_IL_01c0;
								}
								goto IL_01bb;
								IL_01de:
								P_1 = "还原失败: " + ex.Message;
								num7 = -672700804;
								continue;
								end_IL_01c0:
								break;
							}
							break;
						}
					}
					return result;
				case 0u:
					obj = Path.Combine(text3, "aclos-launcher.exe");
					goto IL_007c;
				case 2u:
				{
					int num3;
					int num4;
					if (File.Exists(text))
					{
						num3 = -1442945402;
						num4 = num3;
					}
					else
					{
						num3 = -379853477;
						num4 = num3;
					}
					num = num3 ^ (int)(num2 * 1480782804);
					continue;
				}
				case 5u:
					return true;
				case 4u:
					P_1 = "现在就是原样, 不用还原";
					num = -524601990;
					continue;
				default:
					{
						P_1 = "找不到安装根目录, 还原失败";
						return false;
					}
					IL_007c:
					text2 = (string)obj;
					if (text != null)
					{
						num = -101105827;
						num5 = num;
					}
					else
					{
						num = -1173528717;
						num5 = num;
					}
					continue;
				}
				break;
			}
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static bool _nf(string P_0)
	{
		if (string.IsNullOrEmpty(P_0))
		{
			while (true)
			{
				uint num;
				switch ((num = 454384387u) % 3)
				{
				case 0u:
					continue;
				case 1u:
					return false;
				}
				break;
			}
		}
		return P_0.StartsWith("2.13.");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static string _nJ(string P_0)
	{
		string text = _oG(P_0);
		if (text == null)
		{
			goto IL_000a;
		}
		goto IL_0044;
		IL_000a:
		int num = 556855146;
		goto IL_000f;
		IL_000f:
		uint num2;
		switch ((num2 = (uint)(num ^ 0x60F078C2)) % 5)
		{
		case 4u:
			break;
		case 1u:
			return "版本检查: 未识别登录器版本 (可能没装好)";
		case 0u:
			goto IL_0044;
		case 2u:
			return "版本检查: " + text + "  (2.13, 换配音有效)";
		default:
			return "版本检查: " + text + "  ！！不是 2.13 —— 换配音不会生效, 要用 2.13.1.393 重装登录器";
		}
		goto IL_000a;
		IL_0044:
		int num3;
		if (_nf(text))
		{
			num = 911125326;
			num3 = num;
		}
		else
		{
			num = 1579995535;
			num3 = num;
		}
		goto IL_000f;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static string _xj(string P_0)
	{
		if (!_ML(P_0))
		{
			while (true)
			{
				uint num;
				switch ((num = 1252917611u) % 3)
				{
				case 0u:
					continue;
				case 2u:
					return "防强更: 未开启 —— 点【修改启动器】开启";
				}
				break;
			}
		}
		return "防强更: 已开启, 旧图标点了不会强更";
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static bool _8l(string P_0, bool P_1, out string P_2)
	{
		P_2 = null;
		bool result = default;
		try
		{
			RegistryKey registryKey = Registry.CurrentUser.OpenSubKey("Software\\Classes\\aclos\\shell\\open\\command", writable: true);
			try
			{
				if (registryKey == null)
				{
					goto IL_001d;
				}
				goto IL_022c;
				IL_001d:
				int num = -1911277089;
				goto IL_0022;
				IL_0022:
				string text = default;
				string text2 = default;
				string text3 = default;
				string text4 = default;
				string a = default;
				while (true)
				{
					uint num2;
					object obj;
					switch ((num2 = (uint)(num ^ -1666462028)) % 24)
					{
					case 9u:
						break;
					case 1u:
					{
						int num7;
						int num8;
						if (text == null)
						{
							num7 = 447349903;
							num8 = num7;
						}
						else
						{
							num7 = 739316474;
							num8 = num7;
						}
						num = num7 ^ (int)(num2 * 1051341416);
						continue;
					}
					case 22u:
						text2 = "\"" + text + "\" \"%1\"";
						num = -850308136;
						continue;
					case 4u:
					{
						int num9;
						int num10;
						if (File.Exists(text3))
						{
							num9 = -1955598639;
							num10 = num9;
						}
						else
						{
							num9 = -1801097792;
							num10 = num9;
						}
						num = num9 ^ ((int)num2 * -631643193);
						continue;
					}
					case 3u:
						P_2 = "找不到登录器本体, aclos:// 没改";
						num = -1276460650;
						continue;
					case 8u:
						obj = Path.Combine(text4, "aclos-launcher.exe");
						goto IL_0125;
					case 5u:
						result = true;
						goto end_IL_0017;
					case 20u:
						goto IL_014c;
					case 14u:
						text4 = _Yh(P_0);
						num = -1382541543;
						continue;
					case 17u:
						text2 = "\"" + text3 + "\" \"%1\"";
						num = -850308136;
						continue;
					case 12u:
						P_2 = "aclos:// 指向正常";
						num = -816849199;
						continue;
					case 18u:
						text = _Sj(P_0);
						num = ((int)num2 * -1945092655) ^ 0x2F59ED27;
						continue;
					case 19u:
						registryKey.SetValue(null, text2);
						P_2 = "aclos:// 已改指" + (P_1 ? "登录器本体" : "引导器");
						num = -2060479581;
						continue;
					case 10u:
						result = true;
						num = ((int)num2 * -166238424) ^ 0x1DDA0889;
						continue;
					case 11u:
						P_2 = "aclos:// 未注册, 跳过";
						num = -961463490;
						continue;
					case 16u:
						goto IL_022c;
					case 23u:
						result = false;
						goto end_IL_0017;
					case 0u:
						P_2 = "引导器还没放回去, aclos:// 没改";
						num = -1301129213;
						continue;
					case 2u:
						result = false;
						goto end_IL_0017;
					case 7u:
					{
						int num5;
						int num6;
						if (text3 != null)
						{
							num5 = 519866824;
							num6 = num5;
						}
						else
						{
							num5 = 698507236;
							num6 = num5;
						}
						num = num5 ^ ((int)num2 * -2012762248);
						continue;
					}
					case 21u:
						goto end_IL_0017;
					case 13u:
						if (text4 == null)
						{
							obj = null;
							goto IL_0125;
						}
						num = (int)((num2 * 2086620956) ^ 0x7C547350);
						continue;
					case 6u:
					{
						int num3;
						int num4;
						if (File.Exists(text))
						{
							num3 = 358590958;
							num4 = num3;
						}
						else
						{
							num3 = 28727523;
							num4 = num3;
						}
						num = num3 ^ (int)(num2 * 1911426646);
						continue;
					}
					default:
						{
							result = true;
							goto end_IL_0017;
						}
						IL_0125:
						text3 = (string)obj;
						num = -1911155093;
						continue;
					}
					break;
					IL_014c:
					int num11;
					if (!string.Equals(a, text2, StringComparison.OrdinalIgnoreCase))
					{
						num = -890955265;
						num11 = num;
					}
					else
					{
						num = -1359373552;
						num11 = num;
					}
				}
				goto IL_001d;
				IL_022c:
				a = registryKey.GetValue(null) as string;
				int num12;
				if (P_1)
				{
					num = -2007981538;
					num12 = num;
				}
				else
				{
					num = -1329452966;
					num12 = num;
				}
				goto IL_0022;
				end_IL_0017:;
			}
			finally
			{
				if (registryKey != null)
				{
					while (true)
					{
						IL_031d:
						int num13 = -38045549;
						while (true)
						{
							uint num2;
							switch ((num2 = (uint)(num13 ^ -1666462028)) % 3)
							{
							case 0u:
								break;
							default:
								goto end_IL_0322;
							case 1u:
								goto IL_0340;
							case 2u:
								goto end_IL_0322;
							}
							goto IL_031d;
							IL_0340:
							((IDisposable)registryKey).Dispose();
							num13 = (int)(num2 * 731652319) ^ -58290290;
							continue;
							end_IL_0322:
							break;
						}
						break;
					}
				}
			}
		}
		catch (Exception ex)
		{
			P_2 = "aclos:// 改不了: " + ex.Message;
			while (true)
			{
				IL_036f:
				int num14 = -1003383565;
				while (true)
				{
					uint num2;
					switch ((num2 = (uint)(num14 ^ -1666462028)) % 3)
					{
					case 0u:
						break;
					default:
						goto end_IL_0374;
					case 1u:
						goto IL_0392;
					case 2u:
						goto end_IL_0374;
					}
					goto IL_036f;
					IL_0392:
					result = false;
					num14 = (int)((num2 * 1739548695) ^ 0x711803BC);
					continue;
					end_IL_0374:
					break;
				}
				break;
			}
		}
		return result;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static bool _BL(string P_0, out string P_1)
	{
		P_1 = null;
		bool result = default;
		try
		{
			string text = _Sj(P_0);
			if (text != null)
			{
				goto IL_0010;
			}
			goto IL_00cc;
			IL_0010:
			int num = 916075058;
			goto IL_0015;
			IL_0015:
			bool flag = default;
			string text2 = default;
			Type typeFromProgID = default;
			object obj2 = default;
			string text4 = default;
			string text5 = default;
			while (true)
			{
				int num13;
				uint num2;
				switch ((num2 = (uint)(num ^ 0x2EAEED19)) % 11)
				{
				case 6u:
					break;
				case 3u:
					P_1 = "找不到桌面目录";
					num = 1162777270;
					continue;
				case 7u:
					flag = true;
					num = 211180843;
					continue;
				case 4u:
					P_1 = "系统没有 WScript.Shell";
					result = false;
					goto end_IL_0003;
				case 2u:
				{
					int num11;
					int num12;
					if (!File.Exists(text))
					{
						num11 = 903425645;
						num12 = num11;
					}
					else
					{
						num11 = 1673359262;
						num12 = num11;
					}
					num = num11 ^ ((int)num2 * -315667255);
					continue;
				}
				case 1u:
					goto IL_00af;
				case 10u:
					goto IL_00cc;
				case 0u:
					goto end_IL_0003;
				case 5u:
					result = false;
					goto end_IL_0003;
				case 8u:
					goto IL_0116;
				default:
					{
						if (File.Exists(text2))
						{
							try
							{
								object target = Activator.CreateInstance(typeFromProgID);
								while (true)
								{
									IL_0154:
									int num3 = 171717071;
									while (true)
									{
										switch ((num2 = (uint)(num3 ^ 0x2EAEED19)) % 4)
										{
										case 3u:
											break;
										default:
											goto end_IL_0159;
										case 2u:
											obj2 = typeFromProgID.InvokeMember("CreateShortcut", BindingFlags.InvokeMethod, null, target, new object[1] { text2 });
											num3 = 134377172;
											continue;
										case 1u:
										{
											object obj = obj2.GetType().InvokeMember("TargetPath", BindingFlags.GetProperty, null, obj2, null);
											flag = !string.Equals(Convert.ToString(obj), text, StringComparison.OrdinalIgnoreCase);
											num3 = 2120300425;
											continue;
										}
										case 0u:
											goto end_IL_0159;
										}
										goto IL_0154;
										continue;
										end_IL_0159:
										break;
									}
									break;
								}
							}
							catch
							{
								flag = true;
							}
						}
						if (!flag)
						{
							try
							{
								string text3 = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.CommonDesktopDirectory), _9C());
								while (true)
								{
									IL_0204:
									int num4 = 1848704418;
									while (true)
									{
										switch ((num2 = (uint)(num4 ^ 0x2EAEED19)) % 7)
										{
										case 4u:
											break;
										default:
											goto end_IL_0209;
										case 6u:
										{
											int num7;
											int num8;
											if (!File.Exists(text3))
											{
												num7 = 1933097435;
												num8 = num7;
											}
											else
											{
												num7 = 1636005089;
												num8 = num7;
											}
											num4 = num7 ^ (int)(num2 * 1528545337);
											continue;
										}
										case 0u:
											flag = true;
											num4 = ((int)num2 * -1322834730) ^ 0x7C1A4F22;
											continue;
										case 3u:
										{
											int num9;
											int num10;
											if (File.Exists(text4))
											{
												num9 = -1587660650;
												num10 = num9;
											}
											else
											{
												num9 = -1524050945;
												num10 = num9;
											}
											num4 = num9 ^ (int)(num2 * 1921204037);
											continue;
										}
										case 1u:
											text4 = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory), _9C());
											num4 = ((int)num2 * -421887609) ^ -1753884964;
											continue;
										case 5u:
										{
											int num5;
											int num6;
											if (string.Equals(text3, text4, StringComparison.OrdinalIgnoreCase))
											{
												num5 = -1667386226;
												num6 = num5;
											}
											else
											{
												num5 = -1984825516;
												num6 = num5;
											}
											num4 = num5 ^ ((int)num2 * -200450781);
											continue;
										}
										case 2u:
											goto end_IL_0209;
										}
										goto IL_0204;
										continue;
										end_IL_0209:
										break;
									}
									break;
								}
							}
							catch
							{
							}
						}
						if (flag)
						{
							goto IL_02ec;
						}
						goto IL_0330;
					}
					IL_0330:
					P_1 = "桌面图标正常";
					num13 = 520094291;
					goto IL_02f1;
					IL_02f1:
					while (true)
					{
						switch ((num2 = (uint)(num13 ^ 0x2EAEED19)) % 5)
						{
						case 2u:
							break;
						case 4u:
							_JM(P_0, out text5);
							num13 = (int)((num2 * 673500579) ^ 0x30CDB525);
							continue;
						case 3u:
							goto IL_0330;
						case 0u:
							P_1 = text5 ?? "桌面图标已重建";
							num13 = 520094291;
							continue;
						default:
							result = true;
							goto end_IL_0003;
						}
						break;
					}
					goto IL_02ec;
					IL_02ec:
					num13 = 1095352962;
					goto IL_02f1;
				}
				break;
				IL_0116:
				typeFromProgID = Type.GetTypeFromProgID("WScript.Shell");
				int num14;
				if (!(typeFromProgID == null))
				{
					num = 1158671351;
					num14 = num;
				}
				else
				{
					num = 1360920214;
					num14 = num;
				}
				continue;
				IL_00af:
				text2 = _8k();
				int num15;
				if (text2 == null)
				{
					num = 2041399614;
					num15 = num;
				}
				else
				{
					num = 1774709328;
					num15 = num;
				}
			}
			goto IL_0010;
			IL_00cc:
			P_1 = "没找到登录器本体, 跳过图标检查";
			result = false;
			num = 944860510;
			goto IL_0015;
			end_IL_0003:;
		}
		catch (Exception ex)
		{
			P_1 = "图标检查失败: " + ex.Message;
			result = false;
		}
		return result;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static string _WK()
	{
		string[] array = new string[11];
		string[] array2 = default;
		int num3 = default;
		string[] files = default;
		string result = default;
		while (true)
		{
			int num = 155591799;
			while (true)
			{
				uint num2;
				switch ((num2 = (uint)(num ^ 0x705069FE)) % 14)
				{
				case 0u:
					break;
				case 1u:
					array[0] = Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory);
					num = (int)((num2 * 1367093826) ^ 0x6825282D);
					continue;
				case 5u:
					array[1] = Environment.GetFolderPath(Environment.SpecialFolder.CommonDesktopDirectory);
					num = ((int)num2 * -118270611) ^ 0x680C9110;
					continue;
				case 12u:
					array[6] = "E:\\Downloads";
					num = 1737262476;
					continue;
				case 6u:
					array[3] = "D:\\下载";
					num = 267176891;
					continue;
				case 9u:
					array[4] = "E:\\下载";
					num = 567170677;
					continue;
				case 7u:
					array2 = array;
					num = (int)(num2 * 1721240950) ^ -1020026991;
					continue;
				case 4u:
					array[8] = "D:\\";
					array[9] = "E:\\";
					num = 1956935716;
					continue;
				case 2u:
					array[7] = "C:\\下载";
					num = 30835814;
					continue;
				case 3u:
					array[2] = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), "Downloads");
					num = 177482838;
					continue;
				case 8u:
					array[10] = "F:\\";
					num = 1359841563;
					continue;
				case 11u:
					array[5] = "D:\\Downloads";
					num = 183083244;
					continue;
				case 13u:
					num3 = 0;
					num = (int)(num2 * 1532517021) ^ -1852935349;
					continue;
				default:
					while (true)
					{
						if (num3 < array2.Length)
						{
							try
							{
								if (!string.IsNullOrEmpty(array2[num3]))
								{
									while (true)
									{
										IL_019c:
										int num4 = 855773013;
										while (true)
										{
											switch ((num2 = (uint)(num4 ^ 0x705069FE)) % 7)
											{
											case 4u:
												break;
											default:
												goto end_IL_01a1;
											case 5u:
											{
												int num6;
												int num7;
												if (!Directory.Exists(array2[num3]))
												{
													num6 = 1724987118;
													num7 = num6;
												}
												else
												{
													num6 = 23293691;
													num7 = num6;
												}
												num4 = num6 ^ (int)(num2 * 257948273);
												continue;
											}
											case 3u:
											{
												files = Directory.GetFiles(array2[num3], "VALORANT_CN_installer_v2.13.1*.exe");
												int num5;
												if (files.Length > 0)
												{
													num4 = 1377925732;
													num5 = num4;
												}
												else
												{
													num4 = 1801198025;
													num5 = num4;
												}
												continue;
											}
											case 0u:
												result = files[0];
												num4 = ((int)num2 * -985247775) ^ 0x6DC362DB;
												continue;
											case 6u:
												goto end_IL_01a1;
											case 1u:
												goto end_IL_01a1;
											case 2u:
												goto end_IL_0289;
											}
											goto IL_019c;
											continue;
											end_IL_01a1:
											break;
										}
										break;
									}
								}
							}
							catch
							{
							}
							num3++;
							goto IL_0262;
						}
						int num8 = 1514757836;
						goto IL_0267;
						IL_0267:
						switch ((num2 = (uint)(num8 ^ 0x705069FE)) % 4)
						{
						case 0u:
							break;
						case 1u:
							continue;
						case 2u:
							return null;
						default:
							goto end_IL_0289;
						}
						goto IL_0262;
						IL_0262:
						num8 = 414133939;
						goto IL_0267;
						continue;
						end_IL_0289:
						break;
					}
					return result;
				}
				break;
			}
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static string _zI(string P_0, out string P_1)
	{
		P_1 = null;
		string text = _Sj(P_0);
		int num5 = default;
		string folderPath = default;
		bool flag2 = default;
		string result = default;
		while (true)
		{
			int num = -1075932098;
			while (true)
			{
				uint num2;
				switch ((num2 = (uint)(num ^ -1878466003)) % 4)
				{
				case 0u:
					break;
				case 3u:
					if (text == null)
					{
						num = ((int)num2 * -1737562652) ^ -1592077061;
						continue;
					}
					try
					{
						ProcessStartInfo processStartInfo = new ProcessStartInfo();
						bool flag = false;
						try
						{
							WindowsIdentity current = WindowsIdentity.GetCurrent();
							try
							{
								flag = new WindowsPrincipal(current).IsInRole(WindowsBuiltInRole.Administrator);
							}
							finally
							{
								if (current != null)
								{
									while (true)
									{
										IL_007b:
										int num3 = -1154884619;
										while (true)
										{
											switch ((num2 = (uint)(num3 ^ -1878466003)) % 3)
											{
											case 2u:
												break;
											default:
												goto end_IL_0080;
											case 1u:
												goto IL_009e;
											case 0u:
												goto end_IL_0080;
											}
											goto IL_007b;
											IL_009e:
											((IDisposable)current).Dispose();
											num3 = (int)((num2 * 1177253351) ^ 0x7FB812FF);
											continue;
											end_IL_0080:
											break;
										}
										break;
									}
								}
							}
						}
						catch
						{
						}
						if (flag)
						{
							goto IL_00c0;
						}
						goto IL_0197;
						IL_0197:
						processStartInfo.FileName = text;
						int num4 = -791789436;
						goto IL_00c5;
						IL_00c0:
						num4 = -1720054364;
						goto IL_00c5;
						IL_00c5:
						while (true)
						{
							switch ((num2 = (uint)(num4 ^ -1878466003)) % 15)
							{
							case 0u:
								break;
							case 10u:
								goto IL_0117;
							case 3u:
								num5++;
								num4 = (int)(num2 * 179450863) ^ -1176147791;
								continue;
							case 12u:
								processStartInfo.UseShellExecute = true;
								Process.Start(processStartInfo);
								num4 = (int)((num2 * 984501661) ^ 0x413D1D6F);
								continue;
							case 8u:
								processStartInfo.WorkingDirectory = Path.GetDirectoryName(text);
								num4 = -1100931481;
								continue;
							case 4u:
								folderPath = Environment.GetFolderPath(Environment.SpecialFolder.Windows);
								num4 = ((int)num2 * -564130136) ^ -47857189;
								continue;
							case 7u:
								goto IL_0197;
							case 9u:
								flag2 = true;
								num4 = ((int)num2 * -243812376) ^ -478083843;
								continue;
							case 6u:
								num4 = ((int)num2 * -1652735141) ^ 0x57009D28;
								continue;
							case 13u:
								Thread.Sleep(200);
								num4 = -653674039;
								continue;
							case 1u:
								num4 = (int)((num2 * 1795933167) ^ 0x1DAE4E47);
								continue;
							case 5u:
								processStartInfo.FileName = Path.Combine(folderPath, "explorer.exe");
								processStartInfo.Arguments = "\"" + text + "\"";
								num4 = -1088731415;
								continue;
							case 14u:
								goto IL_0233;
							case 11u:
								flag2 = false;
								num5 = 0;
								num4 = (int)((num2 * 1881383467) ^ 0x7BF57E3B);
								continue;
							default:
								if (!flag2)
								{
									try
									{
										Process.Start(text);
									}
									catch
									{
									}
								}
								goto end_IL_0057;
							}
							break;
							IL_0233:
							int num6;
							if (!_IM())
							{
								num4 = -1463830036;
								num6 = num4;
							}
							else
							{
								num4 = -15927583;
								num6 = num4;
							}
							continue;
							IL_0117:
							int num7;
							if (num5 >= 30)
							{
								num4 = -555374563;
								num7 = num4;
							}
							else
							{
								num4 = -2002637482;
								num7 = num4;
							}
						}
						goto IL_00c0;
						end_IL_0057:;
					}
					catch (Exception ex)
					{
						while (true)
						{
							int num8 = -1012747716;
							while (true)
							{
								switch ((num2 = (uint)(num8 ^ -1878466003)) % 3)
								{
								case 0u:
									break;
								case 2u:
									goto IL_029e;
								default:
									return null;
								}
								break;
								IL_029e:
								P_1 = "拉起失败: " + ex.Message;
								num8 = -1870709622;
							}
						}
					}
					P_1 = text;
					while (true)
					{
						switch ((num2 = 320087734u) % 3)
						{
						case 2u:
							break;
						case 1u:
							return text;
						default:
							return result;
						}
					}
				case 2u:
					P_1 = "没找到登录器本体 (应该在 <安装目录>\\Launcher\\无畏契约登录器.exe)";
					num = -1487145988;
					continue;
				default:
					return null;
				}
				break;
			}
		}
	}

	public static int _fB(out string P_0)
	{
		return _VJ(false, out P_0);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static int _VJ(bool P_0, out string P_1)
	{
		List<string> list = new List<string>();
		P_1 = null;
		Type typeFromProgID = default;
		string text4 = default;
		string[] array = default;
		int num15 = default;
		List<string> list2 = default;
		string text6 = default;
		string text8 = default;
		int result = default;
		while (true)
		{
			int num = -1101630416;
			while (true)
			{
				uint num2;
				switch ((num2 = (uint)(num ^ -1654404359)) % 4)
				{
				case 3u:
					break;
				case 1u:
				{
					typeFromProgID = Type.GetTypeFromProgID("WScript.Shell");
					int num19;
					if (typeFromProgID == null)
					{
						num = -1946462919;
						num19 = num;
					}
					else
					{
						num = -1207052169;
						num19 = num;
					}
					continue;
				}
				case 0u:
					P_1 = "系统没有 WScript.Shell, 跳过图标清理";
					return 0;
				default:
				{
					object obj = null;
					try
					{
						obj = Activator.CreateInstance(typeFromProgID);
					}
					catch
					{
						return 0;
					}
					string text = _Ji();
					string text2 = _Qb();
					if (!P_0)
					{
						try
						{
							if (text != null)
							{
								while (true)
								{
									IL_0092:
									int num3 = -1393871162;
									while (true)
									{
										switch ((num2 = (uint)(num3 ^ -1654404359)) % 4)
										{
										case 0u:
											break;
										default:
											goto end_IL_0097;
										case 3u:
										{
											int num4;
											int num5;
											if (Directory.Exists(text))
											{
												num4 = -2070341319;
												num5 = num4;
											}
											else
											{
												num4 = -795895350;
												num5 = num4;
											}
											num3 = num4 ^ ((int)num2 * -599818898);
											continue;
										}
										case 1u:
											Directory.CreateDirectory(text);
											num3 = ((int)num2 * -543719465) ^ 0x46E1829C;
											continue;
										case 2u:
											goto end_IL_0097;
										}
										goto IL_0092;
										continue;
										end_IL_0097:
										break;
									}
									break;
								}
							}
						}
						catch
						{
						}
					}
					string text3 = _1H();
					while (true)
					{
						int num6 = -1423929357;
						while (true)
						{
							int num16;
							switch ((num2 = (uint)(num6 ^ -1654404359)) % 8)
							{
							case 7u:
								break;
							case 3u:
								text4 = array[num15];
								if (text4 != null)
								{
									num6 = -1390464668;
									continue;
								}
								goto IL_058a;
							case 5u:
								if (Directory.Exists(text4))
								{
									num6 = (int)((num2 * 756333287) ^ 0x22844F86);
									continue;
								}
								goto IL_058a;
							case 4u:
								list2 = new List<string>();
								num6 = ((int)num2 * -4918817) ^ -1349200675;
								continue;
							case 6u:
								num15 = 0;
								num6 = ((int)num2 * -1070996287) ^ 0x51A10E3E;
								continue;
							case 2u:
								array = _Tf();
								num6 = (int)(num2 * 177850784) ^ -2121432041;
								continue;
							default:
							{
								_Uh(text4, list2, text3, 3);
								using (List<string>.Enumerator enumerator = list2.GetEnumerator())
								{
									while (enumerator.MoveNext())
									{
										while (true)
										{
											string current = enumerator.Current;
											string fileName = Path.GetFileName(current);
											if (fileName.IndexOf("无畏", StringComparison.Ordinal) < 0)
											{
												break;
											}
											int num7 = -842096295;
											while (true)
											{
												switch ((num2 = (uint)(num7 ^ -1654404359)) % 12)
												{
												case 0u:
													num7 = -1715638468;
													continue;
												case 2u:
													break;
												case 4u:
													goto IL_0241;
												case 7u:
													goto IL_025e;
												case 8u:
													goto IL_0274;
												case 5u:
												{
													int num8;
													int num9;
													if (text3 != null)
													{
														num8 = -172471533;
														num9 = num8;
													}
													else
													{
														num8 = -847326039;
														num9 = num8;
													}
													num7 = num8 ^ ((int)num2 * -410037282);
													continue;
												}
												case 11u:
													goto IL_02b7;
												case 6u:
													goto IL_02d7;
												case 1u:
													goto IL_02fc;
												case 3u:
													goto IL_031d;
												case 9u:
													goto end_IL_01e7;
												default:
													goto IL_037c;
												}
												int num10;
												if (text == null)
												{
													num7 = -1769168482;
													num10 = num7;
												}
												else
												{
													num7 = -1697483616;
													num10 = num7;
												}
												continue;
												IL_037c:
												string text5 = null;
												try
												{
													object obj4 = typeFromProgID.InvokeMember("CreateShortcut", BindingFlags.InvokeMethod, null, obj, new object[1] { current });
													text5 = (string)obj4.GetType().InvokeMember("TargetPath", BindingFlags.GetProperty, null, obj4, null);
												}
												catch
												{
												}
												if (text5 == null)
												{
													goto end_IL_034a;
												}
												while (true)
												{
													int num11 = -2092454056;
													while (true)
													{
														switch ((num2 = (uint)(num11 ^ -1654404359)) % 4)
														{
														case 2u:
															break;
														case 1u:
															text6 = text5.Replace('/', '\\').ToLowerInvariant();
															num11 = (int)(num2 * 1407368572) ^ -1441710282;
															continue;
														case 3u:
															goto IL_041f;
														default:
															goto IL_043b;
														}
														break;
														IL_043b:
														list.Add(fileName + "  ->  " + text5);
														if (P_0)
														{
															goto end_IL_03d6;
														}
														try
														{
															string text7 = null;
															while (true)
															{
																IL_045b:
																int num12 = -142910020;
																while (true)
																{
																	switch ((num2 = (uint)(num12 ^ -1654404359)) % 6)
																	{
																	case 4u:
																		break;
																	case 5u:
																	{
																		int num13;
																		int num14;
																		if (text != null)
																		{
																			num13 = 1452405628;
																			num14 = num13;
																		}
																		else
																		{
																			num13 = 631467273;
																			num14 = num13;
																		}
																		num12 = num13 ^ (int)(num2 * 1764868009);
																		continue;
																	}
																	case 0u:
																		text7 = Path.Combine(text, Path.GetFileNameWithoutExtension(current) + "_" + _Tc(current) + ".lnk");
																		num12 = -691825239;
																		continue;
																	case 3u:
																		File.Delete(current);
																		if (text2 != null)
																		{
																			num12 = -296181682;
																			continue;
																		}
																		goto end_IL_0460;
																	case 2u:
																		File.Copy(current, text7, overwrite: true);
																		num12 = ((int)num2 * -2142430202) ^ 0x7AD0C164;
																		continue;
																	default:
																		if (text7 != null)
																		{
																			try
																			{
																				File.AppendAllText(text2, "DEL|" + current + "|" + text7 + "\r\n", new UTF8Encoding(encoderShouldEmitUTF8Identifier: false));
																			}
																			catch
																			{
																			}
																		}
																		goto end_IL_0460;
																	}
																	goto IL_045b;
																	continue;
																	end_IL_0460:
																	break;
																}
																break;
															}
														}
														catch
														{
														}
														goto end_IL_03d6;
														IL_041f:
														if (text6.IndexOf("\\aclos\\") < 0)
														{
															goto end_IL_03d6;
														}
														num11 = -1569225763;
													}
													continue;
													end_IL_03d6:
													break;
												}
												goto end_IL_034a;
												IL_0274:
												if (current.StartsWith(text3, StringComparison.OrdinalIgnoreCase))
												{
													goto end_IL_034a;
												}
												num7 = ((int)num2 * -1175026219) ^ -363031053;
												continue;
												IL_0241:
												if (fileName.IndexOf("卸载", StringComparison.Ordinal) >= 0)
												{
													goto end_IL_034a;
												}
												num7 = -1566705901;
												continue;
												IL_031d:
												text8 = current.Replace('/', '\\');
												if (text8.IndexOf("备份(别删", StringComparison.Ordinal) >= 0)
												{
													goto end_IL_034a;
												}
												num7 = -1897206822;
												continue;
												IL_025e:
												if (_Im(current))
												{
													goto end_IL_034a;
												}
												num7 = -519694802;
												continue;
												IL_02fc:
												if (current.StartsWith(text, StringComparison.OrdinalIgnoreCase))
												{
													goto end_IL_034a;
												}
												num7 = (int)((num2 * 141946752) ^ 0x6CDE21E);
												continue;
												IL_02b7:
												if (text8.IndexOf("\\桌面图标\\", StringComparison.Ordinal) >= 0)
												{
													goto end_IL_034a;
												}
												num7 = -1853539829;
												continue;
												IL_02d7:
												if (fileName.Equals(_9C(), StringComparison.OrdinalIgnoreCase))
												{
													goto end_IL_034a;
												}
												num7 = ((int)num2 * -1484696653) ^ -1041504330;
												continue;
												end_IL_01e7:
												break;
											}
											continue;
											end_IL_034a:
											break;
										}
									}
								}
								goto IL_058a;
							}
							case 1u:
								goto IL_0697;
								IL_0595:
								while (true)
								{
									switch ((num2 = (uint)(num16 ^ -1654404359)) % 8)
									{
									case 0u:
										break;
									case 1u:
										return list.Count;
									case 7u:
										P_1 = (P_0 ? "发现 " : "已清掉 ") + list.Count + " 个原版启动器图标: " + string.Join("; ", list.ToArray());
										num16 = -1522266352;
										continue;
									case 3u:
									{
										int num17;
										int num18;
										if (list.Count != 0)
										{
											num17 = 533404789;
											num18 = num17;
										}
										else
										{
											num17 = 115090828;
											num18 = num17;
										}
										num16 = num17 ^ (int)(num2 * 1116870537);
										continue;
									}
									case 4u:
										num16 = (int)(num2 * 1816979069) ^ -1980488908;
										continue;
									case 6u:
										P_1 = (P_0 ? "没有发现指向 ACLOS 的原版快捷方式" : "没有需要清理的原版启动器图标");
										num16 = -1615475955;
										continue;
									case 2u:
										goto IL_0697;
									default:
										return result;
									}
									break;
								}
								goto IL_0590;
								IL_0697:
								if (num15 < array.Length)
								{
									goto case 3u;
								}
								num16 = -44233350;
								goto IL_0595;
								IL_058a:
								num15++;
								goto IL_0590;
								IL_0590:
								num16 = -440224429;
								goto IL_0595;
							}
							break;
						}
					}
				}
				}
				break;
			}
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static string _Qb()
	{
		return Path.Combine(_Qk("桌面图标"), "图标记录.txt");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static string _ej()
	{
		string result = default;
		try
		{
			string text = Path.Combine(Path.Combine(_1H(), "备份(别删,还原要用)"), "桌面图标", "图标记录.txt");
			while (true)
			{
				IL_0028:
				int num = -1880875374;
				while (true)
				{
					uint num2;
					switch ((num2 = (uint)(num ^ -1698537010)) % 5)
					{
					case 0u:
						break;
					default:
						goto end_IL_002d;
					case 2u:
						result = text;
						num = (int)((num2 * 376912672) ^ 0x23212E69);
						continue;
					case 3u:
					{
						int num3;
						int num4;
						if (File.Exists(text))
						{
							num3 = 1405501069;
							num4 = num3;
						}
						else
						{
							num3 = 1594343674;
							num4 = num3;
						}
						num = num3 ^ ((int)num2 * -878473056);
						continue;
					}
					case 4u:
						goto end_IL_002d;
					case 1u:
						goto IL_0104;
					}
					goto IL_0028;
					continue;
					end_IL_002d:
					break;
				}
				break;
			}
		}
		catch
		{
		}
		string text2 = _nm();
		if (File.Exists(text2))
		{
			while (true)
			{
				uint num2;
				switch ((num2 = 1442731650u) % 4)
				{
				case 0u:
					break;
				case 2u:
					return text2;
				case 1u:
					goto end_IL_00ab;
				default:
					goto IL_0104;
				}
				continue;
				end_IL_00ab:
				break;
			}
		}
		return Path.Combine(_Qk("桌面图标"), "图标记录.txt");
		IL_0104:
		return result;
	}

	private static string[] _Tf()
	{
		List<string> list = new List<string>();
		try
		{
			list.Add(Environment.GetFolderPath(Environment.SpecialFolder.CommonDesktopDirectory));
		}
		catch
		{
		}
		try
		{
			list.Add(Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory));
		}
		catch
		{
		}
		try
		{
			list.Add(Environment.GetFolderPath(Environment.SpecialFolder.StartMenu));
		}
		catch
		{
		}
		try
		{
			list.Add(Environment.GetFolderPath(Environment.SpecialFolder.CommonStartMenu));
		}
		catch
		{
		}
		return list.ToArray();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static void _Yd(string P_0, List<string> P_1, int P_2)
	{
		if (P_0 == null)
		{
			return;
		}
		int num4 = default;
		string item = default;
		int num7 = default;
		string text = default;
		while (true)
		{
			int num = -1544104099;
			while (true)
			{
				uint num2;
				switch ((num2 = (uint)(num ^ -741379211)) % 3)
				{
				case 2u:
					break;
				default:
					return;
				case 1u:
					if (P_2 > 5)
					{
						goto IL_002a;
					}
					try
					{
						string[] files = Directory.GetFiles(P_0, "*.lnk");
						while (true)
						{
							IL_004a:
							int num3 = -341937108;
							while (true)
							{
								switch ((num2 = (uint)(num3 ^ -741379211)) % 8)
								{
								case 5u:
									break;
								default:
									goto end_IL_004f;
								case 1u:
									num4 = 0;
									num3 = (int)(num2 * 175362170) ^ -368743128;
									continue;
								case 6u:
									item = files[num4];
									num3 = -926018513;
									continue;
								case 7u:
									num3 = ((int)num2 * -107070962) ^ -608618505;
									continue;
								case 2u:
									P_1.Add(item);
									num3 = (int)((num2 * 1671830574) ^ 0x4FB8F132);
									continue;
								case 3u:
									num4++;
									num3 = (int)(num2 * 2039411781) ^ -965268958;
									continue;
								case 0u:
								{
									int num5;
									if (num4 >= files.Length)
									{
										num3 = -403905895;
										num5 = num3;
									}
									else
									{
										num3 = -1162469069;
										num5 = num3;
									}
									continue;
								}
								case 4u:
									goto end_IL_004f;
								}
								goto IL_004a;
								continue;
								end_IL_004f:
								break;
							}
							break;
						}
					}
					catch
					{
					}
					try
					{
						string[] directories = Directory.GetDirectories(P_0);
						while (true)
						{
							int num6 = -811137114;
							while (true)
							{
								switch ((num2 = (uint)(num6 ^ -741379211)) % 7)
								{
								case 0u:
									break;
								default:
									return;
								case 1u:
									num7 = 0;
									num6 = ((int)num2 * -1980745616) ^ 0x1D8FFA61;
									continue;
								case 3u:
									_Yd(text, P_1, P_2 + 1);
									num7++;
									num6 = (int)(num2 * 829503289) ^ -1754254754;
									continue;
								case 2u:
									text = directories[num7];
									num6 = -474392058;
									continue;
								case 6u:
									num6 = (int)((num2 * 854414021) ^ 0x7C2F6091);
									continue;
								case 4u:
								{
									int num8;
									if (num7 >= directories.Length)
									{
										num6 = -1942422817;
										num8 = num6;
									}
									else
									{
										num6 = -1860899834;
										num8 = num6;
									}
									continue;
								}
								case 5u:
									return;
								}
								break;
							}
						}
					}
					catch
					{
						return;
					}
				case 0u:
					return;
				}
				break;
				IL_002a:
				num = (int)(num2 * 1507867149) ^ -1527088820;
			}
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static string _ZD(string P_0, out string P_1)
	{
		P_1 = null;
		string text = _Sj(P_0);
		string text2 = _Gf(P_0);
		List<string> list4 = default;
		List<string> list3 = default;
		string text4 = default;
		List<string> list2 = default;
		string[] array3 = default;
		string[] array2 = default;
		int num8 = default;
		string[] array = default;
		int num6 = default;
		object target = default;
		string directoryName = default;
		string result = default;
		Type type = default;
		string text7 = default;
		string text8 = default;
		string text6 = default;
		while (true)
		{
			int num = -98179422;
			while (true)
			{
				List<string> list;
				string text3;
				StringBuilder stringBuilder;
				int num18;
				int num19;
				uint num2;
				switch ((num2 = (uint)(num ^ -450683016)) % 8)
				{
				case 7u:
					break;
				case 2u:
				{
					int num22;
					int num23;
					if (text == null)
					{
						num22 = 276641171;
						num23 = num22;
					}
					else
					{
						num22 = 332791558;
						num23 = num22;
					}
					num = num22 ^ (int)(num2 * 1726725469);
					continue;
				}
				case 6u:
					list4 = new List<string>();
					num = (int)(num2 * 951096290) ^ -1930516111;
					continue;
				case 0u:
					P_1 = "这一步不需要修正。";
					return null;
				case 3u:
					list3 = new List<string>();
					num = -1776913482;
					continue;
				case 1u:
					P_1 = "没找到登录器本体, 无法修正快捷方式。";
					return null;
				case 4u:
				{
					int num21;
					if (text2 != null)
					{
						num = -958135685;
						num21 = num;
					}
					else
					{
						num = -53594280;
						num21 = num;
					}
					continue;
				}
				default:
					{
						list = new List<string>();
						text3 = _Qb();
						try
						{
							Type typeFromProgID = Type.GetTypeFromProgID("WScript.Shell");
							while (true)
							{
								IL_00eb:
								int num3 = -235225717;
								while (true)
								{
									int num7;
									switch ((num2 = (uint)(num3 ^ -450683016)) % 13)
									{
									case 4u:
										break;
									case 9u:
										_Yd(text4, list2, 0);
										num3 = ((int)num2 * -1412099087) ^ 0x7155B79;
										continue;
									case 5u:
										if (Directory.Exists(text4))
										{
											num3 = ((int)num2 * -998114339) ^ -991067155;
											continue;
										}
										goto IL_05d8;
									case 2u:
										array3 = list2.ToArray();
										num3 = ((int)num2 * -244339822) ^ 0x192567E7;
										continue;
									case 1u:
										text4 = array2[num8];
										if (text4 != null)
										{
											num3 = -1144221349;
											continue;
										}
										goto IL_05d8;
									case 0u:
										array = array3;
										num6 = 0;
										goto IL_05b4;
									case 10u:
										target = Activator.CreateInstance(typeFromProgID);
										directoryName = Path.GetDirectoryName(text);
										array2 = _Tf();
										num8 = 0;
										num3 = -301298344;
										continue;
									case 12u:
										goto end_IL_00f0;
									case 6u:
									{
										int num4;
										int num5;
										if (!(typeFromProgID == null))
										{
											num4 = -1923625487;
											num5 = num4;
										}
										else
										{
											num4 = -1496441937;
											num5 = num4;
										}
										num3 = num4 ^ (int)(num2 * 297565036);
										continue;
									}
									case 3u:
										P_1 = "系统没有 WScript.Shell, 无法改快捷方式。";
										result = null;
										num3 = -2046069977;
										continue;
									case 7u:
										list2 = new List<string>();
										num3 = ((int)num2 * -1761716932) ^ -1961901836;
										continue;
									default:
									{
										string text5 = array[num6];
										try
										{
											object obj = typeFromProgID.InvokeMember("CreateShortcut", BindingFlags.InvokeMethod, null, target, new object[1] { text5 });
											while (true)
											{
												IL_02a0:
												int num9 = -1426857203;
												while (true)
												{
													switch ((num2 = (uint)(num9 ^ -450683016)) % 11)
													{
													case 9u:
														break;
													case 8u:
														type.InvokeMember("TargetPath", BindingFlags.SetProperty, null, obj, new object[1] { text });
														type.InvokeMember("WorkingDirectory", BindingFlags.SetProperty, null, obj, new object[1] { directoryName });
														num9 = -1984081008;
														continue;
													case 1u:
														text7 = type.InvokeMember("WorkingDirectory", BindingFlags.GetProperty, null, obj, null) as string;
														text8 = type.InvokeMember("IconLocation", BindingFlags.GetProperty, null, obj, null) as string;
														num9 = -2059696828;
														continue;
													case 2u:
														type.InvokeMember("Save", BindingFlags.InvokeMethod, null, obj, null);
														num9 = -1287294283;
														continue;
													case 7u:
													{
														int num10;
														int num11;
														if (text6.Equals(text2, StringComparison.OrdinalIgnoreCase))
														{
															num10 = 427769446;
															num11 = num10;
														}
														else
														{
															num10 = 1268746851;
															num11 = num10;
														}
														num9 = num10 ^ ((int)num2 * -1122516192);
														continue;
													}
													case 3u:
														goto end_IL_02a5;
													case 6u:
														goto end_IL_02a5;
													case 4u:
													{
														int num12;
														int num13;
														if (text6 == null)
														{
															num12 = 1020083365;
															num13 = num12;
														}
														else
														{
															num12 = 1037055482;
															num13 = num12;
														}
														num9 = num12 ^ ((int)num2 * -1242508787);
														continue;
													}
													case 5u:
													{
														int num14;
														int num15;
														if (obj == null)
														{
															num14 = 1667411321;
															num15 = num14;
														}
														else
														{
															num14 = 102217527;
															num15 = num14;
														}
														num9 = num14 ^ ((int)num2 * -78067517);
														continue;
													}
													case 0u:
														type = obj.GetType();
														text6 = type.InvokeMember("TargetPath", BindingFlags.GetProperty, null, obj, null) as string;
														num9 = -1628927834;
														continue;
													default:
														list3.Add(text5);
														list4.Add(text5 + "|" + text6 + "|" + (text7 ?? "") + "|" + (text8 ?? ""));
														if (text3 != null)
														{
															try
															{
																File.AppendAllText(text3, text5 + "|" + text6 + "|" + (text7 ?? "") + "|" + (text8 ?? "") + "\r\n", new UTF8Encoding(encoderShouldEmitUTF8Identifier: false));
															}
															catch
															{
															}
														}
														goto end_IL_02a5;
													}
													goto IL_02a0;
													continue;
													end_IL_02a5:
													break;
												}
												break;
											}
										}
										catch (Exception ex)
										{
											list.Add(Path.GetFileName(text5) + ": " + ex.Message);
										}
										num6++;
										goto IL_0589;
									}
									case 11u:
										goto IL_05c6;
										IL_05b4:
										if (num6 < array.Length)
										{
											goto default;
										}
										num7 = -2055165590;
										goto IL_058e;
										IL_0589:
										num7 = -1769382178;
										goto IL_058e;
										IL_05d8:
										num8++;
										num7 = -1183260344;
										goto IL_058e;
										IL_058e:
										switch ((num2 = (uint)(num7 ^ -450683016)) % 5)
										{
										case 3u:
											break;
										case 1u:
											goto IL_05b4;
										case 0u:
											goto IL_05c6;
										case 4u:
											goto IL_05d8;
										default:
											goto IL_0607;
										}
										goto IL_0589;
										IL_05c6:
										if (num8 < array2.Length)
										{
											goto case 1u;
										}
										num7 = -200440308;
										goto IL_058e;
									}
									goto IL_00eb;
									continue;
									end_IL_00f0:
									break;
								}
								break;
							}
						}
						catch (Exception ex2)
						{
							P_1 = "改快捷方式失败: " + ex2.Message;
							result = null;
						}
						goto IL_0819;
					}
					IL_0607:
					stringBuilder = new StringBuilder();
					stringBuilder.Append("修正了 " + list3.Count + " 个指向引导器的快捷方式, 现在都指向:\r\n  " + text);
					using (List<string>.Enumerator enumerator = list3.GetEnumerator())
					{
						while (true)
						{
							IL_06a9:
							int num16;
							int num17;
							if (enumerator.MoveNext())
							{
								num16 = -2145615122;
								num17 = num16;
							}
							else
							{
								num16 = -1202242859;
								num17 = num16;
							}
							while (true)
							{
								switch ((num2 = (uint)(num16 ^ -450683016)) % 4)
								{
								case 0u:
									num16 = -2145615122;
									continue;
								default:
									goto end_IL_0660;
								case 2u:
								{
									string current = enumerator.Current;
									stringBuilder.Append("\r\n  ✔ " + current);
									num16 = -179767025;
									continue;
								}
								case 3u:
									break;
								case 1u:
									goto end_IL_0660;
								}
								goto IL_06a9;
								continue;
								end_IL_0660:
								break;
							}
							break;
						}
					}
					if (list.Count > 0)
					{
						goto IL_06dd;
					}
					goto IL_0748;
					IL_0748:
					if (list4.Count > 0)
					{
						num18 = -1142095829;
						num19 = num18;
					}
					else
					{
						num18 = -2121481318;
						num19 = num18;
					}
					goto IL_06e2;
					IL_06e2:
					while (true)
					{
						switch ((num2 = (uint)(num18 ^ -450683016)) % 9)
						{
						case 8u:
							break;
						case 4u:
							return P_1;
						case 1u:
							goto IL_072f;
						case 0u:
							goto IL_0748;
						case 6u:
							stringBuilder.Append("\r\n  原样备份: " + text3 + " (可用 --undo-shortcuts 还原)");
							num18 = -2121481318;
							continue;
						case 7u:
							stringBuilder.Append("\r\n(没有发现指向引导器的快捷方式, 已经是好的)");
							num18 = -560101692;
							continue;
						case 5u:
							stringBuilder.Append("\r\n  失败 " + list.Count + " 个: " + string.Join("; ", list.ToArray()));
							num18 = -2057090393;
							continue;
						case 2u:
							P_1 = stringBuilder.ToString();
							num18 = -83379510;
							continue;
						default:
							goto IL_0819;
						}
						break;
						IL_072f:
						int num20;
						if (list3.Count == 0)
						{
							num18 = -1472057246;
							num20 = num18;
						}
						else
						{
							num18 = -560101692;
							num20 = num18;
						}
					}
					goto IL_06dd;
					IL_0819:
					return result;
					IL_06dd:
					num18 = -1335881500;
					goto IL_06e2;
				}
				break;
			}
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static string _nB(out string P_0)
	{
		P_0 = null;
		try
		{
			string text = _3I();
			if (text != null)
			{
				while (true)
				{
					IL_000c:
					int num = 299830002;
					while (true)
					{
						uint num2;
						switch ((num2 = (uint)(num ^ 0x69B80DDC)) % 4)
						{
						case 3u:
							break;
						default:
							goto end_IL_0011;
						case 2u:
						{
							int num3;
							int num4;
							if (!File.Exists(text))
							{
								num3 = 2082773842;
								num4 = num3;
							}
							else
							{
								num3 = 1221608867;
								num4 = num3;
							}
							num = num3 ^ (int)(num2 * 830835245);
							continue;
						}
						case 1u:
							File.Delete(text);
							num = ((int)num2 * -1994520910) ^ 0x10AB8946;
							continue;
						case 0u:
							goto end_IL_0011;
						}
						goto IL_000c;
						continue;
						end_IL_0011:
						break;
					}
					break;
				}
			}
		}
		catch
		{
		}
		string text2 = _ej();
		int num8 = default;
		string[] array2 = default;
		int num28 = default;
		string text3 = default;
		string directoryName = default;
		bool flag = default;
		string text4 = default;
		string result = default;
		while (true)
		{
			int num5 = 1783026155;
			while (true)
			{
				uint num2;
				switch ((num2 = (uint)(num5 ^ 0x69B80DDC)) % 6)
				{
				case 0u:
					break;
				case 1u:
				{
					int num32;
					int num33;
					if (text2 != null)
					{
						num32 = 884657827;
						num33 = num32;
					}
					else
					{
						num32 = 150412260;
						num33 = num32;
					}
					num5 = num32 ^ (int)(num2 * 1433327392);
					continue;
				}
				case 3u:
				{
					int num30;
					int num31;
					if (File.Exists(text2))
					{
						num30 = 179369643;
						num31 = num30;
					}
					else
					{
						num30 = 869591497;
						num31 = num30;
					}
					num5 = num30 ^ (int)(num2 * 161522195);
					continue;
				}
				case 2u:
					num8 = 0;
					num5 = 402235425;
					continue;
				case 4u:
					P_0 = "没有找到快捷方式备份, 无需还原。";
					return null;
				default:
					{
						List<string> list = new List<string>();
						try
						{
							Type typeFromProgID = Type.GetTypeFromProgID("WScript.Shell");
							object target = Activator.CreateInstance(typeFromProgID);
							string[] array = File.ReadAllLines(text2);
							while (true)
							{
								IL_0129:
								int num6 = 560577712;
								while (true)
								{
									int num27;
									switch ((num2 = (uint)(num6 ^ 0x69B80DDC)) % 5)
									{
									case 0u:
										break;
									case 2u:
										if (array2[0].Length != 0)
										{
											num6 = (int)(num2 * 1510720080) ^ -1576640194;
											continue;
										}
										goto IL_06b6;
									case 3u:
									{
										string text5 = array[num28];
										array2 = text5.Split('|');
										if (array2.Length >= 2)
										{
											num6 = 1741242511;
											continue;
										}
										goto IL_06b6;
									}
									case 1u:
										num28 = array.Length - 1;
										goto IL_06e3;
									default:
										{
											if (array2[0] == "DEL")
											{
												try
												{
													if (array2.Length <= 2)
													{
														goto IL_01e0;
													}
													object obj2 = array2[2];
													goto IL_0232;
													IL_0232:
													text3 = _lK((string)obj2);
													int num7 = 805136755;
													goto IL_01e5;
													IL_01e0:
													num7 = 1956234390;
													goto IL_01e5;
													IL_01e5:
													while (true)
													{
														switch ((num2 = (uint)(num7 ^ 0x69B80DDC)) % 12)
														{
														case 2u:
															break;
														default:
															goto end_IL_01d9;
														case 10u:
															goto IL_022b;
														case 0u:
														{
															int num13;
															int num14;
															if (!Directory.Exists(directoryName))
															{
																num13 = -516464000;
																num14 = num13;
															}
															else
															{
																num13 = -673866491;
																num14 = num13;
															}
															num7 = num13 ^ ((int)num2 * -1447582617);
															continue;
														}
														case 5u:
														{
															int num11;
															int num12;
															if (directoryName != null)
															{
																num11 = -1800398909;
																num12 = num11;
															}
															else
															{
																num11 = -1220489662;
																num12 = num11;
															}
															num7 = num11 ^ (int)(num2 * 43441855);
															continue;
														}
														case 4u:
															Directory.CreateDirectory(directoryName);
															num7 = (int)(num2 * 722717788) ^ -413346655;
															continue;
														case 3u:
														{
															int num9;
															int num10;
															if (text3 == null)
															{
																num9 = -1815379591;
																num10 = num9;
															}
															else
															{
																num9 = -889426296;
																num10 = num9;
															}
															num7 = num9 ^ ((int)num2 * -374628408);
															continue;
														}
														case 6u:
															num8++;
															num7 = (int)(num2 * 1042575071) ^ -19374955;
															continue;
														case 7u:
															num7 = (int)(num2 * 2082642206) ^ -1904484731;
															continue;
														case 8u:
															directoryName = Path.GetDirectoryName(array2[1]);
															num7 = ((int)num2 * -177467758) ^ 0x45C2DD39;
															continue;
														case 9u:
															list.Add(Path.GetFileName(array2[1]) + ": 备份文件不存在");
															num7 = 289155991;
															continue;
														case 1u:
															File.Copy(text3, array2[1], overwrite: true);
															num7 = 1200440398;
															continue;
														case 11u:
															goto end_IL_01d9;
														}
														break;
													}
													goto IL_01e0;
													IL_022b:
													obj2 = null;
													goto IL_0232;
													end_IL_01d9:;
												}
												catch (Exception ex)
												{
													while (true)
													{
														IL_034b:
														int num15 = 1131761605;
														while (true)
														{
															switch ((num2 = (uint)(num15 ^ 0x69B80DDC)) % 3)
															{
															case 0u:
																break;
															default:
																goto end_IL_0350;
															case 2u:
																goto IL_036e;
															case 1u:
																goto end_IL_0350;
															}
															goto IL_034b;
															IL_036e:
															list.Add(Path.GetFileName(array2[1]) + ": " + ex.Message);
															num15 = 1355346000;
															continue;
															end_IL_0350:
															break;
														}
														break;
													}
												}
											}
											else
											{
												try
												{
													if (array2.Length <= 1)
													{
														goto IL_03a4;
													}
													object obj3 = array2[1] ?? "";
													goto IL_03ee;
													IL_046d:
													if (flag)
													{
														try
														{
															if (File.Exists(array2[0]))
															{
																while (true)
																{
																	IL_047f:
																	int num16 = 1258467290;
																	while (true)
																	{
																		switch ((num2 = (uint)(num16 ^ 0x69B80DDC)) % 3)
																		{
																		case 0u:
																			break;
																		default:
																			goto end_IL_0484;
																		case 1u:
																			goto IL_04a2;
																		case 2u:
																			goto end_IL_0484;
																		}
																		goto IL_047f;
																		IL_04a2:
																		File.Delete(array2[0]);
																		num16 = (int)(num2 * 1227110712) ^ -2072585399;
																		continue;
																		end_IL_0484:
																		break;
																	}
																	break;
																}
															}
														}
														catch
														{
														}
													}
													else
													{
														while (true)
														{
															IL_058b:
															object obj5 = typeFromProgID.InvokeMember("CreateShortcut", BindingFlags.InvokeMethod, null, target, new object[1] { array2[0] });
															Type type = obj5.GetType();
															type.InvokeMember("TargetPath", BindingFlags.SetProperty, null, obj5, new object[1] { array2[1] });
															int num17 = 2091242830;
															while (true)
															{
																switch ((num2 = (uint)(num17 ^ 0x69B80DDC)) % 10)
																{
																case 5u:
																	num17 = 1504920442;
																	continue;
																default:
																	goto end_IL_04ca;
																case 9u:
																{
																	int num23;
																	int num24;
																	if (array2[2].Length <= 0)
																	{
																		num23 = 1945991798;
																		num24 = num23;
																	}
																	else
																	{
																		num23 = 1010293441;
																		num24 = num23;
																	}
																	num17 = num23 ^ ((int)num2 * -531114733);
																	continue;
																}
																case 7u:
																{
																	int num19;
																	int num20;
																	if (array2[3].Length > 0)
																	{
																		num19 = -1390847215;
																		num20 = num19;
																	}
																	else
																	{
																		num19 = -1991808016;
																		num20 = num19;
																	}
																	num17 = num19 ^ ((int)num2 * -2068018791);
																	continue;
																}
																case 6u:
																	type.InvokeMember("WorkingDirectory", BindingFlags.SetProperty, null, obj5, new object[1] { array2[2] });
																	num17 = 163806147;
																	continue;
																case 8u:
																	break;
																case 2u:
																{
																	int num21;
																	int num22;
																	if (array2.Length <= 2)
																	{
																		num21 = 1047518541;
																		num22 = num21;
																	}
																	else
																	{
																		num21 = 204989509;
																		num22 = num21;
																	}
																	num17 = num21 ^ (int)(num2 * 753181455);
																	continue;
																}
																case 3u:
																{
																	int num18;
																	if (array2.Length <= 3)
																	{
																		num17 = 7002023;
																		num18 = num17;
																	}
																	else
																	{
																		num17 = 1287685811;
																		num18 = num17;
																	}
																	continue;
																}
																case 0u:
																	type.InvokeMember("IconLocation", BindingFlags.SetProperty, null, obj5, new object[1] { array2[3] });
																	num17 = 7002023;
																	continue;
																case 1u:
																	type.InvokeMember("Save", BindingFlags.InvokeMethod, null, obj5, null);
																	num8++;
																	num17 = 1617693978;
																	continue;
																case 4u:
																	goto end_IL_04ca;
																}
																goto IL_058b;
																continue;
																end_IL_04ca:
																break;
															}
															break;
														}
													}
													goto end_IL_039d;
													IL_0461:
													int num25;
													flag = (byte)num25 != 0;
													int num26 = 1126793288;
													goto IL_03a9;
													IL_03a4:
													num26 = 1828044217;
													goto IL_03a9;
													IL_03a9:
													while (true)
													{
														switch ((num2 = (uint)(num26 ^ 0x69B80DDC)) % 7)
														{
														case 0u:
															break;
														case 5u:
															goto IL_03da;
														case 2u:
															goto IL_0400;
														case 4u:
															goto IL_041a;
														case 3u:
															goto IL_0437;
														case 6u:
															goto IL_0454;
														default:
															goto IL_046d;
														}
														break;
														IL_0437:
														if (text4.IndexOf("ACLOS语音替换工具", StringComparison.OrdinalIgnoreCase) < 0)
														{
															num26 = 1230963503;
															continue;
														}
														goto IL_0460;
														IL_0400:
														if (text4.IndexOf("VoiceReplacer.old", StringComparison.OrdinalIgnoreCase) < 0)
														{
															num26 = 1374022439;
															continue;
														}
														goto IL_0460;
														IL_041a:
														if (text4.IndexOf("\\.old\\", StringComparison.OrdinalIgnoreCase) < 0)
														{
															num26 = 2115153417;
															continue;
														}
														goto IL_0460;
													}
													goto IL_03a4;
													IL_0454:
													num25 = ((!File.Exists(text4)) ? 1 : 0);
													goto IL_0461;
													IL_03da:
													obj3 = "";
													goto IL_03ee;
													IL_03ee:
													text4 = (string)obj3;
													if (text4.Length != 0)
													{
														num26 = 2108412811;
														goto IL_03a9;
													}
													goto IL_0460;
													IL_0460:
													num25 = 1;
													goto IL_0461;
													end_IL_039d:;
												}
												catch (Exception ex2)
												{
													list.Add(Path.GetFileName(array2[0]) + ": " + ex2.Message);
												}
											}
											goto IL_06b6;
										}
										IL_06c1:
										while (true)
										{
											switch ((num2 = (uint)(num27 ^ 0x69B80DDC)) % 4)
											{
											case 0u:
												break;
											default:
												goto end_IL_012e;
											case 2u:
												goto IL_06e3;
											case 1u:
												File.Delete(text2);
												num27 = ((int)num2 * -1357197169) ^ 0x14830054;
												continue;
											case 3u:
												goto end_IL_012e;
											}
											break;
										}
										goto IL_06bc;
										IL_06e3:
										if (num28 >= 0)
										{
											goto case 3u;
										}
										num27 = 1441548857;
										goto IL_06c1;
										IL_06b6:
										num28--;
										goto IL_06bc;
										IL_06bc:
										num27 = 683179246;
										goto IL_06c1;
									}
									goto IL_0129;
									continue;
									end_IL_012e:
									break;
								}
								break;
							}
						}
						catch (Exception ex3)
						{
							P_0 = "还原快捷方式失败: " + ex3.Message;
							while (true)
							{
								IL_0722:
								int num29 = 1972860335;
								while (true)
								{
									switch ((num2 = (uint)(num29 ^ 0x69B80DDC)) % 3)
									{
									case 2u:
										break;
									case 1u:
										goto IL_0745;
									default:
										goto end_IL_0727;
									}
									goto IL_0722;
									IL_0745:
									result = null;
									num29 = (int)((num2 * 33021643) ^ 0x25BC9F07);
									continue;
									end_IL_0727:
									break;
								}
								break;
							}
							goto IL_07fa;
						}
						P_0 = "已还原 " + num8 + " 个快捷方式" + ((list.Count > 0) ? (", 失败 " + list.Count + " 个") : "");
						while (true)
						{
							switch ((num2 = 1195085014u) % 3)
							{
							case 2u:
								continue;
							case 1u:
								return P_0;
							}
							break;
						}
						goto IL_07fa;
					}
					IL_07fa:
					return result;
				}
				break;
			}
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static bool _gc(string P_0, out string P_1)
	{
		P_1 = null;
		bool result = default;
		try
		{
			string text = _Sj(P_0);
			if (text != null)
			{
				string text3 = default;
				string folderPath2 = default;
				object target = default;
				Type typeFromProgID = default;
				string text6 = default;
				string text4 = default;
				string text7 = default;
				Type type = default;
				while (true)
				{
					int num = 2003216622;
					while (true)
					{
						string text5;
						string text2;
						string folderPath;
						string text8;
						uint num2;
						switch ((num2 = (uint)(num ^ 0x5312BBF2)) % 16)
						{
						case 8u:
							break;
						case 14u:
							text3 = Path.Combine(folderPath2, "无畏契约.lnk");
							num = 1152827131;
							continue;
						case 10u:
							target = Activator.CreateInstance(typeFromProgID);
							num = 179803444;
							continue;
						case 0u:
							goto IL_0096;
						case 2u:
							text5 = text;
							goto IL_00b8;
						case 11u:
							P_1 = "系统没有 WScript.Shell，无法创建图标";
							result = false;
							num = 1784142063;
							continue;
						case 3u:
						{
							int num9;
							int num10;
							if (!(typeFromProgID == null))
							{
								num9 = -1710013040;
								num10 = num9;
							}
							else
							{
								num9 = -1163718671;
								num10 = num9;
							}
							num = num9 ^ (int)(num2 * 54114200);
							continue;
						}
						case 5u:
							goto IL_0122;
						case 4u:
							if (!File.Exists(text6))
							{
								num = 1765208677;
								continue;
							}
							text2 = text6;
							goto IL_0213;
						case 12u:
						{
							int num7;
							int num8;
							if (!File.Exists(text))
							{
								num7 = 1011046329;
								num8 = num7;
							}
							else
							{
								num7 = 2139629350;
								num8 = num7;
							}
							num = num7 ^ ((int)num2 * -894712309);
							continue;
						}
						case 9u:
							typeFromProgID = Type.GetTypeFromProgID("WScript.Shell");
							num = 1796038017;
							continue;
						case 15u:
							goto end_IL_0010;
						case 13u:
							goto end_IL_0003;
						case 6u:
						{
							int num3;
							int num4;
							if (!File.Exists(text6))
							{
								num3 = 1605183229;
								num4 = num3;
							}
							else
							{
								num3 = 1508066604;
								num4 = num3;
							}
							num = num3 ^ (int)(num2 * 355655727);
							continue;
						}
						case 1u:
							if (File.Exists(text4))
							{
								text5 = text4;
								goto IL_00b8;
							}
							num = (int)((num2 * 911932464) ^ 0x1A228030);
							continue;
						default:
							{
								text2 = text3;
								goto IL_0213;
							}
							IL_00b8:
							text7 = text5;
							folderPath = Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory);
							folderPath2 = Environment.GetFolderPath(Environment.SpecialFolder.CommonDesktopDirectory);
							text6 = Path.Combine(folderPath, "无畏契约.lnk");
							num = 1420689372;
							continue;
							IL_0213:
							text8 = text2;
							try
							{
								object obj = typeFromProgID.InvokeMember("CreateShortcut", BindingFlags.InvokeMethod, null, target, new object[1] { text8 });
								while (true)
								{
									IL_023e:
									int num5 = 1026844833;
									while (true)
									{
										switch ((num2 = (uint)(num5 ^ 0x5312BBF2)) % 6)
										{
										case 2u:
											break;
										case 1u:
											type = obj.GetType();
											num5 = ((int)num2 * -719333889) ^ -1289270995;
											continue;
										case 5u:
											type.InvokeMember("WorkingDirectory", BindingFlags.SetProperty, null, obj, new object[1] { Path.GetDirectoryName(text7) });
											type.InvokeMember("IconLocation", BindingFlags.SetProperty, null, obj, new object[1] { text + ",0" });
											num5 = 274809642;
											continue;
										case 0u:
											type.InvokeMember("TargetPath", BindingFlags.SetProperty, null, obj, new object[1] { text7 });
											num5 = 760883565;
											continue;
										case 4u:
											type.InvokeMember("Save", BindingFlags.InvokeMethod, null, obj, null);
											num5 = 257220033;
											continue;
										default:
											P_1 = "官方桌面图标已指向更新入口";
											goto end_IL_0243;
										}
										goto IL_023e;
										continue;
										end_IL_0243:
										break;
									}
									break;
								}
							}
							catch (Exception ex)
							{
								while (true)
								{
									IL_0355:
									int num6 = 1309234425;
									while (true)
									{
										switch ((num2 = (uint)(num6 ^ 0x5312BBF2)) % 4)
										{
										case 0u:
											break;
										default:
											goto end_IL_035a;
										case 3u:
											P_1 = "官方桌面图标更新失败: " + ex.Message;
											num6 = 1443181044;
											continue;
										case 2u:
											result = false;
											num6 = ((int)num2 * -2105965640) ^ -1233687813;
											continue;
										case 1u:
											goto end_IL_035a;
										}
										goto IL_0355;
										continue;
										end_IL_035a:
										break;
									}
									break;
								}
								goto end_IL_0003;
							}
							result = true;
							goto end_IL_0003;
						}
						break;
						IL_0122:
						if (File.Exists(text3))
						{
							num = (int)(num2 * 858934033) ^ -2093189933;
							continue;
						}
						while (true)
						{
							IL_0487:
							object obj2 = typeFromProgID.InvokeMember("CreateShortcut", BindingFlags.InvokeMethod, null, target, new object[1] { text6 });
							Type type2 = obj2.GetType();
							int num11 = 1784352006;
							while (true)
							{
								switch ((num2 = (uint)(num11 ^ 0x5312BBF2)) % 7)
								{
								case 0u:
									num11 = 1894978297;
									continue;
								case 1u:
									type2.InvokeMember("WorkingDirectory", BindingFlags.SetProperty, null, obj2, new object[1] { Path.GetDirectoryName(text7) });
									num11 = 1819464115;
									continue;
								case 6u:
									type2.InvokeMember("TargetPath", BindingFlags.SetProperty, null, obj2, new object[1] { text7 });
									num11 = 1786864283;
									continue;
								case 5u:
									type2.InvokeMember("Save", BindingFlags.InvokeMethod, null, obj2, null);
									P_1 = "已补回官方桌面图标: " + text6;
									num11 = 1587155859;
									continue;
								case 3u:
									break;
								case 2u:
									type2.InvokeMember("IconLocation", BindingFlags.SetProperty, null, obj2, new object[1] { text + ",0" });
									num11 = 1010129611;
									continue;
								default:
									result = true;
									goto end_IL_03be;
								}
								goto IL_0487;
								continue;
								end_IL_03be:
								break;
							}
							break;
						}
						goto end_IL_0003;
						IL_0096:
						text4 = _Gf(P_0);
						int num12;
						if (text4 != null)
						{
							num = 617061187;
							num12 = num;
						}
						else
						{
							num = 41737472;
							num12 = num;
						}
					}
					continue;
					end_IL_0010:
					break;
				}
			}
			P_1 = "没找到官方登录器本体，无法补桌面图标";
			result = false;
			end_IL_0003:;
		}
		catch (Exception ex2)
		{
			while (true)
			{
				IL_0508:
				int num13 = 66012588;
				while (true)
				{
					uint num2;
					switch ((num2 = (uint)(num13 ^ 0x5312BBF2)) % 4)
					{
					case 3u:
						break;
					default:
						goto end_IL_050d;
					case 2u:
						P_1 = "补官方桌面图标失败: " + ex2.Message;
						num13 = 1684775087;
						continue;
					case 1u:
						result = false;
						num13 = ((int)num2 * -554181281) ^ 0x1F215835;
						continue;
					case 0u:
						goto end_IL_050d;
					}
					goto IL_0508;
					continue;
					end_IL_050d:
					break;
				}
				break;
			}
		}
		return result;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static void _Uh(string P_0, List<string> P_1, string P_2, int P_3)
	{
		try
		{
			string[] files = Directory.GetFiles(P_0, "*.lnk");
			int num = 0;
			string item = default;
			while (true)
			{
				IL_0011:
				int num2 = 1558691816;
				while (true)
				{
					uint num3;
					switch ((num3 = (uint)(num2 ^ 0x7192B280)) % 7)
					{
					case 5u:
						break;
					default:
						goto end_IL_0016;
					case 6u:
						num++;
						num2 = (int)((num3 * 643866757) ^ 0x1C1120C4);
						continue;
					case 2u:
						P_1.Add(item);
						num2 = ((int)num3 * -45159225) ^ 0x3DF714E8;
						continue;
					case 0u:
					{
						int num4;
						if (num < files.Length)
						{
							num2 = 191958913;
							num4 = num2;
						}
						else
						{
							num2 = 989086985;
							num4 = num2;
						}
						continue;
					}
					case 1u:
						num2 = ((int)num3 * -1193360143) ^ -1351031802;
						continue;
					case 3u:
						item = files[num];
						num2 = 448458854;
						continue;
					case 4u:
						goto end_IL_0016;
					}
					goto IL_0011;
					continue;
					end_IL_0016:
					break;
				}
				break;
			}
		}
		catch
		{
		}
		if (P_3 <= 0)
		{
			return;
		}
		try
		{
			string[] directories = Directory.GetDirectories(P_0);
			int num5 = 0;
			string text = default;
			while (true)
			{
				int num6;
				int num7;
				if (num5 < directories.Length)
				{
					num6 = 1012299524;
					num7 = num6;
				}
				else
				{
					num6 = 1949878419;
					num7 = num6;
				}
				while (true)
				{
					uint num3;
					switch ((num3 = (uint)(num6 ^ 0x7192B280)) % 7)
					{
					case 0u:
						num6 = 1012299524;
						continue;
					default:
						return;
					case 4u:
						break;
					case 1u:
						num5++;
						num6 = 545480322;
						continue;
					case 2u:
						_Uh(text, P_1, P_2, P_3 - 1);
						num6 = 1778221892;
						continue;
					case 6u:
					{
						int num9;
						int num10;
						if (!text.StartsWith(P_2, StringComparison.OrdinalIgnoreCase))
						{
							num9 = -1108584468;
							num10 = num9;
						}
						else
						{
							num9 = -1454418647;
							num10 = num9;
						}
						num6 = num9 ^ (int)(num3 * 192179247);
						continue;
					}
					case 3u:
					{
						text = directories[num5];
						int num8;
						if (P_2 != null)
						{
							num6 = 2003502755;
							num8 = num6;
						}
						else
						{
							num6 = 2103345537;
							num8 = num6;
						}
						continue;
					}
					case 5u:
						return;
					}
					break;
				}
			}
		}
		catch
		{
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static string _Ji()
	{
		return _Qk("桌面图标");
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static string _9C()
	{
		return "无畏契约配音启动器.lnk";
	}

	public static string _8k()
	{
		string result = default;
		try
		{
			string folderPath = Environment.GetFolderPath(Environment.SpecialFolder.CommonDesktopDirectory);
			while (true)
			{
				IL_0008:
				int num = -644676969;
				while (true)
				{
					uint num2;
					switch ((num2 = (uint)(num ^ -424910442)) % 6)
					{
					case 0u:
						break;
					default:
						goto end_IL_000d;
					case 5u:
						result = Path.Combine(folderPath, _9C());
						num = (int)((num2 * 631037401) ^ 0x63805FCD);
						continue;
					case 3u:
					{
						int num5;
						int num6;
						if (Directory.Exists(folderPath))
						{
							num5 = -1712650356;
							num6 = num5;
						}
						else
						{
							num5 = -658942485;
							num6 = num5;
						}
						num = num5 ^ ((int)num2 * -1428510855);
						continue;
					}
					case 1u:
					{
						int num3;
						int num4;
						if (!string.IsNullOrEmpty(folderPath))
						{
							num3 = 877299053;
							num4 = num3;
						}
						else
						{
							num3 = 976657656;
							num4 = num3;
						}
						num = num3 ^ ((int)num2 * -1918903064);
						continue;
					}
					case 4u:
						goto end_IL_000d;
					case 2u:
						goto IL_0125;
					}
					goto IL_0008;
					continue;
					end_IL_000d:
					break;
				}
				break;
			}
		}
		catch
		{
		}
		try
		{
			string folderPath2 = Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory);
			while (true)
			{
				IL_00ba:
				int num7 = -47117581;
				while (true)
				{
					uint num2;
					int num8;
					switch ((num2 = (uint)(num7 ^ -424910442)) % 4)
					{
					case 2u:
						break;
					default:
						goto end_IL_00bf;
					case 1u:
					{
						int num9;
						if (!string.IsNullOrEmpty(folderPath2))
						{
							num8 = -1782842006;
							num9 = num8;
						}
						else
						{
							num8 = -193576587;
							num9 = num8;
						}
						goto IL_00f6;
					}
					case 3u:
						result = Path.Combine(folderPath2, _9C());
						goto IL_0125;
					case 0u:
						goto end_IL_00bf;
					}
					goto IL_00ba;
					IL_00f6:
					num7 = num8 ^ (int)(num2 * 632570159);
					continue;
					end_IL_00bf:
					break;
				}
				break;
			}
		}
		catch
		{
		}
		return null;
		IL_0125:
		return result;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static string _LL()
	{
		return "Voice 语言切换.lnk";
	}

	public static string _3I()
	{
		string result = default;
		try
		{
			string folderPath = Environment.GetFolderPath(Environment.SpecialFolder.CommonDesktopDirectory);
			while (true)
			{
				IL_0008:
				int num = -1986413806;
				while (true)
				{
					uint num2;
					switch ((num2 = (uint)(num ^ -1718801238)) % 6)
					{
					case 0u:
						break;
					default:
						goto end_IL_000d;
					case 4u:
						result = Path.Combine(folderPath, _LL());
						num = ((int)num2 * -1773287587) ^ -1466306667;
						continue;
					case 3u:
					{
						int num5;
						int num6;
						if (Directory.Exists(folderPath))
						{
							num5 = -1890416171;
							num6 = num5;
						}
						else
						{
							num5 = -1229088746;
							num6 = num5;
						}
						num = num5 ^ ((int)num2 * -2991771);
						continue;
					}
					case 2u:
					{
						int num3;
						int num4;
						if (string.IsNullOrEmpty(folderPath))
						{
							num3 = -11037279;
							num4 = num3;
						}
						else
						{
							num3 = -559440319;
							num4 = num3;
						}
						num = num3 ^ (int)(num2 * 1044691460);
						continue;
					}
					case 1u:
						goto end_IL_000d;
					case 5u:
						goto IL_0118;
					}
					goto IL_0008;
					continue;
					end_IL_000d:
					break;
				}
				break;
			}
		}
		catch
		{
		}
		try
		{
			string folderPath2 = Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory);
			if (!string.IsNullOrEmpty(folderPath2))
			{
				while (true)
				{
					IL_00bf:
					int num7 = -919187109;
					while (true)
					{
						uint num2;
						switch ((num2 = (uint)(num7 ^ -1718801238)) % 4)
						{
						case 2u:
							break;
						default:
							goto end_IL_00c4;
						case 1u:
							goto IL_00e5;
						case 0u:
							goto end_IL_00c4;
						case 3u:
							goto IL_0118;
						}
						goto IL_00bf;
						IL_00e5:
						result = Path.Combine(folderPath2, _LL());
						num7 = ((int)num2 * -1717943263) ^ -1119762992;
						continue;
						end_IL_00c4:
						break;
					}
					break;
				}
			}
		}
		catch
		{
		}
		return null;
		IL_0118:
		return result;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static string _Tc(string P_0)
	{
		int num = 17;
		int num5 = default;
		int num4 = default;
		while (true)
		{
			int num2 = 1295445801;
			while (true)
			{
				uint num3;
				switch ((num3 = (uint)(num2 ^ 0x16C2EFFC)) % 8)
				{
				case 0u:
					break;
				case 5u:
					num5 = 0;
					num2 = ((int)num3 * -1980502185) ^ -1431132847;
					continue;
				case 7u:
					num4 = num & 0x7FFFFFFF;
					num2 = ((int)num3 * -867292091) ^ 0x3D427A1E;
					continue;
				case 3u:
					num5++;
					num2 = (int)(num3 * 1639412398) ^ -121082708;
					continue;
				case 6u:
					num2 = (int)(num3 * 196760833) ^ -559916584;
					continue;
				case 2u:
				{
					int num6;
					if (num5 >= P_0.Length)
					{
						num2 = 1186191891;
						num6 = num2;
					}
					else
					{
						num2 = 1000769296;
						num6 = num2;
					}
					continue;
				}
				case 4u:
					num = num * 31 + P_0[num5];
					num2 = 1380320663;
					continue;
				default:
					return num4.ToString("x8");
				}
				break;
			}
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static string _mc()
	{
		try
		{
			string text = _1H();
			if (text != null)
			{
				string text2 = default;
				string result = default;
				while (true)
				{
					IL_0009:
					int num = -1115219826;
					while (true)
					{
						uint num2;
						switch ((num2 = (uint)(num ^ -1039421271)) % 5)
						{
						case 0u:
							break;
						default:
							goto end_IL_000e;
						case 4u:
						{
							text2 = Path.Combine(text, "Voice.exe");
							int num3;
							if (File.Exists(text2))
							{
								num = -459621439;
								num3 = num;
							}
							else
							{
								num = -1057374166;
								num3 = num;
							}
							continue;
						}
						case 3u:
							result = text2;
							num = ((int)num2 * -1622193405) ^ -208548775;
							continue;
						case 2u:
							goto end_IL_000e;
						case 1u:
							return result;
						}
						goto IL_0009;
						continue;
						end_IL_000e:
						break;
					}
					break;
				}
			}
		}
		catch
		{
		}
		return Application.ExecutablePath;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static string _JM(string P_0, out string P_1)
	{
		P_1 = null;
		string text = _Sj(P_0);
		Type typeFromProgID = default;
		string text4 = default;
		string text2 = default;
		string text3 = default;
		object obj = default;
		Type type = default;
		string folderPath = default;
		Environment.SpecialFolder[] array2 = default;
		int num7 = default;
		string text6 = default;
		string text11 = default;
		string[] array3 = default;
		int num16 = default;
		List<string> list3 = default;
		string text9 = default;
		StringBuilder stringBuilder = default;
		string result = default;
		while (true)
		{
			int num = 2057209134;
			while (true)
			{
				uint num2;
				switch ((num2 = (uint)(num ^ 0x25185685)) % 12)
				{
				case 2u:
					break;
				case 1u:
				{
					int num25;
					int num26;
					if (typeFromProgID == null)
					{
						num25 = 758890858;
						num26 = num25;
					}
					else
					{
						num25 = 2084589419;
						num26 = num25;
					}
					num = num25 ^ ((int)num2 * -1837520055);
					continue;
				}
				case 0u:
					return null;
				case 11u:
				{
					int num22;
					int num23;
					if (text != null)
					{
						num22 = -529600364;
						num23 = num22;
					}
					else
					{
						num22 = -1245898431;
						num23 = num22;
					}
					num = num22 ^ ((int)num2 * -1620694772);
					continue;
				}
				case 3u:
					_ = Application.ExecutablePath;
					num = 1368260828;
					continue;
				case 10u:
					P_1 = "找不到桌面目录, 无法创建图标。";
					num = 1520440809;
					continue;
				case 7u:
					typeFromProgID = Type.GetTypeFromProgID("WScript.Shell");
					num = 974600108;
					continue;
				case 5u:
				{
					text4 = _8k();
					int num24;
					if (text4 != null)
					{
						num = 453130798;
						num24 = num;
					}
					else
					{
						num = 1473204623;
						num24 = num;
					}
					continue;
				}
				case 6u:
					P_1 = "系统没有 WScript.Shell, 无法创建快捷方式。";
					return null;
				case 4u:
					P_1 = "没找到登录器本体 <安装目录>\\Launcher\\无畏契约登录器.exe, 无法创建桌面图标。";
					return null;
				case 9u:
					text2 = text;
					text3 = "";
					num = ((int)num2 * -809267451) ^ -1368685560;
					continue;
				default:
				{
					string directoryName = Path.GetDirectoryName(text);
					try
					{
						object target = Activator.CreateInstance(typeFromProgID);
						while (true)
						{
							IL_015b:
							int num3 = 1648732355;
							while (true)
							{
								switch ((num2 = (uint)(num3 ^ 0x25185685)) % 5)
								{
								case 2u:
									break;
								default:
									goto end_IL_0160;
								case 3u:
									obj = typeFromProgID.InvokeMember("CreateShortcut", BindingFlags.InvokeMethod, null, target, new object[1] { text4 });
									num3 = 1384080056;
									continue;
								case 0u:
									type = obj.GetType();
									num3 = ((int)num2 * -1857858657) ^ -705236126;
									continue;
								case 4u:
									type.InvokeMember("TargetPath", BindingFlags.SetProperty, null, obj, new object[1] { text2 });
									type.InvokeMember("Arguments", BindingFlags.SetProperty, null, obj, new object[1] { (text3 == null) ? "" : text3 });
									type.InvokeMember("WorkingDirectory", BindingFlags.SetProperty, null, obj, new object[1] { directoryName });
									type.InvokeMember("IconLocation", BindingFlags.SetProperty, null, obj, new object[1] { text + ",0" });
									type.InvokeMember("Description", BindingFlags.SetProperty, null, obj, new object[1] { "无畏契约 国服 (配音/文字已改): 双击直接进游戏" });
									type.InvokeMember("Save", BindingFlags.InvokeMethod, null, obj, null);
									num3 = 1519647658;
									continue;
								case 1u:
									goto end_IL_0160;
								}
								goto IL_015b;
								continue;
								end_IL_0160:
								break;
							}
							break;
						}
					}
					catch (Exception ex)
					{
						P_1 = "创建桌面图标失败: " + ex.Message;
						return null;
					}
					string text5 = _3I();
					while (true)
					{
						int num4 = 570598006;
						while (true)
						{
							List<string> list;
							List<string> list2;
							string text7;
							string text8;
							switch ((num2 = (uint)(num4 ^ 0x25185685)) % 3)
							{
							case 0u:
								break;
							case 1u:
								if (text5 != null)
								{
									goto IL_0327;
								}
								goto IL_034c;
							default:
								{
									if (File.Exists(text5))
									{
										try
										{
											File.Delete(text5);
										}
										catch
										{
										}
									}
									goto IL_034c;
								}
								IL_034c:
								try
								{
									Environment.SpecialFolder[] array = new Environment.SpecialFolder[2];
									while (true)
									{
										IL_0354:
										int num5 = 1342269821;
										while (true)
										{
											int num6;
											switch ((num2 = (uint)(num5 ^ 0x25185685)) % 10)
											{
											case 2u:
												break;
											case 8u:
												array[0] = Environment.SpecialFolder.CommonDesktopDirectory;
												array[1] = Environment.SpecialFolder.DesktopDirectory;
												num5 = ((int)num2 * -311180527) ^ 0xD16277F;
												continue;
											case 5u:
												if (!string.IsNullOrEmpty(folderPath))
												{
													num5 = (int)(num2 * 613819377) ^ -575654202;
													continue;
												}
												goto IL_0487;
											case 7u:
												folderPath = Environment.GetFolderPath(array2[num7]);
												num5 = 596728498;
												continue;
											case 0u:
												array2 = array;
												num5 = (int)(num2 * 1687704397) ^ -2138917059;
												continue;
											case 4u:
												num7 = 0;
												goto IL_04b0;
											case 6u:
												if (Directory.Exists(folderPath))
												{
													num5 = (int)(num2 * 1050122743) ^ -819674712;
													continue;
												}
												goto IL_0487;
											case 1u:
												text6 = Path.Combine(folderPath, _9C());
												num5 = (int)(num2 * 2009886090) ^ -1003117274;
												continue;
											case 9u:
												if (File.Exists(text6))
												{
													num5 = ((int)num2 * -528551901) ^ 0x1451E985;
													continue;
												}
												goto IL_0487;
											default:
												{
													if (!string.Equals(text6, text4, StringComparison.OrdinalIgnoreCase))
													{
														try
														{
															File.Delete(text6);
														}
														catch
														{
														}
													}
													goto IL_0487;
												}
												IL_0492:
												switch ((num2 = (uint)(num6 ^ 0x25185685)) % 3)
												{
												case 0u:
													break;
												default:
													goto end_IL_0359;
												case 2u:
													goto IL_04b0;
												case 1u:
													goto end_IL_0359;
												}
												goto IL_048d;
												IL_04b0:
												if (num7 < array2.Length)
												{
													goto case 7u;
												}
												num6 = 590043378;
												goto IL_0492;
												IL_0487:
												num7++;
												goto IL_048d;
												IL_048d:
												num6 = 1871284938;
												goto IL_0492;
											}
											goto IL_0354;
											continue;
											end_IL_0359:
											break;
										}
										break;
									}
								}
								catch
								{
								}
								list = new List<string>();
								list2 = new List<string>();
								text7 = _Ji();
								try
								{
									if (text7 != null)
									{
										while (true)
										{
											IL_04e0:
											int num8 = 2068153807;
											while (true)
											{
												switch ((num2 = (uint)(num8 ^ 0x25185685)) % 4)
												{
												case 0u:
													break;
												default:
													goto end_IL_04e5;
												case 2u:
												{
													int num9;
													int num10;
													if (Directory.Exists(text7))
													{
														num9 = -1945268590;
														num10 = num9;
													}
													else
													{
														num9 = -928723864;
														num10 = num9;
													}
													num8 = num9 ^ (int)(num2 * 232315087);
													continue;
												}
												case 3u:
													Directory.CreateDirectory(text7);
													num8 = ((int)num2 * -1443043546) ^ -498092154;
													continue;
												case 1u:
													goto end_IL_04e5;
												}
												goto IL_04e0;
												continue;
												end_IL_04e5:
												break;
											}
											break;
										}
									}
								}
								catch
								{
								}
								text8 = _Qb();
								while (true)
								{
									int num11 = 83981998;
									while (true)
									{
										int num17;
										switch ((num2 = (uint)(num11 ^ 0x25185685)) % 8)
										{
										case 0u:
											break;
										case 1u:
											if (Directory.Exists(text11))
											{
												num11 = ((int)num2 * -952308028) ^ 0x3F2AB833;
												continue;
											}
											goto IL_08ba;
										case 4u:
											text11 = array3[num16];
											if (text11 != null)
											{
												num11 = 1193710196;
												continue;
											}
											goto IL_08ba;
										case 3u:
											array3 = _Tf();
											num16 = 0;
											num11 = (int)((num2 * 1108930167) ^ 0x5991540E);
											continue;
										case 5u:
											_Uh(text11, list3, text9, 3);
											num11 = (int)(num2 * 559695627) ^ -915156571;
											continue;
										case 2u:
											list3 = new List<string>();
											text9 = _1H();
											num11 = ((int)num2 * -1354778466) ^ -1665308780;
											continue;
										default:
										{
											using (List<string>.Enumerator enumerator = list3.GetEnumerator())
											{
												while (enumerator.MoveNext())
												{
													while (true)
													{
														string current = enumerator.Current;
														string fileName = Path.GetFileName(current);
														if (!fileName.StartsWith("无畏契约"))
														{
															break;
														}
														int num12 = 657424752;
														while (true)
														{
															switch ((num2 = (uint)(num12 ^ 0x25185685)) % 8)
															{
															case 7u:
																num12 = 1270233803;
																continue;
															case 6u:
																break;
															case 4u:
															{
																int num13;
																int num14;
																if (text9 == null)
																{
																	num13 = -1755555455;
																	num14 = num13;
																}
																else
																{
																	num13 = -1610663304;
																	num14 = num13;
																}
																num12 = num13 ^ (int)(num2 * 182144925);
																continue;
															}
															case 5u:
																goto IL_06c1;
															case 3u:
																goto IL_06e1;
															case 2u:
																goto IL_0702;
															case 1u:
																goto IL_0727;
															default:
																goto IL_0749;
															}
															break;
															IL_0749:
															if (_Im(current))
															{
																goto end_IL_0673;
															}
															try
															{
																string text10 = null;
																if (text7 != null)
																{
																	goto IL_075f;
																}
																goto IL_0815;
																IL_075f:
																int num15 = 1732455222;
																goto IL_0764;
																IL_0764:
																while (true)
																{
																	switch ((num2 = (uint)(num15 ^ 0x25185685)) % 7)
																	{
																	case 5u:
																		break;
																	case 0u:
																		list.Add(current);
																		num15 = ((int)num2 * -1769691301) ^ 0x4765B6EA;
																		continue;
																	case 6u:
																		if (text8 != null)
																		{
																			num15 = ((int)num2 * -1442018468) ^ 0x55F3ADDF;
																			continue;
																		}
																		goto end_IL_0755;
																	case 4u:
																		File.Copy(current, text10, overwrite: true);
																		num15 = (int)(num2 * 1349630714) ^ -1537899967;
																		continue;
																	case 3u:
																		text10 = Path.Combine(text7, Path.GetFileNameWithoutExtension(current) + "_" + _Tc(current) + ".lnk");
																		num15 = 414682628;
																		continue;
																	case 1u:
																		goto IL_0815;
																	default:
																		if (text10 != null)
																		{
																			try
																			{
																				File.AppendAllText(text8, "DEL|" + current + "|" + text10 + "\r\n", new UTF8Encoding(encoderShouldEmitUTF8Identifier: false));
																			}
																			catch
																			{
																			}
																		}
																		goto end_IL_0755;
																	}
																	break;
																}
																goto IL_075f;
																IL_0815:
																File.Delete(current);
																num15 = 1058448106;
																goto IL_0764;
																end_IL_0755:;
															}
															catch (Exception ex2)
															{
																list2.Add(fileName + ": " + ex2.Message);
															}
															goto end_IL_0673;
															IL_06c1:
															if (fileName.IndexOf("卸载", StringComparison.Ordinal) >= 0)
															{
																goto end_IL_0673;
															}
															num12 = 1965380359;
															continue;
															IL_0727:
															if (current.StartsWith(text9, StringComparison.OrdinalIgnoreCase))
															{
																goto end_IL_0673;
															}
															num12 = (int)(num2 * 2086001979) ^ -1769789690;
															continue;
															IL_06e1:
															if (current.Equals(text4, StringComparison.OrdinalIgnoreCase))
															{
																goto end_IL_0673;
															}
															num12 = ((int)num2 * -1791915199) ^ -1617187726;
															continue;
															IL_0702:
															if (fileName.Equals(_9C(), StringComparison.OrdinalIgnoreCase))
															{
																goto end_IL_0673;
															}
															num12 = (int)((num2 * 775170588) ^ 0x4535C0B6);
														}
														continue;
														end_IL_0673:
														break;
													}
												}
											}
											goto IL_08ba;
										}
										case 6u:
											goto IL_08ee;
											IL_08ba:
											num16++;
											goto IL_08c0;
											IL_08c0:
											num17 = 1626896521;
											goto IL_08c5;
											IL_08c5:
											while (true)
											{
												switch ((num2 = (uint)(num17 ^ 0x25185685)) % 5)
												{
												case 4u:
													break;
												case 1u:
													goto IL_08ee;
												case 0u:
													stringBuilder = new StringBuilder();
													stringBuilder.Append("桌面图标已创建: " + text4 + "\r\n  指向: " + text2 + "  (不带参数; 点它 = 直接进游戏)");
													num17 = 1936689434;
													continue;
												case 2u:
													goto IL_0956;
												default:
													goto IL_0976;
												}
												break;
												IL_0976:
												stringBuilder.Append("\r\n已删掉原版图标 " + list.Count + " 个 (备份目录 " + (text7 ?? "?") + ", 用 --undo-shortcuts 可以全部还原):");
												using (List<string>.Enumerator enumerator2 = list.GetEnumerator())
												{
													while (true)
													{
														IL_0a2c:
														int num18;
														int num19;
														if (enumerator2.MoveNext())
														{
															num18 = 991116831;
															num19 = num18;
														}
														else
														{
															num18 = 1650533806;
															num19 = num18;
														}
														while (true)
														{
															switch ((num2 = (uint)(num18 ^ 0x25185685)) % 4)
															{
															case 0u:
																num18 = 991116831;
																continue;
															default:
																goto end_IL_09e3;
															case 2u:
															{
																string current2 = enumerator2.Current;
																stringBuilder.Append("\r\n  ✗ " + current2);
																num18 = 1433603900;
																continue;
															}
															case 1u:
																break;
															case 3u:
																goto end_IL_09e3;
															}
															goto IL_0a2c;
															continue;
															end_IL_09e3:
															break;
														}
														break;
													}
												}
												goto IL_0a94;
												IL_0a66:
												int num20 = 1701609586;
												goto IL_0a6b;
												IL_0a94:
												int num21;
												if (list2.Count > 0)
												{
													num20 = 236496608;
													num21 = num20;
												}
												else
												{
													num20 = 700140897;
													num21 = num20;
												}
												goto IL_0a6b;
												IL_0956:
												if (list.Count > 0)
												{
													num17 = (int)((num2 * 1993136414) ^ 0x7C354508);
													continue;
												}
												stringBuilder.Append("\r\n(没有找到需要删掉的原版图标)");
												goto IL_0a66;
												IL_0a6b:
												while (true)
												{
													switch ((num2 = (uint)(num20 ^ 0x25185685)) % 5)
													{
													case 3u:
														break;
													case 1u:
														goto IL_0a94;
													case 0u:
														P_1 = stringBuilder.ToString();
														return P_1;
													case 4u:
														stringBuilder.Append("\r\n  失败 " + list2.Count + " 个: " + string.Join("; ", list2.ToArray()));
														num20 = 700140897;
														continue;
													default:
														return result;
													}
													break;
												}
												goto IL_0a66;
											}
											goto IL_08c0;
											IL_08ee:
											if (num16 < array3.Length)
											{
												goto case 4u;
											}
											num17 = 86248639;
											goto IL_08c5;
										}
										break;
									}
								}
							}
							break;
							IL_0327:
							num4 = (int)((num2 * 853502395) ^ 0x4318FA90);
						}
					}
				}
				}
				break;
			}
		}
	}

	[CompilerGenerated]
	private static int _yF(_EB P_0, _EB P_1)
	{
		return P_1._2J.CompareTo(P_0._2J);
	}

	[CompilerGenerated]
	private static void _vi(string P_0)
	{
	}

	[CompilerGenerated]
	private static void _lh(string P_0)
	{
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	static _pl()
	{
		string[] array = new string[8] { "Tencent Games\\VALORANT\\live", null, null, null, null, null, null, null };
		string[] array3 = default;
		string[] array6 = default;
		string[] array4 = default;
		string[] array2 = default;
		string[] array5 = default;
		while (true)
		{
			int num = -687132677;
			while (true)
			{
				uint num2;
				switch ((num2 = (uint)(num ^ -2039658258)) % 59)
				{
				case 24u:
					break;
				case 15u:
					array3[6] = "appdata";
					array3[7] = "node_modules";
					num = -1230094203;
					continue;
				case 2u:
					array3[8] = ".git";
					array3[9] = ".vs";
					num = -327370788;
					continue;
				case 40u:
					array3[16] = "onedrivetemp";
					num = -1757883787;
					continue;
				case 26u:
					array[4] = "Program Files (x86)\\Tencent Games\\VALORANT\\live";
					num = -1766592699;
					continue;
				case 51u:
					array6 = new string[4]
					{
						_pd._gM,
						null,
						null,
						null
					};
					num = (int)(num2 * 1554077518) ^ -1639204494;
					continue;
				case 44u:
					array4[7] = "西班牙语（西班牙）";
					num = -1877894006;
					continue;
				case 25u:
					array3[10] = ".idea";
					num = -125158155;
					continue;
				case 5u:
					array[5] = "VALORANT\\live";
					array[6] = "WWQY\\VALORANT\\live";
					array[7] = "live";
					_JH = array;
					array3 = new string[27];
					array3[0] = "windows";
					array3[1] = "$recycle.bin";
					num = -371288738;
					continue;
				case 8u:
					array2[7] = "es-ES";
					num = -2126549002;
					continue;
				case 20u:
					array3[26] = "python312";
					num = -1592181090;
					continue;
				case 4u:
					array2[5] = "fr-FR";
					array2[6] = "de-DE";
					num = -1488901790;
					continue;
				case 10u:
					array3[5] = "programdata";
					num = -1650105622;
					continue;
				case 19u:
					array2[13] = "it-IT";
					array2[14] = "pl-PL";
					num = -271575450;
					continue;
				case 18u:
					array3[2] = "system volume information";
					array3[3] = "recovery";
					array3[4] = "perflogs";
					num = -1910936599;
					continue;
				case 32u:
					_GH = new byte[32]
					{
						59, 171, 17, 209, 69, 144, 233, 200, 149, 220,
						87, 211, 219, 201, 84, 28, 110, 241, 55, 95,
						132, 211, 167, 107, 242, 6, 28, 200, 168, 208,
						70, 128
					};
					_oE = new byte[32]
					{
						36, 57, 246, 54, 239, 35, 215, 157, 209, 195,
						174, 156, 95, 15, 56, 115, 136, 73, 142, 55,
						136, 26, 6, 161, 239, 85, 66, 225, 224, 133,
						201, 30
					};
					_8G = "";
					num = (int)((num2 * 535661981) ^ 0x5B84A641);
					continue;
				case 0u:
					array3[21] = "python37";
					array3[22] = "python38";
					num = -457944762;
					continue;
				case 37u:
					array3[11] = "windows.old";
					num = -1622562990;
					continue;
				case 41u:
					array6[1] = _pd._Rf;
					num = ((int)num2 * -638655833) ^ -1097597146;
					continue;
				case 14u:
					array[3] = "Program Files\\Tencent Games\\VALORANT\\live";
					num = -1778478083;
					continue;
				case 35u:
					_fA = array5;
					num = (int)((num2 * 1521789492) ^ 0x71C58BDD);
					continue;
				case 30u:
					array2[12] = "ar-AE";
					num = -2133572266;
					continue;
				case 49u:
					array4[2] = "英语";
					array4[3] = "日语";
					array4[4] = "韩语";
					array4[5] = "法语";
					array4[6] = "德语";
					num = -1068793566;
					continue;
				case 16u:
					array5 = new string[8];
					num = (int)((num2 * 225380616) ^ 0x7F76416C);
					continue;
				case 29u:
					array5[0] = "_Audio-WindowsClient.pak";
					array5[1] = "_Audio-WindowsClient.sig";
					array5[2] = "_Audio-WindowsClient.ucas";
					num = -1928419359;
					continue;
				case 17u:
					array4[8] = "西班牙语（拉美）";
					array4[9] = "葡萄牙语";
					num = -1358233663;
					continue;
				case 3u:
					array2[4] = "ko-KR";
					num = -1339857818;
					continue;
				case 12u:
					array4[1] = "繁体中文";
					num = -884791814;
					continue;
				case 47u:
					_Mm = array6;
					num = (int)((num2 * 424720684) ^ 0x5A3116A9);
					continue;
				case 31u:
					array4[16] = "越南语";
					num = -1465651991;
					continue;
				case 42u:
					array2[8] = "es-MX";
					num = -1210176991;
					continue;
				case 38u:
					array3[23] = "python39";
					num = -1772383342;
					continue;
				case 48u:
					array2[15] = "th-TH";
					array2[16] = "vi-VN";
					array2[17] = "id-ID";
					num = -238767400;
					continue;
				case 55u:
					array3[24] = "python310";
					array3[25] = "python311";
					num = -1555809718;
					continue;
				case 46u:
					array3[14] = "msocache";
					array3[15] = "$sysreset";
					num = -1258732889;
					continue;
				case 50u:
					array[1] = "WWQY\\Tencent Games\\VALORANT\\live";
					num = -364957783;
					continue;
				case 1u:
					_kc = array2;
					num = ((int)num2 * -1024484056) ^ -1462646728;
					continue;
				case 45u:
					_PA = array4;
					num = (int)(num2 * 719287651) ^ -1564518222;
					continue;
				case 56u:
					_1E = false;
					num = (int)(num2 * 958663093) ^ -1379135288;
					continue;
				case 23u:
					array4[15] = "泰语";
					num = -743610247;
					continue;
				case 54u:
					array4[11] = "土耳其语";
					array4[12] = "阿拉伯语";
					array4[13] = "意大利语";
					array4[14] = "波兰语";
					num = -1966271230;
					continue;
				case 28u:
					_nA = array3;
					num = ((int)num2 * -329080041) ^ -1109148970;
					continue;
				case 9u:
					array2[1] = "zh-TW";
					array2[2] = "en-US";
					num = -106545405;
					continue;
				case 52u:
					array4[0] = "简体中文";
					num = -2113438140;
					continue;
				case 22u:
					array6[2] = "dl.js";
					array6[3] = "upd.js";
					num = -1613859200;
					continue;
				case 21u:
					array2[9] = "pt-BR";
					num = -582064404;
					continue;
				case 58u:
					array5[3] = "_Audio-WindowsClient.utoc";
					array5[4] = "_Text-WindowsClient.pak";
					array5[5] = "_Text-WindowsClient.sig";
					array5[6] = "_Text-WindowsClient.ucas";
					array5[7] = "_Text-WindowsClient.utoc";
					num = -1251740007;
					continue;
				case 34u:
					array2[0] = "zh-CN";
					num = -900481375;
					continue;
				case 53u:
					array2[10] = "ru-RU";
					array2[11] = "tr-TR";
					num = -191594971;
					continue;
				case 7u:
					array[2] = "Games\\Tencent Games\\VALORANT\\live";
					num = -346355330;
					continue;
				case 27u:
					array4[10] = "俄语";
					num = -1186832134;
					continue;
				case 39u:
					array4 = new string[18];
					num = (int)((num2 * 1996857295) ^ 0x2E49B6F4);
					continue;
				case 11u:
					array3[17] = "temp";
					num = -185171555;
					continue;
				case 36u:
					array4[17] = "印尼语";
					num = -472455374;
					continue;
				case 6u:
					array3[12] = "$windows.~ws";
					array3[13] = "$windows.~bt";
					num = -1626626886;
					continue;
				case 33u:
					array3[18] = "tmp";
					array3[19] = "python27";
					array3[20] = "python36";
					num = -1965723611;
					continue;
				case 57u:
					array2[3] = "ja-JP";
					num = -1151536337;
					continue;
				case 43u:
					array2 = new string[18];
					num = ((int)num2 * -1034022141) ^ -1956924774;
					continue;
				default:
					_mb = "zh-CN";
					return;
				}
				break;
			}
		}
	}

	static WindowsIdentity _200D_202C_202B_200D_202E_200D_200F_206D_206A_202B_206E_200C_202D_206A_206B_200B_206F_202A_202C_202D_200C_200F_206C_202E_200F_206B_200B_206C_202C_200B_206A_200C_202A_200D_206B_206F_202E_206F_206E_206C_202E()
	{
		return WindowsIdentity.GetCurrent();
	}

	static WindowsPrincipal _202A_202D_202D_200F_206A_202C_206C_200E_202B_200F_200F_206E_202D_206F_202A_202A_200D_206D_200B_200F_206A_206F_200D_200B_200B_202B_200D_202C_200B_202A_200C_202C_202D_202E_202D_206D_200D_206B_206E_202A_202E(WindowsIdentity P_0)
	{
		return new WindowsPrincipal(P_0);
	}

	static bool _200F_206E_206C_206F_200C_206F_206E_202C_202D_202E_200E_200C_200C_200E_200F_200C_200D_202C_202D_206E_202E_206B_206D_206D_200C_200E_206C_200B_200B_200C_206E_202D_200E_200D_200C_200E_200F_202D_206F_200E_202E(WindowsPrincipal P_0, WindowsBuiltInRole P_1)
	{
		return P_0.IsInRole(P_1);
	}

	static int _200B_200D_200D_202D_202A_206E_200D_200E_206F_206D_206F_206D_202A_200C_202D_206C_200C_206F_206B_202D_202E_202C_206B_206B_200F_202E_200C_206E_202C_200E_202D_206A_206E_200E_200D_206B_202B_202D_202B_206D_202E(byte[] P_0, int P_1)
	{
		return BitConverter.ToInt32(P_0, P_1);
	}

	static string _202E_200B_200C_200E_206C_202B_200C_202E_206B_200B_202B_202B_200C_200E_200F_202B_200D_206A_202A_202B_206A_202D_202E_200C_206E_200C_202B_200F_200B_206C_206E_202E_200B_200B_200B_202A_200C_200B_202E_206E_202E(string P_0)
	{
		return Path.GetDirectoryName(P_0);
	}

	static string _206D_202D_200C_206A_202E_206E_206B_206A_200D_200E_206A_200B_202E_202B_200C_200C_202C_202E_206B_202E_200E_206D_200F_202D_206E_206F_206D_200E_206B_206A_202E_200F_206A_200F_202C_200C_200F_202C_202A_202B_202E(string P_0, string P_1)
	{
		return P_0 + P_1;
	}

	static string _206F_202C_200D_206E_206F_202A_206C_206A_202B_206E_202C_206E_200D_206C_200B_202B_206E_206C_200E_200C_206E_202A_202D_202B_206C_206A_202A_202D_200B_200C_200C_206D_206C_206B_200D_200B_202C_202E_200F_206F_202E(string P_0, string P_1)
	{
		return Path.Combine(P_0, P_1);
	}

	static bool _206E_202D_206D_206B_202C_202D_202B_206C_206A_206B_206C_200F_200D_202D_202A_206E_200C_200F_206E_200D_206B_202B_202E_202B_200C_206C_206E_206A_202E_206D_206B_200D_206B_202C_206B_202D_202A_202B_202C_202A_202E(string P_0)
	{
		return File.Exists(P_0);
	}

	static FileVersionInfo _202B_206C_206C_200B_200F_202B_200F_206A_200E_206C_206C_206C_200B_206C_202E_202C_202E_206E_206D_200E_202A_202D_206B_206E_202A_206B_206C_206B_200D_202A_200E_206D_206B_206F_206D_202C_206C_200F_202B_206C_202E(string P_0)
	{
		return FileVersionInfo.GetVersionInfo(P_0);
	}

	static string _200F_206C_202C_206F_200E_206C_200E_206A_200D_202D_202A_200C_202E_206F_202C_200D_200D_206A_200E_200B_206F_206C_202D_202E_200D_202D_202D_202C_200D_206D_200F_200C_206D_200D_206D_206A_206A_202C_202C_206C_202E(FileVersionInfo P_0)
	{
		return P_0.FileVersion;
	}

	static bool _202B_206B_206B_206E_206C_206B_200C_200B_202E_206F_200D_206E_202B_206E_206D_206B_206E_202B_200C_202D_206F_200B_200F_202C_200E_206C_202A_202A_202B_200D_206E_202E_206C_206B_200E_200D_206F_206E_206D_200D_202E(string P_0)
	{
		return string.IsNullOrEmpty(P_0);
	}

	static string _202A_202C_200F_206C_206B_202B_206B_202C_202D_200E_206A_202D_200C_200F_200F_200D_206B_206B_200D_206B_202A_202E_202D_206B_202E_202A_206A_206E_206B_206D_206E_200D_200B_206D_202A_200E_202A_206C_200C_202E(string P_0)
	{
		return P_0.Trim();
	}

	static string _202A_202E_206A_202E_202A_202C_200B_206E_202A_202E_200F_200B_206B_200C_200D_202A_206B_206A_206B_202A_206A_206E_200E_202C_200B_202C_200E_200B_202C_206C_200D_206A_206E_202E_206C_202E_206D_206A_200D_202A_202E(FileVersionInfo P_0)
	{
		return P_0.ProductVersion;
	}

	static int _202A_206A_200B_206A_202A_200B_202D_206E_202E_206C_202E_200E_202E_206C_202D_202C_200D_202C_202D_206C_200C_202B_206B_202E_200F_200E_200D_206A_202A_206A_202D_202D_202A_202A_206E_202A_206E_202C_206D_202E(string P_0)
	{
		return P_0.Length;
	}

	static string _200E_202E_206F_202D_202E_206F_200D_202A_206D_202B_200B_206E_202B_206E_206D_206F_200D_202B_200C_200B_202C_200B_206E_206A_202D_202D_200B_202B_206B_200D_206C_206B_206A_206F_200D_200F_202D_202D_206F_200F_202E(string P_0, string P_1, string P_2, string P_3)
	{
		return P_0 + P_1 + P_2 + P_3;
	}

	static string _200D_200E_200D_202C_202D_200F_200B_202D_202A_202D_202D_206A_200C_206F_200C_200D_200F_202B_206F_202B_206B_202E_206D_206F_200E_200C_206D_200D_202C_202C_200D_202C_200D_206B_206B_202E_202A_206E_206E_200C_202E(string P_0, string P_1, string P_2, string P_3)
	{
		return Path.Combine(P_0, P_1, P_2, P_3);
	}

	static string _202B_200E_200D_206A_202A_202E_200B_200E_206B_200B_206C_206D_200C_206D_200F_200F_206C_200F_206C_206B_200C_200F_202B_200D_206A_200B_200C_202A_206F_200E_200C_200C_202B_202E_200E_200D_206D_202C_200E_206F_202E(Exception P_0)
	{
		return P_0.Message;
	}

	static Encoding _206B_202E_206F_206B_206C_202B_206E_206F_200B_200C_202B_202A_206D_200B_206C_202C_200C_202A_206D_202E_200B_206C_202A_206A_200E_202D_206F_206E_202D_200C_206F_202A_202B_200E_200D_200C_202E_206F_200C_206C_202E()
	{
		return Encoding.UTF8;
	}

	static string _202D_202E_206B_202D_206D_200E_206F_206B_202C_202D_206B_200C_200C_206C_200B_202B_200E_202B_202A_206A_200B_206C_206E_202E_206F_206B_200E_206C_200B_206A_206B_206B_200B_206B_206D_200B_206B_200E_206C_206B_202E(string P_0, Encoding P_1)
	{
		return File.ReadAllText(P_0, P_1);
	}

	static int _200F_200D_206B_206E_206C_202C_200F_206E_202A_206B_200B_200B_200B_206A_202B_202D_206D_200D_206B_206A_202B_206F_206E_206D_202D_200E_200B_200F_206C_202C_202A_200E_202A_202D_200F_206B_202B_206D_202C_206D_202E(string P_0, string P_1)
	{
		return P_0.IndexOf(P_1);
	}

	static int _200D_202D_206D_206F_206E_200D_202A_200B_202C_206A_206C_202D_206B_202A_200D_202A_202E_202E_200E_200C_206B_206B_206E_206A_206D_206F_206E_206E_202C_202E_202C_206B_200C_202E_202C_206F_206C_202A_202D_206E_202E(string P_0, char P_1, int P_2)
	{
		return P_0.IndexOf(P_1, P_2);
	}

	static string _206A_200D_206F_202E_202D_200D_202E_202C_202E_202E_202E_202B_206F_200D_206F_200D_200C_202B_202B_206B_200C_206D_206F_202A_202B_202C_202D_202D_200F_202A_206F_206F_200B_206F_200C_206B_200E_200F_206E_206C_202E(string P_0, int P_1, int P_2)
	{
		return P_0.Substring(P_1, P_2);
	}

	static int _206B_200F_200B_206B_206D_202E_202E_202A_206D_202B_200D_206B_206F_206E_202D_206C_200E_202D_206F_202E_200E_200B_202D_202E_206A_206C_206A_200F_202A_200D_202D_202E_206D_200D_202B_202A_202B_200B_202D_206D_202E(string P_0, string P_1, StringComparison P_2)
	{
		return P_0.IndexOf(P_1, P_2);
	}

	static string _206D_200E_202A_200C_202D_200C_200F_206B_200B_206B_206A_206D_206A_202B_202A_202E_200E_206B_202E_202D_202D_206C_202A_202C_206C_200E_200D_202B_200F_202A_202A_202E_200E_202E_206E_200E_206D_200B_200D_206F_202E(string P_0, string P_1, string P_2)
	{
		return P_0.Replace(P_1, P_2);
	}

	static int _202C_206E_206E_200B_202D_202C_206E_206B_206D_206B_200F_202E_206A_200E_206E_206A_206B_202D_206C_206D_206D_206F_202E_202C_206C_202E_206F_206B_206F_206A_202D_206C_200D_202A_202B_202B_206E_206C_202C_206D_202E(Array P_0, int P_1)
	{
		return P_0.GetLength(P_1);
	}

	static string _202A_206C_202C_200D_200B_200C_206E_202C_202B_202A_200F_200C_206F_200D_200D_206F_200D_206B_202B_202E_206E_206B_202A_202C_202B_206E_206E_206A_202B_200D_202B_206D_206B_200B_206E_202B_200E_202A_202E_202E_202E(string P_0, char[] P_1)
	{
		return P_0.TrimEnd(P_1);
	}

	static byte[] _200D_202B_206E_200F_202E_202E_206E_202D_202C_202A_206F_206D_206F_200C_202E_206E_200C_200F_206F_202C_206A_202D_200F_200F_200B_200E_206F_206D_200E_206B_202E_206F_202A_206F_202B_206F_200D_206A_206E_206D_202E(Encoding P_0, string P_1)
	{
		return P_0.GetBytes(P_1);
	}

	static char _202E_206A_206D_206D_202A_200D_202A_206B_200D_200C_200F_200F_200B_206F_202D_200E_202D_206F_202B_200D_200B_200E_206B_202E_200D_206C_206F_200B_200C_202D_202D_200E_200C_200B_202C_206B_202A_202C_202D_202C_202E(string P_0, int P_1)
	{
		return P_0[P_1];
	}

	static string[] _200B_200D_202A_200C_206F_202B_200E_200F_202A_200B_206D_206E_206F_206A_200D_206D_206B_200E_200C_200E_202E_202E_206C_206D_200B_202D_200C_202D_200F_206E_206D_206E_200C_206B_200B_206C_200E_206E_200C_206B_202E(string P_0)
	{
		return Directory.GetDirectories(P_0);
	}

	static int _206E_200B_206F_202D_202D_202C_206E_206C_202C_200E_202D_206A_200B_202C_206C_200C_206E_202A_200E_202D_202D_202B_206D_200B_202E_202A_200C_200F_200C_200C_206E_206E_206C_200C_200C_206A_200D_202C_206B_202A_202E(string P_0, char P_1)
	{
		return P_0.IndexOf(P_1);
	}

	static string _200E_200C_200B_200D_206B_206F_206A_200C_200C_200B_206E_202D_202C_200E_202B_202C_206B_200C_200B_206C_206A_206E_206C_200B_202B_200F_206D_202D_206B_202E_202A_206B_206D_202B_206A_202E_202C_202A_206D_202D_202E(string P_0, char[] P_1)
	{
		return P_0.Trim(P_1);
	}

	static object _200C_202E_206D_202B_206A_202E_200B_202D_202E_200E_206E_202B_206A_200B_202B_202E_206B_202D_200F_206D_202B_200B_202C_206D_202C_200D_206B_202B_206C_206F_206C_202A_206D_202B_200C_206A_206F_200D_200E_202A_202E(string P_0, string P_1, object P_2)
	{
		return Registry.GetValue(P_0, P_1, P_2);
	}

	static string _202A_202D_200C_206A_200F_202E_206C_206E_206F_200D_206E_202A_200B_202C_202A_206A_200B_206A_200F_206E_202E_202A_206B_200C_202B_200E_202C_202B_206C_206D_202E_200B_206B_202E_202E_202E_200F_206F_200F_202E_202E(string P_0)
	{
		return Path.GetFullPath(P_0);
	}

	static DateTime _202E_200D_200E_200C_200E_202B_206D_206A_206C_200F_206E_200C_200B_202D_206E_200E_202C_206B_206D_206B_200E_206A_206F_206D_206D_206A_206D_200C_206D_206F_202B_200E_202B_200F_200D_200D_200D_200D_206B_206F_202E(string P_0)
	{
		return File.GetLastWriteTime(P_0);
	}

	static string[] _202D_202D_200B_202C_202B_206A_206F_200F_200E_206E_206E_200C_202E_206C_202A_202C_202A_202C_202C_206A_200D_206A_202A_200B_206A_200E_202D_200E_202E_202C_206B_202E_202E_206C_206C_202C_200E_202D_200B_206C_202E(string P_0, string P_1)
	{
		return Directory.GetFiles(P_0, P_1);
	}

	static string _206A_200B_202C_206F_200B_202B_202C_206C_200D_200E_200B_206C_206B_200D_206B_206B_206B_202D_202A_200F_200E_206A_200B_206A_206B_202A_206F_200F_206E_206A_200C_206A_206F_200F_202B_202A_200E_202E_200E_206C_202E(string P_0)
	{
		return Path.GetFileName(P_0);
	}

	static bool _202D_200E_206B_202C_200B_200E_202A_200C_200F_200B_206B_200F_200C_206D_200B_200E_206D_200E_202D_200F_202A_202A_206D_202E_202A_200D_206A_202C_206C_202B_200F_206D_200B_206D_200E_206E_206A_202C_202D_202B_202E(string P_0, string P_1, StringComparison P_2)
	{
		return P_0.Equals(P_1, P_2);
	}

	static RegistryKey _206E_206B_202C_206D_206C_200C_206C_206D_206D_206A_206D_200F_206F_206D_202A_206F_202D_200C_206E_200F_206F_200F_200B_200D_206A_200E_202B_200F_206D_206F_200D_206B_206E_200F_200D_200D_202E_202B_202D_206E_202E(RegistryKey P_0, string P_1)
	{
		return P_0.OpenSubKey(P_1);
	}

	static string[] _206D_206C_200E_206E_202B_202B_202E_200D_206F_206A_202B_202A_202D_200D_206B_206C_202C_200B_206C_206B_206B_202B_200D_202E_200C_202A_200E_206A_202A_206A_206A_206A_202C_200D_200C_202E_202A_200D_206C_206C_202E(RegistryKey P_0)
	{
		return P_0.GetSubKeyNames();
	}

	static object _200D_200E_200C_200F_200E_206F_206C_202D_202A_200E_202A_206B_202B_202D_206E_206B_200B_202D_202B_202D_206C_206B_206D_206B_200B_206B_200C_202E_200B_206A_206F_202E_200C_202C_202E_200F_206E_206A_202B_202B_202E(RegistryKey P_0, string P_1)
	{
		return P_0.GetValue(P_1);
	}

	static void _206D_200C_206C_206E_200F_200C_200F_200D_202D_206D_202A_206A_200D_206D_202B_202E_200D_200F_206D_200E_206E_202A_206C_206C_200D_200E_206E_202B_202C_202C_202D_200B_206D_200E_206F_202E_206F_206D_200D_206B_202E(RegistryKey P_0)
	{
		P_0.Close();
	}

	static DriveInfo[] _200D_202C_200B_200D_200F_202A_206A_206C_202B_206F_202D_206C_202C_206E_206C_202A_200E_200D_206F_202A_206D_200D_202E_202A_202A_200F_202A_206A_200E_202E_202B_206B_202A_206E_200E_200B_206C_200B_206D_202B_202E()
	{
		return DriveInfo.GetDrives();
	}

	static DriveType _206C_206D_200D_206C_200C_200F_206D_206E_200F_200D_206E_200E_202D_202D_206D_206B_206B_200F_206C_206F_200D_200B_206D_202B_202A_206A_206A_202A_202C_206D_206B_202B_200C_206E_206A_202C_206C_206F_202C_206C_202E(DriveInfo P_0)
	{
		return P_0.DriveType;
	}

	static bool _200D_200D_200D_200B_202E_206B_206E_206F_202D_202C_200C_206E_202E_202C_206D_200E_200B_202B_202E_200F_206F_206A_206F_206A_200C_200B_202D_202D_202A_200F_200D_202E_202B_200F_202D_200F_200E_200B_202E_202D_202E(DriveInfo P_0)
	{
		return P_0.IsReady;
	}

	static DirectoryInfo _206F_202E_200F_202C_206B_200E_206A_202D_206D_206F_200B_200F_206D_200F_206B_206D_206B_200C_206D_202A_206C_202A_202A_202A_200C_202C_202B_202E_200B_200B_206F_202A_202E_202B_202B_206D_206B_206C_200F_206C_202E(DriveInfo P_0)
	{
		return P_0.RootDirectory;
	}

	static string _202C_206C_202A_200F_200B_200B_200C_206F_202E_200D_206D_206A_200B_206C_200B_200F_206C_206B_200D_206C_202B_206C_202B_202B_200C_206E_202C_200D_200B_206C_206E_206E_206B_200E_202A_200B_202D_202C_202B_202E(FileSystemInfo P_0)
	{
		return P_0.FullName;
	}

	static Process[] _206E_202D_206C_202C_206E_202C_200F_202C_200C_206B_202A_202E_200C_200B_200B_200F_202A_206B_200B_206D_202D_202D_200D_200E_202A_202C_206A_202B_200E_206F_200C_206B_202C_200C_200B_200E_206A_202A_206C_202E(string P_0)
	{
		return Process.GetProcessesByName(P_0);
	}

	static void _206E_202B_202A_206A_200B_206F_202B_206A_202C_200B_202E_202C_202E_206D_206C_206A_202B_202E_202B_206F_200F_206C_206E_206F_202D_206A_206F_200E_202E_206B_202B_206E_202C_200F_202D_202D_206F_202D_200C_206A_202E(Process P_0)
	{
		P_0.Kill();
	}

	static bool _200F_200F_202A_202B_202C_202A_206A_202D_202E_206D_200B_206E_200E_206F_206F_202C_206A_206C_206C_200F_206F_206C_202D_206D_202A_200D_202C_202B_206B_206A_206B_206C_200F_202E_200E_206F_200D_206C_202E(Process P_0, int P_1)
	{
		return P_0.WaitForExit(P_1);
	}

	static void _206B_200D_200E_206C_200E_202D_200E_202B_200F_202E_206A_206F_206B_202B_206D_202D_200E_200B_200D_202A_206E_200D_206E_202B_206F_202D_200E_202D_206C_202C_206B_200C_200C_206C_200B_206E_202B_206E_202A_202E(Component P_0)
	{
		P_0.Dispose();
	}

	static string _206E_200F_202E_200C_206E_202B_206E_206B_206A_206D_202C_202D_202C_200F_202C_200F_202A_200F_206A_200F_202D_206B_206E_206C_206E_202A_202C_200E_206A_206C_200F_202D_202A_202A_202E_202B_200D_202B_206E_206E_202E(string P_0, string P_1, string P_2)
	{
		return P_0 + P_1 + P_2;
	}

	static StringBuilder _206C_200F_206F_202B_200D_206F_200F_202D_200B_200D_200E_202C_200C_206C_200B_200D_206C_202E_200B_206B_202C_202C_202E_206C_202B_206A_202D_202B_200D_206E_200E_200D_202E_206F_200D_200E_202C_202A_200B_202C_202E()
	{
		return new StringBuilder();
	}

	static StringBuilder _206F_206E_202D_202C_202E_206D_200C_206C_206F_200C_206B_200C_206A_206D_202C_200F_200C_200E_202C_206D_206D_202C_200B_200E_202B_202B_200D_200E_200D_200C_202E_200B_206A_202B_206F_202A_200F_206A_206F_202C_202E(StringBuilder P_0, string P_1)
	{
		return P_0.AppendLine(P_1);
	}

	static StringBuilder _202B_200F_200F_206D_202B_200B_200D_202A_202B_200B_206A_200D_200B_202D_206B_200B_200C_200E_200B_202A_200B_202A_200B_202B_206E_200B_206B_202C_202E_200F_200E_200D_206C_206F_206F_202C_206E_206B_206C_206A_202E(StringBuilder P_0)
	{
		return P_0.AppendLine();
	}

	static string _206D_202C_200F_206F_202B_200E_202E_202A_202D_206B_202C_202D_200B_202C_202C_206E_200B_202B_202D_206B_202D_200F_200C_200F_200B_200D_206E_202B_206C_200D_206C_200C_202E_202D_200B_200D_200C_202E_202C_206B_202E(object P_0)
	{
		return P_0.ToString();
	}

	static UTF8Encoding _206A_200B_200E_206C_206A_202A_200B_200D_206E_202C_206D_200D_206E_200B_206E_206F_206F_206E_202A_206E_206D_206C_202B_200F_202B_200C_202A_206B_200B_200E_206B_202D_206E_206A_206F_202C_202A_200B_200C_200C_202E(bool P_0)
	{
		return new UTF8Encoding(P_0);
	}

	static void _200B_206A_206A_206A_202E_206A_206F_200D_206C_200D_200F_200F_200B_202B_206A_202D_202C_202A_200B_202A_202B_202A_206B_206D_206F_202D_200E_206F_202D_206F_206E_200B_206F_200D_202E_206A_202C_206F_206C_206C_202E(string P_0, string P_1, Encoding P_2)
	{
		File.WriteAllText(P_0, P_1, P_2);
	}

	static void _202B_206B_200F_202B_202C_200C_202C_206D_206D_200C_200B_206E_202D_200F_200E_200B_206A_202E_202D_200D_202B_202A_206A_206C_200C_206A_202E_200B_206E_202C_202E_200D_202E_206B_206B_206F_202A_202C_206E_206F_202E(string P_0, string P_1, string P_2)
	{
		File.Replace(P_0, P_1, P_2);
	}

	static void _202B_206A_206D_200C_206C_206C_206E_206A_206D_206B_206C_206E_200F_206F_202C_206A_200B_202E_200D_200F_200B_200F_206D_200E_206E_202E_202D_206C_202A_206E_200C_206F_202A_200E_206D_206F_202E_200F_206F_200E_202E(string P_0, string P_1, bool P_2)
	{
		File.Copy(P_0, P_1, P_2);
	}

	static void _202B_202C_200F_200E_206C_206E_206D_202A_200E_206A_206D_200E_202E_206B_202B_206D_206A_202E_202C_206E_202E_206B_200F_206F_202E_200C_206D_200E_206C_200F_202D_202D_200B_206D_202D_206C_206E_206F_200C_206E_202E(string P_0)
	{
		File.Delete(P_0);
	}

	static void _200E_200F_202E_200B_206A_206C_200C_200B_206A_202D_206D_206F_200D_206A_206F_200B_202E_202C_206C_202E_202A_202E_202B_202B_206C_200B_202C_200F_206C_202E_206D_202A_202C_206B_206A_200D_200C_200E_200E_202D_202E(string P_0, string P_1)
	{
		File.Move(P_0, P_1);
	}

	static bool _206C_202A_202A_202C_202E_206F_200F_202E_200F_200C_202E_200C_206E_206C_200B_202C_202C_202E_200F_200C_200B_206C_202D_206B_206D_200B_206A_202C_202C_200B_202E_200F_206F_206B_200F_202D_200B_206E_206B_202C_202E(string P_0)
	{
		return Directory.Exists(P_0);
	}

	static string[] _202E_200D_200F_202C_200B_202C_202D_206B_202A_206C_206F_200B_200C_206B_206F_200E_202C_206E_200D_200F_200C_206D_206B_200E_202E_200E_200E_206C_206D_206B_202A_200B_206D_202A_206A_206F_200C_202C_206E_202C_202E(string P_0)
	{
		return File.ReadAllLines(P_0);
	}

	static bool _202C_206A_206C_202D_206B_206C_202E_206D_200F_200C_206D_200B_200F_202D_200F_202D_206F_206B_202D_200F_200F_200B_206E_206D_200E_200C_202D_200C_202C_206C_202B_200C_206F_202E_202B_206B_200C_206E_200D_200D_202E(string P_0, string P_1)
	{
		return P_0.StartsWith(P_1);
	}

	static string _202C_202A_200D_200E_206F_206A_202E_202D_202B_202C_200E_200F_206A_206E_200B_202E_206C_206E_206A_206D_200E_206A_202B_200B_206D_200D_202A_202C_202B_202D_202D_206F_200C_206B_206B_202E_206F_200D_200F_202C_202E(string P_0, int P_1)
	{
		return P_0.Substring(P_1);
	}

	static string _202C_200F_202D_206A_202E_206A_200C_206C_206A_200D_200C_206B_202A_206A_202C_200B_200E_206F_200E_202B_206D_200B_200E_206A_200B_206A_202D_206F_206C_206F_206F_200F_202A_200E_202A_202D_200C_206D_206F_206A_202E(string P_0)
	{
		return P_0.ToLowerInvariant();
	}

	static bool _202D_202B_202A_206B_202D_206B_206E_206F_206B_206D_202E_200D_202C_206D_206A_200D_206F_206B_206A_202A_200E_202A_200B_202A_206F_200F_202A_202B_200C_206B_200E_206E_206F_202C_200B_202E_206C_200E_202E_202E_202E(string P_0, string P_1)
	{
		return P_0 == P_1;
	}

	static string _200B_200C_200C_200E_202C_206E_206C_200B_200F_206C_206B_206C_200E_206E_206C_200D_200C_200B_206E_206F_206D_206B_202C_200F_200F_206D_206E_200B_200E_206C_200C_202E_200B_206C_202C_200B_206C_202A_200C_202D_202E(string P_0, char P_1, char P_2)
	{
		return P_0.Replace(P_1, P_2);
	}

	static void _206F_202E_206E_202B_200D_200F_206C_202B_206E_206B_206A_200F_202D_202C_206A_200C_200B_206A_200C_206C_202E_200E_206D_200D_206C_202A_206C_200E_206C_202B_202B_206C_200D_202D_200B_200B_200D_200F_202D_206A_202E(IDisposable P_0)
	{
		P_0.Dispose();
	}

	static RegistryKey _200C_202E_200C_206D_202C_206A_200D_200D_206B_206C_206A_200F_202A_200F_202E_206A_202B_202B_206C_202C_200D_206D_200B_200D_200B_206A_200B_200E_200C_200C_206E_202A_206A_206D_202B_202D_202D_200E_200D_206F_202E(RegistryKey P_0, string P_1)
	{
		return P_0.CreateSubKey(P_1);
	}

	static void _200E_202B_202B_206B_200E_202A_206F_206A_202D_200B_200E_206F_202C_202B_200C_206D_200E_206C_206A_206B_202B_206D_200F_206A_202C_200F_200C_202B_206A_206A_202B_202A_202C_202E_206B_206F_206D_202A_200D_202B_202E(RegistryKey P_0, string P_1, object P_2, RegistryValueKind P_3)
	{
		P_0.SetValue(P_1, P_2, P_3);
	}

	static bool _200B_202E_200F_206F_202D_206C_206E_206E_206F_206E_202C_206F_200B_200B_206A_200E_206A_206E_206E_202B_206C_206F_202C_206C_206F_202E_206F_200D_200D_202A_200C_202E_206A_206F_202B_206A_200B_202E_202A_206F_202E(string P_0, string P_1, StringComparison P_2)
	{
		return string.Equals(P_0, P_1, P_2);
	}

	static StringBuilder _206F_202D_202C_206E_202B_206A_202E_200E_206D_202D_206A_200B_200E_202D_206F_200C_200C_200B_206E_200C_200F_200C_206D_206F_206E_206B_202A_200D_206D_202A_202E_202E_202E_200B_200C_200E_206E_206B_200C_202C_202E(StringBuilder P_0, string P_1)
	{
		return P_0.Append(P_1);
	}

	static string[] _200C_200E_200C_206E_202A_202B_202B_202B_200D_206A_202A_206F_200D_202A_206A_202E_200C_206B_206B_206A_200B_202E_200B_202E_202C_200C_202E_202A_206F_206F_202E_200C_200D_206C_200E_202E_200C_200C_202B_206A_202E(string P_0, char[] P_1)
	{
		return P_0.Split(P_1);
	}

	static string _206A_202B_206D_202B_206C_206B_200B_206C_202B_202A_206D_202C_206B_202D_206C_202E_200C_200D_200F_200F_202C_202A_206E_202E_206C_200D_206F_202A_202C_206C_200B_206F_202D_200D_206D_200E_206A_206F_206B_206E_202E(string P_0, string P_1, string P_2)
	{
		return Path.Combine(P_0, P_1, P_2);
	}

	static FileStream _202D_200D_202D_200C_202C_200C_200E_206E_206E_206D_206D_202E_202C_202B_206C_200E_202C_206B_202B_202E_202C_206E_202E_206E_206D_206C_206B_202D_206A_206E_202E_200B_202E_202C_206F_206F_200C_200F_206F_206E_202E(string P_0, FileMode P_1, FileAccess P_2, FileShare P_3)
	{
		return new FileStream(P_0, P_1, P_2, P_3);
	}

	static long _206C_200F_200B_206F_202C_200F_206D_200D_206F_202D_202D_206B_202D_200C_202A_206E_206C_206B_202A_202C_200E_206F_200E_202C_206A_206D_202E_200E_202C_200D_206C_206A_200C_206B_200F_202A_202B_200F_202A_202C_202E(Stream P_0)
	{
		return P_0.Length;
	}

	static long _202C_202B_206E_202A_206A_200E_206F_202A_202C_206B_206B_206E_202D_200D_206A_206D_202B_200F_200F_200C_200C_206A_202A_206D_202E_200C_202C_200D_206F_206D_206D_200F_200E_200F_206A_206A_206A_202A_206B_206A_202E(Stream P_0, long P_1, SeekOrigin P_2)
	{
		return P_0.Seek(P_1, P_2);
	}

	static int _206C_200B_206A_206A_202B_202C_200E_200B_206B_200E_202E_200B_202E_202D_200F_206E_202B_206A_200B_200D_200D_206E_200C_206F_206C_202A_206B_206B_202A_202D_206B_202A_202B_206E_202E_206D_200F_206E_202C_200E_202E(Stream P_0, byte[] P_1, int P_2, int P_3)
	{
		return P_0.Read(P_1, P_2, P_3);
	}

	static string _200B_206A_202D_200E_200C_200E_200F_206F_200D_200D_202B_200C_206D_202C_206C_206F_206D_206F_200E_200F_202C_202B_200B_206C_206E_202D_200E_200C_206C_202B_202A_200E_200E_206A_206B_202C_202A_202C_200D_206C_202E(Encoding P_0, byte[] P_1, int P_2, int P_3)
	{
		return P_0.GetString(P_1, P_2, P_3);
	}

	static FileInfo _202C_200C_200C_202E_202B_206D_200E_200C_206A_206E_202D_202D_206E_202D_202C_206C_202E_206D_202C_206B_206A_206C_206D_202B_200F_206A_202C_202E_206E_200C_206B_206A_202E_206D_206E_206B_202E_206C_202B_200D_202E(string P_0)
	{
		return new FileInfo(P_0);
	}

	static long _202B_206A_200D_206D_200E_200E_202C_206E_202A_206C_202A_200C_202B_206E_202E_200D_202B_200B_202D_200B_200E_200D_200F_206B_200D_202E_206D_200B_200B_200E_206A_200F_200E_206C_206F_200F_202A_200F_202D_202E_202E(FileInfo P_0)
	{
		return P_0.Length;
	}

	static int _206F_206E_206D_206A_202B_202E_206F_206B_202E_202D_206C_206A_202D_200B_206E_200F_206C_206A_200F_202E_206A_202E_200F_206B_206E_206F_202B_202A_202E_200E_200E_202B_206C_200E_206F_202B_200B_206B_202D_202B_202E(string P_0, string P_1, StringComparison P_2)
	{
		return P_0.LastIndexOf(P_1, P_2);
	}

	static int _202D_200E_206A_206D_200F_200C_200C_202B_206E_200D_200D_206A_206A_206F_200E_202B_206E_200C_206D_202C_202C_202A_200F_206F_202C_202D_202D_200F_206E_200B_202D_206A_206F_206E_200B_206E_200E_202B_202E_200C_202E(int P_0, int P_1)
	{
		return Math.Max(P_0, P_1);
	}

	static int _206A_206D_206E_202B_206E_206A_202E_206D_206A_206A_202C_206A_202A_206E_200D_206F_206B_206A_202C_206E_200D_200E_206B_202D_200F_202C_206E_206F_200E_202B_200D_206E_200C_206C_200F_206E_206C_206B_206D_202D_202E(int P_0, int P_1)
	{
		return Math.Min(P_0, P_1);
	}

	static SHA1 _206E_206D_206F_202D_202A_202E_200D_200E_202A_202B_202C_202C_200B_202A_202C_202B_206F_202C_200F_206D_202D_200C_200B_200F_200E_202B_206C_200D_202A_206B_200E_202C_206D_206B_202B_200D_200D_200C_202A_206E_202E()
	{
		return SHA1.Create();
	}

	static byte[] _200D_200D_206E_202B_200B_200F_206D_206D_206F_202D_202A_200D_200C_206B_206A_202B_202A_206F_206E_202E_202A_202B_202C_200B_202D_200C_200D_206C_206A_206D_206E_206F_206C_200B_200B_202D_202C_202D_202B_200E_202E(HashAlgorithm P_0, byte[] P_1)
	{
		return P_0.ComputeHash(P_1);
	}

	static string _202C_206B_206F_200F_202A_200D_202E_206E_200B_206F_206A_206E_200F_202E_206F_200D_206D_200E_206C_206E_200D_200C_200E_202D_202C_202D_202D_202D_200C_206B_202B_206F_206E_202C_206F_200C_200D_202A_206E_202B_202E(string P_0)
	{
		return File.ReadAllText(P_0);
	}

	static string[] _202D_206B_206B_206F_206E_206F_206B_202C_200E_202B_202A_200D_200C_206D_200F_202A_206B_206E_202D_200D_200D_202C_202C_200F_206B_206E_200E_200D_206A_206F_200F_206C_202B_206A_206C_202B_200E_200C_206F_202A_202E(string P_0, char[] P_1, int P_2)
	{
		return P_0.Split(P_1, P_2);
	}

	static DirectoryInfo _206F_202B_200D_200C_202B_206A_206D_200B_200C_200B_202B_206D_200C_206B_206D_206C_200E_206A_206D_202C_206F_200D_200C_200F_206A_206A_202C_206E_206B_200D_202D_200F_206F_206F_206A_202B_202C_202D_200D_200F_202E(string P_0)
	{
		return Directory.CreateDirectory(P_0);
	}

	static void _202C_202A_200C_200D_202B_206E_202B_206D_202E_202C_202E_202B_200C_206E_206A_206F_200F_202B_202B_200B_202E_202C_206F_206C_200B_206D_200C_206C_206A_206C_206C_200F_206F_200E_202E_202B_200C_200F_200D_202E(string P_0, string P_1)
	{
		File.WriteAllText(P_0, P_1);
	}

	static string _206A_206A_206C_202C_202C_202C_202B_206E_206E_206F_200D_202E_206B_206F_200B_200D_202E_200D_206A_202B_206D_202C_202C_202B_206D_206C_200D_200E_206F_206A_200F_202B_206C_200C_202C_200B_202C_206A_202C_206B_202E(string P_0)
	{
		return Environment.GetEnvironmentVariable(P_0);
	}

	static string _202B_206C_206C_200B_200B_200B_200D_202B_202D_202A_200D_206C_206F_202B_200F_206E_200E_206A_200E_206A_200F_202C_206E_200B_206C_200B_202E_202A_200D_202D_200D_200F_200C_206D_206C_202A_206D_202D_200F_206A_202E(Environment.SpecialFolder P_0)
	{
		return Environment.GetFolderPath(P_0);
	}

	static string _200C_202D_202B_206F_206F_206B_200D_206A_206E_202B_206D_206D_206B_206A_200B_206C_202D_202E_202D_200F_200F_200B_202B_200C_206C_206A_206B_206E_206A_206A_206B_202E_202C_206A_202C_206A_206A_206C_202E_200C_202E()
	{
		return Environment.NewLine;
	}

	static TimeSpan _202E_200E_202C_200D_202A_202E_200E_206D_202D_206C_200E_206F_200B_202E_206B_206D_202C_202E_206A_206B_206D_202B_206A_202B_202A_202B_202B_202E_206D_202B_202C_206B_202B_206F_206F_200C_200E_206E_200D_200E_202E(Stopwatch P_0)
	{
		return P_0.Elapsed;
	}

	static Stopwatch _202D_206C_202C_202E_202A_200E_200F_202B_206C_200C_200C_206C_202D_206C_202B_200B_206A_206E_202D_206E_202A_200E_206E_202D_200C_206A_206C_206B_206B_206D_206A_202C_202D_202D_200D_206E_200D_202D_200D_206E_202E()
	{
		return Stopwatch.StartNew();
	}

	static RegistryKey _202A_206A_202B_202C_206D_202B_202B_200C_200F_202B_206B_200B_200B_200F_202B_206B_206D_202B_206F_206A_206D_202E_202A_206D_206A_206A_200C_200F_200B_206D_202A_206C_202A_200F_206C_200F_200F_202B_206E_200C_202E(RegistryKey P_0, string P_1, bool P_2)
	{
		return P_0.OpenSubKey(P_1, P_2);
	}

	static object _206B_200B_206D_206F_202D_206C_202C_206B_200E_200B_206E_206C_206E_206A_206A_200B_202A_200E_202C_206D_202A_202D_200E_206C_206A_206F_206F_200D_206A_206B_206B_202C_202C_200B_202D_200D_200C_206E_206F_206A_202E(RegistryKey P_0, string P_1, object P_2)
	{
		return P_0.GetValue(P_1, P_2);
	}

	static string _200F_202C_202E_202C_202E_200E_200F_206B_202B_200D_206A_202C_206C_202C_202A_202B_202E_200F_200E_202A_206E_206B_206A_202D_200D_206A_206E_202A_200C_202C_200B_206E_202A_206D_206C_206E_202B_200E_202A_202E_202E()
	{
		return Path.GetTempPath();
	}

	static string _202A_200B_202E_202A_206C_202C_206E_206C_202D_206D_206B_202D_200F_200C_200E_202D_200B_200E_206A_206F_202D_206A_206C_206B_200F_206D_200D_202C_206F_202C_202B_206C_206B_200F_206F_200F_200B_200D_200C_200C_202E(string P_0, string[] P_1)
	{
		return string.Join(P_0, P_1);
	}

	static DirectoryInfo _202D_206C_200C_206B_202C_202A_202C_202E_200D_202A_206E_200F_206D_206F_202A_200B_200C_202C_206D_202E_202E_200D_200E_206D_202D_200D_206C_200C_200C_200D_200B_200B_200E_202A_200C_206E_200D_202E_206E_206D_202E(string P_0)
	{
		return new DirectoryInfo(P_0);
	}

	static FileInfo[] _206C_206D_200E_202A_200D_206E_206D_202D_202A_206A_206A_200F_202E_200D_206B_202C_206D_200B_200D_206F_202C_200F_202B_200C_206E_206D_202C_206A_206A_200E_202C_206B_206C_206A_206E_202A_206F_206C_200F_206D_202E(DirectoryInfo P_0, string P_1, SearchOption P_2)
	{
		return P_0.GetFiles(P_1, P_2);
	}

	static long _202B_200B_206F_206C_202B_200F_206F_200B_206B_202D_206C_206E_206C_202C_206C_206F_202C_206D_206B_206C_206C_200F_202A_202C_206B_200E_206C_200B_202C_206D_200D_200F_202D_206F_202D_206D_206C_200B_200F_202A_202E(FileInfo P_0)
	{
		return P_0.Length;
	}

	static DateTime _206A_206C_200B_206A_206A_206F_200D_200F_206B_200E_206C_200F_200F_200F_202A_206F_206B_200E_202D_200D_200E_202D_202C_202E_202E_200C_206D_202C_206C_206E_202A_200C_202C_206B_202E_206D_200E_202B_200B_200F_202E(FileSystemInfo P_0)
	{
		return P_0.LastWriteTimeUtc;
	}

	static string _206E_202E_206C_202B_206E_206E_202E_206F_202E_200F_206B_206B_206E_202E_206B_200F_200C_206A_200F_202A_206A_206A_200C_202C_200E_206E_200B_206E_206E_202C_202C_206A_206E_206E_200C_202E_202D_202C_200B_206A_202E(object[] P_0)
	{
		return string.Concat(P_0);
	}

	static Assembly _206A_202B_200E_200F_202C_202A_206A_200D_200C_200C_202E_202B_206A_202E_200D_206D_206D_206E_202B_206D_200D_200B_202E_206C_206D_206D_200C_202A_200B_202A_206C_206E_200F_206F_202D_200C_202D_202B_206F_202D_202E()
	{
		return Assembly.GetExecutingAssembly();
	}

	static string _206F_202B_206E_200D_202C_202D_200B_206A_206E_202B_202C_206B_206D_200C_202D_200C_200E_202D_202B_206E_200C_206D_206F_206A_202C_202D_206E_202C_200D_200F_206B_206B_202B_202C_202E_200C_200D_200B_200D_206E_202E(Assembly P_0)
	{
		return P_0.Location;
	}

	static AppDomain _200E_202A_200F_202B_206D_200B_206A_200F_202D_206A_206B_202E_200D_206B_202A_200D_206C_202D_206E_200F_206B_206F_202A_206A_200E_206E_206C_200C_202C_206A_202B_206B_206E_200B_200B_202C_200C_206E_206E_202D_202E()
	{
		return AppDomain.CurrentDomain;
	}

	static string _206E_202C_200F_206F_200F_200E_200F_206C_200B_206F_202D_202E_200E_202C_206A_200E_202C_206B_202B_200E_206D_202E_206A_206A_200E_206D_202E_202C_202A_206F_200B_202E_200D_206A_206A_206A_200D_206E_202A_202A_202E(AppDomain P_0)
	{
		return P_0.BaseDirectory;
	}

	static string[] _200B_206B_202A_202B_206D_200C_206E_202C_206C_206B_202C_206A_202A_202D_202E_202D_202B_200B_206C_202A_206E_206C_200F_206E_202D_200E_206B_202E_206A_200F_206D_202A_200F_200D_206B_206B_206D_202E_202C_202A_202E(string P_0)
	{
		return Directory.GetFiles(P_0);
	}

	static void _202B_206C_200F_200D_206F_206D_200F_202B_206C_200F_206F_200B_202A_202B_202E_202E_200B_202A_206B_200C_206C_202A_206E_202D_200C_206B_206C_200D_206F_202E_206E_202E_200F_202E_200C_200C_206A_202A_206B_200C_202E(string P_0, FileAttributes P_1)
	{
		File.SetAttributes(P_0, P_1);
	}

	static void _206F_206C_206F_206B_206E_202A_206C_206C_206A_206E_206D_206E_202C_206F_202E_202C_202E_200F_200E_206A_202B_202B_200D_206B_202A_200D_206B_206F_200D_206F_202B_206D_202E_202A_202A_200F_202B_206A_200F_202E(string P_0, string P_1)
	{
		Directory.Move(P_0, P_1);
	}

	static void _206F_206F_200D_200C_202D_206A_202D_206B_200D_200C_202D_202C_202D_202E_206B_206F_206C_200F_200E_200F_200B_200B_202B_200C_206B_206D_202A_200E_200E_200C_202D_206A_202C_202E_202E_206A_200E_202A_200F_202A_202E(string P_0, bool P_1)
	{
		Directory.Delete(P_0, P_1);
	}

	static FileAttributes _206E_202D_206A_202D_202C_206B_202D_200F_202D_206D_206B_200D_200B_206D_202A_202E_206A_202D_202E_202C_202E_206A_206D_206D_202E_206A_206E_202A_206B_206C_206B_200B_202E_200B_200D_202B_202B_202B_200C_202D_202E(string P_0)
	{
		return File.GetAttributes(P_0);
	}

	static string _200B_206D_200E_200C_200D_200C_200E_200F_200E_200D_206C_206D_202E_202B_200D_206B_202C_202E_206D_206F_206B_206B_200D_202D_206E_206A_200B_202B_200F_200E_202D_200E_202C_202D_206B_206F_200D_202D_202B_206C_202E(string[] P_0)
	{
		return string.Concat(P_0);
	}

	static int _206C_202B_200C_200B_206C_206E_200E_200B_206E_200C_202A_206C_206D_200E_200B_202B_206A_200F_200E_202A_206C_200C_202A_206A_202D_202C_202D_202E_200E_206C_206B_202B_202A_202D_206F_202C_200C_202B_202E_200E_202E(Encoding P_0, string P_1)
	{
		return P_0.GetByteCount(P_1);
	}

	static bool _206F_200C_202C_200B_200D_206D_206E_206C_206F_202E_202B_206A_202E_202B_200B_206B_202D_202B_202C_202A_202E_200D_206C_200B_206F_200F_200E_200E_200D_206D_202E_202E_202D_200D_200C_202D_200D_200D_202D_206E_202E(string P_0, string P_1, StringComparison P_2)
	{
		return P_0.StartsWith(P_1, P_2);
	}

	static string _202C_206E_202C_206A_202D_202D_206F_202A_202E_200C_206B_202B_200B_206C_206D_202C_202E_202D_202A_206A_202A_206B_202D_206E_200D_206E_200E_206C_206D_202D_202C_206E_202C_200F_206B_206D_202C_200E_206B_206C_202E(string P_0)
	{
		return Path.GetFileNameWithoutExtension(P_0);
	}

	static void _206A_202B_202D_206C_206C_200E_206C_200C_200D_206D_202D_202A_200E_200E_200D_202A_202D_202E_200E_200B_202B_200F_200F_206A_200F_202A_206B_200F_206E_200F_206F_206A_206A_206F_202D_202B_206C_200F_200F_206E_202E(string P_0)
	{
		Directory.Delete(P_0);
	}

	static string[] _206B_202E_200F_202D_206F_202B_202E_200F_202B_206E_206C_200B_206A_202D_200B_200D_206A_202D_206D_200E_202D_206B_206D_206F_206C_206C_200F_200F_206C_206B_200C_206E_202B_202A_202D_200C_206B_200D_200D_202E_202E(string P_0, string P_1, SearchOption P_2)
	{
		return Directory.GetFiles(P_0, P_1, P_2);
	}

	static void _206F_200C_202A_206F_200E_206A_202A_200E_200B_206C_206E_202D_200E_206B_202D_200F_206E_200E_206B_206F_200C_206B_200B_200B_206A_202B_200E_200F_202B_202D_206C_206D_206A_200F_202B_206A_206E_200C_200E_200C_202E(Array P_0, int P_1, Array P_2, int P_3, int P_4)
	{
		Buffer.BlockCopy(P_0, P_1, P_2, P_3, P_4);
	}

	static SHA256 _200D_200B_202E_206B_202E_202D_206C_206A_200C_200C_202E_206A_200B_206E_206F_206B_202E_202D_200F_206D_206F_206F_202D_200E_200C_206B_206F_202B_202C_206D_200B_200C_200F_202D_202A_206E_200D_206A_206F_200F_202E()
	{
		return SHA256.Create();
	}

	static HMACSHA256 _206C_202E_206C_206F_202E_206B_206C_202A_202C_206A_202A_202D_202C_202B_202D_202E_200E_200E_202C_206E_202B_200F_202A_206D_202C_200C_200F_206C_206E_200F_206C_202C_206E_200E_206A_200B_206C_206F_206C_202A_202E(byte[] P_0)
	{
		return new HMACSHA256(P_0);
	}

	static RijndaelManaged _202B_206D_200C_206F_202C_200E_202B_200E_206E_202D_206D_202C_200E_202D_200F_206A_206A_206F_206C_206B_206E_202B_202E_206F_202C_200B_200C_200D_206B_200C_200F_202C_206B_200C_206C_206A_202E_206A_202E_200F_202E()
	{
		return new RijndaelManaged();
	}

	static void _206E_200C_200D_200B_200F_200E_206C_202E_200E_202E_206D_202D_206C_202C_200D_200B_202D_202A_206E_206F_200C_206A_202C_200F_206C_200E_200F_206F_202B_202C_200E_202D_202D_202E_200B_206A_202E_202A_206A_206C_202E(SymmetricAlgorithm P_0, int P_1)
	{
		P_0.KeySize = P_1;
	}

	static void _206A_202B_200F_206F_206F_206B_200C_206C_202B_200F_206E_200D_202D_200F_200C_206F_200B_206B_206A_206E_206D_206E_200C_200B_200C_206E_200E_200C_200D_202C_202D_200B_202A_206D_200C_206B_206B_202A_202C_202B_202E(SymmetricAlgorithm P_0, int P_1)
	{
		P_0.BlockSize = P_1;
	}

	static void _202D_200F_200D_206C_200E_202C_206B_202E_200C_202B_202D_202E_200F_200F_206F_202E_202C_202C_200E_200E_206A_202E_200B_200C_200D_202E_206F_202A_206D_202B_200D_200E_206F_206E_206E_202A_202D_206E_202E_202E(SymmetricAlgorithm P_0, CipherMode P_1)
	{
		P_0.Mode = P_1;
	}

	static void _200E_200C_206F_206E_202A_200E_200D_202C_206E_206B_206D_202C_202D_202E_206D_200E_202A_200E_206C_202C_200E_202E_202A_200D_202A_200C_206C_206E_206B_202A_200B_200F_202C_200D_200F_200C_200C_200C_200F_200C_202E(SymmetricAlgorithm P_0, PaddingMode P_1)
	{
		P_0.Padding = P_1;
	}

	static void _202A_200D_206B_206D_200F_200D_206E_206D_200F_206A_200C_206A_206A_200F_206D_206E_206A_202E_202E_200B_202C_206E_206D_200B_206D_202A_206A_200D_200D_200C_206D_200D_206A_200B_202B_202A_206B_206D_206B_202D_202E(SymmetricAlgorithm P_0, byte[] P_1)
	{
		P_0.Key = P_1;
	}

	static void _206D_206A_202C_206A_200E_200D_202D_206A_202E_206F_202E_206E_202D_202B_202D_206F_206C_200C_202B_202A_206E_202E_200B_206A_200F_200C_206D_200B_200C_202E_202B_202A_202B_202E_206B_200F_200B_206D_202C_206E_202E(SymmetricAlgorithm P_0, byte[] P_1)
	{
		P_0.IV = P_1;
	}

	static ICryptoTransform _206C_206D_202C_200F_206A_202D_200C_206A_206A_206F_200F_206B_202A_202E_200C_202A_206D_206F_200C_202A_206B_200C_206B_200C_200E_202C_206D_202B_200C_200C_200F_206D_206B_202A_200F_206E_206D_202A_200D_206F_202E(SymmetricAlgorithm P_0)
	{
		return P_0.CreateDecryptor();
	}

	static byte[] _200D_200E_206F_202E_206B_202D_206F_202B_200C_200F_202C_202B_206D_202E_200C_200E_206C_206E_202B_202D_206E_206D_206B_206E_202A_202E_200E_206D_202B_202D_202A_202E_202A_202C_202C_202E_200D_200D_200D_200C_202E(ICryptoTransform P_0, byte[] P_1, int P_2, int P_3)
	{
		return P_0.TransformFinalBlock(P_1, P_2, P_3);
	}

	static RNGCryptoServiceProvider _206D_206C_202D_200E_200E_200C_200B_202B_200E_206E_200D_200B_202A_200F_200B_202A_206D_200F_206D_206C_200B_202B_200F_200D_206A_202C_200E_200E_206B_202C_206D_206E_202A_202C_200D_206E_206C_206B_200B_200F_202E()
	{
		return new RNGCryptoServiceProvider();
	}

	static void _200C_202D_200B_206D_206C_202C_206E_202E_206D_200D_206D_200D_202E_202D_206F_202B_202B_206C_200C_202C_200F_206B_200E_206A_206B_200B_202B_206F_200C_206F_206D_206E_200C_202E_200C_200C_202A_200D_206E_200D_202E(RandomNumberGenerator P_0, byte[] P_1)
	{
		P_0.GetBytes(P_1);
	}

	static ICryptoTransform _200C_206D_202C_202A_206A_202D_206F_200E_202D_200D_206A_202C_202C_206E_200F_202A_206D_202D_206D_206B_202C_206C_200F_202C_206A_200E_206A_200C_202C_200D_202E_202E_200D_202C_206D_206C_200D_202C_200F_202E(SymmetricAlgorithm P_0)
	{
		return P_0.CreateEncryptor();
	}

	static byte[] _206E_202A_200E_202C_206C_202A_202A_206F_206A_200F_206C_200C_200C_200D_200D_202B_202E_200E_200B_206E_206E_206C_202A_202B_202A_202C_200B_202C_202D_200F_202B_202D_206E_200C_206D_200B_202A_202C_202E_200E_202E(string P_0)
	{
		return File.ReadAllBytes(P_0);
	}

	static ushort _206E_200B_206C_200B_202D_202B_202B_206D_206D_206B_200F_206D_202B_206C_206A_200B_206B_202D_200F_200D_200C_202D_202E_200E_206F_206D_202E_206B_200D_200F_202E_202A_206C_206A_206E_200E_200B_202B_200E_206A_202E(byte[] P_0, int P_1)
	{
		return BitConverter.ToUInt16(P_0, P_1);
	}

	static MemoryStream _202C_202D_200F_200F_206D_200F_206D_206B_206A_206A_206D_202B_206A_202C_206B_200D_202C_202E_202C_200F_202D_206F_200C_206E_206D_202E_202E_202D_200D_206A_200E_200C_206E_200E_206C_202C_202A_206B_200F_200C_202E()
	{
		return new MemoryStream();
	}

	static BinaryWriter _206B_202E_206F_202B_206C_200B_206F_200C_202A_202B_206D_200C_206C_200B_200F_206A_202C_202B_202B_202B_206C_206A_200C_202A_200D_206C_202A_200D_200D_206F_206F_206C_200D_202C_200F_200F_206D_206E_200B_202B_202E(Stream P_0)
	{
		return new BinaryWriter(P_0);
	}

	static void _202B_206B_200D_200F_202C_200F_206E_202A_202C_202E_202D_200D_206F_206F_200D_206C_200B_200C_206C_202D_200C_200D_200C_206B_200E_200F_202A_200E_200F_206E_202B_206E_202E_206E_200C_200B_206F_206E_206D_202B_202E(Array P_0, RuntimeFieldHandle P_1)
	{
		RuntimeHelpers.InitializeArray(P_0, P_1);
	}

	static void _206B_200C_200C_206E_206C_200B_200E_202B_206A_206D_202D_200B_206F_206C_202D_206E_200F_200B_206D_202B_200C_200F_202E_202A_202E_200E_206D_202C_206F_202E_206E_202E_202B_206E_206A_206B_206C_206F_202D_206D_202E(BinaryWriter P_0, byte[] P_1)
	{
		P_0.Write(P_1);
	}

	static void _206C_206F_206E_202C_200E_200F_200F_206B_200E_200C_200F_206C_206C_206E_202A_200C_206A_206A_206D_202D_200C_202D_206B_206E_206A_206B_200D_206D_206C_206C_200F_200C_206C_202B_202A_202D_206C_200B_202E_206C_202E(BinaryWriter P_0, int P_1)
	{
		P_0.Write(P_1);
	}

	static void _206C_206D_206C_206B_206B_200B_206E_206F_202B_206D_202C_206D_206F_202C_202D_206A_200E_200B_200E_206A_206A_206D_200B_200F_202B_202C_202C_200E_206E_202D_200F_200F_202B_206C_206A_206F_200E_206E_200D_200F_202E(BinaryWriter P_0, ushort P_1)
	{
		P_0.Write(P_1);
	}

	static void _206C_206A_200E_206B_200F_200B_200F_202A_200C_200D_202A_202A_206A_200E_202A_206A_206C_200F_206E_206B_206C_206D_200D_200B_202C_202A_200E_206C_202E_206C_200D_202A_202C_206D_206B_206B_200F_202E_202A_200F_202E(BinaryWriter P_0, byte P_1)
	{
		P_0.Write(P_1);
	}

	static void _202B_202B_206A_200C_202C_200D_202A_206E_206D_202E_202E_200C_202B_202E_202D_202E_202D_200F_202C_200C_200E_200D_206F_200B_206B_200F_206C_202D_202B_200F_206A_202C_206B_200B_206B_202B_206C_202E_206E_200E_202E(BinaryWriter P_0)
	{
		P_0.Flush();
	}

	static byte[] _202A_202E_206D_200D_200B_200C_206F_202E_200F_202B_200C_202A_206D_206E_202B_206A_202B_200C_200B_206D_200B_202E_202B_206E_200F_206F_206D_206A_200B_200D_206C_200D_200F_202C_202B_206F_206B_200D_206C_202D_202E(MemoryStream P_0)
	{
		return P_0.ToArray();
	}

	static FileStream _206B_206C_206A_200D_206F_200C_200C_206D_200B_202C_202B_200F_206B_200F_200B_202A_206D_206A_200D_206A_202A_202B_202C_202E_202A_200D_200B_202B_206F_200E_206E_200F_206C_206D_200C_206E_200C_202D_200D_200E_202E(string P_0)
	{
		return File.Create(P_0);
	}

	static bool _206C_200C_206C_200B_202D_206C_200F_200F_206D_200F_200B_200B_200B_202C_202C_200F_202A_200B_202A_206C_202B_200F_202D_206B_202A_202A_200B_200C_200D_206A_200F_206D_206F_202C_200C_202E_206B_202E_200D_200C_202E()
	{
		return Debugger.IsAttached;
	}

	static bool _202C_202E_200E_206A_200C_202E_200E_200B_202C_202E_202B_206D_200F_200E_206A_206A_202C_200E_206D_206F_206C_200C_202E_202D_206B_202A_202A_206E_200D_202E_202B_200E_206C_202B_202D_200C_202B_200B_200D_206F_202E()
	{
		return Debugger.IsLogging();
	}

	static Process _200B_206F_200E_206E_202E_202A_202E_206F_202A_200C_200D_206E_206E_200B_202A_202B_202C_202B_202D_200F_202D_202B_206E_202C_206D_200F_206F_200D_200E_200D_200D_200D_202E_200B_206E_202A_200D_200F_202C_202C_202E()
	{
		return Process.GetCurrentProcess();
	}

	static ProcessModuleCollection _200B_206A_200E_206D_206E_200E_200C_206D_200C_200E_200E_202B_206A_200C_206D_206F_202C_206F_206E_206B_206E_206C_202A_206E_206C_200E_206C_202E_200D_200F_206A_206C_200E_200E_200D_206F_206C_200E_206F_206D_202E(Process P_0)
	{
		return P_0.Modules;
	}

	static ProcessModule _206B_206E_206B_202D_202A_202C_206D_200B_202C_202C_200D_206A_200C_206D_206B_206F_202C_200B_206F_202E_206B_206B_202B_206B_206D_206B_206B_206D_202D_206C_200C_206D_200C_206E_202D_200F_200D_202E_206D_202E_202E(ProcessModuleCollection P_0, int P_1)
	{
		return P_0[P_1];
	}

	static string _206D_202E_200F_200F_206A_200E_200E_206A_200C_200B_202D_202D_206E_206C_206D_202C_200C_202C_202E_206E_202C_206B_206A_202C_200B_202B_206D_206D_202A_202A_202A_202A_206A_202D_206C_200E_202A_202B_200E_202C_202E(ProcessModule P_0)
	{
		return P_0.ModuleName;
	}

	static int _202D_206B_206B_202E_206B_206C_200D_206C_206C_206A_206E_206F_200B_202C_202A_200B_202C_206B_200E_200E_200E_206F_202C_202C_206A_202D_206E_202B_200C_206B_200E_202E_206E_202B_202C_206E_202A_200B_200F_200F_202E(ReadOnlyCollectionBase P_0)
	{
		return P_0.Count;
	}

	static Process[] _206E_206B_202A_200F_206D_200E_206E_202C_200C_206D_206A_202E_202D_206A_202C_200E_206A_206A_200B_200C_200E_202E_202E_202A_202E_202A_200C_202B_206E_200E_202D_206A_206F_200B_200C_200E_206D_206F_202E_206D_202E()
	{
		return Process.GetProcesses();
	}

	static string _200F_206C_200D_206C_206F_200D_200D_202B_200F_200B_200B_200D_206B_202D_206F_200B_202E_206D_206A_200B_206A_206C_200C_202A_202A_202A_202A_202B_206E_200D_202E_206E_202D_206D_202C_206B_202A_206E_200F_202D_202E(Process P_0)
	{
		return P_0.ProcessName;
	}

	static string[] _202A_206C_202C_206A_202D_202D_206B_206B_206B_206C_200C_200C_202B_200B_200E_206E_202C_200F_202C_200F_200E_202D_202B_202B_200E_206F_200B_206E_200D_200C_202E_206D_206C_206B_202C_200B_202D_206E_206F_200E_202E(Assembly P_0)
	{
		return P_0.GetManifestResourceNames();
	}

	static bool _202B_200D_200B_202A_200E_206C_200F_202B_200D_202D_206D_202E_202C_200B_200B_206F_202B_206C_200C_202C_202B_200E_202A_202A_202A_206F_200F_206C_200E_200B_206B_202D_206D_200B_202B_206B_202C_200D_200D_206C_202E(string P_0, string P_1, StringComparison P_2)
	{
		return P_0.EndsWith(P_1, P_2);
	}

	static Stream _200D_206E_200F_200E_202B_202C_202B_206F_200D_202D_200F_206D_200D_200B_206E_206F_206A_200E_200F_202B_202D_200F_206C_206B_206A_202D_202C_202A_202A_206C_206F_200C_200B_206C_206C_200B_200D_206A_200D_200F_202E(Assembly P_0, string P_1)
	{
		return P_0.GetManifestResourceStream(P_1);
	}

	static void _200B_206B_206B_202D_206C_200D_206F_202A_200B_202C_202E_206B_206B_206C_206F_200F_206C_202D_202A_202E_202A_202B_206D_200F_200B_200D_206A_200C_200C_202C_202D_200B_206C_200D_206B_200E_202D_206B_200F_206C_202E(Stream P_0, byte[] P_1, int P_2, int P_3)
	{
		P_0.Write(P_1, P_2, P_3);
	}

	static string _200E_206B_206E_206B_206B_202D_202A_202C_206E_202A_200D_206F_206E_206A_200C_200F_200C_200D_200F_202B_206B_200C_206D_206B_206F_202C_202A_202B_202A_202D_206A_202C_206C_202B_202B_200C_206C_202E_200C_202B_202E(Encoding P_0, byte[] P_1)
	{
		return P_0.GetString(P_1);
	}

	static bool _200E_202B_202D_202A_200F_202C_200F_206D_202E_206C_202D_202E_200D_202B_206F_202B_200D_206C_206A_200C_206F_202E_200D_206E_206E_200C_200D_200C_200C_200E_206C_202D_206C_202D_206D_202C_206F_200E_206B_202A_202E(string P_0, string P_1)
	{
		return P_0 != P_1;
	}

	static void _202B_202B_200D_200E_206A_200B_200D_202A_202E_202E_206F_206C_200F_202B_206A_202E_206F_200B_200C_206A_202A_206C_202A_202D_200C_202C_202B_200C_206B_206A_202B_200F_202A_206B_200D_200C_206F_200D_202B_200E_202E(string P_0, byte[] P_1)
	{
		File.WriteAllBytes(P_0, P_1);
	}

	static void _200B_202A_206B_202E_206C_206D_206D_202D_202E_206D_206C_206F_200C_200B_206A_200D_200E_202E_206C_200D_200D_200F_202A_202D_202B_200F_200F_200C_206A_202C_202C_200D_202E_200F_200C_202D_206E_200D_206A_202B_202E(Stream P_0, Stream P_1)
	{
		P_0.CopyTo(P_1);
	}

	static bool _200E_202B_206F_206E_200B_202A_200E_206B_200D_206D_206E_206C_202E_206A_202C_202C_202C_202A_202D_202D_200E_206F_200B_206C_202A_202C_202D_202E_206E_206A_206B_206C_206F_202B_202D_202E_202C_200B_206B_200C_202E(FileSystemInfo P_0)
	{
		return P_0.Exists;
	}

	static ProcessStartInfo _206B_206D_202B_200C_206A_206B_202B_202C_200D_206A_200F_202D_200E_202C_200E_200B_202B_206E_206C_202A_200B_200B_206D_206C_202E_202C_202B_200F_206B_200E_200D_202C_202C_202D_202D_206E_200B_202D_202C_202C_202E(string P_0, string P_1)
	{
		return new ProcessStartInfo(P_0, P_1);
	}

	static void _202C_206A_202D_206F_206F_200E_200D_202B_202E_206D_206C_202B_206E_206B_200B_206B_202D_202E_202E_200B_206F_206E_206A_200B_202E_206F_200C_200F_202C_200E_200D_206E_206E_206B_206D_200B_202D_202D_202D_202C_202E(ProcessStartInfo P_0, bool P_1)
	{
		P_0.UseShellExecute = P_1;
	}

	static void _202E_206A_202A_206C_206B_202B_202E_206B_206D_206F_200C_202B_202E_202E_202D_202C_202B_202E_202D_200E_206C_200F_206A_206C_200E_202D_200E_200D_206A_200C_202D_206B_206C_206C_206B_200F_206A_206D_200C_200C_202E(ProcessStartInfo P_0, bool P_1)
	{
		P_0.CreateNoWindow = P_1;
	}

	static Process _202B_202C_206B_202B_206E_202B_202D_200D_206D_206F_206D_200E_206B_206C_202C_200F_206F_202D_200D_202D_206B_206F_200C_202D_200E_202A_202A_206C_206E_206F_206D_200C_200D_202A_200C_202A_206F_202C_206F_202C_202E(ProcessStartInfo P_0)
	{
		return Process.Start(P_0);
	}

	static void _200D_206E_206B_200D_206A_202B_202E_200F_206F_202E_200C_202A_200D_206A_200E_206D_200E_202B_202C_200F_206C_200F_202D_206E_206E_200B_206F_200B_202E_200F_202B_200E_200B_200F_200B_202E_206C_202E_206E_200D_202E(int P_0)
	{
		Thread.Sleep(P_0);
	}

	static Encoding _206A_206E_200B_206B_200C_202B_200D_206E_200C_202B_206A_200D_200C_206F_202A_202D_206E_202B_202A_206D_206A_202A_200C_206F_200B_206C_200C_206A_206C_206E_200B_200C_202B_202A_202A_206B_206A_202D_206D_202A_202E()
	{
		return Encoding.ASCII;
	}

	static string _206E_200D_206E_200F_206F_200F_206F_200B_202C_200E_206B_200B_200E_202C_206E_206E_202C_200E_202C_200D_206D_206F_202C_200C_200F_202E_200D_200B_206B_202D_206E_206D_202B_202D_200F_202C_202B_206D_200D_206C_202E(object P_0, object P_1, object P_2)
	{
		return string.Concat(P_0, P_1, P_2);
	}

	static FileStream _202C_206B_200D_206E_200F_200E_206F_200C_200E_206C_200B_200C_202D_200C_200E_202D_206C_200E_200C_202D_202E_200F_202C_206F_202E_202C_200D_206B_200B_206F_202C_206C_200F_206A_200F_202E_206C_200F_202E_202D_202E(string P_0)
	{
		return File.OpenRead(P_0);
	}

	static StringBuilder _200D_200D_202D_206B_202B_200C_206C_200B_202B_206A_206A_206C_206C_206E_206F_206E_200F_206D_200C_202E_200F_200C_202D_200F_200B_200F_202A_206D_200C_200C_206D_202C_200D_200E_206A_206B_200D_200C_206D_206A_202E(StringBuilder P_0, char P_1)
	{
		return P_0.Append(P_1);
	}

	static StringComparer _200D_200D_206A_206A_206F_202D_200E_200C_200F_206F_206C_202A_206D_200E_202B_202A_202A_206F_202A_200D_200D_200B_202D_200B_202E_200B_202E_206F_202E_200E_206B_202E_206F_202A_202C_202E_200B_200F_206D_206F_202E()
	{
		return StringComparer.OrdinalIgnoreCase;
	}

	static StringBuilder _200C_202B_206A_206D_202B_202B_200C_206B_202A_200B_200D_206B_202C_206A_200E_206A_206A_202B_202D_202E_206B_202B_206D_202E_202E_200E_206E_200D_200C_206E_200B_200E_202A_200F_200C_206A_200E_202B_202B_202E_202E(StringBuilder P_0, long P_1)
	{
		return P_0.Append(P_1);
	}

	static string _200B_206F_200D_206B_202E_202E_200B_202E_202E_200E_206B_206D_200D_202E_206A_206B_206B_206A_206D_200D_202D_202C_206B_200B_202E_206B_202A_202D_200C_206F_206D_202E_200C_206E_200C_200C_200B_206A_206C_200F_202E(object P_0, object P_1)
	{
		return string.Concat(P_0, P_1);
	}

	static StringBuilder _202D_202B_206C_202E_200B_206E_206A_200B_200B_206F_200D_206B_202A_200E_200F_206B_206B_200F_200C_202B_206B_200B_202A_200F_200E_200C_206F_202D_202D_206D_202E_206A_200F_200C_202D_202E_202D_206E_202D_202B_202E(StringBuilder P_0, int P_1)
	{
		return P_0.Append(P_1);
	}

	static bool _206D_206E_206C_200D_202B_200E_206E_202B_200F_202A_200B_202E_200E_200D_206A_202D_200D_202C_200F_200C_202A_202A_202B_200C_206B_202A_202B_202E_202D_200B_202E_202E_202D_202E_202A_202A_202B_206C_202D_206A_202E(Process P_0)
	{
		return P_0.HasExited;
	}

	static ProcessStartInfo _206B_200D_206D_206B_200D_200F_202D_206F_206F_202E_202D_206B_206A_200B_202A_206A_206E_200D_202E_200B_206A_202A_202D_200E_200C_206B_200D_206C_206E_206E_200C_200F_206C_206A_202C_206B_206B_202A_200C_206F_202E()
	{
		return new ProcessStartInfo();
	}

	static void _206E_206D_200C_206F_200E_200D_206C_202B_206C_200F_202D_200E_206B_202E_206F_200C_206B_206C_202B_202A_206D_206F_200F_206D_206D_206B_206F_206F_206A_206E_200B_206A_200E_200C_206D_202D_202E_206F_200D_206A_202E(ProcessStartInfo P_0, string P_1)
	{
		P_0.FileName = P_1;
	}

	static StringDictionary _200B_200B_202C_200D_202E_206A_202A_202B_206A_206D_200B_200C_206A_202D_202A_200C_202D_200D_202B_202C_202E_206E_202E_200E_200F_206D_200F_206D_206C_206E_206C_202D_200B_202B_200B_206C_200C_202B_200C_206F_202E(ProcessStartInfo P_0)
	{
		return P_0.EnvironmentVariables;
	}

	static void _206C_200F_202D_202A_206B_200F_200F_200D_202B_206F_202A_202B_206E_206E_202E_200F_202C_206B_202D_206D_206A_206C_206A_202B_206B_200E_206A_206B_202C_200F_206F_206C_206E_200F_200B_206B_202E_206D_202C_206B_202E(StringDictionary P_0, string P_1, string P_2)
	{
		P_0[P_1] = P_2;
	}

	static void _206E_200D_202E_202B_206F_202B_202D_200E_202D_202B_206A_200E_200B_206B_200C_206B_206C_206B_206A_202C_206D_206D_206E_202D_202B_202B_202D_200B_206B_202A_200F_200D_200E_200C_206D_200B_202A_202A_202B_200D_202E(ProcessStartInfo P_0, string P_1)
	{
		P_0.Arguments = P_1;
	}

	static void _206E_206B_206D_200B_200E_202A_202C_200B_200B_206D_206F_200D_202E_202A_202E_200E_206B_206E_202B_202D_200F_200B_206A_200D_206D_200D_206C_200C_206D_206A_200D_200C_202C_200C_202D_200F_206C_202E_202C_206F_202E(ProcessStartInfo P_0, bool P_1)
	{
		P_0.RedirectStandardOutput = P_1;
	}

	static void _202B_202C_206B_202D_206C_200B_202C_200F_206E_206C_206B_206B_202A_202D_200F_202A_206F_202E_200B_206C_202B_206B_206F_202A_200F_206D_200E_200B_206F_200F_202A_206A_202B_202D_202B_206D_206F_202B_202D_200E_202E(ProcessStartInfo P_0, bool P_1)
	{
		P_0.RedirectStandardError = P_1;
	}

	static void _200D_200F_206B_206E_202B_206A_202A_200E_206D_200D_206C_206E_200F_200F_200F_206F_206E_202D_206F_202A_200D_202D_200C_202B_202E_202A_200F_200D_200C_200E_206A_202B_202E_200F_206F_206D_200D_206B_202D_200F_202E(ProcessStartInfo P_0, string P_1)
	{
		P_0.WorkingDirectory = P_1;
	}

	static Thread _202E_206E_200B_200E_206A_200F_202A_206F_206D_206D_200D_206A_206C_202B_200F_202A_206A_206A_206B_206D_206C_202E_206C_200B_206B_206C_200E_206B_200B_200E_206C_202E_202D_206C_200C_202B_206A_206A_206A_202D_202E(ThreadStart P_0)
	{
		return new Thread(P_0);
	}

	static void _202B_200F_200D_206C_206C_206E_206A_206E_206E_206F_200D_200E_200F_202A_200D_200E_200E_206B_206E_200B_202E_206E_200E_200C_202A_206C_206E_200F_206D_202D_200E_202A_206A_206A_202D_206D_206F_202C_200B_206E_202E(Thread P_0, bool P_1)
	{
		P_0.IsBackground = P_1;
	}

	static void _200B_200D_202A_206A_200F_206A_200F_206D_200F_200D_200C_202B_206B_202D_200B_206A_202B_206B_200C_206E_206B_206C_206B_202C_206C_206C_202E_202A_202D_202C_206E_202A_202E_206C_206E_206B_202B_200B_202C_202A_202E(Thread P_0)
	{
		P_0.Start();
	}

	static double _206E_202A_206F_200B_206B_200E_206E_206E_200F_206C_206D_202E_200C_200B_202B_200C_206C_202B_200E_202E_200E_206C_202E_200E_202C_202B_200D_200D_206E_200C_202E_206A_202D_202A_200D_202C_202E_206F_200E_202D_202E(double P_0)
	{
		return Math.Round(P_0);
	}

	static StreamReader _202A_206F_202A_206A_206C_206C_206F_202E_200B_202C_200B_206E_206C_200B_200D_200C_206B_206B_202A_200B_202A_200C_206F_200E_200F_206B_202C_206E_206E_206E_202E_206C_200C_202C_202D_202A_200C_202B_206E_206C_202E(Process P_0)
	{
		return P_0.StandardOutput;
	}

	static string _206E_200E_206B_202E_202C_200B_206F_206C_202A_200F_200F_200D_206E_200B_200E_206E_200B_200F_200D_202E_202E_202B_202B_200E_200D_200E_206E_206C_200E_202D_206B_206E_206B_200B_200D_206F_206F_200D_200C_206E_202E(TextReader P_0)
	{
		return P_0.ReadLine();
	}

	static object _202D_200D_206A_200F_200F_206C_200F_202A_202D_206B_202D_206E_200D_206C_206D_202E_200F_202B_206A_206C_202C_202E_206A_206A_206E_206D_200B_202A_200F_202C_202B_206F_206D_202E_200D_206B_200F_202B_202E_206F_202E(Array P_0)
	{
		return P_0.Clone();
	}

	static DateTime _200D_202D_200E_200C_202B_206B_202E_200E_202A_200C_200F_206A_206B_206F_200F_206D_202D_206C_202C_200C_202C_206F_202D_206A_202D_206C_206A_200B_200B_202C_200F_206D_200E_200C_202E_202C_200D_202B_200B_202C_202E(string P_0)
	{
		return File.GetLastWriteTimeUtc(P_0);
	}

	static void _200B_206A_206F_200F_206B_200E_202A_200E_206B_206F_206D_202D_202B_200C_206E_200E_200D_202C_200D_206A_206E_202C_206A_202D_202C_206C_202E_200E_202C_206E_200E_206E_200B_200B_200C_202B_200F_202E_206E_206D_202E(string P_0, DateTime P_1)
	{
		File.SetLastWriteTimeUtc(P_0, P_1);
	}

	static int _200C_202D_206E_202C_200C_206E_206F_202D_200F_200E_200E_206F_206A_200E_206A_206B_202B_200D_200F_202A_206D_206A_206E_206A_200E_206B_206E_200E_206D_206E_206F_202E_206B_206F_200F_206A_200C_202C_200C_200E_202E(string P_0, string P_1, bool P_2)
	{
		return string.Compare(P_0, P_1, P_2);
	}

	static MemoryStream _206B_200B_200B_200E_202C_200F_202A_202A_206D_202C_206F_206B_200C_202E_202C_206C_200D_206C_202C_202C_206E_206C_202D_202C_206C_202C_206F_206C_202C_206C_206C_200C_202A_206E_200C_200E_200F_200D_206D_202D_202E(byte[] P_0)
	{
		return new MemoryStream(P_0);
	}

	static GZipStream _202D_202B_202C_202E_206B_200E_206D_206A_200D_202A_200C_200B_206C_202C_206A_206E_206E_202C_200C_202D_206E_206E_202D_202C_206D_200C_206A_202A_202B_200C_202B_206F_206E_200F_202E_200C_206F_206A_206F_200F_202E(Stream P_0, CompressionMode P_1)
	{
		return new GZipStream(P_0, P_1);
	}

	static bool _206A_206F_202C_200E_200F_200E_206E_202D_200F_202D_200B_200F_200B_202B_202B_200D_202A_200E_206B_202A_202C_202C_200E_200F_202B_202B_200C_202B_202D_202E_200B_202D_206D_202C_206B_206D_202D_206A_200E_206E_202E(string P_0, string P_1)
	{
		return P_0.EndsWith(P_1);
	}

	static Type _206E_202D_206A_202E_200C_200B_206E_206E_200E_206C_200B_206F_200F_202D_206F_206D_202E_206B_206D_206C_206B_206C_206C_200E_206A_206B_200D_200D_200C_206B_206C_202D_200F_200F_206C_206E_200B_200F_202D_202C_202E(Exception P_0)
	{
		return P_0.GetType();
	}

	static string _200D_202C_200E_200C_200D_206C_206A_206B_202D_206A_200E_202B_200B_200F_200E_202E_206E_202C_200D_200E_202E_202E_200B_200D_202E_206B_206E_202B_200C_206B_202E_206F_202D_200F_202E_202D_206F_200F_202B_202C_202E(MemberInfo P_0)
	{
		return P_0.Name;
	}

	static void _202D_200D_206D_202B_202C_206F_206B_202A_206C_200B_200F_202A_206C_202D_200F_202D_200D_206B_206B_206A_200C_206E_202B_202B_206C_200B_200B_206A_200C_200F_202E_206D_202A_202B_202C_202C_200D_202C_206B_202E(ProcessStartInfo P_0, ProcessWindowStyle P_1)
	{
		P_0.WindowStyle = P_1;
	}

	static int _200B_206B_206C_200C_206C_206F_206F_206C_200F_202D_200B_200D_206A_206A_202C_202C_202A_200E_200D_206F_202C_202B_206C_206A_206E_206E_202A_206E_206D_200C_206C_200F_206F_200E_200B_200B_200B_200D_206E_206A_202E(Process P_0)
	{
		return P_0.ExitCode;
	}

	static string _202B_200E_200F_202D_200F_206B_206F_206B_206C_202B_202A_206D_202A_200F_200D_200F_202B_202A_206C_202C_206D_202A_200B_200B_200D_206E_206A_202D_206B_202A_200F_202B_200E_202E_200D_200C_202A_206B_202A_206E_202E()
	{
		return Application.ExecutablePath;
	}

	static Encoding _202C_200B_200E_200C_206D_206E_200C_206A_206E_202E_202C_202E_206F_200D_206F_202B_202D_200F_202E_206D_202C_200B_200C_202A_202D_202C_206F_200E_206A_202D_202A_200F_206F_200E_206F_200B_202C_202D_206C_200F_202E()
	{
		return Encoding.Default;
	}

	static void _200D_200E_206D_206A_202B_200D_202D_206F_206A_202D_202A_206E_200F_202B_202E_202B_206F_200F_202C_206E_206D_202E_206A_206C_202D_200E_200F_202D_206C_200C_206D_206B_206D_206E_206B_202E_206E_206E_200E_206B_202E(string P_0, string[] P_1, Encoding P_2)
	{
		File.WriteAllLines(P_0, P_1, P_2);
	}

	static bool _200E_200B_200F_202B_202C_202C_206C_200C_206F_206C_202B_202B_200C_202A_206E_202E_206B_200C_206B_200F_202D_206A_200F_202C_200C_202A_202E_202E_202D_200B_202E_206C_202A_206A_200B_206D_206F_200F_202A_202E_202E(string P_0, string P_1)
	{
		return P_0.Contains(P_1);
	}

	static void _200F_206A_206D_206A_202A_202B_200B_202C_202B_200C_206B_206D_202C_206F_206B_206B_206C_206C_202C_206E_200B_200C_200E_206B_200B_202A_200C_200D_202A_200D_206C_200C_200F_200F_202A_206A_206F_200B_202A_206D_202E(string P_0)
	{
		Clipboard.SetText(P_0);
	}

	static void _206D_200F_202C_202E_200B_202D_206E_200C_200B_206D_200B_200D_202C_200B_206A_206A_202A_206B_200D_206C_202C_202B_206B_200F_206A_202E_206E_202A_206E_206C_202C_200E_202A_202A_200E_200D_206A_202D_200D_200D_202E(RegistryKey P_0, string P_1, object P_2)
	{
		P_0.SetValue(P_1, P_2);
	}

	static Type _202E_200D_202C_206A_206E_202D_202A_202B_200F_202A_206F_200F_200C_206E_206E_206D_206A_200F_202A_206D_202C_206C_202E_202D_200E_202B_200D_206F_200E_206F_202A_206A_200D_202A_200D_200F_200B_200F_206B_200E_202E(string P_0)
	{
		return Type.GetTypeFromProgID(P_0);
	}

	static bool _200F_202A_200D_206F_200C_206B_202B_202C_206F_206F_206C_202A_206B_206F_200F_206D_202C_200F_200D_200B_206C_202C_202E_200C_206A_202B_200D_200E_206C_202D_200B_206F_202C_206A_206B_202B_202D_206D_202C_202A_202E(Type P_0, Type P_1)
	{
		return P_0 == P_1;
	}

	static object _206A_200E_200E_202D_202D_202A_200F_200E_200C_200E_202C_202C_200E_206D_200E_206E_200E_206B_206E_200D_200C_200F_206C_200C_200C_206B_206F_202C_206B_200F_206F_206E_202B_202E_206E_200D_206B_200F_202A_206C_202E(Type P_0)
	{
		return Activator.CreateInstance(P_0);
	}

	static object _202A_206A_206C_200F_200F_202C_206C_206C_206C_200D_200E_206E_202C_200C_202D_200D_202D_200E_202B_206E_206D_206F_200D_202C_202E_206D_202B_202E_202D_200C_200E_202C_202A_202A_200F_202C_200F_200F_202A_202B_202E(Type P_0, string P_1, BindingFlags P_2, Binder P_3, object P_4, object[] P_5)
	{
		return P_0.InvokeMember(P_1, P_2, P_3, P_4, P_5);
	}

	static Type _206B_206F_202C_200C_202D_202C_202B_206B_202C_206B_200B_206F_202E_200D_202B_200D_206F_206A_206F_200B_206F_202E_200E_202D_200D_200B_206E_200C_202D_200D_206B_206A_200D_206B_200F_206A_206E_206F_202C_206E_202E(object P_0)
	{
		return P_0.GetType();
	}

	static string _206B_206B_206A_200C_202E_200E_202E_206E_200D_206D_200F_200E_206F_206A_206C_200D_202E_202C_200F_202D_206B_202B_200F_206B_206E_206D_206B_202B_200F_206C_202B_202E_206A_200C_200C_200B_206F_202E_202C_202E_202E(object P_0)
	{
		return Convert.ToString(P_0);
	}

	static Process _200E_206D_200B_200D_206D_200B_200D_200E_202A_206B_202B_206E_206E_200D_202E_200B_200D_200D_200E_202E_202D_206F_202E_200D_206E_200E_202C_206C_202A_200D_206B_206E_202C_206F_200D_206C_202A_200D_202D_206B_202E(string P_0)
	{
		return Process.Start(P_0);
	}

	static void _206C_206D_202A_200F_206B_206D_200C_206A_206A_200C_206F_200C_206D_206F_206B_200C_200D_206A_206A_206D_200E_206F_206F_206F_200E_206B_202D_206D_200F_206E_200C_206F_206C_206C_200F_200C_200C_200B_200D_206C_202E(string P_0, string P_1, Encoding P_2)
	{
		File.AppendAllText(P_0, P_1, P_2);
	}
}
