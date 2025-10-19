using System;
using System.Runtime.CompilerServices;
using EFT;
using UnityEngine;

// Token: 0x02000360 RID: 864
public class GClass160 : GClass157
{
	// Token: 0x06001C10 RID: 7184 RVA: 0x001897EF File Offset: 0x001879EF
	public GClass160(BotOwner bot, int priority) : base(bot, priority)
	{
	}

	// Token: 0x06001C11 RID: 7185 RVA: 0x00189804 File Offset: 0x00187A04
	public override string Name()
	{
		return "TagillaAmbush";
	}

	// Token: 0x06001C12 RID: 7186 RVA: 0x002E2C28 File Offset: 0x002E0E28
	public override bool ShallUseNow()
	{
		if (this.BotOwner_0.BotFollower.HaveBoss)
		{
			return false;
		}
		if (!this.method_15())
		{
			this.method_14();
			return false;
		}
		if (this.BotOwner_0.Memory.HaveEnemy)
		{
			this.Float_9 = Time.time + 4f;
		}
		bool flag;
		if (!(flag = (this.BotOwner_0.Memory.GoalTarget.HaveMainTarget() && !this.BotOwner_0.Memory.HaveEnemy && Time.time < this.Float_9)) && this.Float_7 + 4f < Time.time)
		{
			this.Bool_5 = false;
			foreach (BotOwner botOwner in this.BotOwner_0.BotsController.Bots.BotOwners)
			{
				if (botOwner != this.BotOwner_0 && botOwner.Memory.HaveEnemy && botOwner.SDistTo(this.BotOwner_0.Position) > 10000f)
				{
					this.Bool_5 = true;
					this.BotOwner_0.EnemiesController.SetSameEnemy(botOwner.Memory.GoalEnemy);
					break;
				}
			}
			this.Float_7 = Time.time;
		}
		return flag || this.Bool_5;
	}

	// Token: 0x06001C13 RID: 7187 RVA: 0x002E2D94 File Offset: 0x002E0F94
	public void method_14()
	{
		if (this.Float_8 < Time.time)
		{
			this.Float_8 = Time.time + 3f;
			this.BotOwner_0.BotAttackManager.TryPointGetting(CoverShootType.hide, CoverSearchType.distToBot, null, 0f, new Action<CustomNavigationPoint>(this.method_16), null, true, true);
		}
	}

	// Token: 0x06001C14 RID: 7188 RVA: 0x0018980B File Offset: 0x00187A0B
	public bool method_15()
	{
		return this.BotOwner_0.Ambush.HaveCover();
	}

	// Token: 0x06001C15 RID: 7189 RVA: 0x002E2DE8 File Offset: 0x002E0FE8
	public override AICoreActionResultStruct<BotLogicDecision, GClass26> GetDecision()
	{
		if (this.BotOwner_0.Memory.GoalEnemy == null)
		{
			this.BotOwner_0.CallForHelp.FreeSavages(null);
		}
		this.BotOwner_0.LookData.SetLookPointByHearing(null);
		if (this.BotOwner_0.Medecine.FirstAid.Have2Do)
		{
			if (this.BotOwner_0.Memory.IsInCover)
			{
				return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.heal, "HealInCover", null);
			}
			return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.goToCoverPoint, "GoCoverForH", null);
		}
		else
		{
			if (this.BotOwner_0.Memory.GoalEnemy == null)
			{
				this.BotOwner_0.Memory.GoalEnemy = this.BotOwner_0.EnemyChooser.FindDangerEnemy();
			}
			if (this.BotOwner_0.DecisionQueue.Count > 0)
			{
				return new AICoreActionResultStruct<BotLogicDecision, GClass26>(this.BotOwner_0.DecisionQueue.Peek().Decision, "DecisionQue", null);
			}
			if (this.BotOwner_0.SmokeGrenade.ShallShoot())
			{
				return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.shootToSmoke, "SmokeS", null);
			}
			if (!this.BotOwner_0.Memory.AttackImmediately && this.BotOwner_0.Memory.LastEnemy != null && Time.time - this.BotOwner_0.Memory.LastEnemy.TimeLastSeen < this.BotOwner_0.Settings.FileSettings.Cover.TIME_TO_MOVE_TO_COVER)
			{
				return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BaseLogicLayerAbstractClass.HoldOrCover(this.BotOwner_0), "HoldOrCover", null);
			}
			if (this.BotOwner_0.Memory.IsInCover)
			{
				return base.method_8(0f, null);
			}
			return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.runToCover, "RunToCover", null);
		}
	}

	// Token: 0x06001C16 RID: 7190 RVA: 0x002E2F90 File Offset: 0x002E1190
	public override CustomNavigationPoint FindPoint(CoverSearchData data, Func<CoverSearchData, CustomNavigationPoint> p, bool checkCurrent)
	{
		if (this.BotOwner_0.WeaponManager.Reload.Reloading)
		{
			data = new CoverSearchData(data.CenterPos, data.Bot, CoverShootType.hide, data.MaxDistSqr, 0f, CoverSearchType.distToBot, data.Shoot2Point, null, null, data.CheckShootHide, new CoverSearchDefenceDataClass(this.BotOwner_0.Settings.FileSettings.Cover.MIN_DEFENCE_LEVEL), PointsArrayType.byShootType, true, null, null, "Default");
			return base.FindPoint(data, p, checkCurrent);
		}
		CustomNavigationPoint result;
		if (this.BotOwner_0.Ambush.TryGetAmbushPoint(out result))
		{
			return result;
		}
		data = this.BotOwner_0.Ambush.GetCoverSearchData();
		CustomNavigationPoint customNavigationPoint = base.FindPoint(data, p, checkCurrent);
		this.BotOwner_0.Ambush.SetCoverAtMiddle(customNavigationPoint);
		return customNavigationPoint;
	}

	// Token: 0x06001C17 RID: 7191 RVA: 0x002E3080 File Offset: 0x002E1280
	public override AICoreActionEndStruct EndRunToCover()
	{
		if (this.Gclass459_0.WantMeleeAssault(true))
		{
			return new AICoreActionEndStruct("WantMeleeAs", true);
		}
		if (this.BotOwner_0.Memory.IsInCover)
		{
			this.Nullable_0 = new BotLogicDecision?(base.method_8(0f, null).Action);
			return new AICoreActionEndStruct("IsInCover", true);
		}
		return base.EndRunToCover();
	}

	// Token: 0x06001C18 RID: 7192 RVA: 0x002E30E8 File Offset: 0x002E12E8
	public override AICoreActionEndStruct EndHoldPosition()
	{
		if (base.method_7())
		{
			return new AICoreActionEndStruct("EndHoldTime", true);
		}
		EnemyInfo goalEnemy = this.BotOwner_0.Memory.GoalEnemy;
		if (!this.BotOwner_0.Memory.IsInCover)
		{
			return new AICoreActionEndStruct("IsInCover", true);
		}
		if (goalEnemy != null)
		{
			if (goalEnemy.IsVisible && goalEnemy.CanShoot)
			{
				return new AICoreActionEndStruct("CanShoot", true);
			}
			if (goalEnemy.IsVisible && goalEnemy.Distance < this.BotOwner_0.Settings.FileSettings.Cover.END_HOLD_IF_ENEMY_CLOSE_AND_VISIBLE)
			{
				return new AICoreActionEndStruct("ENEMYCLOSE", true);
			}
		}
		return this.AICoreActionEndStruct_1;
	}

	// Token: 0x06001C19 RID: 7193 RVA: 0x0018981D File Offset: 0x00187A1D
	[CompilerGenerated]
	public void method_16(CustomNavigationPoint navigationPoint)
	{
		this.BotOwner_0.Ambush.SetCoverAtMiddle(navigationPoint);
	}

	// Token: 0x04001352 RID: 4946
	[NonSerialized]
	public const float Float_5 = 10000f;

	// Token: 0x04001353 RID: 4947
	[NonSerialized]
	public const float Float_6 = 4f;

	// Token: 0x04001354 RID: 4948
	[NonSerialized]
	public float Float_7;

	// Token: 0x04001355 RID: 4949
	[NonSerialized]
	public bool Bool_5;

	// Token: 0x04001356 RID: 4950
	[NonSerialized]
	public float Float_8;

	// Token: 0x04001357 RID: 4951
	[NonSerialized]
	public float Float_9 = float.MaxValue;
}
