using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

namespace EFT.UI
{
	// Token: 0x02001D6E RID: 7534
	public class TextGameStatsGroupElement : UIElement
	{
		// Token: 0x0600E689 RID: 59017 RVA: 0x005AC9D0 File Offset: 0x005AABD0
		public void SetupGroup(StatGroup group, GInterface461 variableValues)
		{
			this.ginterface461_0 = variableValues;
			base.ShowGameObject();
			this._variableTemplate.HideGameObject();
			if (this._titleText != null)
			{
				this._titleText.text = group.titleKey.Localized(null);
			}
			this.method_1();
			foreach (StatVariable variable in group.variables)
			{
				this.method_0(variable);
			}
		}

		// Token: 0x0600E68A RID: 59018 RVA: 0x005ACA68 File Offset: 0x005AAC68
		public void method_0(StatVariable variable)
		{
			if (!(this._variableTemplate == null) && !(this._variablesContainer == null))
			{
				TextGameStatsVariableElement textGameStatsVariableElement = (this.queue_0.Count > 0) ? this.queue_0.Dequeue() : UnityEngine.Object.Instantiate<TextGameStatsVariableElement>(this._variableTemplate, this._variablesContainer);
				if (textGameStatsVariableElement != null)
				{
					textGameStatsVariableElement.transform.SetAsLastSibling();
					textGameStatsVariableElement.SetupVariable(variable, this.ginterface461_0);
					this.list_0.Add(textGameStatsVariableElement);
				}
				return;
			}
		}

		// Token: 0x0600E68B RID: 59019 RVA: 0x005ACAEC File Offset: 0x005AACEC
		public void method_1()
		{
			foreach (TextGameStatsVariableElement textGameStatsVariableElement in this.list_0)
			{
				if (!(textGameStatsVariableElement == null))
				{
					textGameStatsVariableElement.Close();
					this.queue_0.Enqueue(textGameStatsVariableElement);
				}
			}
			this.list_0.Clear();
		}

		// Token: 0x0600E68C RID: 59020 RVA: 0x00211776 File Offset: 0x0020F976
		public override void Close()
		{
			this.method_1();
			base.Close();
		}

		// Token: 0x0400AE85 RID: 44677
		[SerializeField]
		private TextMeshProUGUI _titleText;

		// Token: 0x0400AE86 RID: 44678
		[SerializeField]
		private Transform _variablesContainer;

		// Token: 0x0400AE87 RID: 44679
		[SerializeField]
		private TextGameStatsVariableElement _variableTemplate;

		// Token: 0x0400AE88 RID: 44680
		private List<TextGameStatsVariableElement> list_0 = new List<TextGameStatsVariableElement>();

		// Token: 0x0400AE89 RID: 44681
		private Queue<TextGameStatsVariableElement> queue_0 = new Queue<TextGameStatsVariableElement>();

		// Token: 0x0400AE8A RID: 44682
		private GInterface461 ginterface461_0;
	}
}
