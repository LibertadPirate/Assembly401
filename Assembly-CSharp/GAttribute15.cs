using System;
using UnityEngine;

// Token: 0x020008A4 RID: 2212
public class GAttribute15 : PropertyAttribute
{
	// Token: 0x0600480A RID: 18442 RVA: 0x001A7BB6 File Offset: 0x001A5DB6
	public GAttribute15(float min, float max)
	{
		this.min = min;
		this.max = max;
	}

	// Token: 0x04003D55 RID: 15701
	public readonly float max;

	// Token: 0x04003D56 RID: 15702
	public readonly float min;
}
