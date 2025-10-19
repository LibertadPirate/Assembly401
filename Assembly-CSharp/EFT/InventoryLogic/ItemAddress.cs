using System;

namespace EFT.InventoryLogic
{
	// Token: 0x02001A7A RID: 6778
	public abstract class ItemAddress
	{
		// Token: 0x17002335 RID: 9013
		// (get) Token: 0x0600CF20 RID: 53024
		public abstract string ContainerName { get; }

		// Token: 0x0600CF21 RID: 53025 RVA: 0x00200432 File Offset: 0x001FE632
		public ItemAddress(IContainer container)
		{
			this.Container = container;
		}

		// Token: 0x0600CF22 RID: 53026
		public abstract GStruct156<int> GetMaxAddCount(Item item);

		// Token: 0x0600CF23 RID: 53027
		public abstract GStruct154<GClass3414> Add(Item item, bool simulate);

		// Token: 0x0600CF24 RID: 53028
		public abstract GStruct154<GClass3414> AddWithoutRestrictions(Item item);

		// Token: 0x0600CF25 RID: 53029
		public abstract GStruct154<GClass3413> Remove(Item item, bool simulate);

		// Token: 0x0600CF26 RID: 53030
		public abstract GStruct154<GClass3413> RemoveWithoutRestrictions(Item item);

		// Token: 0x0600CF27 RID: 53031
		public abstract GClass1950 ToDescriptor();

		// Token: 0x0600CF28 RID: 53032 RVA: 0x00200441 File Offset: 0x001FE641
		public virtual bool IsSpecialSlotAddress()
		{
			return false;
		}

		// Token: 0x0600CF29 RID: 53033 RVA: 0x005636C8 File Offset: 0x005618C8
		public virtual GStruct155 CanAccept(Item item)
		{
			return default(GStruct155);
		}

		// Token: 0x0600CF2A RID: 53034 RVA: 0x005636E0 File Offset: 0x005618E0
		public virtual void RaiseAddEvent(Item item, CommandStatus status, IItemOwner controller)
		{
			using (GClass4062.BeginSampleWithToken("ItemLocations:24.RaiseAddEvent", "RaiseAddEvent"))
			{
				this.GetOwner().RaiseAddEvent(new GEventArgs2(item, this, status, controller));
				foreach (Item item2 in this.GetAllParentItems(false))
				{
					item2.ChildrenChanged.Invoke(item);
				}
			}
		}

		// Token: 0x0600CF2B RID: 53035 RVA: 0x00563770 File Offset: 0x00561970
		public virtual void RaiseRemoveEvent(Item item, CommandStatus status, IItemOwner owner)
		{
			this.GetOwner().RaiseRemoveEvent(new GEventArgs3(item, this, status, owner));
			foreach (Item item2 in this.GetAllParentItems(false))
			{
				item2.ChildrenChanged.Invoke(item);
			}
		}

		// Token: 0x0600CF2C RID: 53036 RVA: 0x005637D8 File Offset: 0x005619D8
		public override bool Equals(object obj)
		{
			if (this != obj)
			{
				ItemAddress itemAddress = obj as ItemAddress;
				return itemAddress != null && this.Container == itemAddress.Container;
			}
			return true;
		}

		// Token: 0x0600CF2D RID: 53037 RVA: 0x00200444 File Offset: 0x001FE644
		public override int GetHashCode()
		{
			return this.Container.GetHashCode();
		}

		// Token: 0x0600CF2E RID: 53038 RVA: 0x00563808 File Offset: 0x00561A08
		public virtual int GetHashSum()
		{
			int num = 2777 * this.Container.ID.GetHashCode();
			Item parentItem = this.Container.ParentItem;
			MongoID? mongoID = (parentItem != null) ? new MongoID?(parentItem.TemplateId) : null;
			if (mongoID != null)
			{
				num += 7901 * mongoID.GetHashCode();
			}
			return num;
		}

		// Token: 0x0400A156 RID: 41302
		public readonly IContainer Container;
	}
}
