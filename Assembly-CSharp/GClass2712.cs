using System;
using UnityEngine;

// Token: 0x02001653 RID: 5715
public class GClass2712 : GInterface300
{
	// Token: 0x0600B586 RID: 46470 RVA: 0x001EFB51 File Offset: 0x001EDD51
	public GClass2712(Transform gridRoot)
	{
		this.Transform_0 = gridRoot;
	}

	// Token: 0x0600B587 RID: 46471 RVA: 0x0051F0C4 File Offset: 0x0051D2C4
	public bool IsStairsCondition()
	{
		int num = Mathf.RoundToInt(Mathf.Abs(this.Float_2) / this.Float_0 * 1.8f);
		float num2 = 0f;
		if (num < 2)
		{
			return false;
		}
		for (int i = 1; i < num; i++)
		{
			RaycastHit raycastHit;
			RaycastHit raycastHit2;
			if (!(Physics.Raycast(this.Transform_0.TransformPoint(new Vector3(0f, 0.9f, this.Float_2 + this.Float_0 * (float)i)), Vector3.down, out raycastHit, 10f, LayerMaskClass.PlayerCollisionsMask) & Physics.Raycast(this.Transform_0.TransformPoint(new Vector3(0f, 0.9f, this.Float_2 + this.Float_0 * (float)(i - 1))), Vector3.down, out raycastHit2, 10f, LayerMaskClass.PlayerCollisionsMask)))
			{
				return false;
			}
			num2 += (raycastHit.point.y - raycastHit2.point.y) / this.Float_0;
		}
		this.Float_1 = num2 / (float)num;
		return this.Float_1 > 0.45f && this.Float_1 < 1.1917f;
	}

	// Token: 0x04009147 RID: 37191
	[NonSerialized]
	public Transform Transform_0;

	// Token: 0x04009148 RID: 37192
	[NonSerialized]
	public float Float_0 = 0.1f;

	// Token: 0x04009149 RID: 37193
	[NonSerialized]
	public float Float_1;

	// Token: 0x0400914A RID: 37194
	[NonSerialized]
	public float Float_2 = -0.366f;
}
