using System;
using UnityEngine;

// Token: 0x0200061E RID: 1566
public class GClass772
{
	// Token: 0x0600345B RID: 13403 RVA: 0x001998A6 File Offset: 0x00197AA6
	public GClass772(Transform transform, int id)
	{
		this.GameObject_0 = transform.gameObject;
		this.Transform = transform;
		this.Id = id;
		this.IsActive = this.GameObject_0.activeSelf;
	}

	// Token: 0x0600345C RID: 13404 RVA: 0x001998D9 File Offset: 0x00197AD9
	public void SetActive(bool isActive)
	{
		if (isActive != this.IsActive)
		{
			this.GameObject_0.SetActive(isActive);
			this.IsActive = isActive;
		}
	}

	// Token: 0x04002894 RID: 10388
	[NonSerialized]
	public GameObject GameObject_0;

	// Token: 0x04002895 RID: 10389
	public readonly Transform Transform;

	// Token: 0x04002896 RID: 10390
	public readonly int Id;

	// Token: 0x04002897 RID: 10391
	public bool IsActive;
}
