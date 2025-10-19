using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using Comfort.Common;
using EFT.InventoryLogic;
using UnityEngine;

namespace EFT.Hideout
{
	// Token: 0x020013E0 RID: 5088
	public class VideocardInstaller : MonoBehaviour
	{
		// Token: 0x17001848 RID: 6216
		// (get) Token: 0x0600A39E RID: 41886 RVA: 0x001E4A90 File Offset: 0x001E2C90
		// (set) Token: 0x0600A39F RID: 41887 RVA: 0x001E4A97 File Offset: 0x001E2C97
		public static bool IsInited { get; set; }

		// Token: 0x17001849 RID: 6217
		// (get) Token: 0x0600A3A0 RID: 41888 RVA: 0x004EC62C File Offset: 0x004EA82C
		public PoolManagerClass PoolManagerClass
		{
			get
			{
				PoolManagerClass result;
				if ((result = this.poolManagerClass) == null)
				{
					result = (this.poolManagerClass = Singleton<PoolManagerClass>.Instance);
				}
				return result;
			}
		}

		// Token: 0x0600A3A1 RID: 41889 RVA: 0x004EC654 File Offset: 0x004EA854
		public void GetFromOther(VideocardInstaller oldInstaller)
		{
			this.int_0 = oldInstaller.list_0.Count;
			for (int i = 0; i < this.int_0; i++)
			{
				GameObject gameObject = oldInstaller.list_0[i];
				this.list_0.Add(gameObject);
				gameObject.transform.SetParent(this._points[i], false);
				gameObject.transform.localRotation = Quaternion.identity;
			}
		}

		// Token: 0x0600A3A2 RID: 41890 RVA: 0x004EC6C0 File Offset: 0x004EA8C0
		public Task AttachCard(int count = 1)
		{
			VideocardInstaller.Struct654 @struct;
			@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
			@struct.videocardInstaller_0 = this;
			@struct.count = count;
			@struct.int_0 = -1;
			@struct.asyncTaskMethodBuilder_0.Start<VideocardInstaller.Struct654>(ref @struct);
			return @struct.asyncTaskMethodBuilder_0.Task;
		}

		// Token: 0x0600A3A3 RID: 41891 RVA: 0x004EC70C File Offset: 0x004EA90C
		public void DetachCard()
		{
			if (this.int_0 <= 0)
			{
				return;
			}
			this.int_0--;
			if (!VideocardInstaller.IsInited)
			{
				return;
			}
			int num = this.int_0;
			if (num >= this.list_0.Count)
			{
				Debug.LogErrorFormat("cardIndex: {0}, count of installed cards: {1}", new object[]
				{
					num,
					this.list_0.Count
				});
				return;
			}
			UnityEngine.Object obj = this.list_0[num];
			this.list_0.RemoveAt(num);
			UnityEngine.Object.Destroy(obj);
		}

		// Token: 0x0600A3A4 RID: 41892 RVA: 0x004EC798 File Offset: 0x004EA998
		public static Task Init(MongoID templateId)
		{
			VideocardInstaller.Class1953 @class = new VideocardInstaller.Class1953();
			VideocardInstaller.item_0 = Singleton<ItemFactoryClass>.Instance.GetPresetItem(templateId);
			@class.source = new TaskCompletionSource<bool>();
			string[] keys = new string[]
			{
				VideocardInstaller.item_0.Prefab.path
			};
			VideocardInstaller.gclass1661_0 = Singleton<IEasyAssets>.Instance.Retain(keys, null, default(CancellationToken));
			GClass1857.WaitForAllBundles(VideocardInstaller.gclass1661_0, new Action(@class.method_0), default(CancellationToken), null);
			VideocardInstaller.IsInited = true;
			return @class.source.Task;
		}

		// Token: 0x0600A3A5 RID: 41893 RVA: 0x001E4A9F File Offset: 0x001E2C9F
		public static void ReleaseBundles()
		{
			DependencyGraphClass<IEasyBundle>.GClass1661 gclass = VideocardInstaller.gclass1661_0;
			if (gclass != null)
			{
				gclass.Release();
			}
			VideocardInstaller.gclass1661_0 = null;
			VideocardInstaller.IsInited = false;
		}

		// Token: 0x040084CA RID: 33994
		[SerializeField]
		private Transform[] _points;

		// Token: 0x040084CB RID: 33995
		[CompilerGenerated]
		private static bool bool_0;

		// Token: 0x040084CC RID: 33996
		private readonly List<GameObject> list_0 = new List<GameObject>();

		// Token: 0x040084CD RID: 33997
		private int int_0;

		// Token: 0x040084CE RID: 33998
		private PoolManagerClass poolManagerClass;

		// Token: 0x040084CF RID: 33999
		private static Item item_0;

		// Token: 0x040084D0 RID: 34000
		private static DependencyGraphClass<IEasyBundle>.GClass1661 gclass1661_0;

		// Token: 0x02002DAF RID: 11695
		[CompilerGenerated]
		public class Class1953
		{
			// Token: 0x06013473 RID: 78963 RVA: 0x00249637 File Offset: 0x00247837
			public void method_0()
			{
				this.source.SetResult(true);
			}

			// Token: 0x0400FEAA RID: 65194
			public TaskCompletionSource<bool> source;
		}
	}
}
