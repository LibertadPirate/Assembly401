using System;
using EFT;
using EFT.Interactive;
using UnityEngine;

// Token: 0x0200062D RID: 1581
public class ApproachStateClass : MovementState
{
	// Token: 0x0600354F RID: 13647 RVA: 0x00342958 File Offset: 0x00340B58
	public ApproachStateClass(MovementContext movementContext) : base(movementContext)
	{
	}

	// Token: 0x170008A1 RID: 2209
	// (get) Token: 0x06003550 RID: 13648 RVA: 0x0019A4BE File Offset: 0x001986BE
	public bool ApproachDone
	{
		get
		{
			return this.Float_0 > this.Float_2;
		}
	}

	// Token: 0x170008A2 RID: 2210
	// (get) Token: 0x06003551 RID: 13649 RVA: 0x0019A4CE File Offset: 0x001986CE
	public float ApproachProgress
	{
		get
		{
			return this.Float_0 / this.Float_2;
		}
	}

	// Token: 0x06003552 RID: 13650 RVA: 0x003429E8 File Offset: 0x00340BE8
	public override void Enter(bool isFromSameState)
	{
		this.MovementContext.StateLocksInventory = true;
		this.MovementContext.SetTilt(0f, false);
		this.MovementContext.SetBlindFire(0);
		base.Enter(isFromSameState);
		this.Bool_3 = false;
		this.MovementContext.IsInPronePose = false;
		this.Float_1 = Time.time;
		WorldInteractiveObject.GStruct436 interactionParameters = this.MovementContext.InteractionParameters;
		this.Vector3_0 = interactionParameters.InteractionPosition;
		this.Vector3_1 = interactionParameters.ViewTarget;
		this.Bool_0 = interactionParameters.Snap;
		this.Vector2_0 = this.MovementContext.Rotation;
		this.Vector3_2 = this.MovementContext.TransformPosition;
		this.Float_4 = this.MovementContext.PoseLevel;
		this.Float_3 = this.MovementContext.TransformRotation.eulerAngles.y;
		if (interactionParameters.RotationMode == WorldInteractiveObject.ERotationInterpolationMode.ViewTarget)
		{
			this.Bool_1 = (this.Vector3_1.y > this.MovementContext.RibcagePosition().y);
			if (interactionParameters.BlockChangePosLevel)
			{
				this.Bool_1 = false;
			}
			if (!this.Bool_1)
			{
				float num = (interactionParameters.Grip == null) ? (this.MovementContext.RibcagePosition().y - this.Vector3_1.y) : (this.MovementContext.RibcagePosition().y - interactionParameters.Grip.transform.position.y);
				this.Bool_2 = (num > 0.65f);
			}
		}
		else
		{
			this.Bool_2 = interactionParameters.Sit;
		}
		if (interactionParameters.BlockChangePosLevel)
		{
			this.Bool_2 = false;
		}
		if (this.Bool_0)
		{
			float num2 = Vector3.Distance(this.MovementContext.TransformPosition, this.Vector3_0);
			this.Float_2 = num2 / this.ApproachSpeed.Evaluate(this.MovementContext.Overweight);
			switch (interactionParameters.RotationMode)
			{
			case WorldInteractiveObject.ERotationInterpolationMode.ViewTarget:
				this.Vector2_1 = this.MovementContext.CalculateLookAtDirection(this.Vector3_1, this.Vector3_0, this.Bool_1 ? 1.5f : (this.Bool_2 ? 1.2f : 0f));
				break;
			case WorldInteractiveObject.ERotationInterpolationMode.ViewTargetWithZeroPitch:
				this.Vector2_1 = this.MovementContext.CalculateLookAtDirection(this.Vector3_1, this.Vector3_0, this.Bool_1 ? 1.5f : (this.Bool_2 ? 1.2f : 0f));
				this.Vector2_1.y = 0f;
				break;
			case WorldInteractiveObject.ERotationInterpolationMode.ViewTargetAsOrientation:
				this.Vector2_1 = new Vector2(interactionParameters.ViewTarget.x, interactionParameters.ViewTarget.y);
				break;
			default:
				throw new ArgumentOutOfRangeException();
			}
			this.Vector2_1 = this.MovementContext.ClampRotation(this.Vector2_1);
			float num3 = Mathf.Abs(Mathf.DeltaAngle(this.Vector2_1.x, this.MovementContext.Rotation.x));
			float num4 = Mathf.Abs(Mathf.DeltaAngle(this.Vector2_1.y, this.MovementContext.Rotation.y));
			if (num3 / this.ApproachAngularSpeed > this.Float_2)
			{
				this.Float_2 = num3 / this.ApproachAngularSpeed;
			}
			if (num4 / this.ApproachAngularSpeed > this.Float_2)
			{
				this.Float_2 = num4 / this.ApproachAngularSpeed;
			}
			this.Float_2 = Mathf.Min(this.Float_2, 1.5f);
		}
		else
		{
			this.MovementContext.PlayerAnimatorSetApproached(true);
			this.Bool_3 = true;
		}
		if (this.Bool_3)
		{
			return;
		}
		if (this.Bool_1 || this.Bool_2)
		{
			this.MovementContext.LevelOnApproachStart = this.MovementContext.PoseLevel;
		}
		this.Float_0 = 0f;
	}

	// Token: 0x06003553 RID: 13651 RVA: 0x00342DA8 File Offset: 0x00340FA8
	public void method_0(float stateTime, float dt)
	{
		float t = (this.Float_2 > 0f) ? Mathf.Clamp01(this.ApproachCurve.Evaluate(stateTime / this.Float_2)) : 1f;
		this.MovementContext.ApplyRotation(Quaternion.Euler(0f, Mathf.LerpAngle(this.Float_3, this.Vector2_1.x, t), 0f));
		if (this.Bool_1)
		{
			this.MovementContext.SetPoseLevel(Mathf.Lerp(this.Float_4, 1f, t), true);
		}
		else if (this.Bool_2)
		{
			this.MovementContext.SetPoseLevel(Mathf.Lerp(this.Float_4, 0f, t), true);
		}
		Vector2 rotation = new Vector2(Mathf.LerpAngle(this.Vector2_0.x, this.Vector2_1.x, t), Mathf.LerpAngle(this.Vector2_0.y, this.Vector2_1.y, t));
		this.MovementContext.Rotation = rotation;
		Vector3 motion = Vector3.Lerp(this.Vector3_2, this.Vector3_0, t) - this.MovementContext.TransformPosition;
		if (motion.sqrMagnitude > 0f)
		{
			this.MovementContext.ApplyApproachMotion(motion, dt);
		}
		this.Vector3_3 = Vector3.Lerp(this.Vector3_3, this.MovementContext.InverseTransformVector(motion.normalized), 0.1f);
		this.MovementContext.MovementDirection = new Vector2(this.Vector3_3.x, this.Vector3_3.z);
		this.MovementContext.LeftStanceController.DisableLeftStanceAnimFromBodyAction();
	}

	// Token: 0x06003554 RID: 13652 RVA: 0x0019A4DD File Offset: 0x001986DD
	public override void Prone()
	{
	}

	// Token: 0x06003555 RID: 13653 RVA: 0x00342F48 File Offset: 0x00341148
	public override void ManualAnimatorMoveUpdate(float deltaTime)
	{
		this.Float_0 = Time.time - this.Float_1;
		if (this.Bool_0)
		{
			this.method_0(this.Float_0, deltaTime);
		}
		else if (this.Bool_1)
		{
			this.MovementContext.SetPoseLevel(1f, false);
		}
		else if (this.Bool_2)
		{
			this.MovementContext.SetPoseLevel(0f, false);
		}
		if (this.Float_0 > this.Float_2)
		{
			this.MovementContext.PlayerAnimatorSetApproached(true);
			this.Bool_3 = true;
		}
	}

	// Token: 0x06003556 RID: 13654 RVA: 0x0019A4DF File Offset: 0x001986DF
	public override void Exit(bool toSameState)
	{
		base.Exit(toSameState);
		this.MovementContext.StateLocksInventory = false;
		this.Bool_3 = false;
		this.MovementContext.PlayerAnimatorSetApproached(false);
	}

	// Token: 0x06003557 RID: 13655 RVA: 0x0019A507 File Offset: 0x00198707
	public override void BlindFire(int b)
	{
	}

	// Token: 0x04002953 RID: 10579
	[NonSerialized]
	public float Float_0;

	// Token: 0x04002954 RID: 10580
	[NonSerialized]
	public float Float_1;

	// Token: 0x04002955 RID: 10581
	[NonSerialized]
	public float Float_2 = 0.33f;

	// Token: 0x04002956 RID: 10582
	public Vector2 ApproachSpeed = new Vector2(2.5f, 0.01f);

	// Token: 0x04002957 RID: 10583
	public float ApproachAngularSpeed = 90f;

	// Token: 0x04002958 RID: 10584
	public float TMinus;

	// Token: 0x04002959 RID: 10585
	public AnimationCurve ApproachCurve = new AnimationCurve(new Keyframe[]
	{
		new Keyframe(0f, 0f, 0f, 0f),
		new Keyframe(1f, 1f, 0f, 0f)
	});

	// Token: 0x0400295A RID: 10586
	[NonSerialized]
	public Vector3 Vector3_0;

	// Token: 0x0400295B RID: 10587
	[NonSerialized]
	public Vector3 Vector3_1;

	// Token: 0x0400295C RID: 10588
	[NonSerialized]
	public bool Bool_0;

	// Token: 0x0400295D RID: 10589
	[NonSerialized]
	public Vector2 Vector2_0;

	// Token: 0x0400295E RID: 10590
	[NonSerialized]
	public float Float_3;

	// Token: 0x0400295F RID: 10591
	[NonSerialized]
	public float Float_4;

	// Token: 0x04002960 RID: 10592
	[NonSerialized]
	public Vector3 Vector3_2;

	// Token: 0x04002961 RID: 10593
	[NonSerialized]
	public float Float_5;

	// Token: 0x04002962 RID: 10594
	[NonSerialized]
	public bool Bool_1;

	// Token: 0x04002963 RID: 10595
	[NonSerialized]
	public bool Bool_2;

	// Token: 0x04002964 RID: 10596
	[NonSerialized]
	public bool Bool_3;

	// Token: 0x04002965 RID: 10597
	[NonSerialized]
	public Vector2 Vector2_1;

	// Token: 0x04002966 RID: 10598
	[NonSerialized]
	public Vector3 Vector3_3;
}
