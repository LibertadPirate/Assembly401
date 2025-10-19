using System;
using System.Runtime.CompilerServices;
using System.Threading;
using Comfort.Common;
using EFT.InputSystem;
using EFT.UI.Screens;
using UnityEngine;
using UnityEngine.Events;

namespace EFT.UI
{
	// Token: 0x02001E7F RID: 7807
	public class RestorePasswordScreen : EftScreen<RestorePasswordScreen.GClass3886, RestorePasswordScreen>
	{
		// Token: 0x0600F0DE RID: 61662 RVA: 0x00219A03 File Offset: 0x00217C03
		public void Awake()
		{
			this._acceptButton.OnClick.AddListener(new UnityAction(this.method_3));
			this._backButton.OnClick.AddListener(new UnityAction(this.method_4));
		}

		// Token: 0x0600F0DF RID: 61663 RVA: 0x00219A3D File Offset: 0x00217C3D
		public override void Show(RestorePasswordScreen.GClass3886 controller)
		{
			this.Show();
		}

		// Token: 0x0600F0E0 RID: 61664 RVA: 0x00219A45 File Offset: 0x00217C45
		public void Show()
		{
			base.gameObject.SetActive(true);
		}

		// Token: 0x0600F0E1 RID: 61665 RVA: 0x00219A53 File Offset: 0x00217C53
		public override void Close()
		{
			this._login.text = string.Empty;
			base.Close();
		}

		// Token: 0x0600F0E2 RID: 61666 RVA: 0x00219A6B File Offset: 0x00217C6B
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

		// Token: 0x0600F0E4 RID: 61668 RVA: 0x00219A9E File Offset: 0x00217C9E
		[CompilerGenerated]
		public void method_3()
		{
			this.ScreenController.method_11(this._login.text);
		}

		// Token: 0x0600F0E5 RID: 61669 RVA: 0x00219AB6 File Offset: 0x00217CB6
		[CompilerGenerated]
		public void method_4()
		{
			this.ScreenController.CloseScreen();
		}

		// Token: 0x0400B7AD RID: 47021
		[SerializeField]
		private ValidationInputField _login;

		// Token: 0x0400B7AE RID: 47022
		[SerializeField]
		private DefaultUIButton _acceptButton;

		// Token: 0x0400B7AF RID: 47023
		[SerializeField]
		private DefaultUIButton _backButton;

		// Token: 0x0200356A RID: 13674
		public class GClass3886 : CurrentScreenSingletonClass.GClass3861<RestorePasswordScreen.GClass3886, RestorePasswordScreen>
		{
			// Token: 0x17003457 RID: 13399
			// (get) Token: 0x06014EA8 RID: 85672 RVA: 0x0025B181 File Offset: 0x00259381
			public override EEftScreenType ScreenType
			{
				get
				{
					return EEftScreenType.RestorePassword;
				}
			}

			// Token: 0x140004AA RID: 1194
			// (add) Token: 0x06014EA9 RID: 85673 RVA: 0x00701E64 File Offset: 0x00700064
			// (remove) Token: 0x06014EAA RID: 85674 RVA: 0x00701E9C File Offset: 0x0070009C
			public event Action<string> OnRestore
			{
				[CompilerGenerated]
				add
				{
					Action<string> action = this.action_2;
					Action<string> action2;
					do
					{
						action2 = action;
						Action<string> value2 = (Action<string>)Delegate.Combine(action2, value);
						action = Interlocked.CompareExchange<Action<string>>(ref this.action_2, value2, action2);
					}
					while (action != action2);
				}
				[CompilerGenerated]
				remove
				{
					Action<string> action = this.action_2;
					Action<string> action2;
					do
					{
						action2 = action;
						Action<string> value2 = (Action<string>)Delegate.Remove(action2, value);
						action = Interlocked.CompareExchange<Action<string>>(ref this.action_2, value2, action2);
					}
					while (action != action2);
				}
			}

			// Token: 0x17003458 RID: 13400
			// (get) Token: 0x06014EAB RID: 85675 RVA: 0x0025B184 File Offset: 0x00259384
			public override EStateSwitcher MenuChatBarVisibility
			{
				get
				{
					return EStateSwitcher.Disabled;
				}
			}

			// Token: 0x06014EAC RID: 85676 RVA: 0x0025B187 File Offset: 0x00259387
			public void method_11(string login)
			{
				Action<string> action = this.action_2;
				if (action == null)
				{
					return;
				}
				action(login);
			}

			// Token: 0x040119D8 RID: 72152
			[CompilerGenerated]
			private Action<string> action_2;
		}
	}
}
