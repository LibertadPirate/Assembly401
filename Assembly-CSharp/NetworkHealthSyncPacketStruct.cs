using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using EFT;
using UnityEngine;

// Token: 0x02001871 RID: 6257
public struct NetworkHealthSyncPacketStruct : GInterface217<NetworkHealthSyncPacketStruct>
{
	// Token: 0x17001F3D RID: 7997
	// (get) Token: 0x0600C3FE RID: 50174 RVA: 0x001F9441 File Offset: 0x001F7641
	// (set) Token: 0x0600C3FF RID: 50175 RVA: 0x001F9449 File Offset: 0x001F7649
	public GInterface217<NetworkHealthSyncPacketStruct> Nested { readonly get; set; }

	// Token: 0x0600C400 RID: 50176 RVA: 0x0054818C File Offset: 0x0054638C
	public override string ToString()
	{
		switch (this.SyncType)
		{
		case NetworkHealthSyncPacketStruct.ESyncType.AddEffect:
			return string.Format("{0}: {1},  {2}", "SyncType", this.SyncType, this.Data.AddEffect);
		case NetworkHealthSyncPacketStruct.ESyncType.RemoveEffect:
			return string.Format("{0}: {1},  {2}", "SyncType", this.SyncType, this.Data.RemoveEffect);
		case NetworkHealthSyncPacketStruct.ESyncType.EffectNextState:
			return string.Format("{0}: {1},  {2}", "SyncType", this.SyncType, this.Data.EffectNextState);
		case NetworkHealthSyncPacketStruct.ESyncType.EffectStateTime:
			return string.Format("{0}: {1},  {2}", "SyncType", this.SyncType, this.Data.EffectStateTime);
		case NetworkHealthSyncPacketStruct.ESyncType.EffectStrength:
			return string.Format("{0}: {1},  {2}", "SyncType", this.SyncType, this.Data.EffectStrength);
		case NetworkHealthSyncPacketStruct.ESyncType.EffectMedResource:
			return string.Format("{0}: {1},  {2}", "SyncType", this.SyncType, this.Data.EffectMedResource);
		case NetworkHealthSyncPacketStruct.ESyncType.EffectStimulatorBuff:
			return string.Format("{0}: {1},  {2}", "SyncType", this.SyncType, this.Data.EffectStimulatorBuff);
		case NetworkHealthSyncPacketStruct.ESyncType.IsAlive:
			return string.Format("{0}: {1},  {2}", "SyncType", this.SyncType, this.Data.IsAlive);
		case NetworkHealthSyncPacketStruct.ESyncType.BodyHealth:
			return string.Format("{0}: {1},  {2}", "SyncType", this.SyncType, this.Data.BodyHealth);
		case NetworkHealthSyncPacketStruct.ESyncType.Energy:
			return string.Format("{0}: {1},  {2}", "SyncType", this.SyncType, this.Data.Energy);
		case NetworkHealthSyncPacketStruct.ESyncType.Hydration:
			return string.Format("{0}: {1},  {2}", "SyncType", this.SyncType, this.Data.Hydration);
		case NetworkHealthSyncPacketStruct.ESyncType.Temperature:
			return string.Format("{0}: {1},  {2}", "SyncType", this.SyncType, this.Data.Temperature);
		case NetworkHealthSyncPacketStruct.ESyncType.DamageCoeff:
			return string.Format("{0}: {1},  {2}", "SyncType", this.SyncType, this.Data.DamageCoeff);
		case NetworkHealthSyncPacketStruct.ESyncType.ApplyDamage:
			return string.Format("{0}: {1},  {2}", "SyncType", this.SyncType, this.Data.ApplyDamage);
		case NetworkHealthSyncPacketStruct.ESyncType.DestroyedBodyPart:
			return string.Format("{0}: {1},  {2}", "SyncType", this.SyncType, this.Data.DestroyedBodyPart);
		case NetworkHealthSyncPacketStruct.ESyncType.HealthRates:
			return string.Format("{0}: {1},  {2}", "SyncType", this.SyncType, this.Data.HealthRates);
		case NetworkHealthSyncPacketStruct.ESyncType.HealerDone:
			return string.Format("{0}: {1},  {2}", "SyncType", this.SyncType, this.Data.HealerDone);
		case NetworkHealthSyncPacketStruct.ESyncType.BurnEyes:
			return string.Format("{0}: {1},  {2}", "SyncType", this.SyncType, this.Data.BurnEyes);
		case NetworkHealthSyncPacketStruct.ESyncType.Poison:
			return string.Format("{0}: {1},  {2}", "SyncType", this.SyncType, this.Data.Poison);
		case NetworkHealthSyncPacketStruct.ESyncType.StaminaCoeff:
			return string.Format("{0}: {1},  {2}", "SyncType", this.SyncType, this.Data.StaminaCoeff);
		default:
			throw new ArgumentOutOfRangeException();
		}
	}

	// Token: 0x04009AC7 RID: 39623
	public NetworkHealthSyncPacketStruct.ESyncType SyncType;

	// Token: 0x04009AC8 RID: 39624
	public NetworkHealthSyncPacketStruct.NetworkHealthDataPacketStruct Data;

	// Token: 0x04009AC9 RID: 39625
	[CompilerGenerated]
	[NonSerialized]
	public GInterface217<NetworkHealthSyncPacketStruct> Ginterface217_0;

	// Token: 0x020030AD RID: 12461
	public enum ESyncType
	{
		// Token: 0x04010882 RID: 67714
		AddEffect,
		// Token: 0x04010883 RID: 67715
		RemoveEffect,
		// Token: 0x04010884 RID: 67716
		EffectNextState,
		// Token: 0x04010885 RID: 67717
		EffectStateTime,
		// Token: 0x04010886 RID: 67718
		EffectStrength,
		// Token: 0x04010887 RID: 67719
		EffectMedResource,
		// Token: 0x04010888 RID: 67720
		EffectStimulatorBuff,
		// Token: 0x04010889 RID: 67721
		IsAlive,
		// Token: 0x0401088A RID: 67722
		BodyHealth,
		// Token: 0x0401088B RID: 67723
		Energy,
		// Token: 0x0401088C RID: 67724
		Hydration,
		// Token: 0x0401088D RID: 67725
		Temperature,
		// Token: 0x0401088E RID: 67726
		DamageCoeff,
		// Token: 0x0401088F RID: 67727
		ApplyDamage,
		// Token: 0x04010890 RID: 67728
		DestroyedBodyPart,
		// Token: 0x04010891 RID: 67729
		HealthRates,
		// Token: 0x04010892 RID: 67730
		HealerDone,
		// Token: 0x04010893 RID: 67731
		BurnEyes,
		// Token: 0x04010894 RID: 67732
		Poison,
		// Token: 0x04010895 RID: 67733
		StaminaCoeff
	}

	// Token: 0x020030AE RID: 12462
	public struct NetworkHealthExtraDataTypeStruct
	{
		// Token: 0x06013D6C RID: 81260 RVA: 0x006DCB28 File Offset: 0x006DAD28
		public override string ToString()
		{
			return string.Format("{0}: {1}, {2}: {3}, {4}: {5}", new object[]
			{
				"EffectId",
				this.EffectId,
				"Type",
				this.Type,
				"BodyPart",
				this.BodyPart
			});
		}

		// Token: 0x04010896 RID: 67734
		public int EffectId;

		// Token: 0x04010897 RID: 67735
		public byte Type;

		// Token: 0x04010898 RID: 67736
		public EBodyPart BodyPart;

		// Token: 0x04010899 RID: 67737
		public float DelayTime;

		// Token: 0x0401089A RID: 67738
		public float BuildUpTime;

		// Token: 0x0401089B RID: 67739
		public float WorkTime;

		// Token: 0x0401089C RID: 67740
		public float ResidueTime;

		// Token: 0x0401089D RID: 67741
		public float Strength;

		// Token: 0x0401089E RID: 67742
		public NetworkHealthSyncPacketStruct.NetworkHealthExtraDataTypeStruct.EExtraDataType ExtraDataType;

		// Token: 0x0401089F RID: 67743
		public NetworkHealthSyncPacketStruct.NetworkHealthExtraDataTypeStruct.GStruct398 ExtraData;

		// Token: 0x02003AA4 RID: 15012
		public enum EExtraDataType
		{
			// Token: 0x04012BBA RID: 76730
			None,
			// Token: 0x04012BBB RID: 76731
			MedEffect,
			// Token: 0x04012BBC RID: 76732
			Stimulator
		}

		// Token: 0x02003AA5 RID: 15013
		[StructLayout(LayoutKind.Explicit)]
		public struct GStruct398
		{
			// Token: 0x04012BBD RID: 76733
			[FieldOffset(0)]
			public GStruct393 MedEffect;

			// Token: 0x04012BBE RID: 76734
			[FieldOffset(0)]
			public GStruct394 Stimulator;
		}
	}

	// Token: 0x020030AF RID: 12463
	public struct GStruct399
	{
		// Token: 0x06013D6D RID: 81261 RVA: 0x0024F631 File Offset: 0x0024D831
		public override string ToString()
		{
			return string.Format("{0}: {1}", "EffectId", this.EffectId);
		}

		// Token: 0x040108A0 RID: 67744
		public int EffectId;
	}

	// Token: 0x020030B0 RID: 12464
	public struct GStruct400
	{
		// Token: 0x06013D6E RID: 81262 RVA: 0x0024F64D File Offset: 0x0024D84D
		public override string ToString()
		{
			return string.Format("{0}: {1}, {2}: {3}", new object[]
			{
				"EffectId",
				this.EffectId,
				"StateTime",
				this.StateTime
			});
		}

		// Token: 0x040108A1 RID: 67745
		public int EffectId;

		// Token: 0x040108A2 RID: 67746
		public float StateTime;
	}

	// Token: 0x020030B1 RID: 12465
	public struct GStruct401
	{
		// Token: 0x06013D6F RID: 81263 RVA: 0x0024F68B File Offset: 0x0024D88B
		public override string ToString()
		{
			return string.Format("{0}: {1}, {2}: {3}", new object[]
			{
				"EffectId",
				this.EffectId,
				"RemainingStateTime",
				this.RemainingStateTime
			});
		}

		// Token: 0x040108A3 RID: 67747
		public int EffectId;

		// Token: 0x040108A4 RID: 67748
		public float RemainingStateTime;
	}

	// Token: 0x020030B2 RID: 12466
	public struct GStruct402
	{
		// Token: 0x06013D70 RID: 81264 RVA: 0x0024F6C9 File Offset: 0x0024D8C9
		public override string ToString()
		{
			return string.Format("{0}: {1}, {2}: {3}", new object[]
			{
				"EffectId",
				this.EffectId,
				"Strength",
				this.Strength
			});
		}

		// Token: 0x040108A5 RID: 67749
		public int EffectId;

		// Token: 0x040108A6 RID: 67750
		public float Strength;
	}

	// Token: 0x020030B3 RID: 12467
	public struct GStruct403
	{
		// Token: 0x06013D71 RID: 81265 RVA: 0x0024F707 File Offset: 0x0024D907
		public override string ToString()
		{
			return string.Format("{0}: {1}, {2}: {3}", new object[]
			{
				"EffectId",
				this.EffectId,
				"Resource",
				this.Resource
			});
		}

		// Token: 0x040108A7 RID: 67751
		public int EffectId;

		// Token: 0x040108A8 RID: 67752
		public float Resource;
	}

	// Token: 0x020030B4 RID: 12468
	public struct GStruct404
	{
		// Token: 0x06013D72 RID: 81266 RVA: 0x006DCB88 File Offset: 0x006DAD88
		public override string ToString()
		{
			return string.Format("{0}: {1}, {2}: {3}, {4}: {5}, {6}: {7}, {8}: {9}, {10}: {11}", new object[]
			{
				"EffectId",
				this.EffectId,
				"BuffIndex",
				this.BuffIndex,
				"BuffActivate",
				this.BuffActivate,
				"BuffValue",
				this.BuffValue,
				"BuffDuration",
				this.BuffDuration,
				"BuffDelay",
				this.BuffDelay
			});
		}

		// Token: 0x040108A9 RID: 67753
		public int EffectId;

		// Token: 0x040108AA RID: 67754
		public int BuffIndex;

		// Token: 0x040108AB RID: 67755
		public bool BuffActivate;

		// Token: 0x040108AC RID: 67756
		public float BuffValue;

		// Token: 0x040108AD RID: 67757
		public float BuffDuration;

		// Token: 0x040108AE RID: 67758
		public float BuffDelay;
	}

	// Token: 0x020030B5 RID: 12469
	public struct GStruct405
	{
		// Token: 0x06013D73 RID: 81267 RVA: 0x0024F745 File Offset: 0x0024D945
		public override string ToString()
		{
			return string.Format("{0}: {1}, {2}: {3}", new object[]
			{
				"IsAlive",
				this.IsAlive,
				"DamageType",
				this.DamageType
			});
		}

		// Token: 0x040108AF RID: 67759
		public bool IsAlive;

		// Token: 0x040108B0 RID: 67760
		public EDamageType DamageType;
	}

	// Token: 0x020030B6 RID: 12470
	public struct GStruct406
	{
		// Token: 0x06013D74 RID: 81268 RVA: 0x0024F783 File Offset: 0x0024D983
		public override string ToString()
		{
			return string.Format("{0}: {1}, {2}: {3}", new object[]
			{
				"BodyPart",
				this.BodyPart,
				"Value",
				this.Value
			});
		}

		// Token: 0x040108B1 RID: 67761
		public EBodyPart BodyPart;

		// Token: 0x040108B2 RID: 67762
		public float Value;
	}

	// Token: 0x020030B7 RID: 12471
	public struct GStruct407
	{
		// Token: 0x06013D75 RID: 81269 RVA: 0x0024F7C1 File Offset: 0x0024D9C1
		public override string ToString()
		{
			return string.Format("{0}: {1}", "Value", this.Value);
		}

		// Token: 0x040108B3 RID: 67763
		public float Value;
	}

	// Token: 0x020030B8 RID: 12472
	public struct GStruct408
	{
		// Token: 0x06013D76 RID: 81270 RVA: 0x0024F7DD File Offset: 0x0024D9DD
		public override string ToString()
		{
			return string.Format("{0}: {1}", "DamageCoeff", this.DamageCoeff);
		}

		// Token: 0x040108B4 RID: 67764
		public float DamageCoeff;
	}

	// Token: 0x020030B9 RID: 12473
	public struct GStruct409
	{
		// Token: 0x06013D77 RID: 81271 RVA: 0x0024F7F9 File Offset: 0x0024D9F9
		public override string ToString()
		{
			return string.Format("{0}: {1}", "StaminaCoeff", this.StaminaCoeff);
		}

		// Token: 0x040108B5 RID: 67765
		public float StaminaCoeff;
	}

	// Token: 0x020030BA RID: 12474
	public struct GStruct410
	{
		// Token: 0x06013D78 RID: 81272 RVA: 0x006DCC30 File Offset: 0x006DAE30
		public override string ToString()
		{
			return string.Format("{0}: {1}, {2}: {3}, {4}: {5}", new object[]
			{
				"BodyPart",
				this.BodyPart,
				"Damage",
				this.Damage,
				"DamageType",
				this.DamageType
			});
		}

		// Token: 0x040108B6 RID: 67766
		public EBodyPart BodyPart;

		// Token: 0x040108B7 RID: 67767
		public float Damage;

		// Token: 0x040108B8 RID: 67768
		public EDamageType DamageType;
	}

	// Token: 0x020030BB RID: 12475
	public struct GStruct411
	{
		// Token: 0x06013D79 RID: 81273 RVA: 0x006DCC90 File Offset: 0x006DAE90
		public override string ToString()
		{
			return string.Format("{0}: {1}, {2}: {3}, {4}: {5}, {6}: {7}", new object[]
			{
				"BodyPart",
				this.BodyPart,
				"IsDestroyed",
				this.IsDestroyed,
				"DamageType",
				this.DamageType,
				"HealthMaximum",
				this.HealthMaximum
			});
		}

		// Token: 0x040108B9 RID: 67769
		public EBodyPart BodyPart;

		// Token: 0x040108BA RID: 67770
		public bool IsDestroyed;

		// Token: 0x040108BB RID: 67771
		public EDamageType DamageType;

		// Token: 0x040108BC RID: 67772
		public float HealthMaximum;
	}

	// Token: 0x020030BC RID: 12476
	public struct GStruct412
	{
		// Token: 0x06013D7A RID: 81274 RVA: 0x006DCD08 File Offset: 0x006DAF08
		public override string ToString()
		{
			return string.Format("{0}: {1}, {2}: {3}, {4}: {5}, {6}: {7}, {8}: {9}, {10}: {11}", new object[]
			{
				"HealRate",
				this.HealRate,
				"DamageRate",
				this.DamageRate,
				"DamageMultiplier",
				this.DamageMultiplier,
				"Energy",
				this.Energy,
				"Hydration",
				this.Hydration,
				"Temperature",
				this.Temperature
			});
		}

		// Token: 0x040108BD RID: 67773
		public float HealRate;

		// Token: 0x040108BE RID: 67774
		public float DamageRate;

		// Token: 0x040108BF RID: 67775
		public float DamageMultiplier;

		// Token: 0x040108C0 RID: 67776
		public float Energy;

		// Token: 0x040108C1 RID: 67777
		public float Hydration;

		// Token: 0x040108C2 RID: 67778
		public float Temperature;
	}

	// Token: 0x020030BD RID: 12477
	public struct GStruct413
	{
		// Token: 0x06013D7B RID: 81275 RVA: 0x0024F815 File Offset: 0x0024DA15
		public override string ToString()
		{
			return string.Format("{0}: {1}", "EffectId", this.EffectId);
		}

		// Token: 0x040108C3 RID: 67779
		public int EffectId;
	}

	// Token: 0x020030BE RID: 12478
	public struct GStruct414
	{
		// Token: 0x06013D7C RID: 81276 RVA: 0x006DCDB0 File Offset: 0x006DAFB0
		public override string ToString()
		{
			return string.Format("{0}: {1}, {2}: {3}, {4}: {5}", new object[]
			{
				"Position",
				this.Position,
				"DistanceStrength",
				this.DistanceStrength,
				"NormalTime",
				this.NormalTime
			});
		}

		// Token: 0x040108C4 RID: 67780
		public Vector3 Position;

		// Token: 0x040108C5 RID: 67781
		public float DistanceStrength;

		// Token: 0x040108C6 RID: 67782
		public float NormalTime;
	}

	// Token: 0x020030BF RID: 12479
	[StructLayout(LayoutKind.Explicit)]
	public struct NetworkHealthDataPacketStruct
	{
		// Token: 0x040108C7 RID: 67783
		[FieldOffset(0)]
		public NetworkHealthSyncPacketStruct.NetworkHealthExtraDataTypeStruct AddEffect;

		// Token: 0x040108C8 RID: 67784
		[FieldOffset(0)]
		public NetworkHealthSyncPacketStruct.GStruct399 RemoveEffect;

		// Token: 0x040108C9 RID: 67785
		[FieldOffset(0)]
		public NetworkHealthSyncPacketStruct.GStruct400 EffectNextState;

		// Token: 0x040108CA RID: 67786
		[FieldOffset(0)]
		public NetworkHealthSyncPacketStruct.GStruct401 EffectStateTime;

		// Token: 0x040108CB RID: 67787
		[FieldOffset(0)]
		public NetworkHealthSyncPacketStruct.GStruct402 EffectStrength;

		// Token: 0x040108CC RID: 67788
		[FieldOffset(0)]
		public NetworkHealthSyncPacketStruct.GStruct403 EffectMedResource;

		// Token: 0x040108CD RID: 67789
		[FieldOffset(0)]
		public NetworkHealthSyncPacketStruct.GStruct404 EffectStimulatorBuff;

		// Token: 0x040108CE RID: 67790
		[FieldOffset(0)]
		public NetworkHealthSyncPacketStruct.GStruct405 IsAlive;

		// Token: 0x040108CF RID: 67791
		[FieldOffset(0)]
		public NetworkHealthSyncPacketStruct.GStruct406 BodyHealth;

		// Token: 0x040108D0 RID: 67792
		[FieldOffset(0)]
		public NetworkHealthSyncPacketStruct.GStruct407 Energy;

		// Token: 0x040108D1 RID: 67793
		[FieldOffset(0)]
		public NetworkHealthSyncPacketStruct.GStruct407 Hydration;

		// Token: 0x040108D2 RID: 67794
		[FieldOffset(0)]
		public NetworkHealthSyncPacketStruct.GStruct407 Temperature;

		// Token: 0x040108D3 RID: 67795
		[FieldOffset(0)]
		public NetworkHealthSyncPacketStruct.GStruct407 Poison;

		// Token: 0x040108D4 RID: 67796
		[FieldOffset(0)]
		public NetworkHealthSyncPacketStruct.GStruct408 DamageCoeff;

		// Token: 0x040108D5 RID: 67797
		[FieldOffset(0)]
		public NetworkHealthSyncPacketStruct.GStruct409 StaminaCoeff;

		// Token: 0x040108D6 RID: 67798
		[FieldOffset(0)]
		public NetworkHealthSyncPacketStruct.GStruct410 ApplyDamage;

		// Token: 0x040108D7 RID: 67799
		[FieldOffset(0)]
		public NetworkHealthSyncPacketStruct.GStruct411 DestroyedBodyPart;

		// Token: 0x040108D8 RID: 67800
		[FieldOffset(0)]
		public NetworkHealthSyncPacketStruct.GStruct412 HealthRates;

		// Token: 0x040108D9 RID: 67801
		[FieldOffset(0)]
		public NetworkHealthSyncPacketStruct.GStruct413 HealerDone;

		// Token: 0x040108DA RID: 67802
		[FieldOffset(0)]
		public NetworkHealthSyncPacketStruct.GStruct414 BurnEyes;
	}
}
