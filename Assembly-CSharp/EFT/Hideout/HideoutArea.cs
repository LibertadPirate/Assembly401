using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using Cinemachine;
using EFT.InventoryLogic;
using UnityEngine;

namespace EFT.Hideout
{
	// Token: 0x020013A7 RID: 5031
	public class HideoutArea : MonoBehaviour, GInterface245, GInterface177
	{
		// Token: 0x170017AD RID: 6061
		// (get) Token: 0x0600A0A8 RID: 41128 RVA: 0x001E2D04 File Offset: 0x001E0F04
		// (set) Token: 0x0600A0A9 RID: 41129 RVA: 0x001E2D0C File Offset: 0x001E0F0C
		public HideoutAreaStashController StashController { get; set; }

		// Token: 0x1400025A RID: 602
		// (add) Token: 0x0600A0AA RID: 41130 RVA: 0x004E2310 File Offset: 0x004E0510
		// (remove) Token: 0x0600A0AB RID: 41131 RVA: 0x004E2348 File Offset: 0x004E0548
		public event Action LightLevelChanged
		{
			[CompilerGenerated]
			add
			{
				Action action = this.action_0;
				Action action2;
				do
				{
					action2 = action;
					Action value2 = (Action)Delegate.Combine(action2, value);
					action = Interlocked.CompareExchange<Action>(ref this.action_0, value2, action2);
				}
				while (action != action2);
			}
			[CompilerGenerated]
			remove
			{
				Action action = this.action_0;
				Action action2;
				do
				{
					action2 = action;
					Action value2 = (Action)Delegate.Remove(action2, value);
					action = Interlocked.CompareExchange<Action>(ref this.action_0, value2, action2);
				}
				while (action != action2);
			}
		}

		// Token: 0x170017AE RID: 6062
		// (get) Token: 0x0600A0AC RID: 41132 RVA: 0x001E2D15 File Offset: 0x001E0F15
		public AreaData Data
		{
			get
			{
				return this.areaData_0;
			}
		}

		// Token: 0x170017AF RID: 6063
		// (get) Token: 0x0600A0AD RID: 41133 RVA: 0x001E2D1D File Offset: 0x001E0F1D
		public HideoutArea Area
		{
			get
			{
				return this;
			}
		}

		// Token: 0x170017B0 RID: 6064
		// (get) Token: 0x0600A0AE RID: 41134 RVA: 0x001E2D20 File Offset: 0x001E0F20
		public AreaTemplate AreaTemplate
		{
			get
			{
				return this._areaTemplate;
			}
		}

		// Token: 0x170017B1 RID: 6065
		// (get) Token: 0x0600A0AF RID: 41135 RVA: 0x001E2D28 File Offset: 0x001E0F28
		public HideoutAreaDefaultLevel AreaDefaultLevel
		{
			get
			{
				return this._areaDefaultLevel;
			}
		}

		// Token: 0x170017B2 RID: 6066
		// (get) Token: 0x0600A0B0 RID: 41136 RVA: 0x001E2D30 File Offset: 0x001E0F30
		public HideoutAreaLevel[] AreaLevels
		{
			get
			{
				return this._areaLevels;
			}
		}

		// Token: 0x170017B3 RID: 6067
		// (get) Token: 0x0600A0B1 RID: 41137 RVA: 0x001E2D38 File Offset: 0x001E0F38
		public HideoutAreaLevel CurrentLevel
		{
			get
			{
				return this.hideoutAreaLevel_0;
			}
		}

		// Token: 0x170017B4 RID: 6068
		// (get) Token: 0x0600A0B2 RID: 41138 RVA: 0x001E2D40 File Offset: 0x001E0F40
		// (set) Token: 0x0600A0B3 RID: 41139 RVA: 0x001E2D4D File Offset: 0x001E0F4D
		public Transform HighlightTransform
		{
			get
			{
				return this.hideoutAreaLevel_0.HighlightTransform;
			}
			set
			{
				this.hideoutAreaLevel_0.HighlightTransform = value;
			}
		}

		// Token: 0x170017B5 RID: 6069
		// (get) Token: 0x0600A0B4 RID: 41140 RVA: 0x001E2D5B File Offset: 0x001E0F5B
		public Color HighlightColor
		{
			get
			{
				return this._highlightColor;
			}
		}

		// Token: 0x170017B6 RID: 6070
		// (get) Token: 0x0600A0B5 RID: 41141 RVA: 0x001E2D63 File Offset: 0x001E0F63
		public CinemachineVirtualCamera AreaCamera
		{
			get
			{
				return this._areaCamera;
			}
		}

		// Token: 0x170017B7 RID: 6071
		// (get) Token: 0x0600A0B6 RID: 41142 RVA: 0x001E2D6B File Offset: 0x001E0F6B
		public CinemachineVirtualCamera SpecialActionCamera
		{
			get
			{
				return this._specialActionCamera;
			}
		}

		// Token: 0x170017B8 RID: 6072
		// (get) Token: 0x0600A0B7 RID: 41143 RVA: 0x001E2D73 File Offset: 0x001E0F73
		public Transform AreaIconPoint
		{
			get
			{
				return this._areaIconPoint;
			}
		}

		// Token: 0x170017B9 RID: 6073
		// (get) Token: 0x0600A0B8 RID: 41144 RVA: 0x001E2D7B File Offset: 0x001E0F7B
		// (set) Token: 0x0600A0B9 RID: 41145 RVA: 0x001E2D83 File Offset: 0x001E0F83
		public AreaLevelAudio AudioAmbiance { get; set; }

		// Token: 0x0600A0BA RID: 41146 RVA: 0x004E2380 File Offset: 0x004E0580
		public void Init(AreaData areaData, InventoryController inventoryController, Profile profile, GClass2421 customizationController)
		{
			HideoutArea.Struct614 @struct;
			@struct.asyncVoidMethodBuilder_0 = AsyncVoidMethodBuilder.Create();
			@struct.hideoutArea_0 = this;
			@struct.areaData = areaData;
			@struct.inventoryController = inventoryController;
			@struct.profile = profile;
			@struct.customizationController = customizationController;
			@struct.int_0 = -1;
			@struct.asyncVoidMethodBuilder_0.Start<HideoutArea.Struct614>(ref @struct);
		}

		// Token: 0x0600A0BB RID: 41147 RVA: 0x001E2D8C File Offset: 0x001E0F8C
		public void method_0(Dictionary<EHideoutCustomizationType, GClass3679> customizationPack)
		{
			HideoutAreaLevel currentLevel = this.CurrentLevel;
			if (currentLevel == null)
			{
				return;
			}
			currentLevel.UpdateGarbage(customizationPack);
		}

		// Token: 0x0600A0BC RID: 41148 RVA: 0x001E2D9F File Offset: 0x001E0F9F
		public void method_1(bool visible)
		{
			this._areaLevels[this.areaData_0.CurrentLevel].gameObject.SetActive(visible);
			if (this._areaDefaultLevel)
			{
				this._areaDefaultLevel.gameObject.SetActive(!visible);
			}
		}

		// Token: 0x0600A0BD RID: 41149 RVA: 0x001E2DDF File Offset: 0x001E0FDF
		public void Update()
		{
			this._areaTemplate.AreaBehaviour.BehaviourUpdate();
		}

		// Token: 0x0600A0BE RID: 41150 RVA: 0x001E2DF1 File Offset: 0x001E0FF1
		public void method_2()
		{
			Stage nextStage = this.Data.NextStage;
			if (nextStage != null && nextStage.ConstructionTime.Data >= 1E-45f)
			{
				this.AudioAmbiance.AreaStatus = this.Data.Status;
			}
		}

		// Token: 0x0600A0BF RID: 41151 RVA: 0x001E2E31 File Offset: 0x001E1031
		public void method_3(ELightStatus lightStatus)
		{
			this.AudioAmbiance.LightStatus = lightStatus;
		}

		// Token: 0x0600A0C0 RID: 41152 RVA: 0x004E23D8 File Offset: 0x004E05D8
		public void method_4()
		{
			HideoutArea.Struct617 @struct;
			@struct.asyncVoidMethodBuilder_0 = AsyncVoidMethodBuilder.Create();
			@struct.hideoutArea_0 = this;
			@struct.int_0 = -1;
			@struct.asyncVoidMethodBuilder_0.Start<HideoutArea.Struct617>(ref @struct);
		}

		// Token: 0x0600A0C1 RID: 41153 RVA: 0x004E2410 File Offset: 0x004E0610
		public void method_5(AreaLevelAudio source)
		{
			if (this.AudioAmbiance == source)
			{
				return;
			}
			if (this.AudioAmbiance != null)
			{
				this.AudioAmbiance.Pause();
			}
			source.Init(this.hideoutAreaLevel_0.Sounds, this.Data.LightStatus, this.Data.Status);
			this.AudioAmbiance = source;
			this.AudioAmbiance.Resume();
		}

		// Token: 0x0600A0C2 RID: 41154 RVA: 0x001E2E3F File Offset: 0x001E103F
		public void method_6(bool silent)
		{
			this.AudioAmbiance.LevelChanged(silent);
		}

		// Token: 0x0600A0C3 RID: 41155 RVA: 0x001E2E4D File Offset: 0x001E104D
		public void SetLightingLevel(ELightingLevel level)
		{
			this.elightingLevel_0 = level;
			if (this.hideoutAreaLevel_0 != null)
			{
				this.hideoutAreaLevel_0.SetLightLevel(this.elightingLevel_0);
			}
			Action action = this.action_0;
			if (action == null)
			{
				return;
			}
			action();
		}

		// Token: 0x0600A0C4 RID: 41156 RVA: 0x004E2480 File Offset: 0x004E0680
		public void EnableIlluminationLevels(IReadOnlyCollection<ELightingLevel> availableLevels)
		{
			HideoutAreaLevel[] areaLevels = this._areaLevels;
			for (int i = 0; i < areaLevels.Length; i++)
			{
				areaLevels[i].SetAvailableLightingLevels(availableLevels);
			}
		}

		// Token: 0x0600A0C5 RID: 41157 RVA: 0x004E24AC File Offset: 0x004E06AC
		public Task SpawnProducedItems(Item[] items)
		{
			HideoutArea.Struct616 @struct;
			@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
			@struct.hideoutArea_0 = this;
			@struct.items = items;
			@struct.int_0 = -1;
			@struct.asyncTaskMethodBuilder_0.Start<HideoutArea.Struct616>(ref @struct);
			return @struct.asyncTaskMethodBuilder_0.Task;
		}

		// Token: 0x0600A0C6 RID: 41158 RVA: 0x004E24F8 File Offset: 0x004E06F8
		public Task method_7(GameObject spawnedObject, Item item)
		{
			HideoutArea.Struct615 @struct;
			@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
			@struct.spawnedObject = spawnedObject;
			@struct.item = item;
			@struct.int_0 = -1;
			@struct.asyncTaskMethodBuilder_0.Start<HideoutArea.Struct615>(ref @struct);
			return @struct.asyncTaskMethodBuilder_0.Task;
		}

		// Token: 0x0600A0C7 RID: 41159 RVA: 0x004E2544 File Offset: 0x004E0744
		public Task<VideocardInstaller> method_8()
		{
			HideoutArea.Struct613 @struct;
			@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder<VideocardInstaller>.Create();
			@struct.hideoutArea_0 = this;
			@struct.int_0 = -1;
			@struct.asyncTaskMethodBuilder_0.Start<HideoutArea.Struct613>(ref @struct);
			return @struct.asyncTaskMethodBuilder_0.Task;
		}

		// Token: 0x0600A0C8 RID: 41160 RVA: 0x004E2588 File Offset: 0x004E0788
		public void RemoveProducedItems(IEnumerable<Item> items)
		{
			foreach (Item item in items)
			{
				KeyValuePair<Item, GameObject> keyValuePair;
				if (item != null && this.dictionary_0.TryGetValue(item.TemplateId, out keyValuePair))
				{
					UnityEngine.Object.Destroy(keyValuePair.Value);
					this.dictionary_0.Remove(item.TemplateId);
				}
			}
			this.hideoutAreaLevel_0.SetItemsOnPlace(this.dictionary_0.Values.Select(new Func<KeyValuePair<Item, GameObject>, GameObject>(HideoutArea.Class1892.class1892_0.method_0)));
		}

		// Token: 0x0600A0C9 RID: 41161 RVA: 0x001E2E85 File Offset: 0x001E1085
		public void AttachVideocard(int count)
		{
			if (this.videocardInstaller_0 != null)
			{
				this.videocardInstaller_0.AttachCard(count).HandleExceptions();
			}
		}

		// Token: 0x0600A0CA RID: 41162 RVA: 0x001E2EA6 File Offset: 0x001E10A6
		public void DetachVideocard()
		{
			if (this.videocardInstaller_0 != null)
			{
				this.videocardInstaller_0.DetachCard();
			}
		}

		// Token: 0x0600A0CB RID: 41163 RVA: 0x001E2EC1 File Offset: 0x001E10C1
		public void OnDestroy()
		{
			HideoutAreaStashController stashController = this.StashController;
			if (stashController != null)
			{
				stashController.Dispose();
			}
			this.addViewListClass.Dispose();
			if (this.AreaTemplate.Type == EAreaType.BitcoinFarm)
			{
				VideocardInstaller.ReleaseBundles();
			}
		}

		// Token: 0x0600A0CD RID: 41165 RVA: 0x001E2F11 File Offset: 0x001E1111
		[CompilerGenerated]
		public void method_9(bool silent)
		{
			this.method_4();
		}

		// Token: 0x0600A0CE RID: 41166 RVA: 0x001E2F19 File Offset: 0x001E1119
		[CompilerGenerated]
		public void method_10(bool isSelected)
		{
			if (isSelected && this.hideoutAreaLevel_0 != null)
			{
				this.AudioAmbiance.Select();
			}
		}

		// Token: 0x0600A0CF RID: 41167 RVA: 0x001E2F37 File Offset: 0x001E1137
		[CompilerGenerated]
		public void method_11()
		{
			this.gclass2421_0.CustomizationChangedAction -= this.method_0;
		}

		// Token: 0x04008324 RID: 33572
		[SerializeField]
		private HideoutAreaTrigger _trigger;

		// Token: 0x04008325 RID: 33573
		[SerializeField]
		private Color _highlightColor;

		// Token: 0x04008326 RID: 33574
		[SerializeField]
		private AreaTemplate _areaTemplate;

		// Token: 0x04008327 RID: 33575
		[Space]
		[SerializeField]
		private HideoutAreaDefaultLevel _areaDefaultLevel;

		// Token: 0x04008328 RID: 33576
		[SerializeField]
		private HideoutAreaLevel[] _areaLevels;

		// Token: 0x04008329 RID: 33577
		[Space]
		[SerializeField]
		private CinemachineVirtualCamera _areaCamera;

		// Token: 0x0400832A RID: 33578
		[SerializeField]
		private CinemachineVirtualCamera _specialActionCamera;

		// Token: 0x0400832B RID: 33579
		[SerializeField]
		private Transform _areaIconPoint;

		// Token: 0x0400832C RID: 33580
		private AreaData areaData_0;

		// Token: 0x0400832D RID: 33581
		private HideoutAreaLevel hideoutAreaLevel_0;

		// Token: 0x0400832E RID: 33582
		private ELightingLevel elightingLevel_0;

		// Token: 0x0400832F RID: 33583
		private GClass2421 gclass2421_0;

		// Token: 0x04008330 RID: 33584
		private readonly Dictionary<string, KeyValuePair<Item, GameObject>> dictionary_0 = new Dictionary<string, KeyValuePair<Item, GameObject>>();

		// Token: 0x04008331 RID: 33585
		private AddViewListClass addViewListClass = new AddViewListClass();

		// Token: 0x04008332 RID: 33586
		private VideocardInstaller videocardInstaller_0;

		// Token: 0x04008333 RID: 33587
		[CompilerGenerated]
		private HideoutAreaStashController hideoutAreaStashController_0;

		// Token: 0x04008334 RID: 33588
		[CompilerGenerated]
		private Action action_0;

		// Token: 0x04008335 RID: 33589
		[CompilerGenerated]
		private AreaLevelAudio areaLevelAudio_0;

		// Token: 0x02002D48 RID: 11592
		[CompilerGenerated]
		[Serializable]
		public class Class1892
		{
			// Token: 0x06013333 RID: 78643 RVA: 0x00248716 File Offset: 0x00246916
			public GameObject method_0(KeyValuePair<Item, GameObject> go)
			{
				return go.Value;
			}

			// Token: 0x0400FD1A RID: 64794
			public static readonly HideoutArea.Class1892 class1892_0 = new HideoutArea.Class1892();

			// Token: 0x0400FD1B RID: 64795
			public static Func<KeyValuePair<Item, GameObject>, GameObject> func_0;
		}
	}
}
