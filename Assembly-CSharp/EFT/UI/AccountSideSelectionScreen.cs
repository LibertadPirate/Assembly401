using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using Comfort.Common;
using EFT.InputSystem;
using EFT.UI.Screens;
using PlayerIcons;
using UnityEngine;
using UnityEngine.Events;

namespace EFT.UI
{
	// Token: 0x02001DC6 RID: 7622
	public abstract class AccountSideSelectionScreen<TController, TScreenType> : BaseScreen<TController, AccountSideSelectionScreen<TController, TScreenType>, TScreenType> where TController : UserInterfaceClass<TScreenType>.GClass3860<TController, AccountSideSelectionScreen<TController, TScreenType>>, GInterface475 where TScreenType : struct, Enum
	{
		// Token: 0x0600E9A6 RID: 59814 RVA: 0x005B72EC File Offset: 0x005B54EC
		public void Awake()
		{
			this._backButton.OnClick.AddListener(new UnityAction(this.method_9));
			this._nextButton.OnClick.AddListener(new UnityAction(this.method_7));
			this._nextButton.gameObject.SetActive(false);
			this.sonicInfoClass = new SonicInfoClass(this._materialSettings);
		}

		// Token: 0x0600E9A7 RID: 59815 RVA: 0x005B7354 File Offset: 0x005B5554
		public override void Show(TController controller)
		{
			this.Show(controller.BearProfile, controller.UsecProfile, controller.ProfileData, controller.SessionMode, controller.ShowAsRoot, controller.ReservedNickname).HandleExceptions();
		}

		// Token: 0x0600E9A8 RID: 59816 RVA: 0x005B73B0 File Offset: 0x005B55B0
		public Task Show(Profile bearProfile, Profile usecProfile, GClass2305.GClass2307 profileData, ESessionMode sessionMode, bool showAsRoot, string reservedNickname)
		{
			AccountSideSelectionScreen<TController, TScreenType>.Struct1017 @struct;
			@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
			@struct.accountSideSelectionScreen_0 = this;
			@struct.bearProfile = bearProfile;
			@struct.usecProfile = usecProfile;
			@struct.profileData = profileData;
			@struct.showAsRoot = showAsRoot;
			@struct.reservedNickname = reservedNickname;
			@struct.int_0 = -1;
			@struct.asyncTaskMethodBuilder_0.Start<AccountSideSelectionScreen<TController, TScreenType>.Struct1017>(ref @struct);
			return @struct.asyncTaskMethodBuilder_0.Task;
		}

		// Token: 0x0600E9A9 RID: 59817 RVA: 0x005B7420 File Offset: 0x005B5620
		public Task method_3(int stateIndex)
		{
			AccountSideSelectionScreen<TController, TScreenType>.Struct1018 @struct;
			@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
			@struct.accountSideSelectionScreen_0 = this;
			@struct.stateIndex = stateIndex;
			@struct.int_0 = -1;
			@struct.asyncTaskMethodBuilder_0.Start<AccountSideSelectionScreen<TController, TScreenType>.Struct1018>(ref @struct);
			return @struct.asyncTaskMethodBuilder_0.Task;
		}

		// Token: 0x0600E9AA RID: 59818 RVA: 0x00214150 File Offset: 0x00212350
		public void method_4(bool ready)
		{
			this._nextButton.gameObject.SetActive(ready);
		}

		// Token: 0x0600E9AB RID: 59819 RVA: 0x00214163 File Offset: 0x00212363
		public void method_5()
		{
			this._backButton.Interactable = false;
			this._nextButton.Interactable = false;
			this.ScreenController.ShowNextScreen();
		}

		// Token: 0x0600E9AC RID: 59820 RVA: 0x0021418D File Offset: 0x0021238D
		public void method_6()
		{
			base.SoftHide(this._canvasGroup, new Action(this.method_12));
		}

		// Token: 0x0600E9AD RID: 59821 RVA: 0x002141A7 File Offset: 0x002123A7
		public void method_7()
		{
			this.method_8().HandleExceptions();
		}

		// Token: 0x0600E9AE RID: 59822 RVA: 0x005B746C File Offset: 0x005B566C
		public Task method_8()
		{
			AccountSideSelectionScreen<TController, TScreenType>.Struct1016 @struct;
			@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
			@struct.accountSideSelectionScreen_0 = this;
			@struct.int_0 = -1;
			@struct.asyncTaskMethodBuilder_0.Start<AccountSideSelectionScreen<TController, TScreenType>.Struct1016>(ref @struct);
			return @struct.asyncTaskMethodBuilder_0.Task;
		}

		// Token: 0x0600E9AF RID: 59823 RVA: 0x002141B4 File Offset: 0x002123B4
		public void method_9()
		{
			if (this.int_0 > 0)
			{
				this.method_3(this.int_0 - 1).HandleExceptions();
				return;
			}
			this.method_6();
		}

		// Token: 0x0600E9B0 RID: 59824 RVA: 0x005B74B0 File Offset: 0x005B56B0
		public override InputNode.ETranslateResult TranslateCommand(ECommand command)
		{
			if (command.IsCommand(ECommand.Escape) && this.bool_1 && !this.bool_2)
			{
				Singleton<GUISounds>.Instance.PlayUISound(EUISoundType.MenuEscape);
				this.method_9();
				return InputNode.ETranslateResult.BlockAll;
			}
			if (command.IsCommand(ECommand.Enter) && this.bool_1 && this._nextButton.Interactable && this._nextButton.gameObject.activeSelf)
			{
				Singleton<GUISounds>.Instance.PlayUISound(EUISoundType.ButtonClick);
				this.method_7();
				return InputNode.ETranslateResult.BlockAll;
			}
			return InputNode.GetDefaultBlockResult(command);
		}

		// Token: 0x0600E9B1 RID: 59825 RVA: 0x002141D9 File Offset: 0x002123D9
		public void method_10(string nickname)
		{
			this._nextButton.Interactable = true;
		}

		// Token: 0x0600E9B2 RID: 59826 RVA: 0x002141E7 File Offset: 0x002123E7
		public void method_11(string nickname)
		{
			if (this.bool_4)
			{
				return;
			}
			this.bool_3 = false;
			this.bool_4 = true;
			this.ScreenController.SubmitNickname(nickname);
		}

		// Token: 0x0600E9B3 RID: 59827 RVA: 0x005B7538 File Offset: 0x005B5738
		public void NicknameError(ENicknameError error)
		{
			this._headSelectionState.NicknameError(error);
			this.bool_3 = (error == ENicknameError.ValidNickname);
			if (this.bool_3 && this.bool_5)
			{
				this.method_5();
				return;
			}
			this._nextButton.Interactable = true;
			this.bool_5 = false;
			this.bool_4 = false;
		}

		// Token: 0x0600E9B4 RID: 59828 RVA: 0x005B758C File Offset: 0x005B578C
		public override void Close()
		{
			this.int_0 = -1;
			this._nextButton.gameObject.SetActive(false);
			if (this._headSelectionState != null)
			{
				this._headSelectionState.OnNicknameValueChanged -= this.method_10;
				this._headSelectionState.OnNicknameValueChanged -= this.method_11;
			}
			foreach (GClass3745 gclass in this.list_1)
			{
				gclass.Close();
				gclass.OnStateReady -= this.method_4;
			}
			base.Close();
		}

		// Token: 0x0600E9B5 RID: 59829 RVA: 0x00214211 File Offset: 0x00212411
		public AccountSideSelectionScreen()
		{
		}

		// Token: 0x0600E9B6 RID: 59830 RVA: 0x0021422B File Offset: 0x0021242B
		[CompilerGenerated]
		public void method_12()
		{
			this.ScreenController.CloseScreen();
		}

		// Token: 0x0400B151 RID: 45393
		[SerializeField]
		private SideSelectionState _sideSelectionState;

		// Token: 0x0400B152 RID: 45394
		[SerializeField]
		private HeadSelectionState _headSelectionState;

		// Token: 0x0400B153 RID: 45395
		[SerializeField]
		private DefaultUIButton _nextButton;

		// Token: 0x0400B154 RID: 45396
		[SerializeField]
		private DefaultUIButton _backButton;

		// Token: 0x0400B155 RID: 45397
		[SerializeField]
		private CanvasGroup _canvasGroup;

		// Token: 0x0400B156 RID: 45398
		[SerializeField]
		private PlayerIconCreatorSettings _materialSettings;

		// Token: 0x0400B157 RID: 45399
		private List<GClass3745> list_1 = new List<GClass3745>();

		// Token: 0x0400B158 RID: 45400
		private int int_0 = -1;

		// Token: 0x0400B159 RID: 45401
		private bool bool_1;

		// Token: 0x0400B15A RID: 45402
		private bool bool_2;

		// Token: 0x0400B15B RID: 45403
		private SonicInfoClass sonicInfoClass;

		// Token: 0x0400B15C RID: 45404
		private bool bool_3;

		// Token: 0x0400B15D RID: 45405
		private bool bool_4;

		// Token: 0x0400B15E RID: 45406
		private bool bool_5;
	}
}
