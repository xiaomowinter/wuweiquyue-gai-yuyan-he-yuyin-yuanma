using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Windows.Forms;

internal static class _um
{
	internal static string _4J;

	internal static bool _be;

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static string _Yl(string[] P_0)
	{
		if (P_0 == null)
		{
			goto IL_0006;
		}
		goto IL_010b;
		IL_0006:
		int num = -1866917050;
		goto IL_000b;
		IL_000b:
		int num3 = default;
		while (true)
		{
			uint num2;
			switch ((num2 = (uint)(num ^ -1691579764)) % 11)
			{
			case 0u:
				break;
			case 3u:
				return P_0[num3 + 1];
			case 8u:
				goto IL_0061;
			case 6u:
			{
				int num4;
				int num5;
				if (num3 + 1 >= P_0.Length)
				{
					num4 = -756129727;
					num5 = num4;
				}
				else
				{
					num4 = -347234298;
					num5 = num4;
				}
				num = num4 ^ ((int)num2 * -1989209140);
				continue;
			}
			case 9u:
				return null;
			case 4u:
				goto IL_00b0;
			case 2u:
				num3++;
				num = -696487809;
				continue;
			case 10u:
				num = ((int)num2 * -1248125454) ^ -658790203;
				continue;
			case 5u:
				return "";
			case 7u:
				goto IL_010b;
			default:
				return null;
			}
			break;
			IL_00b0:
			int num6;
			if (P_0[num3].Equals(_003CModule_003E._206C_206E_206A_206E_206C_202C_206F_206D_202B_202A_200C_206C_200B_206C_202E_200E_202E_202B_206C_206F_200B_200D_202D_200D_206F_200B_200D_206C_206D_206E_202B_206C_206A_200F_202A_200E_206D_206E_202D_200F_202E<string>(-389420928), StringComparison.OrdinalIgnoreCase))
			{
				num = -335189600;
				num6 = num;
			}
			else
			{
				num = -751278656;
				num6 = num;
			}
			continue;
			IL_0061:
			int num7;
			if (num3 < P_0.Length)
			{
				num = -140044961;
				num7 = num;
			}
			else
			{
				num = -314294038;
				num7 = num;
			}
		}
		goto IL_0006;
		IL_010b:
		num3 = 0;
		num = -1347778807;
		goto IL_000b;
	}

	[DllImport("kernel32.dll", EntryPoint = "IsDebuggerPresent")]
	[STAThread]
	private static extern bool _jL();

	[DllImport("kernel32.dll", EntryPoint = "CheckRemoteDebuggerPresent")]
	private static extern bool _0D(IntPtr P_0, out bool P_1);

	private static bool _PB()
	{
		bool result = default;
		try
		{
			if (Debugger.IsAttached)
			{
				goto IL_0059;
			}
			bool flag = default;
			while (true)
			{
				int num = -557437990;
				while (true)
				{
					uint num2;
					switch ((num2 = (uint)(num ^ -174476511)) % 9)
					{
					case 8u:
						break;
					default:
						goto end_IL_0007;
					case 0u:
						goto IL_0059;
					case 4u:
					{
						int num5;
						int num6;
						if (flag)
						{
							num5 = -812213665;
							num6 = num5;
						}
						else
						{
							num5 = -1900913760;
							num6 = num5;
						}
						num = num5 ^ (int)(num2 * 1126270608);
						continue;
					}
					case 6u:
						flag = false;
						num = -1023745125;
						continue;
					case 2u:
						result = true;
						num = (int)(num2 * 1094908795) ^ -1255730213;
						continue;
					case 1u:
					{
						int num7;
						int num8;
						if (_jL())
						{
							num7 = 710233946;
							num8 = num7;
						}
						else
						{
							num7 = 1245431020;
							num8 = num7;
						}
						num = num7 ^ (int)(num2 * 1306445067);
						continue;
					}
					case 3u:
					{
						int num3;
						int num4;
						if (!_0D(Process.GetCurrentProcess().Handle, out flag))
						{
							num3 = 1005990912;
							num4 = num3;
						}
						else
						{
							num3 = 1112016322;
							num4 = num3;
						}
						num = num3 ^ ((int)num2 * -47070168);
						continue;
					}
					case 5u:
						goto end_IL_0007;
					case 7u:
						goto IL_00f9;
					}
					break;
				}
				continue;
				end_IL_0007:
				break;
			}
			goto end_IL_0000;
			IL_0059:
			result = true;
			goto IL_00f9;
			end_IL_0000:;
		}
		catch
		{
		}
		return false;
		IL_00f9:
		return result;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static void _xG(string[] P_0)
	{
		if (_PB())
		{
			try
			{
				Environment.Exit(0);
			}
			catch
			{
				return;
			}
		}
		bool flag = false;
		if (_pl._TB())
		{
			goto IL_017c;
		}
		while (true)
		{
			int num = -533271471;
			while (true)
			{
				uint num2;
				switch ((num2 = (uint)(num ^ -1054836569)) % 4)
				{
				case 3u:
					break;
				case 2u:
				{
					int num3;
					int num4;
					if (P_0 == null)
					{
						num3 = -126101333;
						num4 = num3;
					}
					else
					{
						num3 = -1979240482;
						num4 = num3;
					}
					num = num3 ^ (int)(num2 * 1860226856);
					continue;
				}
				case 1u:
					goto IL_0065;
				default:
					goto end_IL_0021;
				}
				break;
				IL_0065:
				if (P_0.Length == 0)
				{
					num = (int)((num2 * 215779645) ^ 0x25A0B6FE);
					continue;
				}
				goto IL_017c;
			}
			continue;
			end_IL_0021:
			break;
		}
		bool flag2 = false;
		try
		{
			if (MessageBox.Show(_003CModule_003E._200F_202C_206C_200E_202D_206F_200E_206C_202C_202B_206A_206D_200E_200E_202B_202B_200D_206E_206B_206D_202E_200B_202E_200B_200E_202C_206D_206F_206A_200E_206A_202C_202C_206C_206C_202A_202B_202D_200B_206E_202E<string>(172511554), _003CModule_003E._200F_202C_206C_200E_202D_206F_200E_206C_202C_202B_206A_206D_200E_200E_202B_202B_200D_206E_206B_206D_202E_200B_202E_200B_200E_202C_206D_206F_206A_200E_206A_202C_202C_206C_206C_202A_202B_202D_200B_206E_202E<string>(789118443), MessageBoxButtons.OKCancel, MessageBoxIcon.Exclamation) == DialogResult.OK)
			{
				ProcessStartInfo processStartInfo = default;
				while (true)
				{
					IL_00a5:
					int num5 = -1755317690;
					while (true)
					{
						uint num2;
						switch ((num2 = (uint)(num5 ^ -1054836569)) % 5)
						{
						case 2u:
							break;
						default:
							goto end_IL_00aa;
						case 3u:
							processStartInfo = new ProcessStartInfo();
							num5 = (int)(num2 * 769792583) ^ -1857668789;
							continue;
						case 1u:
							flag2 = true;
							num5 = (int)((num2 * 161127955) ^ 0x259263B6);
							continue;
						case 4u:
							processStartInfo.FileName = Application.ExecutablePath;
							processStartInfo.UseShellExecute = true;
							processStartInfo.Verb = _003CModule_003E._200F_206E_206D_206D_202D_200B_200F_200E_202C_200E_206D_202E_200D_202E_202B_206A_200C_200F_200E_202C_202D_206A_200B_200E_202E_206F_206C_200B_200C_206C_206D_202A_202C_200C_206F_202A_206D_206B_206F_202E<string>(-1193267346);
							Process.Start(processStartInfo);
							num5 = -1361510804;
							continue;
						case 0u:
							goto end_IL_00aa;
						}
						goto IL_00a5;
						continue;
						end_IL_00aa:
						break;
					}
					break;
				}
			}
		}
		catch
		{
		}
		if (flag2)
		{
			goto IL_0135;
		}
		goto IL_01c2;
		IL_039b:
		int num6;
		string text = default;
		while (true)
		{
			uint num2;
			switch ((num2 = (uint)(num6 ^ -1054836569)) % 11)
			{
			case 3u:
				break;
			case 1u:
			{
				int num9;
				int num10;
				if (P_0.Length <= 0)
				{
					num9 = 643707466;
					num10 = num9;
				}
				else
				{
					num9 = 1190551748;
					num10 = num9;
				}
				num6 = num9 ^ ((int)num2 * -107475697);
				continue;
			}
			case 7u:
				goto IL_03fd;
			case 10u:
				goto IL_042a;
			case 4u:
				_4J = text;
				num6 = -1589958663;
				continue;
			case 2u:
				goto IL_046e;
			case 6u:
				goto IL_047d;
			case 5u:
				Environment.Exit(_tD._eH(P_0));
				return;
			case 9u:
			{
				int num7;
				int num8;
				if (!_be)
				{
					num7 = 1887769205;
					num8 = num7;
				}
				else
				{
					num7 = 982428751;
					num8 = num7;
				}
				num6 = num7 ^ (int)(num2 * 385374240);
				continue;
			}
			case 8u:
				_be = true;
				num6 = ((int)num2 * -513378451) ^ 0x6E17A74E;
				continue;
			default:
				goto IL_04f1;
			}
			break;
			IL_04f1:
			if (!flag)
			{
				try
				{
					ProcessStartInfo processStartInfo2 = new ProcessStartInfo();
					processStartInfo2.FileName = Application.ExecutablePath;
					processStartInfo2.Arguments = string.Join(_003CModule_003E._206F_206A_202A_200D_200E_206E_200C_200D_200C_202A_200C_206F_200D_202A_202E_202B_200E_206E_206A_206E_202A_206A_206D_206C_206D_202B_200E_200B_206A_202E_200B_206A_206D_206F_206B_206A_202C_200D_206A_206C_202E<string>(-1780529894), P_0);
					processStartInfo2.Verb = _003CModule_003E._206C_206E_206A_206E_206C_202C_206F_206D_202B_202A_200C_206C_200B_206C_202E_200E_202E_202B_206C_206F_200B_200D_202D_200D_206F_200B_200D_206C_206D_206E_202B_206C_206A_200F_202A_200E_206D_206E_202D_200F_202E<string>(-251481647);
					processStartInfo2.UseShellExecute = true;
					Process.Start(processStartInfo2);
					return;
				}
				catch
				{
				}
			}
			goto IL_054b;
			IL_042a:
			text = _Yl(P_0);
			int num11;
			if (P_0[0].Equals(_003CModule_003E._200F_202C_206C_200E_202D_206F_200E_206C_202C_202B_206A_206D_200E_200E_202B_202B_200D_206E_206B_206D_202E_200B_202E_200B_200E_202C_206D_206F_206A_200E_206A_202C_202C_206C_206C_202A_202B_202D_200B_206E_202E<string>(1379539805), StringComparison.OrdinalIgnoreCase))
			{
				num6 = -572804827;
				num11 = num6;
			}
			else
			{
				num6 = -2084856556;
				num11 = num6;
			}
			continue;
			IL_047d:
			int num12;
			if (text == null)
			{
				num6 = -1462927310;
				num12 = num6;
			}
			else
			{
				num6 = -1828395281;
				num12 = num6;
			}
			continue;
			IL_03fd:
			Application.SetCompatibleTextRenderingDefault(defaultValue: false);
			_LA._Al();
			_2m._Ub();
			if (!_pl._TB())
			{
				num6 = (int)(num2 * 277131682) ^ -1738482300;
				continue;
			}
			goto IL_054b;
			IL_054b:
			if (_4J == null)
			{
				try
				{
					_eg._0e(4600);
				}
				catch
				{
				}
			}
			if (!_LA._S())
			{
				try
				{
					_pl._dB();
					return;
				}
				catch
				{
					return;
				}
			}
			try
			{
				if (_2m._oL(_003CModule_003E._202D_200C_206E_202C_200D_200E_206F_200B_202A_206B_202E_206B_206A_200F_206E_206F_202E_200D_206C_206B_200F_200E_206A_202B_200B_206A_206F_206B_200F_206C_200D_206B_202C_200B_206C_206C_202D_202E_200C_200C_202E<string>(1054594228), _003CModule_003E._200F_202C_206C_200E_202D_206F_200E_206C_202C_202B_206A_206D_200E_200E_202B_202B_200D_206E_206B_206D_202E_200B_202E_200B_200E_202C_206D_206F_206A_200E_206A_202C_202C_206C_206C_202A_202B_202D_200B_206E_202E<string>(1293709457)) != _003CModule_003E._200F_206E_206D_206D_202D_200B_200F_200E_202C_200E_206D_202E_200D_202E_202B_206A_200C_200F_200E_202C_202D_206A_200B_200E_202E_206F_206C_200B_200C_206C_206D_202A_202C_200C_206F_202A_206D_206B_206F_202E<string>(2094115618) && _pl._1e(out var text2))
				{
					try
					{
						_dj._ad(_003CModule_003E._200F_202C_206C_200E_202D_206F_200E_206C_202C_202B_206A_206D_200E_200E_202B_202B_200D_206E_206B_206D_202E_200B_202E_200B_200E_202C_206D_206F_206A_200E_206A_202C_202C_206C_206C_202A_202B_202D_200B_206E_202E<string>(1171385622) + text2);
					}
					catch
					{
					}
					if (text2.IndexOf(_003CModule_003E._206F_206A_202A_200D_200E_206E_200C_200D_200C_202A_200C_206F_200D_202A_202E_202B_200E_206E_206A_206E_202A_206A_206D_206C_206D_202B_200E_200B_206A_202E_200B_206A_206D_206F_206B_206A_202C_200D_206A_206C_202E<string>(564319109)) < 0)
					{
						while (true)
						{
							int num13 = -1655844486;
							while (true)
							{
								switch ((num2 = (uint)(num13 ^ -1054836569)) % 4)
								{
								case 0u:
									break;
								case 1u:
									goto IL_060c;
								case 2u:
									goto IL_0629;
								default:
									goto end_IL_05e5;
								}
								break;
								IL_0629:
								if (text2.IndexOf(_003CModule_003E._206C_206E_206A_206E_206C_202C_206F_206D_202B_202A_200C_206C_200B_206C_202E_200E_202E_202B_206C_206F_200B_200D_202D_200D_206F_200B_200D_206C_206D_206E_202B_206C_206A_200F_202A_200E_206D_206E_202D_200F_202E<string>(1098798901)) >= 0)
								{
									num13 = -379606208;
									continue;
								}
								goto IL_065c;
								IL_065c:
								try
								{
									_LA._dK(null, 1, _003CModule_003E._202D_200C_206E_202C_200D_200E_206F_200B_202A_206B_202E_206B_206A_200F_206E_206F_202E_200D_206C_206B_200F_200E_206A_202B_200B_206A_206F_206B_200F_206C_200D_206B_202C_200B_206C_206C_202D_202E_200C_200C_202E<string>(1482295642), _003CModule_003E._206F_206A_202A_200D_200E_206E_200C_200D_200C_202A_200C_206F_200D_202A_202E_202B_200E_206E_206A_206E_202A_206A_206D_206C_206D_202B_200E_200B_206A_202E_200B_206A_206D_206F_206B_206A_202C_200D_206A_206C_202E<string>(-1247260936), "", _003CModule_003E._200F_202C_206C_200E_202D_206F_200E_206C_202C_202B_206A_206D_200E_200E_202B_202B_200D_206E_206B_206D_202E_200B_202E_200B_200E_202C_206D_206F_206A_200E_206A_202C_202C_206C_206C_202A_202B_202D_200B_206E_202E<string>(68933232), "");
								}
								catch
								{
								}
								goto end_IL_0573;
								IL_060c:
								if (text2.IndexOf(_003CModule_003E._206F_206A_202A_200D_200E_206E_200C_200D_200C_202A_200C_206F_200D_202A_202E_202B_200E_206E_206A_206E_202A_206A_206D_206C_206D_202B_200E_200B_206A_202E_200B_206A_206D_206F_206B_206A_202C_200D_206A_206C_202E<string>(1560433047)) >= 0)
								{
									num13 = -1647680155;
									continue;
								}
								goto IL_065c;
							}
							continue;
							end_IL_05e5:
							break;
						}
					}
					_LA._Ui(text2);
					try
					{
						_pl._dB();
						return;
					}
					catch
					{
						return;
					}
				}
				end_IL_0573:;
			}
			catch
			{
			}
			_LA._vL();
			Application.Run(new _CD());
			return;
		}
		goto IL_0396;
		IL_02b3:
		while (P_0.Length > 0)
		{
			int num14 = -1808444177;
			while (true)
			{
				uint num2;
				switch ((num2 = (uint)(num14 ^ -1054836569)) % 4)
				{
				case 3u:
					num14 = -1288363142;
					continue;
				case 1u:
					break;
				case 0u:
					goto IL_02c3;
				default:
					goto IL_02e3;
				}
				break;
				IL_02e3:
				if (_pl._TB())
				{
					goto end_IL_02b3;
				}
				try
				{
					ProcessStartInfo processStartInfo3 = new ProcessStartInfo();
					while (true)
					{
						int num15 = -1412559374;
						while (true)
						{
							switch ((num2 = (uint)(num15 ^ -1054836569)) % 5)
							{
							default:
								return;
							case 4u:
								return;
							case 2u:
								break;
							case 1u:
								processStartInfo3.FileName = Application.ExecutablePath;
								num15 = ((int)num2 * -620793310) ^ 0x38E1F4C1;
								continue;
							case 3u:
								processStartInfo3.Verb = _003CModule_003E._206C_206E_206A_206E_206C_202C_206F_206D_202B_202A_200C_206C_200B_206C_202E_200E_202E_202B_206C_206F_200B_200D_202D_200D_206F_200B_200D_206C_206D_206E_202B_206C_206A_200F_202A_200E_206D_206E_202D_200F_202E<string>(-251481647);
								processStartInfo3.UseShellExecute = true;
								Process.Start(processStartInfo3);
								num15 = -415766045;
								continue;
							case 0u:
								processStartInfo3.Arguments = string.Join(_003CModule_003E._202D_200C_206E_202C_200D_200E_206F_200B_202A_206B_202E_206B_206A_200F_206E_206F_202E_200D_206C_206B_200F_200E_206A_202B_200B_206A_206F_206B_200F_206C_200D_206B_202C_200B_206C_206C_202D_202E_200C_200C_202E<string>(2143148950), P_0);
								num15 = -1861139161;
								continue;
							}
							break;
						}
					}
				}
				catch
				{
				}
				goto end_IL_02b3;
				IL_02c3:
				if (!(P_0[0] == _003CModule_003E._202D_200C_206E_202C_200D_200E_206F_200B_202A_206B_202E_206B_206A_200F_206E_206F_202E_200D_206C_206B_200F_200E_206A_202B_200B_206A_206F_206B_200F_206C_200D_206B_202C_200B_206C_206C_202D_202E_200C_200C_202E<string>(1150260171)))
				{
					goto end_IL_02b3;
				}
				num14 = -1947098491;
			}
			continue;
			end_IL_02b3:
			break;
		}
		if (P_0 != null)
		{
			goto IL_0396;
		}
		goto IL_046e;
		IL_0135:
		int num16 = -2053417464;
		goto IL_013a;
		IL_013a:
		bool flag3 = default;
		string ih = default;
		while (true)
		{
			uint num2;
			string text3;
			int num17;
			string text4;
			switch ((num2 = (uint)(num16 ^ -1054836569)) % 11)
			{
			case 9u:
				break;
			case 8u:
				goto IL_017c;
			case 6u:
				goto IL_0190;
			case 0u:
				if (!flag3)
				{
					num16 = ((int)num2 * -150879064) ^ 0x36332ECD;
					continue;
				}
				text3 = _003CModule_003E._206C_206E_206A_206E_206C_202C_206F_206D_202B_202A_200C_206C_200B_206C_202E_200E_202E_202B_206C_206F_200B_200D_202D_200D_206F_200B_200D_206C_206D_206E_202B_206C_206A_200F_202A_200E_206D_206E_202D_200F_202E<string>(1358505546) + ih + _003CModule_003E._202D_200C_206E_202C_200D_200E_206F_200B_202A_206B_202E_206B_206A_200F_206E_206F_202E_200D_206C_206B_200F_200E_206A_202B_200B_206A_206F_206B_200F_206C_200D_206B_202C_200B_206C_206C_202D_202E_200C_200C_202E<string>(577178856);
				goto IL_0266;
			case 5u:
				goto IL_01c2;
			case 1u:
				if (ih != null)
				{
					num16 = (int)((num2 * 1859475362) ^ 0x66950630);
					continue;
				}
				num17 = 0;
				goto IL_020f;
			case 7u:
				ih = _LA._ih;
				num16 = (int)((num2 * 1568680836) ^ 0x5D7B9DA6);
				continue;
			case 10u:
				num17 = ((!string.Equals(ih, Application.ExecutablePath, StringComparison.OrdinalIgnoreCase)) ? 1 : 0);
				goto IL_020f;
			case 4u:
				return;
			case 2u:
				goto IL_0226;
			default:
				{
					text3 = _003CModule_003E._200F_202C_206C_200E_202D_206F_200E_206C_202C_202B_206A_206D_200E_200E_202B_202B_200D_206E_206B_206D_202E_200B_202E_200B_200E_202C_206D_206F_206A_200E_206A_202C_202C_206C_206C_202A_202B_202D_200B_206E_202E<string>(-1452113558);
					goto IL_0266;
				}
				IL_0266:
				text4 = text3;
				if (!_LA._yc)
				{
					try
					{
						MessageBox.Show(text4, _003CModule_003E._200F_206E_206D_206D_202D_200B_200F_200E_202C_200E_206D_202E_200D_202E_202B_206A_200C_200F_200E_202C_202D_206A_200B_200E_202E_206F_206C_200B_200C_206C_206D_202A_202C_200C_206F_202A_206D_206B_206F_202E<string>(-1410462364), MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
						return;
					}
					catch
					{
						return;
					}
				}
				return;
				IL_020f:
				flag3 = (byte)num17 != 0;
				num16 = -169979099;
				continue;
			}
			break;
			IL_0226:
			if (!_LA._rc())
			{
				num16 = -1231158516;
				continue;
			}
			goto IL_02b3;
			IL_0190:
			if (P_0.Length == 0)
			{
				num16 = (int)((num2 * 449052408) ^ 0x63686F74);
				continue;
			}
			goto IL_02b3;
		}
		goto IL_0135;
		IL_0396:
		num6 = -533672518;
		goto IL_039b;
		IL_017c:
		int num18;
		if (P_0 == null)
		{
			num16 = -391723988;
			num18 = num16;
		}
		else
		{
			num16 = -1804381358;
			num18 = num16;
		}
		goto IL_013a;
		IL_01c2:
		flag = true;
		num16 = -1044408166;
		goto IL_013a;
		IL_046e:
		Application.EnableVisualStyles();
		num6 = -1254999738;
		goto IL_039b;
	}

	static bool _200D_202E_200C_206D_206B_202D_200C_202B_206D_206A_202D_200C_200C_206E_206F_206C_202C_206E_202E_200C_202C_206C_202A_202D_206A_202D_206F_200E_202C_202D_206C_200C_206A_206B_206E_206C_206A_206F_200B_202B_202E(string P_0, string P_1, StringComparison P_2)
	{
		return P_0.Equals(P_1, P_2);
	}

	static bool _200C_202C_200D_206E_206F_202A_202C_200F_202E_206A_200D_206C_200D_206E_200E_200C_206D_206E_202A_202B_200D_202D_206B_206A_206C_202A_202A_202E_202B_200D_202B_206E_200B_206B_206B_200C_200B_206E_206B_202B_202E()
	{
		return Debugger.IsAttached;
	}

	static Process _202C_200F_206A_202C_206E_206F_206C_206C_202A_206D_202A_200C_202D_202B_202E_200C_202C_200E_202D_202C_206A_206A_202E_202B_206E_200C_200B_200E_206A_206D_206B_200F_200E_202B_206D_202E_206A_200D_206A_206A_202E()
	{
		return Process.GetCurrentProcess();
	}

	static IntPtr _202B_206E_206E_206D_206F_202D_202A_202E_200C_202E_200E_206E_202B_200F_200B_200E_200C_200C_200C_202E_200F_202C_200B_200C_200F_200D_200C_202C_202A_200F_206E_206F_206E_202D_200C_206E_206A_200F_202D_202E_202E(Process P_0)
	{
		return P_0.Handle;
	}

	static void _206F_202C_200F_206E_202D_206C_202D_200F_200C_202E_200D_200C_206D_200D_200B_206E_202E_206F_206F_200B_206E_206F_206B_206D_202C_206E_200C_202A_200D_202A_200F_202A_200F_202D_200F_202C_202B_200D_206A_202E_202E(int P_0)
	{
		Environment.Exit(P_0);
	}

	static DialogResult _206C_206C_206C_206A_202A_206F_202E_206F_202A_202E_200C_202B_206C_206C_202C_200F_206D_200F_206C_200D_200D_200E_200D_200B_206D_206C_200B_202E_206C_200D_200D_206A_202D_202A_200C_206D_202E_206A_200D_202B_202E(string P_0, string P_1, MessageBoxButtons P_2, MessageBoxIcon P_3)
	{
		return MessageBox.Show(P_0, P_1, P_2, P_3);
	}

	static ProcessStartInfo _206A_200F_206C_202D_200E_202E_202B_206A_200E_200E_200D_200E_202B_202D_206D_206F_202C_202C_206D_202C_206E_206C_200F_200D_206C_202A_200B_200E_206C_206A_206D_200B_202E_200E_200F_200B_200F_200B_202E_200E_202E()
	{
		return new ProcessStartInfo();
	}

	static string _206B_206F_202E_200B_200E_200E_202D_206F_206A_206B_202C_202B_200D_200B_200C_202C_206B_200F_206D_206B_200F_206F_206A_206A_200D_200C_206D_206B_200C_206A_206B_200C_202E_202A_206D_200E_206A_200B_202E_200D_202E()
	{
		return Application.ExecutablePath;
	}

	static void _202B_202A_206E_206C_202D_200C_202D_202B_206A_206B_202A_202C_206C_200C_206D_200B_206C_206F_202B_206C_206A_200F_202D_202A_200D_200B_200E_202E_200D_202C_202A_206C_206C_200E_202A_206D_206F_202C_200E_202E_202E(ProcessStartInfo P_0, string P_1)
	{
		P_0.FileName = P_1;
	}

	static void _200F_202D_202B_202A_200E_206A_200B_206C_200B_206F_200D_200B_200B_206D_202D_202E_202C_206E_202E_202D_202B_206C_200D_202A_200E_206F_206B_202E_202C_202B_200F_206B_200E_206C_200F_206E_200F_200C_206D_206E_202E(ProcessStartInfo P_0, bool P_1)
	{
		P_0.UseShellExecute = P_1;
	}

	static void _200D_200C_202C_200B_200B_202D_200D_202C_200E_200B_200E_206F_200C_202E_200B_202A_206B_202E_206E_200E_202E_202D_206C_202A_200E_202D_206A_200D_206F_200B_206D_200E_206E_206D_206D_206D_202C_200D_202E_200E_202E(ProcessStartInfo P_0, string P_1)
	{
		P_0.Verb = P_1;
	}

	static Process _202A_206F_202A_202C_200D_200E_206A_206F_202C_206D_200D_202B_206D_206B_206C_200D_200F_206A_206C_206D_202B_206D_202D_200B_202C_200F_202A_200E_202A_206A_202C_200D_200E_202D_206E_202B_202E_200D_202E_202B_202E(ProcessStartInfo P_0)
	{
		return Process.Start(P_0);
	}

	static bool _202B_202B_206E_200E_200F_200F_206E_200E_200D_200D_200F_202A_206C_206A_202D_202A_206B_200D_206D_200B_206F_206F_200B_202C_206C_206F_200E_206B_200B_202B_206A_206C_206C_200F_200F_202C_202B_202B_206D_200D_202E(string P_0, string P_1, StringComparison P_2)
	{
		return string.Equals(P_0, P_1, P_2);
	}

	static string _206E_202B_200F_206C_202D_200F_202C_202B_206D_200D_202E_206E_206D_206A_206C_206E_206D_200E_200E_206C_202D_206D_206C_202D_202E_202D_202C_206F_200C_200C_202B_206F_206E_200B_206F_206A_206C_202E_202D_202D_202E(string P_0, string P_1, string P_2)
	{
		return P_0 + P_1 + P_2;
	}

	static bool _200F_200F_200E_200E_206D_200F_206A_206D_200D_200E_206B_202C_206F_202E_206C_206D_206C_202D_206B_200C_202A_202E_206E_206A_202B_202C_202A_206C_206D_202B_206C_206F_200C_206A_206F_202A_202A_202A_200E_206F_202E(string P_0, string P_1)
	{
		return P_0 == P_1;
	}

	static string _200E_202C_206A_206E_206D_202E_206B_202E_202D_202A_202D_200E_206F_206D_206D_206A_200B_206D_206E_200D_206C_202A_202B_202D_202B_202B_200C_202B_202B_202D_202A_200B_200E_200F_202C_200F_206E_206C_206C_206A_202E(string P_0, string[] P_1)
	{
		return string.Join(P_0, P_1);
	}

	static void _200F_206E_202C_200F_206B_206C_206E_200E_206A_200F_200F_206C_200C_202A_206E_202C_206D_206A_206D_206A_202D_206A_206C_202D_202E_206A_200C_206B_206F_206F_202A_200E_206D_206D_206A_206D_200C_200B_200E_206C_202E(ProcessStartInfo P_0, string P_1)
	{
		P_0.Arguments = P_1;
	}

	static void _206A_200E_202D_200D_206D_206B_206D_200F_206D_200D_206A_200B_200B_206E_206E_200E_206D_200D_202C_200B_200F_202E_206B_200D_206E_206C_206B_200C_206D_200E_202B_202C_206D_202B_202A_200F_206B_202E_200F_202B_202E()
	{
		Application.EnableVisualStyles();
	}

	static void _202E_206E_206F_206E_200F_206E_202B_202A_200C_202A_202B_206F_200C_206D_200E_206A_206A_202A_200B_206B_202A_206A_200B_202E_206E_206F_200D_200E_200C_206D_202A_206E_206F_202A_200C_200B_200C_200C_206F_202C_202E(bool P_0)
	{
		Application.SetCompatibleTextRenderingDefault(P_0);
	}

	static bool _202B_202D_202E_200C_200D_206F_200D_200E_202C_202D_200B_200B_202E_202E_206B_206E_200C_200C_200F_200E_202B_202C_206D_202A_200D_200D_206B_206E_200B_200F_202B_206D_202A_202B_206C_206A_200E_200F_206C_202E_202E(string P_0, string P_1)
	{
		return P_0 != P_1;
	}

	static string _206E_206C_200C_200B_206B_200C_206E_200C_200E_206E_202C_202B_200F_202E_206C_200F_200C_202B_206E_206E_206A_206C_202A_206C_200E_202D_206D_206B_206E_206E_206C_206A_200D_206D_202C_202A_200B_202C_206E_200C_202E(string P_0, string P_1)
	{
		return P_0 + P_1;
	}

	static int _202E_206D_206B_206E_206C_200B_200B_200B_200F_200C_206F_200D_202A_206E_200D_200C_200E_200D_206E_206B_202E_206B_202B_200F_200C_206F_206C_202B_202A_206B_206F_200B_202D_202B_206C_202A_202D_206C_202A_202D_202E(string P_0, string P_1)
	{
		return P_0.IndexOf(P_1);
	}

	static void _200B_206F_206D_202B_200F_200F_202A_202D_202D_202D_200E_202B_202B_206C_202A_202B_200F_200B_200B_206C_202C_202A_206B_202A_202A_206D_200B_206E_200C_202B_206E_200E_200E_202A_206C_200F_200D_206F_200D_200E_202E(Form P_0)
	{
		Application.Run(P_0);
	}
}
