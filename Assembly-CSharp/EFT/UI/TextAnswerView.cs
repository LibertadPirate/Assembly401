using System;
using TMPro;
using UnityEngine;
using UnityEngine.Events;

namespace EFT.UI
{
	// Token: 0x02001EE1 RID: 7905
	public class TextAnswerView : AnswersContainerView<GClass2375>
	{
		// Token: 0x0600F330 RID: 62256 RVA: 0x005DEC54 File Offset: 0x005DCE54
		public override void Show(GClass2375 question)
		{
			this._question = question;
			this._inputField.characterLimit = question.template.answersLimit;
			this._inputField.text = this._question.answer.value;
			this._inputField.onValueChanged.RemoveListener(new UnityAction<string>(this.OnInputFieldValueChanged));
			this._inputField.onValueChanged.AddListener(new UnityAction<string>(this.OnInputFieldValueChanged));
			this.OnInputFieldValueChanged(this._inputField.text);
			base.ShowGameObject();
		}

		// Token: 0x0600F331 RID: 62257 RVA: 0x005DECE8 File Offset: 0x005DCEE8
		public void OnInputFieldValueChanged(string value)
		{
			this._charLimitText.text = string.Format("{0}/{1}", this._inputField.text.Length, this._inputField.characterLimit);
			this.CollectAnswer();
		}

		// Token: 0x0600F332 RID: 62258 RVA: 0x0021B7B7 File Offset: 0x002199B7
		public override void CollectAnswer()
		{
			if (this._question == null)
			{
				return;
			}
			this._question.SetAnswer(this._inputField.text);
		}

		// Token: 0x0400BA21 RID: 47649
		[SerializeField]
		private TMP_Text _charLimitText;

		// Token: 0x0400BA22 RID: 47650
		[SerializeField]
		private TMP_InputField _inputField;
	}
}
