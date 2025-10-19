using System;
using BitPacking;
using EFT.InventoryLogic;

// Token: 0x020010F8 RID: 4344
public struct GStruct236
{
	// Token: 0x0600872D RID: 34605 RVA: 0x001D2173 File Offset: 0x001D0373
	public static void DeserializeDiffUsing(IDataReader reader, ref GStruct236 fireModePacket)
	{
		fireModePacket.ChangeFireMode = reader.ReadBool();
		if (fireModePacket.ChangeFireMode)
		{
			fireModePacket.FireMode = (Weapon.EFireMode)reader.ReadLimitedInt32(0, 4);
		}
	}

	// Token: 0x0600872E RID: 34606 RVA: 0x001D2198 File Offset: 0x001D0398
	public static void SerializeDiffUsing(GInterface131 writer, GStruct236 fireModePacket)
	{
		writer.Write(fireModePacket.ChangeFireMode);
		if (fireModePacket.ChangeFireMode)
		{
			writer.WriteLimitedInt32((int)fireModePacket.FireMode, 0, 4, BitPackingTag.HandsChangePacket13);
		}
	}

	// Token: 0x0600872F RID: 34607 RVA: 0x001D21BE File Offset: 0x001D03BE
	public override string ToString()
	{
		return string.Format("ChangeFireMode: {0}, FireMode: {1}", this.ChangeFireMode, this.FireMode);
	}

	// Token: 0x040070CB RID: 28875
	public bool ChangeFireMode;

	// Token: 0x040070CC RID: 28876
	public Weapon.EFireMode FireMode;
}
