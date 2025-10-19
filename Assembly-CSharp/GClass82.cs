using System;
using System.Runtime.CompilerServices;
using EFT;
using UnityEngine;

// Token: 0x020002F1 RID: 753
public class GClass82 : GClass81
{
	// Token: 0x06001689 RID: 5769 RVA: 0x00184E8B File Offset: 0x0018308B
	public GClass82(BotOwner bot, int priority) : base(bot, priority)
	{
	}

	// Token: 0x0600168A RID: 5770 RVA: 0x002C4204 File Offset: 0x002C2404
	public void method_15()
	{
		GClass82.Class212 @class = new GClass82.Class212();
		if (this.Float_5 > Time.time)
		{
			return;
		}
		this.Float_5 = Time.time + 2f;
		@class.enemy = this.BotOwner_0.Memory.GoalEnemy;
		if (@class.enemy == null || (@class.enemy.CanShoot && @class.enemy.IsVisible))
		{
			return;
		}
		if (base.AbstractSuppressStationary_0.IsReady())
		{
			return;
		}
		if (!this.BotOwner_0.WeaponManager.Stationary.IsEnemyAtSector(this.BotOwner_0.WeaponManager.Stationary.CurLink, @class.enemy.CurrPosition))
		{
			return;
		}
		float num = Time.time - @class.enemy.TimeLastSeen;
		float endSuppressTime = this.BotOwner_0.SuppressStationary.CurUsingLogic.EndSuppressTime;
		float num2 = Time.time - endSuppressTime;
		if ((num < 20f && num > 4f && num2 > 6f) || this.method_17())
		{
			base.AbstractSuppressStationary_0.SetPeriod(GClass856.Random(3f, 5f));
			this.BotOwner_0.SuppressStationary.SetTargetGetter(new Func<Vector3>(@class.method_0));
		}
	}

	// Token: 0x0600168B RID: 5771 RVA: 0x002C4344 File Offset: 0x002C2544
	public override bool ShallUseNow()
	{
		EnemyInfo goalEnemy = this.BotOwner_0.Memory.GoalEnemy;
		if (goalEnemy == null)
		{
			return false;
		}
		if (goalEnemy.IsVisible)
		{
			return false;
		}
		StationaryWeaponLink curLink = this.BotOwner_0.WeaponManager.Stationary.CurLink;
		return !(curLink == null) && (curLink.CanTakeByPrevDeath(9999f) || this.BotOwner_0.WeaponManager.Stationary.Taken) && (base.AbstractSuppressStationary_0.IsInProcess || Vector3.Dot(goalEnemy.Direction, this.BotOwner_0.LookDirection) >= 0f) && (Time.time - goalEnemy.GroupInfo.EnemyLastSeenTimeReal >= 20f || this.method_17()) && base.ShallUseNow();
	}

	// Token: 0x0600168C RID: 5772 RVA: 0x00184E95 File Offset: 0x00183095
	public override string Name()
	{
		return "BoarStationary";
	}

	// Token: 0x0600168D RID: 5773 RVA: 0x002C440C File Offset: 0x002C260C
	public override void OnActivate()
	{
		base.OnActivate();
		if (this.Bool_4)
		{
			return;
		}
		if (this.Ginterface8_0 == null)
		{
			if (this.BotOwner_0.BotFollower.HaveBoss)
			{
				this.Ginterface8_0 = (this.BotOwner_0.BotFollower.BossToFollow.GetBossLogic() as GInterface8);
				this.Bool_4 = true;
				return;
			}
			if (!this.Bool_5)
			{
				this.Bool_5 = true;
				this.BotOwner_0.BotFollower.OnBossFinded += this.method_16;
			}
		}
	}

	// Token: 0x0600168E RID: 5774 RVA: 0x00184E9C File Offset: 0x0018309C
	public override void ManualUpdate()
	{
		this.method_15();
		base.ManualUpdate();
	}

	// Token: 0x0600168F RID: 5775 RVA: 0x002C4498 File Offset: 0x002C2698
	public override AICoreActionEndStruct EndSuppressStationary()
	{
		if (!base.AbstractSuppressStationary_0.IsReady())
		{
			return base.EndSuppressStationary();
		}
		if (Time.time - base.AbstractSuppressStationary_0.StartArtSupress > 4f)
		{
			base.AbstractSuppressStationary_0.StopExternal(this.BotOwner_0.SuppressStationary.PointToArtSuppress());
			return new AICoreActionEndStruct("timeOut", true);
		}
		EnemyInfo goalEnemy = this.BotOwner_0.Memory.GoalEnemy;
		if (goalEnemy != null && goalEnemy.CanShoot)
		{
			return new AICoreActionEndStruct("seeEnemy", true);
		}
		return this.AICoreActionEndStruct_1;
	}

	// Token: 0x06001690 RID: 5776 RVA: 0x00184EAA File Offset: 0x001830AA
	public override AICoreActionEndStruct EndRunToEnemy()
	{
		return this.AICoreActionEndStruct;
	}

	// Token: 0x06001691 RID: 5777 RVA: 0x002C452C File Offset: 0x002C272C
	public void method_16(IBossToFollow obj)
	{
		this.Ginterface8_0 = (this.BotOwner_0.BotFollower.BossToFollow.GetBossLogic() as GInterface8);
		this.Bool_4 = true;
		this.BotOwner_0.BotFollower.OnBossFinded -= this.method_16;
	}

	// Token: 0x06001692 RID: 5778 RVA: 0x00184EB2 File Offset: 0x001830B2
	public bool method_17()
	{
		return this.Ginterface8_0 != null && this.Ginterface8_0.WantSuppress();
	}

	// Token: 0x06001693 RID: 5779 RVA: 0x00184EC9 File Offset: 0x001830C9
	public override void Dispose()
	{
		this.BotOwner_0.BotFollower.OnBossFinded -= this.method_16;
		base.Dispose();
	}

	// Token: 0x04001067 RID: 4199
	[NonSerialized]
	public float Float_5;

	// Token: 0x04001068 RID: 4200
	[NonSerialized]
	public GInterface8 Ginterface8_0;

	// Token: 0x04001069 RID: 4201
	[NonSerialized]
	public bool Bool_4;

	// Token: 0x0400106A RID: 4202
	[NonSerialized]
	public bool Bool_5;

	// Token: 0x02002291 RID: 8849
	[CompilerGenerated]
	public class Class212
	{
		// Token: 0x06010E91 RID: 69265 RVA: 0x0022FFF5 File Offset: 0x0022E1F5
		public Vector3 method_0()
		{
			return this.enemy.CurrPosition;
		}

		// Token: 0x0400D115 RID: 53525
		public EnemyInfo enemy;
	}
}
