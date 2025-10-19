using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using Comfort.Common;
using EFT.Airdrop;
using EFT.Interactive;
using EFT.InventoryLogic;
using UnityEngine;

namespace EFT.SynchronizableObjects
{
	// Token: 0x020015A9 RID: 5545
	public class AirdropSynchronizableObject : SynchronizableObject
	{
		// Token: 0x0600AF49 RID: 44873 RVA: 0x0050F468 File Offset: 0x0050D668
		public void ApplyAirdropViewType(AirdropSynchronizableObject.EAirdropViewType viewType)
		{
			foreach (AirdropSynchronizableObject.AirdropViewData airdropViewData in this.AirdropViews)
			{
				bool flag = airdropViewData.ViewType.Equals(viewType);
				foreach (GameObject gameObject in airdropViewData.EnableGameObjects)
				{
					if (!(gameObject == null))
					{
						gameObject.SetActive(flag);
					}
				}
				if (flag)
				{
					BoxCollider componentInChildren = base.GetComponentInChildren<LootableContainer>().GetComponentInChildren<BoxCollider>();
					componentInChildren.center = airdropViewData.LootContainerCollider.center;
					componentInChildren.size = airdropViewData.LootContainerCollider.size;
				}
			}
		}

		// Token: 0x0600AF4A RID: 44874 RVA: 0x0050F514 File Offset: 0x0050D714
		public override void Deserialize(EFTReaderClass reader)
		{
			base.Deserialize(reader);
			this.AirdropType = (EAirdropType)reader.ReadByte();
			this.ObjectId = (int)reader.ReadByte();
			string id = reader.ReadString();
			this.IsStatic = reader.ReadBool();
			Item item = this.method_0(reader);
			LootableContainer componentInChildren = base.GetComponentInChildren<LootableContainer>().gameObject.GetComponentInChildren<LootableContainer>();
			componentInChildren.enabled = true;
			componentInChildren.Id = id;
			Singleton<GameWorld>.Instance.RegisterWorldInteractionObject(componentInChildren);
			LootItem.CreateLootContainer(componentInChildren, item, item.ShortName.Localized(null), Singleton<GameWorld>.Instance, null);
			if (!this.IsStatic)
			{
				Singleton<GameWorld>.Instance.SynchronizableObjectLogicProcessor.InitSyncObject(this, base.transform.position, base.transform.rotation.eulerAngles, this.ObjectId);
				return;
			}
			Singleton<GameWorld>.Instance.SynchronizableObjectLogicProcessor.InitStaticObject(this);
		}

		// Token: 0x0600AF4B RID: 44875 RVA: 0x0050F5EC File Offset: 0x0050D7EC
		public Item method_0(EFTReaderClass reader)
		{
			Item item = reader.ReadEFTItemDescriptor().Deserialize(null);
			GClass1404 gclass = new GClass1404();
			gclass.Add(new LootItemPositionClass());
			gclass[0].Item = item;
			Item[] source = gclass.Select(new Func<LootItemPositionClass, Item>(AirdropSynchronizableObject.Class2123.class2123_0.method_0)).ToArray<Item>();
			ResourceKey[] resources = source.OfType<GClass3248>().GetAllItemsFromCollections().Concat(source.Where(new Func<Item, bool>(AirdropSynchronizableObject.Class2123.class2123_0.method_1))).SelectMany(new Func<Item, IEnumerable<ResourceKey>>(AirdropSynchronizableObject.Class2123.class2123_0.method_2)).ToArray<ResourceKey>();
			Singleton<PoolManagerClass>.Instance.LoadBundlesAndCreatePools(PoolManagerClass.PoolsCategory.Raid, PoolManagerClass.AssemblyType.Online, resources, JobPriorityClass.Immediate, null, default(CancellationToken)).HandleExceptions();
			return item;
		}

		// Token: 0x04008E05 RID: 36357
		public AirdropSynchronizableObject.AirdropViewData[] AirdropViews;

		// Token: 0x04008E06 RID: 36358
		public EAirdropType AirdropType;

		// Token: 0x04008E07 RID: 36359
		public TaggedClip SqueakClip;

		// Token: 0x04008E08 RID: 36360
		public TaggedClip FlareSound;

		// Token: 0x04008E09 RID: 36361
		public GameObject AirdropFlare;

		// Token: 0x04008E0A RID: 36362
		public GameObject AirdropDust;

		// Token: 0x04008E0B RID: 36363
		public GameObject Parachute;

		// Token: 0x04008E0C RID: 36364
		public GameObject ParachuteJoint;

		// Token: 0x04008E0D RID: 36365
		public BoxCollider CollisionCollider;

		// Token: 0x04008E0E RID: 36366
		public MeshRenderer[] DecalRenderers;

		// Token: 0x04008E0F RID: 36367
		public Material GunDecal;

		// Token: 0x04008E10 RID: 36368
		public Material MedicineDecal;

		// Token: 0x04008E11 RID: 36369
		public Material SupplyDecal;

		// Token: 0x02002F0F RID: 12047
		public enum EAirdropViewType
		{
			// Token: 0x0401041F RID: 66591
			Default,
			// Token: 0x04010420 RID: 66592
			NewYear
		}

		// Token: 0x02002F10 RID: 12048
		[Serializable]
		public struct AirdropViewData
		{
			// Token: 0x04010421 RID: 66593
			public AirdropSynchronizableObject.EAirdropViewType ViewType;

			// Token: 0x04010422 RID: 66594
			public GameObject[] EnableGameObjects;

			// Token: 0x04010423 RID: 66595
			public BoxCollider LootContainerCollider;
		}

		// Token: 0x02002F11 RID: 12049
		[CompilerGenerated]
		[Serializable]
		public class Class2123
		{
			// Token: 0x060137ED RID: 79853 RVA: 0x0024BB2B File Offset: 0x00249D2B
			public Item method_0(LootItemPositionClass x)
			{
				return x.Item;
			}

			// Token: 0x060137EE RID: 79854 RVA: 0x0024BB33 File Offset: 0x00249D33
			public bool method_1(Item x)
			{
				return !(x is GClass3248);
			}

			// Token: 0x060137EF RID: 79855 RVA: 0x0024BB41 File Offset: 0x00249D41
			public IEnumerable<ResourceKey> method_2(Item x)
			{
				return x.Template.AllResources;
			}

			// Token: 0x04010424 RID: 66596
			public static readonly AirdropSynchronizableObject.Class2123 class2123_0 = new AirdropSynchronizableObject.Class2123();

			// Token: 0x04010425 RID: 66597
			public static Func<LootItemPositionClass, Item> func_0;

			// Token: 0x04010426 RID: 66598
			public static Func<Item, bool> func_1;

			// Token: 0x04010427 RID: 66599
			public static Func<Item, IEnumerable<ResourceKey>> func_2;
		}
	}
}
