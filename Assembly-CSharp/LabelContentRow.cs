using System;
using EFT.UI;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

// Token: 0x0200081B RID: 2075
public class LabelContentRow : UIElement
{
	// Token: 0x060043A6 RID: 17318 RVA: 0x00379FE4 File Offset: 0x003781E4
	public void Show(string mainText, string titleText = null, Sprite sprite = null)
	{
		if (this._titleText != null)
		{
			this._titleText.gameObject.SetActive(false);
		}
		if (this._icon != null)
		{
			this._icon.gameObject.SetActive(false);
		}
		this._mainText.text = mainText;
		this._mainText.gameObject.SetActive(true);
		if (!titleText.IsNullOrEmpty<char>())
		{
			if (this._titleText != null)
			{
				this._titleText.text = titleText;
				this._titleText.gameObject.SetActive(true);
			}
			else
			{
				Debug.LogError("LabelContentRow title text gameobject is null!");
			}
		}
		if (sprite != null)
		{
			if (this._titleText != null)
			{
				this._icon.sprite = sprite;
				this._icon.gameObject.SetActive(true);
			}
			else
			{
				Debug.LogError("LabelContentRow icon gameobject is null!");
			}
		}
		base.ShowGameObject();
	}

	// Token: 0x0400379A RID: 14234
	[SerializeField]
	private Image _icon;

	// Token: 0x0400379B RID: 14235
	[SerializeField]
	private TMP_Text _titleText;

	// Token: 0x0400379C RID: 14236
	[SerializeField]
	private TMP_Text _mainText;
}
