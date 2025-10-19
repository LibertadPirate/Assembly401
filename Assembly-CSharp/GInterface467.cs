using System;
using EFT.Interactive;

// Token: 0x02001CD1 RID: 7377
public interface GInterface467
{
	// Token: 0x170026E1 RID: 9953
	// (get) Token: 0x0600E1A9 RID: 57769
	// (set) Token: 0x0600E1AA RID: 57770
	bool Enabled { get; set; }

	// Token: 0x0600E1AB RID: 57771
	void TurnOn();

	// Token: 0x0600E1AC RID: 57772
	void TurnOff();

	// Token: 0x0600E1AD RID: 57773
	void Switch(Turnable.EState switchTo);
}
