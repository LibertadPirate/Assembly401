using System;
using EFT;
using UnityEngine;

// Token: 0x02000156 RID: 342
public class GClass237 : GClass236
{
	// Token: 0x17000249 RID: 585
	// (get) Token: 0x060008BE RID: 2238 RVA: 0x0017B2D1 File Offset: 0x001794D1
	public override float CHANCE_TO_COVER_SPRINT_ON_MIN_DIST_OR_LOWER
	{
		get
		{
			return 0f;
		}
	}

	// Token: 0x1700024A RID: 586
	// (get) Token: 0x060008BF RID: 2239 RVA: 0x0017B2D8 File Offset: 0x001794D8
	public override float CHANCE_TO_COVER_SPRINT_ON_MAX_DIST_OR_HIGHER
	{
		get
		{
			return 0f;
		}
	}

	// Token: 0x1700024B RID: 587
	// (get) Token: 0x060008C0 RID: 2240 RVA: 0x0017B2DF File Offset: 0x001794DF
	public virtual float CHANCE_TO_SPRINT_ON_MIN_DIST_OR_LOWER
	{
		get
		{
			return 0f;
		}
	}

	// Token: 0x1700024C RID: 588
	// (get) Token: 0x060008C1 RID: 2241 RVA: 0x0017B2E6 File Offset: 0x001794E6
	public virtual float CHANCE_TO_SPRINT_ON_MAX_DIST_OR_HIGHER
	{
		get
		{
			return 0f;
		}
	}

	// Token: 0x060008C2 RID: 2242 RVA: 0x0017B2ED File Offset: 0x001794ED
	public GClass237(BotOwner bot) : base(bot, 80f, 60f)
	{
		this.Gclass178_0 = this.GetAiming(bot);
	}

	// Token: 0x060008C3 RID: 2243 RVA: 0x0017B318 File Offset: 0x00179518
	public override void UpdateNodeByBrain(GClass26 data)
	{
		base.UpdateNodeByBrain(data);
		this.method_18();
		this.AimingAndShoot(data);
	}

	// Token: 0x060008C4 RID: 2244 RVA: 0x0017B32E File Offset: 0x0017952E
	public override void LookSimple()
	{
		this.BotOwner_0.LookData.SetLookPointByHearing(null);
	}

	// Token: 0x060008C5 RID: 2245 RVA: 0x0017B341 File Offset: 0x00179541
	public virtual GClass178 GetAiming(BotOwner bot)
	{
		return new GClass183(bot);
	}

	// Token: 0x060008C6 RID: 2246 RVA: 0x002899B4 File Offset: 0x00287BB4
	public virtual void AimingAndShoot(GClass26 data)
	{
		EnemyInfo goalEnemy = this.BotOwner_0.Memory.GoalEnemy;
		if (goalEnemy != null)
		{
			if (goalEnemy.CanShoot && (goalEnemy.IsVisible || Time.time - goalEnemy.PersonalLastSeenTime < 5f))
			{
				this.Gclass178_0.UpdateNodeByBrain(data as GClass27);
				return;
			}
			if (Time.time - goalEnemy.PersonalLastSeenTime < 25f)
			{
				this.BotOwner_0.Steering.LookToDirection(goalEnemy.Direction);
				return;
			}
		}
	}

	// Token: 0x060008C7 RID: 2247 RVA: 0x0017B349 File Offset: 0x00179549
	public void method_18()
	{
		if (this.Float_14 < Time.time)
		{
			this.Float_14 = Time.time + this.BotOwner_0.Settings.FileSettings.Move.UPDATE_TIME_RECAL_WAY;
		}
	}

	// Token: 0x040007AD RID: 1965
	public float DangerTime = 1.5f;

	// Token: 0x040007AE RID: 1966
	[NonSerialized]
	public GClass178 Gclass178_0;

	// Token: 0x040007AF RID: 1967
	[NonSerialized]
	public float Float_14;
}
