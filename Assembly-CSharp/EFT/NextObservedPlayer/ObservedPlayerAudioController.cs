using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using AnimationEventSystem;
using Audio.SpatialSystem;
using Comfort.Common;
using CommonAssets.Scripts.Audio;
using EFT.EnvironmentEffect;
using EFT.InventoryLogic;
using EFT.UI;
using EFT.Vaulting;
using UnityEngine;
using UnityEngine.Audio;

namespace EFT.NextObservedPlayer
{
	// Token: 0x0200178C RID: 6028
	public class ObservedPlayerAudioController : MonoBehaviour
	{
		// Token: 0x17001E25 RID: 7717
		// (get) Token: 0x0600BD7A RID: 48506 RVA: 0x001F58D8 File Offset: 0x001F3AD8
		// (set) Token: 0x0600BD7B RID: 48507 RVA: 0x001F58E0 File Offset: 0x001F3AE0
		public EnvironmentType Environment { get; set; }

		// Token: 0x17001E26 RID: 7718
		// (get) Token: 0x0600BD7C RID: 48508 RVA: 0x001F58E9 File Offset: 0x001F3AE9
		// (set) Token: 0x0600BD7D RID: 48509 RVA: 0x001F58F1 File Offset: 0x001F3AF1
		public BaseSoundPlayer.SoundElement PropIn { get; set; }

		// Token: 0x17001E27 RID: 7719
		// (get) Token: 0x0600BD7E RID: 48510 RVA: 0x001F58FA File Offset: 0x001F3AFA
		// (set) Token: 0x0600BD7F RID: 48511 RVA: 0x001F5902 File Offset: 0x001F3B02
		public BaseSoundPlayer.SoundElement PropOut { get; set; }

		// Token: 0x140002F6 RID: 758
		// (add) Token: 0x0600BD80 RID: 48512 RVA: 0x00531E38 File Offset: 0x00530038
		// (remove) Token: 0x0600BD81 RID: 48513 RVA: 0x00531E70 File Offset: 0x00530070
		public event Action<EPhraseTrigger, int> PhraseSituation
		{
			[CompilerGenerated]
			add
			{
				Action<EPhraseTrigger, int> action = this.action_0;
				Action<EPhraseTrigger, int> action2;
				do
				{
					action2 = action;
					Action<EPhraseTrigger, int> value2 = (Action<EPhraseTrigger, int>)Delegate.Combine(action2, value);
					action = Interlocked.CompareExchange<Action<EPhraseTrigger, int>>(ref this.action_0, value2, action2);
				}
				while (action != action2);
			}
			[CompilerGenerated]
			remove
			{
				Action<EPhraseTrigger, int> action = this.action_0;
				Action<EPhraseTrigger, int> action2;
				do
				{
					action2 = action;
					Action<EPhraseTrigger, int> value2 = (Action<EPhraseTrigger, int>)Delegate.Remove(action2, value);
					action = Interlocked.CompareExchange<Action<EPhraseTrigger, int>>(ref this.action_0, value2, action2);
				}
				while (action != action2);
			}
		}

		// Token: 0x17001E28 RID: 7720
		// (get) Token: 0x0600BD82 RID: 48514 RVA: 0x001F590B File Offset: 0x001F3B0B
		public float Single_0
		{
			get
			{
				if (this.EPlayerState_0 != EPlayerState.Sprint)
				{
					return 1f;
				}
				return 0.6f;
			}
		}

		// Token: 0x17001E29 RID: 7721
		// (get) Token: 0x0600BD83 RID: 48515 RVA: 0x001F5921 File Offset: 0x001F3B21
		public float Single_1
		{
			get
			{
				return 1f + this.float_25 - this.float_34;
			}
		}

		// Token: 0x17001E2A RID: 7722
		// (get) Token: 0x0600BD84 RID: 48516 RVA: 0x001F5936 File Offset: 0x001F3B36
		public float Single_2
		{
			get
			{
				return Time.time - this.float_21;
			}
		}

		// Token: 0x17001E2B RID: 7723
		// (get) Token: 0x0600BD85 RID: 48517 RVA: 0x001F5944 File Offset: 0x001F3B44
		public float Single_3
		{
			get
			{
				return Mathf.Max(1f, Singleton<BetterAudio>.Instance.ProtagonistHearing + 1f) * this.float_24;
			}
		}

		// Token: 0x17001E2C RID: 7724
		// (get) Token: 0x0600BD86 RID: 48518 RVA: 0x001F5967 File Offset: 0x001F3B67
		public bool Boolean_0
		{
			get
			{
				return !this.observedPlayerView_0.IsVisible;
			}
		}

		// Token: 0x17001E2D RID: 7725
		// (get) Token: 0x0600BD87 RID: 48519 RVA: 0x001F5977 File Offset: 0x001F3B77
		public float Single_4
		{
			get
			{
				if (this.Boolean_0)
				{
					return this.gclass2982_0.FootStepSign;
				}
				return this.Single_5;
			}
		}

		// Token: 0x17001E2E RID: 7726
		// (get) Token: 0x0600BD88 RID: 48520 RVA: 0x001F5993 File Offset: 0x001F3B93
		public float Single_5
		{
			get
			{
				return Mathf.Sign(this.observedPlayerView_0.BodyAnimator.GetFloat(this.int_1));
			}
		}

		// Token: 0x17001E2F RID: 7727
		// (get) Token: 0x0600BD89 RID: 48521 RVA: 0x001F59B0 File Offset: 0x001F3BB0
		public float Single_6
		{
			get
			{
				if (this.bool_3)
				{
					this.float_23 = CameraClass.Instance.Distance(this.observedPlayerView_0.Transform.position);
					this.bool_3 = false;
				}
				return this.float_23;
			}
		}

		// Token: 0x17001E30 RID: 7728
		// (get) Token: 0x0600BD8A RID: 48522 RVA: 0x001F59E7 File Offset: 0x001F3BE7
		public GClass2981 GClass2981_0
		{
			get
			{
				return this.observedPlayerView_0.ObservedPlayerController.StateContext;
			}
		}

		// Token: 0x17001E31 RID: 7729
		// (get) Token: 0x0600BD8B RID: 48523 RVA: 0x001F59F9 File Offset: 0x001F3BF9
		// (set) Token: 0x0600BD8C RID: 48524 RVA: 0x001F5A16 File Offset: 0x001F3C16
		public BetterSource BetterSource_0
		{
			get
			{
				if (this.betterSource_1 == null)
				{
					this.method_39(false);
				}
				return this.betterSource_1;
			}
			set
			{
				this.betterSource_1 = value;
			}
		}

		// Token: 0x17001E32 RID: 7730
		// (get) Token: 0x0600BD8D RID: 48525 RVA: 0x001F5A1F File Offset: 0x001F3C1F
		public BetterSource BetterSource_1
		{
			get
			{
				return this.observedPlayerView_0.ObservedPlayerController.VoIPController.VoipEftSource;
			}
		}

		// Token: 0x17001E33 RID: 7731
		// (get) Token: 0x0600BD8E RID: 48526 RVA: 0x001F5A36 File Offset: 0x001F3C36
		public float Single_7
		{
			get
			{
				return 1f - this.observedPlayerView_0.ObservedPlayerController.InfoContainer.BotSoundCoef;
			}
		}

		// Token: 0x17001E34 RID: 7732
		// (get) Token: 0x0600BD8F RID: 48527 RVA: 0x001F5A53 File Offset: 0x001F3C53
		public EPlayerState EPlayerState_0
		{
			get
			{
				if (!this.Boolean_0)
				{
					return this.GClass2981_0.CurrentStateName;
				}
				return this.gclass2982_0.CurrentMovementState;
			}
		}

		// Token: 0x17001E35 RID: 7733
		// (get) Token: 0x0600BD90 RID: 48528 RVA: 0x001F5A74 File Offset: 0x001F3C74
		public EPlayerState EPlayerState_1
		{
			get
			{
				if (!this.Boolean_0)
				{
					return this.GClass2981_0.PreviousStateName;
				}
				return this.gclass2982_0.PrevMovementState;
			}
		}

		// Token: 0x0600BD91 RID: 48529 RVA: 0x00531EA8 File Offset: 0x005300A8
		public void Initialize(ObservedPlayerView observedPlayer)
		{
			this.method_0();
			this.observedPlayerView_0 = observedPlayer;
			this.Environment = EnvironmentManager.Instance.GetPlayerCurrentEnvironmentType(this.observedPlayerView_0.ProfileId);
			EnvironmentManager.Instance.OnPlayerEnvironmentChanged += this.method_67;
			this.layerMask_0 = LayerMaskClass.AudioControllerStepLayerMask;
			this.dictionary_0 = new Dictionary<BaseBallistic.ESurfaceSound, SurfaceSet>();
			this.sounds_0 = Singleton<IEasyAssets>.Instance.GetAsset("assets/content/audio/prefabs/movement/sounds.bundle", null);
			this.soundBank_0 = this.sounds_0.Gear;
			this.soundBank_1 = this.sounds_0.GearMedium;
			this.soundBank_2 = this.sounds_0.GearFast;
			this.soundBank_3 = this.sounds_0.BackpackDrop;
			this.audioClip_1 = this.sounds_0.FaceShieldOn;
			this.audioClip_2 = this.sounds_0.FaceShieldOff;
			this.audioClip_3 = this.sounds_0.NightVisionOn;
			this.audioClip_4 = this.sounds_0.NightVisionOff;
			this.audioClip_5 = this.sounds_0.ThermalVisionOn;
			this.audioClip_6 = this.sounds_0.ThermalVisionOff;
			this.audioClip_7 = this.sounds_0.SwitchHeadlights;
			this.audioClip_0 = this.sounds_0.FractureSound;
			this.int_1 = observedPlayer.BodyAnimator.StringToHash("FootStep");
			this.genericEventTranslator_0 = this.observedPlayerView_0.Transform.Original.GetChild(0).gameObject.AddComponent<GenericEventTranslator>();
			GenericEventTranslator genericEventTranslator = this.genericEventTranslator_0;
			genericEventTranslator.OnSoundBankPlay = (Action<string>)Delegate.Combine(genericEventTranslator.OnSoundBankPlay, new Action<string>(this.method_17));
			this.gclass885_0 = new GClass885();
			this.PropIn = (this.sounds_0.PropIn ? new BaseSoundPlayer.SoundElement
			{
				SoundClips = new AudioClip[]
				{
					this.sounds_0.PropIn
				},
				RollOff = 10
			} : null);
			this.PropOut = (this.sounds_0.PropOut ? new BaseSoundPlayer.SoundElement
			{
				SoundClips = new AudioClip[]
				{
					this.sounds_0.PropOut
				},
				RollOff = 10
			} : null);
			foreach (SurfaceSet surfaceSet in this.sounds_0.Sets)
			{
				if (!this.dictionary_0.ContainsKey(surfaceSet.Surface))
				{
					this.dictionary_0.Add(surfaceSet.Surface, surfaceSet);
				}
				else
				{
					Debug.LogError(surfaceSet.Surface.ToString() + " surface sounds are duplicated");
				}
			}
			this.surfaceSet_0 = this.dictionary_0[BaseBallistic.ESurfaceSound.Concrete];
			this.method_38();
			this.method_40();
			this.GClass2981_0.OnStateChanged += this.method_22;
			this.GClass2981_0.OnGrounded += this.method_48;
			this.gclass2982_0 = new GClass2982(this.observedPlayerView_0);
			this.coroutine_0 = base.StartCoroutine(this.method_62(EPlayerState.Idle));
			this.phraseSpeakerClass = new PhraseSpeakerClass
			{
				OnDemandOnly = !this.observedPlayerView_0.IsAI
			};
			this.phraseSpeakerClass.Init(this.observedPlayerView_0.Side, this.observedPlayerView_0.Id, this.observedPlayerView_0.Voice, true);
			this.phraseSpeakerClass.TrackTransform = this.observedPlayerView_0.Transform;
			this.phraseSpeakerClass.OnPhraseTold += this.method_20;
			this.phraseSpeakerClass.OnRelease += this.method_36;
			Singleton<BetterAudio>.Instance.ProtagonistHearingChanged += this.method_68;
			this.action_2 = GlobalEventHandlerClass.Instance.SubscribeOnEvent<GClass3554>(new Action<GClass3554>(this.method_69));
			GClass2981 gclass2981_ = this.GClass2981_0;
			gclass2981_.OnEnterMountedState = (Action<float>)Delegate.Combine(gclass2981_.OnEnterMountedState, new Action<float>(this.method_73));
			GClass2981 gclass2981_2 = this.GClass2981_0;
			gclass2981_2.OnExitMountedState = (Action<float>)Delegate.Combine(gclass2981_2.OnExitMountedState, new Action<float>(this.method_74));
			this.method_1();
			if (!observedPlayer.IsAI)
			{
				this.InitVaultingAudioControllers(observedPlayer);
			}
			this.method_41(observedPlayer);
			this.method_70();
			this.method_71();
			this.gclass1180_0 = (this.method_4() ? new GClass1180(256, 192, 128) : new GClass1180(200, 128, 64));
			GClass2982 gclass = this.gclass2982_0;
			gclass.OnStateChanged = (Action<EPlayerState, EPlayerState>)Delegate.Combine(gclass.OnStateChanged, new Action<EPlayerState, EPlayerState>(this.method_22));
			this.method_31();
		}

		// Token: 0x0600BD92 RID: 48530 RVA: 0x00532350 File Offset: 0x00530550
		public void method_0()
		{
			GClass1706 instance = Singleton<GClass1706>.Instance;
			if (instance != null)
			{
				this.gclass1104_0 = instance.AudioSettings.PlayerSettings;
			}
		}

		// Token: 0x0600BD93 RID: 48531 RVA: 0x00532378 File Offset: 0x00530578
		public void method_1()
		{
			Class443.OnInitialized -= this.method_2;
			if (Class443.Controller != null)
			{
				this.method_2(Class443.Controller);
				return;
			}
			Debug.LogWarning("winter controller initialization failed, try to subscribe");
			Class443.OnInitialized += this.method_2;
		}

		// Token: 0x0600BD94 RID: 48532 RVA: 0x001F5A95 File Offset: 0x001F3C95
		public void method_2(GInterface29 controller)
		{
			Class443.OnInitialized -= this.method_2;
			this.method_3(controller.Status);
			controller.StatusChangedEvent += this.method_3;
		}

		// Token: 0x0600BD95 RID: 48533 RVA: 0x005323C4 File Offset: 0x005305C4
		public void method_3(ESeasonStatus seasonStatus)
		{
			SurfaceSet surfaceSet;
			if (!this.sounds_0.TryGetSeasonMovementSet(seasonStatus, out surfaceSet))
			{
				Debug.Log(string.Format("[ SOUND: Can't find movement sound set for season: {0}]", seasonStatus));
				return;
			}
			this.ginterface95_0 = new LocalPlayerStepAudioControllerClass(surfaceSet, this.observedPlayerView_0, 0.045f, true, seasonStatus);
		}

		// Token: 0x0600BD96 RID: 48534 RVA: 0x00532410 File Offset: 0x00530610
		public void InitVaultingAudioControllers(ObservedPlayerView observedPlayer)
		{
			IPlayerAnimatorEvents playerAnimatorEvents = observedPlayer.PlayerAnimator.EventsDispatcher.PlayerAnimatorEvents;
			Sounds asset = Singleton<IEasyAssets>.Instance.GetAsset("assets/content/audio/prefabs/movement/sounds.bundle", null);
			ObservedVaultingParametersClass observedVaultingParameters = observedPlayer.ObservedPlayerController.MovementController.ObservedVaultingParameters;
			this.gclass2681_0 = new GClass2683(asset, MonoBehaviourSingleton<BetterAudio>.Instance, MonoBehaviourSingleton<SpatialAudioSystem>.Instance, playerAnimatorEvents.VaultingSoundsEvents, observedVaultingParameters, observedPlayer, EVaultingSoundType.Vault, this.gclass1104_0);
			this.gclass2681_1 = new GClass2683(asset, MonoBehaviourSingleton<BetterAudio>.Instance, MonoBehaviourSingleton<SpatialAudioSystem>.Instance, playerAnimatorEvents.SprintVaultSoundsEvents, observedVaultingParameters, observedPlayer, EVaultingSoundType.SprintVault, this.gclass1104_0);
			this.gclass2681_2 = new GClass2683(asset, MonoBehaviourSingleton<BetterAudio>.Instance, MonoBehaviourSingleton<SpatialAudioSystem>.Instance, playerAnimatorEvents.ClimbSoundsEvents, observedVaultingParameters, observedPlayer, EVaultingSoundType.Climb, this.gclass1104_0);
			this.gclass2681_0.SetBaseVolume(0.7f);
			this.gclass2681_1.SetBaseVolume(0.7f);
			this.gclass2681_2.SetBaseVolume(0.7f);
		}

		// Token: 0x0600BD97 RID: 48535 RVA: 0x001F5AC6 File Offset: 0x001F3CC6
		public bool method_4()
		{
			return this.observedPlayerView_0.IsAI && this.observedPlayerView_0.UsedSimplifiedSkeleton;
		}

		// Token: 0x0600BD98 RID: 48536 RVA: 0x001F5AE2 File Offset: 0x001F3CE2
		public void LateUpdate()
		{
			this.bool_3 = true;
		}

		// Token: 0x0600BD99 RID: 48537 RVA: 0x001F5AEB File Offset: 0x001F3CEB
		public void OnDestroy()
		{
			this.Dispose();
		}

		// Token: 0x0600BD9A RID: 48538 RVA: 0x001F5AF3 File Offset: 0x001F3CF3
		public void ApplyMovementModel(GStruct342 nextModel)
		{
			this.float_26 = nextModel.MaxSpeed;
			this.gclass2982_0.ApplyMovementModel(nextModel);
		}

		// Token: 0x0600BD9B RID: 48539 RVA: 0x005324F0 File Offset: 0x005306F0
		public void Execute(ICommandMessage command)
		{
			CommandMessageType type = command.Type;
			if (type <= CommandMessageType.FlareShotFirearm)
			{
				switch (type)
				{
				case CommandMessageType.Phrase:
					this.PlayPhraseFromCommand(command as GClass2824);
					return;
				case CommandMessageType.SkillParameters:
					this.method_10(command as GClass2836);
					return;
				case CommandMessageType.Temperature:
				case CommandMessageType.HealthStatus:
				case CommandMessageType.MedEffectStatus:
				case CommandMessageType.MedEffectResource:
				case CommandMessageType.VoIP:
					break;
				case CommandMessageType.PhysicalParameters:
					this.method_9(command as GClass2825);
					return;
				case CommandMessageType.SoundDamageInfo:
					this.method_8(command as GClass2837);
					return;
				case CommandMessageType.HeadDeviceInfo:
					this.method_7(command as GClass2814);
					return;
				case CommandMessageType.EffectOnPlayer:
					this.method_6(command as GClass2810);
					return;
				default:
					if (type != CommandMessageType.ShotFirearm)
					{
						if (type != CommandMessageType.FlareShotFirearm)
						{
							return;
						}
						this.method_5();
						return;
					}
					else if (command is GClass2835)
					{
						this.method_5();
						return;
					}
					break;
				}
			}
			else
			{
				if (type == CommandMessageType.Aiming)
				{
					this.method_12(command as GClass2854);
					return;
				}
				switch (type)
				{
				case CommandMessageType.StartSearchContent:
				{
					GClass2838 gclass = command as GClass2838;
					if (gclass != null)
					{
						this.method_44(gclass);
						return;
					}
					break;
				}
				case CommandMessageType.StopSearchContent:
					this.ReleaseSearchSource();
					return;
				case CommandMessageType.SetLeftStance:
					break;
				case CommandMessageType.SetVoiceMuffledStatus:
					this.method_11(command as GClass2834);
					return;
				case CommandMessageType.SetUnderRoofStatus:
					this.method_13(command as GClass2833);
					return;
				default:
					if (type != CommandMessageType.TripwireSoundInteraction)
					{
						return;
					}
					this.method_14(command as GClass2846);
					break;
				}
			}
		}

		// Token: 0x0600BD9C RID: 48540 RVA: 0x001F5B0D File Offset: 0x001F3D0D
		public void method_5()
		{
			if (this.observedPlayerView_0.ObservedPlayerController.HandsController.CurrentHandsControllerType == EHandsControllerType.Firearm)
			{
				this.IncreaseAwareness(15f);
			}
		}

		// Token: 0x0600BD9D RID: 48541 RVA: 0x001F5B32 File Offset: 0x001F3D32
		public void method_6(GClass2810 effectOnPlayerStatusCommandMessage)
		{
			if (effectOnPlayerStatusCommandMessage.ChangedEffectType == GClass2810.EHealthEffectType.Fracture && effectOnPlayerStatusCommandMessage.IsActive)
			{
				this.PlayFractureSound();
			}
		}

		// Token: 0x0600BD9E RID: 48542 RVA: 0x00532628 File Offset: 0x00530828
		public void method_7(GClass2814 headDeviceStatusCommandMessage)
		{
			bool flag;
			if (this.dictionary_1.TryGetValue(headDeviceStatusCommandMessage.DeviceType, out flag) && flag == headDeviceStatusCommandMessage.IsActive)
			{
				return;
			}
			switch (headDeviceStatusCommandMessage.DeviceType)
			{
			case GClass2814.EHeadDeviceType.FaceShield:
				this.PlayFaceShieldSound(headDeviceStatusCommandMessage.IsActive);
				break;
			case GClass2814.EHeadDeviceType.NightVision:
				this.PlayNightVisionSound(headDeviceStatusCommandMessage.IsActive);
				break;
			case GClass2814.EHeadDeviceType.ThermalVision:
				this.PlayThermalVisionSound(headDeviceStatusCommandMessage.IsActive);
				break;
			}
			this.dictionary_1[headDeviceStatusCommandMessage.DeviceType] = headDeviceStatusCommandMessage.IsActive;
		}

		// Token: 0x0600BD9F RID: 48543 RVA: 0x001F5B4B File Offset: 0x001F3D4B
		public void method_8(GClass2837 takeDamageCommandMessage)
		{
			this.OnPlayerGetDamage(takeDamageCommandMessage.Damage, takeDamageCommandMessage.DamageType);
			if (takeDamageCommandMessage.DamageType.IsEnemyDamage())
			{
				this.IncreaseAwareness(20f);
			}
		}

		// Token: 0x0600BDA0 RID: 48544 RVA: 0x001F5B77 File Offset: 0x001F3D77
		public void ApplyDeath(GClass2806 deathPacket)
		{
			this.OnPlayerDeath(deathPacket.LastDamagedBodyPart, deathPacket.LastDamageType);
			this.method_77();
			this.method_79();
			this.method_81();
			this.method_51();
			this.ReleaseSearchSource();
			this.method_52();
		}

		// Token: 0x0600BDA1 RID: 48545 RVA: 0x005326B0 File Offset: 0x005308B0
		public void method_9(GClass2825 physicalParametersCommandMessage)
		{
			this.bool_10 = physicalParametersCommandMessage.IsHeavyBreathing;
			this.float_25 = physicalParametersCommandMessage.Overweight;
			this.float_27 = physicalParametersCommandMessage.WalkOverweight;
			this.float_28 = physicalParametersCommandMessage.SoundRadius;
			this.bool_11 = physicalParametersCommandMessage.BreathIsAudible;
			this.float_29 = physicalParametersCommandMessage.MinStepSound;
		}

		// Token: 0x0600BDA2 RID: 48546 RVA: 0x001F5BAF File Offset: 0x001F3DAF
		public void method_10(GClass2836 skillsParamsCommandMessage)
		{
			this.float_31 = skillsParamsCommandMessage.CovertMovementSpeed;
			this.float_32 = skillsParamsCommandMessage.CovertMovementLoud;
			this.float_33 = skillsParamsCommandMessage.CovertMovementSoundVolume;
			this.float_34 = skillsParamsCommandMessage.CovertMovementEquipment;
			this.float_35 = skillsParamsCommandMessage.DrawSound;
		}

		// Token: 0x0600BDA3 RID: 48547 RVA: 0x00532708 File Offset: 0x00530908
		public void method_11(GClass2834 voiceMuffledStatusMessage)
		{
			if (voiceMuffledStatusMessage.IsVoiceMuffled != null)
			{
				this.bool_2 = voiceMuffledStatusMessage.IsVoiceMuffled.Value;
			}
			AudioMixerGroup mixerGroup = this.bool_2 ? Singleton<BetterAudio>.Instance.SimpleOccludedMixerGroup : MonoBehaviourSingleton<BetterAudio>.Instance.ObservedPlayerSpeechMixer;
			if (this.BetterSource_0 != null)
			{
				this.BetterSource_0.SetMixerGroup(mixerGroup);
			}
			if (!this.observedPlayerView_0.IsAI && this.BetterSource_1 != null)
			{
				AudioMixerGroup mixerGroup2 = this.bool_2 ? Singleton<BetterAudio>.Instance.SimpleOccludedMixerGroup : MonoBehaviourSingleton<BetterAudio>.Instance.VoipMixer;
				this.BetterSource_1.SetMixerGroup(mixerGroup2);
			}
		}

		// Token: 0x0600BDA4 RID: 48548 RVA: 0x005327B4 File Offset: 0x005309B4
		public void method_12(GClass2854 aimingCommandMessage)
		{
			bool isAiming = aimingCommandMessage.IsAiming;
			if (this.bool_15 == isAiming)
			{
				return;
			}
			this.method_57(0.2f, false);
			this.bool_15 = isAiming;
		}

		// Token: 0x0600BDA5 RID: 48549 RVA: 0x005327E8 File Offset: 0x005309E8
		public void method_13(GClass2833 underRoofStatusMessage)
		{
			bool? isUnderRoof = underRoofStatusMessage.IsUnderRoof;
			if (isUnderRoof != null)
			{
				this.ginterface95_0.UpdateUnderRoofStatus(isUnderRoof.Value);
			}
		}

		// Token: 0x0600BDA6 RID: 48550 RVA: 0x00532818 File Offset: 0x00530A18
		public void method_14(GClass2846 tripwireSoundMessage)
		{
			EInteractionStatus interactionStatus = tripwireSoundMessage.interactionStatus;
			if (interactionStatus == EInteractionStatus.Started)
			{
				this.ginterface268_0.PlayInteractionSound(tripwireSoundMessage.hasMultiTool);
				return;
			}
			if (interactionStatus != EInteractionStatus.Finished)
			{
				this.ginterface268_0.StopInteractionSound(false, false);
				return;
			}
			this.ginterface268_0.StopInteractionSound(tripwireSoundMessage.isSuccess, tripwireSoundMessage.hasMultiTool);
		}

		// Token: 0x0600BDA7 RID: 48551 RVA: 0x001F5BED File Offset: 0x001F3DED
		public void PlayFaceShieldSound(bool isOn)
		{
			this.method_15(isOn, this.audioClip_1, this.audioClip_2);
		}

		// Token: 0x0600BDA8 RID: 48552 RVA: 0x001F5C02 File Offset: 0x001F3E02
		public void PlayNightVisionSound(bool isOn)
		{
			this.method_15(isOn, this.audioClip_3, this.audioClip_4);
		}

		// Token: 0x0600BDA9 RID: 48553 RVA: 0x001F5C17 File Offset: 0x001F3E17
		public void PlaySwitchHeadlightsSound()
		{
			this.method_16(this.audioClip_7);
		}

		// Token: 0x0600BDAA RID: 48554 RVA: 0x001F5C25 File Offset: 0x001F3E25
		public void PlayThermalVisionSound(bool isOn)
		{
			this.method_15(isOn, this.audioClip_5, this.audioClip_6);
		}

		// Token: 0x0600BDAB RID: 48555 RVA: 0x0053286C File Offset: 0x00530A6C
		public void PlayFractureSound()
		{
			if (this.audioClip_0 != null && Singleton<BetterAudio>.Instantiated)
			{
				BetterSource betterSource = Singleton<BetterAudio>.Instance.PlayAtPoint(this.observedPlayerView_0.Transform.Original.position, this.audioClip_0, CameraClass.Instance.Distance(this.observedPlayerView_0.Transform.Original.position), BetterAudio.AudioSourceGroupType.Character, 15, 0.7f, EOcclusionTest.None, null, false);
				SpatialAudioSystem spatialAudioSystem;
				if (betterSource != null && MonoBehaviourSingleton<SpatialAudioSystem>.Exist(out spatialAudioSystem))
				{
					spatialAudioSystem.ProcessSourceOcclusion(this.observedPlayerView_0, betterSource, false);
				}
			}
		}

		// Token: 0x0600BDAC RID: 48556 RVA: 0x001F5C3A File Offset: 0x001F3E3A
		public void method_15(bool isOn, AudioClip toggleOn, AudioClip toggleOff)
		{
			this.method_16(isOn ? toggleOn : toggleOff);
		}

		// Token: 0x0600BDAD RID: 48557 RVA: 0x00532900 File Offset: 0x00530B00
		public void method_16(AudioClip clip)
		{
			Singleton<BetterAudio>.Instance.PlayAtPoint(this.observedPlayerView_0.Transform.Original.position + this.vector3_0, clip, this.Single_6, BetterAudio.AudioSourceGroupType.Character, 5, 1f, EOcclusionTest.None, null, false);
		}

		// Token: 0x0600BDAE RID: 48558 RVA: 0x001F5C49 File Offset: 0x001F3E49
		public void ManualUpdate()
		{
			this.method_21(this.GClass2981_0.CharacterMovementSpeed, false);
			this.method_33(this.bool_10, this.bool_11);
			this.method_35();
		}

		// Token: 0x0600BDAF RID: 48559 RVA: 0x001F5C75 File Offset: 0x001F3E75
		public void PlayPhraseFromCommand(GClass2824 phraseCommandMessage)
		{
			this.phraseSpeakerClass.PlayDirect(phraseCommandMessage.PhraseCommand, phraseCommandMessage.PhraseId);
		}

		// Token: 0x0600BDB0 RID: 48560 RVA: 0x0053294C File Offset: 0x00530B4C
		public void method_17(string soundBank)
		{
			if (soundBank == "Prone")
			{
				if (this.Single_2 < 0.5f)
				{
					return;
				}
				if (this.method_32(this.method_47(EAudioMovementState.Prone)))
				{
					this.method_19(this.betterSource_0);
					SoundBank proneSoundBank = this.surfaceSet_0.ProneSoundBank;
					float b = this.method_24() * this.GClass2981_0.CharacterMovementSpeed * proneSoundBank.BaseVolume;
					float num = Mathf.Max(0.4f, b);
					num *= this.method_18(EAudioMovementState.Prone);
					this.method_45(EAudioMovementState.Prone, false);
					proneSoundBank.Play(this.betterSource_0, EnvironmentType.Outdoor, this.Single_6, num, this.Single_6, false, true);
					this.ginterface95_0.Play(EAudioMovementState.Prone, this.Environment, this.Single_6, num, this.Single_6, false);
					this.float_21 = Time.time;
				}
			}
		}

		// Token: 0x0600BDB1 RID: 48561 RVA: 0x001F5C8E File Offset: 0x001F3E8E
		public float method_18(EAudioMovementState movementState)
		{
			return this.method_47(movementState) / this.gclass1104_0.BaseMaxMovementRolloff * this.Single_7;
		}

		// Token: 0x0600BDB2 RID: 48562 RVA: 0x00532A20 File Offset: 0x00530C20
		public void method_19(BetterSource source)
		{
			int priority = this.gclass1180_0.CalculatePriority(this.Single_6, source.MaxDistance);
			source.SetPriority(priority);
		}

		// Token: 0x0600BDB3 RID: 48563 RVA: 0x00532A4C File Offset: 0x00530C4C
		public void OnPlayerGetDamage(float damage, EDamageType damageType)
		{
			this.method_34(this.bool_10, false);
			if (!this.observedPlayerView_0.IsAI && damageType == EDamageType.Fall && damage > 1f)
			{
				this.method_64(EPhraseTrigger.OnBeingHurt, true, 0f, (ETagStatus)0, false);
				return;
			}
			if (!this.observedPlayerView_0.ObservedPlayerController.HealthController.PhysicalConditionIs(EPhysicalCondition.OnPainkillers) || damage > 4f)
			{
				if (damageType.IsSelfInflicted())
				{
					ETagStatus healthStatus = this.observedPlayerView_0.ObservedPlayerController.HealthController.HealthStatus;
					if (healthStatus == ETagStatus.BadlyInjured || healthStatus == ETagStatus.Dying)
					{
						return;
					}
				}
				this.phraseSpeakerClass.Play(EPhraseTrigger.OnBeingHurt, this.observedPlayerView_0.ObservedPlayerController.HealthController.HealthStatus, true, null);
			}
		}

		// Token: 0x0600BDB4 RID: 48564 RVA: 0x00532B14 File Offset: 0x00530D14
		public void OnPlayerDeath(EBodyPart lastDamagedBodyPart, EDamageType lastDamageType)
		{
			float time = 0f;
			if (lastDamagedBodyPart != EBodyPart.Head)
			{
				this.method_37();
				this.method_39(true);
				EPhraseTrigger trigger = lastDamageType.IsWeaponInduced() ? EPhraseTrigger.OnDeath : EPhraseTrigger.OnAgony;
				TagBank tagBank = this.phraseSpeakerClass.Play(trigger, this.observedPlayerView_0.ObservedPlayerController.HealthController.HealthStatus, true, null);
				if (tagBank != null)
				{
					if (tagBank.Match((int)this.observedPlayerView_0.ObservedPlayerController.HealthController.HealthStatus) != null)
					{
						time = this.phraseSpeakerClass.TimeLeft;
					}
					else
					{
						time = 0f;
					}
				}
			}
			else
			{
				this.phraseSpeakerClass.Shut();
			}
			if (StaticManager.Instance != null)
			{
				StaticManager.Instance.WaitSeconds(time, new Action(this.method_37));
				return;
			}
			this.method_37();
		}

		// Token: 0x0600BDB5 RID: 48565 RVA: 0x001F5CAA File Offset: 0x001F3EAA
		public void method_20(EPhraseTrigger @event, TaggedClip clip, TagBank bank, PhraseSpeakerClass speaker)
		{
			this.method_28(clip);
		}

		// Token: 0x0600BDB6 RID: 48566 RVA: 0x00532BE8 File Offset: 0x00530DE8
		public void method_21(float speed, bool force = false)
		{
			if (!force && (double)Mathf.Abs(speed - this.float_15) < 0.01)
			{
				return;
			}
			float num = 0.4f * this.float_31;
			this.float_16 = (this.observedPlayerView_0.ObservedPlayerController.HealthController.PhysicalConditionContainsAny(EPhysicalCondition.LeftLegDamaged | EPhysicalCondition.RightLegDamaged) ? 0f : (Mathf.InverseLerp(num, num - 0.2f, speed / this.float_26) * (1f - this.float_27)));
			this.float_15 = speed;
		}

		// Token: 0x0600BDB7 RID: 48567 RVA: 0x00532C70 File Offset: 0x00530E70
		public void method_22(EPlayerState previousState, EPlayerState nextState)
		{
			this.method_42(this.betterSource_0);
			switch (previousState)
			{
			case EPlayerState.Idle:
				break;
			case EPlayerState.ProneIdle:
			case EPlayerState.ProneMove:
				goto IL_132;
			case EPlayerState.Run:
				goto IL_5B;
			case EPlayerState.Sprint:
				if (this.coroutine_2 != null)
				{
					base.StopCoroutine(this.coroutine_2);
					this.coroutine_2 = null;
					if (!this.bool_7 && this.method_32(this.method_47(EAudioMovementState.Sprint)))
					{
						this.DefaultPlay(this.surfaceSet_0.SprintSoundBank, 1f, EAudioMovementState.Sprint);
					}
				}
				if (nextState == EPlayerState.Transition || nextState == EPlayerState.Idle)
				{
					this.DefaultPlay(this.surfaceSet_0.StopSoundBank, this.method_24(), EAudioMovementState.Stop);
					goto IL_132;
				}
				goto IL_132;
			default:
				switch (previousState)
				{
				case EPlayerState.IdleZombieState:
				case EPlayerState.TurnZombieState:
					break;
				case EPlayerState.MoveZombieState:
				case EPlayerState.StartMoveZombieState:
				case EPlayerState.EndMoveZombieState:
					goto IL_5B;
				default:
					goto IL_132;
				}
				break;
			}
			this.method_82(ref this.coroutine_0);
			goto IL_132;
			IL_5B:
			if (this.coroutine_1 != null)
			{
				base.StopCoroutine(this.coroutine_1);
				this.coroutine_1 = null;
				if (!this.bool_7 && this.Single_2 > 0.66f)
				{
					EAudioMovementState movementState = (this.GClass2981_0.CurrentPose == EPlayerPose.Duck) ? EAudioMovementState.Duck : EAudioMovementState.Run;
					if (this.method_32(this.method_47(movementState)))
					{
						this.method_53();
					}
					this.float_21 = Time.time;
				}
			}
			IL_132:
			if (nextState <= EPlayerState.Prone2Stand)
			{
				switch (nextState)
				{
				case EPlayerState.Idle:
					goto IL_1D3;
				case EPlayerState.ProneIdle:
				case EPlayerState.ProneMove:
					break;
				case EPlayerState.Run:
					goto IL_1F3;
				case EPlayerState.Sprint:
					this.method_82(ref this.coroutine_2);
					this.coroutine_2 = base.StartCoroutine(this.method_61(nextState));
					return;
				case EPlayerState.Jump:
					this.DefaultPlay(this.surfaceSet_0.JumpSoundBank, 1f, EAudioMovementState.Jump);
					this.method_57(this.Single_1, true);
					break;
				default:
					if (nextState != EPlayerState.Prone2Stand)
					{
						return;
					}
					this.method_57(0.7f, true);
					return;
				}
				return;
			}
			if (nextState != EPlayerState.Transit2Prone)
			{
				switch (nextState)
				{
				case EPlayerState.IdleZombieState:
				case EPlayerState.TurnZombieState:
					break;
				case EPlayerState.MoveZombieState:
				case EPlayerState.StartMoveZombieState:
				case EPlayerState.EndMoveZombieState:
					goto IL_1F3;
				default:
					return;
				}
			}
			else
			{
				EAudioMovementState movementState2 = (previousState == EPlayerState.Sprint) ? EAudioMovementState.Drop : EAudioMovementState.None;
				if (previousState == EPlayerState.Sprint)
				{
					this.DefaultPlay(this.surfaceSet_0.ProneDropSoundBank, 0.7f * this.method_24(), movementState2);
					return;
				}
				this.method_57(0.7f, true);
				return;
			}
			IL_1D3:
			this.method_82(ref this.coroutine_0);
			this.coroutine_0 = base.StartCoroutine(this.method_62(nextState));
			return;
			IL_1F3:
			this.method_82(ref this.coroutine_1);
			this.coroutine_1 = base.StartCoroutine(this.method_63(nextState));
		}

		// Token: 0x0600BDB8 RID: 48568 RVA: 0x001F5CB3 File Offset: 0x001F3EB3
		public float method_23()
		{
			if (!this.bool_12)
			{
				return 1f - this.float_32 * this.float_16;
			}
			return 1f - this.float_33 * this.float_16;
		}

		// Token: 0x0600BDB9 RID: 48569 RVA: 0x001F5CE4 File Offset: 0x001F3EE4
		public float method_24()
		{
			if (!this.bool_12)
			{
				return 1f - this.float_32;
			}
			return 1f - this.float_33;
		}

		// Token: 0x0600BDBA RID: 48570 RVA: 0x001F5D07 File Offset: 0x001F3F07
		public IEnumerator method_25(float distance)
		{
			ObservedPlayerAudioController.Class2168 @class = new ObservedPlayerAudioController.Class2168(0);
			@class.observedPlayerAudioController_0 = this;
			@class.distance = distance;
			return @class;
		}

		// Token: 0x0600BDBB RID: 48571 RVA: 0x001F5D1D File Offset: 0x001F3F1D
		public void method_26()
		{
			if (this.coroutine_3 == null)
			{
				return;
			}
			base.StopCoroutine(this.coroutine_3);
			this.coroutine_3 = null;
		}

		// Token: 0x0600BDBC RID: 48572 RVA: 0x001F5D3B File Offset: 0x001F3F3B
		public void ToggleMuteSpeechSource(bool muteSpeech)
		{
			this.BetterSource_0.source1.mute = muteSpeech;
		}

		// Token: 0x0600BDBD RID: 48573 RVA: 0x00532EC8 File Offset: 0x005310C8
		public void method_27(TaggedClip clip, float time)
		{
			this.method_75(this.BetterSource_0, (float)clip.Falloff);
			this.method_19(this.BetterSource_0);
			this.method_43(this.BetterSource_0);
			this.BetterSource_0.SetActive(true);
			this.BetterSource_0.source1.spatialBlend = 1f;
			this.BetterSource_0.source1.time = time;
			float volume = clip.Volume;
			this.BetterSource_0.Play(clip.Clip, null, 1f, volume, false, false);
		}

		// Token: 0x0600BDBE RID: 48574 RVA: 0x00532F54 File Offset: 0x00531154
		public void method_28(TaggedClip clip)
		{
			this.method_26();
			float num = this.method_30((float)clip.Falloff * this.Single_3, true);
			if (num <= 0f)
			{
				this.method_27(clip, 0f);
				return;
			}
			if (num > 5f)
			{
				this.method_37();
			}
			this.coroutine_3 = base.StartCoroutine(this.method_25(num));
		}

		// Token: 0x0600BDBF RID: 48575 RVA: 0x001F5D4E File Offset: 0x001F3F4E
		public bool method_29(float spreadRange, bool buffer = true)
		{
			return this.method_30(spreadRange, buffer) > 0f;
		}

		// Token: 0x0600BDC0 RID: 48576 RVA: 0x00532FB4 File Offset: 0x005311B4
		public float method_30(float spreadRange, bool buffer = true)
		{
			float num = buffer ? (spreadRange + 2f) : spreadRange;
			return this.Single_6 - num;
		}

		// Token: 0x0600BDC1 RID: 48577 RVA: 0x001F5D5F File Offset: 0x001F3F5F
		public void method_31()
		{
			if (this.observedPlayerView_0.ObservedPlayerController.VoIPController == null)
			{
				return;
			}
			this.observedPlayerView_0.ObservedPlayerController.VoIPController.SetRolloff(this.method_76(60f));
		}

		// Token: 0x0600BDC2 RID: 48578 RVA: 0x00532FD8 File Offset: 0x005311D8
		public bool method_32(float range)
		{
			if (this.method_29(range, true))
			{
				return false;
			}
			ValueTuple<bool, BaseBallistic.ESurfaceSound> valueTuple = this.method_65();
			bool item = valueTuple.Item1;
			BaseBallistic.ESurfaceSound item2 = valueTuple.Item2;
			this.method_66(item, item2);
			return true;
		}

		// Token: 0x0600BDC3 RID: 48579 RVA: 0x001F5D9A File Offset: 0x001F3F9A
		public void method_33(bool isHeavyBreathing, bool breathIsAudible)
		{
			if (breathIsAudible == this.bool_8)
			{
				return;
			}
			this.bool_1 = false;
			this.bool_8 = breathIsAudible;
			this.method_34(isHeavyBreathing, false);
		}

		// Token: 0x0600BDC4 RID: 48580 RVA: 0x00533010 File Offset: 0x00531210
		public void method_34(bool isHeavyBreathing, bool force = false)
		{
			ETagStatus healthStatus = this.observedPlayerView_0.ObservedPlayerController.HealthController.HealthStatus;
			bool flag = healthStatus == ETagStatus.BadlyInjured || healthStatus == ETagStatus.Dying;
			if ((!this.bool_1 || force) && isHeavyBreathing)
			{
				ETagStatus etagStatus = flag ? healthStatus : ETagStatus.Healthy;
				ETagStatus etagStatus2 = this.bool_8 ? ETagStatus.Aware : ETagStatus.Unaware;
				if (etagStatus == ETagStatus.Healthy && etagStatus2 == ETagStatus.Unaware)
				{
					this.phraseSpeakerClass.Play(EPhraseTrigger.OnBreath, etagStatus | etagStatus2, true, new int?(-1));
				}
				else
				{
					this.phraseSpeakerClass.Play(EPhraseTrigger.OnBreath, etagStatus | etagStatus2, true, null);
				}
			}
			this.bool_1 = isHeavyBreathing;
		}

		// Token: 0x0600BDC5 RID: 48581 RVA: 0x001F5DBC File Offset: 0x001F3FBC
		public void method_35()
		{
			if (!this.Boolean_0)
			{
				return;
			}
			this.gclass2982_0.ManualUpdate();
		}

		// Token: 0x0600BDC6 RID: 48582 RVA: 0x001F5DD2 File Offset: 0x001F3FD2
		public void method_36(bool force)
		{
			this.method_26();
			this.bool_1 = false;
			if (this.observedPlayerView_0.HealthController.IsAlive)
			{
				this.method_34(this.bool_10, true);
			}
			if (this.bool_1 && !force)
			{
				return;
			}
			this.method_37();
		}

		// Token: 0x0600BDC7 RID: 48583 RVA: 0x001F5E12 File Offset: 0x001F4012
		public void method_37()
		{
			if (this.betterSource_1 == null)
			{
				return;
			}
			this.betterSource_1.StopTrackingPosition();
			this.betterSource_1.Release();
			this.betterSource_1 = null;
		}

		// Token: 0x0600BDC8 RID: 48584 RVA: 0x005330B8 File Offset: 0x005312B8
		public void method_38()
		{
			BetterAudio instance = MonoBehaviourSingleton<BetterAudio>.Instance;
			this.betterSource_0 = instance.GetSource(BetterAudio.AudioSourceGroupType.Character, true, true);
			if (this.betterSource_0 == null)
			{
				return;
			}
			this.betterSource_0.SetMixerGroup(instance.ObservedPlayerMovementMixer);
			if (MonoBehaviourSingleton<SpatialAudioSystem>.Instantiated)
			{
				MonoBehaviourSingleton<SpatialAudioSystem>.Instance.ProcessSourceOcclusion(this.observedPlayerView_0, this.betterSource_0, this.method_4());
			}
			this.betterSource_0.SetParent(this.observedPlayerView_0.Transform.Original, false);
			this.betterSource_0.LocalPosition = new Vector3(0f, 0.1f, 0f);
			this.method_45(EAudioMovementState.Run, false);
			this.method_43(this.betterSource_0);
		}

		// Token: 0x0600BDC9 RID: 48585 RVA: 0x00533168 File Offset: 0x00531368
		public void method_39(bool onDeadPlayer = false)
		{
			BetterAudio instance = MonoBehaviourSingleton<BetterAudio>.Instance;
			this.betterSource_1 = instance.GetSource(BetterAudio.AudioSourceGroupType.Speech, false, true);
			if (this.betterSource_1 == null)
			{
				return;
			}
			this.betterSource_1.SetMixerGroup(instance.ObservedPlayerSpeechMixer);
			if (MonoBehaviourSingleton<SpatialAudioSystem>.Instantiated)
			{
				MonoBehaviourSingleton<SpatialAudioSystem>.Instance.ProcessSourceOcclusion(this.observedPlayerView_0, this.betterSource_1, this.method_4());
			}
			this.betterSource_1.StartTrackingPosition(this.observedPlayerView_0.PlayerBones.Head.Original, default(Vector3));
			this.betterSource_1.transform.localRotation = this.observedPlayerView_0.PlayerBones.Head.localRotation;
			this.method_43(this.betterSource_1);
		}

		// Token: 0x0600BDCA RID: 48586 RVA: 0x00533224 File Offset: 0x00531424
		public void method_40()
		{
			if (this.betterSource_3 != null)
			{
				this.method_52();
			}
			this.betterSource_3 = MonoBehaviourSingleton<BetterAudio>.Instance.GetSource(BetterAudio.AudioSourceGroupType.Character, true, true);
			if (MonoBehaviourSingleton<SpatialAudioSystem>.Instantiated)
			{
				MonoBehaviourSingleton<SpatialAudioSystem>.Instance.ProcessSourceOcclusion(this.observedPlayerView_0, this.betterSource_3, this.method_4());
			}
			this.betterSource_3.SetParent(this.observedPlayerView_0.Transform.Original, false);
			this.betterSource_3.LocalPosition = new Vector3(0f, 1f, 0f);
			this.betterSource_3.SetMixerGroup(Singleton<BetterAudio>.Instance.ObservedPlayerMovementMixer);
			this.method_43(this.betterSource_3);
		}

		// Token: 0x0600BDCB RID: 48587 RVA: 0x001F5E40 File Offset: 0x001F4040
		public void method_41(IPlayer observedPlayer)
		{
			this.ginterface268_0 = new GClass2580(observedPlayer);
		}

		// Token: 0x0600BDCC RID: 48588 RVA: 0x001F5E4E File Offset: 0x001F404E
		public void method_42(BetterSource source)
		{
			this.gclass885_0.ProcessPlayPrewarmSound(source, this.Single_6);
		}

		// Token: 0x0600BDCD RID: 48589 RVA: 0x001F5E62 File Offset: 0x001F4062
		public void method_43(BetterSource source)
		{
			this.gclass885_0.PlayPrewarmSound(source);
		}

		// Token: 0x0600BDCE RID: 48590 RVA: 0x005332D8 File Offset: 0x005314D8
		public void method_44(GClass2838 contentMessage)
		{
			float num = CameraClass.Instance.SqrDistance(base.transform.position);
			string searchSoundName = contentMessage.SearchSoundName;
			float num2 = this.method_47(EAudioMovementState.Search) * this.method_47(EAudioMovementState.Search);
			if (num >= num2 || string.IsNullOrEmpty(searchSoundName))
			{
				this.ReleaseSearchSource();
				return;
			}
			AudioClip lootingClip = Singleton<GUISounds>.Instance.GetLootingClip(searchSoundName);
			if (lootingClip == null)
			{
				Debug.LogError("search clip " + searchSoundName + " is null!");
				return;
			}
			if (this.betterSource_2 == null)
			{
				this.betterSource_2 = MonoBehaviourSingleton<BetterAudio>.Instance.GetSource(BetterAudio.AudioSourceGroupType.Character, false, true);
				this.method_43(this.betterSource_2);
				MonoBehaviourSingleton<SpatialAudioSystem>.Instance.ProcessSourceOcclusion(this.observedPlayerView_0, this.betterSource_2, this.method_4());
			}
			if (this.betterSource_2.PlayBackState == BetterSource.EPlayBackState.Playing && this.betterSource_2.GetClip(0) != null)
			{
				return;
			}
			float volume = this.gclass1104_0.SearchSoundVolume.GetVolume(EPointOfView.ThirdPerson);
			this.betterSource_2.source1.Stop();
			this.betterSource_2.source1.clip = lootingClip;
			this.betterSource_2.Loop = true;
			this.betterSource_2.Position = this.observedPlayerView_0.PlayerColliderCenter + this.observedPlayerView_0.Transform.forward / 4f;
			this.method_75(this.betterSource_2, this.method_47(EAudioMovementState.Search));
			this.betterSource_2.SetMixerGroup(MonoBehaviourSingleton<BetterAudio>.Instance.ObservedPlayerMovementMixer);
			this.betterSource_2.SetBaseVolume(volume);
			this.betterSource_2.SetActive(true);
			this.betterSource_2.Play(lootingClip, null, 1f, volume, false, false);
		}

		// Token: 0x0600BDCF RID: 48591 RVA: 0x0053348C File Offset: 0x0053168C
		public void ReleaseSearchSource()
		{
			if (this.betterSource_2 == null)
			{
				return;
			}
			this.betterSource_2.source1.Stop();
			this.betterSource_2.source1.clip = null;
			this.betterSource_2.source1.loop = false;
			this.betterSource_2.Release();
			this.betterSource_2 = null;
		}

		// Token: 0x0600BDD0 RID: 48592 RVA: 0x001F5E70 File Offset: 0x001F4070
		public void method_45(EAudioMovementState movementState = EAudioMovementState.None, bool includeSpeedMult = false)
		{
			this.method_75(this.betterSource_0, this.method_46(movementState, includeSpeedMult));
			this.ginterface95_0.UpdateSoundRolloff(this.betterSource_0.MaxDistance);
		}

		// Token: 0x0600BDD1 RID: 48593 RVA: 0x005334EC File Offset: 0x005316EC
		public float method_46(EAudioMovementState movementState = EAudioMovementState.None, bool includeSpeedMult = false)
		{
			float num = includeSpeedMult ? this.method_55() : 1f;
			float baseMaxMovementRolloff = this.gclass1104_0.BaseMaxMovementRolloff;
			float multByMovement = this.gclass1104_0.GetMultByMovement(movementState);
			float num2 = baseMaxMovementRolloff * this.float_28 * multByMovement * num;
			this.dictionary_2[movementState] = num2;
			return num2;
		}

		// Token: 0x0600BDD2 RID: 48594 RVA: 0x0053353C File Offset: 0x0053173C
		public float method_47(EAudioMovementState movementState)
		{
			float result;
			if (!this.dictionary_2.TryGetValue(movementState, out result))
			{
				return this.method_46(movementState, false);
			}
			return result;
		}

		// Token: 0x0600BDD3 RID: 48595 RVA: 0x00533564 File Offset: 0x00531764
		public void method_48(float fallHeight, float jumpHeight)
		{
			if (Time.realtimeSinceStartup < this.float_18)
			{
				return;
			}
			if (!this.method_49())
			{
				return;
			}
			float num = fallHeight;
			if (!this.method_50())
			{
				num = Mathf.Max(fallHeight, jumpHeight);
			}
			if (num > 0.14f && this.method_32(this.method_47(EAudioMovementState.Land)))
			{
				this.method_42(this.betterSource_0);
				float volume = Mathf.InverseLerp(0.1f, 0.35f, num);
				this.DefaultPlay(this.surfaceSet_0.LandingSoundBank, volume, EAudioMovementState.Land);
				this.float_18 = Time.realtimeSinceStartup + 0.5f;
			}
		}

		// Token: 0x0600BDD4 RID: 48596 RVA: 0x005335F4 File Offset: 0x005317F4
		public bool method_49()
		{
			EPlayerState eplayerState_ = this.EPlayerState_0;
			EPlayerState eplayerState_2 = this.EPlayerState_1;
			if (eplayerState_ != EPlayerState.Run)
			{
				if (eplayerState_ != EPlayerState.Sprint)
				{
					return eplayerState_ != EPlayerState.ClimbUp && eplayerState_ != EPlayerState.ClimbOver && eplayerState_2 != EPlayerState.ClimbUp && eplayerState_2 != EPlayerState.VaultingLanding;
				}
			}
			return true;
		}

		// Token: 0x0600BDD5 RID: 48597 RVA: 0x001F5E9C File Offset: 0x001F409C
		public bool method_50()
		{
			return this.EPlayerState_1 == EPlayerState.ClimbUp;
		}

		// Token: 0x0600BDD6 RID: 48598 RVA: 0x00533634 File Offset: 0x00531834
		public void method_51()
		{
			if (this.betterSource_0 != null && !this.bool_9)
			{
				this.bool_9 = true;
				this.betterSource_0.SetParent(null, true);
				BetterAudio betterAudio;
				if (MonoBehaviourSingleton<BetterAudio>.Exist(out betterAudio))
				{
					betterAudio.AddToAudioSourceQueue(this.betterSource_0, AudioSettings.dspTime + 1.0);
				}
				this.betterSource_0 = null;
			}
		}

		// Token: 0x0600BDD7 RID: 48599 RVA: 0x001F5EA8 File Offset: 0x001F40A8
		public void method_52()
		{
			if (this.betterSource_3 != null)
			{
				this.betterSource_3.SetParent(null, true);
				this.betterSource_3.Release();
				this.betterSource_3 = null;
			}
		}

		// Token: 0x0600BDD8 RID: 48600 RVA: 0x00533698 File Offset: 0x00531898
		public void DefaultPlay(SoundBank bank, float volume = 1f, EAudioMovementState movementState = EAudioMovementState.None)
		{
			if (bank == null)
			{
				string arg = (this.surfaceSet_0 != null) ? this.surfaceSet_0.ToString() : "None";
				Debug.LogError(string.Format("Bank is null for state: {0}. Current set is {1}", movementState, arg));
				return;
			}
			if (this.method_29(this.method_47(movementState), true))
			{
				return;
			}
			this.method_19(this.betterSource_0);
			volume *= this.method_18(movementState);
			this.method_45(movementState, false);
			bank.Play(this.betterSource_0, EnvironmentType.Outdoor, this.Single_6, volume, this.Single_6, false, true);
			this.ginterface95_0.Play(movementState, this.Environment, this.Single_6, volume, this.Single_6, false);
		}

		// Token: 0x0600BDD9 RID: 48601 RVA: 0x00533750 File Offset: 0x00531950
		public void method_53()
		{
			SoundBank soundBank = (this.GClass2981_0.CurrentPose == EPlayerPose.Duck) ? this.surfaceSet_0.DuckSoundBank : this.surfaceSet_0.RunSoundBank;
			EAudioMovementState movementState = (this.GClass2981_0.CurrentPose == EPlayerPose.Duck) ? EAudioMovementState.Duck : EAudioMovementState.Run;
			float num = this.GClass2981_0.CharacterMovementSpeed;
			float num2 = this.method_23();
			num = Mathf.Max(this.float_29, num) * num2;
			float num3 = this.method_54();
			float num4 = this.method_18(movementState);
			float num5 = num2 * num3 * num4;
			this.method_45(movementState, true);
			soundBank.Play(this.betterSource_0, EnvironmentType.Outdoor, this.Single_6, num5, num, false, true);
			this.ginterface95_0.Play(movementState, this.Environment, this.Single_6, num5, num, false);
		}

		// Token: 0x0600BDDA RID: 48602 RVA: 0x001F5ED7 File Offset: 0x001F40D7
		public float method_54()
		{
			return Mathf.Clamp(this.method_56(), this.gclass1104_0.MinSpeedVolumeMult, 1f);
		}

		// Token: 0x0600BDDB RID: 48603 RVA: 0x0053380C File Offset: 0x00531A0C
		public float method_55()
		{
			float t = this.method_56();
			return Mathf.Lerp(this.gclass1104_0.MinSpeedRolloffMult, 1f, t);
		}

		// Token: 0x0600BDDC RID: 48604 RVA: 0x00533838 File Offset: 0x00531A38
		public float method_56()
		{
			float characterMovementSpeed = this.GClass2981_0.CharacterMovementSpeed;
			return Mathf.InverseLerp(0.01f, this.float_26, characterMovementSpeed);
		}

		// Token: 0x0600BDDD RID: 48605 RVA: 0x00533864 File Offset: 0x00531A64
		public void method_57(float volume = 1f, bool fast = false)
		{
			SoundBank bank = fast ? this.soundBank_2 : this.soundBank_0;
			this.method_58(bank, volume);
		}

		// Token: 0x0600BDDE RID: 48606 RVA: 0x0053388C File Offset: 0x00531A8C
		public void method_58(SoundBank bank, float volume = 1f)
		{
			if (!this.observedPlayerView_0.HealthController.IsAlive)
			{
				return;
			}
			this.method_19(this.betterSource_3);
			float num = this.method_46(EAudioMovementState.Gear, false);
			if (this.method_29(num, false))
			{
				return;
			}
			volume *= this.method_18(EAudioMovementState.Gear) * this.Single_1;
			this.method_75(this.betterSource_3, num);
			bank.Play(this.betterSource_3, EnvironmentType.Outdoor, this.Single_6, volume, this.Single_6, false, true);
		}

		// Token: 0x0600BDDF RID: 48607 RVA: 0x0053390C File Offset: 0x00531B0C
		public void method_59(float speed = 55f)
		{
			if (Time.time - this.float_22 >= 0.6f)
			{
				float num = Mathf.InverseLerp(1f, 360f + (1f - this.GClass2981_0.PoseLevel) * 360f, this.method_60());
				SoundBank turnSoundBank = this.surfaceSet_0.TurnSoundBank;
				float volume = num * this.method_24() * turnSoundBank.BaseVolume;
				this.DefaultPlay(turnSoundBank, volume, EAudioMovementState.Turn);
				this.float_22 = Time.time;
				if (num > 0.4f)
				{
					this.method_57(volume, false);
				}
			}
		}

		// Token: 0x0600BDE0 RID: 48608 RVA: 0x001F5EF4 File Offset: 0x001F40F4
		public float method_60()
		{
			return Mathf.Max(this.method_4() ? 45f : 0f, Mathf.Abs(this.GClass2981_0.AverageRotationSpeed));
		}

		// Token: 0x0600BDE1 RID: 48609 RVA: 0x001F5F1F File Offset: 0x001F411F
		public IEnumerator method_61(EPlayerState state = EPlayerState.Sprint)
		{
			ObservedPlayerAudioController.Class2170 @class = new ObservedPlayerAudioController.Class2170(0);
			@class.observedPlayerAudioController_0 = this;
			@class.state = state;
			return @class;
		}

		// Token: 0x0600BDE2 RID: 48610 RVA: 0x001F5F35 File Offset: 0x001F4135
		public IEnumerator method_62(EPlayerState state = EPlayerState.Idle)
		{
			while (this.EPlayerState_0 == state && this.observedPlayerView_0.HealthController.IsAlive)
			{
				float num = Math.Abs(this.GClass2981_0.HandsToBodyAngleForSound);
				if (num > EFTHardSettings.Instance.TURN_ANGLE)
				{
					this.method_59(num);
					yield return new WaitForSeconds(EFTHardSettings.Instance.TURN_SOUND_DELAY);
				}
				yield return null;
			}
			yield break;
		}

		// Token: 0x0600BDE3 RID: 48611 RVA: 0x001F5F4B File Offset: 0x001F414B
		public IEnumerator method_63(EPlayerState state = EPlayerState.Run)
		{
			ObservedPlayerAudioController.Class2169 @class = new ObservedPlayerAudioController.Class2169(0);
			@class.observedPlayerAudioController_0 = this;
			@class.state = state;
			return @class;
		}

		// Token: 0x0600BDE4 RID: 48612 RVA: 0x00533998 File Offset: 0x00531B98
		public void method_64(EPhraseTrigger phraseTrigger, bool demand = false, float delay = 0f, ETagStatus mask = (ETagStatus)0, bool aggressive = false)
		{
			if (!ObservedPlayerAudioController.ephraseTrigger_0.Contains(phraseTrigger))
			{
				return;
			}
			if (!this.phraseSpeakerClass.OnDemandOnly || demand)
			{
				if (Singleton<BotEventHandler>.Instantiated)
				{
					Singleton<BotEventHandler>.Instance.SayPhrase(this.observedPlayerView_0, phraseTrigger);
				}
				if (demand)
				{
					ETagStatus etagStatus = (aggressive || this.float_17 > Time.time) ? ETagStatus.Combat : ETagStatus.Unaware;
					if (delay > 0f)
					{
						this.phraseSpeakerClass.Queue(phraseTrigger, this.observedPlayerView_0.ObservedPlayerController.HealthController.HealthStatus | mask | etagStatus, delay, demand);
						return;
					}
					this.phraseSpeakerClass.Play(phraseTrigger, this.observedPlayerView_0.ObservedPlayerController.HealthController.HealthStatus | mask | etagStatus, demand, null);
				}
				return;
			}
			Action<EPhraseTrigger, int> action = this.action_0;
			if (action == null)
			{
				return;
			}
			action(phraseTrigger, 5);
		}

		// Token: 0x0600BDE5 RID: 48613 RVA: 0x001F5F61 File Offset: 0x001F4161
		public void IncreaseAwareness(float aware = 5f)
		{
			this.float_17 = Mathf.Max(this.float_17, Time.time + aware);
		}

		// Token: 0x0600BDE6 RID: 48614 RVA: 0x00533A6C File Offset: 0x00531C6C
		[return: TupleElementNames(new string[]
		{
			"hit",
			"surfaceSound"
		})]
		public ValueTuple<bool, BaseBallistic.ESurfaceSound> method_65()
		{
			Vector3 playerColliderCenter = this.observedPlayerView_0.PlayerColliderCenter;
			float num = this.observedPlayerView_0.CharacterController.height + 0.5f;
			Vector3 endPos = playerColliderCenter + Vector3.down * num;
			BaseBallistic.ESurfaceSound item = BaseBallistic.ESurfaceSound.Concrete;
			RaycastHit raycastHit;
			if (!GClass943.GetNearestHit(playerColliderCenter, endPos, out raycastHit, num, this.layerMask_0))
			{
				return new ValueTuple<bool, BaseBallistic.ESurfaceSound>(false, item);
			}
			if (raycastHit.collider == null)
			{
				return new ValueTuple<bool, BaseBallistic.ESurfaceSound>(false, item);
			}
			BaseBallistic component = raycastHit.collider.GetComponent<BaseBallistic>();
			if (component != null)
			{
				item = component.GetSurfaceSound(raycastHit.point);
			}
			return new ValueTuple<bool, BaseBallistic.ESurfaceSound>(true, item);
		}

		// Token: 0x0600BDE7 RID: 48615 RVA: 0x00533B14 File Offset: 0x00531D14
		public void method_66(bool hit, BaseBallistic.ESurfaceSound surfaceSound)
		{
			this.bool_0 = hit;
			if (!this.bool_0)
			{
				return;
			}
			if (this.esurfaceSound_0 != surfaceSound)
			{
				this.esurfaceSound_0 = surfaceSound;
				this.surfaceSet_0 = this.dictionary_0[surfaceSound];
				this.ginterface95_0.UpdateSurface(surfaceSound);
			}
			this.bool_12 = (this.esurfaceSound_0 == BaseBallistic.ESurfaceSound.Asphalt || this.esurfaceSound_0 == BaseBallistic.ESurfaceSound.Concrete || this.esurfaceSound_0 == BaseBallistic.ESurfaceSound.Gravel || this.esurfaceSound_0 == BaseBallistic.ESurfaceSound.Soil || this.esurfaceSound_0 == BaseBallistic.ESurfaceSound.Wood || this.esurfaceSound_0 == BaseBallistic.ESurfaceSound.WoodThick || this.esurfaceSound_0 == BaseBallistic.ESurfaceSound.Puddle);
		}

		// Token: 0x0600BDE8 RID: 48616 RVA: 0x001F5F7B File Offset: 0x001F417B
		public void method_67(string profileID, EnvironmentType environmentType)
		{
			if (profileID != this.observedPlayerView_0.ProfileId)
			{
				return;
			}
			this.Environment = environmentType;
		}

		// Token: 0x0600BDE9 RID: 48617 RVA: 0x00533BA8 File Offset: 0x00531DA8
		public float GetPitchOnShot(Weapon shotWeapon)
		{
			if (shotWeapon == null)
			{
				return 1f;
			}
			float overheatFirerateMult = shotWeapon.MalfState.OverheatFirerateMult;
			float result;
			if (shotWeapon.FireMode.FireMode == Weapon.EFireMode.fullauto && overheatFirerateMult > 0f)
			{
				float num = 60f / (float)shotWeapon.FireRate;
				result = 60f / ((float)shotWeapon.FireRate * overheatFirerateMult) / num;
			}
			else
			{
				result = 1f + UnityEngine.Random.Range(-0.03f, 0.03f);
			}
			return result;
		}

		// Token: 0x0600BDEA RID: 48618 RVA: 0x00533C20 File Offset: 0x00531E20
		public float CalculateAimingVolume()
		{
			float num = 1f - this.float_35;
			float totalErgonomics = this.observedPlayerView_0.ObservedPlayerController.HandsController.TotalErgonomics;
			if (totalErgonomics > 0f)
			{
				float num2 = totalErgonomics / 100f - 1f;
				float num3 = Mathf.Clamp(num2 * num2, 0.1f, 0.2f);
				num *= num3;
			}
			return num * this.Single_7 * this.Single_1;
		}

		// Token: 0x0600BDEB RID: 48619 RVA: 0x001F5F98 File Offset: 0x001F4198
		public void method_68()
		{
			this.method_31();
		}

		// Token: 0x0600BDEC RID: 48620 RVA: 0x00533C8C File Offset: 0x00531E8C
		public void method_69(GClass3554 headphonesUpdateEvent)
		{
			HeadphonesTemplateClass template = headphonesUpdateEvent.Template;
			float num = (template != null) ? template.RolloffMultiplier : 1f;
			this.float_24 = num;
		}

		// Token: 0x0600BDED RID: 48621 RVA: 0x00533CB8 File Offset: 0x00531EB8
		public void method_70()
		{
			foreach (GClass2814.EHeadDeviceType key in GClass866<GClass2814.EHeadDeviceType>.Values)
			{
				this.dictionary_1[key] = false;
			}
		}

		// Token: 0x0600BDEE RID: 48622 RVA: 0x00533D0C File Offset: 0x00531F0C
		public void method_71()
		{
			IPlayerAnimatorEvents playerAnimatorEvents = this.GClass2981_0.PlayerAnimator.EventsDispatcher.PlayerAnimatorEvents;
			this.idropBackPackEvents_0 = playerAnimatorEvents.DropBackpackEvents;
			this.idropBackPackEvents_0.OnBackpackDropEvent += this.method_72;
		}

		// Token: 0x0600BDEF RID: 48623 RVA: 0x001F5FA0 File Offset: 0x001F41A0
		public void method_72(IAnimatorEventParameter animatorEventParameter)
		{
			this.method_58(this.soundBank_3, this.soundBank_3.RandomVolume);
		}

		// Token: 0x0600BDF0 RID: 48624 RVA: 0x001F5FB9 File Offset: 0x001F41B9
		public void method_73(float timeToMount)
		{
			this.method_58(this.soundBank_1, this.soundBank_1.RandomVolume);
		}

		// Token: 0x0600BDF1 RID: 48625 RVA: 0x001F5FD2 File Offset: 0x001F41D2
		public void method_74(float timeToUnmount)
		{
			this.method_58(this.soundBank_1, this.soundBank_1.RandomVolume);
		}

		// Token: 0x0600BDF2 RID: 48626 RVA: 0x00533D54 File Offset: 0x00531F54
		public void method_75(BetterSource source, float rolloff)
		{
			float rolloff2 = this.method_76(rolloff);
			source.SetRolloff(rolloff2);
		}

		// Token: 0x0600BDF3 RID: 48627 RVA: 0x001F5FEB File Offset: 0x001F41EB
		public float method_76(float defaultRolloff)
		{
			return defaultRolloff * this.gclass1104_0.GetRolloffMultByEnvironment(this.Environment) * this.Single_3;
		}

		// Token: 0x0600BDF4 RID: 48628 RVA: 0x00533D70 File Offset: 0x00531F70
		public void method_77()
		{
			if (this.phraseSpeakerClass != null)
			{
				this.phraseSpeakerClass.OnPhraseTold -= this.method_20;
				this.phraseSpeakerClass.OnRelease -= this.method_36;
			}
			if (this.GClass2981_0 != null)
			{
				this.GClass2981_0.OnStateChanged -= this.method_22;
				this.GClass2981_0.OnGrounded -= this.method_48;
				GClass2981 gclass2981_ = this.GClass2981_0;
				gclass2981_.OnEnterMountedState = (Action<float>)Delegate.Remove(gclass2981_.OnEnterMountedState, new Action<float>(this.method_73));
				GClass2981 gclass2981_2 = this.GClass2981_0;
				gclass2981_2.OnExitMountedState = (Action<float>)Delegate.Remove(gclass2981_2.OnExitMountedState, new Action<float>(this.method_74));
			}
			if (this.gclass2982_0 != null)
			{
				GClass2982 gclass = this.gclass2982_0;
				gclass.OnStateChanged = (Action<EPlayerState, EPlayerState>)Delegate.Remove(gclass.OnStateChanged, new Action<EPlayerState, EPlayerState>(this.method_22));
			}
			if (Singleton<BetterAudio>.Instantiated)
			{
				Singleton<BetterAudio>.Instance.ProtagonistHearingChanged -= this.method_68;
			}
			Class443.OnInitialized -= this.method_2;
			if (Class443.Controller != null)
			{
				Class443.Controller.StatusChangedEvent -= this.method_3;
			}
			Action action = this.action_2;
			if (action != null)
			{
				action();
			}
			this.action_2 = null;
			if (this.idropBackPackEvents_0 != null)
			{
				this.idropBackPackEvents_0.OnBackpackDropEvent -= this.method_72;
			}
			if (this.gclass2982_0 != null)
			{
				GClass2982 gclass2 = this.gclass2982_0;
				gclass2.OnStateChanged = (Action<EPlayerState, EPlayerState>)Delegate.Remove(gclass2.OnStateChanged, new Action<EPlayerState, EPlayerState>(this.method_22));
			}
		}

		// Token: 0x0600BDF5 RID: 48629 RVA: 0x001F6007 File Offset: 0x001F4207
		public void Dispose()
		{
			if (this.bool_14)
			{
				return;
			}
			this.bool_14 = true;
			this.method_77();
			this.method_79();
			this.method_81();
			this.method_78();
			this.method_80();
		}

		// Token: 0x0600BDF6 RID: 48630 RVA: 0x001F6037 File Offset: 0x001F4237
		public void method_78()
		{
			if (this.phraseSpeakerClass == null)
			{
				return;
			}
			this.phraseSpeakerClass.Shut();
			this.phraseSpeakerClass.Clip = null;
			this.phraseSpeakerClass.OnDestroy();
			this.phraseSpeakerClass = null;
		}

		// Token: 0x0600BDF7 RID: 48631 RVA: 0x001F606B File Offset: 0x001F426B
		public void method_79()
		{
			this.method_82(ref this.coroutine_0);
			this.method_82(ref this.coroutine_1);
			this.method_82(ref this.coroutine_2);
			this.method_82(ref this.coroutine_3);
		}

		// Token: 0x0600BDF8 RID: 48632 RVA: 0x001F609D File Offset: 0x001F429D
		public void method_80()
		{
			this.method_52();
			this.ReleaseSearchSource();
			this.method_51();
			this.method_37();
		}

		// Token: 0x0600BDF9 RID: 48633 RVA: 0x00533F18 File Offset: 0x00532118
		public void method_81()
		{
			GClass2681 gclass = this.gclass2681_0;
			if (gclass != null)
			{
				gclass.Dispose();
			}
			GClass2681 gclass2 = this.gclass2681_1;
			if (gclass2 != null)
			{
				gclass2.Dispose();
			}
			GClass2681 gclass3 = this.gclass2681_2;
			if (gclass3 != null)
			{
				gclass3.Dispose();
			}
			GInterface95 ginterface = this.ginterface95_0;
			if (ginterface != null)
			{
				ginterface.Dispose();
			}
			GInterface268 ginterface2 = this.ginterface268_0;
			if (ginterface2 == null)
			{
				return;
			}
			ginterface2.Dispose();
		}

		// Token: 0x0600BDFA RID: 48634 RVA: 0x001F60B7 File Offset: 0x001F42B7
		public void method_82(ref Coroutine coroutine)
		{
			if (coroutine == null)
			{
				return;
			}
			base.StopCoroutine(coroutine);
			coroutine = null;
		}

		// Token: 0x04009723 RID: 38691
		[CompilerGenerated]
		private EnvironmentType environmentType_0;

		// Token: 0x04009724 RID: 38692
		[CompilerGenerated]
		private BaseSoundPlayer.SoundElement soundElement_0;

		// Token: 0x04009725 RID: 38693
		[CompilerGenerated]
		private BaseSoundPlayer.SoundElement soundElement_1;

		// Token: 0x04009726 RID: 38694
		[CompilerGenerated]
		private Action<EPhraseTrigger, int> action_0;

		// Token: 0x04009727 RID: 38695
		private static readonly EPhraseTrigger[] ephraseTrigger_0 = new EPhraseTrigger[]
		{
			EPhraseTrigger.OnAgony,
			EPhraseTrigger.OnBeingHurt,
			EPhraseTrigger.OnBreath,
			EPhraseTrigger.OnDeath
		};

		// Token: 0x04009728 RID: 38696
		private const float float_0 = 60f;

		// Token: 0x04009729 RID: 38697
		private const int int_0 = 2;

		// Token: 0x0400972A RID: 38698
		private const float float_1 = 5f;

		// Token: 0x0400972B RID: 38699
		private const float float_2 = 0.01f;

		// Token: 0x0400972C RID: 38700
		private const float float_3 = 1f;

		// Token: 0x0400972D RID: 38701
		private const float float_4 = 0.4f;

		// Token: 0x0400972E RID: 38702
		private const float float_5 = 0.2f;

		// Token: 0x0400972F RID: 38703
		private const float float_6 = 0.14f;

		// Token: 0x04009730 RID: 38704
		private const float float_7 = 2.5f;

		// Token: 0x04009731 RID: 38705
		private const float float_8 = 0.6f;

		// Token: 0x04009732 RID: 38706
		private const float float_9 = 0.5f;

		// Token: 0x04009733 RID: 38707
		private const float float_10 = 4f;

		// Token: 0x04009734 RID: 38708
		private const float float_11 = 1f;

		// Token: 0x04009735 RID: 38709
		private const float float_12 = 0.5f;

		// Token: 0x04009736 RID: 38710
		private const float float_13 = 0.05f;

		// Token: 0x04009737 RID: 38711
		private const float float_14 = 0.2f;

		// Token: 0x04009738 RID: 38712
		private readonly Vector3 vector3_0 = new Vector3(0f, 1.2f, 0f);

		// Token: 0x04009739 RID: 38713
		private ObservedPlayerView observedPlayerView_0;

		// Token: 0x0400973A RID: 38714
		private bool bool_0;

		// Token: 0x0400973B RID: 38715
		private float float_15 = -1f;

		// Token: 0x0400973C RID: 38716
		private float float_16;

		// Token: 0x0400973D RID: 38717
		private BaseBallistic.ESurfaceSound esurfaceSound_0;

		// Token: 0x0400973E RID: 38718
		private LayerMask layerMask_0;

		// Token: 0x0400973F RID: 38719
		private PhraseSpeakerClass phraseSpeakerClass;

		// Token: 0x04009740 RID: 38720
		private float float_17;

		// Token: 0x04009741 RID: 38721
		private bool bool_1;

		// Token: 0x04009742 RID: 38722
		private bool bool_2;

		// Token: 0x04009743 RID: 38723
		private BetterSource betterSource_0;

		// Token: 0x04009744 RID: 38724
		private BetterSource betterSource_1;

		// Token: 0x04009745 RID: 38725
		private BetterSource betterSource_2;

		// Token: 0x04009746 RID: 38726
		private bool bool_3 = true;

		// Token: 0x04009747 RID: 38727
		private Sounds sounds_0;

		// Token: 0x04009748 RID: 38728
		private AudioClip audioClip_0;

		// Token: 0x04009749 RID: 38729
		private bool bool_4;

		// Token: 0x0400974A RID: 38730
		private bool bool_5;

		// Token: 0x0400974B RID: 38731
		private bool bool_6;

		// Token: 0x0400974C RID: 38732
		private AudioClip audioClip_1;

		// Token: 0x0400974D RID: 38733
		private AudioClip audioClip_2;

		// Token: 0x0400974E RID: 38734
		private AudioClip audioClip_3;

		// Token: 0x0400974F RID: 38735
		private AudioClip audioClip_4;

		// Token: 0x04009750 RID: 38736
		private AudioClip audioClip_5;

		// Token: 0x04009751 RID: 38737
		private AudioClip audioClip_6;

		// Token: 0x04009752 RID: 38738
		private AudioClip audioClip_7;

		// Token: 0x04009753 RID: 38739
		private Dictionary<BaseBallistic.ESurfaceSound, SurfaceSet> dictionary_0;

		// Token: 0x04009754 RID: 38740
		private SurfaceSet surfaceSet_0;

		// Token: 0x04009755 RID: 38741
		private SoundBank soundBank_0;

		// Token: 0x04009756 RID: 38742
		private SoundBank soundBank_1;

		// Token: 0x04009757 RID: 38743
		private SoundBank soundBank_2;

		// Token: 0x04009758 RID: 38744
		private SoundBank soundBank_3;

		// Token: 0x04009759 RID: 38745
		private Coroutine coroutine_0;

		// Token: 0x0400975A RID: 38746
		private Coroutine coroutine_1;

		// Token: 0x0400975B RID: 38747
		private Coroutine coroutine_2;

		// Token: 0x0400975C RID: 38748
		private Coroutine coroutine_3;

		// Token: 0x0400975D RID: 38749
		private bool bool_7;

		// Token: 0x0400975E RID: 38750
		private float float_18;

		// Token: 0x0400975F RID: 38751
		private bool bool_8;

		// Token: 0x04009760 RID: 38752
		private float float_19;

		// Token: 0x04009761 RID: 38753
		private float float_20;

		// Token: 0x04009762 RID: 38754
		private float float_21;

		// Token: 0x04009763 RID: 38755
		private Dictionary<GClass2814.EHeadDeviceType, bool> dictionary_1 = new Dictionary<GClass2814.EHeadDeviceType, bool>();

		// Token: 0x04009764 RID: 38756
		private float float_22;

		// Token: 0x04009765 RID: 38757
		private float float_23;

		// Token: 0x04009766 RID: 38758
		private bool bool_9;

		// Token: 0x04009767 RID: 38759
		private Action action_1;

		// Token: 0x04009768 RID: 38760
		private ETagStatus etagStatus_0;

		// Token: 0x04009769 RID: 38761
		private float float_24 = 1f;

		// Token: 0x0400976A RID: 38762
		private bool bool_10;

		// Token: 0x0400976B RID: 38763
		private float float_25;

		// Token: 0x0400976C RID: 38764
		private float float_26;

		// Token: 0x0400976D RID: 38765
		private float float_27;

		// Token: 0x0400976E RID: 38766
		private float float_28 = 1f;

		// Token: 0x0400976F RID: 38767
		private bool bool_11;

		// Token: 0x04009770 RID: 38768
		private float float_29;

		// Token: 0x04009771 RID: 38769
		private GenericEventTranslator genericEventTranslator_0;

		// Token: 0x04009772 RID: 38770
		private bool bool_12;

		// Token: 0x04009773 RID: 38771
		private float float_30 = 0.6f;

		// Token: 0x04009774 RID: 38772
		private float float_31;

		// Token: 0x04009775 RID: 38773
		private float float_32;

		// Token: 0x04009776 RID: 38774
		private float float_33;

		// Token: 0x04009777 RID: 38775
		private float float_34;

		// Token: 0x04009778 RID: 38776
		private float float_35;

		// Token: 0x04009779 RID: 38777
		private GClass2982 gclass2982_0;

		// Token: 0x0400977A RID: 38778
		private GInterface95 ginterface95_0 = new GClass1183();

		// Token: 0x0400977B RID: 38779
		private GClass2681 gclass2681_0;

		// Token: 0x0400977C RID: 38780
		private GClass2681 gclass2681_1;

		// Token: 0x0400977D RID: 38781
		private GClass2681 gclass2681_2;

		// Token: 0x0400977E RID: 38782
		private BetterSource betterSource_3;

		// Token: 0x0400977F RID: 38783
		private GInterface268 ginterface268_0;

		// Token: 0x04009780 RID: 38784
		private Action action_2;

		// Token: 0x04009781 RID: 38785
		private bool bool_13;

		// Token: 0x04009782 RID: 38786
		private bool bool_14;

		// Token: 0x04009783 RID: 38787
		private readonly WaitForSeconds waitForSeconds_0 = new WaitForSeconds(0.05f);

		// Token: 0x04009784 RID: 38788
		private GClass885 gclass885_0;

		// Token: 0x04009785 RID: 38789
		private IDropBackPackEvents idropBackPackEvents_0;

		// Token: 0x04009786 RID: 38790
		private GClass1180 gclass1180_0;

		// Token: 0x04009787 RID: 38791
		private int int_1;

		// Token: 0x04009788 RID: 38792
		private readonly Dictionary<EAudioMovementState, float> dictionary_2 = new Dictionary<EAudioMovementState, float>();

		// Token: 0x04009789 RID: 38793
		private GClass1096.GClass1104 gclass1104_0 = new GClass1096.GClass1104();

		// Token: 0x0400978A RID: 38794
		private bool bool_15;
	}
}
