using System;
using System.Collections.Generic;
using EFT;
using JetBrains.Annotations;
using UnityEngine;

// Token: 0x02000327 RID: 807
public class GClass105 : GClass103
{
	// Token: 0x060018F7 RID: 6391 RVA: 0x00186A1F File Offset: 0x00184C1F
	public GClass105([NotNull] BotOwner owner, int priority) : base(owner, priority)
	{
	}

	// Token: 0x060018F8 RID: 6392 RVA: 0x00186A29 File Offset: 0x00184C29
	public override string Name()
	{
		return "FolKojEnemy";
	}

	// Token: 0x060018F9 RID: 6393 RVA: 0x002D140C File Offset: 0x002CF60C
	public void SetBossKojaniy(GInterface6 bossKojaniy)
	{
		base.method_13(bossKojaniy);
		this.BotOwner_0.Memory.OnGoalEnemyChanged += this.method_29;
		this.BotOwner_0.Memory.OnBulletNear += this.method_28;
	}

	// Token: 0x060018FA RID: 6394 RVA: 0x00186A30 File Offset: 0x00184C30
	public override bool ShallUseNow()
	{
		return this.BotOwner_0.Memory.HaveEnemy && this.BotOwner_0.BotFollower.HaveBoss;
	}

	// Token: 0x060018FB RID: 6395 RVA: 0x00186A56 File Offset: 0x00184C56
	public override Vector3 GetTargetToLook()
	{
		return base.GInterface6_0.GetTargetToLook();
	}

	// Token: 0x060018FC RID: 6396 RVA: 0x00186A63 File Offset: 0x00184C63
	public override bool ShallAttack()
	{
		return base.GInterface6_0 == null || base.GInterface6_0.ShallAttack;
	}

	// Token: 0x060018FD RID: 6397 RVA: 0x002D1458 File Offset: 0x002CF658
	public override bool IsEverybodyRun()
	{
		if (base.GInterface6_0 == null || !base.GInterface6_0.IsRunning())
		{
			return false;
		}
		Dictionary<BotOwner, Vector3> dictionary = base.GInterface6_0.FollowersPositions();
		if (dictionary == null)
		{
			return false;
		}
		foreach (BotOwner botOwner in dictionary.Keys)
		{
			if (!(botOwner == null) && botOwner.Id != this.BotOwner_0.Id)
			{
				if (botOwner.Memory.IsInCover)
				{
					return false;
				}
				if (!botOwner.Mover.Sprinting)
				{
					return false;
				}
			}
		}
		return true;
	}

	// Token: 0x060018FE RID: 6398 RVA: 0x00186A7A File Offset: 0x00184C7A
	public void method_28(BotOwner bot, IPlayer source)
	{
		base.GInterface6_0.SetWannaFight();
	}

	// Token: 0x060018FF RID: 6399 RVA: 0x002D1514 File Offset: 0x002CF714
	public void method_29(BotOwner obj)
	{
		if (this.BotOwner_0.Memory.GoalEnemy != null)
		{
			this.Nullable_1 = new Vector3?(this.BotOwner_0.Memory.GoalEnemy.GetPartToShoot());
			this.Float_9 = Time.time;
			return;
		}
		this.IAmReady = false;
	}

	// Token: 0x06001900 RID: 6400 RVA: 0x00186A87 File Offset: 0x00184C87
	public override void Dispose()
	{
		this.BotOwner_0.Memory.OnGoalEnemyChanged -= this.method_29;
		this.BotOwner_0.Memory.OnBulletNear -= this.method_28;
		base.Dispose();
	}
}
