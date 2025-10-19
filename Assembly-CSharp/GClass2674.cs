using System;
using System.Collections.Generic;
using EFT.Vaulting;
using EFT.Vaulting.Models;
using UnityEngine;

// Token: 0x020015FA RID: 5626
public class GClass2674 : GClass2672
{
	// Token: 0x17001B9E RID: 7070
	// (get) Token: 0x0600B20C RID: 45580 RVA: 0x001EE24A File Offset: 0x001EC44A
	public override float maxHoleHeight
	{
		get
		{
			return base.maxHoleHeight * 0.5f;
		}
	}

	// Token: 0x17001B9F RID: 7071
	// (get) Token: 0x0600B20D RID: 45581 RVA: 0x001EE258 File Offset: 0x001EC458
	public IVaultSettings Settings
	{
		get
		{
			return this.IvaultSettings_0;
		}
	}

	// Token: 0x0600B20E RID: 45582 RVA: 0x001EE260 File Offset: 0x001EC460
	public GClass2674(GInterface304 model, Transform gridRoot, IVaultSettings settings) : base(model, gridRoot)
	{
		this.IvaultSettings_0 = settings;
	}

	// Token: 0x0600B20F RID: 45583 RVA: 0x00518760 File Offset: 0x00516960
	public override bool CanMove()
	{
		if (!this.IvaultSettings_0.IsActive)
		{
			return false;
		}
		float mainObstacleHeight = this.Ginterface304_0.ObstacleCalculatorModel.MainObstacleHeight;
		float mainObstacleLength = this.Ginterface304_0.ObstacleCalculatorModel.MainObstacleLength;
		float distanceToMainObstacle = this.Ginterface304_0.ObstacleCalculatorModel.DistanceToMainObstacle;
		return this.method_2(mainObstacleHeight, mainObstacleLength, distanceToMainObstacle);
	}

	// Token: 0x0600B210 RID: 45584 RVA: 0x005187B8 File Offset: 0x005169B8
	public override bool CanMoveAutomaticly()
	{
		float mainObstacleHeight = this.Ginterface304_0.ObstacleCalculatorModel.MainObstacleHeight;
		float mainObstacleLength = this.Ginterface304_0.ObstacleCalculatorModel.MainObstacleLength;
		float distanceToMainObstacle = this.Ginterface304_0.ObstacleCalculatorModel.DistanceToMainObstacle;
		return this.method_3(mainObstacleHeight, mainObstacleLength, distanceToMainObstacle);
	}

	// Token: 0x0600B211 RID: 45585 RVA: 0x00518804 File Offset: 0x00516A04
	public bool method_2(float height, float length, float distance)
	{
		bool flag = height >= this.IvaultSettings_0.MoveRestrictions.MinHeight && height <= this.IvaultSettings_0.MoveRestrictions.MaxHeight;
		bool flag2 = length >= this.IvaultSettings_0.MoveRestrictions.MinLength && length <= this.IvaultSettings_0.MoveRestrictions.MaxLength;
		bool flag3 = this.IvaultSettings_0.MoveRestrictions.MinDistantToInteract >= distance;
		bool flag4 = this.method_4();
		bool flag5 = this.method_5();
		bool flag6 = base.method_1();
		bool flag7 = base.method_0();
		return flag && flag2 && flag3 && flag4 && flag5 && flag6 && flag7;
	}

	// Token: 0x0600B212 RID: 45586 RVA: 0x005188B0 File Offset: 0x00516AB0
	public bool method_3(float height, float length, float distance)
	{
		bool flag = height >= this.IvaultSettings_0.AutoMoveRestrictions.MinHeight && height <= this.IvaultSettings_0.AutoMoveRestrictions.MaxHeight;
		bool flag2 = length >= this.IvaultSettings_0.AutoMoveRestrictions.MinLength && length <= this.IvaultSettings_0.AutoMoveRestrictions.MaxLength;
		bool flag3 = this.IvaultSettings_0.AutoMoveRestrictions.MinDistantToInteract >= distance;
		bool flag4 = this.method_4();
		bool flag5 = this.method_5();
		bool flag6 = base.method_1();
		bool flag7 = base.method_0();
		return flag && flag2 && flag3 && flag4 && flag5 && flag6 && flag7;
	}

	// Token: 0x0600B213 RID: 45587 RVA: 0x001EE271 File Offset: 0x001EC471
	public bool method_4()
	{
		return this.Ginterface304_0.ObstacleCalculatorModel.BehindObstacleRatio < -0.3f;
	}

	// Token: 0x0600B214 RID: 45588 RVA: 0x0051895C File Offset: 0x00516B5C
	public bool method_5()
	{
		float mainObstacleHeight = this.Ginterface304_0.ObstacleCalculatorModel.MainObstacleHeight;
		float mainObstacleLength = this.Ginterface304_0.ObstacleCalculatorModel.MainObstacleLength;
		ref VaultingPoint maxWeightPoint = this.Ginterface304_0.WeightCalculatorModel.MaxWeightPoint;
		List<VaultingPoint> forwardWorldHitPoints = this.Ginterface304_0.GridPointsModel.ForwardWorldHitPoints;
		Vector3 localPoint = maxWeightPoint.LocalPoint;
		foreach (VaultingPoint vaultingPoint in forwardWorldHitPoints)
		{
			Vector3 localPoint2 = vaultingPoint.LocalPoint;
			if (localPoint2.y > mainObstacleHeight * 1.1f && localPoint2.y < mainObstacleHeight + Mathf.Lerp(this.maxHoleHeight * 2f, this.maxHoleHeight, mainObstacleHeight / this.IvaultSettings_0.AutoMoveRestrictions.MaxHeight) && localPoint2.z <= localPoint.z + mainObstacleLength + 1.6f)
			{
				return false;
			}
		}
		return true;
	}

	// Token: 0x04008FCF RID: 36815
	[NonSerialized]
	public IVaultSettings IvaultSettings_0;
}
