using System;
using CommonAssets.Scripts.Audio.RadioSystem;
using UnityEngine;

// Token: 0x02000A66 RID: 2662
public interface GInterface79
{
	// Token: 0x060055B1 RID: 21937
	bool TryGetClipAndBroadcastTime(ERadioStation station, out AudioClip clip, out double broadcastTime);
}
