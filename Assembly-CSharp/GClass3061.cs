using System;
using BitPacking;
using EFT;

// Token: 0x02001872 RID: 6258
public abstract class GClass3061
{
	// Token: 0x0600C401 RID: 50177 RVA: 0x00548558 File Offset: 0x00546758
	public static void SerializePacket(this GInterface131 writer, ref NetworkHealthSyncPacketStruct? packet)
	{
		writer.Write(packet != null);
		if (packet == null)
		{
			return;
		}
		NetworkHealthSyncPacketStruct value = packet.Value;
		GClass3061.SerializeCommon(writer, ref value);
		writer.Serialize(value.Nested, new GClass2084.GDelegate67<NetworkHealthSyncPacketStruct>(GClass3061.SerializePacket));
	}

	// Token: 0x0600C402 RID: 50178 RVA: 0x005485A4 File Offset: 0x005467A4
	public static NetworkHealthSyncPacketStruct? DeserializeSyncHealthPacket(this IDataReader reader)
	{
		if (!reader.ReadBool())
		{
			return null;
		}
		NetworkHealthSyncPacketStruct value = default(NetworkHealthSyncPacketStruct);
		GClass3061.SerializeCommon(reader, ref value);
		value.Nested = reader.Deserialize(new GClass2084.GDelegate68<NetworkHealthSyncPacketStruct>(GClass3061.DeserializeSyncHealthPacket));
		return new NetworkHealthSyncPacketStruct?(value);
	}

	// Token: 0x0600C403 RID: 50179 RVA: 0x005485F4 File Offset: 0x005467F4
	public static void SerializeCommon(ISerializer serializer, ref NetworkHealthSyncPacketStruct packet)
	{
		serializer.Serialize<NetworkHealthSyncPacketStruct.ESyncType>(ref packet.SyncType);
		switch (packet.SyncType)
		{
		case NetworkHealthSyncPacketStruct.ESyncType.AddEffect:
			serializer.SerializeLimitedInt32(ref packet.Data.AddEffect.EffectId, 0, 10000, BitPackingTag.AddEffectEffectId);
			serializer.Serialize(ref packet.Data.AddEffect.Type);
			serializer.Serialize<EBodyPart>(ref packet.Data.AddEffect.BodyPart);
			serializer.Serialize(ref packet.Data.AddEffect.DelayTime);
			serializer.Serialize(ref packet.Data.AddEffect.BuildUpTime);
			serializer.Serialize(ref packet.Data.AddEffect.WorkTime);
			serializer.Serialize(ref packet.Data.AddEffect.ResidueTime);
			serializer.SerializeLimitedFloat(ref packet.Data.AddEffect.Strength, -100f, 100f, 0.01f, BitPackingTag.AddEffectStrength);
			serializer.Serialize<NetworkHealthSyncPacketStruct.NetworkHealthExtraDataTypeStruct.EExtraDataType>(ref packet.Data.AddEffect.ExtraDataType);
			switch (packet.Data.AddEffect.ExtraDataType)
			{
			case NetworkHealthSyncPacketStruct.NetworkHealthExtraDataTypeStruct.EExtraDataType.None:
				break;
			case NetworkHealthSyncPacketStruct.NetworkHealthExtraDataTypeStruct.EExtraDataType.MedEffect:
				serializer.SerializeLimitedString(ref packet.Data.AddEffect.ExtraData.MedEffect.ItemId, ' ', 'z', BitPackingTag.MedEffectItemId, new uint?(1600U));
				serializer.Serialize(ref packet.Data.AddEffect.ExtraData.MedEffect.Amount);
				return;
			case NetworkHealthSyncPacketStruct.NetworkHealthExtraDataTypeStruct.EExtraDataType.Stimulator:
				serializer.SerializeLimitedString(ref packet.Data.AddEffect.ExtraData.Stimulator.BuffsName, ' ', 'z', BitPackingTag.StimulatorBuffsName, new uint?(1600U));
				return;
			default:
				throw new InvalidOperationException();
			}
			break;
		case NetworkHealthSyncPacketStruct.ESyncType.RemoveEffect:
			serializer.SerializeLimitedInt32(ref packet.Data.RemoveEffect.EffectId, 0, 10000, BitPackingTag.RemoveEffect);
			return;
		case NetworkHealthSyncPacketStruct.ESyncType.EffectNextState:
			serializer.SerializeLimitedInt32(ref packet.Data.EffectNextState.EffectId, 0, 10000, BitPackingTag.EffectNextState);
			serializer.Serialize(ref packet.Data.EffectNextState.StateTime);
			return;
		case NetworkHealthSyncPacketStruct.ESyncType.EffectStateTime:
			serializer.SerializeLimitedInt32(ref packet.Data.EffectStateTime.EffectId, 0, 10000, BitPackingTag.EffectStateTime);
			serializer.Serialize(ref packet.Data.EffectStateTime.RemainingStateTime);
			return;
		case NetworkHealthSyncPacketStruct.ESyncType.EffectStrength:
			serializer.SerializeLimitedInt32(ref packet.Data.EffectStrength.EffectId, 0, 10000, BitPackingTag.EffectStrengthEffectId);
			serializer.SerializeLimitedFloat(ref packet.Data.EffectStrength.Strength, 0f, 27f, 0.1f, BitPackingTag.EffectStrengthStrength);
			return;
		case NetworkHealthSyncPacketStruct.ESyncType.EffectMedResource:
			serializer.SerializeLimitedInt32(ref packet.Data.EffectMedResource.EffectId, 0, 10000, BitPackingTag.EffectMedResourceEffectId);
			serializer.SerializeLimitedFloat(ref packet.Data.EffectMedResource.Resource, -1f, 3000f, 0.01f, BitPackingTag.EffectMedResourceResource);
			return;
		case NetworkHealthSyncPacketStruct.ESyncType.EffectStimulatorBuff:
			serializer.SerializeLimitedInt32(ref packet.Data.EffectStimulatorBuff.EffectId, 0, 10000, BitPackingTag.EffectStimulatorBuff0);
			serializer.SerializeLimitedInt32(ref packet.Data.EffectStimulatorBuff.BuffIndex, 0, 63, BitPackingTag.EffectStimulatorBuff1);
			serializer.Serialize(ref packet.Data.EffectStimulatorBuff.BuffActivate);
			if (packet.Data.EffectStimulatorBuff.BuffActivate)
			{
				serializer.Serialize(ref packet.Data.EffectStimulatorBuff.BuffValue);
				serializer.Serialize(ref packet.Data.EffectStimulatorBuff.BuffDuration);
				serializer.Serialize(ref packet.Data.EffectStimulatorBuff.BuffDelay);
				return;
			}
			break;
		case NetworkHealthSyncPacketStruct.ESyncType.IsAlive:
			serializer.Serialize(ref packet.Data.IsAlive.IsAlive);
			if (!packet.Data.IsAlive.IsAlive)
			{
				serializer.Serialize<EDamageType>(ref packet.Data.IsAlive.DamageType);
				return;
			}
			break;
		case NetworkHealthSyncPacketStruct.ESyncType.BodyHealth:
			serializer.Serialize<EBodyPart>(ref packet.Data.BodyHealth.BodyPart);
			serializer.SerializeLimitedFloat(ref packet.Data.BodyHealth.Value, 0f, 400f, 0.1f, BitPackingTag.BodyHealth);
			return;
		case NetworkHealthSyncPacketStruct.ESyncType.Energy:
			serializer.SerializeLimitedFloat(ref packet.Data.Energy.Value, 0f, 200f, 0.1f, BitPackingTag.Energy);
			return;
		case NetworkHealthSyncPacketStruct.ESyncType.Hydration:
			serializer.SerializeLimitedFloat(ref packet.Data.Hydration.Value, 0f, 200f, 0.1f, BitPackingTag.Hydration);
			return;
		case NetworkHealthSyncPacketStruct.ESyncType.Temperature:
			serializer.SerializeLimitedFloat(ref packet.Data.Temperature.Value, 0f, 100f, 0.1f, BitPackingTag.Temperature);
			return;
		case NetworkHealthSyncPacketStruct.ESyncType.DamageCoeff:
			serializer.Serialize(ref packet.Data.DamageCoeff.DamageCoeff);
			return;
		case NetworkHealthSyncPacketStruct.ESyncType.ApplyDamage:
			serializer.Serialize<EBodyPart>(ref packet.Data.ApplyDamage.BodyPart);
			serializer.Serialize(ref packet.Data.ApplyDamage.Damage);
			serializer.Serialize<EDamageType>(ref packet.Data.ApplyDamage.DamageType);
			return;
		case NetworkHealthSyncPacketStruct.ESyncType.DestroyedBodyPart:
			serializer.Serialize<EBodyPart>(ref packet.Data.DestroyedBodyPart.BodyPart);
			serializer.Serialize(ref packet.Data.DestroyedBodyPart.IsDestroyed);
			if (packet.Data.DestroyedBodyPart.IsDestroyed)
			{
				serializer.Serialize<EDamageType>(ref packet.Data.DestroyedBodyPart.DamageType);
				return;
			}
			serializer.Serialize(ref packet.Data.DestroyedBodyPart.HealthMaximum);
			return;
		case NetworkHealthSyncPacketStruct.ESyncType.HealthRates:
			serializer.SerializeLimitedFloat(ref packet.Data.HealthRates.HealRate, 0f, 3000f, 0.01f, BitPackingTag.HealthRatesHealRate);
			serializer.SerializeLimitedFloat(ref packet.Data.HealthRates.DamageRate, -1000f, 0f, 0.01f, BitPackingTag.HealthRatesDamageRate);
			serializer.SerializeLimitedFloat(ref packet.Data.HealthRates.DamageMultiplier, 0f, 2f, 0.001f, BitPackingTag.HealthRatesDamageMultiplier);
			serializer.SerializeLimitedFloat(ref packet.Data.HealthRates.Energy, -2000f, 3000f, 0.01f, BitPackingTag.HealthRatesEnergy);
			serializer.SerializeLimitedFloat(ref packet.Data.HealthRates.Hydration, -2000f, 3000f, 0.01f, BitPackingTag.HealthRatesHydration);
			serializer.SerializeLimitedFloat(ref packet.Data.HealthRates.Temperature, -100f, 100f, 0.01f, BitPackingTag.HealthRatesTemperature);
			return;
		case NetworkHealthSyncPacketStruct.ESyncType.HealerDone:
			serializer.SerializeLimitedInt32(ref packet.Data.HealerDone.EffectId, -1, 100000, BitPackingTag.HealerDone);
			return;
		case NetworkHealthSyncPacketStruct.ESyncType.BurnEyes:
			serializer.Serialize(ref packet.Data.BurnEyes.Position);
			serializer.Serialize(ref packet.Data.BurnEyes.DistanceStrength);
			serializer.Serialize(ref packet.Data.BurnEyes.NormalTime);
			return;
		case NetworkHealthSyncPacketStruct.ESyncType.Poison:
			serializer.SerializeLimitedFloat(ref packet.Data.Poison.Value, 0f, 100f, 0.1f, BitPackingTag.Poison);
			return;
		case NetworkHealthSyncPacketStruct.ESyncType.StaminaCoeff:
			serializer.Serialize(ref packet.Data.StaminaCoeff.StaminaCoeff);
			return;
		default:
			throw new InvalidOperationException();
		}
	}
}
