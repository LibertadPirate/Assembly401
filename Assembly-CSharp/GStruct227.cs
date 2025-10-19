using System;

// Token: 0x020010EA RID: 4330
public struct GStruct227
{
	// Token: 0x060086F9 RID: 34553 RVA: 0x001D1DC3 File Offset: 0x001CFFC3
	public bool Equals(GStruct227 other)
	{
		return this.Breach == other.Breach && string.Equals(this.Id, other.Id);
	}

	// Token: 0x060086FA RID: 34554 RVA: 0x001D1DE6 File Offset: 0x001CFFE6
	public override bool Equals(object obj)
	{
		return obj != null && obj is GStruct227 && this.Equals((GStruct227)obj);
	}

	// Token: 0x060086FB RID: 34555 RVA: 0x001D1E03 File Offset: 0x001D0003
	public override int GetHashCode()
	{
		return this.Breach.GetHashCode() * 397 ^ ((this.Id != null) ? this.Id.GetHashCode() : 0);
	}

	// Token: 0x060086FC RID: 34556 RVA: 0x001D1E2D File Offset: 0x001D002D
	public void Serialize(GInterface131 writer)
	{
		writer.Write(this.Breach);
		if (this.Breach)
		{
			writer.Write(this.Id);
		}
	}

	// Token: 0x060086FD RID: 34557 RVA: 0x001D1E4F File Offset: 0x001D004F
	public void Deserialize(IDataReader reader)
	{
		this.Breach = reader.ReadBool();
		if (this.Breach)
		{
			this.Id = reader.ReadString(new uint?(1600U));
		}
	}

	// Token: 0x0400708E RID: 28814
	public bool Breach;

	// Token: 0x0400708F RID: 28815
	public string Id;
}
