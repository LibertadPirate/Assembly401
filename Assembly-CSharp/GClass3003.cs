using System;
using BitPacking;

// Token: 0x0200181A RID: 6170
public abstract class GClass3003
{
	// Token: 0x0600C1DD RID: 49629 RVA: 0x0054104C File Offset: 0x0053F24C
	public static void Serialize(this ISerializer stream, ref GStruct366 armorUpdate)
	{
		stream.SerializeLimitedString(ref armorUpdate.Id, ' ', 'z', BitPackingTag.ArmorUpdateId, new uint?(1600U));
		stream.SerializeLimitedFloat(ref armorUpdate.Durability, 0f, 120f, 0.1f, BitPackingTag.ArmorUpdateDurability);
	}
}
