using System;
using System.Collections.Generic;
using EFT.InventoryLogic;
using UnityEngine;

namespace EFT.Development
{
	// Token: 0x02001BE3 RID: 7139
	public class RadioTransmitterDebug : MonoBehaviour
	{
		// Token: 0x0600D879 RID: 55417 RVA: 0x0057B554 File Offset: 0x00579754
		public void Initialize(PlayerOwner playerOwner)
		{
			this.player_0 = playerOwner.Player;
			this.bool_0 = (playerOwner.Player is LocalPlayer);
			if (!this.bool_0)
			{
				ClientPlayer clientPlayer = (ClientPlayer)this.player_0;
				clientPlayer.OnSyncLighthouseTraderZoneData += this.method_7;
				clientPlayer.SetActiveLighthouseTraderZoneDebug += this.method_5;
			}
			this.player_0.InventoryController.AddItemEvent += this.method_2;
			this.player_0.InventoryController.RemoveItemEvent += this.method_3;
			if (this.player_0.RecodableItemsHandler != null)
			{
				this.method_1();
			}
		}

		// Token: 0x0600D87A RID: 55418 RVA: 0x002075A8 File Offset: 0x002057A8
		public void method_0()
		{
			if (this.radioTransmitterRecodableComponent_0.IsEncoded)
			{
				this.radioTransmitterRecodableComponent_0.SetStatus(RadioTransmitterStatus.Yellow);
				return;
			}
			this.radioTransmitterRecodableComponent_0.SetStatus(RadioTransmitterStatus.Red);
		}

		// Token: 0x0600D87B RID: 55419 RVA: 0x002075D0 File Offset: 0x002057D0
		public void method_1()
		{
			this.radioTransmitterRecodableComponent_0 = this.player_0.RecodableItemsHandler.GetRecodableComponent<RadioTransmitterRecodableComponent>();
		}

		// Token: 0x0600D87C RID: 55420 RVA: 0x002075E8 File Offset: 0x002057E8
		public void method_2(GEventArgs2 args)
		{
			this.method_1();
		}

		// Token: 0x0600D87D RID: 55421 RVA: 0x002075F0 File Offset: 0x002057F0
		public void method_3(GEventArgs3 args)
		{
			this.method_1();
		}

		// Token: 0x0600D87E RID: 55422 RVA: 0x0057B608 File Offset: 0x00579808
		public void OnDisable()
		{
			if (!this.bool_0)
			{
				ClientPlayer clientPlayer = (ClientPlayer)this.player_0;
				clientPlayer.OnSyncLighthouseTraderZoneData -= this.method_7;
				clientPlayer.SetActiveLighthouseTraderZoneDebug -= this.method_5;
			}
			this.player_0.InventoryController.AddItemEvent -= this.method_2;
			this.player_0.InventoryController.RemoveItemEvent -= this.method_3;
		}

		// Token: 0x0600D87F RID: 55423 RVA: 0x0057B684 File Offset: 0x00579884
		public void OnGUI()
		{
			bool flag = false;
			bool flag2 = false;
			GUIStyle guistyle = new GUIStyle(GUI.skin.label);
			guistyle.alignment = TextAnchor.MiddleCenter;
			string text = null;
			if (this.radioTransmitterRecodableComponent_0 != null)
			{
				switch (this.radioTransmitterRecodableComponent_0.Status)
				{
				case RadioTransmitterStatus.NotInitialized:
					text = "NOT INITIALIZED";
					break;
				case RadioTransmitterStatus.Red:
					text = "<color=red>RED</color>";
					break;
				case RadioTransmitterStatus.Green:
					text = "<color=green>GREEN</color>";
					break;
				case RadioTransmitterStatus.Yellow:
					text = "<color=yellow>YELLOW</color>";
					break;
				}
			}
			else
			{
				text = "NO RADIO TRANSMITTER";
			}
			GUILayout.BeginVertical(GUI.skin.box, Array.Empty<GUILayoutOption>());
			GUILayout.BeginVertical(GUI.skin.box, Array.Empty<GUILayoutOption>());
			GUILayout.Label("RADIO TRANSMITTER DEBUG TOOL", guistyle, Array.Empty<GUILayoutOption>());
			GUILayout.EndVertical();
			GUILayout.BeginHorizontal(Array.Empty<GUILayoutOption>());
			GUILayout.Label("State", Array.Empty<GUILayoutOption>());
			GUILayout.Label(text ?? "", guistyle, Array.Empty<GUILayoutOption>());
			GUILayout.EndHorizontal();
			GUILayout.BeginHorizontal(Array.Empty<GUILayoutOption>());
			if (this.player_0.IsAgressorInLighthouseTraderZone)
			{
				GUILayout.Label("<color=red>AGRESSOR!</color>", Array.Empty<GUILayoutOption>());
			}
			GUILayout.EndHorizontal();
			GUILayout.BeginHorizontal(Array.Empty<GUILayoutOption>());
			GUILayout.Label("Zone debug:", Array.Empty<GUILayoutOption>());
			GUILayout.Label(string.Format("{0}", this.bool_1), guistyle, Array.Empty<GUILayoutOption>());
			GUILayout.EndHorizontal();
			if (this.list_0.Count > 0)
			{
				GUILayout.BeginVertical(GUI.skin.box, Array.Empty<GUILayoutOption>());
				GUILayout.Label("ALLOWED PLAYERS IN ZONE", guistyle, Array.Empty<GUILayoutOption>());
				GUILayout.BeginVertical(Array.Empty<GUILayoutOption>());
				foreach (string text2 in this.list_0)
				{
					GUILayout.Label(text2 ?? "", Array.Empty<GUILayoutOption>());
				}
				GUILayout.EndVertical();
				GUILayout.EndVertical();
			}
			if (this.list_1.Count > 0)
			{
				GUILayout.BeginVertical(GUI.skin.box, Array.Empty<GUILayoutOption>());
				GUILayout.Label("UNALLOWED PLAYERS IN ZONE", guistyle, Array.Empty<GUILayoutOption>());
				GUILayout.BeginVertical(Array.Empty<GUILayoutOption>());
				foreach (string text3 in this.list_1)
				{
					GUILayout.Label(text3 ?? "", Array.Empty<GUILayoutOption>());
				}
				GUILayout.EndVertical();
				GUILayout.EndVertical();
			}
			GUILayout.BeginHorizontal(Array.Empty<GUILayoutOption>());
			bool flag3 = GUILayout.Button("Set Encoded", Array.Empty<GUILayoutOption>());
			bool flag4 = GUILayout.Button("Set Decoded", Array.Empty<GUILayoutOption>());
			GUILayout.EndHorizontal();
			if (!this.bool_0)
			{
				GUILayout.BeginHorizontal(Array.Empty<GUILayoutOption>());
				flag = GUILayout.Button("Enable zone debug", Array.Empty<GUILayoutOption>());
				flag2 = GUILayout.Button("Disable zone debug", Array.Empty<GUILayoutOption>());
				GUILayout.EndHorizontal();
			}
			GUILayout.EndVertical();
			if (flag3)
			{
				this.method_6(true);
			}
			if (flag4)
			{
				this.method_6(false);
			}
			if (flag)
			{
				this.method_4(true);
			}
			if (flag2)
			{
				this.method_4(false);
			}
		}

		// Token: 0x0600D880 RID: 55424 RVA: 0x002075F8 File Offset: 0x002057F8
		public void method_4(bool value)
		{
			((ClientPlayer)this.player_0).DevelopSetActiveLighthouseTraderZoneDebug(value);
		}

		// Token: 0x0600D881 RID: 55425 RVA: 0x0020760B File Offset: 0x0020580B
		public void method_5(bool value)
		{
			this.bool_1 = value;
			if (!this.bool_1)
			{
				this.list_0.Clear();
				this.list_1.Clear();
			}
		}

		// Token: 0x0600D882 RID: 55426 RVA: 0x00207632 File Offset: 0x00205832
		public void method_6(bool IsEncoded)
		{
			if (!this.bool_0)
			{
				((ClientPlayer)this.player_0).DevelopSetEncodedRadioTransmitter(IsEncoded);
				return;
			}
			if (IsEncoded)
			{
				this.radioTransmitterRecodableComponent_0.SetStatus(RadioTransmitterStatus.Green);
				return;
			}
			this.radioTransmitterRecodableComponent_0.SetStatus(RadioTransmitterStatus.Red);
		}

		// Token: 0x0600D883 RID: 55427 RVA: 0x0057B9A8 File Offset: 0x00579BA8
		public void method_7(GStruct179 data)
		{
			this.list_0.Clear();
			this.list_1.Clear();
			for (int i = 0; i < data.AllowedPlayers.Length; i++)
			{
				this.list_0.Add("<color=green>" + data.AllowedPlayers[i].Nickname + "</color>");
			}
			for (int j = 0; j < data.UnallowedPlayers.Length; j++)
			{
				if (data.UnallowedPlayers[j].Status == RadioTransmitterStatus.Yellow)
				{
					this.list_1.Add("<color=yellow>" + data.UnallowedPlayers[j].Nickname + "</color>");
				}
				else if (data.UnallowedPlayers[j].Status == RadioTransmitterStatus.Red)
				{
					this.list_1.Add("<color=red>" + data.UnallowedPlayers[j].Nickname + "</color>");
				}
				else
				{
					this.list_1.Add(data.UnallowedPlayers[j].Nickname);
				}
			}
		}

		// Token: 0x0400A5FA RID: 42490
		private bool bool_0;

		// Token: 0x0400A5FB RID: 42491
		private const string string_0 = "<color=red>RED</color>";

		// Token: 0x0400A5FC RID: 42492
		private const string string_1 = "<color=green>GREEN</color>";

		// Token: 0x0400A5FD RID: 42493
		private const string string_2 = "<color=yellow>YELLOW</color>";

		// Token: 0x0400A5FE RID: 42494
		private const string string_3 = "NOT INITIALIZED";

		// Token: 0x0400A5FF RID: 42495
		private const string string_4 = "NO RADIO TRANSMITTER";

		// Token: 0x0400A600 RID: 42496
		private const string string_5 = "<color=red>AGRESSOR!</color>";

		// Token: 0x0400A601 RID: 42497
		private bool bool_1;

		// Token: 0x0400A602 RID: 42498
		private Player player_0;

		// Token: 0x0400A603 RID: 42499
		private RadioTransmitterRecodableComponent radioTransmitterRecodableComponent_0;

		// Token: 0x0400A604 RID: 42500
		private List<string> list_0 = new List<string>();

		// Token: 0x0400A605 RID: 42501
		private List<string> list_1 = new List<string>();

		// Token: 0x0400A606 RID: 42502
		private readonly EquipmentSlot[] equipmentSlot_0 = new EquipmentSlot[]
		{
			EquipmentSlot.Pockets
		};
	}
}
