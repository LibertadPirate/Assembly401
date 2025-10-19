using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading;
using UnityEngine;

// Token: 0x020000F0 RID: 240
public abstract class AICoreStrategyAbstractClass<T>
{
	// Token: 0x1400000B RID: 11
	// (add) Token: 0x06000661 RID: 1633 RVA: 0x0027FA98 File Offset: 0x0027DC98
	// (remove) Token: 0x06000662 RID: 1634 RVA: 0x0027FAD0 File Offset: 0x0027DCD0
	public event Action<AICoreLayerClass<T>> OnLayerChangedTo
	{
		[CompilerGenerated]
		add
		{
			Action<AICoreLayerClass<T>> action = this.Action_0;
			Action<AICoreLayerClass<T>> action2;
			do
			{
				action2 = action;
				Action<AICoreLayerClass<T>> value2 = (Action<AICoreLayerClass<T>>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange<Action<AICoreLayerClass<T>>>(ref this.Action_0, value2, action2);
			}
			while (action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<AICoreLayerClass<T>> action = this.Action_0;
			Action<AICoreLayerClass<T>> action2;
			do
			{
				action2 = action;
				Action<AICoreLayerClass<T>> value2 = (Action<AICoreLayerClass<T>>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange<Action<AICoreLayerClass<T>>>(ref this.Action_0, value2, action2);
			}
			while (action != action2);
		}
	}

	// Token: 0x170001C4 RID: 452
	// (get) Token: 0x06000663 RID: 1635 RVA: 0x00179B92 File Offset: 0x00177D92
	// (set) Token: 0x06000664 RID: 1636 RVA: 0x00179B9A File Offset: 0x00177D9A
	public AICoreLayerClass<T> GClass35_0 { get; set; }

	// Token: 0x06000665 RID: 1637 RVA: 0x0027FB08 File Offset: 0x0027DD08
	public void Activate(GClass32 coreAgent)
	{
		this.Gclass32_0 = coreAgent;
		if (this.Dictionary_0.Count == 0)
		{
			Debug.LogError(string.Format("Blocker error. {0} have NO layers at strategy", this));
		}
		if (this.List_0.Count == 0)
		{
			Debug.LogError(string.Format("Blocker error. {0} have NO ACTIVE layers", this));
		}
		foreach (KeyValuePair<int, AICoreLayerClass<T>> keyValuePair in this.Dictionary_0)
		{
			this.Gclass32_0.AddLayer(keyValuePair.Key, keyValuePair.Value.Name(), keyValuePair.Value.Priority);
		}
		foreach (AICoreLayerClass<T> aicoreLayerClass in this.List_0)
		{
			this.Gclass32_0.ActivateLayer(aicoreLayerClass.Name());
		}
	}

	// Token: 0x06000666 RID: 1638 RVA: 0x0027FC10 File Offset: 0x0027DE10
	public AICoreActionResultStruct<T, GClass26>? Update(AICoreActionResultStruct<T, GClass26> prevResult)
	{
		for (int i = 0; i < this.List_0.Count; i++)
		{
			AICoreLayerClass<T> aicoreLayerClass = this.List_0[i];
			if (aicoreLayerClass.ShallUseNow())
			{
				if (aicoreLayerClass != this.GClass35_0)
				{
					this.GClass35_0 = aicoreLayerClass;
					Action<AICoreLayerClass<T>> action_ = this.Action_0;
					if (action_ != null)
					{
						action_(aicoreLayerClass);
					}
				}
				return aicoreLayerClass.Update(new AICoreActionResultStruct<T, GClass26>?(prevResult));
			}
		}
		return null;
	}

	// Token: 0x06000667 RID: 1639 RVA: 0x00179BA3 File Offset: 0x00177DA3
	public void OnDrawGizmos()
	{
	}

	// Token: 0x06000668 RID: 1640 RVA: 0x00179BA5 File Offset: 0x00177DA5
	public string GetActiveLayerDebug()
	{
		return this.GClass35_0.Name();
	}

	// Token: 0x06000669 RID: 1641 RVA: 0x00179BB2 File Offset: 0x00177DB2
	public virtual void ManualUpdate()
	{
	}

	// Token: 0x0600066A RID: 1642 RVA: 0x00179BB4 File Offset: 0x00177DB4
	public bool method_0(int index, AICoreLayerClass<T> layer, bool activeOnStart)
	{
		if (this.Dictionary_0.ContainsKey(index))
		{
			Debug.LogError("Trying add layer with same id");
			return false;
		}
		this.Dictionary_0.Add(index, layer);
		if (activeOnStart)
		{
			this.method_4(layer);
		}
		return true;
	}

	// Token: 0x0600066B RID: 1643 RVA: 0x0027FC80 File Offset: 0x0027DE80
	public void method_1(int index)
	{
		AICoreLayerClass<T> layer;
		if (this.Dictionary_0.TryGetValue(index, out layer))
		{
			this.method_4(layer);
		}
	}

	// Token: 0x0600066C RID: 1644 RVA: 0x00179BE8 File Offset: 0x00177DE8
	public bool method_2(AICoreLayerClass<T> index)
	{
		return this.List_0.Contains(index);
	}

	// Token: 0x0600066D RID: 1645 RVA: 0x0027FCA4 File Offset: 0x0027DEA4
	public void method_3(int index)
	{
		AICoreLayerClass<T> aicoreLayerClass;
		if (this.Dictionary_0.TryGetValue(index, out aicoreLayerClass))
		{
			this.List_0.Remove(aicoreLayerClass);
			this.Gclass32_0.Deactivate(aicoreLayerClass.Name());
			return;
		}
		Debug.LogError(string.Format("AHave no layer with index:{0}", index));
	}

	// Token: 0x0600066E RID: 1646 RVA: 0x0027FCF8 File Offset: 0x0027DEF8
	public void method_4(AICoreLayerClass<T> layer)
	{
		layer.Activate();
		for (int i = 0; i < this.List_0.Count; i++)
		{
			AICoreLayerClass<T> aicoreLayerClass = this.List_0[i];
			if (layer.Priority > aicoreLayerClass.Priority)
			{
				this.List_0.Insert(i, layer);
				return;
			}
		}
		this.List_0.Add(layer);
	}

	// Token: 0x0600066F RID: 1647 RVA: 0x0027FD58 File Offset: 0x0027DF58
	public bool HaveLayer<TLayer>() where TLayer : AICoreLayerClass<T>
	{
		foreach (KeyValuePair<int, AICoreLayerClass<T>> keyValuePair in this.Dictionary_0)
		{
			if (keyValuePair.Value is TLayer)
			{
				return true;
			}
		}
		return false;
	}

	// Token: 0x06000670 RID: 1648 RVA: 0x0027FDBC File Offset: 0x0027DFBC
	public bool HaveLayer<TLayer>(out TLayer layerTarget) where TLayer : AICoreLayerClass<T>
	{
		foreach (KeyValuePair<int, AICoreLayerClass<T>> keyValuePair in this.Dictionary_0)
		{
			TLayer tlayer = keyValuePair.Value as TLayer;
			if (tlayer != null)
			{
				layerTarget = tlayer;
				return true;
			}
		}
		layerTarget = default(TLayer);
		return false;
	}

	// Token: 0x06000671 RID: 1649 RVA: 0x0027FE38 File Offset: 0x0027E038
	public bool IsLayerActive<TLayer>() where TLayer : AICoreLayerClass<T>
	{
		foreach (KeyValuePair<int, AICoreLayerClass<T>> keyValuePair in this.Dictionary_0)
		{
			AICoreLayerClass<T> value = keyValuePair.Value;
			if (value is TLayer && value.IsActive)
			{
				return true;
			}
		}
		return false;
	}

	// Token: 0x06000672 RID: 1650 RVA: 0x0027FEA4 File Offset: 0x0027E0A4
	public virtual void Dispose()
	{
		foreach (KeyValuePair<int, AICoreLayerClass<T>> keyValuePair in this.Dictionary_0)
		{
			keyValuePair.Value.Dispose();
		}
		this.Dictionary_0.Clear();
	}

	// Token: 0x06000673 RID: 1651 RVA: 0x00179BF6 File Offset: 0x00177DF6
	public AICoreStrategyAbstractClass()
	{
	}

	// Token: 0x040005F4 RID: 1524
	[NonSerialized]
	public Dictionary<int, AICoreLayerClass<T>> Dictionary_0 = new Dictionary<int, AICoreLayerClass<T>>();

	// Token: 0x040005F5 RID: 1525
	[NonSerialized]
	public List<AICoreLayerClass<T>> List_0 = new List<AICoreLayerClass<T>>();

	// Token: 0x040005F6 RID: 1526
	[NonSerialized]
	public GClass32 Gclass32_0;

	// Token: 0x040005F7 RID: 1527
	[CompilerGenerated]
	[NonSerialized]
	public Action<AICoreLayerClass<T>> Action_0;

	// Token: 0x040005F8 RID: 1528
	[CompilerGenerated]
	[NonSerialized]
	public AICoreLayerClass<T> Gclass35_0;
}
