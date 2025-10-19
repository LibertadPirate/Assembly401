using System;
using EFT;
using UnityEngine;

// Token: 0x02000306 RID: 774
public class GClass81 : BaseLogicLayerSimpleAbstractClass
{
	// Token: 0x170004B0 RID: 1200
	// (get) Token: 0x0600179D RID: 6045 RVA: 0x00185B3C File Offset: 0x00183D3C
	public AbstractSuppressStationary AbstractSuppressStationary_0
	{
		get
		{
			return this.BotOwner_0.SuppressStationary.CurUsingLogic;
		}
	}

	// Token: 0x0600179E RID: 6046 RVA: 0x00185B4E File Offset: 0x00183D4E
	public GClass81(BotOwner bot, int priority) : base(bot, priority)
	{
	}

	// Token: 0x0600179F RID: 6047 RVA: 0x002CB72C File Offset: 0x002C992C
	public override AICoreActionResultStruct<BotLogicDecision, GClass26> GetDecision()
	{
		if (!this.BotOwner_0.WeaponManager.Stationary.IsClose())
		{
			return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.runToStationary, "runTo", null);
		}
		if (this.AbstractSuppressStationary_0.IsReady())
		{
			return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.suppressStationary, "suppStat", null);
		}
		if (this.BotOwner_0.WeaponManager.Stationary.Taken)
		{
			return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.shootFromStationary, "haveEnemy1", null);
		}
		this.BotOwner_0.WeaponManager.Stationary.Take();
		return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.shootFromStationary, "TakeSt", null);
	}

	// Token: 0x060017A0 RID: 6048 RVA: 0x00185B63 File Offset: 0x00183D63
	public override bool ShallUseNow()
	{
		return this.AbstractSuppressStationary_0.Usable && this.method_14() && this.method_13();
	}

	// Token: 0x060017A1 RID: 6049 RVA: 0x002CB7C0 File Offset: 0x002C99C0
	public bool method_13()
	{
		if (this.Float_4 > Time.time)
		{
			return false;
		}
		if (!base.method_12(5f))
		{
			return true;
		}
		if (this.BotOwner_0.Memory.GoalEnemy == null)
		{
			return false;
		}
		if (Time.time - this.BotOwner_0.ShootData.LastTriggerPressd > 6f)
		{
			this.Float_4 = Time.time + 120f;
			return false;
		}
		return true;
	}

	// Token: 0x060017A2 RID: 6050 RVA: 0x002CB830 File Offset: 0x002C9A30
	public bool method_14()
	{
		return !(this.BotOwner_0.WeaponManager.Stationary.CurLink == null) && this.BotOwner_0.WeaponManager.Stationary.CurLink.IsFree(this.BotOwner_0.Id) && this.BotOwner_0.WeaponManager.Stationary.CheckAmmonProcess();
	}

	// Token: 0x060017A3 RID: 6051 RVA: 0x00185B82 File Offset: 0x00183D82
	public override string Name()
	{
		return this.String_0;
	}

	// Token: 0x060017A4 RID: 6052 RVA: 0x00185B8A File Offset: 0x00183D8A
	public override AICoreActionEndStruct EndRunToStationary()
	{
		return base.EndRunToStationary();
	}

	// Token: 0x060017A5 RID: 6053 RVA: 0x002CB8A0 File Offset: 0x002C9AA0
	public override AICoreActionEndStruct EndSuppressStationary()
	{
		StationaryWeaponLink curLink = this.BotOwner_0.WeaponManager.Stationary.CurLink;
		if (curLink == null)
		{
			return new AICoreActionEndStruct("linkNull", true);
		}
		if (!curLink.HaveAmmo())
		{
			return new AICoreActionEndStruct("no ammo", true);
		}
		if (curLink.IsFree(this.BotOwner_0.Id))
		{
			return new AICoreActionEndStruct("not free", true);
		}
		if (!this.AbstractSuppressStationary_0.IsReady())
		{
			return new AICoreActionEndStruct("stopSup", true);
		}
		if (Time.time - this.AbstractSuppressStationary_0.StartArtSupress > 3f && this.BotOwner_0.SuppressStationary.HaveEnemy() && Time.time - this.BotOwner_0.SuppressStationary.LastHitTargetTime > 3f)
		{
			this.AbstractSuppressStationary_0.StopExternal(this.BotOwner_0.SuppressStationary.PointToArtSuppress());
			return new AICoreActionEndStruct("noHit", true);
		}
		EnemyInfo goalEnemy = this.BotOwner_0.Memory.GoalEnemy;
		if (goalEnemy != null && goalEnemy.CanShoot)
		{
			return new AICoreActionEndStruct("seeEnemy", true);
		}
		return this.AICoreActionEndStruct_1;
	}

	// Token: 0x060017A6 RID: 6054 RVA: 0x002CB9C8 File Offset: 0x002C9BC8
	public override AICoreActionEndStruct EndShootFromStationary()
	{
		StationaryWeaponLink curLink = this.BotOwner_0.WeaponManager.Stationary.CurLink;
		if (curLink == null)
		{
			return new AICoreActionEndStruct("linkNull", true);
		}
		if (!curLink.HaveAmmo())
		{
			return new AICoreActionEndStruct("no ammo", true);
		}
		if (!curLink.IsFree(this.BotOwner_0.Id))
		{
			return new AICoreActionEndStruct("notMy", true);
		}
		if (this.AbstractSuppressStationary_0.IsReady() && this.AbstractSuppressStationary_0.CanStartSupressEnemy(this.BotOwner_0.Memory.GoalEnemy))
		{
			return this.AICoreActionEndStruct;
		}
		return this.AICoreActionEndStruct_1;
	}

	// Token: 0x060017A7 RID: 6055 RVA: 0x002CBA6C File Offset: 0x002C9C6C
	public override AICoreActionEndStruct EndHoldPosition()
	{
		EnemyInfo goalEnemy = this.BotOwner_0.Memory.GoalEnemy;
		if (goalEnemy == null)
		{
			return new AICoreActionEndStruct("no enemy", true);
		}
		if (this.AbstractSuppressStationary_0.IsReady() && this.AbstractSuppressStationary_0.CanStartSupressEnemy(this.BotOwner_0.Memory.GoalEnemy))
		{
			return new AICoreActionEndStruct("want take stationary", true);
		}
		if (goalEnemy.CanShoot && goalEnemy.IsVisible)
		{
			return new AICoreActionEndStruct("seeEnemy", true);
		}
		return this.AICoreActionEndStruct_1;
	}

	// Token: 0x04001134 RID: 4404
	[NonSerialized]
	public string String_0 = "StationaryWS";

	// Token: 0x04001135 RID: 4405
	[NonSerialized]
	public const float Float_3 = 3f;

	// Token: 0x04001136 RID: 4406
	[NonSerialized]
	public float Float_4;
}
