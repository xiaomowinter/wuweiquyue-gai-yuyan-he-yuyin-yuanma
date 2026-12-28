using System;
using System.IO;
using System.Net;
using System.Runtime.CompilerServices;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;

internal static class _2m
{
	private static string _em;

	private static bool _uA;

	private static readonly object _6b = new object();

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static string _kl()
	{
		string result = default;
		try
		{
			string text = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), _003CModule_003E._202D_200C_206E_202C_200D_200E_206F_200B_202A_206B_202E_206B_206A_200F_206E_206F_202E_200D_206C_206B_200F_200E_206A_202B_200B_206A_206F_206B_200F_206C_200D_206B_202C_200B_206C_206C_202D_202E_200C_200C_202E<string>(-1010077296));
			while (true)
			{
				IL_0019:
				int num = 392268435;
				while (true)
				{
					uint num2;
					switch ((num2 = (uint)(num ^ 0x6F2A41F6)) % 5)
					{
					case 2u:
						break;
					default:
						goto end_IL_001e;
					case 3u:
						result = Path.Combine(text, _003CModule_003E._206F_206A_202A_200D_200E_206E_200C_200D_200C_202A_200C_206F_200D_202A_202E_202B_200E_206E_206A_206E_202A_206A_206D_206C_206D_202B_200E_200B_206A_202E_200B_206A_206D_206F_206B_206A_202C_200D_206A_206C_202E<string>(1114749038));
						num = 2127189087;
						continue;
					case 0u:
						Directory.CreateDirectory(text);
						num = ((int)num2 * -994468789) ^ -1536461722;
						continue;
					case 4u:
					{
						int num3;
						int num4;
						if (!Directory.Exists(text))
						{
							num3 = 1084890116;
							num4 = num3;
						}
						else
						{
							num3 = 1747531294;
							num4 = num3;
						}
						num = num3 ^ ((int)num2 * -1559232343);
						continue;
					}
					case 1u:
						goto end_IL_001e;
					}
					goto IL_0019;
					continue;
					end_IL_001e:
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

	private static void _lG()
	{
		if (_uA)
		{
			while (true)
			{
				uint num;
				switch ((num = 1328164729u) % 3)
				{
				case 2u:
					continue;
				case 1u:
					return;
				}
				break;
			}
		}
		bool lockTaken = false;
		object obj = default;
		try
		{
			Monitor.Enter(obj = _6b, ref lockTaken);
			if (_uA)
			{
				while (true)
				{
					uint num;
					switch ((num = 1624851745u) % 3)
					{
					case 2u:
						continue;
					case 1u:
						return;
					}
					break;
				}
			}
			_uA = true;
			try
			{
				string text = _kl();
				if (text == null)
				{
					return;
				}
				string text2 = default;
				while (true)
				{
					int num2 = -358436069;
					while (true)
					{
						uint num;
						switch ((num = (uint)(num2 ^ -138133728)) % 8)
						{
						case 4u:
							break;
						default:
							return;
						case 3u:
						{
							int num7;
							int num8;
							if (!File.Exists(text))
							{
								num7 = -30451344;
								num8 = num7;
							}
							else
							{
								num7 = -322031630;
								num8 = num7;
							}
							num2 = num7 ^ ((int)num * -1779103009);
							continue;
						}
						case 2u:
						{
							int num5;
							int num6;
							if (text2.Length < 8192)
							{
								num5 = 894448374;
								num6 = num5;
							}
							else
							{
								num5 = 1343756707;
								num6 = num5;
							}
							num2 = num5 ^ ((int)num * -797424713);
							continue;
						}
						case 1u:
						{
							int num9;
							int num10;
							if (text2 == null)
							{
								num9 = -1089848197;
								num10 = num9;
							}
							else
							{
								num9 = -681973168;
								num10 = num9;
							}
							num2 = num9 ^ (int)(num * 1322222542);
							continue;
						}
						case 7u:
							text2 = File.ReadAllText(text, Encoding.UTF8);
							num2 = (int)(num * 2017386697) ^ -959865154;
							continue;
						case 6u:
						{
							int num3;
							int num4;
							if (text2.Length <= 0)
							{
								num3 = 1756743191;
								num4 = num3;
							}
							else
							{
								num3 = 701056728;
								num4 = num3;
							}
							num2 = num3 ^ (int)(num * 894515055);
							continue;
						}
						case 0u:
							_em = text2;
							num2 = ((int)num * -447637993) ^ 0x347D7CB5;
							continue;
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
		finally
		{
			if (lockTaken)
			{
				while (true)
				{
					IL_01a7:
					int num11 = -1309079164;
					while (true)
					{
						uint num;
						switch ((num = (uint)(num11 ^ -138133728)) % 3)
						{
						case 0u:
							break;
						default:
							goto end_IL_01ac;
						case 1u:
							goto IL_01ca;
						case 2u:
							goto end_IL_01ac;
						}
						goto IL_01a7;
						IL_01ca:
						Monitor.Exit(obj);
						num11 = (int)((num * 1444738220) ^ 0x1F2A9A17);
						continue;
						end_IL_01ac:
						break;
					}
					break;
				}
			}
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static string _Vd(string P_0)
	{
		if (P_0 != null)
		{
			byte[] signature = default;
			RSACryptoServiceProvider rSACryptoServiceProvider = default;
			string value = default;
			string result = default;
			while (true)
			{
				int num = 1887939543;
				while (true)
				{
					uint num2;
					switch ((num2 = (uint)(num ^ 0x95CB22D)) % 4)
					{
					case 0u:
						break;
					case 2u:
					{
						int num3;
						int num4;
						if (P_0.Length < 20)
						{
							num3 = 1734894530;
							num4 = num3;
						}
						else
						{
							num3 = 1323996832;
							num4 = num3;
						}
						num = num3 ^ (int)(num2 * 698385337);
						continue;
					}
					case 3u:
						goto IL_004e;
					default:
						goto end_IL_0003;
					}
					break;
					IL_004e:
					if (P_0.Length > 20000)
					{
						num = (int)((num2 * 1180398550) ^ 0x1FAD0FF2);
						continue;
					}
					try
					{
						Match match = Regex.Match(P_0, _003CModule_003E._202D_200C_206E_202C_200D_200E_206F_200B_202A_206B_202E_206B_206A_200F_206E_206F_202E_200D_206C_206B_200F_200E_206A_202B_200B_206A_206F_206B_200F_206C_200D_206B_202C_200B_206C_206C_202D_202E_200C_200C_202E<string>(605352020));
						Match match2 = Regex.Match(P_0, _003CModule_003E._200F_206E_206D_206D_202D_200B_200F_200E_202C_200E_206D_202E_200D_202E_202B_206A_200C_200F_200E_202C_202D_206A_200B_200E_202E_206F_206C_200B_200C_206C_206D_202A_202C_200C_206F_202A_206D_206B_206F_202E<string>(1885359670));
						while (true)
						{
							IL_0093:
							int num5 = 1410671657;
							while (true)
							{
								switch ((num2 = (uint)(num5 ^ 0x95CB22D)) % 12)
								{
								case 10u:
									break;
								default:
									goto end_IL_0098;
								case 0u:
									goto end_IL_0098;
								case 7u:
									goto end_IL_0098;
								case 1u:
									signature = Convert.FromBase64String(match2.Groups[1].Value);
									rSACryptoServiceProvider = new RSACryptoServiceProvider();
									num5 = (int)((num2 * 1027103704) ^ 0x3FAA28B3);
									continue;
								case 4u:
								{
									int num7;
									int num8;
									if (!match2.Success)
									{
										num7 = 542619208;
										num8 = num7;
									}
									else
									{
										num7 = 248621612;
										num8 = num7;
									}
									num5 = num7 ^ (int)(num2 * 1810874296);
									continue;
								}
								case 8u:
								{
									int num9;
									int num10;
									if (match.Success)
									{
										num9 = 561399941;
										num10 = num9;
									}
									else
									{
										num9 = 1631614172;
										num10 = num9;
									}
									num5 = num9 ^ (int)(num2 * 1367144237);
									continue;
								}
								case 2u:
								{
									rSACryptoServiceProvider.FromXmlString(_003CModule_003E._206F_206A_202A_200D_200E_206E_200C_200D_200C_202A_200C_206F_200D_202A_202E_202B_200E_206E_206A_206E_202A_206A_206D_206C_206D_202B_200E_200B_206A_202E_200B_206A_206D_206F_206B_206A_202C_200D_206A_206C_202E<string>(-928259803));
									int num6;
									if (rSACryptoServiceProvider.VerifyData(Encoding.UTF8.GetBytes(value), _003CModule_003E._200F_206E_206D_206D_202D_200B_200F_200E_202C_200E_206D_202E_200D_202E_202B_206A_200C_200F_200E_202C_202D_206A_200B_200E_202E_206F_206C_200B_200C_206C_206D_202A_202C_200C_206F_202A_206D_206B_206F_202E<string>(-1095958318), signature))
									{
										num5 = 998360958;
										num6 = num5;
									}
									else
									{
										num5 = 425340967;
										num6 = num5;
									}
									continue;
								}
								case 5u:
									result = null;
									num5 = 135157850;
									continue;
								case 3u:
									result = Encoding.UTF8.GetString(Convert.FromBase64String(value));
									num5 = 996898198;
									continue;
								case 9u:
									value = match.Groups[1].Value;
									num5 = 2019830204;
									continue;
								case 6u:
									result = null;
									num5 = (int)(num2 * 184252752) ^ -1459737287;
									continue;
								case 11u:
									goto end_IL_0098;
								}
								goto IL_0093;
								continue;
								end_IL_0098:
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
				continue;
				end_IL_0003:
				break;
			}
		}
		return null;
	}

	public static void _Ub()
	{
		try
		{
			_lG();
			Thread thread = new Thread(_YG);
			thread.IsBackground = true;
			while (true)
			{
				int num = 1613517226;
				while (true)
				{
					uint num2;
					switch ((num2 = (uint)(num ^ 0x43BCA478)) % 3)
					{
					case 2u:
						break;
					default:
						return;
					case 1u:
						goto IL_0040;
					case 0u:
						return;
					}
					break;
					IL_0040:
					thread.Start();
					num = ((int)num2 * -227114117) ^ 0x5525FBE5;
				}
			}
		}
		catch
		{
		}
	}

	public static void _Il()
	{
		try
		{
			_YG();
		}
		catch
		{
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static void _YG()
	{
		try
		{
			try
			{
				_dj._m();
			}
			catch
			{
			}
			string requestUriString = _dj._uc() + _003CModule_003E._206C_206E_206A_206E_206C_202C_206F_206D_202B_202A_200C_206C_200B_206C_202E_200E_202E_202B_206C_206F_200B_200D_202D_200D_206F_200B_200D_206C_206D_206E_202B_206C_206A_200F_202A_200E_206D_206E_202D_200F_202E<string>(517495577);
			WebRequest webRequest = default;
			object obj2 = default;
			while (true)
			{
				int num = -1670037580;
				while (true)
				{
					uint num2;
					switch ((num2 = (uint)(num ^ -592339755)) % 4)
					{
					case 2u:
						break;
					case 1u:
						webRequest = WebRequest.Create(requestUriString);
						webRequest.Timeout = 4000;
						num = (int)((num2 * 1209846435) ^ 0x3F33C6AA);
						continue;
					case 0u:
						webRequest.Method = _003CModule_003E._206F_206A_202A_200D_200E_206E_200C_200D_200C_202A_200C_206F_200D_202A_202E_202B_200E_206E_206A_206E_202A_206A_206D_206C_206D_202B_200E_200B_206A_202E_200B_206A_206D_206F_206B_206A_202C_200D_206A_206C_202E<string>(1063613946);
						num = -1929694554;
						continue;
					default:
					{
						WebResponse response = webRequest.GetResponse();
						try
						{
							Stream responseStream = response.GetResponseStream();
							try
							{
								StreamReader streamReader = new StreamReader(responseStream, Encoding.UTF8);
								try
								{
									string text = streamReader.ReadToEnd();
									string text2 = _Vd(text);
									if (text2 == null)
									{
										return;
									}
									while (true)
									{
										int num3 = -954263911;
										while (true)
										{
											switch ((num2 = (uint)(num3 ^ -592339755)) % 7)
											{
											case 3u:
												break;
											case 2u:
											{
												int num7;
												int num8;
												if (text2.Length < 2)
												{
													num7 = 1866608679;
													num8 = num7;
												}
												else
												{
													num7 = 1721288567;
													num8 = num7;
												}
												num3 = num7 ^ (int)(num2 * 1874860120);
												continue;
											}
											case 0u:
												return;
											case 1u:
											{
												int num6;
												if (text2.IndexOf('{') >= 0)
												{
													num3 = -911983404;
													num6 = num3;
												}
												else
												{
													num3 = -564990295;
													num6 = num3;
												}
												continue;
											}
											case 5u:
												return;
											case 6u:
											{
												int num9;
												int num10;
												if (text2.Length > 8192)
												{
													num9 = -599147003;
													num10 = num9;
												}
												else
												{
													num9 = -1934460201;
													num10 = num9;
												}
												num3 = num9 ^ ((int)num2 * -1315329727);
												continue;
											}
											default:
											{
												bool lockTaken = false;
												try
												{
													Monitor.Enter(obj2 = _6b, ref lockTaken);
													_em = text2;
												}
												finally
												{
													if (lockTaken)
													{
														while (true)
														{
															IL_019f:
															int num4 = -635442433;
															while (true)
															{
																switch ((num2 = (uint)(num4 ^ -592339755)) % 3)
																{
																case 0u:
																	break;
																default:
																	goto end_IL_01a4;
																case 1u:
																	goto IL_01c2;
																case 2u:
																	goto end_IL_01a4;
																}
																goto IL_019f;
																IL_01c2:
																Monitor.Exit(obj2);
																num4 = ((int)num2 * -1657445849) ^ -1035203969;
																continue;
																end_IL_01a4:
																break;
															}
															break;
														}
													}
												}
												string text3 = _kl();
												if (text3 == null)
												{
													return;
												}
												while (true)
												{
													int num5 = -1415686731;
													while (true)
													{
														switch ((num2 = (uint)(num5 ^ -592339755)) % 3)
														{
														case 0u:
															break;
														default:
															return;
														case 1u:
															goto IL_0208;
														case 2u:
															return;
														}
														break;
														IL_0208:
														File.WriteAllText(text3, text2, new UTF8Encoding(encoderShouldEmitUTF8Identifier: false));
														num5 = ((int)num2 * -253003448) ^ 0x11FFC619;
													}
												}
											}
											}
											break;
										}
									}
								}
								finally
								{
									if (streamReader != null)
									{
										while (true)
										{
											IL_022d:
											int num11 = -1937009980;
											while (true)
											{
												switch ((num2 = (uint)(num11 ^ -592339755)) % 3)
												{
												case 0u:
													break;
												default:
													goto end_IL_0232;
												case 1u:
													goto IL_0250;
												case 2u:
													goto end_IL_0232;
												}
												goto IL_022d;
												IL_0250:
												((IDisposable)streamReader).Dispose();
												num11 = (int)((num2 * 1832137272) ^ 0x729DC6A4);
												continue;
												end_IL_0232:
												break;
											}
											break;
										}
									}
								}
							}
							finally
							{
								if (responseStream != null)
								{
									while (true)
									{
										IL_026d:
										int num12 = -380708874;
										while (true)
										{
											switch ((num2 = (uint)(num12 ^ -592339755)) % 3)
											{
											case 2u:
												break;
											default:
												goto end_IL_0272;
											case 1u:
												goto IL_0290;
											case 0u:
												goto end_IL_0272;
											}
											goto IL_026d;
											IL_0290:
											((IDisposable)responseStream).Dispose();
											num12 = (int)((num2 * 122883552) ^ 0x40092282);
											continue;
											end_IL_0272:
											break;
										}
										break;
									}
								}
							}
						}
						finally
						{
							if (response != null)
							{
								while (true)
								{
									IL_02ac:
									int num13 = -1318578630;
									while (true)
									{
										switch ((num2 = (uint)(num13 ^ -592339755)) % 3)
										{
										case 2u:
											break;
										default:
											goto end_IL_02b1;
										case 1u:
											goto IL_02cf;
										case 0u:
											goto end_IL_02b1;
										}
										goto IL_02ac;
										IL_02cf:
										((IDisposable)response).Dispose();
										num13 = (int)(num2 * 1836178314) ^ -1163467393;
										continue;
										end_IL_02b1:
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
		catch
		{
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static string _oL(string P_0, string P_1)
	{
		string result = default;
		try
		{
			_lG();
			string em = _em;
			char c = default;
			string text = default;
			while (true)
			{
				IL_000b:
				int num = 2131845132;
				while (true)
				{
					uint num2;
					string text2;
					switch ((num2 = (uint)(num ^ 0x11FD437C)) % 9)
					{
					case 0u:
						break;
					default:
						goto end_IL_0010;
					case 7u:
					{
						int num3;
						int num4;
						if (em != null)
						{
							num3 = -1745544239;
							num4 = num3;
						}
						else
						{
							num3 = -2111622851;
							num4 = num3;
						}
						num = num3 ^ ((int)num2 * -108899600);
						continue;
					}
					case 4u:
						c = '"';
						num = 1415265949;
						continue;
					case 6u:
						goto end_IL_0010;
					case 3u:
						text = c.ToString();
						num = (int)((num2 * 710616216) ^ 0x7DD8B4DF);
						continue;
					case 5u:
						result = P_1;
						num = (int)(num2 * 844936968) ^ -1090579771;
						continue;
					case 2u:
						text2 = P_1;
						goto IL_00cb;
					case 1u:
					{
						Match match = Regex.Match(em, text + Regex.Escape(P_0) + text + _003CModule_003E._202D_200C_206E_202C_200D_200E_206F_200B_202A_206B_202E_206B_206A_200F_206E_206F_202E_200D_206C_206B_200F_200E_206A_202B_200B_206A_206F_206B_200F_206C_200D_206B_202C_200B_206C_206C_202D_202E_200C_200C_202E<string>(-721690519) + text + _003CModule_003E._200F_206E_206D_206D_202D_200B_200F_200E_202C_200E_206D_202E_200D_202E_202B_206A_200C_200F_200E_202C_202D_206A_200B_200E_202E_206F_206C_200B_200C_206C_206D_202A_202C_200C_206F_202A_206D_206B_206F_202E<string>(687346705) + text + _003CModule_003E._202D_200C_206E_202C_200D_200E_206F_200B_202A_206B_202E_206B_206A_200F_206E_206F_202E_200D_206C_206B_200F_200E_206A_202B_200B_206A_206F_206B_200F_206C_200D_206B_202C_200B_206C_206C_202D_202E_200C_200C_202E<string>(-1493557932) + text);
						if (match.Success)
						{
							text2 = match.Groups[1].Value;
							goto IL_00cb;
						}
						num = 873815120;
						continue;
					}
					case 8u:
						goto end_IL_0010;
						IL_00cb:
						result = text2;
						num = 234290468;
						continue;
					}
					goto IL_000b;
					continue;
					end_IL_0010:
					break;
				}
				break;
			}
		}
		catch
		{
			while (true)
			{
				IL_0158:
				int num5 = 845224672;
				while (true)
				{
					uint num2;
					switch ((num2 = (uint)(num5 ^ 0x11FD437C)) % 3)
					{
					case 2u:
						break;
					default:
						goto end_IL_015d;
					case 1u:
						goto IL_017b;
					case 0u:
						goto end_IL_015d;
					}
					goto IL_0158;
					IL_017b:
					result = P_1;
					num5 = ((int)num2 * -1225795425) ^ -459198455;
					continue;
					end_IL_015d:
					break;
				}
				break;
			}
		}
		return result;
	}

	static string _200D_206F_200B_200E_202C_200C_202E_200B_206F_202A_206E_206C_200B_206A_206F_202C_202C_202E_202B_202B_202D_202D_200E_206D_200B_206B_206E_202A_206E_202E_202D_200B_206C_200E_206B_206D_202D_202E_202D_202A_202E(Environment.SpecialFolder P_0)
	{
		return Environment.GetFolderPath(P_0);
	}

	static string _202E_200D_202A_206A_202E_202D_206B_200C_200E_200C_206D_202B_206F_202B_200E_200E_202B_200B_202E_206B_200D_206A_206F_202B_206C_206C_200B_200E_202D_206C_200C_202A_200C_202B_206D_202A_200B_206E_206B_206B_202E(string P_0, string P_1)
	{
		return Path.Combine(P_0, P_1);
	}

	static bool _206A_202E_202A_200F_200E_200B_200B_202E_206B_200F_200F_206F_206A_200F_200D_200E_202A_206A_206C_206F_206F_202E_200E_206D_206B_206C_206B_206E_202B_202C_206E_206D_202E_206D_206E_202D_200E_200C_200E_202E(string P_0)
	{
		return Directory.Exists(P_0);
	}

	static DirectoryInfo _200C_206A_200C_206E_200E_200C_200F_206A_206F_202C_200E_200C_202C_206C_200D_200E_202A_206E_206A_206E_206D_200F_200B_206E_200C_206F_206C_202B_202A_200B_206E_202C_200B_200C_206F_200B_202E_202B_202E_206D_202E(string P_0)
	{
		return Directory.CreateDirectory(P_0);
	}

	static void _206D_200B_206C_202D_200E_202D_202E_200E_202D_206F_206C_206F_200E_202D_202E_206D_206C_206E_202A_202B_202E_206E_202A_200E_202E_206D_200D_202A_200D_200C_206E_200B_206B_206B_200D_202A_200F_200C_202B_200E_202E(object P_0, ref bool P_1)
	{
		Monitor.Enter(P_0, ref P_1);
	}

	static bool _200F_202A_202B_200C_200D_206D_206F_202A_206C_206A_202C_206B_200D_206B_202B_202E_202C_200F_202B_202B_202C_202D_206B_202E_206C_200C_202A_206C_200B_206F_202D_200E_200D_202A_200C_200F_200D_206B_206B_202D_202E(string P_0)
	{
		return File.Exists(P_0);
	}

	static Encoding _202E_206C_202D_200B_200C_202C_206A_206F_206A_200E_202A_206C_206C_202A_206D_202B_202D_200C_206C_200F_206E_206C_206D_202E_206E_202A_206E_206A_200B_202B_200D_200D_206C_206E_202B_200D_202E_202A_202C_206C_202E()
	{
		return Encoding.UTF8;
	}

	static string _200C_200C_200C_200E_206C_206C_200E_202E_202E_200C_202B_200C_200B_200E_202D_206B_202C_202B_206E_200F_202C_206E_200B_202E_200B_200B_202A_206A_206D_206C_206C_206B_206B_206B_202B_200F_200C_200E_202C_206B_202E(string P_0, Encoding P_1)
	{
		return File.ReadAllText(P_0, P_1);
	}

	static int _206C_202D_206E_202D_202B_206C_206C_206C_200B_206E_200C_206B_206D_206D_206B_206A_206F_202B_202C_206B_206E_200B_206B_202A_206F_206F_200B_202B_202D_200E_206E_206B_200E_206F_200B_200E_202A_206A_206E_202B_202E(string P_0)
	{
		return P_0.Length;
	}

	static void _206F_206A_202E_200E_200D_202C_206D_200C_202E_202A_200C_206A_206B_200B_202D_200D_202D_206A_202D_200C_200E_202D_206F_200E_206A_206F_202E_202A_200D_202A_206D_206C_206E_206F_206D_206F_200E_206F_206D_200D_202E(object P_0)
	{
		Monitor.Exit(P_0);
	}

	static Match _202D_202C_202C_206C_200D_202C_206E_206F_200D_202E_202C_206D_206E_206C_206C_200D_206A_200F_200F_206E_202E_202B_200C_200F_206D_202A_206D_202D_206A_206D_206E_202E_202C_202D_200C_202E_206F_200F_200B_206C_202E(string P_0, string P_1)
	{
		return Regex.Match(P_0, P_1);
	}

	static bool _200B_206B_206E_200C_202A_206E_206F_200D_206A_206E_200D_206E_200C_202E_200D_206B_206F_200C_206E_206A_202C_206C_206A_202E_200B_202D_200C_206C_206F_206D_200E_200C_202D_202C_200C_202B_200B_206C_200C_200E_202E(Group P_0)
	{
		return P_0.Success;
	}

	static GroupCollection _202B_200D_206D_200B_200F_200D_200B_200C_200C_200D_206F_202A_200E_206E_206A_200B_206C_200E_200D_206E_200E_202D_202D_200B_206B_202B_200B_200E_202D_206F_202A_206B_206F_200E_202D_206D_202D_200F_202D_202A_202E(Match P_0)
	{
		return P_0.Groups;
	}

	static Group _200E_200E_200D_206E_202E_202B_206A_206C_206C_206C_200E_202E_202B_202D_200B_200E_206A_206D_202B_200B_206C_200F_200C_206C_206D_202B_202B_200B_200B_202A_200B_206A_206E_200D_206F_206D_200F_200C_206C_202E_202E(GroupCollection P_0, int P_1)
	{
		return P_0[P_1];
	}

	static string _200B_202A_206F_200F_206F_202E_206E_200C_202B_202C_202A_206F_206C_202C_206B_202E_202E_202D_200E_206F_202A_200F_200B_202A_206C_200C_202A_202B_206B_202C_206C_200B_202A_206F_202C_200C_206C_206E_200E_200C_202E(Capture P_0)
	{
		return P_0.Value;
	}

	static byte[] _200D_200F_206A_206B_200D_206D_202C_200B_202E_206E_206C_200C_202E_206F_202D_202D_200C_200C_200B_200C_206B_206D_206D_200E_206F_206A_206E_200B_200F_202D_206D_206C_206E_202D_200D_200E_202A_206A_202D_206D_202E(string P_0)
	{
		return Convert.FromBase64String(P_0);
	}

	static RSACryptoServiceProvider _206C_206D_206C_202C_206B_200C_206B_206E_206D_206B_206D_206B_206B_202E_200C_206E_206D_200D_202E_200C_200C_200F_202E_200B_202A_206F_202D_200F_206C_200F_200E_200F_206F_206D_202E_200D_202E_202E_200B_206C_202E()
	{
		return new RSACryptoServiceProvider();
	}

	static void _200B_200C_206B_206A_206B_206A_202A_202A_206D_200F_206F_202D_206F_202A_200C_206C_200C_200F_202A_206A_200B_200E_206C_202A_200B_202A_202C_202A_200F_202C_200E_206F_202E_202A_206D_200E_202B_206E_206B_202D_202E(AsymmetricAlgorithm P_0, string P_1)
	{
		P_0.FromXmlString(P_1);
	}

	static byte[] _206E_206E_206A_202C_206A_202B_200E_200F_202A_206F_206F_200C_206E_200C_206F_200C_200E_206A_200E_202C_200F_202D_200D_202E_202C_202C_200E_200E_206D_200C_200F_200C_206C_202C_202E_206E_200C_206C_202B_202C_202E(Encoding P_0, string P_1)
	{
		return P_0.GetBytes(P_1);
	}

	static bool _200D_200E_200B_202B_206E_200B_202A_206E_206A_200F_202E_206F_200E_200D_206E_206F_206E_206F_202A_200C_206F_206C_202E_206C_202D_206D_200D_206D_202D_206E_200B_200C_206B_202A_206D_206D_206E_206B_200D_206E_202E(RSACryptoServiceProvider P_0, byte[] P_1, object P_2, byte[] P_3)
	{
		return P_0.VerifyData(P_1, P_2, P_3);
	}

	static string _206C_202D_200F_206F_206D_200C_202C_206F_200C_206C_202A_200C_202A_202B_206C_200B_206C_206E_206C_200F_202D_206C_202D_202A_202B_202C_206F_206C_206F_206B_202D_202C_200F_202D_200B_206B_206E_200E_202E_200C_202E(Encoding P_0, byte[] P_1)
	{
		return P_0.GetString(P_1);
	}

	static Thread _206B_202C_202A_206D_200F_202A_206F_200B_200E_202D_206E_206E_202D_206E_206E_200D_202E_200B_200C_202A_200B_200B_206E_206A_202E_202B_200F_202A_202C_200B_206C_206E_200E_206E_206A_202C_200B_200B_200B_200F_202E(ThreadStart P_0)
	{
		return new Thread(P_0);
	}

	static void _202C_200D_200E_200C_202E_206A_206D_206E_200E_206F_202B_200D_206C_200D_202A_206B_206D_200C_206D_200E_202A_202E_200D_206D_200F_200E_202A_202E_206A_206D_202A_200F_202D_202A_206C_202A_202B_206A_200E_202C_202E(Thread P_0, bool P_1)
	{
		P_0.IsBackground = P_1;
	}

	static void _202E_200C_200C_206A_206F_200F_200B_202B_202B_200B_200D_202C_202E_206C_200D_202E_200F_202D_206C_202D_200B_206E_200E_200B_202D_200B_206B_206D_202D_206B_206C_202D_200E_206B_202B_200B_206F_202C_206F_200E_202E(Thread P_0)
	{
		P_0.Start();
	}

	static string _200B_202A_206F_200B_202B_206E_200B_202B_200D_202E_200D_200C_202B_206D_200B_206A_200C_206A_202E_206D_200E_202E_206A_202A_206D_206D_206D_206D_200D_200E_206D_206F_206B_206D_206C_200B_202E_206A_206F_200E_202E(string P_0, string P_1)
	{
		return P_0 + P_1;
	}

	static WebRequest _202C_202E_200C_200B_200C_206D_206E_200E_200B_200E_202A_206F_206C_200C_206E_202D_206B_200E_206D_200D_206F_206C_200C_200D_206B_200B_200C_206A_202B_202B_202B_202C_200E_202C_206E_202C_202B_202E_202E(string P_0)
	{
		return WebRequest.Create(P_0);
	}

	static void _202A_206F_206C_202A_206B_206A_206B_202E_206F_200C_200F_200B_202D_200F_202C_202A_200E_202A_202C_206D_200B_200E_206D_200F_202E_202C_206C_206F_200B_202C_206E_206B_202A_206D_202C_206C_202C_200E_200C_206D_202E(WebRequest P_0, int P_1)
	{
		P_0.Timeout = P_1;
	}

	static void _206E_206B_200F_206B_206C_202D_200C_200D_206A_206B_200E_200C_206D_206A_206A_206E_200F_202C_202A_200D_200C_206C_200F_202A_206A_200F_200D_202C_206C_206F_200C_200C_206D_206F_206F_200F_200E_202C_200E_200D_202E(WebRequest P_0, string P_1)
	{
		P_0.Method = P_1;
	}

	static WebResponse _200B_200F_206B_200E_206A_206E_202D_200D_200F_200F_200C_206A_202A_200C_200D_202D_206A_206A_206F_200F_202B_200C_202D_206F_206F_200D_200D_206B_206C_202E_200B_200E_206E_202A_202C_206D_206D_206D_202D_202A_202E(WebRequest P_0)
	{
		return P_0.GetResponse();
	}

	static Stream _202D_202A_200C_206C_200F_202B_202B_200F_200B_202E_202B_202C_202C_202B_202A_202D_206D_202B_202D_200D_206C_206B_200E_202D_202E_206D_200C_202E_206B_202A_202B_206E_202B_206F_200D_206D_202E_206D_202B_206E_202E(WebResponse P_0)
	{
		return P_0.GetResponseStream();
	}

	static StreamReader _202B_202B_206C_206D_200C_206D_200F_206D_206B_200B_206E_202C_206D_206A_200D_202A_202B_200B_200B_206C_202E_206E_202B_206B_200B_200E_200B_200F_202B_202B_200C_202D_200E_206A_200B_202D_202D_206D_202E_202C_202E(Stream P_0, Encoding P_1)
	{
		return new StreamReader(P_0, P_1);
	}

	static string _200E_200B_202E_200F_206A_206C_200F_202C_202D_206E_202A_200E_206B_200C_206A_206D_200B_202D_202B_200E_200F_202C_206C_200C_202E_206A_206C_200B_206E_206E_206E_200B_206E_206F_200F_206B_202D_202B_206A_202C_202E(TextReader P_0)
	{
		return P_0.ReadToEnd();
	}

	static int _200C_206B_206A_200C_202D_202D_206D_200E_202E_206E_202A_202D_200E_206C_202D_206E_202E_202C_202B_200C_206C_200C_200F_206C_206C_200F_206B_200C_206B_202D_206F_202B_200E_206D_202E_206A_202E_206E_202E(string P_0, char P_1)
	{
		return P_0.IndexOf(P_1);
	}

	static UTF8Encoding _206B_206A_206E_206B_202C_206F_206E_206F_202D_202C_206F_202B_202C_202C_206A_206F_206E_206C_200B_200F_206E_202B_206D_200D_200F_206B_202E_202D_202D_206D_206A_206E_202A_200D_206E_200C_206D_202C_200B_202B_202E(bool P_0)
	{
		return new UTF8Encoding(P_0);
	}

	static void _206A_202B_206A_200F_206D_206F_206B_202C_200E_202A_206F_200F_200B_206F_206D_200D_200F_202C_206D_200E_200E_200B_206F_206B_200E_200F_206C_202E_202C_200E_200F_206B_202B_206E_200B_202D_202D_206C_202E_202E(string P_0, string P_1, Encoding P_2)
	{
		File.WriteAllText(P_0, P_1, P_2);
	}

	static void _206B_200C_206D_206D_202D_206C_200D_202C_200D_200C_202D_200F_202C_200D_202E_206D_202C_206D_206F_200C_202D_200E_200C_200F_200E_202D_202D_202A_206B_206E_200C_206A_200C_202B_202C_200F_206C_200E_200F_202E(IDisposable P_0)
	{
		P_0.Dispose();
	}

	static string _206B_206F_206C_200E_206E_206C_206E_200D_206E_206E_200B_200F_202E_200D_206E_202E_202B_206F_206B_200D_202C_200E_202A_202B_200E_202C_200D_206F_202B_202E_200B_202B_200F_200F_200E_202E_200E_206F_206B_200E_202E(string P_0)
	{
		return Regex.Escape(P_0);
	}

	static string _206E_200C_206C_206B_206B_202E_206D_206D_202D_202C_202A_202A_206E_206A_202C_200C_206B_206D_206A_206B_206B_202E_200B_202C_206B_202B_202D_200C_200E_202C_200F_200F_206D_206A_200B_202A_206E_202D_202E_202A_202E(string[] P_0)
	{
		return string.Concat(P_0);
	}

	static object _206B_200F_200E_202A_200B_206E_202D_202B_202A_202E_200C_202E_206B_202A_206C_202D_200D_206A_206E_202E_200C_206E_202A_206E_200D_200B_200B_200C_206F_202E_202C_206A_202E_200E_202B_200E_206F_202E_202D_206D_202E()
	{
		return new object();
	}
}
