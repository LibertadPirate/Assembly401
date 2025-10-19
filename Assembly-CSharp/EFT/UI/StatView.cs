using System;
using EFT.Quests;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace EFT.UI
{
	// Token: 0x02001EFE RID: 7934
	public class StatView : UIElement
	{
		// Token: 0x0600F3FA RID: 62458 RVA: 0x005E26F8 File Offset: 0x005E08F8
		public void Show(QuestRewardDataClass reward)
		{
			base.ShowGameObject();
			this._icon.sprite = this._icons[reward.type];
			if (this._icon.sprite == null)
			{
				Debug.LogError("<b>Quest.</b> Unknown reward type: (" + reward.type.ToString() + ")");
			}
			string text;
			string empty;
			string text2;
			string text3;
			GClass3812.GetRewardValuesText(reward, out text, out empty, out text2, out text3);
			if (reward.type == ERewardType.Experience)
			{
				empty = string.Empty;
			}
			this._name.gameObject.SetActive(!string.IsNullOrEmpty(empty));
			this._name.text = empty;
			float num = reward.value;
			if (reward.type == ERewardType.Skill)
			{
				num /= 100f;
			}
			this._value.text = text2;
			this._value.color = ((num >= 0f) ? this._colors["positive"] : this._colors["negative"]);
			this._value.gameObject.SetActive(!string.IsNullOrEmpty(this._value.text));
		}

		// Token: 0x0400BAEC RID: 47852
		[SerializeField]
		private Image _icon;

		// Token: 0x0400BAED RID: 47853
		[SerializeField]
		private TMP_Text _value;

		// Token: 0x0400BAEE RID: 47854
		[SerializeField]
		private TMP_Text _name;

		// Token: 0x0400BAEF RID: 47855
		[SerializeField]
		private SpriteMap _icons;

		// Token: 0x0400BAF0 RID: 47856
		[SerializeField]
		private ColorMap _colors;
	}
}
