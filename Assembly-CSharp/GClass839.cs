using System;
using System.Text;

// Token: 0x020006A5 RID: 1701
public abstract class GClass839
{
	// Token: 0x06003835 RID: 14389 RVA: 0x0034C750 File Offset: 0x0034A950
	static GClass839()
	{
		for (int i = 0; i < GClass839.String_1.Length; i++)
		{
			GClass839.String_1[i] = i.ToString();
		}
	}

	// Token: 0x06003836 RID: 14390 RVA: 0x0034C798 File Offset: 0x0034A998
	public static void AppendDigitalValue(this StringBuilder stringBuilder, float f)
	{
		if (f < 0f)
		{
			stringBuilder.Append(GClass839.String_0);
			f = Math.Abs(f);
		}
		int num = (int)Math.Truncate((double)f);
		int num2 = (int)((f - (float)num) * 1000f);
		if (num >= GClass839.String_1.Length)
		{
			num = GClass839.String_1.Length - 2;
		}
		if (num2 >= GClass839.String_1.Length)
		{
			num2 = GClass839.String_1.Length - 2;
		}
		stringBuilder.Append(GClass839.String_1[num + 1]);
		stringBuilder.Append('.');
		stringBuilder.Append(GClass839.String_1[num2 + 1]);
	}

	// Token: 0x06003837 RID: 14391 RVA: 0x0034C82C File Offset: 0x0034AA2C
	public static void AppendDigitalValue(this StringBuilder stringBuilder, double f)
	{
		if (f < 0.0)
		{
			stringBuilder.Append(GClass839.String_0);
			f = Math.Abs(f);
		}
		int num = (int)Math.Truncate(f);
		int num2 = (int)((f - (double)num) * 1000.0);
		if (num >= GClass839.String_1.Length)
		{
			num = GClass839.String_1.Length - 2;
		}
		if (num2 >= GClass839.String_1.Length)
		{
			num2 = GClass839.String_1.Length - 2;
		}
		stringBuilder.Append(GClass839.String_1[num]);
		stringBuilder.Append('.');
		stringBuilder.Append(GClass839.String_1[num2]);
	}

	// Token: 0x06003838 RID: 14392 RVA: 0x0034C8C0 File Offset: 0x0034AAC0
	public static void AppendDigitalValue(this StringBuilder stringBuilder, int @int, int charsCount = -1)
	{
		if (@int < 0)
		{
			stringBuilder.Append(GClass839.String_0);
			@int = Math.Abs(@int);
		}
		if (@int >= GClass839.String_1.Length)
		{
			@int = GClass839.String_1.Length - 2;
		}
		string text = GClass839.String_1[@int];
		if (charsCount < 0)
		{
			stringBuilder.Append(text);
			return;
		}
		int num = charsCount - text.Length;
		for (int i = 0; i < num; i++)
		{
			stringBuilder.Append(GClass839.String_1[0]);
		}
		stringBuilder.Append(text);
	}

	// Token: 0x04002C5D RID: 11357
	[NonSerialized]
	public const int Int_0 = 1000;

	// Token: 0x04002C5E RID: 11358
	[NonSerialized]
	public static string String_0 = "-";

	// Token: 0x04002C5F RID: 11359
	[NonSerialized]
	public static string[] String_1 = new string[1001];
}
