using System;

// Token: 0x020016BF RID: 5823
public interface GInterface312
{
	// Token: 0x17001D2E RID: 7470
	// (get) Token: 0x0600B736 RID: 46902
	bool IsInteractionPlaying { get; }

	// Token: 0x17001D2F RID: 7471
	// (get) Token: 0x0600B737 RID: 46903
	bool IsScheduleDenied { get; }

	// Token: 0x17001D30 RID: 7472
	// (get) Token: 0x0600B738 RID: 46904
	bool CanInteract { get; }

	// Token: 0x0600B739 RID: 46905
	void SetInteraction(EInteraction interaction);

	// Token: 0x0600B73A RID: 46906
	void ForceStopInteractions();

	// Token: 0x0600B73B RID: 46907
	void Dispose();
}
