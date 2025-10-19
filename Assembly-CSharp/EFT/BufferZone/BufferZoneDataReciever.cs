using System;
using UnityEngine;

namespace EFT.BufferZone
{
	// Token: 0x02001C9D RID: 7325
	public class BufferZoneDataReciever : MonoBehaviour
	{
		// Token: 0x0600DDFF RID: 56831 RVA: 0x005892C8 File Offset: 0x005874C8
		public void ParseBufferZoneData(byte[] data)
		{
			using (GClass1283 gclass = PacketToEFTReaderAbstractClass.Get(data))
			{
				EBufferZoneData changesDataType = (EBufferZoneData)gclass.ReadByte();
				switch (changesDataType)
				{
				case EBufferZoneData.Availability:
				case EBufferZoneData.DisableByZryachiyDead:
				case EBufferZoneData.DisableByPlayerDead:
				{
					bool isZoneAvaliable = gclass.ReadBool();
					BufferZoneControllerClass.Instance.SetInnerZoneAvailabilityStatus(isZoneAvaliable, changesDataType);
					break;
				}
				case EBufferZoneData.PlayerAccessStatus:
				{
					string profileID = gclass.ReadString();
					bool status = gclass.ReadBool();
					BufferZoneControllerClass.Instance.SetPlayerAccessStatus(profileID, status);
					break;
				}
				case EBufferZoneData.PlayerInZoneStatusChange:
				{
					string profileID2 = gclass.ReadString();
					bool inZone = gclass.ReadBool();
					BufferZoneControllerClass.Instance.SetPlayerInZoneStatus(profileID2, inZone);
					break;
				}
				}
			}
		}
	}
}
