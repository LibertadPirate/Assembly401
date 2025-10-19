using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;
using EFT;
using UnityEngine;

// Token: 0x02001C37 RID: 7223
public class GClass3623 : GClass3623.Interface20
{
	// Token: 0x0600DB17 RID: 56087 RVA: 0x00208E61 File Offset: 0x00207061
	public GClass3623(string lineKey, GInterface460 context, string firstPersonKey = null, bool isTextLocalized = true)
	{
		this.String_0 = lineKey;
		this.String_1 = (firstPersonKey.IsNullOrEmpty() ? lineKey : firstPersonKey);
		this.Bool_0 = isTextLocalized;
		this.Interface20_0 = null;
		this.Ginterface460_0 = context;
	}

	// Token: 0x0600DB18 RID: 56088 RVA: 0x00208E98 File Offset: 0x00207098
	public GClass3623(GClass3623 source, GClass3623 formatTextConstructor)
	{
		this.String_0 = source.String_0;
		this.String_1 = source.String_1;
		this.Bool_0 = source.Bool_0;
		this.Interface20_0 = formatTextConstructor;
		this.Ginterface460_0 = source.Ginterface460_0;
	}

	// Token: 0x0600DB19 RID: 56089 RVA: 0x00208ED7 File Offset: 0x002070D7
	public GClass3623 Format(GClass3623 format)
	{
		return new GClass3623(this, format);
	}

	// Token: 0x0600DB1A RID: 56090 RVA: 0x00582524 File Offset: 0x00580724
	public string method_0(string tagName)
	{
		if (this.Ginterface460_0 == null)
		{
			return "{" + tagName + "}";
		}
		if (tagName == "standing")
		{
			return this.Ginterface460_0.Trader.Standing.ToString(CultureInfo.InvariantCulture);
		}
		if (tagName == "loyaltyLevel")
		{
			return this.Ginterface460_0.Trader.LoyaltyLevel.ToString();
		}
		if (tagName == "salesSum")
		{
			return this.Ginterface460_0.Trader.SalesSum.ToString();
		}
		if (!(tagName == "selectedSubServiceDealDescription"))
		{
			return "{" + tagName + "}";
		}
		return GClass3623.smethod_1(this.Ginterface460_0);
	}

	// Token: 0x0600DB1B RID: 56091 RVA: 0x00208EE0 File Offset: 0x002070E0
	public string method_1(string text)
	{
		if (this.Ginterface460_0 != null && GClass3623.Regex_0.IsMatch(text))
		{
			return GClass3623.Regex_0.Replace(text, new MatchEvaluator(this.method_2));
		}
		return text;
	}

	// Token: 0x0600DB1C RID: 56092 RVA: 0x005825EC File Offset: 0x005807EC
	public string GetDialogLine()
	{
		string text = (!this.Bool_0) ? this.String_0.Localized(null) : this.String_0;
		if (this.Interface20_0 != null)
		{
			text = GClass3623.smethod_0(text, this.Interface20_0.GetDialogLine());
		}
		return this.method_1(text);
	}

	// Token: 0x0600DB1D RID: 56093 RVA: 0x00208F10 File Offset: 0x00207110
	public string GetDialogLineKey()
	{
		return this.String_0;
	}

	// Token: 0x0600DB1E RID: 56094 RVA: 0x00208F18 File Offset: 0x00207118
	public string GetDialogLineDebug()
	{
		return this.String_0 + " | " + this.GetDialogLine();
	}

	// Token: 0x0600DB1F RID: 56095 RVA: 0x00582638 File Offset: 0x00580838
	public string GetFirstPersonPhrase()
	{
		string text = this.String_1.Localized(null);
		if (this.Interface20_0 != null)
		{
			text = GClass3623.smethod_0(text, this.Interface20_0.GetFirstPersonPhrase());
		}
		return this.method_1(text);
	}

	// Token: 0x0600DB20 RID: 56096 RVA: 0x00582674 File Offset: 0x00580874
	public static string smethod_0(string formatString, string value)
	{
		string result;
		try
		{
			string text = string.Format(formatString, value);
			if (text == formatString)
			{
				text += value;
			}
			result = text;
		}
		catch (Exception)
		{
			result = formatString + value;
		}
		return result;
	}

	// Token: 0x0600DB21 RID: 56097 RVA: 0x005826BC File Offset: 0x005808BC
	public static string smethod_1(GInterface460 context)
	{
		GClass3623.Class2630 @class = new GClass3623.Class2630();
		@class.selectedService = context.SelectedServiceType;
		string selectedSubServiceId = context.SelectedSubServiceId;
		KeyValuePair<ETraderServiceType, BackendConfigSettingsClass.ServiceData> keyValuePair = context.ServicesData.FirstOrDefault(new Func<KeyValuePair<ETraderServiceType, BackendConfigSettingsClass.ServiceData>, bool>(@class.method_0));
		if (keyValuePair.Value == null)
		{
			Debug.LogError(string.Format("Service data not found for {0}/{1}", @class.selectedService, selectedSubServiceId));
			return string.Empty;
		}
		GClass2638<int> serviceItemCost = keyValuePair.Value.ServiceItemCost;
		string format = string.Format("Trading/Dialog/{0}/{1}/Description", @class.selectedService, selectedSubServiceId).Localized(null);
		if (serviceItemCost != null && serviceItemCost.Count != 0)
		{
			return string.Format(format, GClass3627.ItemsToPayToString(serviceItemCost, 1f));
		}
		return string.Format(format, "");
	}

	// Token: 0x0600DB23 RID: 56099 RVA: 0x00208F42 File Offset: 0x00207142
	[CompilerGenerated]
	public string method_2(Match match)
	{
		return this.method_0(match.Groups[1].Value);
	}

	// Token: 0x0400A769 RID: 42857
	[NonSerialized]
	public static Regex Regex_0 = new Regex("\\{([^{}]+)\\}", RegexOptions.Compiled);

	// Token: 0x0400A76A RID: 42858
	[NonSerialized]
	public string String_0;

	// Token: 0x0400A76B RID: 42859
	[NonSerialized]
	public string String_1;

	// Token: 0x0400A76C RID: 42860
	[NonSerialized]
	public GClass3623.Interface20 Interface20_0;

	// Token: 0x0400A76D RID: 42861
	[NonSerialized]
	public bool Bool_0;

	// Token: 0x0400A76E RID: 42862
	[NonSerialized]
	public GInterface460 Ginterface460_0;

	// Token: 0x02003302 RID: 13058
	public interface Interface20
	{
		// Token: 0x060146CF RID: 83663
		string GetDialogLine();

		// Token: 0x060146D0 RID: 83664
		string GetDialogLineKey();

		// Token: 0x060146D1 RID: 83665
		string GetFirstPersonPhrase();
	}

	// Token: 0x02003303 RID: 13059
	[CompilerGenerated]
	public class Class2630
	{
		// Token: 0x060146D3 RID: 83667 RVA: 0x00255F3B File Offset: 0x0025413B
		public bool method_0(KeyValuePair<ETraderServiceType, BackendConfigSettingsClass.ServiceData> x)
		{
			return x.Key == this.selectedService;
		}

		// Token: 0x0401110E RID: 69902
		public ETraderServiceType selectedService;
	}
}
