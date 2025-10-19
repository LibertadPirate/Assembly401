using System;
using System.Runtime.CompilerServices;
using UnityEngine;
using WaterSSR;

namespace EFT.Weather
{
	// Token: 0x0200156C RID: 5484
	public class FactoryWinterController : MonoBehaviour
	{
		// Token: 0x17001A7B RID: 6779
		// (get) Token: 0x0600ADC7 RID: 44487 RVA: 0x001EB6FF File Offset: 0x001E98FF
		// (set) Token: 0x0600ADC8 RID: 44488 RVA: 0x001EB706 File Offset: 0x001E9906
		public static FactoryWinterController Instance { get; set; }

		// Token: 0x17001A7C RID: 6780
		// (get) Token: 0x0600ADC9 RID: 44489 RVA: 0x001EB70E File Offset: 0x001E990E
		public static LoggerClass LoggerClass
		{
			get
			{
				return Class443.Logger;
			}
		}

		// Token: 0x17001A7D RID: 6781
		// (get) Token: 0x0600ADCA RID: 44490 RVA: 0x0050AA20 File Offset: 0x00508C20
		public FactoryWinterController.Class2113 Class2113_0
		{
			get
			{
				FactoryWinterController.Class2113 result;
				if ((result = this.class2113_0) == null)
				{
					result = (this.class2113_0 = new FactoryWinterController.Class2114(this));
				}
				return result;
			}
		}

		// Token: 0x0600ADCB RID: 44491 RVA: 0x001EB715 File Offset: 0x001E9915
		public void OnValidate()
		{
			if (FactoryWinterController.Instance == null)
			{
				FactoryWinterController.Instance = this;
				return;
			}
		}

		// Token: 0x0600ADCC RID: 44492 RVA: 0x001EB72B File Offset: 0x001E992B
		public void Awake()
		{
			FactoryWinterController.Instance = this;
			CameraClass.Instance.OnCameraChanged += this.method_1;
		}

		// Token: 0x0600ADCD RID: 44493 RVA: 0x001EB749 File Offset: 0x001E9949
		public void OnDestroy()
		{
			CameraClass.Instance.OnCameraChanged -= this.method_1;
			this.Class2113_0.vmethod_1();
			FactoryWinterController.Instance = null;
		}

		// Token: 0x0600ADCE RID: 44494 RVA: 0x001EB772 File Offset: 0x001E9972
		public void method_0()
		{
			this.Class2113_0.vmethod_0();
		}

		// Token: 0x0600ADCF RID: 44495 RVA: 0x001EB77F File Offset: 0x001E997F
		public void method_1()
		{
			this.Class2113_0.vmethod_2(CameraClass.Instance);
		}

		// Token: 0x04008C51 RID: 35921
		[CompilerGenerated]
		private static FactoryWinterController factoryWinterController_0;

		// Token: 0x04008C52 RID: 35922
		[SerializeField]
		private SnowWetRenderer _snowWetRenderer;

		// Token: 0x04008C53 RID: 35923
		[SerializeField]
		private SnowFlakes _snowFlakes;

		// Token: 0x04008C54 RID: 35924
		[SerializeField]
		private DepthPhotograper _depthPhotographer;

		// Token: 0x04008C55 RID: 35925
		private Transform transform_0;

		// Token: 0x04008C56 RID: 35926
		private FactoryWinterController.Class2113 class2113_0;

		// Token: 0x02002EEF RID: 12015
		public enum EStatus : byte
		{
			// Token: 0x040103B5 RID: 66485
			Default,
			// Token: 0x040103B6 RID: 66486
			Winter
		}

		// Token: 0x02002EF0 RID: 12016
		public abstract class Class2113 : IDisposable
		{
			// Token: 0x170030D6 RID: 12502
			// (get) Token: 0x060137BD RID: 79805 RVA: 0x0024B8D3 File Offset: 0x00249AD3
			// (set) Token: 0x060137BE RID: 79806 RVA: 0x0024B8DB File Offset: 0x00249ADB
			public FactoryWinterController FactoryWinterController_0 { get; set; }

			// Token: 0x060137BF RID: 79807 RVA: 0x0024B8E4 File Offset: 0x00249AE4
			public Class2113(FactoryWinterController controller, FactoryWinterController.EStatus status)
			{
				this.FactoryWinterController_0 = controller;
				this.EStatus_0 = status;
			}

			// Token: 0x170030D7 RID: 12503
			// (get) Token: 0x060137C0 RID: 79808 RVA: 0x0024B8FA File Offset: 0x00249AFA
			public FactoryWinterController.EStatus EStatus_0 { get; }

			// Token: 0x060137C1 RID: 79809 RVA: 0x0024B902 File Offset: 0x00249B02
			public void Dispose()
			{
				if (this.FactoryWinterController_0 != null && this.FactoryWinterController_0.class2113_0 == this)
				{
					this.FactoryWinterController_0.class2113_0 = null;
				}
				this.FactoryWinterController_0 = null;
			}

			// Token: 0x060137C2 RID: 79810 RVA: 0x0024B933 File Offset: 0x00249B33
			public virtual void vmethod_0()
			{
				FactoryWinterController.LoggerClass.LogError(string.Format("Invalid switch from Status:{0} to {1}", this.EStatus_0, FactoryWinterController.EStatus.Winter), Array.Empty<object>());
			}

			// Token: 0x060137C3 RID: 79811
			public abstract void vmethod_1();

			// Token: 0x060137C4 RID: 79812 RVA: 0x0024B95F File Offset: 0x00249B5F
			public virtual void vmethod_2(CameraClass cameraManager)
			{
				this.FactoryWinterController_0.transform_0 = cameraManager.Camera.transform;
				this.FactoryWinterController_0._depthPhotographer.Render();
			}

			// Token: 0x040103B7 RID: 66487
			[CompilerGenerated]
			[NonSerialized]
			public FactoryWinterController FactoryWinterController_0_1;

			// Token: 0x040103B8 RID: 66488
			[CompilerGenerated]
			[NonSerialized]
			public FactoryWinterController.EStatus Estatus_0;
		}

		// Token: 0x02002EF1 RID: 12017
		public class Class2114 : FactoryWinterController.Class2113
		{
			// Token: 0x060137C5 RID: 79813 RVA: 0x0024B987 File Offset: 0x00249B87
			public Class2114(FactoryWinterController controller) : base(controller, FactoryWinterController.EStatus.Default)
			{
			}

			// Token: 0x060137C6 RID: 79814 RVA: 0x0024B991 File Offset: 0x00249B91
			public override void vmethod_0()
			{
				FactoryWinterController.LoggerClass.LogTrace("StateDefault.SetupWinter", Array.Empty<object>());
				base.FactoryWinterController_0.class2113_0 = new FactoryWinterController.Class2115(base.FactoryWinterController_0);
				base.Dispose();
			}

			// Token: 0x060137C7 RID: 79815 RVA: 0x0024B9C3 File Offset: 0x00249BC3
			public override void vmethod_1()
			{
			}
		}

		// Token: 0x02002EF2 RID: 12018
		public class Class2115 : FactoryWinterController.Class2113
		{
			// Token: 0x060137C8 RID: 79816 RVA: 0x006CC024 File Offset: 0x006CA224
			public Class2115(FactoryWinterController controller) : base(controller, FactoryWinterController.EStatus.Winter)
			{
				base.FactoryWinterController_0._snowWetRenderer.WinterShow = true;
				base.FactoryWinterController_0._snowWetRenderer.enabled = true;
				base.FactoryWinterController_0._snowWetRenderer.Wetting = 1f;
				base.FactoryWinterController_0._snowFlakes.enabled = true;
				WaterRendererv3.DisableSnowMask(false);
				base.FactoryWinterController_0._depthPhotographer.enabled = true;
				base.FactoryWinterController_0._depthPhotographer.Render();
				WeatherObstacle.Instance.gameObject.SetActive(true);
				SeasonObjectsRegistry instance = MonoBehaviourSingleton<SeasonObjectsRegistry>.Instance;
				if (instance != null)
				{
					instance.SetActiveToObjects(false);
				}
				if (StaticDeferredDecalRenderer.Instance != null)
				{
					StaticDeferredDecalRenderer.Instance.ReInitialize();
				}
			}

			// Token: 0x060137C9 RID: 79817 RVA: 0x0024B9C5 File Offset: 0x00249BC5
			public override void vmethod_1()
			{
				base.FactoryWinterController_0._snowWetRenderer.Wetting = 0f;
			}
		}
	}
}
