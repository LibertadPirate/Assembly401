using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Unity.Collections;
using Unity.Jobs;
using UnityEngine;

// Token: 0x020005DF RID: 1503
public class GClass736
{
	// Token: 0x17000828 RID: 2088
	// (get) Token: 0x06003102 RID: 12546 RVA: 0x0019742C File Offset: 0x0019562C
	public static GClass736 Instance
	{
		get
		{
			if (GClass736.Gclass736_0 == null)
			{
				GClass736.Gclass736_0 = new GClass736();
			}
			return GClass736.Gclass736_0;
		}
	}

	// Token: 0x06003103 RID: 12547 RVA: 0x00335104 File Offset: 0x00333304
	public GClass736.GClass737 CreateContainerForBatch(string batchId)
	{
		GClass736.GClass738 gclass;
		if (!this.Dictionary_0.TryGetValue(batchId, out gclass))
		{
			gclass = new GClass736.GClass738(batchId);
			this.Dictionary_0[batchId] = gclass;
		}
		GClass736.GClass737 gclass2 = new GClass736.GClass737(gclass);
		gclass.RegisterContainer(gclass2);
		return gclass2;
	}

	// Token: 0x06003104 RID: 12548 RVA: 0x00335144 File Offset: 0x00333344
	public void ExecuteBatch(string batchId)
	{
		GClass736.GClass738 gclass;
		if (this.Dictionary_0.TryGetValue(batchId, out gclass))
		{
			gclass.ExecuteBatch();
		}
	}

	// Token: 0x06003105 RID: 12549 RVA: 0x00335168 File Offset: 0x00333368
	public void ManuallyCompleteBatch(string batchId)
	{
		GClass736.GClass738 gclass;
		if (this.Dictionary_0.TryGetValue(batchId, out gclass))
		{
			gclass.CheckCompleteBatch();
		}
	}

	// Token: 0x040026A5 RID: 9893
	[NonSerialized]
	public Dictionary<string, GClass736.GClass738> Dictionary_0 = new Dictionary<string, GClass736.GClass738>();

	// Token: 0x040026A6 RID: 9894
	[NonSerialized]
	public static GClass736 Gclass736_0;

	// Token: 0x020023B1 RID: 9137
	public class GClass737
	{
		// Token: 0x17002CF9 RID: 11513
		// (get) Token: 0x060111C4 RID: 70084 RVA: 0x00231D84 File Offset: 0x0022FF84
		// (set) Token: 0x060111C5 RID: 70085 RVA: 0x00231D8C File Offset: 0x0022FF8C
		public RaycastCommand Command { get; set; }

		// Token: 0x17002CFA RID: 11514
		// (get) Token: 0x060111C6 RID: 70086 RVA: 0x00231D95 File Offset: 0x0022FF95
		// (set) Token: 0x060111C7 RID: 70087 RVA: 0x00231D9D File Offset: 0x0022FF9D
		public RaycastHit Result { get; set; }

		// Token: 0x17002CFB RID: 11515
		// (get) Token: 0x060111C8 RID: 70088 RVA: 0x00231DA6 File Offset: 0x0022FFA6
		// (set) Token: 0x060111C9 RID: 70089 RVA: 0x00231DAE File Offset: 0x0022FFAE
		public bool Cocked { get; set; }

		// Token: 0x17002CFC RID: 11516
		// (get) Token: 0x060111CA RID: 70090 RVA: 0x00231DB7 File Offset: 0x0022FFB7
		// (set) Token: 0x060111CB RID: 70091 RVA: 0x00231DBF File Offset: 0x0022FFBF
		public bool ResultIsActual { get; set; }

		// Token: 0x060111CC RID: 70092 RVA: 0x00231DC8 File Offset: 0x0022FFC8
		public GClass737(GClass736.GClass738 root)
		{
			this.Gclass738_0 = root;
		}

		// Token: 0x060111CD RID: 70093 RVA: 0x00231DD7 File Offset: 0x0022FFD7
		public void SetNewCommand(RaycastCommand newCommand)
		{
			this.ResultIsActual = false;
			this.Cocked = true;
			this.Command = newCommand;
		}

		// Token: 0x060111CE RID: 70094 RVA: 0x00231DEE File Offset: 0x0022FFEE
		public void SetResult(RaycastHit result)
		{
			this.ResultIsActual = true;
			this.Cocked = false;
			this.Result = result;
		}

		// Token: 0x060111CF RID: 70095 RVA: 0x00231E05 File Offset: 0x00230005
		public void CheckCompleteBatch()
		{
			this.Gclass738_0.CheckCompleteBatch();
		}

		// Token: 0x060111D0 RID: 70096 RVA: 0x00231E12 File Offset: 0x00230012
		public void Dispose()
		{
			this.Gclass738_0.UnregisterContainer(this);
		}

		// Token: 0x0400D502 RID: 54530
		[NonSerialized]
		public GClass736.GClass738 Gclass738_0;

		// Token: 0x0400D503 RID: 54531
		[CompilerGenerated]
		[NonSerialized]
		public RaycastCommand RaycastCommand_0;

		// Token: 0x0400D504 RID: 54532
		[CompilerGenerated]
		[NonSerialized]
		public RaycastHit RaycastHit_0;

		// Token: 0x0400D505 RID: 54533
		[CompilerGenerated]
		[NonSerialized]
		public bool Bool_0;

		// Token: 0x0400D506 RID: 54534
		[CompilerGenerated]
		[NonSerialized]
		public bool Bool_1;
	}

	// Token: 0x020023B2 RID: 9138
	public class GClass738
	{
		// Token: 0x060111D1 RID: 70097 RVA: 0x00231E20 File Offset: 0x00230020
		public GClass738(string batchid)
		{
			this.String_0 = batchid;
		}

		// Token: 0x060111D2 RID: 70098 RVA: 0x00231E3A File Offset: 0x0023003A
		public void RegisterContainer(GClass736.GClass737 container)
		{
			if (this.Bool_0)
			{
				throw new Exception("Trying to register new container while executing batch!");
			}
			this.List_0.Add(container);
		}

		// Token: 0x060111D3 RID: 70099 RVA: 0x00231E5B File Offset: 0x0023005B
		public void UnregisterContainer(GClass736.GClass737 container)
		{
			if (this.Bool_0)
			{
				throw new Exception("Trying to unregister new container while executing batch!");
			}
			this.List_0.Remove(container);
		}

		// Token: 0x060111D4 RID: 70100 RVA: 0x00650464 File Offset: 0x0064E664
		public void ExecuteBatch()
		{
			if (this.Bool_0 && !this.JobHandle_0.IsCompleted)
			{
				this.JobHandle_0.Complete();
			}
			if (this.NativeArray_0.IsCreated)
			{
				this.NativeArray_0.Dispose();
				this.NativeArray_1.Dispose();
			}
			int num = 0;
			for (int i = 0; i < this.List_0.Count; i++)
			{
				if (this.List_0[i].Cocked)
				{
					num++;
				}
			}
			if (num > 0)
			{
				this.Bool_0 = true;
				this.NativeArray_0 = new NativeArray<RaycastCommand>(num, Allocator.TempJob, NativeArrayOptions.ClearMemory);
				this.NativeArray_1 = new NativeArray<RaycastHit>(num, Allocator.TempJob, NativeArrayOptions.ClearMemory);
				int j = 0;
				int num2 = 0;
				while (j < this.List_0.Count)
				{
					GClass736.GClass737 gclass = this.List_0[j];
					if (gclass.Cocked)
					{
						this.NativeArray_0[num2] = gclass.Command;
						num2++;
					}
					j++;
				}
				this.JobHandle_0 = RaycastCommand.ScheduleBatch(this.NativeArray_0, this.NativeArray_1, 4, this.JobHandle_0);
			}
		}

		// Token: 0x060111D5 RID: 70101 RVA: 0x00650574 File Offset: 0x0064E774
		public void CheckCompleteBatch()
		{
			if (this.Bool_0)
			{
				this.JobHandle_0.Complete();
				this.Bool_0 = false;
				int i = 0;
				int num = 0;
				while (i < this.List_0.Count)
				{
					GClass736.GClass737 gclass = this.List_0[i];
					if (gclass.Cocked)
					{
						gclass.SetResult(this.NativeArray_1[num]);
						num++;
					}
					i++;
				}
				this.NativeArray_0.Dispose();
				this.NativeArray_1.Dispose();
			}
		}

		// Token: 0x060111D6 RID: 70102 RVA: 0x00231E7D File Offset: 0x0023007D
		public void Dispose()
		{
			this.NativeArray_0.Dispose();
			this.NativeArray_1.Dispose();
		}

		// Token: 0x0400D507 RID: 54535
		[NonSerialized]
		public string String_0;

		// Token: 0x0400D508 RID: 54536
		[NonSerialized]
		public List<GClass736.GClass737> List_0 = new List<GClass736.GClass737>();

		// Token: 0x0400D509 RID: 54537
		[NonSerialized]
		public JobHandle JobHandle_0;

		// Token: 0x0400D50A RID: 54538
		[NonSerialized]
		public NativeArray<RaycastCommand> NativeArray_0;

		// Token: 0x0400D50B RID: 54539
		[NonSerialized]
		public NativeArray<RaycastHit> NativeArray_1;

		// Token: 0x0400D50C RID: 54540
		[NonSerialized]
		public bool Bool_0;
	}
}
