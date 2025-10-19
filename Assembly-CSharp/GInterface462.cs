using System;
using System.Threading.Tasks;
using EFT;

// Token: 0x02001C32 RID: 7218
public interface GInterface462
{
	// Token: 0x0600DAEF RID: 56047
	Task ExecuteDialogOption(GClass4067 animationData);

	// Token: 0x170025C9 RID: 9673
	// (get) Token: 0x0600DAF0 RID: 56048
	NPCObject Animator { get; }

	// Token: 0x170025CA RID: 9674
	// (get) Token: 0x0600DAF1 RID: 56049
	GClass3617 DialogController { get; }

	// Token: 0x0600DAF2 RID: 56050
	void SkipAnimation();
}
