using System;
using System.Runtime.CompilerServices;
using Comfort.Common;
using EFT.InputSystem;
using EFT.UI.Screens;
using UnityEngine;
using UnityEngine.Events;

namespace EFT.UI
{
	// Token: 0x02001F59 RID: 8025
	public abstract class ValidateDeviceIdScreen<TController, TScreenType> : BaseScreen<TController, ValidateDeviceIdScreen<TController, TScreenType>, TScreenType> where TController : UserInterfaceClass<TScreenType>.GClass3860<TController, ValidateDeviceIdScreen<TController, TScreenType>>, GInterface491 where TScreenType : struct, Enum
	{
		// Token: 0x0600F773 RID: 63347 RVA: 0x005ED284 File Offset: 0x005EB484
		public void Awake()
		{
			this._nextButton.OnClick.AddListener(new UnityAction(this.method_4));
			this._cancelButton.OnClick.AddListener(new UnityAction(this.method_5));
			this._deviceIdInputField.onValueChanged.AddListener(new UnityAction<string>(this.method_6));
		}

		// Token: 0x0600F774 RID: 63348 RVA: 0x0021EDB9 File Offset: 0x0021CFB9
		public override void Show(TController controller)
		{
			this.Show();
		}

		// Token: 0x0600F775 RID: 63349 RVA: 0x0021EDC1 File Offset: 0x0021CFC1
		public void Show()
		{
			this._deviceIdInputField.text = "";
			this.ErrorShow(string.Empty);
			this._nextButton.gameObject.SetActive(true);
			this.Display();
		}

		// Token: 0x0600F776 RID: 63350 RVA: 0x0021EDF5 File Offset: 0x0021CFF5
		public void method_3()
		{
			this.ScreenController.ValidateDeviceId(this._deviceIdInputField.text);
		}

		// Token: 0x0600F777 RID: 63351 RVA: 0x0021EE12 File Offset: 0x0021D012
		public void ErrorShow(string err)
		{
			this._nextButton.gameObject.SetActive(true);
			this._errorLabel.text = err;
		}

		// Token: 0x0600F778 RID: 63352 RVA: 0x0021EE31 File Offset: 0x0021D031
		public void Update()
		{
			if ((Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.KeypadEnter)) && !string.IsNullOrEmpty(this._deviceIdInputField.text))
			{
				this.method_3();
			}
		}

		// Token: 0x0600F779 RID: 63353 RVA: 0x0021EE60 File Offset: 0x0021D060
		public override InputNode.ETranslateResult TranslateCommand(ECommand command)
		{
			if (command.IsCommand(ECommand.Escape))
			{
				Singleton<GUISounds>.Instance.PlayUISound(EUISoundType.MenuEscape);
				this.ScreenController.CloseScreen();
				return InputNode.ETranslateResult.BlockAll;
			}
			return InputNode.GetDefaultBlockResult(command);
		}

		// Token: 0x0600F77A RID: 63354 RVA: 0x0021EE90 File Offset: 0x0021D090
		public ValidateDeviceIdScreen()
		{
		}

		// Token: 0x0600F77B RID: 63355 RVA: 0x0021EE98 File Offset: 0x0021D098
		[CompilerGenerated]
		public void method_4()
		{
			this._nextButton.gameObject.SetActive(false);
			this.method_3();
		}

		// Token: 0x0600F77C RID: 63356 RVA: 0x0021EEB1 File Offset: 0x0021D0B1
		[CompilerGenerated]
		public void method_5()
		{
			this.ScreenController.CloseScreen();
		}

		// Token: 0x0600F77D RID: 63357 RVA: 0x0021EEC3 File Offset: 0x0021D0C3
		[CompilerGenerated]
		public void method_6(string arg)
		{
			this._deviceIdInputField.text = arg.ToUpper();
		}

		// Token: 0x0400BD75 RID: 48501
		[SerializeField]
		private CustomTextMeshProInputField _deviceIdInputField;

		// Token: 0x0400BD76 RID: 48502
		[SerializeField]
		private CustomTextMeshProUGUI _errorLabel;

		// Token: 0x0400BD77 RID: 48503
		[SerializeField]
		private DefaultUIButton _nextButton;

		// Token: 0x0400BD78 RID: 48504
		[SerializeField]
		private DefaultUIButton _cancelButton;
	}
}
