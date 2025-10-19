using System;
using EFT.UI.Ragfair;

// Token: 0x02002087 RID: 8327
public abstract class GClass3941
{
	// Token: 0x060103B7 RID: 66487 RVA: 0x0061CE70 File Offset: 0x0061B070
	public static EFilterType[] RemoveOnAddTypes(this EFilterType type)
	{
		switch (type)
		{
		case EFilterType.OfferId:
			return (EFilterType[])Enum.GetValues(typeof(EFilterType));
		case EFilterType.BuildItems:
			return new EFilterType[]
			{
				EFilterType.BuildItems,
				EFilterType.FilterSearch,
				EFilterType.LinkedSearch,
				EFilterType.NeededSearch,
				EFilterType.OfferId
			};
		case EFilterType.FilterSearch:
			return new EFilterType[]
			{
				EFilterType.FilterSearch,
				EFilterType.LinkedSearch,
				EFilterType.NeededSearch,
				EFilterType.OfferId,
				EFilterType.BuildItems
			};
		case EFilterType.NeededSearch:
			return new EFilterType[]
			{
				EFilterType.FilterSearch,
				EFilterType.LinkedSearch,
				EFilterType.NeededSearch,
				EFilterType.OfferId,
				EFilterType.BuildItems
			};
		case EFilterType.LinkedSearch:
			return new EFilterType[]
			{
				EFilterType.FilterSearch,
				EFilterType.LinkedSearch,
				EFilterType.NeededSearch,
				EFilterType.OfferId,
				EFilterType.BuildItems
			};
		case EFilterType.Currency:
		{
			EFilterType[] array = new EFilterType[2];
			array[0] = EFilterType.Currency;
			return array;
		}
		case EFilterType.PriceFrom:
		{
			EFilterType[] array2 = new EFilterType[2];
			array2[0] = EFilterType.PriceFrom;
			return array2;
		}
		case EFilterType.PriceTo:
		{
			EFilterType[] array3 = new EFilterType[2];
			array3[0] = EFilterType.PriceTo;
			return array3;
		}
		case EFilterType.QuantityFrom:
		{
			EFilterType[] array4 = new EFilterType[2];
			array4[0] = EFilterType.QuantityFrom;
			return array4;
		}
		case EFilterType.QuantityTo:
		{
			EFilterType[] array5 = new EFilterType[2];
			array5[0] = EFilterType.QuantityTo;
			return array5;
		}
		case EFilterType.ConditionFrom:
		{
			EFilterType[] array6 = new EFilterType[2];
			array6[0] = EFilterType.ConditionFrom;
			return array6;
		}
		case EFilterType.ConditionTo:
		{
			EFilterType[] array7 = new EFilterType[2];
			array7[0] = EFilterType.ConditionTo;
			return array7;
		}
		case EFilterType.OneHourExpiration:
		{
			EFilterType[] array8 = new EFilterType[2];
			array8[0] = EFilterType.OneHourExpiration;
			return array8;
		}
		case EFilterType.RemoveBartering:
		{
			EFilterType[] array9 = new EFilterType[2];
			array9[0] = EFilterType.RemoveBartering;
			return array9;
		}
		case EFilterType.OfferOwnerType:
		{
			EFilterType[] array10 = new EFilterType[2];
			array10[0] = EFilterType.OfferOwnerType;
			return array10;
		}
		case EFilterType.OnlyFunctional:
		{
			EFilterType[] array11 = new EFilterType[2];
			array11[0] = EFilterType.OnlyFunctional;
			return array11;
		}
		default:
			throw new ArgumentOutOfRangeException("type", type, null);
		}
	}

	// Token: 0x060103B8 RID: 66488 RVA: 0x00228936 File Offset: 0x00226B36
	public static EFilterType[] RemoveOnCancelTypes(this EFilterType type)
	{
		if (type != EFilterType.Currency)
		{
			return new EFilterType[0];
		}
		return new EFilterType[]
		{
			EFilterType.PriceFrom,
			EFilterType.PriceTo
		};
	}
}
