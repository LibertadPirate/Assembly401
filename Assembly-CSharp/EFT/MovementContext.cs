using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using Comfort.Common;
using Diz.LanguageExtensions;
using EFT.HealthSystem;
using EFT.Interactive;
using EFT.InventoryLogic;
using EFT.MovingPlatforms;
using EFT.ObstacleCollision;
using EFT.Vaulting;
using EFT.WeaponMounting;
using JetBrains.Annotations;
using UnityEngine;

namespace EFT
{
	// Token: 0x0200114C RID: 4428
	public class MovementContext : GInterface283
	{
		// Token: 0x170014D6 RID: 5334
		// (get) Token: 0x06008A0D RID: 35341 RVA: 0x001D42BF File Offset: 0x001D24BF
		public ICharacterController CharacterController
		{
			get
			{
				return this.CharacterControllerGetter();
			}
		}

		// Token: 0x170014D7 RID: 5335
		// (get) Token: 0x06008A0E RID: 35342 RVA: 0x001D42CC File Offset: 0x001D24CC
		// (set) Token: 0x06008A0F RID: 35343 RVA: 0x001D42D4 File Offset: 0x001D24D4
		public BaseMovementState OverridenControlsState { get; set; }

		// Token: 0x170014D8 RID: 5336
		// (get) Token: 0x06008A10 RID: 35344 RVA: 0x001D42DD File Offset: 0x001D24DD
		// (set) Token: 0x06008A11 RID: 35345 RVA: 0x001D42E5 File Offset: 0x001D24E5
		public RollingMedian AverageRotationSpeed { get; set; }

		// Token: 0x170014D9 RID: 5337
		// (get) Token: 0x06008A12 RID: 35346 RVA: 0x001D42EE File Offset: 0x001D24EE
		public RaycastHitData GroundHit
		{
			get
			{
				return this.GroundHit_1;
			}
		}

		// Token: 0x170014DA RID: 5338
		// (get) Token: 0x06008A13 RID: 35347 RVA: 0x001D42F6 File Offset: 0x001D24F6
		public int GroundMask
		{
			get
			{
				return this.GroundMask_1;
			}
		}

		// Token: 0x170014DB RID: 5339
		// (get) Token: 0x06008A14 RID: 35348 RVA: 0x001D4303 File Offset: 0x001D2503
		public float StraightenTimer
		{
			get
			{
				return this.StraightenTimer_1;
			}
		}

		// Token: 0x140001FA RID: 506
		// (add) Token: 0x06008A15 RID: 35349 RVA: 0x004986D4 File Offset: 0x004968D4
		// (remove) Token: 0x06008A16 RID: 35350 RVA: 0x0049870C File Offset: 0x0049690C
		public event Action<EPhysicalCondition, EPhysicalCondition> PhysicalConditionChanged;

		// Token: 0x140001FB RID: 507
		// (add) Token: 0x06008A17 RID: 35351 RVA: 0x00498744 File Offset: 0x00496944
		// (remove) Token: 0x06008A18 RID: 35352 RVA: 0x0049877C File Offset: 0x0049697C
		public event Action<ECantRotate> OnCantRotate;

		// Token: 0x170014DC RID: 5340
		// (get) Token: 0x06008A19 RID: 35353 RVA: 0x001D430B File Offset: 0x001D250B
		public EPhysicalCondition PhysicalCondition
		{
			get
			{
				return this.PhysicalCondition_1;
			}
		}

		// Token: 0x140001FC RID: 508
		// (add) Token: 0x06008A1A RID: 35354 RVA: 0x004987B4 File Offset: 0x004969B4
		// (remove) Token: 0x06008A1B RID: 35355 RVA: 0x004987EC File Offset: 0x004969EC
		public event Action<float, float, float, int> OnMaxSpeedChangedEvent;

		// Token: 0x140001FD RID: 509
		// (add) Token: 0x06008A1C RID: 35356 RVA: 0x00498824 File Offset: 0x00496A24
		// (remove) Token: 0x06008A1D RID: 35357 RVA: 0x0049885C File Offset: 0x00496A5C
		public event Action OnCharacterControllerSpeedLimitChanged;

		// Token: 0x170014DD RID: 5341
		// (get) Token: 0x06008A1E RID: 35358 RVA: 0x001D4313 File Offset: 0x001D2513
		// (set) Token: 0x06008A1F RID: 35359 RVA: 0x001D431B File Offset: 0x001D251B
		public float StateSpeedLimit { get; set; } = 1f;

		// Token: 0x170014DE RID: 5342
		// (get) Token: 0x06008A20 RID: 35360 RVA: 0x001D4324 File Offset: 0x001D2524
		// (set) Token: 0x06008A21 RID: 35361 RVA: 0x001D432C File Offset: 0x001D252C
		public float StateSprintSpeedLimit { get; set; } = 1f;

		// Token: 0x170014DF RID: 5343
		// (get) Token: 0x06008A22 RID: 35362 RVA: 0x001D4335 File Offset: 0x001D2535
		public SkillManager SkillManager
		{
			get
			{
				return this._player.Skills;
			}
		}

		// Token: 0x170014E0 RID: 5344
		// (get) Token: 0x06008A23 RID: 35363 RVA: 0x001D4342 File Offset: 0x001D2542
		public float Overweight
		{
			get
			{
				return this._player.Physical.Overweight;
			}
		}

		// Token: 0x170014E1 RID: 5345
		// (get) Token: 0x06008A24 RID: 35364 RVA: 0x001D4354 File Offset: 0x001D2554
		public float Inertia
		{
			get
			{
				return this._player.Physical.Inertia;
			}
		}

		// Token: 0x170014E2 RID: 5346
		// (get) Token: 0x06008A25 RID: 35365 RVA: 0x001D4366 File Offset: 0x001D2566
		public float MoveSideInertia
		{
			get
			{
				return this._player.Physical.MoveSideInertia;
			}
		}

		// Token: 0x170014E3 RID: 5347
		// (get) Token: 0x06008A26 RID: 35366 RVA: 0x001D4378 File Offset: 0x001D2578
		public float MoveDiagonalInertia
		{
			get
			{
				return this._player.Physical.MoveDiagonalInertia;
			}
		}

		// Token: 0x170014E4 RID: 5348
		// (get) Token: 0x06008A27 RID: 35367 RVA: 0x001D438A File Offset: 0x001D258A
		public EFTHardSettings Settings
		{
			get
			{
				return EFTHardSettings.Instance;
			}
		}

		// Token: 0x170014E5 RID: 5349
		// (get) Token: 0x06008A28 RID: 35368 RVA: 0x001D4391 File Offset: 0x001D2591
		public LeftStanceController LeftStanceController
		{
			get
			{
				return this.LeftStanceController_1;
			}
		}

		// Token: 0x170014E6 RID: 5350
		// (get) Token: 0x06008A29 RID: 35369 RVA: 0x001D4399 File Offset: 0x001D2599
		public IObstacleCollisionFacade ObstacleCollisionFacade
		{
			get
			{
				return this.ObstacleCollisionFacade_1;
			}
		}

		// Token: 0x170014E7 RID: 5351
		// (get) Token: 0x06008A2A RID: 35370 RVA: 0x001D43A1 File Offset: 0x001D25A1
		public bool UsedSimplifiedSkeleton
		{
			get
			{
				return this._player.UsedSimplifiedSkeleton;
			}
		}

		// Token: 0x170014E8 RID: 5352
		// (get) Token: 0x06008A2B RID: 35371 RVA: 0x001D43AE File Offset: 0x001D25AE
		// (set) Token: 0x06008A2C RID: 35372 RVA: 0x001D43B6 File Offset: 0x001D25B6
		public bool IsAxesIgnored { get; set; }

		// Token: 0x170014E9 RID: 5353
		// (get) Token: 0x06008A2D RID: 35373 RVA: 0x001D43BF File Offset: 0x001D25BF
		public BackendConfigSettingsClass.InertiaSettings InertiaSettings
		{
			get
			{
				return Singleton<BackendConfigSettingsClass>.Instance.Inertia;
			}
		}

		// Token: 0x170014EA RID: 5354
		// (get) Token: 0x06008A2E RID: 35374 RVA: 0x001D43CB File Offset: 0x001D25CB
		public bool AutoVaultingSettingEnabled
		{
			get
			{
				this.IsAutoVaultingEnabled = (Singleton<SharedGameSettingsClass>.Instance.Game.Settings.AutoVaultingMode == GClass1085.EAutoVaultingUseMode.Automatic && !this._player.IsVaultingPressed);
				return this.IsAutoVaultingEnabled;
			}
		}

		// Token: 0x170014EB RID: 5355
		// (get) Token: 0x06008A2F RID: 35375 RVA: 0x001D4405 File Offset: 0x001D2605
		// (set) Token: 0x06008A30 RID: 35376 RVA: 0x00498894 File Offset: 0x00496A94
		public virtual bool IsInPronePose
		{
			get
			{
				return this.IsInPronePose_1;
			}
			set
			{
				if (this.IsInPronePose_1 == value || this._player.UsedSimplifiedSkeleton)
				{
					return;
				}
				if (this.IsInPronePose)
				{
					if (!this.IsAI && !this.CanStandAt(this.PoseLevel))
					{
						if (!this.CanSit)
						{
							return;
						}
						this.SetPoseLevel(0f, true);
					}
					this._player.Physical.StandUp();
					if (this.PoseLevel >= this._player.Physical.MaxPoseLevel)
					{
						this._player.ExecuteSkill(new Action(this.method_27));
					}
					else
					{
						this.StraightenTimer_1 = Time.time;
					}
				}
				else if ((!this.IsAI || !this._player.AIData.BotOwner.BotLay.CanLayWithoutCheck()) && !this.CanProne)
				{
					return;
				}
				this.IsInPronePose_1 = value;
				this.PlayerAnimatorEnableProne(this.IsInPronePose_1);
				Action<int> onPoseChanged = this.OnPoseChanged;
				if (onPoseChanged != null)
				{
					onPoseChanged(this.PoseToInt);
				}
				if (Singleton<BotEventHandler>.Instantiated)
				{
					Singleton<BotEventHandler>.Instance.PoseChanged(this._player, this.PoseToInt);
				}
				Action<float, int> onSmoothedPoseLevelChange = this.OnSmoothedPoseLevelChange;
				if (onSmoothedPoseLevelChange == null)
				{
					return;
				}
				onSmoothedPoseLevelChange(this.IsInPronePose ? -0.35f : this.SmoothedPoseLevel_1, this.CovertNoiseLevel);
			}
		}

		// Token: 0x170014EC RID: 5356
		// (get) Token: 0x06008A31 RID: 35377 RVA: 0x001D440D File Offset: 0x001D260D
		public float VaultingHeight
		{
			get
			{
				return this._player.VaultingParameters.VaultingHeight;
			}
		}

		// Token: 0x170014ED RID: 5357
		// (get) Token: 0x06008A32 RID: 35378 RVA: 0x001D441F File Offset: 0x001D261F
		// (set) Token: 0x06008A33 RID: 35379 RVA: 0x001D4427 File Offset: 0x001D2627
		public BaseMovementState CurrentState { get; set; }

		// Token: 0x170014EE RID: 5358
		// (get) Token: 0x06008A34 RID: 35380 RVA: 0x001D4430 File Offset: 0x001D2630
		// (set) Token: 0x06008A35 RID: 35381 RVA: 0x001D4438 File Offset: 0x001D2638
		public BaseMovementState PreviousState { get; set; }

		// Token: 0x140001FE RID: 510
		// (add) Token: 0x06008A36 RID: 35382 RVA: 0x004989E8 File Offset: 0x00496BE8
		// (remove) Token: 0x06008A37 RID: 35383 RVA: 0x00498A20 File Offset: 0x00496C20
		public event MovementContext.GDelegate72 OnStateChanged;

		// Token: 0x140001FF RID: 511
		// (add) Token: 0x06008A38 RID: 35384 RVA: 0x00498A58 File Offset: 0x00496C58
		// (remove) Token: 0x06008A39 RID: 35385 RVA: 0x00498A90 File Offset: 0x00496C90
		public event Action<int> OnPoseChanged;

		// Token: 0x170014EF RID: 5359
		// (get) Token: 0x06008A3A RID: 35386 RVA: 0x001D4441 File Offset: 0x001D2641
		public int PoseToInt
		{
			get
			{
				if (this.IsInPronePose)
				{
					return 0;
				}
				if (this.PoseLevel >= 0.11f)
				{
					return 2;
				}
				return 1;
			}
		}

		// Token: 0x14000200 RID: 512
		// (add) Token: 0x06008A3B RID: 35387 RVA: 0x00498AC8 File Offset: 0x00496CC8
		// (remove) Token: 0x06008A3C RID: 35388 RVA: 0x00498B00 File Offset: 0x00496D00
		public event MovementContext.GDelegate73 OnClientAnimatorStateIndexChanged;

		// Token: 0x06008A3D RID: 35389 RVA: 0x00498B38 File Offset: 0x00496D38
		public void SetCurrentClientAnimatorStateIndex(int hashTableIndex)
		{
			if (this.CurrentClientAnimatorStateIndex != hashTableIndex)
			{
				int currentClientAnimatorStateIndex = this.CurrentClientAnimatorStateIndex;
				this.CurrentClientAnimatorStateIndex = hashTableIndex;
				if (this.OnClientAnimatorStateIndexChanged != null)
				{
					this.OnClientAnimatorStateIndexChanged(currentClientAnimatorStateIndex, this.CurrentClientAnimatorStateIndex);
				}
			}
		}

		// Token: 0x170014F0 RID: 5360
		// (get) Token: 0x06008A3E RID: 35390 RVA: 0x001D445D File Offset: 0x001D265D
		// (set) Token: 0x06008A3F RID: 35391 RVA: 0x001D4465 File Offset: 0x001D2665
		public float LastDeltaTime { get; set; } = 0.02f;

		// Token: 0x170014F1 RID: 5361
		// (get) Token: 0x06008A40 RID: 35392 RVA: 0x001D446E File Offset: 0x001D266E
		public bool InMountState
		{
			get
			{
				return this.InMountedState;
			}
		}

		// Token: 0x170014F2 RID: 5362
		// (get) Token: 0x06008A41 RID: 35393 RVA: 0x001D4476 File Offset: 0x001D2676
		public bool LeftStanceEnabled
		{
			get
			{
				return this.LeftStanceController.LeftStance;
			}
		}

		// Token: 0x170014F3 RID: 5363
		// (get) Token: 0x06008A42 RID: 35394 RVA: 0x001D4483 File Offset: 0x001D2683
		public float Single_0
		{
			get
			{
				return Singleton<BackendConfigSettingsClass>.Instance.Inertia.InertiaBackwardCoef.Evaluate(this.Inertia);
			}
		}

		// Token: 0x170014F4 RID: 5364
		// (get) Token: 0x06008A43 RID: 35395 RVA: 0x001D449F File Offset: 0x001D269F
		public float Single_1
		{
			get
			{
				return this.MaxTiltStep * this.TiltStepMultiplier * Mathf.Sign(this.PrevTilt);
			}
		}

		// Token: 0x170014F5 RID: 5365
		// (get) Token: 0x06008A44 RID: 35396 RVA: 0x001D44BA File Offset: 0x001D26BA
		public float Single_2
		{
			get
			{
				return Singleton<BackendConfigSettingsClass>.Instance.Inertia.TiltInertiaMaxSpeed.Evaluate(this.Inertia);
			}
		}

		// Token: 0x170014F6 RID: 5366
		// (get) Token: 0x06008A45 RID: 35397 RVA: 0x001D44D6 File Offset: 0x001D26D6
		public GClass782 GClass782_0
		{
			get
			{
				if (!this.IsImpostorCastTried)
				{
					this.ImpostorCC = (this.CharacterController as GClass782);
					this.IsImpostorCastTried = true;
				}
				return this.ImpostorCC;
			}
		}

		// Token: 0x06008A46 RID: 35398 RVA: 0x001D44FE File Offset: 0x001D26FE
		public bool PhysicalConditionIs(EPhysicalCondition c)
		{
			return (this.PhysicalCondition_1 & c) == c;
		}

		// Token: 0x06008A47 RID: 35399 RVA: 0x001D450B File Offset: 0x001D270B
		public bool PhysicalConditionContainsAny(EPhysicalCondition c)
		{
			return (this.PhysicalCondition_1 & c) > EPhysicalCondition.None;
		}

		// Token: 0x06008A48 RID: 35400 RVA: 0x00498B78 File Offset: 0x00496D78
		public bool SetPhysicalCondition(EPhysicalCondition c, bool val)
		{
			if (!this.PhysicalConditionIs(c) && val)
			{
				this.PhysicalCondition_1 |= c;
				Action<EPhysicalCondition, EPhysicalCondition> physicalConditionChanged = this.PhysicalConditionChanged;
				if (physicalConditionChanged != null)
				{
					physicalConditionChanged(c, this.PhysicalCondition_1);
				}
			}
			else if (this.PhysicalConditionIs(c) && !val)
			{
				this.PhysicalCondition_1 &= ~c;
				Action<EPhysicalCondition, EPhysicalCondition> physicalConditionChanged2 = this.PhysicalConditionChanged;
				if (physicalConditionChanged2 != null)
				{
					physicalConditionChanged2(c, this.PhysicalCondition_1);
				}
			}
			return val;
		}

		// Token: 0x06008A49 RID: 35401 RVA: 0x00498BF0 File Offset: 0x00496DF0
		public void ResetPhysicalCondition()
		{
			foreach (EPhysicalCondition c in (EPhysicalCondition[])Enum.GetValues(typeof(EPhysicalCondition)))
			{
				this.SetPhysicalCondition(c, false);
			}
		}

		// Token: 0x06008A4A RID: 35402 RVA: 0x00498C30 File Offset: 0x00496E30
		public void CopyPhysicalCondition(EPhysicalCondition conditionForCopy)
		{
			foreach (EPhysicalCondition ephysicalCondition in (EPhysicalCondition[])Enum.GetValues(typeof(EPhysicalCondition)))
			{
				if ((conditionForCopy & ephysicalCondition) == ephysicalCondition)
				{
					this.SetPhysicalCondition(ephysicalCondition, true);
				}
			}
		}

		// Token: 0x170014F7 RID: 5367
		// (get) Token: 0x06008A4B RID: 35403 RVA: 0x001D4518 File Offset: 0x001D2718
		public PlayerAnimator PlayerAnimator
		{
			get
			{
				return this.PlayerAnimator_1;
			}
		}

		// Token: 0x06008A4C RID: 35404 RVA: 0x001D4520 File Offset: 0x001D2720
		public void GrounderSetActive(bool grounderIsOn)
		{
			this._player.Grounder.solver.layers = (grounderIsOn ? this.GrounderMask : 0);
		}

		// Token: 0x06008A4D RID: 35405 RVA: 0x001D4548 File Offset: 0x001D2748
		public void OnJump()
		{
			this.GrounderSetActive(false);
			this._player.Physical.OnJump(true);
		}

		// Token: 0x06008A4E RID: 35406 RVA: 0x001D4562 File Offset: 0x001D2762
		public void PlayBreachSound()
		{
			if (Singleton<BotEventHandler>.Instantiated)
			{
				Singleton<BotEventHandler>.Instance.PlaySound(this._player, this._player.Position, LocalBotSettingsProviderClass.Core.SOUND_DOOR_BREACH_METERS, AISoundType.step);
			}
		}

		// Token: 0x06008A4F RID: 35407 RVA: 0x001D4591 File Offset: 0x001D2791
		public void OnBreach()
		{
			this.PlayBreachSound();
			this._player.Physical.OnBreach();
		}

		// Token: 0x06008A50 RID: 35408 RVA: 0x00498C74 File Offset: 0x00496E74
		public void OnJumpEnd()
		{
			float f = this.InertiaSettings.SpeedInertiaAfterJump.Evaluate(this.Inertia);
			float num = this.InertiaSettings.BaseJumpPenalty + Mathf.Pow(f, this.InertiaSettings.PenaltyPower) - 1f;
			float duration = this.InertiaSettings.BaseJumpPenaltyDuration + Mathf.Pow(f, this.InertiaSettings.DurationPower) - 1f;
			float num2 = (1f - num) * this.MaxSpeed;
			if (num2 < 0f)
			{
				num2 = 0f;
			}
			this.ChangeSpeedLimit(num2, Player.ESpeedLimit.Fall, duration);
			this.GrounderSetActive(true);
			this._player.Physical.OnJump(false);
		}

		// Token: 0x06008A51 RID: 35409 RVA: 0x001D45A9 File Offset: 0x001D27A9
		public Vector3 RibcagePosition()
		{
			return this._player.PlayerBones.Ribcage.position;
		}

		// Token: 0x06008A52 RID: 35410 RVA: 0x001D45C0 File Offset: 0x001D27C0
		public Transform RootJointTransform()
		{
			return this._player.PlayerBones.RootJoint;
		}

		// Token: 0x06008A53 RID: 35411 RVA: 0x00498D20 File Offset: 0x00496F20
		public Vector2 CalculateLookAtDirection(Vector3 target, Vector3 playerPos, float relativeRootHeight = 0f)
		{
			float y = (relativeRootHeight > 0f) ? (this._player.Position.y + relativeRootHeight) : this._player.PlayerBones.Ribcage.position.y;
			Vector3 b = new Vector3(playerPos.x, y, playerPos.z);
			Vector3 eulerAngles = Quaternion.LookRotation((target - b).normalized, Vector3.up).eulerAngles;
			return new Vector2(eulerAngles.y, Mathf.DeltaAngle(0f, eulerAngles.x));
		}

		// Token: 0x06008A54 RID: 35412 RVA: 0x001D45D2 File Offset: 0x001D27D2
		public void AddStateSpeedLimit(float speedLimit, Player.ESpeedLimit cause)
		{
			if (this.SpeedLimits.ContainsKey(cause))
			{
				return;
			}
			this.SpeedLimits.Add(cause, speedLimit);
			this.method_5();
		}

		// Token: 0x06008A55 RID: 35413 RVA: 0x001D45F6 File Offset: 0x001D27F6
		public void AddStateSpeedLimit(float speedLimit, Player.ESpeedLimit cause, float duration)
		{
			this.SpeedLimitTimings.Add(cause, Time.realtimeSinceStartup + duration);
			this.AddStateSpeedLimit(speedLimit, cause);
		}

		// Token: 0x06008A56 RID: 35414 RVA: 0x001D4613 File Offset: 0x001D2813
		public void OnEnterObstacle(ObstacleCollider obstacle)
		{
			if (this.EnteredObstacles.IndexOf(obstacle) != -1)
			{
				return;
			}
			this.EnteredObstacles.Add(obstacle);
			this.method_0();
		}

		// Token: 0x06008A57 RID: 35415 RVA: 0x001D4637 File Offset: 0x001D2837
		public void OnExitObstacle(ObstacleCollider obstacle)
		{
			this.EnteredObstacles.Remove(obstacle);
			this.method_0();
		}

		// Token: 0x06008A58 RID: 35416 RVA: 0x00498DB8 File Offset: 0x00496FB8
		public void method_0()
		{
			MovementContext.Struct333 @struct;
			@struct.movementContext_0 = this;
			@struct.conditions = EPhysicalCondition.None;
			bool flag = false;
			foreach (ObstacleCollider obstacleCollider in this.EnteredObstacles)
			{
				@struct.conditions |= obstacleCollider.ConditionsMask;
				flag |= obstacleCollider.HasSwampSpeedLimit;
			}
			this.method_28(EPhysicalCondition.ProneDisabled, ref @struct);
			this.method_28(EPhysicalCondition.ProneMovementDisabled, ref @struct);
			this.method_28(EPhysicalCondition.SprintDisabled, ref @struct);
			this.method_28(EPhysicalCondition.JumpDisabled, ref @struct);
			if (this.PhysicalConditionIs(EPhysicalCondition.SprintDisabled))
			{
				this.EnableSprint(false);
			}
			if (flag)
			{
				this.AddStateSpeedLimit(0.2f, Player.ESpeedLimit.Swamp);
				return;
			}
			this.RemoveStateSpeedLimit(Player.ESpeedLimit.Swamp);
		}

		// Token: 0x06008A59 RID: 35417 RVA: 0x00498E90 File Offset: 0x00497090
		public void method_1(Vector3 motion)
		{
			if (this._player.AIData == null)
			{
				return;
			}
			if (this._player.AIData.IsAI && this._player.AIData.BotOwner.BotState != EBotState.Active)
			{
				return;
			}
			if (Time.time > this.NextStepNoise)
			{
				if (motion.y < 0.2f && motion.y > -0.2f)
				{
					motion.y = 0f;
				}
				this.NextStepNoise = Time.time + LocalBotSettingsProviderClass.Core.STEP_NOISE_DELTA;
				float num = this._player.Speed;
				if (this._player.IsSprintEnabled)
				{
					num = 2f;
				}
				float num2 = Mathf.Clamp(0.5f * this._player.PoseLevel + 0.5f, 0f, 1f);
				num *= num2;
				if (motion.sqrMagnitude < 1E-06f)
				{
					return;
				}
				float num3 = this._player.IsSprintEnabled ? 1f : this.CovertMovementVolumeBySpeed;
				float power = LocalBotSettingsProviderClass.Core.BASE_WALK_SPEREAD2 * (num3 + num) / 2f;
				if (Singleton<BotEventHandler>.Instantiated)
				{
					Singleton<BotEventHandler>.Instance.PlaySound(this._player, this.TransformPosition, power, AISoundType.step);
				}
			}
		}

		// Token: 0x06008A5A RID: 35418 RVA: 0x00498FD0 File Offset: 0x004971D0
		public void method_2(float powerCoef = 1f)
		{
			if (this._player.AIData == null)
			{
				return;
			}
			if (this._player.AIData.IsAI && this._player.AIData.BotOwner.BotState != EBotState.Active)
			{
				return;
			}
			if (Time.time > this.NextJumpNoise)
			{
				this.NextJumpNoise = Time.time + LocalBotSettingsProviderClass.Core.JUMP_NOISE_DELTA;
				float power = LocalBotSettingsProviderClass.Core.JUMP_SPREAD_DIST * powerCoef;
				if (Singleton<BotEventHandler>.Instantiated)
				{
					Singleton<BotEventHandler>.Instance.PlaySound(this._player, this.TransformPosition, power, AISoundType.step);
				}
			}
		}

		// Token: 0x06008A5B RID: 35419 RVA: 0x00499068 File Offset: 0x00497268
		public void method_3(float spreadDistance, Color color)
		{
			Vector3 start = this.TransformPosition + new Vector3(-spreadDistance, 1f, 0f);
			Vector3 start2 = this.TransformPosition + new Vector3(-spreadDistance, 1f, 0f);
			for (float num = -spreadDistance; num <= spreadDistance; num += 0.5f)
			{
				float num2 = Mathf.Sqrt(spreadDistance * spreadDistance - num * num);
				Vector3 vector = this.TransformPosition + new Vector3(num, 1f, num2);
				Vector3 vector2 = this.TransformPosition + new Vector3(num, 1f, -num2);
				Debug.DrawLine(start, vector, color, 2f);
				Debug.DrawLine(start2, vector2, color, 2f);
				start2 = vector2;
				start = vector;
			}
		}

		// Token: 0x06008A5C RID: 35420 RVA: 0x001D464C File Offset: 0x001D284C
		public void RemoveStateSpeedLimit(Player.ESpeedLimit cause)
		{
			if (this.SpeedLimits.Remove(cause))
			{
				this.method_5();
			}
		}

		// Token: 0x06008A5D RID: 35421 RVA: 0x00499124 File Offset: 0x00497324
		public void method_4()
		{
			this.SpeedLimitIsDirty = false;
			this.StateSpeedLimit = 1f;
			this.StateSprintSpeedLimit = 1f;
			if (this.SpeedLimits.ContainsKey(Player.ESpeedLimit.Fall))
			{
				this.StateSprintSpeedLimit = this.SpeedLimits[Player.ESpeedLimit.Fall];
			}
			foreach (KeyValuePair<Player.ESpeedLimit, float> keyValuePair in this.SpeedLimits)
			{
				if (keyValuePair.Value <= this.StateSpeedLimit)
				{
					this.StateSpeedLimit = keyValuePair.Value;
					Player.ESpeedLimit key = keyValuePair.Key;
				}
			}
			this.NextSpeedLimitToExpire = new ValueTuple<Player.ESpeedLimit, float>(Player.ESpeedLimit.SurfaceNormal, float.MaxValue);
			foreach (KeyValuePair<Player.ESpeedLimit, float> keyValuePair2 in this.SpeedLimitTimings)
			{
				if (keyValuePair2.Value < this.NextSpeedLimitToExpire.Item2)
				{
					this.NextSpeedLimitToExpire = new ValueTuple<Player.ESpeedLimit, float>(keyValuePair2.Key, keyValuePair2.Value);
				}
			}
			Action<float, float, float, int> onMaxSpeedChangedEvent = this.OnMaxSpeedChangedEvent;
			if (onMaxSpeedChangedEvent == null)
			{
				return;
			}
			onMaxSpeedChangedEvent(this.StateSpeedLimit, this.ClampedSpeed, this.MaxSpeed, this.CovertNoiseLevel);
		}

		// Token: 0x06008A5E RID: 35422 RVA: 0x001D4662 File Offset: 0x001D2862
		public void method_5()
		{
			this.SpeedLimitIsDirty = true;
		}

		// Token: 0x06008A5F RID: 35423 RVA: 0x001D466B File Offset: 0x001D286B
		public void SetAimingSlowdown(bool isAiming, float slow)
		{
			if (isAiming)
			{
				this.AddStateSpeedLimit(slow, Player.ESpeedLimit.Aiming);
				return;
			}
			this.RemoveStateSpeedLimit(Player.ESpeedLimit.Aiming);
		}

		// Token: 0x06008A60 RID: 35424 RVA: 0x001D4680 File Offset: 0x001D2880
		public float ClampSpeed(float speed)
		{
			return Mathf.Clamp(speed, 0f, this.StateSpeedLimit);
		}

		// Token: 0x170014F8 RID: 5368
		// (get) Token: 0x06008A61 RID: 35425 RVA: 0x001D4693 File Offset: 0x001D2893
		// (set) Token: 0x06008A62 RID: 35426 RVA: 0x001D469B File Offset: 0x001D289B
		public float SprintSpeed
		{
			get
			{
				return this.SprintSpeed_1;
			}
			set
			{
				this.SprintSpeed_1 = value;
				this.PlayerAnimator_1.SetCharacterSprintSpeed(this.SprintSpeed_1);
			}
		}

		// Token: 0x170014F9 RID: 5369
		// (get) Token: 0x06008A63 RID: 35427 RVA: 0x001D46B5 File Offset: 0x001D28B5
		// (set) Token: 0x06008A64 RID: 35428 RVA: 0x00499274 File Offset: 0x00497474
		public float SmoothedCharacterMovementSpeed
		{
			get
			{
				return this.SmoothedCharacterMovementSpeed_1;
			}
			set
			{
				this.SmoothedCharacterMovementSpeed_1 = value;
				this.PlayerAnimatorSetCharacterMovementSpeed(this.SmoothedCharacterMovementSpeed_1);
				if (this._player.ProceduralWeaponAnimation != null)
				{
					this._player.ProceduralWeaponAnimation.Walk.Speed = this.SmoothedCharacterMovementSpeed_1;
				}
			}
		}

		// Token: 0x14000201 RID: 513
		// (add) Token: 0x06008A65 RID: 35429 RVA: 0x004992C4 File Offset: 0x004974C4
		// (remove) Token: 0x06008A66 RID: 35430 RVA: 0x004992FC File Offset: 0x004974FC
		public event Action<float, int> OnSmoothedPoseLevelChange;

		// Token: 0x170014FA RID: 5370
		// (get) Token: 0x06008A67 RID: 35431 RVA: 0x00499334 File Offset: 0x00497534
		public float ActualLinearVelocity
		{
			get
			{
				return this.Velocity.magnitude;
			}
		}

		// Token: 0x170014FB RID: 5371
		// (get) Token: 0x06008A68 RID: 35432 RVA: 0x001D46BD File Offset: 0x001D28BD
		// (set) Token: 0x06008A69 RID: 35433 RVA: 0x001D46C5 File Offset: 0x001D28C5
		public float SmoothedPoseLevel
		{
			get
			{
				return this.SmoothedPoseLevel_1;
			}
			set
			{
				this.SmoothedPoseLevel_1 = value;
				this.PlayerAnimatorSetPoseLevel(this.SmoothedPoseLevel);
			}
		}

		// Token: 0x170014FC RID: 5372
		// (get) Token: 0x06008A6A RID: 35434 RVA: 0x001D46DA File Offset: 0x001D28DA
		// (set) Token: 0x06008A6B RID: 35435 RVA: 0x001D46E2 File Offset: 0x001D28E2
		public float SmoothedTilt
		{
			get
			{
				return this.SmoothedTilt_1;
			}
			set
			{
				if (this._player.UsedSimplifiedSkeleton)
				{
					return;
				}
				if (this.InMountedState)
				{
					return;
				}
				this.SmoothedTilt_1 = value;
				this.PlayerAnimatorSetTilt(this.SmoothedTilt);
			}
		}

		// Token: 0x170014FD RID: 5373
		// (get) Token: 0x06008A6C RID: 35436 RVA: 0x001D470E File Offset: 0x001D290E
		public float TiltDiff
		{
			get
			{
				return Math.Abs(this.SmoothedTilt - this.Tilt_1);
			}
		}

		// Token: 0x06008A6D RID: 35437 RVA: 0x001D4722 File Offset: 0x001D2922
		public static MovementContext Create(Player player, Func<IAnimator> animatorGetter, Func<ICharacterController> characterControllerGetter, LayerMask groundMask)
		{
			return MovementContext.Create<MovementContext>(player, animatorGetter, characterControllerGetter, groundMask);
		}

		// Token: 0x06008A6E RID: 35438 RVA: 0x00499350 File Offset: 0x00497550
		public static TMovementContext Create<TMovementContext>(Player player, Func<IAnimator> animatorGetter, Func<ICharacterController> characterControllerGetter, LayerMask groundMask) where TMovementContext : MovementContext, new()
		{
			TMovementContext tmovementContext = Activator.CreateInstance<TMovementContext>();
			tmovementContext._player = player;
			tmovementContext.GroundMask_1 = groundMask;
			tmovementContext.GroundMaskPlusWater = groundMask.AddToMask(new string[]
			{
				"Water"
			});
			tmovementContext.GroundMaskPlusPlayer = groundMask.AddToMask(new string[]
			{
				"Player"
			});
			tmovementContext.GrounderMask = player.Grounder.solver.layers;
			tmovementContext.PlayerTransform_1 = player.PlayerBones.BodyTransform;
			tmovementContext.PlayerAnimator_1 = new PlayerAnimator(animatorGetter);
			tmovementContext.AverageRotationSpeed = new RollingMedian(10);
			tmovementContext.YawLimit_1 = Player.PlayerMovementConstantsClass.FULL_YAW_RANGE;
			tmovementContext.PitchLimit_1 = Player.PlayerMovementConstantsClass.STAND_POSE_ROTATION_PITCH_RANGE;
			tmovementContext.PitchTargetLimit = Player.PlayerMovementConstantsClass.STAND_POSE_ROTATION_PITCH_RANGE;
			tmovementContext.CharacterControllerGetter = characterControllerGetter;
			TMovementContext tmovementContext2 = tmovementContext;
			IPlayerStateContainerBehaviour[] array = BackendConfigAbstractClass.Config.UseSpiritPlayer ? player.Spirit.BodyAnimatorWrapper.GetBehaviours<IPlayerStateContainerBehaviour>() : player._animators[0].GetBehaviours<IPlayerStateContainerBehaviour>();
			MovementContext.smethod_0();
			tmovementContext2.InitMovementStates(array);
			tmovementContext2.method_20(array);
			tmovementContext2.Init();
			tmovementContext2.InitComponents();
			tmovementContext2.ResetFlying();
			return tmovementContext2;
		}

		// Token: 0x06008A6F RID: 35439 RVA: 0x004994BC File Offset: 0x004976BC
		public static void smethod_0()
		{
			EFTHardSettings instance = EFTHardSettings.Instance;
			BackendConfigSettingsClass.InertiaSettings inertia = Singleton<BackendConfigSettingsClass>.Instance.Inertia;
			instance.SpeedLimitAfterFall.MoveKey(0, new Keyframe(inertia.SpeedLimitAfterFallMin.x, inertia.SpeedLimitAfterFallMin.y));
			instance.SpeedLimitAfterFall.MoveKey(1, new Keyframe(inertia.SpeedLimitAfterFallMax.x, inertia.SpeedLimitAfterFallMax.y));
			instance.SpeedLimitDuration.MoveKey(0, new Keyframe(inertia.SpeedLimitDurationMin.x, inertia.SpeedLimitDurationMin.y));
			instance.SpeedLimitDuration.MoveKey(1, new Keyframe(inertia.SpeedLimitDurationMax.x, inertia.SpeedLimitDurationMax.y));
			instance.InertiaTiltCurve.MoveKey(0, new Keyframe(inertia.InertiaTiltCurveMin.x, inertia.InertiaTiltCurveMin.y));
			instance.InertiaTiltCurve.MoveKey(1, new Keyframe(inertia.InertiaTiltCurveMax.x, inertia.InertiaTiltCurveMax.y));
			instance.sprintSpeedInertiaCurve.MoveKey(0, new Keyframe(inertia.SprintSpeedInertiaCurveMin.x, inertia.SprintSpeedInertiaCurveMin.y));
			instance.sprintSpeedInertiaCurve.MoveKey(1, new Keyframe(inertia.SprintSpeedInertiaCurveMax.x, inertia.SprintSpeedInertiaCurveMax.y));
		}

		// Token: 0x06008A70 RID: 35440 RVA: 0x001D472D File Offset: 0x001D292D
		public virtual void InitComponents()
		{
			this.method_6();
		}

		// Token: 0x06008A71 RID: 35441 RVA: 0x00499618 File Offset: 0x00497818
		public void method_6()
		{
			GClass2785 obstacleCollisionFacade_ = new GClass2785(this.PlayerTransform_1.Original, new Func<float>(this.method_29), new Func<Vector2>(this.method_30), new Func<float>(this.method_31));
			this.ObstacleCollisionFacade_1 = obstacleCollisionFacade_;
			this._player.UpdateEvent += this.ObstacleCollisionFacade_1.Tick;
		}

		// Token: 0x06008A72 RID: 35442 RVA: 0x00499680 File Offset: 0x00497880
		public virtual void Init()
		{
			this.PickUpState = this.GetNewState(EPlayerState.Pickup, false);
			this.PickUpState.Name = EPlayerState.Pickup;
			this.PickUpState.AnimatorStateHash = -1;
			this.PlantState = this.GetNewState(EPlayerState.Plant, false);
			this.PlantState.Name = EPlayerState.Plant;
			this.PlantState.AnimatorStateHash = -1;
			this.IdleWeaponMountingState = this.GetNewState(EPlayerState.IdleWeaponMounting, false);
			this.IdleWeaponMountingState.Name = EPlayerState.IdleWeaponMounting;
			this.IdleWeaponMountingState.AnimatorStateHash = -1;
			this.SetCharacterMovementSpeed(this.MaxSpeed, true);
			this.SetPoseLevel(1f, true);
			this.SmoothedPoseLevel = 1f;
			this.AdjustCharacterController(false);
			this.SetTilt(0f, true);
			this.Step = 0;
			this.IsInPronePose_1 = false;
			this.PlayerAnimatorEnableProne(this.IsInPronePose_1);
			this._player.Physical.WeightRelatedValuesUpdated += this.WeightRelatedValuesUpdated;
			this.LeftStanceController_1 = new LeftStanceController(new Action<bool>(this.method_24), new Action(this.method_25), new Func<bool>(this._player.HasFirearmInHands));
			this.UnsubscribeOnStrengthSkillLevelChanged = this.SkillManager.Strength.SkillLevelChanged.Subscribe(new Action(this.method_23));
		}

		// Token: 0x06008A73 RID: 35443 RVA: 0x004997D0 File Offset: 0x004979D0
		public virtual void WeightRelatedValuesUpdated()
		{
			if (this._player.ProceduralWeaponAnimation != null)
			{
				this._player.ProceduralWeaponAnimation.Overweight = this._player.Physical.Overweight;
				this._player.ProceduralWeaponAnimation.UpdateSwayFactors();
				this._player.ProceduralWeaponAnimation.UpdateSwaySettings();
				this._player.ProceduralWeaponAnimation.WeaponFlipSpeed = this.InertiaSettings.WeaponFlipSpeed.Evaluate(this._player.Physical.Inertia);
			}
			this.UpdateCovertEfficiency(this._player.MovementContext.ClampedSpeed, true);
			this.TiltInertia = EFTHardSettings.Instance.InertiaTiltCurve.Evaluate(this._player.Physical.Inertia);
			this.WalkInertia = this.InertiaSettings.WalkInertia.Evaluate(this._player.Physical.Inertia);
			this.SprintBrakeInertia = this.InertiaSettings.SprintBrakeInertia.Evaluate(this._player.Physical.Inertia);
			this._player.HealthController.FallSafeHeight = Mathf.Lerp(Singleton<BackendConfigSettingsClass>.Instance.Health.Falling.SafeHeight, Singleton<BackendConfigSettingsClass>.Instance.Stamina.SafeHeightOverweight, this._player.Physical.Overweight);
			this.PlayerAnimatorTransitionSpeed = this.TransitionSpeed;
			if (this.PoseLevel > this._player.Physical.MaxPoseLevel)
			{
				MovementState movementState = this.CurrentState as MovementState;
				if (movementState != null)
				{
					movementState.ChangePose(this._player.Physical.MaxPoseLevel - this.PoseLevel);
				}
			}
			if (this._player.PoseMemo > this._player.Physical.MaxPoseLevel)
			{
				this._player.PoseMemo = this._player.Physical.MaxPoseLevel;
			}
			float walkSpeedLimit = this._player.Physical.WalkSpeedLimit;
			this.RemoveStateSpeedLimit(Player.ESpeedLimit.Weight);
			if (walkSpeedLimit < 1f)
			{
				this.AddStateSpeedLimit(walkSpeedLimit * this.MaxSpeed, Player.ESpeedLimit.Weight);
			}
			this.UpdateCharacterControllerSpeedLimit();
		}

		// Token: 0x06008A74 RID: 35444 RVA: 0x004999F0 File Offset: 0x00497BF0
		public virtual void Dispose()
		{
			IPlayerStateContainerBehaviour[] movementStates = this.MovementStates;
			for (int i = 0; i < movementStates.Length; i++)
			{
				movementStates[i].Deinit();
			}
			this._player.Physical.WeightRelatedValuesUpdated -= this.WeightRelatedValuesUpdated;
			Action unsubscribeOnStrengthSkillLevelChanged = this.UnsubscribeOnStrengthSkillLevelChanged;
			if (unsubscribeOnStrengthSkillLevelChanged != null)
			{
				unsubscribeOnStrengthSkillLevelChanged();
			}
			this.RotationAction = null;
			Action unsubFromSprintExit = this.UnsubFromSprintExit;
			if (unsubFromSprintExit != null)
			{
				unsubFromSprintExit();
			}
			GClass782 gclass782_ = this.GClass782_0;
			if (gclass782_ != null)
			{
				gclass782_.Dispose();
			}
			this.LeftStanceController_1.Clear();
			this._player.UpdateEvent -= this.ObstacleCollisionFacade_1.Tick;
			this.PlayerAnimator.Dispose();
		}

		// Token: 0x06008A75 RID: 35445 RVA: 0x00499AA4 File Offset: 0x00497CA4
		public void InitMovementStates(IPlayerStateContainerBehaviour[] playerStates)
		{
			this.MovementStates = playerStates;
			IPlayerStateContainerBehaviour[] movementStates = this.MovementStates;
			for (int i = 0; i < movementStates.Length; i++)
			{
				movementStates[i].Init(new Func<EPlayerState, int, bool, BaseMovementState>(this.GetNewStateFabric));
			}
			BaseMovementState encapsulatedState = this.MovementStates[0].EncapsulatedState;
			for (int j = 0; j < this.MovementStates.Length; j++)
			{
				IPlayerStateContainerBehaviour playerStateContainerBehaviour = this.MovementStates[j];
				if (playerStateContainerBehaviour.DefaultState)
				{
					encapsulatedState = playerStateContainerBehaviour.EncapsulatedState;
					IL_6E:
					this.CurrentState = encapsulatedState;
					return;
				}
			}
			goto IL_6E;
		}

		// Token: 0x06008A76 RID: 35446 RVA: 0x001D4735 File Offset: 0x001D2935
		public virtual void Flash(ref Vector3 motion)
		{
		}

		// Token: 0x170014FE RID: 5374
		// (get) Token: 0x06008A77 RID: 35447 RVA: 0x001D4737 File Offset: 0x001D2937
		// (set) Token: 0x06008A78 RID: 35448 RVA: 0x00499B28 File Offset: 0x00497D28
		public MovingPlatform Platform
		{
			get
			{
				return this.Platform_1;
			}
			set
			{
				this.Platform_1 = value;
				bool isOnPlatform;
				if ((isOnPlatform = (this.Platform_1 != null)) != this.IsOnPlatform)
				{
					this.IsOnPlatform = isOnPlatform;
					if (!this.IsOnPlatform)
					{
						this.GetOffFromPlatformTime = Time.time;
					}
				}
			}
		}

		// Token: 0x170014FF RID: 5375
		// (get) Token: 0x06008A79 RID: 35449 RVA: 0x001D473F File Offset: 0x001D293F
		// (set) Token: 0x06008A7A RID: 35450 RVA: 0x001D4747 File Offset: 0x001D2947
		public virtual Vector3 PlatformMotion { get; set; }

		// Token: 0x17001500 RID: 5376
		// (get) Token: 0x06008A7B RID: 35451 RVA: 0x001D4750 File Offset: 0x001D2950
		public bool IsOnPlatformWithCooldown
		{
			get
			{
				return this.IsOnPlatform || Time.time <= this.GetOffFromPlatformTime + 2f;
			}
		}

		// Token: 0x14000202 RID: 514
		// (add) Token: 0x06008A7C RID: 35452 RVA: 0x00499B6C File Offset: 0x00497D6C
		// (remove) Token: 0x06008A7D RID: 35453 RVA: 0x00499BA4 File Offset: 0x00497DA4
		public event Action<CollisionFlags, Vector3> OnMotionApplied;

		// Token: 0x06008A7E RID: 35454 RVA: 0x001D4770 File Offset: 0x001D2970
		public virtual void ApplyApproachMotion(Vector3 motion, float deltaTime)
		{
			this.ApplyMotion(motion, deltaTime);
		}

		// Token: 0x06008A7F RID: 35455 RVA: 0x001D477A File Offset: 0x001D297A
		public virtual void ApplyMotion(Vector3 motion, float deltaTime)
		{
			this.ScheduleDirectApplyMotion = true;
			this.ScheduledMotion = motion;
			this.ScheduledDeltaTime = deltaTime;
		}

		// Token: 0x06008A80 RID: 35456 RVA: 0x001D4791 File Offset: 0x001D2991
		public void AnimatorStatesLateUpdate()
		{
			if (this.ScheduleDirectApplyMotion)
			{
				this.ScheduleDirectApplyMotion = false;
				this.DirectApplyMotion(this.ScheduledMotion, this.ScheduledDeltaTime);
			}
		}

		// Token: 0x06008A81 RID: 35457 RVA: 0x00499BDC File Offset: 0x00497DDC
		public virtual void DirectApplyMotion(Vector3 motion, float deltaTime)
		{
			Vector3 transformPosition = this.TransformPosition;
			this.InputMotion = motion / deltaTime;
			this.Flash(ref motion);
			float speedLimit = this.CharacterController.SpeedLimit;
			bool flag = this.PlatformMotion != Vector3.zero;
			if (flag)
			{
				this.CharacterController.SpeedLimit = -1f;
			}
			CollisionFlags arg = this.CharacterController.Move(motion + this.PlatformMotion, deltaTime);
			if (flag)
			{
				this.CharacterController.SpeedLimit = speedLimit;
			}
			if (this.Platform == null)
			{
				this.method_8(deltaTime);
			}
			this.method_1(motion);
			if (this.GClass782_0 != null && this.GClass782_0.UseAsyncMoveValidation)
			{
				this.ImpostorCCLateUpdRequested = true;
				return;
			}
			Action<CollisionFlags, Vector3> onMotionApplied = this.OnMotionApplied;
			if (onMotionApplied == null)
			{
				return;
			}
			onMotionApplied(arg, motion);
		}

		// Token: 0x06008A82 RID: 35458 RVA: 0x00499CA8 File Offset: 0x00497EA8
		public void method_7()
		{
			if (this.ImpostorCCLateUpdRequested)
			{
				this.ImpostorCCLateUpdRequested = false;
				CollisionFlags arg = this.GClass782_0.UpdateDelayedMoveLogic();
				Action<CollisionFlags, Vector3> onMotionApplied = this.OnMotionApplied;
				if (onMotionApplied == null)
				{
					return;
				}
				onMotionApplied(arg, Vector3.zero);
			}
		}

		// Token: 0x06008A83 RID: 35459 RVA: 0x001D47B4 File Offset: 0x001D29B4
		public bool ValidateMotion()
		{
			if (this.MotionFrame == Time.frameCount)
			{
				return false;
			}
			this.MotionFrame = Time.frameCount;
			return true;
		}

		// Token: 0x06008A84 RID: 35460 RVA: 0x001D47D1 File Offset: 0x001D29D1
		public void method_8(float deltaTime)
		{
			this.PlatformMotion = GClass842.Vector3Zero;
		}

		// Token: 0x06008A85 RID: 35461 RVA: 0x00499CE8 File Offset: 0x00497EE8
		public virtual void ApplyRotation(Quaternion rotation)
		{
			this.PlayerTransform_1.rotation = rotation;
			this.HandsToBodyAngle_1 = Mathf.DeltaAngle(360f + this.PlayerTransform_1.eulerAngles.y, 360f + this.Yaw);
			this._player.MyHandsToBodyAngle = this.HandsToBodyAngle_1;
			if (this.CurrentState.AnimatorStateHash == PlayerAnimator.TURN_LEFT_90_AIM_HASH)
			{
				this.HandsToBodyAngle_1 += this._player.BodyAnimatorCommon.GetFloat(PlayerAnimator.TURN);
			}
			else if (this.CurrentState.AnimatorStateHash == PlayerAnimator.TURN_RIGHT_90_AIM_HASH)
			{
				this.HandsToBodyAngle_1 -= this._player.BodyAnimatorCommon.GetFloat(PlayerAnimator.TURN);
			}
			this.UpdateAnimatorRotationParameters();
		}

		// Token: 0x06008A86 RID: 35462 RVA: 0x001D47DE File Offset: 0x001D29DE
		public void UpdateStationaryDeltaAngle()
		{
			this.UpdateDeltaAngle();
		}

		// Token: 0x06008A87 RID: 35463 RVA: 0x001D47E6 File Offset: 0x001D29E6
		public virtual void UpdateDeltaAngle()
		{
			this.HandsToBodyAngle_1 = Mathf.DeltaAngle(360f + this.PlayerTransform_1.eulerAngles.y, 360f + this.Yaw);
			this.UpdateAnimatorRotationParameters();
		}

		// Token: 0x06008A88 RID: 35464 RVA: 0x001D481B File Offset: 0x001D2A1B
		public virtual void UpdateAnimatorRotationParameters()
		{
			this.PlayerAnimatorSetDeltaRotation(this.HandsToBodyAngle_1);
			this.PlayerAnimatorSetAimAngle(this.Pitch - this.SurfacePitch_1);
		}

		// Token: 0x17001501 RID: 5377
		// (get) Token: 0x06008A89 RID: 35465 RVA: 0x001D483C File Offset: 0x001D2A3C
		public Quaternion TransformRotation
		{
			get
			{
				return this.PlayerTransform_1.rotation;
			}
		}

		// Token: 0x17001502 RID: 5378
		// (get) Token: 0x06008A8A RID: 35466 RVA: 0x001D4849 File Offset: 0x001D2A49
		// (set) Token: 0x06008A8B RID: 35467 RVA: 0x001D4856 File Offset: 0x001D2A56
		public Vector3 TransformPosition
		{
			get
			{
				return this.PlayerTransform_1.position;
			}
			set
			{
				this.PlayerTransform_1.position = value;
			}
		}

		// Token: 0x17001503 RID: 5379
		// (get) Token: 0x06008A8C RID: 35468 RVA: 0x001D4864 File Offset: 0x001D2A64
		public Vector3 TransformForwardVector
		{
			get
			{
				return this.PlayerTransform_1.forward;
			}
		}

		// Token: 0x06008A8D RID: 35469 RVA: 0x001D4871 File Offset: 0x001D2A71
		public Vector3 TransformVector(Vector3 vector3)
		{
			return this.PlayerTransform_1.TransformVector(vector3);
		}

		// Token: 0x06008A8E RID: 35470 RVA: 0x001D487F File Offset: 0x001D2A7F
		public Vector3 InverseTransformVector(Vector3 vector3)
		{
			return this.PlayerTransform_1.InverseTransformVector(vector3);
		}

		// Token: 0x06008A8F RID: 35471 RVA: 0x001D488D File Offset: 0x001D2A8D
		public Vector3 InverseTransformPoint(Vector3 vector3)
		{
			return this.PlayerTransform_1.InverseTransformPoint(vector3);
		}

		// Token: 0x17001504 RID: 5380
		// (get) Token: 0x06008A90 RID: 35472 RVA: 0x001D489B File Offset: 0x001D2A9B
		public BifacialTransform PlayerTransform
		{
			get
			{
				return this.PlayerTransform_1;
			}
		}

		// Token: 0x17001505 RID: 5381
		// (get) Token: 0x06008A91 RID: 35473 RVA: 0x001D48A3 File Offset: 0x001D2AA3
		public bool IsAI
		{
			get
			{
				return this._player.AIData != null && this._player.AIData.IsAI;
			}
		}

		// Token: 0x06008A92 RID: 35474 RVA: 0x001D48C4 File Offset: 0x001D2AC4
		public void AddRotaionDelta(float rotationDelta)
		{
			this.AverageRotationSpeed.AddValue(rotationDelta);
		}

		// Token: 0x17001506 RID: 5382
		// (get) Token: 0x06008A93 RID: 35475 RVA: 0x001D48D2 File Offset: 0x001D2AD2
		public float MaxSpeed
		{
			get
			{
				return Singleton<BackendConfigSettingsClass>.Instance.WalkSpeed.Evaluate((float)this.SkillManager.Strength.SummaryLevel / 60f);
			}
		}

		// Token: 0x17001507 RID: 5383
		// (get) Token: 0x06008A94 RID: 35476 RVA: 0x001D48FA File Offset: 0x001D2AFA
		public float SprintingSpeed
		{
			get
			{
				return Singleton<BackendConfigSettingsClass>.Instance.SprintSpeed.Evaluate((float)this.SkillManager.Strength.SummaryLevel / 60f);
			}
		}

		// Token: 0x17001508 RID: 5384
		// (get) Token: 0x06008A95 RID: 35477 RVA: 0x001D4922 File Offset: 0x001D2B22
		public float PreviousYaw
		{
			get
			{
				return this.PreviousRotation.x;
			}
		}

		// Token: 0x17001509 RID: 5385
		// (get) Token: 0x06008A96 RID: 35478 RVA: 0x001D492F File Offset: 0x001D2B2F
		public float HandsToBodyAngle
		{
			get
			{
				return this.HandsToBodyAngle_1;
			}
		}

		// Token: 0x1700150A RID: 5386
		// (get) Token: 0x06008A97 RID: 35479 RVA: 0x001D4937 File Offset: 0x001D2B37
		// (set) Token: 0x06008A98 RID: 35480 RVA: 0x001D4944 File Offset: 0x001D2B44
		public float TrunkRotationLimit
		{
			get
			{
				return this._player.TrunkRotationLimit;
			}
			set
			{
				this._player.TrunkRotationLimit = value;
			}
		}

		// Token: 0x1700150B RID: 5387
		// (get) Token: 0x06008A99 RID: 35481 RVA: 0x001D4952 File Offset: 0x001D2B52
		// (set) Token: 0x06008A9A RID: 35482 RVA: 0x001D495A File Offset: 0x001D2B5A
		public Vector2 PitchLimit
		{
			get
			{
				return this.PitchLimit_1;
			}
			set
			{
				this.PitchLimit_1 = value;
			}
		}

		// Token: 0x1700150C RID: 5388
		// (get) Token: 0x06008A9B RID: 35483 RVA: 0x001D4963 File Offset: 0x001D2B63
		// (set) Token: 0x06008A9C RID: 35484 RVA: 0x001D496B File Offset: 0x001D2B6B
		public Vector2 MovementDirection
		{
			get
			{
				return this.MovementDirection_1;
			}
			set
			{
				this.MovementDirection_1 = value;
				this.PlayerAnimatorSetMovementDirection(this.MovementDirection_1);
			}
		}

		// Token: 0x1700150D RID: 5389
		// (get) Token: 0x06008A9D RID: 35485 RVA: 0x001D4980 File Offset: 0x001D2B80
		public Vector3 AbsoluteMovementDirection
		{
			get
			{
				return this.PlayerTransform.TransformVector(new Vector3(this.MovementDirection.x, 0f, this.MovementDirection.y));
			}
		}

		// Token: 0x06008A9E RID: 35486 RVA: 0x001D49AD File Offset: 0x001D2BAD
		public void UpdatePoseAfterProne()
		{
			this.SetPoseLevel(this._player.PoseMemo, false);
		}

		// Token: 0x06008A9F RID: 35487 RVA: 0x00499DB0 File Offset: 0x00497FB0
		public bool SetPoseLevel(float poseLevel, bool force = false)
		{
			if (this.CurrentState.Name == EPlayerState.ClimbOver || this.CurrentState.Name == EPlayerState.ClimbUp)
			{
				return false;
			}
			if (Math.Abs(this.PoseLevel_1 - poseLevel) < 1E-45f)
			{
				return true;
			}
			if (!this.CanStandAt(poseLevel))
			{
				return false;
			}
			bool prone = this.CurrentState.Name == EPlayerState.ProneIdle || this.CurrentState.Name == EPlayerState.ProneMove || this.CurrentState.Name == EPlayerState.Transit2Prone;
			float height;
			Vector3 center;
			MovementContext.CalculatePoseLevelValues(poseLevel, this._player.Physical.MaxPoseLevel, this.CharacterController.center, this.CharacterController.skinWidth, prone, out this.PoseLevel_1, out height, out center);
			if (!force && this.PoseLevel_1 >= this._player.Physical.MaxPoseLevel && this.StraightenTimer_1 + 2f > Time.time)
			{
				this._player.ExecuteSkill(new Action(this.method_32));
			}
			Action<float, int> onSmoothedPoseLevelChange = this.OnSmoothedPoseLevelChange;
			if (onSmoothedPoseLevelChange != null)
			{
				onSmoothedPoseLevelChange(this.IsInPronePose ? -0.35f : this.PoseLevel_1, this.CovertNoiseLevel);
			}
			this.CharacterController.height = height;
			this.CharacterController.center = center;
			Action<int> onPoseChanged = this.OnPoseChanged;
			if (onPoseChanged != null)
			{
				onPoseChanged(this.PoseToInt);
			}
			if (force)
			{
				this.SmoothedPoseLevel = this.PoseLevel_1;
			}
			return true;
		}

		// Token: 0x1700150E RID: 5390
		// (get) Token: 0x06008AA0 RID: 35488 RVA: 0x001D49C2 File Offset: 0x001D2BC2
		public float TransitionSpeed
		{
			get
			{
				return this._player.Physical.TransitionSpeed;
			}
		}

		// Token: 0x06008AA1 RID: 35489 RVA: 0x00499F1C File Offset: 0x0049811C
		public static void CalculatePoseLevelValues(float poseLevel, float maxPoseLevel, Vector3 characterControllerCenter, float characterControllerSkinWidth, bool prone, out float poseLevelResult, out float characterControllerHeight, out Vector3 characterControllerCenterResult)
		{
			poseLevelResult = Mathf.Clamp(poseLevel, 0f, maxPoseLevel);
			characterControllerHeight = (prone ? 0.3f : Mathf.Lerp(1.2f, 1.6f, poseLevelResult));
			characterControllerCenterResult = new Vector3(characterControllerCenter.x, prone ? (0.35f + characterControllerSkinWidth) : Mathf.Lerp(MovementContext.CCCenterPoseLevel.x + characterControllerSkinWidth, MovementContext.CCCenterPoseLevel.y + characterControllerSkinWidth, poseLevelResult), characterControllerCenter.z);
		}

		// Token: 0x06008AA2 RID: 35490 RVA: 0x00499FA0 File Offset: 0x004981A0
		public static void CalculatePoseLevelValues(float poseLevel, Vector3 characterControllerCenter, float characterControllerSkinWidth, bool prone, out float characterControllerHeight, out Vector3 characterControllerCenterResult)
		{
			characterControllerHeight = (prone ? 0.3f : Mathf.Lerp(1.2f, 1.6f, poseLevel));
			characterControllerCenterResult = new Vector3(characterControllerCenter.x, prone ? (0.35f + characterControllerSkinWidth) : Mathf.Lerp(MovementContext.CCCenterPoseLevel.x + characterControllerSkinWidth, MovementContext.CCCenterPoseLevel.y + characterControllerSkinWidth, poseLevel), characterControllerCenter.z);
		}

		// Token: 0x06008AA3 RID: 35491 RVA: 0x0049A00C File Offset: 0x0049820C
		public void AdjustCharacterController(bool prone)
		{
			float height;
			Vector3 center;
			MovementContext.CalculatePoseLevelValues(this.PoseLevel_1, this._player.Physical.MaxPoseLevel, this.CharacterController.center, this.CharacterController.skinWidth, prone, out this.PoseLevel_1, out height, out center);
			this.CharacterController.center = center;
			this.CharacterController.height = height;
			this.CharacterController.stepOffset = (prone ? 0.15f : 0.25f);
			this.CharacterController.slopeLimit = (prone ? 45f : 60f);
		}

		// Token: 0x1700150F RID: 5391
		// (get) Token: 0x06008AA4 RID: 35492 RVA: 0x001D49D9 File Offset: 0x001D2BD9
		public Vector3 PlayerColliderCenter
		{
			get
			{
				return this.PlayerTransform.TransformPoint(this.CharacterController.center);
			}
		}

		// Token: 0x06008AA5 RID: 35493 RVA: 0x001D49F1 File Offset: 0x001D2BF1
		public Vector3 PlayerColliderCenterOfHeight(float h)
		{
			return this.PlayerTransform.TransformPoint(new Vector3(this.CharacterController.center.x, h, this.CharacterController.center.z));
		}

		// Token: 0x06008AA6 RID: 35494 RVA: 0x001D4A24 File Offset: 0x001D2C24
		public Vector3 PlayerColliderPointOnCenterAxis(float relativeHeight)
		{
			return this.PlayerTransform.TransformPoint(new Vector3(this.CharacterController.center.x, this.CharacterController.height * relativeHeight, this.CharacterController.center.z));
		}

		// Token: 0x06008AA7 RID: 35495 RVA: 0x0049A0A4 File Offset: 0x004982A4
		public virtual void SmoothPoseLevel(float deltaTime)
		{
			float num;
			if (this._currentPoseInertia > 1E-45f)
			{
				num = Mathf.Max(Mathf.Min(this.PoseLevel_1, 0.1f), this.PoseLevel_1 - this._currentPoseInertia);
				this._currentPoseInertia = this.PoseInertia * EFTHardSettings.Instance.PoseInertiaDamp.Evaluate(Time.time - this.InertiaAppliedTime);
			}
			else
			{
				num = this.PoseLevel_1;
			}
			float num2 = num - this.SmoothedPoseLevel;
			if (num2.IsZero())
			{
				return;
			}
			if (Mathf.Abs(num2) > 0.001f)
			{
				float t = (num2 > 0f) ? (deltaTime * EFTHardSettings.Instance.POSE_CHANGING_SPEED * this._player.Physical.PoseLevelIncreaseSpeed.Value) : (deltaTime * EFTHardSettings.Instance.POSE_CHANGING_SPEED * this._player.Physical.PoseLevelDecreaseSpeed.Value);
				float num3 = Mathf.Lerp(this.SmoothedPoseLevel, num, t);
				num2 = num3 - this.SmoothedPoseLevel;
				if (num2 > 0f)
				{
					this.AccumulatedDeltaPose += num2;
					int num4 = (int)(this.AccumulatedDeltaPose / EFTHardSettings.Instance.DELTA_LEVEL / 3f);
					if (num4 > 0)
					{
						this._player.Physical.ConsumePoseLevelChange((float)num4 / 3f);
						this.AccumulatedDeltaPose -= (float)num4 * EFTHardSettings.Instance.DELTA_LEVEL / 3f;
					}
				}
				this.SmoothedPoseLevel = num3;
				return;
			}
			this.SmoothedPoseLevel = this.PoseLevel_1;
		}

		// Token: 0x06008AA8 RID: 35496 RVA: 0x0049A220 File Offset: 0x00498420
		public virtual float GetPenetrationDepth(Vector3? axis = null, float extraCastLn = 0f)
		{
			Ray ray = new Ray(this.PlayerColliderCenter, axis ?? this.ForwardProjectionOnSurface);
			float num = this.CharacterController.radius + extraCastLn;
			Debug.DrawRay(ray.origin, ray.direction * num, Color.yellow, 5f);
			RaycastHit raycastHit;
			if (Physics.Raycast(ray, out raycastHit, num, this.GroundMask_1, QueryTriggerInteraction.Ignore))
			{
				return num - raycastHit.distance;
			}
			return 0f;
		}

		// Token: 0x06008AA9 RID: 35497 RVA: 0x0049A2AC File Offset: 0x004984AC
		public virtual float GetSpherePenetrationDepth(Vector3? axis = null, float radius = 0.1f, float extraCastLn = 0f)
		{
			Ray ray = new Ray(this.PlayerColliderCenter, axis ?? this.ForwardProjectionOnSurface);
			float num = this.CharacterController.radius + extraCastLn;
			RaycastHit raycastHit;
			if (Physics.SphereCast(ray, radius, out raycastHit, num, this.GroundMaskPlusWater, QueryTriggerInteraction.Ignore))
			{
				return num - raycastHit.distance;
			}
			return 0f;
		}

		// Token: 0x06008AAA RID: 35498 RVA: 0x001D4A63 File Offset: 0x001D2C63
		public virtual bool CanProneTilt(int direction)
		{
			return this.CanRoll(direction, EFTHardSettings.Instance.ProneTiltCheckShift, EFTHardSettings.Instance.ProneTiltCheckSize) || this.CanRoll(-direction, EFTHardSettings.Instance.ProneTiltCheckShift, EFTHardSettings.Instance.ProneTiltCheckSize);
		}

		// Token: 0x06008AAB RID: 35499 RVA: 0x001D4AA0 File Offset: 0x001D2CA0
		public virtual bool CanRoll(int direction)
		{
			return this.CanRoll(direction, EFTHardSettings.Instance.RollCheckShift, EFTHardSettings.Instance.RollCheckSize);
		}

		// Token: 0x06008AAC RID: 35500 RVA: 0x0049A314 File Offset: 0x00498514
		public bool CanRoll(int direction, Vector3 shift, Vector3 size)
		{
			float rollCheckGroundCastLength = EFTHardSettings.Instance.RollCheckGroundCastLength;
			shift.x = ((direction > 0) ? Mathf.Abs(shift.x) : (-Mathf.Abs(shift.x)));
			Quaternion quaternion = Quaternion.Euler(0f, this.Yaw, 0f) * Quaternion.Euler(this.SurfacePitch, 0f, 0f);
			Vector3 vector = new Vector3(this.TransformPosition.x, this.RibcagePosition().y, this.TransformPosition.z) + quaternion * shift;
			return !this.LegacyTwoPointSteadyGroundCheck(vector, rollCheckGroundCastLength) && !Physics.CheckBox(vector, size / 2f, quaternion, this.GroundMaskPlusWater, QueryTriggerInteraction.Ignore);
		}

		// Token: 0x06008AAD RID: 35501 RVA: 0x0049A3E0 File Offset: 0x004985E0
		public virtual bool HeadBump(float velocity)
		{
			velocity = Mathf.Max(0f, velocity);
			return Physics.CheckSphere(this._player.Position + (this.CharacterController.height - 0.2f + 0.1f + velocity * 2f) * Vector3.up, 0.2f, this.GroundMask_1, QueryTriggerInteraction.Ignore);
		}

		// Token: 0x06008AAE RID: 35502 RVA: 0x0049A44C File Offset: 0x0049864C
		public bool LegacyTwoPointSteadyGroundCheck(Vector3 origin, float castLn)
		{
			float num = 0f;
			if (Physics.Raycast(origin, Vector3.down, out this.PredictionHit, castLn, this.GroundMaskPlusWater))
			{
				if (this.PredictionHit.collider.gameObject.layer == LayerMask.NameToLayer("Water"))
				{
					return true;
				}
				num = this.PredictionHit.normal.y;
			}
			if (num < 0.707f && Physics.Raycast(origin + this.PlayerTransform.forward * 0.1f, Vector3.down, out this.PredictionHit, castLn, this.GroundMask_1))
			{
				num = this.PredictionHit.normal.y;
			}
			return num < 0.707f;
		}

		// Token: 0x06008AAF RID: 35503 RVA: 0x0049A50C File Offset: 0x0049870C
		public virtual bool OverlapOrHasNoGround(float depth, Vector3? axis = null, float width = 0f, float heightDivider = 4f, float extraCastLn = 0f)
		{
			Vector3 a = axis ?? this.ForwardProjectionOnSurface;
			Vector3 vector = this.PlayerColliderCenter + (this.CharacterController.radius + depth / 2f) * a;
			width = ((width > 0f) ? width : (this.CharacterController.radius / 2f));
			heightDivider = this.CharacterController.height / heightDivider;
			float num = this.CharacterController.height / 2f + 0.3f + (1f - this.SurfaceNormal.y);
			return Physics.OverlapBoxNonAlloc(vector, new Vector3(width, heightDivider, depth / 2f), this.OverlapColliders, this._player.PlayerBones.AnimatedTransform.rotation, this.GroundMaskPlusWater, QueryTriggerInteraction.Ignore) > 0 || this.LegacyTwoPointSteadyGroundCheck(vector, num + extraCastLn);
		}

		// Token: 0x06008AB0 RID: 35504 RVA: 0x0049A604 File Offset: 0x00498804
		public virtual bool HasGround(float depth, Vector3? axis = null, float extraCastLn = 0f)
		{
			Vector3 a = axis ?? this.ForwardProjectionOnSurface;
			Vector3 origin = this.PlayerColliderCenter + (this.CharacterController.radius + depth / 2f) * a;
			float num = this.CharacterController.height / 2f + 0.3f + (1f - this.SurfaceNormal.y);
			return !this.LegacyTwoPointSteadyGroundCheck(origin, num + extraCastLn);
		}

		// Token: 0x14000203 RID: 515
		// (add) Token: 0x06008AB1 RID: 35505 RVA: 0x0049A688 File Offset: 0x00498888
		// (remove) Token: 0x06008AB2 RID: 35506 RVA: 0x0049A6C0 File Offset: 0x004988C0
		public event Action<float> OnTiltChanged;

		// Token: 0x14000204 RID: 516
		// (add) Token: 0x06008AB3 RID: 35507 RVA: 0x0049A6F8 File Offset: 0x004988F8
		// (remove) Token: 0x06008AB4 RID: 35508 RVA: 0x0049A730 File Offset: 0x00498930
		public event Action<float> StationaryTiltChanged;

		// Token: 0x06008AB5 RID: 35509 RVA: 0x001D4ABD File Offset: 0x001D2CBD
		public void SetBlindFire(float blind)
		{
			this.PlayerAnimatorSetBlindFire(blind);
		}

		// Token: 0x06008AB6 RID: 35510 RVA: 0x0049A768 File Offset: 0x00498968
		public void SetTilt(float tilt, bool force = false)
		{
			float tilt_ = this.Tilt_1;
			this.Tilt_1 = Mathf.Clamp(tilt, -5f, 5f);
			if (force)
			{
				this.SmoothedTilt = this.Tilt_1;
			}
			if (this.OnTiltChanged != null && !Mathf.Approximately(tilt_, this.Tilt_1))
			{
				this.OnTiltChanged(this.Tilt_1);
			}
		}

		// Token: 0x17001510 RID: 5392
		// (get) Token: 0x06008AB7 RID: 35511 RVA: 0x0049A7C8 File Offset: 0x004989C8
		public float CovertMovementVolume
		{
			get
			{
				if (!this.SoftSurface)
				{
					return 1f - this._player.Skills.CovertMovementLoud;
				}
				return 1f - this._player.Skills.CovertMovementSoundVolume;
			}
		}

		// Token: 0x17001511 RID: 5393
		// (get) Token: 0x06008AB8 RID: 35512 RVA: 0x0049A814 File Offset: 0x00498A14
		public int CovertNoiseLevel
		{
			get
			{
				if (this.IsInPronePose)
				{
					return 1;
				}
				if (this.IsSprintEnabled)
				{
					return 2;
				}
				if (this.CovertEfficiency > 0.9f)
				{
					return 0;
				}
				if (this.PoseLevel > 0.01f && this.ClampedSpeed / this.MaxSpeed > 0.8f)
				{
					return 2;
				}
				return 1;
			}
		}

		// Token: 0x17001512 RID: 5394
		// (get) Token: 0x06008AB9 RID: 35513 RVA: 0x0049A868 File Offset: 0x00498A68
		public float CovertMovementVolumeBySpeed
		{
			get
			{
				if (!this.SoftSurface)
				{
					return 1f - this._player.Skills.CovertMovementLoud * this.CovertEfficiency;
				}
				return 1f - this._player.Skills.CovertMovementSoundVolume * this.CovertEfficiency;
			}
		}

		// Token: 0x17001513 RID: 5395
		// (get) Token: 0x06008ABA RID: 35514 RVA: 0x001D4AC6 File Offset: 0x001D2CC6
		public float CovertEquipmentNoise
		{
			get
			{
				return 1f + this.Overweight - this._player.Skills.CovertMovementEquipment;
			}
		}

		// Token: 0x06008ABB RID: 35515 RVA: 0x0049A8C4 File Offset: 0x00498AC4
		public void UpdateCovertEfficiency(float speed, bool force = false)
		{
			if (!force && (double)Mathf.Abs(speed - this.LastSpeedCovertCheck) < 0.01)
			{
				return;
			}
			float num = 0.4f * this._player.Skills.CovertMovementSpeed;
			this.CovertEfficiency = (this.PhysicalConditionContainsAny(EPhysicalCondition.LeftLegDamaged | EPhysicalCondition.RightLegDamaged) ? 0f : (Mathf.InverseLerp(num, num - 0.2f, speed / this.MaxSpeed) * (1f - this._player.Physical.WalkOverweight)));
			this.LastSpeedCovertCheck = speed;
		}

		// Token: 0x06008ABC RID: 35516 RVA: 0x0049A954 File Offset: 0x00498B54
		public virtual void SetCharacterMovementSpeed(float characterMovementSpeed, bool force = false)
		{
			this.CharacterMovementSpeed = Mathf.Clamp(characterMovementSpeed, 0f, this.MaxSpeed);
			this.UpdateCovertEfficiency(this.ClampedSpeed, false);
			this.RelativeSpeed = this.CharacterMovementSpeed / this.MaxSpeed;
			if (force)
			{
				this.CharacterMovementSpeed = characterMovementSpeed;
				this.SmoothedCharacterMovementSpeed = this.ClampedSpeed;
			}
		}

		// Token: 0x17001514 RID: 5396
		// (get) Token: 0x06008ABD RID: 35517 RVA: 0x001D4AEA File Offset: 0x001D2CEA
		public float ClampedSpeed
		{
			get
			{
				return this.ClampSpeed(this.CharacterMovementSpeed);
			}
		}

		// Token: 0x17001515 RID: 5397
		// (get) Token: 0x06008ABE RID: 35518 RVA: 0x001D4AF8 File Offset: 0x001D2CF8
		// (set) Token: 0x06008ABF RID: 35519 RVA: 0x001D4B00 File Offset: 0x001D2D00
		public float CharacterMovementSpeed { get; set; }

		// Token: 0x17001516 RID: 5398
		// (get) Token: 0x06008AC0 RID: 35520 RVA: 0x001D4B09 File Offset: 0x001D2D09
		public float PoseLevel
		{
			get
			{
				return this.PoseLevel_1;
			}
		}

		// Token: 0x17001517 RID: 5399
		// (get) Token: 0x06008AC1 RID: 35521 RVA: 0x001D4B11 File Offset: 0x001D2D11
		public float Tilt
		{
			get
			{
				return this.Tilt_1;
			}
		}

		// Token: 0x17001518 RID: 5400
		// (get) Token: 0x06008AC2 RID: 35522 RVA: 0x001D4B19 File Offset: 0x001D2D19
		public Vector2 YawLimit
		{
			get
			{
				return this.YawLimit_1;
			}
		}

		// Token: 0x17001519 RID: 5401
		// (get) Token: 0x06008AC3 RID: 35523 RVA: 0x001D4B21 File Offset: 0x001D2D21
		public float SurfacePitch
		{
			get
			{
				return this.SurfacePitch_1;
			}
		}

		// Token: 0x06008AC4 RID: 35524 RVA: 0x0049A9B0 File Offset: 0x00498BB0
		public Vector2 ClampRotation(Vector2 rotation)
		{
			return new Vector2(GClass842.ClampAngle360Sensitive(rotation.x, this.YawLimit_1.x, this.YawLimit_1.y), GClass842.ClampAngle(rotation.y, this.PitchLimit_1.x + this.SurfacePitch_1, this.PitchLimit_1.y + this.SurfacePitch_1));
		}

		// Token: 0x1700151A RID: 5402
		// (get) Token: 0x06008AC5 RID: 35525 RVA: 0x001D4B29 File Offset: 0x001D2D29
		// (set) Token: 0x06008AC6 RID: 35526 RVA: 0x001D4B31 File Offset: 0x001D2D31
		public Vector2 CachedRotation
		{
			get
			{
				return this.CachedRotation_1;
			}
			set
			{
				this.CachedRotation_1 = this.ClampRotation(value);
			}
		}

		// Token: 0x1700151B RID: 5403
		// (get) Token: 0x06008AC7 RID: 35527 RVA: 0x001D4B40 File Offset: 0x001D2D40
		// (set) Token: 0x06008AC8 RID: 35528 RVA: 0x0049AA14 File Offset: 0x00498C14
		public Vector2 Rotation
		{
			get
			{
				if (BackendConfigAbstractClass.Config.UseSpiritPlayer && this._player.Spirit.IsActive)
				{
					return this._player.Spirit.LookRotation;
				}
				return this.Rotation_1;
			}
			set
			{
				this.method_11(this.Rotation_1);
				Vector2 rotation = this.ClampRotation(value);
				this.method_9(rotation);
				this.AverageRotationX.AddValue((double)(this.Yaw - this.PreviousRotation.x));
				this._player.ProceduralWeaponAnimation.Pitch = this.Pitch;
				this.MyRotation = this.ClampRotation(value);
				float num = Mathf.DeltaAngle(360f + this.MyTransformRotation.eulerAngles.y, 360f + this.MyRotation.x);
				if (Mathf.Abs(num) > EFTHardSettings.Instance.HANDS_TO_BODY_MAX_ANGLE)
				{
					float y = Mathf.DeltaAngle((float)Math.Sign(num) * EFTHardSettings.Instance.HANDS_TO_BODY_MAX_ANGLE, num);
					this.MyTransformRotation *= Quaternion.Euler(0f, y, 0f);
				}
			}
		}

		// Token: 0x1700151C RID: 5404
		// (get) Token: 0x06008AC9 RID: 35529 RVA: 0x001D4B77 File Offset: 0x001D2D77
		public Vector3 LookDirection
		{
			get
			{
				return this.LookDirection_1;
			}
		}

		// Token: 0x1700151D RID: 5405
		// (get) Token: 0x06008ACA RID: 35530 RVA: 0x001D4B7F File Offset: 0x001D2D7F
		public Vector3 PlayerRealForward
		{
			get
			{
				return this.PlayerRealForward_1;
			}
		}

		// Token: 0x1700151E RID: 5406
		// (get) Token: 0x06008ACB RID: 35531 RVA: 0x0049AAF8 File Offset: 0x00498CF8
		public Vector3 PlayerRealRight
		{
			get
			{
				return Vector3.Cross(this.PlayerRealForward_1, Vector3.up).normalized;
			}
		}

		// Token: 0x1700151F RID: 5407
		// (get) Token: 0x06008ACC RID: 35532 RVA: 0x001D4B87 File Offset: 0x001D2D87
		// (set) Token: 0x06008ACD RID: 35533 RVA: 0x001D4BBE File Offset: 0x001D2DBE
		public Vector2 PreviousRotation
		{
			get
			{
				if (BackendConfigAbstractClass.Config.UseSpiritPlayer && this._player.Spirit.IsActive)
				{
					return this._player.Spirit.PreviousLookRotation;
				}
				return this.PreviousRotation_1;
			}
			set
			{
				this.method_11(value);
			}
		}

		// Token: 0x06008ACE RID: 35534 RVA: 0x001D4BC7 File Offset: 0x001D2DC7
		public void method_9(Vector2 rotation)
		{
			if (BackendConfigAbstractClass.Config.UseSpiritPlayer && this._player.Spirit.IsActive)
			{
				this._player.Spirit.LookRotation = rotation;
			}
			else
			{
				this.Rotation_1 = rotation;
			}
			this.method_10();
		}

		// Token: 0x06008ACF RID: 35535 RVA: 0x0049AB20 File Offset: 0x00498D20
		public void method_10()
		{
			this.LookDirection_1 = Quaternion.Euler(this.Rotation.y, this.Rotation.x, 0f) * Vector3.forward;
			this.PlayerRealForward_1 = Quaternion.Euler(0f, this.Rotation.x, 0f) * Vector3.forward;
		}

		// Token: 0x06008AD0 RID: 35536 RVA: 0x001D4C07 File Offset: 0x001D2E07
		public void method_11(Vector2 rotation)
		{
			if (BackendConfigAbstractClass.Config.UseSpiritPlayer && this._player.Spirit.IsActive)
			{
				this._player.Spirit.PreviousLookRotation = rotation;
				return;
			}
			this.PreviousRotation_1 = rotation;
		}

		// Token: 0x06008AD1 RID: 35537 RVA: 0x001D4C40 File Offset: 0x001D2E40
		public void SetDirectlyLookRotations(Vector2 current, Vector2 previous)
		{
			this.Rotation_1 = current;
			this.PreviousRotation_1 = previous;
			this.method_10();
		}

		// Token: 0x06008AD2 RID: 35538 RVA: 0x0049AB88 File Offset: 0x00498D88
		public void RestorePreviousYaw()
		{
			if (BackendConfigAbstractClass.Config.UseSpiritPlayer && this._player.Spirit.IsActive)
			{
				this._player.Spirit.LookRotation.x = this._player.Spirit.PreviousLookRotation.x;
			}
			else
			{
				this.Rotation_1.x = this.PreviousRotation_1.x;
			}
			this.method_10();
		}

		// Token: 0x17001520 RID: 5408
		// (get) Token: 0x06008AD3 RID: 35539 RVA: 0x001D4C56 File Offset: 0x001D2E56
		public float Yaw
		{
			get
			{
				return this.Rotation.x;
			}
		}

		// Token: 0x17001521 RID: 5409
		// (get) Token: 0x06008AD4 RID: 35540 RVA: 0x001D4C63 File Offset: 0x001D2E63
		public float Pitch
		{
			get
			{
				return this.Rotation.y;
			}
		}

		// Token: 0x17001522 RID: 5410
		// (get) Token: 0x06008AD5 RID: 35541 RVA: 0x001D4C70 File Offset: 0x001D2E70
		// (set) Token: 0x06008AD6 RID: 35542 RVA: 0x001D4C78 File Offset: 0x001D2E78
		public bool IsGrounded
		{
			get
			{
				return this.IsGrounded_1;
			}
			set
			{
				this.IsGrounded_1 = value;
			}
		}

		// Token: 0x17001523 RID: 5411
		// (get) Token: 0x06008AD7 RID: 35543 RVA: 0x001D4C81 File Offset: 0x001D2E81
		// (set) Token: 0x06008AD8 RID: 35544 RVA: 0x001D4C89 File Offset: 0x001D2E89
		public Vector3 SurfaceNormal { get; set; }

		// Token: 0x17001524 RID: 5412
		// (get) Token: 0x06008AD9 RID: 35545 RVA: 0x001D4C92 File Offset: 0x001D2E92
		// (set) Token: 0x06008ADA RID: 35546 RVA: 0x001D4C9A File Offset: 0x001D2E9A
		public Vector3 PlayerSurfaceUpAlignNormal { get; set; }

		// Token: 0x17001525 RID: 5413
		// (get) Token: 0x06008ADB RID: 35547 RVA: 0x001D4CA3 File Offset: 0x001D2EA3
		// (set) Token: 0x06008ADC RID: 35548 RVA: 0x001D4CAB File Offset: 0x001D2EAB
		public Vector3 Slope { get; set; }

		// Token: 0x14000205 RID: 517
		// (add) Token: 0x06008ADD RID: 35549 RVA: 0x0049ABFC File Offset: 0x00498DFC
		// (remove) Token: 0x06008ADE RID: 35550 RVA: 0x0049AC34 File Offset: 0x00498E34
		public event Action<int, int> OnStepChanged;

		// Token: 0x17001526 RID: 5414
		// (get) Token: 0x06008ADF RID: 35551 RVA: 0x001D4CB4 File Offset: 0x001D2EB4
		public Vector3 Velocity
		{
			get
			{
				return this.CharacterController.velocity;
			}
		}

		// Token: 0x17001527 RID: 5415
		// (get) Token: 0x06008AE0 RID: 35552 RVA: 0x001D4CC1 File Offset: 0x001D2EC1
		// (set) Token: 0x06008AE1 RID: 35553 RVA: 0x0049AC6C File Offset: 0x00498E6C
		public int Step
		{
			get
			{
				return this.Step_1;
			}
			set
			{
				int step_ = this.Step_1;
				this.Step_1 = value;
				this.PlayerAnimatorSetStep(this.Step_1);
				if (step_ != this.Step_1 && this.OnStepChanged != null)
				{
					this.OnStepChanged(step_, this.Step_1);
				}
			}
		}

		// Token: 0x17001528 RID: 5416
		// (get) Token: 0x06008AE2 RID: 35554 RVA: 0x001D4CC9 File Offset: 0x001D2EC9
		// (set) Token: 0x06008AE3 RID: 35555 RVA: 0x001D4CD1 File Offset: 0x001D2ED1
		public Action PickupAction { get; set; }

		// Token: 0x17001529 RID: 5417
		// (get) Token: 0x06008AE4 RID: 35556 RVA: 0x001D4CDA File Offset: 0x001D2EDA
		// (set) Token: 0x06008AE5 RID: 35557 RVA: 0x001D4CE2 File Offset: 0x001D2EE2
		public Action<bool> PlantAction { get; set; }

		// Token: 0x06008AE6 RID: 35558 RVA: 0x0049ACB8 File Offset: 0x00498EB8
		public void SetYawLimit(Vector2 yawLimit)
		{
			this.YawLimit_1 = yawLimit;
			if (this.YawLimit_1.x <= 360f && this.YawLimit_1.y <= 360f)
			{
				if (this.YawLimit_1.x < -360f || this.YawLimit_1.y < -360f)
				{
					this.YawLimit_1 = new Vector2(this.YawLimit_1.x + 360f, this.YawLimit_1.y + 360f);
				}
				return;
			}
			this.YawLimit_1 = new Vector2(this.YawLimit_1.x - 360f, this.YawLimit_1.y - 360f);
		}

		// Token: 0x06008AE7 RID: 35559 RVA: 0x0049AD70 File Offset: 0x00498F70
		public void SetRotationLimit(Vector2 yawLimit, Vector2 pitchLimit)
		{
			this.YawLimit_1 = yawLimit;
			this.PitchTargetLimit = pitchLimit;
			this.PitchLimit_1 = pitchLimit;
		}

		// Token: 0x06008AE8 RID: 35560 RVA: 0x001D4CEB File Offset: 0x001D2EEB
		public void SetPitchSmoothly(Vector2 pitchLimit)
		{
			this.PitchTargetLimit = pitchLimit;
		}

		// Token: 0x06008AE9 RID: 35561 RVA: 0x001D4CF4 File Offset: 0x001D2EF4
		public void SetPitchSmoothly(float upPith, float downPitch)
		{
			this.PitchTargetLimit.x = upPith;
			this.PitchTargetLimit.y = downPitch;
		}

		// Token: 0x06008AEA RID: 35562 RVA: 0x001D4D0E File Offset: 0x001D2F0E
		public void SetPitchForce(float upPith, float downPitch)
		{
			this.PitchLimit_1.x = upPith;
			this.PitchLimit_1.y = downPitch;
		}

		// Token: 0x06008AEB RID: 35563 RVA: 0x0049AD94 File Offset: 0x00498F94
		public virtual void ManualUpdate(float deltaTime)
		{
			if (!this._player.HealthController.IsAlive)
			{
				return;
			}
			if (Mathf.Approximately(deltaTime, 0f))
			{
				Debug.LogErrorFormat("[ServerPlayer.ManualUpdate] deltaTime = {0}", new object[]
				{
					deltaTime
				});
				return;
			}
			this.LastDeltaTime = deltaTime;
			GClass2175 speedLimiter = this.SpeedLimiter;
			if (speedLimiter != null)
			{
				speedLimiter.Update(deltaTime);
			}
			this.UpdateGroundCollision(deltaTime);
			this.SmoothPoseLevel(deltaTime);
			if (this._player.Physical.Sprinting)
			{
				this.PreSprintAcceleration(deltaTime);
			}
			this.ProcessSpeedLimits(deltaTime);
			this.method_13(deltaTime);
			this.SmoothPitchLimitations(deltaTime);
			if (Mathf.Abs(this.Tilt_1) > 0f)
			{
				this._player.ProceduralWeaponAnimation.UpdatePossibleTilt(this.SmoothedCharacterMovementSpeed, this.SmoothedPoseLevel);
			}
		}

		// Token: 0x06008AEC RID: 35564 RVA: 0x001D4D28 File Offset: 0x001D2F28
		public void LateFixedUpdate()
		{
			this.method_7();
			this.PlayerAnimator.EventsDispatcher.EmitEvents();
		}

		// Token: 0x06008AED RID: 35565 RVA: 0x0049AE60 File Offset: 0x00499060
		public virtual void SmoothPitchLimitations(float deltaTime)
		{
			if (Vector2.Distance(this.PitchLimit_1, this.PitchTargetLimit) < 0.1f)
			{
				this.PitchLimit_1 = this.PitchTargetLimit;
				return;
			}
			this.PitchLimit_1 = Vector2.Lerp(this.PitchLimit_1, this.PitchTargetLimit, deltaTime * 5f);
		}

		// Token: 0x06008AEE RID: 35566 RVA: 0x0049AEB0 File Offset: 0x004990B0
		public virtual void PreSprintAcceleration(float deltaTime)
		{
			if (this._player.UsedSimplifiedSkeleton)
			{
				return;
			}
			if (this.MovementDirection.y < 0.1f)
			{
				this.EnableSprint(false);
				return;
			}
			if (this.SmoothedCharacterMovementSpeed >= 1f)
			{
				return;
			}
			float preSprintAcceleration = this._player.Physical.PreSprintAcceleration;
			this.CharacterMovementSpeed = (this.SmoothedCharacterMovementSpeed = Mathf.Clamp(this.SmoothedCharacterMovementSpeed + deltaTime * preSprintAcceleration, 0f, 1f));
			this.RaiseChangeSpeedEvent();
		}

		// Token: 0x06008AEF RID: 35567 RVA: 0x0049AF34 File Offset: 0x00499134
		public void SprintAcceleration(float deltaTime)
		{
			float num = this._player.Physical.SprintAcceleration * deltaTime;
			float num2 = (this._player.Physical.SprintSpeed * this.SprintingSpeed + 1f) * this.StateSprintSpeedLimit;
			float num3 = Mathf.Max(EFTHardSettings.Instance.sprintSpeedInertiaCurve.Evaluate(Mathf.Abs((float)this.AverageRotationX.Average)), EFTHardSettings.Instance.sprintSpeedInertiaCurve.Evaluate(2.1474836E+09f) * (2f - this._player.Physical.Inertia));
			num2 = Mathf.Clamp(num2 * num3, 0.1f, num2);
			this.SprintSpeed = Mathf.Clamp(this.SprintSpeed + num * Mathf.Sign(num2 - this.SprintSpeed), 0.01f, num2);
		}

		// Token: 0x06008AF0 RID: 35568 RVA: 0x0049B000 File Offset: 0x00499200
		public virtual void ProcessSpeedLimits(float deltaTime)
		{
			if (this.SpeedLimitIsDirty)
			{
				this.method_4();
			}
			if (Time.realtimeSinceStartup < this.NextSpeedLimitToExpire.Item2)
			{
				return;
			}
			this.SpeedLimitTimings.Remove(this.NextSpeedLimitToExpire.Item1);
			this.RemoveStateSpeedLimit(this.NextSpeedLimitToExpire.Item1);
		}

		// Token: 0x06008AF1 RID: 35569 RVA: 0x0049B058 File Offset: 0x00499258
		public virtual void CheckFlying(float deltaTime)
		{
			float y = this.TransformPosition.y;
			if (this.IsGrounded)
			{
				float num = this.StartFallingHeight - y;
				float num2 = y - this.StartFlyHeight;
				ActiveHealthController activeHealthController = this._player.ActiveHealthController;
				if (activeHealthController != null)
				{
					activeHealthController.HandleFall(num);
				}
				this.StartFallingHeight = y;
				if (!this.PreviousGroundResult)
				{
					Action<float, float> onGrounded = this.OnGrounded;
					if (onGrounded != null)
					{
						onGrounded(num, num2);
					}
					this.FallHeight = num;
					this.JumpHeight = num2;
				}
			}
			else
			{
				if (this.PreviousGroundResult)
				{
					this.StartFlyHeight = y;
				}
				if (y > this.StartFallingHeight)
				{
					this.StartFallingHeight = y;
				}
			}
			this.PreviousGroundResult = this.IsGrounded;
		}

		// Token: 0x06008AF2 RID: 35570 RVA: 0x001D4D40 File Offset: 0x001D2F40
		public virtual void ResetFlying()
		{
			this.StartFallingHeight = this.TransformPosition.y;
			this.StartFlyHeight = this.TransformPosition.y;
		}

		// Token: 0x1700152A RID: 5418
		// (get) Token: 0x06008AF3 RID: 35571 RVA: 0x0049B100 File Offset: 0x00499300
		public Vector3 Vector3_0
		{
			get
			{
				SimpleCharacterController simpleCharacterController = this.CharacterController as SimpleCharacterController;
				if (simpleCharacterController != null)
				{
					return simpleCharacterController.surfaceNormalAccordingToCapsule;
				}
				Vector3 vector = Vector3.zero;
				for (int i = 0; i < this.CCHits.Count; i++)
				{
					if (this.CCHits[i].normal.y > vector.y)
					{
						vector = this.CCHits[i].normal;
					}
				}
				if (vector.sqrMagnitude != 0f)
				{
					return vector;
				}
				return Vector3.up;
			}
		}

		// Token: 0x06008AF4 RID: 35572 RVA: 0x0049B18C File Offset: 0x0049938C
		public void DetectSurfaceNormal()
		{
			if (!this.GroundHit_1.hasHit)
			{
				this.SurfaceNormal = this.Vector3_0;
			}
			else if (this.GroundHit_1.normal.y < this.SlopeTreshold)
			{
				Vector3 vector3_ = this.Vector3_0;
				this.SurfaceNormal = ((this.GroundHit_1.normal.y > vector3_.y) ? this.GroundHit_1.normal : vector3_);
			}
			else
			{
				this.SurfaceNormal = this.GroundHit_1.normal;
			}
			Debug.DrawRay(this.TransformPosition, this.SurfaceNormal, (this.SurfaceNormal.y < this.SlopeTreshold) ? Color.red : Color.green, Time.deltaTime);
			Debug.DrawRay(this.TransformPosition, this.PlayerSurfaceUpAlignNormal, Color.blue, Time.deltaTime);
		}

		// Token: 0x1700152B RID: 5419
		// (get) Token: 0x06008AF5 RID: 35573 RVA: 0x001D4D64 File Offset: 0x001D2F64
		// (set) Token: 0x06008AF6 RID: 35574 RVA: 0x001D4D6C File Offset: 0x001D2F6C
		public float FallHeight { get; set; }

		// Token: 0x1700152C RID: 5420
		// (get) Token: 0x06008AF7 RID: 35575 RVA: 0x001D4D75 File Offset: 0x001D2F75
		// (set) Token: 0x06008AF8 RID: 35576 RVA: 0x001D4D7D File Offset: 0x001D2F7D
		public float JumpHeight { get; set; }

		// Token: 0x06008AF9 RID: 35577 RVA: 0x0049B264 File Offset: 0x00499464
		public virtual void UpdateGroundCollision(float deltaTime)
		{
			ICharacterController characterController = this.CharacterController;
			if (!characterController.ShouldStickToGround)
			{
				this.IsGrounded = true;
				return;
			}
			Vector3 origin = this.PlayerTransform.TransformPoint(characterController.center);
			Ray ray = new Ray(origin, Vector3.down);
			float num = Mathf.Max(characterController.height / 2f, characterController.radius);
			float num2 = this.CheckGroundedRayDistance + characterController.skinWidth + num;
			float additionSearch = 0.25f;
			RaycastHit hit;
			this.GroundCollisionRaycast(ray, num2, additionSearch, deltaTime, out hit);
			bool flag = hit.collider != null && hit.distance <= num2;
			this.IsGrounded = (characterController.isGrounded || flag);
			this.GroundHit_1 = hit;
			float val = Mathf.Clamp(hit.distance - num2, 0f, 0.3f) / 0.3f;
			if (!this.IsGrounded && hit.collider == null)
			{
				val = 1f;
			}
			else if (this.IsGrounded)
			{
				val = 0f;
			}
			if (!this._player.UsedSimplifiedSkeleton)
			{
				this.PlayerAnimatorSetFallingDownFloat(val);
				this.PlayerAnimator.SetIsGrounded(this.IsGrounded);
			}
			this.DetectSurfaceNormal();
			this.NormalDotHistory.AddValue(this.SurfaceNormal.y);
			if (this.CanSlope)
			{
				if (flag && hit.collider.gameObject.layer == LayerMaskClass.PlayerLayer)
				{
					Vector3 position = hit.transform.position;
					Vector3 playerColliderCenter = this.PlayerColliderCenter;
					Vector3 vector = new Vector3(position.x - playerColliderCenter.x, 0f, position.z - playerColliderCenter.z);
					this.Slope = vector.normalized * EFTHardSettings.Instance.HumanPyramidSlopeLength + Vector3.down;
					Debug.DrawRay(playerColliderCenter, this.Slope, Color.yellow, deltaTime, false);
				}
				else if (this.NormalDotHistory.Avarage < this.SlopeTreshold)
				{
					Vector3 lhs = Vector3.Cross(this.SurfaceNormal, Vector3.up);
					this.Slope = Vector3.Cross(lhs, this.SurfaceNormal).normalized * (0.9f - this.SurfaceNormal.y);
				}
				else
				{
					this.Slope = Vector3.zero;
				}
			}
			this.CheckFlying(deltaTime);
			this.VerticalSpeed.AddValue(this.CharacterController.velocity.y);
		}

		// Token: 0x06008AFA RID: 35578 RVA: 0x0049B4E4 File Offset: 0x004996E4
		public virtual bool GroundCollisionRaycast(Ray ray, float groundDistance, float additionSearch, float deltaTime, out RaycastHit groundHit)
		{
			float maxDistance = groundDistance + additionSearch;
			return EFTPhysicsClass.Raycast(ray, out groundHit, maxDistance, this.GroundMaskPlusPlayer);
		}

		// Token: 0x06008AFB RID: 35579 RVA: 0x0049B50C File Offset: 0x0049970C
		public bool GroundCollisionSpherecast(Ray ray, float radius, float groundDistance, float additionSearch, out RaycastHit groundHit)
		{
			float num = groundDistance + additionSearch - radius;
			Vector3 start = ray.origin + Vector3.down * num;
			Debug.DrawRay(start, Vector3.down * radius, Color.blue);
			Debug.DrawRay(start, Vector3.left * radius, Color.blue);
			Debug.DrawRay(start, Vector3.right * radius, Color.blue);
			Debug.DrawRay(start, Vector3.forward * radius, Color.blue);
			Debug.DrawRay(start, Vector3.back * radius, Color.blue);
			return EFTPhysicsClass.SphereCast(ray, radius, out groundHit, num, this.GroundMask_1);
		}

		// Token: 0x06008AFC RID: 35580 RVA: 0x0049B5BC File Offset: 0x004997BC
		public float method_12(float deltaTime)
		{
			float num = 0f;
			for (float num2 = this.TiltStepMultiplier; num2 > 0f; num2 = Mathf.Clamp(num2 - this.TiltInertia, 0f, this.Single_2))
			{
				num += this.MaxTiltStep * num2 * deltaTime;
			}
			return Mathf.Abs(this.SmoothedTilt - this.Tilt_1) - num + 0.1f;
		}

		// Token: 0x06008AFD RID: 35581 RVA: 0x0049B620 File Offset: 0x00499820
		public void method_13(float deltaTime)
		{
			float tiltDiff = this.TiltDiff;
			if (tiltDiff < 1E-45f)
			{
				return;
			}
			if (this._player.CurrentLeanType == Player.LeanType.NormalLean)
			{
				this.method_15(tiltDiff, deltaTime);
			}
			else
			{
				this.method_14(tiltDiff, deltaTime);
			}
			if (this.InMountedState)
			{
				this._player.ProceduralWeaponAnimation.SmoothedTilt = this.MountedSmoothedTiltForCamera;
				return;
			}
			this._player.ProceduralWeaponAnimation.SmoothedTilt = this.SmoothedTilt;
		}

		// Token: 0x06008AFE RID: 35582 RVA: 0x001D4D86 File Offset: 0x001D2F86
		public void method_14(float smoothDiff, float deltaTime)
		{
			if (smoothDiff > 0.001f)
			{
				this.SmoothedTilt = Mathf.Lerp(this.SmoothedTilt, this.Tilt_1, deltaTime * EFTHardSettings.Instance.TILT_CHANGING_SPEED);
				return;
			}
			this.SmoothedTilt = this.Tilt_1;
		}

		// Token: 0x06008AFF RID: 35583 RVA: 0x0049B694 File Offset: 0x00499894
		public void method_15(float smoothDiff, float deltaTime)
		{
			if (!this.PrevTilt.Equals(this.Tilt_1))
			{
				if (Mathf.Abs(this.TiltStepMultiplier) <= this.TiltInertia)
				{
					this.PrevTilt = this.Tilt_1;
					this.TiltStepMultiplier = 0f;
				}
				else
				{
					this.TiltStepMultiplier = Mathf.Clamp(this.TiltStepMultiplier - this.TiltInertia * Mathf.Sign(this.TiltStepMultiplier), -this.Single_2, this.Single_2);
				}
			}
			else
			{
				this.TiltStepMultiplier = ((this.Tilt_1 == 0f) ? Mathf.Clamp(this.TiltStepMultiplier - this.TiltInertia * Mathf.Sign(this.method_12(deltaTime) * this.SmoothedTilt_1) * this.Single_0, -this.Single_2, this.Single_2) : Mathf.Clamp(this.TiltStepMultiplier + this.TiltInertia * Mathf.Sign(this.method_12(deltaTime)), -this.Single_2, this.Single_2));
			}
			if (smoothDiff > Mathf.Abs(this.Single_1 * deltaTime))
			{
				this.method_16(deltaTime);
				return;
			}
			this.SmoothedTilt = this.Tilt_1;
			this.TiltStepMultiplier = 0f;
		}

		// Token: 0x06008B00 RID: 35584 RVA: 0x001D4DC0 File Offset: 0x001D2FC0
		public void method_16(float deltaTime)
		{
			this.SmoothedTilt = Mathf.Clamp(this.SmoothedTilt + this.Single_1 * deltaTime, -5f, 5f);
		}

		// Token: 0x1700152D RID: 5421
		// (get) Token: 0x06008B01 RID: 35585 RVA: 0x001D4DE6 File Offset: 0x001D2FE6
		public bool IsSprintEnabled
		{
			get
			{
				return this._player.Physical.Sprinting;
			}
		}

		// Token: 0x06008B02 RID: 35586 RVA: 0x001D4DF8 File Offset: 0x001D2FF8
		public Vector2 ApplyExternalSense(Vector2 deltaRotation)
		{
			return deltaRotation * this._player.GetRotationMultiplier();
		}

		// Token: 0x06008B03 RID: 35587 RVA: 0x001D4E0B File Offset: 0x001D300B
		public bool IsHoldingBreath()
		{
			return this._player.Physical.HoldingBreath;
		}

		// Token: 0x06008B04 RID: 35588 RVA: 0x0049B7C0 File Offset: 0x004999C0
		public void EnableSprint(bool enable)
		{
			this._player.Physical.Sprint(enable);
			if (enable && this.CanSprint)
			{
				this.PlayerAnimator.AnimatedInteractions.ForceStopInteractions();
				this._player.RemoveLeftHandItem(1f);
			}
			if (!enable)
			{
				this.RaiseChangeSpeedEvent();
			}
		}

		// Token: 0x06008B05 RID: 35589 RVA: 0x001D4E1D File Offset: 0x001D301D
		public void TryJump()
		{
			if (this._player.Physical.CanJump && this.CanJump)
			{
				this.method_2(1f);
				this.PlayerAnimatorEnableJump(true);
			}
		}

		// Token: 0x06008B06 RID: 35590 RVA: 0x0049B814 File Offset: 0x00499A14
		public bool TryVaulting()
		{
			int result;
			if (this._player.VaultingComponent != null && this._player.VaultingGameplayRestrictions != null && this._player.VaultingGameplayRestrictions.CanVaulting() && this._player.IsForwardInputDirection)
			{
				if ((result = (this._player.VaultingComponent.TryVaulting() ? 1 : 0)) != 0)
				{
					this._player.RemoveLeftHandItem(2f);
					this._player.OnVaulting();
				}
			}
			else
			{
				result = 0;
			}
			return result != 0;
		}

		// Token: 0x06008B07 RID: 35591 RVA: 0x0049B88C File Offset: 0x00499A8C
		public void OnVault()
		{
			this._player.Physical.OnVault();
			Vector3 v = Singleton<BackendConfigSettingsClass>.Instance.VaultingSettings.MovesSettings.VaultSettings.SpeedRange;
			this.method_17(v, EVaultingStrategy.Vault);
		}

		// Token: 0x06008B08 RID: 35592 RVA: 0x0049B8D8 File Offset: 0x00499AD8
		public void OnClimb()
		{
			this._player.Physical.OnClimb();
			Vector3 v = Singleton<BackendConfigSettingsClass>.Instance.VaultingSettings.MovesSettings.ClimbSettings.SpeedRange;
			this.method_17(v, EVaultingStrategy.Climb);
		}

		// Token: 0x06008B09 RID: 35593 RVA: 0x0049B924 File Offset: 0x00499B24
		public virtual void ApplyDamageByVaulting(float height, EVaultingStrategy strategy)
		{
			if (strategy == EVaultingStrategy.None)
			{
				return;
			}
			if (strategy == EVaultingStrategy.Vault)
			{
				if (this._player.MovementContext.PhysicalConditionIs(EPhysicalCondition.LeftLegDamaged) && height >= Singleton<BackendConfigSettingsClass>.Instance.VaultingSettings.MovesSettings.VaultSettings.MaxWithoutHandHeight)
				{
					ActiveHealthController activeHealthController = this._player.ActiveHealthController;
					if (activeHealthController == null)
					{
						return;
					}
					activeHealthController.ApplyDamage(EBodyPart.LeftLeg, 3f, GClass3051.FallDamage);
					return;
				}
			}
			else if (strategy == EVaultingStrategy.Climb)
			{
				if (this._player.MovementContext.PhysicalConditionIs(EPhysicalCondition.LeftLegDamaged) && height >= Singleton<BackendConfigSettingsClass>.Instance.VaultingSettings.MovesSettings.ClimbSettings.MaxWithoutHandHeight)
				{
					ActiveHealthController activeHealthController2 = this._player.ActiveHealthController;
					if (activeHealthController2 != null)
					{
						activeHealthController2.ApplyDamage(EBodyPart.LeftLeg, 3f, GClass3051.FallDamage);
					}
				}
				if (this._player.MovementContext.PhysicalConditionIs(EPhysicalCondition.RightLegDamaged) && height >= Singleton<BackendConfigSettingsClass>.Instance.VaultingSettings.MovesSettings.ClimbSettings.MaxOneHandHeight)
				{
					ActiveHealthController activeHealthController3 = this._player.ActiveHealthController;
					if (activeHealthController3 == null)
					{
						return;
					}
					activeHealthController3.ApplyDamage(EBodyPart.RightLeg, 3f, GClass3051.FallDamage);
				}
			}
		}

		// Token: 0x1700152E RID: 5422
		// (get) Token: 0x06008B0A RID: 35594 RVA: 0x001D4E4B File Offset: 0x001D304B
		// (set) Token: 0x06008B0B RID: 35595 RVA: 0x001D4E53 File Offset: 0x001D3053
		public float VaultingSpeed { get; set; }

		// Token: 0x06008B0C RID: 35596 RVA: 0x0049BA38 File Offset: 0x00499C38
		public void method_17(Vector2 speedRange, EVaultingStrategy strategy)
		{
			float b = 0f;
			BackendConfigSettingsClass.MovesSettings movesSettings = Singleton<BackendConfigSettingsClass>.Instance.VaultingSettings.MovesSettings;
			if (strategy == EVaultingStrategy.Vault)
			{
				IVaultingParameters vaultingParameters = this._player.VaultingParameters;
				float? num = (vaultingParameters != null) ? new float?(vaultingParameters.VaultingHeight) : null;
				float num2 = movesSettings.VaultSettings.MaxWithoutHandHeight;
				if (num.GetValueOrDefault() > num2 & num != null)
				{
					if (this.PhysicalConditionIs(EPhysicalCondition.LeftLegDamaged) || this.PhysicalConditionIs(EPhysicalCondition.RightLegDamaged))
					{
						b = (this.PhysicalConditionIs(EPhysicalCondition.OnPainkillers) ? 0.75f : 1f);
					}
					if (this.PhysicalConditionIs(EPhysicalCondition.LeftArmDamaged))
					{
						b = (this.PhysicalConditionIs(EPhysicalCondition.OnPainkillers) ? 0.75f : 1f);
						goto IL_1B1;
					}
					goto IL_1B1;
				}
			}
			if (strategy == EVaultingStrategy.Climb)
			{
				IVaultingParameters vaultingParameters2 = this._player.VaultingParameters;
				float? num = (vaultingParameters2 != null) ? new float?(vaultingParameters2.VaultingHeight) : null;
				float num2 = movesSettings.ClimbSettings.MaxWithoutHandHeight;
				if (num.GetValueOrDefault() > num2 & num != null)
				{
					if (this.PhysicalConditionIs(EPhysicalCondition.LeftLegDamaged) || this.PhysicalConditionIs(EPhysicalCondition.RightLegDamaged))
					{
						b = (this.PhysicalConditionIs(EPhysicalCondition.OnPainkillers) ? 0.75f : 1f);
					}
					if (this.PhysicalConditionIs(EPhysicalCondition.LeftArmDamaged))
					{
						b = (this.PhysicalConditionIs(EPhysicalCondition.OnPainkillers) ? 0.75f : 1f);
					}
					if (this.PhysicalConditionIs(EPhysicalCondition.RightArmDamaged))
					{
						IVaultingParameters vaultingParameters3 = this._player.VaultingParameters;
						num = ((vaultingParameters3 != null) ? new float?(vaultingParameters3.VaultingHeight) : null);
						num2 = movesSettings.ClimbSettings.MaxOneHandHeight;
						if (num.GetValueOrDefault() > num2 & num != null)
						{
							b = (this.PhysicalConditionIs(EPhysicalCondition.OnPainkillers) ? 0.75f : 1f);
						}
					}
				}
			}
			IL_1B1:
			PlayerPhysicalClass.EPose poseToInt = (PlayerPhysicalClass.EPose)this.PoseToInt;
			if (poseToInt == PlayerPhysicalClass.EPose.Sit)
			{
				this.VaultingSpeed = speedRange.Evaluate(Mathf.Max(this._player.Physical.Overweight, b));
				this.PlayerAnimator.SetVaultingSpeed(this.VaultingSpeed);
				return;
			}
			if (poseToInt != PlayerPhysicalClass.EPose.Stand)
			{
				this.PlayerAnimator.SetVaultingSpeed(speedRange.Evaluate(0f));
				this.VaultingSpeed = speedRange.Evaluate(0f);
				return;
			}
			this.VaultingSpeed = speedRange.Evaluate(Mathf.Max(this._player.Physical.WalkOverweight, b));
			this.PlayerAnimator.SetVaultingSpeed(this.VaultingSpeed);
		}

		// Token: 0x06008B0D RID: 35597 RVA: 0x0049BC98 File Offset: 0x00499E98
		public void HoldBreath(bool enable)
		{
			Player.AbstractHandsController handsController = this._player.HandsController;
			if (handsController != null && handsController.IsAiming)
			{
				this._player.Physical.HoldBreath(enable);
			}
			if (this._player.Physical.HoldingBreath)
			{
				this._player.Speaker.Shut();
			}
		}

		// Token: 0x06008B0E RID: 35598 RVA: 0x001D4E5C File Offset: 0x001D305C
		public void OverrideState(BaseMovementState enteredState)
		{
			this.ProcessStateEnter(enteredState);
			this.OverridenState = enteredState;
		}

		// Token: 0x06008B0F RID: 35599 RVA: 0x001D4E6C File Offset: 0x001D306C
		public void ExitOverridenState()
		{
			this.OverridenState = null;
			this.ProcessStateEnter(this.PreviousState);
		}

		// Token: 0x06008B10 RID: 35600 RVA: 0x0049BCF8 File Offset: 0x00499EF8
		public void ProcessStateEnter(BaseMovementState enteredState)
		{
			if (this.OverridenState != null)
			{
				this.PlayerAnimator_1.Animator.Play(this.PreviousState.AnimatorStateHash, 0, 0f);
				return;
			}
			BaseMovementState currentState = this.CurrentState;
			bool flag = MovementContext.smethod_1(enteredState, currentState);
			if (enteredState == currentState)
			{
				this.CurrentState.ReEnter();
				return;
			}
			if (!flag)
			{
				this.PreviousState = currentState;
			}
			currentState.Exit(flag);
			this.CurrentState = enteredState;
			this.CanUseProp.Value = this.CurrentState.CanInteract;
			enteredState.Enter(flag);
			this._player.AuthorityBlender.Target = enteredState.AnimationAuthority;
			this._player.AuthorityBlender.Speed = enteredState.AuthoritySpeed;
			if (!flag)
			{
				this.UpdateCharacterControllerSpeedLimit();
				MovementContext.GDelegate72 onStateChanged = this.OnStateChanged;
				if (onStateChanged == null)
				{
					return;
				}
				onStateChanged(this.PreviousState.Name, this.CurrentState.Name);
			}
		}

		// Token: 0x06008B11 RID: 35601 RVA: 0x0049BDE0 File Offset: 0x00499FE0
		public void EnterMountedState()
		{
			this._player.RemoveLeftHandItem(3f);
			this.OverridenControlsState = this.IdleWeaponMountingState;
			this.OverridenControlsState.Enter(false);
			this.PlayerMountingPointData.OnStartExitMountedState += this.StartExitingMountedState;
			this.HandsChangingEvent += this.ExitMountedState;
			this.InMountedState = true;
			if (this.IsInPronePose_1)
			{
				this.PlayerAnimator.SetProneBipodMount(true);
			}
			Player.FirearmController firearmController = this._player.HandsController as Player.FirearmController;
			if (firearmController != null)
			{
				firearmController.FirearmsAnimator.SetMounted(true);
				firearmController.RecalculateErgonomic();
			}
			this._player.ProceduralWeaponAnimation.SetMountingData(true, this.PlayerMountingPointData.MountPointData.MountSideDirection > EMountSideDirection.Forward);
		}

		// Token: 0x06008B12 RID: 35602 RVA: 0x0049BEA4 File Offset: 0x0049A0A4
		public void StartExitingMountedState()
		{
			IdleWeaponMountingStateClass idleWeaponMountingStateClass = this.OverridenControlsState as IdleWeaponMountingStateClass;
			if (idleWeaponMountingStateClass == null)
			{
				return;
			}
			this._player.ProceduralWeaponAnimation.SetMountingData(false, false);
			idleWeaponMountingStateClass.StartExiting();
			this.PlayerMountingPointData.OnStartExitMountedState -= this.StartExitingMountedState;
			Player.AbstractHandsController handsController = this._player.HandsController;
			if (handsController == null)
			{
				return;
			}
			handsController.FirearmsAnimator.SetMounted(false);
		}

		// Token: 0x06008B13 RID: 35603 RVA: 0x0049BF0C File Offset: 0x0049A10C
		public void ExitMountedState()
		{
			if (this.OverridenControlsState != this.IdleWeaponMountingState)
			{
				return;
			}
			this.InMountedState = false;
			this.HandsChangingEvent -= this.ExitMountedState;
			this.OverridenControlsState.Exit(false);
			this.PlayerMountingPointData.ClearData();
			this.OverridenControlsState = null;
			this._player.OnMounting(MountingPacketStruct.EMountingCommand.Exit);
			this.PlayerAnimator.SetProneBipodMount(false);
			Player.FirearmController firearmController = this._player.HandsController as Player.FirearmController;
			if (firearmController != null)
			{
				firearmController.FirearmsAnimator.SetMounted(false);
				firearmController.RecalculateErgonomic();
			}
			this._player.ProceduralWeaponAnimation.SetMountingData(false, false);
		}

		// Token: 0x06008B14 RID: 35604 RVA: 0x0049BFB0 File Offset: 0x0049A1B0
		public void ToggleFirearmAimByBodyAction()
		{
			if (this._player.HandsController.IsAiming)
			{
				IFirearmHandsController firearmHandsController = this._player.HandsController as IFirearmHandsController;
				if (firearmHandsController != null)
				{
					firearmHandsController.SetAim(false);
				}
			}
		}

		// Token: 0x06008B15 RID: 35605 RVA: 0x001D4E81 File Offset: 0x001D3081
		public static bool smethod_1(BaseMovementState enteredState, BaseMovementState previousState)
		{
			return previousState.GetType() == enteredState.GetType();
		}

		// Token: 0x06008B16 RID: 35606 RVA: 0x001D4E94 File Offset: 0x001D3094
		public void SetPickupInHands(bool isPickup)
		{
			if (isPickup)
			{
				this.SetInteractInHands(EInteraction.TakeItem);
			}
			this._player.HandsController.Pickup(isPickup);
		}

		// Token: 0x06008B17 RID: 35607 RVA: 0x001D4EB1 File Offset: 0x001D30B1
		public void SetSidebackSpeed(float value)
		{
			this.PlayerAnimator_1.SetSidebackSpeed(value);
		}

		// Token: 0x06008B18 RID: 35608 RVA: 0x001D4EBF File Offset: 0x001D30BF
		public void SetSidestep(float value)
		{
			this.PlayerAnimator_1.SetSidestepFloat(value);
		}

		// Token: 0x06008B19 RID: 35609 RVA: 0x001D4ECD File Offset: 0x001D30CD
		public void SetBlindFireFloat(float value)
		{
			this.PlayerAnimator_1.SetBlindFireFloat(value);
		}

		// Token: 0x06008B1A RID: 35610 RVA: 0x001D4EDB File Offset: 0x001D30DB
		public float GetSidestep()
		{
			return this.PlayerAnimator_1.Animator.GetFloat(PlayerAnimator.SIDESTEP_FLOAT_HASH);
		}

		// Token: 0x06008B1B RID: 35611 RVA: 0x001D4EF2 File Offset: 0x001D30F2
		public void InteractWith(WorldInteractiveObject interactiveObject, InteractionResult interactionResult, Action callback)
		{
			if (interactionResult.InteractionType == EInteractionType.Breach)
			{
				this.method_18(interactiveObject, interactionResult, callback);
				return;
			}
			this.StartInteraction(interactiveObject, interactionResult, callback);
		}

		// Token: 0x06008B1C RID: 35612 RVA: 0x001D4F10 File Offset: 0x001D3110
		public void ExecuteInteraction(WorldInteractiveObject interactiveObject, InteractionResult interactionResult)
		{
			this._player.vmethod_1(interactiveObject, interactionResult);
		}

		// Token: 0x06008B1D RID: 35613 RVA: 0x0049BFEC File Offset: 0x0049A1EC
		public void StartInteraction(WorldInteractiveObject interactive, InteractionResult interactionResult, Action callback)
		{
			if (Debug.isDebugBuild)
			{
				Debug.Log("Start interaction with " + ((interactive != null) ? interactive.ToString() : null));
			}
			this.InteractionInfo = new GStruct254
			{
				PlayerId = this._player.PlayerId,
				Result = interactionResult,
				WorldInteractiveObject = interactive,
				Callback = callback
			};
			this.InteractionParameters = interactive.GetInteractionParameters(this.TransformPosition);
			if (this.IsInPronePose)
			{
				this.IsInPronePose = false;
				this.SetPoseLevel(0f, false);
			}
			if (Singleton<BotEventHandler>.Instantiated)
			{
				Singleton<BotEventHandler>.Instance.PlaySound(this._player, this._player.Position, LocalBotSettingsProviderClass.Core.SOUND_DOOR_OPEN_METERS, AISoundType.step);
			}
			bool approached = !this.InteractionParameters.Snap || !this._player.CanBeSnapped;
			this.PlayerAnimatorSetInteraction(true, approached);
			interactive.LockForInteraction();
		}

		// Token: 0x06008B1E RID: 35614 RVA: 0x0049C0E0 File Offset: 0x0049A2E0
		public void method_18(WorldInteractiveObject interactive, InteractionResult interactionResult, Action callback)
		{
			this.InteractionInfo = new GStruct254
			{
				PlayerId = this._player.PlayerId,
				Result = interactionResult,
				WorldInteractiveObject = interactive,
				Callback = callback
			};
			Door door = interactive as Door;
			this.InteractionParameters = door.GetBreakInParameters(this.TransformPosition);
			bool approached;
			if (!(approached = !this.InteractionParameters.Snap) && this.IsInPronePose)
			{
				this.IsInPronePose = false;
				this.SetPoseLevel(0f, false);
			}
			this.PlayerAnimatorSetDoorBreak(true, approached);
			this.NextBreachResult = door.BreachSuccessRoll(this.InteractionParameters.InteractionPosition);
			this.PlayerAnimatorSetKickSucceed(this.NextBreachResult);
			interactive.LockForInteraction();
		}

		// Token: 0x06008B1F RID: 35615 RVA: 0x0049C1A0 File Offset: 0x0049A3A0
		public void ReleaseDoorIfInteractingWithOne()
		{
			if (this.InteractionInfo.WorldInteractiveObject != null && this.InteractionInfo.WorldInteractiveObject.DoorState == EDoorState.Interacting)
			{
				this.InteractionInfo.WorldInteractiveObject.DoorState = this.InteractionInfo.WorldInteractiveObject.FallbackState;
			}
		}

		// Token: 0x06008B20 RID: 35616 RVA: 0x001D4F1F File Offset: 0x001D311F
		public Vector3 VelocityProjectionOnRealForward()
		{
			return Vector3.Project(this.Velocity, this.PlayerRealForward);
		}

		// Token: 0x06008B21 RID: 35617 RVA: 0x0049C1F4 File Offset: 0x0049A3F4
		public void StopAnyInteractions()
		{
			this.PlayerAnimatorSetInteraction(false, false);
			this.PlayerAnimatorSetDoorBreak(false, false);
			WorldInteractiveObject worldInteractiveObject = this.InteractionInfo.WorldInteractiveObject;
			if (worldInteractiveObject != null)
			{
				if (worldInteractiveObject.DoorState == EDoorState.Open || worldInteractiveObject.DoorState == EDoorState.Interacting)
				{
					this._player.TryInteractionCallback(worldInteractiveObject as LootableContainer);
				}
				if (this.InteractionInfo.Callback != null)
				{
					this.InteractionInfo.Callback();
					this.InteractionInfo.Callback = null;
				}
				this.InteractionInfo = default(GStruct254);
			}
			this._player.UpdateInteractionCast();
		}

		// Token: 0x06008B22 RID: 35618 RVA: 0x001D4F32 File Offset: 0x001D3132
		public float GetHandProgress()
		{
			if (!(this._player == null) && !(this._player.HandsController == null))
			{
				return this._player.HandsController.GetAnimatorFloatParam(WeaponAnimationSpeedControllerClass.FLOAT_LEFTHANDPROGRESS);
			}
			return 0f;
		}

		// Token: 0x06008B23 RID: 35619 RVA: 0x0049C28C File Offset: 0x0049A48C
		public void SetInteractInHands(EInteraction interaction)
		{
			if (this.IsInMountedState)
			{
				return;
			}
			if (this.IsSprintEnabled)
			{
				return;
			}
			if (this.IsStationaryWeaponInHands)
			{
				return;
			}
			if (!this._player.HandsController.FirearmsAnimator.IsIdling() && interaction != EInteraction.DropBackpack)
			{
				return;
			}
			if ((this.CurrentState.Name == EPlayerState.Jump || this.CurrentState.Name == EPlayerState.JumpLanding) && GClass3937.IsPlayerGesture(interaction))
			{
				return;
			}
			this._player.RemoveLeftHandItem(2.5f);
			if (this._player.UsedSimplifiedSkeleton)
			{
				PlayerAnimator.EDoorInteractionIndex doorInteraction = PlayerAnimator.EDoorInteractionIndex.Push;
				switch (interaction)
				{
				case EInteraction.PushHingeLeft:
				case EInteraction.PushHingeRight:
				case EInteraction.DoorPushForward:
					doorInteraction = PlayerAnimator.EDoorInteractionIndex.Push;
					break;
				case EInteraction.PullHingeLeft:
				case EInteraction.DoorPullBackward:
					doorInteraction = PlayerAnimator.EDoorInteractionIndex.PullLeft;
					break;
				case EInteraction.PullHingeRight:
					doorInteraction = PlayerAnimator.EDoorInteractionIndex.PullRight;
					break;
				}
				this.PlayerAnimator.SetDoorInteraction(doorInteraction);
			}
			else
			{
				this.PlayerAnimator.AnimatedInteractions.SetInteraction(interaction);
			}
			this._player.OnAnimatedInteraction(interaction);
		}

		// Token: 0x06008B24 RID: 35620 RVA: 0x001D4F70 File Offset: 0x001D3170
		public void SetIKInteraction(GripPose grip)
		{
			this._player.HandPosers[0].MapIkPalm(grip);
			this._player.LeftHandInteractionTarget = grip;
			if (grip == null)
			{
				this.IK.Target = 0f;
			}
		}

		// Token: 0x06008B25 RID: 35621 RVA: 0x001D4FAA File Offset: 0x001D31AA
		public void EndIkInteraction()
		{
		}

		// Token: 0x06008B26 RID: 35622 RVA: 0x0049C370 File Offset: 0x0049A570
		public void RestoreDefaultAlignment(float normalTime)
		{
			if (normalTime < 1f)
			{
				this.SurfaceDirection = Vector3.Lerp(this.SurfaceDirection, this.PlayerTransform.forward, normalTime);
				this.SurfaceNormalInterpolated = Vector3.Lerp(this.SurfaceNormalInterpolated, GClass842.Vector3Up, normalTime);
				this._player.PlayerBones.AnimatedTransform.LookAt(this.PlayerTransform.position + this.SurfaceDirection, this.SurfaceNormalInterpolated);
				this.SurfacePitch_1 = this._player.PlayerBones.AnimatedTransform.localRotation.eulerAngles.x;
				this.SurfacePitch_1 = ((this.SurfacePitch_1 > 180f) ? (this.SurfacePitch_1 - 360f) : this.SurfacePitch_1);
				return;
			}
			this.SurfacePitch_1 = 0f;
			this._player.PlayerBones.AnimatedTransform.localRotation = Quaternion.identity;
			this.SurfaceDirection = GClass842.Vector3Zero;
			this.SurfaceNormalInterpolated = GClass842.Vector3Up;
		}

		// Token: 0x06008B27 RID: 35623 RVA: 0x0049C478 File Offset: 0x0049A678
		public void AlignToSurface(float deltaTime, Vector3? axis = null)
		{
			RaycastHit raycastHit;
			bool flag = Physics.Raycast(this.PlayerColliderPointOnCenterAxis(1.5f) + this.TransformForwardVector * 0.5f, GClass842.Vector3Down, out raycastHit, 2f, this.GroundMask_1);
			Vector3 point = raycastHit.point;
			Vector3 normal = raycastHit.normal;
			if (flag && this.GroundHit_1.hasHit)
			{
				this.TwoPointAlignment(raycastHit.point, this.GroundHit_1.point, deltaTime);
			}
			else if (flag)
			{
				this.OnePointAlignment(normal, deltaTime);
			}
			else if (this.GroundHit_1.hasHit)
			{
				this.OnePointAlignment(this.GroundHit_1.normal, deltaTime);
			}
			else
			{
				this.OnePointAlignment(this.SurfaceNormal, deltaTime);
			}
			Vector3 vector;
			if (this.SurfaceNormal != Vector3.zero)
			{
				vector = this.SurfaceNormal;
			}
			else if (this.GroundHit_1.hasHit)
			{
				vector = this.GroundHit_1.normal;
			}
			else if (flag)
			{
				vector = normal;
			}
			else
			{
				vector = Vector3.up;
			}
			if (this.IsInPronePose_1 && Vector3.Angle(vector, Vector3.up) >= 30f)
			{
				Vector3 axis2 = Vector3.Cross(Vector3.up, vector);
				vector = Quaternion.AngleAxis(30f, axis2) * Vector3.up;
			}
			this.SurfaceNormalInterpolated = Vector3.Lerp(this.SurfaceNormalInterpolated, vector, deltaTime * EFTHardSettings.Instance.PRONE_ALIGN_SPEED);
			this._player.PlayerBones.AnimatedTransform.LookAt(this.PlayerTransform_1.position + this.SurfaceDirection, this.SurfaceNormalInterpolated);
			Quaternion localRotation = this._player.PlayerBones.AnimatedTransform.localRotation;
			if (this.IsInPronePose_1)
			{
				float z = Mathf.Clamp(localRotation.eulerAngles.z, -8f, 8f);
				localRotation.eulerAngles = new Vector3(localRotation.eulerAngles.x, localRotation.eulerAngles.y, z);
				this._player.PlayerBones.AnimatedTransform.localRotation = localRotation;
			}
			this.PlayerSurfaceUpAlignNormal = this._player.PlayerBones.AnimatedTransform.up.normalized;
			this.SurfacePitch_1 = localRotation.eulerAngles.x;
			this.SurfacePitch_1 = ((this.SurfacePitch_1 > 180f) ? (this.SurfacePitch_1 - 360f) : this.SurfacePitch_1);
		}

		// Token: 0x06008B28 RID: 35624 RVA: 0x0049C6E0 File Offset: 0x0049A8E0
		public void TwoPointAlignment(Vector3 anchorPoint1, Vector3 anchorPoint2, float deltaTime)
		{
			Vector3 forward = this._player.PlayerBones.AnimatedTransform.forward;
			this.SurfaceDirection = Vector3.Lerp(forward, (anchorPoint1 - anchorPoint2).normalized, deltaTime * EFTHardSettings.Instance.PRONE_ALIGN_SPEED);
		}

		// Token: 0x06008B29 RID: 35625 RVA: 0x0049C72C File Offset: 0x0049A92C
		public void OnePointAlignment(Vector3 normal, float deltaTime)
		{
			Vector3 forward = this._player.PlayerBones.AnimatedTransform.forward;
			Vector3 b = Vector3.Cross(normal, Vector3.Cross(this.PlayerTransform.forward, normal));
			this.SurfaceDirection = Vector3.Lerp(forward, b, deltaTime * EFTHardSettings.Instance.PRONE_ALIGN_SPEED);
		}

		// Token: 0x1700152F RID: 5423
		// (get) Token: 0x06008B2A RID: 35626 RVA: 0x0049C780 File Offset: 0x0049A980
		public Vector3 ForwardProjectionOnSurface
		{
			get
			{
				Vector3 forward = this.PlayerTransform.forward;
				return Vector3.Cross(new Vector3(forward.z, 0f, -forward.x), this.SurfaceNormal).normalized;
			}
		}

		// Token: 0x17001530 RID: 5424
		// (get) Token: 0x06008B2B RID: 35627 RVA: 0x0049C7C4 File Offset: 0x0049A9C4
		public virtual bool CanProne
		{
			get
			{
				if (this.PhysicalConditionIs(EPhysicalCondition.SprintDisabled))
				{
					return false;
				}
				if (this.PhysicalConditionIs(EPhysicalCondition.ProneDisabled))
				{
					return false;
				}
				if (this.PhysicalConditionIs(EPhysicalCondition.UsingMeds))
				{
					return false;
				}
				if (this.PhysicalConditionIs(EPhysicalCondition.HealingLegs))
				{
					return false;
				}
				if (Vector3.Angle(GClass842.Vector3Up, this.SurfaceNormal) > 30f)
				{
					return false;
				}
				Vector3 forwardProjectionOnSurface = this.ForwardProjectionOnSurface;
				Vector3 vector = this.PlayerTransform.TransformPoint(new Vector3(this.CharacterController.center.x, 0.4f, this.CharacterController.center.z));
				float num = 1.55f;
				float num2 = 1.55f;
				RaycastHit raycastHit;
				if (Physics.SphereCast(vector, 0.25f, forwardProjectionOnSurface, out raycastHit, 1.3f, this.GroundMask_1))
				{
					num = ((raycastHit.distance < num) ? raycastHit.distance : num);
				}
				if ((double)num < 0.5 + (double)(this.InverseTransformVector(this.PlayerAnimatorDeltaPosition).z * 3f))
				{
					return false;
				}
				if (Physics.SphereCast(vector, 0.25f, -forwardProjectionOnSurface, out raycastHit, 1.3f, this.GroundMask_1))
				{
					num2 = ((raycastHit.distance < num2) ? raycastHit.distance : num2);
				}
				if (num + num2 < 1.7f)
				{
					return false;
				}
				float num3 = Mathf.Clamp01(1.1f - num2);
				Vector3 test = vector - forwardProjectionOnSurface * (Mathf.Clamp(num2, 0f, 0.6f) - num3);
				Vector3 test2 = vector + forwardProjectionOnSurface * (Mathf.Clamp(num, 0f, 0.4f) + num3);
				return this.method_19(test) && this.method_19(test2);
			}
		}

		// Token: 0x06008B2C RID: 35628 RVA: 0x0049C980 File Offset: 0x0049AB80
		public bool method_19(Vector3 test)
		{
			RaycastHit raycastHit;
			return Physics.Raycast(test, GClass842.Vector3Down, out raycastHit, 0.6f, this.GroundMaskPlusWater) && raycastHit.collider.gameObject.layer != LayerMaskClass.WaterLayer;
		}

		// Token: 0x17001531 RID: 5425
		// (get) Token: 0x06008B2D RID: 35629 RVA: 0x0049C9D0 File Offset: 0x0049ABD0
		public virtual bool CanSprint
		{
			get
			{
				return !this.PhysicalConditionIs(EPhysicalCondition.SprintDisabled) && !this.PhysicalConditionIs(EPhysicalCondition.UsingMeds) && !this.PhysicalConditionIs(EPhysicalCondition.HealingLegs) && (this.PhysicalConditionIs(EPhysicalCondition.OnPainkillers) || (!this.PhysicalConditionIs(EPhysicalCondition.RightLegDamaged) && !this.PhysicalConditionIs(EPhysicalCondition.LeftLegDamaged)));
			}
		}

		// Token: 0x17001532 RID: 5426
		// (get) Token: 0x06008B2E RID: 35630 RVA: 0x001D4FAC File Offset: 0x001D31AC
		public virtual bool CanJump
		{
			get
			{
				return !this.PhysicalConditionIs(EPhysicalCondition.UsingMeds) && !this.PhysicalConditionIs(EPhysicalCondition.HealingLegs) && !this.PhysicalConditionIs(EPhysicalCondition.JumpDisabled);
			}
		}

		// Token: 0x17001533 RID: 5427
		// (get) Token: 0x06008B2F RID: 35631 RVA: 0x001D4FDC File Offset: 0x001D31DC
		public virtual bool CanWalk
		{
			get
			{
				return !this.PhysicalConditionIs(EPhysicalCondition.HealingLegs) && this.ObstacleCollisionFacade_1.CanMove();
			}
		}

		// Token: 0x17001534 RID: 5428
		// (get) Token: 0x06008B30 RID: 35632 RVA: 0x001D4FFD File Offset: 0x001D31FD
		public virtual bool CanMoveInProne
		{
			get
			{
				return !this.PhysicalConditionIs(EPhysicalCondition.ProneMovementDisabled) && !this.PhysicalConditionIs(EPhysicalCondition.UsingMeds) && !this.PhysicalConditionIs(EPhysicalCondition.HealingLegs);
			}
		}

		// Token: 0x17001535 RID: 5429
		// (get) Token: 0x06008B31 RID: 35633 RVA: 0x001D502D File Offset: 0x001D322D
		public bool CanSit
		{
			get
			{
				return this.CanStandAt(0f);
			}
		}

		// Token: 0x06008B32 RID: 35634 RVA: 0x0049CA2C File Offset: 0x0049AC2C
		public virtual bool CanStandAt(float h)
		{
			if (this.IsInPronePose && this.PhysicalConditionIs(EPhysicalCondition.UsingMeds))
			{
				return false;
			}
			if (h < this.PoseLevel && !this.IsInPronePose)
			{
				return true;
			}
			h = Mathf.Lerp(0.875f, 1.15f, h);
			float y = h * 1.25f / 2f;
			int num = Physics.OverlapBoxNonAlloc(this.PlayerTransform.position + Vector3.up * (h * 0.75f), new Vector3(0.21f, y, 0.21f), this.CollidersAllocated, this.PlayerTransform.rotation, this.GroundMaskPlusPlayer, QueryTriggerInteraction.Ignore);
			bool flag = false;
			for (int i = 0; i < num; i++)
			{
				Collider col = this.CollidersAllocated[i];
				Player playerByCollider = Singleton<GameWorld>.Instance.GetPlayerByCollider(col);
				if (playerByCollider == null || playerByCollider != this._player)
				{
					flag = true;
					IL_E3:
					return !flag;
				}
			}
			goto IL_E3;
		}

		// Token: 0x17001536 RID: 5430
		// (get) Token: 0x06008B33 RID: 35635 RVA: 0x001D503A File Offset: 0x001D323A
		public float Overlap
		{
			get
			{
				return this._player.ProceduralWeaponAnimation.TurnAway.OverlapValue;
			}
		}

		// Token: 0x17001537 RID: 5431
		// (get) Token: 0x06008B34 RID: 35636 RVA: 0x001D5051 File Offset: 0x001D3251
		public float OverlapDepth
		{
			get
			{
				if (!this._player.ProceduralWeaponAnimation.TurnAway.OverlapsWithPlayer)
				{
					return this._player.ProceduralWeaponAnimation.TurnAway.OverlapDepth;
				}
				return 0f;
			}
		}

		// Token: 0x17001538 RID: 5432
		// (get) Token: 0x06008B35 RID: 35637 RVA: 0x001D5085 File Offset: 0x001D3285
		public Player.BetterValueBlender IK
		{
			get
			{
				return this._player.ThirdIkWeight;
			}
		}

		// Token: 0x06008B36 RID: 35638 RVA: 0x001D5092 File Offset: 0x001D3292
		public void SpawnKeyInHands(Item item, string parentBone)
		{
			this._player.SpawnInHands(item, parentBone);
		}

		// Token: 0x06008B37 RID: 35639 RVA: 0x001D50A1 File Offset: 0x001D32A1
		public void RemoveKeyFromHand()
		{
			this._player.ClearHands();
		}

		// Token: 0x06008B38 RID: 35640 RVA: 0x001D50AE File Offset: 0x001D32AE
		public bool IsHandsProcessing()
		{
			return this._player.HandsController.IsHandsProcessing();
		}

		// Token: 0x06008B39 RID: 35641 RVA: 0x001D50C0 File Offset: 0x001D32C0
		public void LockedDoorOpened(bool breached)
		{
			this._player.StatisticsManager.AddDoorExperience(breached);
		}

		// Token: 0x17001539 RID: 5433
		// (get) Token: 0x06008B3A RID: 35642 RVA: 0x001D50D3 File Offset: 0x001D32D3
		public Dictionary<EPlayerState, BaseMovementState> States
		{
			get
			{
				return this.States_1;
			}
		}

		// Token: 0x06008B3B RID: 35643 RVA: 0x0049CB20 File Offset: 0x0049AD20
		public BaseMovementState GetNewStateFabric(EPlayerState name, int stateNameHash, bool createUnique)
		{
			BaseMovementState newState;
			this.States_1.TryGetValue(name, out newState);
			if (newState == null || createUnique)
			{
				newState = this.GetNewState(name, false);
				this.States_1[name] = newState;
			}
			return newState;
		}

		// Token: 0x06008B3C RID: 35644 RVA: 0x0049CB5C File Offset: 0x0049AD5C
		public BaseMovementState GetNewAIStateFabric(EPlayerState name, int stateNameHash, bool createUnique)
		{
			BaseMovementState newState;
			this.States_1.TryGetValue(name, out newState);
			if (newState == null)
			{
				newState = this.GetNewState(name, true);
				this.States_1[name] = newState;
			}
			return newState;
		}

		// Token: 0x06008B3D RID: 35645 RVA: 0x0049CB94 File Offset: 0x0049AD94
		public void method_20(IPlayerStateContainerBehaviour[] states)
		{
			this.StateHashes = states.Select(new Func<IPlayerStateContainerBehaviour, int>(MovementContext.Class1396.class1396_0.method_0)).ToList<int>();
			this.StateHashes.Sort();
			this.StatesHashToName = states.ToDictionary(new Func<IPlayerStateContainerBehaviour, int>(MovementContext.Class1396.class1396_0.method_1), new Func<IPlayerStateContainerBehaviour, EPlayerState>(MovementContext.Class1396.class1396_0.method_2));
			this.StatesHashToIndex = new Dictionary<int, int>();
			MovementContext.StatesIndexToName.Clear();
			for (int i = 0; i < this.StateHashes.Count; i++)
			{
				this.StatesHashToIndex[this.StateHashes[i]] = i;
				MovementContext.StatesIndexToName[i] = this.StatesHashToName[this.StateHashes[i]];
			}
		}

		// Token: 0x06008B3E RID: 35646 RVA: 0x0049CC8C File Offset: 0x0049AE8C
		public int GetStateHashTableIndex(int hash)
		{
			int result;
			try
			{
				result = this.StatesHashToIndex[hash];
			}
			catch (Exception)
			{
				Debug.LogError("hash=" + hash.ToString());
				throw;
			}
			return result;
		}

		// Token: 0x06008B3F RID: 35647 RVA: 0x001D50DB File Offset: 0x001D32DB
		public int GetStateHash(int index)
		{
			return this.StateHashes[index];
		}

		// Token: 0x06008B40 RID: 35648 RVA: 0x001D50E9 File Offset: 0x001D32E9
		public EPlayerState GetStateNameByHash(int hash)
		{
			return this.StatesHashToName[hash];
		}

		// Token: 0x06008B41 RID: 35649 RVA: 0x0049CCD4 File Offset: 0x0049AED4
		public static EPlayerState GetStateNameByIndex(int index)
		{
			EPlayerState result;
			if (MovementContext.StatesIndexToName.TryGetValue(index, out result))
			{
				return result;
			}
			return EPlayerState.None;
		}

		// Token: 0x1700153A RID: 5434
		// (get) Token: 0x06008B42 RID: 35650 RVA: 0x0049CCF4 File Offset: 0x0049AEF4
		public int CurrentAnimatorStateIndex
		{
			get
			{
				int num = this.CurrentState.AnimatorStateHash;
				if (num != -1)
				{
					this.LastNormalHashSuperCrutch = num;
				}
				else
				{
					num = this.LastNormalHashSuperCrutch;
				}
				return this.GetStateHashTableIndex(num);
			}
		}

		// Token: 0x06008B43 RID: 35651 RVA: 0x0049CD28 File Offset: 0x0049AF28
		public virtual BaseMovementState GetNewState(EPlayerState name, bool isAI = false)
		{
			BaseMovementState result = null;
			switch (name)
			{
			case EPlayerState.Idle:
				return new IdleStateClass(this);
			case EPlayerState.ProneIdle:
				if (isAI)
				{
					return new ProneAIIdleStateClass(this);
				}
				return new ProneIdleStateClass(this);
			case EPlayerState.ProneMove:
				if (isAI)
				{
					return new ProneAIMoveStateClass(this);
				}
				return new ProneMoveStateClass(this);
			case EPlayerState.Run:
				return new RunStateClass(this);
			case EPlayerState.Sprint:
				return new SprintStateClass(this);
			case EPlayerState.Jump:
				return new JumpStateClass(this);
			case EPlayerState.FallDown:
				return result;
			case EPlayerState.Transition:
				return new TransitionStateClass(this);
			case EPlayerState.BreachDoor:
				return new BreachDoorStateClass(this);
			case EPlayerState.Loot:
				return new LootingStateClass(this);
			case EPlayerState.Pickup:
				return new PickupStateClass(this);
			case EPlayerState.Sidestep:
				return new SideStepStateClass(this);
			case EPlayerState.DoorInteraction:
			case EPlayerState.DoorInteractionZombieState:
				return new DoorInteractionStateClass(this);
			case EPlayerState.Approach:
				return new ApproachStateClass(this);
			case EPlayerState.Prone2Stand:
				return new Prone2StandStateClass(this);
			case EPlayerState.Transit2Prone:
				return new Transit2ProneStateClass(this);
			case EPlayerState.Plant:
				return new PlantStateClass(this);
			case EPlayerState.Stationary:
				return new StationaryStateClass(this);
			case EPlayerState.Roll:
				return new RollStateClass(this);
			case EPlayerState.JumpLanding:
				return new JumpLandingStateClass(this);
			case EPlayerState.ClimbOver:
				return new ClimbOverStateClass(this);
			case EPlayerState.ClimbUp:
				return new ClimbUpStateClass(this);
			case EPlayerState.VaultingFallDown:
				return new GClass2136(this);
			case EPlayerState.VaultingLanding:
				return new GClass2126(this);
			case EPlayerState.BlindFire:
				return new BlindFireStateClass(this);
			case EPlayerState.IdleWeaponMounting:
				return new IdleWeaponMountingStateClass(this, this._player);
			case EPlayerState.IdleZombieState:
				return new IdleZombieStateClass(this);
			case EPlayerState.MoveZombieState:
				return new MoveZombieStateClass(this);
			case EPlayerState.TurnZombieState:
				return new GClass2141(this);
			case EPlayerState.StartMoveZombieState:
				return new GClass2144(this);
			case EPlayerState.EndMoveZombieState:
				return new GClass2143(this);
			}
			throw new ArgumentOutOfRangeException(name.ToString() + " has no association with state class");
		}

		// Token: 0x06008B44 RID: 35652 RVA: 0x001D50F7 File Offset: 0x001D32F7
		public void FovCompensationOn(bool on)
		{
			if (on)
			{
				this._player.SetCompensationScale(false);
				return;
			}
			this._player.RestoreRibcageScale();
		}

		// Token: 0x06008B45 RID: 35653 RVA: 0x0049CF50 File Offset: 0x0049B150
		public virtual void ProjectMotionToSurface(ref Vector3 motion)
		{
			float avarage = this.NormalDotHistory.Avarage;
			if (avarage < 0.995f && avarage > 0.5f)
			{
				Vector3 normalized = Vector3.Cross(new Vector3(motion.z, 0f, -motion.x), this.SurfaceNormal).normalized;
				if (normalized.y < 0f)
				{
					float num = Vector3.Dot(normalized, motion.normalized);
					if (0.5f <= num && num <= 1f)
					{
						motion = normalized * (motion.magnitude / num);
					}
				}
			}
		}

		// Token: 0x1700153B RID: 5435
		// (get) Token: 0x06008B46 RID: 35654 RVA: 0x001D5114 File Offset: 0x001D3314
		public IPlayerStateContainerBehaviour[] GetInitedMovementState
		{
			get
			{
				return this.MovementStates;
			}
		}

		// Token: 0x06008B47 RID: 35655 RVA: 0x0049CFE4 File Offset: 0x0049B1E4
		public virtual void ApplyGravity(ref Vector3 motion, float deltaTime, bool stickToGround)
		{
			if (!this._player.CharacterController.ShouldStickToGround)
			{
				return;
			}
			if (stickToGround)
			{
				if (this.FreefallTime >= 0.25f && !this.IsGrounded)
				{
					motion *= 1f / (1f + 2f * this.FreefallTime);
					motion += MovementState.G * (this.FreefallTime * deltaTime);
				}
				else if (this.Slope.sqrMagnitude > 0f)
				{
					motion += this.Slope * (MovementState.G_y * deltaTime);
				}
				else
				{
					motion += MovementState.G * (this.FreefallTime * deltaTime);
				}
			}
			if (this.IsGrounded)
			{
				this.FreefallTime = 0f;
				this.HasLastHeight = false;
				return;
			}
			this.FreefallTime += deltaTime;
			this.LastPlayerHeight = this.TransformPosition.y;
			this.HasLastHeight = true;
		}

		// Token: 0x1700153C RID: 5436
		// (get) Token: 0x06008B48 RID: 35656 RVA: 0x001D511C File Offset: 0x001D331C
		public Vector3 POMOffset
		{
			get
			{
				return this._player.POM.GetOffsetXZ();
			}
		}

		// Token: 0x06008B49 RID: 35657 RVA: 0x0049D10C File Offset: 0x0049B30C
		public virtual void LimitMotionXZ(ref Vector3 motion, float deltaTime, float threshold = 0.0001f)
		{
			this.InputMotionBeforeLimit = motion / deltaTime;
			if (this._player.POM == null)
			{
				return;
			}
			this._player.POM.Calculate(motion);
			Vector3 vector = this.POMOffset;
			if (vector.sqrMagnitude < threshold)
			{
				return;
			}
			vector = Vector3.ClampMagnitude(vector, Mathf.Max(0.05f, motion.magnitude + 0.01f));
			motion += vector;
		}

		// Token: 0x06008B4A RID: 35658 RVA: 0x0049D198 File Offset: 0x0049B398
		public Vector3 RotationOverlapPrediction(Vector3 motion, Quaternion rotation, Transform rotationPivot)
		{
			if (this._player.POM == null)
			{
				return Vector3.zero;
			}
			Vector3 position = this._player.POM.Collider.transform.position;
			Vector3 eulerAngles = this._player.PlayerBones.AnimatedTransform.eulerAngles;
			Quaternion quaternion = Quaternion.Euler(eulerAngles.x, this.Yaw, eulerAngles.z);
			Matrix4x4 matrix4x = Matrix4x4.TRS(rotationPivot.position, quaternion, Vector3.one);
			Vector3 point = rotation * matrix4x.inverse.MultiplyPoint3x4(position);
			Vector3 b = matrix4x.MultiplyPoint3x4(point);
			Vector3 motion2 = motion + b - position;
			this._player.POM.Calculate(motion2, rotation * quaternion);
			return this._player.POM.GetOffsetXZ();
		}

		// Token: 0x06008B4B RID: 35659 RVA: 0x0049D278 File Offset: 0x0049B478
		public bool IsAbleToRotateProne(Vector3 motion)
		{
			Quaternion animatorDeltaRotation = this.AnimatorDeltaRotation;
			Quaternion predictionRotation = animatorDeltaRotation * animatorDeltaRotation * animatorDeltaRotation;
			ECantRotate ecantRotate;
			return this.IsAbleToRotateProne(motion, this.Yaw - this.PreviousYaw, predictionRotation, this._player.PlayerBones.Spine1, out ecantRotate);
		}

		// Token: 0x06008B4C RID: 35660 RVA: 0x0049D2C4 File Offset: 0x0049B4C4
		public virtual bool IsAbleToRotateProne(Vector3 motion, float deltaYaw, Quaternion predictionRotation, Transform pivot, out ECantRotate cause)
		{
			bool flag = false;
			if (Math.Abs(deltaYaw) > 1E-45f)
			{
				if (!(flag = (this.RotationOverlapPrediction(motion, predictionRotation, pivot).sqrMagnitude < 1E-06f)))
				{
					cause = ECantRotate.MinAng;
					return false;
				}
				Vector3 vector = this.TransformRotation * predictionRotation * Vector3.forward;
				Vector3 normalized = Vector3.Cross(new Vector3(vector.z, 0f, -vector.x), this.SurfaceNormal).normalized;
				if (flag &= this.HasGround(0.55f, new Vector3?(normalized), 0.15f))
				{
					flag &= this.HasGround(0.75f, new Vector3?(-normalized), 0.15f);
				}
				cause = ECantRotate.NotGround;
			}
			cause = ECantRotate.Epsilon;
			return flag;
		}

		// Token: 0x06008B4D RID: 35661 RVA: 0x0049D38C File Offset: 0x0049B58C
		public virtual void LimitProneMotion(ref Vector3 motion)
		{
			if (motion.magnitude <= 1E-45f)
			{
				return;
			}
			Vector3 vector = this.InverseTransformVector(motion);
			float x = vector.x;
			float z = vector.z;
			bool flag = false;
			Vector3 playerRealForward = this.PlayerRealForward;
			Vector3 vector2 = new Vector3(playerRealForward.z, 0f, -playerRealForward.x);
			if (Mathf.Abs(x) > 0.0001f)
			{
				float d = Mathf.Sign(x);
				if (!this.HasGround(0.1f, new Vector3?(vector2 * d), 0.15f))
				{
					flag = true;
					vector.x = -x;
				}
			}
			if (Mathf.Abs(z) > 0.0001f)
			{
				float d = Mathf.Sign(z);
				Vector3 normalized = Vector3.Cross(vector2, this.SurfaceNormal).normalized;
				if (!this.HasGround(0.6f, new Vector3?(normalized * d), 0.15f))
				{
					flag = true;
					vector.z = -z;
				}
			}
			if (flag)
			{
				motion = this.TransformVector(vector);
			}
		}

		// Token: 0x06008B4E RID: 35662 RVA: 0x001D512E File Offset: 0x001D332E
		public void SetPatrol(bool b)
		{
			this.IsInPatrol = b;
			this._player.HandsAnimator.SetPatrol(this.IsInPatrol || this.BlockFirearms_1);
		}

		// Token: 0x06008B4F RID: 35663 RVA: 0x001D5158 File Offset: 0x001D3358
		public void RestorePreviousPatrol()
		{
			this.SetPatrol(this.IsInPatrol);
		}

		// Token: 0x1700153D RID: 5437
		// (get) Token: 0x06008B50 RID: 35664 RVA: 0x001D5166 File Offset: 0x001D3366
		// (set) Token: 0x06008B51 RID: 35665 RVA: 0x001D516E File Offset: 0x001D336E
		public bool BlockFirearms
		{
			get
			{
				return this.BlockFirearms_1;
			}
			set
			{
				this.BlockFirearms_1 = value;
				this.RestorePreviousPatrol();
			}
		}

		// Token: 0x06008B52 RID: 35666 RVA: 0x001D517D File Offset: 0x001D337D
		public void ResetSpeedAfterSprint()
		{
			this.SetCharacterMovementSpeed(this.MaxSpeed, false);
			this.RaiseChangeSpeedEvent();
		}

		// Token: 0x1700153E RID: 5438
		// (get) Token: 0x06008B53 RID: 35667 RVA: 0x001D5192 File Offset: 0x001D3392
		public Quaternion AnimatorDeltaRotation
		{
			get
			{
				return this.PlayerAnimator_1.DeltaRotation;
			}
		}

		// Token: 0x1700153F RID: 5439
		// (get) Token: 0x06008B54 RID: 35668 RVA: 0x001D519F File Offset: 0x001D339F
		public Vector3 PlayerAnimatorDeltaPosition
		{
			get
			{
				if (!this.IgnoreDeltaMovement)
				{
					return this.PlayerAnimator_1.DeltaPosition;
				}
				return Vector3.zero;
			}
		}

		// Token: 0x17001540 RID: 5440
		// (set) Token: 0x06008B55 RID: 35669 RVA: 0x001D51BA File Offset: 0x001D33BA
		public float PlayerAnimatorTransitionSpeed
		{
			set
			{
				PlayerAnimator playerAnimator_ = this.PlayerAnimator_1;
				if (playerAnimator_ == null)
				{
					return;
				}
				playerAnimator_.SetTransitionSpeed(value);
			}
		}

		// Token: 0x06008B56 RID: 35670 RVA: 0x001D51CD File Offset: 0x001D33CD
		public void RaiseChangeSpeedEvent()
		{
			this._player.RaiseChangeSpeedEvent();
		}

		// Token: 0x06008B57 RID: 35671 RVA: 0x0049D498 File Offset: 0x0049B698
		public void IgnoreInteractionCollision(Collider c2, bool ignore)
		{
			if (ignore && c2 != null)
			{
				this.IgnoredColliders.Add(c2);
				Physics.IgnoreCollision(this._player.POM.Collider, c2);
				EFTPhysicsClass.IgnoreCollision(this.CharacterController.GetCollider(), c2, true);
				return;
			}
			for (int i = 0; i < this.CoroutineColliders.Length; i++)
			{
				Physics.IgnoreCollision(this._player.POM.Collider, this.CoroutineColliders[i], false);
				EFTPhysicsClass.IgnoreCollision(this.CharacterController.GetCollider(), this.CoroutineColliders[i], false);
			}
			this.CoroutineColliders = new Collider[this.IgnoredColliders.Count];
			this.IgnoredColliders.CopyTo(this.CoroutineColliders);
			this.IgnoredColliders.Clear();
			this._player.StartCoroutine(this.UnignoreCollision());
		}

		// Token: 0x06008B58 RID: 35672 RVA: 0x001D51DA File Offset: 0x001D33DA
		public IEnumerator UnignoreCollision()
		{
			MovementContext.Class1399 @class = new MovementContext.Class1399(0);
			@class.movementContext_0 = this;
			return @class;
		}

		// Token: 0x06008B59 RID: 35673 RVA: 0x0049D574 File Offset: 0x0049B774
		public virtual void OnControllerColliderHit(ControllerColliderHit hit)
		{
			if (Time.realtimeSinceStartup > this.TimeSinceLastCCCollision)
			{
				this.CCHits.Clear();
				this.CCAllHits.Clear();
			}
			this.CCAllHits.Add(hit);
			this.TimeSinceLastCCCollision = Time.realtimeSinceStartup;
			ICharacterController characterController = this.CharacterController;
			float num = characterController.height / 2f - characterController.radius;
			if (!characterController.isGrounded)
			{
				return;
			}
			if (this.PlayerColliderCenter.y > hit.point.y + num)
			{
				Debug.DrawRay(hit.point, hit.normal, Color.blue, Time.deltaTime);
				this.CCHits.Add(hit);
			}
		}

		// Token: 0x06008B5A RID: 35674 RVA: 0x0049D620 File Offset: 0x0049B820
		public string ControllerColliderHits()
		{
			StringBuilder stringBuilder = new StringBuilder();
			for (int i = 0; i < this.CCAllHits.Count; i++)
			{
				ControllerColliderHit controllerColliderHit = this.CCAllHits[i];
				if (i != 0)
				{
					stringBuilder.Append(", ");
				}
				stringBuilder.AppendFormat("{0}:{1}", controllerColliderHit.gameObject, controllerColliderHit.gameObject.layer);
			}
			return stringBuilder.ToString();
		}

		// Token: 0x06008B5B RID: 35675 RVA: 0x0049D690 File Offset: 0x0049B890
		public void SetBlindFire(int b)
		{
			if (this._player.HandsController == null || this._player.UsedSimplifiedSkeleton)
			{
				return;
			}
			if (b != 0)
			{
				this._player.RemoveLeftHandItem(3f);
			}
			Player.FirearmController firearmController = this._player.HandsController as Player.FirearmController;
			if (firearmController == null)
			{
				this.PlayerAnimatorSetBlindFire(0f);
				this._player.HandsController.BlindFire(0);
				this.BlindFire = 0;
				return;
			}
			if (!firearmController.CanSetBlindFire && b != 0)
			{
				return;
			}
			this.BlindFire = b;
			firearmController.BlindFire(b);
			this.PlayerAnimatorSetBlindFire((float)b);
		}

		// Token: 0x06008B5C RID: 35676 RVA: 0x0049D72C File Offset: 0x0049B92C
		public void ChangeSpeedLimit(float speedDelta, Player.ESpeedLimit cause)
		{
			if (this.SpeedLimits.ContainsKey(cause))
			{
				this.SpeedLimits[cause] = Mathf.Min(this.SpeedLimits[cause], speedDelta);
			}
			else
			{
				this.SpeedLimits.Add(cause, speedDelta);
			}
			this.method_5();
		}

		// Token: 0x06008B5D RID: 35677 RVA: 0x0049D77C File Offset: 0x0049B97C
		public void ChangeSpeedLimit(float speedDelta, Player.ESpeedLimit cause, float duration)
		{
			if (this.SpeedLimitTimings.ContainsKey(cause))
			{
				this.SpeedLimitTimings[cause] = Mathf.Max(this.SpeedLimitTimings[cause], Time.realtimeSinceStartup + duration);
			}
			else
			{
				this.SpeedLimitTimings.Add(cause, Time.realtimeSinceStartup + duration);
			}
			this.ChangeSpeedLimit(speedDelta, cause);
		}

		// Token: 0x06008B5E RID: 35678 RVA: 0x001D51E9 File Offset: 0x001D33E9
		public void RotateFail(ECantRotate cantRotate)
		{
			Action<ECantRotate> onCantRotate = this.OnCantRotate;
			if (onCantRotate == null)
			{
				return;
			}
			onCantRotate(cantRotate);
		}

		// Token: 0x06008B5F RID: 35679 RVA: 0x001D51FC File Offset: 0x001D33FC
		public virtual void PlayerAnimatorEnableInert(bool enabled)
		{
			this.PlayerAnimator_1.EnableInert(enabled);
		}

		// Token: 0x06008B60 RID: 35680 RVA: 0x001D520A File Offset: 0x001D340A
		public virtual void PlayerAnimatorEnableSprint(bool enabled, bool dontChangeLeftStanceValue = false)
		{
			this.PlayerAnimator_1.EnableSprint(enabled);
		}

		// Token: 0x06008B61 RID: 35681 RVA: 0x001D5218 File Offset: 0x001D3418
		public virtual void PlayerAnimatorSetSprintToIdleSpeed(float value)
		{
			this.PlayerAnimator_1.Animator.speed = value;
		}

		// Token: 0x06008B62 RID: 35682 RVA: 0x001D522B File Offset: 0x001D342B
		public virtual void PlayerAnimatorEnableKick(bool enabled)
		{
			this.PlayerAnimator_1.EnableKick(enabled);
		}

		// Token: 0x06008B63 RID: 35683 RVA: 0x001D5239 File Offset: 0x001D3439
		public virtual void PlayerAnimatorEnableLanding(bool enabled)
		{
			this.PlayerAnimator_1.EnableLanding(enabled);
		}

		// Token: 0x06008B64 RID: 35684 RVA: 0x001D5247 File Offset: 0x001D3447
		public virtual void PlayerAnimatorEnableJump(bool enabled)
		{
			this.PlayerAnimator_1.EnableJump(enabled);
		}

		// Token: 0x06008B65 RID: 35685 RVA: 0x001D5255 File Offset: 0x001D3455
		public virtual void PlayerAnimatorEnableLoot(bool enabled)
		{
			this.PlayerAnimator_1.EnableLoot(enabled);
		}

		// Token: 0x06008B66 RID: 35686 RVA: 0x001D5263 File Offset: 0x001D3463
		public virtual void PlayerAnimatorSetAimAngle(float movementContextPitch)
		{
			this.PlayerAnimator_1.SetAimAngle(movementContextPitch);
		}

		// Token: 0x06008B67 RID: 35687 RVA: 0x001D5271 File Offset: 0x001D3471
		public virtual void PlayerAnimatorSetDeltaRotation(float movementContextPitch)
		{
			this.PlayerAnimator_1.SetDeltaRotation(movementContextPitch);
		}

		// Token: 0x06008B68 RID: 35688 RVA: 0x001D527F File Offset: 0x001D347F
		public virtual void PlayerAnimatorEnableFallingDown(bool enabled)
		{
			this.PlayerAnimator_1.EnableFallingDown(enabled);
		}

		// Token: 0x06008B69 RID: 35689 RVA: 0x001D528D File Offset: 0x001D348D
		public virtual void PlayerAnimatorEnableProneReload(bool enabled)
		{
			this.PlayerAnimator_1.EnableProneReload(enabled);
		}

		// Token: 0x06008B6A RID: 35690 RVA: 0x001D529B File Offset: 0x001D349B
		public virtual void PlayerAnimatorSetDiscreteDirection(EMovementDirection discreteDirection)
		{
			this.PlayerAnimator_1.SetDiscreteDirection(discreteDirection);
		}

		// Token: 0x06008B6B RID: 35691 RVA: 0x001D52A9 File Offset: 0x001D34A9
		public virtual void PlayerAnimatorEnableProne(bool enabled)
		{
			this.PlayerAnimator_1.EnableProne(enabled);
		}

		// Token: 0x06008B6C RID: 35692 RVA: 0x001D52B7 File Offset: 0x001D34B7
		public virtual void PlayerAnimatorSetCharacterMovementSpeed(float smoothedCharacterMovementSpeed)
		{
			this.PlayerAnimator_1.SetCharacterMovementSpeed(smoothedCharacterMovementSpeed);
		}

		// Token: 0x06008B6D RID: 35693 RVA: 0x001D52C5 File Offset: 0x001D34C5
		public virtual void PlayerAnimatorSetPoseLevel(float smoothedPoseLevel)
		{
			if (this._player.UsedSimplifiedSkeleton)
			{
				return;
			}
			this.PlayerAnimator_1.SetPoseLevel(smoothedPoseLevel);
		}

		// Token: 0x06008B6E RID: 35694 RVA: 0x001D52E1 File Offset: 0x001D34E1
		public virtual void PlayerAnimatorSetTilt(float smoothedTilt)
		{
			this.PlayerAnimator_1.SetTilt(smoothedTilt);
		}

		// Token: 0x06008B6F RID: 35695 RVA: 0x001D52EF File Offset: 0x001D34EF
		public virtual void PlayerAnimatorSetBlindFire(float blindFire)
		{
			this.PlayerAnimator_1.SetBlindFire(blindFire);
		}

		// Token: 0x06008B70 RID: 35696 RVA: 0x001D52FD File Offset: 0x001D34FD
		public virtual void PlayerAnimatorSetMovementDirection(Vector2 movementDirection)
		{
			this.PlayerAnimator_1.SetMovementDirection(movementDirection);
		}

		// Token: 0x06008B71 RID: 35697 RVA: 0x001D530B File Offset: 0x001D350B
		public virtual void PlayerAnimatorSetStep(int step)
		{
			this.PlayerAnimator_1.SetStep(step);
		}

		// Token: 0x06008B72 RID: 35698 RVA: 0x001D5319 File Offset: 0x001D3519
		public virtual void PlayerAnimatorSetFallingDownFloat(float val)
		{
			this.PlayerAnimator_1.SetFallingDownFloat(val);
		}

		// Token: 0x06008B73 RID: 35699 RVA: 0x001D5327 File Offset: 0x001D3527
		public virtual void PlayerAnimatorSetInteraction(bool isInteracting, bool approached = false)
		{
			this.PlayerAnimator_1.SetInteraction(isInteracting, approached);
		}

		// Token: 0x06008B74 RID: 35700 RVA: 0x001D5336 File Offset: 0x001D3536
		public virtual void PlayerAnimatorSetKickSucceed(bool nextBreachResult)
		{
			this.PlayerAnimator_1.SetKickSucceed(nextBreachResult);
		}

		// Token: 0x06008B75 RID: 35701 RVA: 0x001D5344 File Offset: 0x001D3544
		public virtual void PlayerAnimatorSetDoorBreak(bool isInteracting, bool approached = false)
		{
			this.PlayerAnimator_1.SetDoorBreak(isInteracting, approached);
		}

		// Token: 0x06008B76 RID: 35702 RVA: 0x001D5353 File Offset: 0x001D3553
		public virtual void PlayerAnimatorSetDeflected(bool deflected)
		{
			this.PlayerAnimator_1.SetDeflected(deflected);
		}

		// Token: 0x06008B77 RID: 35703 RVA: 0x001D5361 File Offset: 0x001D3561
		public virtual void PlayerAnimatorSetSwingSpeed(float speed)
		{
			this.PlayerAnimator_1.SetSwingSpeed(speed);
		}

		// Token: 0x06008B78 RID: 35704 RVA: 0x001D536F File Offset: 0x001D356F
		public void PlayerAnimatorSetWeaponId(PlayerAnimator.EWeaponAnimationType index)
		{
			if (this._player.HandsController == null)
			{
				this.PlayerAnimator_1.SetWeaponId(index);
				return;
			}
			this._player.StartCoroutine(this.method_21(index));
		}

		// Token: 0x06008B79 RID: 35705 RVA: 0x001D53A4 File Offset: 0x001D35A4
		public IEnumerator method_21(PlayerAnimator.EWeaponAnimationType index)
		{
			MovementContext.Class1398 @class = new MovementContext.Class1398(0);
			@class.movementContext_0 = this;
			@class.index = index;
			return @class;
		}

		// Token: 0x06008B7A RID: 35706 RVA: 0x001D53BA File Offset: 0x001D35BA
		public void PlayerAnimatorSetApproached(bool b)
		{
			this.PlayerAnimator_1.SetApproached(b);
		}

		// Token: 0x06008B7B RID: 35707 RVA: 0x001D53C8 File Offset: 0x001D35C8
		public void PlayerAnimatorSetStationary(bool b)
		{
			this.PlayerAnimator_1.SetStationary(b);
		}

		// Token: 0x06008B7C RID: 35708 RVA: 0x001D53D6 File Offset: 0x001D35D6
		public void PlayerAnimatorSetStationaryAnimation(int index)
		{
			this.PlayerAnimator_1.SetStationaryType(index);
		}

		// Token: 0x06008B7D RID: 35709 RVA: 0x001D53E4 File Offset: 0x001D35E4
		public void PlayerAnimatorSetObstacleHeight(float height)
		{
			this.PlayerAnimator_1.SetVaultingHeight(height);
		}

		// Token: 0x06008B7E RID: 35710 RVA: 0x001D53F2 File Offset: 0x001D35F2
		public void PlayerAnimatorSetObstacleLength(float length)
		{
			this.PlayerAnimator_1.SetVaultingLength(length);
		}

		// Token: 0x06008B7F RID: 35711 RVA: 0x001D5400 File Offset: 0x001D3600
		public void PlayerAnimatorSetDoVault(bool doVault)
		{
			this.PlayerAnimator_1.SetDoVault(doVault);
		}

		// Token: 0x06008B80 RID: 35712 RVA: 0x001D540E File Offset: 0x001D360E
		public void PlayerAnimatorSetDoClimb(bool doClimb)
		{
			this.PlayerAnimator_1.SetDoClimb(doClimb);
		}

		// Token: 0x06008B81 RID: 35713 RVA: 0x001D541C File Offset: 0x001D361C
		public void PlayerAnimatorSetAbsoluteForwardVelocity(float velocity)
		{
			this.PlayerAnimator_1.SetAbsoluteForwardVelocity(velocity);
		}

		// Token: 0x06008B82 RID: 35714 RVA: 0x001D542A File Offset: 0x001D362A
		public void PlayerAnimatorSetBehindObstacleRatio(float height)
		{
			this.PlayerAnimator_1.SetBehindObstacleRatio(height);
		}

		// Token: 0x06008B83 RID: 35715 RVA: 0x001D5438 File Offset: 0x001D3638
		public float PlayerAnimatorGetObstacleLength()
		{
			return this.PlayerAnimator_1.GetVaultingLength();
		}

		// Token: 0x06008B84 RID: 35716 RVA: 0x001D5445 File Offset: 0x001D3645
		public float PlayerAnimatorGetObstacleHeight()
		{
			return this.PlayerAnimator_1.GetVaultingHeight();
		}

		// Token: 0x06008B85 RID: 35717 RVA: 0x001D5452 File Offset: 0x001D3652
		public void PlayerAnimatorSetIsVaulting(bool isVaulting)
		{
			this.PlayerAnimator_1.SetIsVaulting(isVaulting);
		}

		// Token: 0x06008B86 RID: 35718 RVA: 0x001D5460 File Offset: 0x001D3660
		public bool PlayerAnimatorGetIsVaulting()
		{
			return this.PlayerAnimator_1.GetIsVaulting();
		}

		// Token: 0x06008B87 RID: 35719 RVA: 0x001D546D File Offset: 0x001D366D
		public bool PlayerAnimatorIsJumpSetted()
		{
			return this.PlayerAnimator_1.IsJumpSetted();
		}

		// Token: 0x06008B88 RID: 35720 RVA: 0x001D547A File Offset: 0x001D367A
		public void UpdateVaultingSpeedLimit()
		{
			GClass2175 speedLimiter = this.SpeedLimiter;
			if (speedLimiter == null)
			{
				return;
			}
			speedLimiter.Update(this.CurrentState.Name, this.SkillManager.Strength.SummaryLevel, 1f);
		}

		// Token: 0x06008B89 RID: 35721 RVA: 0x001D54AC File Offset: 0x001D36AC
		public bool IsAnimatorInTransitionState(int layer)
		{
			return this.PlayerAnimator_1.Animator.IsInTransition(layer);
		}

		// Token: 0x06008B8A RID: 35722 RVA: 0x0049D7D8 File Offset: 0x0049B9D8
		public void PlayerAnimatorPointOfView(EPointOfView pointOfView)
		{
			bool flag = pointOfView == EPointOfView.ThirdPerson;
			this.PlayerAnimator_1.SetIsThirdPerson(flag);
			this.PlayerAnimator_1.SetLayerWeight(1, (float)(flag ? 1 : 0));
		}

		// Token: 0x17001541 RID: 5441
		// (get) Token: 0x06008B8B RID: 35723 RVA: 0x001D54BF File Offset: 0x001D36BF
		public bool IsAnimatorInteractionOn
		{
			get
			{
				return this.PlayerAnimator_1.IsInteractionOn();
			}
		}

		// Token: 0x17001542 RID: 5442
		// (get) Token: 0x06008B8C RID: 35724 RVA: 0x0049D80C File Offset: 0x0049BA0C
		public virtual Error CanInteract
		{
			get
			{
				if (this._player.HandsController.IsInInteraction() || this._player.MovementContext.GetHandProgress() > 0f)
				{
					return new GClass1522("Busy now, can't interact");
				}
				if (!this._player.CurrentState.CanInteract)
				{
					return new GClass1522("Can't interact in " + this._player.CurrentState.Name.ToString());
				}
				if (this.IsInPronePose && !this.CanSit)
				{
					return new GClass1522("Can't reach");
				}
				return null;
			}
		}

		// Token: 0x17001543 RID: 5443
		// (set) Token: 0x06008B8D RID: 35725 RVA: 0x001D54CC File Offset: 0x001D36CC
		public virtual bool StateLocksInventory
		{
			set
			{
				this._player.InventoryController.Locked = value;
			}
		}

		// Token: 0x17001544 RID: 5444
		// (get) Token: 0x06008B8E RID: 35726 RVA: 0x001D54DF File Offset: 0x001D36DF
		// (set) Token: 0x06008B8F RID: 35727 RVA: 0x001D54E7 File Offset: 0x001D36E7
		public StationaryWeapon StationaryWeapon
		{
			get
			{
				return this.StationaryWeapon_1;
			}
			set
			{
				this.StationaryWeapon_1 = value;
			}
		}

		// Token: 0x17001545 RID: 5445
		// (get) Token: 0x06008B90 RID: 35728 RVA: 0x001D54F0 File Offset: 0x001D36F0
		public bool IsStationaryWeaponInHands
		{
			get
			{
				return this.StationaryWeapon_1 != null && this.StationaryWeapon_1.Item == this._player.HandsController.Item;
			}
		}

		// Token: 0x17001546 RID: 5446
		// (get) Token: 0x06008B91 RID: 35729 RVA: 0x001D551F File Offset: 0x001D371F
		// (set) Token: 0x06008B92 RID: 35730 RVA: 0x001D5527 File Offset: 0x001D3727
		public EMovementDirection DiscreteDirection
		{
			get
			{
				return this.DiscreteDirection_1;
			}
			set
			{
				this.DiscreteDirection_1 = value;
			}
		}

		// Token: 0x17001547 RID: 5447
		// (get) Token: 0x06008B93 RID: 35731 RVA: 0x001D5530 File Offset: 0x001D3730
		// (set) Token: 0x06008B94 RID: 35732 RVA: 0x001D5538 File Offset: 0x001D3738
		public float PoseInertia
		{
			get
			{
				return this._poseInertia;
			}
			set
			{
				this._poseInertia = value;
				this._currentPoseInertia = value;
				this.InertiaAppliedTime = Time.time;
			}
		}

		// Token: 0x17001548 RID: 5448
		// (get) Token: 0x06008B95 RID: 35733 RVA: 0x001D5553 File Offset: 0x001D3753
		// (set) Token: 0x06008B96 RID: 35734 RVA: 0x001D555B File Offset: 0x001D375B
		public float WalkInertia { get; set; } = Singleton<BackendConfigSettingsClass>.Instance.Inertia.WalkInertia.Evaluate(0f);

		// Token: 0x17001549 RID: 5449
		// (get) Token: 0x06008B97 RID: 35735 RVA: 0x001D5564 File Offset: 0x001D3764
		// (set) Token: 0x06008B98 RID: 35736 RVA: 0x001D556C File Offset: 0x001D376C
		public float SprintBrakeInertia { get; set; } = Singleton<BackendConfigSettingsClass>.Instance.Inertia.SprintBrakeInertia.Evaluate(0f);

		// Token: 0x1700154A RID: 5450
		// (get) Token: 0x06008B99 RID: 35737 RVA: 0x001D5575 File Offset: 0x001D3775
		public float DeltaRotation
		{
			get
			{
				return this.HandsToBodyAngle_1;
			}
		}

		// Token: 0x06008B9A RID: 35738 RVA: 0x001D557D File Offset: 0x001D377D
		public void ToggleBlockInputPlayerRotation(bool block)
		{
			if (block)
			{
				this.RotationAction = null;
				return;
			}
			this.RotationAction = MovementContext.DefaultRotationFunction;
		}

		// Token: 0x06008B9B RID: 35739 RVA: 0x001D5595 File Offset: 0x001D3795
		public void ResetInventory()
		{
			this._player.SetInventoryOpened(this._player.IsInventoryOpened);
		}

		// Token: 0x06008B9C RID: 35740 RVA: 0x001D55AD File Offset: 0x001D37AD
		public void CancelInventoryAnimation()
		{
			if (this._player.HandsController != null)
			{
				this._player.HandsController.SetInventoryOpened(false);
			}
		}

		// Token: 0x06008B9D RID: 35741 RVA: 0x0049D8A8 File Offset: 0x0049BAA8
		public Vector3 GetProjectionOnRealForwardSurface(Vector3 point)
		{
			Vector3 vector = -this.PlayerRealForward;
			Vector3 rhs = this.TransformPosition - point;
			float d = Vector3.Dot(vector, rhs);
			return point + vector * d;
		}

		// Token: 0x06008B9E RID: 35742 RVA: 0x0049D8E4 File Offset: 0x0049BAE4
		public virtual void SetStationaryWeapon(Action<Player.AbstractHandsController, Player.AbstractHandsController> callback)
		{
			MovementContext.Class1397 @class = new MovementContext.Class1397();
			@class.movementContext_0 = this;
			@class.callback = callback;
			if (this._player.HandsController.Item == this.StationaryWeapon.Item)
			{
				@class.callback(this._player.HandsController, this._player.HandsController);
				return;
			}
			this.OnHandsControllerChanged += @class.method_0;
			this._player.SetStationaryWeapon((Weapon)this.StationaryWeapon.Item);
		}

		// Token: 0x06008B9F RID: 35743 RVA: 0x001D55D3 File Offset: 0x001D37D3
		public virtual void DropStationary(StationaryPacketStruct.EStationaryCommand command)
		{
			if (command == StationaryPacketStruct.EStationaryCommand.Occupy)
			{
				Debug.LogError("Attempt to drop Stationary weapon with command OCCUPY");
			}
			this._player.OperateStationaryWeapon(this.StationaryWeapon, command);
		}

		// Token: 0x14000206 RID: 518
		// (add) Token: 0x06008BA0 RID: 35744 RVA: 0x001D55F4 File Offset: 0x001D37F4
		// (remove) Token: 0x06008BA1 RID: 35745 RVA: 0x001D5602 File Offset: 0x001D3802
		public event Action<Player.AbstractHandsController, Player.AbstractHandsController> OnHandsControllerChanged
		{
			add
			{
				this._player.OnHandsControllerChanged += value;
			}
			remove
			{
				this._player.OnHandsControllerChanged -= value;
			}
		}

		// Token: 0x14000207 RID: 519
		// (add) Token: 0x06008BA2 RID: 35746 RVA: 0x001D5610 File Offset: 0x001D3810
		// (remove) Token: 0x06008BA3 RID: 35747 RVA: 0x001D561E File Offset: 0x001D381E
		public event Action HandsChangingEvent
		{
			add
			{
				this._player.HandsChangingEvent += value;
			}
			remove
			{
				this._player.HandsChangingEvent -= value;
			}
		}

		// Token: 0x06008BA4 RID: 35748 RVA: 0x0049D974 File Offset: 0x0049BB74
		public void UpdateStateValues(ref float stateSensitivity, ref float stateClamp)
		{
			float sprintSensitivity = this._player.Physical.SprintSensitivity;
			stateSensitivity *= sprintSensitivity;
			stateClamp *= sprintSensitivity;
		}

		// Token: 0x06008BA5 RID: 35749 RVA: 0x001D562C File Offset: 0x001D382C
		public void AssignAnimatorPose(AnimatorPose animatorPose)
		{
			if (this._player.ProceduralWeaponAnimation != null && this._player.FirstPersonPointOfView)
			{
				this._player.ProceduralWeaponAnimation.AssignAnimatorPose(animatorPose);
			}
		}

		// Token: 0x06008BA6 RID: 35750 RVA: 0x001D565F File Offset: 0x001D385F
		public void SetPOMCollider(PlayerOverlapManager.EExtrusionCollider collider)
		{
			this._player.POM.SetCollider(collider);
		}

		// Token: 0x06008BA7 RID: 35751 RVA: 0x001D5672 File Offset: 0x001D3872
		public void CreateSpeedLimiter(GClass2175.Config config)
		{
			this.SpeedLimiter = this.SpeedLimiterBuilder(config);
			this.SpeedLimiter.OnSpeedChanged += this.method_22;
			this.UpdateCharacterControllerSpeedLimit();
		}

		// Token: 0x06008BA8 RID: 35752 RVA: 0x001D569E File Offset: 0x001D389E
		public virtual GClass2175 SpeedLimiterBuilder(GClass2175.Config config)
		{
			return new GClass2175(config, 60);
		}

		// Token: 0x06008BA9 RID: 35753 RVA: 0x0049D9A0 File Offset: 0x0049BBA0
		public void UpdateCharacterControllerSpeedLimit()
		{
			if (this.CurrentState is GClass2137)
			{
				this.UpdateVaultingSpeedLimit();
				return;
			}
			GClass2175 speedLimiter = this.SpeedLimiter;
			if (speedLimiter != null)
			{
				speedLimiter.Update(this.CurrentState.Name, this.SkillManager.Strength.SummaryLevel, (this.CurrentState.Name == EPlayerState.Sprint) ? 1f : this._player.Physical.WalkSpeedLimit);
			}
			this.SetCharacterMovementSpeed(this.RelativeSpeed * this.MaxSpeed, false);
		}

		// Token: 0x06008BAA RID: 35754 RVA: 0x0049DA28 File Offset: 0x0049BC28
		public void method_22(float maxSpeed)
		{
			float speed = this.SpeedLimiter.Speed;
			if (!Mathf.Approximately(this._player.CharacterController.SpeedLimit, speed))
			{
				this._player.CharacterController.SpeedLimit = speed;
				Action onCharacterControllerSpeedLimitChanged = this.OnCharacterControllerSpeedLimitChanged;
				if (onCharacterControllerSpeedLimitChanged == null)
				{
					return;
				}
				onCharacterControllerSpeedLimitChanged();
			}
		}

		// Token: 0x06008BAB RID: 35755 RVA: 0x001D56A8 File Offset: 0x001D38A8
		public void method_23()
		{
			this.UpdateCharacterControllerSpeedLimit();
		}

		// Token: 0x06008BAC RID: 35756 RVA: 0x001D56B0 File Offset: 0x001D38B0
		public void ResetCanUsePropState()
		{
			this.CanUseProp.Value = false;
			this.CanUseProp.Value = this.CurrentState.CanInteract;
		}

		// Token: 0x06008BAD RID: 35757 RVA: 0x001D56D4 File Offset: 0x001D38D4
		public void SetUpDiscreteDirection(EMovementDirection direction)
		{
			this.DiscreteDirection = direction;
			this.PlayerAnimatorSetDiscreteDirection(direction);
		}

		// Token: 0x06008BAE RID: 35758 RVA: 0x001D56E4 File Offset: 0x001D38E4
		public void UpdateSprintInertia()
		{
			this.PlayerAnimator_1.SetSprintInertia(this.SprintBrakeInertia);
		}

		// Token: 0x06008BAF RID: 35759 RVA: 0x0049DA7C File Offset: 0x0049BC7C
		public void SubscribeToSprintResetAction()
		{
			Action unsubFromSprintExit = this.UnsubFromSprintExit;
			if (unsubFromSprintExit != null)
			{
				unsubFromSprintExit();
			}
			this.OnStateChanged += this.SprintExitDelegate;
			this.UnsubFromSprintExit = (Action)Delegate.Combine(this.UnsubFromSprintExit, new Action(this.method_33));
		}

		// Token: 0x06008BB0 RID: 35760 RVA: 0x001D56F7 File Offset: 0x001D38F7
		public void SprintExitDelegate(EPlayerState previousState, EPlayerState nextState)
		{
			if (nextState == EPlayerState.Sprint)
			{
				return;
			}
			Action unsubFromSprintExit = this.UnsubFromSprintExit;
			if (unsubFromSprintExit != null)
			{
				unsubFromSprintExit();
			}
			if (nextState != EPlayerState.Jump)
			{
				this.SprintSpeed = EFTHardSettings.Instance.StartingSprintSpeed;
			}
		}

		// Token: 0x1700154B RID: 5451
		// (get) Token: 0x06008BB1 RID: 35761 RVA: 0x001D5723 File Offset: 0x001D3923
		public WorldInteractiveObject InteractionDoor { get; }

		// Token: 0x1700154C RID: 5452
		// (get) Token: 0x06008BB2 RID: 35762 RVA: 0x001D572B File Offset: 0x001D392B
		public InteractionResult InteractionDoorResult { get; }

		// Token: 0x06008BB3 RID: 35763 RVA: 0x0049DAD0 File Offset: 0x0049BCD0
		public void method_24(bool enable)
		{
			if (this._player.UsedSimplifiedSkeleton)
			{
				return;
			}
			if (!enable)
			{
				PlayerAnimator playerAnimator = this.PlayerAnimator;
				if (playerAnimator != null)
				{
					playerAnimator.SetLeftStanceForceInOneFrame(false);
				}
			}
			PlayerAnimator playerAnimator2 = this.PlayerAnimator;
			if (playerAnimator2 != null)
			{
				playerAnimator2.SetLeftStance(enable);
			}
			this._player.ProceduralWeaponAnimation.LeftStance = enable;
		}

		// Token: 0x06008BB4 RID: 35764 RVA: 0x001D5733 File Offset: 0x001D3933
		public void method_25()
		{
			PlayerAnimator playerAnimator = this.PlayerAnimator;
			if (playerAnimator != null)
			{
				playerAnimator.SetLeftStanceForceInOneFrame(true);
			}
			PlayerAnimator playerAnimator2 = this.PlayerAnimator;
			if (playerAnimator2 != null)
			{
				playerAnimator2.SetLeftStance(true);
			}
			this._player.ProceduralWeaponAnimation.LeftStance = true;
		}

		// Token: 0x1700154D RID: 5453
		// (get) Token: 0x06008BB5 RID: 35765 RVA: 0x001D576A File Offset: 0x001D396A
		public Vector3 MovementDirection
		{
			get
			{
				return this.MovementDirection_1;
			}
		}

		// Token: 0x1700154E RID: 5454
		// (get) Token: 0x06008BB6 RID: 35766 RVA: 0x001D5777 File Offset: 0x001D3977
		public Transform VaultingGridRoot
		{
			get
			{
				return this._player.PlayerBones.VaultingGridRoot;
			}
		}

		// Token: 0x1700154F RID: 5455
		// (get) Token: 0x06008BB7 RID: 35767 RVA: 0x001D5789 File Offset: 0x001D3989
		public bool IsInMountedState
		{
			get
			{
				return this.PlayerMountingPointData.MountPointData != null;
			}
		}

		// Token: 0x17001550 RID: 5456
		// (get) Token: 0x06008BB8 RID: 35768 RVA: 0x001D5799 File Offset: 0x001D3999
		public PlayerMountingPointData PlayerMountingPointData { get; } = new PlayerMountingPointData();

		// Token: 0x06008BB9 RID: 35769 RVA: 0x001D57A1 File Offset: 0x001D39A1
		public void SetStationaryStrategy()
		{
			this._player.ProceduralWeaponAnimation.SetStrategy(new GClass911());
		}

		// Token: 0x06008BBA RID: 35770 RVA: 0x001D57B8 File Offset: 0x001D39B8
		public void method_26()
		{
			this._player.ProceduralWeaponAnimation.SetStrategy(this.MountingStrategy);
		}

		// Token: 0x06008BBB RID: 35771 RVA: 0x001D57D0 File Offset: 0x001D39D0
		public virtual void SetTurnDeltaAngle(float deltaAngle)
		{
			this.PlayerAnimator.SetTurnDeltaAngle(deltaAngle);
		}

		// Token: 0x06008BBE RID: 35774 RVA: 0x0049DDCC File Offset: 0x0049BFCC
		[CompilerGenerated]
		public void method_27()
		{
			this._player.Skills.PushUp.Complete(new SkillManager.GStruct279
			{
				Overweight = this.Overweight
			}, 1f);
		}

		// Token: 0x06008BBF RID: 35775 RVA: 0x001D57DE File Offset: 0x001D39DE
		[CompilerGenerated]
		public void method_28(EPhysicalCondition flag, ref MovementContext.Struct333 struct333_0)
		{
			this.SetPhysicalCondition(flag, (struct333_0.conditions & flag) == flag);
		}

		// Token: 0x06008BC0 RID: 35776 RVA: 0x001D57F3 File Offset: 0x001D39F3
		[CompilerGenerated]
		public float method_29()
		{
			return this.ActualLinearVelocity;
		}

		// Token: 0x06008BC1 RID: 35777 RVA: 0x001D57FB File Offset: 0x001D39FB
		[CompilerGenerated]
		public Vector2 method_30()
		{
			return this.MovementDirection;
		}

		// Token: 0x06008BC2 RID: 35778 RVA: 0x001D5803 File Offset: 0x001D3A03
		[CompilerGenerated]
		public float method_31()
		{
			return this.HandsToBodyAngle_1;
		}

		// Token: 0x06008BC3 RID: 35779 RVA: 0x0049DE0C File Offset: 0x0049C00C
		[CompilerGenerated]
		public void method_32()
		{
			this._player.Skills.PushUp.Complete(new SkillManager.GStruct279
			{
				Overweight = this.Overweight
			}, 1f);
		}

		// Token: 0x06008BC4 RID: 35780 RVA: 0x001D580B File Offset: 0x001D3A0B
		[CompilerGenerated]
		public void method_33()
		{
			this.OnStateChanged -= this.SprintExitDelegate;
			this.UnsubFromSprintExit = null;
		}

		// Token: 0x040072DE RID: 29406
		[NonSerialized]
		public float SlopeTreshold = 0.65f;

		// Token: 0x040072DF RID: 29407
		protected Player _player;

		// Token: 0x040072E0 RID: 29408
		[NonSerialized]
		public bool IsBot;

		// Token: 0x040072E1 RID: 29409
		[NonSerialized]
		public Func<ICharacterController> CharacterControllerGetter;

		// Token: 0x040072E2 RID: 29410
		[NonSerialized]
		public BifacialTransform PlayerTransform_1;

		// Token: 0x040072E3 RID: 29411
		[NonSerialized]
		public PlayerAnimator PlayerAnimator_1;

		// Token: 0x040072E4 RID: 29412
		public GStruct254 InteractionInfo;

		// Token: 0x040072E6 RID: 29414
		public BaseMovementState OverridenState;

		// Token: 0x040072E7 RID: 29415
		public BaseMovementState PickUpState;

		// Token: 0x040072E8 RID: 29416
		public BaseMovementState PlantState;

		// Token: 0x040072E9 RID: 29417
		public BaseMovementState IdleWeaponMountingState;

		// Token: 0x040072EA RID: 29418
		public int BlindFire;

		// Token: 0x040072EB RID: 29419
		public bool IgnoreDeltaMovement;

		// Token: 0x040072EC RID: 29420
		public float FreefallTime;

		// Token: 0x040072ED RID: 29421
		[NonSerialized]
		public EMovementDirection DiscreteDirection_1;

		// Token: 0x040072EE RID: 29422
		[NonSerialized]
		public float SmoothedPoseLevel_1;

		// Token: 0x040072EF RID: 29423
		[NonSerialized]
		public float PoseLevel_1 = 1f;

		// Token: 0x040072F0 RID: 29424
		public bool CanSlope = true;

		// Token: 0x040072F1 RID: 29425
		[NonSerialized]
		public float HandsToBodyAngle_1;

		// Token: 0x040072F2 RID: 29426
		[NonSerialized]
		public float SmoothedCharacterMovementSpeed_1;

		// Token: 0x040072F3 RID: 29427
		[NonSerialized]
		public float SprintSpeed_1 = 1f;

		// Token: 0x040072F4 RID: 29428
		[NonSerialized]
		public float Tilt_1;

		// Token: 0x040072F5 RID: 29429
		[NonSerialized]
		public float SmoothedTilt_1;

		// Token: 0x040072F6 RID: 29430
		[NonSerialized]
		public int Step_1;

		// Token: 0x040072F7 RID: 29431
		[NonSerialized]
		public Vector2 MovementDirection_1;

		// Token: 0x040072F8 RID: 29432
		[NonSerialized]
		public Vector2 Rotation_1;

		// Token: 0x040072F9 RID: 29433
		[NonSerialized]
		public Vector2 PreviousRotation_1;

		// Token: 0x040072FA RID: 29434
		[NonSerialized]
		public IObstacleCollisionFacade ObstacleCollisionFacade_1;

		// Token: 0x040072FC RID: 29436
		[NonSerialized]
		public RaycastHitData GroundHit_1;

		// Token: 0x040072FD RID: 29437
		public float CheckGroundedRayDistance = 0.07f;

		// Token: 0x040072FE RID: 29438
		public float CheckGroundedCastedSphereContraction = 0.1f;

		// Token: 0x040072FF RID: 29439
		[NonSerialized]
		public List<Collider> IgnoredColliders = new List<Collider>();

		// Token: 0x04007300 RID: 29440
		[NonSerialized]
		public Collider[] CoroutineColliders = new Collider[0];

		// Token: 0x04007301 RID: 29441
		[NonSerialized]
		public float LastSpeedCovertCheck = -1f;

		// Token: 0x04007302 RID: 29442
		[NonSerialized]
		public float NextStepNoise;

		// Token: 0x04007303 RID: 29443
		[NonSerialized]
		public float NextJumpNoise;

		// Token: 0x04007304 RID: 29444
		[CanBeNull]
		[NonSerialized]
		public GClass2175 SpeedLimiter;

		// Token: 0x04007305 RID: 29445
		[NonSerialized]
		public LayerMask GroundMask_1;

		// Token: 0x04007306 RID: 29446
		[NonSerialized]
		public LayerMask GroundMaskPlusWater;

		// Token: 0x04007307 RID: 29447
		[NonSerialized]
		public LayerMask GroundMaskPlusPlayer;

		// Token: 0x04007308 RID: 29448
		[NonSerialized]
		public int GrounderMask;

		// Token: 0x04007309 RID: 29449
		[NonSerialized]
		public Vector2 YawLimit_1;

		// Token: 0x0400730A RID: 29450
		[NonSerialized]
		public Vector2 PitchLimit_1;

		// Token: 0x0400730B RID: 29451
		[NonSerialized]
		public Vector2 PitchTargetLimit;

		// Token: 0x0400730C RID: 29452
		[NonSerialized]
		public Vector3 PrevSecPos;

		// Token: 0x0400730D RID: 29453
		[NonSerialized]
		public float StraightenTimer_1;

		// Token: 0x0400730E RID: 29454
		public const float TIME_TO_STRAIGHTEN_UP = 2f;

		// Token: 0x0400730F RID: 29455
		[NonSerialized]
		public const float CC_PRONE_STEP_OFFSET = 0.15f;

		// Token: 0x04007310 RID: 29456
		[NonSerialized]
		public const float CC_NORMAL_STEP_OFFSET = 0.25f;

		// Token: 0x04007311 RID: 29457
		[NonSerialized]
		public const float CC_PRONE_SLOPLE_LIMIT = 45f;

		// Token: 0x04007312 RID: 29458
		[NonSerialized]
		public const float CC_NORMAL_SLOPLE_LIMIT = 60f;

		// Token: 0x04007313 RID: 29459
		public const float COVERT_MOVEMENT_THRESHOLD = 0.4f;

		// Token: 0x04007314 RID: 29460
		public const float COVERT_MOVEMENT_BLEND_RANGE = 0.2f;

		// Token: 0x04007315 RID: 29461
		public float CovertEfficiency;

		// Token: 0x04007316 RID: 29462
		public bool SoftSurface;

		// Token: 0x04007317 RID: 29463
		[NonSerialized]
		public bool PatrolStatus;

		// Token: 0x04007318 RID: 29464
		[NonSerialized]
		public float RelativeSpeed = 1f;

		// Token: 0x0400731A RID: 29466
		[NonSerialized]
		public Action UnsubFromSprintExit;

		// Token: 0x0400731C RID: 29468
		[NonSerialized]
		public EPhysicalCondition PhysicalCondition_1;

		// Token: 0x0400731D RID: 29469
		[NonSerialized]
		public Collider[] OverlapColliders = new Collider[1];

		// Token: 0x04007320 RID: 29472
		public bool NextBreachResult;

		// Token: 0x04007321 RID: 29473
		[NonSerialized]
		public bool SpeedLimitIsDirty;

		// Token: 0x04007324 RID: 29476
		public float LevelOnApproachStart = -1f;

		// Token: 0x04007326 RID: 29478
		[NonSerialized]
		public Action UnsubscribeOnStrengthSkillLevelChanged;

		// Token: 0x04007327 RID: 29479
		[NonSerialized]
		public LeftStanceController LeftStanceController_1;

		// Token: 0x04007328 RID: 29480
		[TupleElementNames(new string[]
		{
			"cause",
			"time"
		})]
		[NonSerialized]
		public ValueTuple<Player.ESpeedLimit, float> NextSpeedLimitToExpire;

		// Token: 0x04007329 RID: 29481
		[NonSerialized]
		public bool IsInPronePose_1;

		// Token: 0x0400732A RID: 29482
		[NonSerialized]
		public bool IsAutoVaultingEnabled;

		// Token: 0x0400732F RID: 29487
		public BindableStateClass<bool> CanUseProp = new BindableStateClass<bool>(true, null);

		// Token: 0x04007331 RID: 29489
		[NonSerialized]
		public int CurrentClientAnimatorStateIndex;

		// Token: 0x04007332 RID: 29490
		public WorldInteractiveObject.GStruct436 InteractionParameters;

		// Token: 0x04007334 RID: 29492
		[NonSerialized]
		public float TimeSinceLastJump;

		// Token: 0x04007335 RID: 29493
		[NonSerialized]
		public bool InMountedState;

		// Token: 0x04007336 RID: 29494
		[NonSerialized]
		public float InertiaAppliedTime;

		// Token: 0x04007337 RID: 29495
		[NonSerialized]
		public float LevelOnJumpEnd;

		// Token: 0x04007338 RID: 29496
		[NonSerialized]
		public float SpeedOnJumpEnd;

		// Token: 0x04007339 RID: 29497
		[NonSerialized]
		public RaycastHit PredictionHit;

		// Token: 0x0400733A RID: 29498
		[NonSerialized]
		public float TiltInertia = EFTHardSettings.Instance.InertiaTiltCurve.Evaluate(0f);

		// Token: 0x0400733B RID: 29499
		[NonSerialized]
		public float MaxTiltStep = 25f;

		// Token: 0x0400733C RID: 29500
		[NonSerialized]
		public float TiltStepMultiplier;

		// Token: 0x0400733D RID: 29501
		[NonSerialized]
		public float PrevTilt;

		// Token: 0x0400733E RID: 29502
		[NonSerialized]
		public bool IsImpostorCastTried;

		// Token: 0x0400733F RID: 29503
		[NonSerialized]
		public GClass782 ImpostorCC;

		// Token: 0x04007340 RID: 29504
		[NonSerialized]
		public Dictionary<Player.ESpeedLimit, float> SpeedLimits = new Dictionary<Player.ESpeedLimit, float>(GClass866<Player.ESpeedLimit>.Count, GClass866<Player.ESpeedLimit>.EqualityComparer)
		{
			{
				Player.ESpeedLimit.SurfaceNormal,
				1f
			}
		};

		// Token: 0x04007341 RID: 29505
		[NonSerialized]
		public Dictionary<Player.ESpeedLimit, float> SpeedLimitTimings = new Dictionary<Player.ESpeedLimit, float>(GClass866<Player.ESpeedLimit>.Count, GClass866<Player.ESpeedLimit>.EqualityComparer);

		// Token: 0x04007342 RID: 29506
		[NonSerialized]
		public List<ObstacleCollider> EnteredObstacles = new List<ObstacleCollider>();

		// Token: 0x04007344 RID: 29508
		public float MountedSmoothedTilt;

		// Token: 0x04007345 RID: 29509
		public float MountedSmoothedTiltForCamera;

		// Token: 0x04007346 RID: 29510
		[NonSerialized]
		public MovingPlatform Platform_1;

		// Token: 0x04007348 RID: 29512
		public Quaternion PlatformRotation;

		// Token: 0x04007349 RID: 29513
		[NonSerialized]
		public bool IsOnPlatform;

		// Token: 0x0400734A RID: 29514
		[NonSerialized]
		public float GetOffFromPlatformTime;

		// Token: 0x0400734B RID: 29515
		[NonSerialized]
		public const float GET_OFF_FROM_PLATFORM_COOLDOWN = 2f;

		// Token: 0x0400734C RID: 29516
		public Vector3 LastBlendMotionDelta;

		// Token: 0x0400734D RID: 29517
		public Vector3 InputMotion;

		// Token: 0x0400734E RID: 29518
		public Vector3 InputMotionBeforeLimit;

		// Token: 0x0400734F RID: 29519
		[NonSerialized]
		public int MotionFrame;

		// Token: 0x04007351 RID: 29521
		[NonSerialized]
		public bool ScheduleDirectApplyMotion;

		// Token: 0x04007352 RID: 29522
		[NonSerialized]
		public Vector3 ScheduledMotion;

		// Token: 0x04007353 RID: 29523
		[NonSerialized]
		public float ScheduledDeltaTime;

		// Token: 0x04007354 RID: 29524
		[NonSerialized]
		public bool ImpostorCCLateUpdRequested;

		// Token: 0x04007355 RID: 29525
		public Vector3 PreviousPosition;

		// Token: 0x04007356 RID: 29526
		public const float HEIGHT_FOR_PRONE = 0.3f;

		// Token: 0x04007357 RID: 29527
		public const float HEIGHT_FROM_CROUCH = 1.2f;

		// Token: 0x04007358 RID: 29528
		public const float HEIGHT_TO_STAND = 1.6f;

		// Token: 0x04007359 RID: 29529
		public static readonly Vector2 CCCenterPoseLevel = new Vector2(0.6f, 0.8f);

		// Token: 0x0400735A RID: 29530
		public const float CC_CENTER_POSE_LEVEL_FOR_PRONE = 0.35f;

		// Token: 0x0400735B RID: 29531
		[NonSerialized]
		public float AccumulatedDeltaPose;

		// Token: 0x0400735F RID: 29535
		[NonSerialized]
		public Vector2 CachedRotation_1;

		// Token: 0x04007360 RID: 29536
		[NonSerialized]
		public Vector2 MyRotation;

		// Token: 0x04007361 RID: 29537
		[NonSerialized]
		public Quaternion MyTransformRotation = Quaternion.identity;

		// Token: 0x04007362 RID: 29538
		[NonSerialized]
		public GClass828 AverageRotationX = new GClass828(Singleton<BackendConfigSettingsClass>.Instance.Inertia.AverageRotationFrameSpan);

		// Token: 0x04007363 RID: 29539
		[NonSerialized]
		public Vector3 LookDirection_1 = Vector3.forward;

		// Token: 0x04007364 RID: 29540
		[NonSerialized]
		public Vector3 PlayerRealForward_1;

		// Token: 0x04007365 RID: 29541
		[NonSerialized]
		public bool PreviousGroundResult;

		// Token: 0x04007366 RID: 29542
		[NonSerialized]
		public bool IsGrounded_1;

		// Token: 0x04007369 RID: 29545
		[NonSerialized]
		public RollingMedian NormalDotHistory = new RollingMedian(5);

		// Token: 0x0400736A RID: 29546
		[NonSerialized]
		public List<ControllerColliderHit> CCHits = new List<ControllerColliderHit>();

		// Token: 0x0400736B RID: 29547
		[NonSerialized]
		public List<ControllerColliderHit> CCAllHits = new List<ControllerColliderHit>();

		// Token: 0x0400736C RID: 29548
		[NonSerialized]
		public float TimeSinceLastCCCollision;

		// Token: 0x0400736E RID: 29550
		public RollingMedian VerticalSpeed = new RollingMedian(3);

		// Token: 0x04007372 RID: 29554
		[NonSerialized]
		public float StartFallingHeight;

		// Token: 0x04007373 RID: 29555
		[NonSerialized]
		public float StartFlyHeight;

		// Token: 0x04007374 RID: 29556
		public Action<float, float> OnGrounded;

		// Token: 0x04007378 RID: 29560
		[NonSerialized]
		public float SurfacePitch_1;

		// Token: 0x04007379 RID: 29561
		[NonSerialized]
		public Vector3 SurfaceDirection = Vector3.zero;

		// Token: 0x0400737A RID: 29562
		[NonSerialized]
		public Vector3 SurfaceNormalInterpolated = Vector3.up;

		// Token: 0x0400737B RID: 29563
		[NonSerialized]
		public Collider[] CollidersAllocated = new Collider[2];

		// Token: 0x0400737C RID: 29564
		[NonSerialized]
		public Dictionary<EPlayerState, BaseMovementState> States_1 = GClass866<EPlayerState>.GetDictWith<BaseMovementState>();

		// Token: 0x0400737D RID: 29565
		[NonSerialized]
		public List<int> StateHashes;

		// Token: 0x0400737E RID: 29566
		[NonSerialized]
		public Dictionary<int, int> StatesHashToIndex;

		// Token: 0x0400737F RID: 29567
		[NonSerialized]
		public Dictionary<int, EPlayerState> StatesHashToName;

		// Token: 0x04007380 RID: 29568
		[NonSerialized]
		public static Dictionary<int, EPlayerState> StatesIndexToName = new Dictionary<int, EPlayerState>();

		// Token: 0x04007381 RID: 29569
		[NonSerialized]
		public int LastNormalHashSuperCrutch;

		// Token: 0x04007382 RID: 29570
		[NonSerialized]
		public float LastPlayerHeight;

		// Token: 0x04007383 RID: 29571
		[NonSerialized]
		public bool HasLastHeight;

		// Token: 0x04007384 RID: 29572
		[NonSerialized]
		public IPlayerStateContainerBehaviour[] MovementStates;

		// Token: 0x04007385 RID: 29573
		[NonSerialized]
		public bool IsInPatrol;

		// Token: 0x04007386 RID: 29574
		[NonSerialized]
		public bool BlockFirearms_1;

		// Token: 0x04007389 RID: 29577
		public float _poseInertia;

		// Token: 0x0400738A RID: 29578
		public float _currentPoseInertia;

		// Token: 0x0400738B RID: 29579
		[NonSerialized]
		public StationaryWeapon StationaryWeapon_1;

		// Token: 0x0400738C RID: 29580
		public Action<Player> RotationAction = MovementContext.DefaultRotationFunction;

		// Token: 0x0400738D RID: 29581
		public static Vector3 CachedVaultingRotation;

		// Token: 0x0400738E RID: 29582
		public static Quaternion LastVaultingRotation;

		// Token: 0x0400738F RID: 29583
		public static Action<Player> DefaultRotationFunction = new Action<Player>(MovementContext.Class1396.class1396_0.method_3);

		// Token: 0x04007390 RID: 29584
		public static Action<Player> VaultingRotationFunction = new Action<Player>(MovementContext.Class1396.class1396_0.method_4);

		// Token: 0x04007391 RID: 29585
		public static Action<Player> UtesRotationFunction = new Action<Player>(MovementContext.Class1396.class1396_0.method_5);

		// Token: 0x04007392 RID: 29586
		public static Action<Player> AGSRotationFunction = new Action<Player>(MovementContext.Class1396.class1396_0.method_6);

		// Token: 0x04007393 RID: 29587
		public static Action<Player> MountingRotationFunction = new Action<Player>(MovementContext.Class1396.class1396_0.method_7);

		// Token: 0x04007396 RID: 29590
		public Quaternion VaultingCachedLookRotation;

		// Token: 0x04007398 RID: 29592
		[NonSerialized]
		public GInterface38 MountingStrategy = new GClass912();

		// Token: 0x02002A1C RID: 10780
		// (Invoke) Token: 0x0601289C RID: 75932
		public delegate void GDelegate72(EPlayerState previousState, EPlayerState nextState);

		// Token: 0x02002A1D RID: 10781
		// (Invoke) Token: 0x060128A0 RID: 75936
		public delegate void GDelegate73(int oldStateHashIndex, int newStateHashIndex);

		// Token: 0x02002A1E RID: 10782
		[CompilerGenerated]
		[Serializable]
		public class Class1396
		{
			// Token: 0x060128A5 RID: 75941 RVA: 0x00241B28 File Offset: 0x0023FD28
			public int method_0(IPlayerStateContainerBehaviour x)
			{
				return x.FullNameHash;
			}

			// Token: 0x060128A6 RID: 75942 RVA: 0x00241B30 File Offset: 0x0023FD30
			public int method_1(IPlayerStateContainerBehaviour x)
			{
				return x.FullNameHash;
			}

			// Token: 0x060128A7 RID: 75943 RVA: 0x00241B38 File Offset: 0x0023FD38
			public EPlayerState method_2(IPlayerStateContainerBehaviour x)
			{
				return x.PlayerStateName;
			}

			// Token: 0x060128A8 RID: 75944 RVA: 0x0068A150 File Offset: 0x00688350
			public void method_3(Player player)
			{
				if (player.UsedSimplifiedSkeleton)
				{
					return;
				}
				Quaternion handsRotation = player.HandsRotation;
				player.HandsController.ControllerGameObject.transform.SetPositionAndRotation(player.PlayerBones.Ribcage.Original.position, handsRotation);
				player.CameraContainer.transform.rotation = handsRotation;
			}

			// Token: 0x060128A9 RID: 75945 RVA: 0x0068A1AC File Offset: 0x006883AC
			public void method_4(Player player)
			{
				if (MovementContext.CachedVaultingRotation == Vector3.zero)
				{
					MovementContext.CachedVaultingRotation = player.HandsRotation.eulerAngles;
				}
				float num = 40f;
				float x;
				if (MovementContext.CachedVaultingRotation.x < 180f)
				{
					x = Mathf.Min(90f - num, MovementContext.CachedVaultingRotation.x);
				}
				else
				{
					x = MovementContext.CachedVaultingRotation.x;
				}
				MovementContext.LastVaultingRotation = Quaternion.Euler(Vector3.Lerp(MovementContext.CachedVaultingRotation, new Vector3(x, MovementContext.CachedVaultingRotation.y, MovementContext.CachedVaultingRotation.z), player.MovementContext.PlayerAnimator.Animator.GetFloat(PlayerAnimator.MOUSE_LOOK_CURVE)));
				player.HandsController.ControllerGameObject.transform.SetPositionAndRotation(player.PlayerBones.Ribcage.Original.position, MovementContext.LastVaultingRotation);
				player.CameraContainer.transform.rotation = MovementContext.LastVaultingRotation;
			}

			// Token: 0x060128AA RID: 75946 RVA: 0x0068A2A4 File Offset: 0x006884A4
			public void method_5(Player player)
			{
				StationaryWeapon stationaryWeapon = player.MovementContext.StationaryWeapon;
				Quaternion handsRotation = player.HandsRotation;
				player.HandsController.ControllerGameObject.transform.rotation = handsRotation;
				Vector3 b = stationaryWeapon.Hinge.position - player.HandsController.HandsHierarchy.GetTransform(ECharacterWeaponBones.Weapon_root).TransformPoint(stationaryWeapon.Hinge.localPosition);
				player.HandsController.ControllerGameObject.transform.position += b;
				player.CameraContainer.transform.rotation = handsRotation;
				player.MovementContext.StationaryWeapon.OnRotation();
			}

			// Token: 0x060128AB RID: 75947 RVA: 0x0068A350 File Offset: 0x00688550
			public void method_6(Player player)
			{
				Quaternion quaternion = Quaternion.Euler(0f, player.MovementContext.Yaw, 0f);
				Quaternion rotation = Quaternion.Euler(player.MovementContext.Pitch - 90f, player.MovementContext.Yaw, 0f);
				StationaryWeapon stationaryWeapon = player.MovementContext.StationaryWeapon;
				Quaternion rotation2 = quaternion;
				player.HandsController.ControllerGameObject.transform.rotation = rotation2;
				Vector3 b = stationaryWeapon.Hinge.position - player.HandsController.HandsHierarchy.GetTransform(ECharacterWeaponBones.Weapon_root).TransformPoint(stationaryWeapon.Hinge.localPosition);
				player.HandsController.HandsHierarchy.GetCachedTransform(3).rotation = rotation;
				player.HandsController.ControllerGameObject.transform.position += b;
				player.CameraContainer.transform.rotation = quaternion;
				player.MovementContext.StationaryWeapon.OnRotation();
				if (player.FirstPersonPointOfView)
				{
					player.ProceduralWeaponAnimation.AdjustOpticsPAG17();
				}
			}

			// Token: 0x060128AC RID: 75948 RVA: 0x0068A464 File Offset: 0x00688664
			public void method_7(Player player)
			{
				Quaternion handsRotation = player.HandsRotation;
				player.CameraContainer.transform.rotation = handsRotation;
				Vector3 a = player.MovementContext.PlayerMountingPointData.MountPointData.MountPoint + Vector3.up * player.MovementContext.PlayerMountingPointData.CurrentMountingPointVerticalOffset;
				Vector3 position = (player.MovementContext.PlayerMountingPointData.MountPointData.MountSideDirection != EMountSideDirection.Forward || !player.ProceduralWeaponAnimation.IsBipodUsed) ? player.ProceduralWeaponAnimation.HandsContainer.MountingRotationCenter : player.ProceduralWeaponAnimation.HandsContainer.MountingRotationCenterBipods;
				Vector3 b = a - player.HandsController.HandsHierarchy.GetTransform(ECharacterWeaponBones.Weapon_root).TransformPoint(position);
				player.MovementContext.PlayerMountingPointData.WeaponMountingPos = player.HandsController.ControllerGameObject.transform.position + b;
				Vector3 position2 = Vector3.Lerp(player.PlayerBones.Ribcage.Original.position, player.MovementContext.PlayerMountingPointData.WeaponMountingPos, player.MovementContext.PlayerMountingPointData.TransitionProgress);
				player.HandsController.ControllerGameObject.transform.SetPositionAndRotation(position2, handsRotation);
			}

			// Token: 0x0400EFA7 RID: 61351
			public static readonly MovementContext.Class1396 class1396_0 = new MovementContext.Class1396();

			// Token: 0x0400EFA8 RID: 61352
			public static Func<IPlayerStateContainerBehaviour, int> func_0;

			// Token: 0x0400EFA9 RID: 61353
			public static Func<IPlayerStateContainerBehaviour, int> func_1;

			// Token: 0x0400EFAA RID: 61354
			public static Func<IPlayerStateContainerBehaviour, EPlayerState> func_2;
		}

		// Token: 0x02002A1F RID: 10783
		[CompilerGenerated]
		[StructLayout(LayoutKind.Auto)]
		public struct Struct333
		{
			// Token: 0x0400EFAB RID: 61355
			public MovementContext movementContext_0;

			// Token: 0x0400EFAC RID: 61356
			public EPhysicalCondition conditions;
		}

		// Token: 0x02002A20 RID: 10784
		[CompilerGenerated]
		public class Class1397
		{
			// Token: 0x060128AE RID: 75950 RVA: 0x0068A5A0 File Offset: 0x006887A0
			public void method_0(Player.AbstractHandsController controller, Player.AbstractHandsController handsController)
			{
				if (this.movementContext_0.StationaryWeapon == null)
				{
					this.movementContext_0.OnHandsControllerChanged -= this.method_0;
					return;
				}
				if (handsController != null && handsController.Item == this.movementContext_0.StationaryWeapon.Item)
				{
					this.movementContext_0.OnHandsControllerChanged -= this.method_0;
					if (this.movementContext_0._player.AIData != null)
					{
						this.movementContext_0._player.AIData.SetStationaryWeapon((Weapon)this.movementContext_0.StationaryWeapon.Item);
					}
					this.callback(null, handsController);
				}
			}

			// Token: 0x0400EFAD RID: 61357
			public MovementContext movementContext_0;

			// Token: 0x0400EFAE RID: 61358
			public Action<Player.AbstractHandsController, Player.AbstractHandsController> callback;
		}
	}
}
