using System;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using DG.Tweening;

// Token: 0x020012FB RID: 4859
public abstract class GClass2379
{
	// Token: 0x06009C57 RID: 40023 RVA: 0x004D4FE0 File Offset: 0x004D31E0
	public static TaskAwaiter<Tween> GetAwaiter(this Tween self)
	{
		GClass2379.Class1815 @class = new GClass2379.Class1815();
		@class.self = self;
		@class.source = new TaskCompletionSource<Tween>();
		Tween self2 = @class.self;
		self2.onComplete = (TweenCallback)Delegate.Combine(self2.onComplete, new TweenCallback(@class.method_0));
		return @class.source.Task.GetAwaiter();
	}

	// Token: 0x06009C58 RID: 40024 RVA: 0x004D503C File Offset: 0x004D323C
	public static Task AsTask(this Tween tween, CancellationToken cancellationToken)
	{
		GClass2379.Class1816 @class = new GClass2379.Class1816();
		@class.tween = tween;
		@class.taskCompletionSource = new TaskCompletionSource<bool>();
		cancellationToken.Register(new Action<object>(@class.method_0), @class.taskCompletionSource);
		@class.tween.OnComplete(new TweenCallback(@class.method_1));
		@class.tween.OnKill(new TweenCallback(@class.method_2));
		return @class.taskCompletionSource.Task;
	}

	// Token: 0x02002CB2 RID: 11442
	[CompilerGenerated]
	public class Class1815
	{
		// Token: 0x060131A0 RID: 78240 RVA: 0x00247883 File Offset: 0x00245A83
		public void method_0()
		{
			Tween tween = this.self;
			tween.onComplete = (TweenCallback)Delegate.Remove(tween.onComplete, new TweenCallback(this.method_0));
			this.source.SetResult(this.self);
		}

		// Token: 0x0400FB41 RID: 64321
		public Tween self;

		// Token: 0x0400FB42 RID: 64322
		public TaskCompletionSource<Tween> source;
	}

	// Token: 0x02002CB3 RID: 11443
	[CompilerGenerated]
	public class Class1816
	{
		// Token: 0x060131A2 RID: 78242 RVA: 0x002478C5 File Offset: 0x00245AC5
		public void method_0(object obj)
		{
			this.tween.Kill(false);
		}

		// Token: 0x060131A3 RID: 78243 RVA: 0x002478D3 File Offset: 0x00245AD3
		public void method_1()
		{
			this.taskCompletionSource.TrySetResult(true);
		}

		// Token: 0x060131A4 RID: 78244 RVA: 0x002478E2 File Offset: 0x00245AE2
		public void method_2()
		{
			this.taskCompletionSource.TrySetCanceled();
		}

		// Token: 0x0400FB43 RID: 64323
		public Tween tween;

		// Token: 0x0400FB44 RID: 64324
		public TaskCompletionSource<bool> taskCompletionSource;
	}
}
