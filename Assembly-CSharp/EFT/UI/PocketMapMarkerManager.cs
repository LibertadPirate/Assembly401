using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using Comfort.Common;
using EFT.InventoryLogic;
using JetBrains.Annotations;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace EFT.UI
{
	// Token: 0x02001EBE RID: 7870
	public class PocketMapMarkerManager : MonoBehaviour, IPointerClickHandler, IEventSystemHandler
	{
		// Token: 0x170028FD RID: 10493
		// (get) Token: 0x0600F27A RID: 62074 RVA: 0x0021AF68 File Offset: 0x00219168
		// (set) Token: 0x0600F27B RID: 62075 RVA: 0x0021AF70 File Offset: 0x00219170
		public bool Shown { get; set; }

		// Token: 0x0600F27C RID: 62076 RVA: 0x005DB9B4 File Offset: 0x005D9BB4
		public void Awake()
		{
			PocketMapMarkerManager.ToggleData[] toggles = this._toggles;
			for (int i = 0; i < toggles.Length; i++)
			{
				PocketMapMarkerManager.ToggleData toggleData = toggles[i];
				PocketMapMarkerManager.ToggleData toggleDataSave = toggleData;
				toggleData.Toggle.onValueChanged.AddListener(delegate(bool value)
				{
					this.SetMarkersVisible(toggleDataSave.Type, value);
				});
			}
			this._legendButton.onValueChanged.AddListener(delegate(bool arg)
			{
				this._legend.SetActive(!this._legend.activeSelf);
			});
		}

		// Token: 0x0600F27D RID: 62077 RVA: 0x005DBA28 File Offset: 0x005D9C28
		public void Show(MapComponent map, InventoryController inventoryController, MapMarkerWindow markerWindow)
		{
			this.Shown = true;
			this._map = map;
			this._mapOwner = map.Item.Parent.GetOwner();
			this._inventoryController = inventoryController;
			this._markerWindow = markerWindow;
			this._mapOwner.CreateMapMarkerEvent += this.OnCreateMapMarkerEvent;
			this._mapOwner.EditMapMarkerEvent += this.OnEditMapMarkerEvent;
			this._mapOwner.DeleteMapMarkerEvent += this.OnDeleteMapMarkerEvent;
			foreach (MapMarker marker in this._map.Markers)
			{
				this.CreateMarkerView(marker);
			}
			this.UpdateLegend();
		}

		// Token: 0x0600F27E RID: 62078 RVA: 0x005DBB00 File Offset: 0x005D9D00
		public void Hide()
		{
			this._mapOwner.CreateMapMarkerEvent -= this.OnCreateMapMarkerEvent;
			this._mapOwner.EditMapMarkerEvent -= this.OnEditMapMarkerEvent;
			this._mapOwner.DeleteMapMarkerEvent -= this.OnDeleteMapMarkerEvent;
			foreach (PocketMapMarker pocketMapMarker in this._markers)
			{
				UnityEngine.Object.Destroy(pocketMapMarker.gameObject);
			}
			this._markers.Clear();
			this.Shown = false;
			this._markerWindow.Hide();
		}

		// Token: 0x0600F27F RID: 62079 RVA: 0x005DBBB8 File Offset: 0x005D9DB8
		public void OnCreateMapMarkerEvent(GEventArgs14 args)
		{
			if (args.Map != this._map)
			{
				return;
			}
			CommandStatus status = args.Status;
			if (status != CommandStatus.Begin)
			{
				if (status == CommandStatus.Failed)
				{
					this.RemoveMarkerView(args.MapMarker.X, args.MapMarker.Y);
				}
			}
			else
			{
				this.CreateMarkerView(args.MapMarker);
			}
			this.UpdateLegend();
		}

		// Token: 0x0600F280 RID: 62080 RVA: 0x005DBC14 File Offset: 0x005D9E14
		public void OnEditMapMarkerEvent(GEventArgs15 args)
		{
			if (args.Map != this._map)
			{
				return;
			}
			CommandStatus status = args.Status;
			if (status != CommandStatus.Begin)
			{
				if (status == CommandStatus.Failed)
				{
					this.DiscardEditMarkerView(args.X, args.Y);
				}
			}
			else
			{
				this.EditMarkerView(args.X, args.Y, args.MapMarker);
			}
			this.UpdateLegend();
		}

		// Token: 0x0600F281 RID: 62081 RVA: 0x005DBC74 File Offset: 0x005D9E74
		public void OnDeleteMapMarkerEvent(GEventArgs16 args)
		{
			if (args.Map != this._map)
			{
				return;
			}
			CommandStatus status = args.Status;
			if (status != CommandStatus.Begin)
			{
				if (status == CommandStatus.Failed)
				{
					MapMarker marker = this._map.GetMarker(args.X, args.Y);
					if (marker != null)
					{
						this.CreateMarkerView(marker);
					}
					else
					{
						Debug.LogError("Marker is null");
					}
				}
			}
			else
			{
				this.RemoveMarkerView(args.X, args.Y);
			}
			this.UpdateLegend();
		}

		// Token: 0x0600F282 RID: 62082 RVA: 0x005DBCE8 File Offset: 0x005D9EE8
		public void CreateMarkerView(MapMarker marker)
		{
			GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(this._markerPrefab, this._container, true);
			gameObject.transform.localScale = Vector3.one;
			gameObject.SetActive(this.IsMarkerTypeVisible(marker.Type));
			PocketMapMarker component = gameObject.GetComponent<PocketMapMarker>();
			component.Init(marker, this);
			this._markers.Add(component);
			RectTransform rectTransform = this._container.RectTransform();
			Vector2 size = rectTransform.rect.size;
			Vector2 pivot = rectTransform.pivot;
			Vector2 b = size * pivot;
			Vector2 vector = new Vector2((float)marker.X, (float)marker.Y);
			vector += b;
			component.RectTransform().anchoredPosition = vector;
		}

		// Token: 0x0600F283 RID: 62083 RVA: 0x005DBD98 File Offset: 0x005D9F98
		public void EditMarkerView(int x, int y, MapMarker marker)
		{
			PocketMapMarker markerView = this.GetMarkerView(x, y);
			if (markerView == null)
			{
				Debug.LogErrorFormat("cant find pocket map marker view at {0}x{1} (edit)", new object[]
				{
					x,
					y
				});
				return;
			}
			markerView.Init(marker, this);
		}

		// Token: 0x0600F284 RID: 62084 RVA: 0x005DBDE4 File Offset: 0x005D9FE4
		public void DiscardEditMarkerView(int x, int y)
		{
			MapMarker marker = this._map.GetMarker(x, y);
			if (marker == null)
			{
				Debug.LogErrorFormat("cant find pocket map marker at {0}x{1} (discard)", new object[]
				{
					x,
					y
				});
				return;
			}
			PocketMapMarker markerView = this.GetMarkerView(x, y);
			if (markerView == null)
			{
				Debug.LogErrorFormat("cant find pocket map marker view at {0}x{1} (discard)", new object[]
				{
					x,
					y
				});
				return;
			}
			markerView.Init(marker, this);
		}

		// Token: 0x0600F285 RID: 62085 RVA: 0x005DBE64 File Offset: 0x005DA064
		public void RemoveMarkerView(int x, int y)
		{
			IEnumerable<PocketMapMarker> markers = this._markers;
			Func<PocketMapMarker, bool> func_0;
			Func<PocketMapMarker, bool> predicate;
			if ((predicate = func_0) == null)
			{
				predicate = (func_0 = ((PocketMapMarker mapMarker) => mapMarker.Marker.X == x && mapMarker.Marker.Y == y));
			}
			using (IEnumerator<PocketMapMarker> enumerator = markers.Where(predicate).GetEnumerator())
			{
				if (enumerator.MoveNext())
				{
					PocketMapMarker pocketMapMarker = enumerator.Current;
					UnityEngine.Object.Destroy(pocketMapMarker.gameObject);
					this._markers.Remove(pocketMapMarker);
				}
			}
		}

		// Token: 0x0600F286 RID: 62086 RVA: 0x005DBEFC File Offset: 0x005DA0FC
		[CanBeNull]
		public PocketMapMarker GetMarkerView(int x, int y)
		{
			return this._markers.FirstOrDefault((PocketMapMarker mapMarker) => mapMarker.Marker.X == x && mapMarker.Marker.Y == y);
		}

		// Token: 0x0600F287 RID: 62087 RVA: 0x005DBF34 File Offset: 0x005DA134
		public void OnPointerClick([NotNull] PointerEventData eventData)
		{
			Vector2 point;
			RectTransformUtility.ScreenPointToLocalPointInRectangle(this._container, eventData.position, null, out point);
			if (this._container.rect.Contains(point) && this._map != null)
			{
				PointerEventData.InputButton button = eventData.button;
				if (button != PointerEventData.InputButton.Left)
				{
					if (button == PointerEventData.InputButton.Right)
					{
						this.ShowCreateContextMenu(eventData.position);
						return;
					}
				}
				else if (eventData.clickCount > 1)
				{
					this.MarkerCreate(eventData.position);
				}
				return;
			}
		}

		// Token: 0x0600F288 RID: 62088 RVA: 0x005DBFA8 File Offset: 0x005DA1A8
		public void ShowCreateContextMenu(Vector2 position)
		{
			ItemUiContext.Instance.ContextMenu.Show<EPocketMapContextInteractions>(position, new GClass3781(null, position, new Action<Vector2>(this.MarkerCreate), null, null), new Dictionary<EPocketMapContextInteractions, string>
			{
				{
					EPocketMapContextInteractions.MarkerCreate,
					"MarkerCreate".Localized(null)
				}
			}, new Dictionary<EPocketMapContextInteractions, Sprite>
			{
				{
					EPocketMapContextInteractions.MarkerCreate,
					this._spriteMap["create"]
				}
			});
		}

		// Token: 0x0600F289 RID: 62089 RVA: 0x005DC010 File Offset: 0x005DA210
		public void ShowEditContextMenu(Vector2 position, MapMarker marker)
		{
			ItemUiContext.Instance.ContextMenu.Show<EPocketMapContextInteractions>(position, new GClass3781(marker, position, null, new Action<MapMarker>(this.MarkerDelete), new Action<Vector2, MapMarker>(this.MarkerEdit)), new Dictionary<EPocketMapContextInteractions, string>
			{
				{
					EPocketMapContextInteractions.MarkerDelete,
					"MarkerDelete".Localized(null)
				},
				{
					EPocketMapContextInteractions.MarkerEdit,
					"MarkerEdit".Localized(null)
				}
			}, new Dictionary<EPocketMapContextInteractions, Sprite>
			{
				{
					EPocketMapContextInteractions.MarkerDelete,
					this._spriteMap["delete"]
				},
				{
					EPocketMapContextInteractions.MarkerEdit,
					this._spriteMap["edit"]
				}
			});
		}

		// Token: 0x0600F28A RID: 62090 RVA: 0x0021AF79 File Offset: 0x00219179
		public void HideMarkerWindow()
		{
			this._markerWindow.Hide();
		}

		// Token: 0x0600F28B RID: 62091 RVA: 0x005DC0AC File Offset: 0x005DA2AC
		public void MarkerCreate(Vector2 position)
		{
			if (this._map.Markers.Count + 1 >= this._map.MaxMarkersCount)
			{
				ItemUiContext.Instance.ShowMessageWindow("PocketMapMarkersLimitReached".Localized(null), delegate()
				{
				}, null, "Alert".Localized(null), 0f, false, TextAlignmentOptions.Center);
				return;
			}
			this._markerWindow.Show(position, delegate(MapMarkerType type, string note)
			{
				Singleton<GUISounds>.Instance.PlayUISound(EUISoundType.MenuMapTag);
				Vector2 vector;
				RectTransformUtility.ScreenPointToLocalPointInRectangle(this._container, position, null, out vector);
				MapMarker marker = new MapMarker(type, (int)vector.x, (int)vector.y, note);
				this._inventoryController.TryRunNetworkTransaction(this._map.CreateMarker(marker, true), null);
				this.HideMarkerWindow();
			}, new Action(this.HideMarkerWindow));
		}

		// Token: 0x0600F28C RID: 62092 RVA: 0x005DC164 File Offset: 0x005DA364
		public void MarkerEdit(Vector2 position, MapMarker marker)
		{
			this._markerWindow.Show(position, delegate(MapMarkerType type, string note)
			{
				MapMarker mapMarker = marker.Clone();
				mapMarker.Type = type;
				mapMarker.Note = note;
				this._inventoryController.TryRunNetworkTransaction(this._map.EditMarker(mapMarker, marker.X, marker.Y, true), null);
				this.HideMarkerWindow();
			}, new Action(this.HideMarkerWindow));
			this._markerWindow.FillWithData(marker);
		}

		// Token: 0x0600F28D RID: 62093 RVA: 0x0021AF86 File Offset: 0x00219186
		public void MarkerDelete(MapMarker marker)
		{
			this._inventoryController.TryRunNetworkTransaction(this._map.DeleteMarker(marker.X, marker.Y, true), null);
		}

		// Token: 0x0600F28E RID: 62094 RVA: 0x005DC1BC File Offset: 0x005DA3BC
		public int GetMarkersCount(MapMarkerType type)
		{
			return this._map.Markers.Count((MapMarker marker) => marker.Type == type);
		}

		// Token: 0x0600F28F RID: 62095 RVA: 0x005DC1F4 File Offset: 0x005DA3F4
		public void UpdateLegend()
		{
			foreach (PocketMapMarkerManager.ToggleData toggleData in this._toggles)
			{
				int markersCount = this.GetMarkersCount(toggleData.Type);
				toggleData.Label.text = string.Format("{0} ({1})", ("MapMarkerType_" + toggleData.Type.ToString()).Localized(null), markersCount);
			}
			this._markersCounter.text = string.Format("{0}/{1}", this._map.Markers.Count, this._map.MaxMarkersCount);
		}

		// Token: 0x0600F290 RID: 62096 RVA: 0x005DC2A0 File Offset: 0x005DA4A0
		public bool IsMarkerTypeVisible(MapMarkerType type)
		{
			return (from toggleData in this._toggles
			where toggleData.Type == type
			select toggleData.Toggle.isOn).FirstOrDefault<bool>();
		}

		// Token: 0x0600F291 RID: 62097 RVA: 0x005DC2FC File Offset: 0x005DA4FC
		public void SetMarkersVisible(MapMarkerType type, bool value)
		{
			foreach (PocketMapMarker pocketMapMarker in this._markers)
			{
				if (pocketMapMarker.Marker.Type == type)
				{
					pocketMapMarker.gameObject.SetActive(value);
				}
			}
		}

		// Token: 0x0400B948 RID: 47432
		[SerializeField]
		private GameObject _markerPrefab;

		// Token: 0x0400B949 RID: 47433
		[SerializeField]
		private RectTransform _container;

		// Token: 0x0400B94A RID: 47434
		[SerializeField]
		private SpriteMap _spriteMap;

		// Token: 0x0400B94B RID: 47435
		[SerializeField]
		private PocketMapMarkerManager.ToggleData[] _toggles;

		// Token: 0x0400B94C RID: 47436
		[SerializeField]
		private TMP_Text _markersCounter;

		// Token: 0x0400B94D RID: 47437
		[SerializeField]
		private CustomToggle _legendButton;

		// Token: 0x0400B94E RID: 47438
		[SerializeField]
		private GameObject _legend;

		// Token: 0x0400B94F RID: 47439
		private MapComponent _map;

		// Token: 0x0400B950 RID: 47440
		private IItemOwner _mapOwner;

		// Token: 0x0400B951 RID: 47441
		private InventoryController _inventoryController;

		// Token: 0x0400B952 RID: 47442
		private MapMarkerWindow _markerWindow;

		// Token: 0x0400B954 RID: 47444
		private readonly List<PocketMapMarker> _markers = new List<PocketMapMarker>();

		// Token: 0x020035B2 RID: 13746
		[Serializable]
		public class ToggleData
		{
			// Token: 0x04011AD1 RID: 72401
			public MapMarkerType Type;

			// Token: 0x04011AD2 RID: 72402
			public Toggle Toggle;

			// Token: 0x04011AD3 RID: 72403
			public TMP_Text Label;
		}

		// Token: 0x020035B3 RID: 13747
		[CompilerGenerated]
		[Serializable]
		public class Class3042
		{
			// Token: 0x06014F61 RID: 85857 RVA: 0x0025BA29 File Offset: 0x00259C29
			public void <MarkerCreate>b__32_0()
			{
			}

			// Token: 0x06014F62 RID: 85858 RVA: 0x0025BA2B File Offset: 0x00259C2B
			public bool <IsMarkerTypeVisible>b__37_1(PocketMapMarkerManager.ToggleData toggleData)
			{
				return toggleData.Toggle.isOn;
			}

			// Token: 0x04011AD4 RID: 72404
			public static readonly PocketMapMarkerManager.Class3042 class3042_0 = new PocketMapMarkerManager.Class3042();

			// Token: 0x04011AD5 RID: 72405
			public static Action action_0;

			// Token: 0x04011AD6 RID: 72406
			public static Func<PocketMapMarkerManager.ToggleData, bool> func_0;
		}

		// Token: 0x020035B4 RID: 13748
		[CompilerGenerated]
		public class Class3043
		{
			// Token: 0x06014F64 RID: 85860 RVA: 0x0025BA40 File Offset: 0x00259C40
			public void <Awake>b__1(bool value)
			{
				this.pocketMapMarkerManager_0.SetMarkersVisible(this.toggleDataSave.Type, value);
			}

			// Token: 0x04011AD7 RID: 72407
			public PocketMapMarkerManager.ToggleData toggleDataSave;

			// Token: 0x04011AD8 RID: 72408
			public PocketMapMarkerManager pocketMapMarkerManager_0;
		}

		// Token: 0x020035B5 RID: 13749
		[CompilerGenerated]
		public class Class3044
		{
			// Token: 0x06014F66 RID: 85862 RVA: 0x0025BA61 File Offset: 0x00259C61
			public bool <RemoveMarkerView>b__0(PocketMapMarker mapMarker)
			{
				return mapMarker.Marker.X == this.x && mapMarker.Marker.Y == this.y;
			}

			// Token: 0x04011AD9 RID: 72409
			public int x;

			// Token: 0x04011ADA RID: 72410
			public int y;

			// Token: 0x04011ADB RID: 72411
			public Func<PocketMapMarker, bool> func_0;
		}

		// Token: 0x020035B6 RID: 13750
		[CompilerGenerated]
		public class Class3045
		{
			// Token: 0x06014F68 RID: 85864 RVA: 0x0025BA93 File Offset: 0x00259C93
			public bool <GetMarkerView>b__0(PocketMapMarker mapMarker)
			{
				return mapMarker.Marker.X == this.x && mapMarker.Marker.Y == this.y;
			}

			// Token: 0x04011ADC RID: 72412
			public int x;

			// Token: 0x04011ADD RID: 72413
			public int y;
		}

		// Token: 0x020035B7 RID: 13751
		[CompilerGenerated]
		public class Class3046
		{
			// Token: 0x06014F6A RID: 85866 RVA: 0x00703E6C File Offset: 0x0070206C
			public void <MarkerCreate>b__1(MapMarkerType type, string note)
			{
				Singleton<GUISounds>.Instance.PlayUISound(EUISoundType.MenuMapTag);
				Vector2 vector;
				RectTransformUtility.ScreenPointToLocalPointInRectangle(this.pocketMapMarkerManager_0._container, this.position, null, out vector);
				MapMarker marker = new MapMarker(type, (int)vector.x, (int)vector.y, note);
				this.pocketMapMarkerManager_0._inventoryController.TryRunNetworkTransaction(this.pocketMapMarkerManager_0._map.CreateMarker(marker, true), null);
				this.pocketMapMarkerManager_0.HideMarkerWindow();
			}

			// Token: 0x04011ADE RID: 72414
			public PocketMapMarkerManager pocketMapMarkerManager_0;

			// Token: 0x04011ADF RID: 72415
			public Vector2 position;
		}

		// Token: 0x020035B8 RID: 13752
		[CompilerGenerated]
		public class Class3047
		{
			// Token: 0x06014F6C RID: 85868 RVA: 0x00703EEC File Offset: 0x007020EC
			public void <MarkerEdit>b__0(MapMarkerType type, string note)
			{
				MapMarker mapMarker = this.marker.Clone();
				mapMarker.Type = type;
				mapMarker.Note = note;
				this.pocketMapMarkerManager_0._inventoryController.TryRunNetworkTransaction(this.pocketMapMarkerManager_0._map.EditMarker(mapMarker, this.marker.X, this.marker.Y, true), null);
				this.pocketMapMarkerManager_0.HideMarkerWindow();
			}

			// Token: 0x04011AE0 RID: 72416
			public MapMarker marker;

			// Token: 0x04011AE1 RID: 72417
			public PocketMapMarkerManager pocketMapMarkerManager_0;
		}

		// Token: 0x020035B9 RID: 13753
		[CompilerGenerated]
		public class Class3048
		{
			// Token: 0x06014F6E RID: 85870 RVA: 0x0025BAD5 File Offset: 0x00259CD5
			public bool <GetMarkersCount>b__0(MapMarker marker)
			{
				return marker.Type == this.type;
			}

			// Token: 0x04011AE2 RID: 72418
			public MapMarkerType type;
		}

		// Token: 0x020035BA RID: 13754
		[CompilerGenerated]
		public class Class3049
		{
			// Token: 0x06014F70 RID: 85872 RVA: 0x0025BAED File Offset: 0x00259CED
			public bool <IsMarkerTypeVisible>b__0(PocketMapMarkerManager.ToggleData toggleData)
			{
				return toggleData.Type == this.type;
			}

			// Token: 0x04011AE3 RID: 72419
			public MapMarkerType type;
		}
	}
}
