using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using MultiFlare;
using Unity.Collections;
using Unity.Jobs;
using UnityEngine;
using UnityEngine.Jobs;

// Token: 0x020009B6 RID: 2486
public class GClass1030 : GInterface60
{
	// Token: 0x17000BDF RID: 3039
	// (get) Token: 0x0600514F RID: 20815 RVA: 0x001AE3DC File Offset: 0x001AC5DC
	public int Count
	{
		get
		{
			return this.NativeList_0.Length;
		}
	}

	// Token: 0x17000BE0 RID: 3040
	// (get) Token: 0x06005150 RID: 20816 RVA: 0x001AE3E9 File Offset: 0x001AC5E9
	public int Capacity
	{
		get
		{
			return this.NativeList_0.Capacity;
		}
	}

	// Token: 0x06005151 RID: 20817 RVA: 0x003CB3C8 File Offset: 0x003C95C8
	public GClass1030()
	{
		this.Dictionary_0 = new Dictionary<FlareLight, int>(1000);
		this.Dictionary_1 = new Dictionary<int, FlareLight>(1000);
		this.NativeList_0 = new NativeList<GStruct76>(1000, Allocator.Persistent);
		this.TransformAccessArray_0 = new TransformAccessArray(1000, -1);
	}

	// Token: 0x06005152 RID: 20818 RVA: 0x001AE3F6 File Offset: 0x001AC5F6
	public void Dispose()
	{
		this.NativeList_0.Dispose();
		this.TransformAccessArray_0.Dispose();
		if (this.NativeArray_0.IsCreated)
		{
			this.NativeArray_0.Dispose();
		}
	}

	// Token: 0x06005153 RID: 20819 RVA: 0x001AE426 File Offset: 0x001AC626
	public NativeArray<GStruct76>.ReadOnly GetJobData()
	{
		return this.NativeArray_0.AsReadOnly();
	}

	// Token: 0x06005154 RID: 20820 RVA: 0x001AE433 File Offset: 0x001AC633
	public void DisposeIntermediateData()
	{
		if (!this.NativeArray_0.IsCreated)
		{
			return;
		}
		this.NativeArray_0.Dispose();
	}

	// Token: 0x06005155 RID: 20821 RVA: 0x003CB424 File Offset: 0x003C9624
	public JobHandle UpdatePositions()
	{
		this.NativeArray_0 = new NativeArray<GStruct76>(this.NativeList_0.AsArray(), Allocator.TempJob);
		return new GStruct77(this.NativeArray_0).ScheduleReadOnly(this.TransformAccessArray_0, 100, default(JobHandle));
	}

	// Token: 0x06005156 RID: 20822 RVA: 0x003CB46C File Offset: 0x003C966C
	public int Add(FlareLight flareLight)
	{
		int result = this.method_0(flareLight);
		GStruct76 gstruct = new GStruct76(flareLight);
		this.NativeList_0.Add(gstruct);
		this.TransformAccessArray_0.Add(flareLight.transform);
		return result;
	}

	// Token: 0x06005157 RID: 20823 RVA: 0x001AE44E File Offset: 0x001AC64E
	public void Remove(FlareLight flareLight, out int removedIndex, out int replacedIndex)
	{
		removedIndex = this.Dictionary_0[flareLight];
		this.NativeList_0.RemoveAtSwapBack(removedIndex);
		this.TransformAccessArray_0.RemoveAtSwapBack(removedIndex);
		this.method_1(removedIndex, out replacedIndex);
	}

	// Token: 0x06005158 RID: 20824 RVA: 0x001AE481 File Offset: 0x001AC681
	public IEnumerable<ValueTuple<FlareLight, int>> GetAll()
	{
		return this.Dictionary_0.Select(new Func<KeyValuePair<FlareLight, int>, ValueTuple<FlareLight, int>>(GClass1030.Class718.class718_0.method_0)).ToList<ValueTuple<FlareLight, int>>();
	}

	// Token: 0x06005159 RID: 20825 RVA: 0x003CB4A8 File Offset: 0x003C96A8
	public ref GStruct76 Get(FlareLight flareLight)
	{
		int index;
		if (!this.Dictionary_0.TryGetValue(flareLight, out index))
		{
			GClass1030.smethod_0(flareLight.name);
			return ref GClass1030.Gstruct76_0;
		}
		return this.NativeList_0.ElementAt(index);
	}

	// Token: 0x0600515A RID: 20826 RVA: 0x001AE4B2 File Offset: 0x001AC6B2
	public bool Contains(FlareLight flareLight)
	{
		return this.Dictionary_0.ContainsKey(flareLight);
	}

	// Token: 0x0600515B RID: 20827 RVA: 0x001AE4C0 File Offset: 0x001AC6C0
	public int method_0(FlareLight value)
	{
		this.Dictionary_0[value] = this.Int_2;
		this.Dictionary_1[this.Int_2] = value;
		this.Int_2++;
		return this.Int_2 - 1;
	}

	// Token: 0x0600515C RID: 20828 RVA: 0x003CB4E4 File Offset: 0x003C96E4
	public void method_1(int index, out int replacedIndex)
	{
		FlareLight key = this.Dictionary_1[index];
		FlareLight flareLight = this.Dictionary_1[this.Int_2 - 1];
		this.Dictionary_1.Remove(index);
		this.Dictionary_0.Remove(key);
		this.Int_2--;
		replacedIndex = this.Int_2;
		if (index == this.Int_2)
		{
			return;
		}
		this.Dictionary_1.Remove(this.Int_2);
		this.Dictionary_0[flareLight] = index;
		this.Dictionary_1[index] = flareLight;
	}

	// Token: 0x0600515D RID: 20829 RVA: 0x001AE4FC File Offset: 0x001AC6FC
	public static void smethod_0(string lightName)
	{
		Debug.LogWarning("Trying to access " + lightName + ". But it was not added to LightStorage");
	}

	// Token: 0x040047E6 RID: 18406
	[NonSerialized]
	public const int Int_0 = 100;

	// Token: 0x040047E7 RID: 18407
	[NonSerialized]
	public const int Int_1 = 1000;

	// Token: 0x040047E8 RID: 18408
	[NonSerialized]
	public static GStruct76 Gstruct76_0;

	// Token: 0x040047E9 RID: 18409
	[NonSerialized]
	public Dictionary<FlareLight, int> Dictionary_0;

	// Token: 0x040047EA RID: 18410
	[NonSerialized]
	public Dictionary<int, FlareLight> Dictionary_1;

	// Token: 0x040047EB RID: 18411
	[NonSerialized]
	public NativeList<GStruct76> NativeList_0;

	// Token: 0x040047EC RID: 18412
	[NonSerialized]
	public NativeArray<GStruct76> NativeArray_0;

	// Token: 0x040047ED RID: 18413
	[NonSerialized]
	public TransformAccessArray TransformAccessArray_0;

	// Token: 0x040047EE RID: 18414
	[NonSerialized]
	public int Int_2;

	// Token: 0x0200260E RID: 9742
	[CompilerGenerated]
	[Serializable]
	public class Class718
	{
		// Token: 0x06011891 RID: 71825 RVA: 0x00236784 File Offset: 0x00234984
		public ValueTuple<FlareLight, int> method_0(KeyValuePair<FlareLight, int> pair)
		{
			return new ValueTuple<FlareLight, int>(pair.Key, pair.Value);
		}

		// Token: 0x0400DF27 RID: 57127
		public static readonly GClass1030.Class718 class718_0 = new GClass1030.Class718();

		// Token: 0x0400DF28 RID: 57128
		public static Func<KeyValuePair<FlareLight, int>, ValueTuple<FlareLight, int>> func_0;
	}
}
