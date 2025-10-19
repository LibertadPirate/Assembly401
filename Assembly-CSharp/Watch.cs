using System;
using Comfort.Common;
using EFT;
using UnityEngine;

// Token: 0x02000658 RID: 1624
public class Watch : MonoBehaviour
{
	// Token: 0x17000915 RID: 2325
	// (get) Token: 0x060036C3 RID: 14019 RVA: 0x00346B50 File Offset: 0x00344D50
	public DateTime DateTime_0
	{
		get
		{
			TimeSpan t = TimeSpan.FromTicks((long)((float)(EFTDateTimeClass.Now - this.dateTime_0).Ticks * this.float_0));
			return this.dateTime_0 + t + this.timeSpan_0;
		}
	}

	// Token: 0x060036C4 RID: 14020 RVA: 0x00346B9C File Offset: 0x00344D9C
	public void Init(TimeSpan timeDifference)
	{
		this.timeSpan_0 = timeDifference;
		if (Singleton<GameWorld>.Instantiated && Singleton<GameWorld>.Instance.GameDateTime != null)
		{
			GameDateTime gameDateTime = Singleton<GameWorld>.Instance.GameDateTime;
			this.float_0 = gameDateTime.TimeFactor;
			this.dateTime_0 = EFTDateTimeClass.Now;
			this.timeSpan_0 = gameDateTime.Calculate().TimeOfDay - this.dateTime_0.TimeOfDay;
			return;
		}
	}

	// Token: 0x060036C5 RID: 14021 RVA: 0x00346C0C File Offset: 0x00344E0C
	public void Update()
	{
		TimeSpan timeOfDay = this.DateTime_0.TimeOfDay;
		double num = timeOfDay.TotalSeconds % 60.0;
		float time = (float)(num - (double)((int)num));
		this._hourHand.localRotation = Quaternion.Euler(0f, 0f, (float)timeOfDay.TotalHours * 30f);
		this._minuteHand.localRotation = Quaternion.Euler(0f, 0f, (float)timeOfDay.TotalMinutes % 60f * 6f);
		this._secondHand.localRotation = Quaternion.Euler(0f, 0f, ((float)((int)num) + this._curve.Evaluate(time)) * 6f);
	}

	// Token: 0x04002B55 RID: 11093
	[SerializeField]
	private Transform _hourHand;

	// Token: 0x04002B56 RID: 11094
	[SerializeField]
	private Transform _minuteHand;

	// Token: 0x04002B57 RID: 11095
	[SerializeField]
	private Transform _secondHand;

	// Token: 0x04002B58 RID: 11096
	[SerializeField]
	private AnimationCurve _curve;

	// Token: 0x04002B59 RID: 11097
	private float float_0 = 1f;

	// Token: 0x04002B5A RID: 11098
	private DateTime dateTime_0;

	// Token: 0x04002B5B RID: 11099
	private TimeSpan timeSpan_0;
}
