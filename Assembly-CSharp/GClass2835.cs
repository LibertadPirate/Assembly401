using System;
using EFT;
using EFT.NextObservedPlayer;
using UnityEngine;

// Token: 0x02001718 RID: 5912
public class GClass2835 : ICommandMessage, GInterface382, IDisposable
{
	// Token: 0x17001DBD RID: 7613
	// (get) Token: 0x0600BA43 RID: 47683 RVA: 0x001F2DE4 File Offset: 0x001F0FE4
	public CommandMessageType Type
	{
		get
		{
			return CommandMessageType.ShotFirearm;
		}
	}

	// Token: 0x0600BA44 RID: 47684 RVA: 0x001F2DE8 File Offset: 0x001F0FE8
	public static ICommandMessage CreateInstance()
	{
		return new GClass2835();
	}

	// Token: 0x0600BA45 RID: 47685 RVA: 0x001F2DEF File Offset: 0x001F0FEF
	public void Serialize(EFTWriterClass writer)
	{
		writer.WriteVector3(this.ShotPosition);
		writer.WriteVector3(this.ShotDirection);
		writer.WriteInt(this.ChamberIndex);
		writer.WriteMongoId(this.AmmoTemplate);
	}

	// Token: 0x0600BA46 RID: 47686 RVA: 0x001F2E21 File Offset: 0x001F1021
	public void Deserialize(EFTReaderClass reader)
	{
		this.ShotPosition = reader.ReadVector3();
		this.ShotDirection = reader.ReadVector3();
		this.ChamberIndex = reader.ReadInt();
		this.AmmoTemplate = reader.ReadMongoId();
	}

	// Token: 0x0600BA47 RID: 47687 RVA: 0x001F2E53 File Offset: 0x001F1053
	public ICommandMessage CloneCommand()
	{
		GClass2835 command = GClass2902.GetCommand<GClass2835>(this.Type);
		command.ShotPosition = this.ShotPosition;
		command.ShotDirection = this.ShotDirection;
		command.ChamberIndex = this.ChamberIndex;
		command.AmmoTemplate = this.AmmoTemplate;
		return command;
	}

	// Token: 0x0600BA48 RID: 47688 RVA: 0x001F2E90 File Offset: 0x001F1090
	public void Dispose()
	{
		this.ShotPosition = default(Vector3);
		this.ShotDirection = default(Vector3);
		this.ChamberIndex = 0;
		this.AmmoTemplate = default(MongoID);
	}

	// Token: 0x0400956F RID: 38255
	public Vector3 ShotPosition;

	// Token: 0x04009570 RID: 38256
	public Vector3 ShotDirection;

	// Token: 0x04009571 RID: 38257
	public MongoID AmmoTemplate;

	// Token: 0x04009572 RID: 38258
	public int ChamberIndex;
}
