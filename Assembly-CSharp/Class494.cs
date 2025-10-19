using System;
using JetBrains.Annotations;
using UnityEngine;
using UnityEngine.Rendering;

// Token: 0x020006E7 RID: 1767
public abstract class Class494
{
	// Token: 0x06003A4D RID: 14925 RVA: 0x0019E192 File Offset: 0x0019C392
	public static void smethod_0(ref ComputeBuffer computeBuffer, int count, int stride, ComputeBufferType type = ComputeBufferType.Default)
	{
		if (computeBuffer != null && computeBuffer.count == count && computeBuffer.stride == stride)
		{
			return;
		}
		ComputeBuffer computeBuffer2 = computeBuffer;
		if (computeBuffer2 != null)
		{
			computeBuffer2.Release();
		}
		computeBuffer = new ComputeBuffer(count, stride, type);
	}

	// Token: 0x06003A4E RID: 14926 RVA: 0x0019E1C4 File Offset: 0x0019C3C4
	public static void smethod_1([CanBeNull] ref ComputeBuffer computeBuffer)
	{
		if (computeBuffer == null)
		{
			return;
		}
		computeBuffer.Release();
		computeBuffer = null;
	}

	// Token: 0x06003A4F RID: 14927 RVA: 0x0019E1D5 File Offset: 0x0019C3D5
	public static void smethod_2([CanBeNull] ref CommandBuffer commandBuffer)
	{
		if (commandBuffer == null)
		{
			return;
		}
		commandBuffer.Release();
		commandBuffer = null;
	}
}
