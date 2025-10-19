using System;
using System.Collections.Generic;
using EFT.CameraControl;
using EFT.HealthSystem;
using EFT.InventoryLogic;
using UnityEngine;

namespace EFT
{
	// Token: 0x02000F2B RID: 3883
	public interface IPlayer
	{
		// Token: 0x1700114F RID: 4431
		// (get) Token: 0x06007959 RID: 31065
		int Id { get; }

		// Token: 0x17001150 RID: 4432
		// (get) Token: 0x0600795A RID: 31066
		EPlayerSide Side { get; }

		// Token: 0x17001151 RID: 4433
		// (get) Token: 0x0600795B RID: 31067
		string GroupId { get; }

		// Token: 0x17001152 RID: 4434
		// (get) Token: 0x0600795C RID: 31068
		string TeamId { get; }

		// Token: 0x17001153 RID: 4435
		// (get) Token: 0x0600795D RID: 31069
		Vector3 LookDirection { get; }

		// Token: 0x17001154 RID: 4436
		// (get) Token: 0x0600795E RID: 31070
		Vector3 Position { get; }

		// Token: 0x17001155 RID: 4437
		// (get) Token: 0x0600795F RID: 31071
		BifacialTransform Transform { get; }

		// Token: 0x17001156 RID: 4438
		// (get) Token: 0x06007960 RID: 31072
		BifacialTransform WeaponRoot { get; }

		// Token: 0x17001157 RID: 4439
		// (get) Token: 0x06007961 RID: 31073
		IHealthController HealthController { get; }

		// Token: 0x17001158 RID: 4440
		// (get) Token: 0x06007962 RID: 31074
		Profile Profile { get; }

		// Token: 0x17001159 RID: 4441
		// (get) Token: 0x06007963 RID: 31075
		IAIData AIData { get; }

		// Token: 0x1700115A RID: 4442
		// (get) Token: 0x06007964 RID: 31076
		PlayerLoyaltyData Loyalty { get; }

		// Token: 0x1700115B RID: 4443
		// (get) Token: 0x06007965 RID: 31077
		bool IsAI { get; }

		// Token: 0x1700115C RID: 4444
		// (get) Token: 0x06007966 RID: 31078
		Dictionary<BodyPartType, EnemyPart> MainParts { get; }

		// Token: 0x1700115D RID: 4445
		// (get) Token: 0x06007967 RID: 31079
		string ProfileId { get; }

		// Token: 0x1700115E RID: 4446
		// (get) Token: 0x06007968 RID: 31080
		string AccountId { get; }

		// Token: 0x1700115F RID: 4447
		// (get) Token: 0x06007969 RID: 31081
		InventoryController InventoryController { get; }

		// Token: 0x17001160 RID: 4448
		// (get) Token: 0x0600796A RID: 31082
		IPlayerSearchController SearchController { get; }

		// Token: 0x0600796B RID: 31083
		GStruct156<Item> FindItemById(MongoID itemId, bool checkDistance = true, bool checkOwnership = true);

		// Token: 0x17001161 RID: 4449
		// (get) Token: 0x0600796C RID: 31084
		PlayerBones PlayerBones { get; }

		// Token: 0x17001162 RID: 4450
		// (get) Token: 0x0600796D RID: 31085
		bool IsYourPlayer { get; }

		// Token: 0x17001163 RID: 4451
		// (get) Token: 0x0600796E RID: 31086
		PlayerBody PlayerBody { get; }

		// Token: 0x17001164 RID: 4452
		// (get) Token: 0x0600796F RID: 31087
		ICharacterController CharacterController { get; }

		// Token: 0x06007970 RID: 31088
		void OnDeserializeFromServer(byte channelId, IDataReader reader);

		// Token: 0x06007971 RID: 31089
		RadioTransmitterRecodableComponent FindRadioTransmitter();

		// Token: 0x06007972 RID: 31090
		CultistAmuletItemClass FindCultistAmulet();

		// Token: 0x06007973 RID: 31091
		bool HasMarkOfUnknown(out MarkOfUnknownItemClass markOfUnknown);

		// Token: 0x140001A1 RID: 417
		// (add) Token: 0x06007974 RID: 31092
		// (remove) Token: 0x06007975 RID: 31093
		event Action<IPlayer> OnIPlayerDeadOrUnspawn;

		// Token: 0x17001165 RID: 4453
		// (get) Token: 0x06007976 RID: 31094
		// (set) Token: 0x06007977 RID: 31095
		bool IsInBufferZone { get; set; }

		// Token: 0x17001166 RID: 4454
		// (get) Token: 0x06007978 RID: 31096
		// (set) Token: 0x06007979 RID: 31097
		EPlayerBtrState BtrState { get; set; }

		// Token: 0x17001167 RID: 4455
		// (get) Token: 0x0600797A RID: 31098
		bool StateIsSuitableForHandInput { get; }

		// Token: 0x0600797B RID: 31099
		void SetInteractInHands(EInteraction interaction);

		// Token: 0x0600797C RID: 31100
		void PlantItemLocalOnly(Item item, string zone);

		// Token: 0x0600797D RID: 31101
		void UpdateInteractionCast();

		// Token: 0x0600797E RID: 31102
		void HandleFlareSuccessEvent(Vector3 position, AmmoTemplate ammoTemplate);

		// Token: 0x17001168 RID: 4456
		// (get) Token: 0x0600797F RID: 31103
		Vector2 Rotation { get; }

		// Token: 0x06007980 RID: 31104
		Vector3 PlayerColliderPointOnCenterAxis(float relativeHeight);

		// Token: 0x17001169 RID: 4457
		// (get) Token: 0x06007981 RID: 31105
		Vector3 Velocity { get; }

		// Token: 0x06007982 RID: 31106
		IAnimator GetArmsAnimatorCommon();

		// Token: 0x06007983 RID: 31107
		void SetArmsAnimatorCommon(IAnimator animator);

		// Token: 0x1700116A RID: 4458
		// (get) Token: 0x06007984 RID: 31108
		Player.EUpdateMode ArmsUpdateMode { get; }

		// Token: 0x1700116B RID: 4459
		// (get) Token: 0x06007985 RID: 31109
		EUpdateQueue ArmsUpdateQueue { get; }

		// Token: 0x1700116C RID: 4460
		// (get) Token: 0x06007986 RID: 31110
		ECameraType VisibleToCameraType { get; }

		// Token: 0x1700116D RID: 4461
		// (get) Token: 0x06007987 RID: 31111
		bool IsVisibleToCamera { get; }
	}
}
