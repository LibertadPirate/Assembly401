using System;
using EFT.Vaulting;
using UnityEngine;

// Token: 0x020015F8 RID: 5624
public class GClass2673 : GClass2672
{
	// Token: 0x17001B9C RID: 7068
	// (get) Token: 0x0600B203 RID: 45571 RVA: 0x001EE223 File Offset: 0x001EC423
	public override float maxHoleHeight
	{
		get
		{
			return base.maxHoleHeight * 0.95f;
		}
	}

	// Token: 0x17001B9D RID: 7069
	// (get) Token: 0x0600B204 RID: 45572 RVA: 0x001EE231 File Offset: 0x001EC431
	public IClimbSettings Settings
	{
		get
		{
			return this.IclimbSettings_0;
		}
	}

	// Token: 0x0600B205 RID: 45573 RVA: 0x001EE239 File Offset: 0x001EC439
	public GClass2673(GInterface304 model, Transform gridRoot, IClimbSettings settings) : base(model, gridRoot)
	{
		this.IclimbSettings_0 = settings;
	}

	// Token: 0x0600B206 RID: 45574 RVA: 0x00518574 File Offset: 0x00516774
	public override bool CanMove()
	{
		if (!this.IclimbSettings_0.IsActive)
		{
			return false;
		}
		float mainObstacleHeight = this.Ginterface304_0.ObstacleCalculatorModel.MainObstacleHeight;
		float mainObstacleLength = this.Ginterface304_0.ObstacleCalculatorModel.MainObstacleLength;
		float distanceToMainObstacle = this.Ginterface304_0.ObstacleCalculatorModel.DistanceToMainObstacle;
		return this.method_3(mainObstacleHeight, mainObstacleLength, distanceToMainObstacle);
	}

	// Token: 0x0600B207 RID: 45575 RVA: 0x005185CC File Offset: 0x005167CC
	public override bool CanMoveAutomaticly()
	{
		float mainObstacleHeight = this.Ginterface304_0.ObstacleCalculatorModel.MainObstacleHeight;
		float mainObstacleLength = this.Ginterface304_0.ObstacleCalculatorModel.MainObstacleLength;
		float distanceToMainObstacle = this.Ginterface304_0.ObstacleCalculatorModel.DistanceToMainObstacle;
		return this.method_2(mainObstacleHeight, mainObstacleLength, distanceToMainObstacle);
	}

	// Token: 0x0600B208 RID: 45576 RVA: 0x00518618 File Offset: 0x00516818
	public bool method_2(float height, float length, float distance)
	{
		if (this.IclimbSettings_0.AutoMoveRestrictions == null)
		{
			return false;
		}
		bool flag = height >= this.IclimbSettings_0.AutoMoveRestrictions.MinHeight && height <= this.IclimbSettings_0.AutoMoveRestrictions.MaxHeight;
		bool flag2 = length >= this.IclimbSettings_0.AutoMoveRestrictions.MinLength && length <= this.IclimbSettings_0.AutoMoveRestrictions.MaxLength;
		bool flag3 = this.IclimbSettings_0.AutoMoveRestrictions.MinDistantToInteract >= distance;
		bool flag4 = base.method_1();
		bool flag5 = base.method_0();
		return flag && flag2 && flag3 && flag4 && flag5;
	}

	// Token: 0x0600B209 RID: 45577 RVA: 0x005186BC File Offset: 0x005168BC
	public bool method_3(float height, float length, float distance)
	{
		if (this.IclimbSettings_0.MoveRestrictions == null)
		{
			return false;
		}
		bool flag = height >= this.IclimbSettings_0.MoveRestrictions.MinHeight && height <= this.IclimbSettings_0.MoveRestrictions.MaxHeight;
		bool flag2 = length >= this.IclimbSettings_0.MoveRestrictions.MinLength && length <= this.IclimbSettings_0.MoveRestrictions.MaxLength;
		bool flag3 = this.IclimbSettings_0.MoveRestrictions.MinDistantToInteract >= distance;
		bool flag4 = base.method_1();
		bool flag5 = base.method_0();
		return flag && flag2 && flag3 && flag4 && flag5;
	}

	// Token: 0x04008FCE RID: 36814
	[NonSerialized]
	public IClimbSettings IclimbSettings_0;
}
