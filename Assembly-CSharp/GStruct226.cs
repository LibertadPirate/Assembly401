using System;

// Token: 0x020010E9 RID: 4329
public struct GStruct226
{
	// Token: 0x060086F5 RID: 34549 RVA: 0x001D1D3A File Offset: 0x001CFF3A
	public bool Equals(GStruct226 other)
	{
		return object.Equals(this.Inventory, other.Inventory) && object.Equals(this.IsOperation, other.IsOperation);
	}

	// Token: 0x060086F6 RID: 34550 RVA: 0x001D1D76 File Offset: 0x001CFF76
	public override int GetHashCode()
	{
		return this.Inventory.GetHashCode() ^ this.IsOperation.GetHashCode();
	}

	// Token: 0x060086F7 RID: 34551 RVA: 0x001D1D8F File Offset: 0x001CFF8F
	public void Serialize(GInterface131 writer)
	{
		writer.Write(this.Inventory);
		writer.Write(this.IsOperation);
	}

	// Token: 0x060086F8 RID: 34552 RVA: 0x001D1DA9 File Offset: 0x001CFFA9
	public void Deserialize(IDataReader reader)
	{
		this.Inventory = reader.ReadBool();
		this.IsOperation = reader.ReadBool();
	}

	// Token: 0x0400708B RID: 28811
	public bool HasCriticalData;

	// Token: 0x0400708C RID: 28812
	public bool Inventory;

	// Token: 0x0400708D RID: 28813
	public bool IsOperation;
}
