using System;
using BitPacking;

// Token: 0x0200181B RID: 6171
public abstract class GClass3004
{
	// Token: 0x0600C1DE RID: 49630 RVA: 0x00541098 File Offset: 0x0053F298
	public static void Serialize(this ISerializer stream, ref GStruct386 sideEffectUpdate)
	{
		stream.SerializeLimitedString(ref sideEffectUpdate.Id, ' ', 'z', BitPackingTag.PoisonUpdateId, new uint?(1600U));
		stream.SerializeLimitedFloat(ref sideEffectUpdate.Resource, 0f, 100f, 1f, BitPackingTag.PoisonUpdateResource);
	}
}
