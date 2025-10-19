using System;

namespace EFT.GlobalEvents
{
	// Token: 0x02001BA9 RID: 7081
	public class SeasonsReconnectEvent : SyncEventFromServer
	{
		// Token: 0x170024AB RID: 9387
		// (get) Token: 0x0600D6E1 RID: 55009 RVA: 0x002064DF File Offset: 0x002046DF
		// (set) Token: 0x0600D6E2 RID: 55010 RVA: 0x002064E7 File Offset: 0x002046E7
		public ESeasonStatus SeasonStatus { get; set; }

		// Token: 0x170024AC RID: 9388
		// (get) Token: 0x0600D6E3 RID: 55011 RVA: 0x002064F0 File Offset: 0x002046F0
		// (set) Token: 0x0600D6E4 RID: 55012 RVA: 0x002064F8 File Offset: 0x002046F8
		public SeasonsSettingsClass SeasonsSettings { get; set; }

		// Token: 0x170024AD RID: 9389
		// (get) Token: 0x0600D6E5 RID: 55013 RVA: 0x00206501 File Offset: 0x00204701
		public LoggerClass Logger
		{
			get
			{
				return Class443.Logger;
			}
		}

		// Token: 0x0600D6E6 RID: 55014 RVA: 0x00206508 File Offset: 0x00204708
		public void Invoke(int playerID, ESeasonStatus seasonStatus, SeasonsSettingsClass seasonsSettings)
		{
			this.PlayerID = playerID;
			this.SeasonStatus = seasonStatus;
			this.SeasonsSettings = seasonsSettings;
			base.Invoke();
		}

		// Token: 0x0600D6E7 RID: 55015 RVA: 0x005775B4 File Offset: 0x005757B4
		public override void Serialize(ref GInterface131 stream)
		{
			stream.Write(this.PlayerID);
			stream.Write<ESeasonStatus>(this.SeasonStatus);
			this.SeasonsSettings.Serialize(stream);
			this.Logger.LogTrace(string.Format("WinterReconnectEvent.Serialize PlayerID:{0} SeasonStatus:{1}", this.PlayerID, this.SeasonStatus), Array.Empty<object>());
		}

		// Token: 0x0600D6E8 RID: 55016 RVA: 0x00577618 File Offset: 0x00575818
		public override void Deserialize(ref IDataReader stream)
		{
			this.PlayerID = stream.ReadInt32();
			this.SeasonStatus = stream.ReadEnum<ESeasonStatus>();
			this.SeasonsSettings = new SeasonsSettingsClass();
			this.SeasonsSettings.Deserialize(stream);
			this.Logger.LogTrace(string.Format("WinterReconnectEvent.Deserialize PlayerID:{0} SeasonStatus:{1}", this.PlayerID, this.SeasonStatus), Array.Empty<object>());
		}

		// Token: 0x0600D6E9 RID: 55017 RVA: 0x00206525 File Offset: 0x00204725
		public override void Reset()
		{
			this.PlayerID = 0;
			this.SeasonStatus = ESeasonStatus.Summer;
		}

		// Token: 0x0400A55B RID: 42331
		public int PlayerID;
	}
}
