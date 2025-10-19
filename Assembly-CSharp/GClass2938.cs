using System;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using EFT;

// Token: 0x020017D3 RID: 6099
public class GClass2938 : GClass2905<GClass2874, GClass2938.GStruct358>
{
	// Token: 0x0600C145 RID: 49477 RVA: 0x001F8283 File Offset: 0x001F6483
	public static GClass2938 CreateInstance()
	{
		return new GClass2938();
	}

	// Token: 0x0600C146 RID: 49478 RVA: 0x0053DF94 File Offset: 0x0053C194
	public override GClass2938.GStruct358 Start(GClass2874 input)
	{
		this.Bool_0 = (input.ShellToUnload != null);
		this.Bool_1 = (input.AmmoToUnload != null);
		this.Bool_2 = (input.AmmoToLoad != null);
		this.Bool_3 = input.InMisfireMalfunction;
		this.BaseAnimationHandsController_0.BodyAnimator.SetFloat(PlayerAnimator.RELOAD_FLOAT_PARAM_HASH, 1f);
		this.BaseAnimationHandsController_0.HandsAnimator.ResetLeftHand();
		this.BaseAnimationHandsController_0.HandsAnimator.Rechamber(true);
		this.BaseAnimationHandsController_0.HandsAnimator.SetInventory(input.InInventory);
		this.BaseAnimationHandsController_0.HandsAnimator.SetAmmoInChamber((float)(this.Bool_1 ? 1 : 0));
		this.BaseAnimationHandsController_0.HandsAnimator.SetShellsInWeapon(this.Bool_0 ? 1 : 0);
		this.BaseAnimationHandsController_0.HandsAnimator.SetAmmoOnMag(this.Bool_2 ? 1 : 0);
		if (this.Bool_0)
		{
			GClass2904 callbacks = base.Callbacks;
			callbacks.ShellEject = (Action)Delegate.Combine(callbacks.ShellEject, new Action(this.method_1));
		}
		else
		{
			this.TaskCompletionClass.Complete();
		}
		if (this.Bool_1)
		{
			GClass2904 callbacks2 = base.Callbacks;
			callbacks2.RemoveAmmoFromChamber = (Action)Delegate.Combine(callbacks2.RemoveAmmoFromChamber, new Action(this.method_2));
		}
		else
		{
			this.TaskCompletionClass_1.Complete();
		}
		if (this.Bool_2)
		{
			GClass2904 callbacks3 = base.Callbacks;
			callbacks3.AddAmmoInChamber = (Action)Delegate.Combine(callbacks3.AddAmmoInChamber, new Action(this.method_3));
		}
		return new GClass2938.GStruct358
		{
			ShellEject = this.TaskCompletionClass.Task,
			DellAmmo = this.TaskCompletionClass_1.Task,
			AddAmmo = this.TaskCompletionClass_2.Task,
			Complete = this.TaskCompletionClass_2.Task
		};
	}

	// Token: 0x0600C147 RID: 49479 RVA: 0x001F828A File Offset: 0x001F648A
	public void method_0()
	{
		if (this.Bool_3)
		{
			this.BaseAnimationHandsController_0.BodyAnimator.SetFloat(PlayerAnimator.RELOAD_FLOAT_PARAM_HASH, 0f);
		}
		this.BaseAnimationHandsController_0.HandsAnimator.Malfunction(0);
		this.TaskCompletionClass_2.Complete();
	}

	// Token: 0x0600C148 RID: 49480 RVA: 0x0053E180 File Offset: 0x0053C380
	public override void FastForward()
	{
		if (this.Bool_0)
		{
			Action shellEject = base.Callbacks.ShellEject;
			if (shellEject != null)
			{
				shellEject();
			}
		}
		else
		{
			this.TaskCompletionClass.Complete();
		}
		if (this.Bool_1)
		{
			Action removeAmmoFromChamber = base.Callbacks.RemoveAmmoFromChamber;
			if (removeAmmoFromChamber != null)
			{
				removeAmmoFromChamber();
			}
		}
		else
		{
			this.TaskCompletionClass_1.Complete();
		}
		if (this.Bool_2)
		{
			Action addAmmoInChamber = base.Callbacks.AddAmmoInChamber;
			if (addAmmoInChamber != null)
			{
				addAmmoInChamber();
			}
		}
		else
		{
			this.TaskCompletionClass_2.Complete();
		}
		this.BaseAnimationHandsController_0.BodyAnimator.SetFloat(PlayerAnimator.RELOAD_FLOAT_PARAM_HASH, 0f);
		this.BaseAnimationHandsController_0.HandsAnimator.Rechamber(false);
	}

	// Token: 0x0600C14A RID: 49482 RVA: 0x001F82F3 File Offset: 0x001F64F3
	[CompilerGenerated]
	public void method_1()
	{
		this.BaseAnimationHandsController_0.HandsAnimator.SetShellsInWeapon(0);
		this.TaskCompletionClass.Complete();
	}

	// Token: 0x0600C14B RID: 49483 RVA: 0x001F8311 File Offset: 0x001F6511
	[CompilerGenerated]
	public void method_2()
	{
		this.BaseAnimationHandsController_0.HandsAnimator.SetAmmoInChamber(0f);
		this.TaskCompletionClass_1.Complete();
		if (!this.Bool_2)
		{
			this.method_0();
		}
	}

	// Token: 0x0600C14C RID: 49484 RVA: 0x001F8341 File Offset: 0x001F6541
	[CompilerGenerated]
	public void method_3()
	{
		this.BaseAnimationHandsController_0.HandsAnimator.SetAmmoInChamber(1f);
		this.method_0();
	}

	// Token: 0x0400990D RID: 39181
	[NonSerialized]
	public bool Bool_0;

	// Token: 0x0400990E RID: 39182
	[NonSerialized]
	public bool Bool_1;

	// Token: 0x0400990F RID: 39183
	[NonSerialized]
	public bool Bool_2;

	// Token: 0x04009910 RID: 39184
	[NonSerialized]
	public bool Bool_3;

	// Token: 0x04009911 RID: 39185
	[NonSerialized]
	public TaskCompletionClass TaskCompletionClass = new TaskCompletionClass();

	// Token: 0x04009912 RID: 39186
	[NonSerialized]
	public TaskCompletionClass TaskCompletionClass_1 = new TaskCompletionClass();

	// Token: 0x04009913 RID: 39187
	[NonSerialized]
	public TaskCompletionClass TaskCompletionClass_2 = new TaskCompletionClass();

	// Token: 0x02002FD1 RID: 12241
	public struct GStruct358 : GInterface320
	{
		// Token: 0x1700312A RID: 12586
		// (get) Token: 0x06013A20 RID: 80416 RVA: 0x0024D119 File Offset: 0x0024B319
		// (set) Token: 0x06013A21 RID: 80417 RVA: 0x0024D121 File Offset: 0x0024B321
		public Task ShellEject { readonly get; set; }

		// Token: 0x1700312B RID: 12587
		// (get) Token: 0x06013A22 RID: 80418 RVA: 0x0024D12A File Offset: 0x0024B32A
		// (set) Token: 0x06013A23 RID: 80419 RVA: 0x0024D132 File Offset: 0x0024B332
		public Task DellAmmo { readonly get; set; }

		// Token: 0x1700312C RID: 12588
		// (get) Token: 0x06013A24 RID: 80420 RVA: 0x0024D13B File Offset: 0x0024B33B
		// (set) Token: 0x06013A25 RID: 80421 RVA: 0x0024D143 File Offset: 0x0024B343
		public Task AddAmmo { readonly get; set; }

		// Token: 0x1700312D RID: 12589
		// (get) Token: 0x06013A26 RID: 80422 RVA: 0x0024D14C File Offset: 0x0024B34C
		// (set) Token: 0x06013A27 RID: 80423 RVA: 0x0024D154 File Offset: 0x0024B354
		public Task Complete { readonly get; set; }

		// Token: 0x040106FD RID: 67325
		[CompilerGenerated]
		[NonSerialized]
		public Task Task_0;

		// Token: 0x040106FE RID: 67326
		[CompilerGenerated]
		[NonSerialized]
		public Task Task_1;

		// Token: 0x040106FF RID: 67327
		[CompilerGenerated]
		[NonSerialized]
		public Task Task_2;

		// Token: 0x04010700 RID: 67328
		[CompilerGenerated]
		[NonSerialized]
		public Task Task_3;
	}
}
