using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace EFT.UI
{
	// Token: 0x02001EE9 RID: 7913
	public class CommonHorizontalRewardView : UIElement
	{
		// Token: 0x0600F370 RID: 62320 RVA: 0x005DF91C File Offset: 0x005DDB1C
		public void Show(QuestRewardDataClass reward)
		{
			base.ShowGameObject();
			string key = string.Format("{0}/{1}", reward.type, reward.target);
			Sprite sprite = this._icons[key];
			if (sprite == null)
			{
				sprite = this._icons[reward.type];
			}
			this._icon.sprite = sprite;
			if (this._icon.sprite == null)
			{
				Debug.LogError(string.Format("<b>Quest.</b> Unknown reward type: ({0})", reward.type));
			}
			string text;
			string text2;
			string text3;
			string text4;
			GClass3812.GetRewardValuesText(reward, out text, out text2, out text3, out text4);
			this._name.gameObject.SetActive(!string.IsNullOrEmpty(text2));
			this._name.text = text2;
		}

		// Token: 0x0400BA4F RID: 47695
		[SerializeField]
		private Image _icon;

		// Token: 0x0400BA50 RID: 47696
		[SerializeField]
		private TMP_Text _name;

		// Token: 0x0400BA51 RID: 47697
		[SerializeField]
		private SpriteMap _icons;
	}
}
