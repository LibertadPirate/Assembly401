using System;
using System.Collections.Generic;
using System.Linq;
using Comfort.Common;
using JetBrains.Annotations;
using JsonType;
using Newtonsoft.Json;

namespace EFT.InventoryLogic
{
	// Token: 0x020019AA RID: 6570
	public class ItemTemplate : IUnlootableComponentTemplate, IAnimationVariantsComponentTemplate, IItemTemplate
	{
		// Token: 0x17002120 RID: 8480
		// (get) Token: 0x0600C9B4 RID: 51636 RVA: 0x001FD298 File Offset: 0x001FB498
		public string ShortNameLocalizationKey
		{
			get
			{
				return this._id + " ShortName";
			}
		}

		// Token: 0x17002121 RID: 8481
		// (get) Token: 0x0600C9B5 RID: 51637 RVA: 0x001FD2AF File Offset: 0x001FB4AF
		public string NameLocalizationKey
		{
			get
			{
				return this._id + " Name";
			}
		}

		// Token: 0x17002122 RID: 8482
		// (get) Token: 0x0600C9B6 RID: 51638 RVA: 0x001FD2C6 File Offset: 0x001FB4C6
		public string DescriptionLocalizationKey
		{
			get
			{
				return this._id + " Description";
			}
		}

		// Token: 0x17002123 RID: 8483
		// (get) Token: 0x0600C9B7 RID: 51639 RVA: 0x001FD2DD File Offset: 0x001FB4DD
		public virtual IEnumerable<ResourceKey> AllResources
		{
			get
			{
				if (string.IsNullOrEmpty(this.Prefab.path))
				{
					yield break;
				}
				yield return this.Prefab;
				if (string.IsNullOrEmpty(this.UsePrefab.path))
				{
					yield break;
				}
				yield return this.UsePrefab;
				yield break;
			}
		}

		// Token: 0x17002124 RID: 8484
		// (get) Token: 0x0600C9B8 RID: 51640 RVA: 0x00555160 File Offset: 0x00553360
		public ExtraSize ExtraSize
		{
			get
			{
				return new ExtraSize
				{
					Left = (this.ExtraSizeForceAdd ? 0 : this.ExtraSizeLeft),
					Right = (this.ExtraSizeForceAdd ? 0 : this.ExtraSizeRight),
					Up = (this.ExtraSizeForceAdd ? 0 : this.ExtraSizeUp),
					Down = (this.ExtraSizeForceAdd ? 0 : this.ExtraSizeDown),
					ForcedLeft = (this.ExtraSizeForceAdd ? this.ExtraSizeLeft : 0),
					ForcedRight = (this.ExtraSizeForceAdd ? this.ExtraSizeRight : 0),
					ForcedUp = (this.ExtraSizeForceAdd ? this.ExtraSizeUp : 0),
					ForcedDown = (this.ExtraSizeForceAdd ? this.ExtraSizeDown : 0)
				};
			}
		}

		// Token: 0x17002125 RID: 8485
		// (get) Token: 0x0600C9B9 RID: 51641 RVA: 0x001FD2ED File Offset: 0x001FB4ED
		public string SlotName
		{
			get
			{
				return this.UnlootableFromSlot;
			}
		}

		// Token: 0x17002126 RID: 8486
		// (get) Token: 0x0600C9BA RID: 51642 RVA: 0x001FD2F5 File Offset: 0x001FB4F5
		public EPlayerSideMask Side
		{
			get
			{
				return this.UnlootableFromSide;
			}
		}

		// Token: 0x17002127 RID: 8487
		// (get) Token: 0x0600C9BB RID: 51643 RVA: 0x001FD2FD File Offset: 0x001FB4FD
		public int AnimationVariantsNumber
		{
			get
			{
				return this.AnimationVariantsNumber;
			}
		}

		// Token: 0x17002128 RID: 8488
		// (get) Token: 0x0600C9BC RID: 51644 RVA: 0x001FD305 File Offset: 0x001FB505
		// (set) Token: 0x0600C9BD RID: 51645 RVA: 0x001FD30D File Offset: 0x001FB50D
		public MongoID _id { get; set; }

		// Token: 0x17002129 RID: 8489
		// (get) Token: 0x0600C9BE RID: 51646 RVA: 0x001FD316 File Offset: 0x001FB516
		// (set) Token: 0x0600C9BF RID: 51647 RVA: 0x001FD31E File Offset: 0x001FB51E
		public string _name { get; set; }

		// Token: 0x1700212A RID: 8490
		// (get) Token: 0x0600C9C0 RID: 51648 RVA: 0x001FD327 File Offset: 0x001FB527
		// (set) Token: 0x0600C9C1 RID: 51649 RVA: 0x001FD32F File Offset: 0x001FB52F
		[JsonProperty("_parent")]
		public MongoID? ParentId { get; set; }

		// Token: 0x1700212B RID: 8491
		// (get) Token: 0x0600C9C2 RID: 51650 RVA: 0x001FD338 File Offset: 0x001FB538
		// (set) Token: 0x0600C9C3 RID: 51651 RVA: 0x001FD340 File Offset: 0x001FB540
		public NodeType _type { get; set; }

		// Token: 0x1700212C RID: 8492
		// (get) Token: 0x0600C9C4 RID: 51652 RVA: 0x00555238 File Offset: 0x00553438
		public string StringId
		{
			get
			{
				return this._id.ToString();
			}
		}

		// Token: 0x1700212D RID: 8493
		// (get) Token: 0x0600C9C5 RID: 51653 RVA: 0x0055525C File Offset: 0x0055345C
		[JsonIgnore]
		public IReadOnlyList<ItemTemplate> CompatibleItems
		{
			get
			{
				if (this.CompatibleItems_1 != null)
				{
					return this.CompatibleItems_1;
				}
				Dictionary<ItemTemplate, ItemTemplate[]> allChildrenDict = new Dictionary<ItemTemplate, ItemTemplate[]>();
				ItemFactoryClass instance = Singleton<ItemFactoryClass>.Instance;
				IEnumerable<ItemTemplate> allCompatibleTemplates = GClass1408.GetAllCompatibleTemplates(new ItemTemplate[]
				{
					instance.ItemTemplates[this._id]
				}, allChildrenDict);
				this.CompatibleItems_1 = allCompatibleTemplates.ToList<ItemTemplate>();
				return this.CompatibleItems_1;
			}
		}

		// Token: 0x1700212E RID: 8494
		// (get) Token: 0x0600C9C6 RID: 51654 RVA: 0x001FD349 File Offset: 0x001FB549
		[JsonIgnore]
		public IReadOnlyList<ItemTemplate> Children
		{
			get
			{
				return this.Children_1;
			}
		}

		// Token: 0x1700212F RID: 8495
		// (get) Token: 0x0600C9C7 RID: 51655 RVA: 0x001FD351 File Offset: 0x001FB551
		// (set) Token: 0x0600C9C8 RID: 51656 RVA: 0x001FD359 File Offset: 0x001FB559
		[JsonIgnore]
		public ItemTemplate Parent { get; set; }

		// Token: 0x0600C9C9 RID: 51657 RVA: 0x001FD362 File Offset: 0x001FB562
		[JsonConstructor]
		public ItemTemplate()
		{
		}

		// Token: 0x0600C9CA RID: 51658 RVA: 0x001FD37C File Offset: 0x001FB57C
		public ItemTemplate(MongoID id)
		{
			this._id = id;
		}

		// Token: 0x0600C9CB RID: 51659 RVA: 0x001FD39D File Offset: 0x001FB59D
		public virtual void OnInit()
		{
		}

		// Token: 0x0600C9CC RID: 51660 RVA: 0x001FD39F File Offset: 0x001FB59F
		public void AddChild(ItemTemplate template)
		{
			if (this.Children_1 == null)
			{
				this.Children_1 = new List<ItemTemplate>(3);
			}
			this.Children_1.Add(template);
			template.Parent = this;
		}

		// Token: 0x0600C9CD RID: 51661 RVA: 0x005552B8 File Offset: 0x005534B8
		public bool IsChildOf(string parentTemplateId)
		{
			for (ItemTemplate parent = this.Parent; parent != null; parent = parent.Parent)
			{
				if (parent._id == parentTemplateId)
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x0600C9CE RID: 51662 RVA: 0x001FD3C8 File Offset: 0x001FB5C8
		public virtual List<IItemComponent> CreateReadonlyComponentsCollection()
		{
			return new List<IItemComponent>();
		}

		// Token: 0x0600C9CF RID: 51663 RVA: 0x005552F0 File Offset: 0x005534F0
		[NotNull]
		public List<IItemComponent> GetReadonlyComponents()
		{
			List<IItemComponent> result;
			if ((result = this.ReadonlyComponents) == null)
			{
				result = (this.ReadonlyComponents = this.CreateReadonlyComponentsCollection());
			}
			return result;
		}

		// Token: 0x04009DDB RID: 40411
		public string Name;

		// Token: 0x04009DDC RID: 40412
		public string ShortName;

		// Token: 0x04009DDD RID: 40413
		public string Description;

		// Token: 0x04009DDE RID: 40414
		public float Weight;

		// Token: 0x04009DDF RID: 40415
		public bool ExaminedByDefault;

		// Token: 0x04009DE0 RID: 40416
		public float ExamineTime;

		// Token: 0x04009DE1 RID: 40417
		public bool QuestItem;

		// Token: 0x04009DE2 RID: 40418
		public TaxonomyColor BackgroundColor;

		// Token: 0x04009DE3 RID: 40419
		public int Width;

		// Token: 0x04009DE4 RID: 40420
		public int Height;

		// Token: 0x04009DE5 RID: 40421
		public int ExtraSizeLeft;

		// Token: 0x04009DE6 RID: 40422
		public int ExtraSizeRight;

		// Token: 0x04009DE7 RID: 40423
		public int ExtraSizeUp;

		// Token: 0x04009DE8 RID: 40424
		public int ExtraSizeDown;

		// Token: 0x04009DE9 RID: 40425
		public bool ExtraSizeForceAdd;

		// Token: 0x04009DEA RID: 40426
		public int StackMaxSize;

		// Token: 0x04009DEB RID: 40427
		public int StackObjectsCount;

		// Token: 0x04009DEC RID: 40428
		public int CreditsPrice;

		// Token: 0x04009DED RID: 40429
		public string ItemSound;

		// Token: 0x04009DEE RID: 40430
		public ResourceKey Prefab;

		// Token: 0x04009DEF RID: 40431
		public ResourceKey UsePrefab;

		// Token: 0x04009DF0 RID: 40432
		public ELootRarity Rarity;

		// Token: 0x04009DF1 RID: 40433
		public EItemDropSoundType DropSoundType;

		// Token: 0x04009DF2 RID: 40434
		public float SpawnChance;

		// Token: 0x04009DF3 RID: 40435
		public bool NotShownInSlot;

		// Token: 0x04009DF4 RID: 40436
		public int LootExperience;

		// Token: 0x04009DF5 RID: 40437
		public bool HideEntrails;

		// Token: 0x04009DF6 RID: 40438
		public int ExamineExperience;

		// Token: 0x04009DF7 RID: 40439
		public int RepairCost;

		// Token: 0x04009DF8 RID: 40440
		public int RepairSpeed;

		// Token: 0x04009DF9 RID: 40441
		public bool MergesWithChildren;

		// Token: 0x04009DFA RID: 40442
		public bool CanSellOnRagfair;

		// Token: 0x04009DFB RID: 40443
		public bool CanRequireOnRagfair;

		// Token: 0x04009DFC RID: 40444
		public string[] ConflictingItems;

		// Token: 0x04009DFD RID: 40445
		public int AnimationVariantsNumber;

		// Token: 0x04009DFE RID: 40446
		public float RagFairCommissionModifier = 1f;

		// Token: 0x04009DFF RID: 40447
		public bool IsAlwaysAvailableForInsurance;

		// Token: 0x04009E00 RID: 40448
		public bool InsuranceDisabled;

		// Token: 0x04009E01 RID: 40449
		public int DiscardLimit = -1;

		// Token: 0x04009E02 RID: 40450
		public bool Unlootable;

		// Token: 0x04009E03 RID: 40451
		public bool IsUnremovable;

		// Token: 0x04009E04 RID: 40452
		public bool IsSpecialSlotOnly;

		// Token: 0x04009E05 RID: 40453
		public bool IsSecretExitRequirement;

		// Token: 0x04009E06 RID: 40454
		public bool LeftHandItem;

		// Token: 0x04009E07 RID: 40455
		public string UnlootableFromSlot;

		// Token: 0x04009E08 RID: 40456
		public EPlayerSideMask UnlootableFromSide;

		// Token: 0x04009E0D RID: 40461
		[NonSerialized]
		public List<IItemComponent> ReadonlyComponents;

		// Token: 0x04009E0E RID: 40462
		[NonSerialized]
		public List<ItemTemplate> Children_1;

		// Token: 0x04009E0F RID: 40463
		[JsonIgnore]
		[NonSerialized]
		public IReadOnlyList<ItemTemplate> CompatibleItems_1;

		// Token: 0x02003135 RID: 12597
		public class GClass1868 : GClass1867<ItemTemplate, string>
		{
			// Token: 0x06013F4F RID: 81743 RVA: 0x00250D3C File Offset: 0x0024EF3C
			public override string TypeToKey(Type serializedType)
			{
				return TemplateIdToObjectMappingsClass.BackwardTypeTable[serializedType];
			}

			// Token: 0x06013F50 RID: 81744 RVA: 0x006DF954 File Offset: 0x006DDB54
			public override Type KeyToType(string serializedType)
			{
				NodeType type = this._type;
				Type result;
				if (type != NodeType.Item)
				{
					if (type != NodeType.Node)
					{
						throw new ArgumentException("_type has unexpected value: " + this._type.ToString());
					}
					if (!TemplateIdToObjectMappingsClass.TemplateTypeTable.TryGetValue(this._id, out result))
					{
						throw new Exception("No C# type for taxonomy node with id " + this._id + " found. Node name: " + this._name);
					}
				}
				else if (!TemplateIdToObjectMappingsClass.TemplateTypeTable.TryGetValue(serializedType, out result))
				{
					throw new Exception("No C# type for taxonomy item with id " + serializedType + " found. Item name: " + this._name);
				}
				return result;
			}

			// Token: 0x06013F51 RID: 81745 RVA: 0x006DF9F4 File Offset: 0x006DDBF4
			public override ItemTemplate Deserialize(JsonReader reader, Type objectType, JsonSerializer serializer)
			{
				ItemTemplate itemTemplate = base.Deserialize(reader, objectType, serializer);
				itemTemplate._id = this._id;
				itemTemplate._name = this._name;
				itemTemplate._type = this._type;
				if (!this._parent.IsNullOrEmpty())
				{
					itemTemplate.ParentId = this._parent;
				}
				return itemTemplate;
			}

			// Token: 0x04010A54 RID: 68180
			public string _id;

			// Token: 0x04010A55 RID: 68181
			public string _name;

			// Token: 0x04010A56 RID: 68182
			public NodeType _type;

			// Token: 0x04010A57 RID: 68183
			public FlatItemsDataClass[] _items;
		}
	}
}
