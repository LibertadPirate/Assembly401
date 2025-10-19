using System;
using System.Runtime.CompilerServices;
using EFT;
using EFT.InventoryLogic;

// Token: 0x02001084 RID: 4228
public class SplitDescriptorClass : BaseDescriptorClass
{
	// Token: 0x06008463 RID: 33891 RVA: 0x004885AC File Offset: 0x004867AC
	public override GStruct152<BaseInventoryOperationClass> ToInventoryOperation(IPlayer player)
	{
		GStruct156<ItemAddress> gstruct = Player.ToItemAddress(this.From);
		if (gstruct.Failed)
		{
			return gstruct.Error;
		}
		GStruct156<ItemAddress> gstruct2 = Player.ToItemAddress(this.To);
		if (gstruct2.Failed)
		{
			return gstruct2.Error;
		}
		GStruct156<Item> gstruct3 = player.FindItemById(this.ItemId, true, true);
		if (gstruct3.Failed)
		{
			return gstruct3.Error;
		}
		if (!gstruct.Value.Equals(gstruct3.Value.Parent))
		{
			return new Player.GClass1538(gstruct3.Value, gstruct.Value);
		}
		IIdGenerator idGenerator = player.InventoryController;
		if (idGenerator is GClass3386)
		{
			idGenerator = new SplitDescriptorClass.Class1371(this.CloneId);
		}
		GStruct154<GClass3424> gstruct4 = InteractionsHandlerClass.SplitExact(gstruct3.Value, this.Count, gstruct2.Value, player.InventoryController, idGenerator, true);
		if (gstruct4.Failed)
		{
			return gstruct4.Error;
		}
		if (gstruct4.Value.ResultItem.Id != this.CloneId)
		{
			return new GClass1522("Cloned item ID desync. Expected ID: " + this.CloneId + ", real ID: " + gstruct4.Value.ResultItem.Id);
		}
		return new SplitOperationClass(base.OperationId, player.InventoryController, gstruct4.Value);
	}

	// Token: 0x06008464 RID: 33892 RVA: 0x0048871C File Offset: 0x0048691C
	public override string ToString()
	{
		return string.Format("{0}, ItemId: {1}, From: {2}, To: {3}, Count: {4}, CloneId: {5}", new object[]
		{
			base.ToString(),
			this.ItemId,
			this.From,
			this.To,
			this.Count,
			this.CloneId
		});
	}

	// Token: 0x04006E9E RID: 28318
	public string ItemId;

	// Token: 0x04006E9F RID: 28319
	public string CloneId;

	// Token: 0x04006EA0 RID: 28320
	public GClass1950 From;

	// Token: 0x04006EA1 RID: 28321
	public GClass1950 To;

	// Token: 0x04006EA2 RID: 28322
	public int Count;

	// Token: 0x020029E9 RID: 10729
	public class Class1371 : IIdGenerator
	{
		// Token: 0x17002FD2 RID: 12242
		// (get) Token: 0x0601280B RID: 75787 RVA: 0x00241590 File Offset: 0x0023F790
		public MongoID NextId { get; }

		// Token: 0x0601280C RID: 75788 RVA: 0x00241598 File Offset: 0x0023F798
		public Class1371(MongoID id)
		{
			this.NextId = id;
		}

		// Token: 0x0601280D RID: 75789 RVA: 0x002415A7 File Offset: 0x0023F7A7
		public void RollBack()
		{
		}

		// Token: 0x0400EF08 RID: 61192
		[CompilerGenerated]
		[NonSerialized]
		public MongoID MongoID_0;
	}
}
