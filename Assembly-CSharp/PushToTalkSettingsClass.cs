using System;
using System.Runtime.CompilerServices;

// Token: 0x020011EE RID: 4590
public class PushToTalkSettingsClass
{
	// Token: 0x170015E6 RID: 5606
	// (get) Token: 0x0600900E RID: 36878 RVA: 0x001D879D File Offset: 0x001D699D
	public static PushToTalkSettingsClass Default { get; } = new PushToTalkSettingsClass
	{
		SpeakingSecondsLimit = 7f,
		SpeakingSecondsInterval = 10f,
		ActivationsLimit = 2,
		ActivationsInterval = 2f,
		BlockingTime = 10f,
		AlertDistanceMeters = 5,
		HearingDistance = 50,
		AbuseTraceSeconds = 2f
	};

	// Token: 0x0600900F RID: 36879 RVA: 0x004AD260 File Offset: 0x004AB460
	public override string ToString()
	{
		return string.Concat(new string[]
		{
			string.Format("{0}: {1},", "SpeakingSecondsLimit", this.SpeakingSecondsLimit),
			string.Format("{0}: {1},", "SpeakingSecondsInterval", this.SpeakingSecondsInterval),
			string.Format("{0}: {1},", "ActivationsInterval", this.ActivationsInterval),
			string.Format("{0}: {1},", "ActivationsLimit", this.ActivationsLimit),
			string.Format("{0}: {1},", "BlockingTime", this.BlockingTime),
			string.Format("{0}: {1},", "AlertDistanceMeters", this.AlertDistanceMeters),
			string.Format("{0}: {1}", "HearingDistance", this.HearingDistance),
			string.Format("{0}: {1}", "AbuseTraceSeconds", this.AbuseTraceSeconds)
		});
	}

	// Token: 0x06009010 RID: 36880 RVA: 0x004AD360 File Offset: 0x004AB560
	public void Serialize(EFTWriterClass writer)
	{
		writer.WriteFloat(this.SpeakingSecondsLimit);
		writer.WriteFloat(this.SpeakingSecondsInterval);
		writer.WriteByte(this.ActivationsLimit);
		writer.WriteFloat(this.ActivationsInterval);
		writer.WriteFloat(this.BlockingTime);
		writer.WriteByte(this.AlertDistanceMeters);
		writer.WriteByte(this.HearingDistance);
		writer.WriteFloat(this.AbuseTraceSeconds);
	}

	// Token: 0x06009011 RID: 36881 RVA: 0x004AD3D0 File Offset: 0x004AB5D0
	public void Deserialize(EFTReaderClass reader)
	{
		this.SpeakingSecondsLimit = reader.ReadFloat();
		this.SpeakingSecondsInterval = reader.ReadFloat();
		this.ActivationsLimit = reader.ReadByte();
		this.ActivationsInterval = reader.ReadFloat();
		this.BlockingTime = reader.ReadFloat();
		this.AlertDistanceMeters = reader.ReadByte();
		this.HearingDistance = reader.ReadByte();
		this.AbuseTraceSeconds = reader.ReadFloat();
	}

	// Token: 0x040078F2 RID: 30962
	public float SpeakingSecondsLimit;

	// Token: 0x040078F3 RID: 30963
	public float SpeakingSecondsInterval;

	// Token: 0x040078F4 RID: 30964
	public byte ActivationsLimit;

	// Token: 0x040078F5 RID: 30965
	public float ActivationsInterval;

	// Token: 0x040078F6 RID: 30966
	public float BlockingTime;

	// Token: 0x040078F7 RID: 30967
	public byte AlertDistanceMeters;

	// Token: 0x040078F8 RID: 30968
	public byte HearingDistance;

	// Token: 0x040078F9 RID: 30969
	public float AbuseTraceSeconds;

	// Token: 0x040078FA RID: 30970
	[CompilerGenerated]
	[NonSerialized]
	public static PushToTalkSettingsClass PushToTalkSettingsClass;
}
