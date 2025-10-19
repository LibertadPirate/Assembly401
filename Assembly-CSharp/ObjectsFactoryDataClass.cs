using System;
using EFT;

// Token: 0x020011EF RID: 4591
public class ObjectsFactoryDataClass
{
	// Token: 0x06009014 RID: 36884 RVA: 0x001D87AC File Offset: 0x001D69AC
	public ObjectsFactoryDataClass(int ammoPoolSize, int weaponsPoolSize, int magsPoolSize, int itemsPoolSize, int playersPoolSize)
	{
		this.AmmoPoolSize = ammoPoolSize;
		this.WeaponsPoolSize = weaponsPoolSize;
		this.MagsPoolSize = magsPoolSize;
		this.ItemsPoolSize = itemsPoolSize;
		this.PlayersPoolSize = playersPoolSize;
	}

	// Token: 0x06009015 RID: 36885 RVA: 0x001D87D9 File Offset: 0x001D69D9
	public static ObjectsFactoryDataClass Create(int ammoPoolSize, int weaponsPoolSize, int magsPoolSize, int itemsPoolSize, int playersPoolSize)
	{
		return new ObjectsFactoryDataClass(ammoPoolSize, weaponsPoolSize, magsPoolSize, itemsPoolSize, playersPoolSize);
	}

	// Token: 0x170015E7 RID: 5607
	// (get) Token: 0x06009016 RID: 36886 RVA: 0x004AD4A4 File Offset: 0x004AB6A4
	public static ObjectsFactoryDataClass Default
	{
		get
		{
			ObjectsFactoryDataClass result;
			if ((result = ObjectsFactoryDataClass.ObjectsFactoryDataClass) == null)
			{
				result = (ObjectsFactoryDataClass.ObjectsFactoryDataClass = new ObjectsFactoryDataClass(BackendConfigAbstractClass.Config.Pools.AmmoPoolSize, BackendConfigAbstractClass.Config.Pools.WeaponsPoolSize, BackendConfigAbstractClass.Config.Pools.MagsPoolSize, BackendConfigAbstractClass.Config.Pools.ItemsPoolSize, BackendConfigAbstractClass.Config.Pools.PlayersPoolSize));
			}
			return result;
		}
	}

	// Token: 0x06009017 RID: 36887 RVA: 0x004AD510 File Offset: 0x004AB710
	public int GetPoolSizeForResourceType(ResourceType type)
	{
		switch (type)
		{
		case ResourceType.Ammo:
			return this.AmmoPoolSize;
		case ResourceType.Weapon:
			return this.WeaponsPoolSize;
		case ResourceType.Ammo | ResourceType.Weapon:
			break;
		case ResourceType.Magazine:
			return this.MagsPoolSize;
		default:
			if (type == ResourceType.StationaryWeaponMagazine)
			{
				return this.MagsPoolSize;
			}
			break;
		}
		return this.ItemsPoolSize;
	}

	// Token: 0x040078FB RID: 30971
	public readonly int AmmoPoolSize;

	// Token: 0x040078FC RID: 30972
	public readonly int WeaponsPoolSize;

	// Token: 0x040078FD RID: 30973
	public readonly int MagsPoolSize;

	// Token: 0x040078FE RID: 30974
	public readonly int ItemsPoolSize;

	// Token: 0x040078FF RID: 30975
	public readonly int PlayersPoolSize;

	// Token: 0x04007900 RID: 30976
	[NonSerialized]
	public static ObjectsFactoryDataClass ObjectsFactoryDataClass;

	// Token: 0x04007901 RID: 30977
	public static ObjectsFactoryDataClass Zero = new ObjectsFactoryDataClass(0, 0, 0, 0, 0);
}
