using System;
using Comfort.Common;
using EFT.InventoryLogic;
using UnityEngine;

namespace EFT.UI.DragAndDrop
{
	// Token: 0x02002002 RID: 8194
	public class BindPanel : MonoBehaviour
	{
		// Token: 0x0600FDE0 RID: 64992 RVA: 0x00223CB6 File Offset: 0x00221EB6
		public void Show(EBoundItem slotName)
		{
			this._hotKey.text = Singleton<SharedGameSettingsClass>.Instance.Control.Settings.GetBoundItemNames(slotName);
			base.gameObject.SetActive(true);
		}

		// Token: 0x0600FDE1 RID: 64993 RVA: 0x00223CE4 File Offset: 0x00221EE4
		public void Hide()
		{
			base.gameObject.SetActive(false);
		}

		// Token: 0x0400C32D RID: 49965
		[SerializeField]
		private CustomTextMeshProUGUI _hotKey;
	}
}
