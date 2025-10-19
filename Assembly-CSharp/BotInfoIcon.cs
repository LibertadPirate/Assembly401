using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

// Token: 0x020007F7 RID: 2039
public class BotInfoIcon : MonoBehaviour
{
	// Token: 0x0600430E RID: 17166 RVA: 0x001A44E9 File Offset: 0x001A26E9
	public void SetBool(bool value)
	{
		this.bool_0 = value;
		this._icon.color = (value ? this._trueColor : this._falseColor);
	}

	// Token: 0x0600430F RID: 17167 RVA: 0x001A450E File Offset: 0x001A270E
	public void SetInt(int value)
	{
		this.int_0 = value;
		this._icon.color = this._additionalColors[value % this._additionalColors.Count];
	}

	// Token: 0x06004310 RID: 17168 RVA: 0x001A453A File Offset: 0x001A273A
	public void SetColor(Color color)
	{
		this._icon.color = color;
	}

	// Token: 0x040036C0 RID: 14016
	[SerializeField]
	private Image _icon;

	// Token: 0x040036C1 RID: 14017
	[SerializeField]
	private Color _trueColor;

	// Token: 0x040036C2 RID: 14018
	[SerializeField]
	private Color _falseColor;

	// Token: 0x040036C3 RID: 14019
	[SerializeField]
	private List<Color> _additionalColors = new List<Color>();

	// Token: 0x040036C4 RID: 14020
	private bool bool_0;

	// Token: 0x040036C5 RID: 14021
	private int int_0;
}
