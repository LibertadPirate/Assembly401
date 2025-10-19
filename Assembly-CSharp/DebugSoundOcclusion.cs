using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x0200071B RID: 1819
public class DebugSoundOcclusion : MonoBehaviour
{
	// Token: 0x06003C0F RID: 15375 RVA: 0x0019F53B File Offset: 0x0019D73B
	public void Awake()
	{
		this.list_0 = new List<GClass901>();
	}

	// Token: 0x06003C10 RID: 15376 RVA: 0x0019F548 File Offset: 0x0019D748
	public void UpdateDebugInfo(GClass901 debugOcclusionRayInfo)
	{
		this.list_0.Add(debugOcclusionRayInfo);
	}

	// Token: 0x06003C11 RID: 15377 RVA: 0x00361104 File Offset: 0x0035F304
	public void RenderLines()
	{
		if (this.list_0.Count == 0)
		{
			return;
		}
		foreach (GClass901 gclass in this.list_0)
		{
			Debug.DrawLine(gclass.StartPoint, gclass.EndPoint, gclass.Color);
		}
		this.list_0.Clear();
	}

	// Token: 0x04003190 RID: 12688
	private List<GClass901> list_0;
}
