using System;
using System.Collections.Generic;

// Token: 0x02001EC1 RID: 7873
public class GClass3795 : IComparer<QuestClass>
{
	// Token: 0x0600F2A0 RID: 62112 RVA: 0x0021B08B File Offset: 0x0021928B
	public GClass3795(string locationId, Dictionary<string, LocationSettingsClass.Location> locations, bool checkNull = false)
	{
		this.String_1 = locationId;
		this.Dictionary_0 = locations;
		this.Bool_0 = checkNull;
	}

	// Token: 0x0600F2A1 RID: 62113 RVA: 0x005DC6F0 File Offset: 0x005DA8F0
	public int Compare(QuestClass x, QuestClass y)
	{
		if (this.Bool_0)
		{
			if (y == null)
			{
				return 1;
			}
			if (x == null)
			{
				return -1;
			}
		}
		if (x.Equals(y))
		{
			return 0;
		}
		string locationId = x.Template.LocationId;
		string locationId2 = y.Template.LocationId;
		if (locationId2 == this.String_1)
		{
			return -1;
		}
		if (locationId == this.String_1)
		{
			return 1;
		}
		if (locationId2 == "any")
		{
			return 1;
		}
		if (locationId == "any")
		{
			return -1;
		}
		bool flag = this.Dictionary_0.ContainsKey(locationId);
		bool flag2 = this.Dictionary_0.ContainsKey(locationId2);
		if (!flag)
		{
			return 1;
		}
		if (!flag2)
		{
			return -1;
		}
		string localizedName = this.Dictionary_0[locationId].LocalizedName;
		string localizedName2 = this.Dictionary_0[locationId2].LocalizedName;
		if (!string.Equals(localizedName, localizedName2))
		{
			return string.CompareOrdinal(localizedName, localizedName2);
		}
		return x.StartTime.CompareTo(y.StartTime);
	}

	// Token: 0x0400B95E RID: 47454
	[NonSerialized]
	public const string String_0 = "any";

	// Token: 0x0400B95F RID: 47455
	[NonSerialized]
	public string String_1;

	// Token: 0x0400B960 RID: 47456
	[NonSerialized]
	public Dictionary<string, LocationSettingsClass.Location> Dictionary_0;

	// Token: 0x0400B961 RID: 47457
	[NonSerialized]
	public bool Bool_0;
}
