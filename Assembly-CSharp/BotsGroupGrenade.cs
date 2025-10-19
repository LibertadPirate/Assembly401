using System;
using EFT;
using UnityEngine;

// Token: 0x0200045A RID: 1114
public class BotsGroupGrenade
{
	// Token: 0x0600242D RID: 9261 RVA: 0x0030825C File Offset: 0x0030645C
	public void ThrowGrenade(BotOwner thrower)
	{
		float num = (this.ThrowCount > 1) ? 2f : 5f;
		this.EndThrow = Time.time + num;
		this.ThrowCount++;
	}

	// Token: 0x0600242E RID: 9262 RVA: 0x0018F07D File Offset: 0x0018D27D
	public bool CanThrow()
	{
		return Time.time > this.EndThrow;
	}

	// Token: 0x0400198C RID: 6540
	[NonSerialized]
	public int ThrowCount;

	// Token: 0x0400198D RID: 6541
	[NonSerialized]
	public const float STANDART_PERIOD = 2f;

	// Token: 0x0400198E RID: 6542
	[NonSerialized]
	public const float START_PERIOD = 5f;

	// Token: 0x0400198F RID: 6543
	[NonSerialized]
	public float EndThrow;
}
