using System;
using System.Collections;
using UnityEngine;

// Token: 0x020006E9 RID: 1769
public abstract class HalloweenEffect : MonoBehaviour
{
	// Token: 0x06003A57 RID: 14935 RVA: 0x0019E24F File Offset: 0x0019C44F
	public void Process()
	{
		this.Abort();
		this.ienumerator_0 = this.RunProcess();
		base.StartCoroutine(this.ienumerator_0);
	}

	// Token: 0x06003A58 RID: 14936
	public abstract IEnumerator RunProcess();

	// Token: 0x06003A59 RID: 14937 RVA: 0x0019E270 File Offset: 0x0019C470
	public void Abort()
	{
		if (this.ienumerator_0 != null)
		{
			base.StopCoroutine(this.ienumerator_0);
			this.ienumerator_0 = null;
		}
	}

	// Token: 0x06003A5A RID: 14938 RVA: 0x0019E28D File Offset: 0x0019C48D
	public HalloweenEffect()
	{
	}

	// Token: 0x04002EB2 RID: 11954
	private IEnumerator ienumerator_0;
}
