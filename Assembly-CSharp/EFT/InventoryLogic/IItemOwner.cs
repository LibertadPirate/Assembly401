using System;
using System.Collections.Generic;
using Comfort.Common;
using JetBrains.Annotations;

namespace EFT.InventoryLogic
{
	// Token: 0x02001A35 RID: 6709
	public interface IItemOwner : IContainer, IItemContainer
	{
		// Token: 0x14000360 RID: 864
		// (add) Token: 0x0600CCFE RID: 52478
		// (remove) Token: 0x0600CCFF RID: 52479
		event Action<GEventArgs2> AddItemEvent;

		// Token: 0x14000361 RID: 865
		// (add) Token: 0x0600CD00 RID: 52480
		// (remove) Token: 0x0600CD01 RID: 52481
		event Action<GEventArgs3> RemoveItemEvent;

		// Token: 0x14000362 RID: 866
		// (add) Token: 0x0600CD02 RID: 52482
		// (remove) Token: 0x0600CD03 RID: 52483
		event Action<GEventArgs6> PlayerExamineEvent;

		// Token: 0x14000363 RID: 867
		// (add) Token: 0x0600CD04 RID: 52484
		// (remove) Token: 0x0600CD05 RID: 52485
		event Action<GEventArgs14> CreateMapMarkerEvent;

		// Token: 0x14000364 RID: 868
		// (add) Token: 0x0600CD06 RID: 52486
		// (remove) Token: 0x0600CD07 RID: 52487
		event Action<GEventArgs15> EditMapMarkerEvent;

		// Token: 0x14000365 RID: 869
		// (add) Token: 0x0600CD08 RID: 52488
		// (remove) Token: 0x0600CD09 RID: 52489
		event Action<GEventArgs16> DeleteMapMarkerEvent;

		// Token: 0x14000366 RID: 870
		// (add) Token: 0x0600CD0A RID: 52490
		// (remove) Token: 0x0600CD0B RID: 52491
		event Action<GEventArgs18> RefreshItemEvent;

		// Token: 0x14000367 RID: 871
		// (add) Token: 0x0600CD0C RID: 52492
		// (remove) Token: 0x0600CD0D RID: 52493
		event Action<GEventArgs1> ActiveEventsChanged;

		// Token: 0x170022E8 RID: 8936
		// (get) Token: 0x0600CD0E RID: 52494
		Item RootItem { get; }

		// Token: 0x170022E9 RID: 8937
		// (get) Token: 0x0600CD0F RID: 52495
		bool InboundTransfer { get; }

		// Token: 0x170022EA RID: 8938
		// (get) Token: 0x0600CD10 RID: 52496
		// (set) Token: 0x0600CD11 RID: 52497
		bool Locked { get; set; }

		// Token: 0x170022EB RID: 8939
		// (get) Token: 0x0600CD12 RID: 52498
		string ContainerName { get; }

		// Token: 0x170022EC RID: 8940
		// (get) Token: 0x0600CD13 RID: 52499
		EOwnerType OwnerType { get; }

		// Token: 0x170022ED RID: 8941
		// (get) Token: 0x0600CD14 RID: 52500
		ISearchController SearchController { get; }

		// Token: 0x0600CD15 RID: 52501
		void InProcess(Item item, ItemAddress to, bool succeed, GInterface438 operation, Callback callback);

		// Token: 0x0600CD16 RID: 52502
		void OutProcess(Item item, ItemAddress from, ItemAddress to, GInterface438 operation, Callback callback);

		// Token: 0x0600CD17 RID: 52503
		void RaiseAddEvent(GEventArgs2 args);

		// Token: 0x0600CD18 RID: 52504
		void RaiseRemoveEvent(GEventArgs3 args);

		// Token: 0x0600CD19 RID: 52505
		void RaiseExamineEvent(GEventArgs6 args);

		// Token: 0x0600CD1A RID: 52506
		void RaiseLoadMagazineEvent(GEventArgs7 args);

		// Token: 0x0600CD1B RID: 52507
		void RaiseUnloadMagazineEvent(GEventArgs8 args);

		// Token: 0x0600CD1C RID: 52508
		void RaiseInventoryCheckMagazine(MagazineItemClass item, float time, bool status);

		// Token: 0x0600CD1D RID: 52509
		void RaiseEvent(GEventArgs18 args);

		// Token: 0x0600CD1E RID: 52510
		void RaiseEvent(GEventArgs13 args);

		// Token: 0x0600CD1F RID: 52511
		void RaiseBindItemEvent(GEventArgs11 args);

		// Token: 0x0600CD20 RID: 52512
		void RaiseUnbindItemEvent(GEventArgs12 args);

		// Token: 0x0600CD21 RID: 52513
		void RaiseCreateMapMarkerEvent(GEventArgs14 args);

		// Token: 0x0600CD22 RID: 52514
		void RaiseEditMapMarkerEvent(GEventArgs15 args);

		// Token: 0x0600CD23 RID: 52515
		void RaiseDeleteMapMarkerEvent(GEventArgs16 args);

		// Token: 0x0600CD24 RID: 52516
		void RegisterView(GInterface179 view);

		// Token: 0x0600CD25 RID: 52517
		void UnregisterView(GInterface179 view);

		// Token: 0x0600CD26 RID: 52518
		IEnumerable<T> SelectEvents<T>(Item item = null) where T : GEventArgs1;

		// Token: 0x0600CD27 RID: 52519
		IEnumerable<GEventArgs1> SelectEvents(Item item);

		// Token: 0x0600CD28 RID: 52520
		GStruct155 CheckItemAction(Item item, [CanBeNull] ItemAddress location);

		// Token: 0x0600CD29 RID: 52521
		bool HasForeignEvents(Item item, TraderControllerClass controller);

		// Token: 0x0600CD2A RID: 52522
		[CanBeNull]
		ItemAddress ToItemAddress(GClass1950 descriptor);
	}
}
