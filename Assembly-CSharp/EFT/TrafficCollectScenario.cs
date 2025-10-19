using System;
using System.Collections.Generic;
using Dissonance.Config;
using Dissonance.Networking;
using UnityEngine;

namespace EFT
{
	// Token: 0x02001011 RID: 4113
	public class TrafficCollectScenario : MonoBehaviour
	{
		// Token: 0x06007F5B RID: 32603 RVA: 0x00473B70 File Offset: 0x00471D70
		public static TrafficCollectScenario smethod_0(IGame game, TimeSpan? step = null, TrafficCollectScenario.Class394 logger = null)
		{
			TrafficCollectScenario trafficCollectScenario = game.gameObject.AddComponent<TrafficCollectScenario>();
			trafficCollectScenario.iGame = game;
			trafficCollectScenario.timeSpan_0 = (step ?? TrafficCollectScenario.TimeSpan_0);
			trafficCollectScenario.class394_0 = (logger ?? new TrafficCollectScenario.Class394());
			trafficCollectScenario.class394_0.LogInfo(string.Format("VoiceSettings:{0}", VoiceSettings.Instance), Array.Empty<object>());
			return trafficCollectScenario;
		}

		// Token: 0x170012FC RID: 4860
		// (get) Token: 0x06007F5C RID: 32604 RVA: 0x001CCDD6 File Offset: 0x001CAFD6
		public static TimeSpan TimeSpan_0
		{
			get
			{
				return TimeSpan.FromMinutes(1.0);
			}
		}

		// Token: 0x06007F5D RID: 32605 RVA: 0x00473BE0 File Offset: 0x00471DE0
		public GClass1898 TrafficData()
		{
			return new GClass1898
			{
				GameSent = this.struct303_0.GameSent,
				GameReceived = this.struct303_0.GameReceived,
				VoipSent = this.struct303_0.VoipSent,
				VoipReceived = this.struct303_0.VoipReceived
			};
		}

		// Token: 0x06007F5E RID: 32606 RVA: 0x00473C38 File Offset: 0x00471E38
		public void Update()
		{
			DateTime utcNow = DateTime.UtcNow;
			if (utcNow - this.dateTime_0 < this.timeSpan_0)
			{
				return;
			}
			this.dateTime_0 = utcNow;
			this.struct303_0 = this.method_0();
			this.list_0.Add(this.struct303_0);
			this.class394_0.LogInfo(string.Format("TimeSpan:{0} GameSent:{1} GameReceived:{2} VoipSent:{3} VoipReceived:{4}", new object[]
			{
				this.struct303_0.TimeSpan.TotalMinutes,
				this.struct303_0.GameSent,
				this.struct303_0.GameReceived,
				this.struct303_0.VoipSent,
				this.struct303_0.VoipReceived
			}), Array.Empty<object>());
		}

		// Token: 0x06007F5F RID: 32607 RVA: 0x00473D10 File Offset: 0x00471F10
		public TrafficCollectScenario.Struct303 method_0()
		{
			return new TrafficCollectScenario.Struct303
			{
				TimeSpan = DateTime.UtcNow - this.dateTime_0,
				GameSent = TrafficCollectScenario.smethod_1(TrafficCounters.GameSentTraffic),
				GameReceived = TrafficCollectScenario.smethod_1(TrafficCounters.GameReceivedTraffic),
				VoipSent = TrafficCollectScenario.smethod_1(TrafficCounters.VoipSentTraffic),
				VoipReceived = TrafficCollectScenario.smethod_1(TrafficCounters.VoipReceivedTraffic)
			};
		}

		// Token: 0x06007F60 RID: 32608 RVA: 0x00473D84 File Offset: 0x00471F84
		public static GStruct177 smethod_1(TrafficCounter counter)
		{
			return new GStruct177
			{
				Bytes = counter.Bytes,
				BytesPerSecond = counter.BytesPerSecond,
				Packets = counter.Packets
			};
		}

		// Token: 0x04006BC8 RID: 27592
		private IGame iGame;

		// Token: 0x04006BC9 RID: 27593
		private TimeSpan timeSpan_0;

		// Token: 0x04006BCA RID: 27594
		private TrafficCollectScenario.Class394 class394_0;

		// Token: 0x04006BCB RID: 27595
		private DateTime dateTime_0;

		// Token: 0x04006BCC RID: 27596
		private readonly List<TrafficCollectScenario.Struct303> list_0 = new List<TrafficCollectScenario.Struct303>();

		// Token: 0x04006BCD RID: 27597
		private TrafficCollectScenario.Struct303 struct303_0;

		// Token: 0x02002959 RID: 10585
		public class Class394 : LoggerClass
		{
			// Token: 0x06012291 RID: 74385 RVA: 0x0023D832 File Offset: 0x0023BA32
			public Class394() : base("traffic", LoggerMode.Add, false)
			{
			}
		}

		// Token: 0x0200295A RID: 10586
		public struct Struct303
		{
			// Token: 0x0400ECE2 RID: 60642
			public TimeSpan TimeSpan;

			// Token: 0x0400ECE3 RID: 60643
			public GStruct177 GameSent;

			// Token: 0x0400ECE4 RID: 60644
			public GStruct177 GameReceived;

			// Token: 0x0400ECE5 RID: 60645
			public GStruct177 VoipSent;

			// Token: 0x0400ECE6 RID: 60646
			public GStruct177 VoipReceived;
		}
	}
}
