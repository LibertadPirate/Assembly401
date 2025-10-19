using System;
using UnityEngine;

// Token: 0x020001C5 RID: 453
public class ShootPracticeDebug : MonoBehaviour
{
	// Token: 0x06000A47 RID: 2631 RVA: 0x0017C5E2 File Offset: 0x0017A7E2
	public void OnDrawGizmosSelected()
	{
		if (!this.AlwaysDraw)
		{
			this.method_0();
		}
	}

	// Token: 0x06000A48 RID: 2632 RVA: 0x0017C5F2 File Offset: 0x0017A7F2
	public void OnDrawGizmos()
	{
		if (this.AlwaysDraw)
		{
			this.method_0();
		}
	}

	// Token: 0x06000A49 RID: 2633 RVA: 0x0017C602 File Offset: 0x0017A802
	public void method_0()
	{
		Gizmos.color = this.color;
		Gizmos.DrawSphere(base.transform.position, 0.2f);
		Gizmos.DrawWireSphere(base.transform.position, 0.21f);
	}

	// Token: 0x040008AD RID: 2221
	public bool AlwaysDraw = true;

	// Token: 0x040008AE RID: 2222
	public Color color = Color.yellow;
}
