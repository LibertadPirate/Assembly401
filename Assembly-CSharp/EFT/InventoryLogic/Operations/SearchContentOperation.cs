using System;

namespace EFT.InventoryLogic.Operations
{
	// Token: 0x02001B25 RID: 6949
	public abstract class SearchContentOperation : BaseInventoryOperationClass
	{
		// Token: 0x0600D2F6 RID: 54006 RVA: 0x00203706 File Offset: 0x00201906
		public SearchContentOperation(ushort id, TraderControllerClass controller, SearchableItemItemClass item) : base(id, controller)
		{
			this.Item = item;
			this.method_3();
		}

		// Token: 0x0600D2F7 RID: 54007 RVA: 0x0020371D File Offset: 0x0020191D
		public void method_3()
		{
			this.StartTime = EFTDateTimeClass.UtcNow;
		}

		// Token: 0x0600D2F8 RID: 54008
		public abstract void Terminate();

		// Token: 0x0600D2F9 RID: 54009 RVA: 0x0056D940 File Offset: 0x0056BB40
		public override string ToString()
		{
			return string.Format("{0} Searcher: {1}, Context: {2}, Item: {3}", new object[]
			{
				base.ToString(),
				this.TraderControllerClass.ID,
				this.TraderControllerClass.Name,
				this.Item.ToFullString()
			});
		}

		// Token: 0x0600D2FA RID: 54010 RVA: 0x0020372A File Offset: 0x0020192A
		public override void Dispose()
		{
		}

		// Token: 0x0600D2FB RID: 54011 RVA: 0x0020372C File Offset: 0x0020192C
		public override BaseDescriptorClass ToDescriptor()
		{
			return new GClass2002
			{
				Operation = this,
				ItemId = this.Item.Id
			};
		}

		// Token: 0x0600D2FC RID: 54012 RVA: 0x00203750 File Offset: 0x00201950
		public override GClass3471 ToBaseInventoryCommand(string ownerId)
		{
			throw new GException23(this);
		}

		// Token: 0x1700240B RID: 9227
		// (get) Token: 0x0600D2FD RID: 54013 RVA: 0x00203758 File Offset: 0x00201958
		// (set) Token: 0x0600D2FE RID: 54014 RVA: 0x00203760 File Offset: 0x00201960
		public DateTime StartTime { get; set; }

		// Token: 0x0400A31B RID: 41755
		[NonSerialized]
		public SearchableItemItemClass Item;
	}
}
