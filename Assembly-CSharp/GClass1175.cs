using System;
using System.Collections.Generic;
using Audio.Data;
using Comfort.Common;
using EFT;

// Token: 0x02000AFE RID: 2814
public class GClass1175 : GInterface463
{
	// Token: 0x17000D08 RID: 3336
	// (get) Token: 0x060059B4 RID: 22964 RVA: 0x001B3ECA File Offset: 0x001B20CA
	public static string LocationID
	{
		get
		{
			return Singleton<GameWorld>.Instance.LocationId;
		}
	}

	// Token: 0x060059B5 RID: 22965 RVA: 0x001B3ED6 File Offset: 0x001B20D6
	public void SetPhrasesData(BtrDriverSoundBankContainer soundContainer)
	{
		this.BtrDriverSoundBankContainer_0 = soundContainer;
	}

	// Token: 0x060059B6 RID: 22966 RVA: 0x001B3EDF File Offset: 0x001B20DF
	public bool TryGetNamedStationTrigger(string pathID, out EBtrDriverPhraseTrigger trigger)
	{
		return this.Dictionary_0.TryGetValue(pathID, out trigger);
	}

	// Token: 0x060059B7 RID: 22967 RVA: 0x001B3EEE File Offset: 0x001B20EE
	public bool TryGetGreetingTrigger(EPlayerSide playerSide, out EBtrDriverPhraseTrigger trigger)
	{
		return this.Dictionary_1.TryGetValue(playerSide, out trigger);
	}

	// Token: 0x060059B8 RID: 22968 RVA: 0x001B3EFD File Offset: 0x001B20FD
	public bool TryGetBank(EBtrDriverPhraseTrigger trigger, out SoundBankWithSettings bank)
	{
		bank = null;
		return this.BtrDriverSoundBankContainer_0 != null && this.BtrDriverSoundBankContainer_0.TryGetBank(trigger, out bank);
	}

	// Token: 0x04004F83 RID: 20355
	[NonSerialized]
	public BtrDriverSoundBankContainer BtrDriverSoundBankContainer_0;

	// Token: 0x04004F84 RID: 20356
	[NonSerialized]
	public Dictionary<string, EBtrDriverPhraseTrigger> Dictionary_0 = new Dictionary<string, EBtrDriverPhraseTrigger>
	{
		{
			GClass1175.LocationID + "/p1",
			EBtrDriverPhraseTrigger.CinemaStation
		},
		{
			GClass1175.LocationID + "/p2",
			EBtrDriverPhraseTrigger.TramwayStation
		},
		{
			GClass1175.LocationID + "/p3",
			EBtrDriverPhraseTrigger.CenterStation
		},
		{
			GClass1175.LocationID + "/p4",
			EBtrDriverPhraseTrigger.FallingCraneStation
		},
		{
			GClass1175.LocationID + "/p5",
			EBtrDriverPhraseTrigger.ScavsBlockadeStation
		},
		{
			GClass1175.LocationID + "/p6",
			EBtrDriverPhraseTrigger.HotelStation
		},
		{
			GClass1175.LocationID + "/p7",
			EBtrDriverPhraseTrigger.HotelStation
		}
	};

	// Token: 0x04004F85 RID: 20357
	[NonSerialized]
	public Dictionary<EPlayerSide, EBtrDriverPhraseTrigger> Dictionary_1 = new Dictionary<EPlayerSide, EBtrDriverPhraseTrigger>
	{
		{
			EPlayerSide.Bear,
			EBtrDriverPhraseTrigger.GreetingBear
		},
		{
			EPlayerSide.Usec,
			EBtrDriverPhraseTrigger.GreetingUsec
		},
		{
			EPlayerSide.Savage,
			EBtrDriverPhraseTrigger.GreetingScav
		}
	};
}
