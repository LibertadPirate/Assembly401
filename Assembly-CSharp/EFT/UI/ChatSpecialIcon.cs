using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace EFT.UI
{
	// Token: 0x02001D9D RID: 7581
	public class ChatSpecialIcon : UIElement
	{
		// Token: 0x0600E838 RID: 59448 RVA: 0x00212D89 File Offset: 0x00210F89
		public void Show(GClass1410 playerInfo, bool isNameColored = true)
		{
			this.Show(playerInfo.SelectedMemberCategory, playerInfo.Nickname, isNameColored, playerInfo.PrestigeLevel);
		}

		// Token: 0x0600E839 RID: 59449 RVA: 0x005B229C File Offset: 0x005B049C
		public void Show(EMemberCategory category, string playerName = null, bool isNameColored = true, int prestigeLevel = 0)
		{
			if (this._specialLabel != null && !string.IsNullOrEmpty(playerName))
			{
				this._specialLabel.text = playerName;
			}
			if (this._icon == null)
			{
				base.HideGameObject();
				return;
			}
			base.ShowGameObject();
			if (this.chatSpecialIconSettings_0 == null)
			{
				this.chatSpecialIconSettings_0 = EFTHardSettings.Instance.ChatSpecialIconSettings;
			}
			ChatSpecialIconSettings.IconsData dataByMemberCategory = this.chatSpecialIconSettings_0.GetDataByMemberCategory(category);
			if (dataByMemberCategory == null)
			{
				return;
			}
			if (this._specialLabel != null && isNameColored)
			{
				this._specialLabel.color = dataByMemberCategory.IconColor;
			}
			if (this._icon != null)
			{
				this._icon.sprite = dataByMemberCategory.IconSprite;
			}
			if (this._iconPrestige != null)
			{
				bool flag = prestigeLevel == 0;
				this._iconPrestige.gameObject.SetActive(!flag);
				if (flag)
				{
					return;
				}
				this._iconPrestige.sprite = this.chatSpecialIconSettings_0.GetPrestigeLevelIconData(prestigeLevel).SmallIcon;
			}
		}

		// Token: 0x0600E83A RID: 59450 RVA: 0x00212DA4 File Offset: 0x00210FA4
		public override void Close()
		{
			if (this._iconPrestige != null)
			{
				this._iconPrestige.gameObject.SetActive(false);
			}
			base.Close();
		}

		// Token: 0x0400AFD3 RID: 45011
		[SerializeField]
		private TextMeshProUGUI _specialLabel;

		// Token: 0x0400AFD4 RID: 45012
		[SerializeField]
		private Image _icon;

		// Token: 0x0400AFD5 RID: 45013
		[SerializeField]
		private Image _iconPrestige;

		// Token: 0x0400AFD6 RID: 45014
		private ChatSpecialIconSettings chatSpecialIconSettings_0;
	}
}
