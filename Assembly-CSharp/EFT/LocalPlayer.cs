using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using Comfort.Common;
using EFT.Communications;
using EFT.HealthSystem;
using EFT.InventoryLogic;
using EFT.SynchronizableObjects;
using EFT.Vehicle;
using JsonType;
using UnityEngine;

namespace EFT
{
	// Token: 0x020012C9 RID: 4809
	public class LocalPlayer : Player
	{
		// Token: 0x06009AEF RID: 39663 RVA: 0x004D012C File Offset: 0x004CE32C
		public static Task<LocalPlayer> Create(GameWorld gameWorld, int playerId, Vector3 position, Quaternion rotation, string layerName, string prefix, EPointOfView pointOfView, Profile profile, bool aiControl, EUpdateQueue updateQueue, Player.EUpdateMode armsUpdateMode, Player.EUpdateMode bodyUpdateMode, CharacterControllerSpawner.Mode characterControllerMode, Func<float> getSensitivity, Func<float> getAimingSensitivity, IStatisticsManager statisticsManager, IViewFilter filter, ISession session, ELocalMode localMode, bool isYourPlayer, bool isBot)
		{
			LocalPlayer.Struct569 @struct;
			@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder<LocalPlayer>.Create();
			@struct.gameWorld = gameWorld;
			@struct.playerId = playerId;
			@struct.position = position;
			@struct.rotation = rotation;
			@struct.layerName = layerName;
			@struct.prefix = prefix;
			@struct.pointOfView = pointOfView;
			@struct.profile = profile;
			@struct.aiControl = aiControl;
			@struct.updateQueue = updateQueue;
			@struct.armsUpdateMode = armsUpdateMode;
			@struct.bodyUpdateMode = bodyUpdateMode;
			@struct.characterControllerMode = characterControllerMode;
			@struct.getSensitivity = getSensitivity;
			@struct.getAimingSensitivity = getAimingSensitivity;
			@struct.statisticsManager = statisticsManager;
			@struct.filter = filter;
			@struct.session = session;
			@struct.localMode = localMode;
			@struct.isYourPlayer = isYourPlayer;
			@struct.isBot = isBot;
			@struct.int_0 = -1;
			@struct.asyncTaskMethodBuilder_0.Start<LocalPlayer.Struct569>(ref @struct);
			return @struct.asyncTaskMethodBuilder_0.Task;
		}

		// Token: 0x1700170B RID: 5899
		// (get) Token: 0x06009AF0 RID: 39664 RVA: 0x001DEC6B File Offset: 0x001DCE6B
		// (set) Token: 0x06009AF1 RID: 39665 RVA: 0x001DEC73 File Offset: 0x001DCE73
		public GClass3010 PlayerHealthController { get; set; }

		// Token: 0x06009AF2 RID: 39666 RVA: 0x001DEC7C File Offset: 0x001DCE7C
		public override void ManualUpdate(float deltaTime, float? platformDeltaTime = null, int loop = 1)
		{
			base.ManualUpdate(deltaTime, platformDeltaTime, loop);
			if (base.IsAI)
			{
				this.localPlayerCullingHandlerClass.ManualUpdate(deltaTime);
			}
		}

		// Token: 0x06009AF3 RID: 39667 RVA: 0x001DEC9B File Offset: 0x001DCE9B
		public void Hide()
		{
			if (base.IsAI)
			{
				this.localPlayerCullingHandlerClass.Hide();
			}
		}

		// Token: 0x06009AF4 RID: 39668 RVA: 0x001DECB0 File Offset: 0x001DCEB0
		public override void ProceedLocalAbsorbedDamage(ref DamageInfoStruct damageInfo, float absorbedDamage)
		{
			damageInfo.DidArmorDamage = absorbedDamage;
		}

		// Token: 0x06009AF5 RID: 39669 RVA: 0x004D0220 File Offset: 0x004CE420
		public override void OnBeenKilledByAggressor(IPlayer aggressor, DamageInfoStruct damageInfo, EBodyPart bodyPart, EDamageType lethalDamageType)
		{
			base.OnBeenKilledByAggressor(aggressor, damageInfo, bodyPart, lethalDamageType);
			Player alivePlayerByProfileID = Singleton<GameWorld>.Instance.GetAlivePlayerByProfileID(aggressor.ProfileId);
			if (alivePlayerByProfileID == null)
			{
				return;
			}
			if (base.Profile.Info.Settings.Role.IsSectant())
			{
				LocalPlayer localPlayer = alivePlayerByProfileID as LocalPlayer;
				CultistAmuletItemClass cultistAmuletItemClass;
				if (localPlayer != null && alivePlayerByProfileID.InventoryController.HasCultistAmulet(out cultistAmuletItemClass))
				{
					RadioTransmitterRecodableComponent radioTransmitterRecodableComponent = localPlayer.FindRadioTransmitter();
					if (localPlayer.traderInfo_0 != null)
					{
						if (localPlayer.traderInfo_0.Standing > 0.009999999776482582)
						{
							localPlayer.traderInfo_0.SetStanding(0.009999999776482582);
							if (radioTransmitterRecodableComponent != null)
							{
								radioTransmitterRecodableComponent.SetStatus(RadioTransmitterStatus.Yellow);
							}
						}
						else
						{
							localPlayer.traderInfo_0.SetStanding(0.0);
							if (radioTransmitterRecodableComponent != null)
							{
								radioTransmitterRecodableComponent.SetEncoded(false);
							}
						}
						localPlayer.singlePlayerInventoryController_0.TryExpendCultistAmuletChargeOrDestroy(true, false);
					}
				}
			}
		}

		// Token: 0x06009AF6 RID: 39670 RVA: 0x004D02FC File Offset: 0x004CE4FC
		public override void OnGameSessionEnd(ExitStatus exitStatus, float pastTime, string locationId, string exitName)
		{
			if (base.IsYourPlayer)
			{
				if (this.singlePlayerInventoryController_0 != null)
				{
					this.singlePlayerInventoryController_0.TryExpendCultistAmuletChargeOrDestroy(false, true);
				}
				RadioTransmitterRecodableComponent radioTransmitterRecodableComponent = base.FindRadioTransmitter();
				if (radioTransmitterRecodableComponent != null)
				{
					radioTransmitterRecodableComponent.OnRadioTransmitterStatusChanged -= this.method_164;
				}
				if (this.traderInfo_0 != null)
				{
					this.traderInfo_0.OnStandingChanged -= this.method_163;
				}
			}
			base.OnGameSessionEnd(exitStatus, pastTime, locationId, exitName);
		}

		// Token: 0x06009AF7 RID: 39671 RVA: 0x001DECB9 File Offset: 0x001DCEB9
		public void method_163()
		{
			if (this.traderInfo_0.Standing < 0.0 || this.traderInfo_0.Standing.IsZero())
			{
				this.singlePlayerInventoryController_0.TryExpendCultistAmuletChargeOrDestroy(true, false);
			}
		}

		// Token: 0x06009AF8 RID: 39672 RVA: 0x001DECF0 File Offset: 0x001DCEF0
		public void method_164(RadioTransmitterStatus status)
		{
			if (status == RadioTransmitterStatus.Red)
			{
				this.singlePlayerInventoryController_0.TryExpendCultistAmuletChargeOrDestroy(true, false);
			}
		}

		// Token: 0x06009AF9 RID: 39673 RVA: 0x004D036C File Offset: 0x004CE56C
		public override void OnDead(EDamageType damageType)
		{
			if (base.IsAI)
			{
				this.localPlayerCullingHandlerClass.DisableCullingOnDead();
				GStruct368 dogtagInfo = this.method_165();
				base.SetDogtagInfo(dogtagInfo);
			}
			base.OnDead(damageType);
		}

		// Token: 0x06009AFA RID: 39674 RVA: 0x004D03A4 File Offset: 0x004CE5A4
		public override void ManageAggressor(DamageInfoStruct damageInfo, EBodyPart bodyPart, EBodyPartColliderType colliderType)
		{
			base.ManageAggressor(damageInfo, bodyPart, colliderType);
			if (!base.IsAI)
			{
				return;
			}
			if (base.HealthController.IsAlive)
			{
				return;
			}
			GStruct368 dogtagInfo = this.method_165();
			base.SetDogtagInfo(dogtagInfo);
		}

		// Token: 0x06009AFB RID: 39675 RVA: 0x004D03E0 File Offset: 0x004CE5E0
		public GStruct368 method_165()
		{
			GClass788 aggressor = base.Profile.EftStats.Aggressor;
			int inventoryHashSum = this.InventoryController.Inventory.CreateInventoryHashSum(new EquipmentSlot[]
			{
				EquipmentSlot.SecuredContainer
			});
			double time = EFTDateTimeClass.UtcNow.ToUnixTime();
			string accountId = base.Profile.AccountId;
			string id = base.Profile.Id;
			string nickname = base.Profile.Nickname;
			int side = (int)base.Profile.Info.Side;
			string status = (aggressor == null) ? "Died" : "Killed by";
			string killerAccountId;
			if (aggressor != null)
			{
				if ((killerAccountId = aggressor.AccountId) != null)
				{
					goto IL_8A;
				}
			}
			killerAccountId = string.Empty;
			IL_8A:
			string killerProfileId;
			if (aggressor != null)
			{
				if ((killerProfileId = aggressor.ProfileId) != null)
				{
					goto IL_9F;
				}
			}
			killerProfileId = string.Empty;
			IL_9F:
			string killerName;
			if (aggressor != null)
			{
				if ((killerName = aggressor.Name) != null)
				{
					goto IL_B4;
				}
			}
			killerName = string.Empty;
			IL_B4:
			return new GStruct368(inventoryHashSum, time, accountId, id, nickname, side, status, killerAccountId, killerProfileId, killerName, base.Profile.Info.Level, (aggressor != null) ? aggressor.WeaponName : "-", (int)base.Profile.Info.Settings.Role);
		}

		// Token: 0x06009AFC RID: 39676 RVA: 0x001DED03 File Offset: 0x001DCF03
		public override void OnSkillLevelChanged(AbstractSkillClass skill)
		{
			base.OnSkillLevelChanged(skill);
			if (!base.IsAI)
			{
				NotificationManagerClass.DisplayNotification(new GClass2549(skill));
			}
		}

		// Token: 0x06009AFD RID: 39677 RVA: 0x004D04DC File Offset: 0x004CE6DC
		public override void OnWeaponMastered(MasterSkillClass masterSkill)
		{
			base.OnWeaponMastered(masterSkill);
			if (!base.IsAI)
			{
				NotificationManagerClass.DisplayMessageNotification(string.Format("MasteringLevelUpMessage".Localized(null), masterSkill.MasteringGroup.Id.Localized(null), masterSkill.Level.ToString()), ENotificationDurationType.Default, ENotificationIconType.Default, null);
			}
		}

		// Token: 0x06009AFE RID: 39678 RVA: 0x001DED1F File Offset: 0x001DCF1F
		public override void vmethod_4(TripwireSynchronizableObject tripwire)
		{
			base.vmethod_4(tripwire);
			tripwire.DisableTripwire();
			base.UpdateInteractionCast();
		}

		// Token: 0x06009AFF RID: 39679 RVA: 0x001DED34 File Offset: 0x001DCF34
		public override void vmethod_3(TransitControllerAbstractClass controller, int transitPointId, string keyId, EDateTime time)
		{
			base.vmethod_3(controller, transitPointId, keyId, time);
			controller.InteractWithTransit(this, controller.GetInteractPacket(transitPointId, keyId, time));
			base.UpdateInteractionCast();
		}

		// Token: 0x06009B00 RID: 39680 RVA: 0x001DED58 File Offset: 0x001DCF58
		public override void vmethod_5(GClass2282 controller, int objectId, EventObject.EInteraction interaction)
		{
			base.vmethod_5(controller, objectId, interaction);
			controller.InteractWithEventObject(this, controller.GetInteractPacket(objectId, interaction));
			base.UpdateInteractionCast();
		}

		// Token: 0x06009B01 RID: 39681 RVA: 0x001DED78 File Offset: 0x001DCF78
		public override void PauseAllEffectsOnPlayer()
		{
			this.PlayerHealthController.PauseAllEffects();
		}

		// Token: 0x06009B02 RID: 39682 RVA: 0x001DED85 File Offset: 0x001DCF85
		public override void UnpauseAllEffectsOnPlayer()
		{
			this.PlayerHealthController.UnpauseAllEffects();
		}

		// Token: 0x06009B03 RID: 39683 RVA: 0x004D0538 File Offset: 0x004CE738
		public void IgnoreDamage(bool flag)
		{
			if (flag)
			{
				ActiveHealthController activeHealthController = base.ActiveHealthController;
				if (activeHealthController != null && activeHealthController.DamageCoeff.IsZero())
				{
					this.bool_0 = true;
					return;
				}
			}
			if (!flag && this.bool_0)
			{
				return;
			}
			ActiveHealthController activeHealthController2 = base.ActiveHealthController;
			if (activeHealthController2 == null)
			{
				return;
			}
			activeHealthController2.SetDamageCoeff((float)(flag ? 0 : 1));
		}

		// Token: 0x06009B04 RID: 39684 RVA: 0x001DED92 File Offset: 0x001DCF92
		public void SetWeaponRoot(Transform targetTransform)
		{
			base.PlayerBones.Weapon_Root_Anim.SetPositionAndRotation(targetTransform.position, targetTransform.rotation);
		}

		// Token: 0x06009B05 RID: 39685 RVA: 0x001DEDB0 File Offset: 0x001DCFB0
		public IEnumerable<TraderServicesClass> GetAvailableTraderServices(string traderId)
		{
			LocalPlayer.Class1783 @class = new LocalPlayer.Class1783(-2);
			@class.localPlayer_0 = this;
			@class.string_1 = traderId;
			return @class;
		}

		// Token: 0x06009B06 RID: 39686 RVA: 0x004D0590 File Offset: 0x004CE790
		public Task UpdateBtrTraderServiceData()
		{
			LocalPlayer.Struct570 @struct;
			@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
			@struct.localPlayer_0 = this;
			@struct.int_0 = -1;
			@struct.asyncTaskMethodBuilder_0.Start<LocalPlayer.Struct570>(ref @struct);
			return @struct.asyncTaskMethodBuilder_0.Task;
		}

		// Token: 0x06009B07 RID: 39687 RVA: 0x004D05D4 File Offset: 0x004CE7D4
		public Task UpdateTradersServiceData(string traderID)
		{
			LocalPlayer.Struct571 @struct;
			@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
			@struct.localPlayer_0 = this;
			@struct.traderID = traderID;
			@struct.int_0 = -1;
			@struct.asyncTaskMethodBuilder_0.Start<LocalPlayer.Struct571>(ref @struct);
			return @struct.asyncTaskMethodBuilder_0.Task;
		}

		// Token: 0x06009B08 RID: 39688 RVA: 0x004D0620 File Offset: 0x004CE820
		public void method_166(IEnumerable<TraderServicesClass> traderServices)
		{
			Dictionary<ETraderServiceType, BackendConfigSettingsClass.ServiceData> servicesData = Singleton<BackendConfigSettingsClass>.Instance.ServicesData;
			foreach (TraderServicesClass traderServicesClass in traderServices)
			{
				BackendConfigSettingsClass.ServiceData serviceData;
				BackendConfigSettingsClass.ServiceData serviceData2;
				if (servicesData.TryGetValue(traderServicesClass.ServiceType, out serviceData))
				{
					serviceData2 = new BackendConfigSettingsClass.ServiceData(traderServicesClass, servicesData[traderServicesClass.ServiceType].TraderServiceRequirements);
					servicesData[serviceData2.ServiceType] = serviceData2;
				}
				else
				{
					serviceData2 = new BackendConfigSettingsClass.ServiceData(traderServicesClass, null);
					servicesData.Add(serviceData2.ServiceType, serviceData2);
				}
				Profile.TraderInfo traderInfo;
				if (!base.Profile.TradersInfo.TryGetValue(serviceData2.TraderId, out traderInfo))
				{
					Debug.LogError(string.Format("Can't find trader with id: {0}", serviceData2.TraderId));
				}
				else
				{
					traderInfo.SetServiceAvailability(serviceData2.ServiceType, traderServicesClass.CanAfford, traderServicesClass.WasPurchasedInThisRaid);
				}
			}
		}

		// Token: 0x06009B09 RID: 39689 RVA: 0x001DEDC7 File Offset: 0x001DCFC7
		public void ProcessTraderServicePurchase(ETraderServiceType serviceType)
		{
			if (!this.hashSet_0.Remove(serviceType))
			{
				Debug.LogError(string.Format("Service {0} has already been purchased!", serviceType));
			}
		}

		// Token: 0x06009B0A RID: 39690 RVA: 0x001DEDEC File Offset: 0x001DCFEC
		public void SetTraderServiceAvailability(ETraderServiceType serviceType, bool available)
		{
			if (available)
			{
				this.hashSet_0.Add(serviceType);
				return;
			}
			this.hashSet_0.Remove(serviceType);
		}

		// Token: 0x06009B0B RID: 39691 RVA: 0x004D0710 File Offset: 0x004CE910
		public override void vmethod_2(BTRSide btr, byte placeId, EInteractionType interaction)
		{
			base.vmethod_2(btr, placeId, interaction);
			PlayerInteractPacket interactWithBtrPacket = btr.GetInteractWithBtrPacket(placeId, interaction);
			if (Singleton<AbstractGame>.Instance.GameType == EGameType.Offline)
			{
				BTRControllerClass.Instance.LocalBtrInteraction(this, interactWithBtrPacket);
			}
		}

		// Token: 0x06009B0C RID: 39692 RVA: 0x001DEE0C File Offset: 0x001DD00C
		public override void Dispose()
		{
			if (this.localPlayerCullingHandlerClass != null)
			{
				this.localPlayerCullingHandlerClass.Dispose();
			}
			base.Dispose();
		}

		// Token: 0x04007DC3 RID: 32195
		[CompilerGenerated]
		private GClass3010 gclass3010_0;

		// Token: 0x04007DC4 RID: 32196
		private readonly HashSet<ETraderServiceType> hashSet_0 = new HashSet<ETraderServiceType>();

		// Token: 0x04007DC5 RID: 32197
		private LocalPlayerCullingHandlerClass localPlayerCullingHandlerClass;

		// Token: 0x04007DC6 RID: 32198
		private bool bool_0;

		// Token: 0x04007DC7 RID: 32199
		private Profile.TraderInfo traderInfo_0;

		// Token: 0x04007DC8 RID: 32200
		private Player.SinglePlayerInventoryController singlePlayerInventoryController_0;

		// Token: 0x02002C82 RID: 11394
		[CompilerGenerated]
		[Serializable]
		public class Class1782
		{
			// Token: 0x0601310C RID: 78092 RVA: 0x0024726B File Offset: 0x0024546B
			public void method_0()
			{
			}

			// Token: 0x0400FA6D RID: 64109
			public static readonly LocalPlayer.Class1782 class1782_0 = new LocalPlayer.Class1782();

			// Token: 0x0400FA6E RID: 64110
			public static Action action_0;
		}
	}
}
