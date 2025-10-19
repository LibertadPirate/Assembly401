using System;
using UnityEngine;

// Token: 0x020000F1 RID: 241
public class GClass365
{
	// Token: 0x06000674 RID: 1652 RVA: 0x00179C14 File Offset: 0x00177E14
	public GClass365(Vector3 a, Vector3 b)
	{
		this.a = a;
		this.b = b;
	}

	// Token: 0x06000675 RID: 1653 RVA: 0x0027FF08 File Offset: 0x0027E108
	public void DebugDrawSegment(Color color, bool onSameY = true)
	{
		Vector3 start = this.a;
		Vector3 vector = this.b;
		if (onSameY)
		{
			start.y = vector.y;
		}
		Debug.DrawLine(start, vector, color, 0.2f);
	}

	// Token: 0x06000676 RID: 1654 RVA: 0x00179C2A File Offset: 0x00177E2A
	public Vector3 Middle()
	{
		return (this.a + this.b) * 0.5f;
	}

	// Token: 0x040005F9 RID: 1529
	public Vector3 a;

	// Token: 0x040005FA RID: 1530
	public Vector3 b;
}
