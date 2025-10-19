using System;
using UnityEngine.Events;
using UnityEngine.UI;

namespace EFT.UI
{
	// Token: 0x02001DAD RID: 7597
	public class CustomToggle : Toggle
	{
		// Token: 0x0600E89C RID: 59548 RVA: 0x002133AE File Offset: 0x002115AE
		public override void Awake()
		{
			this.onValueChanged.AddListener(new UnityAction<bool>(this.method_0));
		}

		// Token: 0x0600E89D RID: 59549 RVA: 0x002133C7 File Offset: 0x002115C7
		public void method_0(bool value)
		{
			if (this.graphicDisabled != null)
			{
				this.graphicDisabled.enabled = !value;
			}
		}

		// Token: 0x0400B047 RID: 45127
		public Graphic graphicDisabled;
	}
}
