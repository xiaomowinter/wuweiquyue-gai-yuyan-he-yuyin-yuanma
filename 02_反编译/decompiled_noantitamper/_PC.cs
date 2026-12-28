using System;
using System.IO;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Text;
using System.Windows.Forms;

internal static class _PC
{
	[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
	private delegate int _ec();

	[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
	private delegate int _Eh([MarshalAs(UnmanagedType.LPStr)] string plan, int len);

	private delegate int _aB([MarshalAs(UnmanagedType.LPStr)] string data, int len, [MarshalAs(UnmanagedType.LPStr)] string sig, int siglen);

	private const string _RF = "156a79d62453a05fcf649d701cb6acaa58100aab7a273065a62ea57f8e3e8754";

	private const string _fL = "<RSAKeyValue><Modulus>jyc8fuld7+PIc8PsasQGAjtVcx84SErbJzaFfylv+5wnqgIjn2LneLfcQXanHRB/2lUCl+Sg5o55/5XsvMNCoqpuAO+l2Mj4UyPuYB64hxCMxv1tuWG9rdd7Lvy+5Vzv6jKL5BU2dRjQ/kL0l1+CHUDEAAUOAt5Js2LbxU34Fmx+yAzHDQkPYFJFGPoIrJSS5udlS7dnN6t4fZilqUMpFHcX2DMoIsRvQvSW6NW1mRl48BJ3SZcunmViV/0mfEvG45YbsX8BJFqVhl3TLUQLQuOpvKuSzc9k+w7Wssahk8lhDLH0cItf2a3BOk3r6W5s19h0EblIU55CsSogT6UqAQ==</Modulus><Exponent>AQAB</Exponent></RSAKeyValue>";

	private const string _Hc = "AXrlFB3ZSHEMf16YM3RWp+Z3HH2DDQfYL0q3yg9DtdSBVMxmsPZnd67+P9WL/2LSh5wxAK5B+4K6i/vSLELRDQ1f3o7uolfswLzqwO1uUhfnDojTNQIspEjuda2l66ylyFQku3aPuwuLElQqzPnW8neogblYDqUrjzCG2DYYGf0vZgVwdBGf5i520MTZOPadw44NsnQ1Gx2o/afxK7RMLWjX+7h1bDbWtESAOst45v6/qfYZgPM2Qfm62pNFlBxDvLoBL5AgKV9l9NrkAhaNKiSnCKOAKO8GslJBMvKfDqsWqrptJCfO6Zsqb5y1nzFGTGAdrFc1G+15l8lmZbvUWg==";

	private static IntPtr _je;

	private static _ec _8g;

	private static _Eh _wL;

	private static _aB _9g;

	private static bool _WI;

	[DllImport("kernel32", CharSet = CharSet.Unicode, EntryPoint = "LoadLibrary", SetLastError = true)]
	private static extern IntPtr _KH(string P_0);

	[DllImport("kernel32", CharSet = CharSet.Ansi, EntryPoint = "GetProcAddress", SetLastError = true)]
	private static extern IntPtr _aH(IntPtr P_0, string P_1);

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static string _pC()
	{
		string result = default;
		try
		{
			_ = Application.ExecutablePath;
			string text = default;
			while (true)
			{
				IL_0006:
				int num = 768597726;
				while (true)
				{
					byte[] array;
					SHA256 sHA;
					uint num2;
					switch ((num2 = (uint)(num ^ 0x365E93DF)) % 3)
					{
					case 2u:
						break;
					case 1u:
						goto IL_0029;
					default:
						{
							Stream manifestResourceStream = typeof(_PC).Assembly.GetManifestResourceStream(_003CModule_003E._200F_206E_206D_206D_202D_200B_200F_200E_202C_200E_206D_202E_200D_202E_202B_206A_200C_200F_200E_202C_202D_206A_200B_200E_202E_206F_206C_200B_200C_206C_206D_202A_202C_200C_206F_202A_206D_206B_206F_202E<string>(-1893156855));
							try
							{
								if (manifestResourceStream != null)
								{
									goto IL_00e7;
								}
								while (true)
								{
									int num3 = 1313755710;
									while (true)
									{
										switch ((num2 = (uint)(num3 ^ 0x365E93DF)) % 4)
										{
										case 2u:
											break;
										case 1u:
											result = null;
											num3 = ((int)num2 * -1354437442) ^ -1960454247;
											continue;
										case 0u:
											goto end_IL_0098;
										default:
											goto IL_00e7;
										}
										break;
									}
									continue;
									end_IL_0098:
									break;
								}
								goto end_IL_0095;
								IL_00e7:
								MemoryStream memoryStream = new MemoryStream();
								try
								{
									manifestResourceStream.CopyTo(memoryStream);
									array = memoryStream.ToArray();
								}
								finally
								{
									if (memoryStream != null)
									{
										while (true)
										{
											IL_0104:
											int num4 = 1670794539;
											while (true)
											{
												switch ((num2 = (uint)(num4 ^ 0x365E93DF)) % 3)
												{
												case 0u:
													break;
												default:
													goto end_IL_0109;
												case 1u:
													goto IL_0127;
												case 2u:
													goto end_IL_0109;
												}
												goto IL_0104;
												IL_0127:
												((IDisposable)memoryStream).Dispose();
												num4 = (int)(num2 * 19921168) ^ -1961399115;
												continue;
												end_IL_0109:
												break;
											}
											break;
										}
									}
								}
								goto IL_017e;
								end_IL_0095:;
							}
							finally
							{
								if (manifestResourceStream != null)
								{
									while (true)
									{
										IL_0144:
										int num5 = 1677751637;
										while (true)
										{
											switch ((num2 = (uint)(num5 ^ 0x365E93DF)) % 3)
											{
											case 2u:
												break;
											default:
												goto end_IL_0149;
											case 1u:
												goto IL_0167;
											case 0u:
												goto end_IL_0149;
											}
											goto IL_0144;
											IL_0167:
											((IDisposable)manifestResourceStream).Dispose();
											num5 = ((int)num2 * -1015212878) ^ 0x6A3F6733;
											continue;
											end_IL_0149:
											break;
										}
										break;
									}
								}
							}
							goto end_IL_000b;
						}
						IL_017e:
						sHA = SHA256.Create();
						try
						{
							byte[] array2 = sHA.ComputeHash(array);
							StringBuilder stringBuilder = new StringBuilder(array2.Length * 2);
							int num6 = 0;
							while (true)
							{
								IL_019f:
								int num7 = 453313339;
								while (true)
								{
									switch ((num2 = (uint)(num7 ^ 0x365E93DF)) % 9)
									{
									case 7u:
										break;
									default:
										goto end_IL_01a4;
									case 2u:
										_WI = true;
										num7 = (int)((num2 * 2063014254) ^ 0x4508C198);
										continue;
									case 0u:
									{
										int num9;
										if (!string.Equals(stringBuilder.ToString(), _003CModule_003E._200F_206E_206D_206D_202D_200B_200F_200E_202C_200E_206D_202E_200D_202E_202B_206A_200C_200F_200E_202C_202D_206A_200B_200E_202E_206F_206C_200B_200C_206C_206D_202A_202C_200C_206F_202A_206D_206B_206F_202E<string>(-1403942976), StringComparison.OrdinalIgnoreCase))
										{
											num7 = 2131528026;
											num9 = num7;
										}
										else
										{
											num7 = 1108386861;
											num9 = num7;
										}
										continue;
									}
									case 3u:
									{
										int num8;
										if (num6 >= array2.Length)
										{
											num7 = 332970958;
											num8 = num7;
										}
										else
										{
											num7 = 1935075044;
											num8 = num7;
										}
										continue;
									}
									case 4u:
										stringBuilder.Append(array2[num6].ToString(_003CModule_003E._206F_206A_202A_200D_200E_206E_200C_200D_200C_202A_200C_206F_200D_202A_202E_202B_200E_206E_206A_206E_202A_206A_206D_206C_206D_202B_200E_200B_206A_202E_200B_206A_206D_206F_206B_206A_202C_200D_206A_206C_202E<string>(2001695198)));
										num7 = 476815171;
										continue;
									case 5u:
										num6++;
										num7 = (int)(num2 * 454349845) ^ -2140170692;
										continue;
									case 1u:
										num7 = ((int)num2 * -363889621) ^ 0x427F68BC;
										continue;
									case 6u:
										result = null;
										goto end_IL_000b;
									case 8u:
										goto end_IL_01a4;
									}
									goto IL_019f;
									continue;
									end_IL_01a4:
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
									IL_02b5:
									int num10 = 229995111;
									while (true)
									{
										switch ((num2 = (uint)(num10 ^ 0x365E93DF)) % 3)
										{
										case 0u:
											break;
										default:
											goto end_IL_02ba;
										case 1u:
											goto IL_02d8;
										case 2u:
											goto end_IL_02ba;
										}
										goto IL_02b5;
										IL_02d8:
										((IDisposable)sHA).Dispose();
										num10 = (int)(num2 * 1569390786) ^ -2119900515;
										continue;
										end_IL_02ba:
										break;
									}
									break;
								}
							}
						}
						try
						{
							RSACryptoServiceProvider rSACryptoServiceProvider = new RSACryptoServiceProvider();
							try
							{
								rSACryptoServiceProvider.FromXmlString(_003CModule_003E._200F_206E_206D_206D_202D_200B_200F_200E_202C_200E_206D_202E_200D_202E_202B_206A_200C_200F_200E_202C_202D_206A_200B_200E_202E_206F_206C_200B_200C_206C_206D_202A_202C_200C_206F_202A_206D_206B_206F_202E<string>(1694411591));
								if (!rSACryptoServiceProvider.VerifyData(array, _003CModule_003E._202D_200C_206E_202C_200D_200E_206F_200B_202A_206B_202E_206B_206A_200F_206E_206F_202E_200D_206C_206B_200F_200E_206A_202B_200B_206A_206F_206B_200F_206C_200D_206B_202C_200B_206C_206C_202D_202E_200C_200C_202E<string>(-2080471093), Convert.FromBase64String(_003CModule_003E._200F_202C_206C_200E_202D_206F_200E_206C_202C_202B_206A_206D_200E_200E_202B_202B_200D_206E_206B_206D_202E_200B_202E_200B_200E_202C_206D_206F_206A_200E_206A_202C_202C_206C_206C_202A_202B_202D_200B_206E_202E<string>(-1397955230))))
								{
									while (true)
									{
										IL_0331:
										int num11 = 1357285292;
										while (true)
										{
											switch ((num2 = (uint)(num11 ^ 0x365E93DF)) % 5)
											{
											case 0u:
												break;
											default:
												goto end_IL_0336;
											case 1u:
												_WI = true;
												num11 = ((int)num2 * -179988441) ^ -1281013837;
												continue;
											case 3u:
												goto end_IL_000b;
											case 4u:
												result = null;
												num11 = ((int)num2 * -365876450) ^ 0x67ACA37D;
												continue;
											case 2u:
												goto end_IL_0336;
											}
											goto IL_0331;
											continue;
											end_IL_0336:
											break;
										}
										break;
									}
								}
							}
							finally
							{
								if (rSACryptoServiceProvider != null)
								{
									while (true)
									{
										IL_03a0:
										int num12 = 2746711;
										while (true)
										{
											switch ((num2 = (uint)(num12 ^ 0x365E93DF)) % 3)
											{
											case 0u:
												break;
											default:
												goto end_IL_03a5;
											case 2u:
												goto IL_03c3;
											case 1u:
												goto end_IL_03a5;
											}
											goto IL_03a0;
											IL_03c3:
											((IDisposable)rSACryptoServiceProvider).Dispose();
											num12 = ((int)num2 * -678911892) ^ -835234997;
											continue;
											end_IL_03a5:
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
								IL_03de:
								int num13 = 563845690;
								while (true)
								{
									switch ((num2 = (uint)(num13 ^ 0x365E93DF)) % 4)
									{
									case 3u:
										break;
									default:
										goto end_IL_03e3;
									case 1u:
										_WI = true;
										num13 = ((int)num2 * -1806447080) ^ 0x78167683;
										continue;
									case 0u:
										result = null;
										num13 = ((int)num2 * -1091725269) ^ 0x7FA3F541;
										continue;
									case 2u:
										goto end_IL_03e3;
									}
									goto IL_03de;
									continue;
									end_IL_03e3:
									break;
								}
								break;
							}
							goto end_IL_000b;
						}
						File.WriteAllBytes(text, array);
						while (true)
						{
							IL_0437:
							int num14 = 1625679831;
							while (true)
							{
								switch ((num2 = (uint)(num14 ^ 0x365E93DF)) % 3)
								{
								case 2u:
									break;
								default:
									goto end_IL_043c;
								case 1u:
									goto IL_045a;
								case 0u:
									goto end_IL_043c;
								}
								goto IL_0437;
								IL_045a:
								result = text;
								num14 = (int)((num2 * 1805288845) ^ 0x27F84356);
								continue;
								end_IL_043c:
								break;
							}
							break;
						}
						goto end_IL_000b;
					}
					goto IL_0006;
					IL_0029:
					string text2 = Path.Combine(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), _003CModule_003E._200F_202C_206C_200E_202D_206F_200E_206C_202C_202B_206A_206D_200E_200E_202B_202B_200D_206E_206B_206D_202E_200B_202E_200B_200E_202C_206D_206F_206A_200E_206A_202C_202C_206C_206C_202A_202B_202D_200B_206E_202E<string>(1132938614)), _003CModule_003E._202D_200C_206E_202C_200D_200E_206F_200B_202A_206B_202E_206B_206A_200F_206E_206F_202E_200D_206C_206B_200F_200E_206A_202B_200B_206A_206F_206B_200F_206C_200D_206B_202C_200B_206C_206C_202D_202E_200C_200C_202E<string>(478607649));
					text = Path.Combine(text2, _003CModule_003E._202D_200C_206E_202C_200D_200E_206F_200B_202A_206B_202E_206B_206A_200F_206E_206F_202E_200D_206C_206B_200F_200E_206A_202B_200B_206A_206F_206B_200F_206C_200D_206B_202C_200B_206C_206C_202D_202E_200C_200C_202E<string>(-1836994590));
					Directory.CreateDirectory(text2);
					num = 742515293;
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

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static bool _8B()
	{
		bool result = default;
		try
		{
			if (_8g == null)
			{
				goto IL_000a;
			}
			goto IL_02ab;
			IL_000a:
			int num = -779377783;
			goto IL_000f;
			IL_000f:
			IntPtr intPtr3 = default;
			IntPtr intPtr2 = default;
			string text = default;
			IntPtr intPtr = default;
			while (true)
			{
				uint num2;
				switch ((num2 = (uint)(num ^ -1924924261)) % 21)
				{
				case 11u:
					break;
				default:
					goto end_IL_0000;
				case 9u:
					result = false;
					num = ((int)num2 * -261252321) ^ -120464154;
					continue;
				case 18u:
					_wL = (_Eh)Marshal.GetDelegateForFunctionPointer(intPtr3, typeof(_Eh));
					num = (int)((num2 * 1721550598) ^ 0x48175E2B);
					continue;
				case 12u:
					intPtr2 = _aH(_je, _003CModule_003E._206F_206A_202A_200D_200E_206E_200C_200D_200C_202A_200C_206F_200D_202A_202E_202B_200E_206E_206A_206E_202A_206A_206D_206C_206D_202B_200E_200B_206A_202E_200B_206A_206D_206F_206B_206A_202C_200D_206A_206C_202E<string>(1144824609));
					num = -24349092;
					continue;
				case 10u:
					goto IL_00da;
				case 16u:
					result = false;
					goto end_IL_0000;
				case 6u:
					goto IL_012d;
				case 15u:
					text = _pC();
					num = (int)((num2 * 131357562) ^ 0x559D1FFE);
					continue;
				case 13u:
				{
					int num5;
					int num6;
					if (intPtr != IntPtr.Zero)
					{
						num5 = -1874794219;
						num6 = num5;
					}
					else
					{
						num5 = -572248836;
						num6 = num5;
					}
					num = num5 ^ ((int)num2 * -1831247796);
					continue;
				}
				case 17u:
				{
					int num7;
					int num8;
					if (_WI)
					{
						num7 = 1356376072;
						num8 = num7;
					}
					else
					{
						num7 = 1407626102;
						num8 = num7;
					}
					num = num7 ^ ((int)num2 * -2143512115);
					continue;
				}
				case 4u:
					goto IL_01c4;
				case 20u:
				{
					int num3;
					int num4;
					if (intPtr2 == IntPtr.Zero)
					{
						num3 = 1931389465;
						num4 = num3;
					}
					else
					{
						num3 = 896861313;
						num4 = num3;
					}
					num = num3 ^ (int)(num2 * 1175922853);
					continue;
				}
				case 8u:
					intPtr = _aH(_je, _003CModule_003E._206C_206E_206A_206E_206C_202C_206F_206D_202B_202A_200C_206C_200B_206C_202E_200E_202E_202B_206C_206F_200B_200D_202D_200D_206F_200B_200D_206C_206D_206E_202B_206C_206A_200F_202A_200E_206D_206E_202D_200F_202E<string>(973642979));
					num = -1835030080;
					continue;
				case 1u:
					result = false;
					num = (int)(num2 * 1658901349) ^ -1792064148;
					continue;
				case 14u:
					goto end_IL_0000;
				case 19u:
					goto end_IL_0000;
				case 7u:
					result = false;
					goto end_IL_0000;
				case 5u:
					_8g = (_ec)Marshal.GetDelegateForFunctionPointer(intPtr2, typeof(_ec));
					num = -585106350;
					continue;
				case 0u:
					goto IL_02ab;
				case 2u:
					_9g = (_aB)Marshal.GetDelegateForFunctionPointer(intPtr, typeof(_aB));
					num = ((int)num2 * -1007148679) ^ -1872951614;
					continue;
				case 3u:
					goto end_IL_0000;
				}
				break;
				IL_01c4:
				int num9;
				if (text == null)
				{
					num = -2079426726;
					num9 = num;
				}
				else
				{
					num = -1466967364;
					num9 = num;
				}
				continue;
				IL_012d:
				_je = _KH(text);
				int num10;
				if (_je == IntPtr.Zero)
				{
					num = -623828831;
					num10 = num;
				}
				else
				{
					num = -1004814673;
					num10 = num;
				}
				continue;
				IL_00da:
				intPtr3 = _aH(_je, _003CModule_003E._202D_200C_206E_202C_200D_200E_206F_200B_202A_206B_202E_206B_206A_200F_206E_206F_202E_200D_206C_206B_200F_200E_206A_202B_200B_206A_206F_206B_200F_206C_200D_206B_202C_200B_206C_206C_202D_202E_200C_200C_202E<string>(387363286));
				int num11;
				if (!(intPtr3 != IntPtr.Zero))
				{
					num = -1808921367;
					num11 = num;
				}
				else
				{
					num = -669963568;
					num11 = num;
				}
			}
			goto IL_000a;
			IL_02ab:
			result = _8g() == 1;
			num = -1065877632;
			goto IL_000f;
			end_IL_0000:;
		}
		catch
		{
			result = false;
		}
		return result;
	}

	public static bool _sB(string P_0)
	{
		bool result = default;
		try
		{
			if (P_0 == null)
			{
				goto IL_0006;
			}
			goto IL_0091;
			IL_0006:
			int num = 740150875;
			goto IL_000b;
			IL_000b:
			while (true)
			{
				uint num2;
				switch ((num2 = (uint)(num ^ 0x7A2640EC)) % 13)
				{
				case 5u:
					break;
				default:
					goto end_IL_0000;
				case 3u:
					_8B();
					num = ((int)num2 * -992560800) ^ 0x58D6C37C;
					continue;
				case 2u:
					goto end_IL_0000;
				case 8u:
					result = false;
					num = ((int)num2 * -477279826) ^ 0x76F31FC;
					continue;
				case 11u:
					goto IL_0091;
				case 4u:
					goto IL_00ac;
				case 9u:
					result = _wL(P_0, P_0.Length) == 1;
					num = 117174660;
					continue;
				case 10u:
					goto end_IL_0000;
				case 6u:
					goto end_IL_0000;
				case 12u:
				{
					int num3;
					int num4;
					if (_wL != null)
					{
						num3 = 1708094361;
						num4 = num3;
					}
					else
					{
						num3 = 559542779;
						num4 = num3;
					}
					num = num3 ^ (int)(num2 * 470845057);
					continue;
				}
				case 7u:
					result = false;
					num = (int)(num2 * 1646112993) ^ -1376033071;
					continue;
				case 0u:
					result = false;
					num = (int)(num2 * 755901339) ^ -878265921;
					continue;
				case 1u:
					goto end_IL_0000;
				}
				break;
				IL_00ac:
				int num5;
				if (_wL == null)
				{
					num = 367272288;
					num5 = num;
				}
				else
				{
					num = 1578719369;
					num5 = num;
				}
			}
			goto IL_0006;
			IL_0091:
			int num6;
			if (_WI)
			{
				num = 1807898020;
				num6 = num;
			}
			else
			{
				num = 525358201;
				num6 = num;
			}
			goto IL_000b;
			end_IL_0000:;
		}
		catch
		{
			result = false;
		}
		return result;
	}

	public static bool _nC(string P_0, string P_1)
	{
		bool result = default;
		try
		{
			if (P_0 != null)
			{
				goto IL_0003;
			}
			goto IL_0065;
			IL_0003:
			int num = -758365533;
			goto IL_0008;
			IL_0008:
			while (true)
			{
				uint num2;
				switch ((num2 = (uint)(num ^ -1933744651)) % 12)
				{
				case 3u:
					break;
				case 0u:
					goto IL_004d;
				case 9u:
					goto IL_0065;
				case 6u:
					goto end_IL_0000;
				case 4u:
					result = false;
					num = ((int)num2 * -995602198) ^ -1613852165;
					continue;
				case 8u:
					_8B();
					num = ((int)num2 * -1083272717) ^ 0x6509E5F2;
					continue;
				case 7u:
				{
					int num5;
					int num6;
					if (_9g != null)
					{
						num5 = 1766750029;
						num6 = num5;
					}
					else
					{
						num5 = 820445111;
						num6 = num5;
					}
					num = num5 ^ ((int)num2 * -488808063);
					continue;
				}
				case 1u:
					result = false;
					goto end_IL_0000;
				case 5u:
					goto end_IL_0000;
				case 2u:
				{
					int num3;
					int num4;
					if (P_1 == null)
					{
						num3 = -1096391320;
						num4 = num3;
					}
					else
					{
						num3 = -124579875;
						num4 = num3;
					}
					num = num3 ^ ((int)num2 * -1350386516);
					continue;
				}
				case 10u:
					goto IL_0120;
				default:
					result = _9g(P_0, P_0.Length, P_1, P_1.Length) == 1;
					goto end_IL_0000;
				}
				break;
				IL_0120:
				int num7;
				if (_9g == null)
				{
					num = -1459768415;
					num7 = num;
				}
				else
				{
					num = -1395308170;
					num7 = num;
				}
				continue;
				IL_004d:
				int num8;
				if (!_WI)
				{
					num = -777394081;
					num8 = num;
				}
				else
				{
					num = -650948887;
					num8 = num;
				}
			}
			goto IL_0003;
			IL_0065:
			result = false;
			num = -1080011088;
			goto IL_0008;
			end_IL_0000:;
		}
		catch
		{
			while (true)
			{
				IL_015a:
				int num9 = -1474188773;
				while (true)
				{
					uint num2;
					switch ((num2 = (uint)(num9 ^ -1933744651)) % 3)
					{
					case 2u:
						break;
					default:
						goto end_IL_015f;
					case 1u:
						goto IL_017c;
					case 0u:
						goto end_IL_015f;
					}
					goto IL_015a;
					IL_017c:
					result = false;
					num9 = ((int)num2 * -602125942) ^ 0x1E45AEEC;
					continue;
					end_IL_015f:
					break;
				}
				break;
			}
		}
		return result;
	}

	static string _200D_206D_200D_202B_200F_200C_200B_200B_206E_206F_206F_202D_206E_206B_200D_202E_202C_202E_200F_200F_202A_202A_202E_202B_200E_200D_202C_202E_206F_206A_200E_206E_200E_200D_206E_202B_202B_206F_202B_202B_202E()
	{
		return Application.ExecutablePath;
	}

	static string _202C_202C_202C_200E_200B_200D_200C_206D_202C_200C_206D_200C_200E_200E_206D_200D_200F_206A_200D_200F_200F_200D_202D_200B_200F_200C_202C_202A_200C_202E_202D_202D_202A_206B_206B_206D_206E_206C_202B_202E_202E(Environment.SpecialFolder P_0)
	{
		return Environment.GetFolderPath(P_0);
	}

	static string _200D_206E_206F_200F_206E_202B_206C_206D_206B_202A_202C_206D_200D_202D_202E_206B_200F_200E_206A_202C_202E_200E_202C_206D_206B_200E_202C_200B_200B_206D_206E_206D_202C_206B_206B_202C_202D_200C_206C_202B_202E(string P_0, string P_1)
	{
		return Path.Combine(P_0, P_1);
	}

	static DirectoryInfo _202E_200E_202D_200B_206A_200E_200D_206B_202A_202C_206A_202C_200C_206F_202C_206A_206D_200C_200B_206B_206A_200B_202A_200F_206F_206D_200F_200D_206B_202D_200D_202D_202E_200C_202A_200B_200F_200D_200B_202D_202E(string P_0)
	{
		return Directory.CreateDirectory(P_0);
	}

	static Type _202B_206F_202B_202B_200D_206F_202C_202B_200B_202B_202B_206E_202E_200D_206E_206F_200F_206D_206C_206F_202D_200F_206E_206E_206E_200D_202E_206F_200E_206A_202C_202B_200F_200D_200F_202D_200E_200D_206A_200C_202E(RuntimeTypeHandle P_0)
	{
		return Type.GetTypeFromHandle(P_0);
	}

	static Assembly _206B_202A_200B_206A_206F_200D_206A_200F_206C_206F_200C_200E_200C_202C_206A_206F_206F_200E_200D_200F_206C_206B_200F_200B_206D_206B_202C_200C_200C_206C_206E_202B_206C_206C_200D_206F_202D_206F_200C_200E_202E(Type P_0)
	{
		return P_0.Assembly;
	}

	static Stream _206A_200D_202E_202A_202B_202A_202D_200D_206C_206D_202E_206A_200E_200C_200B_200C_200C_206C_202E_206F_206C_200C_202A_206A_200D_202D_200E_200F_202C_200B_202C_200E_202B_206D_202D_206B_202D_200B_206B_206B_202E(Assembly P_0, string P_1)
	{
		return P_0.GetManifestResourceStream(P_1);
	}

	static MemoryStream _200E_206A_200B_202D_202C_200F_200D_202D_206B_206A_206C_200F_206A_200F_206F_200B_200B_200D_202C_206C_200D_206E_200F_206B_206E_200B_202A_206B_200B_200C_200B_206F_206E_202A_206D_200D_202C_200C_202E_206C_202E()
	{
		return new MemoryStream();
	}

	static void _206B_206C_206B_206D_200D_202C_200C_206E_202D_206B_202D_202A_200E_202D_202C_206D_200F_206E_202D_202A_202D_200E_206E_206D_206E_206B_202A_206F_206D_202E_202C_206D_206E_200D_200E_202B_206D_206A_202E_200D_202E(Stream P_0, Stream P_1)
	{
		P_0.CopyTo(P_1);
	}

	static byte[] _202C_200C_206B_202B_206C_206D_206D_206C_202B_206C_206B_202B_200E_200C_200F_202B_200C_206F_200B_206F_206A_200B_200C_206E_206A_206F_206C_206C_200C_202D_206C_200F_206A_206F_202C_200E_202D_206B_206E_202E_202E(MemoryStream P_0)
	{
		return P_0.ToArray();
	}

	static void _200E_202A_206F_206C_200B_200C_200F_200F_202D_200B_202A_200E_202D_206D_202C_202D_206E_202B_202E_200C_206F_202A_206F_202D_206C_200F_200E_206D_206C_206A_206B_200D_206D_202B_200D_206E_206F_200D_202A_206D_202E(IDisposable P_0)
	{
		P_0.Dispose();
	}

	static SHA256 _206D_206F_200F_202E_206C_206D_202C_206B_200F_206D_202C_206D_202D_206B_202C_206E_202A_200F_202E_200B_206B_200B_202B_206A_202A_200C_202E_206E_200F_206D_200D_200C_200F_202E_202A_200C_206A_202D_206F_206C_202E()
	{
		return SHA256.Create();
	}

	static byte[] _200F_206A_202B_206F_206A_206A_206D_202B_200D_202A_206A_206F_206C_206D_200F_200C_206A_202A_206B_202A_202C_206F_200E_202E_200F_206F_206D_206E_202C_202B_206A_206B_206A_206A_200C_202A_200B_202D_206D_202B_202E(HashAlgorithm P_0, byte[] P_1)
	{
		return P_0.ComputeHash(P_1);
	}

	static StringBuilder _202A_206A_206F_202C_206F_202B_206E_200C_200F_206C_202B_202A_202C_200D_206B_202C_202B_200F_200F_202A_202C_206B_206A_206C_200E_206E_206F_202A_200B_202D_202B_202D_202E_200E_202C_206D_202E_206A_206A_206C_202E(int P_0)
	{
		return new StringBuilder(P_0);
	}

	static StringBuilder _206C_206C_206E_200D_202B_206D_206A_202E_206E_200B_200B_202D_206B_200D_202B_202E_200E_202C_200B_200D_200C_206C_200D_206C_206A_202B_200E_200B_200F_202C_200F_206A_206D_200D_206E_206C_200B_202D_202B_206A_202E(StringBuilder P_0, string P_1)
	{
		return P_0.Append(P_1);
	}

	static string _206A_206A_202B_200B_200D_206F_200F_200F_206D_202B_202A_200B_202C_200E_202E_200B_202C_200C_202C_206D_206E_200D_200C_206F_200D_206B_200B_202B_202E_200B_202A_200B_200F_200B_200F_202A_200F_206D_206B_206D_202E(object P_0)
	{
		return P_0.ToString();
	}

	static bool _206E_200F_200D_206A_206D_200C_206B_206F_206B_202A_200D_202A_200F_202E_202C_202B_200B_202B_200F_206D_200C_206F_202C_200E_200B_200C_202D_206D_206A_206D_202E_202C_202B_202B_206A_206C_202D_200F_200E_200C_202E(string P_0, string P_1, StringComparison P_2)
	{
		return string.Equals(P_0, P_1, P_2);
	}

	static RSACryptoServiceProvider _206E_206B_202A_206E_200E_206A_206F_206C_200D_202B_202C_202D_206A_206B_202A_206B_206F_206F_206E_206C_200F_202D_206A_206C_200F_202A_202C_200E_200B_202A_206C_206F_206C_206F_202E_200C_202B_206C_200B_202C_202E()
	{
		return new RSACryptoServiceProvider();
	}

	static void _202E_200B_206B_200D_200B_206D_200C_206C_206F_206A_200D_202E_206F_200E_200D_202C_206F_202B_202C_200E_206B_200F_202D_200B_200E_206C_202C_202A_200F_206D_202A_206F_206B_202C_202B_202A_202E_202D_206F_206E_202E(AsymmetricAlgorithm P_0, string P_1)
	{
		P_0.FromXmlString(P_1);
	}

	static byte[] _200B_200F_206F_200C_206C_202D_206C_200E_202A_206B_202D_202C_202A_200D_200F_200D_202D_200C_202C_202B_200D_202A_200C_200C_202E_206C_200E_206F_206E_202A_200D_206B_200C_202E_202C_206C_200D_200B_202B_202E_202E(string P_0)
	{
		return Convert.FromBase64String(P_0);
	}

	static bool _206F_206C_200B_206D_200E_206E_202A_200F_202A_206B_206E_200E_200C_200E_206A_206A_206C_206F_202E_202D_206B_206C_206D_206E_206C_200D_202D_202A_202B_200C_202B_202D_206B_206D_200C_206B_206E_206C_202C_202E(RSACryptoServiceProvider P_0, byte[] P_1, object P_2, byte[] P_3)
	{
		return P_0.VerifyData(P_1, P_2, P_3);
	}

	static void _200E_200C_200F_206C_200F_206C_202D_206A_202A_200E_200B_200D_202E_206B_200B_206C_206E_202B_206A_200C_206C_206F_202D_202E_206A_200E_202C_206F_206D_200F_202B_200E_202C_200E_202B_200C_206F_206F_206E_200D_202E(string P_0, byte[] P_1)
	{
		File.WriteAllBytes(P_0, P_1);
	}

	static Delegate _200C_200F_200C_200D_200E_202C_200D_200E_206C_200F_202B_202D_202D_202A_202D_202A_200F_200F_200B_200E_202C_202D_202A_206C_206F_202D_206D_206B_200D_206B_206C_206E_202E_200E_206C_206A_200B_202A_200C_200C_202E(IntPtr P_0, Type P_1)
	{
		return Marshal.GetDelegateForFunctionPointer(P_0, P_1);
	}

	static int _200C_202C_200F_202D_206E_200C_206C_206C_200D_206F_206D_206B_206C_202B_200F_206D_200B_200E_202D_200D_206D_202D_206B_206B_206B_206B_200B_206D_200B_206A_202C_206D_200F_206F_206C_206F_206B_202D_206D_200C_202E(string P_0)
	{
		return P_0.Length;
	}
}
