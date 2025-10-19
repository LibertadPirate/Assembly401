using System;
using System.Runtime.CompilerServices;
using EFT.InputSystem;
using EFT.UI.Screens;
using UnityEngine;
using UnityEngine.Events;

namespace EFT.UI
{
	// Token: 0x02001DCD RID: 7629
	public abstract class SetNicknameScreen<TController, TScreenType> : BaseScreen<TController, SetNicknameScreen<TController, TScreenType>, TScreenType> where TController : UserInterfaceClass<TScreenType>.GClass3860<TController, SetNicknameScreen<TController, TScreenType>>, GInterface476 where TScreenType : struct, Enum
	{
		// Token: 0x0600E9EC RID: 59884 RVA: 0x002143F7 File Offset: 0x002125F7
		public void Awake()
		{
			this._nextButton.OnClick.AddListener(new UnityAction(this.method_3));
			this._nicknameInput.CurrentErrorType.Bind(new Action<ENicknameError>(this.method_5));
		}

		// Token: 0x0600E9ED RID: 59885 RVA: 0x005B808C File Offset: 0x005B628C
		public override void Show(TController controller)
		{
			SetNicknameScreen<TController, TScreenType>.Class2808 @class = new SetNicknameScreen<TController, TScreenType>.Class2808();
			@class.controller = controller;
			@class.setNicknameScreen_0 = this;
			this.Show(@class.controller.ReservedNickname);
			@class.controller.OnNicknameError += this.method_4;
			this.UI.AddDisposable(new Action(@class.method_0));
		}

		// Token: 0x0600E9EE RID: 59886 RVA: 0x00214432 File Offset: 0x00212632
		public void method_3()
		{
			this.SetScreenAvailability(false);
			this.ScreenController.SubmitNickname(this._nicknameInput.text);
		}

		// Token: 0x0600E9EF RID: 59887 RVA: 0x00214456 File Offset: 0x00212656
		public void method_4(ENicknameError error)
		{
			this._nicknameInput.ShowError(error);
			this.SetScreenAvailability(true);
		}

		// Token: 0x0600E9F0 RID: 59888 RVA: 0x005B80F8 File Offset: 0x005B62F8
		public void Show(string reservedNickname)
		{
			this.UI.Dispose();
			this.ShowGameObject(false);
			if (string.IsNullOrEmpty(this._nicknameInput.text) && !string.IsNullOrEmpty(reservedNickname))
			{
				this._nicknameInput.text = reservedNickname;
			}
			this.SetScreenAvailability(true);
		}

		// Token: 0x0600E9F1 RID: 59889 RVA: 0x0021446B File Offset: 0x0021266B
		public void SetScreenAvailability(bool value)
		{
			MonoBehaviourSingleton<PreloaderUI>.Instance.SetLoaderStatus(!value);
			this._nextButton.gameObject.SetActive(value);
			this._nicknameInput.interactable = value;
		}

		// Token: 0x0600E9F2 RID: 59890 RVA: 0x00214498 File Offset: 0x00212698
		public override InputNode.ETranslateResult TranslateCommand(ECommand command)
		{
			if (command == ECommand.Enter && this._nextButton.Interactable)
			{
				this.method_3();
				return InputNode.ETranslateResult.Block;
			}
			return InputNode.GetDefaultBlockResult(command);
		}

		// Token: 0x0600E9F3 RID: 59891 RVA: 0x002144BA File Offset: 0x002126BA
		public SetNicknameScreen()
		{
		}

		// Token: 0x0600E9F4 RID: 59892 RVA: 0x002144C2 File Offset: 0x002126C2
		[CompilerGenerated]
		public void method_5(ENicknameError error)
		{
			if (error - ENicknameError.TooShort > 3)
			{
				if (error != ENicknameError.NicknameChangeTimeout)
				{
					this._nextButton.Interactable = true;
					return;
				}
			}
			this._nextButton.Interactable = false;
		}

		// Token: 0x0400B178 RID: 45432
		[SerializeField]
		protected ValidationInputField _nicknameInput;

		// Token: 0x0400B179 RID: 45433
		[SerializeField]
		protected DefaultUIButton _nextButton;

		// Token: 0x02003428 RID: 13352
		[CompilerGenerated]
		public class Class2808
		{
			// Token: 0x06014AE4 RID: 84708 RVA: 0x00258768 File Offset: 0x00256968
			public void method_0()
			{
				this.controller.OnNicknameError -= this.setNicknameScreen_0.method_4;
			}

			// Token: 0x040115C3 RID: 71107
			public T controller;

			// Token: 0x040115C4 RID: 71108
			public SetNicknameScreen<T, U> setNicknameScreen_0;
		}
	}
}
