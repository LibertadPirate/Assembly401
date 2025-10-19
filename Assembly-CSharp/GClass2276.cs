using System;
using System.Runtime.CompilerServices;
using Dissonance;
using Dissonance.Config;

// Token: 0x020011ED RID: 4589
public class GClass2276
{
	// Token: 0x170015E5 RID: 5605
	// (get) Token: 0x06009007 RID: 36871 RVA: 0x001D86F5 File Offset: 0x001D68F5
	public static GClass2276 Default { get; } = new GClass2276
	{
		FrameSize = FrameSize.Medium,
		AudioQuality = AudioQuality.Medium,
		ForwardErrorCorrection = true
	};

	// Token: 0x06009008 RID: 36872 RVA: 0x001D86FC File Offset: 0x001D68FC
	public void Apply()
	{
		VoiceSettings instance = VoiceSettings.Instance;
		instance.FrameSize = this.FrameSize;
		instance.Quality = this.AudioQuality;
		instance.ForwardErrorCorrection = this.ForwardErrorCorrection;
	}

	// Token: 0x06009009 RID: 36873 RVA: 0x004AD200 File Offset: 0x004AB400
	public override string ToString()
	{
		return string.Format("{0}: {1},", "FrameSize", this.FrameSize) + string.Format("{0}: {1},", "AudioQuality", this.AudioQuality) + string.Format("{0}: {1},", "ForwardErrorCorrection", this.ForwardErrorCorrection);
	}

	// Token: 0x0600900A RID: 36874 RVA: 0x001D8726 File Offset: 0x001D6926
	public void Serialize(EFTWriterClass writer)
	{
		writer.WriteByte((byte)this.FrameSize);
		writer.WriteByte((byte)this.AudioQuality);
		writer.WriteBool(this.ForwardErrorCorrection);
	}

	// Token: 0x0600900B RID: 36875 RVA: 0x001D874E File Offset: 0x001D694E
	public void Deserialize(EFTReaderClass reader)
	{
		this.FrameSize = (FrameSize)reader.ReadByte();
		this.AudioQuality = (AudioQuality)reader.ReadByte();
		this.ForwardErrorCorrection = reader.ReadBool();
	}

	// Token: 0x040078EE RID: 30958
	public FrameSize FrameSize;

	// Token: 0x040078EF RID: 30959
	public AudioQuality AudioQuality;

	// Token: 0x040078F0 RID: 30960
	public bool ForwardErrorCorrection;

	// Token: 0x040078F1 RID: 30961
	[CompilerGenerated]
	[NonSerialized]
	public static GClass2276 Gclass2276_0;
}
