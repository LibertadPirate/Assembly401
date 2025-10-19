using System;
using System.Collections.Generic;
using EFT.Vaulting.Models;
using UnityEngine;

// Token: 0x020015F4 RID: 5620
public abstract class GClass2672 : GInterface282
{
	// Token: 0x17001B95 RID: 7061
	// (get) Token: 0x0600B1EE RID: 45550 RVA: 0x001EE188 File Offset: 0x001EC388
	public virtual float maxHoleHeight
	{
		get
		{
			return 1.8f;
		}
	}

	// Token: 0x0600B1EF RID: 45551 RVA: 0x001EE18F File Offset: 0x001EC38F
	public GClass2672(GInterface304 model, Transform gridRoot)
	{
		this.Ginterface304_0 = model;
		this.Transform_0 = gridRoot;
	}

	// Token: 0x0600B1F0 RID: 45552
	public abstract bool CanMove();

	// Token: 0x0600B1F1 RID: 45553
	public abstract bool CanMoveAutomaticly();

	// Token: 0x0600B1F2 RID: 45554 RVA: 0x00518478 File Offset: 0x00516678
	public bool method_0()
	{
		List<VaultingPoint> forwardWorldHitPoints = this.Ginterface304_0.GridPointsModel.ForwardWorldHitPoints;
		VaultingPoint maxWeightPoint = this.Ginterface304_0.WeightCalculatorModel.MaxWeightPoint;
		foreach (VaultingPoint vaultingPoint in forwardWorldHitPoints)
		{
			if (vaultingPoint.LocalPoint.y >= maxWeightPoint.LocalPoint.y)
			{
				if (vaultingPoint.LocalPoint.z < maxWeightPoint.LocalPoint.z)
				{
					return false;
				}
				return true;
			}
		}
		return true;
	}

	// Token: 0x0600B1F3 RID: 45555 RVA: 0x0051851C File Offset: 0x0051671C
	public bool method_1()
	{
		if (this.Ginterface304_0.ObstacleCalculatorModel.MinRoofHeight == null)
		{
			return true;
		}
		float? minRoofHeight = this.Ginterface304_0.ObstacleCalculatorModel.MinRoofHeight;
		float maxHoleHeight = this.maxHoleHeight;
		return minRoofHeight.GetValueOrDefault() >= maxHoleHeight & minRoofHeight != null;
	}

	// Token: 0x04008FC5 RID: 36805
	[NonSerialized]
	public const float Float_0 = 1.8f;

	// Token: 0x04008FC6 RID: 36806
	[NonSerialized]
	public Transform Transform_0;

	// Token: 0x04008FC7 RID: 36807
	[NonSerialized]
	public GInterface304 Ginterface304_0;
}
