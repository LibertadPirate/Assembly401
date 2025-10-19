using System;
using UnityEngine;

namespace Audio.AmbientSubsystem
{
	// Token: 0x02000B2D RID: 2861
	public interface ISoundPlayer
	{
		// Token: 0x17000D25 RID: 3365
		// (get) Token: 0x06005AC6 RID: 23238
		// (set) Token: 0x06005AC7 RID: 23239
		Vector3 Position { get; set; }

		// Token: 0x17000D26 RID: 3366
		// (get) Token: 0x06005AC8 RID: 23240
		bool IsPlaying { get; }

		// Token: 0x06005AC9 RID: 23241
		void Play();

		// Token: 0x06005ACA RID: 23242
		void Stop(bool force = false);

		// Token: 0x06005ACB RID: 23243
		void FadeIn(float fadeInSec);

		// Token: 0x06005ACC RID: 23244
		void FadeOut(float fadeOutSec);

		// Token: 0x14000110 RID: 272
		// (add) Token: 0x06005ACD RID: 23245
		// (remove) Token: 0x06005ACE RID: 23246
		event Action Stopped;

		// Token: 0x14000111 RID: 273
		// (add) Token: 0x06005ACF RID: 23247
		// (remove) Token: 0x06005AD0 RID: 23248
		event Action Played;

		// Token: 0x14000112 RID: 274
		// (add) Token: 0x06005AD1 RID: 23249
		// (remove) Token: 0x06005AD2 RID: 23250
		event Action StartPlay;
	}
}
