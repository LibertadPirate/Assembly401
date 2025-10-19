using System;
using System.Collections.Generic;
using CommonAssets.Scripts.Audio.RadioSystem;
using Newtonsoft.Json;

// Token: 0x02000E4C RID: 3660
public class GClass1499
{
	// Token: 0x04006282 RID: 25218
	[JsonProperty("RadioBroadcastSettings")]
	public GClass1499.GClass1500 RadioSettings = new GClass1499.GClass1500();

	// Token: 0x02002822 RID: 10274
	public class GClass1500
	{
		// Token: 0x06011F11 RID: 73489 RVA: 0x006770CC File Offset: 0x006752CC
		public bool GetStationEnabledState(ERadioStation station)
		{
			if (this.Dictionary_0.Count == 0)
			{
				this.method_0();
			}
			bool flag;
			return this.Dictionary_0.TryGetValue(station, out flag) && flag;
		}

		// Token: 0x06011F12 RID: 73490 RVA: 0x006770FC File Offset: 0x006752FC
		public void method_0()
		{
			foreach (GClass1499.GClass1500.GClass1501 gclass in this.RadioStations)
			{
				this.Dictionary_0[gclass.Station] = gclass.Enabled;
			}
		}

		// Token: 0x0400E758 RID: 59224
		public bool EnabledBroadcast;

		// Token: 0x0400E759 RID: 59225
		public List<GClass1499.GClass1500.GClass1501> RadioStations = new List<GClass1499.GClass1500.GClass1501>();

		// Token: 0x0400E75A RID: 59226
		[NonSerialized]
		public Dictionary<ERadioStation, bool> Dictionary_0 = new Dictionary<ERadioStation, bool>();

		// Token: 0x0200397F RID: 14719
		public class GClass1501
		{
			// Token: 0x040127BA RID: 75706
			public ERadioStation Station;

			// Token: 0x040127BB RID: 75707
			public bool Enabled;
		}
	}
}
