using System;
using JetBrains.Annotations;
using UnityEngine;

// Token: 0x02000E3A RID: 3642
public interface GInterface145 : IDisposable
{
	// Token: 0x17000FC6 RID: 4038
	// (get) Token: 0x06007133 RID: 28979
	bool Enabled { get; }

	// Token: 0x17000FC7 RID: 4039
	// (get) Token: 0x06007134 RID: 28980
	bool IsPlaying { get; }

	// Token: 0x17000FC8 RID: 4040
	// (get) Token: 0x06007135 RID: 28981
	bool IsLoop { get; }

	// Token: 0x06007136 RID: 28982
	void SetPitch(int seed, float pitch);

	// Token: 0x06007137 RID: 28983
	void Stop();

	// Token: 0x06007138 RID: 28984
	void Play([CanBeNull] AudioClip clip, float volume, bool loop = false);

	// Token: 0x06007139 RID: 28985
	void ContinuePlay();

	// Token: 0x0600713A RID: 28986
	void Release();
}
