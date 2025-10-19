using System;
using JetBrains.Annotations;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace EFT.UI.DragAndDrop
{
	// Token: 0x0200201C RID: 8220
	[UsedImplicitly]
	public class ItemViewBottomPanel : MonoBehaviour
	{
		// Token: 0x0400C3B8 RID: 50104
		[SerializeField]
		public QuestItemViewPanel QuestsItemViewPanel;

		// Token: 0x0400C3B9 RID: 50105
		[SerializeField]
		public GameObject InsuredIcon;

		// Token: 0x0400C3BA RID: 50106
		[SerializeField]
		public Image RepairBuffIcon;

		// Token: 0x0400C3BB RID: 50107
		[SerializeField]
		public HoverTrigger HoverTrigger;

		// Token: 0x0400C3BC RID: 50108
		[SerializeField]
		public ItemViewStats ItemViewStats;

		// Token: 0x0400C3BD RID: 50109
		[SerializeField]
		public TextMeshProUGUI ItemInscription;

		// Token: 0x0400C3BE RID: 50110
		[SerializeField]
		public TextMeshProUGUI ItemValue;

		// Token: 0x0400C3BF RID: 50111
		[SerializeField]
		public PointerEventsProxy ValuePointerEventsProxy;

		// Token: 0x0400C3C0 RID: 50112
		[SerializeField]
		public GameObject AlphaFakeObject;
	}
}
