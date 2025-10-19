using System;
using UnityEngine;

// Token: 0x020001FA RID: 506
public class RaycastTester : MonoBehaviour
{
	// Token: 0x06000BD5 RID: 3029 RVA: 0x00296C20 File Offset: 0x00294E20
	public void OnDrawGizmosSelected()
	{
		int layerMask = 1 << LayerMask.NameToLayer("Terrain") | 1 << LayerMask.NameToLayer("HighPolyCollider");
		for (int i = 0; i < this.X_size; i++)
		{
			for (int j = 0; j < this.X_size; j++)
			{
				Vector3 vector = base.transform.position + new Vector3((float)i * this.step, 0f, (float)j * this.step);
				Ray ray = new Ray(vector, this.dir);
				RaycastHit raycastHit;
				if (Physics.Raycast(ray, out raycastHit, this.dist, layerMask))
				{
					Debug.DrawLine(ray.origin, raycastHit.point, Color.yellow);
				}
				else
				{
					Debug.DrawLine(ray.origin, vector + this.dir * this.dist, Color.green);
				}
			}
		}
	}

	// Token: 0x04000A7E RID: 2686
	public float dist = 11f;

	// Token: 0x04000A7F RID: 2687
	public int X_size = 20;

	// Token: 0x04000A80 RID: 2688
	public float step = 0.1f;

	// Token: 0x04000A81 RID: 2689
	public Vector3 dir = Vector3.up;
}
