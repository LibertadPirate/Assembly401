using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using Comfort.Common;
using EFT.InputSystem;
using UnityEngine;

namespace EFT.UI.Screens
{
	// Token: 0x02001FBC RID: 8124
	public abstract class StatedEftScreen<TController, TScreen> : EftScreen<TController, TScreen> where TController : GClass3900<TController, TScreen> where TScreen : EftScreen<TController, TScreen>
	{
		// Token: 0x170029CE RID: 10702
		// (get) Token: 0x0600FA86 RID: 64134 RVA: 0x00221334 File Offset: 0x0021F534
		public virtual bool CanGoBack
		{
			get
			{
				return true;
			}
		}

		// Token: 0x0600FA87 RID: 64135 RVA: 0x005F935C File Offset: 0x005F755C
		public virtual Task Show()
		{
			StatedEftScreen<TController, TScreen>.Struct1194 @struct;
			@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
			@struct.statedEftScreen_0 = this;
			@struct.int_0 = -1;
			@struct.asyncTaskMethodBuilder_0.Start<StatedEftScreen<TController, TScreen>.Struct1194>(ref @struct);
			return @struct.asyncTaskMethodBuilder_0.Task;
		}

		// Token: 0x0600FA88 RID: 64136 RVA: 0x005F93A0 File Offset: 0x005F75A0
		public virtual Task ShowAnotherState(int stateIndex)
		{
			StatedEftScreen<TController, TScreen>.Struct1195 @struct;
			@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
			@struct.statedEftScreen_0 = this;
			@struct.stateIndex = stateIndex;
			@struct.int_0 = -1;
			@struct.asyncTaskMethodBuilder_0.Start<StatedEftScreen<TController, TScreen>.Struct1195>(ref @struct);
			return @struct.asyncTaskMethodBuilder_0.Task;
		}

		// Token: 0x0600FA89 RID: 64137 RVA: 0x00221337 File Offset: 0x0021F537
		public void method_3(bool ready)
		{
			this._nextButton.Interactable = ready;
		}

		// Token: 0x0600FA8A RID: 64138 RVA: 0x00221345 File Offset: 0x0021F545
		public virtual void ShowNextScreen()
		{
			this.SetInteractable(false);
			this.ScreenController.ShowNextScreen();
		}

		// Token: 0x0600FA8B RID: 64139 RVA: 0x0022135E File Offset: 0x0021F55E
		public void SetInteractable(bool interactable)
		{
			this._backButton.Interactable = interactable;
			this._nextButton.Interactable = interactable;
			this.bool_2 = interactable;
		}

		// Token: 0x0600FA8C RID: 64140 RVA: 0x0022137F File Offset: 0x0021F57F
		public void method_4()
		{
			base.SoftHide(this._canvasGroup, new Action(this.method_7));
		}

		// Token: 0x0600FA8D RID: 64141 RVA: 0x00221399 File Offset: 0x0021F599
		public void method_5()
		{
			this.NextButtonPressedHandlerAsync().HandleExceptions();
		}

		// Token: 0x0600FA8E RID: 64142 RVA: 0x005F93EC File Offset: 0x005F75EC
		public virtual Task NextButtonPressedHandlerAsync()
		{
			StatedEftScreen<TController, TScreen>.Struct1193 @struct;
			@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
			@struct.statedEftScreen_0 = this;
			@struct.int_0 = -1;
			@struct.asyncTaskMethodBuilder_0.Start<StatedEftScreen<TController, TScreen>.Struct1193>(ref @struct);
			return @struct.asyncTaskMethodBuilder_0.Task;
		}

		// Token: 0x0600FA8F RID: 64143 RVA: 0x002213A6 File Offset: 0x0021F5A6
		public void method_6()
		{
			if (this._currentSelectedStateIndex > 0)
			{
				this.ShowAnotherState(this._currentSelectedStateIndex - 1).HandleExceptions();
				return;
			}
			this.method_4();
		}

		// Token: 0x0600FA90 RID: 64144 RVA: 0x005F9430 File Offset: 0x005F7630
		public override InputNode.ETranslateResult TranslateCommand(ECommand command)
		{
			if (command.IsCommand(ECommand.Escape) && this.bool_1 && this.bool_2)
			{
				Singleton<GUISounds>.Instance.PlayUISound(EUISoundType.MenuEscape);
				this.method_6();
				return InputNode.ETranslateResult.BlockAll;
			}
			if (command.IsCommand(ECommand.Enter) && this.bool_1 && this._nextButton.Interactable && this._nextButton.gameObject.activeSelf)
			{
				Singleton<GUISounds>.Instance.PlayUISound(EUISoundType.ButtonClick);
				this.method_5();
				return InputNode.ETranslateResult.BlockAll;
			}
			return InputNode.GetDefaultBlockResult(command);
		}

		// Token: 0x0600FA91 RID: 64145 RVA: 0x002213CB File Offset: 0x0021F5CB
		public override void Close()
		{
			this._currentSelectedStateIndex = -1;
			this._nextButton.Interactable = false;
			base.Close();
		}

		// Token: 0x0600FA92 RID: 64146 RVA: 0x002213E6 File Offset: 0x0021F5E6
		public StatedEftScreen()
		{
		}

		// Token: 0x0600FA93 RID: 64147 RVA: 0x00221400 File Offset: 0x0021F600
		[CompilerGenerated]
		public void method_7()
		{
			this.ScreenController.CloseScreen();
		}

		// Token: 0x0400C092 RID: 49298
		[SerializeField]
		protected DefaultUIButton _nextButton;

		// Token: 0x0400C093 RID: 49299
		[SerializeField]
		protected DefaultUIButton _backButton;

		// Token: 0x0400C094 RID: 49300
		[SerializeField]
		protected CanvasGroup _canvasGroup;

		// Token: 0x0400C095 RID: 49301
		protected List<GClass3745> _registeredStates = new List<GClass3745>();

		// Token: 0x0400C096 RID: 49302
		protected int _currentSelectedStateIndex = -1;

		// Token: 0x0400C097 RID: 49303
		private bool bool_1;

		// Token: 0x0400C098 RID: 49304
		private bool bool_2;
	}
}
