using System;
using EFT.InputSystem;

// Token: 0x0200137C RID: 4988
public interface GInterface240
{
	// Token: 0x1700177F RID: 6015
	// (get) Token: 0x06009F8C RID: 40844
	// (set) Token: 0x06009F8D RID: 40845
	bool ReleaseNextFrame { get; set; }

	// Token: 0x17001780 RID: 6016
	// (get) Token: 0x06009F8E RID: 40846
	bool IsAxis { get; }

	// Token: 0x06009F8F RID: 40847
	float GetValue();

	// Token: 0x17001781 RID: 6017
	// (get) Token: 0x06009F90 RID: 40848
	// (set) Token: 0x06009F91 RID: 40849
	GClass2408 InUseBy { get; set; }

	// Token: 0x17001782 RID: 6018
	// (get) Token: 0x06009F92 RID: 40850
	// (set) Token: 0x06009F93 RID: 40851
	EKeyPress Press { get; set; }
}
