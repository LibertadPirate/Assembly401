using System;
using Comfort.Common;
using EFT;
using UnityEngine;

// Token: 0x02001146 RID: 4422
public class JumpLandingStateClass : MovementState
{
	// Token: 0x060089EA RID: 35306 RVA: 0x001D40B1 File Offset: 0x001D22B1
	public JumpLandingStateClass(MovementContext movementContext) : base(movementContext)
	{
	}

	// Token: 0x060089EB RID: 35307 RVA: 0x00497C94 File Offset: 0x00495E94
	public override void Enter(bool isFromSameState)
	{
		base.Enter(isFromSameState);
		this.Float_1 = 0f;
		this.Bool_0 = false;
		this.Vector2_0 = Vector2.zero;
		this.Float_2 = Singleton<BackendConfigSettingsClass>.Instance.Inertia.MaxTimeWithoutInput.Evaluate(this.MovementContext.Inertia) / 2f;
	}

	// Token: 0x060089EC RID: 35308 RVA: 0x00497CF0 File Offset: 0x00495EF0
	public override void ManualAnimatorMoveUpdate(float deltaTime)
	{
		if (this.Float_1 > this.Float_2)
		{
			this.Bool_0 = true;
		}
		if (this.Vector2_0.IsZero())
		{
			this.Float_1 += deltaTime;
			if (this.MovementContext.SmoothedCharacterMovementSpeed > 0.35f)
			{
				this.MovementContext.SmoothedCharacterMovementSpeed = Mathf.Lerp(this.MovementContext.SmoothedCharacterMovementSpeed, 0.35f, Singleton<BackendConfigSettingsClass>.Instance.Inertia.SuddenChangesSmoothness * deltaTime);
			}
		}
		this.ProcessRotation(deltaTime);
		if (!this.Bool_0)
		{
			this.ProcessAnimatorMovement(deltaTime);
		}
	}

	// Token: 0x060089ED RID: 35309 RVA: 0x001D40BA File Offset: 0x001D22BA
	public override void Move(Vector2 direction)
	{
		base.Move(direction);
		this.Vector2_0 = direction;
	}

	// Token: 0x040072A7 RID: 29351
	[NonSerialized]
	public const float Float_0 = 0.35f;

	// Token: 0x040072A8 RID: 29352
	[NonSerialized]
	public Vector2 Vector2_0;

	// Token: 0x040072A9 RID: 29353
	[NonSerialized]
	public float Float_1;

	// Token: 0x040072AA RID: 29354
	[NonSerialized]
	public float Float_2;

	// Token: 0x040072AB RID: 29355
	[NonSerialized]
	public bool Bool_0;
}
