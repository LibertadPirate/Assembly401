using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using EFT;
using EFT.Game.Spawning;
using JsonType;
using Newtonsoft.Json;
using UnityEngine;
using UnityEngine.UI;

// Token: 0x02000D53 RID: 3411
public class LocationSettingsClass
{
	// Token: 0x04005C82 RID: 23682
	[NonSerialized]
	public const float Float_0 = 1000f;

	// Token: 0x04005C83 RID: 23683
	public Dictionary<string, LocationSettingsClass.Location> locations;

	// Token: 0x04005C84 RID: 23684
	public LocationSettingsClass.GClass1429[] paths;

	// Token: 0x02002780 RID: 10112
	public class GClass1419
	{
		// Token: 0x0400E50B RID: 58635
		public string BackendUrl;

		// Token: 0x0400E50C RID: 58636
		public GClass846 Location;

		// Token: 0x0400E50D RID: 58637
		public uint crc;
	}

	// Token: 0x02002781 RID: 10113
	public class Location
	{
		// Token: 0x17002E70 RID: 11888
		// (get) Token: 0x06011CB7 RID: 72887 RVA: 0x00239394 File Offset: 0x00237594
		public static IEnumerable<string> NightTimeAllowedLocations
		{
			get
			{
				return LocationSettingsClass.Location.AvailableMaps.Where(new Func<string, bool>(LocationSettingsClass.Location.Class923.class923_0.method_0));
			}
		}

		// Token: 0x17002E71 RID: 11889
		// (get) Token: 0x06011CB8 RID: 72888 RVA: 0x002393BF File Offset: 0x002375BF
		public Vector2 RelativeMapPos
		{
			get
			{
				return new Vector2(this.IconX / 1000f, this.IconY / 1000f);
			}
		}

		// Token: 0x17002E72 RID: 11890
		// (get) Token: 0x06011CB9 RID: 72889 RVA: 0x002393DE File Offset: 0x002375DE
		public bool IsHideout
		{
			get
			{
				return this.Id == "hideout";
			}
		}

		// Token: 0x17002E73 RID: 11891
		// (get) Token: 0x06011CBA RID: 72890 RVA: 0x002393F0 File Offset: 0x002375F0
		[JsonIgnore]
		public string LocalizedName
		{
			get
			{
				return (this._Id + " Name").Localized(null);
			}
		}

		// Token: 0x0400E50E RID: 58638
		public const string FACTORY_DAY_ID = "factory4_day";

		// Token: 0x0400E50F RID: 58639
		public const string FACTORY_NIGHT_ID = "factory4_night";

		// Token: 0x0400E510 RID: 58640
		public const string FACTORY_ID = "factory4";

		// Token: 0x0400E511 RID: 58641
		public const string LABORATORY_ID = "laboratory";

		// Token: 0x0400E512 RID: 58642
		public const string SANDBOX_ID = "Sandbox";

		// Token: 0x0400E513 RID: 58643
		public const string SANDBOX_HIGH_ID = "Sandbox_high";

		// Token: 0x0400E514 RID: 58644
		[NonSerialized]
		public const string HIDEOUT_ID = "hideout";

		// Token: 0x0400E515 RID: 58645
		public static readonly string[] AvailableMaps = new string[]
		{
			"develop",
			"Woods",
			"factory4_day",
			"factory4_night",
			"bigmap",
			"Shoreline",
			"Interchange",
			"RezervBase",
			"laboratory",
			"Lighthouse",
			"TarkovStreets",
			"Sandbox",
			"Sandbox_high"
		};

		// Token: 0x0400E516 RID: 58646
		public bool IsSecret;

		// Token: 0x0400E517 RID: 58647
		public float IconX;

		// Token: 0x0400E518 RID: 58648
		public float IconY;

		// Token: 0x0400E519 RID: 58649
		public string _Id;

		// Token: 0x0400E51A RID: 58650
		public string Id;

		// Token: 0x0400E51B RID: 58651
		public bool Enabled;

		// Token: 0x0400E51C RID: 58652
		public bool EnableCoop;

		// Token: 0x0400E51D RID: 58653
		public bool ForceOnlineRaidInPVE;

		// Token: 0x0400E51E RID: 58654
		public bool Locked;

		// Token: 0x0400E51F RID: 58655
		public string Name;

		// Token: 0x0400E520 RID: 58656
		public ResourceKey Scene;

		// Token: 0x0400E521 RID: 58657
		public string Description;

		// Token: 0x0400E522 RID: 58658
		public float Area;

		// Token: 0x0400E523 RID: 58659
		public int RequiredPlayerLevelMin;

		// Token: 0x0400E524 RID: 58660
		public int RequiredPlayerLevelMax;

		// Token: 0x0400E525 RID: 58661
		public int matching_min_seconds;

		// Token: 0x0400E526 RID: 58662
		public int users_gather_seconds;

		// Token: 0x0400E527 RID: 58663
		public int users_spawn_seconds_n;

		// Token: 0x0400E528 RID: 58664
		public int users_spawn_seconds_n2;

		// Token: 0x0400E529 RID: 58665
		public int users_summon_seconds;

		// Token: 0x0400E52A RID: 58666
		public int sav_summon_seconds;

		// Token: 0x0400E52B RID: 58667
		public int session_duration_minutes;

		// Token: 0x0400E52C RID: 58668
		public int exit_count;

		// Token: 0x0400E52D RID: 58669
		public int exit_access_time;

		// Token: 0x0400E52E RID: 58670
		public int exit_time;

		// Token: 0x0400E52F RID: 58671
		public int EscapeTimeLimit;

		// Token: 0x0400E530 RID: 58672
		public int EscapeTimeLimitCoop;

		// Token: 0x0400E531 RID: 58673
		public int MinDistToExitPoint;

		// Token: 0x0400E532 RID: 58674
		public int MaxBotPerZone;

		// Token: 0x0400E533 RID: 58675
		public int MaxDistToFreePoint;

		// Token: 0x0400E534 RID: 58676
		public int MinDistToFreePoint;

		// Token: 0x0400E535 RID: 58677
		public int SpawnSafeDistanceMeters;

		// Token: 0x0400E536 RID: 58678
		public bool NoGroupSpawn;

		// Token: 0x0400E537 RID: 58679
		public bool OneTimeSpawn;

		// Token: 0x0400E538 RID: 58680
		public ResourceKey Preview;

		// Token: 0x0400E539 RID: 58681
		public string[] filter_ex;

		// Token: 0x0400E53A RID: 58682
		public WildSpawnWave[] waves;

		// Token: 0x0400E53B RID: 58683
		public MinMaxBots[] MinMaxBots;

		// Token: 0x0400E53C RID: 58684
		public BotLocationModifier BotLocationModifier;

		// Token: 0x0400E53D RID: 58685
		public NonWaveGroupScenarioData NonWaveGroupScenario;

		// Token: 0x0400E53E RID: 58686
		public BossLocationSpawn[] BossLocationSpawn;

		// Token: 0x0400E53F RID: 58687
		public LocationSettingsClass.Location.GClass1420[] limits;

		// Token: 0x0400E540 RID: 58688
		public Dictionary<string, LocationSettingsClass.Location.GClass1421> containers;

		// Token: 0x0400E541 RID: 58689
		public LocationSettingsClass.Location.GClass1428[] Banners;

		// Token: 0x0400E542 RID: 58690
		public LocationSettingsClass.Location.EventsDataClass Events;

		// Token: 0x0400E543 RID: 58691
		public LabyrinthSyncableTrapDataClass EventTrapsData;

		// Token: 0x0400E544 RID: 58692
		[JsonProperty("transits")]
		public LocationSettingsClass.Location.TransitParameters[] transitParameters;

		// Token: 0x0400E545 RID: 58693
		public LocationSettingsClass.Location.GClass1423[] airdropParameters = new LocationSettingsClass.Location.GClass1423[]
		{
			new LocationSettingsClass.Location.GClass1423()
		};

		// Token: 0x0400E546 RID: 58694
		public int PmcMaxPlayersInGroup = 5;

		// Token: 0x0400E547 RID: 58695
		public int ScavMaxPlayersInGroup = 4;

		// Token: 0x0400E548 RID: 58696
		public int MinGroupSize = 2;

		// Token: 0x0400E549 RID: 58697
		public int MinPlayers;

		// Token: 0x0400E54A RID: 58698
		public int MaxPlayers;

		// Token: 0x0400E54B RID: 58699
		public int PlayersRequestCount = -1;

		// Token: 0x0400E54C RID: 58700
		public int MaxCoopGroup;

		// Token: 0x0400E54D RID: 58701
		public int AveragePlayerLevel;

		// Token: 0x0400E54E RID: 58702
		public int AveragePlayTime;

		// Token: 0x0400E54F RID: 58703
		public LocationSettingsClass.Location.LocationRules Rules;

		// Token: 0x0400E550 RID: 58704
		public long UnixDateTime;

		// Token: 0x0400E551 RID: 58705
		public SpawnPointParams[] SpawnPointParams;

		// Token: 0x0400E552 RID: 58706
		public LocationExitClass[] exits;

		// Token: 0x0400E553 RID: 58707
		[JsonProperty("secretExits")]
		public GClass1432[] SecretExits;

		// Token: 0x0400E554 RID: 58708
		public GClass1404 Loot;

		// Token: 0x0400E555 RID: 58709
		public string OpenZones;

		// Token: 0x0400E556 RID: 58710
		public bool OcculsionCullingEnabled;

		// Token: 0x0400E557 RID: 58711
		public bool DisabledForScav;

		// Token: 0x0400E558 RID: 58712
		public bool OldSpawn = true;

		// Token: 0x0400E559 RID: 58713
		public bool OfflineOldSpawn;

		// Token: 0x0400E55A RID: 58714
		public bool NewSpawn;

		// Token: 0x0400E55B RID: 58715
		public bool OfflineNewSpawn;

		// Token: 0x0400E55C RID: 58716
		public bool NewSpawnForPlayers;

		// Token: 0x0400E55D RID: 58717
		public int BotMax;

		// Token: 0x0400E55E RID: 58718
		public int BotMaxPlayer;

		// Token: 0x0400E55F RID: 58719
		public int BotMaxTimePlayer;

		// Token: 0x0400E560 RID: 58720
		public int BotStart;

		// Token: 0x0400E561 RID: 58721
		public int BotStartPlayer;

		// Token: 0x0400E562 RID: 58722
		public int BotStop;

		// Token: 0x0400E563 RID: 58723
		public int BotSpawnPeriodCheck;

		// Token: 0x0400E564 RID: 58724
		public int BotSpawnCountStep;

		// Token: 0x0400E565 RID: 58725
		public int BotSpawnTimeOnMin;

		// Token: 0x0400E566 RID: 58726
		public int BotSpawnTimeOnMax;

		// Token: 0x0400E567 RID: 58727
		public int BotSpawnTimeOffMin;

		// Token: 0x0400E568 RID: 58728
		public int BotSpawnTimeOffMax;

		// Token: 0x0400E569 RID: 58729
		public int BotEasy;

		// Token: 0x0400E56A RID: 58730
		public int BotNormal;

		// Token: 0x0400E56B RID: 58731
		public int BotHard;

		// Token: 0x0400E56C RID: 58732
		public int BotImpossible;

		// Token: 0x0400E56D RID: 58733
		public int BotAssault;

		// Token: 0x0400E56E RID: 58734
		public int BotMarksman;

		// Token: 0x0400E56F RID: 58735
		public string DisabledScavExits;

		// Token: 0x0400E570 RID: 58736
		public string[] AccessKeys;

		// Token: 0x0400E571 RID: 58737
		public int MinPlayerLvlAccessKeys;

		// Token: 0x02003969 RID: 14697
		public class GClass1420
		{
			// Token: 0x0401275E RID: 75614
			public object[] items;

			// Token: 0x0401275F RID: 75615
			public int min;

			// Token: 0x04012760 RID: 75616
			public int max;
		}

		// Token: 0x0200396A RID: 14698
		public class GClass1421
		{
			// Token: 0x04012761 RID: 75617
			public bool enabled;

			// Token: 0x04012762 RID: 75618
			public bool @static;

			// Token: 0x04012763 RID: 75619
			public ELootRarity rarity;

			// Token: 0x04012764 RID: 75620
			public string[] filter;
		}

		// Token: 0x0200396B RID: 14699
		public class GClass1422
		{
			// Token: 0x04012765 RID: 75621
			public string name;

			// Token: 0x04012766 RID: 75622
			public string description;
		}

		// Token: 0x0200396C RID: 14700
		public class GClass1423
		{
			// Token: 0x04012767 RID: 75623
			public int PlaneAirdropStartMin = 250;

			// Token: 0x04012768 RID: 75624
			public int PlaneAirdropStartMax = 550;

			// Token: 0x04012769 RID: 75625
			public int PlaneAirdropEnd = 2200;

			// Token: 0x0401276A RID: 75626
			public float PlaneAirdropChance;

			// Token: 0x0401276B RID: 75627
			public int PlaneAirdropMax;

			// Token: 0x0401276C RID: 75628
			public int PlaneAirdropCooldownMin = 550;

			// Token: 0x0401276D RID: 75629
			public int PlaneAirdropCooldownMax = 850;

			// Token: 0x0401276E RID: 75630
			public int AirdropPointDeactivateDistance = 60;

			// Token: 0x0401276F RID: 75631
			public int MinPlayersCountToSpawnAirdrop = 6;

			// Token: 0x04012770 RID: 75632
			public int UnsuccessfulTryPenalty = 120;
		}

		// Token: 0x0200396D RID: 14701
		public class EventsDataClass
		{
			// Token: 0x06015A95 RID: 88725 RVA: 0x00263D59 File Offset: 0x00261F59
			public IEnumerable<WaveInfoClass> GetEventsProfilesOnStart()
			{
				LocationSettingsClass.Location.GClass1425 halloween = this.Halloween2024;
				if (halloween != null && halloween.InfectionPercentage > 0)
				{
					return BotHalloweenWithZombies.GetProfilesOnStart();
				}
				return null;
			}

			// Token: 0x04012771 RID: 75633
			public LocationSettingsClass.Location.GClass1425 Halloween2024;

			// Token: 0x04012772 RID: 75634
			public LocationSettingsClass.Location.GClass1426 Khorovod;
		}

		// Token: 0x0200396E RID: 14702
		public class GClass1425
		{
			// Token: 0x06015A97 RID: 88727 RVA: 0x00263D81 File Offset: 0x00261F81
			public float CalcRealInfectionLevel()
			{
				return Mathf.Lerp((float)this.MinInfectionPercentage / 100f, 1f, (float)this.InfectionPercentage / 100f);
			}

			// Token: 0x04012773 RID: 75635
			public int InfectionPercentage;

			// Token: 0x04012774 RID: 75636
			public int MinInfectionPercentage;

			// Token: 0x04012775 RID: 75637
			public List<LocationSettingsClass.Location.GClass1427> CrowdAttackSpawnParams;

			// Token: 0x04012776 RID: 75638
			public float ZombieMultiplier;

			// Token: 0x04012777 RID: 75639
			public int MaxCrowdAttackSpawnLimit;

			// Token: 0x04012778 RID: 75640
			public int CrowdsLimit;

			// Token: 0x04012779 RID: 75641
			public float InfectedLookCoeff;

			// Token: 0x0401277A RID: 75642
			public float CrowdCooldownPerPlayerSec;

			// Token: 0x0401277B RID: 75643
			public float ZombieCallPeriodSec;

			// Token: 0x0401277C RID: 75644
			public float ZombieCallDeltaRadius;

			// Token: 0x0401277D RID: 75645
			public float ZombieCallRadiusLimit;

			// Token: 0x0401277E RID: 75646
			public float CrowdAttackBlockRadius;

			// Token: 0x0401277F RID: 75647
			public float MinSpawnDistToPlayer = 50f;

			// Token: 0x04012780 RID: 75648
			public float TargetPointSearchRadiusLimit = 200f;
		}

		// Token: 0x0200396F RID: 14703
		public class GClass1426
		{
			// Token: 0x04012781 RID: 75649
			public float Chance;
		}

		// Token: 0x02003970 RID: 14704
		public class GClass1427
		{
			// Token: 0x04012782 RID: 75650
			public BotDifficulty Difficulty;

			// Token: 0x04012783 RID: 75651
			public WildSpawnType Role;

			// Token: 0x04012784 RID: 75652
			public int Weight;
		}

		// Token: 0x02003971 RID: 14705
		public class GClass1428
		{
			// Token: 0x1700352D RID: 13613
			// (get) Token: 0x06015A9B RID: 88731 RVA: 0x00263DD5 File Offset: 0x00261FD5
			[JsonIgnore]
			public string String_0
			{
				get
				{
					return "/files/" + this.pic.path;
				}
			}

			// Token: 0x06015A9C RID: 88732 RVA: 0x00723080 File Offset: 0x00721280
			public Task<Sprite> LoadBannerSprite(GInterface221 session)
			{
				LocationSettingsClass.Location.GClass1428.Struct252 @struct;
				@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder<Sprite>.Create();
				@struct.gclass1428_0 = this;
				@struct.session = session;
				@struct.int_0 = -1;
				@struct.asyncTaskMethodBuilder_0.Start<LocationSettingsClass.Location.GClass1428.Struct252>(ref @struct);
				return @struct.asyncTaskMethodBuilder_0.Task;
			}

			// Token: 0x06015A9D RID: 88733 RVA: 0x00263DEC File Offset: 0x00261FEC
			public void GetAndAssignSprite(GInterface221 session, Image image, bool resetImage, CancellationToken cancellationToken)
			{
				session.LoadAndAssignSprite(this.String_0, image, resetImage, cancellationToken).HandleExceptions();
			}

			// Token: 0x04012785 RID: 75653
			public string id;

			// Token: 0x04012786 RID: 75654
			public ResourceKey pic;
		}

		// Token: 0x02003972 RID: 14706
		[Serializable]
		public class TransitParameters
		{
			// Token: 0x04012787 RID: 75655
			public int id = 1;

			// Token: 0x04012788 RID: 75656
			public bool active = true;

			// Token: 0x04012789 RID: 75657
			public string name = string.Empty;

			// Token: 0x0401278A RID: 75658
			public string description = string.Empty;

			// Token: 0x0401278B RID: 75659
			public string conditions = string.Empty;

			// Token: 0x0401278C RID: 75660
			public int activateAfterSec = 999;

			// Token: 0x0401278D RID: 75661
			public ushort time = 30;

			// Token: 0x0401278E RID: 75662
			public string target = string.Empty;

			// Token: 0x0401278F RID: 75663
			public string location = string.Empty;

			// Token: 0x04012790 RID: 75664
			public bool events;

			// Token: 0x04012791 RID: 75665
			public bool hideIfNoKey;

			// Token: 0x04012792 RID: 75666
			[NonSerialized]
			public bool eventsEnable;
		}

		// Token: 0x02003973 RID: 14707
		public enum LocationRules
		{
			// Token: 0x04012794 RID: 75668
			Normal,
			// Token: 0x04012795 RID: 75669
			AvoidOwnPmc,
			// Token: 0x04012796 RID: 75670
			AvoidAllPmc
		}

		// Token: 0x02003974 RID: 14708
		[CompilerGenerated]
		[Serializable]
		public class Class923
		{
			// Token: 0x06015AA2 RID: 88738 RVA: 0x00263E1F File Offset: 0x0026201F
			public bool method_0(string x)
			{
				return x != "laboratory";
			}

			// Token: 0x04012797 RID: 75671
			public static readonly LocationSettingsClass.Location.Class923 class923_0 = new LocationSettingsClass.Location.Class923();

			// Token: 0x04012798 RID: 75672
			public static Func<string, bool> func_0;
		}
	}

	// Token: 0x02002782 RID: 10114
	public class GClass1429
	{
		// Token: 0x0400E572 RID: 58738
		public string Source;

		// Token: 0x0400E573 RID: 58739
		public string Destination;

		// Token: 0x0400E574 RID: 58740
		public bool Event;
	}
}
