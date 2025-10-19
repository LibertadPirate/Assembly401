using System;
using System.Runtime.CompilerServices;
using System.Threading;
using EFT.UI.Screens;

namespace EFT.UI
{
	// Token: 0x02001DE3 RID: 7651
	public class EftLoginScreen : LoginScreen<EftLoginScreen.GClass3868, EEftScreenType>
	{
		// Token: 0x0200344E RID: 13390
		public class GClass3868 : CurrentScreenSingletonClass.GClass3861<EftLoginScreen.GClass3868, LoginScreen<EftLoginScreen.GClass3868, EEftScreenType>>, GInterface480
		{
			// Token: 0x140004A2 RID: 1186
			// (add) Token: 0x06014B29 RID: 84777 RVA: 0x006F97CC File Offset: 0x006F79CC
			// (remove) Token: 0x06014B2A RID: 84778 RVA: 0x006F9804 File Offset: 0x006F7A04
			public event Action<string, string, bool, Action<string, double>> OnLogin
			{
				[CompilerGenerated]
				add
				{
					Action<string, string, bool, Action<string, double>> action = this.action_2;
					Action<string, string, bool, Action<string, double>> action2;
					do
					{
						action2 = action;
						Action<string, string, bool, Action<string, double>> value2 = (Action<string, string, bool, Action<string, double>>)Delegate.Combine(action2, value);
						action = Interlocked.CompareExchange<Action<string, string, bool, Action<string, double>>>(ref this.action_2, value2, action2);
					}
					while (action != action2);
				}
				[CompilerGenerated]
				remove
				{
					Action<string, string, bool, Action<string, double>> action = this.action_2;
					Action<string, string, bool, Action<string, double>> action2;
					do
					{
						action2 = action;
						Action<string, string, bool, Action<string, double>> value2 = (Action<string, string, bool, Action<string, double>>)Delegate.Remove(action2, value);
						action = Interlocked.CompareExchange<Action<string, string, bool, Action<string, double>>>(ref this.action_2, value2, action2);
					}
					while (action != action2);
				}
			}

			// Token: 0x140004A3 RID: 1187
			// (add) Token: 0x06014B2B RID: 84779 RVA: 0x006F983C File Offset: 0x006F7A3C
			// (remove) Token: 0x06014B2C RID: 84780 RVA: 0x006F9874 File Offset: 0x006F7A74
			public event Action OnRestore
			{
				[CompilerGenerated]
				add
				{
					Action action = this.action_3;
					Action action2;
					do
					{
						action2 = action;
						Action value2 = (Action)Delegate.Combine(action2, value);
						action = Interlocked.CompareExchange<Action>(ref this.action_3, value2, action2);
					}
					while (action != action2);
				}
				[CompilerGenerated]
				remove
				{
					Action action = this.action_3;
					Action action2;
					do
					{
						action2 = action;
						Action value2 = (Action)Delegate.Remove(action2, value);
						action = Interlocked.CompareExchange<Action>(ref this.action_3, value2, action2);
					}
					while (action != action2);
				}
			}

			// Token: 0x170033E4 RID: 13284
			// (get) Token: 0x06014B2D RID: 84781 RVA: 0x002589BE File Offset: 0x00256BBE
			public override EEftScreenType ScreenType
			{
				get
				{
					return EEftScreenType.Login;
				}
			}

			// Token: 0x170033E5 RID: 13285
			// (get) Token: 0x06014B2E RID: 84782 RVA: 0x002589C1 File Offset: 0x00256BC1
			public override bool MainEnvironment
			{
				get
				{
					return true;
				}
			}

			// Token: 0x170033E6 RID: 13286
			// (get) Token: 0x06014B2F RID: 84783 RVA: 0x002589C4 File Offset: 0x00256BC4
			public override EStateSwitcher MenuChatBarVisibility
			{
				get
				{
					return EStateSwitcher.Disabled;
				}
			}

			// Token: 0x170033E7 RID: 13287
			// (get) Token: 0x06014B30 RID: 84784 RVA: 0x002589C7 File Offset: 0x00256BC7
			public override EStateSwitcher TaskBarButtonsAvailability
			{
				get
				{
					return EStateSwitcher.Disabled;
				}
			}

			// Token: 0x170033E8 RID: 13288
			// (get) Token: 0x06014B31 RID: 84785 RVA: 0x002589CA File Offset: 0x00256BCA
			public override EStateSwitcher EnvironmentOverlay
			{
				get
				{
					return EStateSwitcher.Disabled;
				}
			}

			// Token: 0x170033E9 RID: 13289
			// (get) Token: 0x06014B32 RID: 84786 RVA: 0x002589CD File Offset: 0x00256BCD
			// (set) Token: 0x06014B33 RID: 84787 RVA: 0x002589D5 File Offset: 0x00256BD5
			public string Login { get; set; }

			// Token: 0x170033EA RID: 13290
			// (get) Token: 0x06014B34 RID: 84788 RVA: 0x002589DE File Offset: 0x00256BDE
			// (set) Token: 0x06014B35 RID: 84789 RVA: 0x002589E6 File Offset: 0x00256BE6
			public string Password { get; set; }

			// Token: 0x170033EB RID: 13291
			// (get) Token: 0x06014B36 RID: 84790 RVA: 0x002589EF File Offset: 0x00256BEF
			// (set) Token: 0x06014B37 RID: 84791 RVA: 0x002589F7 File Offset: 0x00256BF7
			public bool SavePassword { get; set; }

			// Token: 0x170033EC RID: 13292
			// (get) Token: 0x06014B38 RID: 84792 RVA: 0x00258A00 File Offset: 0x00256C00
			public new QueueScreen QueueScreen
			{
				get
				{
					return this.Gparam_0.QueueScreen;
				}
			}

			// Token: 0x06014B39 RID: 84793 RVA: 0x00258A0D File Offset: 0x00256C0D
			public GClass3868(string login, string password, bool savePassword)
			{
				this.Login = login;
				this.Password = password;
				this.SavePassword = savePassword;
			}

			// Token: 0x06014B3A RID: 84794 RVA: 0x00258A2A File Offset: 0x00256C2A
			public void LogIn(string login, string password, bool savePassword, Action<string, double> onError)
			{
				Action<string, string, bool, Action<string, double>> action = this.action_2;
				if (action == null)
				{
					return;
				}
				action(login, password, savePassword, onError);
			}

			// Token: 0x06014B3B RID: 84795 RVA: 0x00258A41 File Offset: 0x00256C41
			public void method_11()
			{
				Action action = this.action_3;
				if (action == null)
				{
					return;
				}
				action();
			}

			// Token: 0x06014B3C RID: 84796 RVA: 0x00258A53 File Offset: 0x00256C53
			public void SetNextButtonStatus(bool active)
			{
				if (this.Gparam_0 != null)
				{
					this.Gparam_0.SetNextButtonStatus(active);
				}
			}

			// Token: 0x0401162A RID: 71210
			[CompilerGenerated]
			private Action<string, string, bool, Action<string, double>> action_2;

			// Token: 0x0401162B RID: 71211
			[CompilerGenerated]
			private Action action_3;

			// Token: 0x0401162C RID: 71212
			[CompilerGenerated]
			[NonSerialized]
			public string String_0;

			// Token: 0x0401162D RID: 71213
			[CompilerGenerated]
			[NonSerialized]
			public string String_1;

			// Token: 0x0401162E RID: 71214
			[CompilerGenerated]
			[NonSerialized]
			public bool Bool_4;
		}
	}
}
