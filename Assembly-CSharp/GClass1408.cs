using System;
using System.Collections.Generic;
using System.Linq;
using Comfort.Common;
using EFT;
using EFT.InventoryLogic;
using EFT.SynchronizableObjects;
using UnityEngine;

// Token: 0x02000D49 RID: 3401
public class GClass1408 : Dictionary<MongoID, ItemTemplate>
{
	// Token: 0x060068EB RID: 26859 RVA: 0x00429148 File Offset: 0x00427348
	public void Init()
	{
		this.Dictionary_0 = new Dictionary<string, ResourceTypeStruct>(base.Values.Count);
		foreach (ItemTemplate itemTemplate in base.Values)
		{
			itemTemplate.OnInit();
			if (itemTemplate.ParentId != null)
			{
				base[itemTemplate.ParentId.Value].AddChild(itemTemplate);
			}
			if (itemTemplate._type == NodeType.Item)
			{
				foreach (ResourceKey resourceKey in itemTemplate.AllResources)
				{
					if (!this.Dictionary_0.ContainsKey(resourceKey.path))
					{
						this.Dictionary_0.Add(resourceKey.path, new ResourceTypeStruct
						{
							ItemTemplate = itemTemplate,
							ResourceType = GClass1408.GetResourceType(itemTemplate, resourceKey)
						});
					}
				}
			}
		}
		this.Dictionary_0["assets/content/weapons/empty hands/weapon_empty_hands_container.bundle"] = new ResourceTypeStruct
		{
			ResourceType = ResourceType.Weapon
		};
		foreach (KeyValuePair<SynchronizableObjectType, ResourceKey> keyValuePair in ResourceKeyManagerAbstractClass.SynchronizableObjectPath)
		{
			this.Dictionary_0[keyValuePair.Value.path] = new ResourceTypeStruct
			{
				ResourceType = ResourceType.SynchronizableObject
			};
		}
	}

	// Token: 0x060068EC RID: 26860 RVA: 0x004292F4 File Offset: 0x004274F4
	public static ResourceType GetResourceType(ItemTemplate template, ResourceKey resource)
	{
		if (template is WeaponTemplate || template is ThrowWeapTemplateClass || template is KnifeTemplateClass || template is LauncherTemplateClass)
		{
			return ResourceType.Weapon;
		}
		MagazineTemplateClass magazineTemplateClass = template as MagazineTemplateClass;
		if (magazineTemplateClass == null)
		{
			if (template is AmmoTemplate)
			{
				return ResourceType.Ammo;
			}
			if (object.Equals(template.UsePrefab, resource))
			{
				return ResourceType.UsablePrefab;
			}
			if (!(template is ModTemplate))
			{
				return ResourceType.Item;
			}
			return ResourceType.WeaponModItem;
		}
		else
		{
			if (!magazineTemplateClass.IsMagazineForStationaryWeapon)
			{
				return ResourceType.Magazine;
			}
			return ResourceType.StationaryWeaponMagazine;
		}
	}

	// Token: 0x060068ED RID: 26861 RVA: 0x001BDDD2 File Offset: 0x001BBFD2
	public bool method_0(CompoundItemTemplateClass template, MongoID key)
	{
		if (base.ContainsKey(key))
		{
			return true;
		}
		Debug.LogError("Filter is missing: " + key + ", template: " + template._id);
		return false;
	}

	// Token: 0x060068EE RID: 26862 RVA: 0x00429364 File Offset: 0x00427564
	public ResourceTypeStruct GetResourceTypeByBundlePath(string bundlePath)
	{
		ResourceTypeStruct result;
		if (!this.Dictionary_0.TryGetValue(bundlePath, out result))
		{
			return new ResourceTypeStruct
			{
				ResourceType = ResourceType.Other
			};
		}
		return result;
	}

	// Token: 0x060068EF RID: 26863 RVA: 0x001BDE05 File Offset: 0x001BC005
	public static IEnumerable<ItemTemplate> GetAllCompatibleTemplates(IEnumerable<ItemTemplate> parentTemplates, Dictionary<ItemTemplate, ItemTemplate[]> allChildrenDict)
	{
		GClass1408.Class922 @class = new GClass1408.Class922(-2);
		@class.ienumerable_1 = parentTemplates;
		@class.dictionary_1 = allChildrenDict;
		return @class;
	}

	// Token: 0x060068F0 RID: 26864 RVA: 0x00429398 File Offset: 0x00427598
	public static IEnumerable<ItemTemplate> smethod_0(CompoundItemTemplateClass parentTemplate, Dictionary<ItemTemplate, ItemTemplate[]> allChildrenDict)
	{
		GClass1408 itemTemplates = Singleton<ItemFactoryClass>.Instance.ItemTemplates;
		HashSet<ItemTemplate> hashSet = new HashSet<ItemTemplate>();
		for (int i = 0; i < parentTemplate.Slots.Length; i++)
		{
			Slot slot = parentTemplate.Slots[i];
			for (int j = 0; j < slot.Filters.Length; j++)
			{
				ItemFilter itemFilter = slot.Filters[j];
				for (int k = 0; k < itemFilter.Filter.Length; k++)
				{
					MongoID key = itemFilter.Filter[k];
					if (itemTemplates.method_0(parentTemplate, key))
					{
						foreach (ItemTemplate item in GClass1408.smethod_1(itemTemplates[key], allChildrenDict))
						{
							hashSet.Add(item);
						}
					}
				}
			}
		}
		return hashSet;
	}

	// Token: 0x060068F1 RID: 26865 RVA: 0x00429488 File Offset: 0x00427688
	public static IEnumerable<ItemTemplate> smethod_1(ItemTemplate template, IDictionary<ItemTemplate, ItemTemplate[]> allChildrenDict)
	{
		ItemTemplate[] result;
		if (allChildrenDict.TryGetValue(template, out result))
		{
			return result;
		}
		List<ItemTemplate> list = new List<ItemTemplate>
		{
			template
		};
		IEnumerable<ItemTemplate> children = template.Children;
		Stack<ItemTemplate> stack = new Stack<ItemTemplate>(children ?? Enumerable.Empty<ItemTemplate>());
		while (stack.Count > 0)
		{
			ItemTemplate itemTemplate = stack.Pop();
			ItemTemplate[] collection;
			if (allChildrenDict.TryGetValue(itemTemplate, out collection))
			{
				list.AddRange(collection);
			}
			else
			{
				list.Add(itemTemplate);
				if (itemTemplate.Children != null)
				{
					foreach (ItemTemplate item in itemTemplate.Children.Reverse<ItemTemplate>())
					{
						stack.Push(item);
					}
				}
			}
		}
		ItemTemplate[] array = list.ToArray();
		allChildrenDict[template] = array;
		return array;
	}

	// Token: 0x04005C43 RID: 23619
	[NonSerialized]
	public Dictionary<string, ResourceTypeStruct> Dictionary_0;
}
