using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using Comfort.Common;
using EFT.AssetsManager;
using EFT.CameraControl;
using EFT.InventoryLogic;
using JetBrains.Annotations;
using UnityEngine;
using UnityEngine.Serialization;

namespace EFT.UI.WeaponModding
{
	// Token: 0x02001FD4 RID: 8148
	public class WeaponPreview : MonoBehaviour
	{
		// Token: 0x170029EA RID: 10730
		// (get) Token: 0x0600FB3F RID: 64319 RVA: 0x00221B34 File Offset: 0x0021FD34
		public Camera WeaponPreviewCamera
		{
			get
			{
				return this.camera_0;
			}
		}

		// Token: 0x0600FB40 RID: 64320 RVA: 0x00221B3C File Offset: 0x0021FD3C
		public void Awake()
		{
			this._cameraTemplate.gameObject.SetActive(false);
		}

		// Token: 0x0600FB41 RID: 64321 RVA: 0x005FB760 File Offset: 0x005F9960
		public void Init()
		{
			base.gameObject.SetActive(true);
			if (this.transform_0 == null)
			{
				this.method_1();
			}
			if (this.Rotator == null)
			{
				this.method_0();
			}
			if (this.WeaponPreviewCamera == null)
			{
				this.method_2();
			}
		}

		// Token: 0x0600FB42 RID: 64322 RVA: 0x005FB7B8 File Offset: 0x005F99B8
		public void SetupItemPreview([CanBeNull] Item item, Action onLoadingStart = null, Action onLoadingFinished = null, Callback onFinished = null, bool setAsClosest = true, Vector3? initialRotation = null, bool enableWeaponLights = true)
		{
			WeaponPreview.Class3271 @class = new WeaponPreview.Class3271();
			@class.weaponPreview_0 = this;
			@class.onLoadingFinished = onLoadingFinished;
			@class.item = item;
			@class.setAsClosest = setAsClosest;
			@class.onFinished = onFinished;
			CancellationTokenSource cancellationTokenSource = this.cancellationTokenSource_0;
			if (cancellationTokenSource != null)
			{
				cancellationTokenSource.Cancel();
			}
			if (@class.item == null)
			{
				this.method_4();
				this.method_8();
				return;
			}
			this.nullable_1 = initialRotation;
			this.Init();
			if (this.gclass1661_0 != null)
			{
				CancellationTokenSource cancellationTokenSource2 = this.cancellationTokenSource_0;
				if (cancellationTokenSource2 != null)
				{
					cancellationTokenSource2.Cancel();
				}
				this.cancellationTokenSource_0 = null;
			}
			if (this.item_0 != @class.item)
			{
				this.ResetRotator(-1f);
			}
			this.action_0 = Singleton<SharedGameSettingsClass>.Instance.Graphics.Settings.DisplaySettings.Bind(new Action<GStruct293>(this.method_3));
			this.item_0 = @class.item;
			this.list_0.Clear();
			this.method_10();
			Weapon weapon = @class.item as Weapon;
			if (weapon != null && enableWeaponLights)
			{
				foreach (LightComponent lightComponent in weapon.Mods.GetComponents<LightComponent>().Where(new Func<LightComponent, bool>(WeaponPreview.Class3270.class3270_0.method_0)))
				{
					this.list_0.Add(lightComponent);
					lightComponent.IsActive = true;
				}
			}
			if (onLoadingStart != null)
			{
				onLoadingStart();
			}
			@class.tokensToLoad = @class.item.GetAllBundleTokens();
			GClass1857.WaitForAllBundles(@class.tokensToLoad, new Action(@class.method_0), (this.cancellationTokenSource_0 = new CancellationTokenSource()).Token, null);
		}

		// Token: 0x0600FB43 RID: 64323 RVA: 0x00221B4F File Offset: 0x0021FD4F
		public void method_0()
		{
			this.Rotator = new GameObject("Rotator").transform;
			this.Rotator.SetParent(this.transform_0);
			this.Rotator.ResetTransform();
		}

		// Token: 0x0600FB44 RID: 64324 RVA: 0x005FB978 File Offset: 0x005F9B78
		public void method_1()
		{
			this.transform_0 = new GameObject("Rotator parent").transform;
			this.transform_0.SetParent(null, false);
			this.transform_0.ResetTransform();
			this.transform_0.position = new Vector3(0f, base.transform.localPosition.y, 0f);
		}

		// Token: 0x0600FB45 RID: 64325 RVA: 0x005FB9DC File Offset: 0x005F9BDC
		public void method_2()
		{
			this.camera_0 = UnityEngine.Object.Instantiate<Camera>(this._cameraTemplate, this.transform_0);
			Transform transform = this.WeaponPreviewCamera.transform;
			transform.ResetTransform();
			transform.position = new Vector3(0f, 0f, this._cameraTemplate.transform.position.z);
			this.WeaponPreviewCamera.gameObject.SetActive(true);
			this.WeaponPreviewCamera.enabled = true;
		}

		// Token: 0x0600FB46 RID: 64326 RVA: 0x00221B82 File Offset: 0x0021FD82
		public void method_3(GStruct293 _)
		{
			this.WaitOneFrame(new Action(this.method_11));
		}

		// Token: 0x0600FB47 RID: 64327 RVA: 0x00221B97 File Offset: 0x0021FD97
		public void method_4()
		{
			if (this.gclass1661_1 == null)
			{
				return;
			}
			this.gclass1661_1.Release();
			this.gclass1661_1 = null;
		}

		// Token: 0x0600FB48 RID: 64328 RVA: 0x005FBA58 File Offset: 0x005F9C58
		public void method_5(GameObject itemGameObject, Vector3? initialRotation = null)
		{
			itemGameObject.transform.ResetTransform();
			if (this.transform_2 == null)
			{
				this.transform_2 = new GameObject("Preview Pivot").transform;
			}
			if (this.transform_1 == null)
			{
				this.transform_1 = new GameObject("Positioned Object").transform;
			}
			PreviewPivot component = itemGameObject.GetComponent<PreviewPivot>();
			if (component != null)
			{
				itemGameObject.transform.localPosition = -component.pivotPosition;
				this.transform_2.localRotation = ((initialRotation == null) ? component.Icon.rotation : Quaternion.Euler(initialRotation.Value));
			}
			else
			{
				this.transform_2.localPosition = WeaponPreview.GetBounds(itemGameObject).center;
			}
			ModPlacer component2 = itemGameObject.GetComponent<ModPlacer>();
			if (component2 != null)
			{
				component2.enabled = false;
			}
			itemGameObject.transform.SetParent(this.transform_2, false);
			Animator[] componentsInChildren = this.transform_2.GetComponentsInChildren<Animator>(true);
			for (int i = 0; i < componentsInChildren.Length; i++)
			{
				componentsInChildren[i].enabled = false;
			}
			this.transform_2.SetParent(this.transform_1.transform, false);
			this.transform_2.localScale = ((component != null) ? component.scale : Vector3.one);
		}

		// Token: 0x0600FB49 RID: 64329 RVA: 0x005FBBB0 File Offset: 0x005F9DB0
		public static Bounds GetBounds(GameObject itemGameObject)
		{
			IEnumerable<Bounds> enumerable = itemGameObject.GetComponentsInChildren<Renderer>(false).Where(new Func<Renderer, bool>(WeaponPreview.Class3270.class3270_0.method_1)).Select(new Func<Renderer, Bounds>(WeaponPreview.Class3270.class3270_0.method_2)).Where(new Func<Bounds, bool>(WeaponPreview.Class3270.class3270_0.method_3));
			Bounds[] source = (enumerable as Bounds[]) ?? enumerable.ToArray<Bounds>();
			if (!source.Any<Bounds>())
			{
				return default(Bounds);
			}
			return source.Aggregate(new Func<Bounds, Bounds, Bounds>(WeaponPreview.Class3270.class3270_0.method_4));
		}

		// Token: 0x0600FB4A RID: 64330 RVA: 0x005FBC7C File Offset: 0x005F9E7C
		public void ResetRotator(float defaultZ)
		{
			if (this.WeaponPreviewCamera == null)
			{
				return;
			}
			this.Rotator.localRotation = Quaternion.identity;
			Transform transform = this.WeaponPreviewCamera.transform;
			Vector3 position = transform.position;
			position = new Vector3(position.x, position.y, 0f);
			transform.position = position;
			Vector3 localPosition = transform.localPosition;
			localPosition.z = defaultZ;
			transform.localPosition = localPosition;
			this.float_0 = 0f;
			this.float_1 = 0f;
		}

		// Token: 0x0600FB4B RID: 64331 RVA: 0x005FBD04 File Offset: 0x005F9F04
		public void Rotate(float angle, float tilt = 0f, float minTilt = -30f, float maxTilt = 30f)
		{
			if (this.Rotator == null)
			{
				return;
			}
			this.float_0 -= angle * 0.3f;
			if (this.float_0 >= 360f)
			{
				this.float_0 -= 360f;
			}
			else if (this.float_0 < -360f)
			{
				this.float_0 += 360f;
			}
			int num = (Mathf.Cos(0.017453292f * this.float_0) >= 0f) ? 1 : -1;
			this.float_1 += tilt * 0.3f * (float)num;
			if (Math.Abs(minTilt) > Mathf.Epsilon && Math.Abs(maxTilt) > Mathf.Epsilon)
			{
				this.float_1 = Mathf.Clamp(this.float_1, minTilt, maxTilt);
			}
			this.Rotator.localRotation = Quaternion.Euler(this.float_1, this.float_0, 0f);
		}

		// Token: 0x0600FB4C RID: 64332 RVA: 0x005FBDF8 File Offset: 0x005F9FF8
		public void Zoom(float zoom)
		{
			if (this.nullable_0 == null)
			{
				return;
			}
			Transform transform = this.WeaponPreviewCamera.transform;
			transform.Translate(new Vector3(0f, 0f, zoom));
			if (zoom > 0f && !this.WeaponPreviewCamera.IsFullyVisibleByCamera(this.nullable_0.Value))
			{
				do
				{
					transform.Translate(new Vector3(0f, 0f, -0.01f));
				}
				while (!this.WeaponPreviewCamera.IsFullyVisibleByCamera(this.nullable_0.Value));
			}
			Vector3 localPosition = transform.localPosition;
			localPosition.z = Mathf.Clamp(localPosition.z, -2.7f, -0.45f);
			transform.localPosition = localPosition;
		}

		// Token: 0x0600FB4D RID: 64333 RVA: 0x00221BB4 File Offset: 0x0021FDB4
		public void OnDisable()
		{
			this.Hide();
		}

		// Token: 0x0600FB4E RID: 64334 RVA: 0x00221BBC File Offset: 0x0021FDBC
		public void OnDestroy()
		{
			this.method_8();
		}

		// Token: 0x0600FB4F RID: 64335 RVA: 0x005FBEB4 File Offset: 0x005FA0B4
		public void Hide()
		{
			Action action = this.action_0;
			if (action != null)
			{
				action();
			}
			this.action_0 = null;
			Weapon weapon = this.item_0 as Weapon;
			if (weapon != null)
			{
				foreach (LightComponent lightComponent in weapon.Mods.GetComponents<LightComponent>().Where(new Func<LightComponent, bool>(this.method_12)))
				{
					lightComponent.IsActive = false;
				}
			}
			this.method_10();
			this.SetupItemPreview(null, null, null, null, true, null, true);
		}

		// Token: 0x0600FB50 RID: 64336 RVA: 0x00221BC4 File Offset: 0x0021FDC4
		public void method_6<T>([CanBeNull] ref T @object) where T : Component
		{
			if (@object == null)
			{
				return;
			}
			UnityEngine.Object.DestroyImmediate(@object.gameObject);
			@object = default(T);
		}

		// Token: 0x0600FB51 RID: 64337 RVA: 0x00221BF2 File Offset: 0x0021FDF2
		public void method_7()
		{
			if (this.gameObject_0 == null)
			{
				return;
			}
			this.gameObject_0.SetActive(false);
			AssetPoolObject.ReturnToPool(this.gameObject_0, true);
			this.gameObject_0 = null;
		}

		// Token: 0x0600FB52 RID: 64338 RVA: 0x00221C22 File Offset: 0x0021FE22
		public void method_8()
		{
			this.method_7();
			this.method_6<Transform>(ref this.Rotator);
			this.method_6<Camera>(ref this.camera_0);
			this.method_6<Transform>(ref this.transform_0);
			this.method_6<Transform>(ref this.transform_1);
		}

		// Token: 0x0600FB53 RID: 64339 RVA: 0x005FBF58 File Offset: 0x005FA158
		public void method_9()
		{
			foreach (Light light in this.transform_1.GetComponentsInChildren<Light>(true))
			{
				this.list_1.Add(new ValueTuple<Light, int>(light, light.cullingMask));
				light.cullingMask = 1 << LayerMaskClass.WeaponPreview;
			}
		}

		// Token: 0x0600FB54 RID: 64340 RVA: 0x005FBFAC File Offset: 0x005FA1AC
		public void method_10()
		{
			foreach (ValueTuple<Light, int> valueTuple in this.list_1)
			{
				Light item = valueTuple.Item1;
				int item2 = valueTuple.Item2;
				item.cullingMask = item2;
			}
			this.list_1.Clear();
		}

		// Token: 0x0600FB56 RID: 64342 RVA: 0x00221C7C File Offset: 0x0021FE7C
		[CompilerGenerated]
		public void method_11()
		{
			if (this._weaponPreviewLights == null)
			{
				return;
			}
			this._weaponPreviewLights.transform.position = Vector3.zero;
			this._weaponPreviewLights.transform.localScale = Vector3.one;
		}

		// Token: 0x0600FB57 RID: 64343 RVA: 0x00221CB7 File Offset: 0x0021FEB7
		[CompilerGenerated]
		public bool method_12(LightComponent x)
		{
			return this.list_0.Contains(x);
		}

		// Token: 0x0400C136 RID: 49462
		[SerializeField]
		private GameObject _weaponPreviewLights;

		// Token: 0x0400C137 RID: 49463
		[FormerlySerializedAs("WeaponPreviewCamera")]
		[SerializeField]
		private Camera _cameraTemplate;

		// Token: 0x0400C138 RID: 49464
		private Camera camera_0;

		// Token: 0x0400C139 RID: 49465
		public Transform Rotator;

		// Token: 0x0400C13A RID: 49466
		private Transform transform_0;

		// Token: 0x0400C13B RID: 49467
		private GameObject gameObject_0;

		// Token: 0x0400C13C RID: 49468
		private DependencyGraphClass<IEasyBundle>.GClass1661 gclass1661_0;

		// Token: 0x0400C13D RID: 49469
		private DependencyGraphClass<IEasyBundle>.GClass1661 gclass1661_1;

		// Token: 0x0400C13E RID: 49470
		private Bounds? nullable_0;

		// Token: 0x0400C13F RID: 49471
		private readonly List<LightComponent> list_0 = new List<LightComponent>(16);

		// Token: 0x0400C140 RID: 49472
		[TupleElementNames(new string[]
		{
			"light",
			"mask"
		})]
		private readonly List<ValueTuple<Light, int>> list_1 = new List<ValueTuple<Light, int>>(16);

		// Token: 0x0400C141 RID: 49473
		private CancellationTokenSource cancellationTokenSource_0;

		// Token: 0x0400C142 RID: 49474
		private Item item_0;

		// Token: 0x0400C143 RID: 49475
		private float float_0;

		// Token: 0x0400C144 RID: 49476
		private float float_1;

		// Token: 0x0400C145 RID: 49477
		private Action action_0;

		// Token: 0x0400C146 RID: 49478
		private Vector3? nullable_1;

		// Token: 0x0400C147 RID: 49479
		private Transform transform_1;

		// Token: 0x0400C148 RID: 49480
		private Transform transform_2;

		// Token: 0x02003702 RID: 14082
		[CompilerGenerated]
		[Serializable]
		public class Class3270
		{
			// Token: 0x0601537B RID: 86907 RVA: 0x0025E870 File Offset: 0x0025CA70
			public bool method_0(LightComponent x)
			{
				return !x.IsActive;
			}

			// Token: 0x0601537C RID: 86908 RVA: 0x0025E87B File Offset: 0x0025CA7B
			public bool method_1(Renderer x)
			{
				return !x.name.Contains("linza") && x.name != "MuzzleJetCombinedMesh";
			}

			// Token: 0x0601537D RID: 86909 RVA: 0x0025E8A1 File Offset: 0x0025CAA1
			public Bounds method_2(Renderer r)
			{
				return r.bounds;
			}

			// Token: 0x0601537E RID: 86910 RVA: 0x0025E8A9 File Offset: 0x0025CAA9
			public bool method_3(Bounds b)
			{
				return b.extents != Vector3.zero;
			}

			// Token: 0x0601537F RID: 86911 RVA: 0x0025E8BC File Offset: 0x0025CABC
			public Bounds method_4(Bounds current, Bounds next)
			{
				current.Encapsulate(next);
				return current;
			}

			// Token: 0x04011F1E RID: 73502
			public static readonly WeaponPreview.Class3270 class3270_0 = new WeaponPreview.Class3270();

			// Token: 0x04011F1F RID: 73503
			public static Func<LightComponent, bool> func_0;

			// Token: 0x04011F20 RID: 73504
			public static Func<Renderer, bool> func_1;

			// Token: 0x04011F21 RID: 73505
			public static Func<Renderer, Bounds> func_2;

			// Token: 0x04011F22 RID: 73506
			public static Func<Bounds, bool> func_3;

			// Token: 0x04011F23 RID: 73507
			public static Func<Bounds, Bounds, Bounds> func_4;
		}

		// Token: 0x02003703 RID: 14083
		[CompilerGenerated]
		public class Class3271
		{
			// Token: 0x06015381 RID: 86913 RVA: 0x0025E8CF File Offset: 0x0025CACF
			public void method_0()
			{
				this.method_1(this.tokensToLoad);
			}

			// Token: 0x06015382 RID: 86914 RVA: 0x0070E554 File Offset: 0x0070C754
			public void method_1(DependencyGraphClass<IEasyBundle>.GClass1661 tokens)
			{
				this.weaponPreview_0.method_4();
				this.weaponPreview_0.gclass1661_1 = this.weaponPreview_0.gclass1661_0;
				this.weaponPreview_0.gclass1661_0 = tokens;
				Action action = this.onLoadingFinished;
				if (action != null)
				{
					action();
				}
				this.weaponPreview_0.method_4();
				this.weaponPreview_0.method_7();
				this.weaponPreview_0.gameObject_0 = Singleton<PoolManagerClass>.Instance.CreateCleanLootPrefab(this.item, ECameraType.Default, null);
				this.weaponPreview_0.gameObject_0.SetActive(true);
				this.weaponPreview_0.method_5(this.weaponPreview_0.gameObject_0, this.weaponPreview_0.nullable_1);
				this.weaponPreview_0.method_9();
				this.weaponPreview_0.transform_1.SetParent(this.weaponPreview_0.Rotator, false);
				this.weaponPreview_0.nullable_0 = new Bounds?(WeaponPreview.GetBounds(this.weaponPreview_0.transform_1.gameObject));
				this.weaponPreview_0.enabled = true;
				TransformHelperClass.SetLayersRecursively(this.weaponPreview_0.gameObject_0, LayerMaskClass.WeaponPreview);
				if (this.setAsClosest)
				{
					this.weaponPreview_0.WeaponPreviewCamera.PlaceInClosestPosition(this.weaponPreview_0.nullable_0.Value, this.weaponPreview_0.item_0.TemplateId, new GStruct55<float>?(new GStruct55<float>
					{
						Min = -2.7f,
						Max = -0.45f
					}));
				}
				Callback callback = this.onFinished;
				if (callback == null)
				{
					return;
				}
				callback.Succeed();
			}

			// Token: 0x04011F24 RID: 73508
			public DependencyGraphClass<IEasyBundle>.GClass1661 tokensToLoad;

			// Token: 0x04011F25 RID: 73509
			public WeaponPreview weaponPreview_0;

			// Token: 0x04011F26 RID: 73510
			public Action onLoadingFinished;

			// Token: 0x04011F27 RID: 73511
			public Item item;

			// Token: 0x04011F28 RID: 73512
			public bool setAsClosest;

			// Token: 0x04011F29 RID: 73513
			public Callback onFinished;
		}
	}
}
