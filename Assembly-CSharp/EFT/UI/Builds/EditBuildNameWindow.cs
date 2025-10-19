using System;
using EFT.InputSystem;
using TMPro;
using UnityEngine;
using UnityEngine.Events;

namespace EFT.UI.Builds
{
	// Token: 0x020020C4 RID: 8388
	public class EditBuildNameWindow : Window<GClass3838>
	{
		// Token: 0x17002B5F RID: 11103
		// (get) Token: 0x06010630 RID: 67120 RVA: 0x0022A68D File Offset: 0x0022888D
		public override bool ShowOnTop
		{
			get
			{
				return true;
			}
		}

		// Token: 0x06010631 RID: 67121 RVA: 0x0022A690 File Offset: 0x00228890
		public override void Awake()
		{
			base.Awake();
			this._saveButtonSpawner.OnClick.AddListener(new UnityAction(this.method_3));
		}

		// Token: 0x06010632 RID: 67122 RVA: 0x0062901C File Offset: 0x0062721C
		public GClass3838 Show(string savedName, string caption, string placeholderText)
		{
			base.Show();
			this._inputField.text = savedName;
			base.Caption.text = caption;
			this._placeholderText.text = placeholderText;
			base.WindowTransform.SetInCenter();
			this.UI.AddDisposable(this._inputField.HasError.Bind(new Action<bool>(this.method_2)));
			return base.WindowContext;
		}

		// Token: 0x06010633 RID: 67123 RVA: 0x0022A6B4 File Offset: 0x002288B4
		public void method_2(bool hasError)
		{
			this._saveButtonSpawner.Interactable = !hasError;
		}

		// Token: 0x06010634 RID: 67124 RVA: 0x0022A6C5 File Offset: 0x002288C5
		public void method_3()
		{
			if (!this._saveButtonSpawner.Interactable)
			{
				return;
			}
			base.WindowContext.Accept(this._inputField.text);
		}

		// Token: 0x06010635 RID: 67125 RVA: 0x0022A6EB File Offset: 0x002288EB
		public override InputNode.ETranslateResult TranslateCommand(ECommand command)
		{
			if (command.IsCommand(ECommand.Enter))
			{
				this.method_3();
				return InputNode.ETranslateResult.Block;
			}
			return base.TranslateCommand(command);
		}

		// Token: 0x0400C9E2 RID: 51682
		[SerializeField]
		private ValidationInputField _inputField;

		// Token: 0x0400C9E3 RID: 51683
		[SerializeField]
		private DefaultUIButton _saveButtonSpawner;

		// Token: 0x0400C9E4 RID: 51684
		[SerializeField]
		private TextMeshProUGUI _placeholderText;
	}
}
