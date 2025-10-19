using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using Comfort.Common;
using EFT;
using EFT.InventoryLogic;
using JetBrains.Annotations;

// Token: 0x02001B3E RID: 6974
public class GClass3527 : BaseInventoryOperationClass
{
	// Token: 0x0600D3A4 RID: 54180 RVA: 0x0020409E File Offset: 0x0020229E
	public GClass3527(ushort id, SearchableItemItemClass searchedItem, IReadOnlyDictionary<Item, ItemAddress> content, IReadOnlyCollection<Item> oldItems, bool instant, IPlayerSearchController searchController, TraderControllerClass controller) : base(id, controller)
	{
		this.SearchableItemItemClass = searchedItem;
		this.IreadOnlyDictionary_0 = content;
		this.IreadOnlyCollection_0 = oldItems;
		this.Bool_0 = instant;
		this.IplayerSearchController_0 = searchController;
	}

	// Token: 0x0600D3A5 RID: 54181 RVA: 0x0056EDD0 File Offset: 0x0056CFD0
	public override void ExecuteInternal(Callback callback)
	{
		GClass3527.Class2515 @class = new GClass3527.Class2515();
		@class.callback = callback;
		this.method_3().ContinueWith(new Action<Task<IResult>>(@class.method_0), TaskContinuationOptions.ExecuteSynchronously).HandleExceptions();
	}

	// Token: 0x0600D3A6 RID: 54182 RVA: 0x0056EE0C File Offset: 0x0056D00C
	public Task<IResult> method_3()
	{
		GClass3527.Struct928 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder<IResult>.Create();
		@struct.gclass3527_0 = this;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<GClass3527.Struct928>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x0600D3A7 RID: 54183 RVA: 0x002040CF File Offset: 0x002022CF
	public override BaseDescriptorClass ToDescriptor()
	{
		throw new GException21(this);
	}

	// Token: 0x0600D3A8 RID: 54184 RVA: 0x002040D7 File Offset: 0x002022D7
	public override GClass3471 ToBaseInventoryCommand(string ownerId)
	{
		throw new GException21(this);
	}

	// Token: 0x0600D3A9 RID: 54185 RVA: 0x0056EE50 File Offset: 0x0056D050
	public override void Dispose()
	{
		foreach (GInterface424 ginterface in this.List_0.EmptyIfNull<GInterface424>())
		{
			ginterface.RaiseEvents(this.TraderControllerClass, base.CommandStatus_0);
		}
	}

	// Token: 0x0600D3AA RID: 54186 RVA: 0x0056EEAC File Offset: 0x0056D0AC
	public static Task smethod_4(Item item)
	{
		ResourceKey[] resources = item.GetAllItems().SelectMany(new Func<Item, IEnumerable<ResourceKey>>(GClass3527.Class2514.class2514_0.method_0)).ToArray<ResourceKey>();
		return Singleton<PoolManagerClass>.Instance.LoadBundlesAndCreatePools(PoolManagerClass.PoolsCategory.Raid, PoolManagerClass.AssemblyType.Online, resources, JobPriorityClass.Immediate, null, default(CancellationToken));
	}

	// Token: 0x0600D3AB RID: 54187 RVA: 0x0056EF08 File Offset: 0x0056D108
	[CompilerGenerated]
	public IResult method_4<T>(GStruct154<T> operationResult, ref GClass3527.Struct927 struct927_0) where T : GInterface424
	{
		if (operationResult.Failed)
		{
			struct927_0.result = operationResult.ToResult();
			return struct927_0.result;
		}
		if (this.List_0 == null)
		{
			this.List_0 = new List<GInterface424>();
		}
		this.List_0.Add(operationResult.Value);
		T value = operationResult.Value;
		value.RaiseEvents(this.TraderControllerClass, CommandStatus.Begin);
		return SuccessfulResult.New;
	}

	// Token: 0x0400A377 RID: 41847
	[CanBeNull]
	[NonSerialized]
	public SearchableItemItemClass SearchableItemItemClass;

	// Token: 0x0400A378 RID: 41848
	[CanBeNull]
	[NonSerialized]
	public IReadOnlyDictionary<Item, ItemAddress> IreadOnlyDictionary_0;

	// Token: 0x0400A379 RID: 41849
	[CanBeNull]
	[NonSerialized]
	public IReadOnlyCollection<Item> IreadOnlyCollection_0;

	// Token: 0x0400A37A RID: 41850
	[NonSerialized]
	public bool Bool_0;

	// Token: 0x0400A37B RID: 41851
	[NonSerialized]
	public IPlayerSearchController IplayerSearchController_0;

	// Token: 0x0400A37C RID: 41852
	[NonSerialized]
	public List<GInterface424> List_0;

	// Token: 0x02003239 RID: 12857
	[CompilerGenerated]
	[Serializable]
	public class Class2514
	{
		// Token: 0x060143D4 RID: 82900 RVA: 0x0025428F File Offset: 0x0025248F
		public IEnumerable<ResourceKey> method_0(Item x)
		{
			return x.Template.AllResources;
		}

		// Token: 0x04010E30 RID: 69168
		public static readonly GClass3527.Class2514 class2514_0 = new GClass3527.Class2514();

		// Token: 0x04010E31 RID: 69169
		public static Func<Item, IEnumerable<ResourceKey>> func_0;
	}

	// Token: 0x0200323A RID: 12858
	[CompilerGenerated]
	public class Class2515
	{
		// Token: 0x060143D6 RID: 82902 RVA: 0x002542A4 File Offset: 0x002524A4
		public void method_0(Task<IResult> task)
		{
			this.callback(task.Result);
		}

		// Token: 0x04010E32 RID: 69170
		public Callback callback;
	}

	// Token: 0x0200323B RID: 12859
	[CompilerGenerated]
	[StructLayout(LayoutKind.Auto)]
	public struct Struct927
	{
		// Token: 0x04010E33 RID: 69171
		public IResult result;

		// Token: 0x04010E34 RID: 69172
		public GClass3527 gclass3527_0;
	}
}
