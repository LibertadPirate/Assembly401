using System;
using EFT;
using JetBrains.Annotations;
using UnityEngine;

// Token: 0x02000636 RID: 1590
public class Transit2ProneStateClass : IdleStateClass
{
	// Token: 0x06003599 RID: 13721 RVA: 0x0019A8E8 File Offset: 0x00198AE8
	public Transit2ProneStateClass(MovementContext movementContext) : base(movementContext)
	{
	}

	// Token: 0x0600359A RID: 13722 RVA: 0x003436E8 File Offset: 0x003418E8
	public override void Enter(bool isFromSameState)
	{
		base.Enter(isFromSameState);
		if (isFromSameState)
		{
			return;
		}
		this.Float_1 = 0f;
		this.MovementContext.PlayerAnimatorTransitionSpeed = this.MovementContext.TransitionSpeed;
		this.MovementContext.TrunkRotationLimit = 25f;
		this.MovementContext.SetPitchSmoothly(Player.PlayerMovementConstantsClass.PRONE_POSE_ROTATION_PITCH_RANGE);
		this.MovementContext.GrounderSetActive(false);
		this.MovementContext.AdjustCharacterController(true);
		this.MovementContext.SetPOMCollider(PlayerOverlapManager.EExtrusionCollider.Prone);
		this.MovementContext.LeftStanceController.DisableLeftStanceAnimFromBodyAction();
	}

	// Token: 0x0600359B RID: 13723 RVA: 0x00343778 File Offset: 0x00341978
	public override void ManualAnimatorMoveUpdate(float deltaTime)
	{
		this.ProcessRotation(deltaTime);
		this.ProcessAnimatorMovement(deltaTime);
		this.MovementContext.AlignToSurface(deltaTime, null);
	}

	// Token: 0x0600359C RID: 13724 RVA: 0x0019A8F1 File Offset: 0x00198AF1
	public override void Pickup(bool enabled, [CanBeNull] Action action)
	{
	}

	// Token: 0x0600359D RID: 13725 RVA: 0x0019A8F3 File Offset: 0x00198AF3
	public override void Jump()
	{
	}

	// Token: 0x0600359E RID: 13726 RVA: 0x003437A8 File Offset: 0x003419A8
	public override void ProcessAnimatorMovement(float deltaTime)
	{
		Vector3 vector = this.MovementContext.PlayerAnimatorDeltaPosition;
		this.ApplyGravity(ref vector, deltaTime);
		Vector3 forwardProjectionOnSurface = this.MovementContext.ForwardProjectionOnSurface;
		if (this.MovementContext.OverlapOrHasNoGround(0.75f, new Vector3?(forwardProjectionOnSurface), 0f, 4f, 0.2f))
		{
			this.MovementContext.RestorePreviousYaw();
			Vector3 vector2 = this.MovementContext.InverseTransformVector(vector);
			this.Float_1 = Mathf.Lerp(this.Float_1, Mathf.Max(0.01f, this.MovementContext.GetPenetrationDepth(new Vector3?(forwardProjectionOnSurface), 0.35f)), deltaTime * 10f);
			vector2.z = -this.Float_1;
			vector = this.MovementContext.TransformVector(vector2);
		}
		else if (this.MovementContext.OverlapOrHasNoGround(0.75f, new Vector3?(-forwardProjectionOnSurface), 0.25f, 4f, 0.15f))
		{
			this.MovementContext.RestorePreviousYaw();
			Vector3 vector3 = this.MovementContext.InverseTransformVector(vector);
			this.Float_1 = Mathf.Lerp(this.Float_1, Mathf.Max(0.01f, this.MovementContext.GetPenetrationDepth(new Vector3?(-forwardProjectionOnSurface), 0.4f)), deltaTime * 7f);
			vector3.z = this.Float_1;
			vector = this.MovementContext.TransformVector(vector3);
		}
		this.MovementContext.ApplyMotion(vector, deltaTime);
		this.MovementContext.ApplyRotation(this.MovementContext.TransformRotation * this.MovementContext.AnimatorDeltaRotation);
	}

	// Token: 0x04002985 RID: 10629
	[NonSerialized]
	public float Float_1;
}
