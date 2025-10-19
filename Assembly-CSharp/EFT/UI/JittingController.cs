using System;
using UnityEngine;
using UnityEngine.UI;

namespace EFT.UI
{
	// Token: 0x02001F39 RID: 7993
	public class JittingController : MonoBehaviour
	{
		// Token: 0x0600F657 RID: 63063 RVA: 0x0021DF42 File Offset: 0x0021C142
		public void Awake()
		{
			this.method_0();
		}

		// Token: 0x0600F658 RID: 63064 RVA: 0x005EACF0 File Offset: 0x005E8EF0
		public void method_0()
		{
			foreach (ScrollRect scrollRect in base.GetComponentsInChildren<ScrollRect>(true))
			{
				if (!(scrollRect is ScrollRectNoDrag))
				{
					scrollRect.gameObject.GetOrAddComponent<UIJittingStabilizer>();
				}
			}
		}
	}
}
