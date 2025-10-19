using System;
using JetBrains.Annotations;
using TMPro;
using UnityEngine.EventSystems;

namespace EFT.UI
{
	// Token: 0x02001DBE RID: 7614
	public class TMP_InputFieldNoScroll : TMP_InputField
	{
		// Token: 0x0600E955 RID: 59733 RVA: 0x00213D2C File Offset: 0x00211F2C
		public void Show(Action<PointerEventData> onScroll)
		{
			this.action_0 = onScroll;
		}

		// Token: 0x0600E956 RID: 59734 RVA: 0x00213D35 File Offset: 0x00211F35
		public override void OnScroll([NotNull] PointerEventData eventData)
		{
			if (this.action_0 != null)
			{
				this.action_0(eventData);
			}
		}

		// Token: 0x0400B122 RID: 45346
		private Action<PointerEventData> action_0;
	}
}
