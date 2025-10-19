using System;
using EFT;
using UnityEngine;

// Token: 0x020002CD RID: 717
public class BotCalledData : GClass429
{
	// Token: 0x17000496 RID: 1174
	// (get) Token: 0x0600148A RID: 5258 RVA: 0x001838E9 File Offset: 0x00181AE9
	// (set) Token: 0x0600148B RID: 5259 RVA: 0x001838F1 File Offset: 0x00181AF1
	public CallEnemyTargetInfo Target { get; set; }

	// Token: 0x17000497 RID: 1175
	// (get) Token: 0x0600148C RID: 5260 RVA: 0x001838FA File Offset: 0x00181AFA
	public Vector3 CallerPosition
	{
		get
		{
			return this.Caller.Position;
		}
	}

	// Token: 0x17000498 RID: 1176
	// (get) Token: 0x0600148D RID: 5261 RVA: 0x00183907 File Offset: 0x00181B07
	public int TargetEnvId
	{
		get
		{
			return this.Target.EnvId;
		}
	}

	// Token: 0x17000499 RID: 1177
	// (get) Token: 0x0600148E RID: 5262 RVA: 0x00183914 File Offset: 0x00181B14
	public bool MayUse
	{
		get
		{
			return this.Called && !this.Caller.IsDead && (!this.HelpOnlyWithEnemy || this.Caller.Memory.HaveEnemy);
		}
	}

	// Token: 0x1700049A RID: 1178
	// (get) Token: 0x0600148F RID: 5263 RVA: 0x002BCF80 File Offset: 0x002BB180
	public bool CallerGroupHaveEnemy
	{
		get
		{
			if (this.Caller.Memory.HaveEnemy)
			{
				return true;
			}
			for (int i = 0; i < this.Caller.BotsGroup.MembersCount; i++)
			{
				if (this.Caller.BotsGroup.Member(i).Memory.HaveEnemy)
				{
					return true;
				}
			}
			return false;
		}
	}

	// Token: 0x06001490 RID: 5264 RVA: 0x002BCFDC File Offset: 0x002BB1DC
	public bool ShouldComeNeartarget()
	{
		return this.Caller == null || !this.Caller.Memory.HaveEnemy || this.Caller.Memory.GoalEnemy.Person.AIData.EnvironmentId != this.Target.EnvId;
	}

	// Token: 0x06001491 RID: 5265 RVA: 0x002BD03C File Offset: 0x002BB23C
	public bool TryGetPriorityEnemyPosition(out Vector3 position, out int idEnv)
	{
		if (this.Caller.Memory.HaveEnemy)
		{
			position = this.Caller.Memory.GoalEnemy.CurrPosition;
			idEnv = this.Caller.Memory.GoalEnemy.Person.AIData.EnvironmentId;
			return true;
		}
		for (int i = 0; i < this.Caller.BotsGroup.MembersCount; i++)
		{
			BotOwner botOwner = this.Caller.BotsGroup.Member(i);
			if (botOwner.Memory.HaveEnemy)
			{
				position = botOwner.Memory.GoalEnemy.CurrPosition;
				idEnv = botOwner.Memory.GoalEnemy.Person.AIData.EnvironmentId;
				return true;
			}
		}
		position = Vector3.zero;
		idEnv = -1;
		return false;
	}

	// Token: 0x06001492 RID: 5266 RVA: 0x00183947 File Offset: 0x00181B47
	public BotCalledData(BotOwner owner) : base(owner)
	{
	}

	// Token: 0x06001493 RID: 5267 RVA: 0x002BD118 File Offset: 0x002BB318
	public bool TryCall(CallEnemyTargetInfo trg, BotOwner caller, bool helpOnlyWithEnemy = true)
	{
		if (this.BotOwner_0.EnemiesController.IsEnemy(caller.AIData.Player))
		{
			return false;
		}
		if (this.Caller != null)
		{
			return false;
		}
		if (caller.Memory.GoalEnemy != null)
		{
			IPlayer person = caller.Memory.GoalEnemy.Person;
			if (!this.BotOwner_0.BotsGroup.Enemies.ContainsKey(person))
			{
				this.BotOwner_0.BotsGroup.AddEnemy(person, EBotEnemyCause.callBot);
			}
			this.BotOwner_0.Memory.GoalEnemy = this.BotOwner_0.EnemiesController.EnemyInfos[person];
			this.BotOwner_0.Brain.BaseBrain.CalcActionNextFrame();
		}
		this.HelpOnlyWithEnemy = helpOnlyWithEnemy;
		this.Caller = caller;
		this.Caller.BotsGroup.OnEnemyAdd += this.method_0;
		this.Target = trg;
		this.Caller.OnBotStateChange += this.method_1;
		this.Caller.BotsGroup.OnMemberAdd += this.method_2;
		for (int i = 0; i < caller.BotsGroup.MembersCount; i++)
		{
			BotOwner player = caller.BotsGroup.Member(i);
			this.BotOwner_0.BotsGroup.RemoveEnemy(player, EBotEnemyCause.callForHelp1);
		}
		this.Called = true;
		return true;
	}

	// Token: 0x06001494 RID: 5268 RVA: 0x002BD27C File Offset: 0x002BB47C
	public void method_0(IPlayer callerEnemy, EBotEnemyCause cause)
	{
		try
		{
			if (!(this.BotOwner_0 == null) && callerEnemy != null)
			{
				if (this.BotOwner_0.BotState == EBotState.Active)
				{
					if (!this.BotOwner_0.BotsGroup.Enemies.ContainsKey(callerEnemy))
					{
						this.BotOwner_0.BotsGroup.AddEnemy(callerEnemy, EBotEnemyCause.callBot);
					}
					EnemyInfo goalEnemy;
					if (this.BotOwner_0.EnemiesController.EnemyInfos.TryGetValue(callerEnemy, out goalEnemy))
					{
						this.BotOwner_0.Memory.GoalEnemy = goalEnemy;
					}
					this.BotOwner_0.Brain.BaseBrain.CalcActionNextFrame();
				}
			}
		}
		catch (Exception)
		{
		}
	}

	// Token: 0x06001495 RID: 5269 RVA: 0x002BD330 File Offset: 0x002BB530
	public void SetOff()
	{
		if (this.Caller != null)
		{
			this.Caller.OnBotStateChange -= this.method_1;
			if (this.Caller.BotsGroup != null)
			{
				this.Caller.BotsGroup.OnMemberAdd -= this.method_2;
				this.Caller.BotsGroup.OnEnemyAdd -= this.method_0;
			}
		}
		this.Caller = null;
		this.Called = false;
	}

	// Token: 0x06001496 RID: 5270 RVA: 0x00183950 File Offset: 0x00181B50
	public void method_1(EBotState obj)
	{
		if (obj == EBotState.Disposed)
		{
			this.SetOff();
		}
	}

	// Token: 0x06001497 RID: 5271 RVA: 0x0018395C File Offset: 0x00181B5C
	public void method_2(BotOwner mem)
	{
		this.BotOwner_0.BotsGroup.RemoveEnemy(mem, EBotEnemyCause.callForHelp2);
	}

	// Token: 0x06001498 RID: 5272 RVA: 0x00183971 File Offset: 0x00181B71
	public void Dispose()
	{
		this.SetOff();
	}

	// Token: 0x04000FA5 RID: 4005
	[NonSerialized]
	public bool Called;

	// Token: 0x04000FA6 RID: 4006
	[NonSerialized]
	public BotOwner Caller;

	// Token: 0x04000FA7 RID: 4007
	[NonSerialized]
	public bool HelpOnlyWithEnemy;
}
