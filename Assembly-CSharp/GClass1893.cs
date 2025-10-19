using System;

// Token: 0x02000FFF RID: 4095
public abstract class GClass1893
{
	// Token: 0x06007F1A RID: 32538 RVA: 0x00473390 File Offset: 0x00471590
	public static void Start(this GameTimerClass gameTimer, float pastTime, int sessionSeconds)
	{
		DateTime value = EFTDateTimeClass.UtcNow - TimeSpan.FromSeconds((double)pastTime);
		gameTimer.Start(new DateTime?(value), new TimeSpan?(TimeSpan.FromSeconds((double)sessionSeconds)));
	}

	// Token: 0x06007F1B RID: 32539 RVA: 0x004733C8 File Offset: 0x004715C8
	public static int SessionSeconds(this GameTimerClass timer)
	{
		TimeSpan? sessionTime = timer.SessionTime;
		if (sessionTime == null)
		{
			return 0;
		}
		return (int)sessionTime.Value.TotalSeconds;
	}

	// Token: 0x06007F1C RID: 32540 RVA: 0x004733F8 File Offset: 0x004715F8
	public static float PastTimeSeconds(this GameTimerClass timer)
	{
		return (float)timer.PastTime.TotalSeconds;
	}

	// Token: 0x06007F1D RID: 32541 RVA: 0x00473414 File Offset: 0x00471614
	public static float EscapeTimeSeconds(this GameTimerClass timer)
	{
		DateTime? escapeDateTime = timer.EscapeDateTime;
		return (float)((escapeDateTime != null) ? (escapeDateTime.Value - EFTDateTimeClass.UtcNow) : TimeSpan.MaxValue).TotalSeconds;
	}

	// Token: 0x06007F1E RID: 32542 RVA: 0x00473454 File Offset: 0x00471654
	public static TimeSpan EscapeTimeTimeSpan(this GameTimerClass timer)
	{
		DateTime? escapeDateTime = timer.EscapeDateTime;
		if (escapeDateTime == null)
		{
			return TimeSpan.MaxValue;
		}
		return escapeDateTime.Value - EFTDateTimeClass.UtcNow;
	}

	// Token: 0x06007F1F RID: 32543 RVA: 0x001CCB84 File Offset: 0x001CAD84
	public static void TryStop(this GameTimerClass timer)
	{
		if (timer.Status == GameTimerClass.EGameTimerStatus.Started)
		{
			timer.Stop();
		}
	}

	// Token: 0x06007F20 RID: 32544 RVA: 0x001CCB95 File Offset: 0x001CAD95
	public static bool Started(this GameTimerClass timer)
	{
		return timer.Status == GameTimerClass.EGameTimerStatus.Started;
	}
}
