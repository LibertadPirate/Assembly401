using System;
using JetBrains.Annotations;
using UnityEngine;
using UnityEngine.EventSystems;

namespace EFT.UI
{
	// Token: 0x02001F2F RID: 7983
	public class ClickTrigger : MonoBehaviour, IPointerClickHandler, IEventSystemHandler
	{
		// Token: 0x0600F61C RID: 63004 RVA: 0x0021DD10 File Offset: 0x0021BF10
		public void Init(Action<PointerEventData> onClick)
		{
			this.action_0 = onClick;
		}

		// Token: 0x0600F61D RID: 63005 RVA: 0x0021DD19 File Offset: 0x0021BF19
		public void OnPointerClick([NotNull] PointerEventData eventData)
		{
			Action<PointerEventData> action = this.action_0;
			if (action == null)
			{
				return;
			}
			action(eventData);
		}

		// Token: 0x0400BCD1 RID: 48337
		private Action<PointerEventData> action_0;
	}
}
