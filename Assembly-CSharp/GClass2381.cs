using System;
using Unity.Collections;
using UnityEngine;
using UnityEngine.Rendering;

// Token: 0x02001300 RID: 4864
public class GClass2381 : IDisposable
{
	// Token: 0x1700173A RID: 5946
	// (get) Token: 0x06009C7D RID: 40061 RVA: 0x001DFC31 File Offset: 0x001DDE31
	public SphericalHarmonicsL2 CurrentSH
	{
		get
		{
			return this.SphericalHarmonicsL2_0;
		}
	}

	// Token: 0x06009C7E RID: 40062 RVA: 0x004D69F4 File Offset: 0x004D4BF4
	public bool SetData(SphericalHarmonicsL2 sh)
	{
		if (sh == this.SphericalHarmonicsL2_0)
		{
			return false;
		}
		this.SphericalHarmonicsL2_0 = sh;
		NativeArray<Vector4> data = new NativeArray<Vector4>(7, Allocator.Temp, NativeArrayOptions.ClearMemory);
		data[6] = new Vector4(sh[0, 8], sh[1, 8], sh[2, 8], 1f);
		for (int i = 0; i < 3; i++)
		{
			data[i] = new Vector4(sh[i, 3], sh[i, 1], sh[i, 2], sh[i, 0] - sh[i, 6]);
			data[i + 3] = new Vector4(sh[i, 4], sh[i, 5], sh[i, 6] * 3f, sh[i, 7]);
		}
		this.ComputeBuffer_0.SetData<Vector4>(data);
		return true;
	}

	// Token: 0x06009C7F RID: 40063 RVA: 0x001DFC39 File Offset: 0x001DDE39
	public void Dispose()
	{
		ComputeBuffer computeBuffer_ = this.ComputeBuffer_0;
		if (computeBuffer_ == null)
		{
			return;
		}
		computeBuffer_.Dispose();
	}

	// Token: 0x06009C80 RID: 40064 RVA: 0x001DFC4B File Offset: 0x001DDE4B
	public static implicit operator ComputeBuffer(GClass2381 ambientBuffer)
	{
		return ambientBuffer.ComputeBuffer_0;
	}

	// Token: 0x04007EED RID: 32493
	[NonSerialized]
	public ComputeBuffer ComputeBuffer_0 = new ComputeBuffer(7, 16, ComputeBufferType.Structured);

	// Token: 0x04007EEE RID: 32494
	[NonSerialized]
	public SphericalHarmonicsL2 SphericalHarmonicsL2_0;
}
