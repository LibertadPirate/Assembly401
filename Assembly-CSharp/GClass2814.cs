using System;
using EFT.NextObservedPlayer;

// Token: 0x02001703 RID: 5891
public class GClass2814 : ICommandMessage, GInterface382, IDisposable
{
	// Token: 0x0600B9AB RID: 47531 RVA: 0x001F24B5 File Offset: 0x001F06B5
	public static GClass2814 CreateInstance()
	{
		return new GClass2814();
	}

	// Token: 0x17001DA6 RID: 7590
	// (get) Token: 0x0600B9AC RID: 47532 RVA: 0x001F24BC File Offset: 0x001F06BC
	public CommandMessageType Type
	{
		get
		{
			return CommandMessageType.HeadDeviceInfo;
		}
	}

	// Token: 0x0600B9AD RID: 47533 RVA: 0x001F24C0 File Offset: 0x001F06C0
	public void Serialize(EFTWriterClass writer)
	{
		writer.WriteByte((byte)this.DeviceType);
		writer.WriteBool(this.IsActive);
	}

	// Token: 0x0600B9AE RID: 47534 RVA: 0x001F24DB File Offset: 0x001F06DB
	public void Deserialize(EFTReaderClass reader)
	{
		this.DeviceType = (GClass2814.EHeadDeviceType)reader.ReadByte();
		this.IsActive = reader.ReadBool();
	}

	// Token: 0x0600B9AF RID: 47535 RVA: 0x001F24F5 File Offset: 0x001F06F5
	public ICommandMessage CloneCommand()
	{
		GClass2814 command = GClass2902.GetCommand<GClass2814>(this.Type);
		command.DeviceType = this.DeviceType;
		command.IsActive = this.IsActive;
		return command;
	}

	// Token: 0x0600B9B0 RID: 47536 RVA: 0x001F251A File Offset: 0x001F071A
	public void Dispose()
	{
		this.DeviceType = GClass2814.EHeadDeviceType.FaceShield;
		this.IsActive = false;
	}

	// Token: 0x0400952E RID: 38190
	public GClass2814.EHeadDeviceType DeviceType;

	// Token: 0x0400952F RID: 38191
	public bool IsActive;

	// Token: 0x02002F4C RID: 12108
	public enum EHeadDeviceType
	{
		// Token: 0x040104FF RID: 66815
		FaceShield,
		// Token: 0x04010500 RID: 66816
		NightVision,
		// Token: 0x04010501 RID: 66817
		ThermalVision
	}
}
