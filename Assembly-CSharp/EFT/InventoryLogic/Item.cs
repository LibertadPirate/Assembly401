using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using Comfort.Common;
using JetBrains.Annotations;
using JsonType;

namespace EFT.InventoryLogic
{
	// Token: 0x020019AB RID: 6571
	public class Item
	{
		// Token: 0x17002130 RID: 8496
		// (get) Token: 0x0600C9D0 RID: 51664 RVA: 0x001FD3CF File Offset: 0x001FB5CF
		public string Name
		{
			get
			{
				return this.Template.NameLocalizationKey;
			}
		}

		// Token: 0x17002131 RID: 8497
		// (get) Token: 0x0600C9D1 RID: 51665 RVA: 0x001FD3DC File Offset: 0x001FB5DC
		public string ShortName
		{
			get
			{
				return this.Template.ShortNameLocalizationKey;
			}
		}

		// Token: 0x17002132 RID: 8498
		// (get) Token: 0x0600C9D2 RID: 51666 RVA: 0x001FD3E9 File Offset: 0x001FB5E9
		public string Description
		{
			get
			{
				return this.Template.DescriptionLocalizationKey;
			}
		}

		// Token: 0x17002133 RID: 8499
		// (get) Token: 0x0600C9D3 RID: 51667 RVA: 0x001FD3F6 File Offset: 0x001FB5F6
		public virtual float TotalWeight
		{
			get
			{
				return this.Weight * (float)((this.StackObjectsCount > 0) ? this.StackObjectsCount : 1);
			}
		}

		// Token: 0x17002134 RID: 8500
		// (get) Token: 0x0600C9D4 RID: 51668 RVA: 0x001FD412 File Offset: 0x001FB612
		public virtual float Weight
		{
			get
			{
				return this.Template.Weight;
			}
		}

		// Token: 0x17002135 RID: 8501
		// (get) Token: 0x0600C9D5 RID: 51669 RVA: 0x001FD41F File Offset: 0x001FB61F
		public bool ExaminedByDefault
		{
			get
			{
				return this.Template.ExaminedByDefault || this.Template.QuestItem;
			}
		}

		// Token: 0x17002136 RID: 8502
		// (get) Token: 0x0600C9D6 RID: 51670 RVA: 0x001FD43B File Offset: 0x001FB63B
		public float ExamineTime
		{
			get
			{
				return this.Template.ExamineTime;
			}
		}

		// Token: 0x17002137 RID: 8503
		// (get) Token: 0x0600C9D7 RID: 51671 RVA: 0x001FD448 File Offset: 0x001FB648
		public bool QuestItem
		{
			get
			{
				return this.Template.QuestItem;
			}
		}

		// Token: 0x17002138 RID: 8504
		// (get) Token: 0x0600C9D8 RID: 51672 RVA: 0x001FD455 File Offset: 0x001FB655
		public TaxonomyColor BackgroundColor
		{
			get
			{
				return this.Template.BackgroundColor;
			}
		}

		// Token: 0x17002139 RID: 8505
		// (get) Token: 0x0600C9D9 RID: 51673 RVA: 0x001FD462 File Offset: 0x001FB662
		public int StackMaxSize
		{
			get
			{
				return this.Template.StackMaxSize;
			}
		}

		// Token: 0x1700213A RID: 8506
		// (get) Token: 0x0600C9DA RID: 51674 RVA: 0x001FD46F File Offset: 0x001FB66F
		public string ItemSound
		{
			get
			{
				return this.Template.ItemSound;
			}
		}

		// Token: 0x1700213B RID: 8507
		// (get) Token: 0x0600C9DB RID: 51675 RVA: 0x001FD47C File Offset: 0x001FB67C
		public EItemDropSoundType DropSoundType
		{
			get
			{
				return this.Template.DropSoundType;
			}
		}

		// Token: 0x1700213C RID: 8508
		// (get) Token: 0x0600C9DC RID: 51676 RVA: 0x001FD489 File Offset: 0x001FB689
		public virtual ResourceKey Prefab
		{
			get
			{
				return this.Template.Prefab;
			}
		}

		// Token: 0x1700213D RID: 8509
		// (get) Token: 0x0600C9DD RID: 51677 RVA: 0x001FD496 File Offset: 0x001FB696
		public ResourceKey UsePrefab
		{
			get
			{
				return this.Template.UsePrefab;
			}
		}

		// Token: 0x1700213E RID: 8510
		// (get) Token: 0x0600C9DE RID: 51678 RVA: 0x001FD4A3 File Offset: 0x001FB6A3
		public bool NotShownInSlot
		{
			get
			{
				return this.Template.NotShownInSlot;
			}
		}

		// Token: 0x1700213F RID: 8511
		// (get) Token: 0x0600C9DF RID: 51679 RVA: 0x001FD4B0 File Offset: 0x001FB6B0
		public bool ShownInSlot
		{
			get
			{
				return !this.NotShownInSlot;
			}
		}

		// Token: 0x17002140 RID: 8512
		// (get) Token: 0x0600C9E0 RID: 51680 RVA: 0x001FD4BB File Offset: 0x001FB6BB
		public int LootExperience
		{
			get
			{
				return this.Template.LootExperience;
			}
		}

		// Token: 0x17002141 RID: 8513
		// (get) Token: 0x0600C9E1 RID: 51681 RVA: 0x001FD4C8 File Offset: 0x001FB6C8
		public bool HideEntrails
		{
			get
			{
				return this.Template.HideEntrails;
			}
		}

		// Token: 0x17002142 RID: 8514
		// (get) Token: 0x0600C9E2 RID: 51682 RVA: 0x001FD4D5 File Offset: 0x001FB6D5
		public int ExamineExperience
		{
			get
			{
				return this.Template.ExamineExperience;
			}
		}

		// Token: 0x17002143 RID: 8515
		// (get) Token: 0x0600C9E3 RID: 51683 RVA: 0x001FD4E2 File Offset: 0x001FB6E2
		public int RepairCost
		{
			get
			{
				return this.Template.RepairCost;
			}
		}

		// Token: 0x17002144 RID: 8516
		// (get) Token: 0x0600C9E4 RID: 51684 RVA: 0x001FD4EF File Offset: 0x001FB6EF
		public int RepairSpeed
		{
			get
			{
				return this.Template.RepairSpeed;
			}
		}

		// Token: 0x17002145 RID: 8517
		// (get) Token: 0x0600C9E5 RID: 51685 RVA: 0x001FD4FC File Offset: 0x001FB6FC
		public virtual bool MergesWithChildren
		{
			get
			{
				return this.Template.MergesWithChildren;
			}
		}

		// Token: 0x17002146 RID: 8518
		// (get) Token: 0x0600C9E6 RID: 51686 RVA: 0x001FD509 File Offset: 0x001FB709
		public virtual bool CanSellOnRagfair
		{
			get
			{
				return this.Template.CanSellOnRagfair;
			}
		}

		// Token: 0x17002147 RID: 8519
		// (get) Token: 0x0600C9E7 RID: 51687 RVA: 0x001FD516 File Offset: 0x001FB716
		public bool CanRequireOnRagfair
		{
			get
			{
				return this.Template.CanRequireOnRagfair;
			}
		}

		// Token: 0x17002148 RID: 8520
		// (get) Token: 0x0600C9E8 RID: 51688 RVA: 0x001FD523 File Offset: 0x001FB723
		public string[] ConflictingItems
		{
			get
			{
				return this.Template.ConflictingItems;
			}
		}

		// Token: 0x17002149 RID: 8521
		// (get) Token: 0x0600C9E9 RID: 51689 RVA: 0x001FD530 File Offset: 0x001FB730
		public bool IsUnremovable
		{
			get
			{
				return this.Template.IsUnremovable;
			}
		}

		// Token: 0x1700214A RID: 8522
		// (get) Token: 0x0600C9EA RID: 51690 RVA: 0x001FD53D File Offset: 0x001FB73D
		public bool IsSpecialSlotOnly
		{
			get
			{
				return this.Template.IsSpecialSlotOnly;
			}
		}

		// Token: 0x1700214B RID: 8523
		// (get) Token: 0x0600C9EB RID: 51691 RVA: 0x001FD54A File Offset: 0x001FB74A
		public bool CanSellOnRagfairRaidRelated
		{
			get
			{
				return this.MarkedAsSpawnedInSession;
			}
		}

		// Token: 0x1700214C RID: 8524
		// (get) Token: 0x0600C9EC RID: 51692 RVA: 0x001FD552 File Offset: 0x001FB752
		public bool IsSecretExitRequirement
		{
			get
			{
				return this.Template.IsSecretExitRequirement;
			}
		}

		// Token: 0x1700214D RID: 8525
		// (get) Token: 0x0600C9ED RID: 51693 RVA: 0x001FD55F File Offset: 0x001FB75F
		public bool LeftHandItem
		{
			get
			{
				return this.Template.LeftHandItem;
			}
		}

		// Token: 0x1700214E RID: 8526
		// (get) Token: 0x0600C9EE RID: 51694 RVA: 0x001FD56C File Offset: 0x001FB76C
		public int? DiscardLimit { get; }

		// Token: 0x1700214F RID: 8527
		// (get) Token: 0x0600C9EF RID: 51695 RVA: 0x001FD574 File Offset: 0x001FB774
		public bool IsEmptyStack
		{
			get
			{
				return this.StackObjectsCount <= 0;
			}
		}

		// Token: 0x0600C9F0 RID: 51696 RVA: 0x00555318 File Offset: 0x00553518
		public Item(string id, ItemTemplate template)
		{
			this.Template = template;
			this.Id = id;
			if (this.Template.DiscardLimit >= 0)
			{
				BackendConfigSettingsClass instance = Singleton<BackendConfigSettingsClass>.Instance;
				if (instance != null && instance.DiscardLimitsEnabled)
				{
					this.DiscardLimit = new int?(this.Template.DiscardLimit);
				}
			}
			this.StackObjectsCount = template.StackObjectsCount;
			if (template.Unlootable)
			{
				this.Components.Add(new UnlootableComponent(this, template));
			}
			if (template.AnimationVariantsNumber > 0)
			{
				this.Components.Add(new AnimationVariantsComponent(this, template));
			}
			if (template.IsSecretExitRequirement)
			{
				this.Components.Add(new SecretExitRequirementComponent(this));
			}
			if (!string.IsNullOrEmpty(this.method_2()))
			{
				List<ItemAttributeClass> attributes = this.Attributes;
				ItemAttributeClass itemAttributeClass = new ItemAttributeClass(EItemAttributeId.Size);
				itemAttributeClass.Name = EItemAttributeId.Size.GetName();
				itemAttributeClass.Base = new Func<float>(Item.Class2352.class2352_0.method_0);
				itemAttributeClass.StringValue = new Func<string>(this.method_2);
				itemAttributeClass.DisplayType = new Func<EItemAttributeDisplayType>(Item.Class2352.class2352_0.method_1);
				attributes.Add(itemAttributeClass);
			}
			if (this.DiscardLimit != null)
			{
				List<ItemAttributeClass> attributes2 = this.Attributes;
				ItemAttributeClass itemAttributeClass2 = new ItemAttributeClass(EItemAttributeId.LimitedDiscard);
				itemAttributeClass2.Name = EItemAttributeId.LimitedDiscard.GetName();
				itemAttributeClass2.Base = new Func<float>(this.method_3);
				itemAttributeClass2.StringValue = new Func<string>(this.method_4);
				itemAttributeClass2.FullStringValue = new Func<string>(Item.Class2352.class2352_0.method_2);
				itemAttributeClass2.DisplayType = new Func<EItemAttributeDisplayType>(Item.Class2352.class2352_0.method_3);
				attributes2.Add(itemAttributeClass2);
			}
		}

		// Token: 0x0600C9F1 RID: 51697 RVA: 0x00555528 File Offset: 0x00553728
		public GStruct155 CheckAction([CanBeNull] ItemAddress location)
		{
			if (this.CurrentAddress == null)
			{
				return default(GStruct155);
			}
			LockableComponent itemComponent;
			if (!this.CheckForLockable(out itemComponent))
			{
				return new InteractionsHandlerClass.GClass1593(itemComponent);
			}
			if (location != null && !location.Container.ParentItem.CheckForLockable(out itemComponent))
			{
				return new InteractionsHandlerClass.GClass1593(itemComponent);
			}
			if (this.Parent != location && location != null)
			{
				IItemOwner owner = location.GetOwner();
				if (owner != null)
				{
					GStruct155 result = owner.CheckItemAction(this, location);
					if (result.Failed)
					{
						return result;
					}
				}
			}
			return this.Parent.GetOwner().CheckItemAction(this, location);
		}

		// Token: 0x0600C9F2 RID: 51698 RVA: 0x005555BC File Offset: 0x005537BC
		public string method_0(int down, int up, int left, int right)
		{
			string text = string.Empty;
			if (left > 0)
			{
				text = string.Concat(new string[]
				{
					text,
					"LEFT: ".Localized(null),
					"+",
					left.ToString(),
					" "
				});
			}
			if (right > 0)
			{
				text = string.Concat(new string[]
				{
					text,
					"RIGHT: ".Localized(null),
					"+",
					right.ToString(),
					" "
				});
			}
			if (down > 0)
			{
				text = string.Concat(new string[]
				{
					text,
					"DOWN: ".Localized(null),
					"+",
					down.ToString(),
					" "
				});
			}
			if (up > 0)
			{
				text = string.Concat(new string[]
				{
					text,
					"UP: ".Localized(null),
					"+",
					up.ToString(),
					" "
				});
			}
			return text;
		}

		// Token: 0x0600C9F3 RID: 51699 RVA: 0x001FD582 File Offset: 0x001FB782
		public virtual XYCellSizeStruct CalculateCellSize()
		{
			return new XYCellSizeStruct(this.Width, this.Height);
		}

		// Token: 0x0600C9F4 RID: 51700 RVA: 0x005556C4 File Offset: 0x005538C4
		public XYCellSizeStruct CalculateRotatedSize(ItemRotation rotation)
		{
			XYCellSizeStruct xycellSizeStruct = this.CalculateCellSize();
			return new XYCellSizeStruct((rotation == ItemRotation.Horizontal) ? xycellSizeStruct.X : xycellSizeStruct.Y, (rotation == ItemRotation.Horizontal) ? xycellSizeStruct.Y : xycellSizeStruct.X);
		}

		// Token: 0x0600C9F5 RID: 51701 RVA: 0x00555700 File Offset: 0x00553900
		public bool IsArmorMod()
		{
			ArmorComponent itemComponent = this.GetItemComponent<ArmorComponent>();
			if (itemComponent != null)
			{
				if (itemComponent.ArmorColliders.Any(new Func<EBodyPartColliderType, bool>(Item.Class2352.class2352_0.method_4)))
				{
					return this.GetItemComponent<HelmetComponent>() == null;
				}
			}
			return false;
		}

		// Token: 0x17002150 RID: 8528
		// (get) Token: 0x0600C9F6 RID: 51702 RVA: 0x001FD595 File Offset: 0x001FB795
		public static IEqualityComparer<Item> IEqualityComparer_0 { get; } = new Item.Class2351();

		// Token: 0x17002151 RID: 8529
		// (get) Token: 0x0600C9F7 RID: 51703 RVA: 0x001FD59C File Offset: 0x001FB79C
		public string Id { get; }

		// Token: 0x17002152 RID: 8530
		// (get) Token: 0x0600C9F8 RID: 51704 RVA: 0x001FD5A4 File Offset: 0x001FB7A4
		public virtual int Width
		{
			get
			{
				return this.Template.Width;
			}
		}

		// Token: 0x17002153 RID: 8531
		// (get) Token: 0x0600C9F9 RID: 51705 RVA: 0x001FD5B1 File Offset: 0x001FB7B1
		public virtual int Height
		{
			get
			{
				return this.Template.Height;
			}
		}

		// Token: 0x17002154 RID: 8532
		// (get) Token: 0x0600C9FA RID: 51706 RVA: 0x001FD5BE File Offset: 0x001FB7BE
		// (set) Token: 0x0600C9FB RID: 51707 RVA: 0x001FD5C6 File Offset: 0x001FB7C6
		[CanBeNull]
		public ItemAddress CurrentAddress { get; set; }

		// Token: 0x17002155 RID: 8533
		// (get) Token: 0x0600C9FC RID: 51708 RVA: 0x001FD5CF File Offset: 0x001FB7CF
		public ItemAddress Parent
		{
			get
			{
				ItemAddress currentAddress = this.CurrentAddress;
				if (currentAddress == null)
				{
					throw new Exception("Trying to get parent of an item that doesn't have a parent: " + this.ShortName.Localized(null));
				}
				return currentAddress;
			}
		}

		// Token: 0x17002156 RID: 8534
		// (get) Token: 0x0600C9FD RID: 51709 RVA: 0x001FD5F7 File Offset: 0x001FB7F7
		public IItemOwner Owner
		{
			get
			{
				ItemAddress currentAddress = this.CurrentAddress;
				if (currentAddress == null)
				{
					return null;
				}
				return currentAddress.GetOwnerOrNull();
			}
		}

		// Token: 0x17002157 RID: 8535
		// (get) Token: 0x0600C9FE RID: 51710 RVA: 0x001FD60A File Offset: 0x001FB80A
		public virtual ItemTemplate Template { get; }

		// Token: 0x17002158 RID: 8536
		// (get) Token: 0x0600C9FF RID: 51711 RVA: 0x001FD612 File Offset: 0x001FB812
		public virtual bool IsContainer
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17002159 RID: 8537
		// (get) Token: 0x0600CA00 RID: 51712 RVA: 0x001FD615 File Offset: 0x001FB815
		public virtual bool CanBePickedUp
		{
			get
			{
				return true;
			}
		}

		// Token: 0x1700215A RID: 8538
		// (get) Token: 0x0600CA01 RID: 51713 RVA: 0x001FD618 File Offset: 0x001FB818
		public MongoID TemplateId
		{
			get
			{
				return this.Template._id;
			}
		}

		// Token: 0x1700215B RID: 8539
		// (get) Token: 0x0600CA02 RID: 51714 RVA: 0x001FD625 File Offset: 0x001FB825
		public string StringTemplateId
		{
			get
			{
				return this.TemplateId;
			}
		}

		// Token: 0x1700215C RID: 8540
		// (get) Token: 0x0600CA03 RID: 51715 RVA: 0x001FD632 File Offset: 0x001FB832
		// (set) Token: 0x0600CA04 RID: 51716 RVA: 0x001FD63A File Offset: 0x001FB83A
		[DefaultValue(false)]
		[GAttribute25]
		public virtual bool SpawnedInSession { get; set; }

		// Token: 0x1700215D RID: 8541
		// (get) Token: 0x0600CA05 RID: 51717 RVA: 0x001FD643 File Offset: 0x001FB843
		public virtual bool MarkedAsSpawnedInSession
		{
			get
			{
				return this.SpawnedInSession;
			}
		}

		// Token: 0x1700215E RID: 8542
		// (get) Token: 0x0600CA06 RID: 51718 RVA: 0x001FD64B File Offset: 0x001FB84B
		public virtual bool ImportantForCheckSpawnedInSession
		{
			get
			{
				return true;
			}
		}

		// Token: 0x1700215F RID: 8543
		// (get) Token: 0x0600CA07 RID: 51719 RVA: 0x00555750 File Offset: 0x00553950
		public bool LimitedDiscard
		{
			get
			{
				return !this.SpawnedInSession && this.DiscardLimit != null;
			}
		}

		// Token: 0x0600CA08 RID: 51720 RVA: 0x00555778 File Offset: 0x00553978
		public void RaiseRefreshEvent(bool refreshIcon = false, bool checkMagazine = true)
		{
			IItemOwner owner = this.Owner;
			if (owner == null)
			{
				return;
			}
			owner.RaiseEvent(new GEventArgs18(this, this.Parent.Container, refreshIcon, checkMagazine));
			foreach (Item item in this.GetAllParentItems(true))
			{
				owner.RaiseEvent(new GEventArgs18(item, item.Parent.Container, refreshIcon, checkMagazine));
			}
		}

		// Token: 0x0600CA09 RID: 51721 RVA: 0x001FD64E File Offset: 0x001FB84E
		public T GetTemplate<T>() where T : ItemTemplate
		{
			return (T)((object)this.Template);
		}

		// Token: 0x0600CA0A RID: 51722 RVA: 0x001FD65B File Offset: 0x001FB85B
		public bool TryGetItemComponent<T>(out T component) where T : class, IItemComponent
		{
			component = this.GetItemComponent<T>();
			return component != null;
		}

		// Token: 0x0600CA0B RID: 51723 RVA: 0x00555800 File Offset: 0x00553A00
		public bool method_1<T>(Item item, Func<T, T, bool> comparator) where T : class, IItemComponent
		{
			T t;
			T arg;
			return this.TryGetItemComponent<T>(out t) == item.TryGetItemComponent<T>(out arg) && (t == null || comparator(t, arg));
		}

		// Token: 0x0600CA0C RID: 51724 RVA: 0x00555834 File Offset: 0x00553A34
		[CanBeNull]
		public T GetItemComponent<T>() where T : class, IItemComponent
		{
			foreach (IItemComponent itemComponent in this.Components)
			{
				T t = itemComponent as T;
				if (t != null)
				{
					return t;
				}
			}
			foreach (IItemComponent itemComponent2 in this.Template.GetReadonlyComponents())
			{
				T t2 = itemComponent2 as T;
				if (t2 != null)
				{
					return t2;
				}
			}
			return default(T);
		}

		// Token: 0x0600CA0D RID: 51725 RVA: 0x005558FC File Offset: 0x00553AFC
		public virtual GClass1802 GetInfo()
		{
			XYCellSizeStruct xycellSizeStruct = this.CalculateCellSize();
			return new GClass1802(this.Id, xycellSizeStruct.X, xycellSizeStruct.Y, this.TotalWeight, this.GetHashSum());
		}

		// Token: 0x0600CA0E RID: 51726 RVA: 0x00555938 File Offset: 0x00553B38
		public override string ToString()
		{
			if (this.ToStringCache == null)
			{
				this.ToStringCache = string.Concat(new string[]
				{
					"item ",
					this.Template._name,
					" (id: ",
					this.Id,
					")"
				});
			}
			return this.ToStringCache;
		}

		// Token: 0x0600CA0F RID: 51727 RVA: 0x00555994 File Offset: 0x00553B94
		public string ToFullString()
		{
			string text = string.Format("{0} {1}, Address: {2}, ID: {3}", new object[]
			{
				this.Template._name,
				this.Template._id,
				this.CurrentAddress,
				this.Id
			});
			if (this.StackObjectsCount > 1)
			{
				text += string.Format(", Stack: {0}", this.StackObjectsCount);
			}
			return text;
		}

		// Token: 0x0600CA10 RID: 51728 RVA: 0x001FD677 File Offset: 0x001FB877
		public virtual int GetHashSum()
		{
			return (16 + this.StackObjectsCount) * 23 + this.Id.GetHashCode();
		}

		// Token: 0x0600CA11 RID: 51729 RVA: 0x001FD691 File Offset: 0x001FB891
		[CanBeNull]
		public virtual MagazineItemClass GetCurrentMagazine()
		{
			return null;
		}

		// Token: 0x0600CA12 RID: 51730 RVA: 0x00555A0C File Offset: 0x00553C0C
		public virtual bool Compare(Item item)
		{
			if (this == item)
			{
				return true;
			}
			if (this.TemplateId != item.TemplateId)
			{
				return false;
			}
			if (!this.method_1<DogtagComponent>(item, new Func<DogtagComponent, DogtagComponent, bool>(Item.Class2352.class2352_0.method_5)))
			{
				return false;
			}
			if (!this.method_1<RepairableComponent>(item, new Func<RepairableComponent, RepairableComponent, bool>(Item.Class2352.class2352_0.method_6)))
			{
				return false;
			}
			if (!this.method_1<MedKitComponent>(item, new Func<MedKitComponent, MedKitComponent, bool>(Item.Class2352.class2352_0.method_7)))
			{
				return false;
			}
			if (!this.method_1<FoodDrinkComponent>(item, new Func<FoodDrinkComponent, FoodDrinkComponent, bool>(Item.Class2352.class2352_0.method_8)))
			{
				return false;
			}
			if (!this.method_1<KeyComponent>(item, new Func<KeyComponent, KeyComponent, bool>(Item.Class2352.class2352_0.method_9)))
			{
				return false;
			}
			if (!this.method_1<ResourceComponent>(item, new Func<ResourceComponent, ResourceComponent, bool>(Item.Class2352.class2352_0.method_10)))
			{
				return false;
			}
			if (!this.method_1<SideEffectComponent>(item, new Func<SideEffectComponent, SideEffectComponent, bool>(Item.Class2352.class2352_0.method_11)))
			{
				return false;
			}
			if (!this.method_1<RepairKitComponent>(item, new Func<RepairKitComponent, RepairKitComponent, bool>(Item.Class2352.class2352_0.method_12)))
			{
				return false;
			}
			if (!this.method_1<BuffComponent>(item, new Func<BuffComponent, BuffComponent, bool>(Item.Class2352.class2352_0.method_13)))
			{
				return false;
			}
			GClass3248 gclass = this as GClass3248;
			if (gclass == null)
			{
				return true;
			}
			GClass3248 gclass2 = item as GClass3248;
			if (gclass2 == null)
			{
				return false;
			}
			Item[] array = gclass.Containers.SelectMany(new Func<EFT.InventoryLogic.IContainer, IEnumerable<Item>>(Item.Class2352.class2352_0.method_14)).ToArray<Item>();
			Item[] array2 = gclass2.Containers.SelectMany(new Func<EFT.InventoryLogic.IContainer, IEnumerable<Item>>(Item.Class2352.class2352_0.method_15)).ToArray<Item>();
			if (array.Length != array2.Length)
			{
				return false;
			}
			int num = array.Intersect(array2, Item.IEqualityComparer_0).Count<Item>();
			return array.Length == num;
		}

		// Token: 0x17002160 RID: 8544
		// (get) Token: 0x0600CA13 RID: 51731 RVA: 0x001FD694 File Offset: 0x001FB894
		public bool CanBeRagfairForbidden
		{
			get
			{
				return this.GetItemComponent<RepairableComponent>() == null && this.GetItemComponent<MedKitComponent>() == null && this.GetItemComponent<FoodDrinkComponent>() == null;
			}
		}

		// Token: 0x0600CA14 RID: 51732 RVA: 0x00555C4C File Offset: 0x00553E4C
		public void UpdateAttributes()
		{
			foreach (ItemAttributeClass itemAttributeClass in this.Attributes)
			{
				itemAttributeClass.Update();
			}
		}

		// Token: 0x17002161 RID: 8545
		// (get) Token: 0x0600CA15 RID: 51733 RVA: 0x001FD6B5 File Offset: 0x001FB8B5
		public virtual IEnumerable<EItemInfoButton> ItemInteractionButtons
		{
			get
			{
				IEnumerator<EItemInfoButton> enumerator = Item.ItemInteractions.GetEnumerator();
				for (;;)
				{
					try
					{
						IL_6C:
						if (!enumerator.MoveNext())
						{
							break;
						}
						goto IL_D0;
						IL_64:
						goto IL_6C;
					}
					finally
					{
						if (enumerator != null)
						{
							enumerator.Dispose();
						}
					}
					break;
					IL_D0:
					EItemInfoButton eitemInfoButton = enumerator.Current;
					yield return eitemInfoButton;
					goto IL_64;
				}
				enumerator = null;
				ArmorHolderComponent armorHolderComponent;
				if (this.GetItemComponent<RepairableComponent>() != null)
				{
					yield return EItemInfoButton.Repair;
				}
				else if (this.TryGetItemComponent<ArmorHolderComponent>(out armorHolderComponent) && armorHolderComponent.ArmorPlates.Any<ArmorPlateItemClass>())
				{
					yield return EItemInfoButton.Repair;
				}
				if (this.GetItemComponent<MapComponent>() != null)
				{
					yield return EItemInfoButton.ViewMap;
				}
				if (this.GetItemComponentsInChildren(true).Any<TogglableComponent>() && (this.GetItemComponent<FaceShieldComponent>() == null || this.GetItemComponent<HelmetComponent>() != null))
				{
					yield return EItemInfoButton.TurnOn;
					yield return EItemInfoButton.TurnOff;
				}
				if (this.GetItemComponentsInChildren(true).Any<FoldableComponent>())
				{
					yield return EItemInfoButton.Fold;
					yield return EItemInfoButton.Unfold;
				}
				if (this.GetItemComponent<DogtagComponent>() != null && this.Owner is GClass3388)
				{
					yield return EItemInfoButton.WatchProfile;
				}
				yield break;
				yield break;
			}
		}

		// Token: 0x0600CA16 RID: 51734 RVA: 0x00555CA0 File Offset: 0x00553EA0
		public void CreateAttributesFromDictionary<TEnum, TSpecification>(Dictionary<TEnum, TSpecification> specifications, EItemAttributeDisplayType displayType, EItemAttributeLabelVariations variation, string postfix = "") where TEnum : Enum where TSpecification : GInterface132
		{
			Item.Class2353<TEnum, TSpecification> @class = new Item.Class2353<TEnum, TSpecification>();
			@class.postfix = postfix;
			@class.displayType = displayType;
			@class.variation = variation;
			this.Attributes.AddRange(specifications.Select(new Func<KeyValuePair<TEnum, TSpecification>, ItemAttributeClass>(@class.method_0)));
		}

		// Token: 0x0600CA17 RID: 51735 RVA: 0x001FD6C5 File Offset: 0x001FB8C5
		public void SafelyAddAttributeToList(ItemAttributeClass itemAttribute)
		{
			if (itemAttribute.Base() != 0f)
			{
				this.Attributes.Add(itemAttribute);
			}
		}

		// Token: 0x0600CA18 RID: 51736 RVA: 0x00555CE8 File Offset: 0x00553EE8
		public void AddOrReplaceAttribute(ItemAttributeClass itemAttribute, bool ignoreZero = false)
		{
			Item.Class2355 @class = new Item.Class2355();
			@class.itemAttribute = itemAttribute;
			if (ignoreZero && @class.itemAttribute.Base() == 0f)
			{
				return;
			}
			ItemAttributeClass itemAttributeClass = this.Attributes.FirstOrDefault(new Func<ItemAttributeClass, bool>(@class.method_0));
			if (itemAttributeClass != null)
			{
				this.Attributes.Remove(itemAttributeClass);
			}
			this.Attributes.Add(@class.itemAttribute);
		}

		// Token: 0x0600CA19 RID: 51737 RVA: 0x00555D58 File Offset: 0x00553F58
		public IEnumerable<Item> GetAllVisibleItems()
		{
			List<Item> list = new List<Item>();
			Item.smethod_0(this, list, new Func<Item, EFT.InventoryLogic.IContainer, bool>(Item.Class2352.class2352_0.method_16));
			return list;
		}

		// Token: 0x0600CA1A RID: 51738 RVA: 0x00555D94 File Offset: 0x00553F94
		public static void smethod_0(Item item, ICollection<Item> list, Func<Item, EFT.InventoryLogic.IContainer, bool> weHaveToGoDeeper)
		{
			Item.Class2356 @class = new Item.Class2356();
			@class.weHaveToGoDeeper = weHaveToGoDeeper;
			@class.item = item;
			list.Add(@class.item);
			GClass3248 gclass = @class.item as GClass3248;
			if (gclass == null)
			{
				return;
			}
			IEnumerable<EFT.InventoryLogic.IContainer> containers = gclass.Containers;
			Func<EFT.InventoryLogic.IContainer, bool> predicate;
			if ((predicate = @class.func_0) == null)
			{
				predicate = (@class.func_0 = new Func<EFT.InventoryLogic.IContainer, bool>(@class.method_0));
			}
			foreach (Item item2 in containers.Where(predicate).SelectMany(new Func<EFT.InventoryLogic.IContainer, IEnumerable<Item>>(Item.Class2352.class2352_0.method_17)))
			{
				Item.smethod_0(item2, list, @class.weHaveToGoDeeper);
			}
		}

		// Token: 0x0600CA1B RID: 51739 RVA: 0x00555E60 File Offset: 0x00554060
		public void CreateAttributesFromDictionary<TEnum>(Dictionary<TEnum, GClass1443> specifications, EItemAttributeDisplayType displayType) where TEnum : Enum
		{
			Item.Class2357<TEnum> @class = new Item.Class2357<TEnum>();
			@class.displayType = displayType;
			using (Dictionary<TEnum, GClass1443>.Enumerator enumerator = specifications.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					Item.Class2358<TEnum> class2 = new Item.Class2358<TEnum>();
					KeyValuePair<TEnum, GClass1443> keyValuePair = enumerator.Current;
					TEnum tenum;
					GClass1443 spec;
					keyValuePair.Deconstruct(out tenum, out spec);
					TEnum tenum2 = tenum;
					class2.spec = spec;
					Item.Class2359<TEnum> class3 = new Item.Class2359<TEnum>();
					class3.class2358_0 = class2;
					if (Item.Replacements.TryGetValue(tenum2, out class3.replacement))
					{
						List<ItemAttributeClass> attributes = this.Attributes;
						ItemAttributeClass itemAttributeClass = new ItemAttributeClass(tenum2);
						itemAttributeClass.Name = class3.replacement;
						Func<EItemAttributeDisplayType> displayType2;
						if ((displayType2 = @class.func_0) == null)
						{
							displayType2 = (@class.func_0 = new Func<EItemAttributeDisplayType>(@class.method_0));
						}
						itemAttributeClass.DisplayType = displayType2;
						itemAttributeClass.StringValue = new Func<string>(class3.class2358_0.method_0);
						itemAttributeClass.FullStringValue = new Func<string>(class3.method_0);
						attributes.Add(itemAttributeClass);
					}
				}
			}
		}

		// Token: 0x0600CA1C RID: 51740 RVA: 0x00555F78 File Offset: 0x00554178
		public IEnumerable<EFT.InventoryLogic.IContainer> GetPathOfContainers()
		{
			Stack<EFT.InventoryLogic.IContainer> stack = new Stack<EFT.InventoryLogic.IContainer>();
			stack.Push(this.Parent.Container);
			for (Item parentItem = this.Parent.Container.ParentItem; parentItem != null; parentItem = parentItem.Parent.Container.ParentItem)
			{
				stack.Push(parentItem.Parent.Container);
			}
			return stack;
		}

		// Token: 0x0600CA1D RID: 51741 RVA: 0x001FD6E5 File Offset: 0x001FB8E5
		public bool IsSameItem(Item other)
		{
			return other.TemplateId == this.TemplateId && other.Id != this.Id && other.SpawnedInSession == this.SpawnedInSession;
		}

		// Token: 0x0600CA1F RID: 51743 RVA: 0x001FD71D File Offset: 0x001FB91D
		[CompilerGenerated]
		public string method_2()
		{
			return this.method_0(this.Template.ExtraSizeDown, this.Template.ExtraSizeUp, this.Template.ExtraSizeLeft, this.Template.ExtraSizeRight);
		}

		// Token: 0x0600CA20 RID: 51744 RVA: 0x0055610C File Offset: 0x0055430C
		[CompilerGenerated]
		public float method_3()
		{
			return (float)this.DiscardLimit.Value;
		}

		// Token: 0x0600CA21 RID: 51745 RVA: 0x00556128 File Offset: 0x00554328
		[CompilerGenerated]
		public string method_4()
		{
			int? discardLimit = this.DiscardLimit;
			if (!(discardLimit.GetValueOrDefault() == 0 & discardLimit != null))
			{
				return "> " + this.DiscardLimit.ToString();
			}
			return string.Empty;
		}

		// Token: 0x04009E12 RID: 40466
		public bool UnlimitedCount;

		// Token: 0x04009E13 RID: 40467
		public int BuyRestrictionMax;

		// Token: 0x04009E14 RID: 40468
		[DefaultValue(0)]
		[GAttribute25]
		public int BuyRestrictionCurrent;

		// Token: 0x04009E15 RID: 40469
		[DefaultValue(1)]
		[GAttribute25]
		public int StackObjectsCount = 1;

		// Token: 0x04009E16 RID: 40470
		public int Version;

		// Token: 0x04009E19 RID: 40473
		[CanBeNull]
		public ItemAddress OriginalAddress;

		// Token: 0x04009E1A RID: 40474
		[NonSerialized]
		public List<IItemComponent> Components = new List<IItemComponent>();

		// Token: 0x04009E1B RID: 40475
		[NonSerialized]
		public string ToStringCache;

		// Token: 0x04009E1D RID: 40477
		[NonSerialized]
		public readonly OnEventClass<Item> ChildrenChanged = new OnEventClass<Item>();

		// Token: 0x04009E20 RID: 40480
		[GAttribute25]
		[DefaultValue(EItemPinLockState.Free)]
		public EItemPinLockState PinLockState;

		// Token: 0x04009E21 RID: 40481
		public List<ItemAttributeClass> Attributes = new List<ItemAttributeClass>();

		// Token: 0x04009E22 RID: 40482
		[NonSerialized]
		public static IEnumerable<EItemInfoButton> ItemInteractions = new List<EItemInfoButton>
		{
			EItemInfoButton.Inspect,
			EItemInfoButton.Examine,
			EItemInfoButton.TopUp,
			EItemInfoButton.Insure,
			EItemInfoButton.Uncover,
			EItemInfoButton.Overlook,
			EItemInfoButton.AddOffer,
			EItemInfoButton.FilterSearch,
			EItemInfoButton.LinkedSearch,
			EItemInfoButton.NeededSearch,
			EItemInfoButton.AddToFavorites,
			EItemInfoButton.RemoveFromFavorites,
			EItemInfoButton.AddToWishlist,
			EItemInfoButton.SetPin,
			EItemInfoButton.SetLock,
			EItemInfoButton.SetUnPin,
			EItemInfoButton.SetUnLock,
			EItemInfoButton.Discard
		};

		// Token: 0x04009E23 RID: 40483
		[NonSerialized]
		public static Dictionary<Enum, string> Replacements = new Dictionary<Enum, string>
		{
			{
				EDamageEffectType.LightBleeding,
				"REMOVES LIGHT BLEEDS"
			},
			{
				EDamageEffectType.HeavyBleeding,
				"REMOVES HEAVY BLEEDS"
			},
			{
				EDamageEffectType.Fracture,
				"REMOVES FRACTURE"
			},
			{
				EDamageEffectType.Pain,
				"REMOVES PAIN"
			},
			{
				EDamageEffectType.Contusion,
				"REMOVES CONTUSION"
			},
			{
				EDamageEffectType.Intoxication,
				"REMOVES TOXICATION"
			},
			{
				EDamageEffectType.RadExposure,
				"REMOVES RADIATION EXPOSURE"
			}
		};

		// Token: 0x02003137 RID: 12599
		public class Class2351 : IEqualityComparer<Item>
		{
			// Token: 0x06013F5B RID: 81755 RVA: 0x00250D8C File Offset: 0x0024EF8C
			public bool Equals(Item x, Item y)
			{
				return x == y || (x != null && y != null && x.Compare(y));
			}

			// Token: 0x06013F5C RID: 81756 RVA: 0x00250DA5 File Offset: 0x0024EFA5
			public int GetHashCode(Item obj)
			{
				return 0;
			}
		}

		// Token: 0x02003138 RID: 12600
		[CompilerGenerated]
		[Serializable]
		public class Class2352
		{
			// Token: 0x06013F60 RID: 81760 RVA: 0x00250DC4 File Offset: 0x0024EFC4
			public float method_0()
			{
				return 0f;
			}

			// Token: 0x06013F61 RID: 81761 RVA: 0x00250DCB File Offset: 0x0024EFCB
			public EItemAttributeDisplayType method_1()
			{
				return EItemAttributeDisplayType.Compact;
			}

			// Token: 0x06013F62 RID: 81762 RVA: 0x00250DCE File Offset: 0x0024EFCE
			public string method_2()
			{
				return (EItemAttributeId.LimitedDiscard.GetName() + "/ToolTip").Localized(null);
			}

			// Token: 0x06013F63 RID: 81763 RVA: 0x00250DE7 File Offset: 0x0024EFE7
			public EItemAttributeDisplayType method_3()
			{
				return EItemAttributeDisplayType.Compact;
			}

			// Token: 0x06013F64 RID: 81764 RVA: 0x00250DEA File Offset: 0x0024EFEA
			public bool method_4(EBodyPartColliderType collider)
			{
				return collider.IsHeadCollider();
			}

			// Token: 0x06013F65 RID: 81765 RVA: 0x00250DF2 File Offset: 0x0024EFF2
			public bool method_5(DogtagComponent comp1, DogtagComponent comp2)
			{
				return false;
			}

			// Token: 0x06013F66 RID: 81766 RVA: 0x00250DF5 File Offset: 0x0024EFF5
			public bool method_6(RepairableComponent comp1, RepairableComponent comp2)
			{
				return comp1.MaxDurability.ApproxEquals(comp2.MaxDurability) && comp1.Durability.ApproxEquals(comp2.Durability);
			}

			// Token: 0x06013F67 RID: 81767 RVA: 0x00250E1D File Offset: 0x0024F01D
			public bool method_7(MedKitComponent comp1, MedKitComponent comp2)
			{
				return comp1.MaxHpResource == comp2.MaxHpResource && comp1.HpResource.ApproxEquals(comp2.HpResource);
			}

			// Token: 0x06013F68 RID: 81768 RVA: 0x00250E40 File Offset: 0x0024F040
			public bool method_8(FoodDrinkComponent comp1, FoodDrinkComponent comp2)
			{
				return comp1.MaxResource.ApproxEquals(comp2.MaxResource) && comp1.HpPercent.ApproxEquals(comp2.HpPercent);
			}

			// Token: 0x06013F69 RID: 81769 RVA: 0x00250E68 File Offset: 0x0024F068
			public bool method_9(KeyComponent comp1, KeyComponent comp2)
			{
				return comp1.NumberOfUsages == comp2.NumberOfUsages;
			}

			// Token: 0x06013F6A RID: 81770 RVA: 0x00250E78 File Offset: 0x0024F078
			public bool method_10(ResourceComponent comp1, ResourceComponent comp2)
			{
				return comp1.Value.ApproxEquals(comp2.Value);
			}

			// Token: 0x06013F6B RID: 81771 RVA: 0x00250E8B File Offset: 0x0024F08B
			public bool method_11(SideEffectComponent comp1, SideEffectComponent comp2)
			{
				return comp1.Value.ApproxEquals(comp2.Value);
			}

			// Token: 0x06013F6C RID: 81772 RVA: 0x00250E9E File Offset: 0x0024F09E
			public bool method_12(RepairKitComponent comp1, RepairKitComponent comp2)
			{
				return comp1.Resource.ApproxEquals(comp2.Resource);
			}

			// Token: 0x06013F6D RID: 81773 RVA: 0x006DFB30 File Offset: 0x006DDD30
			public bool method_13(BuffComponent comp1, BuffComponent comp2)
			{
				return comp1.Value.ApproxEquals(comp2.Value) && comp1.BuffType == comp2.BuffType && comp1.Rarity == comp2.Rarity && comp1.ThresholdDurability.ApproxEquals(comp2.ThresholdDurability);
			}

			// Token: 0x06013F6E RID: 81774 RVA: 0x00250EB1 File Offset: 0x0024F0B1
			public IEnumerable<Item> method_14(EFT.InventoryLogic.IContainer x)
			{
				return x.Items;
			}

			// Token: 0x06013F6F RID: 81775 RVA: 0x00250EB9 File Offset: 0x0024F0B9
			public IEnumerable<Item> method_15(EFT.InventoryLogic.IContainer x)
			{
				return x.Items;
			}

			// Token: 0x06013F70 RID: 81776 RVA: 0x00250EC1 File Offset: 0x0024F0C1
			public bool method_16(Item item, EFT.InventoryLogic.IContainer container)
			{
				return !item.HideEntrails;
			}

			// Token: 0x06013F71 RID: 81777 RVA: 0x00250ECC File Offset: 0x0024F0CC
			public IEnumerable<Item> method_17(EFT.InventoryLogic.IContainer container)
			{
				return container.Items;
			}

			// Token: 0x04010A5C RID: 68188
			public static readonly Item.Class2352 class2352_0 = new Item.Class2352();

			// Token: 0x04010A5D RID: 68189
			public static Func<float> func_0;

			// Token: 0x04010A5E RID: 68190
			public static Func<EItemAttributeDisplayType> func_1;

			// Token: 0x04010A5F RID: 68191
			public static Func<string> func_2;

			// Token: 0x04010A60 RID: 68192
			public static Func<EItemAttributeDisplayType> func_3;

			// Token: 0x04010A61 RID: 68193
			public static Func<EBodyPartColliderType, bool> func_4;

			// Token: 0x04010A62 RID: 68194
			public static Func<DogtagComponent, DogtagComponent, bool> func_5;

			// Token: 0x04010A63 RID: 68195
			public static Func<RepairableComponent, RepairableComponent, bool> func_6;

			// Token: 0x04010A64 RID: 68196
			public static Func<MedKitComponent, MedKitComponent, bool> func_7;

			// Token: 0x04010A65 RID: 68197
			public static Func<FoodDrinkComponent, FoodDrinkComponent, bool> func_8;

			// Token: 0x04010A66 RID: 68198
			public static Func<KeyComponent, KeyComponent, bool> func_9;

			// Token: 0x04010A67 RID: 68199
			public static Func<ResourceComponent, ResourceComponent, bool> func_10;

			// Token: 0x04010A68 RID: 68200
			public static Func<SideEffectComponent, SideEffectComponent, bool> func_11;

			// Token: 0x04010A69 RID: 68201
			public static Func<RepairKitComponent, RepairKitComponent, bool> func_12;

			// Token: 0x04010A6A RID: 68202
			public static Func<BuffComponent, BuffComponent, bool> func_13;

			// Token: 0x04010A6B RID: 68203
			public static Func<EFT.InventoryLogic.IContainer, IEnumerable<Item>> func_14;

			// Token: 0x04010A6C RID: 68204
			public static Func<EFT.InventoryLogic.IContainer, IEnumerable<Item>> func_15;

			// Token: 0x04010A6D RID: 68205
			public static Func<Item, EFT.InventoryLogic.IContainer, bool> func_16;

			// Token: 0x04010A6E RID: 68206
			public static Func<EFT.InventoryLogic.IContainer, IEnumerable<Item>> func_17;
		}

		// Token: 0x02003139 RID: 12601
		[CompilerGenerated]
		public class Class2353<T, U> where T : Enum where U : GInterface132
		{
			// Token: 0x06013F73 RID: 81779 RVA: 0x006DFB80 File Offset: 0x006DDD80
			public ItemAttributeClass method_0(KeyValuePair<T, U> spec)
			{
				Item.Class2354<T, U> @class = new Item.Class2354<T, U>();
				@class.class2353_0 = this;
				@class.spec = spec;
				ItemAttributeClass itemAttributeClass = new ItemAttributeClass(@class.spec.Key);
				T key = @class.spec.Key;
				itemAttributeClass.Name = key.ToString();
				itemAttributeClass.Base = new Func<float>(@class.method_0);
				itemAttributeClass.StringValue = new Func<string>(@class.method_1);
				Func<EItemAttributeDisplayType> func;
				if ((func = this.func_0) == null)
				{
					func = (this.func_0 = new Func<EItemAttributeDisplayType>(this.method_1));
				}
				itemAttributeClass.DisplayType = func;
				itemAttributeClass.FullStringValue = new Func<string>(@class.method_2);
				itemAttributeClass.LabelVariations = this.variation;
				return itemAttributeClass;
			}

			// Token: 0x06013F74 RID: 81780 RVA: 0x00250EDC File Offset: 0x0024F0DC
			public EItemAttributeDisplayType method_1()
			{
				return this.displayType;
			}

			// Token: 0x04010A6F RID: 68207
			public string postfix;

			// Token: 0x04010A70 RID: 68208
			public EItemAttributeDisplayType displayType;

			// Token: 0x04010A71 RID: 68209
			public EItemAttributeLabelVariations variation;

			// Token: 0x04010A72 RID: 68210
			public Func<EItemAttributeDisplayType> func_0;
		}

		// Token: 0x0200313A RID: 12602
		[CompilerGenerated]
		public class Class2354<T, U> where T : Enum where U : GInterface132
		{
			// Token: 0x06013F76 RID: 81782 RVA: 0x006DFC3C File Offset: 0x006DDE3C
			public float method_0()
			{
				U value = this.spec.Value;
				return value.Value;
			}

			// Token: 0x06013F77 RID: 81783 RVA: 0x006DFC64 File Offset: 0x006DDE64
			public string method_1()
			{
				U value = this.spec.Value;
				return value.GetStringValue(this.class2353_0.postfix);
			}

			// Token: 0x06013F78 RID: 81784 RVA: 0x006DFC98 File Offset: 0x006DDE98
			public string method_2()
			{
				U value = this.spec.Value;
				T key = this.spec.Key;
				return value.GetFullStringValue(key.ToString());
			}

			// Token: 0x04010A73 RID: 68211
			public KeyValuePair<T, U> spec;

			// Token: 0x04010A74 RID: 68212
			public Item.Class2353<T, U> class2353_0;
		}

		// Token: 0x0200313B RID: 12603
		[CompilerGenerated]
		public class Class2355
		{
			// Token: 0x06013F7A RID: 81786 RVA: 0x00250EF4 File Offset: 0x0024F0F4
			public bool method_0(ItemAttributeClass attr)
			{
				return attr.Id.Equals(this.itemAttribute.Id);
			}

			// Token: 0x04010A75 RID: 68213
			public ItemAttributeClass itemAttribute;
		}

		// Token: 0x0200313C RID: 12604
		[CompilerGenerated]
		public class Class2356
		{
			// Token: 0x06013F7C RID: 81788 RVA: 0x00250F14 File Offset: 0x0024F114
			public bool method_0(EFT.InventoryLogic.IContainer container)
			{
				return this.weHaveToGoDeeper(this.item, container);
			}

			// Token: 0x04010A76 RID: 68214
			public Func<Item, EFT.InventoryLogic.IContainer, bool> weHaveToGoDeeper;

			// Token: 0x04010A77 RID: 68215
			public Item item;

			// Token: 0x04010A78 RID: 68216
			public Func<EFT.InventoryLogic.IContainer, bool> func_0;
		}

		// Token: 0x0200313D RID: 12605
		[CompilerGenerated]
		public class Class2357<T> where T : Enum
		{
			// Token: 0x06013F7E RID: 81790 RVA: 0x00250F30 File Offset: 0x0024F130
			public EItemAttributeDisplayType method_0()
			{
				return this.displayType;
			}

			// Token: 0x04010A79 RID: 68217
			public EItemAttributeDisplayType displayType;

			// Token: 0x04010A7A RID: 68218
			public Func<EItemAttributeDisplayType> func_0;
		}

		// Token: 0x0200313E RID: 12606
		[CompilerGenerated]
		public class Class2358<T> where T : Enum
		{
			// Token: 0x06013F80 RID: 81792 RVA: 0x00250F40 File Offset: 0x0024F140
			public string method_0()
			{
				return this.spec.GetStringValue("");
			}

			// Token: 0x04010A7B RID: 68219
			public GClass1443 spec;
		}

		// Token: 0x0200313F RID: 12607
		[CompilerGenerated]
		public class Class2359<T> where T : Enum
		{
			// Token: 0x06013F82 RID: 81794 RVA: 0x00250F5A File Offset: 0x0024F15A
			public string method_0()
			{
				return this.class2358_0.spec.GetFullStringValue(this.replacement);
			}

			// Token: 0x04010A7C RID: 68220
			public string replacement;

			// Token: 0x04010A7D RID: 68221
			public Item.Class2358<T> class2358_0;
		}
	}
}
