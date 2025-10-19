using System;
using UnityEngine;

// Token: 0x02000937 RID: 2359
public abstract class GClass988
{
	// Token: 0x06004C6B RID: 19563 RVA: 0x001AAD22 File Offset: 0x001A8F22
	public static void Play(AudioClip clip)
	{
		GClass988.AudioSource_0.PlayOneShot(clip);
	}

	// Token: 0x040043C3 RID: 17347
	[NonSerialized]
	public static AudioSource AudioSource_0 = new GameObject("Audio2DPlayer").AddComponent<AudioSource>();
}
