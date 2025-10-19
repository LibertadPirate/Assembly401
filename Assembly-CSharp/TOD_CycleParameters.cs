using System;
using UnityEngine;

// Token: 0x020000AF RID: 175
[Serializable]
public class TOD_CycleParameters
{
	// Token: 0x0600041A RID: 1050 RVA: 0x00178318 File Offset: 0x00176518
	public TOD_CycleParameters()
	{
		this.DateTime = DateTime.UtcNow;
	}

	// Token: 0x0600041B RID: 1051 RVA: 0x00178350 File Offset: 0x00176550
	public TOD_CycleParameters(TOD_CycleParameters from)
	{
		this.DateTime = from.DateTime;
	}

	// Token: 0x17000151 RID: 337
	// (get) Token: 0x0600041C RID: 1052 RVA: 0x00277754 File Offset: 0x00275954
	// (set) Token: 0x0600041D RID: 1053 RVA: 0x002777B4 File Offset: 0x002759B4
	public DateTime DateTime
	{
		get
		{
			DateTime dateTime = new DateTime(0L, DateTimeKind.Utc);
			return dateTime.AddYears(this.Year - 1).AddMonths(this.Month - 1).AddDays((double)(this.Day - 1)).AddHours((double)this.Hour);
		}
		set
		{
			this.Year = value.Year;
			this.Month = value.Month;
			this.Day = value.Day;
			this.Hour = (float)value.Hour + (float)value.Minute / 60f + (float)value.Second / 3600f + (float)value.Millisecond / 3600000f;
		}
	}

	// Token: 0x17000152 RID: 338
	// (get) Token: 0x0600041E RID: 1054 RVA: 0x00277824 File Offset: 0x00275A24
	// (set) Token: 0x0600041F RID: 1055 RVA: 0x00178389 File Offset: 0x00176589
	public long Ticks
	{
		get
		{
			return this.DateTime.Ticks;
		}
		set
		{
			this.DateTime = new DateTime(value, DateTimeKind.Utc);
		}
	}

	// Token: 0x04000392 RID: 914
	[Tooltip("Current hour of the day.")]
	[Range(0f, 24f)]
	public float Hour = 12f;

	// Token: 0x04000393 RID: 915
	[Tooltip("Current day of the month.")]
	[Range(0f, 31f)]
	public int Day = 15;

	// Token: 0x04000394 RID: 916
	[Tooltip("Current month of the year.")]
	[Range(0f, 11f)]
	public int Month = 6;

	// Token: 0x04000395 RID: 917
	[Tooltip("Current year.")]
	[GAttribute2(1f, 9999f)]
	public int Year = 2000;
}
