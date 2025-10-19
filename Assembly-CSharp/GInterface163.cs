using System;

// Token: 0x02000F17 RID: 3863
public interface GInterface163
{
	// Token: 0x1700110B RID: 4363
	// (get) Token: 0x06007831 RID: 30769
	// (set) Token: 0x06007832 RID: 30770
	string Name { get; set; }

	// Token: 0x06007833 RID: 30771
	void CancelNameChange();

	// Token: 0x14000196 RID: 406
	// (add) Token: 0x06007834 RID: 30772
	// (remove) Token: 0x06007835 RID: 30773
	event Action<string, GInterface163> NameChanged;
}
