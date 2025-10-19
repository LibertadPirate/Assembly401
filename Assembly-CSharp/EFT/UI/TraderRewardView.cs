using System;
using Comfort.Common;
using JetBrains.Annotations;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace EFT.UI
{
	// Token: 0x02001F00 RID: 7936
	public class TraderRewardView : UIElement, IPointerEnterHandler, IEventSystemHandler, IPointerExitHandler
	{
		// Token: 0x0600F3FF RID: 62463 RVA: 0x005E2E78 File Offset: 0x005E1078
		public void Show(QuestRewardDataClass reward)
		{
			string target = reward.target;
			this.simpleTooltip_0 = ItemUiContext.Instance.Tooltip;
			base.ShowGameObject();
			Singleton<BackendConfigSettingsClass>.Instance.TradersSettings[target].GetAndAssignAvatar(this._avatar, base.CancellationToken).HandleExceptions();
			string text;
			string text2;
			string text3;
			string text4;
			GClass3812.GetRewardValuesText(reward, out text, out text2, out text3, out text4);
			this._traderName.text = text2;
		}

		// Token: 0x0600F400 RID: 62464 RVA: 0x005E2EE8 File Offset: 0x005E10E8
		public void OnPointerEnter([NotNull] PointerEventData eventData)
		{
			if (this.simpleTooltip_0 != null)
			{
				this.simpleTooltip_0.Show("You will unlock this trader as a reward".Localized(null), null, 0f, null);
			}
		}

		// Token: 0x0600F401 RID: 62465 RVA: 0x0021C303 File Offset: 0x0021A503
		public void OnPointerExit([NotNull] PointerEventData eventData)
		{
			if (this.simpleTooltip_0 != null && this.simpleTooltip_0.gameObject.activeSelf)
			{
				this.simpleTooltip_0.Close();
			}
		}

		// Token: 0x0400BAF2 RID: 47858
		[SerializeField]
		private TMP_Text _traderName;

		// Token: 0x0400BAF3 RID: 47859
		[SerializeField]
		private Image _avatar;

		// Token: 0x0400BAF4 RID: 47860
		private SimpleTooltip simpleTooltip_0;
	}
}
