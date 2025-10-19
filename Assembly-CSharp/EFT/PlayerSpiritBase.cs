using System;
using System.Runtime.CompilerServices;
using AnimationSystem.RootMotionTable;
using Comfort.Common;
using EFT.AssetsManager;
using UnityEngine;
using UnityEngine.AI;

namespace EFT
{
	// Token: 0x02001167 RID: 4455
	[DisallowMultipleComponent]
	public abstract class PlayerSpiritBase : AssetPoolObject
	{
		// Token: 0x17001570 RID: 5488
		// (get) Token: 0x06008CF5 RID: 36085 RVA: 0x001D67A4 File Offset: 0x001D49A4
		public virtual IAnimator BodyAnimatorWrapper
		{
			get
			{
				if (this.ianimator_0 == null)
				{
					this.ianimator_0 = GClass1445.CreateAnimator(this.BodyAnimator);
				}
				return this.ianimator_0;
			}
		}

		// Token: 0x17001571 RID: 5489
		// (get) Token: 0x06008CF6 RID: 36086 RVA: 0x001D67C5 File Offset: 0x001D49C5
		public ICharacterController CharacterController
		{
			get
			{
				return this._characterController;
			}
		}

		// Token: 0x17001572 RID: 5490
		// (get) Token: 0x06008CF7 RID: 36087 RVA: 0x001D67CD File Offset: 0x001D49CD
		public TriggerColliderSearcher TriggerColliderSearcher
		{
			get
			{
				return this._characterControllerSpawner.TriggerColliderSearcher;
			}
		}

		// Token: 0x17001573 RID: 5491
		// (get) Token: 0x06008CF8 RID: 36088 RVA: 0x001D67DA File Offset: 0x001D49DA
		public bool IsActive
		{
			get
			{
				return this._isActive;
			}
		}

		// Token: 0x17001574 RID: 5492
		// (get) Token: 0x06008CF9 RID: 36089 RVA: 0x001D67E2 File Offset: 0x001D49E2
		public CharacterControllerSpawner.Mode CharacterControllerMode
		{
			get
			{
				if (!this.bool_3)
				{
					return this.mode_0;
				}
				return this.mode_1;
			}
		}

		// Token: 0x06008CFA RID: 36090 RVA: 0x004A14C0 File Offset: 0x0049F6C0
		public virtual void Init(Player player, Vector3 position, bool isBodyAnimatorUpdating, CharacterControllerSpawner.Mode characterControllerMode, CharacterControllerSpawner.Mode disconnectedCharacterControllerMode)
		{
			this._player = player;
			this._isBodyAnimatorUpdating = isBodyAnimatorUpdating;
			this.mode_0 = characterControllerMode;
			this.mode_1 = disconnectedCharacterControllerMode;
			this.method_3(this.mode_0);
			this.Bones.Init(this);
			this._characterController.isEnabled = false;
			this._bodyTransform.position = position;
			this._characterController.isEnabled = true;
			this.Bones.SetupSimpleBones(this._player.PlayerBones.BifacialTransforms);
			this._player.PlayerBones.BodyTransform.SetImitators(new Func<Vector3>(this.method_4), new Action<Vector3>(this.method_5), new Func<Quaternion>(this.method_6), new Action<Quaternion>(this.method_7), new Action<Vector3, Quaternion>(this.method_8), new Func<Vector3>(this.method_9), new Action<Vector3>(this.method_10), new Func<Quaternion>(this.method_11), new Action<Quaternion>(this.method_12), new Func<Vector3>(this.method_13), new Func<Vector3>(this.method_14), new Func<Vector3>(this.method_15), new Func<Vector3>(this.method_16), new Func<Vector3, Vector3>(this.method_17), new Func<Vector3, Vector3>(this.method_18), new Func<Vector3, Vector3>(this.method_19), new Func<Vector3, Vector3>(this.method_20), new Action<Vector3, Vector3>(this.method_21));
			this._player.PlayerBones.AnimatedTransform.SetImitators(new Func<Vector3>(this.method_22), new Action<Vector3>(this.method_23), new Func<Quaternion>(this.method_24), new Action<Quaternion>(this.method_25), new Action<Vector3, Quaternion>(this.method_26), new Func<Vector3>(this.method_27), new Action<Vector3>(this.method_28), new Func<Quaternion>(this.method_29), new Action<Quaternion>(this.method_30), new Func<Vector3>(this.method_31), new Func<Vector3>(this.method_32), new Func<Vector3>(this.method_33), new Func<Vector3>(this.method_34), new Func<Vector3, Vector3>(this.method_35), new Func<Vector3, Vector3>(this.method_36), new Func<Vector3, Vector3>(this.method_37), new Func<Vector3, Vector3>(this.method_38), new Action<Vector3, Vector3>(this.method_39));
			this._player.PlayerBones.WeaponRoot.SetImitators(new Func<Vector3>(this.method_40), new Action<Vector3>(PlayerSpiritBase.Class1405.class1405_0.method_0), new Func<Quaternion>(this.method_41), new Action<Quaternion>(PlayerSpiritBase.Class1405.class1405_0.method_1), new Action<Vector3, Quaternion>(PlayerSpiritBase.Class1405.class1405_0.method_2), new Func<Vector3>(this.method_42), new Action<Vector3>(this.method_43), new Func<Quaternion>(this.method_44), new Action<Quaternion>(this.method_45), new Func<Vector3>(this.method_46), new Func<Vector3>(this.method_47), new Func<Vector3>(this.method_48), new Func<Vector3>(this.NotImplementedPosition), new Func<Vector3, Vector3>(this.method_49), new Func<Vector3, Vector3>(this.method_50), new Func<Vector3, Vector3>(this.method_51), new Func<Vector3, Vector3>(this.method_52), new Action<Vector3, Vector3>(this.method_53));
			this._player.PlayerBones.Fireport.CopyImitators(this._player.PlayerBones.WeaponRoot);
			this._player.PlayerBones.LeftMultiBarrelFireport.CopyImitators(this._player.PlayerBones.WeaponRoot);
			this._player.PlayerBones.RightMultiBarrelFireport.CopyImitators(this._player.PlayerBones.WeaponRoot);
			this.EnableBoneImitation(this.IsActive);
		}

		// Token: 0x06008CFB RID: 36091 RVA: 0x004A18C0 File Offset: 0x0049FAC0
		public virtual void InitAfterPlayerInit()
		{
			this._player.MovementContext.OnTiltChanged += this.OnTiltChanged;
			this._player.MovementContext.StationaryTiltChanged += this.OnTiltChanged;
			this._player.MovementContext.OnStepChanged += this.method_2;
		}

		// Token: 0x06008CFC RID: 36092 RVA: 0x004A1924 File Offset: 0x0049FB24
		public override void OnDestroy()
		{
			base.OnDestroy();
			if (this._characterController != null)
			{
				this._characterController.OnHeightChanged -= this.OnCharacterControllerHeightChanged;
			}
			if (this._player != null)
			{
				this._player.MovementContext.OnTiltChanged -= this.OnTiltChanged;
				this._player.MovementContext.OnStepChanged -= this.method_2;
				this._player.MovementContext.StationaryTiltChanged -= this.OnTiltChanged;
			}
		}

		// Token: 0x06008CFD RID: 36093 RVA: 0x001D67F9 File Offset: 0x001D49F9
		public void EnableBoneImitation(bool useImitation)
		{
			this._player.PlayerBones.EnableBoneImitation(useImitation);
		}

		// Token: 0x06008CFE RID: 36094 RVA: 0x001D680C File Offset: 0x001D4A0C
		public Vector3 NotImplementedPosition()
		{
			GClass812.LogError("Not Implemented in Spirit");
			return Vector3.zero;
		}

		// Token: 0x06008CFF RID: 36095 RVA: 0x001D681D File Offset: 0x001D4A1D
		public Quaternion NotImplementedRotation()
		{
			GClass812.LogError("Not Implemented in Spirit");
			return Quaternion.identity;
		}

		// Token: 0x06008D00 RID: 36096 RVA: 0x004A19B8 File Offset: 0x0049FBB8
		public void InitBodyAnimator(AnimatorUpdateMode updateMode, bool useFastAnimator)
		{
			if (useFastAnimator && this._isBodyAnimatorUpdating)
			{
				ResourceKey key = this._player.UsedSimplifiedSkeleton ? ResourceKeyManagerAbstractClass.ZOMBIE_FAST_ANIMATOR_CONTROLLER : ResourceKeyManagerAbstractClass.PLAYER_FAST_ANIMATOR_CONTROLLER;
				FastAnimatorControllerClass fastAnimatorController = GClass1346.Deserialize(Singleton<IEasyAssets>.Instance.GetAsset(key).bytes);
				this.ianimator_0 = GClass1445.CreateAnimator(fastAnimatorController, this.RootMotionTable._loadedNodes, this._bodyTransform, null);
				this.ianimator_0.updateMode = updateMode;
				this._updateFastAnimator = true;
				return;
			}
			if (this.BodyAnimator.runtimeAnimatorController == null)
			{
				this.method_1();
				this.BodyAnimator.updateMode = updateMode;
			}
		}

		// Token: 0x06008D01 RID: 36097 RVA: 0x004A1A58 File Offset: 0x0049FC58
		public void method_1()
		{
			if (this._player.Profile.Side != EPlayerSide.Savage)
			{
				this.BodyAnimator.runtimeAnimatorController = Singleton<IEasyAssets>.Instance.GetAsset(ResourceKeyManagerAbstractClass.PLAYER_DEFAULT_ANIMATOR_CONTROLLER_SPIRIT);
				return;
			}
			if (this._player.Profile.Info.Settings.Role == WildSpawnType.bossBoar)
			{
				this.BodyAnimator.runtimeAnimatorController = Singleton<IEasyAssets>.Instance.GetAsset(ResourceKeyManagerAbstractClass.BOSS_KABAN_ANIMATOR_CONTROLLER_SPIRIT);
				return;
			}
			ResourceKey key = this._player.UsedSimplifiedSkeleton ? ResourceKeyManagerAbstractClass.ZOMBIE_ANIMATOR_CONTROLLER_SPIRIT : ResourceKeyManagerAbstractClass.PLAYER_DEFAULT_ANIMATOR_CONTROLLER_SPIRIT;
			this.BodyAnimator.runtimeAnimatorController = Singleton<IEasyAssets>.Instance.GetAsset(key);
		}

		// Token: 0x06008D02 RID: 36098 RVA: 0x004A1AFC File Offset: 0x0049FCFC
		public void InitArmsAnimator(IAnimator animator, RuntimeAnimatorController animatorController, IAnimator animatorRoleModel, bool isAnimatorEnabled)
		{
			this.ArmsAnimator = animator;
			this.ArmsAnimator.runtimeAnimatorController = animatorController;
			this.ArmsAnimator.avatar = animatorRoleModel.avatar;
			this.ArmsAnimator.updateMode = animatorRoleModel.updateMode;
			this.ArmsAnimator.enabled = isAnimatorEnabled;
		}

		// Token: 0x06008D03 RID: 36099 RVA: 0x004A1B4C File Offset: 0x0049FD4C
		public FootprintStruct CreateFootprint()
		{
			return FootprintStruct.Create(this.BodyAnimatorWrapper, this.ArmsAnimator, this._characterController, this._bodyTransform.localPosition, this._bodyTransform.localRotation, this._animatedTransform.localPosition, this._animatedTransform.localRotation, this.LookRotation, this.PreviousLookRotation);
		}

		// Token: 0x06008D04 RID: 36100
		public abstract void PlayerSync();

		// Token: 0x06008D05 RID: 36101 RVA: 0x001D682E File Offset: 0x001D4A2E
		public void PlayerSync(FootprintStruct footprint, bool updateAnimator = true)
		{
			if (this.bool_5)
			{
				return;
			}
			this.bool_5 = true;
			this.PlayerBodySync(footprint, updateAnimator);
			this.PlayerArmsSync(footprint, updateAnimator);
			EFTPhysicsClass.SyncTransforms();
		}

		// Token: 0x06008D06 RID: 36102 RVA: 0x004A1BA8 File Offset: 0x0049FDA8
		public void PlayerBodySync(FootprintStruct footprint, bool updateAnimator = true)
		{
			if (updateAnimator)
			{
				this.TranslateAnimatorState(this._player._animators[0], this.BodyAnimatorWrapper);
				this.SyncAnimators(this._player._animators[0], footprint.bodyAnimator);
			}
			this._player._characterController.CopyFields(footprint.characterController);
			this._player.PlayerBones.BodyTransform.Original.localPosition = footprint.position;
			this._player.PlayerBones.BodyTransform.Original.localRotation = footprint.rotation;
			this._player.PlayerBones.AnimatedTransform.Original.localPosition = footprint.animatedPosition;
			this._player.PlayerBones.AnimatedTransform.Original.localRotation = footprint.animatedRotation;
		}

		// Token: 0x06008D07 RID: 36103 RVA: 0x004A1C80 File Offset: 0x0049FE80
		public void PlayerArmsSync(FootprintStruct footprint, bool updateAnimator = true)
		{
			if (updateAnimator)
			{
				this.TranslateAnimatorState(this._player._animators[1], this.ArmsAnimator);
				this.SyncAnimators(this._player._animators[1], footprint.armsAnimator);
			}
			this._player.MovementContext.SetDirectlyLookRotations(footprint.lookRotation, footprint.previousLookRotation);
			this._player.MouseLook(true);
		}

		// Token: 0x06008D08 RID: 36104 RVA: 0x004A1CEC File Offset: 0x0049FEEC
		public void SyncAnimators(IAnimator animatorRecipient, GStruct256 footprint)
		{
			if (animatorRecipient == null)
			{
				Debug.LogError("animatorRecipient is null");
				return;
			}
			if (animatorRecipient.layerCount > footprint.layersFootprint.Length)
			{
				Debug.LogErrorFormat("animatorRecipient.layerCount > footprint.layersFootprint.Length | Animator: {0}", new object[]
				{
					animatorRecipient.name
				});
				return;
			}
			for (int i = 0; i < animatorRecipient.layerCount; i++)
			{
				GStruct257 gstruct = footprint.layersFootprint[i];
				animatorRecipient.Play(gstruct.shortNameHash, i, gstruct.normalizedTime);
			}
			AnimatorUpdateMode updateMode = animatorRecipient.updateMode;
			animatorRecipient.updateMode = AnimatorUpdateMode.Normal;
			animatorRecipient.Update(0f);
			Physics.SyncTransforms();
			animatorRecipient.updateMode = updateMode;
		}

		// Token: 0x06008D09 RID: 36105 RVA: 0x001D6855 File Offset: 0x001D4A55
		public void OnCharacterControllerHeightChanged(float value)
		{
			this.ChangePose();
		}

		// Token: 0x06008D0A RID: 36106 RVA: 0x001D685D File Offset: 0x001D4A5D
		public void OnTiltChanged(float value)
		{
			this.ChangePose();
		}

		// Token: 0x06008D0B RID: 36107 RVA: 0x001D6865 File Offset: 0x001D4A65
		public void method_2(int before, int after)
		{
			this.ChangePose();
		}

		// Token: 0x06008D0C RID: 36108 RVA: 0x004A1D88 File Offset: 0x0049FF88
		public void ChangePose()
		{
			float height = this._characterController.height;
			PlayerSpiritBones.PoseType pose = PlayerSpiritBones.PoseType.Stand;
			if (height <= 0.3f)
			{
				pose = PlayerSpiritBones.PoseType.Prone;
			}
			else if (1.2f <= height && height < 1.4000001f)
			{
				pose = PlayerSpiritBones.PoseType.Crouch;
			}
			else if (height >= 1.4000001f)
			{
				pose = PlayerSpiritBones.PoseType.Stand;
			}
			if (this._player.MovementContext != null)
			{
				if (this._player.MovementContext.PlayerAnimatorGetIsVaulting())
				{
					return;
				}
				float num = (float)this._player.MovementContext.Step;
				float tilt = this._player.MovementContext.Tilt;
				if (!Mathf.Approximately(num, 0f))
				{
					switch (pose)
					{
					case PlayerSpiritBones.PoseType.Stand:
						if (num < 0f)
						{
							pose = PlayerSpiritBones.PoseType.SideStepLeft;
						}
						else if (num > 0f)
						{
							pose = PlayerSpiritBones.PoseType.SideStepRight;
						}
						break;
					case PlayerSpiritBones.PoseType.Crouch:
						if (num < 0f)
						{
							pose = PlayerSpiritBones.PoseType.CrouchSideStepLeft;
						}
						else if (num > 0f)
						{
							pose = PlayerSpiritBones.PoseType.CrouchSideStepRight;
						}
						break;
					case PlayerSpiritBones.PoseType.Prone:
						if (num < 0f)
						{
							pose = PlayerSpiritBones.PoseType.ProneSideStepLeft;
						}
						else if (num > 0f)
						{
							pose = PlayerSpiritBones.PoseType.ProneSideStepRight;
						}
						break;
					}
				}
				else
				{
					switch (pose)
					{
					case PlayerSpiritBones.PoseType.Stand:
						if (tilt <= -5f)
						{
							pose = PlayerSpiritBones.PoseType.TiltLeft;
						}
						else if (tilt >= 5f)
						{
							pose = PlayerSpiritBones.PoseType.TiltRight;
						}
						break;
					case PlayerSpiritBones.PoseType.Crouch:
						if (tilt <= -5f)
						{
							pose = PlayerSpiritBones.PoseType.CrouchTiltLeft;
						}
						else if (tilt >= 5f)
						{
							pose = PlayerSpiritBones.PoseType.CrouchTiltRight;
						}
						break;
					case PlayerSpiritBones.PoseType.Prone:
						if (tilt <= -5f)
						{
							pose = PlayerSpiritBones.PoseType.ProneTiltLeft;
						}
						else if (tilt >= 5f)
						{
							pose = PlayerSpiritBones.PoseType.ProneTiltRight;
						}
						break;
					}
				}
			}
			this.Bones.SetPose(pose);
			this.bool_4 = true;
		}

		// Token: 0x06008D0D RID: 36109 RVA: 0x004A1F04 File Offset: 0x004A0104
		public void Update()
		{
			if (this.bool_4)
			{
				this.bool_4 = false;
				this.PlayerSpiritAura.UpdateBounds(this.Bones.GetLocalBounds());
			}
			if (this._player != null && this._player.HandsController != null)
			{
				this.Bones.SetAimingState(this._player.HandsController.IsAiming);
			}
		}

		// Token: 0x06008D0E RID: 36110 RVA: 0x001D686D File Offset: 0x001D4A6D
		public void FixedUpdate()
		{
			this.bool_5 = false;
		}

		// Token: 0x06008D0F RID: 36111 RVA: 0x001D6876 File Offset: 0x001D4A76
		public void Die()
		{
			if (this.IsActive)
			{
				this.PlayerSync();
				this.SetActive(false);
			}
			this._bodyTransform.gameObject.SetActive(false);
			base.enabled = false;
		}

		// Token: 0x06008D10 RID: 36112 RVA: 0x001D68A5 File Offset: 0x001D4AA5
		public void SetActive(bool active)
		{
			this._isActive = active;
			this.EnableBoneImitation(this.IsActive);
			if (this.IsActive)
			{
				this._player.EnabledAnimators = (Player.EAnimatorMask.Thirdperson | Player.EAnimatorMask.Arms);
				return;
			}
			this._player.EnabledAnimators = (Player.EAnimatorMask.Thirdperson | Player.EAnimatorMask.Arms | Player.EAnimatorMask.Procedural | Player.EAnimatorMask.FBBIK | Player.EAnimatorMask.IK);
		}

		// Token: 0x06008D11 RID: 36113 RVA: 0x004A1F74 File Offset: 0x004A0174
		public virtual void TranslateAnimatorState(IAnimator animatorRecipient, IAnimator animatorDonor)
		{
			for (int i = 0; i < animatorRecipient.parameterCount; i++)
			{
				AnimatorParameterInfo parameter = animatorRecipient.GetParameter(i);
				if (!animatorRecipient.IsParameterControlledByCurve(parameter.nameHash))
				{
					switch (parameter.type)
					{
					case AnimatorControllerParameterType.Float:
						animatorRecipient.SetFloat(parameter.nameHash, animatorDonor.GetFloat(parameter.nameHash));
						break;
					case AnimatorControllerParameterType.Int:
						animatorRecipient.SetInteger(parameter.nameHash, animatorDonor.GetInteger(parameter.nameHash));
						break;
					case AnimatorControllerParameterType.Bool:
						animatorRecipient.SetBool(parameter.nameHash, animatorDonor.GetBool(parameter.nameHash));
						break;
					}
				}
			}
			for (int j = 0; j < animatorRecipient.layerCount; j++)
			{
				AnimatorStateInfoWrapper animatorStateInfoWrapper = animatorDonor.IsInTransition(j) ? animatorDonor.GetNextAnimatorStateInfo(j) : animatorDonor.GetCurrentAnimatorStateInfo(j);
				animatorRecipient.Play(animatorStateInfoWrapper.shortNameHash, j, animatorStateInfoWrapper.normalizedTime);
			}
		}

		// Token: 0x06008D12 RID: 36114 RVA: 0x001D68DC File Offset: 0x001D4ADC
		public Transform GetActiveTransform()
		{
			if (this.IsActive)
			{
				return this._bodyTransform;
			}
			return this._player.PlayerBones.BodyTransform.Original;
		}

		// Token: 0x06008D13 RID: 36115 RVA: 0x001D6902 File Offset: 0x001D4B02
		public void SwitchToDisconnectedMode()
		{
			if (this.bool_3)
			{
				return;
			}
			this.bool_3 = true;
			if (this.mode_1 == null)
			{
				return;
			}
			this.method_3(this.mode_1);
		}

		// Token: 0x06008D14 RID: 36116 RVA: 0x001D6929 File Offset: 0x001D4B29
		public void SwitchToNormalMode()
		{
			if (!this.bool_3)
			{
				return;
			}
			this.bool_3 = false;
			if (this.mode_1 == null)
			{
				return;
			}
			this.method_3(this.mode_0);
		}

		// Token: 0x06008D15 RID: 36117 RVA: 0x004A205C File Offset: 0x004A025C
		public void method_3(CharacterControllerSpawner.Mode characterControllerMode)
		{
			ICharacterController characterController = this._characterController;
			this._characterController = this._characterControllerSpawner.Spawn(characterControllerMode, this._player, (this._characterControllerSpawner.CapsuleCollider != null) ? this._characterControllerSpawner.CapsuleCollider.gameObject : this._characterControllerSpawner.gameObject, true, false);
			if (this._characterControllerSpawner.TriggerColliderSearcher != null)
			{
				this._characterControllerSpawner.TriggerColliderSearcher.ConnectToCharacterController(this._characterController);
				this._characterControllerSpawner.TriggerColliderSearcher.IsEnabled = true;
			}
			this._characterController.OnHeightChanged -= this.OnCharacterControllerHeightChanged;
			this._characterController.OnHeightChanged += this.OnCharacterControllerHeightChanged;
			if (characterController != null)
			{
				this._characterController.CopyFields(characterController);
			}
		}

		// Token: 0x06008D16 RID: 36118 RVA: 0x001D6950 File Offset: 0x001D4B50
		public PlayerSpiritBase()
		{
		}

		// Token: 0x06008D18 RID: 36120 RVA: 0x001D6979 File Offset: 0x001D4B79
		[CompilerGenerated]
		public Vector3 method_4()
		{
			return this._bodyTransform.position;
		}

		// Token: 0x06008D19 RID: 36121 RVA: 0x001D6986 File Offset: 0x001D4B86
		[CompilerGenerated]
		public void method_5(Vector3 value)
		{
			this._bodyTransform.position = value;
		}

		// Token: 0x06008D1A RID: 36122 RVA: 0x001D6994 File Offset: 0x001D4B94
		[CompilerGenerated]
		public Quaternion method_6()
		{
			return this._bodyTransform.rotation;
		}

		// Token: 0x06008D1B RID: 36123 RVA: 0x001D69A1 File Offset: 0x001D4BA1
		[CompilerGenerated]
		public void method_7(Quaternion value)
		{
			this._bodyTransform.rotation = value;
		}

		// Token: 0x06008D1C RID: 36124 RVA: 0x001D69AF File Offset: 0x001D4BAF
		[CompilerGenerated]
		public void method_8(Vector3 pos, Quaternion rot)
		{
			this._bodyTransform.SetPositionAndRotation(pos, rot);
		}

		// Token: 0x06008D1D RID: 36125 RVA: 0x001D69BE File Offset: 0x001D4BBE
		[CompilerGenerated]
		public Vector3 method_9()
		{
			return this._bodyTransform.localPosition;
		}

		// Token: 0x06008D1E RID: 36126 RVA: 0x001D69CB File Offset: 0x001D4BCB
		[CompilerGenerated]
		public void method_10(Vector3 value)
		{
			this._bodyTransform.localPosition = value;
		}

		// Token: 0x06008D1F RID: 36127 RVA: 0x001D69D9 File Offset: 0x001D4BD9
		[CompilerGenerated]
		public Quaternion method_11()
		{
			return this._bodyTransform.localRotation;
		}

		// Token: 0x06008D20 RID: 36128 RVA: 0x001D69E6 File Offset: 0x001D4BE6
		[CompilerGenerated]
		public void method_12(Quaternion value)
		{
			this._bodyTransform.localRotation = value;
		}

		// Token: 0x06008D21 RID: 36129 RVA: 0x001D69F4 File Offset: 0x001D4BF4
		[CompilerGenerated]
		public Vector3 method_13()
		{
			return this._bodyTransform.forward;
		}

		// Token: 0x06008D22 RID: 36130 RVA: 0x001D6A01 File Offset: 0x001D4C01
		[CompilerGenerated]
		public Vector3 method_14()
		{
			return this._bodyTransform.up;
		}

		// Token: 0x06008D23 RID: 36131 RVA: 0x001D6A0E File Offset: 0x001D4C0E
		[CompilerGenerated]
		public Vector3 method_15()
		{
			return this._bodyTransform.right;
		}

		// Token: 0x06008D24 RID: 36132 RVA: 0x001D6A1B File Offset: 0x001D4C1B
		[CompilerGenerated]
		public Vector3 method_16()
		{
			return this._bodyTransform.eulerAngles;
		}

		// Token: 0x06008D25 RID: 36133 RVA: 0x001D6A28 File Offset: 0x001D4C28
		[CompilerGenerated]
		public Vector3 method_17(Vector3 value)
		{
			return this._bodyTransform.TransformPoint(value);
		}

		// Token: 0x06008D26 RID: 36134 RVA: 0x001D6A36 File Offset: 0x001D4C36
		[CompilerGenerated]
		public Vector3 method_18(Vector3 value)
		{
			return this._bodyTransform.InverseTransformPoint(value);
		}

		// Token: 0x06008D27 RID: 36135 RVA: 0x001D6A44 File Offset: 0x001D4C44
		[CompilerGenerated]
		public Vector3 method_19(Vector3 value)
		{
			return this._bodyTransform.TransformVector(value);
		}

		// Token: 0x06008D28 RID: 36136 RVA: 0x001D6A52 File Offset: 0x001D4C52
		[CompilerGenerated]
		public Vector3 method_20(Vector3 value)
		{
			return this._bodyTransform.InverseTransformVector(value);
		}

		// Token: 0x06008D29 RID: 36137 RVA: 0x001D6A60 File Offset: 0x001D4C60
		[CompilerGenerated]
		public void method_21(Vector3 v1, Vector3 v2)
		{
			this._bodyTransform.LookAt(v1, v2);
		}

		// Token: 0x06008D2A RID: 36138 RVA: 0x001D6A6F File Offset: 0x001D4C6F
		[CompilerGenerated]
		public Vector3 method_22()
		{
			return this._animatedTransform.position;
		}

		// Token: 0x06008D2B RID: 36139 RVA: 0x001D6A7C File Offset: 0x001D4C7C
		[CompilerGenerated]
		public void method_23(Vector3 value)
		{
			this._animatedTransform.position = value;
		}

		// Token: 0x06008D2C RID: 36140 RVA: 0x001D6A8A File Offset: 0x001D4C8A
		[CompilerGenerated]
		public Quaternion method_24()
		{
			return this._animatedTransform.rotation;
		}

		// Token: 0x06008D2D RID: 36141 RVA: 0x001D6A97 File Offset: 0x001D4C97
		[CompilerGenerated]
		public void method_25(Quaternion value)
		{
			this._animatedTransform.rotation = value;
		}

		// Token: 0x06008D2E RID: 36142 RVA: 0x001D6AA5 File Offset: 0x001D4CA5
		[CompilerGenerated]
		public void method_26(Vector3 pos, Quaternion rot)
		{
			this._animatedTransform.SetPositionAndRotation(pos, rot);
		}

		// Token: 0x06008D2F RID: 36143 RVA: 0x001D6AB4 File Offset: 0x001D4CB4
		[CompilerGenerated]
		public Vector3 method_27()
		{
			return this._animatedTransform.localPosition;
		}

		// Token: 0x06008D30 RID: 36144 RVA: 0x001D6AC1 File Offset: 0x001D4CC1
		[CompilerGenerated]
		public void method_28(Vector3 value)
		{
			this._animatedTransform.localPosition = value;
		}

		// Token: 0x06008D31 RID: 36145 RVA: 0x001D6ACF File Offset: 0x001D4CCF
		[CompilerGenerated]
		public Quaternion method_29()
		{
			return this._animatedTransform.localRotation;
		}

		// Token: 0x06008D32 RID: 36146 RVA: 0x001D6ADC File Offset: 0x001D4CDC
		[CompilerGenerated]
		public void method_30(Quaternion value)
		{
			this._animatedTransform.localRotation = value;
		}

		// Token: 0x06008D33 RID: 36147 RVA: 0x001D6AEA File Offset: 0x001D4CEA
		[CompilerGenerated]
		public Vector3 method_31()
		{
			return this._animatedTransform.forward;
		}

		// Token: 0x06008D34 RID: 36148 RVA: 0x001D6AF7 File Offset: 0x001D4CF7
		[CompilerGenerated]
		public Vector3 method_32()
		{
			return this._animatedTransform.up;
		}

		// Token: 0x06008D35 RID: 36149 RVA: 0x001D6B04 File Offset: 0x001D4D04
		[CompilerGenerated]
		public Vector3 method_33()
		{
			return this._animatedTransform.right;
		}

		// Token: 0x06008D36 RID: 36150 RVA: 0x001D6B11 File Offset: 0x001D4D11
		[CompilerGenerated]
		public Vector3 method_34()
		{
			return this._animatedTransform.eulerAngles;
		}

		// Token: 0x06008D37 RID: 36151 RVA: 0x001D6B1E File Offset: 0x001D4D1E
		[CompilerGenerated]
		public Vector3 method_35(Vector3 value)
		{
			return this._animatedTransform.TransformPoint(value);
		}

		// Token: 0x06008D38 RID: 36152 RVA: 0x001D6B2C File Offset: 0x001D4D2C
		[CompilerGenerated]
		public Vector3 method_36(Vector3 value)
		{
			return this._animatedTransform.InverseTransformPoint(value);
		}

		// Token: 0x06008D39 RID: 36153 RVA: 0x001D6B3A File Offset: 0x001D4D3A
		[CompilerGenerated]
		public Vector3 method_37(Vector3 value)
		{
			return this._animatedTransform.TransformVector(value);
		}

		// Token: 0x06008D3A RID: 36154 RVA: 0x001D6B48 File Offset: 0x001D4D48
		[CompilerGenerated]
		public Vector3 method_38(Vector3 value)
		{
			return this._animatedTransform.InverseTransformVector(value);
		}

		// Token: 0x06008D3B RID: 36155 RVA: 0x001D6B56 File Offset: 0x001D4D56
		[CompilerGenerated]
		public void method_39(Vector3 v1, Vector3 v2)
		{
			this._animatedTransform.LookAt(v1, v2);
		}

		// Token: 0x06008D3C RID: 36156 RVA: 0x004A2134 File Offset: 0x004A0334
		[CompilerGenerated]
		public Vector3 method_40()
		{
			Vector3 position = this._player.PlayerBones.LeftShoulder.position;
			Vector3 position2 = this._player.PlayerBones.RightShoulder.position;
			return (position + position2) / 2f;
		}

		// Token: 0x06008D3D RID: 36157 RVA: 0x001D6B65 File Offset: 0x001D4D65
		[CompilerGenerated]
		public Quaternion method_41()
		{
			return Quaternion.FromToRotation(Vector3.forward, this._player.LookDirection);
		}

		// Token: 0x06008D3E RID: 36158 RVA: 0x001D6B7C File Offset: 0x001D4D7C
		[CompilerGenerated]
		public Vector3 method_42()
		{
			return this.NotImplementedPosition();
		}

		// Token: 0x06008D3F RID: 36159 RVA: 0x001D6B84 File Offset: 0x001D4D84
		[CompilerGenerated]
		public void method_43(Vector3 value)
		{
			this.NotImplementedPosition();
		}

		// Token: 0x06008D40 RID: 36160 RVA: 0x001D6B8D File Offset: 0x001D4D8D
		[CompilerGenerated]
		public Quaternion method_44()
		{
			return this.NotImplementedRotation();
		}

		// Token: 0x06008D41 RID: 36161 RVA: 0x001D6B95 File Offset: 0x001D4D95
		[CompilerGenerated]
		public void method_45(Quaternion value)
		{
			this.NotImplementedRotation();
		}

		// Token: 0x06008D42 RID: 36162 RVA: 0x004A217C File Offset: 0x004A037C
		[CompilerGenerated]
		public Vector3 method_46()
		{
			return Vector3.Cross(Vector3.right, this._player.LookDirection).normalized;
		}

		// Token: 0x06008D43 RID: 36163 RVA: 0x001D6B9E File Offset: 0x001D4D9E
		[CompilerGenerated]
		public Vector3 method_47()
		{
			return -this._player.LookDirection;
		}

		// Token: 0x06008D44 RID: 36164 RVA: 0x004A21A8 File Offset: 0x004A03A8
		[CompilerGenerated]
		public Vector3 method_48()
		{
			return Vector3.Cross(Vector3.up, this._player.LookDirection).normalized;
		}

		// Token: 0x06008D45 RID: 36165 RVA: 0x001D6BB0 File Offset: 0x001D4DB0
		[CompilerGenerated]
		public Vector3 method_49(Vector3 value)
		{
			return this.NotImplementedPosition();
		}

		// Token: 0x06008D46 RID: 36166 RVA: 0x001D6BB8 File Offset: 0x001D4DB8
		[CompilerGenerated]
		public Vector3 method_50(Vector3 value)
		{
			return this.NotImplementedPosition();
		}

		// Token: 0x06008D47 RID: 36167 RVA: 0x001D6BC0 File Offset: 0x001D4DC0
		[CompilerGenerated]
		public Vector3 method_51(Vector3 value)
		{
			return this.NotImplementedPosition();
		}

		// Token: 0x06008D48 RID: 36168 RVA: 0x001D6BC8 File Offset: 0x001D4DC8
		[CompilerGenerated]
		public Vector3 method_52(Vector3 value)
		{
			return this.NotImplementedPosition();
		}

		// Token: 0x06008D49 RID: 36169 RVA: 0x001D6BD0 File Offset: 0x001D4DD0
		[CompilerGenerated]
		public void method_53(Vector3 v1, Vector3 v2)
		{
			this.NotImplementedRotation();
		}

		// Token: 0x04007451 RID: 29777
		public Animator BodyAnimator;

		// Token: 0x04007452 RID: 29778
		private IAnimator ianimator_0;

		// Token: 0x04007453 RID: 29779
		[HideInInspector]
		public IAnimator ArmsAnimator;

		// Token: 0x04007454 RID: 29780
		[SerializeField]
		protected Transform _bodyTransform;

		// Token: 0x04007455 RID: 29781
		[SerializeField]
		protected Transform _animatedTransform;

		// Token: 0x04007456 RID: 29782
		[SerializeField]
		protected RootMotionBlendTable RootMotionTable;

		// Token: 0x04007457 RID: 29783
		[HideInInspector]
		public Vector2 LookRotation;

		// Token: 0x04007458 RID: 29784
		[HideInInspector]
		public Vector2 PreviousLookRotation;

		// Token: 0x04007459 RID: 29785
		[SerializeField]
		protected CharacterControllerSpawner _characterControllerSpawner;

		// Token: 0x0400745A RID: 29786
		protected ICharacterController _characterController;

		// Token: 0x0400745B RID: 29787
		[SerializeField]
		public PlayerSpiritAura PlayerSpiritAura;

		// Token: 0x0400745C RID: 29788
		public NavMeshAgent NavMeshAgent;

		// Token: 0x0400745D RID: 29789
		public PlayerSpiritBones Bones;

		// Token: 0x0400745E RID: 29790
		protected float _armsLength = 0.35f;

		// Token: 0x0400745F RID: 29791
		public const int FOOTPRINTS_POOL_LENGTH = 300;

		// Token: 0x04007460 RID: 29792
		public static int PLAYER_FOOTPRINTS_HISTORY_LENGTH = 300;

		// Token: 0x04007461 RID: 29793
		public static int BOT_FOOTPRINTS_HISTORY_LENGTH = 300;

		// Token: 0x04007462 RID: 29794
		[HideInInspector]
		public Player _player;

		// Token: 0x04007463 RID: 29795
		protected bool _isActive;

		// Token: 0x04007464 RID: 29796
		protected bool _isBodyAnimatorUpdating;

		// Token: 0x04007465 RID: 29797
		protected bool _updateFastAnimator;

		// Token: 0x04007466 RID: 29798
		private CharacterControllerSpawner.Mode mode_0;

		// Token: 0x04007467 RID: 29799
		private CharacterControllerSpawner.Mode mode_1;

		// Token: 0x04007468 RID: 29800
		private bool bool_3;

		// Token: 0x04007469 RID: 29801
		private bool bool_4;

		// Token: 0x0400746A RID: 29802
		private bool bool_5;

		// Token: 0x02002A2A RID: 10794
		[CompilerGenerated]
		[Serializable]
		public class Class1405
		{
			// Token: 0x060128D2 RID: 75986 RVA: 0x00241CE9 File Offset: 0x0023FEE9
			public void method_0(Vector3 value)
			{
			}

			// Token: 0x060128D3 RID: 75987 RVA: 0x00241CEB File Offset: 0x0023FEEB
			public void method_1(Quaternion value)
			{
			}

			// Token: 0x060128D4 RID: 75988 RVA: 0x00241CED File Offset: 0x0023FEED
			public void method_2(Vector3 pos, Quaternion rot)
			{
			}

			// Token: 0x0400EFCA RID: 61386
			public static readonly PlayerSpiritBase.Class1405 class1405_0 = new PlayerSpiritBase.Class1405();

			// Token: 0x0400EFCB RID: 61387
			public static Action<Vector3> action_0;

			// Token: 0x0400EFCC RID: 61388
			public static Action<Quaternion> action_1;

			// Token: 0x0400EFCD RID: 61389
			public static Action<Vector3, Quaternion> action_2;
		}
	}
}
