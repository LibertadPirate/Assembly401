using System;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using EFT;

// Token: 0x020017C9 RID: 6089
public class GClass2930 : GClass2905<GClass2867, GClass2930.GStruct353>
{
	// Token: 0x0600C11B RID: 49435 RVA: 0x001F810A File Offset: 0x001F630A
	public static GClass2930 CreateInstance()
	{
		return new GClass2930();
	}

	// Token: 0x0600C11C RID: 49436 RVA: 0x0053D72C File Offset: 0x0053B92C
	public override GClass2930.GStruct353 Start(GClass2867 input)
	{
		GClass2930.Class2209 @class = new GClass2930.Class2209();
		@class.gclass2930_0 = this;
		@class.magShow = new TaskCompletionClass();
		@class.removeShells = new TaskCompletionClass();
		@class.addAmmoInChamber = new TaskCompletionClass();
		this.BaseAnimationHandsController_0.BodyAnimator.SetFloat(PlayerAnimator.RELOAD_FLOAT_PARAM_HASH, 1f);
		this.BaseAnimationHandsController_0.HandsAnimator.ResetLeftHand();
		this.BaseAnimationHandsController_0.HandsAnimator.LoadOneTrigger(true);
		GClass2904 callbacks = base.Callbacks;
		callbacks.OnMagShow = (Action)Delegate.Combine(callbacks.OnMagShow, new Action(@class.method_0));
		GClass2904 callbacks2 = base.Callbacks;
		callbacks2.RemoveShell = (Action)Delegate.Combine(callbacks2.RemoveShell, new Action(@class.method_1));
		GClass2904 callbacks3 = base.Callbacks;
		callbacks3.AddAmmoInChamber = (Action)Delegate.Combine(callbacks3.AddAmmoInChamber, new Action(@class.method_2));
		return new GClass2930.GStruct353
		{
			Complete = @class.addAmmoInChamber.Task,
			MagShow = @class.magShow.Task,
			RemoveShells = @class.removeShells.Task,
			AddAmmoToChamber = @class.addAmmoInChamber.Task
		};
	}

	// Token: 0x0600C11D RID: 49437 RVA: 0x001F8111 File Offset: 0x001F6311
	public override void FastForward()
	{
	}

	// Token: 0x02002FC8 RID: 12232
	public struct GStruct353 : GInterface320
	{
		// Token: 0x1700311C RID: 12572
		// (get) Token: 0x060139F7 RID: 80375 RVA: 0x0024CF86 File Offset: 0x0024B186
		// (set) Token: 0x060139F8 RID: 80376 RVA: 0x0024CF8E File Offset: 0x0024B18E
		public Task Complete { readonly get; set; }

		// Token: 0x1700311D RID: 12573
		// (get) Token: 0x060139F9 RID: 80377 RVA: 0x0024CF97 File Offset: 0x0024B197
		// (set) Token: 0x060139FA RID: 80378 RVA: 0x0024CF9F File Offset: 0x0024B19F
		public Task MagShow { readonly get; set; }

		// Token: 0x1700311E RID: 12574
		// (get) Token: 0x060139FB RID: 80379 RVA: 0x0024CFA8 File Offset: 0x0024B1A8
		// (set) Token: 0x060139FC RID: 80380 RVA: 0x0024CFB0 File Offset: 0x0024B1B0
		public Task RemoveShells { readonly get; set; }

		// Token: 0x1700311F RID: 12575
		// (get) Token: 0x060139FD RID: 80381 RVA: 0x0024CFB9 File Offset: 0x0024B1B9
		// (set) Token: 0x060139FE RID: 80382 RVA: 0x0024CFC1 File Offset: 0x0024B1C1
		public Task AddAmmoToChamber { readonly get; set; }

		// Token: 0x040106E1 RID: 67297
		[CompilerGenerated]
		[NonSerialized]
		public Task Task_0;

		// Token: 0x040106E2 RID: 67298
		[CompilerGenerated]
		[NonSerialized]
		public Task Task_1;

		// Token: 0x040106E3 RID: 67299
		[CompilerGenerated]
		[NonSerialized]
		public Task Task_2;

		// Token: 0x040106E4 RID: 67300
		[CompilerGenerated]
		[NonSerialized]
		public Task Task_3;
	}

	// Token: 0x02002FC9 RID: 12233
	[CompilerGenerated]
	public class Class2209
	{
		// Token: 0x06013A00 RID: 80384 RVA: 0x0024CFD2 File Offset: 0x0024B1D2
		public void method_0()
		{
			this.magShow.Complete();
		}

		// Token: 0x06013A01 RID: 80385 RVA: 0x0024CFDF File Offset: 0x0024B1DF
		public void method_1()
		{
			this.removeShells.Complete();
			this.gclass2930_0.BaseAnimationHandsController_0.HandsAnimator.SetShellsInWeapon(0);
		}

		// Token: 0x06013A02 RID: 80386 RVA: 0x006D590C File Offset: 0x006D3B0C
		public void method_2()
		{
			this.addAmmoInChamber.Complete();
			this.gclass2930_0.BaseAnimationHandsController_0.HandsAnimator.SetAmmoInChamber(1f);
			this.gclass2930_0.BaseAnimationHandsController_0.HandsAnimator.LoadOneTrigger(false);
			this.gclass2930_0.BaseAnimationHandsController_0.BodyAnimator.SetFloat(PlayerAnimator.RELOAD_FLOAT_PARAM_HASH, 0f);
		}

		// Token: 0x040106E5 RID: 67301
		public TaskCompletionClass magShow;

		// Token: 0x040106E6 RID: 67302
		public TaskCompletionClass removeShells;

		// Token: 0x040106E7 RID: 67303
		public GClass2930 gclass2930_0;

		// Token: 0x040106E8 RID: 67304
		public TaskCompletionClass addAmmoInChamber;
	}
}
