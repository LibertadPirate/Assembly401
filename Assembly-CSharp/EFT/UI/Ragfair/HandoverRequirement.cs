using System;
using Comfort.Common;
using EFT.InventoryLogic;

namespace EFT.UI.Ragfair
{
	// Token: 0x02002079 RID: 8313
	[Serializable]
	public class HandoverRequirement : IExchangeRequirement
	{
		// Token: 0x17002ACB RID: 10955
		// (get) Token: 0x06010342 RID: 66370 RVA: 0x0022828B File Offset: 0x0022648B
		// (set) Token: 0x06010343 RID: 66371 RVA: 0x00228293 File Offset: 0x00226493
		public Offer Offer { get; set; }

		// Token: 0x17002ACC RID: 10956
		// (get) Token: 0x06010344 RID: 66372 RVA: 0x0022829C File Offset: 0x0022649C
		public string ItemName
		{
			get
			{
				return (this.TemplateId + " ShortName").Localized(null);
			}
		}

		// Token: 0x17002ACD RID: 10957
		// (get) Token: 0x06010345 RID: 66373 RVA: 0x0061B50C File Offset: 0x0061970C
		public Item Item
		{
			get
			{
				if (this.Item_1 != null)
				{
					return this.Item_1;
				}
				StashItemClass stashItemClass = Singleton<ItemFactoryClass>.Instance.CreateFakeStash(null);
				new TraderControllerClass(stashItemClass, (this.Offer != null) ? this.Offer.Id : Guid.NewGuid().ToString(), "requirement temp stash", false, EOwnerType.RagFairRequirement);
				this.Item_1 = Singleton<ItemFactoryClass>.Instance.GetPresetItem(this.TemplateId);
				stashItemClass.Grid.AddAnywhere(this.Item_1, EErrorHandlingType.Log);
				return this.Item_1;
			}
		}

		// Token: 0x17002ACE RID: 10958
		// (get) Token: 0x06010346 RID: 66374 RVA: 0x002282B4 File Offset: 0x002264B4
		public string TemplateId { get; }

		// Token: 0x17002ACF RID: 10959
		// (get) Token: 0x06010347 RID: 66375 RVA: 0x002282BC File Offset: 0x002264BC
		public int IntCount { get; }

		// Token: 0x17002AD0 RID: 10960
		// (get) Token: 0x06010348 RID: 66376 RVA: 0x002282C4 File Offset: 0x002264C4
		public double PreciseCount { get; }

		// Token: 0x17002AD1 RID: 10961
		// (get) Token: 0x06010349 RID: 66377 RVA: 0x002282CC File Offset: 0x002264CC
		public bool OnlyFunctional { get; }

		// Token: 0x17002AD2 RID: 10962
		// (get) Token: 0x0601034A RID: 66378 RVA: 0x002282D4 File Offset: 0x002264D4
		public bool IsEncoded { get; }

		// Token: 0x17002AD3 RID: 10963
		// (get) Token: 0x0601034B RID: 66379 RVA: 0x002282DC File Offset: 0x002264DC
		public bool IsSpawnedInSession { get; }

		// Token: 0x0601034C RID: 66380 RVA: 0x002282E4 File Offset: 0x002264E4
		public HandoverRequirement()
		{
		}

		// Token: 0x0601034D RID: 66381 RVA: 0x002282EC File Offset: 0x002264EC
		public HandoverRequirement(string template, double itemCount, bool onlyFunctional, bool isEncoded = false)
		{
			this.TemplateId = template;
			this.IntCount = (int)Math.Ceiling(itemCount);
			this.PreciseCount = itemCount;
			this.OnlyFunctional = onlyFunctional;
			this.IsEncoded = isEncoded;
		}

		// Token: 0x0400C6F1 RID: 50929
		[NonSerialized]
		public Item Item_1;

		// Token: 0x0400C6F2 RID: 50930
		public int Level;

		// Token: 0x0400C6F3 RID: 50931
		public EDogtagExchangeSide Side;
	}
}
