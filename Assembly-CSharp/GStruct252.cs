using System;
using BitPacking;

// Token: 0x02001109 RID: 4361
public struct GStruct252
{
	// Token: 0x06008751 RID: 34641 RVA: 0x0048F91C File Offset: 0x0048DB1C
	public void Serialize(GInterface131 writer)
	{
		if (this.CommandBytes != null && this.CommandBytes.Length != 0)
		{
			writer.Write(true);
			writer.WriteBytesAndSize(this.CommandBytes);
			writer.WriteLimitedInt32((int)this.CallbackId, 0, 2047, BitPackingTag.HandsChangePacket21);
			writer.Write(this.InventoryHashSum);
			return;
		}
		writer.Write(false);
	}

	// Token: 0x06008752 RID: 34642 RVA: 0x001D2344 File Offset: 0x001D0544
	public void Deserialize(IDataReader reader)
	{
		if (reader.ReadBool())
		{
			this.CommandBytes = reader.ReadBytesAlloc(new uint?(1600U));
			this.CallbackId = (uint)reader.ReadLimitedInt32(0, 2047);
			this.InventoryHashSum = reader.ReadInt32();
		}
	}

	// Token: 0x0400711E RID: 28958
	[NonSerialized]
	public const int Int_0 = 2047;

	// Token: 0x0400711F RID: 28959
	public byte[] CommandBytes;

	// Token: 0x04007120 RID: 28960
	public uint CallbackId;

	// Token: 0x04007121 RID: 28961
	public int InventoryHashSum;
}
