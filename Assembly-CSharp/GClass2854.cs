using System;
using EFT.NextObservedPlayer;

// Token: 0x0200172C RID: 5932
public class GClass2854 : ICommandMessage, GInterface382, IDisposable
{
	// Token: 0x17001DD1 RID: 7633
	// (get) Token: 0x0600BACA RID: 47818 RVA: 0x001F3593 File Offset: 0x001F1793
	public CommandMessageType Type
	{
		get
		{
			return CommandMessageType.Aiming;
		}
	}

	// Token: 0x0600BACB RID: 47819 RVA: 0x001F3597 File Offset: 0x001F1797
	public static ICommandMessage CreateInstance()
	{
		return new GClass2854();
	}

	// Token: 0x0600BACC RID: 47820 RVA: 0x001F359E File Offset: 0x001F179E
	public void Serialize(EFTWriterClass writer)
	{
		writer.WriteBool(this.IsAiming);
		writer.WriteInt(this.AimingIndex);
	}

	// Token: 0x0600BACD RID: 47821 RVA: 0x001F35B8 File Offset: 0x001F17B8
	public void Deserialize(EFTReaderClass reader)
	{
		this.IsAiming = reader.ReadBool();
		this.AimingIndex = reader.ReadInt();
	}

	// Token: 0x0600BACE RID: 47822 RVA: 0x001F35D2 File Offset: 0x001F17D2
	public ICommandMessage CloneCommand()
	{
		GClass2854 command = GClass2902.GetCommand<GClass2854>(this.Type);
		command.IsAiming = this.IsAiming;
		command.AimingIndex = this.AimingIndex;
		return command;
	}

	// Token: 0x0600BACF RID: 47823 RVA: 0x001F35F7 File Offset: 0x001F17F7
	public void Dispose()
	{
		this.IsAiming = false;
		this.AimingIndex = 0;
	}

	// Token: 0x040095A4 RID: 38308
	public bool IsAiming;

	// Token: 0x040095A5 RID: 38309
	public int AimingIndex;
}
