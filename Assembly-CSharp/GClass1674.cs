using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

// Token: 0x02000F24 RID: 3876
public abstract class GClass1674
{
	// Token: 0x06007898 RID: 30872 RVA: 0x00461E00 File Offset: 0x00460000
	public static string TraderFormat(this TimeSpan timeLeft)
	{
		string text = (timeLeft.Days > 0) ? (timeLeft.Days.ToString() + " d. ") : string.Empty;
		string text2 = timeLeft.Hours.ToString("D2");
		string text3 = timeLeft.Minutes.ToString("D2");
		string text4 = timeLeft.Seconds.ToString("D2");
		return string.Concat(new string[]
		{
			text,
			text2,
			":",
			text3,
			":",
			text4
		});
	}

	// Token: 0x06007899 RID: 30873 RVA: 0x00461EA8 File Offset: 0x004600A8
	public static string EftArenaTransferFormat(this TimeSpan timeLeft)
	{
		string str = timeLeft.Minutes.ToString("D2");
		string str2 = timeLeft.Seconds.ToString("D2");
		return str + ":" + str2;
	}

	// Token: 0x0600789A RID: 30874 RVA: 0x00461EEC File Offset: 0x004600EC
	public static void Deconstruct(this TimeSpan span, out int hours, out int minutes, out int seconds)
	{
		ValueTuple<int, int, int> valueTuple = span.Decompose();
		hours = valueTuple.Item1;
		minutes = valueTuple.Item2;
		seconds = valueTuple.Item3;
	}

	// Token: 0x0600789B RID: 30875 RVA: 0x00461F18 File Offset: 0x00460118
	[return: TupleElementNames(new string[]
	{
		"hours",
		"minutes",
		"seconds"
	})]
	public static ValueTuple<int, int, int> Decompose(this TimeSpan span)
	{
		int num = (int)span.TotalHours;
		if (num < 0)
		{
			num = 0;
		}
		int num2 = span.Minutes;
		if (num2 < 0)
		{
			num2 = 0;
		}
		int num3 = span.Seconds;
		if (num3 < 0)
		{
			num3 = 0;
		}
		return new ValueTuple<int, int, int>(num, num2, num3);
	}

	// Token: 0x0600789C RID: 30876 RVA: 0x00461F58 File Offset: 0x00460158
	public static TimeSpan Clamp(this TimeSpan span, TimeSpan from, TimeSpan to)
	{
		long ticks = from.Ticks;
		long ticks2 = to.Ticks;
		return TimeSpan.FromTicks(GClass1674.smethod_0(span.Ticks, ticks, ticks2));
	}

	// Token: 0x0600789D RID: 30877 RVA: 0x001C8EF3 File Offset: 0x001C70F3
	public static long smethod_0(long value, long min, long max)
	{
		if (value < min)
		{
			return min;
		}
		if (value <= max)
		{
			return value;
		}
		return max;
	}

	// Token: 0x0600789E RID: 30878 RVA: 0x00461F88 File Offset: 0x00460188
	public static TimeSpan MultiplyByPercent(this TimeSpan multiplicand, int percent)
	{
		return TimeSpan.FromTicks(multiplicand.Ticks + multiplicand.Ticks * (long)percent / 100L).Clamp(TimeSpan.FromDays(0.0), TimeSpan.FromDays(30.0));
	}

	// Token: 0x0600789F RID: 30879 RVA: 0x001C8F02 File Offset: 0x001C7102
	public static TimeSpan Multiply(this TimeSpan multiplicand, float multiplier)
	{
		return TimeSpan.FromTicks((long)((float)multiplicand.Ticks * multiplier)).Clamp(TimeSpan.FromDays(0.0), TimeSpan.FromDays(30.0));
	}

	// Token: 0x060078A0 RID: 30880 RVA: 0x001C8F35 File Offset: 0x001C7135
	public static int RoundedSeconds(this TimeSpan timeSpan)
	{
		return (int)Mathf.Round((float)timeSpan.Ticks / 10000000f % 60f);
	}

	// Token: 0x060078A1 RID: 30881 RVA: 0x00461FD8 File Offset: 0x004601D8
	public static string TimeLeftShortFormat(this TimeSpan timeSpan, char separator = ' ')
	{
		int num = (int)timeSpan.TotalHours;
		int minutes = timeSpan.Minutes;
		GClass1674.List_0.Clear();
		if (num > 0)
		{
			GClass1674.List_0.Add(num.ToString() + " " + "HOURS".Localized(null));
		}
		if (minutes > 0)
		{
			GClass1674.List_0.Add(minutes.ToString() + " " + "MIN".Localized(null));
		}
		if (num < 1)
		{
			GClass1674.List_0.Add(timeSpan.Seconds.ToString() + " " + "SEC".Localized(null));
		}
		return string.Join(separator.ToString(), GClass1674.List_0);
	}

	// Token: 0x060078A2 RID: 30882 RVA: 0x00462098 File Offset: 0x00460298
	public static string RagfairDateFormatLong(this TimeSpan timeSpan)
	{
		if (timeSpan.Days > 0)
		{
			return string.Format("{0:D2}d {1:D2}:{2:D2}:{3:D2}", new object[]
			{
				Mathf.Max(0, timeSpan.Days),
				Mathf.Max(0, timeSpan.Hours),
				Mathf.Max(0, timeSpan.Minutes),
				Mathf.Max(0, timeSpan.Seconds)
			});
		}
		return string.Format("{0:D2}:{1:D2}:{2:D2}", Mathf.Max(0, timeSpan.Hours), Mathf.Max(0, timeSpan.Minutes), Mathf.Max(0, timeSpan.Seconds));
	}

	// Token: 0x060078A3 RID: 30883 RVA: 0x00462154 File Offset: 0x00460354
	public static string TimePassedFormat(this TimeSpan timeSpan)
	{
		string format = "ragfair/Created {0} ago".Localized(null);
		if (timeSpan.TotalSeconds <= 5.0)
		{
			return string.Format(format, "< 5 s");
		}
		if (timeSpan.TotalMinutes <= 1.0)
		{
			return string.Format(format, "< 1 m");
		}
		if (timeSpan.TotalMinutes <= 10.0)
		{
			return string.Format(format, "< 10 m");
		}
		if (timeSpan.TotalMinutes <= 30.0)
		{
			return string.Format(format, "< 30 m");
		}
		if (timeSpan.TotalHours <= 1.0)
		{
			return string.Format(format, "< 1 h");
		}
		if (timeSpan.TotalHours <= 12.0)
		{
			return string.Format(format, "< 12 h");
		}
		if (timeSpan.TotalHours <= 24.0)
		{
			return string.Format(format, "< 1 d");
		}
		return string.Format(format, ((int)timeSpan.TotalDays).ToString() + " d");
	}

	// Token: 0x060078A4 RID: 30884 RVA: 0x00462260 File Offset: 0x00460460
	public static string RagfairDateFormatShort(this TimeSpan timeSpan)
	{
		int num = (int)timeSpan.TotalHours;
		if (num >= 24)
		{
			return string.Format("{0:D2}d {1:D2}h", timeSpan.Days, timeSpan.Hours);
		}
		if (num >= 5)
		{
			return string.Format("{0:D2}h", timeSpan.Hours);
		}
		if (num >= 1)
		{
			return string.Format("{0:D2}h:{1:D2}m", timeSpan.Hours, timeSpan.Minutes);
		}
		return string.Format("{0:D2}:{1:D2}:{2:D2}", timeSpan.Hours, timeSpan.Minutes, timeSpan.Seconds);
	}

	// Token: 0x060078A5 RID: 30885 RVA: 0x00462310 File Offset: 0x00460510
	public static string DailyQuestFormat(this TimeSpan timeSpan)
	{
		string str = string.Empty;
		if (timeSpan.Days > 0)
		{
			str += string.Format("{0} {1} ", timeSpan.Days, "TimeDaysShort".Localized(null));
		}
		return str + string.Format("{0:00}:{1:00}:{2:00}", timeSpan.Hours, timeSpan.Minutes, timeSpan.Seconds);
	}

	// Token: 0x060078A6 RID: 30886 RVA: 0x0046238C File Offset: 0x0046058C
	public static string DailyStatFormat(this TimeSpan timeSpan)
	{
		string str = string.Empty;
		int num = (int)Math.Floor(timeSpan.TotalHours);
		if (num > 0)
		{
			str += string.Format("{0:00} {1} ", num, "HOURS".Localized(null));
		}
		return str + string.Format("{0} {1}", timeSpan.Minutes, "MIN".Localized(null));
	}

	// Token: 0x04006609 RID: 26121
	[NonSerialized]
	public const string String_0 = "HOURS";

	// Token: 0x0400660A RID: 26122
	[NonSerialized]
	public const string String_1 = "MIN";

	// Token: 0x0400660B RID: 26123
	[NonSerialized]
	public const string String_2 = " d. ";

	// Token: 0x0400660C RID: 26124
	[NonSerialized]
	public const string String_3 = ":";

	// Token: 0x0400660D RID: 26125
	[NonSerialized]
	public static List<string> List_0 = new List<string>(3);
}
