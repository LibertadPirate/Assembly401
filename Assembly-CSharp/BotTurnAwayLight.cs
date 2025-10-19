using System;
using System.Runtime.CompilerServices;
using EFT;
using JetBrains.Annotations;
using UnityEngine;

// Token: 0x020003C7 RID: 967
public class BotTurnAwayLight : GClass429
{
	// Token: 0x1700051F RID: 1311
	// (get) Token: 0x06001F24 RID: 7972 RVA: 0x0018B97F File Offset: 0x00189B7F
	public bool IsActive
	{
		get
		{
			if (Time.time - this.StartTime > 4f)
			{
				this.IsActive_1 = false;
			}
			return this.IsActive_1;
		}
	}

	// Token: 0x06001F25 RID: 7973 RVA: 0x0018B9A1 File Offset: 0x00189BA1
	public BotTurnAwayLight([NotNull] BotOwner owner) : base(owner)
	{
	}

	// Token: 0x06001F26 RID: 7974 RVA: 0x002F2B30 File Offset: 0x002F0D30
	public void Update()
	{
		if (this.IsActive_1)
		{
			Vector3? vector = this.PosToTurnAway();
			if (vector != null)
			{
				Vector3 dir = this.BotOwner_0.Position - vector.Value;
				this.BotOwner_0.Steering.LookToDirection(dir);
				if (Time.time - this.StartTime > 4f)
				{
					this.IsActive_1 = false;
					return;
				}
			}
			else
			{
				this.IsActive_1 = false;
			}
		}
	}

	// Token: 0x06001F27 RID: 7975 RVA: 0x002F2BA8 File Offset: 0x002F0DA8
	public void Activate(Func<Vector3?> posToTurnAway, float delay = 0f)
	{
		BotTurnAwayLight.Class244 @class = new BotTurnAwayLight.Class244();
		@class.botTurnAwayLight_0 = this;
		@class.posToTurnAway = posToTurnAway;
		Action action = new Action(@class.method_0);
		if (delay > 0f)
		{
			if (this.Timer != null && this.Timer.IsActive)
			{
				this.Timer.Stop(false);
			}
			this.Timer = StaticManager.Instance.TimerManager.MakeTimer(TimeSpan.FromSeconds((double)delay), false);
			this.Timer.OnTimer += action;
			return;
		}
		action();
	}

	// Token: 0x0400166C RID: 5740
	[NonSerialized]
	public const float MAX_TURN_AWAY_TIME = 4f;

	// Token: 0x0400166D RID: 5741
	[NonSerialized]
	public bool IsActive_1;

	// Token: 0x0400166E RID: 5742
	[NonSerialized]
	public float StartTime;

	// Token: 0x0400166F RID: 5743
	[NonSerialized]
	public Func<Vector3?> PosToTurnAway;

	// Token: 0x04001670 RID: 5744
	[NonSerialized]
	public GClass641.IBotTimer Timer;

	// Token: 0x020022B6 RID: 8886
	[CompilerGenerated]
	public class Class244
	{
		// Token: 0x06010EE8 RID: 69352 RVA: 0x00646180 File Offset: 0x00644380
		public void method_0()
		{
			if (this.botTurnAwayLight_0.Timer != null && this.botTurnAwayLight_0.Timer.IsActive)
			{
				this.botTurnAwayLight_0.Timer.Stop(false);
				this.botTurnAwayLight_0.Timer = null;
			}
			this.botTurnAwayLight_0.PosToTurnAway = this.posToTurnAway;
			this.botTurnAwayLight_0.IsActive_1 = true;
			this.botTurnAwayLight_0.StartTime = Time.time;
		}

		// Token: 0x0400D172 RID: 53618
		public BotTurnAwayLight botTurnAwayLight_0;

		// Token: 0x0400D173 RID: 53619
		public Func<Vector3?> posToTurnAway;
	}
}
