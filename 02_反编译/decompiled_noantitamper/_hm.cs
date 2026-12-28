using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Text;
using System.Globalization;
using System.IO;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Windows.Forms;

internal sealed class _hm : Form
{
	[CompilerGenerated]
	private sealed class _ce
	{
		public List<int[]> _CI;

		public List<Color> _7A;

		public void _fC(int P_0, int P_1, int P_2, int P_3, Color P_4)
		{
			_CI.Add(new int[4] { P_0, P_1, P_2, P_3 });
			_7A.Add(P_4);
		}
	}

	private const int _EE = 7000;

	private const int _FI = 60;

	private const int _YL = 160;

	private static readonly string[][] _fd;

	internal static readonly int _Ef;

	private readonly System.Windows.Forms.Timer _0d = new System.Windows.Forms.Timer();

	private readonly DateTime _kK = DateTime.Now;

	private float _fg;

	private int _qj = 3400;

	private int _Ng;

	private static Image _ig;

	private static bool _IK;

	private bool _Oc;

	private static readonly int[] _sI;

	private static readonly int[] _UK;

	private static readonly int[] _He;

	private static readonly int[] _Se;

	protected override CreateParams CreateParams
	{
		get
		{
			CreateParams createParams = base.CreateParams;
			try
			{
				createParams.ClassStyle |= 131072;
			}
			catch
			{
			}
			return createParams;
		}
	}

	public int _hG
	{
		set
		{
			if (num <= 300)
			{
				return;
			}
			while (true)
			{
				int num2 = 143562944;
				while (true)
				{
					uint num3;
					switch ((num3 = (uint)(num2 ^ 0x6B02BAC1)) % 3)
					{
					case 2u:
						break;
					default:
						return;
					case 1u:
						goto IL_002a;
					case 0u:
						return;
					}
					break;
					IL_002a:
					_qj = num;
					num2 = (int)(num3 * 1327122575) ^ -1923550706;
				}
			}
		}
	}

	private static int _kg()
	{
		return 0;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static int _pH(DateTime P_0)
	{
		int result = default;
		try
		{
			string environmentVariable = Environment.GetEnvironmentVariable(_003CModule_003E._206C_206E_206A_206E_206C_202C_206F_206D_202B_202A_200C_206C_200B_206C_202E_200E_202E_202B_206C_206F_200B_200D_202D_200D_206F_200B_200D_206C_206D_206E_202B_206C_206A_200F_202A_200E_206D_206E_202D_200F_202E<string>(1732948450));
			string key = default;
			int value = default;
			int dayOfMonth = default;
			int month = default;
			int day = default;
			while (true)
			{
				IL_0012:
				int num = -674302367;
				while (true)
				{
					uint num2;
					switch ((num2 = (uint)(num ^ -71401255)) % 22)
					{
					case 9u:
						break;
					default:
						goto end_IL_0017;
					case 14u:
						result = 7;
						num = -315996261;
						continue;
					case 16u:
						goto IL_008f;
					case 0u:
						goto IL_00a1;
					case 17u:
					{
						int num3;
						int num4;
						if (_Re._YJ == null)
						{
							num3 = -1737144896;
							num4 = num3;
						}
						else
						{
							num3 = -2111189529;
							num4 = num3;
						}
						num = num3 ^ (int)(num2 * 1050955248);
						continue;
					}
					case 4u:
						goto end_IL_0017;
					case 12u:
						if (_Re._YJ.TryGetValue(key, out value))
						{
							num = -494303936;
							continue;
						}
						goto case 3u;
					case 1u:
						goto end_IL_0017;
					case 21u:
						goto IL_0128;
					case 19u:
						_Re._YJ = new Dictionary<string, int>(15)
						{
							{
								_003CModule_003E._206F_206A_202A_200D_200E_206E_200C_200D_200C_202A_200C_206F_200D_202A_202E_202B_200E_206E_206A_206E_202A_206A_206D_206C_206D_202B_200E_200B_206A_202E_200B_206A_206D_206F_206B_206A_202C_200D_206A_206C_202E<string>(1838568771),
								0
							},
							{
								_003CModule_003E._206C_206E_206A_206E_206C_202C_206F_206D_202B_202A_200C_206C_200B_206C_202E_200E_202E_202B_206C_206F_200B_200D_202D_200D_206F_200B_200D_206C_206D_206E_202B_206C_206A_200F_202A_200E_206D_206E_202D_200F_202E<string>(-1560023560),
								1
							},
							{
								_003CModule_003E._202D_200C_206E_202C_200D_200E_206F_200B_202A_206B_202E_206B_206A_200F_206E_206F_202E_200D_206C_206B_200F_200E_206A_202B_200B_206A_206F_206B_200F_206C_200D_206B_202C_200B_206C_206C_202D_202E_200C_200C_202E<string>(849522997),
								2
							},
							{
								_003CModule_003E._206C_206E_206A_206E_206C_202C_206F_206D_202B_202A_200C_206C_200B_206C_202E_200E_202E_202B_206C_206F_200B_200D_202D_200D_206F_200B_200D_206C_206D_206E_202B_206C_206A_200F_202A_200E_206D_206E_202D_200F_202E<string>(-1462424097),
								3
							},
							{
								_003CModule_003E._200F_202C_206C_200E_202D_206F_200E_206C_202C_202B_206A_206D_200E_200E_202B_202B_200D_206E_206B_206D_202E_200B_202E_200B_200E_202C_206D_206F_206A_200E_206A_202C_202C_206C_206C_202A_202B_202D_200B_206E_202E<string>(993822787),
								4
							},
							{
								_003CModule_003E._206F_206A_202A_200D_200E_206E_200C_200D_200C_202A_200C_206F_200D_202A_202E_202B_200E_206E_206A_206E_202A_206A_206D_206C_206D_202B_200E_200B_206A_202E_200B_206A_206D_206F_206B_206A_202C_200D_206A_206C_202E<string>(258940830),
								5
							},
							{
								_003CModule_003E._206C_206E_206A_206E_206C_202C_206F_206D_202B_202A_200C_206C_200B_206C_202E_200E_202E_202B_206C_206F_200B_200D_202D_200D_206F_200B_200D_206C_206D_206E_202B_206C_206A_200F_202A_200E_206D_206E_202D_200F_202E<string>(1010594239),
								6
							},
							{
								_003CModule_003E._202D_200C_206E_202C_200D_200E_206F_200B_202A_206B_202E_206B_206A_200F_206E_206F_202E_200D_206C_206B_200F_200E_206A_202B_200B_206A_206F_206B_200F_206C_200D_206B_202C_200B_206C_206C_202D_202E_200C_200C_202E<string>(-21737465),
								7
							},
							{
								_003CModule_003E._206C_206E_206A_206E_206C_202C_206F_206D_202B_202A_200C_206C_200B_206C_202E_200E_202E_202B_206C_206F_200B_200D_202D_200D_206F_200B_200D_206C_206D_206E_202B_206C_206A_200F_202A_200E_206D_206E_202D_200F_202E<string>(-1644465709),
								8
							},
							{
								_003CModule_003E._200F_202C_206C_200E_202D_206F_200E_206C_202C_202B_206A_206D_200E_200E_202B_202B_200D_206E_206B_206D_202E_200B_202E_200B_200E_202C_206D_206F_206A_200E_206A_202C_202C_206C_206C_202A_202B_202D_200B_206E_202E<string>(-1013194194),
								9
							},
							{
								_003CModule_003E._200F_206E_206D_206D_202D_200B_200F_200E_202C_200E_206D_202E_200D_202E_202B_206A_200C_200F_200E_202C_202D_206A_200B_200E_202E_206F_206C_200B_200C_206C_206D_202A_202C_200C_206F_202A_206D_206B_206F_202E<string>(-756897404),
								10
							},
							{
								_003CModule_003E._200F_206E_206D_206D_202D_200B_200F_200E_202C_200E_206D_202E_200D_202E_202B_206A_200C_200F_200E_202C_202D_206A_200B_200E_202E_206F_206C_200B_200C_206C_206D_202A_202C_200C_206F_202A_206D_206B_206F_202E<string>(58459061),
								11
							},
							{
								_003CModule_003E._206F_206A_202A_200D_200E_206E_200C_200D_200C_202A_200C_206F_200D_202A_202E_202B_200E_206E_206A_206E_202A_206A_206D_206C_206D_202B_200E_200B_206A_202E_200B_206A_206D_206F_206B_206A_202C_200D_206A_206C_202E<string>(-164097969),
								12
							},
							{
								_003CModule_003E._200F_206E_206D_206D_202D_200B_200F_200E_202C_200E_206D_202E_200D_202E_202B_206A_200C_200F_200E_202C_202D_206A_200B_200E_202E_206F_206C_200B_200C_206C_206D_202A_202C_200C_206F_202A_206D_206B_206F_202E<string>(1036886819),
								13
							},
							{
								_003CModule_003E._202D_200C_206E_202C_200D_200E_206F_200B_202A_206B_202E_206B_206A_200F_206E_206F_202E_200D_206C_206B_200F_200E_206A_202B_200B_206A_206F_206B_200F_206C_200D_206B_202C_200B_206C_206C_202D_202E_200C_200C_202E<string>(2098678414),
								14
							}
						};
						num = -433861609;
						continue;
					case 7u:
						switch (value)
						{
						case 12:
						case 13:
							break;
						case 0:
						case 1:
							goto IL_008f;
						case 2:
						case 3:
							goto IL_00a1;
						case 8:
						case 9:
							goto IL_0128;
						default:
							goto IL_02b3;
						case 4:
						case 5:
							goto IL_02de;
						case 10:
						case 11:
							goto IL_0347;
						case 6:
						case 7:
							goto IL_0354;
						case 14:
							goto IL_038e;
						}
						goto case 14u;
					case 13u:
						goto end_IL_0017;
					case 20u:
						goto IL_02de;
					case 6u:
						if (!string.IsNullOrEmpty(environmentVariable))
						{
							num = ((int)num2 * -884970792) ^ 0x42170335;
							continue;
						}
						goto case 3u;
					case 18u:
						if ((key = environmentVariable.Trim().ToLowerInvariant()) != null)
						{
							num = ((int)num2 * -503382825) ^ 0x6CDB046C;
							continue;
						}
						goto case 3u;
					case 8u:
						goto end_IL_0017;
					case 10u:
						goto IL_0347;
					case 5u:
						goto IL_0354;
					case 15u:
						goto end_IL_0017;
					case 11u:
						goto IL_038e;
					case 2u:
						goto end_IL_0017;
					case 3u:
						{
							try
							{
								ChineseLunisolarCalendar chineseLunisolarCalendar = new ChineseLunisolarCalendar();
								while (true)
								{
									IL_03a6:
									int num5 = -1245780113;
									while (true)
									{
										switch ((num2 = (uint)(num5 ^ -71401255)) % 10)
										{
										case 5u:
											break;
										default:
											goto end_IL_03ab;
										case 1u:
											result = 2;
											goto end_IL_0017;
										case 7u:
										{
											int num9;
											int num10;
											if (dayOfMonth > 7)
											{
												num9 = -77912342;
												num10 = num9;
											}
											else
											{
												num9 = -759646397;
												num10 = num9;
											}
											num5 = num9 ^ (int)(num2 * 1002889696);
											continue;
										}
										case 2u:
										{
											int num13;
											int num14;
											if (month != 1)
											{
												num13 = -1780060674;
												num14 = num13;
											}
											else
											{
												num13 = -354248808;
												num14 = num13;
											}
											num5 = num13 ^ (int)(num2 * 1073809218);
											continue;
										}
										case 3u:
										{
											int num8;
											if (month != 8)
											{
												num5 = -376690605;
												num8 = num5;
											}
											else
											{
												num5 = -1354406407;
												num8 = num5;
											}
											continue;
										}
										case 0u:
											result = 1;
											goto end_IL_0017;
										case 9u:
										{
											int num11;
											int num12;
											if (dayOfMonth <= 16)
											{
												num11 = -312280404;
												num12 = num11;
											}
											else
											{
												num11 = -407019601;
												num12 = num11;
											}
											num5 = num11 ^ ((int)num2 * -551982884);
											continue;
										}
										case 8u:
											month = chineseLunisolarCalendar.GetMonth(P_0);
											dayOfMonth = chineseLunisolarCalendar.GetDayOfMonth(P_0);
											num5 = ((int)num2 * -1586881880) ^ 0x5444A253;
											continue;
										case 6u:
										{
											int num6;
											int num7;
											if (dayOfMonth < 13)
											{
												num6 = 1370350643;
												num7 = num6;
											}
											else
											{
												num6 = 1213356736;
												num7 = num6;
											}
											num5 = num6 ^ ((int)num2 * -1087582549);
											continue;
										}
										case 4u:
											goto end_IL_03ab;
										}
										goto IL_03a6;
										continue;
										end_IL_03ab:
										break;
									}
									break;
								}
							}
							catch
							{
							}
							int month2 = P_0.Month;
							while (true)
							{
								IL_04e8:
								int num15 = -903758412;
								while (true)
								{
									switch ((num2 = (uint)(num15 ^ -71401255)) % 23)
									{
									case 3u:
										break;
									case 15u:
									{
										int num36;
										if (month2 == 1)
										{
											num15 = -1311797425;
											num36 = num15;
										}
										else
										{
											num15 = -662987770;
											num36 = num15;
										}
										continue;
									}
									case 9u:
										goto end_IL_04ed;
									case 17u:
										goto end_IL_04ed;
									case 12u:
									{
										int num21;
										if (month2 != 6)
										{
											num15 = -1033923113;
											num21 = num15;
										}
										else
										{
											num15 = -1977420487;
											num21 = num15;
										}
										continue;
									}
									case 22u:
									{
										int num28;
										if (month2 != 12)
										{
											num15 = -154848431;
											num28 = num15;
										}
										else
										{
											num15 = -1346291447;
											num28 = num15;
										}
										continue;
									}
									case 4u:
									{
										int num31;
										int num32;
										if (day < 1)
										{
											num31 = -1597867544;
											num32 = num31;
										}
										else
										{
											num31 = -2073665549;
											num32 = num31;
										}
										num15 = num31 ^ ((int)num2 * -1513716358);
										continue;
									}
									case 13u:
									{
										int num37;
										int num38;
										if (day > 2)
										{
											num37 = -687320584;
											num38 = num37;
										}
										else
										{
											num37 = -204674631;
											num38 = num37;
										}
										num15 = num37 ^ (int)(num2 * 858058525);
										continue;
									}
									case 6u:
										result = 4;
										goto end_IL_04ed;
									case 10u:
									{
										day = P_0.Day;
										int num19;
										int num20;
										if (month2 != 10)
										{
											num19 = 1833496260;
											num20 = num19;
										}
										else
										{
											num19 = 683544606;
											num20 = num19;
										}
										num15 = num19 ^ (int)(num2 * 1107208334);
										continue;
									}
									case 18u:
										result = 3;
										num15 = ((int)num2 * -1617302775) ^ 0xE0BCDD7;
										continue;
									case 20u:
										result = 5;
										num15 = -1472228868;
										continue;
									case 0u:
									{
										int num33;
										if (month2 == 10)
										{
											num15 = -265706107;
											num33 = num15;
										}
										else
										{
											num15 = -900401509;
											num33 = num15;
										}
										continue;
									}
									case 11u:
									{
										int num26;
										int num27;
										if (day >= 31)
										{
											num26 = -1653180697;
											num27 = num26;
										}
										else
										{
											num26 = -1760796175;
											num27 = num26;
										}
										num15 = num26 ^ (int)(num2 * 588352178);
										continue;
									}
									case 19u:
									{
										int num22;
										int num23;
										if (day == 31)
										{
											num22 = 346749661;
											num23 = num22;
										}
										else
										{
											num22 = 1367437755;
											num23 = num22;
										}
										num15 = num22 ^ ((int)num2 * -2088016008);
										continue;
									}
									case 5u:
										result = 7;
										goto end_IL_04ed;
									case 14u:
										result = 6;
										goto end_IL_04ed;
									case 2u:
									{
										int num34;
										int num35;
										if (day < 24)
										{
											num34 = 1313517232;
											num35 = num34;
										}
										else
										{
											num34 = 726685589;
											num35 = num34;
										}
										num15 = num34 ^ (int)(num2 * 284019014);
										continue;
									}
									case 1u:
									{
										int num29;
										int num30;
										if (day <= 26)
										{
											num29 = 1147454907;
											num30 = num29;
										}
										else
										{
											num29 = 474545836;
											num30 = num29;
										}
										num15 = num29 ^ ((int)num2 * -31789333);
										continue;
									}
									case 16u:
									{
										int num24;
										int num25;
										if (day != 1)
										{
											num24 = -976090377;
											num25 = num24;
										}
										else
										{
											num24 = -558787564;
											num25 = num24;
										}
										num15 = num24 ^ ((int)num2 * -333030441);
										continue;
									}
									case 21u:
									{
										int num17;
										int num18;
										if (day > 7)
										{
											num17 = -1269700254;
											num18 = num17;
										}
										else
										{
											num17 = -2053617859;
											num18 = num17;
										}
										num15 = num17 ^ ((int)num2 * -25367717);
										continue;
									}
									case 8u:
									{
										int num16;
										if (month2 != 12)
										{
											num15 = -977834492;
											num16 = num15;
										}
										else
										{
											num15 = -617010937;
											num16 = num15;
										}
										continue;
									}
									default:
										goto IL_07c8;
									}
									goto IL_04e8;
									continue;
									end_IL_04ed:
									break;
								}
								break;
							}
							goto end_IL_0017;
						}
						IL_00a1:
						result = 2;
						goto end_IL_0017;
						IL_038e:
						result = 0;
						num = -668580513;
						continue;
						IL_0354:
						result = 4;
						num = -1994104090;
						continue;
						IL_0347:
						result = 6;
						num = -1453741208;
						continue;
						IL_02de:
						result = 3;
						num = -695052129;
						continue;
						IL_02b3:
						num = ((int)num2 * -1072380269) ^ -1084562681;
						continue;
						IL_0128:
						result = 5;
						num = -275911340;
						continue;
						IL_008f:
						result = 1;
						goto end_IL_0017;
					}
					goto IL_0012;
					continue;
					end_IL_0017:
					break;
				}
				break;
			}
		}
		catch
		{
			goto IL_07c8;
		}
		return result;
		IL_07c8:
		return 0;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static string _wG()
	{
		int ef = _Ef;
		while (true)
		{
			int num = 178005431;
			while (true)
			{
				uint num2;
				switch ((num2 = (uint)(num ^ 0x62BAD67C)) % 11)
				{
				case 8u:
					break;
				case 6u:
					return _003CModule_003E._200F_202C_206C_200E_202D_206F_200E_206C_202C_202B_206A_206D_200E_200E_202B_202B_200D_206E_206B_206D_202E_200B_202E_200B_200E_202C_206D_206F_206A_200E_206A_202C_202C_206C_206C_202A_202B_202D_200B_206E_202E<string>(-1302648214);
				case 0u:
					goto IL_0060;
				case 3u:
					goto IL_0074;
				case 2u:
					num = ((int)num2 * -443651683) ^ -92984899;
					continue;
				case 4u:
					goto IL_009a;
				case 5u:
					goto IL_00b1;
				case 7u:
					goto IL_00c8;
				case 1u:
					switch (ef)
					{
					case 6:
						break;
					case 4:
						goto IL_0060;
					case 3:
						goto IL_0074;
					case 2:
						goto IL_009a;
					case 7:
						goto IL_00b1;
					case 5:
						goto IL_00c8;
					default:
						goto IL_0103;
					case 1:
						goto IL_0115;
					}
					goto case 6u;
				case 10u:
					goto IL_0115;
				default:
					{
						return null;
					}
					IL_0115:
					return _003CModule_003E._200F_202C_206C_200E_202D_206F_200E_206C_202C_202B_206A_206D_200E_200E_202B_202B_200D_206E_206B_206D_202E_200B_202E_200B_200E_202C_206D_206F_206A_200E_206A_202C_202C_206C_206C_202A_202B_202D_200B_206E_202E<string>(-436655321);
					IL_0103:
					num = ((int)num2 * -794471026) ^ -1691218311;
					continue;
					IL_00c8:
					return _003CModule_003E._202D_200C_206E_202C_200D_200E_206F_200B_202A_206B_202E_206B_206A_200F_206E_206F_202E_200D_206C_206B_200F_200E_206A_202B_200B_206A_206F_206B_200F_206C_200D_206B_202C_200B_206C_206C_202D_202E_200C_200C_202E<string>(-1802316424);
					IL_00b1:
					return _003CModule_003E._206C_206E_206A_206E_206C_202C_206F_206D_202B_202A_200C_206C_200B_206C_202E_200E_202E_202B_206C_206F_200B_200D_202D_200D_206F_200B_200D_206C_206D_206E_202B_206C_206A_200F_202A_200E_206D_206E_202D_200F_202E<string>(1719791136);
					IL_009a:
					return _003CModule_003E._200F_206E_206D_206D_202D_200B_200F_200E_202C_200E_206D_202E_200D_202E_202B_206A_200C_200F_200E_202C_202D_206A_200B_200E_202E_206F_206C_200B_200C_206C_206D_202A_202C_200C_206F_202A_206D_206B_206F_202E<string>(1852243284);
					IL_0074:
					return _003CModule_003E._200F_206E_206D_206D_202D_200B_200F_200E_202C_200E_206D_202E_200D_202E_202B_206A_200C_200F_200E_202C_202D_206A_200B_200E_202E_206F_206C_200B_200C_206C_206D_202A_202C_200C_206F_202A_206D_206B_206F_202E<string>(-1790438840);
					IL_0060:
					return _003CModule_003E._202D_200C_206E_202C_200D_200E_206F_200B_202A_206B_202E_206B_206A_200F_206E_206F_202E_200D_206C_206B_200F_200E_206A_202B_200B_206A_206F_206B_200F_206C_200D_206B_202C_200B_206C_206C_202D_202E_200C_200C_202E<string>(-495425731);
				}
				break;
			}
		}
	}

	public _hm()
	{
		while (true)
		{
			int num = 1875018076;
			while (true)
			{
				uint num2;
				switch ((num2 = (uint)(num ^ 0xAE17E19)) % 6)
				{
				case 2u:
					break;
				case 1u:
					SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer, value: true);
					num = ((int)num2 * -1865937671) ^ 0x336CD7E4;
					continue;
				case 3u:
					ShowInTaskbar = false;
					num = ((int)num2 * -858099317) ^ -762961391;
					continue;
				case 0u:
					FormBorderStyle = FormBorderStyle.None;
					StartPosition = FormStartPosition.CenterScreen;
					num = (int)(num2 * 510816655) ^ -204906494;
					continue;
				case 5u:
					BackColor = _LA._wF;
					num = (int)((num2 * 1276367723) ^ 0x2DC3EB2E);
					continue;
				default:
					ClientSize = new Size(600, 510);
					try
					{
						Region = new Region(_LA._Nd(new Rectangle(0, 0, Width, Height), 20));
					}
					catch
					{
					}
					_0d.Interval = 16;
					_0d.Tick += delegate
					{
						_fg = (float)((DateTime.Now - _kK).TotalMilliseconds / Math.Max(600.0, (double)_qj - 800.0));
						while (true)
						{
							int num3 = 4209488;
							while (true)
							{
								uint num4;
								switch ((num4 = (uint)(num3 ^ 0x463240E)) % 4)
								{
								case 3u:
									break;
								case 2u:
									_Ng = (int)((long)(DateTime.Now - _kK).TotalMilliseconds / 42 % 60);
									num3 = (int)(num4 * 458291000) ^ -1020921309;
									continue;
								case 1u:
									if (_fg > 1f)
									{
										num3 = ((int)num4 * -1879728007) ^ 0x257BC0CF;
										continue;
									}
									goto IL_00c3;
								default:
									{
										_fg = 1f;
										goto IL_00c3;
									}
									IL_00c3:
									try
									{
										Invalidate();
										return;
									}
									catch
									{
										return;
									}
								}
								break;
							}
						}
					};
					return;
				}
				break;
			}
		}
	}

	protected void _DL(EventArgs P_0)
	{
		base.OnShown(P_0);
		try
		{
			_0d.Start();
		}
		catch
		{
		}
	}

	protected void _ym(MouseEventArgs P_0)
	{
		if (!(_fg >= 1f))
		{
			return;
		}
		while (true)
		{
			int num = 696637737;
			while (true)
			{
				uint num2;
				switch ((num2 = (uint)(num ^ 0x2CA66C63)) % 3)
				{
				case 0u:
					break;
				default:
					return;
				case 1u:
					goto IL_002f;
				case 2u:
					return;
				}
				break;
				IL_002f:
				_8F();
				num = (int)(num2 * 826369859) ^ -1954334548;
			}
		}
	}

	protected void _RJ(KeyEventArgs P_0)
	{
		if (!(_fg >= 1f))
		{
			return;
		}
		while (true)
		{
			int num = 1734009229;
			while (true)
			{
				uint num2;
				switch ((num2 = (uint)(num ^ 0x2B2F290F)) % 3)
				{
				case 2u:
					break;
				default:
					return;
				case 1u:
					goto IL_002f;
				case 0u:
					return;
				}
				break;
				IL_002f:
				_8F();
				num = (int)((num2 * 1789808668) ^ 0x939D396);
			}
		}
	}

	public void _8F()
	{
		if (_Oc)
		{
			while (true)
			{
				uint num;
				switch ((num = 913847837u) % 3)
				{
				case 0u:
					continue;
				case 2u:
					return;
				}
				break;
			}
		}
		_Oc = true;
		try
		{
			_0d.Stop();
		}
		catch
		{
		}
		try
		{
			double num2 = 1.0;
			while (true)
			{
				IL_005b:
				int num3 = 1687344503;
				while (true)
				{
					uint num;
					switch ((num = (uint)(num3 ^ 0x7918B86C)) % 5)
					{
					case 0u:
						break;
					default:
						goto end_IL_0060;
					case 2u:
					{
						int num4;
						if (!(num2 <= 0.0))
						{
							num3 = 875624090;
							num4 = num3;
						}
						else
						{
							num3 = 244663888;
							num4 = num3;
						}
						continue;
					}
					case 1u:
						Opacity = num2;
						Application.DoEvents();
						Thread.Sleep(10);
						num2 -= 0.14;
						num3 = 1628364419;
						continue;
					case 3u:
						num3 = (int)((num * 2133478345) ^ 0x6A1A4DB0);
						continue;
					case 4u:
						goto end_IL_0060;
					}
					goto IL_005b;
					continue;
					end_IL_0060:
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
			Close();
		}
		catch
		{
		}
	}

	private static void _8E(Graphics P_0, Brush P_1, Rectangle P_2, int P_3)
	{
		GraphicsPath graphicsPath = _LA._Nd(P_2, P_3);
		try
		{
			P_0.FillPath(P_1, graphicsPath);
		}
		finally
		{
			if (graphicsPath != null)
			{
				while (true)
				{
					IL_0015:
					int num = 1155946632;
					while (true)
					{
						uint num2;
						switch ((num2 = (uint)(num ^ 0x48A8ACA)) % 3)
						{
						case 2u:
							break;
						default:
							goto end_IL_001a;
						case 1u:
							goto IL_0037;
						case 0u:
							goto end_IL_001a;
						}
						goto IL_0015;
						IL_0037:
						((IDisposable)graphicsPath).Dispose();
						num = ((int)num2 * -360766438) ^ 0x40699D6B;
						continue;
						end_IL_001a:
						break;
					}
					break;
				}
			}
		}
	}

	private static void _pG(Graphics P_0, Color P_1, Rectangle P_2, int P_3, float P_4)
	{
		Pen pen = new Pen(P_1, P_4);
		try
		{
			GraphicsPath graphicsPath = _LA._Nd(P_2, P_3);
			try
			{
				P_0.DrawPath(pen, graphicsPath);
			}
			finally
			{
				if (graphicsPath != null)
				{
					while (true)
					{
						IL_001e:
						int num = -194612241;
						while (true)
						{
							uint num2;
							switch ((num2 = (uint)(num ^ -1126591013)) % 3)
							{
							case 0u:
								break;
							default:
								goto end_IL_0023;
							case 2u:
								goto IL_0040;
							case 1u:
								goto end_IL_0023;
							}
							goto IL_001e;
							IL_0040:
							((IDisposable)graphicsPath).Dispose();
							num = ((int)num2 * -699059930) ^ -949791292;
							continue;
							end_IL_0023:
							break;
						}
						break;
					}
				}
			}
		}
		finally
		{
			if (pen != null)
			{
				while (true)
				{
					IL_005b:
					int num3 = -509807309;
					while (true)
					{
						uint num2;
						switch ((num2 = (uint)(num3 ^ -1126591013)) % 3)
						{
						case 2u:
							break;
						default:
							goto end_IL_0060;
						case 1u:
							goto IL_007d;
						case 0u:
							goto end_IL_0060;
						}
						goto IL_005b;
						IL_007d:
						((IDisposable)pen).Dispose();
						num3 = (int)(num2 * 521355370) ^ -1714292598;
						continue;
						end_IL_0060:
						break;
					}
					break;
				}
			}
		}
	}

	private static void _8c(Graphics P_0, int P_1, int P_2, int P_3, int P_4, int P_5, Color P_6)
	{
		SolidBrush solidBrush = new SolidBrush(P_6);
		try
		{
			P_0.FillRectangle(solidBrush, P_1 * P_5, P_2 * P_5, P_3 * P_5, P_4 * P_5);
		}
		finally
		{
			if (solidBrush != null)
			{
				while (true)
				{
					IL_0025:
					int num = -34889146;
					while (true)
					{
						uint num2;
						switch ((num2 = (uint)(num ^ -1074922162)) % 3)
						{
						case 2u:
							break;
						default:
							goto end_IL_002a;
						case 1u:
							goto IL_0047;
						case 0u:
							goto end_IL_002a;
						}
						goto IL_0025;
						IL_0047:
						((IDisposable)solidBrush).Dispose();
						num = (int)(num2 * 438279979) ^ -120742913;
						continue;
						end_IL_002a:
						break;
					}
					break;
				}
			}
		}
	}

	private static void _re(Graphics P_0, int P_1, int P_2, int P_3, bool P_4, int P_5, bool P_6, bool P_7)
	{
		if (P_4)
		{
			goto IL_000e;
		}
		goto IL_0b45;
		IL_000e:
		int num = 1709822307;
		goto IL_0013;
		IL_0013:
		Color arg4 = default;
		int arg7 = default;
		int num11 = default;
		int num14 = default;
		int num15 = default;
		Action<int, int, int, int, Color> action = default;
		int num16 = default;
		int num17 = default;
		Color arg2 = default;
		Color arg5 = default;
		int num30 = default;
		Color arg3 = default;
		List<int[]> _CI = default;
		int num22 = default;
		int num19 = default;
		int num24 = default;
		int num32 = default;
		Color arg8 = default;
		Color arg6 = default;
		int num20 = default;
		List<Color> _7A = default;
		int num23 = default;
		int num25 = default;
		int num29 = default;
		Color color = default;
		int[] array = default;
		while (true)
		{
			int num18;
			int num13;
			int num28;
			int num12;
			int num37;
			int num21;
			int num31;
			uint num2;
			switch ((num2 = (uint)(num ^ 0x4CAE4C70)) % 81)
			{
			case 13u:
				break;
			case 15u:
				arg4 = Color.FromArgb(255, 200, 44, 44);
				num = (int)((num2 * 490396263) ^ 0x109A762D);
				continue;
			case 21u:
				arg7 = num11 - 5 - num14;
				num = ((int)num2 * -1877869512) ^ -1812262786;
				continue;
			case 76u:
				num18 = 1;
				goto IL_01b4;
			case 39u:
			{
				int arg = num14 - 1 - num15;
				action(P_1 - 2 + num16, num17, 1, arg, arg2);
				action(P_1 + 1 - num16, num17, 1, arg, arg2);
				num = 1573725506;
				continue;
			}
			case 80u:
				action(P_1 + 1 - num16, P_2 - 1, 1, 1, arg5);
				num = ((int)num2 * -1939339881) ^ -370828683;
				continue;
			case 52u:
				num13 = 3;
				goto IL_0224;
			case 7u:
				action(P_1 - 2, num30, 4, 1, arg2);
				num = 1302374347;
				continue;
			case 54u:
				arg3 = Color.FromArgb(255, 255, 214, 170);
				num = (int)(num2 * 861547019) ^ -191748001;
				continue;
			case 31u:
			{
				int num33;
				int num34;
				if (!P_4)
				{
					num33 = -270184690;
					num34 = num33;
				}
				else
				{
					num33 = -873502386;
					num34 = num33;
				}
				num = num33 ^ (int)(num2 * 1630545789);
				continue;
			}
			case 55u:
				arg4 = Color.FromArgb(255, 188, 40, 40);
				arg2 = Color.FromArgb(255, 44, 72, 120);
				num = 1887932464;
				continue;
			case 6u:
				_CI = new List<int[]>();
				num = (int)(num2 * 674128530) ^ -926592202;
				continue;
			case 41u:
				arg4 = Color.FromArgb(255, 140, 170, 186);
				arg2 = Color.FromArgb(255, 58, 74, 96);
				num = (int)(num2 * 454846871) ^ -1060799840;
				continue;
			case 57u:
				num28 = _UK[P_5];
				goto IL_032e;
			case 66u:
				arg4 = Color.FromArgb(255, 176, 36, 52);
				arg2 = Color.FromArgb(255, 58, 40, 60);
				num = ((int)num2 * -1814770365) ^ 0x7FAE6BFB;
				continue;
			case 47u:
				num22 = num17;
				num = (int)((num2 * 705569640) ^ 0x6FAA5A1A);
				continue;
			case 10u:
				action(P_1 - 2 + num16, P_2 - 1, 1, 1, arg5);
				num = (int)((num2 * 118105716) ^ 0x18C1E614);
				continue;
			case 46u:
				num19 = _UK[P_5];
				num = 1271506320;
				continue;
			case 12u:
				num12 = 13;
				goto IL_03ca;
			case 68u:
				arg2 = Color.FromArgb(255, 48, 32, 68);
				num = ((int)num2 * -133209202) ^ 0x3A7D70D8;
				continue;
			case 5u:
				num37 = _sI[P_5];
				goto IL_040c;
			case 45u:
				num = (int)((num2 * 1142604886) ^ 0x65F88FD7);
				continue;
			case 56u:
				goto IL_042b;
			case 64u:
				if (P_6)
				{
					num37 = 0;
					goto IL_040c;
				}
				num = ((int)num2 * -1607374317) ^ 0x6379D796;
				continue;
			case 27u:
				goto IL_045a;
			case 30u:
				switch (_Ef)
				{
				case 2:
					goto IL_04be;
				case 3:
					goto IL_0553;
				case 6:
					goto IL_06de;
				case 5:
					goto IL_08fe;
				case 1:
					goto IL_0ae3;
				case 4:
					goto IL_0bdb;
				}
				num = 1151519566;
				continue;
			case 20u:
				if (P_6)
				{
					num28 = 0;
					goto IL_032e;
				}
				num = (int)(num2 * 736313550) ^ -485966158;
				continue;
			case 23u:
				goto IL_04be;
			case 50u:
				action(P_1 - 1, num24 - 1 - num32, 1, 1, arg8);
				num = ((int)num2 * -932878594) ^ 0x12CE6CFE;
				continue;
			case 24u:
				action(P_1 - 2, num24 + 2, 1, 3, arg8);
				num = (int)((num2 * 209623253) ^ 0x24DBA0A4);
				continue;
			case 11u:
				arg4 = Color.FromArgb(255, 210, 58, 46);
				arg2 = Color.FromArgb(255, 132, 38, 38);
				num = 1131874071;
				continue;
			case 61u:
				goto IL_0553;
			case 9u:
				num = (int)((num2 * 622657962) ^ 0x4804ABE5);
				continue;
			case 70u:
				arg4 = Color.FromArgb(255, 198, 52, 52);
				num = (int)(num2 * 672636506) ^ -2054219898;
				continue;
			case 0u:
				arg4 = Color.FromArgb(255, 248, 246, 240);
				num = 2103270748;
				continue;
			case 71u:
				arg3 = Color.FromArgb(255, 255, 218, 176);
				arg4 = Color.FromArgb(255, 235, 96, 62);
				arg2 = Color.FromArgb(255, 64, 120, 178);
				arg5 = Color.FromArgb(255, 70, 52, 40);
				arg6 = Color.FromArgb(255, 40, 30, 30);
				num = ((int)num2 * -1253792050) ^ 0x4DA6003;
				continue;
			case 26u:
				arg2 = Color.FromArgb(255, 214, 206, 192);
				num = ((int)num2 * -1819993884) ^ 0x5BF9F5FA;
				continue;
			case 37u:
				num = ((int)num2 * -537680668) ^ -791598033;
				continue;
			case 29u:
				num30++;
				num = (int)((num2 * 1665737115) ^ 0x5BA5968B);
				continue;
			case 48u:
			{
				int num35;
				int num36;
				if (P_7)
				{
					num35 = 1661513823;
					num36 = num35;
				}
				else
				{
					num35 = 368489615;
					num36 = num35;
				}
				num = num35 ^ ((int)num2 * -1004707542);
				continue;
			}
			case 43u:
				num20 = num24 + 5;
				num17 = P_2 - num14 + num15;
				num = ((int)num2 * -1226847921) ^ 0x5778A1B5;
				continue;
			case 36u:
				goto IL_06de;
			case 4u:
				num = (int)((num2 * 253863284) ^ 0x215A0A17);
				continue;
			case 33u:
				num = (int)(num2 * 1743621778) ^ -2117680027;
				continue;
			case 62u:
				arg4 = Color.FromArgb(255, 226, 122, 134);
				arg2 = Color.FromArgb(255, 108, 78, 110);
				arg5 = Color.FromArgb(255, 70, 52, 40);
				num = ((int)num2 * -793367394) ^ 0xCEF0606;
				continue;
			case 32u:
				if (!P_6)
				{
					num = (int)(num2 * 671369018) ^ -1373162331;
					continue;
				}
				num21 = 0;
				goto IL_0b9d;
			case 53u:
				_7A = new List<Color>();
				action = (int num47, int num48, int num49, int num50, Color item) =>
				{
					_CI.Add(new int[4] { num47, num48, num49, num50 });
					_7A.Add(item);
				};
				num = (int)((num2 * 1158937767) ^ 0x1754508C);
				continue;
			case 42u:
				arg6 = Color.FromArgb(255, 40, 30, 30);
				num = ((int)num2 * -659391937) ^ 0x548D86D3;
				continue;
			case 22u:
				num = ((int)num2 * -1379324357) ^ 0x3C94FBC9;
				continue;
			case 72u:
				action(P_1 + num23, num24 + 3, 1, 1, arg6);
				num = ((int)num2 * -2055337360) ^ -1045036486;
				continue;
			case 51u:
				arg8 = Color.FromArgb(255, 66, 46, 58);
				num = (int)((num2 * 1680681278) ^ 0x3253A522);
				continue;
			case 28u:
				num = (int)(num2 * 1354341235) ^ -1219936885;
				continue;
			case 2u:
				arg2 = Color.FromArgb(255, 150, 34, 34);
				num = ((int)num2 * -886116928) ^ 0x533B8797;
				continue;
			case 77u:
				num = ((int)num2 * -837173804) ^ 0x9048087;
				continue;
			case 14u:
				goto IL_0880;
			case 65u:
				num = (int)(num2 * 800160337) ^ -163247283;
				continue;
			case 79u:
				action(P_1 + 2, num24 + 2, 1, 3, arg8);
				action(P_1 + 1, num24 - 1, 2, 1, arg8);
				num = ((int)num2 * -2091940203) ^ 0x385E2C25;
				continue;
			case 63u:
				if (num15 != -1)
				{
					num = (int)(num2 * 810248100) ^ -1577961506;
					continue;
				}
				num31 = 1;
				goto IL_098e;
			case 74u:
				goto IL_08fe;
			case 75u:
				action(P_1 - 3, num25 + num19, 1, 2, arg3);
				action(P_1 + 2, num25 - num19, 1, 2, arg3);
				num = ((int)num2 * -23799301) ^ -1853651361;
				continue;
			case 1u:
				num = (int)(num2 * 928831585) ^ -1853039358;
				continue;
			case 73u:
				action(P_1 - 2 + num29, P_2 - 2, 5, 1, arg2);
				num = ((int)num2 * -1885468517) ^ -644304065;
				continue;
			case 25u:
				num31 = 0;
				goto IL_098e;
			case 19u:
				action(P_1 - 2, num24, 5, 2, arg8);
				action(P_1 - 2, num24 + 2, 5, 3, arg3);
				num = ((int)num2 * -44481563) ^ -1923863197;
				continue;
			case 59u:
				action(P_1 - 1, num22, 3, 1, arg2);
				num30 = num22 + 1;
				num = ((int)num2 * -1851028125) ^ -1771089083;
				continue;
			case 58u:
			{
				action(P_1 + num23, num24 + 4, 1, 1, arg6);
				action(P_1 - 1, num20, 3, arg7, arg4);
				num25 = num20 + 1;
				int num26;
				int num27;
				if (!P_6)
				{
					num26 = -514301112;
					num27 = num26;
				}
				else
				{
					num26 = -1095058154;
					num27 = num26;
				}
				num = num26 ^ ((int)num2 * -1605616195);
				continue;
			}
			case 40u:
				action(P_1 + 1 - num16, P_2 - 1, 1, 1, arg5);
				num = (int)(num2 * 1592424351) ^ -1031982574;
				continue;
			case 34u:
				arg2 = Color.FromArgb(255, 120, 32, 32);
				num = (int)(num2 * 1509212644) ^ -1144946171;
				continue;
			case 35u:
				goto IL_0a8a;
			case 78u:
				arg4 = Color.FromArgb(255, 110, 72, 148);
				num = (int)(num2 * 558855025) ^ -580676710;
				continue;
			case 18u:
				if (P_7)
				{
					num18 = -1;
					goto IL_01b4;
				}
				num = (int)(num2 * 1857287492) ^ -1479644357;
				continue;
			case 3u:
				goto IL_0ae3;
			case 49u:
				action(P_1 - 4, P_2 - 8, 4, 1, arg3);
				num = ((int)num2 * -722184795) ^ 0x5258EF2F;
				continue;
			case 38u:
				action(P_1 - 2 + num16, P_2 - 1, 1, 1, arg5);
				num = (int)((num2 * 1682640350) ^ 0x59E362BB);
				continue;
			case 17u:
				goto IL_0b45;
			case 67u:
				arg4 = Color.FromArgb(255, 240, 142, 44);
				arg2 = Color.FromArgb(255, 46, 36, 44);
				num = 830814794;
				continue;
			case 69u:
				num21 = _Se[P_5];
				goto IL_0b9d;
			case 44u:
				action(P_1 + 1, num20, 1, 4, arg3);
				action(P_1 + 1, P_2 - 8, 4, 1, arg3);
				num = 1460022933;
				continue;
			case 60u:
				goto IL_0bdb;
			case 8u:
				if (P_4)
				{
					num12 = 16;
					goto IL_03ca;
				}
				num = ((int)num2 * -2030940932) ^ -890176666;
				continue;
			default:
				{
					SolidBrush solidBrush = new SolidBrush(color);
					try
					{
						int num3 = 0;
						while (true)
						{
							IL_0c4d:
							int num4;
							int num5;
							if (num3 >= _CI.Count)
							{
								num4 = 1294162204;
								num5 = num4;
							}
							else
							{
								num4 = 1939382911;
								num5 = num4;
							}
							while (true)
							{
								switch ((num2 = (uint)(num4 ^ 0x4CAE4C70)) % 6)
								{
								case 3u:
									num4 = 1939382911;
									continue;
								default:
									goto end_IL_0c20;
								case 2u:
									break;
								case 0u:
									P_0.FillRectangle(solidBrush, array[0] * P_3 - 1, array[1] * P_3 - 1, array[2] * P_3 + 2, array[3] * P_3 + 2);
									num4 = (int)((num2 * 1387152209) ^ 0x7AAF82E7);
									continue;
								case 5u:
									num3++;
									num4 = ((int)num2 * -1980473177) ^ -267593207;
									continue;
								case 1u:
									array = _CI[num3];
									num4 = 2050991730;
									continue;
								case 4u:
									goto end_IL_0c20;
								}
								goto IL_0c4d;
								continue;
								end_IL_0c20:
								break;
							}
							break;
						}
					}
					finally
					{
						if (solidBrush != null)
						{
							while (true)
							{
								IL_0ce2:
								int num6 = 1765378853;
								while (true)
								{
									switch ((num2 = (uint)(num6 ^ 0x4CAE4C70)) % 3)
									{
									case 0u:
										break;
									default:
										goto end_IL_0ce7;
									case 1u:
										goto IL_0d05;
									case 2u:
										goto end_IL_0ce7;
									}
									goto IL_0ce2;
									IL_0d05:
									((IDisposable)solidBrush).Dispose();
									num6 = ((int)num2 * -1034166755) ^ 0x6916407E;
									continue;
									end_IL_0ce7:
									break;
								}
								break;
							}
						}
					}
					int num7 = 0;
					while (true)
					{
						if (num7 < _CI.Count)
						{
							int[] array2;
							while (true)
							{
								array2 = _CI[num7];
								int num8 = 999096009;
								while (true)
								{
									switch ((num2 = (uint)(num8 ^ 0x4CAE4C70)) % 3)
									{
									case 2u:
										num8 = 235050068;
										continue;
									case 1u:
										break;
									default:
										goto end_IL_0d48;
									}
									break;
								}
								continue;
								end_IL_0d48:
								break;
							}
							SolidBrush solidBrush2 = new SolidBrush(_7A[num7]);
							try
							{
								P_0.FillRectangle(solidBrush2, array2[0] * P_3, array2[1] * P_3, array2[2] * P_3, array2[3] * P_3);
							}
							finally
							{
								if (solidBrush2 != null)
								{
									while (true)
									{
										IL_0d9a:
										int num9 = 1129880134;
										while (true)
										{
											switch ((num2 = (uint)(num9 ^ 0x4CAE4C70)) % 3)
											{
											case 0u:
												break;
											default:
												goto end_IL_0d9f;
											case 1u:
												goto IL_0dbd;
											case 2u:
												goto end_IL_0d9f;
											}
											goto IL_0d9a;
											IL_0dbd:
											((IDisposable)solidBrush2).Dispose();
											num9 = (int)((num2 * 1417246957) ^ 0x427AAE94);
											continue;
											end_IL_0d9f:
											break;
										}
										break;
									}
								}
							}
							num7++;
							goto IL_0ddb;
						}
						int num10 = 1250863786;
						goto IL_0de0;
						IL_0ddb:
						num10 = 159564067;
						goto IL_0de0;
						IL_0de0:
						switch ((num2 = (uint)(num10 ^ 0x4CAE4C70)) % 3)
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
						goto IL_0ddb;
					}
				}
				IL_03ca:
				num11 = num12;
				if (P_4)
				{
					num13 = 4;
					goto IL_0224;
				}
				num = 193185430;
				continue;
				IL_032e:
				num29 = num28;
				num = 2099376173;
				continue;
				IL_098e:
				num32 = num31;
				num = 1628869552;
				continue;
				IL_0b9d:
				num15 = num21;
				num24 = P_2 - num11 + num15;
				num = 324725562;
				continue;
				IL_01b4:
				num23 = num18;
				num = 735835843;
				continue;
				IL_08fe:
				color = Color.FromArgb(255, 48, 36, 26);
				num = 1245862142;
				continue;
				IL_0224:
				num14 = num13;
				num = 1712589567;
				continue;
				IL_040c:
				num16 = num37;
				num = 1127265772;
				continue;
			}
			break;
			IL_0a8a:
			int num38;
			if (!P_4)
			{
				num = 852323800;
				num38 = num;
			}
			else
			{
				num = 390778074;
				num38 = num;
			}
			continue;
			IL_042b:
			int num39;
			if (!P_6)
			{
				num = 1299895435;
				num39 = num;
			}
			else
			{
				num = 2077985372;
				num39 = num;
			}
			continue;
			IL_04be:
			int num40;
			if (!P_4)
			{
				num = 1566497927;
				num40 = num;
			}
			else
			{
				num = 2050031072;
				num40 = num;
			}
			continue;
			IL_0880:
			int num41;
			if (num30 <= P_2 - 3)
			{
				num = 220137996;
				num41 = num;
			}
			else
			{
				num = 385448690;
				num41 = num;
			}
			continue;
			IL_0553:
			int num42;
			if (!P_4)
			{
				num = 647293127;
				num42 = num;
			}
			else
			{
				num = 227686100;
				num42 = num;
			}
			continue;
			IL_045a:
			int num43;
			if (!P_6)
			{
				num = 1973251639;
				num43 = num;
			}
			else
			{
				num = 866890146;
				num43 = num;
			}
			continue;
			IL_0bdb:
			int num44;
			if (!P_4)
			{
				num = 2109677874;
				num44 = num;
			}
			else
			{
				num = 2132584520;
				num44 = num;
			}
			continue;
			IL_0ae3:
			int num45;
			if (P_4)
			{
				num = 638570115;
				num45 = num;
			}
			else
			{
				num = 1565367509;
				num45 = num;
			}
			continue;
			IL_06de:
			int num46;
			if (P_4)
			{
				num = 1131874071;
				num46 = num;
			}
			else
			{
				num = 1378720581;
				num46 = num;
			}
		}
		goto IL_000e;
		IL_0b45:
		arg8 = Color.FromArgb(255, 84, 54, 30);
		num = 251542346;
		goto IL_0013;
	}

	private static void _4d(Graphics P_0, int P_1, int P_2, int P_3, int P_4, int P_5)
	{
		Color color = Color.FromArgb(255, 250, 250, 246);
		Color color3 = default;
		Color color2 = default;
		int ef = default;
		while (true)
		{
			int num = 1460881087;
			while (true)
			{
				uint num2;
				switch ((num2 = (uint)(num ^ 0x418B61ED)) % 24)
				{
				case 17u:
					break;
				default:
					return;
				case 2u:
					_8c(P_0, P_3 - 1, P_4 - 1, 3, 1, P_5, color3);
					_8c(P_0, P_3, P_4 - 2, 1, 1, P_5, color2);
					_8c(P_0, P_3, P_4 - 3, 1, 1, P_5, Color.FromArgb(255, 110, 170, 220));
					num = 1250922974;
					continue;
				case 12u:
					goto IL_00e6;
				case 23u:
					ef = _Ef;
					num = ((int)num2 * -690562155) ^ -637192868;
					continue;
				case 9u:
					_8c(P_0, P_1 - 1, P_2 - 2, 3, 1, P_5, color2);
					_8c(P_0, P_3 - 2, P_4 - 1, 5, 2, P_5, Color.FromArgb(255, 232, 132, 40));
					_8c(P_0, P_3, P_4 - 3, 1, 1, P_5, Color.FromArgb(255, 84, 128, 60));
					_8c(P_0, P_3 - 2, P_4 - 1, 1, 1, P_5, Color.FromArgb(255, 60, 40, 24));
					_8c(P_0, P_3 + 1, P_4 - 1, 1, 1, P_5, Color.FromArgb(255, 60, 40, 24));
					num = (int)(num2 * 800063697) ^ -1788337771;
					continue;
				case 18u:
					switch (ef)
					{
					case 5:
						break;
					case 4:
						goto IL_00e6;
					default:
						goto IL_021c;
					case 1:
						goto IL_022f;
					case 6:
						goto IL_030e;
					case 3:
						goto IL_034b;
					case 7:
						goto IL_035f;
					case 2:
						goto IL_041a;
					}
					goto case 2u;
				case 14u:
					goto IL_022f;
				case 19u:
					_8c(P_0, P_3 + 1, P_4 - 3, 1, 3, P_5, Color.FromArgb(255, 226, 178, 190));
					_8c(P_0, P_3 - 1, P_4 - 2, 1, 1, P_5, color);
					num = (int)((num2 * 2069039874) ^ 0x59FE7683);
					continue;
				case 5u:
					return;
				case 10u:
					color3 = Color.FromArgb(255, 200, 48, 44);
					num = (int)((num2 * 730496653) ^ 0x43DDF118);
					continue;
				case 11u:
					return;
				case 8u:
					return;
				case 0u:
					goto IL_030e;
				case 6u:
					goto IL_034b;
				case 21u:
					goto IL_035f;
				case 3u:
					return;
				case 15u:
					return;
				case 1u:
					return;
				case 20u:
					goto IL_041a;
				case 13u:
					_8c(P_0, P_3 + 4, P_4 - 1, 1, 1, P_5, color2);
					num = (int)(num2 * 187598652) ^ -317449671;
					continue;
				case 4u:
					_ok(P_0, P_3, P_4, P_5);
					return;
				case 16u:
					_8c(P_0, P_3 + 1, P_4 - 2, 1, 1, P_5, color);
					num = (int)((num2 * 1799438661) ^ 0x2633B628);
					continue;
				case 7u:
					color2 = Color.FromArgb(255, 236, 190, 74);
					num = ((int)num2 * -119924937) ^ -1688587917;
					continue;
				case 22u:
					return;
					IL_041a:
					_8c(P_0, P_3 - 1, P_4 - 3, 1, 3, P_5, Color.FromArgb(255, 226, 178, 190));
					num = 1456116118;
					continue;
					IL_035f:
					_8c(P_0, P_3 + 2, P_4 - 3, 1, 2, P_5, Color.FromArgb(255, 150, 130, 110));
					_8c(P_0, P_3 + 1, P_4 - 6, 2, 3, P_5, Color.FromArgb(255, 232, 96, 120));
					_8c(P_0, P_3 + 1, P_4 - 6, 1, 1, P_5, Color.FromArgb(255, 255, 190, 200));
					num = 870682347;
					continue;
					IL_034b:
					_ok(P_0, P_1, P_2, P_5);
					num = 1658664937;
					continue;
					IL_030e:
					_8c(P_0, P_3 + 3, P_4 - 1, 1, 4, P_5, Color.FromArgb(255, 92, 74, 56));
					_8c(P_0, P_3 + 4, P_4 - 1, 2, 2, P_5, color3);
					num = 142715216;
					continue;
					IL_022f:
					_8c(P_0, P_1 - 1, P_2 + 5, 3, 1, P_5, color2);
					_8c(P_0, P_3 - 1, P_4 + 5, 3, 1, P_5, color2);
					num = 1344421906;
					continue;
					IL_021c:
					num = (int)((num2 * 2114530203) ^ 0x51F2E030);
					continue;
					IL_00e6:
					_8c(P_0, P_1 - 3, P_2 - 1, 7, 1, P_5, Color.FromArgb(255, 70, 48, 96));
					_8c(P_0, P_1 - 1, P_2 - 3, 3, 2, P_5, Color.FromArgb(255, 92, 62, 120));
					num = 1552208092;
					continue;
				}
				break;
			}
		}
	}

	private void _zB(Graphics P_0, int P_1, int P_2, int P_3, int P_4)
	{
		int num = P_2 - P_1;
		if (num < 80)
		{
			goto IL_0009;
		}
		goto IL_0045;
		IL_0009:
		int num2 = -331116483;
		goto IL_000e;
		IL_000e:
		uint num3;
		switch ((num3 = (uint)(num2 ^ -757637738)) % 5)
		{
		case 0u:
			break;
		case 1u:
			return;
		case 2u:
			goto IL_0045;
		case 3u:
			return;
		default:
			goto IL_0081;
		}
		goto IL_0009;
		IL_0045:
		switch (_Ef)
		{
		case 3:
			goto IL_0081;
		case 4:
		{
			SolidBrush solidBrush2 = new SolidBrush(Color.FromArgb(235, 64, 46, 84));
			try
			{
				int num10 = 0;
				int num12 = default;
				int num13 = default;
				while (true)
				{
					int num11 = -1364430689;
					while (true)
					{
						switch ((num3 = (uint)(num11 ^ -757637738)) % 8)
						{
						case 6u:
							break;
						default:
							return;
						case 3u:
							P_0.FillRectangle(solidBrush2, num12 - 2, num13 - 2, 2, 2);
							num11 = (int)((num3 * 248976805) ^ 0x186C2B36);
							continue;
						case 2u:
						{
							int num14;
							if (num10 >= 2)
							{
								num11 = -439590685;
								num14 = num11;
							}
							else
							{
								num11 = -216558474;
								num14 = num11;
							}
							continue;
						}
						case 0u:
							num12 = P_1 + 30 + (num10 * 211 + _Ng * 4) % (num - 60);
							num13 = P_3 - 34 + num10 % 2 * 5;
							num11 = -1291936502;
							continue;
						case 1u:
							num11 = ((int)num3 * -139445232) ^ -902677564;
							continue;
						case 4u:
							P_0.FillRectangle(solidBrush2, num12, num13, 4, 2);
							num11 = ((int)num3 * -1223488681) ^ -1413185639;
							continue;
						case 7u:
							P_0.FillRectangle(solidBrush2, num12 + 4, num13 - 2, 2, 2);
							num10++;
							num11 = ((int)num3 * -1638417300) ^ -2110594464;
							continue;
						case 5u:
							return;
						}
						break;
					}
				}
			}
			finally
			{
				if (solidBrush2 != null)
				{
					while (true)
					{
						IL_028a:
						int num15 = -1125138879;
						while (true)
						{
							switch ((num3 = (uint)(num15 ^ -757637738)) % 3)
							{
							case 0u:
								break;
							default:
								goto end_IL_028f;
							case 2u:
								goto IL_02ad;
							case 1u:
								goto end_IL_028f;
							}
							goto IL_028a;
							IL_02ad:
							((IDisposable)solidBrush2).Dispose();
							num15 = ((int)num3 * -1671281525) ^ -1049261704;
							continue;
							end_IL_028f:
							break;
						}
						break;
					}
				}
			}
		}
		case 5:
		{
			Color[] array = new Color[4];
			Color[] array2 = default;
			int num6 = default;
			int num7 = default;
			while (true)
			{
				int num4 = -2012997330;
				while (true)
				{
					int num9;
					switch ((num3 = (uint)(num4 ^ -757637738)) % 6)
					{
					case 0u:
						break;
					case 4u:
					{
						ref Color reference4 = ref array[0];
						reference4 = Color.FromArgb(255, 226, 96, 92);
						num4 = ((int)num3 * -267669561) ^ -1943275966;
						continue;
					}
					case 2u:
					{
						ref Color reference = ref array[1];
						reference = Color.FromArgb(255, 240, 196, 90);
						ref Color reference2 = ref array[2];
						reference2 = Color.FromArgb(255, 110, 170, 210);
						ref Color reference3 = ref array[3];
						reference3 = Color.FromArgb(255, 150, 190, 140);
						array2 = array;
						num6 = 0;
						num4 = (int)(num3 * 223817088) ^ -1389548909;
						continue;
					}
					case 3u:
						num7 = P_1 + (num6 * 71 + _Ng * 3) % num;
						num4 = -1306026761;
						continue;
					default:
					{
						int num5 = P_3 - 8 - (num6 * 29 + _Ng) % 22;
						SolidBrush solidBrush = new SolidBrush(array2[num6 % array2.Length]);
						try
						{
							P_0.FillRectangle(solidBrush, num7, num5, 2, 2);
						}
						finally
						{
							if (solidBrush != null)
							{
								while (true)
								{
									IL_042c:
									int num8 = -1987441894;
									while (true)
									{
										switch ((num3 = (uint)(num8 ^ -757637738)) % 3)
										{
										case 0u:
											break;
										default:
											goto end_IL_0431;
										case 2u:
											goto IL_044f;
										case 1u:
											goto end_IL_0431;
										}
										goto IL_042c;
										IL_044f:
										((IDisposable)solidBrush).Dispose();
										num8 = ((int)num3 * -1563900725) ^ -806296791;
										continue;
										end_IL_0431:
										break;
									}
									break;
								}
							}
						}
						num6++;
						goto IL_046d;
					}
					case 1u:
						goto IL_0494;
						IL_046d:
						num9 = -789655233;
						goto IL_0472;
						IL_0472:
						switch ((num3 = (uint)(num9 ^ -757637738)) % 4)
						{
						case 0u:
							break;
						case 1u:
							goto IL_0494;
						case 2u:
							return;
						default:
							goto end_IL_02cd;
						}
						goto IL_046d;
						IL_0494:
						if (num6 < 6)
						{
							goto case 3u;
						}
						num9 = -916789720;
						goto IL_0472;
					}
					break;
				}
				continue;
				end_IL_02cd:
				break;
			}
			goto case 1;
		}
		case 1:
		{
			SolidBrush solidBrush3 = new SolidBrush(Color.FromArgb(220, 232, 186, 84));
			try
			{
				int num16 = 0;
				int num18 = default;
				int num19 = default;
				while (true)
				{
					int num17 = -384042490;
					while (true)
					{
						switch ((num3 = (uint)(num17 ^ -757637738)) % 6)
						{
						case 3u:
							break;
						default:
							return;
						case 4u:
							num17 = ((int)num3 * -1987105431) ^ -1675257641;
							continue;
						case 0u:
							num18 = P_1 + (num16 * 97 + _Ng * 3) % num;
							num19 = P_3 - 8 - (num16 * 23 + _Ng) % 24;
							num17 = -1637567393;
							continue;
						case 1u:
						{
							int num20;
							if (num16 >= 7)
							{
								num17 = -268549190;
								num20 = num17;
							}
							else
							{
								num17 = -2055484370;
								num20 = num17;
							}
							continue;
						}
						case 5u:
							P_0.FillRectangle(solidBrush3, num18, num19, 2, 2);
							num16++;
							num17 = (int)((num3 * 592971483) ^ 0x188B2634);
							continue;
						case 2u:
							return;
						}
						break;
					}
				}
			}
			finally
			{
				if (solidBrush3 != null)
				{
					while (true)
					{
						IL_058d:
						int num21 = -283008781;
						while (true)
						{
							switch ((num3 = (uint)(num21 ^ -757637738)) % 3)
							{
							case 0u:
								break;
							default:
								goto end_IL_0592;
							case 1u:
								goto IL_05b0;
							case 2u:
								goto end_IL_0592;
							}
							goto IL_058d;
							IL_05b0:
							((IDisposable)solidBrush3).Dispose();
							num21 = (int)((num3 * 415448862) ^ 0x1A50BFAB);
							continue;
							end_IL_0592:
							break;
						}
						break;
					}
				}
			}
		}
		case 2:
			return;
		}
		num2 = -351479779;
		goto IL_000e;
		IL_0081:
		SolidBrush solidBrush4 = new SolidBrush(Color.FromArgb(235, 196, 214, 228));
		try
		{
			int num22 = 0;
			while (true)
			{
				int num23;
				int num24;
				if (num22 >= 9)
				{
					num23 = -1403957792;
					num24 = num23;
				}
				else
				{
					num23 = -844770855;
					num24 = num23;
				}
				while (true)
				{
					switch ((num3 = (uint)(num23 ^ -757637738)) % 4)
					{
					case 0u:
						num23 = -844770855;
						continue;
					default:
						return;
					case 3u:
					{
						int num25 = P_1 + (num22 * 83 + _Ng * 2) % num;
						int num26 = P_3 - 6 - (num22 * 37 + _Ng) % 28;
						P_0.FillRectangle(solidBrush4, num25, num26, 2, 2);
						num22++;
						num23 = -779050825;
						continue;
					}
					case 1u:
						break;
					case 2u:
						return;
					}
					break;
				}
			}
		}
		finally
		{
			if (solidBrush4 != null)
			{
				while (true)
				{
					IL_0127:
					int num27 = -1923325027;
					while (true)
					{
						switch ((num3 = (uint)(num27 ^ -757637738)) % 3)
						{
						case 0u:
							break;
						default:
							goto end_IL_012c;
						case 1u:
							goto IL_014a;
						case 2u:
							goto end_IL_012c;
						}
						goto IL_0127;
						IL_014a:
						((IDisposable)solidBrush4).Dispose();
						num27 = ((int)num3 * -647100739) ^ 0x61AFA75B;
						continue;
						end_IL_012c:
						break;
					}
					break;
				}
			}
		}
	}

	private static void _ok(Graphics P_0, int P_1, int P_2, int P_3)
	{
		Color color = Color.FromArgb(255, 250, 250, 246);
		Color color2 = default;
		while (true)
		{
			int num = -1207422193;
			while (true)
			{
				uint num2;
				switch ((num2 = (uint)(num ^ -1877098625)) % 5)
				{
				case 0u:
					break;
				case 3u:
					color2 = Color.FromArgb(255, 196, 40, 44);
					num = (int)(num2 * 1446051634) ^ -882608887;
					continue;
				case 4u:
					_8c(P_0, P_1 - 2, P_2 - 1, 5, 1, P_3, color);
					num = (int)((num2 * 1432305029) ^ 0x3D6FE65F);
					continue;
				case 1u:
					_8c(P_0, P_1 - 1, P_2 - 2, 3, 1, P_3, color2);
					_8c(P_0, P_1, P_2 - 3, 1, 1, P_3, color2);
					num = ((int)num2 * -1469047819) ^ 0x3EFF79DB;
					continue;
				default:
					_8c(P_0, P_1, P_2 - 4, 1, 1, P_3, color);
					return;
				}
				break;
			}
		}
	}

	private static void _cM(Graphics P_0, int P_1, int P_2, int P_3, int P_4)
	{
		Color color = Color.FromArgb(255, 232, 70, 96);
		Color color2 = default;
		int num3 = default;
		int num4 = default;
		while (true)
		{
			int num = -532657662;
			while (true)
			{
				uint num2;
				switch ((num2 = (uint)(num ^ -1185586955)) % 6)
				{
				case 5u:
					break;
				case 3u:
					color2 = Color.FromArgb(255, 255, 158, 170);
					num3 = P_1 - 3;
					num4 = P_2 - 2 + P_4;
					num = (int)((num2 * 997446437) ^ 0x294C1DCE);
					continue;
				case 2u:
					_8c(P_0, num3 + 4, num4, 2, 1, P_3, color);
					_8c(P_0, num3, num4 + 1, 6, 1, P_3, color);
					num = ((int)num2 * -185287392) ^ -2090990556;
					continue;
				case 1u:
					_8c(P_0, num3 + 1, num4 + 1, 1, 1, P_3, color2);
					_8c(P_0, num3, num4 + 2, 6, 1, P_3, color);
					_8c(P_0, num3 + 1, num4 + 3, 4, 1, P_3, color);
					num = ((int)num2 * -1993874999) ^ -660662238;
					continue;
				case 4u:
					_8c(P_0, num3 + 1, num4, 2, 1, P_3, color);
					num = ((int)num2 * -434011763) ^ -525498167;
					continue;
				default:
					_8c(P_0, num3 + 2, num4 + 4, 2, 1, P_3, color);
					return;
				}
				break;
			}
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static Image _1K()
	{
		if (_IK)
		{
			while (true)
			{
				uint num;
				switch ((num = 1911885008u) % 3)
				{
				case 0u:
					continue;
				case 2u:
					return _ig;
				}
				break;
			}
		}
		_IK = true;
		try
		{
			Stream manifestResourceStream = typeof(_hm).Assembly.GetManifestResourceStream(_003CModule_003E._206C_206E_206A_206E_206C_202C_206F_206D_202B_202A_200C_206C_200B_206C_202E_200E_202E_202B_206C_206F_200B_200D_202D_200D_206F_200B_200D_206C_206D_206E_202B_206C_206A_200F_202A_200E_206D_206E_202D_200F_202E<string>(1622191673));
			try
			{
				if (manifestResourceStream != null)
				{
					byte[] array = default;
					int num3 = default;
					int num4 = default;
					while (true)
					{
						IL_006d:
						int num2 = -592829178;
						while (true)
						{
							uint num;
							switch ((num = (uint)(num2 ^ -7847166)) % 9)
							{
							case 4u:
								break;
							default:
								goto end_IL_0072;
							case 1u:
								array = new byte[manifestResourceStream.Length];
								num3 = 0;
								num2 = ((int)num * -1097134068) ^ 0x590D2021;
								continue;
							case 0u:
								_ig = Image.FromStream(new MemoryStream(array, 0, num3));
								num2 = -834973418;
								continue;
							case 7u:
							{
								int num6;
								int num7;
								if (num4 <= 0)
								{
									num6 = -512084311;
									num7 = num6;
								}
								else
								{
									num6 = -1393101338;
									num7 = num6;
								}
								num2 = num6 ^ (int)(num * 759227290);
								continue;
							}
							case 5u:
								num4 = manifestResourceStream.Read(array, num3, array.Length - num3);
								num2 = -1921361944;
								continue;
							case 6u:
							{
								int num5;
								if (num3 >= array.Length)
								{
									num2 = -875158419;
									num5 = num2;
								}
								else
								{
									num2 = -1580772891;
									num5 = num2;
								}
								continue;
							}
							case 2u:
								num3 += num4;
								num2 = ((int)num * -1511616260) ^ -1462762155;
								continue;
							case 3u:
								num2 = ((int)num * -638472515) ^ -376472110;
								continue;
							case 8u:
								goto end_IL_0072;
							}
							goto IL_006d;
							continue;
							end_IL_0072:
							break;
						}
						break;
					}
				}
			}
			finally
			{
				if (manifestResourceStream != null)
				{
					while (true)
					{
						IL_0166:
						int num8 = -813566179;
						while (true)
						{
							uint num;
							switch ((num = (uint)(num8 ^ -7847166)) % 3)
							{
							case 2u:
								break;
							default:
								goto end_IL_016b;
							case 1u:
								goto IL_0189;
							case 0u:
								goto end_IL_016b;
							}
							goto IL_0166;
							IL_0189:
							((IDisposable)manifestResourceStream).Dispose();
							num8 = (int)((num * 1490114132) ^ 0x77872D6B);
							continue;
							end_IL_016b:
							break;
						}
						break;
					}
				}
			}
		}
		catch
		{
			_ig = null;
		}
		return _ig;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	protected void _5B(PaintEventArgs P_0)
	{
		Graphics graphics = P_0.Graphics;
		int num3 = default;
		Size clientSize = default;
		string[] array = default;
		int num4 = default;
		int num9 = default;
		double num121 = default;
		float num126 = default;
		float num128 = default;
		float num127 = default;
		float num120 = default;
		Rectangle rectangle3 = default;
		int num26 = default;
		Rectangle rectangle4 = default;
		double totalMilliseconds = default;
		double num119 = default;
		int num117 = default;
		string s = default;
		float num47 = default;
		float num40 = default;
		float num41 = default;
		SizeF sizeF = default;
		float num42 = default;
		RectangleF layoutRectangle = default;
		float num46 = default;
		int num113 = default;
		int num114 = default;
		int num59 = default;
		int num112 = default;
		int num58 = default;
		float num57 = default;
		int red = default;
		string text = default;
		float num64 = default;
		int num77 = default;
		int num98 = default;
		int num79 = default;
		bool flag = default;
		int num97 = default;
		int num73 = default;
		int num75 = default;
		float num81 = default;
		float num105 = default;
		float num84 = default;
		float num86 = default;
		int num88 = default;
		int num90 = default;
		int num91 = default;
		float num94 = default;
		int num104 = default;
		int num101 = default;
		while (true)
		{
			int num = -834224887;
			while (true)
			{
				uint num2;
				switch ((num2 = (uint)(num ^ -401627471)) % 9)
				{
				case 2u:
					break;
				case 4u:
					graphics.SmoothingMode = SmoothingMode.AntiAlias;
					graphics.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;
					num = ((int)num2 * -550593719) ^ -1989707629;
					continue;
				case 7u:
					num3 = clientSize.Width;
					num = (int)(num2 * 873068987) ^ -109545267;
					continue;
				case 3u:
					array = _fd[_kg()];
					num = ((int)num2 * -1533854882) ^ -861983682;
					continue;
				case 5u:
					num4 = clientSize.Height;
					num = ((int)num2 * -1485871835) ^ -1933747606;
					continue;
				case 0u:
					graphics.InterpolationMode = InterpolationMode.HighQualityBicubic;
					num = (int)((num2 * 968094307) ^ 0x70E712DB);
					continue;
				case 6u:
					clientSize = ClientSize;
					num = ((int)num2 * -789521042) ^ -890383290;
					continue;
				case 1u:
					graphics.PixelOffsetMode = PixelOffsetMode.HighQuality;
					clientSize = ClientSize;
					num = (int)(num2 * 2049628024) ^ -1552617478;
					continue;
				default:
				{
					Image image = _1K();
					SolidBrush solidBrush = new SolidBrush(_LA._wF);
					try
					{
						graphics.FillRectangle(solidBrush, 0, 0, num3, num4);
					}
					finally
					{
						if (solidBrush != null)
						{
							while (true)
							{
								IL_0132:
								int num5 = -1028368210;
								while (true)
								{
									switch ((num2 = (uint)(num5 ^ -401627471)) % 3)
									{
									case 0u:
										break;
									default:
										goto end_IL_0137;
									case 1u:
										goto IL_0155;
									case 2u:
										goto end_IL_0137;
									}
									goto IL_0132;
									IL_0155:
									((IDisposable)solidBrush).Dispose();
									num5 = ((int)num2 * -1311365040) ^ 0x265A8E5A;
									continue;
									end_IL_0137:
									break;
								}
								break;
							}
						}
					}
					double num6 = (DateTime.Now - _kK).TotalMilliseconds % 3200.0 / 3200.0;
					double num7 = Math.PI * 2.0 * num6;
					while (true)
					{
						int num8 = -1525154536;
						while (true)
						{
							switch ((num2 = (uint)(num8 ^ -401627471)) % 14)
							{
							case 13u:
								break;
							case 9u:
								num9 = 0;
								num8 = (int)((num2 * 1324810082) ^ 0x7F92485);
								continue;
							case 5u:
								num121 = 1.0 + 0.055 * (0.5 - 0.5 * Math.Cos(num7));
								num8 = (int)(num2 * 1199967542) ^ -1602809381;
								continue;
							case 7u:
							{
								int num124;
								int num125;
								if (image != null)
								{
									num124 = 481759845;
									num125 = num124;
								}
								else
								{
									num124 = 205453643;
									num125 = num124;
								}
								num8 = num124 ^ ((int)num2 * -469161051);
								continue;
							}
							case 0u:
								num9 = 40;
								num8 = ((int)num2 * -1544246480) ^ -1708200983;
								continue;
							case 4u:
								graphics.DrawImage(image, num126, num128, num127, num120);
								num8 = ((int)num2 * -1612995556) ^ -1529117426;
								continue;
							case 3u:
								num128 = (float)((double)((float)num4 - num120) / 2.0 - 10.0 + 4.0 * Math.Cos(num7));
								num8 = ((int)num2 * -132138476) ^ 0x54B0B2B3;
								continue;
							case 12u:
								num126 = (float)((double)((float)num3 - num127) / 2.0 + 6.0 * Math.Sin(num7));
								num8 = ((int)num2 * -1690103957) ^ -846338440;
								continue;
							case 2u:
							{
								int num122;
								int num123;
								if (num9 < 0)
								{
									num122 = -161894462;
									num123 = num122;
								}
								else
								{
									num122 = -1522985019;
									num123 = num122;
								}
								num8 = num122 ^ ((int)num2 * -650706947);
								continue;
							}
							case 1u:
								num120 = (float)((double)num4 * num121);
								num8 = (int)((num2 * 2038312959) ^ 0x44570FFC);
								continue;
							case 6u:
							{
								int num129;
								if (num9 > 40)
								{
									num8 = -2017122821;
									num129 = num8;
								}
								else
								{
									num8 = -434249719;
									num129 = num8;
								}
								continue;
							}
							case 11u:
								num9 = 9 + (int)(7.0 * Math.Sin(num7));
								num8 = -135823077;
								continue;
							case 8u:
								num127 = (float)((double)num3 * num121);
								num8 = ((int)num2 * -1367633264) ^ -1912052754;
								continue;
							default:
							{
								SolidBrush solidBrush2 = new SolidBrush(Color.FromArgb(num9, 255, 238, 206));
								try
								{
									graphics.FillRectangle(solidBrush2, 0, 0, num3, num4);
								}
								finally
								{
									if (solidBrush2 != null)
									{
										while (true)
										{
											IL_03eb:
											int num10 = -1213887548;
											while (true)
											{
												switch ((num2 = (uint)(num10 ^ -401627471)) % 3)
												{
												case 0u:
													break;
												default:
													goto end_IL_03f0;
												case 1u:
													goto IL_040e;
												case 2u:
													goto end_IL_03f0;
												}
												goto IL_03eb;
												IL_040e:
												((IDisposable)solidBrush2).Dispose();
												num10 = (int)((num2 * 403029886) ^ 0x52BF6B96);
												continue;
												end_IL_03f0:
												break;
											}
											break;
										}
									}
								}
								Rectangle rect = new Rectangle(0, 240, num3, 100);
								LinearGradientBrush linearGradientBrush = new LinearGradientBrush(rect, Color.FromArgb(0, 255, 253, 247), _LA._jI, LinearGradientMode.Vertical);
								try
								{
									graphics.FillRectangle(linearGradientBrush, rect);
								}
								finally
								{
									if (linearGradientBrush != null)
									{
										while (true)
										{
											IL_046a:
											int num11 = -1758143733;
											while (true)
											{
												switch ((num2 = (uint)(num11 ^ -401627471)) % 3)
												{
												case 0u:
													break;
												default:
													goto end_IL_046f;
												case 2u:
													goto IL_048d;
												case 1u:
													goto end_IL_046f;
												}
												goto IL_046a;
												IL_048d:
												((IDisposable)linearGradientBrush).Dispose();
												num11 = ((int)num2 * -1774473632) ^ -559872681;
												continue;
												end_IL_046f:
												break;
											}
											break;
										}
									}
								}
								Rectangle rect2 = new Rectangle(0, 0, num3, 132);
								LinearGradientBrush linearGradientBrush2 = new LinearGradientBrush(rect2, Color.FromArgb(96, 28, 20, 12), Color.FromArgb(0, 28, 20, 12), LinearGradientMode.Vertical);
								try
								{
									graphics.FillRectangle(linearGradientBrush2, rect2);
								}
								finally
								{
									if (linearGradientBrush2 != null)
									{
										while (true)
										{
											IL_04e7:
											int num12 = -553617209;
											while (true)
											{
												switch ((num2 = (uint)(num12 ^ -401627471)) % 3)
												{
												case 0u:
													break;
												default:
													goto end_IL_04ec;
												case 2u:
													goto IL_050a;
												case 1u:
													goto end_IL_04ec;
												}
												goto IL_04e7;
												IL_050a:
												((IDisposable)linearGradientBrush2).Dispose();
												num12 = ((int)num2 * -241706380) ^ 0x4C3F1D30;
												continue;
												end_IL_04ec:
												break;
											}
											break;
										}
									}
								}
								Font font = new Font(_003CModule_003E._200F_206E_206D_206D_202D_200B_200F_200E_202C_200E_206D_202E_200D_202E_202B_206A_200C_200F_200E_202C_202D_206A_200B_200E_202E_206F_206C_200B_200C_206C_206D_202A_202C_200C_206F_202A_206D_206B_206F_202E<string>(-226888411), 18f, FontStyle.Bold);
								try
								{
									Font font2 = new Font(_003CModule_003E._202D_200C_206E_202C_200D_200E_206F_200B_202A_206B_202E_206B_206A_200F_206E_206F_202E_200D_206C_206B_200F_200E_206A_202B_200B_206A_206F_206B_200F_206C_200D_206B_202C_200B_206C_206C_202D_202E_200C_200C_202E<string>(-1309552890), 10.5f);
									try
									{
										SolidBrush solidBrush3 = new SolidBrush(Color.FromArgb(72, 30, 18, 8));
										try
										{
											SolidBrush solidBrush4 = new SolidBrush(Color.FromArgb(255, 255, 255, 255));
											try
											{
												SolidBrush solidBrush5 = new SolidBrush(Color.FromArgb(232, 255, 255, 255));
												try
												{
													graphics.DrawString(_003CModule_003E._200F_202C_206C_200E_202D_206F_200E_206C_202C_202B_206A_206D_200E_200E_202B_202B_200D_206E_206B_206D_202E_200B_202E_200B_200E_202C_206D_206F_206A_200E_206A_202C_202C_206C_206C_202A_202B_202D_200B_206E_202E<string>(-1739198411), font, solidBrush3, new RectangleF(28f, 21f, num3 - 56, 40f));
													while (true)
													{
														IL_05d5:
														int num13 = -1112742941;
														while (true)
														{
															switch ((num2 = (uint)(num13 ^ -401627471)) % 4)
															{
															case 3u:
																break;
															default:
																goto end_IL_05da;
															case 2u:
																graphics.DrawString(_003CModule_003E._200F_202C_206C_200E_202D_206F_200E_206C_202C_202B_206A_206D_200E_200E_202B_202B_200D_206E_206B_206D_202E_200B_202E_200B_200E_202C_206D_206F_206A_200E_206A_202C_202C_206C_206C_202A_202B_202D_200B_206E_202E<string>(-1739198411), font, solidBrush4, new RectangleF(28f, 20f, num3 - 56, 40f));
																num13 = -2146164988;
																continue;
															case 1u:
																graphics.DrawString(_003CModule_003E._200F_202C_206C_200E_202D_206F_200E_206C_202C_202B_206A_206D_200E_200E_202B_202B_200D_206E_206B_206D_202E_200B_202E_200B_200E_202C_206D_206F_206A_200E_206A_202C_202C_206C_206C_202A_202B_202D_200B_206E_202E<string>(137514385), font2, solidBrush3, new RectangleF(28f, 51f, num3 - 56, 22f));
																graphics.DrawString(_003CModule_003E._200F_202C_206C_200E_202D_206F_200E_206C_202C_202B_206A_206D_200E_200E_202B_202B_200D_206E_206B_206D_202E_200B_202E_200B_200E_202C_206D_206F_206A_200E_206A_202C_202C_206C_206C_202A_202B_202D_200B_206E_202E<string>(137514385), font2, solidBrush5, new RectangleF(28f, 50f, num3 - 56, 22f));
																num13 = -780294443;
																continue;
															case 0u:
																goto end_IL_05da;
															}
															goto IL_05d5;
															continue;
															end_IL_05da:
															break;
														}
														break;
													}
												}
												finally
												{
													if (solidBrush5 != null)
													{
														while (true)
														{
															IL_06a3:
															int num14 = -678237499;
															while (true)
															{
																switch ((num2 = (uint)(num14 ^ -401627471)) % 3)
																{
																case 0u:
																	break;
																default:
																	goto end_IL_06a8;
																case 1u:
																	goto IL_06c6;
																case 2u:
																	goto end_IL_06a8;
																}
																goto IL_06a3;
																IL_06c6:
																((IDisposable)solidBrush5).Dispose();
																num14 = (int)(num2 * 1952924612) ^ -2099462644;
																continue;
																end_IL_06a8:
																break;
															}
															break;
														}
													}
												}
											}
											finally
											{
												if (solidBrush4 != null)
												{
													while (true)
													{
														IL_06e4:
														int num15 = -1066976867;
														while (true)
														{
															switch ((num2 = (uint)(num15 ^ -401627471)) % 3)
															{
															case 0u:
																break;
															default:
																goto end_IL_06e9;
															case 2u:
																goto IL_0707;
															case 1u:
																goto end_IL_06e9;
															}
															goto IL_06e4;
															IL_0707:
															((IDisposable)solidBrush4).Dispose();
															num15 = (int)((num2 * 1565671283) ^ 0x128236A3);
															continue;
															end_IL_06e9:
															break;
														}
														break;
													}
												}
											}
										}
										finally
										{
											if (solidBrush3 != null)
											{
												while (true)
												{
													IL_0725:
													int num16 = -1046959081;
													while (true)
													{
														switch ((num2 = (uint)(num16 ^ -401627471)) % 3)
														{
														case 0u:
															break;
														default:
															goto end_IL_072a;
														case 2u:
															goto IL_0748;
														case 1u:
															goto end_IL_072a;
														}
														goto IL_0725;
														IL_0748:
														((IDisposable)solidBrush3).Dispose();
														num16 = ((int)num2 * -760121636) ^ 0xE143E72;
														continue;
														end_IL_072a:
														break;
													}
													break;
												}
											}
										}
									}
									finally
									{
										if (font2 != null)
										{
											while (true)
											{
												IL_0766:
												int num17 = -306436047;
												while (true)
												{
													switch ((num2 = (uint)(num17 ^ -401627471)) % 3)
													{
													case 0u:
														break;
													default:
														goto end_IL_076b;
													case 1u:
														goto IL_0789;
													case 2u:
														goto end_IL_076b;
													}
													goto IL_0766;
													IL_0789:
													((IDisposable)font2).Dispose();
													num17 = (int)((num2 * 129949841) ^ 0x24C12B34);
													continue;
													end_IL_076b:
													break;
												}
												break;
											}
										}
									}
								}
								finally
								{
									if (font != null)
									{
										while (true)
										{
											IL_07a7:
											int num18 = -1374121014;
											while (true)
											{
												switch ((num2 = (uint)(num18 ^ -401627471)) % 3)
												{
												case 0u:
													break;
												default:
													goto end_IL_07ac;
												case 2u:
													goto IL_07ca;
												case 1u:
													goto end_IL_07ac;
												}
												goto IL_07a7;
												IL_07ca:
												((IDisposable)font).Dispose();
												num18 = (int)(num2 * 675800179) ^ -186403563;
												continue;
												end_IL_07ac:
												break;
											}
											break;
										}
									}
								}
								Rectangle rectangle = new Rectangle(num3 - 28 - 150, 32, 150, 25);
								SolidBrush solidBrush6 = new SolidBrush(Color.FromArgb(96, 18, 12, 6));
								try
								{
									_8E(graphics, solidBrush6, rectangle, 12);
								}
								finally
								{
									if (solidBrush6 != null)
									{
										while (true)
										{
											IL_0821:
											int num19 = -1466951811;
											while (true)
											{
												switch ((num2 = (uint)(num19 ^ -401627471)) % 3)
												{
												case 2u:
													break;
												default:
													goto end_IL_0826;
												case 1u:
													goto IL_0844;
												case 0u:
													goto end_IL_0826;
												}
												goto IL_0821;
												IL_0844:
												((IDisposable)solidBrush6).Dispose();
												num19 = (int)(num2 * 964200586) ^ -1389203594;
												continue;
												end_IL_0826:
												break;
											}
											break;
										}
									}
								}
								_pG(graphics, Color.FromArgb(58, 255, 255, 255), rectangle, 12, 1f);
								Font font3 = new Font(_003CModule_003E._206C_206E_206A_206E_206C_202C_206F_206D_202B_202A_200C_206C_200B_206C_202E_200E_202E_202B_206C_206F_200B_200D_202D_200D_206F_200B_200D_206C_206D_206E_202B_206C_206A_200F_202A_200E_206D_206E_202D_200F_202E<string>(-2001397862), 8.4f);
								try
								{
									SolidBrush solidBrush7 = new SolidBrush(Color.FromArgb(250, 255, 255, 255));
									try
									{
										StringFormat stringFormat = new StringFormat();
										try
										{
											stringFormat.Alignment = StringAlignment.Center;
											while (true)
											{
												IL_08c8:
												int num20 = -1236363749;
												while (true)
												{
													switch ((num2 = (uint)(num20 ^ -401627471)) % 3)
													{
													case 0u:
														break;
													default:
														goto end_IL_08cd;
													case 2u:
														goto IL_08eb;
													case 1u:
														goto end_IL_08cd;
													}
													goto IL_08c8;
													IL_08eb:
													stringFormat.LineAlignment = StringAlignment.Center;
													graphics.DrawString(_003CModule_003E._200F_202C_206C_200E_202D_206F_200E_206C_202C_202B_206A_206D_200E_200E_202B_202B_200D_206E_206B_206D_202E_200B_202E_200B_200E_202C_206D_206F_206A_200E_206A_202C_202C_206C_206C_202A_202B_202D_200B_206E_202E<string>(-404027319), font3, solidBrush7, rectangle, stringFormat);
													num20 = -1546062600;
													continue;
													end_IL_08cd:
													break;
												}
												break;
											}
										}
										finally
										{
											if (stringFormat != null)
											{
												while (true)
												{
													IL_091f:
													int num21 = -2090542662;
													while (true)
													{
														switch ((num2 = (uint)(num21 ^ -401627471)) % 3)
														{
														case 0u:
															break;
														default:
															goto end_IL_0924;
														case 1u:
															goto IL_0942;
														case 2u:
															goto end_IL_0924;
														}
														goto IL_091f;
														IL_0942:
														((IDisposable)stringFormat).Dispose();
														num21 = ((int)num2 * -1049518634) ^ -238552239;
														continue;
														end_IL_0924:
														break;
													}
													break;
												}
											}
										}
									}
									finally
									{
										if (solidBrush7 != null)
										{
											while (true)
											{
												IL_0960:
												int num22 = -550813600;
												while (true)
												{
													switch ((num2 = (uint)(num22 ^ -401627471)) % 3)
													{
													case 0u:
														break;
													default:
														goto end_IL_0965;
													case 2u:
														goto IL_0983;
													case 1u:
														goto end_IL_0965;
													}
													goto IL_0960;
													IL_0983:
													((IDisposable)solidBrush7).Dispose();
													num22 = (int)((num2 * 1120009275) ^ 0x26EE1D09);
													continue;
													end_IL_0965:
													break;
												}
												break;
											}
										}
									}
								}
								finally
								{
									if (font3 != null)
									{
										while (true)
										{
											IL_09a1:
											int num23 = -1633356781;
											while (true)
											{
												switch ((num2 = (uint)(num23 ^ -401627471)) % 3)
												{
												case 0u:
													break;
												default:
													goto end_IL_09a6;
												case 2u:
													goto IL_09c4;
												case 1u:
													goto end_IL_09a6;
												}
												goto IL_09a1;
												IL_09c4:
												((IDisposable)font3).Dispose();
												num23 = ((int)num2 * -316119964) ^ -1010371395;
												continue;
												end_IL_09a6:
												break;
											}
											break;
										}
									}
								}
								SolidBrush solidBrush8 = new SolidBrush(_LA._jI);
								try
								{
									graphics.FillRectangle(solidBrush8, 0, 340, num3, num4 - 340);
								}
								finally
								{
									if (solidBrush8 != null)
									{
										while (true)
										{
											IL_0a04:
											int num24 = -2033242471;
											while (true)
											{
												switch ((num2 = (uint)(num24 ^ -401627471)) % 3)
												{
												case 0u:
													break;
												default:
													goto end_IL_0a09;
												case 1u:
													goto IL_0a27;
												case 2u:
													goto end_IL_0a09;
												}
												goto IL_0a04;
												IL_0a27:
												((IDisposable)solidBrush8).Dispose();
												num24 = (int)(num2 * 1705696849) ^ -562193709;
												continue;
												end_IL_0a09:
												break;
											}
											break;
										}
									}
								}
								Rectangle rectangle2 = new Rectangle(28, 300, num3 - 56, 114);
								while (true)
								{
									int num25 = -2057697022;
									while (true)
									{
										int num28;
										switch ((num2 = (uint)(num25 ^ -401627471)) % 6)
										{
										case 0u:
											break;
										case 3u:
											rectangle3 = rectangle2;
											num25 = -1978971816;
											continue;
										case 5u:
											num26 = 3;
											num25 = ((int)num2 * -321400118) ^ -1274731271;
											continue;
										case 1u:
											rectangle3.Y += num26 * 2 + 1;
											num25 = ((int)num2 * -1117959142) ^ 0x1F0D399D;
											continue;
										default:
										{
											rectangle3.Inflate(1, 1);
											SolidBrush solidBrush9 = new SolidBrush(Color.FromArgb(10 + num26 * 4, 60, 48, 34));
											try
											{
												_8E(graphics, solidBrush9, rectangle3, 17);
											}
											finally
											{
												if (solidBrush9 != null)
												{
													while (true)
													{
														IL_0b10:
														int num27 = -2077392373;
														while (true)
														{
															switch ((num2 = (uint)(num27 ^ -401627471)) % 3)
															{
															case 0u:
																break;
															default:
																goto end_IL_0b15;
															case 1u:
																goto IL_0b33;
															case 2u:
																goto end_IL_0b15;
															}
															goto IL_0b10;
															IL_0b33:
															((IDisposable)solidBrush9).Dispose();
															num27 = (int)((num2 * 1847076185) ^ 0x5A0F95C5);
															continue;
															end_IL_0b15:
															break;
														}
														break;
													}
												}
											}
											num26--;
											goto IL_0b51;
										}
										case 4u:
											goto IL_0b78;
											IL_0b51:
											num28 = -285021237;
											goto IL_0b56;
											IL_0b56:
											while (true)
											{
												switch ((num2 = (uint)(num28 ^ -401627471)) % 4)
												{
												case 0u:
													break;
												case 2u:
													goto IL_0b78;
												case 1u:
													rectangle4 = rectangle2;
													num28 = (int)(num2 * 668241777) ^ -617703237;
													continue;
												default:
												{
													rectangle4.Inflate(2, 2);
													SolidBrush solidBrush10 = new SolidBrush(Color.FromArgb(26, 90, 74, 42));
													try
													{
														_8E(graphics, solidBrush10, rectangle4, 18);
													}
													finally
													{
														if (solidBrush10 != null)
														{
															while (true)
															{
																IL_0bca:
																int num29 = -1120553496;
																while (true)
																{
																	switch ((num2 = (uint)(num29 ^ -401627471)) % 3)
																	{
																	case 0u:
																		break;
																	default:
																		goto end_IL_0bcf;
																	case 2u:
																		goto IL_0bed;
																	case 1u:
																		goto end_IL_0bcf;
																	}
																	goto IL_0bca;
																	IL_0bed:
																	((IDisposable)solidBrush10).Dispose();
																	num29 = (int)((num2 * 1742507586) ^ 0x62DECD64);
																	continue;
																	end_IL_0bcf:
																	break;
																}
																break;
															}
														}
													}
													SolidBrush solidBrush11 = new SolidBrush(_LA._jI);
													try
													{
														_8E(graphics, solidBrush11, rectangle2, 16);
													}
													finally
													{
														if (solidBrush11 != null)
														{
															while (true)
															{
																IL_0c23:
																int num30 = -1673581438;
																while (true)
																{
																	switch ((num2 = (uint)(num30 ^ -401627471)) % 3)
																	{
																	case 0u:
																		break;
																	default:
																		goto end_IL_0c28;
																	case 2u:
																		goto IL_0c46;
																	case 1u:
																		goto end_IL_0c28;
																	}
																	goto IL_0c23;
																	IL_0c46:
																	((IDisposable)solidBrush11).Dispose();
																	num30 = ((int)num2 * -273046502) ^ -522146685;
																	continue;
																	end_IL_0c28:
																	break;
																}
																break;
															}
														}
													}
													_pG(graphics, _LA._Ek, rectangle2, 16, 1f);
													Rectangle rectangle5 = new Rectangle(rectangle2.X + 16, rectangle2.Y + 15, 44, 18);
													SolidBrush solidBrush12 = new SolidBrush(Color.FromArgb(255, 196, 62, 48));
													try
													{
														_8E(graphics, solidBrush12, rectangle5, 6);
													}
													finally
													{
														if (solidBrush12 != null)
														{
															while (true)
															{
																IL_0cbc:
																int num31 = -486626332;
																while (true)
																{
																	switch ((num2 = (uint)(num31 ^ -401627471)) % 3)
																	{
																	case 0u:
																		break;
																	default:
																		goto end_IL_0cc1;
																	case 1u:
																		goto IL_0cdf;
																	case 2u:
																		goto end_IL_0cc1;
																	}
																	goto IL_0cbc;
																	IL_0cdf:
																	((IDisposable)solidBrush12).Dispose();
																	num31 = (int)(num2 * 931347708) ^ -1611987839;
																	continue;
																	end_IL_0cc1:
																	break;
																}
																break;
															}
														}
													}
													Font font4 = new Font(_003CModule_003E._200F_206E_206D_206D_202D_200B_200F_200E_202C_200E_206D_202E_200D_202E_202B_206A_200C_200F_200E_202C_202D_206A_200B_200E_202E_206F_206C_200B_200C_206C_206D_202A_202C_200C_206F_202A_206D_206B_206F_202E<string>(-226888411), 8f, FontStyle.Bold);
													try
													{
														SolidBrush solidBrush13 = new SolidBrush(Color.FromArgb(255, 255, 255, 255));
														try
														{
															StringFormat stringFormat2 = new StringFormat();
															try
															{
																stringFormat2.Alignment = StringAlignment.Center;
																stringFormat2.LineAlignment = StringAlignment.Center;
																graphics.DrawString(_003CModule_003E._200F_206E_206D_206D_202D_200B_200F_200E_202C_200E_206D_202E_200D_202E_202B_206A_200C_200F_200E_202C_202D_206A_200B_200E_202E_206F_206C_200B_200C_206C_206D_202A_202C_200C_206F_202A_206D_206B_206F_202E<string>(-635321343), font4, solidBrush13, rectangle5, stringFormat2);
															}
															finally
															{
																if (stringFormat2 != null)
																{
																	while (true)
																	{
																		IL_0d6c:
																		int num32 = -139030085;
																		while (true)
																		{
																			switch ((num2 = (uint)(num32 ^ -401627471)) % 3)
																			{
																			case 0u:
																				break;
																			default:
																				goto end_IL_0d71;
																			case 2u:
																				goto IL_0d8f;
																			case 1u:
																				goto end_IL_0d71;
																			}
																			goto IL_0d6c;
																			IL_0d8f:
																			((IDisposable)stringFormat2).Dispose();
																			num32 = (int)((num2 * 2068723071) ^ 0x16B466FF);
																			continue;
																			end_IL_0d71:
																			break;
																		}
																		break;
																	}
																}
															}
														}
														finally
														{
															if (solidBrush13 != null)
															{
																while (true)
																{
																	IL_0dad:
																	int num33 = -360455235;
																	while (true)
																	{
																		switch ((num2 = (uint)(num33 ^ -401627471)) % 3)
																		{
																		case 0u:
																			break;
																		default:
																			goto end_IL_0db2;
																		case 1u:
																			goto IL_0dd0;
																		case 2u:
																			goto end_IL_0db2;
																		}
																		goto IL_0dad;
																		IL_0dd0:
																		((IDisposable)solidBrush13).Dispose();
																		num33 = (int)(num2 * 1230347804) ^ -212241687;
																		continue;
																		end_IL_0db2:
																		break;
																	}
																	break;
																}
															}
														}
													}
													finally
													{
														if (font4 != null)
														{
															while (true)
															{
																IL_0dee:
																int num34 = -1196932426;
																while (true)
																{
																	switch ((num2 = (uint)(num34 ^ -401627471)) % 3)
																	{
																	case 0u:
																		break;
																	default:
																		goto end_IL_0df3;
																	case 2u:
																		goto IL_0e11;
																	case 1u:
																		goto end_IL_0df3;
																	}
																	goto IL_0dee;
																	IL_0e11:
																	((IDisposable)font4).Dispose();
																	num34 = (int)((num2 * 1689519692) ^ 0xA031AA2);
																	continue;
																	end_IL_0df3:
																	break;
																}
																break;
															}
														}
													}
													Pen pen = new Pen(Color.FromArgb(150, 230, 219, 194), 1f);
													try
													{
														graphics.DrawLine(pen, rectangle5.Right + 10, rectangle2.Y + 24, rectangle2.Right - 16, rectangle2.Y + 24);
													}
													finally
													{
														if (pen != null)
														{
															while (true)
															{
																IL_0e84:
																int num35 = -1592005659;
																while (true)
																{
																	switch ((num2 = (uint)(num35 ^ -401627471)) % 3)
																	{
																	case 0u:
																		break;
																	default:
																		goto end_IL_0e89;
																	case 2u:
																		goto IL_0ea7;
																	case 1u:
																		goto end_IL_0e89;
																	}
																	goto IL_0e84;
																	IL_0ea7:
																	((IDisposable)pen).Dispose();
																	num35 = ((int)num2 * -824285624) ^ -1422656254;
																	continue;
																	end_IL_0e89:
																	break;
																}
																break;
															}
														}
													}
													Font font5 = new Font(_003CModule_003E._202D_200C_206E_202C_200D_200E_206F_200B_202A_206B_202E_206B_206A_200F_206E_206F_202E_200D_206C_206B_200F_200E_206A_202B_200B_206A_206F_206B_200F_206C_200D_206B_202C_200B_206C_206C_202D_202E_200C_200C_202E<string>(-1309552890), 9f);
													try
													{
														SolidBrush solidBrush14 = new SolidBrush(Color.FromArgb(255, 118, 106, 92));
														try
														{
															graphics.DrawString(array[1], font5, solidBrush14, rectangle2.X + 16, rectangle2.Y + 42);
															graphics.DrawString(array[2], font5, solidBrush14, rectangle2.X + 16, rectangle2.Y + 62);
														}
														finally
														{
															if (solidBrush14 != null)
															{
																while (true)
																{
																	IL_0f3a:
																	int num36 = -845936407;
																	while (true)
																	{
																		switch ((num2 = (uint)(num36 ^ -401627471)) % 3)
																		{
																		case 2u:
																			break;
																		default:
																			goto end_IL_0f3f;
																		case 1u:
																			goto IL_0f5d;
																		case 0u:
																			goto end_IL_0f3f;
																		}
																		goto IL_0f3a;
																		IL_0f5d:
																		((IDisposable)solidBrush14).Dispose();
																		num36 = (int)(num2 * 323529485) ^ -570074150;
																		continue;
																		end_IL_0f3f:
																		break;
																	}
																	break;
																}
															}
														}
													}
													finally
													{
														if (font5 != null)
														{
															while (true)
															{
																IL_0f7b:
																int num37 = -399525696;
																while (true)
																{
																	switch ((num2 = (uint)(num37 ^ -401627471)) % 3)
																	{
																	case 2u:
																		break;
																	default:
																		goto end_IL_0f80;
																	case 1u:
																		goto IL_0f9e;
																	case 0u:
																		goto end_IL_0f80;
																	}
																	goto IL_0f7b;
																	IL_0f9e:
																	((IDisposable)font5).Dispose();
																	num37 = (int)((num2 * 1246041635) ^ 0x31E44707);
																	continue;
																	end_IL_0f80:
																	break;
																}
																break;
															}
														}
													}
													TimeSpan timeSpan = DateTime.Now - _kK;
													while (true)
													{
														int num38 = -1333501608;
														while (true)
														{
															switch ((num2 = (uint)(num38 ^ -401627471)) % 6)
															{
															case 4u:
																break;
															case 5u:
																totalMilliseconds = timeSpan.TotalMilliseconds;
																num38 = ((int)num2 * -336418679) ^ 0x738B25A;
																continue;
															case 1u:
															{
																double num118 = 1.0 - Math.Pow(1.0 - num119, 3.0);
																num117 = (int)Math.Round(7000.0 * num118);
																num38 = (int)(num2 * 846873451) ^ -1738879614;
																continue;
															}
															case 0u:
																s = num117.ToString(_003CModule_003E._206C_206E_206A_206E_206C_202C_206F_206D_202B_202A_200C_206C_200B_206C_202E_200E_202E_202B_206C_206F_200B_200D_202D_200D_206F_200B_200D_206C_206D_206E_202B_206C_206A_200F_202A_200E_206D_206E_202D_200F_202E<string>(-1970886783));
																num38 = -1933997530;
																continue;
															case 2u:
																num119 = Math.Min(1.0, totalMilliseconds / Math.Max(600.0, (double)_qj * 0.8));
																num38 = (int)(num2 * 693750260) ^ -510979140;
																continue;
															default:
															{
																Font font6 = new Font(_003CModule_003E._200F_202C_206C_200E_202D_206F_200E_206C_202C_202B_206A_206D_200E_200E_202B_202B_200D_206E_206B_206D_202E_200B_202E_200B_200E_202C_206D_206F_206A_200E_206A_202C_202C_206C_206C_202A_202B_202D_200B_206E_202E<string>(-808905496), 9f);
																try
																{
																	Font font7 = new Font(_003CModule_003E._200F_206E_206D_206D_202D_200B_200F_200E_202C_200E_206D_202E_200D_202E_202B_206A_200C_200F_200E_202C_202D_206A_200B_200E_202E_206F_206C_200B_200C_206C_206D_202A_202C_200C_206F_202A_206D_206B_206F_202E<string>(-226888411), 11f, FontStyle.Bold);
																	try
																	{
																		SolidBrush solidBrush15 = new SolidBrush(Color.FromArgb(255, 122, 111, 96));
																		try
																		{
																			SolidBrush solidBrush16 = new SolidBrush(Color.FromArgb(255, 196, 138, 26));
																			try
																			{
																				SolidBrush solidBrush17 = new SolidBrush(Color.FromArgb(175, 156, 144, 131));
																				try
																				{
																					StringFormat stringFormat3 = new StringFormat();
																					try
																					{
																						stringFormat3.LineAlignment = StringAlignment.Center;
																						while (true)
																						{
																							IL_1158:
																							int num39 = -1846634806;
																							while (true)
																							{
																								switch ((num2 = (uint)(num39 ^ -401627471)) % 8)
																								{
																								case 0u:
																									break;
																								case 3u:
																									stringFormat3.FormatFlags = StringFormatFlags.NoWrap;
																									num47 = rectangle2.Y + 82;
																									num40 = rectangle2.X + 16;
																									num39 = ((int)num2 * -1467175744) ^ 0x2829E7C3;
																									continue;
																								case 7u:
																									num41 = sizeF.Width + 6f;
																									sizeF = graphics.MeasureString(s, font7);
																									num42 = sizeF.Width + 6f;
																									num39 = (int)((num2 * 1549635505) ^ 0x3ADFC47B);
																									continue;
																								case 6u:
																									layoutRectangle = new RectangleF(num40, num47 - 1f, rectangle2.Width - 32, num46);
																									num39 = ((int)num2 * -251215926) ^ -1065625495;
																									continue;
																								case 4u:
																									sizeF = graphics.MeasureString(_003CModule_003E._200F_206E_206D_206D_202D_200B_200F_200E_202C_200E_206D_202E_200D_202E_202B_206A_200C_200F_200E_202C_202D_206A_200B_200E_202E_206F_206C_200B_200C_206C_206D_202A_202C_200C_206F_202A_206D_206B_206F_202E<string>(-146107464), font6);
																									num39 = -520706650;
																									continue;
																								case 5u:
																									graphics.DrawString(_003CModule_003E._206F_206A_202A_200D_200E_206E_200C_200D_200C_202A_200C_206F_200D_202A_202E_202B_200E_206E_206A_206E_202A_206A_206D_206C_206D_202B_200E_200B_206A_202E_200B_206A_206D_206F_206B_206A_202C_200D_206A_206C_202E<string>(-860139227), font6, solidBrush15, layoutRectangle, stringFormat3);
																									graphics.DrawString(s, font7, solidBrush16, new RectangleF(num40 + num41, layoutRectangle.Y, layoutRectangle.Width, layoutRectangle.Height), stringFormat3);
																									num39 = -782234104;
																									continue;
																								case 2u:
																									num46 = Math.Max(font6.Height, font7.Height) + 2;
																									num39 = (int)((num2 * 1885392321) ^ 0x7AD78135);
																									continue;
																								default:
																								{
																									graphics.DrawString(_003CModule_003E._200F_206E_206D_206D_202D_200B_200F_200E_202C_200E_206D_202E_200D_202E_202B_206A_200C_200F_200E_202C_202D_206A_200B_200E_202E_206F_206C_200B_200C_206C_206D_202A_202C_200C_206F_202A_206D_206B_206F_202E<string>(506177708), font6, solidBrush15, new RectangleF(num40 + num41 + num42, layoutRectangle.Y, layoutRectangle.Width, layoutRectangle.Height), stringFormat3);
																									Font font8 = new Font(_003CModule_003E._202D_200C_206E_202C_200D_200E_206F_200B_202A_206B_202E_206B_206A_200F_206E_206F_202E_200D_206C_206B_200F_200E_206A_202B_200B_206A_206F_206B_200F_206C_200D_206B_202C_200B_206C_206C_202D_202E_200C_200C_202E<string>(-1309552890), 7.6f);
																									try
																									{
																										StringFormat stringFormat4 = new StringFormat();
																										try
																										{
																											stringFormat4.Alignment = StringAlignment.Far;
																											while (true)
																											{
																												IL_1333:
																												int num43 = -1853172312;
																												while (true)
																												{
																													switch ((num2 = (uint)(num43 ^ -401627471)) % 3)
																													{
																													case 0u:
																														break;
																													case 1u:
																														goto IL_1356;
																													default:
																														graphics.DrawString(_003CModule_003E._202D_200C_206E_202C_200D_200E_206F_200B_202A_206B_202E_206B_206A_200F_206E_206F_202E_200D_206C_206B_200F_200E_206A_202B_200B_206A_206F_206B_200F_206C_200D_206B_202C_200B_206C_206C_202D_202E_200C_200C_202E<string>(843237864), font8, solidBrush17, new RectangleF(rectangle2.Right - 152, layoutRectangle.Y, 136f, layoutRectangle.Height), stringFormat4);
																														goto end_IL_1338;
																													}
																													goto IL_1333;
																													IL_1356:
																													stringFormat4.LineAlignment = StringAlignment.Center;
																													num43 = (int)(num2 * 115826281) ^ -120663669;
																													continue;
																													end_IL_1338:
																													break;
																												}
																												break;
																											}
																										}
																										finally
																										{
																											if (stringFormat4 != null)
																											{
																												while (true)
																												{
																													IL_13b2:
																													int num44 = -545128599;
																													while (true)
																													{
																														switch ((num2 = (uint)(num44 ^ -401627471)) % 3)
																														{
																														case 2u:
																															break;
																														default:
																															goto end_IL_13b7;
																														case 1u:
																															goto IL_13d5;
																														case 0u:
																															goto end_IL_13b7;
																														}
																														goto IL_13b2;
																														IL_13d5:
																														((IDisposable)stringFormat4).Dispose();
																														num44 = ((int)num2 * -1757507428) ^ -1659909294;
																														continue;
																														end_IL_13b7:
																														break;
																													}
																													break;
																												}
																											}
																										}
																									}
																									finally
																									{
																										if (font8 != null)
																										{
																											while (true)
																											{
																												IL_13f3:
																												int num45 = -283273598;
																												while (true)
																												{
																													switch ((num2 = (uint)(num45 ^ -401627471)) % 3)
																													{
																													case 0u:
																														break;
																													default:
																														goto end_IL_13f8;
																													case 1u:
																														goto IL_1416;
																													case 2u:
																														goto end_IL_13f8;
																													}
																													goto IL_13f3;
																													IL_1416:
																													((IDisposable)font8).Dispose();
																													num45 = (int)(num2 * 1059678729) ^ -57675132;
																													continue;
																													end_IL_13f8:
																													break;
																												}
																												break;
																											}
																										}
																									}
																									goto end_IL_115d;
																								}
																								}
																								goto IL_1158;
																								continue;
																								end_IL_115d:
																								break;
																							}
																							break;
																						}
																					}
																					finally
																					{
																						if (stringFormat3 != null)
																						{
																							while (true)
																							{
																								IL_1434:
																								int num48 = -1533193547;
																								while (true)
																								{
																									switch ((num2 = (uint)(num48 ^ -401627471)) % 3)
																									{
																									case 0u:
																										break;
																									default:
																										goto end_IL_1439;
																									case 2u:
																										goto IL_1457;
																									case 1u:
																										goto end_IL_1439;
																									}
																									goto IL_1434;
																									IL_1457:
																									((IDisposable)stringFormat3).Dispose();
																									num48 = ((int)num2 * -781185266) ^ 0x1A7D7EF1;
																									continue;
																									end_IL_1439:
																									break;
																								}
																								break;
																							}
																						}
																					}
																				}
																				finally
																				{
																					if (solidBrush17 != null)
																					{
																						while (true)
																						{
																							IL_1475:
																							int num49 = -215887194;
																							while (true)
																							{
																								switch ((num2 = (uint)(num49 ^ -401627471)) % 3)
																								{
																								case 0u:
																									break;
																								default:
																									goto end_IL_147a;
																								case 2u:
																									goto IL_1498;
																								case 1u:
																									goto end_IL_147a;
																								}
																								goto IL_1475;
																								IL_1498:
																								((IDisposable)solidBrush17).Dispose();
																								num49 = ((int)num2 * -1150254156) ^ -180620500;
																								continue;
																								end_IL_147a:
																								break;
																							}
																							break;
																						}
																					}
																				}
																			}
																			finally
																			{
																				if (solidBrush16 != null)
																				{
																					while (true)
																					{
																						IL_14b6:
																						int num50 = -935039220;
																						while (true)
																						{
																							switch ((num2 = (uint)(num50 ^ -401627471)) % 3)
																							{
																							case 0u:
																								break;
																							default:
																								goto end_IL_14bb;
																							case 2u:
																								goto IL_14d9;
																							case 1u:
																								goto end_IL_14bb;
																							}
																							goto IL_14b6;
																							IL_14d9:
																							((IDisposable)solidBrush16).Dispose();
																							num50 = ((int)num2 * -1922186856) ^ -525176938;
																							continue;
																							end_IL_14bb:
																							break;
																						}
																						break;
																					}
																				}
																			}
																		}
																		finally
																		{
																			if (solidBrush15 != null)
																			{
																				while (true)
																				{
																					IL_14f7:
																					int num51 = -852449445;
																					while (true)
																					{
																						switch ((num2 = (uint)(num51 ^ -401627471)) % 3)
																						{
																						case 0u:
																							break;
																						default:
																							goto end_IL_14fc;
																						case 2u:
																							goto IL_151a;
																						case 1u:
																							goto end_IL_14fc;
																						}
																						goto IL_14f7;
																						IL_151a:
																						((IDisposable)solidBrush15).Dispose();
																						num51 = (int)((num2 * 1584601665) ^ 0x651B41C9);
																						continue;
																						end_IL_14fc:
																						break;
																					}
																					break;
																				}
																			}
																		}
																	}
																	finally
																	{
																		if (font7 != null)
																		{
																			while (true)
																			{
																				IL_1538:
																				int num52 = -1779069705;
																				while (true)
																				{
																					switch ((num2 = (uint)(num52 ^ -401627471)) % 3)
																					{
																					case 2u:
																						break;
																					default:
																						goto end_IL_153d;
																					case 1u:
																						goto IL_155b;
																					case 0u:
																						goto end_IL_153d;
																					}
																					goto IL_1538;
																					IL_155b:
																					((IDisposable)font7).Dispose();
																					num52 = ((int)num2 * -817562156) ^ -569469399;
																					continue;
																					end_IL_153d:
																					break;
																				}
																				break;
																			}
																		}
																	}
																}
																finally
																{
																	if (font6 != null)
																	{
																		while (true)
																		{
																			IL_1579:
																			int num53 = -160679487;
																			while (true)
																			{
																				switch ((num2 = (uint)(num53 ^ -401627471)) % 3)
																				{
																				case 2u:
																					break;
																				default:
																					goto end_IL_157e;
																				case 1u:
																					goto IL_159c;
																				case 0u:
																					goto end_IL_157e;
																				}
																				goto IL_1579;
																				IL_159c:
																				((IDisposable)font6).Dispose();
																				num53 = (int)((num2 * 75691658) ^ 0x3187D271);
																				continue;
																				end_IL_157e:
																				break;
																			}
																			break;
																		}
																	}
																}
																Rectangle rectangle6 = new Rectangle(28, 434, num3 - 56, 6);
																SolidBrush solidBrush18 = new SolidBrush(Color.FromArgb(26, 120, 100, 70));
																try
																{
																	_8E(graphics, solidBrush18, rectangle6, 3);
																}
																finally
																{
																	if (solidBrush18 != null)
																	{
																		while (true)
																		{
																			IL_15ec:
																			int num54 = -1248835309;
																			while (true)
																			{
																				switch ((num2 = (uint)(num54 ^ -401627471)) % 3)
																				{
																				case 0u:
																					break;
																				default:
																					goto end_IL_15f1;
																				case 2u:
																					goto IL_160f;
																				case 1u:
																					goto end_IL_15f1;
																				}
																				goto IL_15ec;
																				IL_160f:
																				((IDisposable)solidBrush18).Dispose();
																				num54 = (int)((num2 * 1957443498) ^ 0x714F6B61);
																				continue;
																				end_IL_15f1:
																				break;
																			}
																			break;
																		}
																	}
																}
																int num55 = 6;
																while (true)
																{
																	int num56 = -216157824;
																	while (true)
																	{
																		float num61;
																		int num62;
																		switch ((num2 = (uint)(num56 ^ -401627471)) % 10)
																		{
																		case 4u:
																			break;
																		case 5u:
																			num61 = 0f;
																			goto IL_167d;
																		case 0u:
																			num113 = (rectangle6.Width + num114) / num59;
																			num112 = (int)Math.Floor(_fg * (float)num113);
																			num56 = (int)(num2 * 1350870731) ^ -530113361;
																			continue;
																		case 9u:
																			num112 = num113;
																			num56 = (int)((num2 * 1562028994) ^ 0x63AE610E);
																			continue;
																		case 7u:
																			num114 = 2;
																			num59 = num55 + num114;
																			num56 = (int)(num2 * 756797437) ^ -412597634;
																			continue;
																		case 2u:
																		{
																			int num115;
																			int num116;
																			if (num112 <= num113)
																			{
																				num115 = -38763780;
																				num116 = num115;
																			}
																			else
																			{
																				num115 = -374097324;
																				num116 = num115;
																			}
																			num56 = num115 ^ (int)(num2 * 369897833);
																			continue;
																		}
																		case 1u:
																			num58 = 0;
																			num56 = -281233985;
																			continue;
																		case 8u:
																			if (num113 > 1)
																			{
																				num61 = (float)num58 / (float)(num113 - 1);
																				goto IL_167d;
																			}
																			num56 = -959417168;
																			continue;
																		default:
																		{
																			int green = _LA._oi.G + (int)((float)(_LA._2G.G - _LA._oi.G) * num57);
																			int blue = _LA._oi.B + (int)((float)(_LA._2G.B - _LA._oi.B) * num57);
																			SolidBrush solidBrush19 = new SolidBrush(Color.FromArgb(red, green, blue));
																			try
																			{
																				graphics.FillRectangle(solidBrush19, rectangle6.X + num58 * num59, rectangle6.Y, num55, rectangle6.Height);
																			}
																			finally
																			{
																				if (solidBrush19 != null)
																				{
																					while (true)
																					{
																						IL_17fb:
																						int num60 = -428362830;
																						while (true)
																						{
																							switch ((num2 = (uint)(num60 ^ -401627471)) % 3)
																							{
																							case 0u:
																								break;
																							default:
																								goto end_IL_1800;
																							case 2u:
																								goto IL_181e;
																							case 1u:
																								goto end_IL_1800;
																							}
																							goto IL_17fb;
																							IL_181e:
																							((IDisposable)solidBrush19).Dispose();
																							num60 = (int)(num2 * 64019663) ^ -1405176377;
																							continue;
																							end_IL_1800:
																							break;
																						}
																						break;
																					}
																				}
																			}
																			num58++;
																			goto IL_183c;
																		}
																		case 6u:
																			goto IL_185f;
																			IL_167d:
																			num57 = num61;
																			red = _LA._oi.R + (int)((float)(_LA._2G.R - _LA._oi.R) * num57);
																			num56 = -162783652;
																			continue;
																			IL_183c:
																			num62 = -1506917430;
																			goto IL_1841;
																			IL_1841:
																			switch ((num2 = (uint)(num62 ^ -401627471)) % 3)
																			{
																			case 0u:
																				break;
																			case 1u:
																				goto IL_185f;
																			default:
																			{
																				Font font9 = new Font(_003CModule_003E._200F_206E_206D_206D_202D_200B_200F_200E_202C_200E_206D_202E_200D_202E_202B_206A_200C_200F_200E_202C_202D_206A_200B_200E_202E_206F_206C_200B_200C_206C_206D_202A_202C_200C_206F_202A_206D_206B_206F_202E<string>(-226888411), 8.6f);
																				try
																				{
																					SolidBrush solidBrush20 = new SolidBrush(Color.FromArgb(230, 156, 144, 131));
																					try
																					{
																						string s2 = _003CModule_003E._206C_206E_206A_206E_206C_202C_206F_206D_202B_202A_200C_206C_200B_206C_202E_200E_202E_202B_206C_206F_200B_200D_202D_200D_206F_200B_200D_206C_206D_206E_202B_206C_206A_200F_202A_200E_206D_206E_202D_200F_202E<string>(723331135) + (int)(_fg * 100f) + _003CModule_003E._200F_206E_206D_206D_202D_200B_200F_200E_202C_200E_206D_202E_200D_202E_202B_206A_200C_200F_200E_202C_202D_206A_200B_200E_202E_206F_206C_200B_200C_206C_206D_202A_202C_200C_206F_202A_206D_206B_206F_202E<string>(-123059995);
																						while (true)
																						{
																							IL_18d8:
																							int num63 = -1490271226;
																							while (true)
																							{
																								StringFormat stringFormat5;
																								switch ((num2 = (uint)(num63 ^ -401627471)) % 6)
																								{
																								case 0u:
																									break;
																								case 5u:
																									sizeF = graphics.MeasureString(s2, font9);
																									num63 = ((int)num2 * -1111267437) ^ 0x3F943C56;
																									continue;
																								case 3u:
																									text = _wG();
																									if (text != null)
																									{
																										num63 = ((int)num2 * -129846072) ^ 0x45FECC6A;
																										continue;
																									}
																									goto IL_1a6b;
																								case 4u:
																									num64 = sizeF.Width;
																									num63 = ((int)num2 * -2046244873) ^ 0x666B0A3D;
																									continue;
																								case 1u:
																									graphics.DrawString(s2, font9, solidBrush20, 28f, 442f);
																									num63 = (int)((num2 * 1533739455) ^ 0x60122D57);
																									continue;
																								default:
																									{
																										Font font10 = new Font(_003CModule_003E._200F_206E_206D_206D_202D_200B_200F_200E_202C_200E_206D_202E_200D_202E_202B_206A_200C_200F_200E_202C_202D_206A_200B_200E_202E_206F_206C_200B_200C_206C_206D_202A_202C_200C_206F_202A_206D_206B_206F_202E<string>(-226888411), 8.6f, FontStyle.Bold);
																										try
																										{
																											SolidBrush solidBrush21 = new SolidBrush(Color.FromArgb(225, 196, 138, 26));
																											try
																											{
																												graphics.DrawString(_003CModule_003E._200F_206E_206D_206D_202D_200B_200F_200E_202C_200E_206D_202E_200D_202E_202B_206A_200C_200F_200E_202C_202D_206A_200B_200E_202E_206F_206C_200B_200C_206C_206D_202A_202C_200C_206F_202A_206D_206B_206F_202E<string>(-690435021) + text, font10, solidBrush21, 28f + num64 + 8f, 442f);
																											}
																											finally
																											{
																												if (solidBrush21 != null)
																												{
																													while (true)
																													{
																														IL_19ef:
																														int num65 = -1228085009;
																														while (true)
																														{
																															switch ((num2 = (uint)(num65 ^ -401627471)) % 3)
																															{
																															case 0u:
																																break;
																															default:
																																goto end_IL_19f4;
																															case 2u:
																																goto IL_1a12;
																															case 1u:
																																goto end_IL_19f4;
																															}
																															goto IL_19ef;
																															IL_1a12:
																															((IDisposable)solidBrush21).Dispose();
																															num65 = ((int)num2 * -1449287275) ^ -1298385446;
																															continue;
																															end_IL_19f4:
																															break;
																														}
																														break;
																													}
																												}
																											}
																										}
																										finally
																										{
																											if (font10 != null)
																											{
																												while (true)
																												{
																													IL_1a30:
																													int num66 = -1923971391;
																													while (true)
																													{
																														switch ((num2 = (uint)(num66 ^ -401627471)) % 3)
																														{
																														case 0u:
																															break;
																														default:
																															goto end_IL_1a35;
																														case 2u:
																															goto IL_1a53;
																														case 1u:
																															goto end_IL_1a35;
																														}
																														goto IL_1a30;
																														IL_1a53:
																														((IDisposable)font10).Dispose();
																														num66 = ((int)num2 * -1314977075) ^ -1730953514;
																														continue;
																														end_IL_1a35:
																														break;
																													}
																													break;
																												}
																											}
																										}
																										goto IL_1a6b;
																									}
																									IL_1a6b:
																									if (!(_fg >= 1f))
																									{
																										goto end_IL_18dd;
																									}
																									stringFormat5 = new StringFormat();
																									try
																									{
																										stringFormat5.Alignment = StringAlignment.Far;
																										graphics.DrawString(_003CModule_003E._206F_206A_202A_200D_200E_206E_200C_200D_200C_202A_200C_206F_200D_202A_202E_202B_200E_206E_206A_206E_202A_206A_206D_206C_206D_202B_200E_200B_206A_202E_200B_206A_206D_206F_206B_206A_202C_200D_206A_206C_202E<string>(-1433214366), font9, solidBrush20, new RectangleF(num3 - 200, 442f, 172f, 16f), stringFormat5);
																									}
																									finally
																									{
																										if (stringFormat5 != null)
																										{
																											while (true)
																											{
																												IL_1ac4:
																												int num67 = -608634283;
																												while (true)
																												{
																													switch ((num2 = (uint)(num67 ^ -401627471)) % 3)
																													{
																													case 0u:
																														break;
																													default:
																														goto end_IL_1ac9;
																													case 2u:
																														goto IL_1ae7;
																													case 1u:
																														goto end_IL_1ac9;
																													}
																													goto IL_1ac4;
																													IL_1ae7:
																													((IDisposable)stringFormat5).Dispose();
																													num67 = ((int)num2 * -309617334) ^ 0x4BD5349A;
																													continue;
																													end_IL_1ac9:
																													break;
																												}
																												break;
																											}
																										}
																									}
																									goto end_IL_18dd;
																								}
																								goto IL_18d8;
																								continue;
																								end_IL_18dd:
																								break;
																							}
																							break;
																						}
																					}
																					finally
																					{
																						if (solidBrush20 != null)
																						{
																							while (true)
																							{
																								IL_1b05:
																								int num68 = -2095135772;
																								while (true)
																								{
																									switch ((num2 = (uint)(num68 ^ -401627471)) % 3)
																									{
																									case 2u:
																										break;
																									default:
																										goto end_IL_1b0a;
																									case 1u:
																										goto IL_1b28;
																									case 0u:
																										goto end_IL_1b0a;
																									}
																									goto IL_1b05;
																									IL_1b28:
																									((IDisposable)solidBrush20).Dispose();
																									num68 = (int)((num2 * 1878411957) ^ 0x14E5CC66);
																									continue;
																									end_IL_1b0a:
																									break;
																								}
																								break;
																							}
																						}
																					}
																				}
																				finally
																				{
																					if (font9 != null)
																					{
																						while (true)
																						{
																							IL_1b46:
																							int num69 = -2107940527;
																							while (true)
																							{
																								switch ((num2 = (uint)(num69 ^ -401627471)) % 3)
																								{
																								case 2u:
																									break;
																								default:
																									goto end_IL_1b4b;
																								case 1u:
																									goto IL_1b69;
																								case 0u:
																									goto end_IL_1b4b;
																								}
																								goto IL_1b46;
																								IL_1b69:
																								((IDisposable)font9).Dispose();
																								num69 = ((int)num2 * -1711690599) ^ 0x3D7BF0F8;
																								continue;
																								end_IL_1b4b:
																								break;
																							}
																							break;
																						}
																					}
																				}
																				int num70 = 2;
																				while (true)
																				{
																					int num71 = -1093850734;
																					while (true)
																					{
																						int num110;
																						int num111;
																						int num80;
																						int num109;
																						int num82;
																						switch ((num2 = (uint)(num71 ^ -401627471)) % 13)
																						{
																						case 0u:
																							break;
																						case 1u:
																							num77 = num4 - 16;
																							num71 = (int)(num2 * 283739680) ^ -1971502582;
																							continue;
																						case 6u:
																							num110 = _Se[num98];
																							goto IL_1bf4;
																						case 9u:
																							num111 = _Se[num79];
																							goto IL_1c08;
																						case 8u:
																							if (flag)
																							{
																								num110 = 0;
																								goto IL_1bf4;
																							}
																							num71 = ((int)num2 * -1017888381) ^ 0x419B8742;
																							continue;
																						case 11u:
																							flag = _fg >= 1f;
																							if (!flag)
																							{
																								num71 = (int)(num2 * 2134481309) ^ -626926561;
																								continue;
																							}
																							num80 = 0;
																							goto IL_1cc1;
																						case 2u:
																							num97 = num77 / num70;
																							num71 = ((int)num2 * -1122277925) ^ 0x406D8058;
																							continue;
																						case 7u:
																							num73 = 28;
																							num71 = ((int)num2 * -860161159) ^ -837821826;
																							continue;
																						case 4u:
																							num75 = num3 - 28;
																							num71 = (int)((num2 * 1157854584) ^ 0x7E55DF72);
																							continue;
																						case 5u:
																							if (!flag)
																							{
																								num71 = ((int)num2 * -364921542) ^ 0x32666B28;
																								continue;
																							}
																							num109 = 0;
																							goto IL_1cdb;
																						case 10u:
																							num80 = _Ng % 12;
																							goto IL_1cc1;
																						case 3u:
																							num109 = (_Ng + 6) % 12;
																							goto IL_1cdb;
																						default:
																							{
																								SolidBrush solidBrush22 = new SolidBrush(Color.FromArgb(84, 196, 172, 128));
																								try
																								{
																									int num72 = num73;
																									while (true)
																									{
																										IL_1d0f:
																										int num74 = -1870952404;
																										while (true)
																										{
																											switch ((num2 = (uint)(num74 ^ -401627471)) % 6)
																											{
																											case 5u:
																												break;
																											default:
																												goto end_IL_1d14;
																											case 2u:
																												num72 += 8;
																												num74 = ((int)num2 * -2070823445) ^ 0x20FAA33F;
																												continue;
																											case 4u:
																												graphics.FillRectangle(solidBrush22, num72, num77, 4, 2);
																												num74 = -520627607;
																												continue;
																											case 0u:
																											{
																												int num76;
																												if (num72 > num75 - 4)
																												{
																													num74 = -1699278476;
																													num76 = num74;
																												}
																												else
																												{
																													num74 = -1096242695;
																													num76 = num74;
																												}
																												continue;
																											}
																											case 1u:
																												num74 = ((int)num2 * -736939478) ^ 0xBB5FEB5;
																												continue;
																											case 3u:
																												goto end_IL_1d14;
																											}
																											goto IL_1d0f;
																											continue;
																											end_IL_1d14:
																											break;
																										}
																										break;
																									}
																								}
																								finally
																								{
																									if (solidBrush22 != null)
																									{
																										while (true)
																										{
																											IL_1d98:
																											int num78 = -921975569;
																											while (true)
																											{
																												switch ((num2 = (uint)(num78 ^ -401627471)) % 3)
																												{
																												case 2u:
																													break;
																												default:
																													goto end_IL_1d9d;
																												case 1u:
																													goto IL_1dbb;
																												case 0u:
																													goto end_IL_1d9d;
																												}
																												goto IL_1d98;
																												IL_1dbb:
																												((IDisposable)solidBrush22).Dispose();
																												num78 = (int)((num2 * 1164113111) ^ 0xA905C4A);
																												continue;
																												end_IL_1d9d:
																												break;
																											}
																											break;
																										}
																									}
																								}
																								if (flag)
																								{
																									goto IL_1dda;
																								}
																								goto IL_1ec3;
																							}
																							IL_1cc1:
																							num79 = num80;
																							num71 = -1955833875;
																							continue;
																							IL_1ec3:
																							num81 = (float)num73 + (float)(num75 - num73) * _fg;
																							num82 = -1411833711;
																							goto IL_1ddf;
																							IL_1ddf:
																							while (true)
																							{
																								switch ((num2 = (uint)(num82 ^ -401627471)) % 7)
																								{
																								case 2u:
																									break;
																								case 4u:
																									num105 = (float)num3 / 2f;
																									num84 = num105 + 8f;
																									num82 = ((int)num2 * -337466781) ^ -1826012435;
																									continue;
																								case 1u:
																									num86 = num73;
																									num82 = (int)((num2 * 727991320) ^ 0x38536AD3);
																									continue;
																								case 6u:
																								{
																									float num106 = 16f + 30f * (float)Math.Pow(1.0 - (double)_fg, 1.2000000476837158);
																									num84 = num81;
																									num86 = num81 - num106;
																									int num107;
																									int num108;
																									if (num86 < (float)num73)
																									{
																										num107 = 1565626536;
																										num108 = num107;
																									}
																									else
																									{
																										num107 = 1584311947;
																										num108 = num107;
																									}
																									num82 = num107 ^ (int)(num2 * 1900818192);
																									continue;
																								}
																								case 0u:
																									num86 = num105 - 8f;
																									num82 = ((int)num2 * -197711475) ^ 0x3E2FA17A;
																									continue;
																								case 3u:
																									goto IL_1ec3;
																								default:
																								{
																									int num83 = (int)Math.Round(num84 / (float)num70);
																									int num85 = (int)Math.Round(num86 / (float)num70);
																									_zB(graphics, num73, num75, num77, num70);
																									SolidBrush solidBrush23 = new SolidBrush(Color.FromArgb(38, 60, 48, 34));
																									try
																									{
																										int num87 = 16 + num88 * 2;
																										while (true)
																										{
																											IL_1f2a:
																											int num89 = -1762596573;
																											while (true)
																											{
																												switch ((num2 = (uint)(num89 ^ -401627471)) % 4)
																												{
																												case 0u:
																													break;
																												default:
																													goto end_IL_1f2f;
																												case 2u:
																													num90 = 18 + num91 * 2;
																													graphics.FillEllipse(solidBrush23, num84 - (float)num87 / 2f, num77 - 2, num87, 4f);
																													num89 = ((int)num2 * -448998202) ^ 0x57283BE8;
																													continue;
																												case 1u:
																													graphics.FillEllipse(solidBrush23, num86 - (float)num90 / 2f, num77 - 2, num90, 4f);
																													num89 = ((int)num2 * -435108909) ^ 0x7EE36C1D;
																													continue;
																												case 3u:
																													goto end_IL_1f2f;
																												}
																												goto IL_1f2a;
																												continue;
																												end_IL_1f2f:
																												break;
																											}
																											break;
																										}
																									}
																									finally
																									{
																										if (solidBrush23 != null)
																										{
																											while (true)
																											{
																												IL_1fc5:
																												int num92 = -514511380;
																												while (true)
																												{
																													switch ((num2 = (uint)(num92 ^ -401627471)) % 3)
																													{
																													case 0u:
																														break;
																													default:
																														goto end_IL_1fca;
																													case 1u:
																														goto IL_1fe8;
																													case 2u:
																														goto end_IL_1fca;
																													}
																													goto IL_1fc5;
																													IL_1fe8:
																													((IDisposable)solidBrush23).Dispose();
																													num92 = (int)(num2 * 130548524) ^ -978920205;
																													continue;
																													end_IL_1fca:
																													break;
																												}
																												break;
																											}
																										}
																									}
																									if (!flag)
																									{
																										while (true)
																										{
																											int num93 = -207735279;
																											while (true)
																											{
																												switch ((num2 = (uint)(num93 ^ -401627471)) % 3)
																												{
																												case 0u:
																													break;
																												case 2u:
																													num94 = (float)(_Ng % 7) / 7f;
																													num93 = (int)((num2 * 1548776785) ^ 0x2259B1F3);
																													continue;
																												default:
																													goto end_IL_2007;
																												}
																												break;
																											}
																											continue;
																											end_IL_2007:
																											break;
																										}
																										SolidBrush solidBrush24 = new SolidBrush(Color.FromArgb(66, 214, 198, 168));
																										try
																										{
																											graphics.FillRectangle(solidBrush24, num84 - 14f, (float)(num77 - 7) - num94 * 6f, 3f, 3f);
																											while (true)
																											{
																												IL_2090:
																												int num95 = -767917713;
																												while (true)
																												{
																													switch ((num2 = (uint)(num95 ^ -401627471)) % 4)
																													{
																													case 0u:
																														break;
																													default:
																														goto end_IL_2095;
																													case 2u:
																														graphics.FillRectangle(solidBrush24, num84 - 19f, (float)(num77 - 4) - num94 * 3f, 2f, 2f);
																														num95 = ((int)num2 * -264881281) ^ 0x46E97990;
																														continue;
																													case 3u:
																														graphics.FillRectangle(solidBrush24, num86 - 14f, (float)(num77 - 6) - num94 * 5f, 3f, 3f);
																														num95 = (int)(num2 * 1848740415) ^ -832926303;
																														continue;
																													case 1u:
																														goto end_IL_2095;
																													}
																													goto IL_2090;
																													continue;
																													end_IL_2095:
																													break;
																												}
																												break;
																											}
																										}
																										finally
																										{
																											if (solidBrush24 != null)
																											{
																												while (true)
																												{
																													IL_2130:
																													int num96 = -1479979487;
																													while (true)
																													{
																														switch ((num2 = (uint)(num96 ^ -401627471)) % 3)
																														{
																														case 0u:
																															break;
																														default:
																															goto end_IL_2135;
																														case 2u:
																															goto IL_2153;
																														case 1u:
																															goto end_IL_2135;
																														}
																														goto IL_2130;
																														IL_2153:
																														((IDisposable)solidBrush24).Dispose();
																														num96 = (int)(num2 * 1931443146) ^ -93709523;
																														continue;
																														end_IL_2135:
																														break;
																													}
																													break;
																												}
																											}
																										}
																									}
																									_re(graphics, num85, num97, num70, true, num98, flag, false);
																									while (true)
																									{
																										int num99 = -737808523;
																										while (true)
																										{
																											switch ((num2 = (uint)(num99 ^ -401627471)) % 7)
																											{
																											case 0u:
																												break;
																											case 1u:
																												_re(graphics, num83, num97, num70, false, num79, flag, true);
																												_4d(graphics, num85, num97 - 16 + num91, num83, num97 - 13 + num88, num70);
																												num99 = (int)(num2 * 180783100) ^ -1532609259;
																												continue;
																											case 3u:
																												num104 = num97 - 19 - ((_Ef == 3 || _Ef == 4 || _Ef == 5 || _Ef == 7) ? 3 : 0);
																												num99 = -595307526;
																												continue;
																											case 6u:
																												_cM(graphics, (int)Math.Round((num84 + num86) / 2f / (float)num70), num104, num70, num101);
																												num99 = ((int)num2 * -446076220) ^ 0x65547C00;
																												continue;
																											case 2u:
																												if (flag)
																												{
																													num99 = (int)(num2 * 389042917) ^ -40382979;
																													continue;
																												}
																												return;
																											case 4u:
																												num101 = _He[_Ng % _He.Length];
																												num99 = (int)(num2 * 1832270122) ^ -1407585472;
																												continue;
																											default:
																											{
																												SolidBrush solidBrush25 = new SolidBrush(Color.FromArgb(255, 255, 214, 120));
																												try
																												{
																													int num100 = 16 + ((num101 == 2) ? 4 : 0);
																													while (true)
																													{
																														int num102 = -816236816;
																														while (true)
																														{
																															switch ((num2 = (uint)(num102 ^ -401627471)) % 3)
																															{
																															case 0u:
																																break;
																															default:
																																return;
																															case 1u:
																																goto IL_22ed;
																															case 2u:
																																return;
																															}
																															break;
																															IL_22ed:
																															graphics.FillRectangle(solidBrush25, (num84 + num86) / 2f - (float)num100, num77 - 30 - num101 * 2, 2f, 2f);
																															graphics.FillRectangle(solidBrush25, (num84 + num86) / 2f + (float)num100 - 2f, num77 - 26 - num101 * 2, 2f, 2f);
																															num102 = (int)((num2 * 1708390090) ^ 0x4A67D96E);
																														}
																													}
																												}
																												finally
																												{
																													if (solidBrush25 != null)
																													{
																														while (true)
																														{
																															IL_2364:
																															int num103 = -314582966;
																															while (true)
																															{
																																switch ((num2 = (uint)(num103 ^ -401627471)) % 3)
																																{
																																case 0u:
																																	break;
																																default:
																																	goto end_IL_2369;
																																case 1u:
																																	goto IL_2387;
																																case 2u:
																																	goto end_IL_2369;
																																}
																																goto IL_2364;
																																IL_2387:
																																((IDisposable)solidBrush25).Dispose();
																																num103 = (int)(num2 * 1552608044) ^ -1354476632;
																																continue;
																																end_IL_2369:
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
																									}
																								}
																								}
																								break;
																							}
																							goto IL_1dda;
																							IL_1dda:
																							num82 = -2051865550;
																							goto IL_1ddf;
																							IL_1bf4:
																							num91 = num110;
																							num71 = -763557461;
																							continue;
																							IL_1cdb:
																							num98 = num109;
																							if (flag)
																							{
																								num111 = 0;
																								goto IL_1c08;
																							}
																							num71 = -714086487;
																							continue;
																							IL_1c08:
																							num88 = num111;
																							num71 = -696587106;
																							continue;
																						}
																						break;
																					}
																				}
																			}
																			}
																			goto IL_183c;
																			IL_185f:
																			if (num58 < num112)
																			{
																				goto case 8u;
																			}
																			num62 = -876140810;
																			goto IL_1841;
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
												}
												break;
											}
											goto IL_0b51;
											IL_0b78:
											if (num26 >= 1)
											{
												goto case 3u;
											}
											num28 = -145130808;
											goto IL_0b56;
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
				}
				break;
			}
		}
	}

	[CompilerGenerated]
	private void _RB(object P_0, EventArgs P_1)
	{
		_fg = (float)((DateTime.Now - _kK).TotalMilliseconds / Math.Max(600.0, (double)_qj - 800.0));
		while (true)
		{
			int num = 4209488;
			while (true)
			{
				uint num2;
				switch ((num2 = (uint)(num ^ 0x463240E)) % 4)
				{
				case 3u:
					break;
				case 2u:
					_Ng = (int)((long)(DateTime.Now - _kK).TotalMilliseconds / 42 % 60);
					num = (int)(num2 * 458291000) ^ -1020921309;
					continue;
				case 1u:
					if (_fg > 1f)
					{
						num = ((int)num2 * -1879728007) ^ 0x257BC0CF;
						continue;
					}
					goto IL_00c3;
				default:
					{
						_fg = 1f;
						goto IL_00c3;
					}
					IL_00c3:
					try
					{
						Invalidate();
						return;
					}
					catch
					{
						return;
					}
				}
				break;
			}
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	static _hm()
	{
		string[][] array = new string[3][]
		{
			new string[4]
			{
				_003CModule_003E._200F_206E_206D_206D_202D_200B_200F_200E_202C_200E_206D_202E_200D_202E_202B_206A_200C_200F_200E_202C_202D_206A_200B_200E_202E_206F_206C_200B_200C_206C_206D_202A_202C_200C_206F_202A_206D_206B_206F_202E<string>(451064030),
				_003CModule_003E._200F_202C_206C_200E_202D_206F_200E_206C_202C_202B_206A_206D_200E_200E_202B_202B_200D_206E_206B_206D_202E_200B_202E_200B_200E_202C_206D_206F_206A_200E_206A_202C_202C_206C_206C_202A_202B_202D_200B_206E_202E<string>(2123957022),
				_003CModule_003E._206F_206A_202A_200D_200E_206E_200C_200D_200C_202A_200C_206F_200D_202A_202E_202B_200E_206E_206A_206E_202A_206A_206D_206C_206D_202B_200E_200B_206A_202E_200B_206A_206D_206F_206B_206A_202C_200D_206A_206C_202E<string>(1319634074),
				_003CModule_003E._206F_206A_202A_200D_200E_206E_200C_200D_200C_202A_200C_206F_200D_202A_202E_202B_200E_206E_206A_206E_202A_206A_206D_206C_206D_202B_200E_200B_206A_202E_200B_206A_206D_206F_206B_206A_202C_200D_206A_206C_202E<string>(-785121057)
			},
			new string[4]
			{
				_003CModule_003E._206F_206A_202A_200D_200E_206E_200C_200D_200C_202A_200C_206F_200D_202A_202E_202B_200E_206E_206A_206E_202A_206A_206D_206C_206D_202B_200E_200B_206A_202E_200B_206A_206D_206F_206B_206A_202C_200D_206A_206C_202E<string>(1705163788),
				_003CModule_003E._206C_206E_206A_206E_206C_202C_206F_206D_202B_202A_200C_206C_200B_206C_202E_200E_202E_202B_206C_206F_200B_200D_202D_200D_206F_200B_200D_206C_206D_206E_202B_206C_206A_200F_202A_200E_206D_206E_202D_200F_202E<string>(-370137405),
				_003CModule_003E._206C_206E_206A_206E_206C_202C_206F_206D_202B_202A_200C_206C_200B_206C_202E_200E_202E_202B_206C_206F_200B_200D_202D_200D_206F_200B_200D_206C_206D_206E_202B_206C_206A_200F_202A_200E_206D_206E_202D_200F_202E<string>(-115906062),
				_003CModule_003E._202D_200C_206E_202C_200D_200E_206F_200B_202A_206B_202E_206B_206A_200F_206E_206F_202E_200D_206C_206B_200F_200E_206A_202B_200B_206A_206F_206B_200F_206C_200D_206B_202C_200B_206C_206C_202D_202E_200C_200C_202E<string>(858018920)
			},
			null
		};
		while (true)
		{
			int num = 100845702;
			while (true)
			{
				uint num2;
				switch ((num2 = (uint)(num ^ 0x324BA360)) % 8)
				{
				case 2u:
					break;
				case 6u:
					array[2] = new string[4]
					{
						_003CModule_003E._200F_206E_206D_206D_202D_200B_200F_200E_202C_200E_206D_202E_200D_202E_202B_206A_200C_200F_200E_202C_202D_206A_200B_200E_202E_206F_206C_200B_200C_206C_206D_202A_202C_200C_206F_202A_206D_206B_206F_202E<string>(2024393541),
						_003CModule_003E._206F_206A_202A_200D_200E_206E_200C_200D_200C_202A_200C_206F_200D_202A_202E_202B_200E_206E_206A_206E_202A_206A_206D_206C_206D_202B_200E_200B_206A_202E_200B_206A_206D_206F_206B_206A_202C_200D_206A_206C_202E<string>(1009122530),
						_003CModule_003E._206C_206E_206A_206E_206C_202C_206F_206D_202B_202A_200C_206C_200B_206C_202E_200E_202E_202B_206C_206F_200B_200D_202D_200D_206F_200B_200D_206C_206D_206E_202B_206C_206A_200F_202A_200E_206D_206E_202D_200F_202E<string>(860088568),
						_003CModule_003E._206C_206E_206A_206E_206C_202C_206F_206D_202B_202A_200C_206C_200B_206C_202E_200E_202E_202B_206C_206F_200B_200D_202D_200D_206F_200B_200D_206C_206D_206E_202B_206C_206A_200F_202A_200E_206D_206E_202D_200F_202E<string>(1152886957)
					};
					num = 1444409767;
					continue;
				case 4u:
					_UK = new int[12]
					{
						0, 1, 2, 2, 1, 0, -1, -2, -2, -1,
						0, 1
					};
					num = (int)(num2 * 44428498) ^ -1276096397;
					continue;
				case 0u:
					_sI = new int[12]
					{
						0, 1, 2, 3, 2, 1, 0, -1, -2, -3,
						-2, -1
					};
					num = ((int)num2 * -73777955) ^ 0x7E5DEF3C;
					continue;
				case 7u:
					_fd = array;
					num = (int)(num2 * 204778224) ^ -1603164695;
					continue;
				case 1u:
					_Ef = _pH(DateTime.Now);
					num = (int)((num2 * 1701791311) ^ 0x7FBEF837);
					continue;
				case 3u:
					_He = new int[16]
					{
						0, 0, 0, 1, 1, 0, 0, 0, 2, 2,
						0, 0, 0, 0, 0, 0
					};
					num = ((int)num2 * -1003222149) ^ 0x150AF1C4;
					continue;
				default:
					_Se = new int[12]
					{
						-1, 0, 0, 1, 1, 0, -1, 0, 0, 1,
						1, 0
					};
					return;
				}
				break;
			}
		}
	}

	static string _200B_206A_206E_200F_206B_206E_200D_206A_206A_206D_200B_202D_206E_206C_202D_200F_206B_202D_202A_200C_202D_206B_202C_202C_206F_202C_202B_202A_202B_202A_202E_200E_200C_206B_200D_206C_202A_206E_200D_206D_202E(string P_0)
	{
		return Environment.GetEnvironmentVariable(P_0);
	}

	static bool _206B_202C_200C_200F_202A_202A_200D_202E_200F_206D_202A_206B_202D_206D_202C_202C_202E_202C_202E_202E_206C_206C_200D_202A_202E_206A_202B_202D_202B_200B_202C_200F_200C_202D_202A_206C_200C_202D_200F_206E_202E(string P_0)
	{
		return string.IsNullOrEmpty(P_0);
	}

	static string _200E_206B_202A_200F_202D_200C_202D_202B_202A_200D_200D_206F_200B_200F_202E_206C_206B_202A_200D_206F_200E_206A_202D_206D_202D_206F_206B_206A_202C_206E_206A_206C_202D_200D_202B_206A_202A_206C_202D_200D_202E(string P_0)
	{
		return P_0.Trim();
	}

	static string _202C_206B_206F_200C_202D_202A_206C_206B_202E_206A_206A_206F_202A_206A_202D_202B_200C_200F_202D_200E_202D_206E_206C_202B_206D_206D_202D_206A_200E_202B_206C_206E_200D_206A_202C_206F_200E_206B_206C_202D_202E(string P_0)
	{
		return P_0.ToLowerInvariant();
	}

	static ChineseLunisolarCalendar _206E_200E_202C_200B_200C_206B_202D_200F_200F_206B_206D_206D_200D_202A_200C_200E_200C_206F_200F_206D_202A_200E_200C_202A_206A_202A_202B_206B_206D_202C_202B_202A_206A_202C_206D_200B_200D_206B_202C_200D_202E()
	{
		return new ChineseLunisolarCalendar();
	}

	static int _206F_202B_202B_206D_202D_206A_200D_202D_202B_202C_206D_206A_200E_200D_202B_206C_200D_200C_202D_200C_202E_202B_206F_206A_206B_202E_200C_202B_200E_206A_200F_200B_200D_202D_206D_200D_200D_200E_206F_206B_202E(Calendar P_0, DateTime P_1)
	{
		return P_0.GetMonth(P_1);
	}

	static int _200D_202B_202A_206E_202A_206E_206B_200B_206C_206C_206C_206D_206E_202B_206A_206A_202C_200C_206C_206D_206F_202A_202B_200D_206D_200C_200E_200E_200D_202C_200B_200E_206B_200E_200D_200C_206E_200F_200B_200F_202E(Calendar P_0, DateTime P_1)
	{
		return P_0.GetDayOfMonth(P_1);
	}

	static System.Windows.Forms.Timer _206B_206B_202A_206D_200D_200E_200D_200D_206F_202C_200F_206A_206C_202B_200C_206D_206E_202C_200B_200F_200D_202C_206C_200D_202A_200E_206B_202D_200C_202B_202B_202E_202D_206C_200D_206C_202B_206C_202E_200D_202E()
	{
		return new System.Windows.Forms.Timer();
	}

	static void _202C_202A_202B_206C_202D_206B_206D_202E_206D_202D_200D_200D_206E_200B_202D_200C_200D_206B_202C_206C_206C_200F_200D_206B_206E_202E_206E_206E_206E_202E_202B_200F_202E_200F_200C_202D_206A_202A_202B_202C_202E(Form P_0, FormBorderStyle P_1)
	{
		P_0.FormBorderStyle = P_1;
	}

	static void _200D_200C_206F_202C_200D_200D_200F_202A_202B_206E_202D_202E_202D_206A_206C_202E_206A_202B_206B_202D_206C_202C_200F_200F_202E_206C_206B_202B_206D_200B_206E_202D_200C_206D_206A_200B_200F_200E_202C_206A_202E(Form P_0, FormStartPosition P_1)
	{
		P_0.StartPosition = P_1;
	}

	static void _202A_202C_200D_206E_200E_202E_202C_202C_206F_206F_206D_202C_206F_200C_202D_206D_200F_200B_202B_206F_202D_200B_202C_206F_200F_200F_202C_200F_202C_200D_202D_206D_200F_206A_200F_206E_206A_200E_206E_202C_202E(Form P_0, bool P_1)
	{
		P_0.ShowInTaskbar = P_1;
	}

	static void _200D_200F_202D_200D_206E_206B_202C_206E_206B_206E_206E_200F_206D_206C_200C_206F_202C_206B_200E_200D_206D_206A_202D_200C_206D_200F_200F_206E_202E_200E_200F_206B_202D_206A_202A_202E_202E_206A_200F_206C_202E(Control P_0, Color P_1)
	{
		P_0.BackColor = P_1;
	}

	static void _200B_206B_202E_202A_206E_200F_206C_200C_200D_202C_206E_200B_206D_200C_206C_200C_202A_200F_206D_206D_202D_200E_206C_202E_206B_206A_200B_206F_206A_202A_202E_202E_200F_202B_200C_200F_206F_202E_202D_206B_202E(Form P_0, Size P_1)
	{
		P_0.ClientSize = P_1;
	}

	static int _206C_202A_200E_206C_200F_202B_206B_202C_206B_202A_206D_200B_206F_202D_200B_202C_200D_206F_200B_200F_202D_202A_200E_200D_206B_206E_206B_200B_200D_200C_206E_202B_206C_206C_200E_200B_206F_200F_206C_200C_202E(Control P_0)
	{
		return P_0.Width;
	}

	static int _206D_206C_206B_202C_200E_206B_206A_200E_200F_200D_206A_202E_200E_206C_206D_202C_202B_206C_206D_206B_202A_202C_206C_202C_206D_206A_200D_206A_202E_202B_206E_206C_202D_200B_202A_202D_202E_200F_202B_206C_202E(Control P_0)
	{
		return P_0.Height;
	}

	static Region _202E_202C_202E_200D_206C_206C_202D_206B_200B_206A_202C_206D_202C_206C_200C_200F_206F_200E_206D_202B_202A_202B_202E_206D_200C_200D_202A_202B_202D_202C_202C_202E_200C_200C_206D_206F_206E_206C_200F_200F_202E(GraphicsPath P_0)
	{
		return new Region(P_0);
	}

	static void _202B_202A_206B_202C_206C_200B_202E_202E_202A_202C_200C_206D_206D_202D_206B_206D_202B_206B_206F_200C_202A_206A_206B_206C_202D_206F_202D_202E_202D_206C_202E_202B_202A_200B_202C_200E_206D_202E_200D_206E_202E(Control P_0, Region P_1)
	{
		P_0.Region = P_1;
	}

	static void _202A_202C_206E_200C_206B_206D_200D_202C_200C_206E_202A_200D_200C_202D_206D_200F_202A_202D_202E_202B_206B_206E_200E_200B_202A_200B_202A_206C_202B_200E_202E_206E_206C_206C_206B_206D_202D_206D_206A_200D_202E(System.Windows.Forms.Timer P_0, int P_1)
	{
		P_0.Interval = P_1;
	}

	static void _206A_202A_200B_202C_202E_200C_206C_200E_200F_202B_202B_202C_206E_206F_206C_202B_206F_206E_202C_200B_206D_206D_206A_206D_206C_200F_200E_202C_200F_202E_206A_206D_202B_206C_202E_202B_200E_202C_206D_202B_202E(System.Windows.Forms.Timer P_0, EventHandler P_1)
	{
		P_0.Tick += P_1;
	}

	static int _200F_206B_200E_202D_202C_200D_202B_200B_206B_202A_200F_206C_206A_206E_206B_200B_200C_202D_200E_200D_200F_200E_206C_206D_202B_206C_200B_206C_200F_206D_200D_206C_202E_206C_202C_206D_206F_202C_200F_200E_202E(CreateParams P_0)
	{
		return P_0.ClassStyle;
	}

	static void _200F_206D_206F_202D_202E_200F_202D_200B_200B_202C_202E_202E_206A_200C_206D_200C_206B_206B_200E_200B_206A_202E_206B_202B_202E_200E_200F_206C_200B_206F_206C_206C_202A_200E_206F_202B_202B_200B_206C_200C_202E(CreateParams P_0, int P_1)
	{
		P_0.ClassStyle = P_1;
	}

	static void _200C_202D_202E_202A_200E_202C_200E_206D_206F_202A_206D_200F_200D_200B_200C_206F_206A_206B_202B_202A_206C_200B_202D_206E_206A_202D_202B_206B_202B_200E_202E_200E_202C_206B_206C_200E_206E_200F_200D_206B_202E(System.Windows.Forms.Timer P_0)
	{
		P_0.Start();
	}

	static void _202B_200B_200C_206D_206D_202D_206F_206C_206D_206D_202D_202A_206B_200B_206C_200F_206C_200C_200D_202D_206E_206A_206D_206E_202C_206D_206B_202A_206B_202A_206F_202E_206E_202A_200E_200D_206E_206E_206E_206F_202E(System.Windows.Forms.Timer P_0)
	{
		P_0.Stop();
	}

	static void _202A_200D_206D_200B_206B_206D_202D_206C_206F_202B_202C_206D_200D_206C_200B_206F_202C_202E_206E_206A_206F_200D_202A_206B_206A_206F_206F_200D_202C_202B_202C_202C_200F_200D_202C_206C_206F_202B_202B_200F_202E(Form P_0, double P_1)
	{
		P_0.Opacity = P_1;
	}

	static void _200E_202D_202E_206F_200C_206C_200B_202D_202B_202B_202C_200E_206C_206D_202A_200F_200B_206A_200F_206A_202E_200B_200D_202A_206F_202E_202A_202C_206B_206D_202A_206B_206F_202B_206B_200F_206A_200B_200F_200F_202E()
	{
		Application.DoEvents();
	}

	static void _206A_202B_202B_202C_206F_200C_200B_200E_200B_206A_200E_206A_206D_202A_206A_202E_200C_200B_202B_200B_200F_206A_202A_200B_200E_200D_200E_200B_202C_206D_200D_206E_202E_206D_202E_202B_206C_206A_200E_200F_202E(int P_0)
	{
		Thread.Sleep(P_0);
	}

	static void _200F_206C_200B_200E_202D_206C_206D_206F_202E_200B_206A_206B_206A_206A_200F_200E_202B_202E_202B_206E_206F_206D_206B_202B_202B_200C_206D_206E_202D_202B_202E_206B_202C_200C_202E_202E_206D_202D_200C_202A_202E(Form P_0)
	{
		P_0.Close();
	}

	static void _206C_206B_200B_206E_202E_202B_206D_200C_200C_200D_206C_202B_206E_202B_206C_200F_206D_202D_200C_206C_202A_202B_200B_206C_202B_206B_202C_206B_202B_206D_202E_206B_200D_206E_202D_206A_202A_206D_206C_202E_202E(Graphics P_0, Brush P_1, GraphicsPath P_2)
	{
		P_0.FillPath(P_1, P_2);
	}

	static void _206A_202E_200E_206C_202D_202C_206D_206E_200B_200C_200B_202A_206D_206B_200E_200F_202D_202D_200C_202D_202E_206D_200B_206A_202D_202C_206A_202B_202B_202B_202A_202B_202C_202E_202C_200F_206D_200B_206D_202E(IDisposable P_0)
	{
		P_0.Dispose();
	}

	static Pen _200F_206C_206E_202E_202E_200D_206C_200C_206C_200C_202B_206A_200E_200B_200F_206D_200C_202E_206A_200D_200B_202E_202C_206C_200D_206A_202B_202D_202D_206F_206B_202C_206C_200D_200B_200E_206D_206C_206A_202E_202E(Color P_0, float P_1)
	{
		return new Pen(P_0, P_1);
	}

	static void _200F_200B_206E_206E_206D_200C_206A_200C_202E_200D_206C_202A_206A_200E_200B_202E_206B_206F_202A_202C_200D_200D_206D_206B_200C_206C_206F_200F_202E_200D_206C_200B_200D_202A_202E_200C_206D_206E_200C_206C_202E(Graphics P_0, Pen P_1, GraphicsPath P_2)
	{
		P_0.DrawPath(P_1, P_2);
	}

	static SolidBrush _202C_206B_206D_206C_206D_200F_206E_206A_206C_200B_202A_202A_206A_206B_202D_206A_202A_200B_202C_202E_200C_206A_202B_200E_200E_200E_206B_200E_202C_206E_206D_202C_202B_206B_206B_206A_206E_202B_202B_202A_202E(Color P_0)
	{
		return new SolidBrush(P_0);
	}

	static void _206E_202C_206C_206B_200C_206A_206D_200F_206F_206A_200B_206B_206C_200E_206A_202A_206C_200E_206E_202C_200B_202D_202E_200E_202E_206B_206B_206F_200E_200B_202E_200D_206A_206E_206A_202A_200F_200F_200D_206F_202E(Graphics P_0, Brush P_1, int P_2, int P_3, int P_4, int P_5)
	{
		P_0.FillRectangle(P_1, P_2, P_3, P_4, P_5);
	}

	static Type _206A_200C_202D_206E_202C_200F_206E_202C_200F_206F_200C_202A_202B_206F_202E_202C_202B_202B_206E_206B_200C_202A_206C_202D_206C_206F_200F_200C_200F_206A_206D_206A_200C_200E_202D_202D_206F_206D_202E_206C_202E(RuntimeTypeHandle P_0)
	{
		return Type.GetTypeFromHandle(P_0);
	}

	static Assembly _200C_206C_200C_202A_206E_200D_206C_206A_206E_206C_200C_202A_200C_202E_206C_206B_206B_202C_206D_206D_200F_202C_206C_202A_200C_202C_200B_206F_206C_202D_202B_202A_200C_202C_206E_206E_206A_200E_206E_202C_202E(Type P_0)
	{
		return P_0.Assembly;
	}

	static Stream _202C_200B_202D_200E_206B_200E_200F_200D_202A_206A_200C_206D_200E_200F_200C_202A_206D_202A_202C_206C_200E_200E_200F_202B_202D_202A_202E_206F_200D_200E_200E_202A_202B_200E_206D_200C_202A_200F_202A_200F_202E(Assembly P_0, string P_1)
	{
		return P_0.GetManifestResourceStream(P_1);
	}

	static long _206B_206C_200C_202E_206E_202A_202A_206C_206A_202A_206D_200D_206D_200C_200F_202D_202B_202D_206A_202E_206F_202C_200F_202D_202B_206C_200E_202C_202B_200C_200F_200F_202B_206D_202A_200B_202E_200F_206F_202C_202E(Stream P_0)
	{
		return P_0.Length;
	}

	static int _202B_202B_200C_206E_200D_202C_200B_202E_202B_206C_202A_206D_200E_206B_202D_202B_200C_206D_202E_206F_206B_202E_206C_206A_200E_206B_200C_206F_200C_206F_206A_206A_206B_200D_206A_206E_202C_206B_206D_206F_202E(Stream P_0, byte[] P_1, int P_2, int P_3)
	{
		return P_0.Read(P_1, P_2, P_3);
	}

	static MemoryStream _202C_200D_200B_206E_206C_200E_202C_200D_206A_202B_206E_202D_206D_206A_206A_202D_202B_200C_206F_206E_206F_206E_206D_200B_202E_202C_202B_200E_206F_206E_206E_200F_202A_200E_206F_202D_200E_202D_202B_202D_202E(byte[] P_0, int P_1, int P_2)
	{
		return new MemoryStream(P_0, P_1, P_2);
	}

	static Image _206B_200F_202A_202A_206D_206D_202A_206F_206F_206B_200D_200B_200E_206A_202A_200E_206D_206C_202D_202E_200F_206D_202B_200F_206F_202A_200B_206A_200E_206B_202C_206F_200E_206B_202A_206E_206E_202A_200F_206B_202E(Stream P_0)
	{
		return Image.FromStream(P_0);
	}

	static Graphics _206D_202E_206A_202B_200E_206A_200D_202C_202C_206E_200C_202D_202E_200C_202A_200C_206C_200B_202C_206A_200B_206E_200C_206F_202E_200D_200C_200F_206A_202E_206A_200C_202E_202A_206C_200B_206B_206E_206E_206E_202E(PaintEventArgs P_0)
	{
		return P_0.Graphics;
	}

	static void _200B_200F_200C_200F_206D_206F_202E_206F_202B_202C_200E_206E_200B_200B_206C_206A_200E_200C_202A_202C_202E_202C_202A_206F_202E_200E_202C_202D_202A_202A_200B_206E_200B_206C_200D_202E_200B_200F_206B_206A_202E(Graphics P_0, SmoothingMode P_1)
	{
		P_0.SmoothingMode = P_1;
	}

	static void _200E_206B_202B_202A_206E_202D_200E_200D_206D_202C_206F_200F_206D_200D_206D_206B_206A_206A_200E_202C_206E_200B_206A_202D_202A_202C_200B_206D_200B_200E_206D_200B_206F_206C_200F_206B_202E_200E_200D_202E_202E(Graphics P_0, TextRenderingHint P_1)
	{
		P_0.TextRenderingHint = P_1;
	}

	static void _206C_200B_202C_206B_200B_202C_206A_206C_202C_202D_202B_200C_202E_202E_206E_206D_206A_202A_200E_206B_206E_206D_206A_200B_202D_200D_200C_200D_202C_206B_202D_200B_202D_200E_200E_206E_202E_206C_206F_202A_202E(Graphics P_0, InterpolationMode P_1)
	{
		P_0.InterpolationMode = P_1;
	}

	static void _206C_200E_206A_206F_200E_202D_206B_206D_206A_200E_200F_200D_202B_206A_202E_202A_200F_206C_200C_202C_202A_202E_200B_202A_200E_206D_206C_202D_206A_206C_202A_206C_206E_202C_206A_206F_202E_200E_206A_202B_202E(Graphics P_0, PixelOffsetMode P_1)
	{
		P_0.PixelOffsetMode = P_1;
	}

	static Size _206C_202A_200B_200D_206E_202A_202C_200B_202E_200C_202C_206D_200C_206B_200D_206C_206F_206D_200D_206A_206F_202C_206C_200C_206E_200F_206B_200B_202E_206C_206B_206C_206E_206C_206E_206A_206B_200F_206B_206D_202E(Form P_0)
	{
		return P_0.ClientSize;
	}

	static double _202D_206D_206E_206B_206E_206E_200B_206B_202D_206E_202B_206E_202B_202B_200B_206B_202B_200E_202B_202E_206D_206D_206C_206A_200C_206E_202D_206B_202A_206C_206C_202A_206F_200D_202E_202E_206D_202D_202B_206F_202E(double P_0)
	{
		return Math.Cos(P_0);
	}

	static double _206B_202C_202B_200D_206F_202E_206C_200F_200F_206F_202C_206A_202B_206C_200D_200D_200E_200E_200F_202C_206A_206B_202E_202E_206F_206D_200C_202A_202E_202E_202C_202C_200D_206C_202B_200C_200B_206E_202E_202B_202E(double P_0)
	{
		return Math.Sin(P_0);
	}

	static void _202C_200F_206C_200B_202B_206D_200F_200C_202C_202B_202D_206A_202D_200D_202E_202E_202D_206A_206A_200F_206F_206A_200E_202A_206A_202C_202E_206B_206F_202E_200D_206F_200E_202B_200C_200F_202E_202B_202A_200C_202E(Graphics P_0, Image P_1, float P_2, float P_3, float P_4, float P_5)
	{
		P_0.DrawImage(P_1, P_2, P_3, P_4, P_5);
	}

	static LinearGradientBrush _206D_200C_202B_206A_202C_200E_206E_202A_206B_200D_202B_206E_206B_202C_200C_206B_206E_206B_200F_202E_202D_200D_202A_206F_206B_206E_206A_200C_200B_202C_202B_202E_202C_200C_200B_200E_202D_200D_200E_206D_202E(Rectangle P_0, Color P_1, Color P_2, LinearGradientMode P_3)
	{
		return new LinearGradientBrush(P_0, P_1, P_2, P_3);
	}

	static void _202C_206F_200D_202B_206A_206B_202E_200D_206C_202B_200B_202A_200E_206F_200D_202D_202D_200B_200F_206A_200D_200B_200F_202D_206B_200E_202D_200E_206D_206A_206E_206E_200B_200E_206C_202E_206A_206C_200D_202E_202E(Graphics P_0, Brush P_1, Rectangle P_2)
	{
		P_0.FillRectangle(P_1, P_2);
	}

	static Font _206E_202A_206F_202C_202D_202D_202C_206D_200F_206D_200D_206B_200C_206F_206A_206B_206B_200B_200F_200F_200D_206E_202B_200E_202A_200F_202B_202C_200D_200F_202E_200D_200B_206E_200D_202C_200C_200E_202A_202E_202E(string P_0, float P_1, FontStyle P_2)
	{
		return new Font(P_0, P_1, P_2);
	}

	static Font _202A_206D_206A_206C_202E_206A_206F_202C_202A_202B_200D_206D_206D_202B_202C_206D_200B_202D_202C_202A_202E_206E_200F_200C_202C_200C_206F_206C_200D_200D_206C_200C_206E_206D_200B_200F_202B_200D_200D_206F_202E(string P_0, float P_1)
	{
		return new Font(P_0, P_1);
	}

	static void _200C_200D_206B_202C_202C_202A_206C_206E_206D_200F_202B_200B_202A_206F_200C_200C_200E_206C_202A_200E_200F_200D_202B_206B_206E_202A_206B_202E_200F_200F_202E_206D_200F_202A_202C_206F_206A_200B_202C_202C_202E(Graphics P_0, string P_1, Font P_2, Brush P_3, RectangleF P_4)
	{
		P_0.DrawString(P_1, P_2, P_3, P_4);
	}

	static StringFormat _202D_200E_202C_206A_202B_202C_206F_200C_202B_202B_202B_202E_206D_206F_206A_200D_200B_206E_200E_202D_202B_200F_202C_206C_202E_200C_202D_200F_206E_200F_202E_202E_202E_206E_206E_206F_200B_202E_206E_206D_202E()
	{
		return new StringFormat();
	}

	static void _200D_206E_202D_200F_200F_202A_200C_206B_206F_206F_202D_206C_202B_202E_200E_202B_206F_200C_206D_202E_202E_202E_202E_200F_206E_206F_206B_202C_200B_206A_200E_202C_202C_200E_206A_206C_202B_206B_200C_200D_202E(StringFormat P_0, StringAlignment P_1)
	{
		P_0.Alignment = P_1;
	}

	static void _202A_202C_202A_202D_206C_200F_200F_202B_206D_206D_206D_206F_206E_200B_206D_206D_200B_202E_206E_206F_200B_202B_206C_202D_200F_200B_202E_206D_202B_206C_200B_206A_206D_206E_202B_202A_200E_206A_200C_202B_202E(StringFormat P_0, StringAlignment P_1)
	{
		P_0.LineAlignment = P_1;
	}

	static void _202A_206A_202A_200B_202D_202A_206F_206B_202B_202A_206F_206A_202B_206B_200B_200E_200F_206D_200B_202C_202A_202D_206D_206E_200C_200F_202B_200B_202B_206A_200D_200F_202E_206A_206D_202D_206C_200B_206D_206F_202E(Graphics P_0, string P_1, Font P_2, Brush P_3, RectangleF P_4, StringFormat P_5)
	{
		P_0.DrawString(P_1, P_2, P_3, P_4, P_5);
	}

	static void _206C_202A_200B_200C_206E_206F_200F_202E_206A_200B_200B_200D_206B_200D_202E_200B_206B_200C_206B_200C_202D_206B_202B_206E_200E_206C_200F_202B_202C_206E_206E_200B_206A_200F_206E_202D_202D_206F_206A_206B_202E(Graphics P_0, Pen P_1, int P_2, int P_3, int P_4, int P_5)
	{
		P_0.DrawLine(P_1, P_2, P_3, P_4, P_5);
	}

	static void _200E_200E_206D_206E_202A_202E_200B_202B_206D_200D_202D_206E_202B_206C_206B_200E_200C_206C_206E_200E_200C_206B_206B_206D_202D_206B_200B_206C_206D_200C_202A_202C_200E_202B_206D_202B_206E_206B_200D_206B_202E(Graphics P_0, string P_1, Font P_2, Brush P_3, float P_4, float P_5)
	{
		P_0.DrawString(P_1, P_2, P_3, P_4, P_5);
	}

	static double _206F_200D_206D_200B_200D_200F_200E_206A_200B_202D_200B_202E_202B_206B_200C_206B_202C_206E_206D_202B_202D_200B_202A_200F_206C_206D_200F_200B_202E_202C_202C_202B_200D_202A_200D_202D_202B_200C_200C_206E_202E(double P_0, double P_1)
	{
		return Math.Max(P_0, P_1);
	}

	static double _206A_206C_206E_200F_206F_206B_202D_200B_206F_206E_200C_206F_206C_200E_202E_206C_206C_206E_200E_206B_202C_206F_202B_200B_200B_202D_200E_202C_202D_206A_206B_202C_202C_202D_202D_200B_206E_200B_206F_206D_202E(double P_0, double P_1)
	{
		return Math.Min(P_0, P_1);
	}

	static double _200C_200D_206C_200B_206F_200E_206D_202A_202E_206F_202C_206C_202D_202D_202A_202A_200B_202D_202D_206A_206E_206B_206F_200C_202D_206E_206B_200B_200D_206C_206A_200C_200E_200E_206B_206E_202A_202E_202A_206E_202E(double P_0, double P_1)
	{
		return Math.Pow(P_0, P_1);
	}

	static double _200F_206F_202C_202E_200B_202A_200C_202E_200B_206C_202E_206E_202C_202D_202D_200D_202D_206E_200B_206D_202A_200B_206A_206B_202B_202D_202D_200E_206A_202D_200D_206D_206E_200E_202C_206F_200F_200B_202E_202A_202E(double P_0)
	{
		return Math.Round(P_0);
	}

	static void _206D_206F_206A_202D_206F_206A_200D_202A_202B_206B_200B_202B_200D_206C_200F_206E_202C_200F_200B_200F_206F_200E_206D_200D_202B_200E_206C_200B_206F_206B_200B_202B_202E_202D_206E_202A_202D_206A_206F_206D_202E(StringFormat P_0, StringFormatFlags P_1)
	{
		P_0.FormatFlags = P_1;
	}

	static int _206E_202D_206E_200C_202D_200B_206A_202B_206B_206C_206E_206C_200B_202A_200C_200C_206E_202C_206B_206E_202E_206F_200E_202D_202B_206F_200D_206E_200D_200D_206F_200E_202B_200C_202B_202A_200B_206D_200B_206F_202E(Font P_0)
	{
		return P_0.Height;
	}

	static int _206C_202C_206C_200B_200B_200D_206E_202C_202A_206E_206F_200E_206F_202C_202E_206C_202B_200E_202A_206A_206C_206C_202B_202D_206B_206B_206B_202B_206A_206B_202A_202B_200C_206D_202A_200D_200D_202D_202D_202E(int P_0, int P_1)
	{
		return Math.Max(P_0, P_1);
	}

	static SizeF _202E_202E_202E_206B_202E_206B_202D_200E_200C_202A_206A_202D_200E_200D_202B_200B_206A_206D_206B_200E_200C_206B_206A_200E_200B_200F_206F_200B_206A_206C_206B_206A_202B_206C_202A_202C_202B_200F_200E_200C_202E(Graphics P_0, string P_1, Font P_2)
	{
		return P_0.MeasureString(P_1, P_2);
	}

	static double _206D_200B_202B_206B_200C_200C_200B_206B_202D_200B_200E_200F_206F_206E_206F_202E_200D_206F_202E_200F_206B_202A_200F_202D_202B_206E_200E_206B_206B_206F_206A_206E_200F_202E_206D_202B_206D_200B_206E_200C_202E(double P_0)
	{
		return Math.Floor(P_0);
	}

	static string _206B_202B_202A_206C_200D_200E_200F_206E_206C_206E_206A_200E_202E_206E_202D_202E_200C_206D_206F_206D_200B_206B_202A_200B_206E_202A_206C_200E_206E_206D_206F_206F_200F_206C_206B_202C_206E_200B_206B_200D_202E(object P_0, object P_1, object P_2)
	{
		return string.Concat(P_0, P_1, P_2);
	}

	static string _206E_206C_202A_202D_206C_206B_206F_202B_200D_200B_200C_200D_202A_202B_206D_206D_200D_200D_206D_206A_200D_200F_200E_202E_202E_202A_206E_200C_200C_206E_206A_202E_200D_206A_206D_202C_202B_200B_200B_200E_202E(string P_0, string P_1)
	{
		return P_0 + P_1;
	}

	static void _206B_202E_200B_202C_206C_206E_202D_202C_202A_206B_202A_202A_200C_202C_200C_206A_206B_206D_202E_206F_206C_202C_202D_200F_206C_200B_200C_206A_200E_200E_206C_200C_200F_202D_202A_202D_206D_200F_206B_206C_202E(Graphics P_0, Brush P_1, float P_2, float P_3, float P_4, float P_5)
	{
		P_0.FillEllipse(P_1, P_2, P_3, P_4, P_5);
	}

	static void _206E_202E_200C_206C_202C_206F_206A_200F_206B_202C_206B_206C_200F_200E_200B_206E_206F_202B_202C_206D_206C_200E_206D_202B_202E_202B_206D_202A_200E_200C_206D_200B_200E_202B_200F_202A_200F_200E_200D_200E_202E(Graphics P_0, Brush P_1, float P_2, float P_3, float P_4, float P_5)
	{
		P_0.FillRectangle(P_1, P_2, P_3, P_4, P_5);
	}

	static void _206C_200D_206E_202B_206D_200E_200C_202B_200F_200C_206E_206D_200E_206A_200B_206C_206B_206B_206C_206C_200C_206A_200D_206A_200C_200F_200B_206A_202B_202A_206F_202C_200F_202E_206F_202A_200D_206C_202E_206D_202E(Control P_0)
	{
		P_0.Invalidate();
	}

	static void _202A_202D_206E_206D_200C_202E_202D_202D_200B_202E_202E_200E_202D_202D_202B_200E_206F_202D_202B_200C_202D_206F_206F_206B_200F_206A_202C_200E_206F_202D_202E_202C_206D_206C_200B_202C_206E_200B_200F_202E(Array P_0, RuntimeFieldHandle P_1)
	{
		RuntimeHelpers.InitializeArray(P_0, P_1);
	}
}
