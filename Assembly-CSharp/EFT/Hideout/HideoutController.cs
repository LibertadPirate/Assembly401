using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using Comfort.Common;
using EFT.UI;
using JetBrains.Annotations;
using Sirenix.OdinInspector;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Serialization;

namespace EFT.Hideout
{
	// Token: 0x020013AC RID: 5036
	public class HideoutController : SerializedMonoBehaviour, GInterface246, IEventSystemHandler
	{
		// Token: 0x170017C2 RID: 6082
		// (get) Token: 0x0600A0F3 RID: 41203 RVA: 0x001E3186 File Offset: 0x001E1386
		public IEnumerable<ELightingLevel> IEnumerable_0
		{
			get
			{
				return HideoutController.ireadOnlyCollection_0.Where(new Func<ELightingLevel, bool>(this.method_8));
			}
		}

		// Token: 0x170017C3 RID: 6083
		// (get) Token: 0x0600A0F4 RID: 41204 RVA: 0x001E319E File Offset: 0x001E139E
		public Dictionary<EAreaType, HideoutArea> Areas
		{
			get
			{
				return this._areas;
			}
		}

		// Token: 0x0600A0F5 RID: 41205 RVA: 0x004E2DE8 File Offset: 0x004E0FE8
		[UsedImplicitly]
		public void Awake()
		{
			foreach (KeyValuePair<EAreaType, HideoutArea> keyValuePair in this.Areas)
			{
				EAreaType eareaType;
				HideoutArea hideoutArea;
				keyValuePair.Deconstruct(out eareaType, out hideoutArea);
				HideoutAreaLevel[] areaLevels = hideoutArea.AreaLevels;
				for (int i = 0; i < areaLevels.Length; i++)
				{
					areaLevels[i].Disable();
				}
			}
			if (!Singleton<CommonUI>.Instantiated)
			{
				return;
			}
			this.hideoutScreenOverlay_0 = Singleton<CommonUI>.Instance.HideoutScreenOverlay;
			Singleton<CommonUI>.Instance.HideoutScreenRear.HideoutCameraController = this._hideoutCameraController;
		}

		// Token: 0x0600A0F6 RID: 41206 RVA: 0x004E2E94 File Offset: 0x004E1094
		public void HideoutAwake()
		{
			HideoutController.Class1894 @class = new HideoutController.Class1894();
			@class.hideoutController_0 = this;
			using (CounterCreatorAbstractClass.StartWithToken("AreasController.Init"))
			{
				@class.hideout = Singleton<HideoutClass>.Instance;
				this.energyControllerClass = @class.hideout.EnergyController;
				this.gclass2421_0 = @class.hideout.CustomizationController;
				this.CustomizationItemsInstaller.Init();
				this.gclass2421_0.Init(this.CustomizationItemsInstaller);
				this.hideoutScreenOverlay_0.ClearLightLevels();
				@class.hideout.OnInited += this.method_4;
				this.energyControllerClass.OnEnergyGenerationChanged += this.method_5;
				this.hideoutScreenOverlay_0.OnLightingLevelChanged += this.method_2;
				this.compositeDisposableClass.AddDisposable(new Action(@class.method_0));
				this.method_3(ELightingLevel.Off, false);
				if (@class.hideout.Events.Contains(EEventType.HalloweenIllumination))
				{
					this.method_3(ELightingLevel.HalloweenLights, false);
				}
				this.method_0(@class.hideout);
				List<AreaData> list = new List<AreaData>();
				foreach (KeyValuePair<EAreaType, HideoutArea> keyValuePair in this.Areas)
				{
					EAreaType eareaType;
					HideoutArea hideoutArea;
					keyValuePair.Deconstruct(out eareaType, out hideoutArea);
					HideoutArea hideoutArea2 = hideoutArea;
					AreaData data = hideoutArea2.Data;
					if (data != null && data.Enabled)
					{
						list.Add(hideoutArea2.Data);
					}
				}
				this._ambianceController.Show(list, this.energyControllerClass.IsEnergyGenerationOn);
				if (@class.hideout.Events.Contains(EEventType.HalloweenIllumination))
				{
					this.hashSet_0.Add(ELightingLevel.HalloweenLights);
				}
				ELightingLevel elightingLevel = GClass2452.GlobalLightingLevel;
				if (!this.hashSet_0.Contains(elightingLevel))
				{
					elightingLevel = this.IEnumerable_0.First<ELightingLevel>();
				}
				this.method_2(elightingLevel);
			}
		}

		// Token: 0x0600A0F7 RID: 41207 RVA: 0x004E30A8 File Offset: 0x004E12A8
		public void method_0(HideoutClass hideout)
		{
			HideoutController.Class1895 @class = new HideoutController.Class1895();
			@class.hideoutController_0 = this;
			@class.hideout = hideout;
			foreach (KeyValuePair<EAreaType, HideoutArea> keyValuePair in this._areas)
			{
				EAreaType eareaType;
				HideoutArea hideoutArea;
				keyValuePair.Deconstruct(out eareaType, out hideoutArea);
				EAreaType eareaType2 = eareaType;
				HideoutArea area = hideoutArea;
				HideoutController.Class1896 class2 = new HideoutController.Class1896();
				class2.class1895_0 = @class;
				class2.data = class2.class1895_0.hideout.InitHideoutArea(eareaType2, area);
				if (class2.data.Enabled)
				{
					if (eareaType2 != EAreaType.Generator)
					{
						if (eareaType2 != EAreaType.Illumination)
						{
							if (eareaType2 == EAreaType.ChristmasIllumination)
							{
								if (class2.data.Enabled)
								{
									if (class2.data.CurrentLevel > 0)
									{
										this.method_3(ELightingLevel.ChristmasLights, false);
									}
									else
									{
										this.compositeDisposableClass.AddDisposable(class2.data.LevelUpdated.Subscribe(new Action<bool>(class2.method_1)));
									}
								}
							}
						}
						else
						{
							for (int i = 1; i <= class2.data.CurrentLevel; i++)
							{
								ELightingLevel value = GClass866<ELightingLevel>.GetValue(i);
								this.method_3(value, false);
							}
							this.compositeDisposableClass.AddDisposable(class2.data.LevelUpdated.Subscribe(new Action<bool>(class2.method_0)));
						}
					}
					else
					{
						this.energyControllerClass.SetSwitchedStatus(class2.data.IsActive);
					}
					class2.behaviour = class2.data.Template.AreaBehaviour;
					if (class2.behaviour == null)
					{
						throw new Exception("Behaviour is null in " + class2.data.Template.Name);
					}
					class2.behaviour.Controller = this;
					this.compositeDisposableClass.AddDisposable(class2.data.OnHover.Subscribe(new Action<bool>(class2.method_2)));
					this.compositeDisposableClass.AddDisposable(new Action(class2.method_3));
				}
			}
		}

		// Token: 0x0600A0F8 RID: 41208 RVA: 0x004E32D8 File Offset: 0x004E14D8
		public void method_1(HideoutClass hideout, AreaData data)
		{
			if (this.hideoutScreenOverlay_0 != null)
			{
				this.hideoutScreenOverlay_0.ClearLightLevels();
			}
			for (int i = 0; i <= data.Template.MaxLevel; i++)
			{
				ELightingLevel item = (ELightingLevel)i;
				if (this.hashSet_0.Contains(item))
				{
					this.hashSet_0.Remove(item);
				}
			}
			for (int j = 0; j <= data.CurrentLevel; j++)
			{
				ELightingLevel level = (ELightingLevel)j;
				this.method_3(level, true);
			}
			if (hideout.Events.Contains(EEventType.HalloweenIllumination))
			{
				this.method_3(ELightingLevel.HalloweenLights, false);
			}
		}

		// Token: 0x0600A0F9 RID: 41209 RVA: 0x004E3364 File Offset: 0x004E1564
		public void method_2(ELightingLevel level)
		{
			if (this.bool_0 && level == this.elightingLevel_0)
			{
				return;
			}
			this.elightingLevel_0 = level;
			GClass2452.GlobalLightingLevel = level;
			this.method_6();
			foreach (KeyValuePair<EAreaType, HideoutArea> keyValuePair in this.Areas)
			{
				EAreaType eareaType;
				HideoutArea hideoutArea;
				keyValuePair.Deconstruct(out eareaType, out hideoutArea);
				hideoutArea.SetLightingLevel(this.elightingLevel_0);
			}
			if (this.hideoutScreenOverlay_0 != null)
			{
				this.hideoutScreenOverlay_0.SetCurrentLightingLevel(level);
			}
			foreach (KeyValuePair<ELightingLevel, GameObject> keyValuePair2 in this._globalLighting)
			{
				ELightingLevel elightingLevel;
				GameObject gameObject;
				keyValuePair2.Deconstruct(out elightingLevel, out gameObject);
				ELightingLevel elightingLevel2 = elightingLevel;
				GameObject gameObject2 = gameObject;
				if (elightingLevel2 != level)
				{
					gameObject2.SetActive(false);
				}
			}
			foreach (KeyValuePair<ELightingLevel, GameObject> keyValuePair2 in this._globalLighting)
			{
				ELightingLevel elightingLevel;
				GameObject gameObject;
				keyValuePair2.Deconstruct(out elightingLevel, out gameObject);
				ELightingLevel elightingLevel3 = elightingLevel;
				GameObject gameObject3 = gameObject;
				if (elightingLevel3 == level)
				{
					gameObject3.SetActive(true);
				}
			}
			this.bool_0 = true;
		}

		// Token: 0x0600A0FA RID: 41210 RVA: 0x004E34C4 File Offset: 0x004E16C4
		public void method_3(ELightingLevel level, bool switchToNewLevel)
		{
			if (Enum.IsDefined(typeof(ELightingLevel), level) && !this.hashSet_0.Contains(level))
			{
				this.hashSet_0.Add(level);
				foreach (KeyValuePair<EAreaType, HideoutArea> keyValuePair in this.Areas)
				{
					EAreaType eareaType;
					HideoutArea hideoutArea;
					keyValuePair.Deconstruct(out eareaType, out hideoutArea);
					hideoutArea.EnableIlluminationLevels(this.hashSet_0);
				}
				if (this.hideoutScreenOverlay_0 != null)
				{
					this.hideoutScreenOverlay_0.AddLightingLevel(level, switchToNewLevel);
				}
				return;
			}
		}

		// Token: 0x0600A0FB RID: 41211 RVA: 0x001E31A6 File Offset: 0x001E13A6
		public void method_4()
		{
			this.method_5(this.energyControllerClass.IsEnergyGenerationOn);
		}

		// Token: 0x0600A0FC RID: 41212 RVA: 0x001E31B9 File Offset: 0x001E13B9
		public void Select(AreaData data, bool wait)
		{
			if (this.hideoutScreenOverlay_0 != null)
			{
				this.hideoutScreenOverlay_0.AreaSelected(data, wait).HandleExceptions();
			}
		}

		// Token: 0x0600A0FD RID: 41213 RVA: 0x001E31DB File Offset: 0x001E13DB
		public void method_5(bool value)
		{
			this._ambianceController.EnergySupplyChanged(value);
			this.method_6();
		}

		// Token: 0x0600A0FE RID: 41214 RVA: 0x001E31EF File Offset: 0x001E13EF
		public void method_6()
		{
			this._hideoutCameraController.SurroundingIllumination = (this.elightingLevel_0 != ELightingLevel.Candles && this.elightingLevel_0 != ELightingLevel.HalloweenLights && this._ambianceController.GlobalLightStatus == ELightStatus.Working);
		}

		// Token: 0x0600A0FF RID: 41215 RVA: 0x004E3578 File Offset: 0x004E1778
		public void method_7(AreaData data, bool value)
		{
			HighLightMesh meshHighlighter = CameraClass.Instance.MeshHighlighter;
			if (meshHighlighter == null)
			{
				return;
			}
			if (value)
			{
				meshHighlighter.Color = data.HighlightColor;
			}
			meshHighlighter.Target = (value ? data.HighlightTransform : null);
			meshHighlighter.enabled = value;
		}

		// Token: 0x0600A100 RID: 41216 RVA: 0x001E3220 File Offset: 0x001E1420
		[UsedImplicitly]
		public void OnDestroy()
		{
			this.compositeDisposableClass.Dispose();
		}

		// Token: 0x0600A103 RID: 41219 RVA: 0x001E326E File Offset: 0x001E146E
		[CompilerGenerated]
		public bool method_8(ELightingLevel level)
		{
			return this.hashSet_0.Contains(level);
		}

		// Token: 0x04008350 RID: 33616
		private static readonly IReadOnlyCollection<ELightingLevel> ireadOnlyCollection_0 = new ELightingLevel[]
		{
			ELightingLevel.FluorescentLamps,
			ELightingLevel.LightBulbs,
			ELightingLevel.Candles,
			ELightingLevel.ChristmasLights,
			ELightingLevel.HalloweenLights,
			ELightingLevel.Off
		};

		// Token: 0x04008351 RID: 33617
		[FormerlySerializedAs("CustomizationSpawnPointsStorage")]
		[SerializeField]
		private HideoutCustomizationItemsInstaller CustomizationItemsInstaller;

		// Token: 0x04008352 RID: 33618
		[SerializeField]
		private HideoutCameraController _hideoutCameraController;

		// Token: 0x04008353 RID: 33619
		[SerializeField]
		private AmbianceController _ambianceController;

		// Token: 0x04008354 RID: 33620
		[SerializeField]
		private Dictionary<ELightingLevel, GameObject> _globalLighting = new Dictionary<ELightingLevel, GameObject>();

		// Token: 0x04008355 RID: 33621
		[SerializeField]
		private Dictionary<EAreaType, HideoutArea> _areas;

		// Token: 0x04008356 RID: 33622
		private HideoutScreenOverlay hideoutScreenOverlay_0;

		// Token: 0x04008357 RID: 33623
		private EnergyControllerClass energyControllerClass;

		// Token: 0x04008358 RID: 33624
		private GClass2421 gclass2421_0;

		// Token: 0x04008359 RID: 33625
		private CompositeDisposableClass compositeDisposableClass = new CompositeDisposableClass();

		// Token: 0x0400835A RID: 33626
		private readonly HashSet<ELightingLevel> hashSet_0 = new HashSet<ELightingLevel>();

		// Token: 0x0400835B RID: 33627
		private ELightingLevel elightingLevel_0;

		// Token: 0x0400835C RID: 33628
		private bool bool_0;

		// Token: 0x02002D51 RID: 11601
		[CompilerGenerated]
		public class Class1894
		{
			// Token: 0x06013346 RID: 78662 RVA: 0x006B96E0 File Offset: 0x006B78E0
			public void method_0()
			{
				this.hideout.OnInited -= this.hideoutController_0.method_4;
				this.hideoutController_0.energyControllerClass.OnEnergyGenerationChanged -= this.hideoutController_0.method_5;
				this.hideoutController_0.hideoutScreenOverlay_0.OnLightingLevelChanged -= this.hideoutController_0.method_2;
				this.hideoutController_0.hideoutScreenOverlay_0 = null;
			}

			// Token: 0x0400FD4D RID: 64845
			public HideoutController hideoutController_0;

			// Token: 0x0400FD4E RID: 64846
			public HideoutClass hideout;
		}

		// Token: 0x02002D52 RID: 11602
		[CompilerGenerated]
		public class Class1895
		{
			// Token: 0x0400FD4F RID: 64847
			public HideoutController hideoutController_0;

			// Token: 0x0400FD50 RID: 64848
			public HideoutClass hideout;
		}

		// Token: 0x02002D53 RID: 11603
		[CompilerGenerated]
		public class Class1896
		{
			// Token: 0x06013349 RID: 78665 RVA: 0x002487B9 File Offset: 0x002469B9
			public void method_0(bool silent)
			{
				this.class1895_0.hideoutController_0.method_1(this.class1895_0.hideout, this.data);
			}

			// Token: 0x0601334A RID: 78666 RVA: 0x002487DC File Offset: 0x002469DC
			public void method_1(bool silent)
			{
				if (this.data.CurrentLevel > 0)
				{
					this.class1895_0.hideoutController_0.method_3(ELightingLevel.ChristmasLights, true);
				}
			}

			// Token: 0x0601334B RID: 78667 RVA: 0x002487FF File Offset: 0x002469FF
			public void method_2(bool value)
			{
				this.class1895_0.hideoutController_0.method_7(this.data, value);
			}

			// Token: 0x0601334C RID: 78668 RVA: 0x00248818 File Offset: 0x00246A18
			public void method_3()
			{
				this.behaviour.Controller = null;
			}

			// Token: 0x0400FD51 RID: 64849
			public AreaData data;

			// Token: 0x0400FD52 RID: 64850
			public GClass2447 behaviour;

			// Token: 0x0400FD53 RID: 64851
			public HideoutController.Class1895 class1895_0;
		}
	}
}
