using System;
using UnityEngine;

namespace EFT.Hideout
{
	// Token: 0x020013A8 RID: 5032
	public class HideoutAreaDefaultLevel : MonoBehaviour
	{
		// Token: 0x0600A0D0 RID: 41168 RVA: 0x001E2F50 File Offset: 0x001E1150
		public void Enable()
		{
			base.gameObject.SetActive(true);
		}

		// Token: 0x0600A0D1 RID: 41169 RVA: 0x001E2F5E File Offset: 0x001E115E
		public void Disable()
		{
			base.gameObject.SetActive(false);
		}
	}
}
