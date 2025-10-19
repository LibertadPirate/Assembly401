using System;
using System.Threading.Tasks;

// Token: 0x02001FC6 RID: 8134
public interface GInterface496
{
	// Token: 0x170029DD RID: 10717
	// (get) Token: 0x0600FAC9 RID: 64201
	Enum CurrentScreenType { get; }

	// Token: 0x0600FACA RID: 64202
	Task<bool> CloseAllScreens(bool forced);

	// Token: 0x0600FACB RID: 64203
	void CloseAllScreensForced();
}
