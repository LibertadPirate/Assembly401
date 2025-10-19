using System;
using System.Runtime.CompilerServices;
using System.Text;
using Newtonsoft.Json;

// Token: 0x02000D69 RID: 3433
public class GClass1444 : GInterface132
{
	// Token: 0x17000ED7 RID: 3799
	// (get) Token: 0x06006925 RID: 26917 RVA: 0x001BE09A File Offset: 0x001BC29A
	// (set) Token: 0x06006926 RID: 26918 RVA: 0x001BE0A2 File Offset: 0x001BC2A2
	[JsonProperty("value")]
	public float Value { get; set; }

	// Token: 0x06006927 RID: 26919 RVA: 0x001BE0AB File Offset: 0x001BC2AB
	public GClass1444 CutPiece(float piece)
	{
		GClass1444 gclass = (GClass1444)base.MemberwiseClone();
		gclass.Value *= piece;
		gclass.Duration *= piece;
		return gclass;
	}

	// Token: 0x06006928 RID: 26920 RVA: 0x00429AC0 File Offset: 0x00427CC0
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
		if (!this.Value.IsZero())
		{
			if (stringBuilder.Length > 0)
			{
				stringBuilder.Append(" / ");
			}
			stringBuilder.Append(Math.Abs(this.Value).ToString() + postfix);
		}
		return stringBuilder.ToString();
	}

	// Token: 0x06006929 RID: 26921 RVA: 0x00429BB0 File Offset: 0x00427DB0
	public string GetFullStringValue(string displayName)
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(displayName.Localized(null));
		if (!this.Value.IsZero())
		{
			stringBuilder.AppendFormat("\n{0} {1}", (this.Value > 0f) ? "increase".Localized(null) : "decrease".Localized(null), Math.Abs(this.Value));
		}
		if (this.Delay > 1f)
		{
			stringBuilder.Append(string.Format("\n{0} {1}{2}", "Delay".Localized(null), this.Delay, "sec".Localized(null)));
		}
		if (this.Duration > 0f)
		{
			stringBuilder.Append(string.Format("\n{0} {1}{2}", "Duration".Localized(null), this.Duration, "sec".Localized(null)));
		}
		return stringBuilder.ToString();
	}

	// Token: 0x04005CEB RID: 23787
	[JsonProperty("delay")]
	public float Delay;

	// Token: 0x04005CEC RID: 23788
	[JsonProperty("duration")]
	public float Duration;

	// Token: 0x04005CED RID: 23789
	[CompilerGenerated]
	[NonSerialized]
	public float Float_0;
}
