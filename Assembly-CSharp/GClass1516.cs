using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading;
using UnityEngine;

// Token: 0x02000E75 RID: 3701
public class GClass1516
{
	// Token: 0x06007281 RID: 29313 RVA: 0x001C4D77 File Offset: 0x001C2F77
	public GClass1516()
	{
		this.MainThreadId = Thread.CurrentThread.ManagedThreadId;
	}

	// Token: 0x17000FF5 RID: 4085
	// (get) Token: 0x06007282 RID: 29314 RVA: 0x001C4DB2 File Offset: 0x001C2FB2
	public bool ShouldStop
	{
		get
		{
			return this.Bool_0;
		}
	}

	// Token: 0x17000FF6 RID: 4086
	// (get) Token: 0x06007283 RID: 29315 RVA: 0x001C4DBC File Offset: 0x001C2FBC
	public int MainThreadId { get; }

	// Token: 0x06007284 RID: 29316 RVA: 0x00450238 File Offset: 0x0044E438
	public void AddTask(Func<Action> task)
	{
		if (Thread.CurrentThread.ManagedThreadId == this.MainThreadId)
		{
			Queue<Func<Action>> queue_ = this.Queue_0;
			lock (queue_)
			{
				this.Queue_0.Enqueue(task);
			}
			EventWaitHandle eventWaitHandle_ = this.EventWaitHandle_0;
			lock (eventWaitHandle_)
			{
				this.EventWaitHandle_0.Set();
				return;
			}
		}
		this.method_0(task);
	}

	// Token: 0x06007285 RID: 29317 RVA: 0x004502CC File Offset: 0x0044E4CC
	public void CreateThread()
	{
		this.Bool_0 = false;
		this.Thread_0 = new Thread(new ThreadStart(this.method_1));
		this.Thread_0.Name = "AWorker Thread 1";
		this.Thread_0.Start();
		this.Thread_1 = new Thread(new ThreadStart(this.method_1));
		this.Thread_1.Name = "AWorker Thread 2";
		this.Thread_1.Start();
	}

	// Token: 0x06007286 RID: 29318 RVA: 0x00450348 File Offset: 0x0044E548
	public void RunInMainTread(Action action)
	{
		if (Thread.CurrentThread.ManagedThreadId == this.MainThreadId)
		{
			action();
			return;
		}
		Queue<Action> queue_ = this.Queue_1;
		lock (queue_)
		{
			this.Queue_1.Enqueue(action);
		}
	}

	// Token: 0x06007287 RID: 29319 RVA: 0x004503A8 File Offset: 0x0044E5A8
	public void CheckForFinishedTasks()
	{
		for (;;)
		{
			Queue<Action> queue_ = this.Queue_1;
			Action action;
			lock (queue_)
			{
				if (this.Queue_1.Count <= 0)
				{
					break;
				}
				action = this.Queue_1.Dequeue();
			}
			action();
		}
	}

	// Token: 0x06007288 RID: 29320 RVA: 0x001C4DC4 File Offset: 0x001C2FC4
	public void Kill()
	{
		if (this.Bool_0)
		{
			return;
		}
		this.Bool_0 = true;
		this.Thread_0.Abort();
		this.Thread_0 = null;
		this.Thread_1.Abort();
		this.Thread_1 = null;
	}

	// Token: 0x06007289 RID: 29321 RVA: 0x00450408 File Offset: 0x0044E608
	public void method_0(Func<Action> task)
	{
		Action action = null;
		try
		{
			action = task();
		}
		catch (Exception exception)
		{
			Debug.LogException(exception);
		}
		if (action == null)
		{
			Debug.LogError("Async operation without completion callback");
			return;
		}
		Queue<Action> queue_ = this.Queue_1;
		lock (queue_)
		{
			this.Queue_1.Enqueue(action);
		}
	}

	// Token: 0x0600728A RID: 29322 RVA: 0x0045047C File Offset: 0x0044E67C
	public void method_1()
	{
		GClass1516.Struct262 @struct;
		@struct.asyncVoidMethodBuilder_0 = AsyncVoidMethodBuilder.Create();
		@struct.gclass1516_0 = this;
		@struct.int_0 = -1;
		@struct.asyncVoidMethodBuilder_0.Start<GClass1516.Struct262>(ref @struct);
	}

	// Token: 0x04006366 RID: 25446
	[NonSerialized]
	public volatile bool Bool_0;

	// Token: 0x04006367 RID: 25447
	[NonSerialized]
	public Thread Thread_0;

	// Token: 0x04006368 RID: 25448
	[NonSerialized]
	public Thread Thread_1;

	// Token: 0x04006369 RID: 25449
	[NonSerialized]
	public EventWaitHandle EventWaitHandle_0 = new EventWaitHandle(false, EventResetMode.AutoReset);

	// Token: 0x0400636A RID: 25450
	[NonSerialized]
	public Queue<Func<Action>> Queue_0 = new Queue<Func<Action>>();

	// Token: 0x0400636B RID: 25451
	[NonSerialized]
	public Queue<Action> Queue_1 = new Queue<Action>();

	// Token: 0x0400636C RID: 25452
	[CompilerGenerated]
	[NonSerialized]
	public int Int_0;
}
