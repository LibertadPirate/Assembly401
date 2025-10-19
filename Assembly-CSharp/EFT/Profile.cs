using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using Comfort.Common;
using EFT.Counters;
using EFT.HealthSystem;
using EFT.InventoryLogic;
using EFT.Quests;
using Newtonsoft.Json;
using UnityEngine;

namespace EFT
{
	// Token: 0x02001196 RID: 4502
	public class Profile : GInterface214, IInventoryProfileInfo
	{
		// Token: 0x06008DCE RID: 36302 RVA: 0x004A3324 File Offset: 0x004A1524
		public Profile(CompleteProfileDescriptorClass descriptor)
		{
			this.Id = descriptor.Id;
			this.AccountId = descriptor.AccountId;
			this.PetId = descriptor.PetId;
			this.KarmaValue = descriptor.KarmaValue;
			this.Info = this.ProfileInfoFactory(descriptor.Info);
			this.Customization = new GClass2197(descriptor.Customization);
			this.Encyclopedia = descriptor.Encyclopedia;
			this.Health = descriptor.Health;
			this.Inventory = descriptor.Inventory.ToInventory();
			this.Skills = new SkillManager(descriptor.Skills);
			this.Stats = new GClass789(descriptor.Stats);
			this.QuestsData = descriptor.QuestsData;
			this.AchievementsData = descriptor.AchievementsData;
			this.PrestigeData = descriptor.PrestigeData.Select(new Func<KeyValuePair<MongoID, int>, GClass2660>(Profile.Class1412.class1412_0.method_0)).ToList<GClass2660>();
			this.ProfileVariables = new GClass2232(descriptor.VariableData);
			this.UnlockedRecipeInfo = descriptor.UnlockedRecipeInfo;
			this.TransferLimitData = descriptor.TransferLimitData;
			this.CheckedMagazines = descriptor.CheckedMagazines;
			this.CheckedChambers = descriptor.CheckedChambers;
			this.TaskConditionCounters = descriptor.TaskConditionCounters.ToDictionary(new Func<KeyValuePair<MongoID, GClass2227>, MongoID>(Profile.Class1412.class1412_0.method_1), new Func<KeyValuePair<MongoID, GClass2227>, TaskConditionCounterClass>(Profile.Class1412.class1412_0.method_2));
			this.InsuredItems = descriptor.InsuredItems;
			this.WishlistManager = new GClass2067(descriptor.WishList);
			this.Notes = new NotesManagerClass(descriptor.Notes);
			IEnumerable<SkillBonusAbstractClass> bonuses = descriptor.Bonuses.Select(new Func<ProfileBonusesClass, SkillBonusAbstractClass>(Profile.Class1412.class1412_0.method_3));
			this.BonusController = new BonusController(bonuses, this.Skills);
			StashItemClass stash = this.Inventory.Stash;
			if (stash != null)
			{
				stash.UpdateBonuses(this.BonusController);
			}
			this.Skills.Init(this.BonusController);
			this.Hideout = descriptor.Hideout;
			this.RagfairInfo = descriptor.RagfairInfo;
			MongoID fenceId = Singleton<BackendConfigSettingsClass>.Instance.FenceSettings.FenceId;
			IEnumerable<MongoID> keys = Singleton<BackendConfigSettingsClass>.Instance.TradersSettings.Keys;
			this.TradersInfo = new Dictionary<MongoID, Profile.TraderInfo>();
			foreach (MongoID mongoID in keys)
			{
				Profile.Class1413 @class = new Profile.Class1413();
				@class.profile_0 = this;
				TraderInfoClass descriptor2;
				if (!descriptor.TradersInfo.TryGetValue(mongoID, out descriptor2))
				{
					descriptor2 = new TraderInfoClass();
				}
				if (mongoID != fenceId)
				{
					@class.traderInfo = new Profile.TraderInfo(mongoID, descriptor2, this.Info);
				}
				else
				{
					this.FenceInfo = new Profile.FenceTraderInfo(mongoID, descriptor2, this);
					@class.traderInfo = this.FenceInfo;
				}
				this.TradersInfo[mongoID] = @class.traderInfo;
				@class.traderInfo.OnLoyaltyChanged += @class.method_0;
				@class.traderInfo.OnStandingChanged += @class.method_1;
			}
			MongoID dogTagId;
			if (this.Customization.TryGetValue(EBodyModelPart.DogTag, out dogTagId))
			{
				this.SetUpDogTagSlot(dogTagId, null);
			}
		}

		// Token: 0x06008DCF RID: 36303 RVA: 0x001D71FF File Offset: 0x001D53FF
		public virtual InfoClass ProfileInfoFactory(ProfileInfoClass descriptor)
		{
			return new InfoClass(descriptor);
		}

		// Token: 0x06008DD0 RID: 36304 RVA: 0x001D7207 File Offset: 0x001D5407
		public Profile Clone()
		{
			return new Profile(new CompleteProfileDescriptorClass(this, GClass2240.Instance));
		}

		// Token: 0x1700158C RID: 5516
		// (get) Token: 0x06008DD1 RID: 36305 RVA: 0x001D7219 File Offset: 0x001D5419
		public Dictionary<MongoID, Profile.TraderInfo> TradersInfo { get; }

		// Token: 0x1700158D RID: 5517
		// (get) Token: 0x06008DD2 RID: 36306 RVA: 0x001D7221 File Offset: 0x001D5421
		// (set) Token: 0x06008DD3 RID: 36307 RVA: 0x001D7229 File Offset: 0x001D5429
		public BonusController BonusController { get; set; }

		// Token: 0x1700158E RID: 5518
		// (get) Token: 0x06008DD4 RID: 36308 RVA: 0x001D7232 File Offset: 0x001D5432
		public string Nickname
		{
			get
			{
				return this.Info.Nickname;
			}
		}

		// Token: 0x1700158F RID: 5519
		// (get) Token: 0x06008DD5 RID: 36309 RVA: 0x001D723F File Offset: 0x001D543F
		public string ProfileId
		{
			get
			{
				return this.Id;
			}
		}

		// Token: 0x17001590 RID: 5520
		// (get) Token: 0x06008DD6 RID: 36310 RVA: 0x001D7247 File Offset: 0x001D5447
		[JsonIgnore]
		public IInventoryProfileSkillInfo SkillsInfo
		{
			get
			{
				return this.Skills;
			}
		}

		// Token: 0x17001591 RID: 5521
		// (get) Token: 0x06008DD7 RID: 36311 RVA: 0x001D724F File Offset: 0x001D544F
		[JsonIgnore]
		public Inventory InventoryInfo
		{
			get
			{
				return this.Inventory;
			}
		}

		// Token: 0x17001592 RID: 5522
		// (get) Token: 0x06008DD8 RID: 36312 RVA: 0x001D7257 File Offset: 0x001D5457
		// (set) Token: 0x06008DD9 RID: 36313 RVA: 0x001D7264 File Offset: 0x001D5464
		public int Experience
		{
			get
			{
				return this.Info.Experience;
			}
			set
			{
				this.Info.Experience = value;
			}
		}

		// Token: 0x06008DDA RID: 36314 RVA: 0x004A3690 File Offset: 0x004A1890
		public void SetUpDogTagSlot(MongoID dogTagId, TraderControllerClass itemController = null)
		{
			bool flag;
			if (flag = (itemController == null))
			{
				itemController = new TraderControllerClass(Singleton<ItemFactoryClass>.Instance.CreateFakeStash(null), this.ProfileId, this.ProfileId, true, EOwnerType.Profile);
			}
			Item itemClone = Singleton<CustomizationSolverClass>.Instance.GetDogTag(dogTagId).GetItemClone(this.Side);
			Slot slot = this.Inventory.Equipment.GetSlot(EquipmentSlot.Dogtag);
			if (slot.ContainedItem != null)
			{
				GStruct154<GClass3413> gstruct = slot.RemoveItemWithoutRestrictions();
				if (gstruct.Failed)
				{
					Debug.LogError(gstruct.Error);
					return;
				}
				if (!flag)
				{
					gstruct.Value.RaiseEvents(itemController, CommandStatus.Begin);
					gstruct.Value.RaiseEvents(itemController, CommandStatus.Succeed);
				}
			}
			GStruct154<GClass3405> gstruct2 = InteractionsHandlerClass.AddWithoutRestrictions(itemClone, slot.CreateItemAddress(), itemController);
			if (gstruct2.Failed)
			{
				Debug.LogError(gstruct2.Error);
				return;
			}
			if (!flag)
			{
				gstruct2.Value.RaiseEvents(itemController, CommandStatus.Begin);
				gstruct2.Value.RaiseEvents(itemController, CommandStatus.Succeed);
			}
		}

		// Token: 0x06008DDB RID: 36315 RVA: 0x001D7272 File Offset: 0x001D5472
		public bool ForgetInEncyclopedia(MongoID itemId)
		{
			return this.Encyclopedia.Remove(itemId);
		}

		// Token: 0x06008DDC RID: 36316 RVA: 0x001D7280 File Offset: 0x001D5480
		public void LearnInEncyclopedia(MongoID itemId)
		{
			this.Encyclopedia.Add(itemId, false);
		}

		// Token: 0x06008DDD RID: 36317 RVA: 0x001D728F File Offset: 0x001D548F
		public bool IsCheckedChambers(MongoID weaponId)
		{
			return this.CheckedChambers.Contains(weaponId);
		}

		// Token: 0x06008DDE RID: 36318 RVA: 0x001D729D File Offset: 0x001D549D
		public void CheckChamber(MongoID weaponId)
		{
			this.CheckedChambers.Add(weaponId);
		}

		// Token: 0x06008DDF RID: 36319 RVA: 0x001D72AB File Offset: 0x001D54AB
		public void UnCheckChamber(MongoID weaponId)
		{
			this.CheckedChambers.Remove(weaponId);
		}

		// Token: 0x06008DE0 RID: 36320 RVA: 0x001D72BA File Offset: 0x001D54BA
		public bool IsCheckedMagazines(MongoID magazineId)
		{
			return this.CheckedMagazines.ContainsKey(magazineId);
		}

		// Token: 0x06008DE1 RID: 36321 RVA: 0x001D72C8 File Offset: 0x001D54C8
		public void CheckMagazines(MongoID magazineId, int value)
		{
			this.CheckedMagazines[magazineId] = value;
		}

		// Token: 0x06008DE2 RID: 36322 RVA: 0x001D72D7 File Offset: 0x001D54D7
		public void UnCheckMagazines(MongoID magazineId)
		{
			this.CheckedMagazines.Remove(magazineId);
		}

		// Token: 0x06008DE3 RID: 36323 RVA: 0x001D72E6 File Offset: 0x001D54E6
		public int CheckMagazinesValue(MongoID magazineId)
		{
			return this.CheckedMagazines[magazineId];
		}

		// Token: 0x06008DE4 RID: 36324 RVA: 0x001D72F4 File Offset: 0x001D54F4
		public void AddSessionCounterLong(int examineExperience, SessionCountersClass.SessionCounterIdentifierValueClass identifier)
		{
			this.EftStats.SessionCounters.AddLong((long)examineExperience, identifier);
		}

		// Token: 0x17001593 RID: 5523
		// (get) Token: 0x06008DE5 RID: 36325 RVA: 0x001D7309 File Offset: 0x001D5509
		public EPlayerSide Side
		{
			get
			{
				return this.Info.Side;
			}
		}

		// Token: 0x17001594 RID: 5524
		// (get) Token: 0x06008DE6 RID: 36326 RVA: 0x001D7316 File Offset: 0x001D5516
		public int PrestigeLevel
		{
			get
			{
				return this.Info.PrestigeLevel;
			}
		}

		// Token: 0x17001595 RID: 5525
		// (get) Token: 0x06008DE7 RID: 36327 RVA: 0x001D7323 File Offset: 0x001D5523
		string GInterface214.ProfileId
		{
			get
			{
				return this.Id;
			}
		}

		// Token: 0x17001596 RID: 5526
		// (get) Token: 0x06008DE8 RID: 36328 RVA: 0x001D732B File Offset: 0x001D552B
		// (set) Token: 0x06008DE9 RID: 36329 RVA: 0x001D7333 File Offset: 0x001D5533
		public Profile.FenceTraderInfo FenceInfo { get; set; }

		// Token: 0x06008DEA RID: 36330 RVA: 0x004A3780 File Offset: 0x004A1980
		public LastPlayerStateClass GetVisualEquipmentState(bool firstLevelItemsOnly = true)
		{
			return new LastPlayerStateClass(new GClass1410
			{
				Level = this.Info.Level,
				MemberCategory = ((this.Info.Side != EPlayerSide.Savage) ? this.Info.SelectedMemberCategory : EMemberCategory.Default),
				SelectedMemberCategory = this.Info.SelectedMemberCategory,
				Nickname = this.Info.Nickname,
				Side = this.Info.Side,
				Health = this.Health
			}, this.Customization, firstLevelItemsOnly ? this.Inventory.Equipment.CloneVisibleItem<InventoryEquipment>() : this.Inventory.Equipment);
		}

		// Token: 0x06008DEB RID: 36331 RVA: 0x001D733C File Offset: 0x001D553C
		public bool TryGetTraderInfo(string traderId, out Profile.TraderInfo traderInfo)
		{
			return this.TradersInfo.TryGetValue(traderId, out traderInfo);
		}

		// Token: 0x17001597 RID: 5527
		// (get) Token: 0x06008DEC RID: 36332 RVA: 0x001D7350 File Offset: 0x001D5550
		public int MagDrillsMastering
		{
			get
			{
				return this.Skills.MagDrills.Level / 10;
			}
		}

		// Token: 0x14000209 RID: 521
		// (add) Token: 0x06008DED RID: 36333 RVA: 0x004A3830 File Offset: 0x004A1A30
		// (remove) Token: 0x06008DEE RID: 36334 RVA: 0x004A3868 File Offset: 0x004A1A68
		public event Action<string, string> OnItemZoneDropped;

		// Token: 0x1400020A RID: 522
		// (add) Token: 0x06008DEF RID: 36335 RVA: 0x004A38A0 File Offset: 0x004A1AA0
		// (remove) Token: 0x06008DF0 RID: 36336 RVA: 0x004A38D8 File Offset: 0x004A1AD8
		public event Action<Profile.TraderInfo> OnTraderStandingChanged;

		// Token: 0x1400020B RID: 523
		// (add) Token: 0x06008DF1 RID: 36337 RVA: 0x004A3910 File Offset: 0x004A1B10
		// (remove) Token: 0x06008DF2 RID: 36338 RVA: 0x004A3948 File Offset: 0x004A1B48
		public event Action<Profile.TraderInfo> OnTraderLoyaltyChanged;

		// Token: 0x06008DF3 RID: 36339 RVA: 0x004A3980 File Offset: 0x004A1B80
		public double GetTraderStanding(string traderId)
		{
			Profile.TraderInfo traderInfo;
			if (this.TryGetTraderInfo(traderId, out traderInfo))
			{
				return traderInfo.Standing;
			}
			return -1.0;
		}

		// Token: 0x06008DF4 RID: 36340 RVA: 0x004A39A8 File Offset: 0x004A1BA8
		public int GetTraderLoyalty(string traderId)
		{
			Profile.TraderInfo traderInfo;
			if (this.TryGetTraderInfo(traderId, out traderInfo))
			{
				return traderInfo.LoyaltyLevel;
			}
			return -1;
		}

		// Token: 0x06008DF5 RID: 36341 RVA: 0x004A39C8 File Offset: 0x004A1BC8
		public int GetExfiltrationPrice(int price, MarkOfUnknownItemClass markOfUnknown)
		{
			float num = this.FenceInfo.FenceLoyalty.ExfiltrationPriceModifier * (float)price;
			float num2 = (markOfUnknown != null) ? markOfUnknown.TradersDiscount : 1f;
			return Math.Max((int)(num * num2 * (1f - this.Skills.CharismaExfiltrationDiscount)), 1);
		}

		// Token: 0x06008DF6 RID: 36342 RVA: 0x004A3A1C File Offset: 0x004A1C1C
		public TaskConditionCounterClass GetTaskConditionCounter(IConditional source, MongoID conditionId)
		{
			Condition conditionCounterTemplate = source.GetConditionCounterTemplate(conditionId);
			if (!this.TaskConditionCounters.ContainsKey(conditionId))
			{
				this.TaskConditionCounters[conditionId] = new TaskConditionCounterClass(source, conditionCounterTemplate);
			}
			return this.TaskConditionCounters[conditionId];
		}

		// Token: 0x17001598 RID: 5528
		// (get) Token: 0x06008DF7 RID: 36343 RVA: 0x004A3A60 File Offset: 0x004A1C60
		// (set) Token: 0x06008DF8 RID: 36344 RVA: 0x001D7365 File Offset: 0x001D5565
		public ProfileStats EftStats
		{
			get
			{
				ProfileStats result;
				if ((result = this.Stats.Eft) == null)
				{
					result = (this.Stats.Eft = new ProfileStats(new ProfileEftStatsClass()));
				}
				return result;
			}
			set
			{
				this.Stats.Eft = value;
			}
		}

		// Token: 0x06008DF9 RID: 36345 RVA: 0x004A3A94 File Offset: 0x004A1C94
		public int CheckedMagazineSkillLevel(MongoID id)
		{
			int result;
			if (!this.CheckedMagazines.TryGetValue(id, out result))
			{
				return 0;
			}
			return result;
		}

		// Token: 0x06008DFA RID: 36346 RVA: 0x001D7373 File Offset: 0x001D5573
		public void AddToCarriedQuestItems(string id)
		{
			if (!this.EftStats.CarriedQuestItems.Contains(id))
			{
				this.EftStats.CarriedQuestItems.Add(id);
			}
		}

		// Token: 0x17001599 RID: 5529
		// (get) Token: 0x06008DFB RID: 36347 RVA: 0x001D73A3 File Offset: 0x001D55A3
		public ProfileStats.ESurvivorClass SurvivorClass
		{
			get
			{
				if (this.Info.Level >= 20)
				{
					return this.EftStats.SurvivorClass;
				}
				return ProfileStats.ESurvivorClass.Unknown;
			}
		}

		// Token: 0x06008DFC RID: 36348 RVA: 0x001D73C1 File Offset: 0x001D55C1
		public bool Examined(Item item)
		{
			return this.Encyclopedia == null || this.Encyclopedia.ContainsKey(item.TemplateId) || item.ExaminedByDefault;
		}

		// Token: 0x06008DFD RID: 36349 RVA: 0x001D73E8 File Offset: 0x001D55E8
		public bool Examined(MongoID templateId)
		{
			return this.Encyclopedia == null || this.Encyclopedia.ContainsKey(templateId);
		}

		// Token: 0x06008DFE RID: 36350 RVA: 0x004A3AB4 File Offset: 0x004A1CB4
		public void LearnAll()
		{
			foreach (Item item in this.Inventory.GetPlayerItems(EPlayerItems.NonQuestItems).Where(new Func<Item, bool>(this.method_0)))
			{
				this.Encyclopedia.Add(item.TemplateId, false);
			}
		}

		// Token: 0x06008DFF RID: 36351 RVA: 0x001D7400 File Offset: 0x001D5600
		public void ItemDroppedAtPlace(string itemId, string zoneId)
		{
			Action<string, string> onItemZoneDropped = this.OnItemZoneDropped;
			if (onItemZoneDropped == null)
			{
				return;
			}
			onItemZoneDropped(itemId, zoneId);
		}

		// Token: 0x06008E00 RID: 36352 RVA: 0x001D7414 File Offset: 0x001D5614
		public IEnumerable<ResourceKey> GetAllPrefabPaths(bool allCustomization = true)
		{
			CustomizationSolverClass instance = Singleton<CustomizationSolverClass>.Instance;
			GClass2197 partsWithVisual = this.Customization.GetPartsWithVisual();
			if (instance != null)
			{
				Dictionary<EBodyModelPart, MongoID>.Enumerator enumerator = partsWithVisual.GetEnumerator();
				for (;;)
				{
					MongoID templateId;
					try
					{
						IL_C0:
						while (enumerator.MoveNext())
						{
							KeyValuePair<EBodyModelPart, MongoID> keyValuePair = enumerator.Current;
							EBodyModelPart ebodyModelPart;
							MongoID mongoID;
							keyValuePair.Deconstruct(out ebodyModelPart, out mongoID);
							EBodyModelPart ebodyModelPart2 = ebodyModelPart;
							templateId = mongoID;
							bool flag = ebodyModelPart2 == EBodyModelPart.Body || ebodyModelPart2 == EBodyModelPart.Feet || ebodyModelPart2 == EBodyModelPart.Head;
							if (allCustomization || flag)
							{
								goto IL_12E;
							}
						}
						break;
						IL_78:
						goto IL_C0;
					}
					finally
					{
						((IDisposable)enumerator).Dispose();
					}
					break;
					IL_12E:
					yield return instance.GetBundle(templateId);
					goto IL_78;
				}
				enumerator = default(Dictionary<EBodyModelPart, MongoID>.Enumerator);
			}
			CustomizationSolverClass customizationSolverClass = instance;
			ResourceKey resourceKey = (customizationSolverClass != null) ? customizationSolverClass.GetWatchBundle(partsWithVisual[EBodyModelPart.Hands]).WatchPrefab : null;
			if (resourceKey != null && !string.IsNullOrEmpty(resourceKey.path))
			{
				yield return resourceKey;
			}
			IEnumerable<ItemTemplate> enumerable = this.Inventory.Equipment.GetAllItemsFromCollection().Select(new Func<Item, ItemTemplate>(Profile.Class1412.class1412_0.method_4));
			IEnumerator<ItemTemplate> enumerator2 = enumerable.GetEnumerator();
			for (;;)
			{
				IEnumerator<ResourceKey> enumerator3;
				try
				{
					while (enumerator2.MoveNext())
					{
						ItemTemplate itemTemplate = enumerator2.Current;
						enumerator3 = itemTemplate.AllResources.GetEnumerator();
						while (!enumerator3.MoveNext())
						{
							goto IL_1AD;
							Block_17:
							try
							{
								continue;
								IL_1AD:;
							}
							finally
							{
								if (enumerator3 != null)
								{
									enumerator3.Dispose();
								}
							}
							goto JumpOutOfTryFinally-5;
						}
						goto IL_26A;
						JumpOutOfTryFinally-5:
						enumerator3 = null;
					}
					break;
					IL_1A3:
					goto Block_17;
				}
				finally
				{
					if (enumerator2 != null)
					{
						enumerator2.Dispose();
					}
				}
				break;
				IL_26A:
				ResourceKey resourceKey2 = enumerator3.Current;
				yield return resourceKey2;
				goto IL_1A3;
			}
			enumerator2 = null;
			CustomizationSolverClass customizationSolverClass2 = instance;
			string text;
			if (customizationSolverClass2 != null)
			{
				GClass3681 voice = customizationSolverClass2.GetVoice(this.Customization[EBodyModelPart.Voice]);
				if (voice != null)
				{
					text = voice.Name;
					goto IL_234;
				}
			}
			text = null;
			IL_234:
			string text2 = text;
			if (!text2.IsNullOrEmpty())
			{
				yield return new ResourceKey
				{
					path = ResourceKeyManagerAbstractClass.TakePhrasePath(text2),
					rcid = text2
				};
			}
			yield break;
			yield break;
		}

		// Token: 0x06008E01 RID: 36353 RVA: 0x004A3B28 File Offset: 0x004A1D28
		public void SetSpawnedInSession(bool value)
		{
			foreach (Item item in this.Inventory.GetPlayerItems(EPlayerItems.All))
			{
				item.SpawnedInSession = value;
			}
		}

		// Token: 0x06008E02 RID: 36354 RVA: 0x001D742B File Offset: 0x001D562B
		public void SetDefaultFenceInfo()
		{
			this.FenceInfo = new Profile.FenceTraderInfo(Singleton<BackendConfigSettingsClass>.Instance.FenceSettings.FenceId, new TraderInfoClass(), this);
		}

		// Token: 0x06008E03 RID: 36355 RVA: 0x001D744D File Offset: 0x001D564D
		[CompilerGenerated]
		public bool method_0(Item item)
		{
			return !this.Encyclopedia.ContainsKey(item.TemplateId);
		}

		// Token: 0x0400758B RID: 30091
		public string Id;

		// Token: 0x0400758C RID: 30092
		public readonly string AccountId;

		// Token: 0x0400758D RID: 30093
		public readonly MongoID? PetId;

		// Token: 0x0400758E RID: 30094
		public readonly float KarmaValue;

		// Token: 0x0400758F RID: 30095
		public readonly InfoClass Info;

		// Token: 0x04007590 RID: 30096
		public GClass2197 Customization;

		// Token: 0x04007591 RID: 30097
		public readonly Dictionary<MongoID, bool> Encyclopedia;

		// Token: 0x04007592 RID: 30098
		public Profile.ProfileHealthClass Health;

		// Token: 0x04007593 RID: 30099
		public Inventory Inventory;

		// Token: 0x04007594 RID: 30100
		public InsuredItemClass[] InsuredItems;

		// Token: 0x04007595 RID: 30101
		public SkillManager Skills;

		// Token: 0x04007596 RID: 30102
		public readonly NotesManagerClass Notes;

		// Token: 0x04007597 RID: 30103
		public readonly Dictionary<MongoID, TaskConditionCounterClass> TaskConditionCounters;

		// Token: 0x04007598 RID: 30104
		public List<QuestDataClass> QuestsData;

		// Token: 0x04007599 RID: 30105
		public readonly Dictionary<MongoID, int> AchievementsData;

		// Token: 0x0400759A RID: 30106
		public readonly IReadOnlyList<GClass2660> PrestigeData;

		// Token: 0x0400759B RID: 30107
		public readonly GClass2232 ProfileVariables;

		// Token: 0x0400759D RID: 30109
		public readonly Profile.GClass2208 UnlockedRecipeInfo;

		// Token: 0x0400759E RID: 30110
		public readonly Profile.GClass2209 TransferLimitData;

		// Token: 0x0400759F RID: 30111
		public readonly HideoutProfileDescriptorClass Hideout;

		// Token: 0x040075A0 RID: 30112
		public readonly RagfairInfoClass RagfairInfo;

		// Token: 0x040075A1 RID: 30113
		public readonly GClass2067 WishlistManager;

		// Token: 0x040075A3 RID: 30115
		[NonSerialized]
		public Dictionary<MongoID, int> ProfileVariables_1;

		// Token: 0x040075A8 RID: 30120
		public readonly GClass789 Stats;

		// Token: 0x040075A9 RID: 30121
		public readonly Dictionary<MongoID, int> CheckedMagazines;

		// Token: 0x040075AA RID: 30122
		public readonly List<MongoID> CheckedChambers;

		// Token: 0x02002A34 RID: 10804
		[GAttribute29]
		public class ProfileHealthClass
		{
			// Token: 0x0400EFF6 RID: 61430
			[JsonProperty("BodyParts")]
			public Dictionary<EBodyPart, Profile.ProfileHealthClass.ProfileBodyPartHealthClass> BodyParts = new Dictionary<EBodyPart, Profile.ProfileHealthClass.ProfileBodyPartHealthClass>();

			// Token: 0x0400EFF7 RID: 61431
			[JsonProperty("Energy")]
			public Profile.ProfileHealthClass.ValueInfo Energy = new Profile.ProfileHealthClass.ValueInfo();

			// Token: 0x0400EFF8 RID: 61432
			[JsonProperty("Hydration")]
			public Profile.ProfileHealthClass.ValueInfo Hydration = new Profile.ProfileHealthClass.ValueInfo();

			// Token: 0x0400EFF9 RID: 61433
			[JsonProperty("Temperature")]
			public Profile.ProfileHealthClass.ValueInfo Temperature = Singleton<BackendConfigSettingsClass>.Instance.Health.ProfileHealthSettings.HealthFactorsSettings[EHealthFactorType.Temperature].ValueInfo;

			// Token: 0x0400EFFA RID: 61434
			[JsonProperty("Poison")]
			public Profile.ProfileHealthClass.ValueInfo Poison = new Profile.ProfileHealthClass.ValueInfo
			{
				Current = 0f,
				Minimum = 0f,
				Maximum = 100f
			};

			// Token: 0x0400EFFB RID: 61435
			[JsonProperty("UpdateTime")]
			public int? UpdateTime;

			// Token: 0x02003A37 RID: 14903
			[GAttribute29]
			public class ValueInfo
			{
				// Token: 0x04012A60 RID: 76384
				[JsonProperty("Current")]
				public float Current;

				// Token: 0x04012A61 RID: 76385
				[JsonProperty("Minimum")]
				public float Minimum;

				// Token: 0x04012A62 RID: 76386
				[JsonProperty("Maximum")]
				public float Maximum;

				// Token: 0x04012A63 RID: 76387
				[JsonProperty("OverDamageReceivedMultiplier")]
				public float OverDamageReceivedMultiplier;

				// Token: 0x04012A64 RID: 76388
				[JsonProperty("EnvironmentDamageMultiplier")]
				public float EnvironmentDamageMultiplier;
			}

			// Token: 0x02003A38 RID: 14904
			[GAttribute29]
			public class GClass2206
			{
				// Token: 0x04012A65 RID: 76389
				[JsonProperty("Time")]
				public float Time = -1f;
			}

			// Token: 0x02003A39 RID: 14905
			[GAttribute29]
			public class ProfileBodyPartHealthClass
			{
				// Token: 0x04012A66 RID: 76390
				[JsonProperty("Health")]
				public Profile.ProfileHealthClass.ValueInfo Health = new Profile.ProfileHealthClass.ValueInfo();

				// Token: 0x04012A67 RID: 76391
				[JsonProperty("Effects")]
				public Dictionary<string, Profile.ProfileHealthClass.GClass2206> Effects = new Dictionary<string, Profile.ProfileHealthClass.GClass2206>();
			}
		}

		// Token: 0x02002A35 RID: 10805
		public enum ETraderType
		{
			// Token: 0x0400EFFD RID: 61437
			None = -1,
			// Token: 0x0400EFFE RID: 61438
			Lightkeeper,
			// Token: 0x0400EFFF RID: 61439
			Btr,
			// Token: 0x0400F000 RID: 61440
			Ragman,
			// Token: 0x0400F001 RID: 61441
			ArenaManager,
			// Token: 0x0400F002 RID: 61442
			Prapor,
			// Token: 0x0400F003 RID: 61443
			Terapevt,
			// Token: 0x0400F004 RID: 61444
			Fence,
			// Token: 0x0400F005 RID: 61445
			Mechanic,
			// Token: 0x0400F006 RID: 61446
			Skier,
			// Token: 0x0400F007 RID: 61447
			Peacekeeper
		}

		// Token: 0x02002A36 RID: 10806
		public class TraderInfo : BackendConfigSettingsClass.GInterface168
		{
			// Token: 0x14000488 RID: 1160
			// (add) Token: 0x060128F4 RID: 76020 RVA: 0x0068A89C File Offset: 0x00688A9C
			// (remove) Token: 0x060128F5 RID: 76021 RVA: 0x0068A8D4 File Offset: 0x00688AD4
			public event Action OnStandingChanged;

			// Token: 0x14000489 RID: 1161
			// (add) Token: 0x060128F6 RID: 76022 RVA: 0x0068A90C File Offset: 0x00688B0C
			// (remove) Token: 0x060128F7 RID: 76023 RVA: 0x0068A944 File Offset: 0x00688B44
			public event Action OnSalesSumChanged;

			// Token: 0x1400048A RID: 1162
			// (add) Token: 0x060128F8 RID: 76024 RVA: 0x0068A97C File Offset: 0x00688B7C
			// (remove) Token: 0x060128F9 RID: 76025 RVA: 0x0068A9B4 File Offset: 0x00688BB4
			public event Action OnLoyaltyChanged;

			// Token: 0x1400048B RID: 1163
			// (add) Token: 0x060128FA RID: 76026 RVA: 0x0068A9EC File Offset: 0x00688BEC
			// (remove) Token: 0x060128FB RID: 76027 RVA: 0x0068AA24 File Offset: 0x00688C24
			public event Action OnAvailabilityChanged;

			// Token: 0x1400048C RID: 1164
			// (add) Token: 0x060128FC RID: 76028 RVA: 0x0068AA5C File Offset: 0x00688C5C
			// (remove) Token: 0x060128FD RID: 76029 RVA: 0x0068AA94 File Offset: 0x00688C94
			public event Action OnResupplyTimeChanged;

			// Token: 0x1400048D RID: 1165
			// (add) Token: 0x060128FE RID: 76030 RVA: 0x0068AACC File Offset: 0x00688CCC
			// (remove) Token: 0x060128FF RID: 76031 RVA: 0x0068AB04 File Offset: 0x00688D04
			public event Action OnTraderServicesUpdated;

			// Token: 0x1400048E RID: 1166
			// (add) Token: 0x06012900 RID: 76032 RVA: 0x0068AB3C File Offset: 0x00688D3C
			// (remove) Token: 0x06012901 RID: 76033 RVA: 0x0068AB74 File Offset: 0x00688D74
			public event Action<string, int> OnSoldToTrader;

			// Token: 0x17002FEB RID: 12267
			// (get) Token: 0x06012902 RID: 76034 RVA: 0x00241E60 File Offset: 0x00240060
			// (set) Token: 0x06012903 RID: 76035 RVA: 0x00241E68 File Offset: 0x00240068
			public int LoyaltyLevel { get; set; }

			// Token: 0x17002FEC RID: 12268
			// (get) Token: 0x06012904 RID: 76036 RVA: 0x00241E71 File Offset: 0x00240071
			// (set) Token: 0x06012905 RID: 76037 RVA: 0x00241E79 File Offset: 0x00240079
			public long SalesSum { get; set; }

			// Token: 0x17002FED RID: 12269
			// (get) Token: 0x06012906 RID: 76038 RVA: 0x00241E82 File Offset: 0x00240082
			// (set) Token: 0x06012907 RID: 76039 RVA: 0x00241E8A File Offset: 0x0024008A
			public double Standing { get; set; }

			// Token: 0x17002FEE RID: 12270
			// (get) Token: 0x06012908 RID: 76040 RVA: 0x00241E93 File Offset: 0x00240093
			// (set) Token: 0x06012909 RID: 76041 RVA: 0x00241E9B File Offset: 0x0024009B
			public int NextResupply { get; set; }

			// Token: 0x17002FEF RID: 12271
			// (get) Token: 0x0601290A RID: 76042 RVA: 0x00241EA4 File Offset: 0x002400A4
			// (set) Token: 0x0601290B RID: 76043 RVA: 0x00241EAC File Offset: 0x002400AC
			public bool Unlocked { get; set; }

			// Token: 0x17002FF0 RID: 12272
			// (get) Token: 0x0601290C RID: 76044 RVA: 0x00241EB5 File Offset: 0x002400B5
			// (set) Token: 0x0601290D RID: 76045 RVA: 0x00241EBD File Offset: 0x002400BD
			public bool Disabled { get; set; }

			// Token: 0x17002FF1 RID: 12273
			// (get) Token: 0x0601290E RID: 76046 RVA: 0x00241EC6 File Offset: 0x002400C6
			public bool Available
			{
				get
				{
					return !this.Disabled && this.Unlocked && !this.Banned;
				}
			}

			// Token: 0x17002FF2 RID: 12274
			// (get) Token: 0x0601290F RID: 76047 RVA: 0x00241EE3 File Offset: 0x002400E3
			public int ProfileLevel
			{
				get
				{
					return this.ProfileInfo.Level;
				}
			}

			// Token: 0x17002FF3 RID: 12275
			// (get) Token: 0x06012910 RID: 76048 RVA: 0x00241EF0 File Offset: 0x002400F0
			public string GameVersion
			{
				get
				{
					return this.ProfileInfo.GameVersion;
				}
			}

			// Token: 0x17002FF4 RID: 12276
			// (get) Token: 0x06012911 RID: 76049 RVA: 0x00241EFD File Offset: 0x002400FD
			// (set) Token: 0x06012912 RID: 76050 RVA: 0x00241F05 File Offset: 0x00240105
			public BackendConfigSettingsClass.TraderSettings Settings { get; set; }

			// Token: 0x17002FF5 RID: 12277
			// (get) Token: 0x06012913 RID: 76051 RVA: 0x00241F0E File Offset: 0x0024010E
			// (set) Token: 0x06012914 RID: 76052 RVA: 0x00241F16 File Offset: 0x00240116
			public BackendConfigSettingsClass.TraderLoyaltyLevel CurrentLoyalty { get; set; }

			// Token: 0x17002FF6 RID: 12278
			// (get) Token: 0x06012915 RID: 76053 RVA: 0x0068ABAC File Offset: 0x00688DAC
			public int MaxLoyaltyLevel
			{
				get
				{
					BackendConfigSettingsClass.TraderSettings settings = this.Settings;
					int? num;
					if (settings == null)
					{
						num = null;
					}
					else
					{
						BackendConfigSettingsClass.TraderLoyaltyLevel[] loyaltyLevels = settings.LoyaltyLevels;
						num = ((loyaltyLevels != null) ? new int?(loyaltyLevels.Length) : null);
					}
					int? num2 = num;
					if (num2 == null)
					{
						return 4;
					}
					return num2.GetValueOrDefault();
				}
			}

			// Token: 0x17002FF7 RID: 12279
			// (get) Token: 0x06012916 RID: 76054 RVA: 0x00241F1F File Offset: 0x0024011F
			public virtual double SellToTraderPriceModifier
			{
				get
				{
					return 1.0 - this.CurrentLoyalty.SellToTraderPriceCoef / 100.0;
				}
			}

			// Token: 0x06012917 RID: 76055 RVA: 0x0068ABFC File Offset: 0x00688DFC
			public TraderInfo(MongoID id, TraderInfoClass descriptor, InfoClass profileInfo)
			{
				this.Id = id;
				this.LoyaltyLevel = descriptor.LoyaltyLevel;
				this.SalesSum = descriptor.SalesSum;
				this.Standing = descriptor.Standing;
				this.NextResupply = descriptor.NextResupply;
				this.Unlocked = descriptor.Unlocked;
				this.Disabled = descriptor.Disabled;
				this.ProfileInfo = profileInfo;
				this.Settings = Singleton<BackendConfigSettingsClass>.Instance.TradersSettings[this.Id];
				this.Unlocked |= this.Settings.UnlockedByDefault;
				this.NextResupply = this.Settings.NextResupply;
				profileInfo.OnLevelChanged += this.method_1;
				profileInfo.OnBanChanged += this.method_0;
				this.method_0(EBanType.Trading);
				this.UpdateLevel();
			}

			// Token: 0x06012918 RID: 76056 RVA: 0x00241F40 File Offset: 0x00240140
			public void SetSoldToTraderItem(string templateId, int count)
			{
				Action<string, int> onSoldToTrader = this.OnSoldToTrader;
				if (onSoldToTrader == null)
				{
					return;
				}
				onSoldToTrader(templateId, count);
			}

			// Token: 0x06012919 RID: 76057 RVA: 0x00241F54 File Offset: 0x00240154
			public virtual double ApplyPriceModifier(double basePrice)
			{
				return Math.Floor(basePrice * this.SellToTraderPriceModifier);
			}

			// Token: 0x0601291A RID: 76058 RVA: 0x00241F63 File Offset: 0x00240163
			public bool IsServiceAvailable(ETraderServiceType serviceType)
			{
				return this.AvailableServices.Contains(serviceType);
			}

			// Token: 0x0601291B RID: 76059 RVA: 0x00241F71 File Offset: 0x00240171
			public bool IsServiceAvailableForPurchase(ETraderServiceType serviceType)
			{
				return this.AvailableForPurchaseServices.Contains(serviceType);
			}

			// Token: 0x0601291C RID: 76060 RVA: 0x00241F7F File Offset: 0x0024017F
			public bool IsServiceAlreadyPurchased(ETraderServiceType serviceType)
			{
				return this.AlreadyPurchasedServices.Contains(serviceType);
			}

			// Token: 0x0601291D RID: 76061 RVA: 0x0068AD08 File Offset: 0x00688F08
			public void SetServiceAvailability(ETraderServiceType serviceType, bool availabilityState, bool wasPurchasedInRaid)
			{
				if (availabilityState)
				{
					this.AvailableForPurchaseServices.Add(serviceType);
				}
				else
				{
					this.AvailableForPurchaseServices.Remove(serviceType);
				}
				if (wasPurchasedInRaid)
				{
					this.AlreadyPurchasedServices.Add(serviceType);
				}
				else
				{
					this.AlreadyPurchasedServices.Remove(serviceType);
				}
				this.AvailableServices.Add(serviceType);
				Action onTraderServicesUpdated = this.OnTraderServicesUpdated;
				if (onTraderServicesUpdated == null)
				{
					return;
				}
				onTraderServicesUpdated();
			}

			// Token: 0x0601291E RID: 76062 RVA: 0x00241F8D File Offset: 0x0024018D
			public bool CanBuyItem(Item item)
			{
				return item.GetAllItems().Where(new Func<Item, bool>(Profile.TraderInfo.Class1411.class1411_0.method_0)).All(new Func<Item, bool>(this.method_2));
			}

			// Token: 0x0601291F RID: 76063 RVA: 0x00241FCA File Offset: 0x002401CA
			public bool CanBuyItem(ItemTemplate itemTemplate)
			{
				return !this.Settings.DoesNotBuyItems.Contains(itemTemplate) && this.Settings.BuysItems.Contains(itemTemplate);
			}

			// Token: 0x06012920 RID: 76064 RVA: 0x00241FF2 File Offset: 0x002401F2
			public bool CanTransferItem(ItemTemplate itemTemplate)
			{
				return !this.Settings.ProhibitedTransferableItems.Contains(itemTemplate) && this.Settings.TransferableItems.Contains(itemTemplate);
			}

			// Token: 0x06012921 RID: 76065 RVA: 0x0068AD70 File Offset: 0x00688F70
			public bool CanBuyRootItem(Item item, out IReadOnlyList<Item> unsellableParts)
			{
				List<Item> list = new List<Item>();
				unsellableParts = list;
				bool flag = false;
				foreach (Item item2 in item.GetAllItems())
				{
					bool flag2 = this.CanBuyItem(item2.Template);
					if (!flag && !flag2)
					{
						return false;
					}
					flag = true;
					if (!flag2)
					{
						list.Add(item2);
					}
				}
				return true;
			}

			// Token: 0x06012922 RID: 76066 RVA: 0x0068ADF0 File Offset: 0x00688FF0
			public bool TryGetNextLoyalty(out BackendConfigSettingsClass.TraderLoyaltyLevel nextLoyalty)
			{
				BackendConfigSettingsClass.TraderSettings settings = this.Settings;
				BackendConfigSettingsClass.TraderLoyaltyLevel? traderLoyaltyLevel = (settings != null) ? settings.GetLoyaltyLevelSettings(this.LoyaltyLevel + 1) : null;
				nextLoyalty = traderLoyaltyLevel.GetValueOrDefault();
				return traderLoyaltyLevel != null;
			}

			// Token: 0x06012923 RID: 76067 RVA: 0x0068AE34 File Offset: 0x00689034
			public virtual void UpdateLevel()
			{
				if (this.Settings == null)
				{
					return;
				}
				int loyaltyLevel = this.Settings.GetLoyaltyLevel(this);
				if (loyaltyLevel == this.LoyaltyLevel)
				{
					return;
				}
				this.LoyaltyLevel = loyaltyLevel;
				BackendConfigSettingsClass.TraderLoyaltyLevel? loyaltyLevelSettings = this.Settings.GetLoyaltyLevelSettings(this.LoyaltyLevel);
				if (loyaltyLevelSettings == null)
				{
					throw new IndexOutOfRangeException(string.Format("Loyalty level {0} not found.", this.LoyaltyLevel));
				}
				this.CurrentLoyalty = loyaltyLevelSettings.Value;
				Action onLoyaltyChanged = this.OnLoyaltyChanged;
				if (onLoyaltyChanged == null)
				{
					return;
				}
				onLoyaltyChanged();
			}

			// Token: 0x06012924 RID: 76068 RVA: 0x0068AEBC File Offset: 0x006890BC
			public void method_0(EBanType banType = EBanType.Trading)
			{
				if (banType != EBanType.Trading)
				{
					return;
				}
				bool flag = this.ProfileInfo.GetBan(EBanType.Trading) != null;
				if (this.Banned == flag)
				{
					return;
				}
				this.Banned = flag;
				Action onAvailabilityChanged = this.OnAvailabilityChanged;
				if (onAvailabilityChanged == null)
				{
					return;
				}
				onAvailabilityChanged();
			}

			// Token: 0x06012925 RID: 76069 RVA: 0x0024201A File Offset: 0x0024021A
			public virtual void SetStanding(double value)
			{
				if (this.Standing.ApproxEquals(value))
				{
					return;
				}
				this.Standing = value;
				this.UpdateLevel();
				Action onStandingChanged = this.OnStandingChanged;
				if (onStandingChanged == null)
				{
					return;
				}
				onStandingChanged();
			}

			// Token: 0x06012926 RID: 76070 RVA: 0x00242048 File Offset: 0x00240248
			public void SetSalesSum(long value)
			{
				if (this.SalesSum == value)
				{
					return;
				}
				this.SalesSum = value;
				this.UpdateLevel();
				Action onSalesSumChanged = this.OnSalesSumChanged;
				if (onSalesSumChanged == null)
				{
					return;
				}
				onSalesSumChanged();
			}

			// Token: 0x06012927 RID: 76071 RVA: 0x00242071 File Offset: 0x00240271
			public void SetUnlocked(bool unlocked)
			{
				unlocked |= this.Settings.UnlockedByDefault;
				if (this.Unlocked == unlocked)
				{
					return;
				}
				this.Unlocked = unlocked;
				Action onAvailabilityChanged = this.OnAvailabilityChanged;
				if (onAvailabilityChanged == null)
				{
					return;
				}
				onAvailabilityChanged();
			}

			// Token: 0x06012928 RID: 76072 RVA: 0x002420A5 File Offset: 0x002402A5
			public void SetDisabled(bool disabled)
			{
				if (this.Disabled == disabled)
				{
					return;
				}
				this.Disabled = disabled;
				Action onAvailabilityChanged = this.OnAvailabilityChanged;
				if (onAvailabilityChanged == null)
				{
					return;
				}
				onAvailabilityChanged();
			}

			// Token: 0x06012929 RID: 76073 RVA: 0x002420C8 File Offset: 0x002402C8
			public void SetResupplyTime(int resupplyTime)
			{
				if (this.NextResupply == resupplyTime)
				{
					return;
				}
				this.NextResupply = resupplyTime;
				Action onResupplyTimeChanged = this.OnResupplyTimeChanged;
				if (onResupplyTimeChanged == null)
				{
					return;
				}
				onResupplyTimeChanged();
			}

			// Token: 0x0601292B RID: 76075 RVA: 0x002420EB File Offset: 0x002402EB
			[CompilerGenerated]
			public void method_1(int _, int __)
			{
				this.UpdateLevel();
			}

			// Token: 0x0601292C RID: 76076 RVA: 0x002420F3 File Offset: 0x002402F3
			[CompilerGenerated]
			public bool method_2(Item subItem)
			{
				return this.CanBuyItem(subItem.Template);
			}

			// Token: 0x0400F008 RID: 61448
			public const string LIGHT_KEEPER_TRADER_ID = "638f541a29ffd1183d187f57";

			// Token: 0x0400F009 RID: 61449
			public const string BTR_TRADER_ID = "656f0f98d80a697f855d34b1";

			// Token: 0x0400F00A RID: 61450
			public const string RAGMAN_TRADER_ID = "5ac3b934156ae10c4430e83c";

			// Token: 0x0400F00B RID: 61451
			public const string ARENA_MANAGER_TRADER_ID = "6617beeaa9cfa777ca915b7c";

			// Token: 0x0400F00C RID: 61452
			public const string FENCE_ID = "579dc571d53a0658a154fbec";

			// Token: 0x0400F00D RID: 61453
			public const string PEACEKEEPER_ID = "5935c25fb3acc3127c3d8cd9";

			// Token: 0x0400F00E RID: 61454
			public const string SKIER_ID = "58330581ace78e27b8b10cee";

			// Token: 0x0400F00F RID: 61455
			public const string PRAPOR_TRADER_ID = "54cb50c76803fa8b248b4571";

			// Token: 0x0400F010 RID: 61456
			public const string TERAPEVT_TRADER_ID = "54cb57776803fa99248b456e";

			// Token: 0x0400F011 RID: 61457
			public const string STORYTELLER_TRADER_ID = "6864e812f9fe664cb8b8e152";

			// Token: 0x0400F012 RID: 61458
			public const float LIGHTHOUSE_KEEPER_SERVICES_SCREW_UP_STANDING = 0.01f;

			// Token: 0x0400F013 RID: 61459
			public const float DEFAULT_MAX_STANDING_LEVEL = 6f;

			// Token: 0x0400F014 RID: 61460
			[NonSerialized]
			public const int DEFAULT_MAX_LOYALTY_LEVEL = 4;

			// Token: 0x0400F015 RID: 61461
			public static readonly IReadOnlyDictionary<MongoID, Profile.ETraderType> TraderIdToType = new Dictionary<MongoID, Profile.ETraderType>
			{
				{
					"5ac3b934156ae10c4430e83c",
					Profile.ETraderType.Ragman
				},
				{
					"6617beeaa9cfa777ca915b7c",
					Profile.ETraderType.ArenaManager
				},
				{
					"638f541a29ffd1183d187f57",
					Profile.ETraderType.Lightkeeper
				},
				{
					"656f0f98d80a697f855d34b1",
					Profile.ETraderType.Btr
				},
				{
					"54cb50c76803fa8b248b4571",
					Profile.ETraderType.Prapor
				},
				{
					"54cb57776803fa99248b456e",
					Profile.ETraderType.Terapevt
				},
				{
					"579dc571d53a0658a154fbec",
					Profile.ETraderType.Fence
				},
				{
					"5935c25fb3acc3127c3d8cd9",
					Profile.ETraderType.Peacekeeper
				},
				{
					"58330581ace78e27b8b10cee",
					Profile.ETraderType.Skier
				}
			};

			// Token: 0x0400F016 RID: 61462
			public static readonly IReadOnlyDictionary<Profile.ETraderType, MongoID> TraderTypeToId = Profile.TraderInfo.TraderIdToType.ToDictionary(new Func<KeyValuePair<MongoID, Profile.ETraderType>, Profile.ETraderType>(Profile.TraderInfo.Class1411.class1411_0.method_1), new Func<KeyValuePair<MongoID, Profile.ETraderType>, MongoID>(Profile.TraderInfo.Class1411.class1411_0.method_2), GClass866<Profile.ETraderType>.EqualityComparer);

			// Token: 0x0400F024 RID: 61476
			[NonSerialized]
			public InfoClass ProfileInfo;

			// Token: 0x0400F025 RID: 61477
			[NonSerialized]
			public bool Banned;

			// Token: 0x0400F026 RID: 61478
			[NonSerialized]
			public HashSet<ETraderServiceType> AvailableServices = new HashSet<ETraderServiceType>();

			// Token: 0x0400F027 RID: 61479
			[NonSerialized]
			public HashSet<ETraderServiceType> AvailableForPurchaseServices = new HashSet<ETraderServiceType>();

			// Token: 0x0400F028 RID: 61480
			[NonSerialized]
			public HashSet<ETraderServiceType> AlreadyPurchasedServices = new HashSet<ETraderServiceType>();

			// Token: 0x0400F029 RID: 61481
			public readonly string Id;

			// Token: 0x02003A3A RID: 14906
			[CompilerGenerated]
			[Serializable]
			public class Class1411
			{
				// Token: 0x06016008 RID: 90120 RVA: 0x002687E7 File Offset: 0x002669E7
				public bool method_0(Item subItem)
				{
					return !(subItem is StashItemClass);
				}

				// Token: 0x06016009 RID: 90121 RVA: 0x002687F5 File Offset: 0x002669F5
				public Profile.ETraderType method_1(KeyValuePair<MongoID, Profile.ETraderType> kvp)
				{
					return kvp.Value;
				}

				// Token: 0x0601600A RID: 90122 RVA: 0x002687FE File Offset: 0x002669FE
				public MongoID method_2(KeyValuePair<MongoID, Profile.ETraderType> kvp)
				{
					return kvp.Key;
				}

				// Token: 0x04012A68 RID: 76392
				public static readonly Profile.TraderInfo.Class1411 class1411_0 = new Profile.TraderInfo.Class1411();

				// Token: 0x04012A69 RID: 76393
				public static Func<Item, bool> func_0;
			}
		}

		// Token: 0x02002A37 RID: 10807
		public class FenceTraderInfo : Profile.TraderInfo
		{
			// Token: 0x17002FF8 RID: 12280
			// (get) Token: 0x0601292D RID: 76077 RVA: 0x00242101 File Offset: 0x00240301
			// (set) Token: 0x0601292E RID: 76078 RVA: 0x00242109 File Offset: 0x00240309
			public FenceLoyaltyLevel FenceLoyalty { get; set; }

			// Token: 0x17002FF9 RID: 12281
			// (get) Token: 0x0601292F RID: 76079 RVA: 0x00242112 File Offset: 0x00240312
			public int AvailableExitsCount
			{
				get
				{
					return this.FenceLoyalty.AvailableExits;
				}
			}

			// Token: 0x17002FFA RID: 12282
			// (get) Token: 0x06012930 RID: 76080 RVA: 0x0024211F File Offset: 0x0024031F
			public double FenceLoyaltyPriceModifier
			{
				get
				{
					return (double)this.FenceLoyalty.PriceModifier;
				}
			}

			// Token: 0x06012931 RID: 76081 RVA: 0x0024212D File Offset: 0x0024032D
			public override double ApplyPriceModifier(double basePrice)
			{
				basePrice = Math.Floor(basePrice * Math.Round(this.SellToTraderPriceModifier, 3));
				return Math.Floor(basePrice / Math.Round(this.FenceLoyaltyPriceModifier, 3));
			}

			// Token: 0x06012932 RID: 76082 RVA: 0x00242159 File Offset: 0x00240359
			public FenceTraderInfo(MongoID id, TraderInfoClass descriptor, Profile profile) : base(id, descriptor, profile.Info)
			{
				this.SessionCounters = profile.EftStats.SessionCounters;
				this.CharismaFenceDiscount = profile.Skills.CharismaEliteFenceRepPenaltyReduction;
			}

			// Token: 0x06012933 RID: 76083 RVA: 0x00242190 File Offset: 0x00240390
			public override void UpdateLevel()
			{
				this.FenceLoyalty = Singleton<BackendConfigSettingsClass>.Instance.FenceSettings.GetSettings(base.Standing);
				base.UpdateLevel();
			}

			// Token: 0x06012934 RID: 76084 RVA: 0x002421B3 File Offset: 0x002403B3
			public int NewExfiltrationPrice(int price)
			{
				return (int)(this.FenceLoyalty.ExfiltrationPriceModifier * (float)price);
			}

			// Token: 0x06012935 RID: 76085 RVA: 0x0068AFE8 File Offset: 0x006891E8
			public void AddStanding(double dif, EFenceStandingSource standingSource, bool charismaFenceDiscount = true)
			{
				bool flag;
				if (standingSource != EFenceStandingSource.ScavKill)
				{
					if (standingSource != EFenceStandingSource.BossKill)
					{
						flag = false;
						goto IL_13;
					}
				}
				flag = dif.Negative();
				IL_13:
				if (flag && charismaFenceDiscount)
				{
					dif *= (double)(1f - this.CharismaFenceDiscount);
					dif = Math.Floor(dif * 100.0) / 100.0;
				}
				if (standingSource == EFenceStandingSource.PmcBotKill)
				{
					dif *= (double)Singleton<BackendConfigSettingsClass>.Instance.FenceSettings.PmcBotKillStandingMultiplier;
				}
				base.SetStanding(base.Standing + dif);
				this.SessionCounters.AddDouble(dif, new object[]
				{
					CounterTag.FenceStanding,
					standingSource
				});
			}

			// Token: 0x06012936 RID: 76086 RVA: 0x002421C4 File Offset: 0x002403C4
			public override void SetStanding(double value)
			{
				base.SetStanding(value);
			}

			// Token: 0x0400F02D RID: 61485
			[NonSerialized]
			public SessionCountersClass SessionCounters;

			// Token: 0x0400F02E RID: 61486
			[NonSerialized]
			public float CharismaFenceDiscount;
		}

		// Token: 0x02002A38 RID: 10808
		[GAttribute29]
		public class GClass2208
		{
			// Token: 0x0400F02F RID: 61487
			[JsonProperty("unlockedProductionRecipe")]
			public List<MongoID> unlockedSchemeList = new List<MongoID>();
		}

		// Token: 0x02002A39 RID: 10809
		[GAttribute29]
		public class GClass2209
		{
			// Token: 0x0400F030 RID: 61488
			[JsonProperty("nextResetTime")]
			public int nextResetTime;

			// Token: 0x0400F031 RID: 61489
			[JsonProperty("remainingLimit")]
			public int remainingLimit;

			// Token: 0x0400F032 RID: 61490
			[JsonProperty("totalLimit")]
			public int totalLimit;

			// Token: 0x0400F033 RID: 61491
			[JsonProperty("resetInterval")]
			public int resetInterval;
		}

		// Token: 0x02002A3A RID: 10810
		[CompilerGenerated]
		[Serializable]
		public class Class1412
		{
			// Token: 0x0601293B RID: 76091 RVA: 0x002421FC File Offset: 0x002403FC
			public GClass2660 method_0(KeyValuePair<MongoID, int> data)
			{
				return new GClass2660(data.Key, data.Value);
			}

			// Token: 0x0601293C RID: 76092 RVA: 0x00242211 File Offset: 0x00240411
			public MongoID method_1(KeyValuePair<MongoID, GClass2227> counter)
			{
				return counter.Key;
			}

			// Token: 0x0601293D RID: 76093 RVA: 0x0024221A File Offset: 0x0024041A
			public TaskConditionCounterClass method_2(KeyValuePair<MongoID, GClass2227> counter)
			{
				return new TaskConditionCounterClass(counter.Value);
			}

			// Token: 0x0601293E RID: 76094 RVA: 0x00242228 File Offset: 0x00240428
			public SkillBonusAbstractClass method_3(ProfileBonusesClass bonus)
			{
				return bonus.ToBonus();
			}

			// Token: 0x0601293F RID: 76095 RVA: 0x00242230 File Offset: 0x00240430
			public ItemTemplate method_4(Item x)
			{
				return x.Template;
			}

			// Token: 0x0400F034 RID: 61492
			public static readonly Profile.Class1412 class1412_0 = new Profile.Class1412();

			// Token: 0x0400F035 RID: 61493
			public static Func<KeyValuePair<MongoID, int>, GClass2660> func_0;

			// Token: 0x0400F036 RID: 61494
			public static Func<KeyValuePair<MongoID, GClass2227>, MongoID> func_1;

			// Token: 0x0400F037 RID: 61495
			public static Func<KeyValuePair<MongoID, GClass2227>, TaskConditionCounterClass> func_2;

			// Token: 0x0400F038 RID: 61496
			public static Func<ProfileBonusesClass, SkillBonusAbstractClass> func_3;

			// Token: 0x0400F039 RID: 61497
			public static Func<Item, ItemTemplate> func_4;
		}

		// Token: 0x02002A3B RID: 10811
		[CompilerGenerated]
		public class Class1413
		{
			// Token: 0x06012941 RID: 76097 RVA: 0x00242240 File Offset: 0x00240440
			public void method_0()
			{
				Action<Profile.TraderInfo> onTraderLoyaltyChanged = this.profile_0.OnTraderLoyaltyChanged;
				if (onTraderLoyaltyChanged == null)
				{
					return;
				}
				onTraderLoyaltyChanged(this.traderInfo);
			}

			// Token: 0x06012942 RID: 76098 RVA: 0x0024225D File Offset: 0x0024045D
			public void method_1()
			{
				Action<Profile.TraderInfo> onTraderStandingChanged = this.profile_0.OnTraderStandingChanged;
				if (onTraderStandingChanged == null)
				{
					return;
				}
				onTraderStandingChanged(this.traderInfo);
			}

			// Token: 0x0400F03A RID: 61498
			public Profile.TraderInfo traderInfo;

			// Token: 0x0400F03B RID: 61499
			public Profile profile_0;
		}
	}
}
