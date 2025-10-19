using System;

namespace EFT.UI
{
	// Token: 0x02001F6A RID: 8042
	public class MessageWindow : BaseMessageWindow
	{
		// Token: 0x0600F802 RID: 63490 RVA: 0x0021F51D File Offset: 0x0021D71D
		public new GClass3834 Show(string title, string message, bool canShowCloseButton, float time = 0f)
		{
			return base.Show(title, message, canShowCloseButton, time);
		}
	}
}
