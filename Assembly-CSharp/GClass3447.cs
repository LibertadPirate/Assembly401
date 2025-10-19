using System;
using System.Collections.Generic;
using EFT.InventoryLogic;
using UnityEngine;

// Token: 0x02001AC9 RID: 6857
public class GClass3447
{
	// Token: 0x1700239C RID: 9116
	// (get) Token: 0x0600D108 RID: 53512 RVA: 0x00201B50 File Offset: 0x001FFD50
	public ETrasactionState State
	{
		get
		{
			return this.EtrasactionState_0;
		}
	}

	// Token: 0x0600D109 RID: 53513 RVA: 0x00201B58 File Offset: 0x001FFD58
	public void Add(GInterface434 command)
	{
		this.Queue_0.Enqueue(command);
	}

	// Token: 0x0600D10A RID: 53514 RVA: 0x00201B66 File Offset: 0x001FFD66
	public void Execute()
	{
		if (this.EtrasactionState_0 == ETrasactionState.NeverExecuted)
		{
			this.EtrasactionState_0 = ETrasactionState.Executing;
			while (ETrasactionState.Executing == this.EtrasactionState_0)
			{
				this.method_1(this.Queue_0.Dequeue());
				if (this.method_0())
				{
					this.EtrasactionState_0 = ETrasactionState.Succed;
				}
			}
		}
	}

	// Token: 0x0600D10B RID: 53515 RVA: 0x00201BA2 File Offset: 0x001FFDA2
	public bool method_0()
	{
		return this.Queue_0.Count == 0 && this.EtrasactionState_0 != ETrasactionState.Failed;
	}

	// Token: 0x0600D10C RID: 53516 RVA: 0x0056A274 File Offset: 0x00568474
	public void method_1(GInterface434 command)
	{
		command.Execute();
		if (command.Result == ECommandResult.Failure)
		{
			Debug.LogWarning(((command != null) ? command.ToString() : null) + " failed");
		}
		if (command.Result == ECommandResult.Success)
		{
			this.Stack_0.Push(command);
			return;
		}
		this.EtrasactionState_0 = ETrasactionState.Failed;
		this.method_2();
	}

	// Token: 0x0600D10D RID: 53517 RVA: 0x00201BBF File Offset: 0x001FFDBF
	public void method_2()
	{
		Debug.LogWarning("transaction rolled back");
		while (this.Stack_0.Count > 0)
		{
			this.Stack_0.Pop().Revert();
		}
	}

	// Token: 0x0400A238 RID: 41528
	[NonSerialized]
	public ETrasactionState EtrasactionState_0;

	// Token: 0x0400A239 RID: 41529
	[NonSerialized]
	public Queue<GInterface434> Queue_0 = new Queue<GInterface434>();

	// Token: 0x0400A23A RID: 41530
	[NonSerialized]
	public Stack<GInterface434> Stack_0 = new Stack<GInterface434>();
}
