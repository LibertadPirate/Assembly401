using System;
using Comfort.Common;
using JetBrains.Annotations;
using UnityEngine;
using UnityEngine.EventSystems;

namespace EFT.UI
{
	// Token: 0x02001D98 RID: 7576
	public class ButtonSoundAnother : MonoBehaviour, IPointerClickHandler, IEventSystemHandler
	{
		// Token: 0x0600E805 RID: 59397 RVA: 0x002129B8 File Offset: 0x00210BB8
		public void OnPointerClick([NotNull] PointerEventData eventData)
		{
			Singleton<GUISounds>.Instance.PlayUISound(EUISoundType.ButtonOver);
		}
	}
}
