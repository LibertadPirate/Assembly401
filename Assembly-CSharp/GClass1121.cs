using System;
using System.IO;
using Audio.SpatialSystem;
using UnityEngine;

// Token: 0x02000A78 RID: 2680
public class GClass1121
{
	// Token: 0x06005615 RID: 22037 RVA: 0x003DDFEC File Offset: 0x003DC1EC
	public void Write(SerializableAudioRoutesBakeData data, string pathToSave)
	{
		if (File.Exists(pathToSave))
		{
			Debug.Log("Delete old bake data and create new");
			File.Delete(pathToSave);
		}
		using (FileStream fileStream = new FileStream(pathToSave, FileMode.Create))
		{
			using (BinaryWriter binaryWriter = new BinaryWriter(fileStream))
			{
				this.method_0(data, binaryWriter);
				this.method_1(data, binaryWriter);
				this.method_2(data, binaryWriter);
				data.BakeSettings.Write(binaryWriter);
				binaryWriter.Write(data.RoomPairMaxRoutesCapacity);
				binaryWriter.Write(data.RoomPairMaxPortalsCapacity);
			}
		}
	}

	// Token: 0x06005616 RID: 22038 RVA: 0x003DE090 File Offset: 0x003DC290
	public void method_0(SerializableAudioRoutesBakeData data, BinaryWriter writer)
	{
		writer.Write(data.RoomPairsItems.Length);
		foreach (RoomPairItem roomPairItem in data.RoomPairsItems)
		{
			writer.Write(roomPairItem.Key);
			roomPairItem.Value.Write(writer);
		}
	}

	// Token: 0x06005617 RID: 22039 RVA: 0x003DE0E0 File Offset: 0x003DC2E0
	public void method_1(SerializableAudioRoutesBakeData data, BinaryWriter writer)
	{
		writer.Write(data.RoutesAwareRoomItems.Length);
		foreach (RoutesAwareRoomItem routesAwareRoomItem in data.RoutesAwareRoomItems)
		{
			writer.Write(routesAwareRoomItem.Key);
			GClass1121.smethod_0(writer, routesAwareRoomItem.Value);
		}
	}

	// Token: 0x06005618 RID: 22040 RVA: 0x003DE130 File Offset: 0x003DC330
	public void method_2(SerializableAudioRoutesBakeData data, BinaryWriter writer)
	{
		writer.Write(data.RoutesByRoomPairIDItems.Length);
		foreach (RoutesByRoomPairIDItem routesByRoomPairIDItem in data.RoutesByRoomPairIDItems)
		{
			writer.Write(routesByRoomPairIDItem.roomPairID);
			GClass1121.smethod_1(writer, routesByRoomPairIDItem.routesData);
		}
	}

	// Token: 0x06005619 RID: 22041 RVA: 0x003DE180 File Offset: 0x003DC380
	public static void smethod_0(BinaryWriter writer, uint[] array)
	{
		writer.Write(array.Length);
		foreach (uint value in array)
		{
			writer.Write(value);
		}
	}

	// Token: 0x0600561A RID: 22042 RVA: 0x003DE1B4 File Offset: 0x003DC3B4
	public static void smethod_1(BinaryWriter writer, AudioRouteData[] audioRoutes)
	{
		writer.Write(audioRoutes.Length);
		foreach (AudioRouteData audioRouteData in audioRoutes)
		{
			audioRouteData.Write(writer);
		}
	}
}
