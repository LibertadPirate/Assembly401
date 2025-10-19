using System;
using System.IO;

// Token: 0x02000F99 RID: 3993
public class GClass1808
{
	// Token: 0x06007CB0 RID: 31920 RVA: 0x001CB3A7 File Offset: 0x001C95A7
	public static bool IsDailyQuestZone(string zoneName)
	{
		return zoneName.ToLower().StartsWith("dl_") && zoneName.Split('_', StringSplitOptions.None).Length > 3;
	}

	// Token: 0x06007CB1 RID: 31921 RVA: 0x0046C22C File Offset: 0x0046A42C
	public GClass1808(string zoneName, string locationId)
	{
		this.Name = zoneName;
		string[] array = zoneName.Split('_', StringSplitOptions.None);
		this.Location = locationId;
		this.ZoneType = this.method_0(array[2].ToLower());
	}

	// Token: 0x06007CB2 RID: 31922 RVA: 0x001CB3CB File Offset: 0x001C95CB
	public GClass1808.EQuestZoneType method_0(string typePartOfName)
	{
		if (typePartOfName == "hide")
		{
			return GClass1808.EQuestZoneType.Hide;
		}
		if (typePartOfName == "kill")
		{
			return GClass1808.EQuestZoneType.Kill;
		}
		if (!(typePartOfName == "mark"))
		{
			throw new InvalidDataException("bad naming for quest zone type | " + typePartOfName);
		}
		return GClass1808.EQuestZoneType.Mark;
	}

	// Token: 0x040069EC RID: 27116
	[NonSerialized]
	public const string String_0 = "dl_";

	// Token: 0x040069ED RID: 27117
	[NonSerialized]
	public const char Char_0 = '_';

	// Token: 0x040069EE RID: 27118
	public string Name;

	// Token: 0x040069EF RID: 27119
	public string Location;

	// Token: 0x040069F0 RID: 27120
	public GClass1808.EQuestZoneType ZoneType;

	// Token: 0x0200290E RID: 10510
	public enum EQuestZoneType
	{
		// Token: 0x0400EBD4 RID: 60372
		Kill,
		// Token: 0x0400EBD5 RID: 60373
		Hide,
		// Token: 0x0400EBD6 RID: 60374
		Mark
	}
}
