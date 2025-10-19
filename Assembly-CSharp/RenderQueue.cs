using System;
using UnityEngine;

// Token: 0x02000841 RID: 2113
public class RenderQueue : MonoBehaviour
{
	// Token: 0x0600447C RID: 17532 RVA: 0x001A540E File Offset: 0x001A360E
	public void Start()
	{
		this.method_0();
	}

	// Token: 0x0600447D RID: 17533 RVA: 0x001A5416 File Offset: 0x001A3616
	public void OnValidate()
	{
		if (this.SetQueue > (RenderQueue.Queues)0)
		{
			this.Queue = (int)this.SetQueue;
		}
		this.SetQueue = (RenderQueue.Queues)(-2);
		this.method_0();
	}

	// Token: 0x0600447E RID: 17534 RVA: 0x0037CD14 File Offset: 0x0037AF14
	public void method_0()
	{
		Material[] sharedMaterials = base.GetComponent<Renderer>().sharedMaterials;
		for (int i = 0; i < sharedMaterials.Length; i++)
		{
			sharedMaterials[i].renderQueue = this.Queue;
		}
	}

	// Token: 0x04003821 RID: 14369
	public int Queue = 3000;

	// Token: 0x04003822 RID: 14370
	public RenderQueue.Queues SetQueue = (RenderQueue.Queues)(-2);

	// Token: 0x02002520 RID: 9504
	public enum Queues
	{
		// Token: 0x0400DB03 RID: 56067
		Cancel = -1,
		// Token: 0x0400DB04 RID: 56068
		Background = 1000,
		// Token: 0x0400DB05 RID: 56069
		Geometry = 2000,
		// Token: 0x0400DB06 RID: 56070
		AlphaTest = 2450,
		// Token: 0x0400DB07 RID: 56071
		Transparent = 3000,
		// Token: 0x0400DB08 RID: 56072
		Overlay = 4000
	}
}
