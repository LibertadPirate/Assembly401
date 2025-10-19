using System;
using UnityEngine;

// Token: 0x0200008F RID: 143
[Serializable]
public class qb_PrefabObject
{
	// Token: 0x06000386 RID: 902 RVA: 0x00177E22 File Offset: 0x00176022
	public qb_PrefabObject(UnityEngine.Object prefab)
	{
		this.prefab = prefab;
	}

	// Token: 0x06000387 RID: 903 RVA: 0x00177E3C File Offset: 0x0017603C
	public qb_PrefabObject(UnityEngine.Object prefab, float weight)
	{
		this.prefab = prefab;
		this.weight = weight;
	}

	// Token: 0x0400029B RID: 667
	public UnityEngine.Object prefab;

	// Token: 0x0400029C RID: 668
	public float weight = 0.1f;
}
