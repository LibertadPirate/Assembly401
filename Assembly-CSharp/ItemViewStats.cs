using System;
using EFT.InventoryLogic;
using EFT.UI.DragAndDrop;
using UnityEngine;
using UnityEngine.UI;

// Token: 0x02000812 RID: 2066
public class ItemViewStats : MonoBehaviour
{
	// Token: 0x0600438E RID: 17294 RVA: 0x00379790 File Offset: 0x00377990
	public void SetStaticInfo(Item item, bool examined)
	{
		ArmorPlateItemClass armorPlateItemClass = item as ArmorPlateItemClass;
		bool flag = armorPlateItemClass != null && this.method_0(armorPlateItemClass);
		this._modIcon.gameObject.SetActive(!flag);
		this._modTypeIcon.gameObject.SetActive(!flag);
		this._specialIcon.gameObject.SetActive(!flag);
		if (this._modTypeIconParent != null)
		{
			this._modTypeIconParent.SetActive(!flag);
		}
		if (this._armorClassIcon)
		{
			this._armorClassIcon.gameObject.SetActive(flag);
		}
		if (this._armorClassIcon && flag)
		{
			this.method_1(armorPlateItemClass, examined);
			return;
		}
		this.method_2(item, examined);
	}

	// Token: 0x0600438F RID: 17295 RVA: 0x0037984C File Offset: 0x00377A4C
	public bool method_0(ArmorPlateItemClass plate)
	{
		if (plate.CurrentAddress == null)
		{
			return true;
		}
		GClass3391 gclass = plate.CurrentAddress as GClass3391;
		return gclass == null || (plate.Armor.ArmorClass != 0 && !gclass.Slot.Locked);
	}

	// Token: 0x06004390 RID: 17296 RVA: 0x00379894 File Offset: 0x00377A94
	public void method_1(ArmorPlateItemClass armorPlate, bool examined)
	{
		string key = ItemViewStats.smethod_0(armorPlate);
		this._modIcon.color = new Color(this._modTypeIcon.color.r, this._modTypeIcon.color.g, this._modTypeIcon.color.b, 0f);
		Sprite sprite = CacheResourcesPopAbstractClass.Pop<Sprite>(key);
		this._armorClassIcon.sprite = sprite;
		this._armorClassIcon.gameObject.SetActive(examined);
	}

	// Token: 0x06004391 RID: 17297 RVA: 0x00379910 File Offset: 0x00377B10
	public void method_2(Item item, bool examined)
	{
		Sprite sprite = ItemViewFactory.LoadModIconSprite(item);
		Sprite sprite2 = ItemViewFactory.LoadModClassIconSprite(item);
		string specialIcon = ItemViewFactory.GetSpecialIcon(item);
		this._modIcon.gameObject.SetActive(sprite != null && examined);
		this._modIcon.color = this._modIcon.color.SetAlpha(1f);
		this._modTypeIcon.gameObject.SetActive(sprite2 != null && examined);
		this._specialIcon.gameObject.SetActive(!string.IsNullOrEmpty(specialIcon) && examined);
		if (this._modTypeIconParent != null)
		{
			this._modTypeIconParent.SetActive(sprite2 != null && examined);
		}
		if (sprite != null)
		{
			this._modIcon.sprite = sprite;
			this._modIcon.SetNativeSize();
		}
		if (sprite2 != null)
		{
			this._modTypeIcon.sprite = sprite2;
			this._modTypeIcon.SetNativeSize();
		}
		if (string.IsNullOrEmpty(specialIcon))
		{
			return;
		}
		Sprite sprite3 = CacheResourcesPopAbstractClass.Pop<Sprite>("Special Icons/icon_" + specialIcon);
		this._specialIcon.sprite = sprite3;
		LayoutElement orAddComponent = this._specialIcon.gameObject.GetOrAddComponent<LayoutElement>();
		Vector2 size = sprite3.textureRect.size;
		orAddComponent.minWidth = size.x;
		orAddComponent.preferredWidth = size.x;
		orAddComponent.minHeight = size.y;
		orAddComponent.preferredHeight = size.y;
		this._specialIcon.SetNativeSize();
	}

	// Token: 0x06004392 RID: 17298 RVA: 0x00379A88 File Offset: 0x00377C88
	public static string smethod_0(ArmorPlateItemClass item)
	{
		string arg = "Mod Types/icon_type_mod_armor_plate";
		if (item.Armor.ArmorClass == 0)
		{
			return null;
		}
		return string.Format("{0}_{1}", arg, item.Armor.ArmorClass);
	}

	// Token: 0x04003765 RID: 14181
	[SerializeField]
	private Image _modIcon;

	// Token: 0x04003766 RID: 14182
	[SerializeField]
	private Image _modTypeIcon;

	// Token: 0x04003767 RID: 14183
	[SerializeField]
	private Image _specialIcon;

	// Token: 0x04003768 RID: 14184
	[SerializeField]
	private Image _armorClassIcon;

	// Token: 0x04003769 RID: 14185
	[SerializeField]
	private GameObject _modTypeIconParent;
}
