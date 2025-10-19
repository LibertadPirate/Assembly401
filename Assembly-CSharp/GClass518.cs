using System;
using EFT;
using UnityEngine;

// Token: 0x02000441 RID: 1089
public class GClass518 : AbstractSuppressStationary
{
	// Token: 0x06002373 RID: 9075 RVA: 0x0018E835 File Offset: 0x0018CA35
	public GClass518(BotSuppressStationary suppressStationary, BotOwner owner) : base(suppressStationary, owner)
	{
	}

	// Token: 0x170005C1 RID: 1473
	// (get) Token: 0x06002374 RID: 9076 RVA: 0x0018E83F File Offset: 0x0018CA3F
	public override bool Usable
	{
		get
		{
			return false;
		}
	}

	// Token: 0x06002375 RID: 9077 RVA: 0x0018E842 File Offset: 0x0018CA42
	public override bool CanStartSuppressAt(Vector3 enemyPos)
	{
		return false;
	}

	// Token: 0x06002376 RID: 9078 RVA: 0x0018E845 File Offset: 0x0018CA45
	public override bool CanStartSupressEnemy(EnemyInfo memoryGoalEnemy)
	{
		return false;
	}

	// Token: 0x06002377 RID: 9079 RVA: 0x0018E848 File Offset: 0x0018CA48
	public override void StopExternal(Vector3 badPos)
	{
	}

	// Token: 0x06002378 RID: 9080 RVA: 0x0018E84A File Offset: 0x0018CA4A
	public override bool IsReady()
	{
		return false;
	}
}
