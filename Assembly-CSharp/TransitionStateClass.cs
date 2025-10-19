using System;
using EFT;
using UnityEngine;

// Token: 0x0200115C RID: 4444
public class TransitionStateClass : MovementState
{
	// Token: 0x06008C83 RID: 35971 RVA: 0x001D60CD File Offset: 0x001D42CD
	public TransitionStateClass(MovementContext movementContext) : base(movementContext)
	{
	}

	// Token: 0x06008C84 RID: 35972 RVA: 0x004A00A4 File Offset: 0x0049E2A4
	public override void Enter(bool isFromSameState)
	{
		base.Enter(isFromSameState);
		this.MovementContext.UpdateStateValues(ref this.StateSensitivity, ref this.RotationSpeedClamp);
		this.MovementContext.PlayerAnimatorEnableSprint(false, false);
		this.MovementContext.SetTilt(0f, false);
		this.Float_0 = this.MovementContext.TransformRotation.eulerAngles.y;
	}

	// Token: 0x06008C85 RID: 35973 RVA: 0x001D60D6 File Offset: 0x001D42D6
	public override void ManualAnimatorMoveUpdate(float deltaTime)
	{
		this.method_0(deltaTime);
		this.ProcessAnimatorMovement(deltaTime);
	}

	// Token: 0x06008C86 RID: 35974 RVA: 0x004A010C File Offset: 0x0049E30C
	public void method_0(float deltaTime)
	{
		base.UpdateRotationSpeed(deltaTime);
		float f = Mathf.DeltaAngle(this.MovementContext.Yaw, this.Float_0);
		float num = Mathf.InverseLerp(10f, 45f, Mathf.Abs(f)) + 1f;
		this.Float_0 = Mathf.LerpAngle(this.Float_0, this.MovementContext.Yaw, EFTHardSettings.Instance.TRANSFORM_ROTATION_LERP_SPEED * deltaTime * num);
		this.MovementContext.ApplyRotation(Quaternion.AngleAxis(this.Float_0, Vector3.up) * this.MovementContext.AnimatorDeltaRotation);
	}

	// Token: 0x06008C87 RID: 35975 RVA: 0x001D60E6 File Offset: 0x001D42E6
	public override void SetTilt(float tilt)
	{
	}

	// Token: 0x06008C88 RID: 35976 RVA: 0x004A01A8 File Offset: 0x0049E3A8
	public override void BlendMotion(ref Vector3 motion, float deltaTime)
	{
		motion = Vector3.Lerp(motion, this.MovementContext.LastBlendMotionDelta * deltaTime, this.MovementContext.InertiaSettings.SprintTransitionMotionPreservation.Evaluate(this.MovementContext.Inertia));
	}

	// Token: 0x040073FC RID: 29692
	[NonSerialized]
	public float Float_0;
}
