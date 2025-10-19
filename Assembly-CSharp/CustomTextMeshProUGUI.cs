using System;
using TMPro;
using UnityEngine;

// Token: 0x0200080D RID: 2061
[Obsolete("Use TextMeshProUGUI instead")]
public class CustomTextMeshProUGUI : TextMeshProUGUI
{
	// Token: 0x0600438A RID: 17290 RVA: 0x00379724 File Offset: 0x00377924
	public void SetFontStyle(FontStyle style)
	{
		FontStyles fontStyle = FontStyles.Normal;
		switch (style)
		{
		case FontStyle.Bold:
			fontStyle = FontStyles.Bold;
			break;
		case FontStyle.Italic:
			fontStyle = FontStyles.Italic;
			break;
		case FontStyle.BoldAndItalic:
			fontStyle = FontStyles.Italic;
			break;
		}
		base.fontStyle = fontStyle;
	}
}
