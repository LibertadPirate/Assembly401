using System;
using UnityEngine;

// Token: 0x02002102 RID: 8450
public struct GStruct456 : IEquatable<GStruct456>
{
	// Token: 0x06010842 RID: 67650 RVA: 0x0062FD10 File Offset: 0x0062DF10
	public GStruct456(float x, float y, float z)
	{
		this.X = x;
		this.Y = y;
		this.Z = z;
		this.Int_0 = 17;
		this.Int_0 = this.Int_0 * 23 + this.X.GetHashCode();
		this.Int_0 = this.Int_0 * 23 + this.Y.GetHashCode();
		this.Int_0 = this.Int_0 * 23 + this.Z.GetHashCode();
	}

	// Token: 0x06010843 RID: 67651 RVA: 0x0022BE7B File Offset: 0x0022A07B
	public bool Equals(GStruct456 other)
	{
		return this.X == other.X && this.Y == other.Y && this.Z == other.Z;
	}

	// Token: 0x06010844 RID: 67652 RVA: 0x0062FD8C File Offset: 0x0062DF8C
	public override bool Equals(object obj)
	{
		if (obj is GStruct456)
		{
			GStruct456 other = (GStruct456)obj;
			return this.Equals(other);
		}
		return false;
	}

	// Token: 0x06010845 RID: 67653 RVA: 0x0022BEA9 File Offset: 0x0022A0A9
	public override int GetHashCode()
	{
		return this.Int_0;
	}

	// Token: 0x06010846 RID: 67654 RVA: 0x0022BEB1 File Offset: 0x0022A0B1
	public static bool operator ==(GStruct456 v1, GStruct456 v2)
	{
		return v1.Equals(v2);
	}

	// Token: 0x06010847 RID: 67655 RVA: 0x0022BEBB File Offset: 0x0022A0BB
	public static bool operator !=(GStruct456 v1, GStruct456 v2)
	{
		return !v1.Equals(v2);
	}

	// Token: 0x06010848 RID: 67656 RVA: 0x0022BEC8 File Offset: 0x0022A0C8
	public static GStruct456 operator *(float val, GStruct456 vec)
	{
		return new GStruct456(vec.X * val, vec.Y * val, vec.Z * val);
	}

	// Token: 0x06010849 RID: 67657 RVA: 0x0022BEE7 File Offset: 0x0022A0E7
	public static GStruct456 operator +(GStruct456 v1, GStruct456 v2)
	{
		return new GStruct456(v1.X + v2.X, v1.Y + v2.Y, v1.Z + v2.Z);
	}

	// Token: 0x0601084A RID: 67658 RVA: 0x0022BF15 File Offset: 0x0022A115
	public static GStruct456 operator +(GStruct456 v1, Vector3 v2)
	{
		return new GStruct456(v1.X + v2.x, v1.Y + v2.y, v1.Z + v2.z);
	}

	// Token: 0x0601084B RID: 67659 RVA: 0x0022BF43 File Offset: 0x0022A143
	public static GStruct456 operator -(GStruct456 v1, GStruct456 v2)
	{
		return new GStruct456(v1.X - v2.X, v1.Y - v2.Y, v1.Z - v2.Z);
	}

	// Token: 0x0400CB6F RID: 52079
	public readonly float X;

	// Token: 0x0400CB70 RID: 52080
	public readonly float Y;

	// Token: 0x0400CB71 RID: 52081
	public readonly float Z;

	// Token: 0x0400CB72 RID: 52082
	[NonSerialized]
	public int Int_0;
}
