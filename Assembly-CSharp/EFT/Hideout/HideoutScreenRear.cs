using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using Comfort.Common;
using DG.Tweening;
using EFT.InputSystem;
using EFT.UI;
using EFT.UI.Screens;
using TMPro;
using UnityEngine;

namespace EFT.Hideout
{
	// Token: 0x02001471 RID: 5233
	public class HideoutScreenRear : EftAsyncScreen<HideoutScreenRear.GClass3921, HideoutScreenRear>
	{
		// Token: 0x17001935 RID: 6453
		// (get) Token: 0x0600A7C7 RID: 42951 RVA: 0x001E781E File Offset: 0x001E5A1E
		// (set) Token: 0x0600A7C8 RID: 42952 RVA: 0x001E7826 File Offset: 0x001E5A26
		public bool FirstPerson
		{
			get
			{
				return this.bool_3;
			}
			set
			{
				if (this.bool_3 == value)
				{
					return;
				}
				this.bool_3 = value;
				this.ScreenController.Bool_4 = this.bool_3;
				this.method_10();
			}
		}

		// Token: 0x17001936 RID: 6454
		// (get) Token: 0x0600A7C9 RID: 42953 RVA: 0x001E7850 File Offset: 0x001E5A50
		public bool Closed
		{
			get
			{
				return this.ScreenController.Closed;
			}
		}

		// Token: 0x0600A7CA RID: 42954 RVA: 0x001E785D File Offset: 0x001E5A5D
		public override void Show(HideoutScreenRear.GClass3921 controller)
		{
			throw new NotImplementedException();
		}

		// Token: 0x0600A7CB RID: 42955 RVA: 0x004F78BC File Offset: 0x004F5ABC
		public override Task ShowAsync(HideoutScreenRear.GClass3921 controller)
		{
			HideoutScreenRear.Struct697 @struct;
			@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
			@struct.hideoutScreenRear_0 = this;
			@struct.controller = controller;
			@struct.int_0 = -1;
			@struct.asyncTaskMethodBuilder_0.Start<HideoutScreenRear.Struct697>(ref @struct);
			return @struct.asyncTaskMethodBuilder_0.Task;
		}

		// Token: 0x0600A7CC RID: 42956 RVA: 0x004F7908 File Offset: 0x004F5B08
		public Task Show(AreaData[] areaDatas, HideoutPlayerOwner playerOwner, ISession session, bool firstPerson, bool resetCameraPosition = false, string ownerName = "")
		{
			HideoutScreenRear.Struct696 @struct;
			@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
			@struct.hideoutScreenRear_0 = this;
			@struct.areaDatas = areaDatas;
			@struct.playerOwner = playerOwner;
			@struct.session = session;
			@struct.firstPerson = firstPerson;
			@struct.resetCameraPosition = resetCameraPosition;
			@struct.ownerName = ownerName;
			@struct.int_0 = -1;
			@struct.asyncTaskMethodBuilder_0.Start<HideoutScreenRear.Struct696>(ref @struct);
			return @struct.asyncTaskMethodBuilder_0.Task;
		}

		// Token: 0x0600A7CD RID: 42957 RVA: 0x001E7864 File Offset: 0x001E5A64
		public void method_3()
		{
			this.HideoutCameraController.NightVisionState = this.hideoutPlayerOwner_0.HideoutPlayer.NightVisionActive;
		}

		// Token: 0x0600A7CE RID: 42958 RVA: 0x001E7881 File Offset: 0x001E5A81
		public void method_4(HideoutArea area)
		{
			this.method_7(false, area != null, (area != null) ? area.Data : null);
		}

		// Token: 0x0600A7CF RID: 42959 RVA: 0x001E78A3 File Offset: 0x001E5AA3
		public void method_5(HideoutArea area)
		{
			this.method_6(HideoutScreenRear.EAreaSpecialAction.Qte, (area != null) ? area.Data : null);
		}

		// Token: 0x0600A7D0 RID: 42960 RVA: 0x001E78BE File Offset: 0x001E5ABE
		public void ExitQte()
		{
			MonoBehaviourSingleton<PreloaderUI>.Instance.StartBlackScreenShow(1f, 2f, new Action(this.method_13));
		}

		// Token: 0x0600A7D1 RID: 42961 RVA: 0x004F7980 File Offset: 0x004F5B80
		public void method_6(HideoutScreenRear.EAreaSpecialAction eSpecialAction, AreaData selectedArea = null)
		{
			this.SetPointOfView(false);
			this.ScreenController.UpdateEnvironmentSettings();
			MonoBehaviourSingleton<PreloaderUI>.Instance.SetMenuTaskBarVisibility(false);
			MonoBehaviourSingleton<PreloaderUI>.Instance.StartBlackScreenShow(1f, 2f, new Action(HideoutScreenRear.Class2014.class2014_0.method_2));
			this._hideoutAreaQTEScreen.Show(this.hideoutPlayerOwner_0, selectedArea, this);
			this._hideoutAreaQTEScreen.SpecialAreaActionSelected(selectedArea, false).HandleExceptions();
			this.method_9(true);
		}

		// Token: 0x0600A7D2 RID: 42962 RVA: 0x004F7A0C File Offset: 0x004F5C0C
		public void ReturnToHideoutMode()
		{
			this.bool_1 = false;
			this._hideoutScreenOverlay.Show(this.hideoutPlayerOwner_0, true, this.iSession, this.areaData_0, this);
			this._hideoutScreenOverlay.ReturnToPreviousState();
			this._hideoutScreenOverlay.AreaSelected(null, false).HandleExceptions();
		}

		// Token: 0x0600A7D3 RID: 42963 RVA: 0x004F7A5C File Offset: 0x004F5C5C
		public void method_7(bool firstPerson, bool returnToFirstPerson, AreaData selectedArea = null)
		{
			this.SetPointOfView(firstPerson);
			this.ScreenController.UpdateEnvironmentSettings();
			if (firstPerson)
			{
				return;
			}
			this._hideoutScreenOverlay.Show(this.hideoutPlayerOwner_0, returnToFirstPerson, this.iSession, this.areaData_0, this);
			this._hideoutScreenOverlay.AreaSelected(selectedArea, false).HandleExceptions();
		}

		// Token: 0x0600A7D4 RID: 42964 RVA: 0x001E78E0 File Offset: 0x001E5AE0
		public void method_8(bool _)
		{
			this.areaData_0 = Singleton<HideoutClass>.Instance.AreaDatas.Where(new Func<AreaData, bool>(HideoutScreenRear.Class2014.class2014_0.method_3)).ToArray<AreaData>();
		}

		// Token: 0x0600A7D5 RID: 42965 RVA: 0x001E791B File Offset: 0x001E5B1B
		public void SetPointOfView(bool firstPerson)
		{
			this.FirstPerson = firstPerson;
			if (!this.FirstPerson && this.hideoutPlayerOwner_0.FirstPersonMode)
			{
				this.HideoutCameraController.ResetPlayerPosition(this.hideoutPlayerOwner_0.Player);
			}
			this.hideoutPlayerOwner_0.SetPointOfView(firstPerson);
		}

		// Token: 0x0600A7D6 RID: 42966 RVA: 0x001E795B File Offset: 0x001E5B5B
		public override ECursorResult ShouldLockCursor()
		{
			if (!this.FirstPerson)
			{
				return ECursorResult.Ignore;
			}
			return ECursorResult.LockCursor;
		}

		// Token: 0x0600A7D7 RID: 42967 RVA: 0x001E7968 File Offset: 0x001E5B68
		public override InputNode.ETranslateResult TranslateCommand(ECommand command)
		{
			return InputNode.ETranslateResult.Ignore;
		}

		// Token: 0x0600A7D8 RID: 42968 RVA: 0x001E796B File Offset: 0x001E5B6B
		public override void TranslateAxes(ref float[] axes)
		{
			if (!this.FirstPerson)
			{
				axes = null;
			}
		}

		// Token: 0x0600A7D9 RID: 42969 RVA: 0x001E7978 File Offset: 0x001E5B78
		public void method_9(bool selected)
		{
			this.bool_1 = selected;
			this.method_10();
		}

		// Token: 0x0600A7DA RID: 42970 RVA: 0x004F7AB0 File Offset: 0x004F5CB0
		public void method_10()
		{
			bool pointOfView = this.bool_1 || this.bool_3;
			foreach (AreaWorldPanel areaWorldPanel in this.list_1)
			{
				areaWorldPanel.SetPointOfView(pointOfView);
			}
			bool visible = !this.hideoutPlayerOwner_0.IsGuest && !this.bool_1 && (this.bool_2 || !this.FirstPerson);
			this.method_11(visible);
		}

		// Token: 0x0600A7DB RID: 42971 RVA: 0x001E7987 File Offset: 0x001E5B87
		public void method_11(bool visible)
		{
			this._areaIconsContainerCanvasGroup.DOKill(false);
			this._areaIconsContainerCanvasGroup.DOFade(visible ? 1f : 0f, 0.8f);
			this._areaIconsContainerCanvasGroup.blocksRaycasts = visible;
		}

		// Token: 0x0600A7DC RID: 42972 RVA: 0x001E79C2 File Offset: 0x001E5BC2
		public void method_12()
		{
			this.bool_2 = !this.bool_2;
			GClass2452.InfoIconsStatus = this.bool_2;
			this.method_10();
		}

		// Token: 0x0600A7DD RID: 42973 RVA: 0x004F7B4C File Offset: 0x004F5D4C
		public void Update()
		{
			Camera camera = CameraClass.Instance.Camera;
			if (camera == null)
			{
				return;
			}
			Vector2 vector = new Vector2((float)Screen.width, (float)Screen.height);
			foreach (AreaWorldPanel areaWorldPanel in this.list_1)
			{
				if (areaWorldPanel == null)
				{
					Debug.LogError("Null view found in _areaWorldPanels!");
				}
				else if (areaWorldPanel.Data.AreaIconPoint == null)
				{
					Debug.LogError("Null AreaIconPoint in " + areaWorldPanel.Data.Template.Name + "!");
				}
				else
				{
					Vector3 position = areaWorldPanel.Data.AreaIconPoint.position;
					Vector3 vector2 = camera.WorldToViewportPoint(position);
					float num = (camera.transform.position - position).magnitude;
					if (vector2.z < 0f)
					{
						num *= -1f;
					}
					Vector3 position2 = new Vector3(vector2.x * vector.x, vector2.y * vector.y, num);
					areaWorldPanel.SetPosition(position2);
				}
			}
			this.UpdateFakePlayerCollider(Time.deltaTime);
		}

		// Token: 0x0600A7DE RID: 42974 RVA: 0x004F7CA4 File Offset: 0x004F5EA4
		public void CreateFakePlayerCollider(HideoutPlayer player)
		{
			GameObject gameObject = new GameObject("[Fake player collider]");
			gameObject.transform.SetParent(CameraClass.Instance.Camera.gameObject.transform, false);
			gameObject.layer = LayerMaskClass.PlayerLayer;
			BoxCollider boxCollider = gameObject.AddComponent<BoxCollider>();
			boxCollider.size = Vector3.one;
			boxCollider.isTrigger = true;
			boxCollider.enabled = false;
			this.triggerColliderSearcher_0 = gameObject.AddComponent<TriggerColliderSearcher>();
			this.triggerColliderSearcher_0.Init(boxCollider, EFTHardSettings.Instance.TriggersCastLayerMask);
			this.triggerColliderSearcher_0.OverrideTransformPosition = gameObject.transform;
			this.triggerColliderSearcher_0.ConnectToCharacterController(player._characterController);
			this.triggerColliderSearcher_0.IsEnabled = true;
			Singleton<GameWorld>.Instance.RegisterPlayerCollider(player, boxCollider);
		}

		// Token: 0x0600A7DF RID: 42975 RVA: 0x001E79E4 File Offset: 0x001E5BE4
		public void UpdateFakePlayerCollider(float deltaTime)
		{
			if (this.triggerColliderSearcher_0)
			{
				this.triggerColliderSearcher_0.ManualUpdate(deltaTime, true);
			}
		}

		// Token: 0x0600A7E0 RID: 42976 RVA: 0x001E7A00 File Offset: 0x001E5C00
		public void DestroyFakePlayerCollider()
		{
			UnityEngine.Object.Destroy(this.triggerColliderSearcher_0.gameObject);
			this.triggerColliderSearcher_0 = null;
		}

		// Token: 0x0600A7E1 RID: 42977 RVA: 0x004F7D64 File Offset: 0x004F5F64
		public override void Close()
		{
			if (this.hideoutPlayerOwner_0.IsGuest)
			{
				Singleton<HideoutClass>.Instance.EnergyController.SetInfinityGeneration(false);
			}
			CameraClass.Instance.Camera.clearFlags = CameraClearFlags.Skybox;
			this.hideoutPlayerOwner_0.OnSelectArea -= this.method_4;
			this.hideoutPlayerOwner_0.OnToggleInfoIcons -= this.method_12;
			this.hideoutPlayerOwner_0.OnSpecialAreaActionSelection -= this.method_5;
			this.hideoutPlayerOwner_0.OnExitQte -= this.ExitQte;
			this._hideoutScreenOverlay.OnCustomizationPanelVisibilityChanged -= this.method_11;
			this.DestroyFakePlayerCollider();
			this._hideoutScreenOverlay.Close();
			this._hideoutAreaQTEScreen.Close();
			this.list_1.Clear();
			base.Close();
		}

		// Token: 0x0600A7E3 RID: 42979 RVA: 0x001E7A33 File Offset: 0x001E5C33
		[CompilerGenerated]
		public void method_13()
		{
			MonoBehaviourSingleton<PreloaderUI>.Instance.FadeBlackScreen(1f, -2f);
			this._hideoutAreaQTEScreen.Close();
			this.ReturnToHideoutMode();
		}

		// Token: 0x040087A3 RID: 34723
		[SerializeField]
		private AreaWorldPanel _areaPanelTemplate;

		// Token: 0x040087A4 RID: 34724
		[SerializeField]
		private Transform _areaIconsContainer;

		// Token: 0x040087A5 RID: 34725
		[SerializeField]
		private CanvasGroup _areaIconsContainerCanvasGroup;

		// Token: 0x040087A6 RID: 34726
		[SerializeField]
		private HideoutScreenOverlay _hideoutScreenOverlay;

		// Token: 0x040087A7 RID: 34727
		[SerializeField]
		private HideoutAreaQTEOverlay _hideoutAreaQTEScreen;

		// Token: 0x040087A8 RID: 34728
		[SerializeField]
		private Dictionary<HideoutScreenRear.EAreaSpecialAction, GInterface259> _specialActionsScreens;

		// Token: 0x040087A9 RID: 34729
		[SerializeField]
		private TMP_Text _hideoutText;

		// Token: 0x040087AA RID: 34730
		public HideoutCameraController HideoutCameraController;

		// Token: 0x040087AB RID: 34731
		private readonly List<AreaWorldPanel> list_1 = new List<AreaWorldPanel>();

		// Token: 0x040087AC RID: 34732
		private bool bool_1;

		// Token: 0x040087AD RID: 34733
		private GClass3821<AreaData, AreaWorldPanel> gclass3821_0;

		// Token: 0x040087AE RID: 34734
		private bool bool_2;

		// Token: 0x040087AF RID: 34735
		private bool bool_3 = true;

		// Token: 0x040087B0 RID: 34736
		private AreaData[] areaData_0;

		// Token: 0x040087B1 RID: 34737
		private HideoutPlayerOwner hideoutPlayerOwner_0;

		// Token: 0x040087B2 RID: 34738
		private ISession iSession;

		// Token: 0x040087B3 RID: 34739
		private TriggerColliderSearcher triggerColliderSearcher_0;

		// Token: 0x02002E1C RID: 11804
		public class GClass3921 : GClass3920<HideoutScreenRear.GClass3921, HideoutScreenRear>
		{
			// Token: 0x170030A5 RID: 12453
			// (get) Token: 0x06013597 RID: 79255 RVA: 0x0024A2EF File Offset: 0x002484EF
			public override EEftScreenType ScreenType
			{
				get
				{
					return EEftScreenType.Hideout;
				}
			}

			// Token: 0x170030A6 RID: 12454
			// (get) Token: 0x06013598 RID: 79256 RVA: 0x0024A2F3 File Offset: 0x002484F3
			public override bool KeyScreen
			{
				get
				{
					return true;
				}
			}

			// Token: 0x170030A7 RID: 12455
			// (get) Token: 0x06013599 RID: 79257 RVA: 0x0024A2F6 File Offset: 0x002484F6
			public override EShadingStateSwitcher ShadingType
			{
				get
				{
					return EShadingStateSwitcher.Hideout;
				}
			}

			// Token: 0x170030A8 RID: 12456
			// (get) Token: 0x0601359A RID: 79258 RVA: 0x0024A2FA File Offset: 0x002484FA
			public override EStateSwitcher UnrestrictedFrameRate
			{
				get
				{
					return EStateSwitcher.Enabled;
				}
			}

			// Token: 0x170030A9 RID: 12457
			// (get) Token: 0x0601359B RID: 79259 RVA: 0x0024A2FD File Offset: 0x002484FD
			public override EStateSwitcher IgnorePlayerInput
			{
				get
				{
					return EStateSwitcher.LastState;
				}
			}

			// Token: 0x170030AA RID: 12458
			// (get) Token: 0x0601359C RID: 79260 RVA: 0x0024A300 File Offset: 0x00248500
			public override EStateSwitcher MenuChatBarVisibility
			{
				get
				{
					return EStateSwitcher.Enabled;
				}
			}

			// Token: 0x170030AB RID: 12459
			// (get) Token: 0x0601359D RID: 79261 RVA: 0x0024A303 File Offset: 0x00248503
			public override EStateSwitcher TaskBarButtonsAvailability
			{
				get
				{
					return EStateSwitcher.Enabled;
				}
			}

			// Token: 0x170030AC RID: 12460
			// (get) Token: 0x0601359E RID: 79262 RVA: 0x0024A306 File Offset: 0x00248506
			public override EStateSwitcher ShowEnvironment
			{
				get
				{
					return EStateSwitcher.Disabled;
				}
			}

			// Token: 0x170030AD RID: 12461
			// (get) Token: 0x0601359F RID: 79263 RVA: 0x0024A309 File Offset: 0x00248509
			public override EStateSwitcher EnvironmentOverlay
			{
				get
				{
					return EStateSwitcher.Disabled;
				}
			}

			// Token: 0x170030AE RID: 12462
			// (get) Token: 0x060135A0 RID: 79264 RVA: 0x0024A30C File Offset: 0x0024850C
			public override EStateSwitcher ShowEnvironmentCamera
			{
				get
				{
					return EStateSwitcher.Disabled;
				}
			}

			// Token: 0x170030AF RID: 12463
			// (get) Token: 0x060135A1 RID: 79265 RVA: 0x0024A30F File Offset: 0x0024850F
			public override EStateSwitcher CameraBlur
			{
				get
				{
					return EStateSwitcher.Disabled;
				}
			}

			// Token: 0x060135A2 RID: 79266 RVA: 0x0024A312 File Offset: 0x00248512
			public GClass3921(AreaData[] areaDatas, HideoutPlayerOwner playerOwner, ISession session, bool resetCameraPosition, string ownerName)
			{
				this.AreaDatas = areaDatas;
				this.PlayerOwner = playerOwner;
				this.Session = session;
				this.ResetCameraPosition = resetCameraPosition;
				this.OwnerName = ownerName;
			}

			// Token: 0x060135A3 RID: 79267 RVA: 0x0024A34A File Offset: 0x0024854A
			public void UpdateEnvironmentSettings()
			{
				this.PrepareEnvironment();
			}

			// Token: 0x060135A4 RID: 79268 RVA: 0x006C1C80 File Offset: 0x006BFE80
			public Task SelectArea(EAreaType area, bool wait)
			{
				HideoutScreenRear.GClass3921.Struct695 @struct;
				@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
				@struct.gclass3921_0 = this;
				@struct.area = area;
				@struct.int_0 = -1;
				@struct.asyncTaskMethodBuilder_0.Start<HideoutScreenRear.GClass3921.Struct695>(ref @struct);
				return @struct.asyncTaskMethodBuilder_0.Task;
			}

			// Token: 0x04010058 RID: 65624
			[NonSerialized]
			public bool Bool_4;

			// Token: 0x04010059 RID: 65625
			public readonly AreaData[] AreaDatas;

			// Token: 0x0401005A RID: 65626
			public readonly HideoutPlayerOwner PlayerOwner;

			// Token: 0x0401005B RID: 65627
			public readonly ISession Session;

			// Token: 0x0401005C RID: 65628
			public readonly bool ResetCameraPosition;

			// Token: 0x0401005D RID: 65629
			public readonly string OwnerName = "";

			// Token: 0x02003A87 RID: 14983
			[CompilerGenerated]
			public class Class2013
			{
				// Token: 0x060160F0 RID: 90352 RVA: 0x002692A3 File Offset: 0x002674A3
				public bool method_0(AreaData x)
				{
					return x.Template.Type == this.area;
				}

				// Token: 0x04012B64 RID: 76644
				public EAreaType area;
			}
		}

		// Token: 0x02002E1D RID: 11805
		public enum EAreaSpecialAction
		{
			// Token: 0x0401005F RID: 65631
			Qte = 1
		}

		// Token: 0x02002E1E RID: 11806
		[CompilerGenerated]
		[Serializable]
		public class Class2014
		{
			// Token: 0x060135A7 RID: 79271 RVA: 0x0024A366 File Offset: 0x00248566
			public bool method_0(AreaData data)
			{
				return data.Selected;
			}

			// Token: 0x060135A8 RID: 79272 RVA: 0x0024A36E File Offset: 0x0024856E
			public bool method_1(KeyValuePair<AreaData, AreaWorldPanel> x)
			{
				return x.Key.Selected;
			}

			// Token: 0x060135A9 RID: 79273 RVA: 0x0024A37C File Offset: 0x0024857C
			public void method_2()
			{
				MonoBehaviourSingleton<PreloaderUI>.Instance.FadeBlackScreen(0.5f, -2f);
			}

			// Token: 0x060135AA RID: 79274 RVA: 0x0024A392 File Offset: 0x00248592
			public bool method_3(AreaData x)
			{
				if (x.Enabled)
				{
					return x.Requirements.All(new Func<Requirement, bool>(HideoutScreenRear.Class2014.class2014_0.method_4));
				}
				return false;
			}

			// Token: 0x060135AB RID: 79275 RVA: 0x0024A3C8 File Offset: 0x002485C8
			public bool method_4(Requirement r)
			{
				return r.Fulfilled;
			}

			// Token: 0x04010060 RID: 65632
			public static readonly HideoutScreenRear.Class2014 class2014_0 = new HideoutScreenRear.Class2014();

			// Token: 0x04010061 RID: 65633
			public static Func<AreaData, bool> func_0;

			// Token: 0x04010062 RID: 65634
			public static Func<KeyValuePair<AreaData, AreaWorldPanel>, bool> func_1;

			// Token: 0x04010063 RID: 65635
			public static Action action_0;

			// Token: 0x04010064 RID: 65636
			public static Func<Requirement, bool> func_2;

			// Token: 0x04010065 RID: 65637
			public static Func<AreaData, bool> func_3;
		}

		// Token: 0x02002E1F RID: 11807
		[CompilerGenerated]
		public class Class2015
		{
			// Token: 0x060135AD RID: 79277 RVA: 0x0024A3D8 File Offset: 0x002485D8
			public void method_0(bool isEnabled)
			{
				this.hideoutScreenRear_0.method_11(!isEnabled);
			}

			// Token: 0x060135AE RID: 79278 RVA: 0x0024A3E9 File Offset: 0x002485E9
			public void method_1()
			{
				this.playerOwner.OnShootingRangeStatusChange -= this.hideoutScreenRear_0.method_9;
			}

			// Token: 0x060135AF RID: 79279 RVA: 0x0024A407 File Offset: 0x00248607
			public AreaWorldPanel method_2(AreaData arg)
			{
				return this.hideoutScreenRear_0._areaPanelTemplate;
			}

			// Token: 0x060135B0 RID: 79280 RVA: 0x0024A414 File Offset: 0x00248614
			public Transform method_3(AreaData arg)
			{
				return this.hideoutScreenRear_0._areaIconsContainer;
			}

			// Token: 0x060135B1 RID: 79281 RVA: 0x006C1CCC File Offset: 0x006BFECC
			public void method_4(AreaData item, AreaWorldPanel view)
			{
				Action<AreaPanel> onSelected;
				if ((onSelected = this.action_0) == null)
				{
					onSelected = (this.action_0 = new Action<AreaPanel>(this.method_5));
				}
				view.Show(item, onSelected);
				view.SetPointOfView(this.hideoutScreenRear_0.FirstPerson);
				this.hideoutScreenRear_0.list_1.Add(view);
				this.hideoutScreenRear_0.UI.AddDisposable(item.OnSelected.Subscribe(new Action<bool>(this.hideoutScreenRear_0.method_9)));
			}

			// Token: 0x060135B2 RID: 79282 RVA: 0x0024A421 File Offset: 0x00248621
			public void method_5(AreaPanel arg)
			{
				this.hideoutScreenRear_0._hideoutScreenOverlay.AreaSelected(arg.Data, true).HandleExceptions();
			}

			// Token: 0x04010066 RID: 65638
			public HideoutScreenRear hideoutScreenRear_0;

			// Token: 0x04010067 RID: 65639
			public HideoutPlayerOwner playerOwner;

			// Token: 0x04010068 RID: 65640
			public Action<AreaPanel> action_0;
		}
	}
}
