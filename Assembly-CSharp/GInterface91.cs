using System;
using CommonAssets.Scripts.Audio;
using UnityEngine;

// Token: 0x02000B10 RID: 2832
public interface GInterface91 : IDisposable
{
	// Token: 0x17000D0D RID: 3341
	// (get) Token: 0x060059FF RID: 23039
	bool IsFading { get; }

	// Token: 0x06005A00 RID: 23040
	void StartFade(string mixerParameter, float targetValue, EAudioFadeType fadeType = EAudioFadeType.Linear, float duration = 0f);

	// Token: 0x06005A01 RID: 23041
	void StartFade(string mixerParameter, float targetValue, AnimationCurve fadeCurve, float duration = 0f);

	// Token: 0x06005A02 RID: 23042
	void StopFade();
}
