using System;

// Token: 0x020010E7 RID: 4327
public struct GStruct224
{
	// Token: 0x060086ED RID: 34541 RVA: 0x0048D92C File Offset: 0x0048BB2C
	public bool Equals(GStruct224 other)
	{
		return object.Equals(this.ItemId, other.ItemId) && object.Equals(this.Remove, other.Remove) && object.Equals(this.RemoveSpeed, other.RemoveSpeed);
	}

	// Token: 0x060086EE RID: 34542 RVA: 0x001D1C73 File Offset: 0x001CFE73
	public override int GetHashCode()
	{
		return this.ItemId.GetHashCode() ^ this.Remove.GetHashCode() ^ this.RemoveSpeed.GetHashCode();
	}

	// Token: 0x060086EF RID: 34543 RVA: 0x001D1C98 File Offset: 0x001CFE98
	public void Serialize(GInterface131 writer)
	{
		writer.Write(this.ItemId);
		writer.Write(this.Remove);
		writer.Write(this.RemoveSpeed);
	}

	// Token: 0x060086F0 RID: 34544 RVA: 0x001D1CBE File Offset: 0x001CFEBE
	public void Deserialize(IDataReader reader)
	{
		this.ItemId = reader.ReadString(new uint?(1600U));
		this.Remove = reader.ReadBool();
		this.RemoveSpeed = reader.ReadFloat();
	}

	// Token: 0x04007085 RID: 28805
	public bool HasCriticalData;

	// Token: 0x04007086 RID: 28806
	public string ItemId;

	// Token: 0x04007087 RID: 28807
	public bool Remove;

	// Token: 0x04007088 RID: 28808
	public float RemoveSpeed;
}
