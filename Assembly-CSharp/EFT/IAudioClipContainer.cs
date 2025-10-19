using System;
using UnityEngine;

namespace EFT
{
	// Token: 0x02001240 RID: 4672
	public interface IAudioClipContainer
	{
		// Token: 0x06009355 RID: 37717
		AudioClip GetClip();

		// Token: 0x06009356 RID: 37718
		float GetVolume();

		// Token: 0x06009357 RID: 37719
		int GetMaxDistance();
	}
}
