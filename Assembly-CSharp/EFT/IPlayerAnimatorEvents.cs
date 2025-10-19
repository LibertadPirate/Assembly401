using System;
using EFT.ZombieEventsConsumers;

namespace EFT
{
	// Token: 0x0200112E RID: 4398
	public interface IPlayerAnimatorEvents
	{
		// Token: 0x170014C8 RID: 5320
		// (get) Token: 0x06008956 RID: 35158
		IVaultingSoundsEvents VaultingSoundsEvents { get; }

		// Token: 0x170014C9 RID: 5321
		// (get) Token: 0x06008957 RID: 35159
		IVaultingSoundsEvents SprintVaultSoundsEvents { get; }

		// Token: 0x170014CA RID: 5322
		// (get) Token: 0x06008958 RID: 35160
		IVaultingSoundsEvents ClimbSoundsEvents { get; }

		// Token: 0x170014CB RID: 5323
		// (get) Token: 0x06008959 RID: 35161
		IDropBackPackEvents DropBackpackEvents { get; }

		// Token: 0x170014CC RID: 5324
		// (get) Token: 0x0600895A RID: 35162
		IBipodToggleEvents BipodToggleEvents { get; }

		// Token: 0x170014CD RID: 5325
		// (get) Token: 0x0600895B RID: 35163
		IZombieFireBulletEvents ZombieFireBulletEvents { get; }

		// Token: 0x170014CE RID: 5326
		// (get) Token: 0x0600895C RID: 35164
		IZombieFireEndEvents ZombieFireEndEvents { get; }

		// Token: 0x170014CF RID: 5327
		// (get) Token: 0x0600895D RID: 35165
		ILeftHandInteractionEvents LeftHandInteractionEvents { get; }
	}
}
