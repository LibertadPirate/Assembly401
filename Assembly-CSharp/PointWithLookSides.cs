using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000506 RID: 1286
public class PointWithLookSides : MonoBehaviour
{
	// Token: 0x06002A8F RID: 10895 RVA: 0x00192F59 File Offset: 0x00191159
	public void Refresh()
	{
		if (this.Directions.Count == 0)
		{
			Debug.LogError("Point look have ZERO directions " + base.transform.parent.name);
		}
	}

	// Token: 0x06002A90 RID: 10896 RVA: 0x00321100 File Offset: 0x0031F300
	public void OnDrawGizmosSelected()
	{
		for (int i = 0; i < this.Directions.Count; i++)
		{
			Vector3 a = this.Directions[i];
			Gizmos.color = new Color(0f, 1f, 0f, 0.9f);
			Vector3 vector = base.transform.position + a * 2f;
			Gizmos.DrawLine(base.transform.position, vector);
			GClass850.DrawCube(vector, base.transform.rotation, Vector3.one * 0.2f);
		}
	}

	// Token: 0x040021F7 RID: 8695
	public List<Vector3> Directions = new List<Vector3>();
}
