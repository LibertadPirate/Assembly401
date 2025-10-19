using System;
using Comfort.Common;
using EFT;
using EFT.InventoryLogic;
using EFT.UI;
using UnityEngine;

// Token: 0x0200065B RID: 1627
public class WeaponOverheatDebug : MonoBehaviour
{
	// Token: 0x060036D3 RID: 14035 RVA: 0x0019B351 File Offset: 0x00199551
	public void SetDebugObject(Player toDebug)
	{
		this.player_0 = toDebug;
		this.method_0();
	}

	// Token: 0x060036D4 RID: 14036 RVA: 0x0034739C File Offset: 0x0034559C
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
		AmmoTemplate currentAmmoTemplate = item.CurrentAmmoTemplate;
		float lastShotOverheat = item.MalfState.LastShotOverheat;
		float lastShotTime = item.MalfState.LastShotTime;
		float num = GClass1891.PastTime - item.MalfState.LastShotTime;
		float heatFactorGun = item.Template.HeatFactorGun;
		float coolFactorGun = item.Template.CoolFactorGun;
		float num2 = (currentAmmoTemplate != null) ? currentAmmoTemplate.HeatFactor : 1f;
		BackendConfigSettingsClass.GClass1739 overheat = Singleton<BackendConfigSettingsClass>.Instance.Overheat;
		float modHeatFactor = overheat.ModHeatFactor;
		float modCoolFactor = overheat.ModCoolFactor;
		float num3;
		float currentOverheat = item.GetCurrentOverheat(GClass1891.PastTime, overheat, out num3);
		float num4;
		float shotOverheat = item.GetShotOverheat(num2, modHeatFactor, out num4);
		if (!item.AllowOverheat)
		{
			GUI.Box(new Rect(1010f, 35f, 320f, 20f), "Ignore overheat (taxonomy, AllowOverheat parameter)", this.guistyle_0);
			return;
		}
		GUI.Box(new Rect(1010f, 35f, 240f, 20f), string.Format("Overheat: {0}", currentOverheat), (currentOverheat < 100f) ? this.guistyle_2 : this.guistyle_1);
		GUI.Box(new Rect(1010f, 55f, 240f, 20f), string.Format("Last shot overheat: {0}", lastShotOverheat), this.guistyle_0);
		GUI.Box(new Rect(1010f, 75f, 240f, 20f), string.Format("Last shot time: {0}", lastShotTime), this.guistyle_0);
		GUI.Box(new Rect(1010f, 95f, 240f, 20f), string.Format("Last shot deltaTime: {0}", num), this.guistyle_0);
		GUI.Box(new Rect(1010f, 115f, 240f, 20f), string.Format("Next shot overheat: {0}", shotOverheat), this.guistyle_0);
		GUI.Box(new Rect(1010f, 135f, 240f, 20f), string.Format("Weapon HeatFactor: {0}", heatFactorGun), this.guistyle_0);
		GUI.Box(new Rect(1010f, 155f, 240f, 20f), string.Format("Weapon CoolFactor: {0}", coolFactorGun), this.guistyle_0);
		GUI.Box(new Rect(1010f, 175f, 240f, 20f), string.Format("Ammo HeatFactor: {0}", num2), this.guistyle_0);
		GUI.Box(new Rect(1010f, 195f, 240f, 20f), string.Format("Mods HeatFactor: {0}", num4), this.guistyle_0);
		GUI.Box(new Rect(1010f, 215f, 240f, 20f), string.Format("Mods CoolFactor: {0}", num3), this.guistyle_0);
		GUI.Box(new Rect(1010f, 235f, 240f, 20f), string.Format("Global Mod HeatFactor: {0}", modHeatFactor), this.guistyle_0);
		GUI.Box(new Rect(1010f, 255f, 240f, 20f), string.Format("Global Mod CoolFactor: {0}", modCoolFactor), this.guistyle_0);
	}

	// Token: 0x060036D5 RID: 14037 RVA: 0x00347744 File Offset: 0x00345944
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

	// Token: 0x060036D6 RID: 14038 RVA: 0x00347848 File Offset: 0x00345A48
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

	// Token: 0x060036D7 RID: 14039 RVA: 0x0019B360 File Offset: 0x00199560
	public void OnDestroy()
	{
		UnityEngine.Object.DestroyImmediate(this.texture2D_0);
	}

	// Token: 0x04002B6C RID: 11116
	private GUIStyle guistyle_0;

	// Token: 0x04002B6D RID: 11117
	private GUIStyle guistyle_1;

	// Token: 0x04002B6E RID: 11118
	private GUIStyle guistyle_2;

	// Token: 0x04002B6F RID: 11119
	private Texture2D texture2D_0;

	// Token: 0x04002B70 RID: 11120
	private Player player_0;
}
