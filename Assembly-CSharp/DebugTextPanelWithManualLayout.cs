using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

// Token: 0x02000802 RID: 2050
public class DebugTextPanelWithManualLayout : MonoBehaviour
{
	// Token: 0x17000A63 RID: 2659
	// (get) Token: 0x06004325 RID: 17189 RVA: 0x003787C0 File Offset: 0x003769C0
	public RectTransform RectTransform
	{
		get
		{
			RectTransform result;
			if ((result = this.rectTransform_0) == null)
			{
				result = (this.rectTransform_0 = base.transform.RectTransform());
			}
			return result;
		}
	}

	// Token: 0x17000A64 RID: 2660
	// (get) Token: 0x06004326 RID: 17190 RVA: 0x001A460C File Offset: 0x001A280C
	public float Single_0
	{
		get
		{
			return (float)this.int_0 * this._dataLineTemplate.rectTransform.sizeDelta.y * this._dataLineTemplate.rectTransform.localScale.y;
		}
	}

	// Token: 0x06004327 RID: 17191 RVA: 0x001A4641 File Offset: 0x001A2841
	public void Start()
	{
		this._dataLineTemplate.gameObject.SetActive(false);
	}

	// Token: 0x06004328 RID: 17192 RVA: 0x001A4654 File Offset: 0x001A2854
	public void OnDestroy()
	{
		this.list_0.Clear();
	}

	// Token: 0x06004329 RID: 17193 RVA: 0x003787EC File Offset: 0x003769EC
	public void UpdateText(string text)
	{
		string[] array;
		if (text != null)
		{
			if ((array = text.Split(DebugTextPanelWithManualLayout.char_0, StringSplitOptions.RemoveEmptyEntries)) != null)
			{
				goto IL_1B;
			}
		}
		array = Array.Empty<string>();
		IL_1B:
		string[] array2 = array;
		if (array2 != null)
		{
			this.int_0 = array2.Length;
			for (int i = 0; i < array2.Length; i++)
			{
				Text text2 = (this.list_0.Count <= i) ? this.method_0() : this.list_0[i];
				if (!text2.gameObject.activeSelf)
				{
					text2.gameObject.SetActive(true);
				}
				text2.text = array2[i];
			}
		}
		else
		{
			this.int_0 = 0;
		}
		for (int j = this.int_0; j < this.list_0.Count; j++)
		{
			if (this.list_0[j].gameObject.activeSelf)
			{
				this.list_0[j].gameObject.SetActive(false);
			}
		}
		this.RectTransform.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, this.Single_0);
	}

	// Token: 0x0600432A RID: 17194 RVA: 0x003788DC File Offset: 0x00376ADC
	public Text method_0()
	{
		Text text = UnityEngine.Object.Instantiate<Text>(this._dataLineTemplate, base.transform);
		text.rectTransform.anchoredPosition = text.rectTransform.anchoredPosition.WithY((float)(-1 * this.list_0.Count) * text.rectTransform.sizeDelta.y * text.rectTransform.localScale.y);
		this.list_0.Add(text);
		return text;
	}

	// Token: 0x040036F9 RID: 14073
	private static readonly char[] char_0 = new char[]
	{
		'\n'
	};

	// Token: 0x040036FA RID: 14074
	[SerializeField]
	private Text _dataLineTemplate;

	// Token: 0x040036FB RID: 14075
	private readonly List<Text> list_0 = new List<Text>();

	// Token: 0x040036FC RID: 14076
	private int int_0;

	// Token: 0x040036FD RID: 14077
	private RectTransform rectTransform_0;
}
