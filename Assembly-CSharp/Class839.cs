using System;
using System.Runtime.CompilerServices;
using UnityEngine;

// Token: 0x02000BDB RID: 3035
public abstract class Class839
{
	// Token: 0x06005E8A RID: 24202 RVA: 0x001B72E4 File Offset: 0x001B54E4
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static float CalculateTetrahedronVolume(Vector3 a, Vector3 b, Vector3 c, Vector3 d)
	{
		return Mathf.Abs(Vector3.Dot(a - d, Vector3.Cross(b - d, c - d))) * 0.16666667f;
	}

	// Token: 0x0400539E RID: 21406
	[NonSerialized]
	public const float Float_0 = 0.16666667f;
}
