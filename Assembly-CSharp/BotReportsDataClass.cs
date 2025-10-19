using System;
using EFT;
using UnityEngine;

// Token: 0x02000470 RID: 1136
public class BotReportsDataClass
{
	// Token: 0x0600252B RID: 9515 RVA: 0x0018F9D6 File Offset: 0x0018DBD6
	public BotReportsDataClass(IPlayer witness, IPlayer enemy, Vector3 partPos, EEnemyPartVisibleType visibleOnlyBySence)
	{
		this.Witness = witness;
		this.Enemy = enemy;
		this.PartPos = partPos;
		this.VisibleOnlyBySence = visibleOnlyBySence;
	}

	// Token: 0x04001A4E RID: 6734
	public IPlayer Witness;

	// Token: 0x04001A4F RID: 6735
	public IPlayer Enemy;

	// Token: 0x04001A50 RID: 6736
	public Vector3 PartPos;

	// Token: 0x04001A51 RID: 6737
	public EEnemyPartVisibleType VisibleOnlyBySence;
}
