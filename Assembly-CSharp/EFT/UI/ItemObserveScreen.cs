using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using Comfort.Common;
using Diz.LanguageExtensions;
using EFT.AssetsManager;
using EFT.Communications;
using EFT.InputSystem;
using EFT.InventoryLogic;
using EFT.UI.Screens;
using EFT.UI.WeaponModding;
using JetBrains.Annotations;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace EFT.UI
{
	// Token: 0x02001E5F RID: 7775
	public abstract class ItemObserveScreen<TScreenController, TScreen> : EftScreen<TScreenController, TScreen>, GInterface481, GClass3456.GInterface437, GClass3455.ISelectionContext where TScreenController : CurrentScreenSingletonClass.GClass3861<TScreenController, TScreen> where TScreen : EftScreen<TScreenController, TScreen>
	{
		// Token: 0x140003E5 RID: 997
		// (add) Token: 0x0600EFA3 RID: 61347 RVA: 0x005D043C File Offset: 0x005CE63C
		// (remove) Token: 0x0600EFA4 RID: 61348 RVA: 0x005D0474 File Offset: 0x005CE674
		public event Action<Item, bool> OnItemSelected
		{
			[CompilerGenerated]
			add
			{
				Action<Item, bool> action = this.action_0;
				Action<Item, bool> action2;
				do
				{
					action2 = action;
					Action<Item, bool> value2 = (Action<Item, bool>)Delegate.Combine(action2, value);
					action = Interlocked.CompareExchange<Action<Item, bool>>(ref this.action_0, value2, action2);
				}
				while (action != action2);
			}
			[CompilerGenerated]
			remove
			{
				Action<Item, bool> action = this.action_0;
				Action<Item, bool> action2;
				do
				{
					action2 = action;
					Action<Item, bool> value2 = (Action<Item, bool>)Delegate.Remove(action2, value);
					action = Interlocked.CompareExchange<Action<Item, bool>>(ref this.action_0, value2, action2);
				}
				while (action != action2);
			}
		}

		// Token: 0x170028DC RID: 10460
		// (get) Token: 0x0600EFA5 RID: 61349 RVA: 0x00218A6C File Offset: 0x00216C6C
		// (set) Token: 0x0600EFA6 RID: 61350 RVA: 0x00218A74 File Offset: 0x00216C74
		public InventoryController InventoryController { get; set; }

		// Token: 0x0600EFA7 RID: 61351 RVA: 0x005D04AC File Offset: 0x005CE6AC
		public virtual void Awake()
		{
			this.moddingScreenSlotView_0 = CacheResourcesPopAbstractClass.Pop<ModdingScreenSlotView>("Prefabs/UGUI/modding_screen_slot");
			this._backButton.OnClick.AddListener(new UnityAction(this.method_11));
			DragTrigger orAddComponent = this._viewporter.GetOrAddComponent<DragTrigger>();
			this._itemUiContext = ItemUiContext.Instance;
			orAddComponent.onBeginDrag += this.method_12;
			orAddComponent.onEndDrag += this.method_13;
			Toggle[] modClassToggles = this.ModClassToggles;
			for (int i = 0; i < modClassToggles.Length; i++)
			{
				modClassToggles[i].onValueChanged.AddListener(new UnityAction<bool>(this.method_14));
			}
		}

		// Token: 0x0600EFA8 RID: 61352
		public abstract GClass3467 CreateBuildManipulation();

		// Token: 0x0600EFA9 RID: 61353 RVA: 0x005D054C File Offset: 0x005CE74C
		public void Show([CanBeNull] Item item, InventoryController inventoryController)
		{
			this.InventoryController = inventoryController;
			this.light_0 = GClass870.FindUnityObjectsOfType<Light>().Except(base.GetComponentsInChildren<Light>(true)).Where(new Func<Light, bool>(ItemObserveScreen<TScreenController, TScreen>.Class2973.class2973_0.method_0)).ToArray<Light>();
			Light[] array = this.light_0;
			for (int i = 0; i < array.Length; i++)
			{
				array[i].enabled = false;
			}
			this.UI.AddDisposable<CharacteristicsPanel>(this._characteristics);
			this.gclass3456_0 = new GClass3456(this).CreateModdingChild(item);
			this.UI.AddDisposable<GClass3456>(this.gclass3456_0);
			this.UI.AddDisposable<DropDownMenu>(this._menu);
			this.UpdateManipulation(this.CreateBuildManipulation());
			Singleton<GUISounds>.Instance.PlayUISound(EUISoundType.MenuModdingOpen);
			this.ShowGameObject(false);
		}

		// Token: 0x0600EFAA RID: 61354 RVA: 0x00218A7D File Offset: 0x00216C7D
		public void UpdateManipulation(GClass3467 manipulation)
		{
			this.gclass3467_0 = manipulation;
		}

		// Token: 0x0600EFAB RID: 61355 RVA: 0x00218A86 File Offset: 0x00216C86
		public EEditBuildItemAvailability GetItemAvailability(Item item)
		{
			return this.gclass3467_0.GetItemAvailability(item);
		}

		// Token: 0x0600EFAC RID: 61356 RVA: 0x005D0628 File Offset: 0x005CE828
		public bool IsActive(ItemContextAbstractClass context, out string tooltip)
		{
			tooltip = string.Empty;
			Slot slot = ((GClass3456)context).Slot;
			if (slot == null)
			{
				return true;
			}
			Error error;
			bool result = this.gclass3467_0.SelectCheck(context.Item, slot, out error);
			InventoryError inventoryError = error as InventoryError;
			tooltip = ((inventoryError != null) ? inventoryError.GetLocalizedDescription() : ((error != null) ? error.ToString().Localized(null) : null));
			return result;
		}

		// Token: 0x0600EFAD RID: 61357 RVA: 0x00218A94 File Offset: 0x00216C94
		public bool IsSelected(Item item)
		{
			return false;
		}

		// Token: 0x0600EFAE RID: 61358 RVA: 0x005D0688 File Offset: 0x005CE888
		public void ToggleSelection(GClass3455 context)
		{
			Slot slot = ((GClass3456)context).Slot;
			Error error;
			if (this.gclass3467_0.Select(context.Item, slot, out error))
			{
				if (this._menu.Open)
				{
					this._menu.Close();
				}
				this.WeaponUpdate();
				return;
			}
			InventoryError inventoryError = error as InventoryError;
			NotificationManagerClass.DisplaySingletonWarningNotification((inventoryError != null) ? inventoryError.GetLocalizedDescription() : error.ToString().Localized(null), ENotificationDurationType.Default);
		}

		// Token: 0x0600EFAF RID: 61359 RVA: 0x00218A97 File Offset: 0x00216C97
		public void Highlight(GClass3456 context, bool selected)
		{
			if (((context != null) ? context.Slot : null) == null)
			{
				return;
			}
			if (!selected)
			{
				this.method_3(context.Slot);
				return;
			}
			this.method_4(context.Slot, context.Item);
		}

		// Token: 0x0600EFB0 RID: 61360 RVA: 0x00218ACA File Offset: 0x00216CCA
		public IEnumerable<Item> GetAllItems(Slot slot)
		{
			return this.gclass3467_0.GetItemCollections(slot);
		}

		// Token: 0x0600EFB1 RID: 61361 RVA: 0x005D06FC File Offset: 0x005CE8FC
		public virtual void UpdateItem([CanBeNull] Item newItem)
		{
			this.Item = newItem;
			this.item_0 = ((newItem != null) ? newItem.CloneItem(null) : null);
			this.RefreshWeapon();
			this.method_8();
			this._characteristics.Show(this.Item, this.item_0);
			this._weaponPreview.ResetRotator(-1f);
			this.CheckForVitalParts();
		}

		// Token: 0x0600EFB2 RID: 61362 RVA: 0x00218AD8 File Offset: 0x00216CD8
		public Vector3 ScreenToWorldPoint(Vector3 position)
		{
			return this.LineCamera.ScreenToWorldPoint(position);
		}

		// Token: 0x0600EFB3 RID: 61363 RVA: 0x00218AE6 File Offset: 0x00216CE6
		public void method_3(Slot slot)
		{
			this._characteristics.ResetCompare(slot);
		}

		// Token: 0x0600EFB4 RID: 61364 RVA: 0x00218AF4 File Offset: 0x00216CF4
		public void method_4(Slot slot, Item item)
		{
			this._characteristics.OnCompareRequired(item, slot);
		}

		// Token: 0x0600EFB5 RID: 61365 RVA: 0x00218B03 File Offset: 0x00216D03
		public virtual void WeaponUpdate()
		{
			Item item = this.Item;
			if (item != null)
			{
				item.UpdateAttributes();
			}
			this.method_8();
			this._characteristics.Show(this.Item, this.item_0);
			this.RefreshWeapon();
		}

		// Token: 0x0600EFB6 RID: 61366 RVA: 0x00218B39 File Offset: 0x00216D39
		public virtual void CheckForVitalParts()
		{
		}

		// Token: 0x0600EFB7 RID: 61367 RVA: 0x005D075C File Offset: 0x005CE95C
		public void RefreshWeapon()
		{
			ItemObserveScreen<TScreenController, TScreen>.Class2974 @class = new ItemObserveScreen<TScreenController, TScreen>.Class2974();
			@class.itemObserveScreen_0 = this;
			this.method_7();
			@class.compoundItem = (this.Item as CompoundItem);
			if (@class.compoundItem != null)
			{
				this.method_5(@class.compoundItem);
			}
			if (this.Item == null)
			{
				this.RefreshingWeapon = false;
				this._loader.SetActive(this.RefreshingWeapon);
			}
			Vector3 value = new Vector3(0f, -90f, 0f);
			bool setAsClosest;
			if (setAsClosest = (this.Item is ArmorItemClass || this.Item is VestItemClass))
			{
				value = new Vector3(-90f, 180f, 0f);
			}
			this._weaponPreview.SetupItemPreview(this.Item, new Action(@class.method_0), new Action(@class.method_1), new Callback(@class.method_2), setAsClosest, new Vector3?(value), true);
			if (this.Item != null)
			{
				this.highLightMesh_0 = this._weaponPreview.WeaponPreviewCamera.GetComponent<HighLightMesh>();
				return;
			}
			this.HideModHighlight(false);
			this.highLightMesh_0 = null;
		}

		// Token: 0x0600EFB8 RID: 61368 RVA: 0x005D087C File Offset: 0x005CEA7C
		public void Update()
		{
			if (Input.GetKey(KeyCode.RightArrow))
			{
				this._weaponPreview.Rotate(GClass667.WeaponRotationSpeed, 0f, -30f, 30f);
				this.UpdatePositions();
			}
			else if (Input.GetKey(KeyCode.LeftArrow))
			{
				this._weaponPreview.Rotate(-GClass667.WeaponRotationSpeed, 0f, -30f, 30f);
				this.UpdatePositions();
			}
			if (this.bool_2)
			{
				return;
			}
			if (this._viewporter.TargetCamera == null)
			{
				return;
			}
			RaycastHit raycastHit;
			if (!this.bool_1 && Physics.Raycast(this._viewporter.TargetCamera.ScreenPointToRay(Input.mousePosition.ClampMousePositionToScreenRect()), out raycastHit, (float)LayerMaskClass.WeaponPreview))
			{
				Transform transform = raycastHit.collider.transform;
				ModdingScreenSlotView moddingScreenSlotView;
				if (this.ModIcons.TryGetValue(transform, out moddingScreenSlotView))
				{
					this.HighlightMod(transform, moddingScreenSlotView.Color, false);
					return;
				}
			}
			else
			{
				this.HideModHighlight(false);
			}
		}

		// Token: 0x0600EFB9 RID: 61369 RVA: 0x00218B3B File Offset: 0x00216D3B
		public void method_5(CompoundItem weapon)
		{
			this.slot_0 = weapon.AllSlots.Where(new Func<Slot, bool>(ItemObserveScreen<TScreenController, TScreen>.Class2973.class2973_0.method_1)).ToArray<Slot>();
		}

		// Token: 0x0600EFBA RID: 61370 RVA: 0x005D0970 File Offset: 0x005CEB70
		public void method_6(CompoundItem weapon)
		{
			GClass768 containerCollectionView = this._weaponPreview.Rotator.GetComponentInChildren<AssetPoolObject>().ContainerCollectionView;
			foreach (Slot slot in this.slot_0)
			{
				Transform boneForSlot = containerCollectionView.GetBoneForSlot(slot);
				if (boneForSlot != null)
				{
					ModdingScreenSlotView moddingScreenSlotView = UnityEngine.Object.Instantiate<ModdingScreenSlotView>(this.moddingScreenSlotView_0);
					RectTransform rectTransform = (RectTransform)moddingScreenSlotView.transform;
					rectTransform.SetParent(this._slotsContainer, false);
					rectTransform.localScale = Vector3.one;
					rectTransform.localPosition = Vector3.zero;
					rectTransform.sizeDelta = Vector3.zero;
					moddingScreenSlotView.Show(this.gclass3456_0, this, slot, weapon, this._menu, boneForSlot, this.InventoryController, this._itemUiContext);
					this.ModIcons[boneForSlot] = moddingScreenSlotView;
				}
				else
				{
					Debug.LogWarning("Bone " + slot.ID + " not found");
				}
			}
		}

		// Token: 0x0600EFBB RID: 61371 RVA: 0x005D0A64 File Offset: 0x005CEC64
		public void method_7()
		{
			foreach (ModdingScreenSlotView moddingScreenSlotView in this.ModIcons.Values)
			{
				moddingScreenSlotView.Close();
				UnityEngine.Object.DestroyImmediate(moddingScreenSlotView.gameObject);
			}
			this.ModIcons.Clear();
			if (this._menu.Open)
			{
				this._menu.Close();
			}
		}

		// Token: 0x0600EFBC RID: 61372 RVA: 0x005D0AE8 File Offset: 0x005CECE8
		public virtual void ToggleChangedHandler()
		{
			this.VisibleModClasses = ((this.ModClassToggles[0].isOn ? EModClass.Master : EModClass.None) | (this.ModClassToggles[1].isOn ? EModClass.Functional : EModClass.None) | (this.ModClassToggles[2].isOn ? EModClass.Gear : EModClass.None));
			foreach (ModdingScreenSlotView moddingScreenSlotView in this.ModIcons.Values)
			{
				moddingScreenSlotView.CheckVisibility(this.VisibleModClasses);
			}
		}

		// Token: 0x0600EFBD RID: 61373 RVA: 0x00218B72 File Offset: 0x00216D72
		public void HighlightMod(Transform modTransform, Color color, bool overriding = false)
		{
			if (overriding)
			{
				this.bool_2 = true;
			}
			this.highLightMesh_0.Target = modTransform;
			this.highLightMesh_0.enabled = true;
			this.highLightMesh_0.Color = color;
		}

		// Token: 0x0600EFBE RID: 61374 RVA: 0x00218BA2 File Offset: 0x00216DA2
		public void HideModHighlight(bool overriding = false)
		{
			if (overriding)
			{
				this.bool_2 = false;
			}
			if (this.highLightMesh_0 == null)
			{
				return;
			}
			this.highLightMesh_0.Target = null;
			this.highLightMesh_0.enabled = false;
		}

		// Token: 0x0600EFBF RID: 61375 RVA: 0x00218BD5 File Offset: 0x00216DD5
		public void method_8()
		{
			if (this.Item == null)
			{
				this._weaponName.text = "NO BUILD SELECTED".Localized(null);
				return;
			}
			this._weaponName.text = this.Item.Name.Localized(null);
		}

		// Token: 0x0600EFC0 RID: 61376 RVA: 0x005D0B88 File Offset: 0x005CED88
		public void UpdatePositions()
		{
			this.vector2_0 = ((RectTransform)this._viewporter.transform).rect.size * 0.5f;
			Rect rect = this._ellipseRect.rect;
			float num = rect.width * 0.5f;
			float num2 = rect.height * 0.5f;
			if (this.ModIcons.Count <= 0)
			{
				return;
			}
			List<KeyValuePair<float, ModdingScreenSlotView>> list = new List<KeyValuePair<float, ModdingScreenSlotView>>(this.ModIcons.Count);
			foreach (KeyValuePair<Transform, ModdingScreenSlotView> keyValuePair in this.ModIcons)
			{
				Transform transform;
				ModdingScreenSlotView moddingScreenSlotView;
				keyValuePair.Deconstruct(out transform, out moddingScreenSlotView);
				Transform transform2 = transform;
				ModdingScreenSlotView moddingScreenSlotView2 = moddingScreenSlotView;
				if (moddingScreenSlotView2.gameObject.activeSelf)
				{
					Vector2 vector = this._viewporter.WorldToLocalScreenPosition(transform2.position);
					moddingScreenSlotView2.SetBoneScreenPosition(vector);
					float angle = ItemObserveScreen<TScreenController, TScreen>.smethod_1((GClass842.True ? ItemObserveScreen<TScreenController, TScreen>.smethod_0(new Vector2[]
					{
						vector
					}, this.vector2_0, num, num2) : ItemObserveScreen<TScreenController, TScreen>.smethod_3(new Vector2[]
					{
						vector
					}, this.vector2_0, num, num2))[0], this.vector2_0, num, num2);
					float key = this.method_9(angle, num, num2);
					list.Add(new KeyValuePair<float, ModdingScreenSlotView>(key, moddingScreenSlotView2));
				}
			}
			if (list.Count == 0)
			{
				return;
			}
			list.Sort(new Comparison<KeyValuePair<float, ModdingScreenSlotView>>(ItemObserveScreen<TScreenController, TScreen>.Class2973.class2973_0.method_2));
			float length = this.gclass690_0.GetLength((double)num2, (double)num);
			GClass951.SpaceOut<ModdingScreenSlotView>(list, 110f, length);
			foreach (KeyValuePair<float, ModdingScreenSlotView> keyValuePair2 in list)
			{
				keyValuePair2.Value.SetSlotScreenPosition(ItemObserveScreen<TScreenController, TScreen>.smethod_2(this.method_10(keyValuePair2.Key, num, num2), this.vector2_0, num, num2));
			}
		}

		// Token: 0x0600EFC1 RID: 61377 RVA: 0x005D0DB4 File Offset: 0x005CEFB4
		public static Vector2[] smethod_0(Vector2[] points, Vector2 center, float a, float b)
		{
			if (a <= 0f || b <= 0f)
			{
				throw new ArgumentException("Axes of the ellipse must be positive");
			}
			if (a < b)
			{
				throw new ArgumentException("Major axis of the ellipse cannot be smaller than its minor axis");
			}
			int num = points.Length;
			Vector2[] array = new Vector2[num];
			float num2 = a * a;
			float num3 = b * b;
			float num4 = a * b;
			for (int i = 0; i < num; i++)
			{
				float f = Mathf.Atan2(points[i].y - center.y, points[i].x - center.x);
				float num5 = Mathf.Sin(f);
				float num6 = Mathf.Cos(f);
				float num7 = 1f / Mathf.Sqrt(num3 * num6 * num6 + num2 * num5 * num5) * num4;
				array[i].x = num7 * num6;
				array[i].y = num7 * num5;
			}
			for (int j = 0; j < array.Length; j++)
			{
				array[j] += center;
			}
			return array;
		}

		// Token: 0x0600EFC2 RID: 61378 RVA: 0x005D0ECC File Offset: 0x005CF0CC
		public static float smethod_1(Vector2 point, Vector2 center, float a, float b)
		{
			Vector2 vector = point - center;
			return Mathf.Atan2(vector.y * a, vector.x * b);
		}

		// Token: 0x0600EFC3 RID: 61379 RVA: 0x00218C12 File Offset: 0x00216E12
		public static Vector2 smethod_2(float angle, Vector2 center, float a, float b)
		{
			return new Vector2(Mathf.Cos(angle) * a, Mathf.Sin(angle) * b) + center;
		}

		// Token: 0x0600EFC4 RID: 61380 RVA: 0x00218C2F File Offset: 0x00216E2F
		public float method_9(float angle, float a, float b)
		{
			return this.gclass690_0.LengthFromAngle((double)b, (double)a, angle * 57.29578f);
		}

		// Token: 0x0600EFC5 RID: 61381 RVA: 0x00218C47 File Offset: 0x00216E47
		public float method_10(float pos, float a, float b)
		{
			return this.gclass690_0.AngleFromLength(b, a, pos) * 0.017453292f;
		}

		// Token: 0x0600EFC6 RID: 61382 RVA: 0x005D0EF8 File Offset: 0x005CF0F8
		public static Vector2[] smethod_3(Vector2[] points, Vector2 center, float a, float b)
		{
			ItemObserveScreen<TScreenController, TScreen>.Class2975 @class = new ItemObserveScreen<TScreenController, TScreen>.Class2975();
			@class.center = center;
			if (a <= 0f || b <= 0f)
			{
				throw new ArgumentException("Axes of the ellipse must be positive");
			}
			if (a < b)
			{
				throw new ArgumentException("Major axis of the ellipse cannot be smaller than its minor axis");
			}
			int num = points.Length;
			Vector2[] array = new Vector2[num];
			float num2 = a * a;
			float num3 = b * b;
			float num4 = (a - b) * (a + b);
			float num5 = 1f / num4;
			Vector2[] array2 = points.Select(new Func<Vector2, Vector2>(@class.method_0)).ToArray<Vector2>();
			for (int i = 0; i < num; i++)
			{
				float num6 = Mathf.Abs(array2[i].x);
				float num7 = Mathf.Abs(array2[i].y);
				float num8 = Mathf.Max(a * num6 - num4, b * num7);
				if (num8 <= 0f && num4 <= 0f)
				{
					array[i].x = 0f;
					array[i].y = b;
				}
				else if (num8 <= 0f)
				{
					array[i].x = num2 * array2[i].x * num5;
					float num9 = a * num6 * num5;
					float num10 = 1f - num9 * num9;
					array[i].y = ((num10 > 0f) ? (b * Mathf.Sqrt(num10)) : 0f);
				}
				else
				{
					for (int j = 1; j < 100; j++)
					{
						float num11 = 1f / num8;
						float num12 = 1f / (num8 + num4);
						float num13 = a * num6 * num12;
						num13 *= num13;
						float num14 = b * num7 * num11;
						num14 *= num14;
						float num15 = num13 + num14 - 1f;
						if (num15 <= 0f)
						{
							break;
						}
						float num16 = -2f * (num13 * num12 + num14 * num11);
						float num17 = num15 / num16;
						if (Math.Abs(num8 - (num8 - num17)) < Mathf.Epsilon)
						{
							break;
						}
						num8 -= num17;
					}
					float num18 = num2 * num6 / (num8 + num4);
					float num19 = num18 / a;
					float num20 = 1f - num19 * num19;
					float num21 = (num20 > 0f) ? (b * Mathf.Sqrt(num20)) : 0f;
					float num22 = num3 * num7 / num8;
					float num23 = num22 / b;
					float num24 = 1f - num23 * num23;
					float num25 = (num24 > 0f) ? (a * Mathf.Sqrt(num24)) : 0f;
					float num26 = (num18 - num6) * (num18 - num6) + (num21 - num7) * (num21 - num7);
					float num27 = (num25 - num6) * (num25 - num6) + (num22 - num7) * (num22 - num7);
					if (num26 < num27)
					{
						array[i].x = num18;
						array[i].y = num21;
					}
					else
					{
						array[i].x = num25;
						array[i].y = num22;
					}
					if (array2[i].x < 0f)
					{
						array[i].x = -array[i].x;
					}
					if (array2[i].y < 0f)
					{
						array[i].y = -array[i].y;
					}
				}
			}
			for (int k = 0; k < array.Length; k++)
			{
				array[k] += @class.center;
			}
			return array;
		}

		// Token: 0x0600EFC7 RID: 61383 RVA: 0x00218C5D File Offset: 0x00216E5D
		public override InputNode.ETranslateResult TranslateCommand(ECommand command)
		{
			if (!command.IsCommand(ECommand.Escape))
			{
				return InputNode.GetDefaultBlockResult(command);
			}
			return InputNode.ETranslateResult.BlockAll;
		}

		// Token: 0x0600EFC8 RID: 61384 RVA: 0x00218C71 File Offset: 0x00216E71
		public override void TranslateAxes(ref float[] axes)
		{
			if (!this.bool_1)
			{
				return;
			}
			this._weaponPreview.Rotate(axes[2] * 2f, -axes[3] * 2f, -30f, 30f);
			this.UpdatePositions();
		}

		// Token: 0x0600EFC9 RID: 61385 RVA: 0x00218CAC File Offset: 0x00216EAC
		public override ECursorResult ShouldLockCursor()
		{
			if (!this.bool_1)
			{
				return ECursorResult.ShowCursor;
			}
			return ECursorResult.LockCursor;
		}

		// Token: 0x0600EFCA RID: 61386 RVA: 0x005D1288 File Offset: 0x005CF488
		public override void Close()
		{
			Singleton<GUISounds>.Instance.PlayUISound(EUISoundType.MenuModdingClose);
			this.Item = null;
			if (this.highLightMesh_0 != null)
			{
				this.highLightMesh_0.Target = null;
				this.highLightMesh_0 = null;
			}
			foreach (Light light in this.light_0.Where(new Func<Light, bool>(ItemObserveScreen<TScreenController, TScreen>.Class2973.class2973_0.method_3)))
			{
				light.enabled = true;
			}
			this.bool_1 = false;
			this.method_7();
			base.Close();
		}

		// Token: 0x0600EFCB RID: 61387 RVA: 0x00218CB9 File Offset: 0x00216EB9
		public ItemObserveScreen()
		{
		}

		// Token: 0x0600EFCC RID: 61388 RVA: 0x00218CD7 File Offset: 0x00216ED7
		[CompilerGenerated]
		public void method_11()
		{
			this.ScreenController.CloseScreen();
		}

		// Token: 0x0600EFCD RID: 61389 RVA: 0x00218CE9 File Offset: 0x00216EE9
		[CompilerGenerated]
		public void method_12(PointerEventData pointerData)
		{
			this.bool_1 = true;
		}

		// Token: 0x0600EFCE RID: 61390 RVA: 0x00218CF2 File Offset: 0x00216EF2
		[CompilerGenerated]
		public void method_13(PointerEventData pointerData)
		{
			this.bool_1 = false;
		}

		// Token: 0x0600EFCF RID: 61391 RVA: 0x00218CFB File Offset: 0x00216EFB
		[CompilerGenerated]
		public void method_14(bool x)
		{
			this.ToggleChangedHandler();
			this.UpdatePositions();
		}

		// Token: 0x0400B68E RID: 46734
		private const string string_0 = "NO BUILD SELECTED";

		// Token: 0x0400B68F RID: 46735
		[SerializeField]
		private TextMeshProUGUI _weaponName;

		// Token: 0x0400B690 RID: 46736
		[SerializeField]
		private DropDownMenu _menu;

		// Token: 0x0400B691 RID: 46737
		[SerializeField]
		private DefaultUIButton _backButton;

		// Token: 0x0400B692 RID: 46738
		[SerializeField]
		private CameraViewporter _viewporter;

		// Token: 0x0400B693 RID: 46739
		[SerializeField]
		private RectTransform _slotsContainer;

		// Token: 0x0400B694 RID: 46740
		[SerializeField]
		private WeaponPreview _weaponPreview;

		// Token: 0x0400B695 RID: 46741
		[SerializeField]
		private CharacteristicsPanel _characteristics;

		// Token: 0x0400B696 RID: 46742
		[SerializeField]
		protected Toggle[] ModClassToggles;

		// Token: 0x0400B697 RID: 46743
		[SerializeField]
		private RectTransform _ellipseRect;

		// Token: 0x0400B698 RID: 46744
		[SerializeField]
		private GameObject _loader;

		// Token: 0x0400B699 RID: 46745
		[CompilerGenerated]
		private Action<Item, bool> action_0;

		// Token: 0x0400B69A RID: 46746
		public Camera LineCamera;

		// Token: 0x0400B69B RID: 46747
		[CanBeNull]
		protected Item Item;

		// Token: 0x0400B69C RID: 46748
		private Item item_0;

		// Token: 0x0400B69D RID: 46749
		protected readonly Dictionary<Transform, ModdingScreenSlotView> ModIcons = new Dictionary<Transform, ModdingScreenSlotView>();

		// Token: 0x0400B69E RID: 46750
		protected EModClass VisibleModClasses;

		// Token: 0x0400B69F RID: 46751
		protected bool RefreshingWeapon;

		// Token: 0x0400B6A0 RID: 46752
		protected ItemUiContext _itemUiContext;

		// Token: 0x0400B6A1 RID: 46753
		private Slot[] slot_0;

		// Token: 0x0400B6A2 RID: 46754
		private ModdingScreenSlotView moddingScreenSlotView_0;

		// Token: 0x0400B6A3 RID: 46755
		private readonly GClass690 gclass690_0 = new GClass690();

		// Token: 0x0400B6A4 RID: 46756
		private GClass3467 gclass3467_0;

		// Token: 0x0400B6A5 RID: 46757
		private bool bool_1;

		// Token: 0x0400B6A6 RID: 46758
		private bool bool_2;

		// Token: 0x0400B6A7 RID: 46759
		private Vector2 vector2_0;

		// Token: 0x0400B6A8 RID: 46760
		private Light[] light_0;

		// Token: 0x0400B6A9 RID: 46761
		private Transform[] transform_0;

		// Token: 0x0400B6AA RID: 46762
		private HighLightMesh highLightMesh_0;

		// Token: 0x0400B6AB RID: 46763
		private GClass3456 gclass3456_0;

		// Token: 0x0400B6AC RID: 46764
		[CompilerGenerated]
		private InventoryController inventoryController_0;

		// Token: 0x0200353C RID: 13628
		[CompilerGenerated]
		[Serializable]
		public class Class2973
		{
			// Token: 0x06014E17 RID: 85527 RVA: 0x0025AB66 File Offset: 0x00258D66
			public bool method_0(Light x)
			{
				return x.enabled;
			}

			// Token: 0x06014E18 RID: 85528 RVA: 0x0025AB6E File Offset: 0x00258D6E
			public bool method_1(Slot x)
			{
				return !x.ID.StartsWith("chamber") && !x.ID.StartsWith("patron_in_weapon") && !x.ID.StartsWith("camora");
			}

			// Token: 0x06014E19 RID: 85529 RVA: 0x00700774 File Offset: 0x006FE974
			public int method_2(KeyValuePair<float, ModdingScreenSlotView> pair1, KeyValuePair<float, ModdingScreenSlotView> pair2)
			{
				return pair1.Key.CompareTo(pair2.Key);
			}

			// Token: 0x06014E1A RID: 85530 RVA: 0x0025ABA9 File Offset: 0x00258DA9
			public bool method_3(Light x)
			{
				return x != null;
			}

			// Token: 0x04011945 RID: 72005
			public static readonly ItemObserveScreen<TScreenController, TScreen>.Class2973 class2973_0 = new ItemObserveScreen<TScreenController, TScreen>.Class2973();

			// Token: 0x04011946 RID: 72006
			public static Func<Light, bool> func_0;

			// Token: 0x04011947 RID: 72007
			public static Func<Slot, bool> func_1;

			// Token: 0x04011948 RID: 72008
			public static Comparison<KeyValuePair<float, ModdingScreenSlotView>> comparison_0;

			// Token: 0x04011949 RID: 72009
			public static Func<Light, bool> func_2;
		}

		// Token: 0x0200353D RID: 13629
		[CompilerGenerated]
		public class Class2974
		{
			// Token: 0x06014E1C RID: 85532 RVA: 0x0025ABBA File Offset: 0x00258DBA
			public void method_0()
			{
				this.itemObserveScreen_0.RefreshingWeapon = true;
				this.itemObserveScreen_0._loader.SetActive(this.itemObserveScreen_0.RefreshingWeapon);
			}

			// Token: 0x06014E1D RID: 85533 RVA: 0x0025ABE3 File Offset: 0x00258DE3
			public void method_1()
			{
				this.itemObserveScreen_0.RefreshingWeapon = false;
				this.itemObserveScreen_0._loader.SetActive(this.itemObserveScreen_0.RefreshingWeapon);
			}

			// Token: 0x06014E1E RID: 85534 RVA: 0x0025AC0C File Offset: 0x00258E0C
			public void method_2(IResult error)
			{
				this.itemObserveScreen_0.method_6(this.compoundItem);
				this.itemObserveScreen_0.ToggleChangedHandler();
				this.itemObserveScreen_0.UpdatePositions();
				this.itemObserveScreen_0.CheckForVitalParts();
			}

			// Token: 0x0401194A RID: 72010
			public ItemObserveScreen<T, U> itemObserveScreen_0;

			// Token: 0x0401194B RID: 72011
			public CompoundItem compoundItem;
		}

		// Token: 0x0200353E RID: 13630
		[CompilerGenerated]
		public class Class2975
		{
			// Token: 0x06014E20 RID: 85536 RVA: 0x0025AC48 File Offset: 0x00258E48
			public Vector2 method_0(Vector2 point)
			{
				return point - this.center;
			}

			// Token: 0x0401194C RID: 72012
			public Vector2 center;
		}
	}
}
