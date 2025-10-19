using System;

namespace Audio.ConfiguredAudioPlayer
{
	// Token: 0x02000B08 RID: 2824
	public enum EPlayerState : byte
	{
		// Token: 0x04004FB1 RID: 20401
		Uninitialized,
		// Token: 0x04004FB2 RID: 20402
		Idle,
		// Token: 0x04004FB3 RID: 20403
		Playing,
		// Token: 0x04004FB4 RID: 20404
		Fading,
		// Token: 0x04004FB5 RID: 20405
		Transitioning
	}
}
