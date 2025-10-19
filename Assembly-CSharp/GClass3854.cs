using System;
using System.Globalization;

// Token: 0x02001FAE RID: 8110
public abstract class GClass3854
{
	// Token: 0x0600FA52 RID: 64082 RVA: 0x00220F63 File Offset: 0x0021F163
	public static string ToThousandsString(this int obj)
	{
		return obj.ToString("n", GClass3854.NumberFormatInfo_0);
	}

	// Token: 0x0400C038 RID: 49208
	[NonSerialized]
	public static NumberFormatInfo NumberFormatInfo_0 = new NumberFormatInfo
	{
		NumberGroupSeparator = " ",
		NumberDecimalDigits = 0
	};
}
