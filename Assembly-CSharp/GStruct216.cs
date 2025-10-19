using System;
using BitPacking;

// Token: 0x020010DF RID: 4319
public struct GStruct216
{
	// Token: 0x060086C4 RID: 34500 RVA: 0x001D196A File Offset: 0x001CFB6A
	public bool Equals(GStruct216 other)
	{
		return object.Equals(this.Id, other.Id);
	}

	// Token: 0x060086C5 RID: 34501 RVA: 0x001D1987 File Offset: 0x001CFB87
	public override int GetHashCode()
	{
		return this.Id.GetHashCode();
	}

	// Token: 0x060086C6 RID: 34502 RVA: 0x001D1994 File Offset: 0x001CFB94
	public void Serialize(GInterface131 writer)
	{
		writer.Write(this.HasInteraction);
		if (this.HasInteraction)
		{
			writer.WriteLimitedInt32(this.Id, 0, 512, BitPackingTag.InteractWithTripwire);
		}
	}

	// Token: 0x060086C7 RID: 34503 RVA: 0x001D19C1 File Offset: 0x001CFBC1
	public void Deserialize(IDataReader reader)
	{
		if (!reader.ReadBool())
		{
			return;
		}
		this.HasInteraction = true;
		this.Id = reader.ReadLimitedInt32(0, 512);
	}

	// Token: 0x04007060 RID: 28768
	public bool HasInteraction;

	// Token: 0x04007061 RID: 28769
	public int Id;
}
