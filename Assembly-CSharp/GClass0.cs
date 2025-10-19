using System;
using UnityEngine;

// Token: 0x0200008E RID: 142
public class GClass0
{
	// Token: 0x06000383 RID: 899 RVA: 0x00177DDD File Offset: 0x00175FDD
	public GClass0()
	{
		this.UpdatePoint(Vector3.zero, Vector3.zero, Vector3.zero);
	}

	// Token: 0x06000384 RID: 900 RVA: 0x00177DFA File Offset: 0x00175FFA
	public GClass0(Vector3 incomingPos, Vector3 incomingUpVector, Vector3 incomingDirVector)
	{
		this.UpdatePoint(incomingPos, incomingUpVector, incomingDirVector);
	}

	// Token: 0x06000385 RID: 901 RVA: 0x00177E0B File Offset: 0x0017600B
	public void UpdatePoint(Vector3 incomingPos, Vector3 incomingUpVector, Vector3 incomingDirVector)
	{
		this.position = incomingPos;
		this.upVector = incomingUpVector;
		this.dirVector = incomingDirVector;
	}

	// Token: 0x04000297 RID: 663
	public Vector3 position;

	// Token: 0x04000298 RID: 664
	public Vector3 upVector;

	// Token: 0x04000299 RID: 665
	public Vector3 dirVector;

	// Token: 0x0400029A RID: 666
	public Quaternion rotation;
}
