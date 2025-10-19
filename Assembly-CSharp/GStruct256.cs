using System;
using System.Collections.Generic;

// Token: 0x0200116A RID: 4458
public struct GStruct256 : IDisposable
{
	// Token: 0x06008D67 RID: 36199 RVA: 0x004A27C4 File Offset: 0x004A09C4
	public static GStruct256 Create(int layersFootprintLength)
	{
		return new GStruct256
		{
			layersFootprint = GStruct256.smethod_0(layersFootprintLength)
		};
	}

	// Token: 0x06008D68 RID: 36200 RVA: 0x004A27E8 File Offset: 0x004A09E8
	public static GStruct256 Create(IAnimator animator)
	{
		GStruct256 gstruct = default(GStruct256);
		int layerCount = animator.layerCount;
		gstruct.layersFootprint = GStruct256.smethod_0(layerCount);
		for (int i = 0; i < layerCount; i++)
		{
			AnimatorStateInfoWrapper currentAnimatorStateInfo = animator.GetCurrentAnimatorStateInfo(i);
			gstruct.layersFootprint[i] = GStruct257.Create(currentAnimatorStateInfo);
		}
		return gstruct;
	}

	// Token: 0x06008D69 RID: 36201 RVA: 0x001D6D23 File Offset: 0x001D4F23
	public void Dispose()
	{
		GStruct256.smethod_1(this.layersFootprint);
	}

	// Token: 0x06008D6A RID: 36202 RVA: 0x004A283C File Offset: 0x004A0A3C
	public static GStruct257[] smethod_0(int capacity)
	{
		GStruct257[] array;
		if (GStruct256.Stack_0.Count == 0)
		{
			array = new GStruct257[capacity];
		}
		else
		{
			array = GStruct256.Stack_0.Pop();
			if (array.Length < capacity)
			{
				Array.Resize<GStruct257>(ref array, capacity);
			}
		}
		return array;
	}

	// Token: 0x06008D6B RID: 36203 RVA: 0x001D6D30 File Offset: 0x001D4F30
	public static void smethod_1(GStruct257[] list)
	{
		GStruct256.Stack_0.Push(list);
	}

	// Token: 0x04007482 RID: 29826
	public GStruct257[] layersFootprint;

	// Token: 0x04007483 RID: 29827
	[NonSerialized]
	public static Stack<GStruct257[]> Stack_0 = new Stack<GStruct257[]>(6000);
}
