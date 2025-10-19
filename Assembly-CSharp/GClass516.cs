using System;
using System.Collections.Generic;
using EFT;
using UnityEngine;

// Token: 0x0200043B RID: 1083
public class GClass516 : AbstractSuppressStationary
{
	// Token: 0x0600233E RID: 9022 RVA: 0x0018E408 File Offset: 0x0018C608
	public GClass516(BotSuppressStationary suppressStationary, BotOwner owner) : base(suppressStationary, owner)
	{
	}

	// Token: 0x170005BA RID: 1466
	// (get) Token: 0x0600233F RID: 9023 RVA: 0x0018E430 File Offset: 0x0018C630
	public override bool Usable
	{
		get
		{
			return true;
		}
	}

	// Token: 0x06002340 RID: 9024 RVA: 0x00305640 File Offset: 0x00303840
	public override bool CanStartSuppressAt(Vector3 pos)
	{
		if (!base.IsAtSector(pos))
		{
			return false;
		}
		using (List<Vector3>.Enumerator enumerator = this.List_0.GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				if ((enumerator.Current - pos).sqrMagnitude < this.Float_0)
				{
					return false;
				}
			}
		}
		return true;
	}

	// Token: 0x06002341 RID: 9025 RVA: 0x0018E433 File Offset: 0x0018C633
	public override bool CanStartSupressEnemy(EnemyInfo enemy)
	{
		return enemy == null || Time.time - enemy.TimeLastSeen > this.BotOwner_0.Settings.FileSettings.Shoot.LAST_SEEN_TIME_TO_START_SUPPRESS_STATIONARY_AGS;
	}

	// Token: 0x06002342 RID: 9026 RVA: 0x0018E462 File Offset: 0x0018C662
	public override void StopExternal(Vector3 badPos)
	{
		base.Stop();
		if (this.List_0.Count > this.Int_0)
		{
			this.List_0.RemoveAt(0);
		}
		this.List_0.Add(badPos);
	}

	// Token: 0x0400191B RID: 6427
	[NonSerialized]
	public List<Vector3> List_0 = new List<Vector3>();

	// Token: 0x0400191C RID: 6428
	[NonSerialized]
	public float Float_0 = 16f;

	// Token: 0x0400191D RID: 6429
	[NonSerialized]
	public int Int_0 = 10;
}
