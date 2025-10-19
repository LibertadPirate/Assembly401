using System;

// Token: 0x020010EB RID: 4331
public struct GStruct228
{
	// Token: 0x060086FE RID: 34558 RVA: 0x001D1E7B File Offset: 0x001D007B
	public bool Equals(GStruct228 other)
	{
		return this.Interact == other.Interact && string.Equals(this.LootId, other.LootId) && this.CallbackId == other.CallbackId;
	}

	// Token: 0x060086FF RID: 34559 RVA: 0x001D1EAE File Offset: 0x001D00AE
	public override bool Equals(object obj)
	{
		return obj != null && obj is GStruct228 && this.Equals((GStruct228)obj);
	}

	// Token: 0x06008700 RID: 34560 RVA: 0x001D1ECB File Offset: 0x001D00CB
	public override int GetHashCode()
	{
		return (this.Interact.GetHashCode() * 397 ^ ((this.LootId != null) ? this.LootId.GetHashCode() : 0)) * 397 ^ (int)this.CallbackId;
	}

	// Token: 0x06008701 RID: 34561 RVA: 0x001D1F02 File Offset: 0x001D0102
	public void Serialize(GInterface131 writer)
	{
		writer.Write(this.Interact);
		if (this.Interact)
		{
			writer.Write(this.LootId);
			writer.Write(this.CallbackId);
		}
	}

	// Token: 0x06008702 RID: 34562 RVA: 0x001D1F30 File Offset: 0x001D0130
	public void Deserialize(IDataReader reader)
	{
		this.Interact = reader.ReadBool();
		if (this.Interact)
		{
			this.LootId = reader.ReadString(new uint?(1600U));
			this.CallbackId = reader.ReadUInt32();
		}
	}

	// Token: 0x04007090 RID: 28816
	public bool Interact;

	// Token: 0x04007091 RID: 28817
	public string LootId;

	// Token: 0x04007092 RID: 28818
	public uint CallbackId;
}
