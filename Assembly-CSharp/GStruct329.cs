using System;
using System.Runtime.CompilerServices;
using EFT;
using UnityEngine;

// Token: 0x0200175F RID: 5983
public struct GStruct329 : GInterface119, GInterface382
{
	// Token: 0x0600BC10 RID: 48144 RVA: 0x0052E380 File Offset: 0x0052C580
	public static GStruct329 CreateInstance()
	{
		return default(GStruct329);
	}

	// Token: 0x17001DF9 RID: 7673
	// (get) Token: 0x0600BC11 RID: 48145 RVA: 0x001F488A File Offset: 0x001F2A8A
	// (set) Token: 0x0600BC12 RID: 48146 RVA: 0x001F4892 File Offset: 0x001F2A92
	public double remoteTime { readonly get; set; }

	// Token: 0x17001DFA RID: 7674
	// (get) Token: 0x0600BC13 RID: 48147 RVA: 0x001F489B File Offset: 0x001F2A9B
	// (set) Token: 0x0600BC14 RID: 48148 RVA: 0x001F48A3 File Offset: 0x001F2AA3
	public double localTime { readonly get; set; }

	// Token: 0x0600BC15 RID: 48149 RVA: 0x0052E398 File Offset: 0x0052C598
	public void Serialize(EFTWriterClass writer)
	{
		writer.WriteFloat(this.ClientTime);
		writer.WriteVector3(this.BodyPosition);
		this.method_0(writer);
		this.method_2(writer);
		this.method_4(writer);
		this.method_6(writer);
		this.method_8(writer);
		this.method_10(writer);
		this.method_12(writer);
		writer.WriteByte((byte)this.State);
		this.method_14(writer);
		writer.WriteByte((byte)this.PhysicalCondition);
		this.method_16(writer);
		this.method_18(writer);
		this.method_20(writer);
		writer.WriteByte((byte)this.Pose);
		this.method_22(writer);
		this.method_24(writer);
		byte value = 0;
		GClass1295.AttachToMask(ref value, 0, this.IsGrounded);
		writer.WriteByte(value);
		this.method_26(writer);
		this.method_28(writer);
		this.method_30(writer);
		writer.WriteBool(this.LeftStance);
	}

	// Token: 0x0600BC16 RID: 48150 RVA: 0x0052E478 File Offset: 0x0052C678
	public void Deserialize(EFTReaderClass reader)
	{
		this.ClientTime = reader.ReadFloat();
		this.BodyPosition = reader.ReadVector3();
		this.method_1(reader);
		this.method_3(reader);
		this.method_5(reader);
		this.method_7(reader);
		this.method_9(reader);
		this.method_11(reader);
		this.method_13(reader);
		this.State = (EPlayerState)reader.ReadByte();
		this.method_15(reader);
		this.PhysicalCondition = (EPhysicalCondition)reader.ReadByte();
		this.method_17(reader);
		this.method_19(reader);
		this.method_21(reader);
		this.Pose = (EPlayerPose)reader.ReadByte();
		this.method_23(reader);
		this.method_25(reader);
		byte mask = reader.ReadByte();
		this.IsGrounded = GClass1295.AttachedToMask(mask, 0);
		this.method_27(reader);
		this.method_29(reader);
		this.method_31(reader);
		this.LeftStance = reader.ReadBool();
	}

	// Token: 0x0600BC17 RID: 48151 RVA: 0x001F48AC File Offset: 0x001F2AAC
	public void method_0(EFTWriterClass writer)
	{
		writer.WriteFloat(this.BodyRotation.x);
		writer.WriteShort(GClass1295.ScaleFloatToShort(this.BodyRotation.y, -90f, 90f));
	}

	// Token: 0x0600BC18 RID: 48152 RVA: 0x001F48DF File Offset: 0x001F2ADF
	public void method_1(EFTReaderClass reader)
	{
		this.BodyRotation = new Vector2(reader.ReadFloat(), GClass1295.ScaleShortToFloat(reader.ReadShort(), -90f, 90f));
	}

	// Token: 0x0600BC19 RID: 48153 RVA: 0x0052E554 File Offset: 0x0052C754
	public void method_2(EFTWriterClass writer)
	{
		GStruct120 gstruct = new GStruct120(GClass1295.ScaleFloatToByte(this.HeadRotation.x, -50f, 20f), GClass1295.ScaleFloatToByte(this.HeadRotation.y, -40f, 40f));
		gstruct.Serialize(writer);
	}

	// Token: 0x0600BC1A RID: 48154 RVA: 0x0052E5A4 File Offset: 0x0052C7A4
	public void method_3(EFTReaderClass reader)
	{
		GStruct120 gstruct = default(GStruct120);
		gstruct.Deserialize(reader);
		this.HeadRotation = new Vector2(GClass1295.ScaleByteToFloat(gstruct.x, -50f, 20f), GClass1295.ScaleByteToFloat(gstruct.y, -40f, 40f));
	}

	// Token: 0x0600BC1B RID: 48155 RVA: 0x0052E5F8 File Offset: 0x0052C7F8
	public void method_4(EFTWriterClass writer)
	{
		GClass1295.ScaleToVector2Byte(this.MovementDirection, -1f, 1f).Serialize(writer);
	}

	// Token: 0x0600BC1C RID: 48156 RVA: 0x0052E624 File Offset: 0x0052C824
	public void method_5(EFTReaderClass reader)
	{
		GStruct120 value = default(GStruct120);
		value.Deserialize(reader);
		this.MovementDirection = GClass1295.ScaleFromVector2Byte(value, -1f, 1f);
	}

	// Token: 0x0600BC1D RID: 48157 RVA: 0x0052E658 File Offset: 0x0052C858
	public void method_6(EFTWriterClass writer)
	{
		GClass1295.ScaleToVector3Short(this.Velocity, -25f, 25f).Serialize(writer);
	}

	// Token: 0x0600BC1E RID: 48158 RVA: 0x0052E684 File Offset: 0x0052C884
	public void method_7(EFTReaderClass reader)
	{
		GStruct123 value = default(GStruct123);
		value.Deserialize(reader);
		this.Velocity = GClass1295.ScaleFromVector3Short(value, -25f, 25f);
	}

	// Token: 0x0600BC1F RID: 48159 RVA: 0x001F4907 File Offset: 0x001F2B07
	public void method_8(EFTWriterClass writer)
	{
		writer.WriteByte(GClass1295.ScaleFloatToByte(this.Tilt, -5f, 5f));
	}

	// Token: 0x0600BC20 RID: 48160 RVA: 0x001F4924 File Offset: 0x001F2B24
	public void method_9(EFTReaderClass reader)
	{
		this.Tilt = GClass1295.ScaleByteToFloat(reader.ReadByte(), -5f, 5f);
	}

	// Token: 0x0600BC21 RID: 48161 RVA: 0x001F4941 File Offset: 0x001F2B41
	public void method_10(EFTWriterClass writer)
	{
		writer.WriteByte(GClass1295.ScaleIntToByte(this.Step, -1, 1));
	}

	// Token: 0x0600BC22 RID: 48162 RVA: 0x001F4956 File Offset: 0x001F2B56
	public void method_11(EFTReaderClass reader)
	{
		this.Step = GClass1295.ScaleByteToInt(reader.ReadByte(), -1, 1);
	}

	// Token: 0x0600BC23 RID: 48163 RVA: 0x001F496B File Offset: 0x001F2B6B
	public void method_12(EFTWriterClass writer)
	{
		writer.WriteByte(GClass1295.ScaleIntToByte(this.BlindFire, -1, 1));
	}

	// Token: 0x0600BC24 RID: 48164 RVA: 0x001F4980 File Offset: 0x001F2B80
	public void method_13(EFTReaderClass reader)
	{
		this.BlindFire = GClass1295.ScaleByteToInt(reader.ReadByte(), -1, 1);
	}

	// Token: 0x0600BC25 RID: 48165 RVA: 0x001F4995 File Offset: 0x001F2B95
	public void method_14(EFTWriterClass writer)
	{
		writer.WriteByte((byte)this.StateAnimatorIndex);
	}

	// Token: 0x0600BC26 RID: 48166 RVA: 0x001F49A4 File Offset: 0x001F2BA4
	public void method_15(EFTReaderClass reader)
	{
		this.StateAnimatorIndex = (int)reader.ReadByte();
	}

	// Token: 0x0600BC27 RID: 48167 RVA: 0x001F49B2 File Offset: 0x001F2BB2
	public void method_16(EFTWriterClass writer)
	{
		writer.WriteByte(GClass1295.ScaleFloatToByte(this.MovementSpeed, 0f, 1f));
	}

	// Token: 0x0600BC28 RID: 48168 RVA: 0x001F49CF File Offset: 0x001F2BCF
	public void method_17(EFTReaderClass reader)
	{
		this.MovementSpeed = GClass1295.ScaleByteToFloat(reader.ReadByte(), 0f, 1f);
	}

	// Token: 0x0600BC29 RID: 48169 RVA: 0x001F49EC File Offset: 0x001F2BEC
	public void method_18(EFTWriterClass writer)
	{
		writer.WriteByte(GClass1295.ScaleFloatToByte(this.SprintSpeed, 0f, 1f));
	}

	// Token: 0x0600BC2A RID: 48170 RVA: 0x001F4A09 File Offset: 0x001F2C09
	public void method_19(EFTReaderClass reader)
	{
		this.SprintSpeed = GClass1295.ScaleByteToFloat(reader.ReadByte(), 0f, 1f);
	}

	// Token: 0x0600BC2B RID: 48171 RVA: 0x001F4A26 File Offset: 0x001F2C26
	public void method_20(EFTWriterClass writer)
	{
		writer.WriteByte(GClass1295.ScaleFloatToByte(this.MaxSpeed, 0f, 1f));
	}

	// Token: 0x0600BC2C RID: 48172 RVA: 0x001F4A43 File Offset: 0x001F2C43
	public void method_21(EFTReaderClass reader)
	{
		this.MaxSpeed = GClass1295.ScaleByteToFloat(reader.ReadByte(), 0f, 1f);
	}

	// Token: 0x0600BC2D RID: 48173 RVA: 0x001F4A60 File Offset: 0x001F2C60
	public void method_22(EFTWriterClass writer)
	{
		writer.WriteByte(GClass1295.ScaleFloatToByte(this.PoseLevel, 0f, 1f));
	}

	// Token: 0x0600BC2E RID: 48174 RVA: 0x001F4A7D File Offset: 0x001F2C7D
	public void method_23(EFTReaderClass reader)
	{
		this.PoseLevel = GClass1295.ScaleByteToFloat(reader.ReadByte(), 0f, 1f);
	}

	// Token: 0x0600BC2F RID: 48175 RVA: 0x001F4A9A File Offset: 0x001F2C9A
	public void method_24(EFTWriterClass writer)
	{
		writer.WriteByte(GClass1295.ScaleFloatToByte(this.InHandsObjectOverlap, 0f, 1f));
	}

	// Token: 0x0600BC30 RID: 48176 RVA: 0x001F4AB7 File Offset: 0x001F2CB7
	public void method_25(EFTReaderClass reader)
	{
		this.InHandsObjectOverlap = GClass1295.ScaleByteToFloat(reader.ReadByte(), 0f, 1f);
	}

	// Token: 0x0600BC31 RID: 48177 RVA: 0x001F4AD4 File Offset: 0x001F2CD4
	public void method_26(EFTWriterClass writer)
	{
		writer.WriteByte(GClass1295.ScaleFloatToByte(this.JumpHeight, -10f, 10f));
	}

	// Token: 0x0600BC32 RID: 48178 RVA: 0x001F4AF1 File Offset: 0x001F2CF1
	public void method_27(EFTReaderClass reader)
	{
		this.JumpHeight = GClass1295.ScaleByteToFloat(reader.ReadByte(), -10f, 10f);
	}

	// Token: 0x0600BC33 RID: 48179 RVA: 0x001F4B0E File Offset: 0x001F2D0E
	public void method_28(EFTWriterClass writer)
	{
		writer.WriteByte(GClass1295.ScaleFloatToByte(this.FallHeight, 0f, 10f));
	}

	// Token: 0x0600BC34 RID: 48180 RVA: 0x001F4B2B File Offset: 0x001F2D2B
	public void method_29(EFTReaderClass reader)
	{
		this.FallHeight = GClass1295.ScaleByteToFloat(reader.ReadByte(), 0f, 10f);
	}

	// Token: 0x0600BC35 RID: 48181 RVA: 0x001F4B48 File Offset: 0x001F2D48
	public void method_30(EFTWriterClass writer)
	{
		writer.WriteByte(GClass1295.ScaleFloatToByte(this.FallTime, 0f, 5f));
	}

	// Token: 0x0600BC36 RID: 48182 RVA: 0x001F4B65 File Offset: 0x001F2D65
	public void method_31(EFTReaderClass reader)
	{
		this.FallTime = GClass1295.ScaleByteToFloat(reader.ReadByte(), 0f, 5f);
	}

	// Token: 0x0600BC37 RID: 48183 RVA: 0x0052E6B8 File Offset: 0x0052C8B8
	public static GStruct329 Interpolate(GStruct329 fromSnapshot, GStruct329 toSnapshot, float t)
	{
		Quaternion a = Quaternion.AngleAxis(fromSnapshot.BodyRotation.x, Vector3.up);
		Quaternion b = Quaternion.AngleAxis(toSnapshot.BodyRotation.x, Vector3.up);
		return new GStruct329
		{
			WorldTime = Mathf.Lerp(fromSnapshot.WorldTime, toSnapshot.WorldTime, t),
			BodyPosition = Vector3.Lerp(fromSnapshot.BodyPosition, toSnapshot.BodyPosition, t),
			HeadRotation = Vector3.Lerp(fromSnapshot.HeadRotation, toSnapshot.HeadRotation, t),
			AimRotation = Mathf.Lerp(fromSnapshot.BodyRotation.y, toSnapshot.BodyRotation.y, t),
			FootRotation = Quaternion.Lerp(a, b, t),
			MovementDirection = Vector2.Lerp(fromSnapshot.MovementDirection, toSnapshot.MovementDirection, t),
			Velocity = Vector3.Lerp(fromSnapshot.Velocity, toSnapshot.Velocity, t),
			Tilt = Mathf.Lerp(fromSnapshot.Tilt, toSnapshot.Tilt, t),
			Step = toSnapshot.Step,
			BlindFire = toSnapshot.BlindFire,
			State = toSnapshot.State,
			PhysicalCondition = toSnapshot.PhysicalCondition,
			StateAnimatorIndex = toSnapshot.StateAnimatorIndex,
			MovementSpeed = Mathf.Lerp(fromSnapshot.MovementSpeed, toSnapshot.MovementSpeed, t),
			SprintSpeed = Mathf.Lerp(fromSnapshot.SprintSpeed, toSnapshot.SprintSpeed, t),
			MaxSpeed = fromSnapshot.MaxSpeed,
			Pose = fromSnapshot.Pose,
			PoseLevel = Mathf.Lerp(fromSnapshot.PoseLevel, toSnapshot.PoseLevel, t),
			InHandsObjectOverlap = Mathf.Lerp(fromSnapshot.InHandsObjectOverlap, toSnapshot.InHandsObjectOverlap, t),
			IsGrounded = toSnapshot.IsGrounded,
			JumpHeight = fromSnapshot.JumpHeight,
			FallHeight = fromSnapshot.FallHeight,
			FallTime = fromSnapshot.FallTime,
			LeftStance = toSnapshot.LeftStance
		};
	}

	// Token: 0x04009647 RID: 38471
	[CompilerGenerated]
	[NonSerialized]
	public double Double_0;

	// Token: 0x04009648 RID: 38472
	[CompilerGenerated]
	[NonSerialized]
	public double Double_1;

	// Token: 0x04009649 RID: 38473
	public float ClientTime;

	// Token: 0x0400964A RID: 38474
	public float WorldTime;

	// Token: 0x0400964B RID: 38475
	public Vector3 BodyPosition;

	// Token: 0x0400964C RID: 38476
	public Vector2 BodyRotation;

	// Token: 0x0400964D RID: 38477
	public Vector2 HeadRotation;

	// Token: 0x0400964E RID: 38478
	public Vector2 MovementDirection;

	// Token: 0x0400964F RID: 38479
	public Vector3 Velocity;

	// Token: 0x04009650 RID: 38480
	public float Tilt;

	// Token: 0x04009651 RID: 38481
	public int Step;

	// Token: 0x04009652 RID: 38482
	public int BlindFire;

	// Token: 0x04009653 RID: 38483
	public int StateAnimatorIndex;

	// Token: 0x04009654 RID: 38484
	public EPlayerState State;

	// Token: 0x04009655 RID: 38485
	public EPhysicalCondition PhysicalCondition;

	// Token: 0x04009656 RID: 38486
	public float MovementSpeed;

	// Token: 0x04009657 RID: 38487
	public float SprintSpeed;

	// Token: 0x04009658 RID: 38488
	public float MaxSpeed;

	// Token: 0x04009659 RID: 38489
	public EPlayerPose Pose;

	// Token: 0x0400965A RID: 38490
	public float PoseLevel;

	// Token: 0x0400965B RID: 38491
	public float InHandsObjectOverlap;

	// Token: 0x0400965C RID: 38492
	public bool IsGrounded;

	// Token: 0x0400965D RID: 38493
	public float JumpHeight;

	// Token: 0x0400965E RID: 38494
	public float FallHeight;

	// Token: 0x0400965F RID: 38495
	public float FallTime;

	// Token: 0x04009660 RID: 38496
	public bool LeftStance;

	// Token: 0x04009661 RID: 38497
	public float AimRotation;

	// Token: 0x04009662 RID: 38498
	public Quaternion FootRotation;

	// Token: 0x04009663 RID: 38499
	[NonSerialized]
	public const float Float_0 = -90f;

	// Token: 0x04009664 RID: 38500
	[NonSerialized]
	public const float Float_1 = 90f;

	// Token: 0x04009665 RID: 38501
	[NonSerialized]
	public const float Float_2 = -50f;

	// Token: 0x04009666 RID: 38502
	[NonSerialized]
	public const float Float_3 = 20f;

	// Token: 0x04009667 RID: 38503
	[NonSerialized]
	public const float Float_4 = -40f;

	// Token: 0x04009668 RID: 38504
	[NonSerialized]
	public const float Float_5 = 40f;

	// Token: 0x04009669 RID: 38505
	[NonSerialized]
	public const float Float_6 = -1f;

	// Token: 0x0400966A RID: 38506
	[NonSerialized]
	public const float Float_7 = 1f;

	// Token: 0x0400966B RID: 38507
	[NonSerialized]
	public const float Float_8 = -25f;

	// Token: 0x0400966C RID: 38508
	[NonSerialized]
	public const float Float_9 = 25f;

	// Token: 0x0400966D RID: 38509
	[NonSerialized]
	public const float Float_10 = -5f;

	// Token: 0x0400966E RID: 38510
	[NonSerialized]
	public const float Float_11 = 5f;

	// Token: 0x0400966F RID: 38511
	[NonSerialized]
	public const int Int_0 = -1;

	// Token: 0x04009670 RID: 38512
	[NonSerialized]
	public const int Int_1 = 1;

	// Token: 0x04009671 RID: 38513
	[NonSerialized]
	public const int Int_2 = -1;

	// Token: 0x04009672 RID: 38514
	[NonSerialized]
	public const int Int_3 = 1;

	// Token: 0x04009673 RID: 38515
	[NonSerialized]
	public const float Float_12 = 0f;

	// Token: 0x04009674 RID: 38516
	[NonSerialized]
	public const float Float_13 = 1f;

	// Token: 0x04009675 RID: 38517
	[NonSerialized]
	public const float Float_14 = 0f;

	// Token: 0x04009676 RID: 38518
	[NonSerialized]
	public const float Float_15 = 1f;

	// Token: 0x04009677 RID: 38519
	[NonSerialized]
	public const float Float_16 = 0f;

	// Token: 0x04009678 RID: 38520
	[NonSerialized]
	public const float Float_17 = 1f;

	// Token: 0x04009679 RID: 38521
	[NonSerialized]
	public const float Float_18 = -10f;

	// Token: 0x0400967A RID: 38522
	[NonSerialized]
	public const float Float_19 = 10f;

	// Token: 0x0400967B RID: 38523
	[NonSerialized]
	public const float Float_20 = 0f;

	// Token: 0x0400967C RID: 38524
	[NonSerialized]
	public const float Float_21 = 10f;

	// Token: 0x0400967D RID: 38525
	[NonSerialized]
	public const float Float_22 = 0f;

	// Token: 0x0400967E RID: 38526
	[NonSerialized]
	public const float Float_23 = 5f;
}
