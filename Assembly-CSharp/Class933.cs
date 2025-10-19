using System;
using System.Collections.Generic;
using System.Threading;

// Token: 0x02000DFA RID: 3578
public abstract class Class933
{
	// Token: 0x17000F82 RID: 3970
	// (get) Token: 0x06006EDA RID: 28378 RVA: 0x001C1F1A File Offset: 0x001C011A
	public int PacketsInQueue
	{
		get
		{
			return this.Queue_0.Count;
		}
	}

	// Token: 0x06006EDB RID: 28379 RVA: 0x001C1F27 File Offset: 0x001C0127
	public Class933(GClass1477 peer)
	{
		this.Gclass1477_0 = peer;
		this.Queue_0 = new Queue<Class941>(64);
	}

	// Token: 0x06006EDC RID: 28380 RVA: 0x00444E24 File Offset: 0x00443024
	public void AddToQueue(Class941 packet)
	{
		Queue<Class941> queue_ = this.Queue_0;
		lock (queue_)
		{
			this.Queue_0.Enqueue(packet);
		}
		this.method_0();
	}

	// Token: 0x06006EDD RID: 28381 RVA: 0x001C1F43 File Offset: 0x001C0143
	public void method_0()
	{
		if (Interlocked.CompareExchange(ref this.Int_0, 1, 0) == 0)
		{
			this.Gclass1477_0.method_7(this);
		}
	}

	// Token: 0x06006EDE RID: 28382 RVA: 0x001C1F60 File Offset: 0x001C0160
	public bool SendAndCheckQueue()
	{
		bool flag = this.vmethod_0();
		if (!flag)
		{
			Interlocked.Exchange(ref this.Int_0, 0);
		}
		return flag;
	}

	// Token: 0x06006EDF RID: 28383
	public abstract bool vmethod_0();

	// Token: 0x06006EE0 RID: 28384
	public abstract bool ProcessPacket(Class941 packet);

	// Token: 0x040060D3 RID: 24787
	[NonSerialized]
	public GClass1477 Gclass1477_0;

	// Token: 0x040060D4 RID: 24788
	[NonSerialized]
	public Queue<Class941> Queue_0;

	// Token: 0x040060D5 RID: 24789
	[NonSerialized]
	public int Int_0;
}
