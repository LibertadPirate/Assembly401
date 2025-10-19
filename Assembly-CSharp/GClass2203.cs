using System;
using EFT;
using Newtonsoft.Json;

// Token: 0x02001194 RID: 4500
public class GClass2203
{
	// Token: 0x06008DCA RID: 36298 RVA: 0x001D71BE File Offset: 0x001D53BE
	public float GetCounter(EAreaType areaType)
	{
		if (areaType == EAreaType.Generator)
		{
			return this.FuelCounter;
		}
		if (areaType == EAreaType.WaterCollector)
		{
			return this.WaterFilterCounter;
		}
		if (areaType != EAreaType.AirFilteringUnit)
		{
			throw new ArgumentOutOfRangeException();
		}
		return this.AirFilterCounter;
	}

	// Token: 0x0400757F RID: 30079
	[JsonProperty("fuelCounter")]
	public float FuelCounter;

	// Token: 0x04007580 RID: 30080
	[JsonProperty("airFilterCounter")]
	public float AirFilterCounter;

	// Token: 0x04007581 RID: 30081
	[JsonProperty("waterFilterCounter")]
	public float WaterFilterCounter;

	// Token: 0x04007582 RID: 30082
	[JsonProperty("craftingTimeCounter")]
	public float CraftingTimeCounter;
}
