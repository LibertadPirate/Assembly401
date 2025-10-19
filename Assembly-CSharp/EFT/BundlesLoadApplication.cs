using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using Comfort.Common;
using EFT.AssetsManager;
using EFT.InventoryLogic;
using UnityEngine;

namespace EFT
{
	// Token: 0x0200121E RID: 4638
	public class BundlesLoadApplication : AbstractApplication
	{
		// Token: 0x17001614 RID: 5652
		// (get) Token: 0x060091B0 RID: 37296 RVA: 0x001D99CC File Offset: 0x001D7BCC
		public override EUpdateQueue PlayerUpdateQueue
		{
			get
			{
				return EUpdateQueue.Update;
			}
		}

		// Token: 0x060091B1 RID: 37297 RVA: 0x001D99CF File Offset: 0x001D7BCF
		public override LogConfiguratorAbstractClass CreateLogConfigurator()
		{
			return GClass733.Create(false);
		}

		// Token: 0x060091B2 RID: 37298 RVA: 0x004B2250 File Offset: 0x004B0450
		public virtual Task Start()
		{
			BundlesLoadApplication.Struct362 @struct;
			@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
			@struct.bundlesLoadApplication_0 = this;
			@struct.int_0 = -1;
			@struct.asyncTaskMethodBuilder_0.Start<BundlesLoadApplication.Struct362>(ref @struct);
			return @struct.asyncTaskMethodBuilder_0.Task;
		}

		// Token: 0x060091B3 RID: 37299 RVA: 0x001D99D7 File Offset: 0x001D7BD7
		public void OnValidate()
		{
			this.BundleName = this.BundleName.ToLower();
			this.BundleName1 = this.BundleName1.ToLower();
		}

		// Token: 0x060091B4 RID: 37300 RVA: 0x004B2294 File Offset: 0x004B0494
		public override void Update()
		{
			this.bundleLockClass.MaxConcurrentOperations = this._maxConcurrentLoadOperations;
			if (this.task_0 != null)
			{
				if (this.task_0.IsCompleted)
				{
					Debug.Log("Load job finished");
					this.task_0 = null;
					return;
				}
			}
			else
			{
				if (Input.GetKeyUp(KeyCode.Space))
				{
					DependencyGraphClass<IEasyBundle>.GClass1661 poolBundles = this.iEasyAssets.Retain(this.BundleName, null, new GClass1519<float>(new Action<float>(BundlesLoadApplication.Class1480.class1480_0.method_0), default(CancellationToken)));
					this.task_0 = BundlesLoadApplication.smethod_1(poolBundles);
					Debug.Log("Start loading");
					return;
				}
				if (Input.GetKeyUp(KeyCode.Home))
				{
					DependencyGraphClass<IEasyBundle>.GClass1661 poolBundles2 = this.iEasyAssets.Retain(this.BundleName1, null, new GClass1519<float>(new Action<float>(BundlesLoadApplication.Class1480.class1480_0.method_1), default(CancellationToken)));
					this.task_0 = BundlesLoadApplication.smethod_1(poolBundles2);
					Debug.Log("Start loading");
					return;
				}
				if (Input.GetKeyUp(KeyCode.Return))
				{
					this.method_1().HandleExceptions();
				}
			}
		}

		// Token: 0x060091B5 RID: 37301 RVA: 0x004B23B4 File Offset: 0x004B05B4
		public static Task smethod_1(DependencyGraphClass<IEasyBundle>.GClass1661 poolBundles)
		{
			BundlesLoadApplication.Struct360 @struct;
			@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
			@struct.poolBundles = poolBundles;
			@struct.int_0 = -1;
			@struct.asyncTaskMethodBuilder_0.Start<BundlesLoadApplication.Struct360>(ref @struct);
			return @struct.asyncTaskMethodBuilder_0.Task;
		}

		// Token: 0x060091B6 RID: 37302 RVA: 0x001D99FB File Offset: 0x001D7BFB
		public void OnGUI()
		{
			GUILayout.Label(this.string_0, Array.Empty<GUILayoutOption>());
			if (this.task_0 != null)
			{
				GUILayout.Label("loading job", Array.Empty<GUILayoutOption>());
			}
		}

		// Token: 0x060091B7 RID: 37303 RVA: 0x004B23F8 File Offset: 0x004B05F8
		public Task method_1()
		{
			BundlesLoadApplication.Struct361 @struct;
			@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
			@struct.bundlesLoadApplication_0 = this;
			@struct.int_0 = -1;
			@struct.asyncTaskMethodBuilder_0.Start<BundlesLoadApplication.Struct361>(ref @struct);
			return @struct.asyncTaskMethodBuilder_0.Task;
		}

		// Token: 0x060091B8 RID: 37304 RVA: 0x001D9A24 File Offset: 0x001D7C24
		public void method_2(string log)
		{
			this.string_0 = log;
			Debug.Log(log);
		}

		// Token: 0x060091B9 RID: 37305 RVA: 0x004B243C File Offset: 0x004B063C
		public void method_3()
		{
			Item presetItem = Singleton<ItemFactoryClass>.Instance.GetPresetItem(this._itemTemplateId);
			this.gameObject_0 = Singleton<PoolManagerClass>.Instance.CreateItem(presetItem, false);
			this.gameObject_0.transform.parent = null;
			this.gameObject_0.SetActive(true);
		}

		// Token: 0x060091BA RID: 37306 RVA: 0x001D9A33 File Offset: 0x001D7C33
		public void method_4()
		{
			if (this.gameObject_0 != null)
			{
				AssetPoolObject.ReturnToPool(this.gameObject_0, true);
			}
			this.gameObject_0 = null;
		}

		// Token: 0x060091BC RID: 37308 RVA: 0x001D9A70 File Offset: 0x001D7C70
		[CompilerGenerated]
		public bool method_5(Item item)
		{
			return item.TemplateId == this._itemTemplateId || string.IsNullOrEmpty(this._itemTemplateId);
		}

		// Token: 0x060091BD RID: 37309 RVA: 0x001D9A97 File Offset: 0x001D7C97
		[CompilerGenerated]
		public void method_6(LoadingProgressStruct p)
		{
			this.method_2(string.Format("Loading loot... {0} {1}", p.Stage, p.Progress));
		}

		// Token: 0x040079DD RID: 31197
		public string BundleName;

		// Token: 0x040079DE RID: 31198
		public string BundleName1;

		// Token: 0x040079DF RID: 31199
		private IEasyAssets iEasyAssets;

		// Token: 0x040079E0 RID: 31200
		private Task task_0;

		// Token: 0x040079E1 RID: 31201
		private GameObject gameObject_0;

		// Token: 0x040079E2 RID: 31202
		public string LocationLootFile;

		// Token: 0x040079E3 RID: 31203
		public bool LoadAllLoot;

		// Token: 0x040079E4 RID: 31204
		private string string_0 = "!!!!!!!!!!!!!!!!";

		// Token: 0x040079E5 RID: 31205
		[SerializeField]
		private int _maxConcurrentLoadOperations = 1;

		// Token: 0x040079E6 RID: 31206
		private BundleLockClass bundleLockClass;

		// Token: 0x040079E7 RID: 31207
		private LocationSettingsClass.Location location_0;

		// Token: 0x040079E8 RID: 31208
		public bool LoadLootFromTheStart;

		// Token: 0x040079E9 RID: 31209
		public string _itemTemplateId;

		// Token: 0x02002AA6 RID: 10918
		[CompilerGenerated]
		[Serializable]
		public class Class1480
		{
			// Token: 0x06012AA1 RID: 76449 RVA: 0x0024316C File Offset: 0x0024136C
			public void method_0(float f)
			{
			}

			// Token: 0x06012AA2 RID: 76450 RVA: 0x0024316E File Offset: 0x0024136E
			public void method_1(float f)
			{
			}

			// Token: 0x06012AA3 RID: 76451 RVA: 0x00243170 File Offset: 0x00241370
			public Item method_2(LootItemPositionClass x)
			{
				return x.Item;
			}

			// Token: 0x06012AA4 RID: 76452 RVA: 0x00243178 File Offset: 0x00241378
			public Item method_3(KeyValuePair<string, GClass1405> pair)
			{
				return pair.Value.Item;
			}

			// Token: 0x06012AA5 RID: 76453 RVA: 0x00243186 File Offset: 0x00241386
			public bool method_4(Item x)
			{
				return !(x is GClass3248);
			}

			// Token: 0x06012AA6 RID: 76454 RVA: 0x00243194 File Offset: 0x00241394
			public IEnumerable<ResourceKey> method_5(Item x)
			{
				return x.Template.AllResources;
			}

			// Token: 0x0400F20B RID: 61963
			public static readonly BundlesLoadApplication.Class1480 class1480_0 = new BundlesLoadApplication.Class1480();

			// Token: 0x0400F20C RID: 61964
			public static Action<float> action_0;

			// Token: 0x0400F20D RID: 61965
			public static Action<float> action_1;

			// Token: 0x0400F20E RID: 61966
			public static Func<LootItemPositionClass, Item> func_0;

			// Token: 0x0400F20F RID: 61967
			public static Func<KeyValuePair<string, GClass1405>, Item> func_1;

			// Token: 0x0400F210 RID: 61968
			public static Func<Item, bool> func_2;

			// Token: 0x0400F211 RID: 61969
			public static Func<Item, IEnumerable<ResourceKey>> func_3;
		}
	}
}
