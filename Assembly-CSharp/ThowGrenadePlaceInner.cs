using System;
using UnityEngine;

// Token: 0x020004EF RID: 1263
public class ThowGrenadePlaceInner : MonoBehaviour
{
	// Token: 0x060029E1 RID: 10721 RVA: 0x0019274F File Offset: 0x0019094F
	public void OnDrawGizmosSelected()
	{
		if (this.ThrowGrenadePlace != null)
		{
			this.ThrowGrenadePlace.DrawGizmos();
		}
	}

	// Token: 0x04002173 RID: 8563
	public ThrowGrenadePlace ThrowGrenadePlace;
}
