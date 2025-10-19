using System;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;

// Token: 0x020017C4 RID: 6084
public class GClass2924 : GClass2905<ValueTuple<Action, Action>, GClass2924.GStruct350>
{
	// Token: 0x0600C103 RID: 49411 RVA: 0x001F802D File Offset: 0x001F622D
	public static GClass2924 CreateInstance()
	{
		return new GClass2924();
	}

	// Token: 0x17001EDD RID: 7901
	// (get) Token: 0x0600C104 RID: 49412 RVA: 0x001F8034 File Offset: 0x001F6234
	public override bool CanFastForward
	{
		get
		{
			return false;
		}
	}

	// Token: 0x0600C105 RID: 49413 RVA: 0x0053D0E0 File Offset: 0x0053B2E0
	public override GClass2924.GStruct350 Start(ValueTuple<Action, Action> cookAndDropActions)
	{
		GClass2924.Class2206 @class = new GClass2924.Class2206();
		@class.cookAndDropActions = cookAndDropActions;
		@class.gclass2924_0 = this;
		TaskCompletionClass taskCompletionClass = new TaskCompletionClass();
		TaskCompletionClass taskCompletionClass2 = new TaskCompletionClass();
		TaskCompletionClass taskCompletionClass3 = new TaskCompletionClass();
		GClass2924.GStruct350 result = new GClass2924.GStruct350
		{
			Complete = taskCompletionClass3.Task,
			Cook = taskCompletionClass.Task,
			Drop = taskCompletionClass2.Task
		};
		GClass2904 callbacks = base.Callbacks;
		callbacks.OnCook = (Action)Delegate.Combine(callbacks.OnCook, @class.cookAndDropActions.Item1);
		GClass2904 callbacks2 = base.Callbacks;
		callbacks2.OnFiringBullet = (Action)Delegate.Combine(callbacks2.OnFiringBullet, new Action(@class.method_0));
		GClass2904 callbacks3 = base.Callbacks;
		callbacks3.OnFireEnd = (Action)Delegate.Combine(callbacks3.OnFireEnd, new Action(taskCompletionClass3.Complete));
		this.SetGrenadeFireThrow();
		return result;
	}

	// Token: 0x0600C106 RID: 49414 RVA: 0x001F8037 File Offset: 0x001F6237
	public virtual void SetGrenadeFireThrow()
	{
		this.BaseAnimationHandsController_0.HandsAnimator.SetGrenadeFire(FirearmsAnimator.EGrenadeFire.Throw);
	}

	// Token: 0x0600C107 RID: 49415 RVA: 0x001F804A File Offset: 0x001F624A
	public virtual void SetGrenadeFireIdle()
	{
		this.BaseAnimationHandsController_0.HandsAnimator.SetGrenadeFire(FirearmsAnimator.EGrenadeFire.Idle);
	}

	// Token: 0x0600C108 RID: 49416 RVA: 0x0053D1C0 File Offset: 0x0053B3C0
	public override void FastForward()
	{
		Action onCook = base.Callbacks.OnCook;
		if (onCook != null)
		{
			onCook();
		}
		Action onFiringBullet = base.Callbacks.OnFiringBullet;
		if (onFiringBullet != null)
		{
			onFiringBullet();
		}
		Action onFireEnd = base.Callbacks.OnFireEnd;
		if (onFireEnd == null)
		{
			return;
		}
		onFireEnd();
	}

	// Token: 0x02002FC2 RID: 12226
	public struct GStruct350 : GInterface320
	{
		// Token: 0x17003113 RID: 12563
		// (get) Token: 0x060139DD RID: 80349 RVA: 0x0024CE86 File Offset: 0x0024B086
		// (set) Token: 0x060139DE RID: 80350 RVA: 0x0024CE8E File Offset: 0x0024B08E
		public Task Complete { readonly get; set; }

		// Token: 0x17003114 RID: 12564
		// (get) Token: 0x060139DF RID: 80351 RVA: 0x0024CE97 File Offset: 0x0024B097
		// (set) Token: 0x060139E0 RID: 80352 RVA: 0x0024CE9F File Offset: 0x0024B09F
		public Task Drop { readonly get; set; }

		// Token: 0x17003115 RID: 12565
		// (get) Token: 0x060139E1 RID: 80353 RVA: 0x0024CEA8 File Offset: 0x0024B0A8
		// (set) Token: 0x060139E2 RID: 80354 RVA: 0x0024CEB0 File Offset: 0x0024B0B0
		public Task Cook { readonly get; set; }

		// Token: 0x040106D1 RID: 67281
		[CompilerGenerated]
		[NonSerialized]
		public Task Task_0;

		// Token: 0x040106D2 RID: 67282
		[CompilerGenerated]
		[NonSerialized]
		public Task Task_1;

		// Token: 0x040106D3 RID: 67283
		[CompilerGenerated]
		[NonSerialized]
		public Task Task_2;
	}

	// Token: 0x02002FC3 RID: 12227
	[CompilerGenerated]
	public class Class2206
	{
		// Token: 0x060139E4 RID: 80356 RVA: 0x0024CEC1 File Offset: 0x0024B0C1
		public void method_0()
		{
			this.cookAndDropActions.Item2();
			this.gclass2924_0.SetGrenadeFireIdle();
		}

		// Token: 0x040106D4 RID: 67284
		public ValueTuple<Action, Action> cookAndDropActions;

		// Token: 0x040106D5 RID: 67285
		public GClass2924 gclass2924_0;
	}
}
