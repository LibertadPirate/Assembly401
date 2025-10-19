using System;

// Token: 0x020010E4 RID: 4324
public struct GStruct221
{
	// Token: 0x060086DE RID: 34526 RVA: 0x001D1BC4 File Offset: 0x001CFDC4
	public bool Equals(GStruct221 other)
	{
		return string.Equals(this.ItemId, other.ItemId) && string.Equals(this.ZoneId, other.ZoneId);
	}

	// Token: 0x060086DF RID: 34527 RVA: 0x001D1BEC File Offset: 0x001CFDEC
	public override bool Equals(object obj)
	{
		return obj != null && obj is GStruct221 && this.Equals((GStruct221)obj);
	}

	// Token: 0x060086E0 RID: 34528 RVA: 0x001D1C09 File Offset: 0x001CFE09
	public override int GetHashCode()
	{
		return this.ZoneId.GetHashCode() * 1973 ^ this.ItemId.GetHashCode();
	}

	// Token: 0x060086E1 RID: 34529 RVA: 0x001D1C28 File Offset: 0x001CFE28
	public void Serialize(GInterface131 writer)
	{
		writer.Write(this.Successful);
		if (this.Successful)
		{
			writer.Write(this.ItemId);
			writer.Write(this.ZoneId);
		}
	}

	// Token: 0x060086E2 RID: 34530 RVA: 0x0048D488 File Offset: 0x0048B688
	public void Deserialize(IDataReader reader)
	{
		this.Successful = reader.ReadBool();
		if (this.Successful)
		{
			this.ItemId = reader.ReadString(new uint?(1600U));
			this.ZoneId = reader.ReadString(new uint?(1600U));
		}
	}

	// Token: 0x04007073 RID: 28787
	public bool Successful;

	// Token: 0x04007074 RID: 28788
	public string ItemId;

	// Token: 0x04007075 RID: 28789
	public string ZoneId;
}
