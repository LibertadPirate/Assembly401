using System;

// Token: 0x02000C7B RID: 3195
public readonly struct GStruct117 : IEquatable<GStruct117>
{
	// Token: 0x060062F8 RID: 25336 RVA: 0x001B9EA5 File Offset: 0x001B80A5
	public GStruct117(GClass3071 connection)
	{
		this = default(GStruct117);
		this.Connection = connection;
	}

	// Token: 0x060062F9 RID: 25337 RVA: 0x001B9EB5 File Offset: 0x001B80B5
	public override int GetHashCode()
	{
		return this.Connection.GetHashCode();
	}

	// Token: 0x060062FA RID: 25338 RVA: 0x001B9EC2 File Offset: 0x001B80C2
	public override string ToString()
	{
		return this.Connection.ToString();
	}

	// Token: 0x060062FB RID: 25339 RVA: 0x001B9ECF File Offset: 0x001B80CF
	public override bool Equals(object obj)
	{
		return obj != null && obj is GStruct117 && this.Equals((GStruct117)obj);
	}

	// Token: 0x060062FC RID: 25340 RVA: 0x001B9EEC File Offset: 0x001B80EC
	public bool Equals(GStruct117 other)
	{
		if (this.Connection == null)
		{
			return other.Connection == null;
		}
		return this.Connection.Equals(other.Connection);
	}

	// Token: 0x04005837 RID: 22583
	public readonly GClass3071 Connection;
}
