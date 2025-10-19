using System;
using System.Collections.Generic;
using System.Linq;

// Token: 0x0200068B RID: 1675
public abstract class GClass815
{
	// Token: 0x060037AF RID: 14255 RVA: 0x0034AEA4 File Offset: 0x003490A4
	public static void smethod_0(string name)
	{
		if (GClass815.List_0.Count == 0)
		{
			for (int i = 0; i < GClass815.String_2.Length; i++)
			{
				GClass815.List_0.Add(i);
			}
			GClass815.List_0 = GClass815.List_0.Randomize<int>().ToList<int>();
		}
		int num = GClass815.List_0[GClass815.List_0.Count - 1];
		GClass815.List_0.RemoveAt(GClass815.List_0.Count - 1);
		string arg = GClass815.String_2[num];
		GClass815.Dictionary_0[name] = string.Format("<color=#{0}><b>!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!</b></color> <b>{1}:</b> ", arg, name);
	}

	// Token: 0x060037B0 RID: 14256 RVA: 0x0019BCB1 File Offset: 0x00199EB1
	public static string smethod_1(string name)
	{
		if (!GClass815.Dictionary_0.ContainsKey(name))
		{
			GClass815.smethod_0(name);
		}
		return GClass815.Dictionary_0[name];
	}

	// Token: 0x060037B1 RID: 14257 RVA: 0x0019BCD1 File Offset: 0x00199ED1
	public static void NLogFormat(string name, string format, params object[] args)
	{
	}

	// Token: 0x060037B2 RID: 14258 RVA: 0x0019BCD3 File Offset: 0x00199ED3
	public static void NLog(string name, object message)
	{
	}

	// Token: 0x060037B3 RID: 14259 RVA: 0x0019BCD5 File Offset: 0x00199ED5
	public static void LogFormat(string format, params object[] args)
	{
	}

	// Token: 0x060037B4 RID: 14260 RVA: 0x0019BCD7 File Offset: 0x00199ED7
	public static void Log(object message)
	{
	}

	// Token: 0x04002BEC RID: 11244
	[NonSerialized]
	public const string String_0 = "<color=#{0}><b>!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!</b></color> <b>{1}:</b> ";

	// Token: 0x04002BED RID: 11245
	[NonSerialized]
	public static Dictionary<string, string> Dictionary_0 = new Dictionary<string, string>();

	// Token: 0x04002BEE RID: 11246
	[NonSerialized]
	public const string String_1 = "default";

	// Token: 0x04002BEF RID: 11247
	[NonSerialized]
	public static List<int> List_0 = new List<int>();

	// Token: 0x04002BF0 RID: 11248
	[NonSerialized]
	public static string[] String_2 = new string[]
	{
		"FF0000",
		"00FF00",
		"0000FF",
		"FFFF00",
		"FF00FF",
		"00FFFF",
		"000000",
		"800000",
		"008000",
		"000080",
		"808000",
		"800080",
		"008080",
		"808080",
		"C00000",
		"00C000",
		"0000C0",
		"C0C000",
		"C000C0",
		"00C0C0",
		"C0C0C0",
		"400000",
		"004000",
		"000040",
		"404000",
		"400040",
		"004040",
		"404040",
		"200000",
		"002000",
		"000020",
		"202000",
		"200020",
		"002020",
		"202020",
		"600000",
		"006000",
		"000060",
		"606000",
		"600060",
		"006060",
		"606060",
		"A00000",
		"00A000",
		"0000A0",
		"A0A000",
		"A000A0",
		"00A0A0",
		"A0A0A0",
		"E00000",
		"00E000",
		"0000E0",
		"E0E000",
		"E000E0",
		"00E0E0",
		"E0E0E0"
	};
}
