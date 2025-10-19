using System;
using System.Runtime.InteropServices;
using GPUInstancer;
using UnityEngine;

// Token: 0x02000C70 RID: 3184
public class GClass1275<T> : GInterface118
{
	// Token: 0x060062C0 RID: 25280 RVA: 0x001B9B30 File Offset: 0x001B7D30
	public GClass1275(GPUInstancerPrefabPrototype prototype, string bufferName, T defaultValue = default(T))
	{
		this.prototype = prototype;
		this.bufferName = bufferName;
		this.defaultValue = defaultValue;
	}

	// Token: 0x060062C1 RID: 25281 RVA: 0x0041585C File Offset: 0x00413A5C
	public void InitializeBufferAndArray(int count, bool setDefaults = true)
	{
		if (count == 0)
		{
			return;
		}
		this.dataArray = new T[count];
		if (setDefaults)
		{
			for (int i = 0; i < count; i++)
			{
				this.dataArray[i] = this.defaultValue;
			}
		}
		if (this.variationBuffer != null)
		{
			this.variationBuffer.Release();
		}
		this.variationBuffer = new ComputeBuffer(count, Marshal.SizeOf(typeof(T)));
	}

	// Token: 0x060062C2 RID: 25282 RVA: 0x004158C8 File Offset: 0x00413AC8
	public void SetArrayAndInitializeBuffer(T[] dataArray)
	{
		if (dataArray != null && dataArray.Length != 0)
		{
			this.dataArray = dataArray;
			if (this.variationBuffer != null)
			{
				this.variationBuffer.Release();
			}
			this.variationBuffer = new ComputeBuffer(dataArray.Length, Marshal.SizeOf(typeof(T)));
			return;
		}
	}

	// Token: 0x060062C3 RID: 25283 RVA: 0x00415914 File Offset: 0x00413B14
	public void SetInstanceData(GPUInstancerPrefab prefabInstance)
	{
		if (prefabInstance.variationDataList != null && this.dataArray != null && prefabInstance.variationDataList.ContainsKey(this.bufferName) && this.dataArray.Length > prefabInstance.gpuInstancerID - 1)
		{
			this.dataArray[prefabInstance.gpuInstancerID - 1] = (T)((object)prefabInstance.variationDataList[this.bufferName]);
		}
	}

	// Token: 0x060062C4 RID: 25284 RVA: 0x001B9B4D File Offset: 0x001B7D4D
	public void SetBufferData(int managedBufferStartIndex, int computeBufferStartIndex, int count)
	{
		if (this.variationBuffer != null && count > 0)
		{
			this.variationBuffer.SetData(this.dataArray, managedBufferStartIndex, computeBufferStartIndex, count);
		}
	}

	// Token: 0x060062C5 RID: 25285 RVA: 0x001B9B6F File Offset: 0x001B7D6F
	public void SetVariation(MaterialPropertyBlock mpb)
	{
		if (this.variationBuffer != null)
		{
			mpb.SetBuffer(this.bufferName, this.variationBuffer);
		}
	}

	// Token: 0x060062C6 RID: 25286 RVA: 0x00415980 File Offset: 0x00413B80
	public void SetNewBufferSize(int newCount)
	{
		if (newCount <= 0)
		{
			return;
		}
		int num = 0;
		if (this.dataArray != null)
		{
			num = this.dataArray.Length;
			if (num < newCount)
			{
				Array.Resize<T>(ref this.dataArray, newCount);
			}
		}
		else
		{
			this.dataArray = new T[newCount];
		}
		if (num < newCount)
		{
			if (this.variationBuffer != null)
			{
				this.variationBuffer.Release();
			}
			this.variationBuffer = new ComputeBuffer(newCount, Marshal.SizeOf(typeof(T)));
			Array.Resize<T>(ref this.dataArray, newCount);
			for (int i = num; i < newCount; i++)
			{
				this.dataArray[i] = this.defaultValue;
			}
			this.variationBuffer.SetData(this.dataArray);
		}
	}

	// Token: 0x060062C7 RID: 25287 RVA: 0x001B9B8B File Offset: 0x001B7D8B
	public GPUInstancerPrefabPrototype GetPrototype()
	{
		return this.prototype;
	}

	// Token: 0x060062C8 RID: 25288 RVA: 0x001B9B93 File Offset: 0x001B7D93
	public string GetBufferName()
	{
		return this.bufferName;
	}

	// Token: 0x060062C9 RID: 25289 RVA: 0x001B9B9B File Offset: 0x001B7D9B
	public void ReleaseBuffer()
	{
		if (this.variationBuffer != null)
		{
			this.variationBuffer.Release();
		}
		this.variationBuffer = null;
		this.dataArray = null;
	}

	// Token: 0x040057F7 RID: 22519
	public GPUInstancerPrefabPrototype prototype;

	// Token: 0x040057F8 RID: 22520
	public string bufferName;

	// Token: 0x040057F9 RID: 22521
	public ComputeBuffer variationBuffer;

	// Token: 0x040057FA RID: 22522
	public T[] dataArray;

	// Token: 0x040057FB RID: 22523
	public T defaultValue;
}
