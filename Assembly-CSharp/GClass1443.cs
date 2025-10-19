using System;
using System.Text;
using Newtonsoft.Json;

// Token: 0x02000D68 RID: 3432
public class GClass1443 : GInterface132
{
	// Token: 0x17000ED6 RID: 3798
	// (get) Token: 0x06006920 RID: 26912 RVA: 0x001BE089 File Offset: 0x001BC289
	// (set) Token: 0x06006921 RID: 26913 RVA: 0x001BE090 File Offset: 0x001BC290
	public float Value
	{
		get
		{
			return 1f;
		}
		set
		{
		}
	}

	// Token: 0x06006922 RID: 26914 RVA: 0x004298E0 File Offset: 0x00427AE0
	public string GetStringValue(string postfix = "")
	{
		StringBuilder stringBuilder = new StringBuilder();
		if (this.Delay > 1f)
		{
			stringBuilder.Append(string.Format("{0} {1}{2}", "Del.".Localized(null), this.Delay, "sec".Localized(null)));
		}
		if (this.Duration > 0f)
		{
			if (stringBuilder.Length > 0)
			{
				stringBuilder.Append(" / ");
			}
			stringBuilder.Append(string.Format("{0} {1}{2}", "Dur.".Localized(null), this.Duration, "sec".Localized(null)));
		}
		if (this.Cost > 0)
		{
			if (stringBuilder.Length > 0)
			{
				stringBuilder.Append(" / ");
			}
			stringBuilder.Append(this.Cost.ToString() + " HP");
		}
		return stringBuilder.ToString();
	}

	// Token: 0x06006923 RID: 26915 RVA: 0x004299C8 File Offset: 0x00427BC8
	public string GetFullStringValue(string displayName)
	{
		if (this.Delay.IsZero() && this.Duration.IsZero() && this.Cost == 0)
		{
			return string.Empty;
		}
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(displayName.Localized(null));
		if (this.Delay > 1f)
		{
			stringBuilder.Append(string.Format("\n{0} {1}{2}", "Delay".Localized(null), this.Delay, "sec".Localized(null)));
		}
		if (this.Duration > 0f)
		{
			stringBuilder.Append(string.Format("\n{0} {1}{2}", "Duration".Localized(null), this.Duration, "sec".Localized(null)));
		}
		if (this.Cost > 0)
		{
			stringBuilder.Append("\n" + this.Cost.ToString() + " HP");
		}
		return stringBuilder.ToString();
	}

	// Token: 0x04005CE5 RID: 23781
	[JsonProperty("delay")]
	public float Delay;

	// Token: 0x04005CE6 RID: 23782
	[JsonProperty("duration")]
	public float Duration;

	// Token: 0x04005CE7 RID: 23783
	[JsonProperty("fadeOut")]
	public float FadeOut;

	// Token: 0x04005CE8 RID: 23784
	[JsonProperty("cost")]
	public int Cost;

	// Token: 0x04005CE9 RID: 23785
	[JsonProperty("healthPenaltyMin")]
	public int HealthPenaltyMin;

	// Token: 0x04005CEA RID: 23786
	[JsonProperty("healthPenaltyMax")]
	public int HealthPenaltyMax;
}
