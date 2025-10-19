using System;
using EFT;

// Token: 0x020004F1 RID: 1265
public class GEventArgs0 : EventArgs
{
	// Token: 0x0400217F RID: 8575
	public GEventArgs0.ETriggerEventType TriggerEventType;

	// Token: 0x04002180 RID: 8576
	public IPlayer Player;

	// Token: 0x020022F1 RID: 8945
	public enum ETriggerEventType
	{
		// Token: 0x0400D213 RID: 53779
		TriggerEnter,
		// Token: 0x0400D214 RID: 53780
		TriggerExit
	}
}
