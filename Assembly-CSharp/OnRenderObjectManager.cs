using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x020008C9 RID: 2249
[ExecuteInEditMode]
public class OnRenderObjectManager : MonoBehaviour
{
	// Token: 0x060048EB RID: 18667 RVA: 0x001A8536 File Offset: 0x001A6736
	public void Start()
	{
		this.list_0 = new List<OnRenderObjectConnector>();
		OnRenderObjectConnector.OnRenderObjectConnectorAdd += this.method_0;
		OnRenderObjectConnector.OnRenderObjectConnectorRemove += this.method_1;
		this.method_2();
	}

	// Token: 0x060048EC RID: 18668 RVA: 0x001A856B File Offset: 0x001A676B
	public void OnDestroy()
	{
		this.list_0.Clear();
		OnRenderObjectConnector.OnRenderObjectConnectorAdd -= this.method_0;
		OnRenderObjectConnector.OnRenderObjectConnectorRemove -= this.method_1;
	}

	// Token: 0x060048ED RID: 18669 RVA: 0x0039C684 File Offset: 0x0039A884
	public void OnRenderObject()
	{
		Camera current = Camera.current;
		if (!current)
		{
			return;
		}
		CameraClass instance = CameraClass.Instance;
		if (!(current == instance.Camera) && !(current == instance.OpticCameraManager.Camera))
		{
			return;
		}
		for (int i = 0; i < this.list_0.Count; i++)
		{
			this.list_0[i].ManualOnRenderObject(current);
		}
	}

	// Token: 0x060048EE RID: 18670 RVA: 0x001A859A File Offset: 0x001A679A
	public void method_0(OnRenderObjectConnector connector)
	{
		if (!this.list_0.Contains(connector))
		{
			this.list_0.Add(connector);
		}
	}

	// Token: 0x060048EF RID: 18671 RVA: 0x001A85B6 File Offset: 0x001A67B6
	public void method_1(OnRenderObjectConnector connector)
	{
		if (this.list_0.Contains(connector))
		{
			this.list_0.Remove(connector);
		}
	}

	// Token: 0x060048F0 RID: 18672 RVA: 0x0039C6F4 File Offset: 0x0039A8F4
	public void method_2()
	{
		OnRenderObjectConnector[] array = UnityEngine.Object.FindObjectsOfType<OnRenderObjectConnector>();
		for (int i = 0; i < array.Length; i++)
		{
			this.method_0(array[i]);
		}
	}

	// Token: 0x04003E82 RID: 16002
	private List<OnRenderObjectConnector> list_0 = new List<OnRenderObjectConnector>();
}
