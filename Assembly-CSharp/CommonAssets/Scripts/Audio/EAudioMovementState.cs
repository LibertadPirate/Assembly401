using System;

namespace CommonAssets.Scripts.Audio
{
	// Token: 0x02000E4A RID: 3658
	[Serializable]
	public enum EAudioMovementState : byte
	{
		// Token: 0x04006270 RID: 25200
		None,
		// Token: 0x04006271 RID: 25201
		Run,
		// Token: 0x04006272 RID: 25202
		Sprint,
		// Token: 0x04006273 RID: 25203
		Stop,
		// Token: 0x04006274 RID: 25204
		Land,
		// Token: 0x04006275 RID: 25205
		Turn,
		// Token: 0x04006276 RID: 25206
		Duck,
		// Token: 0x04006277 RID: 25207
		Prone,
		// Token: 0x04006278 RID: 25208
		Drop,
		// Token: 0x04006279 RID: 25209
		Jump,
		// Token: 0x0400627A RID: 25210
		Gear,
		// Token: 0x0400627B RID: 25211
		VaultLand,
		// Token: 0x0400627C RID: 25212
		VaultGeneric,
		// Token: 0x0400627D RID: 25213
		Search
	}
}
