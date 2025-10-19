using System;
using EFT;
using UnityEngine;

// Token: 0x02000175 RID: 373
public class GClass234 : GClass200<GClass26>
{
	// Token: 0x06000933 RID: 2355 RVA: 0x0017B997 File Offset: 0x00179B97
	public GClass234(BotOwner bot) : base(bot)
	{
	}

	// Token: 0x06000934 RID: 2356 RVA: 0x0028B578 File Offset: 0x00289778
	public override void UpdateNodeByBrain(GClass26 data)
	{
		bool flag = base.method_0(true) == DoorInteractionStatus.CanRun;
		this.BotOwner_0.BotLight.TurnOff(true, false);
		flag = (flag && this.BotOwner_0.WeaponManager.Stationary.LastDistToWeapon > 3f);
		this.BotOwner_0.SetPose(1f);
		this.BotOwner_0.Sprint(flag, true);
		this.BotOwner_0.Steering.LookToMovingDirection();
		this.method_5(this.BotOwner_0.WeaponManager.Stationary.CurLink.Weapon.OperatorPosition);
	}

	// Token: 0x06000935 RID: 2357 RVA: 0x0028B618 File Offset: 0x00289818
	public void method_5(Vector3 weaponOperatorPosition)
	{
		if (this.Float_0 < Time.time)
		{
			this.Float_0 = Time.time + 5f;
			this.BotOwner_0.GoToPoint(weaponOperatorPosition, true, -1f, false, true, true, false, false);
		}
	}

	// Token: 0x040007DD RID: 2013
	[NonSerialized]
	public float Float_0;
}
