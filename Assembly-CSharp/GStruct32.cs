using System;
using UnityEngine;

// Token: 0x020005EA RID: 1514
public struct GStruct32
{
	// Token: 0x0600313B RID: 12603 RVA: 0x00335A6C File Offset: 0x00333C6C
	public GStruct32(Vector3 center, Vector3 size, Quaternion orientation)
	{
		this.Center = center;
		this.SizeDistance = size.magnitude;
		Vector3 vector = size / 2f;
		Vector3 vector2 = -vector;
		this.Vector3_0 = center + orientation * vector2;
		this.Vector3_1 = center + orientation * new Vector3(vector.x, vector2.y, vector2.z);
		this.Vector3_2 = center + orientation * new Vector3(vector2.x, vector.y, vector2.z);
		this.Vector3_3 = center + orientation * new Vector3(vector.x, vector.y, vector2.z);
		this.Vector3_4 = center + orientation * new Vector3(vector2.x, vector2.y, vector.z);
		this.Vector3_5 = center + orientation * new Vector3(vector.x, vector2.y, vector.z);
		this.Vector3_6 = center + orientation * new Vector3(vector2.x, vector.y, vector.z);
		this.Vector3_7 = center + orientation * vector;
		this.Right = orientation * Vector3.right;
		this.Up = orientation * Vector3.up;
		this.Forward = orientation * Vector3.forward;
	}

	// Token: 0x0600313C RID: 12604 RVA: 0x00335BF0 File Offset: 0x00333DF0
	public Vector3 GetVertex(int i)
	{
		switch (i)
		{
		case 0:
			return this.Vector3_0;
		case 1:
			return this.Vector3_1;
		case 2:
			return this.Vector3_2;
		case 3:
			return this.Vector3_3;
		case 4:
			return this.Vector3_4;
		case 5:
			return this.Vector3_5;
		case 6:
			return this.Vector3_6;
		case 7:
			return this.Vector3_7;
		default:
			throw new ArgumentException("Index must be in range [0..7]");
		}
	}

	// Token: 0x040026E2 RID: 9954
	public readonly Vector3 Center;

	// Token: 0x040026E3 RID: 9955
	public readonly Vector3 Right;

	// Token: 0x040026E4 RID: 9956
	public readonly Vector3 Up;

	// Token: 0x040026E5 RID: 9957
	public readonly Vector3 Forward;

	// Token: 0x040026E6 RID: 9958
	public readonly float SizeDistance;

	// Token: 0x040026E7 RID: 9959
	[NonSerialized]
	public Vector3 Vector3_0;

	// Token: 0x040026E8 RID: 9960
	[NonSerialized]
	public Vector3 Vector3_1;

	// Token: 0x040026E9 RID: 9961
	[NonSerialized]
	public Vector3 Vector3_2;

	// Token: 0x040026EA RID: 9962
	[NonSerialized]
	public Vector3 Vector3_3;

	// Token: 0x040026EB RID: 9963
	[NonSerialized]
	public Vector3 Vector3_4;

	// Token: 0x040026EC RID: 9964
	[NonSerialized]
	public Vector3 Vector3_5;

	// Token: 0x040026ED RID: 9965
	[NonSerialized]
	public Vector3 Vector3_6;

	// Token: 0x040026EE RID: 9966
	[NonSerialized]
	public Vector3 Vector3_7;
}
