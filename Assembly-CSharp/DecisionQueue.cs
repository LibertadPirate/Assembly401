using System;
using System.Collections.Generic;
using EFT;

// Token: 0x020002D3 RID: 723
public class DecisionQueue : GClass429
{
	// Token: 0x170004A0 RID: 1184
	// (get) Token: 0x060014B8 RID: 5304 RVA: 0x00183B56 File Offset: 0x00181D56
	public int Count
	{
		get
		{
			return this.DecisionQueue.Count;
		}
	}

	// Token: 0x060014B9 RID: 5305 RVA: 0x00183B63 File Offset: 0x00181D63
	public DecisionQueue(BotOwner owner) : base(owner)
	{
	}

	// Token: 0x060014BA RID: 5306 RVA: 0x00183B77 File Offset: 0x00181D77
	public void Clear()
	{
		this.DecisionQueue.Clear();
	}

	// Token: 0x060014BB RID: 5307 RVA: 0x00183B84 File Offset: 0x00181D84
	public void Enqueue(GClass537 nextDecision)
	{
		this.DecisionQueue.Enqueue(nextDecision);
	}

	// Token: 0x060014BC RID: 5308 RVA: 0x00183B92 File Offset: 0x00181D92
	public GClass537 Peek()
	{
		return this.DecisionQueue.Peek();
	}

	// Token: 0x060014BD RID: 5309 RVA: 0x00183B9F File Offset: 0x00181D9F
	public GClass537 Dequeue()
	{
		return this.DecisionQueue.Dequeue();
	}

	// Token: 0x060014BE RID: 5310 RVA: 0x00183BAC File Offset: 0x00181DAC
	public bool HaveDeferredDecisions()
	{
		return this.DecisionQueue.Count > 0;
	}

	// Token: 0x04000FBB RID: 4027
	[NonSerialized]
	public Queue<GClass537> DecisionQueue = new Queue<GClass537>();
}
