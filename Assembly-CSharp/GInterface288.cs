using System;

// Token: 0x02001627 RID: 5671
public interface GInterface288
{
	// Token: 0x140002DA RID: 730
	// (add) Token: 0x0600B3D3 RID: 46035
	// (remove) Token: 0x0600B3D4 RID: 46036
	event Action OnClickBackButton;

	// Token: 0x140002DB RID: 731
	// (add) Token: 0x0600B3D5 RID: 46037
	// (remove) Token: 0x0600B3D6 RID: 46038
	event Action OnParametersChanged;

	// Token: 0x0600B3D7 RID: 46039
	void SetAsCurrent();
}
