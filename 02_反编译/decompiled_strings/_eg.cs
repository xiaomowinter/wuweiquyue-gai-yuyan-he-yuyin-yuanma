using System;
using System.Threading;
using System.Windows.Forms;

internal static class _eg
{
	public static void _0e(int P_0)
	{
		_hm hm = null;
		try
		{
			hm = new _hm();
			DateTime now = default;
			TimeSpan timeSpan = default;
			while (true)
			{
				int num = -43332399;
				while (true)
				{
					uint num2;
					switch ((num2 = (uint)(num ^ -1966007638)) % 12)
					{
					case 10u:
						break;
					default:
						return;
					case 1u:
						now = DateTime.Now;
						num = ((int)num2 * -1275746027) ^ 0x4148ECAB;
						continue;
					case 11u:
						hm.Show();
						num = ((int)num2 * -1566861906) ^ 0x1E4521DD;
						continue;
					case 9u:
						Application.DoEvents();
						num = -575161295;
						continue;
					case 4u:
						num = ((int)num2 * -1202848453) ^ -1886891928;
						continue;
					case 2u:
					{
						int num5;
						if (hm != null)
						{
							num = -123269269;
							num5 = num;
						}
						else
						{
							num = -486112592;
							num5 = num;
						}
						continue;
					}
					case 0u:
					{
						int num6;
						int num7;
						if (!(timeSpan.TotalMilliseconds >= (double)P_0))
						{
							num6 = -1871113225;
							num7 = num6;
						}
						else
						{
							num6 = -1249570672;
							num7 = num6;
						}
						num = num6 ^ (int)(num2 * 1405066152);
						continue;
					}
					case 8u:
						timeSpan = DateTime.Now - now;
						num = (int)(num2 * 1372960302) ^ -1021038538;
						continue;
					case 3u:
						Thread.Sleep(10);
						num = (int)((num2 * 1212705080) ^ 0x748CEE10);
						continue;
					case 7u:
						hm._hG = P_0;
						num = ((int)num2 * -1104298257) ^ -1754019996;
						continue;
					case 5u:
					{
						int num3;
						int num4;
						if (!hm.IsDisposed)
						{
							num3 = 1298997284;
							num4 = num3;
						}
						else
						{
							num3 = 938032690;
							num4 = num3;
						}
						num = num3 ^ (int)(num2 * 310497538);
						continue;
					}
					case 6u:
						return;
					}
					break;
				}
			}
		}
		catch
		{
		}
		finally
		{
			if (hm != null && !hm.IsDisposed)
			{
				try
				{
					hm._8F();
				}
				catch
				{
				}
			}
		}
	}

	static void _206D_206E_206B_202B_202E_202E_200B_200B_200D_202C_206D_202C_200D_202A_202E_206C_202C_200D_200D_202E_206E_206B_206D_200B_200E_200F_202A_202B_202A_200B_202C_206B_202A_206B_200C_202C_200C_202B_206C_206E_202E(Control P_0)
	{
		P_0.Show();
	}

	static void _202C_200B_202E_200D_202E_206F_200D_206F_202C_202A_206A_202C_200F_200D_202B_202D_200C_202A_200B_200D_200C_206B_202B_202B_202C_200D_202E_206D_202C_202A_206A_206F_202D_206A_202C_200F_206A_202B_200C_206D_202E()
	{
		Application.DoEvents();
	}

	static void _202E_206D_202A_206B_202A_200D_202A_202E_206D_206F_200C_202E_202D_202E_200F_202D_206A_200E_206D_200B_202C_202C_200F_206B_206E_200C_200F_202B_206D_202E_202C_206D_206A_202C_202C_200D_200C_206B_200D_206F_202E(int P_0)
	{
		Thread.Sleep(P_0);
	}

	static bool _202D_206B_206D_200C_202B_206E_206C_202C_202E_200D_200E_206E_206E_206B_206B_202E_200E_202A_200B_200D_206F_202C_202E_206F_202A_206E_202B_200B_200E_206B_206F_202E_202A_202D_202D_200B_200B_206F_200C_202B_202E(Control P_0)
	{
		return P_0.IsDisposed;
	}
}
