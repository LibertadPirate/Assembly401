using System;
using System.Collections.Generic;
using System.Linq;
using EFT;
using EFT.NetworkPackets;
using UnityEngine;

// Token: 0x020010B7 RID: 4279
public struct GStruct210
{
	// Token: 0x17001470 RID: 5232
	// (get) Token: 0x06008601 RID: 34305 RVA: 0x0048ACCC File Offset: 0x00488ECC
	public bool HasImportantData
	{
		get
		{
			return this.MovementInfoPacket.HasImportantData || this.HandsChangePacket.OperationType != GStruct234.EOperationType.None || (this.InventoryCommandPackets != null && this.InventoryCommandPackets.Count > 0) || this.HasCommandsForHands || this.PhraseCommandPacket.HasPhrase || this.CancelApplyingItemPacket != null || this.StopSearchContentPacket != null || this.CutsceneEndedPacket != null || this.DevelopHealPacket != null || this.DevelopTeleportPacket != null || this.DevelopSetDamageCoeffPacket != null || this.DevelopContainerHidePacket != null || this.DevelopSetBufferZoneAccess != null || this.DevelopResetBufferZoneUsageTime != null || this.DevelopEnableServerHitDebuggingPacket != null || this.DevelopKillMePacket != null || this.DevelopSpawnAI != null || this.DevelopStartEvent != null || this.DevelopKillAllAIs != null || this.DevelopUnlockAllDoors != null || this.DevelopSnapshotAllPlayers != null || this.DevelopAirdrop != null || this.DevelopResetDiscardLimits != null || this.DevelopSetEncodedRadioTransmitter != null || this.DevelopSetActiveLighthouseTraderZoneDebug != null || this.SyncSkills || this.HelmetLightPacket != null || this.IsVoiceMuffled != null || this.IsUnderRoof != null;
		}
	}

	// Token: 0x06008602 RID: 34306 RVA: 0x0048AE88 File Offset: 0x00489088
	public static void SerializeDiffUsing(GInterface131 writer, ref GStruct210 current, GStruct210 prevFrame)
	{
		writer.Write(current.ClientTime);
		writer.Write(current.HasCriticalData);
		writer.Write(current.RTT != null);
		if (current.RTT != null)
		{
			writer.Write(current.RTT.Value);
		}
		writer.Write(current.SyncSkills);
		writer.Write(current.IsVoiceMuffled != null);
		if (current.IsVoiceMuffled != null)
		{
			writer.Write(current.IsVoiceMuffled.Value);
		}
		writer.Write(current.IsUnderRoof != null);
		if (current.IsUnderRoof != null)
		{
			writer.Write(current.IsUnderRoof.Value);
		}
		writer.Write(current.IsExtraPrecisionMovement);
		if (current.IsExtraPrecisionMovement)
		{
			current.DeltaTimeFromLastCriticalPacket = GStruct210.FloatQuantizerStruct_1.Write(writer, current.DeltaTimeFromLastCriticalPacket);
		}
		else
		{
			current.DeltaTimeFromLastCriticalPacket = GStruct210.FloatQuantizerStruct.Write(writer, current.DeltaTimeFromLastCriticalPacket);
		}
		MovementInfoPacketStruct.SerializeDiffUsing(writer, ref current.MovementInfoPacket, prevFrame.MovementInfoPacket, current.IsExtraPrecisionMovement);
		GStruct234.Serialize(writer, ref current.HandsChangePacket, prevFrame.HandsChangePacket);
		int num = (current.InventoryCommandPackets != null) ? current.InventoryCommandPackets.Count : 0;
		writer.WriteBits((uint)num, 8);
		for (int i = 0; i < num; i++)
		{
			current.InventoryCommandPackets[i].Serialize(writer);
		}
		bool hasCommandsForHands = current.HasCommandsForHands;
		writer.Write(hasCommandsForHands);
		if (hasCommandsForHands)
		{
			writer.Serialize<EHandsTypePacket>(ref current.HandsTypePacket);
			if (current.HandsTypePacket == EHandsTypePacket.Firearm)
			{
				GStruct243.SerializeDiffUsing(writer, current.FirearmPacket, prevFrame.FirearmPacket);
			}
			else if (current.HandsTypePacket == EHandsTypePacket.Grenade)
			{
				writer.Serialize(ref current.GrenadePacket);
			}
			else if (current.HandsTypePacket == EHandsTypePacket.Knife)
			{
				writer.Serialize(ref current.KnifePacket);
			}
			else if (current.HandsTypePacket == EHandsTypePacket.EmptyHand)
			{
				writer.Serialize(ref current.EmptyHandPacket);
			}
			else if (current.HandsTypePacket == EHandsTypePacket.UsableItem)
			{
				writer.Serialize(ref current.UsableItemPacket);
			}
		}
		writer.Serialize(ref current.PhraseCommandPacket);
		writer.Serialize<Player.EVoipState>(ref current.VoipState);
		writer.Serialize(ref current.IsTalked);
		GStruct268.SerializeDiffUsing(writer, ref current.ViewPacket);
		bool flag = current.CancelApplyingItemPacket != null || current.StopSearchContentPacket != null || current.HelmetLightPacket != null;
		writer.Write(flag);
		if (flag)
		{
			writer.SerializePacket(ref current.CancelApplyingItemPacket);
			writer.SerializePacket(ref current.StopSearchContentPacket);
			writer.SerializePacket(ref current.HelmetLightPacket);
		}
		flag = (current.CutsceneEndedPacket != null);
		writer.Write(flag);
		if (flag)
		{
			writer.SerializePacket(ref current.CutsceneEndedPacket);
		}
		flag = (current.LootRayInfo != null);
		writer.Write(flag);
		if (flag)
		{
			writer.SerializePacket(ref current.LootRayInfo);
		}
		current.TripwireSoundInteractionPacket.Serialize(writer);
		flag = (current.DevelopHealPacket != null || current.DevelopTeleportPacket != null || current.DevelopSetDamageCoeffPacket != null || current.DevelopContainerHidePacket != null || current.DevelopEnableServerHitDebuggingPacket != null || current.DevelopKillAllAIs != null || current.DevelopSpawnAI != null || current.DevelopStartEvent != null || current.DevelopKillMePacket != null || current.DevelopUnlockAllDoors != null || current.DevelopSnapshotAllPlayers != null || current.DevelopAirdrop != null || current.DevelopResetDiscardLimits != null || current.DevelopSetBufferZoneAccess != null || current.DevelopResetBufferZoneUsageTime != null || current.DevelopSetEncodedRadioTransmitter != null || current.DevelopSetActiveLighthouseTraderZoneDebug != null || current.DevelopLighthouseKeeperServicesDebug != null || current.DevelopBtrSupportServiceDebug != null);
		writer.Write(flag);
		if (flag)
		{
			writer.SerializePacket(ref current.DevelopHealPacket);
			writer.SerializePacket(ref current.DevelopTeleportPacket);
			writer.SerializePacket(ref current.DevelopSetDamageCoeffPacket);
			writer.SerializePacket(ref current.DevelopContainerHidePacket);
			writer.SerializePacket(ref current.DevelopEnableServerHitDebuggingPacket);
			writer.SerializePacket(ref current.DevelopKillMePacket);
			writer.SerializePacket(ref current.DevelopKillAllAIs);
			writer.SerializePacket(ref current.DevelopSpawnAI);
			writer.SerializePacket(ref current.DevelopStartEvent);
			writer.SerializePacket(ref current.DevelopUnlockAllDoors);
			writer.SerializePacket(ref current.DevelopSnapshotAllPlayers);
			writer.SerializePacket(ref current.DevelopResetDiscardLimits);
			writer.SerializePacket(ref current.DevelopSetEncodedRadioTransmitter);
			writer.SerializePacket(ref current.DevelopSetActiveLighthouseTraderZoneDebug);
			writer.SerializePacket(ref current.DevelopAirdrop);
			writer.SerializePacket(ref current.DevelopSetBufferZoneAccess);
			writer.SerializePacket(ref current.DevelopResetBufferZoneUsageTime);
			writer.SerializePacket(ref current.DevelopLighthouseKeeperServicesDebug);
			writer.SerializePacket(ref current.DevelopBtrSupportServiceDebug);
		}
	}

	// Token: 0x06008603 RID: 34307 RVA: 0x0048B368 File Offset: 0x00489568
	public static bool DeserializeDiffUsing(IDataReader reader, ref GStruct210 current, GStruct210 prevFrame)
	{
		current.ClientTime = reader.ReadFloat();
		current.HasCriticalData = reader.ReadBool();
		if (reader.ReadBool())
		{
			current.RTT = new ushort?(reader.ReadUInt16());
		}
		current.SyncSkills = reader.ReadBool();
		if (reader.ReadBool())
		{
			current.IsVoiceMuffled = new bool?(reader.ReadBool());
		}
		if (reader.ReadBool())
		{
			current.IsUnderRoof = new bool?(reader.ReadBool());
		}
		current.IsExtraPrecisionMovement = reader.ReadBool();
		if (current.IsExtraPrecisionMovement)
		{
			GStruct210.FloatQuantizerStruct_1.Read(reader, out current.DeltaTimeFromLastCriticalPacket);
		}
		else
		{
			GStruct210.FloatQuantizerStruct.Read(reader, out current.DeltaTimeFromLastCriticalPacket);
		}
		MovementInfoPacketStruct.DeserializeDiffUsing(reader, ref current.MovementInfoPacket, prevFrame.MovementInfoPacket, current.IsExtraPrecisionMovement);
		GStruct234.Serialize(reader, ref current.HandsChangePacket, prevFrame.HandsChangePacket);
		int num = (int)reader.ReadBits(8);
		if (num > 0)
		{
			current.InventoryCommandPackets = new List<GStruct252>(num + 1);
			for (int i = 0; i < num; i++)
			{
				GStruct252 item = default(GStruct252);
				item.Deserialize(reader);
				current.InventoryCommandPackets.Add(item);
			}
		}
		if (reader.ReadBool())
		{
			reader.Serialize<EHandsTypePacket>(ref current.HandsTypePacket);
			if (current.HandsTypePacket == EHandsTypePacket.Firearm)
			{
				GStruct243.DeserializeDiffUsing(reader, ref current.FirearmPacket, prevFrame.FirearmPacket);
			}
			else if (current.HandsTypePacket == EHandsTypePacket.Grenade)
			{
				reader.Serialize(ref current.GrenadePacket);
			}
			else if (current.HandsTypePacket == EHandsTypePacket.Knife)
			{
				reader.Serialize(ref current.KnifePacket);
			}
			else if (current.HandsTypePacket == EHandsTypePacket.EmptyHand)
			{
				reader.Serialize(ref current.EmptyHandPacket);
			}
			else if (current.HandsTypePacket == EHandsTypePacket.UsableItem)
			{
				reader.Serialize(ref current.UsableItemPacket);
			}
		}
		reader.Serialize(ref current.PhraseCommandPacket);
		reader.Serialize<Player.EVoipState>(ref current.VoipState);
		reader.Serialize(ref current.IsTalked);
		GStruct268.DeserializeDiffUsing(reader, ref current.ViewPacket);
		if (reader.ReadBool())
		{
			reader.DeserializePacket(ref current.CancelApplyingItemPacket);
			reader.DeserializePacket(ref current.StopSearchContentPacket);
			reader.DeserializePacket(ref current.HelmetLightPacket);
		}
		if (reader.ReadBool())
		{
			reader.DeserializePacket(ref current.DevelopHealPacket);
			reader.DeserializePacket(ref current.DevelopTeleportPacket);
			reader.DeserializePacket(ref current.DevelopContainerHidePacket);
			reader.DeserializePacket(ref current.DevelopEnableServerHitDebuggingPacket);
			reader.DeserializePacket(ref current.DevelopKillMePacket);
			reader.DeserializePacket(ref current.DevelopKillAllAIs);
			reader.DeserializePacket(ref current.DevelopSpawnAI);
			reader.DeserializePacket(ref current.DevelopStartEvent);
			reader.DeserializePacket(ref current.DevelopUnlockAllDoors);
			reader.DeserializePacket(ref current.DevelopSnapshotAllPlayers);
			reader.DeserializePacket(ref current.DevelopResetDiscardLimits);
			reader.DeserializePacket(ref current.DevelopSetEncodedRadioTransmitter);
			reader.DeserializePacket(ref current.DevelopSetActiveLighthouseTraderZoneDebug);
			reader.DeserializePacket(ref current.DevelopAirdrop);
			reader.DeserializePacket(ref current.DevelopSetBufferZoneAccess);
			reader.DeserializePacket(ref current.DevelopResetBufferZoneUsageTime);
			reader.DeserializePacket(ref current.DevelopLighthouseKeeperServicesDebug);
			reader.DeserializePacket(ref current.DevelopBtrSupportServiceDebug);
		}
		return true;
	}

	// Token: 0x06008604 RID: 34308 RVA: 0x001D13AD File Offset: 0x001CF5AD
	public void Set(MovementInfoPacketStruct movementInfoPacket)
	{
		this.MovementInfoPacket = movementInfoPacket;
	}

	// Token: 0x06008605 RID: 34309 RVA: 0x001D13B6 File Offset: 0x001CF5B6
	public void AddInventoryCommand(GStruct252 inventoryCommandPacket)
	{
		if (this.InventoryCommandPackets == null)
		{
			this.InventoryCommandPackets = new List<GStruct252>(3);
		}
		this.InventoryCommandPackets.Add(inventoryCommandPacket);
	}

	// Token: 0x06008606 RID: 34310 RVA: 0x0048B658 File Offset: 0x00489858
	public void AddInventoryCommand(GStruct252 inventoryCommandPacket, Vector3 origin, Vector3 direction)
	{
		this.AddInventoryCommand(inventoryCommandPacket);
		if (this.LootRayInfo == null)
		{
			this.LootRayInfo = new GStruct185?(new GStruct185
			{
				origin = origin,
				direction = direction
			});
		}
	}

	// Token: 0x06008607 RID: 34311 RVA: 0x0048B6A0 File Offset: 0x004898A0
	public void AddInventoryCommand(Vector3 origin, Vector3 direction)
	{
		if (this.LootRayInfo == null)
		{
			this.LootRayInfo = new GStruct185?(new GStruct185
			{
				origin = origin,
				direction = direction
			});
		}
	}

	// Token: 0x06008608 RID: 34312 RVA: 0x001D13D8 File Offset: 0x001CF5D8
	public void Set(GStruct243 firearmPacket)
	{
		if (this.HandsTypePacket != EHandsTypePacket.None && this.HandsTypePacket != EHandsTypePacket.Firearm)
		{
			Debug.LogErrorFormat("Expected None or FirearmPacket, actual == {0}", new object[]
			{
				this.HandsTypePacket
			});
		}
		this.HandsTypePacket = EHandsTypePacket.Firearm;
		this.FirearmPacket = firearmPacket;
	}

	// Token: 0x06008609 RID: 34313 RVA: 0x001D1417 File Offset: 0x001CF617
	public void Set(GrenadePacketStruct grenadePacket)
	{
		if (this.HandsTypePacket != EHandsTypePacket.None && this.HandsTypePacket != EHandsTypePacket.Grenade)
		{
			Debug.LogErrorFormat("Expected None or Grenade, actual == {0}", new object[]
			{
				this.HandsTypePacket
			});
		}
		this.HandsTypePacket = EHandsTypePacket.Grenade;
		this.GrenadePacket = grenadePacket;
	}

	// Token: 0x0600860A RID: 34314 RVA: 0x001D1456 File Offset: 0x001CF656
	public void Set(GStruct380 knifePacket)
	{
		if (this.HandsTypePacket != EHandsTypePacket.None && this.HandsTypePacket != EHandsTypePacket.Knife)
		{
			Debug.LogErrorFormat("Expected None or Knife, actual == {0}", new object[]
			{
				this.HandsTypePacket
			});
		}
		this.HandsTypePacket = EHandsTypePacket.Knife;
		this.KnifePacket = knifePacket;
	}

	// Token: 0x0600860B RID: 34315 RVA: 0x001D1495 File Offset: 0x001CF695
	public void Set(GStruct371 emptyHandPacket)
	{
		if (this.HandsTypePacket != EHandsTypePacket.None && this.HandsTypePacket != EHandsTypePacket.EmptyHand)
		{
			Debug.LogErrorFormat("Expected None or EmptyHand, actual == {0}", new object[]
			{
				this.HandsTypePacket
			});
		}
		this.HandsTypePacket = EHandsTypePacket.EmptyHand;
		this.EmptyHandPacket = emptyHandPacket;
	}

	// Token: 0x0600860C RID: 34316 RVA: 0x001D14D4 File Offset: 0x001CF6D4
	public void Set(GStruct391 usableItemPacket)
	{
		if (this.HandsTypePacket != EHandsTypePacket.None && this.HandsTypePacket != EHandsTypePacket.UsableItem)
		{
			Debug.LogErrorFormat("Expected None or UsableItem, actual == {0}", new object[]
			{
				this.HandsTypePacket
			});
		}
		this.HandsTypePacket = EHandsTypePacket.UsableItem;
		this.UsableItemPacket = usableItemPacket;
	}

	// Token: 0x0600860D RID: 34317 RVA: 0x001D1513 File Offset: 0x001CF713
	public void Set(GStruct234 handsChangePacket)
	{
		this.HandsChangePacket = handsChangePacket;
	}

	// Token: 0x0600860E RID: 34318 RVA: 0x0048B6E0 File Offset: 0x004898E0
	public void SetPhraseCommand(EPhraseTrigger phraseCommand, int netPhraseId)
	{
		if (NetworkPlayer.LocalPhrases.Contains(phraseCommand))
		{
			return;
		}
		this.PhraseCommandPacket = new GStruct383
		{
			HasPhrase = true,
			PhraseCommand = phraseCommand,
			PhraseId = netPhraseId
		};
	}

	// Token: 0x17001471 RID: 5233
	// (get) Token: 0x0600860F RID: 34319 RVA: 0x0048B724 File Offset: 0x00489924
	public bool HasCommandsForHands
	{
		get
		{
			switch (this.HandsTypePacket)
			{
			case EHandsTypePacket.None:
				return false;
			case EHandsTypePacket.Firearm:
				return this.FirearmPacket.Boolean_0;
			case EHandsTypePacket.Grenade:
				return this.GrenadePacket.HasCommandsForHands;
			case EHandsTypePacket.Knife:
				return this.KnifePacket.HasCommandsForHands;
			case EHandsTypePacket.EmptyHand:
				return this.EmptyHandPacket.HasCommandsForHands;
			case EHandsTypePacket.UsableItem:
				return this.UsableItemPacket.HasCommandsForHands;
			default:
				return false;
			}
		}
	}

	// Token: 0x06008610 RID: 34320 RVA: 0x0048B798 File Offset: 0x00489998
	public void ClearNonStaticData()
	{
		MovementInfoPacketStruct movementInfoPacket = GStruct210.DEFAULT_CLIENT2_SERVER_PACKET.MovementInfoPacket;
		movementInfoPacket.EPlayerState = this.MovementInfoPacket.EPlayerState;
		movementInfoPacket.AnimatorStateIndex = this.MovementInfoPacket.AnimatorStateIndex;
		movementInfoPacket.PoseLevel = this.MovementInfoPacket.PoseLevel;
		movementInfoPacket.CharacterMovementSpeed = this.MovementInfoPacket.CharacterMovementSpeed;
		movementInfoPacket.Tilt = this.MovementInfoPacket.Tilt;
		movementInfoPacket.Step = this.MovementInfoPacket.Step;
		movementInfoPacket.BlindFire = this.MovementInfoPacket.BlindFire;
		movementInfoPacket.HeadRotation = this.MovementInfoPacket.HeadRotation;
		movementInfoPacket.Stamina = this.MovementInfoPacket.Stamina;
		movementInfoPacket.DiscreteDirection = this.MovementInfoPacket.DiscreteDirection;
		this.SyncSkills = false;
		this.MovementInfoPacket = movementInfoPacket;
		this.HandsChangePacket = GStruct210.DEFAULT_CLIENT2_SERVER_PACKET.HandsChangePacket;
		this.InventoryCommandPackets = GStruct210.DEFAULT_CLIENT2_SERVER_PACKET.InventoryCommandPackets;
		this.HandsTypePacket = GStruct210.DEFAULT_CLIENT2_SERVER_PACKET.HandsTypePacket;
		this.FirearmPacket = GStruct210.DEFAULT_CLIENT2_SERVER_PACKET.FirearmPacket;
		this.GrenadePacket = GStruct210.DEFAULT_CLIENT2_SERVER_PACKET.GrenadePacket;
		this.KnifePacket = GStruct210.DEFAULT_CLIENT2_SERVER_PACKET.KnifePacket;
		this.PhraseCommandPacket = GStruct210.DEFAULT_CLIENT2_SERVER_PACKET.PhraseCommandPacket;
		this.EmptyHandPacket = GStruct210.DEFAULT_CLIENT2_SERVER_PACKET.EmptyHandPacket;
		this.UsableItemPacket = GStruct210.DEFAULT_CLIENT2_SERVER_PACKET.UsableItemPacket;
		this.CancelApplyingItemPacket = null;
		this.StopSearchContentPacket = null;
		this.CutsceneEndedPacket = null;
		this.LootRayInfo = null;
		this.HelmetLightPacket = null;
		this.DevelopTeleportPacket = null;
		this.DevelopKillAllAIs = null;
		this.DevelopSpawnAI = null;
		this.DevelopStartEvent = null;
		this.DevelopSetDamageCoeffPacket = null;
		this.DevelopContainerHidePacket = null;
		this.DevelopEnableServerHitDebuggingPacket = null;
		this.DevelopKillMePacket = null;
		this.DevelopUnlockAllDoors = null;
		this.DevelopSnapshotAllPlayers = null;
		this.DevelopResetDiscardLimits = null;
		this.DevelopSetEncodedRadioTransmitter = null;
		this.DevelopSetActiveLighthouseTraderZoneDebug = null;
		this.DevelopAirdrop = null;
		this.DevelopSetBufferZoneAccess = null;
		this.DevelopResetBufferZoneUsageTime = null;
	}

	// Token: 0x04006F88 RID: 28552
	public const int INVENTORY_COMMANDS_BITS_COUNT = 8;

	// Token: 0x04006F89 RID: 28553
	public const int MAX_NON_CRITICAL_PACKETS_IN_ROW = 5;

	// Token: 0x04006F8A RID: 28554
	public const int MAX_FRAMES_BETWEEN_CRITICAL_PACKETS = 6;

	// Token: 0x04006F8B RID: 28555
	public const int MAX_PACKETS_QUEUE = 127;

	// Token: 0x04006F8C RID: 28556
	[NonSerialized]
	public const int Int_0 = 3;

	// Token: 0x04006F8D RID: 28557
	public static GStruct210 DEFAULT_CLIENT2_SERVER_PACKET = new GStruct210
	{
		FrameId = 0UL
	};

	// Token: 0x04006F8E RID: 28558
	[NonSerialized]
	public const int Int_1 = 120;

	// Token: 0x04006F8F RID: 28559
	public const float LOWEST_USUAL_DELTA_TIME = 0.008333334f;

	// Token: 0x04006F90 RID: 28560
	[NonSerialized]
	public const float Float_0 = 0.00048828125f;

	// Token: 0x04006F91 RID: 28561
	[NonSerialized]
	public const float Float_1 = 0.1f;

	// Token: 0x04006F92 RID: 28562
	[NonSerialized]
	public static FloatQuantizerStruct FloatQuantizerStruct = new FloatQuantizerStruct(0f, 6f, 0.00048828125f, true);

	// Token: 0x04006F93 RID: 28563
	[NonSerialized]
	public static FloatQuantizerStruct FloatQuantizerStruct_1 = new FloatQuantizerStruct(0f, 6f, 4.8828126E-05f, true);

	// Token: 0x04006F94 RID: 28564
	public bool HasCriticalData;

	// Token: 0x04006F95 RID: 28565
	public ushort? RTT;

	// Token: 0x04006F96 RID: 28566
	public bool IsExtraPrecisionMovement;

	// Token: 0x04006F97 RID: 28567
	public float TempDeltaTime;

	// Token: 0x04006F98 RID: 28568
	public float ClientTime;

	// Token: 0x04006F99 RID: 28569
	public float DeltaTimeFromLastCriticalPacket;

	// Token: 0x04006F9A RID: 28570
	public bool SyncSkills;

	// Token: 0x04006F9B RID: 28571
	public MovementInfoPacketStruct MovementInfoPacket;

	// Token: 0x04006F9C RID: 28572
	public GStruct234 HandsChangePacket;

	// Token: 0x04006F9D RID: 28573
	public List<GStruct252> InventoryCommandPackets;

	// Token: 0x04006F9E RID: 28574
	public GStruct185? LootRayInfo;

	// Token: 0x04006F9F RID: 28575
	public EHandsTypePacket HandsTypePacket;

	// Token: 0x04006FA0 RID: 28576
	public GStruct243 FirearmPacket;

	// Token: 0x04006FA1 RID: 28577
	public GrenadePacketStruct GrenadePacket;

	// Token: 0x04006FA2 RID: 28578
	public GStruct380 KnifePacket;

	// Token: 0x04006FA3 RID: 28579
	public GStruct383 PhraseCommandPacket;

	// Token: 0x04006FA4 RID: 28580
	public GStruct371 EmptyHandPacket;

	// Token: 0x04006FA5 RID: 28581
	public GStruct391 UsableItemPacket;

	// Token: 0x04006FA6 RID: 28582
	public GStruct229 TripwireSoundInteractionPacket;

	// Token: 0x04006FA7 RID: 28583
	public Player.EVoipState VoipState;

	// Token: 0x04006FA8 RID: 28584
	public bool IsTalked;

	// Token: 0x04006FA9 RID: 28585
	public bool? IsVoiceMuffled;

	// Token: 0x04006FAA RID: 28586
	public bool? IsUnderRoof;

	// Token: 0x04006FAB RID: 28587
	public GStruct268 ViewPacket;

	// Token: 0x04006FAC RID: 28588
	public GStruct184? CancelApplyingItemPacket;

	// Token: 0x04006FAD RID: 28589
	public GStruct183? StopSearchContentPacket;

	// Token: 0x04006FAE RID: 28590
	public GStruct186? CutsceneEndedPacket;

	// Token: 0x04006FAF RID: 28591
	public GStruct237? HelmetLightPacket;

	// Token: 0x04006FB0 RID: 28592
	public GStruct187? DevelopHealPacket;

	// Token: 0x04006FB1 RID: 28593
	public GStruct188? DevelopTeleportPacket;

	// Token: 0x04006FB2 RID: 28594
	public GStruct189? DevelopSetDamageCoeffPacket;

	// Token: 0x04006FB3 RID: 28595
	public GStruct192? DevelopContainerHidePacket;

	// Token: 0x04006FB4 RID: 28596
	public GStruct193? DevelopEnableServerHitDebuggingPacket;

	// Token: 0x04006FB5 RID: 28597
	public GStruct200? DevelopKillMePacket;

	// Token: 0x04006FB6 RID: 28598
	public GStruct194? DevelopKillAllAIs;

	// Token: 0x04006FB7 RID: 28599
	public GStruct195? DevelopSpawnAI;

	// Token: 0x04006FB8 RID: 28600
	public GStruct196? DevelopStartEvent;

	// Token: 0x04006FB9 RID: 28601
	public GStruct198? DevelopSnapshotAllPlayers;

	// Token: 0x04006FBA RID: 28602
	public GStruct199? DevelopAirdrop;

	// Token: 0x04006FBB RID: 28603
	public GStruct197? DevelopUnlockAllDoors;

	// Token: 0x04006FBC RID: 28604
	public GStruct201? DevelopResetDiscardLimits;

	// Token: 0x04006FBD RID: 28605
	public GStruct203? DevelopResetBufferZoneUsageTime;

	// Token: 0x04006FBE RID: 28606
	public GStruct202? DevelopSetBufferZoneAccess;

	// Token: 0x04006FBF RID: 28607
	public GStruct204? DevelopSetEncodedRadioTransmitter;

	// Token: 0x04006FC0 RID: 28608
	public GStruct205? DevelopSetActiveLighthouseTraderZoneDebug;

	// Token: 0x04006FC1 RID: 28609
	public GStruct190? DevelopLighthouseKeeperServicesDebug;

	// Token: 0x04006FC2 RID: 28610
	public GStruct191? DevelopBtrSupportServiceDebug;

	// Token: 0x04006FC3 RID: 28611
	public GStruct206 PacketAuxiliaryData;

	// Token: 0x04006FC4 RID: 28612
	public ulong FrameId;

	// Token: 0x04006FC5 RID: 28613
	[NonSerialized]
	public const int Int_2 = 15;
}
