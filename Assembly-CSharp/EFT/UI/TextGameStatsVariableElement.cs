using System;
using TMPro;
using UnityEngine;

namespace EFT.UI
{
	// Token: 0x02001D71 RID: 7537
	public class TextGameStatsVariableElement : UIElement
	{
		// Token: 0x0600E69A RID: 59034 RVA: 0x00211832 File Offset: 0x0020FA32
		public void SetupVariable(StatVariable variable, GInterface461 saveStorage)
		{
			base.ShowGameObject();
			this.statVariable_0 = variable;
			this.ginterface461_0 = saveStorage;
			this.UpdateDisplay();
		}

		// Token: 0x0600E69B RID: 59035 RVA: 0x005AD37C File Offset: 0x005AB57C
		public void UpdateDisplay()
		{
			if (this.statVariable_0 != null && !(this._displayText == null))
			{
				int variableValue = this.ginterface461_0.GetVariableValue(this.statVariable_0.Id);
				this._displayText.text = this.statVariable_0.GetDisplayText(variableValue);
				return;
			}
		}

		// Token: 0x0400AE9E RID: 44702
		[SerializeField]
		private TextMeshProUGUI _displayText;

		// Token: 0x0400AE9F RID: 44703
		private StatVariable statVariable_0;

		// Token: 0x0400AEA0 RID: 44704
		private GInterface461 ginterface461_0;
	}
}
