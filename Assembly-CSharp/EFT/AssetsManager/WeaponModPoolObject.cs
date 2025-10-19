using System;
using EFT.CameraControl;
using JetBrains.Annotations;
using UnityEngine;

namespace EFT.AssetsManager
{
	// Token: 0x020020EA RID: 8426
	[DisallowMultipleComponent]
	public class WeaponModPoolObject : AssetPoolObject
	{
		// Token: 0x0601076E RID: 67438 RVA: 0x0062D864 File Offset: 0x0062BA64
		public override void OnCreatePoolObject<TAssetPoolObject>([CanBeNull] AssetPoolAbstractClass<TAssetPoolObject> assetsPoolParent)
		{
			base.OnCreatePoolObject<TAssetPoolObject>(assetsPoolParent);
			GClass985.CreateRainCondensators(base.gameObject, false, false);
			if (this.ResourceType.ItemTemplate is GInterface396)
			{
				base.gameObject.GetOrAddComponent<TacticalComboVisualController>().Init();
			}
			if (this.ResourceType.ItemTemplate is GInterface404)
			{
				base.gameObject.GetOrAddComponent<SightModVisualControllers>().Init();
				this.opticSight_0 = base.gameObject.GetComponentsInChildren<OpticSight>(true);
			}
			if (this.ResourceType.ItemTemplate is LauncherTemplateClass)
			{
				base.gameObject.GetOrAddComponent<LauncherViauslController>().Init();
			}
		}

		// Token: 0x0601076F RID: 67439 RVA: 0x0062D900 File Offset: 0x0062BB00
		public override void ReturnToPool()
		{
			if (this.opticSight_0 != null)
			{
				OpticSight[] array = this.opticSight_0;
				for (int i = 0; i < array.Length; i++)
				{
					array[i].enabled = false;
				}
			}
			base.ReturnToPool();
		}

		// Token: 0x0400CADE RID: 51934
		private OpticSight[] opticSight_0;
	}
}
