using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Koenigz.PerfectCulling;
using Koenigz.PerfectCulling.EFT;
using Unity.Jobs;
using UnityEngine;

// Token: 0x02000BE4 RID: 3044
public class GClass1237 : IDisposable
{
	// Token: 0x17000D93 RID: 3475
	// (get) Token: 0x06005EA0 RID: 24224 RVA: 0x001B7428 File Offset: 0x001B5628
	// (set) Token: 0x06005EA1 RID: 24225 RVA: 0x001B742F File Offset: 0x001B562F
	public static GClass1237 Instance { get; set; }

	// Token: 0x17000D94 RID: 3476
	// (get) Token: 0x06005EA2 RID: 24226 RVA: 0x001B7437 File Offset: 0x001B5637
	[TupleElementNames(new string[]
	{
		"activate",
		"deactivate"
	})]
	public static ValueTuple<int, int> SwitchQueueSizes
	{
		[return: TupleElementNames(new string[]
		{
			"activate",
			"deactivate"
		})]
		get
		{
			return new ValueTuple<int, int>(GClass1237.Stack_0.Count, GClass1237.Stack_1.Count);
		}
	}

	// Token: 0x17000D95 RID: 3477
	// (get) Token: 0x06005EA3 RID: 24227 RVA: 0x001B7452 File Offset: 0x001B5652
	public static GStruct111 LastQuery
	{
		get
		{
			return GClass1237.Gstruct111_0;
		}
	}

	// Token: 0x17000D96 RID: 3478
	// (get) Token: 0x06005EA4 RID: 24228 RVA: 0x001B7459 File Offset: 0x001B5659
	public static int NumDynamicVisibleLastFrame
	{
		get
		{
			return GClass1237.Int_0;
		}
	}

	// Token: 0x17000D97 RID: 3479
	// (get) Token: 0x06005EA5 RID: 24229 RVA: 0x001B7460 File Offset: 0x001B5660
	public static int NumDynamicObjects
	{
		get
		{
			return GClass1237.List_1.Count;
		}
	}

	// Token: 0x06005EA6 RID: 24230 RVA: 0x001B746C File Offset: 0x001B566C
	public static void SetCullDynamicObjects(bool flag)
	{
		GClass1237.Bool_0 = flag;
	}

	// Token: 0x06005EA7 RID: 24231 RVA: 0x001B7474 File Offset: 0x001B5674
	public GClass1237(GClass1238 sampler, PerfectCullingCamera cullingCamera)
	{
		GClass1237.Instance = this;
		this.PerfectCullingCamera_0 = cullingCamera;
		this.Gclass1238_0 = sampler;
		GClass1237.Int_1 = -1;
		this.method_3();
	}

	// Token: 0x06005EA8 RID: 24232 RVA: 0x001B749C File Offset: 0x001B569C
	public static void AddDynamic(IAutocullAutomated obj)
	{
		if (!GClass1237.List_2.Contains(obj))
		{
			GClass1237.List_2.Add(obj);
		}
	}

	// Token: 0x06005EA9 RID: 24233 RVA: 0x001B74B6 File Offset: 0x001B56B6
	public static void RemoveDynamic(IAutocullAutomated obj)
	{
		GClass1237.List_3.Add(obj);
	}

	// Token: 0x06005EAA RID: 24234 RVA: 0x003FAB14 File Offset: 0x003F8D14
	public void Update()
	{
		if (!this.JobHandle_0.IsCompleted)
		{
			this.JobHandle_0.Complete();
		}
		if (PerfectCullingCrossSceneSampler.Int32_0 != GClass1237.Int_1)
		{
			GClass1237.Int_1 = PerfectCullingCrossSceneSampler.Int32_0;
			GClass1237.Gstruct111_0 = this.Gclass1238_0.Query(this.PerfectCullingCamera_0.ObservePosition);
		}
		this.method_2();
	}

	// Token: 0x06005EAB RID: 24235 RVA: 0x001B74C3 File Offset: 0x001B56C3
	public void LateUpdate()
	{
		this.method_0();
	}

	// Token: 0x06005EAC RID: 24236 RVA: 0x003FAB70 File Offset: 0x003F8D70
	public void method_0()
	{
		if (GClass1237.List_0 != null && GClass1237.List_0.Count != 0)
		{
			if (!this.JobHandle_1.IsCompleted)
			{
				this.JobHandle_1.Complete();
			}
			if (GClass1237.Stack_0.Count > 0)
			{
				for (int i = Mathf.Min(GClass1237.Stack_0.Count, 150); i > 0; i--)
				{
					GClass1237.List_0[GClass1237.Stack_0.Pop()].IsAutocullVisible = true;
				}
			}
			if (GClass1237.Stack_1.Count > 0)
			{
				for (int j = Mathf.Min(GClass1237.Stack_1.Count, 150); j > 0; j--)
				{
					GClass1237.List_0[GClass1237.Stack_1.Pop()].IsAutocullVisible = false;
				}
			}
			return;
		}
	}

	// Token: 0x06005EAD RID: 24237 RVA: 0x003FAC3C File Offset: 0x003F8E3C
	public void method_1()
	{
		if (GClass1237.List_0 != null && GClass1237.List_0.Count != 0)
		{
			GClass1237.Stack_0.Clear();
			GClass1237.Stack_1.Clear();
			this.JobHandle_1 = default(GClass1237.Struct236).Schedule(default(GClass1237.Struct237).Schedule(GClass1237.List_0.Count, 1, default(JobHandle)));
			JobHandle.ScheduleBatchedJobs();
			return;
		}
	}

	// Token: 0x06005EAE RID: 24238 RVA: 0x003FACAC File Offset: 0x003F8EAC
	public void method_2()
	{
		foreach (IAutocullAutomated item in GClass1237.List_3)
		{
			GClass1237.List_1.Remove(item);
		}
		GClass1237.List_3.Clear();
		foreach (IAutocullAutomated item2 in GClass1237.List_2)
		{
			GClass1237.List_1.Add(item2);
		}
		GClass1237.List_2.Clear();
		GClass1237.Int_0 = 0;
		if (GClass1237.List_1.Count > 0)
		{
			GClass1237.Struct235 jobData;
			this.JobHandle_0 = jobData.Schedule(GClass1237.List_1.Count, 1, default(JobHandle));
			JobHandle.ScheduleBatchedJobs();
		}
	}

	// Token: 0x06005EAF RID: 24239 RVA: 0x003FAD98 File Offset: 0x003F8F98
	public static void smethod_0(GStruct111 query)
	{
		GClass1237.Int_0 = 0;
		if (GClass1237.Bool_0)
		{
			using (List<IAutocullAutomated>.Enumerator enumerator = GClass1237.List_1.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					IAutocullAutomated autocullAutomated = enumerator.Current;
					autocullAutomated.IsAutocullVisible = query.TestAABB(autocullAutomated.AutocullObjectBounds);
					if (autocullAutomated.IsAutocullVisible)
					{
						GClass1237.Int_0++;
					}
				}
				return;
			}
		}
		foreach (IAutocullAutomated autocullAutomated2 in GClass1237.List_1)
		{
			autocullAutomated2.IsAutocullVisible = true;
			GClass1237.Int_0++;
		}
	}

	// Token: 0x06005EB0 RID: 24240 RVA: 0x001B74CB File Offset: 0x001B56CB
	public void method_3()
	{
		GClass1237.Stack_0 = new Stack<int>();
		GClass1237.Stack_1 = new Stack<int>();
		GClass1237.List_0 = this.method_4();
		GClass1237.BitArray_0 = new BitArray(GClass1237.List_0.Count, true);
	}

	// Token: 0x06005EB1 RID: 24241 RVA: 0x001B7501 File Offset: 0x001B5701
	public List<IAutocullAutomated> method_4()
	{
		return new List<IAutocullAutomated>();
	}

	// Token: 0x06005EB2 RID: 24242 RVA: 0x003FAE64 File Offset: 0x003F9064
	public AutocullLODGroupCell[] method_5()
	{
		AutocullLODGroupCell[] array = new AutocullLODGroupCell[this.Gclass1238_0.VisibilityCells.Length];
		for (int i = 0; i < array.Length; i++)
		{
			array[i] = new AutocullLODGroupCell(new List<LODGroup>());
		}
		GuidReference[] cullingGridContent = this.Gclass1238_0.PreProc.CullingGridContent;
		for (int j = 0; j < cullingGridContent.Length; j++)
		{
			GameObject gameObject = cullingGridContent[j].gameObject;
			if (!(gameObject == null))
			{
				CullingGridContent component = gameObject.GetComponent<CullingGridContent>();
				if (!(component == null))
				{
					for (int k = 0; k < component.CellContent.Length; k++)
					{
						AutocullLODGroupCell lodGroupCell = component.CellContent[k].LodGroupCell;
						if (lodGroupCell != null)
						{
							array[k].Union(lodGroupCell);
						}
					}
				}
			}
		}
		return array;
	}

	// Token: 0x06005EB3 RID: 24243 RVA: 0x003FAF20 File Offset: 0x003F9120
	public void Dispose()
	{
		GClass1237.Instance = null;
		GClass1237.List_0.Clear();
		GClass1237.List_0 = null;
		foreach (IAutocullAutomated item in GClass1237.List_3)
		{
			GClass1237.List_1.Remove(item);
		}
		GClass1237.List_3.Clear();
		GClass1237.List_2.Clear();
		GClass1237.List_1.Clear();
		GClass1237.BitArray_0 = null;
		GClass1237.Stack_1 = null;
		GClass1237.Stack_0 = null;
	}

	// Token: 0x040053B0 RID: 21424
	[CompilerGenerated]
	[NonSerialized]
	public static GClass1237 Gclass1237_0;

	// Token: 0x040053B1 RID: 21425
	public const float FRAME_SWITCH_AMOUNT_FACTOR = 0.1f;

	// Token: 0x040053B2 RID: 21426
	public const int SWITCH_COUNT_PER_FRAME = 150;

	// Token: 0x040053B3 RID: 21427
	[NonSerialized]
	public static List<IAutocullAutomated> List_0;

	// Token: 0x040053B4 RID: 21428
	[NonSerialized]
	public static BitArray BitArray_0;

	// Token: 0x040053B5 RID: 21429
	[NonSerialized]
	public static Stack<int> Stack_0;

	// Token: 0x040053B6 RID: 21430
	[NonSerialized]
	public static Stack<int> Stack_1;

	// Token: 0x040053B7 RID: 21431
	[NonSerialized]
	public static List<IAutocullAutomated> List_1 = new List<IAutocullAutomated>();

	// Token: 0x040053B8 RID: 21432
	[NonSerialized]
	public static List<IAutocullAutomated> List_2 = new List<IAutocullAutomated>();

	// Token: 0x040053B9 RID: 21433
	[NonSerialized]
	public static List<IAutocullAutomated> List_3 = new List<IAutocullAutomated>();

	// Token: 0x040053BA RID: 21434
	[NonSerialized]
	public JobHandle JobHandle_0;

	// Token: 0x040053BB RID: 21435
	[NonSerialized]
	public JobHandle JobHandle_1;

	// Token: 0x040053BC RID: 21436
	[NonSerialized]
	public static GStruct111 Gstruct111_0;

	// Token: 0x040053BD RID: 21437
	[NonSerialized]
	public GClass1238 Gclass1238_0;

	// Token: 0x040053BE RID: 21438
	[NonSerialized]
	public PerfectCullingCamera PerfectCullingCamera_0;

	// Token: 0x040053BF RID: 21439
	[NonSerialized]
	public static int Int_0;

	// Token: 0x040053C0 RID: 21440
	[NonSerialized]
	public static int Int_1;

	// Token: 0x040053C1 RID: 21441
	[NonSerialized]
	public static bool Bool_0 = true;

	// Token: 0x020026F3 RID: 9971
	public struct Struct235 : IJobParallelFor
	{
		// Token: 0x06011B01 RID: 72449 RVA: 0x0066DCF0 File Offset: 0x0066BEF0
		public void Execute(int index)
		{
			bool isAutocullVisible = GClass1237.Gstruct111_0.TestAABB(GClass1237.List_1[index].AutocullObjectBounds);
			GClass1237.List_1[index].IsAutocullVisible = isAutocullVisible;
		}
	}

	// Token: 0x020026F4 RID: 9972
	public struct Struct236 : IJob
	{
		// Token: 0x06011B02 RID: 72450 RVA: 0x0066DD2C File Offset: 0x0066BF2C
		public void Execute()
		{
			int count = GClass1237.List_0.Count;
			for (int i = 0; i < count; i++)
			{
				if (GClass1237.BitArray_0[i])
				{
					if (!GClass1237.List_0[i].IsAutocullVisible)
					{
						GClass1237.Stack_0.Push(i);
					}
				}
				else if (GClass1237.List_0[i].IsAutocullVisible)
				{
					GClass1237.Stack_1.Push(i);
				}
			}
		}
	}

	// Token: 0x020026F5 RID: 9973
	public struct Struct237 : IJobParallelFor
	{
		// Token: 0x06011B03 RID: 72451 RVA: 0x0023815D File Offset: 0x0023635D
		public void Execute(int index)
		{
			GClass1237.BitArray_0[index] = GClass1237.Gstruct111_0.TestAABB(GClass1237.List_0[index].AutocullObjectBounds);
		}
	}
}
