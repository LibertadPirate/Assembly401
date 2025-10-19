using System;
using System.Runtime.CompilerServices;
using System.Threading;
using EFT;
using UnityEngine;

// Token: 0x02000196 RID: 406
public class GClass275 : GClass177<GClass26>
{
	// Token: 0x1400000C RID: 12
	// (add) Token: 0x0600099F RID: 2463 RVA: 0x0028D0E4 File Offset: 0x0028B2E4
	// (remove) Token: 0x060009A0 RID: 2464 RVA: 0x0028D11C File Offset: 0x0028B31C
	public event Action OnShootDone
	{
		[CompilerGenerated]
		add
		{
			Action action = this.action_0;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange<Action>(ref this.action_0, value2, action2);
			}
			while (action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action action = this.action_0;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange<Action>(ref this.action_0, value2, action2);
			}
			while (action != action2);
		}
	}

	// Token: 0x060009A1 RID: 2465 RVA: 0x0017BE0F File Offset: 0x0017A00F
	public GClass275(BotOwner bot) : base(bot)
	{
	}

	// Token: 0x060009A2 RID: 2466 RVA: 0x0028D154 File Offset: 0x0028B354
	public override void UpdateNodeByBrain(GClass26 data)
	{
		if (this.BotOwner_0.WeaponManager.UnderbarrelLauncherController.IsActive)
		{
			if (this.BotOwner_0.WeaponManager.UnderbarrelLauncherController.NeedToReload() && !this.BotOwner_0.WeaponManager.UnderbarrelLauncherController.TryReload(null))
			{
				this.BotOwner_0.WeaponManager.UnderbarrelLauncherController.TryDisable(null);
				return;
			}
		}
		else if (!this.BotOwner_0.WeaponManager.HaveBullets)
		{
			this.BotOwner_0.WeaponManager.Reload.TryReload();
		}
		Vector3 position = this.BotOwner_0.GetPlayer.PlayerBones.WeaponRoot.position;
		Vector3 realTargetPoint = this.BotOwner_0.AimingManager.CurrentAiming.RealTargetPoint;
		if (this.BotOwner_0.ShootData.CheckFriendlyFire(position, realTargetPoint))
		{
			this.BotOwner_0.ShootData.EndShoot();
			return;
		}
		if (this.WithTalk)
		{
			this.method_0();
		}
		if (this.BotOwner_0.ShootData.Shoot())
		{
			if (this.Int_0 > this.BotOwner_0.WeaponManager.Reload.BulletCount)
			{
				this.Int_0 = this.BotOwner_0.WeaponManager.Reload.BulletCount;
			}
			Action action = this.action_0;
			if (action == null)
			{
				return;
			}
			action();
		}
	}

	// Token: 0x060009A3 RID: 2467 RVA: 0x0017BE1F File Offset: 0x0017A01F
	public void method_0()
	{
		if (this.SilentUntil > Time.time)
		{
			return;
		}
		if (GClass856.IsTrue100(50f))
		{
			this.BotOwner_0.BotTalk.TrySay(EPhraseTrigger.OnFight, true);
		}
		this.SilentUntil = Time.time + 15f;
	}

	// Token: 0x04000808 RID: 2056
	public float SilentUntil;

	// Token: 0x04000809 RID: 2057
	public bool WithTalk = true;

	// Token: 0x0400080A RID: 2058
	[NonSerialized]
	public int Int_0;

	// Token: 0x0400080B RID: 2059
	[CompilerGenerated]
	private Action action_0;
}
