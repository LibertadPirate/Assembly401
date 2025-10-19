using System;
using System.Collections.Generic;
using System.Linq;
using Comfort.Common;
using EFT;
using EFT.InventoryLogic;
using UnityEngine;

// Token: 0x02000657 RID: 1623
public class TraderServicesDebug : MonoBehaviour
{
	// Token: 0x060036BD RID: 14013 RVA: 0x003465E0 File Offset: 0x003447E0
	public void SetDebugObject(Player player)
	{
		this.player_0 = player;
		ClientPlayer clientPlayer = player as ClientPlayer;
		if (clientPlayer != null)
		{
			this.clientPlayer_0 = clientPlayer;
		}
		this.method_0();
	}

	// Token: 0x060036BE RID: 14014 RVA: 0x0034660C File Offset: 0x0034480C
	public void method_0()
	{
		if (this.guistyle_0 == null)
		{
			this.guistyle_0 = new GUIStyle
			{
				alignment = TextAnchor.UpperLeft
			};
			this.texture2D_0 = this.method_2(2, 2, new Color(0.2f, 0.2f, 0.3f, 0.9f));
			this.guistyle_0.normal.background = this.texture2D_0;
			this.guistyle_0.normal.textColor = Color.white;
		}
	}

	// Token: 0x060036BF RID: 14015 RVA: 0x00346688 File Offset: 0x00344888
	public void OnGUI()
	{
		Dictionary<ETraderServiceType, BackendConfigSettingsClass.ServiceData> servicesData = Singleton<BackendConfigSettingsClass>.Instance.ServicesData;
		int num = 10;
		MarkOfUnknownItemClass markOfUnknownItemClass;
		bool flag = this.player_0.HasMarkOfUnknown(out markOfUnknownItemClass);
		foreach (KeyValuePair<ETraderServiceType, BackendConfigSettingsClass.ServiceData> keyValuePair in servicesData)
		{
			ETraderServiceType etraderServiceType;
			BackendConfigSettingsClass.ServiceData serviceData;
			keyValuePair.Deconstruct(out etraderServiceType, out serviceData);
			ETraderServiceType etraderServiceType2 = etraderServiceType;
			BackendConfigSettingsClass.ServiceData serviceData2 = serviceData;
			string text = string.Format("Service type: {0}\n", etraderServiceType2);
			Profile.TraderInfo traderInfo;
			if (this.player_0.Profile.TradersInfo.TryGetValue("638f541a29ffd1183d187f57", out traderInfo))
			{
				text += string.Format("Can afford service: {0}\n", traderInfo.IsServiceAvailableForPurchase(etraderServiceType2));
				text += string.Format("Service purchased in this raid: {0}\n", traderInfo.IsServiceAlreadyPurchased(etraderServiceType2));
			}
			text += "Items to pay:\n";
			foreach (KeyValuePair<string, int> keyValuePair2 in serviceData2.ServiceItemCost)
			{
				string text2;
				int i;
				keyValuePair2.Deconstruct(out text2, out i);
				string text3 = text2;
				int num2 = i;
				int num3 = num2;
				string arg = "";
				if (flag && GClass3130.IsCurrencyId(text3))
				{
					num3 = Mathf.CeilToInt((float)num2 * markOfUnknownItemClass.TradersDiscount);
					arg = string.Format(" (-{0}%)", markOfUnknownItemClass.TradersDiscount * 100f);
				}
				text += string.Format("{0} : {1}{2}\n", (text3 + " ShortName").Localized(null), num3, arg);
			}
			text += "Items to get from service:\n";
			foreach (MongoID mongoId in serviceData2.UniqueItems)
			{
				text = text + (mongoId + " ShortName").Localized(null) + "\n";
			}
			GUI.Box(new Rect((float)num, 10f, 250f, 120f), text, this.guistyle_0);
			if (GUI.Button(new Rect((float)num, 130f, 150f, 20f), "Try purchase service", this.guistyle_0) && this.clientPlayer_0 != null)
			{
				this.clientPlayer_0.InventoryController.TryPurchaseTraderService(etraderServiceType2, this.clientPlayer_0.AbstractQuestControllerClass, null).HandleExceptions();
			}
			num += 250;
		}
		Profile.TraderInfo traderInfo2;
		if (this.player_0.Profile.TradersInfo.TryGetValue("638f541a29ffd1183d187f57", out traderInfo2))
		{
			GUI.Box(new Rect(10f, 150f, 220f, 20f), string.Format("Keeper standing: {0}", traderInfo2.Standing), this.guistyle_0);
		}
		CultistAmuletItemClass cultistAmuletItemClass = this.method_1();
		GUI.Box(new Rect(10f, 190f, 220f, 20f), (cultistAmuletItemClass != null) ? string.Format("Has cultist amulet, charges left: {0}", cultistAmuletItemClass.CultistAmuletComponent.NumberOfUsages) : "No cultists amulet", this.guistyle_0);
		RadioTransmitterRecodableComponent radioTransmitterRecodableComponent = this.player_0.FindRadioTransmitter();
		string str = (radioTransmitterRecodableComponent == null) ? "NONE" : radioTransmitterRecodableComponent.Status.ToString();
		GUI.Box(new Rect(10f, 210f, 220f, 20f), "Transmitter state: " + str, this.guistyle_0);
		if (GUI.Button(new Rect(10f, 230f, 220f, 20f), "Get services", this.guistyle_0) && this.clientPlayer_0 != null)
		{
			this.clientPlayer_0.GetTraderServicesDataFromServer("638f541a29ffd1183d187f57");
		}
		if (GUI.Button(new Rect(10f, 250f, 220f, 20f), "Clear services", this.guistyle_0))
		{
			servicesData.Clear();
		}
		if (GUI.Button(new Rect(10f, 270f, 220f, 20f), "Close", this.guistyle_0))
		{
			UnityEngine.Object.Destroy(this);
		}
	}

	// Token: 0x060036C0 RID: 14016 RVA: 0x0019B2C3 File Offset: 0x001994C3
	public CultistAmuletItemClass method_1()
	{
		return this.player_0.InventoryController.Inventory.GetItemsInSlots(new EquipmentSlot[]
		{
			EquipmentSlot.Pockets
		}).OfType<CultistAmuletItemClass>().FirstOrDefault<CultistAmuletItemClass>();
	}

	// Token: 0x060036C1 RID: 14017 RVA: 0x00346B10 File Offset: 0x00344D10
	public Texture2D method_2(int width, int height, Color col)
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

	// Token: 0x04002B50 RID: 11088
	private const int int_0 = 250;

	// Token: 0x04002B51 RID: 11089
	private Player player_0;

	// Token: 0x04002B52 RID: 11090
	private ClientPlayer clientPlayer_0;

	// Token: 0x04002B53 RID: 11091
	private GUIStyle guistyle_0;

	// Token: 0x04002B54 RID: 11092
	private Texture2D texture2D_0;
}
