using System;

// Token: 0x0200160F RID: 5647
public interface GInterface284 : GInterface287
{
	// Token: 0x140002BA RID: 698
	// (add) Token: 0x0600B2BB RID: 45755
	// (remove) Token: 0x0600B2BC RID: 45756
	event Action OnClickSubmitButtonEvent;

	// Token: 0x140002BB RID: 699
	// (add) Token: 0x0600B2BD RID: 45757
	// (remove) Token: 0x0600B2BE RID: 45758
	event Action OnClickBackButtonEvent;

	// Token: 0x0600B2BF RID: 45759
	void SetParameters(GStruct311 model);

	// Token: 0x0600B2C0 RID: 45760
	bool TryToApplyParameters(out GStruct311 newModel);
}
