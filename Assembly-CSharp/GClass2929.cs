using System;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using EFT;

// Token: 0x020017C8 RID: 6088
public class GClass2929 : GClass2905<GClass2866, GClass2929.GStruct352>
{
	// Token: 0x0600C117 RID: 49431 RVA: 0x001F80E4 File Offset: 0x001F62E4
	public static GClass2929 CreateInstance()
	{
		return new GClass2929();
	}

	// Token: 0x0600C118 RID: 49432 RVA: 0x0053D5E4 File Offset: 0x0053B7E4
	public override GClass2929.GStruct352 Start(GClass2866 input)
	{
		GClass2929.Class2208 @class = new GClass2929.Class2208();
		@class.gclass2929_0 = this;
		@class.addAmmoInChamber = new TaskCompletionClass();
		@class.addAmmoInMag = new TaskCompletionClass();
		this.BaseAnimationHandsController_0.BodyAnimator.SetFloat(PlayerAnimator.RELOAD_FLOAT_PARAM_HASH, 1f);
		this.BaseAnimationHandsController_0.HandsAnimator.ResetLeftHand();
		this.BaseAnimationHandsController_0.HandsAnimator.LoadOneTrigger(input.LoadAmmo);
		this.BaseAnimationHandsController_0.HandsAnimator.Discharge(false);
		this.BaseAnimationHandsController_0.HandsAnimator.SetCamoraIndexWithShellForRemove(input.RemoveShell ? input.CamoraIndex : -1);
		this.BaseAnimationHandsController_0.HandsAnimator.SetCamoraIndexForLoadAmmo(input.CamoraIndex);
		GClass2904 callbacks = base.Callbacks;
		callbacks.AddAmmoInChamber = (Action)Delegate.Combine(callbacks.AddAmmoInChamber, new Action(@class.method_0));
		GClass2904 callbacks2 = base.Callbacks;
		callbacks2.AddAmmoInMag = (Action)Delegate.Combine(callbacks2.AddAmmoInMag, new Action(@class.method_1));
		return new GClass2929.GStruct352
		{
			AddAmmoInChamber = @class.addAmmoInChamber.Task,
			AddAmmoInMag = @class.addAmmoInMag.Task,
			Complete = @class.addAmmoInMag.Task
		};
	}

	// Token: 0x0600C119 RID: 49433 RVA: 0x001F80EB File Offset: 0x001F62EB
	public override void FastForward()
	{
		Action addAmmoInMag = base.Callbacks.AddAmmoInMag;
		if (addAmmoInMag == null)
		{
			return;
		}
		addAmmoInMag();
	}

	// Token: 0x0400990B RID: 39179
	[NonSerialized]
	public const int Int_0 = -1;

	// Token: 0x02002FC6 RID: 12230
	public struct GStruct352 : GInterface320
	{
		// Token: 0x17003119 RID: 12569
		// (get) Token: 0x060139EE RID: 80366 RVA: 0x0024CF3E File Offset: 0x0024B13E
		// (set) Token: 0x060139EF RID: 80367 RVA: 0x0024CF46 File Offset: 0x0024B146
		public Task Complete { readonly get; set; }

		// Token: 0x1700311A RID: 12570
		// (get) Token: 0x060139F0 RID: 80368 RVA: 0x0024CF4F File Offset: 0x0024B14F
		// (set) Token: 0x060139F1 RID: 80369 RVA: 0x0024CF57 File Offset: 0x0024B157
		public Task AddAmmoInChamber { readonly get; set; }

		// Token: 0x1700311B RID: 12571
		// (get) Token: 0x060139F2 RID: 80370 RVA: 0x0024CF60 File Offset: 0x0024B160
		// (set) Token: 0x060139F3 RID: 80371 RVA: 0x0024CF68 File Offset: 0x0024B168
		public Task AddAmmoInMag { readonly get; set; }

		// Token: 0x040106DB RID: 67291
		[CompilerGenerated]
		[NonSerialized]
		public Task Task_0;

		// Token: 0x040106DC RID: 67292
		[CompilerGenerated]
		[NonSerialized]
		public Task Task_1;

		// Token: 0x040106DD RID: 67293
		[CompilerGenerated]
		[NonSerialized]
		public Task Task_2;
	}

	// Token: 0x02002FC7 RID: 12231
	[CompilerGenerated]
	public class Class2208
	{
		// Token: 0x060139F5 RID: 80373 RVA: 0x0024CF79 File Offset: 0x0024B179
		public void method_0()
		{
			this.addAmmoInChamber.Complete();
		}

		// Token: 0x060139F6 RID: 80374 RVA: 0x006D58BC File Offset: 0x006D3ABC
		public void method_1()
		{
			this.gclass2929_0.BaseAnimationHandsController_0.HandsAnimator.LoadOneTrigger(false);
			this.addAmmoInMag.Complete();
			this.gclass2929_0.BaseAnimationHandsController_0.BodyAnimator.SetFloat(PlayerAnimator.RELOAD_FLOAT_PARAM_HASH, 0f);
		}

		// Token: 0x040106DE RID: 67294
		public TaskCompletionClass addAmmoInChamber;

		// Token: 0x040106DF RID: 67295
		public GClass2929 gclass2929_0;

		// Token: 0x040106E0 RID: 67296
		public TaskCompletionClass addAmmoInMag;
	}
}
