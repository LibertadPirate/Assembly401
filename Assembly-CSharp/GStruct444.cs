using System;
using EFT.NetworkPackets;
using UnityEngine;

// Token: 0x02001D48 RID: 7496
public struct GStruct444
{
	// Token: 0x170027A7 RID: 10151
	// (get) Token: 0x0600E591 RID: 58769 RVA: 0x00210B5A File Offset: 0x0020ED5A
	public bool HasHitSomething
	{
		get
		{
			return this.HittedId != -1;
		}
	}

	// Token: 0x0600E592 RID: 58770 RVA: 0x005A98BC File Offset: 0x005A7ABC
	public override string ToString()
	{
		return string.Format("AmmoTemplateId: {0}, BodyPart: {1}, FragmentId: {2}, HittedId: {3}, Damage: {4}, PenetrationPower: {5}, ArmorDamage: {6}, StaminaBurnRate: {7}", new object[]
		{
			this.AmmoId,
			this.BodyPart,
			this.FragmentId,
			this.HittedId,
			this.Damage,
			this.PenetrationPower,
			this.ArmorDamage,
			this.StaminaBurnRate
		});
	}

	// Token: 0x0400ADA5 RID: 44453
	public const int EMPTY_ID = -1;

	// Token: 0x0400ADA6 RID: 44454
	public Vector3 HitPosition;

	// Token: 0x0400ADA7 RID: 44455
	public bool AvoidAdditionalDamage;

	// Token: 0x0400ADA8 RID: 44456
	public float Damage;

	// Token: 0x0400ADA9 RID: 44457
	public int AmmoId;

	// Token: 0x0400ADAA RID: 44458
	public byte FragmentId;

	// Token: 0x0400ADAB RID: 44459
	public EHitType HitType;

	// Token: 0x0400ADAC RID: 44460
	public int HittedId;

	// Token: 0x0400ADAD RID: 44461
	public int FireIndex;

	// Token: 0x0400ADAE RID: 44462
	public EBodyPart BodyPart;

	// Token: 0x0400ADAF RID: 44463
	public EBodyPartColliderType BodyPartColliderType;

	// Token: 0x0400ADB0 RID: 44464
	public EArmorPlateCollider ArmorPlateCollider;

	// Token: 0x0400ADB1 RID: 44465
	public ulong ServerFrame;

	// Token: 0x0400ADB2 RID: 44466
	public float PenetrationPower;

	// Token: 0x0400ADB3 RID: 44467
	public float ArmorDamage;

	// Token: 0x0400ADB4 RID: 44468
	public GStruct385[] ShotTrajectoryParts;

	// Token: 0x0400ADB5 RID: 44469
	public float HitCos;

	// Token: 0x0400ADB6 RID: 44470
	public int Seed;

	// Token: 0x0400ADB7 RID: 44471
	public float TimeStamp;

	// Token: 0x0400ADB8 RID: 44472
	public float StaminaBurnRate;

	// Token: 0x0400ADB9 RID: 44473
	public string NullableHitArmorID;
}
