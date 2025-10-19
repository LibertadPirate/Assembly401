using System;
using EFT.NextObservedPlayer;

// Token: 0x0200170E RID: 5902
public class GClass2825 : ICommandMessage, GInterface382, IDisposable
{
	// Token: 0x0600B9FA RID: 47610 RVA: 0x001F2A0A File Offset: 0x001F0C0A
	public static GClass2825 CreateInstance()
	{
		return new GClass2825();
	}

	// Token: 0x17001DB2 RID: 7602
	// (get) Token: 0x0600B9FB RID: 47611 RVA: 0x001F2A11 File Offset: 0x001F0C11
	public CommandMessageType Type
	{
		get
		{
			return CommandMessageType.PhysicalParameters;
		}
	}

	// Token: 0x0600B9FC RID: 47612 RVA: 0x0052BCC4 File Offset: 0x00529EC4
	public void Serialize(EFTWriterClass writer)
	{
		writer.WriteFloat(this.Overweight);
		writer.WriteFloat(this.TransitionSpeed);
		writer.WriteBool(this.IsHeavyBreathing);
		writer.WriteFloat(this.WalkOverweight);
		writer.WriteFloat(this.SoundRadius);
		writer.WriteBool(this.BreathIsAudible);
		writer.WriteFloat(this.MinStepSound);
	}

	// Token: 0x0600B9FD RID: 47613 RVA: 0x0052BD28 File Offset: 0x00529F28
	public void Deserialize(EFTReaderClass reader)
	{
		this.Overweight = reader.ReadFloat();
		this.TransitionSpeed = reader.ReadFloat();
		this.IsHeavyBreathing = reader.ReadBool();
		this.WalkOverweight = reader.ReadFloat();
		this.SoundRadius = reader.ReadFloat();
		this.BreathIsAudible = reader.ReadBool();
		this.MinStepSound = reader.ReadFloat();
	}

	// Token: 0x0600B9FE RID: 47614 RVA: 0x0052BD8C File Offset: 0x00529F8C
	public ICommandMessage CloneCommand()
	{
		GClass2825 command = GClass2902.GetCommand<GClass2825>(this.Type);
		command.Overweight = this.Overweight;
		command.TransitionSpeed = this.TransitionSpeed;
		command.IsHeavyBreathing = this.IsHeavyBreathing;
		command.WalkOverweight = this.WalkOverweight;
		command.SoundRadius = this.SoundRadius;
		command.BreathIsAudible = this.BreathIsAudible;
		command.MinStepSound = this.MinStepSound;
		return command;
	}

	// Token: 0x0600B9FF RID: 47615 RVA: 0x0052BDF8 File Offset: 0x00529FF8
	public void Dispose()
	{
		this.Overweight = 0f;
		this.TransitionSpeed = 0f;
		this.IsHeavyBreathing = false;
		this.WalkOverweight = 0f;
		this.SoundRadius = 0f;
		this.BreathIsAudible = false;
		this.MinStepSound = 0f;
	}

	// Token: 0x04009548 RID: 38216
	public float Overweight;

	// Token: 0x04009549 RID: 38217
	public float TransitionSpeed;

	// Token: 0x0400954A RID: 38218
	public bool IsHeavyBreathing;

	// Token: 0x0400954B RID: 38219
	public float WalkOverweight;

	// Token: 0x0400954C RID: 38220
	public float SoundRadius;

	// Token: 0x0400954D RID: 38221
	public bool BreathIsAudible;

	// Token: 0x0400954E RID: 38222
	public float MinStepSound;
}
