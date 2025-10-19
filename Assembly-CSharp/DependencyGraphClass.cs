using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using Diz.DependencyManager;
using JetBrains.Annotations;
using Sirenix.Utilities;

// Token: 0x02000EC3 RID: 3779
public class DependencyGraphClass<T> where T : GInterface161
{
	// Token: 0x0600746A RID: 29802 RVA: 0x004536D0 File Offset: 0x004518D0
	public DependencyGraphClass(T[] loadables, string defaultKey, [CanBeNull] Func<string, bool> shouldExclude)
	{
		DependencyGraphClass<T>.Class1054 @class = new DependencyGraphClass<T>.Class1054();
		@class.shouldExclude = shouldExclude;
		base..ctor();
		@class.gclass1658_0 = this;
		this.String_0 = defaultKey;
		this.Nodes = new Dictionary<string, GClass1662<T>>();
		foreach (T data in loadables)
		{
			this.Nodes[data.Key] = new GClass1662<T>(data);
		}
		for (int i = 0; i < loadables.Length; i++)
		{
			DependencyGraphClass<T>.Class1055 class2 = new DependencyGraphClass<T>.Class1055();
			class2.class1054_0 = @class;
			class2.loadable = loadables[i];
			this.Nodes[class2.loadable.Key].Dependencies = class2.loadable.DependencyKeys.SelectMany(new Func<string, IEnumerable<GClass1662<T>>>(class2.method_0)).ToArray<GClass1662<T>>();
		}
	}

	// Token: 0x0600746B RID: 29803 RVA: 0x00453828 File Offset: 0x00451A28
	public DependencyGraphClass<T>.GClass1661 Retain(string key, [CanBeNull] IProgress<float> progress = null)
	{
		return this.Retain(new string[]
		{
			key
		}, progress, default(CancellationToken));
	}

	// Token: 0x0600746C RID: 29804 RVA: 0x00453850 File Offset: 0x00451A50
	public static void smethod_0(GClass1662<T> node, List<GClass1662<T>> nodes)
	{
		if (!nodes.Contains(node))
		{
			nodes.Add(node);
			GClass1662<T>[] dependencies = node.Dependencies;
			for (int i = 0; i < dependencies.Length; i++)
			{
				DependencyGraphClass<T>.smethod_0(dependencies[i], nodes);
			}
		}
	}

	// Token: 0x0600746D RID: 29805 RVA: 0x0045388C File Offset: 0x00451A8C
	public static Task smethod_1(GClass1662<T> node, List<GClass1662<T>> nodes, CancellationToken ct)
	{
		DependencyGraphClass<T>.Struct269 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
		@struct.node = node;
		@struct.nodes = nodes;
		@struct.ct = ct;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<DependencyGraphClass<T>.Struct269>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x0600746E RID: 29806 RVA: 0x004538E0 File Offset: 0x00451AE0
	public DependencyGraphClass<T>.GClass1661 Retain(IEnumerable<string> keys, [CanBeNull] IProgress<float> progress, CancellationToken ct = default(CancellationToken))
	{
		List<GClass1662<T>> list = new List<GClass1662<T>>();
		foreach (string key in keys)
		{
			DependencyGraphClass<T>.smethod_0(this.GetNode(key), list);
		}
		this.List_2.AddRange(list);
		DependencyGraphClass<T>.GClass1661 gclass = new DependencyGraphClass<T>.GClass1661(this, list, progress, ct);
		this.List_1.Add(gclass);
		return gclass;
	}

	// Token: 0x0600746F RID: 29807 RVA: 0x00453958 File Offset: 0x00451B58
	public DependencyGraphClass<T>.GClass1660 RetainSeparate(IEnumerable<string> keys, [CanBeNull] IProgress<float> progress, CancellationToken ct = default(CancellationToken))
	{
		List<GClass1662<T>> list = new List<GClass1662<T>>();
		Dictionary<string, DependencyGraphClass<T>.GClass1661> dictionary = new Dictionary<string, DependencyGraphClass<T>.GClass1661>();
		foreach (string key in keys)
		{
			list.Clear();
			DependencyGraphClass<T>.smethod_0(this.GetNode(key), list);
			DependencyGraphClass<T>.GClass1661 value = new DependencyGraphClass<T>.GClass1661(this, list, null, ct);
			dictionary.Add(key, value);
			this.List_2.AddRange(list);
		}
		DependencyGraphClass<T>.GClass1660 gclass = new DependencyGraphClass<T>.GClass1660(dictionary, progress, ct);
		this.List_1.AddRange(dictionary.Values);
		this.List_1.Add(gclass);
		return gclass;
	}

	// Token: 0x06007470 RID: 29808 RVA: 0x00453A04 File Offset: 0x00451C04
	public Task<DependencyGraphClass<T>.GClass1660> RetainSeparateAsync(IEnumerable<string> keys, [CanBeNull] IProgress<float> progress, CancellationToken ct = default(CancellationToken))
	{
		DependencyGraphClass<T>.Struct270 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder<DependencyGraphClass<T>.GClass1660>.Create();
		@struct.gclass1658_0 = this;
		@struct.keys = keys;
		@struct.progress = progress;
		@struct.ct = ct;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<DependencyGraphClass<T>.Struct270>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x06007471 RID: 29809 RVA: 0x001C6129 File Offset: 0x001C4329
	public void method_0(ICollection<GClass1662<T>> nodes)
	{
		this.List_3.AddRange(nodes);
	}

	// Token: 0x06007472 RID: 29810 RVA: 0x00453A60 File Offset: 0x00451C60
	public static void smethod_2(List<GClass1662<T>> input, List<GClass1662<T>> temp, List<GClass1662<T>> output, [CanBeNull] Func<string, bool> shouldExclude)
	{
		while (input.Count > 0)
		{
			temp.AddRange(input);
			input.Clear();
			foreach (GClass1662<T> gclass in temp)
			{
				if (shouldExclude != null)
				{
					T data = gclass.Data;
					if (shouldExclude(data.Key))
					{
						continue;
					}
				}
				output.Add(gclass);
				input.AddRange(gclass.Dependencies);
			}
			temp.Clear();
		}
	}

	// Token: 0x06007473 RID: 29811 RVA: 0x00453AFC File Offset: 0x00451CFC
	public static void smethod_3(List<GClass1662<T>> retains, List<GClass1662<T>> releases, List<GClass1662<T>> refCountChanges)
	{
		foreach (GClass1662<T> gclass in retains)
		{
			gclass.RefCount++;
		}
		foreach (GClass1662<T> gclass2 in releases)
		{
			gclass2.RefCount--;
		}
		refCountChanges.AddRange(retains);
		refCountChanges.AddRange(releases);
	}

	// Token: 0x06007474 RID: 29812 RVA: 0x00453BA4 File Offset: 0x00451DA4
	public static void smethod_4(List<GClass1662<T>> refCountChanges, List<GClass1662<T>> pendingLoads, List<GClass1662<T>> pendingUnloads)
	{
		foreach (GClass1662<T> gclass in refCountChanges)
		{
			int refCount = gclass.RefCount;
			T data = gclass.Data;
			ELoadState value = data.LoadState.Value;
			if (refCount > 0)
			{
				if ((value == ELoadState.Unloaded || value == ELoadState.Unloading || value == ELoadState.Failed) && !pendingLoads.Contains(gclass))
				{
					pendingLoads.Add(gclass);
				}
			}
			else if (refCount == 0)
			{
				pendingLoads.Remove(gclass);
				if (value != ELoadState.Unloaded && value != ELoadState.Unloading)
				{
					data = gclass.Data;
					data.Unload();
					if (gclass.Dependencies.Length != 0)
					{
						pendingUnloads.Add(gclass);
					}
				}
			}
			else if (gclass.RefCount < 0)
			{
				string format = "Ref less than zero. {0}: {1}";
				data = gclass.Data;
				throw new Exception(string.Format(format, data.Key, gclass.RefCount));
			}
		}
	}

	// Token: 0x06007475 RID: 29813 RVA: 0x00453CAC File Offset: 0x00451EAC
	public static void smethod_5(List<GClass1662<T>> pendingLoads)
	{
		for (int i = pendingLoads.Count - 1; i >= 0; i--)
		{
			GClass1662<T> gclass = pendingLoads[i];
			T data = gclass.Data;
			if (data.LoadState.Value == ELoadState.Unloaded)
			{
				bool flag = true;
				GClass1662<T>[] dependencies = gclass.Dependencies;
				int j = 0;
				while (j < dependencies.Length)
				{
					data = dependencies[j].Data;
					ELoadState value = data.LoadState.Value;
					if (value != ELoadState.Unloaded)
					{
						if (value != ELoadState.Loading)
						{
							j++;
							continue;
						}
					}
					flag = false;
					IL_81:
					if (flag)
					{
						data = gclass.Data;
						data.Load();
						pendingLoads.RemoveAt(i);
						dependencies = gclass.Dependencies;
						for (j = 0; j < dependencies.Length; j++)
						{
							dependencies[j].RefCount++;
						}
						goto IL_CC;
					}
					goto IL_CC;
				}
				goto IL_81;
			}
			IL_CC:;
		}
	}

	// Token: 0x06007476 RID: 29814 RVA: 0x00453D90 File Offset: 0x00451F90
	public static void smethod_6(List<GClass1662<T>> pendingUnloads, List<GClass1662<T>> refCountChanges)
	{
		for (int i = pendingUnloads.Count - 1; i >= 0; i--)
		{
			GClass1662<T> gclass = pendingUnloads[i];
			T data = gclass.Data;
			if (data.LoadState.Value == ELoadState.Unloaded)
			{
				foreach (GClass1662<T> gclass2 in gclass.Dependencies)
				{
					gclass2.RefCount--;
					refCountChanges.Add(gclass2);
				}
				pendingUnloads.RemoveAt(i);
			}
		}
	}

	// Token: 0x06007477 RID: 29815 RVA: 0x00453E14 File Offset: 0x00452014
	public void Update()
	{
		foreach (DependencyGraphClass<T>.GClass1659 item in this.List_1)
		{
			this.List_0.Add(item);
		}
		this.List_1.Clear();
		if (this.List_0.Count > 0)
		{
			foreach (DependencyGraphClass<T>.GClass1659 gclass in this.List_0)
			{
				gclass.vmethod_0();
			}
			for (int i = this.List_0.Count - 1; i >= 0; i--)
			{
				if (!this.List_0[i].Boolean_0)
				{
					this.List_0.RemoveAt(i);
				}
			}
		}
		if (this.List_4.Count > 0 || this.List_2.Count > 0 || this.List_3.Count > 0)
		{
			DependencyGraphClass<T>.smethod_3(this.List_2, this.List_3, this.List_4);
			DependencyGraphClass<T>.smethod_4(this.List_4, this.List_5, this.List_6);
			this.List_2.Clear();
			this.List_3.Clear();
			this.List_4.Clear();
		}
		DependencyGraphClass<T>.smethod_5(this.List_5);
		DependencyGraphClass<T>.smethod_6(this.List_6, this.List_4);
	}

	// Token: 0x06007478 RID: 29816 RVA: 0x00453F94 File Offset: 0x00452194
	public GClass1662<T> GetNode([NotNull] string key)
	{
		if (string.IsNullOrEmpty(key))
		{
			GClass716.Instance.LogError("Bundle key is null or empty", Array.Empty<object>());
			return this.GetDefaultNode();
		}
		GClass1662<T> result;
		if (this.Nodes.TryGetValue(key, out result))
		{
			return result;
		}
		GClass716.Instance.LogError("Error: Bundle {0} not found in manifest", new object[]
		{
			key
		});
		return this.GetDefaultNode();
	}

	// Token: 0x06007479 RID: 29817 RVA: 0x001C6137 File Offset: 0x001C4337
	public GClass1662<T> GetDefaultNode()
	{
		return this.Nodes[this.String_0];
	}

	// Token: 0x04006444 RID: 25668
	public readonly Dictionary<string, GClass1662<T>> Nodes;

	// Token: 0x04006445 RID: 25669
	[NonSerialized]
	public string String_0;

	// Token: 0x04006446 RID: 25670
	[NonSerialized]
	public static int Int_0 = 55;

	// Token: 0x04006447 RID: 25671
	[NonSerialized]
	public static int Int_1 = 0;

	// Token: 0x04006448 RID: 25672
	[NonSerialized]
	public List<DependencyGraphClass<T>.GClass1659> List_0 = new List<DependencyGraphClass<T>.GClass1659>(1024);

	// Token: 0x04006449 RID: 25673
	[NonSerialized]
	public List<DependencyGraphClass<T>.GClass1659> List_1 = new List<DependencyGraphClass<T>.GClass1659>(1024);

	// Token: 0x0400644A RID: 25674
	[NonSerialized]
	public List<GClass1662<T>> List_2 = new List<GClass1662<T>>(1024);

	// Token: 0x0400644B RID: 25675
	[NonSerialized]
	public List<GClass1662<T>> List_3 = new List<GClass1662<T>>(1024);

	// Token: 0x0400644C RID: 25676
	[NonSerialized]
	public List<GClass1662<T>> List_4 = new List<GClass1662<T>>(1024);

	// Token: 0x0400644D RID: 25677
	[NonSerialized]
	public List<GClass1662<T>> List_5 = new List<GClass1662<T>>(1024);

	// Token: 0x0400644E RID: 25678
	[NonSerialized]
	public List<GClass1662<T>> List_6 = new List<GClass1662<T>>(1024);

	// Token: 0x0200285B RID: 10331
	public abstract class GClass1659
	{
		// Token: 0x06011FCA RID: 73674 RVA: 0x0023B757 File Offset: 0x00239957
		public GClass1659([CanBeNull] IProgress<float> progressReporter)
		{
			this.Iprogress_0 = progressReporter;
		}

		// Token: 0x17002ED1 RID: 11985
		// (get) Token: 0x06011FCB RID: 73675 RVA: 0x0023B771 File Offset: 0x00239971
		public Task LoadingJob
		{
			get
			{
				return this.TaskCompletionSource_0.Task;
			}
		}

		// Token: 0x17002ED2 RID: 11986
		// (get) Token: 0x06011FCC RID: 73676 RVA: 0x0023B77E File Offset: 0x0023997E
		// (set) Token: 0x06011FCD RID: 73677 RVA: 0x0023B786 File Offset: 0x00239986
		public bool Finished { get; set; }

		// Token: 0x17002ED3 RID: 11987
		// (get) Token: 0x06011FCE RID: 73678 RVA: 0x0023B78F File Offset: 0x0023998F
		// (set) Token: 0x06011FCF RID: 73679 RVA: 0x0023B797 File Offset: 0x00239997
		public float Progress { get; set; }

		// Token: 0x17002ED4 RID: 11988
		// (get) Token: 0x06011FD0 RID: 73680 RVA: 0x0023B7A0 File Offset: 0x002399A0
		public bool Boolean_0
		{
			get
			{
				return !this.Finished && !this.Bool_0;
			}
		}

		// Token: 0x06011FD1 RID: 73681 RVA: 0x0023B7B5 File Offset: 0x002399B5
		public void Release()
		{
			if (this.Bool_0)
			{
				GClass716.Instance.LogError("Trying to release Token that's already released: {0}", new object[]
				{
					this
				});
				return;
			}
			this.Bool_0 = true;
			this.ReleaseInternal();
		}

		// Token: 0x06011FD2 RID: 73682
		public abstract void ReleaseInternal();

		// Token: 0x06011FD3 RID: 73683
		public abstract void vmethod_0();

		// Token: 0x0400E80F RID: 59407
		[NonSerialized]
		public TaskCompletionSource<object> TaskCompletionSource_0 = new TaskCompletionSource<object>();

		// Token: 0x0400E810 RID: 59408
		[CanBeNull]
		[NonSerialized]
		public IProgress<float> Iprogress_0;

		// Token: 0x0400E811 RID: 59409
		[NonSerialized]
		public bool Bool_0;

		// Token: 0x0400E812 RID: 59410
		[CompilerGenerated]
		[NonSerialized]
		public bool Bool_1;

		// Token: 0x0400E813 RID: 59411
		[CompilerGenerated]
		[NonSerialized]
		public float Float_0;
	}

	// Token: 0x0200285C RID: 10332
	public class GClass1660 : DependencyGraphClass<T>.GClass1659
	{
		// Token: 0x17002ED5 RID: 11989
		// (get) Token: 0x06011FD4 RID: 73684 RVA: 0x0023B7E6 File Offset: 0x002399E6
		// (set) Token: 0x06011FD5 RID: 73685 RVA: 0x0023B7EE File Offset: 0x002399EE
		public Dictionary<string, DependencyGraphClass<T>.GClass1661> TokenDict { get; set; }

		// Token: 0x06011FD6 RID: 73686 RVA: 0x00678A50 File Offset: 0x00676C50
		public GClass1660(Dictionary<string, DependencyGraphClass<T>.GClass1661> tokens, [CanBeNull] IProgress<float> progressReporter, CancellationToken cancellationToken) : base(progressReporter)
		{
			this.CancellationToken_0 = cancellationToken;
			this.TokenDict = tokens;
			foreach (DependencyGraphClass<T>.GClass1661 gclass in this.TokenDict.Values)
			{
				foreach (GClass1662<T> item in gclass.List_0)
				{
					this.HashSet_0.Add(item);
				}
			}
		}

		// Token: 0x06011FD7 RID: 73687 RVA: 0x0023B7F7 File Offset: 0x002399F7
		public override void ReleaseInternal()
		{
			this.TokenDict.Values.ForEach(new Action<DependencyGraphClass<T>.GClass1661>(DependencyGraphClass<T>.GClass1660.Class1052.class1052_0.method_0));
		}

		// Token: 0x06011FD8 RID: 73688 RVA: 0x00678B0C File Offset: 0x00676D0C
		public override void vmethod_0()
		{
			if (this.Bool_0 || base.Finished)
			{
				return;
			}
			if (this.CancellationToken_0.IsCancellationRequested)
			{
				base.Release();
				this.TaskCompletionSource_0.SetException(new OperationCanceledException());
				return;
			}
			float num = 0f;
			bool flag = true;
			foreach (GClass1662<T> gclass in this.HashSet_0)
			{
				float num2 = num;
				T data = gclass.Data;
				num = num2 + data.Progress;
				data = gclass.Data;
				ELoadState value = data.LoadState.Value;
				if (value != ELoadState.Loaded && value != ELoadState.Failed)
				{
					flag = false;
				}
			}
			base.Progress = num / (float)this.HashSet_0.Count;
			IProgress<float> iprogress_ = this.Iprogress_0;
			if (iprogress_ != null)
			{
				iprogress_.Report(base.Progress);
			}
			if (flag)
			{
				base.Finished = true;
				this.TaskCompletionSource_0.SetResult(true);
			}
		}

		// Token: 0x0400E814 RID: 59412
		[NonSerialized]
		public CancellationToken CancellationToken_0;

		// Token: 0x0400E815 RID: 59413
		[CompilerGenerated]
		[NonSerialized]
		public Dictionary<string, DependencyGraphClass<T>.GClass1661> Dictionary_0;

		// Token: 0x0400E816 RID: 59414
		[NonSerialized]
		public HashSet<GClass1662<T>> HashSet_0 = new HashSet<GClass1662<T>>();

		// Token: 0x02003980 RID: 14720
		[CompilerGenerated]
		[Serializable]
		public class Class1052
		{
			// Token: 0x06015AB4 RID: 88756 RVA: 0x00263EB2 File Offset: 0x002620B2
			public void method_0(DependencyGraphClass<T>.GClass1661 x)
			{
				if (x.Boolean_0)
				{
					x.Release();
				}
			}

			// Token: 0x040127BC RID: 75708
			public static readonly DependencyGraphClass<T>.GClass1660.Class1052 class1052_0 = new DependencyGraphClass<T>.GClass1660.Class1052();

			// Token: 0x040127BD RID: 75709
			public static Action<DependencyGraphClass<T>.GClass1661> action_0;
		}
	}

	// Token: 0x0200285D RID: 10333
	public class GClass1661 : DependencyGraphClass<T>.GClass1659
	{
		// Token: 0x06011FD9 RID: 73689 RVA: 0x0023B829 File Offset: 0x00239A29
		public GClass1661(DependencyGraphClass<T> graph, List<GClass1662<T>> nodes, [CanBeNull] IProgress<float> progressReporter, CancellationToken cancellationToken) : base(progressReporter)
		{
			this.Gclass1658_0 = graph;
			this.List_0 = new List<GClass1662<T>>(nodes);
			this.CancellationToken_0 = cancellationToken;
		}

		// Token: 0x06011FDA RID: 73690 RVA: 0x0023B84D File Offset: 0x00239A4D
		public override void ReleaseInternal()
		{
			this.Gclass1658_0.method_0(this.List_0);
		}

		// Token: 0x06011FDB RID: 73691 RVA: 0x00678C24 File Offset: 0x00676E24
		public override void vmethod_0()
		{
			if (this.Bool_0 || base.Finished)
			{
				return;
			}
			CancellationToken cancellationToken_ = this.CancellationToken_0;
			if (cancellationToken_.IsCancellationRequested)
			{
				base.Release();
				this.TaskCompletionSource_0.SetException(new OperationCanceledException());
				return;
			}
			float num = 0f;
			bool flag = true;
			foreach (GClass1662<T> gclass in this.List_0)
			{
				float num2 = num;
				T data = gclass.Data;
				num = num2 + data.Progress;
				data = gclass.Data;
				ELoadState value = data.LoadState.Value;
				if (value != ELoadState.Loaded && value != ELoadState.Failed)
				{
					flag = false;
				}
			}
			base.Progress = num / (float)this.List_0.Count;
			IProgress<float> iprogress_ = this.Iprogress_0;
			if (iprogress_ != null)
			{
				iprogress_.Report(base.Progress);
			}
			if (flag)
			{
				base.Finished = true;
				this.TaskCompletionSource_0.SetResult(true);
			}
		}

		// Token: 0x06011FDC RID: 73692 RVA: 0x0023B860 File Offset: 0x00239A60
		public override string ToString()
		{
			return "Token: " + string.Join(", ", this.List_0.Select(new Func<GClass1662<T>, string>(DependencyGraphClass<T>.GClass1661.Class1053.class1053_0.method_0)));
		}

		// Token: 0x0400E817 RID: 59415
		[NonSerialized]
		public List<GClass1662<T>> List_0;

		// Token: 0x0400E818 RID: 59416
		[NonSerialized]
		public CancellationToken CancellationToken_0;

		// Token: 0x0400E819 RID: 59417
		[NonSerialized]
		public DependencyGraphClass<T> Gclass1658_0;

		// Token: 0x02003981 RID: 14721
		[CompilerGenerated]
		[Serializable]
		public class Class1053
		{
			// Token: 0x06015AB7 RID: 88759 RVA: 0x007231DC File Offset: 0x007213DC
			public string method_0(GClass1662<T> node)
			{
				T data = node.Data;
				return data.Key;
			}

			// Token: 0x040127BE RID: 75710
			public static readonly DependencyGraphClass<T>.GClass1661.Class1053 class1053_0 = new DependencyGraphClass<T>.GClass1661.Class1053();

			// Token: 0x040127BF RID: 75711
			public static Func<GClass1662<T>, string> func_0;
		}
	}

	// Token: 0x0200285E RID: 10334
	[CompilerGenerated]
	public class Class1054
	{
		// Token: 0x0400E81A RID: 59418
		public Func<string, bool> shouldExclude;

		// Token: 0x0400E81B RID: 59419
		public DependencyGraphClass<T> gclass1658_0;
	}

	// Token: 0x0200285F RID: 10335
	[CompilerGenerated]
	public class Class1055
	{
		// Token: 0x06011FDF RID: 73695 RVA: 0x00678D40 File Offset: 0x00676F40
		public IEnumerable<GClass1662<T>> method_0(string x)
		{
			if (this.class1054_0.shouldExclude != null && this.class1054_0.shouldExclude(x))
			{
				return Enumerable.Empty<GClass1662<T>>();
			}
			if (!this.class1054_0.gclass1658_0.Nodes.ContainsKey(x))
			{
				GClass716.Instance.LogError(string.Concat(new string[]
				{
					"Bundle \"",
					this.loadable.Key,
					"\" has dependency \"",
					x,
					"\" that was not found in manifest"
				}), Array.Empty<object>());
				return Enumerable.Empty<GClass1662<T>>();
			}
			return Enumerable.Repeat<GClass1662<T>>(this.class1054_0.gclass1658_0.Nodes[x], 1);
		}

		// Token: 0x0400E81C RID: 59420
		public T loadable;

		// Token: 0x0400E81D RID: 59421
		public DependencyGraphClass<T>.Class1054 class1054_0;
	}
}
