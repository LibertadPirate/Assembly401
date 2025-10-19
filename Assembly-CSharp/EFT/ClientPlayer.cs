using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using BitPacking;
using Comfort.Common;
using ComponentAce.Compression.Libs.zlib;
using Dissonance;
using Dissonance.Networking.Client;
using EFT.Ballistics;
using EFT.Communications;
using EFT.GlobalEvents;
using EFT.Interactive;
using EFT.Interactive.SecretExfiltrations;
using EFT.InventoryLogic;
using EFT.InventoryLogic.Operations;
using EFT.Network;
using EFT.NetworkPackets;
using EFT.NextObservedPlayer;
using EFT.Quests;
using EFT.SynchronizableObjects;
using EFT.Vehicle;
using JetBrains.Annotations;
using JsonType;
using UnityEngine;
using UnityEngine.Audio;

namespace EFT
{
	// Token: 0x020012A7 RID: 4775
	[UsedImplicitly]
	public class ClientPlayer : NetworkPlayer
	{
		// Token: 0x060098AF RID: 39087 RVA: 0x004C5990 File Offset: 0x004C3B90
		public static T smethod_3<T>(ClientGameWorld gameWorld, Interface13 game, int playerId, Vector3 position, IFrameIndexer frameIndexer, ClientPlayer.GDelegate74 sendDelegate, int sendRateFramesLimit, EUpdateQueue updateQueue, Player.EUpdateMode armsUpdateMode, Player.EUpdateMode bodyUpdateMode, CharacterControllerSpawner.Mode characterControllerMode, IBackEndSession session, VoipSettingsClass voipSettings, ERaidMode raidMode) where T : ClientPlayer
		{
			ClientPlayer.Class1708<T> @class = new ClientPlayer.Class1708<T>();
			@class.player = NetworkPlayer.smethod_2<T>(gameWorld, ResourceKeyManagerAbstractClass.PLAYER_BUNDLE_NAME, playerId, position, "Player_", frameIndexer, updateQueue, armsUpdateMode, bodyUpdateMode, characterControllerMode, new Func<float>(ClientPlayer.Class1692<T>.class1692_0.method_0), new Func<float>(ClientPlayer.Class1692<T>.class1692_0.method_1), false, false);
			@class.player.interface13_0 = game;
			@class.player.IsYourPlayer = true;
			@class.player.iDataSender = new ClientPlayer.GClass2351(@class.player, sendDelegate, sendRateFramesLimit);
			@class.player._fbbik.solver.Quick = true;
			@class.player.iBackEndSession = session;
			@class.player.vector3_0 = position;
			@class.player.voipSettingsClass = voipSettings;
			@class.player.clientGameWorld_0 = gameWorld;
			GlobalEventHandlerClass instance = GlobalEventHandlerClass.Instance;
			@class.player.action_3 = instance.SubscribeOnEvent<BaseReconnectEvent>(new Action<BaseReconnectEvent>(@class.method_0));
			@class.player.action_0 = instance.SubscribeOnEvent<GClass3563>(new Action<GClass3563>(@class.method_1));
			T t = @class.player;
			t.action_0 = (Action)Delegate.Combine(t.action_0, instance.SubscribeOnEvent<GClass3548>(new Action<GClass3548>(@class.method_2)));
			@class.player.action_1 = instance.SubscribeOnEvent<SyncClientEventState>(new Action<SyncClientEventState>(@class.method_3));
			@class.player.action_2 = instance.SubscribeOnEvent<SeasonsReconnectEvent>(new Action<SeasonsReconnectEvent>(@class.method_4));
			@class.player.eraidMode_0 = raidMode;
			return @class.player;
		}

		// Token: 0x170016DC RID: 5852
		// (get) Token: 0x060098B0 RID: 39088 RVA: 0x001DD5B3 File Offset: 0x001DB7B3
		// (set) Token: 0x060098B1 RID: 39089 RVA: 0x001DD5BD File Offset: 0x001DB7BD
		public static bool RTTEnabled
		{
			get
			{
				return ClientPlayer.queue_0 != null;
			}
			set
			{
				if (value)
				{
					if (ClientPlayer.queue_0 == null)
					{
						ClientPlayer.queue_0 = new Queue<Tuple<ushort, DateTime>>();
						return;
					}
				}
				else
				{
					ClientPlayer.queue_0 = null;
				}
			}
		}

		// Token: 0x170016DD RID: 5853
		// (get) Token: 0x060098B2 RID: 39090 RVA: 0x001DD5DA File Offset: 0x001DB7DA
		public override Player.PlayerInventoryController InventoryController
		{
			get
			{
				return this.class2443_0;
			}
		}

		// Token: 0x060098B3 RID: 39091 RVA: 0x001DD5E2 File Offset: 0x001DB7E2
		public ClientPlayer.IDataSender GetDataSender()
		{
			return this.iDataSender;
		}

		// Token: 0x170016DE RID: 5854
		// (get) Token: 0x060098B4 RID: 39092 RVA: 0x001DD5EA File Offset: 0x001DB7EA
		public long UnprocessedCriticalPackets
		{
			get
			{
				return this.long_0 - this.long_1;
			}
		}

		// Token: 0x170016DF RID: 5855
		// (get) Token: 0x060098B5 RID: 39093 RVA: 0x001DD5F9 File Offset: 0x001DB7F9
		public float Single_2
		{
			get
			{
				return this.gclass836_0.Sum;
			}
		}

		// Token: 0x170016E0 RID: 5856
		// (get) Token: 0x060098B6 RID: 39094 RVA: 0x001DD606 File Offset: 0x001DB806
		public int UnprocessedCriticalPacketsTimeMs
		{
			get
			{
				return (int)(this.Single_2 * 1000f);
			}
		}

		// Token: 0x170016E1 RID: 5857
		// (get) Token: 0x060098B7 RID: 39095 RVA: 0x001DD615 File Offset: 0x001DB815
		// (set) Token: 0x060098B8 RID: 39096 RVA: 0x001DD618 File Offset: 0x001DB818
		public override bool IsVisible
		{
			get
			{
				return true;
			}
			set
			{
			}
		}

		// Token: 0x170016E2 RID: 5858
		// (get) Token: 0x060098B9 RID: 39097 RVA: 0x001DD61A File Offset: 0x001DB81A
		public bool IsWaitingForNetworkCallback
		{
			get
			{
				return this.dictionary_0.Count > 0 || this.dictionary_1.Count > 0;
			}
		}

		// Token: 0x060098BA RID: 39098 RVA: 0x004C5B84 File Offset: 0x004C3D84
		public uint method_163()
		{
			uint num2;
			do
			{
				uint num = this.uint_0 + 1U;
				this.uint_0 = num;
				num2 = num;
			}
			while (this.dictionary_0.ContainsKey(num2));
			return num2;
		}

		// Token: 0x060098BB RID: 39099 RVA: 0x001DD63A File Offset: 0x001DB83A
		public override void FixedUpdateTick()
		{
			if (this.DeferredNetworkMessage.Enabled)
			{
				return;
			}
			this.method_179();
			base.FixedUpdateTick();
		}

		// Token: 0x060098BC RID: 39100 RVA: 0x001DD656 File Offset: 0x001DB856
		public override void ComplexLateUpdate(EUpdateQueue queue, float deltaTime)
		{
			base.ComplexLateUpdate(queue, deltaTime);
			if (this.TranslateNetCommands && base.UpdateQueue == queue)
			{
				this.method_168();
				this.iDataSender.Dispatch();
			}
		}

		// Token: 0x060098BD RID: 39101 RVA: 0x001DD682 File Offset: 0x001DB882
		public override void LateUpdate()
		{
			if (this.DeferredNetworkMessage.Enabled)
			{
				return;
			}
			base.LateUpdate();
		}

		// Token: 0x170016E3 RID: 5859
		// (get) Token: 0x060098BE RID: 39102 RVA: 0x001DD698 File Offset: 0x001DB898
		// (set) Token: 0x060098BF RID: 39103 RVA: 0x004C5BB8 File Offset: 0x004C3DB8
		public override Player.AbstractHandsController HandsController
		{
			get
			{
				return base.HandsController;
			}
			set
			{
				base.HandsController = value;
				PlayerAnimator.EWeaponAnimationType weaponAnimationType = base.GetWeaponAnimationType(this._handsController);
				base.MovementContext.PlayerAnimatorSetWeaponId(weaponAnimationType);
			}
		}

		// Token: 0x060098C0 RID: 39104 RVA: 0x004C5BE8 File Offset: 0x004C3DE8
		public override void CreateMovementContext()
		{
			LayerMask movement_MASK = EFTHardSettings.Instance.MOVEMENT_MASK;
			this.gclass2109_0 = GClass2109.Create(this, new Func<IAnimator>(base.GetBodyAnimatorCommon), new Func<ICharacterController>(base.GetCharacterControllerCommon), movement_MASK);
			base.MovementContext = this.gclass2109_0;
			this.gclass2109_0.OnCharacterControllerSpeedLimitChanged += this.method_202;
		}

		// Token: 0x060098C1 RID: 39105 RVA: 0x004C5C48 File Offset: 0x004C3E48
		public override void KillMe(EBodyPartColliderType colliderType, float damage)
		{
			base.KillMe(colliderType, damage);
			this.gstruct210_0.DevelopKillMePacket = new GStruct200?(new GStruct200
			{
				Part = colliderType,
				Damage = damage
			});
		}

		// Token: 0x060098C2 RID: 39106 RVA: 0x004C5C88 File Offset: 0x004C3E88
		public override void DevelopResetDiscardLimits()
		{
			base.DevelopResetDiscardLimits();
			this.gstruct210_0.DevelopResetDiscardLimits = new GStruct201?(default(GStruct201));
		}

		// Token: 0x060098C3 RID: 39107 RVA: 0x004C5CB4 File Offset: 0x004C3EB4
		public override void DevelopSetEncodedRadioTransmitter(bool value)
		{
			this.gstruct210_0.DevelopSetEncodedRadioTransmitter = new GStruct204?(new GStruct204
			{
				IsEncoded = value
			});
		}

		// Token: 0x060098C4 RID: 39108 RVA: 0x001DD6A0 File Offset: 0x001DB8A0
		public override void GetRadioTransmitterStatusFromServer()
		{
			this.interface13_0.GetRadioTransmitterData(base.Profile.Id);
		}

		// Token: 0x060098C5 RID: 39109 RVA: 0x001DD6B8 File Offset: 0x001DB8B8
		public void GetTraderServicesDataFromServer(string traderId)
		{
			this.interface13_0.GetTraderServicesData(base.Profile.Id, traderId);
		}

		// Token: 0x060098C6 RID: 39110 RVA: 0x001DD6D1 File Offset: 0x001DB8D1
		public void SendCommonEventData(ArraySegment<byte> segment)
		{
			((Interface13)Singleton<AbstractGame>.Instance).SendCommonEventData(segment);
		}

		// Token: 0x060098C7 RID: 39111 RVA: 0x004C5CE4 File Offset: 0x004C3EE4
		public void ReceiveTraderServicesDataFromServer(byte[] packet)
		{
			Dictionary<ETraderServiceType, BackendConfigSettingsClass.ServiceData> servicesData = Singleton<BackendConfigSettingsClass>.Instance.ServicesData;
			GClass1283 gclass = PacketToEFTReaderAbstractClass.Get(packet);
			gclass.ReadString();
			int num = gclass.ReadInt();
			if (num == 0)
			{
				return;
			}
			for (int i = 0; i < num; i++)
			{
				TraderServicesClass traderServicesClass = gclass.ReadEFTTraderServiceAvailabilityData();
				BackendConfigSettingsClass.ServiceData serviceData = new BackendConfigSettingsClass.ServiceData(traderServicesClass, null);
				BackendConfigSettingsClass.ServiceData serviceData2;
				if (servicesData.TryGetValue(serviceData.ServiceType, out serviceData2))
				{
					servicesData[serviceData.ServiceType] = serviceData;
				}
				else
				{
					servicesData.Add(serviceData.ServiceType, serviceData);
				}
				Profile.TraderInfo traderInfo;
				if (!base.Profile.TradersInfo.TryGetValue(serviceData.TraderId, out traderInfo))
				{
					UnityEngine.Debug.LogError(string.Format("Can't find trader with id: {0}", serviceData.TraderId));
				}
				else
				{
					traderInfo.SetServiceAvailability(serviceData.ServiceType, traderServicesClass.CanAfford, traderServicesClass.WasPurchasedInThisRaid);
				}
			}
			gclass.Dispose();
		}

		// Token: 0x060098C8 RID: 39112 RVA: 0x004C5DC4 File Offset: 0x004C3FC4
		public override void DevelopSetActiveLighthouseTraderZoneDebug(bool value)
		{
			this.gstruct210_0.DevelopSetActiveLighthouseTraderZoneDebug = new GStruct205?(new GStruct205
			{
				Active = value
			});
		}

		// Token: 0x060098C9 RID: 39113 RVA: 0x004C5DF4 File Offset: 0x004C3FF4
		public override void KillAIs()
		{
			this.gstruct210_0.DevelopKillAllAIs = new GStruct194?(default(GStruct194));
		}

		// Token: 0x060098CA RID: 39114 RVA: 0x004C5E1C File Offset: 0x004C401C
		public override void SetEventState(EEventState eventState)
		{
			this.gstruct210_0.DevelopStartEvent = new GStruct196?(new GStruct196
			{
				EventState = eventState
			});
			HalloweenEventControllerClass.Instance.SetEventState(eventState, false);
		}

		// Token: 0x060098CB RID: 39115 RVA: 0x004C5E58 File Offset: 0x004C4058
		public override void SpawnAI(int count)
		{
			this.gstruct210_0.DevelopSpawnAI = new GStruct195?(new GStruct195
			{
				Count = count
			});
		}

		// Token: 0x060098CC RID: 39116 RVA: 0x001DD6E3 File Offset: 0x001DB8E3
		public override void DevelopUnlockDoors(bool open)
		{
		}

		// Token: 0x060098CD RID: 39117 RVA: 0x001DD6E5 File Offset: 0x001DB8E5
		public override void PauseAllEffectsOnPlayer()
		{
			this.gclass3012_0.PauseAllEffects();
		}

		// Token: 0x060098CE RID: 39118 RVA: 0x001DD6F2 File Offset: 0x001DB8F2
		public override void UnpauseAllEffectsOnPlayer()
		{
			this.gclass3012_0.UnpauseAllEffects();
		}

		// Token: 0x060098CF RID: 39119 RVA: 0x001DD6FF File Offset: 0x001DB8FF
		public override void TriggerPhraseCommand(EPhraseTrigger phrase, int netPhraseId)
		{
			this.gstruct210_0.SetPhraseCommand(phrase, netPhraseId);
			base.TriggerPhraseCommand(phrase, netPhraseId);
		}

		// Token: 0x060098D0 RID: 39120 RVA: 0x001DD716 File Offset: 0x001DB916
		public override void OnPhraseTold(EPhraseTrigger @event, TaggedClip clip, TagBank bank, PhraseSpeakerClass speaker)
		{
			this.gstruct210_0.SetPhraseCommand(@event, clip.NetId);
			base.OnPhraseTold(@event, clip, bank, speaker);
		}

		// Token: 0x060098D1 RID: 39121 RVA: 0x001DD735 File Offset: 0x001DB935
		public override void ManageAggressor(DamageInfoStruct damageInfo, EBodyPart bodyPart, EBodyPartColliderType colliderType)
		{
		}

		// Token: 0x060098D2 RID: 39122 RVA: 0x004C5E88 File Offset: 0x004C4088
		public override void ShowStringNotification(string message)
		{
			NotificationManagerClass.DisplayMessageNotification(message, ENotificationDurationType.Infinite, ENotificationIconType.Default, null);
			UnityEngine.Debug.Log("Server message: " + message);
		}

		// Token: 0x060098D3 RID: 39123 RVA: 0x001DD737 File Offset: 0x001DB937
		public void method_164(GClass3563 endCutsceneEvent)
		{
			this.bool_1 = false;
			this.bool_2 = true;
			this.struct556_0.calledOnSceneName = endCutsceneEvent.SceneName;
			this.struct556_0.cutseneID = endCutsceneEvent.CutsceneID;
		}

		// Token: 0x060098D4 RID: 39124 RVA: 0x004C5EB8 File Offset: 0x004C40B8
		public void method_165(GClass3548 cutsceneEvent)
		{
			this.bool_1 = true;
			this.gstruct210_0.CutsceneEndedPacket = new GStruct186?(new GStruct186
			{
				CutsceneSceneNameHash = 0,
				CutsceneID = 0,
				IsStarted = true
			});
		}

		// Token: 0x060098D5 RID: 39125 RVA: 0x004C5F00 File Offset: 0x004C4100
		[Conditional("CONSOLE")]
		[Conditional("DEBUG")]
		public void method_166()
		{
			float speedLimit = this._characterController.SpeedLimit;
			if (speedLimit >= 0f && !GClass4062.enabled && !base.MovementContext.IsOnPlatformWithCooldown && base.BtrState <= EPlayerBtrState.Approach && this._characterController.IsSpeedLimitWasEnabledAtTheFrame && !this.bool_1 && !this.bool_2)
			{
				float num = GClass2175.CalculateDistance(this.vector3_0, base.MovementContext.TransformPosition, false);
				float num2 = GClass2175.CalculateSpeed(num, this.LastDeltaTime);
				if ((double)num2 > (double)speedLimit + 0.01)
				{
					UnityEngine.Debug.LogError(string.Format("[{0}] | critical={1}: Too high speed: speed={2} SpeedLimit={3} distance={4} LastDeltaTime={5} CurrentState={6} Strength.Level={7} WalkSpeedLimit={8} _lastPosition={9} Position={10} IsExtraPrecisionMovement:{11}", new object[]
					{
						this.gstruct210_0.FrameId,
						this.gstruct210_0.HasCriticalData,
						num2,
						speedLimit,
						num,
						this.LastDeltaTime,
						base.MovementContext.CurrentState.Name,
						base.Skills.Strength.Level,
						this.Physical.WalkSpeedLimit,
						this.vector3_0.ToString("F4"),
						base.MovementContext.TransformPosition.ToString("F4"),
						this.gstruct210_0.IsExtraPrecisionMovement
					}));
				}
			}
			this.vector3_0 = base.MovementContext.TransformPosition;
		}

		// Token: 0x060098D6 RID: 39126 RVA: 0x004C60A8 File Offset: 0x004C42A8
		public void method_167()
		{
			if (this.bool_6 && !this.gstruct210_1.HasCriticalData)
			{
				GStruct210 gstruct = this.gstruct210_0;
				this.gstruct210_0 = default(GStruct210);
				this.gstruct210_0.HasCriticalData = true;
				this.gstruct210_0.MovementInfoPacket = this.gstruct210_1.MovementInfoPacket;
				this.gstruct210_0.MovementInfoPacket.ClearCommandRelatedData();
				this.method_172(0f);
				this.gstruct210_0 = gstruct;
				return;
			}
		}

		// Token: 0x060098D7 RID: 39127 RVA: 0x004C6124 File Offset: 0x004C4324
		public void method_168()
		{
			this.method_173();
			this.gstruct210_0.Set(this._handsChangePacket);
			ClientFirearmController clientFirearmController = this.HandsController as ClientFirearmController;
			ClientGrenadeHandsController clientGrenadeHandsController = this.HandsController as ClientGrenadeHandsController;
			ClientKnifeController clientKnifeController = this.HandsController as ClientKnifeController;
			ClientQuickGrenadeThrowHandsController clientQuickGrenadeThrowHandsController = this.HandsController as ClientQuickGrenadeThrowHandsController;
			ClientQuickKnifeKickController clientQuickKnifeKickController = this.HandsController as ClientQuickKnifeKickController;
			ClientEmptyHandsController clientEmptyHandsController = this.HandsController as ClientEmptyHandsController;
			if (clientFirearmController != null)
			{
				this.gstruct210_0.Set(clientFirearmController.FirearmPacket);
				this.gstruct210_0.ViewPacket.WeaponOverlap = Mathf.Clamp(clientFirearmController.OverlapValue, 0f, 1f);
				clientFirearmController.FirearmPacket = default(GStruct243);
			}
			else if (clientGrenadeHandsController != null)
			{
				this.gstruct210_0.Set(clientGrenadeHandsController.GrenadePacket);
				clientGrenadeHandsController.GrenadePacket = default(GrenadePacketStruct);
			}
			else if (clientKnifeController != null)
			{
				this.gstruct210_0.Set(clientKnifeController.KnifePacket);
				clientKnifeController.KnifePacket = default(GStruct380);
			}
			else if (clientQuickGrenadeThrowHandsController != null)
			{
				this.gstruct210_0.Set(clientQuickGrenadeThrowHandsController.GrenadePacket);
				clientQuickGrenadeThrowHandsController.GrenadePacket = default(GrenadePacketStruct);
			}
			else if (clientQuickKnifeKickController != null)
			{
				this.gstruct210_0.Set(clientQuickKnifeKickController.KnifePacket);
				clientQuickKnifeKickController.KnifePacket = default(GStruct380);
			}
			else if (clientEmptyHandsController != null)
			{
				this.gstruct210_0.Set(clientEmptyHandsController.EmptyHandPacket);
				clientEmptyHandsController.EmptyHandPacket = default(GStruct371);
			}
			else
			{
				this.method_169();
			}
			this.gstruct210_0.VoipState = base.VoipState;
			this.gstruct210_0.IsTalked = this.Boolean_1;
			if (this.bool_2)
			{
				this.gstruct210_0.CutsceneEndedPacket = new GStruct186?(new GStruct186
				{
					CutsceneSceneNameHash = this.struct556_0.calledOnSceneName.GetHashCode(),
					CutsceneID = this.struct556_0.cutseneID,
					IsStarted = false,
					TransformPosition = base.MovementContext.TransformPosition
				});
				this.bool_2 = false;
			}
			this._handsChangePacket = default(GStruct234);
			this.method_172(this.LastDeltaTime);
		}

		// Token: 0x060098D8 RID: 39128 RVA: 0x001DD769 File Offset: 0x001DB969
		public void method_169()
		{
			if (this.HandsController is ClientPortableRangeFinderController)
			{
				this.method_170();
			}
			if (this.HandsController is ClientRadioTransmitterController)
			{
				this.method_171();
			}
		}

		// Token: 0x060098D9 RID: 39129 RVA: 0x004C6364 File Offset: 0x004C4564
		public void method_170()
		{
			ClientPortableRangeFinderController clientPortableRangeFinderController = this.HandsController as ClientPortableRangeFinderController;
			this.gstruct210_0.Set(clientPortableRangeFinderController.UsableItemPacket);
			clientPortableRangeFinderController.UsableItemPacket = default(GStruct391);
		}

		// Token: 0x060098DA RID: 39130 RVA: 0x004C639C File Offset: 0x004C459C
		public void method_171()
		{
			ClientRadioTransmitterController clientRadioTransmitterController = this.HandsController as ClientRadioTransmitterController;
			this.gstruct210_0.Set(clientRadioTransmitterController.UsableItemPacket);
			clientRadioTransmitterController.UsableItemPacket = default(GStruct391);
		}

		// Token: 0x060098DB RID: 39131 RVA: 0x004C63D4 File Offset: 0x004C45D4
		public void method_172(float deltaTime)
		{
			IFrameIndexer frameIndexer = base.FrameIndexer;
			ulong localIndex = frameIndexer.LocalIndex;
			frameIndexer.LocalIndex = localIndex + 1UL;
			this.gstruct210_0.FrameId = base.FrameIndexer.LocalIndex;
			this.gstruct210_0.RTT = this.method_180();
			if (!this.bool_7 && deltaTime > Mathf.Epsilon && deltaTime < 0.008333334f)
			{
				this.bool_7 = true;
			}
			this.gstruct210_0.IsExtraPrecisionMovement = (this.bool_7 || this.gstruct210_0.MovementInfoPacket.FullPositionSync);
			this.iDataSender.Send(ref this.gstruct210_0, deltaTime, this.float_2, this.clientGameWorld_0.LastServerWorldTime);
			if (this.gstruct210_0.HasCriticalData)
			{
				this.bool_7 = false;
				this.long_0 += 1L;
				this.gclass836_0.Enqueue(this.gstruct210_0.DeltaTimeFromLastCriticalPacket);
			}
			this.gstruct210_1 = this.gstruct210_0;
			this.bool_6 = true;
			this.gstruct210_0 = default(GStruct210);
		}

		// Token: 0x060098DC RID: 39132 RVA: 0x004C64EC File Offset: 0x004C46EC
		public void method_173()
		{
			if (this.bool_1)
			{
				this.bool_5 = true;
				this.float_4 = Time.time;
				this.movementInfoPacketStruct.AnimatorStateIndex = 6;
				this.movementInfoPacketStruct.EPlayerState = EPlayerState.Idle;
				this.gstruct210_0.Set(this.movementInfoPacketStruct);
				this.bool_4 = true;
				this.bool_5 = true;
				this.gstruct215_0 = default(GStruct215);
				this.playerInteractPacket = default(PlayerInteractPacket);
				this.gstruct216_0 = default(GStruct216);
				this.transitInteractionPacketStruct = default(TransitInteractionPacketStruct);
				this.interactPacketStruct = default(InteractPacketStruct);
				this.stationaryPacketStruct = default(StationaryPacketStruct);
				this._lootInteractionPacket = default(GStruct228);
				this.gstruct221_0 = default(GStruct221);
				return;
			}
			if (!this.bool_5 && Time.time - this.float_4 > 2.17f)
			{
				this.bool_5 = true;
			}
			MovementInfoPacketStruct movementInfoPacket = new MovementInfoPacketStruct(base.MovementContext.CurrentState.Name, base.CurrentAnimatorStateIndex, base.MovementContext.SmoothedPoseLevel, base.MovementContext.ClampSpeed(base.MovementContext.SmoothedCharacterMovementSpeed), base.MovementContext.InMountState ? base.MovementContext.MountedSmoothedTilt : base.MovementContext.SmoothedTilt, base.MovementContext.Step, base.MovementContext.BlindFire, this.gstruct215_0, this.playerInteractPacket, this.gstruct216_0, this.transitInteractionPacketStruct, this.interactPacketStruct, this._lootInteractionPacket, this.stationaryPacketStruct, this.gstruct221_0, base.MovementContext.SoftSurface, base.MovementContext.LeftStanceController.LastAnimValue, this.HeadRotation, this.Physical.SerializationStruct, this.bool_4, (int)base.MovementContext.DiscreteDirection, base.MovementContext.IsGrounded, base.MovementContext.SurfaceNormal, base.MovementContext.PlayerSurfaceUpAlignNormal, base.MovementContext.AutoVaultingSettingEnabled, this.gstruct223_0, this.gstruct225_0, this.gstruct226_0, this.mountingPacketStruct, this.gstruct224_0);
			if (this.bool_5)
			{
				movementInfoPacket.FullPositionSync = true;
				this.float_4 = Time.time;
			}
			this.movementInfoPacketStruct = movementInfoPacket;
			this.gstruct210_0.Set(movementInfoPacket);
			this.bool_4 = false;
			this.bool_5 = false;
			this.gstruct215_0 = default(GStruct215);
			this.playerInteractPacket = default(PlayerInteractPacket);
			this.gstruct216_0 = default(GStruct216);
			this.transitInteractionPacketStruct = default(TransitInteractionPacketStruct);
			this.interactPacketStruct = default(InteractPacketStruct);
			this.stationaryPacketStruct = default(StationaryPacketStruct);
			this._lootInteractionPacket = default(GStruct228);
			this.gstruct221_0 = default(GStruct221);
			this.gstruct224_0 = default(GStruct224);
			this.gstruct223_0.HasCriticalData = false;
			this.gstruct225_0.HasCriticalData = false;
			this.gstruct226_0.HasCriticalData = false;
			this.mountingPacketStruct.HasCriticalData = false;
		}

		// Token: 0x060098DD RID: 39133 RVA: 0x001DD791 File Offset: 0x001DB991
		public void ResetHands()
		{
			UnityEngine.Debug.LogWarning("PlayerOwner.ResetHands()");
		}

		// Token: 0x060098DE RID: 39134 RVA: 0x004C67D8 File Offset: 0x004C49D8
		public override void ApplyDamageInfo(DamageInfoStruct damageInfo, EBodyPart bodyPartType, EBodyPartColliderType colliderType, float absorbed)
		{
			EDamageType damageType = damageInfo.DamageType;
			if (!damageType.IsWeaponInduced())
			{
				base.ReceiveDamage(damageInfo.Damage, bodyPartType, damageType, absorbed, MaterialType.None);
			}
		}

		// Token: 0x060098DF RID: 39135 RVA: 0x004C6808 File Offset: 0x004C4A08
		public override ShotInfoClass ApplyShot(DamageInfoStruct damageInfo, EBodyPart bodyPartType, EBodyPartColliderType colliderType, EArmorPlateCollider armorPlateCollider, ShotIdStruct shotId)
		{
			this.ShotReactions(damageInfo, bodyPartType);
			this._preAllocatedArmorComponents.Clear();
			this.InventoryController.Inventory.GetPutOnArmorsNonAlloc(this._preAllocatedArmorComponents);
			ShotInfoClass shotInfoClass = new ShotInfoClass
			{
				PoV = this.PointOfView,
				Material = MaterialType.Body,
				Penetrated = true
			};
			for (int i = 0; i < this._preAllocatedArmorComponents.Count; i++)
			{
				ArmorComponent armorComponent = this._preAllocatedArmorComponents[i];
				if (armorComponent.ShotMatches(colliderType, armorPlateCollider))
				{
					shotInfoClass.Penetrated = false;
					shotInfoClass.Material = armorComponent.Material;
					shotInfoClass.Silent = (bodyPartType == EBodyPart.Head);
					shotInfoClass.HitArmorID = armorComponent.Item.Id;
					IL_AC:
					this._preAllocatedArmorComponents.Clear();
					return shotInfoClass;
				}
			}
			goto IL_AC;
		}

		// Token: 0x060098E0 RID: 39136 RVA: 0x001DD79D File Offset: 0x001DB99D
		public override void MouseLook(bool forceApplyToOriginalRibcage = false)
		{
			Action<Player> rotationAction = base.MovementContext.RotationAction;
			if (rotationAction == null)
			{
				return;
			}
			rotationAction(this);
		}

		// Token: 0x170016E4 RID: 5860
		// (get) Token: 0x060098E1 RID: 39137 RVA: 0x001DD7B5 File Offset: 0x001DB9B5
		// (set) Token: 0x060098E2 RID: 39138 RVA: 0x001DD7BD File Offset: 0x001DB9BD
		public bool IsBot { get; set; }

		// Token: 0x060098E3 RID: 39139 RVA: 0x004C68D0 File Offset: 0x004C4AD0
		public void OnDeserializeInitialState(EFTReaderClass networkReader, Callback callback)
		{
			bool isAlive = networkReader.ReadBool();
			Vector3 position = networkReader.ReadVector3();
			Quaternion rotation = networkReader.ReadQuaternion();
			bool isInPronePose = networkReader.ReadBool();
			float poseLevel = networkReader.ReadFloat();
			Player.EVoipState voipState = (Player.EVoipState)networkReader.ReadByte();
			bool isInBufferZone = networkReader.ReadBool();
			int bufferZoneUsageTimeLeft = networkReader.ReadInt();
			base.MalfRandoms.Deserialize(networkReader);
			bool leftStance = networkReader.ReadBool();
			base.Transform.position = position;
			this.method_177(callback, networkReader, isAlive, rotation, isInPronePose, poseLevel, voipState, isInBufferZone, bufferZoneUsageTimeLeft, leftStance).HandleExceptions();
		}

		// Token: 0x060098E4 RID: 39140 RVA: 0x001DD7C6 File Offset: 0x001DB9C6
		public void method_174(SyncClientEventState createPlayerEvent)
		{
			if (base.PlayerId != createPlayerEvent.PlayerID)
			{
				return;
			}
			HalloweenEventControllerClass.Instance.HandleReconnect(createPlayerEvent);
		}

		// Token: 0x060098E5 RID: 39141 RVA: 0x004C6954 File Offset: 0x004C4B54
		public void method_175(SeasonsReconnectEvent @event)
		{
			Class443.Logger.LogTrace(string.Format("SyncSeasonsOnReconnect SeasonsReconnectEvent.SeasonStatus:{0} winterReconnectEvent.PlayerID:{1} PlayerId:{2}", @event.SeasonStatus, @event.PlayerID, base.PlayerId), Array.Empty<object>());
			if (@event.PlayerID != base.PlayerId)
			{
				return;
			}
			GInterface29 controller = Class443.Controller;
			if (controller != null)
			{
				controller.HandleReconnect(@event.SeasonStatus, @event.SeasonsSettings).HandleExceptions();
				return;
			}
			Class443.Logger.LogError("SyncSeasonsOnReconnect Seasons.Controller is null", Array.Empty<object>());
		}

		// Token: 0x060098E6 RID: 39142 RVA: 0x004C69E0 File Offset: 0x004C4BE0
		public void method_176(BaseReconnectEvent baseReconnectEvent)
		{
			if (base.PlayerId != baseReconnectEvent.PlayerID)
			{
				return;
			}
			BTRControllerClass btrController = this.clientGameWorld_0.BtrController;
			if (btrController != null)
			{
				btrController.HandleReconnectOnClient(base.ProfileId);
			}
		}

		// Token: 0x060098E7 RID: 39143 RVA: 0x004C6A18 File Offset: 0x004C4C18
		public Task method_177(Callback callback, EFTReaderClass reader, bool isAlive, Quaternion rotation, bool isInPronePose, float poseLevel, Player.EVoipState voipState, bool isInBufferZone, int bufferZoneUsageTimeLeft, bool leftStance)
		{
			ClientPlayer.Struct559 @struct;
			@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
			@struct.clientPlayer_0 = this;
			@struct.callback = callback;
			@struct.reader = reader;
			@struct.isAlive = isAlive;
			@struct.rotation = rotation;
			@struct.isInPronePose = isInPronePose;
			@struct.poseLevel = poseLevel;
			@struct.voipState = voipState;
			@struct.isInBufferZone = isInBufferZone;
			@struct.bufferZoneUsageTimeLeft = bufferZoneUsageTimeLeft;
			@struct.leftStance = leftStance;
			@struct.int_0 = -1;
			@struct.asyncTaskMethodBuilder_0.Start<ClientPlayer.Struct559>(ref @struct);
			return @struct.asyncTaskMethodBuilder_0.Task;
		}

		// Token: 0x060098E8 RID: 39144 RVA: 0x004C6AB4 File Offset: 0x004C4CB4
		public Task method_178(Profile profile, MongoID firstId, ushort firstOperationId, Quaternion rotation, bool isAlive, EHandsControllerType type, bool isInSpawnOperation, string itemId, byte[] healthState, bool isInPronePose, float poseLevel, bool isStationaryWeapon, Vector2 stationaryRotation, Quaternion playerStationaryRotation, int animationVariant, Player.EVoipState voipState, bool isInBufferZone, int bufferZoneUsageTimeLeft, bool leftStance, Callback callback)
		{
			ClientPlayer.Struct560 @struct;
			@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
			@struct.clientPlayer_0 = this;
			@struct.profile = profile;
			@struct.firstId = firstId;
			@struct.firstOperationId = firstOperationId;
			@struct.rotation = rotation;
			@struct.isAlive = isAlive;
			@struct.type = type;
			@struct.isInSpawnOperation = isInSpawnOperation;
			@struct.itemId = itemId;
			@struct.healthState = healthState;
			@struct.isInPronePose = isInPronePose;
			@struct.poseLevel = poseLevel;
			@struct.isStationaryWeapon = isStationaryWeapon;
			@struct.stationaryRotation = stationaryRotation;
			@struct.playerStationaryRotation = playerStationaryRotation;
			@struct.animationVariant = animationVariant;
			@struct.voipState = voipState;
			@struct.isInBufferZone = isInBufferZone;
			@struct.bufferZoneUsageTimeLeft = bufferZoneUsageTimeLeft;
			@struct.leftStance = leftStance;
			@struct.callback = callback;
			@struct.int_0 = -1;
			@struct.asyncTaskMethodBuilder_0.Start<ClientPlayer.Struct560>(ref @struct);
			return @struct.asyncTaskMethodBuilder_0.Task;
		}

		// Token: 0x060098E9 RID: 39145 RVA: 0x004C6BA8 File Offset: 0x004C4DA8
		public void OnDeserializeFromServer(ArraySegment<byte> message)
		{
			this.iDataReader.Reset();
			Array.Copy(message.Array, message.Offset, this.iDataReader.Buffer, 0, message.Count);
			GStruct260 gstruct = default(GStruct260);
			GStruct260.Deserialize(this.iDataReader, ref gstruct);
			this.long_1 += (long)gstruct.CriticalPacketsProcessed;
			this.gclass836_0.DequeueCount(gstruct.CriticalPacketsProcessed);
			if (gstruct.RTT != null)
			{
				this.method_181(gstruct.RTT.Value, gstruct.ServerFixedUpdate, gstruct.ServerTime);
			}
			this.clientGameWorld_0.LastServerWorldTime = gstruct.ServerWorldTime;
			List<GStruct377> hitInfos = gstruct.HitInfos;
			List<GStruct366> armorUpdates = gstruct.ArmorUpdates;
			List<GStruct386> poisonUpdates = gstruct.PoisonUpdates;
			List<GStruct370> detailedHitInfo = gstruct.DetailedHitInfo;
			List<GStruct378> operationStatuses = gstruct.OperationStatuses;
			List<BaseDescriptorClass> globalOperations = gstruct.GlobalOperations;
			if (hitInfos != null)
			{
				for (int i = 0; i < hitInfos.Count; i++)
				{
					GStruct377 gstruct2 = hitInfos[i];
					if (!gstruct2.DamageType.IsWeaponInduced())
					{
						base.ReceiveDamage(gstruct2.Damage, gstruct2.BodyPart, gstruct2.DamageType, 0f, MaterialType.None);
					}
					if (gstruct2.DamageType == EDamageType.Melee)
					{
						ObservedPlayerView observedPlayerByProfileID = this.clientGameWorld_0.GetObservedPlayerByProfileID(gstruct2.DamagerPlayerProfileID);
						if (observedPlayerByProfileID != null)
						{
							ObservedPlayerControllerClass observedPlayerController = observedPlayerByProfileID.ObservedPlayerController;
							bool flag;
							if (observedPlayerController == null)
							{
								flag = (null != null);
							}
							else
							{
								HandsControllerClass handsController = observedPlayerController.HandsController;
								flag = (((handsController != null) ? handsController.ItemInHands : null) != null);
							}
							if (flag)
							{
								Vector3 knifeGlobalSwingDirection = observedPlayerByProfileID.ObservedPlayerController.HandsController.KnifeGlobalSwingDirection;
								DamageInfoStruct shot = new DamageInfoStruct
								{
									DamageType = EDamageType.Melee,
									Damage = gstruct2.Damage,
									Direction = knifeGlobalSwingDirection,
									HitPoint = gstruct2.HitPoint,
									Player = this.clientGameWorld_0.GetAlivePlayerBridgeByProfileID(gstruct2.DamagerPlayerProfileID),
									HitNormal = gstruct2.HitNormal,
									Weapon = observedPlayerByProfileID.ObservedPlayerController.HandsController.ItemInHands
								};
								this.ShotReactions(shot, gstruct2.BodyPart);
							}
						}
					}
				}
			}
			if (armorUpdates != null)
			{
				for (int j = 0; j < armorUpdates.Count; j++)
				{
					base.ProcessArmorPointsChange(armorUpdates[j].Id, armorUpdates[j].Durability);
				}
			}
			if (poisonUpdates != null)
			{
				for (int k = 0; k < poisonUpdates.Count; k++)
				{
					base.ProcessPoisonResourceChange(poisonUpdates[k].Id, poisonUpdates[k].Resource);
				}
			}
			if (detailedHitInfo != null)
			{
				for (int l = 0; l < detailedHitInfo.Count; l++)
				{
					GStruct370 gstruct3 = detailedHitInfo[l];
					this.ApplyHitDebuff((float)gstruct3.Damage, (float)gstruct3.StaminaLoss, gstruct3.Part, gstruct3.DamageType);
					base.ReceiveDamage((float)gstruct3.Damage, gstruct3.Part, gstruct3.DamageType, (float)gstruct3.Absorbed, (gstruct3.Special == EHitSpecial.None) ? MaterialType.None : ((gstruct3.Special == EHitSpecial.Ricochet) ? MaterialType.HelmetRicochet : ((gstruct3.Special == EHitSpecial.Helmet) ? MaterialType.Helmet : MaterialType.GlassVisor)));
				}
			}
			if (operationStatuses != null)
			{
				for (int m = 0; m < operationStatuses.Count; m++)
				{
					this.method_183((uint)operationStatuses[m].Id, operationStatuses[m].Status, operationStatuses[m].Error, operationStatuses[m].InventoryHashSum, operationStatuses[m].BadBeforeExecuting);
				}
			}
			if (globalOperations != null)
			{
				foreach (BaseDescriptorClass baseDescriptorClass in globalOperations)
				{
					IPlayerOwner everExistedBridgeByProfileID = this.clientGameWorld_0.GetEverExistedBridgeByProfileID(baseDescriptorClass.OwnerId);
					object obj;
					if (everExistedBridgeByProfileID == null)
					{
						obj = null;
					}
					else
					{
						IPlayer iPlayer = everExistedBridgeByProfileID.iPlayer;
						obj = ((iPlayer != null) ? iPlayer.InventoryController : null);
					}
					Interface18 @interface = obj as Interface18;
					if (@interface == null)
					{
						this.Logger.LogError(string.Format("Player {0} is not allowed to process operations. Operation: {1}", baseDescriptorClass.OwnerId, baseDescriptorClass.GetType().Name), Array.Empty<object>());
					}
					else
					{
						OperationDataStruct operationDataStruct = @interface.CreateOperationFromDescriptor(baseDescriptorClass);
						if (operationDataStruct.Failed)
						{
							this.Logger.LogError(operationDataStruct.Error.ToString(), Array.Empty<object>());
						}
						else
						{
							this.queue_1.Enqueue(operationDataStruct.Value);
							this.method_179();
						}
					}
				}
			}
			if (gstruct.CommonPacket != null)
			{
				this.method_193(gstruct.CommonPacket);
			}
			GStruct269 valueOrDefault;
			for (GStruct269? gstruct4 = gstruct.AcceptHitDebugDataPacket; gstruct4 != null; gstruct4 = valueOrDefault.GetNested<GStruct269>())
			{
				valueOrDefault = gstruct4.GetValueOrDefault();
				this.method_189(valueOrDefault.ClientShots);
			}
			GStruct270 valueOrDefault2;
			for (GStruct270? gstruct5 = gstruct.QuestConditionValueChangedPacket; gstruct5 != null; gstruct5 = valueOrDefault2.GetNested<GStruct270>())
			{
				valueOrDefault2 = gstruct5.GetValueOrDefault();
				int conditionalIdHash = gstruct5.Value.ProgressData.ConditionalIdHash;
				GStruct382<GStruct274> conditions = gstruct5.Value.ProgressData.Conditions;
				for (int n = 0; n < conditions.Length; n++)
				{
					GStruct274 gstruct6 = conditions[n];
					this.method_190(conditionalIdHash, gstruct6.Status, gstruct6.ConditionId, gstruct6.Value, gstruct6.Notify);
				}
			}
			GStruct270 valueOrDefault3;
			for (GStruct270? gstruct7 = gstruct.AchievementConditionValueChangedPacket; gstruct7 != null; gstruct7 = valueOrDefault3.GetNested<GStruct270>())
			{
				valueOrDefault3 = gstruct7.GetValueOrDefault();
				int conditionalIdHash2 = gstruct7.Value.ProgressData.ConditionalIdHash;
				GStruct382<GStruct274> conditions2 = gstruct7.Value.ProgressData.Conditions;
				for (int num = 0; num < conditions2.Length; num++)
				{
					GStruct274 gstruct8 = conditions2[num];
					this.method_191(conditionalIdHash2, gstruct8.Status, gstruct8.ConditionId, gstruct8.Value, gstruct8.Notify);
				}
			}
			GStruct270 valueOrDefault4;
			for (GStruct270? gstruct9 = gstruct.PrestigeConditionValueChangedPacket; gstruct9 != null; gstruct9 = valueOrDefault4.GetNested<GStruct270>())
			{
				valueOrDefault4 = gstruct9.GetValueOrDefault();
				int conditionalIdHash3 = gstruct9.Value.ProgressData.ConditionalIdHash;
				GStruct382<GStruct274> conditions3 = gstruct9.Value.ProgressData.Conditions;
				for (int num2 = 0; num2 < conditions3.Length; num2++)
				{
					GStruct274 gstruct10 = conditions3[num2];
					this.method_192(conditionalIdHash3, gstruct10.Status, gstruct10.ConditionId, gstruct10.Value, gstruct10.Notify);
				}
			}
			GStruct275 valueOrDefault5;
			for (GStruct275? gstruct11 = gstruct.ShowStatNotificationPacket; gstruct11 != null; gstruct11 = valueOrDefault5.GetNested<GStruct275>())
			{
				valueOrDefault5 = gstruct11.GetValueOrDefault();
				NotificationManagerClass.DisplayNotification(new StatNotificationClass((LocalizationKey)valueOrDefault5.LocalizationKey1, (LocalizationKey)valueOrDefault5.LocalizationKey2, valueOrDefault5.Value));
			}
			GStruct277 valueOrDefault6;
			for (GStruct277? gstruct12 = gstruct.ClientConfirmCallbackPacket; gstruct12 != null; gstruct12 = valueOrDefault6.GetNested<GStruct277>())
			{
				valueOrDefault6 = gstruct12.GetValueOrDefault();
				this.method_184(valueOrDefault6.CallbackId, valueOrDefault6.Error);
			}
			GStruct278 valueOrDefault7;
			for (GStruct278? gstruct13 = gstruct.WeaponOverheatPacket; gstruct13 != null; gstruct13 = valueOrDefault7.GetNested<GStruct278>())
			{
				valueOrDefault7 = gstruct13.GetValueOrDefault();
				this.method_188(valueOrDefault7.WeaponId, valueOrDefault7.LastOverheat, valueOrDefault7.LastShotTime, valueOrDefault7.SlideOnOverheatReached);
			}
			base.ProcessChangeSkillExperience(gstruct.ChangeSkillExperiencePacket, true);
			base.ProcessChangeMasteringExperience(gstruct.ChangeMasteringExperiencePacket, true);
			GStruct264 valueOrDefault8;
			for (GStruct264? gstruct14 = gstruct.TradersInfoPacket; gstruct14 != null; gstruct14 = valueOrDefault8.GetNested<GStruct264>())
			{
				valueOrDefault8 = gstruct14.GetValueOrDefault();
				this.method_185(valueOrDefault8.TraderId, valueOrDefault8.Standing);
			}
			GStruct266 valueOrDefault9;
			for (GStruct266? gstruct15 = gstruct.RadioTransmitterPacket; gstruct15 != null; gstruct15 = valueOrDefault9.GetNested<GStruct266>())
			{
				valueOrDefault9 = gstruct15.GetValueOrDefault();
				this.method_186(valueOrDefault9.IsEncoded, valueOrDefault9.Status, valueOrDefault9.IsAggressor);
			}
			GStruct267 valueOrDefault10;
			for (GStruct267? gstruct16 = gstruct.LighthouseTraderZoneDebugToolPacket; gstruct16 != null; gstruct16 = valueOrDefault10.GetNested<GStruct267>())
			{
				valueOrDefault10 = gstruct16.GetValueOrDefault();
				this.method_187(valueOrDefault10.Active);
			}
			GStruct265 valueOrDefault11;
			for (GStruct265? gstruct17 = gstruct.StringNotificationPacket; gstruct17 != null; gstruct17 = valueOrDefault11.GetNested<GStruct265>())
			{
				valueOrDefault11 = gstruct17.GetValueOrDefault();
				this.ShowStringNotification(valueOrDefault11.Message);
			}
			for (NetworkHealthSyncPacketStruct? networkHealthSyncPacketStruct = gstruct.SyncHealthPacket; networkHealthSyncPacketStruct != null; networkHealthSyncPacketStruct = networkHealthSyncPacketStruct.Value.GetNested<NetworkHealthSyncPacketStruct>())
			{
				this.gclass3012_0.HandleSyncPacket(networkHealthSyncPacketStruct.Value);
			}
			if (gstruct.PlayerDiedPacket != null)
			{
				GStruct276 valueOrDefault12 = gstruct.PlayerDiedPacket.GetValueOrDefault();
				this.method_182(valueOrDefault12.Aggressor, valueOrDefault12.AggressorMainProfileName, valueOrDefault12.AggressorSide, valueOrDefault12.ColliderType, valueOrDefault12.WeaponName, valueOrDefault12.MemberCategory, valueOrDefault12.Role);
			}
			if (gstruct.InteractWithBtrPacket != null)
			{
				PlayerInteractPacket valueOrDefault13 = gstruct.InteractWithBtrPacket.GetValueOrDefault();
				this.method_195(valueOrDefault13);
			}
			if (gstruct.InteractWithTripwirePacket != null)
			{
				gstruct.InteractWithTripwirePacket.GetValueOrDefault();
				base.UpdateInteractionCast();
			}
			if (gstruct.TalkDetected)
			{
				base.HearingDateTime = EFTDateTimeClass.UtcNow;
			}
		}

		// Token: 0x060098EA RID: 39146 RVA: 0x001DD7E2 File Offset: 0x001DB9E2
		public void method_179()
		{
			if (this.queue_1.Count == 0)
			{
				return;
			}
			if (this.queue_1.Peek().WaitingForForeignEvents())
			{
				return;
			}
			this.queue_1.Dequeue().method_1(new Callback(this.method_204));
		}

		// Token: 0x060098EB RID: 39147 RVA: 0x001DD821 File Offset: 0x001DBA21
		public override void UpdateTick()
		{
			if (this.DeferredNetworkMessage.Enabled)
			{
				return;
			}
			this.float_2 += base.DeltaTime;
			ClientPlayer.Class1679 @class = this.class1679_0;
			if (@class != null)
			{
				@class.Update();
			}
			base.UpdateTick();
		}

		// Token: 0x060098EC RID: 39148 RVA: 0x004C7780 File Offset: 0x004C5980
		public ushort? method_180()
		{
			if (!ClientPlayer.RTTEnabled)
			{
				return null;
			}
			if (Time.time - this.float_1 < 0.3f)
			{
				return null;
			}
			this.float_1 = Time.time;
			ushort num = (ushort)(Time.frameCount % 1024);
			Tuple<ushort, DateTime> item = new Tuple<ushort, DateTime>(num, EFTDateTimeClass.UtcNow);
			ClientPlayer.queue_0.Enqueue(item);
			return new ushort?(num);
		}

		// Token: 0x060098ED RID: 39149 RVA: 0x004C77F0 File Offset: 0x004C59F0
		public void method_181(ushort rttKey, int singleFixedUpdate, int serverTime)
		{
			if (!ClientPlayer.RTTEnabled)
			{
				return;
			}
			while (ClientPlayer.queue_0.Count > 0)
			{
				ushort num;
				DateTime dateTime;
				ClientPlayer.queue_0.Dequeue().Deconstruct(out num, out dateTime);
				ushort num2 = num;
				DateTime d = dateTime;
				if (num2 == rttKey)
				{
					if (Singleton<GClass1357>.Instantiated)
					{
						GClass1357 instance = Singleton<GClass1357>.Instance;
						instance.PlayerRTT = (int)(EFTDateTimeClass.UtcNow - d).TotalMilliseconds;
						instance.ServerFixedUpdateTime = singleFixedUpdate;
						instance.ServerTime = serverTime;
						return;
					}
					return;
				}
			}
		}

		// Token: 0x060098EE RID: 39150 RVA: 0x001DD85B File Offset: 0x001DBA5B
		public override void UpdatePhones()
		{
			base.UpdatePhonesReally();
		}

		// Token: 0x060098EF RID: 39151 RVA: 0x004C7864 File Offset: 0x004C5A64
		public override void TryInteractionCallback(LootableContainer container)
		{
			ClientPlayer.Class1695 @class = new ClientPlayer.Class1695();
			@class.clientPlayer_0 = this;
			@class.container = container;
			if (@class.container != null && this._openAction != null)
			{
				this._openAction(new Action(@class.method_0));
			}
			this._openAction = null;
		}

		// Token: 0x060098F0 RID: 39152 RVA: 0x004C78BC File Offset: 0x004C5ABC
		public override void vmethod_0(WorldInteractiveObject door, InteractionResult interactionResult, Action callback)
		{
			this.gstruct215_0.HasInteraction = true;
			this.gstruct215_0.Id = door.Id;
			this.gstruct215_0.EInteractionType = interactionResult.InteractionType;
			this.gstruct215_0.Execute = EInteractionStage.Start;
			this.gstruct215_0.ItemId = ((interactionResult is KeyInteractionResultClass) ? ((KeyInteractionResultClass)interactionResult).Key.Item.Id : string.Empty);
			base.CurrentManagedState.StartDoorInteraction(door, interactionResult, callback);
			base.UpdateInteractionCast();
		}

		// Token: 0x060098F1 RID: 39153 RVA: 0x004C7948 File Offset: 0x004C5B48
		public override void vmethod_1(WorldInteractiveObject door, InteractionResult interactionResult)
		{
			base.vmethod_1(door, interactionResult);
			if (!door.ForceLocalInteraction)
			{
				this.gstruct215_0.HasInteraction = true;
				this.gstruct215_0.Id = door.Id;
				this.gstruct215_0.EInteractionType = interactionResult.InteractionType;
				this.gstruct215_0.Execute = EInteractionStage.Execute;
				this.gstruct215_0.ItemId = ((interactionResult is KeyInteractionResultClass) ? ((KeyInteractionResultClass)interactionResult).Key.Item.Id : string.Empty);
			}
			base.UpdateInteractionCast();
		}

		// Token: 0x060098F2 RID: 39154 RVA: 0x001DD863 File Offset: 0x001DBA63
		public override void vmethod_2(BTRSide btr, byte placeId, EInteractionType interaction)
		{
			base.vmethod_2(btr, placeId, interaction);
			this.playerInteractPacket = btr.GetInteractWithBtrPacket(placeId, interaction);
			if (Singleton<AbstractGame>.Instance.GameType == EGameType.Offline)
			{
				BTRControllerClass.Instance.LocalBtrInteraction(this, this.playerInteractPacket);
			}
			base.UpdateInteractionCast();
		}

		// Token: 0x060098F3 RID: 39155 RVA: 0x004C79D4 File Offset: 0x004C5BD4
		public override void vmethod_4(TripwireSynchronizableObject tripwire)
		{
			base.vmethod_4(tripwire);
			this.gstruct216_0 = new GStruct216
			{
				HasInteraction = true,
				Id = tripwire.ObjectId
			};
			base.UpdateInteractionCast();
		}

		// Token: 0x060098F4 RID: 39156 RVA: 0x001DD89F File Offset: 0x001DBA9F
		public override void vmethod_3(TransitControllerAbstractClass controller, int transitPointId, string keyId, EDateTime time)
		{
			base.vmethod_3(controller, transitPointId, keyId, time);
			this.transitInteractionPacketStruct = controller.GetInteractPacket(transitPointId, keyId, time);
			base.UpdateInteractionCast();
		}

		// Token: 0x060098F5 RID: 39157 RVA: 0x001DD8C2 File Offset: 0x001DBAC2
		public override void vmethod_5(GClass2282 controller, int objectId, EventObject.EInteraction interaction)
		{
			base.vmethod_5(controller, objectId, interaction);
			this.interactPacketStruct = controller.GetInteractPacket(objectId, interaction);
			base.UpdateInteractionCast();
		}

		// Token: 0x170016E5 RID: 5861
		// (get) Token: 0x060098F6 RID: 39158 RVA: 0x001DD8E1 File Offset: 0x001DBAE1
		public override bool OnHisWayToOperateStationaryWeapon
		{
			get
			{
				return this.dictionary_1.ContainsKey((uint)this.ushort_0);
			}
		}

		// Token: 0x060098F7 RID: 39159 RVA: 0x004C7A14 File Offset: 0x004C5C14
		public override void OperateStationaryWeapon(StationaryWeapon stationaryWeapon, StationaryPacketStruct.EStationaryCommand command)
		{
			if (command == StationaryPacketStruct.EStationaryCommand.Occupy)
			{
				if (this.IsWaitingForNetworkCallback || !this.HandsController.CanRemove())
				{
					return;
				}
				this.InventoryController.ExecuteStationaryOperation(stationaryWeapon, new Callback(this.method_205));
			}
			base.OperateStationaryWeapon(stationaryWeapon, command);
			this.stationaryPacketStruct.HasInteraction = true;
			this.stationaryPacketStruct.StationaryCommand = command;
			this.stationaryPacketStruct.Id = ((stationaryWeapon != null) ? stationaryWeapon.Id : string.Empty);
		}

		// Token: 0x060098F8 RID: 39160 RVA: 0x004C7A98 File Offset: 0x004C5C98
		public override void OnVaulting()
		{
			this.gstruct223_0 = new GStruct223
			{
				HasCriticalData = true,
				VaultingStrategy = base.VaultingParameters.GetVaultingStrategy(),
				VaultingPoint = base.VaultingParameters.MaxWeightPointPosition,
				VaultingHeight = base.VaultingParameters.VaultingHeight,
				VaultingLength = base.VaultingParameters.VaultingLength,
				BehindObstacleHeight = base.VaultingParameters.BehindObstacleRatio,
				AbsoluteForwardVelocity = base.VaultingParameters.AbsoluteForwardVelocity
			};
		}

		// Token: 0x060098F9 RID: 39161 RVA: 0x004C7B28 File Offset: 0x004C5D28
		public void SetLeftHand(GClass1698.GStruct160 data)
		{
			Item item;
			if (data.IsUsing && this.InventoryController.TryFindItem(data.ItemId, out item))
			{
				this._leftHandController.ToggleHand(item);
			}
		}

		// Token: 0x060098FA RID: 39162 RVA: 0x004C7B60 File Offset: 0x004C5D60
		public override void ToggleLeftHand(Item item)
		{
			base.ToggleLeftHand(item);
			this.gstruct224_0 = new GStruct224
			{
				HasCriticalData = true,
				ItemId = item.Id
			};
		}

		// Token: 0x060098FB RID: 39163 RVA: 0x004C7B98 File Offset: 0x004C5D98
		public override void RemoveLeftHandItem(float speed = 1f)
		{
			base.RemoveLeftHandItem(speed);
			this.gstruct224_0 = new GStruct224
			{
				HasCriticalData = true,
				Remove = true,
				RemoveSpeed = speed
			};
		}

		// Token: 0x060098FC RID: 39164 RVA: 0x004C7BD4 File Offset: 0x004C5DD4
		public override void OnAnimatedInteraction(EInteraction interaction)
		{
			this.gstruct225_0 = new GStruct225
			{
				HasCriticalData = true,
				Interaction = interaction
			};
		}

		// Token: 0x060098FD RID: 39165 RVA: 0x004C7C00 File Offset: 0x004C5E00
		public override void OnInventoryInteraction(bool inventory, bool isOperation = false)
		{
			this.gstruct226_0 = new GStruct226
			{
				HasCriticalData = true,
				Inventory = inventory,
				IsOperation = isOperation
			};
		}

		// Token: 0x060098FE RID: 39166 RVA: 0x004C7C34 File Offset: 0x004C5E34
		public override void OnMounting(MountingPacketStruct.EMountingCommand command)
		{
			if (this.mountingPacketStruct.HasCriticalData && command == MountingPacketStruct.EMountingCommand.Update)
			{
				return;
			}
			this.mountingPacketStruct = new MountingPacketStruct
			{
				MountingCommand = command,
				IsMounted = base.MovementContext.IsInMountedState,
				MountingPoint = (base.MovementContext.IsInMountedState ? base.MovementContext.PlayerMountingPointData.MountPointData.MountPoint : default(Vector3)),
				CurrentMountingPointVerticalOffset = (base.MovementContext.IsInMountedState ? base.MovementContext.PlayerMountingPointData.CurrentMountingPointVerticalOffset : 0f),
				MountingDirection = (base.MovementContext.IsInMountedState ? ((short)base.MovementContext.PlayerMountingPointData.MountPointData.MountSideDirection) : 0)
			};
			if (command == MountingPacketStruct.EMountingCommand.Enter)
			{
				this.mountingPacketStruct.TransitionTime = base.MovementContext.PlayerMountingPointData.CurrentApproachTime;
			}
			this.mountingPacketStruct.HasCriticalData = !this.mountingPacketStruct.Equals(this.gstruct210_1.MovementInfoPacket.MountingPacket);
		}

		// Token: 0x060098FF RID: 39167 RVA: 0x001DD8F4 File Offset: 0x001DBAF4
		public override void vmethod_6(string itemId, string zoneId, bool successful)
		{
			base.vmethod_6(itemId, zoneId, successful);
			this.gstruct221_0.ItemId = itemId;
			this.gstruct221_0.ZoneId = zoneId;
			this.gstruct221_0.Successful = successful;
		}

		// Token: 0x06009900 RID: 39168 RVA: 0x004C7D50 File Offset: 0x004C5F50
		public void method_182(string aggressorName, string aggressorMainCharacterName, EPlayerSide aggressorSide, EBodyPartColliderType colliderType, string weaponName, EMemberCategory memberCategory, WildSpawnType role)
		{
			if (this.gclass3012_0 == null)
			{
				return;
			}
			base.Profile.EftStats.Aggressor = new GClass788(null, null, aggressorName, aggressorMainCharacterName, aggressorSide, colliderType, weaponName, memberCategory, role, 0);
		}

		// Token: 0x06009901 RID: 39169 RVA: 0x004C7D8C File Offset: 0x004C5F8C
		public void method_183(uint operationId, EOperationStatus status, string error, int inventoryHashSum, bool badBeforeExecuting)
		{
			Action<ClientPlayer.Struct555> action;
			if (this.dictionary_1.TryGetValue(operationId, out action))
			{
				if (status != EOperationStatus.Started)
				{
					this.dictionary_1.Remove(operationId);
				}
				ClientPlayer.Struct555 obj = new ClientPlayer.Struct555(inventoryHashSum, badBeforeExecuting, status, error);
				action(obj);
			}
		}

		// Token: 0x06009902 RID: 39170 RVA: 0x004C7DD0 File Offset: 0x004C5FD0
		public void method_184(uint callbackId, string error)
		{
			UnityEngine.Debug.LogFormat("ClientPlayer.RpcClientConfirmCallback callbackId:" + callbackId.ToString() + ((!string.IsNullOrEmpty(error)) ? (", error: " + error) : ""), Array.Empty<object>());
			if (!string.IsNullOrEmpty(error))
			{
				UnityEngine.Debug.LogError("Could not execute operation on server: " + error + "\nPossible desync.");
			}
			Callback callback;
			if (!this.dictionary_0.TryGetValue(callbackId, out callback))
			{
				UnityEngine.Debug.LogError("Can't get inventory confirm callbackId:" + callbackId.ToString());
				return;
			}
			this.dictionary_0.Remove(callbackId);
			if (string.IsNullOrEmpty(error))
			{
				callback.Succeed();
				return;
			}
			callback.Fail(error);
		}

		// Token: 0x06009903 RID: 39171 RVA: 0x004C7E7C File Offset: 0x004C607C
		public void method_185(string traderId, double standing)
		{
			Profile.TraderInfo traderInfo;
			if (!base.Profile.TryGetTraderInfo(traderId, out traderInfo))
			{
				this.Logger.LogError("Trader " + traderId.Localized(null) + " not found", Array.Empty<object>());
				return;
			}
			traderInfo.SetStanding(standing);
		}

		// Token: 0x06009904 RID: 39172 RVA: 0x004C7EC8 File Offset: 0x004C60C8
		public void method_186(bool isEncoded, RadioTransmitterStatus status, bool isAgressor)
		{
			RadioTransmitterRecodableComponent radioTransmitterRecodableComponent;
			if (base.RecodableItemsHandler.TryToGetRecodableComponent<RadioTransmitterRecodableComponent>(out radioTransmitterRecodableComponent))
			{
				radioTransmitterRecodableComponent.SetStatus(status);
			}
			base.IsAgressorInLighthouseTraderZone = isAgressor;
		}

		// Token: 0x1400023A RID: 570
		// (add) Token: 0x06009905 RID: 39173 RVA: 0x004C7EF4 File Offset: 0x004C60F4
		// (remove) Token: 0x06009906 RID: 39174 RVA: 0x004C7F2C File Offset: 0x004C612C
		public event Action<bool> SetActiveLighthouseTraderZoneDebug
		{
			[CompilerGenerated]
			add
			{
				Action<bool> action = this.action_4;
				Action<bool> action2;
				do
				{
					action2 = action;
					Action<bool> value2 = (Action<bool>)Delegate.Combine(action2, value);
					action = Interlocked.CompareExchange<Action<bool>>(ref this.action_4, value2, action2);
				}
				while (action != action2);
			}
			[CompilerGenerated]
			remove
			{
				Action<bool> action = this.action_4;
				Action<bool> action2;
				do
				{
					action2 = action;
					Action<bool> value2 = (Action<bool>)Delegate.Remove(action2, value);
					action = Interlocked.CompareExchange<Action<bool>>(ref this.action_4, value2, action2);
				}
				while (action != action2);
			}
		}

		// Token: 0x06009907 RID: 39175 RVA: 0x001DD923 File Offset: 0x001DBB23
		public void method_187(bool active)
		{
			Action<bool> action = this.action_4;
			if (action == null)
			{
				return;
			}
			action(active);
		}

		// Token: 0x1400023B RID: 571
		// (add) Token: 0x06009908 RID: 39176 RVA: 0x004C7F64 File Offset: 0x004C6164
		// (remove) Token: 0x06009909 RID: 39177 RVA: 0x004C7F9C File Offset: 0x004C619C
		public event Action<GStruct179> OnSyncLighthouseTraderZoneData
		{
			[CompilerGenerated]
			add
			{
				Action<GStruct179> action = this.action_5;
				Action<GStruct179> action2;
				do
				{
					action2 = action;
					Action<GStruct179> value2 = (Action<GStruct179>)Delegate.Combine(action2, value);
					action = Interlocked.CompareExchange<Action<GStruct179>>(ref this.action_5, value2, action2);
				}
				while (action != action2);
			}
			[CompilerGenerated]
			remove
			{
				Action<GStruct179> action = this.action_5;
				Action<GStruct179> action2;
				do
				{
					action2 = action;
					Action<GStruct179> value2 = (Action<GStruct179>)Delegate.Remove(action2, value);
					action = Interlocked.CompareExchange<Action<GStruct179>>(ref this.action_5, value2, action2);
				}
				while (action != action2);
			}
		}

		// Token: 0x0600990A RID: 39178 RVA: 0x001DD936 File Offset: 0x001DBB36
		public void SyncLighthouseTraderZoneData(GStruct179 data)
		{
			Action<GStruct179> action = this.action_5;
			if (action == null)
			{
				return;
			}
			action(data);
		}

		// Token: 0x0600990B RID: 39179 RVA: 0x004C7FD4 File Offset: 0x004C61D4
		public void method_188(string weaponId, float lastOverheat, float lastShotTime, bool slideReached)
		{
			Weapon weapon = base.TryGetItemInHands<Weapon>();
			if (weapon != null && weapon.Id.Equals(weaponId))
			{
				weapon.MalfState.LastShotOverheat = lastOverheat;
				weapon.MalfState.LastShotTime = lastShotTime;
				weapon.MalfState.SlideOnOverheatReached = slideReached;
				return;
			}
		}

		// Token: 0x0600990C RID: 39180 RVA: 0x004C8020 File Offset: 0x004C6220
		public override void OnSkillLevelChanged(AbstractSkillClass skill)
		{
			base.OnSkillLevelChanged(skill);
			NotificationManagerClass.DisplayMessageNotification(string.Format("SkillLevelUpMessage".Localized(null), skill.Id.ToString().Localized(null), skill.Level.ToString()), ENotificationDurationType.Default, ENotificationIconType.Default, null);
		}

		// Token: 0x0600990D RID: 39181 RVA: 0x004C807C File Offset: 0x004C627C
		public override void OnWeaponMastered(MasterSkillClass masterSkill)
		{
			base.OnWeaponMastered(masterSkill);
			NotificationManagerClass.DisplayMessageNotification(string.Format("MasteringLevelUpMessage".Localized(null), masterSkill.MasteringGroup.Id.Localized(null), masterSkill.Level.ToString()), ENotificationDurationType.Default, ENotificationIconType.Default, null);
		}

		// Token: 0x170016E6 RID: 5862
		// (get) Token: 0x0600990E RID: 39182 RVA: 0x001DD949 File Offset: 0x001DBB49
		public override Vector3 LocalShotDirection
		{
			get
			{
				return base.ProceduralWeaponAnimation.ShotDirection;
			}
		}

		// Token: 0x0600990F RID: 39183 RVA: 0x004C80D0 File Offset: 0x004C62D0
		public override void OnDestroy()
		{
			if (this.InventoryController != null)
			{
				ITraderInteractions traderInteractions = this.iBackEndSession;
				if (traderInteractions != null)
				{
					InsuranceCompanyClass insuranceCompany = traderInteractions.InsuranceCompany;
					if (insuranceCompany != null)
					{
						this.InventoryController.UnregisterView(insuranceCompany);
						goto IL_68;
					}
					UnityEngine.Debug.LogError("Session is null. Can't unreg it from InventoryController");
					goto IL_68;
				}
			}
			UnityEngine.Debug.LogErrorFormat("InventoryController ({0}) or session ({1}) is null", new object[]
			{
				this.InventoryController == null,
				this.iBackEndSession == null
			});
			IL_68:
			Action action = this.action_0;
			if (action != null)
			{
				action();
			}
			Action action2 = this.action_1;
			if (action2 != null)
			{
				action2();
			}
			Action action3 = this.action_2;
			if (action3 != null)
			{
				action3();
			}
			Action action4 = this.action_3;
			if (action4 != null)
			{
				action4();
			}
			base.OnDestroy();
		}

		// Token: 0x06009910 RID: 39184 RVA: 0x004C8190 File Offset: 0x004C6390
		public void method_189(NetworkPlayer.ClientShot[] clientShots)
		{
			foreach (NetworkPlayer.ClientShot packet in clientShots)
			{
				UnityEngine.Debug.Log(packet.ToString());
				if (this.gclass826_0.Size > 15)
				{
					this.gclass826_0.Dequeue();
				}
				this.gclass826_0.Enqueue(packet);
			}
		}

		// Token: 0x06009911 RID: 39185 RVA: 0x004C81F0 File Offset: 0x004C63F0
		public void method_190(int questId, EQuestStatus status, MongoID conditionId, double value, bool notify)
		{
			GClass4008 gclass = this._questController as GClass4008;
			if (gclass != null)
			{
				gclass.QuestConditionValueChanged(questId, status, conditionId, value, notify);
			}
		}

		// Token: 0x06009912 RID: 39186 RVA: 0x004C821C File Offset: 0x004C641C
		public void method_191(int questId, EQuestStatus status, MongoID conditionId, double value, bool notify)
		{
			AchievementControllerClass achievementControllerClass = this._achievementsController as AchievementControllerClass;
			if (achievementControllerClass != null)
			{
				achievementControllerClass.AchievementConditionValueChanged(questId, status, conditionId, value, notify);
			}
		}

		// Token: 0x06009913 RID: 39187 RVA: 0x004C8248 File Offset: 0x004C6448
		public void method_192(int questId, EQuestStatus status, MongoID conditionId, double value, bool notify)
		{
			ClientPlayerPrestigeControllerClass clientPlayerPrestigeControllerClass = this._prestigeController as ClientPlayerPrestigeControllerClass;
			if (clientPlayerPrestigeControllerClass != null)
			{
				clientPlayerPrestigeControllerClass.SetConditionValue(questId, status, conditionId, value, notify);
			}
		}

		// Token: 0x06009914 RID: 39188 RVA: 0x004C8274 File Offset: 0x004C6474
		public void ProcessCompletedAchievementsData(GStruct271 data)
		{
			foreach (GStruct272 gstruct in data.Data)
			{
				try
				{
					this.method_191(gstruct.QuestId, gstruct.Status, gstruct.ConditionId, gstruct.Value, gstruct.Notify);
				}
				catch (Exception ex)
				{
					GClass2345.TraceError(ETraceCode.ClientProcessRpcAchievementConditionValueChangedException, ex);
					UnityEngine.Debug.LogException(ex);
				}
			}
		}

		// Token: 0x06009915 RID: 39189 RVA: 0x001DD956 File Offset: 0x001DBB56
		public ulong OutgoingPacketsBytes()
		{
			return this.iDataSender.BytesWritten;
		}

		// Token: 0x1400023C RID: 572
		// (add) Token: 0x06009916 RID: 39190 RVA: 0x001DD963 File Offset: 0x001DBB63
		// (remove) Token: 0x06009917 RID: 39191 RVA: 0x001DD971 File Offset: 0x001DBB71
		public event ClientPlayer.GClass2351.GDelegate75 OnPacketSent
		{
			add
			{
				this.iDataSender.DataSentEvent += value;
			}
			remove
			{
				this.iDataSender.DataSentEvent -= value;
			}
		}

		// Token: 0x06009918 RID: 39192 RVA: 0x001DD97F File Offset: 0x001DBB7F
		public override void OnDead(EDamageType damageType)
		{
			base.OnDead(damageType);
			Singleton<BetterAudio>.Instance.UnsubscribeProtagonist();
		}

		// Token: 0x06009919 RID: 39193 RVA: 0x001DD992 File Offset: 0x001DBB92
		public override bool ShouldVocalizeDeath(EBodyPart bodyPart)
		{
			return true;
		}

		// Token: 0x0600991A RID: 39194 RVA: 0x001DD995 File Offset: 0x001DBB95
		public override void OnGameSessionEnd(ExitStatus exitStatus, float pastTime, string locationId, string exitName)
		{
			base.OnGameSessionEnd(exitStatus, pastTime, locationId, exitName);
			Singleton<BetterAudio>.Instance.UnsubscribeProtagonist();
		}

		// Token: 0x0600991B RID: 39195 RVA: 0x004C82E8 File Offset: 0x004C64E8
		public void WriteCancelApplyingItemPacket()
		{
			this.gstruct210_0.CancelApplyingItemPacket = new GStruct184?(default(GStruct184));
		}

		// Token: 0x0600991C RID: 39196 RVA: 0x004C8310 File Offset: 0x004C6510
		public override void Teleport(Vector3 position, bool onServerToo = false)
		{
			base.Teleport(position, onServerToo);
			if (onServerToo)
			{
				this.gstruct210_0.DevelopTeleportPacket = new GStruct188?(new GStruct188
				{
					Position = position
				});
			}
			this.vector3_0 = position;
		}

		// Token: 0x0600991D RID: 39197 RVA: 0x004C8350 File Offset: 0x004C6550
		public void method_193(GClass2244 commonPacket)
		{
			if (commonPacket.SyncPositionPacket != null)
			{
				GStruct387 valueOrDefault = commonPacket.SyncPositionPacket.GetValueOrDefault();
				this.MovementIteration = valueOrDefault.Iteration;
				this.method_194(valueOrDefault);
			}
			if (commonPacket.SwitchRenderersPacket != null)
			{
				GStruct263 valueOrDefault2 = commonPacket.SwitchRenderersPacket.GetValueOrDefault();
				try
				{
					base.SwitchRenderer(valueOrDefault2.Value);
				}
				catch (Exception exception)
				{
					UnityEngine.Debug.LogException(exception);
				}
			}
			base.ProcessChangeSkillExperience(commonPacket.ChangeSkillLevelPacket, false);
			base.ProcessChangeMasteringExperience(commonPacket.ChangeMasteringLevelPacket, false);
		}

		// Token: 0x0600991E RID: 39198 RVA: 0x004C83E4 File Offset: 0x004C65E4
		public void method_194(GStruct387 packet)
		{
			try
			{
				LoggerClass loggerClass = this.gclass718_0;
				object[] array = new object[12];
				array[0] = "Reason";
				array[1] = packet.Reason;
				array[2] = "Position";
				array[3] = packet.Position.ToStringVerbose();
				array[4] = "SpeedLimit";
				int num = 5;
				ICharacterController characterController = base.CharacterController;
				array[num] = ((characterController != null) ? new float?(characterController.SpeedLimit) : null);
				array[6] = "CurrentState";
				int num2 = 7;
				MovementContext movementContext = base.MovementContext;
				array[num2] = ((movementContext != null) ? new EPlayerState?(movementContext.CurrentState.Name) : null);
				array[8] = "StrengthSummaryLevel";
				int num3 = 9;
				SkillManager skills = base.Skills;
				array[num3] = ((skills != null) ? new int?(skills.Strength.SummaryLevel) : null);
				array[10] = "WalkSpeedLimit";
				int num4 = 11;
				BasePhysicalClass physical = this.Physical;
				array[num4] = ((physical != null) ? new float?(physical.WalkSpeedLimit) : null);
				loggerClass.LogInfoFields(array);
				NetworkGameSession.ClientServerConnectionLags = true;
				this.Teleport(packet.Position, false);
			}
			catch (Exception exception)
			{
				UnityEngine.Debug.LogException(exception);
			}
			this.bool_4 = true;
			this.bool_5 = true;
		}

		// Token: 0x0600991F RID: 39199 RVA: 0x001DD9AC File Offset: 0x001DBBAC
		public override void StartInflictSelfDamageCoroutine()
		{
		}

		// Token: 0x06009920 RID: 39200 RVA: 0x001DD9AE File Offset: 0x001DBBAE
		public void method_195(PlayerInteractPacket interactionBtrPacket)
		{
			if (interactionBtrPacket.HasInteraction)
			{
				BTRControllerClass btrController = this.clientGameWorld_0.BtrController;
				if (btrController == null)
				{
					throw new NullReferenceException("BtrController not fount");
				}
				btrController.InteractWithBtrView(this, interactionBtrPacket).HandleExceptions();
			}
		}

		// Token: 0x06009921 RID: 39201 RVA: 0x004C8540 File Offset: 0x004C6740
		public override void PlayToggleSound(ref bool previousState, bool isOn, AudioClip toggleOn, AudioClip toggleOff)
		{
			BetterAudio instance = MonoBehaviourSingleton<BetterAudio>.Instance;
			if (previousState != isOn)
			{
				instance.PlayNonspatial(isOn ? toggleOn : toggleOff, BetterAudio.AudioSourceGroupType.Character, 0f, 1f, instance.ClientPlayerMovementMixer);
			}
			previousState = isOn;
		}

		// Token: 0x06009922 RID: 39202 RVA: 0x001DD9DD File Offset: 0x001DBBDD
		public override void CreateNestedSource()
		{
			base.CreateNestedSource();
			this.NestedStepSoundSource.SetBaseVolume(0.9f);
		}

		// Token: 0x06009923 RID: 39203 RVA: 0x001DD9F5 File Offset: 0x001DBBF5
		public override void SetAudioProtagonist()
		{
			Singleton<BetterAudio>.Instance.SetProtagonist(this);
		}

		// Token: 0x170016E7 RID: 5863
		// (get) Token: 0x06009924 RID: 39204 RVA: 0x001DDA02 File Offset: 0x001DBC02
		public override float Distance
		{
			get
			{
				return 0f;
			}
		}

		// Token: 0x06009925 RID: 39205 RVA: 0x004C857C File Offset: 0x004C677C
		public override void UpdateMuffledState()
		{
			if (base.SpeechSource == null)
			{
				return;
			}
			AudioMixerGroup mixerGroup = this.Muffled ? Singleton<BetterAudio>.Instance.SelfSpeechReverb : Singleton<BetterAudio>.Instance.ClientPlayerSpeechMixer;
			base.SpeechSource.SetMixerGroup(mixerGroup);
		}

		// Token: 0x06009926 RID: 39206 RVA: 0x001DDA09 File Offset: 0x001DBC09
		public override void SendVoiceMuffledState(bool isMuffled)
		{
			this.gstruct210_0.IsVoiceMuffled = new bool?(isMuffled);
		}

		// Token: 0x06009927 RID: 39207 RVA: 0x001DDA1C File Offset: 0x001DBC1C
		public override void SendUnderRoofStatus(bool isUnderRoof)
		{
			this.gstruct210_0.IsUnderRoof = new bool?(isUnderRoof);
		}

		// Token: 0x06009928 RID: 39208 RVA: 0x004C85C4 File Offset: 0x004C67C4
		public override void SendTripwireInteractionSoundState(EInteractionStatus interactionStatus, bool isSuccess, bool hasMultiTool)
		{
			this.gstruct210_0.TripwireSoundInteractionPacket = new GStruct229
			{
				hasCriticalData = true,
				interactionStatus = interactionStatus,
				isSuccess = isSuccess,
				hasMultiTool = hasMultiTool
			};
		}

		// Token: 0x06009929 RID: 39209 RVA: 0x004C8608 File Offset: 0x004C6808
		public override void SendHeadlightsPacket(bool isSilent)
		{
			FirearmLightStateStruct[] lightStates = this._helmetLightControllers.Select(new Func<TacticalComboVisualController, FirearmLightStateStruct>(ClientPlayer.Class1691.class1691_0.method_0)).ToArray<FirearmLightStateStruct>();
			this.gstruct210_0.HelmetLightPacket = new GStruct237?(new GStruct237
			{
				IsSilent = isSilent,
				LightStates = lightStates
			});
		}

		// Token: 0x0600992A RID: 39210 RVA: 0x004C8670 File Offset: 0x004C6870
		public override void SendWeaponLightPacket()
		{
			ClientFirearmController clientFirearmController = this.HandsController as ClientFirearmController;
			if (clientFirearmController != null)
			{
				FirearmLightStateStruct[] array = clientFirearmController.Item.AllSlots.Select(new Func<Slot, Item>(ClientPlayer.Class1691.class1691_0.method_1)).GetComponents<LightComponent>().Select(new Func<LightComponent, FirearmLightStateStruct>(ClientPlayer.Class1691.class1691_0.method_2)).ToArray<FirearmLightStateStruct>();
				if (array.Length == 0)
				{
					return;
				}
				GStruct238 gstruct = new GStruct238
				{
					ToggleTacticalCombo = true,
					TacticalComboStatuses = new GStruct239[array.Length]
				};
				for (int i = 0; i < array.Length; i++)
				{
					FirearmLightStateStruct firearmLightStateStruct = array[i];
					gstruct.TacticalComboStatuses[i] = new GStruct239
					{
						Id = firearmLightStateStruct.Id,
						IsActive = firearmLightStateStruct.IsActive,
						SelectedMode = firearmLightStateStruct.LightMode
					};
				}
				clientFirearmController.FirearmPacket.ToggleTacticalCombo = gstruct;
			}
		}

		// Token: 0x0600992B RID: 39211 RVA: 0x004C877C File Offset: 0x004C697C
		public void method_196(float coeff)
		{
			this.gstruct210_0.DevelopSetDamageCoeffPacket = new GStruct189?(new GStruct189
			{
				Value = coeff
			});
		}

		// Token: 0x0600992C RID: 39212 RVA: 0x004C87AC File Offset: 0x004C69AC
		public void method_197(int command, string id)
		{
			this.gstruct210_0.DevelopContainerHidePacket = new GStruct192?(new GStruct192
			{
				Command = command,
				ContainerId = id
			});
		}

		// Token: 0x0600992D RID: 39213 RVA: 0x004C87E4 File Offset: 0x004C69E4
		public void method_198(int val)
		{
			this.gstruct210_0.DevelopLighthouseKeeperServicesDebug = new GStruct190?(new GStruct190
			{
				FriendlyUsecs = (val == 1),
				FriendlyZryachiy = (val == 2)
			});
		}

		// Token: 0x0600992E RID: 39214 RVA: 0x004C8820 File Offset: 0x004C6A20
		public void method_199(int val)
		{
			this.gstruct210_0.DevelopBtrSupportServiceDebug = new GStruct191?(new GStruct191
			{
				btrSupportValue = val
			});
		}

		// Token: 0x0600992F RID: 39215 RVA: 0x004C8850 File Offset: 0x004C6A50
		public void method_200(int accessLevel)
		{
			this.gstruct210_0.DevelopSetBufferZoneAccess = new GStruct202?(new GStruct202
			{
				AccessLevel = accessLevel
			});
		}

		// Token: 0x06009930 RID: 39216 RVA: 0x004C8880 File Offset: 0x004C6A80
		public void method_201()
		{
			this.gstruct210_0.DevelopResetBufferZoneUsageTime = new GStruct203?(default(GStruct203));
		}

		// Token: 0x06009931 RID: 39217 RVA: 0x001DDA2F File Offset: 0x001DBC2F
		public void method_202()
		{
			this.method_167();
		}

		// Token: 0x06009932 RID: 39218 RVA: 0x001DDA37 File Offset: 0x001DBC37
		public override void SetInventoryOpened(bool opened)
		{
			if (opened)
			{
				this.gstruct210_0.SyncSkills = true;
			}
			base.SetInventoryOpened(opened);
		}

		// Token: 0x06009933 RID: 39219 RVA: 0x001DDA4F File Offset: 0x001DBC4F
		public override void Dispose()
		{
			ClientPlayer.Class1679 @class = Interlocked.Exchange<ClientPlayer.Class1679>(ref this.class1679_0, null);
			if (@class != null)
			{
				@class.Dispose();
			}
			base.Dispose();
			this.iDataSender = null;
		}

		// Token: 0x06009934 RID: 39220 RVA: 0x004C88A8 File Offset: 0x004C6AA8
		public override void Interact(IItemOwner loot, Callback callback)
		{
			ClientPlayer.Class1696 @class = new ClientPlayer.Class1696();
			@class.callback = callback;
			string id = loot.RootItem.Id;
			uint callbackId = this.method_203(new Action<bool>(@class.method_0));
			this._lootInteractionPacket.Interact = true;
			this._lootInteractionPacket.LootId = id;
			this._lootInteractionPacket.CallbackId = callbackId;
			this.gstruct210_0.AddInventoryCommand(base.InteractionRayOriginOnStartOperation, base.InteractionRayDirectionOnStartOperation);
		}

		// Token: 0x06009935 RID: 39221 RVA: 0x001DDA75 File Offset: 0x001DBC75
		public override void DropCurrentController(Action callback, bool fastDrop, Item nextControllerItem = null)
		{
			this._handsChangePacket.OperationType = (fastDrop ? GStruct234.EOperationType.FastDrop : GStruct234.EOperationType.Drop);
			this._handsChangePacket.ItemId = ((nextControllerItem != null) ? nextControllerItem.Id : null);
			base.DropCurrentController(callback, fastDrop, nextControllerItem);
		}

		// Token: 0x06009936 RID: 39222 RVA: 0x004C891C File Offset: 0x004C6B1C
		public override void Proceed(bool withNetwork, Callback<GInterface198> callback, bool scheduled = true)
		{
			ClientPlayer.Class1697 @class = new ClientPlayer.Class1697();
			@class.clientPlayer_0 = this;
			@class.withNetwork = withNetwork;
			Func<Player.EmptyHandsController> controllerFactory = new Func<Player.EmptyHandsController>(@class.method_0);
			@class.process = new Player.Process<Player.EmptyHandsController, GInterface198>(this, controllerFactory, null, false, Player.AbstractProcess.Completion.Sync, Player.AbstractProcess.Confirmation.Succeed, true);
			@class.confirmCallback = new Action(@class.method_1);
			@class.process.method_0(new Callback(@class.method_2), callback, scheduled);
		}

		// Token: 0x06009937 RID: 39223 RVA: 0x004C8988 File Offset: 0x004C6B88
		public override void Proceed(Weapon weapon, Callback<IFirearmHandsController> callback, bool scheduled = true)
		{
			ClientPlayer.Class1698 @class = new ClientPlayer.Class1698();
			@class.clientPlayer_0 = this;
			@class.weapon = weapon;
			bool fastHide = false;
			Player.FirearmController firearmController = this._handsController as Player.FirearmController;
			if (firearmController != null)
			{
				fastHide = firearmController.CheckForFastWeaponSwitch(@class.weapon);
			}
			Func<Player.FirearmController> controllerFactory = new Func<Player.FirearmController>(@class.method_0);
			@class.process = new Player.Process<Player.FirearmController, IFirearmHandsController>(this, controllerFactory, @class.weapon, fastHide, Player.AbstractProcess.Completion.Sync, Player.AbstractProcess.Confirmation.Unknown, true);
			@class.confirmCallback = new Action(@class.method_1);
			@class.process.method_0(new Callback(@class.method_2), callback, scheduled);
		}

		// Token: 0x06009938 RID: 39224 RVA: 0x004C8A18 File Offset: 0x004C6C18
		public override void Proceed(ThrowWeapItemClass throwWeap, Callback<IHandsThrowController> callback, bool scheduled = true)
		{
			ClientPlayer.Class1699 @class = new ClientPlayer.Class1699();
			@class.clientPlayer_0 = this;
			@class.throwWeap = throwWeap;
			Func<Player.GrenadeHandsController> controllerFactory = new Func<Player.GrenadeHandsController>(@class.method_0);
			@class.process = new Player.Process<Player.GrenadeHandsController, IHandsThrowController>(this, controllerFactory, @class.throwWeap, false, Player.AbstractProcess.Completion.Sync, Player.AbstractProcess.Confirmation.Unknown, true);
			@class.confirmCallback = new Action(@class.method_1);
			@class.process.method_0(new Callback(@class.method_2), callback, scheduled);
		}

		// Token: 0x06009939 RID: 39225 RVA: 0x004C8A88 File Offset: 0x004C6C88
		public override void Proceed(MedsItemClass meds, GStruct382<EBodyPart> bodyParts, Callback<GInterface203> callback, int animationVariant, bool scheduled = true)
		{
			ClientPlayer.Class1700 @class = new ClientPlayer.Class1700();
			@class.clientPlayer_0 = this;
			@class.meds = meds;
			@class.bodyParts = bodyParts;
			@class.animationVariant = animationVariant;
			Func<Player.MedsController> controllerFactory = new Func<Player.MedsController>(@class.method_0);
			@class.process = new Player.Process<Player.MedsController, GInterface203>(this, controllerFactory, @class.meds, false, Player.AbstractProcess.Completion.Sync, Player.AbstractProcess.Confirmation.Unknown, true);
			@class.confirmCallback = new Action(@class.method_1);
			@class.process.method_0(new Callback(@class.method_2), callback, scheduled);
		}

		// Token: 0x0600993A RID: 39226 RVA: 0x004C8B08 File Offset: 0x004C6D08
		public override void Proceed(FoodDrinkItemClass foodDrink, float amount, Callback<GInterface203> callback, int animationVariant, bool scheduled = true)
		{
			ClientPlayer.Class1701 @class = new ClientPlayer.Class1701();
			@class.clientPlayer_0 = this;
			@class.foodDrink = foodDrink;
			@class.amount = amount;
			@class.animationVariant = animationVariant;
			@class.bodyParts = default(GStruct382<EBodyPart>);
			@class.bodyParts.Add(EBodyPart.Head);
			Func<Player.MedsController> controllerFactory = new Func<Player.MedsController>(@class.method_0);
			@class.process = new Player.Process<Player.MedsController, GInterface203>(this, controllerFactory, @class.foodDrink, false, Player.AbstractProcess.Completion.Sync, Player.AbstractProcess.Confirmation.Unknown, true);
			@class.confirmCallback = new Action(@class.method_1);
			@class.process.method_0(new Callback(@class.method_2), callback, scheduled);
		}

		// Token: 0x0600993B RID: 39227 RVA: 0x004C8BA0 File Offset: 0x004C6DA0
		public override void Proceed(KnifeComponent knife, Callback<IKnifeController> callback, bool scheduled = true)
		{
			ClientPlayer.Class1702 @class = new ClientPlayer.Class1702();
			@class.clientPlayer_0 = this;
			@class.knife = knife;
			Func<Player.KnifeController> controllerFactory = new Func<Player.KnifeController>(@class.method_0);
			@class.process = new Player.Process<Player.KnifeController, IKnifeController>(this, controllerFactory, @class.knife.Item, false, Player.AbstractProcess.Completion.Sync, Player.AbstractProcess.Confirmation.Unknown, true);
			@class.confirmCallback = new Action(@class.method_1);
			@class.process.method_0(new Callback(@class.method_2), callback, scheduled);
		}

		// Token: 0x0600993C RID: 39228 RVA: 0x004C8C18 File Offset: 0x004C6E18
		public override void Proceed<T>(Item item, Callback<GInterface202> callback, bool scheduled = true)
		{
			ClientPlayer.Class1703<T> @class = new ClientPlayer.Class1703<T>();
			@class.clientPlayer_0 = this;
			@class.item = item;
			Func<T> controllerFactory = new Func<T>(@class.method_0);
			@class.process = new Player.Process<T, GInterface202>(this, controllerFactory, @class.item, false, Player.AbstractProcess.Completion.Sync, Player.AbstractProcess.Confirmation.Unknown, true);
			@class.confirmCallback = new Action(@class.method_1);
			@class.process.method_0(new Callback(@class.method_2), callback, scheduled);
		}

		// Token: 0x0600993D RID: 39229 RVA: 0x004C8C88 File Offset: 0x004C6E88
		public override void Proceed(ThrowWeapItemClass throwWeap, Callback<GInterface206> callback, bool scheduled = true)
		{
			ClientPlayer.Class1704 @class = new ClientPlayer.Class1704();
			@class.clientPlayer_0 = this;
			@class.throwWeap = throwWeap;
			Func<Player.QuickGrenadeThrowHandsController> controllerFactory = new Func<Player.QuickGrenadeThrowHandsController>(@class.method_0);
			@class.process = new Player.Process<Player.QuickGrenadeThrowHandsController, GInterface206>(this, controllerFactory, @class.throwWeap, false, Player.AbstractProcess.Completion.Sync, Player.AbstractProcess.Confirmation.Unknown, false);
			@class.confirmCallback = new Action(@class.method_1);
			@class.process.method_0(new Callback(@class.method_2), callback, scheduled);
		}

		// Token: 0x0600993E RID: 39230 RVA: 0x004C8CF8 File Offset: 0x004C6EF8
		public override void Proceed(KnifeComponent knife, Callback<GInterface207> callback, bool scheduled = true)
		{
			ClientPlayer.Class1705 @class = new ClientPlayer.Class1705();
			@class.clientPlayer_0 = this;
			@class.knife = knife;
			Func<Player.QuickKnifeKickController> controllerFactory = new Func<Player.QuickKnifeKickController>(@class.method_0);
			@class.process = new Player.Process<Player.QuickKnifeKickController, GInterface207>(this, controllerFactory, @class.knife.Item, true, Player.AbstractProcess.Completion.Sync, Player.AbstractProcess.Confirmation.Unknown, false);
			@class.confirmCallback = new Action(@class.method_1);
			@class.process.method_0(new Callback(@class.method_2), callback, scheduled);
		}

		// Token: 0x0600993F RID: 39231 RVA: 0x004C8D70 File Offset: 0x004C6F70
		public override void Proceed(Item item, Callback<IOnHandsUseCallback> callback, bool scheduled = true)
		{
			ClientPlayer.Class1706 @class = new ClientPlayer.Class1706();
			@class.clientPlayer_0 = this;
			@class.item = item;
			Func<Player.QuickUseItemController> controllerFactory = new Func<Player.QuickUseItemController>(@class.method_0);
			@class.process = new Player.Process<Player.QuickUseItemController, IOnHandsUseCallback>(this, controllerFactory, @class.item, true, Player.AbstractProcess.Completion.Sync, Player.AbstractProcess.Confirmation.Succeed, false);
			@class.confirmCallback = new Action(@class.method_1);
			@class.process.method_0(new Callback(@class.method_2), callback, scheduled);
		}

		// Token: 0x06009940 RID: 39232 RVA: 0x001DDAA9 File Offset: 0x001DBCA9
		public static void smethod_4(IResult result, Action confirmAction)
		{
			if (result.Succeed)
			{
				confirmAction();
			}
		}

		// Token: 0x06009941 RID: 39233 RVA: 0x004C8DE0 File Offset: 0x004C6FE0
		public uint method_203(Action<bool> confirmAction)
		{
			ClientPlayer.Class1707 @class = new ClientPlayer.Class1707();
			@class.confirmAction = confirmAction;
			@class.id = this.method_163();
			UnityEngine.Debug.Log("SetConfirmCallback id:" + @class.id.ToString());
			this.dictionary_0[@class.id] = new Callback(@class.method_0);
			return @class.id;
		}

		// Token: 0x170016E8 RID: 5864
		// (get) Token: 0x06009942 RID: 39234 RVA: 0x001DDAB9 File Offset: 0x001DBCB9
		public bool Boolean_1
		{
			get
			{
				return EFTDateTimeClass.UtcNow - this.TalkDateTime <= ClientPlayer.timeSpan_0;
			}
		}

		// Token: 0x170016E9 RID: 5865
		// (get) Token: 0x06009943 RID: 39235 RVA: 0x001DDAD5 File Offset: 0x001DBCD5
		// (set) Token: 0x06009944 RID: 39236 RVA: 0x001DDADD File Offset: 0x001DBCDD
		public DateTime TalkDateTime { get; set; }

		// Token: 0x06009945 RID: 39237 RVA: 0x004C8E44 File Offset: 0x004C7044
		public override void InitVoip(Player.EVoipState voipState)
		{
			if (voipState == Player.EVoipState.NotAvailable)
			{
				return;
			}
			SoundSettingsControllerClass settings = Singleton<SharedGameSettingsClass>.Instance.Sound.Settings;
			if (!this.voipSettingsClass.MicrophoneChecked)
			{
				voipState = Player.EVoipState.MicrophoneFail;
			}
			if (!settings.VoipEnabled)
			{
				voipState = Player.EVoipState.Off;
			}
			base.InitVoip(voipState);
			this.class1679_0 = new ClientPlayer.Class1679(this, settings);
			base.VoipController = this.class1679_0;
		}

		// Token: 0x06009946 RID: 39238 RVA: 0x001DDAE6 File Offset: 0x001DBCE6
		public void VoipAbuseNotification(string reporterId)
		{
			ClientPlayer.Class1679 @class = this.class1679_0;
			if (@class == null)
			{
				return;
			}
			@class.method_0(reporterId);
		}

		// Token: 0x06009949 RID: 39241 RVA: 0x001DDB0E File Offset: 0x001DBD0E
		[CompilerGenerated]
		public void method_204(IResult result)
		{
			if (result.Failed)
			{
				this.Logger.LogError(result.Error, Array.Empty<object>());
			}
		}

		// Token: 0x0600994A RID: 39242 RVA: 0x004C8F28 File Offset: 0x004C7128
		[CompilerGenerated]
		public void method_205(IResult result)
		{
			if (result.Succeed)
			{
				return;
			}
			base.MovementContext.PlayerAnimatorSetStationary(false);
			base.MovementContext.PlayerAnimatorSetApproached(true);
			base.CurrentManagedState.DropStationary();
			if (base.MovementContext.StationaryWeapon != null)
			{
				base.MovementContext.StationaryWeapon.Unlock(base.ProfileId);
			}
		}

		// Token: 0x04007D1B RID: 32027
		private const float float_0 = 2.17f;

		// Token: 0x04007D1C RID: 32028
		private static Queue<Tuple<ushort, DateTime>> queue_0;

		// Token: 0x04007D1D RID: 32029
		private float float_1;

		// Token: 0x04007D1E RID: 32030
		private float float_2;

		// Token: 0x04007D1F RID: 32031
		private const float float_3 = 0.3f;

		// Token: 0x04007D20 RID: 32032
		private ClientPlayer.Class2443 class2443_0;

		// Token: 0x04007D21 RID: 32033
		private GClass3012 gclass3012_0;

		// Token: 0x04007D22 RID: 32034
		private ClientPlayer.IDataSender iDataSender;

		// Token: 0x04007D23 RID: 32035
		private readonly Dictionary<uint, Callback> dictionary_0 = new Dictionary<uint, Callback>();

		// Token: 0x04007D24 RID: 32036
		private uint uint_0;

		// Token: 0x04007D25 RID: 32037
		public int ScavExfilMask;

		// Token: 0x04007D26 RID: 32038
		private readonly Dictionary<uint, Action<ClientPlayer.Struct555>> dictionary_1 = new Dictionary<uint, Action<ClientPlayer.Struct555>>();

		// Token: 0x04007D27 RID: 32039
		private ushort ushort_0;

		// Token: 0x04007D28 RID: 32040
		private long long_0;

		// Token: 0x04007D29 RID: 32041
		private long long_1;

		// Token: 0x04007D2A RID: 32042
		private GClass836 gclass836_0 = new GClass836(8);

		// Token: 0x04007D2B RID: 32043
		private VoipSettingsClass voipSettingsClass;

		// Token: 0x04007D2C RID: 32044
		private ClientPlayer.Class1679 class1679_0;

		// Token: 0x04007D2D RID: 32045
		private Interface13 interface13_0;

		// Token: 0x04007D2E RID: 32046
		private ClientGameWorld clientGameWorld_0;

		// Token: 0x04007D2F RID: 32047
		private Action action_0;

		// Token: 0x04007D30 RID: 32048
		private Action action_1;

		// Token: 0x04007D31 RID: 32049
		private Action action_2;

		// Token: 0x04007D32 RID: 32050
		private Action action_3;

		// Token: 0x04007D33 RID: 32051
		private bool bool_1;

		// Token: 0x04007D34 RID: 32052
		private bool bool_2;

		// Token: 0x04007D35 RID: 32053
		private ClientPlayer.Struct556 struct556_0;

		// Token: 0x04007D36 RID: 32054
		private ERaidMode eraidMode_0;

		// Token: 0x04007D37 RID: 32055
		private GStruct223 gstruct223_0;

		// Token: 0x04007D38 RID: 32056
		private GStruct225 gstruct225_0;

		// Token: 0x04007D39 RID: 32057
		private GStruct226 gstruct226_0;

		// Token: 0x04007D3A RID: 32058
		private MountingPacketStruct mountingPacketStruct;

		// Token: 0x04007D3B RID: 32059
		private GStruct224 gstruct224_0;

		// Token: 0x04007D3C RID: 32060
		private GClass2109 gclass2109_0;

		// Token: 0x04007D3D RID: 32061
		public bool TranslateNetCommands;

		// Token: 0x04007D3E RID: 32062
		private Vector3 vector3_0;

		// Token: 0x04007D3F RID: 32063
		private MovementInfoPacketStruct movementInfoPacketStruct;

		// Token: 0x04007D40 RID: 32064
		[CompilerGenerated]
		private bool bool_3;

		// Token: 0x04007D41 RID: 32065
		public GClass2072 DeferredNetworkMessage = new GClass2072();

		// Token: 0x04007D42 RID: 32066
		private IDataReader iDataReader = new GClass1364(new byte[16384]);

		// Token: 0x04007D43 RID: 32067
		private readonly Queue<BaseInventoryOperationClass> queue_1 = new Queue<BaseInventoryOperationClass>();

		// Token: 0x04007D44 RID: 32068
		[CompilerGenerated]
		private Action<bool> action_4;

		// Token: 0x04007D45 RID: 32069
		[CompilerGenerated]
		private Action<GStruct179> action_5;

		// Token: 0x04007D46 RID: 32070
		private readonly GClass826<NetworkPlayer.ClientShot> gclass826_0 = new GClass826<NetworkPlayer.ClientShot>(30);

		// Token: 0x04007D47 RID: 32071
		private IBackEndSession iBackEndSession;

		// Token: 0x04007D48 RID: 32072
		private bool bool_4;

		// Token: 0x04007D49 RID: 32073
		private bool bool_5;

		// Token: 0x04007D4A RID: 32074
		private float float_4;

		// Token: 0x04007D4B RID: 32075
		private readonly GClass718 gclass718_0 = new GClass718(LoggerMode.Add);

		// Token: 0x04007D4C RID: 32076
		protected GStruct234 _handsChangePacket;

		// Token: 0x04007D4D RID: 32077
		private GStruct215 gstruct215_0;

		// Token: 0x04007D4E RID: 32078
		private PlayerInteractPacket playerInteractPacket;

		// Token: 0x04007D4F RID: 32079
		private GStruct216 gstruct216_0;

		// Token: 0x04007D50 RID: 32080
		private TransitInteractionPacketStruct transitInteractionPacketStruct;

		// Token: 0x04007D51 RID: 32081
		private InteractPacketStruct interactPacketStruct;

		// Token: 0x04007D52 RID: 32082
		protected GStruct228 _lootInteractionPacket;

		// Token: 0x04007D53 RID: 32083
		private StationaryPacketStruct stationaryPacketStruct;

		// Token: 0x04007D54 RID: 32084
		private GStruct221 gstruct221_0;

		// Token: 0x04007D55 RID: 32085
		private GStruct210 gstruct210_0;

		// Token: 0x04007D56 RID: 32086
		private GStruct210 gstruct210_1;

		// Token: 0x04007D57 RID: 32087
		private bool bool_6;

		// Token: 0x04007D58 RID: 32088
		private bool bool_7;

		// Token: 0x04007D59 RID: 32089
		private const int int_0 = 20;

		// Token: 0x04007D5A RID: 32090
		private static readonly TimeSpan timeSpan_0 = TimeSpan.FromSeconds(1.0);

		// Token: 0x04007D5B RID: 32091
		[CompilerGenerated]
		private DateTime dateTime_0;

		// Token: 0x02002C1F RID: 11295
		public readonly struct Struct555
		{
			// Token: 0x06012F8C RID: 77708 RVA: 0x002462E9 File Offset: 0x002444E9
			public Struct555(int inventoryHash, bool badBeforeExecution, EOperationStatus status, string error)
			{
				this.InventoryHash = inventoryHash;
				this.BadBeforeExecution = badBeforeExecution;
				this.Status = status;
				this.Error = error;
			}

			// Token: 0x0400F8BD RID: 63677
			public readonly int InventoryHash;

			// Token: 0x0400F8BE RID: 63678
			public readonly bool BadBeforeExecution;

			// Token: 0x0400F8BF RID: 63679
			public readonly EOperationStatus Status;

			// Token: 0x0400F8C0 RID: 63680
			public readonly string Error;
		}

		// Token: 0x02002C20 RID: 11296
		// (Invoke) Token: 0x06012F8E RID: 77710
		public delegate void GDelegate74(NetworkChannel channel, NetworkMessageType messageType, in ArraySegment<byte> segment);

		// Token: 0x02002C21 RID: 11297
		public struct Struct556
		{
			// Token: 0x0400F8C1 RID: 63681
			public string calledOnSceneName;

			// Token: 0x0400F8C2 RID: 63682
			public int cutseneID;
		}

		// Token: 0x02002C22 RID: 11298
		public interface IDataSender
		{
			// Token: 0x06012F91 RID: 77713
			void Send(ref GStruct210 client2ServerPacket, float deltaTime, float time, float lastServerTime);

			// Token: 0x06012F92 RID: 77714
			void Dispatch();

			// Token: 0x17003062 RID: 12386
			// (get) Token: 0x06012F93 RID: 77715
			ulong BytesWritten { get; }

			// Token: 0x14000496 RID: 1174
			// (add) Token: 0x06012F94 RID: 77716
			// (remove) Token: 0x06012F95 RID: 77717
			event ClientPlayer.GClass2351.GDelegate75 DataSentEvent;
		}

		// Token: 0x02002C23 RID: 11299
		public class GClass2351 : ClientPlayer.IDataSender
		{
			// Token: 0x14000497 RID: 1175
			// (add) Token: 0x06012F96 RID: 77718 RVA: 0x006AB6C0 File Offset: 0x006A98C0
			// (remove) Token: 0x06012F97 RID: 77719 RVA: 0x006AB6F8 File Offset: 0x006A98F8
			public event ClientPlayer.GClass2351.GDelegate75 Event_0
			{
				[CompilerGenerated]
				add
				{
					ClientPlayer.GClass2351.GDelegate75 gdelegate = this.gdelegate75_0;
					ClientPlayer.GClass2351.GDelegate75 gdelegate2;
					do
					{
						gdelegate2 = gdelegate;
						ClientPlayer.GClass2351.GDelegate75 value2 = (ClientPlayer.GClass2351.GDelegate75)Delegate.Combine(gdelegate2, value);
						gdelegate = Interlocked.CompareExchange<ClientPlayer.GClass2351.GDelegate75>(ref this.gdelegate75_0, value2, gdelegate2);
					}
					while (gdelegate != gdelegate2);
				}
				[CompilerGenerated]
				remove
				{
					ClientPlayer.GClass2351.GDelegate75 gdelegate = this.gdelegate75_0;
					ClientPlayer.GClass2351.GDelegate75 gdelegate2;
					do
					{
						gdelegate2 = gdelegate;
						ClientPlayer.GClass2351.GDelegate75 value2 = (ClientPlayer.GClass2351.GDelegate75)Delegate.Remove(gdelegate2, value);
						gdelegate = Interlocked.CompareExchange<ClientPlayer.GClass2351.GDelegate75>(ref this.gdelegate75_0, value2, gdelegate2);
					}
					while (gdelegate != gdelegate2);
				}
			}

			// Token: 0x06012F98 RID: 77720 RVA: 0x006AB730 File Offset: 0x006A9930
			public GClass2351(ClientPlayer player, ClientPlayer.GDelegate74 sendDelegate, int sendRateFramesLimit)
			{
				this.ClientPlayer_0 = player;
				this.Gdelegate74_0 = sendDelegate;
				byte[] buffer = new byte[10000];
				this.Ginterface131_0 = new GClass1368(buffer);
				if (sendRateFramesLimit <= 10)
				{
					sendRateFramesLimit = 120;
				}
				this.Float_0 = 1f / (float)sendRateFramesLimit;
			}

			// Token: 0x17003063 RID: 12387
			// (get) Token: 0x06012F99 RID: 77721 RVA: 0x00246308 File Offset: 0x00244508
			public ulong BytesWritten
			{
				get
				{
					return this.Ulong_0;
				}
			}

			// Token: 0x14000498 RID: 1176
			// (add) Token: 0x06012F9A RID: 77722 RVA: 0x00246310 File Offset: 0x00244510
			// (remove) Token: 0x06012F9B RID: 77723 RVA: 0x00246319 File Offset: 0x00244519
			public event ClientPlayer.GClass2351.GDelegate75 DataSentEvent
			{
				add
				{
					this.Event_0 += value;
				}
				remove
				{
					this.Event_0 -= value;
				}
			}

			// Token: 0x06012F9C RID: 77724 RVA: 0x006AB79C File Offset: 0x006A999C
			public void Send(ref GStruct210 client2ServerPacket, float deltaTime, float time, float lastServerTime)
			{
				bool flag = client2ServerPacket.HasCriticalData || this.Int_0 <= 0 || client2ServerPacket.HasImportantData;
				client2ServerPacket.HasCriticalData = flag;
				client2ServerPacket.TempDeltaTime = deltaTime;
				client2ServerPacket.ClientTime = time;
				if (flag)
				{
					this.Int_0 = 5;
				}
				else
				{
					this.Int_0--;
				}
				this.Gclass826_0.Enqueue(client2ServerPacket);
				this.Bool_0 = (this.Bool_0 || flag);
				this.method_0(lastServerTime);
			}

			// Token: 0x06012F9D RID: 77725 RVA: 0x006AB81C File Offset: 0x006A9A1C
			public void Dispatch()
			{
				if (this.Gclass826_0.Size == 0)
				{
					return;
				}
				if (this.PreventDispatch && this.Gclass826_0.Size <= this.Gclass826_0.ReservedSize)
				{
					return;
				}
				float time = Time.time;
				if (!this.Bool_0 && time < this.Float_1)
				{
					return;
				}
				this.Float_1 = time + this.Float_0;
				this.Bool_0 = false;
				this.Ginterface131_0.Reset();
				int size = this.Gclass826_0.Size;
				this.Ginterface131_0.WriteLimitedInt32(size, 0, 127, BitPackingTag.IClientPlayerDataSenderPacketsCount);
				for (int i = 0; i < size; i++)
				{
					GStruct210 gstruct = this.Gclass826_0[i];
					gstruct.DeltaTimeFromLastCriticalPacket = this.Float_2 + gstruct.TempDeltaTime;
					GStruct210.SerializeDiffUsing(this.Ginterface131_0, ref gstruct, this.Gstruct210_0);
					this.Float_2 = gstruct.DeltaTimeFromLastCriticalPacket;
					if (this.Gstruct210_0.FrameId >= gstruct.FrameId)
					{
						UnityEngine.Debug.LogErrorFormat("Last critical id {0}, next critical {1}", new object[]
						{
							this.Gstruct210_0.FrameId,
							gstruct.FrameId
						});
					}
					if (gstruct.HasCriticalData)
					{
						this.Float_2 = 0f;
						this.Gstruct210_0 = gstruct;
					}
				}
				this.Ginterface131_0.Flush();
				this.Gclass826_0.Clear();
				byte[] buffer = this.Ginterface131_0.Buffer;
				int bytesWritten = this.Ginterface131_0.BytesWritten;
				if (bytesWritten > 8192)
				{
					GClass813.LogErrorFormat("frame is too big: {0}; packets count: {1}; last values:\n{2}\navg values:\n{3}", new object[]
					{
						bytesWritten,
						size,
						GClass21.LastValues(),
						GClass21.AVGStats()
					});
				}
				ArraySegment<byte> arraySegment = new ArraySegment<byte>(buffer, 0, bytesWritten);
				this.Gdelegate74_0(NetworkChannel.Reliable, NetworkMessageType.MsgTypePlayerSynchronization, arraySegment);
				this.Ulong_0 += (ulong)((long)bytesWritten);
				ClientPlayer.GClass2351.GDelegate75 gdelegate = this.gdelegate75_0;
				if (gdelegate == null)
				{
					return;
				}
				gdelegate(this.ClientPlayer_0, bytesWritten, this.Ulong_0);
			}

			// Token: 0x06012F9E RID: 77726 RVA: 0x006ABA1C File Offset: 0x006A9C1C
			public void method_0(float lastServerTime)
			{
				GStruct214 gstruct = default(GStruct214);
				gstruct.Iteration = this.ClientPlayer_0.MovementIteration;
				gstruct.LastServerTime = lastServerTime;
				gstruct.ClientTime = Time.time;
				gstruct.TransformPosition = this.ClientPlayer_0.MovementContext.TransformPosition;
				gstruct.Rotation = this.ClientPlayer_0.MovementContext.Rotation;
				gstruct.MovementDirection = this.ClientPlayer_0.MovementContext.MovementDirection;
				gstruct.State = this.ClientPlayer_0.MovementContext.CurrentState.Name;
				this.Ginterface131_0.Reset();
				gstruct.Serialize(this.Ginterface131_0);
				this.Ginterface131_0.Flush();
				ArraySegment<byte> arraySegment = new ArraySegment<byte>(this.Ginterface131_0.Buffer, 0, this.Ginterface131_0.BytesWritten);
				this.Gdelegate74_0(NetworkChannel.Unreliable, NetworkMessageType.MsgTypeFastPlayerSynchronization, arraySegment);
			}

			// Token: 0x0400F8C3 RID: 63683
			[NonSerialized]
			public ClientPlayer ClientPlayer_0;

			// Token: 0x0400F8C4 RID: 63684
			[NonSerialized]
			public ClientPlayer.GDelegate74 Gdelegate74_0;

			// Token: 0x0400F8C5 RID: 63685
			[NonSerialized]
			public GInterface131 Ginterface131_0;

			// Token: 0x0400F8C6 RID: 63686
			[NonSerialized]
			public GStruct210 Gstruct210_0 = GStruct210.DEFAULT_CLIENT2_SERVER_PACKET;

			// Token: 0x0400F8C7 RID: 63687
			[NonSerialized]
			public GClass826<GStruct210> Gclass826_0 = new GClass826<GStruct210>(127);

			// Token: 0x0400F8C8 RID: 63688
			[NonSerialized]
			public ulong Ulong_0;

			// Token: 0x0400F8C9 RID: 63689
			[NonSerialized]
			public float Float_0;

			// Token: 0x0400F8CA RID: 63690
			[NonSerialized]
			public float Float_1;

			// Token: 0x0400F8CB RID: 63691
			[NonSerialized]
			public float Float_2;

			// Token: 0x0400F8CC RID: 63692
			[NonSerialized]
			public int Int_0;

			// Token: 0x0400F8CD RID: 63693
			[CompilerGenerated]
			private ClientPlayer.GClass2351.GDelegate75 gdelegate75_0;

			// Token: 0x0400F8CE RID: 63694
			public bool PreventDispatch;

			// Token: 0x0400F8CF RID: 63695
			[NonSerialized]
			public bool Bool_0;

			// Token: 0x02003A68 RID: 14952
			// (Invoke) Token: 0x0601607A RID: 90234
			public delegate void GDelegate75(ClientPlayer player, int bytes, ulong totalBytes);
		}

		// Token: 0x02002C24 RID: 11300
		public class Class2443 : Player.PlayerOwnerInventoryController, Interface18
		{
			// Token: 0x17003064 RID: 12388
			// (get) Token: 0x06012F9F RID: 77727 RVA: 0x00246322 File Offset: 0x00244522
			public override IPlayerSearchController PlayerSearchController { get; }

			// Token: 0x06012FA0 RID: 77728 RVA: 0x006ABB0C File Offset: 0x006A9D0C
			public Class2443(ClientPlayer player, Profile profile, MongoID firstId, ushort firstOperationId) : base(player, profile, false)
			{
				this.ClientPlayer_0 = player;
				this.MongoID_0 = firstId;
				this.Ushort_0 = firstOperationId;
				IPlayerSearchController playerSearchController2;
				if (player.IsAI)
				{
					IPlayerSearchController playerSearchController = new BotSearchControllerClass(profile);
					playerSearchController2 = playerSearchController;
				}
				else
				{
					IPlayerSearchController playerSearchController = new GClass2237(profile, this);
					playerSearchController2 = playerSearchController;
				}
				this.PlayerSearchController = playerSearchController2;
			}

			// Token: 0x06012FA1 RID: 77729 RVA: 0x0024632A File Offset: 0x0024452A
			public OperationDataStruct CreateOperationFromDescriptor(BaseDescriptorClass descriptor)
			{
				base.method_13(descriptor);
				return descriptor.ToInventoryOperation(this.ClientPlayer_0);
			}

			// Token: 0x06012FA2 RID: 77730 RVA: 0x00246344 File Offset: 0x00244544
			public override SearchContentOperation vmethod_2(SearchableItemItemClass item)
			{
				return new GClass3517(base.method_12(), this, item);
			}

			// Token: 0x06012FA3 RID: 77731 RVA: 0x006ABB5C File Offset: 0x006A9D5C
			public void method_42(SearchContentOperation operation)
			{
				this.ClientPlayer_0.gstruct210_0.StopSearchContentPacket = new GStruct183?(new GStruct183
				{
					ItemId = operation.Item.Id
				});
			}

			// Token: 0x06012FA4 RID: 77732 RVA: 0x006ABB9C File Offset: 0x006A9D9C
			public void method_43(int inventoryHashSum, bool badBeforeExecuting, BaseInventoryOperationClass operation)
			{
				if (badBeforeExecuting)
				{
					this.Logger.LogError("INVENTORY NOT IN SYNC BEFORE " + ((operation != null) ? operation.ToString() : null), Array.Empty<object>());
					return;
				}
				if (base.Inventory.CheckHash && inventoryHashSum != base.Inventory.CreateInventoryHashSum(null))
				{
					this.Logger.LogError("INVENTORY NOT IN SYNC AFTER " + ((operation != null) ? operation.ToString() : null), Array.Empty<object>());
				}
			}

			// Token: 0x06012FA5 RID: 77733 RVA: 0x006ABC18 File Offset: 0x006A9E18
			public uint method_44<T>(T operation, Action<ClientPlayer.Struct555> callback) where T : BaseInventoryOperationClass
			{
				ushort id = operation.Id;
				this.ClientPlayer_0.dictionary_1.Add((uint)id, callback);
				return (uint)id;
			}

			// Token: 0x06012FA6 RID: 77734 RVA: 0x00246353 File Offset: 0x00244553
			public override void ExecuteStationaryOperation(StationaryWeapon stationaryWeapon, Callback callback = null)
			{
				this.ClientPlayer_0.ushort_0 = base.NextOperationId;
				base.ExecuteStationaryOperation(stationaryWeapon, callback);
			}

			// Token: 0x06012FA7 RID: 77735 RVA: 0x006ABC44 File Offset: 0x006A9E44
			public override void vmethod_1(BaseInventoryOperationClass operation, Callback callback)
			{
				ClientPlayer.Class2443.Class1678 @class = new ClientPlayer.Class2443.Class1678();
				@class.operation = operation;
				@class.class2443_0 = this;
				@class.callback = callback;
				if (!this.vmethod_0(@class.operation))
				{
					@class.operation.Dispose();
					Callback callback2 = @class.callback;
					if (callback2 == null)
					{
						return;
					}
					callback2.Fail("LOCAL: hands controller can't perform this operation");
					return;
				}
				else
				{
					@class.lastServerResult = default(ClientPlayer.Struct555);
					@class.operationResult = null;
					uint callbackId = this.method_44<BaseInventoryOperationClass>(@class.operation, new Action<ClientPlayer.Struct555>(@class.method_1));
					EFTWriterClass eftwriterClass = new EFTWriterClass();
					eftwriterClass.WritePolymorph(@class.operation.ToDescriptor());
					GStruct252 inventoryCommandPacket = new GStruct252
					{
						CallbackId = callbackId,
						CommandBytes = eftwriterClass.ToArray(),
						InventoryHashSum = base.Inventory.CreateInventoryHashSum(null)
					};
					if (@class.operation is MoveOperationClass)
					{
						this.ClientPlayer_0.gstruct210_0.AddInventoryCommand(inventoryCommandPacket, this.ClientPlayer_0.InteractionRayOriginOnStartOperation, this.ClientPlayer_0.InteractionRayDirectionOnStartOperation);
						return;
					}
					this.ClientPlayer_0.gstruct210_0.AddInventoryCommand(inventoryCommandPacket);
					return;
				}
			}

			// Token: 0x06012FA8 RID: 77736 RVA: 0x006ABD58 File Offset: 0x006A9F58
			public override void NotifyMagazineChecked(string name)
			{
				NotificationManagerClass.DisplayMessageNotification("Magazine checked: ".Localized(null) + name.Localized(null), ENotificationDurationType.Default, ENotificationIconType.Default, null);
			}

			// Token: 0x06012FA9 RID: 77737 RVA: 0x0024636E File Offset: 0x0024456E
			public override void GetTraderServicesDataFromServer(string traderId)
			{
				this.ClientPlayer_0.GetTraderServicesDataFromServer(traderId);
			}

			// Token: 0x0400F8D0 RID: 63696
			[NonSerialized]
			public ClientPlayer ClientPlayer_0;

			// Token: 0x0400F8D1 RID: 63697
			[CompilerGenerated]
			[NonSerialized]
			public IPlayerSearchController IplayerSearchController_0;

			// Token: 0x02003A69 RID: 14953
			[CompilerGenerated]
			public class Class1678
			{
				// Token: 0x0601607E RID: 90238 RVA: 0x00736BE8 File Offset: 0x00734DE8
				public void method_0(IResult result)
				{
					IResult result2 = this.operationResult;
					if (result2 == null || !result2.Failed)
					{
						this.operationResult = result;
					}
					EOperationStatus status = this.lastServerResult.Status;
					if (!status.Finished())
					{
						return;
					}
					EOperationStatus status2 = this.operation.Status;
					if (status2.InProgress())
					{
						GInterface441 ginterface = this.operation as GInterface441;
						if (ginterface != null)
						{
							ginterface.Terminate();
						}
						return;
					}
					this.operation.Dispose();
					if (status2 == status)
					{
						this.class2443_0.method_43(this.lastServerResult.InventoryHash, this.lastServerResult.BadBeforeExecution, this.operation);
					}
					else if (status2.Finished())
					{
						this.class2443_0.Logger.LogError(string.Format("{0} - Operation critical failure - status mismatch: {1} server status: {2} client status: {3} - {4}", new object[]
						{
							this.class2443_0.ID,
							this.operation.Id,
							status,
							status2,
							this.operation
						}), Array.Empty<object>());
					}
					Callback callback = this.callback;
					if (callback == null)
					{
						return;
					}
					callback(this.operationResult);
				}

				// Token: 0x0601607F RID: 90239 RVA: 0x00736D0C File Offset: 0x00734F0C
				public void method_1(ClientPlayer.Struct555 serverState)
				{
					this.lastServerResult = serverState;
					switch (serverState.Status)
					{
					case EOperationStatus.Started:
						this.class2443_0.method_43(serverState.InventoryHash, serverState.BadBeforeExecution, this.operation);
						this.operation.method_0(new Callback(this.method_2));
						return;
					case EOperationStatus.Succeeded:
						this.method_0(SuccessfulResult.New);
						return;
					case EOperationStatus.Failed:
						this.class2443_0.Logger.LogError(string.Format("{0} - Client operation rejected by server: {1} - {2}\r\nReason: {3}", new object[]
						{
							this.class2443_0.ID,
							this.operation.Id,
							this.operation,
							serverState.Error
						}), Array.Empty<object>());
						this.method_0(new FailedResult(serverState.Error, 0));
						return;
					default:
						throw new Exception(string.Format("{0} - Wrong server operation state: {1} state: {2} - {3}", new object[]
						{
							this.class2443_0.ID,
							this.operation.Id,
							serverState.Status,
							this.operation
						}));
					}
				}

				// Token: 0x06016080 RID: 90240 RVA: 0x00736E34 File Offset: 0x00735034
				public void method_2(IResult executeResult)
				{
					if (!executeResult.Succeed)
					{
						this.class2443_0.Logger.LogError(string.Format("{0} - Client operation critical failure: {1} server status: {2} - {3}\r\nError: {4}", new object[]
						{
							this.class2443_0.ID,
							this.operation.Id,
							this.lastServerResult.Status,
							this.operation,
							executeResult.Error
						}), Array.Empty<object>());
					}
					this.method_0(executeResult);
				}

				// Token: 0x04012B1A RID: 76570
				public IResult operationResult;

				// Token: 0x04012B1B RID: 76571
				public ClientPlayer.Struct555 lastServerResult;

				// Token: 0x04012B1C RID: 76572
				public BaseInventoryOperationClass operation;

				// Token: 0x04012B1D RID: 76573
				public ClientPlayer.Class2443 class2443_0;

				// Token: 0x04012B1E RID: 76574
				public Callback callback;
			}
		}

		// Token: 0x02002C25 RID: 11301
		public class Class1679 : IPlayerVoipController, IDisposable
		{
			// Token: 0x17003065 RID: 12389
			// (get) Token: 0x06012FAA RID: 77738 RVA: 0x0024637C File Offset: 0x0024457C
			public DissonanceComms DissonanceComms_0
			{
				get
				{
					return this.ClientPlayer_0.DissonanceComms;
				}
			}

			// Token: 0x17003066 RID: 12390
			// (get) Token: 0x06012FAB RID: 77739 RVA: 0x00246389 File Offset: 0x00244589
			public TimeSpan TimeSpan_0 { get; }

			// Token: 0x17003067 RID: 12391
			// (get) Token: 0x06012FAC RID: 77740 RVA: 0x00246391 File Offset: 0x00244591
			public TimeSpan TimeSpan_1 { get; }

			// Token: 0x17003068 RID: 12392
			// (get) Token: 0x06012FAD RID: 77741 RVA: 0x00246399 File Offset: 0x00244599
			public TimeSpan TimeSpan_2 { get; }

			// Token: 0x17003069 RID: 12393
			// (get) Token: 0x06012FAE RID: 77742 RVA: 0x002463A1 File Offset: 0x002445A1
			public TimeSpan TimeSpan_3 { get; }

			// Token: 0x06012FAF RID: 77743 RVA: 0x006ABD8C File Offset: 0x006A9F8C
			public Class1679([NotNull] ClientPlayer clientPlayer, [NotNull] SoundSettingsControllerClass soundSettings)
			{
				Player.EVoipState voipState = clientPlayer.VoipState;
				this.ClientPlayer_0 = clientPlayer;
				PushToTalkSettingsClass pushToTalkSettings = this.ClientPlayer_0.voipSettingsClass.PushToTalkSettings;
				this.TimeSpan_0 = TimeSpan.FromSeconds((double)pushToTalkSettings.BlockingTime);
				this.TimeSpan_1 = TimeSpan.FromSeconds((double)pushToTalkSettings.SpeakingSecondsInterval);
				this.TimeSpan_2 = TimeSpan.FromSeconds((double)pushToTalkSettings.SpeakingSecondsLimit);
				this.TimeSpan_3 = this.TimeSpan_1 - this.TimeSpan_2;
				if (this.DissonanceComms_0 == null)
				{
					this.Class1681_0 = new ClientPlayer.Class1679.Class1689();
				}
				else
				{
					this.Class1680_0 = ClientPlayer.Class1679.Class1680.smethod_0(pushToTalkSettings.ActivationsLimit, pushToTalkSettings.ActivationsInterval, pushToTalkSettings.SpeakingSecondsInterval);
					this.Class1685_0 = new ClientPlayer.Class1679.Class1685();
					this.Class1683_0 = new ClientPlayer.Class1679.Class1683();
					this.Class1690_0 = new ClientPlayer.Class1679.Class1690();
					this.Class1686_0 = new ClientPlayer.Class1679.Class1686();
					this.Class1687_0 = new ClientPlayer.Class1679.Class1687();
					this.Class1688_0 = ClientPlayer.Class1679.Class1688.smethod_0(this);
					this.Class1689_0 = new ClientPlayer.Class1679.Class1689();
					switch (voipState)
					{
					case Player.EVoipState.Available:
						this.Class1681_0 = this.Class1683_0;
						break;
					case Player.EVoipState.Off:
						this.Class1681_0 = this.Class1685_0;
						break;
					case Player.EVoipState.Banned:
						this.Class1681_0 = this.Class1688_0;
						break;
					case Player.EVoipState.MicrophoneFail:
						this.Class1681_0 = this.Class1689_0;
						break;
					default:
						UnityEngine.Debug.LogError(string.Format("Invalid voip initializing state:{0}", voipState));
						this.Class1681_0 = this.Class1685_0;
						break;
					}
				}
				this.Status = new BindableStateClass<EVoipControllerStatus>(this.Class1681_0.EVoipControllerStatus_0, GClass866<EVoipControllerStatus>.EqualityComparer);
				this.HasInteraction = new BindableStateClass<bool>();
				this.TalkDetected = new BindableStateClass<bool>();
				this.Class1681_0.Class1679_0 = this;
				this.Class1681_0.vmethod_0();
				try
				{
					this.CompositeDisposableClass.BindState<bool>(soundSettings.VoipEnabled, new Action<bool>(this.method_5));
				}
				catch (Exception exception)
				{
					UnityEngine.Debug.LogError("Failed to bind to soundSettings.VoipEnabled");
					UnityEngine.Debug.LogException(exception);
				}
				try
				{
					this.CompositeDisposableClass.BindState<string>(soundSettings.VoipDevice, new Action<string>(this.method_7));
				}
				catch (Exception exception2)
				{
					UnityEngine.Debug.LogError("Failed to bind to soundSettings.VoipDevice");
					UnityEngine.Debug.LogException(exception2);
				}
				try
				{
					AudioSettings.OnAudioConfigurationChanged += this.method_6;
					this.CompositeDisposableClass.AddDisposable(new Action(this.method_13));
				}
				catch (Exception arg)
				{
					UnityEngine.Debug.LogError(string.Format("Failed to subscribe to AudioSettings.OnAudioConfigurationChanged: {0}", arg));
				}
			}

			// Token: 0x06012FB0 RID: 77744 RVA: 0x006AC028 File Offset: 0x006AA228
			public void Dispose()
			{
				this.CompositeDisposableClass.Dispose();
				ClientPlayer clientPlayer = Interlocked.Exchange<ClientPlayer>(ref this.ClientPlayer_0, null);
				if (clientPlayer != null)
				{
					clientPlayer.VoipController = null;
				}
			}

			// Token: 0x1700306A RID: 12394
			// (get) Token: 0x06012FB1 RID: 77745 RVA: 0x002463A9 File Offset: 0x002445A9
			public BindableStateClass<EVoipControllerStatus> Status { get; }

			// Token: 0x1700306B RID: 12395
			// (get) Token: 0x06012FB2 RID: 77746 RVA: 0x002463B1 File Offset: 0x002445B1
			public BindableStateClass<bool> HasInteraction { get; }

			// Token: 0x1700306C RID: 12396
			// (get) Token: 0x06012FB3 RID: 77747 RVA: 0x002463B9 File Offset: 0x002445B9
			public BindableStateClass<bool> TalkDetected { get; }

			// Token: 0x14000499 RID: 1177
			// (add) Token: 0x06012FB4 RID: 77748 RVA: 0x006AC060 File Offset: 0x006AA260
			// (remove) Token: 0x06012FB5 RID: 77749 RVA: 0x006AC098 File Offset: 0x006AA298
			public event Action<string> AbuseNotification
			{
				[CompilerGenerated]
				add
				{
					Action<string> action = this.action_0;
					Action<string> action2;
					do
					{
						action2 = action;
						Action<string> value2 = (Action<string>)Delegate.Combine(action2, value);
						action = Interlocked.CompareExchange<Action<string>>(ref this.action_0, value2, action2);
					}
					while (action != action2);
				}
				[CompilerGenerated]
				remove
				{
					Action<string> action = this.action_0;
					Action<string> action2;
					do
					{
						action2 = action;
						Action<string> value2 = (Action<string>)Delegate.Remove(action2, value);
						action = Interlocked.CompareExchange<Action<string>>(ref this.action_0, value2, action2);
					}
					while (action != action2);
				}
			}

			// Token: 0x06012FB6 RID: 77750 RVA: 0x002463C1 File Offset: 0x002445C1
			public void method_0(string reporterId)
			{
				Action<string> action = this.action_0;
				if (action == null)
				{
					return;
				}
				action(reporterId);
			}

			// Token: 0x06012FB7 RID: 77751 RVA: 0x002463D4 File Offset: 0x002445D4
			public void Update()
			{
				if (this.Bool_1)
				{
					return;
				}
				this.Class1681_0.Update();
				this.method_1();
			}

			// Token: 0x06012FB8 RID: 77752 RVA: 0x002463F0 File Offset: 0x002445F0
			public void method_1()
			{
				if (this.Nullable_0 != null && !(this.Nullable_0.Value > EFTDateTimeClass.UtcNow))
				{
					this.Nullable_0 = null;
					this.HasInteraction.Value = false;
					return;
				}
			}

			// Token: 0x06012FB9 RID: 77753 RVA: 0x0024642F File Offset: 0x0024462F
			public void method_2()
			{
				this.Nullable_0 = new DateTime?(EFTDateTimeClass.UtcNow);
			}

			// Token: 0x1700306D RID: 12397
			// (get) Token: 0x06012FBA RID: 77754 RVA: 0x00246441 File Offset: 0x00244641
			public TimeSpan TimeToNextStatus
			{
				get
				{
					return this.Class1681_0.TimeSpan_0;
				}
			}

			// Token: 0x06012FBB RID: 77755 RVA: 0x0024644E File Offset: 0x0024464E
			public EVoipControllerStatus ToggleTalk()
			{
				return this.Class1681_0.vmethod_1();
			}

			// Token: 0x06012FBC RID: 77756 RVA: 0x0024645B File Offset: 0x0024465B
			public EVoipControllerStatus StopTalk()
			{
				return this.Class1681_0.vmethod_2();
			}

			// Token: 0x06012FBD RID: 77757 RVA: 0x00246468 File Offset: 0x00244668
			public void ReportAbuse()
			{
				IClientHearingTable instance = ClientHearingTable.Instance;
				if (instance == null)
				{
					return;
				}
				instance.ReportAbuse();
			}

			// Token: 0x06012FBE RID: 77758 RVA: 0x00246479 File Offset: 0x00244679
			public void ForceMuteVoIP(bool enable)
			{
				this.Bool_1 = enable;
				if (this.Bool_1)
				{
					this.Class1681_0.vmethod_4();
					return;
				}
				if (this.Bool_0)
				{
					this.Class1681_0.vmethod_3();
				}
			}

			// Token: 0x06012FBF RID: 77759 RVA: 0x006AC0D0 File Offset: 0x006AA2D0
			public EVoipControllerStatus method_3(ClientPlayer.Class1679.Class1681 state)
			{
				if (this.Class1681_0 == state)
				{
					return state.EVoipControllerStatus_0;
				}
				state.Class1679_0 = this;
				ClientPlayer.Class1679.Class1681 @class = Interlocked.Exchange<ClientPlayer.Class1679.Class1681>(ref this.Class1681_0, state);
				if (@class != null)
				{
					@class.Class1679_0 = null;
				}
				this.method_4(state.EVoipControllerStatus_0);
				this.Status.Value = state.EVoipControllerStatus_0;
				if (this.Class1681_0 != state)
				{
					UnityEngine.Debug.LogError("State changed on Status event!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!");
				}
				if (!state.Boolean_0)
				{
					return this.Class1681_0.EVoipControllerStatus_0;
				}
				return state.vmethod_0();
			}

			// Token: 0x06012FC0 RID: 77760 RVA: 0x006AC158 File Offset: 0x006AA358
			public void method_4(EVoipControllerStatus status)
			{
				Player.EVoipState evoipState = this.ClientPlayer_0.VoipState;
				if (status != EVoipControllerStatus.Off)
				{
					if (status != EVoipControllerStatus.Banned)
					{
						if (status != EVoipControllerStatus.MicrophoneFail)
						{
							if (evoipState == Player.EVoipState.Available)
							{
								return;
							}
							evoipState = Player.EVoipState.Available;
						}
						else
						{
							evoipState = Player.EVoipState.MicrophoneFail;
						}
					}
					else
					{
						evoipState = Player.EVoipState.Banned;
					}
				}
				else
				{
					evoipState = Player.EVoipState.Off;
				}
				this.ClientPlayer_0.VoipState = evoipState;
			}

			// Token: 0x06012FC1 RID: 77761 RVA: 0x002464A9 File Offset: 0x002446A9
			public void method_5(bool enabled)
			{
				this.Bool_0 = enabled;
				if (this.Bool_1)
				{
					return;
				}
				if (enabled)
				{
					this.Class1681_0.vmethod_3();
					return;
				}
				this.Class1681_0.vmethod_4();
			}

			// Token: 0x06012FC2 RID: 77762 RVA: 0x002464D5 File Offset: 0x002446D5
			public void method_6(bool hasChanged)
			{
				if (hasChanged)
				{
					this.method_7(SoundSettingsControllerClass.DefaultMicrophone);
				}
			}

			// Token: 0x06012FC3 RID: 77763 RVA: 0x006AC19C File Offset: 0x006AA39C
			public void method_7(string device)
			{
				if (SoundSettingsControllerClass.IsValidMicrophone(device))
				{
					UnityEngine.Debug.Log("VoipMicrophone set device:" + device);
					this.DissonanceComms_0.MicrophoneName = device;
				}
				else
				{
					GClass722.Instance.LogWarn("Invalid microphone device name:" + device + ".. trying setting as default", Array.Empty<object>());
				}
				this.Class1681_0.vmethod_5();
			}

			// Token: 0x06012FC4 RID: 77764 RVA: 0x006AC1FC File Offset: 0x006AA3FC
			public ClientPlayer.Class1679.Struct557 method_8()
			{
				int num = 0;
				DateTime utcNow = EFTDateTimeClass.UtcNow;
				DateTime dateTime = utcNow;
				DateTime dateTime2 = dateTime;
				TimeSpan timeSpan = TimeSpan.Zero;
				for (;;)
				{
					num++;
					DateTime dateTime3 = dateTime - this.TimeSpan_1;
					TimeSpan t = this.Class1680_0.method_1(dateTime3);
					TimeSpan timeSpan2 = this.TimeSpan_2 - t;
					if (timeSpan2.TotalSeconds < 0.1)
					{
						goto IL_B4;
					}
					timeSpan2 -= timeSpan;
					if (timeSpan2 <= TimeSpan.Zero)
					{
						goto IL_B4;
					}
					dateTime2 += timeSpan2;
					if (dateTime2 - utcNow >= this.TimeSpan_2)
					{
						break;
					}
					timeSpan += timeSpan2;
					dateTime = dateTime2;
					if (num >= 20)
					{
						goto IL_B4;
					}
				}
				dateTime2 = utcNow + this.TimeSpan_2;
				IL_B4:
				ClientPlayer.Class1679.Struct557 result = new ClientPlayer.Class1679.Struct557(ref dateTime2, ref utcNow);
				result.method_0();
				return result;
			}

			// Token: 0x06012FC5 RID: 77765 RVA: 0x006AC2D4 File Offset: 0x006AA4D4
			public ClientPlayer.Class1679.Struct557 method_9()
			{
				TimeSpan timeSpan_ = this.TimeSpan_3;
				ClientPlayer.Class1679.Struct557 result = new ClientPlayer.Class1679.Struct557(ref timeSpan_);
				result.method_0();
				return result;
			}

			// Token: 0x06012FC6 RID: 77766 RVA: 0x006AC2F8 File Offset: 0x006AA4F8
			public ClientPlayer.Class1679.Struct557 method_10()
			{
				VOIPBanDataClass ban = this.ClientPlayer_0.Profile.Info.GetBan(EBanType.Voip);
				if (ban == null)
				{
					return default(ClientPlayer.Class1679.Struct557);
				}
				DateTime banUntil = ban.BanUntil;
				ClientPlayer.Class1679.Struct557 result = new ClientPlayer.Class1679.Struct557(ref banUntil);
				result.method_0();
				return result;
			}

			// Token: 0x06012FC7 RID: 77767 RVA: 0x006AC340 File Offset: 0x006AA540
			public ClientPlayer.Class1679.Struct557 method_11()
			{
				TimeSpan timeSpan_ = this.TimeSpan_0;
				ClientPlayer.Class1679.Struct557 result = new ClientPlayer.Class1679.Struct557(ref timeSpan_);
				result.method_0();
				return result;
			}

			// Token: 0x06012FC8 RID: 77768 RVA: 0x006AC364 File Offset: 0x006AA564
			public void method_12()
			{
				TimeSpan timeSpan = EFTDateTimeClass.UtcNow - this.ClientPlayer_0.HearingDateTime;
				bool flag = timeSpan <= Player.HearingDetectionTime;
				this.TalkDetected.Value = flag;
				if (!flag)
				{
					return;
				}
				TimeSpan t = Player.HearingDetectionTime - timeSpan;
				this.Nullable_0 = new DateTime?(EFTDateTimeClass.UtcNow + t);
				this.HasInteraction.Value = true;
			}

			// Token: 0x06012FC9 RID: 77769 RVA: 0x002464E5 File Offset: 0x002446E5
			[CompilerGenerated]
			public void method_13()
			{
				AudioSettings.OnAudioConfigurationChanged -= this.method_6;
			}

			// Token: 0x0400F8D2 RID: 63698
			[NonSerialized]
			public ClientPlayer ClientPlayer_0;

			// Token: 0x0400F8D3 RID: 63699
			[NonSerialized]
			public CompositeDisposableClass CompositeDisposableClass = new CompositeDisposableClass(2);

			// Token: 0x0400F8D4 RID: 63700
			[NonSerialized]
			public ClientPlayer.Class1679.Class1680 Class1680_0;

			// Token: 0x0400F8D5 RID: 63701
			[NonSerialized]
			public ClientPlayer.Class1679.Class1683 Class1683_0;

			// Token: 0x0400F8D6 RID: 63702
			[NonSerialized]
			public ClientPlayer.Class1679.Class1690 Class1690_0;

			// Token: 0x0400F8D7 RID: 63703
			[NonSerialized]
			public ClientPlayer.Class1679.Class1686 Class1686_0;

			// Token: 0x0400F8D8 RID: 63704
			[NonSerialized]
			public ClientPlayer.Class1679.Class1687 Class1687_0;

			// Token: 0x0400F8D9 RID: 63705
			[NonSerialized]
			public ClientPlayer.Class1679.Class1688 Class1688_0;

			// Token: 0x0400F8DA RID: 63706
			[NonSerialized]
			public ClientPlayer.Class1679.Class1685 Class1685_0;

			// Token: 0x0400F8DB RID: 63707
			[NonSerialized]
			public ClientPlayer.Class1679.Class1689 Class1689_0;

			// Token: 0x0400F8DC RID: 63708
			[NonSerialized]
			public ClientPlayer.Class1679.Class1681 Class1681_0;

			// Token: 0x0400F8DD RID: 63709
			[CompilerGenerated]
			[NonSerialized]
			public TimeSpan TimeSpan_0_1;

			// Token: 0x0400F8DE RID: 63710
			[CompilerGenerated]
			[NonSerialized]
			public TimeSpan TimeSpan_1_1;

			// Token: 0x0400F8DF RID: 63711
			[CompilerGenerated]
			[NonSerialized]
			public TimeSpan TimeSpan_2_1;

			// Token: 0x0400F8E0 RID: 63712
			[CompilerGenerated]
			[NonSerialized]
			public TimeSpan TimeSpan_3_1;

			// Token: 0x0400F8E1 RID: 63713
			[NonSerialized]
			public DateTime? Nullable_0;

			// Token: 0x0400F8E2 RID: 63714
			[NonSerialized]
			public bool Bool_0 = true;

			// Token: 0x0400F8E3 RID: 63715
			[NonSerialized]
			public bool Bool_1;

			// Token: 0x0400F8E4 RID: 63716
			[CompilerGenerated]
			[NonSerialized]
			public BindableStateClass<EVoipControllerStatus> Gclass1643_0;

			// Token: 0x0400F8E5 RID: 63717
			[CompilerGenerated]
			[NonSerialized]
			public BindableStateClass<bool> Gclass1643_1;

			// Token: 0x0400F8E6 RID: 63718
			[CompilerGenerated]
			[NonSerialized]
			public BindableStateClass<bool> Gclass1643_2;

			// Token: 0x0400F8E7 RID: 63719
			[CompilerGenerated]
			private Action<string> action_0;

			// Token: 0x02003A6A RID: 14954
			public readonly struct Struct557
			{
				// Token: 0x06016081 RID: 90241 RVA: 0x00268D26 File Offset: 0x00266F26
				public Struct557(in DateTime dateTime, in DateTime created)
				{
					this.DateTime_1 = created;
					this.DateTime_0 = dateTime;
				}

				// Token: 0x06016082 RID: 90242 RVA: 0x00268D40 File Offset: 0x00266F40
				public Struct557(in DateTime dateTime)
				{
					this.DateTime_1 = EFTDateTimeClass.UtcNow;
					this.DateTime_0 = dateTime;
				}

				// Token: 0x06016083 RID: 90243 RVA: 0x00268D59 File Offset: 0x00266F59
				public Struct557(in TimeSpan timeSpan)
				{
					this.DateTime_1 = EFTDateTimeClass.UtcNow;
					this.DateTime_0 = this.DateTime_1 + timeSpan;
				}

				// Token: 0x1700355C RID: 13660
				// (get) Token: 0x06016084 RID: 90244 RVA: 0x00268D7D File Offset: 0x00266F7D
				public DateTime DateTime_0 { get; }

				// Token: 0x1700355D RID: 13661
				// (get) Token: 0x06016085 RID: 90245 RVA: 0x00268D85 File Offset: 0x00266F85
				public DateTime DateTime_1 { get; }

				// Token: 0x1700355E RID: 13662
				// (get) Token: 0x06016086 RID: 90246 RVA: 0x00268D8D File Offset: 0x00266F8D
				public bool Boolean_0
				{
					get
					{
						return this.TimeSpan_0 <= TimeSpan.Zero;
					}
				}

				// Token: 0x1700355F RID: 13663
				// (get) Token: 0x06016087 RID: 90247 RVA: 0x00736EBC File Offset: 0x007350BC
				public TimeSpan TimeSpan_0
				{
					get
					{
						TimeSpan timeSpan = this.DateTime_0 - EFTDateTimeClass.UtcNow;
						if (!(timeSpan > TimeSpan.Zero))
						{
							return TimeSpan.Zero;
						}
						return timeSpan;
					}
				}

				// Token: 0x06016088 RID: 90248 RVA: 0x00268D9F File Offset: 0x00266F9F
				public void method_0()
				{
				}

				// Token: 0x04012B1F RID: 76575
				[CompilerGenerated]
				[NonSerialized]
				public DateTime DateTime_0_1;

				// Token: 0x04012B20 RID: 76576
				[CompilerGenerated]
				[NonSerialized]
				public DateTime DateTime_1_1;
			}

			// Token: 0x02003A6B RID: 14955
			public class Class1680
			{
				// Token: 0x06016089 RID: 90249 RVA: 0x00736EF0 File Offset: 0x007350F0
				public static ClientPlayer.Class1679.Class1680 smethod_0(byte activationsLimit, float activationsInterval, float speakingInterval)
				{
					int capacity = Math.Max(10, (int)activationsLimit);
					return new ClientPlayer.Class1679.Class1680
					{
						TimeSpan_0 = TimeSpan.FromSeconds((double)activationsInterval),
						List_0 = ((activationsLimit > 0) ? new List<ClientPlayer.Class1679.Class1680.Struct558>(capacity) : null),
						Byte_0 = activationsLimit,
						TimeSpan_1 = TimeSpan.FromSeconds((double)Math.Max(activationsInterval, speakingInterval))
					};
				}

				// Token: 0x0601608A RID: 90250 RVA: 0x00736F48 File Offset: 0x00735148
				public void method_0(DateTime from, DateTime to)
				{
					if (this.List_0 == null)
					{
						return;
					}
					DateTime t = EFTDateTimeClass.UtcNow - this.TimeSpan_1;
					int num = this.List_0.Count - 1;
					while (num >= 0 && !(this.List_0[num].To >= t))
					{
						this.List_0.RemoveAt(num);
						num--;
					}
					this.List_0.Insert(0, new ClientPlayer.Class1679.Class1680.Struct558
					{
						From = from,
						To = to
					});
				}

				// Token: 0x0601608B RID: 90251 RVA: 0x00736FD4 File Offset: 0x007351D4
				public TimeSpan method_1(DateTime dateTime)
				{
					if (this.List_0 == null)
					{
						return TimeSpan.Zero;
					}
					TimeSpan timeSpan = TimeSpan.Zero;
					int i = 0;
					while (i < this.List_0.Count)
					{
						ClientPlayer.Class1679.Class1680.Struct558 @struct = this.List_0[i];
						if (!(@struct.To <= dateTime))
						{
							if (!(@struct.From <= dateTime))
							{
								timeSpan += @struct.Duration;
								i++;
								continue;
							}
							timeSpan += @struct.To - dateTime;
						}
						return timeSpan;
					}
					return timeSpan;
				}

				// Token: 0x0601608C RID: 90252 RVA: 0x00737058 File Offset: 0x00735258
				public bool method_2()
				{
					if (this.List_0 == null)
					{
						return true;
					}
					if (this.List_0.Count < (int)this.Byte_0)
					{
						return true;
					}
					DateTime t = EFTDateTimeClass.UtcNow - this.TimeSpan_0;
					DateTime from = this.List_0[(int)(this.Byte_0 - 1)].From;
					return t >= from;
				}

				// Token: 0x04012B21 RID: 76577
				[NonSerialized]
				public TimeSpan TimeSpan_0;

				// Token: 0x04012B22 RID: 76578
				[NonSerialized]
				public List<ClientPlayer.Class1679.Class1680.Struct558> List_0;

				// Token: 0x04012B23 RID: 76579
				[NonSerialized]
				public byte Byte_0;

				// Token: 0x04012B24 RID: 76580
				[NonSerialized]
				public TimeSpan TimeSpan_1;

				// Token: 0x02003B1D RID: 15133
				public struct Struct558
				{
					// Token: 0x17003595 RID: 13717
					// (get) Token: 0x06016281 RID: 90753 RVA: 0x0026A399 File Offset: 0x00268599
					public TimeSpan Duration
					{
						get
						{
							return this.To - this.From;
						}
					}

					// Token: 0x04012DDC RID: 77276
					public DateTime From;

					// Token: 0x04012DDD RID: 77277
					public DateTime To;
				}
			}

			// Token: 0x02003A6C RID: 14956
			public abstract class Class1681
			{
				// Token: 0x17003560 RID: 13664
				// (get) Token: 0x0601608E RID: 90254
				public abstract EVoipControllerStatus EVoipControllerStatus_0 { get; }

				// Token: 0x17003561 RID: 13665
				// (get) Token: 0x0601608F RID: 90255 RVA: 0x00268DA9 File Offset: 0x00266FA9
				// (set) Token: 0x06016090 RID: 90256 RVA: 0x00268DB1 File Offset: 0x00266FB1
				public ClientPlayer.Class1679 Class1679_0 { get; set; }

				// Token: 0x17003562 RID: 13666
				// (get) Token: 0x06016091 RID: 90257 RVA: 0x00268DBA File Offset: 0x00266FBA
				public ClientPlayer.Class1679.Class1680 Class1680_0
				{
					get
					{
						return this.Class1679_0.Class1680_0;
					}
				}

				// Token: 0x17003563 RID: 13667
				// (get) Token: 0x06016092 RID: 90258 RVA: 0x00268DC7 File Offset: 0x00266FC7
				public bool Boolean_0
				{
					get
					{
						ClientPlayer.Class1679 class1679_ = this.Class1679_0;
						return this == ((class1679_ != null) ? class1679_.Class1681_0 : null);
					}
				}

				// Token: 0x17003564 RID: 13668
				// (get) Token: 0x06016093 RID: 90259 RVA: 0x00268DDE File Offset: 0x00266FDE
				public DissonanceComms DissonanceComms_0
				{
					get
					{
						return this.Class1679_0.DissonanceComms_0;
					}
				}

				// Token: 0x17003565 RID: 13669
				// (get) Token: 0x06016094 RID: 90260
				public abstract TimeSpan TimeSpan_0 { get; }

				// Token: 0x06016095 RID: 90261 RVA: 0x00268DEB File Offset: 0x00266FEB
				public virtual EVoipControllerStatus vmethod_0()
				{
					return this.EVoipControllerStatus_0;
				}

				// Token: 0x06016096 RID: 90262 RVA: 0x00268DF3 File Offset: 0x00266FF3
				public virtual EVoipControllerStatus vmethod_1()
				{
					return this.EVoipControllerStatus_0;
				}

				// Token: 0x06016097 RID: 90263 RVA: 0x00268DFB File Offset: 0x00266FFB
				public virtual EVoipControllerStatus vmethod_2()
				{
					return this.EVoipControllerStatus_0;
				}

				// Token: 0x06016098 RID: 90264 RVA: 0x00268E03 File Offset: 0x00267003
				public virtual void vmethod_3()
				{
					if (this.DissonanceComms_0 != null)
					{
						this.DissonanceComms_0.IsDeafened = false;
					}
				}

				// Token: 0x06016099 RID: 90265 RVA: 0x00268E1F File Offset: 0x0026701F
				public virtual void vmethod_4()
				{
					if (this.DissonanceComms_0 != null)
					{
						this.DissonanceComms_0.IsMuted = true;
						this.DissonanceComms_0.IsDeafened = true;
					}
					this.Class1679_0.method_3(this.Class1679_0.Class1685_0);
				}

				// Token: 0x0601609A RID: 90266 RVA: 0x00268E5E File Offset: 0x0026705E
				public virtual void Update()
				{
				}

				// Token: 0x0601609B RID: 90267 RVA: 0x007370B4 File Offset: 0x007352B4
				public virtual void vmethod_5()
				{
					this.Class1679_0.TalkDetected.Value = false;
					if (!this.Class1679_0.Bool_0)
					{
						this.Class1679_0.method_3(this.Class1679_0.Class1685_0);
						return;
					}
					if (this.Class1679_0.DissonanceComms_0 == null || !SoundSettingsControllerClass.IsCurrentMicrophoneValid())
					{
						this.Class1679_0.method_3(this.Class1679_0.Class1689_0);
						return;
					}
					if (this.Class1679_0.Class1688_0.Boolean_1)
					{
						this.Class1679_0.method_3(this.Class1679_0.Class1683_0);
						return;
					}
					this.Class1679_0.method_3(this.Class1679_0.Class1688_0);
				}

				// Token: 0x0601609C RID: 90268 RVA: 0x00268E60 File Offset: 0x00267060
				public Class1681()
				{
				}

				// Token: 0x04012B25 RID: 76581
				[CompilerGenerated]
				[NonSerialized]
				public ClientPlayer.Class1679 Class1679_0_1;
			}

			// Token: 0x02003A6D RID: 14957
			public abstract class Class1682 : ClientPlayer.Class1679.Class1681
			{
				// Token: 0x0601609D RID: 90269 RVA: 0x00268E68 File Offset: 0x00267068
				public override EVoipControllerStatus vmethod_0()
				{
					base.DissonanceComms_0.IsMuted = true;
					return base.vmethod_0();
				}

				// Token: 0x0601609E RID: 90270 RVA: 0x0073716C File Offset: 0x0073536C
				public override void vmethod_3()
				{
					base.vmethod_3();
					base.Class1679_0.TalkDetected.Value = false;
					if (base.Class1679_0.DissonanceComms_0 == null || !SoundSettingsControllerClass.IsCurrentMicrophoneValid())
					{
						base.Class1679_0.method_3(base.Class1679_0.Class1689_0);
						return;
					}
					if (base.Class1679_0.Class1688_0.Boolean_1)
					{
						base.Class1679_0.method_3(base.Class1679_0.Class1683_0);
						return;
					}
					base.Class1679_0.method_3(base.Class1679_0.Class1688_0);
				}

				// Token: 0x0601609F RID: 90271 RVA: 0x00268E7C File Offset: 0x0026707C
				public override void Update()
				{
					base.Class1679_0.method_12();
				}

				// Token: 0x060160A0 RID: 90272 RVA: 0x00268E89 File Offset: 0x00267089
				public Class1682()
				{
				}
			}

			// Token: 0x02003A6E RID: 14958
			public class Class1685 : ClientPlayer.Class1679.Class1684
			{
				// Token: 0x17003566 RID: 13670
				// (get) Token: 0x060160A1 RID: 90273 RVA: 0x00268E91 File Offset: 0x00267091
				public override EVoipControllerStatus EVoipControllerStatus_0
				{
					get
					{
						return EVoipControllerStatus.Off;
					}
				}

				// Token: 0x060160A2 RID: 90274 RVA: 0x00268E94 File Offset: 0x00267094
				public override EVoipControllerStatus vmethod_0()
				{
					return base.vmethod_0();
				}

				// Token: 0x060160A3 RID: 90275 RVA: 0x00268E9C File Offset: 0x0026709C
				public override void Update()
				{
				}

				// Token: 0x17003567 RID: 13671
				// (get) Token: 0x060160A4 RID: 90276 RVA: 0x00268E9E File Offset: 0x0026709E
				public override TimeSpan TimeSpan_0
				{
					get
					{
						return this.Struct557_0.TimeSpan_0;
					}
				}
			}

			// Token: 0x02003A6F RID: 14959
			public class Class1683 : ClientPlayer.Class1679.Class1682
			{
				// Token: 0x17003568 RID: 13672
				// (get) Token: 0x060160A6 RID: 90278 RVA: 0x00268EB3 File Offset: 0x002670B3
				public override EVoipControllerStatus EVoipControllerStatus_0
				{
					get
					{
						return EVoipControllerStatus.Ready;
					}
				}

				// Token: 0x17003569 RID: 13673
				// (get) Token: 0x060160A7 RID: 90279 RVA: 0x00268EB6 File Offset: 0x002670B6
				public override TimeSpan TimeSpan_0
				{
					get
					{
						return TimeSpan.Zero;
					}
				}

				// Token: 0x060160A8 RID: 90280 RVA: 0x00268EBD File Offset: 0x002670BD
				public override EVoipControllerStatus vmethod_0()
				{
					base.Class1679_0.TalkDetected.Value = false;
					if (base.Class1679_0.HasInteraction)
					{
						base.Class1679_0.method_2();
					}
					return base.vmethod_0();
				}

				// Token: 0x060160A9 RID: 90281 RVA: 0x00268EF3 File Offset: 0x002670F3
				public override EVoipControllerStatus vmethod_1()
				{
					if (!base.Class1680_0.method_2())
					{
						return this.method_0();
					}
					return base.Class1679_0.method_3(base.Class1679_0.Class1690_0);
				}

				// Token: 0x060160AA RID: 90282 RVA: 0x00268F1F File Offset: 0x0026711F
				public EVoipControllerStatus method_0()
				{
					return base.Class1679_0.method_3(base.Class1679_0.Class1687_0);
				}
			}

			// Token: 0x02003A70 RID: 14960
			public class Class1690 : ClientPlayer.Class1679.Class1681
			{
				// Token: 0x1700356A RID: 13674
				// (get) Token: 0x060160AC RID: 90284 RVA: 0x00268F3F File Offset: 0x0026713F
				public override EVoipControllerStatus EVoipControllerStatus_0
				{
					get
					{
						return EVoipControllerStatus.Talking;
					}
				}

				// Token: 0x1700356B RID: 13675
				// (get) Token: 0x060160AD RID: 90285 RVA: 0x00268F42 File Offset: 0x00267142
				public override TimeSpan TimeSpan_0
				{
					get
					{
						return this.Struct557_0.TimeSpan_0;
					}
				}

				// Token: 0x060160AE RID: 90286 RVA: 0x00737204 File Offset: 0x00735404
				public override EVoipControllerStatus vmethod_0()
				{
					this.Struct557_0 = base.Class1679_0.method_8();
					if (this.Struct557_0.Boolean_0)
					{
						UnityEngine.Debug.LogError(string.Format("_restriction.Completed {0} DateTime:{1} Created:{2}", EFTDateTimeClass.UtcNow.TimeOfDay, this.Struct557_0.DateTime_0.TimeOfDay, this.Struct557_0.DateTime_1.TimeOfDay));
					}
					if (this.Struct557_0.Boolean_0)
					{
						return base.Class1679_0.method_3(base.Class1679_0.Class1686_0);
					}
					base.DissonanceComms_0.IsMuted = false;
					base.Class1679_0.Nullable_0 = null;
					base.Class1679_0.HasInteraction.Value = true;
					return base.vmethod_0();
				}

				// Token: 0x060160AF RID: 90287 RVA: 0x00268F4F File Offset: 0x0026714F
				public override EVoipControllerStatus vmethod_1()
				{
					return this.vmethod_2();
				}

				// Token: 0x060160B0 RID: 90288 RVA: 0x00268F57 File Offset: 0x00267157
				public override EVoipControllerStatus vmethod_2()
				{
					base.Class1680_0.method_0(this.Struct557_0.DateTime_1, EFTDateTimeClass.UtcNow);
					return base.Class1679_0.method_3(base.Class1679_0.Class1683_0);
				}

				// Token: 0x060160B1 RID: 90289 RVA: 0x00268F8A File Offset: 0x0026718A
				public override void Update()
				{
					if (this.Struct557_0.Boolean_0)
					{
						this.method_0();
					}
				}

				// Token: 0x060160B2 RID: 90290 RVA: 0x007372D8 File Offset: 0x007354D8
				public void method_0()
				{
					DateTime utcNow = EFTDateTimeClass.UtcNow;
					base.Class1680_0.method_0(this.Struct557_0.DateTime_1, utcNow);
					base.Class1679_0.method_3(base.Class1679_0.Class1686_0);
				}

				// Token: 0x04012B26 RID: 76582
				[NonSerialized]
				public ClientPlayer.Class1679.Struct557 Struct557_0;
			}

			// Token: 0x02003A71 RID: 14961
			public abstract class Class1684 : ClientPlayer.Class1679.Class1682
			{
				// Token: 0x1700356C RID: 13676
				// (get) Token: 0x060160B4 RID: 90292 RVA: 0x00268FA7 File Offset: 0x002671A7
				public override TimeSpan TimeSpan_0
				{
					get
					{
						return this.Struct557_0.TimeSpan_0;
					}
				}

				// Token: 0x060160B5 RID: 90293 RVA: 0x00268FB4 File Offset: 0x002671B4
				public override void Update()
				{
					if (this.Struct557_0.Boolean_0)
					{
						base.Class1679_0.method_3(base.Class1679_0.Class1683_0);
					}
				}

				// Token: 0x060160B6 RID: 90294 RVA: 0x00268FDA File Offset: 0x002671DA
				public Class1684()
				{
				}

				// Token: 0x04012B27 RID: 76583
				[NonSerialized]
				public ClientPlayer.Class1679.Struct557 Struct557_0;
			}

			// Token: 0x02003A72 RID: 14962
			public class Class1686 : ClientPlayer.Class1679.Class1684
			{
				// Token: 0x1700356D RID: 13677
				// (get) Token: 0x060160B7 RID: 90295 RVA: 0x00268FE2 File Offset: 0x002671E2
				public override EVoipControllerStatus EVoipControllerStatus_0
				{
					get
					{
						return EVoipControllerStatus.Limited;
					}
				}

				// Token: 0x060160B8 RID: 90296 RVA: 0x00268FE5 File Offset: 0x002671E5
				public override EVoipControllerStatus vmethod_0()
				{
					this.Struct557_0 = base.Class1679_0.method_9();
					return base.vmethod_0();
				}
			}

			// Token: 0x02003A73 RID: 14963
			public class Class1687 : ClientPlayer.Class1679.Class1684
			{
				// Token: 0x1700356E RID: 13678
				// (get) Token: 0x060160BA RID: 90298 RVA: 0x00269006 File Offset: 0x00267206
				public override EVoipControllerStatus EVoipControllerStatus_0
				{
					get
					{
						return EVoipControllerStatus.Blocked;
					}
				}

				// Token: 0x060160BB RID: 90299 RVA: 0x0073731C File Offset: 0x0073551C
				public override EVoipControllerStatus vmethod_0()
				{
					this.Struct557_0 = base.Class1679_0.method_11();
					base.Class1679_0.Nullable_0 = new DateTime?(this.Struct557_0.DateTime_0);
					base.Class1679_0.HasInteraction.Value = true;
					return base.vmethod_0();
				}
			}

			// Token: 0x02003A74 RID: 14964
			public class Class1688 : ClientPlayer.Class1679.Class1684
			{
				// Token: 0x060160BD RID: 90301 RVA: 0x00269011 File Offset: 0x00267211
				public static ClientPlayer.Class1679.Class1688 smethod_0(ClientPlayer.Class1679 controller)
				{
					return new ClientPlayer.Class1679.Class1688
					{
						Struct557_0 = controller.method_10()
					};
				}

				// Token: 0x1700356F RID: 13679
				// (get) Token: 0x060160BE RID: 90302 RVA: 0x00269024 File Offset: 0x00267224
				public override EVoipControllerStatus EVoipControllerStatus_0
				{
					get
					{
						return EVoipControllerStatus.Banned;
					}
				}

				// Token: 0x060160BF RID: 90303 RVA: 0x00269027 File Offset: 0x00267227
				public override EVoipControllerStatus vmethod_0()
				{
					this.Struct557_0 = base.Class1679_0.method_10();
					base.Class1679_0.method_2();
					base.Class1679_0.HasInteraction.Value = true;
					return base.vmethod_0();
				}

				// Token: 0x17003570 RID: 13680
				// (get) Token: 0x060160C0 RID: 90304 RVA: 0x0026905C File Offset: 0x0026725C
				public bool Boolean_1
				{
					get
					{
						return this.Struct557_0.Boolean_0;
					}
				}

				// Token: 0x17003571 RID: 13681
				// (get) Token: 0x060160C1 RID: 90305 RVA: 0x00269069 File Offset: 0x00267269
				public override TimeSpan TimeSpan_0
				{
					get
					{
						return this.Struct557_0.TimeSpan_0;
					}
				}
			}

			// Token: 0x02003A75 RID: 14965
			public class Class1689 : ClientPlayer.Class1679.Class1684
			{
				// Token: 0x17003572 RID: 13682
				// (get) Token: 0x060160C3 RID: 90307 RVA: 0x0026907E File Offset: 0x0026727E
				public override EVoipControllerStatus EVoipControllerStatus_0
				{
					get
					{
						return EVoipControllerStatus.MicrophoneFail;
					}
				}

				// Token: 0x060160C4 RID: 90308 RVA: 0x00269081 File Offset: 0x00267281
				public override EVoipControllerStatus vmethod_0()
				{
					base.Class1679_0.TalkDetected.Value = false;
					base.Class1679_0.HasInteraction.Value = false;
					return base.vmethod_0();
				}

				// Token: 0x060160C5 RID: 90309 RVA: 0x002690AB File Offset: 0x002672AB
				public override void Update()
				{
					base.Class1679_0.method_12();
				}
			}
		}

		// Token: 0x02002C26 RID: 11302
		[CompilerGenerated]
		[Serializable]
		public class Class1691
		{
			// Token: 0x06012FCC RID: 77772 RVA: 0x0024650C File Offset: 0x0024470C
			public FirearmLightStateStruct method_0(TacticalComboVisualController x)
			{
				return x.LightMod.GetLightState(false, false);
			}

			// Token: 0x06012FCD RID: 77773 RVA: 0x0024651B File Offset: 0x0024471B
			public Item method_1(Slot x)
			{
				return x.ContainedItem;
			}

			// Token: 0x06012FCE RID: 77774 RVA: 0x006AC3D4 File Offset: 0x006AA5D4
			public FirearmLightStateStruct method_2(LightComponent x)
			{
				return new FirearmLightStateStruct
				{
					Id = x.Item.Id,
					IsActive = x.IsActive,
					LightMode = x.SelectedMode
				};
			}

			// Token: 0x0400F8E8 RID: 63720
			public static readonly ClientPlayer.Class1691 class1691_0 = new ClientPlayer.Class1691();

			// Token: 0x0400F8E9 RID: 63721
			public static Func<TacticalComboVisualController, FirearmLightStateStruct> func_0;

			// Token: 0x0400F8EA RID: 63722
			public static Func<Slot, Item> func_1;

			// Token: 0x0400F8EB RID: 63723
			public static Func<LightComponent, FirearmLightStateStruct> func_2;
		}

		// Token: 0x02002C27 RID: 11303
		[CompilerGenerated]
		[Serializable]
		public class Class1692<TClientPlayer> where TClientPlayer : ClientPlayer
		{
			// Token: 0x06012FD1 RID: 77777 RVA: 0x00246537 File Offset: 0x00244737
			public float method_0()
			{
				return Singleton<SharedGameSettingsClass>.Instance.Control.Settings.MouseSensitivity;
			}

			// Token: 0x06012FD2 RID: 77778 RVA: 0x00246552 File Offset: 0x00244752
			public float method_1()
			{
				return Singleton<SharedGameSettingsClass>.Instance.Control.Settings.MouseAimingSensitivity;
			}

			// Token: 0x0400F8EC RID: 63724
			public static readonly ClientPlayer.Class1692<TClientPlayer> class1692_0 = new ClientPlayer.Class1692<TClientPlayer>();

			// Token: 0x0400F8ED RID: 63725
			public static Func<float> func_0;

			// Token: 0x0400F8EE RID: 63726
			public static Func<float> func_1;
		}

		// Token: 0x02002C28 RID: 11304
		[CompilerGenerated]
		public class Class1693
		{
			// Token: 0x06012FD4 RID: 77780 RVA: 0x006AC418 File Offset: 0x006AA618
			public void method_0()
			{
				this.profileZip = SimpleZlib.DecompressToBytes(this.profileZip);
				CompleteProfileDescriptorClass descriptor = new EFTReaderClass(this.profileZip).ReadEFTProfileDescriptor();
				this.profile = new Profile(descriptor);
			}

			// Token: 0x0400F8EF RID: 63727
			public byte[] profileZip;

			// Token: 0x0400F8F0 RID: 63728
			public Profile profile;
		}

		// Token: 0x02002C29 RID: 11305
		[CompilerGenerated]
		public class Class1694
		{
			// Token: 0x06012FD6 RID: 77782 RVA: 0x0024657D File Offset: 0x0024477D
			public bool method_0(SecretExfiltrationPoint x)
			{
				return x.Settings.Name.Equals(this.pointName);
			}

			// Token: 0x0400F8F1 RID: 63729
			public string pointName;
		}

		// Token: 0x02002C2A RID: 11306
		[CompilerGenerated]
		public class Class1695
		{
			// Token: 0x06012FD8 RID: 77784 RVA: 0x006AC458 File Offset: 0x006AA658
			public void method_0()
			{
				this.clientPlayer_0.gstruct215_0.Id = this.container.Id;
				this.clientPlayer_0.gstruct215_0.EInteractionType = EInteractionType.Close;
				this.clientPlayer_0.gstruct215_0.Execute = EInteractionStage.Execute;
				this.clientPlayer_0.gstruct215_0.HasInteraction = true;
				this.container.Interact(new InteractionResult(EInteractionType.Close));
				if (this.clientPlayer_0.MovementContext.LevelOnApproachStart > 0f)
				{
					this.clientPlayer_0.MovementContext.SetPoseLevel(this.clientPlayer_0.MovementContext.LevelOnApproachStart, false);
					this.clientPlayer_0.MovementContext.LevelOnApproachStart = -1f;
				}
			}

			// Token: 0x0400F8F2 RID: 63730
			public ClientPlayer clientPlayer_0;

			// Token: 0x0400F8F3 RID: 63731
			public LootableContainer container;
		}

		// Token: 0x02002C2B RID: 11307
		[CompilerGenerated]
		public class Class1696
		{
			// Token: 0x06012FDA RID: 77786 RVA: 0x002465A5 File Offset: 0x002447A5
			public void method_0(bool succeed)
			{
				if (succeed)
				{
					this.callback.Succeed();
					return;
				}
				this.callback.Fail("failed");
			}

			// Token: 0x0400F8F4 RID: 63732
			public Callback callback;
		}

		// Token: 0x02002C2C RID: 11308
		[CompilerGenerated]
		public class Class1697
		{
			// Token: 0x06012FDC RID: 77788 RVA: 0x002465CE File Offset: 0x002447CE
			public Player.EmptyHandsController method_0()
			{
				return ClientEmptyHandsController.smethod_9(this.clientPlayer_0);
			}

			// Token: 0x06012FDD RID: 77789 RVA: 0x006AC514 File Offset: 0x006AA714
			public void method_1()
			{
				if (this.withNetwork)
				{
					uint callbackId = this.clientPlayer_0.method_203(new Action<bool>(this.process.method_1));
					this.clientPlayer_0._handsChangePacket.OperationType = GStruct234.EOperationType.CreateEmptyHands;
					this.clientPlayer_0._handsChangePacket.CallbackId = callbackId;
				}
			}

			// Token: 0x06012FDE RID: 77790 RVA: 0x002465DB File Offset: 0x002447DB
			public void method_2(IResult result)
			{
				ClientPlayer.smethod_4(result, this.confirmCallback);
			}

			// Token: 0x0400F8F5 RID: 63733
			public ClientPlayer clientPlayer_0;

			// Token: 0x0400F8F6 RID: 63734
			public bool withNetwork;

			// Token: 0x0400F8F7 RID: 63735
			public Player.Process<Player.EmptyHandsController, GInterface198> process;

			// Token: 0x0400F8F8 RID: 63736
			public Action confirmCallback;
		}

		// Token: 0x02002C2D RID: 11309
		[CompilerGenerated]
		public class Class1698
		{
			// Token: 0x06012FE0 RID: 77792 RVA: 0x002465F1 File Offset: 0x002447F1
			public Player.FirearmController method_0()
			{
				return ClientFirearmController.smethod_9(this.clientPlayer_0, this.weapon);
			}

			// Token: 0x06012FE1 RID: 77793 RVA: 0x006AC568 File Offset: 0x006AA768
			public void method_1()
			{
				uint callbackId = this.clientPlayer_0.method_203(new Action<bool>(this.process.method_1));
				this.clientPlayer_0._handsChangePacket.OperationType = GStruct234.EOperationType.CreateFirearm;
				this.clientPlayer_0._handsChangePacket.CallbackId = callbackId;
				this.clientPlayer_0._handsChangePacket.ItemId = this.weapon.Id;
			}

			// Token: 0x06012FE2 RID: 77794 RVA: 0x00246604 File Offset: 0x00244804
			public void method_2(IResult result)
			{
				ClientPlayer.smethod_4(result, this.confirmCallback);
			}

			// Token: 0x0400F8F9 RID: 63737
			public ClientPlayer clientPlayer_0;

			// Token: 0x0400F8FA RID: 63738
			public Weapon weapon;

			// Token: 0x0400F8FB RID: 63739
			public Player.Process<Player.FirearmController, IFirearmHandsController> process;

			// Token: 0x0400F8FC RID: 63740
			public Action confirmCallback;
		}

		// Token: 0x02002C2E RID: 11310
		[CompilerGenerated]
		public class Class1699
		{
			// Token: 0x06012FE4 RID: 77796 RVA: 0x0024661A File Offset: 0x0024481A
			public Player.GrenadeHandsController method_0()
			{
				return ClientGrenadeHandsController.smethod_11(this.clientPlayer_0, this.throwWeap);
			}

			// Token: 0x06012FE5 RID: 77797 RVA: 0x006AC5D0 File Offset: 0x006AA7D0
			public void method_1()
			{
				uint callbackId = this.clientPlayer_0.method_203(new Action<bool>(this.process.method_1));
				this.clientPlayer_0._handsChangePacket.OperationType = GStruct234.EOperationType.CreateGrenade;
				this.clientPlayer_0._handsChangePacket.CallbackId = callbackId;
				this.clientPlayer_0._handsChangePacket.ItemId = this.throwWeap.Id;
			}

			// Token: 0x06012FE6 RID: 77798 RVA: 0x0024662D File Offset: 0x0024482D
			public void method_2(IResult result)
			{
				ClientPlayer.smethod_4(result, this.confirmCallback);
			}

			// Token: 0x0400F8FD RID: 63741
			public ClientPlayer clientPlayer_0;

			// Token: 0x0400F8FE RID: 63742
			public ThrowWeapItemClass throwWeap;

			// Token: 0x0400F8FF RID: 63743
			public Player.Process<Player.GrenadeHandsController, IHandsThrowController> process;

			// Token: 0x0400F900 RID: 63744
			public Action confirmCallback;
		}

		// Token: 0x02002C2F RID: 11311
		[CompilerGenerated]
		public class Class1700
		{
			// Token: 0x06012FE8 RID: 77800 RVA: 0x00246643 File Offset: 0x00244843
			public Player.MedsController method_0()
			{
				return ClientMedsController.smethod_11(this.clientPlayer_0, this.meds, this.bodyParts, 1f, this.animationVariant);
			}

			// Token: 0x06012FE9 RID: 77801 RVA: 0x006AC638 File Offset: 0x006AA838
			public void method_1()
			{
				uint callbackId = this.clientPlayer_0.method_203(new Action<bool>(this.process.method_1));
				this.clientPlayer_0._handsChangePacket.OperationType = GStruct234.EOperationType.CreateMeds;
				this.clientPlayer_0._handsChangePacket.CallbackId = callbackId;
				this.clientPlayer_0._handsChangePacket.ItemId = this.meds.Id;
				this.clientPlayer_0._handsChangePacket.MedsBodyParts = this.bodyParts;
				this.clientPlayer_0._handsChangePacket.MedsAmount = 1f;
				this.clientPlayer_0._handsChangePacket.AnimationVariant = this.animationVariant;
			}

			// Token: 0x06012FEA RID: 77802 RVA: 0x00246667 File Offset: 0x00244867
			public void method_2(IResult result)
			{
				ClientPlayer.smethod_4(result, this.confirmCallback);
			}

			// Token: 0x0400F901 RID: 63745
			public ClientPlayer clientPlayer_0;

			// Token: 0x0400F902 RID: 63746
			public MedsItemClass meds;

			// Token: 0x0400F903 RID: 63747
			public GStruct382<EBodyPart> bodyParts;

			// Token: 0x0400F904 RID: 63748
			public int animationVariant;

			// Token: 0x0400F905 RID: 63749
			public Player.Process<Player.MedsController, GInterface203> process;

			// Token: 0x0400F906 RID: 63750
			public Action confirmCallback;
		}

		// Token: 0x02002C30 RID: 11312
		[CompilerGenerated]
		public class Class1701
		{
			// Token: 0x06012FEC RID: 77804 RVA: 0x0024667D File Offset: 0x0024487D
			public Player.MedsController method_0()
			{
				return ClientMedsController.smethod_11(this.clientPlayer_0, this.foodDrink, this.bodyParts, this.amount, this.animationVariant);
			}

			// Token: 0x06012FED RID: 77805 RVA: 0x006AC6E0 File Offset: 0x006AA8E0
			public void method_1()
			{
				uint callbackId = this.clientPlayer_0.method_203(new Action<bool>(this.process.method_1));
				this.clientPlayer_0._handsChangePacket.OperationType = GStruct234.EOperationType.CreateMeds;
				this.clientPlayer_0._handsChangePacket.CallbackId = callbackId;
				this.clientPlayer_0._handsChangePacket.ItemId = this.foodDrink.Id;
				this.clientPlayer_0._handsChangePacket.MedsBodyParts = this.bodyParts;
				this.clientPlayer_0._handsChangePacket.MedsAmount = this.amount;
				this.clientPlayer_0._handsChangePacket.AnimationVariant = this.animationVariant;
			}

			// Token: 0x06012FEE RID: 77806 RVA: 0x002466A2 File Offset: 0x002448A2
			public void method_2(IResult result)
			{
				ClientPlayer.smethod_4(result, this.confirmCallback);
			}

			// Token: 0x0400F907 RID: 63751
			public ClientPlayer clientPlayer_0;

			// Token: 0x0400F908 RID: 63752
			public FoodDrinkItemClass foodDrink;

			// Token: 0x0400F909 RID: 63753
			public GStruct382<EBodyPart> bodyParts;

			// Token: 0x0400F90A RID: 63754
			public float amount;

			// Token: 0x0400F90B RID: 63755
			public int animationVariant;

			// Token: 0x0400F90C RID: 63756
			public Player.Process<Player.MedsController, GInterface203> process;

			// Token: 0x0400F90D RID: 63757
			public Action confirmCallback;
		}

		// Token: 0x02002C31 RID: 11313
		[CompilerGenerated]
		public class Class1702
		{
			// Token: 0x06012FF0 RID: 77808 RVA: 0x002466B8 File Offset: 0x002448B8
			public Player.KnifeController method_0()
			{
				return ClientKnifeController.smethod_11(this.clientPlayer_0, this.knife);
			}

			// Token: 0x06012FF1 RID: 77809 RVA: 0x006AC78C File Offset: 0x006AA98C
			public void method_1()
			{
				uint callbackId = this.clientPlayer_0.method_203(new Action<bool>(this.process.method_1));
				this.clientPlayer_0._handsChangePacket.OperationType = GStruct234.EOperationType.CreateKnife;
				this.clientPlayer_0._handsChangePacket.CallbackId = callbackId;
				this.clientPlayer_0._handsChangePacket.ItemId = this.knife.Item.Id;
			}

			// Token: 0x06012FF2 RID: 77810 RVA: 0x002466CB File Offset: 0x002448CB
			public void method_2(IResult result)
			{
				ClientPlayer.smethod_4(result, this.confirmCallback);
			}

			// Token: 0x0400F90E RID: 63758
			public ClientPlayer clientPlayer_0;

			// Token: 0x0400F90F RID: 63759
			public KnifeComponent knife;

			// Token: 0x0400F910 RID: 63760
			public Player.Process<Player.KnifeController, IKnifeController> process;

			// Token: 0x0400F911 RID: 63761
			public Action confirmCallback;
		}

		// Token: 0x02002C32 RID: 11314
		[CompilerGenerated]
		public class Class1703<T> where T : Player.UsableItemController
		{
			// Token: 0x06012FF4 RID: 77812 RVA: 0x002466E1 File Offset: 0x002448E1
			public T method_0()
			{
				return Player.UsableItemController.smethod_6<T>(this.clientPlayer_0, this.item);
			}

			// Token: 0x06012FF5 RID: 77813 RVA: 0x006AC7F8 File Offset: 0x006AA9F8
			public void method_1()
			{
				uint callbackId = this.clientPlayer_0.method_203(new Action<bool>(this.process.method_1));
				this.clientPlayer_0._handsChangePacket.OperationType = GStruct234.EOperationType.CreateUsableItem;
				this.clientPlayer_0._handsChangePacket.CallbackId = callbackId;
				this.clientPlayer_0._handsChangePacket.ItemId = this.item.Id;
			}

			// Token: 0x06012FF6 RID: 77814 RVA: 0x002466F4 File Offset: 0x002448F4
			public void method_2(IResult result)
			{
				ClientPlayer.smethod_4(result, this.confirmCallback);
			}

			// Token: 0x0400F912 RID: 63762
			public ClientPlayer clientPlayer_0;

			// Token: 0x0400F913 RID: 63763
			public Item item;

			// Token: 0x0400F914 RID: 63764
			public Player.Process<T, GInterface202> process;

			// Token: 0x0400F915 RID: 63765
			public Action confirmCallback;
		}

		// Token: 0x02002C33 RID: 11315
		[CompilerGenerated]
		public class Class1704
		{
			// Token: 0x06012FF8 RID: 77816 RVA: 0x0024670A File Offset: 0x0024490A
			public Player.QuickGrenadeThrowHandsController method_0()
			{
				return ClientQuickGrenadeThrowHandsController.smethod_11(this.clientPlayer_0, this.throwWeap);
			}

			// Token: 0x06012FF9 RID: 77817 RVA: 0x006AC860 File Offset: 0x006AAA60
			public void method_1()
			{
				uint callbackId = this.clientPlayer_0.method_203(new Action<bool>(this.process.method_1));
				this.clientPlayer_0._handsChangePacket.OperationType = GStruct234.EOperationType.CreateQuickGrenadeThrow;
				this.clientPlayer_0._handsChangePacket.CallbackId = callbackId;
				this.clientPlayer_0._handsChangePacket.ItemId = this.throwWeap.Id;
			}

			// Token: 0x06012FFA RID: 77818 RVA: 0x0024671D File Offset: 0x0024491D
			public void method_2(IResult result)
			{
				ClientPlayer.smethod_4(result, this.confirmCallback);
			}

			// Token: 0x0400F916 RID: 63766
			public ClientPlayer clientPlayer_0;

			// Token: 0x0400F917 RID: 63767
			public ThrowWeapItemClass throwWeap;

			// Token: 0x0400F918 RID: 63768
			public Player.Process<Player.QuickGrenadeThrowHandsController, GInterface206> process;

			// Token: 0x0400F919 RID: 63769
			public Action confirmCallback;
		}

		// Token: 0x02002C34 RID: 11316
		[CompilerGenerated]
		public class Class1705
		{
			// Token: 0x06012FFC RID: 77820 RVA: 0x00246733 File Offset: 0x00244933
			public Player.QuickKnifeKickController method_0()
			{
				return ClientQuickKnifeKickController.smethod_11(this.clientPlayer_0, this.knife);
			}

			// Token: 0x06012FFD RID: 77821 RVA: 0x006AC8C8 File Offset: 0x006AAAC8
			public void method_1()
			{
				uint callbackId = this.clientPlayer_0.method_203(new Action<bool>(this.process.method_1));
				this.clientPlayer_0._handsChangePacket.OperationType = GStruct234.EOperationType.CreateQuickKnifeKick;
				this.clientPlayer_0._handsChangePacket.CallbackId = callbackId;
				this.clientPlayer_0._handsChangePacket.ItemId = this.knife.Item.Id;
			}

			// Token: 0x06012FFE RID: 77822 RVA: 0x00246746 File Offset: 0x00244946
			public void method_2(IResult result)
			{
				ClientPlayer.smethod_4(result, this.confirmCallback);
			}

			// Token: 0x0400F91A RID: 63770
			public ClientPlayer clientPlayer_0;

			// Token: 0x0400F91B RID: 63771
			public KnifeComponent knife;

			// Token: 0x0400F91C RID: 63772
			public Player.Process<Player.QuickKnifeKickController, GInterface207> process;

			// Token: 0x0400F91D RID: 63773
			public Action confirmCallback;
		}

		// Token: 0x02002C35 RID: 11317
		[CompilerGenerated]
		public class Class1706
		{
			// Token: 0x06013000 RID: 77824 RVA: 0x0024675C File Offset: 0x0024495C
			public Player.QuickUseItemController method_0()
			{
				return Player.QuickUseItemController.smethod_6<Player.QuickUseItemController>(this.clientPlayer_0, this.item);
			}

			// Token: 0x06013001 RID: 77825 RVA: 0x006AC938 File Offset: 0x006AAB38
			public void method_1()
			{
				uint callbackId = this.clientPlayer_0.method_203(new Action<bool>(this.process.method_1));
				this.clientPlayer_0._handsChangePacket.OperationType = GStruct234.EOperationType.CreateQuickUseItem;
				this.clientPlayer_0._handsChangePacket.CallbackId = callbackId;
				this.clientPlayer_0._handsChangePacket.ItemId = this.item.Id;
			}

			// Token: 0x06013002 RID: 77826 RVA: 0x0024676F File Offset: 0x0024496F
			public void method_2(IResult result)
			{
				ClientPlayer.smethod_4(result, this.confirmCallback);
			}

			// Token: 0x0400F91E RID: 63774
			public ClientPlayer clientPlayer_0;

			// Token: 0x0400F91F RID: 63775
			public Item item;

			// Token: 0x0400F920 RID: 63776
			public Player.Process<Player.QuickUseItemController, IOnHandsUseCallback> process;

			// Token: 0x0400F921 RID: 63777
			public Action confirmCallback;
		}

		// Token: 0x02002C36 RID: 11318
		[CompilerGenerated]
		public class Class1707
		{
			// Token: 0x06013004 RID: 77828 RVA: 0x006AC9A0 File Offset: 0x006AABA0
			public void method_0(IResult result)
			{
				UnityEngine.Debug.Log("confirmAction callbackId: " + this.id.ToString() + ((!string.IsNullOrEmpty(result.Error)) ? (", error:" + result.Error) : ""));
				this.confirmAction(result.Succeed);
			}

			// Token: 0x0400F922 RID: 63778
			public uint id;

			// Token: 0x0400F923 RID: 63779
			public Action<bool> confirmAction;
		}

		// Token: 0x02002C37 RID: 11319
		[CompilerGenerated]
		public class Class1708<T> where T : ClientPlayer
		{
			// Token: 0x06013006 RID: 77830 RVA: 0x0024678D File Offset: 0x0024498D
			public void method_0(BaseReconnectEvent reconnectEvent)
			{
				this.player.method_176(reconnectEvent);
			}

			// Token: 0x06013007 RID: 77831 RVA: 0x002467A0 File Offset: 0x002449A0
			public void method_1(GClass3563 tpEvent)
			{
				this.player.method_164(tpEvent);
			}

			// Token: 0x06013008 RID: 77832 RVA: 0x002467B3 File Offset: 0x002449B3
			public void method_2(GClass3548 tpEvent)
			{
				this.player.method_165(tpEvent);
			}

			// Token: 0x06013009 RID: 77833 RVA: 0x002467C6 File Offset: 0x002449C6
			public void method_3(SyncClientEventState createPlayerEvent)
			{
				this.player.method_174(createPlayerEvent);
			}

			// Token: 0x0601300A RID: 77834 RVA: 0x002467D9 File Offset: 0x002449D9
			public void method_4(SeasonsReconnectEvent @event)
			{
				this.player.method_175(@event);
			}

			// Token: 0x0400F924 RID: 63780
			public T player;
		}
	}
}
