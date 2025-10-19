using System;

// Token: 0x020013A3 RID: 5027
public interface GInterface244 : GInterface252
{
	// Token: 0x14000259 RID: 601
	// (add) Token: 0x0600A0A1 RID: 41121
	// (remove) Token: 0x0600A0A2 RID: 41122
	event Action<GInterface244, bool> OnWorkingStateChanged;

	// Token: 0x170017AB RID: 6059
	// (get) Token: 0x0600A0A3 RID: 41123
	bool IsWorking { get; }

	// Token: 0x0600A0A4 RID: 41124
	bool Work(float deltaTime);

	// Token: 0x0600A0A5 RID: 41125
	void SetSwitchedStatus(bool isOn);
}
