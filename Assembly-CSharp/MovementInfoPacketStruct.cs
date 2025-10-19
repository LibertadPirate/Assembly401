using System;
using BitPacking;
using UnityEngine;

// Token: 0x020010DC RID: 4316
public struct MovementInfoPacketStruct
{
	// Token: 0x1700148B RID: 5259
	// (get) Token: 0x060086A3 RID: 34467 RVA: 0x001D1720 File Offset: 0x001CF920
	public static GClass1378 USUAL_POSITION_QUANTIZER
	{
		get
		{
			return GClass1803.UsualPositionQuantizer;
		}
	}

	// Token: 0x1700148C RID: 5260
	// (get) Token: 0x060086A4 RID: 34468 RVA: 0x001D1727 File Offset: 0x001CF927
	public static GClass1378 PRECISE_POSITION_QUANTIZER
	{
		get
		{
			return GClass1803.PrecisePositionQuantizer;
		}
	}

	// Token: 0x1700148D RID: 5261
	// (get) Token: 0x060086A5 RID: 34469 RVA: 0x0048C35C File Offset: 0x0048A55C
	public bool HasImportantData
	{
		get
		{
			return this.InteractWithDoorPacket.HasInteraction || this.InteractWithBtrPacket.HasInteraction || this.InteractWithTripwirePacket.HasInteraction || this.InteractWithTransitPacket.hasInteraction || this.InteractWithEventObjectPacket.hasInteraction || this.LootInteractionPacket.Interact || this.StationaryWeaponPacket.HasInteraction || !string.IsNullOrEmpty(this.PlantItemPacket.ItemId) || this.SyncPositionApplied || Mathf.Abs(this.Tilt) > 0f || this.Step != 0 || this.BlindFire != 0;
		}
	}

	// Token: 0x060086A6 RID: 34470 RVA: 0x0048C408 File Offset: 0x0048A608
	public void ClearCommandRelatedData()
	{
		this.SyncPositionApplied = false;
		this.InteractWithDoorPacket = default(GStruct215);
		this.InteractWithBtrPacket = default(PlayerInteractPacket);
		this.InteractWithTripwirePacket = default(GStruct216);
		this.InteractWithTransitPacket = default(TransitInteractionPacketStruct);
		this.InteractWithEventObjectPacket = default(InteractPacketStruct);
		this.LootInteractionPacket = default(GStruct228);
		this.StationaryWeaponPacket = default(StationaryPacketStruct);
		this.PlantItemPacket = default(GStruct221);
	}

	// Token: 0x060086A7 RID: 34471 RVA: 0x001D172E File Offset: 0x001CF92E
	public override string ToString()
	{
		return string.Format(string.Format("TransformPosition: EPlayerState: {0}, PoseLevel: {1}, CharacterMovementSpeed: {2}", this.EPlayerState, this.PoseLevel, this.CharacterMovementSpeed), Array.Empty<object>());
	}

	// Token: 0x060086A8 RID: 34472 RVA: 0x0048C47C File Offset: 0x0048A67C
	public MovementInfoPacketStruct(EPlayerState ePlayerState, int animatorStateIndex, float poseLevel, float characterMovementSpeed, float tilt, int step, int blindFire, GStruct215 interactWithDoorPacket, PlayerInteractPacket interactWithBtrPacket, GStruct216 interactWithTripwirePacket, TransitInteractionPacketStruct interactWithTransitPacket, InteractPacketStruct interactWithEventObjectPacket, GStruct228 lootInteractionPacket, StationaryPacketStruct stationaryWeaponPacket, GStruct221 plantItemPacket, bool softSurface, bool leftStance, Vector3 headRotation, BasePhysicalClass.PhysicalStateStruct stamina, bool syncPositionApplied, int discreteMovementDirection, bool isGrounded, Vector3 surfaceNormal, Vector3 playerSurfaceUpAlignNormal, bool autoVaultingSettingEnable, GStruct223 vaultingPacket, GStruct225 interactionPacket, GStruct226 inventoryInteractionPacket, MountingPacketStruct mountingPacket, GStruct224 leftHandPacket)
	{
		this = default(MovementInfoPacketStruct);
		this.EPlayerState = ePlayerState;
		this.AnimatorStateIndex = animatorStateIndex;
		this.PoseLevel = poseLevel;
		this.CharacterMovementSpeed = characterMovementSpeed;
		this.Tilt = tilt;
		this.Step = step;
		this.BlindFire = blindFire;
		this.InteractWithDoorPacket = interactWithDoorPacket;
		this.InteractWithBtrPacket = interactWithBtrPacket;
		this.InteractWithTripwirePacket = interactWithTripwirePacket;
		this.InteractWithTransitPacket = interactWithTransitPacket;
		this.InteractWithEventObjectPacket = interactWithEventObjectPacket;
		this.LootInteractionPacket = lootInteractionPacket;
		this.StationaryWeaponPacket = stationaryWeaponPacket;
		this.PlantItemPacket = plantItemPacket;
		this.SoftSurface = softSurface;
		this.LeftStance = leftStance;
		this.HeadRotation = headRotation;
		this.Stamina = stamina;
		this.SyncPositionApplied = syncPositionApplied;
		this.DiscreteDirection = discreteMovementDirection;
		this.IsGrounded = isGrounded;
		this.SurfaceNormal = surfaceNormal;
		this.PlayerSurfaceUpAlignNormal = playerSurfaceUpAlignNormal;
		this.VaultingPacket = vaultingPacket;
		this.InteractionPacket = interactionPacket;
		this.InventoryInteractionPacket = inventoryInteractionPacket;
		this.MountingPacket = mountingPacket;
		this.LeftHandPacket = leftHandPacket;
	}

	// Token: 0x060086A9 RID: 34473 RVA: 0x0048C578 File Offset: 0x0048A778
	public static void SerializeDiffUsing(GInterface131 writer, ref MovementInfoPacketStruct current, MovementInfoPacketStruct prevFrame, bool isExtraPrecisionMovement = false)
	{
		writer.Write(current.SyncPositionApplied);
		bool flag = prevFrame.EPlayerState != current.EPlayerState;
		writer.Write(flag);
		if (flag)
		{
			int eplayerState = (int)current.EPlayerState;
			writer.WriteLimitedInt32(eplayerState, 0, 31, BitPackingTag.MovementInfoPacket0);
		}
		bool flag2 = prevFrame.AnimatorStateIndex != current.AnimatorStateIndex;
		writer.Write(flag2);
		if (flag2)
		{
			int animatorStateIndex = current.AnimatorStateIndex;
			writer.WriteLimitedInt32(animatorStateIndex, 0, 70, BitPackingTag.MovementInfoPacket1);
		}
		bool flag3 = prevFrame.DiscreteDirection != current.DiscreteDirection;
		writer.Write(flag3);
		if (flag3)
		{
			writer.SerializeLimitedInt32(ref current.DiscreteDirection, 0, 8, BitPackingTag.MovementInfoPacket1);
		}
		bool flag4 = Math.Abs(prevFrame.PoseLevel - current.PoseLevel) > Mathf.Epsilon;
		writer.Write(flag4);
		if (flag4)
		{
			writer.Serialize(ref current.PoseLevel, MovementInfoPacketStruct.Gstruct136_0);
		}
		bool flag5 = Math.Abs(prevFrame.CharacterMovementSpeed - current.CharacterMovementSpeed) > Mathf.Epsilon;
		writer.Write(flag5);
		if (flag5)
		{
			writer.Serialize(ref current.CharacterMovementSpeed, MovementInfoPacketStruct.Gstruct136_1);
		}
		else
		{
			current.CharacterMovementSpeed = prevFrame.CharacterMovementSpeed;
		}
		bool flag6 = Math.Abs(prevFrame.Tilt - current.Tilt) > Mathf.Epsilon;
		writer.Write(flag6);
		if (flag6)
		{
			writer.Serialize(ref current.Tilt, MovementInfoPacketStruct.Gstruct136_2);
		}
		bool flag7 = Math.Abs(prevFrame.Step - current.Step) > 0;
		writer.Write(flag7);
		if (flag7)
		{
			int num = Math.Sign(current.Step);
			if (num == 0)
			{
				writer.Write(true);
			}
			else
			{
				writer.Write(false);
				writer.Write(num > 0);
			}
		}
		writer.WriteLimitedInt32(current.BlindFire, -1, 1, BitPackingTag.MovementInfoPacket3);
		writer.Write(current.SoftSurface);
		writer.Write(current.LeftStance);
		bool flag8 = (current.HeadRotation - prevFrame.HeadRotation).AllVectorAbsComponentsLess(0.1f);
		writer.Write(flag8);
		if (!flag8)
		{
			writer.WriteLimitedFloat(current.HeadRotation.x, -50f, 50f, 0.0625f, BitPackingTag.HeadRotationX);
			writer.WriteLimitedFloat(current.HeadRotation.y, -50f, 50f, 0.0625f, BitPackingTag.HeadRotationY);
		}
		writer.Write(current.Stamina.StaminaExhausted);
		writer.Write(current.Stamina.OxygenExhausted);
		writer.Write(current.Stamina.HandsExhausted);
		bool flag9 = !prevFrame.InteractWithDoorPacket.Equals(current.InteractWithDoorPacket);
		bool flag10 = !prevFrame.InteractWithBtrPacket.Equals(current.InteractWithBtrPacket);
		bool flag11 = !prevFrame.InteractWithTripwirePacket.Equals(current.InteractWithTripwirePacket);
		bool flag12 = !prevFrame.InteractWithTransitPacket.Equals(current.InteractWithTransitPacket);
		bool flag13 = !prevFrame.InteractWithEventObjectPacket.Equals(current.InteractWithEventObjectPacket);
		bool flag14 = !prevFrame.LootInteractionPacket.Equals(current.LootInteractionPacket);
		bool flag15 = !prevFrame.StationaryWeaponPacket.Equals(current.StationaryWeaponPacket);
		bool flag16 = !prevFrame.PlantItemPacket.Equals(current.PlantItemPacket);
		bool flag17 = flag9 || flag10 || flag11 || flag12 || flag13 || flag14 || flag16 || flag15;
		writer.Write(flag17);
		if (flag17)
		{
			writer.Write(flag9);
			if (flag9)
			{
				current.InteractWithDoorPacket.Serialize(writer);
			}
			writer.Write(flag10);
			if (flag10)
			{
				current.InteractWithBtrPacket.Serialize(writer);
			}
			writer.Write(flag11);
			if (flag11)
			{
				current.InteractWithTripwirePacket.Serialize(writer);
			}
			writer.Write(flag12);
			if (flag12)
			{
				current.InteractWithTransitPacket.Serialize(writer);
			}
			writer.Write(flag13);
			if (flag13)
			{
				current.InteractWithEventObjectPacket.Serialize(writer);
			}
			writer.Write(flag14);
			if (flag14)
			{
				current.LootInteractionPacket.Serialize(writer);
			}
			writer.Write(flag15);
			if (flag15)
			{
				current.StationaryWeaponPacket.Serialize(writer);
			}
			writer.Write(flag16);
			if (flag16)
			{
				current.PlantItemPacket.Serialize(writer);
			}
		}
		writer.Write(current.PlayerSurfaceUpAlignNormal);
		MovementInfoPacketStruct.smethod_0(writer, ref current);
		MovementInfoPacketStruct.smethod_1(writer, ref current);
		MovementInfoPacketStruct.smethod_2(writer, ref current);
		MovementInfoPacketStruct.smethod_3(writer, ref current);
		MovementInfoPacketStruct.smethod_4(writer, ref current);
	}

	// Token: 0x060086AA RID: 34474 RVA: 0x001D1765 File Offset: 0x001CF965
	public static void smethod_0(GInterface131 writer, ref MovementInfoPacketStruct current)
	{
		writer.Write(current.VaultingPacket.HasCriticalData);
		if (current.VaultingPacket.HasCriticalData)
		{
			current.VaultingPacket.Serialize(writer);
		}
	}

	// Token: 0x060086AB RID: 34475 RVA: 0x001D1791 File Offset: 0x001CF991
	public static void smethod_1(GInterface131 writer, ref MovementInfoPacketStruct current)
	{
		writer.Write(current.InteractionPacket.HasCriticalData);
		if (current.InteractionPacket.HasCriticalData)
		{
			current.InteractionPacket.Serialize(writer);
		}
	}

	// Token: 0x060086AC RID: 34476 RVA: 0x001D17BD File Offset: 0x001CF9BD
	public static void smethod_2(GInterface131 writer, ref MovementInfoPacketStruct current)
	{
		writer.Write(current.InventoryInteractionPacket.HasCriticalData);
		if (current.InventoryInteractionPacket.HasCriticalData)
		{
			current.InventoryInteractionPacket.Serialize(writer);
		}
	}

	// Token: 0x060086AD RID: 34477 RVA: 0x001D17E9 File Offset: 0x001CF9E9
	public static void smethod_3(GInterface131 writer, ref MovementInfoPacketStruct current)
	{
		writer.Write(current.MountingPacket.HasCriticalData);
		if (current.MountingPacket.HasCriticalData)
		{
			current.MountingPacket.Serialize(writer);
		}
	}

	// Token: 0x060086AE RID: 34478 RVA: 0x001D1815 File Offset: 0x001CFA15
	public static void smethod_4(GInterface131 writer, ref MovementInfoPacketStruct current)
	{
		writer.Write(current.LeftHandPacket.HasCriticalData);
		if (current.LeftHandPacket.HasCriticalData)
		{
			current.LeftHandPacket.Serialize(writer);
		}
	}

	// Token: 0x060086AF RID: 34479 RVA: 0x0048C9C0 File Offset: 0x0048ABC0
	public static void smethod_5(GInterface131 writer, Vector2 currentRotation, Vector2 prevFrameRotation)
	{
		int bitsWritten = writer.BitsWritten;
		bool flag = (currentRotation - prevFrameRotation).sqrMagnitude >= float.Epsilon;
		writer.Write(flag);
		if (flag)
		{
			currentRotation.x = (currentRotation.x + 360f) % 360f;
			MovementInfoPacketStruct.Gclass1375_0.Write(writer, currentRotation);
		}
	}

	// Token: 0x060086B0 RID: 34480 RVA: 0x0048CA20 File Offset: 0x0048AC20
	public static Vector2 smethod_6(IDataReader reader, Vector2 prevFrameRotation)
	{
		if (reader.ReadBool())
		{
			Vector2 result;
			MovementInfoPacketStruct.Gclass1375_0.Read(reader, out result);
			return result;
		}
		return prevFrameRotation;
	}

	// Token: 0x060086B1 RID: 34481 RVA: 0x0048CA48 File Offset: 0x0048AC48
	public static Vector3 smethod_7(GInterface131 writer, Vector3 currentPosition, Vector3 prevFramePosition, bool isExtraPrecisionMovement, bool forceSyncPosition)
	{
		int bitsWritten = writer.BitsWritten;
		Vector3 vector = currentPosition - prevFramePosition;
		bool flag = forceSyncPosition || vector.sqrMagnitude > 9.536743E-07f;
		writer.Write(flag);
		Vector3 result = currentPosition;
		if (flag)
		{
			bool flag2 = vector.AllAbsComponentsLessThen(6f) && !forceSyncPosition;
			writer.Write(flag2);
			if (flag2)
			{
				GClass1378 gclass = isExtraPrecisionMovement ? MovementInfoPacketStruct.Gclass1378_1 : MovementInfoPacketStruct.Gclass1378_0;
				result = prevFramePosition + gclass.Write(writer, vector);
			}
			else
			{
				result = (isExtraPrecisionMovement ? MovementInfoPacketStruct.PRECISE_POSITION_QUANTIZER : MovementInfoPacketStruct.USUAL_POSITION_QUANTIZER).Write(writer, currentPosition);
			}
		}
		return result;
	}

	// Token: 0x060086B2 RID: 34482 RVA: 0x0048CAE4 File Offset: 0x0048ACE4
	public static Vector3 smethod_8(IDataReader reader, Vector3 prevPosition, bool isExtraPrecisionMovement)
	{
		if (!reader.ReadBool())
		{
			return prevPosition;
		}
		if (reader.ReadBool())
		{
			Vector3 b;
			(isExtraPrecisionMovement ? MovementInfoPacketStruct.Gclass1378_1 : MovementInfoPacketStruct.Gclass1378_0).Read(reader, out b);
			return prevPosition + b;
		}
		Vector3 result;
		(isExtraPrecisionMovement ? MovementInfoPacketStruct.PRECISE_POSITION_QUANTIZER : MovementInfoPacketStruct.USUAL_POSITION_QUANTIZER).Read(reader, out result);
		return result;
	}

	// Token: 0x060086B3 RID: 34483 RVA: 0x0048CB3C File Offset: 0x0048AD3C
	public static void DeserializeDiffUsing(IDataReader reader, ref MovementInfoPacketStruct movementInfoPacket, MovementInfoPacketStruct prevFrame, bool isExtraPrecisionMovement = false)
	{
		movementInfoPacket.SyncPositionApplied = reader.ReadBool();
		movementInfoPacket.EPlayerState = (reader.ReadBool() ? ((EPlayerState)reader.ReadLimitedInt32(0, 31)) : prevFrame.EPlayerState);
		movementInfoPacket.AnimatorStateIndex = (reader.ReadBool() ? reader.ReadLimitedInt32(0, 70) : prevFrame.AnimatorStateIndex);
		if (reader.ReadBool())
		{
			movementInfoPacket.DiscreteDirection = reader.ReadLimitedInt32(0, 8);
		}
		movementInfoPacket.PoseLevel = prevFrame.PoseLevel;
		if (reader.ReadBool())
		{
			reader.Serialize(ref movementInfoPacket.PoseLevel, MovementInfoPacketStruct.Gstruct136_0);
		}
		movementInfoPacket.CharacterMovementSpeed = prevFrame.CharacterMovementSpeed;
		if (reader.ReadBool())
		{
			reader.Serialize(ref movementInfoPacket.CharacterMovementSpeed, MovementInfoPacketStruct.Gstruct136_1);
		}
		movementInfoPacket.Tilt = prevFrame.Tilt;
		if (reader.ReadBool())
		{
			reader.Serialize(ref movementInfoPacket.Tilt, MovementInfoPacketStruct.Gstruct136_2);
		}
		if (reader.ReadBool())
		{
			if (reader.ReadBool())
			{
				movementInfoPacket.Step = 0;
			}
			else
			{
				movementInfoPacket.Step = (reader.ReadBool() ? 1 : -1);
			}
		}
		else
		{
			movementInfoPacket.Step = prevFrame.Step;
		}
		movementInfoPacket.BlindFire = reader.ReadLimitedInt32(-1, 1);
		movementInfoPacket.SoftSurface = reader.ReadBool();
		movementInfoPacket.LeftStance = reader.ReadBool();
		if (!reader.ReadBool())
		{
			movementInfoPacket.HeadRotation = new Vector3(reader.ReadLimitedFloat(-50f, 50f, 0.0625f), reader.ReadLimitedFloat(-50f, 50f, 0.0625f), 0f);
		}
		else
		{
			movementInfoPacket.HeadRotation = prevFrame.HeadRotation;
		}
		movementInfoPacket.Stamina.StaminaExhausted = reader.ReadBool();
		movementInfoPacket.Stamina.OxygenExhausted = reader.ReadBool();
		movementInfoPacket.Stamina.HandsExhausted = reader.ReadBool();
		if (reader.ReadBool())
		{
			if (reader.ReadBool())
			{
				movementInfoPacket.InteractWithDoorPacket.Deserialize(reader);
			}
			if (reader.ReadBool())
			{
				movementInfoPacket.InteractWithBtrPacket.Deserialize(reader);
			}
			if (reader.ReadBool())
			{
				movementInfoPacket.InteractWithTripwirePacket.Deserialize(reader);
			}
			if (reader.ReadBool())
			{
				movementInfoPacket.InteractWithTransitPacket.Deserialize(reader);
			}
			if (reader.ReadBool())
			{
				movementInfoPacket.InteractWithEventObjectPacket.Deserialize(reader);
			}
			if (reader.ReadBool())
			{
				movementInfoPacket.LootInteractionPacket.Deserialize(reader);
			}
			if (reader.ReadBool())
			{
				movementInfoPacket.StationaryWeaponPacket.Deserialize(reader);
			}
			if (reader.ReadBool())
			{
				movementInfoPacket.PlantItemPacket.Deserialize(reader);
			}
		}
		movementInfoPacket.IsGrounded = reader.ReadBool();
		MovementInfoPacketStruct.Gclass1378_2.Read(reader, out movementInfoPacket.SurfaceNormal);
		movementInfoPacket.PlayerSurfaceUpAlignNormal = reader.ReadVector3();
		movementInfoPacket.VaultingPacket.HasCriticalData = reader.ReadBool();
		if (movementInfoPacket.VaultingPacket.HasCriticalData)
		{
			movementInfoPacket.VaultingPacket.Deserialize(reader);
		}
		movementInfoPacket.InteractionPacket.HasCriticalData = reader.ReadBool();
		if (movementInfoPacket.InteractionPacket.HasCriticalData)
		{
			movementInfoPacket.InteractionPacket.Deserialize(reader);
		}
		movementInfoPacket.InventoryInteractionPacket.HasCriticalData = reader.ReadBool();
		if (movementInfoPacket.InventoryInteractionPacket.HasCriticalData)
		{
			movementInfoPacket.InventoryInteractionPacket.Deserialize(reader);
		}
		movementInfoPacket.MountingPacket.HasCriticalData = reader.ReadBool();
		if (movementInfoPacket.MountingPacket.HasCriticalData)
		{
			movementInfoPacket.MountingPacket.Deserialize(reader);
		}
		movementInfoPacket.LeftHandPacket.HasCriticalData = reader.ReadBool();
		if (movementInfoPacket.LeftHandPacket.HasCriticalData)
		{
			movementInfoPacket.LeftHandPacket.Deserialize(reader);
		}
	}

	// Token: 0x0400701D RID: 28701
	[NonSerialized]
	public const int Int_0 = 31;

	// Token: 0x0400701E RID: 28702
	[NonSerialized]
	public const int Int_1 = 70;

	// Token: 0x0400701F RID: 28703
	[NonSerialized]
	public const int Int_2 = 8;

	// Token: 0x04007020 RID: 28704
	[NonSerialized]
	public const float Float_0 = 6f;

	// Token: 0x04007021 RID: 28705
	public const float USUAL_POSITION_X_RESOLUTION = 0.001953125f;

	// Token: 0x04007022 RID: 28706
	public const float USUAL_POSITION_Y_RESOLUTION = 0.0009765625f;

	// Token: 0x04007023 RID: 28707
	public const float USUAL_POSITION_Z_RESOLUTION = 0.001953125f;

	// Token: 0x04007024 RID: 28708
	public const float PRECISE_POSITION_RESOLUTION_MULTIPLIER = 0.1f;

	// Token: 0x04007025 RID: 28709
	public const float MOVEMENT_DIRECTION_RESOLUTION = 0.015625f;

	// Token: 0x04007026 RID: 28710
	[NonSerialized]
	public static GClass1378 Gclass1378_0 = new GClass1378(-6f, 6f, 0.001953125f, -6f, 6f, 0.0009765625f, -6f, 6f, 0.001953125f, false);

	// Token: 0x04007027 RID: 28711
	[NonSerialized]
	public static GClass1378 Gclass1378_1 = new GClass1378(-6f, 6f, 0.0001953125f, -6f, 6f, 9.765625E-05f, -6f, 6f, 0.0001953125f, false);

	// Token: 0x04007028 RID: 28712
	[NonSerialized]
	public static GClass1378 Gclass1378_2 = new GClass1378(-1f, 1f, 0.015625f, -1f, 1f, 0.015625f, -1f, 1f, 0.015625f, false);

	// Token: 0x04007029 RID: 28713
	[NonSerialized]
	public const float Float_1 = 9.536743E-07f;

	// Token: 0x0400702A RID: 28714
	[NonSerialized]
	public const int Int_3 = 8;

	// Token: 0x0400702B RID: 28715
	[NonSerialized]
	public static GClass1375 Gclass1375_0 = new GClass1375(0f, 360f, 0.015625f, -90f, 90f, 0.015625f, false);

	// Token: 0x0400702C RID: 28716
	[NonSerialized]
	public static GStruct136 Gstruct136_0 = new GStruct136(0f, 1f, 0.0078125f, BitPackingTag.PoseLevelSettings);

	// Token: 0x0400702D RID: 28717
	[NonSerialized]
	public static GStruct136 Gstruct136_1 = new GStruct136(0f, 1f, 0.0078125f, BitPackingTag.SpeedSettings);

	// Token: 0x0400702E RID: 28718
	[NonSerialized]
	public static GStruct136 Gstruct136_2 = new GStruct136(-5f, 5f, 0.0078125f, BitPackingTag.TiltSettings);

	// Token: 0x0400702F RID: 28719
	public static GClass1375 MOVEMENT_DIRECTION_QUANTIZER = new GClass1375(-1f, 1f, 0.015625f, -1f, 1f, 0.015625f, false);

	// Token: 0x04007030 RID: 28720
	public bool SyncPositionApplied;

	// Token: 0x04007031 RID: 28721
	public EPlayerState EPlayerState;

	// Token: 0x04007032 RID: 28722
	public int AnimatorStateIndex;

	// Token: 0x04007033 RID: 28723
	public int DiscreteDirection;

	// Token: 0x04007034 RID: 28724
	public float PoseLevel;

	// Token: 0x04007035 RID: 28725
	public float CharacterMovementSpeed;

	// Token: 0x04007036 RID: 28726
	public float Tilt;

	// Token: 0x04007037 RID: 28727
	public int Step;

	// Token: 0x04007038 RID: 28728
	public int BlindFire;

	// Token: 0x04007039 RID: 28729
	public bool SoftSurface;

	// Token: 0x0400703A RID: 28730
	public bool LeftStance;

	// Token: 0x0400703B RID: 28731
	public BasePhysicalClass.PhysicalStateStruct Stamina;

	// Token: 0x0400703C RID: 28732
	public GStruct215 InteractWithDoorPacket;

	// Token: 0x0400703D RID: 28733
	public PlayerInteractPacket InteractWithBtrPacket;

	// Token: 0x0400703E RID: 28734
	public GStruct216 InteractWithTripwirePacket;

	// Token: 0x0400703F RID: 28735
	public TransitInteractionPacketStruct InteractWithTransitPacket;

	// Token: 0x04007040 RID: 28736
	public InteractPacketStruct InteractWithEventObjectPacket;

	// Token: 0x04007041 RID: 28737
	public GStruct228 LootInteractionPacket;

	// Token: 0x04007042 RID: 28738
	public StationaryPacketStruct StationaryWeaponPacket;

	// Token: 0x04007043 RID: 28739
	public GStruct221 PlantItemPacket;

	// Token: 0x04007044 RID: 28740
	public Vector3 HeadRotation;

	// Token: 0x04007045 RID: 28741
	public bool IsGrounded;

	// Token: 0x04007046 RID: 28742
	public Vector3 SurfaceNormal;

	// Token: 0x04007047 RID: 28743
	public Vector3 PlayerSurfaceUpAlignNormal;

	// Token: 0x04007048 RID: 28744
	public bool FullPositionSync;

	// Token: 0x04007049 RID: 28745
	public GStruct223 VaultingPacket;

	// Token: 0x0400704A RID: 28746
	public GStruct225 InteractionPacket;

	// Token: 0x0400704B RID: 28747
	public GStruct226 InventoryInteractionPacket;

	// Token: 0x0400704C RID: 28748
	public MountingPacketStruct MountingPacket;

	// Token: 0x0400704D RID: 28749
	public GStruct224 LeftHandPacket;
}
