using System;
using EFT;
using UnityEngine;

// Token: 0x02000438 RID: 1080
public class BotPeaceLook : GClass429
{
	// Token: 0x0600231D RID: 8989 RVA: 0x0018E1D1 File Offset: 0x0018C3D1
	public BotPeaceLook(BotOwner owner) : base(owner)
	{
	}

	// Token: 0x0600231E RID: 8990 RVA: 0x0018E1DA File Offset: 0x0018C3DA
	public void StartLook(GClass413 closest)
	{
		this.StartLook(closest.GetAnother(this.BotOwner_0));
	}

	// Token: 0x0600231F RID: 8991 RVA: 0x003052A0 File Offset: 0x003034A0
	public void StartLook(IPlayer lookTo)
	{
		if (!this.BotOwner_0.Settings.FileSettings.Patrol.CAN_PEACEFUL_LOOK)
		{
			return;
		}
		if (!this.BotOwner_0.Memory.IsPeace)
		{
			return;
		}
		this.LookTo = lookTo;
		this.Doing = true;
		this.AimEndTime = Time.time + GClass856.GreateRandom(3f);
	}

	// Token: 0x06002320 RID: 8992 RVA: 0x0018E1EE File Offset: 0x0018C3EE
	public bool HaveActions()
	{
		return this.Doing;
	}

	// Token: 0x06002321 RID: 8993 RVA: 0x0018E1F6 File Offset: 0x0018C3F6
	public void EndAim()
	{
		this.LookTo = null;
		this.Doing = false;
	}

	// Token: 0x06002322 RID: 8994 RVA: 0x0018E206 File Offset: 0x0018C406
	public void Activate()
	{
		this.BotOwner_0.Memory.OnPeaceChange += this.method_0;
	}

	// Token: 0x06002323 RID: 8995 RVA: 0x00305304 File Offset: 0x00303504
	public void ManualUpdate()
	{
		if (!this.Doing)
		{
			return;
		}
		try
		{
			this.BotOwner_0.WeaponManager.ShootController.SetAim(false);
			Vector3 point = this.LookTo.Position + BotOwner.STAY_HEIGHT;
			this.BotOwner_0.Steering.LookToPoint(point);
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

	// Token: 0x06002324 RID: 8996 RVA: 0x003053C0 File Offset: 0x003035C0
	public void TryAddRequest(IPlayer player)
	{
		if (GClass856.IsTrue100(50f) && (player.Position - this.BotOwner_0.Position).sqrMagnitude < 400f && BotReceiver.CanReceiveFromPoint(player.Transform.position, this.BotOwner_0.Transform.position, this.BotOwner_0.LookDirection, this.BotOwner_0.LookSensor.VISIBLE_ANGLE))
		{
			this.StartLook(player);
		}
	}

	// Token: 0x06002325 RID: 8997 RVA: 0x0018E224 File Offset: 0x0018C424
	public void method_0(bool isPeace)
	{
		if (!isPeace)
		{
			this.EndAim();
		}
	}

	// Token: 0x06002326 RID: 8998 RVA: 0x0018E22F File Offset: 0x0018C42F
	public void Dispose()
	{
		this.BotOwner_0.Memory.OnPeaceChange -= this.method_0;
	}

	// Token: 0x04001909 RID: 6409
	[NonSerialized]
	public const float AIM_SDIST_REPLY = 400f;

	// Token: 0x0400190A RID: 6410
	[NonSerialized]
	public const float STANDARD_LOOK_PERIOD = 3f;

	// Token: 0x0400190B RID: 6411
	[NonSerialized]
	public const float STANDARD_AIM_REQUEST_CHANCE_100 = 50f;

	// Token: 0x0400190C RID: 6412
	[NonSerialized]
	public bool Doing;

	// Token: 0x0400190D RID: 6413
	[NonSerialized]
	public IPlayer LookTo;

	// Token: 0x0400190E RID: 6414
	[NonSerialized]
	public float AimEndTime;
}
