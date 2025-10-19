using System;

// Token: 0x02001B66 RID: 7014
public class GClass3541 : IDisposable
{
	// Token: 0x0600D525 RID: 54565 RVA: 0x005743F0 File Offset: 0x005725F0
	public void OnSnapshotBTRVehicles(GStruct416 networkMessage)
	{
		GClass1283 gclass = PacketToEFTReaderAbstractClass.Get(networkMessage.buffer);
		try
		{
			BTRDataPacketStruct snapshotMessage = default(BTRDataPacketStruct);
			snapshotMessage.Deserialize(gclass);
			BTRControllerClass.Instance.SyncBTRVehicleFromServer(snapshotMessage);
		}
		finally
		{
			gclass.Dispose();
		}
	}

	// Token: 0x0600D526 RID: 54566 RVA: 0x00574440 File Offset: 0x00572640
	public void OnDespawnBTRVehicle(GStruct416 networkMessage)
	{
		GClass1283 gclass = PacketToEFTReaderAbstractClass.Get(networkMessage.buffer);
		try
		{
			gclass.ReadByte();
			gclass.ReadBytesAndSizeSegment();
		}
		finally
		{
			gclass.Dispose();
		}
	}

	// Token: 0x0600D527 RID: 54567 RVA: 0x00205101 File Offset: 0x00203301
	public void Dispose()
	{
	}
}
