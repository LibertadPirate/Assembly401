using System;
using System.Collections.Generic;
using Comfort.Common;
using EFT;
using EFT.GlobalEvents.AudioEvents;
using UnityEngine;

namespace CommonAssets.Scripts.Audio.RadioSystem
{
	// Token: 0x02000E59 RID: 3673
	public class RadioBroadcastController : MonoBehaviourSingleton<RadioBroadcastController>, GInterface147, IDisposable
	{
		// Token: 0x060071D5 RID: 29141 RVA: 0x0044DD1C File Offset: 0x0044BF1C
		public override void Awake()
		{
			base.Awake();
			this.gclass1500_0 = Singleton<BackendConfigSettingsClass>.Instance.AudioSettings.RadioSettings;
			if (!this.gclass1500_0.EnabledBroadcast)
			{
				return;
			}
			TarkovApplication tarkovApplication;
			if (TarkovApplication.Exist(out tarkovApplication) && (tarkovApplication.CurrentRaidSettings.IsPveOffline || tarkovApplication.CurrentRaidSettings.Local))
			{
				this.method_0();
				Singleton<GameWorld>.Instance.OnPersonAdd += this.method_1;
				this.bool_1 = true;
			}
		}

		// Token: 0x060071D6 RID: 29142 RVA: 0x0044DD98 File Offset: 0x0044BF98
		public void method_0()
		{
			GClass1499.GClass1500 radioSettings = Singleton<BackendConfigSettingsClass>.Instance.AudioSettings.RadioSettings;
			foreach (KeyValuePair<ERadioStation, RadioBroadcastController.RadioStationGridData> keyValuePair in this._radioStationsGridData)
			{
				ERadioStation eradioStation;
				RadioBroadcastController.RadioStationGridData radioStationGridData;
				keyValuePair.Deconstruct(out eradioStation, out radioStationGridData);
				ERadioStation station = eradioStation;
				RadioBroadcastController.RadioStationGridData radioStationGridData2 = radioStationGridData;
				if (radioSettings.GetStationEnabledState(station))
				{
					GClass1504 item = new GClass1504(station, radioStationGridData2.BroadcastItemsContainer, radioStationGridData2.BroadcastRule, this);
					this.list_0.Add(item);
				}
			}
		}

		// Token: 0x060071D7 RID: 29143 RVA: 0x0044DE34 File Offset: 0x0044C034
		public void method_1(IPlayer player)
		{
			if (player.IsAI)
			{
				return;
			}
			this.list_1.Clear();
			foreach (GInterface148 ginterface in this.list_0)
			{
				BroadcastDataPacket item = new BroadcastDataPacket
				{
					radioStation = (byte)ginterface.Station,
					broadcastItemType = (byte)ginterface.CurrentBroadcastItem.itemType,
					broadcastItemIndex = ginterface.CurrentBroadcastItem.clipIndex,
					currentClipTime = ginterface.CurrentBroadcastTime
				};
				this.list_1.Add(item);
			}
			GlobalEventHandlerClass.CreateEvent<RadioStationsSyncEvent>().Invoke(player.ProfileId, this.list_1);
		}

		// Token: 0x060071D8 RID: 29144 RVA: 0x0044DF00 File Offset: 0x0044C100
		public bool TryGetConcreteStationClipByIndex(ERadioStation station, EBroadcastItemType broadcastItemType, int index, out AudioClip clip)
		{
			clip = null;
			RadioBroadcastController.RadioStationGridData radioStationGridData;
			return this._radioStationsGridData != null && this._radioStationsGridData.TryGetValue(station, out radioStationGridData) && radioStationGridData.BroadcastItemsContainer.TryGetContent(broadcastItemType, index, out clip);
		}

		// Token: 0x060071D9 RID: 29145 RVA: 0x0044DF3C File Offset: 0x0044C13C
		public void StartBroadcast()
		{
			if (this.gclass1500_0 != null && this.gclass1500_0.EnabledBroadcast)
			{
				foreach (GInterface148 ginterface in this.list_0)
				{
					if (this.gclass1500_0.GetStationEnabledState(ginterface.Station))
					{
						ginterface.StartBroadcast();
					}
				}
				return;
			}
		}

		// Token: 0x060071DA RID: 29146 RVA: 0x0044DFB8 File Offset: 0x0044C1B8
		public void StopBroadcast()
		{
			foreach (GInterface148 ginterface in this.list_0)
			{
				ginterface.StopBroadcast();
			}
		}

		// Token: 0x060071DB RID: 29147 RVA: 0x001C4629 File Offset: 0x001C2829
		public void Dispose()
		{
			this.StopBroadcast();
			if (Singleton<GameWorld>.Instantiated)
			{
				Singleton<GameWorld>.Instance.OnPersonAdd -= this.method_1;
			}
		}

		// Token: 0x060071DC RID: 29148 RVA: 0x001C464E File Offset: 0x001C284E
		public override void OnDestroy()
		{
			this.Dispose();
			base.OnDestroy();
		}

		// Token: 0x040062B4 RID: 25268
		[SerializeField]
		private RadioBroadcastController.RadioStationsGridData _radioStationsGridData;

		// Token: 0x040062B5 RID: 25269
		private readonly List<GInterface148> list_0 = new List<GInterface148>();

		// Token: 0x040062B6 RID: 25270
		private readonly List<BroadcastDataPacket> list_1 = new List<BroadcastDataPacket>();

		// Token: 0x040062B7 RID: 25271
		private bool bool_0;

		// Token: 0x040062B8 RID: 25272
		private EGameType egameType_0;

		// Token: 0x040062B9 RID: 25273
		private bool bool_1;

		// Token: 0x040062BA RID: 25274
		private GClass1499.GClass1500 gclass1500_0;

		// Token: 0x02002826 RID: 10278
		[Serializable]
		public class RadioStationsGridData : SerializableEnumDictionary<ERadioStation, RadioBroadcastController.RadioStationGridData>
		{
		}

		// Token: 0x02002827 RID: 10279
		[Serializable]
		public class RadioStationGridData
		{
			// Token: 0x0400E75D RID: 59229
			public BroadcastItemsContainer BroadcastItemsContainer;

			// Token: 0x0400E75E RID: 59230
			public BroadcastRule BroadcastRule;
		}
	}
}
