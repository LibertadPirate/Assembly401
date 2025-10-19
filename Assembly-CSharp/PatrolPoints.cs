using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using UnityEngine;

// Token: 0x020004FE RID: 1278
public class PatrolPoints : MonoBehaviour
{
	// Token: 0x06002A4F RID: 10831 RVA: 0x0032031C File Offset: 0x0031E51C
	public void OnDrawGizmos()
	{
		if (this.ShowGizmo)
		{
			if (base.transform.childCount != this.list_0.Count)
			{
				this.list_0.Clear();
				this.list_0.AddRange(base.transform.GetComponentsInChildren<Transform>().Where(new Func<Transform, bool>(this.method_0)));
				return;
			}
			Gizmos.color = Color.cyan;
			for (int i = 0; i < this.list_0.Count; i++)
			{
				Gizmos.DrawWireCube(this.list_0[i].position, Vector3.one * 0.2f);
			}
		}
	}

	// Token: 0x06002A51 RID: 10833 RVA: 0x00192C5E File Offset: 0x00190E5E
	[CompilerGenerated]
	public bool method_0(Transform x)
	{
		return x.transform != base.transform;
	}

	// Token: 0x040021C2 RID: 8642
	public bool ShowGizmo;

	// Token: 0x040021C3 RID: 8643
	private readonly List<Transform> list_0 = new List<Transform>();
}
