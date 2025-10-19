using System;

namespace EFT.Hideout
{
	// Token: 0x02001391 RID: 5009
	public interface IAudioPlaybackSettings
	{
		// Token: 0x0600A018 RID: 40984
		void Play(AudioArray audioArray, ELightStatus status, bool firstStart);

		// Token: 0x0600A019 RID: 40985
		void Pause(AudioArray audioArray);
	}
}
