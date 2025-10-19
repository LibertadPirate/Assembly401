using System;
using BitPacking;
using EFT;
using EFT.NetworkPackets;

// Token: 0x0200181E RID: 6174
public abstract class GClass3007
{
	// Token: 0x0600C1E1 RID: 49633 RVA: 0x005411B8 File Offset: 0x0053F3B8
	public static void Serialize(this ISerializer stream, ref GStruct370 dHitInfo)
	{
		stream.SerializeLimitedInt32(ref dHitInfo.Damage, 0, 2000, BitPackingTag.DetailedHitInfo0);
		stream.SerializeLimitedInt32(ref dHitInfo.Absorbed, 0, 500, BitPackingTag.DetailedHitInfo1);
		stream.Serialize<EBodyPart>(ref dHitInfo.Part);
		stream.Serialize<EHitSpecial>(ref dHitInfo.Special);
		stream.SerializeLimitedInt32(ref dHitInfo.StaminaLoss, 0, 255, BitPackingTag.DetailedHitInfo4);
		stream.Serialize<EDamageType>(ref dHitInfo.DamageType);
	}
}
