using System;
using JetBrains.Annotations;
using TMPro;
using UnityEngine;

namespace EFT.UI
{
	// Token: 0x02001F83 RID: 8067
	[UsedImplicitly]
	public class TraderDialogBubble : UIElement
	{
		// Token: 0x0600F8B0 RID: 63664 RVA: 0x005F1218 File Offset: 0x005EF418
		public void Show(GClass3667.GStruct430 line)
		{
			if (this._speakerNameField)
			{
				this._speakerNameField.text = line.SpeakerName;
			}
			if (this._text)
			{
				this._text.text = line.Line;
			}
			base.ShowGameObject();
		}

		// Token: 0x0400BE88 RID: 48776
		[SerializeField]
		private TMP_Text _speakerNameField;

		// Token: 0x0400BE89 RID: 48777
		[SerializeField]
		private TMP_Text _text;
	}
}
