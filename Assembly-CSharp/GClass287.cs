using System;
using System.Runtime.CompilerServices;
using EFT;
using UnityEngine;
using UnityEngine.AI;

// Token: 0x020001A2 RID: 418
public class GClass287 : GClass177<GClass26>
{
	// Token: 0x17000274 RID: 628
	// (get) Token: 0x060009D1 RID: 2513 RVA: 0x0017C018 File Offset: 0x0017A218
	public GClass601 GClass601_0
	{
		get
		{
			return this.BotOwner_0.BotRequestController.CurRequest as GClass601;
		}
	}

	// Token: 0x060009D2 RID: 2514 RVA: 0x0017C02F File Offset: 0x0017A22F
	public GClass287(BotOwner bot) : base(bot)
	{
	}

	// Token: 0x060009D3 RID: 2515 RVA: 0x0028EA88 File Offset: 0x0028CC88
	public override void UpdateNodeByBrain(GClass26 data)
	{
		this.method_1();
		this.BotOwner_0.Mover.Sprint(false, true);
		if (this.Float_0 < Time.time)
		{
			this.method_2();
		}
		if (this.GClass601_0 == null)
		{
			return;
		}
		this.method_0();
		Vector3 vector = this.GClass601_0.PlaceToThrow - this.BotOwner_0.Position;
		vector.y = 0f;
		if (vector.sqrMagnitude >= 0.25f)
		{
			return;
		}
		this.BotOwner_0.Memory.ComeToPoint();
		this.BotOwner_0.StopMove();
		if (!this.Bool_1)
		{
			this.BotOwner_0.WeaponManager.Grenades.SetThrowData(this.GClass601_0.ThrowData);
			this.BotOwner_0.WeaponManager.Grenades.DoThrow();
			this.Bool_1 = true;
			this.BotOwner_0.WeaponManager.Grenades.OnGrenadeThrowComplete += this.method_3;
			this.BotOwner_0.AITaskManager.RegisterDelayedTask(this.BotOwner_0, 10f, new Action(this.method_4));
			return;
		}
		this.BotOwner_0.WeaponManager.Grenades.DoThrow();
	}

	// Token: 0x060009D4 RID: 2516 RVA: 0x0017C038 File Offset: 0x0017A238
	public void method_0()
	{
		this.BotOwner_0.Memory.botObserveData.SetVector(false);
		this.BotOwner_0.Memory.botObserveData.Update();
	}

	// Token: 0x060009D5 RID: 2517 RVA: 0x0017C065 File Offset: 0x0017A265
	public DoorInteractionStatus method_1()
	{
		return this.BotOwner_0.DoorOpener.UpdateDoorInteractionStatus();
	}

	// Token: 0x060009D6 RID: 2518 RVA: 0x0028EBD0 File Offset: 0x0028CDD0
	public void method_2()
	{
		this.Float_0 = Time.time + this.BotOwner_0.Settings.FileSettings.Move.UPDATE_TIME_RECAL_WAY;
		this.BotOwner_0.Mover.SetTargetMoveSpeed(1f);
		this.BotOwner_0.Mover.SetPose(1f);
		Vector3 position = this.BotOwner_0.Position;
		GClass601 gclass601_ = this.GClass601_0;
		if (gclass601_ == null)
		{
			return;
		}
		if (this.BotOwner_0.GoToPoint(gclass601_.PlaceToThrow, true, -1f, false, true, true, false, false) != NavMeshPathStatus.PathComplete)
		{
			gclass601_.Dispose();
		}
	}

	// Token: 0x060009D7 RID: 2519 RVA: 0x0017C077 File Offset: 0x0017A277
	[CompilerGenerated]
	public void method_3(ThrowWeapItemClass weap)
	{
		GClass601 gclass601_ = this.GClass601_0;
		if (gclass601_ == null)
		{
			return;
		}
		gclass601_.Complete();
	}

	// Token: 0x060009D8 RID: 2520 RVA: 0x0017C089 File Offset: 0x0017A289
	[CompilerGenerated]
	public void method_4()
	{
		GClass601 gclass601_ = this.GClass601_0;
		if (gclass601_ == null)
		{
			return;
		}
		gclass601_.Complete();
	}

	// Token: 0x04000832 RID: 2098
	[NonSerialized]
	public float Float_0;

	// Token: 0x04000833 RID: 2099
	[NonSerialized]
	public Vector3 Vector3_0;

	// Token: 0x04000834 RID: 2100
	[NonSerialized]
	public bool Bool_0;

	// Token: 0x04000835 RID: 2101
	[NonSerialized]
	public bool Bool_1;
}
