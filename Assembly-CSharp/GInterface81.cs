using System;
using Audio.Data;

// Token: 0x02000A68 RID: 2664
public interface GInterface81 : IDisposable
{
	// Token: 0x17000C64 RID: 3172
	// (get) Token: 0x060055B8 RID: 21944
	bool IsPlaying { get; }

	// Token: 0x060055B9 RID: 21945
	void Play(SoundBankWithSettings bank, bool stereo = false);

	// Token: 0x060055BA RID: 21946
	void ManualUpdate(float dt = 0f);

	// Token: 0x060055BB RID: 21947
	void Stop();
}
