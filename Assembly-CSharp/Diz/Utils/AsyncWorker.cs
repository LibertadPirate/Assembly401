using System;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using UnityEngine;

namespace Diz.Utils
{
	// Token: 0x02000E74 RID: 3700
	public class AsyncWorker : MonoBehaviour
	{
		// Token: 0x17000FF4 RID: 4084
		// (get) Token: 0x06007275 RID: 29301 RVA: 0x001C4CF2 File Offset: 0x001C2EF2
		public static GClass1516 GClass1516_0 { get; } = new GClass1516();

		// Token: 0x06007276 RID: 29302 RVA: 0x001C4CF9 File Offset: 0x001C2EF9
		public void Start()
		{
			AsyncWorker.GClass1516_0.CreateThread();
		}

		// Token: 0x06007277 RID: 29303 RVA: 0x001C4D05 File Offset: 0x001C2F05
		public void Update()
		{
			AsyncWorker.GClass1516_0.CheckForFinishedTasks();
		}

		// Token: 0x06007278 RID: 29304 RVA: 0x001C4D11 File Offset: 0x001C2F11
		public void FixedUpdate()
		{
			AsyncWorker.GClass1516_0.CheckForFinishedTasks();
		}

		// Token: 0x06007279 RID: 29305 RVA: 0x001C4D1D File Offset: 0x001C2F1D
		public void OnDestroy()
		{
			AsyncWorker.GClass1516_0.Kill();
		}

		// Token: 0x0600727A RID: 29306 RVA: 0x001C4D29 File Offset: 0x001C2F29
		public static void RunInMainTread(Action action)
		{
			AsyncWorker.GClass1516_0.RunInMainTread(action);
		}

		// Token: 0x0600727B RID: 29307 RVA: 0x001C4D36 File Offset: 0x001C2F36
		public static bool IsStopped()
		{
			return AsyncWorker.GClass1516_0 == null || AsyncWorker.GClass1516_0.ShouldStop;
		}

		// Token: 0x0600727C RID: 29308 RVA: 0x0045014C File Offset: 0x0044E34C
		public static Task RunOnBackgroundThread(Action function)
		{
			AsyncWorker.Class1011 @class = new AsyncWorker.Class1011();
			@class.function = function;
			@class.completionSource = new TaskCompletionSource<object>();
			if (AsyncWorker.IsStopped())
			{
				@class.function();
				@class.completionSource.SetResult(true);
				return @class.completionSource.Task;
			}
			AsyncWorker.GClass1516_0.AddTask(new Func<Action>(@class.method_0));
			return @class.completionSource.Task;
		}

		// Token: 0x0600727D RID: 29309 RVA: 0x004501C4 File Offset: 0x0044E3C4
		public static Task<TResult> RunOnBackgroundThread<TResult>(Func<TResult> function)
		{
			AsyncWorker.Class1008<TResult> @class = new AsyncWorker.Class1008<TResult>();
			@class.function = function;
			@class.completionSource = new TaskCompletionSource<TResult>();
			if (AsyncWorker.IsStopped())
			{
				TResult result = @class.function();
				@class.completionSource.SetResult(result);
				return @class.completionSource.Task;
			}
			AsyncWorker.GClass1516_0.AddTask(new Func<Action>(@class.method_0));
			return @class.completionSource.Task;
		}

		// Token: 0x0600727E RID: 29310 RVA: 0x001C4D4B File Offset: 0x001C2F4B
		public static bool CheckIsMainThread()
		{
			return Thread.CurrentThread.ManagedThreadId == AsyncWorker.GClass1516_0.MainThreadId;
		}

		// Token: 0x04006365 RID: 25445
		[CompilerGenerated]
		private static readonly GClass1516 gclass1516_0;

		// Token: 0x02002832 RID: 10290
		[CompilerGenerated]
		public class Class1008<T>
		{
			// Token: 0x06011F46 RID: 73542 RVA: 0x00677640 File Offset: 0x00675840
			public Action method_0()
			{
				Action result;
				try
				{
					result = new Action(new AsyncWorker.Class1009<T>
					{
						class1008_0 = this,
						result = this.function()
					}.method_0);
				}
				catch (Exception ex)
				{
					AsyncWorker.Class1010<T> @class = new AsyncWorker.Class1010<T>();
					@class.class1008_0 = this;
					Exception e = ex;
					@class.e = e;
					result = new Action(@class.method_0);
				}
				return result;
			}

			// Token: 0x0400E789 RID: 59273
			public Func<T> function;

			// Token: 0x0400E78A RID: 59274
			public TaskCompletionSource<T> completionSource;
		}

		// Token: 0x02002833 RID: 10291
		[CompilerGenerated]
		public class Class1009<T>
		{
			// Token: 0x06011F48 RID: 73544 RVA: 0x0023B253 File Offset: 0x00239453
			public void method_0()
			{
				this.class1008_0.completionSource.SetResult(this.result);
			}

			// Token: 0x0400E78B RID: 59275
			public T result;

			// Token: 0x0400E78C RID: 59276
			public AsyncWorker.Class1008<T> class1008_0;
		}

		// Token: 0x02002834 RID: 10292
		[CompilerGenerated]
		public class Class1010<T>
		{
			// Token: 0x06011F4A RID: 73546 RVA: 0x0023B273 File Offset: 0x00239473
			public void method_0()
			{
				this.class1008_0.completionSource.SetException(this.e);
			}

			// Token: 0x0400E78D RID: 59277
			public Exception e;

			// Token: 0x0400E78E RID: 59278
			public AsyncWorker.Class1008<T> class1008_0;
		}

		// Token: 0x02002835 RID: 10293
		[CompilerGenerated]
		public class Class1011
		{
			// Token: 0x06011F4C RID: 73548 RVA: 0x006776B0 File Offset: 0x006758B0
			public Action method_0()
			{
				Action action2;
				try
				{
					this.function();
					Action action;
					if ((action = this.action_0) == null)
					{
						action2 = (this.action_0 = new Action(this.method_1));
						action = action2;
					}
					action2 = action;
				}
				catch (Exception ex)
				{
					AsyncWorker.Class1012 @class = new AsyncWorker.Class1012();
					@class.class1011_0 = this;
					Exception e = ex;
					@class.e = e;
					action2 = new Action(@class.method_0);
				}
				return action2;
			}

			// Token: 0x06011F4D RID: 73549 RVA: 0x0023B293 File Offset: 0x00239493
			public void method_1()
			{
				this.completionSource.SetResult(true);
			}

			// Token: 0x0400E78F RID: 59279
			public Action function;

			// Token: 0x0400E790 RID: 59280
			public TaskCompletionSource<object> completionSource;

			// Token: 0x0400E791 RID: 59281
			public Action action_0;
		}

		// Token: 0x02002836 RID: 10294
		[CompilerGenerated]
		public class Class1012
		{
			// Token: 0x06011F4F RID: 73551 RVA: 0x0023B2AE File Offset: 0x002394AE
			public void method_0()
			{
				this.class1011_0.completionSource.SetException(this.e);
			}

			// Token: 0x0400E792 RID: 59282
			public Exception e;

			// Token: 0x0400E793 RID: 59283
			public AsyncWorker.Class1011 class1011_0;
		}
	}
}
