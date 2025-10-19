using System;
using EFT;
using EFT.NextObservedPlayer;
using UnityEngine;

// Token: 0x02001710 RID: 5904
public class GClass2827 : ICommandMessage, GInterface382, IDisposable
{
	// Token: 0x17001DB4 RID: 7604
	// (get) Token: 0x0600BA08 RID: 47624 RVA: 0x001F2A6D File Offset: 0x001F0C6D
	public CommandMessageType Type
	{
		get
		{
			return CommandMessageType.LaunchRocket;
		}
	}

	// Token: 0x0600BA09 RID: 47625 RVA: 0x001F2A71 File Offset: 0x001F0C71
	public static ICommandMessage CreateInstance()
	{
		return new GClass2827();
	}

	// Token: 0x0600BA0A RID: 47626 RVA: 0x001F2A78 File Offset: 0x001F0C78
	public void Serialize(EFTWriterClass writer)
	{
		writer.WriteVector3(this.ShotPosition);
		writer.WriteVector3(this.ShotDirection);
		writer.WriteMongoId(this.AmmoTemplate);
	}

	// Token: 0x0600BA0B RID: 47627 RVA: 0x001F2A9E File Offset: 0x001F0C9E
	public void Deserialize(EFTReaderClass reader)
	{
		this.ShotPosition = reader.ReadVector3();
		this.ShotDirection = reader.ReadVector3();
		this.AmmoTemplate = reader.ReadMongoId();
	}

	// Token: 0x0600BA0C RID: 47628 RVA: 0x001F2AC4 File Offset: 0x001F0CC4
	public ICommandMessage CloneCommand()
	{
		GClass2827 command = GClass2902.GetCommand<GClass2827>(this.Type);
		command.ShotPosition = this.ShotPosition;
		command.ShotDirection = this.ShotDirection;
		command.AmmoTemplate = this.AmmoTemplate;
		return command;
	}

	// Token: 0x0600BA0D RID: 47629 RVA: 0x001F2AF5 File Offset: 0x001F0CF5
	public void Dispose()
	{
		this.ShotPosition = default(Vector3);
		this.ShotDirection = default(Vector3);
		this.AmmoTemplate = default(MongoID);
	}

	// Token: 0x04009550 RID: 38224
	public Vector3 ShotPosition;

	// Token: 0x04009551 RID: 38225
	public Vector3 ShotDirection;

	// Token: 0x04009552 RID: 38226
	public MongoID AmmoTemplate;
}
