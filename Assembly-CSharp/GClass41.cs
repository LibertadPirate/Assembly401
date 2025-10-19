using System;
using EFT;
using UnityEngine;

// Token: 0x0200034F RID: 847
public class GClass41 : GClass38
{
	// Token: 0x170004C3 RID: 1219
	// (get) Token: 0x06001AFA RID: 6906 RVA: 0x00188AF6 File Offset: 0x00186CF6
	public float Single_1
	{
		get
		{
			return this.BotOwner_0.Settings.FileSettings.Mind.PUSH_AND_SUPPRESS_HIDE;
		}
	}

	// Token: 0x170004C4 RID: 1220
	// (get) Token: 0x06001AFB RID: 6907 RVA: 0x00188B12 File Offset: 0x00186D12
	public float Single_2
	{
		get
		{
			return this.BotOwner_0.Settings.FileSettings.Mind.PUSH_AND_SUPPRESS_PUSH;
		}
	}

	// Token: 0x06001AFC RID: 6908 RVA: 0x00188B2E File Offset: 0x00186D2E
	public GClass41(BotOwner bot, int priority, float attackDist = 20f) : base(bot, priority)
	{
		this.Float_5 = attackDist;
	}

	// Token: 0x06001AFD RID: 6909 RVA: 0x002DBB2C File Offset: 0x002D9D2C
	public override AICoreActionResultStruct<BotLogicDecision, GClass26> GetDecision()
	{
		this.Gclass25_0.Update();
		if (this.Bool_4)
		{
			return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BaseLogicLayerAbstractClass.HoldOrCoverRun(this.BotOwner_0), "toofar", null);
		}
		AICoreActionResultStruct<BotLogicDecision, GClass26>? aicoreActionResultStruct = base.InFightLogic();
		if (aicoreActionResultStruct != null)
		{
			return aicoreActionResultStruct.Value;
		}
		EnemyInfo goalEnemy = this.BotOwner_0.Memory.GoalEnemy;
		if (goalEnemy.IsVisible && goalEnemy.CanShoot)
		{
			if (this.BotOwner_0.WeaponManager.HaveBullets)
			{
				return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.shootFromPlace, "nds", null);
			}
			if (!this.BotOwner_0.Memory.IsInCover)
			{
				this.BotOwner_0.WeaponManager.Reload.Reload();
				return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.runToCover, "t2relo", null);
			}
			return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.shootFromPlace, "n6l2", null);
		}
		else
		{
			float num = Time.time - this.Float_4;
			float num2 = Time.time - goalEnemy.PersonalLastSeenTime;
			if (this.Bool_5 && num > 10f && num2 < 15f)
			{
				this.Float_4 = Time.time;
				Vector3 vector = goalEnemy.EnemyLastPositionReal;
				if (!this.BotOwner_0.WeaponManager.UnderbarrelLauncherController.IsActive)
				{
					vector += new Vector3(0f, 1.5f, 0f);
				}
				return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.suppressFire, "supFire", new GClass27(new Vector3?(vector)));
			}
			if (goalEnemy.Distance > this.Single_1)
			{
				CustomNavigationPoint customNavigationPoint = this.BotOwner_0.Covers.FindHidePoint(this.BotOwner_0.Position, 0f, null, false, null, false);
				if (customNavigationPoint != null)
				{
					if (!this.BotOwner_0.Memory.IsInCover)
					{
						return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.runToCover, "hd68", new GClass31(customNavigationPoint));
					}
					return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.holdPosition, "hj7", null);
				}
			}
			if (goalEnemy.Distance < this.Single_2)
			{
				if (GClass855.IsOnNavMesh(goalEnemy.CurrPosition, 3f))
				{
					if (this.BotOwner_0.WeaponManager.HaveBullets && !this.BotOwner_0.WeaponManager.Reload.Reloading)
					{
						return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.runToEnemy, "tcls", null);
					}
					this.BotOwner_0.WeaponManager.Reload.TryReload();
					return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.holdPosition, "w2nec", new GClass28(2f, null));
				}
				else
				{
					if (this.BotOwner_0.Memory.IsInCover)
					{
						return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.holdPosition, "w2nec", new GClass28(2f, null));
					}
					return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.attackMovingFlank, "findAnt", null);
				}
			}
			else
			{
				if (this.BotOwner_0.Memory.IsInCover)
				{
					return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.holdPosition, "w2sec", new GClass28(1f, null));
				}
				if (goalEnemy.Distance < 50f)
				{
					return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.attackMovingFlank, "gh65", null);
				}
				return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.runToCover, "rtc75", null);
			}
		}
	}

	// Token: 0x06001AFE RID: 6910 RVA: 0x002DBE34 File Offset: 0x002DA034
	public override AICoreActionEndStruct EndHoldPosition()
	{
		if (!this.BotOwner_0.Memory.IsInCover)
		{
			return new AICoreActionEndStruct("IsInCover", true);
		}
		this.Gclass25_0.Update();
		if (this.Bool_4)
		{
			return this.AICoreActionEndStruct_1;
		}
		if (base.method_7())
		{
			return new AICoreActionEndStruct("EndHol", true);
		}
		EnemyInfo goalEnemy = this.BotOwner_0.Memory.GoalEnemy;
		if (goalEnemy.IsVisible && goalEnemy.CanShoot)
		{
			return new AICoreActionEndStruct("CanShoot", true);
		}
		if (goalEnemy.IsVisible && goalEnemy.Distance < this.BotOwner_0.Settings.FileSettings.Cover.END_HOLD_IF_ENEMY_CLOSE_AND_VISIBLE)
		{
			return new AICoreActionEndStruct("CLOSEANDVIS", true);
		}
		if (goalEnemy.Distance < this.Float_5)
		{
			this.BotOwner_0.BotsGroup.ReportAboutEnemy(goalEnemy.Person, EEnemyPartVisibleType.Visible, this.BotOwner_0);
			this.BotOwner_0.Memory.Spotted(false, null, null);
		}
		return this.AICoreActionEndStruct_1;
	}

	// Token: 0x06001AFF RID: 6911 RVA: 0x00188B4A File Offset: 0x00186D4A
	public override AICoreActionEndStruct EndShootFromPlace()
	{
		return base.EndShootFromPlace();
	}

	// Token: 0x06001B00 RID: 6912 RVA: 0x002DBF44 File Offset: 0x002DA144
	public override AICoreActionEndStruct EndRunToCover()
	{
		if (this.BotOwner_0.Memory.IsInCover)
		{
			return new AICoreActionEndStruct("InCover", true);
		}
		if (!this.BotOwner_0.CanSprintPlayer)
		{
			return new AICoreActionEndStruct("CanSprintPl", true);
		}
		if (base.method_3())
		{
			return new AICoreActionEndStruct("StartD", true);
		}
		if (this.BotOwner_0.Memory.CurCustomCoverPoint != null && this.BotOwner_0.Memory.CurCustomCoverPoint.IsSpotted)
		{
			return new AICoreActionEndStruct("IsSpotted", true);
		}
		return this.AICoreActionEndStruct_1;
	}

	// Token: 0x06001B01 RID: 6913 RVA: 0x00188B52 File Offset: 0x00186D52
	public override AICoreActionEndStruct EndSuppressFire()
	{
		if (Time.time - this.Float_4 > 6f)
		{
			return new AICoreActionEndStruct("more6", true);
		}
		return base.EndSuppressFire();
	}

	// Token: 0x06001B02 RID: 6914 RVA: 0x00188B79 File Offset: 0x00186D79
	public override AICoreActionEndStruct EndAttackMovingFlank()
	{
		if (base.method_3())
		{
			return new AICoreActionEndStruct("lj32", true);
		}
		if (this.BotOwner_0.Memory.IsInCover)
		{
			return new AICoreActionEndStruct("h32", true);
		}
		return this.AICoreActionEndStruct_1;
	}

	// Token: 0x06001B03 RID: 6915 RVA: 0x00188BB3 File Offset: 0x00186DB3
	public override AICoreActionEndStruct EndRunToEnemy()
	{
		return base.EndRunToEnemy();
	}

	// Token: 0x06001B04 RID: 6916 RVA: 0x00188BBB File Offset: 0x00186DBB
	public override bool ShallUseNow()
	{
		return this.BotOwner_0.Memory.HaveEnemy;
	}

	// Token: 0x06001B05 RID: 6917 RVA: 0x00188BCD File Offset: 0x00186DCD
	public override string Name()
	{
		return "PushAndSup";
	}

	// Token: 0x04001275 RID: 4725
	[NonSerialized]
	public float Float_4;

	// Token: 0x04001276 RID: 4726
	[NonSerialized]
	public bool Bool_5;

	// Token: 0x04001277 RID: 4727
	[NonSerialized]
	public float Float_5 = 20f;
}
