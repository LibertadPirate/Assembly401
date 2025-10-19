using System;
using EFT;
using UnityEngine;

// Token: 0x02000634 RID: 1588
public class ProneAIMoveStateClass : ProneMoveStateClass
{
	// Token: 0x0600358E RID: 13710 RVA: 0x0019A831 File Offset: 0x00198A31
	public ProneAIMoveStateClass(MovementContext movementContext) : base(movementContext)
	{
	}

	// Token: 0x0600358F RID: 13711 RVA: 0x0019A83A File Offset: 0x00198A3A
	public override void LimitMotion(ref Vector3 motion, float deltaTime)
	{
		this.MovementContext.LimitMotionXZ(ref motion, deltaTime, 0.0001f);
	}

	// Token: 0x06003590 RID: 13712 RVA: 0x0019A84E File Offset: 0x00198A4E
	public override void Rotate(Vector2 deltaRotation, bool ignoreClamp = false)
	{
		if (!ignoreClamp)
		{
			deltaRotation = base.ClampRotation(deltaRotation);
		}
		this.MovementContext.Rotation += deltaRotation;
	}
}
