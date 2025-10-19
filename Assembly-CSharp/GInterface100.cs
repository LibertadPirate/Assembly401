using System;
using UnityEngine;

// Token: 0x02000B3E RID: 2878
public interface GInterface100
{
	// Token: 0x17000D32 RID: 3378
	// (get) Token: 0x06005B34 RID: 23348
	bool IsCrossfadeStarted { get; }

	// Token: 0x17000D33 RID: 3379
	// (get) Token: 0x06005B35 RID: 23349
	AudioSource CurrentSource { get; }

	// Token: 0x17000D34 RID: 3380
	// (get) Token: 0x06005B36 RID: 23350
	AudioSource MixSource { get; }

	// Token: 0x06005B37 RID: 23351
	void StartCrossfade(float duration = 1f, float speed = 1f, float startVolume = 1f, float endVolume = 0f, bool startFromRndTime = true, Action callback = null);

	// Token: 0x06005B38 RID: 23352
	void Stop();
}
