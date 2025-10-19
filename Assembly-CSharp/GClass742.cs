using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using Unity.Jobs;
using UnityEngine;

// Token: 0x020005EE RID: 1518
public class GClass742 : IDisposable
{
	// Token: 0x1700082E RID: 2094
	// (get) Token: 0x06003147 RID: 12615 RVA: 0x00197809 File Offset: 0x00195A09
	public int RegisteredTriggersCount
	{
		get
		{
			return this.List_0.Count;
		}
	}

	// Token: 0x1700082F RID: 2095
	// (get) Token: 0x06003148 RID: 12616 RVA: 0x00197816 File Offset: 0x00195A16
	// (set) Token: 0x06003149 RID: 12617 RVA: 0x0019781E File Offset: 0x00195A1E
	public bool HaveCriticalTriggersCount { get; set; }

	// Token: 0x17000830 RID: 2096
	// (get) Token: 0x0600314A RID: 12618 RVA: 0x00197827 File Offset: 0x00195A27
	public GStruct31[] GStruct31_0
	{
		get
		{
			if (this.Int_6 != 0)
			{
				return this.Gstruct31_0;
			}
			return this.Gstruct31_1;
		}
	}

	// Token: 0x17000831 RID: 2097
	// (get) Token: 0x0600314B RID: 12619 RVA: 0x0019783E File Offset: 0x00195A3E
	public GStruct33.GClass741 GClass741_0
	{
		get
		{
			return GStruct33.JobParams[this.Int_4];
		}
	}

	// Token: 0x0600314C RID: 12620 RVA: 0x00335E70 File Offset: 0x00334070
	public GClass742()
	{
		this.Int_4 = ++GClass742.PARAMS_INDEX_COUNTER;
		GStruct33.JobParams[this.Int_4] = new GStruct33.GClass741();
		this.Gstruct30_0 = new GStruct30[128];
		this.Gstruct30_1 = new GStruct30[128];
		PhysicsCustomOverlapBoxSystem.Instance.RegisterSearcher(this);
	}

	// Token: 0x0600314D RID: 12621 RVA: 0x00335F18 File Offset: 0x00334118
	public int? RegisterCollider(BoxCollider collider)
	{
		if (this.HashSet_0.Contains(collider))
		{
			return null;
		}
		int num = this.Int_5 + 1;
		this.Int_5 = num;
		int num2 = num;
		this.Dictionary_0[num2] = collider;
		this.HashSet_0.Add(collider);
		this.List_0.Add(this.method_0(num2, collider));
		this.Bool_0 = true;
		if (this.List_0.Count >= 2048)
		{
			this.HaveCriticalTriggersCount = false;
		}
		return new int?(num2);
	}

	// Token: 0x0600314E RID: 12622 RVA: 0x00335FA4 File Offset: 0x003341A4
	public void SyncCollider(int id, BoxCollider collider)
	{
		GClass742.Class418 @class = new GClass742.Class418();
		@class.id = id;
		int num = this.List_0.FindIndex(new Predicate<GClass739>(@class.method_0));
		if (num == -1)
		{
			return;
		}
		GClass739 value = this.method_0(@class.id, collider);
		this.List_0[num] = value;
		this.Bool_0 = true;
	}

	// Token: 0x0600314F RID: 12623 RVA: 0x00336000 File Offset: 0x00334200
	public void RemoveCollider(BoxCollider collider)
	{
		GClass742.Class419 @class = new GClass742.Class419();
		@class.collider = collider;
		if (!this.HashSet_0.Contains(@class.collider))
		{
			return;
		}
		@class.id = this.Dictionary_0.First(new Func<KeyValuePair<int, BoxCollider>, bool>(@class.method_0)).Key;
		this.HashSet_0.Remove(@class.collider);
		this.Dictionary_0.Remove(@class.id);
		this.List_0.Remove(this.List_0.Find(new Predicate<GClass739>(@class.method_1)));
		this.Bool_0 = true;
		if (this.List_0.Count < 2048)
		{
			this.HaveCriticalTriggersCount = false;
		}
	}

	// Token: 0x06003150 RID: 12624 RVA: 0x003360BC File Offset: 0x003342BC
	public void BoxOverlap(int index, Vector3 center, Vector3 halfExtents, Quaternion orientation, Collider[] result, int mask, QueryTriggerInteraction queryTriggerInteraction, EFTPhysicsClass.GClass747.GClass748 asyncData)
	{
		GStruct30 gstruct = new GStruct30(mask, queryTriggerInteraction, center, halfExtents * 2f, orientation);
		GStruct31 gstruct2 = new GStruct31
		{
			Result = result,
			AsyncData = asyncData,
			AsyncDataIndex = index
		};
		if (this.Int_6 == 0)
		{
			this.Gstruct30_0[this.Int_3] = gstruct;
		}
		else
		{
			this.Gstruct30_1[this.Int_3] = gstruct;
		}
		if (this.Int_6 == 0)
		{
			this.Gstruct31_0[this.Int_3] = gstruct2;
		}
		else
		{
			this.Gstruct31_1[this.Int_3] = gstruct2;
		}
		this.Int_3++;
	}

	// Token: 0x06003151 RID: 12625 RVA: 0x00336170 File Offset: 0x00334370
	public GClass742.GStruct34 Schedule()
	{
		if (this.Int_3 == 0)
		{
			return default(GClass742.GStruct34);
		}
		this.method_1();
		int num = this.Int_3 * this.List_0.Count;
		GStruct33.GClass741 gclass741_ = this.GClass741_0;
		if (gclass741_.Result.Length < num)
		{
			Array.Resize<int>(ref gclass741_.Result, num);
		}
		Array.Clear(gclass741_.Result, 0, num);
		gclass741_.Commands = ((this.Int_6 == 0) ? this.Gstruct30_0 : this.Gstruct30_1);
		gclass741_.Count = this.Int_3;
		GStruct33 gstruct = new GStruct33
		{
			Index = this.Int_4
		};
		JobHandle handle = gstruct.Schedule(gstruct.GetExecutionLength(), 1, default(JobHandle));
		GClass742.GStruct34 result = new GClass742.GStruct34
		{
			CommandsCount = this.Int_3,
			Job = gstruct,
			Handle = handle,
			Searcher = this
		};
		this.method_3();
		return result;
	}

	// Token: 0x06003152 RID: 12626 RVA: 0x00336264 File Offset: 0x00334464
	public void WaitScheduleComplete(GClass742.GStruct34 scheduled)
	{
		scheduled.Handle.Complete();
		GStruct33 job = scheduled.Job;
		GStruct33.GClass741 gclass = GStruct33.JobParams[job.Index];
		int count = gclass.Count;
		int num = gclass.Triggers.Length;
		for (int i = 0; i < count; i++)
		{
			GStruct31 gstruct = this.GStruct31_0[i];
			if (num == 0)
			{
				gstruct.AsyncData.OneWorldCompleteCallback(gstruct.AsyncDataIndex, 0);
			}
			else
			{
				int j = 0;
				while (j < num)
				{
					int num2 = gclass.Result.Get2D(count, i, j);
					if (num2 != 0)
					{
						gstruct.Result[j] = this.method_2(num2);
					}
					if (num2 != 0)
					{
						if (j + 1 != num)
						{
							j++;
							continue;
						}
					}
					gstruct.AsyncData.OneWorldCompleteCallback(gstruct.AsyncDataIndex, (num2 == 0) ? j : (j + 1));
					break;
				}
			}
		}
	}

	// Token: 0x06003153 RID: 12627 RVA: 0x0019784C File Offset: 0x00195A4C
	public void Dispose()
	{
		PhysicsCustomOverlapBoxSystem.Instance.UnregisterSearcher(this);
	}

	// Token: 0x06003154 RID: 12628 RVA: 0x00197859 File Offset: 0x00195A59
	public void Clear()
	{
		GStruct33.JobParams[this.Int_4] = null;
		this.Gstruct30_0 = null;
		this.Gstruct30_1 = null;
	}

	// Token: 0x06003155 RID: 12629 RVA: 0x00336348 File Offset: 0x00334548
	public GClass739 method_0(int id, BoxCollider collider)
	{
		Transform transform = collider.transform;
		Vector3 point = Vector3.Scale(transform.lossyScale, collider.center);
		Vector3 center = transform.position + collider.transform.rotation * point;
		Vector3 size = Vector3.Scale(transform.lossyScale, collider.size);
		return new GClass739(id, collider.gameObject.layer, collider.isTrigger, center, size, collider.transform.rotation);
	}

	// Token: 0x06003156 RID: 12630 RVA: 0x00197876 File Offset: 0x00195A76
	public void method_1()
	{
		if (!this.Bool_0)
		{
			return;
		}
		this.GClass741_0.Triggers = this.List_0.ToArray();
		this.Bool_0 = false;
	}

	// Token: 0x06003157 RID: 12631 RVA: 0x003363C0 File Offset: 0x003345C0
	public BoxCollider method_2(int id)
	{
		BoxCollider result;
		this.Dictionary_0.TryGetValue(id, out result);
		return result;
	}

	// Token: 0x06003158 RID: 12632 RVA: 0x0019789E File Offset: 0x00195A9E
	public void method_3()
	{
		this.Int_3 = 0;
		this.Int_6 = ((this.Int_6 == 0) ? 1 : 0);
	}

	// Token: 0x040026F9 RID: 9977
	public static int PARAMS_INDEX_COUNTER;

	// Token: 0x040026FA RID: 9978
	[NonSerialized]
	public const int Int_0 = 2048;

	// Token: 0x040026FB RID: 9979
	[NonSerialized]
	public const int Int_1 = 32;

	// Token: 0x040026FC RID: 9980
	[NonSerialized]
	public const int Int_2 = 128;

	// Token: 0x040026FD RID: 9981
	[NonSerialized]
	public HashSet<BoxCollider> HashSet_0 = new HashSet<BoxCollider>();

	// Token: 0x040026FE RID: 9982
	[NonSerialized]
	public Dictionary<int, BoxCollider> Dictionary_0 = new Dictionary<int, BoxCollider>(32);

	// Token: 0x040026FF RID: 9983
	[NonSerialized]
	public List<GClass739> List_0 = new List<GClass739>(32);

	// Token: 0x04002700 RID: 9984
	[NonSerialized]
	public GStruct31[] Gstruct31_0 = new GStruct31[128];

	// Token: 0x04002701 RID: 9985
	[NonSerialized]
	public GStruct31[] Gstruct31_1 = new GStruct31[128];

	// Token: 0x04002702 RID: 9986
	[NonSerialized]
	public GStruct30[] Gstruct30_0;

	// Token: 0x04002703 RID: 9987
	[NonSerialized]
	public GStruct30[] Gstruct30_1;

	// Token: 0x04002704 RID: 9988
	[NonSerialized]
	public int Int_3;

	// Token: 0x04002705 RID: 9989
	[NonSerialized]
	public int Int_4;

	// Token: 0x04002706 RID: 9990
	[NonSerialized]
	public int Int_5;

	// Token: 0x04002707 RID: 9991
	[NonSerialized]
	public bool Bool_0;

	// Token: 0x04002708 RID: 9992
	[NonSerialized]
	public int Int_6;

	// Token: 0x04002709 RID: 9993
	[CompilerGenerated]
	[NonSerialized]
	public bool Bool_1;

	// Token: 0x020023B7 RID: 9143
	public struct GStruct34 : IDisposable
	{
		// Token: 0x060111E7 RID: 70119 RVA: 0x00231F8C File Offset: 0x0023018C
		public void Dispose()
		{
		}

		// Token: 0x0400D52A RID: 54570
		public GClass742 Searcher;

		// Token: 0x0400D52B RID: 54571
		public int CommandsCount;

		// Token: 0x0400D52C RID: 54572
		public GStruct33 Job;

		// Token: 0x0400D52D RID: 54573
		public JobHandle Handle;
	}

	// Token: 0x020023B8 RID: 9144
	[CompilerGenerated]
	public class Class418
	{
		// Token: 0x060111E9 RID: 70121 RVA: 0x00231F96 File Offset: 0x00230196
		public bool method_0(GClass739 t)
		{
			return t.Id == this.id;
		}

		// Token: 0x0400D52E RID: 54574
		public int id;
	}

	// Token: 0x020023B9 RID: 9145
	[CompilerGenerated]
	public class Class419
	{
		// Token: 0x060111EB RID: 70123 RVA: 0x00231FAE File Offset: 0x002301AE
		public bool method_0(KeyValuePair<int, BoxCollider> kv)
		{
			return kv.Value == this.collider;
		}

		// Token: 0x060111EC RID: 70124 RVA: 0x00231FC2 File Offset: 0x002301C2
		public bool method_1(GClass739 el)
		{
			return el.Id == this.id;
		}

		// Token: 0x0400D52F RID: 54575
		public BoxCollider collider;

		// Token: 0x0400D530 RID: 54576
		public int id;
	}
}
