using System;
using EFT.AnimatedInteractionsSubsystem;
using UnityEngine;

namespace EFT
{
	// Token: 0x0200112C RID: 4396
	public class PlayerAnimator
	{
		// Token: 0x170014BB RID: 5307
		// (get) Token: 0x060088DF RID: 35039 RVA: 0x001D328A File Offset: 0x001D148A
		public IAnimator Animator
		{
			get
			{
				return this.AnimatorGetter();
			}
		}

		// Token: 0x170014BC RID: 5308
		// (get) Token: 0x060088E0 RID: 35040 RVA: 0x001D3297 File Offset: 0x001D1497
		public Vector3 DeltaPosition
		{
			get
			{
				return this.Animator.deltaPosition;
			}
		}

		// Token: 0x170014BD RID: 5309
		// (get) Token: 0x060088E1 RID: 35041 RVA: 0x001D32A4 File Offset: 0x001D14A4
		public Quaternion DeltaRotation
		{
			get
			{
				return this.Animator.deltaRotation;
			}
		}

		// Token: 0x170014BE RID: 5310
		// (get) Token: 0x060088E2 RID: 35042 RVA: 0x001D32B1 File Offset: 0x001D14B1
		public PlayerAnimatorEventsDispatcher EventsDispatcher
		{
			get
			{
				return this.EventsDispatcher_1;
			}
		}

		// Token: 0x170014BF RID: 5311
		// (get) Token: 0x060088E3 RID: 35043 RVA: 0x001D32B9 File Offset: 0x001D14B9
		// (set) Token: 0x060088E4 RID: 35044 RVA: 0x001D32C1 File Offset: 0x001D14C1
		public IAnimatedInteractions AnimatedInteractions { get; set; }

		// Token: 0x060088E5 RID: 35045 RVA: 0x0049604C File Offset: 0x0049424C
		public PlayerAnimator(Func<IAnimator> animatorGetter)
		{
			this.AnimatorGetter = animatorGetter;
			this.EventsDispatcher_1 = new PlayerAnimatorEventsDispatcher(this.AnimatorGetter());
			this.AnimatedInteractions = new GClass2726(20, this.Animator);
		}

		// Token: 0x060088E6 RID: 35046 RVA: 0x001D32CA File Offset: 0x001D14CA
		public void SetSidebackSpeed(float speed)
		{
			if (Mathf.Abs(this.CachedSidebackSpeed - speed) >= 1E-45f)
			{
				this.Animator.SetFloat(PlayerAnimator.SIDEBACK_SPEED_PARAMETR_HASH, speed);
				this.CachedSidebackSpeed = speed;
			}
		}

		// Token: 0x060088E7 RID: 35047 RVA: 0x001D32F8 File Offset: 0x001D14F8
		public void SetSidestepFloat(float speed)
		{
			if (Mathf.Abs(this.CachedSidestepFloat - speed) >= 1E-45f)
			{
				this.Animator.SetFloat(PlayerAnimator.SIDESTEP_FLOAT_HASH, speed);
				this.CachedSidestepFloat = speed;
			}
		}

		// Token: 0x060088E8 RID: 35048 RVA: 0x001D3326 File Offset: 0x001D1526
		public void SetLayerWeight(int index, float weight)
		{
			this.Animator.SetLayerWeight(index, weight);
		}

		// Token: 0x060088E9 RID: 35049 RVA: 0x001D3335 File Offset: 0x001D1535
		public void SetPoseLevel(float poseLevel)
		{
			if (Mathf.Abs(this.CachedPoseLevel - poseLevel) >= 1E-45f)
			{
				this.Animator.SetFloat(PlayerAnimator.POSE_LEVEL_PARAM_HASH, poseLevel);
				this.CachedPoseLevel = poseLevel;
			}
		}

		// Token: 0x060088EA RID: 35050 RVA: 0x001D3363 File Offset: 0x001D1563
		public void SetSwingSpeed(float swingSpeed)
		{
			this.Animator.SetFloat(PlayerAnimator.SWING_SPEED_PARAM_HASH, swingSpeed);
		}

		// Token: 0x060088EB RID: 35051 RVA: 0x001D3376 File Offset: 0x001D1576
		public void method_0(float reload = 1f, float draw = 1f)
		{
			WeaponAnimationSpeedControllerClass.SetSpeedReload(this.Animator, reload);
			WeaponAnimationSpeedControllerClass.SetSpeedDraw(this.Animator, draw);
		}

		// Token: 0x060088EC RID: 35052 RVA: 0x001D3390 File Offset: 0x001D1590
		public void method_1(float fix = 1f)
		{
			WeaponAnimationSpeedControllerClass.SetSpeedFix(this.Animator, fix);
		}

		// Token: 0x060088ED RID: 35053 RVA: 0x001D339E File Offset: 0x001D159E
		public void EnableInert(bool enabled)
		{
			this.Animator.SetBool(PlayerAnimator.INERT_PARAM_HASH, enabled);
			this.Animator.SetFloat(PlayerAnimator.INERT_FLOAT_PARAM_HASH, enabled ? 1f : 0f);
		}

		// Token: 0x060088EE RID: 35054 RVA: 0x001D33D0 File Offset: 0x001D15D0
		public void SetFallingDownFloat(float val)
		{
			if (this.Animator.HasParameter(PlayerAnimator.FALLINGDOWN_FLOAT_PARAM_HASH))
			{
				this.Animator.SetFloat(PlayerAnimator.FALLINGDOWN_FLOAT_PARAM_HASH, val);
			}
		}

		// Token: 0x060088EF RID: 35055 RVA: 0x001D33F5 File Offset: 0x001D15F5
		public void SetKickSucceed(bool succeed)
		{
			this.Animator.SetBool(PlayerAnimator.KICK_SUCCEED_PARAM_HASH, succeed);
		}

		// Token: 0x060088F0 RID: 35056 RVA: 0x001D3408 File Offset: 0x001D1608
		public void EnableSprint(bool enabled)
		{
			this.Animator.SetBool(PlayerAnimator.SPRINT_PARAM_HASH, enabled);
		}

		// Token: 0x060088F1 RID: 35057 RVA: 0x001D341B File Offset: 0x001D161B
		public void EnableJump(bool enabled)
		{
			this.Animator.SetBool(PlayerAnimator.JUMP_PARAM_HASH, enabled);
		}

		// Token: 0x060088F2 RID: 35058 RVA: 0x001D342E File Offset: 0x001D162E
		public void EnableBoarPkm(bool enabled)
		{
			this.Animator.SetBool(PlayerAnimator.BOAR_WEAPON_PKM, enabled);
		}

		// Token: 0x060088F3 RID: 35059 RVA: 0x001D3441 File Offset: 0x001D1641
		public void SetDeltaRotation(float handsToBodyAngle)
		{
			if (Mathf.Abs(this.CachedHandsToBodyAngle - handsToBodyAngle) >= 1E-45f)
			{
				this.Animator.SetFloat(PlayerAnimator.DELTA_ROTATION_PARAM_HASH, handsToBodyAngle);
				this.CachedHandsToBodyAngle = handsToBodyAngle;
			}
		}

		// Token: 0x060088F4 RID: 35060 RVA: 0x001D346F File Offset: 0x001D166F
		public void SetRotationSpeed(float rotationSpeed)
		{
			Debug.Log("Obsolete call");
		}

		// Token: 0x060088F5 RID: 35061 RVA: 0x001D347B File Offset: 0x001D167B
		public void SetAimAngle(float aimAngle)
		{
			if (Math.Abs(this.CachedaimAngle - aimAngle) >= 1E-45f)
			{
				this.CachedaimAngle = aimAngle;
				this.Animator.SetFloat(PlayerAnimator.AIM_ANGLE_PARAM_HASH, aimAngle);
			}
		}

		// Token: 0x060088F6 RID: 35062 RVA: 0x001D34A9 File Offset: 0x001D16A9
		public void EnableProneReload(bool enabled)
		{
			this.Animator.SetBool(PlayerAnimator.PRONE_RELOAD_PARAM_HASH, enabled);
		}

		// Token: 0x060088F7 RID: 35063 RVA: 0x001D34BC File Offset: 0x001D16BC
		public void EnableFallingDown(bool enabled)
		{
			this.Animator.SetBool(PlayerAnimator.FALLING_DOWN_PARAM_HASH, enabled);
		}

		// Token: 0x060088F8 RID: 35064 RVA: 0x001D34CF File Offset: 0x001D16CF
		public void EnableLanding(bool enabled)
		{
			this.Animator.SetBool(PlayerAnimator.LANDING_PARAM_HASH, enabled);
		}

		// Token: 0x060088F9 RID: 35065 RVA: 0x00496108 File Offset: 0x00494308
		public void SetMovementDirection(Vector2 direction)
		{
			if (Math.Abs(this.CachedMovemenDirection.x - direction.x) >= 1E-45f)
			{
				this.CachedMovemenDirection.x = direction.x;
				this.Animator.SetFloat(PlayerAnimator.DIRECTION_X_PARAM_HASH, direction.x);
			}
			if (Math.Abs(this.CachedMovemenDirection.y - direction.y) >= 1E-45f)
			{
				this.CachedMovemenDirection.y = direction.y;
				this.Animator.SetFloat(PlayerAnimator.DIRECTION_Y_PARAM_HASH, direction.y);
			}
		}

		// Token: 0x060088FA RID: 35066 RVA: 0x004961A0 File Offset: 0x004943A0
		public void SetDiscreteDirection(EMovementDirection direction)
		{
			if (direction == EMovementDirection.None)
			{
				return;
			}
			if (this.CachedDirection != direction)
			{
				this.CachedDirection = direction;
				float value = direction.InvertDirection();
				this.Animator.SetFloat(PlayerAnimator.DIRECTION_PARAM_HASH, value);
			}
		}

		// Token: 0x060088FB RID: 35067 RVA: 0x001D34E2 File Offset: 0x001D16E2
		public void SetDiscreteDirection(float direction)
		{
			this.Animator.SetFloat(PlayerAnimator.DIRECTION_PARAM_HASH, direction);
		}

		// Token: 0x060088FC RID: 35068 RVA: 0x001D34F5 File Offset: 0x001D16F5
		public void SetSprintInertia(float val)
		{
			this.Animator.SetFloat(PlayerAnimator.SPRINT_INERTIA_PARAM_HASH, val);
		}

		// Token: 0x060088FD RID: 35069 RVA: 0x001D3508 File Offset: 0x001D1708
		public void SetCharacterMovementSpeed(float charaterMovementSpeed)
		{
			if (Mathf.Abs(this.CachedCharaterMovementSpeed - charaterMovementSpeed) >= Mathf.Epsilon)
			{
				this.Animator.SetFloat(PlayerAnimator.SPEED_PARAM_HASH, charaterMovementSpeed);
				this.CachedCharaterMovementSpeed = charaterMovementSpeed;
			}
		}

		// Token: 0x060088FE RID: 35070 RVA: 0x001D3536 File Offset: 0x001D1736
		public float GetCharacterMovementSpeed()
		{
			return this.Animator.GetFloat(PlayerAnimator.SPEED_PARAM_HASH);
		}

		// Token: 0x060088FF RID: 35071 RVA: 0x001D3548 File Offset: 0x001D1748
		public void SetCharacterSprintSpeed(float speed)
		{
			if (Mathf.Abs(this.CachedCharacterSprintSpeed - speed) >= Mathf.Epsilon)
			{
				this.Animator.SetFloat(PlayerAnimator.SPRINT_SPEED_PARAM_HASH, speed);
				this.CachedCharacterSprintSpeed = speed;
			}
		}

		// Token: 0x06008900 RID: 35072 RVA: 0x001D3576 File Offset: 0x001D1776
		public void EnableKick(bool enabled)
		{
			this.Animator.SetBool(PlayerAnimator.KICK_PARAM_HASH, enabled);
		}

		// Token: 0x06008901 RID: 35073 RVA: 0x001D3589 File Offset: 0x001D1789
		public void SetLeftStance(bool enabled)
		{
			this.Animator.SetBool(PlayerAnimator.LEFT_STANCE_BOOL_HASH, enabled);
		}

		// Token: 0x06008902 RID: 35074 RVA: 0x001D359C File Offset: 0x001D179C
		public void SetLeftStanceForceInOneFrame(bool enabled)
		{
			this.Animator.SetBool(PlayerAnimator.LEFT_STANCE_FORCE_BOOL_HASH, enabled);
		}

		// Token: 0x06008903 RID: 35075 RVA: 0x001D35AF File Offset: 0x001D17AF
		public void EnableLoot(bool enabled)
		{
			this.Animator.SetBool(PlayerAnimator.LOOT_PARAM_HASH, enabled);
		}

		// Token: 0x06008904 RID: 35076 RVA: 0x001D35C2 File Offset: 0x001D17C2
		public void SetTilt(float tilt)
		{
			if (Mathf.Abs(this.CachedTilt - tilt) >= Mathf.Epsilon)
			{
				this.Animator.SetFloat(PlayerAnimator.TILT_PARAM_HASH, tilt);
				this.CachedTilt = tilt;
			}
		}

		// Token: 0x06008905 RID: 35077 RVA: 0x001D35F0 File Offset: 0x001D17F0
		public void SetBlindFire(float blindFire)
		{
			this.Animator.SetFloat(PlayerAnimator.BLIND_FIRE_PARAM_HASH, blindFire);
		}

		// Token: 0x06008906 RID: 35078 RVA: 0x001D3603 File Offset: 0x001D1803
		public void SetBlindFireFloat(float blindFireFloatValue)
		{
			if (Mathf.Abs(this.CachedBlindFireFloat - blindFireFloatValue) >= 1E-45f)
			{
				this.Animator.SetFloat(PlayerAnimator.BLIND_FIRE_FLOAT_PARAM_HASH, blindFireFloatValue);
				this.CachedBlindFireFloat = blindFireFloatValue;
			}
		}

		// Token: 0x140001DC RID: 476
		// (add) Token: 0x06008907 RID: 35079 RVA: 0x004961DC File Offset: 0x004943DC
		// (remove) Token: 0x06008908 RID: 35080 RVA: 0x00496214 File Offset: 0x00494414
		public event Action OnJumpEvent;

		// Token: 0x140001DD RID: 477
		// (add) Token: 0x06008909 RID: 35081 RVA: 0x0049624C File Offset: 0x0049444C
		// (remove) Token: 0x0600890A RID: 35082 RVA: 0x00496284 File Offset: 0x00494484
		public event Action OnLandEvent;

		// Token: 0x0600890B RID: 35083 RVA: 0x001D3631 File Offset: 0x001D1831
		public void SetStep(int step)
		{
			if (step != this.CachedStep)
			{
				this.CachedStep = step;
				this.Animator.SetInteger(PlayerAnimator.STEP_PARAM_HASH, step);
			}
		}

		// Token: 0x0600890C RID: 35084 RVA: 0x001D3654 File Offset: 0x001D1854
		public void SetFootStep(float val)
		{
			this.Animator.SetFloat(PlayerAnimator.FOOT_STEP_PARAM_HASH, val);
		}

		// Token: 0x0600890D RID: 35085 RVA: 0x001D3667 File Offset: 0x001D1867
		public void EnableProne(bool prone)
		{
			this.Animator.SetBool(PlayerAnimator.PRONE_PARAM_HASH, prone);
		}

		// Token: 0x0600890E RID: 35086 RVA: 0x001D367A File Offset: 0x001D187A
		public void EnablePickup(bool enabled)
		{
			this.Animator.SetBool(PlayerAnimator.PICKUP_PARAM_HASH, enabled);
		}

		// Token: 0x0600890F RID: 35087 RVA: 0x001D368D File Offset: 0x001D188D
		public void SetInteraction(bool isInteracting, bool approached = false)
		{
			this.Animator.SetBool(PlayerAnimator.INTERACT_PARAM_HASH, isInteracting);
			this.SetApproached(isInteracting && approached);
		}

		// Token: 0x06008910 RID: 35088 RVA: 0x001D36A9 File Offset: 0x001D18A9
		public bool IsInteractionOn()
		{
			return this.Animator.GetBool(PlayerAnimator.INTERACT_PARAM_HASH) || this.Animator.GetBool(PlayerAnimator.KICK_PARAM_HASH) || this.Animator.GetBool(PlayerAnimator.STATIONARY_HASH);
		}

		// Token: 0x06008911 RID: 35089 RVA: 0x001D36E1 File Offset: 0x001D18E1
		public bool IsProneReload()
		{
			return this.Animator.GetBool(PlayerAnimator.PRONE_RELOAD_PARAM_HASH);
		}

		// Token: 0x06008912 RID: 35090 RVA: 0x001D36F3 File Offset: 0x001D18F3
		public void SetDoorBreak(bool isInteracting, bool approached = false)
		{
			this.Animator.SetBool(PlayerAnimator.KICK_PARAM_HASH, isInteracting);
			this.SetApproached(isInteracting && approached);
		}

		// Token: 0x06008913 RID: 35091 RVA: 0x001D370F File Offset: 0x001D190F
		public void SetBtrLayerEnabled(bool enable)
		{
			this.SetLayerWeight(19, (float)(enable ? 1 : 0));
		}

		// Token: 0x06008914 RID: 35092 RVA: 0x001D3721 File Offset: 0x001D1921
		public void SetBtrGoIn(bool fast)
		{
			this.Animator.SetTrigger(fast ? PlayerAnimator.BTR_GO_IN_FAST_PARAM_HASH : PlayerAnimator.BTR_GO_IN_PARAM_HASH);
		}

		// Token: 0x06008915 RID: 35093 RVA: 0x001D373D File Offset: 0x001D193D
		public void SetBtrGoOut(bool fast)
		{
			this.Animator.SetTrigger(fast ? PlayerAnimator.BTR_GO_OUT_FAST_PARAM_HASH : PlayerAnimator.BTR_GO_OUT_PARAM_HASH);
		}

		// Token: 0x06008916 RID: 35094 RVA: 0x001D3759 File Offset: 0x001D1959
		public void SetItemUse(bool enable)
		{
			this.Animator.SetBool(PlayerAnimator.BTR_ITEM_USE_PARAM_HASH, enable);
		}

		// Token: 0x06008917 RID: 35095 RVA: 0x001D376C File Offset: 0x001D196C
		public bool GetItemUse()
		{
			return this.Animator.GetBool(PlayerAnimator.BTR_ITEM_USE_PARAM_HASH);
		}

		// Token: 0x06008918 RID: 35096 RVA: 0x001D377E File Offset: 0x001D197E
		public void SetApproached(bool isInPosition)
		{
			this.Animator.SetBool(PlayerAnimator.APPROACHED_HASH, isInPosition);
		}

		// Token: 0x06008919 RID: 35097 RVA: 0x001D3791 File Offset: 0x001D1991
		public void SetStationary(bool stationary)
		{
			this.Animator.SetBool(PlayerAnimator.STATIONARY_HASH, stationary);
		}

		// Token: 0x0600891A RID: 35098 RVA: 0x001D37A4 File Offset: 0x001D19A4
		public void SetStationaryType(int index)
		{
			this.Animator.SetInteger(PlayerAnimator.STATIONARY_TYPE_HASH, index);
		}

		// Token: 0x0600891B RID: 35099 RVA: 0x001D37B7 File Offset: 0x001D19B7
		public void SetTransitionSpeed(float speed)
		{
			this.Animator.SetFloat(PlayerAnimator.TRANSITION_SPEED_HASH, speed);
		}

		// Token: 0x0600891C RID: 35100 RVA: 0x001D37CA File Offset: 0x001D19CA
		public void SetVaultingHeight(float height)
		{
			this.Animator.SetFloat(PlayerAnimator.FLOAT_VAULTING_HEIGHT, height);
		}

		// Token: 0x0600891D RID: 35101 RVA: 0x001D37DD File Offset: 0x001D19DD
		public float GetVaultingHeight()
		{
			return this.Animator.GetFloat(PlayerAnimator.FLOAT_VAULTING_HEIGHT);
		}

		// Token: 0x0600891E RID: 35102 RVA: 0x001D37EF File Offset: 0x001D19EF
		public void SetVaultingLength(float length)
		{
			this.Animator.SetFloat(PlayerAnimator.FLOAT_VAULTING_LENGTH, length);
		}

		// Token: 0x0600891F RID: 35103 RVA: 0x001D3802 File Offset: 0x001D1A02
		public float GetVaultingLength()
		{
			return this.Animator.GetFloat(PlayerAnimator.FLOAT_VAULTING_LENGTH);
		}

		// Token: 0x06008920 RID: 35104 RVA: 0x001D3814 File Offset: 0x001D1A14
		public void SetDoVault(bool doVaulting)
		{
			this.Animator.SetBool(PlayerAnimator.BOOL_DO_VAULT, doVaulting);
		}

		// Token: 0x06008921 RID: 35105 RVA: 0x001D3827 File Offset: 0x001D1A27
		public bool GetDoVault()
		{
			return this.Animator.GetBool(PlayerAnimator.BOOL_DO_VAULT);
		}

		// Token: 0x06008922 RID: 35106 RVA: 0x001D3839 File Offset: 0x001D1A39
		public void SetDoClimb(bool doClimb)
		{
			this.Animator.SetBool(PlayerAnimator.BOOL_DO_CLIMB, doClimb);
		}

		// Token: 0x06008923 RID: 35107 RVA: 0x001D384C File Offset: 0x001D1A4C
		public bool GetDoClimb()
		{
			return this.Animator.GetBool(PlayerAnimator.BOOL_DO_CLIMB);
		}

		// Token: 0x06008924 RID: 35108 RVA: 0x001D385E File Offset: 0x001D1A5E
		public void SetAbsoluteForwardVelocity(float velocity)
		{
			this.Animator.SetFloat(PlayerAnimator.FLOAT_ABSOLUTE_FORWARD_VELOCITY, velocity);
		}

		// Token: 0x06008925 RID: 35109 RVA: 0x001D3871 File Offset: 0x001D1A71
		public float GetAbsoluteForwardVelocity()
		{
			return this.Animator.GetFloat(PlayerAnimator.FLOAT_ABSOLUTE_FORWARD_VELOCITY);
		}

		// Token: 0x06008926 RID: 35110 RVA: 0x001D3883 File Offset: 0x001D1A83
		public void SetBehindObstacleRatio(float height)
		{
			this.Animator.SetFloat(PlayerAnimator.FLOAT_OVER_OBSTACLE_HEIGHT, height);
		}

		// Token: 0x06008927 RID: 35111 RVA: 0x001D3896 File Offset: 0x001D1A96
		public float GetBehindObstacleRatio()
		{
			return this.Animator.GetFloat(PlayerAnimator.FLOAT_OVER_OBSTACLE_HEIGHT);
		}

		// Token: 0x06008928 RID: 35112 RVA: 0x001D38A8 File Offset: 0x001D1AA8
		public void SetIsVaulting(bool isVaulting)
		{
			this.Animator.SetBool(PlayerAnimator.BOOL_IS_VAULTING, isVaulting);
		}

		// Token: 0x06008929 RID: 35113 RVA: 0x001D38BB File Offset: 0x001D1ABB
		public bool GetIsVaulting()
		{
			return this.Animator.GetBool(PlayerAnimator.BOOL_IS_VAULTING);
		}

		// Token: 0x0600892A RID: 35114 RVA: 0x001D38CD File Offset: 0x001D1ACD
		public void SetVaultingSpeed(float speed)
		{
			this.Animator.SetFloat(PlayerAnimator.VAULTING_SPEED_HASH, speed);
		}

		// Token: 0x0600892B RID: 35115 RVA: 0x001D38E0 File Offset: 0x001D1AE0
		public float GetVaultingSpeed()
		{
			return this.Animator.GetFloat(PlayerAnimator.VAULTING_SPEED_HASH);
		}

		// Token: 0x0600892C RID: 35116 RVA: 0x001D38F2 File Offset: 0x001D1AF2
		public void SetIsGrounded(bool isGrounded)
		{
			this.Animator.SetBool(PlayerAnimator.BOOL_IS_GROUNDED, isGrounded);
		}

		// Token: 0x0600892D RID: 35117 RVA: 0x001D3905 File Offset: 0x001D1B05
		public bool GetLeftStance()
		{
			return this.Animator.GetBool(PlayerAnimator.LEFT_STANCE_BOOL_HASH);
		}

		// Token: 0x0600892E RID: 35118 RVA: 0x001D3917 File Offset: 0x001D1B17
		public void SetInventory(bool inventory)
		{
			this.Animator.SetBool(PlayerAnimator.INVENTORY_PARAMETR_HASH, inventory);
		}

		// Token: 0x0600892F RID: 35119 RVA: 0x001D392A File Offset: 0x001D1B2A
		public void SetInventoryOperation(bool isOperation)
		{
			this.Animator.SetBool(PlayerAnimator.INVENTORY_OPERATION_PARAMETR_HASH, isOperation);
		}

		// Token: 0x06008930 RID: 35120 RVA: 0x001D393D File Offset: 0x001D1B3D
		public void SetProneBipodMount(bool isProneBipodMounted)
		{
			this.Animator.SetBool(PlayerAnimator.PRONE_BIPODS_ON, isProneBipodMounted);
		}

		// Token: 0x06008931 RID: 35121 RVA: 0x001D3950 File Offset: 0x001D1B50
		public void SetAlert(bool isAlerted)
		{
			this.Animator.SetBool(PlayerAnimator.IS_ALERTED, isAlerted);
		}

		// Token: 0x06008932 RID: 35122 RVA: 0x001D3963 File Offset: 0x001D1B63
		public void SetAlertFloat(float alertFloat)
		{
			this.Animator.SetFloat(PlayerAnimator.IS_ALERTED_FLOAT, alertFloat);
		}

		// Token: 0x06008933 RID: 35123 RVA: 0x001D3976 File Offset: 0x001D1B76
		public void TriggerIsLost()
		{
			this.Animator.SetTrigger(PlayerAnimator.IS_LOST);
		}

		// Token: 0x06008934 RID: 35124 RVA: 0x004962BC File Offset: 0x004944BC
		public void SetHit(int hitIndex, float hitDirectionY, float hitDirectionX)
		{
			this.Animator.SetTrigger(PlayerAnimator.IS_HIT);
			this.Animator.SetInteger(PlayerAnimator.HIT_INDEX_FLOAT, hitIndex);
			this.Animator.SetFloat(PlayerAnimator.HIT_DIRECTION_X, hitDirectionX);
			this.Animator.SetFloat(PlayerAnimator.HIT_DIRECTION_Y, hitDirectionY);
		}

		// Token: 0x06008935 RID: 35125 RVA: 0x001D3988 File Offset: 0x001D1B88
		public void SetAttack(float attackVariant)
		{
			this.Animator.SetFloat(PlayerAnimator.ATTACK_VARIANT, attackVariant);
		}

		// Token: 0x06008936 RID: 35126 RVA: 0x001D399B File Offset: 0x001D1B9B
		public void TriggerAttack()
		{
			this.Animator.SetTrigger(PlayerAnimator.IS_ATTACKING);
		}

		// Token: 0x06008937 RID: 35127 RVA: 0x001D39AD File Offset: 0x001D1BAD
		public void SetTurning(bool isTurning)
		{
			this.Animator.SetBool(PlayerAnimator.IS_TURNING, isTurning);
		}

		// Token: 0x06008938 RID: 35128 RVA: 0x001D39C0 File Offset: 0x001D1BC0
		public void SetTurnDeltaAngle(float turnDeltaAngle)
		{
			this.Animator.SetFloat(PlayerAnimator.TURNING_DELTA_ROTATION, turnDeltaAngle);
		}

		// Token: 0x06008939 RID: 35129 RVA: 0x001D39D3 File Offset: 0x001D1BD3
		public void SetDoorInteraction(PlayerAnimator.EDoorInteractionIndex doorInteractionIndex)
		{
			this.Animator.SetFloat(PlayerAnimator.DOOR_INTERACTION_ID, (float)doorInteractionIndex);
		}

		// Token: 0x0600893A RID: 35130 RVA: 0x001D39E7 File Offset: 0x001D1BE7
		public void SetAiming(bool isAiming)
		{
			this.Animator.SetBool(PlayerAnimator.IS_AIMING_BOOL_HASH, isAiming);
		}

		// Token: 0x0600893B RID: 35131 RVA: 0x001D39FA File Offset: 0x001D1BFA
		public void SetUseLeftHand(bool val)
		{
			this.Animator.SetBool(PlayerAnimator.USE_LEFT_HAND_BOOL_HASH, val);
		}

		// Token: 0x0600893C RID: 35132 RVA: 0x001D3A0D File Offset: 0x001D1C0D
		public bool GetTurning()
		{
			return this.Animator.GetBool(PlayerAnimator.IS_TURNING);
		}

		// Token: 0x0600893D RID: 35133 RVA: 0x001D3A1F File Offset: 0x001D1C1F
		public float GetTurningRotation()
		{
			return this.Animator.GetFloat(PlayerAnimator.TURNING_DELTA_ROTATION);
		}

		// Token: 0x0600893E RID: 35134 RVA: 0x001D3A31 File Offset: 0x001D1C31
		public bool IsJumpSetted()
		{
			return this.Animator.GetBool(PlayerAnimator.JUMP_PARAM_HASH);
		}

		// Token: 0x0600893F RID: 35135 RVA: 0x001D3A43 File Offset: 0x001D1C43
		public void SetWeaponId(PlayerAnimator.EWeaponAnimationType val)
		{
			this.Animator.SetInteger(PlayerAnimator.WEAPON_TYPE, (int)val);
			this.Animator.SetFloat(PlayerAnimator.WEAPON_TYPE_FLOAT_HASH, (float)val);
		}

		// Token: 0x06008940 RID: 35136 RVA: 0x001D3A68 File Offset: 0x001D1C68
		public void SetWeaponType(PlayerAnimator.EWeaponAnimationType value)
		{
			this.Animator.SetInteger(PlayerAnimator.WEAPON_TYPE, (int)value);
		}

		// Token: 0x06008941 RID: 35137 RVA: 0x001D3A7B File Offset: 0x001D1C7B
		public void SetWeaponTypeFloat(float value)
		{
			this.Animator.SetFloat(PlayerAnimator.WEAPON_TYPE_FLOAT_HASH, value);
		}

		// Token: 0x06008942 RID: 35138 RVA: 0x001D3A8E File Offset: 0x001D1C8E
		public float GetWeaponTypeFloat()
		{
			return this.Animator.GetFloat(PlayerAnimator.WEAPON_TYPE_FLOAT_HASH);
		}

		// Token: 0x06008943 RID: 35139 RVA: 0x001D3AA0 File Offset: 0x001D1CA0
		public void SetIsThirdPerson(bool isItThough)
		{
			this.Animator.SetBool(PlayerAnimator.THIRDPERSON_HASH, isItThough);
			this.Animator.SetFloat(PlayerAnimator.THIRDPERSON_FLOAT_HASH, isItThough ? 1f : 0f);
		}

		// Token: 0x06008944 RID: 35140 RVA: 0x001D3AD2 File Offset: 0x001D1CD2
		public void SetDeflected(bool deflected)
		{
			this.Animator.SetFloat(PlayerAnimator.DEFLECTED_HASH, deflected ? 1f : 0f);
		}

		// Token: 0x06008945 RID: 35141 RVA: 0x001D3AF3 File Offset: 0x001D1CF3
		public void SetWeaponOverlap(float overlap)
		{
			this.Animator.SetInteger(PlayerAnimator.WEAPON_OVERLAP_HASH, (overlap > 0f) ? 1 : 0);
			this.Animator.SetFloat(PlayerAnimator.WEAPON_OVERLAP_FLOAT_HASH, overlap);
		}

		// Token: 0x06008946 RID: 35142 RVA: 0x001D3B22 File Offset: 0x001D1D22
		public void SetProneStateForce()
		{
			this.Animator.Play(PlayerAnimator.PRONE_PARAM_HASH, 0, 0f);
		}

		// Token: 0x06008947 RID: 35143 RVA: 0x001D3B3A File Offset: 0x001D1D3A
		public void DoAction()
		{
		}

		// Token: 0x06008948 RID: 35144 RVA: 0x001D3B3C File Offset: 0x001D1D3C
		public void OnJump()
		{
			Action onJumpEvent = this.OnJumpEvent;
			if (onJumpEvent == null)
			{
				return;
			}
			onJumpEvent();
		}

		// Token: 0x06008949 RID: 35145 RVA: 0x001D3B4E File Offset: 0x001D1D4E
		public void OnLand()
		{
			Action onLandEvent = this.OnLandEvent;
			if (onLandEvent == null)
			{
				return;
			}
			onLandEvent();
		}

		// Token: 0x0600894A RID: 35146 RVA: 0x001D3B60 File Offset: 0x001D1D60
		public void Dispose()
		{
			this.EventsDispatcher_1.Dispose();
		}

		// Token: 0x040071F2 RID: 29170
		public const int BASE_LAYER_INDEX = 0;

		// Token: 0x040071F3 RID: 29171
		public const int TP_WEAPON_LAYER_INDEX = 1;

		// Token: 0x040071F4 RID: 29172
		public const int UTILITY_LAYER_INDEX = 2;

		// Token: 0x040071F5 RID: 29173
		public const int ADDITIVE_AIMING_LAYER_INDEX = 6;

		// Token: 0x040071F6 RID: 29174
		public const int GUI_LAYER_INDEX = 11;

		// Token: 0x040071F7 RID: 29175
		public const int LS_LAYER_INDEX = 15;

		// Token: 0x040071F8 RID: 29176
		public const int BOAR_LAYER_INDEX = 17;

		// Token: 0x040071F9 RID: 29177
		public const int BTR_LAYER_INDEX = 19;

		// Token: 0x040071FA RID: 29178
		public const int INTERACTIONS_LAYER_INDEX = 20;

		// Token: 0x040071FB RID: 29179
		[NonSerialized]
		public static int POSE_LEVEL_PARAM_HASH = UnityEngine.Animator.StringToHash("Level");

		// Token: 0x040071FC RID: 29180
		[NonSerialized]
		public static int DIRECTION_X_PARAM_HASH = UnityEngine.Animator.StringToHash("Direct_X");

		// Token: 0x040071FD RID: 29181
		[NonSerialized]
		public static int DIRECTION_Y_PARAM_HASH = UnityEngine.Animator.StringToHash("Direct_Y");

		// Token: 0x040071FE RID: 29182
		[NonSerialized]
		public static int DIRECTION_PARAM_HASH = UnityEngine.Animator.StringToHash("Direct");

		// Token: 0x040071FF RID: 29183
		[NonSerialized]
		public static int SPEED_PARAM_HASH = UnityEngine.Animator.StringToHash("Speed");

		// Token: 0x04007200 RID: 29184
		[NonSerialized]
		public static int SPRINT_SPEED_PARAM_HASH = UnityEngine.Animator.StringToHash("SprintSpeed");

		// Token: 0x04007201 RID: 29185
		public static readonly int SWING_SPEED_PARAM_HASH = UnityEngine.Animator.StringToHash("SwingSpeed");

		// Token: 0x04007202 RID: 29186
		[NonSerialized]
		public static int SPRINT_INERTIA_PARAM_HASH = UnityEngine.Animator.StringToHash("SprintInertia");

		// Token: 0x04007203 RID: 29187
		public static readonly int WEAPON_SIZE_MODIFIER_PARAM_HASH = UnityEngine.Animator.StringToHash("WeapSizeModifier");

		// Token: 0x04007204 RID: 29188
		[NonSerialized]
		public static int DELTA_ROTATION_PARAM_HASH = UnityEngine.Animator.StringToHash("DeltaRotation");

		// Token: 0x04007205 RID: 29189
		[NonSerialized]
		public static int SPRINT_PARAM_HASH = UnityEngine.Animator.StringToHash("Sprint");

		// Token: 0x04007206 RID: 29190
		[NonSerialized]
		public static int JUMP_PARAM_HASH = UnityEngine.Animator.StringToHash("IsJumping");

		// Token: 0x04007207 RID: 29191
		[NonSerialized]
		public static int LANDING_PARAM_HASH = UnityEngine.Animator.StringToHash("Landing");

		// Token: 0x04007208 RID: 29192
		[NonSerialized]
		public static int FALLING_DOWN_PARAM_HASH = UnityEngine.Animator.StringToHash("FallingDown");

		// Token: 0x04007209 RID: 29193
		[NonSerialized]
		public static int AIM_ANGLE_PARAM_HASH = UnityEngine.Animator.StringToHash("Aim_angle");

		// Token: 0x0400720A RID: 29194
		[NonSerialized]
		public static int INERT_PARAM_HASH = UnityEngine.Animator.StringToHash("Inert");

		// Token: 0x0400720B RID: 29195
		[NonSerialized]
		public static int INERT_FLOAT_PARAM_HASH = UnityEngine.Animator.StringToHash("InertFloat");

		// Token: 0x0400720C RID: 29196
		[NonSerialized]
		public static int PRONE_PARAM_HASH = UnityEngine.Animator.StringToHash("Prone");

		// Token: 0x0400720D RID: 29197
		[NonSerialized]
		public static int PRONE_RELOAD_PARAM_HASH = UnityEngine.Animator.StringToHash("ProneReload");

		// Token: 0x0400720E RID: 29198
		public static readonly int KICK_PARAM_HASH = UnityEngine.Animator.StringToHash("Kick");

		// Token: 0x0400720F RID: 29199
		public static readonly int KICK_SUCCEED_PARAM_HASH = UnityEngine.Animator.StringToHash("KickSucceed");

		// Token: 0x04007210 RID: 29200
		public static readonly int BTR_GO_IN_PARAM_HASH = UnityEngine.Animator.StringToHash("BtrGoInTrigger");

		// Token: 0x04007211 RID: 29201
		public static readonly int BTR_GO_OUT_PARAM_HASH = UnityEngine.Animator.StringToHash("BtrGoOutTrigger");

		// Token: 0x04007212 RID: 29202
		public static readonly int BTR_GO_IN_FAST_PARAM_HASH = UnityEngine.Animator.StringToHash("BtrGoInTriggerFast");

		// Token: 0x04007213 RID: 29203
		public static readonly int BTR_GO_OUT_FAST_PARAM_HASH = UnityEngine.Animator.StringToHash("BtrGoOutTriggerFast");

		// Token: 0x04007214 RID: 29204
		public static readonly int BTR_ITEM_USE_PARAM_HASH = UnityEngine.Animator.StringToHash("BtrItemUse");

		// Token: 0x04007215 RID: 29205
		[NonSerialized]
		public static int LOOT_PARAM_HASH = UnityEngine.Animator.StringToHash("Loot");

		// Token: 0x04007216 RID: 29206
		[NonSerialized]
		public static int TILT_PARAM_HASH = UnityEngine.Animator.StringToHash("Tilt");

		// Token: 0x04007217 RID: 29207
		[NonSerialized]
		public static int BLIND_FIRE_PARAM_HASH = UnityEngine.Animator.StringToHash("BlindFire");

		// Token: 0x04007218 RID: 29208
		[NonSerialized]
		public static int BLIND_FIRE_FLOAT_PARAM_HASH = UnityEngine.Animator.StringToHash("BlindFireFloat");

		// Token: 0x04007219 RID: 29209
		[NonSerialized]
		public static int STEP_PARAM_HASH = UnityEngine.Animator.StringToHash("Step");

		// Token: 0x0400721A RID: 29210
		[NonSerialized]
		public static int FOOT_STEP_PARAM_HASH = UnityEngine.Animator.StringToHash("FootStep");

		// Token: 0x0400721B RID: 29211
		public static readonly int PICKUP_PARAM_HASH = UnityEngine.Animator.StringToHash("Pickup");

		// Token: 0x0400721C RID: 29212
		public static readonly int INTERACT_PARAM_HASH = UnityEngine.Animator.StringToHash("Interact");

		// Token: 0x0400721D RID: 29213
		public static readonly int APPROACHED_HASH = UnityEngine.Animator.StringToHash("Approached");

		// Token: 0x0400721E RID: 29214
		public static readonly int WEAPON_TYPE = UnityEngine.Animator.StringToHash("WeaponType");

		// Token: 0x0400721F RID: 29215
		public static readonly int STATIONARY_HASH = UnityEngine.Animator.StringToHash("Stationary");

		// Token: 0x04007220 RID: 29216
		public static readonly int STATIONARY_TYPE_HASH = UnityEngine.Animator.StringToHash("StationaryType");

		// Token: 0x04007221 RID: 29217
		public static readonly int THIRDPERSON_HASH = UnityEngine.Animator.StringToHash("ThirdPerson");

		// Token: 0x04007222 RID: 29218
		public static readonly int THIRDPERSON_FLOAT_HASH = UnityEngine.Animator.StringToHash("ThirdPersonFloat");

		// Token: 0x04007223 RID: 29219
		public static readonly int DEFLECTED_HASH = UnityEngine.Animator.StringToHash("Deflected");

		// Token: 0x04007224 RID: 29220
		public static readonly int TRANSITION_SPEED_HASH = UnityEngine.Animator.StringToHash("TransitionMultiplier");

		// Token: 0x04007225 RID: 29221
		public static readonly int WEAPON_TYPE_FLOAT_HASH = UnityEngine.Animator.StringToHash("WeaponTypeFloat");

		// Token: 0x04007226 RID: 29222
		public static readonly int RELOAD_FLOAT_PARAM_HASH = UnityEngine.Animator.StringToHash("ReloadFloat");

		// Token: 0x04007227 RID: 29223
		[NonSerialized]
		public static int FALLINGDOWN_FLOAT_PARAM_HASH = UnityEngine.Animator.StringToHash("FallingDownFloat");

		// Token: 0x04007228 RID: 29224
		public static readonly int WEAPON_OVERLAP_HASH = UnityEngine.Animator.StringToHash("WeaponOverlap");

		// Token: 0x04007229 RID: 29225
		public static readonly int WEAPON_OVERLAP_FLOAT_HASH = UnityEngine.Animator.StringToHash("WeaponOverlapFloat");

		// Token: 0x0400722A RID: 29226
		public static readonly int SIDESTEP_FLOAT_HASH = UnityEngine.Animator.StringToHash("SidestepFloat");

		// Token: 0x0400722B RID: 29227
		public static readonly int BOAR_WEAPON_PKM = UnityEngine.Animator.StringToHash("BoarWeaponPkm");

		// Token: 0x0400722C RID: 29228
		public static readonly int FLOAT_VAULTING_HEIGHT = UnityEngine.Animator.StringToHash("VaultingHeight");

		// Token: 0x0400722D RID: 29229
		public static readonly int FLOAT_VAULTING_LENGTH = UnityEngine.Animator.StringToHash("VaultingLength");

		// Token: 0x0400722E RID: 29230
		public static readonly int BOOL_DO_VAULT = UnityEngine.Animator.StringToHash("DoVault");

		// Token: 0x0400722F RID: 29231
		public static readonly int BOOL_DO_CLIMB = UnityEngine.Animator.StringToHash("DoClimb");

		// Token: 0x04007230 RID: 29232
		public static readonly int BOOL_IS_VAULTING = UnityEngine.Animator.StringToHash("IsVaulting");

		// Token: 0x04007231 RID: 29233
		public static readonly int BOOL_IS_GROUNDED = UnityEngine.Animator.StringToHash("IsGrounded");

		// Token: 0x04007232 RID: 29234
		public static readonly int FLOAT_ABSOLUTE_FORWARD_VELOCITY = UnityEngine.Animator.StringToHash("AbsoluteForwardVelocity");

		// Token: 0x04007233 RID: 29235
		public static readonly int FLOAT_OVER_OBSTACLE_HEIGHT = UnityEngine.Animator.StringToHash("OverObstacleHeight");

		// Token: 0x04007234 RID: 29236
		public static readonly int VAULTING_SPEED_HASH = UnityEngine.Animator.StringToHash("Vaulting_speed");

		// Token: 0x04007235 RID: 29237
		public static readonly int LEFT_STANCE_BOOL_HASH = UnityEngine.Animator.StringToHash("LeftStance");

		// Token: 0x04007236 RID: 29238
		public static readonly int LEFT_STANCE_FORCE_BOOL_HASH = UnityEngine.Animator.StringToHash("ForceLeftStanceInOneFrame");

		// Token: 0x04007237 RID: 29239
		public static readonly int PRONE_BIPODS_ON = UnityEngine.Animator.StringToHash("ProneBipodsOn");

		// Token: 0x04007238 RID: 29240
		public static readonly int UI_WEAPON_OPERATION = UnityEngine.Animator.StringToHash("UI_WeaponOperation");

		// Token: 0x04007239 RID: 29241
		public static readonly int UI_RANDOM_ANIMATIONS_COUNT = UnityEngine.Animator.StringToHash("UI_RandomAnimationsCount");

		// Token: 0x0400723A RID: 29242
		public static readonly int UI_RANDOM_TRANSITION = UnityEngine.Animator.StringToHash("UI_RandomTransition");

		// Token: 0x0400723B RID: 29243
		public static readonly int UI_WEAPON_TYPE = UnityEngine.Animator.StringToHash("UI_WeaponType");

		// Token: 0x0400723C RID: 29244
		public static readonly int ELBOW_LEFT_WEIGHT = UnityEngine.Animator.StringToHash("Elbow_Left");

		// Token: 0x0400723D RID: 29245
		public static readonly int ELBOW_RIGHT_WEIGHT = UnityEngine.Animator.StringToHash("Elbow_Right");

		// Token: 0x0400723E RID: 29246
		public static readonly int LEFT_HAND_WEIGHT = UnityEngine.Animator.StringToHash("Hand_Left");

		// Token: 0x0400723F RID: 29247
		public static readonly int RIGHT_HAND_WEIGHT = UnityEngine.Animator.StringToHash("Hand_Right");

		// Token: 0x04007240 RID: 29248
		public static readonly int LEFT_SHOULDER_WEIGHT = UnityEngine.Animator.StringToHash("Shoulder_Left");

		// Token: 0x04007241 RID: 29249
		public static readonly int RIGHT_SHOULDER_WEIGHT = UnityEngine.Animator.StringToHash("Shoulder_Right");

		// Token: 0x04007242 RID: 29250
		public static readonly int WEAPON_ROOT_3RD = UnityEngine.Animator.StringToHash("Weapon_3rd");

		// Token: 0x04007243 RID: 29251
		public static readonly int FIRST_PERSON_CURVE_WEIGHT = UnityEngine.Animator.StringToHash("First_Person_Curve_Weight");

		// Token: 0x04007244 RID: 29252
		public static readonly int FIRST_PERSON_ACTION = UnityEngine.Animator.StringToHash("FirstAction");

		// Token: 0x04007245 RID: 29253
		public static readonly int POSITION_CACHE_FOR_WEAPON_PROCEDURAL = UnityEngine.Animator.StringToHash("Position_cache");

		// Token: 0x04007246 RID: 29254
		public static readonly int LEFT_STANCE_CURVE = UnityEngine.Animator.StringToHash("Leftstance_curve");

		// Token: 0x04007247 RID: 29255
		public static readonly int MOUSE_LOOK_CURVE = UnityEngine.Animator.StringToHash("Mouse_look");

		// Token: 0x04007248 RID: 29256
		public static readonly int AIMING_LAYER_CURVE = UnityEngine.Animator.StringToHash("Aiming_Layer");

		// Token: 0x04007249 RID: 29257
		public static readonly int TURN = UnityEngine.Animator.StringToHash("Turn");

		// Token: 0x0400724A RID: 29258
		public static readonly int TURN_LEFT_90_AIM_HASH = UnityEngine.Animator.StringToHash("Turn_Left_90_Aim");

		// Token: 0x0400724B RID: 29259
		public static readonly int TURN_RIGHT_90_AIM_HASH = UnityEngine.Animator.StringToHash("Turn_Right_90_Aim");

		// Token: 0x0400724C RID: 29260
		public static readonly int SIDEBACK_SPEED_PARAMETR_HASH = UnityEngine.Animator.StringToHash("SidebackSpeed");

		// Token: 0x0400724D RID: 29261
		public static readonly int INVENTORY_PARAMETR_HASH = UnityEngine.Animator.StringToHash("Inventory");

		// Token: 0x0400724E RID: 29262
		public static readonly int INVENTORY_OPERATION_PARAMETR_HASH = UnityEngine.Animator.StringToHash("InventoryOperation");

		// Token: 0x0400724F RID: 29263
		public const int ATTACK_NO_INERT_LAYER_INDEX = 2;

		// Token: 0x04007250 RID: 29264
		public static readonly int IS_ALERTED = UnityEngine.Animator.StringToHash("isAlerted");

		// Token: 0x04007251 RID: 29265
		public static readonly int IS_ALERTED_FLOAT = UnityEngine.Animator.StringToHash("isAlertedFloat");

		// Token: 0x04007252 RID: 29266
		public static readonly int IS_LOST = UnityEngine.Animator.StringToHash("isLost");

		// Token: 0x04007253 RID: 29267
		public static readonly int IS_HIT = UnityEngine.Animator.StringToHash("isHit");

		// Token: 0x04007254 RID: 29268
		public static readonly int HIT_INDEX_FLOAT = UnityEngine.Animator.StringToHash("HitIndex");

		// Token: 0x04007255 RID: 29269
		public static readonly int HIT_DIRECTION_X = UnityEngine.Animator.StringToHash("HitDirectionX");

		// Token: 0x04007256 RID: 29270
		public static readonly int HIT_DIRECTION_Y = UnityEngine.Animator.StringToHash("HitDirectionY");

		// Token: 0x04007257 RID: 29271
		public static readonly int IS_ATTACKING = UnityEngine.Animator.StringToHash("isAttacking");

		// Token: 0x04007258 RID: 29272
		public static readonly int ATTACK_VARIANT = UnityEngine.Animator.StringToHash("AnimVariant");

		// Token: 0x04007259 RID: 29273
		public static readonly int IS_TURNING = UnityEngine.Animator.StringToHash("isTurning");

		// Token: 0x0400725A RID: 29274
		public static readonly int TURNING_DELTA_ROTATION = UnityEngine.Animator.StringToHash("turnDeltaRotation");

		// Token: 0x0400725B RID: 29275
		public static readonly int DOOR_INTERACTION_ID = UnityEngine.Animator.StringToHash("doorIndexFloat");

		// Token: 0x0400725C RID: 29276
		public static readonly int ZOMBIE_WEAPON_TYPE_FLOAT_HASH = UnityEngine.Animator.StringToHash("ZombieWeaponTypeFloat");

		// Token: 0x0400725D RID: 29277
		public static readonly int IS_AIMING_BOOL_HASH = UnityEngine.Animator.StringToHash("isAiming");

		// Token: 0x0400725E RID: 29278
		public static readonly int USE_LEFT_HAND_BOOL_HASH = UnityEngine.Animator.StringToHash("UseLeftHand");

		// Token: 0x0400725F RID: 29279
		public static readonly int REMOVE_LEFT_HAND_SPEED_FLOAT_HASH = UnityEngine.Animator.StringToHash("RemoveLeftHandSpeed");

		// Token: 0x04007260 RID: 29280
		[NonSerialized]
		public Func<IAnimator> AnimatorGetter;

		// Token: 0x04007261 RID: 29281
		[NonSerialized]
		public PlayerAnimatorEventsDispatcher EventsDispatcher_1;

		// Token: 0x04007263 RID: 29283
		[NonSerialized]
		public float CachedSidebackSpeed = float.MinValue;

		// Token: 0x04007264 RID: 29284
		[NonSerialized]
		public float CachedSidestepFloat = float.MinValue;

		// Token: 0x04007265 RID: 29285
		[NonSerialized]
		public float CachedPoseLevel = float.MinValue;

		// Token: 0x04007266 RID: 29286
		[NonSerialized]
		public float CachedHandsToBodyAngle = float.MinValue;

		// Token: 0x04007267 RID: 29287
		[NonSerialized]
		public float CachedaimAngle = float.MinValue;

		// Token: 0x04007268 RID: 29288
		[NonSerialized]
		public Vector2 CachedMovemenDirection = Vector2.zero;

		// Token: 0x04007269 RID: 29289
		[NonSerialized]
		public EMovementDirection CachedDirection;

		// Token: 0x0400726A RID: 29290
		[NonSerialized]
		public float CachedCharaterMovementSpeed = float.MinValue;

		// Token: 0x0400726B RID: 29291
		[NonSerialized]
		public float CachedCharacterSprintSpeed = float.MinValue;

		// Token: 0x0400726C RID: 29292
		[NonSerialized]
		public float CachedTilt = float.MinValue;

		// Token: 0x0400726D RID: 29293
		[NonSerialized]
		public float CachedBlindFireFloat = float.MinValue;

		// Token: 0x0400726E RID: 29294
		[NonSerialized]
		public int CachedStep = int.MinValue;

		// Token: 0x02002A17 RID: 10775
		public enum EDoorInteractionIndex
		{
			// Token: 0x0400EF93 RID: 61331
			PullLeft,
			// Token: 0x0400EF94 RID: 61332
			PullRight,
			// Token: 0x0400EF95 RID: 61333
			Push
		}

		// Token: 0x02002A18 RID: 10776
		public enum EWeaponAnimationType
		{
			// Token: 0x0400EF97 RID: 61335
			Rifle,
			// Token: 0x0400EF98 RID: 61336
			Pistol,
			// Token: 0x0400EF99 RID: 61337
			ThrowWeapon,
			// Token: 0x0400EF9A RID: 61338
			Knife,
			// Token: 0x0400EF9B RID: 61339
			EmptyHands,
			// Token: 0x0400EF9C RID: 61340
			RocketLauncher
		}
	}
}
