using System;
using BitPacking;
using EFT.NetworkPackets;
using UnityEngine;

// Token: 0x02001815 RID: 6165
public abstract class GClass2998
{
	// Token: 0x0600C1D6 RID: 49622 RVA: 0x00540A84 File Offset: 0x0053EC84
	public static void SerializePrev(this ISerializer stream, ref GStruct444 currentShot, GStruct444 prevShot)
	{
		bool flag = stream.StreamMode == EBitStreamMode.Reading;
		if (flag)
		{
			currentShot = prevShot;
		}
		bool flag2 = Mathf.Approximately(currentShot.TimeStamp, prevShot.TimeStamp);
		stream.Serialize(ref flag2);
		if (!flag2)
		{
			stream.Serialize(ref currentShot.TimeStamp);
		}
		stream.Serialize(ref currentShot.HitPosition);
		stream.Serialize(ref currentShot.AmmoId);
		uint fragmentId = (uint)currentShot.FragmentId;
		stream.SerializeUInt32UsingBitRange(ref fragmentId, GClass2998.Int_0, BitPackingTag.ShotInfoFragmentId);
		currentShot.FragmentId = (byte)fragmentId;
		stream.Serialize<EHitType>(ref currentShot.HitType);
		stream.Serialize(ref currentShot.HittedId);
		stream.Serialize(ref currentShot.FireIndex);
		bool flag3 = prevShot.BodyPart == currentShot.BodyPart;
		stream.Serialize(ref flag3);
		if (!flag3)
		{
			stream.Serialize<EBodyPart>(ref currentShot.BodyPart);
		}
		bool flag4 = currentShot.ServerFrame == prevShot.ServerFrame;
		stream.Serialize(ref flag4);
		stream.Serialize<EBodyPartColliderType>(ref currentShot.BodyPartColliderType);
		short armorPlateCollider = (short)currentShot.ArmorPlateCollider;
		stream.Serialize(ref armorPlateCollider);
		currentShot.ArmorPlateCollider = (EArmorPlateCollider)armorPlateCollider;
		if (!flag4)
		{
			int num = (int)currentShot.ServerFrame;
			stream.SerializeLimitedInt32(ref num, 0, 2097151, BitPackingTag.HandsChangePacket3);
			currentShot.ServerFrame = (ulong)((long)num);
		}
		stream.Serialize(ref currentShot.Damage, GClass2998.DamageSerializationSettings);
		stream.Serialize(ref currentShot.AvoidAdditionalDamage);
		stream.Serialize(ref currentShot.StaminaBurnRate, GClass2998.StaminaBurnRateSerializationSettings);
		stream.Serialize(ref currentShot.PenetrationPower, GClass2998.PenetrationPowerSerializationSettings);
		stream.Serialize(ref currentShot.ArmorDamage, GClass2998.ArmorDamageSerializationSettings);
		stream.Serialize(ref currentShot.HitCos, GClass2998.HitCosSerializationSettings);
		stream.Serialize(ref currentShot.Seed);
		stream.Serialize(ref currentShot.NullableHitArmorID, new uint?(1600U));
		int num2 = flag ? 0 : currentShot.ShotTrajectoryParts.Length;
		stream.Serialize(ref num2, GClass2998.TrajectoryLengthSettings);
		if (flag)
		{
			currentShot.ShotTrajectoryParts = new GStruct385[num2];
		}
		for (int i = 0; i < currentShot.ShotTrajectoryParts.Length; i++)
		{
			stream.Serialize(ref currentShot.ShotTrajectoryParts[i]);
		}
	}

	// Token: 0x0600C1D7 RID: 49623 RVA: 0x00540C8C File Offset: 0x0053EE8C
	public static void Serialize(this ISerializer stream, ref GStruct382<GStruct444> currentShotsForApprovement)
	{
		uint length = (uint)currentShotsForApprovement.Length;
		bool flag = length > 0U;
		stream.Serialize(ref flag);
		if (flag)
		{
			stream.SerializeUInt32UsingBitRange(ref length, GClass2998.Int_0, BitPackingTag.ShotInfoShotsCount);
			if (length > 0U)
			{
				GStruct444 prevShot = GClass2998.Gstruct444_0;
				bool flag2 = stream.StreamMode == EBitStreamMode.Writing;
				int num = 0;
				while ((long)num < (long)((ulong)length))
				{
					GStruct444 gstruct = flag2 ? currentShotsForApprovement[num] : default(GStruct444);
					stream.SerializePrev(ref gstruct, prevShot);
					if (flag2)
					{
						prevShot = currentShotsForApprovement[num];
					}
					else
					{
						prevShot = gstruct;
						currentShotsForApprovement.Add(gstruct);
					}
					num++;
				}
			}
		}
	}

	// Token: 0x040099D1 RID: 39377
	[NonSerialized]
	public const float Float_0 = 0.001953125f;

	// Token: 0x040099D2 RID: 39378
	[NonSerialized]
	public const float Float_1 = 0.001953125f;

	// Token: 0x040099D3 RID: 39379
	public static readonly GStruct137 TrajectoryLengthSettings = new GStruct137(1, 17, BitPackingTag.TrajectoryLengthSettings);

	// Token: 0x040099D4 RID: 39380
	public static readonly GStruct136 DamageSerializationSettings = new GStruct136(0f, 1024f, 0.001953125f, BitPackingTag.DamageSerializationSettings);

	// Token: 0x040099D5 RID: 39381
	public static readonly GStruct136 StaminaBurnRateSerializationSettings = new GStruct136(0f, 2f, 0.01f, BitPackingTag.StaminaBurnRateSerializationSettings);

	// Token: 0x040099D6 RID: 39382
	public static readonly GStruct136 PenetrationPowerSerializationSettings = new GStruct136(0f, 1024f, 0.001953125f, BitPackingTag.PenetrationPowerSerializationSettings);

	// Token: 0x040099D7 RID: 39383
	public static readonly GStruct136 ArmorDamageSerializationSettings = new GStruct136(0f, 1f, 0.001953125f, BitPackingTag.ArmorDamageSerializationSettings);

	// Token: 0x040099D8 RID: 39384
	public static readonly GStruct136 HitCosSerializationSettings = new GStruct136(-1f, 1f, 0.01f, BitPackingTag.HitCosSerializationSettings);

	// Token: 0x040099D9 RID: 39385
	[NonSerialized]
	public static int[] Int_0 = new int[]
	{
		3,
		5,
		10
	};

	// Token: 0x040099DA RID: 39386
	[NonSerialized]
	public static GStruct444 Gstruct444_0 = default(GStruct444);
}
