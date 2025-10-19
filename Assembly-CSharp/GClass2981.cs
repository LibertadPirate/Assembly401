using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading;
using EFT;
using EFT.Interactive;
using EFT.InventoryLogic;
using EFT.ItemInHandSubsystem;
using EFT.NextObservedPlayer;
using EFT.WeaponMounting;
using UnityEngine;

// Token: 0x020017B2 RID: 6066
public class GClass2981 : GInterface319
{
	// Token: 0x17001E6E RID: 7790
	// (get) Token: 0x0600BFA1 RID: 49057 RVA: 0x001F70AC File Offset: 0x001F52AC
	public ICharacterController CharacterController
	{
		get
		{
			return this.IcharacterController_0;
		}
	}

	// Token: 0x17001E6F RID: 7791
	// (get) Token: 0x0600BFA2 RID: 49058 RVA: 0x001F70B4 File Offset: 0x001F52B4
	public ILeftHandController LeftHandController
	{
		get
		{
			return this.IleftHandController_0;
		}
	}

	// Token: 0x17001E70 RID: 7792
	// (get) Token: 0x0600BFA3 RID: 49059 RVA: 0x001F70BC File Offset: 0x001F52BC
	// (set) Token: 0x0600BFA4 RID: 49060 RVA: 0x001F70C4 File Offset: 0x001F52C4
	public PlayerAnimator PlayerAnimator { get; set; }

	// Token: 0x17001E71 RID: 7793
	// (get) Token: 0x0600BFA5 RID: 49061 RVA: 0x001F70CD File Offset: 0x001F52CD
	public FirearmsAnimator FirearmsAnimator
	{
		get
		{
			return this.ObservedPlayerView_0.FirearmsAnimator;
		}
	}

	// Token: 0x0600BFA6 RID: 49062 RVA: 0x001F70DA File Offset: 0x001F52DA
	public void CreateKeyInHand(Item key)
	{
		this.PlayerAnimationBones.SpawnInHands(key, "Base HumanLDigit21");
	}

	// Token: 0x0600BFA7 RID: 49063 RVA: 0x001F70ED File Offset: 0x001F52ED
	public void DestroyKeyInHand()
	{
		this.PlayerAnimationBones.UnspawnInHands();
	}

	// Token: 0x0600BFA8 RID: 49064 RVA: 0x001F70FA File Offset: 0x001F52FA
	public void SetIKInteract(GripPose grip)
	{
		this.PlayerAnimationBones.SetIKInteract(grip);
	}

	// Token: 0x0600BFA9 RID: 49065 RVA: 0x0053A4CC File Offset: 0x005386CC
	public float UpdateIKInteract()
	{
		float animatorParameter = this.FirearmsAnimator.GetAnimatorParameter(WeaponAnimationSpeedControllerClass.FLOAT_LEFTHANDPROGRESS);
		this.PlayerAnimationBones.UpdateIKInteract(animatorParameter);
		return animatorParameter;
	}

	// Token: 0x0600BFAA RID: 49066 RVA: 0x001F7108 File Offset: 0x001F5308
	public void ClearIKInteract()
	{
		this.PlayerAnimationBones.ClearIKInteract();
	}

	// Token: 0x17001E72 RID: 7794
	// (get) Token: 0x0600BFAB RID: 49067 RVA: 0x001F7115 File Offset: 0x001F5315
	// (set) Token: 0x0600BFAC RID: 49068 RVA: 0x001F711D File Offset: 0x001F531D
	public GClass2954 PlayerAnimationBones { get; set; }

	// Token: 0x17001E73 RID: 7795
	// (get) Token: 0x0600BFAD RID: 49069 RVA: 0x001F7126 File Offset: 0x001F5326
	public Vector3 LookDirection
	{
		get
		{
			return this.Vector3_1;
		}
	}

	// Token: 0x17001E74 RID: 7796
	// (get) Token: 0x0600BFAE RID: 49070 RVA: 0x001F712E File Offset: 0x001F532E
	public Vector3 HeadRotation
	{
		get
		{
			return this.Vector3_2;
		}
	}

	// Token: 0x17001E75 RID: 7797
	// (get) Token: 0x0600BFAF RID: 49071 RVA: 0x001F7136 File Offset: 0x001F5336
	public Vector3 ActualMotion
	{
		get
		{
			return this.Vector3_3;
		}
	}

	// Token: 0x17001E76 RID: 7798
	// (get) Token: 0x0600BFB0 RID: 49072 RVA: 0x001F713E File Offset: 0x001F533E
	public float ActualLinearSpeed
	{
		get
		{
			return this.Float_4;
		}
	}

	// Token: 0x17001E77 RID: 7799
	// (get) Token: 0x0600BFB1 RID: 49073 RVA: 0x001F7146 File Offset: 0x001F5346
	public EPlayerPose CurrentPose
	{
		get
		{
			return this.EplayerPose_0;
		}
	}

	// Token: 0x17001E78 RID: 7800
	// (get) Token: 0x0600BFB2 RID: 49074 RVA: 0x001F714E File Offset: 0x001F534E
	public float CharacterMovementSpeed
	{
		get
		{
			return this.Float_5;
		}
	}

	// Token: 0x17001E79 RID: 7801
	// (get) Token: 0x0600BFB3 RID: 49075 RVA: 0x001F7156 File Offset: 0x001F5356
	public float PoseLevel
	{
		get
		{
			return this.Float_6;
		}
	}

	// Token: 0x17001E7A RID: 7802
	// (get) Token: 0x0600BFB4 RID: 49076 RVA: 0x001F715E File Offset: 0x001F535E
	public float AverageRotationSpeed
	{
		get
		{
			return this.RollingMedian_0.Avarage;
		}
	}

	// Token: 0x17001E7B RID: 7803
	// (get) Token: 0x0600BFB5 RID: 49077 RVA: 0x001F716B File Offset: 0x001F536B
	public EPlayerState CurrentStateName
	{
		get
		{
			return this.EplayerState_1;
		}
	}

	// Token: 0x17001E7C RID: 7804
	// (get) Token: 0x0600BFB6 RID: 49078 RVA: 0x001F7173 File Offset: 0x001F5373
	public float FallTime
	{
		get
		{
			return this.Float_7;
		}
	}

	// Token: 0x17001E7D RID: 7805
	// (get) Token: 0x0600BFB7 RID: 49079 RVA: 0x001F717B File Offset: 0x001F537B
	public float HandsToBodyAngleForSound
	{
		get
		{
			return this.Float_9;
		}
	}

	// Token: 0x17001E7E RID: 7806
	// (get) Token: 0x0600BFB8 RID: 49080 RVA: 0x001F7183 File Offset: 0x001F5383
	public bool IsGrounded
	{
		get
		{
			return this.Bool_2;
		}
	}

	// Token: 0x17001E7F RID: 7807
	// (get) Token: 0x0600BFB9 RID: 49081 RVA: 0x001F718B File Offset: 0x001F538B
	public Vector3 Velocity
	{
		get
		{
			return this.Vector3_4;
		}
	}

	// Token: 0x17001E80 RID: 7808
	// (get) Token: 0x0600BFBA RID: 49082 RVA: 0x001F7193 File Offset: 0x001F5393
	public Vector2 MovementDirection
	{
		get
		{
			return this.Vector2_1;
		}
	}

	// Token: 0x17001E81 RID: 7809
	// (get) Token: 0x0600BFBB RID: 49083 RVA: 0x001F719B File Offset: 0x001F539B
	public float Yaw
	{
		get
		{
			return this.Rotation.x;
		}
	}

	// Token: 0x17001E82 RID: 7810
	// (get) Token: 0x0600BFBC RID: 49084 RVA: 0x001F71A8 File Offset: 0x001F53A8
	public float Pitch
	{
		get
		{
			return this.Rotation.y;
		}
	}

	// Token: 0x17001E83 RID: 7811
	// (get) Token: 0x0600BFBD RID: 49085 RVA: 0x001F71B5 File Offset: 0x001F53B5
	public Quaternion HandsRotation
	{
		get
		{
			return Quaternion.Euler(this.Pitch, this.Yaw, 0f);
		}
	}

	// Token: 0x17001E84 RID: 7812
	// (get) Token: 0x0600BFBE RID: 49086 RVA: 0x001F71CD File Offset: 0x001F53CD
	// (set) Token: 0x0600BFBF RID: 49087 RVA: 0x001F71D5 File Offset: 0x001F53D5
	public Vector2 Rotation { get; set; }

	// Token: 0x17001E85 RID: 7813
	// (get) Token: 0x0600BFC0 RID: 49088 RVA: 0x001F71DE File Offset: 0x001F53DE
	// (set) Token: 0x0600BFC1 RID: 49089 RVA: 0x001F71E6 File Offset: 0x001F53E6
	public Quaternion TargetBodyRotation { get; set; }

	// Token: 0x17001E86 RID: 7814
	// (get) Token: 0x0600BFC2 RID: 49090 RVA: 0x001F71EF File Offset: 0x001F53EF
	public Vector3 BodyPosition
	{
		get
		{
			return this.BifacialTransform_0.position;
		}
	}

	// Token: 0x17001E87 RID: 7815
	// (get) Token: 0x0600BFC3 RID: 49091 RVA: 0x001F71FC File Offset: 0x001F53FC
	public Quaternion BodyRotation
	{
		get
		{
			return this.BifacialTransform_0.rotation;
		}
	}

	// Token: 0x17001E88 RID: 7816
	// (get) Token: 0x0600BFC4 RID: 49092 RVA: 0x001F7209 File Offset: 0x001F5409
	public EPlayerState PreviousStateName
	{
		get
		{
			return this.EplayerState_0;
		}
	}

	// Token: 0x17001E89 RID: 7817
	// (get) Token: 0x0600BFC5 RID: 49093 RVA: 0x001F7211 File Offset: 0x001F5411
	// (set) Token: 0x0600BFC6 RID: 49094 RVA: 0x001F7219 File Offset: 0x001F5419
	public float CurrentTilt { get; set; }

	// Token: 0x17001E8A RID: 7818
	// (get) Token: 0x0600BFC7 RID: 49095 RVA: 0x001F7222 File Offset: 0x001F5422
	// (set) Token: 0x0600BFC8 RID: 49096 RVA: 0x001F722A File Offset: 0x001F542A
	public bool IsExitingMountedState { get; set; }

	// Token: 0x17001E8B RID: 7819
	// (get) Token: 0x0600BFC9 RID: 49097 RVA: 0x001F7233 File Offset: 0x001F5433
	// (set) Token: 0x0600BFCA RID: 49098 RVA: 0x001F723B File Offset: 0x001F543B
	public bool IsInMountedState { get; set; }

	// Token: 0x17001E8C RID: 7820
	// (get) Token: 0x0600BFCB RID: 49099 RVA: 0x001F7244 File Offset: 0x001F5444
	// (set) Token: 0x0600BFCC RID: 49100 RVA: 0x001F724C File Offset: 0x001F544C
	public Vector3 MountingPoint { get; set; }

	// Token: 0x17001E8D RID: 7821
	// (get) Token: 0x0600BFCD RID: 49101 RVA: 0x001F7255 File Offset: 0x001F5455
	// (set) Token: 0x0600BFCE RID: 49102 RVA: 0x001F725D File Offset: 0x001F545D
	public float MountingStartTransitionTime { get; set; }

	// Token: 0x17001E8E RID: 7822
	// (get) Token: 0x0600BFCF RID: 49103 RVA: 0x001F7266 File Offset: 0x001F5466
	// (set) Token: 0x0600BFD0 RID: 49104 RVA: 0x001F726E File Offset: 0x001F546E
	public float MountingTransitionTime { get; set; }

	// Token: 0x17001E8F RID: 7823
	// (get) Token: 0x0600BFD1 RID: 49105 RVA: 0x001F7277 File Offset: 0x001F5477
	// (set) Token: 0x0600BFD2 RID: 49106 RVA: 0x001F727F File Offset: 0x001F547F
	public float CurrentMountingPointVerticalOffset { get; set; }

	// Token: 0x17001E90 RID: 7824
	// (get) Token: 0x0600BFD3 RID: 49107 RVA: 0x001F7288 File Offset: 0x001F5488
	// (set) Token: 0x0600BFD4 RID: 49108 RVA: 0x001F7290 File Offset: 0x001F5490
	public EMountSideDirection MountingDirection { get; set; }

	// Token: 0x140002FB RID: 763
	// (add) Token: 0x0600BFD5 RID: 49109 RVA: 0x0053A4F8 File Offset: 0x005386F8
	// (remove) Token: 0x0600BFD6 RID: 49110 RVA: 0x0053A530 File Offset: 0x00538730
	public event Action<EPlayerState, EPlayerState> OnStateChanged
	{
		[CompilerGenerated]
		add
		{
			Action<EPlayerState, EPlayerState> action = this.action_0;
			Action<EPlayerState, EPlayerState> action2;
			do
			{
				action2 = action;
				Action<EPlayerState, EPlayerState> value2 = (Action<EPlayerState, EPlayerState>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange<Action<EPlayerState, EPlayerState>>(ref this.action_0, value2, action2);
			}
			while (action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<EPlayerState, EPlayerState> action = this.action_0;
			Action<EPlayerState, EPlayerState> action2;
			do
			{
				action2 = action;
				Action<EPlayerState, EPlayerState> value2 = (Action<EPlayerState, EPlayerState>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange<Action<EPlayerState, EPlayerState>>(ref this.action_0, value2, action2);
			}
			while (action != action2);
		}
	}

	// Token: 0x140002FC RID: 764
	// (add) Token: 0x0600BFD7 RID: 49111 RVA: 0x0053A568 File Offset: 0x00538768
	// (remove) Token: 0x0600BFD8 RID: 49112 RVA: 0x0053A5A0 File Offset: 0x005387A0
	public event Action<float, float> OnGrounded
	{
		[CompilerGenerated]
		add
		{
			Action<float, float> action = this.action_1;
			Action<float, float> action2;
			do
			{
				action2 = action;
				Action<float, float> value2 = (Action<float, float>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange<Action<float, float>>(ref this.action_1, value2, action2);
			}
			while (action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<float, float> action = this.action_1;
			Action<float, float> action2;
			do
			{
				action2 = action;
				Action<float, float> value2 = (Action<float, float>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange<Action<float, float>>(ref this.action_1, value2, action2);
			}
			while (action != action2);
		}
	}

	// Token: 0x0600BFD9 RID: 49113 RVA: 0x0053A5D8 File Offset: 0x005387D8
	public GClass2981(ObservedPlayerView player, HandsControllerClass observedPlayerHandsController)
	{
		this.ObservedPlayerView_0 = player;
		this.HandsControllerClass = observedPlayerHandsController;
		this.BifacialTransform_0 = player.PlayerBones.BodyTransform;
		this.PlayerAnimator = player.PlayerAnimator;
		this.PlayerAnimationBones = player.BundleAnimationBones;
		this.RollingMedian_0 = new RollingMedian(10);
		this.IcharacterController_0 = player.CharacterController;
		this.IleftHandController_0 = new GClass2725(player.PlayerAnimator.Animator, player.PlayerAnimator.EventsDispatcher.PlayerAnimatorEvents.LeftHandInteractionEvents, player.PlayerBones.LeftPalm);
		this.method_0();
	}

	// Token: 0x0600BFDA RID: 49114 RVA: 0x0053A678 File Offset: 0x00538878
	public void method_0()
	{
		this.Dictionary_0 = new Dictionary<EPlayerState, GClass2146>
		{
			{
				EPlayerState.Idle,
				new GClass2156(this)
			},
			{
				EPlayerState.ProneIdle,
				new GClass2162(this)
			},
			{
				EPlayerState.ProneMove,
				new GClass2161(this)
			},
			{
				EPlayerState.Run,
				new GClass2164(this)
			},
			{
				EPlayerState.Sprint,
				new GClass2165(this)
			},
			{
				EPlayerState.Jump,
				new GClass2160(this)
			},
			{
				EPlayerState.FallDown,
				new GClass2153(this)
			},
			{
				EPlayerState.Transition,
				new GClass2153(this)
			},
			{
				EPlayerState.BreachDoor,
				new GClass2154(this)
			},
			{
				EPlayerState.Loot,
				new GClass2153(this)
			},
			{
				EPlayerState.Sidestep,
				new GClass2153(this)
			},
			{
				EPlayerState.DoorInteraction,
				new GClass2155(this)
			},
			{
				EPlayerState.Approach,
				new GClass2152(this)
			},
			{
				EPlayerState.Prone2Stand,
				new GClass2163(this)
			},
			{
				EPlayerState.Transit2Prone,
				new GClass2167(this)
			},
			{
				EPlayerState.Plant,
				new GClass2153(this)
			},
			{
				EPlayerState.Stationary,
				new GClass2166(this)
			},
			{
				EPlayerState.Roll,
				new GClass2153(this)
			},
			{
				EPlayerState.JumpLanding,
				new GClass2159(this)
			},
			{
				EPlayerState.ClimbUp,
				new GClass2150(this)
			},
			{
				EPlayerState.ClimbOver,
				new GClass2151(this)
			},
			{
				EPlayerState.VaultingFallDown,
				new GClass2147(this)
			},
			{
				EPlayerState.VaultingLanding,
				new GClass2148(this)
			},
			{
				EPlayerState.BlindFire,
				new GClass2157(this)
			},
			{
				EPlayerState.IdleZombieState,
				new GClass2170(this)
			},
			{
				EPlayerState.TurnZombieState,
				new GClass2173(this)
			},
			{
				EPlayerState.MoveZombieState,
				new GClass2171(this)
			},
			{
				EPlayerState.StartMoveZombieState,
				new GClass2172(this)
			},
			{
				EPlayerState.EndMoveZombieState,
				new GClass2169(this)
			},
			{
				EPlayerState.DoorInteractionZombieState,
				new GClass2168(this)
			}
		};
	}

	// Token: 0x0600BFDB RID: 49115 RVA: 0x0053A82C File Offset: 0x00538A2C
	public BaseMovementState CreateInstanceState(EPlayerState name, int stateNameHash, bool createUnique)
	{
		GClass2146 result;
		if (!this.Dictionary_0.TryGetValue(name, out result))
		{
			throw new ArgumentOutOfRangeException(name.ToString() + " has no association with state class");
		}
		return result;
	}

	// Token: 0x0600BFDC RID: 49116 RVA: 0x0053A868 File Offset: 0x00538A68
	public void OnStateEnter(BaseMovementState nextState)
	{
		if (this.Gclass2146_0 == nextState)
		{
			return;
		}
		this.EplayerState_0 = this.Gclass2146_0.Name;
		this.Gclass2146_0.Exit(false);
		this.Gclass2146_0 = (nextState as GClass2146);
		this.EplayerState_1 = this.Gclass2146_0.Name;
		this.Gclass2146_0.Enter(false);
		Action<EPlayerState, EPlayerState> action = this.action_0;
		if (action == null)
		{
			return;
		}
		action(this.EplayerState_0, this.Gclass2146_0.Name);
	}

	// Token: 0x0600BFDD RID: 49117 RVA: 0x001F7299 File Offset: 0x001F5499
	public void OnStateExit(BaseMovementState state)
	{
	}

	// Token: 0x0600BFDE RID: 49118 RVA: 0x001F729B File Offset: 0x001F549B
	public void OnStateMove(BaseMovementState state)
	{
	}

	// Token: 0x0600BFDF RID: 49119 RVA: 0x0053A8E8 File Offset: 0x00538AE8
	public void SetBodyPosition(Vector3 position)
	{
		if (!this.Bool_3 && position != Vector3.zero)
		{
			this.Bool_3 = true;
		}
		if (!this.Bool_3)
		{
			return;
		}
		this.Vector3_3 = (position - this.BifacialTransform_0.position) / Time.deltaTime;
		this.Float_4 = this.Vector3_3.magnitude;
		this.BifacialTransform_0.position = position;
	}

	// Token: 0x0600BFE0 RID: 49120 RVA: 0x001F729D File Offset: 0x001F549D
	public void SetMovementDirection(Vector2 movementDirection)
	{
		this.Vector2_1 = movementDirection;
		this.PlayerAnimator.SetMovementDirection(movementDirection);
	}

	// Token: 0x0600BFE1 RID: 49121 RVA: 0x001F72B2 File Offset: 0x001F54B2
	public void SetPose(EPlayerPose pose, float poseLevel)
	{
		if (this.ObservedPlayerView_0.UsedSimplifiedSkeleton)
		{
			return;
		}
		this.PlayerAnimator.SetPoseLevel(poseLevel);
		this.Float_6 = poseLevel;
		this.EplayerPose_0 = pose;
	}

	// Token: 0x0600BFE2 RID: 49122 RVA: 0x001F72DC File Offset: 0x001F54DC
	public void SetTilt(float tilt)
	{
		if (this.ObservedPlayerView_0.UsedSimplifiedSkeleton)
		{
			return;
		}
		this.CurrentTilt = tilt;
		this.PlayerAnimator.SetTilt(tilt);
	}

	// Token: 0x0600BFE3 RID: 49123 RVA: 0x001F72FF File Offset: 0x001F54FF
	public void SetStep(int step)
	{
		if (this.ObservedPlayerView_0.UsedSimplifiedSkeleton)
		{
			return;
		}
		this.PlayerAnimator.SetStep(step);
	}

	// Token: 0x0600BFE4 RID: 49124 RVA: 0x001F731B File Offset: 0x001F551B
	public void SetTransitionSpeed(float value)
	{
		if (this.ObservedPlayerView_0.UsedSimplifiedSkeleton)
		{
			return;
		}
		this.PlayerAnimator.SetTransitionSpeed(value);
	}

	// Token: 0x0600BFE5 RID: 49125 RVA: 0x001F7337 File Offset: 0x001F5537
	public void SetBlindFire(int value)
	{
		if (this.ObservedPlayerView_0.UsedSimplifiedSkeleton)
		{
			return;
		}
		this.HandsControllerClass.BlindFire(value);
		this.PlayerAnimator.SetBlindFire((float)value);
	}

	// Token: 0x0600BFE6 RID: 49126 RVA: 0x001F7360 File Offset: 0x001F5560
	public GStruct331 ProcessState(GStruct331 model, GStruct342 state)
	{
		return this.Gclass2146_0.ProcessCommand(model, state.State);
	}

	// Token: 0x0600BFE7 RID: 49127 RVA: 0x0053A958 File Offset: 0x00538B58
	public void InitStates(IPlayerStateContainerBehaviour[] playerStates)
	{
		this.PlayerAnimator.SetIsThirdPerson(true);
		this.PlayerAnimator.SetLayerWeight(1, 1f);
		for (int i = 0; i < playerStates.Length; i++)
		{
			playerStates[i].Init(new Func<EPlayerState, int, bool, BaseMovementState>(this.CreateInstanceState));
		}
		BaseMovementState encapsulatedState = playerStates[0].EncapsulatedState;
		foreach (IPlayerStateContainerBehaviour playerStateContainerBehaviour in playerStates)
		{
			if (playerStateContainerBehaviour.DefaultState)
			{
				encapsulatedState = playerStateContainerBehaviour.EncapsulatedState;
				IL_70:
				this.Gclass2146_0 = (GClass2146)encapsulatedState;
				this.EplayerState_1 = this.Gclass2146_0.Name;
				return;
			}
		}
		goto IL_70;
	}

	// Token: 0x0600BFE8 RID: 49128 RVA: 0x001F7374 File Offset: 0x001F5574
	public void SetRotation(Quaternion rotation)
	{
		this.BifacialTransform_0.rotation = rotation;
	}

	// Token: 0x0600BFE9 RID: 49129 RVA: 0x0053A9F4 File Offset: 0x00538BF4
	public void SetRotations(float aimRotation, Quaternion footRotation, Vector3 headRotation)
	{
		float y = footRotation.eulerAngles.y;
		this.RollingMedian_0.AddValue(Mathf.DeltaAngle(this.Yaw, y) / Time.deltaTime);
		this.Vector3_2 = headRotation;
		this.Rotation = new Vector2(y, aimRotation);
		this.TargetBodyRotation = footRotation;
		float num = Quaternion.Angle(this.TargetBodyRotation, this.BifacialTransform_0.rotation);
		float num2 = Mathf.Repeat(y - this.BifacialTransform_0.rotation.eulerAngles.y, 360f);
		this.Vector3_1 = Quaternion.Euler(aimRotation, y, 0f) * Vector3.forward;
		this.Float_8 = num * ((num2 >= 180f) ? -1f : 1f);
		if (!this.ObservedPlayerView_0.UsedSimplifiedSkeleton && Mathf.Abs(this.Float_8) > 50f)
		{
			float angle = (Mathf.Abs(this.Float_8) - 45f) * Mathf.Sign(this.Float_8);
			this.BifacialTransform_0.rotation *= Quaternion.AngleAxis(angle, Vector3.up);
			this.Float_8 = Quaternion.Angle(this.TargetBodyRotation, this.BifacialTransform_0.rotation) * ((num2 >= 180f) ? -1f : 1f);
		}
		this.PlayerAnimator.SetDeltaRotation(this.Float_8);
		this.PlayerAnimator.SetAimAngle(aimRotation);
	}

	// Token: 0x0600BFEA RID: 49130 RVA: 0x0053AB6C File Offset: 0x00538D6C
	public void CalculateHandToBodyRotationForSound()
	{
		this.Float_9 = Mathf.DeltaAngle(360f + this.BifacialTransform_0.eulerAngles.y, 360f + this.Yaw);
		if (this.Gclass2146_0.AnimatorStateHash == PlayerAnimator.TURN_LEFT_90_AIM_HASH)
		{
			this.Float_9 += this.PlayerAnimator.Animator.GetFloat(PlayerAnimator.TURN);
			return;
		}
		if (this.Gclass2146_0.AnimatorStateHash == PlayerAnimator.TURN_RIGHT_90_AIM_HASH)
		{
			this.Float_9 -= this.PlayerAnimator.Animator.GetFloat(PlayerAnimator.TURN);
		}
	}

	// Token: 0x0600BFEB RID: 49131 RVA: 0x001F7382 File Offset: 0x001F5582
	public void SetMovementSpeed(float movementSpeed)
	{
		this.Float_5 = movementSpeed;
		this.PlayerAnimator.SetCharacterMovementSpeed(movementSpeed);
	}

	// Token: 0x0600BFEC RID: 49132 RVA: 0x001F7397 File Offset: 0x001F5597
	public void SetSprintSpeed(float sprintSpeed)
	{
		if (this.ObservedPlayerView_0.UsedSimplifiedSkeleton)
		{
			return;
		}
		this.PlayerAnimator.SetCharacterSprintSpeed(sprintSpeed);
	}

	// Token: 0x0600BFED RID: 49133 RVA: 0x001F73B3 File Offset: 0x001F55B3
	public void SetVelocity(Vector3 velocity)
	{
		this.Vector3_4 = velocity;
	}

	// Token: 0x0600BFEE RID: 49134 RVA: 0x001F73BC File Offset: 0x001F55BC
	public void SetGrounded(bool isGrounded, float lastFallHeight, float lastJumpHeight, float fallTime)
	{
		if (this.ObservedPlayerView_0.UsedSimplifiedSkeleton)
		{
			return;
		}
		if (!this.Bool_2 && isGrounded)
		{
			Action<float, float> action = this.action_1;
			if (action != null)
			{
				action(lastFallHeight, lastJumpHeight);
			}
		}
		this.Bool_2 = isGrounded;
		this.Float_7 = fallTime;
	}

	// Token: 0x0600BFEF RID: 49135 RVA: 0x0053AC10 File Offset: 0x00538E10
	public void SetPoseLevel()
	{
		if (this.ObservedPlayerView_0.UsedSimplifiedSkeleton)
		{
			return;
		}
		if (this.Float_12 == this.PoseLevel && this.EplayerState_2 == this.CurrentStateName)
		{
			return;
		}
		this.Float_12 = this.PoseLevel;
		this.EplayerState_2 = this.CurrentStateName;
		bool prone = this.CurrentStateName == EPlayerState.ProneIdle || this.CurrentStateName == EPlayerState.ProneMove || this.CurrentStateName == EPlayerState.Transit2Prone;
		float height;
		Vector3 center;
		MovementContext.CalculatePoseLevelValues(this.PoseLevel, this.IcharacterController_0.center, this.IcharacterController_0.skinWidth, prone, out height, out center);
		this.IcharacterController_0.height = height;
		this.IcharacterController_0.center = center;
	}

	// Token: 0x0600BFF0 RID: 49136 RVA: 0x001F73FB File Offset: 0x001F55FB
	public void AddForceReact(Vector2 force)
	{
		this.Rotation += force;
	}

	// Token: 0x0600BFF1 RID: 49137 RVA: 0x001F740F File Offset: 0x001F560F
	public void SetDiscreteDirection()
	{
		this.method_1(GClass2076.ConvertToMovementDirection(this.Vector2_1), Time.deltaTime);
	}

	// Token: 0x0600BFF2 RID: 49138 RVA: 0x0053ACC0 File Offset: 0x00538EC0
	public void method_1(EMovementDirection direction, float deltaTime)
	{
		if (this.Float_10 > 0f)
		{
			this.Float_10 -= deltaTime;
			if (this.Float_10 > 0f)
			{
				return;
			}
		}
		EMovementDirection emovementDirection = EMovementDirection.None;
		switch (this.EmovementDirection_1)
		{
		case EMovementDirection.Right:
			if (direction == EMovementDirection.Back)
			{
				goto IL_84;
			}
			if (direction != EMovementDirection.Front)
			{
				goto IL_90;
			}
			break;
		case EMovementDirection.FrontRight:
		case EMovementDirection.FrontLeft:
		case EMovementDirection.BackLeft:
			goto IL_90;
		case EMovementDirection.Front:
			if (direction == EMovementDirection.Left)
			{
				goto IL_7C;
			}
			if (direction != EMovementDirection.Right)
			{
				goto IL_90;
			}
			break;
		case EMovementDirection.Left:
			if (direction == EMovementDirection.Back)
			{
				goto IL_8E;
			}
			if (direction != EMovementDirection.Front)
			{
				goto IL_90;
			}
			goto IL_7C;
		case EMovementDirection.Back:
			if (direction == EMovementDirection.Right)
			{
				goto IL_84;
			}
			if (direction != EMovementDirection.Left)
			{
				goto IL_90;
			}
			goto IL_8E;
		default:
			goto IL_90;
		}
		emovementDirection = EMovementDirection.FrontRight;
		goto IL_90;
		IL_7C:
		emovementDirection = EMovementDirection.FrontLeft;
		goto IL_90;
		IL_84:
		emovementDirection = EMovementDirection.BackRight;
		goto IL_90;
		IL_8E:
		emovementDirection = EMovementDirection.BackLeft;
		IL_90:
		if (this.EmovementDirection_0 != direction && emovementDirection == EMovementDirection.None && (direction == EMovementDirection.BackLeft || direction == EMovementDirection.BackRight || direction == EMovementDirection.FrontLeft || direction == EMovementDirection.FrontRight))
		{
			emovementDirection = direction;
		}
		if (emovementDirection != EMovementDirection.None)
		{
			this.Float_10 = this.Float_11;
			this.method_2(emovementDirection);
			return;
		}
		if (this.MovementDirection.magnitude > 0.7f || direction == EMovementDirection.None || this.EmovementDirection_1 == EMovementDirection.None || (this.EmovementDirection_0 == EMovementDirection.None && !direction.IsDiagonal()))
		{
			this.Float_10 = 0f;
			this.method_2(direction);
		}
	}

	// Token: 0x0600BFF3 RID: 49139 RVA: 0x001F7427 File Offset: 0x001F5627
	public void method_2(EMovementDirection direction)
	{
		this.SetUpDiscreteDirection(direction);
		if (direction != EMovementDirection.None)
		{
			this.EmovementDirection_1 = direction;
		}
	}

	// Token: 0x0600BFF4 RID: 49140 RVA: 0x001F743A File Offset: 0x001F563A
	public void SetUpDiscreteDirection(EMovementDirection direction)
	{
		if (this.ObservedPlayerView_0.UsedSimplifiedSkeleton)
		{
			return;
		}
		this.EmovementDirection_0 = direction;
		this.PlayerAnimator.SetDiscreteDirection(direction);
	}

	// Token: 0x0600BFF5 RID: 49141 RVA: 0x001F745D File Offset: 0x001F565D
	public void EnableDoorBreachInteraction(bool breachResult)
	{
		this.PlayerAnimator.SetDoorBreak(true, true);
		this.PlayerAnimator.SetKickSucceed(breachResult);
	}

	// Token: 0x0600BFF6 RID: 49142 RVA: 0x001F7478 File Offset: 0x001F5678
	public void EnableDoorInteraction(bool approached)
	{
		this.PlayerAnimator.SetInteraction(true, approached);
	}

	// Token: 0x0600BFF7 RID: 49143 RVA: 0x001F7487 File Offset: 0x001F5687
	public void SetInteractInHands(bool interacting, int animation)
	{
	}

	// Token: 0x0600BFF8 RID: 49144 RVA: 0x001F7489 File Offset: 0x001F5689
	public Vector3 PlayerColliderPointOnCenterAxis(float relativeHeight)
	{
		return this.BifacialTransform_0.TransformPoint(new Vector3(this.IcharacterController_0.center.x, this.IcharacterController_0.height * relativeHeight, this.IcharacterController_0.center.z));
	}

	// Token: 0x0600BFF9 RID: 49145 RVA: 0x001F74C8 File Offset: 0x001F56C8
	public void EnableApproached(bool value)
	{
		this.PlayerAnimator.SetApproached(value);
	}

	// Token: 0x0600BFFA RID: 49146 RVA: 0x001F74D6 File Offset: 0x001F56D6
	public void EnableKick(bool value)
	{
		this.PlayerAnimator.EnableKick(value);
	}

	// Token: 0x0600BFFB RID: 49147 RVA: 0x001F74E4 File Offset: 0x001F56E4
	public void EnableKickSucceed(bool value)
	{
		this.PlayerAnimator.SetKickSucceed(value);
	}

	// Token: 0x17001E91 RID: 7825
	// (get) Token: 0x0600BFFC RID: 49148 RVA: 0x001F74F2 File Offset: 0x001F56F2
	// (set) Token: 0x0600BFFD RID: 49149 RVA: 0x001F74FA File Offset: 0x001F56FA
	public WorldInteractiveObject InteractionDoor { get; set; }

	// Token: 0x17001E92 RID: 7826
	// (get) Token: 0x0600BFFE RID: 49150 RVA: 0x001F7503 File Offset: 0x001F5703
	// (set) Token: 0x0600BFFF RID: 49151 RVA: 0x001F750B File Offset: 0x001F570B
	public bool InteractionDoorResult { get; set; }

	// Token: 0x17001E93 RID: 7827
	// (get) Token: 0x0600C000 RID: 49152 RVA: 0x001F7514 File Offset: 0x001F5714
	// (set) Token: 0x0600C001 RID: 49153 RVA: 0x001F751C File Offset: 0x001F571C
	public Item InteractionDoorKey { get; set; }

	// Token: 0x0600C002 RID: 49154 RVA: 0x0053ADD4 File Offset: 0x00538FD4
	public void EnterStationary()
	{
		if (!this.PlayerAnimationBones.HaveStationalWeapon)
		{
			return;
		}
		this.SetRotation(Quaternion.Euler(new Vector3(0f, this.PlayerAnimationBones.StationaryWeapon.InitialOrientation.x, this.PlayerAnimationBones.StationaryWeapon.InitialOrientation.y)));
		this.Float_8 = Mathf.DeltaAngle(360f + this.BifacialTransform_0.eulerAngles.y, 360f + this.Yaw);
		this.PlayerAnimator.SetDeltaRotation(this.Float_8);
	}

	// Token: 0x0600C003 RID: 49155 RVA: 0x001F7525 File Offset: 0x001F5725
	public void UpdateStationaryWeaponPosition()
	{
		this.PlayerAnimationBones.UpdateStationaryWeaponPosition();
	}

	// Token: 0x0600C004 RID: 49156 RVA: 0x001F7532 File Offset: 0x001F5732
	public void ExitFromStationary()
	{
		this.PlayerAnimationBones.ExitFromStationaryWeapon();
	}

	// Token: 0x0600C005 RID: 49157 RVA: 0x001F753F File Offset: 0x001F573F
	public void ObservedSetLeftStanceState(bool value)
	{
		if (this.ObservedPlayerView_0.UsedSimplifiedSkeleton)
		{
			return;
		}
		this.PlayerAnimationBones.LeftStanceController.SetLeftStanceForce(value);
	}

	// Token: 0x0600C006 RID: 49158 RVA: 0x001F7560 File Offset: 0x001F5760
	public void ObservedSetAnimatorLeftStanceToCacheValue()
	{
		if (this.ObservedPlayerView_0.UsedSimplifiedSkeleton)
		{
			return;
		}
		this.PlayerAnimationBones.LeftStanceController.SetAnimatorLeftStanceToCacheFromBodyAction(false);
	}

	// Token: 0x0600C007 RID: 49159 RVA: 0x001F7581 File Offset: 0x001F5781
	public void ObservedDisableLeftStanceAnim()
	{
		if (this.ObservedPlayerView_0.UsedSimplifiedSkeleton)
		{
			return;
		}
		this.PlayerAnimationBones.LeftStanceController.DisableLeftStanceAnimFromBodyAction();
	}

	// Token: 0x04009883 RID: 39043
	[CompilerGenerated]
	[NonSerialized]
	public PlayerAnimator PlayerAnimator_0;

	// Token: 0x04009884 RID: 39044
	[CompilerGenerated]
	[NonSerialized]
	public GClass2954 Gclass2954_0;

	// Token: 0x04009885 RID: 39045
	[CompilerGenerated]
	[NonSerialized]
	public Vector2 Vector2_0;

	// Token: 0x04009886 RID: 39046
	[CompilerGenerated]
	[NonSerialized]
	public Quaternion Quaternion_0;

	// Token: 0x04009887 RID: 39047
	[CompilerGenerated]
	[NonSerialized]
	public float Float_0;

	// Token: 0x04009888 RID: 39048
	[CompilerGenerated]
	[NonSerialized]
	public bool Bool_0;

	// Token: 0x04009889 RID: 39049
	[CompilerGenerated]
	[NonSerialized]
	public bool Bool_1;

	// Token: 0x0400988A RID: 39050
	[CompilerGenerated]
	[NonSerialized]
	public Vector3 Vector3_0;

	// Token: 0x0400988B RID: 39051
	[CompilerGenerated]
	[NonSerialized]
	public float Float_1;

	// Token: 0x0400988C RID: 39052
	[CompilerGenerated]
	[NonSerialized]
	public float Float_2;

	// Token: 0x0400988D RID: 39053
	[CompilerGenerated]
	[NonSerialized]
	public float Float_3;

	// Token: 0x0400988E RID: 39054
	public Action<float> OnEnterMountedState;

	// Token: 0x0400988F RID: 39055
	public Action<float> OnExitMountedState;

	// Token: 0x04009890 RID: 39056
	[CompilerGenerated]
	[NonSerialized]
	public EMountSideDirection EmountSideDirection_0;

	// Token: 0x04009891 RID: 39057
	[CompilerGenerated]
	private Action<EPlayerState, EPlayerState> action_0;

	// Token: 0x04009892 RID: 39058
	[CompilerGenerated]
	private Action<float, float> action_1;

	// Token: 0x04009893 RID: 39059
	[NonSerialized]
	public BifacialTransform BifacialTransform_0;

	// Token: 0x04009894 RID: 39060
	[NonSerialized]
	public ICharacterController IcharacterController_0;

	// Token: 0x04009895 RID: 39061
	[NonSerialized]
	public ILeftHandController IleftHandController_0;

	// Token: 0x04009896 RID: 39062
	[NonSerialized]
	public Dictionary<EPlayerState, GClass2146> Dictionary_0;

	// Token: 0x04009897 RID: 39063
	[NonSerialized]
	public GClass2146 Gclass2146_0;

	// Token: 0x04009898 RID: 39064
	[NonSerialized]
	public EPlayerState EplayerState_0;

	// Token: 0x04009899 RID: 39065
	[NonSerialized]
	public EPlayerState EplayerState_1;

	// Token: 0x0400989A RID: 39066
	[NonSerialized]
	public Vector3 Vector3_1;

	// Token: 0x0400989B RID: 39067
	[NonSerialized]
	public Vector3 Vector3_2;

	// Token: 0x0400989C RID: 39068
	[NonSerialized]
	public float Float_4;

	// Token: 0x0400989D RID: 39069
	[NonSerialized]
	public Vector3 Vector3_3;

	// Token: 0x0400989E RID: 39070
	[NonSerialized]
	public EPlayerPose EplayerPose_0;

	// Token: 0x0400989F RID: 39071
	[NonSerialized]
	public float Float_5;

	// Token: 0x040098A0 RID: 39072
	[NonSerialized]
	public float Float_6;

	// Token: 0x040098A1 RID: 39073
	[NonSerialized]
	public float Float_7;

	// Token: 0x040098A2 RID: 39074
	[NonSerialized]
	public float Float_8;

	// Token: 0x040098A3 RID: 39075
	[NonSerialized]
	public float Float_9;

	// Token: 0x040098A4 RID: 39076
	[NonSerialized]
	public bool Bool_2;

	// Token: 0x040098A5 RID: 39077
	[NonSerialized]
	public Vector3 Vector3_4;

	// Token: 0x040098A6 RID: 39078
	[NonSerialized]
	public Vector2 Vector2_1;

	// Token: 0x040098A7 RID: 39079
	[NonSerialized]
	public EMovementDirection EmovementDirection_0;

	// Token: 0x040098A8 RID: 39080
	[NonSerialized]
	public RollingMedian RollingMedian_0;

	// Token: 0x040098A9 RID: 39081
	[NonSerialized]
	public EMovementDirection EmovementDirection_1;

	// Token: 0x040098AA RID: 39082
	[NonSerialized]
	public float Float_10;

	// Token: 0x040098AB RID: 39083
	[NonSerialized]
	public float Float_11;

	// Token: 0x040098AC RID: 39084
	[NonSerialized]
	public float Float_12;

	// Token: 0x040098AD RID: 39085
	[NonSerialized]
	public EPlayerState EplayerState_2;

	// Token: 0x040098AE RID: 39086
	[NonSerialized]
	public bool Bool_3;

	// Token: 0x040098AF RID: 39087
	[NonSerialized]
	public ObservedPlayerView ObservedPlayerView_0;

	// Token: 0x040098B0 RID: 39088
	[NonSerialized]
	public HandsControllerClass HandsControllerClass;

	// Token: 0x040098B1 RID: 39089
	[NonSerialized]
	public const float Float_13 = 0.12f;

	// Token: 0x040098B2 RID: 39090
	[CompilerGenerated]
	[NonSerialized]
	public WorldInteractiveObject WorldInteractiveObject_0;

	// Token: 0x040098B3 RID: 39091
	[CompilerGenerated]
	[NonSerialized]
	public bool Bool_4;

	// Token: 0x040098B4 RID: 39092
	[CompilerGenerated]
	[NonSerialized]
	public Item Item_0;
}
