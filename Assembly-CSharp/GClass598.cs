using System;
using System.Runtime.CompilerServices;
using EFT;
using UnityEngine;

// Token: 0x0200048F RID: 1167
public abstract class GClass598 : BotRequest
{
	// Token: 0x1700069F RID: 1695
	// (get) Token: 0x060026E7 RID: 9959 RVA: 0x00190A01 File Offset: 0x0018EC01
	// (set) Token: 0x060026E8 RID: 9960 RVA: 0x00190A09 File Offset: 0x0018EC09
	public Vector3? ThrowFromPos { get; set; }

	// Token: 0x170006A0 RID: 1696
	// (get) Token: 0x060026E9 RID: 9961 RVA: 0x00190A12 File Offset: 0x0018EC12
	// (set) Token: 0x060026EA RID: 9962 RVA: 0x00190A1A File Offset: 0x0018EC1A
	public AIGreanageThrowData ThrowData { get; set; }

	// Token: 0x170006A1 RID: 1697
	// (get) Token: 0x060026EB RID: 9963
	public abstract Vector3 PlaceToThrow { get; }

	// Token: 0x170006A2 RID: 1698
	// (get) Token: 0x060026EC RID: 9964 RVA: 0x00190A23 File Offset: 0x0018EC23
	public override EBotRequestMode RequestMode
	{
		get
		{
			return EBotRequestMode.Fight;
		}
	}

	// Token: 0x060026ED RID: 9965 RVA: 0x00190A26 File Offset: 0x0018EC26
	public GClass598(IPlayer requester) : base(requester, BotRequestType.throwGrenade)
	{
		base.CanExecuteByMyself = true;
	}

	// Token: 0x060026EE RID: 9966 RVA: 0x00190A37 File Offset: 0x0018EC37
	public override bool CanStartExecute(BotOwner executer)
	{
		return executer.WeaponManager.Grenades.HaveGrenade && base.CanStartExecute(executer);
	}

	// Token: 0x060026EF RID: 9967 RVA: 0x0030ED1C File Offset: 0x0030CF1C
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
		if (this.ThrowFromPos == null)
		{
			Debug.LogError("throw grenade request have not position to throw");
			return false;
		}
		return this.Executor.Memory.GoalEnemy == null || !this.Executor.Memory.GoalEnemy.IsVisible || (this.Executor.Position - this.ThrowFromPos.Value).sqrMagnitude < this.Executor.Settings.FileSettings.Grenade.REQUEST_DIST_MUST_THROW_SQRT;
	}

	// Token: 0x060026F0 RID: 9968 RVA: 0x00190A54 File Offset: 0x0018EC54
	public override void PlayerDestroy(Player player)
	{
	}

	// Token: 0x060026F1 RID: 9969 RVA: 0x00190A56 File Offset: 0x0018EC56
	public virtual bool CanThrow()
	{
		return true;
	}

	// Token: 0x060026F2 RID: 9970 RVA: 0x0030EDE0 File Offset: 0x0030CFE0
	public virtual bool IsComeToPlace()
	{
		Vector3 vector = this.Executor.Position - this.ThrowFromPos.Value;
		vector.y = 0f;
		return vector.sqrMagnitude < 0.6f;
	}

	// Token: 0x060026F3 RID: 9971 RVA: 0x00190A59 File Offset: 0x0018EC59
	public override bool CanRequest(BotOwner requester)
	{
		return true;
	}

	// Token: 0x060026F4 RID: 9972 RVA: 0x00190A5C File Offset: 0x0018EC5C
	public void method_0(ThrowWeapItemClass throwWeap)
	{
		this.Dispose();
	}

	// Token: 0x060026F5 RID: 9973 RVA: 0x0030EE2C File Offset: 0x0030D02C
	public override void Dispose()
	{
		if (this.Executor != null && this.Executor.WeaponManager != null && this.Executor.WeaponManager.Grenades != null)
		{
			this.Executor.WeaponManager.Grenades.OnGrenadeThrowComplete -= this.method_0;
		}
		base.Dispose();
	}

	// Token: 0x04001B03 RID: 6915
	[CompilerGenerated]
	[NonSerialized]
	public Vector3? Nullable_0;

	// Token: 0x04001B04 RID: 6916
	[CompilerGenerated]
	[NonSerialized]
	public AIGreanageThrowData AigreanageThrowData_0;
}
