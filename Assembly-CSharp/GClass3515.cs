using System;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using Comfort.Common;
using EFT;
using EFT.InventoryLogic;
using EFT.InventoryLogic.Operations;
using UnityEngine;

// Token: 0x02001B26 RID: 6950
public abstract class GClass3515 : SearchContentOperation
{
	// Token: 0x1700240C RID: 9228
	// (get) Token: 0x0600D2FF RID: 54015 RVA: 0x00203769 File Offset: 0x00201969
	public bool Boolean_0
	{
		get
		{
			return this.CancellationTokenSource_0.IsCancellationRequested;
		}
	}

	// Token: 0x0600D300 RID: 54016 RVA: 0x0056D990 File Offset: 0x0056BB90
	public GClass3515(ushort id, TraderControllerClass controller, IPlayerSearchController searchController, Profile profile, SearchableItemItemClass item) : base(id, controller, item)
	{
		this.Profile_0 = profile;
		this.IplayerSearchController_0 = searchController;
		this.Bool_1 = !this.IplayerSearchController_0.IsSearched(this.Item);
		this.Bool_0 = (this.Bool_1 && UnityEngine.Random.Range(0f, 1f) < this.Profile_0.SkillsInfo.AttentionEliteLuckySearchValue);
	}

	// Token: 0x0600D301 RID: 54017 RVA: 0x0056DA10 File Offset: 0x0056BC10
	public override void ExecuteInternal(Callback callback)
	{
		GClass3515.Class2508 @class = new GClass3515.Class2508();
		@class.callback = callback;
		GStruct155 gstruct = InteractionsHandlerClass.CheckItemForLocked(this.Item);
		if (gstruct.Failed)
		{
			@class.callback(gstruct.ToResult());
			return;
		}
		this.method_4().ContinueWith(new Action<Task>(@class.method_0), TaskContinuationOptions.ExecuteSynchronously).HandleExceptions();
	}

	// Token: 0x0600D302 RID: 54018 RVA: 0x0056DA78 File Offset: 0x0056BC78
	public Task method_4()
	{
		GClass3515.Struct914 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
		@struct.gclass3515_0 = this;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<GClass3515.Struct914>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x0600D303 RID: 54019 RVA: 0x0056DABC File Offset: 0x0056BCBC
	public Task method_5()
	{
		GClass3515.Struct915 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
		@struct.gclass3515_0 = this;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<GClass3515.Struct915>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x0600D304 RID: 54020 RVA: 0x0056DB00 File Offset: 0x0056BD00
	public Task method_6()
	{
		GClass3515.Struct916 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
		@struct.gclass3515_0 = this;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<GClass3515.Struct916>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x0600D305 RID: 54021 RVA: 0x0056DB44 File Offset: 0x0056BD44
	public bool method_7(out Item unknownItem)
	{
		foreach (Item item in this.Item.GetFirstLevelItems())
		{
			if (!this.IplayerSearchController_0.IsItemKnown(item, null))
			{
				unknownItem = item;
				return true;
			}
		}
		unknownItem = null;
		return false;
	}

	// Token: 0x0600D306 RID: 54022 RVA: 0x00203776 File Offset: 0x00201976
	public virtual void SearchItem()
	{
		this.IplayerSearchController_0.SetItemAsSearched<SearchableItemItemClass>(this.Item);
	}

	// Token: 0x0600D307 RID: 54023 RVA: 0x00203789 File Offset: 0x00201989
	public virtual void DiscoverItem(Item item)
	{
		this.IplayerSearchController_0.SetItemAsKnown(item, true);
	}

	// Token: 0x0600D308 RID: 54024 RVA: 0x00203798 File Offset: 0x00201998
	public override void Terminate()
	{
		if (this.Boolean_0)
		{
			Debug.LogError("Search has already been terminated.");
			return;
		}
		this.CancellationTokenSource_0.Cancel(false);
		this.CancellationTokenSource_0.Dispose();
	}

	// Token: 0x0600D309 RID: 54025 RVA: 0x002037C4 File Offset: 0x002019C4
	public override void Dispose()
	{
		if (this.Boolean_0)
		{
			return;
		}
		this.CancellationTokenSource_0.Cancel(false);
		this.CancellationTokenSource_0.Dispose();
	}

	// Token: 0x0400A31D RID: 41757
	[NonSerialized]
	public bool Bool_0;

	// Token: 0x0400A31E RID: 41758
	[NonSerialized]
	public const int Int_0 = 2;

	// Token: 0x0400A31F RID: 41759
	[NonSerialized]
	public Profile Profile_0;

	// Token: 0x0400A320 RID: 41760
	[NonSerialized]
	public IPlayerSearchController IplayerSearchController_0;

	// Token: 0x0400A321 RID: 41761
	[NonSerialized]
	public bool Bool_1;

	// Token: 0x0400A322 RID: 41762
	[NonSerialized]
	public CancellationTokenSource CancellationTokenSource_0 = new CancellationTokenSource();

	// Token: 0x0200321C RID: 12828
	[CompilerGenerated]
	public class Class2508
	{
		// Token: 0x06014392 RID: 82834 RVA: 0x00253F36 File Offset: 0x00252136
		public void method_0(Task task)
		{
			this.callback.Succeed();
		}

		// Token: 0x04010DC9 RID: 69065
		public Callback callback;
	}
}
