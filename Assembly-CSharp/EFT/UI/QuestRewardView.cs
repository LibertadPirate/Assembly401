using System;
using Comfort.Common;
using JetBrains.Annotations;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace EFT.UI
{
	// Token: 0x02001EF8 RID: 7928
	public class QuestRewardView : UIElement, IPointerEnterHandler, IEventSystemHandler, IPointerExitHandler
	{
		// Token: 0x0600F3BC RID: 62396 RVA: 0x005E1734 File Offset: 0x005DF934
		public void Show(QuestRewardDataClass reward)
		{
			this.simpleTooltip_0 = ItemUiContext.Instance.Tooltip;
			base.ShowGameObject();
			Singleton<BackendConfigSettingsClass>.Instance.TradersSettings[reward.traderId].GetAndAssignAvatar(this._icon, base.CancellationToken).HandleExceptions();
			string text;
			string text2;
			string text3;
			string text4;
			GClass3812.GetRewardValuesText(reward, out text, out text2, out text3, out text4);
			this._rewardTypeName.text = text;
			this._questName.text = text2;
		}

		// Token: 0x0600F3BD RID: 62397 RVA: 0x005E17B0 File Offset: 0x005DF9B0
		public void OnPointerEnter([NotNull] PointerEventData eventData)
		{
			if (this.simpleTooltip_0 != null)
			{
				this.simpleTooltip_0.Show("You will unlock this quest as a reward".Localized(null), null, 0f, null);
			}
		}

		// Token: 0x0600F3BE RID: 62398 RVA: 0x0021BF46 File Offset: 0x0021A146
		public void OnPointerExit([NotNull] PointerEventData eventData)
		{
			if (this.simpleTooltip_0 != null && this.simpleTooltip_0.gameObject.activeSelf)
			{
				this.simpleTooltip_0.Close();
			}
		}

		// Token: 0x0400BAB9 RID: 47801
		[SerializeField]
		private TMP_Text _questName;

		// Token: 0x0400BABA RID: 47802
		[SerializeField]
		private TMP_Text _rewardTypeName;

		// Token: 0x0400BABB RID: 47803
		[SerializeField]
		private Image _icon;

		// Token: 0x0400BABC RID: 47804
		private SimpleTooltip simpleTooltip_0;
	}
}
