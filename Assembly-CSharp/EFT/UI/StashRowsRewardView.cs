using System;
using JetBrains.Annotations;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;

namespace EFT.UI
{
	// Token: 0x02001EFD RID: 7933
	[UsedImplicitly]
	public class StashRowsRewardView : UIElement, IPointerEnterHandler, IEventSystemHandler, IPointerExitHandler
	{
		// Token: 0x0600F3F6 RID: 62454 RVA: 0x005E2660 File Offset: 0x005E0860
		public void Show(QuestRewardDataClass reward)
		{
			this.simpleTooltip_0 = ItemUiContext.Instance.Tooltip;
			base.ShowGameObject();
			string text;
			string text2;
			string text3;
			string text4;
			GClass3812.GetRewardValuesText(reward, out text, out text2, out text3, out text4);
			this._rewardCaptionField.text = text2;
			this._rowsNumberField.text = text3;
		}

		// Token: 0x0600F3F7 RID: 62455 RVA: 0x005E26AC File Offset: 0x005E08AC
		public void OnPointerEnter([NotNull] PointerEventData eventData)
		{
			if (this.simpleTooltip_0 != null)
			{
				this.simpleTooltip_0.Show("UI/Quest/Reward/AdditionalStashRowsTooltip".Localized(null), null, 0f, null);
			}
		}

		// Token: 0x0600F3F8 RID: 62456 RVA: 0x0021C270 File Offset: 0x0021A470
		public void OnPointerExit([NotNull] PointerEventData eventData)
		{
			if (this.simpleTooltip_0 != null && this.simpleTooltip_0.gameObject.activeSelf)
			{
				this.simpleTooltip_0.Close();
			}
		}

		// Token: 0x0400BAE9 RID: 47849
		[SerializeField]
		private TMP_Text _rewardCaptionField;

		// Token: 0x0400BAEA RID: 47850
		[SerializeField]
		private TMP_Text _rowsNumberField;

		// Token: 0x0400BAEB RID: 47851
		private SimpleTooltip simpleTooltip_0;
	}
}
