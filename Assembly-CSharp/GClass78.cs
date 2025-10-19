using System;
using Comfort.Common;
using EFT;
using UnityEngine;

// Token: 0x02000302 RID: 770
public class GClass78 : GClass76
{
	// Token: 0x0600173B RID: 5947 RVA: 0x002C7DF8 File Offset: 0x002C5FF8
	public GClass78(BotOwner bot, int priority) : base(bot, priority)
	{
		this.BotOwner_0.BotsGroup.OnMemberRemove += this.method_20;
		this.BotOwner_0.Memory.OnGoalEnemyChanged += this.method_18;
		this.EnemyInfo_0 = this.BotOwner_0.Memory.GoalEnemy;
		this.Gclass483_1 = this.BotOwner_0.FindPlaceToShoot.Register(this.Int_2, this.Int_1, 0.5f);
		this.Gclass483_2 = this.BotOwner_0.FindPlaceToShoot.Register((int)((float)this.Int_2 * 0.7f), (int)((float)this.Int_1 * 0.5f), 0.65f);
		this.Gclass483_0 = this.Gclass483_1;
	}

	// Token: 0x0600173C RID: 5948 RVA: 0x001857B1 File Offset: 0x001839B1
	public override AICoreActionResultStruct<BotLogicDecision, GClass26> GetDecision()
	{
		return base.method_13(true, this.Gclass483_0, this.ShootPointClass);
	}

	// Token: 0x0600173D RID: 5949 RVA: 0x002C7EC8 File Offset: 0x002C60C8
	public void Init(Vector3 pointToControl)
	{
		this.Bool_4 = true;
		if (!this.Bool_5)
		{
			this.Bool_5 = true;
			this.BotOwner_0.Memory.OnBulletNear += this.method_21;
		}
		this.ShootPointClass = new ShootPointClass(pointToControl, 1f);
		if (!this.Gclass483_1.IsShootToThis(this.ShootPointClass))
		{
			this.Gclass483_1.Drop();
		}
		if (!this.Gclass483_2.IsShootToThis(this.ShootPointClass))
		{
			this.Gclass483_2.Drop();
		}
		this.Float_9 = Time.time;
		this.ShootPointClass = new ShootPointClass(pointToControl, 1f);
	}

	// Token: 0x0600173E RID: 5950 RVA: 0x001857C6 File Offset: 0x001839C6
	public override bool ShallUseNow()
	{
		return this.BotOwner_0.Memory.HaveEnemy && this.Bool_4;
	}

	// Token: 0x0600173F RID: 5951 RVA: 0x001857E2 File Offset: 0x001839E2
	public override string Name()
	{
		return "BirdHold";
	}

	// Token: 0x06001740 RID: 5952 RVA: 0x001857E9 File Offset: 0x001839E9
	public override AICoreActionEndStruct EndGoToPoint()
	{
		if (this.BotOwner_0.GoToSomePointData.IsCome())
		{
			return new AICoreActionEndStruct("Come", true);
		}
		return this.AICoreActionEndStruct_1;
	}

	// Token: 0x06001741 RID: 5953 RVA: 0x0018580F File Offset: 0x00183A0F
	public override AICoreActionEndStruct EndShootFromCover()
	{
		return new AICoreActionEndStruct("now1", true);
	}

	// Token: 0x06001742 RID: 5954 RVA: 0x0018581C File Offset: 0x00183A1C
	public override AICoreActionEndStruct EndShootFromPlace()
	{
		return new AICoreActionEndStruct("now", true);
	}

	// Token: 0x06001743 RID: 5955 RVA: 0x002C7F70 File Offset: 0x002C6170
	public float method_17()
	{
		if (this.ShootPointClass != null)
		{
			return (this.ShootPointClass.Point - this.ShootPointClass.Point).sqrMagnitude;
		}
		return 0f;
	}

	// Token: 0x06001744 RID: 5956 RVA: 0x002C7FB0 File Offset: 0x002C61B0
	public override AICoreActionEndStruct EndHoldPosition()
	{
		EnemyInfo goalEnemy = this.BotOwner_0.Memory.GoalEnemy;
		float num = Time.time - goalEnemy.GroupInfo.EnemyLastSeenTimeReal;
		if (goalEnemy.Distance < 40f)
		{
			this.method_22();
			return new AICoreActionEndStruct("endDist", true);
		}
		if (num > 60f)
		{
			return this.AICoreActionEndStruct_1;
		}
		if (this.Gclass483_0.LastGoodPoint == null)
		{
			base.method_15(this.GetShootPoint());
			if (this.CustomNavigationPoint_0 != null && this.CustomNavigationPoint_0.CanIShootToEnemy)
			{
				if (this.method_17() > 9f)
				{
					this.CustomNavigationPoint_0 = null;
					return new AICoreActionEndStruct("tooFar", true);
				}
				if ((this.CustomNavigationPoint_0.Position - this.BotOwner_0.Position).sqrMagnitude > 2f)
				{
					return new AICoreActionEndStruct("wrongC", true);
				}
			}
			if (this.CustomNavigationPoint_0 == null || (this.CustomNavigationPoint_0 != null && !this.CustomNavigationPoint_0.CanIShootToEnemy))
			{
				Vector3 vector;
				if (this.Gclass483_1.ManualUpdateSearch(this.GetShootPoint(), (float)this.Int_1, out vector))
				{
					this.Gclass483_0 = this.Gclass483_1;
					return new AICoreActionEndStruct("havePointFr", true);
				}
				if (this.Gclass483_2.ManualUpdateSearch(this.GetShootPoint(), (float)this.Int_1 * 0.5f, out vector))
				{
					this.Gclass483_0 = this.Gclass483_2;
					return new AICoreActionEndStruct("havePointCl", true);
				}
			}
			return this.AICoreActionEndStruct_1;
		}
		if ((this.Gclass483_0.LastGoodPoint.Value - this.BotOwner_0.Position).sqrMagnitude < 4f)
		{
			return this.AICoreActionEndStruct_1;
		}
		return new AICoreActionEndStruct("notClose7", true);
	}

	// Token: 0x06001745 RID: 5957 RVA: 0x00185829 File Offset: 0x00183A29
	public override void ManualUpdate()
	{
		base.ManualUpdate();
	}

	// Token: 0x06001746 RID: 5958 RVA: 0x00185831 File Offset: 0x00183A31
	public override AICoreActionEndStruct EndRunToCover()
	{
		return base.EndRunToCover();
	}

	// Token: 0x06001747 RID: 5959 RVA: 0x00185839 File Offset: 0x00183A39
	public override ShootPointClass GetShootPoint()
	{
		return this.ShootPointClass;
	}

	// Token: 0x06001748 RID: 5960 RVA: 0x002C8170 File Offset: 0x002C6370
	public void method_18(BotOwner obj)
	{
		if (this.EnemyInfo_0 != null)
		{
			Singleton<GameWorld>.Instance.GetAlivePlayerByProfileID(this.EnemyInfo_0.Person.ProfileId).OnInventoryOpened -= this.method_19;
		}
		this.EnemyInfo_0 = this.BotOwner_0.Memory.GoalEnemy;
		if (this.EnemyInfo_0 != null)
		{
			Singleton<GameWorld>.Instance.GetAlivePlayerByProfileID(this.EnemyInfo_0.Person.ProfileId).OnInventoryOpened += this.method_19;
		}
	}

	// Token: 0x06001749 RID: 5961 RVA: 0x002C81FC File Offset: 0x002C63FC
	public void method_19(Player player, bool obj)
	{
		if (!this.Bool_4)
		{
			return;
		}
		if (obj && (this.ShootPointClass.Point - player.Position).magnitude < 2f)
		{
			this.method_22();
		}
	}

	// Token: 0x0600174A RID: 5962 RVA: 0x00185841 File Offset: 0x00183A41
	public void method_20(BotOwner obj)
	{
		if (this.BotOwner_0.BotsGroup.MembersCount == 1)
		{
			this.Init(obj.Position);
		}
	}

	// Token: 0x0600174B RID: 5963 RVA: 0x00185862 File Offset: 0x00183A62
	public void method_21(BotOwner bot, IPlayer source)
	{
		this.method_22();
	}

	// Token: 0x0600174C RID: 5964 RVA: 0x0018586A File Offset: 0x00183A6A
	public void method_22()
	{
		if (!this.Bool_4)
		{
			return;
		}
		this.Bool_4 = false;
	}

	// Token: 0x0600174D RID: 5965 RVA: 0x002C8240 File Offset: 0x002C6440
	public override void Dispose()
	{
		if (this.EnemyInfo_0 != null)
		{
			Singleton<GameWorld>.Instance.GetAlivePlayerByProfileID(this.EnemyInfo_0.Person.ProfileId).OnInventoryOpened -= this.method_19;
		}
		this.BotOwner_0.BotsGroup.OnMemberRemove -= this.method_20;
		this.BotOwner_0.Memory.OnBulletNear -= this.method_21;
		this.BotOwner_0.Memory.OnGoalEnemyChanged -= this.method_18;
		base.Dispose();
	}

	// Token: 0x040010C4 RID: 4292
	[NonSerialized]
	public new ShootPointClass ShootPointClass;

	// Token: 0x040010C5 RID: 4293
	[NonSerialized]
	public bool Bool_4;

	// Token: 0x040010C6 RID: 4294
	[NonSerialized]
	public bool Bool_5;

	// Token: 0x040010C7 RID: 4295
	[NonSerialized]
	public const float Float_7 = 60f;

	// Token: 0x040010C8 RID: 4296
	[NonSerialized]
	public const float Float_8 = 40f;

	// Token: 0x040010C9 RID: 4297
	[NonSerialized]
	public EnemyInfo EnemyInfo_0;

	// Token: 0x040010CA RID: 4298
	[NonSerialized]
	public float Float_9;

	// Token: 0x040010CB RID: 4299
	[NonSerialized]
	public GClass483 Gclass483_0;

	// Token: 0x040010CC RID: 4300
	[NonSerialized]
	public GClass483 Gclass483_1;

	// Token: 0x040010CD RID: 4301
	[NonSerialized]
	public GClass483 Gclass483_2;
}
