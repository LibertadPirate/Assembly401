using System;
using System.Runtime.CompilerServices;
using System.Threading;
using Comfort.Common;
using EFT;
using UnityEngine;

// Token: 0x020000BF RID: 191
public class TOD_Time : MonoBehaviour
{
	// Token: 0x14000001 RID: 1
	// (add) Token: 0x06000503 RID: 1283 RVA: 0x0027B9E8 File Offset: 0x00279BE8
	// (remove) Token: 0x06000504 RID: 1284 RVA: 0x0027BA20 File Offset: 0x00279C20
	public event Action OnGameTimeUpdated
	{
		[CompilerGenerated]
		add
		{
			Action action = this.action_0;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange<Action>(ref this.action_0, value2, action2);
			}
			while (action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action action = this.action_0;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange<Action>(ref this.action_0, value2, action2);
			}
			while (action != action2);
		}
	}

	// Token: 0x14000002 RID: 2
	// (add) Token: 0x06000505 RID: 1285 RVA: 0x0027BA58 File Offset: 0x00279C58
	// (remove) Token: 0x06000506 RID: 1286 RVA: 0x0027BA90 File Offset: 0x00279C90
	public event Action OnMinute
	{
		[CompilerGenerated]
		add
		{
			Action action = this.action_1;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange<Action>(ref this.action_1, value2, action2);
			}
			while (action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action action = this.action_1;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange<Action>(ref this.action_1, value2, action2);
			}
			while (action != action2);
		}
	}

	// Token: 0x14000003 RID: 3
	// (add) Token: 0x06000507 RID: 1287 RVA: 0x0027BAC8 File Offset: 0x00279CC8
	// (remove) Token: 0x06000508 RID: 1288 RVA: 0x0027BB00 File Offset: 0x00279D00
	public event Action OnHour
	{
		[CompilerGenerated]
		add
		{
			Action action = this.action_2;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange<Action>(ref this.action_2, value2, action2);
			}
			while (action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action action = this.action_2;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange<Action>(ref this.action_2, value2, action2);
			}
			while (action != action2);
		}
	}

	// Token: 0x14000004 RID: 4
	// (add) Token: 0x06000509 RID: 1289 RVA: 0x0027BB38 File Offset: 0x00279D38
	// (remove) Token: 0x0600050A RID: 1290 RVA: 0x0027BB70 File Offset: 0x00279D70
	public event Action OnDay
	{
		[CompilerGenerated]
		add
		{
			Action action = this.action_3;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange<Action>(ref this.action_3, value2, action2);
			}
			while (action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action action = this.action_3;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange<Action>(ref this.action_3, value2, action2);
			}
			while (action != action2);
		}
	}

	// Token: 0x14000005 RID: 5
	// (add) Token: 0x0600050B RID: 1291 RVA: 0x0027BBA8 File Offset: 0x00279DA8
	// (remove) Token: 0x0600050C RID: 1292 RVA: 0x0027BBE0 File Offset: 0x00279DE0
	public event Action OnMonth
	{
		[CompilerGenerated]
		add
		{
			Action action = this.action_4;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange<Action>(ref this.action_4, value2, action2);
			}
			while (action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action action = this.action_4;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange<Action>(ref this.action_4, value2, action2);
			}
			while (action != action2);
		}
	}

	// Token: 0x14000006 RID: 6
	// (add) Token: 0x0600050D RID: 1293 RVA: 0x0027BC18 File Offset: 0x00279E18
	// (remove) Token: 0x0600050E RID: 1294 RVA: 0x0027BC50 File Offset: 0x00279E50
	public event Action OnYear
	{
		[CompilerGenerated]
		add
		{
			Action action = this.action_5;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange<Action>(ref this.action_5, value2, action2);
			}
			while (action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action action = this.action_5;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange<Action>(ref this.action_5, value2, action2);
			}
			while (action != action2);
		}
	}

	// Token: 0x0600050F RID: 1295 RVA: 0x0027BC88 File Offset: 0x00279E88
	public void RefreshTimeCurve()
	{
		this.TimeCurve.preWrapMode = WrapMode.Once;
		this.TimeCurve.postWrapMode = WrapMode.Once;
		this.method_1(this.TimeCurve, out this.animationCurve_0, out this.animationCurve_1);
		this.animationCurve_0.preWrapMode = WrapMode.Loop;
		this.animationCurve_0.postWrapMode = WrapMode.Loop;
		this.animationCurve_1.preWrapMode = WrapMode.Loop;
		this.animationCurve_1.postWrapMode = WrapMode.Loop;
	}

	// Token: 0x06000510 RID: 1296 RVA: 0x0027BCF8 File Offset: 0x00279EF8
	public float ApplyTimeCurve(float deltaTime)
	{
		float num = this.animationCurve_1.Evaluate(GClass4.Instance.Cycle.Hour) + deltaTime;
		deltaTime = this.animationCurve_0.Evaluate(num) - GClass4.Instance.Cycle.Hour;
		if (num >= 24f)
		{
			deltaTime += (float)((int)num / 24 * 24);
		}
		else if (num < 0f)
		{
			deltaTime += (float)(((int)num / 24 - 1) * 24);
		}
		return deltaTime;
	}

	// Token: 0x06000511 RID: 1297 RVA: 0x0027BD78 File Offset: 0x00279F78
	public void AddHours(float hours, bool adjust = true)
	{
		if (this.GameDateTime == null && this.UseTimeCurve && adjust)
		{
			hours = this.ApplyTimeCurve(hours);
		}
		DateTime dateTime = GClass4.Instance.Cycle.DateTime;
		DateTime dateTime2 = (this.GameDateTime != null) ? this.GameDateTime.CalculateTaxonomyDate(this.dateTime_0) : dateTime.AddHours((double)hours);
		if (dateTime2.Year > dateTime.Year)
		{
			if (this.action_5 != null)
			{
				this.action_5();
			}
			if (this.action_4 != null)
			{
				this.action_4();
			}
			if (this.action_3 != null)
			{
				this.action_3();
			}
			if (this.action_2 != null)
			{
				this.action_2();
			}
			if (this.action_1 != null)
			{
				this.action_1();
			}
		}
		else if (dateTime2.Month > dateTime.Month)
		{
			if (this.action_4 != null)
			{
				this.action_4();
			}
			if (this.action_3 != null)
			{
				this.action_3();
			}
			if (this.action_2 != null)
			{
				this.action_2();
			}
			if (this.action_1 != null)
			{
				this.action_1();
			}
		}
		else if (dateTime2.Day > dateTime.Day)
		{
			if (this.action_3 != null)
			{
				this.action_3();
			}
			if (this.action_2 != null)
			{
				this.action_2();
			}
			if (this.action_1 != null)
			{
				this.action_1();
			}
		}
		else if (dateTime2.Hour > dateTime.Hour)
		{
			if (this.action_2 != null)
			{
				this.action_2();
			}
			if (this.action_1 != null)
			{
				this.action_1();
			}
		}
		else if (dateTime2.Minute > dateTime.Minute && this.action_1 != null)
		{
			this.action_1();
		}
		if (this.GameDateTime != null && !this.bool_0)
		{
			Action action = this.action_0;
			if (action != null)
			{
				action();
			}
			this.bool_0 = true;
		}
		GClass4.Instance.Cycle.DateTime = dateTime2;
	}

	// Token: 0x06000512 RID: 1298 RVA: 0x00178C5C File Offset: 0x00176E5C
	public void AddSeconds(float seconds)
	{
		this.AddHours(seconds / 3600f, true);
	}

	// Token: 0x06000513 RID: 1299 RVA: 0x0027BF94 File Offset: 0x0027A194
	public void method_0(Keyframe[] keys)
	{
		for (int i = 0; i < keys.Length; i++)
		{
			Keyframe keyframe = keys[i];
			if (i > 0)
			{
				Keyframe keyframe2 = keys[i - 1];
				keyframe.inTangent = (keyframe.value - keyframe2.value) / (keyframe.time - keyframe2.time);
			}
			if (i < keys.Length - 1)
			{
				Keyframe keyframe3 = keys[i + 1];
				keyframe.outTangent = (keyframe3.value - keyframe.value) / (keyframe3.time - keyframe.time);
			}
			keys[i] = keyframe;
		}
	}

	// Token: 0x06000514 RID: 1300 RVA: 0x0027C034 File Offset: 0x0027A234
	public void method_1(AnimationCurve source, out AnimationCurve approxCurve, out AnimationCurve approxInverse)
	{
		Keyframe[] array = new Keyframe[25];
		Keyframe[] array2 = new Keyframe[25];
		float num = -0.01f;
		for (int i = 0; i < 25; i++)
		{
			num = Mathf.Max(num + 0.01f, source.Evaluate((float)i));
			array[i] = new Keyframe((float)i, num);
			array2[i] = new Keyframe(num, (float)i);
		}
		this.method_0(array);
		this.method_0(array2);
		approxCurve = new AnimationCurve(array);
		approxInverse = new AnimationCurve(array2);
	}

	// Token: 0x06000515 RID: 1301 RVA: 0x0027C0B8 File Offset: 0x0027A2B8
	public DateTime method_2()
	{
		DateTime result;
		try
		{
			result = DateTime.Parse(Singleton<BackendConfigSettingsClass>.Instance.TODSkyDate);
			result = DateTime.Parse(result.ToString("d"));
		}
		catch (Exception)
		{
			result = EFTDateTimeClass.Now;
		}
		return result;
	}

	// Token: 0x06000516 RID: 1302 RVA: 0x0027C104 File Offset: 0x0027A304
	public void Start()
	{
		this.dateTime_0 = this.method_2();
		DateTime now = EFTDateTimeClass.Now;
		if (this.UseDeviceDate)
		{
			GClass4.Instance.Cycle.Year = now.Year;
			GClass4.Instance.Cycle.Month = now.Month;
			GClass4.Instance.Cycle.Day = now.Day;
		}
		if (this.UseDeviceTime)
		{
			GClass4.Instance.Cycle.Hour = (float)now.TimeOfDay.TotalHours;
		}
		this.RefreshTimeCurve();
	}

	// Token: 0x06000517 RID: 1303 RVA: 0x0027C19C File Offset: 0x0027A39C
	public void FixedUpdate()
	{
		float num = 1440f / this.DayLengthInMinutes;
		if (this.LockCurrentTime)
		{
			return;
		}
		this.AddSeconds(Time.deltaTime * num);
	}

	// Token: 0x04000471 RID: 1137
	public bool LockCurrentTime;

	// Token: 0x04000472 RID: 1138
	public GameDateTime GameDateTime;

	// Token: 0x04000473 RID: 1139
	[Tooltip("Length of one day in minutes.")]
	[GAttribute0(1f)]
	public float DayLengthInMinutes = 30f;

	// Token: 0x04000474 RID: 1140
	[Tooltip("Set the date to the current device date on start.")]
	public bool UseDeviceDate;

	// Token: 0x04000475 RID: 1141
	[Tooltip("Set the time to the current device time on start.")]
	public bool UseDeviceTime;

	// Token: 0x04000476 RID: 1142
	[Tooltip("Apply the time curve when progressing time.")]
	public bool UseTimeCurve;

	// Token: 0x04000477 RID: 1143
	[Tooltip("Time progression curve.")]
	public AnimationCurve TimeCurve = AnimationCurve.Linear(0f, 0f, 24f, 24f);

	// Token: 0x04000478 RID: 1144
	[CompilerGenerated]
	private Action action_0;

	// Token: 0x04000479 RID: 1145
	[CompilerGenerated]
	private Action action_1;

	// Token: 0x0400047A RID: 1146
	[CompilerGenerated]
	private Action action_2;

	// Token: 0x0400047B RID: 1147
	[CompilerGenerated]
	private Action action_3;

	// Token: 0x0400047C RID: 1148
	[CompilerGenerated]
	private Action action_4;

	// Token: 0x0400047D RID: 1149
	[CompilerGenerated]
	private Action action_5;

	// Token: 0x0400047E RID: 1150
	private bool bool_0;

	// Token: 0x0400047F RID: 1151
	private AnimationCurve animationCurve_0;

	// Token: 0x04000480 RID: 1152
	private AnimationCurve animationCurve_1;

	// Token: 0x04000481 RID: 1153
	private DateTime dateTime_0;

	// Token: 0x04000482 RID: 1154
	private const string string_0 = "d";
}
