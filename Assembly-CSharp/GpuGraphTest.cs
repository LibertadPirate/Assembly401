using System;
using UnityEngine;

// Token: 0x020000D7 RID: 215
public class GpuGraphTest : MonoBehaviour
{
	// Token: 0x060005A3 RID: 1443 RVA: 0x0017936E File Offset: 0x0017756E
	public void Start()
	{
		this.int_0 = 0;
	}

	// Token: 0x060005A4 RID: 1444 RVA: 0x0027E50C File Offset: 0x0027C70C
	public void Update()
	{
		this.int_0++;
		float width = 0.5f * (float)Screen.width;
		float height = 0.2f * (float)Screen.height;
		float x = 0.2f * (float)Screen.width;
		float y = 0f * (float)Screen.height;
		this.rect_0 = new Rect(x, y, width, height);
		float num = Time.deltaTime * 1000f;
		if (GraphManager.Graph != null && num < 18f)
		{
			GraphManager.Graph.Plot("Test_WorldSpace", num, Color.green, new GraphManager.GStruct0(base.transform.position, base.transform.rotation, base.transform.localScale));
			GraphManager.Graph.Plot("Test_ScreenSpace", num, Color.green, this.rect_0);
		}
	}

	// Token: 0x0400058E RID: 1422
	private int int_0;

	// Token: 0x0400058F RID: 1423
	private Rect rect_0;
}
