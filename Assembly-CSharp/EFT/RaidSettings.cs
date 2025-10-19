using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using EFT.Bots;
using JsonType;
using Newtonsoft.Json;
using UnityEngine;

namespace EFT
{
	// Token: 0x02001005 RID: 4101
	[Serializable]
	public class RaidSettings : IRaidSettings<RaidSettings>
	{
		// Token: 0x170012F1 RID: 4849
		// (get) Token: 0x06007F32 RID: 32562 RVA: 0x001CCBA0 File Offset: 0x001CADA0
		// (set) Token: 0x06007F33 RID: 32563 RVA: 0x001CCBA8 File Offset: 0x001CADA8
		[JsonProperty("side")]
		public ESideType Side { get; set; }

		// Token: 0x170012F2 RID: 4850
		// (get) Token: 0x06007F34 RID: 32564 RVA: 0x001CCBB1 File Offset: 0x001CADB1
		// (set) Token: 0x06007F35 RID: 32565 RVA: 0x001CCBB9 File Offset: 0x001CADB9
		[JsonIgnore]
		public LocationSettingsClass.Location SelectedLocation
		{
			get
			{
				return this.SelectedLocation_1;
			}
			set
			{
				this.SelectedLocation_1 = value;
				LocationSettingsClass.Location selectedLocation_ = this.SelectedLocation_1;
				this.LocationId = ((selectedLocation_ != null) ? selectedLocation_.Id : null);
			}
		}

		// Token: 0x06007F36 RID: 32566 RVA: 0x00473488 File Offset: 0x00471688
		public void UpdateOnlinePveRaidStates()
		{
			try
			{
				LocationSettingsClass locationSettings = this.LocationSettings;
				Dictionary<string, LocationSettingsClass.Location>.ValueCollection valueCollection;
				if (locationSettings == null)
				{
					valueCollection = null;
				}
				else
				{
					Dictionary<string, LocationSettingsClass.Location> locations = locationSettings.locations;
					valueCollection = ((locations != null) ? locations.Values : null);
				}
				Dictionary<string, LocationSettingsClass.Location>.ValueCollection valueCollection2 = valueCollection;
				if (valueCollection2 != null)
				{
					if (this.OnlinePveRaidStates != null)
					{
						foreach (LocationSettingsClass.Location location in valueCollection2)
						{
							if (location != null && location.Id != null)
							{
								bool boolForProfile = PlayerPrefHelperClass.GetBoolForProfile("OnlinePveRaid_" + location.Id, false);
								this.OnlinePveRaidStates[location.Id] = boolForProfile;
							}
						}
					}
				}
			}
			catch (Exception exception)
			{
				Debug.LogException(exception);
			}
		}

		// Token: 0x170012F3 RID: 4851
		// (get) Token: 0x06007F37 RID: 32567 RVA: 0x00473548 File Offset: 0x00471748
		// (set) Token: 0x06007F38 RID: 32568 RVA: 0x004735A0 File Offset: 0x004717A0
		[JsonIgnore]
		public bool OnlinePveRaid
		{
			get
			{
				if (this.SelectedLocation == null)
				{
					return false;
				}
				string id = this.SelectedLocation.Id;
				bool result;
				if (this.OnlinePveRaidStates.TryGetValue(id, out result))
				{
					return result;
				}
				bool boolForProfile = PlayerPrefHelperClass.GetBoolForProfile("OnlinePveRaid_" + id, false);
				this.OnlinePveRaidStates[id] = boolForProfile;
				return boolForProfile;
			}
			set
			{
				if (this.SelectedLocation == null)
				{
					return;
				}
				string id = this.SelectedLocation.Id;
				PlayerPrefHelperClass.SetBoolForProfile("OnlinePveRaid_" + id, value);
				this.OnlinePveRaidStates[id] = value;
			}
		}

		// Token: 0x170012F4 RID: 4852
		// (get) Token: 0x06007F39 RID: 32569 RVA: 0x001CCBDA File Offset: 0x001CADDA
		[JsonIgnore]
		public bool NeedToGoOnlineInPve
		{
			get
			{
				return this.SelectedLocation.ForceOnlineRaidInPVE || this.OnlinePveRaid;
			}
		}

		// Token: 0x170012F5 RID: 4853
		// (get) Token: 0x06007F3A RID: 32570 RVA: 0x001CCBF1 File Offset: 0x001CADF1
		// (set) Token: 0x06007F3B RID: 32571 RVA: 0x001CCBF9 File Offset: 0x001CADF9
		[JsonProperty("raidMode")]
		public ERaidMode RaidMode { get; set; }

		// Token: 0x170012F6 RID: 4854
		// (get) Token: 0x06007F3C RID: 32572 RVA: 0x001CCC02 File Offset: 0x001CAE02
		// (set) Token: 0x06007F3D RID: 32573 RVA: 0x001CCC0A File Offset: 0x001CAE0A
		[JsonProperty("playersSpawnPlace")]
		public EPlayersSpawnPlace PlayersSpawnPlace { get; set; }

		// Token: 0x170012F7 RID: 4855
		// (get) Token: 0x06007F3E RID: 32574 RVA: 0x001CCC13 File Offset: 0x001CAE13
		[JsonIgnore]
		public bool Local
		{
			get
			{
				return this.RaidMode == ERaidMode.Local;
			}
		}

		// Token: 0x170012F8 RID: 4856
		// (get) Token: 0x06007F3F RID: 32575 RVA: 0x001CCC1E File Offset: 0x001CAE1E
		[JsonIgnore]
		public bool IsPmc
		{
			get
			{
				return this.Side == ESideType.Pmc;
			}
		}

		// Token: 0x170012F9 RID: 4857
		// (get) Token: 0x06007F40 RID: 32576 RVA: 0x001CCC29 File Offset: 0x001CAE29
		[JsonIgnore]
		public bool IsScav
		{
			get
			{
				return this.Side == ESideType.Savage;
			}
		}

		// Token: 0x06007F41 RID: 32577 RVA: 0x001CCC34 File Offset: 0x001CAE34
		public RaidSettings()
		{
		}

		// Token: 0x06007F42 RID: 32578 RVA: 0x004735E0 File Offset: 0x004717E0
		public RaidSettings(ESideType side, EDateTime selectedDateTime, ERaidMode raidMode)
		{
			this.Side = side;
			this.SelectedDateTime = selectedDateTime;
			this.RaidMode = raidMode;
		}

		// Token: 0x06007F43 RID: 32579 RVA: 0x00473630 File Offset: 0x00471830
		public RaidSettings(ESideType side, EDateTime selectedDateTime, ERaidMode raidMode, TimeAndWeatherSettings timeAndWeatherSettings, LocationSettingsClass locationSettings)
		{
			this.Side = side;
			this.SelectedDateTime = selectedDateTime;
			this.RaidMode = raidMode;
			this.TimeAndWeatherSettings = timeAndWeatherSettings;
			this.LocationSettings = locationSettings;
		}

		// Token: 0x06007F44 RID: 32580 RVA: 0x001CCC61 File Offset: 0x001CAE61
		public RaidSettings Clone_1()
		{
			return this.Clone();
		}

		// Token: 0x06007F45 RID: 32581 RVA: 0x001CCC69 File Offset: 0x001CAE69
		public void Apply_1(RaidSettings raidSettings)
		{
			this.Apply(raidSettings);
		}

		// Token: 0x06007F46 RID: 32582 RVA: 0x00473690 File Offset: 0x00471890
		public void ApplyFromBackend(RaidSettings raidSettings)
		{
			RaidSettings.Class1170 @class = new RaidSettings.Class1170();
			@class.raidSettingsCasted = raidSettings;
			this.Apply(@class.raidSettingsCasted);
			this.SelectedLocation = this.LocationSettings.locations.Values.FirstOrDefault(new Func<LocationSettingsClass.Location, bool>(@class.method_0));
		}

		// Token: 0x06007F47 RID: 32583 RVA: 0x004736E0 File Offset: 0x004718E0
		public void Apply(RaidSettings raidSettings)
		{
			this.Side = raidSettings.Side;
			this.SelectedLocation = raidSettings.SelectedLocation;
			this.SelectedDateTime = raidSettings.SelectedDateTime;
			this.KeyId = raidSettings.KeyId;
			this.RaidMode = raidSettings.RaidMode;
			this.MetabolismDisabled = raidSettings.MetabolismDisabled;
			this.PlayersSpawnPlace = raidSettings.PlayersSpawnPlace;
			this.TimeAndWeatherSettings = raidSettings.TimeAndWeatherSettings;
			this.BotSettings = raidSettings.BotSettings;
			this.WavesSettings = raidSettings.WavesSettings;
			this.transitionType = raidSettings.transitionType;
		}

		// Token: 0x170012FA RID: 4858
		// (get) Token: 0x06007F48 RID: 32584 RVA: 0x001CCC72 File Offset: 0x001CAE72
		public bool CanShowGroupPreview
		{
			get
			{
				return this.RaidMode != ERaidMode.Coop || this.PlayersSpawnPlace == EPlayersSpawnPlace.SamePlace;
			}
		}

		// Token: 0x170012FB RID: 4859
		// (get) Token: 0x06007F49 RID: 32585 RVA: 0x001CCC88 File Offset: 0x001CAE88
		[JsonIgnore]
		public int MaxGroupCount
		{
			get
			{
				if (this.Side == ESideType.Savage)
				{
					return this.SelectedLocation.ScavMaxPlayersInGroup;
				}
				if (this.RaidMode != ERaidMode.Online)
				{
					return this.SelectedLocation.MaxCoopGroup;
				}
				return this.SelectedLocation.PmcMaxPlayersInGroup;
			}
		}

		// Token: 0x06007F4A RID: 32586 RVA: 0x00473774 File Offset: 0x00471974
		public EMatchingStatus GetMatchingStatus(int groupCount, EMatchingType matchingType)
		{
			EMatchingStatus result = EMatchingStatus.Ready;
			if (this.RaidMode == ERaidMode.Coop)
			{
				if (matchingType == EMatchingType.Single || groupCount < this.SelectedLocation.MinGroupSize)
				{
					return EMatchingStatus.NotEnoughPlayers;
				}
				if (matchingType == EMatchingType.GroupPlayer)
				{
					return EMatchingStatus.GroupPlayer;
				}
			}
			if (matchingType == EMatchingType.GroupPlayer)
			{
				result = EMatchingStatus.GroupPlayer;
			}
			return result;
		}

		// Token: 0x06007F4B RID: 32587 RVA: 0x004737B0 File Offset: 0x004719B0
		public RaidSettings Clone()
		{
			return new RaidSettings
			{
				Side = this.Side,
				SelectedLocation = this.SelectedLocation,
				SelectedDateTime = this.SelectedDateTime,
				KeyId = this.KeyId,
				RaidMode = this.RaidMode,
				MetabolismDisabled = this.MetabolismDisabled,
				PlayersSpawnPlace = this.PlayersSpawnPlace,
				TimeAndWeatherSettings = this.TimeAndWeatherSettings,
				BotSettings = this.BotSettings,
				WavesSettings = this.WavesSettings
			};
		}

		// Token: 0x06007F4C RID: 32588 RVA: 0x0047383C File Offset: 0x00471A3C
		public object GetUpdateStatusParams()
		{
			string text = this.KeyId;
			if (text == null)
			{
				text = string.Empty;
			}
			return new Class0<string, bool, string, string, string, EPlayersSpawnPlace, ELocationTransition>(this.SelectedLocation.Id, this.Side == ESideType.Savage, this.SelectedDateTime.ToStringNoBox<EDateTime>(), text, this.RaidMode.ToStringNoBox<ERaidMode>(), this.PlayersSpawnPlace, this.transitionType);
		}

		// Token: 0x06007F4D RID: 32589 RVA: 0x001CCCBE File Offset: 0x001CAEBE
		public object GetCreateRaidGroupParams()
		{
			return new Class1<string, ERaidMode, EPlayersSpawnPlace>(this.SelectedLocation.Id, this.RaidMode, this.PlayersSpawnPlace);
		}

		// Token: 0x04006B84 RID: 27524
		[JsonIgnore]
		public Dictionary<string, bool> SelectedGameModes = new Dictionary<string, bool>();

		// Token: 0x04006B85 RID: 27525
		[JsonProperty("keyId")]
		public string KeyId;

		// Token: 0x04006B87 RID: 27527
		[JsonProperty("onlinePveRaidStates")]
		public Dictionary<string, bool> OnlinePveRaidStates = new Dictionary<string, bool>();

		// Token: 0x04006B88 RID: 27528
		[JsonProperty("location")]
		public string LocationId;

		// Token: 0x04006B89 RID: 27529
		[JsonProperty("transitionType")]
		public ELocationTransition transitionType;

		// Token: 0x04006B8A RID: 27530
		[JsonIgnore]
		public bool isInTransition;

		// Token: 0x04006B8B RID: 27531
		[JsonProperty("timeVariant")]
		public EDateTime SelectedDateTime;

		// Token: 0x04006B8D RID: 27533
		[JsonProperty("metabolismDisabled")]
		public bool MetabolismDisabled;

		// Token: 0x04006B8F RID: 27535
		[JsonProperty("timeAndWeatherSettings")]
		public TimeAndWeatherSettings TimeAndWeatherSettings;

		// Token: 0x04006B90 RID: 27536
		[JsonProperty("botSettings")]
		public BotControllerSettings BotSettings;

		// Token: 0x04006B91 RID: 27537
		[JsonProperty("wavesSettings")]
		public WavesSettings WavesSettings = new WavesSettings(EBotAmount.AsOnline, EBotDifficulty.AsOnline, true, false);

		// Token: 0x04006B92 RID: 27538
		[JsonIgnore]
		public bool IsPveOffline;

		// Token: 0x04006B93 RID: 27539
		[JsonIgnore]
		[NonSerialized]
		public LocationSettingsClass.Location SelectedLocation_1;

		// Token: 0x04006B94 RID: 27540
		[NonSerialized]
		public LocationSettingsClass LocationSettings;

		// Token: 0x02002956 RID: 10582
		[CompilerGenerated]
		public class Class1170
		{
			// Token: 0x06012287 RID: 74375 RVA: 0x0023D795 File Offset: 0x0023B995
			public bool method_0(LocationSettingsClass.Location item)
			{
				return item.Id == this.raidSettingsCasted.LocationId;
			}

			// Token: 0x0400ECD8 RID: 60632
			public RaidSettings raidSettingsCasted;
		}
	}
}
