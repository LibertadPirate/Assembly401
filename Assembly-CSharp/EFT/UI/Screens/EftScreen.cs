using System;

namespace EFT.UI.Screens
{
	// Token: 0x02001FBB RID: 8123
	public abstract class EftScreen<TController, TScreen> : BaseScreen<TController, TScreen, EEftScreenType> where TController : CurrentScreenSingletonClass.GClass3861<TController, TScreen> where TScreen : EftScreen<TController, TScreen>
	{
		// Token: 0x0600FA85 RID: 64133 RVA: 0x0022132C File Offset: 0x0021F52C
		public EftScreen()
		{
		}
	}
}
