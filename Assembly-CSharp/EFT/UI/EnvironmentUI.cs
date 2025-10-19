using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using Bsg.GameSettings;
using Comfort.Common;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

namespace EFT.UI
{
	// Token: 0x02001DE8 RID: 7656
	public class EnvironmentUI : MonoBehaviourSingleton<EnvironmentUI>
	{
		// Token: 0x17002826 RID: 10278
		// (get) Token: 0x0600EA7C RID: 60028 RVA: 0x00214A11 File Offset: 0x00212C11
		// (set) Token: 0x0600EA7D RID: 60029 RVA: 0x00214A19 File Offset: 0x00212C19
		public EEventType[] Events
		{
			get
			{
				return this.eeventType_0;
			}
			set
			{
				if (object.Equals(this.eeventType_0, value))
				{
					return;
				}
				this.eeventType_0 = value;
			}
		}

		// Token: 0x17002827 RID: 10279
		// (get) Token: 0x0600EA7E RID: 60030 RVA: 0x00214A31 File Offset: 0x00212C31
		public bool IsActive
		{
			get
			{
				return this.environmentUIRoot_0 != null && this.environmentUIRoot_0.gameObject.activeSelf;
			}
		}

		// Token: 0x0600EA7F RID: 60031 RVA: 0x005BA0EC File Offset: 0x005B82EC
		public override void Awake()
		{
			base.Awake();
			GameSetting<EEnvironmentUIType> environmentUiType = Singleton<SharedGameSettingsClass>.Instance.Game.Settings.EnvironmentUiType;
			this.compositeDisposableClass.BindState<EEnvironmentUIType>(environmentUiType, new Action<EEnvironmentUIType>(this.method_3));
		}

		// Token: 0x0600EA80 RID: 60032 RVA: 0x00214A53 File Offset: 0x00212C53
		public override void OnDestroy()
		{
			base.OnDestroy();
			this.compositeDisposableClass.Dispose();
		}

		// Token: 0x0600EA81 RID: 60033 RVA: 0x005BA12C File Offset: 0x005B832C
		public void SetSessionModeVisual(ESessionMode sessionMode, bool forced)
		{
			this.esessionMode_0 = sessionMode;
			if (this.environmentUIRoot_0 != null)
			{
				this.environmentUIRoot_0.SetSessionMode(sessionMode);
			}
			if (sessionMode == ESessionMode.Regular)
			{
				this.method_0(this._topGlowPveImage, this._topGlowRegularImage, forced);
				return;
			}
			if (sessionMode != ESessionMode.Pve)
			{
				return;
			}
			this.method_0(this._topGlowRegularImage, this._topGlowPveImage, forced);
		}

		// Token: 0x0600EA82 RID: 60034 RVA: 0x005BA18C File Offset: 0x005B838C
		public void method_0(Image imageToFadeOut, Image imageToFadeIn, bool forced)
		{
			EnvironmentUI.Class2820 @class = new EnvironmentUI.Class2820();
			@class.imageToFadeOut = imageToFadeOut;
			if (forced)
			{
				@class.imageToFadeOut.gameObject.SetActive(false);
				imageToFadeIn.gameObject.SetActive(true);
				return;
			}
			@class.imageToFadeOut.color = new Color(1f, 1f, 1f, 0.6f);
			imageToFadeIn.color = new Color(1f, 1f, 1f, 0f);
			@class.imageToFadeOut.gameObject.SetActive(true);
			imageToFadeIn.gameObject.SetActive(true);
			this.sequence_0.Kill(false);
			this.sequence_0 = DOTween.Sequence();
			this.sequence_0.Append(@class.imageToFadeOut.DOFade(0f, 1f)).OnComplete(new TweenCallback(@class.method_0));
			this.sequence_0.Append(imageToFadeIn.DOFade(0.6f, 1f));
		}

		// Token: 0x0600EA83 RID: 60035 RVA: 0x005BA28C File Offset: 0x005B848C
		public Task RefreshEnvironmentAsync()
		{
			EnvironmentUI.Struct1036 @struct;
			@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
			@struct.environmentUI_0 = this;
			@struct.int_0 = -1;
			@struct.asyncTaskMethodBuilder_0.Start<EnvironmentUI.Struct1036>(ref @struct);
			return @struct.asyncTaskMethodBuilder_0.Task;
		}

		// Token: 0x0600EA84 RID: 60036 RVA: 0x005BA2D0 File Offset: 0x005B84D0
		public Task SetEnvironmentAsync(EEnvironmentUIType environmentUiType)
		{
			EnvironmentUI.Struct1038 @struct;
			@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
			@struct.environmentUI_0 = this;
			@struct.environmentUiType = environmentUiType;
			@struct.int_0 = -1;
			@struct.asyncTaskMethodBuilder_0.Start<EnvironmentUI.Struct1038>(ref @struct);
			return @struct.asyncTaskMethodBuilder_0.Task;
		}

		// Token: 0x0600EA85 RID: 60037 RVA: 0x005BA31C File Offset: 0x005B851C
		public Task method_1(string sceneName)
		{
			EnvironmentUI.Struct1037 @struct;
			@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
			@struct.environmentUI_0 = this;
			@struct.sceneName = sceneName;
			@struct.int_0 = -1;
			@struct.asyncTaskMethodBuilder_0.Start<EnvironmentUI.Struct1037>(ref @struct);
			return @struct.asyncTaskMethodBuilder_0.Task;
		}

		// Token: 0x0600EA86 RID: 60038 RVA: 0x00214A66 File Offset: 0x00212C66
		public void ResetRotation()
		{
			if (this.environmentUIRoot_0 != null)
			{
				this.environmentUIRoot_0.ResetRotation();
			}
		}

		// Token: 0x0600EA87 RID: 60039 RVA: 0x005BA368 File Offset: 0x005B8568
		public void SetAsMain(bool isMain, bool rotateForced)
		{
			if (!this.IsActive)
			{
				return;
			}
			this.environmentUIRoot_0.SetEvents(this.Events);
			if (isMain && this.bool_1)
			{
				return;
			}
			if (!this.bool_1 && !isMain)
			{
				if (rotateForced)
				{
					this.Rotate();
				}
				return;
			}
			this.bool_1 = isMain;
			this.environmentUIRoot_0.SetMain(this.bool_1);
		}

		// Token: 0x0600EA88 RID: 60040 RVA: 0x005BA3CC File Offset: 0x005B85CC
		public void ShowEnvironment(bool value)
		{
			this.bool_0 = value;
			if (value)
			{
				this._commonContainer.SmartEnableWithoutHierarchy();
			}
			else
			{
				this._commonContainer.SmartDisableWithoutHierarchy();
			}
			if (this.environmentUIRoot_0 == null)
			{
				return;
			}
			if (value)
			{
				this.environmentUIRoot_0.gameObject.SmartEnableWithoutHierarchy();
				return;
			}
			this.environmentUIRoot_0.gameObject.SmartDisableWithoutHierarchy();
		}

		// Token: 0x0600EA89 RID: 60041 RVA: 0x00214A81 File Offset: 0x00212C81
		public void ChangeShading(EShadingType shadingType)
		{
			this._environmentShading.SetShading(shadingType, false);
		}

		// Token: 0x0600EA8A RID: 60042 RVA: 0x005BA430 File Offset: 0x005B8630
		public void ShowCameraContainer(bool value)
		{
			if (this.environmentUIRoot_0 == null)
			{
				return;
			}
			this.environmentUIRoot_0.SetCameraActive(value);
			if (!GClass2340.InRaid && CameraClass.Instance.Camera != null)
			{
				CameraClass.Instance.Camera.gameObject.SetActive(!value);
			}
		}

		// Token: 0x0600EA8B RID: 60043 RVA: 0x00214A90 File Offset: 0x00212C90
		public void EnableOverlay(bool enable)
		{
			this._environmentShading.SetShadingVisibility(enable, 0.4f);
		}

		// Token: 0x0600EA8C RID: 60044 RVA: 0x00214AA3 File Offset: 0x00212CA3
		public void Rotate()
		{
			if (this.environmentUIRoot_0 != null)
			{
				this.environmentUIRoot_0.RandomRotate();
			}
		}

		// Token: 0x0600EA8D RID: 60045 RVA: 0x005BA48C File Offset: 0x005B868C
		public EEnvironmentUIType method_2()
		{
			if (!Singleton<CustomizationSolverClass>.Instantiated)
			{
				return EnvironmentUI.eenvironmentUIType_0;
			}
			IEnumerable<EEnvironmentUIType> enumerable = Singleton<CustomizationSolverClass>.Instance.GetAvailableEnvironmentUIs(EPlayerSide.Bear).Select(new Func<GClass3676, EEnvironmentUIType>(EnvironmentUI.Class2819.class2819_0.method_0));
			List<EEnvironmentUIType> list = new List<EEnvironmentUIType>();
			foreach (EEnvironmentUIType eenvironmentUIType in enumerable)
			{
				if (eenvironmentUIType != this.eenvironmentUIType_1)
				{
					list.Add(eenvironmentUIType);
				}
			}
			int index = UnityEngine.Random.Range(0, list.Count);
			return list[index];
		}

		// Token: 0x0600EA90 RID: 60048 RVA: 0x00214AF6 File Offset: 0x00212CF6
		[CompilerGenerated]
		public void method_3(EEnvironmentUIType uiType)
		{
			this.SetEnvironmentAsync(uiType).HandleExceptions();
		}

		// Token: 0x0400B21F RID: 45599
		private static readonly List<GameObject> list_0 = new List<GameObject>(4);

		// Token: 0x0400B220 RID: 45600
		private static readonly EEnvironmentUIType eenvironmentUIType_0 = EEnvironmentUIType.WoodEnvironmentUiType;

		// Token: 0x0400B221 RID: 45601
		[SerializeField]
		private Camera _alignmentCamera;

		// Token: 0x0400B222 RID: 45602
		[SerializeField]
		private GameObject _commonContainer;

		// Token: 0x0400B223 RID: 45603
		[SerializeField]
		private Image _topGlowRegularImage;

		// Token: 0x0400B224 RID: 45604
		[SerializeField]
		private Image _topGlowPveImage;

		// Token: 0x0400B225 RID: 45605
		[SerializeField]
		private EnvironmentUI.EnvironmentData[] _environments;

		// Token: 0x0400B226 RID: 45606
		[SerializeField]
		private EnvironmentShading _environmentShading;

		// Token: 0x0400B227 RID: 45607
		private EnvironmentUIRoot environmentUIRoot_0;

		// Token: 0x0400B228 RID: 45608
		private EEnvironmentUIType eenvironmentUIType_1;

		// Token: 0x0400B229 RID: 45609
		private bool bool_0 = true;

		// Token: 0x0400B22A RID: 45610
		private readonly CompositeDisposableClass compositeDisposableClass = new CompositeDisposableClass();

		// Token: 0x0400B22B RID: 45611
		private bool bool_1;

		// Token: 0x0400B22C RID: 45612
		private EEventType[] eeventType_0 = Array.Empty<EEventType>();

		// Token: 0x0400B22D RID: 45613
		private Sequence sequence_0;

		// Token: 0x0400B22E RID: 45614
		private ESessionMode esessionMode_0;

		// Token: 0x02003452 RID: 13394
		[Serializable]
		public class EnvironmentData
		{
			// Token: 0x04011637 RID: 71223
			public EEnvironmentUIType Type;

			// Token: 0x04011638 RID: 71224
			public string[] EligibleVersions;

			// Token: 0x04011639 RID: 71225
			public string SceneName;
		}

		// Token: 0x02003453 RID: 13395
		[CompilerGenerated]
		[Serializable]
		public class Class2819
		{
			// Token: 0x06014B4B RID: 84811 RVA: 0x00258AF3 File Offset: 0x00256CF3
			public EEnvironmentUIType method_0(GClass3676 environment)
			{
				return environment.EnvironmentUIType;
			}

			// Token: 0x0401163A RID: 71226
			public static readonly EnvironmentUI.Class2819 class2819_0 = new EnvironmentUI.Class2819();

			// Token: 0x0401163B RID: 71227
			public static Func<GClass3676, EEnvironmentUIType> func_0;
		}

		// Token: 0x02003454 RID: 13396
		[CompilerGenerated]
		public class Class2820
		{
			// Token: 0x06014B4D RID: 84813 RVA: 0x00258B03 File Offset: 0x00256D03
			public void method_0()
			{
				this.imageToFadeOut.gameObject.SetActive(false);
			}

			// Token: 0x0401163C RID: 71228
			public Image imageToFadeOut;
		}
	}
}
