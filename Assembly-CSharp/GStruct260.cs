using System;
using System.Collections.Generic;
using EFT;
using EFT.Ballistics;
using EFT.NetworkPackets;
using JetBrains.Annotations;

// Token: 0x020011BD RID: 4541
public struct GStruct260
{
	// Token: 0x06008ED3 RID: 36563 RVA: 0x004A5AE8 File Offset: 0x004A3CE8
	public override string ToString()
	{
		string[] array = new string[29];
		array[0] = string.Format("{0}: {1}\n", "RTT", this.RTT);
		array[1] = string.Format("{0}: {1}\n", "ServerFixedUpdate", this.ServerFixedUpdate);
		array[2] = string.Format("{0}: {1}\n", "ServerTime", this.ServerTime);
		array[3] = string.Format("{0}: {1}\n", "ServerWorldTime", this.ServerWorldTime);
		array[4] = string.Format("{0}: {1}\n", "_hasData", this.Bool_0);
		int num = 5;
		string format = "{0}: {1}\n";
		object arg = "HitInfos";
		List<GStruct377> hitInfos = this.HitInfos;
		array[num] = string.Format(format, arg, (hitInfos != null) ? hitInfos.Count : 0);
		int num2 = 6;
		string format2 = "{0}: {1}\n";
		object arg2 = "DetailedHitInfo";
		List<GStruct370> detailedHitInfo = this.DetailedHitInfo;
		array[num2] = string.Format(format2, arg2, (detailedHitInfo != null) ? detailedHitInfo.Count : 0);
		int num3 = 7;
		string format3 = "{0}: {1}\n";
		object arg3 = "ArmorUpdates";
		List<GStruct366> armorUpdates = this.ArmorUpdates;
		array[num3] = string.Format(format3, arg3, (armorUpdates != null) ? armorUpdates.Count : 0);
		int num4 = 8;
		string format4 = "{0}: {1}\n";
		object arg4 = "PoisonUpdates";
		List<GStruct386> poisonUpdates = this.PoisonUpdates;
		array[num4] = string.Format(format4, arg4, (poisonUpdates != null) ? poisonUpdates.Count : 0);
		int num5 = 9;
		string format5 = "{0}: {1}\n";
		object arg5 = "OperationStatuses";
		List<GStruct378> operationStatuses = this.OperationStatuses;
		array[num5] = string.Format(format5, arg5, (operationStatuses != null) ? operationStatuses.Count : 0);
		int num6 = 10;
		string format6 = "{0}: {1}\n";
		object arg6 = "GlobalOperations";
		List<BaseDescriptorClass> globalOperations = this.GlobalOperations;
		array[num6] = string.Format(format6, arg6, (globalOperations != null) ? globalOperations.Count : 0);
		array[11] = string.Format("{0}: {1}\n", "CommonPacket", this.CommonPacket);
		array[12] = string.Format("{0}: {1}\n", "SyncHealthPacket", this.SyncHealthPacket);
		array[13] = string.Format("{0}: {1}\n", "AcceptHitDebugDataPacket", this.AcceptHitDebugDataPacket);
		array[14] = string.Format("{0}: {1}\n", "QuestConditionValueChangedPacket", this.QuestConditionValueChangedPacket);
		array[15] = string.Format("{0}: {1}\n", "AchievementConditionValueChangedPacket", this.AchievementConditionValueChangedPacket);
		array[16] = string.Format("{0}: {1}\n", "PrestigeConditionValueChangedPacket", this.PrestigeConditionValueChangedPacket);
		array[17] = string.Format("{0}: {1}\n", "ShowStatNotificationPacket", this.ShowStatNotificationPacket);
		array[18] = string.Format("{0}: {1}\n", "PlayerDiedPacket", this.PlayerDiedPacket);
		array[19] = string.Format("{0}: {1}\n", "ClientConfirmCallbackPacket", this.ClientConfirmCallbackPacket);
		array[20] = string.Format("{0}: {1}\n", "WeaponOverheatPacket", this.WeaponOverheatPacket);
		array[21] = string.Format("{0}: {1}\n", "ChangeSkillExperiencePacket", this.ChangeSkillExperiencePacket);
		array[22] = string.Format("{0}: {1}\n", "ChangeMasteringExperiencePacket", this.ChangeMasteringExperiencePacket);
		array[23] = string.Format("{0}: {1}\n", "TradersInfoPacket", this.TradersInfoPacket);
		array[24] = string.Format("{0}: {1}\n", "StringNotificationPacket", this.StringNotificationPacket);
		array[25] = "RadioTransmitterPacket:";
		array[26] = string.Format("{0}\n", this.RadioTransmitterPacket);
		array[27] = string.Format("{0}: {1}\n", "TalkDetected", this.TalkDetected);
		array[28] = string.Format("{0}: {1}\n", "CriticalPacketsProcessed", this.CriticalPacketsProcessed);
		return string.Concat(array);
	}

	// Token: 0x06008ED4 RID: 36564 RVA: 0x004A5E88 File Offset: 0x004A4088
	public bool HasData()
	{
		return this.Bool_0 || this.CommonPacket != null || this.SyncHealthPacket != null || this.AcceptHitDebugDataPacket != null || this.QuestConditionValueChangedPacket != null || this.AchievementConditionValueChangedPacket != null || this.PrestigeConditionValueChangedPacket != null || this.ShowStatNotificationPacket != null || this.PlayerDiedPacket != null || this.ClientConfirmCallbackPacket != null || this.WeaponOverheatPacket != null || this.TradersInfoPacket != null || this.StringNotificationPacket != null || this.RadioTransmitterPacket != null || this.LighthouseTraderZoneDataPacket != null || this.LighthouseTraderZoneDebugToolPacket != null || this.InteractWithBtrPacket != null || this.InteractWithTripwirePacket != null || this.RTT != null || this.CriticalPacketsProcessed > 0;
	}

	// Token: 0x06008ED5 RID: 36565 RVA: 0x001D7A99 File Offset: 0x001D5C99
	public void FlushSkills()
	{
		this.Bool_0 = (this.Bool_0 || this.ChangeSkillExperiencePacket != null || this.ChangeMasteringExperiencePacket != null);
	}

	// Token: 0x06008ED6 RID: 36566 RVA: 0x004A5FA8 File Offset: 0x004A41A8
	public void AddChangeSkillExperiencePacket(byte skillId, float value, float effectiveness, float pointsEarned)
	{
		GStruct261 gstruct = new GStruct261
		{
			SkillId = skillId,
			Value = value,
			Effectiveness = effectiveness,
			PointsEarned = pointsEarned
		};
		ref gstruct.AttachToOrUpdate(ref this.ChangeSkillExperiencePacket);
	}

	// Token: 0x06008ED7 RID: 36567 RVA: 0x004A5FF0 File Offset: 0x004A41F0
	public void AddChangeMasteringExperiencePacket(string groupName, float value)
	{
		GStruct262 gstruct = new GStruct262
		{
			GroupName = groupName,
			Value = value
		};
		ref gstruct.AttachToOrUpdate(ref this.ChangeMasteringExperiencePacket);
	}

	// Token: 0x06008ED8 RID: 36568 RVA: 0x004A6024 File Offset: 0x004A4224
	public void AddTraderInfoPacket(string traderId, double standing)
	{
		new GStruct264
		{
			TraderId = traderId,
			Standing = standing
		}.AttachTo(ref this.TradersInfoPacket);
	}

	// Token: 0x06008ED9 RID: 36569 RVA: 0x004A6058 File Offset: 0x004A4258
	public void AddStringNotificationPacket(string message)
	{
		new GStruct265
		{
			Message = message
		}.AttachTo(ref this.StringNotificationPacket);
	}

	// Token: 0x06008EDA RID: 36570 RVA: 0x004A6084 File Offset: 0x004A4284
	public void AddClientRadioTransmitterPacket(bool isEncoded, RadioTransmitterStatus status, bool isAgressor)
	{
		new GStruct266
		{
			IsEncoded = isEncoded,
			Status = status,
			IsAggressor = isAgressor
		}.AttachTo(ref this.RadioTransmitterPacket);
	}

	// Token: 0x06008EDB RID: 36571 RVA: 0x004A60C0 File Offset: 0x004A42C0
	public void AddLighthouseTraderZoneDebugToolPacket(bool isActive)
	{
		new GStruct267
		{
			Active = isActive
		}.AttachTo(ref this.LighthouseTraderZoneDebugToolPacket);
	}

	// Token: 0x06008EDC RID: 36572 RVA: 0x004A60EC File Offset: 0x004A42EC
	public void AddAcceptHitDebugDataPacket(NetworkPlayer.ClientShot[] clientShots)
	{
		new GStruct269
		{
			ClientShots = clientShots
		}.AttachTo(ref this.AcceptHitDebugDataPacket);
	}

	// Token: 0x06008EDD RID: 36573 RVA: 0x004A6118 File Offset: 0x004A4318
	public void AddQuestConditionValueChangedPacket(GStruct273 conditionalData)
	{
		new GStruct270
		{
			ProgressData = conditionalData
		}.AttachTo(ref this.QuestConditionValueChangedPacket);
	}

	// Token: 0x06008EDE RID: 36574 RVA: 0x004A6144 File Offset: 0x004A4344
	public void AddAchievementConditionValueChangedPacket(GStruct273 conditionalData)
	{
		new GStruct270
		{
			ProgressData = conditionalData
		}.AttachTo(ref this.AchievementConditionValueChangedPacket);
	}

	// Token: 0x06008EDF RID: 36575 RVA: 0x004A6170 File Offset: 0x004A4370
	public void AddPrestigeConditionValueChangedPacket(GStruct273 conditionalData)
	{
		new GStruct270
		{
			ProgressData = conditionalData
		}.AttachTo(ref this.PrestigeConditionValueChangedPacket);
	}

	// Token: 0x06008EE0 RID: 36576 RVA: 0x004A619C File Offset: 0x004A439C
	public void AddShowStatNotificationPacket(uint localizationKey1, uint localizationKey2, int value)
	{
		new GStruct275
		{
			LocalizationKey1 = localizationKey1,
			LocalizationKey2 = localizationKey2,
			Value = value
		}.AttachTo(ref this.ShowStatNotificationPacket);
	}

	// Token: 0x06008EE1 RID: 36577 RVA: 0x004A61D8 File Offset: 0x004A43D8
	public void AddPlayerDiedPacket(string aggressor, EPlayerSide aggressorSide, EBodyPartColliderType colliderType, string weaponName, EMemberCategory memberCategory, string aggressorMainCharacterName, WildSpawnType role, int prestigeLevel)
	{
		this.PlayerDiedPacket = new GStruct276?(new GStruct276
		{
			Aggressor = aggressor,
			AggressorSide = aggressorSide,
			ColliderType = colliderType,
			WeaponName = weaponName,
			MemberCategory = memberCategory,
			AggressorMainProfileName = aggressorMainCharacterName,
			Role = role,
			PrestigeLevel = prestigeLevel
		});
	}

	// Token: 0x06008EE2 RID: 36578 RVA: 0x004A6240 File Offset: 0x004A4440
	public void AddClientConfirmCallbackPacket(uint callbackId, [CanBeNull] string error)
	{
		new GStruct277
		{
			CallbackId = callbackId,
			Error = error
		}.AttachTo(ref this.ClientConfirmCallbackPacket);
	}

	// Token: 0x06008EE3 RID: 36579 RVA: 0x004A6274 File Offset: 0x004A4474
	public void AddWeaponOverheatPacket(string weaponId, float lastShotTime, float lastOverheat, bool slideReached)
	{
		new GStruct278
		{
			WeaponId = weaponId,
			LastShotTime = lastShotTime,
			LastOverheat = lastOverheat,
			SlideOnOverheatReached = slideReached
		}.AttachTo(ref this.WeaponOverheatPacket);
	}

	// Token: 0x06008EE4 RID: 36580 RVA: 0x001D7AC4 File Offset: 0x001D5CC4
	public void AddSyncHealthPacket(NetworkHealthSyncPacketStruct packet)
	{
		packet.AttachTo(ref this.SyncHealthPacket);
	}

	// Token: 0x06008EE5 RID: 36581 RVA: 0x001D7AD2 File Offset: 0x001D5CD2
	public void AddHitInfo(GStruct377 hitInfo)
	{
		this.Bool_0 = true;
		if (this.HitInfos == null)
		{
			this.HitInfos = new List<GStruct377>(2);
		}
		this.HitInfos.Add(hitInfo);
	}

	// Token: 0x06008EE6 RID: 36582 RVA: 0x004A62B8 File Offset: 0x004A44B8
	public void AddDetailedHitInfo(EDamageType damageType, int damage, int absorbed, int staminaLoss, EBodyPart part, MaterialType special)
	{
		this.method_0(new GStruct370
		{
			DamageType = damageType,
			Damage = damage,
			Absorbed = absorbed,
			StaminaLoss = staminaLoss,
			Part = part,
			Special = ((special == MaterialType.HelmetRicochet) ? EHitSpecial.Ricochet : ((special == MaterialType.Helmet) ? EHitSpecial.Helmet : ((special == MaterialType.GlassVisor) ? EHitSpecial.Visor : EHitSpecial.None)))
		});
	}

	// Token: 0x06008EE7 RID: 36583 RVA: 0x001D7AFB File Offset: 0x001D5CFB
	public void method_0(GStruct370 hitInfo)
	{
		this.Bool_0 = true;
		if (this.DetailedHitInfo == null)
		{
			this.DetailedHitInfo = new List<GStruct370>(2);
		}
		this.DetailedHitInfo.Add(hitInfo);
	}

	// Token: 0x06008EE8 RID: 36584 RVA: 0x004A6324 File Offset: 0x004A4524
	public void UpdateArmor(GStruct366 a)
	{
		this.Bool_0 = true;
		if (this.ArmorUpdates == null)
		{
			this.ArmorUpdates = new List<GStruct366>(1);
		}
		for (int i = 0; i < this.ArmorUpdates.Count; i++)
		{
			if (!(this.ArmorUpdates[i].Id != a.Id))
			{
				this.ArmorUpdates.RemoveAt(i);
				IL_5D:
				this.ArmorUpdates.Add(a);
				return;
			}
		}
		goto IL_5D;
	}

	// Token: 0x06008EE9 RID: 36585 RVA: 0x004A639C File Offset: 0x004A459C
	public void UpdateSideEffectResource(GStruct386 update)
	{
		this.Bool_0 = true;
		if (this.PoisonUpdates == null)
		{
			this.PoisonUpdates = new List<GStruct386>(1);
		}
		for (int i = 0; i < this.PoisonUpdates.Count; i++)
		{
			if (!(this.PoisonUpdates[i].Id != update.Id))
			{
				this.PoisonUpdates.RemoveAt(i);
				IL_5D:
				this.PoisonUpdates.Add(update);
				return;
			}
		}
		goto IL_5D;
	}

	// Token: 0x06008EEA RID: 36586 RVA: 0x001D7B24 File Offset: 0x001D5D24
	public void AddOperationStatus(GStruct378 operationStatus)
	{
		this.Bool_0 = true;
		if (this.OperationStatuses == null)
		{
			this.OperationStatuses = new List<GStruct378>(2);
		}
		this.OperationStatuses.Add(operationStatus);
	}

	// Token: 0x06008EEB RID: 36587 RVA: 0x001D7B4D File Offset: 0x001D5D4D
	public void AddGlobalOperation(BaseDescriptorClass descriptor)
	{
		if (descriptor == null)
		{
			return;
		}
		this.Bool_0 = true;
		if (this.GlobalOperations == null)
		{
			this.GlobalOperations = new List<BaseDescriptorClass>(2);
		}
		this.GlobalOperations.Add(descriptor);
	}

	// Token: 0x06008EEC RID: 36588 RVA: 0x004A6414 File Offset: 0x004A4614
	public static void Deserialize(IDataReader reader, ref GStruct260 selfPlayerInfo)
	{
		if (reader.ReadBool())
		{
			selfPlayerInfo.RTT = new ushort?(reader.ReadUInt16());
			selfPlayerInfo.ServerFixedUpdate = reader.ReadLimitedInt32(0, 512);
			selfPlayerInfo.ServerTime = reader.ReadLimitedInt32(0, 512);
		}
		selfPlayerInfo.ServerWorldTime = reader.ReadFloat();
		bool flag = reader.ReadBool();
		bool flag2 = reader.ReadBool();
		bool flag3 = reader.ReadBool();
		bool flag4 = reader.ReadBool();
		bool flag5 = reader.ReadBool();
		bool flag6 = reader.ReadBool();
		if (flag)
		{
			int num = reader.ReadLimitedInt32(1, 16);
			for (int i = 0; i < num; i++)
			{
				GStruct377 hitInfo = default(GStruct377);
				reader.Serialize(ref hitInfo);
				selfPlayerInfo.AddHitInfo(hitInfo);
			}
		}
		if (flag2)
		{
			int num2 = reader.ReadLimitedInt32(1, 32);
			for (int j = 0; j < num2; j++)
			{
				GStruct366 a = default(GStruct366);
				reader.Serialize(ref a);
				selfPlayerInfo.UpdateArmor(a);
			}
		}
		if (flag3)
		{
			int num3 = reader.ReadLimitedInt32(1, 16);
			for (int k = 0; k < num3; k++)
			{
				GStruct386 update = default(GStruct386);
				reader.Serialize(ref update);
				selfPlayerInfo.UpdateSideEffectResource(update);
			}
		}
		if (flag4)
		{
			int num4 = reader.ReadLimitedInt32(1, 16);
			for (int l = 0; l < num4; l++)
			{
				GStruct370 hitInfo2 = default(GStruct370);
				reader.Serialize(ref hitInfo2);
				selfPlayerInfo.method_0(hitInfo2);
			}
		}
		if (flag5)
		{
			int num5 = reader.ReadLimitedInt32(1, 32);
			for (int m = 0; m < num5; m++)
			{
				GStruct378 operationStatus = default(GStruct378);
				reader.Serialize(ref operationStatus);
				selfPlayerInfo.AddOperationStatus(operationStatus);
			}
		}
		if (flag6)
		{
			int num6 = reader.ReadLimitedInt32(1, 32);
			for (int n = 0; n < num6; n++)
			{
				int num7 = reader.ReadInt32();
				byte[] array = new byte[num7];
				reader.ReadBytes(array, 0, num7);
				BaseDescriptorClass descriptor = new EFTReaderClass(array).ReadPolymorph<BaseDescriptorClass>();
				selfPlayerInfo.AddGlobalOperation(descriptor);
			}
		}
		selfPlayerInfo.CommonPacket = reader.DeserializeCommonPacket();
		selfPlayerInfo.SyncHealthPacket = reader.DeserializeSyncHealthPacket();
		selfPlayerInfo.AcceptHitDebugDataPacket = reader.DeserializeAcceptHitDebugDataPacket();
		selfPlayerInfo.QuestConditionValueChangedPacket = reader.DeserializeConditionValueChangedPacket();
		selfPlayerInfo.AchievementConditionValueChangedPacket = reader.DeserializeConditionValueChangedPacket();
		selfPlayerInfo.PrestigeConditionValueChangedPacket = reader.DeserializeConditionValueChangedPacket();
		selfPlayerInfo.ShowStatNotificationPacket = reader.DeserializeShowStatNotificationPacket();
		selfPlayerInfo.PlayerDiedPacket = reader.DeserializePlayerDiedPacket();
		selfPlayerInfo.ClientConfirmCallbackPacket = reader.DeserializeClientConfirmCallbackPacket();
		selfPlayerInfo.WeaponOverheatPacket = reader.DeserializeWeaponOverheatPacket();
		selfPlayerInfo.ChangeSkillExperiencePacket = reader.DeserializeChangeSkillExperiencePacket();
		selfPlayerInfo.ChangeMasteringExperiencePacket = reader.DeserializeChangeMasteringLevelPacket();
		selfPlayerInfo.TradersInfoPacket = reader.DeserializeTradersInfoPacket();
		selfPlayerInfo.StringNotificationPacket = reader.DeserializeStringNotificationPacket();
		selfPlayerInfo.RadioTransmitterPacket = reader.DeserializeRadioTransmitterPacket();
		selfPlayerInfo.LighthouseTraderZoneDataPacket = reader.DeserializeLighthouseTraderZonePacket();
		selfPlayerInfo.LighthouseTraderZoneDebugToolPacket = reader.DeserializeighthouseTraderZoneDebugToolPacket();
		selfPlayerInfo.InteractWithBtrPacket = reader.DeserializeInteractWithBtrPacket();
		selfPlayerInfo.InteractWithTripwirePacket = reader.DeserializeInteractWithTripwirePacket();
		reader.Serialize(ref selfPlayerInfo.TalkDetected);
		if (reader.ReadBool())
		{
			selfPlayerInfo.CriticalPacketsProcessed = reader.ReadLimitedInt32(0, 7);
			return;
		}
		selfPlayerInfo.CriticalPacketsProcessed = reader.ReadLimitedInt32(0, 2047);
	}

	// Token: 0x04007675 RID: 30325
	public const int PROCESSED_CRITICAL_PACKETS_COMMON_MAX_COUNT = 7;

	// Token: 0x04007676 RID: 30326
	[NonSerialized]
	public const int Int_0 = 2047;

	// Token: 0x04007677 RID: 30327
	[NonSerialized]
	public const int Int_1 = 32;

	// Token: 0x04007678 RID: 30328
	[NonSerialized]
	public const int Int_2 = 32;

	// Token: 0x04007679 RID: 30329
	[NonSerialized]
	public const int Int_3 = 16;

	// Token: 0x0400767A RID: 30330
	[NonSerialized]
	public const int Int_4 = 512;

	// Token: 0x0400767B RID: 30331
	[NonSerialized]
	public const int Int_5 = 32;

	// Token: 0x0400767C RID: 30332
	public ushort? RTT;

	// Token: 0x0400767D RID: 30333
	public int ServerFixedUpdate;

	// Token: 0x0400767E RID: 30334
	public int ServerTime;

	// Token: 0x0400767F RID: 30335
	public float ServerWorldTime;

	// Token: 0x04007680 RID: 30336
	public List<GStruct377> HitInfos;

	// Token: 0x04007681 RID: 30337
	public List<GStruct370> DetailedHitInfo;

	// Token: 0x04007682 RID: 30338
	public List<GStruct366> ArmorUpdates;

	// Token: 0x04007683 RID: 30339
	public List<GStruct386> PoisonUpdates;

	// Token: 0x04007684 RID: 30340
	public List<GStruct378> OperationStatuses;

	// Token: 0x04007685 RID: 30341
	public List<BaseDescriptorClass> GlobalOperations;

	// Token: 0x04007686 RID: 30342
	public GClass2244 CommonPacket;

	// Token: 0x04007687 RID: 30343
	public NetworkHealthSyncPacketStruct? SyncHealthPacket;

	// Token: 0x04007688 RID: 30344
	public GStruct269? AcceptHitDebugDataPacket;

	// Token: 0x04007689 RID: 30345
	public GStruct270? QuestConditionValueChangedPacket;

	// Token: 0x0400768A RID: 30346
	public GStruct270? AchievementConditionValueChangedPacket;

	// Token: 0x0400768B RID: 30347
	public GStruct270? PrestigeConditionValueChangedPacket;

	// Token: 0x0400768C RID: 30348
	public GStruct275? ShowStatNotificationPacket;

	// Token: 0x0400768D RID: 30349
	public GStruct276? PlayerDiedPacket;

	// Token: 0x0400768E RID: 30350
	public GStruct277? ClientConfirmCallbackPacket;

	// Token: 0x0400768F RID: 30351
	public GStruct278? WeaponOverheatPacket;

	// Token: 0x04007690 RID: 30352
	public GStruct261? ChangeSkillExperiencePacket;

	// Token: 0x04007691 RID: 30353
	public GStruct262? ChangeMasteringExperiencePacket;

	// Token: 0x04007692 RID: 30354
	public GStruct264? TradersInfoPacket;

	// Token: 0x04007693 RID: 30355
	public GStruct265? StringNotificationPacket;

	// Token: 0x04007694 RID: 30356
	public GStruct266? RadioTransmitterPacket;

	// Token: 0x04007695 RID: 30357
	public GStruct179? LighthouseTraderZoneDataPacket;

	// Token: 0x04007696 RID: 30358
	public GStruct267? LighthouseTraderZoneDebugToolPacket;

	// Token: 0x04007697 RID: 30359
	public PlayerInteractPacket? InteractWithBtrPacket;

	// Token: 0x04007698 RID: 30360
	public GStruct216? InteractWithTripwirePacket;

	// Token: 0x04007699 RID: 30361
	public bool TalkDetected;

	// Token: 0x0400769A RID: 30362
	public int CriticalPacketsProcessed;

	// Token: 0x0400769B RID: 30363
	[NonSerialized]
	public bool Bool_0;
}
