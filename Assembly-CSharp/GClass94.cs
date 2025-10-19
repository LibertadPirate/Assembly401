using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using EFT;
using EFT.HealthSystem;
using UnityEngine;

// Token: 0x02000318 RID: 792
public class GClass94 : BaseLogicLayerSimpleAbstractClass
{
	// Token: 0x0600185A RID: 6234 RVA: 0x00186479 File Offset: 0x00184679
	public GClass94(BotOwner bot, int priority) : base(bot, priority)
	{
	}

	// Token: 0x0600185B RID: 6235 RVA: 0x002CEAF8 File Offset: 0x002CCCF8
	public override AICoreActionResultStruct<BotLogicDecision, GClass26> GetDecision()
	{
		EnemyInfo goalEnemy = this.BotOwner_0.Memory.GoalEnemy;
		if (goalEnemy.Distance > 60f && !goalEnemy.IsVisible)
		{
			return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.holdPosition, "telep", null);
		}
		bool flag = this.method_16();
		if (goalEnemy.IsVisible && !flag)
		{
			if (goalEnemy.CanShoot)
			{
				return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.shootFromPlace, "nows", null);
			}
			if (goalEnemy.Distance > 60f)
			{
				this.method_15();
			}
		}
		if (flag)
		{
			this.Float_4 = Time.time;
			this.BotOwner_0.WeaponManager.Melee.Running = false;
			return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.oneMeleeAttack, "cut", null);
		}
		if (this.method_13())
		{
			return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.shootFromPlace, "csat", null);
		}
		return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.runToEnemy, "runTo", null);
	}

	// Token: 0x0600185C RID: 6236 RVA: 0x00186499 File Offset: 0x00184699
	public override bool ShallUseNow()
	{
		return this.BotOwner_0.Memory.HaveEnemy;
	}

	// Token: 0x0600185D RID: 6237 RVA: 0x001864AB File Offset: 0x001846AB
	public override string Name()
	{
		return "RavangeZryachiy";
	}

	// Token: 0x0600185E RID: 6238 RVA: 0x001864B2 File Offset: 0x001846B2
	public override AICoreActionEndStruct EndRunToCover()
	{
		return this.AICoreActionEndStruct;
	}

	// Token: 0x0600185F RID: 6239 RVA: 0x001864BA File Offset: 0x001846BA
	public override void ManualUpdate()
	{
		base.ManualUpdate();
		this.method_14();
	}

	// Token: 0x06001860 RID: 6240 RVA: 0x001864C8 File Offset: 0x001846C8
	public override AICoreActionEndStruct EndGoToCoverPoint()
	{
		return this.AICoreActionEndStruct;
	}

	// Token: 0x06001861 RID: 6241 RVA: 0x002CEBC8 File Offset: 0x002CCDC8
	public bool method_13()
	{
		EnemyInfo goalEnemy = this.BotOwner_0.Memory.GoalEnemy;
		return goalEnemy.IsVisible && goalEnemy.CanShoot;
	}

	// Token: 0x06001862 RID: 6242 RVA: 0x002CEBFC File Offset: 0x002CCDFC
	public override AICoreActionEndStruct EndRunToEnemy()
	{
		EnemyInfo goalEnemy = this.BotOwner_0.Memory.GoalEnemy;
		if (goalEnemy.Distance > 60f)
		{
			return new AICoreActionEndStruct("tooFar", true);
		}
		if (this.method_13())
		{
			return new AICoreActionEndStruct("nShoot", true);
		}
		return this.AICoreActionEndStruct_1;
	}

	// Token: 0x06001863 RID: 6243 RVA: 0x002CEC50 File Offset: 0x002CCE50
	public override AICoreActionEndStruct EndOneMeleeAttack()
	{
		if (this.BotOwner_0.Memory.GoalEnemy.Distance > 60f)
		{
			return new AICoreActionEndStruct("tooFar2", true);
		}
		if (!this.method_16())
		{
			return new AICoreActionEndStruct("cantMelee", true);
		}
		return this.AICoreActionEndStruct_1;
	}

	// Token: 0x06001864 RID: 6244 RVA: 0x002CECA0 File Offset: 0x002CCEA0
	public override AICoreActionEndStruct EndHoldPosition()
	{
		this.method_15();
		EnemyInfo goalEnemy = this.BotOwner_0.Memory.GoalEnemy;
		if (goalEnemy.Distance >= 60f && !goalEnemy.IsVisible)
		{
			return this.AICoreActionEndStruct_1;
		}
		return new AICoreActionEndStruct("goodStart", true);
	}

	// Token: 0x06001865 RID: 6245 RVA: 0x002CECEC File Offset: 0x002CCEEC
	public void method_14()
	{
		if (this.Float_5 > Time.time)
		{
			return;
		}
		this.Float_5 = Time.time + 5f;
		if ((this.Vector3_0 - this.BotOwner_0.Position).sqrMagnitude < 4f)
		{
			return;
		}
		this.Vector3_0 = this.BotOwner_0.Position;
		foreach (KeyValuePair<IPlayer, EnemyInfo> keyValuePair in this.BotOwner_0.EnemiesController.EnemyInfos)
		{
			if (keyValuePair.Value.Distance < 60f)
			{
				ActiveHealthController activeHealthController = keyValuePair.Key.HealthController as ActiveHealthController;
				if (activeHealthController != null && !this.HashSet_0.Contains(keyValuePair.Key))
				{
					this.HashSet_0.Add(keyValuePair.Key);
					activeHealthController.DoEventEffect();
				}
			}
		}
	}

	// Token: 0x06001866 RID: 6246 RVA: 0x002CEDF0 File Offset: 0x002CCFF0
	public void method_15()
	{
		GClass94.Class218 @class = new GClass94.Class218();
		if (this.Float_3 > Time.time)
		{
			return;
		}
		this.Float_3 = Time.time + 10f;
		EnemyInfo goalEnemy = this.BotOwner_0.Memory.GoalEnemy;
		Vector3 a = GClass855.NormalizeFastSelf(goalEnemy.Direction);
		Vector3 pos = goalEnemy.CurrPosition - a * 60f * 0.25f;
		@class.posEnemy = goalEnemy.CurrPosition;
		CustomNavigationPoint closestPoint = this.BotOwner_0.Covers.GetClosestPoint(pos, new Func<GroupPoint, bool>(@class.method_0), false, 1000);
		if (closestPoint != null)
		{
			this.BotOwner_0.Mover.Teleport(closestPoint.Position);
			return;
		}
		closestPoint = this.BotOwner_0.Covers.GetClosestPoint(pos, new Func<GroupPoint, bool>(@class.method_1), false, 1000);
		if (closestPoint != null)
		{
			this.BotOwner_0.Mover.Teleport(closestPoint.Position);
		}
	}

	// Token: 0x06001867 RID: 6247 RVA: 0x002CEEF0 File Offset: 0x002CD0F0
	public bool method_16()
	{
		return this.Float_4 < 0f || Time.time - this.Float_4 < 18f || Time.time - this.BotOwner_0.WeaponManager.Melee.LastTimeEnemyHit < 12f;
	}

	// Token: 0x06001868 RID: 6248 RVA: 0x001864D0 File Offset: 0x001846D0
	public override void Dispose()
	{
		base.Dispose();
	}

	// Token: 0x0400115D RID: 4445
	public const float DIST_TO_MISFIRE = 60f;

	// Token: 0x0400115E RID: 4446
	public const float DELTA_START_ATTACK = 18f;

	// Token: 0x0400115F RID: 4447
	public const float DELTA_HIT_ATTACK = 12f;

	// Token: 0x04001160 RID: 4448
	public const float DIST_TO_RUN_TO_ENEMY = 15f;

	// Token: 0x04001161 RID: 4449
	public const float DIST_TO_TELEPORT = 60f;

	// Token: 0x04001162 RID: 4450
	public const float PERFECT_DIST = 50f;

	// Token: 0x04001163 RID: 4451
	public const int BUFF_UPDATE_TIME = 5;

	// Token: 0x04001164 RID: 4452
	[NonSerialized]
	public float Float_3;

	// Token: 0x04001165 RID: 4453
	[NonSerialized]
	public float Float_4 = -1f;

	// Token: 0x04001166 RID: 4454
	[NonSerialized]
	public Vector3 Vector3_0;

	// Token: 0x04001167 RID: 4455
	[NonSerialized]
	public float Float_5;

	// Token: 0x04001168 RID: 4456
	[NonSerialized]
	public HashSet<IPlayer> HashSet_0 = new HashSet<IPlayer>();

	// Token: 0x02002297 RID: 8855
	[CompilerGenerated]
	public class Class218
	{
		// Token: 0x06010EA1 RID: 69281 RVA: 0x00645964 File Offset: 0x00643B64
		public bool method_0(GroupPoint point)
		{
			float magnitude = (point.Position - this.posEnemy).magnitude;
			return magnitude <= 50f && magnitude >= 15f;
		}

		// Token: 0x06010EA2 RID: 69282 RVA: 0x006459A0 File Offset: 0x00643BA0
		public bool method_1(GroupPoint point)
		{
			float magnitude = (point.Position - this.posEnemy).magnitude;
			return magnitude <= 60f && magnitude >= 15f;
		}

		// Token: 0x0400D123 RID: 53539
		public Vector3 posEnemy;
	}
}
