using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using Comfort.Common;
using EFT.InputSystem;
using EFT.InventoryLogic;
using EFT.UI.Map;
using EFT.UI.Screens;
using JetBrains.Annotations;
using TMPro;
using UnityEngine;
using UnityEngine.Events;

namespace EFT.UI.Matchmaker
{
	// Token: 0x02001FF9 RID: 8185
	public class MatchmakerMapPointsScreen : MatchmakerEftScreen<MatchmakerMapPointsScreen.GClass3916, MatchmakerMapPointsScreen>
	{
		// Token: 0x0600FD68 RID: 64872 RVA: 0x00601D1C File Offset: 0x005FFF1C
		public void Awake()
		{
			this._acceptButton.OnClick.AddListener(new UnityAction(this.method_6));
			this._backButton.OnClick.AddListener(new UnityAction(this.method_7));
			this._readyButton.OnClick.AddListener(new UnityAction(this.method_8));
			this._legendButton.onValueChanged.AddListener(new UnityAction<bool>(this.method_9));
		}

		// Token: 0x0600FD69 RID: 64873 RVA: 0x002235D4 File Offset: 0x002217D4
		public override void Show(MatchmakerMapPointsScreen.GClass3916 controller)
		{
			base.Show(controller);
			this.Show(controller.AllowSelection, controller.MapPoints, controller.Location, controller.InventoryController);
		}

		// Token: 0x0600FD6A RID: 64874 RVA: 0x00601D9C File Offset: 0x005FFF9C
		public void Show(bool allowSelection, MapPoints mapPoints, LocationSettingsClass.Location location, InventoryController inventoryController)
		{
			this._substring.text = string.Format((allowSelection ? "SELECT INFILTRATION AREA ON {0}" : "REVIEW INFIL & EXFIL ON {0}").Localized(null), location.LocalizedName.ToUpper());
			this._warningDescription.text = (allowSelection ? "Random entry point will be selected. Acquire map to have an ability to select raid entry points." : "Acquire map to review infiltration areas and exfiltration points.").Localized(null);
			this.mapPoints_0 = mapPoints;
			this.location_0 = location;
			this.ShowGameObject(false);
			this._readyButton.gameObject.SetActive(true);
			MapComponent[] maps = inventoryController.Inventory.AllRealPlayerItems.GetComponents<MapComponent>().ToArray<MapComponent>();
			MapComponent mapComponent = this.method_5(maps);
			if (mapComponent != null && inventoryController.Examined(mapComponent.Item))
			{
				this._pocketMap.Show(mapComponent);
				this._mapPointsManager.Show(allowSelection, this.mapPoints_0);
				this._entryPointPanel.Show(allowSelection, this.mapPoints_0.EntryPoints.ToArray(), new Action<EntryPoint>(this.method_10));
			}
			else
			{
				this._entryPointPanel.Show(allowSelection, this.mapPoints_0.EntryPoints.ToArray(), null);
			}
			GameObject[] array = this._enableWhenNoMap;
			for (int i = 0; i < array.Length; i++)
			{
				array[i].SetActive(mapComponent == null);
			}
			array = this._enableWhenMap;
			for (int i = 0; i < array.Length; i++)
			{
				array[i].SetActive(mapComponent != null);
			}
			this._mapIcon.SetActive(mapComponent != null);
		}

		// Token: 0x0600FD6B RID: 64875 RVA: 0x002235FB File Offset: 0x002217FB
		[CanBeNull]
		public MapComponent method_5(IEnumerable<MapComponent> maps)
		{
			if (this.dictionary_0.ContainsKey(this.location_0.Id))
			{
				return maps.FirstOrDefault(new Func<MapComponent, bool>(this.method_11));
			}
			return null;
		}

		// Token: 0x0600FD6C RID: 64876 RVA: 0x00223629 File Offset: 0x00221829
		public override InputNode.ETranslateResult TranslateCommand(ECommand command)
		{
			if (command.IsCommand(ECommand.Escape))
			{
				Singleton<GUISounds>.Instance.PlayUISound(EUISoundType.MenuEscape);
				this.ScreenController.CloseScreen();
				return InputNode.ETranslateResult.BlockAll;
			}
			return InputNode.GetDefaultBlockResult(command);
		}

		// Token: 0x0600FD6D RID: 64877 RVA: 0x00223654 File Offset: 0x00221854
		public override void Close()
		{
			this._pocketMap.Close();
			this._mapPointsManager.Close();
			this._entryPointPanel.Close();
			base.Close();
		}

		// Token: 0x0600FD6F RID: 64879 RVA: 0x0022367D File Offset: 0x0022187D
		[CompilerGenerated]
		public void method_6()
		{
			this.ScreenController.ShowNextScreen();
		}

		// Token: 0x0600FD70 RID: 64880 RVA: 0x0022368A File Offset: 0x0022188A
		[CompilerGenerated]
		public void method_7()
		{
			this.ScreenController.CloseScreen();
		}

		// Token: 0x0600FD71 RID: 64881 RVA: 0x00223697 File Offset: 0x00221897
		[CompilerGenerated]
		public void method_8()
		{
			this.ScreenController.method_11();
		}

		// Token: 0x0600FD72 RID: 64882 RVA: 0x002236A4 File Offset: 0x002218A4
		[CompilerGenerated]
		public void method_9(bool arg)
		{
			this._legend.SetActive(!this._legend.activeSelf);
		}

		// Token: 0x0600FD73 RID: 64883 RVA: 0x002236BF File Offset: 0x002218BF
		[CompilerGenerated]
		public void method_10(EntryPoint arg)
		{
			this._mapPointsManager.SelectPoint(arg);
		}

		// Token: 0x0600FD74 RID: 64884 RVA: 0x002236CD File Offset: 0x002218CD
		[CompilerGenerated]
		public bool method_11(MapComponent map)
		{
			return this.dictionary_0[this.location_0.Id] == map.Item.TemplateId;
		}

		// Token: 0x0400C28E RID: 49806
		[SerializeField]
		private TextMeshProUGUI _substring;

		// Token: 0x0400C28F RID: 49807
		[SerializeField]
		private TextMeshProUGUI _warningDescription;

		// Token: 0x0400C290 RID: 49808
		[SerializeField]
		private GameObject[] _enableWhenNoMap;

		// Token: 0x0400C291 RID: 49809
		[SerializeField]
		private GameObject[] _enableWhenMap;

		// Token: 0x0400C292 RID: 49810
		[SerializeField]
		private GameObject _mapIcon;

		// Token: 0x0400C293 RID: 49811
		[SerializeField]
		private SelectEntryPointPanel _entryPointPanel;

		// Token: 0x0400C294 RID: 49812
		[SerializeField]
		private MapPointsManager _mapPointsManager;

		// Token: 0x0400C295 RID: 49813
		[SerializeField]
		private DefaultUIButton _acceptButton;

		// Token: 0x0400C296 RID: 49814
		[SerializeField]
		private DefaultUIButton _backButton;

		// Token: 0x0400C297 RID: 49815
		[SerializeField]
		private DefaultUIButton _readyButton;

		// Token: 0x0400C298 RID: 49816
		[SerializeField]
		private SimplePocketMap _pocketMap;

		// Token: 0x0400C299 RID: 49817
		[SerializeField]
		private CustomToggle _legendButton;

		// Token: 0x0400C29A RID: 49818
		[SerializeField]
		private GameObject _legend;

		// Token: 0x0400C29B RID: 49819
		private MapPoints mapPoints_0;

		// Token: 0x0400C29C RID: 49820
		private LocationSettingsClass.Location location_0;

		// Token: 0x0400C29D RID: 49821
		private readonly Dictionary<string, string> dictionary_0 = new Dictionary<string, string>
		{
			{
				"bigmap",
				"5798a2832459774b53341029"
			},
			{
				"factory4_day",
				"574eb85c245977648157eec3"
			},
			{
				"factory4_night",
				"574eb85c245977648157eec3"
			},
			{
				"Woods",
				"5900b89686f7744e704a8747"
			},
			{
				"Shoreline",
				"5a8036fb86f77407252ddc02"
			},
			{
				"Interchange",
				"5be4038986f774527d3fae60"
			},
			{
				"develop",
				"5900b89686f7744e704a8747"
			}
		};

		// Token: 0x0200374C RID: 14156
		public class GClass3916 : GClass3912<MatchmakerMapPointsScreen.GClass3916, MatchmakerMapPointsScreen>
		{
			// Token: 0x170034E3 RID: 13539
			// (get) Token: 0x06015447 RID: 87111 RVA: 0x0025F1D5 File Offset: 0x0025D3D5
			public override EEftScreenType ScreenType
			{
				get
				{
					return EEftScreenType.MapPoints;
				}
			}

			// Token: 0x170034E4 RID: 13540
			// (get) Token: 0x06015448 RID: 87112 RVA: 0x0025F1D9 File Offset: 0x0025D3D9
			public override bool KeyScreen
			{
				get
				{
					return true;
				}
			}

			// Token: 0x06015449 RID: 87113 RVA: 0x0025F1DC File Offset: 0x0025D3DC
			public GClass3916(bool allowSelection, MapPoints mapPoints, LocationSettingsClass.Location location, InventoryController inventoryController, MatchmakerPlayerControllerClass matchmakerPlayersController, ESessionMode sessionMode) : base(matchmakerPlayersController, sessionMode)
			{
				this.AllowSelection = allowSelection;
				this.MapPoints = mapPoints;
				this.Location = location;
				this.InventoryController = inventoryController;
			}

			// Token: 0x0401200A RID: 73738
			public readonly bool AllowSelection;

			// Token: 0x0401200B RID: 73739
			public readonly MapPoints MapPoints;

			// Token: 0x0401200C RID: 73740
			public readonly LocationSettingsClass.Location Location;

			// Token: 0x0401200D RID: 73741
			public readonly InventoryController InventoryController;
		}
	}
}
