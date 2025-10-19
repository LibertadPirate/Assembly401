using System;
using EFT;
using EFT.InventoryLogic;
using JetBrains.Annotations;

// Token: 0x02000D48 RID: 3400
public struct ResourceTypeStruct
{
	// Token: 0x060068E7 RID: 26855 RVA: 0x001BDDC2 File Offset: 0x001BBFC2
	public ResourceTypeStruct(ResourceType resourceType, ItemTemplate itemTemplate)
	{
		this.ResourceType = resourceType;
		this.ItemTemplate = itemTemplate;
	}

	// Token: 0x17000EC7 RID: 3783
	// (get) Token: 0x060068E8 RID: 26856 RVA: 0x004290E0 File Offset: 0x004272E0
	public static ResourceTypeStruct Other
	{
		get
		{
			return new ResourceTypeStruct
			{
				ResourceType = ResourceType.Other
			};
		}
	}

	// Token: 0x17000EC8 RID: 3784
	// (get) Token: 0x060068E9 RID: 26857 RVA: 0x00429104 File Offset: 0x00427304
	public static ResourceTypeStruct Player
	{
		get
		{
			return new ResourceTypeStruct
			{
				ResourceType = ResourceType.Player
			};
		}
	}

	// Token: 0x17000EC9 RID: 3785
	// (get) Token: 0x060068EA RID: 26858 RVA: 0x00429124 File Offset: 0x00427324
	public static ResourceTypeStruct SynchronizableObject
	{
		get
		{
			return new ResourceTypeStruct
			{
				ResourceType = ResourceType.SynchronizableObject
			};
		}
	}

	// Token: 0x04005C41 RID: 23617
	public ResourceType ResourceType;

	// Token: 0x04005C42 RID: 23618
	[CanBeNull]
	public ItemTemplate ItemTemplate;
}
