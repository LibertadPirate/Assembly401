using System;
using System.Collections.Generic;
using System.Threading;
using AmplifyMotion;
using UnityEngine;

// Token: 0x020021C7 RID: 8647
public class Class3642
{
	// Token: 0x06010C6A RID: 68714 RVA: 0x0063E1D8 File Offset: 0x0063C3D8
	public void method_0(int threadCount, bool systemThreadPool)
	{
		if (systemThreadPool)
		{
			this.Bool_0 = true;
			return;
		}
		try
		{
			this.Int_1 = threadCount;
			this.Queue_0 = new Queue<MotionState>[this.Int_1];
			this.Object_0 = new object[this.Int_1];
			this.Thread_0 = new Thread[this.Int_1];
			this.ManualResetEvent_0 = new ManualResetEvent(false);
			this.AutoResetEvent_0 = new AutoResetEvent[this.Int_1];
			this.Object_1 = new object();
			this.Int_2 = 0;
			for (int i = 0; i < this.Int_1; i++)
			{
				this.Queue_0[i] = new Queue<MotionState>(1024);
				this.Object_0[i] = new object();
				this.AutoResetEvent_0[i] = new AutoResetEvent(false);
				this.Thread_0[i] = new Thread(new ParameterizedThreadStart(Class3642.smethod_1));
				this.Thread_0[i].Start(new KeyValuePair<object, int>(this, i));
			}
		}
		catch (Exception ex)
		{
			Debug.LogWarning("[AmplifyMotion] Non-critical error while initializing WorkerThreads. Falling back to using System.Threading.ThreadPool().\n" + ex.Message);
			this.Bool_0 = true;
		}
	}

	// Token: 0x06010C6B RID: 68715 RVA: 0x0063E2FC File Offset: 0x0063C4FC
	public void method_1()
	{
		if (!this.Bool_0)
		{
			this.ManualResetEvent_0.Set();
			for (int i = 0; i < this.Int_1; i++)
			{
				if (this.Thread_0[i].IsAlive)
				{
					this.AutoResetEvent_0[i].Set();
					this.Thread_0[i].Join();
					this.Thread_0[i] = null;
				}
				object obj = this.Object_0[i];
				lock (obj)
				{
					while (this.Queue_0[i].Count > 0)
					{
						this.Queue_0[i].Dequeue().vmethod_2();
					}
				}
			}
			this.Queue_0 = null;
			this.Object_0 = null;
			this.Int_1 = 0;
			this.Thread_0 = null;
			this.ManualResetEvent_0 = null;
			this.AutoResetEvent_0 = null;
			this.Object_1 = null;
			this.Int_2 = 0;
		}
	}

	// Token: 0x06010C6C RID: 68716 RVA: 0x0063E3F4 File Offset: 0x0063C5F4
	public void method_2(MotionState state)
	{
		if (!this.Bool_0)
		{
			object obj = this.Object_0[this.Int_2];
			lock (obj)
			{
				this.Queue_0[this.Int_2].Enqueue(state);
			}
			this.AutoResetEvent_0[this.Int_2].Set();
			this.Int_2++;
			if (this.Int_2 >= this.Int_1)
			{
				this.Int_2 = 0;
				return;
			}
		}
		else
		{
			ThreadPool.QueueUserWorkItem(new WaitCallback(Class3642.smethod_0), state);
		}
	}

	// Token: 0x06010C6D RID: 68717 RVA: 0x0022E724 File Offset: 0x0022C924
	public static void smethod_0(object obj)
	{
		((MotionState)obj).vmethod_2();
	}

	// Token: 0x06010C6E RID: 68718 RVA: 0x0063E49C File Offset: 0x0063C69C
	public static void smethod_1(object obj)
	{
		KeyValuePair<object, int> keyValuePair = (KeyValuePair<object, int>)obj;
		Class3642 @class = (Class3642)keyValuePair.Key;
		int value = keyValuePair.Value;
		for (;;)
		{
			try
			{
				@class.AutoResetEvent_0[value].WaitOne();
				if (@class.ManualResetEvent_0.WaitOne(0))
				{
					break;
				}
				for (;;)
				{
					MotionState motionState = null;
					object obj2 = @class.Object_0[value];
					lock (obj2)
					{
						if (@class.Queue_0[value].Count > 0)
						{
							motionState = @class.Queue_0[value].Dequeue();
						}
					}
					if (motionState == null)
					{
						break;
					}
					motionState.vmethod_2();
				}
			}
			catch (Exception ex)
			{
				if (ex.GetType() != typeof(ThreadAbortException))
				{
					Debug.LogWarning(ex);
				}
			}
		}
	}

	// Token: 0x0400CDD5 RID: 52693
	[NonSerialized]
	public const int Int_0 = 1024;

	// Token: 0x0400CDD6 RID: 52694
	[NonSerialized]
	public Queue<MotionState>[] Queue_0;

	// Token: 0x0400CDD7 RID: 52695
	[NonSerialized]
	public object[] Object_0;

	// Token: 0x0400CDD8 RID: 52696
	[NonSerialized]
	public int Int_1;

	// Token: 0x0400CDD9 RID: 52697
	[NonSerialized]
	public ManualResetEvent ManualResetEvent_0;

	// Token: 0x0400CDDA RID: 52698
	[NonSerialized]
	public AutoResetEvent[] AutoResetEvent_0;

	// Token: 0x0400CDDB RID: 52699
	[NonSerialized]
	public Thread[] Thread_0;

	// Token: 0x0400CDDC RID: 52700
	[NonSerialized]
	public bool Bool_0;

	// Token: 0x0400CDDD RID: 52701
	[NonSerialized]
	public object Object_1;

	// Token: 0x0400CDDE RID: 52702
	[NonSerialized]
	public int Int_2;
}
