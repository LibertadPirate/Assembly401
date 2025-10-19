using System;
using EFT;
using UnityEngine;

// Token: 0x020004A6 RID: 1190
public class GClass609
{
	// Token: 0x170006E0 RID: 1760
	// (get) Token: 0x06002858 RID: 10328 RVA: 0x0019187D File Offset: 0x0018FA7D
	public virtual Vector3 ShootStartPos
	{
		get
		{
			return this.Vector3_0;
		}
	}

	// Token: 0x06002859 RID: 10329 RVA: 0x00191885 File Offset: 0x0018FA85
	public GClass609(BotOwner owner)
	{
		this.BotOwner_0 = owner;
	}

	// Token: 0x0600285A RID: 10330 RVA: 0x0031431C File Offset: 0x0031251C
	public virtual void UpdateShootPosition(Vector3 weaponRootPoint)
	{
		Vector3 a = GClass855.NormalizeFast(this.BotOwner_0.LookDirection);
		this.Vector3_0 = weaponRootPoint - a * this.BotOwner_0.Settings.FileSettings.Aiming.WEAPON_ROOT_OFFSET;
	}

	// Token: 0x04001BFF RID: 7167
	[NonSerialized]
	public BotOwner BotOwner_0;

	// Token: 0x04001C00 RID: 7168
	[NonSerialized]
	public Vector3 Vector3_0;
}
