using System;
using EFT;
using UnityEngine;

// Token: 0x02000635 RID: 1589
public class SideStepStateClass : IdleStateClass
{
	// Token: 0x06003591 RID: 13713 RVA: 0x0019A87F File Offset: 0x00198A7F
	public SideStepStateClass(MovementContext movementContext) : base(movementContext)
	{
	}

	// Token: 0x06003592 RID: 13714 RVA: 0x003434E4 File Offset: 0x003416E4
	public override void Enter(bool isFromSameState)
	{
		base.Enter(isFromSameState);
		if (!isFromSameState)
		{
			float num = this.MovementContext.Yaw - this.MovementContext.HandsToBodyAngle;
			Vector2 yawLimit = new Vector2(num - this.MovementContext.TrunkRotationLimit + 1f, num + this.MovementContext.TrunkRotationLimit - 1f);
			this.MovementContext.SetRotationLimit(yawLimit, Player.PlayerMovementConstantsClass.STAND_POSE_ROTATION_PITCH_RANGE);
		}
		this.Float_2 = 0f;
		this.Float_1 = 0f;
		this.Float_3 = (float)((this.AdditionalDirectionInfo == EMovementDirection.Left) ? -1 : 1);
		this.MovementContext.SetTilt(0f, false);
		switch (this.Type)
		{
		case EStateType.None:
		case EStateType.Out:
			this.MovementContext.SetSidestep(this.Float_3);
			return;
		case EStateType.In:
			this.MovementContext.SetSidestep(0f);
			return;
		default:
			return;
		}
	}

	// Token: 0x06003593 RID: 13715 RVA: 0x0019A888 File Offset: 0x00198A88
	public override void ReEnter()
	{
		base.ReEnter();
		this.Float_2 = 0f;
		this.Float_1 = 0f;
		this.Float_3 = (float)((this.AdditionalDirectionInfo == EMovementDirection.Left) ? -1 : 1);
	}

	// Token: 0x06003594 RID: 13716 RVA: 0x003435C8 File Offset: 0x003417C8
	public override void Exit(bool toSameState)
	{
		if (!toSameState)
		{
			this.MovementContext.SetRotationLimit(Player.PlayerMovementConstantsClass.FULL_YAW_RANGE, Player.PlayerMovementConstantsClass.STAND_POSE_ROTATION_PITCH_RANGE);
			base.SetStep(0);
		}
		EStateType type = this.Type;
		if (type != EStateType.In)
		{
			if (type == EStateType.Out)
			{
				this.MovementContext.SetSidestep(this.Float_2);
			}
		}
		else
		{
			this.MovementContext.SetSidestep(toSameState ? this.Float_3 : this.Float_2);
		}
		base.Exit(toSameState);
	}

	// Token: 0x06003595 RID: 13717 RVA: 0x0034363C File Offset: 0x0034183C
	public override void ManualAnimatorMoveUpdate(float deltaTime)
	{
		base.ManualAnimatorMoveUpdate(deltaTime);
		base.method_0(deltaTime);
		switch (this.Type)
		{
		case EStateType.None:
			this.MovementContext.SetSidestep(this.Float_3);
			break;
		case EStateType.In:
			this.MovementContext.SetSidestep(Mathf.Lerp(this.Float_2, this.Float_3, this.Float_1 / this.StateLength));
			break;
		case EStateType.Out:
			this.MovementContext.SetSidestep(Mathf.Lerp(this.Float_3, this.Float_2, this.Float_1 / this.StateLength));
			break;
		}
		this.Float_1 += deltaTime;
	}

	// Token: 0x06003596 RID: 13718 RVA: 0x0019A8BA File Offset: 0x00198ABA
	public override void SetTilt(float tilt)
	{
	}

	// Token: 0x06003597 RID: 13719 RVA: 0x0019A8BC File Offset: 0x00198ABC
	public override void SetStep(int step)
	{
		if (this.Type == EStateType.Out)
		{
			return;
		}
		base.SetStep(step);
	}

	// Token: 0x06003598 RID: 13720 RVA: 0x0019A8CF File Offset: 0x00198ACF
	public override void Jump()
	{
		this.SetStep(0);
		this.MovementContext.SetSidestep(0f);
	}

	// Token: 0x04002982 RID: 10626
	[NonSerialized]
	public float Float_1;

	// Token: 0x04002983 RID: 10627
	[NonSerialized]
	public float Float_2;

	// Token: 0x04002984 RID: 10628
	[NonSerialized]
	public float Float_3;
}
