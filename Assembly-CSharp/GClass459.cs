using System;
using Comfort.Common;
using EFT;
using UnityEngine;

// Token: 0x020002A2 RID: 674
public class GClass459 : GClass429
{
	// Token: 0x06001272 RID: 4722 RVA: 0x00182102 File Offset: 0x00180302
	public static GClass459 Create(BotOwner bot)
	{
		return new GClass459(bot);
	}

	// Token: 0x1700043F RID: 1087
	// (get) Token: 0x06001273 RID: 4723 RVA: 0x0018210A File Offset: 0x0018030A
	public BotGlobalsBossSettings BotGlobalsBossSettings_0
	{
		get
		{
			return this.BotOwner_0.Settings.FileSettings.Boss;
		}
	}

	// Token: 0x06001274 RID: 4724 RVA: 0x00182121 File Offset: 0x00180321
	public GClass459(BotOwner owner) : base(owner)
	{
		this.Gclass25_0 = new GClass25(10f, new Action(this.method_0), false);
	}

	// Token: 0x06001275 RID: 4725 RVA: 0x0018215D File Offset: 0x0018035D
	public BotLogicDecision DoMeleeAssault()
	{
		if (this.method_5())
		{
			this.Float_4 = 0f;
			this.Bool_0 = true;
			this.Float_5 = this.PathToEnemyLengthByNavMesh();
			return BotLogicDecision.oneMeleeAttack;
		}
		return BotLogicDecision.goToEnemy;
	}

	// Token: 0x06001276 RID: 4726 RVA: 0x002B26C0 File Offset: 0x002B08C0
	public float PathToEnemyLengthByNavMesh()
	{
		EnemyInfo goalEnemy = this.BotOwner_0.Memory.GoalEnemy;
		if (goalEnemy == null)
		{
			this.Float_3 = float.MaxValue;
			return this.Float_3;
		}
		if (this.Float_3 < 0f || this.Float_2 + 0.35f < Time.time)
		{
			this.Float_3 = this.BotOwner_0.Mover.ComputePathLengthToPoint(goalEnemy.CurrPosition);
			this.Float_2 = Time.time;
		}
		return this.Float_3;
	}

	// Token: 0x06001277 RID: 4727 RVA: 0x002B2740 File Offset: 0x002B0940
	public AICoreActionResultStruct<BotLogicDecision, GClass26> AttackOrHoldOrShoot()
	{
		if (!this.BotOwner_0.Memory.IsInCover)
		{
			return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.attackMoving, "AttackOrHol", null);
		}
		if (this.BotOwner_0.Memory.GoalEnemy != null && this.BotOwner_0.Memory.GoalEnemy.CanShoot)
		{
			return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.shootFromCover, "AttackOrHol", null);
		}
		return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.holdPosition, "AttackOrHol", null);
	}

	// Token: 0x06001278 RID: 4728 RVA: 0x00182189 File Offset: 0x00180389
	public bool WantMeleeAssault(bool cachedDecision = true)
	{
		bool flag = this.method_1(cachedDecision);
		if (flag)
		{
			this.SetLastStartAttack();
		}
		return flag;
	}

	// Token: 0x06001279 RID: 4729 RVA: 0x0018219B File Offset: 0x0018039B
	public void method_0()
	{
		this.Bool_3 = GClass856.RandomBool(this.BotGlobalsBossSettings_0.TAGILLA_MELEE_CHANCE_FORCED);
	}

	// Token: 0x0600127A RID: 4730 RVA: 0x002B27B0 File Offset: 0x002B09B0
	public bool method_1(bool cachedDecision = true)
	{
		if (cachedDecision && this.Float_4 + this.BotGlobalsBossSettings_0.TAGILLA_MELEE_ATTACK_NEXT_DECISION_PERIOD > Time.time)
		{
			return this.Bool_1;
		}
		if (!this.BotOwner_0.WeaponManager.CanChangeHands())
		{
			this.Bool_1 = false;
			return this.Bool_1;
		}
		EnemyInfo goalEnemy = this.BotOwner_0.Memory.GoalEnemy;
		if (goalEnemy == null)
		{
			return false;
		}
		if (!this.method_6())
		{
			this.Bool_1 = false;
			return this.Bool_1;
		}
		if (this.Float_6 + this.BotGlobalsBossSettings_0.TAGILLA_MIN_TIME_TO_REPEAT_MELEE_ASSAULT > Time.time)
		{
			this.Bool_1 = false;
			return this.Bool_1;
		}
		if (this.BotOwner_0.WeaponManager.Reload.Reloading)
		{
			this.Bool_1 = false;
			return this.Bool_1;
		}
		if (this.method_7())
		{
			this.Gclass25_0.Update();
			this.Bool_1 = this.Bool_3;
			return this.Bool_1;
		}
		if (this.EnemySprintingNow())
		{
			return false;
		}
		if (this.method_2(goalEnemy))
		{
			this.Bool_1 = true;
			return this.Bool_1;
		}
		Player alivePlayerByProfileID = Singleton<GameWorld>.Instance.GetAlivePlayerByProfileID(goalEnemy.Person.ProfileId);
		Player.FirearmController firearmController = alivePlayerByProfileID.HandsController as Player.FirearmController;
		if (firearmController != null && firearmController.IsInReloadOperation())
		{
			this.Bool_1 = GClass856.RandomBool(this.BotGlobalsBossSettings_0.TAGILLA_MELEE_CHANCE_RELOAD);
			return this.Bool_1;
		}
		if (alivePlayerByProfileID.HandsController as Player.MedsController != null)
		{
			this.Bool_1 = GClass856.RandomBool(this.BotGlobalsBossSettings_0.TAGILLA_MELEE_CHANCE_MEDS);
			return this.Bool_1;
		}
		if (alivePlayerByProfileID.HandsController.IsInInteraction())
		{
			this.Bool_1 = GClass856.RandomBool(this.BotGlobalsBossSettings_0.TAGILLA_MELEE_CHANCE_INTERACTION);
			this.SetLastStartAttack();
			return this.Bool_1;
		}
		if (this.method_3(alivePlayerByProfileID))
		{
			this.Bool_1 = true;
			return this.Bool_1;
		}
		if (firearmController != null && firearmController.IsInventoryOpen())
		{
			this.Bool_1 = GClass856.RandomBool(this.BotGlobalsBossSettings_0.TAGILLA_MELEE_CHANCE_INVENTORY);
			return this.Bool_1;
		}
		return false;
	}

	// Token: 0x0600127B RID: 4731 RVA: 0x001821B3 File Offset: 0x001803B3
	public bool method_2(EnemyInfo enemy)
	{
		return Vector3.Dot(enemy.Person.LookDirection, enemy.Direction) > 0f;
	}

	// Token: 0x0600127C RID: 4732 RVA: 0x002B29B8 File Offset: 0x002B0BB8
	public bool method_3(Player enemyPlayer)
	{
		float tagilla_MELEE_ATTACK_IF_NO_SHOOT = this.BotGlobalsBossSettings_0.TAGILLA_MELEE_ATTACK_IF_NO_SHOOT;
		return tagilla_MELEE_ATTACK_IF_NO_SHOOT >= 0f && Time.time - enemyPlayer.AIData.LastShotTime > tagilla_MELEE_ATTACK_IF_NO_SHOOT;
	}

	// Token: 0x0600127D RID: 4733 RVA: 0x001821D2 File Offset: 0x001803D2
	public void SetLastStartAttack()
	{
		this.Float_4 = Time.time;
	}

	// Token: 0x0600127E RID: 4734 RVA: 0x001821DF File Offset: 0x001803DF
	public void method_4()
	{
		this.Bool_0 = false;
		this.Float_5 = 999f;
		this.Float_6 = Time.time;
		this.Bool_1 = false;
	}

	// Token: 0x0600127F RID: 4735 RVA: 0x002B29F0 File Offset: 0x002B0BF0
	public AICoreActionEndStruct EndOneMeleeAttack()
	{
		if (this.Float_4 < 0.1f)
		{
			this.Float_4 = Time.time;
		}
		float num = Mathf.Max(this.BotOwner_0.WeaponManager.Melee.LastTimeEnemyHit, this.Float_4);
		EnemyInfo goalEnemy = this.BotOwner_0.Memory.GoalEnemy;
		if (goalEnemy == null)
		{
			this.Float_4 = 0f;
			this.method_4();
			return new AICoreActionEndStruct("enemynull", true);
		}
		if (this.Float_3 < 0f || this.Float_2 + 0.35f < Time.time)
		{
			this.Float_3 = this.BotOwner_0.Mover.ComputePathLengthToPoint(goalEnemy.CurrPosition);
			this.Float_2 = Time.time;
		}
		if (num > 0f && num + this.BotGlobalsBossSettings_0.TAGILLA_TIME_TO_PURSUIT_WITHOUT_HITS < Time.time)
		{
			this.method_4();
			return new AICoreActionEndStruct("pursuitTime", true);
		}
		if (this.Float_3 >= this.Float_5 * 1.35f && this.Float_3 >= 10f)
		{
			this.method_4();
			return new AICoreActionEndStruct("pursuitPath", true);
		}
		if (this.Float_3 > this.BotGlobalsBossSettings_0.TAGILLA_SECOND_ASSAULT_RADIUS)
		{
			this.method_4();
			this.BotOwner_0.DecisionQueue.Clear();
			this.BotOwner_0.DecisionQueue.Enqueue(new GClass537(BotLogicDecision.attackMoving));
			return new AICoreActionEndStruct("lostsecondr", true);
		}
		float num2 = Mathf.Abs(this.BotOwner_0.Memory.GoalEnemy.CurrPosition.y - this.BotOwner_0.Position.y);
		if (!goalEnemy.IsVisible && num2 > this.BotOwner_0.Settings.FileSettings.Boss.TAGILLA_Y_DELTA_TO_BE_ENEMY_BOSS)
		{
			this.method_4();
			return new AICoreActionEndStruct("AnotherFloo", true);
		}
		if (!goalEnemy.IsVisible && goalEnemy.Distance > this.BotGlobalsBossSettings_0.TAGILLA_SECOND_ASSAULT_RADIUS)
		{
			this.method_4();
			return new AICoreActionEndStruct("lostsecondr", true);
		}
		this.Float_5 = this.Float_3;
		return this.AICoreActionEndStruct;
	}

	// Token: 0x06001280 RID: 4736 RVA: 0x00182205 File Offset: 0x00180405
	public bool method_5()
	{
		return Time.time - this.BotOwner_0.WeaponManager.Melee.LastTimeEnemyHit >= 0.1f;
	}

	// Token: 0x06001281 RID: 4737 RVA: 0x002B2C04 File Offset: 0x002B0E04
	public bool method_6()
	{
		if (this.BotOwner_0.Memory.GoalEnemy == null)
		{
			return false;
		}
		if (this.PathToEnemyLengthByNavMesh() < this.BotGlobalsBossSettings_0.TAGILLA_FORCED_CLOSE_ATTACK_DIST)
		{
			return true;
		}
		if (this.PathToEnemyLengthByNavMesh() > this.BotGlobalsBossSettings_0.TAGILLA_SECOND_ASSAULT_RADIUS)
		{
			return false;
		}
		float v = (this.PathToEnemyLengthByNavMesh() < this.BotGlobalsBossSettings_0.TAGILLA_FIRST_ASSAULT_RADIUS) ? this.BotGlobalsBossSettings_0.TAGILLA_FIRST_ASSAULT_CHANCE : this.BotGlobalsBossSettings_0.TAGILLA_SECOND_ASSAULT_CHANCE;
		if (Time.time > this.Float_7 + 4f)
		{
			this.Bool_2 = GClass856.IsTrue100(v);
			this.Float_7 = Time.time;
		}
		return Mathf.Abs(this.BotOwner_0.Memory.GoalEnemy.CurrPosition.y - this.BotOwner_0.Position.y) < this.BotGlobalsBossSettings_0.TAGILLA_Y_DELTA_TO_BE_ENEMY_BOSS && this.Bool_2;
	}

	// Token: 0x06001282 RID: 4738 RVA: 0x002B2CEC File Offset: 0x002B0EEC
	public bool method_7()
	{
		float tagilla_FORCED_CLOSE_ATTACK_DIST = this.BotOwner_0.Settings.FileSettings.Boss.TAGILLA_FORCED_CLOSE_ATTACK_DIST;
		return tagilla_FORCED_CLOSE_ATTACK_DIST >= 0f && Mathf.Abs(this.BotOwner_0.Memory.GoalEnemy.CurrPosition.y - this.BotOwner_0.Position.y) < this.BotOwner_0.Settings.FileSettings.Boss.TAGILLA_Y_DELTA_TO_BE_ENEMY_BOSS && this.PathToEnemyLengthByNavMesh() < tagilla_FORCED_CLOSE_ATTACK_DIST;
	}

	// Token: 0x06001283 RID: 4739 RVA: 0x002B2D78 File Offset: 0x002B0F78
	public bool EnemySprintingNow()
	{
		return Singleton<GameWorld>.Instance.GetAlivePlayerByProfileID(this.BotOwner_0.Memory.GoalEnemy.Person.ProfileId).Velocity.magnitude > 2.4f;
	}

	// Token: 0x04000E70 RID: 3696
	[NonSerialized]
	public const float Float_0 = 0.35f;

	// Token: 0x04000E71 RID: 3697
	[NonSerialized]
	public const float Float_1 = 0.1f;

	// Token: 0x04000E72 RID: 3698
	[NonSerialized]
	public AICoreActionEndStruct AICoreActionEndStruct;

	// Token: 0x04000E73 RID: 3699
	[NonSerialized]
	public float Float_2;

	// Token: 0x04000E74 RID: 3700
	[NonSerialized]
	public float Float_3 = -1f;

	// Token: 0x04000E75 RID: 3701
	[NonSerialized]
	public float Float_4;

	// Token: 0x04000E76 RID: 3702
	[NonSerialized]
	public bool Bool_0;

	// Token: 0x04000E77 RID: 3703
	[NonSerialized]
	public float Float_5 = 999f;

	// Token: 0x04000E78 RID: 3704
	[NonSerialized]
	public bool Bool_1;

	// Token: 0x04000E79 RID: 3705
	[NonSerialized]
	public float Float_6;

	// Token: 0x04000E7A RID: 3706
	[NonSerialized]
	public float Float_7;

	// Token: 0x04000E7B RID: 3707
	[NonSerialized]
	public bool Bool_2;

	// Token: 0x04000E7C RID: 3708
	[NonSerialized]
	public bool Bool_3;

	// Token: 0x04000E7D RID: 3709
	[NonSerialized]
	public GClass25 Gclass25_0;
}
