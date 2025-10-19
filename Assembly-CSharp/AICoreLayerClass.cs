using System;
using System.Runtime.CompilerServices;
using System.Threading;

// Token: 0x020000ED RID: 237
public abstract class AICoreLayerClass<T>
{
	// Token: 0x14000009 RID: 9
	// (add) Token: 0x06000646 RID: 1606 RVA: 0x0027F91C File Offset: 0x0027DB1C
	// (remove) Token: 0x06000647 RID: 1607 RVA: 0x0027F954 File Offset: 0x0027DB54
	public event Action<AICoreActionEndStruct> OnEndCurDecision
	{
		[CompilerGenerated]
		add
		{
			Action<AICoreActionEndStruct> action = this.Action_0;
			Action<AICoreActionEndStruct> action2;
			do
			{
				action2 = action;
				Action<AICoreActionEndStruct> value2 = (Action<AICoreActionEndStruct>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange<Action<AICoreActionEndStruct>>(ref this.Action_0, value2, action2);
			}
			while (action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<AICoreActionEndStruct> action = this.Action_0;
			Action<AICoreActionEndStruct> action2;
			do
			{
				action2 = action;
				Action<AICoreActionEndStruct> value2 = (Action<AICoreActionEndStruct>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange<Action<AICoreActionEndStruct>>(ref this.Action_0, value2, action2);
			}
			while (action != action2);
		}
	}

	// Token: 0x1400000A RID: 10
	// (add) Token: 0x06000648 RID: 1608 RVA: 0x0027F98C File Offset: 0x0027DB8C
	// (remove) Token: 0x06000649 RID: 1609 RVA: 0x0027F9C4 File Offset: 0x0027DBC4
	public event Action<AICoreActionResultStruct<T, GClass26>> OnStartCurDecision
	{
		[CompilerGenerated]
		add
		{
			Action<AICoreActionResultStruct<T, GClass26>> action = this.Action_1;
			Action<AICoreActionResultStruct<T, GClass26>> action2;
			do
			{
				action2 = action;
				Action<AICoreActionResultStruct<T, GClass26>> value2 = (Action<AICoreActionResultStruct<T, GClass26>>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange<Action<AICoreActionResultStruct<T, GClass26>>>(ref this.Action_1, value2, action2);
			}
			while (action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<AICoreActionResultStruct<T, GClass26>> action = this.Action_1;
			Action<AICoreActionResultStruct<T, GClass26>> action2;
			do
			{
				action2 = action;
				Action<AICoreActionResultStruct<T, GClass26>> value2 = (Action<AICoreActionResultStruct<T, GClass26>>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange<Action<AICoreActionResultStruct<T, GClass26>>>(ref this.Action_1, value2, action2);
			}
			while (action != action2);
		}
	}

	// Token: 0x170001C2 RID: 450
	// (get) Token: 0x0600064A RID: 1610
	public abstract int Priority { get; }

	// Token: 0x170001C3 RID: 451
	// (get) Token: 0x0600064B RID: 1611 RVA: 0x00179B32 File Offset: 0x00177D32
	// (set) Token: 0x0600064C RID: 1612 RVA: 0x00179B3A File Offset: 0x00177D3A
	public bool IsActive { get; set; }

	// Token: 0x0600064D RID: 1613
	public abstract AICoreActionResultStruct<T, GClass26> GetDecision();

	// Token: 0x0600064E RID: 1614
	public abstract AICoreActionEndStruct ShallEndCurrentDecision(AICoreActionResultStruct<T, GClass26> curDecision);

	// Token: 0x0600064F RID: 1615
	public abstract bool ShallUseNow();

	// Token: 0x06000650 RID: 1616 RVA: 0x00179B43 File Offset: 0x00177D43
	public virtual string GetCustomData()
	{
		return "";
	}

	// Token: 0x06000651 RID: 1617 RVA: 0x0027F9FC File Offset: 0x0027DBFC
	public AICoreActionResultStruct<T, GClass26>? Update(AICoreActionResultStruct<T, GClass26>? prevDecision)
	{
		if (prevDecision == null)
		{
			prevDecision = new AICoreActionResultStruct<T, GClass26>?(this.GetDecision());
			return new AICoreActionResultStruct<T, GClass26>?(prevDecision.Value);
		}
		this.ManualUpdate();
		AICoreActionEndStruct aicoreActionEndStruct = this.ShallEndCurrentDecision(prevDecision.Value);
		if (aicoreActionEndStruct.Value)
		{
			Action<AICoreActionEndStruct> action_ = this.Action_0;
			if (action_ != null)
			{
				action_(aicoreActionEndStruct);
			}
			AICoreActionResultStruct<T, GClass26> decision = this.GetDecision();
			this.DecisionChanged(prevDecision, decision);
			prevDecision = new AICoreActionResultStruct<T, GClass26>?(decision);
			Action<AICoreActionResultStruct<T, GClass26>> action_2 = this.Action_1;
			if (action_2 != null)
			{
				action_2(prevDecision.Value);
			}
			return new AICoreActionResultStruct<T, GClass26>?(prevDecision.Value);
		}
		return prevDecision;
	}

	// Token: 0x06000652 RID: 1618 RVA: 0x00179B4A File Offset: 0x00177D4A
	public virtual void DecisionChanged(AICoreActionResultStruct<T, GClass26>? prevDecision, AICoreActionResultStruct<T, GClass26> nextDecision)
	{
	}

	// Token: 0x06000653 RID: 1619 RVA: 0x00179B4C File Offset: 0x00177D4C
	public void Activate()
	{
		this.IsActive = true;
		this.OnActivate();
	}

	// Token: 0x06000654 RID: 1620 RVA: 0x00179B5B File Offset: 0x00177D5B
	public virtual void OnActivate()
	{
	}

	// Token: 0x06000655 RID: 1621 RVA: 0x00179B5D File Offset: 0x00177D5D
	public virtual void OnDrawGizmos()
	{
	}

	// Token: 0x06000656 RID: 1622
	public abstract string Name();

	// Token: 0x06000657 RID: 1623 RVA: 0x00179B5F File Offset: 0x00177D5F
	public virtual void ManualUpdate()
	{
	}

	// Token: 0x06000658 RID: 1624 RVA: 0x00179B61 File Offset: 0x00177D61
	public virtual void Dispose()
	{
	}

	// Token: 0x06000659 RID: 1625 RVA: 0x00179B63 File Offset: 0x00177D63
	public AICoreLayerClass()
	{
	}

	// Token: 0x040005F1 RID: 1521
	[CompilerGenerated]
	[NonSerialized]
	public Action<AICoreActionEndStruct> Action_0;

	// Token: 0x040005F2 RID: 1522
	[CompilerGenerated]
	[NonSerialized]
	public Action<AICoreActionResultStruct<T, GClass26>> Action_1;

	// Token: 0x040005F3 RID: 1523
	[CompilerGenerated]
	[NonSerialized]
	public bool Bool_0;
}
