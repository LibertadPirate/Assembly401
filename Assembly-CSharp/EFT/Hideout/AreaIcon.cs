using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using Comfort.Common;
using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using EFT.InventoryLogic;
using EFT.UI;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace EFT.Hideout
{
	// Token: 0x0200142B RID: 5163
	public class AreaIcon : UIElement
	{
		// Token: 0x170018B7 RID: 6327
		// (get) Token: 0x0600A5C1 RID: 42433 RVA: 0x001E6040 File Offset: 0x001E4240
		public Image BackgroundImage
		{
			get
			{
				return this._backgroundImage;
			}
		}

		// Token: 0x170018B8 RID: 6328
		// (get) Token: 0x0600A5C2 RID: 42434 RVA: 0x001E6048 File Offset: 0x001E4248
		public Sprite DefaultSprite
		{
			get
			{
				return this._defaultSprite;
			}
		}

		// Token: 0x170018B9 RID: 6329
		// (get) Token: 0x0600A5C3 RID: 42435 RVA: 0x001E6050 File Offset: 0x001E4250
		public Sprite ErrorSprite
		{
			get
			{
				return this._errorSprite;
			}
		}

		// Token: 0x170018BA RID: 6330
		// (get) Token: 0x0600A5C4 RID: 42436 RVA: 0x001E6058 File Offset: 0x001E4258
		public GameObject LockedIcon
		{
			get
			{
				return this._lockedIcon;
			}
		}

		// Token: 0x170018BB RID: 6331
		// (get) Token: 0x0600A5C5 RID: 42437 RVA: 0x001E6060 File Offset: 0x001E4260
		public GameObject UnlockedIcon
		{
			get
			{
				return this._unlockedIcon;
			}
		}

		// Token: 0x170018BC RID: 6332
		// (get) Token: 0x0600A5C6 RID: 42438 RVA: 0x001E6068 File Offset: 0x001E4268
		public GameObject ReadyToUpgradeIcon
		{
			get
			{
				return this._readyToUpgradeIcon;
			}
		}

		// Token: 0x170018BD RID: 6333
		// (get) Token: 0x0600A5C7 RID: 42439 RVA: 0x001E6070 File Offset: 0x001E4270
		public GameObject ConstructingIcon
		{
			get
			{
				return this._constructingIcon;
			}
		}

		// Token: 0x170018BE RID: 6334
		// (get) Token: 0x0600A5C8 RID: 42440 RVA: 0x001E6078 File Offset: 0x001E4278
		public GameObject UpgradingIcon
		{
			get
			{
				return this._upgradingIcon;
			}
		}

		// Token: 0x170018BF RID: 6335
		// (get) Token: 0x0600A5C9 RID: 42441 RVA: 0x001E6080 File Offset: 0x001E4280
		// (set) Token: 0x0600A5CA RID: 42442 RVA: 0x001E6088 File Offset: 0x001E4288
		public AreaData AreaData_0 { get; set; }

		// Token: 0x0600A5CB RID: 42443 RVA: 0x004F2848 File Offset: 0x004F0A48
		public void Show(AreaData data)
		{
			AreaIcon.Class1988 @class = new AreaIcon.Class1988();
			@class.areaIcon_0 = this;
			this.UI.Dispose();
			this.list_0 = new List<Tweener>
			{
				(this.UpgradingIcon.transform as RectTransform).DOAnchorPosY(-10f, 0.5f, false).SetLoops(-1, LoopType.Yoyo),
				this._producingIcon.transform.DORotate(new Vector3(0f, 0f, -10f), 0.05f, RotateMode.Fast).SetEase(Ease.Linear).SetLoops(-1, LoopType.Incremental),
				this._nextAreaLevel.DOFade(0.65f, 0.3f).SetEase(Ease.Flash).SetLoops(-1, LoopType.Yoyo)
			};
			this.SetData(data);
			if (data.DisplayOutOfFuelIcon)
			{
				this.UI.AddDisposable(this.AreaData_0.LightStatusChanged.Bind(new Action<ELightStatus>(this.method_7), this.AreaData_0.LightStatus));
			}
			GClass2447 areaBehaviour = this.AreaData_0.Template.AreaBehaviour;
			@class.generatorBehaviour = (areaBehaviour as GeneratorBehaviour);
			if (@class.generatorBehaviour != null)
			{
				@class.generatorBehaviour.OnWorkingStateChanged += this.method_0;
				this.UI.AddDisposable(new Action(@class.method_0));
			}
			GClass2437 productionController = Singleton<HideoutClass>.Instance.ProductionController;
			List<GClass2431> areaProducers = productionController.GetAreaProducers(this.AreaData_0);
			if (areaProducers.IsNullOrEmpty<GClass2431>())
			{
				return;
			}
			using (List<GClass2431>.Enumerator enumerator = areaProducers.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					AreaIcon.Class1989 class2 = new AreaIcon.Class1989();
					class2.class1988_0 = @class;
					class2.producer = enumerator.Current;
					class2.producer.OnProductionSpeedChanged += this.method_1;
					class2.producer.OnProductionStarted += this.method_2;
					class2.producer.OnProductionComplete += this.method_3;
					class2.producer.OnGetProducedItems += this.method_6;
					class2.producer.OnWorkingStatusChanged += this.method_5;
					this.UI.AddDisposable(new Action(class2.method_0));
					this.UI.AddDisposable(new Action(class2.method_1));
					this.UI.AddDisposable(new Action(class2.method_2));
					this.UI.AddDisposable(new Action(class2.method_3));
					this.UI.AddDisposable(new Action(class2.method_4));
				}
			}
			bool active = productionController.HasWorkingProducerOnArea(this.AreaData_0);
			if (productionController.HasCompletedItemOnArea(this.AreaData_0))
			{
				this.method_4();
			}
			else
			{
				GClass2438 closestToEndProducingItemOnArea = productionController.GetClosestToEndProducingItemOnArea(this.AreaData_0);
				if (closestToEndProducingItemOnArea != null)
				{
					this.method_2(null, closestToEndProducingItemOnArea);
				}
			}
			this._producingIcon.SetActive(active);
		}

		// Token: 0x0600A5CC RID: 42444 RVA: 0x001E6091 File Offset: 0x001E4291
		public void method_0(GInterface244 generator, bool value)
		{
			this.method_10();
		}

		// Token: 0x0600A5CD RID: 42445 RVA: 0x004F2B60 File Offset: 0x004F0D60
		public void SetData(AreaData data)
		{
			this.AreaData_0 = data;
			this.UI.AddDisposable(this.AreaData_0.OnHover.Subscribe(new Action<bool>(this.method_8)));
			this.UI.AddDisposable(this.AreaData_0.OnSelected.Subscribe(new Action<bool>(this.method_9)));
			this.UI.AddDisposable(this.AreaData_0.LevelUpdated.Bind(new Action<bool>(this.method_11), false));
			this.UI.AddDisposable(this.AreaData_0.StatusUpdated.Bind(new Action(this.SetStatus)));
			this.UI.AddDisposable(GeneratorBehaviour.OnGeneratorInstalledHandler.Bind(new Action<ELightStatus>(this.method_7), this.AreaData_0.LightStatus));
			this._outOfFuelIcon.SetActive(false);
			this._eliteBackgroundImage.gameObject.SetActive(data.Template.IsElite);
			base.ShowGameObject();
		}

		// Token: 0x0600A5CE RID: 42446 RVA: 0x004F2C6C File Offset: 0x004F0E6C
		public void method_1()
		{
			foreach (GClass2431 gclass in Singleton<HideoutClass>.Instance.ProductionController.GetAreaProducers(this.AreaData_0))
			{
				GClass2438 gclass2 = (gclass != null) ? gclass.ClosestToEndProducingItem : null;
				if (gclass2 != null)
				{
					this.method_2(gclass, gclass2);
				}
			}
		}

		// Token: 0x0600A5CF RID: 42447 RVA: 0x004F2CE0 File Offset: 0x004F0EE0
		public void method_2(GClass2431 _, GClass2438 item)
		{
			TweenerCore<float, float, FloatOptions> tweenerCore = this.tweenerCore_1;
			if (tweenerCore != null)
			{
				tweenerCore.Kill(false);
			}
			GClass2437 productionController = Singleton<HideoutClass>.Instance.ProductionController;
			bool active = productionController.HasWorkingProducerOnArea(this.AreaData_0);
			bool flag = productionController.HasCompletedItemOnArea(this.AreaData_0);
			bool flag2 = productionController.GetAreaProducers(this.AreaData_0).Any(new Func<GClass2431, bool>(AreaIcon.Class1987.class1987_0.method_0));
			this._producingIcon.SetActive(active);
			if (flag)
			{
				this._producingReadyState.SetActive(true);
				this._producingProgressState.SetActive(false);
				this._producingImage.fillAmount = 1f;
				return;
			}
			this._producingImage.fillAmount = (float)item.Progress;
			if (flag2)
			{
				this._producingReadyState.SetActive(false);
				this._producingProgressState.SetActive(true);
				this.tweenerCore_1 = this._producingImage.DOFillAmount(1f, item.EstimatedTimeLeft).SetUpdate(true).SetUpdate(UpdateType.Late).SetEase(Ease.Linear);
			}
		}

		// Token: 0x0600A5D0 RID: 42448 RVA: 0x001E6099 File Offset: 0x001E4299
		public void method_3(GClass2431 _, Item[] items, GClass2438 producingItem)
		{
			this.method_4();
		}

		// Token: 0x0600A5D1 RID: 42449 RVA: 0x004F2DE8 File Offset: 0x004F0FE8
		public void method_4()
		{
			GClass2437 productionController = Singleton<HideoutClass>.Instance.ProductionController;
			bool active = productionController.HasWorkingProducerOnArea(this.AreaData_0);
			bool flag = productionController.HasFulfilledProducerOnArea(this.AreaData_0);
			this._producingImage.fillAmount = 1f;
			this._producingReadyState.SetActive(true);
			this._producingProgressState.SetActive(false);
			TweenerCore<float, float, FloatOptions> tweenerCore = this.tweenerCore_1;
			if (tweenerCore != null)
			{
				tweenerCore.Kill(true);
			}
			this._producingIcon.SetActive(active);
			if (flag)
			{
				this.tweenerCore_0 = this._producingImage.DOFade(0.65f, 1f).SetEase(Ease.Flash).SetLoops(-1, LoopType.Yoyo);
			}
		}

		// Token: 0x0600A5D2 RID: 42450 RVA: 0x004F2E88 File Offset: 0x004F1088
		public void method_5()
		{
			GClass2437 productionController = Singleton<HideoutClass>.Instance.ProductionController;
			if (!productionController.HasWorkingProducerOnArea(this.AreaData_0))
			{
				TweenerCore<float, float, FloatOptions> tweenerCore = this.tweenerCore_1;
				if (tweenerCore != null)
				{
					tweenerCore.Kill(false);
				}
				if (this._producingIcon != null)
				{
					this._producingIcon.SetActive(false);
					return;
				}
			}
			else
			{
				GClass2438 closestToEndProducingItemOnArea = productionController.GetClosestToEndProducingItemOnArea(this.AreaData_0);
				this.method_2(null, closestToEndProducingItemOnArea);
			}
		}

		// Token: 0x0600A5D3 RID: 42451 RVA: 0x004F2EF0 File Offset: 0x004F10F0
		public void method_6(IEnumerable<Item> obj)
		{
			GClass2437 productionController = Singleton<HideoutClass>.Instance.ProductionController;
			bool flag = productionController.HasWorkingProducerOnArea(this.AreaData_0);
			GClass2438 closestToEndProducingItemOnArea = productionController.GetClosestToEndProducingItemOnArea(this.AreaData_0);
			if (!flag)
			{
				TweenerCore<float, float, FloatOptions> tweenerCore = this.tweenerCore_1;
				if (tweenerCore != null)
				{
					tweenerCore.Kill(true);
				}
				this._producingIcon.SetActive(false);
				this._producingProgressState.SetActive(false);
				this._producingReadyState.SetActive(false);
			}
			if (closestToEndProducingItemOnArea != null)
			{
				this.method_2(null, closestToEndProducingItemOnArea);
			}
			else
			{
				this._producingImage.fillAmount = 0f;
			}
			TweenerCore<Color, Color, ColorOptions> tweenerCore2 = this.tweenerCore_0;
			if (tweenerCore2 == null)
			{
				return;
			}
			tweenerCore2.Kill(true);
		}

		// Token: 0x0600A5D4 RID: 42452 RVA: 0x001E60A1 File Offset: 0x001E42A1
		public void method_7(ELightStatus lightStatus)
		{
			if (this._outOfFuelIcon == null)
			{
				return;
			}
			this._outOfFuelIcon.SetActive(lightStatus == ELightStatus.OutOfFuel && this.AreaData_0.IsInstalled && GeneratorBehaviour.IsGeneratorInstalled);
		}

		// Token: 0x0600A5D5 RID: 42453 RVA: 0x001E60D6 File Offset: 0x001E42D6
		public void method_8(bool value)
		{
			this._hoverBorder.gameObject.SetActive(value);
		}

		// Token: 0x0600A5D6 RID: 42454 RVA: 0x001E60E9 File Offset: 0x001E42E9
		public void method_9(bool value)
		{
			this._selectedBorder.gameObject.SetActive(value);
		}

		// Token: 0x0600A5D7 RID: 42455 RVA: 0x001E60FC File Offset: 0x001E42FC
		public virtual void SetLevel()
		{
			this.SetLevel(this.AreaData_0.CurrentLevel);
			if (this.AreaData_0.Template.MaxLevel <= 1)
			{
				this._currentAreaLevel.gameObject.SetActive(false);
			}
		}

		// Token: 0x0600A5D8 RID: 42456 RVA: 0x004F2F88 File Offset: 0x004F1188
		public void SetLevel(int level)
		{
			if (this == null)
			{
				return;
			}
			this._currentAreaLevel.text = level.LevelFormat();
			this._currentAreaLevel.gameObject.SetActive(level > 0 && this.AreaData_0.DisplayLevel);
			this._nextAreaLevel.text = (level + 1).LevelFormat();
			this._areaIconImage.sprite = this.AreaData_0.Template.AreaIcon;
			this._areaIconImage.SetNativeSize();
		}

		// Token: 0x0600A5D9 RID: 42457 RVA: 0x004F300C File Offset: 0x004F120C
		public virtual void SetStatus()
		{
			if (this == null)
			{
				return;
			}
			EAreaStatus status = this.AreaData_0.Status;
			this.method_10();
			this.LockedIcon.SetActive(status == EAreaStatus.LockedToConstruct);
			this.UnlockedIcon.SetActive(status == EAreaStatus.ReadyToInstallConstruct || status == EAreaStatus.ReadyToConstruct);
			this.ReadyToUpgradeIcon.SetActive(status == EAreaStatus.ReadyToUpgrade);
			this.ConstructingIcon.SetActive(status == EAreaStatus.Constructing);
			this.UpgradingIcon.SetActive(status == EAreaStatus.Upgrading);
			this._nextAreaLevel.gameObject.SetActive(status == EAreaStatus.ReadyToInstallUpgrade && this.AreaData_0.DisplayLevel);
			this._iconCanvasGroup.alpha = ((status == EAreaStatus.LockedToConstruct || status == EAreaStatus.ReadyToConstruct) ? 0.3f : 1f);
			Color color = this._eliteBackgroundImage.color;
			color.a = ((status == EAreaStatus.LockedToConstruct || status == EAreaStatus.ReadyToConstruct) ? 0.3f : 1f);
			this._eliteBackgroundImage.color = color;
			switch (status)
			{
			case EAreaStatus.NotSet:
			case EAreaStatus.LockedToConstruct:
			case EAreaStatus.ReadyToConstruct:
			case EAreaStatus.LockedToUpgrade:
			case EAreaStatus.ReadyToUpgrade:
			case EAreaStatus.NoFutureUpgrades:
			case EAreaStatus.AutoUpgrading:
			{
				this._constructingImage.fillAmount = 0f;
				TweenerCore<Color, Color, ColorOptions> tweenerCore = this.tweenerCore_2;
				if (tweenerCore == null)
				{
					return;
				}
				tweenerCore.Kill(false);
				return;
			}
			case EAreaStatus.Constructing:
			case EAreaStatus.Upgrading:
			{
				float data = this.AreaData_0.NextStage.ConstructionTime.Data;
				float num = (float)(EFTDateTimeClass.UtcNow - this.AreaData_0.CurrentStage.StartTime).TotalSeconds;
				float duration = data - num;
				this._constructingImage.fillAmount = num / data;
				this._constructingImage.DOFillAmount(1f, duration).SetUpdate(true).SetUpdate(UpdateType.Late).SetEase(Ease.Linear);
				this._constructingImage.material.mainTextureOffset = new Vector2(-0.15f, 0f);
				TweenerCore<Color, Color, ColorOptions> tweenerCore2 = this.tweenerCore_2;
				if (tweenerCore2 == null)
				{
					return;
				}
				tweenerCore2.Kill(false);
				return;
			}
			case EAreaStatus.ReadyToInstallConstruct:
			case EAreaStatus.ReadyToInstallUpgrade:
				this._constructingImage.fillAmount = 1f;
				this._constructingImage.material.mainTextureOffset = Vector2.zero;
				this.tweenerCore_2 = this._constructingImage.DOFade(0.5f, 0.3f).SetEase(Ease.Flash).SetLoops(-1, LoopType.Yoyo).OnComplete(new TweenCallback(this.method_12));
				return;
			default:
				throw new ArgumentOutOfRangeException();
			}
		}

		// Token: 0x0600A5DA RID: 42458 RVA: 0x004F3258 File Offset: 0x004F1458
		public void method_10()
		{
			TweenerCore<Color, Color, ColorOptions> backImageFade = this.BackImageFade;
			if (backImageFade != null)
			{
				backImageFade.Pause<TweenerCore<Color, Color, ColorOptions>>();
			}
			EAreaStatus status = this.AreaData_0.Status;
			bool flag = status == EAreaStatus.ReadyToConstruct || status == EAreaStatus.ReadyToUpgrade;
			this.BackgroundImage.sprite = ((status == EAreaStatus.LockedToConstruct || this.AreaData_0.Template.AreaBehaviour.HasError) ? this.ErrorSprite : (flag ? this._readyToPerformSprite : this.DefaultSprite));
			if (flag)
			{
				this.BackImageFade = this.BackgroundImage.DOFade(0.65f, 0.3f).SetEase(Ease.Flash).SetLoops(-1, LoopType.Yoyo).OnComplete(new TweenCallback(this.method_13));
			}
		}

		// Token: 0x0600A5DB RID: 42459 RVA: 0x004F330C File Offset: 0x004F150C
		public override void Close()
		{
			foreach (Tweener t in this.list_0)
			{
				t.Kill(false);
			}
			base.Close();
		}

		// Token: 0x0600A5DD RID: 42461 RVA: 0x001E6146 File Offset: 0x001E4346
		[CompilerGenerated]
		public void method_11(bool silent)
		{
			this.SetLevel();
		}

		// Token: 0x0600A5DE RID: 42462 RVA: 0x001E614E File Offset: 0x001E434E
		[CompilerGenerated]
		public void method_12()
		{
			this._constructingImage.color = Color.white;
		}

		// Token: 0x0600A5DF RID: 42463 RVA: 0x001E6160 File Offset: 0x001E4360
		[CompilerGenerated]
		public void method_13()
		{
			this.BackgroundImage.color = Color.white;
		}

		// Token: 0x04008630 RID: 34352
		private const float float_0 = 0.3f;

		// Token: 0x04008631 RID: 34353
		private const float float_1 = 1f;

		// Token: 0x04008632 RID: 34354
		private const float float_2 = 0.65f;

		// Token: 0x04008633 RID: 34355
		[SerializeField]
		private TextMeshProUGUI _currentAreaLevel;

		// Token: 0x04008634 RID: 34356
		[SerializeField]
		private TextMeshProUGUI _nextAreaLevel;

		// Token: 0x04008635 RID: 34357
		[SerializeField]
		private CanvasGroup _iconCanvasGroup;

		// Token: 0x04008636 RID: 34358
		[SerializeField]
		private Image _selectedBorder;

		// Token: 0x04008637 RID: 34359
		[SerializeField]
		private Image _hoverBorder;

		// Token: 0x04008638 RID: 34360
		[SerializeField]
		private Image _areaIconImage;

		// Token: 0x04008639 RID: 34361
		[SerializeField]
		private Image _backgroundImage;

		// Token: 0x0400863A RID: 34362
		[SerializeField]
		private Image _constructingImage;

		// Token: 0x0400863B RID: 34363
		[SerializeField]
		private Image _producingImage;

		// Token: 0x0400863C RID: 34364
		[SerializeField]
		private GameObject _lockedIcon;

		// Token: 0x0400863D RID: 34365
		[SerializeField]
		private GameObject _unlockedIcon;

		// Token: 0x0400863E RID: 34366
		[SerializeField]
		private GameObject _readyToUpgradeIcon;

		// Token: 0x0400863F RID: 34367
		[SerializeField]
		private GameObject _constructingIcon;

		// Token: 0x04008640 RID: 34368
		[SerializeField]
		private GameObject _upgradingIcon;

		// Token: 0x04008641 RID: 34369
		[SerializeField]
		private GameObject _producingIcon;

		// Token: 0x04008642 RID: 34370
		[SerializeField]
		private GameObject _outOfFuelIcon;

		// Token: 0x04008643 RID: 34371
		[SerializeField]
		private Image _eliteBackgroundImage;

		// Token: 0x04008644 RID: 34372
		[SerializeField]
		private Sprite _defaultSprite;

		// Token: 0x04008645 RID: 34373
		[SerializeField]
		private Sprite _readyToPerformSprite;

		// Token: 0x04008646 RID: 34374
		[SerializeField]
		private Sprite _errorSprite;

		// Token: 0x04008647 RID: 34375
		[SerializeField]
		private GameObject _producingProgressState;

		// Token: 0x04008648 RID: 34376
		[SerializeField]
		private GameObject _producingReadyState;

		// Token: 0x04008649 RID: 34377
		protected TweenerCore<Color, Color, ColorOptions> BackImageFade;

		// Token: 0x0400864A RID: 34378
		private List<Tweener> list_0 = new List<Tweener>();

		// Token: 0x0400864B RID: 34379
		private TweenerCore<Color, Color, ColorOptions> tweenerCore_0;

		// Token: 0x0400864C RID: 34380
		private TweenerCore<float, float, FloatOptions> tweenerCore_1;

		// Token: 0x0400864D RID: 34381
		private TweenerCore<Color, Color, ColorOptions> tweenerCore_2;

		// Token: 0x0400864E RID: 34382
		[CompilerGenerated]
		private AreaData areaData_0;

		// Token: 0x02002DF4 RID: 11764
		[CompilerGenerated]
		[Serializable]
		public class Class1987
		{
			// Token: 0x06013528 RID: 79144 RVA: 0x00249D61 File Offset: 0x00247F61
			public bool method_0(GClass2431 p)
			{
				return p.ProductionSpeedCoefficient.Positive();
			}

			// Token: 0x0400FFCA RID: 65482
			public static readonly AreaIcon.Class1987 class1987_0 = new AreaIcon.Class1987();

			// Token: 0x0400FFCB RID: 65483
			public static Func<GClass2431, bool> func_0;
		}

		// Token: 0x02002DF5 RID: 11765
		[CompilerGenerated]
		public class Class1988
		{
			// Token: 0x0601352A RID: 79146 RVA: 0x00249D76 File Offset: 0x00247F76
			public void method_0()
			{
				this.generatorBehaviour.OnWorkingStateChanged -= this.areaIcon_0.method_0;
			}

			// Token: 0x0400FFCC RID: 65484
			public GeneratorBehaviour generatorBehaviour;

			// Token: 0x0400FFCD RID: 65485
			public AreaIcon areaIcon_0;
		}

		// Token: 0x02002DF6 RID: 11766
		[CompilerGenerated]
		public class Class1989
		{
			// Token: 0x0601352C RID: 79148 RVA: 0x00249D9C File Offset: 0x00247F9C
			public void method_0()
			{
				this.producer.OnProductionSpeedChanged -= this.class1988_0.areaIcon_0.method_1;
			}

			// Token: 0x0601352D RID: 79149 RVA: 0x00249DBF File Offset: 0x00247FBF
			public void method_1()
			{
				this.producer.OnProductionStarted -= this.class1988_0.areaIcon_0.method_2;
			}

			// Token: 0x0601352E RID: 79150 RVA: 0x00249DE2 File Offset: 0x00247FE2
			public void method_2()
			{
				this.producer.OnProductionComplete -= this.class1988_0.areaIcon_0.method_3;
			}

			// Token: 0x0601352F RID: 79151 RVA: 0x00249E05 File Offset: 0x00248005
			public void method_3()
			{
				this.producer.OnGetProducedItems -= this.class1988_0.areaIcon_0.method_6;
			}

			// Token: 0x06013530 RID: 79152 RVA: 0x00249E28 File Offset: 0x00248028
			public void method_4()
			{
				this.producer.OnWorkingStatusChanged -= this.class1988_0.areaIcon_0.method_5;
			}

			// Token: 0x0400FFCE RID: 65486
			public GClass2431 producer;

			// Token: 0x0400FFCF RID: 65487
			public AreaIcon.Class1988 class1988_0;
		}
	}
}
