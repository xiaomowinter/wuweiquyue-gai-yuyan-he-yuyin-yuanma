using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Text;
using System.Windows.Forms;

internal static class _tD
{
	[CompilerGenerated]
	private static Action<string> _hg;

	[CompilerGenerated]
	private static Action<string> _Nj;

	[CompilerGenerated]
	private static Action<string> _4f;

	[CompilerGenerated]
	private static Action<string> _Qc;

	[CompilerGenerated]
	private static Action<string> _kh;

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static void _te(string P_0)
	{
		P_0 = _pl._zA(P_0);
		Console.WriteLine(P_0);
		try
		{
			File.AppendAllText(Path.Combine(Path.GetDirectoryName(Application.ExecutablePath), "aclos_cli.log"), P_0 + Environment.NewLine, new UTF8Encoding(encoderShouldEmitUTF8Identifier: false));
		}
		catch
		{
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[STAThread]
	internal static int _eH(string[] P_0)
	{
		try
		{
			Console.OutputEncoding = Encoding.UTF8;
		}
		catch
		{
		}
		_te("=== Voice CLI  " + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + " ===");
		if (P_0.Length == 0)
		{
			goto IL_0047;
		}
		goto IL_106d;
		IL_7955:
		string text = default;
		int num;
		int num2;
		if (text != null)
		{
			num = 1998646033;
			num2 = num;
		}
		else
		{
			num = 400686720;
			num2 = num;
		}
		goto IL_76ac;
		IL_0047:
		int num3 = 1027487727;
		goto IL_004c;
		IL_004c:
		string text5 = default;
		byte[] array = default;
		string text13 = default;
		int num7 = default;
		string text9 = default;
		string text4 = default;
		string text11 = default;
		object[] array2 = default;
		byte[] array4 = default;
		string text2 = default;
		List<byte[][]> list = default;
		string text8 = default;
		bool flag2 = default;
		int num8 = default;
		List<string[]> list2 = default;
		int num11 = default;
		bool flag = default;
		string text12 = default;
		bool flag4 = default;
		string text7 = default;
		string text6 = default;
		bool flag3 = default;
		string text3 = default;
		while (true)
		{
			uint num4;
			string text14;
			switch ((num4 = (uint)(num3 ^ 0x4AE821A1)) % 185)
			{
			case 120u:
				break;
			case 38u:
				goto IL_0349;
			case 43u:
				goto IL_0363;
			case 82u:
				text5 = Path.Combine(_pl._1H(), "upd.js");
				num3 = 1475785557;
				continue;
			case 22u:
				_te("  aclos_cli.exe --undo-shortcuts                 还原上面改过的快捷方式");
				_te("  aclos_cli.exe --block-update                   关掉启动器对游戏 pak 的自动修复 (换配音后必须开着)");
				_te("  aclos_cli.exe --allow-update                   重新允许启动器下载语言包 / 更新游戏");
				_te("  aclos_cli.exe --download <语言码>              用自带引擎直接把该语言的语言包下到盘上 (例: ja_JP)");
				_te("  aclos_cli.exe --fast-download <语言码>         同上, 但只保留这一个语言包 (更快, 其它语言会被删掉)");
				_te("  aclos_cli.exe --mod-lang <语言码> [asar路径]   一条龙: 先下载语言包再换语音 (= 界面上的【切换语音】)");
				_te("  aclos_cli.exe --text <文字语言>                换游戏内文字 (exe 自带 18 种语言的表, 不用下载, 例: ja-JP)");
				num3 = 70326756;
				continue;
			case 118u:
				goto IL_040a;
			case 138u:
				array = _pl._cb("updplan");
				num3 = 1437705582;
				continue;
			case 57u:
				_te("  aclos_cli.exe --clean-backup                   删掉备份腾硬盘 (只留登录器原版 asar + 说明)");
				_te("  aclos_cli.exe --pack [asar路径]                只看语言包: 盘上有哪些语言包 + 下载进度");
				num3 = 834360977;
				continue;
			case 165u:
				goto IL_046b;
			case 109u:
				text13 = P_0[num7];
				num3 = (int)(num4 * 1602110213) ^ -1512183913;
				continue;
			case 2u:
				text14 = "错误: ";
				goto IL_04b9;
			case 176u:
			{
				int num18;
				int num19;
				if (text13 != null)
				{
					num18 = -788828100;
					num19 = num18;
				}
				else
				{
					num18 = -1654687252;
					num19 = num18;
				}
				num3 = num18 ^ ((int)num4 * -22252113);
				continue;
			}
			case 3u:
				_te("  aclos_cli.exe --clean-packs [语言码|all]       看语言包体积 / 删掉腾硬盘 (正在用的那个永远不删)");
				num3 = 2094049654;
				continue;
			case 105u:
				goto IL_0506;
			case 184u:
				num3 = (int)((num4 * 1043485417) ^ 0x6F515689);
				continue;
			case 79u:
				goto IL_0536;
			case 7u:
				_te("错误: " + text9);
				num3 = 639794932;
				continue;
			case 54u:
				return 0;
			case 145u:
				return 45;
			case 163u:
				_te("  aclos_cli.exe --setgame <游戏目录>             自己指定游戏目录 (那个目录里要有 ShooterGame 文件夹)");
				num3 = 1758083919;
				continue;
			case 117u:
				goto IL_05a4;
			case 146u:
				goto IL_05c8;
			case 100u:
				_te("说明 (2026-10-10 实测确认可行的用法): 把 app.asar 里的语言标记改成目标语言 + ini 的 -culture 也等于它;");
				num3 = 1090688657;
				continue;
			case 64u:
				_te("找不到 " + text4);
				return 41;
			case 90u:
				goto IL_0624;
			case 158u:
				goto IL_0648;
			case 6u:
				goto IL_066c;
			case 84u:
				text11 = _dj._ZJ();
				num3 = (int)((num4 * 1135293427) ^ 0xA07E49);
				continue;
			case 135u:
				num7 = 1;
				num3 = (int)((num4 * 1909413918) ^ 0x58F3897A);
				continue;
			case 8u:
				goto IL_06c0;
			case 12u:
				num3 = ((int)num4 * -2082457705) ^ -1405270807;
				continue;
			case 107u:
				goto IL_06f7;
			case 132u:
				array2[2] = " 组: ";
				num3 = 1923729529;
				continue;
			case 93u:
				goto IL_0731;
			case 172u:
				goto IL_0755;
			case 40u:
				array2 = new object[7] { "  第 ", null, null, null, null, null, null };
				num3 = 1449744114;
				continue;
			case 183u:
				array4 = _pl._zD(out text9);
				num3 = 14370646;
				continue;
			case 171u:
				goto IL_07aa;
			case 167u:
				goto IL_07ce;
			case 73u:
				_te("现在的换配音四步: --download <语言码> -> aclos_cli.exe <语言码> -> --block-update -> 启动游戏。");
				num3 = 1800373985;
				continue;
			case 19u:
				_te("机器码: " + _dj._7E());
				num3 = 885242884;
				continue;
			case 16u:
				text2 = P_0[num7];
				num3 = ((int)num4 * -1215981135) ^ -210331956;
				continue;
			case 134u:
				list = _pl._WF();
				num3 = ((int)num4 * -1252646664) ^ -1974491693;
				continue;
			case 61u:
				goto IL_085c;
			case 169u:
				_te("机器码: " + _dj._7E());
				num3 = 1460885042;
				continue;
			case 96u:
				goto IL_08a1;
			case 59u:
				text8 = Path.Combine(_pl._1H(), "res", "core.dat");
				num3 = 372355642;
				continue;
			case 34u:
			{
				int num22;
				int num23;
				if (array != null)
				{
					num22 = -1611558090;
					num23 = num22;
				}
				else
				{
					num22 = -632351374;
					num23 = num22;
				}
				num3 = num22 ^ (int)(num4 * 952027545);
				continue;
			}
			case 179u:
			{
				int num20;
				int num21;
				if (list != null)
				{
					num20 = -729115071;
					num21 = num20;
				}
				else
				{
					num20 = -1492777076;
					num21 = num20;
				}
				num3 = num20 ^ (int)(num4 * 965046701);
				continue;
			}
			case 87u:
				_te("找不到 " + text8);
				return 41;
			case 150u:
				goto IL_0941;
			case 180u:
				return 30;
			case 122u:
				goto IL_0972;
			case 17u:
				goto IL_0996;
			case 80u:
				_te("  aclos_cli.exe --buy                           打印购买信息 (收款码 / 联系方式 / 机器码)");
				num3 = 1224564696;
				continue;
			case 130u:
			{
				int num16;
				int num17;
				if (_pl._Nb())
				{
					num16 = 1374078352;
					num17 = num16;
				}
				else
				{
					num16 = 632689332;
					num17 = num16;
				}
				num3 = num16 ^ (int)(num4 * 1844911646);
				continue;
			}
			case 170u:
				_te("购买卡密 —— 付款后把机器码发给卖家, 卖家把卡密发回给你。");
				num3 = 1739858522;
				continue;
			case 114u:
				_te("  aclos_cli.exe --get-installer                  用浏览器打开 2.13.1.393 登录器安装包的下载地址");
				num3 = 1786403503;
				continue;
			case 28u:
				_te("配方: " + text9);
				if (flag2)
				{
					text14 = "OK: ";
					goto IL_04b9;
				}
				num3 = 1317940813;
				continue;
			case 101u:
				return 17;
			case 30u:
				goto IL_0a59;
			case 88u:
				_te("本机没有运行许可 —— 先激活一次再打包");
				num3 = 113739517;
				continue;
			case 86u:
				goto IL_0a8b;
			case 106u:
				goto IL_0aaf;
			case 70u:
				array2[3] = list[num8][0].Length;
				array2[4] = " 字节 -> ";
				array2[5] = list[num8][1].Length;
				num3 = 2105344484;
				continue;
			case 29u:
				_te("文字语言(18 种, 游戏内文字): " + string.Join(" ", _pl._kc));
				num3 = 919415877;
				continue;
			case 65u:
				return 0;
			case 112u:
				_te("  aclos_cli.exe --watch-text [文字语言]   换文字 + 拉起登录器 + 一直等游戏本体露面再补一次 (桌面图标用它)");
				num3 = 1818897227;
				continue;
			case 178u:
				goto IL_0b6f;
			case 137u:
				_te("  aclos_cli.exe --restore-all [asar路径]         一键还原: 文字 + app.asar + 配置 + 桌面图标 + 防强更 全撤");
				_te("  aclos_cli.exe --restore-files [asar路径]       同上, 但保留桌面图标与防强更 (以后还能继续改配音)");
				num3 = 1830876445;
				continue;
			case 76u:
				_te("错误: 未知选项 " + text13);
				_te("跑 aclos_cli.exe 不带参数可以看完整用法。");
				num3 = 285647584;
				continue;
			case 4u:
				goto IL_0be1;
			case 50u:
				goto IL_0c05;
			case 162u:
				goto IL_0c29;
			case 60u:
				return 17;
			case 23u:
				goto IL_0c68;
			case 144u:
			{
				int num14;
				int num15;
				if (File.Exists(text4))
				{
					num14 = -1837330771;
					num15 = num14;
				}
				else
				{
					num14 = -756341387;
					num15 = num14;
				}
				num3 = num14 ^ (int)(num4 * 1025135629);
				continue;
			}
			case 140u:
				list2 = _dj._DD();
				num11 = 0;
				num3 = ((int)num4 * -2042028296) ^ 0x79CE12A1;
				continue;
			case 78u:
				_te("  aclos_cli.exe --lic-activate <卡密>            联网激活 (一个卡密绑一台机器)");
				_te("  aclos_cli.exe --lic-verify                     强制联网复验一遍");
				_te("  aclos_cli.exe --lic-clear                      清掉本机授权 (换卡密 / 排查用)");
				num3 = 1933733020;
				continue;
			case 11u:
				return 44;
			case 74u:
				_te("  aclos_cli.exe --scan                           列出本机所有启动器");
				num3 = 1791770917;
				continue;
			case 164u:
				_te("  aclos_cli.exe <语言码> [asar路径] [--no-ini]   换语言 (同时改 app.asar 和 ini, 例: ja_JP)");
				_te("  aclos_cli.exe --lock [asar路径]                只加只读锁 (不改内容, 只上锁)");
				num3 = 876990530;
				continue;
			case 67u:
				goto IL_0d51;
			case 83u:
				goto IL_0d6c;
			case 35u:
				goto IL_0d90;
			case 124u:
				flag = false;
				num3 = (int)(num4 * 842349873) ^ -1871823299;
				continue;
			case 175u:
				flag2 = _pl._Hk(text8, "updplan", array4, 1, out text12);
				num3 = 1325823479;
				continue;
			case 18u:
				_te("错误: 解析失败");
				return 47;
			case 133u:
				num8++;
				num3 = ((int)num4 * -1293143715) ^ -1712119247;
				continue;
			case 63u:
				goto IL_0e1d;
			case 108u:
				num3 = (int)(num4 * 606357941) ^ -445326838;
				continue;
			case 143u:
				goto IL_0e54;
			case 110u:
				goto IL_0e78;
			case 55u:
				goto IL_0e9c;
			case 31u:
				goto IL_0ec0;
			case 98u:
				goto IL_0ee4;
			case 75u:
				num7++;
				num3 = 1932562562;
				continue;
			case 33u:
				return 0;
			case 32u:
				goto IL_0f2d;
			case 53u:
				goto IL_0f51;
			case 160u:
				goto IL_0f75;
			case 148u:
				goto IL_0f9c;
			case 103u:
				return 44;
			case 104u:
			{
				int num12;
				int num13;
				if (array4 == null)
				{
					num12 = 1546195853;
					num13 = num12;
				}
				else
				{
					num12 = 885238226;
					num13 = num12;
				}
				num3 = num12 ^ ((int)num4 * -534286575);
				continue;
			}
			case 51u:
				_te("没有二进制配方 (updplan 不存在)");
				num3 = 1119836459;
				continue;
			case 37u:
				_te("  aclos_cli.exe --verify [asar路径]              体检: 语言标记 / ini / 语言包 / 只读锁");
				num3 = 935656081;
				continue;
			case 39u:
				goto IL_1025;
			case 85u:
				_te("  aclos_cli.exe --no-update-prompt [asar路径]    只屏蔽登录器的 2.17 更新提示 (改 asar 两处 + 清更新缓存)");
				_te("  aclos_cli.exe --lic-status                     看授权状态 (机器码 / 卡密 / 上次复验)");
				num3 = 793300935;
				continue;
			case 41u:
				goto IL_106d;
			case 181u:
				goto IL_1086;
			case 89u:
				goto IL_10aa;
			case 0u:
				goto IL_10e0;
			case 94u:
				array2[1] = num8 + 1;
				num3 = (int)((num4 * 284635240) ^ 0x5B3D43D8);
				continue;
			case 153u:
				num3 = (int)(num4 * 1933832648) ^ -1794674374;
				continue;
			case 119u:
				goto IL_1137;
			case 36u:
				goto IL_115b;
			case 92u:
				_te("联系方式: " + list2[num11][0] + "  " + list2[num11][1]);
				num11++;
				num3 = 1097896065;
				continue;
			case 151u:
				_te("机器码:   " + _dj._7E());
				num3 = 745126672;
				continue;
			case 157u:
			{
				string text10 = _dj._0A();
				_te("收款码:   " + ((text10 != null) ? text10 : "exe 里内嵌的那张"));
				num3 = 1786552582;
				continue;
			}
			case 81u:
				_te("  aclos_cli.exe --play [asar路径] [--no-start]   自愈式启动: 补锁/补配音后拉起 2.13 登录器本体");
				num3 = 450218172;
				continue;
			case 71u:
			{
				int num9;
				int num10;
				if (File.Exists(text8))
				{
					num9 = -1754040321;
					num10 = num9;
				}
				else
				{
					num9 = -742497977;
					num10 = num9;
				}
				num3 = num9 ^ ((int)num4 * -394117278);
				continue;
			}
			case 168u:
				_te("用法:");
				num3 = 9127719;
				continue;
			case 20u:
				goto IL_1275;
			case 27u:
				_te("  aclos_cli.exe --unlock [asar路径]              解除只读锁 (要手动替换/还原时用)");
				num3 = 537204836;
				continue;
			case 177u:
				_te("  aclos_cli.exe --restore [asar路径]             从 .bak 还原 (并删掉 ini)");
				num3 = 1010566433;
				continue;
			case 91u:
				goto IL_12be;
			case 155u:
				_te("  aclos_cli.exe --restore-text                   只把游戏内文字还原成官方中文 (界面上已并进【一键还原】)");
				num3 = 1636639228;
				continue;
			case 116u:
				goto IL_12f9;
			case 21u:
				goto IL_1313;
			case 121u:
				_te("  别点指向 aclos-launcher.exe 的旧图标 —— 它会强制更新到 2.17。--mod-launcher 会把引导器藏起来。");
				_te("语音语言(14 种): " + string.Join(" ", _z._8m));
				num3 = 1883169409;
				continue;
			case 141u:
				return 0;
			case 131u:
				goto IL_1381;
			case 58u:
				goto IL_13a5;
			case 1u:
				_te("  aclos_cli.exe --migrate-backups                把散着的备份集中到「备份(别删,还原要用)」文件夹");
				num3 = 181330550;
				continue;
			case 111u:
				_te("  aclos_cli.exe --findgame                       扫所有盘找游戏目录并记住 (全新机器 / 报找不到游戏目录时用)");
				num3 = 288663100;
				continue;
			case 72u:
				goto IL_13f7;
			case 152u:
				goto IL_141b;
			case 161u:
				_te("      然后确保该语言的语言包在盘上 (【下载语言包】/--download, 约 350 MB, 20 秒), 游戏就会用法语配音。");
				_te("      换语言四步: --download <语言码> -> aclos_cli.exe <语言码> -> --block-update -> 启动游戏。");
				_te("      (也可以让登录器自己下: --allow-update -> 拉起登录器等它下完 -> --block-update)");
				num3 = 1452390866;
				continue;
			case 62u:
				goto IL_1470;
			case 26u:
			{
				byte[] array3 = File.ReadAllBytes(text5);
				flag4 = _pl._Hk(text4, "upd.js", array3, 1, out text7);
				num3 = 2097798964;
				continue;
			}
			case 115u:
				text6 = P_0[num7];
				num3 = ((int)num4 * -223993340) ^ -695263320;
				continue;
			case 127u:
				goto IL_14d5;
			case 66u:
				_te("★ 前提: 登录器本体必须是 2.13.1.393。2.13 以后的版本会把 ini 的 -culture 丢掉, 换配音不生效。");
				num3 = 1784240603;
				continue;
			case 46u:
				return 0;
			case 44u:
				flag3 = false;
				num3 = ((int)num4 * -1491774258) ^ 0xFEA4943;
				continue;
			case 123u:
				return 46;
			case 156u:
				_te("授权:   " + _dj._gF());
				num3 = 1945553881;
				continue;
			case 159u:
				_te("找不到 " + text5);
				return 42;
			case 182u:
				return 43;
			case 154u:
				_te("解析成功: " + list.Count + " 组");
				num8 = 0;
				num3 = 580424465;
				continue;
			case 136u:
				_te("  aclos_cli.exe --lic-hwid                       只打印本机机器码 (发给卖家换卡密)");
				num3 = 1638601097;
				continue;
			case 95u:
				_te("  aclos_cli.exe --guard-icons                    清掉指向原版启动器的桌面/开始菜单快捷方式");
				num3 = 1403410045;
				continue;
			case 147u:
				goto IL_160a;
			case 97u:
				return 2;
			case 102u:
				goto IL_1643;
			case 129u:
				goto IL_1667;
			case 47u:
				goto IL_168b;
			case 113u:
				_te("本机没有运行许可 —— 先激活一次再打包");
				return 43;
			case 15u:
				goto IL_16cc;
			case 10u:
				text4 = Path.Combine(_pl._1H(), "res", "core.dat");
				num3 = 515877641;
				continue;
			case 173u:
				goto IL_1716;
			case 48u:
				goto IL_173a;
			case 13u:
				_te("  aclos_cli.exe --start                          只拉起 2.13 登录器本体 (绕开会强制更新到 2.17 的引导器)");
				num3 = 1783033064;
				continue;
			case 125u:
				array2[6] = " 字节";
				_te(string.Concat(array2));
				num3 = 1848107521;
				continue;
			case 69u:
				goto IL_1797;
			case 42u:
				goto IL_17bb;
			case 49u:
				_te("  aclos_cli.exe --fix-shortcuts                  把指向引导器的桌面/开始菜单快捷方式改成指向登录器本体");
				num3 = 779911770;
				continue;
			case 128u:
				goto IL_17f6;
			case 9u:
				_te("updplan 密文: " + array.Length + " 字节");
				num3 = 1272677549;
				continue;
			case 56u:
				goto IL_1847;
			case 77u:
				_te("错误: 未知命令 " + text3);
				_te("(v19 删掉了 2.17 时代的一批命令: --fix-ts / --swap / --fixdb 这类, 已经不再支持)");
				num3 = 2030886648;
				continue;
			case 139u:
				return 30;
			case 52u:
				_te("  aclos_cli.exe --mod-launcher [asar路径]        修改启动器: 关自动修复 + 屏蔽更新弹窗 + 藏引导器 + 只读锁 + 建桌面图标");
				_te("  aclos_cli.exe --boot-off [asar路径]            藏起引导器 aclos-launcher.exe (旧图标点了不会强更到 2.17)");
				_te("  aclos_cli.exe --boot-on [asar路径]             还原引导器 (要更新登录器时用)");
				num3 = 53993195;
				continue;
			case 24u:
				goto IL_18d3;
			case 142u:
				num3 = (int)((num4 * 277798292) ^ 0x6F7987B8);
				continue;
			case 149u:
				flag3 = true;
				num3 = (int)((num4 * 1925210693) ^ 0x1273578F);
				continue;
			case 126u:
				goto IL_1920;
			case 5u:
			{
				int num5;
				int num6;
				if (flag2)
				{
					num5 = 332239424;
					num6 = num5;
				}
				else
				{
					num5 = 54656368;
					num6 = num5;
				}
				num3 = num5 ^ ((int)num4 * -1576346984);
				continue;
			}
			case 68u:
				return 0;
			case 25u:
				goto IL_1971;
			case 14u:
				goto IL_1990;
			case 45u:
				goto IL_19b4;
			case 166u:
				flag = true;
				num3 = ((int)num4 * -688028287) ^ 0x51771BF5;
				continue;
			case 99u:
				return 0;
			default:
				goto IL_1a03;
				IL_04b9:
				_te(text14 + text12);
				num3 = 50382676;
				continue;
			}
			break;
			IL_19b4:
			int num24;
			if (text3 != "--fix-shortcuts")
			{
				num3 = 1481486149;
				num24 = num3;
			}
			else
			{
				num3 = 818783637;
				num24 = num3;
			}
			continue;
			IL_0972:
			int num25;
			if (text3 != "-h")
			{
				num3 = 533531319;
				num25 = num3;
			}
			else
			{
				num3 = 818783637;
				num25 = num3;
			}
			continue;
			IL_115b:
			_te("服务器: " + _dj._uc());
			int num26;
			if (!_dj._Lk)
			{
				num3 = 89565946;
				num26 = num3;
			}
			else
			{
				num3 = 1744453832;
				num26 = num3;
			}
			continue;
			IL_1990:
			int num27;
			if (text3 != "--download")
			{
				num3 = 519462859;
				num27 = num3;
			}
			else
			{
				num3 = 818783637;
				num27 = num3;
			}
			continue;
			IL_0624:
			int num28;
			if (!(text3 != "--verify"))
			{
				num3 = 818783637;
				num28 = num3;
			}
			else
			{
				num3 = 908334742;
				num28 = num3;
			}
			continue;
			IL_0d51:
			int num29;
			if (_dj._Lf() != null)
			{
				num3 = 681873508;
				num29 = num3;
			}
			else
			{
				num3 = 1117392154;
				num29 = num3;
			}
			continue;
			IL_1971:
			int num30;
			if (num8 >= list.Count)
			{
				num3 = 425114374;
				num30 = num3;
			}
			else
			{
				num3 = 265685004;
				num30 = num3;
			}
			continue;
			IL_1137:
			int num31;
			if (text3 == "--buy")
			{
				num3 = 617022966;
				num31 = num3;
			}
			else
			{
				num3 = 1064303745;
				num31 = num3;
			}
			continue;
			IL_10bc:
			string text15;
			_te(text15 + text7);
			int num32;
			if (flag4)
			{
				num3 = 691363027;
				num32 = num3;
			}
			else
			{
				num3 = 52702022;
				num32 = num3;
			}
			continue;
			IL_1920:
			int num33;
			if (text3 == "--core-add-updjs")
			{
				num3 = 545013792;
				num33 = num3;
			}
			else
			{
				num3 = 840590714;
				num33 = num3;
			}
			continue;
			IL_0941:
			int num34;
			if (!(text3 != "--selftest"))
			{
				num3 = 818783637;
				num34 = num3;
			}
			else
			{
				num3 = 403912246;
				num34 = num3;
			}
			continue;
			IL_10e0:
			int num35;
			if (text3 != "--block-update")
			{
				num3 = 554778465;
				num35 = num3;
			}
			else
			{
				num3 = 818783637;
				num35 = num3;
			}
			continue;
			IL_18d3:
			int num36;
			if (!(text3 != "--text"))
			{
				num3 = 818783637;
				num36 = num3;
			}
			else
			{
				num3 = 860310877;
				num36 = num3;
			}
			continue;
			IL_0c68:
			int num37;
			if (!(text3 != "--clean-backup"))
			{
				num3 = 818783637;
				num37 = num3;
			}
			else
			{
				num3 = 1326298556;
				num37 = num3;
			}
			continue;
			IL_06f7:
			int num38;
			if (!(text3 != "--lic-verify"))
			{
				num3 = 818783637;
				num38 = num3;
			}
			else
			{
				num3 = 1018998176;
				num38 = num3;
			}
			continue;
			IL_1847:
			int num39;
			if (text3 != "--mod-lang")
			{
				num3 = 462158012;
				num39 = num3;
			}
			else
			{
				num3 = 818783637;
				num39 = num3;
			}
			continue;
			IL_10aa:
			text15 = "错误: ";
			goto IL_10bc;
			IL_1086:
			int num40;
			if (!(text3 != "--get-installer"))
			{
				num3 = 818783637;
				num40 = num3;
			}
			else
			{
				num3 = 585394875;
				num40 = num3;
			}
			continue;
			IL_17f6:
			int num41;
			if (text3 != "--launch")
			{
				num3 = 1213251643;
				num41 = num3;
			}
			else
			{
				num3 = 818783637;
				num41 = num3;
			}
			continue;
			IL_0363:
			int num42;
			if (text3 != "--pack")
			{
				num3 = 1581569031;
				num42 = num3;
			}
			else
			{
				num3 = 818783637;
				num42 = num3;
			}
			continue;
			IL_0c29:
			string text16 = text11;
			goto IL_0c35;
			IL_17bb:
			int num43;
			if (!(text3 != "--plan-check"))
			{
				num3 = 818783637;
				num43 = num3;
			}
			else
			{
				num3 = 214615470;
				num43 = num3;
			}
			continue;
			IL_1025:
			int num44;
			if (!(text3 != "--lic-status"))
			{
				num3 = 818783637;
				num44 = num3;
			}
			else
			{
				num3 = 594492326;
				num44 = num3;
			}
			continue;
			IL_0c35:
			_te(text16);
			int num45;
			if (text11 == null)
			{
				num3 = 1736449098;
				num45 = num3;
			}
			else
			{
				num3 = 431763713;
				num45 = num3;
			}
			continue;
			IL_1797:
			int num46;
			if (!(text3 != "--engine"))
			{
				num3 = 818783637;
				num46 = num3;
			}
			else
			{
				num3 = 281529147;
				num46 = num3;
			}
			continue;
			IL_08a1:
			int num47;
			if (text2 == null)
			{
				num3 = 23386957;
				num47 = num3;
			}
			else
			{
				num3 = 1269061255;
				num47 = num3;
			}
			continue;
			IL_0f9c:
			int num48;
			if (text3 != "--lic-clear")
			{
				num3 = 1116536531;
				num48 = num3;
			}
			else
			{
				num3 = 818783637;
				num48 = num3;
			}
			continue;
			IL_173a:
			int num49;
			if (text3 != "--lic-hwid")
			{
				num3 = 925534452;
				num49 = num3;
			}
			else
			{
				num3 = 818783637;
				num49 = num3;
			}
			continue;
			IL_05c8:
			int num50;
			if (!(text3 != "--help"))
			{
				num3 = 818783637;
				num50 = num3;
			}
			else
			{
				num3 = 558787283;
				num50 = num3;
			}
			continue;
			IL_0c05:
			int num51;
			if (text3 != "--crackdemo")
			{
				num3 = 837778350;
				num51 = num3;
			}
			else
			{
				num3 = 818783637;
				num51 = num3;
			}
			continue;
			IL_1716:
			int num52;
			if (!(text3 == "--lic-hwid"))
			{
				num3 = 1459095270;
				num52 = num3;
			}
			else
			{
				num3 = 1798285629;
				num52 = num3;
			}
			continue;
			IL_0f75:
			int num53;
			if (P_0[num7].StartsWith("--"))
			{
				num3 = 1860188112;
				num53 = num3;
			}
			else
			{
				num3 = 1496112890;
				num53 = num3;
			}
			continue;
			IL_06c0:
			int num54;
			if (!(text3 == "--core-add-plan"))
			{
				num3 = 1292829943;
				num54 = num3;
			}
			else
			{
				num3 = 1472248167;
				num54 = num3;
			}
			continue;
			IL_16cc:
			int num55;
			if (text3 == "--lic-status")
			{
				num3 = 605961017;
				num55 = num3;
			}
			else
			{
				num3 = 1947632886;
				num55 = num3;
			}
			continue;
			IL_085c:
			int num56;
			if (text3 != "--fast-download")
			{
				num3 = 1793196497;
				num56 = num3;
			}
			else
			{
				num3 = 818783637;
				num56 = num3;
			}
			continue;
			IL_0f51:
			int num57;
			if (text3 != "--lic-token")
			{
				num3 = 361469713;
				num57 = num3;
			}
			else
			{
				num3 = 818783637;
				num57 = num3;
			}
			continue;
			IL_168b:
			int num58;
			if (!(P_0[num7] == "--no-ini"))
			{
				num3 = 511047451;
				num58 = num3;
			}
			else
			{
				num3 = 1379646712;
				num58 = num3;
			}
			continue;
			IL_0be1:
			int num59;
			if (!(text3 != "--core-add-plan"))
			{
				num3 = 818783637;
				num59 = num3;
			}
			else
			{
				num3 = 651475359;
				num59 = num3;
			}
			continue;
			IL_0506:
			int num60;
			if (!File.Exists(text5))
			{
				num3 = 1245692401;
				num60 = num3;
			}
			else
			{
				num3 = 2139017022;
				num60 = num3;
			}
			continue;
			IL_1667:
			int num61;
			if (text3 != "--play")
			{
				num3 = 1064647404;
				num61 = num3;
			}
			else
			{
				num3 = 818783637;
				num61 = num3;
			}
			continue;
			IL_0f2d:
			int num62;
			if (!(text3 != "--cracktest"))
			{
				num3 = 818783637;
				num62 = num3;
			}
			else
			{
				num3 = 855909014;
				num62 = num3;
			}
			continue;
			IL_040a:
			int num63;
			if (text3 != "--lock")
			{
				num3 = 1882198202;
				num63 = num3;
			}
			else
			{
				num3 = 818783637;
				num63 = num3;
			}
			continue;
			IL_1643:
			int num64;
			if (text3 != "--lic-check")
			{
				num3 = 1065163609;
				num64 = num3;
			}
			else
			{
				num3 = 818783637;
				num64 = num3;
			}
			continue;
			IL_0b6f:
			int num65;
			if (!(text3 != "--setgame"))
			{
				num3 = 818783637;
				num65 = num3;
			}
			else
			{
				num3 = 1124534724;
				num65 = num3;
			}
			continue;
			IL_0ee4:
			int num66;
			if (!(text3 != "--undo-shortcuts"))
			{
				num3 = 818783637;
				num66 = num3;
			}
			else
			{
				num3 = 2047921500;
				num66 = num3;
			}
			continue;
			IL_160a:
			int num67;
			if (text3 != "--boot-on")
			{
				num3 = 1770038054;
				num67 = num3;
			}
			else
			{
				num3 = 818783637;
				num67 = num3;
			}
			continue;
			IL_07ce:
			int num68;
			if (text3.StartsWith("--"))
			{
				num3 = 11654249;
				num68 = num3;
			}
			else
			{
				num3 = 818783637;
				num68 = num3;
			}
			continue;
			IL_066c:
			int num69;
			if (!(text3 != "--mod-launcher"))
			{
				num3 = 818783637;
				num69 = num3;
			}
			else
			{
				num3 = 978722049;
				num69 = num3;
			}
			continue;
			IL_14d5:
			int num70;
			if (text3 != "--core-add-updjs")
			{
				num3 = 1891480331;
				num70 = num3;
			}
			else
			{
				num3 = 818783637;
				num70 = num3;
			}
			continue;
			IL_0ec0:
			int num71;
			if (text3 != "--findgame")
			{
				num3 = 922764731;
				num71 = num3;
			}
			else
			{
				num3 = 818783637;
				num71 = num3;
			}
			continue;
			IL_0aaf:
			int num72;
			if (!(text3 != "--scan"))
			{
				num3 = 818783637;
				num72 = num3;
			}
			else
			{
				num3 = 1490266538;
				num72 = num3;
			}
			continue;
			IL_1470:
			int num73;
			if (!(text3 != "--restore"))
			{
				num3 = 818783637;
				num73 = num3;
			}
			else
			{
				num3 = 930286524;
				num73 = num3;
			}
			continue;
			IL_05a4:
			int num74;
			if (!(text3 != "--migrate-backups"))
			{
				num3 = 818783637;
				num74 = num3;
			}
			else
			{
				num3 = 548959706;
				num74 = num3;
			}
			continue;
			IL_0e9c:
			int num75;
			if (!(text3 != "--buy"))
			{
				num3 = 818783637;
				num75 = num3;
			}
			else
			{
				num3 = 709524046;
				num75 = num3;
			}
			continue;
			IL_141b:
			int num76;
			if (!(text3 != "--rec-fix"))
			{
				num3 = 818783637;
				num76 = num3;
			}
			else
			{
				num3 = 1853607351;
				num76 = num3;
			}
			continue;
			IL_07aa:
			int num77;
			if (text3 != "--restore-all")
			{
				num3 = 1751814370;
				num77 = num3;
			}
			else
			{
				num3 = 818783637;
				num77 = num3;
			}
			continue;
			IL_0a8b:
			int num78;
			if (text3 != "--restore-text")
			{
				num3 = 1633215512;
				num78 = num3;
			}
			else
			{
				num3 = 818783637;
				num78 = num3;
			}
			continue;
			IL_13f7:
			int num79;
			if (!(text3 != "--no-update-prompt"))
			{
				num3 = 818783637;
				num79 = num3;
			}
			else
			{
				num3 = 1473163551;
				num79 = num3;
			}
			continue;
			IL_0e78:
			int num80;
			if (text3 != "--unlock")
			{
				num3 = 468642120;
				num80 = num3;
			}
			else
			{
				num3 = 818783637;
				num80 = num3;
			}
			continue;
			IL_0349:
			if (!flag4)
			{
				num3 = ((int)num4 * -640388322) ^ 0xF6D36AB;
				continue;
			}
			text15 = "OK: ";
			goto IL_10bc;
			IL_13a5:
			int num81;
			if (!(text3 != "--lic-activate"))
			{
				num3 = 818783637;
				num81 = num3;
			}
			else
			{
				num3 = 696224773;
				num81 = num3;
			}
			continue;
			IL_0648:
			int num82;
			if (!(text3 != "--restore-files"))
			{
				num3 = 818783637;
				num82 = num3;
			}
			else
			{
				num3 = 1701517071;
				num82 = num3;
			}
			continue;
			IL_0e54:
			int num83;
			if (text3 != "--clean-packs")
			{
				num3 = 2082926797;
				num83 = num3;
			}
			else
			{
				num3 = 818783637;
				num83 = num3;
			}
			continue;
			IL_1381:
			int num84;
			if (text3 != "--boot-off")
			{
				num3 = 23298281;
				num84 = num3;
			}
			else
			{
				num3 = 818783637;
				num84 = num3;
			}
			continue;
			IL_0a59:
			int num85;
			if (_dj._Lf() != null)
			{
				num3 = 1903484122;
				num85 = num3;
			}
			else
			{
				num3 = 730527380;
				num85 = num3;
			}
			continue;
			IL_0755:
			int num86;
			if (text3 != "--guard-icons")
			{
				num3 = 412087021;
				num86 = num3;
			}
			else
			{
				num3 = 818783637;
				num86 = num3;
			}
			continue;
			IL_1313:
			int num87;
			if (!(P_0[num7] == "--no-start"))
			{
				num3 = 1511025795;
				num87 = num3;
			}
			else
			{
				num3 = 1569513793;
				num87 = num3;
			}
			continue;
			IL_0e1d:
			int num88;
			if (text3 != "--start")
			{
				num3 = 286895288;
				num88 = num3;
			}
			else
			{
				num3 = 818783637;
				num88 = num3;
			}
			continue;
			IL_046b:
			int num89;
			if (text3 == "--plan-check")
			{
				num3 = 1715783364;
				num89 = num3;
			}
			else
			{
				num3 = 1992911740;
				num89 = num3;
			}
			continue;
			IL_12f9:
			if (text11 == null)
			{
				text16 = "(本机没有令牌 —— 还没激活)";
				goto IL_0c35;
			}
			num3 = (int)((num4 * 1023612746) ^ 0x14D49C29);
			continue;
			IL_0996:
			int num90;
			if (num11 < list2.Count)
			{
				num3 = 1380621660;
				num90 = num3;
			}
			else
			{
				num3 = 1743106145;
				num90 = num3;
			}
			continue;
			IL_0d90:
			int num91;
			if (text3 != "--engine-off")
			{
				num3 = 324866554;
				num91 = num3;
			}
			else
			{
				num3 = 818783637;
				num91 = num3;
			}
			continue;
			IL_12be:
			int num92;
			if (text3 != "--watch-text")
			{
				num3 = 1312042195;
				num92 = num3;
			}
			else
			{
				num3 = 818783637;
				num92 = num3;
			}
			continue;
			IL_0536:
			int num93;
			if (text6 == null)
			{
				num3 = 2435456;
				num93 = num3;
			}
			else
			{
				num3 = 186752300;
				num93 = num3;
			}
			continue;
			IL_0731:
			int num94;
			if (!(text3 == "--lic-token"))
			{
				num3 = 115975793;
				num94 = num3;
			}
			else
			{
				num3 = 1716495176;
				num94 = num3;
			}
			continue;
			IL_1275:
			int num95;
			if (num7 < P_0.Length)
			{
				num3 = 1687462990;
				num95 = num3;
			}
			else
			{
				num3 = 1292207840;
				num95 = num3;
			}
			continue;
			IL_0d6c:
			int num96;
			if (!(text3 != "--allow-update"))
			{
				num3 = 818783637;
				num96 = num3;
			}
			else
			{
				num3 = 1276743666;
				num96 = num3;
			}
		}
		goto IL_0047;
		IL_1a3a:
		int num97;
		string[] array5 = default;
		string text17 = default;
		int num98 = default;
		int num99 = default;
		bool flag5 = default;
		while (true)
		{
			uint num4;
			switch ((num4 = (uint)(num97 ^ 0x4AE821A1)) % 14)
			{
			case 11u:
				break;
			case 10u:
				array5[2] = "core.dat";
				num97 = 1656202990;
				continue;
			case 8u:
				array2[3] = text17;
				num97 = (int)(num4 * 1758944267) ^ -1889238890;
				continue;
			case 3u:
				num98 = 0;
				num99 = 0;
				num97 = (int)((num4 * 1462524724) ^ 0x236B08E7);
				continue;
			case 13u:
				array2[0] = "crack hit=";
				array2[1] = flag5;
				num97 = 1994934592;
				continue;
			case 2u:
				array5[0] = _pd._gM;
				array5[1] = _pd._Rf;
				num97 = (int)(num4 * 497341413) ^ -1690304057;
				continue;
			case 1u:
				array2[2] = " why=";
				num97 = 1805652429;
				continue;
			case 7u:
				goto IL_1b26;
			case 12u:
				return 0;
			case 4u:
				goto IL_1b58;
			case 5u:
				_te(string.Concat(array2));
				return 0;
			case 0u:
				flag5 = _pl._1e(out text17);
				array2 = new object[4];
				num97 = ((int)num4 * -921590063) ^ -745410292;
				continue;
			case 6u:
				_te("=== 发布前自检 ===");
				array5 = new string[3];
				num97 = 1346183725;
				continue;
			default:
				goto IL_1be0;
			}
			break;
			IL_1b26:
			if (text3 == "--selftest")
			{
				num97 = 2034444168;
				continue;
			}
			goto IL_305b;
		}
		goto IL_1a35;
		IL_6a3b:
		string text18 = default;
		_pl._uG(text18, 0L, out var text19);
		_te("[只读锁] " + text19);
		string directoryName = default;
		try
		{
			string text20 = _pl._7c(directoryName);
			while (true)
			{
				IL_6a64:
				int num100 = 1115943775;
				while (true)
				{
					uint num4;
					switch ((num4 = (uint)(num100 ^ 0x4AE821A1)) % 5)
					{
					case 2u:
						break;
					default:
						goto end_IL_6a69;
					case 1u:
						_te("已删除 ini: " + text20);
						num100 = 63347525;
						continue;
					case 0u:
						File.Delete(text20);
						num100 = (int)((num4 * 574950492) ^ 0x7E256873);
						continue;
					case 4u:
					{
						int num101;
						int num102;
						if (!File.Exists(text20))
						{
							num101 = 505159781;
							num102 = num101;
						}
						else
						{
							num101 = 1521503402;
							num102 = num101;
						}
						num100 = num101 ^ (int)(num4 * 1164429936);
						continue;
					}
					case 3u:
						goto end_IL_6a69;
					}
					goto IL_6a64;
					continue;
					end_IL_6a69:
					break;
				}
				break;
			}
		}
		catch (Exception ex)
		{
			while (true)
			{
				IL_6ae8:
				int num103 = 790139855;
				while (true)
				{
					uint num4;
					switch ((num4 = (uint)(num103 ^ 0x4AE821A1)) % 3)
					{
					case 0u:
						break;
					default:
						goto end_IL_6aed;
					case 2u:
						goto IL_6b0b;
					case 1u:
						goto end_IL_6aed;
					}
					goto IL_6ae8;
					IL_6b0b:
					_te("删 ini 失败(可忽略): " + ex.Message);
					num103 = 119365131;
					continue;
					end_IL_6aed:
					break;
				}
				break;
			}
		}
		_pl._Ne("");
		goto IL_6b37;
		IL_4597:
		bool flag6 = default;
		if (flag6)
		{
			try
			{
				string text21 = _pl._DI();
				if (text21 != null)
				{
					string text22 = default;
					string directoryName2 = default;
					while (true)
					{
						IL_45ac:
						int num104 = 1088584587;
						while (true)
						{
							uint num4;
							object obj2;
							switch ((num4 = (uint)(num104 ^ 0x4AE821A1)) % 7)
							{
							case 0u:
								break;
							default:
								goto end_IL_45b1;
							case 4u:
								_pl._ZF(text22, _pl._0F(text22), true);
								_te("已把登录器的自动修复关掉 (不然它会把文字包下回来顶掉)");
								num104 = 1876532025;
								continue;
							case 3u:
							{
								int num105;
								int num106;
								if (text22 != null)
								{
									num105 = -1113708130;
									num106 = num105;
								}
								else
								{
									num105 = -344883337;
									num106 = num105;
								}
								num104 = num105 ^ (int)(num4 * 974740158);
								continue;
							}
							case 6u:
							{
								int num107;
								int num108;
								if (!_pl._yD(text22))
								{
									num107 = -1419511626;
									num108 = num107;
								}
								else
								{
									num107 = -843695917;
									num108 = num107;
								}
								num104 = num107 ^ ((int)num4 * -1425367158);
								continue;
							}
							case 1u:
								obj2 = Path.GetDirectoryName(directoryName2);
								goto IL_4653;
							case 5u:
								directoryName2 = Path.GetDirectoryName(text21);
								if (directoryName2 == null)
								{
									obj2 = null;
									goto IL_4653;
								}
								num104 = (int)(num4 * 352691807) ^ -917113690;
								continue;
							case 2u:
								goto end_IL_45b1;
								IL_4653:
								text22 = (string)obj2;
								num104 = 127732120;
								continue;
							}
							goto IL_45ac;
							continue;
							end_IL_45b1:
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
		if (!flag6)
		{
			goto IL_468b;
		}
		goto IL_4e84;
		IL_2326:
		int num109;
		string text33 = default;
		string text40 = default;
		bool flag7 = default;
		string text31 = default;
		List<string> list3 = default;
		bool flag9 = default;
		string text42 = default;
		string text32 = default;
		string text48 = default;
		string text23 = default;
		bool flag11 = default;
		List<_pl._6e> list4 = default;
		string text36 = default;
		List<_pl._EB> list5 = default;
		string text54 = default;
		string text46 = default;
		string text29 = default;
		_pl._6e _6e = default;
		string text51 = default;
		string text43 = default;
		int num145 = default;
		long num128 = default;
		int num141 = default;
		long num142 = default;
		long num138 = default;
		bool flag8 = default;
		string text27 = default;
		bool flag10 = default;
		string text34 = default;
		int num118 = default;
		int num121 = default;
		string text24 = default;
		string text28 = default;
		_pl._EB eB = default;
		bool flag12 = default;
		string text53 = default;
		bool flag13 = default;
		byte[] array6 = default;
		string text41 = default;
		string text49 = default;
		string text45 = default;
		string text37 = default;
		string text38 = default;
		bool flag14 = default;
		string text57 = default;
		bool flag15 = default;
		string text58 = default;
		string text61 = default;
		bool flag16 = default;
		while (true)
		{
			uint num4;
			string text52;
			string text47;
			string text35;
			object obj5;
			string text44;
			object obj6;
			string text50;
			string text26;
			string text25;
			string text30;
			object obj4;
			switch ((num4 = (uint)(num109 ^ 0x4AE821A1)) % 250)
			{
			case 236u:
				break;
			case 223u:
				goto IL_2727;
			case 129u:
				_te("本机授权记录已清除 (下次打开要重新激活)。");
				num109 = 1889632581;
				continue;
			case 42u:
				_te("用法: aclos_cli.exe --download <语言码>          例: aclos_cli.exe --download ja_JP");
				_te("      aclos_cli.exe --fast-download <语言码>    只留这一个语言 (最快, 但其它语言的包会被删掉)");
				num109 = 1777816612;
				continue;
			case 25u:
				_te("错误: " + text33);
				return 13;
			case 109u:
			{
				int num133;
				int num134;
				if (text40 != null)
				{
					num133 = -1463457737;
					num134 = num133;
				}
				else
				{
					num133 = -380084137;
					num134 = num133;
				}
				num109 = num133 ^ (int)(num4 * 1127293898);
				continue;
			}
			case 1u:
			{
				int num137 = _pl._nb();
				_te("[文字] 登录器在跑 (旧配置) —— 已关掉 " + num137 + " 个, 等会重开会读到新配置。");
				num109 = 1816903458;
				continue;
			}
			case 119u:
			{
				int num169;
				int num170;
				if (flag7)
				{
					num169 = -124056337;
					num170 = num169;
				}
				else
				{
					num169 = -2067273502;
					num170 = num169;
				}
				num109 = num169 ^ ((int)num4 * -942337223);
				continue;
			}
			case 9u:
				goto IL_281b;
			case 94u:
				return 0;
			case 82u:
				text31 = text2;
				num109 = 1625024498;
				continue;
			case 16u:
				return 15;
			case 104u:
				goto IL_286f;
			case 46u:
				return 16;
			case 20u:
				text40 = _pl._L(true, (string text132) =>
				{
					_te(text132);
				});
				num109 = 623442992;
				continue;
			case 139u:
				_te("游戏 Paks 目录: " + (_pl._vC() ?? "未找到"));
				num109 = 1718877120;
				continue;
			case 85u:
				_te("撤销: aclos_cli.exe --restore-text   (改文字期间别点登录器的「立即修复」)");
				num109 = 757183696;
				continue;
			case 36u:
				list3.Add(text2);
				num109 = 762962318;
				continue;
			case 208u:
				if (!flag9)
				{
					num109 = (int)(num4 * 1600795429) ^ -705289551;
					continue;
				}
				text52 = "[下载成功] " + text42;
				goto IL_39ae;
			case 182u:
				return 30;
			case 240u:
				flag6 = _pl._6F(text32, text2, true, out text48);
				if (!flag6)
				{
					num109 = 2103752207;
					continue;
				}
				text47 = "[成功] " + text48;
				goto IL_2b28;
			case 112u:
				goto IL_2975;
			case 87u:
				goto IL_29a5;
			case 116u:
				return 30;
			case 226u:
				_te("   请先重装 " + (_pl._WK() ?? "VALORANT_CN_installer_v2.13.1.393.exe") + ", 再 --mod-launcher。");
				return 23;
			case 229u:
				goto IL_2a0e;
			case 71u:
				goto IL_2a4b;
			case 193u:
				_te("错误: 找不到游戏 Paks 目录。");
				num109 = 744880650;
				continue;
			case 26u:
				_te("用法: aclos_cli.exe --text <文字语言>     例: aclos_cli.exe --text ja-JP");
				_te("      aclos_cli.exe --restore-text      还原成官方中文");
				_te("文字语言(18 种): " + string.Join(" ", _pl._kc));
				num109 = 219344785;
				continue;
			case 162u:
				_te("盘上已有语言包: " + _pl._lE(text23));
				_te("目标语言包现在: " + _pl._3h(text23, text2));
				_te("");
				num109 = 1271249187;
				continue;
			case 0u:
				text47 = "[失败] " + text48;
				goto IL_2b28;
			case 56u:
				array2[1] = ((num98 == 0) ? "通过" : "未通过");
				num109 = 1872251373;
				continue;
			case 245u:
				array2[2] = " 种语言包, 占 ";
				num109 = 644573383;
				continue;
			case 244u:
				_te("正在扫所有固定盘找游戏 (先看常见位置, 再有限深度扫盘) ...");
				num109 = 589928077;
				continue;
			case 147u:
				if (!flag11)
				{
					num109 = (int)((num4 * 554260690) ^ 0xE3680E4);
					continue;
				}
				text35 = "[成功] ";
				goto IL_3ab6;
			case 181u:
				array2[1] = list4.Count;
				num109 = (int)((num4 * 471087365) ^ 0x1AB6EF2D);
				continue;
			case 57u:
			{
				int num112;
				int num113;
				if (text23 == null)
				{
					num112 = -1080061634;
					num113 = num112;
				}
				else
				{
					num112 = -19388969;
					num113 = num112;
				}
				num109 = num112 ^ (int)(num4 * 2091618026);
				continue;
			}
			case 77u:
				goto IL_2be6;
			case 228u:
			{
				int num165;
				int num166;
				if (text36 != null)
				{
					num165 = -1936299294;
					num166 = num165;
				}
				else
				{
					num165 = -464285508;
					num166 = num165;
				}
				num109 = num165 ^ ((int)num4 * -882493398);
				continue;
			}
			case 133u:
				return 14;
			case 143u:
				_te(string.Concat(array5));
				num109 = ((int)num4 * -1243252189) ^ 0x6EAF7891;
				continue;
			case 68u:
				return 32;
			case 48u:
				obj5 = null;
				goto IL_2c80;
			case 52u:
				_te("共找到 " + list5.Count + " 个 app.asar:");
				num109 = 1238364844;
				continue;
			case 184u:
				return 0;
			case 59u:
				_te("游戏正在运行 —— 先完全退出游戏再下载语言包。");
				num109 = 1931515338;
				continue;
			case 168u:
				_pl._3A(text40, out text54);
				num109 = 1182873063;
				continue;
			case 4u:
			{
				int num160 = _pl._R(_pl._DI(), out text46);
				if (num160 <= 0)
				{
					num109 = 1364503346;
					continue;
				}
				text44 = "[成功] 搬走了 " + num160 + " 个备份文件";
				goto IL_3cd4;
			}
			case 7u:
				list3 = new List<string>();
				num109 = 682581831;
				continue;
			case 33u:
				return 0;
			case 183u:
				array5[0] = "  ";
				num109 = 969768574;
				continue;
			case 160u:
				return 14;
			case 28u:
				goto IL_2d6e;
			case 164u:
				if (text29 == null)
				{
					num109 = ((int)num4 * -1343611269) ^ 0x3C4E1C52;
					continue;
				}
				obj6 = _pl._Og(File.ReadAllBytes(text29));
				goto IL_2f7e;
			case 206u:
				array5[0] = "  ";
				array5[1] = (_6e._TL ? "[正在用]" : "        ");
				num109 = 348045272;
				continue;
			case 163u:
				_te("盘上一个语言包都没有 —— 先点【切换语音】(或 --download <语言码>) 下一个。");
				return 0;
			case 243u:
				goto IL_2dfa;
			case 221u:
				array2 = new object[5] { "=== 结果: ", null, null, null, null };
				num109 = 695995127;
				continue;
			case 114u:
				_te("!! 语言包没下到: 继续换的话只有文字会变, 角色还是中文语音。");
				num109 = 577547856;
				continue;
			case 6u:
				text50 = text51 ?? text43;
				goto IL_2e53;
			case 121u:
			{
				int num146;
				int num147;
				if (text2 != null)
				{
					num146 = 2083451871;
					num147 = num146;
				}
				else
				{
					num146 = 1303601164;
					num147 = num146;
				}
				num109 = num146 ^ (int)(num4 * 727451922);
				continue;
			}
			case 101u:
				_6e = list4[num145];
				num128 += _6e._kL;
				num109 = 50440221;
				continue;
			case 242u:
				array5[3] = ((num141 == 1) ? ("限时到 " + _dj._Y(num142)) : "永久");
				array5[4] = " · 签发 ";
				num109 = 7912432;
				continue;
			case 234u:
				_te(text46);
				num109 = (int)((num4 * 1632461413) ^ 0x56202A);
				continue;
			case 100u:
				goto IL_2f02;
			case 37u:
				goto IL_2f26;
			case 173u:
				array5[5] = _dj._Y(num138);
				num109 = ((int)num4 * -302855067) ^ -1165929381;
				continue;
			case 67u:
				return 0;
			case 45u:
				obj6 = null;
				goto IL_2f7e;
			case 197u:
				if (!flag8)
				{
					num109 = (int)((num4 * 231886335) ^ 0x1E73CF9E);
					continue;
				}
				text26 = "[成功] " + text27;
				goto IL_446f;
			case 158u:
				return 0;
			case 73u:
				goto IL_2fb0;
			case 90u:
				_te(string.Concat(array5));
				num109 = (int)((num4 * 1607300143) ^ 0x47C0C563);
				continue;
			case 154u:
				_te("令牌无效 (签名或格式不对) —— 不是本机这台服务器签的。");
				num109 = 706328917;
				continue;
			case 35u:
				goto IL_300a;
			case 169u:
				array5[2] = " · ";
				num109 = 376447285;
				continue;
			case 235u:
				_te("      例: aclos_cli.exe --setgame \"D:\\WWQY\\Tencent Games\\VALORANT\\live\"");
				num109 = 942287785;
				continue;
			case 72u:
				goto IL_305b;
			case 17u:
				_te("游戏 Paks 目录: " + (text32 ?? "未找到"));
				num109 = 1224148540;
				continue;
			case 210u:
				goto IL_30a9;
			case 247u:
				goto IL_30ce;
			case 10u:
				goto IL_30f2;
			case 61u:
				_te("");
				num109 = ((int)num4 * -1445871529) ^ 0x75F49BF8;
				continue;
			case 106u:
				_te("游戏正在运行 —— 先完全退出游戏再清理语言包。");
				num109 = 1181072587;
				continue;
			case 11u:
				_te("语言码: " + string.Join(" ", _z._8m));
				num109 = 1177761346;
				continue;
			case 175u:
				goto IL_3178;
			case 141u:
				text2 = text6;
				num109 = (int)(num4 * 750876015) ^ -395747764;
				continue;
			case 176u:
				return 15;
			case 86u:
				goto IL_31c7;
			case 204u:
				_te("没扫到游戏目录 —— 请用 --setgame <目录> 自己指定 (那个目录里要有 ShooterGame 文件夹)。");
				num109 = 1928593236;
				continue;
			case 233u:
			{
				int num126;
				int num127;
				if (flag10)
				{
					num126 = 2076840375;
					num127 = num126;
				}
				else
				{
					num126 = 394349130;
					num127 = num126;
				}
				num109 = num126 ^ (int)(num4 * 638278435);
				continue;
			}
			case 80u:
				list5 = _pl._dg();
				num109 = (int)((num4 * 507929785) ^ 0x653965DB);
				continue;
			case 230u:
				goto IL_3238;
			case 21u:
			{
				int num124;
				int num125;
				if (text34 != null)
				{
					num124 = -1204721636;
					num125 = num124;
				}
				else
				{
					num124 = -1869722796;
					num125 = num124;
				}
				num109 = num124 ^ ((int)num4 * -28854304);
				continue;
			}
			case 126u:
				num118 = 0;
				num109 = ((int)num4 * -133930739) ^ 0x3DA8DB66;
				continue;
			case 83u:
				_te("跳过| 未激活, 资源包内脚本校验跳过");
				num109 = 1025723229;
				continue;
			case 123u:
				num121++;
				num109 = (int)(num4 * 1743518333) ^ -1547656770;
				continue;
			case 202u:
				goto IL_32c3;
			case 79u:
				goto IL_32e7;
			case 190u:
				goto IL_330b;
			case 103u:
				text3 = text31;
				num109 = ((int)num4 * -1224029134) ^ 0x13ABAB8A;
				continue;
			case 125u:
				array2[4] = "。";
				_te(string.Concat(array2));
				num109 = 2125915043;
				continue;
			case 91u:
				return 15;
			case 130u:
				goto IL_33b2;
			case 179u:
			{
				int num116;
				int num117;
				if (!_pl._ul())
				{
					num116 = 1785029952;
					num117 = num116;
				}
				else
				{
					num116 = 592811749;
					num117 = num116;
				}
				num109 = num116 ^ ((int)num4 * -1532801014);
				continue;
			}
			case 118u:
				flag7 = _pl._zk(out text24);
				if (!flag7)
				{
					num109 = (int)(num4 * 454097152) ^ -1267448328;
					continue;
				}
				text25 = "[成功] ";
				goto IL_43b0;
			case 157u:
				return 15;
			case 40u:
			{
				int num167;
				int num168;
				if (Array.IndexOf(_z._8m, text2) >= 0)
				{
					num167 = -1966356984;
					num168 = num167;
				}
				else
				{
					num167 = -1927665029;
					num168 = num167;
				}
				num109 = num167 ^ ((int)num4 * -471729748);
				continue;
			}
			case 8u:
				return 0;
			case 225u:
				text28 = _pl._vC();
				_te("游戏 Paks 目录: " + (text28 ?? "未找到"));
				num109 = 1839461623;
				continue;
			case 29u:
				goto IL_3492;
			case 23u:
				goto IL_34ad;
			case 89u:
				text23 = _pl._vC();
				num109 = 119275015;
				continue;
			case 19u:
				_te("");
				_te("只列不删。要删: aclos_cli.exe --clean-packs <语言码>   或   aclos_cli.exe --clean-packs all");
				_te("(正在用的那个永远不会删; 删的只是语言包文件, 不动 rpatch 数据库。)");
				num109 = 1420744172;
				continue;
			case 117u:
			{
				int num163;
				int num164;
				if (!_pl._Nb())
				{
					num163 = -1958811340;
					num164 = num163;
				}
				else
				{
					num163 = -507832314;
					num164 = num163;
				}
				num109 = num163 ^ ((int)num4 * -2007970729);
				continue;
			}
			case 195u:
				goto IL_352b;
			case 207u:
				_te("下一步: 换语言 -> aclos_cli.exe " + text2 + " \"<app.asar 路径>\"  ; 然后 --block-update ; 再启动游戏。");
				num109 = 1694218971;
				continue;
			case 144u:
				return 14;
			case 38u:
				goto IL_358a;
			case 186u:
			{
				int num161;
				int num162;
				if (text51 == null)
				{
					num161 = -490570687;
					num162 = num161;
				}
				else
				{
					num161 = -1825636140;
					num162 = num161;
				}
				num109 = num161 ^ ((int)num4 * -783335031);
				continue;
			}
			case 140u:
				num145 = 0;
				num109 = (int)(num4 * 2020339651) ^ -84006226;
				continue;
			case 12u:
				goto IL_35e0;
			case 62u:
				_te("[成功] " + text54);
				num109 = 150898686;
				continue;
			case 39u:
				if (text43 == text51)
				{
					text50 = text43;
					goto IL_2e53;
				}
				num109 = (int)((num4 * 207590644) ^ 0x4EDC231B);
				continue;
			case 217u:
				text30 = _pl._DI();
				goto IL_364b;
			case 2u:
				return 0;
			case 231u:
				num109 = (int)((num4 * 1474236522) ^ 0x53EC141F);
				continue;
			case 22u:
				_dj._TI();
				num109 = (int)((num4 * 1870032417) ^ 0x75510B34);
				continue;
			case 131u:
				num109 = (int)(num4 * 657496475) ^ -1265629941;
				continue;
			case 44u:
				array5[2] = eB._UC;
				array5[3] = "  版本 ";
				array5[4] = ((eB._Ik == null) ? "?" : eB._Ik);
				num109 = 130880913;
				continue;
			case 127u:
				array2[0] = "共 ";
				num109 = 1921758500;
				continue;
			case 128u:
				flag12 = _pl._8H(text2, out text53, (string text132) =>
				{
					_te(text132);
				}, null, flag13);
				_te("");
				num109 = 453093165;
				continue;
			case 98u:
			{
				int num158;
				int num159;
				if (array6.Length > 1000)
				{
					num158 = -480309157;
					num159 = num158;
				}
				else
				{
					num158 = -2075379892;
					num159 = num158;
				}
				num109 = num158 ^ (int)(num4 * 3916843);
				continue;
			}
			case 5u:
				goto IL_375c;
			case 55u:
				_te("");
				num109 = (int)(num4 * 1414609995) ^ -461126819;
				continue;
			case 224u:
				array2[2] = " (提醒 ";
				num109 = 381553338;
				continue;
			case 189u:
			{
				int num156;
				int num157;
				if (text32 == null)
				{
					num156 = 1300311142;
					num157 = num156;
				}
				else
				{
					num156 = 869014684;
					num157 = num156;
				}
				num109 = num156 ^ ((int)num4 * -1584106658);
				continue;
			}
			case 34u:
				array5[8] = _pl._HI(_6e._kL);
				num109 = (int)((num4 * 2005767297) ^ 0x70FF85FB);
				continue;
			case 142u:
				flag10 = _dj._lm(text2, out text41, out num141, out num142, out num138);
				num109 = (int)((num4 * 118748360) ^ 0x537AE1BC);
				continue;
			case 49u:
				obj4 = null;
				goto IL_382c;
			case 219u:
				array5[2] = " ";
				num109 = 1311959051;
				continue;
			case 66u:
				text36 = _pl._vC();
				num109 = ((int)num4 * -772102348) ^ 0x53B9C277;
				continue;
			case 18u:
				return 44;
			case 166u:
				array5 = new string[9];
				num109 = ((int)num4 * -172162157) ^ -1998070119;
				continue;
			case 146u:
			{
				int num154;
				int num155;
				if (!flag6)
				{
					num154 = 1505190773;
					num155 = num154;
				}
				else
				{
					num154 = 689831230;
					num155 = num154;
				}
				num109 = num154 ^ (int)(num4 * 1816909118);
				continue;
			}
			case 93u:
				return 13;
			case 24u:
				text34 = _pl._vK(text2, out text33);
				num109 = 787288862;
				continue;
			case 159u:
				goto IL_38e5;
			case 246u:
				num145++;
				num109 = (int)((num4 * 1804263736) ^ 0x2A0C9A1);
				continue;
			case 60u:
				goto IL_3927;
			case 132u:
			{
				int num152;
				int num153;
				if (!_pl._nf(_pl._oG(text49)))
				{
					num152 = 191908616;
					num153 = num152;
				}
				else
				{
					num152 = 1280662612;
					num153 = num152;
				}
				num109 = num152 ^ (int)(num4 * 893498775);
				continue;
			}
			case 115u:
			{
				int num150;
				int num151;
				if (flag11)
				{
					num150 = 1589985419;
					num151 = num150;
				}
				else
				{
					num150 = 1584104016;
					num151 = num150;
				}
				num109 = num150 ^ ((int)num4 * -2121518905);
				continue;
			}
			case 196u:
				text52 = "[下载失败] " + text42;
				goto IL_39ae;
			case 53u:
				_te("!! 你的登录器不是 2.13 (是 " + (_pl._oG(text49) ?? "未识别") + "): 语言包能下, 但游戏里配音不会变。");
				num109 = 1757171995;
				continue;
			case 107u:
				_te("错误: 找不到游戏 Paks 目录。");
				return 13;
			case 192u:
				goto IL_3a0e;
			case 191u:
				goto IL_3a32;
			case 249u:
				_te("错误: 后面要跟一个卡密。用法: aclos_cli.exe --lic-activate VOCS-XXXXX-XXXXX-XXXXX-XXXXX-XXXXXXXX");
				num109 = 885438938;
				continue;
			case 54u:
				_te("游戏正在运行 —— 先完全退出游戏。");
				num109 = 1973637603;
				continue;
			case 161u:
				text35 = "[失败] ";
				goto IL_3ab6;
			case 222u:
			{
				int num148;
				int num149;
				if (Array.IndexOf(_z._8m, text2) >= 0)
				{
					num148 = 259206177;
					num149 = num148;
				}
				else
				{
					num148 = 2020890786;
					num149 = num148;
				}
				num109 = num148 ^ ((int)num4 * -611916963);
				continue;
			}
			case 216u:
				return 16;
			case 92u:
				return 24;
			case 172u:
				return 0;
			case 209u:
				text32 = _pl._vC();
				num109 = 1484748862;
				continue;
			case 47u:
				num109 = (int)((num4 * 1213472369) ^ 0x1DFA02B6);
				continue;
			case 213u:
				return 0;
			case 51u:
			{
				int num143;
				int num144;
				if (text2 == null)
				{
					num143 = -1440788853;
					num144 = num143;
				}
				else
				{
					num143 = -50829929;
					num144 = num143;
				}
				num109 = num143 ^ (int)(num4 * 1506940273);
				continue;
			}
			case 211u:
				_te("--- 第 1 步 / 共 2 步: 下载 " + text31 + " 语言包 ---");
				num109 = 280501212;
				continue;
			case 194u:
			{
				int num139;
				int num140;
				if (list4.Count == 0)
				{
					num139 = 424290516;
					num140 = num139;
				}
				else
				{
					num139 = 313757004;
					num140 = num139;
				}
				num109 = num139 ^ (int)(num4 * 275851254);
				continue;
			}
			case 149u:
				return 15;
			case 215u:
				array5[1] = ((num121 == 0) ? "[选用] " : "       ");
				num109 = 1092345651;
				continue;
			case 153u:
				if (text45 != null)
				{
					obj5 = _pl._0F(text45);
					goto IL_2c80;
				}
				num109 = (int)((num4 * 1269523273) ^ 0x6D10E9A0);
				continue;
			case 135u:
				num118++;
				num109 = ((int)num4 * -554385620) ^ 0x3C0A3CF2;
				continue;
			case 136u:
				eB = list5[num121];
				num109 = 56234067;
				continue;
			case 81u:
				num121 = 0;
				num109 = (int)((num4 * 2052906080) ^ 0x4DF25AC8);
				continue;
			case 110u:
				array2 = new object[5];
				num109 = ((int)num4 * -1600105963) ^ -752985808;
				continue;
			case 111u:
				_te("游戏 Paks 目录: " + text36);
				num109 = 1694626112;
				continue;
			case 75u:
				text44 = "备份已经集中好了, 没有要搬的";
				goto IL_3cd4;
			case 214u:
			{
				int num135;
				int num136;
				if (text43 == null)
				{
					num135 = -417145077;
					num136 = num135;
				}
				else
				{
					num135 = -858840261;
					num136 = num135;
				}
				num109 = num135 ^ (int)(num4 * 1253396849);
				continue;
			}
			case 13u:
				_te("盘上的语言包 (当前游戏用的: " + (text37 ?? "?") + "):");
				num109 = 1143284424;
				continue;
			case 43u:
				flag9 = _pl._8H(text31, out text42, (string text132) =>
				{
					_te(text132);
				});
				num109 = 679034206;
				continue;
			case 170u:
				array5[1] = text41;
				num109 = (int)((num4 * 187049409) ^ 0x6A3DFC66);
				continue;
			case 95u:
				_te("(已记录; 以后进游戏: 双击桌面【" + _pl._9C() + "】直接进游戏)");
				num109 = 1075855701;
				continue;
			case 105u:
				num98++;
				num109 = (int)(num4 * 2106751021) ^ -827395671;
				continue;
			case 74u:
			{
				ref string reference = ref array5[5];
				string text39;
				if (eB._7m)
				{
					text39 = "  [★正在使用]";
				}
				else
				{
					text39 = (eB._aI ? "  [有游戏]" : "  [无游戏/残留]");
				}
				reference = text39;
				_te(string.Concat(array5));
				num109 = 100519638;
				continue;
			}
			case 174u:
				_te("游戏正在运行 —— 先完全退出游戏再改文字。");
				num109 = 401316251;
				continue;
			case 122u:
				goto IL_3e24;
			case 155u:
				_te("现在文字状态: " + _pl._vh(text32));
				num109 = 1857902113;
				continue;
			case 96u:
				return 31;
			case 152u:
				_te("OK  | core.dat 内 upd.js " + array6.Length + " 字节 (已加密)");
				num109 = 2125625724;
				continue;
			case 248u:
				num109 = ((int)num4 * -1799217913) ^ 0x7270DD86;
				continue;
			case 27u:
				num128 = 0L;
				num109 = ((int)num4 * -229075846) ^ 0x73D0C8F3;
				continue;
			case 50u:
				goto IL_3ef1;
			case 32u:
			{
				int num131;
				int num132;
				if (text2 != null)
				{
					num131 = 633440737;
					num132 = num131;
				}
				else
				{
					num131 = 90856056;
					num132 = num131;
				}
				num109 = num131 ^ ((int)num4 * -159474908);
				continue;
			}
			case 237u:
			{
				int num129;
				int num130;
				if (_pl._GJ(text2) >= 0)
				{
					num129 = -1866637076;
					num130 = num129;
				}
				else
				{
					num129 = -601451646;
					num130 = num129;
				}
				num109 = num129 ^ (int)(num4 * 26901285);
				continue;
			}
			case 180u:
				goto IL_3f5b;
			case 78u:
				goto IL_3f73;
			case 212u:
				array5 = new string[6];
				num109 = (int)(num4 * 1396107563) ^ -1172231146;
				continue;
			case 178u:
				goto IL_3fa8;
			case 138u:
				goto IL_3fcc;
			case 201u:
				return 0;
			case 15u:
				goto IL_3ffc;
			case 76u:
				return 13;
			case 69u:
				goto IL_4034;
			case 167u:
				flag11 = _pl._bE(text36, list3, text37, out text38, (string text132) =>
				{
					_te(text132);
				});
				num109 = 1472669162;
				continue;
			case 124u:
				goto IL_4085;
			case 99u:
				_te("错误: 找不到游戏 Paks 目录。");
				num109 = 192424295;
				continue;
			case 84u:
				array2[3] = _pl._HI(num128);
				num109 = (int)((num4 * 63196566) ^ 0x6A91274E);
				continue;
			case 203u:
				array5[4] = "   语音 ";
				array5[5] = _pl._HI(_6e._yh);
				array5[6] = ((_6e._hK > 0) ? (" + 文字 " + _pl._HI(_6e._hK)) : "");
				num109 = 837901035;
				continue;
			case 65u:
				_te("--- 第 2 步 / 共 2 步: 换语言 ---");
				num109 = 674705558;
				continue;
			case 232u:
			{
				int num122;
				int num123;
				if (!flag9)
				{
					num122 = 1620339079;
					num123 = num122;
				}
				else
				{
					num122 = 980269442;
					num123 = num122;
				}
				num109 = num122 ^ ((int)num4 * -432300069);
				continue;
			}
			case 205u:
				_te("用法: aclos_cli.exe --mod-lang <语言码>     例: aclos_cli.exe --mod-lang ja_JP");
				_te("语言码: " + string.Join(" ", _z._8m));
				num109 = 1067149081;
				continue;
			case 188u:
				_te("未激活: 先跑 --lic-status 看机器码, 再跑 --lic-activate <卡密>。");
				num109 = 1238488601;
				continue;
			case 238u:
			{
				int num119;
				int num120;
				if (text28 != null)
				{
					num119 = 1281241257;
					num120 = num119;
				}
				else
				{
					num119 = 1632060082;
					num120 = num119;
				}
				num109 = num119 ^ (int)(num4 * 1012652222);
				continue;
			}
			case 113u:
				return 0;
			case 185u:
				_te("错误: 既不是语言码也不是 all: " + text2);
				num109 = 1841548688;
				continue;
			case 30u:
				array5[7] = "   合计 ";
				num109 = 1331168005;
				continue;
			case 198u:
				flag8 = _pl._uk(text32, out text27);
				num109 = ((int)num4 * -1921935343) ^ 0x100551E2;
				continue;
			case 156u:
				list3.Add(list4[num118]._BC);
				num109 = 1043968524;
				continue;
			case 108u:
				return 16;
			case 58u:
				_te("用法: aclos_cli.exe --setgame <游戏目录>");
				num109 = 314004942;
				continue;
			case 171u:
				array5 = new string[6] { "令牌有效: 机器码 ", null, null, null, null, null };
				num109 = 1035865285;
				continue;
			case 151u:
				if (text6 != null)
				{
					text30 = text6;
					goto IL_364b;
				}
				num109 = 47108054;
				continue;
			case 102u:
				if (text29 != null)
				{
					obj4 = Path.GetDirectoryName(Path.GetDirectoryName(text29));
					goto IL_382c;
				}
				num109 = ((int)num4 * -126279151) ^ 0x15509B36;
				continue;
			case 64u:
				_te("盘上已有语言包: " + _pl._lE(text28));
				num109 = 1839684382;
				continue;
			case 3u:
				array2[3] = num99;
				num109 = ((int)num4 * -446975122) ^ 0xEEC3591;
				continue;
			case 187u:
				_te("语言码: " + string.Join(" ", _z._8m));
				num109 = 1897432;
				continue;
			case 70u:
			{
				int num114;
				int num115;
				if (flag8)
				{
					num114 = -139487255;
					num115 = num114;
				}
				else
				{
					num114 = -890921938;
					num115 = num114;
				}
				num109 = num114 ^ ((int)num4 * -1480996135);
				continue;
			}
			case 150u:
				num109 = (int)((num4 * 129185634) ^ 0x3CBD6104);
				continue;
			case 165u:
				return 25;
			case 199u:
				return 16;
			case 63u:
				text25 = "[失败] ";
				goto IL_43b0;
			case 31u:
				_te("错误: 找不到游戏 Paks 目录。");
				num109 = 1114526953;
				continue;
			case 88u:
				array5[3] = _6e._BC;
				num109 = ((int)num4 * -1748662427) ^ -1542054488;
				continue;
			case 137u:
				_te("FAIL| core.dat 里没有 upd.js (或解不开)");
				num109 = 1326970344;
				continue;
			case 220u:
				return 13;
			case 177u:
				goto IL_4428;
			case 148u:
				text26 = "[失败] " + text27;
				goto IL_446f;
			case 97u:
				return 0;
			case 218u:
				_te("极速模式: 只保留 " + text2 + " 的包, 其它语言的包会被 rpatch 删掉。");
				num109 = 886097670;
				continue;
			case 200u:
				goto IL_44af;
			case 120u:
				return 15;
			case 239u:
				return 0;
			case 145u:
				return 13;
			case 227u:
				goto IL_4514;
			case 41u:
				return 0;
			case 14u:
			{
				int num110;
				int num111;
				if (text2 == null)
				{
					num110 = 645859693;
					num111 = num110;
				}
				else
				{
					num110 = 1067409547;
					num111 = num110;
				}
				num109 = num110 ^ ((int)num4 * -217244856);
				continue;
			}
			case 134u:
				_te("游戏 Paks 目录: " + (text23 ?? "未找到"));
				num109 = 1791431718;
				continue;
			default:
				goto IL_4597;
				IL_43b0:
				_te(text25 + text24);
				num109 = 1840727810;
				continue;
				IL_3ab6:
				_te(text35 + text38);
				num109 = 2042521086;
				continue;
				IL_446f:
				_te(text26);
				num109 = 1118309253;
				continue;
				IL_2e53:
				text37 = text50;
				list4 = _pl._iD(text36, text37);
				num109 = 1179282413;
				continue;
				IL_382c:
				text45 = (string)obj4;
				num109 = 227992770;
				continue;
				IL_2b28:
				_te(text47);
				num109 = 194954577;
				continue;
				IL_2f7e:
				text43 = (string)obj6;
				num109 = 832683245;
				continue;
				IL_3cd4:
				_te(text44);
				num109 = 546700461;
				continue;
				IL_364b:
				text29 = text30;
				num109 = 1146393427;
				continue;
				IL_2c80:
				text51 = (string)obj5;
				num109 = 2099537845;
				continue;
				IL_39ae:
				_te(text52);
				num109 = 1859428535;
				continue;
			}
			break;
			IL_4514:
			int num171;
			if (!(text3 == "--lic-verify"))
			{
				num109 = 801385650;
				num171 = num109;
			}
			else
			{
				num109 = 1282691800;
				num171 = num109;
			}
			continue;
			IL_38f1:
			string text55;
			_te(text55);
			int num172;
			if (!flag14)
			{
				num109 = 409504201;
				num172 = num109;
			}
			else
			{
				num109 = 2102764840;
				num172 = num109;
			}
			continue;
			IL_358a:
			int num173;
			if (num145 >= list4.Count)
			{
				num109 = 1136322729;
				num173 = num109;
			}
			else
			{
				num109 = 76636756;
				num173 = num109;
			}
			continue;
			IL_44af:
			int num174;
			if (!(text3 == "--clean-backup"))
			{
				num109 = 383645971;
				num174 = num109;
			}
			else
			{
				num109 = 1157079411;
				num174 = num109;
			}
			continue;
			IL_30f2:
			int num175;
			if (!(text3 == "--lic-activate"))
			{
				num109 = 224172178;
				num175 = num109;
			}
			else
			{
				num109 = 109531250;
				num175 = num109;
			}
			continue;
			IL_2a0e:
			string text56 = "错误: " + text57;
			goto IL_2a2e;
			IL_4428:
			flag13 = text3 == "--fast-download";
			int num176;
			if (text2 != null)
			{
				num109 = 1128184135;
				num176 = num109;
			}
			else
			{
				num109 = 638999283;
				num176 = num109;
			}
			continue;
			IL_352b:
			int num177;
			if (!(text3 == "--download"))
			{
				num109 = 1161797185;
				num177 = num109;
			}
			else
			{
				num109 = 1710545578;
				num177 = num109;
			}
			continue;
			IL_2dfa:
			int num178;
			if (!flag13)
			{
				num109 = 886097670;
				num178 = num109;
			}
			else
			{
				num109 = 1094781863;
				num178 = num109;
			}
			continue;
			IL_4085:
			int num179;
			if (text3 == "--scan")
			{
				num109 = 1123536359;
				num179 = num109;
			}
			else
			{
				num109 = 1065180212;
				num179 = num109;
			}
			continue;
			IL_30ce:
			int num180;
			if (!(text3 == "--lic-clear"))
			{
				num109 = 1046207127;
				num180 = num109;
			}
			else
			{
				num109 = 197735997;
				num180 = num109;
			}
			continue;
			IL_34ad:
			flag15 = _dj._PL(text2, out text57);
			if (flag15)
			{
				text56 = "★ " + text57;
				goto IL_2a2e;
			}
			num109 = 15227820;
			continue;
			IL_4034:
			int num181;
			if (_pl._IM())
			{
				num109 = 822167556;
				num181 = num109;
			}
			else
			{
				num109 = 1816903458;
				num181 = num109;
			}
			continue;
			IL_2a2e:
			_te(text56);
			int num182;
			if (flag15)
			{
				num109 = 1849868124;
				num182 = num109;
			}
			else
			{
				num109 = 93236399;
				num182 = num109;
			}
			continue;
			IL_2727:
			flag14 = _dj._SI(true, out text58);
			if (text58 != null)
			{
				num109 = ((int)num4 * -786705325) ^ -1729830405;
				continue;
			}
			text55 = "复验通过。";
			goto IL_38f1;
			IL_3ffc:
			int num183;
			if (Array.IndexOf(_z._8m, text2) >= 0)
			{
				num109 = 325886911;
				num183 = num109;
			}
			else
			{
				num109 = 123521538;
				num183 = num109;
			}
			continue;
			IL_3492:
			int num184;
			if (_pl._ul())
			{
				num109 = 1588484678;
				num184 = num109;
			}
			else
			{
				num109 = 1022696478;
				num184 = num109;
			}
			continue;
			IL_30a9:
			int num185;
			if (!text2.Equals("all", StringComparison.OrdinalIgnoreCase))
			{
				num109 = 574107262;
				num185 = num109;
			}
			else
			{
				num109 = 1963926041;
				num185 = num109;
			}
			continue;
			IL_3fcc:
			int num186;
			if (!(text3 == "--clean-packs"))
			{
				num109 = 988827837;
				num186 = num109;
			}
			else
			{
				num109 = 1152979687;
				num186 = num109;
			}
			continue;
			IL_2d6e:
			int num187;
			if (!(text3 != "--scan"))
			{
				num109 = 139258287;
				num187 = num109;
			}
			else
			{
				num109 = 1108883438;
				num187 = num109;
			}
			continue;
			IL_33b2:
			int num188;
			if (_pl._ul())
			{
				num109 = 569179583;
				num188 = num109;
			}
			else
			{
				num109 = 998949988;
				num188 = num109;
			}
			continue;
			IL_3fa8:
			int num189;
			if (text3 == "--restore-text")
			{
				num109 = 805065343;
				num189 = num109;
			}
			else
			{
				num109 = 578178484;
				num189 = num109;
			}
			continue;
			IL_286f:
			if (text3 == "--restore-text")
			{
				num109 = 1806937700;
				continue;
			}
			goto IL_5c98;
			IL_300a:
			int num190;
			if (text3 == "--findgame")
			{
				num109 = 2055666323;
				num190 = num109;
			}
			else
			{
				num109 = 1052181294;
				num190 = num109;
			}
			continue;
			IL_3f73:
			string text59;
			if (flag12)
			{
				text59 = "[成功] " + text53;
				goto IL_3e44;
			}
			num109 = ((int)num4 * -2046864192) ^ -551272097;
			continue;
			IL_330b:
			string text60 = "[失败] ";
			goto IL_331d;
			IL_32e7:
			int num191;
			if (text3 != "--help")
			{
				num109 = 1288839194;
				num191 = num109;
			}
			else
			{
				num109 = 139258287;
				num191 = num109;
			}
			continue;
			IL_3f5b:
			int num192;
			if (flag6)
			{
				num109 = 1537834658;
				num192 = num109;
			}
			else
			{
				num109 = 757183696;
				num192 = num109;
			}
			continue;
			IL_29a5:
			int num193;
			if (!_pl._ul())
			{
				num109 = 1151376112;
				num193 = num109;
			}
			else
			{
				num109 = 1014110355;
				num193 = num109;
			}
			continue;
			IL_2be6:
			int num194;
			if (!(text3 != "-h"))
			{
				num109 = 139258287;
				num194 = num109;
			}
			else
			{
				num109 = 1480768591;
				num194 = num109;
			}
			continue;
			IL_3ef1:
			int num195;
			if (!(text3 == "--text"))
			{
				num109 = 1840896943;
				num195 = num109;
			}
			else
			{
				num109 = 1806937700;
				num195 = num109;
			}
			continue;
			IL_32c3:
			int num196;
			if (text3 == "--clean-backup")
			{
				num109 = 1721315713;
				num196 = num109;
			}
			else
			{
				num109 = 155753210;
				num196 = num109;
			}
			continue;
			IL_2fb0:
			int num197;
			if (text3 == "--setgame")
			{
				num109 = 2055666323;
				num197 = num109;
			}
			else
			{
				num109 = 585295420;
				num197 = num109;
			}
			continue;
			IL_3e24:
			text59 = "[失败] " + text53;
			goto IL_3e44;
			IL_3e44:
			_te(text59);
			int num198;
			if (!flag12)
			{
				num109 = 407429795;
				num198 = num109;
			}
			else
			{
				num109 = 2006790526;
				num198 = num109;
			}
			continue;
			IL_331d:
			_te(text60 + text61);
			_te("游戏 Paks 目录: " + (_pl._vC() ?? "未找到"));
			int num199;
			if (flag16)
			{
				num109 = 1310867191;
				num199 = num109;
			}
			else
			{
				num109 = 513958008;
				num199 = num109;
			}
			continue;
			IL_3238:
			int num200;
			if (text3 != "--verify")
			{
				num109 = 274108007;
				num200 = num109;
			}
			else
			{
				num109 = 139258287;
				num200 = num109;
			}
			continue;
			IL_3a32:
			_te("目标语言包现在: " + _pl._3h(text28, text31));
			_te("");
			text49 = _pl._DI();
			int num201;
			if (text49 == null)
			{
				num109 = 1977625008;
				num201 = num109;
			}
			else
			{
				num109 = 1770404893;
				num201 = num109;
			}
			continue;
			IL_281b:
			flag16 = _pl._3A(text34, out text61);
			if (!flag16)
			{
				num109 = 1105800733;
				continue;
			}
			text60 = "[成功] ";
			goto IL_331d;
			IL_2f26:
			int num202;
			if (num118 < list4.Count)
			{
				num109 = 1147149791;
				num202 = num109;
			}
			else
			{
				num109 = 1480050713;
				num202 = num109;
			}
			continue;
			IL_3a0e:
			int num203;
			if (text3 == "--setgame")
			{
				num109 = 1589689829;
				num203 = num109;
			}
			else
			{
				num109 = 1569963569;
				num203 = num109;
			}
			continue;
			IL_31c7:
			int num204;
			if (num121 >= list5.Count)
			{
				num109 = 1501236665;
				num204 = num109;
			}
			else
			{
				num109 = 1726486665;
				num204 = num109;
			}
			continue;
			IL_2a4b:
			int num205;
			if (text2 != null)
			{
				num109 = 899686132;
				num205 = num109;
			}
			else
			{
				num109 = 1445359051;
				num205 = num109;
			}
			continue;
			IL_3927:
			int num206;
			if (_dj._Lk)
			{
				num109 = 1043222622;
				num206 = num109;
			}
			else
			{
				num109 = 1657346205;
				num206 = num109;
			}
			continue;
			IL_2975:
			array2[4] = " 项) ===";
			_te(string.Concat(array2));
			int num207;
			if (num98 != 0)
			{
				num109 = 1628124009;
				num207 = num109;
			}
			else
			{
				num109 = 1607367817;
				num207 = num109;
			}
			continue;
			IL_3178:
			int num208;
			if (!(text3 == "--migrate-backups"))
			{
				num109 = 580626619;
				num208 = num109;
			}
			else
			{
				num109 = 1721315713;
				num208 = num109;
			}
			continue;
			IL_38e5:
			text55 = text58;
			goto IL_38f1;
			IL_35e0:
			int num209;
			if (text3 == "--mod-lang")
			{
				num109 = 683018908;
				num209 = num109;
			}
			else
			{
				num109 = 1805033943;
				num209 = num109;
			}
			continue;
			IL_2f02:
			int num210;
			if (text3 == "--fast-download")
			{
				num109 = 1710545578;
				num210 = num109;
			}
			else
			{
				num109 = 1983714163;
				num210 = num109;
			}
		}
		goto IL_2321;
		IL_76a7:
		num = 239801617;
		goto IL_76ac;
		IL_76ac:
		string text64 = default;
		int num218 = default;
		byte[] bytes = default;
		byte[] array7 = default;
		bool flag17 = default;
		string text65 = default;
		string text62 = default;
		string text63 = default;
		while (true)
		{
			int num213;
			uint num4;
			switch ((num4 = (uint)(num ^ 0x4AE821A1)) % 29)
			{
			case 20u:
				break;
			case 3u:
				array2[2] = "=";
				num = 336190615;
				continue;
			case 7u:
				File.Copy(text18, text64);
				_te("已备份: " + text64);
				num = 1782172231;
				continue;
			case 4u:
				_pl._KD(text18, false);
				num = 897886282;
				continue;
			case 2u:
				_te(string.Concat(array2));
				num = (int)((num4 * 691985560) ^ 0x2E6327D3);
				continue;
			case 11u:
				_te("备份已存在, 保留原备份: " + text64);
				num = 1613397206;
				continue;
			case 1u:
				array2[3] = _pl._NA(File.ReadAllBytes(text18), Encoding.UTF8.GetBytes(text));
				num = (int)((num4 * 909834533) ^ 0x6B2A7E4F);
				continue;
			case 16u:
				_te(string.Concat(array2));
				num = ((int)num4 * -1291681946) ^ -114603623;
				continue;
			case 24u:
			{
				int num219;
				int num220;
				if (num218 != 0)
				{
					num219 = -1965635684;
					num220 = num219;
				}
				else
				{
					num219 = -632743042;
					num220 = num219;
				}
				num = num219 ^ ((int)num4 * -1654429189);
				continue;
			}
			case 8u:
				bytes = _pl._6k(array7, Encoding.UTF8.GetBytes(text), Encoding.UTF8.GetBytes(text3), out num218);
				num = 1989729619;
				continue;
			case 22u:
				_te("错误: 一处都没替换到, 文件未写入。");
				num = 1305323001;
				continue;
			case 25u:
				array2[2] = " 处: ";
				num = 899900125;
				continue;
			case 5u:
				File.WriteAllBytes(text18, bytes);
				array2 = new object[6] { "已替换 ", num218, null, null, null, null };
				num = 742072199;
				continue;
			case 18u:
				array2[4] = "  ";
				array2[5] = text3;
				array2[6] = "=";
				array2[7] = _pl._NA(File.ReadAllBytes(text18), Encoding.UTF8.GetBytes(text3));
				num = 2070031896;
				continue;
			case 19u:
				num = (int)((num4 * 107771405) ^ 0x36468278);
				continue;
			case 14u:
				array2 = new object[8] { "校验: 写入后 ", null, null, null, null, null, null, null };
				num = 446621886;
				continue;
			case 15u:
				_pl._Ne(text3);
				return 0;
			case 13u:
				goto IL_7955;
			case 23u:
				flag17 = _pl._uG(text18, 0L, out text65);
				num = ((int)num4 * -459773676) ^ -1690322990;
				continue;
			case 9u:
				array2[1] = text;
				num = (int)((num4 * 1497043503) ^ 0x6C02073);
				continue;
			case 28u:
				array2[3] = text;
				array2[4] = " -> ";
				array2[5] = text3;
				num = 211875675;
				continue;
			case 10u:
				_te("[只读锁] " + text65);
				num = 2095411394;
				continue;
			case 0u:
				return 7;
			case 21u:
				goto IL_79fa;
			case 26u:
			{
				int num216;
				int num217;
				if (!flag17)
				{
					num216 = -2075027836;
					num217 = num216;
				}
				else
				{
					num216 = -1092523343;
					num217 = num216;
				}
				num = num216 ^ ((int)num4 * -326868370);
				continue;
			}
			case 17u:
				_te("错误: 认不出当前语言标记, 拒绝乱改。");
				num = 314303360;
				continue;
			case 12u:
				_te("[警告] 只读锁没打上, 启动器下次可能把语音改回去。");
				num = 856536123;
				continue;
			case 27u:
				return 6;
			default:
				{
					if (!flag)
					{
						try
						{
							_pl._Pm(directoryName, text3);
							while (true)
							{
								IL_7a8a:
								int num211 = 1958634524;
								while (true)
								{
									switch ((num4 = (uint)(num211 ^ 0x4AE821A1)) % 4)
									{
									case 2u:
										break;
									case 1u:
										_te("已写配置: " + _pl._7c(directoryName));
										array5 = new string[5];
										num211 = 2053556794;
										continue;
									case 3u:
										array5[0] = "一致性: asar=";
										array5[1] = text3;
										array5[2] = "  ini -culture=";
										array5[3] = _pl._0F(directoryName) ?? "?";
										num211 = 380876473;
										continue;
									default:
										array5[4] = "  (必须一致)";
										_te(string.Concat(array5));
										goto end_IL_7a8f;
									}
									goto IL_7a8a;
									continue;
									end_IL_7a8f:
									break;
								}
								break;
							}
						}
						catch (Exception ex2)
						{
							while (true)
							{
								IL_7b36:
								int num212 = 347893736;
								while (true)
								{
									switch ((num4 = (uint)(num212 ^ 0x4AE821A1)) % 3)
									{
									case 0u:
										break;
									default:
										goto end_IL_7b3b;
									case 2u:
										goto IL_7b59;
									case 1u:
										goto end_IL_7b3b;
									}
									goto IL_7b36;
									IL_7b59:
									_te("写配置失败(可忽略): " + ex2.Message);
									num212 = 348746982;
									continue;
									end_IL_7b3b:
									break;
								}
								break;
							}
						}
						goto IL_7c88;
					}
					_te("[--no-ini] 已按你的要求跳过 ini (注意: 2.17+ 不写 ini 则游戏一定用服务端默认 zh_CN)");
					goto IL_7b8b;
				}
				IL_7b8b:
				num213 = 1818646718;
				goto IL_7b90;
				IL_7b90:
				while (true)
				{
					switch ((num4 = (uint)(num213 ^ 0x4AE821A1)) % 9)
					{
					case 6u:
						break;
					case 2u:
						goto IL_7bca;
					case 7u:
						_te("游戏 Paks 目录: " + text62);
						num213 = 1462182658;
						continue;
					case 3u:
						_te(">>> 下一步: 打开无畏契约登录器并登录。登录后启动器才会应用语言标记,");
						num213 = 1279997804;
						continue;
					case 0u:
						_te(">>> 并自动下载 " + text3 + " 语言包 (约 350 MB)。下载完整进游戏配音才会变。");
						_te(">>> 用 aclos_cli.exe --pack 随时看语言包到位了没。");
						num213 = 796645328;
						continue;
					case 4u:
						_pl._Ne(text3);
						_te("已记住目标语言 " + text3 + " (以后可用 aclos_cli.exe --play 自愈式启动)");
						_te("完成。还原方法: aclos_cli.exe --restore 或点工具里的 [还原备份]。");
						num213 = 588815941;
						continue;
					case 8u:
						goto IL_7c88;
					case 1u:
						goto IL_7ca3;
					default:
						return 0;
					}
					break;
					IL_7ca3:
					_te("目标语言包 " + text3 + "_Audio-WindowsClient.pak : " + text63);
					int num214;
					if (text62 != null)
					{
						num213 = 1008632721;
						num214 = num213;
					}
					else
					{
						num213 = 1462182658;
						num214 = num213;
					}
					continue;
					IL_7bca:
					int num215;
					if (text63.StartsWith("未下载"))
					{
						num213 = 309232315;
						num215 = num213;
					}
					else
					{
						num213 = 796645328;
						num215 = num213;
					}
				}
				goto IL_7b8b;
				IL_7c88:
				text62 = _pl._vC();
				text63 = _pl._3h(text62, text3);
				num213 = 792834601;
				goto IL_7b90;
			}
			break;
			IL_79fa:
			int num221;
			if (!File.Exists(text64))
			{
				num = 878296880;
				num221 = num;
			}
			else
			{
				num = 1759984904;
				num221 = num;
			}
		}
		goto IL_76a7;
		IL_1f90:
		_te("FAIL| 核心资源异常: " + _pl._HK());
		int num222 = 329980887;
		goto IL_1d93;
		IL_75ad:
		if (!flag)
		{
			try
			{
				_pl._Pm(directoryName, text3);
				while (true)
				{
					IL_75bc:
					int num223 = 1820508655;
					while (true)
					{
						uint num4;
						switch ((num4 = (uint)(num223 ^ 0x4AE821A1)) % 6)
						{
						case 0u:
							break;
						default:
							goto end_IL_75c1;
						case 2u:
							array5 = new string[5];
							num223 = ((int)num4 * -1698556404) ^ -716417528;
							continue;
						case 4u:
							array5[3] = text3;
							array5[4] = ")";
							_te(string.Concat(array5));
							num223 = 809066724;
							continue;
						case 5u:
							array5[2] = "  (-culture=";
							num223 = 2034460883;
							continue;
						case 1u:
							array5[0] = "已重写 ini 保证一致: ";
							array5[1] = _pl._7c(directoryName);
							num223 = 347059808;
							continue;
						case 3u:
							goto end_IL_75c1;
						}
						goto IL_75bc;
						continue;
						end_IL_75c1:
						break;
					}
					break;
				}
			}
			catch (Exception ex3)
			{
				_te("写配置失败(可忽略): " + ex3.Message);
			}
		}
		string text66 = _pl._vC();
		_te("目标语言包 " + text3 + "_Audio-WindowsClient.pak : " + _pl._3h(text66, text3));
		goto IL_76a7;
		IL_5c98:
		int num224;
		int num225;
		if (!(text3 == "--watch-text"))
		{
			num224 = 158599775;
			num225 = num224;
		}
		else
		{
			num224 = 588077479;
			num225 = num224;
		}
		goto IL_4690;
		IL_1d93:
		byte[] array8 = default;
		string text68 = default;
		int num231 = default;
		while (true)
		{
			uint num4;
			switch ((num4 = (uint)(num222 ^ 0x4AE821A1)) % 35)
			{
			case 6u:
				break;
			case 32u:
				array2[1] = array8.Length / 1024;
				num222 = (int)((num4 * 1544129659) ^ 0x392B0927);
				continue;
			case 26u:
			{
				int num238;
				int num239;
				if (array8[2] == 82)
				{
					num238 = -1021051760;
					num239 = num238;
				}
				else
				{
					num238 = -1954478091;
					num239 = num238;
				}
				num222 = num238 ^ (int)(num4 * 1617821070);
				continue;
			}
			case 20u:
				num222 = (int)((num4 * 1790746741) ^ 0x5A57F988);
				continue;
			case 1u:
				num98++;
				num222 = ((int)num4 * -1269300920) ^ -408546297;
				continue;
			case 9u:
			{
				int num240;
				int num241;
				if (array8 != null)
				{
					num240 = 698537600;
					num241 = num240;
				}
				else
				{
					num240 = 865455117;
					num241 = num240;
				}
				num222 = num240 ^ (int)(num4 * 1240480216);
				continue;
			}
			case 19u:
			{
				int num244;
				int num245;
				if (array8[0] == 76)
				{
					num244 = -272487443;
					num245 = num244;
				}
				else
				{
					num244 = -363343664;
					num245 = num244;
				}
				num222 = num244 ^ ((int)num4 * -1269193255);
				continue;
			}
			case 0u:
			{
				int num234;
				int num235;
				if (array8[1] == 67)
				{
					num234 = -223510536;
					num235 = num234;
				}
				else
				{
					num234 = -355858447;
					num235 = num234;
				}
				num222 = num234 ^ ((int)num4 * -1953709918);
				continue;
			}
			case 15u:
				_te("OK  | 登录器: " + text68);
				num222 = 1067090705;
				continue;
			case 27u:
				num98++;
				num222 = (int)((num4 * 1180494751) ^ 0x633B6A);
				continue;
			case 29u:
				num98++;
				num222 = (int)(num4 * 647866739) ^ -1243818447;
				continue;
			case 24u:
				text68 = _pl._DI();
				num222 = 370231330;
				continue;
			case 11u:
				goto IL_1f90;
			case 5u:
				num99++;
				num222 = (int)((num4 * 1036128049) ^ 0xC12A2CF);
				continue;
			case 7u:
			{
				int num242;
				int num243;
				if (text68 == null)
				{
					num242 = -2137468860;
					num243 = num242;
				}
				else
				{
					num242 = -427707869;
					num243 = num242;
				}
				num222 = num242 ^ ((int)num4 * -1208677372);
				continue;
			}
			case 10u:
				num231 = BitConverter.ToInt32(array8, 8);
				array2 = new object[5] { "OK  | 文字表 locres ", null, null, null, null };
				num222 = 187149431;
				continue;
			case 8u:
				_te("跳过| 未激活, 文字表/脚本校验要先激活才做");
				num222 = 1387153585;
				continue;
			case 31u:
				_te(string.Concat(array2));
				num222 = (int)((num4 * 1159645028) ^ 0x442C0033);
				continue;
			case 22u:
				array8 = _pl._cb("locres");
				num222 = 1188371949;
				continue;
			case 4u:
				_te("FAIL| 文字表头不对 (" + array8.Length + " 字节)");
				num222 = 1125820845;
				continue;
			case 12u:
			{
				int num236;
				int num237;
				if (num231 >= 1)
				{
					num236 = 82871751;
					num237 = num236;
				}
				else
				{
					num236 = 552180434;
					num237 = num236;
				}
				num222 = num236 ^ (int)(num4 * 2108727244);
				continue;
			}
			case 13u:
				_te("WARN| " + _dj._gF());
				num99++;
				num222 = 1642654132;
				continue;
			case 17u:
				goto IL_20d8;
			case 30u:
				_te("FAIL| 解不出文字表 locres");
				num222 = 348281410;
				continue;
			case 34u:
				num98++;
				num222 = (int)((num4 * 862659631) ^ 0x107C04EB);
				continue;
			case 3u:
				_te("OK  | 核心资源可解密");
				num222 = 1095025065;
				continue;
			case 2u:
				array2[2] = " KB, ";
				array2[3] = num231;
				array2[4] = " 条";
				num222 = 1250140493;
				continue;
			case 16u:
			{
				int num232;
				int num233;
				if (array8[3] != 83)
				{
					num232 = -844287359;
					num233 = num232;
				}
				else
				{
					num232 = -95018756;
					num233 = num232;
				}
				num222 = num232 ^ ((int)num4 * -1765654238);
				continue;
			}
			case 18u:
				_te("OK  | " + _dj._gF());
				num222 = 1534291444;
				continue;
			case 28u:
				goto IL_21ad;
			case 23u:
				num222 = (int)((num4 * 1206060680) ^ 0x2141629C);
				continue;
			case 25u:
				_te("FAIL| 文字表条数异常: " + num231);
				num222 = 1891499643;
				continue;
			case 33u:
				goto IL_21fe;
			default:
				_te("WARN| 没找到 app.asar (非游戏机可忽略)");
				num99++;
				goto case 14u;
			case 14u:
				try
				{
					string text67 = _pl._nE(text68);
					if (text67 != null)
					{
						while (true)
						{
							IL_2240:
							int num226 = 508982609;
							while (true)
							{
								switch ((num4 = (uint)(num226 ^ 0x4AE821A1)) % 6)
								{
								case 5u:
									break;
								default:
									goto end_IL_2245;
								case 4u:
								{
									int num229;
									int num230;
									if (File.Exists(Path.Combine(text67, _pd._gM)))
									{
										num229 = 1917074232;
										num230 = num229;
									}
									else
									{
										num229 = 957162481;
										num230 = num229;
									}
									num226 = num229 ^ ((int)num4 * -897147350);
									continue;
								}
								case 1u:
								{
									long length = new FileInfo(Path.Combine(text67, _pd._gM)).Length;
									int num227;
									int num228;
									if (length > 1000000)
									{
										num227 = 951426240;
										num228 = num227;
									}
									else
									{
										num227 = 1551660693;
										num228 = num227;
									}
									num226 = num227 ^ (int)(num4 * 1274477228);
									continue;
								}
								case 3u:
									_te("OK  | 登录器组件: 已更新");
									num226 = 206253201;
									continue;
								case 2u:
									_te("WARN| 登录器组件未更新 —— 点一次【修改启动器】会自动处理");
									num99++;
									num226 = 206253201;
									continue;
								case 0u:
									goto end_IL_2245;
								}
								goto IL_2240;
								continue;
								end_IL_2245:
								break;
							}
							break;
						}
					}
				}
				catch
				{
				}
				goto IL_2317;
			}
			break;
			IL_21fe:
			int num246;
			if (array8.Length < 1000)
			{
				num222 = 395391655;
				num246 = num222;
			}
			else
			{
				num222 = 536553838;
				num246 = num222;
			}
			continue;
			IL_21ad:
			int num247;
			if (!_dj._Lk)
			{
				num222 = 496934179;
				num247 = num222;
			}
			else
			{
				num222 = 615756473;
				num247 = num222;
			}
			continue;
			IL_20d8:
			int num248;
			if (!_dj._Lk)
			{
				num222 = 2116888621;
				num248 = num222;
			}
			else
			{
				num222 = 531862894;
				num248 = num222;
			}
		}
		goto IL_1d8e;
		IL_375c:
		array6 = _pl._cb("upd.js");
		int num249;
		if (array6 != null)
		{
			num109 = 1339616413;
			num249 = num109;
		}
		else
		{
			num109 = 224681560;
			num249 = num109;
		}
		goto IL_2326;
		IL_1a03:
		if (text3 == "--crackdemo")
		{
			try
			{
				_dj._ad("crack:demo");
			}
			catch
			{
			}
			_LA._Ui("tool|demo");
			goto IL_1a35;
		}
		goto IL_1b58;
		IL_6c8a:
		int num250;
		if (text3 == "--play")
		{
			num250 = 1812408686;
			goto IL_6b3c;
		}
		goto IL_7253;
		IL_4e84:
		return 0;
		IL_6f71:
		string text69 = _pl._vC();
		string text71 = default;
		string text70 = default;
		while (true)
		{
			int num251 = 321614893;
			while (true)
			{
				uint num4;
				switch ((num4 = (uint)(num251 ^ 0x4AE821A1)) % 9)
				{
				case 3u:
					break;
				case 5u:
					_te(">>> 语言包还没下! 启动登录器让它下载完 (约 350 MB), 下完再进游戏才有 " + text71 + " 配音。");
					num251 = 871287398;
					continue;
				case 4u:
					_te("启动器/游戏已经在运行了, 不重复拉起。");
					num251 = 1924068607;
					continue;
				case 6u:
					goto IL_6fee;
				case 8u:
					text70 = _pl._3h(text69, text71);
					_te("目标语言包:    " + text70);
					num251 = 1344546477;
					continue;
				case 1u:
					goto IL_7050;
				case 0u:
					goto IL_7061;
				case 2u:
					_te("[警告] 锁没打上, 请以管理员身份运行。");
					num251 = 1970652313;
					continue;
				default:
					return 0;
				}
				break;
				IL_7061:
				int num252;
				if (text70.StartsWith("未下载"))
				{
					num251 = 2117810888;
					num252 = num251;
				}
				else
				{
					num251 = 871287398;
					num252 = num251;
				}
				continue;
				IL_7050:
				if (!_pl._dE())
				{
					goto end_IL_6f78;
				}
				num251 = 505948820;
				continue;
				IL_6fee:
				bool flag18 = _pl._uG(text18, 0L, out var text72);
				_te("[只读锁] " + text72);
				int num253;
				if (!flag18)
				{
					num251 = 295618633;
					num253 = num251;
				}
				else
				{
					num251 = 1970652313;
					num253 = num251;
				}
			}
			continue;
			end_IL_6f78:
			break;
		}
		try
		{
			bool flag19 = _pl._bJ(out var text73);
			while (true)
			{
				IL_70a8:
				int num254 = 1575403865;
				while (true)
				{
					uint num4;
					switch ((num4 = (uint)(num254 ^ 0x4AE821A1)) % 9)
					{
					case 0u:
						break;
					default:
						goto end_IL_70ad;
					case 5u:
					{
						int num259;
						int num260;
						if (flag19)
						{
							num259 = -1062617054;
							num260 = num259;
						}
						else
						{
							num259 = -1507869420;
							num260 = num259;
						}
						num254 = num259 ^ (int)(num4 * 1853566635);
						continue;
					}
					case 7u:
						_te("[文字] " + text73);
						num254 = 1387687395;
						continue;
					case 2u:
						num254 = (int)(num4 * 1517755263) ^ -606020929;
						continue;
					case 1u:
					{
						int num256;
						if (text73.IndexOf("不需要补") < 0)
						{
							num254 = 1483693396;
							num256 = num254;
						}
						else
						{
							num254 = 479946940;
							num256 = num254;
						}
						continue;
					}
					case 3u:
						_te("[文字] " + text73);
						num254 = 1187235589;
						continue;
					case 4u:
					{
						int num257;
						int num258;
						if (text73 != null)
						{
							num257 = 1188409637;
							num258 = num257;
						}
						else
						{
							num257 = 536487601;
							num258 = num257;
						}
						num254 = num257 ^ ((int)num4 * -1940663641);
						continue;
					}
					case 6u:
					{
						int num255;
						if (!flag19)
						{
							num254 = 1284722718;
							num255 = num254;
						}
						else
						{
							num254 = 1387687395;
							num255 = num254;
						}
						continue;
					}
					case 8u:
						goto end_IL_70ad;
					}
					goto IL_70a8;
					continue;
					end_IL_70ad:
					break;
				}
				break;
			}
		}
		catch
		{
		}
		if (flag3)
		{
			goto IL_71bc;
		}
		goto IL_759a;
		IL_468b:
		num224 = 1508953019;
		goto IL_4690;
		IL_106d:
		text3 = P_0[0].Trim();
		text2 = null;
		text6 = null;
		text13 = null;
		num3 = 1532173827;
		goto IL_004c;
		IL_1b58:
		int num261;
		if (text3 == "--cracktest")
		{
			num97 = 1779502575;
			num261 = num97;
		}
		else
		{
			num97 = 885739062;
			num261 = num97;
		}
		goto IL_1a3a;
		IL_1d8e:
		num222 = 1559495767;
		goto IL_1d93;
		IL_71bc:
		int num262 = 758815415;
		goto IL_71c1;
		IL_305b:
		int num263;
		if (!(text3 == "--lic-check"))
		{
			num109 = 132398525;
			num263 = num109;
		}
		else
		{
			num109 = 1834182301;
			num263 = num109;
		}
		goto IL_2326;
		IL_2321:
		num109 = 2068999918;
		goto IL_2326;
		IL_71c1:
		string text77 = default;
		string text78 = default;
		string text76 = default;
		string text75 = default;
		bool flag20 = default;
		string text74 = default;
		while (true)
		{
			uint num4;
			switch ((num4 = (uint)(num262 ^ 0x4AE821A1)) % 31)
			{
			case 12u:
				break;
			case 6u:
				goto IL_7253;
			case 22u:
			{
				int num268;
				int num269;
				if (text77.Equals(text78, StringComparison.OrdinalIgnoreCase))
				{
					num268 = -1858015946;
					num269 = num268;
				}
				else
				{
					num268 = -665717485;
					num269 = num268;
				}
				num262 = num268 ^ (int)(num4 * 1312881454);
				continue;
			}
			case 18u:
				return 5;
			case 26u:
				array2[1] = array7.Length;
				array2[2] = "   asar 头长度: ";
				num262 = 1457432625;
				continue;
			case 7u:
				goto IL_72d5;
			case 25u:
				_te("错误: 未知语言码 " + text3);
				num262 = 992625906;
				continue;
			case 30u:
				_te("[只读锁] " + text76);
				num262 = 789679867;
				continue;
			case 20u:
				goto IL_732a;
			case 5u:
				_te("错误: 只找到引导器 aclos-launcher.exe (它会强制更新到 2.17 并覆盖 app.asar), 已放弃启动。");
				num262 = 729184195;
				continue;
			case 9u:
				text = _pl._Og(array7);
				_te("当前语言标记: " + (text ?? "未识别"));
				num262 = 674505855;
				continue;
			case 23u:
				_te("拉起失败: " + text75);
				return 12;
			case 15u:
				goto IL_73b6;
			case 24u:
			{
				int num270;
				int num271;
				if (text78 == null)
				{
					num270 = -632758203;
					num271 = num270;
				}
				else
				{
					num270 = -559912033;
					num271 = num270;
				}
				num262 = num270 ^ ((int)num4 * -1698982462);
				continue;
			}
			case 13u:
				flag20 = _pl._uG(text18, 0L, out text76);
				num262 = ((int)num4 * -1670535780) ^ 0x38EF64A4;
				continue;
			case 10u:
				_te("错误: 没找到登录器本体 <安装目录>\\Launcher\\无畏契约登录器.exe, 请手动启动游戏。");
				return 11;
			case 21u:
				_te("[--no-start] 只做自愈检查, 不拉起启动器。");
				num262 = 1900810105;
				continue;
			case 28u:
				array7 = File.ReadAllBytes(text18);
				num262 = 1443488935;
				continue;
			case 27u:
				return 0;
			case 2u:
				return 0;
			case 11u:
				_te("[警告] 只读锁没打上, 请以管理员身份运行。");
				num262 = 471593595;
				continue;
			case 0u:
				array2 = new object[4] { "文件大小: ", null, null, null };
				num262 = 1726382097;
				continue;
			case 1u:
				text78 = _pl._Gf(text18);
				num262 = 1276387042;
				continue;
			case 19u:
				return 11;
			case 3u:
			{
				int num266;
				int num267;
				if (text77 != null)
				{
					num266 = -1435041014;
					num267 = num266;
				}
				else
				{
					num266 = -2003740591;
					num267 = num266;
				}
				num262 = num266 ^ ((int)num4 * -2064711368);
				continue;
			}
			case 29u:
				array2[3] = _pl._sD(array7);
				_te(string.Concat(array2));
				num262 = ((int)num4 * -86558990) ^ 0x6B7FF12D;
				continue;
			case 8u:
			{
				int num264;
				int num265;
				if (!flag20)
				{
					num264 = 990410201;
					num265 = num264;
				}
				else
				{
					num264 = 523255673;
					num265 = num264;
				}
				num262 = num264 ^ (int)(num4 * 486995109);
				continue;
			}
			case 4u:
				_te("已经是 " + text3 + ", 无需替换, 只补一次只读锁。");
				num262 = 1108705421;
				continue;
			case 16u:
				_te("已拉起: " + text74);
				num262 = 2065414454;
				continue;
			case 14u:
				goto IL_759a;
			default:
				goto IL_75ad;
			}
			break;
			IL_73b6:
			text74 = _pl._zI(text18, out text75);
			int num272;
			if (text74 == null)
			{
				num262 = 1428183978;
				num272 = num262;
			}
			else
			{
				num262 = 998552031;
				num272 = num262;
			}
			continue;
			IL_732a:
			if (text.Equals(text3, StringComparison.OrdinalIgnoreCase))
			{
				num262 = (int)((num4 * 520096718) ^ 0x33F24634);
				continue;
			}
			goto IL_7955;
			IL_72d5:
			if (text != null)
			{
				num262 = (int)((num4 * 2596434) ^ 0xC64ED9D);
				continue;
			}
			goto IL_7955;
		}
		goto IL_71bc;
		IL_1a35:
		num97 = 1508658615;
		goto IL_1a3a;
		IL_6b3c:
		byte[] bytes2 = default;
		string text79 = default;
		byte[] array9 = default;
		string text80 = default;
		int num275 = default;
		while (true)
		{
			uint num4;
			switch ((num4 = (uint)(num250 ^ 0x4AE821A1)) % 25)
			{
			case 0u:
				break;
			case 19u:
				_pl._KD(text18, false);
				num250 = 1186885192;
				continue;
			case 18u:
				goto IL_6bc9;
			case 20u:
				File.WriteAllBytes(text18, bytes2);
				num250 = ((int)num4 * -1567083390) ^ -454228007;
				continue;
			case 2u:
				_te("错误: 自动重打补丁 0 处命中。");
				return 7;
			case 11u:
				array2 = new object[6];
				num250 = (int)((num4 * 1537402941) ^ 0x474E9A49);
				continue;
			case 10u:
				goto IL_6c51;
			case 21u:
				goto IL_6c8a;
			case 7u:
				goto IL_6ca7;
			case 8u:
				_te("已清空记住的目标语言 (现在是官方国语原版)");
				num250 = 620616043;
				continue;
			case 23u:
				text79 = _pl._Og(array9);
				num250 = ((int)num4 * -1255909183) ^ -1514413411;
				continue;
			case 15u:
				_te("[原版图标] " + text80);
				num250 = 2137404341;
				continue;
			case 3u:
				_te("错误: 认不出当前语言标记, 不敢乱改。");
				return 6;
			case 4u:
				File.Copy(text18, text64);
				_te("已备份: " + text64);
				num250 = 644650324;
				continue;
			case 17u:
				text71 = _pl._Nc();
				num250 = ((int)num4 * -482316222) ^ 0x2618B2F;
				continue;
			case 24u:
				_te("错误: 还没记住目标语言。先跑一次 aclos_cli.exe <语言码> (或用图形界面换一次)。");
				num250 = 1309606452;
				continue;
			case 1u:
				array2[3] = text79;
				array2[4] = " -> ";
				array2[5] = text71;
				_te(string.Concat(array2));
				goto IL_6ec2;
			case 14u:
				return 10;
			case 6u:
				return 0;
			case 5u:
				goto IL_6df9;
			case 9u:
				array2[0] = "已替换 ";
				array2[1] = num275;
				array2[2] = " 处: ";
				num250 = 378956911;
				continue;
			case 16u:
			{
				int num273;
				int num274;
				if (text71 == null)
				{
					num273 = -498638056;
					num274 = num273;
				}
				else
				{
					num273 = -895707817;
					num274 = num273;
				}
				num250 = num273 ^ ((int)num4 * -298877435);
				continue;
			}
			case 13u:
				array9 = File.ReadAllBytes(text18);
				num250 = 1373733249;
				continue;
			case 22u:
				goto IL_6e95;
			default:
				{
					_te("配音正确, 只需补一次只读锁。");
					goto IL_6ec2;
				}
				IL_6ec2:
				try
				{
					_pl._Pm(directoryName, text71);
					array5 = new string[5]
					{
						"已同步 ini: ",
						_pl._7c(directoryName),
						null,
						null,
						null
					};
					while (true)
					{
						IL_6eea:
						int num276 = 1952999680;
						while (true)
						{
							switch ((num4 = (uint)(num276 ^ 0x4AE821A1)) % 4)
							{
							case 2u:
								break;
							default:
								goto end_IL_6eef;
							case 1u:
								array5[2] = "  (-culture=";
								array5[3] = text71;
								array5[4] = ")";
								num276 = 1772339414;
								continue;
							case 3u:
								_te(string.Concat(array5));
								num276 = (int)((num4 * 987175113) ^ 0x2DB33452);
								continue;
							case 0u:
								goto end_IL_6eef;
							}
							goto IL_6eea;
							continue;
							end_IL_6eef:
							break;
						}
						break;
					}
				}
				catch (Exception ex4)
				{
					_te("写 ini 失败(可忽略): " + ex4.Message);
				}
				goto IL_6f71;
			}
			break;
			IL_6e95:
			int num277;
			if (!text79.Equals(text71, StringComparison.OrdinalIgnoreCase))
			{
				num250 = 1287811970;
				num277 = num250;
			}
			else
			{
				num250 = 215657877;
				num277 = num250;
			}
			continue;
			IL_6bc9:
			_te("当前语言标记:   " + (text79 ?? "未识别"));
			int num278;
			if (text79 == null)
			{
				num250 = 1977126520;
				num278 = num250;
			}
			else
			{
				num250 = 694149726;
				num278 = num250;
			}
			continue;
			IL_6ca7:
			_te("记住的目标语言: " + text71);
			int num279;
			if (_pl._fB(out text80) > 0)
			{
				num250 = 1075896833;
				num279 = num250;
			}
			else
			{
				num250 = 2137404341;
				num279 = num250;
			}
			continue;
			IL_6df9:
			bytes2 = _pl._6k(array9, Encoding.UTF8.GetBytes(text79), Encoding.UTF8.GetBytes(text71), out num275);
			int num280;
			if (num275 != 0)
			{
				num250 = 1273880110;
				num280 = num250;
			}
			else
			{
				num250 = 1909127934;
				num280 = num250;
			}
			continue;
			IL_6c51:
			_te("发现配音已被换回 " + text79 + " -> 自动重新打补丁");
			int num281;
			if (!File.Exists(text64))
			{
				num250 = 188541707;
				num281 = num250;
			}
			else
			{
				num250 = 644650324;
				num281 = num250;
			}
		}
		goto IL_6b37;
		IL_759a:
		text77 = _pl._Sj(text18);
		num262 = 1888700447;
		goto IL_71c1;
		IL_1be0:
		string[] array10 = array5;
		try
		{
			Assembly executingAssembly = Assembly.GetExecutingAssembly();
			string[] manifestResourceNames = default;
			bool flag21 = default;
			string text82 = default;
			string[] array11 = default;
			int num285 = default;
			while (true)
			{
				IL_1beb:
				int num282 = 828764559;
				while (true)
				{
					uint num4;
					string text81;
					switch ((num4 = (uint)(num282 ^ 0x4AE821A1)) % 13)
					{
					case 8u:
						break;
					default:
						goto end_IL_1bf0;
					case 7u:
						manifestResourceNames = executingAssembly.GetManifestResourceNames();
						num282 = ((int)num4 * -1551074525) ^ 0x520D2867;
						continue;
					case 3u:
						num98++;
						num282 = ((int)num4 * -2060724011) ^ 0x2E798B01;
						continue;
					case 6u:
						flag21 = Array.IndexOf(manifestResourceNames, _pd._gJ(text82)) >= 0;
						if (!flag21)
						{
							num282 = ((int)num4 * -1875437073) ^ -1790940123;
							continue;
						}
						text81 = "OK  | 内嵌 ";
						goto IL_1d32;
					case 1u:
						text82 = array11[num285];
						num282 = 1986038750;
						continue;
					case 5u:
						num285 = 0;
						num282 = (int)(num4 * 2028662354) ^ -258017702;
						continue;
					case 12u:
						num285++;
						num282 = 1660621879;
						continue;
					case 0u:
						num282 = (int)(num4 * 981925766) ^ -189854695;
						continue;
					case 9u:
					{
						int num286;
						if (num285 >= array11.Length)
						{
							num282 = 445865525;
							num286 = num282;
						}
						else
						{
							num282 = 1590570458;
							num286 = num282;
						}
						continue;
					}
					case 2u:
					{
						int num283;
						int num284;
						if (flag21)
						{
							num283 = -1640647134;
							num284 = num283;
						}
						else
						{
							num283 = -1977507882;
							num284 = num283;
						}
						num282 = num283 ^ ((int)num4 * -945360016);
						continue;
					}
					case 10u:
						text81 = "FAIL| 缺内嵌 ";
						goto IL_1d32;
					case 4u:
						array11 = array10;
						num282 = ((int)num4 * -360395381) ^ -1783689314;
						continue;
					case 11u:
						goto end_IL_1bf0;
						IL_1d32:
						_te(text81 + text82);
						num282 = 371102844;
						continue;
					}
					goto IL_1beb;
					continue;
					end_IL_1bf0:
					break;
				}
				break;
			}
		}
		catch (Exception ex5)
		{
			_te("FAIL| 读内嵌资源失败: " + ex5.Message);
			num98++;
		}
		if (_pl._pE())
		{
			goto IL_1d8e;
		}
		goto IL_1f90;
		IL_4690:
		string[] files2 = default;
		string text119 = default;
		string[] array12 = default;
		byte[] array14 = default;
		string text97 = default;
		string text114 = default;
		int num292 = default;
		string text86 = default;
		bool flag34 = default;
		string text108 = default;
		string text92 = default;
		byte[] array15 = default;
		bool flag27 = default;
		string text109 = default;
		string[] files = default;
		bool flag32 = default;
		bool flag33 = default;
		string text96 = default;
		bool flag23 = default;
		string text89 = default;
		bool flag36 = default;
		string text95 = default;
		int num293 = default;
		bool flag22 = default;
		int num320 = default;
		string text118 = default;
		string text84 = default;
		string text83 = default;
		string text111 = default;
		bool flag35 = default;
		string text115 = default;
		string text85 = default;
		string[] array13 = default;
		int num298 = default;
		string text90 = default;
		int num289 = default;
		bool flag28 = default;
		string text100 = default;
		string text121 = default;
		string text122 = default;
		string text120 = default;
		string text88 = default;
		bool flag26 = default;
		string text103 = default;
		bool flag31 = default;
		bool flag25 = default;
		bool flag37 = default;
		string text126 = default;
		string text129 = default;
		bool flag38 = default;
		while (true)
		{
			uint num4;
			string text104;
			bool flag24;
			string text91;
			string text113;
			string text98;
			string text117;
			string text87;
			bool flag30;
			string text112;
			string text101;
			string text99;
			switch ((num4 = (uint)(num224 ^ 0x4AE821A1)) % 236)
			{
			case 157u:
				break;
			case 123u:
				files2 = Directory.GetFiles(text119, "*_Audio-WindowsClient.pak");
				num224 = 241852727;
				continue;
			case 77u:
			{
				string text124 = _pl._Xd(text18);
				array5 = new string[1] { "\r\n" };
				array12 = text124.Split(array5, StringSplitOptions.RemoveEmptyEntries);
				num224 = 185005037;
				continue;
			}
			case 217u:
				return 0;
			case 209u:
				array14 = File.ReadAllBytes(text18);
				text97 = _pl._Og(array14);
				_te("当前语言标记:  " + (text97 ?? "未识别"));
				text114 = _pl._0F(directoryName);
				num224 = 723393350;
				continue;
			case 160u:
				array2[1] = Path.GetFileName(files2[num292]);
				num224 = ((int)num4 * -1838822260) ^ 0x38BB0BFD;
				continue;
			case 57u:
				goto IL_4b1e;
			case 103u:
				return _pl._YI(text86, (string text132) =>
				{
					_te(text132);
				});
			case 133u:
			{
				bool flag29 = _pl._og(text18, out var _);
				_te("[2.5/5] " + (flag29 ? "完成" : "跳过"));
				num224 = 1514508745;
				continue;
			}
			case 42u:
				_te("下载地址: https://downval.bytes.tcdnos.com/aclos/release/2.13.1.393/VALORANT_CN_installer_v2.13.1.393.exe?mkey=lego_ztc&f=00&sche_type=7&cip=14.146.47.164&proto=https&tx_domain=down.val.qq.com&tx_path=%2Faclos%2F&tx_id=6c9382a8c8");
				flag34 = _pl._om(out text108);
				num224 = 182208905;
				continue;
			case 71u:
				return 4;
			case 68u:
			{
				int num335;
				int num336;
				if (text92 == null)
				{
					num335 = -1552203980;
					num336 = num335;
				}
				else
				{
					num335 = -1760331112;
					num336 = num335;
				}
				num224 = num335 ^ (int)(num4 * 461351977);
				continue;
			}
			case 185u:
				array15 = File.ReadAllBytes(text18);
				num224 = ((int)num4 * -676797421) ^ -55890523;
				continue;
			case 155u:
				_te("！！你的登录器不是 2.13: 换配音不会生效。请重装 " + (_pl._WK() ?? "VALORANT_CN_installer_v2.13.1.393.exe"));
				num224 = 145970386;
				continue;
			case 142u:
				return 0;
			case 162u:
				return 14;
			case 176u:
			{
				int num301;
				int num302;
				if (flag27)
				{
					num301 = -570613422;
					num302 = num301;
				}
				else
				{
					num301 = -368887178;
					num302 = num301;
				}
				num224 = num301 ^ ((int)num4 * -1965102479);
				continue;
			}
			case 64u:
				_pl._ZF(directoryName, text92, true);
				num224 = 545403434;
				continue;
			case 93u:
			{
				_pl._JM(text18, out var text125);
				_te("[5/5] " + (text125 ?? "创建桌面图标失败"));
				_te("      " + _pl._nJ(text18));
				num224 = 1393245948;
				continue;
			}
			case 148u:
				text119 = _pl._vC();
				_te("游戏 Paks 目录: " + (text119 ?? "未找到"));
				num224 = 1691385615;
				continue;
			case 31u:
				_te("错误: 认不出当前语言, 不敢写 ini。");
				num224 = 293744239;
				continue;
			case 124u:
				_te("！！你的登录器不是 2.13: 换配音不会生效。请重装 " + (_pl._WK() ?? "VALORANT_CN_installer_v2.13.1.393.exe"));
				num224 = 886949308;
				continue;
			case 143u:
				array2[0] = "  ";
				num224 = 1756916901;
				continue;
			case 88u:
				_te("ini 路径:       " + Path.GetDirectoryName(_pl._7c(directoryName)));
				num224 = 2059050414;
				continue;
			case 43u:
				goto IL_4da4;
			case 203u:
				goto IL_4dbc;
			case 127u:
				text109 = _pl._vC();
				num224 = (int)((num4 * 878912572) ^ 0x61AC48A0);
				continue;
			case 81u:
				goto IL_4e3c;
			case 4u:
			{
				int num318;
				int num319;
				if (files.Length == 0)
				{
					num318 = 94452142;
					num319 = num318;
				}
				else
				{
					num318 = 789825416;
					num319 = num318;
				}
				num224 = num318 ^ ((int)num4 * -1153082671);
				continue;
			}
			case 195u:
				goto IL_4e84;
			case 224u:
			{
				_pl._1b(text18, out var text105);
				_te("[2.6/5] [录像组件] " + (text105 ?? "跳过"));
				flag32 = _pl._bF(text18, out var text106);
				_te("[3/5] [防强更] " + (text106 ?? "失败"));
				flag33 = _pl._uG(text18, 0L, out var text107);
				_te("[4/5] [只读锁] " + text107);
				num224 = 680052612;
				continue;
			}
			case 170u:
				text104 = "[干净] ";
				goto IL_4f22;
			case 171u:
				_te("错误: " + text96);
				num224 = 982188364;
				continue;
			case 85u:
				return 24;
			case 141u:
				_te("登录器引擎: " + _pl._hf(text18));
				if (!flag23)
				{
					num224 = 728255815;
					continue;
				}
				flag24 = _pl._5h(text18, out text89);
				goto IL_6655;
			case 194u:
			{
				int num339;
				int num340;
				if (!flag34)
				{
					num339 = 8615850;
					num340 = num339;
				}
				else
				{
					num339 = 891300367;
					num340 = num339;
				}
				num224 = num339 ^ ((int)num4 * -86339107);
				continue;
			}
			case 207u:
				if (!flag36)
				{
					num224 = (int)(num4 * 571622203) ^ -97545980;
					continue;
				}
				text91 = "[成功] ";
				goto IL_57e3;
			case 95u:
				_te("已拉起 2.13 登录器本体: " + text95);
				num224 = 1973579046;
				continue;
			case 49u:
				num292 = 0;
				num224 = 1273646132;
				continue;
			case 165u:
				goto IL_4ffc;
			case 114u:
			{
				int num331;
				int num332;
				if (files2.Length == 0)
				{
					num331 = -537070366;
					num332 = num331;
				}
				else
				{
					num331 = -960095136;
					num332 = num331;
				}
				num224 = num331 ^ (int)(num4 * 555059234);
				continue;
			}
			case 1u:
			{
				int num327;
				int num328;
				if (_pl._GJ(text2) < 0)
				{
					num327 = 338285349;
					num328 = num327;
				}
				else
				{
					num327 = 1804193915;
					num328 = num327;
				}
				num224 = num327 ^ (int)(num4 * 169554451);
				continue;
			}
			case 164u:
				goto IL_509c;
			case 33u:
				num293 = 0;
				num224 = 1518360748;
				continue;
			case 13u:
				flag22 = text3 == "--allow-update";
				num224 = 685728331;
				continue;
			case 159u:
				goto IL_50ea;
			case 115u:
				goto IL_5102;
			case 226u:
				_te("错误: 没找到登录器本体 <安装目录>\\Launcher\\无畏契约登录器.exe");
				return 11;
			case 19u:
				_te("[1/4] 已写入 ini: -culture=" + text92 + " · 已关掉自动更新 (要更新游戏点【更新游戏】)");
				num224 = 1894848962;
				continue;
			case 15u:
				goto IL_5166;
			case 234u:
				array2[3] = new FileInfo(files2[num292]).Length / 1048576;
				num224 = ((int)num4 * -433481078) ^ -2072225207;
				continue;
			case 23u:
				_te("关掉自动修复:   " + (_pl._yD(directoryName) ? "已开启 (Patch.CheckUpdate.skip=true, rpatch 不会重下游戏 pak)" : "未开启 (启动器会修复/重下 pak)"));
				_te("更新弹窗:       " + (_pl._VI(array14) ? "已屏蔽 (不会再提示更新 2.17)" : "未屏蔽 (登录器可能弹更新提示)"));
				num320 = _pl._VJ(true, out text118);
				num224 = 1038003945;
				continue;
			case 181u:
				goto IL_521e;
			case 120u:
				text84 = _pl._Sj(text18);
				num224 = 286755611;
				continue;
			case 75u:
				return 21;
			case 39u:
				goto IL_52c1;
			case 166u:
				return 0;
			case 145u:
				text92 = _pl._Og(File.ReadAllBytes(text18));
				num224 = ((int)num4 * -612629542) ^ 0x167C2C46;
				continue;
			case 0u:
				_te(string.Concat(array2));
				num224 = (int)(num4 * 1582814159) ^ -878575863;
				continue;
			case 111u:
				_pl._nB(out text83);
				num224 = 1925203539;
				continue;
			case 187u:
				array5 = new string[6];
				num224 = 2117146316;
				continue;
			case 108u:
			{
				int num313 = _pl._fB(out text111);
				if (num313 > 0)
				{
					text104 = "[已清理] ";
					goto IL_4f22;
				}
				num224 = ((int)num4 * -1108689708) ^ -256717653;
				continue;
			}
			case 53u:
				_te("");
				num224 = ((int)num4 * -1616591802) ^ -1974911819;
				continue;
			case 83u:
				_te("错误: 没有备份 " + text64);
				num224 = 1488306106;
				continue;
			case 119u:
				_te("盘上的文本包:");
				num224 = 634030733;
				continue;
			case 36u:
				_te("盘上所有语言包: " + _pl._lE(text109));
				_te("核心资源: " + _pl._qc());
				num224 = 1245219593;
				continue;
			case 72u:
				return 0;
			case 220u:
				_te("授权: " + _dj._gF());
				_te("购买信息: " + _dj._VH());
				num224 = 1340615476;
				continue;
			case 107u:
				_te("盘上的官方语言包:");
				num224 = 1333991526;
				continue;
			case 26u:
				return 0;
			case 27u:
				flag35 = _pl._AE(out text115);
				num224 = (int)((num4 * 1354172224) ^ 0xC7418D);
				continue;
			case 56u:
				text113 = "已关闭启动器对游戏 pak 的自动修复  (Patch.CheckUpdate.skip=true, -culture=" + text85 + ")";
				goto IL_54b5;
			case 213u:
				goto IL_54dd;
			case 109u:
				goto IL_5501;
			case 118u:
				goto IL_5519;
			case 110u:
				_te(array13[num298]);
				num224 = 102633285;
				continue;
			case 116u:
				_te("游戏已经在运行了。");
				return 0;
			case 35u:
			{
				int num311;
				int num312;
				if (!flag32)
				{
					num311 = -1031073116;
					num312 = num311;
				}
				else
				{
					num311 = -985624043;
					num312 = num311;
				}
				num224 = num311 ^ ((int)num4 * -9366569);
				continue;
			}
			case 193u:
				_te("现在的改动:");
				num224 = 1275661220;
				continue;
			case 179u:
				_te("  (一个都没有)");
				num224 = 724328332;
				continue;
			case 183u:
				goto IL_55c2;
			case 147u:
				array5[1] = _pl._Og(File.ReadAllBytes(text18)) ?? "未识别";
				array5[2] = "   ini -culture: ";
				num224 = 1448882967;
				continue;
			case 132u:
				goto IL_5618;
			case 46u:
				text18 = _pl._DI();
				num224 = (int)(num4 * 1161879718) ^ -708174398;
				continue;
			case 9u:
				array2[3] = new FileInfo(files[num293]).Length / 1024;
				array2[4] = " KB";
				num224 = 1151897081;
				continue;
			case 190u:
				_te("========== 屏蔽更新弹窗 ==========");
				num224 = 1204436375;
				continue;
			case 122u:
			{
				int num303;
				int num304;
				if (!File.Exists(text18))
				{
					num303 = -94085987;
					num304 = num303;
				}
				else
				{
					num303 = -306125686;
					num304 = num303;
				}
				num224 = num303 ^ ((int)num4 * -1984419583);
				continue;
			}
			case 28u:
				num293++;
				num224 = ((int)num4 * -63764378) ^ 0x5108D9AC;
				continue;
			case 222u:
				_te("记住的目标语言: " + (_pl._Nc() ?? "(无)"));
				num224 = 974468136;
				continue;
			case 89u:
				return 0;
			case 184u:
				return 9;
			case 7u:
				_te("(绕开引导器 aclos-launcher.exe, 不会触发 2.17 强制更新)");
				num224 = 659249669;
				continue;
			case 229u:
				_te("备份文件夹:     " + _pl._Gb());
				_te("备份内容:       " + _pl._6J());
				num224 = 256240558;
				continue;
			case 216u:
				goto IL_5777;
			case 178u:
				_te("      [清更新缓存] " + (text90 ?? "失败"));
				num224 = 17501040;
				continue;
			case 161u:
				return 0;
			case 168u:
				text91 = "[失败] ";
				goto IL_57e3;
			case 208u:
			{
				int num290;
				int num291;
				if (text6 != null)
				{
					num290 = -1024625055;
					num291 = num290;
				}
				else
				{
					num290 = -841034;
					num291 = num290;
				}
				num224 = num290 ^ ((int)num4 * -155004556);
				continue;
			}
			case 154u:
				text86 = null;
				num224 = (int)((num4 * 1173593941) ^ 0x4153A70A);
				continue;
			case 97u:
				goto IL_582f;
			case 156u:
				_te("内置文字表: " + _pl._uH());
				num224 = 238370573;
				continue;
			case 137u:
				_te("  - " + array12[num289]);
				num289++;
				num224 = 908212373;
				continue;
			case 101u:
				_pl._ZF(directoryName, text85, !flag22);
				num224 = 339237122;
				continue;
			case 10u:
				goto IL_58b3;
			case 78u:
				text98 = "[失败] ";
				goto IL_58e7;
			case 199u:
				if (flag22)
				{
					text113 = "已允许启动器检查更新 / 下载语言包  (Patch.CheckUpdate.skip 已关闭, -culture=" + text85 + ")";
					goto IL_54b5;
				}
				num224 = ((int)num4 * -1233928807) ^ -2129798074;
				continue;
			case 153u:
				text18 = Path.GetFullPath(text18);
				_te("目标: " + text18);
				directoryName = Path.GetDirectoryName(Path.GetDirectoryName(text18));
				num224 = 549184330;
				continue;
			case 117u:
				return 0;
			case 58u:
				goto IL_5971;
			case 228u:
				_te("错误: 认不出当前语言, 不敢写 ini。");
				return 6;
			case 63u:
				return 25;
			case 91u:
				_te("游戏内文字:     " + _pl._vh(text109));
				num224 = 1855749652;
				continue;
			case 146u:
				_te("防强更:        " + _pl._xj(text18));
				num224 = 808983001;
				continue;
			case 219u:
				goto IL_5a29;
			case 136u:
				goto IL_5a41;
			case 16u:
				array2[2] = "   ";
				num224 = 1653019183;
				continue;
			case 18u:
				goto IL_5a7b;
			case 149u:
				array5[0] = "语言标记: ";
				num224 = 1008816782;
				continue;
			case 113u:
			{
				int num337;
				int num338;
				if (text95 == null)
				{
					num337 = -1329255999;
					num338 = num337;
				}
				else
				{
					num337 = -1724121431;
					num338 = num337;
				}
				num224 = num337 ^ ((int)num4 * -33270477);
				continue;
			}
			case 102u:
				array5[1] = text97;
				array5[2] = ") 与 ini -culture(";
				array5[3] = text114;
				array5[4] = ") 不一致 -> 游戏会按 ";
				num224 = 334153618;
				continue;
			case 17u:
				return 0;
			case 188u:
				goto IL_5b22;
			case 62u:
				files = Directory.GetFiles(text119, "*_Text-WindowsClient.pak");
				num224 = 1503179394;
				continue;
			case 59u:
				return 9;
			case 45u:
				_te("========== 录像组件 (无畏时刻录制器) ==========");
				num224 = 435441003;
				continue;
			case 200u:
			{
				string text123;
				if (num320 != 0)
				{
					array2 = new object[4] { "还有 ", num320, " 个: ", text118 };
					text123 = string.Concat(array2);
				}
				else
				{
					text123 = "没有 (干净)";
				}
				_te("原版桌面图标:   " + text123);
				num224 = 1004558286;
				continue;
			}
			case 22u:
				text117 = "[失败] ";
				goto IL_5c02;
			case 86u:
				_pl._KD(text18, false);
				num224 = 402434172;
				continue;
			case 192u:
			{
				int num333;
				int num334;
				if (_pl._nf(_pl._oG(text18)))
				{
					num333 = 456798640;
					num334 = num333;
				}
				else
				{
					num333 = 1629380629;
					num334 = num333;
				}
				num224 = num333 ^ ((int)num4 * -234077827);
				continue;
			}
			case 14u:
				goto IL_5c56;
			case 214u:
				flag28 = _pl._GE(text18, out text100);
				num224 = ((int)num4 * -1570570943) ^ 0x4A06A060;
				continue;
			case 76u:
				goto IL_5c98;
			case 98u:
				goto IL_5cbc;
			case 54u:
			{
				int num329;
				int num330;
				if (_pl._nf(_pl._oG(text18)))
				{
					num329 = -1613924728;
					num330 = num329;
				}
				else
				{
					num329 = -300203580;
					num330 = num329;
				}
				num224 = num329 ^ ((int)num4 * -2111696655);
				continue;
			}
			case 12u:
				goto IL_5d0b;
			case 65u:
				return 23;
			case 125u:
				_te("游戏 Paks 目录: " + (text109 ?? "未找到"));
				text121 = _pl._wB(out text122);
				num224 = 402801401;
				continue;
			case 180u:
				_te("目标语言包(" + text120 + "): " + _pl._3h(text119, text120));
				num224 = 1114217265;
				continue;
			case 96u:
			{
				int num325;
				int num326;
				if (_pl._GJ(text6) < 0)
				{
					num325 = 186989558;
					num326 = num325;
				}
				else
				{
					num325 = 568712010;
					num326 = num325;
				}
				num224 = num325 ^ ((int)num4 * -1019544867);
				continue;
			}
			case 201u:
			{
				int num323;
				int num324;
				if (text85 != null)
				{
					num323 = -705519991;
					num324 = num323;
				}
				else
				{
					num323 = -344217441;
					num324 = num323;
				}
				num224 = num323 ^ (int)(num4 * 1158036231);
				continue;
			}
			case 202u:
				_te(text83);
				return 0;
			case 225u:
				goto IL_5df8;
			case 55u:
				_te("已还原: " + text88 + "  ->  " + text18);
				num224 = 1479009988;
				continue;
			case 100u:
				flag26 = text3 == "--restore-all";
				num224 = 416427836;
				continue;
			case 150u:
				array5 = new string[7];
				num224 = (int)((num4 * 700511708) ^ 0x5FFF6CCE);
				continue;
			case 173u:
			{
				int num321;
				int num322;
				if (!text114.Equals(text97, StringComparison.OrdinalIgnoreCase))
				{
					num321 = 465373628;
					num322 = num321;
				}
				else
				{
					num321 = 2050561709;
					num322 = num321;
				}
				num224 = num321 ^ (int)(num4 * 67227243);
				continue;
			}
			case 121u:
			{
				int num316;
				int num317;
				if (!File.Exists(text88))
				{
					num316 = -804133339;
					num317 = num316;
				}
				else
				{
					num316 = -61928396;
					num317 = num316;
				}
				num224 = num316 ^ ((int)num4 * -1305315433);
				continue;
			}
			case 128u:
			{
				int num314;
				int num315;
				if (!flag35)
				{
					num314 = 185025582;
					num315 = num314;
				}
				else
				{
					num314 = 1346182140;
					num315 = num314;
				}
				num224 = num314 ^ (int)(num4 * 1809987334);
				continue;
			}
			case 99u:
				return 0;
			case 174u:
				num224 = (int)(num4 * 326730761) ^ -27519945;
				continue;
			case 60u:
				return 23;
			case 8u:
				goto IL_5f16;
			case 30u:
				goto IL_5f70;
			case 144u:
				if (flag34)
				{
					text117 = "[成功] ";
					goto IL_5c02;
				}
				num224 = (int)((num4 * 449351981) ^ 0x24E48833);
				continue;
			case 11u:
				array5[5] = text114;
				array5[6] = " 找语言包, 找不到就回退中文语音 ***";
				_te(string.Concat(array5));
				num224 = 227973563;
				continue;
			case 38u:
				if (!flag26)
				{
					num224 = ((int)num4 * -178752710) ^ 0x7C00DB13;
					continue;
				}
				text87 = "模式: 全部还原";
				goto IL_693f;
			case 105u:
				goto IL_5ff0;
			case 92u:
				_te("只读属性:      " + (_pl._3B(text18) ? "已锁定" : "未锁定"));
				num224 = 245903880;
				continue;
			case 221u:
				if (!(text3 == "--boot-off"))
				{
					num224 = 42347888;
					continue;
				}
				flag30 = _pl._bF(text18, out text103);
				goto IL_6475;
			case 232u:
				goto IL_605c;
			case 186u:
				goto IL_6080;
			case 6u:
			{
				flag31 = _pl._1b(text18, out var text116);
				_te("[录像组件] " + (text116 ?? (flag31 ? "完成" : "失败")));
				_te("在用的那份: " + (_pl._eB(text18) ?? "没找到"));
				_te("RecorderOk = " + _pl._dF(text18));
				num224 = 375262275;
				continue;
			}
			case 106u:
				text112 = "[失败] ";
				goto IL_613c;
			case 235u:
				_te("  (一个都没有)");
				num224 = 491057508;
				continue;
			case 231u:
				_te("ini -culture:   " + (text114 ?? "(没有 ini)"));
				num224 = 561574909;
				continue;
			case 189u:
				text86 = text2;
				num224 = (int)(num4 * 237406338) ^ -61831288;
				continue;
			case 104u:
				return 1;
			case 131u:
				text18 = text2;
				num224 = 333166811;
				continue;
			case 32u:
				goto IL_61cb;
			case 204u:
				if (flag35)
				{
					text112 = "[成功] ";
					goto IL_613c;
				}
				num224 = ((int)num4 * -1924472614) ^ -1425311873;
				continue;
			case 151u:
			{
				_pl._GE(text18, out var text110);
				_te("[2/5] [屏蔽更新弹窗] " + (text110 ?? "失败"));
				_pl._AE(out text90);
				num224 = 50659331;
				continue;
			}
			case 212u:
				num289 = 0;
				num224 = (int)((num4 * 1030278879) ^ 0x4536BD87);
				continue;
			case 66u:
				_te("以后进游戏: 双击桌面【" + _pl._9C() + "】直接进游戏 -> 登录 -> 点登录器自己的【启动游戏】。");
				num224 = 622536283;
				continue;
			case 48u:
				_te("说明: 换语言前先用 --download <语言码> 把语言包下到盘上 (约 350 MB, 20 秒), 不需要登录器参与。");
				return 0;
			case 227u:
				_te("语言包(" + text97 + "): " + _pl._3h(text109, text97));
				num224 = 740504577;
				continue;
			case 158u:
				_te("错误: 找不到 app.asar, 请手动指定路径。");
				num224 = 950678762;
				continue;
			case 163u:
				array5[4] = "   Patch.CheckUpdate.skip: ";
				num224 = 1199784585;
				continue;
			case 112u:
				text101 = "一键还原做完, 但有几项要注意 (上面带 ! 的行)";
				goto IL_630b;
			case 169u:
				_te("*** 注意: 没有 ini, 2.17+ 启动器给游戏的 -culture 是服务端默认 zh_CN -> 一定是中文语音 ***");
				num224 = 227973563;
				continue;
			case 47u:
			{
				int num309;
				int num310;
				if (text88 != null)
				{
					num309 = 1387122606;
					num310 = num309;
				}
				else
				{
					num309 = 1846769804;
					num310 = num309;
				}
				num224 = num309 ^ ((int)num4 * -505479206);
				continue;
			}
			case 206u:
			{
				int num307;
				int num308;
				if (text18 == null)
				{
					num307 = 2059940033;
					num308 = num307;
				}
				else
				{
					num307 = 886488324;
					num308 = num307;
				}
				num224 = num307 ^ (int)(num4 * 1717766321);
				continue;
			}
			case 52u:
				_te("========== 修改启动器 ==========");
				num224 = 2056406887;
				continue;
			case 191u:
				text86 = text6;
				num224 = ((int)num4 * -422465632) ^ -602809354;
				continue;
			case 51u:
			{
				int num305;
				int num306;
				if (flag31)
				{
					num305 = -1001678026;
					num306 = num305;
				}
				else
				{
					num305 = -624237916;
					num306 = num305;
				}
				num224 = num305 ^ (int)(num4 * 2097844883);
				continue;
			}
			case 79u:
				_te("启动器目录: " + directoryName + "  版本 " + (_pl._oG(text18) ?? "未识别"));
				text64 = _pl._eM(text18);
				num224 = 1666393319;
				continue;
			case 196u:
				goto IL_6403;
			case 20u:
				num298++;
				num224 = (int)(num4 * 1969333095) ^ -1125920459;
				continue;
			case 205u:
				text85 = _pl._Og(File.ReadAllBytes(text18));
				num224 = ((int)num4 * -350676550) ^ 0x54292B88;
				continue;
			case 5u:
				flag30 = _pl._od(text18, out text103);
				goto IL_6475;
			case 129u:
				if (flag25)
				{
					text101 = "一键还原完成。";
					goto IL_630b;
				}
				num224 = ((int)num4 * -2057782093) ^ 0x7059D3EA;
				continue;
			case 40u:
				goto IL_649b;
			case 198u:
				_te("版本检查:      " + _pl._nJ(text18).Replace("版本检查: ", ""));
				num224 = 874542575;
				continue;
			case 90u:
				text92 = _pl._0F(directoryName);
				num224 = ((int)num4 * -1600310339) ^ -1651817781;
				continue;
			case 69u:
				text99 = "[失败] ";
				goto IL_6522;
			case 139u:
				array5[0] = "*** 警告: asar 语言(";
				num224 = 2067150071;
				continue;
			case 167u:
				if (flag28)
				{
					text99 = "[成功] ";
					goto IL_6522;
				}
				num224 = (int)((num4 * 972365372) ^ 0x5F6C8140);
				continue;
			case 82u:
			{
				int num299;
				int num300;
				if (text97 == null)
				{
					num299 = 261088376;
					num300 = num299;
				}
				else
				{
					num299 = 152110782;
					num300 = num299;
				}
				num224 = num299 ^ ((int)num4 * -1025178091);
				continue;
			}
			case 218u:
				text85 = _pl._0F(directoryName);
				num224 = (int)(num4 * 466781687) ^ -194717486;
				continue;
			case 3u:
				return 0;
			case 61u:
				goto IL_65ae;
			case 44u:
				array2[2] = "   ";
				num224 = 12998444;
				continue;
			case 84u:
				num298 = 0;
				num224 = (int)((num4 * 1850295974) ^ 0x65331DF1);
				continue;
			case 172u:
				array2[4] = " MB";
				_te(string.Concat(array2));
				num224 = 679687743;
				continue;
			case 126u:
				array5[3] = _pl._0F(directoryName) ?? "无";
				num224 = 1825056802;
				continue;
			case 50u:
				flag24 = _pl._SD(text18, out text89);
				goto IL_6655;
			case 211u:
				_te("*** 警告: 登录器版本不是 2.13 -> ini 的 -culture 会被丢掉, 换配音不会生效; 请重装 " + (_pl._WK() ?? "VALORANT_CN_installer_v2.13.1.393.exe") + " 然后 --mod-launcher ***");
				num224 = 210637088;
				continue;
			case 197u:
				flag23 = text3 == "--engine";
				num224 = 1063986148;
				continue;
			case 70u:
				text95 = _pl._zI(text18, out text96);
				num224 = ((int)num4 * -890880773) ^ -1840623782;
				continue;
			case 29u:
				return 12;
			case 134u:
			{
				flag25 = _pl._bL(text18, flag26, out var text93);
				string text94 = text93;
				array5 = new string[1] { "\r\n" };
				array13 = text94.Split(array5, StringSplitOptions.RemoveEmptyEntries);
				num224 = 57816949;
				continue;
			}
			case 74u:
				goto IL_6722;
			case 130u:
				return 6;
			case 24u:
				goto IL_675b;
			case 182u:
			{
				int num296;
				int num297;
				if (flag25)
				{
					num296 = 374887813;
					num297 = num296;
				}
				else
				{
					num296 = 2145041984;
					num297 = num296;
				}
				num224 = num296 ^ (int)(num4 * 1105072843);
				continue;
			}
			case 41u:
			{
				int num294;
				int num295;
				if (text2 != null)
				{
					num294 = 2137494888;
					num295 = num294;
				}
				else
				{
					num294 = 1434325270;
					num295 = num294;
				}
				num224 = num294 ^ ((int)num4 * -1195591628);
				continue;
			}
			case 67u:
				array2 = new object[5]
				{
					"  ",
					Path.GetFileName(files[num293]),
					null,
					null,
					null
				};
				num224 = 1156374821;
				continue;
			case 37u:
				goto IL_67e4;
			case 215u:
				array2 = new object[5];
				num224 = 133073430;
				continue;
			case 87u:
				return 3;
			case 80u:
				goto IL_6827;
			case 223u:
				goto IL_684b;
			case 175u:
				return 0;
			case 210u:
				_te("目录: " + (_pl._We(text18) ?? "没找到 Cross\\recorder-release"));
				num224 = 396498474;
				continue;
			case 25u:
				goto IL_68a3;
			case 2u:
				num292++;
				num224 = (int)(num4 * 1576746783) ^ -1738804714;
				continue;
			case 94u:
				goto IL_68e0;
			case 152u:
				return 0;
			case 233u:
				File.Copy(text88, text18, overwrite: true);
				num224 = (int)((num4 * 1835172783) ^ 0x39B01645);
				continue;
			case 230u:
				text87 = "模式: 只还原游戏文件和配置 (保留图标与防强更)";
				goto IL_693f;
			case 140u:
				array5[5] = (_pl._yD(directoryName) ? "true" : "false");
				_te(string.Concat(array5));
				num224 = 2120858891;
				continue;
			case 34u:
			{
				int num287;
				int num288;
				if (text84 == null)
				{
					num287 = 1496762935;
					num288 = num287;
				}
				else
				{
					num287 = 1998842318;
					num288 = num287;
				}
				num224 = num287 ^ ((int)num4 * -1675481396);
				continue;
			}
			case 138u:
				_pl._ZD(text18, out text83);
				num224 = ((int)num4 * -2039197335) ^ -1937355555;
				continue;
			case 135u:
				return 22;
			case 21u:
				goto IL_69ce;
			case 177u:
				goto IL_69e6;
			default:
				goto IL_6a3b;
				IL_6655:
				flag27 = flag24;
				if (flag27)
				{
					text98 = "[成功] ";
					goto IL_58e7;
				}
				num224 = 2138613735;
				continue;
				IL_58e7:
				_te(text98 + text89);
				_te("现在: " + _pl._hf(text18));
				num224 = 539349713;
				continue;
				IL_6522:
				_te(text99 + text100);
				num224 = 1527131378;
				continue;
				IL_630b:
				_te(text101);
				num224 = 596118003;
				continue;
				IL_4f22:
				_te(text104 + text111);
				num224 = 1816912816;
				continue;
				IL_54b5:
				_te(text113);
				_te("ini: " + _pl._7c(directoryName));
				num224 = 2022106358;
				continue;
				IL_613c:
				_te(text112 + text115);
				num224 = 1488756116;
				continue;
				IL_6475:
				flag36 = flag30;
				num224 = 398532310;
				continue;
				IL_693f:
				_te(text87);
				num224 = 548643767;
				continue;
				IL_5c02:
				_te(text117 + text108);
				num224 = 928439387;
				continue;
				IL_57e3:
				_te(text91 + text103);
				num224 = 1707603512;
				continue;
			}
			break;
			IL_69e6:
			_te("安装根目录: " + (_pl._Yh(text18) ?? "?"));
			_te(_pl._nJ(text18));
			int num341;
			if (text3 == "--boot-off")
			{
				num224 = 992354397;
				num341 = num224;
			}
			else
			{
				num224 = 886949308;
				num341 = num224;
			}
			continue;
			IL_5f70:
			int num342;
			if (text3 == "--guard-icons")
			{
				num224 = 468562045;
				num342 = num224;
			}
			else
			{
				num224 = 391898982;
				num342 = num224;
			}
			continue;
			IL_5166:
			int num343;
			if (text85 != null)
			{
				num224 = 244319604;
				num343 = num224;
			}
			else
			{
				num224 = 1762970834;
				num343 = num224;
			}
			continue;
			IL_4e3c:
			flag37 = _pl._1D(text18, out text126);
			if (!flag37)
			{
				num224 = (int)(num4 * 98126290) ^ -1799660395;
				continue;
			}
			string text127 = "[成功] ";
			goto IL_5a8d;
			IL_5971:
			string text128 = "[失败] ";
			goto IL_5983;
			IL_69ce:
			int num344;
			if (text120 == null)
			{
				num224 = 1114217265;
				num344 = num224;
			}
			else
			{
				num224 = 1886711305;
				num344 = num224;
			}
			continue;
			IL_5f16:
			_te("游戏目录:       " + (text121 ?? "未找到") + ((text122 == null) ? "" : ("   (" + text122 + ")")));
			int num345;
			if (text97 == null)
			{
				num224 = 740504577;
				num345 = num224;
			}
			else
			{
				num224 = 676353966;
				num345 = num224;
			}
			continue;
			IL_54dd:
			int num346;
			if (text3 == "--rec-fix")
			{
				num224 = 1743067252;
				num346 = num224;
			}
			else
			{
				num224 = 1542395953;
				num346 = num224;
			}
			continue;
			IL_68e0:
			int num347;
			if (!(text3 == "--boot-off"))
			{
				num224 = 1971895249;
				num347 = num224;
			}
			else
			{
				num224 = 158723980;
				num347 = num224;
			}
			continue;
			IL_58b3:
			int num348;
			if (_pl._nf(_pl._oG(text18)))
			{
				num224 = 210637088;
				num348 = num224;
			}
			else
			{
				num224 = 701250106;
				num348 = num224;
			}
			continue;
			IL_582f:
			int num349;
			if (!(text3 == "--allow-update"))
			{
				num224 = 1552640643;
				num349 = num224;
			}
			else
			{
				num224 = 1941622320;
				num349 = num224;
			}
			continue;
			IL_68a3:
			int num350;
			if (text3 == "--start")
			{
				num224 = 195302645;
				num350 = num224;
			}
			else
			{
				num224 = 1986864301;
				num350 = num224;
			}
			continue;
			IL_5102:
			int num351;
			if (!(text3 == "--fix-shortcuts"))
			{
				num224 = 757051071;
				num351 = num224;
			}
			else
			{
				num224 = 571994591;
				num351 = num224;
			}
			continue;
			IL_5983:
			_te(text128 + text129);
			_te("只读锁的作用: 启动器(和别的工具)再想写 app.asar 一律失败, 补丁不会被还原。");
			int num352;
			if (!flag38)
			{
				num224 = 119383802;
				num352 = num224;
			}
			else
			{
				num224 = 691901986;
				num352 = num224;
			}
			continue;
			IL_684b:
			if (text3 == "--restore")
			{
				num224 = 683849158;
				continue;
			}
			goto IL_6c8a;
			IL_52c1:
			int num353;
			if (text86 != null)
			{
				num224 = 1280438294;
				num353 = num224;
			}
			else
			{
				num224 = 904267625;
				num353 = num224;
			}
			continue;
			IL_6827:
			int num354;
			if (text3 == "--lock")
			{
				num224 = 1396082273;
				num354 = num224;
			}
			else
			{
				num224 = 836005349;
				num354 = num224;
			}
			continue;
			IL_5777:
			int num355;
			if (text3 == "--unlock")
			{
				num224 = 2088718036;
				num355 = num224;
			}
			else
			{
				num224 = 105775858;
				num355 = num224;
			}
			continue;
			IL_5df8:
			int num356;
			if (num293 < files.Length)
			{
				num224 = 214005554;
				num356 = num224;
			}
			else
			{
				num224 = 1033580192;
				num356 = num224;
			}
			continue;
			IL_67e4:
			int num357;
			if (num292 < files2.Length)
			{
				num224 = 278445390;
				num357 = num224;
			}
			else
			{
				num224 = 554896715;
				num357 = num224;
			}
			continue;
			IL_5a8d:
			_te(text127 + text126);
			int num358;
			if (!flag37)
			{
				num224 = 395124805;
				num358 = num224;
			}
			else
			{
				num224 = 7971887;
				num358 = num224;
			}
			continue;
			IL_4da4:
			int num359;
			if (text114 != null)
			{
				num224 = 227973563;
				num359 = num224;
			}
			else
			{
				num224 = 1536302376;
				num359 = num224;
			}
			continue;
			IL_675b:
			int num360;
			if (num289 < array12.Length)
			{
				num224 = 778943456;
				num360 = num224;
			}
			else
			{
				num224 = 1877842691;
				num360 = num224;
			}
			continue;
			IL_5d0b:
			int num361;
			if (_pl._ul())
			{
				num224 = 9795845;
				num361 = num224;
			}
			else
			{
				num224 = 763815701;
				num361 = num224;
			}
			continue;
			IL_5618:
			int num362;
			if (num298 < array13.Length)
			{
				num224 = 189708843;
				num362 = num224;
			}
			else
			{
				num224 = 1327020672;
				num362 = num224;
			}
			continue;
			IL_6722:
			int num363;
			if (!(text3 == "--get-installer"))
			{
				num224 = 854820823;
				num363 = num224;
			}
			else
			{
				num224 = 124397039;
				num363 = num224;
			}
			continue;
			IL_521e:
			bool flag39 = false;
			string text130 = "";
			string text131 = _pl._8i(out flag39, out text130);
			_te("下载引擎:     " + ((text131 == null) ? "不可用 (没找到 2.13 登录器本体, 也没装 Node.js)" : (text130 + "  -> " + text131)));
			_te("登录器组件:   " + _pl._hf(_pl._DI()));
			int num364;
			if (text114 == null)
			{
				num224 = 1982058862;
				num364 = num224;
			}
			else
			{
				num224 = 1208282527;
				num364 = num224;
			}
			continue;
			IL_5cbc:
			int num365;
			if (!(text3 == "--undo-shortcuts"))
			{
				num224 = 839355232;
				num365 = num224;
			}
			else
			{
				num224 = 571994591;
				num365 = num224;
			}
			continue;
			IL_65ae:
			int num366;
			if (text3 == "--pack")
			{
				num224 = 643875261;
				num366 = num224;
			}
			else
			{
				num224 = 1621943161;
				num366 = num224;
			}
			continue;
			IL_4ffc:
			_te("现在: " + (_pl._VI(File.ReadAllBytes(text18)) ? "更新弹窗已屏蔽" : "还没屏蔽"));
			_te("(这只是改 app.asar 里两个字节, 想还原就 --restore 从 .bak 复制回来)");
			int num367;
			if (flag28)
			{
				num224 = 278703961;
				num367 = num224;
			}
			else
			{
				num224 = 57009662;
				num367 = num224;
			}
			continue;
			IL_55c2:
			int num368;
			if (text3 == "--no-update-prompt")
			{
				num224 = 153477151;
				num368 = num224;
			}
			else
			{
				num224 = 517982834;
				num368 = num224;
			}
			continue;
			IL_649b:
			int num369;
			if (!(text3 == "--engine-off"))
			{
				num224 = 1723639924;
				num369 = num224;
			}
			else
			{
				num224 = 127841724;
				num369 = num224;
			}
			continue;
			IL_5c56:
			int num370;
			if (text3 == "--block-update")
			{
				num224 = 1941622320;
				num370 = num224;
			}
			else
			{
				num224 = 1599158728;
				num370 = num224;
			}
			continue;
			IL_4b1e:
			int num371;
			if (!(text3 == "--verify"))
			{
				num224 = 771742952;
				num371 = num224;
			}
			else
			{
				num224 = 316725243;
				num371 = num224;
			}
			continue;
			IL_6403:
			int num372;
			if (!(text3 == "--boot-on"))
			{
				num224 = 1194134050;
				num372 = num224;
			}
			else
			{
				num224 = 158723980;
				num372 = num224;
			}
			continue;
			IL_50ea:
			int num373;
			if (text18 != null)
			{
				num224 = 1320250403;
				num373 = num224;
			}
			else
			{
				num224 = 1666663199;
				num373 = num224;
			}
			continue;
			IL_5b22:
			int num374;
			if (!(text3 == "--launch"))
			{
				num224 = 195602452;
				num374 = num224;
			}
			else
			{
				num224 = 195302645;
				num374 = num224;
			}
			continue;
			IL_61cb:
			int num375;
			if (!(text3 == "--engine"))
			{
				num224 = 1095058649;
				num375 = num224;
			}
			else
			{
				num224 = 127841724;
				num375 = num224;
			}
			continue;
			IL_5519:
			text88 = _pl._vj(text18);
			int num376;
			if (text3 == "--restore-all")
			{
				num224 = 909886625;
				num376 = num224;
			}
			else
			{
				num224 = 86821901;
				num376 = num224;
			}
			continue;
			IL_509c:
			flag38 = _pl._uG(text18, 0L, out text129);
			if (!flag38)
			{
				num224 = ((int)num4 * -674121861) ^ -1031406593;
				continue;
			}
			text128 = "[成功] ";
			goto IL_5983;
			IL_6080:
			int num377;
			if (text3 == "--fix-shortcuts")
			{
				num224 = 942413823;
				num377 = num224;
			}
			else
			{
				num224 = 208773766;
				num377 = num224;
			}
			continue;
			IL_5a7b:
			text127 = "[失败] ";
			goto IL_5a8d;
			IL_5a41:
			int num378;
			if (!(text3 == "--mod-launcher"))
			{
				num224 = 1881551131;
				num378 = num224;
			}
			else
			{
				num224 = 155772037;
				num378 = num224;
			}
			continue;
			IL_605c:
			int num379;
			if (text3 == "--restore-files")
			{
				num224 = 909886625;
				num379 = num224;
			}
			else
			{
				num224 = 561495529;
				num379 = num224;
			}
			continue;
			IL_4dbc:
			text120 = _pl._Og(array15);
			_te("asar 语言标记:  " + (text120 ?? "未识别"));
			_te("ini -culture:   " + (_pl._0F(directoryName) ?? "(没有 ini)"));
			int num380;
			if (text119 == null)
			{
				num224 = 1033580192;
				num380 = num224;
			}
			else
			{
				num224 = 82101514;
				num380 = num224;
			}
			continue;
			IL_5501:
			int num381;
			if (!flag36)
			{
				num224 = 514444600;
				num381 = num224;
			}
			else
			{
				num224 = 2121650868;
				num381 = num224;
			}
			continue;
			IL_5ff0:
			int num382;
			if (text92 != null)
			{
				num224 = 219349689;
				num382 = num224;
			}
			else
			{
				num224 = 1485726813;
				num382 = num224;
			}
			continue;
			IL_5a29:
			int num383;
			if (!flag33)
			{
				num224 = 121427105;
				num383 = num224;
			}
			else
			{
				num224 = 318658594;
				num383 = num224;
			}
		}
		goto IL_468b;
		IL_6b37:
		num250 = 79264607;
		goto IL_6b3c;
		IL_7253:
		int num384 = _z._6L(text3);
		int num385;
		if (num384 >= 0)
		{
			num262 = 545977994;
			num385 = num262;
		}
		else
		{
			num262 = 1463979765;
			num385 = num262;
		}
		goto IL_71c1;
		IL_2317:
		if (!_dj._Lk)
		{
			goto IL_2321;
		}
		goto IL_375c;
	}

	[CompilerGenerated]
	private static void _wK(string P_0)
	{
		_te(P_0);
	}

	[CompilerGenerated]
	private static void _WJ(string P_0)
	{
		_te(P_0);
	}

	[CompilerGenerated]
	private static void _SK(string P_0)
	{
		_te(P_0);
	}

	[CompilerGenerated]
	private static void _bD(string P_0)
	{
		_te(P_0);
	}

	[CompilerGenerated]
	private static void _bd(string P_0)
	{
		_te(P_0);
	}

	static void _202D_202D_200D_200C_206B_206C_202C_206E_206D_202D_202A_202B_206B_200F_206C_206F_200B_206E_206B_202A_202C_202B_200B_200D_202C_206F_202D_206F_206E_202D_202D_206A_202B_206E_206F_206E_206D_202A_200E_202E_202E(string P_0)
	{
		Console.WriteLine(P_0);
	}

	static string _206C_202C_200F_202C_202C_206C_206E_202D_202E_202B_200B_200C_202E_200E_200E_206E_202E_206B_200C_200C_206B_200B_200D_200F_202C_200E_202D_202D_206E_202A_202A_200F_206A_206E_206E_202C_200C_206E_202D_202D_202E()
	{
		return Application.ExecutablePath;
	}

	static string _206C_202D_200C_202E_200E_202A_202D_202B_200B_202A_202C_206F_202C_200B_202A_206E_206F_200E_200C_206C_200C_200E_200D_200B_206E_202C_206B_202B_202C_206F_206F_202A_200B_202E_206B_200C_202E_206A_200B_200F_202E(string P_0)
	{
		return Path.GetDirectoryName(P_0);
	}

	static string _206C_206D_206C_200B_202E_206D_200E_200F_200D_206B_202A_206A_202A_200D_202C_200D_206E_206A_202A_206C_200F_200C_206C_202B_202D_206B_202C_202D_206A_202B_206F_206B_202A_202D_200F_200C_206A_200F_202E_206C_202E(string P_0, string P_1)
	{
		return Path.Combine(P_0, P_1);
	}

	static string _206A_202D_202A_206D_202C_200F_206A_200E_206E_202B_200D_202E_206B_206B_202E_202B_202B_200E_200F_206A_206F_202D_202B_202C_206A_206A_200C_206C_206C_206D_206F_206D_200C_200C_200E_206A_200B_206F_202A_202B_202E()
	{
		return Environment.NewLine;
	}

	static string _206E_202C_202B_202E_206D_202E_206D_206C_206D_206F_202B_202D_206F_200C_202E_200D_200E_206B_202E_200C_200E_202D_200F_202B_202C_206A_202A_200E_200F_200B_200B_200E_202D_206B_206C_202E_200F_200D_206E_206E_202E(string P_0, string P_1)
	{
		return P_0 + P_1;
	}

	static UTF8Encoding _206E_200B_200D_206D_200D_200C_202A_200D_206E_206C_202C_202B_200B_202B_202B_206B_202E_206F_202E_206D_200C_202D_202A_200E_200F_200B_206B_200E_206B_206A_200E_206A_206B_200E_200D_202C_200F_206C_200E_200E_202E(bool P_0)
	{
		return new UTF8Encoding(P_0);
	}

	static void _200B_206F_202A_202A_206F_202A_202A_200C_202C_200D_200B_206E_202C_206A_202C_202D_202C_200C_200F_202E_202C_200C_200F_202A_200B_200D_200C_200F_200F_200B_200D_200F_206B_200B_202C_206B_206C_202D_206E_202B_202E(string P_0, string P_1, Encoding P_2)
	{
		File.AppendAllText(P_0, P_1, P_2);
	}

	static Encoding _206B_206B_206B_202D_202E_206E_202C_202E_202C_202D_206D_206C_202D_202C_200E_206A_200E_206D_200B_200B_206B_206E_202E_206E_202B_206A_206D_206E_206B_200D_206D_200B_202D_200F_200F_200C_206F_206E_202D_202C_202E()
	{
		return Encoding.UTF8;
	}

	static void _202C_202A_202A_202E_206C_202C_200B_200B_206F_202E_202C_206B_200B_202A_200C_202A_202D_202A_202D_202E_206D_202B_202C_202C_200F_206B_206E_206C_202B_200F_200C_202C_202C_206E_206A_206D_206D_202C_200C_202D_202E(Encoding P_0)
	{
		Console.OutputEncoding = P_0;
	}

	static string _202E_202B_206C_206C_206B_202E_202D_206D_206A_202C_206B_200E_202A_200C_206A_200C_202E_200E_206C_200D_202E_200F_206C_206E_202E_202D_202D_202B_206C_202C_206F_202C_206C_202C_202A_202D_202A_200D_206F_202C_202E(string P_0, string P_1, string P_2)
	{
		return P_0 + P_1 + P_2;
	}

	static string _202C_202A_200B_206A_200C_202A_206C_206F_206F_206A_200E_202D_206E_206B_206C_206A_206E_206E_202E_206A_206C_200E_202D_200D_206C_202E_200E_200F_202D_202B_200C_206D_200C_206D_206C_206A_206A_206B_200C_202E(string P_0, string[] P_1)
	{
		return string.Join(P_0, P_1);
	}

	static string _206C_202A_202B_202C_206A_206B_200F_202A_206A_206B_206E_206A_200F_200D_206A_206B_206B_200C_206F_200D_206C_200E_206A_200C_200E_202B_202E_206C_202E_202C_206E_200B_202D_202D_206C_206C_202B_206B_200F_206E_202E(string P_0)
	{
		return P_0.Trim();
	}

	static bool _200B_202C_200B_206A_202E_206A_206A_206E_206B_200D_206F_200F_202C_206F_200F_200D_200E_206C_202C_206A_200C_206D_206D_202C_202A_202C_202E_202C_206A_202D_200F_202C_200B_202A_206D_200C_200F_202B_202B_200F_202E(string P_0, string P_1)
	{
		return P_0 == P_1;
	}

	static bool _202A_202A_206B_202C_200E_206D_206A_206C_200F_202C_202D_202C_202C_202B_200D_206D_206B_202E_206E_206A_200E_206E_200B_206B_202C_202B_206C_202A_200F_206D_200B_200B_200B_202B_202B_200E_200C_200E_206C_202E_202E(string P_0, string P_1)
	{
		return P_0.StartsWith(P_1);
	}

	static bool _202C_200F_206D_206A_206E_200B_206D_200C_202B_202C_200D_206C_206C_206E_200E_200C_206C_206B_202E_202C_206F_200D_200D_200C_202A_206B_206E_206F_206A_206E_202E_206E_206A_206F_206F_200B_202A_202E_206F_202D_202E(string P_0, string P_1)
	{
		return P_0 != P_1;
	}

	static string _206E_202D_206E_202D_200D_206E_206E_200B_200E_206D_202A_206F_202B_206B_206E_202B_202C_200C_206E_200B_202A_202A_200D_202A_206D_206C_202C_202B_200D_200B_200E_202A_202A_202A_206B_202A_200E_200C_206E_200C_202E(string P_0, string P_1, string P_2, string P_3)
	{
		return P_0 + P_1 + P_2 + P_3;
	}

	static string _202B_202E_200B_206F_206E_202E_202A_200C_200F_206A_206F_202C_202A_202C_200D_206C_202B_202A_200F_206F_206C_206A_206E_202E_202D_202B_202E_206D_200F_202A_206F_200E_206B_206B_206B_200D_202D_202E_202E_202E(object P_0, object P_1, object P_2)
	{
		return string.Concat(P_0, P_1, P_2);
	}

	static string _200D_206E_202D_206C_200F_200F_200F_202A_200F_206B_202B_200C_202C_206E_202C_206E_206B_200D_202A_206E_206D_202A_206D_200D_200E_206B_200D_200D_206D_200B_206A_200F_200D_202B_202B_206A_206A_202B_202A_206F_202E(object[] P_0)
	{
		return string.Concat(P_0);
	}

	static string _206D_202E_206F_200E_206F_202E_200C_206D_200F_202B_202A_200E_202D_202E_206F_206A_200E_202C_200F_206F_200B_200B_202D_200C_202E_200B_206B_200C_206A_200F_202C_206B_206C_200F_200E_200F_200C_202D_200C_206D_202E(string P_0, string P_1, string P_2)
	{
		return Path.Combine(P_0, P_1, P_2);
	}

	static bool _206D_200E_206D_206E_206E_206D_202B_200E_206B_200C_202B_206B_200E_202C_202D_206B_200B_200D_202A_200D_206E_202E_206D_206E_206F_200F_202B_200C_200C_200B_206D_200E_202A_202A_202B_202B_202E_202D_202A_206A_202E(string P_0)
	{
		return File.Exists(P_0);
	}

	static byte[] _200D_206A_200D_200D_206C_206F_206B_202D_202A_200B_206A_202B_200C_202D_202D_202A_200F_200B_202E_202D_202A_206D_206D_206F_200E_206E_206C_202D_206B_202C_200B_206A_200B_202D_206F_206C_206B_206A_202D_206A_202E(string P_0)
	{
		return File.ReadAllBytes(P_0);
	}

	static Assembly _206D_202A_202A_202A_206F_206B_202E_202C_202C_200C_202E_200B_206B_200C_200D_206F_202B_200F_202B_206C_206C_206F_200F_200F_202E_200F_206B_200F_206A_206B_206B_202B_202D_206D_202D_206B_200F_200D_206E_202D_202E()
	{
		return Assembly.GetExecutingAssembly();
	}

	static string[] _206B_202E_202D_206F_200F_206B_202E_206E_200C_202C_206C_206A_202E_200B_202E_206F_206A_206C_202C_200E_202C_202C_202B_202D_200E_206E_202E_200C_202A_202E_200E_202E_206A_206B_206D_206B_200C_206E_202A_206C_202E(Assembly P_0)
	{
		return P_0.GetManifestResourceNames();
	}

	static string _202A_206F_200F_206E_202D_200D_200C_200F_206E_200F_206B_206B_206D_200B_206A_206E_200E_206B_206B_200B_206B_206C_206F_206F_200C_206F_202E_206D_202D_200F_202B_202A_206D_200C_206E_200F_202D_206C_206A_202C_202E(Exception P_0)
	{
		return P_0.Message;
	}

	static int _206E_200C_200B_206D_202D_206B_202D_206B_202E_200D_202D_202D_206C_202A_206D_200D_202C_200F_200B_202D_200F_206D_206E_206D_200C_202D_200C_206E_202A_202D_206B_202A_206F_202D_200B_200C_200F_206E_206E_202D_202E(byte[] P_0, int P_1)
	{
		return BitConverter.ToInt32(P_0, P_1);
	}

	static string _200E_200B_200F_202A_200B_202A_202D_202C_200C_200B_206D_200E_200E_200D_200D_206D_200C_206F_202E_202B_200C_200E_202B_200E_200F_200C_202B_202A_202B_200B_206C_202B_200C_202C_206E_206D_206F_206B_200F_202A_202E(object P_0, object P_1)
	{
		return string.Concat(P_0, P_1);
	}

	static FileInfo _206A_202C_206B_202B_206F_202A_200F_200E_206F_206A_200E_202D_202E_200C_202E_200F_200B_200E_200E_206D_202D_202B_206F_206F_202D_206A_206B_206A_206F_202C_200F_206D_206D_202A_206F_206C_200E_200F_202C_202E_202E(string P_0)
	{
		return new FileInfo(P_0);
	}

	static long _200E_200E_206C_200D_200C_200F_206E_200B_200F_206D_200D_206E_206E_200C_200C_202E_200F_202A_202E_202E_200B_206C_206E_206C_200E_202A_200E_200C_202B_200B_200E_202C_202C_206F_200B_202C_202B_206A_200B_206C_202E(FileInfo P_0)
	{
		return P_0.Length;
	}

	static string _200C_202A_200F_200D_206A_202A_200F_202D_202D_200E_200B_202C_206E_202E_206B_202B_200C_200D_202A_202B_206E_200F_206D_206A_206A_206D_200C_206D_206F_202D_206E_200E_202D_200D_206A_200F_202C_202D_202E_206B_202E(string[] P_0)
	{
		return string.Concat(P_0);
	}

	static bool _206C_200F_206C_202B_202A_200B_206C_202C_206C_200B_202C_200F_202E_202C_206A_200E_202C_200B_202E_206F_206D_200F_200D_202B_202C_202A_202B_200C_200C_200E_206B_202D_202D_206A_202C_202B_200C_202A_200C_206F_202E(string P_0, string P_1, StringComparison P_2)
	{
		return P_0.Equals(P_1, P_2);
	}

	static string _202C_202A_202C_202A_202D_202C_206B_206A_206B_202A_202E_200C_202A_200E_206D_206D_206C_202C_206B_206D_206B_206C_200D_200F_200F_200B_200B_206F_202B_200C_202E_206E_206C_200E_200F_206C_202C_200C_200D_202A_202E(string P_0)
	{
		return Path.GetFullPath(P_0);
	}

	static string[] _206E_200B_206C_202B_200C_206E_202C_206D_200B_206E_206C_206D_200B_202C_206E_200E_202E_200F_206D_206C_202C_200E_202C_200F_206B_206A_202C_206E_202C_206E_206E_202E_206E_206E_202D_202D_206F_202D_200E_206B_202E(string P_0, string[] P_1, StringSplitOptions P_2)
	{
		return P_0.Split(P_1, P_2);
	}

	static string _200D_206C_206E_202C_202A_202D_200B_200D_206F_202B_206F_202D_206D_200D_200B_200B_200B_206E_206B_206A_200B_200F_202B_202E_200B_206A_202E_206E_206A_200B_202C_202D_202D_206E_202B_200E_206F_202D_206B_206B_202E(string P_0, string P_1, string P_2)
	{
		return P_0.Replace(P_1, P_2);
	}

	static string[] _202B_206F_200D_202E_200B_206E_202C_202A_202A_206B_202B_206F_206C_200E_202A_202C_206B_200F_202B_202A_206E_206E_206F_206D_202A_200C_206D_200C_200C_200E_206A_200B_202E_202B_202B_200B_206D_206B_206E_202B_202E(string P_0, string P_1)
	{
		return Directory.GetFiles(P_0, P_1);
	}

	static string _202B_200D_206C_206A_202A_202A_202B_206A_206E_200F_206F_200D_202C_206E_206F_206A_200D_200B_200B_200E_206F_200F_206A_202E_202B_202A_206A_202D_200D_206C_202D_200F_202B_200D_206B_206D_202C_200F_206A_206C_202E(string P_0)
	{
		return Path.GetFileName(P_0);
	}

	static void _206B_202D_206B_206E_206C_200C_200D_200D_202B_206D_206D_200E_206D_202A_206D_200E_206C_202A_200B_202C_200C_206F_200F_200F_202E_202B_200B_206A_206D_206C_202E_206C_206E_200E_202E_202E_206E_200B_200F_202A_202E(string P_0, string P_1, bool P_2)
	{
		File.Copy(P_0, P_1, P_2);
	}

	static void _206F_200E_202A_200C_200B_202B_206F_202E_202D_200F_200E_206C_206E_206A_202B_206E_206F_202A_200E_206A_202E_206C_202C_202A_206B_206C_200D_200D_200E_206C_202D_200B_200C_202D_202B_202B_206A_200E_200D_206C_202E(string P_0)
	{
		File.Delete(P_0);
	}

	static void _202C_200B_206D_202B_206F_200E_202B_200E_200D_206C_200C_202D_202D_202D_206C_206E_206E_202B_200F_202D_202C_206C_206C_202C_206C_200F_206B_200E_206A_200D_202B_202E_206F_202E_200F_200C_202B_200C_206D_206C_202E(string P_0, string P_1)
	{
		File.Copy(P_0, P_1);
	}

	static byte[] _206F_202B_202A_206F_200E_202A_202D_200D_202D_202A_206C_200D_202D_200E_202E_202A_206E_202A_200B_202D_206A_206E_200F_202D_200B_202B_200E_206A_200F_206F_206A_206F_202D_206C_206C_206B_200B_202C_202D_206A_202E(Encoding P_0, string P_1)
	{
		return P_0.GetBytes(P_1);
	}

	static void _202E_200C_200D_206E_202E_202C_206F_200E_200B_206F_206B_202D_200F_202A_202E_200E_202C_202A_206E_200D_202E_202C_202D_200C_200E_200F_206C_200B_202C_200E_202D_206F_202D_200E_202A_206F_206B_206C_206A_202E(string P_0, byte[] P_1)
	{
		File.WriteAllBytes(P_0, P_1);
	}

	static int _206C_202C_202E_202E_206B_206C_200F_200D_206E_200D_202B_200C_202B_200E_202A_200F_206F_202B_200B_202A_206F_202D_206A_206D_200F_206C_206E_206D_202B_202A_206F_206F_206B_202C_206C_206D_202A_200F_202C_206A_202E(string P_0, string P_1)
	{
		return P_0.IndexOf(P_1);
	}
}
