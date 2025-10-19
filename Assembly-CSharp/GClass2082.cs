using System;
using System.Collections.Generic;
using Comfort.Common;
using EFT;
using EFT.Ballistics;
using EFT.NetworkPackets;
using UnityEngine;

// Token: 0x020010F6 RID: 4342
public abstract class GClass2082
{
	// Token: 0x06008725 RID: 34597 RVA: 0x0048E41C File Offset: 0x0048C61C
	public static GStruct385[] smethod_0(EftBulletClass shot)
	{
		List<GStruct385> list = new List<GStruct385>();
		do
		{
			bool hitObstacleAtTheEnd = shot.HittedBallisticCollider != null && !(shot.HittedBallisticCollider is BodyPartCollider);
			GStruct385 item = new GStruct385
			{
				StartVelocity = shot.StartVelocity,
				StartPosition = shot.StartPosition,
				BulletMassGram = shot.BulletMassGram,
				BulletDiameterMilimeters = shot.BulletDiameterMilimeters,
				BallisticCoefficient = shot.BallisticCoefficient,
				Duration = shot.TimeSinceShot,
				HitObstacleAtTheEnd = hitObstacleAtTheEnd
			};
			list.Add(item);
			if ((shot = shot.Parent) == null)
			{
				break;
			}
		}
		while (list.Count <= 64);
		if (list.Count > 64)
		{
			Debug.LogError("too many shotTrajectoryParts");
		}
		GStruct385[] array = new GStruct385[list.Count];
		for (int i = 0; i < list.Count; i++)
		{
			array[list.Count - i - 1] = list[i];
		}
		return array;
	}

	// Token: 0x06008726 RID: 34598 RVA: 0x0048E530 File Offset: 0x0048C730
	public static GStruct444 GetShotInfo(this EftBulletClass shot)
	{
		BallisticCollider hittedBallisticCollider = shot.HittedBallisticCollider;
		BodyPartCollider bodyPartCollider = hittedBallisticCollider as BodyPartCollider;
		ArmorPlateCollider armorPlateCollider = hittedBallisticCollider as ArmorPlateCollider;
		EHitType hitType = EHitType.Default;
		int num = -1;
		if (bodyPartCollider == null && hittedBallisticCollider != null)
		{
			switch (hittedBallisticCollider.HitType)
			{
			case EHitType.Lamp:
				hitType = EHitType.Lamp;
				num = hittedBallisticCollider.NetId;
				break;
			case EHitType.Window:
				hitType = EHitType.Window;
				num = hittedBallisticCollider.NetId;
				break;
			case EHitType.Btr:
				hitType = EHitType.Btr;
				num = hittedBallisticCollider.NetId;
				break;
			case EHitType.Tripwire:
				hitType = EHitType.Tripwire;
				num = hittedBallisticCollider.NetId;
				break;
			case EHitType.Event:
				hitType = EHitType.Event;
				num = hittedBallisticCollider.NetId;
				break;
			}
		}
		GStruct444 result = default(GStruct444);
		result.AmmoId = ((shot.Ammo != null) ? shot.Ammo.Id.GetHashCode() : 0);
		AmmoItemClass ammoItemClass = shot.Ammo as AmmoItemClass;
		result.StaminaBurnRate = ((ammoItemClass != null) ? ammoItemClass.StaminaBurnRate : 0f);
		result.FragmentId = (byte)shot.FragmentIndex;
		result.HitType = hitType;
		result.HittedId = ((bodyPartCollider == null || bodyPartCollider.Player == null) ? num : bodyPartCollider.Player.Id);
		result.BodyPart = ((bodyPartCollider == null) ? EBodyPart.Common : bodyPartCollider.BodyPartType);
		result.BodyPartColliderType = ((bodyPartCollider != null) ? bodyPartCollider.BodyPartColliderType : EBodyPartColliderType.None);
		result.ArmorPlateCollider = ((armorPlateCollider != null) ? armorPlateCollider.ArmorPlateColliderType : ((EArmorPlateCollider)0));
		result.HitPosition = shot.HitPoint;
		result.Damage = (shot.AvoidAdditionalDamage ? 0f : shot.Damage);
		result.PenetrationPower = shot.PenetrationPower;
		result.ArmorDamage = shot.ArmorDamage;
		result.ShotTrajectoryParts = GClass2082.smethod_0(shot);
		result.HitCos = shot.HitCosDirectionToNormal;
		result.Seed = shot.RandomSeed;
		result.FireIndex = shot.FireIndex;
		MongoID? hitArmorItemID = shot.HitArmorItemID;
		result.NullableHitArmorID = ((hitArmorItemID != null) ? hitArmorItemID.GetValueOrDefault() : null);
		result.ServerFrame = (ulong)((long)Singleton<AbstractGame>.Instance.LastServerFrameId);
		result.TimeStamp = ((bodyPartCollider == null || bodyPartCollider.playerBridge == null) ? Singleton<AbstractGame>.Instance.LastServerTimeStamp : bodyPartCollider.playerBridge.WorldTime);
		return result;
	}
}
