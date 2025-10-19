using System;
using EFT;
using JetBrains.Annotations;
using UnityEngine;

// Token: 0x02000325 RID: 805
public class GClass104 : GClass103
{
	// Token: 0x060018CF RID: 6351 RVA: 0x001868BC File Offset: 0x00184ABC
	public GClass104([NotNull] BotOwner owner, int priority) : base(owner, priority)
	{
	}

	// Token: 0x060018D0 RID: 6352 RVA: 0x002D0628 File Offset: 0x002CE828
	public override void OnActivate()
	{
		GInterface6 ginterface = this.BotOwner_0.Boss.BossLogic as GInterface6;
		if (ginterface == null)
		{
			this.BotOwner_0.Boss.OnBecomeBoss += this.method_28;
			Debug.LogError("can't activate BossKojaniyFightLogic");
		}
		else
		{
			base.method_13(ginterface);
		}
		base.OnActivate();
	}

	// Token: 0x060018D1 RID: 6353 RVA: 0x002D0684 File Offset: 0x002CE884
	public void method_28(BotOwner obj)
	{
		GInterface6 bossData = this.BotOwner_0.Boss.BossLogic as GInterface6;
		base.method_13(bossData);
	}

	// Token: 0x060018D2 RID: 6354 RVA: 0x001868C6 File Offset: 0x00184AC6
	public override bool ShallUseNow()
	{
		return this.BotOwner_0.Memory.HaveEnemy;
	}

	// Token: 0x060018D3 RID: 6355 RVA: 0x001868D8 File Offset: 0x00184AD8
	public override string Name()
	{
		return "KojaniyB_Enemy";
	}

	// Token: 0x060018D4 RID: 6356 RVA: 0x002D06B0 File Offset: 0x002CE8B0
	public override bool IsEverybodyRun()
	{
		foreach (BotOwner botOwner in base.GInterface6_0.FollowersPositions().Keys)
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
		return true;
	}

	// Token: 0x060018D5 RID: 6357 RVA: 0x001868DF File Offset: 0x00184ADF
	public override Vector3 GetTargetToLook()
	{
		return base.GInterface6_0.GetTargetToLook();
	}

	// Token: 0x060018D6 RID: 6358 RVA: 0x001868EC File Offset: 0x00184AEC
	public bool method_29()
	{
		return false;
	}

	// Token: 0x060018D7 RID: 6359 RVA: 0x001868EF File Offset: 0x00184AEF
	public override bool ShallAttack()
	{
		return base.GInterface6_0 != null && base.GInterface6_0.ShallAttack;
	}

	// Token: 0x060018D8 RID: 6360 RVA: 0x00186906 File Offset: 0x00184B06
	public override void Dispose()
	{
		if (this.BotOwner_0.Boss != null)
		{
			this.BotOwner_0.Boss.OnBecomeBoss -= this.method_28;
		}
		base.Dispose();
	}
}
