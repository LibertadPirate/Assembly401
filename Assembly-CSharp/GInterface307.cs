using System;

// Token: 0x02001682 RID: 5762
public interface GInterface307
{
	// Token: 0x140002EF RID: 751
	// (add) Token: 0x0600B6A9 RID: 46761
	// (remove) Token: 0x0600B6AA RID: 46762
	event Action OnInteractionForceResetEvent;

	// Token: 0x140002F0 RID: 752
	// (add) Token: 0x0600B6AB RID: 46763
	// (remove) Token: 0x0600B6AC RID: 46764
	event Action<byte> OnInteractionNeededPlayEvent;

	// Token: 0x140002F1 RID: 753
	// (add) Token: 0x0600B6AD RID: 46765
	// (remove) Token: 0x0600B6AE RID: 46766
	event Action<GStruct326> OnInteractionStatusChangedEvent;

	// Token: 0x17001D05 RID: 7429
	// (get) Token: 0x0600B6AF RID: 46767
	bool IsInteractionPlaying { get; }

	// Token: 0x17001D06 RID: 7430
	// (get) Token: 0x0600B6B0 RID: 46768
	bool CanInteract { get; }

	// Token: 0x17001D07 RID: 7431
	// (get) Token: 0x0600B6B1 RID: 46769
	bool IsScheduleDenied { get; }

	// Token: 0x0600B6B2 RID: 46770
	void ForceReset();

	// Token: 0x0600B6B3 RID: 46771
	void SetInteraction(EInteraction interaction);

	// Token: 0x0600B6B4 RID: 46772
	void Dispose();
}
