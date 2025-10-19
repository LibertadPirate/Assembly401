using System;

// Token: 0x02000EDD RID: 3805
public class Class1072
{
	// Token: 0x0600759B RID: 30107 RVA: 0x004571CC File Offset: 0x004553CC
	public static double DateToValue(DateTime dateTime)
	{
		return (dateTime - Class1072.DateTime_0).TotalSeconds;
	}

	// Token: 0x0600759C RID: 30108 RVA: 0x001C6BAD File Offset: 0x001C4DAD
	public static string DateToTimeString(DateTime dateTime)
	{
		return dateTime.ToString("t");
	}

	// Token: 0x0600759D RID: 30109 RVA: 0x001C6BBB File Offset: 0x001C4DBB
	public static string DateToDateString(DateTime dateTime)
	{
		return dateTime.ToString("d");
	}

	// Token: 0x0600759E RID: 30110 RVA: 0x001C6BC9 File Offset: 0x001C4DC9
	public static string DateToDateTimeString(DateTime dateTime)
	{
		return string.Format("{0}{1}{2}", dateTime.ToString("d"), Environment.NewLine, dateTime.ToString("t"));
	}

	// Token: 0x0600759F RID: 30111 RVA: 0x004571EC File Offset: 0x004553EC
	public static DateTime ValueToDate(double value)
	{
		DateTime dateTime_ = Class1072.DateTime_0;
		return dateTime_.AddSeconds(value);
	}

	// Token: 0x040064C8 RID: 25800
	[NonSerialized]
	public static DateTime DateTime_0 = new DateTime(1970, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc);
}
