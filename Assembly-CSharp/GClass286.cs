using System;
using EFT;
using UnityEngine;
using UnityEngine.AI;

// Token: 0x020001A1 RID: 417
public class GClass286 : GClass177<GClass26>
{
	// Token: 0x17000273 RID: 627
	// (get) Token: 0x060009CA RID: 2506 RVA: 0x0017BF90 File Offset: 0x0017A190
	public GClass599 GClass599_0
	{
		get
		{
			return this.BotOwner_0.BotRequestController.CurRequest as GClass599;
		}
	}

	// Token: 0x060009CB RID: 2507 RVA: 0x0017BFA7 File Offset: 0x0017A1A7
	public GClass286(BotOwner bot) : base(bot)
	{
	}

	// Token: 0x060009CC RID: 2508 RVA: 0x0028E970 File Offset: 0x0028CB70
	public override void UpdateNodeByBrain(GClass26 data)
	{
		this.method_1();
		this.BotOwner_0.Mover.Sprint(false, true);
		if (this.Float_0 < Time.time)
		{
			this.method_3();
		}
		this.method_0();
		if (!this.BotOwner_0.Mover.IsComeTo(this.BotOwner_0.Settings.FileSettings.Move.REACH_DIST, false, null))
		{
			return;
		}
		this.method_2();
		this.BotOwner_0.WeaponManager.Grenades.DoThrow();
	}

	// Token: 0x060009CD RID: 2509 RVA: 0x0017BFB0 File Offset: 0x0017A1B0
	public void method_0()
	{
		this.BotOwner_0.Memory.botObserveData.SetVector(false);
		this.BotOwner_0.Memory.botObserveData.Update();
	}

	// Token: 0x060009CE RID: 2510 RVA: 0x0017BFDD File Offset: 0x0017A1DD
	public DoorInteractionStatus method_1()
	{
		return this.BotOwner_0.DoorOpener.UpdateDoorInteractionStatus();
	}

	// Token: 0x060009CF RID: 2511 RVA: 0x0017BFEF File Offset: 0x0017A1EF
	public void method_2()
	{
		this.GClass599_0.Complete();
		this.BotOwner_0.Memory.ComeToPoint();
		this.BotOwner_0.StopMove();
	}

	// Token: 0x060009D0 RID: 2512 RVA: 0x0028E9FC File Offset: 0x0028CBFC
	public void method_3()
	{
		this.Float_0 = Time.time + this.BotOwner_0.Settings.FileSettings.Move.UPDATE_TIME_RECAL_WAY;
		this.BotOwner_0.Mover.SetTargetMoveSpeed(1f);
		this.BotOwner_0.Mover.SetPose(1f);
		if (this.BotOwner_0.GoToPoint(this.GClass599_0.PlaceToThrow, true, -1f, false, true, true, false, false) != NavMeshPathStatus.PathComplete)
		{
			this.GClass599_0.Dispose();
		}
	}

	// Token: 0x0400082F RID: 2095
	[NonSerialized]
	public float Float_0;

	// Token: 0x04000830 RID: 2096
	[NonSerialized]
	public Vector3 Vector3_0;

	// Token: 0x04000831 RID: 2097
	[NonSerialized]
	public bool Bool_0;
}
