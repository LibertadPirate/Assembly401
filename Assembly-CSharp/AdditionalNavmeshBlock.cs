using System;
using UnityEngine;

// Token: 0x020001C8 RID: 456
public class AdditionalNavmeshBlock : MonoBehaviour
{
	// Token: 0x06000A4F RID: 2639 RVA: 0x0017C676 File Offset: 0x0017A876
	public void EnableAll()
	{
		if (this.Reverse)
		{
			base.gameObject.SetActive(false);
			return;
		}
		base.gameObject.SetActive(true);
	}

	// Token: 0x06000A50 RID: 2640 RVA: 0x0017C699 File Offset: 0x0017A899
	public void DisableAll()
	{
		if (this.Reverse)
		{
			base.gameObject.SetActive(true);
			return;
		}
		base.gameObject.SetActive(false);
	}

	// Token: 0x040008B1 RID: 2225
	public bool Reverse;
}
