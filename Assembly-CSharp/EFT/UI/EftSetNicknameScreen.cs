using System;
using System.Runtime.CompilerServices;
using System.Threading;
using EFT.InputSystem;
using EFT.UI.Screens;

namespace EFT.UI
{
	// Token: 0x02001DC9 RID: 7625
	public class EftSetNicknameScreen : SetNicknameScreen<EftSetNicknameScreen.GClass3906, EEftScreenType>
	{
		// Token: 0x0600E9C5 RID: 59845 RVA: 0x002142DC File Offset: 0x002124DC
		public void method_6()
		{
			base.SetScreenAvailability(false);
			this.ScreenController.SubmitNickname(this._nicknameInput.text);
		}

		// Token: 0x0600E9C6 RID: 59846 RVA: 0x002142FB File Offset: 0x002124FB
		public override InputNode.ETranslateResult TranslateCommand(ECommand command)
		{
			if (command == ECommand.Enter && this._nextButton.Interactable)
			{
				this.method_6();
				return InputNode.ETranslateResult.Block;
			}
			return InputNode.GetDefaultBlockResult(command);
		}

		// Token: 0x02003421 RID: 13345
		public class GClass3906 : GClass3900<EftSetNicknameScreen.GClass3906, SetNicknameScreen<EftSetNicknameScreen.GClass3906, EEftScreenType>>, GInterface476
		{
			// Token: 0x170033DB RID: 13275
			// (get) Token: 0x06014AC7 RID: 84679 RVA: 0x0025865B File Offset: 0x0025685B
			public override EEftScreenType ScreenType
			{
				get
				{
					return EEftScreenType.SetNickname;
				}
			}

			// Token: 0x140004A0 RID: 1184
			// (add) Token: 0x06014AC8 RID: 84680 RVA: 0x006F7EC0 File Offset: 0x006F60C0
			// (remove) Token: 0x06014AC9 RID: 84681 RVA: 0x006F7EF8 File Offset: 0x006F60F8
			public event Action<string> OnNickNameSubmitted
			{
				[CompilerGenerated]
				add
				{
					Action<string> action = this.action_3;
					Action<string> action2;
					do
					{
						action2 = action;
						Action<string> value2 = (Action<string>)Delegate.Combine(action2, value);
						action = Interlocked.CompareExchange<Action<string>>(ref this.action_3, value2, action2);
					}
					while (action != action2);
				}
				[CompilerGenerated]
				remove
				{
					Action<string> action = this.action_3;
					Action<string> action2;
					do
					{
						action2 = action;
						Action<string> value2 = (Action<string>)Delegate.Remove(action2, value);
						action = Interlocked.CompareExchange<Action<string>>(ref this.action_3, value2, action2);
					}
					while (action != action2);
				}
			}

			// Token: 0x140004A1 RID: 1185
			// (add) Token: 0x06014ACA RID: 84682 RVA: 0x006F7F30 File Offset: 0x006F6130
			// (remove) Token: 0x06014ACB RID: 84683 RVA: 0x006F7F68 File Offset: 0x006F6168
			public event Action<ENicknameError> OnNicknameError
			{
				[CompilerGenerated]
				add
				{
					Action<ENicknameError> action = this.action_4;
					Action<ENicknameError> action2;
					do
					{
						action2 = action;
						Action<ENicknameError> value2 = (Action<ENicknameError>)Delegate.Combine(action2, value);
						action = Interlocked.CompareExchange<Action<ENicknameError>>(ref this.action_4, value2, action2);
					}
					while (action != action2);
				}
				[CompilerGenerated]
				remove
				{
					Action<ENicknameError> action = this.action_4;
					Action<ENicknameError> action2;
					do
					{
						action2 = action;
						Action<ENicknameError> value2 = (Action<ENicknameError>)Delegate.Remove(action2, value);
						action = Interlocked.CompareExchange<Action<ENicknameError>>(ref this.action_4, value2, action2);
					}
					while (action != action2);
				}
			}

			// Token: 0x170033DC RID: 13276
			// (get) Token: 0x06014ACC RID: 84684 RVA: 0x0025865E File Offset: 0x0025685E
			public string ReservedNickname { get; }

			// Token: 0x170033DD RID: 13277
			// (get) Token: 0x06014ACD RID: 84685 RVA: 0x00258666 File Offset: 0x00256866
			public override EStateSwitcher MenuChatBarVisibility
			{
				get
				{
					return EStateSwitcher.Disabled;
				}
			}

			// Token: 0x06014ACE RID: 84686 RVA: 0x00258669 File Offset: 0x00256869
			public GClass3906(string reservedNickname)
			{
				this.ReservedNickname = reservedNickname;
			}

			// Token: 0x06014ACF RID: 84687 RVA: 0x00258678 File Offset: 0x00256878
			public void SubmitNickname(string nickname)
			{
				Action<string> action = this.action_3;
				if (action == null)
				{
					return;
				}
				action(nickname);
			}

			// Token: 0x06014AD0 RID: 84688 RVA: 0x0025868B File Offset: 0x0025688B
			public void ShowNicknameError(ENicknameError error)
			{
				Action<ENicknameError> action = this.action_4;
				if (action == null)
				{
					return;
				}
				action(error);
			}

			// Token: 0x040115AD RID: 71085
			[CompilerGenerated]
			private Action<string> action_3;

			// Token: 0x040115AE RID: 71086
			[CompilerGenerated]
			private Action<ENicknameError> action_4;

			// Token: 0x040115AF RID: 71087
			[CompilerGenerated]
			[NonSerialized]
			public string String_0;
		}
	}
}
