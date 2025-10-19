using System;
using Audio.ConfiguredAudioPlayer;

// Token: 0x02000B09 RID: 2825
public interface GInterface90
{
	// Token: 0x060059D7 RID: 22999
	void Play(AudioClipConfig config);

	// Token: 0x060059D8 RID: 23000
	void Stop(bool allowFadeout = false, Action onStopped = null);

	// Token: 0x060059D9 RID: 23001
	void Release(bool allowFadeout = false, Action onReleased = null);
}
