using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using JetBrains.Annotations;
using UnityEngine;
using UnityEngine.Build.Pipeline;

namespace Diz.Resources
{
	// Token: 0x02000EC0 RID: 3776
	public class EasyAssets : MonoBehaviour, IEasyAssets
	{
		// Token: 0x17001041 RID: 4161
		// (get) Token: 0x06007452 RID: 29778 RVA: 0x001C6072 File Offset: 0x001C4272
		// (set) Token: 0x06007453 RID: 29779 RVA: 0x001C607A File Offset: 0x001C427A
		public DependencyGraphClass<IEasyBundle> System { get; set; }

		// Token: 0x06007454 RID: 29780 RVA: 0x00453408 File Offset: 0x00451608
		public static Task<EasyAssets> Create(GameObject gameObject, [CanBeNull] IBundleLock bundleLock, string defaultKey, string rootPath, string platformName, [CanBeNull] Func<string, bool> shouldExclude, [CanBeNull] Func<string, Task> bundleCheck)
		{
			EasyAssets.Struct266 @struct;
			@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder<EasyAssets>.Create();
			@struct.gameObject = gameObject;
			@struct.bundleLock = bundleLock;
			@struct.defaultKey = defaultKey;
			@struct.rootPath = rootPath;
			@struct.platformName = platformName;
			@struct.shouldExclude = shouldExclude;
			@struct.bundleCheck = bundleCheck;
			@struct.int_0 = -1;
			@struct.asyncTaskMethodBuilder_0.Start<EasyAssets.Struct266>(ref @struct);
			return @struct.asyncTaskMethodBuilder_0.Task;
		}

		// Token: 0x06007455 RID: 29781 RVA: 0x00453480 File Offset: 0x00451680
		public Task method_0([CanBeNull] IBundleLock bundleLock, string defaultKey, string rootPath, string platformName, [CanBeNull] Func<string, bool> shouldExclude, [CanBeNull] Func<string, Task> bundleCheck)
		{
			EasyAssets.Struct267 @struct;
			@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
			@struct.easyAssets_0 = this;
			@struct.bundleLock = bundleLock;
			@struct.defaultKey = defaultKey;
			@struct.rootPath = rootPath;
			@struct.platformName = platformName;
			@struct.shouldExclude = shouldExclude;
			@struct.bundleCheck = bundleCheck;
			@struct.int_0 = -1;
			@struct.asyncTaskMethodBuilder_0.Start<EasyAssets.Struct267>(ref @struct);
			return @struct.asyncTaskMethodBuilder_0.Task;
		}

		// Token: 0x06007456 RID: 29782 RVA: 0x001C6083 File Offset: 0x001C4283
		public void Update()
		{
			DependencyGraphClass<IEasyBundle> system = this.System;
			if (system == null)
			{
				return;
			}
			system.Update();
		}

		// Token: 0x04006431 RID: 25649
		public List<string> Log = new List<string>();

		// Token: 0x04006432 RID: 25650
		[CompilerGenerated]
		private DependencyGraphClass<IEasyBundle> gclass1658_0;

		// Token: 0x04006433 RID: 25651
		private EasyAssetHelperClass[] class1051_0;

		// Token: 0x04006434 RID: 25652
		public CompatibilityAssetBundleManifest Manifest;

		// Token: 0x02002856 RID: 10326
		public struct Struct265
		{
			// Token: 0x0400E7E9 RID: 59369
			public string FileName;

			// Token: 0x0400E7EA RID: 59370
			public uint Crc;

			// Token: 0x0400E7EB RID: 59371
			public string[] Dependencies;
		}

		// Token: 0x02002857 RID: 10327
		[CompilerGenerated]
		[Serializable]
		public class Class1050
		{
			// Token: 0x06011FC2 RID: 73666 RVA: 0x0023B724 File Offset: 0x00239924
			public string method_0(KeyValuePair<string, EasyAssets.Struct265> x)
			{
				return x.Key;
			}

			// Token: 0x06011FC3 RID: 73667 RVA: 0x00678148 File Offset: 0x00676348
			public BundleDetails method_1(KeyValuePair<string, EasyAssets.Struct265> x)
			{
				return new BundleDetails
				{
					FileName = x.Value.FileName,
					Crc = x.Value.Crc,
					Dependencies = x.Value.Dependencies
				};
			}

			// Token: 0x0400E7EC RID: 59372
			public static readonly EasyAssets.Class1050 class1050_0 = new EasyAssets.Class1050();

			// Token: 0x0400E7ED RID: 59373
			public static Func<KeyValuePair<string, EasyAssets.Struct265>, string> func_0;

			// Token: 0x0400E7EE RID: 59374
			public static Func<KeyValuePair<string, EasyAssets.Struct265>, BundleDetails> func_1;
		}
	}
}
