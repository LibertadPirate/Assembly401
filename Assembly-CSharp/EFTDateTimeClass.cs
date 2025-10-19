using System;
using System.Diagnostics;

// Token: 0x02000F22 RID: 3874
public abstract class EFTDateTimeClass
{
	// Token: 0x1700110E RID: 4366
	// (get) Token: 0x06007871 RID: 30833 RVA: 0x001C8C6C File Offset: 0x001C6E6C
	public static DateTime UtcNow
	{
		get
		{
			return EFTDateTimeClass.DateTime_1.AddMilliseconds((double)EFTDateTimeClass.Stopwatch_0.ElapsedMilliseconds);
		}
	}

	// Token: 0x1700110F RID: 4367
	// (get) Token: 0x06007872 RID: 30834 RVA: 0x001C8C83 File Offset: 0x001C6E83
	public static DateTime Now
	{
		get
		{
			return EFTDateTimeClass.DateTime_0.AddMilliseconds((double)EFTDateTimeClass.Stopwatch_0.ElapsedMilliseconds);
		}
	}

	// Token: 0x17001110 RID: 4368
	// (get) Token: 0x06007873 RID: 30835 RVA: 0x001C8C9A File Offset: 0x001C6E9A
	public static double UtcNowUnix
	{
		get
		{
			return EFTDateTimeClass.UtcNow.ToUnixTime();
		}
	}

	// Token: 0x17001111 RID: 4369
	// (get) Token: 0x06007874 RID: 30836 RVA: 0x001C8CA6 File Offset: 0x001C6EA6
	public static int UtcNowUnixInt
	{
		get
		{
			return (int)EFTDateTimeClass.UtcNow.ToUnixTime();
		}
	}

	// Token: 0x17001112 RID: 4370
	// (get) Token: 0x06007875 RID: 30837 RVA: 0x001C8CB3 File Offset: 0x001C6EB3
	public static double NowUnix
	{
		get
		{
			return EFTDateTimeClass.Now.ToUnixTime();
		}
	}

	// Token: 0x17001113 RID: 4371
	// (get) Token: 0x06007876 RID: 30838 RVA: 0x00461978 File Offset: 0x0045FB78
	public static DateTime MoscowNow
	{
		get
		{
			return EFTDateTimeClass.UtcNow.AddHours(3.0);
		}
	}

	// Token: 0x06007877 RID: 30839 RVA: 0x0046199C File Offset: 0x0045FB9C
	public static DateTime LocalDateTimeFromUnixTime(double milliseconds)
	{
		return EFTDateTimeClass.UniversalDateTimeFromUnixTime(milliseconds).ToLocalTime();
	}

	// Token: 0x06007878 RID: 30840 RVA: 0x004619B8 File Offset: 0x0045FBB8
	public static DateTime UniversalDateTimeFromUnixTime(double seconds)
	{
		return EFTDateTimeClass.UnixEpoch.AddMilliseconds(seconds * 1000.0);
	}

	// Token: 0x06007879 RID: 30841 RVA: 0x004619E0 File Offset: 0x0045FBE0
	public static double ToUnixTime(this DateTime dateTime)
	{
		return (dateTime - EFTDateTimeClass.UnixEpoch).TotalSeconds;
	}

	// Token: 0x0600787A RID: 30842 RVA: 0x001C8CBF File Offset: 0x001C6EBF
	public static void SetServerTime(double milliseconds)
	{
		EFTDateTimeClass.Stopwatch_0 = Stopwatch.StartNew();
		EFTDateTimeClass.DateTime_1 = EFTDateTimeClass.UniversalDateTimeFromUnixTime(milliseconds);
		EFTDateTimeClass.DateTime_0 = EFTDateTimeClass.DateTime_1.ToLocalTime();
	}

	// Token: 0x0600787B RID: 30843 RVA: 0x00461A00 File Offset: 0x0045FC00
	public static DateTime FromHour(int hour)
	{
		DateTime now = DateTime.Now;
		return new DateTime(now.Year, now.Month, now.Day, hour, 0, 0, DateTimeKind.Utc);
	}

	// Token: 0x0600787C RID: 30844 RVA: 0x00461A34 File Offset: 0x0045FC34
	public static DateTime StartOfDay()
	{
		DateTime now = DateTime.Now;
		return new DateTime(now.Year, now.Month, now.Day, 0, 0, 0, 0);
	}

	// Token: 0x040065FF RID: 26111
	public const int SECONDS_IN_MINUTE = 60;

	// Token: 0x04006600 RID: 26112
	public const int SECONDS_IN_HOUR = 3600;

	// Token: 0x04006601 RID: 26113
	public const int SECONDS_IN_DAY = 86400;

	// Token: 0x04006602 RID: 26114
	public static readonly DateTime UnixEpoch = new DateTime(1970, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc);

	// Token: 0x04006603 RID: 26115
	[NonSerialized]
	public static DateTime DateTime_0 = DateTime.Now;

	// Token: 0x04006604 RID: 26116
	[NonSerialized]
	public static DateTime DateTime_1 = DateTime.UtcNow;

	// Token: 0x04006605 RID: 26117
	[NonSerialized]
	public static Stopwatch Stopwatch_0 = Stopwatch.StartNew();
}
