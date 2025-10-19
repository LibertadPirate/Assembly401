using System;

// Token: 0x02001613 RID: 5651
public interface GInterface286 : GInterface287
{
	// Token: 0x140002C7 RID: 711
	// (add) Token: 0x0600B2F6 RID: 45814
	// (remove) Token: 0x0600B2F7 RID: 45815
	event Action OnNeedUpdateData;

	// Token: 0x140002C8 RID: 712
	// (add) Token: 0x0600B2F8 RID: 45816
	// (remove) Token: 0x0600B2F9 RID: 45817
	event Action OnClickSubmitButton;

	// Token: 0x140002C9 RID: 713
	// (add) Token: 0x0600B2FA RID: 45818
	// (remove) Token: 0x0600B2FB RID: 45819
	event Action OnClickBackButton;

	// Token: 0x0600B2FC RID: 45820
	void SetParameters(GStruct313 model);

	// Token: 0x0600B2FD RID: 45821
	bool TryUpdateGridOptions(out GStruct313 model);
}
