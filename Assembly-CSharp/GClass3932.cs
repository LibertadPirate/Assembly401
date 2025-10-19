using System;
using EFT.InventoryLogic;
using JetBrains.Annotations;
using UnityEngine;

// Token: 0x02002018 RID: 8216
public abstract class GClass3932
{
	// Token: 0x0600FEF5 RID: 65269 RVA: 0x006096B0 File Offset: 0x006078B0
	public static string GetMoneyString(long money)
	{
		if (money < 1000L)
		{
			return money.ToString();
		}
		if (money < 1000000L)
		{
			long num = money / 1000L;
			long num2 = money / 100L % 10L;
			return num.ToString() + ((num2 != 0L) ? ("." + num2.ToString()) : "") + "k";
		}
		long num3 = money / 1000000L;
		long num4 = money / 100000L % 10L;
		return num3.ToString() + ((num4 != 0L) ? ("." + num4.ToString()) : "") + "M";
	}

	// Token: 0x0600FEF6 RID: 65270 RVA: 0x002249CA File Offset: 0x00222BCA
	[CanBeNull]
	public static Sprite GetCurrencyIcon(ECurrencyType currency)
	{
		return CacheResourcesPopAbstractClass.Pop<Sprite>("Characteristics/icon_info_money_" + GClass3932.smethod_0(currency));
	}

	// Token: 0x0600FEF7 RID: 65271 RVA: 0x002249E1 File Offset: 0x00222BE1
	public static string smethod_0(ECurrencyType currency)
	{
		switch (currency)
		{
		case ECurrencyType.RUB:
			return "roubles";
		case ECurrencyType.USD:
			return "dollars";
		case ECurrencyType.EUR:
			return "euros";
		case ECurrencyType.GP:
			return "GP";
		default:
			return "";
		}
	}

	// Token: 0x0600FEF8 RID: 65272 RVA: 0x00224A16 File Offset: 0x00222C16
	public static string GetTraderRankString(int rank)
	{
		switch (rank)
		{
		case 1:
			return "I";
		case 2:
			return "II";
		case 3:
			return "III";
		default:
			return string.Empty;
		}
	}

	// Token: 0x0600FEF9 RID: 65273 RVA: 0x0060977C File Offset: 0x0060797C
	public static string GetStandingRating(double standing)
	{
		if (standing <= -5.0)
		{
			return "Horrible standing";
		}
		if (standing <= -3.0)
		{
			return "Very bad standing";
		}
		if (standing <= -0.5)
		{
			return "Bad standing";
		}
		if (standing < 1.0)
		{
			return "Neutral standing";
		}
		if (standing < 3.0)
		{
			return "Good standing";
		}
		if (standing < 5.0)
		{
			return "Very good standing";
		}
		return "Excellent standing";
	}
}
