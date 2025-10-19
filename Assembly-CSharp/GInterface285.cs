using System;

// Token: 0x02001611 RID: 5649
public interface GInterface285 : GInterface287
{
	// Token: 0x140002C0 RID: 704
	// (add) Token: 0x0600B2D9 RID: 45785
	// (remove) Token: 0x0600B2DA RID: 45786
	event Action<bool> OnClickAutomaticVaultToggle;

	// Token: 0x140002C1 RID: 705
	// (add) Token: 0x0600B2DB RID: 45787
	// (remove) Token: 0x0600B2DC RID: 45788
	event Action<bool> OnClickAutomaticClimbToggle;

	// Token: 0x140002C2 RID: 706
	// (add) Token: 0x0600B2DD RID: 45789
	// (remove) Token: 0x0600B2DE RID: 45790
	event Action OnClickBackButton;

	// Token: 0x140002C3 RID: 707
	// (add) Token: 0x0600B2DF RID: 45791
	// (remove) Token: 0x0600B2E0 RID: 45792
	event Action OnClickSublitButton;

	// Token: 0x0600B2E1 RID: 45793
	void SetParameters(GStruct312 model);

	// Token: 0x0600B2E2 RID: 45794
	bool TryUpdateGridOptions(out GStruct312 model);
}
