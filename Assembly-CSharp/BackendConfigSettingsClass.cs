using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.Serialization;
using System.Threading;
using System.Threading.Tasks;
using CommonAssets.Scripts.ArtilleryShelling;
using EFT;
using EFT.Counters;
using EFT.GameTriggers;
using EFT.HealthSystem;
using EFT.Interactive;
using EFT.InventoryLogic;
using EFT.SynchronizableObjects;
using EFT.Vaulting;
using EFT.Vehicle;
using EFT.WeaponMounting;
using JetBrains.Annotations;
using JsonType;
using Newtonsoft.Json;
using UnityEngine;
using UnityEngine.UI;

// Token: 0x02000F7B RID: 3963
public class BackendConfigSettingsClass
{
	// Token: 0x17001234 RID: 4660
	// (get) Token: 0x06007C36 RID: 31798 RVA: 0x001CAF5B File Offset: 0x001C915B
	// (set) Token: 0x06007C37 RID: 31799 RVA: 0x001CAF63 File Offset: 0x001C9163
	public GClass1791 PrestigeSettings { get; set; } = new GClass1791(new List<GClass2661>());

	// Token: 0x06007C38 RID: 31800 RVA: 0x0046A990 File Offset: 0x00468B90
	public void UpdateTradersSettings(BackendConfigSettingsClass.TraderSettings[] tradersSettings)
	{
		foreach (BackendConfigSettingsClass.TraderSettings traderSettings in tradersSettings)
		{
			this.TradersSettings[traderSettings.Id] = traderSettings;
		}
	}

	// Token: 0x06007C39 RID: 31801 RVA: 0x001CAF6C File Offset: 0x001C916C
	public void UpdatePrestigeSettings(GClass1791 prestigeSettings)
	{
		this.PrestigeSettings = prestigeSettings;
	}

	// Token: 0x17001235 RID: 4661
	// (get) Token: 0x06007C3A RID: 31802 RVA: 0x0046A9C8 File Offset: 0x00468BC8
	public Dictionary<EBodyPart, float> OverDamageFactor
	{
		get
		{
			Dictionary<EBodyPart, float> result;
			if ((result = this.Dictionary_0) == null)
			{
				Dictionary<EBodyPart, float> dictionary = new Dictionary<EBodyPart, float>(GClass866<EBodyPart>.Count, GClass866<EBodyPart>.EqualityComparer);
				dictionary.Add(EBodyPart.Head, 1f);
				dictionary.Add(EBodyPart.Chest, 1f);
				dictionary.Add(EBodyPart.Stomach, this.StomachOverdamage);
				dictionary.Add(EBodyPart.LeftArm, this.HandsOverdamage);
				dictionary.Add(EBodyPart.RightArm, this.HandsOverdamage);
				dictionary.Add(EBodyPart.LeftLeg, this.LegsOverdamage);
				dictionary.Add(EBodyPart.RightLeg, this.LegsOverdamage);
				dictionary.Add(EBodyPart.Common, 1f);
				Dictionary<EBodyPart, float> dictionary2 = dictionary;
				this.Dictionary_0 = dictionary;
				result = dictionary2;
			}
			return result;
		}
	}

	// Token: 0x17001236 RID: 4662
	// (get) Token: 0x06007C3B RID: 31803 RVA: 0x0046AA5C File Offset: 0x00468C5C
	public Dictionary<string, BackendConfigSettingsClass.GClass1734> Associations
	{
		get
		{
			if (this.Dictionary_1 != null)
			{
				return this.Dictionary_1;
			}
			this.Dictionary_1 = new Dictionary<string, BackendConfigSettingsClass.GClass1734>();
			for (int i = 0; i < this.Mastering.Length; i++)
			{
				for (int j = 0; j < this.Mastering[i].Templates.Length; j++)
				{
					if (this.Dictionary_1.ContainsKey(this.Mastering[i].Templates[j]))
					{
						Debug.Log(this.Dictionary_1[this.Mastering[i].Templates[j]].Id + " " + this.Mastering[i].Id + " share same weapon");
					}
					else
					{
						this.Dictionary_1.Add(this.Mastering[i].Templates[j], this.Mastering[i]);
					}
				}
			}
			return this.Dictionary_1;
		}
	}

	// Token: 0x17001237 RID: 4663
	// (get) Token: 0x06007C3C RID: 31804 RVA: 0x001CAF75 File Offset: 0x001C9175
	// (set) Token: 0x06007C3D RID: 31805 RVA: 0x0046AB44 File Offset: 0x00468D44
	[UsedImplicitly]
	public BackendConfigSettingsClass.GClass1737[] RestrictionsInRaid
	{
		get
		{
			return this.Gclass1737_0;
		}
		set
		{
			for (int i = 0; i < value.Length; i++)
			{
				BackendConfigSettingsClass.GClass1737 gclass = value[i];
				if (gclass.MaxInRaid != -1 && gclass.MaxInRaid < gclass.MaxInLobby)
				{
					gclass.MaxInRaid = gclass.MaxInLobby;
					Debug.LogError(string.Format("RestrictionsInRaid MaxInRaid ({0}) < MaxInLobby ({1}) for item {2}", gclass.MaxInRaid, gclass.MaxInLobby, gclass.TemplateId));
				}
			}
			this.Gclass1737_0 = value;
		}
	}

	// Token: 0x04006896 RID: 26774
	public Dictionary<ETraderServiceType, BackendConfigSettingsClass.ServiceData> ServicesData = new Dictionary<ETraderServiceType, BackendConfigSettingsClass.ServiceData>();

	// Token: 0x04006897 RID: 26775
	[JsonIgnore]
	public BTRServerSettings BTRLocalSettings = new BTRServerSettings();

	// Token: 0x04006898 RID: 26776
	[JsonProperty("FenceSettings")]
	public readonly BackendConfigSettingsClass.FenceGlobalSettings FenceSettings;

	// Token: 0x04006899 RID: 26777
	[JsonProperty("TradingSettings")]
	public readonly BackendConfigSettingsClass.TradingGlobalSettings TradingSettings;

	// Token: 0x0400689A RID: 26778
	public readonly Dictionary<MongoID, BackendConfigSettingsClass.TraderSettings> TradersSettings = new Dictionary<MongoID, BackendConfigSettingsClass.TraderSettings>();

	// Token: 0x0400689B RID: 26779
	[CompilerGenerated]
	[NonSerialized]
	public GClass1791 Gclass1791_0;

	// Token: 0x0400689C RID: 26780
	public readonly BackendConfigSettingsClass.GClass1717 RepairSettings = new BackendConfigSettingsClass.GClass1717();

	// Token: 0x0400689D RID: 26781
	[JsonProperty("exp")]
	public BackendConfigSettingsClass.GClass1720 Experience;

	// Token: 0x0400689E RID: 26782
	public BackendConfigSettingsClass.AimingConfiguration Aiming;

	// Token: 0x0400689F RID: 26783
	public BackendConfigSettingsClass.GClass1728 Health;

	// Token: 0x040068A0 RID: 26784
	public Dictionary<EArmorMaterial, BackendConfigSettingsClass.GClass1731> ArmorMaterials;

	// Token: 0x040068A1 RID: 26785
	public Dictionary<string, ExfiltrationRequirement[]> RequirementReferences;

	// Token: 0x040068A2 RID: 26786
	[JsonProperty("armor")]
	public BackendConfigSettingsClass.GClass1732 Armor;

	// Token: 0x040068A3 RID: 26787
	public RagfairSettingsClass RagFair;

	// Token: 0x040068A4 RID: 26788
	[JsonProperty("handbook")]
	public GClass1714 Handbook;

	// Token: 0x040068A5 RID: 26789
	[JsonProperty("MaxBotsAliveOnMap")]
	public int MaxBotsAliveOnMap;

	// Token: 0x040068A6 RID: 26790
	public float MarksmanAccuracy = 1f;

	// Token: 0x040068A7 RID: 26791
	public int SavagePlayCooldown;

	// Token: 0x040068A8 RID: 26792
	public int TimeBeforeDeploy;

	// Token: 0x040068A9 RID: 26793
	public int TimeBeforeDeployLocal;

	// Token: 0x040068AA RID: 26794
	public float LoadTimeSpeedProgress = 1f;

	// Token: 0x040068AB RID: 26795
	public float BaseLoadTime = 0.85f;

	// Token: 0x040068AC RID: 26796
	public float BaseUnloadTime = 0.3f;

	// Token: 0x040068AD RID: 26797
	public float BaseCheckTime = 3f;

	// Token: 0x040068AE RID: 26798
	public float WAVE_COEF_LOW = 1f;

	// Token: 0x040068AF RID: 26799
	public float WAVE_COEF_MID = 1f;

	// Token: 0x040068B0 RID: 26800
	public float WAVE_COEF_HIGH = 1f;

	// Token: 0x040068B1 RID: 26801
	public float WAVE_COEF_HORDE = 1f;

	// Token: 0x040068B2 RID: 26802
	public bool UncheckOnShot = true;

	// Token: 0x040068B3 RID: 26803
	public int SessionsToShowHotKeys;

	// Token: 0x040068B4 RID: 26804
	public string TODSkyDate;

	// Token: 0x040068B5 RID: 26805
	public float SkillMinEffectiveness = 0.01f;

	// Token: 0x040068B6 RID: 26806
	public float SkillFatiguePerPoint = 0.5f;

	// Token: 0x040068B7 RID: 26807
	public float SkillFreshEffectiveness = 1.2f;

	// Token: 0x040068B8 RID: 26808
	public int SkillFreshPoints = 1;

	// Token: 0x040068B9 RID: 26809
	public int SkillPointsBeforeFatigue = 2;

	// Token: 0x040068BA RID: 26810
	public int SkillFatigueReset = 300;

	// Token: 0x040068BB RID: 26811
	public float SkillEnduranceWeightThreshold = 0.75f;

	// Token: 0x040068BC RID: 26812
	public float AimPunchMagnitude = 7f;

	// Token: 0x040068BD RID: 26813
	public bool SkillAtrophy;

	// Token: 0x040068BE RID: 26814
	public bool AllowSelectEntryPoint;

	// Token: 0x040068BF RID: 26815
	public float LegsOverdamage = 1f;

	// Token: 0x040068C0 RID: 26816
	public float HandsOverdamage = 0.7f;

	// Token: 0x040068C1 RID: 26817
	public float StomachOverdamage = 1.5f;

	// Token: 0x040068C2 RID: 26818
	public float BluntDamageReduceFromSoftArmorMod = 1f;

	// Token: 0x040068C3 RID: 26819
	public bool DiscardLimitsEnabled;

	// Token: 0x040068C4 RID: 26820
	public float MailItemsExpirationTimeLimitWarning = 24f;

	// Token: 0x040068C5 RID: 26821
	public BackendConfigSettingsClass.GClass1734[] Mastering;

	// Token: 0x040068C6 RID: 26822
	public BackendConfigSettingsClass.GClass1736 Stamina = new BackendConfigSettingsClass.GClass1736();

	// Token: 0x040068C7 RID: 26823
	public BackendConfigSettingsClass.GClass1735 StaminaRestoration = new BackendConfigSettingsClass.GClass1735();

	// Token: 0x040068C8 RID: 26824
	public BackendConfigSettingsClass.GClass1735 StaminaDrain = new BackendConfigSettingsClass.GClass1735();

	// Token: 0x040068C9 RID: 26825
	[NonSerialized]
	public Dictionary<EBodyPart, float> Dictionary_0;

	// Token: 0x040068CA RID: 26826
	[NonSerialized]
	public Dictionary<string, BackendConfigSettingsClass.GClass1734> Dictionary_1;

	// Token: 0x040068CB RID: 26827
	public bool AzimuthPanelShowsPlayerOrientation;

	// Token: 0x040068CC RID: 26828
	public Vector3 WallContusionAbsorption = new Vector3(0.4f, 0.1f, 0f);

	// Token: 0x040068CD RID: 26829
	public Vector2 WalkSpeed = new Vector2(0.7f, 1f);

	// Token: 0x040068CE RID: 26830
	public Vector2 SprintSpeed = new Vector2(0.4f, 2f);

	// Token: 0x040068CF RID: 26831
	[NonSerialized]
	public BackendConfigSettingsClass.GClass1737[] Gclass1737_0;

	// Token: 0x040068D0 RID: 26832
	public EEventType[] EventType = new EEventType[0];

	// Token: 0x040068D1 RID: 26833
	public int TeamSearchingTimeout;

	// Token: 0x040068D2 RID: 26834
	public int GameSearchingTimeout;

	// Token: 0x040068D3 RID: 26835
	public BackendConfigSettingsClass.GClass1738 Malfunction;

	// Token: 0x040068D4 RID: 26836
	public BackendConfigSettingsClass.GClass1739 Overheat;

	// Token: 0x040068D5 RID: 26837
	public BackendConfigSettingsClass.InertiaSettings Inertia = new BackendConfigSettingsClass.InertiaSettings();

	// Token: 0x040068D6 RID: 26838
	public BackendConfigSettingsClass.GClass1740 Ballistic = new BackendConfigSettingsClass.GClass1740();

	// Token: 0x040068D7 RID: 26839
	public BackendConfigSettingsClass.GClass1741 Airdrop = new BackendConfigSettingsClass.GClass1741();

	// Token: 0x040068D8 RID: 26840
	public BackendConfigSettingsClass.GClass1742 Triggers = new BackendConfigSettingsClass.GClass1742();

	// Token: 0x040068D9 RID: 26841
	public BackendConfigSettingsClass.GClass1743 BufferZone = new BackendConfigSettingsClass.GClass1743();

	// Token: 0x040068DA RID: 26842
	[JsonProperty("CoopSettings")]
	public readonly BackendConfigSettingsClass.GClass1744 CoopSettings = new BackendConfigSettingsClass.GClass1744();

	// Token: 0x040068DB RID: 26843
	[JsonProperty("PveSettings")]
	public readonly BackendConfigSettingsClass.GClass1745 PveSettings = new BackendConfigSettingsClass.GClass1745();

	// Token: 0x040068DC RID: 26844
	[JsonProperty("EventSettings")]
	public readonly BackendConfigSettingsClass.GClass1746 EventSettings = new BackendConfigSettingsClass.GClass1746();

	// Token: 0x040068DD RID: 26845
	[JsonProperty("BTRSettings")]
	public readonly BackendConfigSettingsClass.BTRGlobalSettings BTRSettings = new BackendConfigSettingsClass.BTRGlobalSettings();

	// Token: 0x040068DE RID: 26846
	[JsonProperty("TripwiresSettings")]
	public readonly BackendConfigSettingsClass.TripwiresGlobalSettings TripwiresSettings = new BackendConfigSettingsClass.TripwiresGlobalSettings();

	// Token: 0x040068DF RID: 26847
	[JsonProperty("TransitSettings")]
	public readonly BackendConfigSettingsClass.TransitSettingsClass transitSettings = new BackendConfigSettingsClass.TransitSettingsClass();

	// Token: 0x040068E0 RID: 26848
	[JsonProperty("ArtilleryShelling")]
	public readonly BackendConfigSettingsClass.ArtilleryShellingGlobalSettings ArtilleryShelling = new BackendConfigSettingsClass.ArtilleryShellingGlobalSettings();

	// Token: 0x040068E1 RID: 26849
	[JsonProperty("RunddansSettings")]
	public readonly BackendConfigSettingsClass.GClass1748 runddansSettings = new BackendConfigSettingsClass.GClass1748();

	// Token: 0x040068E2 RID: 26850
	[JsonProperty("ItemsCommonSettings")]
	public readonly BackendConfigSettingsClass.GClass1749 ItemsSettings = new BackendConfigSettingsClass.GClass1749();

	// Token: 0x040068E3 RID: 26851
	[JsonProperty("VaultingSettings")]
	public readonly BackendConfigSettingsClass.VaultingGlobalSettings VaultingSettings = new BackendConfigSettingsClass.VaultingGlobalSettings();

	// Token: 0x040068E4 RID: 26852
	[JsonProperty("WeaponFastDrawSettings")]
	public readonly BackendConfigSettingsClass.GClass1750 WeaponFastDrawGlobalSettings = new BackendConfigSettingsClass.GClass1750();

	// Token: 0x040068E5 RID: 26853
	[JsonProperty("AudioSettings")]
	public GClass1499 AudioSettings = new GClass1499();

	// Token: 0x040068E6 RID: 26854
	[JsonProperty("FavoriteItemsSettings")]
	public BackendConfigSettingsClass.GClass1751 FavoriteItemsSettings = new BackendConfigSettingsClass.GClass1751();

	// Token: 0x040068E7 RID: 26855
	[JsonProperty("BodyPartColliderSettings")]
	public Dictionary<EBodyPartColliderType, BackendConfigSettingsClass.GClass1752> BodyPartColliderSettings = new Dictionary<EBodyPartColliderType, BackendConfigSettingsClass.GClass1752>();

	// Token: 0x040068E8 RID: 26856
	[JsonProperty("ArenaEftTransferSettings")]
	public GClass1795 ArenaEftTransferSettings = new GClass1795();

	// Token: 0x040068E9 RID: 26857
	[JsonProperty("MountingSettings")]
	public BackendConfigSettingsClass.GClass1753 MountingSettings = new BackendConfigSettingsClass.GClass1753();

	// Token: 0x040068EA RID: 26858
	[JsonProperty("SeasonActivity")]
	public BackendConfigSettingsClass.SeasonActivity SeasonActivityConfig;

	// Token: 0x040068EB RID: 26859
	public BackendConfigSettingsClass.GlobalSkillsSettings SkillsSettings;

	// Token: 0x020028B8 RID: 10424
	[Serializable]
	public class ServiceData
	{
		// Token: 0x06012100 RID: 73984 RVA: 0x0067B720 File Offset: 0x00679920
		public ServiceData(TraderServicesClass serviceData, ServiceRequirements requirements = null)
		{
			this.ServiceType = serviceData.ServiceType;
			this.TraderId = serviceData.TraderId;
			this.TraderServiceRequirements = (requirements ?? new ServiceRequirements());
			this.ServiceItemCost = serviceData.ItemsToPay;
			this.UniqueItems = serviceData.UniqueItems;
			Dictionary<string, int> subServices = serviceData.SubServices;
			SubService[] subServices2;
			if (subServices == null)
			{
				subServices2 = null;
			}
			else
			{
				subServices2 = subServices.Select(new Func<KeyValuePair<string, int>, SubService>(BackendConfigSettingsClass.ServiceData.Class1120.class1120_0.method_0)).ToArray<SubService>();
			}
			this.SubServices = subServices2;
		}

		// Token: 0x06012101 RID: 73985 RVA: 0x0023C729 File Offset: 0x0023A929
		[JsonConstructor]
		public ServiceData()
		{
		}

		// Token: 0x17002EFB RID: 12027
		// (get) Token: 0x06012102 RID: 73986 RVA: 0x0023C73C File Offset: 0x0023A93C
		// (set) Token: 0x06012103 RID: 73987 RVA: 0x0023C744 File Offset: 0x0023A944
		[JsonProperty("TraderId")]
		public MongoID TraderId { get; set; }

		// Token: 0x17002EFC RID: 12028
		// (get) Token: 0x06012104 RID: 73988 RVA: 0x0023C74D File Offset: 0x0023A94D
		// (set) Token: 0x06012105 RID: 73989 RVA: 0x0023C755 File Offset: 0x0023A955
		[JsonProperty("TraderServiceType")]
		public ETraderServiceType ServiceType { get; set; }

		// Token: 0x17002EFD RID: 12029
		// (get) Token: 0x06012106 RID: 73990 RVA: 0x0023C75E File Offset: 0x0023A95E
		// (set) Token: 0x06012107 RID: 73991 RVA: 0x0023C766 File Offset: 0x0023A966
		[JsonProperty("SubServices")]
		public SubService[] SubServices { get; set; } = Array.Empty<SubService>();

		// Token: 0x17002EFE RID: 12030
		// (get) Token: 0x06012108 RID: 73992 RVA: 0x0023C76F File Offset: 0x0023A96F
		// (set) Token: 0x06012109 RID: 73993 RVA: 0x0023C777 File Offset: 0x0023A977
		[JsonProperty("Requirements")]
		public ServiceRequirements TraderServiceRequirements { get; set; }

		// Token: 0x17002EFF RID: 12031
		// (get) Token: 0x0601210A RID: 73994 RVA: 0x0023C780 File Offset: 0x0023A980
		// (set) Token: 0x0601210B RID: 73995 RVA: 0x0023C788 File Offset: 0x0023A988
		[JsonProperty("ServiceItemCost")]
		public GClass2638<int> ServiceItemCost { get; set; }

		// Token: 0x17002F00 RID: 12032
		// (get) Token: 0x0601210C RID: 73996 RVA: 0x0023C791 File Offset: 0x0023A991
		// (set) Token: 0x0601210D RID: 73997 RVA: 0x0023C799 File Offset: 0x0023A999
		[JsonProperty("UniqueItems")]
		public MongoID[] UniqueItems { get; set; }

		// Token: 0x02003983 RID: 14723
		[CompilerGenerated]
		[Serializable]
		public class Class1120
		{
			// Token: 0x06015ABD RID: 88765 RVA: 0x00263F1C File Offset: 0x0026211C
			public SubService method_0(KeyValuePair<string, int> subServiceData)
			{
				return new SubService(subServiceData.Key, subServiceData.Value);
			}

			// Token: 0x040127C2 RID: 75714
			public static readonly BackendConfigSettingsClass.ServiceData.Class1120 class1120_0 = new BackendConfigSettingsClass.ServiceData.Class1120();

			// Token: 0x040127C3 RID: 75715
			public static Func<KeyValuePair<string, int>, SubService> func_0;
		}
	}

	// Token: 0x020028B9 RID: 10425
	[Serializable]
	public class FenceGlobalSettings
	{
		// Token: 0x0601210E RID: 73998 RVA: 0x0067B7C0 File Offset: 0x006799C0
		[OnDeserialized]
		public void method_0(StreamingContext context)
		{
			int count = this.LoyaltyLevels.Count;
			int num = 0;
			foreach (KeyValuePair<double, FenceLoyaltyLevel> keyValuePair in this.LoyaltyLevels)
			{
				double num2;
				FenceLoyaltyLevel fenceLoyaltyLevel;
				keyValuePair.Deconstruct(out num2, out fenceLoyaltyLevel);
				double minStanding = num2;
				fenceLoyaltyLevel.Init(minStanding, num == 0, num == count - 1);
				num++;
			}
		}

		// Token: 0x0601210F RID: 73999 RVA: 0x0067B840 File Offset: 0x00679A40
		public FenceLoyaltyLevel GetSettings(double standing)
		{
			FenceLoyaltyLevel result = this.LoyaltyLevels.First<KeyValuePair<double, FenceLoyaltyLevel>>().Value;
			foreach (KeyValuePair<double, FenceLoyaltyLevel> keyValuePair in this.LoyaltyLevels)
			{
				double num;
				FenceLoyaltyLevel fenceLoyaltyLevel;
				keyValuePair.Deconstruct(out num, out fenceLoyaltyLevel);
				double num2 = num;
				FenceLoyaltyLevel fenceLoyaltyLevel2 = fenceLoyaltyLevel;
				if (num2 <= standing)
				{
					result = fenceLoyaltyLevel2;
				}
			}
			return result;
		}

		// Token: 0x0400E97D RID: 59773
		[JsonProperty("FenceId")]
		public MongoID FenceId;

		// Token: 0x0400E97E RID: 59774
		[JsonProperty("Levels")]
		public readonly SortedDictionary<double, FenceLoyaltyLevel> LoyaltyLevels;

		// Token: 0x0400E97F RID: 59775
		[JsonProperty("PmcBotKillStandingMultiplier")]
		public float PmcBotKillStandingMultiplier;
	}

	// Token: 0x020028BA RID: 10426
	public interface GInterface168
	{
		// Token: 0x17002F01 RID: 12033
		// (get) Token: 0x06012111 RID: 74001
		int ProfileLevel { get; }

		// Token: 0x17002F02 RID: 12034
		// (get) Token: 0x06012112 RID: 74002
		long SalesSum { get; }

		// Token: 0x17002F03 RID: 12035
		// (get) Token: 0x06012113 RID: 74003
		double Standing { get; }
	}

	// Token: 0x020028BB RID: 10427
	[Serializable]
	public struct TraderLoyaltyLevel
	{
		// Token: 0x06012114 RID: 74004 RVA: 0x0023C7AA File Offset: 0x0023A9AA
		public bool MeetsRequirements(BackendConfigSettingsClass.GInterface168 info)
		{
			return this.MinSalesSum <= info.SalesSum && this.MinProfileLevel <= info.ProfileLevel && this.MinStanding <= info.Standing;
		}

		// Token: 0x0400E980 RID: 59776
		[JsonProperty("minLevel")]
		public readonly int MinProfileLevel;

		// Token: 0x0400E981 RID: 59777
		[JsonProperty("minSalesSum")]
		public readonly long MinSalesSum;

		// Token: 0x0400E982 RID: 59778
		[JsonProperty("minStanding")]
		public readonly double MinStanding;

		// Token: 0x0400E983 RID: 59779
		[JsonProperty("buy_price_coef")]
		public readonly double SellToTraderPriceCoef;

		// Token: 0x0400E984 RID: 59780
		[JsonProperty("repair_price_coef")]
		public readonly double RepairPriceCoef;

		// Token: 0x0400E985 RID: 59781
		[JsonProperty("insurance_price_coef")]
		public readonly double InsurancePriceCoef;

		// Token: 0x0400E986 RID: 59782
		[JsonProperty("exchange_price_coef")]
		public readonly double ExchangePriceCoef;

		// Token: 0x0400E987 RID: 59783
		[JsonProperty("heal_price_coef")]
		public readonly float HealPriceCoef;
	}

	// Token: 0x020028BC RID: 10428
	[Serializable]
	public class TraderSettings
	{
		// Token: 0x17002F04 RID: 12036
		// (get) Token: 0x06012115 RID: 74005 RVA: 0x0023C7DB File Offset: 0x0023A9DB
		// (set) Token: 0x06012116 RID: 74006 RVA: 0x0023C7E3 File Offset: 0x0023A9E3
		[JsonProperty("items_buy")]
		public BackendConfigSettingsClass.TraderSettings.HandbookEntities BuysItems { get; set; }

		// Token: 0x17002F05 RID: 12037
		// (get) Token: 0x06012117 RID: 74007 RVA: 0x0023C7EC File Offset: 0x0023A9EC
		// (set) Token: 0x06012118 RID: 74008 RVA: 0x0023C7F4 File Offset: 0x0023A9F4
		[JsonProperty("items_sell")]
		public Dictionary<int, BackendConfigSettingsClass.TraderSettings.HandbookEntities> SellItems { get; set; }

		// Token: 0x17002F06 RID: 12038
		// (get) Token: 0x06012119 RID: 74009 RVA: 0x0023C7FD File Offset: 0x0023A9FD
		// (set) Token: 0x0601211A RID: 74010 RVA: 0x0023C805 File Offset: 0x0023AA05
		[JsonProperty("items_buy_prohibited")]
		public BackendConfigSettingsClass.TraderSettings.HandbookEntities DoesNotBuyItems { get; set; }

		// Token: 0x17002F07 RID: 12039
		// (get) Token: 0x0601211B RID: 74011 RVA: 0x0023C80E File Offset: 0x0023AA0E
		// (set) Token: 0x0601211C RID: 74012 RVA: 0x0023C816 File Offset: 0x0023AA16
		[JsonProperty("transferableItems")]
		public BackendConfigSettingsClass.TraderSettings.HandbookEntities TransferableItems { get; set; }

		// Token: 0x17002F08 RID: 12040
		// (get) Token: 0x0601211D RID: 74013 RVA: 0x0023C81F File Offset: 0x0023AA1F
		// (set) Token: 0x0601211E RID: 74014 RVA: 0x0023C827 File Offset: 0x0023AA27
		[JsonProperty("prohibitedTransferableItems")]
		public BackendConfigSettingsClass.TraderSettings.HandbookEntities ProhibitedTransferableItems { get; set; }

		// Token: 0x17002F09 RID: 12041
		// (get) Token: 0x0601211F RID: 74015 RVA: 0x0023C830 File Offset: 0x0023AA30
		public string FirstName
		{
			get
			{
				return this.Id + " FirstName";
			}
		}

		// Token: 0x17002F0A RID: 12042
		// (get) Token: 0x06012120 RID: 74016 RVA: 0x0023C842 File Offset: 0x0023AA42
		public string FullName
		{
			get
			{
				return this.Id + " FullName";
			}
		}

		// Token: 0x17002F0B RID: 12043
		// (get) Token: 0x06012121 RID: 74017 RVA: 0x0023C854 File Offset: 0x0023AA54
		public string Nickname
		{
			get
			{
				return this.Id + " Nickname";
			}
		}

		// Token: 0x17002F0C RID: 12044
		// (get) Token: 0x06012122 RID: 74018 RVA: 0x0023C866 File Offset: 0x0023AA66
		public string Description
		{
			get
			{
				return this.Id + " Description";
			}
		}

		// Token: 0x17002F0D RID: 12045
		// (get) Token: 0x06012123 RID: 74019 RVA: 0x0023C878 File Offset: 0x0023AA78
		public string Location
		{
			get
			{
				return this.Id + " Location";
			}
		}

		// Token: 0x06012124 RID: 74020 RVA: 0x0067B8B8 File Offset: 0x00679AB8
		public int GetLoyaltyLevel(BackendConfigSettingsClass.GInterface168 info)
		{
			for (int i = this.LoyaltyLevels.Length - 1; i >= 0; i--)
			{
				if (this.LoyaltyLevels[i].MeetsRequirements(info))
				{
					return i + 1;
				}
			}
			return 1;
		}

		// Token: 0x06012125 RID: 74021 RVA: 0x0067B8F4 File Offset: 0x00679AF4
		public BackendConfigSettingsClass.TraderLoyaltyLevel? GetLoyaltyLevelSettings(int loyaltyLevel)
		{
			loyaltyLevel--;
			if (this.LoyaltyLevels.Length > loyaltyLevel)
			{
				return new BackendConfigSettingsClass.TraderLoyaltyLevel?(this.LoyaltyLevels[loyaltyLevel]);
			}
			return null;
		}

		// Token: 0x06012126 RID: 74022 RVA: 0x0023C88A File Offset: 0x0023AA8A
		public void InitSession(Func<Task<Texture2D>> avatarGetter)
		{
			this.AvatarGetter = avatarGetter;
		}

		// Token: 0x06012127 RID: 74023 RVA: 0x0067B930 File Offset: 0x00679B30
		public Task<Sprite> GetAvatar()
		{
			BackendConfigSettingsClass.TraderSettings.Struct279 @struct;
			@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder<Sprite>.Create();
			@struct.traderSettings_0 = this;
			@struct.int_0 = -1;
			@struct.asyncTaskMethodBuilder_0.Start<BackendConfigSettingsClass.TraderSettings.Struct279>(ref @struct);
			return @struct.asyncTaskMethodBuilder_0.Task;
		}

		// Token: 0x06012128 RID: 74024 RVA: 0x0023C893 File Offset: 0x0023AA93
		public Task<bool> GetAndAssignAvatar(Image image, CancellationToken cancellationToken)
		{
			return this.method_0(image, cancellationToken);
		}

		// Token: 0x06012129 RID: 74025 RVA: 0x0067B974 File Offset: 0x00679B74
		public Task<bool> method_0(Image image, CancellationToken cancellationToken)
		{
			BackendConfigSettingsClass.TraderSettings.Struct278 @struct;
			@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder<bool>.Create();
			@struct.traderSettings_0 = this;
			@struct.image = image;
			@struct.cancellationToken = cancellationToken;
			@struct.int_0 = -1;
			@struct.asyncTaskMethodBuilder_0.Start<BackendConfigSettingsClass.TraderSettings.Struct278>(ref @struct);
			return @struct.asyncTaskMethodBuilder_0.Task;
		}

		// Token: 0x0400E988 RID: 59784
		[JsonProperty("_id")]
		public string Id;

		// Token: 0x0400E989 RID: 59785
		[JsonProperty("avatar")]
		public string AvatarURL;

		// Token: 0x0400E98A RID: 59786
		[JsonProperty("balance_rub")]
		public long BalanceRUB;

		// Token: 0x0400E98B RID: 59787
		[JsonProperty("balance_dol")]
		public long BalanceUSD;

		// Token: 0x0400E98C RID: 59788
		[JsonProperty("balance_eur")]
		public long BalanceEUR;

		// Token: 0x0400E98D RID: 59789
		[JsonProperty("discount")]
		public float Discount;

		// Token: 0x0400E98E RID: 59790
		[JsonProperty("discount_end")]
		public long DiscountEnd;

		// Token: 0x0400E98F RID: 59791
		[JsonProperty("buyer_up")]
		public bool BuyerUp;

		// Token: 0x0400E990 RID: 59792
		[JsonProperty("sell_modifier_for_prohibited_items")]
		public int ProhibitedItemsSellModifier;

		// Token: 0x0400E991 RID: 59793
		[JsonProperty("currency")]
		public ECurrencyType Currency;

		// Token: 0x0400E992 RID: 59794
		[JsonProperty("repair")]
		public BackendConfigSettingsClass.TraderRepair Repair;

		// Token: 0x0400E993 RID: 59795
		[JsonProperty("insurance")]
		public BackendConfigSettingsClass.TraderInsurance Insurance;

		// Token: 0x0400E994 RID: 59796
		[JsonProperty("customization_seller")]
		public bool CustomizationSeller;

		// Token: 0x0400E995 RID: 59797
		[JsonProperty("medic")]
		public bool Medic;

		// Token: 0x0400E996 RID: 59798
		[JsonProperty("availableInRaid")]
		public bool AvailableInRaid = true;

		// Token: 0x0400E997 RID: 59799
		[JsonProperty("unlockedByDefault")]
		public bool UnlockedByDefault;

		// Token: 0x0400E998 RID: 59800
		[JsonProperty("nextResupply")]
		public int NextResupply;

		// Token: 0x0400E999 RID: 59801
		[JsonProperty("mainDialogue")]
		public MongoID? MainDialog;

		// Token: 0x0400E99D RID: 59805
		[JsonProperty("isCanTransferItems")]
		public bool CanTransferItems;

		// Token: 0x0400E99E RID: 59806
		[JsonProperty("isCanTransferItemsFromPve")]
		public bool CanTransferItemsFromPve;

		// Token: 0x0400E9A1 RID: 59809
		[JsonProperty("loyaltyLevels")]
		public BackendConfigSettingsClass.TraderLoyaltyLevel[] LoyaltyLevels;

		// Token: 0x0400E9A2 RID: 59810
		[NonSerialized]
		public Sprite Avatar;

		// Token: 0x0400E9A3 RID: 59811
		[NonSerialized]
		public Func<Task<Texture2D>> AvatarGetter;

		// Token: 0x0400E9A4 RID: 59812
		[NonSerialized]
		public Task<Texture2D> AvatarTask;

		// Token: 0x02003984 RID: 14724
		[Serializable]
		public class HandbookEntities
		{
			// Token: 0x06015ABE RID: 88766 RVA: 0x00263F31 File Offset: 0x00262131
			public HandbookEntities() : this(Enumerable.Empty<MongoID>(), Enumerable.Empty<MongoID>())
			{
			}

			// Token: 0x06015ABF RID: 88767 RVA: 0x00263F43 File Offset: 0x00262143
			[JsonConstructor]
			public HandbookEntities([JsonProperty("id_list")] MongoID[] items, [JsonProperty("category")] MongoID[] categories) : this(items, categories)
			{
			}

			// Token: 0x06015AC0 RID: 88768 RVA: 0x00263F4D File Offset: 0x0026214D
			public HandbookEntities(IReadOnlyCollection<MongoID> entities)
			{
				this.Items = entities;
				this.Categories = entities;
			}

			// Token: 0x06015AC1 RID: 88769 RVA: 0x00263F63 File Offset: 0x00262163
			public HandbookEntities(IEnumerable<MongoID> items, IEnumerable<MongoID> categories)
			{
				this.Items = items;
				this.Categories = categories;
			}

			// Token: 0x06015AC2 RID: 88770 RVA: 0x00723200 File Offset: 0x00721400
			public virtual bool Contains(ItemTemplate itemTemplate)
			{
				MongoID id = itemTemplate._id;
				using (IEnumerator<MongoID> enumerator = this.Items.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						if (enumerator.Current == id)
						{
							return true;
						}
					}
				}
				foreach (MongoID mongoId in this.Categories)
				{
					if (itemTemplate.IsChildOf(mongoId))
					{
						return true;
					}
				}
				return false;
			}

			// Token: 0x040127C4 RID: 75716
			public readonly IEnumerable<MongoID> Items;

			// Token: 0x040127C5 RID: 75717
			public readonly IEnumerable<MongoID> Categories;
		}
	}

	// Token: 0x020028BD RID: 10429
	[Serializable]
	public class TraderRepair
	{
		// Token: 0x0400E9A5 RID: 59813
		[JsonProperty("quality")]
		public float Quality;

		// Token: 0x0400E9A6 RID: 59814
		[JsonProperty("excluded_category")]
		public MongoID[] ExcludedCategories;

		// Token: 0x0400E9A7 RID: 59815
		[JsonProperty("currency")]
		public string Currency;

		// Token: 0x0400E9A8 RID: 59816
		[JsonProperty("currency_coefficient")]
		public float CurrencyCoefficient;

		// Token: 0x0400E9A9 RID: 59817
		[JsonProperty("availability")]
		public bool Availability;
	}

	// Token: 0x020028BE RID: 10430
	[Serializable]
	public class TraderInsurance
	{
		// Token: 0x0400E9AA RID: 59818
		[JsonProperty("availability")]
		public bool Availability;

		// Token: 0x0400E9AB RID: 59819
		[JsonProperty("min_payment")]
		public int MinPayment;

		// Token: 0x0400E9AC RID: 59820
		[JsonProperty("min_return_hour")]
		public int MinReturnHours;

		// Token: 0x0400E9AD RID: 59821
		[JsonProperty("max_return_hour")]
		public int MaxReturnHours;

		// Token: 0x0400E9AE RID: 59822
		[JsonProperty("excluded_category")]
		public string[] ExcludedCategories;
	}

	// Token: 0x020028BF RID: 10431
	public class GClass1717
	{
		// Token: 0x0400E9AF RID: 59823
		public int armorClassDivisor = 3;

		// Token: 0x0400E9B0 RID: 59824
		public float durabilityPointCostArmor = 0.5f;

		// Token: 0x0400E9B1 RID: 59825
		public float durabilityPointCostGuns = 0.5f;

		// Token: 0x0400E9B2 RID: 59826
		public Dictionary<ERepairStrategyType, BackendConfigSettingsClass.GClass1717.GClass1718> RepairStrategies;

		// Token: 0x0400E9B3 RID: 59827
		public float currentDurabilityLossToRemoveBuff = 0.33f;

		// Token: 0x0400E9B4 RID: 59828
		public float maxDurabilityLossToRemoveBuff = 0.05f;

		// Token: 0x0400E9B5 RID: 59829
		public int minimumLevelToApplyBuff = 25;

		// Token: 0x0400E9B6 RID: 59830
		public Dictionary<ERepairBuffType, BackendConfigSettingsClass.GClass1717.GClass1719> ItemEnhancementSettings;

		// Token: 0x02003987 RID: 14727
		public class GClass1718
		{
			// Token: 0x040127D0 RID: 75728
			public string[] Filter = new string[0];

			// Token: 0x040127D1 RID: 75729
			public ERepairBuffType[] BuffTypes = new ERepairBuffType[0];
		}

		// Token: 0x02003988 RID: 14728
		public class GClass1719
		{
			// Token: 0x040127D2 RID: 75730
			public float PriceModifier = 1f;
		}
	}

	// Token: 0x020028C0 RID: 10432
	public class GClass1720
	{
		// Token: 0x0601212E RID: 74030 RVA: 0x0067BA18 File Offset: 0x00679C18
		public float GetMultForLootingAttempts(int count)
		{
			int num = count - 1;
			if (num >= 0 && num < this.LootAttempts.Length)
			{
				return this.LootAttempts[num].Mult;
			}
			return 0f;
		}

		// Token: 0x0400E9B7 RID: 59831
		[JsonProperty("loot_attempts")]
		public BackendConfigSettingsClass.GClass1720.GClass1721[] LootAttempts;

		// Token: 0x0400E9B8 RID: 59832
		[JsonProperty("expForLockedDoorOpen")]
		public int ExpForLockedDoorOpen;

		// Token: 0x0400E9B9 RID: 59833
		[JsonProperty("expForLockedDoorBreach")]
		public int ExpForLockedDoorBreach;

		// Token: 0x0400E9BA RID: 59834
		[JsonProperty("kill")]
		public BackendConfigSettingsClass.GClass1720.GClass1722 Kill;

		// Token: 0x0400E9BB RID: 59835
		[JsonProperty("level")]
		public BackendConfigSettingsClass.GClass1720.GClass1724 Level;

		// Token: 0x0400E9BC RID: 59836
		[JsonProperty("heal")]
		public BackendConfigSettingsClass.GClass1720.GClass1725 Heal;

		// Token: 0x0400E9BD RID: 59837
		[JsonProperty("match_end")]
		public BackendConfigSettingsClass.GClass1720.GClass1726 MatchEnd;

		// Token: 0x0400E9BE RID: 59838
		[JsonProperty("triggerMult")]
		public float TriggerMult;

		// Token: 0x0400E9BF RID: 59839
		[JsonProperty("expForLevelOneDogtag")]
		public float ExpForLevelOneDogtag;

		// Token: 0x02003989 RID: 14729
		public class GClass1721
		{
			// Token: 0x040127D3 RID: 75731
			[JsonProperty("k_exp")]
			public float Mult;
		}

		// Token: 0x0200398A RID: 14730
		public class GClass1722
		{
			// Token: 0x06015ACA RID: 88778 RVA: 0x00723508 File Offset: 0x00721708
			public int GetKillingBonusPercent(int killed)
			{
				int num = Mathf.Clamp(killed - 1, 0, this.Combo.Length - 1);
				return this.Combo[num].Percent;
			}

			// Token: 0x040127D4 RID: 75732
			[JsonProperty("victimLevelExp")]
			public int VictimLevelExp;

			// Token: 0x040127D5 RID: 75733
			[JsonProperty("victimBotLevelExp")]
			public int VictimBotLevelExp;

			// Token: 0x040127D6 RID: 75734
			[JsonProperty("pmcHeadShotMult")]
			public float PmcHeadShotMult;

			// Token: 0x040127D7 RID: 75735
			[JsonProperty("botHeadShotMult")]
			public float BotHeadShotMult;

			// Token: 0x040127D8 RID: 75736
			[JsonProperty("pmcExpOnDamageAllHealth")]
			public float PmcExpOnDamageAllHealth;

			// Token: 0x040127D9 RID: 75737
			[JsonProperty("botExpOnDamageAllHealth")]
			public float BotExpOnDamageAllHealth;

			// Token: 0x040127DA RID: 75738
			[JsonProperty("longShotDistance")]
			public float LongShotDistance;

			// Token: 0x040127DB RID: 75739
			[JsonProperty("bloodLossToLitre")]
			public float BloodLossToLitre;

			// Token: 0x040127DC RID: 75740
			[JsonProperty("combo")]
			public BackendConfigSettingsClass.GClass1720.GClass1722.GClass1723[] Combo;

			// Token: 0x02003AFD RID: 15101
			public class GClass1723
			{
				// Token: 0x04012D63 RID: 77155
				[JsonProperty("percent")]
				public int Percent;
			}
		}

		// Token: 0x0200398B RID: 14731
		public class GClass1724
		{
			// Token: 0x040127DD RID: 75741
			[JsonProperty("exp_table")]
			public QuestDictionaryClass<int> Table;

			// Token: 0x040127DE RID: 75742
			[JsonProperty("mastering1")]
			public int Mastering1;

			// Token: 0x040127DF RID: 75743
			[JsonProperty("mastering2")]
			public int Mastering2;
		}

		// Token: 0x0200398C RID: 14732
		public class GClass1725
		{
			// Token: 0x040127E0 RID: 75744
			[JsonProperty("expForHeal")]
			public float ExpForHeal;

			// Token: 0x040127E1 RID: 75745
			[JsonProperty("expForEnergy")]
			public float ExpForEnergy;

			// Token: 0x040127E2 RID: 75746
			[JsonProperty("expForHydration")]
			public float ExpForHydration;
		}

		// Token: 0x0200398D RID: 14733
		public class GClass1726
		{
			// Token: 0x06015ACE RID: 88782 RVA: 0x00263FE8 File Offset: 0x002621E8
			public int GetReward(ExitStatus status)
			{
				switch (status)
				{
				case ExitStatus.Survived:
					return this.SurvivedReward;
				case ExitStatus.Runner:
					return this.RunnerReward;
				case ExitStatus.MissingInAction:
					return this.MiaReward;
				case ExitStatus.Transit:
					return this.TransitReward;
				}
				return 0;
			}

			// Token: 0x06015ACF RID: 88783 RVA: 0x00723538 File Offset: 0x00721738
			public float GetMultiplier(ExitStatus exitStatus, int transitCount)
			{
				switch (exitStatus)
				{
				case ExitStatus.Survived:
					if (transitCount <= 0)
					{
						return this.SurvivedMult;
					}
					return this.method_0(transitCount);
				case ExitStatus.Killed:
					return this.KilledMult;
				case ExitStatus.Left:
					return this.LeftMult;
				case ExitStatus.Runner:
					return this.RunnerMult;
				case ExitStatus.MissingInAction:
					return this.MiaMult;
				default:
					return 1f;
				}
			}

			// Token: 0x06015AD0 RID: 88784 RVA: 0x00723594 File Offset: 0x00721794
			public float method_0(int count)
			{
				int num = Mathf.Clamp(count, 0, this.transit_mult.Length - 1);
				return this.transit_mult[num].mlp;
			}

			// Token: 0x040127E3 RID: 75747
			[JsonProperty("survived_exp_requirement")]
			public int SurvivedExpRequirement;

			// Token: 0x040127E4 RID: 75748
			[JsonProperty("survived_seconds_requirement")]
			public int SurvivedTimeRequirement = 600;

			// Token: 0x040127E5 RID: 75749
			[JsonProperty("survived_exp_reward")]
			public int SurvivedReward;

			// Token: 0x040127E6 RID: 75750
			[JsonProperty("transit_exp_reward")]
			public int TransitReward;

			// Token: 0x040127E7 RID: 75751
			[JsonProperty("mia_exp_reward")]
			public int MiaReward;

			// Token: 0x040127E8 RID: 75752
			[JsonProperty("runner_exp_reward")]
			public int RunnerReward;

			// Token: 0x040127E9 RID: 75753
			[JsonProperty("leftMult")]
			public float LeftMult;

			// Token: 0x040127EA RID: 75754
			[JsonProperty("killedMult")]
			public float KilledMult;

			// Token: 0x040127EB RID: 75755
			[JsonProperty("miaMult")]
			public float MiaMult;

			// Token: 0x040127EC RID: 75756
			[JsonProperty("survivedMult")]
			public float SurvivedMult;

			// Token: 0x040127ED RID: 75757
			[JsonProperty("runnerMult")]
			public float RunnerMult;

			// Token: 0x040127EE RID: 75758
			[JsonProperty("transit_mult")]
			public BackendConfigSettingsClass.GClass1720.GClass1726.GClass1727[] transit_mult;

			// Token: 0x02003AFE RID: 15102
			public class GClass1727
			{
				// Token: 0x04012D64 RID: 77156
				[JsonProperty("mlp")]
				public float mlp;
			}
		}
	}

	// Token: 0x020028C1 RID: 10433
	public class AimingConfiguration
	{
		// Token: 0x0400E9C0 RID: 59840
		public Vector3 ProceduralIntensityByPose = new Vector3(0.33f, 0.66f, 1f);

		// Token: 0x0400E9C1 RID: 59841
		public float AimProceduralIntensity = 1f;

		// Token: 0x0400E9C2 RID: 59842
		public float MinTimeHeavy = 0.95f;

		// Token: 0x0400E9C3 RID: 59843
		public float MaxTimeHeavy = 2.4f;

		// Token: 0x0400E9C4 RID: 59844
		public float MinTimeLight = 0.35f;

		// Token: 0x0400E9C5 RID: 59845
		public float MaxTimeLight = 2f;

		// Token: 0x0400E9C6 RID: 59846
		public float HeavyWeight = 9f;

		// Token: 0x0400E9C7 RID: 59847
		public float LightWeight = 0.6f;

		// Token: 0x0400E9C8 RID: 59848
		public float RecoilScaling = 1f;

		// Token: 0x0400E9C9 RID: 59849
		public float RecoilDamping = 0.66f;

		// Token: 0x0400E9CA RID: 59850
		public float CameraSnapGlobalMult = 1f;

		// Token: 0x0400E9CB RID: 59851
		public Vector3 RecoilXIntensityByPose = new Vector3(0.35f, 0.7f, 1f);

		// Token: 0x0400E9CC RID: 59852
		public Vector3 RecoilYIntensityByPose = new Vector3(0.7f, 0.7f, 1f);

		// Token: 0x0400E9CD RID: 59853
		public Vector3 RecoilZIntensityByPose = new Vector3(0.7f, 0.7f, 1f);

		// Token: 0x0400E9CE RID: 59854
		public bool RecoilCrank;

		// Token: 0x0400E9CF RID: 59855
		public float RecoilHandDamping = 0.5f;

		// Token: 0x0400E9D0 RID: 59856
		public float RecoilConvergenceMult = 1f;

		// Token: 0x0400E9D1 RID: 59857
		public float RecoilVertBonus;

		// Token: 0x0400E9D2 RID: 59858
		public float RecoilBackBonus;
	}

	// Token: 0x020028C2 RID: 10434
	public class GClass1728
	{
		// Token: 0x17002F0E RID: 12046
		// (get) Token: 0x06012131 RID: 74033 RVA: 0x0023C8C4 File Offset: 0x0023AAC4
		// (set) Token: 0x06012132 RID: 74034 RVA: 0x0023C8CC File Offset: 0x0023AACC
		[JsonProperty]
		public BackendConfigSettingsClass.GClass1728.PlayerHealthFactorsSettings ProfileHealthSettings { get; set; }

		// Token: 0x0400E9D3 RID: 59859
		[CompilerGenerated]
		[NonSerialized]
		public BackendConfigSettingsClass.GClass1728.PlayerHealthFactorsSettings PlayerHealthFactorsSettings_0;

		// Token: 0x0400E9D4 RID: 59860
		public GClass3019 Effects;

		// Token: 0x0400E9D5 RID: 59861
		public BackendConfigSettingsClass.GClass1728.GClass1729 Falling;

		// Token: 0x0400E9D6 RID: 59862
		public BackendConfigSettingsClass.GClass1728.GClass1730 HealPrice;

		// Token: 0x0200398E RID: 14734
		public class HealthFactorData
		{
			// Token: 0x1700352E RID: 13614
			// (get) Token: 0x06015AD2 RID: 88786 RVA: 0x007235C0 File Offset: 0x007217C0
			public ValueStruct ValueStruct
			{
				get
				{
					return new ValueStruct
					{
						Maximum = this.Maximum,
						Minimum = this.Minimum,
						Current = this.Default,
						OverDamageReceivedMultiplier = this.OverDamageReceivedMultiplier,
						EnvironmentDamageMultiplier = this.EnvironmentDamageMultiplier
					};
				}
			}

			// Token: 0x1700352F RID: 13615
			// (get) Token: 0x06015AD3 RID: 88787 RVA: 0x00723618 File Offset: 0x00721818
			public Profile.ProfileHealthClass.ValueInfo ValueInfo
			{
				get
				{
					return new Profile.ProfileHealthClass.ValueInfo
					{
						Maximum = this.Maximum,
						Minimum = this.Minimum,
						Current = this.Default,
						OverDamageReceivedMultiplier = this.OverDamageReceivedMultiplier,
						EnvironmentDamageMultiplier = this.EnvironmentDamageMultiplier
					};
				}
			}

			// Token: 0x17003530 RID: 13616
			// (get) Token: 0x06015AD4 RID: 88788 RVA: 0x0026403A File Offset: 0x0026223A
			public HealthValue HealthValue
			{
				get
				{
					return new HealthValue(this.ValueInfo);
				}
			}

			// Token: 0x040127EF RID: 75759
			public float Minimum;

			// Token: 0x040127F0 RID: 75760
			public float Maximum;

			// Token: 0x040127F1 RID: 75761
			public float Default;

			// Token: 0x040127F2 RID: 75762
			public float OverDamageReceivedMultiplier;

			// Token: 0x040127F3 RID: 75763
			public float EnvironmentDamageMultiplier;
		}

		// Token: 0x0200398F RID: 14735
		[Serializable]
		public class PlayerHealthFactorsSettings
		{
			// Token: 0x17003531 RID: 13617
			// (get) Token: 0x06015AD6 RID: 88790 RVA: 0x0026404F File Offset: 0x0026224F
			// (set) Token: 0x06015AD7 RID: 88791 RVA: 0x00264057 File Offset: 0x00262257
			[JsonProperty]
			public Dictionary<EBodyPart, BackendConfigSettingsClass.GClass1728.HealthFactorData> BodyPartsSettings { get; set; }

			// Token: 0x17003532 RID: 13618
			// (get) Token: 0x06015AD8 RID: 88792 RVA: 0x00264060 File Offset: 0x00262260
			// (set) Token: 0x06015AD9 RID: 88793 RVA: 0x00264068 File Offset: 0x00262268
			[JsonProperty]
			public Dictionary<EHealthFactorType, BackendConfigSettingsClass.GClass1728.HealthFactorData> HealthFactorsSettings { get; set; }

			// Token: 0x17003533 RID: 13619
			// (get) Token: 0x06015ADA RID: 88794 RVA: 0x00264071 File Offset: 0x00262271
			// (set) Token: 0x06015ADB RID: 88795 RVA: 0x00264079 File Offset: 0x00262279
			[JsonProperty]
			public string DefaultStimulatorBuff { get; set; } = string.Empty;
		}

		// Token: 0x02003990 RID: 14736
		public class GClass1729
		{
			// Token: 0x040127F7 RID: 75767
			public float DamagePerMeter;

			// Token: 0x040127F8 RID: 75768
			public float SafeHeight;
		}

		// Token: 0x02003991 RID: 14737
		public class GClass1730
		{
			// Token: 0x06015ADE RID: 88798 RVA: 0x00723668 File Offset: 0x00721868
			public bool IsFastHealFree(Profile profile)
			{
				return this.TrialLevels > 0 && profile.Info.Level <= this.TrialLevels && this.TrialRaids > 0 && profile.EftStats.OverallCounters.GetLong(new object[]
				{
					CounterTag.Sessions,
					CounterTag.Pmc
				}) <= (long)this.TrialRaids;
			}

			// Token: 0x040127F9 RID: 75769
			public float HealthPointPrice;

			// Token: 0x040127FA RID: 75770
			public float HydrationPointPrice;

			// Token: 0x040127FB RID: 75771
			public float EnergyPointPrice;

			// Token: 0x040127FC RID: 75772
			public int TrialLevels;

			// Token: 0x040127FD RID: 75773
			public int TrialRaids;
		}
	}

	// Token: 0x020028C3 RID: 10435
	public class GClass1731
	{
		// Token: 0x0400E9D7 RID: 59863
		public float Destructibility;

		// Token: 0x0400E9D8 RID: 59864
		public float MinRepairDegradation;

		// Token: 0x0400E9D9 RID: 59865
		public float MaxRepairDegradation;

		// Token: 0x0400E9DA RID: 59866
		public float ExplosionDestructibility;

		// Token: 0x0400E9DB RID: 59867
		public float MinRepairKitDegradation;

		// Token: 0x0400E9DC RID: 59868
		public float MaxRepairKitDegradation;
	}

	// Token: 0x020028C4 RID: 10436
	public class GClass1732
	{
		// Token: 0x06012135 RID: 74037 RVA: 0x0023C8E5 File Offset: 0x0023AAE5
		public BackendConfigSettingsClass.GClass1732.GClass1733 GetArmorClass(int classIndex)
		{
			classIndex = Mathf.Clamp(classIndex, 0, this.ArmorClass.Length - 1);
			return this.ArmorClass[classIndex];
		}

		// Token: 0x0400E9DD RID: 59869
		[JsonProperty("class")]
		public BackendConfigSettingsClass.GClass1732.GClass1733[] ArmorClass;

		// Token: 0x02003992 RID: 14738
		public class GClass1733
		{
			// Token: 0x040127FE RID: 75774
			[JsonProperty("resistance")]
			public int Resistance;
		}
	}

	// Token: 0x020028C5 RID: 10437
	public class GClass1734
	{
		// Token: 0x0400E9DE RID: 59870
		public string[] Templates;

		// Token: 0x0400E9DF RID: 59871
		[JsonProperty("Name")]
		public string Id;

		// Token: 0x0400E9E0 RID: 59872
		public int Level2;

		// Token: 0x0400E9E1 RID: 59873
		public int Level3;
	}

	// Token: 0x020028C6 RID: 10438
	public class GClass1735
	{
		// Token: 0x06012138 RID: 74040 RVA: 0x0067BB4C File Offset: 0x00679D4C
		public float GetAt(float normalEnergy)
		{
			normalEnergy = Mathf.Clamp(normalEnergy, 0f, this.RightLimit);
			if (normalEnergy > this.RightPlatoPoint)
			{
				return (1f - this.LowerRightPoint) * (normalEnergy - this.RightPlatoPoint) / (this.RightPlatoPoint - this.RightLimit) + 1f;
			}
			if (normalEnergy > this.LeftPlatoPoint)
			{
				return 1f;
			}
			if (normalEnergy <= 0f)
			{
				return this.ZeroValue;
			}
			return this.LowerLeftPoint + (1f - this.LowerLeftPoint) * normalEnergy / this.LeftPlatoPoint;
		}

		// Token: 0x0400E9E2 RID: 59874
		public float LowerLeftPoint = 1f;

		// Token: 0x0400E9E3 RID: 59875
		public float LowerRightPoint = 1f;

		// Token: 0x0400E9E4 RID: 59876
		public float LeftPlatoPoint = 1f;

		// Token: 0x0400E9E5 RID: 59877
		public float RightPlatoPoint = 1f;

		// Token: 0x0400E9E6 RID: 59878
		public float RightLimit = 1f;

		// Token: 0x0400E9E7 RID: 59879
		public float ZeroValue = 1f;
	}

	// Token: 0x020028C7 RID: 10439
	public class GClass1736
	{
		// Token: 0x17002F0F RID: 12047
		// (get) Token: 0x0601213A RID: 74042 RVA: 0x0067BC34 File Offset: 0x00679E34
		public float LowerOverweightLimit
		{
			get
			{
				return Mathf.Min(new float[]
				{
					this.WalkOverweightLimits.x,
					this.BaseOverweightLimits.x,
					this.SprintOverweightLimits.x,
					this.WalkSpeedOverweightLimits.x
				});
			}
		}

		// Token: 0x17002F10 RID: 12048
		// (get) Token: 0x0601213B RID: 74043 RVA: 0x0023C914 File Offset: 0x0023AB14
		public float UpperOverweightLimit
		{
			get
			{
				return this.BaseOverweightLimits.y;
			}
		}

		// Token: 0x0400E9E8 RID: 59880
		public float Capacity = 100f;

		// Token: 0x0400E9E9 RID: 59881
		public float SprintDrainRate = 4f;

		// Token: 0x0400E9EA RID: 59882
		public float BaseRestorationRate = 5f;

		// Token: 0x0400E9EB RID: 59883
		public float JumpConsumption = 7f;

		// Token: 0x0400E9EC RID: 59884
		public float WeaponFastSwitchConsumption = 15f;

		// Token: 0x0400E9ED RID: 59885
		public float GrenadeHighThrow = 8f;

		// Token: 0x0400E9EE RID: 59886
		public float GrenadeLowThrow = 6f;

		// Token: 0x0400E9EF RID: 59887
		public float AimDrainRate = 3f;

		// Token: 0x0400E9F0 RID: 59888
		public float AimRangeFinderDrainRate = 1.5f;

		// Token: 0x0400E9F1 RID: 59889
		public float OxygenCapacity = 150f;

		// Token: 0x0400E9F2 RID: 59890
		public float OxygenRestoration = 5f;

		// Token: 0x0400E9F3 RID: 59891
		public float HandsCapacity = 150f;

		// Token: 0x0400E9F4 RID: 59892
		public float HandsRestoration = 5f;

		// Token: 0x0400E9F5 RID: 59893
		public Vector2 WalkOverweightLimits = new Vector2(30f, 60f);

		// Token: 0x0400E9F6 RID: 59894
		public Vector2 BaseOverweightLimits = new Vector2(35f, 60f);

		// Token: 0x0400E9F7 RID: 59895
		public Vector2 SprintOverweightLimits = new Vector2(20f, 40f);

		// Token: 0x0400E9F8 RID: 59896
		public Vector2 WalkSpeedOverweightLimits = new Vector2(45f, 80f);

		// Token: 0x0400E9F9 RID: 59897
		public Vector2 CrouchConsumption = new Vector2(0.5f, 3f);

		// Token: 0x0400E9FA RID: 59898
		public Vector2 WalkConsumption = new Vector2(0.5f, 2f);

		// Token: 0x0400E9FB RID: 59899
		public Vector2 TransitionSpeed = new Vector2(1f, 0.7f);

		// Token: 0x0400E9FC RID: 59900
		public Vector2 VaultLegsConsumption = new Vector2(0.5f, 3f);

		// Token: 0x0400E9FD RID: 59901
		public Vector2 VaultOneHandConsumption = new Vector2(0.5f, 3f);

		// Token: 0x0400E9FE RID: 59902
		public Vector3 ClimbLegsConsumption = new Vector3(0.5f, 3f);

		// Token: 0x0400E9FF RID: 59903
		public Vector3 ClimbOneHandConsumption = new Vector3(0.5f, 3f);

		// Token: 0x0400EA00 RID: 59904
		public Vector3 ClimbTwoHandsConsumption = new Vector3(0.5f, 3f);

		// Token: 0x0400EA01 RID: 59905
		public Vector2 PoseLevelIncreaseSpeed = new Vector2(1.4f, 0.8f);

		// Token: 0x0400EA02 RID: 59906
		public Vector2 PoseLevelDecreaseSpeed = new Vector2(2f, 1.4f);

		// Token: 0x0400EA03 RID: 59907
		public Vector2 StandupConsumption = new Vector2(5f, 10f);

		// Token: 0x0400EA04 RID: 59908
		public Vector2 PoseLevelConsumptionPerNotch = new Vector2(1f, 2f);

		// Token: 0x0400EA05 RID: 59909
		public Vector2 SoundRadius = new Vector2(1f, 3f);

		// Token: 0x0400EA06 RID: 59910
		public float SprintSpeedLowerLimit = 0.4f;

		// Token: 0x0400EA07 RID: 59911
		public float SprintSensitivityLowerLimit = 0.5f;

		// Token: 0x0400EA08 RID: 59912
		public float AimingSpeedMultiplier = 0.7f;

		// Token: 0x0400EA09 RID: 59913
		public float WalkVisualEffectMultiplier = 3f;

		// Token: 0x0400EA0A RID: 59914
		public Vector3 AimConsumptionByPose;

		// Token: 0x0400EA0B RID: 59915
		public Vector3 RestorationMultiplierByPose;

		// Token: 0x0400EA0C RID: 59916
		public Vector3 OverweightConsumptionByPose;

		// Token: 0x0400EA0D RID: 59917
		public float ProneConsumption = 0.5f;

		// Token: 0x0400EA0E RID: 59918
		public float BaseHoldBreathConsumption = 3f;

		// Token: 0x0400EA0F RID: 59919
		public float ExhaustedMeleeSpeed = 0.8f;

		// Token: 0x0400EA10 RID: 59920
		public float FatigueRestorationRate = 0.2f;

		// Token: 0x0400EA11 RID: 59921
		public float FatigueAmountToCreateEffect = 10f;

		// Token: 0x0400EA12 RID: 59922
		public float ExhaustedMeleeDamageMultiplier = 0.8f;

		// Token: 0x0400EA13 RID: 59923
		public float FallDamageMultiplier = 1.5f;

		// Token: 0x0400EA14 RID: 59924
		public float SafeHeightOverweight = 2f;

		// Token: 0x0400EA15 RID: 59925
		public Vector2 HoldBreathStaminaMultiplier = new Vector2(2f, 1f);

		// Token: 0x0400EA16 RID: 59926
		public bool StaminaExhaustionCausesJiggle = true;

		// Token: 0x0400EA17 RID: 59927
		public bool StaminaExhaustionStartsBreathSound = true;

		// Token: 0x0400EA18 RID: 59928
		public bool StaminaExhaustionRocksCamera = true;

		// Token: 0x0400EA19 RID: 59929
		public float MountingVerticalAimDrainRateMultiplier = 0.85f;

		// Token: 0x0400EA1A RID: 59930
		public float MountingHorizontalAimDrainRateMultiplier = 0.5f;

		// Token: 0x0400EA1B RID: 59931
		public float BipodAimDrainRateMultiplier = 0.2f;
	}

	// Token: 0x020028C8 RID: 10440
	public class GClass1737
	{
		// Token: 0x0400EA1C RID: 59932
		public string TemplateId;

		// Token: 0x0400EA1D RID: 59933
		public int MaxInLobby;

		// Token: 0x0400EA1E RID: 59934
		public int MaxInRaid;
	}

	// Token: 0x020028C9 RID: 10441
	public class GClass1738
	{
		// Token: 0x0400EA1F RID: 59935
		public float AmmoMalfChanceMult;

		// Token: 0x0400EA20 RID: 59936
		public float MagazineMalfChanceMult;

		// Token: 0x0400EA21 RID: 59937
		public float MalfRepairHardSlideMult;

		// Token: 0x0400EA22 RID: 59938
		public float MalfRepairOneHandBrokenMult;

		// Token: 0x0400EA23 RID: 59939
		public float MalfRepairTwoHandsBrokenMult;

		// Token: 0x0400EA24 RID: 59940
		public bool AllowMalfForBots;

		// Token: 0x0400EA25 RID: 59941
		public int ShowGlowAttemptsCount;

		// Token: 0x0400EA26 RID: 59942
		public float OutToIdleSpeedMultForPistol;

		// Token: 0x0400EA27 RID: 59943
		public float IdleToOutSpeedMultOnMalf;

		// Token: 0x0400EA28 RID: 59944
		public float TimeToQuickdrawPistol;

		// Token: 0x0400EA29 RID: 59945
		public Vector3 DurRangeToIgnoreMalfs = new Vector3(100f, 100f, 0f);

		// Token: 0x0400EA2A RID: 59946
		public float DurFeedWt;

		// Token: 0x0400EA2B RID: 59947
		public float DurMisfireWt;

		// Token: 0x0400EA2C RID: 59948
		public float DurJamWt;

		// Token: 0x0400EA2D RID: 59949
		public float DurSoftSlideWt;

		// Token: 0x0400EA2E RID: 59950
		public float DurHardSlideMinWt;

		// Token: 0x0400EA2F RID: 59951
		public float DurHardSlideMaxWt;

		// Token: 0x0400EA30 RID: 59952
		public float AmmoMisfireWt;

		// Token: 0x0400EA31 RID: 59953
		public float AmmoFeedWt;

		// Token: 0x0400EA32 RID: 59954
		public float AmmoJamWt;

		// Token: 0x0400EA33 RID: 59955
		public float OverheatFeedWt;

		// Token: 0x0400EA34 RID: 59956
		public float OverheatJamWt;

		// Token: 0x0400EA35 RID: 59957
		public float OverheatSoftSlideWt;

		// Token: 0x0400EA36 RID: 59958
		public float OverheatHardSlideMinWt;

		// Token: 0x0400EA37 RID: 59959
		public float OverheatHardSlideMaxWt;
	}

	// Token: 0x020028CA RID: 10442
	public class GClass1739
	{
		// Token: 0x0400EA38 RID: 59960
		public float MinOverheat;

		// Token: 0x0400EA39 RID: 59961
		public float MaxOverheat = 200f;

		// Token: 0x0400EA3A RID: 59962
		public float OverheatProblemsStart = 100f;

		// Token: 0x0400EA3B RID: 59963
		public float ModHeatFactor;

		// Token: 0x0400EA3C RID: 59964
		public float ModCoolFactor;

		// Token: 0x0400EA3D RID: 59965
		public float MinWearOnOverheat;

		// Token: 0x0400EA3E RID: 59966
		public float MaxWearOnOverheat;

		// Token: 0x0400EA3F RID: 59967
		public float MinWearOnMaxOverheat;

		// Token: 0x0400EA40 RID: 59968
		public float MaxWearOnMaxOverheat;

		// Token: 0x0400EA41 RID: 59969
		public float OverheatWearLimit;

		// Token: 0x0400EA42 RID: 59970
		public float MaxCOIIncreaseMult;

		// Token: 0x0400EA43 RID: 59971
		public float MinMalfChance;

		// Token: 0x0400EA44 RID: 59972
		public float MaxMalfChance;

		// Token: 0x0400EA45 RID: 59973
		public float DurReduceMinMult;

		// Token: 0x0400EA46 RID: 59974
		public float DurReduceMaxMult;

		// Token: 0x0400EA47 RID: 59975
		public float BarrelMoveRndDuration;

		// Token: 0x0400EA48 RID: 59976
		public float BarrelMoveMaxMult;

		// Token: 0x0400EA49 RID: 59977
		public float FireratePitchMult;

		// Token: 0x0400EA4A RID: 59978
		public float FirerateReduceMinMult;

		// Token: 0x0400EA4B RID: 59979
		public float FirerateReduceMaxMult;

		// Token: 0x0400EA4C RID: 59980
		public float FirerateOverheatBorder;

		// Token: 0x0400EA4D RID: 59981
		public bool EnableSlideOnMaxOverheat;

		// Token: 0x0400EA4E RID: 59982
		public float StartSlideOverheat;

		// Token: 0x0400EA4F RID: 59983
		public float FixSlideOverheat;

		// Token: 0x0400EA50 RID: 59984
		public float AutoshotMinOverheat;

		// Token: 0x0400EA51 RID: 59985
		public float AutoshotChance;

		// Token: 0x0400EA52 RID: 59986
		public float AutoshotPossibilityDuration;

		// Token: 0x0400EA53 RID: 59987
		public float HeatVisibleFactor = 1f;

		// Token: 0x0400EA54 RID: 59988
		public float HeatThermalFactor = 1f;

		// Token: 0x0400EA55 RID: 59989
		public float MaxOverheatCoolCoef;
	}

	// Token: 0x020028CB RID: 10443
	public class InertiaSettings
	{
		// Token: 0x0400EA56 RID: 59990
		public Vector2 ExitMovementStateSpeedThreshold = new Vector2(0.02f, 0.02f);

		// Token: 0x0400EA57 RID: 59991
		public Vector2 WalkInertia = new Vector2(0.05f, 0.5f);

		// Token: 0x0400EA58 RID: 59992
		public float FallThreshold = 0.15f;

		// Token: 0x0400EA59 RID: 59993
		public Vector2 SpeedLimitAfterFallMin = new Vector2(0f, 1f);

		// Token: 0x0400EA5A RID: 59994
		public Vector2 SpeedLimitAfterFallMax = new Vector2(4f, 0f);

		// Token: 0x0400EA5B RID: 59995
		public Vector2 SpeedLimitDurationMin = new Vector2(0.3f, 0f);

		// Token: 0x0400EA5C RID: 59996
		public Vector2 SpeedLimitDurationMax = new Vector2(2f, 1f);

		// Token: 0x0400EA5D RID: 59997
		public Vector2 SpeedInertiaAfterJump = new Vector2(1f, 1.4f);

		// Token: 0x0400EA5E RID: 59998
		public float BaseJumpPenaltyDuration = 0.3f;

		// Token: 0x0400EA5F RID: 59999
		public float DurationPower = 1.58f;

		// Token: 0x0400EA60 RID: 60000
		public float BaseJumpPenalty = 0.15f;

		// Token: 0x0400EA61 RID: 60001
		public float PenaltyPower = 1.12f;

		// Token: 0x0400EA62 RID: 60002
		public Vector2 InertiaTiltCurveMin = new Vector2(0f, 0.3f);

		// Token: 0x0400EA63 RID: 60003
		public Vector2 InertiaTiltCurveMax = new Vector2(1f, 0.1f);

		// Token: 0x0400EA64 RID: 60004
		public Vector2 InertiaBackwardCoef = new Vector2(1f, 0.8f);

		// Token: 0x0400EA65 RID: 60005
		public Vector2 TiltInertiaMaxSpeed = new Vector2(1.2f, 1f);

		// Token: 0x0400EA66 RID: 60006
		public Vector2 TiltStartSideBackSpeed = new Vector2(0.5f, 0.2f);

		// Token: 0x0400EA67 RID: 60007
		public Vector2 TiltMaxSideBackSpeed = new Vector2(1f, 0.7f);

		// Token: 0x0400EA68 RID: 60008
		public Vector2 TiltAcceleration = new Vector2(4.5f, 1.5f);

		// Token: 0x0400EA69 RID: 60009
		public int AverageRotationFrameSpan = 60;

		// Token: 0x0400EA6A RID: 60010
		public Vector2 SprintSpeedInertiaCurveMin = new Vector2(0f, 1f);

		// Token: 0x0400EA6B RID: 60011
		public Vector2 SprintSpeedInertiaCurveMax = new Vector2(2.5f, 0.3f);

		// Token: 0x0400EA6C RID: 60012
		public Vector2 SprintBrakeInertia = new Vector2(0f, 55f);

		// Token: 0x0400EA6D RID: 60013
		public Vector2 SprintTransitionMotionPreservation = new Vector2(0.7f, 0.9f);

		// Token: 0x0400EA6E RID: 60014
		public Vector3 InertiaLimits = new Vector3(0f, 65f, 1f);

		// Token: 0x0400EA6F RID: 60015
		public Vector2 WeaponFlipSpeed = new Vector2(0.5f, 2f);

		// Token: 0x0400EA70 RID: 60016
		public float InertiaLimitsStep = 0.3f;

		// Token: 0x0400EA71 RID: 60017
		public Vector2 SprintAccelerationLimits = new Vector2(5f, 0.8f);

		// Token: 0x0400EA72 RID: 60018
		public Vector2 PreSprintAccelerationLimits = new Vector2(5f, 0.8f);

		// Token: 0x0400EA73 RID: 60019
		public Vector2 SideTime = new Vector2(2f, 2f);

		// Token: 0x0400EA74 RID: 60020
		public Vector2 DiagonalTime = new Vector2(1.5f, 1.5f);

		// Token: 0x0400EA75 RID: 60021
		public float MinDirectionBlendTime = 0.1f;

		// Token: 0x0400EA76 RID: 60022
		public Vector2 MoveTimeRange = new Vector2(0.15f, 0.5f);

		// Token: 0x0400EA77 RID: 60023
		public Vector2 MinMovementAccelerationRangeRight = new Vector2(0.4f, 1f);

		// Token: 0x0400EA78 RID: 60024
		public Vector2 MaxMovementAccelerationRangeRight = new Vector2(0.4f, 1f);

		// Token: 0x0400EA79 RID: 60025
		public float SuddenChangesSmoothness = 3f;

		// Token: 0x0400EA7A RID: 60026
		public Vector2 MaxTimeWithoutInput = new Vector2(0.1f, 0.3f);

		// Token: 0x0400EA7B RID: 60027
		public Vector2 ProneDirectionAccelerationRange = new Vector2(2.5f, 2.5f);

		// Token: 0x0400EA7C RID: 60028
		public Vector2 ProneSpeedAccelerationRange = new Vector2(1.2f, 1.2f);

		// Token: 0x0400EA7D RID: 60029
		public Vector2 DiagonalStayTimeRange = new Vector2(0.1f, 0.2f);

		// Token: 0x0400EA7E RID: 60030
		public Vector2 CrouchSpeedAccelerationRange = new Vector2(0.475f, 0.75f);
	}

	// Token: 0x020028CC RID: 10444
	public class GClass1740
	{
		// Token: 0x0400EA7F RID: 60031
		public float GlobalDamageDegradationCoefficient = 0.5f;
	}

	// Token: 0x020028CD RID: 10445
	public class GClass1741
	{
		// Token: 0x0400EA80 RID: 60032
		public int PlaneMinFlightHeight = 150;

		// Token: 0x0400EA81 RID: 60033
		public int PlaneMaxFlightHeight = 200;

		// Token: 0x0400EA82 RID: 60034
		public int PlaneSpeed = 40;

		// Token: 0x0400EA83 RID: 60035
		public int PlaneAdditionalDistance = 120;

		// Token: 0x0400EA84 RID: 60036
		public int ParachuteStartOpenHeight = 120;

		// Token: 0x0400EA85 RID: 60037
		public int ParachuteEndOpenHeight = 100;

		// Token: 0x0400EA86 RID: 60038
		public int PlaneAirdropDuration = 50;

		// Token: 0x0400EA87 RID: 60039
		public int SmokeActivateHeight = 20;

		// Token: 0x0400EA88 RID: 60040
		public int PlaneAirdropSmoke = 30;

		// Token: 0x0400EA89 RID: 60041
		public int PlaneAirdropFlareWait = 30;

		// Token: 0x0400EA8A RID: 60042
		public AirdropSynchronizableObject.EAirdropViewType AirdropViewType;
	}

	// Token: 0x020028CE RID: 10446
	public class GClass1742
	{
		// Token: 0x0400EA8B RID: 60043
		public Dictionary<string, DamageData[]> HandlerDamage = new Dictionary<string, DamageData[]>();
	}

	// Token: 0x020028CF RID: 10447
	public class GClass1743
	{
		// Token: 0x0400EA8C RID: 60044
		public float CustomerCriticalTimeStart = 10f;

		// Token: 0x0400EA8D RID: 60045
		public float CustomerKickNotifTime = 60f;

		// Token: 0x0400EA8E RID: 60046
		public float CustomerAccessTime = 600f;
	}

	// Token: 0x020028D0 RID: 10448
	public class GClass1744
	{
		// Token: 0x0400EA8F RID: 60047
		public string[] AvailableVersions = new string[]
		{
			"edge_of_darkness"
		};
	}

	// Token: 0x020028D1 RID: 10449
	public class GClass1745
	{
		// Token: 0x0400EA90 RID: 60048
		public bool ModeEnabled = true;

		// Token: 0x0400EA91 RID: 60049
		public string[] AvailableVersions = new string[]
		{
			"unheard_edition"
		};
	}

	// Token: 0x020028D2 RID: 10450
	public class GClass1746
	{
		// Token: 0x0400EA92 RID: 60050
		public bool EventActive;

		// Token: 0x0400EA93 RID: 60051
		public int EventTime = 120;

		// Token: 0x0400EA94 RID: 60052
		public int WeatherChangeTime = 5;

		// Token: 0x0400EA95 RID: 60053
		public float ExitTimeMultiplier = 3f;

		// Token: 0x0400EA96 RID: 60054
		public float StaminaMultiplier = 2f;

		// Token: 0x0400EA97 RID: 60055
		public GClass1908 EventWeather;

		// Token: 0x0400EA98 RID: 60056
		public GClass1908 SummonSuccessWeather;

		// Token: 0x0400EA99 RID: 60057
		public GClass1908 SummonFailedWeather;

		// Token: 0x0400EA9A RID: 60058
		public string[] LocationsToIgnore = new string[]
		{
			"factory4_day",
			"factory4_night",
			"hideout",
			"laboratory"
		};
	}

	// Token: 0x020028D3 RID: 10451
	public class TransitSettingsClass
	{
		// Token: 0x0400EA9B RID: 60059
		public bool active;

		// Token: 0x0400EA9C RID: 60060
		public int DeliveryMinPrice = 1000;

		// Token: 0x0400EA9D RID: 60061
		public int DeliveryPrice = 1000;

		// Token: 0x0400EA9E RID: 60062
		public float ModDeliveryCost = 0.1f;

		// Token: 0x0400EA9F RID: 60063
		public float BearPriceMod = 1f;

		// Token: 0x0400EAA0 RID: 60064
		public float UsecPriceMod = 1.5f;

		// Token: 0x0400EAA1 RID: 60065
		public float ScavPriceMod = 0.8f;

		// Token: 0x0400EAA2 RID: 60066
		public float CoefficientDiscountCharisma = 0.002f;

		// Token: 0x0400EAA3 RID: 60067
		public bool ClearAllPlayerEffectsOnTransit = true;

		// Token: 0x0400EAA4 RID: 60068
		public bool RestoreHealthOnDestroyedParts;

		// Token: 0x0400EAA5 RID: 60069
		public int PercentageOfMissingHealthRestore = 50;

		// Token: 0x0400EAA6 RID: 60070
		public int PercentageOfMissingWaterRestore = 50;

		// Token: 0x0400EAA7 RID: 60071
		public int PercentageOfMissingEnergyRestore = 50;
	}

	// Token: 0x020028D4 RID: 10452
	public class GClass1748
	{
		// Token: 0x17002F11 RID: 12049
		// (get) Token: 0x06012149 RID: 74057 RVA: 0x0023CA0D File Offset: 0x0023AC0D
		public int ApplyFrozenEveryMS
		{
			get
			{
				return (int)(this.applyFrozenEverySec * 1000f);
			}
		}

		// Token: 0x17002F12 RID: 12050
		// (get) Token: 0x0601214A RID: 74058 RVA: 0x0023CA1C File Offset: 0x0023AC1C
		public float FireDistanceToHeatSqr
		{
			get
			{
				return this.fireDistanceToHeat * this.fireDistanceToHeat;
			}
		}

		// Token: 0x0400EAA8 RID: 60072
		public bool active;

		// Token: 0x0400EAA9 RID: 60073
		public string[] locations = new string[]
		{
			"Shoreline",
			"Interchange",
			"bigmap",
			"RezervBase",
			"Woods",
			"Lighthouse"
		};

		// Token: 0x0400EAAA RID: 60074
		public string[] nonExitsLocations = new string[]
		{
			"Interchange"
		};

		// Token: 0x0400EAAB RID: 60075
		public string[] sleighLocations = new string[]
		{
			"Interchange"
		};

		// Token: 0x0400EAAC RID: 60076
		public string[] consumables;

		// Token: 0x0400EAAD RID: 60077
		public string[] accessKeys;

		// Token: 0x0400EAAE RID: 60078
		public float interactionDistance = 2f;

		// Token: 0x0400EAAF RID: 60079
		public float repairSec = 8f;

		// Token: 0x0400EAB0 RID: 60080
		public float multitoolRepairSec = 2f;

		// Token: 0x0400EAB1 RID: 60081
		public Vector2 secToBreak = new Vector2(20f, 40f);

		// Token: 0x0400EAB2 RID: 60082
		public Vector2 durability = new Vector2(150f, 350f);

		// Token: 0x0400EAB3 RID: 60083
		public float grenadeDistanceToBreak = 30f;

		// Token: 0x0400EAB4 RID: 60084
		public float knifeCritChanceToBreak = 0.3f;

		// Token: 0x0400EAB5 RID: 60085
		public float rainForFrozen = 0.5f;

		// Token: 0x0400EAB6 RID: 60086
		public float initialFrozenDelaySec = 60f;

		// Token: 0x0400EAB7 RID: 60087
		public float applyFrozenEverySec = 5f;

		// Token: 0x0400EAB8 RID: 60088
		public float fireDistanceToHeat = 3f;

		// Token: 0x0400EAB9 RID: 60089
		public int drunkImmunitySec = 30;
	}

	// Token: 0x020028D5 RID: 10453
	[Serializable]
	public class BTRGlobalSettings
	{
		// Token: 0x0400EABA RID: 60090
		public string[] LocationsWithBTR = new string[]
		{
			"develop",
			"TarkovStreets"
		};

		// Token: 0x0400EABB RID: 60091
		public int BasePriceTaxi = 10000;

		// Token: 0x0400EABC RID: 60092
		public int AddPriceTaxi = 200;

		// Token: 0x0400EABD RID: 60093
		public int CleanUpPrice = 100000;

		// Token: 0x0400EABE RID: 60094
		public int DeliveryPrice = 1000;

		// Token: 0x0400EABF RID: 60095
		public float ModDeliveryCost = 0.1f;

		// Token: 0x0400EAC0 RID: 60096
		public float BearPriceMod = 1f;

		// Token: 0x0400EAC1 RID: 60097
		public float UsecPriceMod = 1.5f;

		// Token: 0x0400EAC2 RID: 60098
		public float ScavPriceMod = 0.8f;

		// Token: 0x0400EAC3 RID: 60099
		public float CoefficientDiscountCharisma = 0.002f;

		// Token: 0x0400EAC4 RID: 60100
		public int TaxiMinPrice = 4000;

		// Token: 0x0400EAC5 RID: 60101
		public int DeliveryMinPrice = 1000;

		// Token: 0x0400EAC6 RID: 60102
		public int BotCoverMinPrice = 30000;

		// Token: 0x0400EAC7 RID: 60103
		public Dictionary<string, BTRMapPath> MapsConfigs;
	}

	// Token: 0x020028D6 RID: 10454
	[Serializable]
	public class ArtilleryShellingGlobalSettings
	{
		// Token: 0x0400EAC8 RID: 60104
		[JsonProperty("ProjectileExplosionParams")]
		public BackendConfigSettingsClass.ArtilleryProjectileExplosionParams ProjectileExplosionParams;

		// Token: 0x0400EAC9 RID: 60105
		[JsonProperty("ArtilleryMapsConfigs")]
		public Dictionary<string, ArtilleryShellingMapConfiguration> ArtilleryMapsConfigs;

		// Token: 0x0400EACA RID: 60106
		[JsonProperty("MaxCalledShellingCount")]
		public int MaxCalledShellingCount;
	}

	// Token: 0x020028D7 RID: 10455
	[Serializable]
	public class ArtilleryProjectileExplosionParams
	{
		// Token: 0x0400EACB RID: 60107
		public Vector3 Blindness;

		// Token: 0x0400EACC RID: 60108
		public Vector3 Contusion;

		// Token: 0x0400EACD RID: 60109
		public Vector3 ArmorDistanceDistanceDamage;

		// Token: 0x0400EACE RID: 60110
		public float DeadlyDistance;

		// Token: 0x0400EACF RID: 60111
		public float MinExplosionDistance;

		// Token: 0x0400EAD0 RID: 60112
		public float MaxExplosionDistance;

		// Token: 0x0400EAD1 RID: 60113
		public int FragmentsCount;

		// Token: 0x0400EAD2 RID: 60114
		public float Strength;

		// Token: 0x0400EAD3 RID: 60115
		public string FragmentType;

		// Token: 0x0400EAD4 RID: 60116
		public float ArmorDamage;

		// Token: 0x0400EAD5 RID: 60117
		public float StaminaBurnRate;

		// Token: 0x0400EAD6 RID: 60118
		public float PenetrationPower;

		// Token: 0x0400EAD7 RID: 60119
		public float DirectionalDamageAngle;

		// Token: 0x0400EAD8 RID: 60120
		public float DirectionalDamageMultiplier;
	}

	// Token: 0x020028D8 RID: 10456
	[Serializable]
	public class ArtilleryShellingAirDropSettings
	{
		// Token: 0x0400EAD9 RID: 60121
		public bool UseAirDrop;

		// Token: 0x0400EADA RID: 60122
		public int AirDropTime;

		// Token: 0x0400EADB RID: 60123
		public string LootTemplateId;

		// Token: 0x0400EADC RID: 60124
		public Vector3 AirDropPosition;
	}

	// Token: 0x020028D9 RID: 10457
	[Serializable]
	public class TripwiresGlobalSettings
	{
		// Token: 0x0400EADD RID: 60125
		public float ShotSqrDistance = 625f;

		// Token: 0x0400EADE RID: 60126
		public float InteractionSqrDistance = 2f;

		// Token: 0x0400EADF RID: 60127
		public float MaxHeightDifference = 0.2f;

		// Token: 0x0400EAE0 RID: 60128
		public float MinLength = 0.8f;

		// Token: 0x0400EAE1 RID: 60129
		public float MaxLength = 3f;

		// Token: 0x0400EAE2 RID: 60130
		public float MaxPreviewLength = 4f;

		// Token: 0x0400EAE3 RID: 60131
		public double MaxTripwireToPlayerDistance = 8.0;

		// Token: 0x0400EAE4 RID: 60132
		public float CollisionCapsuleRadius = 0.02f;

		// Token: 0x0400EAE5 RID: 60133
		public float CollisionCapsuleCheckCoef = 2f;

		// Token: 0x0400EAE6 RID: 60134
		public double GroundDotProductTolerance = 0.95;

		// Token: 0x0400EAE7 RID: 60135
		public float DefuseTimeSeconds = 10f;

		// Token: 0x0400EAE8 RID: 60136
		public float MultitoolDefuseTimeSeconds = 5f;

		// Token: 0x0400EAE9 RID: 60137
		public int InertSeconds = 300;

		// Token: 0x0400EAEA RID: 60138
		public int DestroyedSeconds = 30;
	}

	// Token: 0x020028DA RID: 10458
	public class GClass1749
	{
		// Token: 0x0400EAEB RID: 60139
		public float ItemRemoveAfterInterruptionTime = 1f;

		// Token: 0x0400EAEC RID: 60140
		public int MaxBackpackInserting = -1;
	}

	// Token: 0x020028DB RID: 10459
	[Serializable]
	public class TradingGlobalSettings
	{
		// Token: 0x0400EAED RID: 60141
		public BackendConfigSettingsClass.BuyoutRestrictions BuyoutRestrictions;

		// Token: 0x0400EAEE RID: 60142
		public Dictionary<string, BackendConfigSettingsClass.TradingGlobalSettings.BuyRestrictionMaxBonusConfig> BuyRestrictionMaxBonus = new Dictionary<string, BackendConfigSettingsClass.TradingGlobalSettings.BuyRestrictionMaxBonusConfig>();

		// Token: 0x02003993 RID: 14739
		[Serializable]
		public class BuyRestrictionMaxBonusConfig
		{
			// Token: 0x040127FF RID: 75775
			public float multiplier;
		}
	}

	// Token: 0x020028DC RID: 10460
	[Serializable]
	public class BuyoutRestrictions
	{
		// Token: 0x0400EAEF RID: 60143
		public float MinFoodDrinkResource;

		// Token: 0x0400EAF0 RID: 60144
		public float MinMedsResource;

		// Token: 0x0400EAF1 RID: 60145
		public float MinDurability;
	}

	// Token: 0x020028DD RID: 10461
	[Serializable]
	public class VaultingGlobalSettings : IVaultingSettings
	{
		// Token: 0x17002F13 RID: 12051
		// (get) Token: 0x06012154 RID: 74068 RVA: 0x0023CA78 File Offset: 0x0023AC78
		// (set) Token: 0x06012155 RID: 74069 RVA: 0x0023CA80 File Offset: 0x0023AC80
		[JsonProperty("IsActive")]
		public bool IsActive { get; set; }

		// Token: 0x17002F14 RID: 12052
		// (get) Token: 0x06012156 RID: 74070 RVA: 0x0023CA89 File Offset: 0x0023AC89
		// (set) Token: 0x06012157 RID: 74071 RVA: 0x0023CA91 File Offset: 0x0023AC91
		[JsonProperty("VaultingInputTime")]
		public float VaultingInputTime { get; set; }

		// Token: 0x17002F15 RID: 12053
		// (get) Token: 0x06012158 RID: 74072 RVA: 0x0023CA9A File Offset: 0x0023AC9A
		public bool IsActive
		{
			get
			{
				return this.IsActive;
			}
		}

		// Token: 0x17002F16 RID: 12054
		// (get) Token: 0x06012159 RID: 74073 RVA: 0x0023CAA2 File Offset: 0x0023ACA2
		public float VaultingInputTime
		{
			get
			{
				return this.VaultingInputTime;
			}
		}

		// Token: 0x17002F17 RID: 12055
		// (get) Token: 0x0601215A RID: 74074 RVA: 0x0023CAAA File Offset: 0x0023ACAA
		public IGridSettings GridSettings
		{
			get
			{
				return this.GridSettings;
			}
		}

		// Token: 0x17002F18 RID: 12056
		// (get) Token: 0x0601215B RID: 74075 RVA: 0x0023CAB2 File Offset: 0x0023ACB2
		public IMovesSettings MovesSettings
		{
			get
			{
				return this.MovesSettings;
			}
		}

		// Token: 0x0400EAF4 RID: 60148
		[JsonProperty("GridSettings")]
		public readonly BackendConfigSettingsClass.GridSettings GridSettings;

		// Token: 0x0400EAF5 RID: 60149
		[JsonProperty("MovesSettings")]
		public readonly BackendConfigSettingsClass.MovesSettings MovesSettings;
	}

	// Token: 0x020028DE RID: 10462
	[Serializable]
	public class GridSettings : IGridSettings
	{
		// Token: 0x17002F19 RID: 12057
		// (get) Token: 0x0601215D RID: 74077 RVA: 0x0023CAC2 File Offset: 0x0023ACC2
		// (set) Token: 0x0601215E RID: 74078 RVA: 0x0023CACA File Offset: 0x0023ACCA
		public float GridSizeX { get; set; }

		// Token: 0x17002F1A RID: 12058
		// (get) Token: 0x0601215F RID: 74079 RVA: 0x0023CAD3 File Offset: 0x0023ACD3
		// (set) Token: 0x06012160 RID: 74080 RVA: 0x0023CADB File Offset: 0x0023ACDB
		public float GridSizeY { get; set; }

		// Token: 0x17002F1B RID: 12059
		// (get) Token: 0x06012161 RID: 74081 RVA: 0x0023CAE4 File Offset: 0x0023ACE4
		// (set) Token: 0x06012162 RID: 74082 RVA: 0x0023CAEC File Offset: 0x0023ACEC
		public float GridSizeZ { get; set; }

		// Token: 0x17002F1C RID: 12060
		// (get) Token: 0x06012163 RID: 74083 RVA: 0x0023CAF5 File Offset: 0x0023ACF5
		// (set) Token: 0x06012164 RID: 74084 RVA: 0x0023CAFD File Offset: 0x0023ACFD
		public float SteppingLengthX { get; set; }

		// Token: 0x17002F1D RID: 12061
		// (get) Token: 0x06012165 RID: 74085 RVA: 0x0023CB06 File Offset: 0x0023AD06
		// (set) Token: 0x06012166 RID: 74086 RVA: 0x0023CB0E File Offset: 0x0023AD0E
		public float SteppingLengthY { get; set; }

		// Token: 0x17002F1E RID: 12062
		// (get) Token: 0x06012167 RID: 74087 RVA: 0x0023CB17 File Offset: 0x0023AD17
		// (set) Token: 0x06012168 RID: 74088 RVA: 0x0023CB1F File Offset: 0x0023AD1F
		public float SteppingLengthZ { get; set; }

		// Token: 0x17002F1F RID: 12063
		// (get) Token: 0x06012169 RID: 74089 RVA: 0x0023CB28 File Offset: 0x0023AD28
		// (set) Token: 0x0601216A RID: 74090 RVA: 0x0023CB30 File Offset: 0x0023AD30
		public float GridOffsetX { get; set; }

		// Token: 0x17002F20 RID: 12064
		// (get) Token: 0x0601216B RID: 74091 RVA: 0x0023CB39 File Offset: 0x0023AD39
		// (set) Token: 0x0601216C RID: 74092 RVA: 0x0023CB41 File Offset: 0x0023AD41
		public float GridOffsetY { get; set; }

		// Token: 0x17002F21 RID: 12065
		// (get) Token: 0x0601216D RID: 74093 RVA: 0x0023CB4A File Offset: 0x0023AD4A
		// (set) Token: 0x0601216E RID: 74094 RVA: 0x0023CB52 File Offset: 0x0023AD52
		public float GridOffsetZ { get; set; }

		// Token: 0x17002F22 RID: 12066
		// (get) Token: 0x0601216F RID: 74095 RVA: 0x0023CB5B File Offset: 0x0023AD5B
		// (set) Token: 0x06012170 RID: 74096 RVA: 0x0023CB63 File Offset: 0x0023AD63
		public float OffsetFactor { get; set; }
	}

	// Token: 0x020028DF RID: 10463
	[Serializable]
	public class MovesSettings : IMovesSettings
	{
		// Token: 0x17002F23 RID: 12067
		// (get) Token: 0x06012172 RID: 74098 RVA: 0x0023CB74 File Offset: 0x0023AD74
		public IVaultSettings VaultSettings
		{
			get
			{
				return this.VaultSettings;
			}
		}

		// Token: 0x17002F24 RID: 12068
		// (get) Token: 0x06012173 RID: 74099 RVA: 0x0023CB7C File Offset: 0x0023AD7C
		public IClimbSettings ClimbSettings
		{
			get
			{
				return this.ClimbSettings;
			}
		}

		// Token: 0x0400EB00 RID: 60160
		[JsonProperty("VaultSettings")]
		public readonly BackendConfigSettingsClass.VaultSettings VaultSettings;

		// Token: 0x0400EB01 RID: 60161
		[JsonProperty("ClimbSettings")]
		public readonly BackendConfigSettingsClass.ClimbSettings ClimbSettings;
	}

	// Token: 0x020028E0 RID: 10464
	[Serializable]
	public class VaultSettings : IVaultSettings, IBaseMoveSettings
	{
		// Token: 0x17002F25 RID: 12069
		// (get) Token: 0x06012175 RID: 74101 RVA: 0x0023CB8C File Offset: 0x0023AD8C
		public bool IsActive
		{
			get
			{
				return this.IsActive;
			}
		}

		// Token: 0x17002F26 RID: 12070
		// (get) Token: 0x06012176 RID: 74102 RVA: 0x0023CB94 File Offset: 0x0023AD94
		public float MaxWithoutHandHeight
		{
			get
			{
				return this.MaxWithoutHandHeight;
			}
		}

		// Token: 0x17002F27 RID: 12071
		// (get) Token: 0x06012177 RID: 74103 RVA: 0x0023CB9C File Offset: 0x0023AD9C
		public IMoveRestrictions MoveRestrictions
		{
			get
			{
				return this.MoveRestrictions;
			}
		}

		// Token: 0x17002F28 RID: 12072
		// (get) Token: 0x06012178 RID: 74104 RVA: 0x0023CBA4 File Offset: 0x0023ADA4
		public IAutoMoveRestrictions AutoMoveRestrictions
		{
			get
			{
				return this.AutoMoveRestrictions;
			}
		}

		// Token: 0x0400EB02 RID: 60162
		[JsonProperty("IsActive")]
		public readonly bool IsActive;

		// Token: 0x0400EB03 RID: 60163
		[JsonProperty("MaxWithoutHandHeight")]
		public readonly float MaxWithoutHandHeight;

		// Token: 0x0400EB04 RID: 60164
		[JsonProperty("SpeedRange")]
		public readonly Vector2 SpeedRange;

		// Token: 0x0400EB05 RID: 60165
		[JsonProperty("MoveRestrictions")]
		public readonly BackendConfigSettingsClass.MoveRestrictions MoveRestrictions;

		// Token: 0x0400EB06 RID: 60166
		[JsonProperty("AutoMoveRestrictions")]
		public readonly BackendConfigSettingsClass.AutoMoveRestrictions AutoMoveRestrictions;
	}

	// Token: 0x020028E1 RID: 10465
	[Serializable]
	public class ClimbSettings : IClimbSettings, IBaseMoveSettings
	{
		// Token: 0x17002F29 RID: 12073
		// (get) Token: 0x0601217A RID: 74106 RVA: 0x0023CBB4 File Offset: 0x0023ADB4
		public bool IsActive
		{
			get
			{
				return this.IsActive;
			}
		}

		// Token: 0x17002F2A RID: 12074
		// (get) Token: 0x0601217B RID: 74107 RVA: 0x0023CBBC File Offset: 0x0023ADBC
		public float MaxWithoutHandHeight
		{
			get
			{
				return this.MaxWithoutHandHeight;
			}
		}

		// Token: 0x17002F2B RID: 12075
		// (get) Token: 0x0601217C RID: 74108 RVA: 0x0023CBC4 File Offset: 0x0023ADC4
		public float MaxOneHandHeight
		{
			get
			{
				return this.MaxOneHandHeight;
			}
		}

		// Token: 0x17002F2C RID: 12076
		// (get) Token: 0x0601217D RID: 74109 RVA: 0x0023CBCC File Offset: 0x0023ADCC
		public IMoveRestrictions MoveRestrictions
		{
			get
			{
				return this.MoveRestrictions;
			}
		}

		// Token: 0x17002F2D RID: 12077
		// (get) Token: 0x0601217E RID: 74110 RVA: 0x0023CBD4 File Offset: 0x0023ADD4
		public IAutoMoveRestrictions AutoMoveRestrictions
		{
			get
			{
				return this.AutoMoveRestrictions;
			}
		}

		// Token: 0x0400EB07 RID: 60167
		[JsonProperty("IsActive")]
		public readonly bool IsActive;

		// Token: 0x0400EB08 RID: 60168
		[JsonProperty("MaxWithoutHandHeight")]
		public readonly float MaxWithoutHandHeight;

		// Token: 0x0400EB09 RID: 60169
		[JsonProperty("MaxOneHandHeight")]
		public readonly float MaxOneHandHeight;

		// Token: 0x0400EB0A RID: 60170
		[JsonProperty("SpeedRange")]
		public readonly Vector2 SpeedRange;

		// Token: 0x0400EB0B RID: 60171
		[JsonProperty("MoveRestrictions")]
		public BackendConfigSettingsClass.MoveRestrictions MoveRestrictions;

		// Token: 0x0400EB0C RID: 60172
		[JsonProperty("AutoMoveRestrictions")]
		public BackendConfigSettingsClass.AutoMoveRestrictions AutoMoveRestrictions;
	}

	// Token: 0x020028E2 RID: 10466
	[Serializable]
	public class MoveRestrictions : IMoveRestrictions, IVaultingRestrictions
	{
		// Token: 0x17002F2E RID: 12078
		// (get) Token: 0x06012180 RID: 74112 RVA: 0x0023CBE4 File Offset: 0x0023ADE4
		public bool IsActive
		{
			get
			{
				return this.IsActive;
			}
		}

		// Token: 0x17002F2F RID: 12079
		// (get) Token: 0x06012181 RID: 74113 RVA: 0x0023CBEC File Offset: 0x0023ADEC
		public float MinDistantToInteract
		{
			get
			{
				return this.MinDistantToInteract;
			}
		}

		// Token: 0x17002F30 RID: 12080
		// (get) Token: 0x06012182 RID: 74114 RVA: 0x0023CBF4 File Offset: 0x0023ADF4
		public float MinHeight
		{
			get
			{
				return this.MinHeight;
			}
		}

		// Token: 0x17002F31 RID: 12081
		// (get) Token: 0x06012183 RID: 74115 RVA: 0x0023CBFC File Offset: 0x0023ADFC
		public float MaxHeight
		{
			get
			{
				return this.MaxHeight;
			}
		}

		// Token: 0x17002F32 RID: 12082
		// (get) Token: 0x06012184 RID: 74116 RVA: 0x0023CC04 File Offset: 0x0023AE04
		public float MinLength
		{
			get
			{
				return this.MinLength;
			}
		}

		// Token: 0x17002F33 RID: 12083
		// (get) Token: 0x06012185 RID: 74117 RVA: 0x0023CC0C File Offset: 0x0023AE0C
		public float MaxLength
		{
			get
			{
				return this.MaxLength;
			}
		}

		// Token: 0x0400EB0D RID: 60173
		public bool IsActive;

		// Token: 0x0400EB0E RID: 60174
		public float MinDistantToInteract;

		// Token: 0x0400EB0F RID: 60175
		public float MinHeight;

		// Token: 0x0400EB10 RID: 60176
		public float MaxHeight;

		// Token: 0x0400EB11 RID: 60177
		public float MinLength;

		// Token: 0x0400EB12 RID: 60178
		public float MaxLength;
	}

	// Token: 0x020028E3 RID: 10467
	[Serializable]
	public class AutoMoveRestrictions : IAutoMoveRestrictions, IVaultingRestrictions
	{
		// Token: 0x17002F34 RID: 12084
		// (get) Token: 0x06012187 RID: 74119 RVA: 0x0023CC1C File Offset: 0x0023AE1C
		public bool IsActive
		{
			get
			{
				return this.IsActive;
			}
		}

		// Token: 0x17002F35 RID: 12085
		// (get) Token: 0x06012188 RID: 74120 RVA: 0x0023CC24 File Offset: 0x0023AE24
		public float MinDistantToInteract
		{
			get
			{
				return this.MinDistantToInteract;
			}
		}

		// Token: 0x17002F36 RID: 12086
		// (get) Token: 0x06012189 RID: 74121 RVA: 0x0023CC2C File Offset: 0x0023AE2C
		public float MinHeight
		{
			get
			{
				return this.MinHeight;
			}
		}

		// Token: 0x17002F37 RID: 12087
		// (get) Token: 0x0601218A RID: 74122 RVA: 0x0023CC34 File Offset: 0x0023AE34
		public float MaxHeight
		{
			get
			{
				return this.MaxHeight;
			}
		}

		// Token: 0x17002F38 RID: 12088
		// (get) Token: 0x0601218B RID: 74123 RVA: 0x0023CC3C File Offset: 0x0023AE3C
		public float MinLength
		{
			get
			{
				return this.MinLength;
			}
		}

		// Token: 0x17002F39 RID: 12089
		// (get) Token: 0x0601218C RID: 74124 RVA: 0x0023CC44 File Offset: 0x0023AE44
		public float MaxLength
		{
			get
			{
				return this.MaxLength;
			}
		}

		// Token: 0x0400EB13 RID: 60179
		public bool IsActive;

		// Token: 0x0400EB14 RID: 60180
		public float MinDistantToInteract;

		// Token: 0x0400EB15 RID: 60181
		public float MinHeight;

		// Token: 0x0400EB16 RID: 60182
		public float MaxHeight;

		// Token: 0x0400EB17 RID: 60183
		public float MinLength;

		// Token: 0x0400EB18 RID: 60184
		public float MaxLength;
	}

	// Token: 0x020028E4 RID: 10468
	public class GClass1750
	{
		// Token: 0x0400EB19 RID: 60185
		public float WeaponPistolFastSwitchMaxSpeedMult = 2f;

		// Token: 0x0400EB1A RID: 60186
		public float WeaponPistolFastSwitchMinSpeedMult = 1.5f;

		// Token: 0x0400EB1B RID: 60187
		public float WeaponFastSwitchMaxSpeedMult = 2f;

		// Token: 0x0400EB1C RID: 60188
		public float WeaponFastSwitchMinSpeedMult = 1.5f;

		// Token: 0x0400EB1D RID: 60189
		public float HandShakeMaxDuration = 10f;

		// Token: 0x0400EB1E RID: 60190
		public float HandShakeTremorIntensity = 3f;

		// Token: 0x0400EB1F RID: 60191
		public float HandShakeCurveFrequency = 1f;

		// Token: 0x0400EB20 RID: 60192
		public float HandShakeCurveIntensity = 1f;
	}

	// Token: 0x020028E5 RID: 10469
	public class GClass1751
	{
		// Token: 0x0400EB21 RID: 60193
		public int WeaponStandMaxItemsCount;

		// Token: 0x0400EB22 RID: 60194
		public int PlaceOfFameMaxItemsCount;
	}

	// Token: 0x020028E6 RID: 10470
	public class GClass1752
	{
		// Token: 0x0400EB23 RID: 60195
		public float PenetrationLevel;

		// Token: 0x0400EB24 RID: 60196
		public float PenetrationChance;

		// Token: 0x0400EB25 RID: 60197
		public float PenetrationDamageMod;
	}

	// Token: 0x020028E7 RID: 10471
	public class GClass1753
	{
		// Token: 0x0400EB26 RID: 60198
		[JsonProperty("PointDetectionSettings")]
		public MountingPointDetectionSettings PointDetectionSettings = new MountingPointDetectionSettings();

		// Token: 0x0400EB27 RID: 60199
		[JsonProperty("MovementSettings")]
		public MountingMovementSettings MovementSettings = new MountingMovementSettings();
	}

	// Token: 0x020028E8 RID: 10472
	[Serializable]
	public class SeasonActivity
	{
		// Token: 0x0400EB28 RID: 60200
		[JsonProperty("InfectionHalloween")]
		public BackendConfigSettingsClass.SeasonActivity.InfectionHalloween InfectionHalloweenConfig;

		// Token: 0x02003994 RID: 14740
		[Serializable]
		public class InfectionHalloween
		{
			// Token: 0x17003534 RID: 13620
			// (get) Token: 0x06015AE2 RID: 88802 RVA: 0x002640B5 File Offset: 0x002622B5
			// (set) Token: 0x06015AE3 RID: 88803 RVA: 0x002640BD File Offset: 0x002622BD
			[JsonIgnore]
			public IReadOnlyDictionary<string, int> LocationInfection { get; set; }

			// Token: 0x06015AE4 RID: 88804 RVA: 0x002640C6 File Offset: 0x002622C6
			public void Init(Dictionary<string, int> locationInfection)
			{
				this.LocationInfection = locationInfection;
			}

			// Token: 0x04012800 RID: 75776
			public bool DisplayUIEnabled;

			// Token: 0x04012801 RID: 75777
			public bool Enabled;

			// Token: 0x04012802 RID: 75778
			public float ZombieBleedMul;

			// Token: 0x04012803 RID: 75779
			[JsonIgnore]
			public int RedThreatValue = 50;
		}
	}

	// Token: 0x020028E9 RID: 10473
	public class GClass1754
	{
		// Token: 0x0400EB29 RID: 60201
		public float SkillPointsPerAreaUpgrade;

		// Token: 0x0400EB2A RID: 60202
		public float SkillPointsPerCraft;

		// Token: 0x0400EB2B RID: 60203
		public double SkillBoostPercent;

		// Token: 0x0400EB2C RID: 60204
		public float ConsumptionReductionPerLevel;

		// Token: 0x0400EB2D RID: 60205
		public Dictionary<EAreaType, BackendConfigSettingsClass.GClass1754.GClass1755> SkillPointsRate;

		// Token: 0x0400EB2E RID: 60206
		public Dictionary<EAreaType, BackendConfigSettingsClass.GClass1754.GClass1756> EliteSlots;

		// Token: 0x02003995 RID: 14741
		public class GClass1755
		{
			// Token: 0x17003535 RID: 13621
			// (get) Token: 0x06015AE6 RID: 88806 RVA: 0x002640DF File Offset: 0x002622DF
			public float PointsPerResource
			{
				get
				{
					return this.PointsGained / this.ResourceSpent;
				}
			}

			// Token: 0x04012805 RID: 75781
			public float ResourceSpent;

			// Token: 0x04012806 RID: 75782
			public float PointsGained;
		}

		// Token: 0x02003996 RID: 14742
		public class GClass1756
		{
			// Token: 0x04012807 RID: 75783
			public int Slots;

			// Token: 0x04012808 RID: 75784
			public int Container;
		}
	}

	// Token: 0x020028EA RID: 10474
	public class GClass1757
	{
		// Token: 0x17002F3A RID: 12090
		// (get) Token: 0x06012194 RID: 74132 RVA: 0x0023CC92 File Offset: 0x0023AE92
		public float PointsPerOriginalCraft
		{
			get
			{
				return this.PointsPerUniqueCraftCycle / this.UniqueCraftsPerCycle;
			}
		}

		// Token: 0x17002F3B RID: 12091
		// (get) Token: 0x06012195 RID: 74133 RVA: 0x0023CCA1 File Offset: 0x0023AEA1
		public float CraftingCycleSeconds
		{
			get
			{
				return this.CraftingCycleHours * 60f * 60f;
			}
		}

		// Token: 0x17002F3C RID: 12092
		// (get) Token: 0x06012196 RID: 74134 RVA: 0x0023CCB5 File Offset: 0x0023AEB5
		public float PointsPerSecond
		{
			get
			{
				return this.PointsPerCraftingCycle / this.CraftingCycleSeconds;
			}
		}

		// Token: 0x0400EB2F RID: 60207
		public float PointsPerCraftingCycle;

		// Token: 0x0400EB30 RID: 60208
		public float CraftingCycleHours;

		// Token: 0x0400EB31 RID: 60209
		public float PointsPerUniqueCraftCycle;

		// Token: 0x0400EB32 RID: 60210
		public float UniqueCraftsPerCycle;

		// Token: 0x0400EB33 RID: 60211
		public float CraftTimeReductionPerLevel;

		// Token: 0x0400EB34 RID: 60212
		public float ProductionTimeReductionPerLevel;

		// Token: 0x0400EB35 RID: 60213
		public float EliteExtraProductions;

		// Token: 0x0400EB36 RID: 60214
		[JsonProperty("CraftingPointsToInteligence")]
		public float CraftingPointsToIntelligence;
	}

	// Token: 0x020028EB RID: 10475
	public class GClass1758
	{
		// Token: 0x0400EB37 RID: 60215
		public float HydrationRecoveryRate;

		// Token: 0x0400EB38 RID: 60216
		public float EnergyRecoveryRate;

		// Token: 0x0400EB39 RID: 60217
		public float IncreasePositiveEffectDurationRate;

		// Token: 0x0400EB3A RID: 60218
		public float DecreaseNegativeEffectDurationRate;

		// Token: 0x0400EB3B RID: 60219
		public float DecreasePoisonDurationRate;
	}

	// Token: 0x020028EC RID: 10476
	public class GClass1759
	{
		// Token: 0x0400EB3C RID: 60220
		public float ImmunityMiscEffects;

		// Token: 0x0400EB3D RID: 60221
		public float ImmunityPoisonBuff;

		// Token: 0x0400EB3E RID: 60222
		public float ImmunityPainKiller;

		// Token: 0x0400EB3F RID: 60223
		public float HealthNegativeEffect;

		// Token: 0x0400EB40 RID: 60224
		public float StimulatorNegativeBuff;
	}

	// Token: 0x020028ED RID: 10477
	public class GClass1760
	{
		// Token: 0x0400EB41 RID: 60225
		public float MovementAction;

		// Token: 0x0400EB42 RID: 60226
		public float SprintAction;

		// Token: 0x0400EB43 RID: 60227
		public float GainPerFatigueStack;
	}

	// Token: 0x020028EE RID: 10478
	public class GClass1761
	{
		// Token: 0x0400EB44 RID: 60228
		public float SprintActionMin;

		// Token: 0x0400EB45 RID: 60229
		public float SprintActionMax;

		// Token: 0x0400EB46 RID: 60230
		public float MovementActionMin;

		// Token: 0x0400EB47 RID: 60231
		public float MovementActionMax;

		// Token: 0x0400EB48 RID: 60232
		public float PushUpMin;

		// Token: 0x0400EB49 RID: 60233
		public float PushUpMax;

		// Token: 0x0400EB4A RID: 60234
		public float FistfightAction;

		// Token: 0x0400EB4B RID: 60235
		public float ThrowAction;
	}

	// Token: 0x020028EF RID: 10479
	public class GClass1762
	{
		// Token: 0x0400EB4C RID: 60236
		public float DamageTakenAction;

		// Token: 0x0400EB4D RID: 60237
		public float HealthNegativeEffect;
	}

	// Token: 0x020028F0 RID: 10480
	public class GClass1763
	{
		// Token: 0x0400EB4E RID: 60238
		public float SkillProgress;
	}

	// Token: 0x020028F1 RID: 10481
	public class GClass1764
	{
		// Token: 0x0400EB4F RID: 60239
		public float HealthNegativeEffect;

		// Token: 0x0400EB50 RID: 60240
		public float LowHPDuration;
	}

	// Token: 0x020028F2 RID: 10482
	public class GClass1765
	{
		// Token: 0x0400EB51 RID: 60241
		public float ThrowAction;
	}

	// Token: 0x020028F3 RID: 10483
	public class GClass1766
	{
		// Token: 0x0400EB52 RID: 60242
		public float RecoilAction;

		// Token: 0x0400EB53 RID: 60243
		public float RecoilBonusPerLevel = 0.004f;
	}

	// Token: 0x020028F4 RID: 10484
	public class GClass1767
	{
		// Token: 0x0400EB54 RID: 60244
		public float WeaponReloadAction;

		// Token: 0x0400EB55 RID: 60245
		public float WeaponShotAction;

		// Token: 0x0400EB56 RID: 60246
		public float WeaponFixAction;

		// Token: 0x0400EB57 RID: 60247
		public float WeaponChamberAction;
	}

	// Token: 0x020028F5 RID: 10485
	public class GClass1768
	{
		// Token: 0x0400EB58 RID: 60248
		public float WeaponReloadAction;

		// Token: 0x0400EB59 RID: 60249
		public float WeaponShotAction;

		// Token: 0x0400EB5A RID: 60250
		public float WeaponFixAction;

		// Token: 0x0400EB5B RID: 60251
		public float WeaponChamberAction;
	}

	// Token: 0x020028F6 RID: 10486
	public class GClass1769
	{
		// Token: 0x0400EB5C RID: 60252
		public float WeaponReloadAction;

		// Token: 0x0400EB5D RID: 60253
		public float WeaponShotAction;

		// Token: 0x0400EB5E RID: 60254
		public float WeaponFixAction;

		// Token: 0x0400EB5F RID: 60255
		public float WeaponChamberAction;
	}

	// Token: 0x020028F7 RID: 10487
	public class GClass1770
	{
		// Token: 0x0400EB60 RID: 60256
		public float WeaponReloadAction;

		// Token: 0x0400EB61 RID: 60257
		public float WeaponShotAction;

		// Token: 0x0400EB62 RID: 60258
		public float WeaponFixAction;

		// Token: 0x0400EB63 RID: 60259
		public float WeaponChamberAction;
	}

	// Token: 0x020028F8 RID: 10488
	public class GClass1771
	{
		// Token: 0x0400EB64 RID: 60260
		public float WeaponReloadAction;

		// Token: 0x0400EB65 RID: 60261
		public float WeaponShotAction;

		// Token: 0x0400EB66 RID: 60262
		public float WeaponFixAction;

		// Token: 0x0400EB67 RID: 60263
		public float WeaponChamberAction;
	}

	// Token: 0x020028F9 RID: 10489
	public class GClass1772
	{
		// Token: 0x0400EB68 RID: 60264
		public float WeaponReloadAction;

		// Token: 0x0400EB69 RID: 60265
		public float WeaponShotAction;

		// Token: 0x0400EB6A RID: 60266
		public float WeaponFixAction;

		// Token: 0x0400EB6B RID: 60267
		public float WeaponChamberAction;
	}

	// Token: 0x020028FA RID: 10490
	public class GClass1773
	{
		// Token: 0x0400EB6C RID: 60268
		public float MovementAction;
	}

	// Token: 0x020028FB RID: 10491
	public class GClass1774
	{
		// Token: 0x0400EB6D RID: 60269
		public float SearchAction;

		// Token: 0x0400EB6E RID: 60270
		public float FindAction;
	}

	// Token: 0x020028FC RID: 10492
	public class GClass1775
	{
		// Token: 0x0400EB6F RID: 60271
		public float RaidLoadedAmmoAction;

		// Token: 0x0400EB70 RID: 60272
		public float RaidUnloadedAmmoAction;

		// Token: 0x0400EB71 RID: 60273
		public float MagazineCheckAction;
	}

	// Token: 0x020028FD RID: 10493
	public class GClass1776
	{
		// Token: 0x0400EB72 RID: 60274
		public float OnlineAction;

		// Token: 0x0400EB73 RID: 60275
		public float UniqueLoot;
	}

	// Token: 0x020028FE RID: 10494
	public class GClass1777
	{
		// Token: 0x0400EB74 RID: 60276
		public float ExamineAction;

		// Token: 0x0400EB75 RID: 60277
		public float SkillProgress;

		// Token: 0x0400EB76 RID: 60278
		public float RepairAction;

		// Token: 0x0400EB77 RID: 60279
		[JsonProperty("WearAmountReducePerLevel")]
		public float WearAmountReducePerLevel = 1f;

		// Token: 0x0400EB78 RID: 60280
		[JsonProperty("RepairPointsCostReduction")]
		public float RepairPointsCostReduction = 1f;
	}

	// Token: 0x020028FF RID: 10495
	public class GClass1778
	{
		// Token: 0x0400EB79 RID: 60281
		public float ExamineWithInstruction;

		// Token: 0x0400EB7A RID: 60282
		public float FindActionTrue;

		// Token: 0x0400EB7B RID: 60283
		public float FindActionFalse;
	}

	// Token: 0x02002900 RID: 10496
	public class GClass1779
	{
		// Token: 0x0400EB7C RID: 60284
		public float SkillProgressInt = 0.5f;

		// Token: 0x0400EB7D RID: 60285
		public float SkillProgressAtn = 0.5f;

		// Token: 0x0400EB7E RID: 60286
		public float SkillProgressPer = 0.5f;

		// Token: 0x0400EB7F RID: 60287
		public BackendConfigSettingsClass.GClass1779.GClass1780 BonusSettings;

		// Token: 0x02003997 RID: 14743
		public class GClass1780
		{
			// Token: 0x04012809 RID: 75785
			public BackendConfigSettingsClass.GClass1779.GClass1781 LevelBonusSettings;

			// Token: 0x0401280A RID: 75786
			public BackendConfigSettingsClass.GClass1779.GClass1782 EliteBonusSettings;
		}

		// Token: 0x02003998 RID: 14744
		public class GClass1781
		{
			// Token: 0x0401280B RID: 75787
			public float RepeatableQuestChangeDiscount = 0.05f;

			// Token: 0x0401280C RID: 75788
			public float HealthRestoreDiscount = 0.05f;

			// Token: 0x0401280D RID: 75789
			public float HealthRestoreTraderDiscount = 0.05f;

			// Token: 0x0401280E RID: 75790
			public float InsuranceDiscount = 0.05f;

			// Token: 0x0401280F RID: 75791
			public float InsuranceTraderDiscount = 0.05f;

			// Token: 0x04012810 RID: 75792
			public float PaidExitDiscount = 0.05f;
		}

		// Token: 0x02003999 RID: 14745
		public class GClass1782
		{
			// Token: 0x04012811 RID: 75793
			public float ScavCaseDiscount = 0.1f;

			// Token: 0x04012812 RID: 75794
			public float FenceStandingLossDiscount = 0.5f;

			// Token: 0x04012813 RID: 75795
			public int RepeatableQuestExtraCount = 1;
		}
	}

	// Token: 0x02002901 RID: 10497
	public class GClass1783
	{
		// Token: 0x0400EB80 RID: 60288
		public float AnySkillUp;

		// Token: 0x0400EB81 RID: 60289
		public float SkillProgress;
	}

	// Token: 0x02002902 RID: 10498
	public class GClass1784
	{
		// Token: 0x0400EB82 RID: 60290
		public float SurgeryAction;

		// Token: 0x0400EB83 RID: 60291
		public float SkillProgress;
	}

	// Token: 0x02002903 RID: 10499
	public class GClass1785
	{
		// Token: 0x0400EB84 RID: 60292
		public float WeaponShotAction;
	}

	// Token: 0x02002904 RID: 10500
	public class GClass1786
	{
		// Token: 0x0400EB85 RID: 60293
		public float CommonBuffMinChanceValue = 1f;

		// Token: 0x0400EB86 RID: 60294
		public float CommonBuffChanceLevelBonus;

		// Token: 0x0400EB87 RID: 60295
		public float RareBuffChanceCoff;

		// Token: 0x0400EB88 RID: 60296
		public float ReceivedDurabilityMaxPercent = 0.01f;
	}

	// Token: 0x02002905 RID: 10501
	public class GClass1787
	{
		// Token: 0x0400EB89 RID: 60297
		public float SkillPointsPerRepair;

		// Token: 0x0400EB8A RID: 60298
		[JsonProperty("WearAmountRepairGunsReducePerLevel")]
		public float WearAmountRepairGunsReducePerLevel;

		// Token: 0x0400EB8B RID: 60299
		[JsonProperty("DurLossReducePerLevel")]
		public float DurabilityLossReducePerLevel;

		// Token: 0x0400EB8C RID: 60300
		public BackendConfigSettingsClass.GClass1786 BuffSettings;
	}

	// Token: 0x02002906 RID: 10502
	public class GClass1788
	{
		// Token: 0x0400EB8D RID: 60301
		public float MalfRepairSpeedBonusPerLevel;

		// Token: 0x0400EB8E RID: 60302
		public float SkillPointsPerMalfFix;

		// Token: 0x0400EB8F RID: 60303
		public float EliteDurabilityChanceReduceMult;

		// Token: 0x0400EB90 RID: 60304
		public float EliteAmmoChanceReduceMult;

		// Token: 0x0400EB91 RID: 60305
		public float EliteMagChanceReduceMult;
	}

	// Token: 0x02002907 RID: 10503
	public class GClass1789
	{
		// Token: 0x0400EB92 RID: 60306
		public float WearAmountRepairLVestsReducePerLevel = 0.005f;

		// Token: 0x0400EB93 RID: 60307
		public float WearChanceRepairLVestsReduceEliteLevel = 0.5f;

		// Token: 0x0400EB94 RID: 60308
		public float MoveSpeedPenaltyReductionLVestsReducePerLevel = 0.006f;

		// Token: 0x0400EB95 RID: 60309
		public float MeleeDamageLVestsReducePerLevel = 0.006f;

		// Token: 0x0400EB96 RID: 60310
		public BackendConfigSettingsClass.GClass1786 BuffSettings;
	}

	// Token: 0x02002908 RID: 10504
	public class GClass1790
	{
		// Token: 0x0400EB97 RID: 60311
		public float WearAmountRepairHVestsReducePerLevel = 0.005f;

		// Token: 0x0400EB98 RID: 60312
		public float WearChanceRepairHVestsReduceEliteLevel = 0.5f;

		// Token: 0x0400EB99 RID: 60313
		public float MoveSpeedPenaltyReductionHVestsReducePerLevel = 0.005f;

		// Token: 0x0400EB9A RID: 60314
		public float BluntThroughputDamageHVestsReducePerLevel = 0.004f;

		// Token: 0x0400EB9B RID: 60315
		public float RicochetChanceHVestsEliteLevel = 0.05f;

		// Token: 0x0400EB9C RID: 60316
		public float RicochetChanceHVestsMaxDurabilityThreshold = 0.2f;

		// Token: 0x0400EB9D RID: 60317
		public float RicochetChanceHVestsCurrentDurabilityThreshold = 0.5f;

		// Token: 0x0400EB9E RID: 60318
		public BackendConfigSettingsClass.GClass1786 BuffSettings;
	}

	// Token: 0x02002909 RID: 10505
	public class GlobalSkillsSettings
	{
		// Token: 0x0400EB9F RID: 60319
		public float SkillProgressRate;

		// Token: 0x0400EBA0 RID: 60320
		public float WeaponSkillProgressRate;

		// Token: 0x0400EBA1 RID: 60321
		public float WeaponSkillRecoilBonusPerLevel = 0.004f;

		// Token: 0x0400EBA2 RID: 60322
		public float MountingErgonomicsBonusPerLevel = 0.2f;

		// Token: 0x0400EBA3 RID: 60323
		public float BipodErgonomicsBonusPerLevel = 0.5f;

		// Token: 0x0400EBA4 RID: 60324
		public BackendConfigSettingsClass.GClass1754 HideoutManagement;

		// Token: 0x0400EBA5 RID: 60325
		public BackendConfigSettingsClass.GClass1757 Crafting;

		// Token: 0x0400EBA6 RID: 60326
		public BackendConfigSettingsClass.GClass1758 Metabolism;

		// Token: 0x0400EBA7 RID: 60327
		public BackendConfigSettingsClass.GClass1759 Immunity;

		// Token: 0x0400EBA8 RID: 60328
		public BackendConfigSettingsClass.GClass1760 Endurance;

		// Token: 0x0400EBA9 RID: 60329
		public BackendConfigSettingsClass.GClass1761 Strength;

		// Token: 0x0400EBAA RID: 60330
		public BackendConfigSettingsClass.GClass1762 Vitality;

		// Token: 0x0400EBAB RID: 60331
		public BackendConfigSettingsClass.GClass1763 Health;

		// Token: 0x0400EBAC RID: 60332
		public BackendConfigSettingsClass.GClass1764 StressResistance;

		// Token: 0x0400EBAD RID: 60333
		public BackendConfigSettingsClass.GClass1765 Throwing;

		// Token: 0x0400EBAE RID: 60334
		public BackendConfigSettingsClass.GClass1766 RecoilControl;

		// Token: 0x0400EBAF RID: 60335
		public BackendConfigSettingsClass.GClass1768 Pistol;

		// Token: 0x0400EBB0 RID: 60336
		public BackendConfigSettingsClass.GClass1769 Assault;

		// Token: 0x0400EBB1 RID: 60337
		public BackendConfigSettingsClass.GClass1770 Shotgun;

		// Token: 0x0400EBB2 RID: 60338
		public BackendConfigSettingsClass.GClass1771 Sniper;

		// Token: 0x0400EBB3 RID: 60339
		public BackendConfigSettingsClass.GClass1772 DMR;

		// Token: 0x0400EBB4 RID: 60340
		public BackendConfigSettingsClass.GClass1773 CovertMovement;

		// Token: 0x0400EBB5 RID: 60341
		public BackendConfigSettingsClass.GClass1774 Search;

		// Token: 0x0400EBB6 RID: 60342
		public BackendConfigSettingsClass.GClass1775 MagDrills;

		// Token: 0x0400EBB7 RID: 60343
		public BackendConfigSettingsClass.GClass1776 Perception;

		// Token: 0x0400EBB8 RID: 60344
		public BackendConfigSettingsClass.GClass1777 Intellect;

		// Token: 0x0400EBB9 RID: 60345
		public BackendConfigSettingsClass.GClass1778 Attention;

		// Token: 0x0400EBBA RID: 60346
		public BackendConfigSettingsClass.GClass1779 Charisma;

		// Token: 0x0400EBBB RID: 60347
		public BackendConfigSettingsClass.GClass1783 Memory;

		// Token: 0x0400EBBC RID: 60348
		public BackendConfigSettingsClass.GClass1784 Surgery;

		// Token: 0x0400EBBD RID: 60349
		public BackendConfigSettingsClass.GClass1785 AimDrills;

		// Token: 0x0400EBBE RID: 60350
		public BackendConfigSettingsClass.GClass1787 WeaponTreatment;

		// Token: 0x0400EBBF RID: 60351
		public BackendConfigSettingsClass.GClass1788 TroubleShooting;

		// Token: 0x0400EBC0 RID: 60352
		public BackendConfigSettingsClass.GClass1767 Revolver;

		// Token: 0x0400EBC1 RID: 60353
		public BackendConfigSettingsClass.GClass1789 LightVests;

		// Token: 0x0400EBC2 RID: 60354
		public BackendConfigSettingsClass.GClass1790 HeavyVests;
	}
}
