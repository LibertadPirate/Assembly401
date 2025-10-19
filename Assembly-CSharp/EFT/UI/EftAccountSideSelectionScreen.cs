using System;
using System.Runtime.CompilerServices;
using System.Threading;
using EFT.UI.Screens;

namespace EFT.UI
{
	// Token: 0x02001DC7 RID: 7623
	public class EftAccountSideSelectionScreen : AccountSideSelectionScreen<EftAccountSideSelectionScreen.GClass3905, EEftScreenType>
	{
		// Token: 0x0200341D RID: 13341
		public class GClass3905 : GClass3900<EftAccountSideSelectionScreen.GClass3905, AccountSideSelectionScreen<EftAccountSideSelectionScreen.GClass3905, EEftScreenType>>, GInterface475
		{
			// Token: 0x170033D3 RID: 13267
			// (get) Token: 0x06014AB2 RID: 84658 RVA: 0x002585A0 File Offset: 0x002567A0
			public override EEftScreenType ScreenType
			{
				get
				{
					return EEftScreenType.SelectPlayerSide;
				}
			}

			// Token: 0x1400049E RID: 1182
			// (add) Token: 0x06014AB3 RID: 84659 RVA: 0x006F7B60 File Offset: 0x006F5D60
			// (remove) Token: 0x06014AB4 RID: 84660 RVA: 0x006F7B98 File Offset: 0x006F5D98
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

			// Token: 0x1400049F RID: 1183
			// (add) Token: 0x06014AB5 RID: 84661 RVA: 0x006F7BD0 File Offset: 0x006F5DD0
			// (remove) Token: 0x06014AB6 RID: 84662 RVA: 0x006F7C08 File Offset: 0x006F5E08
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

			// Token: 0x170033D4 RID: 13268
			// (get) Token: 0x06014AB7 RID: 84663 RVA: 0x002585A3 File Offset: 0x002567A3
			public Profile BearProfile { get; }

			// Token: 0x170033D5 RID: 13269
			// (get) Token: 0x06014AB8 RID: 84664 RVA: 0x002585AB File Offset: 0x002567AB
			public Profile UsecProfile { get; }

			// Token: 0x170033D6 RID: 13270
			// (get) Token: 0x06014AB9 RID: 84665 RVA: 0x002585B3 File Offset: 0x002567B3
			public ESessionMode SessionMode { get; }

			// Token: 0x170033D7 RID: 13271
			// (get) Token: 0x06014ABA RID: 84666 RVA: 0x002585BB File Offset: 0x002567BB
			public bool ShowAsRoot { get; }

			// Token: 0x170033D8 RID: 13272
			// (get) Token: 0x06014ABB RID: 84667 RVA: 0x002585C3 File Offset: 0x002567C3
			public string ReservedNickname { get; }

			// Token: 0x170033D9 RID: 13273
			// (get) Token: 0x06014ABC RID: 84668 RVA: 0x002585CB File Offset: 0x002567CB
			public override EStateSwitcher MenuChatBarVisibility
			{
				get
				{
					return EStateSwitcher.Disabled;
				}
			}

			// Token: 0x170033DA RID: 13274
			// (get) Token: 0x06014ABD RID: 84669 RVA: 0x002585CE File Offset: 0x002567CE
			public GClass2305.GClass2307 ProfileData { get; }

			// Token: 0x06014ABE RID: 84670 RVA: 0x002585D6 File Offset: 0x002567D6
			public GClass3905(Profile bearProfile, Profile usecProfile, GClass2305.GClass2307 profileData, ESessionMode sessionMode, bool showAsRoot, string reservedNickname)
			{
				this.BearProfile = bearProfile;
				this.UsecProfile = usecProfile;
				this.ProfileData = profileData;
				this.SessionMode = sessionMode;
				this.ShowAsRoot = showAsRoot;
				this.ReservedNickname = reservedNickname;
			}

			// Token: 0x06014ABF RID: 84671 RVA: 0x0025860B File Offset: 0x0025680B
			public void SubmitNickname(string nickname)
			{
				Action<string> action = this.action_3;
				if (action == null)
				{
					return;
				}
				action(nickname);
			}

			// Token: 0x06014AC0 RID: 84672 RVA: 0x0025861E File Offset: 0x0025681E
			public void ShowNicknameError(ENicknameError error)
			{
				Action<ENicknameError> action = this.action_4;
				if (action == null)
				{
					return;
				}
				action(error);
			}

			// Token: 0x04011598 RID: 71064
			[CompilerGenerated]
			private Action<string> action_3;

			// Token: 0x04011599 RID: 71065
			[CompilerGenerated]
			private Action<ENicknameError> action_4;

			// Token: 0x0401159A RID: 71066
			[CompilerGenerated]
			[NonSerialized]
			public Profile Profile_0;

			// Token: 0x0401159B RID: 71067
			[CompilerGenerated]
			[NonSerialized]
			public Profile Profile_1;

			// Token: 0x0401159C RID: 71068
			[CompilerGenerated]
			[NonSerialized]
			public ESessionMode EsessionMode_0;

			// Token: 0x0401159D RID: 71069
			[CompilerGenerated]
			[NonSerialized]
			public bool Bool_4;

			// Token: 0x0401159E RID: 71070
			[CompilerGenerated]
			[NonSerialized]
			public string String_0;

			// Token: 0x0401159F RID: 71071
			[CompilerGenerated]
			[NonSerialized]
			public GClass2305.GClass2307 Gclass2307_0;
		}
	}
}
