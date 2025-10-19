using System;
using System.Collections;
using System.Collections.Generic;
using EFT;
using UnityEngine;

// Token: 0x02000B16 RID: 2838
public class GClass1182 : GInterface93, IDisposable
{
	// Token: 0x06005A16 RID: 23062 RVA: 0x001B44A4 File Offset: 0x001B26A4
	public GClass1182(Transform listenerTransform, int maxUpdatePerFrame = 10, float cullDistanceOffset = 25f)
	{
		this.Transform_0 = listenerTransform;
		this.Float_0 = cullDistanceOffset * cullDistanceOffset;
		this.Int_0 = maxUpdatePerFrame;
	}

	// Token: 0x06005A17 RID: 23063 RVA: 0x001B44CE File Offset: 0x001B26CE
	public void Register(GInterface94 cullingObject)
	{
		if (this.List_0.Contains(cullingObject))
		{
			Debug.LogWarning("Object cullingObject already registered!");
			return;
		}
		this.List_0.Add(cullingObject);
		if (!this.Bool_0)
		{
			this.method_0();
		}
	}

	// Token: 0x06005A18 RID: 23064 RVA: 0x001B4503 File Offset: 0x001B2703
	public void Unregister(GInterface94 cullingObject)
	{
		this.List_0.Remove(cullingObject);
	}

	// Token: 0x06005A19 RID: 23065 RVA: 0x003EE0B0 File Offset: 0x003EC2B0
	public void method_0()
	{
		StaticManager instance = StaticManager.Instance;
		if (instance == null)
		{
			Debug.LogError("Can't start work coroutine, StaticManager is null!");
			return;
		}
		this.Bool_0 = true;
		instance.TryStopCoroutine(ref this.Coroutine_0);
		this.Coroutine_0 = instance.StartCoroutine(this.method_1());
	}

	// Token: 0x06005A1A RID: 23066 RVA: 0x001B4512 File Offset: 0x001B2712
	public IEnumerator method_1()
	{
		GClass1182.Class812 @class = new GClass1182.Class812(0);
		@class.gclass1182_0 = this;
		return @class;
	}

	// Token: 0x06005A1B RID: 23067 RVA: 0x003EE0FC File Offset: 0x003EC2FC
	public void method_2()
	{
		this.Bool_0 = false;
		StaticManager instance = StaticManager.Instance;
		if (instance == null)
		{
			return;
		}
		instance.TryStopCoroutine(ref this.Coroutine_0);
	}

	// Token: 0x06005A1C RID: 23068 RVA: 0x001B4521 File Offset: 0x001B2721
	public void Dispose()
	{
		this.method_2();
	}

	// Token: 0x04004FDD RID: 20445
	[NonSerialized]
	public int Int_0;

	// Token: 0x04004FDE RID: 20446
	[NonSerialized]
	public float Float_0;

	// Token: 0x04004FDF RID: 20447
	[NonSerialized]
	public Transform Transform_0;

	// Token: 0x04004FE0 RID: 20448
	[NonSerialized]
	public List<GInterface94> List_0 = new List<GInterface94>();

	// Token: 0x04004FE1 RID: 20449
	[NonSerialized]
	public Coroutine Coroutine_0;

	// Token: 0x04004FE2 RID: 20450
	[NonSerialized]
	public bool Bool_0;
}
