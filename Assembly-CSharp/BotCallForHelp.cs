using System;
using EFT;
using UnityEngine;

// Token: 0x020002CE RID: 718
public class BotCallForHelp : GClass429
{
	// Token: 0x1700049B RID: 1179
	// (get) Token: 0x06001499 RID: 5273 RVA: 0x00183979 File Offset: 0x00181B79
	public BotGlobalsBossSettings BotGlobalsBossSettings_0
	{
		get
		{
			return this.BotOwner_0.Settings.FileSettings.Boss;
		}
	}

	// Token: 0x0600149A RID: 5274 RVA: 0x00183990 File Offset: 0x00181B90
	public BotCallForHelp(BotOwner owner) : base(owner)
	{
	}

	// Token: 0x0600149B RID: 5275 RVA: 0x002BD3B8 File Offset: 0x002BB5B8
	public void FreeSavages(BotOwner target)
	{
		if (this.method_0())
		{
			foreach (BotOwner botOwner in this.BotOwner_0.BotsController.Bots.BotOwners)
			{
				if (botOwner != this.BotOwner_0)
				{
					this.method_4(botOwner);
				}
			}
			this.BotOwner_0.Memory.OnGoalEnemyChanged -= this.FreeSavages;
			this.SavagesCalled = false;
		}
	}

	// Token: 0x0600149C RID: 5276 RVA: 0x002BD450 File Offset: 0x002BB650
	public bool method_0()
	{
		return this.BotOwner_0.IsDead || (this.BotOwner_0.Memory.GoalEnemy != null && this.BotOwner_0.Memory.GoalEnemy != this.PrevTarget && this.PrevTarget == null) || (this.BotOwner_0.Memory.GoalEnemy != null && this.PrevTarget != null && this.PrevTarget.Owner.IsDead) || (this.BotOwner_0.Memory.GoalEnemy == null && this.PrevTarget == null);
	}

	// Token: 0x0600149D RID: 5277 RVA: 0x002BD4E8 File Offset: 0x002BB6E8
	public bool WantCallForSavages()
	{
		if (this.LastSavageCallTime + 5f > Time.time)
		{
			return false;
		}
		float num = 20f;
		float num2 = this.method_1();
		if (num2 > num)
		{
			return false;
		}
		if (this.BotOwner_0.Memory.GoalEnemy != null && (num2 <= num || this.BotOwner_0.Memory.GoalEnemy.CanShoot))
		{
			this.PrevTarget = this.BotOwner_0.Memory.GoalEnemy;
			return true;
		}
		return false;
	}

	// Token: 0x0600149E RID: 5278 RVA: 0x002BD564 File Offset: 0x002BB764
	public void CallForSavages()
	{
		if (this.LastSavageCallTime + 5f > Time.time)
		{
			return;
		}
		if (this.BotOwner_0.Memory.GoalEnemy == null)
		{
			return;
		}
		this.LastSavageCallTime = Time.time;
		foreach (BotOwner calledBot in this.BotOwner_0.BotsController.Bots.BotOwners)
		{
			this.method_3(calledBot);
		}
		if (!this.SavagesCalled)
		{
			this.BotOwner_0.Memory.OnGoalEnemyChanged += this.FreeSavages;
			this.SavagesCalled = true;
		}
	}

	// Token: 0x0600149F RID: 5279 RVA: 0x002BD620 File Offset: 0x002BB820
	public float method_1()
	{
		EnemyInfo goalEnemy = this.BotOwner_0.Memory.GoalEnemy;
		if (goalEnemy == null)
		{
			this.PathToEnemyLength = float.MaxValue;
			return this.PathToEnemyLength;
		}
		if (this.PathToEnemyLength < 0f || this.PrevComputePathLengthTime + 0.35f < Time.time)
		{
			this.PathToEnemyLength = this.BotOwner_0.Mover.ComputePathLengthToPoint(goalEnemy.CurrPosition);
			this.PrevComputePathLengthTime = Time.time;
		}
		return this.PathToEnemyLength;
	}

	// Token: 0x060014A0 RID: 5280 RVA: 0x002BD6A0 File Offset: 0x002BB8A0
	public bool method_2(BotOwner neutral)
	{
		if (!neutral.IsAI)
		{
			return false;
		}
		if (neutral == this.BotOwner_0)
		{
			return false;
		}
		if (neutral.BotState != EBotState.Active)
		{
			return false;
		}
		if (!neutral.HealthController.IsAlive)
		{
			return false;
		}
		if (this.BotOwner_0.Transform.position.SqrDistance(neutral.Transform.position) >= this.BotGlobalsBossSettings_0.TAGILLA_SAVAGE_HELP_SQR_DIST)
		{
			return false;
		}
		if (!neutral.Settings.FileSettings.Mind.MAY_BE_CALLED_FOR_HELP)
		{
			return false;
		}
		StandartBotBrain brain = neutral.Brain;
		return ((brain != null) ? brain.BaseBrain : null) != null && (!neutral.Profile.Info.Settings.Role.IsInfected() || this.BotOwner_0.Profile.Info.Settings.Role == WildSpawnType.infectedTagilla);
	}

	// Token: 0x060014A1 RID: 5281 RVA: 0x002BD77C File Offset: 0x002BB97C
	public bool method_3(BotOwner calledBot)
	{
		try
		{
			if (!this.method_2(calledBot) || this.BotOwner_0.Memory.GoalEnemy == null)
			{
				return false;
			}
			calledBot.CallForHelp.OriginalPanicType = calledBot.DangerPointsData.PanicType;
			calledBot.DangerPointsData.PanicType = PanicType.none;
			calledBot.Brain.BaseBrain.CalcActionNextFrame();
			CallEnemyTargetInfo trg = new CallEnemyTargetInfo(this.BotOwner_0.Memory.GoalEnemy.Person.Position, this.BotOwner_0.Memory.GoalEnemy.Person.AIData.EnvironmentId);
			calledBot.CalledData.TryCall(trg, this.BotOwner_0, true);
		}
		catch (Exception)
		{
			calledBot != null;
		}
		return true;
	}

	// Token: 0x060014A2 RID: 5282 RVA: 0x001839A4 File Offset: 0x00181BA4
	public void method_4(BotOwner neutral)
	{
		neutral.CalledData.SetOff();
		neutral.DangerPointsData.PanicType = neutral.CallForHelp.OriginalPanicType;
	}

	// Token: 0x04000FA9 RID: 4009
	[NonSerialized]
	public const float COMPUTE_PATH_LENGTH_PERIOD = 0.35f;

	// Token: 0x04000FAA RID: 4010
	[NonSerialized]
	public const float SAVAGE_CALL_PERIOD = 5f;

	// Token: 0x04000FAB RID: 4011
	[NonSerialized]
	public PanicType OriginalPanicType;

	// Token: 0x04000FAC RID: 4012
	[NonSerialized]
	public float PathToEnemyLength = -1f;

	// Token: 0x04000FAD RID: 4013
	[NonSerialized]
	public float PrevComputePathLengthTime;

	// Token: 0x04000FAE RID: 4014
	[NonSerialized]
	public float LastSavageCallTime;

	// Token: 0x04000FAF RID: 4015
	[NonSerialized]
	public bool SavagesCalled;

	// Token: 0x04000FB0 RID: 4016
	[NonSerialized]
	public EnemyInfo PrevTarget;
}
