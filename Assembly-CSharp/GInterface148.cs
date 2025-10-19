using System;
using CommonAssets.Scripts.Audio.RadioSystem;

// Token: 0x02000E58 RID: 3672
public interface GInterface148
{
	// Token: 0x17000FDB RID: 4059
	// (get) Token: 0x060071CF RID: 29135
	ERadioStation Station { get; }

	// Token: 0x17000FDC RID: 4060
	// (get) Token: 0x060071D0 RID: 29136
	BroadcastItemData CurrentBroadcastItem { get; }

	// Token: 0x17000FDD RID: 4061
	// (get) Token: 0x060071D1 RID: 29137
	float CurrentBroadcastTime { get; }

	// Token: 0x060071D2 RID: 29138
	void StartBroadcast();

	// Token: 0x060071D3 RID: 29139
	void Pause();

	// Token: 0x060071D4 RID: 29140
	void StopBroadcast();
}
