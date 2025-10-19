using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using EFT.Vaulting.Models;
using UnityEngine;

// Token: 0x0200165A RID: 5722
public class GClass2715 : GInterface303, IWeightCalculatorModelDebug
{
	// Token: 0x17001CC9 RID: 7369
	// (get) Token: 0x0600B5AD RID: 46509 RVA: 0x001EFC24 File Offset: 0x001EDE24
	// (set) Token: 0x0600B5AE RID: 46510 RVA: 0x001EFC2C File Offset: 0x001EDE2C
	public VaultingPoint MaxWeightPoint { get; set; }

	// Token: 0x0600B5AF RID: 46511 RVA: 0x001EFC35 File Offset: 0x001EDE35
	public GClass2715(Transform gridRoot, GInterface301 movesModel)
	{
		this.Transform_0 = gridRoot;
		this.Ginterface301_0 = movesModel;
	}

	// Token: 0x0600B5B0 RID: 46512 RVA: 0x0051F728 File Offset: 0x0051D928
	public void CalculateWeights(List<VaultingPoint> hits)
	{
		if (hits.Count == 0)
		{
			this.MaxWeightPoint = default(VaultingPoint);
			return;
		}
		float num = float.MinValue;
		for (int i = 0; i < hits.Count; i++)
		{
			Vector3 localPoint = hits[i].LocalPoint;
			if (this.method_0(localPoint.y))
			{
				float num2 = localPoint.y * Mathf.Exp(-localPoint.z);
				if (num < num2)
				{
					this.MaxWeightPoint = new VaultingPoint
					{
						Index = i,
						WorldPoint = hits[i].WorldPoint,
						LocalPoint = localPoint,
						Weight = localPoint.y * Mathf.Exp(-localPoint.z),
						Collider = hits[i].Collider
					};
					num = num2;
				}
			}
		}
		if (num == -3.4028235E+38f)
		{
			this.MaxWeightPoint = default(VaultingPoint);
		}
	}

	// Token: 0x0600B5B1 RID: 46513 RVA: 0x001EFC4B File Offset: 0x001EDE4B
	public bool method_0(float height)
	{
		return height >= this.Ginterface301_0.MinVaultingHeight && height <= this.Ginterface301_0.MaxVaultingHeight;
	}

	// Token: 0x0400915A RID: 37210
	[NonSerialized]
	public Transform Transform_0;

	// Token: 0x0400915B RID: 37211
	[NonSerialized]
	public GInterface301 Ginterface301_0;

	// Token: 0x0400915C RID: 37212
	[CompilerGenerated]
	[NonSerialized]
	public VaultingPoint VaultingPoint_0;
}
