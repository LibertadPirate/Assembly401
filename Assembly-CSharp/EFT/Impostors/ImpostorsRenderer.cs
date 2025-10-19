using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using Comfort.Common;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;

namespace EFT.Impostors
{
	// Token: 0x02001553 RID: 5459
	[ExecuteInEditMode]
	[GAttribute8(20002)]
	public class ImpostorsRenderer : MonoBehaviourSingleton<ImpostorsRenderer>
	{
		// Token: 0x17001A5B RID: 6747
		// (get) Token: 0x0600AD4C RID: 44364 RVA: 0x001EB20D File Offset: 0x001E940D
		// (set) Token: 0x0600AD4D RID: 44365 RVA: 0x00506C98 File Offset: 0x00504E98
		public AmplifyImpostorsArray ImpostorsArray
		{
			get
			{
				return this._impostorsArray;
			}
			set
			{
				if (this._impostorsArray != null)
				{
					this._impostorsArray.RegisterEvent -= this.method_0;
					this._impostorsArray.UnregisterEvent -= this.method_1;
				}
				this.method_14();
				this._impostorsArray = value;
				if (!(this._impostorsArray == null) && base.enabled)
				{
					this._impostorsArray.RegisterEvent += this.method_0;
					this._impostorsArray.UnregisterEvent += this.method_1;
					this.Refresh();
					return;
				}
			}
		}

		// Token: 0x17001A5C RID: 6748
		// (get) Token: 0x0600AD4E RID: 44366 RVA: 0x001EB215 File Offset: 0x001E9415
		// (set) Token: 0x0600AD4F RID: 44367 RVA: 0x001EB21D File Offset: 0x001E941D
		public EImpostorsShadowMode ShadowMode
		{
			get
			{
				return this._shadowMode;
			}
			set
			{
				this._shadowMode = value;
				this.method_2();
			}
		}

		// Token: 0x17001A5D RID: 6749
		// (get) Token: 0x0600AD50 RID: 44368 RVA: 0x001EB22C File Offset: 0x001E942C
		public int ImpostorsToRenderCount
		{
			get
			{
				Class2100 @class = this.class2100_0;
				if (@class == null)
				{
					return 0;
				}
				return @class.ImpostorsToRenderCount;
			}
		}

		// Token: 0x0600AD51 RID: 44369 RVA: 0x001EB23F File Offset: 0x001E943F
		public void method_0()
		{
			this.Refresh();
		}

		// Token: 0x0600AD52 RID: 44370 RVA: 0x001EB247 File Offset: 0x001E9447
		public void method_1()
		{
			this.method_14();
		}

		// Token: 0x0600AD53 RID: 44371 RVA: 0x001EB24F File Offset: 0x001E944F
		public override void Awake()
		{
			base.Awake();
		}

		// Token: 0x0600AD54 RID: 44372 RVA: 0x001EB257 File Offset: 0x001E9457
		public void OnEnable()
		{
			if (this._impostorsArray == null)
			{
				return;
			}
			this.method_3();
			this.method_11();
		}

		// Token: 0x0600AD55 RID: 44373 RVA: 0x001EB274 File Offset: 0x001E9474
		public void OnDisable()
		{
			if (this._impostorsArray == null)
			{
				return;
			}
			this.method_4();
			this.method_14();
			Class2100 @class = Interlocked.Exchange<Class2100>(ref this.class2100_0, null);
			if (@class == null)
			{
				return;
			}
			@class.Dispose();
		}

		// Token: 0x0600AD56 RID: 44374 RVA: 0x001EB2A7 File Offset: 0x001E94A7
		public void LateUpdate()
		{
			if (!this.bool_0)
			{
				return;
			}
			this.method_2();
		}

		// Token: 0x0600AD57 RID: 44375 RVA: 0x00506D3C File Offset: 0x00504F3C
		public void method_2()
		{
			this.bool_0 = false;
			this.bool_1 = false;
			if (!(this._impostorsArray == null) && this.dictionary_0.Count > 0)
			{
				List<Class2101> groups = this.dictionary_0.Values.OrderBy(new Func<Class2101, uint>(ImpostorsRenderer.Class2111.class2111_0.method_0)).ToList<Class2101>();
				SharedGameSettingsClass instance = Singleton<SharedGameSettingsClass>.Instance;
				SharedGameSettingsClass.GClass2390<GraphicsSettingsClass, GameGraphicsClass> gclass = (instance != null) ? instance.Graphics : null;
				int firstMipLevel = (gclass != null) ? GraphicsSettingsClass.TextureQualityToMipBias(gclass.Settings.TextureQuality.Value) : 0;
				this.class2100_0.Update(this._impostorsArray, groups, firstMipLevel, this._shadowMode);
				return;
			}
			Class2100 @class = this.class2100_0;
			if (@class == null)
			{
				return;
			}
			@class.method_0();
		}

		// Token: 0x0600AD58 RID: 44376 RVA: 0x00506E04 File Offset: 0x00505004
		public void method_3()
		{
			if (this.class2100_0 == null)
			{
				this.class2100_0 = new Class2100();
			}
			this._impostorsArray.RegisterEvent += this.method_0;
			this._impostorsArray.UnregisterEvent += this.method_1;
			SceneManager.activeSceneChanged += this.method_6;
			SceneManager.sceneLoaded += this.method_5;
			AmplifyImpostorsArrayElement.AddedEvent += this.method_9;
			AmplifyImpostorsArrayElement.RemovedEvent += this.method_10;
			AmplifyImpostorsArrayElement.EnableChangedEvent += this.method_7;
			Camera.onPreCull = (Camera.CameraCallback)Delegate.Combine(Camera.onPreCull, new Camera.CameraCallback(this.method_13));
			SharedGameSettingsClass instance = Singleton<SharedGameSettingsClass>.Instance;
			SharedGameSettingsClass.GClass2390<GraphicsSettingsClass, GameGraphicsClass> gclass = (instance != null) ? instance.Graphics : null;
			this.action_0 = ((gclass != null) ? gclass.Settings.TextureQuality.Subscribe(new Action<int>(this.method_8)) : null);
		}

		// Token: 0x0600AD59 RID: 44377 RVA: 0x00506F04 File Offset: 0x00505104
		public void method_4()
		{
			this._impostorsArray.RegisterEvent -= this.method_0;
			this._impostorsArray.UnregisterEvent -= this.method_1;
			SceneManager.activeSceneChanged -= this.method_6;
			SceneManager.sceneLoaded -= this.method_5;
			AmplifyImpostorsArrayElement.AddedEvent -= this.method_9;
			AmplifyImpostorsArrayElement.RemovedEvent -= this.method_10;
			AmplifyImpostorsArrayElement.EnableChangedEvent -= this.method_7;
			Camera.onPreCull = (Camera.CameraCallback)Delegate.Remove(Camera.onPreCull, new Camera.CameraCallback(this.method_13));
			Action action = Interlocked.Exchange<Action>(ref this.action_0, null);
			if (action == null)
			{
				return;
			}
			action();
		}

		// Token: 0x0600AD5A RID: 44378 RVA: 0x001EB2B8 File Offset: 0x001E94B8
		public void method_5(Scene scene, LoadSceneMode sceneMode)
		{
			if (this.bool_1)
			{
				this.method_2();
			}
		}

		// Token: 0x0600AD5B RID: 44379 RVA: 0x001EB2C8 File Offset: 0x001E94C8
		public void method_6(Scene scene, Scene next)
		{
			if (next != base.gameObject.scene)
			{
				return;
			}
			this.Refresh();
		}

		// Token: 0x0600AD5C RID: 44380 RVA: 0x001EB2E4 File Offset: 0x001E94E4
		public void method_7(AmplifyImpostorsArrayElement impostor, bool enable)
		{
			Class2100 @class = this.class2100_0;
			if (@class == null)
			{
				return;
			}
			@class.EnablesChanged();
		}

		// Token: 0x0600AD5D RID: 44381 RVA: 0x001EB2F6 File Offset: 0x001E94F6
		public void method_8(int textureQuality)
		{
			this.method_2();
		}

		// Token: 0x0600AD5E RID: 44382 RVA: 0x00506FCC File Offset: 0x005051CC
		public void method_9(AmplifyImpostorsArrayElement impostor)
		{
			if (this.MaxImpostorsCount > 0 && this.int_0 >= this.MaxImpostorsCount)
			{
				Debug.LogError(string.Format("_impostorsCount:{0} MaxImpostorsCount:{1}", this.int_0, this.MaxImpostorsCount));
				return;
			}
			LODGroup lodgroup;
			if (impostor.TryGetComponent<LODGroup>(out lodgroup) || impostor.transform.parent.TryGetComponent<LODGroup>(out lodgroup))
			{
				lodgroup.RecalculateBounds();
			}
			uint typeId = impostor.TypeId;
			Class2101 @class;
			if (!this.dictionary_0.TryGetValue(typeId, out @class))
			{
				@class = new Class2101(typeId);
				this.dictionary_0.Add(typeId, @class);
			}
			if (@class.List_0.Contains(impostor))
			{
				return;
			}
			@class.List_0.Add(impostor);
			this.int_0++;
			if (impostor.gameObject.scene.isLoaded)
			{
				this.bool_0 = true;
				return;
			}
			this.bool_1 = true;
		}

		// Token: 0x0600AD5F RID: 44383 RVA: 0x005070B4 File Offset: 0x005052B4
		public void method_10(AmplifyImpostorsArrayElement impostor)
		{
			uint typeId = impostor.TypeId;
			Class2101 @class;
			if (!this.dictionary_0.TryGetValue(typeId, out @class))
			{
				return;
			}
			if (!@class.List_0.Remove(impostor))
			{
				return;
			}
			this.int_0--;
			if (@class.List_0.Count == 0)
			{
				this.dictionary_0.Remove(typeId);
			}
			this.bool_0 = true;
		}

		// Token: 0x0600AD60 RID: 44384 RVA: 0x00507118 File Offset: 0x00505318
		public void method_11()
		{
			List<AmplifyImpostorsArrayElement> list = GClass870.FindObjectsOfTypeAll<AmplifyImpostorsArrayElement>();
			for (int i = 0; i < list.Count; i++)
			{
				AmplifyImpostorsArrayElement amplifyImpostorsArrayElement = list[i];
				if (amplifyImpostorsArrayElement.isActiveAndEnabled)
				{
					this.method_9(amplifyImpostorsArrayElement);
				}
			}
			this.method_2();
		}

		// Token: 0x0600AD61 RID: 44385 RVA: 0x0050715C File Offset: 0x0050535C
		public void method_12(Camera currentCamera, CommandBuffer renderObjectsCmdBuf, uint impostorsPerFrame, out int impostorsRest)
		{
			impostorsRest = 0;
			if (this.dictionary_0.Count == 0)
			{
				return;
			}
			if (currentCamera == null)
			{
				return;
			}
			if (Application.isPlaying && !ImpostorsRenderer.smethod_0(currentCamera))
			{
				return;
			}
			if (!this.bool_0 && !this.bool_1)
			{
				this.class2100_0.method_6(currentCamera, renderObjectsCmdBuf, impostorsPerFrame, out impostorsRest);
				return;
			}
		}

		// Token: 0x0600AD62 RID: 44386 RVA: 0x005071B8 File Offset: 0x005053B8
		public void method_13(Camera currentCamera)
		{
			if (this.dictionary_0.Count == 0)
			{
				return;
			}
			if (currentCamera == null)
			{
				return;
			}
			if (Application.isPlaying && !ImpostorsRenderer.smethod_0(currentCamera))
			{
				return;
			}
			if (!this.bool_0 && !this.bool_1)
			{
				this.class2100_0.OnPreCull(currentCamera);
				return;
			}
		}

		// Token: 0x0600AD63 RID: 44387 RVA: 0x0050720C File Offset: 0x0050540C
		public static bool smethod_0(Component camera)
		{
			bool flag = camera.CompareTag("OpticCamera");
			return camera.CompareTag("MainCamera") || flag;
		}

		// Token: 0x0600AD64 RID: 44388 RVA: 0x001EB2FE File Offset: 0x001E94FE
		public void method_14()
		{
			this.dictionary_0.Clear();
			Class2100 @class = this.class2100_0;
			if (@class != null)
			{
				@class.method_0();
			}
			this.int_0 = 0;
			this.bool_0 = false;
		}

		// Token: 0x0600AD65 RID: 44389 RVA: 0x001EB32A File Offset: 0x001E952A
		public void Refresh()
		{
			this.method_4();
			this.method_14();
			this.method_3();
			this.method_11();
			this.bool_0 = true;
			Singleton<ImpostorsRenderer>.Instance = this;
		}

		// Token: 0x04008BA5 RID: 35749
		private Action action_0;

		// Token: 0x04008BA6 RID: 35750
		[SerializeField]
		[HideInInspector]
		private AmplifyImpostorsArray _impostorsArray;

		// Token: 0x04008BA7 RID: 35751
		[SerializeField]
		[HideInInspector]
		private EImpostorsShadowMode _shadowMode;

		// Token: 0x04008BA8 RID: 35752
		[SerializeField]
		private int MaxImpostorsCount;

		// Token: 0x04008BA9 RID: 35753
		[SerializeField]
		private bool _drawGizmos;

		// Token: 0x04008BAA RID: 35754
		private readonly Dictionary<uint, Class2101> dictionary_0 = new Dictionary<uint, Class2101>();

		// Token: 0x04008BAB RID: 35755
		private int int_0;

		// Token: 0x04008BAC RID: 35756
		private bool bool_0;

		// Token: 0x04008BAD RID: 35757
		private bool bool_1;

		// Token: 0x04008BAE RID: 35758
		private Class2100 class2100_0;

		// Token: 0x02002EEE RID: 12014
		[CompilerGenerated]
		[Serializable]
		public class Class2111
		{
			// Token: 0x060137BC RID: 79804 RVA: 0x0024B8CB File Offset: 0x00249ACB
			public uint method_0(Class2101 group)
			{
				return group.UInt32_0;
			}

			// Token: 0x040103B2 RID: 66482
			public static readonly ImpostorsRenderer.Class2111 class2111_0 = new ImpostorsRenderer.Class2111();

			// Token: 0x040103B3 RID: 66483
			public static Func<Class2101, uint> func_0;
		}
	}
}
