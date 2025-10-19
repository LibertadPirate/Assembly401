using System;
using EFT;
using UnityEngine;

// Token: 0x0200028D RID: 653
public class BotHalloweenWithZombiesGameEvent : GClass429
{
	// Token: 0x17000415 RID: 1045
	// (get) Token: 0x06001187 RID: 4487 RVA: 0x00181565 File Offset: 0x0017F765
	public float HoldPeriod
	{
		get
		{
			this.TryRecalcPatrolParams();
			return this.HoldPeriod_1;
		}
	}

	// Token: 0x17000416 RID: 1046
	// (get) Token: 0x06001188 RID: 4488 RVA: 0x002AEB78 File Offset: 0x002ACD78
	public Vector3 FindPointCenterPosition
	{
		get
		{
			BotOwner botOwner = this.method_0();
			if (this.BotOwner_0 != botOwner)
			{
				return botOwner.GameEventsData.HalloweenGameEvent.FindPointCenterPosition;
			}
			this.TryRecalcPatrolParams();
			return this.FindPointCenterPosition_1;
		}
	}

	// Token: 0x1400002A RID: 42
	// (add) Token: 0x06001189 RID: 4489 RVA: 0x002AEBB8 File Offset: 0x002ACDB8
	// (remove) Token: 0x0600118A RID: 4490 RVA: 0x002AEBF0 File Offset: 0x002ACDF0
	public event Action<Vector3, float, GClass674> OnCallAction;

	// Token: 0x1400002B RID: 43
	// (add) Token: 0x0600118B RID: 4491 RVA: 0x002AEC28 File Offset: 0x002ACE28
	// (remove) Token: 0x0600118C RID: 4492 RVA: 0x002AEC60 File Offset: 0x002ACE60
	public event Action<IPlayer> OnReportSeenEnemy;

	// Token: 0x0600118D RID: 4493 RVA: 0x00181573 File Offset: 0x0017F773
	public BotHalloweenWithZombiesGameEvent(BotOwner owner) : base(owner)
	{
	}

	// Token: 0x0600118E RID: 4494 RVA: 0x002AEC98 File Offset: 0x002ACE98
	public BotOwner method_0()
	{
		if (this.CachedLeader != null && this.CachedLeader.GetPlayer.HealthController.IsAlive)
		{
			return this.CachedLeader;
		}
		BotOwner cachedLeader = this.BotOwner_0;
		for (int i = 0; i < this.BotOwner_0.BotsGroup.MembersCount; i++)
		{
			BotOwner botOwner = this.BotOwner_0.BotsGroup.Member(i);
			if (i % 5 == 0 && i < this.BotOwner_0.BotsGroup.MembersCount - 1)
			{
				cachedLeader = botOwner;
			}
			if (botOwner == this.BotOwner_0)
			{
				this.CachedLeader = cachedLeader;
				return this.CachedLeader;
			}
		}
		this.CachedLeader = this.BotOwner_0.BotsGroup.Member(0);
		return this.CachedLeader;
	}

	// Token: 0x0600118F RID: 4495 RVA: 0x0018157C File Offset: 0x0017F77C
	public void ReportSeenEnemy(IPlayer target)
	{
		Action<IPlayer> onReportSeenEnemy = this.OnReportSeenEnemy;
		if (onReportSeenEnemy == null)
		{
			return;
		}
		onReportSeenEnemy(target);
	}

	// Token: 0x06001190 RID: 4496 RVA: 0x0018158F File Offset: 0x0017F78F
	public void Call(Vector3 positionToCheck, float callRadiusSqr, GClass674 pursuit)
	{
		Action<Vector3, float, GClass674> onCallAction = this.OnCallAction;
		if (onCallAction == null)
		{
			return;
		}
		onCallAction(positionToCheck, callRadiusSqr, pursuit);
	}

	// Token: 0x06001191 RID: 4497 RVA: 0x002AED5C File Offset: 0x002ACF5C
	public void TryRecalcPatrolParams()
	{
		if (Time.time > this.NextChangePositionTime - 5f)
		{
			this.HoldPeriod_1 = GClass856.Random(180f, 600f);
			this.NextChangePositionTime = Time.time + this.HoldPeriod_1;
			this.FindPointCenterPosition_1 = this.BotOwner_0.Position + GClass856.RandomHorizontal(-100f, 100f);
		}
	}

	// Token: 0x04000DE8 RID: 3560
	[NonSerialized]
	public float HoldPeriod_1;

	// Token: 0x04000DE9 RID: 3561
	[NonSerialized]
	public float NextChangePositionTime;

	// Token: 0x04000DEA RID: 3562
	[NonSerialized]
	public Vector3 FindPointCenterPosition_1;

	// Token: 0x04000DEB RID: 3563
	[NonSerialized]
	public BotOwner CachedLeader;
}
