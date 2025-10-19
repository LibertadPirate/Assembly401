using System;
using System.Runtime.CompilerServices;
using EFT.UI.Screens;

namespace EFT.UI
{
	// Token: 0x02001DCA RID: 7626
	public class EftWelcomeScreen : WelcomeScreen<EftWelcomeScreen.GClass3907, EEftScreenType>
	{
		// Token: 0x02003422 RID: 13346
		public class GClass3907 : GClass3900<EftWelcomeScreen.GClass3907, WelcomeScreen<EftWelcomeScreen.GClass3907, EEftScreenType>>, GInterface477
		{
			// Token: 0x170033DE RID: 13278
			// (get) Token: 0x06014AD1 RID: 84689 RVA: 0x0025869E File Offset: 0x0025689E
			public override EEftScreenType ScreenType
			{
				get
				{
					return EEftScreenType.Welcome;
				}
			}

			// Token: 0x170033DF RID: 13279
			// (get) Token: 0x06014AD2 RID: 84690 RVA: 0x002586A1 File Offset: 0x002568A1
			public override EStateSwitcher MenuChatBarVisibility
			{
				get
				{
					return EStateSwitcher.Disabled;
				}
			}

			// Token: 0x170033E0 RID: 13280
			// (get) Token: 0x06014AD3 RID: 84691 RVA: 0x002586A4 File Offset: 0x002568A4
			public IBackEndSession Session { get; }

			// Token: 0x06014AD4 RID: 84692 RVA: 0x002586AC File Offset: 0x002568AC
			public GClass3907(IBackEndSession session)
			{
				this.Session = session;
			}

			// Token: 0x06014AD5 RID: 84693 RVA: 0x002586BB File Offset: 0x002568BB
			public void SetButtonAvailability(bool value)
			{
				if (this.Gparam_0 != null)
				{
					this.Gparam_0.SetButtonAvailability(value);
				}
			}

			// Token: 0x040115B0 RID: 71088
			[CompilerGenerated]
			[NonSerialized]
			public IBackEndSession IBackEndSession;
		}
	}
}
