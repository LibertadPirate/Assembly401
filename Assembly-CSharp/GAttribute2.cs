using System;
using UnityEngine;

// Token: 0x0200009E RID: 158
public class GAttribute2 : PropertyAttribute
{
	// Token: 0x060003C7 RID: 967 RVA: 0x0017802C File Offset: 0x0017622C
	public GAttribute2(float min, float max)
	{
		this.min = min;
		this.max = max;
	}

	// Token: 0x04000322 RID: 802
	public float min;

	// Token: 0x04000323 RID: 803
	public float max;
}
