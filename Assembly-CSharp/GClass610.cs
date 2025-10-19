using System;
using EFT;
using UnityEngine;

// Token: 0x020004A7 RID: 1191
public class GClass610 : GClass609
{
	// Token: 0x170006E1 RID: 1761
	// (get) Token: 0x0600285B RID: 10331 RVA: 0x00191894 File Offset: 0x0018FA94
	public override Vector3 ShootStartPos
	{
		get
		{
			return this.BotOwner_0.BotBtrData.TurretMachineGunShootPoint;
		}
	}

	// Token: 0x0600285C RID: 10332 RVA: 0x001918A6 File Offset: 0x0018FAA6
	public override void UpdateShootPosition(Vector3 weaponRootPoint)
	{
	}

	// Token: 0x0600285D RID: 10333 RVA: 0x001918A8 File Offset: 0x0018FAA8
	public GClass610(BotOwner owner) : base(owner)
	{
	}
}
