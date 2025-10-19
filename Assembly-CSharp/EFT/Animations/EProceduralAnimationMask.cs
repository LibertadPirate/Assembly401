using System;

namespace EFT.Animations
{
	// Token: 0x020016DA RID: 5850
	[Flags]
	public enum EProceduralAnimationMask
	{
		// Token: 0x04009398 RID: 37784
		Breathing = 1,
		// Token: 0x04009399 RID: 37785
		Walking = 2,
		// Token: 0x0400939A RID: 37786
		MotionReaction = 4,
		// Token: 0x0400939B RID: 37787
		ForceReaction = 8,
		// Token: 0x0400939C RID: 37788
		Shooting = 16,
		// Token: 0x0400939D RID: 37789
		DrawDown = 32,
		// Token: 0x0400939E RID: 37790
		Aiming = 64,
		// Token: 0x0400939F RID: 37791
		HandShake = 128
	}
}
