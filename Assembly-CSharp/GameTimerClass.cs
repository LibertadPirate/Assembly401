using System;
using System.Runtime.CompilerServices;
using System.Threading;
using UnityEngine;

// Token: 0x02000FFE RID: 4094
public class GameTimerClass
{
	// Token: 0x06007F07 RID: 32519 RVA: 0x001CCB27 File Offset: 0x001CAD27
	public GameTimerClass(TimeSpan? sessionTime)
	{
		this.SessionTime = sessionTime;
		this.Status = GameTimerClass.EGameTimerStatus.Unknown;
	}

	// Token: 0x170012E2 RID: 4834
	// (get) Token: 0x06007F08 RID: 32520 RVA: 0x001CCB3D File Offset: 0x001CAD3D
	// (set) Token: 0x06007F09 RID: 32521 RVA: 0x001CCB45 File Offset: 0x001CAD45
	public GameTimerClass.EGameTimerStatus Status { get; set; }

	// Token: 0x170012E3 RID: 4835
	// (get) Token: 0x06007F0A RID: 32522 RVA: 0x001CCB4E File Offset: 0x001CAD4E
	// (set) Token: 0x06007F0B RID: 32523 RVA: 0x001CCB56 File Offset: 0x001CAD56
	public TimeSpan? SessionTime { get; set; }

	// Token: 0x170012E4 RID: 4836
	// (get) Token: 0x06007F0C RID: 32524 RVA: 0x001CCB5F File Offset: 0x001CAD5F
	public DateTime? StartDateTime
	{
		get
		{
			return this.Nullable_0;
		}
	}

	// Token: 0x170012E5 RID: 4837
	// (get) Token: 0x06007F0D RID: 32525 RVA: 0x001CCB67 File Offset: 0x001CAD67
	public DateTime? EscapeDateTime
	{
		get
		{
			return this.Nullable_1;
		}
	}

	// Token: 0x170012E6 RID: 4838
	// (get) Token: 0x06007F0E RID: 32526 RVA: 0x001CCB6F File Offset: 0x001CAD6F
	public TimeSpan PastTime
	{
		get
		{
			return this.method_0();
		}
	}

	// Token: 0x170012E7 RID: 4839
	// (get) Token: 0x06007F0F RID: 32527 RVA: 0x001CCB77 File Offset: 0x001CAD77
	public DateTime StopDateTime
	{
		get
		{
			return this.Nullable_2.GetValueOrDefault();
		}
	}

	// Token: 0x140001AF RID: 431
	// (add) Token: 0x06007F10 RID: 32528 RVA: 0x00472EF8 File Offset: 0x004710F8
	// (remove) Token: 0x06007F11 RID: 32529 RVA: 0x00472F30 File Offset: 0x00471130
	public event Action StartedEvent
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

	// Token: 0x140001B0 RID: 432
	// (add) Token: 0x06007F12 RID: 32530 RVA: 0x00472F68 File Offset: 0x00471168
	// (remove) Token: 0x06007F13 RID: 32531 RVA: 0x00472FA0 File Offset: 0x004711A0
	public event Action StoppedEvent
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

	// Token: 0x140001B1 RID: 433
	// (add) Token: 0x06007F14 RID: 32532 RVA: 0x00472FD8 File Offset: 0x004711D8
	// (remove) Token: 0x06007F15 RID: 32533 RVA: 0x00473010 File Offset: 0x00471210
	public event Action SessionTimeChanged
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

	// Token: 0x06007F16 RID: 32534 RVA: 0x00473048 File Offset: 0x00471248
	public void Start(DateTime? startTime = null, TimeSpan? sessionTime = null)
	{
		if (this.Nullable_0 != null || this.Nullable_2 != null)
		{
			throw new InvalidOperationException("Start");
		}
		DateTime utcNow = EFTDateTimeClass.UtcNow;
		if (startTime == null)
		{
			this.Nullable_0 = new DateTime?(utcNow);
		}
		else
		{
			if (startTime > utcNow)
			{
				Debug.LogError(string.Format("Invalid startTime:{0} utcNow:{1}", startTime, utcNow));
				startTime = new DateTime?(utcNow);
			}
			this.Nullable_0 = startTime;
		}
		if (sessionTime != null)
		{
			this.ChangeSessionTime(sessionTime.Value);
		}
		else
		{
			this.Nullable_1 = this.Nullable_0 + this.SessionTime;
		}
		Debug.Log(string.Format("GameTimer utcNow:{0} start:{1} escape:{2} PastTime:{3} stop:{4} (startTime:{5}, sessionTime:{6})", new object[]
		{
			utcNow,
			this.StartDateTime,
			this.EscapeDateTime,
			this.PastTime,
			this.StopDateTime,
			startTime,
			sessionTime
		}));
		this.Status = GameTimerClass.EGameTimerStatus.Started;
		Action action = this.action_0;
		if (action == null)
		{
			return;
		}
		action();
	}

	// Token: 0x06007F17 RID: 32535 RVA: 0x004731C8 File Offset: 0x004713C8
	public void Stop()
	{
		if (this.Nullable_2 != null)
		{
			throw new InvalidOperationException("Stop");
		}
		this.Nullable_2 = new DateTime?(EFTDateTimeClass.UtcNow);
		this.Status = GameTimerClass.EGameTimerStatus.Stopped;
		Action action = this.action_1;
		if (action == null)
		{
			return;
		}
		action();
	}

	// Token: 0x06007F18 RID: 32536 RVA: 0x00473214 File Offset: 0x00471414
	public void ChangeSessionTime(TimeSpan sessionTime)
	{
		if (this.Nullable_2 != null)
		{
			throw new InvalidOperationException("ChangeSessionTime");
		}
		Debug.Log(string.Format("Session time update to:{0} from:{1}", sessionTime, this.SessionTime));
		this.SessionTime = new TimeSpan?(sessionTime);
		if (this.Nullable_0 != null)
		{
			DateTime? dateTime = this.Nullable_0.Value + this.SessionTime;
			Debug.Log(string.Format("Escape dateTime update to:{0} from:{1}", dateTime, this.Nullable_1));
			this.Nullable_1 = dateTime;
		}
		Action action = this.action_2;
		if (action == null)
		{
			return;
		}
		action();
	}

	// Token: 0x06007F19 RID: 32537 RVA: 0x004732E4 File Offset: 0x004714E4
	public TimeSpan method_0()
	{
		if (this.Nullable_0 == null)
		{
			return TimeSpan.Zero;
		}
		TimeSpan timeSpan = (this.Nullable_2 != null) ? (this.Nullable_2.Value - this.Nullable_0.Value) : (EFTDateTimeClass.UtcNow - this.Nullable_0.Value);
		if (timeSpan < TimeSpan.Zero)
		{
			return TimeSpan.Zero;
		}
		if (this.SessionTime != null && timeSpan > this.SessionTime.Value)
		{
			timeSpan = this.SessionTime.Value;
		}
		return timeSpan;
	}

	// Token: 0x04006B6F RID: 27503
	[NonSerialized]
	public DateTime? Nullable_0;

	// Token: 0x04006B70 RID: 27504
	[NonSerialized]
	public DateTime? Nullable_1;

	// Token: 0x04006B71 RID: 27505
	[NonSerialized]
	public DateTime? Nullable_2;

	// Token: 0x04006B72 RID: 27506
	[CompilerGenerated]
	[NonSerialized]
	public GameTimerClass.EGameTimerStatus EgameTimerStatus_0;

	// Token: 0x04006B73 RID: 27507
	[CompilerGenerated]
	[NonSerialized]
	public TimeSpan? Nullable_3;

	// Token: 0x04006B74 RID: 27508
	[CompilerGenerated]
	private Action action_0;

	// Token: 0x04006B75 RID: 27509
	[CompilerGenerated]
	private Action action_1;

	// Token: 0x04006B76 RID: 27510
	[CompilerGenerated]
	private Action action_2;

	// Token: 0x02002955 RID: 10581
	public enum EGameTimerStatus
	{
		// Token: 0x0400ECD5 RID: 60629
		Unknown,
		// Token: 0x0400ECD6 RID: 60630
		Started,
		// Token: 0x0400ECD7 RID: 60631
		Stopped
	}
}
