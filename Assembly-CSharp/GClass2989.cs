using System;
using BitPacking;
using EFT.NetworkPackets;

// Token: 0x0200180C RID: 6156
public abstract class GClass2989
{
	// Token: 0x0600C1CC RID: 49612 RVA: 0x005406A8 File Offset: 0x0053E8A8
	public static void Serialize(this ISerializer writer, ref GStruct379 knifeHitInfo)
	{
		writer.Serialize(ref knifeHitInfo.TimeStamp);
		writer.Serialize(ref knifeHitInfo.HittedId);
		writer.Serialize<EHitType>(ref knifeHitInfo.HitType);
		writer.Serialize<EBodyPart>(ref knifeHitInfo.EBodyPart);
		writer.Serialize<EBodyPartColliderType>(ref knifeHitInfo.EColliderType);
		short armorPlateCollider = (short)knifeHitInfo.ArmorPlateCollider;
		writer.Serialize(ref armorPlateCollider);
		knifeHitInfo.ArmorPlateCollider = (EArmorPlateCollider)armorPlateCollider;
		int num = (int)knifeHitInfo.ServerFrame;
		writer.SerializeLimitedInt32(ref num, 0, 2097151, BitPackingTag.HandsChangePacket18);
		knifeHitInfo.ServerFrame = (ulong)((long)num);
		writer.Serialize(ref knifeHitInfo.HitPosition);
		writer.Serialize(ref knifeHitInfo.IsStab);
	}
}
