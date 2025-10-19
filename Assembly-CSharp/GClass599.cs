using System;
using EFT;
using UnityEngine;

// Token: 0x0200048C RID: 1164
public class GClass599 : GClass598
{
	// Token: 0x1700069B RID: 1691
	// (get) Token: 0x060026D3 RID: 9939 RVA: 0x001908B6 File Offset: 0x0018EAB6
	public override Vector3 PlaceToThrow
	{
		get
		{
			return this.ThrowGrenadePlace_0.From.transform.position;
		}
	}

	// Token: 0x060026D4 RID: 9940 RVA: 0x0030E664 File Offset: 0x0030C864
	public GClass599(Player requester, ThrowGrenadePlace pos, GClass596 doorOpenRequest, Action callbackFinish) : base(requester)
	{
		this.Gclass596_0 = doorOpenRequest;
		if (this.Gclass596_0 != null)
		{
			this.Bool_0 = false;
			this.Gclass596_0.OnComplete += this.method_1;
		}
		this.Action_0 = callbackFinish;
		base.CanExecuteByMyself = true;
		this.ThrowGrenadePlace_0 = pos;
		this.BotRequestType = BotRequestType.throwGrenadeFromPlace;
	}

	// Token: 0x060026D5 RID: 9941 RVA: 0x0030E6CC File Offset: 0x0030C8CC
	public override void Take(BotOwner executor)
	{
		base.Take(executor);
		base.ThrowData = this.ThrowGrenadePlace_0.GetData();
		base.ThrowFromPos = new Vector3?(base.ThrowData.Position);
		executor.WeaponManager.Grenades.OnGrenadeThrowComplete += base.method_0;
	}

	// Token: 0x060026D6 RID: 9942 RVA: 0x001908CD File Offset: 0x0018EACD
	public override bool CanStartExecute(BotOwner executer)
	{
		return !(this.ThrowGrenadePlace_0 == null) && base.CanStartExecute(executer);
	}

	// Token: 0x060026D7 RID: 9943 RVA: 0x0030E724 File Offset: 0x0030C924
	public override bool CanProceed()
	{
		if (!(this.Executor != null))
		{
			return true;
		}
		if (!this.Executor.WeaponManager.Grenades.HaveGrenade)
		{
			return false;
		}
		if (base.ThrowFromPos == null)
		{
			Debug.LogError("throw grenade request have not poition to throw");
			return false;
		}
		if (this.Executor.Memory.GoalEnemy != null && this.Executor.Memory.GoalEnemy.IsVisible)
		{
			float sqrMagnitude = (this.Executor.Position - base.ThrowFromPos.Value).sqrMagnitude;
			float request_DIST_MUST_THROW_SQRT = this.Executor.Settings.FileSettings.Grenade.REQUEST_DIST_MUST_THROW_SQRT;
			return true;
		}
		return true;
	}

	// Token: 0x060026D8 RID: 9944 RVA: 0x001908E6 File Offset: 0x0018EAE6
	public override bool CanThrow()
	{
		return this.Bool_0;
	}

	// Token: 0x060026D9 RID: 9945 RVA: 0x001908EE File Offset: 0x0018EAEE
	public void method_1(bool obj)
	{
		this.Gclass596_0.OnComplete -= this.method_1;
		this.Bool_0 = true;
	}

	// Token: 0x060026DA RID: 9946 RVA: 0x0019090E File Offset: 0x0018EB0E
	public override void Dispose()
	{
		if (this.Gclass596_0 != null)
		{
			this.Gclass596_0.OnComplete -= this.method_1;
		}
		if (this.Action_0 != null)
		{
			this.Action_0();
		}
		base.Dispose();
	}

	// Token: 0x04001AF8 RID: 6904
	[NonSerialized]
	public ThrowGrenadePlace ThrowGrenadePlace_0;

	// Token: 0x04001AF9 RID: 6905
	[NonSerialized]
	public Action Action_0;

	// Token: 0x04001AFA RID: 6906
	[NonSerialized]
	public GClass596 Gclass596_0;

	// Token: 0x04001AFB RID: 6907
	[NonSerialized]
	public bool Bool_0 = true;
}
