using System;
using CommonAssets.Scripts.Audio.RadioSystem;
using UnityEngine;

// Token: 0x02000A67 RID: 2663
public interface GInterface80
{
	// Token: 0x17000C63 RID: 3171
	// (get) Token: 0x060055B2 RID: 21938
	ERadioStation RadioStation { get; }

	// Token: 0x060055B3 RID: 21939
	void Initialize();

	// Token: 0x060055B4 RID: 21940
	void ChangeStation(ERadioStation station);

	// Token: 0x060055B5 RID: 21941
	void SyncBroadcast(AudioClip clip, double time = 0.0, float crossfadeDuration = 1f);

	// Token: 0x060055B6 RID: 21942
	void Stop();

	// Token: 0x060055B7 RID: 21943
	void Mute(bool value);
}
