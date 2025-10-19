using System;
using UnityEngine;

// Token: 0x0200051E RID: 1310
public class GAttribute6 : PropertyAttribute
{
	// Token: 0x06002B2F RID: 11055 RVA: 0x00193604 File Offset: 0x00191804
	public GAttribute6(float min, float max, float round = -1f)
	{
		this.Min = min;
		this.Max = max;
		this.UseRound = (round > 0f);
		this.Round = 1f / round;
		this.InvRound = round;
	}

	// Token: 0x04002271 RID: 8817
	public readonly float Min;

	// Token: 0x04002272 RID: 8818
	public readonly float Max;

	// Token: 0x04002273 RID: 8819
	public readonly float Round;

	// Token: 0x04002274 RID: 8820
	public readonly float InvRound;

	// Token: 0x04002275 RID: 8821
	public readonly bool UseRound;
}
