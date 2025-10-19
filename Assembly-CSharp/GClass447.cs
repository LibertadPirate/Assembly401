using System;
using System.Runtime.CompilerServices;
using System.Threading;
using EFT;
using UnityEngine;

// Token: 0x0200025F RID: 607
public class GClass447 : GClass445<GClass363, GClass361>, GInterface7, GInterface6
{
	// Token: 0x1400001E RID: 30
	// (add) Token: 0x06000FA5 RID: 4005 RVA: 0x002A7590 File Offset: 0x002A5790
	// (remove) Token: 0x06000FA6 RID: 4006 RVA: 0x002A75C8 File Offset: 0x002A57C8
	public override event Action OnPositionsRecalculated
	{
		[CompilerGenerated]
		add
		{
			Action action = this.action_0;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange<Action>(ref this.action_0, value2, action2);
			}
			while (action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action action = this.action_0;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange<Action>(ref this.action_0, value2, action2);
			}
			while (action != action2);
		}
	}

	// Token: 0x06000FA7 RID: 4007 RVA: 0x001801EA File Offset: 0x0017E3EA
	public GClass447(BotOwner owner, BotBoss bossLogic) : base(owner, bossLogic)
	{
	}

	// Token: 0x06000FA8 RID: 4008 RVA: 0x001801F4 File Offset: 0x0017E3F4
	public bool CanStartUseStimulator()
	{
		return true;
	}

	// Token: 0x06000FA9 RID: 4009 RVA: 0x001801F7 File Offset: 0x0017E3F7
	public void SetFightPosition(bool b, BotOwner owner)
	{
	}

	// Token: 0x06000FAA RID: 4010 RVA: 0x001801F9 File Offset: 0x0017E3F9
	public void SomebodyUseStimulator()
	{
	}

	// Token: 0x06000FAB RID: 4011 RVA: 0x001801FB File Offset: 0x0017E3FB
	public void WantAskHeal(BotOwner owner)
	{
	}

	// Token: 0x06000FAC RID: 4012 RVA: 0x001801FD File Offset: 0x0017E3FD
	public void SupressRequestTaken()
	{
	}

	// Token: 0x06000FAD RID: 4013 RVA: 0x001801FF File Offset: 0x0017E3FF
	public bool CanStartSuppress()
	{
		return true;
	}

	// Token: 0x06000FAE RID: 4014 RVA: 0x002A7600 File Offset: 0x002A5800
	public bool ISeeEnemy()
	{
		EnemyInfo goalEnemy = this.BotOwner_0.Memory.GoalEnemy;
		return goalEnemy != null && goalEnemy.IsVisible;
	}

	// Token: 0x06000FAF RID: 4015 RVA: 0x00180202 File Offset: 0x0017E402
	public bool TooManyEnemies()
	{
		return false;
	}

	// Token: 0x1400001F RID: 31
	// (add) Token: 0x06000FB0 RID: 4016 RVA: 0x002A762C File Offset: 0x002A582C
	// (remove) Token: 0x06000FB1 RID: 4017 RVA: 0x002A7664 File Offset: 0x002A5864
	public event Action OnThrowRequest
	{
		[CompilerGenerated]
		add
		{
			Action action = this.action_1;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange<Action>(ref this.action_1, value2, action2);
			}
			while (action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action action = this.action_1;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange<Action>(ref this.action_1, value2, action2);
			}
			while (action != action2);
		}
	}

	// Token: 0x170003B9 RID: 953
	// (get) Token: 0x06000FB2 RID: 4018 RVA: 0x00180205 File Offset: 0x0017E405
	public Vector3 LootPosition { get; }

	// Token: 0x170003BA RID: 954
	// (get) Token: 0x06000FB3 RID: 4019 RVA: 0x0018020D File Offset: 0x0017E40D
	public bool ShallAttack
	{
		get
		{
			return true;
		}
	}

	// Token: 0x06000FB4 RID: 4020 RVA: 0x00180210 File Offset: 0x0017E410
	public bool IsRunning()
	{
		return !this.BotOwner_0.Memory.IsInCover;
	}

	// Token: 0x06000FB5 RID: 4021 RVA: 0x00180225 File Offset: 0x0017E425
	public void SetWannaFight()
	{
	}

	// Token: 0x06000FB6 RID: 4022 RVA: 0x00180227 File Offset: 0x0017E427
	public bool IsNearLoot(EnemyInfo enemy)
	{
		return false;
	}

	// Token: 0x06000FB7 RID: 4023 RVA: 0x0018022A File Offset: 0x0017E42A
	public override void SetPatrolMode()
	{
		this.FindPositionsForFollowers(true);
	}

	// Token: 0x06000FB8 RID: 4024 RVA: 0x00180233 File Offset: 0x0017E433
	public override void BossLogicUpdate()
	{
	}

	// Token: 0x06000FB9 RID: 4025 RVA: 0x00180235 File Offset: 0x0017E435
	public override Vector3 GetTargetToLook()
	{
		return this.BotOwner_0.Position;
	}

	// Token: 0x06000FBA RID: 4026 RVA: 0x00180242 File Offset: 0x0017E442
	public override void SetLogicToFollower(GClass363 followerLogic)
	{
		followerLogic.SetBoss(this);
	}

	// Token: 0x06000FBB RID: 4027 RVA: 0x0018024B File Offset: 0x0017E44B
	public override void FindPositionsForFollowers(bool b)
	{
	}

	// Token: 0x04000D07 RID: 3335
	[CompilerGenerated]
	private Action action_0;

	// Token: 0x04000D08 RID: 3336
	[CompilerGenerated]
	private Action action_1;

	// Token: 0x04000D09 RID: 3337
	[CompilerGenerated]
	[NonSerialized]
	public Vector3 Vector3_0;
}
