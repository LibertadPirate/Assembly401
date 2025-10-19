using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using JetBrains.Annotations;
using Microsoft.Extensions.ObjectPool;
using UnityEngine;

namespace EFT.AssetsManager
{
	// Token: 0x020020EB RID: 8427
	[DisallowMultipleComponent]
	public class AssetPoolObject : MonoBehaviour
	{
		// Token: 0x06010771 RID: 67441 RVA: 0x0022B4D6 File Offset: 0x002296D6
		static AssetPoolObject()
		{
			AssetPoolObject.objectPool_0.Preallocate(10);
		}

		// Token: 0x17002B7F RID: 11135
		// (get) Token: 0x06010772 RID: 67442 RVA: 0x0022B4F3 File Offset: 0x002296F3
		// (set) Token: 0x06010773 RID: 67443 RVA: 0x0022B4FB File Offset: 0x002296FB
		public bool IsStub { get; set; }

		// Token: 0x17002B80 RID: 11136
		// (get) Token: 0x06010774 RID: 67444 RVA: 0x0022B504 File Offset: 0x00229704
		// (set) Token: 0x06010775 RID: 67445 RVA: 0x0022B50C File Offset: 0x0022970C
		public bool IsInPool { get; set; }

		// Token: 0x06010776 RID: 67446 RVA: 0x0062D93C File Offset: 0x0062BB3C
		public static void ReturnToPool(GameObject gameObject, bool immediate = true)
		{
			if (gameObject == null)
			{
				PoolManagerClass.Logger.LogError("ClearFromChildedPoolObjects.GameObject is null somehow", Array.Empty<object>());
				return;
			}
			AssetPoolObject component = gameObject.GetComponent<AssetPoolObject>();
			if (component == null)
			{
				AssetPoolObject.smethod_2(gameObject, immediate);
				return;
			}
			AssetPoolObject.ReturnToPool(component, immediate);
		}

		// Token: 0x06010777 RID: 67447 RVA: 0x0022B515 File Offset: 0x00229715
		public static void ReturnToPool(AssetPoolObject assetPoolObject, bool immediate = true)
		{
			if (assetPoolObject != null)
			{
				if (!assetPoolObject.IsStub)
				{
					AssetPoolObject.smethod_1(assetPoolObject);
					return;
				}
				AssetPoolObject.smethod_0(assetPoolObject.gameObject, assetPoolObject, immediate);
				AssetPoolObject.smethod_2(assetPoolObject.gameObject, immediate);
			}
		}

		// Token: 0x06010778 RID: 67448 RVA: 0x0062D988 File Offset: 0x0062BB88
		public static void smethod_0(GameObject gameObject, AssetPoolObject parentAssetPoolObject, bool immediate)
		{
			if (gameObject == null)
			{
				return;
			}
			List<AssetPoolObject> list = AssetPoolObject.objectPool_0.Get();
			gameObject.GetComponentsInChildren<AssetPoolObject>(true, list);
			for (int i = list.Count - 1; i >= 0; i--)
			{
				AssetPoolObject assetPoolObject = list[i];
				if (!(assetPoolObject == parentAssetPoolObject))
				{
					if (assetPoolObject.IsStub)
					{
						AssetPoolObject.smethod_2(assetPoolObject.gameObject, immediate);
					}
					else
					{
						AssetPoolObject.smethod_1(assetPoolObject);
					}
				}
			}
			AssetPoolObject.objectPool_0.Return(list);
		}

		// Token: 0x06010779 RID: 67449 RVA: 0x0062DA00 File Offset: 0x0062BC00
		public static void smethod_1(AssetPoolObject assetPoolObject)
		{
			if (assetPoolObject.ginterface503_0 != null)
			{
				if (assetPoolObject.ginterface503_0.IsWillBeDestroyedByParent)
				{
					return;
				}
				if (!assetPoolObject.IsInPool)
				{
					assetPoolObject.ReturnToPool();
					return;
				}
				PoolManagerClass.Logger.LogWarnFields(new object[]
				{
					"Object already in pool",
					assetPoolObject.Name,
					"id",
					assetPoolObject.GetHashCode()
				});
				return;
			}
			else
			{
				AssetPoolObject[] components = assetPoolObject.GetComponents<AssetPoolObject>();
				PoolManagerClass.Logger.LogErrorFields(new object[]
				{
					"Can't return to pool cause _assetsPoolParent == null",
					assetPoolObject.Name,
					"Multiple AssetPoolObject",
					components.Length > 1,
					"id",
					assetPoolObject.GetHashCode()
				});
				if (components.Length > 1)
				{
					UnityEngine.Object.DestroyImmediate(assetPoolObject);
					return;
				}
				AssetPoolObject.smethod_2(assetPoolObject.gameObject, true);
				return;
			}
		}

		// Token: 0x0601077A RID: 67450 RVA: 0x0022B548 File Offset: 0x00229748
		public static void smethod_2(GameObject gameObject, bool immediate)
		{
			if (gameObject == null)
			{
				return;
			}
			PoolManagerClass.Logger.LogTraceFields(new object[]
			{
				"Destroying not a pool object",
				gameObject.name
			});
			if (immediate)
			{
				UnityEngine.Object.DestroyImmediate(gameObject);
				return;
			}
			UnityEngine.Object.Destroy(gameObject);
		}

		// Token: 0x17002B81 RID: 11137
		// (get) Token: 0x0601077B RID: 67451 RVA: 0x0022B586 File Offset: 0x00229786
		public string Name
		{
			get
			{
				if (this.ginterface503_0 == null)
				{
					return base.name;
				}
				return this.ginterface503_0.PoolShortName;
			}
		}

		// Token: 0x0601077C RID: 67452 RVA: 0x0022B5A2 File Offset: 0x002297A2
		public void StoreCollider(Collider coll)
		{
			this.RegisteredCollidersToDisable.Add(new AssetPoolObject.GClass3969
			{
				Collider = coll,
				Layer = coll.gameObject.layer,
				WasEnabled = coll.enabled
			});
		}

		// Token: 0x0601077D RID: 67453 RVA: 0x0062DADC File Offset: 0x0062BCDC
		public virtual void OnGetFromPool()
		{
			foreach (GInterface504 ginterface in this.Components)
			{
				ginterface.OnGetFromPool(this);
			}
			foreach (Renderer renderer in this.Renderers)
			{
				renderer.forceRenderingOff = false;
			}
			this.IsInPool = false;
		}

		// Token: 0x0601077E RID: 67454 RVA: 0x0062DB78 File Offset: 0x0062BD78
		public virtual void ReturnToPool()
		{
			AssetPoolObject.smethod_0(base.gameObject, this, true);
			base.transform.localScale = Vector3.one;
			if (this.IsStub)
			{
				return;
			}
			foreach (GInterface504 ginterface in this.Components)
			{
				ginterface.OnReturnToPool(this);
				ginterface.enabled = false;
			}
			foreach (Component component in this.RegisteredComponentsToClean)
			{
				if (component is Rigidbody)
				{
					UnityEngine.Object.Destroy(component);
				}
				else
				{
					UnityEngine.Object.DestroyImmediate(component);
				}
			}
			this.RegisteredComponentsToClean.Clear();
			foreach (AssetPoolObject.GClass3969 gclass in this.RegisteredCollidersToDisable)
			{
				gclass.Reset();
			}
			this.RegisteredCollidersToDisable.Clear();
			foreach (Renderer renderer in this.Renderers)
			{
				renderer.forceRenderingOff = false;
			}
			if (this.ginterface503_0 == null)
			{
				PoolManagerClass.Logger.LogWarn("Assets pool parent is null", Array.Empty<object>());
				GameObject gameObject = base.gameObject;
				gameObject.SetActive(false);
				UnityEngine.Object.Destroy(gameObject);
				return;
			}
			this.DisposeContainerCollectionView();
			if (this.ginterface503_0.IsDisposed)
			{
				PoolManagerClass.Logger.LogError("Returning asset to pool when the pool is already destroyed. Please find out what causes this.", Array.Empty<object>());
				return;
			}
			this.ginterface503_0.Push(this);
			this.IsInPool = true;
		}

		// Token: 0x0601077F RID: 67455 RVA: 0x0022B5D8 File Offset: 0x002297D8
		public void method_0()
		{
			this.Components = base.gameObject.GetComponentsInChildren<GInterface504>().ToList<GInterface504>();
		}

		// Token: 0x06010780 RID: 67456 RVA: 0x0022B5F0 File Offset: 0x002297F0
		public void RegisterComponent(GInterface504 component)
		{
			this.Components.Add(component);
		}

		// Token: 0x06010781 RID: 67457 RVA: 0x0022B5FE File Offset: 0x002297FE
		public void UnregisterComponent(GInterface504 component)
		{
			this.Components.Remove(component);
		}

		// Token: 0x06010782 RID: 67458 RVA: 0x0022B60D File Offset: 0x0022980D
		public virtual void Init(ResourceTypeStruct resourceType, bool isStub = false)
		{
			this.ResourceType = resourceType;
			this.IsStub = isStub;
		}

		// Token: 0x06010783 RID: 67459 RVA: 0x0062DD4C File Offset: 0x0062BF4C
		public virtual void OnCreatePoolRoleModel()
		{
			this.method_0();
			foreach (GInterface504 ginterface in this.Components)
			{
				ginterface.enabled = false;
				ginterface.OnCreatePoolRoleModel(this);
			}
			foreach (Collider collider in base.gameObject.GetComponentsInChildren<Collider>(true))
			{
				if (!collider.isTrigger)
				{
					this.Colliders.Add(collider);
				}
			}
			Renderer[] componentsInChildren2 = base.gameObject.GetComponentsInChildren<Renderer>(true);
			this.Renderers.Clear();
			foreach (Renderer item in componentsInChildren2)
			{
				this.Renderers.Add(item);
			}
			this.IsInPool = true;
		}

		// Token: 0x06010784 RID: 67460 RVA: 0x0062DE20 File Offset: 0x0062C020
		public virtual void InheritRoleModelData<TAssetPoolObject>(TAssetPoolObject roleModel) where TAssetPoolObject : AssetPoolObject
		{
			this.method_0();
			for (int i = 0; i < this.Components.Count; i++)
			{
				GInterface504 ginterface = this.Components[i];
				GInterface504 roleModel2 = roleModel.Components[i];
				ginterface.InheritRoleModelData(roleModel2);
			}
		}

		// Token: 0x06010785 RID: 67461 RVA: 0x0062DE70 File Offset: 0x0062C070
		public virtual void OnCreatePoolObject<TAssetPoolObject>([CanBeNull] AssetPoolAbstractClass<TAssetPoolObject> assetsPoolParent) where TAssetPoolObject : AssetPoolObject
		{
			this.ginterface503_0 = assetsPoolParent;
			foreach (GInterface504 ginterface in this.Components)
			{
				ginterface.OnCreatePoolObject(this);
			}
			this.IsInPool = true;
		}

		// Token: 0x06010786 RID: 67462 RVA: 0x0022B61D File Offset: 0x0022981D
		public void Destroy<TAssetPoolObject>(AssetPoolAbstractClass<TAssetPoolObject> ownerAssetsPool) where TAssetPoolObject : AssetPoolObject
		{
			if (ownerAssetsPool == this.ginterface503_0)
			{
				this.bool_2 = true;
				UnityEngine.Object.Destroy(base.gameObject);
			}
		}

		// Token: 0x06010787 RID: 67463 RVA: 0x0022B63A File Offset: 0x0022983A
		public virtual void OnDestroy()
		{
			this.DisposeContainerCollectionView();
			this.Renderers.Clear();
		}

		// Token: 0x06010788 RID: 67464 RVA: 0x0062DED0 File Offset: 0x0062C0D0
		public List<Collider> GetColliders(bool includeNestedAssetPoolObjects)
		{
			if (includeNestedAssetPoolObjects)
			{
				AssetPoolObject[] componentsInChildren = base.gameObject.GetComponentsInChildren<AssetPoolObject>(true);
				if (componentsInChildren.Length != 0)
				{
					List<Collider> list = new List<Collider>();
					list.AddRange(this.Colliders);
					foreach (AssetPoolObject assetPoolObject in componentsInChildren)
					{
						list.AddRange(assetPoolObject.Colliders);
					}
					return list;
				}
			}
			return this.Colliders;
		}

		// Token: 0x06010789 RID: 67465 RVA: 0x0022B64D File Offset: 0x0022984D
		public void DisposeContainerCollectionView()
		{
			if (this.ContainerCollectionView != null)
			{
				this.ContainerCollectionView.Dispose();
				this.ContainerCollectionView = null;
			}
		}

		// Token: 0x0601078A RID: 67466 RVA: 0x0062DF30 File Offset: 0x0062C130
		public void CollectOriginallyEnabledComponents()
		{
			this._originallyEnabledComponents.Clear();
			foreach (Component component in base.GetComponentsInChildren<Component>(true))
			{
				if (component.IsEnabledUniversal())
				{
					this._originallyEnabledComponents.Add(component);
				}
			}
		}

		// Token: 0x0601078B RID: 67467 RVA: 0x0062DF78 File Offset: 0x0062C178
		public void SetOriginalComponentsEnabled(bool enabled)
		{
			for (int i = 0; i < this._originallyEnabledComponents.Count; i++)
			{
				Component component = this._originallyEnabledComponents[i];
				if (component != null)
				{
					component.SetEnabledUniversal(enabled);
				}
			}
		}

		// Token: 0x0400CADF RID: 51935
		private static readonly ObjectPool<List<AssetPoolObject>> objectPool_0 = new DefaultObjectPool<List<AssetPoolObject>>(new AssetPoolObject.Class3528());

		// Token: 0x0400CAE0 RID: 51936
		public List<string> PoolHistory = new List<string>();

		// Token: 0x0400CAE1 RID: 51937
		public List<Collider> Colliders = new List<Collider>();

		// Token: 0x0400CAE2 RID: 51938
		public List<GInterface504> Components = new List<GInterface504>();

		// Token: 0x0400CAE3 RID: 51939
		public List<Renderer> Renderers = new List<Renderer>();

		// Token: 0x0400CAE4 RID: 51940
		[SerializeField]
		private List<Component> _originallyEnabledComponents = new List<Component>();

		// Token: 0x0400CAE5 RID: 51941
		[CompilerGenerated]
		private bool bool_0;

		// Token: 0x0400CAE6 RID: 51942
		[CanBeNull]
		public GClass768 ContainerCollectionView;

		// Token: 0x0400CAE7 RID: 51943
		[CompilerGenerated]
		private bool bool_1;

		// Token: 0x0400CAE8 RID: 51944
		protected ResourceTypeStruct ResourceType;

		// Token: 0x0400CAE9 RID: 51945
		private GInterface503 ginterface503_0;

		// Token: 0x0400CAEA RID: 51946
		private bool bool_2;

		// Token: 0x0400CAEB RID: 51947
		public List<Component> RegisteredComponentsToClean = new List<Component>();

		// Token: 0x0400CAEC RID: 51948
		public List<AssetPoolObject.GClass3969> RegisteredCollidersToDisable = new List<AssetPoolObject.GClass3969>();

		// Token: 0x02003866 RID: 14438
		public class Class3528 : PooledObjectPolicy<List<AssetPoolObject>>
		{
			// Token: 0x060157D1 RID: 88017 RVA: 0x00261DD9 File Offset: 0x0025FFD9
			public override List<AssetPoolObject> Create()
			{
				return new List<AssetPoolObject>(10);
			}

			// Token: 0x060157D2 RID: 88018 RVA: 0x00261DE2 File Offset: 0x0025FFE2
			public override bool Return(List<AssetPoolObject> obj)
			{
				obj.Clear();
				return true;
			}
		}

		// Token: 0x02003867 RID: 14439
		public class GClass3969
		{
			// Token: 0x060157D4 RID: 88020 RVA: 0x00261DF3 File Offset: 0x0025FFF3
			public void Reset()
			{
				this.Collider.gameObject.layer = this.Layer;
				this.Collider.enabled = this.WasEnabled;
			}

			// Token: 0x040123D3 RID: 74707
			public Collider Collider;

			// Token: 0x040123D4 RID: 74708
			public int Layer;

			// Token: 0x040123D5 RID: 74709
			public bool WasEnabled;
		}
	}
}
