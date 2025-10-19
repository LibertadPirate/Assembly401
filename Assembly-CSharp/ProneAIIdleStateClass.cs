using System;
using EFT;
using UnityEngine;

// Token: 0x02001156 RID: 4438
public class ProneAIIdleStateClass : ProneIdleStateClass
{
	// Token: 0x06008C53 RID: 35923 RVA: 0x001D5E28 File Offset: 0x001D4028
	public ProneAIIdleStateClass(MovementContext movementContext) : base(movementContext)
	{
	}

	// Token: 0x06008C54 RID: 35924 RVA: 0x001D5E31 File Offset: 0x001D4031
	public override void Rotate(Vector2 deltaRotation, bool ignoreClamp = false)
	{
		if (!ignoreClamp)
		{
			deltaRotation = base.ClampRotation(deltaRotation);
		}
		this.MovementContext.Rotation += deltaRotation;
	}
}
