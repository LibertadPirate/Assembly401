using System;
using EFT.InventoryLogic;
using EFT.UI.Ragfair;

// Token: 0x0200208E RID: 8334
public class GClass3943
{
	// Token: 0x17002AF8 RID: 11000
	// (get) Token: 0x060103EA RID: 66538 RVA: 0x00228B85 File Offset: 0x00226D85
	public string StringValue
	{
		get
		{
			return this.Value.ToString();
		}
	}

	// Token: 0x060103EB RID: 66539 RVA: 0x00228B92 File Offset: 0x00226D92
	public GClass3943(EFilterType type, object value, bool add = true)
	{
		this.Value = value;
		this.Type = type;
		this.Add = add;
	}

	// Token: 0x060103EC RID: 66540 RVA: 0x0061E084 File Offset: 0x0061C284
	public string DisplayName()
	{
		switch (this.Type)
		{
		case EFilterType.OfferId:
		{
			string str = "#";
			object value = this.Value;
			return str + ((value != null) ? value.ToString() : null);
		}
		case EFilterType.BuildItems:
		{
			BuildItemSearchValue buildItemSearchValue = this.Value as BuildItemSearchValue;
			if (buildItemSearchValue == null)
			{
				return null;
			}
			return buildItemSearchValue.BuildName;
		}
		case EFilterType.FilterSearch:
		case EFilterType.NeededSearch:
		case EFilterType.LinkedSearch:
		{
			object value2 = this.Value;
			return (((value2 != null) ? value2.ToString() : null) + " ShortName").Localized(null);
		}
		case EFilterType.Currency:
		{
			int num = (int)this.Value - 1;
			if (num < 0)
			{
				return "Currency/Any";
			}
			ECurrencyType ecurrencyType = (ECurrencyType)num;
			return ecurrencyType.ToString().Localized(null);
		}
		case EFilterType.PriceFrom:
		case EFilterType.PriceTo:
		case EFilterType.QuantityFrom:
		case EFilterType.QuantityTo:
		case EFilterType.ConditionFrom:
		case EFilterType.ConditionTo:
			return this.StringValue;
		case EFilterType.OneHourExpiration:
		case EFilterType.RemoveBartering:
		case EFilterType.OnlyFunctional:
			return string.Empty;
		case EFilterType.OfferOwnerType:
			return ((EOfferOwnerType)this.Value).ToString().Localized(null);
		default:
			throw new ArgumentOutOfRangeException();
		}
	}

	// Token: 0x0400C7AF RID: 51119
	public const string ANY_CURRENCY = "Currency/Any";

	// Token: 0x0400C7B0 RID: 51120
	public readonly object Value;

	// Token: 0x0400C7B1 RID: 51121
	public readonly EFilterType Type;

	// Token: 0x0400C7B2 RID: 51122
	public readonly bool Add;
}
