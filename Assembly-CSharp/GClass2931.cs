using System;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using EFT;

// Token: 0x020017CA RID: 6090
public class GClass2931 : GClass2905<GClass2868, GClass2931.GStruct354>
{
	// Token: 0x0600C11F RID: 49439 RVA: 0x001F811B File Offset: 0x001F631B
	public static GClass2931 CreateInstance()
	{
		return new GClass2931();
	}

	// Token: 0x0600C120 RID: 49440 RVA: 0x0053D868 File Offset: 0x0053BA68
	public override GClass2931.GStruct354 Start(GClass2868 input)
	{
		GClass2931.Class2210 @class = new GClass2931.Class2210();
		@class.gclass2931_0 = this;
		TaskCompletionClass taskCompletionClass = new TaskCompletionClass();
		@class.magShow = new TaskCompletionClass();
		@class.addAmmoInChamber = new TaskCompletionClass();
		this.Bool_0 = (input.ShellToUnload != null);
		this.BaseAnimationHandsController_0.BodyAnimator.SetFloat(PlayerAnimator.RELOAD_FLOAT_PARAM_HASH, 1f);
		this.BaseAnimationHandsController_0.HandsAnimator.SetShellsInWeapon(this.Bool_0 ? 1 : 0);
		this.BaseAnimationHandsController_0.HandsAnimator.ResetLeftHand();
		this.BaseAnimationHandsController_0.HandsAnimator.LoadOneTrigger(true);
		if (this.Bool_0)
		{
			this.BaseAnimationHandsController_0.HandsAnimator.SetAmmoInChamber(0f);
			GClass2904 callbacks = base.Callbacks;
			callbacks.ShellEject = (Action)Delegate.Combine(callbacks.ShellEject, new Action(taskCompletionClass.Complete));
		}
		else
		{
			taskCompletionClass.Complete();
		}
		GClass2904 callbacks2 = base.Callbacks;
		callbacks2.OnMagShow = (Action)Delegate.Combine(callbacks2.OnMagShow, new Action(@class.method_0));
		GClass2904 callbacks3 = base.Callbacks;
		callbacks3.AddAmmoInChamber = (Action)Delegate.Combine(callbacks3.AddAmmoInChamber, new Action(@class.method_1));
		return new GClass2931.GStruct354
		{
			Complete = @class.addAmmoInChamber.Task,
			MagShow = @class.magShow.Task,
			ShellEject = taskCompletionClass.Task,
			AddAmmoToChamber = @class.addAmmoInChamber.Task
		};
	}

	// Token: 0x0600C121 RID: 49441 RVA: 0x001F8122 File Offset: 0x001F6322
	public override void FastForward()
	{
	}

	// Token: 0x0400990C RID: 39180
	[NonSerialized]
	public bool Bool_0;

	// Token: 0x02002FCA RID: 12234
	public struct GStruct354 : GInterface320
	{
		// Token: 0x17003120 RID: 12576
		// (get) Token: 0x06013A03 RID: 80387 RVA: 0x0024D002 File Offset: 0x0024B202
		// (set) Token: 0x06013A04 RID: 80388 RVA: 0x0024D00A File Offset: 0x0024B20A
		public Task Complete { readonly get; set; }

		// Token: 0x17003121 RID: 12577
		// (get) Token: 0x06013A05 RID: 80389 RVA: 0x0024D013 File Offset: 0x0024B213
		// (set) Token: 0x06013A06 RID: 80390 RVA: 0x0024D01B File Offset: 0x0024B21B
		public Task MagShow { readonly get; set; }

		// Token: 0x17003122 RID: 12578
		// (get) Token: 0x06013A07 RID: 80391 RVA: 0x0024D024 File Offset: 0x0024B224
		// (set) Token: 0x06013A08 RID: 80392 RVA: 0x0024D02C File Offset: 0x0024B22C
		public Task ShellEject { readonly get; set; }

		// Token: 0x17003123 RID: 12579
		// (get) Token: 0x06013A09 RID: 80393 RVA: 0x0024D035 File Offset: 0x0024B235
		// (set) Token: 0x06013A0A RID: 80394 RVA: 0x0024D03D File Offset: 0x0024B23D
		public Task AddAmmoToChamber { readonly get; set; }

		// Token: 0x040106E9 RID: 67305
		[CompilerGenerated]
		[NonSerialized]
		public Task Task_0;

		// Token: 0x040106EA RID: 67306
		[CompilerGenerated]
		[NonSerialized]
		public Task Task_1;

		// Token: 0x040106EB RID: 67307
		[CompilerGenerated]
		[NonSerialized]
		public Task Task_2;

		// Token: 0x040106EC RID: 67308
		[CompilerGenerated]
		[NonSerialized]
		public Task Task_3;
	}

	// Token: 0x02002FCB RID: 12235
	[CompilerGenerated]
	public class Class2210
	{
		// Token: 0x06013A0C RID: 80396 RVA: 0x0024D04E File Offset: 0x0024B24E
		public void method_0()
		{
			this.magShow.Complete();
		}

		// Token: 0x06013A0D RID: 80397 RVA: 0x006D5974 File Offset: 0x006D3B74
		public void method_1()
		{
			this.gclass2931_0.BaseAnimationHandsController_0.BodyAnimator.SetFloat(PlayerAnimator.RELOAD_FLOAT_PARAM_HASH, 0f);
			this.gclass2931_0.BaseAnimationHandsController_0.HandsAnimator.SetAmmoInChamber(1f);
			this.gclass2931_0.BaseAnimationHandsController_0.HandsAnimator.SetShellsInWeapon(0);
			this.gclass2931_0.BaseAnimationHandsController_0.HandsAnimator.LoadOneTrigger(false);
			this.addAmmoInChamber.Complete();
		}

		// Token: 0x040106ED RID: 67309
		public TaskCompletionClass magShow;

		// Token: 0x040106EE RID: 67310
		public GClass2931 gclass2931_0;

		// Token: 0x040106EF RID: 67311
		public TaskCompletionClass addAmmoInChamber;
	}
}
