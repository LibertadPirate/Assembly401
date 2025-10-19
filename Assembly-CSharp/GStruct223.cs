using System;
using EFT.Vaulting;
using UnityEngine;

// Token: 0x020010E6 RID: 4326
public struct GStruct223
{
	// Token: 0x060086E8 RID: 34536 RVA: 0x0048D738 File Offset: 0x0048B938
	public bool Equals(GStruct223 other)
	{
		return object.Equals(this.VaultingStrategy, other.VaultingStrategy) && object.Equals(this.VaultingPoint, other.VaultingPoint) && object.Equals(this.VaultingHeight, other.VaultingHeight) && object.Equals(this.VaultingLength, other.VaultingLength) && object.Equals(this.BehindObstacleHeight, other.BehindObstacleHeight) && object.Equals(this.AbsoluteForwardVelocity, other.AbsoluteForwardVelocity);
	}

	// Token: 0x060086E9 RID: 34537 RVA: 0x001D1C56 File Offset: 0x001CFE56
	public override bool Equals(object obj)
	{
		return obj != null && obj is GStruct223 && this.Equals((GStruct223)obj);
	}

	// Token: 0x060086EA RID: 34538 RVA: 0x0048D7F8 File Offset: 0x0048B9F8
	public override int GetHashCode()
	{
		return this.VaultingStrategy.GetHashCode() * 1973 ^ this.VaultingPoint.GetHashCode() * 1973 ^ this.VaultingHeight.GetHashCode() * 1973 ^ this.VaultingLength.GetHashCode() * 1973 ^ this.BehindObstacleHeight.GetHashCode() * 1973 ^ this.AbsoluteForwardVelocity.GetHashCode() * 1973;
	}

	// Token: 0x060086EB RID: 34539 RVA: 0x0048D87C File Offset: 0x0048BA7C
	public void Serialize(GInterface131 writer)
	{
		writer.Write<EVaultingStrategy>(this.VaultingStrategy);
		writer.Write(this.VaultingPoint);
		writer.Write(this.VaultingHeight);
		writer.Write(this.VaultingLength);
		writer.Write(this.BehindObstacleHeight);
		writer.Write(this.AbsoluteForwardVelocity);
	}

	// Token: 0x060086EC RID: 34540 RVA: 0x0048D8D4 File Offset: 0x0048BAD4
	public void Deserialize(IDataReader reader)
	{
		this.VaultingStrategy = reader.ReadEnum<EVaultingStrategy>();
		this.VaultingPoint = reader.ReadVector3();
		this.VaultingHeight = reader.ReadFloat();
		this.VaultingLength = reader.ReadFloat();
		this.BehindObstacleHeight = reader.ReadFloat();
		this.AbsoluteForwardVelocity = reader.ReadFloat();
	}

	// Token: 0x0400707D RID: 28797
	public bool HasCriticalData;

	// Token: 0x0400707E RID: 28798
	public EVaultingStrategy VaultingStrategy;

	// Token: 0x0400707F RID: 28799
	public Vector3 VaultingPoint;

	// Token: 0x04007080 RID: 28800
	public float VaultingSpeed;

	// Token: 0x04007081 RID: 28801
	public float VaultingHeight;

	// Token: 0x04007082 RID: 28802
	public float VaultingLength;

	// Token: 0x04007083 RID: 28803
	public float BehindObstacleHeight;

	// Token: 0x04007084 RID: 28804
	public float AbsoluteForwardVelocity;
}
