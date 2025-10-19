using System;
using System.Collections.Generic;
using Comfort.Common;

namespace EFT.UI.Ragfair
{
	// Token: 0x0200208B RID: 8331
	[Serializable]
	public struct FilterRule
	{
		// Token: 0x17002AF5 RID: 10997
		// (get) Token: 0x060103DA RID: 66522 RVA: 0x0061D628 File Offset: 0x0061B828
		// (set) Token: 0x060103DB RID: 66523 RVA: 0x00228A94 File Offset: 0x00226C94
		public string HandbookId
		{
			get
			{
				if (this.ViewListType != EViewListType.AllOffers || !Singleton<BackendConfigSettingsClass>.Instantiated)
				{
					return this.HandbookId_1;
				}
				if (string.IsNullOrEmpty(this.HandbookId_1) && string.IsNullOrEmpty(this.LinkedSearchId) && string.IsNullOrEmpty(this.NeededSearchId) && string.IsNullOrEmpty(this.FilterSearchId) && (this.BuildItems == null || this.BuildItems.Count == 0))
				{
					return Singleton<BackendConfigSettingsClass>.Instance.Handbook.defaultCategory;
				}
				return this.HandbookId_1;
			}
			set
			{
				if (!string.IsNullOrEmpty(value))
				{
					GClass854.LogRagfair("Set HandbookId: " + value + ", name: " + (value + " Name").Localized(null));
				}
				this.HandbookId_1 = value;
			}
		}

		// Token: 0x17002AF6 RID: 10998
		// (get) Token: 0x060103DC RID: 66524 RVA: 0x00228ACB File Offset: 0x00226CCB
		public BuildItemSearchValue BuildSearch
		{
			get
			{
				return new BuildItemSearchValue
				{
					BuildName = this.BuildName,
					BuildItems = this.BuildItems,
					BuildCount = this.BuildCount
				};
			}
		}

		// Token: 0x060103DD RID: 66525 RVA: 0x0061D6AC File Offset: 0x0061B8AC
		public bool ShowFilterChange(FilterRule rule)
		{
			return this.CurrencyType != rule.CurrencyType || this.SortType != rule.SortType || this.SortDirection != rule.SortDirection || this.PriceFrom != rule.PriceFrom || this.PriceTo != rule.PriceTo || this.QuantityFrom != rule.QuantityFrom || this.QuantityTo != rule.QuantityTo || this.ConditionFrom != rule.ConditionFrom || this.ConditionTo != rule.ConditionTo || this.OneHourExpiration != rule.OneHourExpiration || this.RemoveBartering != rule.RemoveBartering || this.OfferOwnerType != rule.OfferOwnerType || this.OnlyFunctional != rule.OnlyFunctional || this.FilterSearchId != rule.FilterSearchId || this.LinkedSearchId != rule.LinkedSearchId || this.NeededSearchId != rule.NeededSearchId || this.BuildItems != rule.BuildItems || this.BuildCount != rule.BuildCount;
		}

		// Token: 0x17002AF7 RID: 10999
		// (get) Token: 0x060103DE RID: 66526 RVA: 0x00228AF6 File Offset: 0x00226CF6
		public bool AnyIdSearch
		{
			get
			{
				return !string.IsNullOrEmpty(this.LinkedSearchId) || !string.IsNullOrEmpty(this.NeededSearchId) || !string.IsNullOrEmpty(this.FilterSearchId);
			}
		}

		// Token: 0x060103DF RID: 66527 RVA: 0x00228B22 File Offset: 0x00226D22
		public void ClearBuildFilter()
		{
			this.BuildName = string.Empty;
			this.BuildItems = new Dictionary<string, int>();
			this.BuildCount = 0;
		}

		// Token: 0x060103E0 RID: 66528 RVA: 0x0061D7E8 File Offset: 0x0061B9E8
		public override string ToString()
		{
			return string.Concat(new string[]
			{
				"VLT: ",
				this.ViewListType.ToString(),
				", Page: ",
				this.Page.ToString(),
				", CurType: ",
				this.CurrencyType.ToString(),
				", SortType: ",
				this.SortType.ToString(),
				", SortDirection: ",
				this.SortDirection.ToString(),
				", PriceFrom: ",
				this.PriceFrom.ToString(),
				", PriceTo: ",
				this.PriceTo.ToString(),
				", QuantityFrom: ",
				this.QuantityFrom.ToString(),
				", QuantityTo: ",
				this.QuantityTo.ToString(),
				", ConditionFrom: ",
				this.ConditionFrom.ToString(),
				", ConditionTo: ",
				this.ConditionTo.ToString(),
				", OHE: ",
				this.OneHourExpiration.ToString(),
				", RemoveBarter: ",
				this.RemoveBartering.ToString(),
				", OfferOwnerType: ",
				this.OfferOwnerType.ToString(),
				", OnlyFunc: ",
				this.OnlyFunctional.ToString(),
				", HandbookId: ",
				this.HandbookId_1,
				", Filter: ",
				this.FilterSearchId,
				", Linked: ",
				this.LinkedSearchId,
				", Needed: ",
				this.NeededSearchId
			});
		}

		// Token: 0x0400C780 RID: 51072
		public EViewListType ViewListType;

		// Token: 0x0400C781 RID: 51073
		public int Page;

		// Token: 0x0400C782 RID: 51074
		public int CurrencyType;

		// Token: 0x0400C783 RID: 51075
		public ESortType SortType;

		// Token: 0x0400C784 RID: 51076
		public bool SortDirection;

		// Token: 0x0400C785 RID: 51077
		public int PriceFrom;

		// Token: 0x0400C786 RID: 51078
		public int PriceTo;

		// Token: 0x0400C787 RID: 51079
		public int QuantityFrom;

		// Token: 0x0400C788 RID: 51080
		public int QuantityTo;

		// Token: 0x0400C789 RID: 51081
		public int ConditionFrom;

		// Token: 0x0400C78A RID: 51082
		public int ConditionTo;

		// Token: 0x0400C78B RID: 51083
		public bool OneHourExpiration;

		// Token: 0x0400C78C RID: 51084
		public bool RemoveBartering;

		// Token: 0x0400C78D RID: 51085
		public int OfferOwnerType;

		// Token: 0x0400C78E RID: 51086
		public bool OnlyFunctional;

		// Token: 0x0400C78F RID: 51087
		public long OfferId;

		// Token: 0x0400C790 RID: 51088
		public string FilterSearchId;

		// Token: 0x0400C791 RID: 51089
		public string LinkedSearchId;

		// Token: 0x0400C792 RID: 51090
		public string NeededSearchId;

		// Token: 0x0400C793 RID: 51091
		[NonSerialized]
		public string BuildName;

		// Token: 0x0400C794 RID: 51092
		public Dictionary<string, int> BuildItems;

		// Token: 0x0400C795 RID: 51093
		public int BuildCount;

		// Token: 0x0400C796 RID: 51094
		[NonSerialized]
		public string HandbookId_1;
	}
}
