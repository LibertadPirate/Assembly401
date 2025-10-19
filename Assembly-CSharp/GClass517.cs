using System;
using EFT;
using UnityEngine;

// Token: 0x0200043C RID: 1084
public class GClass517 : AbstractSuppressStationary
{
	// Token: 0x06002343 RID: 9027 RVA: 0x0018E495 File Offset: 0x0018C695
	public GClass517(BotSuppressStationary suppressStationary, BotOwner owner) : base(suppressStationary, owner)
	{
	}

	// Token: 0x170005BB RID: 1467
	// (get) Token: 0x06002344 RID: 9028 RVA: 0x0018E49F File Offset: 0x0018C69F
	public override bool Usable
	{
		get
		{
			return true;
		}
	}

	// Token: 0x06002345 RID: 9029 RVA: 0x0018E4A2 File Offset: 0x0018C6A2
	public override bool CanStartSuppressAt(Vector3 enemyPos)
	{
		return base.IsAtSector(enemyPos);
	}

	// Token: 0x06002346 RID: 9030 RVA: 0x0018E4B0 File Offset: 0x0018C6B0
	public override bool CanStartSupressEnemy(EnemyInfo enemy)
	{
		return true;
	}

	// Token: 0x06002347 RID: 9031 RVA: 0x0018E4B3 File Offset: 0x0018C6B3
	public override void StopExternal(Vector3 badPos)
	{
		base.Stop();
	}
}
