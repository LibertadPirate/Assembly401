using System;
using System.Runtime.CompilerServices;

// Token: 0x020011EC RID: 4588
public class VoipSettingsClass
{
	// Token: 0x170015E3 RID: 5603
	// (get) Token: 0x06008FFF RID: 36863 RVA: 0x001D8643 File Offset: 0x001D6843
	// (set) Token: 0x06009000 RID: 36864 RVA: 0x001D864B File Offset: 0x001D684B
	public bool MicrophoneChecked { get; set; } = true;

	// Token: 0x170015E4 RID: 5604
	// (get) Token: 0x06009001 RID: 36865 RVA: 0x001D8654 File Offset: 0x001D6854
	public static VoipSettingsClass Default { get; } = new VoipSettingsClass
	{
		VoipEnabled = false,
		VoipQualitySettings = GClass2276.Default,
		PushToTalkSettings = PushToTalkSettingsClass.Default
	};

	// Token: 0x06009002 RID: 36866 RVA: 0x004AD1A8 File Offset: 0x004AB3A8
	public override string ToString()
	{
		return string.Format("{0}: {1},", "VoipEnabled", this.VoipEnabled) + string.Format("{0}: {1}", "VoipQualitySettings", this.VoipQualitySettings) + string.Format("{0}: {1}", "PushToTalkSettings", this.PushToTalkSettings);
	}

	// Token: 0x06009003 RID: 36867 RVA: 0x001D865B File Offset: 0x001D685B
	public void Serialize(EFTWriterClass writer)
	{
		writer.WriteBool(this.VoipEnabled);
		this.VoipQualitySettings.Serialize(writer);
		this.PushToTalkSettings.Serialize(writer);
	}

	// Token: 0x06009004 RID: 36868 RVA: 0x001D8681 File Offset: 0x001D6881
	public void Deserialize(EFTReaderClass reader)
	{
		this.VoipEnabled = reader.ReadBool();
		this.VoipQualitySettings = GClass2276.Default;
		this.VoipQualitySettings.Deserialize(reader);
		this.PushToTalkSettings = PushToTalkSettingsClass.Default;
		this.PushToTalkSettings.Deserialize(reader);
	}

	// Token: 0x040078E9 RID: 30953
	[CompilerGenerated]
	[NonSerialized]
	public bool Bool_0;

	// Token: 0x040078EA RID: 30954
	public bool VoipEnabled;

	// Token: 0x040078EB RID: 30955
	public GClass2276 VoipQualitySettings;

	// Token: 0x040078EC RID: 30956
	public PushToTalkSettingsClass PushToTalkSettings;

	// Token: 0x040078ED RID: 30957
	[CompilerGenerated]
	[NonSerialized]
	public static VoipSettingsClass VoipSettingsClass;
}
