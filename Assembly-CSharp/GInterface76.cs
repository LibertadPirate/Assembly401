using System;
using UnityEngine;

// Token: 0x02000A4E RID: 2638
public interface GInterface76
{
	// Token: 0x17000C4D RID: 3149
	// (get) Token: 0x06005501 RID: 21761
	float PlayingTimeThresholdSeconds { get; }

	// Token: 0x06005502 RID: 21762
	void SetEnvironment(EnvironmentType environment);

	// Token: 0x06005503 RID: 21763
	AudioClip GetImpactClip();

	// Token: 0x06005504 RID: 21764
	float CalculateVolume(float forceMagnitude);

	// Token: 0x06005505 RID: 21765
	float GetRandomPitch();

	// Token: 0x06005506 RID: 21766
	bool IsOutOfRange(Vector3 position, int sqrRolloff);
}
