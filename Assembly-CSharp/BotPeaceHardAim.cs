using System;
using EFT;
using UnityEngine;

// Token: 0x02000437 RID: 1079
public class BotPeaceHardAim : GClass429
{
	// Token: 0x06002312 RID: 8978 RVA: 0x0018E17B File Offset: 0x0018C37B
	public BotPeaceHardAim(BotOwner owner) : base(owner)
	{
	}

	// Token: 0x06002313 RID: 8979 RVA: 0x0018E184 File Offset: 0x0018C384
	public void StartAim(GClass413 closest)
	{
		this.StartAim(closest.GetAnother(this.BotOwner_0));
	}

	// Token: 0x06002314 RID: 8980 RVA: 0x00304FFC File Offset: 0x003031FC
	public void StartAim(IPlayer lookTo)
	{
		if (!this.BotOwner_0.Settings.FileSettings.Patrol.CAN_HARD_AIM)
		{
			return;
		}
		if (!this.BotOwner_0.Memory.IsPeace)
		{
			return;
		}
		if (this.LookTo != null)
		{
			this.LookTo.OnIPlayerDeadOrUnspawn -= this.method_0;
		}
		this.LookTo = lookTo;
		if (this.LookTo != null)
		{
			this.LookTo.OnIPlayerDeadOrUnspawn += this.method_0;
		}
		this.Doing = true;
		this.AimEndTime = Time.time + GClass856.GreateRandom(7f);
	}

	// Token: 0x06002315 RID: 8981 RVA: 0x0018E198 File Offset: 0x0018C398
	public bool HaveActions()
	{
		return this.Doing;
	}

	// Token: 0x06002316 RID: 8982 RVA: 0x0030509C File Offset: 0x0030329C
	public void EndAim()
	{
		if (this.LookTo != null)
		{
			this.LookTo.OnIPlayerDeadOrUnspawn -= this.method_0;
		}
		if (this.BotOwner_0.BotState == EBotState.Active)
		{
			this.BotOwner_0.WeaponManager.ShootController.SetAim(false);
		}
		this.LookTo = null;
		this.Doing = false;
	}

	// Token: 0x06002317 RID: 8983 RVA: 0x0018E1A0 File Offset: 0x0018C3A0
	public void method_0(IPlayer obj)
	{
		this.EndAim();
	}

	// Token: 0x06002318 RID: 8984 RVA: 0x0018E1A8 File Offset: 0x0018C3A8
	public void Activate()
	{
		this.BotOwner_0.Memory.OnPeaceChange += this.method_1;
	}

	// Token: 0x06002319 RID: 8985 RVA: 0x003050FC File Offset: 0x003032FC
	public void ManualUpdate()
	{
		if (!this.Doing)
		{
			return;
		}
		try
		{
			this.BotOwner_0.WeaponManager.ShootController.SetAim(true);
			Vector3 point = this.LookTo.Position + BotOwner.STAY_HEIGHT;
			this.BotOwner_0.Steering.LookToPoint(point);
			this.BotOwner_0.StopMove();
		}
		catch (Exception ex)
		{
			Debug.LogErrorFormat("{0} - cant process {1}, probably _lookTo [{2}] is unspaned :\n{3}", new object[]
			{
				this.BotOwner_0.ProfileId,
				"BotPeaceHardAim",
				this.LookTo.ProfileId,
				ex
			});
			this.Doing = false;
			throw;
		}
		if (this.AimEndTime < Time.time)
		{
			this.EndAim();
		}
	}

	// Token: 0x0600231A RID: 8986 RVA: 0x003051C4 File Offset: 0x003033C4
	public void TryAddRequest(IPlayer player)
	{
		if (GClass856.IsTrue100(50f) && (player.Position - this.BotOwner_0.Position).sqrMagnitude < 400f && BotReceiver.CanReceiveFromPoint(player.Transform.position, this.BotOwner_0.Transform.position, this.BotOwner_0.LookDirection, this.BotOwner_0.LookSensor.VISIBLE_ANGLE))
		{
			this.StartAim(player);
		}
	}

	// Token: 0x0600231B RID: 8987 RVA: 0x0018E1C6 File Offset: 0x0018C3C6
	public void method_1(bool isPeace)
	{
		if (!isPeace)
		{
			this.EndAim();
		}
	}

	// Token: 0x0600231C RID: 8988 RVA: 0x00305248 File Offset: 0x00303448
	public void Dispose()
	{
		if (this.BotOwner_0.Memory != null)
		{
			this.BotOwner_0.Memory.OnPeaceChange -= this.method_1;
		}
		if (this.LookTo != null)
		{
			this.LookTo.OnIPlayerDeadOrUnspawn -= this.method_0;
		}
	}

	// Token: 0x04001903 RID: 6403
	[NonSerialized]
	public const float AIM_SDIST_REPLY = 400f;

	// Token: 0x04001904 RID: 6404
	[NonSerialized]
	public const float STANDARD_AIM_PERIOD = 7f;

	// Token: 0x04001905 RID: 6405
	[NonSerialized]
	public const float STANDARD_AIM_REQUEST_CHANCE_100 = 50f;

	// Token: 0x04001906 RID: 6406
	[NonSerialized]
	public bool Doing;

	// Token: 0x04001907 RID: 6407
	[NonSerialized]
	public IPlayer LookTo;

	// Token: 0x04001908 RID: 6408
	[NonSerialized]
	public float AimEndTime;
}
