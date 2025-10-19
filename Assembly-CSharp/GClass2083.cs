using System;
using Comfort.Common;
using EFT;
using EFT.Ballistics;
using EFT.NetworkPackets;

// Token: 0x02001107 RID: 4359
public abstract class GClass2083
{
	// Token: 0x0600874E RID: 34638 RVA: 0x0048F718 File Offset: 0x0048D918
	public static void AddHit(this GStruct380 knifePacket, Player.GStruct182 hit, BallisticCollider ballisticCollider, ShotInfoClass playerHit, Player.EKickType hitType)
	{
		GStruct379 item = new GStruct379
		{
			IsStab = (hitType == Player.EKickType.Stab),
			HitType = EHitType.Default
		};
		if (ballisticCollider == null)
		{
			item.HittedId = -1;
		}
		else
		{
			BodyPartCollider bodyPartCollider = ballisticCollider as BodyPartCollider;
			if (bodyPartCollider != null)
			{
				ArmorPlateCollider armorPlateCollider = bodyPartCollider as ArmorPlateCollider;
				if (armorPlateCollider != null)
				{
					item.ArmorPlateCollider = armorPlateCollider.ArmorPlateColliderType;
				}
				item.EColliderType = bodyPartCollider.BodyPartColliderType;
				item.EBodyPart = bodyPartCollider.BodyPartType;
				item.HittedId = bodyPartCollider.playerBridge.iPlayer.Id;
				item.ServerFrame = (ulong)((long)Singleton<AbstractGame>.Instance.LastServerFrameId);
				item.TimeStamp = Singleton<AbstractGame>.Instance.LastServerTimeStamp;
			}
			else
			{
				switch (ballisticCollider.HitType)
				{
				case EHitType.Lamp:
					item.HitType = EHitType.Lamp;
					item.HittedId = ballisticCollider.NetId;
					break;
				case EHitType.Window:
					item.HitType = EHitType.Window;
					item.HittedId = ballisticCollider.NetId;
					break;
				case EHitType.Btr:
					item.HitType = EHitType.Btr;
					item.HittedId = ballisticCollider.NetId;
					break;
				case EHitType.Tripwire:
					item.HitType = EHitType.Tripwire;
					item.HittedId = ballisticCollider.NetId;
					break;
				case EHitType.Event:
					item.HitType = EHitType.Event;
					item.HittedId = ballisticCollider.NetId;
					break;
				default:
					item.HittedId = -1;
					break;
				}
			}
		}
		item.HitPosition = hit.point;
		knifePacket.HitsForApproval.Add(item);
	}
}
