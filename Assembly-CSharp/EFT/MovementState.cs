using System;
using EFT.Interactive;
using JetBrains.Annotations;
using UnityEngine;

namespace EFT
{
	// Token: 0x0200114E RID: 4430
	[Serializable]
	public class MovementState : BaseMovementState
	{
		// Token: 0x17001553 RID: 5459
		// (get) Token: 0x06008BD1 RID: 35793 RVA: 0x001D5877 File Offset: 0x001D3A77
		// (set) Token: 0x06008BD2 RID: 35794 RVA: 0x001D587F File Offset: 0x001D3A7F
		public Vector2 Direction { get; set; }

		// Token: 0x06008BD3 RID: 35795 RVA: 0x001D5888 File Offset: 0x001D3A88
		public MovementState(MovementContext movementContext)
		{
			this.MovementContext = movementContext;
		}

		// Token: 0x06008BD4 RID: 35796 RVA: 0x001D58B5 File Offset: 0x001D3AB5
		public override void OnStateEnter(float normalizedTime)
		{
			this.NormalizedTime = normalizedTime;
			MovementContext movementContext = this.MovementContext;
			if (movementContext == null)
			{
				return;
			}
			movementContext.ProcessStateEnter(this);
		}

		// Token: 0x06008BD5 RID: 35797 RVA: 0x0049DE4C File Offset: 0x0049C04C
		public override void OnStateMove(float normalizedTime)
		{
			this.NormalizedTime = normalizedTime;
			if (this.MovementContext.OverridenState != null)
			{
				MovementState movementState = this.MovementContext.OverridenState as MovementState;
				if (movementState != null)
				{
					movementState.ManualAnimatorMoveUpdate(this.MovementContext.LastDeltaTime);
					return;
				}
			}
			if (this.MovementContext.CurrentState != this)
			{
				return;
			}
			this.ManualAnimatorMoveUpdate(this.MovementContext.LastDeltaTime);
			MovementState movementState2 = this.MovementContext.OverridenControlsState as MovementState;
			if (movementState2 != null)
			{
				movementState2.ManualAnimatorMoveUpdate(this.MovementContext.LastDeltaTime);
			}
		}

		// Token: 0x17001554 RID: 5460
		// (set) Token: 0x06008BD6 RID: 35798 RVA: 0x001D58CF File Offset: 0x001D3ACF
		public override bool DisableRootMotion
		{
			set
			{
				this.MovementContext.IgnoreDeltaMovement = value;
			}
		}

		// Token: 0x06008BD7 RID: 35799 RVA: 0x001D58DD File Offset: 0x001D3ADD
		public override void OnStateExit(float normalizedTime)
		{
			this.NormalizedTime = normalizedTime;
		}

		// Token: 0x06008BD8 RID: 35800 RVA: 0x001D58E6 File Offset: 0x001D3AE6
		public virtual void ManualAnimatorMoveUpdate(float deltaTime)
		{
			this.ProcessRotation(deltaTime);
			this.ProcessAnimatorMovement(deltaTime);
		}

		// Token: 0x06008BD9 RID: 35801 RVA: 0x0049DED8 File Offset: 0x0049C0D8
		public virtual void ProcessRotation(float deltaTime)
		{
			if (this.MovementContext.IsInMountedState)
			{
				return;
			}
			if (Mathf.Abs(this.MovementContext.HandsToBodyAngle) > this.MovementContext.TrunkRotationLimit)
			{
				this.ProcessUpperbodyRotation(deltaTime, this.MovementContext.IsAI);
			}
			this.UpdateRotationSpeed(deltaTime);
			Debug.DrawRay(this.MovementContext.TransformPosition + 1.5f * Vector3.up, this.MovementContext.TransformForwardVector, Color.red);
			Debug.DrawRay(this.MovementContext.TransformPosition + 1.5f * Vector3.up, this.MovementContext.PlayerRealForward, Color.green);
		}

		// Token: 0x06008BDA RID: 35802 RVA: 0x0049DF94 File Offset: 0x0049C194
		public virtual void ProcessUpperbodyRotation(float deltaTime, bool isAi)
		{
			float current = (float)Math.Sign(this.MovementContext.HandsToBodyAngle) * this.MovementContext.TrunkRotationLimit;
			float handsToBodyAngle = this.MovementContext.HandsToBodyAngle;
			float y = Mathf.DeltaAngle(current, handsToBodyAngle);
			Quaternion quaternion = this.MovementContext.TransformRotation * Quaternion.Euler(0f, y, 0f);
			Quaternion rotation;
			if (isAi)
			{
				rotation = quaternion;
			}
			else
			{
				float t = 30f * deltaTime;
				rotation = Quaternion.Lerp(this.MovementContext.TransformRotation, quaternion, t);
			}
			this.MovementContext.ApplyRotation(rotation);
		}

		// Token: 0x06008BDB RID: 35803 RVA: 0x001D58F6 File Offset: 0x001D3AF6
		public void UpdateRotationSpeed(float deltaTime)
		{
			this.MovementContext.AddRotaionDelta(Mathf.DeltaAngle(this.MovementContext.PreviousYaw, this.MovementContext.Yaw) / deltaTime);
		}

		// Token: 0x17001555 RID: 5461
		// (get) Token: 0x06008BDC RID: 35804 RVA: 0x001D5920 File Offset: 0x001D3B20
		// (set) Token: 0x06008BDD RID: 35805 RVA: 0x001D592D File Offset: 0x001D3B2D
		public float FreefallTime
		{
			get
			{
				return this.MovementContext.FreefallTime;
			}
			set
			{
				this.MovementContext.FreefallTime = value;
			}
		}

		// Token: 0x06008BDE RID: 35806 RVA: 0x001D593B File Offset: 0x001D3B3B
		public virtual void LimitMotion(ref Vector3 motion, float deltaTime)
		{
			this.MovementContext.LimitMotionXZ(ref motion, deltaTime, 0.0001f);
		}

		// Token: 0x06008BDF RID: 35807 RVA: 0x001D594F File Offset: 0x001D3B4F
		public virtual void ApplyGravity(ref Vector3 motion, float deltaTime)
		{
			this.MovementContext.ApplyGravity(ref motion, deltaTime, this.StickToGround);
		}

		// Token: 0x06008BE0 RID: 35808 RVA: 0x0049E024 File Offset: 0x0049C224
		public void CalculateMotionShortage()
		{
			if (this.Destination == null)
			{
				return;
			}
			this.MotionShortage = this.Destination.Value - this.MovementContext.TransformPosition;
			this.SqrShortage.AddValue(this.MotionShortage.x * this.MotionShortage.x + this.MotionShortage.z * this.MotionShortage.z);
			this.Destination = null;
		}

		// Token: 0x06008BE1 RID: 35809 RVA: 0x0049E0A8 File Offset: 0x0049C2A8
		public virtual void ApplyMotion(ref Vector3 motion, float deltaTime)
		{
			this.BlendMotion(ref motion, deltaTime);
			this.MovementContext.LastBlendMotionDelta = motion / deltaTime;
			this.MovementContext.ProjectMotionToSurface(ref motion);
			this.ApplyGravity(ref motion, deltaTime);
			this.LimitMotion(ref motion, deltaTime);
			this.MovementContext.ApplyMotion(motion, deltaTime);
		}

		// Token: 0x06008BE2 RID: 35810 RVA: 0x0049E104 File Offset: 0x0049C304
		public virtual void ProcessAnimatorMovement(float deltaTime)
		{
			if (this.MovementContext.IsInMountedState)
			{
				return;
			}
			Vector3 playerAnimatorDeltaPosition = this.MovementContext.PlayerAnimatorDeltaPosition;
			this.ApplyMotion(ref playerAnimatorDeltaPosition, deltaTime);
			this.Destination = new Vector3?(this.MovementContext.TransformPosition + playerAnimatorDeltaPosition);
			this.MovementContext.ApplyRotation(this.MovementContext.TransformRotation * this.MovementContext.AnimatorDeltaRotation);
		}

		// Token: 0x06008BE3 RID: 35811 RVA: 0x001D5964 File Offset: 0x001D3B64
		public virtual void BlendMotion(ref Vector3 motion, float deltaTime)
		{
		}

		// Token: 0x17001556 RID: 5462
		// (get) Token: 0x06008BE4 RID: 35812 RVA: 0x001D5966 File Offset: 0x001D3B66
		public virtual bool CanLoot
		{
			get
			{
				return true;
			}
		}

		// Token: 0x06008BE5 RID: 35813 RVA: 0x001D5969 File Offset: 0x001D3B69
		public virtual void Move(Vector2 direction)
		{
		}

		// Token: 0x06008BE6 RID: 35814 RVA: 0x0049E178 File Offset: 0x0049C378
		public virtual void Rotate(Vector2 deltaRotation, bool ignoreClamp = false)
		{
			if (!ignoreClamp)
			{
				deltaRotation = this.ClampRotation(deltaRotation);
			}
			this.MovementContext.CachedRotation += deltaRotation;
			this.MovementContext.Rotation += deltaRotation;
		}

		// Token: 0x06008BE7 RID: 35815 RVA: 0x0049E1CC File Offset: 0x0049C3CC
		public Vector3 ClampRotation(Vector3 deltaRotation)
		{
			if (this.RotationSpeedClamp <= 0f)
			{
				return Vector3.zero;
			}
			deltaRotation = this.MovementContext.ApplyExternalSense(deltaRotation) * this.StateSensitivity;
			if (deltaRotation.magnitude > this.RotationSpeedClamp)
			{
				deltaRotation *= this.RotationSpeedClamp / deltaRotation.magnitude;
			}
			return deltaRotation;
		}

		// Token: 0x06008BE8 RID: 35816 RVA: 0x001D596B File Offset: 0x001D3B6B
		public virtual void Loot(bool enabled)
		{
		}

		// Token: 0x06008BE9 RID: 35817 RVA: 0x001D596D File Offset: 0x001D3B6D
		public virtual void Pickup(bool enabled, [CanBeNull] Action action)
		{
		}

		// Token: 0x06008BEA RID: 35818 RVA: 0x001D596F File Offset: 0x001D3B6F
		public virtual void Examine(bool enabled, [CanBeNull] Action action)
		{
		}

		// Token: 0x06008BEB RID: 35819 RVA: 0x001D5971 File Offset: 0x001D3B71
		public virtual void OnThrow(bool enable)
		{
		}

		// Token: 0x06008BEC RID: 35820 RVA: 0x001D5973 File Offset: 0x001D3B73
		public virtual void OnReload(bool enable)
		{
			this.MovementContext.PlayerAnimatorEnableProneReload(enable);
		}

		// Token: 0x06008BED RID: 35821 RVA: 0x001D5981 File Offset: 0x001D3B81
		public virtual void OnInventory(bool enable)
		{
			this.MovementContext.PlayerAnimatorEnableProneReload(enable);
		}

		// Token: 0x06008BEE RID: 35822 RVA: 0x001D598F File Offset: 0x001D3B8F
		public virtual void ChangePose(float poseDelta)
		{
			this.MovementContext.SetPoseLevel(this.MovementContext.PoseLevel + poseDelta, false);
		}

		// Token: 0x06008BEF RID: 35823 RVA: 0x001D59AB File Offset: 0x001D3BAB
		public virtual void ChangeSpeed(float speedDelta)
		{
			this.MovementContext.SetCharacterMovementSpeed(this.MovementContext.ClampedSpeed + speedDelta, false);
			this.MovementContext.RaiseChangeSpeedEvent();
		}

		// Token: 0x06008BF0 RID: 35824 RVA: 0x001D59D1 File Offset: 0x001D3BD1
		public virtual void SetBlindFireAnim(float blindFire)
		{
			this.MovementContext.SetBlindFire(blindFire);
		}

		// Token: 0x06008BF1 RID: 35825 RVA: 0x0049E23C File Offset: 0x0049C43C
		public virtual void SetTilt(float tilt)
		{
			if (!tilt.IsZero() && this.SqrShortage.Avarage > 0.0012f)
			{
				Vector3 rhs = (tilt < 0f) ? (-this.MovementContext.PlayerRealRight) : this.MovementContext.PlayerRealRight;
				if (Vector3.Dot(this.MotionShortage.normalized, rhs) > 0.173f)
				{
					tilt = Mathf.Lerp(this.MovementContext.Tilt, 0f, Time.deltaTime * 5f);
				}
			}
			this.MovementContext.SetTilt(tilt, false);
		}

		// Token: 0x06008BF2 RID: 35826 RVA: 0x001D59DF File Offset: 0x001D3BDF
		public virtual void Kick()
		{
		}

		// Token: 0x06008BF3 RID: 35827 RVA: 0x001D59E1 File Offset: 0x001D3BE1
		public virtual void Jump()
		{
		}

		// Token: 0x06008BF4 RID: 35828 RVA: 0x001D59E3 File Offset: 0x001D3BE3
		public virtual void Vaulting()
		{
		}

		// Token: 0x06008BF5 RID: 35829 RVA: 0x001D59E5 File Offset: 0x001D3BE5
		public virtual void Prone()
		{
			if (this.MovementContext.StationaryWeapon == null)
			{
				this.MovementContext.IsInPronePose = true;
			}
		}

		// Token: 0x06008BF6 RID: 35830 RVA: 0x001D5A06 File Offset: 0x001D3C06
		public virtual void Plant(bool enabled, bool multitool, float plantTime, Action<bool> action)
		{
		}

		// Token: 0x06008BF7 RID: 35831 RVA: 0x001D5A08 File Offset: 0x001D3C08
		public virtual void EnableSprint(bool enable, bool isToggle = false)
		{
		}

		// Token: 0x06008BF8 RID: 35832 RVA: 0x001D5A0A File Offset: 0x001D3C0A
		public virtual void EnableBreath(bool enable)
		{
		}

		// Token: 0x06008BF9 RID: 35833 RVA: 0x001D5A0C File Offset: 0x001D3C0C
		public void StartDoorInteraction(WorldInteractiveObject interactive, InteractionResult interactionResult, Action callback)
		{
			this.MovementContext.InteractWith(interactive, interactionResult, callback);
		}

		// Token: 0x06008BFA RID: 35834 RVA: 0x0049E2D4 File Offset: 0x0049C4D4
		public virtual void ExecuteDoorInteraction(WorldInteractiveObject interactive, InteractionResult interactionResult, [CanBeNull] Action callback, Player user)
		{
			interactive.SetUser(user);
			if (this.MovementContext.IsInPronePose)
			{
				this.MovementContext.IsInPronePose = false;
				this.MovementContext.SetPoseLevel(0f, false);
			}
			WorldInteractiveObject.GStruct436 interactionParameters = interactive.GetInteractionParameters(this.MovementContext.TransformPosition);
			interactive.LockForInteraction();
			interactive.Interact(interactionResult);
			if (!interactive.interactWithoutAnimation)
			{
				this.MovementContext.SetInteractInHands((EInteraction)interactionParameters.AnimationId);
			}
		}

		// Token: 0x06008BFB RID: 35835 RVA: 0x001D5A1C File Offset: 0x001D3C1C
		public virtual void SetStep(int step)
		{
		}

		// Token: 0x06008BFC RID: 35836 RVA: 0x001D5A1E File Offset: 0x001D3C1E
		public virtual void Cancel()
		{
		}

		// Token: 0x06008BFD RID: 35837 RVA: 0x001D5A20 File Offset: 0x001D3C20
		public virtual void OnInteraction()
		{
		}

		// Token: 0x06008BFE RID: 35838 RVA: 0x001D5A22 File Offset: 0x001D3C22
		public virtual void BlindFire(int b)
		{
			this.MovementContext.SetBlindFire(0);
		}

		// Token: 0x06008BFF RID: 35839 RVA: 0x001D5A30 File Offset: 0x001D3C30
		public virtual void DropStationary()
		{
		}

		// Token: 0x06008C00 RID: 35840 RVA: 0x001D5A32 File Offset: 0x001D3C32
		public override void AssignAnimatorPose(AnimatorPose animatorPose)
		{
			this.MovementContext.AssignAnimatorPose(animatorPose);
		}

		// Token: 0x040073A6 RID: 29606
		[NonSerialized]
		public MovementContext MovementContext;

		// Token: 0x040073A7 RID: 29607
		public float NormalizedTime;

		// Token: 0x040073A8 RID: 29608
		[NonSerialized]
		public bool StickToGround = true;

		// Token: 0x040073A9 RID: 29609
		public bool PlantMultitool;

		// Token: 0x040073AA RID: 29610
		public float PlantTime = 10f;

		// Token: 0x040073AB RID: 29611
		public static Vector3 G = Physics.gravity;

		// Token: 0x040073AC RID: 29612
		public static float G_y = Physics.gravity.y;

		// Token: 0x040073AD RID: 29613
		[NonSerialized]
		public Vector3? Destination;

		// Token: 0x040073AF RID: 29615
		[NonSerialized]
		public Vector3 CurrentDownForce;

		// Token: 0x040073B0 RID: 29616
		[NonSerialized]
		public Vector3 MotionShortage;

		// Token: 0x040073B1 RID: 29617
		[NonSerialized]
		public RollingMedian SqrShortage = new RollingMedian(3);

		// Token: 0x040073B2 RID: 29618
		[NonSerialized]
		public Vector2 SpeedRotationDamp;
	}
}
