using System;
using EFT.UI;

// Token: 0x02001F14 RID: 7956
public class GClass3817
{
	// Token: 0x0600F4E6 RID: 62694 RVA: 0x0021CD7E File Offset: 0x0021AF7E
	public GClass3817(GInterface488 screen, AnimatedToggle toggle, Action onShow)
	{
		this.Ginterface488_0 = screen;
		this.AnimatedToggle_0 = toggle;
		this.Action_0 = onShow;
	}

	// Token: 0x0600F4E7 RID: 62695 RVA: 0x0021CD9B File Offset: 0x0021AF9B
	public void Show()
	{
		this.AnimatedToggle_0.TriggerAnimation(true);
		this.Action_0();
	}

	// Token: 0x0600F4E8 RID: 62696 RVA: 0x0021CDB4 File Offset: 0x0021AFB4
	public void Close()
	{
		this.AnimatedToggle_0.TriggerAnimation(false);
		this.Ginterface488_0.Close();
	}

	// Token: 0x0400BBBA RID: 48058
	[NonSerialized]
	public GInterface488 Ginterface488_0;

	// Token: 0x0400BBBB RID: 48059
	[NonSerialized]
	public AnimatedToggle AnimatedToggle_0;

	// Token: 0x0400BBBC RID: 48060
	[NonSerialized]
	public Action Action_0;
}
