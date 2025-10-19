using System;
using Comfort.Common;
using EFT;
using EFT.InventoryLogic;
using EFT.UI;
using UnityEngine;

// Token: 0x0200065A RID: 1626
public class WeaponDurabilityDebug : MonoBehaviour
{
	// Token: 0x060036CD RID: 14029 RVA: 0x0019B32D File Offset: 0x0019952D
	public void SetDebugObject(Player toDebug)
	{
		this.player_0 = toDebug;
		this.method_0();
	}

	// Token: 0x060036CE RID: 14030 RVA: 0x00346F28 File Offset: 0x00345128
	public void OnGUI()
	{
		if (this.player_0 == null)
		{
			return;
		}
		if (MonoBehaviourSingleton<PreloaderUI>.Instance.Console.IsConsoleVisible)
		{
			return;
		}
		Player.FirearmController firearmController = this.player_0.HandsController as Player.FirearmController;
		if (firearmController == null)
		{
			return;
		}
		Weapon item = firearmController.Item;
		double num = Math.Round((double)item.Repairable.Durability, 3);
		double num2 = Math.Round((double)item.Repairable.MaxDurability, 3);
		float operatingResource = item.Template.OperatingResource;
		int templateDurability = item.Repairable.TemplateDurability;
		double num3 = num / (double)((float)templateDurability / operatingResource);
		AmmoTemplate currentAmmoTemplate = item.CurrentAmmoTemplate;
		float num4 = 1f;
		BackendConfigSettingsClass.GClass1739 overheat = Singleton<BackendConfigSettingsClass>.Instance.Overheat;
		float num5;
		float overheatFactor = Mathf.Clamp(item.GetCurrentOverheat(GClass1891.PastTime, overheat, out num5) / 100f, 1f, 2f);
		float num6 = (currentAmmoTemplate != null) ? currentAmmoTemplate.DurabilityBurnModificator : 1f;
		float value = this.player_0.Skills.WeaponDurabilityLosOnShotReduce.Value;
		float num7 = (currentAmmoTemplate == null) ? 0f : item.GetDurabilityLossOnShot(currentAmmoTemplate.DurabilityBurnModificator, overheatFactor, value, out num4);
		if (Time.time - this.float_0 > 1f)
		{
			this.float_0 = Time.time;
			this.float_1 = num7;
			this.float_2 = num7 / ((float)templateDurability / operatingResource);
		}
		GUI.Box(new Rect(450f, 35f, 240f, 20f), string.Format("Durability: {0} / {1} (Tmpl: {2})", num, num2, templateDurability), this.guistyle_0);
		GUI.Box(new Rect(450f, 55f, 240f, 20f), string.Format("OperatingResource: {0} / {1}", num3, operatingResource), this.guistyle_0);
		GUI.Box(new Rect(450f, 75f, 240f, 20f), "WeaponBurnRatio: " + item.DurabilityBurnRatio.ToString(), this.guistyle_0);
		GUI.Box(new Rect(450f, 95f, 240f, 20f), "AmmoBurnRatio: " + num6.ToString(), this.guistyle_0);
		GUI.Box(new Rect(450f, 115f, 240f, 20f), "ModsBurnRatio: " + num4.ToString(), this.guistyle_0);
		GUI.Box(new Rect(450f, 135f, 240f, 20f), "OverheatFactor: " + overheatFactor.ToString(), this.guistyle_0);
		GUI.Box(new Rect(450f, 155f, 240f, 20f), "WeaponTreatment Factor: " + value.ToString(), this.guistyle_0);
		GUI.Box(new Rect(450f, 175f, 240f, 20f), string.Format("NextShot Resource Los: {0} ({1}%)", this.float_2, this.float_1), this.guistyle_0);
	}

	// Token: 0x060036CF RID: 14031 RVA: 0x00347258 File Offset: 0x00345458
	public void method_0()
	{
		if (this.guistyle_0 == null)
		{
			this.guistyle_0 = new GUIStyle
			{
				alignment = TextAnchor.UpperLeft
			};
			this.texture2D_0 = this.method_1(2, 2, new Color(0.2f, 0.2f, 0.3f, 0.9f));
			this.guistyle_0.normal.background = this.texture2D_0;
			this.guistyle_0.normal.textColor = Color.white;
		}
		if (this.guistyle_1 == null)
		{
			this.guistyle_1 = new GUIStyle
			{
				alignment = TextAnchor.UpperLeft
			};
			this.guistyle_1.normal.background = this.texture2D_0;
			this.guistyle_1.normal.textColor = Color.red;
		}
		if (this.guistyle_2 == null)
		{
			this.guistyle_2 = new GUIStyle
			{
				alignment = TextAnchor.UpperLeft
			};
			this.guistyle_2.normal.background = this.texture2D_0;
			this.guistyle_2.normal.textColor = Color.green;
		}
	}

	// Token: 0x060036D0 RID: 14032 RVA: 0x0034735C File Offset: 0x0034555C
	public Texture2D method_1(int width, int height, Color col)
	{
		Color[] array = new Color[width * height];
		for (int i = 0; i < array.Length; i++)
		{
			array[i] = col;
		}
		Texture2D texture2D = new Texture2D(width, height);
		texture2D.SetPixels(array);
		texture2D.Apply();
		return texture2D;
	}

	// Token: 0x060036D1 RID: 14033 RVA: 0x0019B33C File Offset: 0x0019953C
	public void OnDestroy()
	{
		UnityEngine.Object.DestroyImmediate(this.texture2D_0);
	}

	// Token: 0x04002B64 RID: 11108
	private GUIStyle guistyle_0;

	// Token: 0x04002B65 RID: 11109
	private GUIStyle guistyle_1;

	// Token: 0x04002B66 RID: 11110
	private GUIStyle guistyle_2;

	// Token: 0x04002B67 RID: 11111
	private Texture2D texture2D_0;

	// Token: 0x04002B68 RID: 11112
	private Player player_0;

	// Token: 0x04002B69 RID: 11113
	private float float_0;

	// Token: 0x04002B6A RID: 11114
	private float float_1;

	// Token: 0x04002B6B RID: 11115
	private float float_2;
}
