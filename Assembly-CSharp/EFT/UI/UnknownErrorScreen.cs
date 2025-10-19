using System;
using Comfort.Common;
using EFT.InputSystem;
using UnityEngine;
using UnityEngine.Events;

namespace EFT.UI
{
	// Token: 0x02001D59 RID: 7513
	public class UnknownErrorScreen : UIInputNode
	{
		// Token: 0x0600E5ED RID: 58861 RVA: 0x00210E8A File Offset: 0x0020F08A
		public void Awake()
		{
			this._copyButton.OnClick.AddListener(new UnityAction(this.method_1));
			this._closeButton.OnClick.AddListener(new UnityAction(this.method_0));
		}

		// Token: 0x0600E5EE RID: 58862 RVA: 0x005AAE20 File Offset: 0x005A9020
		public void Show(string header, string message, string fullDescription, Action acceptCallback = null)
		{
			this.ShowGameObject(false);
			this.action_0 = acceptCallback;
			if (Singleton<GUISounds>.Instantiated)
			{
				Singleton<GUISounds>.Instance.PlayUISound(EUISoundType.ErrorMessage);
			}
			this._errorHeader.text = (string.IsNullOrEmpty(header) ? "ERROR" : header);
			this._errorMessage.text = message;
			this._errorDescription.text = fullDescription;
			ItemUiContext.Instance.CloseAllWindows();
			MonoBehaviourSingleton<PreloaderUI>.Instance.ClearErrorQueue();
		}

		// Token: 0x0600E5EF RID: 58863 RVA: 0x00210EC4 File Offset: 0x0020F0C4
		public override ECursorResult ShouldLockCursor()
		{
			return ECursorResult.ShowCursor;
		}

		// Token: 0x0600E5F0 RID: 58864 RVA: 0x00210EC7 File Offset: 0x0020F0C7
		public override void TranslateAxes(ref float[] axes)
		{
			axes = null;
		}

		// Token: 0x0600E5F1 RID: 58865 RVA: 0x00210ECC File Offset: 0x0020F0CC
		public override InputNode.ETranslateResult TranslateCommand(ECommand command)
		{
			if (command.IsCommand(ECommand.Escape))
			{
				Singleton<GUISounds>.Instance.PlayUISound(EUISoundType.MenuEscape);
				this.method_0();
			}
			return InputNode.ETranslateResult.BlockAll;
		}

		// Token: 0x0600E5F2 RID: 58866 RVA: 0x00210EEB File Offset: 0x0020F0EB
		public void Update()
		{
			if (base.isActiveAndEnabled)
			{
				UIEventSystem.Instance.Enable();
			}
		}

		// Token: 0x0600E5F3 RID: 58867 RVA: 0x00210EFF File Offset: 0x0020F0FF
		public void method_0()
		{
			Action action = this.action_0;
			if (action != null)
			{
				action();
			}
			this.Close();
		}

		// Token: 0x0600E5F4 RID: 58868 RVA: 0x00210F18 File Offset: 0x0020F118
		public void method_1()
		{
			GUIUtility.systemCopyBuffer = this._errorDescription.text;
		}

		// Token: 0x0400AE15 RID: 44565
		private const string string_0 = "ERROR";

		// Token: 0x0400AE16 RID: 44566
		private Action action_0;

		// Token: 0x0400AE17 RID: 44567
		[SerializeField]
		private CustomTextMeshProUGUI _errorHeader;

		// Token: 0x0400AE18 RID: 44568
		[SerializeField]
		private CustomTextMeshProUGUI _errorMessage;

		// Token: 0x0400AE19 RID: 44569
		[SerializeField]
		private CustomTextMeshProUGUI _errorDescription;

		// Token: 0x0400AE1A RID: 44570
		[SerializeField]
		private DefaultUIButton _closeButton;

		// Token: 0x0400AE1B RID: 44571
		[SerializeField]
		private DefaultUIButton _copyButton;
	}
}
