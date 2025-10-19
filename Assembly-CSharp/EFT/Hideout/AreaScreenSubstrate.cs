using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using Comfort.Common;
using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using EFT.InputSystem;
using EFT.InventoryLogic;
using EFT.UI;
using EFT.UI.Screens;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace EFT.Hideout
{
	// Token: 0x02001413 RID: 5139
	public class AreaScreenSubstrate : UIScreen
	{
		// Token: 0x1400027F RID: 639
		// (add) Token: 0x0600A51A RID: 42266 RVA: 0x004F0374 File Offset: 0x004EE574
		// (remove) Token: 0x0600A51B RID: 42267 RVA: 0x004F03AC File Offset: 0x004EE5AC
		public event Action Event_0
		{
			[CompilerGenerated]
			add
			{
				Action action = this.action_2;
				Action action2;
				do
				{
					action2 = action;
					Action value2 = (Action)Delegate.Combine(action2, value);
					action = Interlocked.CompareExchange<Action>(ref this.action_2, value2, action2);
				}
				while (action != action2);
			}
			[CompilerGenerated]
			remove
			{
				Action action = this.action_2;
				Action action2;
				do
				{
					action2 = action;
					Action value2 = (Action)Delegate.Remove(action2, value);
					action = Interlocked.CompareExchange<Action>(ref this.action_2, value2, action2);
				}
				while (action != action2);
			}
		}

		// Token: 0x0600A51C RID: 42268 RVA: 0x004F03E4 File Offset: 0x004EE5E4
		public void Awake()
		{
			this._nextLevelButton.OnClick.AddListener(new UnityAction(this.method_13));
			this._currentLevelButton.OnClick.AddListener(new UnityAction(this.method_14));
			this._actionButton.OnClick.AddListener(new UnityAction(this.method_15));
			this._closeButton.onClick.AddListener(new UnityAction(this.method_12));
		}

		// Token: 0x0600A51D RID: 42269 RVA: 0x001E5A08 File Offset: 0x001E3C08
		public void Init(InventoryController inventoryController, ISession session, Action<AreaData> onButtonClicked, Action onClosed)
		{
			this.inventoryController_0 = inventoryController;
			this.iSession = session;
			this.action_0 = onButtonClicked;
			this.action_1 = onClosed;
		}

		// Token: 0x0600A51E RID: 42270 RVA: 0x004F0464 File Offset: 0x004EE664
		public void SelectArea(AreaData areaData)
		{
			AreaData areaData2 = areaData.ParentAreaData ?? areaData;
			if (this.areaData_0 == areaData2)
			{
				this.method_12();
				return;
			}
			this.bool_0 = true;
			this.addViewListClass.Dispose();
			this.areaData_1 = areaData;
			this.areaData_0 = areaData2;
			this.int_0 = this.areaData_0.CurrentLevel;
			this.elevelType_0 = ELevelType.NotSet;
			List<GClass2431> areaProducers = Singleton<HideoutClass>.Instance.ProductionController.GetAreaProducers(areaData);
			if (!areaProducers.IsNullOrEmpty<GClass2431>())
			{
				using (List<GClass2431>.Enumerator enumerator = areaProducers.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						AreaScreenSubstrate.Class1969 @class = new AreaScreenSubstrate.Class1969();
						@class.areaScreenSubstrate_0 = this;
						@class.producer = enumerator.Current;
						if (@class.producer != null)
						{
							@class.producer.OnProduceStatusChanged += this.method_2;
							this.addViewListClass.AddDisposable(new Action(@class.method_0));
							@class.producer.SetErrorsChecked();
						}
					}
				}
			}
			this.addViewListClass.AddDisposable(this.areaData_0.LevelUpdated.Subscribe(new Action<bool>(this.method_16)));
			this.addViewListClass.AddDisposable(this.areaData_0.StatusUpdated.Subscribe(new Action(this.method_5)));
			this._areaPanel.Close();
			base.CanvasGroup.alpha = 0f;
			this.ShowGameObject(true);
			this._areaPanel.Show(this.areaData_0, null);
			this.method_4();
		}

		// Token: 0x0600A51F RID: 42271 RVA: 0x004F05F4 File Offset: 0x004EE7F4
		public void method_2()
		{
			foreach (GClass2431 gclass in Singleton<HideoutClass>.Instance.ProductionController.GetAreaProducers(this.areaData_0))
			{
				gclass.SetErrorsChecked();
			}
		}

		// Token: 0x0600A520 RID: 42272 RVA: 0x004F0654 File Offset: 0x004EE854
		public ELevelType method_3()
		{
			switch (this.areaData_0.Status)
			{
			case EAreaStatus.LockedToConstruct:
			case EAreaStatus.ReadyToConstruct:
			case EAreaStatus.Constructing:
			case EAreaStatus.ReadyToInstallConstruct:
			case EAreaStatus.ReadyToUpgrade:
			case EAreaStatus.ReadyToInstallUpgrade:
				return ELevelType.Next;
			case EAreaStatus.LockedToUpgrade:
			case EAreaStatus.Upgrading:
				return ELevelType.Current;
			case EAreaStatus.NoFutureUpgrades:
			case EAreaStatus.AutoUpgrading:
				return ELevelType.Current;
			default:
				if (this.elevelType_0 != ELevelType.NotSet)
				{
					return this.elevelType_0;
				}
				return ELevelType.Current;
			}
		}

		// Token: 0x0600A521 RID: 42273 RVA: 0x001E5A27 File Offset: 0x001E3C27
		public void method_4()
		{
			this.int_0 = this.areaData_0.CurrentLevel;
			this.method_5();
		}

		// Token: 0x0600A522 RID: 42274 RVA: 0x004F06B4 File Offset: 0x004EE8B4
		public void method_5()
		{
			if (this.int_0 != this.areaData_0.CurrentLevel)
			{
				return;
			}
			ELevelType state = this.method_3();
			ValueTuple<EButtonDisplayStatus, string> actionButtonStatus = this.areaData_0.ActionButtonStatus;
			EButtonDisplayStatus item = actionButtonStatus.Item1;
			string item2 = actionButtonStatus.Item2;
			this._actionButton.enabled = (item != EButtonDisplayStatus.Disabled);
			this._actionButton.SetHeaderText(item2, 24);
			this._actionButton.Interactable = (item == EButtonDisplayStatus.Enabled);
			this._areaStatusImage.sprite = this._areaPanelSettings[this.areaData_0.Status];
			this.method_6(state, true);
			this._areaDetailsPanel.Close();
			this._areaDetailsPanel.Show(this.areaData_0);
		}

		// Token: 0x0600A523 RID: 42275 RVA: 0x004F0768 File Offset: 0x004EE968
		public void method_6(ELevelType state, bool force)
		{
			AreaScreenSubstrate.Class1970 @class = new AreaScreenSubstrate.Class1970();
			@class.areaScreenSubstrate_0 = this;
			@class.state = state;
			if (@class.state == ELevelType.NotSet || (this.elevelType_0 == @class.state && !force))
			{
				return;
			}
			this.UI.DisposeReference<GClass3820<RelatedData, GInterface257>>(ref this.gclass3820_1);
			this.UI.DisposeReference<GClass3820<RelatedData, GInterface257>>(ref this.gclass3820_0);
			this.elevelType_0 = @class.state;
			object obj = (this.elevelType_0 == ELevelType.Current) ? this._currentStageGroup : this._nextStageGroup;
			@class.oldStageGroup = ((this.elevelType_0 == ELevelType.Next) ? this._currentStageGroup : this._nextStageGroup);
			object obj2 = obj;
			obj2.alpha = 0f;
			obj2.gameObject.SetActive(true);
			ELevelType elevelType = this.elevelType_0;
			if (elevelType != ELevelType.Current)
			{
				if (elevelType == ELevelType.Next)
				{
					this.gclass3820_0 = new GClass3820<RelatedData, GInterface257>();
				}
			}
			else
			{
				this.gclass3820_1 = new GClass3820<RelatedData, GInterface257>();
			}
			GClass3820<RelatedData, GInterface257> gclass = (this.elevelType_0 == ELevelType.Current) ? this.gclass3820_1 : this.gclass3820_0;
			this.UI.AddDisposable<GClass3820<RelatedData, GInterface257>>(gclass);
			this.bool_1 = false;
			this.method_7(gclass, this.elevelType_0).HandleExceptions();
			bool flag = this.areaData_0.Status == EAreaStatus.NoFutureUpgrades || this.areaData_0.Status == EAreaStatus.AutoUpgrading;
			@class.oldStageGroup.DOFade(0f, 0.3f).OnComplete(new TweenCallback(@class.method_0));
			this._nextLevelButton.gameObject.SetActive(!flag);
			if (flag)
			{
				return;
			}
			bool flag2 = this.areaData_0.Status == EAreaStatus.Constructing || this.areaData_0.Status == EAreaStatus.LockedToConstruct || this.areaData_0.Status == EAreaStatus.ReadyToConstruct || this.areaData_0.Status == EAreaStatus.ReadyToInstallConstruct;
			this._currentLevelButton.gameObject.SetActive(!flag2);
			string text = this.areaData_0.DisplayLevel ? string.Format("{0} {1}", "LVL".Localized(null), this.areaData_0.CurrentLevel + 1) : "Next level".Localized(null);
			this._nextLevelButton.SetRawText(text, 24);
		}

		// Token: 0x0600A524 RID: 42276 RVA: 0x004F0990 File Offset: 0x004EEB90
		public Task method_7(GClass3820<RelatedData, GInterface257> viewList, ELevelType levelType)
		{
			AreaScreenSubstrate.Struct662 @struct;
			@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
			@struct.areaScreenSubstrate_0 = this;
			@struct.viewList = viewList;
			@struct.levelType = levelType;
			@struct.int_0 = -1;
			@struct.asyncTaskMethodBuilder_0.Start<AreaScreenSubstrate.Struct662>(ref @struct);
			return @struct.asyncTaskMethodBuilder_0.Task;
		}

		// Token: 0x0600A525 RID: 42277 RVA: 0x001E5A40 File Offset: 0x001E3C40
		public void OnEnable()
		{
			if (!(this == null) && this.areaData_0 != null && this.bool_1)
			{
				this.method_8().HandleExceptions();
				return;
			}
		}

		// Token: 0x0600A526 RID: 42278 RVA: 0x004F09E4 File Offset: 0x004EEBE4
		public Task method_8()
		{
			AreaScreenSubstrate.Struct663 @struct;
			@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
			@struct.areaScreenSubstrate_0 = this;
			@struct.int_0 = -1;
			@struct.asyncTaskMethodBuilder_0.Start<AreaScreenSubstrate.Struct663>(ref @struct);
			return @struct.asyncTaskMethodBuilder_0.Task;
		}

		// Token: 0x0600A527 RID: 42279 RVA: 0x004F0A28 File Offset: 0x004EEC28
		public Dictionary<EPanelType, RelatedData> method_9(Stage stage, ELevelType levelType)
		{
			AreaScreenSubstrate.Class1972 @class = new AreaScreenSubstrate.Class1972();
			@class.areaScreenSubstrate_0 = this;
			@class.levelType = levelType;
			return stage.Data.ToDictionary(new Func<KeyValuePair<EPanelType, Func<RelatedData>>, EPanelType>(AreaScreenSubstrate.Class1968.class1968_0.method_0), new Func<KeyValuePair<EPanelType, Func<RelatedData>>, RelatedData>(AreaScreenSubstrate.Class1968.class1968_0.method_1)).Where(new Func<KeyValuePair<EPanelType, RelatedData>, bool>(AreaScreenSubstrate.Class1968.class1968_0.method_2)).Where(new Func<KeyValuePair<EPanelType, RelatedData>, bool>(AreaScreenSubstrate.Class1968.class1968_0.method_3)).Where(new Func<KeyValuePair<EPanelType, RelatedData>, bool>(@class.method_0)).ToDictionary(new Func<KeyValuePair<EPanelType, RelatedData>, EPanelType>(AreaScreenSubstrate.Class1968.class1968_0.method_4), new Func<KeyValuePair<EPanelType, RelatedData>, RelatedData>(AreaScreenSubstrate.Class1968.class1968_0.method_5));
		}

		// Token: 0x0600A528 RID: 42280 RVA: 0x004F0B30 File Offset: 0x004EED30
		public bool method_10(EPanelType panelType, ELevelType levelType)
		{
			PanelVisibilitySettings panelVisibilitySettings = this._areaSubstrateSettings.VisibilitySettings[this.areaData_0.Status];
			if (levelType == ELevelType.Current)
			{
				return panelVisibilitySettings.CurrentLevel.Contains(panelType);
			}
			if (levelType != ELevelType.Next)
			{
				throw new ArgumentOutOfRangeException("levelType", levelType, null);
			}
			return panelVisibilitySettings.NextLevel != null && panelVisibilitySettings.NextLevel.Contains(panelType);
		}

		// Token: 0x0600A529 RID: 42281 RVA: 0x001E5A67 File Offset: 0x001E3C67
		public GInterface257 method_11(RelatedData data)
		{
			return this._areaSubstrateSettings.Panels[data.Type];
		}

		// Token: 0x0600A52A RID: 42282 RVA: 0x001E5A7F File Offset: 0x001E3C7F
		public override InputNode.ETranslateResult TranslateCommand(ECommand command)
		{
			if (command == ECommand.ToggleGoggles)
			{
				return InputNode.GetDefaultBlockResult(command);
			}
			return InputNode.ETranslateResult.Ignore;
		}

		// Token: 0x0600A52B RID: 42283 RVA: 0x001E5A8E File Offset: 0x001E3C8E
		public void method_12()
		{
			Action action = this.action_1;
			if (action == null)
			{
				return;
			}
			action();
		}

		// Token: 0x0600A52C RID: 42284 RVA: 0x004F0B98 File Offset: 0x004EED98
		public override void Close()
		{
			this.bool_1 = false;
			this.addViewListClass.Dispose();
			this._areaPanel.Close();
			this._areaDetailsPanel.Close();
			base.Close();
			this.areaData_0 = null;
			this.areaData_1 = null;
			Singleton<GUISounds>.Instance.PlayUISound(EUISoundType.MenuInspectorWindowClose);
		}

		// Token: 0x0600A52E RID: 42286 RVA: 0x001E5AB3 File Offset: 0x001E3CB3
		[CompilerGenerated]
		public void method_13()
		{
			this.method_6(ELevelType.Next, false);
		}

		// Token: 0x0600A52F RID: 42287 RVA: 0x001E5ABD File Offset: 0x001E3CBD
		[CompilerGenerated]
		public void method_14()
		{
			this.method_6(ELevelType.Current, false);
		}

		// Token: 0x0600A530 RID: 42288 RVA: 0x001E5AC7 File Offset: 0x001E3CC7
		[CompilerGenerated]
		public void method_15()
		{
			Action<AreaData> action = this.action_0;
			if (action == null)
			{
				return;
			}
			action(this.areaData_0);
		}

		// Token: 0x0600A531 RID: 42289 RVA: 0x001E5ADF File Offset: 0x001E3CDF
		[CompilerGenerated]
		public void method_16(bool silent)
		{
			this.method_4();
		}

		// Token: 0x04008596 RID: 34198
		public const float FADE_DELAY = 0.3f;

		// Token: 0x04008597 RID: 34199
		public const float CONTENT_HEIGHT_DELTA = 80f;

		// Token: 0x04008598 RID: 34200
		[SerializeField]
		private float _maxHeight;

		// Token: 0x04008599 RID: 34201
		[SerializeField]
		private AreaSubstrateSettings _areaSubstrateSettings;

		// Token: 0x0400859A RID: 34202
		[SerializeField]
		private RectTransform _nextStageContainer;

		// Token: 0x0400859B RID: 34203
		[SerializeField]
		private CanvasGroup _nextStageGroup;

		// Token: 0x0400859C RID: 34204
		[SerializeField]
		private RectTransform _currentStageContainer;

		// Token: 0x0400859D RID: 34205
		[SerializeField]
		private CanvasGroup _currentStageGroup;

		// Token: 0x0400859E RID: 34206
		[SerializeField]
		private DefaultUIButton _nextLevelButton;

		// Token: 0x0400859F RID: 34207
		[SerializeField]
		private DefaultUIButton _currentLevelButton;

		// Token: 0x040085A0 RID: 34208
		[SerializeField]
		private AreaPanel _areaPanel;

		// Token: 0x040085A1 RID: 34209
		[SerializeField]
		private Button _closeButton;

		// Token: 0x040085A2 RID: 34210
		[SerializeField]
		private AreaPanelSettings _areaPanelSettings;

		// Token: 0x040085A3 RID: 34211
		[SerializeField]
		private Image _areaStatusImage;

		// Token: 0x040085A4 RID: 34212
		[SerializeField]
		private CanvasGroup _buttonCanvasGroup;

		// Token: 0x040085A5 RID: 34213
		[SerializeField]
		private DefaultUIButton _actionButton;

		// Token: 0x040085A6 RID: 34214
		[SerializeField]
		private AreaDetails _areaDetailsPanel;

		// Token: 0x040085A7 RID: 34215
		[SerializeField]
		private LayoutElement _contentLayout;

		// Token: 0x040085A8 RID: 34216
		private Action<AreaData> action_0;

		// Token: 0x040085A9 RID: 34217
		private Action action_1;

		// Token: 0x040085AA RID: 34218
		private AreaData areaData_0;

		// Token: 0x040085AB RID: 34219
		private AreaData areaData_1;

		// Token: 0x040085AC RID: 34220
		private int int_0;

		// Token: 0x040085AD RID: 34221
		private InventoryController inventoryController_0;

		// Token: 0x040085AE RID: 34222
		private ISession iSession;

		// Token: 0x040085AF RID: 34223
		private GClass3820<RelatedData, GInterface257> gclass3820_0;

		// Token: 0x040085B0 RID: 34224
		private GClass3820<RelatedData, GInterface257> gclass3820_1;

		// Token: 0x040085B1 RID: 34225
		private ELevelType elevelType_0;

		// Token: 0x040085B2 RID: 34226
		private bool bool_0;

		// Token: 0x040085B3 RID: 34227
		private bool bool_1;

		// Token: 0x040085B4 RID: 34228
		private AddViewListClass addViewListClass = new AddViewListClass();

		// Token: 0x040085B5 RID: 34229
		[CompilerGenerated]
		private Action action_2;

		// Token: 0x02002DCC RID: 11724
		[CompilerGenerated]
		[Serializable]
		public class Class1968
		{
			// Token: 0x060134BA RID: 79034 RVA: 0x002498A4 File Offset: 0x00247AA4
			public EPanelType method_0(KeyValuePair<EPanelType, Func<RelatedData>> kvp)
			{
				return kvp.Key;
			}

			// Token: 0x060134BB RID: 79035 RVA: 0x002498AD File Offset: 0x00247AAD
			public RelatedData method_1(KeyValuePair<EPanelType, Func<RelatedData>> kvp)
			{
				return kvp.Value();
			}

			// Token: 0x060134BC RID: 79036 RVA: 0x006BDE8C File Offset: 0x006BC08C
			public bool method_2(KeyValuePair<EPanelType, RelatedData> x)
			{
				KeyValuePair<EPanelType, RelatedData> keyValuePair = x;
				return keyValuePair.Value != null;
			}

			// Token: 0x060134BD RID: 79037 RVA: 0x006BDEA8 File Offset: 0x006BC0A8
			public bool method_3(KeyValuePair<EPanelType, RelatedData> x)
			{
				KeyValuePair<EPanelType, RelatedData> keyValuePair = x;
				return keyValuePair.Value.IsActive;
			}

			// Token: 0x060134BE RID: 79038 RVA: 0x002498BB File Offset: 0x00247ABB
			public EPanelType method_4(KeyValuePair<EPanelType, RelatedData> x)
			{
				return x.Key;
			}

			// Token: 0x060134BF RID: 79039 RVA: 0x002498C4 File Offset: 0x00247AC4
			public RelatedData method_5(KeyValuePair<EPanelType, RelatedData> x)
			{
				return x.Value;
			}

			// Token: 0x0400FF14 RID: 65300
			public static readonly AreaScreenSubstrate.Class1968 class1968_0 = new AreaScreenSubstrate.Class1968();

			// Token: 0x0400FF15 RID: 65301
			public static Func<KeyValuePair<EPanelType, Func<RelatedData>>, EPanelType> func_0;

			// Token: 0x0400FF16 RID: 65302
			public static Func<KeyValuePair<EPanelType, Func<RelatedData>>, RelatedData> func_1;

			// Token: 0x0400FF17 RID: 65303
			public static Func<KeyValuePair<EPanelType, RelatedData>, bool> func_2;

			// Token: 0x0400FF18 RID: 65304
			public static Func<KeyValuePair<EPanelType, RelatedData>, bool> func_3;

			// Token: 0x0400FF19 RID: 65305
			public static Func<KeyValuePair<EPanelType, RelatedData>, EPanelType> func_4;

			// Token: 0x0400FF1A RID: 65306
			public static Func<KeyValuePair<EPanelType, RelatedData>, RelatedData> func_5;
		}

		// Token: 0x02002DCD RID: 11725
		[CompilerGenerated]
		public class Class1969
		{
			// Token: 0x060134C1 RID: 79041 RVA: 0x002498D5 File Offset: 0x00247AD5
			public void method_0()
			{
				this.producer.OnProduceStatusChanged -= this.areaScreenSubstrate_0.method_2;
			}

			// Token: 0x0400FF1B RID: 65307
			public GClass2431 producer;

			// Token: 0x0400FF1C RID: 65308
			public AreaScreenSubstrate areaScreenSubstrate_0;
		}

		// Token: 0x02002DCE RID: 11726
		[CompilerGenerated]
		public class Class1970
		{
			// Token: 0x060134C3 RID: 79043 RVA: 0x002498FB File Offset: 0x00247AFB
			public void method_0()
			{
				if (!(this.areaScreenSubstrate_0 == null))
				{
					if (this.areaScreenSubstrate_0.elevelType_0 == this.state)
					{
						this.oldStageGroup.gameObject.SetActive(false);
						return;
					}
				}
			}

			// Token: 0x0400FF1D RID: 65309
			public AreaScreenSubstrate areaScreenSubstrate_0;

			// Token: 0x0400FF1E RID: 65310
			public ELevelType state;

			// Token: 0x0400FF1F RID: 65311
			public CanvasGroup oldStageGroup;
		}

		// Token: 0x02002DCF RID: 11727
		[CompilerGenerated]
		public class Class1971
		{
			// Token: 0x060134C5 RID: 79045 RVA: 0x0024993A File Offset: 0x00247B3A
			public void method_0()
			{
				this.areaScreenSubstrate_0.Event_0 -= this.method_0;
				this.stateChanged = true;
			}

			// Token: 0x060134C6 RID: 79046 RVA: 0x0024995A File Offset: 0x00247B5A
			public Transform method_1(RelatedData arg)
			{
				return this.container;
			}

			// Token: 0x060134C7 RID: 79047 RVA: 0x006BDEC4 File Offset: 0x006BC0C4
			public void method_2(RelatedData item, GInterface257 view)
			{
				this.showTasks.Add(view.Show(item, this.stage, this.levelType, this.areaScreenSubstrate_0.areaData_0, this.areaScreenSubstrate_0.inventoryController_0, this.areaScreenSubstrate_0.iSession));
			}

			// Token: 0x060134C8 RID: 79048 RVA: 0x006BDF10 File Offset: 0x006BC110
			public bool method_3()
			{
				return this.container.rect.height >= this.areaScreenSubstrate_0._maxHeight || Task.WhenAll(this.showTasks).IsCompleted;
			}

			// Token: 0x0400FF20 RID: 65312
			public AreaScreenSubstrate areaScreenSubstrate_0;

			// Token: 0x0400FF21 RID: 65313
			public bool stateChanged;

			// Token: 0x0400FF22 RID: 65314
			public RectTransform container;

			// Token: 0x0400FF23 RID: 65315
			public List<Task> showTasks;

			// Token: 0x0400FF24 RID: 65316
			public Stage stage;

			// Token: 0x0400FF25 RID: 65317
			public ELevelType levelType;
		}

		// Token: 0x02002DD0 RID: 11728
		[CompilerGenerated]
		public class Class1972
		{
			// Token: 0x060134CA RID: 79050 RVA: 0x006BDF50 File Offset: 0x006BC150
			public bool method_0(KeyValuePair<EPanelType, RelatedData> x)
			{
				AreaScreenSubstrate areaScreenSubstrate = this.areaScreenSubstrate_0;
				KeyValuePair<EPanelType, RelatedData> keyValuePair = x;
				return areaScreenSubstrate.method_10(keyValuePair.Value.Type, this.levelType);
			}

			// Token: 0x0400FF26 RID: 65318
			public AreaScreenSubstrate areaScreenSubstrate_0;

			// Token: 0x0400FF27 RID: 65319
			public ELevelType levelType;
		}
	}
}
