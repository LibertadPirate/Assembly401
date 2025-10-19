using System;
using Comfort.Common;
using EFT;
using UnityEngine;

// Token: 0x02001670 RID: 5744
public class MoveZombieStateClass : MovementState
{
	// Token: 0x0600B632 RID: 46642 RVA: 0x001F00C3 File Offset: 0x001EE2C3
	public MoveZombieStateClass(MovementContext movementContext) : base(movementContext)
	{
	}

	// Token: 0x0600B633 RID: 46643 RVA: 0x005212C0 File Offset: 0x0051F4C0
	public override void Enter(bool isFromSameState)
	{
		base.Enter(isFromSameState);
		if (!isFromSameState)
		{
			this.Float_0 = 0f;
		}
		this.Float_1 = this.MovementContext.TransformRotation.eulerAngles.y;
	}

	// Token: 0x0600B634 RID: 46644 RVA: 0x00521300 File Offset: 0x0051F500
	public override void ManualAnimatorMoveUpdate(float deltaTime)
	{
		if (base.Direction != Vector2.zero)
		{
			base.Direction = Vector2.zero;
			this.Float_0 = 0f;
		}
		this.Float_0 += deltaTime;
		if (this.HasNoInputForLongTime() || this.MovementContext.InteractionInfo.WorldInteractiveObject != null || !this.MovementContext.CanWalk)
		{
			this.MovementContext.PlayerAnimatorEnableInert(false);
		}
		this.UpdateRotationAndPosition(deltaTime);
	}

	// Token: 0x0600B635 RID: 46645 RVA: 0x001F00CC File Offset: 0x001EE2CC
	public virtual void UpdateRotationAndPosition(float deltaTime)
	{
		this.method_0(deltaTime);
		this.UpdatePosition(deltaTime);
	}

	// Token: 0x0600B636 RID: 46646 RVA: 0x00521384 File Offset: 0x0051F584
	public void method_0(float deltaTime)
	{
		base.UpdateRotationSpeed(deltaTime);
		float f = Mathf.DeltaAngle(this.MovementContext.Yaw, this.Float_1);
		float num = Mathf.InverseLerp(10f, 45f, Mathf.Abs(f)) + 1f;
		this.Float_1 = Mathf.LerpAngle(this.Float_1, this.MovementContext.Yaw, EFTHardSettings.Instance.TRANSFORM_ROTATION_LERP_SPEED * deltaTime * num);
		this.MovementContext.ApplyRotation(Quaternion.AngleAxis(this.Float_1, Vector3.up) * this.MovementContext.AnimatorDeltaRotation);
	}

	// Token: 0x0600B637 RID: 46647 RVA: 0x00521420 File Offset: 0x0051F620
	public virtual void UpdatePosition(float deltaTime)
	{
		Vector3 playerAnimatorDeltaPosition = this.MovementContext.PlayerAnimatorDeltaPosition;
		this.ApplyMotion(ref playerAnimatorDeltaPosition, deltaTime);
	}

	// Token: 0x0600B638 RID: 46648 RVA: 0x001F00DC File Offset: 0x001EE2DC
	public virtual bool HasNoInputForLongTime()
	{
		return this.Float_0 > Singleton<BackendConfigSettingsClass>.Instance.Inertia.MaxTimeWithoutInput.Evaluate(this.MovementContext.Inertia);
	}

	// Token: 0x0600B639 RID: 46649 RVA: 0x001F0105 File Offset: 0x001EE305
	public override void Move(Vector2 direction)
	{
		base.Direction = ((direction.y > 0f) ? direction : Vector2.zero);
	}

	// Token: 0x0600B63A RID: 46650 RVA: 0x001F0122 File Offset: 0x001EE322
	public override void ChangeSpeed(float speedDelta)
	{
	}

	// Token: 0x04009273 RID: 37491
	[NonSerialized]
	public float Float_0;

	// Token: 0x04009274 RID: 37492
	[NonSerialized]
	public float Float_1;
}
