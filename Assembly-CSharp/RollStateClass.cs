using System;
using EFT;
using UnityEngine;

// Token: 0x02001157 RID: 4439
public class RollStateClass : ProneIdleStateClass
{
	// Token: 0x06008C55 RID: 35925 RVA: 0x001D5E62 File Offset: 0x001D4062
	public RollStateClass(MovementContext movementContext) : base(movementContext)
	{
	}

	// Token: 0x06008C56 RID: 35926 RVA: 0x0049F758 File Offset: 0x0049D958
	public override void Enter(bool isFromSameState)
	{
		base.Enter(isFromSameState);
		if (!isFromSameState)
		{
			this.Float_7 = 0f;
			this.Float_6 = this.MovementContext.Yaw;
			Vector2 yawLimit = new Vector2(this.Float_6 - this.MovementContext.TrunkRotationLimit + 1f, this.Float_6 + this.MovementContext.TrunkRotationLimit - 1f);
			this.MovementContext.SetYawLimit(yawLimit);
			this.MovementContext.SetPitchSmoothly(Player.PlayerMovementConstantsClass.ROLL_POSE_ROTATION_PITCH_RANGE);
			this.Float_5 = this.MovementContext.TransformRotation.eulerAngles.y;
			this.MovementContext.PlayerAnimatorEnableInert(false);
			this.MovementContext.SetPOMCollider(PlayerOverlapManager.EExtrusionCollider.Prone);
			this.method_3();
		}
	}

	// Token: 0x06008C57 RID: 35927 RVA: 0x001D5E6B File Offset: 0x001D406B
	public override void ReEnter()
	{
		base.ReEnter();
		this.method_3();
	}

	// Token: 0x06008C58 RID: 35928 RVA: 0x0049F820 File Offset: 0x0049DA20
	public override void Exit(bool toSameState)
	{
		if (!toSameState)
		{
			this.MovementContext.SetRotationLimit(Player.PlayerMovementConstantsClass.FULL_YAW_RANGE, Player.PlayerMovementConstantsClass.PRONE_POSE_ROTATION_PITCH_RANGE);
			base.SetStep(0);
			this.MovementContext.SetPOMCollider(PlayerOverlapManager.EExtrusionCollider.Default);
		}
		if (!this.MovementContext.IsInPronePose)
		{
			this.MovementContext.LeftStanceController.SetAnimatorLeftStanceToCacheFromBodyAction(false);
		}
		this.Bool_3 = false;
		base.Exit(toSameState);
	}

	// Token: 0x06008C59 RID: 35929 RVA: 0x0049F884 File Offset: 0x0049DA84
	public void method_1(float deltaTime)
	{
		this.Float_5 = Mathf.LerpAngle(this.Float_5, this.Float_6, 5f * deltaTime);
		this.MovementContext.ApplyRotation(Quaternion.AngleAxis(this.Float_5, Vector3.up) * this.MovementContext.AnimatorDeltaRotation);
	}

	// Token: 0x06008C5A RID: 35930 RVA: 0x0049F8DC File Offset: 0x0049DADC
	public virtual void UpdateYawLimit()
	{
		this.Float_7 = Mathf.Max(this.Float_7, this.NormalizedTime);
		if (this.MovementContext.OverlapDepth > 0.05f)
		{
			float x = this.MovementContext.Rotation.x;
			Vector2 rotation = new Vector2(Mathf.SmoothDampAngle(x, this.Float_6, ref this.Vector2_0.x, 0.25f), this.MovementContext.Rotation.y);
			this.MovementContext.Rotation = rotation;
			if (this.Float_7 > 0.85f)
			{
				if (x < this.Float_6)
				{
					Vector2 yawLimit = new Vector2(x + 0.1f, this.MovementContext.YawLimit.y);
					this.MovementContext.SetYawLimit(yawLimit);
					return;
				}
				Vector2 yawLimit2 = new Vector2(this.MovementContext.YawLimit.x, x - 0.1f);
				this.MovementContext.SetYawLimit(yawLimit2);
			}
		}
	}

	// Token: 0x06008C5B RID: 35931 RVA: 0x001D5E79 File Offset: 0x001D4079
	public override void Rotate(Vector2 deltaRotation, bool ignoreClamp = false)
	{
		if (!ignoreClamp)
		{
			deltaRotation = base.ClampRotation(deltaRotation);
		}
		this.MovementContext.Rotation += deltaRotation;
	}

	// Token: 0x06008C5C RID: 35932 RVA: 0x001D5EAA File Offset: 0x001D40AA
	public override void ManualAnimatorMoveUpdate(float deltaTime)
	{
		base.ManualAnimatorMoveUpdate(deltaTime);
		base.method_0(deltaTime);
		this.method_2();
	}

	// Token: 0x06008C5D RID: 35933 RVA: 0x0049F9D0 File Offset: 0x0049DBD0
	public void method_2()
	{
		if (this.Bool_3)
		{
			return;
		}
		if (this.Type == EStateType.Out && this.NormalizedTime > 0.5f && this.NormalizedTime < 0.8f)
		{
			if (!this.MovementContext.IsInPronePose)
			{
				this.MovementContext.LeftStanceController.SetAnimatorLeftStanceToCacheFromBodyAction(false);
			}
			this.Bool_3 = true;
		}
	}

	// Token: 0x06008C5E RID: 35934 RVA: 0x001D5EC0 File Offset: 0x001D40C0
	public void method_3()
	{
		this.Bool_3 = false;
		if (this.Type == EStateType.In)
		{
			this.MovementContext.LeftStanceController.DisableLeftStanceAnimFromBodyAction();
		}
	}

	// Token: 0x06008C5F RID: 35935 RVA: 0x0049FA30 File Offset: 0x0049DC30
	public override void ProcessAnimatorMovement(float deltaTime)
	{
		this.UpdateYawLimit();
		Vector3 playerAnimatorDeltaPosition = this.MovementContext.PlayerAnimatorDeltaPosition;
		this.ApplyGravity(ref playerAnimatorDeltaPosition, deltaTime);
		this.LimitMotion(ref playerAnimatorDeltaPosition, deltaTime);
		this.MovementContext.ApplyMotion(playerAnimatorDeltaPosition, deltaTime);
		this.method_1(deltaTime);
	}

	// Token: 0x06008C60 RID: 35936 RVA: 0x001D5EE2 File Offset: 0x001D40E2
	public override void SetTilt(float tilt)
	{
	}

	// Token: 0x06008C61 RID: 35937 RVA: 0x0049FA78 File Offset: 0x0049DC78
	public override void SetStep(int step)
	{
		if (this.Type == EStateType.Out)
		{
			return;
		}
		if (step != 0 && this.MovementContext.CanRoll(step))
		{
			this.MovementContext.Step = step;
			return;
		}
		if (this.MovementContext.Step < 0 && !this.MovementContext.IsInPronePose)
		{
			this.MovementContext.LeftStanceController.SetAnimatorLeftStanceToCacheFromBodyAction(false);
		}
		this.MovementContext.Step = 0;
	}

	// Token: 0x06008C62 RID: 35938 RVA: 0x001D5EE4 File Offset: 0x001D40E4
	public override void Jump()
	{
		this.SetStep(0);
	}

	// Token: 0x040073E8 RID: 29672
	[NonSerialized]
	public const float Float_3 = 0.5f;

	// Token: 0x040073E9 RID: 29673
	[NonSerialized]
	public const float Float_4 = 0.8f;

	// Token: 0x040073EA RID: 29674
	[NonSerialized]
	public float Float_5;

	// Token: 0x040073EB RID: 29675
	[NonSerialized]
	public float Float_6;

	// Token: 0x040073EC RID: 29676
	[NonSerialized]
	public float Float_7;

	// Token: 0x040073ED RID: 29677
	[NonSerialized]
	public bool Bool_3;

	// Token: 0x040073EE RID: 29678
	[NonSerialized]
	public Vector2 Vector2_0;
}
