using System;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using EFT;

// Token: 0x020017C6 RID: 6086
public class GClass2927 : GClass2905<GClass2864, GClass2927.GStruct351>
{
	// Token: 0x0600C10E RID: 49422 RVA: 0x001F8076 File Offset: 0x001F6276
	public static GClass2927 CreateInstance()
	{
		return new GClass2927();
	}

	// Token: 0x0600C10F RID: 49423 RVA: 0x0053D2E4 File Offset: 0x0053B4E4
	public override GClass2927.GStruct351 Start(GClass2864 input)
	{
		GClass2927.Class2207 @class = new GClass2927.Class2207();
		@class.gclass2927_0 = this;
		@class.input = input;
		this.TaskCompletionClass = this.TaskCompletionClass.WithCompleteByTimeout("InsertMagazineHandsOperation", 5f, new Action(this.FastForward));
		this.Int_0 = @class.input.AmmoInChamberResult;
		this.Bool_0 = @class.input.InMisfireMalfunction;
		this.BaseAnimationHandsController_0.HandsAnimator.SetFire(false);
		this.BaseAnimationHandsController_0.HandsAnimator.SetIsExternalMag(true);
		this.BaseAnimationHandsController_0.HandsAnimator.SetCanReload(true);
		this.BaseAnimationHandsController_0.HandsAnimator.SetMagTypeCurrent(@class.input.MagTypeCurrent);
		this.BaseAnimationHandsController_0.HandsAnimator.SetMagTypeNew(@class.input.MagTypeNew);
		this.BaseAnimationHandsController_0.HandsAnimator.InsertMagInInventoryMode();
		this.BaseAnimationHandsController_0.BodyAnimator.SetFloat(PlayerAnimator.RELOAD_FLOAT_PARAM_HASH, 1f);
		this.BaseAnimationHandsController_0.HandsAnimator.SetAmmoInChamber((float)@class.input.AmmoInChamberCurrent);
		this.BaseAnimationHandsController_0.HandsAnimator.SetShellsInWeapon(@class.input.ShellsInWeapon);
		this.BaseAnimationHandsController_0.HandsAnimator.SetWeaponLevel((float)@class.input.WeaponLevel);
		if (@class.input.Boltcatch)
		{
			this.BaseAnimationHandsController_0.HandsAnimator.SetBoltCatch(false);
		}
		if (@class.input.ForceEmptyChamber)
		{
			this.BaseAnimationHandsController_0.HandsAnimator.SetAmmoInChamber(0f);
		}
		GClass2904 callbacks = base.Callbacks;
		callbacks.OnMagShow = (Action)Delegate.Combine(callbacks.OnMagShow, new Action(this.TaskCompletionClass_1.Complete));
		GClass2904 callbacks2 = base.Callbacks;
		callbacks2.OnMagIn = (Action)Delegate.Combine(callbacks2.OnMagIn, new Action(@class.method_0));
		GClass2904 callbacks3 = base.Callbacks;
		callbacks3.AddAmmoInChamber = (Action)Delegate.Combine(callbacks3.AddAmmoInChamber, new Action(@class.method_1));
		return new GClass2927.GStruct351
		{
			Complete = this.TaskCompletionClass.Task,
			MagShow = this.TaskCompletionClass_1.Task,
			MagIn = this.TaskCompletionClass_2.Task
		};
	}

	// Token: 0x0600C110 RID: 49424 RVA: 0x0053D530 File Offset: 0x0053B730
	public void method_0()
	{
		if (this.Bool_0)
		{
			this.BaseAnimationHandsController_0.HandsAnimator.Malfunction(0);
		}
		this.BaseAnimationHandsController_0.HandsAnimator.SetAmmoInChamber((float)this.Int_0);
		this.BaseAnimationHandsController_0.BodyAnimator.SetFloat(PlayerAnimator.RELOAD_FLOAT_PARAM_HASH, 0f);
		this.TaskCompletionClass.Complete();
	}

	// Token: 0x0600C111 RID: 49425 RVA: 0x0053D594 File Offset: 0x0053B794
	public override void FastForward()
	{
		Action onMagShow = base.Callbacks.OnMagShow;
		if (onMagShow != null)
		{
			onMagShow();
		}
		Action onMagIn = base.Callbacks.OnMagIn;
		if (onMagIn != null)
		{
			onMagIn();
		}
		Action addAmmoInChamber = base.Callbacks.AddAmmoInChamber;
		if (addAmmoInChamber == null)
		{
			return;
		}
		addAmmoInChamber();
	}

	// Token: 0x04009906 RID: 39174
	[NonSerialized]
	public TaskCompletionClass TaskCompletionClass = new TaskCompletionClass();

	// Token: 0x04009907 RID: 39175
	[NonSerialized]
	public TaskCompletionClass TaskCompletionClass_1 = new TaskCompletionClass();

	// Token: 0x04009908 RID: 39176
	[NonSerialized]
	public TaskCompletionClass TaskCompletionClass_2 = new TaskCompletionClass();

	// Token: 0x04009909 RID: 39177
	[NonSerialized]
	public int Int_0;

	// Token: 0x0400990A RID: 39178
	[NonSerialized]
	public bool Bool_0;

	// Token: 0x02002FC4 RID: 12228
	public struct GStruct351 : GInterface320
	{
		// Token: 0x17003116 RID: 12566
		// (get) Token: 0x060139E5 RID: 80357 RVA: 0x0024CEDE File Offset: 0x0024B0DE
		// (set) Token: 0x060139E6 RID: 80358 RVA: 0x0024CEE6 File Offset: 0x0024B0E6
		public Task Complete { readonly get; set; }

		// Token: 0x17003117 RID: 12567
		// (get) Token: 0x060139E7 RID: 80359 RVA: 0x0024CEEF File Offset: 0x0024B0EF
		// (set) Token: 0x060139E8 RID: 80360 RVA: 0x0024CEF7 File Offset: 0x0024B0F7
		public Task MagShow { readonly get; set; }

		// Token: 0x17003118 RID: 12568
		// (get) Token: 0x060139E9 RID: 80361 RVA: 0x0024CF00 File Offset: 0x0024B100
		// (set) Token: 0x060139EA RID: 80362 RVA: 0x0024CF08 File Offset: 0x0024B108
		public Task MagIn { readonly get; set; }

		// Token: 0x040106D6 RID: 67286
		[CompilerGenerated]
		[NonSerialized]
		public Task Task_0;

		// Token: 0x040106D7 RID: 67287
		[CompilerGenerated]
		[NonSerialized]
		public Task Task_1;

		// Token: 0x040106D8 RID: 67288
		[CompilerGenerated]
		[NonSerialized]
		public Task Task_2;
	}

	// Token: 0x02002FC5 RID: 12229
	[CompilerGenerated]
	public class Class2207
	{
		// Token: 0x060139EC RID: 80364 RVA: 0x006D5838 File Offset: 0x006D3A38
		public void method_0()
		{
			if (this.gclass2927_0.TaskCompletionClass_2.Task.IsCompleted)
			{
				return;
			}
			this.gclass2927_0.BaseAnimationHandsController_0.HandsAnimator.SetMagInWeapon(true);
			this.gclass2927_0.BaseAnimationHandsController_0.HandsAnimator.SetAmmoOnMag(this.input.AmmoInMag);
			this.gclass2927_0.TaskCompletionClass_2.Complete();
			if (!this.input.NeedToAddAmmoInChamber)
			{
				this.gclass2927_0.method_0();
			}
		}

		// Token: 0x060139ED RID: 80365 RVA: 0x0024CF19 File Offset: 0x0024B119
		public void method_1()
		{
			if (this.gclass2927_0.TaskCompletionClass.Task.IsCompleted)
			{
				return;
			}
			this.gclass2927_0.method_0();
		}

		// Token: 0x040106D9 RID: 67289
		public GClass2927 gclass2927_0;

		// Token: 0x040106DA RID: 67290
		public GClass2864 input;
	}
}
