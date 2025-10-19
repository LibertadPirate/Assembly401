using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x020000E9 RID: 233
public class AICoreAgentClass<T> : GClass32
{
	// Token: 0x0600060E RID: 1550 RVA: 0x0027F4F0 File Offset: 0x0027D6F0
	public AICoreAgentClass(AICoreControllerClass aiCoreController, AICoreStrategyAbstractClass<T> strategy, Dictionary<T, BotNodeAbstractClass> nodesDictionary, GameObject monoBehObject, string name, Func<T, BotNodeAbstractClass> lazyGetter) : base(name)
	{
		this.Func_0 = lazyGetter;
		this.AICoreControllerClass = aiCoreController;
		this.GameObject_0 = monoBehObject;
		this.Bool_2 = (this.GameObject_0 != null);
		this.Dictionary_0 = nodesDictionary;
		this.Gclass309_0 = strategy;
		this.Gclass309_0.Activate(this);
		this.Gclass309_0.OnLayerChangedTo += this.method_6;
		aiCoreController.AddNodeController(this);
	}

	// Token: 0x0600060F RID: 1551 RVA: 0x00179860 File Offset: 0x00177A60
	public void method_5(AICoreActionResultStruct<T, GClass26> obj)
	{
		base.method_2(obj.Action.ToString(), obj.Reason, Time.time);
	}

	// Token: 0x06000610 RID: 1552 RVA: 0x00179885 File Offset: 0x00177A85
	public override string GetCustomData()
	{
		AICoreLayerClass<T> gclass35_ = this.Gclass35_0;
		if (gclass35_ == null)
		{
			return null;
		}
		return gclass35_.GetCustomData();
	}

	// Token: 0x06000611 RID: 1553 RVA: 0x00179898 File Offset: 0x00177A98
	public AICoreActionResultStruct<T, GClass26> LastResult()
	{
		return this.Gstruct8_0;
	}

	// Token: 0x06000612 RID: 1554 RVA: 0x0027F568 File Offset: 0x0027D768
	public override void Update()
	{
		this.method_10();
		AICoreActionResultStruct<T, GClass26>? aicoreActionResultStruct = this.Gclass309_0.Update(this.Gstruct8_0);
		if (aicoreActionResultStruct != null)
		{
			T action = aicoreActionResultStruct.Value.Action;
			BotNodeAbstractClass botNodeAbstractClass;
			if (this.Dictionary_0.TryGetValue(action, out botNodeAbstractClass))
			{
				botNodeAbstractClass.UpdateNodeByMain(this.Gstruct8_0.Data);
			}
			else
			{
				BotNodeAbstractClass botNodeAbstractClass2 = this.Func_0(action);
				if (botNodeAbstractClass2 != null)
				{
					this.Dictionary_0.Add(action, botNodeAbstractClass2);
					botNodeAbstractClass2.UpdateNodeByMain(this.Gstruct8_0.Data);
				}
			}
			this.Gstruct8_0 = aicoreActionResultStruct.Value;
		}
	}

	// Token: 0x06000613 RID: 1555 RVA: 0x001798A0 File Offset: 0x00177AA0
	public override void OnDrawGizmos()
	{
	}

	// Token: 0x06000614 RID: 1556 RVA: 0x001798A2 File Offset: 0x00177AA2
	public string GetActiveNodeName()
	{
		return this.Gstruct8_0.Action.ToString();
	}

	// Token: 0x06000615 RID: 1557 RVA: 0x001798BA File Offset: 0x00177ABA
	public string GetActiveNodeReason()
	{
		return this.Gstruct8_0.Reason;
	}

	// Token: 0x06000616 RID: 1558 RVA: 0x001798C7 File Offset: 0x00177AC7
	public void method_6(AICoreLayerClass<T> obj)
	{
		if (this.Gclass35_0 != null)
		{
			this.method_7(this.Gclass35_0);
		}
		this.Gclass35_0 = obj;
		base.method_3(this.Gclass35_0.Name());
		this.method_8(this.Gclass35_0);
	}

	// Token: 0x06000617 RID: 1559 RVA: 0x00179901 File Offset: 0x00177B01
	public void method_7(AICoreLayerClass<T> lastActiveLayer)
	{
		lastActiveLayer.OnStartCurDecision -= this.method_5;
		lastActiveLayer.OnEndCurDecision -= this.method_9;
	}

	// Token: 0x06000618 RID: 1560 RVA: 0x00179927 File Offset: 0x00177B27
	public void method_8(AICoreLayerClass<T> lastActiveLayer)
	{
		lastActiveLayer.OnStartCurDecision += this.method_5;
		lastActiveLayer.OnEndCurDecision += this.method_9;
	}

	// Token: 0x06000619 RID: 1561 RVA: 0x0017994D File Offset: 0x00177B4D
	public void method_9(AICoreActionEndStruct obj)
	{
		base.method_1(obj.Reason);
	}

	// Token: 0x0600061A RID: 1562 RVA: 0x0017995B File Offset: 0x00177B5B
	public void method_10()
	{
		this.Gclass309_0.ManualUpdate();
	}

	// Token: 0x0600061B RID: 1563 RVA: 0x0027F604 File Offset: 0x0027D804
	public void Dispose()
	{
		this.AICoreControllerClass.RemoveNodeController(this);
		if (this.Gclass35_0 != null)
		{
			this.method_7(this.Gclass35_0);
		}
		if (this.Gclass309_0 != null)
		{
			this.Gclass309_0.OnLayerChangedTo -= this.method_6;
		}
		foreach (KeyValuePair<T, BotNodeAbstractClass> keyValuePair in this.Dictionary_0)
		{
			keyValuePair.Value.Dispose();
		}
	}

	// Token: 0x040005D3 RID: 1491
	[NonSerialized]
	public Dictionary<T, BotNodeAbstractClass> Dictionary_0;

	// Token: 0x040005D4 RID: 1492
	[NonSerialized]
	public AICoreStrategyAbstractClass<T> Gclass309_0;

	// Token: 0x040005D5 RID: 1493
	[NonSerialized]
	public AICoreActionResultStruct<T, GClass26> Gstruct8_0;

	// Token: 0x040005D6 RID: 1494
	[NonSerialized]
	public string String_6;

	// Token: 0x040005D7 RID: 1495
	[NonSerialized]
	public GameObject GameObject_0;

	// Token: 0x040005D8 RID: 1496
	[NonSerialized]
	public bool Bool_2;

	// Token: 0x040005D9 RID: 1497
	[NonSerialized]
	public AICoreLayerClass<T> Gclass35_0;

	// Token: 0x040005DA RID: 1498
	[NonSerialized]
	public AICoreControllerClass AICoreControllerClass;

	// Token: 0x040005DB RID: 1499
	[NonSerialized]
	public Func<T, BotNodeAbstractClass> Func_0;
}
