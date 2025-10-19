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

// Token: 0x02001B3B RID: 6971
public class GClass3524 : BaseInventoryOperationClass, GInterface439, GInterface438
{
	// Token: 0x17002433 RID: 9267
	// (get) Token: 0x0600D38F RID: 54159 RVA: 0x00203EFD File Offset: 0x002020FD
	public IEnumerable<Item> Items
	{
		get
		{
			GClass3524.Class2513 @class = new GClass3524.Class2513(-2);
			@class.gclass3524_0 = this;
			return @class;
		}
	}

	// Token: 0x0600D390 RID: 54160 RVA: 0x00203F0D File Offset: 0x0020210D
	public GClass3524(ushort operationId, IReadOnlyCollection<Item> removedItems, IReadOnlyDictionary<Item, ItemAddress> newItems, IReadOnlyDictionary<Item, ItemAddress> movedItems, IReadOnlyDictionary<GInterface171, GClass1802> changedItems, BaseDescriptorClass internalOperationDescriptor, IPlayer player) : base(operationId, player.InventoryController)
	{
		this.IreadOnlyCollection_0 = removedItems;
		this.IreadOnlyDictionary_0 = newItems;
		this.IreadOnlyDictionary_1 = movedItems;
		this.IreadOnlyDictionary_2 = changedItems;
		this.Iplayer_0 = player;
		this.BaseDescriptorClass = internalOperationDescriptor;
	}

	// Token: 0x0600D391 RID: 54161 RVA: 0x0056EC38 File Offset: 0x0056CE38
	public override void ExecuteInternal(Callback callback)
	{
		GClass3524.Class2512 @class = new GClass3524.Class2512();
		@class.callback = callback;
		this.method_3().ContinueWith(new Action<Task<IResult>>(@class.method_0), TaskContinuationOptions.ExecuteSynchronously).HandleExceptions();
	}

	// Token: 0x0600D392 RID: 54162 RVA: 0x0056EC74 File Offset: 0x0056CE74
	public Task<IResult> method_3()
	{
		GClass3524.Struct926 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder<IResult>.Create();
		@struct.gclass3524_0 = this;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<GClass3524.Struct926>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x0600D393 RID: 54163 RVA: 0x0056ECB8 File Offset: 0x0056CEB8
	public static Task smethod_4(Item item)
	{
		ResourceKey[] resources = item.GetAllItems().SelectMany(new Func<Item, IEnumerable<ResourceKey>>(GClass3524.Class2511.class2511_0.method_0)).ToArray<ResourceKey>();
		return Singleton<PoolManagerClass>.Instance.LoadBundlesAndCreatePools(PoolManagerClass.PoolsCategory.Raid, PoolManagerClass.AssemblyType.Online, resources, JobPriorityClass.Immediate, null, default(CancellationToken));
	}

	// Token: 0x0600D394 RID: 54164 RVA: 0x0056ED14 File Offset: 0x0056CF14
	public override void Dispose()
	{
		foreach (IRaiseEvents raiseEvents in this.List_0.EmptyIfNull<IRaiseEvents>())
		{
			raiseEvents.RaiseEvents(this.TraderControllerClass, base.CommandStatus_0);
		}
		BaseInventoryOperationClass baseInventoryOperationClass = this.BaseInventoryOperationClass;
		if (baseInventoryOperationClass == null)
		{
			return;
		}
		baseInventoryOperationClass.Dispose();
	}

	// Token: 0x0600D395 RID: 54165 RVA: 0x00203F4B File Offset: 0x0020214B
	public override BaseDescriptorClass ToDescriptor()
	{
		throw new GException21(this);
	}

	// Token: 0x0600D396 RID: 54166 RVA: 0x00203F53 File Offset: 0x00202153
	public override GClass3471 ToBaseInventoryCommand(string ownerId)
	{
		throw new GException21(this);
	}

	// Token: 0x0600D397 RID: 54167 RVA: 0x0056ED80 File Offset: 0x0056CF80
	[CompilerGenerated]
	public IResult method_4<T>(GStruct154<T> operationResult, ref GClass3524.Struct925 struct925_0) where T : IRaiseEvents
	{
		if (operationResult.Failed)
		{
			struct925_0.result = operationResult.ToResult();
			return struct925_0.result;
		}
		this.List_0 = this.List_0.AddElement(operationResult.Value);
		return SuccessfulResult.New;
	}

	// Token: 0x0400A36A RID: 41834
	[CanBeNull]
	[NonSerialized]
	public IReadOnlyCollection<Item> IreadOnlyCollection_0;

	// Token: 0x0400A36B RID: 41835
	[CanBeNull]
	[NonSerialized]
	public IReadOnlyDictionary<Item, ItemAddress> IreadOnlyDictionary_0;

	// Token: 0x0400A36C RID: 41836
	[CanBeNull]
	[NonSerialized]
	public IReadOnlyDictionary<Item, ItemAddress> IreadOnlyDictionary_1;

	// Token: 0x0400A36D RID: 41837
	[CanBeNull]
	[NonSerialized]
	public IReadOnlyDictionary<GInterface171, GClass1802> IreadOnlyDictionary_2;

	// Token: 0x0400A36E RID: 41838
	[NonSerialized]
	public IPlayer Iplayer_0;

	// Token: 0x0400A36F RID: 41839
	[NonSerialized]
	public BaseDescriptorClass BaseDescriptorClass;

	// Token: 0x0400A370 RID: 41840
	[NonSerialized]
	public BaseInventoryOperationClass BaseInventoryOperationClass;

	// Token: 0x0400A371 RID: 41841
	[NonSerialized]
	public List<IRaiseEvents> List_0;

	// Token: 0x02003234 RID: 12852
	[CompilerGenerated]
	[Serializable]
	public class Class2511
	{
		// Token: 0x060143C1 RID: 82881 RVA: 0x0025419C File Offset: 0x0025239C
		public IEnumerable<ResourceKey> method_0(Item x)
		{
			return x.Template.AllResources;
		}

		// Token: 0x04010E1E RID: 69150
		public static readonly GClass3524.Class2511 class2511_0 = new GClass3524.Class2511();

		// Token: 0x04010E1F RID: 69151
		public static Func<Item, IEnumerable<ResourceKey>> func_0;
	}

	// Token: 0x02003235 RID: 12853
	[CompilerGenerated]
	public class Class2512
	{
		// Token: 0x060143C3 RID: 82883 RVA: 0x002541B1 File Offset: 0x002523B1
		public void method_0(Task<IResult> task)
		{
			this.callback(task.Result);
		}

		// Token: 0x04010E20 RID: 69152
		public Callback callback;
	}

	// Token: 0x02003236 RID: 12854
	[CompilerGenerated]
	[StructLayout(LayoutKind.Auto)]
	public struct Struct925
	{
		// Token: 0x04010E21 RID: 69153
		public IResult result;

		// Token: 0x04010E22 RID: 69154
		public GClass3524 gclass3524_0;
	}
}
