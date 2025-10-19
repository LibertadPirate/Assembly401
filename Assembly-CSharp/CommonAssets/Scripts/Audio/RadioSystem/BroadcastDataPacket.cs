using System;

namespace CommonAssets.Scripts.Audio.RadioSystem
{
	// Token: 0x02000E4E RID: 3662
	[Serializable]
	public struct BroadcastDataPacket
	{
		// Token: 0x04006287 RID: 25223
		public byte radioStation;

		// Token: 0x04006288 RID: 25224
		public byte broadcastItemType;

		// Token: 0x04006289 RID: 25225
		public int broadcastItemIndex;

		// Token: 0x0400628A RID: 25226
		public float currentClipTime;
	}
}
