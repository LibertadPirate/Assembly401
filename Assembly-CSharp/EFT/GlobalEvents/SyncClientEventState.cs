using System;
using UnityEngine;

namespace EFT.GlobalEvents
{
	// Token: 0x02001BA7 RID: 7079
	public class SyncClientEventState : SyncEventFromServer
	{
		// Token: 0x0600D6D8 RID: 55000 RVA: 0x0020647A File Offset: 0x0020467A
		public void Invoke(int playerId, EEventState eventState, double eventStartTimestamp, Vector3 ritualPosition, double gameInitialTime, string exitName)
		{
			this.PlayerID = playerId;
			this.EventState = eventState;
			this.GameInitialTime = gameInitialTime;
			this.EventStartTimestamp = eventStartTimestamp;
			this.RitualPosition = ritualPosition;
			this.ExitName = exitName;
			base.Invoke();
		}

		// Token: 0x0600D6D9 RID: 55001 RVA: 0x005774A4 File Offset: 0x005756A4
		public override void Serialize(ref GInterface131 writerStream)
		{
			writerStream.Write(this.PlayerID);
			writerStream.Write(this.GameInitialTime);
			writerStream.Write(this.EventStartTimestamp);
			writerStream.Write<EEventState>(this.EventState);
			writerStream.Write(this.RitualPosition);
			writerStream.Write(this.ExitName);
		}

		// Token: 0x0600D6DA RID: 55002 RVA: 0x00577500 File Offset: 0x00575700
		public override void Deserialize(ref IDataReader readerStream)
		{
			this.PlayerID = readerStream.ReadInt32();
			this.GameInitialTime = readerStream.ReadDouble();
			this.EventStartTimestamp = readerStream.ReadDouble();
			this.EventState = readerStream.ReadEnum<EEventState>();
			this.RitualPosition = readerStream.ReadVector3();
			this.ExitName = readerStream.ReadString(new uint?(1600U));
		}

		// Token: 0x0600D6DB RID: 55003 RVA: 0x00577568 File Offset: 0x00575768
		public override void Reset()
		{
			this.PlayerID = 0;
			this.GameInitialTime = 0.0;
			this.EventStartTimestamp = 0.0;
			this.EventState = EEventState.NotStarted;
			this.RitualPosition = default(Vector3);
			this.ExitName = null;
		}

		// Token: 0x0400A554 RID: 42324
		public int PlayerID;

		// Token: 0x0400A555 RID: 42325
		public double GameInitialTime;

		// Token: 0x0400A556 RID: 42326
		public double EventStartTimestamp;

		// Token: 0x0400A557 RID: 42327
		public EEventState EventState;

		// Token: 0x0400A558 RID: 42328
		public Vector3 RitualPosition;

		// Token: 0x0400A559 RID: 42329
		public string ExitName;
	}
}
