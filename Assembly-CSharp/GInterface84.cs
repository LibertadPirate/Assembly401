using System;

// Token: 0x02000A75 RID: 2677
public interface GInterface84 : GInterface69
{
	// Token: 0x06005605 RID: 22021
	void Init();

	// Token: 0x06005606 RID: 22022
	void SetTargetLowPassSettings(float targetFrequency, float targetQ, bool applyImmediately = false);

	// Token: 0x06005607 RID: 22023
	void SetTargetHighPassSettings(float targetFrequency, float targetQ, bool applyImmediately = false);

	// Token: 0x06005608 RID: 22024
	void ResetValues();

	// Token: 0x06005609 RID: 22025
	void SetActiveHighPass(bool active);

	// Token: 0x0600560A RID: 22026
	void SetActiveLowPass(bool active);
}
