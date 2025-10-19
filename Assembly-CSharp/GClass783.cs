using System;
using EFT;
using UnityEngine;

// Token: 0x02000646 RID: 1606
public class GClass783 : GClass782
{
	// Token: 0x170008D7 RID: 2263
	// (get) Token: 0x06003609 RID: 13833 RVA: 0x0019ABAA File Offset: 0x00198DAA
	public override float _distanceRaycast
	{
		get
		{
			return 0.3f;
		}
	}

	// Token: 0x170008D8 RID: 2264
	// (get) Token: 0x0600360A RID: 13834 RVA: 0x0019ABB1 File Offset: 0x00198DB1
	public override bool ShouldStickToGround
	{
		get
		{
			return false;
		}
	}

	// Token: 0x170008D9 RID: 2265
	// (get) Token: 0x0600360B RID: 13835 RVA: 0x0019ABB4 File Offset: 0x00198DB4
	public override bool UseAsyncMoveValidation
	{
		get
		{
			return false;
		}
	}

	// Token: 0x0600360C RID: 13836 RVA: 0x0019ABB7 File Offset: 0x00198DB7
	public GClass783(bool performMovementValidation, CapsuleCollider collider, Rigidbody rigidbody, IPlayer player, float skinWidth, LayerMask collisionMask) : base(performMovementValidation, collider, rigidbody, player, skinWidth, collisionMask)
	{
	}

	// Token: 0x0600360D RID: 13837 RVA: 0x003449AC File Offset: 0x00342BAC
	public override CollisionFlags Move(Vector3 motion, float deltaTime)
	{
		float num = Vector3.Dot(motion, this.Vector3_3);
		if (num > 0f)
		{
			motion = this.Vector3_3 * num;
		}
		else
		{
			motion = Vector3.zero;
		}
		return base.Move(motion, deltaTime);
	}

	// Token: 0x0600360E RID: 13838 RVA: 0x0019ABC8 File Offset: 0x00198DC8
	public override void SetSteerDirection(Vector3 steerDirection)
	{
		base.SetSteerDirection(steerDirection);
		this.Vector3_3 = steerDirection;
	}

	// Token: 0x04002AD2 RID: 10962
	[NonSerialized]
	public Vector3 Vector3_3;

	// Token: 0x04002AD3 RID: 10963
	[NonSerialized]
	public const float Float_4 = 0.3f;
}
