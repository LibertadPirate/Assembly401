using System;

namespace EFT.Vaulting.Models
{
	// Token: 0x02001636 RID: 5686
	public interface IAutomaticVaultingModelDebug
	{
		// Token: 0x17001C05 RID: 7173
		// (get) Token: 0x0600B44A RID: 46154
		// (set) Token: 0x0600B44B RID: 46155
		float MinVaultHeight { get; set; }

		// Token: 0x17001C06 RID: 7174
		// (get) Token: 0x0600B44C RID: 46156
		// (set) Token: 0x0600B44D RID: 46157
		float MaxVaultHeight { get; set; }

		// Token: 0x17001C07 RID: 7175
		// (get) Token: 0x0600B44E RID: 46158
		// (set) Token: 0x0600B44F RID: 46159
		float MinVaultLength { get; set; }

		// Token: 0x17001C08 RID: 7176
		// (get) Token: 0x0600B450 RID: 46160
		// (set) Token: 0x0600B451 RID: 46161
		float MaxVaultLength { get; set; }

		// Token: 0x17001C09 RID: 7177
		// (get) Token: 0x0600B452 RID: 46162
		// (set) Token: 0x0600B453 RID: 46163
		float MinClimbHeight { get; set; }

		// Token: 0x17001C0A RID: 7178
		// (get) Token: 0x0600B454 RID: 46164
		// (set) Token: 0x0600B455 RID: 46165
		float MaxClimbHeight { get; set; }

		// Token: 0x17001C0B RID: 7179
		// (get) Token: 0x0600B456 RID: 46166
		// (set) Token: 0x0600B457 RID: 46167
		float MinClimbLength { get; set; }

		// Token: 0x17001C0C RID: 7180
		// (get) Token: 0x0600B458 RID: 46168
		// (set) Token: 0x0600B459 RID: 46169
		float MaxClimbLength { get; set; }

		// Token: 0x17001C0D RID: 7181
		// (get) Token: 0x0600B45A RID: 46170
		// (set) Token: 0x0600B45B RID: 46171
		bool IsEnableAutoVault { get; set; }

		// Token: 0x17001C0E RID: 7182
		// (get) Token: 0x0600B45C RID: 46172
		// (set) Token: 0x0600B45D RID: 46173
		bool IsEnableAutoClimb { get; set; }
	}
}
