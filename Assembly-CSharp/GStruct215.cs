using System;
using BitPacking;
using EFT;

// Token: 0x020010DE RID: 4318
public struct GStruct215
{
	// Token: 0x060086BF RID: 34495 RVA: 0x001D18F5 File Offset: 0x001CFAF5
	public bool Equals(GStruct215 other)
	{
		return this.EInteractionType == other.EInteractionType && string.Equals(this.Id, other.Id) && this.Execute == other.Execute;
	}

	// Token: 0x060086C0 RID: 34496 RVA: 0x001D1928 File Offset: 0x001CFB28
	public override bool Equals(object obj)
	{
		return obj != null && obj is GStruct215 && this.Equals((GStruct215)obj);
	}

	// Token: 0x060086C1 RID: 34497 RVA: 0x001D1945 File Offset: 0x001CFB45
	public override int GetHashCode()
	{
		return (int)(this.EInteractionType * (EInteractionType)397 ^ (EInteractionType)((this.Id != null) ? this.Id.GetHashCode() : 0));
	}

	// Token: 0x060086C2 RID: 34498 RVA: 0x0048D12C File Offset: 0x0048B32C
	public void Serialize(GInterface131 writer)
	{
		writer.Write(this.HasInteraction);
		if (this.HasInteraction)
		{
			writer.WriteLimitedInt32((int)this.EInteractionType, 0, 4, BitPackingTag.InteractWithDoorPacket0);
			writer.Write(this.Id);
			writer.WriteLimitedInt32((int)this.Execute, 0, 2, BitPackingTag.InteractWithDoorPacket1);
		}
		if (this.EInteractionType == EInteractionType.Unlock)
		{
			writer.WriteLimitedString(this.ItemId, ' ', 'z', BitPackingTag.EInteractionTypeItemId, new uint?(1600U));
		}
	}

	// Token: 0x060086C3 RID: 34499 RVA: 0x0048D1A4 File Offset: 0x0048B3A4
	public void Deserialize(IDataReader reader)
	{
		if (reader.ReadBool())
		{
			this.HasInteraction = true;
			this.EInteractionType = (EInteractionType)reader.ReadLimitedInt32(0, 4);
			this.Id = reader.ReadString(new uint?(1600U));
			this.Execute = (EInteractionStage)reader.ReadLimitedInt32(0, 2);
			if (this.EInteractionType == EInteractionType.Unlock)
			{
				this.ItemId = reader.ReadLimitedString(' ', 'z', new uint?(1600U));
			}
		}
	}

	// Token: 0x0400705B RID: 28763
	public bool HasInteraction;

	// Token: 0x0400705C RID: 28764
	public EInteractionType EInteractionType;

	// Token: 0x0400705D RID: 28765
	public EInteractionStage Execute;

	// Token: 0x0400705E RID: 28766
	public string Id;

	// Token: 0x0400705F RID: 28767
	public string ItemId;
}
